using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class AddStatusEffectEffect : Effect
{
    [SerializeField] private StatusEffectType statusEffectType;
    [SerializeField] private int stackCount;

    public override GameAction GetGameAction(List<CombatantView> targets)
        => new AddStatusEffectGA(statusEffectType, stackCount, targets);

    public override string Describe(string target)
    {
        if (stackCount == 0) return null;
        string status = statusEffectType.ToString().ToLower();
        return target == "yourself"
            ? $"Gain {stackCount} {status}"
            : $"Give {target ?? "the target"} {stackCount} {status}";
    }
}
