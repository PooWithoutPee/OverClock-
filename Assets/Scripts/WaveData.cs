using System.Collections.Generic;
using UnityEngine;

// Enemies beyond the board's slot count wait in a queue and walk in as slots free up.
[CreateAssetMenu(menuName = "Data/Wave")]
public class WaveData : ScriptableObject
{
    [field: SerializeField] public List<EnemyData> Enemies { get; private set; } = new();
    [field: SerializeField, Tooltip("Optional name shown under 'WAVE n/11' on the banner, e.g. 'Dust Storm'.")]
    public string Title { get; private set; }
}
