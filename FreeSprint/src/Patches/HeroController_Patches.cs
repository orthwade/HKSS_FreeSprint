using System;
using GenericVariableExtension;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace owd.FreeSprint.Patches
{
    [HarmonyPatch(typeof(HeroController), nameof(HeroController.TakeSilk),
    new[]{ typeof(int), typeof(SilkSpool.SilkTakeSource)})]
    internal static class HeroController_TakeSilk_Patch
    {
        private static readonly string postf = "HeroController_TakeSilk_Patch Postfix";

        private static void PostfInfo(string input) { PluginLogger.LogInfo(postf + input); }
        private static void PostfWarning(string input) { PluginLogger.LogWarning(postf + input); }    
        private static void PostfError (string input) { PluginLogger.LogError(postf + input); }


        private static void Postfix(HeroController __instance, ref int amount, SilkSpool.SilkTakeSource source)
        {
            if (__instance == null)
            {
                // PluginLogger.LogWarning("HeroController instance is null in Start postfix");
                return;
            }
        }
    }
    [HarmonyPatch(typeof(HeroController), "Start")]
    internal static class HeroController_Start_Patch
    {
        public static string GetFullPath(GameObject go)
        {
            string path = go.name;
            Transform current = go.transform;
            while (current.parent != null)
            {
                current = current.parent;
                path = current.name + "/" + path;
            }
            return path;
        }


        private static readonly string postf = "HeroController_Start_Patch Postfix:\n";
        
        private static readonly string stateName = "Use Silk";
        // private static readonly string stateName = "Check Pause";
        // private static readonly string stateName = "Check Sprintmaster";


        private static void PostfInfo(string input) { PluginLogger.LogInfo(postf + input); }
        private static void PostfWarning(string input) { PluginLogger.LogWarning(postf + input); }    
        private static void PostfError (string input) { PluginLogger.LogError(postf + input); }

        private static void Postfix(HeroController __instance)
        {
            if (__instance == null)
            {
                PostfWarning("instance is null");
                return;
            }
            
            PlayMakerFSM fsm = FsmFinder.FindFsm("Sprint Silk Usage");

            if (fsm == null)
            {
                PostfError("Sprint Silk Usage not found");
                return;
            }

            PostfInfo("Sprint Silk Usage found");

            FsmTools.SetFsmActionVariable(fsm, "Use Silk", 3, "Amount", 0);

            // foreach (FsmStateAction action in fsmState.Actions)
            // {
            //     PostfInfo($"Action: {action.GetType()}");
            //     action.SetVariable("time", 0.5f);
            // }

            // FsmInspector.LogPlayMakerFsmFields(__instance);
            // FsmInspector.LogFsmStateActions(__instance.sprintFSM);

            // FsmTransition[] fsmTransitions = new FsmTransition[3];

            // foreach (FsmTransition fsmTransition in fsmState.Transitions)
            // {
            //     fsmTransition.SET
            //     if (fsmTransition.EventName == "RESET")
            //     {
            //         foreach (FsmTransition fsmTransition_ in fsmState.Transitions)
            //         {
            //             fsmTransition_ = fsmTransition;
            //         }

            //         break;
            //     }
            //         PostfInfo($"EventName: {fsmTransition.EventName}");
            // }


            // // fsm.InsertAction(stateName, new StopFsmOnEnter(), 0);
            // fsmState.Actions = new FsmStateAction[0];

        }
    }
}
