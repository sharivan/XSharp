using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // Exercise the production validator using only the reviewed 8 KiB record.
    // A full emulator state and a video device are unnecessary here.
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    private static extern BizHawkStart RideStart(OriginalGame game, ReadOnlySpan<byte> ram);

    private static GZipStream OpenRideTrace() => new(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
        "docs", "parity", "penguin-stage-ride-armor", "native", "scene.bin.gz")), CompressionMode.Decompress);

    private (Probe Player, RideArmor Body) PrepareRideImport(byte[] ram)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!;
        engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)ram[0x1F7A]);
        engine.Content.RegisterModule(new X1ObjectsModule());
        var head = typeof(RideArmor).Assembly.GetType("XSharp.Objects.X1.RideArmorRider")!;
        Set("precachedPalettes", new List<Palette> { null! });
        foreach (var type in new[] { typeof(RideArmor), head })
        {
            var data = (OriginalObjectDefinition)type.GetProperty("Data")!.GetValue(null)!;
            var sheet = new Sheet();
            var row = sheet.AddFrameSquence("Original");
            foreach (var cell in data.Art.Frames)
                row.AddFrame(new Box(0, 0, cell.Width, cell.Height), data.Hitbox, 1, row.Count == 0);
            var sheets = Field<List<SpriteSheet>>("spriteSheets");
            Field<Dictionary<string, int>>("spriteSheetsByName")[data.Key] = sheets.Count;
            sheets.Add(sheet);
            Field<Dictionary<string, int>>("precachedPalettesByName")[data.Key] = 0;
            Field<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new PrecacheAction(type) { Called = true };
            Field<HashSet<Type>>("preparedEntityAssets").Add(type);
        }
        Field<Dictionary<string, int>>("precachedPalettesByName")[RideArmor.Data.Key + ".Green"] = 0;

        // Translate the original support and both actor origins by whole tiles.
        // X keeps different +04/+07 and +1A/+1C from the vehicle.
        foreach (int address in new[] { 0xBA8, 0xE18 })
        {
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address + 5),
                (ushort)(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 5)) - 4480));
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address + 8),
                (ushort)(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 8)) - 624));
        }
        for (int x = 96; x < 320; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 320), CollisionData.SOLID);
        var player = engine.Entities.Create<Probe>().Target;
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Visible = true;
        player.EnableVehicleCollisions();
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var marker = engine.Entities.Create<RideArmor>(new
        {
            Origin = new Vector(128, 304),
            NativeEventPlacement = true
        }).Target;
        return (player, marker);
    }

    private (Probe Player, RideArmor Armor) ImportOccupiedRide(byte[] ram)
    {
        var (player, armor) = PrepareRideImport(ram);
        var start = RideStart(OriginalGame.X1, ram);
        var origin = engine.ValidateBizHawkStart(start);
        Assert.Equal(0x2C, start.PlayerState);
        Assert.Null(player.MountedVehicle);
        player.ApplyBizHawkPlayer(start, origin);
        void Spawn(Entity entity)
        {
            entity.Spawn();
            engine.spawnedEntities.Remove(entity);
            entity.NotifySpawn();
            entity.PostSpawn();
        }
        var adapter = Assert.Single(engine.Content.GetX1ActorImporters(new HashSet<Type> { typeof(RideArmor) }));
        Assert.True(adapter.Import(engine, null!, ram, Spawn)); // Fixed vehicle slot, outside the enemy bank.
        Assert.Same(armor, player.MountedVehicle);
        Assert.Equal(PlayerState.RIDE_ARMOR, player.State);
        Assert.Same(player, armor.Rider);
        Assert.True(armor.Control.Mounted && player.InputLocked && !player.Visible);
        Assert.False(player.CheckCollisionWithWorld || player.CheckCollisionWithSolidSprites || player.CheckTouchingEntities);
        Assert.Single(engine.Entities.OfType<RideArmor>());
        return (player, armor);
    }

    [Fact]
    public void X1DismountBeforePlayerInputConsumesExactlyOneLaunchTick()
    {
        using var trace = OpenRideTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        var (player, armor) = ImportOccupiedRide(ram);
        // Reach a dash-speed release through the live armor controller.
        // Isolate the launch from the terrain and the preceding damage.
        armor.Control.Step(Keys.RIGHT, Keys.RIGHT, true, false, false);
        armor.Control.Step(Keys.RIGHT | Keys.DASH, Keys.DASH, true, false, false);
        const Keys held = Keys.UP | Keys.RIGHT | Keys.JUMP | Keys.DASH;
        armor.Control.Step(held, Keys.UP | Keys.JUMP, false, false, false);
        Assert.Equal(RideArmorState.Dismount, armor.Control.State);
        Assert.Equal(0x375, armor.Control.ExitHorizontalSpeed);
        for (int i = 1; i <= 140; ++i)
            trace.ReadExactly(ram);

        FixedSingle Position(int address, int offset) => FixedSingle.FromSubpixels(
            (BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 1)) - offset) * 256 + ram[address]);
        player.ClearFloorContact();
        player.Direction = Direction.RIGHT;
        player.Origin = (Position(0xBAC, 4816), Position(0xBAF, 672));
        player.PushKeys(held);
        ((IPlayerUpdateObserver)armor).BeforePlayerUpdate(player);
        Assert.Null(player.MountedVehicle);
        Assert.Equal(PlayerState.JUMP, player.State);
        Assert.False(player.Invincible);
        Assert.Equal(0, player.RemainingInvincibilityFrames);
        for (int i = 141; i <= 143; ++i)
        {
            trace.ReadExactly(ram);
            Assert.Equal(0x8980, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBDE)));
            player.Tick(held, animate: true);
            Assert.Equal((int)ram[0xC13], player.RemainingInvincibilityFrames);
            Assert.Equal(new Vector(Position(0xBAC, 4816), Position(0xBAF, 672)), player.Origin);
            var pose = Assert.IsType<Player.X1AirPose>(player.X1AirPresentation);
            Assert.Equal(ram[0xBBF] & 127, pose.Image);
            Assert.Equal(ram[0xBBB], pose.Ticks);
        }
    }

    [Fact]
    public void X1RideArmorMovieStartsWithTheRecordedOwnerAndContinuesIntoWalking()
    {
        using var trace = OpenRideTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        var (player, armor) = ImportOccupiedRide(ram);
        var head = Assert.Single(engine.Entities.OfType<Sprite>().Where(e => e.GetType().Name == "RideArmorRider"));
        Assert.True(head.Alive && !head.Spawning);
        var clock = (OriginalObjectAnimation)head.GetType().GetField("clock",
            BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(head)!;
        for (int frame = 0; frame <= 36; frame++)
        {
            if (frame > 0)
            {
                trace.ReadExactly(ram);
                // This prefix contains only rightward steering. The first dash is later.
                Assert.Equal(0, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xBDE)) & ~0x100);
                player.Tick((ram[0xBDF] & 1) != 0 ? Keys.RIGHT : Keys.NONE);
                armor.PreThink();
                armor.DoFrame();
                armor.PostThink();
            }
            int dx = frame == 0 ? 0 : 4480, dy = frame == 0 ? 0 : 624;
            FixedSingle Position(int address, int offset) => FixedSingle.FromSubpixels(
                (BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address + 1)) - offset) * 256 + ram[address]);
            FixedSingle Speed(int address) => FixedSingle.FromSubpixels(BinaryPrimitives.ReadInt16LittleEndian(ram.AsSpan(address)));
            Assert.Equal(new Vector(Position(0xBAC, dx), Position(0xBAF, dy)), player.Origin);
            Assert.Equal(new Vector(Position(0xE1C, dx), Position(0xE1F, dy)), armor.Origin);
            Assert.Equal(new Vector(Speed(0xBC2), -Speed(0xBC4)), player.Velocity);
            Assert.Equal(new Vector(Speed(0xE32), -Speed(0xE34)), armor.Velocity);
            Assert.Equal((RideArmorState)ram[0xE1A], armor.Control.State);
            Assert.Equal(ram[0xE3F] & 127, armor.Control.Health);
            Assert.Equal((ram[0xE29] & 64) == 0 ? Direction.LEFT : Direction.RIGHT, armor.Direction);
            Assert.Equal(armor.Direction, player.Direction);
            Assert.Equal(armor.Origin, head.Origin);
            void Compare(int slot, OriginalObjectAnimation animation)
            {
                Assert.Equal(BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(slot + 20)), animation.Pointer);
                Assert.Equal(ram[slot + 19], animation.Remaining);
                Assert.Equal(ram[slot + 23] & 127, animation.Frame);
            }
            Compare(0xE18, armor.Control.Animation);
            Compare(0xBA8, clock);
        }
    }

    [Fact]
    public void X1RideArmorPilotRetainsTheActionAcrossAHeartHoldAndReleasesItOnExit()
    {
        using var trace = OpenRideTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        var (player, armor) = ImportOccupiedRide(ram);
        player.State = PlayerState.STAND;
        Assert.Equal(PlayerState.RIDE_ARMOR, player.State);
        player.BeginX1HeartHold();
        Assert.Equal(PlayerState.HEART_HOLD, player.State);
        Assert.Equal(PlayerState.RIDE_ARMOR, player.X1SavedController);
        player.EndX1HeartHold();
        Assert.Equal(PlayerState.RIDE_ARMOR, player.State);
        Assert.Same(armor, player.MountedVehicle);
        player.DismountVehicle(Vector.NULL_VECTOR);
        player.State = PlayerState.RIDE_ARMOR;
        Assert.Equal(PlayerState.JUMP, player.State);
        Assert.Null(player.MountedVehicle);
    }

    [Fact]
    public void X1RideArmorMovieRequiresAUniquePreparedNativeOwner()
    {
        using var trace = OpenRideTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        var (player, armor) = PrepareRideImport(ram);
        var start = RideStart(OriginalGame.X1, ram);
        Assert.False(engine.Content.SupportsX1MountedPlayer(engine, ram, new HashSet<Type>()));
        engine.UseOriginalObjectSlots = false;
        Assert.Throws<InvalidDataException>(() => engine.ValidateBizHawkStart(start));
        engine.UseOriginalObjectSlots = true;
        Assert.True(engine.Content.SupportsX1MountedPlayer(engine, ram, new HashSet<Type> { typeof(RideArmor) }));

        // The fixed slot has moved from its placement. Choosing the nearest
        // marker would incorrectly mark one of the two events as spent.
        var other = engine.Entities.Create<RideArmor>(new
        {
            Origin = new Vector(160, 304),
            NativeEventPlacement = true
        }).Target;
        Assert.Throws<InvalidDataException>(() => engine.ValidateBizHawkStart(start));
        Assert.Null(player.MountedVehicle);
        Assert.False(armor.Alive || other.Alive || armor.Spawning || other.Spawning);
    }

    [Theory]
    [InlineData(0xE18, 0)] // No owner.
    [InlineData(0xE19, 0)] // Pending fixed slot.
    [InlineData(0xE1A, 0x16)] // Dismount.
    [InlineData(0xE1B, 0)] // Idle has not run its setup.
    [InlineData(0xE22, 0)] // Empty cockpit.
    [InlineData(0xE22, 0xC0)] // Damage countdown.
    [InlineData(0xE3F, 0)] // Overheat.
    [InlineData(0xE43, 0)] // No ground support.
    [InlineData(0xE2C, 0)] // Invalid body animation.
    [InlineData(0xBBB, 0)] // Invalid pilot clock.
    [InlineData(0xBBC, 0)] // Invalid pilot animation.
    [InlineData(0xBAD, 120)] // Integer centers disagree.
    public void X1RideArmorMovieRejectsUnownedOrUnreviewedRecordsBeforeMutation(int address, byte value)
    {
        using var trace = OpenRideTrace();
        byte[] ram = new byte[8192];
        trace.ReadExactly(ram);
        var (player, armor) = PrepareRideImport(ram);
        ram[address] = value;
        var start = RideStart(OriginalGame.X1, ram);
        Assert.Throws<InvalidDataException>(() => engine.ValidateBizHawkStart(start));
        Assert.Null(player.MountedVehicle);
        Assert.True(player.Visible && !player.InputLocked);
        Assert.False(armor.Alive || armor.Spawning);
    }
}
