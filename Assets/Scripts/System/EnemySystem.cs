using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Wave flow: banner -> enemies queue up and fill free board slots -> each death lets the next
// queued enemy walk in -> board and queue empty -> card reward, cooldown, fresh hand -> next wave.
public class EnemySystem : Singleton<EnemySystem>
{
    [SerializeField] private EnemyBoardView enemyBoardView;
    [SerializeField] private List<EnemyData> enemyDatas;
    [SerializeField] private TMP_Text roundBannerText;
    [SerializeField] private int maxRounds = 11;
    [SerializeField] private float bannerSeconds = 1.5f;
    [Tooltip("Optional. Element 0 = wave 1 ... element 10 = wave 11 (boss). Empty waves use the Match Setup enemy list.")]
    [SerializeField] private List<WaveData> waves = new();

    [Header("Debug (Editor only)")]
    [Tooltip("0 = normal run from wave 1. 1-11 = start the run on that wave (with that wave's HP/ATK scaling). Ignored in builds.")]
    [SerializeField, Range(0, 11)] private int debugStartWave = 0;
    [Tooltip("Wave used by the 'Jump To Wave' button / right-click menu while in Play mode.")]
    [SerializeField, Range(1, 11)] private int debugJumpWave = 11;
    public int DebugJumpWaveValue => debugJumpWave;

    public int CurrentRound { get; private set; } = 1;
    public int MaxRounds => maxRounds;
    public List<EnemyView> Enemies => enemyBoardView.EnemyViews;

    private readonly Queue<EnemyData> reinforcements = new();
    private bool isChangingWave;

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<EnemyTurnGA>(EnemyTurnPerformer);
        ActionSystem.AttachPerformer<AttackHeroGA>(AttackHeroPerformer);
        ActionSystem.AttachPerformer<KillEnemyGA>(KillEnemyPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<EnemyTurnGA>();
        ActionSystem.DetachPerformer<AttackHeroGA>();
        ActionSystem.DetachPerformer<KillEnemyGA>();
    }

    public void Setup(List<EnemyData> enemyDatas)
    {
        this.enemyDatas = enemyDatas;
        int startWave = 1;
#if UNITY_EDITOR
        if (debugStartWave > 0)
        {
            startWave = Mathf.Clamp(debugStartWave, 1, maxRounds);
            Debug.LogWarning($"[Debug] Debug Start Wave is set: starting on wave {startWave}. Set it back to 0 for a normal run.");
        }
#endif
        StartCoroutine(StartRoundRoutine(startWave));
    }

    // Also reachable from the buttons in EnemySystemEditor.
    [ContextMenu("Debug: Jump To Wave")]
    private void DebugJumpFromMenu() => DebugJumpToWave(debugJumpWave);

    public void DebugJumpToWave(int wave)
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("[Debug] Jump To Wave only works in Play mode.");
            return;
        }
        if (isChangingWave)
        {
            Debug.LogWarning("[Debug] A wave change (or the card reward screen) is in progress. Finish it, then jump.");
            return;
        }
        wave = Mathf.Clamp(wave, 1, maxRounds);
        StopAllCoroutines(); // kills a banner or spawn still in progress
        StartCoroutine(DebugJumpRoutine(wave));
    }

    private IEnumerator DebugJumpRoutine(int wave)
    {
        isChangingWave = true;
        Debug.Log($"[Debug] Jumping to wave {wave}/{maxRounds}");

        yield return new WaitUntil(() => !ActionSystem.Instance.IsPerforming);

        // Removed directly rather than killed, so it doesn't count as a wave clear and no reward is offered.
        reinforcements.Clear();
        foreach (EnemyView enemy in new List<EnemyView>(Enemies))
        {
            if (enemy != null) StartCoroutine(enemyBoardView.RemoveEnemy(enemy));
        }
        yield return new WaitForSeconds(0.3f);

        OverclockSystem.Instance.OnNewWave();

        isChangingWave = false;
        yield return StartRoundRoutine(wave);
    }

    private IEnumerator EnemyTurnPerformer(EnemyTurnGA enemyTurnGA)
    {
        foreach (EnemyView enemy in new List<EnemyView>(enemyBoardView.EnemyViews))
        {
            ActionSystem.Instance.AddReaction(new AttackHeroGA(enemy));
        }
        yield return null;
    }

    private IEnumerator AttackHeroPerformer(AttackHeroGA attackHeroGA)
    {
        EnemyView attacker = attackHeroGA.Attacker;
        if (attacker == null || attacker.CurrentHealth <= 0) yield break;

        attacker.TurnsTaken++;
        HeroView hero = HeroSystem.Instance.HeroView;
        EnemyData data = attacker.Data;
        EnemyAbilityType ability = data != null ? data.Ability : EnemyAbilityType.None;
        int abilityValue = data != null ? data.AbilityValue : 0;

        if (ability == EnemyAbilityType.ShieldAllies)
        {
            List<CombatantView> allies = OtherEnemies(attacker);
            if (allies.Count > 0)
            {
                yield return attacker.transform.DOPunchScale(Vector3.one * 0.2f, 0.25f).WaitForCompletion();
                ActionSystem.Instance.AddReaction(new AddStatusEffectGA(StatusEffectType.ARMOR, abilityValue, allies));
            }
        }
        else if (ability == EnemyAbilityType.HealAllies)
        {
            foreach (CombatantView ally in OtherEnemies(attacker)) ally.Heal(abilityValue);
        }

        if (attacker.IsBoss && attacker.SummonPending && data.BossSummon != null)
        {
            attacker.SummonPending = false;
            yield return attacker.transform.DOPunchScale(Vector3.one * 0.3f, 0.35f).WaitForCompletion();
            for (int i = 0; i < data.BossSummonCount; i++) reinforcements.Enqueue(data.BossSummon);
            SpawnReinforcements();
        }

        if (attacker.AttackPower <= 0) yield break; // support-only enemies

        yield return attacker.transform.DOMoveX(attacker.transform.position.x - 1f, 0.15f).WaitForCompletion();
        attacker.transform.DOMoveX(attacker.transform.position.x + 1f, 0.25f);

        int heat = 0;
        if (data != null)
        {
            heat = data.HeatPerHit;
            if (ability == EnemyAbilityType.HeatOnHit) heat += abilityValue;
            if (attacker.IsBoss && attacker.MaxHealth > 0)
            {
                float hpFraction = (float)attacker.CurrentHealth / attacker.MaxHealth;
                if (hpFraction <= 0.66f) heat += data.BossHeatBelow66;
                if (hpFraction <= 0.33f) attacker.AddAttack(data.BossAttackGrowthBelow33);
            }
        }

        ActionSystem.Instance.AddReaction(new DealDamageGA(attacker.AttackPower, new() { hero }));

        if (ability == EnemyAbilityType.PiercingCombo && abilityValue > 0)
        {
            ActionSystem.Instance.AddReaction(new DealDamageGA(abilityValue, new() { hero }, ignoreArmor: true));
        }
        if (ability == EnemyAbilityType.ClogCooling)
        {
            OverclockSystem.Instance.ApplyClog(1);
            Debug.Log("[Enemy] Dust Bunny clogged your fans: cards cost x2 temp next turn");
        }
        if (heat > 0) OverclockSystem.Instance.ApplyCardTemp(heat);
    }

    private List<CombatantView> OtherEnemies(EnemyView self)
    {
        List<CombatantView> others = new();
        foreach (EnemyView enemy in Enemies)
        {
            if (enemy != self && enemy.CurrentHealth > 0) others.Add(enemy);
        }
        return others;
    }

    private IEnumerator KillEnemyPerformer(KillEnemyGA killEnemyGA)
    {
        EnemyView dead = killEnemyGA.EnemyView;
        if (dead == null || !Enemies.Contains(dead)) yield break; // duplicate kill

        bool wasBonded = dead.Data != null && dead.Data.Bonded;
        yield return enemyBoardView.RemoveEnemy(dead);

        if (wasBonded)
        {
            foreach (EnemyView enemy in Enemies)
            {
                if (enemy.Data != null && enemy.Data.Bonded) enemy.Enrage();
            }
        }

        SpawnReinforcements();
        CheckWaveCleared();
    }

    public void CheckWaveCleared()
    {
        if (isChangingWave || Enemies.Count > 0 || reinforcements.Count > 0) return;

        StartCoroutine(CurrentRound >= maxRounds ? VictoryRoutine() : NextWaveRoutine());
    }

    private IEnumerator StartRoundRoutine(int roundNumber)
    {
        CurrentRound = roundNumber;
        WaveData wave = (waves != null && roundNumber - 1 < waves.Count) ? waves[roundNumber - 1] : null;
        GameSession.LastRunReachedText = $"Reached wave {CurrentRound}/{maxRounds}";

        if (roundBannerText != null)
        {
            string subtitle = wave != null && !string.IsNullOrEmpty(wave.Title) ? $"\n{wave.Title}" : "";
            roundBannerText.text = $"WAVE {CurrentRound}/{maxRounds}{subtitle}";
            roundBannerText.gameObject.SetActive(true);
        }

        yield return new WaitForSeconds(bannerSeconds);

        if (roundBannerText != null) roundBannerText.gameObject.SetActive(false);

        List<EnemyData> toSpawn = wave != null ? wave.Enemies : enemyDatas;

        reinforcements.Clear();
        if (toSpawn != null)
        {
            foreach (EnemyData data in toSpawn)
            {
                if (data != null) reinforcements.Enqueue(data);
            }
        }
        SpawnReinforcements();
    }

    private IEnumerator NextWaveRoutine()
    {
        isChangingWave = true;

        // Let whatever killed the last enemy finish first.
        yield return new WaitUntil(() => !ActionSystem.Instance.IsPerforming);

        if (CardRewardSystem.Instance == null)
        {
            Debug.LogWarning("[Rewards] No CardRewardSystem in the scene, creating one. Add it to the scene to set its card pool.");
            new GameObject("CardRewardSystem").AddComponent<CardRewardSystem>();
        }
        yield return CardRewardSystem.Instance.OfferRewards(CurrentRound);

        CardSystem.Instance.ReturnExhaustedCards();
        OverclockSystem.Instance.OnNewWave();

        yield return new WaitUntil(() => !ActionSystem.Instance.IsPerforming);
        ActionSystem.Instance.Perform(new DiscardAllCardsGA());
        yield return new WaitUntil(() => !ActionSystem.Instance.IsPerforming);
        ActionSystem.Instance.Perform(new DrawCardsGA(5));
        yield return new WaitUntil(() => !ActionSystem.Instance.IsPerforming);

        yield return StartRoundRoutine(CurrentRound + 1);
        isChangingWave = false;
    }

    private IEnumerator VictoryRoutine()
    {
        isChangingWave = true;
        yield return new WaitUntil(() => !ActionSystem.Instance.IsPerforming);
        if (roundBannerText != null)
        {
            roundBannerText.text = "SYSTEM CLEARED";
            roundBannerText.gameObject.SetActive(true);
        }
        yield return new WaitForSeconds(bannerSeconds);
        if (roundBannerText != null) roundBannerText.gameObject.SetActive(false);
        GameSession.EndRun(won: true);
    }

    private void SpawnReinforcements()
    {
        while (reinforcements.Count > 0 && enemyBoardView.HasFreeSlot)
        {
            enemyBoardView.AddEnemy(reinforcements.Dequeue(), CurrentRound);
        }
    }
}
