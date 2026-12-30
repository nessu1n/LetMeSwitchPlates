using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace LMSP
{
    [BepInPlugin("nessu1n.LMSP", "LMSP", "2.0.0")]
    public class Plugin : BasePlugin
    {
        public static ManualLogSource LogSource;

        public override void Load()
        {
            LogSource = Log;
            LogSource.LogInfo("LMSP loaded!");

            Harmony.CreateAndPatchAll(typeof(Plugin).Assembly, "nessu1n.LMSP");
        }
    }
}
