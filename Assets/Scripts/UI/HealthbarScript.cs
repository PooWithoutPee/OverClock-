using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthbarScript : MonoBehaviour
{
    public Slider hpSlider;
    public TextMeshProUGUI hpValue;
    public int maxHP;
    public int nowHP;

    void Update()
    {
        HeroView hero = HeroSystem.Instance != null ? HeroSystem.Instance.HeroView : null;
        if (hero != null)
        {
            maxHP = hero.MaxHealth;
            nowHP = hero.CurrentHealth;
        }

        if (hpValue != null) hpValue.text = $"{nowHP}/{maxHP}";
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHP;
            hpSlider.value = nowHP;
        }
    }
}
