using System.Collections.Generic;

public class AllEnemiesTM : TargetMode
{
    public override List<CombatantView> GetTargets() => new(EnemySystem.Instance.Enemies);

    public override string Describe() => "all enemies";
}
