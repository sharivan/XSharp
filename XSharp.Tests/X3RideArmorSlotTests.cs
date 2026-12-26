using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private void PrepareRideArmorSprites()
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", flags)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(SnesObjectPoolController), typeof(ChimeraRideArmor), typeof(X3KangarooDrill), typeof(X3RideArmorShot) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", flags)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        var sheet = new Sheet();
        foreach (var name in new[] { "Frog", "Hawk", "Chimera", "Kangaroo", "Head", "Shaft" })
        {
            var sequence = sheet.AddFrameSquence(name);
            for (int i = 0; i < 16; i++)
                sequence.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, i == 0);
        }
        names[nameof(X3KangarooDrill)] = names[nameof(X3RideArmorShot)] = names[nameof(ChimeraRideArmor)] = sheets.Count;
        sheets.Add(sheet);
    }

    [Theory]
    [InlineData(7, 2)]
    [InlineData(8, 1)]
    public void KangarooDrillRetiresShaftOneUpdateBeforeTheHead(int occupied, int available)
    {
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        engine.UseOriginalObjectSlots = true;
        var pool = engine.X3WeaponPool().Pool;
        var memory = new byte[8192];
        for (int i = 0; i < 9; i++)
        {
            int start = 0x10D8 + 64 * i;
            if (i < occupied) memory[start] = 1;
            memory[start + 4] = 64;
            memory[start + 7] = 128;
            memory[start + 0x20] = 0x0A;
            memory[start + 0x21] = 0xBB;
        }
        pool.ImportInitialState(memory);
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.Origin = (100.75, 100.25);
        armor.Direction = Direction.RIGHT;
        typeof(ChimeraRideArmor).GetField("rider", flags)!.SetValue(armor, engine.Entities.GetReferenceTo<Player>(pilot));
        typeof(ChimeraRideArmor).GetProperty(nameof(ChimeraRideArmor.Model))!.SetValue(armor, RideArmorModels.Kangaroo);
        X3KangarooDrill.TryLaunch(armor);
        var drill = Assert.Single(engine.Entities.OfType<X3KangarooDrill>());
        Assert.Equal(available - 1, engine.Entities.OfType<X3KangarooDrillShaft>().Count());
        drill.CreateResources();
        drill.NotifySpawn();
        drill.PostSpawn();
        Assert.Equal(0, pool.FreeCount);
        Assert.Equal(new Vector(152.25, 105.5), drill.Origin);
        Assert.Equal(42, drill.Hitbox.Width.Floor());
        var advance = typeof(X3KangarooDrill).GetMethod("Advance", flags)!;
        for (int age = 2; age <= 44; age++)
        {
            advance.Invoke(drill, null);
            Assert.Equal(age < 43 ? 0 : age == 43 ? available - 1 : available, pool.FreeCount);
        }
    }

    private ChimeraRideArmor PrepareDrillDispatch(bool support)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var pilot = PrepareFrostShield();
        PrepareRideArmorSprites();
        engine.UseOriginalObjectSlots = true;
        engine.Camera.LeftTop = Vector.NULL_VECTOR;
        var sequence = engine.GetSpriteSheetByName(nameof(ChimeraRideArmor)).GetFrameSequence("Kangaroo");
        for (int i = 16; i < 54; i++)
            sequence.AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
        using var source = GetType().Assembly.GetManifestResourceStream("Objects/X3/RideArmor.bin");
        typeof(BaseEngine).GetProperty("RideArmorScripts", flags)!.SetValue(engine, new RideArmorArt(source!).Scripts);
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Alive = true;
        armor.Direction = Direction.RIGHT;
        armor.Origin = (128, 159);
        armor.Health = 32;
        typeof(ChimeraRideArmor).GetField("rider", flags)!.SetValue(armor, engine.Entities.GetReferenceTo<Player>(pilot));
        typeof(ChimeraRideArmor).GetProperty(nameof(armor.Model))!.SetValue(armor, RideArmorModels.Kangaroo);
        armor.CreateResources();
        if (support) armor.ApplySolidContact(pilot, Direction.DOWN, 0, 0);
        return armor;
    }

    // $03:9E59 runs on the first dispatch of action $1A, one vehicle
    // visit after the charge gate selected it. Capacity can change in between.
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void KangarooFistSamplesCapacityOnceAndLeavesItsLastBoxForTheHead(bool fullAtSelection, bool full)
    {
        var armor = PrepareDrillDispatch(true);
        var pool = engine.X3WeaponPool().Pool;
        for (int i = 0; i < (fullAtSelection ? 9 : 8); i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        void Enter(ChimeraState state) => typeof(ChimeraRideArmor).GetMethod("Enter", flags)!.Invoke(armor, [state]);
        void Advance(int tick)
        {
            typeof(ChimeraRideArmor).GetField("ticks", flags)!.SetValue(armor, tick);
            typeof(ChimeraRideArmor).GetMethod("UpdatePunchSlot", flags)!.Invoke(armor, null);
        }

        Enter(ChimeraState.Drilling);
        Assert.False(armor.PunchActive);
        Assert.Equal(fullAtSelection ? 0 : 1, pool.FreeCount);
        if (fullAtSelection && !full) pool.Release(1008, Vector.NULL_VECTOR);
        if (!fullAtSelection && full) Assert.True(pool.TryAllocate(1008, out _));
        armor.ReadRiderInput(armor.Rider, Keys.SHOT, Keys.NONE);
        typeof(ChimeraRideArmor).GetMethod("OnThink", flags)!.Invoke(armor, null);
        Assert.Equal(0, pool.FreeCount);
        if (full)
        {
            X3KangarooDrill.TryLaunch(armor);
            Assert.Empty(engine.Entities.OfType<X3KangarooDrill>());
            pool.Release(1008, Vector.NULL_VECTOR);
        }
        Assert.Equal(!full, armor.PunchActive);
        Advance(2);
        Assert.Equal(!full, armor.PunchActive);
        if (!full) Assert.Equal(0xBB16, pool.ReadRetainedWord(armor.Index, 0x20));
        Enter(ChimeraState.DrillDash);
        Advance(1);
        Enter(ChimeraState.DrillRelease);
        Advance(6);
        Assert.Equal(!full, armor.PunchActive);
        Advance(7);
        Assert.False(armor.PunchActive);
        Assert.Equal(1, pool.FreeCount);
        X3KangarooDrill.TryLaunch(armor);
        var head = Assert.Single(engine.Entities.OfType<X3KangarooDrill>());
        Assert.Equal(full ? 0 : 0xBB0A, pool.ReadRetainedWord(head.Index, 0x20));
        Assert.Equal(full ? 0 : 42, head.Hitbox.Width.Floor());
        head.Kill();
        Assert.Equal(1, pool.FreeCount);
    }

    // Controlled substates from 0a765fea:tools/parity/test_x3_bank01_03_hud.py.
    // $03:9F1D skips motion but still tests charge during recoil or flooding.
    [Theory]
    [InlineData(false, false, true, true, true, ChimeraState.DrillDash, 4, 2, 4)]
    [InlineData(false, false, true, true, false, ChimeraState.Drilling, 4, 3, 4)]
    [InlineData(false, false, true, false, false, ChimeraState.DrillRelease, 4, 48, 6)]
    [InlineData(false, false, false, false, false, ChimeraState.Falling, 0, 3, 0)]
    [InlineData(true, false, false, true, false, ChimeraState.DrillDash, 0, 3, 1)]
    [InlineData(false, true, false, true, false, ChimeraState.DrillDash, 0, 3, 4)]
    [InlineData(false, true, false, false, false, ChimeraState.DrillRelease, 0, 48, 6)]
    public void KangarooDrillDashTestsReleaseAfterItsMotionGate(bool recoil, bool flooded, bool support,
        bool charged, bool right, ChimeraState expected, int dx, int timer, int storedSpeed)
    {
        var armor = PrepareDrillDispatch(support);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var type = typeof(ChimeraRideArmor);
        type.GetMethod("Enter", flags)!.Invoke(armor, [ChimeraState.DrillDash]);
        armor.Velocity = (4, 0);
        var countdown = type.GetField("dashRemaining", flags)!;
        countdown.SetValue(armor, 3);
        type.GetField("drillCharge", flags)!.SetValue(armor, charged ? 61 : 0);
        if (flooded)
        {
            var motion = (X3RideArmorMotion)type.GetField("motion", flags)!.GetValue(armor)!;
            Assert.True(motion.UpdateWater(RideArmorModels.Kangaroo, true, false));
        }
        if (recoil)
        {
            var contact = engine.Entities.Create<ChimeraRideArmor>().Target;
            contact.Alive = true;
            contact.Origin = (123, 160);
            contact.Hurt(armor, 1);
        }
        armor.ReadRiderInput(armor.Rider, (right ? Keys.RIGHT : Keys.NONE) | (charged ? Keys.SHOT : Keys.NONE), Keys.NONE);
        type.GetMethod("OnThink", flags)!.Invoke(armor, null);
        type.GetMethod("DoPhysics", flags)!.Invoke(armor, null);
        Assert.Equal(expected, armor.Phase);
        Assert.Equal(timer, (int)countdown.GetValue(armor)!);
        Assert.Equal(new Vector(128 + dx, 159), armor.Origin);
        Assert.Equal(new Vector(storedSpeed, 0), armor.Velocity);
        if (expected != ChimeraState.Falling)
            Assert.Equal(expected == ChimeraState.DrillRelease ? 22 : 25, armor.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(0xB7FB, 0, 4, 4)]
    [InlineData(0xB7FF, 0, 9, 9)]
    [InlineData(0xB80F, -15, 16, 9)]
    [InlineData(0xB867, 5, 20, 16)]
    [InlineData(0xB86B, -3, 13, 9)]
    [InlineData(0xBB1A, -2, 15, 18)]
    [InlineData(0xBB1E, 0, 8, 8)]
    [InlineData(0xBB98, 0, 16, 16)]
    [InlineData(0xBB9C, 0, 8, 9)]
    [InlineData(0xB800, 0, 0, 0)]
    [InlineData(0xB817, 13, 12, 10)]
    [InlineData(0xB81B, 10, 12, 10)]
    [InlineData(0xB81F, -11, 10, 14)]
    [InlineData(0xB823, -34, 15, 14)]
    [InlineData(0xB827, 10, 12, 10)]
    [InlineData(0xB82B, 7, 12, 10)]
    [InlineData(0xB82F, -16, 10, 14)]
    [InlineData(0xB833, -39, 15, 14)]
    [InlineData(0xB85F, 3, 16, 19)]
    [InlineData(0xB818, 0, 0, 0)]
    [InlineData(0xB93C, 0, 13, 15)]
    [InlineData(0xB940, 0, 18, 9)]
    [InlineData(0xB944, -2, 11, 20)]
    [InlineData(0xB948, -88, 8, 8)]
    [InlineData(0xB95C, -52, 11, 12)]
    [InlineData(0xB97C, 0, 9, 42)]
    [InlineData(0xB98C, -1, 0, 24)]
    [InlineData(0xB9D4, 8, 18, 30)]
    [InlineData(0xBA18, 0, 5, 5)]
    [InlineData(0xB9E0, 0, 8, 8)]
    [InlineData(0xB9E5, 0, 8, 8)]
    [InlineData(0xBA72, 0, 127, 95)]
    [InlineData(0xBA76, 0, 13, 15)]
    [InlineData(0xB980, 0, 0, 0)]
    [InlineData(0xB9E4, 0, 0, 0)]
    [InlineData(0xBA32, -5, 9, 7)]
    [InlineData(0xBAEE, 0, 4, 6)]
    [InlineData(0xBAF2, 0, 4, 6)]
    [InlineData(0xBAF6, -4, 4, 16)]
    [InlineData(0xBAFA, 0, 0, 0)]
    [InlineData(0xBAFE, 0, 4, 6)]
    [InlineData(0xBB02, 0, 4, 6)]
    [InlineData(0xB9EA, 0, 5, 7)]
    [InlineData(0xB9F4, -7, 14, 7)]
    [InlineData(0xB9FE, -13, 17, 9)]
    [InlineData(0xBA08, 0, 15, 9)]
    [InlineData(0xBA12, 0, 23, 14)]
    [InlineData(0xBACA, -3, 10, 17)]
    [InlineData(0xBACE, 0, 16, 24)]
    [InlineData(0xBAD8, 0, 11, 7)]
    [InlineData(0xBAEF, 0, 0, 0)]
    [InlineData(0xB9EB, 0, 0, 0)]
    public void KangarooDrillUsesRetainedWeaponBox(int address, int offset, int radiusX, int radiusY)
    {
        PrepareFrostShield();
        PrepareRideArmorSprites();
        engine.UseOriginalObjectSlots = true;
        var pool = engine.X3WeaponPool().Pool;
        Assert.True(pool.TryAllocate(1000, out _));
        pool.WriteRetainedWord(1000, 0x20, (ushort)address);
        pool.Release(1000, Vector.NULL_VECTOR);
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        X3KangarooDrill.TryLaunch(armor);
        var head = Assert.Single(engine.Entities.OfType<X3KangarooDrill>());
        head.Direction = Direction.LEFT;
        Assert.Equal(radiusX * 2, head.Hitbox.Width.Floor());
        Assert.Equal(radiusY * 2, head.Hitbox.Height.Floor());
        Assert.Equal(offset, (head.Hitbox.Center.X - head.Origin.X).Floor());
        head.Direction = Direction.RIGHT;
        Assert.Equal(-offset, (head.Hitbox.Center.X - head.Origin.X).Floor());
        head.Kill();
        Assert.Equal(9, pool.FreeCount);
    }

    [Fact]
    public void FrogUsesCrablasterSubmissionFromTheLastEnemyPass()
    {
        PrepareCrablasterHost();
        PrepareRideArmorSprites();
        var actor = SpawnCrablaster((256, 384));
        actor.SpawnOnCameraColumn = true;
        actor.CameraEventSlotAddress = 0xD18;
        actor.KillOnOffscreen = false;
        var shot = engine.Entities.Create<X3RideArmorShot>().Target;
        shot.Damage = 7;
        Vector? Scan() => shot.FindTarget();
        void Dispatch()
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }

        Assert.Null(Scan());
        Dispatch(); // $07:B6A1 initializes the actor without submitting it.
        Assert.Null(Scan());
        Dispatch();
        Assert.Equal(actor.Origin, Scan());
        engine.Camera.SetOrigin((640, 384), false);
        Assert.Equal(actor.Origin, Scan());
        Dispatch();
        Assert.Null(Scan());
        engine.Camera.SetOrigin((256, 384), false);
        Assert.Null(Scan());
        Dispatch();
        Assert.Equal(actor.Origin, Scan());
    }

    [Theory]
    [InlineData(RideArmorModels.Frog, false, false, 6)]
    [InlineData(RideArmorModels.Frog, false, true, 6)]
    [InlineData(RideArmorModels.Frog, true, false, 16)]
    [InlineData(RideArmorModels.Frog, true, true, 16)]
    [InlineData(RideArmorModels.Hawk, false, false, 9)]
    [InlineData(RideArmorModels.Hawk, false, true, 9)]
    [InlineData(RideArmorModels.Hawk, true, false, 16)]
    [InlineData(RideArmorModels.Hawk, true, true, 16)]
    public void RideArmorShotReachesTheEnemyWeaponPass(RideArmorModels model, bool alarm, bool dismount, int debit)
    {
        var pilot = alarm ? PrepareDrillReceiver(typeof(Trapper), Trapper.Data) : PrepareCrablasterHost();
        PrepareRideArmorSprites();
        engine.PlayerProfile = XSharp.Engine.Players.PlayerProfile.X3;
        Enemy actor = alarm ? SpawnSensor() : SpawnCrablaster((256, 384));

        Trapper SpawnSensor()
        {
            var sensor = engine.Entities.Create<Trapper>(new { Origin = new Vector(256, 384), DetectionRange = 0 }).Target;
            sensor.Spawn();
            sensor.CreateResources();
            sensor.NotifySpawn();
            sensor.PostSpawn();
            sensor.Health = 32; // Expose the full debit instead of clamping a five-HP kill.
            return sensor;
        }

        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        typeof(ChimeraRideArmor).GetField("rider", flags)!.SetValue(armor, engine.Entities.GetReferenceTo<Player>(pilot));
        typeof(ChimeraRideArmor).GetProperty(nameof(ChimeraRideArmor.Model))!.SetValue(armor, model);
        armor.Direction = Direction.RIGHT;
        bool hawk = model == RideArmorModels.Hawk;
        if (hawk)
        {
            // Suppress only the optional smoke companion.
            engine.UseOriginalObjectSlots = true;
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
        }
        armor.Origin = actor.Origin - (hawk ? new Vector(6, 2) : new Vector(2, -2));
        var shot = engine.Entities.Create<X3RideArmorShot>().Target;
        shot.Launch(armor, 1, engine.X3WeaponPool());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        if (dismount) armor.RiderDetached(pilot);
        Assert.True(shot.CanHit(actor));
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        Assert.Equal((alarm ? 32 : 12) - debit, actor.Health.Floor());
        if (alarm) Assert.True(actor.ReflectShots);
        Assert.True(actor.OwnsWeaponCollisionPass);
        Assert.Same(pilot, shot.Shooter);
        Assert.Same(armor, shot.Launcher);
        Assert.Equal(0, shot.Damage.Floor());
    }

    [Theory]
    [InlineData(7, 2)]
    [InlineData(8, 1)]
    [InlineData(9, 0)]
    public void RideArmorVolleySharesThePlayerWeaponPool(int occupied, int expected)
    {
        PrepareFrostShield();
        PrepareRideArmorSprites();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x10D8, 64, 9, OriginalGame.X3).Pool;
        var memory = new byte[8192];
        for (int i = 0; i < 9; i++)
        {
            int start = 0x10D8 + 64 * i;
            if (i < occupied) memory[start] = 1;
            memory[start + 4] = 64;
            memory[start + 7] = 128;
            memory[start + 0x3A] = 12;
        }
        pool.ImportInitialState(memory);
        var armor = engine.Entities.Create<ChimeraRideArmor>().Target;
        armor.Origin = (100.75, 100.5);
        armor.Direction = Direction.RIGHT;
        typeof(ChimeraRideArmor).GetProperty(nameof(ChimeraRideArmor.Model))!.SetValue(armor, RideArmorModels.Frog);
        Assert.True((bool)typeof(ChimeraRideArmor).GetMethod("FirePair", flags)!.Invoke(armor, null)!);
        var shots = engine.Entities.OfType<X3RideArmorShot>().ToArray();
        Assert.Equal(expected, shots.Length);
        Assert.Equal(0, pool.FreeCount);
        for (int i = 0; i < expected; i++)
        {
            var shot = shots[i];
            Assert.True(pool.TryGetOwnedSlot(shot.Index, out _));
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
            Assert.Equal(new Vector(i == 0 ? 102.25 : 128.25, 98.5), shot.Origin);
            Assert.Equal(12, pool.ReadRetainedByte(shot.Index, 0x3A));
            Assert.Equal(0xBBF2, pool.ReadRetainedWord(shot.Index, 0x20));
            shot.Kill();
        }
        Assert.Equal(expected, pool.FreeCount);
    }
}
