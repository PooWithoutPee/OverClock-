using System.Collections;
using UnityEngine;

public class EffectSystem : MonoBehaviour
{
    void OnEnable()
    {
        ActionSystem.AttachPerformer<PerformEffectGA>(PerformEffectPerformer);
    }

    void OnDisable()
    {
        ActionSystem.DetachPerformer<PerformEffectGA>();
    }

    private IEnumerator PerformEffectPerformer(PerformEffectGA performEffectGA)
    {
        if (performEffectGA.Effect == null)
        {
            Debug.LogWarning("[Card] An effect slot on this card is empty, skipping it.");
            yield break;
        }

        GameAction effectAction = performEffectGA.Effect.GetGameAction(performEffectGA.Targets);
        if (effectAction != null) ActionSystem.Instance.AddReaction(effectAction);
        yield return null;
    }
}
