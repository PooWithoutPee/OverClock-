using System.Collections.Generic;
using UnityEngine;

public class Card
{
    private readonly CardData data;

    public Card(CardData cardData)
    {
        data = cardData;
        Temp = cardData.Temp;
    }

    public string Title => data.name;
    public Sprite Image => data.Image;
    public CardRarity Rarity => data.Rarity;
    public bool Exhaust => data.Exhaust;
    public int RequiredOCLevel => data.RequiredOCLevel;
    public int Temp { get; private set; }

    // CardData has both Temp and TempCost; TempCost wins when set so the card face,
    // the play check and the temp bar all use the same number.
    public int TempCost => data.TempCost != 0 ? data.TempCost : data.Temp;

    public Effect ManualTargetEffect => data.ManualTargetEffect;
    public List<AutoTargetEffect> OtherEffects => data.OtherEffects;

    public string Description
    {
        get
        {
            if (data.UseWrittenDescription) return data.Description;
            string generated = data.BuildDescription();
            return string.IsNullOrEmpty(generated) ? data.Description : generated;
        }
    }
}
