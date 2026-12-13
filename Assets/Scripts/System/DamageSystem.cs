using System.Collections;
using UnityEngine;

public class DamageSystem : MonoBehaviour
{
    [SerializeField] private GameObject damageVFX;

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<DealDamageGA>(DealDamagePerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<DealDamageGA>();
    }

    private IEnumerator DealDamagePerformer(DealDamageGA dealDamageGA)
    {
        foreach (var target in dealDamageGA.Targets)
        {
            // Targets are captured when the card is played, so an earlier hit in the same
            // action may already have killed or destroyed this one. Hitting it again would
            // queue a second KillEnemyGA.
            if (target == null || target.CurrentHealth <= 0) continue;

            int damage = dealDamageGA.Amount;
            if (target is EnemyView && dealDamageGA.ApplyOverclock)
            {
                float multiplier = OverclockSystem.Instance.GetDamageMultiplier();
                damage = Mathf.RoundToInt(dealDamageGA.Amount * multiplier);
                Debug.Log($"[Overclock] Hit {target.name}: {dealDamageGA.Amount} x{multiplier:0.0} (OC {OverclockSystem.Instance.CurrentOCLevel}) = {damage}");
            }
            target.Damage(damage, dealDamageGA.IgnoreArmor);

            if (damageVFX != null)
            {
                Instantiate(damageVFX, target.transform.position, Quaternion.identity);
            }
            yield return new WaitForSeconds(0.15f);

            if (target == null || target.CurrentHealth > 0) continue;

            if (target is EnemyView enemyView)
            {
                ActionSystem.Instance.AddReaction(new KillEnemyGA(enemyView));
            }
            else if (DeathScreenController.Instance != null)
            {
                DeathScreenController.Instance.ShowDeathScreen();
            }
            else
            {
                GameSession.EndRun(won: false);
            }
        }
    }
}
