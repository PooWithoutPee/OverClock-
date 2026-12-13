using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class EnemyBoardView : MonoBehaviour
{
    [SerializeField] private List<Transform> slots;
    public List<EnemyView> EnemyViews { get; private set; } = new();

    // Track occupied slots explicitly. Indexing by EnemyViews.Count put new enemies on top
    // of living ones once an earlier slot had emptied.
    private readonly Dictionary<EnemyView, Transform> slotOf = new();

    public bool HasFreeSlot => GetFreeSlot() != null;

    public EnemyView AddEnemy(EnemyData enemyData, int round = 1)
    {
        Transform slot = GetFreeSlot();
        if (slot == null)
        {
            Debug.LogWarning($"[Waves] No free enemy slot for {enemyData.name}. Add more slots to EnemyBoardView.");
            return null;
        }

        EnemyView enemyView = EnemyViewCreator.Instance.CreateEnemyView(enemyData, slot.position, slot.rotation);
        enemyView.transform.SetParent(slot, true);
        enemyView.Setup(enemyData, round);

        Vector3 targetScale = enemyView.transform.localScale;
        enemyView.transform.localScale = Vector3.zero;
        enemyView.transform.DOScale(targetScale, 0.25f).SetEase(Ease.OutBack);

        EnemyViews.Add(enemyView);
        slotOf[enemyView] = slot;
        return enemyView;
    }

    public IEnumerator RemoveEnemy(EnemyView enemyView)
    {
        EnemyViews.Remove(enemyView);
        slotOf.Remove(enemyView); // free the slot now, not after the death tween
        enemyView.transform.DOKill();
        Tween tween = enemyView.transform.DOScale(Vector3.zero, 0.25f);
        yield return tween.WaitForCompletion();
        if (enemyView != null) Destroy(enemyView.gameObject);
    }

    private Transform GetFreeSlot()
    {
        foreach (Transform slot in slots)
        {
            if (slot != null && !slotOf.ContainsValue(slot)) return slot;
        }
        return null;
    }
}
