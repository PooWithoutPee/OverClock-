using System.Collections.Generic;

[System.Serializable]
public abstract class TargetMode
{
    public abstract List<CombatantView> GetTargets();

    // Used in card text, e.g. "all enemies". Null means there's no target to mention.
    public virtual string Describe() => null;
}
