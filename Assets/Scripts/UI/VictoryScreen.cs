using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Placeholder until the real art exists. Drop a sprite at Assets/Resources/VictoryScreen.png
// and it fills the screen in place of the "VICTORY SCREEN" text.
public class VictoryScreen : MonoBehaviour
{
    public const string ArtResourceName = "VictoryScreen";

    private static VictoryScreen current;

    public static void Show()
    {
        if (current != null) return;
        current = new GameObject("VictoryScreen").AddComponent<VictoryScreen>();
    }

    private void Awake()
    {
        Time.timeScale = 1f;

        // When shown as an overlay in the battle scene, cards and enemies would still get OnMouse* events.
        if (Camera.main != null) Camera.main.eventMask = 0;

        if (EventSystem.current == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000; // above the card reward screen (500)
        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        gameObject.AddComponent<GraphicRaycaster>();

        Sprite art = Resources.Load<Sprite>(ArtResourceName);
        Image background = CreateImage(transform, "Background", art != null ? Color.white : Color.black);
        background.sprite = art;
        background.rectTransform.anchorMin = Vector2.zero;
        background.rectTransform.anchorMax = Vector2.one;
        background.rectTransform.offsetMin = Vector2.zero;
        background.rectTransform.offsetMax = Vector2.zero;

        if (art == null)
            CreateText(transform, "VICTORY SCREEN", 90, new Vector2(0, 100), new Vector2(1600, 150));

        CreateButton("Play Again", new Vector2(-170, -380)).onClick.AddListener(GameSession.StartRun);
        CreateButton("Title", new Vector2(170, -380)).onClick.AddListener(GameSession.GoToTitle);

        Debug.Log("[Victory] Final boss beaten, showing victory screen");
    }

    private void OnDestroy()
    {
        if (current == this) current = null;
    }

    private static Image CreateImage(Transform parent, string name, Color color)
    {
        GameObject go = new(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Image image = go.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private Button CreateButton(string label, Vector2 position)
    {
        Image image = CreateImage(transform, label, new Color(0.25f, 0.25f, 0.25f));
        image.rectTransform.anchoredPosition = position;
        image.rectTransform.sizeDelta = new Vector2(280, 80);
        Button button = image.gameObject.AddComponent<Button>();
        CreateText(image.transform, label, 36, Vector2.zero, new Vector2(280, 80));
        return button;
    }

    private static TMP_Text CreateText(Transform parent, string text, float size, Vector2 position, Vector2 box)
    {
        GameObject go = new("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI label = go.GetComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.color = Color.white;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.rectTransform.anchoredPosition = position;
        label.rectTransform.sizeDelta = box;
        return label;
    }
}
