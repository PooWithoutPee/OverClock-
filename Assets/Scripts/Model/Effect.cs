using System.Collections.Generic;

[System.Serializable]
public abstract class Effect
{
    public abstract GameAction GetGameAction(List<CombatantView> targets);

    // Card text for this effect. target comes from TargetMode.Describe ("all enemies", "yourself"...)
    // and is null when there are no targets. Returning null/empty leaves the line off the card.
    public virtual string Describe(string target) => null;
}
