using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;
using HarmonyLib;

namespace MTTS2
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(MTTS2)}.{nameof(Mod)}").SetShowsErrorsInUI(false);
        private Harmony m_Harmony;

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info(nameof(OnLoad));

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                log.Info($"Current mod asset at {asset.path}");

            log.Info("[MTTS2] Before UpdateAt");
            updateSystem.UpdateAt<TrackCompatibilitySystem>(SystemUpdatePhase.ModificationEnd);
            log.Info("[MTTS2] After UpdateAt");

            m_Harmony = new Harmony("com.mtts2.mod");
            m_Harmony.PatchAll();
            log.Info("[MTTS2] Harmony patches applied.");
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
            m_Harmony?.UnpatchAll("com.mtts2.mod");
            m_Harmony = null;
        }
    }
}