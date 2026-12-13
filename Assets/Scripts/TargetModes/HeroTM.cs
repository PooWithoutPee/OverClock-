using System.Collections.Generic;

public class HeroTM : TargetMode
{
    public override List<CombatantView> GetTargets() => new() { HeroSystem.Instance.HeroView };

    public override string Describe() => "yourself";
}
