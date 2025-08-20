using System.Diagnostics.CodeAnalysis;
using Serilog;
using UnityEngine;
using UnityModManagerNet;
using Object = UnityEngine.Object;

namespace CustomCarTags
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class Main
    {
        #region Private Fields

        private static Serilog.ILogger? _logger;
        private static UnityModManager.ModEntry? _modEntry;
        private static GameObject? _hookObject;

        #endregion


        #region Public Properties

        public static bool IsEnabled => _modEntry?.Enabled ?? false;
        public static Settings? Settings { get; private set; }

        #endregion

        #region UMM Methods

        public static bool Load(UnityModManager.ModEntry modEntry)
        {
            _logger = Log.ForContext<CustomCarTagsController>();
            _modEntry = modEntry;
            Settings = UnityModManager.ModSettings.Load<Settings>(modEntry);
            _modEntry.OnToggle = OnToggle;
            _modEntry.OnSessionStart = OnSessionStart;
            _modEntry.OnGUI = OnGUI;
            _modEntry.OnSaveGUI = OnSaveGUI;

            LogInfo("Loaded");

            return true;
        }

        private static void OnSessionStart(UnityModManager.ModEntry modEntry)
        {
            LogInfo("OnSessionStart");

            _hookObject = new GameObject();
            _hookObject.AddComponent<CustomCarTagsController>();
        }

        private static bool OnToggle(UnityModManager.ModEntry modEntry, bool isEnabled)
        {
            LogInfo($"OnToggle: {isEnabled}");

            if (isEnabled)
            {
                OnSessionStart(modEntry);
            }
            else
            {
                Object.Destroy(_hookObject);
            }

            return true;
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry) { Settings.Draw(modEntry); }

        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            Settings?.Save(modEntry);
            // CustomCarTagsController.Instance?.SetTagMode(Settings.CustomTagMode);
        }

        #endregion

        public static void LogInfo(string message)
        {
            var messagePrefix = "[CustomCarTags] ";
            _modEntry?.Logger.Log($"{messagePrefix}: {message}");
            _logger?.Information($"{messagePrefix}: {message}");
        }
    }

    [SuppressMessage("ReSharper", "FieldCanBeMadeReadOnly.Global")]
    [SuppressMessage("ReSharper", "ConvertToConstant.Global")]
    public class Settings : UnityModManager.ModSettings, IDrawable
    {
        [Draw(DrawType.Auto)] public ECustomTagMode CustomTagMode = ECustomTagMode.Default;

        [Draw(DrawType.Auto)] public TagDetails EnabledTagDetails =
            TagDetails.Speed | TagDetails.Grade | TagDetails.HandbrakeStatus;

        [Draw(DrawType.Auto)] public EWeightUnit WeightUnit = EWeightUnit.Tons;
        [Draw(DrawType.Auto)] public ESpeedUnit SpeedUnit = ESpeedUnit.Mph;

        public void OnChange() { }
    }
}