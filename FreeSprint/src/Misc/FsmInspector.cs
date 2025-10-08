using System;
using System.Linq;
using System.Reflection;
using HutongGames.PlayMaker;
using UnityEngine;

namespace owd.FreeSprint
{
    public static class FsmInspector
    {
        public static void LogPlayMakerFsmFields(object target)
        {
            if (target == null)
            {
                PluginLogger.LogWarning("[FsmInspector] Target is null!");
                return;
            }

            var type = target.GetType();
            PluginLogger.LogInfo($"[FsmInspector] Inspecting PlayMakerFSM fields in {type.FullName}");

            // Find all public + private instance fields
            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            foreach (var field in fields)
            {
                if (!typeof(PlayMakerFSM).IsAssignableFrom(field.FieldType))
                    continue;

                PlayMakerFSM fsm = null;
                try
                {
                    fsm = field.GetValue(target) as PlayMakerFSM;
                }
                catch (Exception e)
                {
                    PluginLogger.LogError($"[FsmInspector] Failed to get value of field {field.Name}: {e.Message}");
                    continue;
                }

                string fsmName = fsm != null ? fsm.FsmName : "(null)";
                string goName = fsm != null ? fsm.gameObject.name : "(no GO)";
                PluginLogger.LogInfo($"   • {field.Name}  →  FSM Name: {fsmName}, GameObject: {goName}");
                LogFsmStates(fsm);
            }
        }
        public static void LogFsmStates(PlayMakerFSM fsm)
        {
            if (fsm == null)
            {
                PluginLogger.LogWarning("[FsmInspector] FSM is null!");
                return;
            }

            PluginLogger.LogInfo($"[FsmInspector] States in '{fsm.FsmName}' ({fsm.gameObject.name}):");

            foreach (var state in fsm.FsmStates)
            {
                PluginLogger.LogInfo($"   • {state.Name}");
            }
        }
        public static void LogFsmStateActions(PlayMakerFSM fsm)
        {
            if (fsm == null)
            {
                PluginLogger.LogWarning("[FsmInspector] FSM is null!");
                return;
            }

            string str = $"[FsmInspector] States in '{fsm.FsmName}' ({fsm.gameObject.name}):";

            foreach (var state in fsm.FsmStates)
            {
                str += $"\n   • {state.Name}";
                str += $"\n   • Actions:";

                foreach (FsmStateAction action in state.Actions)
                {
                    str += $"\n   •    • {action.GetType()}";
                }
            }
            PluginLogger.LogInfo(str);
        }
    }
}
