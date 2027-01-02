using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (PararoidS38Junk Chassis, PararoidS38Components Components) PreparePararoidPieces(bool draw = false)
    {
        Prepare(typeof(PararoidS38));
        PreparePararoidProjection();
        var body = engine.Entities.Create<PararoidS38>().Target;
        var chassis = engine.Entities.Create<PararoidS38Junk>().Target;
        chassis.Initialize(body, (100, 100));
        chassis.Spawn();
        if (draw)
            engine.CompleteGameplaySpawns();
        else
        {
            chassis.NotifySpawn();
            chassis.PostSpawn();
        }
        var components = engine.Entities.Create<PararoidS38Components>().Target;
        components.Initialize(chassis, (100, 100));
        components.Spawn();
        if (draw)
            engine.CompleteGameplaySpawns();
        else
        {
            components.NotifySpawn();
            components.PostSpawn();
        }
        components.Advance((100, 100), Direction.LEFT, 2);
        if (draw)
            engine.CompleteGameplaySpawns();
        else
            CompleteSpawns();
        return (chassis, components);
    }

    private void PreparePararoidProjection()
    {
        PrepareFacingSprite<PararoidS38Panel>(PararoidS38Panel.Sheet, "Original", 3);
        PrepareFacingSprite<PararoidS38Debris>(PararoidS38Debris.Sheet, "Original", 3);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(PararoidS38Junk), typeof(PararoidS38Components), typeof(PararoidS38Dust),
            typeof(PararoidS38Part), typeof(PararoidS38CenterVisual), typeof(PararoidS38Limb) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        foreach (var data in new[] { PararoidS38Part.Data, PararoidS38CenterVisual.Data })
        {
            var sheet = new MemorySheet();
            XSharp.Enemies.Common.EnemyDefinition.AddSequences(sheet, data);
            var sheets = Get<List<SpriteSheet>>("spriteSheets");
            Get<Dictionary<string, int>>("spriteSheetsByName")[data.Key] = sheets.Count;
            sheets.Add(sheet);
            Get<Dictionary<string, int>>("precachedPalettesByName")[data.Key] = 0;
        }
    }

    private (PararoidS38, X2ActorDispatcher) PreparePararoidEntry(bool limited, bool underground = false,
        bool usePlayerPhysics = false)
    {
        PrepareX2CameraPool(limited);
        var definition = Prepare(typeof(PararoidS38));
        int left = underground ? 3840 : 2816;
        int top = underground ? 1792 : 256;
        var package = X2EncounterTerrain("01", new Box(left, top, 256, 256));
        var placement = package.Entries["events/native.json"][underground ? 118 : 62];
        Assert.Equal(0x12, placement.GetProperty("id").GetInt32());
        var origin = new Vector(placement.GetProperty("x").GetInt32(), placement.GetProperty("y").GetInt32());
        var actor = engine.Entities.Create<PararoidS38>(
            definition.PlacementParameters(placement.GetProperty("subtype").GetUInt16(), origin)).Target;
        if (usePlayerPhysics)
            FallAtX2Encounter(NewX2EncounterPlayer(), (left + 74, top + 175), Direction.RIGHT);
        else
            Target().Origin = (left + 74, top + 176);
        engine.Camera.LeftTop = (left, top);
        Set("cameraConstraints", new List<Vector>());
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(PararoidS38Arena), typeof(PararoidS38Assembly),
            typeof(PararoidS38SecondEncounter), typeof(PararoidS38Armor) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        PreparePararoidProjection();
        actor.Spawn();
        engine.CompleteGameplaySpawns();
        return (actor, X2EnemyFactories.EnsureDispatcher(engine));
    }

    [Fact]
    public void PararoidS38DestructionDoesNotHideTheCenterWhileTheChassisIsFighting()
    {
        var (chassis, components) = PreparePararoidPieces();
        PrepareEnemyExplosion();
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(PararoidS38Armor).AssemblyQualifiedName!] =
            new(typeof(PararoidS38Armor)) { Called = true };
        var armor = engine.Entities.Create<PararoidS38Armor>().Target;
        armor.Initialize(chassis.Body.Target);
        armor.Spawn();
        CompleteSpawns();
        var center = Assert.Single(engine.Entities.OfType<PararoidS38CenterVisual>());
        Assert.True(center.Visible);
        Assert.Equal(30, armor.Health.Floor());
        armor.Health = 0;
        Assert.False(armor.Detached);
        Assert.False(armor.CheckTouchingEntities);
        components.Advance((120, 104), Direction.RIGHT, 2);
        Assert.True(center.Visible);
        Assert.Equal(new Vector(120, 104), center.Origin);
    }

    [Fact]
    public void PararoidS38WaitReleasesTheBodyWhileTheCenterAndFeetRemain()
    {
        PrepareEventSpawning();
        var (chassis, components) = PreparePararoidPieces();
        PrepareEnemyExplosion();
        var body = chassis.Body.Target;
        body.Invincible = true;
        body.Health = 36;
        foreach (var type in new[] { typeof(PararoidS38Armor), typeof(PararoidS38Free) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        var armor = engine.Entities.Create<PararoidS38Armor>().Target;
        armor.Initialize(body);
        armor.Spawn();
        CompleteSpawns();
        var motion = chassis.Motion;
        void Step(byte tick)
        {
            motion.Advance(0, 0, tick, () => 823, _ => XSharp.Engine.Collision.CollisionData.NONE,
                () => throw new InvalidOperationException("Unexpected fire on the wait path."));
            components.Advance(motion.Origin, motion.Facing, (byte) motion.Pose, tick);
        }
        for (int i = 0; i < 400 && !motion.Fighting; i++)
            Step((byte) i);
        Assert.True(motion.Fighting);
        Step(190);
        Assert.Equal(14, motion.NativeAction);
        Step(191);
        armor.Health = 0;
        armor.Advance();
        Assert.False(motion.Dismantling);
        var frame = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int visit = 1; visit <= 132; visit++)
        {
            frame.SetValue(engine, engine.FrameCounter + 1);
            armor.Advance();
            Step(unchecked((byte) (191 + visit)));
            Assert.Equal(visit >= 132, armor.Detached);
            Assert.Equal(visit < 132, body.Invincible);
            Assert.True(Assert.Single(engine.Entities.OfType<PararoidS38CenterVisual>()).Visible);
        }
        Assert.NotNull(body.Free);
        Assert.False(chassis.MarkedToRemove);
        Assert.True(body.Armor!.Detached);
        Assert.All(engine.Entities.OfType<PararoidS38Part>(), part => Assert.True(part.MarkedToRemove));
        var feet = Assert.Single(engine.Entities.OfType<PararoidS38Limb>().Where(part => !part.MarkedToRemove));
        Assert.Equal(10, feet.Motion.Subtype);
        Assert.Equal(12, feet.Motion.State);
        Assert.Equal(motion.Origin.RoundToFloor(), feet.Origin);
        Assert.Equal(feet.Origin, Assert.Single(engine.Entities.OfType<PararoidS38CenterVisual>()).Origin);
        Assert.Equal(36, body.Health.Floor());
        var burner = new X2SpeedBurnerWeapon();
        Assert.Equal(25, body.ResolvePersistentWeaponDamage(burner, burner.BaseDamage).Floor());
    }

    [Theory]
    [InlineData(Direction.LEFT)]
    [InlineData(Direction.RIGHT)]
    public void PararoidS38UpperGuardFollowsThePreviousPositionWhileFeetFollowTheChassis(Direction facing)
    {
        var (_, components) = PreparePararoidPieces();
        var limbs = engine.Entities.OfType<PararoidS38Limb>().OrderBy(p => p.Motion.Subtype).ToArray();
        Assert.Equal(new byte[] { 0, 6, 8, 10 }, limbs.Select(x => x.Motion.Subtype));
        var upper = limbs[0];
        var feet = limbs[^1];
        Assert.Equal((0, 15), (upper.CurrentAnimation.CurrentFrame, feet.CurrentAnimation.CurrentFrame));
        for (int turn = 1; turn <= 5; turn++)
        {
            components.Advance((100 + turn * 4, 100 - turn), facing, 2);
            Assert.Equal(new Vector(96 + turn * 4, 101 - turn), upper.Origin);
            Assert.Equal(new Vector(100 + turn * 4, 100 - turn), feet.Origin);
            foreach (var limb in limbs)
            {
                Assert.Equal(facing, limb.Direction);
                Assert.True(limb.Alive && limb.Visible);
                Assert.Equal(2, limb.ContactDamage);
                Assert.Equal(limb == upper || limb == feet, limb.ReflectShots);
            }
            int sign = facing == Direction.RIGHT ? 1 : -1;
            Assert.Equal(upper.Origin + (5 * sign, -28), upper.Hitbox.Center);
            Assert.Equal(feet.Origin + (-5 * sign, 25), feet.Hitbox.Center);
            Assert.Equal((32, 16), (upper.Hitbox.Width.Floor(), upper.Hitbox.Height.Floor()));
            Assert.Equal((18, 28), (feet.Hitbox.Width.Floor(), feet.Hitbox.Height.Floor()));
        }
        // Chassis action 6 posts a selector on one turn. It runs on the next.
        components.Advance((120, 95), facing, 6);
        Assert.Equal(15, feet.CurrentAnimation.CurrentFrame);
        components.Advance((120, 95), facing, 6);
        Assert.Equal(39, feet.CurrentAnimation.CurrentFrame);
        components.Advance((120, 95), facing, 8);
        components.Advance((120, 95), facing, 8);
        Assert.Equal(39, feet.CurrentAnimation.CurrentFrame);
        components.Advance((120, 95), facing, 10);
        components.Advance((120, 95), facing, 10);
        Assert.Equal(15, feet.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void PararoidS38RemovalRetiresTheEntireChassisEvenAfterTheComponentPass(bool releaseFirst)
    {
        var (chassis, components) = PreparePararoidPieces();
        var body = chassis.Body.Target;
        var children = engine.Entities.Where(actor =>
            actor is PararoidS38Part or PararoidS38Limb or PararoidS38CenterVisual).ToArray();
        Assert.Equal(7, children.Length);
        components.PreThink();
        components.DoFrame();
        Assert.False(components.MarkedToRemove);

        // The factory can release the chassis after the component pass, before
        // the next OnThink. A late update must also tolerate an invalidated owner.
        if (!releaseFirst) chassis.Kill();
        engine.Entities.Remove(chassis);
        Assert.Null(components.Chassis.Target);
        if (releaseFirst)
        {
            components.PreThink();
            components.DoFrame();
        }
        Assert.True(components.MarkedToRemove);
        Assert.All(children, child => Assert.True(child.MarkedToRemove));
        Assert.False(body.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, 2976, 352, 0, 512, 2806, 256, PararoidS38Entrance.Assembly)]
    [InlineData(1, 4000, 1888, 2816, 256, 3830, 1792, PararoidS38Entrance.Underground)]
    public void PararoidS38SmokeEntersThePlacementColumnBeforePositioningTheCamera(
        int source, int eventX, int eventY, int startX, int startY,
        int targetX, int targetY, PararoidS38Entrance entrance)
    {
        PrepareX2CameraPool(false);
        Set("partition", new Partition<Entity>(new Box(0, 0, 8192, 4096), 16, 32));
        Prepare(typeof(PararoidS38));
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x12, engine,
            (ushort) source, (eventX, eventY), out var actor));
        var body = Assert.IsType<PararoidS38>(actor);
        Assert.Equal(entrance, body.Entrance);
        Assert.True(body.MatchesEncounterPlacement);
        Assert.True(body.SpawnOnCameraColumn);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());

        void Scan(int left, int top)
        {
            // Camera.Origin is the midpoint of the camera's square tracking area.
            engine.Camera.SetOrigin(left + 128, top + 128, false);
            Assert.Equal(new Vector(left, top), engine.Camera.LeftTop);
            scanner.OnCameraUpdated();
        }

        Scan(startX, startY);
        // The previous direct teleport skips the interior column. Waiting
        // at the target cannot expose the missing record.
        for (int i = 0; i < 20; i++)
            Scan(targetX, targetY);
        Assert.False(body.Spawning);
        Assert.False(body.Alive);

        Scan(startX, startY);
        int crossing = (eventX & ~31) - engine.Camera.Width.Floor();
        Scan(crossing - 1, targetY);
        Assert.False(body.Spawning);
        Scan(crossing, targetY);
        Assert.True(body.Spawning);
        Scan(targetX, targetY);
        Assert.True(body.Spawning);
        Assert.Equal(new Vector(eventX, eventY), body.Origin);
    }

    [Fact]
    public void PararoidS38BreaksOnlyTheCentralTubeAtTheEndOfTheCrackAnimation()
    {
        var (actor, _) = PreparePararoidEntry(false);
        var opening = Assert.IsType<PararoidS38Assembly>(actor.Assembly).Opening;
        var layout = engine.World.ForegroundLayout;
        void Check(bool broken)
        {
            int[] intact = [243, 19, 20, 246, 243, 21, 22, 246];
            for (int i = 0; i < intact.Length; i++)
            {
                int id = broken ? 0x17 + i : intact[i];
                Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", id),
                    layout.GetMapFrom((2912 + (i % 4) * 16, 336 + (i / 4) * 16)));
            }
            // Preserve the two smaller tubes, including their different rows.
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 257), layout.GetMapFrom((2880, 336)));
            Assert.Same(engine.ResolveLevelMap("ForegroundTilemap", 257), layout.GetMapFrom((2976, 352)));
        }
        void Advance()
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            engine.CompleteGameplaySpawns();
        }
        Check(false);
        for (int visit = 0; visit < 250 && opening.Phase != PararoidS38OpeningPhase.Rising; visit++)
        {
            Check(false);
            Advance();
        }
        Assert.Equal(PararoidS38OpeningPhase.Rising, opening.Phase);
        Check(true);
        for (int i = 0; i < 120 && opening.Phase != PararoidS38OpeningPhase.Handoff; i++) Advance();
        Assert.Equal(PararoidS38OpeningPhase.Handoff, opening.Phase);
        Assert.False(engine.Player.InputLocked);
        Check(true);
        var edits = layout.CaptureMapChanges();
        layout.ResetMapChanges();
        Check(false);
        layout.RestoreMapChanges(edits);
        Check(true);
    }
}
