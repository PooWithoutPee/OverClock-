using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// The pick screen is built in code, so the only scene setup is this component and its card pool.
public class CardRewardSystem : Singleton<CardRewardSystem>
{
    [Header("Reward pool")]
    [SerializeField] private List<CardData> cardPool = new();
    [SerializeField] private int choices = 3;

    [Header("Rarity weights")]
    [SerializeField] private float commonWeight = 60f;
    [SerializeField] private float uncommonWeight = 28f;
    [SerializeField] private float rareWeight = 10f;
    [SerializeField] private float legendaryWeight = 2f;

    [Header("Look (optional)")]
    [SerializeField] private TMP_FontAsset font; // falls back to the TMP default

    public bool IsOpen { get; private set; }
    public int PoolCount => cardPool.Count;

    private GameObject screen;
    private bool hasPicked;

#if UNITY_EDITOR
    private void Reset() => FillPoolFromProject();
    private void OnValidate() { if (cardPool.Count == 0) FillPoolFromProject(); }

    // Also called by Editor/CardRewardBuildFill.cs so builds get a filled pool.
    public void FillPoolFromProject()
    {
        cardPool.Clear();
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:CardData"))
        {
            CardData card = UnityEditor.AssetDatabase.LoadAssetAtPath<CardData>(UnityEditor.AssetDatabase.GUIDToAssetPath(guid));
            if (card != null) cardPool.Add(card);
        }
    }
#endif

    public List<CardData> RollRewards(int count)
    {
        List<CardData> picks = new();
        for (int i = 0; i < count; i++)
        {
            CardRarity rarity = RollRarity();
            // Fall back to any rarity when that tier has nothing left to offer.
            List<CardData> candidates = cardPool.FindAll(c => c != null && c.Rarity == rarity && !picks.Contains(c));
            if (candidates.Count == 0) candidates = cardPool.FindAll(c => c != null && !picks.Contains(c));
            if (candidates.Count == 0) break;
            picks.Add(candidates[Random.Range(0, candidates.Count)]);
        }
        return picks;
    }

    private CardRarity RollRarity()
    {
        float roll = Random.Range(0f, commonWeight + uncommonWeight + rareWeight + legendaryWeight);
        if ((roll -= commonWeight) < 0) return CardRarity.Common;
        if ((roll -= uncommonWeight) < 0) return CardRarity.Uncommon;
        if ((roll -= rareWeight) < 0) return CardRarity.Rare;
        return CardRarity.Legendary;
    }

    public IEnumerator OfferRewards(int clearedWave)
    {
#if UNITY_EDITOR
        if (cardPool.Count == 0) FillPoolFromProject();
#endif
        List<CardData> rewards = RollRewards(choices);
        if (rewards.Count == 0)
        {
            Debug.LogWarning("[Rewards] Card pool is empty, so there is nothing to offer. Fill CardRewardSystem > Card Pool.");
            yield break;
        }
        Debug.Log($"[Rewards] Offering: {string.Join(", ", rewards.ConvertAll(c => $"{c.name} ({c.Rarity})"))}");

        IsOpen = true;
        hasPicked = false;
        CardViewHoverSystem.Instance.Hide();
        BuildScreen(rewards, clearedWave);

        yield return new WaitUntil(() => hasPicked);

        Destroy(screen);
        IsOpen = false;
    }

    private void Choose(CardData card)
    {
        if (hasPicked) return;
        if (card != null)
        {
            CardSystem.Instance.AddCardToDeck(card);
            Debug.Log($"[Rewards] Added {card.name} ({card.Rarity}) to the deck");
        }
        hasPicked = true;
    }

    private void BuildScreen(List<CardData> rewards, int clearedWave)
    {
        if (EventSystem.current == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        screen = new GameObject("CardRewardScreen", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = screen.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        CanvasScaler scaler = screen.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // Also swallows clicks meant for the End Turn button underneath.
        Image backdrop = CreateImage(screen.transform, "Backdrop", new Color(0f, 0f, 0f, 0.85f));
        backdrop.rectTransform.anchorMin = Vector2.zero;
        backdrop.rectTransform.anchorMax = Vector2.one;
        backdrop.rectTransform.offsetMin = Vector2.zero;
        backdrop.rectTransform.offsetMax = Vector2.zero;

        CreateText(screen.transform, $"Wave {clearedWave} cleared! Pick a card", 56, new Vector2(0, 400), new Vector2(1600, 100), Color.white);

        float spacing = 460f;
        float startX = -(rewards.Count - 1) * spacing / 2f;
        for (int i = 0; i < rewards.Count; i++)
        {
            CreateCardButton(rewards[i], new Vector2(startX + i * spacing, 20));
        }

        Button skip = CreateButton(screen.transform, "Skip", new Vector2(0, -410), new Vector2(260, 80), new Color(0.3f, 0.3f, 0.3f));
        CreateText(skip.transform, "Skip", 36, Vector2.zero, new Vector2(260, 80), Color.white);
        skip.onClick.AddListener(() => Choose(null));
    }

    private void CreateCardButton(CardData data, Vector2 position)
    {
        Card card = new(data);
        Color rarityColor = CardRarityColors.Get(data.Rarity);

        // Rarity-coloured button with a dark inset panel, so only the border shows the colour.
        Button button = CreateButton(screen.transform, data.name, position, new Vector2(400, 600), rarityColor);
        Image inner = CreateImage(button.transform, "Inner", new Color(0.12f, 0.12f, 0.15f));
        inner.rectTransform.anchorMin = Vector2.zero;
        inner.rectTransform.anchorMax = Vector2.one;
        inner.rectTransform.offsetMin = new Vector2(12, 12);
        inner.rectTransform.offsetMax = new Vector2(-12, -12);

        CreateText(button.transform, card.Title, 40, new Vector2(0, 245), new Vector2(360, 60), Color.white);
        CreateText(button.transform, data.Rarity.ToString().ToUpper(), 26, new Vector2(0, 200), new Vector2(360, 40), rarityColor);

        if (card.Image != null)
        {
            Image art = CreateImage(button.transform, "Art", Color.white);
            art.sprite = card.Image;
            art.preserveAspect = true;
            art.rectTransform.anchoredPosition = new Vector2(0, 70);
            art.rectTransform.sizeDelta = new Vector2(300, 200);
        }

        string costLine = $"Temp {card.TempCost}";
        if (card.RequiredOCLevel > 0) costLine += $"   Needs OC {card.RequiredOCLevel}";
        CreateText(button.transform, costLine, 30, new Vector2(0, -60), new Vector2(360, 50), new Color(1f, 0.6f, 0.3f));
        CreateText(button.transform, card.Description, 28, new Vector2(0, -180), new Vector2(340, 180), new Color(0.85f, 0.85f, 0.85f));

        button.onClick.AddListener(() => Choose(data));
    }

    private static Image CreateImage(Transform parent, string name, Color color)
    {
        GameObject go = new(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = parent.GetComponent<Button>() == null; // don't steal clicks from the parent button
        return image;
    }

    private static Button CreateButton(Transform parent, string name, Vector2 position, Vector2 size, Color color)
    {
        Image image = CreateImage(parent, name, color);
        image.raycastTarget = true;
        image.rectTransform.anchoredPosition = position;
        image.rectTransform.sizeDelta = size;
        Button button = image.gameObject.AddComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.85f, 0.85f, 0.85f);
        colors.highlightedColor = Color.white;
        colors.pressedColor = new Color(0.7f, 0.7f, 0.7f);
        button.colors = colors;
        return button;
    }

    private TMP_Text CreateText(Transform parent, string text, float size, Vector2 position, Vector2 box, Color color)
    {
        GameObject go = new("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        tmp.rectTransform.anchoredPosition = position;
        tmp.rectTransform.sizeDelta = box;
        return tmp;
    }
}
