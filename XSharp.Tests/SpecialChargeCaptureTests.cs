using XSharp.Engine.Content;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class SpecialChargeCaptureTests
{
    private sealed class CaptureTheoryAttribute : TheoryAttribute
    {
        public CaptureTheoryAttribute(string variable)
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(variable)))
                Skip = $"Set {variable} to the local BizHawk capture root.";
        }
    }

    private const string X2 = "XSHARP_TEST_X2_CAPTURES";
    private const string X3 = "XSHARP_TEST_X3_CAPTURES";

    [CaptureTheory(X3)]
    [InlineData("Frost Shield", 821, 996)]
    [InlineData("Frost Shield", 2611, 2760)]
    [InlineData("Frost Shield", 3416, 3508)]
    [InlineData("Frost Shield", 3784, 3819)]
    [InlineData("Frost Shield", 4352, 4573)]
    [InlineData("Frost Shield", 5197, 5294)]
    public void X3SpecialChargeMarkersFollowCapturedWeaponHolds(string movie, int start, int last) =>
        CheckHold(new X3BusterChargeControl(), X3, movie, start, last);

    [CaptureTheory(X2)]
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
