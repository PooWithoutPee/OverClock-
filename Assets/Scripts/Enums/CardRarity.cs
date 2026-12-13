using UnityEngine;

public enum CardRarity { Common, Uncommon, Rare, Legendary }

public static class CardRarityColors
{
    public static Color Get(CardRarity rarity) => rarity switch
    {
        CardRarity.Uncommon => new Color(0.30f, 0.80f, 0.35f),
        CardRarity.Rare => new Color(0.30f, 0.55f, 1.00f),
        CardRarity.Legendary => new Color(1.00f, 0.78f, 0.20f),
        _ => new Color(0.70f, 0.70f, 0.70f),
    };
}
