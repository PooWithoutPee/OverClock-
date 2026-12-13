using TMPro;
using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class CombatantView : MonoBehaviour
{
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private StatusEffectsUI statusEffectsUI;

    [Header("Hit flash")]
    [SerializeField] private Color hitFlashColor = new(1f, 0.15f, 0.15f, 1f);
    [SerializeField] private float hitFlashDuration = 0.15f;

    public int MaxHealth { get; private set; }
    public int CurrentHealth { get; private set; }

    protected SpriteRenderer SpriteRenderer => spriteRenderer;

    private readonly Dictionary<StatusEffectType, int> statusEffects = new();
    private Color baseColor = Color.white;
    private Tween flashTween;

    protected void SetupBase(int health, Sprite image)
    {
        MaxHealth = CurrentHealth = health;
        if (spriteRenderer == null)
        {
            Debug.LogError($"[Sprites] {name}: 'Sprite Renderer' is not assigned on its CombatantView/EnemyView.", this);
        }
        else
        {
            // Keep the prefab's sprite rather than blanking the enemy when the data asset's sprite is gone.
            if (image != null) spriteRenderer.sprite = image;
            else Debug.LogWarning($"[Sprites] {name}: no sprite in its data asset (empty or deleted). " +
                                  "Run Tools > Overclock > Fix Missing Enemy Sprites.", this);
            baseColor = spriteRenderer.color;
        }
        UpdateHealthText();
    }

    private void UpdateHealthText()
    {
        if (healthText != null) healthText.text = $"HP: {CurrentHealth}";
    }

    public void SetHealth(int health)
    {
        CurrentHealth = Mathf.Clamp(health, 0, MaxHealth);
        UpdateHealthText();
    }

    public void Heal(int amount)
    {
        if (amount <= 0 || CurrentHealth <= 0) return;
        SetHealth(CurrentHealth + amount);
    }

    protected virtual int ModifyIncomingDamage(int damageAmount) => damageAmount;

    protected virtual void OnDamaged() { }

    public void Damage(int damageAmount, bool ignoreArmor = false)
    {
        int remainingDamage = ModifyIncomingDamage(damageAmount);
        int armor = ignoreArmor ? 0 : GetStatusEffectStacks(StatusEffectType.ARMOR);
        if (armor > 0)
        {
            int absorbed = Mathf.Min(armor, remainingDamage);
            RemoveStatusEffect(StatusEffectType.ARMOR, absorbed);
            remainingDamage -= absorbed;
        }
        if (remainingDamage > 0)
        {
            CurrentHealth -= remainingDamage;
            if (CurrentHealth <= 0)
            {
                CurrentHealth = 0;
                if (this is HeroView && DeathScreenController.Instance != null)
                {
                    DeathScreenController.Instance.ShowDeathScreen();
                }
            }
            PlayHitFlash();
        }
        UpdateHealthText();
        transform.DOShakePosition(0.2f, 0.5f);
        OnDamaged();
    }

    public void PlayHitFlash()
    {
        if (spriteRenderer == null) return;
        flashTween?.Kill();
        spriteRenderer.color = hitFlashColor;
        flashTween = DOTween.To(() => spriteRenderer.color, c => spriteRenderer.color = c, baseColor, hitFlashDuration)
                            .SetTarget(spriteRenderer);
    }

    // The resting tint, which the hit flash also fades back to.
    protected void SetBaseColor(Color color)
    {
        baseColor = color;
        flashTween?.Kill();
        if (spriteRenderer != null) spriteRenderer.color = color;
    }

    protected virtual void OnDestroy()
    {
        flashTween?.Kill();
        transform.DOKill();
    }

    public void AddStatusEffect(StatusEffectType type, int stackCount)
    {
        statusEffects.TryGetValue(type, out int current);
        statusEffects[type] = current + stackCount;
        if (statusEffectsUI != null) statusEffectsUI.UpdateStatusEffectUI(type, GetStatusEffectStacks(type));
    }

    public void RemoveStatusEffect(StatusEffectType type, int stackCount)
    {
        if (statusEffects.TryGetValue(type, out int current))
        {
            if (current - stackCount <= 0) statusEffects.Remove(type);
            else statusEffects[type] = current - stackCount;
        }
        if (statusEffectsUI != null) statusEffectsUI.UpdateStatusEffectUI(type, GetStatusEffectStacks(type));
    }

    public int GetStatusEffectStacks(StatusEffectType type)
        => statusEffects.TryGetValue(type, out int stacks) ? stacks : 0;
}
