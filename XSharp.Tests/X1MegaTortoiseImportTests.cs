using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.MegaTortoise;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareX1MegaTortoiseSheet()
    {
        PrepareFacingSprite<MegaTortoise>("MegaTortoise", "Idle", 12);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        var attack = sheet.AddFrameSquence("Attacking");
        for (int i = 0; i < 137; i++)
            attack.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        Get<Dictionary<string, int>>("precachedPalettesByName")["MegaTortoisePalette"] = 0;
    }

    [Fact]
    public void X1MegaTortoiseLaunchConsumesOneSmallSlotAndKeepsItsOwnCoordinates()
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        byte[] ram = new byte[8192];
        ram[0x1928 + 7] = 64;
        effects.RestoreVacantRecords(ram);
        PrepareX1MegaTortoiseSheet();
        var body = engine.AddMegaTortoise(0x40, (100, 200)).Target;
        var launch = X1MegaTortoiseLaunch.Emit(body, (107, 172), false);
        Assert.NotNull(launch);
        Assert.Equal(0, launch.NativeSlot);
        Assert.Equal(30, effects.FreeCount);
        FinishSpawn(launch);
        Assert.False(launch.Visible);
        Assert.Equal(new Vector(107, 172.25), launch.Origin);
        Assert.Equal(0xE1AA, launch.Cursor);
        Assert.Equal(3, launch.Remaining);
        for (int i = 1; i <= 17; i++)
        {
            launch.PreThink();
            launch.DoFrame();
            launch.PostThink();
            Assert.Equal(i == 17, launch.MarkedToRemove);
            if (i == 3) Assert.Equal(0xE1AD, launch.Cursor);
            if (i == 8) Assert.Equal(0xE1B0, launch.Cursor);
            if (i == 16)
            {
                Assert.Equal(0xE1B3, launch.Cursor);
                Assert.Equal(128, launch.Flags);
                Assert.Equal(4, launch.Remaining);
            }
        }
        Assert.Equal(31, effects.FreeCount);
        Assert.Equal(64, effects.VacantRecord(0)[7]);
    }

    [Fact]
    public void X1MegaTortoiseImportKeepsIndependentBlastOwnersAndTheExactBodySlot()
    {
        PrepareEventSpawning();
        PrepareSkyClawEffects();
        PrepareX1MegaTortoiseSheet();
        Target().Origin = (249, 116);
        engine.UseOriginalObjectSlots = true;
        var body = engine.AddMegaTortoise(0x40, (100, 200)).Target;
        var other = engine.AddMegaTortoise(0, (200, 184)).Target;
        var ram = X1MegaTortoiseTests.Scene(100, 200);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15);
        ram[0xEE8 + 20]++;
        Assert.False(X1MegaTortoiseImport.Restore(engine, slots, ram, SpawnImportedActor));
        Assert.Equal(15, slots.Pool.FreeCount);
        Assert.False(body.Alive || body.Spawning);
        ram[0xEE8 + 20]--;
        ram.AsSpan(0xEE8, 64).CopyTo(ram.AsSpan(0xF68, 64));
        Assert.False(X1MegaTortoiseImport.Restore(engine, slots, ram, SpawnImportedActor));
        Assert.Equal(15, slots.Pool.FreeCount);
        ram.AsSpan(0xF68, 64).Clear();
        ram[0xF28 + 19] = 5;
        Assert.False(SkyClawBlast.TryImport(engine, slots, ram, SpawnImportedActor));
        Assert.Empty(engine.Entities.OfType<SkyClawBlast>());
        Assert.Equal(15, slots.Pool.FreeCount);
        ram[0xF28 + 19] = 4;
        ram[0xF28 + 14] = 0;

        Assert.True(X1MegaTortoiseImport.Restore(engine, slots, ram, SpawnImportedActor));
        Assert.True(SkyClawBlast.TryImport(engine, slots, ram, SpawnImportedActor));
        Assert.Equal(12, slots.Pool.FreeCount);
        Assert.Equal(0xEE8, body.CameraEventSlotAddress);
        Assert.True(body.Alive && !body.Spawning && body.Visible);
        Assert.Equal(new Vector(100, 200.75), body.Origin);
        Assert.Equal(body.Origin, body.LastOrigin);
        Assert.Equal(16, body.Health.Floor());
        Assert.Equal(Direction.RIGHT, body.Direction);
        Assert.Equal(27, body.OriginalControl.Counter);
        Assert.Equal(3, body.OriginalControl.Animation.Remaining);
        Assert.False(other.Alive || other.Spawning);
        var blasts = engine.Entities.OfType<SkyClawBlast>().OrderBy(b => b.CameraEventSlotAddress).ToArray();
        Assert.Equal(2, blasts.Length);
        Assert.Equal(0xEA8, blasts[0].CameraEventSlotAddress);
        Assert.Equal(0xF28, blasts[1].CameraEventSlotAddress);
        Assert.Equal(new Vector(240, 116), blasts[0].Origin);
        Assert.Equal(new Vector(239, 116), blasts[1].Origin);
        Assert.Equal(9, blasts[0].CurrentAnimation.CurrentFrame);
        Assert.Equal(2, blasts[1].CurrentAnimation.CurrentFrame);
        Assert.False(blasts[1].Visible);
        Assert.False(SkyClawBlast.TryImport(engine, slots, ram, SpawnImportedActor));
        for (int i = 1; i <= 3; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            foreach (var actor in new Sprite[] { body, blasts[0], blasts[1] })
            {
                actor.PreThink();
                actor.DoFrame();
                actor.PostThink();
            }
            Assert.Equal(27 - i, body.OriginalControl.Counter);
            Assert.Equal(i == 3, blasts[0].MarkedToRemove);
            Assert.False(blasts[1].MarkedToRemove);
            Assert.True(blasts[1].Visible);
            Assert.Equal(i == 1 ? 0 : 3, blasts[1].ContactDamage.Floor());
        }
        Assert.Equal(13, slots.Pool.FreeCount);
        Assert.Equal(8, body.OriginalControl.Animation.Remaining);
        Assert.Equal(0xE18B, body.OriginalControl.Animation.ScriptAddress);
        Assert.Equal(0xB6BE, blasts[1].OriginalControl.Animation.ScriptAddress);
        Assert.Equal(1, blasts[1].OriginalControl.Animation.Remaining);
    }
}
