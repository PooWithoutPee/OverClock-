using TMPro;
using UnityEngine;

public class OCBar : MonoBehaviour
{
    [SerializeField] private TMP_Text ocText;

    private int shownLevel = -1;

    private void Awake()
    {
        if (ocText != null) return;

        ocText = GetComponentInChildren<TMP_Text>(true);
        if (ocText == null)
            Debug.LogWarning("OCBar: 'Oc Text' is not assigned. Drag the overclock label into it in the Inspector.", this);
    }

    private void Update()
    {
        if (OverclockSystem.Instance == null || ocText == null) return;

        int level = OverclockSystem.Instance.CurrentOCLevel;
        if (level == shownLevel) return;
        shownLevel = level;

        int max = OverclockSystem.Instance.MaxOCLevel;
        ocText.text = level >= max ? "CRANKED TO 11!" : $"{level}/{max}";
    }
}
