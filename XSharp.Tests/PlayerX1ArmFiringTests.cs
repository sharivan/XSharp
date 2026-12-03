using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1-strict", 30, 0)]
    [InlineData("x2", 31, 2)]
    [InlineData("x3", 101, 8)]
    [InlineData("custom", 179, 4)]
    public void EquippedX1ArmsChooseTheirOwnNativeChargeClockAndReleaseFamily(string profile, int held, int request)
    {
        var player = PrepareEquippedX3Arms(profile);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
        var cues = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var source = new X1BusterChargeControl();
        for (int i = 0; i < held; i++)
        {
            TickOnlyWeaponInput(player, Keys.SHOT);
            source.Step(true, true);
            Assert.Equal(source.Snapshot, player.X1BusterChargeState);
        }
        Assert.True(player.UsesX1Charge);
        Assert.False(player.UsesNativeCharge);
        Assert.Equal(request, source.Step(false, true).WeaponRequest);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(source.Snapshot, player.X1BusterChargeState);
        Assert.Equal(request == 4 ? 1 : 0, engine.Entities.OfType<X1ArmBusterWeapon>().Count());
        Assert.Empty(engine.Entities.OfType<X2PurpleBuster>());
        Assert.Empty(engine.Entities.OfType<X3ArmOrbWeapon>());
        if (held >= 31)
        {
            var cue = Assert.Single(cues);
            Assert.Equal(OriginalGame.X1, cue.Game);
            Assert.Equal(3, cue.Command);
        }
        else
            Assert.Empty(cues);
    }

    [Fact]
    public void X1ChargeSaveExtensionRejectsCrossFamilyAndMalformedPayloadsAtomically()
    {
        var player = PrepareEquippedX3Arms();
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
        for (int i = 0; i < 179; i++)
            TickOnlyWeaponInput(player, Keys.SHOT);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", flags)!;
        var state = player.X1BusterChargeState;
        string json = (string) capture.Invoke(engine, null)!;
        var node = JsonNode.Parse(json)!;
        Assert.Equal((int) OriginalGame.X1, node["SourceGame"]!.GetValue<int>());
        Assert.Equal(state.Countdown, node["X1Charge"]!["Countdown"]!.GetValue<byte>());
        TickOnlyWeaponInput(player, Keys.SHOT);
        restore.Invoke(engine, [json]);
        Assert.Equal(state, player.X1BusterChargeState);
        node["FirstStored"] = 1;
        var error = Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, [node.ToJsonString()]));
        Assert.IsType<InvalidDataException>(error.InnerException);
        Assert.Equal(state, player.X1BusterChargeState);
        node = JsonNode.Parse(json)!;
        node["X1Charge"]!["Phase"] = 3;
        Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, [node.ToJsonString()]));
        Assert.Equal(state, player.X1BusterChargeState);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        Assert.Equal(default, player.X1BusterChargeState);
        Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, [json]));
        Assert.Equal(default, player.NativeBusterChargeState);
        restore.Invoke(engine, [null]);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("arm-right")]
    [InlineData("arm-left")]
    public void ProductionX1WavePartsMatchEveryOriginalMotionUpdate(string sample)
    {
        PrepareBusterSheet();
        var owner = Target();
        owner.Direction = sample == "arm-right" ? Direction.RIGHT : Direction.LEFT;
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x1-arm-shots.csv"))
            .Skip(1).Select(line => line.Split(',')).Where(row => row[0] == sample && row[5] == "2").ToArray();
        Vector V(string[] row, int x, int y) => new(FixedSingle.FromSubpixels((int.Parse(row[x]) << 8) >> 8), FixedSingle.FromSubpixels((int.Parse(row[y]) << 8) >> 8));
        int compared = 0;
        int trailCompared = 0;
        var sourceTrails = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x1-arm-trails.csv"))
            .Skip(1).Select(line => line.Split(','))
            .Where(row => row[0] == sample && row[8] == "14" && (Convert.ToByte(row[12].Substring(28, 2), 16) & 1) != 0)
            .ToLookup(row => (row[1], ((int.Parse(row[5]) - 0x1228) / 64).ToString()));
        // Deliberately initialize each source allocation separately, retaining its
        // own birth update, rather than skipping or collapsing the child delays.
        foreach (var group in rows.GroupBy(row => row[6]))
        {
            var first = group.First();
            typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, V(first, 24, 25));
            engine.Camera.NoConstraints = true;
            engine.Camera.SetOrigin((int.Parse(first[27]) + 128, int.Parse(first[28]) + 112), false);
            X1ArmBusterWeapon part = engine.Entities.Create<X1ArmBusterWeapon>(new
            {
                PlayerOwner = owner,
                Origin = V(first, 10, 11),
                Variant = byte.Parse(first[6]),
                PoseIndex = byte.Parse(first[26]),
                InitialDirection = owner.Direction,
                RetainedVelocity = new Vector(V(first, 12, 13).X, -V(first, 12, 13).Y)
            });
            part.Spawn();
            StartArmWeapon(part);
            long tick = engine.FrameCounter;
            foreach (var row in group)
            {
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, tick++);
                part.PreThink();
                part.DoFrame();
                Assert.True(part.Alive);
                Assert.Equal(V(row, 10, 11), part.Origin);
                Assert.Equal(V(row, 12, 13).X, part.Velocity.X);
                Assert.Equal(-V(row, 12, 13).Y, part.Velocity.Y);
                Assert.Equal(byte.Parse(row[7]), part.OriginalState.Routine);
                Assert.Equal(byte.Parse(row[8]), part.OriginalState.State);
                Assert.Equal(byte.Parse(row[9]), part.OriginalState.Substate);
                Assert.Equal(byte.Parse(row[23]), part.OriginalState.TrailIndex);
                var origins = (Vector[]) typeof(X1ArmBusterWeapon).GetField("trailOrigins", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(part)!;
                var visible = (bool[]) typeof(X1ArmBusterWeapon).GetField("trailVisible", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(part)!;
                foreach (var trail in sourceTrails[(row[1], row[4])])
                {
                    int subid = int.Parse(trail[4]);
                    Assert.True(visible[subid], $"{sample}/{row[1]}/wave{row[6]}/trail{subid}");
                    Assert.Equal(V(trail, 6, 7), origins[subid]);
                    trailCompared++;
                }
                compared++;
            }
        }
        Assert.Equal(143, compared);
        Assert.Equal(sample == "arm-right" ? 300 : 234, trailCompared);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1WaveFactoryPreservesChildOrderDirectionAndOwnershipWithAnotherBaseBuster(bool right)
    {
        PrepareBusterSheet();
        engine.PlayerBuster = BusterProfile.X3;
        var owner = Target();
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var cues = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        Assert.True(engine.FireX1ArmShot(owner, 0));
        var core = Assert.Single(engine.Entities.OfType<X1ArmBusterWeapon>());
        StartArmWeapon(core);
        Assert.Equal(X1ArmBusterControl.GunOrigin(owner.RequestedPhysicsOrigin, 0, right), core.Origin);
        for (int i = 0; i < 6; i++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            core.PreThink();
            core.DoFrame();
        }
        var parts = engine.Entities.OfType<X1ArmBusterWeapon>().ToArray();
        Assert.Equal(new byte[] { 0, 4, 2 }, parts.Select(p => p.Variant));
        foreach (var part in parts.Skip(1))
            StartArmWeapon(part);
        Assert.All(parts, p => { Assert.Equal(BusterProfile.X1, p.Profile); Assert.Equal((byte) 2, p.NativeWeaponIndex); Assert.Equal(owner.Direction, p.Direction); });
        Assert.Equal(1, owner.shots);
        Assert.True(owner.shootingCharged);
        var cue = Assert.Single(cues);
        Assert.Equal(OriginalGame.X1, cue.Game);
        Assert.Equal(5, cue.Command);
        core.Kill();
        Assert.Equal(0, owner.shots);
        Assert.True(owner.shootingCharged);
        parts[1].Kill();
        Assert.True(owner.shootingCharged);
        parts[2].Kill();
        Assert.False(owner.shootingCharged);
    }
}
