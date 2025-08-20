using System;
using Model;

namespace CustomCarTags.Utils;

public static class CarExtensions
{
    private const float PoundsPerTon = 2000f;
    private const float PoundsToKg = 0.453592f;
    private const float MpsToMph = 2.23694f;
    private const float GravityForceToKgf = 9.81f;

    public static bool IsHandbrakeApplied(this Car car) { return car.air.handbrakeApplied; }

    public static float GetWeight(this Car car, EWeightUnit weightUnit)
    {
        return weightUnit switch
        {
            EWeightUnit.Pounds => car.Weight,
            EWeightUnit.Tons => car.Weight / PoundsPerTon,
            EWeightUnit.Kilograms => car.Weight * PoundsToKg,
            _ => 0f
        };
    }

    public static string GetWeightString(this Car car, EWeightUnit weightUnit)
    {
        var weight = car.GetWeight(weightUnit);
        return weightUnit switch
        {
            EWeightUnit.Pounds => $"{weight:F2} lbs",
            EWeightUnit.Tons => $"{weight:F2} tons",
            EWeightUnit.Kilograms => $"{weight:F2} kg",
            _ => string.Empty
        };
    }

    public static float GetGrade(this Car car)
    {
        var weight = car.Weight;
        if (weight == 0f) return 0f;
        var gravityForce = car.GravityForce;
        return gravityForce / (weight * GravityForceToKgf);
    }

    public static int GetGradePercent(this Car car) { return ToPercentage(car.GetGrade()); }

    public static int GetBrakePercent(this Car car) { return ToPercentage(car.air.brakePercent); }

    public static int GetOiledPercent(this Car car) { return ToPercentage(car.Oiled); }

    public static int GetConditionPercent(this Car car) { return ToPercentage(car.Condition); }

    public static int GetGravityForcePercent(this Car car) { return ToPercentage(car.GravityForce); }

    private static int ToPercentage(float value) { return (int)Math.Round(value * 100f); }

    public static int GetSpeedInt(this Car car, ESpeedUnit speedUnit)
    {
        var speed = car.GetSpeed(speedUnit);
        return (int)speed;
    }

    public static string GetSpeedString(this Car car, ESpeedUnit speedUnit)
    {
        var speed = car.GetSpeedInt(speedUnit);
        return speedUnit switch
        {
            ESpeedUnit.Mph => $"{speed} mph",
            ESpeedUnit.Kph => $"{speed} kph",
            _ => string.Empty
        };
    }

    public static float GetSpeed(this Car car, ESpeedUnit speedUnit)
    {
        return speedUnit switch
        {
            ESpeedUnit.Mph => car.velocity * MpsToMph,
            ESpeedUnit.Kph => car.velocity,
            _ => 0f
        };
    }
}