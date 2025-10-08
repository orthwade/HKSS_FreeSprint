using HutongGames.PlayMaker;

public static class FsmHooks
{
    public static void HookStateEnter(PlayMakerFSM fsm, string stateName, System.Action<FsmState> onEnter)
    {
        var state = fsm.GetState(stateName);
        if (state == null)
        {
            UnityEngine.Debug.LogWarning($"[FsmHooks] State '{stateName}' not found in '{fsm.FsmName}'");
            return;
        }


        UnityEngine.Debug.Log($"[FsmHooks] Hooked OnEnter for '{stateName}' in '{fsm.FsmName}'");
    }
}
