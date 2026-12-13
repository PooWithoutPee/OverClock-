using UnityEngine;
using DG.Tweening;

public class CardViewCreator : Singleton<CardViewCreator>
{
    [SerializeField] private CardView cardsViewPrefab;

    public CardView CreateCardView(Card card, Vector3 position, Quaternion rotation, float scale = 1f)
    {
        CardView cardView = Instantiate(cardsViewPrefab, position, rotation);
        cardView.transform.localScale = Vector3.zero;
        cardView.transform.DOScale(Vector3.one * scale, 0.15f);
        cardView.Setup(card);
        return cardView;
    }
}
