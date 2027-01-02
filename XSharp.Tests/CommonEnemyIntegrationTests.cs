using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public partial class CommonEnemyIntegrationTests : IDisposable
{
    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;
    public static IEnumerable<object[]> Actors => XSharp.Enemies.X1.X1EnemyRoster.Definitions.Concat(XSharp.Enemies.X1.X1EnemyRoster.Variants)
        .Concat(XSharp.Enemies.X2.X2EnemyRoster.Definitions).Concat(XSharp.Enemies.X3.X3EnemyRoster.Definitions).Concat(XSharp.Enemies.X3.X3EnemyRoster.Variants)
        .Select(d => new object[] { d.ActorType });
    public CommonEnemyIntegrationTests()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, new EntityFactory());
        typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, new RNG(1));
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(4, 4));
        Set("precachedPalettesByName", new Dictionary<string, int>());
        Set("precachedPalettes", new List<Palette> { null! });
        Set("spriteSheetsByName", new Dictionary<string, int>());
        Set("spriteSheets", new List<SpriteSheet>());
        Set("spawnedEntities", new EntitySet<Entity>());
        Set("removedEntities", new EntitySet<Entity>());
        Set("partition", new Partition<Entity>(new Box(0, 0, 1024, 1024), 4, 4));
        var actions = new Dictionary<string, PrecacheAction>();
        foreach (Type type in Actors.Select(a => (Type) a[0]).Append(typeof(Camera)).Append(typeof(EnemyShot)).Append(typeof(Player)).Append(typeof(ExplosionEffect))
            .Append(typeof(XSharp.Engine.Entities.Enemies.Enemy)))
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        Set("precacheActions", actions);
        Camera camera = engine.Entities.Create<Camera>(new
        {
            Width = (FixedSingle) 256,
            Height = (FixedSingle) 224
        });
        Set("camera", engine.Entities.GetReferenceTo(camera));
    }
    private void Set(string name, object value)
    {
        typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);
    }

    private T Get<T>(string name)
    {
        return (T) typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
    }

    private EnemyDefinition Prepare(Type actorType)
    {
        var definition = (EnemyDefinition) actorType.GetProperty("Data")!.GetValue(null)!;
        // Simulate the engine's discovered child actions without a graphics host.
        // Actors sharing a sheet still need the owning definition prepared below.
        var prepared = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (Type child in EntityAssetDependencies.For(actorType))
            if (child.Assembly == actorType.Assembly)
                prepared.TryAdd(child.AssemblyQualifiedName!, new(child) { Called = true });
        if (actorType == typeof(XSharp.Enemies.X3.SnowRider) || actorType == typeof(XSharp.Enemies.X3.NotorBanger) ||
            actorType == typeof(XSharp.Enemies.X3.WalkBlaster) || actorType == typeof(XSharp.Enemies.X3.WildTank) ||
            actorType == typeof(XSharp.Enemies.X3.Atareeter) ||
            actorType == typeof(XSharp.Enemies.X3.Helit) || typeof(XSharp.Enemies.X3.HeadGunnerBase).IsAssignableFrom(actorType))
            PrepareFacingSprite<XSharp.Enemies.X3.X3MovementTrail>("X Effects", "WallSlideEffect", 23);
        if (actorType == typeof(XSharp.Enemies.X2.RideroidG))
            PrepareRabbitSprites();
        if (actorType == typeof(XSharp.Enemies.X3.Hangerter) &&
            !prepared.ContainsKey(typeof(XSharp.Engine.Entities.Objects.ChimeraRideArmor).AssemblyQualifiedName!))
            PrepareRideArmor();
        if (actorType == typeof(XSharp.Enemies.X3.MineTortoise))
            PrepareFacingSprite<XSharp.Enemies.X3.MineTortoiseBubble>("X3 Frost Bubble", "Original", 40);
        if (actorType == typeof(XSharp.Enemies.X3.GansekiCarrier))
            Prepare(typeof(XSharp.Enemies.X3.GansekiMine));
        if (actorType == typeof(XSharp.Enemies.X2.SkyFarmer))
            Prepare(typeof(XSharp.Enemies.X2.WeatherSeed));
        if (actorType == typeof(XSharp.Enemies.X2.WeatherSeed))
        {
            Prepare(typeof(XSharp.Enemies.X2.Sabottein));
            Prepare(typeof(XSharp.Enemies.X2.Rightod));
        }
        if (actorType == typeof(XSharp.Enemies.X2.CrashRoader))
        {
            PrepareSlidameDestruction();
            PrepareCannonDriverAmbient();
        }
        if (actorType == typeof(XSharp.Enemies.X1.SlideCannon))
            Prepare(typeof(XSharp.Enemies.X1.SlideCannonBase));
        if (actorType == typeof(XSharp.Enemies.X1.Gulpfer)) PrepareGulpferBubble();
        if (actorType == typeof(XSharp.Enemies.X1.SkyClaw)) PrepareSkyClawEffects();
        if (actorType == typeof(XSharp.Enemies.X1.Missile))
        {
            var shake=actorType.Assembly.GetType("XSharp.Enemies.X1.MissileTremor")!;
            Get<Dictionary<string,PrecacheAction>>("precacheActions")[shake.AssemblyQualifiedName!] = new(shake) {Called=true};
        }
        if (actorType == typeof(XSharp.Enemies.X1.LiftCannon))
        {
            foreach (var type in new[] { typeof(XSharp.Enemies.X1.LiftCannonGun), typeof(XSharp.Enemies.X1.LiftCannonColumn), typeof(XSharp.Enemies.X1.LiftCannonShot), typeof(XSharp.Enemies.X1.LiftCannonSmoke) })
                Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
            var liftSheets=Get<List<SpriteSheet>>("spriteSheets");var liftNames=Get<Dictionary<string,int>>("spriteSheetsByName");
            if(!liftNames.ContainsKey("TombotDust"))
            {
                var dust=new MemorySheet();var frames=dust.AddFrameSquence("Expand");
                for(int i=0;i<6;i++)frames.AddFrame(new Box(0,0,8,8),new Box(-4,-4,8,8));
                liftNames["TombotDust"]=liftSheets.Count;liftSheets.Add(dust);
            }
        }
        if (actorType == typeof(XSharp.Enemies.X1.Hotarion))
            foreach (var type in new[] { typeof(XSharp.Enemies.X1.HotarionTrail), typeof(XSharp.Enemies.X1.HotarionLightMask) })
                Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        if (actorType == typeof(XSharp.Enemies.X1.Flamer))
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(XSharp.Enemies.X1.FlamerFlame).AssemblyQualifiedName!] =
                new PrecacheAction(typeof(XSharp.Enemies.X1.FlamerFlame)) { Called = true };
        if (actorType == typeof(XSharp.Enemies.X1.DeathRogumerCannon))
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(XSharp.Enemies.X1.DeathRogumerCannonShot).AssemblyQualifiedName!] =
                new PrecacheAction(typeof(XSharp.Enemies.X1.DeathRogumerCannonShot)) { Called = true };
        if (actorType == typeof(XSharp.Enemies.X1.RoadAttacker))
        {
            foreach (var type in new[] { typeof(XSharp.Enemies.X1.RoadAttackerShot), typeof(XSharp.Enemies.X1.RoadAttackerClamp) })
            {
                Prepare(type);
                Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
            }
        }
        if (actorType == typeof(XSharp.Enemies.X1.Crusher))
        {
            var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
            foreach (var type in new[] { typeof(XSharp.Enemies.X1.CrusherHead), typeof(XSharp.Enemies.X1.CrusherChain), typeof(XSharp.Enemies.X1.CrusherBurst),
                typeof(XSharp.Enemies.X1.CrusherDebris) })
                actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        }
        if (actorType == typeof(XSharp.Enemies.X2.DiskBoy08))
        {
            var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
            foreach (var type in new[]{typeof(XSharp.Enemies.X2.DiskBoyControl),typeof(XSharp.Enemies.X2.DiskBoyShield),
                typeof(XSharp.Enemies.X2.DiskBoyProjectile),typeof(XSharp.Enemies.X2.DiskBoyFragment)})
                actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
            PrepareSlidameDestruction();
            Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
            Get<Dictionary<string, int>>("precachedSoundsByName")["Enemy Helmet Hit"] = 0;
        }
        if (actorType == typeof(XSharp.Enemies.X2.HangedReploid))
        {
            var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
            actions[typeof(XSharp.Enemies.X2.HangedReploidProjectile).AssemblyQualifiedName!] =
                new PrecacheAction(typeof(XSharp.Enemies.X2.HangedReploidProjectile)) { Called = true };
            PrepareSlidameDestruction();
        }
        if (actorType == typeof(XSharp.Enemies.X2.GarakutaRobot))
        {
            var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
            foreach (var type in new[] { typeof(XSharp.Enemies.X2.GarakutaRobotControl), typeof(XSharp.Enemies.X2.GarakutaPiece) })
                actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
            PrepareSlidameDestruction();
        }
        if (actorType == typeof(XSharp.Enemies.X2.SeaCanthller))
        {
            var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
            foreach (var type in new[] { typeof(XSharp.Enemies.X2.SeaCanthllerPart),
                         typeof(XSharp.Enemies.X2.SeaCanthllerEncounter), typeof(XSharp.Enemies.X2.SeaCanthllerProjectile),
                         typeof(XSharp.Enemies.X2.SeaCanthllerSearchlight),
                         typeof(XSharp.Enemies.X2.X2ActorDispatcher) })
                actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        }
        var names = Get<Dictionary<string, int>>("spriteSheetsByName");
        if (!names.ContainsKey(definition.Key))
        {
            var sheet = new MemorySheet();
            EnemyDefinition.AddSequences(sheet, definition);
            var sheets = Get<List<SpriteSheet>>("spriteSheets");
            names[definition.Key] = sheets.Count;
            sheets.Add(sheet);
            Get<Dictionary<string, int>>("precachedPalettesByName")[definition.Key] = 0;
        }
        return definition;
    }
    private ContentEnemy Spawn(Type type)
    {
        if (type == typeof(XSharp.Enemies.X1.MetalWing))
            PrepareMetalWingRider();
        if (type == typeof(XSharp.Enemies.X1.Amenhopper) && engine.Player == null)
            Target(); // Its native initialization already samples the player.
        if (typeof(XSharp.Enemies.X1.ArmorSoldier).IsAssignableFrom(type) &&
            !Get<Dictionary<string, int>>("spriteSheetsByName").ContainsKey(XSharp.Objects.X1.RideArmor.Data.Key))
            PrepareArmorContent();
        if (type == typeof(XSharp.Enemies.X1.DodgeBlaster) || type == typeof(XSharp.Enemies.X2.BariteLaser))
        {
            // Native initialization rejects a placement without an attachment
            // wall. General lifecycle/combat cases need that valid terrain.
            Floor();
            for (int y = 0; y < 192; y += 16)
                engine.World.ForegroundLayout.AddMap((128, y), CollisionData.SOLID);
        }
        var enemy = (ContentEnemy) engine.Entities.Create(type, new
        {
            Origin = new Vector(100, 100)
        }).Target;
        enemy.Spawn();
        enemy.CreateResources();
        enemy.NotifySpawn();
        enemy.PostSpawn();
        return enemy;
    }
    [Theory, MemberData(nameof(Actors))]
    public void ReviewedEnemyNamedSnapshotRestoresSpawnedControlAndPose(Type type)
    {
        PrepareFamily(type, []);
        PrepareEnemyExplosion();
        Floor();
        var actor = Spawn(type);
        actor.KillOnOffscreen = false;
        CompleteSpawns();
        for (int tick = 0; tick < 8; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            CompleteSpawns();
        }

        var index = actor.Index;
        var expectedName = actor.CurrentAnimationName;
        int expectedIndex = actor.CurrentAnimationIndex;
        Assert.Equal(actor.CurrentAnimation.Name, expectedName);
        Assert.Equal(actor.CurrentAnimation.Index, expectedIndex);
        var expected = (actor.ControllerAge, actor.Origin, actor.Velocity, actor.Direction,
            actor.Health, actor.ContactDamage, actor.Visible, actor.CurrentAnimation.CurrentFrame);
        var expectedTypes = engine.Entities.OfType<XSharp.Engine.Entities.Entity>().Select(entity => (entity.Index, entity.GetType())).ToArray();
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
        Assert.Equal(copy.Length, copy.Position);
        Assert.Equal(expectedTypes, engine.Entities.OfType<XSharp.Engine.Entities.Entity>().Select(entity => (entity.Index, entity.GetType())).ToArray());
        var restored = Assert.IsAssignableFrom<ContentEnemy>(engine.Entities[index]);
        Assert.NotSame(actor, restored);
        // Read both identifiers before accessing the resolved animation. A lazy
        // name lookup must work even when the snapshot restored an index.
        Assert.Equal(expectedName, restored.CurrentAnimationName);
        Assert.Equal(expectedIndex, restored.CurrentAnimationIndex);
        Assert.Equal(expected, (restored.ControllerAge, restored.Origin, restored.Velocity, restored.Direction,
            restored.Health, restored.ContactDamage, restored.Visible, restored.CurrentAnimation.CurrentFrame));
    }

    [Theory, MemberData(nameof(Actors))]
    public void EveryActorUsesRealResourcesAndRunsItsLifecycle(Type type)
    {
        var definition = Prepare(type);
        if (type == typeof(XSharp.Enemies.X1.ArmorSoldier))
            PrepareArmorContent();
        Assert.Contains(type.Assembly.GetManifestResourceNames(), n => n.EndsWith($"Assets.Enemies.{type.Name}.png", StringComparison.Ordinal));
        var enemy = Spawn(type);
        Assert.Equal(definition.Profile.Health, (int) enemy.Health);
        // These controllers enable contact damage only after their opening phase.
        int initialDamage = enemy is XSharp.Enemies.X1.Planty or XSharp.Enemies.X2.GasPipe or XSharp.Enemies.X3.DeVoux
            ? 0 : definition.Profile.Damage;
        Assert.Equal(initialDamage, (int) enemy.ContactDamage);
        Assert.Equal(definition.Key, enemy.SpriteSheetName);
        Assert.NotNull(enemy.CurrentAnimation);
        if (enemy is XSharp.Enemies.X2.SeaCanthller)
        {
            // $07:D776 only initializes the body. The age of its linked
            // encounter starts with the following $D7BF allocation pass.
            var origin = enemy.Origin;
            enemy.PreThink();
            enemy.DoFrame();
            enemy.PostThink();
            Assert.Equal(0, enemy.ControllerAge);
            Assert.Equal(origin, enemy.Origin);
            Assert.Empty(engine.Entities.OfType<XSharp.Enemies.X2.SeaCanthllerPart>());
        }
        for (int i = 0; i < 8; i++)
        {
            enemy.PreThink();
            enemy.DoFrame();
            enemy.PostThink();
        }
        Assert.Equal(8, enemy.ControllerAge);
        Assert.False(enemy.MarkedToRemove);
        enemy.Kill();
        Assert.True(enemy.MarkedToRemove);
    }
    [Theory, MemberData(nameof(Actors))]
    public void EveryFactoryPreservesPlacementSubtypeAndOriginalGame(Type type)
    {
        var d = Prepare(type);
        var registry = engine.Content;
        ContentEnemyRegistration.Register(registry, Enum.Parse<OriginalGame>(d.Art.Game, true), new[] { d });
        Assert.True(registry.TryCreate(Enum.Parse<OriginalGame>(d.Art.Game, true), (ushort) d.Art.EventId, engine, 0x40, (120, 130), out var result));
        var enemy = Assert.IsAssignableFrom<ContentEnemy>(result);
        Assert.Equal(type, enemy.GetType());
        if (enemy is XSharp.Enemies.X1.BattonBone bat)
        {
            Assert.True(bat.SpawnOnCameraColumn);
            Assert.False(bat.LimitVerticalPursuit);
            Assert.Equal((ushort)0, bat.Subtype);
        }
        else if(enemy is XSharp.Enemies.X1.SeaAttacker sea)
        {
            Assert.True(sea.ExtendedRise);
            Assert.Equal((ushort)0,sea.Subtype); // Source byte was translated at the import boundary.
        }
        else if (d.PlacementParameters != null)
            Assert.Equal((ushort) 0, enemy.Subtype); // Converted to semantic properties during placement.
        else Assert.Equal((ushort) 0x40, enemy.Subtype);
        Assert.Equal(new Vector(120, 130), enemy.Origin);
        Assert.True(enemy.SpawnOnNear);
    }
    [Fact]
    public void ProjectileKeepsItsLaunchVelocityAfterSpriteSpawnReset()
    {
        Prepare(typeof(XSharp.Enemies.X1.LiftCannon));
        var owner = Spawn(typeof(XSharp.Enemies.X1.LiftCannon));
        EnemyShot shot = engine.Entities.Create<EnemyShot>(new
        {
            Origin = new Vector(110, 100),
            LaunchVelocity = new Vector(3, -2),
            Source = engine.Entities.GetReferenceTo(owner)
        });
        shot.Configure(owner);
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(new Vector(3, -2), shot.Velocity);
        Assert.False(shot.CheckCollisionWithWorld);
        Assert.NotNull(shot.CurrentAnimation);
        for (int i = 0; i < 180; i++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        Assert.True(shot.MarkedToRemove);
    }
    [Fact]
    public void MissingProjectileArtCannotFallBackToTheEnemyBody()
    {
        var definition = Prepare(typeof(XSharp.Enemies.X1.BattonBone));
        var owner = Spawn(typeof(XSharp.Enemies.X1.BattonBone));
        Assert.Empty(definition.Art.Shot);
        EnemyShot shot = engine.Entities.Create<EnemyShot>();
        var error = Assert.Throws<InvalidOperationException>(() => shot.Configure(owner));
        Assert.Contains("no projectile frames", error.Message);
    }

    [Fact]
    public void SeaCanthllerPartsSpawnTheirOwnProjectilePosesAndQueueEachVolleyShot()
    {
        Prepare(typeof(XSharp.Enemies.X2.SeaCanthller));
        var body = (XSharp.Enemies.X2.SeaCanthller) Spawn(typeof(XSharp.Enemies.X2.SeaCanthller));
        InitializeSeaCanthllerParts(body);
        var dispatcher = engine.Entities.OfType<XSharp.Enemies.X2.X2ActorDispatcher>().SingleOrDefault() ??
            X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        var encounter = body.ActiveEncounter!;
        var parts = engine.Entities.OfType<XSharp.Enemies.X2.SeaCanthllerPart>().ToArray();
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;

        // All eight assemblies share the pivot and the original fixed facing.
        Assert.Equal(Direction.RIGHT, body.Direction);
        Assert.All(parts, part =>
        {
            Assert.Equal(Direction.RIGHT, part.Direction);
            var pose = part.CurrentAnimation;
            Assert.True(pose.Mirrored);
            Assert.Equal((pose.DrawOrigin + pose.CurrentFrameBoundingBox).Mirror(pose.DrawOrigin), pose.DrawBox);
        });
        // The first submission follows the part initialization visit.
        foreach (var part in parts)
        {
            Assert.False(part.Visible);
            part.PreThink();
            part.DoFrame();
            part.PostThink();
            Assert.True(part.Visible);
        }
        // $03:90DC
        // sets bit 6 and the contact scan negates the descriptor's X.
        // SeaCanthllerLinkedTests checks the earlier, unsubmitted record.
        Assert.Equal(new[] { 45, 24, -1, -26, -32, 8, 46, -11 },
            parts.OrderBy(part => part.Part).Select(part => (part.Hitbox.Center.X - body.PixelOrigin.X).Floor()));

        encounter.Route.Attack = 2;
        var turret = parts.Single(part => part.Part == 2);
        turret.PreThink();
        turret.DoFrame();
        turret.PostThink();
        CompleteSpawns();
        var shots = engine.Entities.OfType<XSharp.Enemies.X2.SeaCanthllerProjectile>().OrderBy(shot => shot.Subtype).ToArray();
        Assert.Equal(3, shots.Length);
        Assert.Equal(new[] { -10, -4, 3 }, shots.Select(shot => (shot.Origin.X - turret.Origin.X).Floor()));
        Assert.All(shots, shot =>
        {
            Assert.Equal(turret.Origin.Y - 15, shot.Origin.Y);
            Assert.Equal(29, shot.CurrentAnimation.CurrentFrame);
            Assert.Equal(1, (int) shot.ContactDamage);
        });
        Assert.Equal(3, requests.Count);
        Assert.All(requests, request =>
        {
            Assert.Equal(0x13, request.Command);
            Assert.Equal("Song-15", request.Context);
            Assert.Equal(engine.FrameCounter, request.Frame);
        });
        Assert.Equal(0, encounter.Route.Attack);

        encounter.Route.Attack = 4;
        var launcher = parts.Single(part => part.Part == 6);
        for (int update = 0; update < 180 && encounter.Route.Attack != 0; update++)
        {
            launcher.PreThink();
            launcher.DoFrame();
            launcher.PostThink();
            CompleteSpawns();
        }
        var bubbles = engine.Entities.OfType<XSharp.Enemies.X2.SeaCanthllerProjectile>().Where(shot => !shot.Volley).ToArray();
        var bubble = Assert.Single(bubbles);
        Assert.Equal(launcher.Origin + (60, 0), bubble.Origin);
        Assert.Equal(16, bubble.CurrentAnimation.CurrentFrame);
        Assert.Equal(4, (int) bubble.ContactDamage);
        Assert.Equal(0, encounter.Route.Attack);
        Assert.Equal(3, requests.Count);
    }
    private Player Target()
    {
        Player player = engine.Entities.Create<Player>(new
        {
            Origin = new Vector(150, 100),
            CheckTouchingEntities = false
        });
        player.Alive = true;
        player.Health = 32;
        Set("player", engine.Entities.GetReferenceTo(player));
        return player;
    }
    [Fact]
    public void MorgunFiresFlameFramesInsteadOfItsFullBodyPose()
    {
        var definition = Prepare(typeof(XSharp.Enemies.X2.Morgun));
        var morgun = Spawn(typeof(XSharp.Enemies.X2.Morgun));
        typeof(XSharp.Enemies.X2.Morgun).GetMethod("FireOne", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(morgun, null);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), entity => entity != morgun);
        Assert.Equal("MorgunFlame", shot.GetType().Name);
        shot.NotifySpawn();
        shot.PostSpawn();
        var frame = Assert.IsType<Animation>(shot.CurrentAnimation).CurrentFrame;
        Assert.InRange(frame, 28, 31);
        Assert.InRange(definition.Art.Frames[frame].Width, 1, 16);
        Assert.InRange(definition.Art.Frames[frame].Height, 1, 16);
        Assert.Equal(3, (int) shot.ContactDamage);
    }
    public static IEnumerable<object[]> Shooters => Actors.Where(a => ((EnemyDefinition) ((Type) a[0]).GetProperty("Data")!.GetValue(null)!).Profile.Attack != EnemyAttack.None);
    [Fact]
    public void TiranosEmitsTheOriginalEightPixelShotInsteadOfDinosaurPoses()
    {
        Prepare(typeof(XSharp.Enemies.X2.Tiranos));
        var actor = Spawn(typeof(XSharp.Enemies.X2.Tiranos));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<XSharp.Enemies.X2.TiranosProjectile>());
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Same(actor, shot.Source.Target);
        Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
    }
    [Theory]
    [InlineData(50, 0, 9)]
    [InlineData(-50, 0, 9)]
    [InlineData(0, -50, 13)]
    [InlineData(0, 50, 5)]
    public void RayTrapKeepsTheLaserOrientationSelectedForItsTarget(int dx, int dy, int expectedFrame)
    {
        Prepare(typeof(XSharp.Enemies.X1.RayTrap));
        var shotType = typeof(XSharp.Enemies.X1.RayTrap).Assembly.GetType("XSharp.Enemies.X1.RayTrapLaser")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shotType.AssemblyQualifiedName!] = new PrecacheAction(shotType) { Called = true };
        var trap = (XSharp.Enemies.X1.RayTrap) Spawn(typeof(XSharp.Enemies.X1.RayTrap));
        Target().Origin = trap.Origin + (dx, dy);
        trap.Trigger();
        for (int i = 0; i < 34; i++)
        {
            trap.PreThink();
            trap.DoFrame();
        }
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), entity => entity != trap);
        Assert.Equal("RayTrapLaser", shot.GetType().Name);
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(expectedFrame, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, (int) shot.ContactDamage);
        Assert.NotEqual(Vector.NULL_VECTOR, shot.LaunchVelocity);
    }
    [Theory]
    [InlineData(3, -8, 0, -4096)]
    [InlineData(4, -8, 1824, -3656)]
    [InlineData(-3, -8, -1824, -3656)]
    [InlineData(3, 8, 1824, 3656)]
    [InlineData(-3, 8, 0, 4096)]
    public void RayTrapUsesNativeIntegerSectorBoundariesBeforeDiscardingTheOddDirection(int dx, int dy, int rawX, int rawY)
    {
        Prepare(typeof(XSharp.Enemies.X1.RayTrap));
        var type = typeof(XSharp.Enemies.X1.RayTrap).Assembly.GetType("XSharp.Enemies.X1.RayTrapLaser")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var trap = (XSharp.Enemies.X1.RayTrap) Spawn(typeof(XSharp.Enemies.X1.RayTrap));
        Target().Origin = trap.Origin + (dx, dy);
        trap.Trigger();
        for (int tick = 0; tick < 34; tick++)
        {
            trap.PreThink();
            trap.DoFrame();
            trap.PostThink();
        }
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != trap);
        shot.NotifySpawn();
        shot.PostSpawn();
        Vector expected = new(FixedSingle.FromSubpixels(rawX), FixedSingle.FromSubpixels(rawY));
        Assert.Equal(expected, shot.LaunchVelocity);
        Vector before = shot.Origin;
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        Assert.Equal(expected, shot.Velocity);
        Assert.Equal(before + expected, shot.Origin);
    }
    [Fact]
    public void WalkBlasterEmitsItsSmallShotInsteadOfTheRecoilBodyAnimation()
    {
        Prepare(typeof(XSharp.Enemies.X3.WalkBlaster));
        var actor = Spawn(typeof(XSharp.Enemies.X3.WalkBlaster));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
        for (int frame = 0; frame < 12; frame++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        Assert.InRange((int) shot.CurrentAnimation.CurrentFrameBoundingBox.Width, 14, 16);
        Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
    }
    [Fact]
    public void VictoroidFiresTheHorizontalBulletInsteadOfTheCustomerGrenade()
    {
        Prepare(typeof(XSharp.Enemies.X3.Victoroid));
        var actor = Spawn(typeof(XSharp.Enemies.X3.Victoroid));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<XSharp.Enemies.X3.VictoroidBullet>());
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.InRange((int) shot.CurrentAnimation.CurrentFrameBoundingBox.Width, 14, 16);
        Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
        Assert.NotEqual((FixedSingle) 0, shot.Velocity.X);
        Assert.Equal((FixedSingle) 0, shot.Velocity.Y);
    }
    [Fact]
    public void VictoroidCustomerFiresSmallBulletsInsteadOfRecoloredBodyPoses()
    {
        Prepare(typeof(XSharp.Enemies.X3.VictoroidCustomer));
        var actor = Spawn(typeof(XSharp.Enemies.X3.VictoroidCustomer));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shots = engine.Entities.OfType<XSharp.Enemies.X3.VictoroidBullet>().ToArray();
        Assert.Single(shots);
        foreach (var shot in shots)
        {
            shot.NotifySpawn();
            shot.PostSpawn();
            Assert.InRange((int) shot.CurrentAnimation.CurrentFrameBoundingBox.Width, 14, 16);
            Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
        }
    }
    [Fact]
    public void HammaHammaReleasesItsMaceInsteadOfACompleteRobotSprite()
    {
        Prepare(typeof(XSharp.Enemies.X3.HammaHamma));
        var actor = Spawn(typeof(XSharp.Enemies.X3.HammaHamma));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal((FixedSingle) 32, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal((FixedSingle) 32, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
        Assert.True(shot.Returning);
    }
    [Fact]
    public void BleckerProjectileAnimationDoesNotIncludeTheTurretBody()
    {
        Prepare(typeof(XSharp.Enemies.X2.Blecker));
        var actor = Spawn(typeof(XSharp.Enemies.X2.Blecker));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        shot.NotifySpawn();
        shot.PostSpawn();
        for (int frame = 0; frame < 24; frame++)
        {
            Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
            Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
    }
    [Theory]
    [InlineData(Direction.LEFT, -1)]
    [InlineData(Direction.RIGHT, 1)]
    public void RoadAttackerEmitsTheSharedBulletInsteadOfItsCarBody(Direction facing, int sign)
    {
        Prepare(typeof(XSharp.Enemies.X1.RoadAttacker));
        var type = typeof(XSharp.Enemies.X1.RoadAttacker).Assembly.GetType("XSharp.Enemies.X1.RoadAttackerShot")!;
        var actor = Spawn(typeof(XSharp.Enemies.X1.RoadAttacker));
        actor.Direction = facing;
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != actor);
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(type, shot.GetType());
        Assert.NotEqual(actor.SpriteSheetName, shot.SpriteSheetName);
        Assert.Equal(actor.Origin + (24 * sign, -12), shot.Origin);
        Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
        Assert.Equal((FixedSingle) 6, shot.Hitbox.Width);
        Assert.Equal((FixedSingle) 2, shot.Hitbox.Height);
        Assert.Equal(1, (int) shot.ContactDamage);
        Vector origin = shot.Origin;
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        Assert.Equal(facing, shot.Direction);
        Assert.Equal(origin, shot.Origin);
        Assert.Equal(new Vector(sign * 4, 0), shot.Velocity);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, engine.FrameCounter + 1);
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        Assert.Equal(origin + (sign * 4, 0), shot.Origin);
        Assert.Equal(new Vector(sign * 4, 0), shot.Velocity);
    }
    [Theory]
    [InlineData(Direction.LEFT, -1)]
    [InlineData(Direction.RIGHT, 1)]
    public void RideroidEmitsTheSharedBulletInsteadOfItsRideArmor(Direction facing, int sign)
    {
        Prepare(typeof(XSharp.Enemies.X2.RideroidG));
        var type = typeof(XSharp.Enemies.X2.RideroidG).Assembly.GetType("XSharp.Enemies.X2.RideroidBullet")!;
        Prepare(type);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var actor = Spawn(typeof(XSharp.Enemies.X2.RideroidG));
        actor.Direction = facing;
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != actor);
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(type, shot.GetType());
        Assert.NotEqual(actor.SpriteSheetName, shot.SpriteSheetName);
        Assert.Equal(actor.Origin + (19 * sign, -6), shot.Origin);
        Assert.Equal((FixedSingle) 10, shot.Hitbox.Width);
        Assert.Equal((FixedSingle) 8, shot.Hitbox.Height);
        Vector origin = shot.Origin;
        for (int frame = 0; frame < 8; frame++)
        {
            Assert.Contains(shot.CurrentAnimation.CurrentFrame, new[] { 4, 12 });
            Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
            Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            Assert.Equal(origin + (sign * 3 * (frame + 1), 0), shot.Origin);
            Assert.Equal(new Vector(sign * 3, 0), shot.Velocity);
            Assert.Equal(facing, shot.Direction);
        }
        Assert.Equal(1, (int) shot.ContactDamage);
    }
    [Fact]
    public void HotareecaAimedShotDoesNotCycleThroughItsEntireBody()
    {
        Prepare(typeof(XSharp.Enemies.X3.Hotareeca));
        var actor = Spawn(typeof(XSharp.Enemies.X3.Hotareeca));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<XSharp.Enemies.X3.HotareecaProjectile>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        for (int frame = 0; frame < 24; frame++)
        {
            Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
            Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
    }
    [Fact]
    public void LadderYadderDoesNotFireCopiesOfItsRetractedBody()
    {
        Prepare(typeof(XSharp.Enemies.X1.LadderYadder));
        var actor = Spawn(typeof(XSharp.Enemies.X1.LadderYadder));
        Target();
        for (int frame = 0; frame < 180; frame++)
        {
            actor.PreThink();
            actor.DoFrame();
        }
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(180, actor.ControllerAge);
    }
    [Theory]
    [InlineData(Direction.LEFT, -2)]
    [InlineData(Direction.RIGHT, 2)]
    public void DodgeBlasterProjectileKeepsItsFacingAndOwnAnimationAfterSpawn(Direction facing, int dx)
    {
        Prepare(typeof(XSharp.Enemies.X1.DodgeBlaster));
        var type = typeof(XSharp.Enemies.X1.DodgeBlaster).Assembly.GetType("XSharp.Enemies.X1.DodgeBlasterShot")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var shot = (ContentEnemy) engine.Entities.Create(type, new
        {
            Origin = new Vector(100, 100),
            Facing = facing
        }).Target;
        shot.Spawn();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(facing, shot.Direction);
        Assert.InRange(shot.CurrentAnimation.CurrentFrame, 12, 14);
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        Assert.Equal(new Vector(100 + dx, 100), shot.Origin);
        Assert.InRange(shot.CurrentAnimation.CurrentFrame, 12, 14);
    }
    [Theory, MemberData(nameof(Shooters))]
    public void ReviewedAttacksUseTheFactoryWhileUnreviewedActorsRemainIdle(Type type)
    {
        var d = Prepare(type);
        Floor();
        if (type == typeof(XSharp.Enemies.X2.Morgun))
            for (int y = 0; y < 192; y += 16)
                engine.World.ForegroundLayout.AddMap((64, y), (CollisionData)0x3B);
        if (d.Profile.ChildType is { } childType)
            Prepare(childType);
        var player = Target();
        var enemy = Spawn(type);
        if (enemy.UsesGenericController)
        {
            Vector start = enemy.Origin;
            for (int i = 0; i < 240; i++)
            {
                enemy.PreThink();
                enemy.DoFrame();
                enemy.PostThink();
            }
            Assert.Equal(start, enemy.Origin);
            Assert.Equal("Idle", enemy.CurrentAnimationName);
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
            Assert.Single(engine.Entities.OfType<ContentEnemy>());
            return;
        }
        // Native Mad Pecker shifts away by 14px and requires a strict distance below 64px.
        // The generic fixture's original 50px separation becomes exactly 64px after initialization.
        if (enemy is XSharp.Enemies.X1.MadPecker)
            player.Origin = enemy.Origin + (32, 0);
        if (enemy is XSharp.Enemies.X1.DodgeBlaster)
            player.Origin = enemy.Origin + (-50, 0);
        if (enemy is XSharp.Enemies.X2.Tiranos)
            player.Origin = (132, 179); // In range of the grounded attack after the initial descent.
        if (enemy is XSharp.Enemies.X1.RayTrap trap)
            trap.Trigger();
        if (enemy is XSharp.Enemies.X2.Blecker blecker)
            blecker.SignalRelease();
        if (enemy is XSharp.Enemies.X1.CragMan)
            engine.RNG.UpdateSeed(0x0109); // Next030C passes its source RNG gate; seed1 is a fixed point.
        if (enemy is XSharp.Enemies.X3.WildTank or XSharp.Enemies.X3.WalkBlaster)
        {
            engine.Camera.SetOrigin((128, 128), false);
            // Align each ground probe with Floor(), including the -1 world offset.
            enemy.Origin = (100, enemy is XSharp.Enemies.X3.WildTank ? 174 : 167);
            player.Origin = enemy.Origin + (50, 0);
        }
        if (enemy is XSharp.Enemies.X3.Tombort)
        {
            // Player fire triggers the counterattack. Exclude the player's probe from the volley.
            TombortPlayerShot(player);
            TickTombort(enemy, 115);
            var volley = engine.Entities.OfType<XSharp.Enemies.X3.TombortShot>().ToArray();
            Assert.Equal(3, volley.Length);
            foreach (var bullet in volley)
            {
                Assert.True(bullet.Spawning);
                bullet.NotifySpawn();
                bullet.PostSpawn();
                Assert.NotNull(bullet.CurrentAnimation);
                Assert.True(bullet.Alive);
                Assert.NotEqual(Vector.NULL_VECTOR, bullet.Velocity);
            }
            return;
        }
        if (enemy is XSharp.Enemies.X1.RoadAttacker)
        {
            var upper = Assert.Single(engine.Entities.OfType<XSharp.Enemies.X1.RoadAttackerBody>());
            upper.NotifySpawn();
            upper.PostSpawn();
            for (int tick = 0; tick < 360 && !engine.Entities.OfType<XSharp.Enemies.X1.RoadAttackerShot>().Any(); tick++)
            {
                enemy.PreThink(); enemy.DoFrame(); enemy.PostThink();
                upper.PreThink(); upper.DoFrame(); upper.PostThink();
            }
            Assert.Single(engine.Entities.OfType<XSharp.Enemies.X1.RoadAttackerShot>());
            Assert.Equal(enemy.Origin.X, upper.Origin.X);
            return;
        }
        // Native approaches, reloads and windups are actor-specific, rather than
        // the old generic brain's universal 24-update attack timer.
        // Require the actual bullet or payload even if an attachment or
        // muzzle puff was allocated first.
        bool IsAttack(Sprite candidate) => candidate != enemy &&
            candidate is not (Player or XSharp.Enemies.X3.GansekiCarrierAttachment or XSharp.Enemies.X3.GansekiCarrierExhaust or
                XSharp.Enemies.X3.MetaCapsuleMount or XSharp.Enemies.X3.VictoroidArmor or
                XSharp.Enemies.X3.HelitRotor or XSharp.Enemies.X3.X3MovementTrail);
        for (int i = 0; i < 360 && !engine.Entities.OfType<Sprite>().Any(IsAttack); i++)
        {
            enemy.PreThink();
            enemy.DoFrame();
            enemy.PostThink();
        }
        var emitted = engine.Entities.OfType<Sprite>().Where(IsAttack).ToArray();
        if (enemy is XSharp.Enemies.X3.MetaCapsule)
            Assert.Same(enemy, Assert.IsType<XSharp.Enemies.X3.MetaCapsuleShot>(Assert.Single(emitted)).Owner.Target);
        if (enemy is XSharp.Enemies.X3.NotorBanger)
            Assert.Equal(2, Assert.IsAssignableFrom<INativeProjectileContact>(Assert.Single(emitted)).NativeProjectileId);
        Assert.True(emitted.Length != 0, $"{type.Name} did not emit: origin={enemy.Origin}, landed={enemy.Landed}, velocity={enemy.Velocity}, " +
            string.Join(", ", type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
                .Where(field => field.FieldType.IsPrimitive || field.FieldType.IsEnum).Select(field => $"{field.Name}={field.GetValue(enemy)}")));
        foreach (var sprite in emitted)
        {
            Assert.True(sprite.Spawning);
            sprite.NotifySpawn();
            sprite.PostSpawn();
            Assert.NotNull(sprite.CurrentAnimation);
            Assert.True(sprite.Alive);
            if (sprite is EnemyShot shot)
            {
                Assert.NotEqual(Vector.NULL_VECTOR, shot.Velocity);
                Assert.Same(enemy, shot.Source.Target);
            }
            else if (sprite is XSharp.Enemies.X3.VictoroidBullet bullet)
            {
                Assert.IsAssignableFrom<XSharp.Enemies.X3.VictoroidBase>(enemy);
                Assert.Equal(d.Key, bullet.SpriteSheetName);
                Assert.NotEqual(Vector.NULL_VECTOR, bullet.Velocity);
            }
            else if (sprite is XSharp.Enemies.X2.SoleSolarLink link)
            {
                Assert.IsType<XSharp.Enemies.X2.SoleSolar>(enemy);
                Assert.Equal(d.Key, link.SpriteSheetName);
                Assert.Equal(35, link.CurrentAnimation.CurrentFrame);
                Assert.Equal((byte?) 4, link.ReleasedQueue);
                Assert.Equal(enemy.Origin.RoundToFloor() + (0, 32), link.Origin.RoundToFloor());
            }
            else if (sprite is XSharp.Enemies.X2.TiranosProjectile fireball)
            {
                Assert.NotEqual(Vector.NULL_VECTOR, fireball.Velocity);
                Assert.Same(enemy, fireball.Source.Target);
            }
            else
            {
                Assert.IsAssignableFrom<ContentEnemy>(sprite);
                Assert.NotEqual(type, sprite.GetType()); // A projectile must not be a copy of its owner.
                if (d.Profile.ChildType != null)
                    Assert.Equal(d.Profile.ChildType, sprite.GetType());
            }
        }
    }
    [Fact]
    public void MechaArmTouchAloneDoesNotCapturePlayerInput()
    {
        Prepare(typeof(XSharp.Enemies.X2.MechaArm));
        var player = Target();
        var arm = Spawn(typeof(XSharp.Enemies.X2.MechaArm));
        typeof(ContentEnemy).GetMethod("OnTouching", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(arm, [player]);
        Assert.False(arm.UsesGenericController);
        Assert.False(arm.Definition.Profile.Grab);
        Assert.False(player.IsCaptured);
        Assert.False(player.InputLocked);
        arm.Kill();
        Assert.False(player.InputLocked);
    }
    [Theory, MemberData(nameof(Actors))]
    public void DamageUsesTheEngineHealthAndReflectionProtocol(Type type)
    {
        var d = Prepare(type);
        var enemy = Spawn(type);
        if (d.Profile.Health < 2)
            return;
        var before = enemy.Health;
        bool accepts = enemy.AcceptShots && !enemy.Invincible;
        enemy.Hurt(enemy, 1);
        Assert.Equal(before - (accepts ? 1 : 0), enemy.Health);
    }

    [Theory]
    [InlineData(0x18, 0x80, 0, typeof(XSharp.Enemies.X3.HeadGunnerCustomer))]
    [InlineData(0x18, 0, 0, typeof(XSharp.Enemies.X3.HeadGunner))]
    [InlineData(0x1E, 1, 0, typeof(XSharp.Enemies.X3.VictoroidCustomer))]
    [InlineData(0x23, 0, 2, typeof(XSharp.Enemies.X3.SnowRider))]
    [InlineData(0x23, 2, 2, typeof(XSharp.Enemies.X3.SnowRiderPilot))]
    [InlineData(0x29, 0, 1, typeof(XSharp.Enemies.X3.IceDeVoux))]
    [InlineData(0x29, 0, 6, typeof(XSharp.Enemies.X3.IwanDeVoux))]
    public void X3ModuleSelectsOriginalSubtypeAndStageVariants(int id, int subtype, int level, Type expected)
    {
        Prepare(expected);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) level);
        engine.Content.RegisterModule(new XSharp.Enemies.X3.X3EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, (ushort) id, engine, (ushort) subtype, (100, 100), out var actor));
        Assert.Equal(expected, actor.GetType());
    }
    [Fact]
    public void X1ModuleNowProvidesThePreviouslyMissingGroundSineFaller()
    {
        Prepare(typeof(XSharp.Enemies.X1.GroundSineFaller));
        engine.Content.RegisterModule(new XSharp.Enemies.X1.X1EnemiesModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X1, 0x10, engine, 1, (100, 100), out var actor));
        Assert.IsType<XSharp.Enemies.X1.GroundSineFaller>(actor);
    }

    [Theory, MemberData(nameof(Actors))]
    public void DestructionUsesTheNormalEngineDeathPathAndLeavesConfiguredSurvivors(Type type)
    {
        if (type == typeof(XSharp.Enemies.X2.SoleSolar))
        {
            PrepareMovieInventory(OriginalGame.X2);
            PrepareEventSpawning();
            engine.UseOriginalObjectSlots = true;
            PrepareSlidameDestruction();
        }
        var d = Prepare(type);
        if (d.Profile.DeathChildType is { } survivor)
            Prepare(survivor);
        if (type == typeof(XSharp.Enemies.X3.MetaCapsule) || type == typeof(XSharp.Enemies.X3.Hangerter) ||
            type == typeof(XSharp.Enemies.X3.MineTortoise) ||
            typeof(XSharp.Enemies.X3.DeVoux).IsAssignableFrom(type))
            PrepareVictoroidEffects();
        else
            PrepareEnemyExplosion();
        var enemy = Spawn(type);
        enemy.SmallHealthDropOdd = enemy.SmallAmmoDropOdd = enemy.BigHealthDropOdd = enemy.BigAmmoDropOdd = enemy.LifeUpDropOdd = 0;
        enemy.NothingDropOdd = 100;
        if (enemy is XSharp.Enemies.X2.SoleSolar solar)
        {
            var origin = solar.Origin;
            solar.Break();
            Assert.True(solar.Broke);
            Assert.Equal(XSharp.Enemies.X2.SoleSolarPhase.Collapsing, solar.Phase);
            Assert.False(solar.Visible);
            // $07:B225 and $B247 run before the 64 descent visits.
            for (int n = 1; n <= 66; n++)
            {
                Assert.False(solar.MarkedToRemove);
                if (n == 66) engine.RNG.UpdateSeed(217); // No item on the final roll.
                RunSolarVisit(solar);
                Assert.Equal(origin + (0, System.Math.Max(0, n - 2)), solar.Origin);
            }
            Assert.True(solar.MarkedToRemove);
            Assert.Equal(0, solar.Health.Floor());
            return;
        }
        if (enemy is XSharp.Enemies.X1.Missile receiver)
        {
            PrepareMissileDestruction();receiver.Break();
            Assert.Equal(2,receiver.OriginalControl.Phase);Assert.False(receiver.MarkedToRemove);Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            for(int i=0;i<37;i++)StepMissile(receiver);
            Assert.True(receiver.MarkedToRemove);Assert.Equal(0,receiver.Health.Floor());
            Assert.Equal(12,engine.Entities.OfType<ExplosionEffect>().Count());return;
        }
        if (enemy is XSharp.Enemies.X1.Hotarion firefly)
        {
            firefly.Break(); Assert.True(firefly.OriginalControl.Closing); Assert.False(firefly.MarkedToRemove);
            Assert.Single(engine.Entities.OfType<ExplosionEffect>());
            for (int i = 0; i < 25 && !firefly.MarkedToRemove; i++) StepHotarion(firefly);
            Assert.True(firefly.MarkedToRemove); Assert.Single(engine.Entities.OfType<ExplosionEffect>()); return;
        }
        if(enemy is XSharp.Enemies.X1.SkyClaw claw)
        {
            claw.Break(); Assert.True(claw.OriginalControl.DeathPending); Assert.False(claw.MarkedToRemove); Assert.Equal(0,claw.ContactDamage.Floor());
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
            claw.PreThink();claw.DoFrame();claw.PostThink();
            Assert.True(claw.MarkedToRemove); Assert.Single(engine.Entities.OfType<ExplosionEffect>());
            Assert.Equal(8,engine.Entities.OfType<XSharp.Enemies.X1.SkyClawFragment>().Count()); return;
        }
        if(enemy is XSharp.Enemies.X1.Gulpfer gulpfer)
        {
            gulpfer.Break();Assert.True(gulpfer.OriginalControl.Dying);Assert.False(gulpfer.MarkedToRemove);
            for(int i=0;i<100 && !gulpfer.MarkedToRemove;i++)
            {
                typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine,engine.FrameCounter+1);
                gulpfer.PreThink();gulpfer.DoFrame();gulpfer.PostThink();
            }
            Assert.True(gulpfer.MarkedToRemove);Assert.Equal(0,gulpfer.Health.Floor());
            Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            Assert.Single(engine.Entities.OfType<XSharp.Enemies.X1.GulpferBubble>());
            return;
        }
        if (enemy is XSharp.Enemies.X2.Slidame body)
        {
            PrepareSlidameDestruction();
            body.Break();
            AdvanceSlidameEncounter(body);
            Assert.True(body.Alive && !body.Visible && !body.MarkedToRemove);
            Assert.Equal(0, (int) body.Health);
            Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            Assert.Single(engine.Entities.OfType<XSharp.Enemies.X2.X2EnemyExplosion>());
            return;
        }
        if (enemy is XSharp.Enemies.X2.SeaCanthller seaCanthller)
        {
            seaCanthller.Health = 0;
            Assert.True(seaCanthller.Alive && !seaCanthller.MarkedToRemove);
            Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            return;
        }
        if (enemy is XSharp.Enemies.X2.GarakutaRobot garakuta)
        {
            garakuta.Break();
            Assert.False(garakuta.MarkedToRemove);
            Assert.Equal(6, (int) garakuta.Health);
            garakuta.Break();
            Assert.False(garakuta.MarkedToRemove);
            Assert.Equal(10, (int) garakuta.Health);
            garakuta.Break();
            Assert.True(garakuta.MarkedToRemove);
            Assert.Equal(0, (int) garakuta.Health);
            Assert.Equal(3, engine.Entities.OfType<XSharp.Enemies.X2.X2EnemyExplosion>().Count());
            Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            return;
        }
        if (enemy is XSharp.Enemies.X1.RoadAttacker car)
        {
            Floor();
            var rider = engine.Player ?? Target();
            foreach (int expected in new[] { 4, 3, 0 })
            {
                rider.Hurt(car, car.Health);
                Assert.False(car.MarkedToRemove);
                for (int tick = 0; tick < (expected == 0 ? 16 : 2); tick++)
                {
                    car.PreThink(); car.DoFrame(); car.PostThink();
                }
                Assert.Equal(expected, car.Health.Floor());
                Assert.Equal(expected == 0, car.MarkedToRemove);
            }
            return;
        }
        if (enemy is XSharp.Enemies.X1.MetalWing wing)
        {
            AssertMetalWingDestruction(wing);
            return;
        }
        if (enemy is XSharp.Enemies.X1.Crusher crusher)
        {
            // Lethal damage signals the independent head; Break alone is vetoed.
            var player = engine.Player ?? Target();
            player.Hurt(crusher, crusher.Health);
            Assert.Equal(0, crusher.Health.Floor());
            Assert.False(crusher.MarkedToRemove);
            Assert.True(crusher.Motion.BodyAlive);
            Assert.Equal(6, crusher.Motion.BodyPhase);
            return;
        }
        if (enemy is XSharp.Enemies.X1.ArmorSoldier)
            enemy.Health = 0; // Native deferred deaths begin with a lethal hit.
        enemy.Break();
        if (enemy is XSharp.Enemies.X1.ArmorSoldier)
        {
            Assert.False(enemy.MarkedToRemove);
            for (int tick = 0; tick < 32 && !enemy.MarkedToRemove; tick++)
            {
                enemy.PreThink(); enemy.DoFrame(); enemy.PostThink();
            }
        }
        Assert.True(enemy.MarkedToRemove);
        Assert.Equal(0, (int) enemy.Health);
        if (enemy is XSharp.Enemies.X1.ArmorSoldier)
        {
            Assert.Single(engine.Entities.OfType<XSharp.Enemies.X1.ArmorSoldierExplosion>());
            Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            Assert.DoesNotContain(engine.Entities.OfType<XSharp.Enemies.X1.ArmorSoldierPilot>(), actor => actor != enemy);
            return;
        }
        if (enemy is XSharp.Enemies.X3.Escanail)
        {
            // $05:B889 releases the actor without starting an explosion.
            Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            return;
        }
        if (enemy is XSharp.Enemies.X3.MetaCapsule)
        {
            Assert.IsType<X3SmallExplosionEffect>(Assert.Single(engine.Entities.OfType<ExplosionEffect>()));
            Assert.Equal(7, engine.Entities.OfType<XSharp.Enemies.X3.MetaCapsuleFragment>().Count());
            return;
        }
        if (enemy is XSharp.Enemies.X2.HangedReploid or XSharp.Enemies.X2.DiskBoy08)
        {
            Assert.Single(engine.Entities.OfType<XSharp.Enemies.X2.X2EnemyExplosion>());
            Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
            return;
        }
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        if (!enemy.UsesGenericController && d.Profile.DeathChildType is { } childType)
        {
            var child = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != enemy);
            Assert.Equal(childType, child.GetType());
            Assert.True(child.Spawning);
            child.NotifySpawn();
            child.PostSpawn();
            Assert.NotNull(child.CurrentAnimation);
        }
    }
    [Fact]
    public void HangedReploidIntactDefeatRunsTheDropBeforeSixFragments()
    {
        Prepare(typeof(XSharp.Enemies.X2.HangedReploid));
        Target();
        var body = (XSharp.Enemies.X2.HangedReploid) Spawn(typeof(XSharp.Enemies.X2.HangedReploid));
        CompleteDiskSpawns();
        void Tick(Entity actor)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        engine.Player.Origin = body.Origin;
        Tick(body);
        Assert.False(body.Released);
        for (int i = 0; i < 3; i++) Tick(body);
        Assert.True(body.Released);
        Assert.Equal(8, body.Health.Floor());
        engine.RNG.UpdateSeed(0x466D);
        body.Health = 0;
        Assert.False(body.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<XSharp.Enemies.X2.X2EnemyExplosion>());
        engine.RNG.NextValue();
        Tick(body);
        Assert.Equal(0x79B9, engine.RNG.Value);
        Assert.Single(engine.Entities.OfType<XSharp.Enemies.X2.X2EnemyExplosion>());
        Assert.Empty(engine.Entities.OfType<XSharp.Enemies.X2.X2EnemyDebris>());
        engine.RNG.NextValue();
        Tick(body);
        Tick(Assert.Single(engine.Entities.OfType<XSharp.Enemies.X2.X2ActorDispatcher>()));
        Assert.True(body.MarkedToRemove);
        var parts = engine.Entities.OfType<XSharp.Enemies.X2.X2EnemyDebris>().ToArray();
        Assert.Equal(new byte[] { 0x99, 0x98, 0x97, 0x96, 0x95, 0x94 }, parts.Select(p => p.FragmentSubtype));
        Assert.Equal(0x2F44, engine.RNG.Value);
    }

    [Fact]
    public void HangedReploidSwaysThenReleasesWhenPlayerPassesUnderIt()
    {
        Prepare(typeof(XSharp.Enemies.X2.HangedReploid));
        Target();
        var enemy = (XSharp.Enemies.X2.HangedReploid) Spawn(typeof(XSharp.Enemies.X2.HangedReploid));
        for (int i = 0; i < 40; i++)
        {
            enemy.PreThink();
            enemy.DoFrame();
            enemy.PostThink();
        }
        Assert.InRange((double) enemy.Origin.X, 99, 101);
        Assert.Equal((FixedSingle) 100, enemy.Origin.Y);
        Assert.False(enemy.Released);
        engine.Player.Origin = enemy.Origin;
        enemy.PreThink();
        enemy.DoFrame();
        enemy.PostThink();
        Assert.True(enemy.Released);
        Assert.True(enemy.Gravity > 0);
        enemy.PreThink();
        enemy.DoFrame();
        enemy.PostThink(); // Native release initializes velocity first.
        enemy.PreThink();
        enemy.DoFrame();
        enemy.PostThink();
        Assert.True(enemy.Origin.Y > 100);
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void HammaHammaShieldBlocksTheFrontButExposesItsBack(bool facingLeft)
    {
        Prepare(typeof(XSharp.Enemies.X3.HammaHamma));
        Prepare(typeof(XSharp.Enemies.X1.Iworm));
        var enemy = Spawn(typeof(XSharp.Enemies.X3.HammaHamma));
        var attacker = Spawn(typeof(XSharp.Enemies.X1.Iworm));
        enemy.Direction = facingLeft ? Direction.LEFT : Direction.RIGHT;
        attacker.Origin = (facingLeft ? 50 : 150, 100);
        var health = enemy.Health;
        attacker.Hurt(enemy, 1);
        Assert.Equal(health, enemy.Health);
        attacker.Origin = (facingLeft ? 150 : 50, 100);
        attacker.Hurt(enemy, 1);
        Assert.Equal(health - 1, enemy.Health);
    }
    [Theory]
    [InlineData(OriginalGame.X1)]
    [InlineData(OriginalGame.X2)]
    public void EnemyModulesDoNotTurnUnoccupiedRideArmorIntoHostileActors(OriginalGame game)
    {
        engine.Content.RegisterModule(game == OriginalGame.X1 ? new XSharp.Enemies.X1.X1EnemiesModule() : new XSharp.Enemies.X2.X2EnemiesModule());
        Assert.True(engine.Content.TryCreate(game, 0x2F, engine, 1, (100, 100), out var actor));
        Assert.Null(actor);
    }
    [Theory]
    [InlineData(typeof(XSharp.Enemies.X1.BallDeVoux))]
    [InlineData(typeof(XSharp.Enemies.X2.CroakerHopper))]
    [InlineData(typeof(XSharp.Enemies.X3.NotorBanger))]
    public void ReviewedHoppersUseTerrainWhileUnreviewedHoppersStayIdle(Type type)
    {
        Prepare(type);
        Target();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        for (int x = 0; x < 512; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 192), CollisionData.SOLID);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 128), false);
        var enemy = Spawn(type);
        if (enemy is XSharp.Enemies.X3.NotorBanger banger)
            banger.JumpsAfterVolley = true;
        bool landed = false, jumped = false;
        for (int i = 0; i < 360; i++)
        {
            enemy.PreThink();
            enemy.DoFrame();
            enemy.PostThink();
            bool onFloor = enemy is XSharp.Enemies.X1.BallDeVoux ball ? ball.Motion.Airborne == 0 : enemy.Landed;
            if (onFloor)
                landed = true;
            if (landed && enemy.Velocity.Y < 0)
                jumped = true;
            // Check the actual integer support pixel, rather than the exclusive
            // edge of a combat box (SpriteCollider.DownCollider spans [-1,0)).
            FixedSingle floorProbe = enemy.WorldCollider.DownCollider.Top;
            if (enemy is XSharp.Enemies.X1.BallDeVoux nativeBall)
            {
                // Its ROM terrain probe is distinct from the taller damage box.
                int collider = nativeBall.Motion.ColliderAddress + 5;
                var source = nativeBall.Definition.Art.OriginalAnimation;
                floorProbe = enemy.Origin.Y.Floor() + (sbyte)source.Read(collider + 1, true) + source.Read(collider + 3, true) + Consts.WORLD_OFFSET.Y;
            }
            Assert.True(floorProbe <= 192, $"{type.Name} passed through the floor at {enemy.Origin}; floor probe={floorProbe}, hitbox={enemy.Hitbox.Bottom}, landed={onFloor}.");
        }
        if (enemy.UsesGenericController)
        {
            Assert.Equal(new Vector(100, 100), enemy.Origin);
            Assert.Equal(Vector.NULL_VECTOR, enemy.Velocity);
            Assert.False(landed);
            Assert.False(jumped);
            Assert.Equal("Idle", enemy.CurrentAnimationName);
            return;
        }
        Assert.True(landed, $"No landing: origin={enemy.Origin} velocity={enemy.Velocity} gravity={(double) enemy.Gravity} collision={enemy.CheckCollisionWithWorld} marked={enemy.MarkedToRemove} age={enemy.ControllerAge}");
        Assert.True(jumped, "Landed but did not jump");
    }

    private void Floor()
    {
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        for (int x = 0; x < 512; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 192), CollisionData.SOLID);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 128), false);
    }
    [Fact]
    public void CreeperUsesNativeAirSpeedThenHalfPixelGroundSpeedWithoutMovingTwice()
    {
        Prepare(typeof(XSharp.Enemies.X1.Creeper));
        Floor();
        Target();
        var enemy = (XSharp.Enemies.X1.Creeper) Spawn(typeof(XSharp.Enemies.X1.Creeper));
        enemy.KillOnOffscreen = false;
        Vector previous = enemy.Origin;
        enemy.PreThink();
        enemy.DoFrame();
        enemy.PostThink();
        Assert.Equal((FixedSingle) 2, (enemy.Origin.X - previous.X).Abs);
        Assert.Equal((FixedSingle) 0.25, enemy.Origin.Y - previous.Y);
        Assert.Equal(8, enemy.NativeState.Frame);
        for (int frame = 0; frame < 90 && enemy.NativeState.Mode != 6; frame++)
        {
            enemy.PreThink();
            enemy.DoFrame();
            enemy.PostThink();
        }
        Assert.Equal(6, enemy.NativeState.Mode);
        Assert.Equal((FixedSingle) 0.5, enemy.Velocity.X.Abs);
        previous = enemy.Origin;
        enemy.PreThink();
        enemy.DoFrame();
        enemy.PostThink();
        Assert.Equal((FixedSingle) 0.5, (enemy.Origin.X - previous.X).Abs);
        Assert.Equal(previous.Y, enemy.Origin.Y);
    }
    private void PrepareEnemyExplosion()
    {
        var explosion = new MemorySheet();
        explosion.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = Get<List<SpriteSheet>>("spriteSheets").Count;
        Get<List<SpriteSheet>>("spriteSheets").Add(explosion);
        var soundChannel = new Mock<XSharp.Engine.Sound.SoundChannel>(1f);
        soundChannel.Protected().Setup<XSharp.Engine.Sound.ISoundStream>("CreateSoundStream").Returns(new Mock<XSharp.Engine.Sound.ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(soundChannel.Object, 8).ToList());
        Set("precachedSounds", new List<XSharp.Engine.Sound.PrecachedSound> { new("Enemy Die (1)", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Enemy Die (1)"] = 0 });
    }

    private void PrepareFamily(Type type, HashSet<Type> visited)
    {
        if (!visited.Add(type))
            return;
        var d = Prepare(type);
        if (d.Profile.ChildType is { } child)
            PrepareFamily(child, visited);
        if (d.Profile.DeathChildType is { } survivor)
            PrepareFamily(survivor, visited);
        if (type == typeof(XSharp.Enemies.X2.WeatherSeed))
        {
            PrepareFamily(typeof(XSharp.Enemies.X2.Sabottein), visited);
            PrepareFamily(typeof(XSharp.Enemies.X2.Rightod), visited);
        }
        if (type == typeof(XSharp.Enemies.X2.Slidame))
            PrepareSlidameParts();
    }
    private void CompleteSpawns()
    {
        foreach (var sprite in engine.Entities.OfType<Sprite>().Where(e => e.Spawning).ToArray())
        {
            sprite.NotifySpawn();
            sprite.PostSpawn();
        }
        Get<EntitySet<Entity>>("spawnedEntities").Clear();
    }
    [Theory, MemberData(nameof(Actors))]
    public void EveryActorAndItsSpawnedEntitiesRunACompleteArenaEncounter(Type type)
    {
        PrepareFamily(type, []);
        PrepareEnemyExplosion();
        Floor();
        Target();
        var actor = Spawn(type);
        actor.KillOnOffscreen = false;
        CompleteSpawns();
        for (int frame = 0; frame < 240; frame++)
        {
            foreach (var sprite in engine.Entities.OfType<Sprite>().Where(e => e is ContentEnemy or EnemyShot or XSharp.Enemies.X3.VictoroidBullet or XSharp.Enemies.X2.SeaCanthllerPart && e.Alive && !e.MarkedToRemove).ToArray())
            {
                sprite.PreThink();
                sprite.DoFrame();
                sprite.PostThink();
                Assert.NotNull(sprite.CurrentAnimation);
            }
            CompleteSpawns();
        }
        Assert.True(actor.ControllerAge > 0);
        Assert.InRange(engine.Entities.Count, 2, 100);
    }
    [Theory]
    [InlineData(false, typeof(XSharp.Enemies.X2.Sabottein))]
    [InlineData(true, typeof(XSharp.Enemies.X2.Rightod))]
    public void WeatherSeedHatchesOneWeatherSpecificCreatureOnImpact(bool rainy, Type childType)
    {
        PrepareFamily(typeof(XSharp.Enemies.X2.WeatherSeed), []);
        Floor();
        var seed = (XSharp.Enemies.X2.WeatherSeed) Spawn(typeof(XSharp.Enemies.X2.WeatherSeed));
        seed.Rainy = rainy;
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        for (int i = 0; i < 80 && !seed.MarkedToRemove; i++)
        {
            seed.PreThink();
            seed.DoFrame();
            seed.PostThink();
            if (seed.MarkedToRemove)
            {
                // A planted child may adjust to the floor on its own spawn.
                var pending = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != seed);
                Assert.Equal(seed.PixelOrigin, pending.Origin);
            }
            CompleteSpawns();
        }
        Assert.False(seed.UsesGenericController);
        Assert.True(seed.MarkedToRemove);
        var child = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != seed);
        Assert.Equal(childType, child.GetType());
        Assert.False(child.MarkedToRemove);
        var cue = Assert.Single(requests);
        Assert.Equal(0x2C, cue.Command);
        Assert.Equal("Weather capsule impact", cue.Action);
    }
    [Fact]
    public void BattonM501PreservesItsGuaranteedExtraLifeReward()
    {
        Prepare(typeof(XSharp.Enemies.X1.BattonM501));
        var actor = Spawn(typeof(XSharp.Enemies.X1.BattonM501));
        Assert.Equal((ulong) 100, actor.LifeUpDropOdd);
        Assert.Equal((ulong) 100, actor.TotalDropOdd);
    }

    [Theory]
    [InlineData(0, Direction.LEFT, -16, -25, -768, 768)]
    [InlineData(1, Direction.LEFT, 0, -30, -160, 1536)]
    [InlineData(0, Direction.RIGHT, 16, -25, 768, 768)]
    [InlineData(1, Direction.RIGHT, 0, -30, 160, 1536)]
    public void NotorBangerEmitsItsSmallNativeShotWithEachOriginalLaunchVector(byte distance, Direction facing, int dx, int dy, int rawX, int rawY)
    {
        Prepare(typeof(XSharp.Enemies.X3.NotorBanger));
        var type = typeof(XSharp.Enemies.X3.NotorBanger).Assembly.GetType("XSharp.Enemies.X3.NotorBangerShot")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var actor = Spawn(typeof(XSharp.Enemies.X3.NotorBanger));
        actor.Direction = facing;
        typeof(XSharp.Enemies.X3.NotorBanger).GetField("distanceKind", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(actor, distance);
        typeof(XSharp.Enemies.X3.NotorBanger).GetMethod("FireNativeShot", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, null);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != actor);
        shot.NotifySpawn();
        shot.PostSpawn();
        Vector muzzle = actor.Origin + (dx, dy);
        Assert.Equal(facing, shot.Direction);
        Assert.Equal(muzzle, shot.Origin);
        Assert.Equal(12, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
        Assert.Equal((FixedSingle) 2, shot.ContactDamage);
        for (int update = 1; update <= 4; update++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            Assert.Equal(muzzle + new Vector(FixedSingle.FromSubpixels(rawX * update),
                FixedSingle.FromSubpixels(-rawY * update + 64 * update * (update + 1) / 2)), shot.Origin);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(rawX), FixedSingle.FromSubpixels(-rawY + 64 * update)), shot.Velocity);
        }
    }
    [Theory]
    [InlineData(0, Direction.LEFT, 16)]
    [InlineData(1, Direction.LEFT, 27)]
    [InlineData(2, Direction.LEFT, 28)]
    [InlineData(0, Direction.RIGHT, 16)]
    [InlineData(1, Direction.RIGHT, 27)]
    [InlineData(2, Direction.RIGHT, 28)]
    public void BariteLaserNativeBeamKeepsItsSelectedFlightFormAfterGrowth(byte kind, Direction facing, int expectedFrame)
    {
        Prepare(typeof(XSharp.Enemies.X2.BariteLaser));
        var type = typeof(XSharp.Enemies.X2.BariteLaser).Assembly.GetType("XSharp.Enemies.X2.BariteLaserBeam")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var beam = (ContentEnemy) engine.Entities.Create(type, new
        {
            Origin = new Vector(100, 100),
            Kind = kind,
            Facing = facing
        }).Target;
        beam.Spawn();
        beam.NotifySpawn();
        beam.PostSpawn();
        Assert.Equal(13, beam.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) 12, beam.CurrentAnimation.CurrentFrameBoundingBox.Width);
        int updates = 0;
        while (beam.ContactDamage == 0 && updates++ < 32)
        {
            beam.PreThink();
            beam.DoFrame();
            beam.PostThink();
        }
        Assert.Equal((FixedSingle) 2, beam.ContactDamage);
        for (int frame = 0; frame < 4; frame++)
        {
            Assert.Equal(expectedFrame, beam.CurrentAnimation.CurrentFrame);
            Assert.Equal((FixedSingle) 8, beam.CurrentAnimation.CurrentFrameBoundingBox.Width);
            Assert.Equal((FixedSingle) 8, beam.CurrentAnimation.CurrentFrameBoundingBox.Height);
            Assert.Equal(facing, beam.Direction);
            beam.PreThink();
            beam.DoFrame();
            beam.PostThink();
        }
    }
    [Theory]
    [InlineData(Direction.LEFT, -1)]
    [InlineData(Direction.RIGHT, 1)]
    public void RefleczerNativeBeamChangesFromChargeToItsSmallFlightSprite(Direction facing, int sign)
    {
        Prepare(typeof(XSharp.Enemies.X2.Refleczer));
        var type = typeof(XSharp.Enemies.X2.Refleczer).Assembly.GetType("XSharp.Enemies.X2.RefleczerBeam")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var beam = (ContentEnemy) engine.Entities.Create(type, new
        {
            Origin = new Vector(100, 100),
            Facing = facing,
            NativeVelocityX = (short) (sign * 0x100),
            NativeVelocityY = (short) 0
        }).Target;
        beam.Spawn();
        beam.NotifySpawn();
        beam.PostSpawn();
        Assert.Equal(20, beam.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) 16, beam.CurrentAnimation.CurrentFrameBoundingBox.Width);
        for (int frame = 0; frame < 11; frame++)
        {
            beam.PreThink();
            beam.DoFrame();
            beam.PostThink();
            Assert.Equal((FixedSingle) 0, beam.ContactDamage);
        }
        beam.PreThink();
        beam.DoFrame();
        beam.PostThink();
        Assert.Equal((FixedSingle) 1, beam.ContactDamage);
        Assert.Equal(16, beam.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) 8, beam.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal((FixedSingle) 8, beam.CurrentAnimation.CurrentFrameBoundingBox.Height);
        Assert.Equal((FixedSingle) 4, beam.Hitbox.Width);
        Vector before = beam.Origin;
        beam.PreThink();
        beam.DoFrame();
        beam.PostThink();
        Assert.Equal(before + (sign, 0), beam.Origin);
        Assert.Equal(facing, beam.Direction);
    }
    [Fact]
    public void DrillWayingDoesNotTurnItsCosmeticDustIntoHorizontalBullets()
    {
        Prepare(typeof(XSharp.Enemies.X3.DrillWaying));
        Target();
        var actor = Spawn(typeof(XSharp.Enemies.X3.DrillWaying));
        actor.KillOnOffscreen = false;
        for (int frame = 0; frame < 180; frame++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(180, actor.ControllerAge);
    }
    private static void AdvanceCrablaster(ContentEnemy actor, int frames)
    {
        for (int i = 0; i < frames; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(false, -1)]
    [InlineData(true, 1)]
    public void CrablasterFiresTwoDiagonalSparksAfter48Ticks(bool ceiling, int sign)
    {
        var type = typeof(XSharp.Enemies.X3.Crablaster);
        Prepare(type);
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var actor = Spawn(type);
        actor.UpsideDown = ceiling;
        AdvanceCrablaster(actor, 47);
        Assert.Empty(requests);
        AdvanceCrablaster(actor, 1);
        Assert.Equal(2, requests.Count);
        Assert.All(requests, cue => { Assert.Equal(0x38, cue.Command); Assert.Equal(type.FullName, cue.Source); });
        var shots = engine.Entities.OfType<ContentEnemy>().Where(e => e != actor).OrderBy(e => e.Origin.X.Floor()).ToArray();
        Assert.Equal(2, shots.Length);
        for (int index = 0; index < 2; index++)
        {
            int dx = index == 0 ? -1 : 1;
            var shot = shots[index];
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
            var muzzle = actor.Origin + (dx * 16, sign * 10);
            var speed = new Vector(FixedSingle.FromSubpixels(dx * 361), FixedSingle.FromSubpixels(sign * 361));
            Assert.Equal(speed, shot.Velocity);
            Assert.Equal(3, shot.Health.Floor());
            int[] images = [11, 12, 33];
            for (int tick = 0; tick < 12; tick++)
            {
                Assert.Equal(images[tick / 2 % 3], shot.CurrentAnimation.CurrentFrame);
                Assert.Equal(muzzle + speed * tick, shot.Origin);
                AdvanceCrablaster(shot, 1);
            }
        }
        Assert.Equal(2, requests.Count);
    }

    private ContentEnemy FireHelitMissile(Direction facing, ushort subtype, byte heightVariant)
    {
        Prepare(typeof(XSharp.Enemies.X3.Helit));
        var type = typeof(XSharp.Enemies.X3.Helit).Assembly.GetType("XSharp.Enemies.X3.HelitMissile")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var actor = Spawn(typeof(XSharp.Enemies.X3.Helit));
        actor.Origin = (500, 100);
        actor.Direction = facing;
        ((XSharp.Enemies.X3.Helit) actor).HorizontalApproach = (subtype & 0x80) != 0;
        typeof(XSharp.Enemies.X3.Helit).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(600, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != actor);
        type.GetProperty("HeightVariant")!.SetValue(shot, heightVariant);
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.KillOnOffscreen = false;
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        Assert.Equal((subtype & 0x80) != 0, (bool) type.GetProperty("DropBeforeTurn")!.GetValue(shot)!);
        Assert.Equal((ushort) 0, shot.Subtype);
        Assert.Equal(facing, shot.Direction);
        Assert.Equal(new Vector(500, 110), shot.Origin);
        Assert.Equal((FixedSingle) 6, shot.Health); // $04:EF13 writes HP to +27, damage to +26.
        Assert.Equal((FixedSingle) 3, shot.ContactDamage);
        Assert.Equal(9, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal((FixedSingle) 10, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
        Assert.Equal((FixedSingle) 12, shot.Hitbox.Width);
        Assert.Equal((FixedSingle) 12, shot.Hitbox.Height);
        return shot;
    }
    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void BladyRollsWithNativeVelocityGravityAndBodyFramesWithoutDustBoomerangs(int sign)
    {
        Prepare(typeof(XSharp.Enemies.X3.Blady));
        var player = Target();
        player.Origin = (100 + sign * 80, 100);
        var actor = (XSharp.Enemies.X3.Blady) Spawn(typeof(XSharp.Enemies.X3.Blady));
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(actor, false);
        actor.KillOnOffscreen = false;
        Assert.Equal((FixedSingle) 16, actor.Health);
        Assert.Equal((FixedSingle) 26, actor.Hitbox.Width);
        for (int tick = 1; tick <= 15; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            Assert.Equal(new Vector(100 + sign * tick, 100 + FixedSingle.FromSubpixels(64 * tick * (tick - 1) / 2)), actor.Origin);
            Assert.Equal((short) (sign * 256), actor.NativeState.VelocityX);
            Assert.Equal((ushort) (480 - tick), actor.NativeState.RemainingWalkTicks);
            Assert.Equal(new[] { 0, 1, 15, 0 }[tick / 5], actor.CurrentAnimation.CurrentFrame);
        }
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }
    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void BladyDefersItsBusterTriggeredDeploymentUntilLandingThenUsesOriginalAcceleration(int sign)
    {
        Prepare(typeof(XSharp.Enemies.X3.Blady));
        Floor();
        var player = Target();
        player.Origin = (100 + sign * 80, 100);
        var actor = (XSharp.Enemies.X3.Blady) Spawn(typeof(XSharp.Enemies.X3.Blady));
        actor.KillOnOffscreen = false;
        typeof(XSharp.Enemies.X3.Blady).GetMethod("OnTakeDamagePost", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(actor, [new XSharp.Engine.Entities.Weapons.BusterLemon(), (FixedSingle) 1]);
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        Assert.False(actor.NativeState.Deploying);
        for (int tick = 0; tick < 60 && !actor.NativeState.Deploying; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.True(actor.NativeState.Deploying);
        var heightBefore = actor.Origin.Y;
        ushort lifeBefore = actor.NativeState.RemainingWalkTicks;
        for (int tick = 0; tick < 60 && !actor.NativeState.Deployed; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            Assert.False(actor.MarkedToRemove);
        }
        Assert.True(actor.NativeState.Deployed);
        Assert.False(actor.NativeState.Deploying);
        Assert.Equal(lifeBefore, actor.NativeState.RemainingWalkTicks);
        Assert.Equal(heightBefore - 10, actor.Origin.Y);
        Assert.Equal((FixedSingle) 42, actor.Hitbox.Width);
        Assert.Equal((FixedSingle) 44, actor.Hitbox.Height);
        Assert.Equal((short) 0, actor.NativeState.VelocityX);
        for (int tick = 1; tick <= 16; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            Assert.False(actor.MarkedToRemove);
            Assert.Equal((short) (sign * 32 * tick), actor.NativeState.VelocityX);
        }
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        Assert.Equal((short) (sign * 512), actor.NativeState.VelocityX);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }
    [Fact]
    public void BladyRetainsItsNativeFiniteWalkLifetime()
    {
        Prepare(typeof(XSharp.Enemies.X3.Blady));
        PrepareVictoroidEffects();
        var player = Target();
        player.Origin = (500, 100);
        var actor = (XSharp.Enemies.X3.Blady) Spawn(typeof(XSharp.Enemies.X3.Blady));
        actor.KillOnOffscreen = false;
        typeof(Sprite).GetProperty(nameof(Sprite.CheckCollisionWithWorld))!.SetValue(actor, false);
        for (int tick = 1; tick <= 479; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
            Assert.False(actor.MarkedToRemove);
        }
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        // $07:8664 ends movement at 480, then $07:86DC requests effects
        // and finally releases the record. Only a weapon kill rolls a drop.
        Assert.Equal((ushort) 0, actor.NativeState.RemainingWalkTicks);
        Assert.False(actor.MarkedToRemove);
        var end = actor.Origin;
        var seed = engine.RNG.Value;
        StepBladyEntity(actor);
        Assert.Equal(end, actor.Origin);
        Assert.False(actor.Visible);
        Assert.Single(engine.Entities.OfType<X3SmallExplosionEffect>());
        Assert.Equal(4, engine.Entities.OfType<XSharp.Enemies.X3.X3ShatterPiece>().Count());
        Assert.Equal(seed, engine.RNG.Value);
        StepBladyEntity(actor);
        Assert.True(actor.MarkedToRemove);
        Assert.Equal(seed, engine.RNG.Value);
    }
    [Theory]
    [InlineData(Direction.RIGHT, 100, -100, 4, 722, -722)]
    [InlineData(Direction.RIGHT, 100, 0, 8, 1024, 0)]
    [InlineData(Direction.RIGHT, 100, 100, 12, 722, 722)]
    [InlineData(Direction.RIGHT, -100, 0, 12, 722, 722)]
    [InlineData(Direction.LEFT, -100, -100, 28, -722, -722)]
    [InlineData(Direction.LEFT, -100, 0, 24, -1024, 0)]
    [InlineData(Direction.LEFT, -100, 100, 20, -722, 722)]
    [InlineData(Direction.LEFT, 100, 0, 20, -722, 722)]
    public void CragManLaunchesItsNativeRockWithClampedIntegerAimAndNoInventedBallisticArc(
        Direction facing, int dx, int dy, byte code, int rawX, int rawY)
    {
        Prepare(typeof(XSharp.Enemies.X1.CragMan));
        var type = typeof(XSharp.Enemies.X1.CragMan).Assembly.GetType("XSharp.Enemies.X1.CragManRock")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var actor = Spawn(typeof(XSharp.Enemies.X1.CragMan));
        actor.Direction = facing;
        Vector muzzle = actor.Origin + (facing == Direction.RIGHT ? 22 : -22, -8);
        typeof(XSharp.Enemies.X1.CragMan).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [muzzle + (dx, dy)]);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e != actor);
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.KillOnOffscreen = false;
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(code, type.GetProperty("AimCode")!.GetValue(shot));
        Assert.Equal((ushort) 0x17, shot.Subtype);
        Assert.Equal(facing, shot.Direction);
        Assert.Equal(muzzle, shot.Origin);
        Assert.Equal(23, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal((FixedSingle) 16, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
        Assert.Equal((FixedSingle) 2, shot.Health);
        Assert.Equal((FixedSingle) 2, shot.ContactDamage);
        Assert.False(shot.CheckCollisionWithWorld);
        Assert.Equal(FixedSingle.ZERO, shot.GetGravity());
        for (int tick = 1; tick <= 8; tick++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(rawX), FixedSingle.FromSubpixels(rawY)), shot.Velocity);
            Assert.Equal(muzzle + new Vector(FixedSingle.FromSubpixels(rawX * tick), FixedSingle.FromSubpixels(rawY * tick)), shot.Origin);
            Assert.Equal(23, shot.CurrentAnimation.CurrentFrame);
        }
    }
    [Theory]
    [InlineData(Direction.LEFT, 0, -608)]
    [InlineData(Direction.RIGHT, 0, 608)]
    [InlineData(Direction.LEFT, 1, -576)]
    [InlineData(Direction.RIGHT, 1, 576)]
    public void HelitMissileUsesItsNativeSpriteLateralSpeedAndLifetime(Direction facing, byte variant, int rawX)
    {
        var shot = FireHelitMissile(facing, 0, variant);
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        // Native initialization and lateral selection do not apply movement twice on the first tick.
        Assert.Equal(new Vector(500, 110), shot.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(rawX), 0), shot.Velocity);
        for (int update = 1; update <= 119; update++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            Assert.False(shot.MarkedToRemove);
            Assert.Equal(new Vector(500 + FixedSingle.FromSubpixels(rawX * update), 110), shot.Origin);
            Assert.Equal(9, shot.CurrentAnimation.CurrentFrame);
        }
        Vector beforeExpiry = shot.Origin;
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        Assert.True(shot.MarkedToRemove);
        Assert.Equal(beforeExpiry, shot.Origin);
    }
    [Theory]
    [InlineData(Direction.LEFT, 0, -608)]
    [InlineData(Direction.RIGHT, 0, 608)]
    [InlineData(Direction.LEFT, 1, -576)]
    [InlineData(Direction.RIGHT, 1, 576)]
    public void HelitHighSubtypeMissileDropsBeforeTurningAtItsNativeHeight(Direction facing, byte variant, int rawX)
    {
        var player = Target();
        player.Origin = (600, variant == 0 ? 114 : 138);
        var shot = FireHelitMissile(facing, 0x80, variant);
        for (int update = 1; update <= 4; update++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
            Assert.Equal(new Vector(500, 110 + update), shot.Origin);
            Assert.Equal(update < 4 ? new Vector(0, 1) : new Vector(FixedSingle.FromSubpixels(rawX), 0), shot.Velocity);
        }
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        Assert.Equal(new Vector(500 + FixedSingle.FromSubpixels(rawX), 114), shot.Origin);
    }
    [Fact]
    public void SnowRiderPilotFiresItsSmallBulletInsteadOfVehicleAndEquipmentDebris()
    {
        Prepare(typeof(XSharp.Enemies.X3.SnowRiderPilot));
        var actor = Spawn(typeof(XSharp.Enemies.X3.SnowRiderPilot));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        shot.NotifySpawn();
        shot.PostSpawn();
        for (int frame = 0; frame < 24; frame++)
        {
            Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
            Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
    }
    [Fact]
    public void SnowRiderUsesOnlyTheSmallPelletFrameBeforeContact()
    {
        Prepare(typeof(XSharp.Enemies.X3.SnowRider));
        Floor();
        var actor = Spawn(typeof(XSharp.Enemies.X3.SnowRider));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<XSharp.Enemies.X3.SnowRiderPellet>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        for (int frame = 0; frame < 24; frame++)
        {
            Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
            Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
    }
    [Fact]
    public void WildTankShotKeepsItsOriginalInitialFormInsteadOfCyclingIntoDebris()
    {
        Prepare(typeof(XSharp.Enemies.X3.WildTank));
        var actor = Spawn(typeof(XSharp.Enemies.X3.WildTank));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<XSharp.Enemies.X3.WildTankShell>());
        shot.NotifySpawn();
        shot.PostSpawn();
        // The shell switches to the horizontal pose on the fifteenth flight update.
        for (int frame = 0; frame < 15; frame++)
        {
            Assert.Equal((FixedSingle) 32, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
            Assert.Equal((FixedSingle) 32, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        Assert.Equal(13, shot.CurrentAnimation.CurrentFrame);
    }
    [Fact]
    public void HeadGunnerCustomerShotNeverChangesIntoItsDetachedArm()
    {
        Prepare(typeof(XSharp.Enemies.X3.HeadGunnerCustomer));
        var actor = Spawn(typeof(XSharp.Enemies.X3.HeadGunnerCustomer));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<XSharp.Enemies.X3.HeadGunnerShot>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        for (int frame = 0; frame < 24; frame++)
        {
            Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
            Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
    }
    [Fact]
    public void DiskBoyThrowsTheOriginalSpinningDiscWithoutMixingInItsHeldShieldPose()
    {
        Prepare(typeof(XSharp.Enemies.X2.DiskBoy08));
        var actor = Spawn(typeof(XSharp.Enemies.X2.DiskBoy08));
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(150, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<XSharp.Enemies.X2.DiskBoyProjectile>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal((FixedSingle) (-4), shot.Velocity.X);
        for (int frame = 0; frame < 12; frame++)
        {
            Assert.Equal((FixedSingle) 32, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
            Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
    }
    [Fact]
    public void WindTurbineWaitsForOriginalProximityAndNeverFiresCopiesOfItsFan()
    {
        Prepare(typeof(XSharp.Enemies.X3.WindTurbine));
        var player = Target();
        var turbine = (XSharp.Enemies.X3.WindTurbine) Spawn(typeof(XSharp.Enemies.X3.WindTurbine));
        player.Origin = turbine.Origin + (160, -10);
        turbine.PreThink();
        turbine.DoFrame();
        turbine.PostThink();
        Assert.False(turbine.WindActive);
        Assert.False(turbine.Visible);
        player.Origin = turbine.Origin + (159, -10);
        for (int frame = 0; frame < 200; frame++)
        {
            turbine.PreThink();
            turbine.DoFrame();
            turbine.PostThink();
        }
        Assert.True(turbine.WindActive);
        Assert.True(turbine.Visible);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(0, turbine.CurrentAnimation.CurrentFrame);
    }
    [Theory]
    [InlineData(0, -1, true)]
    [InlineData(31, -1, true)]
    [InlineData(-31, 0, true)]
    [InlineData(32, -1, false)]
    [InlineData(-32, -1, false)]
    [InlineData(0, 1, false)]
    public void WindTurbineLiftsOnlyItsOriginalColumnWithoutChangingPlayerVelocity(int dx, int dy, bool lifted)
    {
        Prepare(typeof(XSharp.Enemies.X3.WindTurbine));
        var player = Target();
        var turbine = Spawn(typeof(XSharp.Enemies.X3.WindTurbine));
        player.Origin = turbine.Origin + (dx, dy);
        player.Velocity = (2, -1);
        turbine.PreThink();
        turbine.DoFrame();
        turbine.PostThink();
        Vector before = player.Origin;
        turbine.PreThink();
        turbine.DoFrame();
        turbine.PostThink();
        Assert.Equal(lifted, player.InUpdraft);
        Assert.Equal(before + (0, lifted ? -6 : 0), player.Origin);
        Assert.Equal(new Vector(2, -1), player.Velocity);
        player.Origin = turbine.Origin + (32, 0);
        turbine.PreThink();
        turbine.DoFrame();
        turbine.PostThink();
        Assert.False(player.InUpdraft);
    }
    [Fact]
    public void X3SystemEvent10DoesNotSpawnTheMisidentifiedRayTrapperOrHotareecaCopy()
    {
        engine.Content.RegisterModule(new XSharp.Enemies.X3.X3EnemiesModule());
        Assert.False(engine.Content.TryCreate(OriginalGame.X3, 0x10, engine, 0, (100, 100), out var actor));
        Assert.Null(actor);
        Assert.Empty(engine.Entities.OfType<ContentEnemy>());
        Assert.Equal(EnemyAttack.None, XSharp.Enemies.X3.RayTrapper.Data.Profile.Attack);
        Assert.Empty(XSharp.Enemies.X3.RayTrapper.Data.Art.Shot);
    }
    [Fact]
    public void AllPrimaryFactoriesAreReachableThroughTheActualGameModules()
    {
        engine.Content.RegisterModule(new XSharp.Enemies.X1.X1EnemiesModule());
        engine.Content.RegisterModule(new XSharp.Enemies.X2.X2EnemiesModule { EnableAclanda = true });
        engine.Content.RegisterModule(new XSharp.Enemies.X3.X3EnemiesModule());
        foreach (var definition in XSharp.Enemies.X1.X1EnemyRoster.Definitions
            .Concat(XSharp.Enemies.X2.X2EnemyRoster.Definitions).Concat(XSharp.Enemies.X3.X3EnemyRoster.Definitions))
        {
            Prepare(definition.ActorType);
            Assert.True(engine.Content.TryCreate(Enum.Parse<OriginalGame>(definition.Art.Game, true),
                (ushort) definition.Art.EventId, engine, 0, (100, 100), out var entity));
            Assert.Equal(definition.ActorType, entity.GetType());
        }
    }
    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, null);
    }

    private sealed class MemorySheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, box, hitbox, null!, true);
            frames.Add(frame);
            return frame;
        }
    }
}
