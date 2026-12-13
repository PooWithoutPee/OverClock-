using System.Collections.Generic;
using UnityEngine;

// Meltdown. By the time this runs the card's own temp cost has already been added,
// and DamageSystem still applies the overclock multiplier on top.
[System.Serializable]
public class TempScaledDamageEffect : Effect
{
    [SerializeField] private float damagePerTemp = 0.4f;

    public override GameAction GetGameAction(List<CombatantView> targets)
    {
        int damage = Mathf.RoundToInt(OverclockSystem.Instance.CurrentTemp * damagePerTemp);
        return new DealDamageGA(damage, targets);
    }

    public override string Describe(string target)
    {
        string toWhom = target == "the target" || string.IsNullOrEmpty(target) ? "" : $" to {target}";
        return $"Deal {Mathf.RoundToInt(damagePerTemp * 100)}% of your temp as damage{toWhom}";
    }
}
