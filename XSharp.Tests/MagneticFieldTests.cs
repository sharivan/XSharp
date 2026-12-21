using System.IO.Compression;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class MagneticFieldTests
{
    private static readonly Box Field = new(928, 792, 800, 168);

    [Fact]
    public void BurnerOpeningRejectsFourColumnsAndRetainsTheNextEmissionDelay()
    {
        var field = new MagneticFieldControl();
        field.Reset(false, 10);
        Assert.False(field.Step(false, 300, 600, 300, 600));
        Assert.True(field.Step(false, 300, 600, 300, 600));
        var rng = new RNG(0x6515);
        Assert.Equal(MagneticDebris.Small, field.Choose(rng.NextValue));
        Assert.Equal(5, field.EmissionDelay);
        Assert.Equal(995, MagneticFieldControl.ChooseX(Field, 781, rng.NextValue));
        var piece = new MagneticDebrisMotion();
        piece.Initialize(MagneticDebris.Small, true, rng.NextValue());
        Assert.Equal(0xE2CD, rng.Value);
        Assert.Equal(269, piece.Target);
        for (int i = 1; i <= 5; i++)
        {
            Assert.Equal(i == 5, field.Step(false, 300, 600, 300, 600));
            Assert.Equal(-8 * i, piece.Step(field.Polarity));
        }
        Assert.Equal(269, piece.Target);
        Assert.Equal(-48, piece.Step(MagneticPolarity.Off));
    }

    [Fact]
    public void LifecycleMarginAndGravityUseSeparateHalfOpenGates()
    {
        var field = new MagneticFieldControl();
        field.Reset(false, 10);
        field.Step(false, 300, 600, 300, 600);
        field.Step(false, 300, 600, 300, 600);
        Assert.False(MagneticFieldControl.InRange(Field, 735, 792));
        Assert.True(MagneticFieldControl.InRange(Field, 736, 792));
        Assert.True(MagneticFieldControl.InRange(Field, 1919, 959));
        Assert.False(MagneticFieldControl.InRange(Field, 1920, 792));
        Assert.False(MagneticFieldControl.InRange(Field, 820, 791));
        Assert.False(MagneticFieldControl.InRange(Field, 820, 960));
        Assert.Equal(64, field.Gravity(Field, 927));
        Assert.Equal(32, field.Gravity(Field, 928));
        Assert.Equal(32, field.Gravity(Field, 1727));
        Assert.Equal(64, field.Gravity(Field, 1728));
        Assert.Null(MagneticFieldControl.ChooseX(Field, 781, () => 0));
    }

    [Fact]
    public void AlternationReservesTheTransitionUpdateAndFreezesEmissionInTheGap()
    {
        var field = new MagneticFieldControl();
        field.Reset(false, 10);
        bool Tick() => field.Step(true, 300, 600, 300, 600);
        for (int i = 0; i < 10; i++) Assert.False(Tick());
        Assert.True(Tick());
        Assert.Equal(MagneticPolarity.Up, field.Polarity);
        for (int i = 0; i < 298; i++) Tick();
        Assert.Equal(1, field.Remaining);
        Assert.False(Tick());
        int timer = field.EmissionDelay;
        Assert.Equal(600, field.Remaining);
        for (int i = 0; i < 600; i++) Assert.False(Tick());
        Assert.Equal(MagneticPolarity.Off, field.Polarity);
        Assert.Equal(timer, field.EmissionDelay);
        Tick();
        Assert.Equal(128, field.Gravity(Field, 960));
        Assert.Equal(MagneticPolarity.Down, field.Polarity);
    }

    [Fact]
    public void HeavyProjectileOscillatesAtItsTargetAndReversesWhileMoving()
    {
        var piece = new MagneticDebrisMotion();
        // Moth (reaching the capsule), $1358 allocated at 190.
        // Its first projectile pass at 191 sets the target without moving.
        // One earlier draw on this update separates the captured seeds.
        var rng = new RNG(0x85A0);
        Assert.Equal(0x9030, rng.NextValue());
        piece.Initialize(MagneticDebris.Heavy, true, rng.NextValue());
        Assert.Equal(0xB0E0, rng.Value);
        Assert.Equal(416, piece.Target);
        Assert.Equal(0, piece.Speed);
        Assert.Equal(-8, piece.Step(MagneticPolarity.Up));
        for (int i = 1; i < 52; i++) piece.Step(MagneticPolarity.Up);
        Assert.Equal(416, piece.Speed);
        Assert.Equal(-408, piece.Step(MagneticPolarity.Up));
        Assert.Equal(-416, piece.Step(MagneticPolarity.Up));
        Assert.Equal(-408, piece.Step(MagneticPolarity.Down));
        Assert.Equal(-416, piece.Target);
        Assert.True(piece.Outside(Field, 791));
        piece.Initialize(MagneticDebris.Large, false, 1);
        Assert.Equal(1026, -piece.Speed);
        Assert.False(piece.Outside(Field, 960));
        Assert.True(piece.Outside(Field, 961));
    }

    [Fact]
    public void MothPackageContainsAllEntrancesAndPreparedColorSequences()
    {
        using var zip = ZipFile.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel"));
        using var json = JsonDocument.Parse(zip.GetEntry("entities/entities.json")!.Open());
        var fields = json.RootElement.EnumerateArray()
            .Where(e => e.GetProperty("ClassName").GetString() == "env_magnetic_field")
            .Select(e => e.GetProperty("Properties")).ToArray();
        Assert.Equal(8, fields.Length);
        Assert.Equal(5, fields.Count(e => e.GetProperty("Alternating").GetBoolean()));
        Assert.All(fields, e =>
        {
            Assert.True(e.GetProperty("SpawnOnCameraColumn").GetBoolean());
            Assert.True(e.GetProperty("Respawnable").GetBoolean());
            Assert.False(e.TryGetProperty("subid", out _));
            foreach (string key in new[] { "UpwardPalette", "DownwardPalette" })
            {
                using var source = zip.GetEntry(e.GetProperty(key).GetString()!)!.Open();
                var data = JsonSerializer.Deserialize<PaletteAnimationData>(source)!;
                data.Validate();
                Assert.Equal(93, data.FirstColor);
                Assert.Equal(new ushort[] { 3203, 3203, 3203 }, data.Frames[0].Colors);
                Assert.Equal(new[] { 9, 9, 9, 13 }, data.Frames.Select(f => f.Duration));
            }
        });
    }
}
