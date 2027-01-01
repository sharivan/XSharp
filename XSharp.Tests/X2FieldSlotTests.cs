using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (MagneticField Field, SnesObjectPoolController Slots) PlaceX2Field(bool earlierHole)
    {
        PrepareX2PaletteStage(true);
        foreach (var type in new[] { typeof(MagneticField), typeof(PaletteAnimation) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        Target().Origin = (128, 112);
        engine.ForegroundPalette = engine.BackgroundPalette = new AnimationPalette();
        const string program = "animations/palette-1C.json";
        engine.LevelPalettePrograms = new Dictionary<string, PaletteAnimationData>
        {
            [program] = new()
            {
                FirstColor = 120,
                Frames = [new PaletteAnimationFrame { Duration = 9, Colors = [1, 2, 3] }]
            }
        };
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        var ram = new byte[8192];
        ram[0x1818 + 4] = 0x20;
        ram[0x1818 + 7] = 0xD0;
        ram[0x1838 + 7] = 0x40;
        slots.Pool.RestoreVacantRecords(ram);
        if (earlierHole) Assert.True(slots.Pool.TryAllocate(1000, out _));
        var field = engine.Entities.Create<MagneticField>(new
        {
            Origin = new Vector(128, 112), FieldBounds = new Box(0, 0, 256, 224),
            UpwardPalette = program, SpawnOnNear = true
        }).Target;
        field.Place();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.Equal(earlierHole ? 0x1838 : 0x1818, field.CameraEventSlotAddress);
        engine.CompleteGameplaySpawns();
        if (earlierHole) slots.Pool.Release(1000, default);
        return (field, slots);
    }

    [Theory]
    [InlineData(false, 0, 0x20, 0xD0)]
    [InlineData(true, 1, 0, 0x40)]
    public void X2FieldSlotKeepsItsFractionsThroughPlacementAndReuse(bool earlierHole, int index, byte x, byte y)
    {
        var (field, slots) = PlaceX2Field(earlierHole);
        Assert.Equal((128 << 16) | (x << 8), field.Origin.X.RawValue);
        Assert.Equal((112 << 16) | (y << 8), field.Origin.Y.RawValue);
        field.Kill();
        Assert.True(slots.Pool.IsVacant(index));
        Assert.Equal(x, slots.Pool.VacantRecord(index)[4]);
        Assert.Equal(y, slots.Pool.VacantRecord(index)[7]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2FieldSlotInitializesOnlyALaterPaletteInTheCurrentPass(bool earlierHole)
    {
        var (field, _) = PlaceX2Field(earlierHole);
        for (int i = 0; i < 2; i++)
        {
            field.PreThink();
            engine.AdvanceAfterCameraControllers(false);
            field.PostThink();
        }
        var palette = Assert.Single(engine.Entities.OfType<PaletteAnimation>());
        Assert.Equal(earlierHole ? 0x1818 : 0x1838, palette.CameraEventSlotAddress);
        Assert.Equal(!earlierHole, palette.Alive);
        Assert.Equal(earlierHole, palette.Spawning);
    }
}
