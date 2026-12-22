using System;
using System.IO;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class X3MovieProjectileTests
{
    [Theory]
    [InlineData(PlayerState.WALK, 0, 26, -6)]
    [InlineData(PlayerState.WALK, 1, 26, -7)]
    [InlineData(PlayerState.WALK, 3, 26, -5)]
    [InlineData(PlayerState.WALK, 16, 26, -4)]
    [InlineData(PlayerState.WALK, 25, 26, -6)]
    [InlineData(PlayerState.JUMP, 0, 29, -7)]
    [InlineData(PlayerState.JUMP, 3, 23, -9)]
    [InlineData(PlayerState.GOING_UP, 0, 22, -9)]
    [InlineData(PlayerState.FALL, 0, 23, -8)]
    [InlineData(PlayerState.FALL, 4, 23, -7)]
    [InlineData(PlayerState.LAND, 0, 25, -6)]
    [InlineData(PlayerState.LAND, 2, 24, -5)]
    [InlineData(PlayerState.PRE_DASH, 0, 30, -4)]
    [InlineData(PlayerState.DASH, 0, 33, 1)]
    public void FrostShieldTracksSharedAnimationFrame(PlayerState state, int frame, int dx, int dy)
    {
        byte pose = X3WeaponAnimation.GunPose(state, frame);
        foreach (bool right in new[] { false, true })
        {
            Assert.True(X3BusterControl.TryGunOrigin((100.75, 100.5), pose, right, out var gun));
            Assert.Equal(new Vector(100 + (right ? dx : -dx), 100 + dy), gun);
        }
    }

    [Theory]
    [InlineData(2760, 3275)]
    [InlineData(3508, 3643)]
    [InlineData(3819, 4192)]
    [InlineData(4573, 5056)]
    [InlineData(5294, 5462)]
    public void ChargedShieldMatchesFormationExpiryAndSlotRelease(int start, int end)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "charged-shield.csv");
        var rows = File.ReadLines(path).Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .Where(row => row[0] == start).ToArray();
        Assert.Equal(end - start + 1, rows.Length);
        var shield = new X3ChargedFrostShieldControl();
        shield.Begin((100, 100), rows[0][4] != 0);
        int shards = 0;
        foreach (var row in rows)
        {
            var input = new X3ChargedFrostShieldControl.Input((row[12], row[13]), (byte)row[3], row[4] != 0,
                row[1], row[12] - 128, row[13] - 112, HoldRemoval: shards > 0);
            if (row[2] != 0)
            {
                shield.Step(input, (p, _) => new(p, 0));
                if (row[5] == 6) shield.Contact();
            }
            Assert.Equal((row[1], row[5], row[6], row[7], row[8], row[9] != 0, row[11]),
                (row[1], (int)shield.Routine, (int)shield.Phase, (int)shield.Image,
                    (int)shield.Remaining, shield.Visible, shield.Timer));
            Assert.Equal(new Vector(row[14], row[15]), shield.Origin.RoundToFloor());
            Assert.True(shield.Alive);
            shards = row[10];
        }
        shield.Step(new((100, 100), 0, true, end + 1, 0, 0), (p, _) => new(p, 0));
        Assert.False(shield.Alive);
    }

    private sealed class CatfishCaptureTheoryAttribute : TheoryAttribute
    {
        public CatfishCaptureTheoryAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")))
                Skip = "Set XSHARP_TEST_X3_CAPTURES to the Catfish scene captures.";
        }
    }

    [CatfishCaptureTheory]
    [InlineData("neons to heart tank", 348)]
    [InlineData("neons to heart tank", 406)]
    [InlineData("neons to heart tank", 504)]
    [InlineData("neons to heart tank", 562)]
    [InlineData("climbing to body armor", 802)]
    [InlineData("climbing to body armor", 860)]
    public void X3ShieldDashCatfishEntryConfirmsWhenTheGunSocketIsLost(string section, int start)
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!;
        using var file = File.OpenRead(Path.Combine(root, $"Catfish Stage ({section})", "scene-memory.bin"));
        Span<byte> frame = stackalloc byte[8192];
        file.Position = start * frame.Length;
        for (int tick = 0; tick < 3; tick++)
        {
            file.ReadExactly(frame);
            Assert.Equal(0x68, frame[0x9DA]);
            Assert.Equal(tick < 2 ? 2 - tick : 3, frame[0x9EB]);
            byte image = (byte)(frame[0x9EF] & 0x7F);
            Assert.Equal(tick < 2 ? 22 : 23, image);
            Assert.Equal(tick < 2, X3BusterControl.TryGunOrigin(Vector.NULL_VECTOR, image, true, out _));
        }
    }

    [Theory]
    [InlineData(1202)]
    [InlineData(1884)]
    public void X3DrillLifetimeCapturedRemovalKeepsTheSlotForOneUpdate(int stop)
    {
        string? root = Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES");
        if (string.IsNullOrWhiteSpace(root)) return;
        using var file = File.OpenRead(Path.Combine(root, "Tornado Fang", "scene-memory.bin"));
        Span<byte> frame = stackalloc byte[8192];
        file.Position = (stop - 1) * frame.Length;
        byte[] previous = [];
        for (int i = -1; i <= 1; i++)
        {
            file.ReadExactly(frame);
            var slot = frame.Slice(0x10D8, 64);
            Assert.Equal(i == 1 ? 0 : 1, slot[0]);
            Assert.Equal(i switch { -1 => 2, 0 => 10, _ => 0 }, slot[1]);
            Assert.Equal(i == -1 ? 0x81 : i == 0 ? 1 : 0, slot[0x0E]);
            Assert.Equal(i == 1 ? 0 : 1, frame[0xA55]);
            if (i == -1) previous = slot[4..10].ToArray();
            else Assert.True(slot[4..10].SequenceEqual(previous));
        }
    }

    [Theory]
    [InlineData(784, 1202, 6144)]
    [InlineData(1820, 1884, 512)]
    public void HeldDrillMatchesDeploymentThroughRemoval(int first, int last, int energy)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "charged-drill.csv");
        var rows = File.ReadLines(path).Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .Where(row => row[0] == first).ToArray();
        Assert.Equal(last - first + 1, rows.Length);
        var debris = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/X3/drill-debris.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .Where(r => r[2] == 0 && r[5] == 1).ToDictionary(r => r[0]);
        var drill = new X3ChargedTornadoFangControl();
        foreach (var row in rows)
        {
            bool right = row[4] != 0;
            Assert.True(X3ChargedTornadoFangControl.TryAttachment((row[11], row[12]), (byte)row[3], right, out var gun, out byte pose));
            // The held drill retained +04/+07 across both recorded sequences.
            var fraction = new Vector(FixedSingle.FromSubpixels(first == 784 ? 168 : 88), 0);
            gun += fraction;
            if (row[1] == first) drill.Begin(gun, right, pose);
            drill.Step(gun, right, pose, row[2] != 0 && energy > 0, row[3] == 41);
            energy = System.Math.Max(0, energy - drill.EnergyDebit);
            var state = drill.Snapshot;
            Assert.Equal(row[5] == 2, state.Attached);
            Assert.Equal(row[5] == 2, state.Alive);
            Assert.Equal(row[6], state.Image);
            Assert.Equal(row[7], state.Age);
            Assert.Equal(row[8], state.GraphicsClock);
            Assert.Equal(row[9], state.ContactClock);
            Assert.Equal(debris.ContainsKey(row[1]), drill.DebrisRequested);
            if (drill.DebrisRequested)
            {
                var burst = debris[row[1]];
                Assert.Equal(new Vector(burst[3], burst[4]), drill.Origin.RoundToFloor() + (right ? -4 : 4, -4));
            }
            Assert.Equal(row[10], energy);
            Assert.Equal(0xBAEE + 4 * (row[6] - 12), drill.HitboxAddress);
            Assert.Equal(row[8], drill.GraphicsClock);
            Assert.Equal(new Vector(row[13], row[14]) + fraction, drill.Origin);
        }
    }

    [Fact]
    public void DetachedFrostShieldCarriesTrailOverTheCatfishFloor()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "frost-trail.csv");
        var rows = File.ReadLines(path).Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray()).ToArray();
        Assert.Equal(56, rows.Length);
        var child = new X3ChargedFrostShieldControl();
        child.Begin(new(FixedSingle.FromSubpixels(rows[0][3]), FixedSingle.FromSubpixels(rows[0][4])), true, true); // slot $1118 at frame 4976
        var effect = new X3FrostTrailControl();
        var slot = new XSharp.Engine.Parity.SnesObjectSlot(0x18D8, 64, 0);
        foreach (var row in rows.Skip(1))
        {
            int frame = row[0];
            var input = new X3ChargedFrostShieldControl.Input(default, 0, true, row[1], 1800, 1050);
            // Supply the recorded ceiling/floor contacts. The resolver only
            // replaces the integer Y word, including on a ceiling graze.
            child.Step(input, (p, _) => row[2] switch
            {
                8 => new(p + (0, 1143 - p.Y.Floor()), 8),
                4 => new(p + (0, 1176 - p.Y.Floor()), 4),
                _ => new(p, 0)
            });
            if (child.TrailRequested) effect.Begin(slot, child.Origin);
            else if (effect.Alive) effect.Step(child.Origin);
            Assert.Equal(frame == 5024, child.TrailRequested);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[3]), FixedSingle.FromSubpixels(row[4])), child.Origin);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[5]), FixedSingle.FromSubpixels(-row[6])), child.Velocity);
            Assert.Equal(row[7] != 0, effect.Alive);
            Assert.Equal(row[8] != 0, effect.Visible);
            if (frame < 5024) continue;
            Assert.Equal(row[9], effect.Image);
            Assert.Equal(row[10], effect.Remaining);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[11]), FixedSingle.FromSubpixels(row[12])), effect.Origin);
        }
    }

    [Theory]
    [InlineData(291)]
    [InlineData(3166)]
    public void FrostShatterUsesRecordedSpeedPairsAndAlternatingSlots(int start)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "frost-fragments.csv");
        var shards = File.ReadLines(path).Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .Where(row => row[0] == start).GroupBy(row => row[1]).ToArray();
        Assert.Equal(4, shards.Length);
        // $06:DAE6 and $06:DAF6. Recover the masked draws, not the global RNG state.
        int[] horizontal = [-512, -256, 128, 384, -640, -384, 256, 512];
        int[] vertical = [768, 1024, 1408, 640, 896, 1152, 1280, 512];
        foreach (var shard in shards)
        {
            var first = shard.First();
            var control = new XSharp.Gameplay.X2.X2CrystalHunterFragmentControl();
            control.Begin(new(FixedSingle.FromSubpixels(first[6]), FixedSingle.FromSubpixels(first[7])), false,
                (uint)(Array.IndexOf(horizontal, first[8]) * 2), (uint)(Array.IndexOf(vertical, first[9]) * 2));
            int age = 0;
            var checkpoints = shard.Where(r => r[2] is 0 or 1 or 2 or 21 or 40 or 41).ToArray();
            Assert.Equal(6, checkpoints.Length);
            foreach (var row in checkpoints)
            {
                while (age < row[2])
                {
                    control.Step((first[6] >> 8) - 128, (first[7] >> 8) - 112, (shard.Key & 1) != 0);
                    age++;
                }
                Assert.True(control.Alive);
                Assert.Equal(row[4], X3FrostShieldData.Get((byte)row[3]).Entries[0].Frame);
                Assert.Equal(row[5] != 0, control.Visible);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[6]), FixedSingle.FromSubpixels(row[7])), control.Origin);
                Assert.Equal(new Vector(FixedSingle.FromSubpixels(row[8]), FixedSingle.FromSubpixels(-row[9])), control.Velocity);
            }
        }
    }

    [Theory]
    [InlineData(168, 0, 341)]
    [InlineData(573, 0, 719)]
    [InlineData(583, 1, 785)]
    [InlineData(276, 0, 396)]
    [InlineData(467, 1, 589)]
    [InlineData(467, 2, 589)]
    [InlineData(643, 0, 740)]
    [InlineData(1343, 0, 1517)]
    [InlineData(1420, 1, 1601)]
    [InlineData(1508, 2, 1623)]
    public void ReplayOrdinaryProjectile(int start, int slot, int end)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X3", "projectiles.csv");
        var samples = File.ReadLines(path).Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .Where(row => row[0] == start && row[1] == slot).ToArray();
        Assert.Equal(end - start + 1, samples.Length);
        var first = samples[0];
        var gun = new Vector(FixedSingle.FromSubpixels(first[7]), FixedSingle.FromSubpixels(first[8]));
        var ice = new X3FrostShieldControl();
        var drill = new X3TornadoFangControl();
        bool frost = first[4] == 13;
        var debris = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures/X3/drill-debris.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray())
            .Where(r => r[2] == 0 && r[5] == 0).ToDictionary(r => r[0]);
        Assert.Equal(12, debris.Count);
        if (frost) ice.Begin(gun, first[6] != 0, 0, start != 168);
        else drill.Begin(gun, first[6] != 0, first[5] != 0, first[5] == 129);
        for (int i = start; i <= end; i++)
        {
            var row = samples[i - start];
            // Inject only the observed contact, never the next pose or speed.
            var contact = drill.Origin.RoundToFloor();
            if (i == 291) ice.Contact();
            if (i > start && samples[i - start][3] == 0)
            {
                if (frost) ice.Step(new(0, 0, Width: 4096, Height: 4096), (p, _) => new(p, 0));
                else drill.Step(row[14], row[15]);
            }
            // Receiver writes occur after the actor movement in this capture.
            if (!frost && row[17] is 6 or 8)
                drill.DrillContact(receiverDestroyed: row[17] == 6);
            int[] actual = frost
                ? [ice.Snapshot.X, ice.Snapshot.Y, ice.Snapshot.Vx, ice.Snapshot.NativeVy, ice.Snapshot.Phase, ice.Image, ice.Snapshot.Disabled]
                : [drill.Snapshot.X, drill.Snapshot.Y, drill.Snapshot.Vx, drill.Snapshot.NativeVy, drill.Snapshot.Phase, drill.Image, drill.Snapshot.Disabled];
            Assert.Equal(i, row[2]);
            if (!frost)
            {
                bool response = i > start && samples[i - start - 1][17] is 6 or 8;
                Assert.Equal(response, drill.DebrisRequested);
                if (response)
                {
                    var burst = debris[i];
                    Assert.Equal(new Vector(burst[3], burst[4]), contact);
                    Assert.Equal((byte?)0x45, drill.SoundRequested);
                }
                Assert.True(drill.Visible == (row[16] != 0), $"Draw state at {i} slot {slot}");
                Assert.True(drill.Alive == (row[17] != 10), $"Retirement at {i} slot {slot}");
            }
            Assert.True(actual.SequenceEqual(row[7..14]), $"Frame {i} slot {slot}: expected {string.Join(',', row[7..14])}, got {string.Join(',', actual)}");
        }
    }
}
