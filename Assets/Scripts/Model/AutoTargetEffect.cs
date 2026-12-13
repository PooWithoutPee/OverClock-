using UnityEngine;

[System.Serializable]
public class AutoTargetEffect
{
    [field: SerializeReference] public TargetMode TargetMode { get; private set; }
    [field: SerializeReference] public Effect Effect { get; private set; }
}