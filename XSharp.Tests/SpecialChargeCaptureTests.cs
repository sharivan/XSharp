using System.Buffers.Binary;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed class SpecialChargeCaptureTests
{
    private const string X2 = "XSHARP_TEST_X2_CAPTURES";
    private const string X3 = "XSHARP_TEST_X3_CAPTURES";

    [BizHawkCaptureTheory(X2)]
    [InlineData("Moth Stage (begin with neons)", 618)]
    [InlineData("Moth Stage (begin with burner)", 340)]
    [InlineData("Moth Stage (reaching the capsule)", 267)]
    [InlineData("Moth Stage (capsule)", 340)]
    [InlineData("Moth Stage (slope jumps)", 330)]
    public void X2ChargePaletteMatchesRecordedPrograms(string movie, int samples) =>
        CheckPalette(new X2BusterChargeControl(), X2, movie, samples);

    [BizHawkCaptureTheory(X3)]
    [InlineData("Frost Shield", 1726)]
    [InlineData("Tornado Fang", 249)]
    [InlineData("Catfish Stage (begin)", 22)]
    [InlineData("Catfish Stage (neons to heart tank)", 401)]
    [InlineData("Catfish Stage (heart tank)", 443)]
    [InlineData("Catfish Stage (climbing to body armor)", 780)]
    public void X3ChargePaletteMatchesRecordedPrograms(string movie, int samples) =>
        CheckPalette(new X3BusterChargeControl(), X3, movie, samples);

    private static void CheckPalette(SnesBusterChargeControl control, string variable, string movie, int count)
    {
        using var frames = File.OpenRead(Path.Combine(Environment.GetEnvironmentVariable(variable)!, movie, "scene-memory.bin"));
        byte[] previous = new byte[8192], sample = new byte[8192];
        int compared = 0;
        for (int i = 0; frames.Position < frames.Length; i++)
        {
            frames.ReadExactly(sample);
            if (sample[0xA33] != 0)
            {
                // Start each visible interval just before the first refresh. Only
                // movies already charging on frame zero need an initial palette.
                if (i == 0 || previous[0xA33] == 0)
                {
                    var start = i == 0 ? sample : previous;
                    control.Restore(new(start[0xA2F], start[0xA30], start[0xA33], start[0xA32], start[0xA5A],
                        start[0xA66], start[0xA67]), i == 0 ? Player.MovieChargePalette(control.Game, start) : null);
                }
                if (i != 0 && previous[0x9CC] != sample[0x9CC])
                {
                    bool special = sample[0xA0B] != 0;
                    if (previous[0xA0B] != sample[0xA0B])
                        control.Restore(control.TransferHeldCharge(control.Snapshot, previous[0xA0B] != 0,
                            special, arms: true, canStoreSaber: false), SnesChargePalette.Normal);
                    bool held = (sample[0xA0F] & 64) != 0;
                    bool pressed = (sample[0xA13] & 64) != 0;
                    bool frozen = previous[0xA46] != 0 || previous[0xA55] != 0;
                    if (special)
                        control.StepSpecial(held, pressed, frozen, canFire: true, arms: true);
                    else
                        control.Step(held, pressed, frozen, canFire: true, arms: true);
                }

                string note = $"{movie} sample {i}";
                Assert.True(control.Snapshot.PaletteIndex == sample[0xA5A] &&
                    control.Snapshot.PaletteTimer == sample[0xA32], $"{note} next selector / timer {control.Snapshot}");
                byte? program = Player.MovieChargePalette(control.Game, sample);
                Assert.True(program.HasValue && (control.HighlightPalette ? control.AppliedPaletteIndex : SnesChargePalette.Normal)
                    == program, $"{note} displayed {control.AppliedPaletteIndex}, expected {program}");
                if (control.HighlightPalette)
                {
                    var colors = control.PlayerPaletteLevel switch
                    {
                        1 => ChargingEffect.CHARGE_LEVEL_1_PALETTE,
                        2 => ChargingEffect.CHARGE_LEVEL_2_PALETTE,
                        4 => ChargingEffect.CHARGE_LEVEL_4_PALETTE,
                        _ => throw new InvalidDataException(note)
                    };
                    for (int c = 1; c < 16; c++)
                    {
                        int slot = control.Game == OriginalGame.X3 ? c switch { 1 => 13, 13 => 1, _ => c } : c;
                        var color = colors[slot];
                        int actual = (color.R >> 3) | (color.G >> 3) << 5 | (color.B >> 3) << 10;
                        int expected = BinaryPrimitives.ReadUInt16LittleEndian(sample.AsSpan(0x420 + c * 2));
                        Assert.True(actual == expected, $"{note} color {c}: {actual:X4} vs {expected:X4}");
                    }
                }
                compared++;
            }
            (previous, sample) = (sample, previous);
        }
        Assert.Equal(count, compared);
    }

    [BizHawkCaptureTheory(X3)]
    [InlineData("Frost Shield", 821, 996)]
    [InlineData("Frost Shield", 2611, 2760)]
    [InlineData("Frost Shield", 3416, 3508)]
    [InlineData("Frost Shield", 3784, 3819)]
    [InlineData("Frost Shield", 4352, 4573)]
    [InlineData("Frost Shield", 5197, 5294)]
    public void X3SpecialChargeMarkersFollowCapturedWeaponHolds(string movie, int start, int last) =>
        CheckHold(new X3BusterChargeControl(), X3, movie, start, last);

    [BizHawkCaptureTheory(X2)]
    [InlineData("Moth Stage (begin with burner)", 329, 341)]
    [InlineData("Moth Stage (begin with burner)", 558, 607)]
    [InlineData("Moth Stage (reaching the capsule)", 60, 267)]
    [InlineData("Moth Stage (capsule)", 988, 1020)]
    [InlineData("Moth Stage (capsule)", 1178, 1256)]
    [InlineData("Moth Stage (slope jumps)", 178, 389)]
    public void X2SpecialChargeMarkersFollowCapturedWeaponHolds(string movie, int start, int last) =>
        CheckHold(new X2BusterChargeControl(), X2, movie, start, last);

    private static void CheckHold(SnesBusterChargeControl control, string variable, string movie, int start, int last)
    {
        string root = Environment.GetEnvironmentVariable(variable)!;
        using var frames = File.OpenRead(Path.Combine(root, movie, "scene-memory.bin"));
        byte[] sample = new byte[8192];
        frames.Position = (long)start * sample.Length;
        frames.ReadExactly(sample);
        SnesBusterChargeControl.State ReadCharge() => new(sample[0xA2F], sample[0xA30],
            sample[0xA33], sample[0xA32], sample[0xA5A], sample[0xA66], sample[0xA67]);
        control.Restore(ReadCharge());
        // After initialization feed only the gameplay clock, selection,
        // control gates and buttons. No charge fields are copied back.
        for (int i = start + 1; i <= last; i++)
        {
            byte clock = sample[0x9CC];
            byte selected = sample[0xA0B];
            bool frozen = sample[0xA46] != 0 || sample[0xA55] != 0;
            frames.ReadExactly(sample);
            Assert.NotEqual(0, sample[0xA0B]);
            if (sample[0x9CC] != clock)
            {
                if (selected != sample[0xA0B])
                    control.Restore(control.TransferHeldSpecial(control.Snapshot));
                bool held = (sample[0xA0F] & 64) != 0;
                var result = control.StepSpecial(held, (sample[0xA13] & 64) != 0,
                    frozen, canFire: true, arms: true, nativeCounter: sample[0x9CC]);
                Assert.Equal(0, result.ArmRequest);
                Assert.False(result.StoredSound);
                Assert.Equal(held ? (PlayerWeaponKind?)null : PlayerWeaponKind.Charged, result.Shot);
            }
            var expected = ReadCharge();
            Assert.True(expected == control.Snapshot, $"{movie} sample {i}: {control.Snapshot} vs {expected}");
        }
    }
}
