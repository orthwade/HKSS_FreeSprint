using BepInEx;
using HarmonyLib;

namespace owd.FreeSprint
{
    [BepInPlugin("com.orthwade.FreeSprint", "Free Sprint", "0.1.0")]
    public class FreeSprint : BaseUnityPlugin
    {
        internal static FreeSprint Instance;
        private void Awake()
        {
            Instance = this;

            PluginLogger.Init(Config);
            
            PluginLogger.LogInfo("Free Sprint loaded!");

            var harmony = new Harmony("com.orthwade.FreeSprint");
            harmony.PatchAll();
        }
    }
}
