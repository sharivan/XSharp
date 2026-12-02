namespace XSharp.Engine.Entities;

/// <summary>Temporary prepared presentation palette. Null leaves ordinary
/// equipment/charge palettes in control. Providers must not advance simulation
/// or load assets when queried; the last live provider wins.</summary>
public interface IPlayerPaletteEffect
{
    string GetPlayerPaletteName(Player player);
}
