using UnityEngine;

[CreateAssetMenu(menuName = "Data/Enemy")]
public class EnemyData : ScriptableObject
{
    [field: SerializeField] public Sprite Image { get; private set; }
    [field: SerializeField] public int Health { get; private set; }
    [field: SerializeField] public int AttackPower { get; private set; }

    [field: Header("Special")]
    [field: SerializeField, Tooltip("Temp added to the player every time this enemy hits (heater enemy, e.g. 10).")]
    public int HeatPerHit { get; private set; }
    [field: SerializeField, Tooltip("Armor the enemy spawns with (elite shield).")]
    public int StartingArmor { get; private set; }

    [field: Header("Special behaviour")]
    [field: SerializeField] public EnemyAbilityType Ability { get; private set; } = EnemyAbilityType.None;
    [field: SerializeField, Tooltip("Armor given (ShieldAllies), heal amount (HealAllies) or electric damage (PiercingCombo).")]
    public int AbilityValue { get; private set; }

    [field: Header("Flavour")]
    [field: SerializeField, Tooltip("Pop-up Virus: sprite jitters and glitches constantly.")]
    public bool GlitchJitter { get; private set; }
    [field: SerializeField, Tooltip("Tiana + Giant Robot: when a bonded ally dies, this enemy gets +50% ATK.")]
    public bool Bonded { get; private set; }

    [field: Header("Boss phases")]
    [field: SerializeField] public bool IsBoss { get; private set; }
    [field: SerializeField, Tooltip("At or below 66% HP, each hit also adds this much temp.")]
    public int BossHeatBelow66 { get; private set; } = 10;
    [field: SerializeField, Tooltip("At or below 33% HP, attack goes up by this much every turn.")]
    public int BossAttackGrowthBelow33 { get; private set; } = 2;
    [field: SerializeField, Tooltip("Enemy the boss summons once when it drops to half HP (Pop-up Virus). Empty = no summon.")]
    public EnemyData BossSummon { get; private set; }
    [field: SerializeField] public int BossSummonCount { get; private set; } = 2;
}
