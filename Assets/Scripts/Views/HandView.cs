using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;

public class HandView : MonoBehaviour
{
    [SerializeField] private SplineContainer splineContainer;
    [SerializeField, Range(0.3f, 1f), Tooltip("Size of cards in the hand. 1 = prefab size.")]
    private float cardScale = 0.6f;
    [SerializeField, Tooltip("Moves the whole hand up (+) or down (-) in world units, so it doesn't cover the hero and enemies.")]
    private float handYOffset = -0.5f;
    [SerializeField, Range(0.04f, 0.2f), Tooltip("Gap between cards along the hand curve (fraction of the curve).")]
    private float cardSpacing = 0.09f;

    private readonly List<CardView> cards = new();

    public float CardScale => cardScale;

    public IEnumerator AddCard(CardView cardView)
    {
        cards.Add(cardView);
        yield return UpdateCardPositions(0.15f);
    }

    public CardView RemoveCard(Card card)
    {
        CardView cardView = GetCardView(card);
        if (cardView == null) return null;
        cards.Remove(cardView);
        StartCoroutine(UpdateCardPositions(0.15f));
        return cardView;
    }

    private CardView GetCardView(Card card) => cards.FirstOrDefault(cardView => cardView.Card == card);

    private IEnumerator UpdateCardPositions(float duration)
    {
        if (cards.Count == 0) yield break;
        float firstCardT = 0.5f - (cards.Count - 1) * cardSpacing / 2;
        Spline spline = splineContainer.Spline;
        Vector3 offset = transform.position + Vector3.up * handYOffset;
        for (int i = 0; i < cards.Count; i++)
        {
            float t = firstCardT + i * cardSpacing;
            Vector3 splinePosition = spline.EvaluatePosition(t);
            Vector3 forward = spline.EvaluateTangent(t);
            Vector3 up = SplineUtility.EvaluateUpVector(spline, t);
            Quaternion rotation = Quaternion.LookRotation(-up, Vector3.Cross(-up, forward).normalized);
            // Nudge each card slightly toward the camera so later cards draw on top.
            cards[i].transform.DOMove(splinePosition + offset + 0.01f * i * Vector3.back, duration);
            cards[i].transform.DORotate(rotation.eulerAngles, duration);
            cards[i].transform.DOScale(cardScale, duration);
        }
        yield return new WaitForSeconds(duration);
    }
}
