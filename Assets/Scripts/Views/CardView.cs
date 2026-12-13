using UnityEngine;
using TMPro;
using DG.Tweening;

public class CardView : MonoBehaviour
{
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text temp;
    [SerializeField] private SpriteRenderer imageSR;
    [Tooltip("Optional: the card's frame sprite, tinted by rarity.")]
    [SerializeField] private SpriteRenderer frameSR;
    [SerializeField] private GameObject wrapper;
    [SerializeField] private LayerMask dropLayer;

    public Card Card { get; private set; }

    private Vector3 dragStartPosition;
    private Quaternion dragStartRotation;

    // Mouse up can arrive without a matching mouse down on this card (e.g. the press was rejected),
    // so only finish what this card actually started.
    private bool isDragging;
    private bool isTargeting;

    public void Setup(Card card)
    {
        Card = card;
        title.text = card.Title;
        description.text = card.Description;
        temp.text = card.TempCost.ToString();
        imageSR.sprite = card.Image;
        if (frameSR != null) frameSR.color = CardRarityColors.Get(card.Rarity);
    }

    void OnMouseEnter()
    {
        if (!Interactions.Instance.PlayerCanHover()) return;
        wrapper.SetActive(false);
        CardViewHoverSystem.Instance.Show(Card, new Vector3(transform.position.x, -2, 0));
    }

    void OnMouseExit()
    {
        if (!Interactions.Instance.PlayerCanHover()) return;
        CardViewHoverSystem.Instance.Hide();
        wrapper.SetActive(true);
    }

    private void OnMouseDown()
    {
        if (!Interactions.Instance.PlayerCanInteract())
        {
            Debug.Log("[Card] Can't pick a card while an action is still playing.");
            return;
        }

        OverclockSystem overclock = OverclockSystem.Instance;
        if (!overclock.CanPlayCard(Card))
        {
            Debug.Log($"[Card] {Card.Title} blocked: temp {overclock.CurrentTemp}+{Card.TempCost}/{overclock.MaxTemp}, OC {overclock.CurrentOCLevel}/{Card.RequiredOCLevel} needed.");
            transform.DOKill(true);
            transform.DOShakePosition(0.2f, 0.15f);
            return;
        }

        if (Card.ManualTargetEffect != null)
        {
            isTargeting = true;
            ManualTargetSystem.Instance.StartTargeting(transform.position);
            return;
        }

        isDragging = true;
        Interactions.Instance.PlayerIsDragging = true;
        wrapper.SetActive(true);
        CardViewHoverSystem.Instance.Hide();
        dragStartPosition = transform.position;
        dragStartRotation = transform.rotation;
        transform.rotation = Quaternion.identity;
        transform.position = MouseUtil.GetMousePositionInWorldSpace(-1);
    }

    private void OnMouseDrag()
    {
        if (!isDragging) return;
        transform.position = MouseUtil.GetMousePositionInWorldSpace(-1);
    }

    private void OnMouseUp()
    {
        if (isTargeting)
        {
            isTargeting = false;
            EnemyView target = ManualTargetSystem.Instance.EndTargeting(MouseUtil.GetMousePositionInWorldSpace(-1));
            if (target != null && CanPlayNow())
            {
                ActionSystem.Instance.Perform(new PlayCardGA(Card, target));
            }
            return;
        }

        if (!isDragging) return;
        isDragging = false;
        Interactions.Instance.PlayerIsDragging = false;

        bool droppedOnBoard = CanPlayNow()
            && Physics.Raycast(transform.position, Vector3.forward, out RaycastHit _, 10f, dropLayer);

        if (droppedOnBoard)
        {
            ActionSystem.Instance.Perform(new PlayCardGA(Card));
        }
        else
        {
            transform.position = dragStartPosition;
            transform.rotation = dragStartRotation;
        }
    }

    private bool CanPlayNow() => Interactions.Instance.PlayerCanInteract() && OverclockSystem.Instance.CanPlayCard(Card);
}
