using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/Card")]
public class CardData : ScriptableObject
{
    [field: SerializeField, TextArea, Tooltip("Only shown if 'Use Written Description' is ticked. Otherwise the card text is built from the effects below.")]
    public string Description { get; private set; }
    [field: SerializeField, Tooltip("Tick to show the Description above instead of the text built from the effects.")]
    public bool UseWrittenDescription { get; private set; }
    [field: SerializeField] public int Mana { get; private set; }
    [field: SerializeField] public int Temp { get; private set; }
    [field: SerializeField] public Sprite Image { get; private set; }
    [field: SerializeReference] public Effect ManualTargetEffect { get; private set; } = null;
    [field: SerializeField] public List<AutoTargetEffect> OtherEffects { get; private set; }
    [field: SerializeField] public int TempCost { get; private set; }
    [field: SerializeField] public int RequiredOCLevel { get; private set; }
    [field: SerializeField] public CardRarity Rarity { get; private set; } = CardRarity.Common;
    [field: SerializeField, Tooltip("Once played, the card leaves the deck until the next wave (once per fight).")]
    public bool Exhaust { get; private set; }

    public string BuildDescription()
    {
        List<string> lines = new();
        if (ManualTargetEffect != null) AddIfNotBlank(lines, ManualTargetEffect.Describe("the target"));
        if (OtherEffects != null)
        {
            foreach (AutoTargetEffect entry in OtherEffects)
            {
                if (entry == null || entry.Effect == null || entry.TargetMode == null) continue;
                AddIfNotBlank(lines, entry.Effect.Describe(entry.TargetMode.Describe()));
            }
        }
        if (RequiredOCLevel > 0) lines.Add($"Needs OC {RequiredOCLevel}");
        if (Exhaust) lines.Add("Exhaust");
        return lines.Count > 0 ? string.Join(".\n", lines) + "." : "";
    }

    private static void AddIfNotBlank(List<string> lines, string text)
    {
        if (!string.IsNullOrWhiteSpace(text)) lines.Add(text);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (UseWrittenDescription) return;
        string built = BuildDescription();
        if (!string.IsNullOrEmpty(Description) && Description.Trim() != built.Trim())
            Debug.Log($"[CardText] {name}: shows \"{built.Replace("\n", " ")}\" (written text \"{Description}\" is ignored).", this);
    }
#endif
}
