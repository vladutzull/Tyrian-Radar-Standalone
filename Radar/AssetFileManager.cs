using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace Radar
{
    /// <summary>
    /// Loads the radar's prefabs and blip sprites out of the assembly's embedded resources.
    /// </summary>
    /// <remarks>
    /// Every blip set is a triple: level, above the player, below the player.
    /// </remarks>
    internal static class AssetFileManager
    {
        private const string ResourcePrefix = "Radar.bundle.";
        private const string BundleResource = ResourcePrefix + "radarhud.bundle";
        private const string HudPrefabPath = "Assets/Examples/Halo Reach/Hud/RadarHUD.prefab";
        private const string BlipPrefabPath = "Assets/Examples/Halo Reach/Hud/RadarBlipHUD.prefab";

        public static GameObject RadarHudPrefab { get; private set; } = null!;
        public static GameObject RadarBlipHudPrefab { get; private set; } = null!;

        public static Sprite[] NormalEnemyBlips { get; private set; } = new Sprite[3];
        public static Sprite[] BossEnemyBlips { get; private set; } = new Sprite[3];
        public static Sprite[] DeadEnemyBlips { get; private set; } = new Sprite[3];
        public static Sprite[] LootBlips { get; private set; } = new Sprite[3];
        public static Sprite[] BtrBlips { get; private set; } = new Sprite[3];
        public static Sprite[] MineBlips { get; private set; } = new Sprite[3];
        public static Sprite[] ExfiltrationBlips { get; private set; } = new Sprite[3];

        internal static bool Loaded { get; private set; }

        internal static void Load()
        {
            if (Loaded) return;

            using Stream? bundleStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(BundleResource);
            if (bundleStream == null)
            {
                RadarPlugin.Log.LogError($"Missing embedded AssetBundle: {BundleResource}");
                return;
            }

            try
            {
                byte[] bundleBytes = ReadAllBytes(bundleStream);
                Il2CppStructArray<byte> bundleData = bundleBytes;
                AssetBundle bundle = AssetBundle.LoadFromMemory(bundleData);
                if (bundle == null)
                {
                    RadarPlugin.Log.LogError($"Failed to load embedded AssetBundle: {BundleResource}");
                    return;
                }

                GameObject? hudPrefab = bundle.LoadAsset(HudPrefabPath, Il2CppType.Of<GameObject>())?.TryCast<GameObject>();
                GameObject? blipPrefab = bundle.LoadAsset(BlipPrefabPath, Il2CppType.Of<GameObject>())?.TryCast<GameObject>();
                if (hudPrefab == null || blipPrefab == null)
                {
                    RadarPlugin.Log.LogError($"Embedded AssetBundle is missing prefabs: hud={hudPrefab != null}, blip={blipPrefab != null}");
                    return;
                }

                RadarHudPrefab = hudPrefab;
                RadarBlipHudPrefab = blipPrefab;

                NormalEnemyBlips = LoadBlipSet("normal_enemy");
                BossEnemyBlips = LoadBlipSet("boss_enemy");
                DeadEnemyBlips = LoadBlipSet("dead_enemy");
                LootBlips = LoadBlipSet("loot");
                BtrBlips = LoadBlipSet("btr");
                MineBlips = LoadBlipSet("mine");
                ExfiltrationBlips = LoadBlipSet("exfiltraction");

                Loaded = true;
                RadarPlugin.Log.LogInfo("Radar assets loaded.");
            }
            catch (Exception e)
            {
                RadarPlugin.Log.LogError($"Error loading assets: {e}");
            }
        }

        private static byte[] ReadAllBytes(Stream stream)
        {
            using var buffer = new MemoryStream();
            stream.CopyTo(buffer);
            return buffer.ToArray();
        }

        private static Sprite[] LoadBlipSet(string name) => new[]
        {
            LoadSprite($"{name}.png"),
            LoadSprite($"{name}_up.png"),
            LoadSprite($"{name}_down.png"),
        };

        private static Sprite LoadSprite(string fileName)
        {
            string resourceName = ResourcePrefix + fileName;

            using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName);
            if (stream == null)
            {
                RadarPlugin.Log.LogError($"Missing embedded resource: {resourceName}");
                return null!;
            }

            byte[] bytes = ReadAllBytes(stream);

            var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            Il2CppStructArray<byte> imageData = bytes;
            if (!ImageConversion.LoadImage(texture, imageData, true))
            {
                RadarPlugin.Log.LogError($"Failed to decode PNG resource: {resourceName}");
                return null!;
            }

            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f);
        }
    }
}
