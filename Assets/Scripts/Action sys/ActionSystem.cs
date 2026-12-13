using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActionSystem : Singleton<ActionSystem>
{
    private List<GameAction> reactions;
    public bool IsPerforming { get; private set; }

    private static readonly Dictionary<Type, List<Action<GameAction>>> preSubs = new();
    private static readonly Dictionary<Type, List<Action<GameAction>>> postSubs = new();
    private static readonly Dictionary<Type, Func<GameAction, IEnumerator>> performers = new();
    // Subscribers are stored as wrapped delegates, so keep the original -> wrapper mapping for Unsubscribe.
    private static readonly Dictionary<(Type, ReactionTiming, Delegate), Action<GameAction>> wrappers = new();

    public void Perform(GameAction action, Action onFinished = null)
    {
        if (IsPerforming) return;

        IsPerforming = true;
        StartCoroutine(Flow(action, () =>
        {
            IsPerforming = false;
            onFinished?.Invoke();
        }));
    }

    public void AddReaction(GameAction gameAction)
    {
        reactions?.Add(gameAction);
    }

    private IEnumerator Flow(GameAction action, Action onFinished = null)
    {
        reactions = action.PreReactions;
        PerformSubscribers(action, preSubs);
        yield return PerformReactions();

        reactions = action.PerformReactions;
        yield return PerformPerformer(action);
        yield return PerformReactions();

        reactions = action.PostReactions;
        PerformSubscribers(action, postSubs);
        yield return PerformReactions();

        onFinished?.Invoke();
    }

    private IEnumerator PerformPerformer(GameAction action)
    {
        Type type = action.GetType();
        if (!performers.TryGetValue(type, out var performer)) yield break;

        IEnumerator routine;
        try { routine = performer(action); }
        catch (Exception e) { Debug.LogException(e); yield break; }
        yield return RunGuarded(routine, type);
    }

    // An exception escaping a performer would kill the coroutine before IsPerforming is reset,
    // and every card would stay unplayable for the rest of the run. Log it and move on instead.
    private IEnumerator RunGuarded(IEnumerator routine, Type type)
    {
        if (routine == null) yield break;
        while (true)
        {
            object current;
            try
            {
                if (!routine.MoveNext()) yield break;
                current = routine.Current;
            }
            catch (Exception e)
            {
                Debug.LogError($"[ActionSystem] {type.Name} failed, skipping the rest of it.");
                Debug.LogException(e);
                yield break;
            }

            if (current is IEnumerator nested) yield return RunGuarded(nested, type);
            else yield return current;
        }
    }

    private void PerformSubscribers(GameAction action, Dictionary<Type, List<Action<GameAction>>> subs)
    {
        if (!subs.TryGetValue(action.GetType(), out var subscribers)) return;

        // ToArray: a subscriber may unsubscribe itself while we're iterating.
        foreach (var subscriber in subscribers.ToArray())
        {
            try { subscriber(action); }
            catch (Exception e) { Debug.LogException(e); }
        }
    }

    private IEnumerator PerformReactions()
    {
        if (reactions == null) yield break;

        foreach (var reaction in reactions)
        {
            yield return Flow(reaction);
        }
    }

    public static void AttachPerformer<T>(Func<T, IEnumerator> performer) where T : GameAction
    {
        performers[typeof(T)] = action => performer((T)action);
    }

    public static void DetachPerformer<T>() where T : GameAction
    {
        performers.Remove(typeof(T));
    }

    public static void SubscribeReaction<T>(Action<T> reaction, ReactionTiming timing) where T : GameAction
    {
        var subs = timing == ReactionTiming.PRE ? preSubs : postSubs;
        var key = (typeof(T), timing, (Delegate)reaction);
        if (wrappers.ContainsKey(key)) return;

        void Wrapped(GameAction action) => reaction((T)action);
        wrappers[key] = Wrapped;

        if (!subs.TryGetValue(typeof(T), out var list))
        {
            list = new List<Action<GameAction>>();
            subs[typeof(T)] = list;
        }
        list.Add(Wrapped);
    }

    public static void UnsubscribeReaction<T>(Action<T> reaction, ReactionTiming timing) where T : GameAction
    {
        var subs = timing == ReactionTiming.PRE ? preSubs : postSubs;
        var key = (typeof(T), timing, (Delegate)reaction);
        if (!wrappers.TryGetValue(key, out var wrapper)) return;
        wrappers.Remove(key);

        if (subs.TryGetValue(typeof(T), out var list))
        {
            list.Remove(wrapper);
        }
    }
}
