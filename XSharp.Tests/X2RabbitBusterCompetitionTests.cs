using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private RideroidG RabbitReceiver(IX2CameraActorSlotSource enemies, RabbitRideArmor armor, int dx,
        bool reserve = true)
    {
        var pilot = engine.Entities.Create<RideroidG>(new
        {
            Origin = armor.Origin + (dx, 20),
            StartsMounted = true
        }).Target;
        pilot.Spawn();
        pilot.CreateResources();
        pilot.NotifySpawn();
        pilot.PostSpawn();
        pilot.ContactDamage = 0;
        if (reserve)
            Assert.True(enemies.TryReserveCameraActorUntilDeath(pilot, out _));
        return pilot;
    }

    private X2StoredBuster RabbitCompetitor(Player player, Vector origin)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string name) => (T) typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!;
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Weapon), typeof(BusterWeapon), typeof(X2StoredBuster) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        var sheet = new Sheet();
        Weapon.AddSequences(sheet);
        Field<Dictionary<string, int>>("spriteSheetsByName")["X Weapons"] = sheets.Count;
        Field<Dictionary<string, int>>("precachedPalettesByName")["X2 Buster"] = 0;
        sheets.Add(sheet);
        engine.PlayerBuster = BusterProfile.X2;

        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 4).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Small Hit", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Small Hit"] = 0 });

        // Supply the projectile's position directly. Keep the real weapon
        // controller, contact query, impact routine and receiver notification.
        engine.UpdatePlayerPhysicsBeforeActors = false;
        var shot = engine.Entities.Create<X2StoredBuster>(new
        {
            Origin = origin, PlayerOwner = player, WeaponId = (byte) 1
        }).Target;
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        engine.UpdatePlayerPhysicsBeforeActors = true;
        Assert.True(shot.OriginalState.CanDamage);
        return shot;
    }

    private static void BeginRabbitCompetition(Player player, RabbitRideArmor armor, X2StoredBuster shot)
    {
        armor.ReadRiderInput(player, Keys.SHOT, Keys.SHOT);
        AdvanceRabbit(armor);
        armor.ReadRiderInput(player, Keys.NONE, Keys.NONE);
        armor.PreThink();
        armor.DoFrame();
        Assert.True(armor.PunchActive);
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
    }

    // $03:985A calls $08:D79A once. The first intersecting, eligible weapon
    // wins even on the protected row. A miss advances by $40 to the next one.
    [Theory]
    [InlineData(true, false, 25, 25, 43, 8, 0)]
    [InlineData(false, false, 25, 25, 32, 2, 1)]
    [InlineData(true, true, 25, 25, 32, 8, 0)]
    [InlineData(false, true, 25, 25, 32, 2, 1)]
    [InlineData(true, false, 25, 120, 32, 2, 1)]
    [InlineData(false, false, 120, 120, 43, 8, 0)]
    public void X2RabbitBusterCompetitionStopsAtFirstOverlappingRecord(bool shotFirst, bool protectedPilot,
        int pilotX, int shotX, int health, int shotRoutine, int fistInhibit)
    {
        var (player, armor) = BoardRabbit();
        var enemies = PrepareRabbitImpactSlots();
        var first = RabbitReceiver(enemies, armor, pilotX);
        if (protectedPilot)
            armor.Hurt(first, 16);
        var weapons = SnesObjectPoolController.X2PlayerWeapons(engine);
        // Occupied high-byte headers leave only the second and last slots.
        // Releasing an older owner can put a later fist before an existing shot.
        byte[] initial = new byte[8192];
        for (int i = 0; i < 9; i++)
            if (i != 1 && i != 8)
                initial[0x10D8 + 64 * i + 1] = 2;
        weapons.Pool.ImportInitialState(initial);
        if (!shotFirst)
            Assert.True(weapons.Pool.TryAllocate(4200, out _));
        var shot = RabbitCompetitor(player, armor.Origin + (shotX, 4));
        Assert.True(weapons.TryReserveUntilDeath(shot, out var shotSlot));
        if (!shotFirst)
            weapons.Pool.Release(4200, armor.Origin);
        Assert.Equal(shotX == pilotX, shot.CanHit(first));
        BeginRabbitCompetition(player, armor, shot);
        armor.PostThink();

        Assert.True(weapons.Pool.TryGetOwnedSlot(armor.Index, out var fistSlot));
        Assert.Equal(shotFirst ? 0x1118 : 0x12D8, shotSlot.Address);
        Assert.Equal(shotFirst ? 0x12D8 : 0x1118, fistSlot.Address);
        Assert.Equal(0, weapons.Pool.FreeCount);
        Assert.Equal(health, first.Health.Floor());
        Assert.Equal(shotRoutine, shot.OriginalState.Routine);
        Assert.Equal(fistInhibit, weapons.Pool.ReadRetainedByte(armor.Index, 0x30));
    }

    [Theory]
    [InlineData(true, 43, 32)]
    [InlineData(false, 32, 43)]
    public void X2RabbitBusterCompetitionLeavesTheLosingWeaponForTheNextReceiver(
        bool shotFirst, int lowHealth, int highHealth)
    {
        var (player, armor) = BoardRabbit();
        var enemies = PrepareRabbitImpactSlots();
        var high = RabbitReceiver(enemies, armor, 25, reserve: false);
        var low = RabbitReceiver(enemies, armor, 25);
        Assert.True(enemies.TryReserveCameraActorUntilDeath(high, out _));
        var weapons = SnesObjectPoolController.X2PlayerWeapons(engine);
        if (!shotFirst)
            Assert.True(weapons.Pool.TryAllocate(4200, out _));
        var shot = RabbitCompetitor(player, low.Origin);
        Assert.True(weapons.TryReserveUntilDeath(shot, out _));
        if (!shotFirst)
            weapons.Pool.Release(4200, armor.Origin);

        BeginRabbitCompetition(player, armor, shot);
        low.ContactDamage = 4;
        armor.PostThink();

        Assert.Equal(lowHealth, low.Health.Floor());
        Assert.Equal(highHealth, high.Health.Floor());
        Assert.Equal(8, shot.OriginalState.Routine);
        Assert.Equal(1, weapons.Pool.ReadRetainedByte(armor.Index, 0x30));
        Assert.Equal(28, armor.Health.Floor());
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void X2RabbitBusterCompetitionPreservesOrdinaryTouchWithoutBothReservations(
        bool reserveShot, bool reserveReceiver)
    {
        var (player, armor) = BoardRabbit();
        var enemies = PrepareRabbitImpactSlots();
        var first = RabbitReceiver(enemies, armor, 25, reserveReceiver);
        var shot = RabbitCompetitor(player, first.Origin);
        if (reserveShot)
            Assert.True(SnesObjectPoolController.X2PlayerWeapons(engine).TryReserveUntilDeath(shot, out _));
        BeginRabbitCompetition(player, armor, shot);
        Assert.Equal(43, first.Health.Floor());
        Assert.Equal(8, shot.OriginalState.Routine);
        armor.PostThink();
    }
}
