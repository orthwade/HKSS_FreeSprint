using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using System;
using System.Reflection;

namespace owd.FreeSprint
{
    public static class FsmTools
    {
        public static void SetFsmActionVariable(FsmStateAction action, string fieldName, object value)
        {
            if (action == null)
            {
                PluginLogger.LogError("[FreeSprint] Tried to set variable on null action");
                return;
            }

            var field = action.GetType().GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);
            if (field == null)
            {
                PluginLogger.LogError($"[FreeSprint] Field '{fieldName}' not found on {action.GetType().Name}");
                return;
            }

            var fieldValue = field.GetValue(action);

            // Handle PlayMaker wrapper types (FsmInt, FsmFloat, etc.)
            switch (fieldValue)
            {
                case FsmInt fsmInt:
                    fsmInt.Value = (int)value;
                    break;
                case FsmFloat fsmFloat:
                    fsmFloat.Value = (float)value;
                    break;
                case FsmBool fsmBool:
                    fsmBool.Value = (bool)value;
                    break;
                case FsmString fsmString:
                    fsmString.Value = (string)value;
                    break;
                default:
                    field.SetValue(action, value);
                    break;
            }
        }
        public static void SetFsmActionVariable(PlayMakerFSM fsm,
        string stateName,
        int actionId,
        string fieldName,
        object value)
        {
            if (fsm == null)
            {
                PluginLogger.LogError($"fsm is null");
                return;
            }

            FsmState fsmState = FsmExtensions.GetState(fsm, stateName);

            if (fsmState == null)
            {
                PluginLogger.LogError($"{stateName} state not found");
                return;
            }

            PluginLogger.LogInfo($"{stateName} state found");

            FsmStateAction[] fsmStateActions = fsmState.Actions;

            if (fsmStateActions.Length <= actionId)
            {
                PluginLogger.LogError($"Action Id:{actionId} is larger than Actiond Length");
                return;
            }

            FsmStateAction fsmStateAction = fsmState.Actions[actionId];

            if (fsmStateAction == null)
            {
                PluginLogger.LogError("action is null");
                return;
            }

            PluginLogger.LogInfo($"action  found");

            var v = GetFsmActionVariable<int>(fsmStateAction, fieldName);
            PluginLogger.LogInfo($"var before set: {v}\n");
            SetFsmActionVariable(fsmStateAction, fieldName, 0);
            v = GetFsmActionVariable<int>(fsmStateAction, fieldName);
            PluginLogger.LogInfo($"var after set: {v}\n");
        }


        public static T GetFsmActionVariable<T>(FsmStateAction action, string fieldName)
        {
            var field = action?.GetType().GetField(fieldName, BindingFlags.Public | BindingFlags.Instance);
            if (field == null) return default;

            var fieldValue = field.GetValue(action);
            return fieldValue switch
            {
                FsmInt fsmInt => (T)(object)fsmInt.Value,
                FsmFloat fsmFloat => (T)(object)fsmFloat.Value,
                FsmBool fsmBool => (T)(object)fsmBool.Value,
                FsmString fsmString => (T)(object)fsmString.Value,
                _ => (T)fieldValue
            };
        }
    }
}