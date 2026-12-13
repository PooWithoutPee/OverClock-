using System.Collections.Generic;

public class PerformEffectGA : GameAction
{
    public Effect Effect { get; set; }
    public List<CombatantView> Targets { get; set; }

    public PerformEffectGA(Effect effect, List<CombatantView> targets)
    {
        Effect = effect;
        // Copy, so later changes to the source list (enemies dying) don't change who this hits.
        Targets = targets == null ? null : new(targets);
    }
}
