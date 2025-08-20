using System.Text;
using CustomCarTags.Utils;
using HarmonyLib;
using Model;
using Model.Ops;
using UI.Tags;

namespace CustomCarTags.Patches
{
    [HarmonyPatch(typeof(TagController), "UpdateTag")]
    public class TagController_UpdateTag_Patch
    {
        private static readonly StringBuilder Sb = new();

        // ReSharper disable once UnusedMember.Local
        // ReSharper disable once UnusedParameter.Local
        private static void Postfix(Car car, TagCallout tagCallout, OpsController opsController)
        {
            if (!Main.IsEnabled) return;
            Settings? settings = Main.Settings;
            if (settings == null) return;
            if (!car) return;

            Sb.Clear(); // Clear the StringBuilder
            Sb.Append(tagCallout.callout.Text); // Add the original text to the sb
            var modText = CarTagBuilder.BuildTagText(car); // Get the custom text
            Sb.Append(modText); // Append the custom text to the sb
            tagCallout.callout.Text = Sb.ToString(); // Set the new text
        }
    }
}