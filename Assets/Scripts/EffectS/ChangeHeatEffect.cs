using System.Collections.Generic;
using UnityEngine;

// Pair with NoTM, the targets are ignored.
[System.Serializable]
public class ChangeHeatEffect : Effect
{
    [SerializeField, Tooltip("Negative cools the player down.")] private int tempChange;
    [SerializeField, Tooltip("Negative lowers the overclock level.")] private int overclockChange;

    public override GameAction GetGameAction(List<CombatantView> targets) => new ChangeHeatGA(tempChange, overclockChange);

    public override string Describe(string target)
    {
        List<string> parts = new();
        if (tempChange < 0) parts.Add($"Cool {-tempChange} temp");
        else if (tempChange > 0) parts.Add($"+{tempChange} temp");

        if (overclockChange != 0)
        {
            string sign = overclockChange > 0 ? "+" : "";
            parts.Add($"{sign}{overclockChange} OC level");
        }
        return string.Join(", ", parts);
    }
}
