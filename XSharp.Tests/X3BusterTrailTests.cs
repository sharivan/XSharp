using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X3BusterTrailTests
{
    [Fact]
    public void BothEmittersDeclareTheParticlePrecacheDependency()
    {
        Assert.Contains(typeof(X3BusterTrailEffect), EntityAssetDependencies.For(typeof(NativeX3Buster)));
        Assert.Contains(typeof(X3BusterTrailEffect), EntityAssetDependencies.For(typeof(X3CrossShotWeapon)));
    }
    [Fact]
    public void ChargedAndCombinedTrailMotionLifetimeAndEveryAnimationByteMatchTheOriginal()
    {
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor");
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "x3-buster-trail-capture.json")));
        foreach (var file in receipt.RootElement.GetProperty("files").EnumerateObject())
            Assert.Equal(file.Value.GetString(), Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(root, file.Name)))));
        var parents = File.ReadLines(Path.Combine(root, "x3-buster-trail-parents.csv")).Skip(1).Select(line => line.Split(','))
            .ToLookup(row => (row[0], int.Parse(row[2])));
        int N(string[] row, int index) => int.Parse(row[index], CultureInfo.InvariantCulture);
        Vector V(int x, int y) => new(FixedSingle.FromSubpixels((x << 8) >> 8), FixedSingle.FromSubpixels((y << 8) >> 8));
        int compared = 0;
        foreach (var group in File.ReadLines(Path.Combine(root, "x3-buster-trails.csv")).Skip(1).Select(line => line.Split(','))
            .GroupBy(row => (row[0], row[3], row[5], row[6])))
        {
            var first = group.First();
            var bytes = Convert.FromHexString(first[15]);
            var path = parents[(first[0], (N(first, 6) - 0x10D8) / 64)].ToArray();
            var parent = path.Last(row => N(row, 1) <= N(first, 1));
            short velocity = (short) (bytes[26] | bytes[27] << 8);
            var slot = V((N(parent, 4) & ~255) | ((N(first, 12) - velocity) & 255),
                (N(parent, 5) & ~255) | (N(first, 13) & 255));
            var control = new X3BusterTrailControl();
            control.Initialize((byte) N(first, 5), bytes[16] == 2, (bytes[17] & 64) != 0, slot);
            Assert.True(X3BusterTrailControl.ShouldEmit((byte) N(first, 14)));
            foreach (var row in group)
            {
                parent = path.Last(p => N(p, 1) <= N(row, 1));
                control.Step(N(parent, 4) >> 8);
                bytes = Convert.FromHexString(row[15]);
                Assert.True(control.Alive, $"{row[0]}/{row[1]}/slot{row[3]}/ordinal{row[5]}");
                Assert.Equal(V(N(row, 12), N(row, 13)), control.Origin);
                Assert.Equal(V((short) (bytes[26] | bytes[27] << 8), 0), control.Velocity);
                Assert.Equal((byte) (N(row, 9) & 127), control.Image);
                Assert.Equal(bytes[19], control.Remaining);
                Assert.Equal(bytes[15], control.Flags);
                Assert.Equal((ushort) (bytes[20] | bytes[21] << 8), control.Script);
                compared++;
            }
        }
        Assert.Equal(590, compared);
    }

    [Fact]
    public void ParticleSaveResumeAndLeftRightDecelerationRemainDeviceIndependent()
    {
        foreach (bool right in new[] { false, true })
        {
            var control = new X3BusterTrailControl();
            control.Initialize(3, false, right, (128.5, 100.25));
            control.Step(right ? 200 : 50);
            Assert.Equal(FixedSingle.FromSubpixels(right ? 1496 : -1496), control.Velocity.X);
            using var bytes = new MemoryStream();
            using var serializer = new BinarySerializer(bytes);
            serializer.WriteObject(control);
            bytes.Position = 0;
            var restored = (X3BusterTrailControl) serializer.ReadObject();
            for (int i = 0; i < 40; i++)
            {
                control.Step(right ? 300 : 0);
                restored.Step(right ? 300 : 0);
                Assert.Equal(control.Alive, restored.Alive);
                Assert.Equal(control.Origin, restored.Origin);
                Assert.Equal(control.Image, restored.Image);
                Assert.Equal(control.Remaining, restored.Remaining);
            }
            Assert.False(control.Alive);
        }
    }
}

public partial class CommonEnemyIntegrationTests
{
    private RNG PrepareX3BusterTrail()
    {
        PrepareBusterSheet();
        var sheet = new MemorySheet();
        var sequence = sheet.AddFrameSquence("Trail");
        for (int image = 0; image < 4; image++)
            sequence.AddFrame(new Box(0, 0, 64, 64), Box.EMPTY_BOX);
        var sheets = Get<List<XSharp.Engine.Graphics.SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["X3 Native Buster Trail"] = sheets.Count;
        sheets.Add(sheet);
        var rng = new RNG();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.RNG))!.SetValue(engine, rng);
        return rng;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X3BusterTrailKeepsEmissionStateWhenTheProjectileIsRemovedBeforeSpawn(bool compound, bool right)
    {
        PrepareEventSpawning();
        var rng = PrepareX3BusterTrail();
        var owner = Target();
        BusterWeapon shot = compound
            ? engine.Entities.Create<X3CrossShotWeapon>(new { PlayerOwner = owner }).Target
            : engine.Entities.Create<NativeX3Buster>(new { PlayerOwner = owner, WeaponId = (byte)3 }).Target;
        shot.Direction = right ? Direction.RIGHT : Direction.LEFT;
        shot.Layer = 1;
        int slot = shot.Index;
        int advances = 0;
        rng.Advanced += (_, _) => advances++;
        var origin = new Vector(128.75, 100.5);
        var trail = engine.EmitX3BusterTrail(shot, 3, compound, origin).Target;
        Assert.True(trail.Spawning);
        Assert.Same(shot, trail.Emitter);
        engine.Entities.Remove(shot);
        var replacement = engine.Entities.Create<NativeX3Buster>(new { PlayerOwner = owner, WeaponId = (byte)3 }).Target;
        Assert.Equal(slot, replacement.Index);
        replacement.Direction = right ? Direction.LEFT : Direction.RIGHT;
        replacement.Origin = (right ? 20 : 240, 100);
        Assert.Null(trail.Emitter);

        engine.CompleteGameplaySpawns();
        var expected = new X3BusterTrailControl();
        expected.Initialize(3, compound, right, origin.RoundToFloor());
        expected.Step(128);
        Assert.Null(trail.Emitter);
        Assert.Equal(right ? Direction.RIGHT : Direction.LEFT, trail.Direction);
        Assert.Equal(1, trail.Layer);
        Assert.Contains(trail, Get<List<Sprite>[]>("sprites")[1]);
        for (int tick = 1; expected.Alive && tick <= 40; tick++)
        {
            Assert.True(trail.Alive && !trail.MarkedToRemove);
            Assert.Equal(expected.Origin, trail.Origin);
            Assert.Equal(expected.Velocity, trail.Velocity);
            Assert.Equal(expected.Image - 12, trail.CurrentAnimation.CurrentFrame);
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long)tick);
            trail.PreThink();
            trail.DoFrame();
            expected.Step(128);
        }
        Assert.False(expected.Alive);
        Assert.True(trail.MarkedToRemove);
        Assert.Equal(1, advances);
        Assert.Same(replacement, engine.Entities[slot]);
    }

    [Fact]
    public void AParentThatPassesTheParticleBeforeLateInitializationCannotLeaveAGhostAndStillAdvancesRngOnce()
    {
        var rng = PrepareX3BusterTrail();
        var owner = Target();
        int advances = 0;
        rng.Advanced += (_, _) => advances++;
        NativeX3Buster parent = engine.Entities.Create<NativeX3Buster>(new
        {
            PlayerOwner = owner,
            WeaponId = (byte) 3,
            Origin = new Vector(128, 100)
        });
        parent.Direction = Direction.RIGHT;
        var reference = engine.EmitX3BusterTrail(parent, 0, false, parent.Origin);
        X3BusterTrailEffect effect = reference;
        parent.Origin = (64, 100);
        effect.CreateResources();
        effect.NotifySpawn();
        effect.PostSpawn();
        Assert.True(effect.MarkedToRemove);
        Assert.Equal(1, advances);
    }
    [Theory]
    [InlineData(568, 0xE5, 0xA0, 3)]
    [InlineData(17, 0xFD, 0x03, 3)]
    [InlineData(2, 0xFC, 0xF9, 4)]
    public void X3BusterTrailUsesTheImportedTaskPhaseAfterTheReservation(
        int hostFrame, byte task, byte logic, int firstEmission)
    {
        // Catfish heart 265..280. The first slot is reserved at $09CB=E5.
        // Emission follows $09CB at E8, EC, F0 and F4, independently of
        // both $09CC and the host's frame number. Cover wrap and an aligned
        // reservation too, since the reserving visit must never emit.
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        var owner = Target();
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        owner.Origin = (128, 128);
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, owner.Origin);
        var counter = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        counter.SetValue(engine, (long)hostFrame);
        owner.AlignX3TaskClock(task);
        owner.AlignX3LogicClock(logic);
        var shot = (NativeX3Buster)engine.ShootCharged(owner, owner.Origin).Target;
        StartArmWeapon(shot);
        for (int tick = 0; tick <= 15; tick++)
        {
            counter.SetValue(engine, (long)hostFrame + tick);
            shot.PreThink();
            shot.DoFrame();
            int expected = tick < firstEmission ? 0 : 1 + (tick - firstEmission) / 4;
            Assert.Equal(expected, shot.TrailSequence);
            Assert.Equal(Enumerable.Range(0, expected).Select(i => (byte)i),
                engine.Entities.OfType<X3BusterTrailEffect>().Select(effect => effect.Ordinal));
        }
    }

    [Fact]
    public void ActualChargedTrailEmissionKeepsItsOrdinalInAnOptionalSaveExtension()
    {
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        var owner = Target();
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        owner.Origin = (128, 128);
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, owner.Origin);
        var shot = (NativeX3Buster) engine.ShootCharged(owner, owner.Origin).Target;
        StartArmWeapon(shot);
        for (int i = 0; i <= 12; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long) i);
            shot.PreThink();
            shot.DoFrame();
        }
        Assert.Equal(new byte[] { 0, 1, 2 }, engine.Entities.OfType<X3BusterTrailEffect>().Select(effect => effect.Ordinal));
        Assert.Equal((byte) 3, shot.TrailSequence);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CaptureNativeBusterTrails", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestoreNativeBusterTrails", flags)!;
        string json = (string) capture.Invoke(engine, null)!;
        shot.TrailSequence = 10;
        restore.Invoke(engine, [json]);
        Assert.Equal((byte) 3, shot.TrailSequence);
        Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, ["{\"99999\":7}"]));
        Assert.Equal((byte) 3, shot.TrailSequence);
        restore.Invoke(engine, [null]);
        Assert.Equal((byte) 0, shot.TrailSequence);
    }
}
