using System.Collections.Generic;

public class DealDamageGA : GameAction
{
    public int Amount { get; private set; }
    public List<CombatantView> Targets { get; private set; }
    public bool ApplyOverclock { get; private set; }
    public bool IgnoreArmor { get; private set; }

    public DealDamageGA(int amount, List<CombatantView> targets, bool applyOverclock = true, bool ignoreArmor = false)
    {
        Amount = amount;
        Targets = targets;
        ApplyOverclock = applyOverclock;
        IgnoreArmor = ignoreArmor;
    }
}
