using System;
using System.Collections.Generic;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;

namespace XSharp.Engine.Demos;

internal sealed partial class X3StageTaskClock
{
    // Component counts for the reviewed whole images. No tile content,
    // script addresses, object coordinates or device samples are needed.
    internal static int Components(int sheet, int pose) => sheet switch
    {
        0 => pose switch
        {
            28 => 11, 29 or 38 => 8, 37 => 12,
            51 or 52 => 9, 53 or 82 or 83 => 6, 84 or 85 => 7,
            13 => 5, 14 or 18 or 20 => 7, 15 or 17 or 22 => 8, 16 or 21 => 6, 19 => 10,
            3 or 4 or 8 => 5, 5 => 6, 1 or 2 or 6 or 9 or 11 or 33 or 35 or 81 => 9, 7 => 7,
            10 or 12 or 25 or 27 => 10, 23 or 32 or 49 or 50 => 7, 34 => 11, 0 or 24 or 26 or 43 or 54 or 56 or 59 => 8, 57 => 9, 58 => 10, 36 or 55 => 12, _ => 0
        },
        0x5D => pose switch
        {
            28 or 29 or 37 or 38 => 2,
            51 or 52 => 2, 53 => 6, 82 or 83 or 84 or 85 => 1,
            16 => 5, 23 => 4, 4 or 11 or 14 or 15 or 18 or 25 or 32 or 34 or 43 or 49 or 50 or 54 or 55 or 57 or 58 => 3,
            >= 0 and <= 13 or 17 or (>= 19 and <= 22) or 24 or 26 or 27 or 33 or 35 or 36 or 56 or 59 or 81 => 2, _ => 0
        },
        0x5F => pose switch
        {
            28 or 37 => 6, 29 or 38 => 7,
            51 or 52 => 3, 53 => 1, 82 or 83 or 84 or 85 => 6,
            13 or 18 or 19 => 1, 14 => 4, 15 or 16 or 17 or 20 or 21 or 22 => 6,
            3 or 8 or 9 => 1, 23 => 4, 4 or 24 or 26 or 33 or 35 or 43 or 54 or 55 or 57 or 58 => 2, 25 or 34 or 81 => 5, 27 or 32 or 36 => 4, 59 => 3, 0 or 1 or 2 or 5 or 6 or 7 or 10 or 11 or 12 or 49 or 50 or 56 => 6, _ => 0
        },
        0x10 => pose switch
        {
            0 => 2, 1 => 4, 2 or 3 or 4 => 8, 5 or 8 or 9 => 9, 6 => 1, 7 => 11, 10 => 5,
            11 or 14 => 10, 13 or 15 or 16 => 8, 17 => 13, 18 => 11,
            12 or 19 or 24 => 1, 20 or 40 => 7, 21 => 9, 22 => 8, 23 => 5, 25 or 26 => 3,
            35 or 36 or 37 => 10, 38 or 39 => 11, 41 or 42 => 8, 43 => 12, 44 => 20,
            50 or 51 or 52 or 53 or 58 => 4, 59 or 61 => 5, 60 => 6, _ => 0
        },
        0x6F or 0x70 or 0x71 => pose switch
        {
            0 or 1 or 20 or 21 => 2, 2 or 3 or 18 or 19 => 4, 4 or 5 or 16 or 17 => 6,
            >= 6 and <= 15 => 8, _ => 0
        },
        9 => pose switch
        {
            0 or 1 or 3 or 30 or 31 => 9, 2 or 4 or 15 or 16 => 4, 5 or 8 => 3,
            6 or 7 or 13 or 14 or 17 or (>= 19 and <= 21) or 23 or 24 or (>= 27 and <= 29) => 2,
            18 or 22 => 4, 9 or 10 or 11 or 12 or 25 or 26 => 1, _ => 0
        },
        0x1F => pose switch { 5 => 6, 6 => 11, 22 => 2, 23 or 24 or 26 => 1, _ => 0 },
        0x2B => pose switch
        {
            12 => 14, 13 => 11, 14 or 15 or 16 => 7, 17 => 8,
            20 or 24 => 4, 21 or 22 or 25 or 27 => 1, 26 => 2, _ => 0
        },
        0x9E => pose switch { 2 => 7, 3 => 10, 4 => 8, >= 12 and <= 15 => 1, _ => 0 },
        0x3A when pose is 7 or 8 => 1,
        0x20 => pose switch
        {
            0 or (>= 2 and <= 9) => 22, 1 or 21 or 22 or 23 => 18, 30 => 10, 31 => 20,
            >= 17 and <= 20 => 2, (>= 11 and <= 16) or 33 => 1, _ => 0
        },
        0x41 when pose == 1 => 4,
        0x2A when pose == 1 => 20,
        0x2A when pose is 19 or 20 => 3,
        8 => pose switch { 5 or 6 or 8 or 9 or 10 => 4, 7 => 5, 11 => 6, 13 => 2, _ => 0 },
        0x12 => pose switch { >= 2 and <= 5 => 4, >= 6 and <= 9 => 2, _ => 0 },
        0x17 => pose switch { >= 0 and <= 2 => 4, >= 3 and <= 7 => 1, 31 => 2, _ => 0 },
        0x39 => pose switch { 0 or 2 => 4, 1 => 10, 3 or 4 or 5 => 6, _ => 0 },
        0x60 when pose is 0 or 1 or 2 => 3,
        0x60 when pose == 4 => 2,
        0x60 when pose is 3 or 5 or 11 or 12 => 4,
        0x60 when pose is >= 6 and <= 10 => 7,
        _ => 0
    };

    // Command zero keeps the component if its top edge is in [-15,223].
    // Count groups at a common height. Vertical mirroring also subtracts
    // the component height. A horizontal mirror only changes the cost.
    internal static int AcceptedComponents(int sheet, int pose, int count, int dy, bool inverted)
    {
        // The upward spark extends to +51 or -59 when mirrored.
        // The other reviewed rows fit in [-32,21].
        if (sheet != 0x39 && dy is >= 17 and <= 202) return count;

        int Row(int offset, int quantity = 1, int height = 8)
        {
            int top = dy + (inverted ? -offset - height : offset);
            return top is >= -15 and < 224 ? quantity : 0;
        }

        // The four middle recoil poses translate the same seven pieces.
        int Recoil(int y) => Row(y) + Row(y - 5) + Row(y - 12, 2) + Row(y - 19) + Row(y - 21, 2);

        return (sheet, pose) switch
        {
            (0, 0 or 1 or 2) => Row(-24) + Row(-16, 1, 16) + Row(-8, 2) + Row(0)
                + Row(0, 1, 16) + Row(8, 2) + (pose == 0 ? 0 : Row(-10)),
            (0x5D, 0 or 1 or 2) => Row(-5, 2),
            (0, 51) => Row(-22, 1, 16) + Row(-6, 1, 16) + Row(-6) + Row(-5) + Row(2) + Row(10, 4),
            (0, 52) => Row(-17, 1, 16) + Row(-9, 1, 16) + Row(-1, 2) + Row(7, 3) + Row(15, 2),
            (0 or 0x5D, 53) => Row(-25, 1, 16) + Row(-17) + Row(-9, 2, 16) + Row(7, 2, 16),
            (0x5D, 51 or 52) => Row(-4) + Row(-3),
            (0x5F, 51) => Row(4) + Row(12) + Row(4, 1, 16),
            (0x5F, 52) => Row(3) + Row(11) + Row(3, 1, 16),
            (0x5F, 53) => Row(7),
            (0x60, 0) => Row(10) + Row(12) + Row(13),
            (0x60, 1) => Row(2) + Row(3) + Row(5),
            (0x60, 2) => Row(-6) + Row(-5, 2),
            (0x60, 3) => Row(-11) + Row(-9) + Row(-8) + Row(-6),
            (0x60, 4) => Row(-18) + Row(-17),
            (0x60, 5) => Row(8, 3) + Row(-8, 1, 16),
            (0x60, 6) => Row(-16) + Row(-14, 2) + Row(-8) + Row(-6) + Row(1) + Row(3),
            (0x60, 7 or 8 or 9 or 10) => Recoil(pose switch { 7 => 4, 8 => 5, 9 => 7, _ => 8 }),
            (0x60, 11) => Row(-12) + Row(-3, 2) + Row(9),
            (0x60, 12) => Row(0) + Row(8, 3),
            (0, 82 or 83) => Row(-24, 1, 16) + Row(-8, 1, 16) + Row(8, 4),
            (0x5D, 82 or 83) => Row(-8, 1, 16),
            (0, 84) => Row(-16, 1, 16) + Row(-8) + Row(-1) + Row(0) + Row(0, 1, 16) + Row(8, 2),
            (0, 85) => Row(-16) + Row(-16, 1, 16) + Row(-13, 1, 16) + Row(0) + Row(0, 1, 16) + Row(8, 2),
            (0x5D, 84 or 85) => Row(pose == 84 ? -9 : -8),
            (0x5F, 0 or 1 or 2 or 50 or 82 or 83 or 84 or 85) => Row(0, 2) + Row(8, 4),
            (0, 49 or 50) => Row(-24) + Row(-16, 1, 16) + Row(-8) + Row(0) + Row(0, 1, 16) + Row(8, 2),
            (0x5D, 49 or 50) => Row(-13, 1, 16) + Row(-7, 2),
            (0x5F, 49) => Row(3, 2) + Row(8) + Row(11, 3),
            (0, 13) => Row(-24) + Row(-16, 1, 16) + Row(-9) + Row(-8) + Row(0, 1, 16),
            (0, 14) => Row(-24, 2) + Row(-16, 1, 16) + Row(-10) + Row(-8) + Row(0) + Row(0, 1, 16),
            (0, 15) => Row(-24) + Row(-16, 1, 16) + Row(-8) + Row(0, 2) + Row(0, 1, 16) + Row(1) + Row(8),
            (0, 16) => Row(-24) + Row(-16, 1, 16) + Row(-8) + Row(-8, 1, 16) + Row(0, 1, 16) + Row(8),
            (0, 17) => Row(-24) + Row(-16, 1, 16) + Row(-8, 2) + Row(0) + Row(0, 1, 16) + Row(8, 2),
            (0, 18) => Row(-24) + Row(-16, 1, 16) + Row(-9) + Row(-8) + Row(0) + Row(0, 1, 16) + Row(5),
            (0, 19) => Row(-24, 2) + Row(-16) + Row(-16, 1, 16) + Row(-10) + Row(-8) + Row(0, 2) + Row(7) + Row(8),
            (0, 20) => Row(-17, 1, 16) + Row(-15) + Row(-7, 3) + Row(-1, 1, 16) + Row(1, 1, 16),
            (0, 21) => Row(-24) + Row(-18) + Row(-16, 1, 16) + Row(-10, 1, 16) + Row(-7) + Row(0, 1, 16),
            (0, 22) => Row(-24) + Row(-16, 1, 16) + Row(-14) + Row(-8) + Row(-6, 1, 16) + Row(0) + Row(8, 2),
            (0x5D, 13) => Row(-12, 1, 16) + Row(-4),
            (0x5D, 14 or 18) => Row(pose == 14 ? -16 : -15, 1, 16) + Row(-4, 2),
            (0x5D, 15) => Row(-15, 1, 16) + Row(-8, 2),
            (0x5D, 16) => Row(-15) + Row(-8, 3) + Row(0),
            (0x5D, 17 or 19) => Row(pose == 17 ? -14 : -16, 1, 16) + Row(-6),
            (0x5D, 20 or 21 or 22) => Row(-14, 1, 16) + Row(pose == 21 ? -12 : -9),
            (0x5F, 13 or 18 or 19) => Row(pose == 19 ? 1 : 0, 1, 16),
            (0x5F, 14) => Row(0, 2) + Row(8, 2),
            (0x5F, 15) => Row(0) + Row(3, 2) + Row(4) + Row(8) + Row(11),
            (0x5F, 16) => Row(-6, 2) + Row(0) + Row(2) + Row(8, 2),
            (0x5F, 17) => Row(-7) + Row(1, 2) + Row(2) + Row(10, 2),
            (0x5F, 20) => Row(1) + Row(4, 2) + Row(5) + Row(9) + Row(12),
            (0x5F, 21) => Row(-5, 2) + Row(0) + Row(3) + Row(8, 2),
            (0x5F, 22) => Row(-6) + Row(2, 2) + Row(3) + Row(11, 2),
            (0, 23) => Row(-19, 1, 16) + Row(-19) + Row(-11) + Row(-3, 2) + Row(5, 1, 16) + Row(10),
            (0x5D, 23) => Row(-15) + Row(-14) + Row(-7) + Row(-6),
            (0x5F, 23) => Row(3, 2) + Row(11, 2),
            (0, 24) => Row(-25, 2) + Row(-17, 2) + Row(-9, 2) + Row(-2, 1, 16) + Row(14),
            (0x5D, 24) => Row(-19, 2),
            (0x5F, 24) => Row(0, 1, 16) + Row(16),
            (0, 25) => Row(-26) + Row(-24, 2) + Row(-16, 3) + Row(-8, 2) + Row(0, 1, 16) + Row(16),
            (0x5D, 25) => Row(-24) + Row(-23) + Row(-15),
            (0, 26) => Row(-23, 1, 16) + Row(-19, 2) + Row(-15) + Row(-7, 1, 16) + Row(9, 2) + Row(17),
            (0x5D, 26) => Row(-19) + Row(-18),
            (0, 27) => Row(-24) + Row(-16, 2) + Row(-10, 2) + Row(-8, 2) + Row(0, 1, 16) + Row(16, 2),
            (0x5D, 27) => Row(-10, 2),
            (0, 33) => Row(-25) + Row(-21) + Row(-17, 2) + Row(-11) + Row(-9, 2) + Row(-2, 1, 16) + Row(14),
            (0x5D, 33) => Row(-19) + Row(-18, 1, 16),
            (0x5F, 33) => Row(0, 1, 16) + Row(16),
            (0, 34) => Row(-24, 2) + Row(-16, 3) + Row(-11, 2) + Row(-8, 2) + Row(0, 1, 16) + Row(16),
            (0x5D, 34) => Row(-23) + Row(-18, 1, 16) + Row(-15),
            (0x5F, 25 or 34) => Row(-4) + Row(4, 2) + Row(12) + Row(20),
            (0, 35) => Row(-23, 1, 16) + Row(-19) + Row(-15) + Row(-10, 2)
                + Row(-7, 1, 16) + Row(9, 2) + Row(17),
            (0x5D, 35) => Row(-18) + Row(-17, 1, 16),
            (0x5F, 26 or 35) => Row(2, 1, 16) + Row(18),
            (0, 36) => Row(-24) + Row(-16, 2) + Row(-14) + Row(-10, 2)
                + Row(-8, 2) + Row(-6) + Row(0, 1, 16) + Row(16, 2),
            (0x5D, 36) => Row(-16, 1, 16) + Row(-12),
            (0, 28) => Row(-23) + Row(-15, 2) + Row(-7, 4) + Row(1) + Row(1, 1, 16) + Row(9) + Row(17),
            (0, 29) => Row(-16, 1, 16) + Row(-8) + Row(-3, 2) + Row(0) + Row(0, 1, 16) + Row(8, 2),
            (0, 37) => Row(-23) + Row(-15, 2) + Row(-8, 2) + Row(-7, 3) + Row(1) + Row(1, 1, 16) + Row(9) + Row(17),
            (0, 38) => Row(-16, 1, 16) + Row(-8, 3) + Row(0) + Row(0, 1, 16) + Row(8, 2),
            (0x5D, 28) => Row(-7, 2),
            (0x5D, 29) => Row(-4) + Row(-3),
            (0x5D, 37) => Row(-15, 1, 16) + Row(-7),
            (0x5D, 38) => Row(-14, 1, 16) + Row(-4),
            (0x5F, 28) => Row(0) + Row(5) + Row(6) + Row(8) + Row(13, 2),
            (0x5F, 37) => Row(0) + Row(5, 2) + Row(8) + Row(13, 2),
            (0x5F, 29 or 38) => Row(-4) + Row(0, 2) + Row(8, 4),
            (0x5F, 27 or 36) => Row(2) + Row(7) + Row(10) + Row(15),
            (0, 81) => Row(-24) + Row(-16) + Row(-16, 1, 16) + Row(-8, 2)
                + Row(0) + Row(0, 1, 16) + Row(8, 2),
            (0x5D, 81) => Row(-6, 2),
            (0x5F, 81) => Row(0) + Row(2) + Row(8, 2) + Row(10),
            (0x1F, 5) => Row(-20) + Row(-12) + Row(-8) + Row(0) + Row(4) + Row(12),
            (0x1F, 6) => Row(-19, 2) + Row(-11) + Row(-11, 1, 16) + Row(-4, 1, 16)
                + Row(-3, 3) + Row(4) + Row(12, 2),
            (0x1F, 22) => Row(5) + Row(13),
            (0x1F, 23) => Row(-19),
            (0x1F, 24) => Row(4),
            (0x1F, 26) => Row(-3),
            (0x2B, 12) => Row(-6, 3) + Row(-5, 2, 16) + Row(0) + Row(2, 4) + Row(8, 4),
            (0x2B, 13) => Row(-6) + Row(-5, 2, 16) + Row(2, 4) + Row(8, 4),
            (0x2B, >= 14 and <= 16) => Row(-8 - 2 * (pose - 14)) + Row(-6, 2, 16) + Row(8, 4),
            (0x2B, 17) => Row(-14) + Row(-10) + Row(-6, 2, 16) + Row(8, 4),
            (0x2B, 20) => Row(-7, 2) + Row(1, 2),
            (0x2B, 21 or 22) => Row(-7, 1, 16),
            (0x2B, 24) => Row(8, 4),
            (0x2B, 25 or 27) => Row(-4),
            (0x2B, 26) => Row(-8) + Row(0),
            (0x9E, 2) => Row(-16, 2, 16) + Row(-8) + Row(-4) + Row(-1) + Row(-1, 2, 16),
            (0x9E, 3 or 4) => Row(-16, 2, 16) + Row(-8, 2) + Row(-1, 2) + Row(-1, 2, 16)
                + (pose == 3 ? Row(-16) + Row(7) : 0),
            (0x9E, >= 12 and <= 15) => Row(-3),
            (0x3A, 7) => Row(-8, 1, 16),
            (0x3A, 8) => Row(-4),
            (0x39, 0) => Row(20, 2) + Row(28, 2),
            (0x39, 1) => Row(20, 2) + Row(26, 2) + Row(28, 2) + Row(34, 2) + Row(36, 2),
            (0x39, 2) => Row(28, 2) + Row(36, 2, 16),
            (0x39, 3) => Row(32, 2) + Row(40, 2) + Row(48, 2),
            (0x39, 4) => Row(34, 2) + Row(43, 2) + Row(50, 2),
            (0x39, 5) => Row(35, 2) + Row(44, 2) + Row(51, 2),
            (0x2A, 1) => Row(-24, 2) + Row(-20) + Row(-16, 4) + Row(-16, 1, 16)
                + Row(-8, 4) + Row(0, 3) + Row(0, 1, 16) + Row(8) + Row(8, 2, 16) + Row(16),
            (0x2A, 19 or 20) => Row(-5, 2) + Row(-3),
            // Ice chips, paired shell pieces and the Crablaster spark.
            // A pair can straddle a clip edge when its two heights differ.
            // The ordinary windup shares one large tile across these poses.
            (0x10, 0) => Row(-8, 1, 16) + Row(-4),
            (0x10, 1) => Row(-8, 1, 16) + Row(-6, 2) + Row(-3),
            (0x10, 2 or 3 or 4) => Row(-8, 1, 16) + Row(-8, 2) + Row(-4, 3) + Row(-1, 2),
            (0x10, 5) => Row(-8, 1, 16) + Row(-8, 4) + Row(-1, 4),
            (0x10, 6) => Row(-8, 1, 16),
            (0x10, 7 or 8 or 9) => Row(-8, 2, 16) + Row(-8, pose == 7 ? 4 : 3)
                + Row(-4) + Row(-1, pose == 7 ? 3 : 2) + Row(0),
            (0x10, 10) => Row(-8, 2, 16) + Row(-8) + Row(-4) + Row(0),
            (0x10, 11 or 16) => Row(-8, 1, 16) + Row(-8, 3) + Row(-1, 3)
                + (pose == 11 ? Row(-6, 2) + Row(-3) : Row(-4)),
            (0x10, 13 or 14 or 15) => Row(-8, 1, 16) + Row(-8, 2) + Row(-1, 2)
                + (pose == 14 ? Row(-6, 2) + Row(-4, 2) + Row(-3) : Row(-4, 3)),
            (0x10, 17 or 18) => Row(-8, 1, 16) + Row(-8, 4) + Row(-1, 2) + Row(0, 2)
                + (pose == 17 ? Row(-6, 2) + Row(-4) + Row(-3) : Row(-4, 2)),
            (0x10, 12 or 19) => Row(-4),
            (0x10, 23) => Row(-9, 2) + Row(-1, 3),
            // Both tips recede before the standing shield settles.
            (0x10, 38) => Row(-19, 2) + Row(-13, 2) + Row(-9, 1, 16)
                + Row(-7, 2) + Row(-5, 2) + Row(-1, 2),
            (0x10, 39 or 40) => Row(-19) + Row(-13, 1, 16) + Row(-9, 1, 16)
                + Row(-6, 2) + Row(-1, 2) + (pose == 39 ? Row(-13, 2) + Row(-5, 2) : 0),
            (0x10, 41) => Row(-28) + Row(-22, 2) + Row(-4, 2) + Row(14, 2) + Row(20),
            (0x10, 42) => Row(-20) + Row(-16, 2) + Row(-4, 2) + Row(8, 2) + Row(12),
            (0x10, 43) => Row(-19) + Row(-13, 2) + Row(-12) + Row(-4, 4) + Row(3) + Row(4, 2) + Row(10),
            (0x10, 44) => Row(-17, 2) + Row(-14) + Row(-9, 4) + Row(-7) + Row(-4, 4) + Row(-3)
                + Row(0, 4) + Row(4) + Row(8, 2),
            (0x10, 50) => Row(-8, 2) + Row(-1, 2),
            (0x10, 51) => Row(-12, 2) + Row(-4) + Row(-4, 1, 16),
            (0x10, 52 or 53) => Row(-16, 1, 16) + Row(-4, 2) + Row(0, 1, 16),
            (0x10, 58) => Row(-8) + Row(0, 3),
            (0x10, 59) => Row(-10) + Row(-8) + Row(0, 3),
            (0x10, 60) => Row(-10) + Row(-7) + Row(-3) + Row(0, 3),
            (0x10, 61) => Row(-12) + Row(-4) + Row(0, 3),
            (0x20, 0) => Row(-18, 2) + Row(-10, 6) + Row(-2, 2, 16) + Row(1, 4) + Row(4, 4) + Row(8, 4),
            (0x20, 1) => Row(-10, 4) + Row(-2, 2, 16) + Row(1, 4) + Row(4, 4) + Row(8, 4),
            (0x20, 21) => Row(-10, 4) + Row(-2, 2, 16) + Row(-1) + Row(1, 4) + Row(4, 3) + Row(5, 2) + Row(8, 2),
            (0x20, 22) => Row(-10, 4) + Row(-2, 2, 16) + Row(0, 2) + Row(1, 2) + Row(2) + Row(4, 5) + Row(8, 2),
            (0x20, 23) => Row(-10, 4) + Row(-2, 2, 16) + Row(1, 2) + Row(2, 2) + Row(3)
                + Row(4, 2) + Row(5) + Row(6, 2) + Row(8, 2),
            (0x20, 30) => Row(-16, 2) + Row(-16, 2, 16) + Row(-8, 2) + Row(0, 4, 16),
            (0x20, 31) => Row(-24, 4) + Row(-16, 2) + Row(-16, 2, 16) + Row(-8, 4)
                + Row(0, 2) + Row(0, 4, 16) + Row(8, 2),
            (0x20, 2) => Row(-18, 2) + Row(-10, 6) + Row(-2, 2, 16)
                + Row(-1) + Row(1, 4) + Row(4, 3) + Row(5, 2) + Row(8, 2),
            (0x20, 3) => Row(-18, 2) + Row(-10, 6) + Row(-2, 2, 16)
                + Row(0, 2) + Row(1, 2) + Row(2) + Row(4, 5) + Row(8, 2),
            (0x20, 4) => Row(-18, 2) + Row(-10, 6) + Row(-2, 2, 16)
                + Row(1, 2) + Row(2, 2) + Row(3) + Row(4, 2) + Row(5) + Row(6, 2) + Row(8, 2),
            (0x20, 5 or 7) => Row(-19, 2) + Row(-11, 6) + Row(-3, 2, 16)
                + Row(1, 2) + Row(2, 2) + Row(4, 4) + Row(8, 4),
            (0x20, 6) => Row(-20, 2) + Row(-12, 6) + Row(-4, 2, 16)
                + Row(1, 2) + Row(2, 2) + Row(3, 2) + Row(4, 2) + Row(8, 4),
            (0x20, 8) => Row(-18, 2) + Row(-10, 6) + Row(-2, 2, 16)
                + Row(0) + Row(1, 2) + Row(2, 2) + Row(4, 3) + Row(6, 2) + Row(8, 2),
            (0x20, 9) => Row(-17, 2) + Row(-9, 6) + Row(-1, 2, 16)
                + Row(-1) + Row(0) + Row(1, 3) + Row(4, 5) + Row(8, 2),
            (0x20, 13 or 16) => Row(-5),
            (0x20, 14) => Row(-2),
            (0x20, 15) => Row(-3),
            (0x20, 17) => Row(-3, 2),
            (9, 9 or 11) => Row(-7, 1, 16),
            (9, 10 or 12) => Row(-8, 1, 16),
            (9, 17) => Row(-8, 2, 16),
            (9, 18) => Row(-7, 2) + Row(1, 2),
            (9, 19 or 20 or 23) => Row(-20, 1, 16) + Row(pose == 19 ? 5 : 4, 1, 16),
            (9, 21 or 29) => Row(-23, 1, 16) + Row(8, 1, 16),
            (9, 22) => Row(-15, 2) + Row(8, 2),
            (9, 24) => Row(-19, 1, 16) + Row(3, 1, 16),
            (9, 25 or 26) => Row(pose == 25 ? -3 : -4),
            (9, 27 or 28) => Row(-13) + Row(5),
            (0x20, 18) => Row(-4, 2),
            (0x20, 19) => Row(-7) + Row(1),
            (0x20, 20) => Row(-10) + Row(-2),
            (0x20, 11 or 12 or 33) => Row(-8, 1, 16),
            (0x17, 0) => Row(-8, 2) + Row(0, 2),
            (0x17, 1 or 2) => Row(-8, 2) + Row(-1, 2),
            (0x17, 3) => Row(-4),
            (0x17, >= 4 and <= 7) => Row(-8, 1, 16),
            (0x17, 31) => Row(-8) + Row(-7),
            (0x12, >= 2 and <= 5) => Row(-8, 2) + Row(0, 2),
            (0x12, >= 6 and <= 9) => Row(-4, 2),
            _ => 0 // Unreviewed rows retain the conservative bound.
        };
    }

    // The managed strip repeats a cell for its whole native duration.
    private static int ExplosionImage(int step) => step switch
    {
        0 or >= 3 and <= 5 => 5,
        1 or 2 => 6,
        >= 6 and <= 19 => 7 + (step - 6) / 3,
        20 or 21 => 13,
        _ => -1
    };

    private sealed partial class Sweep
    {
        private int records, examined, accepted, mirrors;
        public List<Cx4SpriteRecord> Sprites { get; }
        public int Records => records;
        public int Device => Cx4SpriteWork.MinimumCycles(16, records, examined, accepted, mirrors);

        private void Submit(int sheet, int image, int y, bool right, bool inverted)
        {
            int count = Components(sheet, image);
            if (count == 0)
                throw new NotSupportedException("Unknown component count.");
            // Optional timing inputs in sweep order, before the list packer.
            Sprites?.Add(new((byte)sheet, (byte)image, (byte)((right ? 64 : 0) | (inverted ? 128 : 0)), (ushort)y));
            records++;
            examined += count;
            mirrors += count * ((right ? 1 : 0) + (inverted ? 1 : 0));
            accepted += AcceptedComponents(sheet, image, count, y - after.Top, inverted);
        }

        // The falling strip has one image. Landing spends the first tick
        // before the shared idle strip runs its eight-frame loop.
        private static int HealthImage(int falling, bool idle, int frame) => !idle ? falling : falling + (frame switch
        {
            0 or 7 => 1,
            1 or 2 or 5 or 6 => 2,
            3 or 4 => 3,
            _ => throw new NotSupportedException("Unknown health animation cell.")
        });

        private void Submit(Actor actor)
        {
            int frame = actor.Image;
            int sheet;
            switch (actor.Owner)
            {
                case ChargingEffect particle:
                    sheet = 0x6E + particle.X3Particle.Stage;
                    break;
                case X3FrostShieldWeapon or X3FrostFragment or X3FrostTrail:
                    sheet = 0x10;
                    break;
                case X3DashDust:
                case IX3TaskActor when actor.Enemy is { Family: 0x10, Phase: 16 }:
                    sheet = 0x17;
                    frame = frame switch { 0 => 3, 4 => 4, 9 => 5, 14 => 6, 17 => 7, 20 => 31, _ => -1 };
                    break;
                case X3RecoilSpark:
                    sheet = 0x60;
                    break;
                case X3GroundDashSpark spark:
                    sheet = spark.Sheet;
                    break;
                case IX3TaskActor when actor.Enemy is { Family: 0x2B, Stage: 0x2B }:
                    sheet = 0x2B;
                    break;
                case X3BusterTrailEffect:
                    sheet = 0x9E;
                    frame += 12;
                    break;
                case IX3TaskActor when actor.Enemy is { Family: 0x2B, Stage: 0x1F }:
                    sheet = 0x1F;
                    break;
                case X3WeaponImpact:
                    sheet = 0x17;
                    break;
                case X3SmallExplosionEffect:
                    sheet = 8;
                    break;
                case IX3TaskActor when actor.Enemy is { Family: 0x2B, Stage: 9 }:
                    sheet = 9;
                    break;
                case BigHealthRecover big:
                    sheet = 0x12;
                    frame = HealthImage(2, big.State == BigHealthRecoverState.IDLE, frame);
                    break;
                case SmallHealthRecover smallHealth:
                    sheet = 0x12;
                    frame = HealthImage(6, smallHealth.State == SmallHealthRecoverState.IDLE, frame);
                    break;
                default:
                    sheet = actor.Enemy.Family switch { 3 or 4 or 6 => 9, 0x2B or 0x11 => 0x20, _ => -1 };
                    break;
            }
            Submit(sheet, frame, actor.Y, actor.Right && actor.Owner is not (Item or X3SmallExplosionEffect or X3WeaponImpact) && actor.Enemy.Family != 0x10,
                actor.Owner is Sprite { UpsideDown: true });
        }

        private void Tick(ushort page, Actor old, Actor now, bool rebound = false)
        {
            // The terminal airborne cells jump to themselves. Their
            // timer reload distinguishes the loop from a continuing tick.
            bool airLoop = page == PlayerPage && old.Image == now.Image && before.Ticks == 1 && after.Ticks == 4 &&
                (after.Movement, now.Image) is (PlayerState.JUMP or PlayerState.GOING_UP, 25 or 34)
                    or (PlayerState.FALL, 27 or 36);
            bool expired = !rebound && (old.Image != now.Image || airLoop);
            display += X3AnimationTick.MinimumCycles(page, expired);
            if (!expired) return;

            // $04:B95F reads a relative word only at the end of a loop.
            // A lower image number alone is insufficient. For instance
            // the stationary platform has seven ordinary 4 -> 3 steps.
            bool loop = (old.Image, now.Image) switch
            {
                (12, 3) or (22, 13) => page == PlayerPage,
                (22, 20) => old.Owner is X3FrostShieldWeapon { Charged: false },
                (NativeChargeParticles.Images - 1, 0) => old.Owner is ChargingEffect,
                (4, 0) => old.Owner is X3GravityWellPlatform,
                (8, 4) => old.Enemy.Family == 3,   // Earth Commander rotor
                (31, 0) or (12, 9) => old.Enemy.Family == 6,
                (22, 21) or (27, 19) or (28, 23) => old.Enemy is { Family: 4, Phase: 6 },
                (33, 11) => old.Enemy.Family == 9, // Crablaster spark
                _ => false
            };
            if (loop || airLoop) display += X3AnimationTick.LoopCycles(page);
        }

        private bool Check(ushort page, Actor actor, X3WindowKind kind)
        {
            var camera = page < 0x1818 ? before : after;
            var window = new X3ActorWindowClock(kind, page, actor.X, actor.Y, (ushort)camera.Left, (ushort)camera.Top,
                0, actor.Priority);
            bool result = window.Advance(state, out int cost);
            visibility += cost;
            return result;
        }

        private bool Draw(ushort page, Actor position, Actor now)
        {
            bool visible = Check(page, position, X3WindowKind.Ordinary);
            if (visible != now.Visible)
                throw new NotSupportedException("The projected window and actor visibility disagree.");
            if (visible && now.Priority != 12) Submit(now);
            return visible;
        }
    }
}
