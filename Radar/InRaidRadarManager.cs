using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP.Configuration;
using System;
using UnityEngine;

namespace Radar
{
    /// <summary>
    /// Spawned into the raid by <see cref="Patches.GameStartPatch"/>. Owns the radar HUD instance and
    /// the keyboard shortcuts that toggle it.
    /// </summary>
    public class InRaidRadarManager : MonoBehaviour
    {
        private const string FpsCameraName = "FPS Camera";

        /// <summary>How long to wait for the explicit FPS camera before falling back to Camera.main.</summary>
        private const float CameraFallbackDelay = 5f;

        private static GameObject? _radarObject;

        /// <summary>Camera transform used by the HUD layout; set before HaloRadar is added.</summary>
        internal static Transform? PlayerCameraTransform { get; private set; }

        // Required by IL2CPP interop for injected Unity component types.
        public InRaidRadarManager(IntPtr pointer) : base(pointer)
        {
        }

        /// <summary>The radar in the current raid, or null when there is nothing to notify.</summary>
        public static HaloRadar? LiveRadar
        {
            get
            {
                if (_radarObject == null)
                    return null;

                HaloRadar radar = _radarObject.GetComponent<HaloRadar>();
                return radar != null && radar.InGame ? radar : null;
            }
        }

        private bool _initialized;
        private float _waitTime;
        private bool _radarKeyDown;
        private bool _corpseKeyDown;
        private bool _lootKeyDown;

        private void Awake()
        {
            TryInitialize();
        }

        private void Update()
        {
            if (!_initialized)
            {
                TryInitialize();
                if (!_initialized)
                    return;
            }

            ToggleOnKeyPress(RadarConfig.ToggleRadarKey, RadarConfig.Enabled, ref _radarKeyDown);
            ToggleOnKeyPress(RadarConfig.ToggleCorpseKey, RadarConfig.CorpseEnabled, ref _corpseKeyDown);
            ToggleOnKeyPress(RadarConfig.ToggleLootKey, RadarConfig.LootEnabled, ref _lootKeyDown);
        }

        private void OnEnable()
        {
            RadarConfig.Enabled.SettingChanged += OnRadarEnableChanged;
            if (_initialized)
                UpdateRadarStatus();
        }

        private void OnDisable()
        {
            RadarConfig.Enabled.SettingChanged -= OnRadarEnableChanged;
        }

        private void OnDestroy()
        {
            RadarConfig.Enabled.SettingChanged -= OnRadarEnableChanged;

            if (_radarObject != null)
            {
                Destroy(_radarObject);
                _radarObject = null;
            }

            PlayerCameraTransform = null;
        }

        /// <summary>
        /// Spawns the HUD once the player camera exists. In SPT 5.0 OnGameStarted fires before the
        /// FPS camera has been created, so this can be called repeatedly over several frames.
        /// </summary>
        private void TryInitialize()
        {
            if (_initialized)
                return;

            _waitTime += Time.unscaledDeltaTime;

            GameObject playerCamera = GameObject.Find(FpsCameraName);
            if (playerCamera == null && _waitTime >= CameraFallbackDelay)
            {
                Camera mainCamera = Camera.main;
                if (mainCamera != null)
                    playerCamera = mainCamera.gameObject;
            }

            if (playerCamera == null)
                return;

            if (AssetFileManager.RadarHudPrefab == null)
            {
                RadarPlugin.Log.LogError("Radar HUD prefab is not loaded");
                return;
            }

            PlayerCameraTransform = playerCamera.transform;

            _radarObject = Instantiate(AssetFileManager.RadarHudPrefab);
            _radarObject.transform.SetParent(PlayerCameraTransform);
            _radarObject.AddComponent<HaloRadar>();

            _initialized = true;
            UpdateRadarStatus();
            RadarPlugin.Log.LogInfo("Radar instantiated");
        }

        private void OnRadarEnableChanged(object sender, EventArgs e) => UpdateRadarStatus();

        private void UpdateRadarStatus()
        {
            if (!_initialized)
                return;

            if (_radarObject == null)
            {
                RadarPlugin.Log.LogWarning("Radar did not load properly or has been destroyed");
                return;
            }

            _radarObject.SetActive(RadarConfig.Enabled.Value);
        }

        /// <summary>Flips a setting once per key press rather than once per frame it is held.</summary>
        private static void ToggleOnKeyPress(ConfigEntry<KeyboardShortcut> shortcut, ConfigEntry<bool> setting, ref bool wasDown)
        {
            bool isDown = shortcut.Value.IsDown();

            if (isDown && !wasDown)
                setting.Value = !setting.Value;

            wasDown = isDown;
        }
    }
}
