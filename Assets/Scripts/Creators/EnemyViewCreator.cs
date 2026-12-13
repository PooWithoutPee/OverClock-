using UnityEngine;

public class EnemyViewCreator : Singleton<EnemyViewCreator>
{
    [SerializeField] private EnemyView enemyViewPrefab;

    // Not set up here: EnemyBoardView.AddEnemy calls Setup once it knows the wave number.
    public EnemyView CreateEnemyView(EnemyData enemyData, Vector3 position, Quaternion rotation)
    {
        return Instantiate(enemyViewPrefab, position, rotation);
    }
}
