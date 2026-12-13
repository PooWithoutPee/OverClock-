using UnityEngine;

public class ManualTargetSystem : Singleton<ManualTargetSystem>
{
    [SerializeField] private ArrowView arrowView;
    [SerializeField] private LayerMask targetLayerMask;

    public void StartTargeting(Vector3 startPosition)
    {
        arrowView.gameObject.SetActive(true);
        arrowView.SetupArrow(startPosition);
    }

    public EnemyView EndTargeting(Vector3 endPosition)
    {
        arrowView.gameObject.SetActive(false);

        // The collider can sit on a child (sprite, health bar), hence GetComponentInParent.
        Vector3 rayOrigin = new(endPosition.x, endPosition.y, -10f);
        foreach (RaycastHit hit in Physics.RaycastAll(rayOrigin, Vector3.forward, 50f, targetLayerMask))
        {
            EnemyView enemy = hit.collider != null ? hit.collider.GetComponentInParent<EnemyView>() : null;
            if (enemy != null && enemy.CurrentHealth > 0) return enemy;
        }

        // Fallback for prefabs that use 2D colliders.
        foreach (Collider2D overlap in Physics2D.OverlapPointAll(endPosition, targetLayerMask))
        {
            EnemyView enemy = overlap.GetComponentInParent<EnemyView>();
            if (enemy != null && enemy.CurrentHealth > 0) return enemy;
        }

        Debug.Log($"[Targeting] No enemy under the mouse at {endPosition}. Check the enemy prefab has a collider on a layer ticked in ManualTargetSystem > Target Layer Mask.");
        return null;
    }
}
