using System;
using GalaSoft.MvvmLight.Messaging;
using Game.Events;
using HarmonyLib;
using UI;
using UnityEngine;

namespace CustomCarTags
{
    /// <summary>
    /// TagDetails is an enumeration that defines the different details that can be included in a car tag.
    /// Each detail is represented by a flag, allowing for combinations of details to be specified.
    /// </summary>
    [Flags]
    public enum TagDetails
    {
        None = 0,
        Speed = 1 << 0,
        Grade = 1 << 1,
        HandbrakeStatus = 1 << 2,
        Weight = 1 << 3,
        Condition = 1 << 4,
        Oiled = 1 << 5,
        GravityForce = 1 << 6,
        BrakeForce = 1 << 7
    }

    /// <summary>
    /// ECustomTagMode is an enumeration that defines the different modes for displaying custom tags.
    /// - None: No tags are displayed.
    /// - Default: Displays the default tags.
    /// - Full: Displays all available tags.
    /// - Custom: Displays custom tags as defined by the user.
    /// </summary>
    public enum ECustomTagMode
    {
        None,
        Default,
        Full,
        Custom
    }

    /// <summary>
    /// ESpeedUnit is an enumeration that defines the units for measuring speed.
    /// This enumeration is used to specify the speed unit in which the car's speed will be displayed in the tags.
    /// </summary>
    public enum ESpeedUnit
    {
        Mph,
        Kph
    }

    /// <summary>
    /// EWeightUnit is an enumeration that defines the units for measuring weight.
    /// This enumeration is used to specify the weight unit in which the car's weight will be displayed in the tags.
    /// </summary>
    public enum EWeightUnit
    {
        Pounds,
        Tons,
        Kilograms
    }

    /// <summary>
    /// CustomCarTagsController is a singleton that manages the custom car tags functionality.
    /// It listens for tag visibility changes and allows toggling between different tag modes
    /// (None, Default, Full, Custom) using the Shift key and the input toggle for tags.
    /// The tag mode can be set through the settings, and it will determine how the tags are displayed on the cars in the game.
    /// </summary>
    public class CustomCarTagsController : MonoBehaviour
    {
        #region Singleton

        private static CustomCarTagsController? _instance;
        public static CustomCarTagsController? Instance => _instance;

        #endregion Singleton

        #region Private Fields

        private ECustomTagMode _tagMode = ECustomTagMode.Default;
        private bool _areTagsVisible;

        private Harmony? _harmony;

        #endregion Private Fields

        #region Unity Methods

        private void Awake()
        {
            if (!_instance)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            // if shift and input toggle for tags are not down, bail out
            if (!GameInput.IsShiftDown || !GameInput.shared.InputToggleTags) return;
            // only change tag mode if tags are visible so they're not switched twice
            if (!_areTagsVisible) return;

            Settings? settings = Main.Settings;
            if (settings == null)
            {
                Main.LogInfo("Main.Settings is null when trying to change tag mode");
                return;
            }

            // cycle through tag modes
            _tagMode = settings.CustomTagMode switch
            {
                ECustomTagMode.None => ECustomTagMode.Default,
                ECustomTagMode.Default => ECustomTagMode.Full,
                ECustomTagMode.Full => ECustomTagMode.Custom,
                ECustomTagMode.Custom => ECustomTagMode.None,
                _ => _tagMode
            };
            Main.LogInfo($"Tag mode changed to: {_tagMode}");
        }

        private void OnEnable()
        {
            _harmony ??= new Harmony("com.github.echo55.customcartags");
            _harmony.PatchAll();
            Messenger.Default.Register<TagVisibilityDidChange>(this, OnTagVisibilityDidChange);
        }

        private void OnDisable()
        {
            if (_harmony != null)
            {
                _harmony.UnpatchAll(_harmony.Id);
                _harmony = null;
            }

            Messenger.Default.Unregister<TagVisibilityDidChange>(this, OnTagVisibilityDidChange);
        }

        private void OnDestroy()
        {
            if (_instance && _instance == this)
            {
                _instance = null;
            }

            Messenger.Default.Unregister<TagVisibilityDidChange>(this, OnTagVisibilityDidChange);
        }

        #endregion Unity Methods

        #region Private Methods

        private void OnTagVisibilityDidChange(TagVisibilityDidChange evt) { _areTagsVisible = evt.IsVisible; }

        #endregion Private Methods
    }
}