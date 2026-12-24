using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private T[] StartDepartureParts<T>(Probe player, int count) where T : Weapon
    {
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var parts = engine.ActivePlayerWeapons(player).OfType<T>().OrderBy(part => part.Index).ToArray();
        Assert.Equal(count, parts.Length);
        foreach (var part in parts)
        {
            part.CreateResources();
            part.NotifySpawn();
            part.PostSpawn();
            Assert.True(engine.X3WeaponPool().Pool.TryGetOwnedSlot(part.Index, out _));
        }
        return parts;
    }

    // The leader updates before its links, all on the same gameplay tick.
    private void AdvanceDepartureParts(params Weapon[] parts)
    {
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        foreach (var part in parts)
        {
            if (part.MarkedToRemove) continue;
            part.PreThink();
            part.DoFrame();
            part.PostThink();
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void X3DepartureCancelsOnlyUnreleasedGravityWell(bool victory, bool released)
        => CheckGravityWellRelease(released, player => player.StartTeleporting(victory));

    private void CheckGravityWellRelease(bool released, Action<Probe> interrupt)
    {
        var player = PrepareX3Teleport(1);
        Assert.False(player.Landed);
        const string id = BaseEngine.GravityWellWeaponId;
        engine.RegisterSpecialWeapon(new(id, "Gravity Well", 7168, 256)
            { SourceGame = OriginalGame.X3, ChargeGame = OriginalGame.X3, ChargedShotCost = 256 },
            new(p => engine.FireGravityWell(p, false)) { ChargedFire = p => engine.FireGravityWell(p, true) });
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySelectWeapon(id));
        var shot = Assert.Single(StartDepartureParts<X3GravityWellWeapon>(player, 1));
        var pool = engine.X3WeaponPool().Pool;
        for (int i = 0; i < (released ? 25 : 24); i++) AdvanceSpecialSlot(shot);
        Assert.Equal(!released, engine.HasPlayerFiringPoseSource(player));
        Assert.Equal(released, shot.Visible);
        Assert.Equal(released ? 2 : 0, shot.Phase);
        var origin = shot.Origin;

        interrupt(player);
        AdvanceSpecialSlot(shot);
        Assert.False(engine.HasPlayerFiringPoseSource(player));
        Assert.Equal(released, shot.Visible);
        Assert.True(pool.TryGetOwnedSlot(shot.Index, out _));
        Assert.Equal(7168 - 256, engine.GetWeaponEnergy(id));
        if (released)
        {
            Assert.True(shot.Origin.Y < origin.Y);
            for (int i = 0; i < 60 && !shot.FieldActive; i++) AdvanceSpecialSlot(shot);
            Assert.True(shot.FieldActive);
            Assert.True(pool.TryGetOwnedSlot(shot.Index, out _));
        }
        else
        {
            // Routine 10 retains its record for one update without launching the orb.
            Assert.Equal(0, shot.Phase);
            Assert.Equal(origin, shot.Origin);
            AdvanceSpecialSlot(shot);
            Assert.True(shot.MarkedToRemove);
            Assert.False(pool.TryGetOwnedSlot(shot.Index, out _));
            Assert.Equal(1, pool.FreeCount);
        }
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(false, 83)]
    [InlineData(true, 83)]
    [InlineData(false, 84)]
    [InlineData(true, 84)]
    public void X3DepartureEndsTriadCastButPreservesReleasedGroundArcs(bool victory, int ticks)
        => CheckTriadRelease(ticks, player =>
        {
            player.StartTeleporting(victory);
            player.Tick(Keys.NONE);
        });

    private void CheckTriadRelease(int ticks, Action<Probe> interrupt)
    {
        var player = PrepareX3Teleport(3);
        RegisterTriadForSlotTests();
        bool airborne = ticks == 1;
        if (!airborne)
        {
            engine.Camera.LeftTop = (0, 128);
            player = StandingPlayer(PlayerPhysicsProfile.MegaManX3);
            Set("player", engine.Entities.GetReferenceTo<Player>(player));
            player.PushKeys(Keys.NONE);
            player.PushKeys(Keys.NONE);
            player.Tick(Keys.NONE, true);
        }
        Assert.Equal(!airborne, player.Landed);
        var parts = StartDepartureParts<X3TriadThunderWeapon>(player, 3);
        var field = parts[0];
        var arcs = parts[1..];
        var pool = engine.X3WeaponPool().Pool;
        var energy = engine.GetWeaponEnergy(BaseEngine.TriadThunderWeaponId);
        for (int i = 0; i < ticks; i++) AdvanceDepartureParts(parts);
        Assert.True(field.Casting);
        Assert.NotNull(player.TriadCastImage);
        Assert.Equal(airborne, field.WaitingForFloor);
        // Tick 24 arms the field for the next update. Only tick 84 detaches the arcs.
        Assert.Equal(ticks > 24, field.Damage > 0);
        bool released = ticks == 84;
        Assert.All(arcs, arc => Assert.Equal(released, arc.Visible));

        interrupt(player);
        AdvanceDepartureParts(parts);
        Assert.Null(player.TriadCastImage);
        Assert.False(field.Casting);
        Assert.False(field.WaitingForFloor);
        Assert.Equal(0, field.Damage);
        Assert.All(arcs, arc => Assert.Equal(released, arc.Visible));
        Assert.Equal(0, pool.FreeCount);

        AdvanceDepartureParts(parts);
        Assert.True(field.MarkedToRemove);
        Assert.False(pool.TryGetOwnedSlot(field.Index, out _));
        Assert.Equal(released ? 1 : 3, pool.FreeCount);
        Assert.Equal(energy, engine.GetWeaponEnergy(BaseEngine.TriadThunderWeaponId));
        foreach (var arc in arcs)
        {
            Assert.Equal(released, pool.TryGetOwnedSlot(arc.Index, out _));
            Assert.Equal(released, arc.Visible);
            Assert.Equal(!released, arc.MarkedToRemove);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3DepartureReleasesSpinningBladeAndRetiresOnlyItsLinks(bool victory)
        => CheckBladeRelease(player => player.StartTeleporting(victory));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SpinningBladeControlTransferRetiresLinksAndReleasesDisc(bool boardVehicle)
        => CheckBladeRelease(player => TransferWeaponControl(player, boardVehicle));

    private void CheckBladeRelease(Action<Probe> interrupt)
    {
        var player = PrepareX3Teleport(3);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 74; i++) sequence.AddFrame(new Box(0, 0, 32, 32), Box.EMPTY_BOX, 1, i == 0);
        names[BaseEngine.SpinningBladeSheet] = sheets.Count;
        sheets.Add(sheet);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        var type = typeof(X3SpinningBladeWeapon);
        actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var fire = typeof(BaseEngine).GetMethod("FireSpinningBlade", flags)!.CreateDelegate<Func<Player, bool, bool>>(engine);
        const string id = BaseEngine.SpinningBladeWeaponId;
        engine.RegisterSpecialWeapon(new(id, "Spinning Blade", 7168, 256)
            { SourceGame = OriginalGame.X3, ChargeGame = OriginalGame.X3, ChargedShotCost = 768 },
            new(p => fire(p, false)) { ChargedFire = p => fire(p, true) });
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySelectWeapon(id));
        var parts = StartDepartureParts<X3SpinningBladeWeapon>(player, 3);
        var disc = parts[0];
        var pool = engine.X3WeaponPool().Pool;
        Assert.Equal(BladePart.Disc, disc.Part);
        for (int i = 0; i < 3; i++) AdvanceDepartureParts(parts);
        Assert.True(engine.HasPlayerFiringPoseSource(player));
        Assert.All(parts, part => Assert.True(part.Visible));

        interrupt(player);
        AdvanceDepartureParts(parts);
        Assert.False(engine.HasPlayerFiringPoseSource(player));
        Assert.All(parts[1..], link => Assert.True(link.MarkedToRemove));
        Assert.True(pool.TryGetOwnedSlot(disc.Index, out _));
        Assert.Equal(2, pool.FreeCount);
        var released = disc.Origin;
        var velocity = disc.Velocity;
        Assert.NotEqual(Vector.NULL_VECTOR, velocity);
        AdvanceSpecialSlot(disc);
        Assert.Equal(released + velocity, disc.Origin);
        for (int i = 0; i < 48 && !disc.MarkedToRemove; i++) AdvanceSpecialSlot(disc);
        Assert.True(disc.MarkedToRemove);
        Assert.Equal(3, pool.FreeCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3DepartureStopsTornadoFangThroughInputLockBeforeItsNextDebit(bool victory)
    {
        engine.GetSpriteSheetByName("X").AddFrameSquence(victory ? "Victory" : "PreTeleporting")
            .AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, 4);
        var player = PrepareX3WeaponLaunch(BaseEngine.TornadoFangWeaponId);
        player.PushKeys(Keys.SHOT);
        var drill = Assert.Single(StartDepartureParts<X3TornadoFangWeapon>(player, 1));
        var pool = engine.X3WeaponPool().Pool;
        for (int i = 0; i < 62; i++) AdvanceSpecialSlot(drill);
        Assert.Equal(63, drill.ChargedState.Age);
        Assert.NotNull(engine.ActiveTornadoFangPose(player));
        int energy = engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId);

        player.StartTeleporting(victory);
        Assert.True(player.InputLocked);
        Assert.Null(engine.ActiveTornadoFangPose(player));
        AdvanceSpecialSlot(drill);
        Assert.False(drill.ChargedState.Alive);
        Assert.Equal(energy, engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId));
        Assert.True(pool.TryGetOwnedSlot(drill.Index, out _));
        AdvanceSpecialSlot(drill);
        Assert.True(drill.MarkedToRemove);
        Assert.False(pool.TryGetOwnedSlot(drill.Index, out _));
    }
}
