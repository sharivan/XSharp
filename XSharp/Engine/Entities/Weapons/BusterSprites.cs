using System.Collections.Generic;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Source rectangles in the existing trilogy sheet. Presentation is separate from
/// projectile simulation: these frames do not claim native OAM or animation timing parity.</summary>
internal static class BusterSprites
{
    private static readonly Dictionary<(int, int), (int X, int Y, int W, int H)> X1Semi = new()
    {
        [(128, 563)] = (138, 274, 15, 14),
        [(147, 558)] = (158, 269, 24, 24),
        [(176, 564)] = (187, 275, 28, 12),
        [(210, 566)] = (221, 277, 32, 8),
        [(379, 562)] = (388, 270, 40, 19),
        [(333, 564)] = (344, 275, 38, 12),
        [(292, 559)] = (303, 270, 36, 22),
        [(424, 563)] = (434, 274, 15, 14),
        [(443, 558)] = (454, 269, 24, 24)
    };
    private static readonly Dictionary<(int, int), (int X, int Y, int W, int H)> X1Full = new()
    {
        [(144, 440)] = (148, 319, 14, 20),
        [(164, 433)] = (199, 313, 32, 32),
        [(216, 433)] = (239, 313, 27, 32),
        [(261, 432)] = (271, 313, 40, 32),
        [(315, 438)] = (320, 319, 14, 20),
        [(336, 434)] = (341, 315, 24, 28),
        [(368, 434)] = (374, 315, 28, 28),
        [(400, 435)] = (406, 316, 26, 26),
        [(430, 434)] = (436, 315, 28, 28),
        [(462, 433)] = (468, 314, 30, 30),
        [(496, 432)] = (502, 313, 32, 32),
        [(532, 432)] = (538, 313, 32, 32)
    };
    private static readonly Dictionary<(int, int), (int X, int Y, int W, int H)> X3Full = new()
    {
        [(144, 440)] = (144, 599, 14, 20),
        [(170, 321)] = (166, 601, 23, 16),
        [(164, 433)] = (193, 594, 46, 32),
        [(216, 433)] = (249, 594, 40, 32),
        [(261, 432)] = (293, 594, 42, 32),
        [(315, 438)] = (387, 599, 14, 20),
        [(336, 434)] = (405, 595, 24, 28),
        [(368, 434)] = (441, 596, 28, 28),
        [(400, 435)] = (473, 597, 26, 26),
        [(430, 434)] = (503, 596, 28, 28),
        [(462, 433)] = (535, 595, 30, 30),
        [(496, 432)] = (569, 594, 32, 32),
        [(532, 432)] = (607, 594, 32, 32)
    };
    private static readonly Dictionary<(int, int), (int X, int Y, int W, int H)> X3SemiEnd = new()
    {
        [(487, 273)] = (478, 562, 16, 16),
        [(507, 269)] = (498, 558, 24, 24),
        [(535, 273)] = (526, 562, 16, 16),
        [(555, 270)] = (546, 559, 22, 22),
        [(581, 269)] = (572, 558, 24, 24),
        [(609, 269)] = (600, 558, 24, 24)
    };

    // Assembly offsets relative to the shot slot, before atlas trimming.
    private static void PrepareX1ChargePieces(SpriteSheet sheet, SpriteSheet.Frame pose, int left)
    {
        int[] geometry = left switch
        {
            148 => [-3,8,8, -3,-16,8, -8,-8,8, 0,-8,8, 0,0,8, -8,0,8],
            170 => [-9,-8,8, -1,-8,8, 7,-8,8, -9,0,8, -1,0,8, 7,0,8],
            199 => [-20,0,16, -4,0,16, -20,-16,16, -4,-16,16],
            239 => [-13,0,16, 3,0,16, -13,-16,16, 3,-16,16],
            271 => [-22,0,8, -22,-8,8, -14,0,16, 2,0,16, -14,-16,16, 2,-16,16],
            320 => [-5,8,8, -5,-16,8, 0,-8,8, -8,-8,8, -8,0,8, 0,0,8],
            341 => [8,8,8, 8,-16,8, 8,0,8, 8,-8,8, -8,0,16, -8,-16,16],
            _ => null
        };
        if (geometry != null)
            X1SpritePieces.Prepare(sheet, pose, geometry, trimmed: true);
    }

    // $8D:8606, assembly $0E. Positions are relative to a right-facing
    // projectile before clipping the transparent margins of the sheet.
    private static void AddX1SemiCharge(SpriteSheet sheet)
    {
        var firing = sheet.GetFrameSequence("SemiChargedShotFiring");
        var flying = sheet.GetFrameSequence("SemiChargedShot");
        var hitting = sheet.GetFrameSequence("SemiChargedShotHit");

        SpriteSheet.Frame Cell(int x, int y, int width, int height, int ox, int oy, Box hitbox, int[] parts)
        {
            var crop = new Box(x + ox, y + oy, x, y, width, height);
            var pose = sheet.AddFrame(crop, hitbox);
            pose.SourceBox = crop;
            X1SpritePieces.Prepare(sheet, pose, parts, trimmed: true);
            return pose;
        }

        int[] small = [-4,0,8, 4,0,8, -4,-8,8, 4,-8,8];
        int[] large = [-4,4,8, 4,4,8, 12,4,8, -4,-4,8, -4,-12,8, 4,-12,16];
        var start = Cell(138, 274, 15, 14, 4, 7, firing[0].Hitbox, small);
        var flare = Cell(158, 269, 24, 24, 4, 12, firing[2].Hitbox, large);
        var beam = Cell(187, 275, 28, 12, 4, 6, firing[4].Hitbox,
            [-4,-4,8, 4,-4,8, 12,-8,8, 12,0,8, 20,-8,8, 20,0,8]);
        var streak = Cell(221, 277, 32, 8, 4, 4, flying[0].Hitbox,
            [4,-4,8, 12,-4,8, 20,-4,8, -4,-4,8]);
        var wide = Cell(388, 270, 40, 19, 4, 11, flying[0].Hitbox,
            [-4,0,8, -4,-8,8, 20,0,8, 28,0,8, 20,-8,8, 28,-8,8, 12,-16,8, 4,-8,16]);
        var thin = Cell(344, 275, 38, 12, 4, 6, flying[0].Hitbox,
            [-4,-4,8, 4,-4,8, 12,0,8, 20,0,8, 28,0,8, 12,-8,8, 20,-8,8, 28,-8,8]);
        var tall = Cell(303, 270, 36, 22, 3, 10, flying[0].Hitbox,
            [-4,-4,8, 20,9,8, 20,-15,8, 20,1,8, 28,1,8, 20,-7,8, 28,-7,8, 4,-7,16]);
        var hit = Cell(434, 274, 15, 14, 4, 7, hitting[0].Hitbox, small);
        var burst = Cell(454, 269, 24, 24, 4, 12, hitting[2].Hitbox, large);

        // $AF:AB41, $AF:AB52 and $AF:AB60. Repeated ticks share one texture.
        void Sequence(string suffix, int loop, params SpriteSheet.Frame[] frames)
        {
            var sequence = sheet.AddFrameSquence("X1/SemiChargedShot" + suffix, loop);
            foreach (var frame in frames)
                sequence.Add(frame);
        }
        Sequence("Firing", -1, start, start, flare, flare, beam, beam, streak, streak, streak, streak);
        Sequence("", 0, wide, wide, thin, tall, tall, thin);
        Sequence("Hit", -1, hit, hit, burst, burst, burst, burst, hit, hit, hit, hit);
    }

    internal static void AddArmProfiles(SpriteSheet sheet)
    {
        void ArmFrame(string name, int x, int y, int width, int height)
        {
            var sequence = sheet.AddFrameSquence("X3/" + name, 0);
            sequence.AddFrame(new Box(x + width / 2, y + height / 2, x, y, width, height), Box.EMPTY_BOX);
        }
        // Existing source atlas projection; native OAM/trail composition remains independent.
        ArmFrame("ArmCore", 219, 658, 40, 40);
        ArmFrame("ArmOrb", 367, 674, 8, 8);
        ArmFrame("ArmFusion", 430, 662, 34, 32);
        ArmFrame("CrossCore", 703, 667, 28, 28);
        ArmFrame("CrossRay", 608, 658, 14, 14);
        var x2Core = sheet.AddFrameSquence("X2/ArmCore", 0);
        // $54 images $02..$04 share a component pivot. The atlas repeats
        // $02 before $04 and the two earlier crops are asymmetric.
        x2Core.AddFrame(new Box(197, 500, 184, 488, 29, 24), Box.EMPTY_BOX);
        x2Core.AddFrame(new Box(230, 500, 219, 484, 25, 32), Box.EMPTY_BOX);
        x2Core.AddFrame(new Box(300, 500, 285, 485, 30, 30), Box.EMPTY_BOX);
        var satellite = new Box(151, 500, 143, 492, 16, 16);
        sheet.AddFrameSquence("X2/ArmSatellite", 0).AddFrame(satellite, Box.EMPTY_BOX);
        var trail = sheet.AddFrameSquence("X2/ArmTrail", 0);
        trail.AddFrame(new Box(170, 500, 162, 492, 16, 16), Box.EMPTY_BOX);
        trail.AddFrame(satellite, Box.EMPTY_BOX);
        var x2Impact = sheet.AddFrameSquence("X2/ArmImpact", 0);
        foreach (var box in new[] { new Box(390, 500, 376, 486, 28, 28), new Box(416, 500, 404, 488, 24, 24), new Box(441, 500, 429, 488, 24, 24), new Box(467, 500, 455, 488, 24, 24), new Box(495, 500, 481, 486, 28, 28) })
            x2Impact.AddFrame(box, Box.EMPTY_BOX);
    }

    internal static void AddProfiles(SpriteSheet sheet)
    {
        AddArmProfiles(sheet);
        foreach (string game in new[] { "X1", "X2", "X3" })
            foreach (string name in new[] { "LemonShot", "LemonShotExplode", "SemiChargedShotFiring", "SemiChargedShot", "SemiChargedShotHit", "SemiChargedShotExplode", "ChargedShotFiring", "ChargedShot", "ChargedShotHit", "ChargedShotExplode" })
            {
                if (game == "X1" && name is "SemiChargedShotFiring" or "SemiChargedShot" or "SemiChargedShotHit")
                {
                    if (name == "SemiChargedShotFiring")
                        AddX1SemiCharge(sheet);
                    continue;
                }
                var original = sheet.GetFrameSequence(name);
                var target = sheet.AddFrameSquence(game + "/" + name, original.LoopFromFrame);
                for (int i = 0; i < original.Count; i++)
                {
                    // X1 $AF:E4EF starts on the update after slot allocation.
                    // $AF:E4FA then plays 2,2,3,4,4,3 instead of three two-tick holds.
                    int image = game == "X1" ? (name, i) switch
                    {
                        ("ChargedShotFiring", 1) => 0,
                        ("ChargedShot", 3) => 4,
                        ("ChargedShot", 5) => 2,
                        _ => i
                    } : i;
                    var frame = original[image];
                    Box box = frame.SourceBox;
                    var key = (box.Left.Floor(), box.Top.Floor());
                    var rect = (X: key.Item1, Y: key.Item2, W: box.Width.Floor(), H: box.Height.Floor());
                    if (name.StartsWith("SemiCharged"))
                    {
                        if (game != "X3" && X1Semi.TryGetValue(key, out var semi))
                            rect = semi;
                        if (game == "X3" && X3SemiEnd.TryGetValue(key, out var end))
                            rect = end;
                    }
                    else if (name.StartsWith("Charged"))
                    {
                        var map = game == "X1" ? X1Full : game == "X3" ? X3Full : null;
                        if (map != null && map.TryGetValue(key, out var charged))
                            rect = charged;
                    }
                    else if (game == "X3")
                        rect = (rect.X - 10, rect.Y + 282, rect.W, rect.H);
                    // Preserve each existing local pivot, centered when the source frame changes size.
                    var pivot = box.Origin - box.LeftTop + ((rect.W - box.Width) / 2, (rect.H - box.Height) / 2);
                    // These crops omit transparent margins. Reconstruct the
                    // assembly pivot before Animation applies its mirror transform.
                    // X2 $0D:F07E..F0A0 uses the same impact pivots as X1.
                    if (game == "X1" || game == "X2" && name == "LemonShotExplode")
                        pivot = (rect.X, rect.Y) switch
                        {
                            (148, 319) => (7, 10),
                            (170, 321) => (8, 8),
                            (199, 313) => (20, 16),
                            (239, 313) => (12, 16),
                            (271, 313) => (22, 16),
                            (320, 319) => (7, 10),
                            (341, 315) => (8, 14),
                            (137, 250) => (6, 6),
                            (154, 249) => (7, 7),
                            (172, 248) => (8, 8),
                            _ => pivot
                        };
                    var pose = target.AddFrame(new Box(rect.X + pivot.X, rect.Y + pivot.Y, rect.X, rect.Y, rect.W, rect.H), frame.Hitbox);
                    if (game == "X1" && name is "ChargedShotFiring" or "ChargedShot" or "ChargedShotHit")
                        PrepareX1ChargePieces(sheet, pose, rect.X);
                }
            }
        X2BusterPresentation.AddSequences(sheet);

        // $3A:08. The delayed samples use palette rows 0, 2 and 3, in variant order.
        var trail = sheet.AddFrameSquence("X3/ArmTrail");
        foreach (int y in new[] { 656, 690, 674 })
            trail.AddFrame(new Box(371, y + 4, 367, y, 8, 8), Box.EMPTY_BOX);
    }
}
