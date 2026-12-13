using TMPro;
using UnityEngine;

public class EnemyView : CombatantView
{
    [SerializeField] private TMP_Text attackText;

    [Header("Round scaling")]
    [SerializeField] private float healthGrowthPerRound = 0.08f; // wave 11 = x1.8
    [SerializeField] private float attackGrowthPerRound = 0.06f; // wave 11 = x1.6

    [Header("Boss")]
    [Tooltip("Boss can never lose more than this fraction of its max HP from one hit " +
             "(stops the Cranked-to-11 burst from one-shotting it).")]
    [SerializeField, Range(0.05f, 1f)] private float bossMaxHitFraction = 0.25f;
    [Tooltip("Boss sprite tint once it reaches its last phase (33% HP).")]
    [SerializeField] private Color bossEnragedTint = new(1f, 0.55f, 0.55f, 1f);

    public EnemyData Data { get; private set; }
    public int AttackPower { get; set; }
    public bool IsBoss => Data != null && (Data.IsBoss || Data.Ability == EnemyAbilityType.Boss);
    public bool SummonPending { get; set; }
    public int TurnsTaken { get; set; }

    private bool hasReachedHalf;
    private bool isEnraged;
    private Vector3 spriteBaseLocalPos;
    private float nextJitterTime;

    public void Setup(EnemyData enemyData, int round = 1)
    {
        Data = enemyData;
        int wavesIn = round - 1;
        int scaledHealth = Mathf.Max(1, Mathf.RoundToInt(enemyData.Health * (1f + wavesIn * healthGrowthPerRound)));
        AttackPower = Mathf.RoundToInt(enemyData.AttackPower * (1f + wavesIn * attackGrowthPerRound));

        SetupBase(scaledHealth, enemyData.Image);
        hasReachedHalf = false;
        isEnraged = false;
        SummonPending = false;
        TurnsTaken = 0;
        if (SpriteRenderer != null) spriteBaseLocalPos = SpriteRenderer.transform.localPosition;

        if (enemyData.StartingArmor > 0 && GetStatusEffectStacks(StatusEffectType.ARMOR) == 0)
        {
            AddStatusEffect(StatusEffectType.ARMOR, enemyData.StartingArmor);
        }
        UpdateAttackText();
    }

    public void UpdateAttackText()
    {
        if (attackText == null) return;
        attackText.text = AttackPower <= 0 ? "SUPPORT" : $"ATK: {AttackPower}";
    }

    public void AddAttack(int amount)
    {
        AttackPower += amount;
        UpdateAttackText();
    }

    // Bonded partner died.
    public void Enrage()
    {
        AttackPower = Mathf.RoundToInt(AttackPower * 1.5f);
        UpdateAttackText();
        PlayHitFlash();
    }

    protected override int ModifyIncomingDamage(int damageAmount)
    {
        if (!IsBoss) return damageAmount;
        int cap = Mathf.Max(1, Mathf.RoundToInt(MaxHealth * bossMaxHitFraction));
        return Mathf.Min(damageAmount, cap);
    }

    protected override void OnDamaged()
    {
        if (!IsBoss || CurrentHealth <= 0) return;

        if (!hasReachedHalf && CurrentHealth <= MaxHealth / 2)
        {
            hasReachedHalf = true;
            if (Data.BossSummon != null) SummonPending = true;
        }
        if (!isEnraged && CurrentHealth <= MaxHealth * 0.33f)
        {
            isEnraged = true;
            SetBaseColor(bossEnragedTint);
            Debug.Log("[Boss] Final phase: attack grows every turn");
        }
    }

    // Pop-up Virus glitch.
    private void Update()
    {
        if (Data == null || !Data.GlitchJitter || SpriteRenderer == null) return;
        if (Time.time < nextJitterTime) return;

        // Hard snaps rather than smooth motion; that's what sells it as a glitch.
        nextJitterTime = Time.time + Random.Range(0.03f, 0.12f);
        Vector3 offset = Random.value < 0.15f
            ? new Vector3(Random.Range(-0.25f, 0.25f), 0f, 0f) // horizontal tear
            : (Vector3)(Random.insideUnitCircle * 0.06f);
        SpriteRenderer.transform.localPosition = spriteBaseLocalPos + offset;
    }
}
