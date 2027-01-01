using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

internal enum PilotCell { Narrow, Middle, Wide, Windup, StrikeX2, StrikeX3 }

/// <summary>Offsets for the existing right-facing cockpit cells. All three games' $6A
/// assemblies face left. X is the horizontal centre of the native head piece
/// and Y is the top visible row, including the six blank rows in a strike's
/// upper 8x8 piece. Only the head and shoulders are above the cockpit.</summary>
internal readonly record struct RideArmorPilotPose(PilotCell Cell, int X, int Y, bool ShiftShoulders = false)
{
    internal Vector Pivot(Vector origin, Direction facing) =>
        origin + (-X * facing.GetHorizontalSignal(), Y);

    internal static bool TryGet(OriginalGame game, int image, out RideArmorPilotPose pose)
    {
        // X1 advances the rider's $6A images independently of the chassis.
        // Its extended fist uses the same 20-pixel cell as X2.
        if (game == OriginalGame.X1 && image is >= 0 and <= 22)
        {
            pose = image switch
            {
                0 => new(PilotCell.Wide, 3, -37),
                1 => new(PilotCell.Narrow, 3, -41),
                2 => new(PilotCell.Middle, 3, -40),
                3 => new(PilotCell.Windup, 1, -37),
                4 or 5 => new(PilotCell.StrikeX2, 4 - image, -37),
                6 or 19 => new(PilotCell.Wide, 3, -39),
                7 => new(PilotCell.Windup, 1, -39),
                8 or 9 => new(PilotCell.StrikeX2, 8 - image, -39),
                10 => new(PilotCell.Wide, 1, -36),
                11 => new(PilotCell.Wide, -1, -35),
                12 => new(PilotCell.Wide, -2, -33),
                13 => new(PilotCell.Windup, -4, -33),
                14 or 15 => new(PilotCell.StrikeX2, 9 - image, -33),
                16 => new(PilotCell.Wide, 19, -24),
                17 => new(PilotCell.Wide, 17, -29),
                18 => new(PilotCell.Wide, 13, -33),
                _ => new(PilotCell.Wide, 3, image - 56) // 20..22
            };
            return true;
        }

        // $0D:A3C7 in X2. The entries after 35 are vehicle effects.
        if (game == OriginalGame.X2 && image is >= 0 and <= 35)
        {
            pose = image switch
            {
                0 => new(PilotCell.Wide, 0, -36),
                1 or 5 => new(PilotCell.Wide, 0, -39),
                2 or 4 or 6 or 8 => new(PilotCell.Middle, 0, -38),
                3 or 7 => new(PilotCell.Narrow, 0, -37),
                9 => new(PilotCell.Windup, -2, -36),
                10 => new(PilotCell.StrikeX2, -3, -36),
                11 => new(PilotCell.StrikeX2, -4, -36),
                12 => new(PilotCell.Wide, 0, -37),
                13 => new(PilotCell.Wide, 0, -38),
                14 => new(PilotCell.Wide, 0, -34),
                15 => new(PilotCell.Wide, 0, -35),
                16 => new(PilotCell.Windup, -2, -37),
                17 => new(PilotCell.StrikeX2, -3, -37),
                18 => new(PilotCell.StrikeX2, -4, -37),
                19 => new(PilotCell.Middle, -1, -35),
                20 => new(PilotCell.Narrow, -3, -34),
                21 => new(PilotCell.Windup, -5, -34),
                22 or >= 31 => new(PilotCell.StrikeX2, -6, -34),
                23 => new(PilotCell.StrikeX2, -7, -34),
                24 => new(PilotCell.Wide, 3, -37),
                25 => new(PilotCell.Wide, 6, -33),
                26 => new(PilotCell.Wide, 9, -27),
                _ => new(PilotCell.Wide, -3, -33) // 27..30
            };
            return true;
        }

        // $0D:A5AD in X3. The pilot and all four chassis share scripts at
        // $3F:D589, but the pivot and hand position belong to the pilot.
        if (game == OriginalGame.X3 && image is >= 0 and <= 46)
        {
            pose = image switch
            {
                0 or 18 or 36 or 39 => new(PilotCell.Wide, 3, -34),
                1 => new(PilotCell.Wide, 21, -18),
                2 => new(PilotCell.Wide, 16, -28),
                3 => new(PilotCell.Wide, 12, -33),
                4 => new(PilotCell.Wide, 2, -35),
                5 => new(PilotCell.Middle, 4, -36),
                6 => new(PilotCell.Narrow, 4, -36),
                7 => new(PilotCell.Narrow, 3, -35),
                8 or 37 or 40 => new(PilotCell.Middle, 3, -34),
                9 => new(PilotCell.Wide, 3, -35),
                10 => new(PilotCell.Middle, 3, -36),
                11 => new(PilotCell.Narrow, 3, -36),
                12 => new(PilotCell.Middle, 3, -35),
                13 or 19 => new(PilotCell.Windup, 1, -34),
                14 or 20 => new(PilotCell.StrikeX3, 1, -34),
                15 or 21 => new(PilotCell.StrikeX3, 0, -34),
                16 => new(PilotCell.Wide, 2, -33),
                17 or 26 or 27 or 28 or 29 or 42 => new(PilotCell.Wide, 1, -32),
                22 => new(PilotCell.Windup, -1, -32),
                23 or 24 or 30 => new(PilotCell.StrikeX3, -1, -32),
                // $6C/$6D move one pixel relative to $6A/$6B on Drill
                // and Dash. DashShot 44 keeps the ordinary narrow alignment.
                25 => new(PilotCell.Narrow, 2, -32, ShiftShoulders: true),
                31 => new(PilotCell.StrikeX3, -2, -31),
                32 or 33 or 34 or 35 => new(PilotCell.Wide, 4, -34),
                38 => new(PilotCell.Narrow, 4, -34),
                41 => new(PilotCell.Narrow, 3, -34),
                43 => new(PilotCell.Middle, 1, -32),
                44 => new(PilotCell.Narrow, 2, -32),
                45 => new(PilotCell.Middle, 2, -33),
                _ => new(PilotCell.Narrow, -2, -32, ShiftShoulders: true) // 46
            };
            return true;
        }

        pose = default;
        return false;
    }
}
