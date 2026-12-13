using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Source of truth for temperature and overclock level; OCBar and TempBar just read from here.
public class OverclockSystem : Singleton<OverclockSystem>
{
    [Header("Temperature")]
    [SerializeField] private int maxTemp = 100;
    [SerializeField] private int endTurnCooldown = 50;

    [Header("Overclock")]
    [SerializeField] private int startOCLevel = 1;
    [SerializeField] private int maxOCLevel = 11;
    [SerializeField] private float damagePerLevel = 0.1f;
    [Tooltip("Damage dealt once to every enemy on the field when overclock reaches max level.")]
    [SerializeField] private int maxOverclockBurstDamage = 1000;
    [Tooltip("Off = overclock carries across all 11 waves. On = it goes back to the start level after each wave.")]
    [SerializeField] private bool resetOverclockEachWave = false;
    [Tooltip("Overclock goes up by 1 every this many end turns (1 = every turn).")]
    [Min(1)]
    [SerializeField] private int endTurnsPerOCLevel = 3;

    [Header("Clog (Dust Bunny)")]
    [SerializeField] private int clogTempMultiplier = 2;

    [Header("HUD References (optional, TempBar can show temp instead)")]
    [SerializeField] private Slider tempSlider;
    [SerializeField] private TMP_Text tempText;

    public int CurrentTemp { get; private set; }
    public int MaxTemp => maxTemp;
    public int CurrentOCLevel { get; private set; }
    public int MaxOCLevel => maxOCLevel;
    public bool IsClogged => clogTurns > 0;

    private int clogTurns;
    private int endTurnsSinceOC;

    protected override void Awake()
    {
        base.Awake();
        CurrentOCLevel = Mathf.Clamp(startOCLevel, 1, maxOCLevel);
    }

    private void OnEnable()
    {
        ActionSystem.SubscribeReaction<EnemyTurnGA>(OnEndTurn, ReactionTiming.PRE);
        ActionSystem.AttachPerformer<ChangeHeatGA>(ChangeHeatPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.UnsubscribeReaction<EnemyTurnGA>(OnEndTurn, ReactionTiming.PRE);
        ActionSystem.DetachPerformer<ChangeHeatGA>();
    }

    private void Start()
    {
        UpdateHUD();
    }

    public void AddOverclock(int amount)
    {
        int before = CurrentOCLevel;
        CurrentOCLevel = Mathf.Clamp(CurrentOCLevel + amount, 1, maxOCLevel);
        if (CurrentOCLevel == before) return;
        Debug.Log($"[Overclock] Level {CurrentOCLevel}/{maxOCLevel}, damage x{GetDamageMultiplier():0.0}");

        if (CurrentOCLevel >= maxOCLevel && before < maxOCLevel) CrankedTo11();
    }

    // Hitting max OC doesn't kill the player, it drops them to 1 HP and blasts the board once.
    private void CrankedTo11()
    {
        HeroView hero = HeroSystem.Instance != null ? HeroSystem.Instance.HeroView : null;
        if (hero != null) hero.SetHealth(1);

        if (EnemySystem.Instance == null || EnemySystem.Instance.Enemies.Count == 0) return;

        List<CombatantView> targets = new(EnemySystem.Instance.Enemies);
        ActionSystem.Instance.AddReaction(new DealDamageGA(maxOverclockBurstDamage, targets, applyOverclock: false));
        Debug.Log($"[Overclock] Cranked to 11! {maxOverclockBurstDamage} damage to {targets.Count} enemies");
    }

    public int GetTempCost(Card card)
    {
        int cost = card.TempCost;
        if (cost > 0 && IsClogged) cost *= clogTempMultiplier;
        return cost;
    }

    private void OnEndTurn(EnemyTurnGA enemyTurnGA)
    {
        // Ticks down before the enemies act, so a Dust Bunny attacking this turn re-applies it for the next one.
        if (clogTurns > 0) clogTurns--;

        CurrentTemp = Mathf.Max(0, CurrentTemp - endTurnCooldown);
        UpdateHUD();

        endTurnsSinceOC++;
        if (endTurnsSinceOC >= endTurnsPerOCLevel)
        {
            endTurnsSinceOC = 0;
            AddOverclock(1);
        }
    }

    private IEnumerator ChangeHeatPerformer(ChangeHeatGA changeHeatGA)
    {
        if (changeHeatGA.TempChange != 0) ApplyCardTemp(changeHeatGA.TempChange);
        AddOverclock(changeHeatGA.OverclockChange);
        yield return null;
    }

    public bool CanPlayCard(Card card)
    {
        if (CurrentOCLevel < card.RequiredOCLevel) return false;
        int cost = GetTempCost(card);
        return cost <= 0 || CurrentTemp + cost <= maxTemp;
    }

    public void ApplyCardTemp(int tempChange)
    {
        CurrentTemp = Mathf.Clamp(CurrentTemp + tempChange, 0, maxTemp);
        UpdateHUD();
    }

    public void AddHeat(int amount) => ApplyCardTemp(amount);

    // Clearing a wave cools you down like an end turn would, but doesn't advance overclock.
    public void OnNewWave()
    {
        CurrentTemp = Mathf.Max(0, CurrentTemp - endTurnCooldown);
        UpdateHUD();
        if (resetOverclockEachWave)
        {
            CurrentOCLevel = Mathf.Clamp(startOCLevel, 1, maxOCLevel);
            endTurnsSinceOC = 0;
        }
        clogTurns = 0;
    }

    public void ApplyClog(int turns = 1)
    {
        clogTurns = Mathf.Max(clogTurns, turns);
    }

    // With the default 0.1: OC 1 = x1.1, OC 11 = x2.1.
    public float GetDamageMultiplier() => 1f + CurrentOCLevel * damagePerLevel;

    private void UpdateHUD()
    {
        if (tempSlider != null)
        {
            tempSlider.maxValue = maxTemp;
            tempSlider.value = CurrentTemp;
        }
        if (tempText != null) tempText.text = $"{CurrentTemp}°/{maxTemp}°";
    }
}
