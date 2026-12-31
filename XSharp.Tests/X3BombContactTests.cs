using System.Reflection;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareBombForContact(bool standing, Direction direction = Direction.LEFT)
    {
        var player = PrepareX3ContactPlayer(standing);
        player.Direction = direction;
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!;
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        var names = Field<Dictionary<string, int>>("spriteSheetsByName");
        var actions = Field<Dictionary<string, PrecacheAction>>("precacheActions");
        Field<Dictionary<string, int>>("precachedSoundsByName")["Enemy Die (1)"] = 0;
        foreach (var type in new[] { typeof(X3ParasiticBombWeapon), typeof(X3WeaponImpact), typeof(X3SmallExplosionEffect), typeof(EarthCommander),
                     typeof(EarthCommanderRotor), typeof(EarthCommanderArc), typeof(EarthCommanderFragment) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var sheet = new Sheet();
        var sequence = sheet.AddFrameSquence("Original");
        for (int i = 0; i < 49; i++) sequence.AddFrame(new Box(0, 0, 32, 32), Box.EMPTY_BOX, 1, i == 0);
        names[BaseEngine.BombSheet] = sheets.Count;
        sheets.Add(sheet);
        var effects = new Sheet();
        effects.AddFrameSquence("Impact").AddFrame(new Box(0, 0, 12, 12), Box.EMPTY_BOX, 1, false);
        names[BaseEngine.X3WeaponEffects] = sheets.Count;
        sheets.Add(effects);
        var group = new Sheet();
        XSharp.Enemies.Common.EnemyDefinition.AddSequences(group, EarthCommander.Data);
        names[EarthCommander.Data.Key] = sheets.Count;
        sheets.Add(group);
        using var stream = typeof(LadderGapPhysicsTests).Assembly.GetManifestResourceStream(BaseEngine.BombResource)!;
        BaseEngine.ReadWeaponPoses(stream, 49);
        var data = new byte[496];
        stream.ReadExactly(data);
        Set("bombProgram", data);
        var fire = typeof(BaseEngine).GetMethod("FireBomb", flags)!.CreateDelegate<Func<Player, bool, bool>>(engine);
        const string id = BaseEngine.ParasiticBombWeaponId;
        engine.RegisterSpecialWeapon(new(id, "Parasitic Bomb", 7168, 256)
            { SourceGame = OriginalGame.X3, ChargeGame = OriginalGame.X3, ChargedShotCost = 0 },
            new(p => fire(p, false)) { ChargedFire = p => fire(p, true), ShotCost = (_, charged) => charged ? 0 : 256 });
        Assert.True(engine.TryUnlockWeapon(id));
        Assert.True(engine.TrySelectWeapon(id));
        return player;
    }

    private X3ParasiticBombWeapon FireBombForContact(Direction direction = Direction.LEFT)
    {
        var player = PrepareBombForContact(false, direction);
        Assert.True(engine.TryFireSelectedWeapon(player, false));
        var bomb = Assert.Single(engine.Entities.OfType<X3ParasiticBombWeapon>());
        bomb.CreateResources();
        bomb.NotifySpawn();
        bomb.PostSpawn();
        Assert.True(engine.X3WeaponPool().Pool.TryGetOwnedSlot(bomb.Index, out _));
        return bomb;
    }

    [Theory]
    [InlineData(12, 12, 10, 12)]
    [InlineData(2, 12, 0, 10)]
    [InlineData(12, 2, 10, 2)]
    [InlineData(2, 2, 0, 0)]
    public void ParasiticBombSpendsItsOrdinaryHitOnTheFirstSurvivor(int hp, int other, int left, int right)
    {
        var bomb = FireBombForContact();
        var a = SpawnCrablaster(bomb.Origin);
        var b = SpawnCrablaster(bomb.Origin);
        a.Health = hp;
        b.Health = other;
        AdvanceDepartureParts(bomb);
        Assert.Same(bomb, CheckWeaponContact(a));
        Assert.Same(hp == 2 ? bomb : null, CheckWeaponContact(b));
        Assert.Equal(left, a.Health.Floor());
        Assert.Equal(right, b.Health.Floor());
        Assert.False(bomb.MarkedToRemove);
        for (int t = 3; t <= 4; t++)
        {
            AdvanceDepartureParts(bomb);
            Assert.False(bomb.MarkedToRemove);
        }
        AdvanceDepartureParts(bomb);
        Assert.True(bomb.MarkedToRemove);
    }

    // $02:E32B still scans the embedded rock. A blocked bomb consumes
    // its hit before the next enemy, both in flight and while carrying.
    [Theory]
    [InlineData(2, 8, 26)]
    [InlineData(5, 30, 26)]
    [InlineData(32, 30, 32)]
    public void ParasiticBombStopsAtTheEmbeddedRockBeforeASecondBody(int age, int column, int width)
    {
        var bomb = FireBombForContact();
        if (age == 2)
            AdvanceDepartureParts(bomb);
        else
        {
            var body = PlaceBombReceiver(-14, -4);
            for (int t = 2; t <= 4; t++) AdvanceBombReceivers(bomb, body);
            for (int t = 5; t <= age; t++) AdvanceDepartureParts(bomb);
            Assert.NotNull(bomb.Captive);
        }

        var rock = PlaceBombGuard(bomb.Origin);
        var other = SpawnCrablaster(bomb.Origin);
        Assert.Equal(column, bomb.NativeWeaponIndex);
        Assert.Equal(width, bomb.Hitbox.Width.Floor());
        Assert.True(bomb.CanHit(rock));
        Assert.True(bomb.CanHit(other));
        rock.PreThink();
        rock.DoFrame();
        rock.PostThink();

        Assert.Equal(32, rock.Health.Floor());
        Assert.False(rock.IsParasitized);
        Assert.False(bomb.CanHit(other));
        Assert.Null(CheckWeaponContact(other));
        Assert.Equal(12, other.Health.Floor());
        for (int i = 0; i < 2; i++)
        {
            AdvanceDepartureParts(bomb);
            Assert.False(bomb.Visible);
            Assert.False(bomb.MarkedToRemove);
            Assert.False(bomb.CanHit(other));
        }
        AdvanceDepartureParts(bomb);
        Assert.True(bomb.MarkedToRemove);
    }

    private RollingRock PlaceBombGuard(Vector origin)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        T Field<T>(string name) => (T)typeof(BaseEngine).GetField(name, flags)!.GetValue(engine)!;
        var type = typeof(RollingRock);
        Field<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new(type) { Called = true };
        var sheets = Field<List<SpriteSheet>>("spriteSheets");
        const string key = nameof(GansekiCarrierRock);
        Field<Dictionary<string, int>>("spriteSheetsByName")[key] = sheets.Count;
        Field<Dictionary<string, int>>("precachedPalettesByName")[key] = 0;
        var sheet = new Sheet();
        sheet.AddFrameSquence("Rock").AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX);
        sheets.Add(sheet);
        var rock = engine.Entities.Create<RollingRock>(new { Origin = origin, Release = RockRelease.Drop }).Target;
        rock.Spawn();
        rock.NotifySpawn();
        rock.PostSpawn();
        return rock;
    }

    [Fact]
    public void ParasiticBombCanStillHitDuringTheFirstUnlinkedExplosion()
    {
        var bomb = FireBombForContact();
        var first = SpawnCrablaster(bomb.Origin);
        first.Health = 2;
        AdvanceDepartureParts(bomb);
        Assert.Same(bomb, CheckWeaponContact(first));
        AdvanceDepartureParts(bomb);
        var next = SpawnCrablaster(bomb.Origin);
        next.Health = 12;
        Assert.Same(bomb, CheckWeaponContact(next));
        Assert.Equal(10, next.Health.Floor());
        Assert.False(bomb.CanHit(next));
    }

    [Theory]
    [InlineData(Direction.LEFT, -1)]
    [InlineData(Direction.RIGHT, 1)]
    public void ParasiticBombReflectionSkipsOneMoveAndKeepsBothVelocityComponents(Direction facing, int sign)
    {
        var bomb = FireBombForContact(facing);
        var p = engine.Player.Origin;
        var velocity = bomb.Velocity;
        AdvanceDepartureParts(bomb);
        Assert.Equal(p + (17 * sign, -4), bomb.PixelOrigin);
        bomb.Reflect();
        Assert.Equal(velocity, bomb.Velocity);
        Assert.True(bomb.Damage == 0);
        AdvanceDepartureParts(bomb);
        Assert.Equal(p + (17 * sign, -4), bomb.PixelOrigin);
        AdvanceDepartureParts(bomb);
        Assert.Equal(p + (20 * sign, -4), bomb.PixelOrigin);
        Assert.True(bomb.Damage == 0);
    }

    private EarthCommander PlaceBombReceiver(int x, int y)
    {
        var body = engine.Entities.Create<EarthCommander>(new
        {
            Origin = engine.Player.Origin + (x, y),
            SpawnOnCameraColumn = true
        }).Target;
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(body));
        body.Spawn();
        return body;
    }

    private void AdvanceBombReceivers(X3ParasiticBombWeapon bomb, params EarthCommander[] bodies)
    {
        // CompleteGameplaySpawns drains children created by OnSpawn
        // before the first actor visit. Keep activation separate from the
        // rotor-first collision pass, including on the admission visit.
        static void Admit(Enemy target)
        {
            if (!target.Spawning || target.Alive) return;
            target.CreateResources();
            target.NotifySpawn();
            target.PostSpawn();
        }
        void Visit(Enemy target)
        {
            if (target.MarkedToRemove || !engine.CanUpdateGameplayEntity(target)) return;
            target.SmallHealthDropOdd = target.SmallAmmoDropOdd = target.BigHealthDropOdd =
                target.BigAmmoDropOdd = target.LifeUpDropOdd = 0;
            target.NothingDropOdd = 1;
            target.PreThink();
            target.DoFrame();
            target.PostThink();
        }
        foreach (var body in bodies) Admit(body);
        var rotors = engine.Entities.OfType<EarthCommanderRotor>().OrderBy(r => r.CameraEventSlotAddress).ToArray();
        foreach (var rotor in rotors) Admit(rotor);
        AdvanceDepartureParts(bomb);
        foreach (var rotor in rotors) Visit(rotor);
        foreach (var body in bodies) Visit(body);
    }

    [Fact]
    public void ParasiticBombSeesTheBodyOneVisitBeforeItsRotor()
    {
        var bomb = FireBombForContact();
        var body = PlaceBombReceiver(-14, -4);
        var origin = bomb.PixelOrigin;
        for (int t = 2; t <= 4; t++)
        {
            AdvanceBombReceivers(bomb, body);
            var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
            Assert.True(rotor.Alive);
            Assert.Equal(t >= 3, body.Submitted);
            Assert.Equal(t >= 4, rotor.Submitted);
            Assert.Equal(origin + (0, 2 - t), body.PixelOrigin);
            Assert.Equal(body.PixelOrigin, rotor.PixelOrigin);
            Assert.Equal(5, body.Health.Floor());
            if (t >= 3) Assert.Equal(12, rotor.Health.Floor());
        }
        Assert.Same(body, bomb.Captive);
    }

    [Theory]
    [InlineData(-14, 4, true)]
    [InlineData(-55, 7, false)]
    public void ParasiticBombCapturesEitherPartAndHitsTheOtherBeforeWrapping(int x, int hit, bool bodyFirst)
    {
        var bomb = FireBombForContact();
        var body = PlaceBombReceiver(x, -4);
        for (int t = 2; t <= hit; t++) AdvanceBombReceivers(bomb, body);
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        Enemy captive = bodyFirst ? body : rotor;
        Enemy other = bodyFirst ? rotor : body;
        Assert.Same(captive, bomb.Captive);
        Assert.True(captive.IsParasitized);
        Assert.Equal(5, body.Health.Floor());
        Assert.Equal(12, rotor.Health.Floor());
        Assert.Equal(8, bomb.NativeWeaponIndex);
        Assert.Equal(engine.Player.Origin + (-14 - 3 * (hit - 1), -4), bomb.PixelOrigin);
        var point = captive.PixelOrigin;
        int damage = 0;
        other.TakeDamageEvent += (_, source, amount) =>
        {
            Assert.Same(bomb, source);
            damage += amount.Floor();
        };
        AdvanceBombReceivers(bomb, body);
        Assert.Equal(30, bomb.NativeWeaponIndex);
        Assert.Equal(point, bomb.PixelOrigin);
        Assert.Equal(15, damage);
        Assert.True(bomb.Damage > 0);
        Assert.Equal(0, other.Health.Floor());
        Assert.Equal(bodyFirst ? 5 : 12, captive.Health.Floor());
        for (int t = hit + 2; t <= 11; t++)
        {
            AdvanceBombReceivers(bomb, body);
            Assert.Equal(t >= hit + 4, bomb.MarkedToRemove);
            Assert.Equal(t >= 10, body.MarkedToRemove);
            Assert.Equal(t >= (bodyFirst ? 7 : 10), rotor.MarkedToRemove);
            if (bodyFirst && t == 8)
            {
                Assert.Equal(5, body.Health.Floor());
                Assert.False(body.IsParasitized);
            }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ParasiticBombFollowsTheLastCaptorAndHitsBothRotors(bool reverse)
    {
        var bomb = FireBombForContact();
        var a = reverse ? PlaceBombReceiver(-13, -5) : PlaceBombReceiver(-14, -4);
        var b = reverse ? PlaceBombReceiver(-14, -4) : PlaceBombReceiver(-13, -5);
        for (int t = 2; t <= 4; t++) AdvanceBombReceivers(bomb, a, b);
        Assert.True(a.IsParasitized && b.IsParasitized);
        Assert.Same(b, bomb.Captive);
        Assert.NotEqual(a.PixelOrigin, b.PixelOrigin);
        var last = b.PixelOrigin;
        AdvanceBombReceivers(bomb, a, b);
        Assert.Equal(last, bomb.PixelOrigin);
        Assert.Equal(last, a.PixelOrigin);
        Assert.Equal(last, b.PixelOrigin);
        var rotors = engine.Entities.OfType<EarthCommanderRotor>().ToArray();
        Assert.Equal(2, rotors.Length);
        Assert.All(rotors, rotor => Assert.True(rotor.Health == 0));
        Assert.Equal(5, a.Health.Floor());
        Assert.Equal(5, b.Health.Floor());
    }

    [Fact]
    public void ParasiticBombChangesItsWeaponColumnBeforeExpandingItsBox()
    {
        var bomb = FireBombForContact();
        var body = PlaceBombReceiver(-14, -4);
        for (int t = 2; t <= 4; t++) AdvanceBombReceivers(bomb, body);
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        var slots = engine.X3WeaponPool().Pool;
        for (int t = 5; t <= 32; t++)
        {
            AdvanceDepartureParts(bomb);
            Assert.Equal(30, bomb.NativeWeaponIndex);
            Assert.True(bomb.CanHit(rotor));
            Assert.Equal(t == 32 ? 32 : 26, bomb.Hitbox.Width.Floor());
            Assert.Equal(t == 32 ? 0xB92F : 0xB925, slots.ReadRetainedWord(bomb.Index, 0x20));
        }
    }
}

[Collection("Engine singleton")]
public sealed class X3BombAdmissionStageTests
{
    [MacRoomFact]
    public void ParasiticBombHitsTheRotorImmediatelyAfterTheBodyCapturesIt()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        X3MacStageTests.Arrival(stage);
        var game = stage.Game;
        game.Player.Invincible = true;
        for (int i = 0; i < 10; i++) stage.Tick();
        game.Player.Direction = Direction.LEFT;
        Assert.True(game.TryUnlockWeapon(BaseEngine.ParasiticBombWeaponId));
        Assert.True(game.TrySelectWeapon(BaseEngine.ParasiticBombWeaponId));
        stage.Tick(Keys.SHOT);
        var bomb = Assert.Single(game.Entities.OfType<X3ParasiticBombWeapon>());
        var origin = bomb.PixelOrigin;
        Assert.Equal(game.Player.PixelOrigin + (-14, -4), origin);

        // Inject the camera event at the same relative position as the
        // CPU control. The stage owns both spawn and collision sweeps.
        var body = game.Entities.Create<EarthCommander>(new
        {
            Origin = origin,
            SpawnOnCameraColumn = true
        }).Target;
        Assert.True(CameraEventSpawner.TryReserveX3Enemy(body));
        body.Spawn();
        for (int t = 2; t <= 4; t++)
        {
            stage.Tick();
            var part = Assert.Single(game.Entities.OfType<EarthCommanderRotor>());
            Assert.Equal(t >= 3, body.Submitted);
            Assert.Equal(t >= 4, part.Submitted);
            Assert.Equal(origin + (0, 2 - t), part.PixelOrigin);
            Assert.Equal(t == 4, body.IsParasitized);
        }
        var rotor = Assert.Single(game.Entities.OfType<EarthCommanderRotor>());
        Assert.Same(body, bomb.Captive);
        Assert.Equal(12, rotor.Health.Floor());
        int damage = 0;
        rotor.TakeDamageEvent += (_, source, amount) =>
        {
            Assert.Same(bomb, source);
            damage += amount.Floor();
        };
        stage.Tick();
        Assert.Equal(30, bomb.NativeWeaponIndex);
        Assert.Equal(15, damage);
        Assert.Equal(0, rotor.Health.Floor());
        Assert.Equal(5, body.Health.Floor());
        for (int t = 6; t <= 10; t++)
        {
            stage.Tick();
            Assert.Equal(t < 7, rotor.Alive);
            Assert.Equal(t < 10, body.Alive);
        }
    }
}
