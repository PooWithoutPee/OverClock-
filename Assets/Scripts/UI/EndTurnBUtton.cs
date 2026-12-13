using System;
using UnityEngine;

public class EndTurnBUtton : MonoBehaviour
{
    public static event Action OnTurnEnded;

    [SerializeField, Tooltip("Pin the button to the bottom-right corner of the screen, so it stays visible at any Game view size.")]
    private bool pinToBottomRight = true;
    [SerializeField] private Vector2 cornerMargin = new(40, 40);

    void Awake()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling(); // draw over the rest of the canvas

        if (pinToBottomRight && transform is RectTransform rect)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(1, 0);
            rect.anchoredPosition = new Vector2(-cornerMargin.x, cornerMargin.y);
        }
    }

    public void OnClick()
    {
        if (ActionSystem.Instance.IsPerforming) return;

        OnTurnEnded?.Invoke();
        ActionSystem.Instance.Perform(new EnemyTurnGA());
    }
}
