using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;
using Radar.Patches;
using UnityEngine;

namespace Radar
{
    [BepInPlugin(PluginMetadata.Guid, PluginMetadata.Name, PluginMetadata.Version)]
    [BepInDependency("com.sptushonka.core")]
    public class RadarPlugin : BasePlugin
    {
        internal static RadarPlugin Instance { get; private set; } = null!;
        internal static new ManualLogSource Log { get; private set; } = null!;

        public override void Load()
        {
            Instance = this;
            Log = base.Log;

            // Custom Unity component types have to be registered with IL2CPP before they can be added.
            ClassInjector.RegisterTypeInIl2Cpp<InRaidRadarManager>();
            ClassInjector.RegisterTypeInIl2Cpp<HaloRadar>();
            ClassInjector.RegisterTypeInIl2Cpp<PolygonGraphic>();

            RadarConfig.Bind(Config);
            AssetFileManager.Load();

            // Patches stay resident for the lifetime of the process and no-op while no radar is live.
            new GameStartPatch().Enable();
            new LootItemAddPatch().Enable();
            new LootItemRemovePatch().Enable();
            new CorpseSearchedPatch().Enable();
            new PlayerOnMakingShotPatch().Enable();

            Log.LogInfo("Radar plugin enabled.");
        }
    }
}
