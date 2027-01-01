using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X2;

public readonly record struct X2DashEffectRequests(bool Dust, bool Spark, Vector DustOrigin, Vector SparkOrigin);

/// <summary>X2 USA $08:9C70/C1D0: pre-motion smoke and the dash animation's fourth-update spark.</summary>
[Serializable]
public sealed class X2DashEffectControl
{
    private int age, dustCount;

    public X2DashEffectRequests Step(bool wasDashing, bool isDashing, bool submerged, byte logicCounter,
        Vector beforeMotion, Vector afterMotion, bool freeSlot, bool waterSurface) =>
        Step(wasDashing, isDashing, submerged, logicCounter, beforeMotion, afterMotion, freeSlot, waterSurface, false);

    internal X2DashEffectRequests Step(bool wasDashing, bool isDashing, bool submerged, byte logicCounter,
        Vector beforeMotion, Vector afterMotion, bool freeSlot, bool waterSurface, bool airborne)
    {
        if (!wasDashing && isDashing)
        {
            age = 0;
            dustCount = 0;
        }
        if (!wasDashing && !isDashing)
        {
            age = 0;
            return default;
        }
        age++;
        bool emitDust = !airborne && !submerged && !waterSurface && (logicCounter & 3) == 0 && dustCount < 6 && freeSlot;
        if (emitDust)
            dustCount++;
        return new(emitDust, isDashing && age == 4,
            new Vector(beforeMotion.X.Floor(), beforeMotion.Y.Floor() + 15),
            new Vector(afterMotion.X.Floor(), afterMotion.Y.Floor()));
    }
}
