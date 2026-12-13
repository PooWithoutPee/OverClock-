using UnityEngine;
using TMPro;

public class UpgradeMenu : MonoBehaviour
{
    [System.Serializable]
    public class UpgradeStat
    {
        public string statName;
        public int currentLevel = 1;
        [HideInInspector] public int pendingLevel;
        public TextMeshProUGUI rowText;
    }

    [Header("Resources")]
    public int credits = 500;
    public int costPerLevel = 50;
    public float coreTemp = 34f;

    [Header("UI References")]
    public TextMeshProUGUI creditsText;
    public TextMeshProUGUI coreTempText;
    public UpgradeStat[] stats;

    private int selectedIndex;

    void Start()
    {
        stats ??= new UpgradeStat[0];
        foreach (var stat in stats) stat.pendingLevel = stat.currentLevel;
        UpdateUI();
    }

    void Update()
    {
        if (stats == null || stats.Length == 0) return;

        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
        {
            selectedIndex = (selectedIndex - 1 + stats.Length) % stats.Length;
            UpdateUI();
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
        {
            selectedIndex = (selectedIndex + 1) % stats.Length;
            UpdateUI();
        }

        UpgradeStat selected = stats[selectedIndex];
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            // Credits are only spent on confirm, so check against everything already queued.
            if (credits >= (GetTotalQueuedLevels() + 1) * costPerLevel)
            {
                selected.pendingLevel++;
                UpdateUI();
            }
        }
        else if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            if (selected.pendingLevel > selected.currentLevel)
            {
                selected.pendingLevel--;
                UpdateUI();
            }
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            ConfirmUpgrades();
        }
    }

    int GetTotalQueuedLevels()
    {
        int total = 0;
        foreach (var stat in stats) total += stat.pendingLevel - stat.currentLevel;
        return total;
    }

    void ConfirmUpgrades()
    {
        int totalCost = GetTotalQueuedLevels() * costPerLevel;
        if (totalCost <= 0 || credits < totalCost) return;

        credits -= totalCost;
        foreach (var stat in stats) stat.currentLevel = stat.pendingLevel;
        UpdateUI();
    }

    void UpdateUI()
    {
        int pendingCost = GetTotalQueuedLevels() * costPerLevel;
        if (creditsText != null)
            creditsText.text = $"CREDITS: {credits - pendingCost}";

        if (coreTempText != null)
            coreTempText.text = $"CORE TEMP: {coreTemp:0}\u00B0C";

        for (int i = 0; i < stats.Length; i++)
        {
            UpgradeStat stat = stats[i];
            if (stat.rowText == null) continue;

            bool isSelected = i == selectedIndex;
            string label = isSelected ? $"[ {stat.statName} ]" : $"  {stat.statName}  ";
            string level = isSelected ? $"< {stat.pendingLevel} >" : $"  {stat.pendingLevel}  ";
            stat.rowText.text = $"{label}<pos=400>{level}";
            stat.rowText.color = isSelected ? new Color(0.36f, 0.88f, 0.90f) : Color.white;
        }
    }
}
