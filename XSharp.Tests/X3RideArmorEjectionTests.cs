using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private const BindingFlags EjectionFlags = BindingFlags.Instance | BindingFlags.NonPublic;

    private void PrepareRideArmorEjectionEffects()
    {
        Set("aliveEntities", new EntitySet<Entity>());
        Set("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", EjectionFlags)!.GetValue(engine)!;
        names["Explosion"] = names[nameof(ChimeraRideArmor)];
        var burst = engine.GetSpriteSheetByName("Explosion").AddFrameSquence("Explosion");
        for (int i = 0; i < 22; i++)
            burst.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, i == 0);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", EjectionFlags)!.GetValue(engine)!;
        foreach (var t in new[] { typeof(X3WeaponFragment), typeof(X3SmallExplosionEffect), typeof(ExplosionEffect) })
            actions[t.AssemblyQualifiedName!] = new(t) { Called = true };
    }

    // 0a765fea:tools/parity/test_x3_ejection.py. Supply the last warning
    // countdown and isolate the fixed slot from the subsequent effect pass.
    private (ChimeraRideArmor Armor, ContentObjectSlotPool Pool) EjectRideArmor(
        RideArmorModels model, Direction facing, bool occupied, byte[] memory, bool moving = false,
        Action<ContentObjectSlotPool>? beforeEjection = null)
    {
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        PrepareRideArmorEjectionEffects();
        var sequence = engine.GetSpriteSheetByName(nameof(ChimeraRideArmor)).GetFrameSequence(model.ToString());
        for (int i = 16; i < 54; i++)
            sequence.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
        using var data = GetType().Assembly.GetManifestResourceStream("Objects/X3/RideArmor.bin");
        typeof(BaseEngine).GetProperty("RideArmorScripts", EjectionFlags)!.SetValue(engine, new RideArmorArt(data!).Scripts);
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        pool.ImportInitialState(memory);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = Vector.NULL_VECTOR;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, new RNG(0x1234));
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.Origin = (112 + FixedSingle.FromSubpixels(0xAB), 80 + FixedSingle.FromSubpixels(0xCD));
        armor.Direction = facing;
        var type = typeof(ChimeraRideArmor);
        type.GetProperty(nameof(armor.Model))!.SetValue(armor, model);
        if (occupied)
        {
            Assert.True(pilot.MountVehicle(armor));
            type.GetField("rider", EjectionFlags)!.SetValue(armor, engine.Entities.GetReferenceTo<Player>(pilot));
        }
        type.GetMethod("Enter", EjectionFlags)!.Invoke(armor, [occupied ? ChimeraState.Idle : ChimeraState.Empty]);
        if (moving)
        {
            type.GetField("move", EjectionFlags)!.SetValue(armor, true);
            armor.Velocity = (0, -1);
        }
        type.GetField("warningTicks", EjectionFlags)!.SetValue(armor, 1);
        type.GetField("warningInterval", EjectionFlags)!.SetValue(armor, 1);
        beforeEjection?.Invoke(pool);
        type.GetMethod("UpdateWarning", EjectionFlags)!.Invoke(armor, null);
        Assert.Equal(ChimeraState.Exploding, armor.Phase);
        Assert.Null(armor.Rider);
        if (occupied)
        {
            Assert.Null(pilot.MountedVehicle);
            Assert.Equal(FixedSingle.FromSubpixels(-0x553), pilot.Velocity.Y);
        }
        Assert.Equal(0x1234, engine.RNG.Value);
        return (armor, pool);
    }

    [Theory]
    [InlineData(RideArmorModels.Chimera, Direction.LEFT)]
    [InlineData(RideArmorModels.Chimera, Direction.RIGHT)]
    [InlineData(RideArmorModels.Kangaroo, Direction.LEFT)]
    [InlineData(RideArmorModels.Kangaroo, Direction.RIGHT)]
    [InlineData(RideArmorModels.Hawk, Direction.LEFT)]
    [InlineData(RideArmorModels.Hawk, Direction.RIGHT)]
    [InlineData(RideArmorModels.Frog, Direction.LEFT)]
    [InlineData(RideArmorModels.Frog, Direction.RIGHT)]
    public void RideArmorEjectionFollowsTheSevenNativeTracks(RideArmorModels model, Direction facing)
    {
        var (_, pool) = EjectRideArmor(model, facing, true, new byte[8192]);
        var pieces = engine.Entities.OfType<X3WeaponFragment>().ToArray();
        Assert.Equal(7, pieces.Length);
        Assert.Equal(33, pool.FreeCount);
        int[] vx = [-384, 384, 256, -512, 384, 128, 512];
        int[] vy = [-1280, -1024, -896, -1152, -512, -1152, -1152];
        int[] retire = [82, 74, 70, 78, 60, 78, 78];
        int[] masks = [0, 0x55, 0x2A, 0x55];
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var start = engine.FrameCounter;
        for (int i = 0; i < pieces.Length; i++)
        {
            var p = pieces[i];
            Assert.Equal(0x1818 + i * 32, p.NativeSlot.Address);
            Assert.Equal(0x13 + i, p.Selector);
            Assert.True(p.InitializeInCurrentUpdate && p.UpdateAfterCamera);
        }
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(0x5C9B, engine.RNG.Value);
        for (int age = 0; age <= 82; age++)
        {
            clock.SetValue(engine, start + age);
            int mask = 0;
            for (int i = 0; i < pieces.Length; i++)
            {
                if (age > retire[i]) continue;
                var p = pieces[i];
                if (age > 0)
                {
                    p.PreThink();
                    p.DoFrame();
                    p.PostThink();
                }
                if (age == retire[i])
                {
                    Assert.True(p.MarkedToRemove || !p.Alive);
                    continue;
                }
                Assert.True(p.Alive && !p.MarkedToRemove);
                Assert.Equal(Direction.LEFT, p.Direction);
                Assert.Equal(model.ToString(), p.CurrentAnimationName);
                Assert.Equal(0x2F + i, p.CurrentAnimation.CurrentFrame);
                int x = 112 * 256 + age * vx[i];
                int y = 80 * 256 + age * vy[i] + 24 * age * (age + 1);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y)), p.Origin);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(vx[i]), FixedSingle.FromSubpixels(vy[i] + 48 * age)), p.Velocity);
                bool visible = age != 0 && ((i ^ age) & 1) != 0 &&
                    (x >> 8) is >= -32 and < 288 && (y >> 8) is >= -32 and < 256;
                Assert.Equal(visible, p.Visible);
                if (p.Visible) mask |= 1 << i;
            }
            if (age < masks.Length) Assert.Equal(masks[age], mask);
        }
        Assert.Equal(40, pool.FreeCount);
        Assert.Equal(0x5C9B, engine.RNG.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    public void RideArmorEjectionUsesOnlyFreeSlotsAndThePostMotionOrigin(int free)
    {
        var memory = new byte[8192];
        var holes = Enumerable.Range(0, free).Select(i => (17 * i + 39) % 40).Order().ToArray();
        for (int i = 0; i < 40; i++)
        {
            int a = 0x1818 + 32 * i;
            if (!holes.Contains(i)) memory[a + 1] = 0xA5;
            memory[a + 4] = 0x9A;
            memory[a + 7] = 0x65;
        }
        var (_, pool) = EjectRideArmor(RideArmorModels.Frog, Direction.RIGHT, false, memory, moving: true);
        var pieces = engine.Entities.OfType<X3WeaponFragment>().ToArray();
        Assert.Equal(System.Math.Min(7, free), pieces.Length);
        Assert.Equal(free - pieces.Length, pool.FreeCount);
        engine.AdvanceAfterCameraControllers(false);
        var control = new RNG(0x1234);
        for (int i = 0; i < pieces.Length; i++)
        {
            var p = pieces[i];
            Assert.Equal(0x1818 + holes[i] * 32, p.NativeSlot.Address);
            Assert.Equal(0x13 + i, p.Selector);
            Assert.Equal(new Vector(112 + FixedSingle.FromSubpixels(0x9A), 79 + FixedSingle.FromSubpixels(0x65)), p.Origin);
            control.NextValue();
            control.NextValue();
        }
        Assert.Equal(control.Value, engine.RNG.Value);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        engine.AdvanceAfterCameraControllers(false);
        for (int i = 0; i < pieces.Length; i++) Assert.Equal((holes[i] & 1) == 0, pieces[i].Visible);
    }

    [Fact]
    public void RideArmorEjectionAssignsDrawPairsInSlotOrderAcrossAnOlderPendingChild()
    {
        // 0a765fea:test_x3_ejection.py. Slot 1 is already waiting when
        // slots 0 and 2 are requested. Its velocities use draws 3 and 4.
        var memory = new byte[8192];
        for (int i = 3; i < 40; i++) memory[0x1819 + i * 32] = 1;
        EjectRideArmor(RideArmorModels.Chimera, Direction.RIGHT, false, memory, beforeEjection: slots =>
        {
            var prior = engine.Entities.Create<X3RideArmorFragment>().Target;
            Assert.True(slots.TryAllocateAt(prior.Index, 1, out var slot));
            prior.NativeSlot = slot;
            prior.Selector = 0x19;
            prior.InitialDirection = Direction.LEFT;
            prior.SetAnimationNames("Chimera");
            prior.Spawn();
        });
        var pieces = engine.Entities.OfType<X3RideArmorFragment>().OrderBy(p => p.NativeSlot.Address).ToArray();
        Assert.Equal(new byte[] { 0x13, 0x19, 0x14 }, pieces.Select(p => p.Selector));
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        engine.AdvanceAfterCameraControllers(true);
        Assert.All(pieces, p => Assert.True(p.Spawning));
        Assert.Equal(0x1234, engine.RNG.Value);
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(new Vector(112, 80), pieces[0].Origin);
        Assert.Equal(Vector.NULL_VECTOR, pieces[1].Origin);
        Assert.Equal(new Vector(112, 80), pieces[2].Origin);
        Assert.Equal(new Vector(-1.5, -5), pieces[0].Velocity);
        Assert.Equal(new Vector(1.5, -4), pieces[1].Velocity);
        Assert.Equal(new Vector(1, -3.5), pieces[2].Velocity);
    }

    [Fact]
    public void RideArmorEjectionConsumesTheRetainedUnsignedHeightBeforeIntegration()
    {
        var memory = new byte[8192];
        memory[0x1818 + 4] = 0x9A;
        memory[0x1818 + 7] = 0x65;
        memory[0x1818 + 12] = 72;
        var (_, pool) = EjectRideArmor(RideArmorModels.Chimera, Direction.LEFT, false, memory);
        var first = engine.Entities.OfType<X3WeaponFragment>().First();
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(72, pool.ReadRetainedWord(first.Index, 12));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(0, pool.ReadRetainedWord(first.Index, 12));
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(0x709A - 384), FixedSingle.FromSubpixels(0x4865 - (0x7D80 - 48))), first.Origin);
    }
}
