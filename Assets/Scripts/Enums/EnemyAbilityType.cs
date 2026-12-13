// Heat on hit and boss phases also have their own fields on EnemyData ("Heat Per Hit", "Is Boss").
public enum EnemyAbilityType
{
    None,
    ClogCooling,     // Dust Bunny: cards cost double temp next turn
    HeatOnHit,       // legacy, same as Heat Per Hit using AbilityValue
    ShieldAllies,    // Surge Protector: armor to every other enemy; skips its attack when ATK is 0
    PiercingCombo,   // Giant Robot: follow-up hit of AbilityValue that ignores armor
    HealAllies,      // Tiana
    Boss
}
