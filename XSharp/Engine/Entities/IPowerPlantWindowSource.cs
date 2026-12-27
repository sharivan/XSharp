using XSharp.Engine.Levels;

namespace XSharp.Engine.Entities;

/// <summary>Supplies light regions before the map planes are drawn.</summary>
public interface IPowerPlantWindowSource
{
    void CollectWindows(PowerPlantWindows windows, int targetWidth, int targetHeight);
}
