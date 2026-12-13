using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DealDamageEffect : Effect
{
    [SerializeField] private int damageAmount;

    public override GameAction GetGameAction(List<CombatantView> targets) => new DealDamageGA(damageAmount, targets);

    public override string Describe(string target)
    {
        if (damageAmount <= 0) return null;
        if (target == "yourself") return $"Take {damageAmount} damage";
        if (target == "the target" || string.IsNullOrEmpty(target)) return $"Deal {damageAmount} damage";
        return $"Deal {damageAmount} damage to {target}";
    }
}
