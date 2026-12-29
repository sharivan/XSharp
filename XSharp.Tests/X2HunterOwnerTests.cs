using System.Reflection;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using Enemy = XSharp.Engine.Entities.Enemies.Enemy;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Hunter = XSharp.Engine.Games.X2Hunter;
using Room = XSharp.Bosses.X2.X2HunterSelection.Phase;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private readonly List<int> hunterTransfers = [];

    private sealed class HunterHit : Weapon, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X2;
        public byte NativeWeaponIndex { get; set; }
        public bool UsesOriginalWeaponDamage => true;
        public void Bind(Player player) => Shooter = player;
        public bool WasReflected { get; private set; }
        public override void Reflect()
        {
            WasReflected = true;
            Damage = 0;
        }
        protected override void OnHit(Enemy enemy, FixedSingle damage) => Damage = 0;
        protected override Box GetHitbox() => new(-4, -4, 8, 8);
    }

    private (X2HunterEncounter Actor, CampaignContext Campaign, Boss Previous) PrepareHunterVisit(
        Hunter requested, bool limited, int occupied = 0, bool first = true)
    {
        PrepareX2EncounterPlayer();
        PrepareEventSpawning();
        PrepareEnemyExplosion();
        Set("cameraConstraints", new List<Vector>());
        Set("freezingSpriteExceptions", new EntitySet<Sprite>());
        PrepareFacingSprite<BossHealthHUD>("HP", "Boss", 1);
        PrepareFortressArt(false);
        // Keep the fixture HP sheet and generic weapon audio out of the
        // dependency walk when the hunter companions load.
        foreach (var fixture in new[] { typeof(Weapon), typeof(HealthHUD), typeof(BossHealthHUD) })
        {
            Get<HashSet<Type>>("preparedEntityAssets").Add(fixture);
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[fixture.AssemblyQualifiedName!] =
                new PrecacheAction(fixture) { Called = true };
        }
        var level = new LevelDefinition("hunter", () => Stream.Null);
        var manager = new CampaignGameManager("hunter", [level], level.Id) { SourceGame = OriginalGame.X2 };
        byte state = first ? (byte)1 : (byte)0x21;
        manager.Context.X2HunterRooms = requested switch
        {
            Hunter.Agile => new(state, 0, 0),
            Hunter.Serges => new(0, state, 0),
            _ => new(0, 0, state)
        };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        Assert.True(X2HunterRoomData.TryRead(1, out var data));
        var bounds = new Box(data.Camera.X, data.Camera.Y, 256, 224);
        var levelData = X2EncounterTerrain("01", bounds);
        engine.UseOriginalObjectSlots = limited;
        engine.CameraConstraintsBox = bounds;
        engine.Camera.LeftTop = bounds.LeftTop;
        var player = NewX2EncounterPlayer();
        player.Origin = bounds.LeftTop + new Vector(48, 164);
        player.Health = 32;
        player.NoClip = player.Invincible = player.InputLocked = false;
        engine.Content.RegisterModule(new X2BossesModule());
        engine.CallPrecacheAction<X2HunterEncounter>();
        var previous = engine.Entities.Create<Violen>().Target;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.Boss))!.SetValue(engine, previous);
        var marker = levelData.Entries["events/native.json"].EnumerateArray().Single(e =>
            e.GetProperty("type").GetInt32() == 3 && e.GetProperty("id").GetInt32() == 0x36);
        var origin = new Vector(marker.GetProperty("x").GetInt32(), marker.GetProperty("y").GetInt32());
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x36, engine, 0, origin, out var actor));
        var encounter = Assert.IsType<X2HunterEncounter>(actor);
        Assert.False(encounter.Alive || encounter.Spawning);
        if (occupied > 0)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0D18, 64, 15).Pool;
            for (int i = 0; i < occupied; i++) Assert.True(pool.TryAllocate(9000 + i, out _));
        }
        engine.X2ObjectGraphicsRequested += (_, selector) => hunterTransfers.Add(selector);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.True(encounter.Alive);
        Assert.Same(previous, engine.Boss);
        return (encounter, manager.Context, previous);
    }

    private void VisitHunterRoom(int count = 1)
    {
        for (int t = 0; t < count; t++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
            foreach (var actor in engine.Entities.OfType<Sprite>().Where(s => s.Alive && !s.MarkedToRemove &&
                s is X2HunterEncounter or AgileAfterimage or AgileBlade or Serges or SergesEscort or
                    SergesProjectile or Violen or ViolenEffect or ViolenVolley).OrderBy(s => s.ControllerPriority).ToArray())
            {
                if (engine.FreezingSprites && actor is not (X2HunterEncounter or Violen or Serges)) continue;
                actor.PreThink();
                actor.DoFrame();
                actor.PostThink();
            }
            foreach (var retired in engine.Entities.Where(e => e.MarkedToRemove).ToArray()) FinishRemoval(retired);
            engine.CompleteGameplaySpawns();
        }
    }

    [Theory]
    [InlineData(Hunter.Agile, true)]
    [InlineData(Hunter.Serges, true)]
    [InlineData(Hunter.Violen, true)]
    [InlineData(Hunter.Agile, false)]
    [InlineData(Hunter.Serges, false)]
    [InlineData(Hunter.Violen, false)]
    public void X2HunterAdmissionUsesTheOriginalPlacementThenReleasesControlAtFullHealth(Hunter hunter, bool limited)
    {
        if (!X2HunterScene.Available && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        using var graphics = new StageGraphics(engine);
        var (room, campaign, previous) = PrepareHunterVisit(hunter, limited);
        Assert.True(X2HunterRoomData.TryRead(1, out var data));
        VisitHunterRoom();
        Assert.True(engine.BossIntroducing && engine.BossBattle && room.ControlsPlayer(engine.Player));
        Assert.Same(room, engine.Boss);
        Assert.Equal(data.ObjectBase + (int)hunter, Assert.Single(hunterTransfers));
        Assert.False(previous.Alive || previous.Spawning || room.Visible);
        Assert.Equal(Room.Loading, room.Selection.State);
        Assert.Equal(limited ? 0x0D18 : 0, (int)room.NativeSlot);
        VisitHunterRoom();
        Assert.Equal(hunter, room.Selection.Body);
        Assert.Equal(hunter == Hunter.Agile ? Room.Agile : Room.Delegated, room.Selection.State);
        Assert.Equal(limited && hunter != Hunter.Agile ? 0x0D58 : 0, (int)room.Selection.ChildAddress);
        VisitHunterRoom(2);
        var body = room.Delegate ?? room;
        Assert.True(body.Alive && body.Visible);
        Assert.False(body.HealthHUD.Visible);
        switch (hunter)
        {
            case Hunter.Agile:
                Assert.Null(room.Delegate);
                Assert.Equal(new[] { 2, 1 }, engine.Entities.OfType<AgileAfterimage>().Select(e => e.Role));
                break;
            case Hunter.Serges:
                Assert.IsType<Serges>(body);
                Assert.Equal(new[] { 2, 4 }, engine.Entities.OfType<SergesEscort>().Select(e => e.Role));
                break;
            case Hunter.Violen:
                Assert.True(Assert.IsType<Violen>(body).Control.Roaming);
                Assert.Equal(7, engine.Entities.OfType<ViolenEffect>().Count(e => e.IsLink));
                break;
        }
        Assert.Equal(1, campaign.X2HunterRooms[hunter]);
        for (int i = 0; i < 230 && engine.BossIntroducing; i++) VisitHunterRoom();
        Assert.False(engine.BossIntroducing || room.ControlsPlayer(engine.Player));
        Assert.Equal(0x21, campaign.X2HunterRooms[hunter]);
        Assert.Equal(32, body.Health.Floor());
        Assert.True(body.HealthHUD.Visible && engine.BossBattle);
        Assert.Same(room, engine.Boss);
        Assert.Single(hunterTransfers);
        Assert.Empty(engine.Entities.OfType<AgileAfterimage>().Where(e => e.Alive));
    }

    [Fact]
    public void X2HunterRoomRepeatsAllocationWithoutRepostingTheTransfer()
    {
        if (!X2HunterScene.Available && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        using var graphics = new StageGraphics(engine);
        var (room, campaign, _) = PrepareHunterVisit(Hunter.Serges, true, occupied: 14);
        VisitHunterRoom(4);
        Assert.Equal(Room.Loading, room.Selection.State);
        Assert.Empty(engine.Entities.OfType<Serges>().Where(e => e.Alive));
        Assert.Single(hunterTransfers);
        campaign.X2HunterRooms = new(1, 0, 0);
        VisitHunterRoom(2);
        Assert.Equal(Hunter.Agile, room.Selection.Body);
        Assert.True(room.Visible && room.ControlsPlayer(engine.Player));
        Assert.Empty(engine.Entities.OfType<AgileAfterimage>().Where(e => e.Alive));
        Assert.Single(hunterTransfers);
    }

    private HunterHit NewHunterHit()
    {
        var type = typeof(HunterHit);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var shot = engine.Entities.Create<HunterHit>().Target;
        shot.Bind(engine.Player);
        shot.Alive = true;
        shot.Damage = 1;
        return shot;
    }

    [Theory]
    [InlineData(Hunter.Agile)]
    [InlineData(Hunter.Serges)]
    public void X2HunterVisitsOneEligibleWeaponAndClosesWhenXDies(Hunter hunter)
    {
        if (!X2HunterScene.Available && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        using var graphics = new StageGraphics(engine);
        var (room, _, _) = PrepareHunterVisit(hunter, true, first: false);
        VisitHunterRoom();
        for (int i = 0; i < 230 && engine.BossIntroducing; i++) VisitHunterRoom();
        Assert.False(engine.BossIntroducing);
        var body = room.Delegate ?? room;
        VisitHunterRoom();

        var one = NewHunterHit();
        var two = NewHunterHit();
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x10D8, 64, 9, OriginalGame.X2).Pool;
        Assert.True(slots.TryAllocate(two.Index, out var first));
        Assert.True(slots.TryAllocate(one.Index, out var second));
        Assert.True(first.Address < second.Address);
        one.Origin = two.Origin = body.Origin;
        one.NativeWeaponIndex = 4;
        VisitHunterRoom();
        Assert.Equal(0, two.Damage.Floor());
        Assert.Equal(1, one.Damage.Floor());
        Assert.Equal(31, body.Health.Floor());

        engine.Player.Health = 0;
        one.Origin = body.Origin;
        VisitHunterRoom();
        Assert.Equal(1, one.Damage.Floor());
        Assert.Equal(31, body.Health.Floor());
    }

    [Theory]
    [InlineData(true, 59)]
    [InlineData(false, 59)]
    [InlineData(true, 55)]
    [InlineData(false, 55)]
    [InlineData(true, 0)]
    [InlineData(false, 0)]
    public void X2SergesShieldControlsTheNextBodyScan(bool limited, int remaining)
    {
        if (!X2HunterScene.Available && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        using var graphics = new StageGraphics(engine);
        var (room, _, _) = PrepareHunterVisit(Hunter.Serges, limited, first: false);
        VisitHunterRoom();
        for (int i = 0; i < 230 && engine.BossIntroducing; i++) VisitHunterRoom();
        Assert.False(engine.BossIntroducing);
        var body = Assert.IsType<Serges>(room.Delegate);
        engine.Player.PushKeys(Keys.SHOT);
        VisitHunterRoom();
        engine.Player.PushKeys(Keys.NONE);
        for (int i = 0; i < 10 && body.Control.Armed == 0; i++) VisitHunterRoom();
        Assert.Equal(59, body.Control.Armed);
        VisitHunterRoom(59 - remaining);
        Assert.Equal(remaining, body.Control.Armed);
        var shield = Assert.Single(engine.Entities.OfType<SergesEscort>().Where(actor => actor.Role == 4));
        bool primed = remaining != 59 || shield.Visible;
        var shot = NewHunterHit();
        shot.Origin = body.Origin;
        VisitHunterRoom();
        Assert.Equal(remaining > 0 && primed, shot.WasReflected);
        Assert.Equal(primed ? 0 : 1, shot.Damage.Floor());
        Assert.Equal(remaining > 0 ? 32 : 31, body.Health.Floor());
        Assert.Equal(body.Control.Health, body.Health.Floor());
    }

    [Theory]
    [InlineData(Hunter.Agile)]
    [InlineData(Hunter.Serges)]
    [InlineData(Hunter.Violen)]
    public void X2HunterRoomRestoresTheFinalBossAndAwardsOnlyItsOwnPart(Hunter hunter)
    {
        if (!X2HunterScene.Available && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        using var graphics = new StageGraphics(engine);
        var (room, campaign, previous) = PrepareHunterVisit(hunter, true, first: false);
        int old = engine.ObjectTile;
        VisitHunterRoom();
        for (int i = 0; i < 230 && engine.BossIntroducing; i++) VisitHunterRoom();
        Assert.False(engine.BossIntroducing);
        var body = room.Delegate ?? room;
        VisitHunterRoom();
        var shot = NewHunterHit();
        void EnterWeapon(byte column)
        {
            shot.Damage = 1;
            shot.Origin = body.Origin;
            shot.NativeWeaponIndex = column;
            VisitHunterRoom();
            Assert.Equal(0, shot.Damage.Floor());
        }
        EnterWeapon(0);
        Assert.Equal(31, body.Health.Floor());
        EnterWeapon(0);
        Assert.Equal(31, body.Health.Floor());
        for (int i = 1; i <= 4; i++)
        {
            EnterWeapon(4);
            Assert.Equal(System.Math.Max(0, 31 - i * 8), body.Health.Floor());
            Assert.Equal(body.Health.Floor(), body switch
            {
                Violen violen => violen.Control.Health,
                Serges serges => serges.Control.Health,
                _ => room.Agile.Health
            });
        }
        shot.Alive = false;
        VisitHunterRoom();
        Assert.True(engine.FreezingSprites);
        Assert.True(room.ControlsPlayer(engine.Player));
        Assert.Equal(default, room.AdvancePlayerControl(engine.Player).Motion);
        Assert.Same(room, engine.Boss);
        var settled = (LadderGapPhysicsTests.Probe)engine.Player;
        settled.Velocity = Vector.NULL_VECTOR;
        settled.ConfirmFloorContact();
        for (int y = 144; y < 216 && !settled.Landed; y++)
            settled.Origin = engine.Camera.LeftTop + new Vector(48, y);
        Assert.True(settled.Landed);
        for (int i = 0; i < 500 && engine.BossBattle; i++) VisitHunterRoom();
        Assert.False(engine.BossBattle || engine.FreezingSprites || room.ControlsPlayer(engine.Player),
            $"Room {room.Selection.State}, frozen {engine.FreezingSprites}");
        Assert.Equal(0x41, campaign.X2HunterRooms[hunter]);
        Assert.Equal(X2HunterRooms.Part(hunter), campaign.ZeroParts);
        Assert.Same(previous, engine.Boss);
        Assert.False(previous.Alive || previous.Spawning);
        Assert.Equal(2, hunterTransfers.Count);
        Assert.Equal(old, hunterTransfers[1]);
        foreach (var cell in X2HunterScene.Exit(1))
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", cell.Map), engine.World.ForegroundLayout.GetMapFrom(cell.Position));
        VisitHunterRoom();
        Assert.False(room.Alive);
        Assert.Same(previous, engine.Boss);
    }

    [Fact]
    public void X2HunterFirstMeetingKeepsTheSeenBitWhenTheScenePoolIsFull()
    {
        if (!X2HunterScene.Available && !File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2"))) return;
        using var graphics = new StageGraphics(engine);
        var (room, campaign, _) = PrepareHunterVisit(Hunter.Agile, true);
        PrepareFortressText();
        X2CapsuleDialoguePresentation.AddHunterMessages(X2CapsuleDialoguePresentation.Get(engine));
        Assert.True(X2CapsuleDialogueHUD.HasPreparedMessage(engine, 0x1A));
        var small = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        for (int i = 0; i < 40; i++) Assert.True(small.TryAllocate(5000 + i, out _));
        for (int i = 0; i < 100 && campaign.X2HunterRooms.Agile == 1; i++) VisitHunterRoom();
        Assert.Equal(0x21, campaign.X2HunterRooms.Agile);
        Assert.Equal(AgileControl.Phase.OpeningText, room.Agile.State);
        small.Release(5012, default);
        VisitHunterRoom();
        Assert.Equal(AgileControl.Phase.Opening, room.Agile.State);
        Assert.False(engine.Entities.OfType<X2CapsuleDialogueHUD>().Any(h => h.Alive || h.Spawning));
        Assert.Equal(1, small.FreeCount);
    }
}
