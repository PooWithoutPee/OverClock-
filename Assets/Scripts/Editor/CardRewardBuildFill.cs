using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

// Builds can't use AssetDatabase, so a CardRewardSystem created at runtime has an empty pool
// and the pick screen never shows. While building, this adds a CardRewardSystem to any scene
// with an EnemySystem and fills its pool, so the cards are saved into the build.
public class CardRewardBuildFill : IProcessSceneWithReport
{
    public int callbackOrder => 0;

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null) return; // null in play mode, where the Editor fills the pool itself

        EnemySystem enemySystem = null;
        CardRewardSystem rewards = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            if (enemySystem == null) enemySystem = root.GetComponentInChildren<EnemySystem>(true);
            if (rewards == null) rewards = root.GetComponentInChildren<CardRewardSystem>(true);
        }
        if (enemySystem == null) return;

        if (rewards == null)
        {
            GameObject go = new("CardRewardSystem");
            SceneManager.MoveGameObjectToScene(go, scene);
            rewards = go.AddComponent<CardRewardSystem>();
        }
        if (rewards.PoolCount == 0) rewards.FillPoolFromProject();

        Debug.Log($"[Rewards] Build: scene '{scene.name}' reward pool has {rewards.PoolCount} cards.");
        if (rewards.PoolCount == 0) Debug.LogError("[Rewards] Build: no CardData assets found, the pick screen won't show.");
    }
}
