using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional X2 gameplay module's dispatcher for $08:E167 contact flashes.</summary>
public interface IX2WeaponImpactEmitter
{
    void SpawnImpact(ushort weaponSlotAddress, Vector contact);
}
