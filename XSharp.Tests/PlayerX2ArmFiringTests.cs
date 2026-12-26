using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1", 141, 1)]
    [InlineData("x2", 141, 1)]
    [InlineData("x3", 201, 3)]
    [InlineData("custom", 201, 3)]
    public void X2EquippedArmsEmitSourceFirstShotThenPurpleRootAndBothSatellites(string profile, int held, int firstId)
    {
        var player = PrepareEquippedX3Arms(profile);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        for (int i = 0; i < held; i++)
            TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(held == 141 ? 1 : 2, player.NativeBusterChargeState.FirstStored);
        TickOnlyWeaponInput(player, Keys.NONE);
        for (int i = 0; i < 7; i++)
            TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(firstId, Assert.Single(engine.Entities.OfType<X2StoredBuster>()).WeaponId);
        Assert.Equal(0, player.NativeBusterChargeState.FirstStored);
        for (int i = 0; i < 25; i++)
            TickOnlyWeaponInput(player, Keys.NONE);
        TickOnlyWeaponInput(player, Keys.SHOT);
        for (int i = 0; i < 9; i++)
            TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(new byte[] { 0, 2, 1 }, engine.Entities.OfType<X2PurpleBuster>().Select(p => p.Variant));
        Assert.Equal(0, player.NativeBusterChargeState.SecondStored);
        Assert.Empty(engine.Entities.OfType<X3ArmOrbWeapon>());
    }

    [Fact]
    public void UntaggedLegacyBasicChargeCanMigrateToTheNewX2ArmControllerWithoutReinterpretingStocks()
    {
        var player = PrepareEquippedX3Arms();
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        player.RestoreNativeBusterCharge(new(35, 4, 4, 2, 0));
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", flags)!;
        var legacy = JsonNode.Parse((string) capture.Invoke(engine, null)!)!.AsObject();
        legacy.Remove("SourceGame");
        player.RestoreNativeBusterCharge(default);
        restore.Invoke(engine, [legacy.ToJsonString()]);
        Assert.Equal(new SnesBusterChargeControl.State(35, 4, 4, 2, 0), player.NativeBusterChargeState);
        legacy["FirstStored"] = 1;
        Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, [legacy.ToJsonString()]));
        Assert.Equal(new SnesBusterChargeControl.State(35, 4, 4, 2, 0), player.NativeBusterChargeState);
    }

    [Fact]
    public void NativeBusterSnapshotRejectsAControllerFamilyMismatchBeforeChangingEitherLiveState()
    {
        var player = PrepareEquippedX3Arms();
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        for (int i = 0; i < 201; i++)
            TickOnlyWeaponInput(player, Keys.SHOT);
        TickOnlyWeaponInput(player, Keys.NONE);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", flags)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", flags)!;
        string json = (string) capture.Invoke(engine, null)!;
        var charge = player.NativeBusterChargeState;
        var firing = player.NativeArmFiringState;
        TickOnlyWeaponInput(player, Keys.NONE);
        restore.Invoke(engine, [json]);
        Assert.Equal(charge, player.NativeBusterChargeState);
        Assert.Equal(firing, player.NativeArmFiringState);
        var corrupt = JsonNode.Parse(json)!;
        corrupt["SourceGame"] = (int) OriginalGame.X3;
        var error = Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, [corrupt.ToJsonString()]));
        Assert.IsType<InvalidDataException>(error.InnerException);
        Assert.Equal(charge, player.NativeBusterChargeState);
        Assert.Equal(firing, player.NativeArmFiringState);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        Assert.Equal(default, player.NativeBusterChargeState);
        Assert.Equal(default, player.NativeArmFiringState);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false, false, 1)]
    [InlineData(false, true, 1)]
    [InlineData(true, false, 1)]
    [InlineData(true, true, 1)]
    [InlineData(false, false, 3)]
    [InlineData(false, true, 3)]
    [InlineData(true, false, 3)]
    [InlineData(true, true, 3)]
    public void X2BusterAdaptersFaceAndPublishOneContactBoxOnTheMarker(bool stored, bool right, byte id)
    {
        PrepareWeaponReflectionAudio();
        engine.PlayerBuster = BusterProfile.X2;
        PrepareBusterSheet();
        var owner = Target();
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, new Vector(100, 100));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 112), false);
        Weapon shot = stored
            ? engine.Entities.Create<X2StoredBuster>(new
            {
                PlayerOwner = owner, WeaponId = id, PoseIndex = (byte)2,
                InitialDirection = (Direction?)owner.Direction, Origin = new Vector(right ? 125 : 75, 94)
            }).Target
            : engine.Entities.Create<NativeBuster>(new
            {
                PlayerOwner = owner, WeaponId = id, PoseIndex = (byte)2, FacingRight = right
            }).Target;
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        var name = id == 1 ? "X2/SemiChargedShotNative" : "X2/ChargedShotNative";
        int marker = id == 1 ? 9 : 5;
        long now = engine.FrameCounter;
        for (int visit = 0; visit <= marker + 18; visit++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, now + visit);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            var state = stored ? ((X2StoredBuster)shot).OriginalState : ((NativeBuster)shot).OriginalState;
            Assert.Equal(name, shot.CurrentAnimation.Name);
            Assert.Equal(state.AnimationFrame, shot.CurrentAnimation.CurrentFrame);
            Assert.Equal("X2 Buster", shot.PaletteName);
            Assert.False(shot.Animating);
            if (visit == marker + 5)
                shot.Reflect();
            if (visit > marker + 5)
                Assert.InRange(shot.CurrentAnimation.CurrentFrame, 7, 11);
            if (visit < marker || visit > marker + 1) continue;
            int dx = id == 1 ? visit == marker ? 6 : 5 : visit == marker ? 3 : -9;
            Assert.Equal(shot.Origin + (right ? dx : -dx, 0), shot.Hitbox.Center);
            Assert.Equal(id == 1 ? visit == marker ? 3 : 4 : visit == marker ? 1 : 3,
                shot.CurrentAnimation.CurrentFrame);
            Assert.Equal(owner.Direction, shot.Direction);
            Assert.Equal(Direction.RIGHT, shot.DefaultDirection);
        }
    }

    [Theory]
    [InlineData("first", (byte) 1, 33)]
    [InlineData("cross", (byte) 3, 24)]
    public void ProductionFirstX2StoredShotMatchesNativePreparationFlightAndCulling(string sample, byte id, int count)
    {
        PrepareBusterSheet();
        var owner = Target();
        owner.Direction = Direction.RIGHT;
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x2-arm-buster.csv")).Skip(1)
            .Select(s => s.Split(',')).Where(r => r[0] == sample && r[5] == id.ToString()).ToArray();
        Vector V(string[] row, int x, int y) => new(FixedSingle.FromSubpixels(int.Parse(row[x])), FixedSingle.FromSubpixels(int.Parse(row[y])));
        var first = rows[0];
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, V(first, 22, 23));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((int.Parse(first[30]) + 128, int.Parse(first[31]) + 112), false);
        // Native slot reuse retained a quarter pixel from the earlier lemon.
        // Supply that source slot fraction explicitly; the general host's optional
        // capacity guard does not claim native allocator/fraction-reuse parity.
        X2StoredBuster shot = engine.Entities.Create<X2StoredBuster>(new
        {
            PlayerOwner = owner,
            WeaponId = id,
            PoseIndex = (byte) 82,
            Origin = V(first, 10, 11)
        });
        owner.shots++;
        owner.shootingCharged = true;
        shot.Spawn();
        StartArmWeapon(shot);
        long tick = engine.FrameCounter;
        foreach (var row in rows)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, tick++);
            shot.PreThink();
            shot.DoFrame();
            Assert.True(shot.Alive);
            Assert.Equal(V(row, 10, 11), shot.Origin);
            Assert.Equal(V(row, 12, 13).X, shot.Velocity.X);
            Assert.Equal(-V(row, 12, 13).Y, shot.Velocity.Y);
            var state = shot.OriginalState;
            Assert.Equal(byte.Parse(row[7]), state.Routine);
            Assert.Equal(byte.Parse(row[8]), state.State);
            Assert.Equal(byte.Parse(row[9]), state.Substate);
            // Full-shot initialization retains unrelated old slot animation bytes;
            // its own script is initialized by the next update.
            if (id == 1 || row != first)
            {
                Assert.Equal(ushort.Parse(row[18]), state.AnimationScript);
                Assert.Equal(byte.Parse(row[16]), state.AnimationRemaining);
                Assert.Equal(byte.Parse(row[17]), shot.CurrentAnimation.CurrentFrame);
            }
            Assert.Equal(row != first && state.Routine != 8, shot.Visible);
        }
        Assert.Equal(count, rows.Length);
    }

    [Theory]
    [InlineData("double", (byte) 1)]
    [InlineData("cross", (byte) 2)]
    public void ProductionX2PurpleActorsMatchTheCapturedCoreSatelliteMotionAndRetirement(string sample, byte level)
    {
        var manager = new DemoGameManager("x2-arm-trace", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        PrepareBusterSheet();
        var owner = Target();
        owner.Direction = Direction.RIGHT;
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Armor", "x2-arm-buster.csv")).Skip(1)
            .Select(s => s.Split(',')).Where(r => r[0] == sample && r[5] == "29").ToArray();
        Vector V(string[] row, int x, int y) => new(FixedSingle.FromSubpixels(int.Parse(row[x])), FixedSingle.FromSubpixels(int.Parse(row[y])));
        var first = rows[0];
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, V(first, 22, 23));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((int.Parse(first[30]) + 128, int.Parse(first[31]) + 112), false);
        Assert.True(engine.FireX2StoredArmShot(owner, true, level, 94));
        var parts = engine.Entities.OfType<X2PurpleBuster>().ToArray();
        foreach (var part in parts)
            StartArmWeapon(part);
        int compared = 0;
        long tick = engine.FrameCounter;
        foreach (var update in rows.GroupBy(r => r[1]))
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, tick++);
            foreach (var part in parts)
                if (part.Alive)
                {
                    part.PreThink();
                    part.DoFrame();
                }
            foreach (var row in update)
            {
                var part = parts.Single(p => p.Variant == byte.Parse(row[6]));
                Assert.True(part.Alive);
                Assert.Equal(V(row, 10, 11), part.Origin);
                Assert.Equal(V(row, 12, 13).X, part.Velocity.X);
                Assert.Equal(-V(row, 12, 13).Y, part.Velocity.Y);
                Assert.Equal(byte.Parse(row[7]), part.OriginalState.Routine);
                Assert.Equal(byte.Parse(row[8]), part.OriginalState.State);
                compared++;
            }
        }
        Assert.Equal(146, compared);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2PurpleFactoryPreservesNativePartOrderDamageGunPlacementAndSoundInAMixedLoadout(bool right)
    {
        var manager = new DemoGameManager("x2-arms", new LevelDefinition("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        var owner = Target();
        owner.Direction = right ? Direction.RIGHT : Direction.LEFT;
        var cues = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var gun = X2ArmBusterControl.GunOrigin(owner.RequestedPhysicsOrigin, 132, right);
        Assert.True(engine.FireX2StoredArmShot(owner, true, 2, 132));
        var parts = engine.Entities.OfType<X2PurpleBuster>().ToArray();
        Assert.Equal(new byte[] { 0, 2, 1 }, parts.Select(p => p.Variant));
        foreach (var part in parts)
            StartArmWeapon(part);
        Assert.Equal(gun, parts[0].Origin);
        Assert.All(parts, p => Assert.Equal(BusterProfile.X2, p.Profile));
        Assert.All(parts, p => Assert.True(p.Damage > 0));
        Assert.Same(parts[0], parts[1].Core);
        Assert.Same(parts[0], parts[2].Core);
        Assert.Equal(OriginalGame.X2, Assert.Single(cues).Game);
        Assert.Equal(6, cues[0].Command);
        parts[0].Kill();
        Assert.Equal(0, owner.shots);
        Assert.True(owner.shootingCharged);
        parts[1].Kill();
        parts[2].Kill();
        Assert.False(owner.shootingCharged);
    }
}
