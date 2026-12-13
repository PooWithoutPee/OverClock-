using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TempBar : MonoBehaviour
{
    public Slider tempSlider;
    public TextMeshProUGUI tempValue;

    void Update()
    {
        if (OverclockSystem.Instance == null) return;

        int temp = OverclockSystem.Instance.CurrentTemp;
        int maxTemp = OverclockSystem.Instance.MaxTemp;

        if (tempSlider != null)
        {
            tempSlider.maxValue = maxTemp;
            tempSlider.value = temp;
        }
        if (tempValue != null) tempValue.text = $"{temp}°/{maxTemp}°";
    }
}
