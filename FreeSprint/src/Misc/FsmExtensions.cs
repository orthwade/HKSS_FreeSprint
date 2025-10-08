using System;
using UnityEngine;
using HutongGames.PlayMaker;
using System.Reflection;
using System.Linq;
using owd.FreeSprint;

public static class FsmExtensions
{
    // get state helper (you said you already have something like this)
    public static FsmState GetState(this PlayMakerFSM fsm, string stateName)
    {
        if (fsm == null || fsm.Fsm == null || fsm.Fsm.States == null) return null;
        return fsm.Fsm.States.FirstOrDefault(s => s.Name == stateName);
    }
    public static FsmStateAction GetAction(FsmState fsmState, Type type)
    {
        if (fsmState?.Actions == null)
            return null;

        foreach (var action in fsmState.Actions)
        {
            if (action == null)
                continue;

            if (type.IsAssignableFrom(action.GetType()))
                return action;
        }

        return null;
    }

    public static FsmStateAction GetAction(PlayMakerFSM fsm, string stateName, Type type)
    {
        if (fsm == null || fsm.Fsm == null || fsm.Fsm.States == null) return null;

        FsmState fsmState = GetState(fsm, stateName);

        if (fsmState?.Actions == null)
            return null;

        foreach (var action in fsmState.Actions)
        {
            if (action == null)
                continue;

            if (type.IsAssignableFrom(action.GetType()))
                return action;
        }

        return null;
    }



    /// <summary>
    /// Insert an action into a state's action list at runtime.
    /// This attempts to initialize the action so PlayMaker will run it normally.
    /// </summary>
    public static void InsertAction(this PlayMakerFSM fsm, string stateName, FsmStateAction action, int index = 0)
    {
        if (fsm == null || action == null)
        {
            PluginLogger.LogWarning("[FsmExtensions] fsm or action is null.");
            return;
        }

        var state = fsm.GetState(stateName);
        if (state == null)
        {
            PluginLogger.LogWarning($"[FsmExtensions] State '{stateName}' not found on FSM '{fsm.FsmName}'.");
            return;
        }

        var old = state.Actions ?? new FsmStateAction[0];
        index = Mathf.Clamp(index, 0, old.Length);

        // Try to set the usual properties (Fsm, State, Owner). If setters are not public, fall back to reflection.
        try
        {
            // most PlayMaker versions expose these as settable properties
            action.Fsm = fsm.Fsm;
            action.State = state;
            action.Owner = fsm.gameObject;
        }
        catch
        {
            Type baseType = typeof(FsmStateAction);
            var fsmProp = baseType.GetProperty("Fsm", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            var stateProp = baseType.GetProperty("State", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            var ownerProp = baseType.GetProperty("Owner", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            try { fsmProp?.SetValue(action, fsm.Fsm); } catch { }
            try { stateProp?.SetValue(action, state); } catch { }
            try { ownerProp?.SetValue(action, fsm.gameObject); } catch { }
        }

        // Call Reset / Awake when possible to mimic editor initialization (some forum posts recommend this)
        try { action.Reset(); } catch { }
        try
        {
            // Awake is a PlayMaker lifecycle method, try to call it (it's public virtual in many PM versions)
            MethodInfo awake = action.GetType().GetMethod("Awake", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            awake?.Invoke(action, null);
        }
        catch (Exception e) { PluginLogger.LogWarning("[FsmExtensions] Awake() invocation failed: " + e); }

        // Build new array with inserted action
        var next = new FsmStateAction[old.Length + 1];
        for (int i = 0; i < index; i++) next[i] = old[i];
        next[index] = action;
        for (int i = index; i < old.Length; i++) next[i + 1] = old[i];

        // Assign back
        state.Actions = next;

        PluginLogger.LogInfo($"[FsmExtensions] Inserted action '{action.GetType().Name}' into state '{stateName}' (index {index}) of FSM '{fsm.FsmName}'.");
    }
}

/// <summary>
/// Action that disables the PlayMakerFSM on the owner GameObject as soon as the state is entered.
/// Add this to a state to stop the entire FSM when that state runs.
/// </summary>
public class StopFsmOnEnter : FsmStateAction
{
    public override void OnEnter()
    {
        try
        {
            GameObject go = null;

            if (Fsm != null)
            {
                if (Fsm.GameObject != null)
                    go = Fsm.GameObject; // preferred source
                else if (Fsm.Owner != null)
                    go = Fsm.Owner.gameObject; // fallback if needed
            }

            if (go != null)
            {
                var pm = go.GetComponent<PlayMakerFSM>();
                if (pm != null)
                {
                    pm.enabled = false; // stops the entire FSM chain
                    PluginLogger.LogInfo($"[StopFsmOnEnter] Disabled FSM '{pm.FsmName}' on '{go.name}'");
                }
            }
            else
            {
                PluginLogger.LogWarning("[StopFsmOnEnter] Could not resolve owner GameObject for FSM");
            }
        }
        catch (System.Exception e)
        {
            PluginLogger.LogWarning($"[StopFsmOnEnter] Exception while stopping FSM: {e}");
        }

        Finish(); // Mark the action as complete
    }
}

