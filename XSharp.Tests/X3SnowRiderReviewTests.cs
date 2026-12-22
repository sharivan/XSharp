using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private SnowRider StartSnowRider(int playerX = 150)
    {
        Prepare(typeof(SnowRider));
        Floor();
        Target().Origin = (playerX, 100);
        return (SnowRider) Spawn(typeof(SnowRider));
    }

    private SnowRiderPellet StartRiderPellet()
    {
        var rider = StartSnowRider();
        StepSnowRider(rider, 48);
        var pellet = Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        pellet.NotifySpawn();
        pellet.PostSpawn();
        return pellet;
    }

    private void TouchRiderPellet(SnowRiderPellet pellet, string callback = "OnStartTouch")
    {
        pellet.Origin = engine.Player.Origin;
        typeof(SnowRiderPellet).GetMethod(callback, System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic)!.Invoke(pellet, [engine.Player]);
    }

    [Theory]
    [InlineData("OnStartTouch")]
    [InlineData("OnTouching")]
    public void SnowRiderIceHoldsWithoutDamageAndCountsTheLastPress(string callback)
    {
        var pellet = StartRiderPellet();
        var player = engine.Player;
        player.Origin = (147.75, 100.75);
        TouchRiderPellet(pellet, callback);
        Assert.True(player.EncounterHeld);
        Assert.False(pellet.MarkedToRemove);
        Assert.Equal(32, player.Health.Floor());
        Assert.Equal(Vector.NULL_VECTOR, pellet.Velocity);
        // The impact update only arms selector 2. The next turn starts the count.
        StepSnowRider(pellet);
        for (int i = 1; i <= 30; i++)
        {
            player.PushKeys(i % 4 == 2 ? Keys.JUMP | Keys.SHOT : Keys.NONE);
            StepSnowRider(pellet);
            if (i == 30) break;
            Assert.True(player.EncounterHeld);
            Assert.Equal(new Vector(147, 99), pellet.Origin);
            Assert.Equal(i < 2 ? 3 : i < 5 ? 4 : i < 9 ? 5 : 6, pellet.CurrentAnimation.CurrentFrame);
        }
        Assert.False(player.EncounterHeld);
        Assert.True(pellet.MarkedToRemove);
        Assert.Equal(32, player.Health.Floor());
    }

    [Fact]
    public void SnowRiderIceResetsFailedWindowsAndReleasesOnlyItsOwnHold()
    {
        var pellet = StartRiderPellet();
        var player = engine.Player;
        TouchRiderPellet(pellet);
        StepSnowRider(pellet);
        for (int i = 0; i < 60; i++)
        {
            // Seven simultaneous button edges in the first window, one held chord in the second.
            player.PushKeys(i < 14 && i % 2 == 0 || i >= 30 ? Keys.JUMP | Keys.SHOT : Keys.NONE);
            StepSnowRider(pellet);
        }
        Assert.True(player.EncounterHeld);
        player.EndEncounterHold(pellet);
        var other = engine.Entities.OfType<SnowRider>().Single();
        player.BeginEncounterHold(other);
        StepSnowRider(pellet);
        Assert.True(pellet.MarkedToRemove);
        Assert.True(player.EncounterHeld);
        player.EndEncounterHold(other);
        Assert.False(player.InputLocked);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SnowRiderIceRespectsCheatsBeforeAndDuringContact(bool god)
    {
        var pellet = StartRiderPellet();
        var player = engine.Player;
        if (god) player.GodMode = true;
        else player.NoClip = true;
        TouchRiderPellet(pellet);
        Assert.False(player.EncounterHeld);
        Assert.False(pellet.MarkedToRemove);
        if (god) player.GodMode = false;
        else player.NoClip = false;
        TouchRiderPellet(pellet, "OnTouching");
        Assert.True(player.EncounterHeld);
        if (god) player.GodMode = true;
        else player.NoClip = true;
        StepSnowRider(pellet);
        Assert.False(player.EncounterHeld);
        Assert.True(pellet.MarkedToRemove);
    }

    [Fact]
    public void RemovingSnowRiderIceReleasesXWithoutClearingASeparateInputLock()
    {
        var pellet = StartRiderPellet();
        var player = engine.Player;
        TouchRiderPellet(pellet);
        Assert.True(player.EncounterHeld);
        player.InputLocked = true;
        pellet.Kill();
        Assert.False(player.EncounterHeld);
        Assert.True(player.InputLocked);
    }

    [Fact]
    public void SnowRiderIceRechecksRealContactWhenImmunityEnds()
    {
        var pellet = StartRiderPellet();
        var player = engine.Player;
        player.CheckTouchingEntities = true;
        player.UpdatePartition(true);
        player.Invincible = true;
        pellet.Origin = player.Origin;
        StepSnowRider(pellet);
        Assert.False(player.EncounterHeld);
        Assert.False(pellet.MarkedToRemove);
        Assert.NotEqual(player.Origin, pellet.Origin);
        player.Invincible = false;
        StepSnowRider(pellet);
        Assert.True(player.IsEncounterHeldBy(pellet));
        Assert.Equal(30, pellet.IceTimer);
        Assert.Equal(3, pellet.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void SnowRiderIceRestoresThePendingEscapeAndAnimationFromAnEntitySnapshot()
    {
        var pellet = StartRiderPellet();
        TouchRiderPellet(pellet);
        StepSnowRider(pellet);
        for (int i = 0; i < 29; i++)
        {
            engine.Player.PushKeys(i < 14 && i % 2 == 0 ? Keys.LEFT : Keys.NONE);
            StepSnowRider(pellet);
        }
        Assert.Equal((1, 7), (pellet.IceTimer, pellet.IcePresses));
        using var saved = new MemoryStream();
        using (var writer = new EngineBinarySerializer(saved))
        {
            writer.WriteSnapshotHeader();
            engine.Entities.Serialize(writer);
        }
        using var copy = new MemoryStream(saved.ToArray());
        using var reader = new EngineBinarySerializer(copy);
        Assert.True(reader.ReadSnapshotHeader());
        engine.Entities.Deserialize(reader);
        reader.Resolve();
        var restored = engine.Entities.OfType<SnowRiderPellet>().Single();
        var player = engine.Entities.OfType<Player>().Single();
        Set("player", engine.Entities.GetReferenceTo(player));
        Assert.True(player.IsEncounterHeldBy(restored));
        Assert.Equal(6, restored.CurrentAnimation.CurrentFrame);
        Assert.Equal((1, 7), (restored.IceTimer, restored.IcePresses));
        player.PushKeys(Keys.RIGHT);
        StepSnowRider(restored);
        Assert.False(player.EncounterHeld);
        Assert.True(restored.MarkedToRemove);
    }

    private static void StepSnowRider(Sprite sprite, int count = 1)
    {
        for (int tick = 0; tick < count; tick++)
        {
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
    }

    [Theory]
    [InlineData(100, 112, 96, 1, 1)]
    [InlineData(150, 112, 112, 2, 1)]
    [InlineData(50, 64, 96, 3, -1)]
    [InlineData(50, 64, 112, 1, -1)]
    public void X3SnowRiderChecksBothForwardCellsAfterMoving(int playerX, int mapX, int mapY, int data, int sign)
    {
        var rider = StartSnowRider(playerX);
        engine.World.ForegroundLayout.AddMap((mapX, mapY), (CollisionData) data);
        Assert.False(rider.UsesGenericController);
        Assert.Equal(0, rider.CurrentAnimation.CurrentFrame);
        StepSnowRider(rider);
        Assert.Equal(new Vector(100 + FixedSingle.FromSubpixels(sign * 0x280), 100), rider.Origin);
        Assert.Equal(0, rider.CurrentAnimation.CurrentFrame);
        StepSnowRider(rider);
        Assert.Equal(new Vector(100 + sign * 5, 100), rider.Origin);
        Assert.Equal(1, rider.CurrentAnimation.CurrentFrame);
        StepSnowRider(rider, 2);
        Assert.Equal(0, rider.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void X3SnowRiderWaitsForSignedUnderflowThenIntegratesBeforeAccelerating()
    {
        var rider = StartSnowRider();
        // Both probes miss even though the lower cell has bit 2 set.
        engine.World.ForegroundLayout.AddMap((112, 112), (CollisionData) 4);
        StepSnowRider(rider);
        Vector edge = new(102.5, 100);
        Assert.Equal(edge, rider.Origin);
        StepSnowRider(rider, 128);
        Assert.Equal(edge, rider.Origin);
        Assert.Equal(Direction.RIGHT, rider.Direction);
        Assert.Equal(new Vector(2.5, 0), rider.Velocity);
        StepSnowRider(rider);
        Assert.Equal(Direction.LEFT, rider.Direction);
        Assert.Equal(Vector.NULL_VECTOR, rider.Velocity);
        StepSnowRider(rider);
        Assert.Equal(edge, rider.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-16), 0), rider.Velocity);
        StepSnowRider(rider, 39);
        Assert.Equal(new Vector(53.75, 100), rider.Origin);
        Assert.Equal(new Vector(-2.5, 0), rider.Velocity);
        // Full speed gets one final acceleration-state move before the two probes resume.
        StepSnowRider(rider, 3);
        Assert.Equal(new Vector(48.75, 100), rider.Origin);
        Assert.Equal(173, rider.ControllerAge);
    }

    [Theory]
    [InlineData(150, 70, -2)]
    [InlineData(50, 129, 2)]
    public void X3SnowRiderFiresBackwardsEvery48TicksIncludingDuringTheStop(int targetX, int muzzle, int dx)
    {
        var rider = StartSnowRider(targetX);
        StepSnowRider(rider, 47);
        Assert.Empty(engine.Entities.OfType<SnowRiderPellet>());
        StepSnowRider(rider);
        var pellet = Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        pellet.NotifySpawn();
        pellet.PostSpawn();
        Assert.Equal(new Vector(muzzle, 92), pellet.Origin);
        Assert.Equal(new Vector(dx, -4), pellet.Velocity);
        Assert.Equal(2, pellet.CurrentAnimation.CurrentFrame);
        StepSnowRider(pellet);
        Assert.Equal(new Vector(muzzle + dx, 88.25), pellet.Origin);
        Assert.Equal(new Vector(dx, -3.75), pellet.Velocity);
        StepSnowRider(rider, 47);
        Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        StepSnowRider(rider);
        Assert.Equal(2, engine.Entities.OfType<SnowRiderPellet>().Count());
    }

    [Theory]
    [InlineData(335, false)]
    [InlineData(336, true)]
    public void X3SnowRiderChecksPlayerRangeBeyondTheCameraWithoutEjecting(int separation, bool retired)
    {
        var rider = StartSnowRider();
        rider.Origin = (150 + separation, 100);
        StepSnowRider(rider);
        Assert.Equal(retired, rider.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<SnowRiderPilot>());
    }

    [Theory]
    [InlineData(287, false)]
    [InlineData(288, true)]
    public void X3SnowRiderPelletRetiresAtTheOuterCameraBoundary(int x, bool retired)
    {
        var rider = StartSnowRider();
        StepSnowRider(rider, 48);
        var pellet = Assert.Single(engine.Entities.OfType<SnowRiderPellet>());
        pellet.NotifySpawn();
        pellet.PostSpawn();
        pellet.Origin = (engine.Camera.Left + x, 100);
        StepSnowRider(pellet);
        Assert.Equal(retired, pellet.MarkedToRemove);
        Assert.Equal(0, pellet.ContactDamage.Floor());
    }

    [Fact]
    public void X3SnowRiderEjectsOnlyOnePilotAtVehicleBreak()
    {
        Prepare(typeof(SnowRiderPilot));
        PrepareEnemyExplosion();
        var rider = StartSnowRider();
        rider.SmallHealthDropOdd = rider.SmallAmmoDropOdd = 0;
        rider.NothingDropOdd = 100;
        StepSnowRider(rider);
        Vector position = rider.Origin;
        rider.Break();
        var pilot = Assert.Single(engine.Entities.OfType<SnowRiderPilot>());
        Assert.True(pilot.Ejected);
        Assert.Equal(position, pilot.Origin);
        Assert.True(rider.MarkedToRemove);
    }
}

public partial class LadderGapPhysicsTests
{
    [ContactSourceFact]
    public void SnowRiderIceUsesSeparateStartupButSharesTheBeamEscapeWindow()
    {
        var rom = XSharp.Tools.Enemies.RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        void Check(int address, int length, string hash) =>
            Assert.Equal(hash, Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(rom.Read(address, length))));

        Check(0x08BD45, 48, "1B90FF02049EFF303FB6FC8FB90E5865221B2EFA11E8B2752EADE76D73ECB9ED");
        Check(0x08BD75, 71, "0B55E64D75FD5B3BE3B4460B3280A401E0CDBD5AEE51385BBDB59CE9E58628FE");
        Check(0x08BE57, 31, "490F5E7DB6BD2747029910C61224F28EE1B11D0FCE64F972FC86AE2C6929BE38");
        Check(0x3F91AE, 14, "003AC60E96252E24C875A827307A3D28B032AE4CA260568D61FE9D5FEFB32333");
        Assert.Equal(X3IceEscape.Window, rom.Read(0x08BD63, 1)[0]);
        Assert.Equal(X3IceEscape.Window, rom.Read(0x01D151, 1)[0]);
        Assert.Equal(8, rom.Read(0x08BE68, 1)[0]);
        Assert.Equal(8, rom.Read(0x01D143, 1)[0]);
    }
}
