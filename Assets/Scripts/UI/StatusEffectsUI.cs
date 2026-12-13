using System.Collections.Generic;
using UnityEngine;

public class StatusEffectsUI : MonoBehaviour
{
    [SerializeField] private StatusEffectUI statusEffectUIPrefab;
    [SerializeField] private Sprite armorSprite, burnSprite;

    private readonly Dictionary<StatusEffectType, StatusEffectUI> icons = new();

    public void UpdateStatusEffectUI(StatusEffectType statusEffectType, int stackCount)
    {
        if (stackCount == 0)
        {
            if (icons.TryGetValue(statusEffectType, out StatusEffectUI icon))
            {
                icons.Remove(statusEffectType);
                Destroy(icon.gameObject);
            }
            return;
        }

        if (!icons.TryGetValue(statusEffectType, out StatusEffectUI existing))
        {
            existing = Instantiate(statusEffectUIPrefab, transform);
            icons.Add(statusEffectType, existing);
        }
        existing.Set(GetSprite(statusEffectType), stackCount);
    }

    private Sprite GetSprite(StatusEffectType statusEffectType) => statusEffectType switch
    {
        StatusEffectType.ARMOR => armorSprite,
        _ => null,
    };
}
