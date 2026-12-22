using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Snow Slider effect selectors resolved through $3F:917F.</summary>
public sealed class SnowRiderFragment : X3ShatterPiece
{
    [Precache]
    internal static void Precache() { }

    // $07:E0B6 chooses selectors 4..7 for the vehicle and 13..16 for the pilot.
    internal static void Emit(SnowRider vehicle) => EmitPieces<SnowRiderFragment>(vehicle, [15, 16, 17, 18]);
    internal static void Emit(SnowRiderPilot pilot) => EmitPieces<SnowRiderFragment>(pilot, [19, 20, 21, 22]);

    // $08:BDBC makes three independent allocation attempts, all using selector 3.
    internal static void Emit(SnowRiderPellet ice) => EmitPieces<SnowRiderFragment>(ice, [7, 7, 7]);
}
