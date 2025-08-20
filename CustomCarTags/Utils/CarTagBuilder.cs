using System.Text;
using Model;

namespace CustomCarTags.Utils;

public static class CarTagBuilder
{
    private static StringBuilder _sb = new();
    private static readonly Settings? Settings = Main.Settings;
    /// <summary>
    /// Builds the tag text for a car.
    /// The tag text is built according to the selected custom tag mode in the settings.
    /// </summary>
    /// <param name="car">The car for which to build the tag text.</param>
    /// <returns>Built string</returns>
    public static string BuildTagText(Car car)
    {
        if (Settings == null)
        {
            Main.LogInfo("Main.Settings null when trying to build tag text");
            return string.Empty;
        }

        _sb.Clear();
        _sb.AppendLine();

        return Settings.CustomTagMode switch
        {
            ECustomTagMode.None => string.Empty,
            ECustomTagMode.Default => BuildDefault(car),
            ECustomTagMode.Full => BuildFull(car),
            ECustomTagMode.Custom => BuildCustom(car),
            _ => string.Empty
        };
    }

    /// <summary>
    /// Builds the default tag text for a car.
    /// The default tag text includes the speed and handbrake status of the car.
    /// If the speed is 0, it will not be included in the tag text.
    /// Handbrake status will only be included if it is applied.
    /// </summary>
    /// <param name="car">The car for which the build the default tag text.</param>
    /// <returns></returns>
    private static string BuildDefault(Car car)
    {
        ESpeedUnit speedUnit = Settings?.SpeedUnit ?? ESpeedUnit.Mph;
        var speed = car.GetSpeedInt(speedUnit);

        if (speed != 0)
        {
            var speedStr = car.GetSpeedString(speedUnit);
            _sb.AppendLine($"Speed: {speedStr}");
        }

        var handBrakeApplied = car.IsHandbrakeApplied();
        _sb.AppendLine(handBrakeApplied ? "Handbrake Applied" : string.Empty);
        return _sb.ToString();
    }

    /// <summary>
    /// Builds the full tag text for a car.
    /// The full tag text includes detailed information about the car's speed, brake force, condition,
    /// oiled status, gravity force, grade, and weight.
    /// This method is used when the custom tag mode is set to Full.
    /// </summary>
    /// <param name="car">The car for which to build the full tag text.</param>
    /// <returns>Built string</returns>
    private static string BuildFull(Car car)
    {
        var speedStr = car.GetSpeedString(Settings!.SpeedUnit);
        var brakeForce = car.GetBrakePercent();
        var condition = car.GetConditionPercent();
        var oiledPercent = car.GetOiledPercent();
        var gravityForce = car.GetGravityForcePercent();
        var grade = car.GetGradePercent();
        var weight = car.GetWeightString(Settings.WeightUnit);

        _sb.AppendLine($"Speed: {speedStr}");
        _sb.AppendLine($"Brake Force: {brakeForce}");
        _sb.AppendLine($"Condition: {condition}");
        _sb.AppendLine($"Oiled: {oiledPercent}");
        _sb.AppendLine($"Gravity Force: {gravityForce}");
        _sb.AppendLine($"Grade: {grade}");
        _sb.AppendLine($"Weight: {weight}");
        return _sb.ToString();
    }

    /// <summary>
    /// Builds a custom tag text for a car based on the enabled details in the settings.
    /// </summary>
    /// <param name="car">The car for which to build the custom tag text.</param>
    /// <returns>Built string</returns>
    private static string BuildCustom(Car car)
    {
        var enabledDetails = Settings!.EnabledTagDetails;
        var weightUnit = Settings.WeightUnit;

        if (enabledDetails.HasFlag(TagDetails.Weight))
        {
            var weight = car.GetWeight(weightUnit);
            _sb.AppendLine($"Weight: {weight} {weightUnit}");
        }

        if (enabledDetails.HasFlag(TagDetails.Speed))
        {
            var speedInt = car.GetSpeedInt(Settings.SpeedUnit);
            if (speedInt > 0)
                _sb.AppendLine($"Speed: {speedInt} mph");
        }

        if (enabledDetails.HasFlag(TagDetails.Grade))
        {
            var grade = car.GetGradePercent();
            if (grade != 0)
                _sb.AppendLine($"Grade: {grade}");
        }

        if (enabledDetails.HasFlag(TagDetails.HandbrakeStatus) && car.IsHandbrakeApplied())
        {
            _sb.AppendLine("Handbrake Applied");
        }

        if (enabledDetails.HasFlag(TagDetails.Condition))
        {
            var condition = car.GetConditionPercent();
            _sb.AppendLine($"Condition: {condition}");
        }

        if (enabledDetails.HasFlag(TagDetails.Oiled))
        {
            var oiled = car.GetOiledPercent();
            _sb.AppendLine($"Oiled: {oiled}");
        }

        if (enabledDetails.HasFlag(TagDetails.GravityForce))
        {
            var gravityForce = car.GravityForce;
            _sb.AppendLine($"Gravity Force: {gravityForce}");
        }

        if (enabledDetails.HasFlag(TagDetails.BrakeForce))
        {
            var brakeForce = car.GetBrakePercent();
            _sb.AppendLine($"Brake Force: {brakeForce}");
        }

        return _sb.ToString();
    }
}