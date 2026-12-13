using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardSystem : Singleton<CardSystem>
{
    [SerializeField] private HandView handView;
    [SerializeField] private Transform drawPilePoint;
    [SerializeField] private Transform discardPilePoint;
    [SerializeField, Tooltip("Most cards the hand can hold.")] private int maxHandSize = 5;

    // The discard pile only goes back into the draw pile once the draw pile is empty,
    // so every card comes up once per cycle.
    private readonly List<Card> drawPile = new();
    private readonly List<Card> discardPile = new();
    private readonly List<Card> hand = new();
    private readonly List<Card> exhaustPile = new(); // back in the deck next wave

    private bool isProcessingTurnEnd;

    public int DrawPileCount => drawPile.Count;
    public int DiscardPileCount => discardPile.Count;

    void OnEnable()
    {
        ActionSystem.AttachPerformer<DrawCardsGA>(DrawCardsPerformer);
        ActionSystem.AttachPerformer<DiscardAllCardsGA>(DiscardAllCardsPerformer);
        ActionSystem.AttachPerformer<PlayCardGA>(PlayCardPerformer);
        ActionSystem.SubscribeReaction<EnemyTurnGA>(EnemyTurnPostReaction, ReactionTiming.POST);
    }

    void OnDisable()
    {
        ActionSystem.DetachPerformer<DrawCardsGA>();
        ActionSystem.DetachPerformer<DiscardAllCardsGA>();
        ActionSystem.DetachPerformer<PlayCardGA>();
        ActionSystem.UnsubscribeReaction<EnemyTurnGA>(EnemyTurnPostReaction, ReactionTiming.POST);
    }

    public void Setup(List<CardData> deckData)
    {
        drawPile.Clear();
        discardPile.Clear();
        hand.Clear();
        exhaustPile.Clear();
        foreach (var cardData in deckData)
        {
            if (cardData != null) drawPile.Add(new Card(cardData));
        }
    }

    private IEnumerator DrawCardsPerformer(DrawCardsGA drawCardsGA)
    {
        int freeSlots = Mathf.Max(0, maxHandSize - hand.Count);
        int toDraw = Mathf.Min(drawCardsGA.Amount, freeSlots);
        for (int i = 0; i < toDraw; i++)
        {
            if (drawPile.Count == 0) ReshuffleDiscardIntoDrawPile();
            if (drawPile.Count == 0) break; // everything left is in hand or exhausted
            yield return DrawCard();
        }
        LogPiles("drew");
        isProcessingTurnEnd = false;
    }

    private IEnumerator DiscardAllCardsPerformer(DiscardAllCardsGA discardAllCardsGA)
    {
        CardViewHoverSystem.Instance.Hide();

        foreach (Card card in hand)
        {
            discardPile.Add(card);
            CardView cardView = handView.RemoveCard(card);
            if (cardView != null) yield return DiscardCard(cardView);
        }
        hand.Clear();
    }

    private IEnumerator PlayCardPerformer(PlayCardGA playCardGA)
    {
        CardViewHoverSystem.Instance.Hide();

        Card card = playCardGA.Card;
        hand.Remove(card);
        if (card.Exhaust) exhaustPile.Add(card);
        else discardPile.Add(card);

        CardView cardView = handView.RemoveCard(card);
        if (cardView != null) yield return DiscardCard(cardView);

        OverclockSystem.Instance.ApplyCardTemp(OverclockSystem.Instance.GetTempCost(card));

        if (playCardGA.ManualTarget != null && card.ManualTargetEffect != null)
        {
            ActionSystem.Instance.AddReaction(new PerformEffectGA(card.ManualTargetEffect, new() { playCardGA.ManualTarget }));
        }

        if (card.OtherEffects == null) yield break;
        foreach (AutoTargetEffect autoEffect in card.OtherEffects)
        {
            if (autoEffect == null || autoEffect.Effect == null || autoEffect.TargetMode == null)
            {
                Debug.LogWarning($"[Card] {card.Title}: an Other Effects entry is missing its Effect or Target Mode, skipping it.");
                continue;
            }
            ActionSystem.Instance.AddReaction(new PerformEffectGA(autoEffect.Effect, autoEffect.TargetMode.GetTargets()));
        }
    }

    private void EnemyTurnPostReaction(EnemyTurnGA enemyTurnGA)
    {
        if (isProcessingTurnEnd) return;
        isProcessingTurnEnd = true;

        ActionSystem.Instance.AddReaction(new DiscardAllCardsGA());
        ActionSystem.Instance.AddReaction(new DrawCardsGA(maxHandSize));
    }

    // Straight into the draw pile so a new reward can show up before the next reshuffle.
    public void AddCardToDeck(CardData cardData)
    {
        if (cardData == null) return;
        drawPile.Add(new Card(cardData));
    }

    public void ReturnExhaustedCards()
    {
        drawPile.AddRange(exhaustPile);
        exhaustPile.Clear();
    }

    private IEnumerator DrawCard()
    {
        if (drawPile.Count == 0) yield break;

        // Random pick instead of shuffling; same odds.
        Card card = drawPile.Draw();

        hand.Add(card);
        CardView cardView = CardViewCreator.Instance.CreateCardView(card, drawPilePoint.position, drawPilePoint.rotation, handView.CardScale);
        yield return handView.AddCard(cardView);
    }

    private void ReshuffleDiscardIntoDrawPile()
    {
        if (discardPile.Count == 0) return;
        Debug.Log($"[Deck] Draw pile empty, shuffling {discardPile.Count} discarded cards back in.");
        drawPile.AddRange(discardPile);
        discardPile.Clear();
    }

    private void LogPiles(string what)
    {
        Debug.Log($"[Deck] {what}: hand {hand.Count}, draw {drawPile.Count}, discard {discardPile.Count}, exhausted {exhaustPile.Count}");
    }

    private IEnumerator DiscardCard(CardView cardView)
    {
        if (cardView == null) yield break;

        cardView.transform.DOKill();
        cardView.transform.DOScale(Vector3.zero, 0.15f);
        yield return cardView.transform.DOMove(discardPilePoint.position, 0.15f).WaitForCompletion();
        Destroy(cardView.gameObject);
    }
}