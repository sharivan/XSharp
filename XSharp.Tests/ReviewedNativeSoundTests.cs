using System.Reflection;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void JellySeekerRequestsItsStageBankOnlyOnDischargeMarkers()
    {
        Prepare(typeof(XSharp.Enemies.X2.JellySeeker));
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        engine.RNG.UpdateSeed(15);
        var actor = Spawn(typeof(XSharp.Enemies.X2.JellySeeker));
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        for (int tick = 0; tick < 20; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Empty(requests);
        for (int tick = 0; tick < 180; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Equal(60, requests.Count);
        Assert.Equal(new Vector(100, 100), actor.Origin);
        Assert.All(requests, r =>
        {
            Assert.Equal(XSharp.Engine.Content.OriginalGame.X2, r.Game);
            Assert.Equal("Song-15", r.Context);
            Assert.Equal(0x74, r.Command);
            Assert.Equal("Jelly Seeker electric discharge", r.Action);
        });
        Assert.Equal(XSharp.Enemies.Common.Native.JellySeekerPhase.Choosing, ((XSharp.Enemies.X2.JellySeeker) actor).Phase);
    }

    [Theory]
    [InlineData(126)]
    [InlineData(800)]
    public void FlamePillarUsesItsPlacedEventForLifetimeAndQueuesEmergenceBeforeItsFirstMovement(int depth)
    {
        Prepare(typeof(XSharp.Enemies.X1.FlamePillar));
        engine.Camera.SetOrigin(new Vector(100, 116), false);
        XSharp.Enemies.X1.FlamePillar actor = engine.Entities.Create<XSharp.Enemies.X1.FlamePillar>(new
        {
            Origin = new Vector(100, 100),
            EmergenceDepth = (XSharp.Math.Fixed.FixedSingle) depth
        });
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        Assert.True(actor.IsInLiveArea(VectorKind.ORIGIN));
        Assert.False(actor.IsOffscreen(VectorKind.ORIGIN));
        for (int tick = 0; tick < 47; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.True(actor.Alive);
        Assert.Empty(requests);
        Assert.Equal((double) (100 + depth), (double) actor.Origin.Y);
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        var request = Assert.Single(requests);
        Assert.Equal(0x3F, request.Command);
        Assert.Equal("Common", request.Context);
        Assert.Equal(XSharp.Engine.Content.OriginalGame.X1, request.Game);
        Assert.Equal((double) (100 + depth), (double) actor.Origin.Y);
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        Assert.Equal(100 + depth - 1.5, (double) actor.Origin.Y);
        Assert.Single(requests);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EarthCommanderQueuesOnceAfterEachVolleyAttemptIncludingRejectedAllocation(bool exhausted)
    {
        Prepare(typeof(XSharp.Enemies.X3.EarthCommander));
        var actor = Spawn(typeof(XSharp.Enemies.X3.EarthCommander));
        var requests = new List<NativeSoundRequest>();
        var countsAtRequest = new List<int>();
        engine.NativeSoundRequested += request => { requests.Add(request); countsAtRequest.Add(engine.Entities.OfType<XSharp.Enemies.X3.EarthCommanderArc>().Count()); };
        var slots = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            if (exhausted)
                slots.SetValue(engine.Entities, XSharp.Engine.Consts.MAX_ENTITIES - 8);
            for (int volley = 0; volley < 3; volley++)
                typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(200, 100)]);
            Assert.Equal(exhausted ? new[] { 0, 0, 0 } : new[] { 2, 4, 6 }, countsAtRequest);
            Assert.Equal(3, requests.Count);
            Assert.All(requests, request =>
            {
                Assert.Equal(XSharp.Engine.Content.OriginalGame.X3, request.Game);
                Assert.Equal(0x13, request.Command);
                Assert.Equal("Common", request.Context);
                Assert.Equal("Earth Commander volley launch", request.Action);
            });
            Assert.Equal(new[] { 13, 14, 15, 16 }, actor.Definition.Art.Shot);
            foreach (var shot in engine.Entities.OfType<XSharp.Enemies.X3.EarthCommanderArc>())
            {
                shot.NotifySpawn();
                shot.PostSpawn();
                for (int tick = 0; tick < 7; tick++)
                {
                    Assert.Contains((int) shot.CurrentAnimation.CurrentFrameBoundingBox.Width, new[] { 32, 31, 47 });
                    Assert.Equal(8, (int) shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
                    shot.PreThink();
                    shot.DoFrame();
                    shot.PostThink();
                }
                Assert.True(shot.MarkedToRemove);
            }
            Assert.Equal(3, requests.Count);
        }
        finally { slots.SetValue(engine.Entities, previous); }
    }

    [Theory]
    [InlineData(typeof(XSharp.Enemies.X3.WalkBlaster), (byte) 0x29, new int[] { 16, 14 }, 8, false)]
    [InlineData(typeof(XSharp.Enemies.X3.WalkBlaster), (byte) 0x29, new int[] { 16, 14 }, 8, true)]
    public void ReviewedX3LaunchCuesRequireAcceptedProjectiles(Type type, byte command, int[] flightWidths, int height, bool exhausted)
    {
        Prepare(type);
        var actor = Spawn(type);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var slots = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            if (exhausted)
                slots.SetValue(engine.Entities, XSharp.Engine.Consts.MAX_ENTITIES - 8);
            for (int shot = 0; shot < 3; shot++)
                typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(200, 100)]);
            Assert.Equal(exhausted ? 0 : 3, requests.Count);
            Assert.Equal(exhausted ? 0 : 3, engine.Entities.OfType<EnemyShot>().Count());
            Assert.All(requests, request =>
            {
                Assert.Equal(XSharp.Engine.Content.OriginalGame.X3, request.Game);
                Assert.Equal(command, request.Command);
                Assert.Equal("Common", request.Context);
                Assert.Equal(type.FullName, request.Source);
            });
            foreach (var child in engine.Entities.OfType<EnemyShot>())
            {
                child.NotifySpawn();
                child.PostSpawn();
                for (int tick = 0; tick < 18; tick++)
                {
                    // The source review bounds the art to flight phases, never body/impact poses.
                    Assert.Contains((int) child.CurrentAnimation.CurrentFrameBoundingBox.Width, flightWidths);
                    Assert.Equal(height, (int) child.CurrentAnimation.CurrentFrameBoundingBox.Height);
                    child.PreThink();
                    child.DoFrame();
                    child.PostThink();
                }
            }
            Assert.Equal(exhausted ? 0 : 3, requests.Count);
        }
        finally { slots.SetValue(engine.Entities, previous); }
    }

    [Theory]
    [InlineData(typeof(XSharp.Enemies.X2.SoleSolar), (byte) 0x5E, 1, 24, 8, false)]
    [InlineData(typeof(XSharp.Enemies.X2.SoleSolar), (byte) 0x5E, 1, 24, 8, true)]
    [InlineData(typeof(XSharp.Enemies.X1.SlideCannon), (byte) 0x33, 1, 16, 8, false)]
    [InlineData(typeof(XSharp.Enemies.X1.SlideCannon), (byte) 0x33, 1, 16, 8, true)]
    public void ReviewedPrimaryAttackCuesMatchTheirProjectileRoleAndRequireAllocation(Type type, byte command, int count, int width, int height, bool exhausted)
    {
        Prepare(type);
        var actor = Spawn(type);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var slots = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            if (exhausted)
                slots.SetValue(engine.Entities, XSharp.Engine.Consts.MAX_ENTITIES - 8);
            for (int volley = 0; volley < 2; volley++)
                typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(200, 100)]);
            Assert.Equal(exhausted ? 0 : 2, requests.Count);
            Assert.Equal(exhausted ? 0 : count * 2, engine.Entities.OfType<EnemyShot>().Count());
            Assert.All(requests, request => { Assert.Equal(command, request.Command); Assert.Equal("Common", request.Context); });
            foreach (var shot in engine.Entities.OfType<EnemyShot>())
            {
                shot.NotifySpawn();
                shot.PostSpawn();
                for (int tick = 0; tick < 18; tick++)
                {
                    Assert.Equal(width, (int) shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
                    Assert.Equal(height, (int) shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
                    shot.PreThink();
                    shot.DoFrame();
                    shot.PostThink();
                }
            }
            // The child update must not repeat the body's allocation cue.
            Assert.Equal(exhausted ? 0 : 2, requests.Count);
        }
        finally { slots.SetValue(engine.Entities, previous); }
    }

    [Theory]
    [InlineData(typeof(XSharp.Enemies.X1.RoadAttacker), "XSharp.Enemies.X1.RoadAttackerShot")]
    [InlineData(typeof(XSharp.Enemies.X2.RideroidG), "XSharp.Enemies.X2.RideroidBullet")]
    public void ReviewedExplicitProjectilesDoNotBorrowTheirOwnersCrashOrDamageCues(Type type, string childName)
    {
        Prepare(type);
        Type childType = type.Assembly.GetType(childName)!;
        Prepare(childType);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[childType.AssemblyQualifiedName!] = new PrecacheAction(childType) { Called = true };
        var owner = Spawn(type);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(owner, [new Vector(200, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), enemy => enemy.GetType() == childType);
        shot.NotifySpawn();
        shot.PostSpawn();
        for (int tick = 0; tick < 6; tick++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        Assert.Empty(requests);
    }

    [Theory]
    [InlineData(typeof(XSharp.Enemies.X2.DiskBoy08), (byte) 0x3B, "Common", false)]
    [InlineData(typeof(XSharp.Enemies.X2.DiskBoy08), (byte) 0x3B, "Common", true)]
    [InlineData(typeof(XSharp.Enemies.X2.Blecker), (byte) 0x7C, "Overlay-5B", false)]
    [InlineData(typeof(XSharp.Enemies.X2.Blecker), (byte) 0x7C, "Overlay-5B", true)]
    public void ReviewedPreallocationShotCuesKeepTheirBankAndSurviveRejectedAllocation(Type type, byte command, string context, bool exhausted)
    {
        Prepare(type);
        var owner = Spawn(type);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            if (exhausted)
                count.SetValue(engine.Entities, XSharp.Engine.Consts.MAX_ENTITIES - 8);
            typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(owner, [new Vector(200, 100)]);
            var request = Assert.Single(requests);
            Assert.Equal(command, request.Command);
            Assert.Equal(context, request.Context);
            Assert.Equal(exhausted ? 0 : 1, type == typeof(XSharp.Enemies.X2.DiskBoy08)
                ? engine.Entities.OfType<XSharp.Enemies.X2.DiskBoyProjectile>().Count() : engine.Entities.OfType<EnemyShot>().Count());
        }
        finally { count.SetValue(engine.Entities, previous); }
    }

    [Theory]
    [InlineData(typeof(XSharp.Enemies.X2.DiskBoy08), (byte) 0x09)]
    [InlineData(typeof(XSharp.Enemies.X2.Blecker), (byte) 0x33)]
    [InlineData(typeof(XSharp.Enemies.X1.Compressor), (byte) 0x3D)]
    public void ReviewedLandingCuesWaitForRealTerrainContactAndDoNotRepeatWhileGrounded(Type type, byte command)
    {
        Prepare(type);
        Floor();
        Target();
        var actor = Spawn(type);
        actor.KillOnOffscreen = false;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        Assert.False(actor.Landed);
        if (actor is XSharp.Enemies.X2.Blecker blecker)
        {
            var hanging = actor.Origin;
            for (int tick = 0; tick < 60; tick++)
            {
                actor.PreThink();
                actor.DoFrame();
                actor.PostThink();
            }
            Assert.Equal(hanging, actor.Origin);
            Assert.False(actor.Landed);
            Assert.Empty(requests);
            blecker.SignalRelease();
        }
        if (actor is XSharp.Enemies.X1.Compressor compressor)
        {
            // Native terrain resolution owns the plate contact and leaves the
            // engine's generic Landed flag disabled. X must be below the plate.
            engine.Player.Origin = (100, 300);
            for (int tick = 0; tick < 100 && requests.Count == 0; tick++)
            {
                actor.PreThink(); actor.DoFrame(); actor.PostThink();
            }
            Assert.Equal(8, compressor.Motion.Mode);
            Assert.Single(requests, request => request.Command == command);
            var impact = actor.Origin;
            for (int tick = 0; tick < 5; tick++)
            {
                actor.PreThink(); actor.DoFrame(); actor.PostThink();
            }
            Assert.Equal(impact, actor.Origin);
            Assert.Single(requests, request => request.Command == command);
            return;
        }
        if (actor is XSharp.Enemies.X2.DiskBoy08)
        {
            engine.RNG.UpdateSeed(RNG.INITIAL_SEED);
            for (int tick = 0; tick < 1000 && !requests.Any(r => r.Command == 9); tick++)
            {
                actor.PreThink();
                actor.DoFrame();
                actor.PostThink();
            }
            Assert.Single(requests, r => r.Command == 9);
            for (int tick = 0; tick < 5; tick++)
            {
                actor.PreThink();
                actor.DoFrame();
                actor.PostThink();
            }
            Assert.Single(requests, r => r.Command == 9);
            return;
        }
        if (actor.UsesGenericController)
        {
            var origin = actor.Origin;
            for (int tick = 0; tick < 60; tick++)
            {
                actor.PreThink();
                actor.DoFrame();
                actor.PostThink();
            }
            Assert.Equal(origin, actor.Origin);
            Assert.False(actor.Landed);
            Assert.Empty(requests);
            return;
        }
        for (int tick = 0; tick < 55 && !actor.Landed; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.True(actor.Landed);
        Assert.Single(requests, request => request.Command == command);
        for (int tick = 0; tick < 5; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Single(requests, request => request.Command == command);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TiranosRequestsOneCuePerAcceptedLaunchAndNoneOnRejectedAllocation(bool exhausted)
    {
        Prepare(typeof(XSharp.Enemies.X2.Tiranos));
        var actor = Spawn(typeof(XSharp.Enemies.X2.Tiranos));
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            if (exhausted)
                count.SetValue(engine.Entities, XSharp.Engine.Consts.MAX_ENTITIES - 8);
            for (int volley = 0; volley < 2; volley++)
                typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(actor, [new Vector(200, 100)]);
            Assert.Equal(exhausted ? 0 : 2, engine.Entities.OfType<XSharp.Enemies.X2.TiranosProjectile>().Count());
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
            Assert.Equal(exhausted ? 0 : 2, requests.Count);
            Assert.All(requests, request => { Assert.Equal(0x13, request.Command); Assert.Equal("Tiranos projectile launch", request.Action); });
        }
        finally { count.SetValue(engine.Entities, previous); }
    }

    [Fact]
    public void HangedReploidInitialFallIsSilentThenNativeJumpAndLandingSoundOnce()
    {
        Prepare(typeof(XSharp.Enemies.X2.HangedReploid));
        Floor();
        Target();
        var actor = (XSharp.Enemies.X2.HangedReploid) Spawn(typeof(XSharp.Enemies.X2.HangedReploid));
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        for (int tick = 0; tick < 10; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Empty(requests);
        Assert.False(actor.Released);
        engine.Player.Origin = actor.Origin;
        for (int tick = 0; tick < 240 && !requests.Any(request => request.Command == 8); tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.True(actor.Released);
        Assert.Equal(new byte[] { 8 }, requests.Select(request => request.Command).ToArray());
        for (int tick = 0; tick < 60 && !requests.Any(request => request.Command == 9); tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Equal(new byte[] { 8, 9 }, requests.Select(request => request.Command).ToArray());
        Assert.Single(requests, request => request.Action == "Hanged Reploid landing" && request.Command == 0x09);
        for (int tick = 0; tick < 5; tick++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Single(requests, request => request.Action == "Hanged Reploid landing");
    }

    [Fact]
    public void WeatherCapsuleQueuesOneImpactEvenWhenThePoolIsFull()
    {
        PrepareFamily(typeof(XSharp.Enemies.X2.WeatherSeed), []);
        Floor();
        var seed = Spawn(typeof(XSharp.Enemies.X2.WeatherSeed));
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        try
        {
            count.SetValue(engine.Entities, XSharp.Engine.Consts.MAX_ENTITIES - 8);
            for (int tick = 0; tick < 80 && !seed.MarkedToRemove; tick++)
            {
                seed.PreThink();
                seed.DoFrame();
                seed.PostThink();
            }
            Assert.False(seed.UsesGenericController);
            Assert.True(seed.MarkedToRemove);
            var cue = Assert.Single(requests);
            Assert.Equal(0x2C, cue.Command);
            Assert.Equal("Weather capsule impact", cue.Action);
            Assert.DoesNotContain(engine.Entities, entity => entity is ContentEnemy && entity != seed);
        }
        finally { count.SetValue(engine.Entities, previous); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WallCancerQueuesOneVolleyCueEvenWhenItsProjectileAllocationFails(bool exhausted)
    {
        Prepare(typeof(XSharp.Enemies.X3.WallCancer));
        var owner = Spawn(typeof(XSharp.Enemies.X3.WallCancer));
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        try
        {
            if (exhausted)
                count.SetValue(engine.Entities, XSharp.Engine.Consts.MAX_ENTITIES - 8);
            typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(owner, [new Vector(200, 100)]);
            Assert.Equal(0x47, Assert.Single(requests).Command);
            Assert.Equal(exhausted ? 0 : 2, engine.Entities.OfType<XSharp.Enemies.X3.WallCancerShot>().Count());
        }
        finally { count.SetValue(engine.Entities, previous); }
    }

    [Fact]
    public void TubamailGeneratorDeathQueuesCentralThenBothSideBurstsWithoutDoublingTheVisualCue()
    {
        Prepare(typeof(XSharp.Enemies.X2.TubamailS));
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(sheet);
        var generator = Spawn(typeof(XSharp.Enemies.X2.TubamailS));
        generator.SmallHealthDropOdd = generator.SmallAmmoDropOdd = 0;
        generator.NothingDropOdd = 1;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        generator.Break();
        Assert.Equal(new byte[] { 0x23, 0x24, 0x26 }, requests.Select(request => request.Command));
        var visual = Assert.Single(engine.Entities.OfType<XSharp.Engine.Entities.Effects.ExplosionEffect>());
        visual.NotifySpawn();
        visual.PostSpawn();
        Assert.Equal(3, requests.Count);
    }

    [Theory]
    [InlineData(typeof(XSharp.Enemies.X3.Crablaster))]
    [InlineData(typeof(XSharp.Enemies.X3.HeadGunner))]
    [InlineData(typeof(XSharp.Enemies.X3.HeadGunnerCustomer))]
    public void ReviewedX3ShotsStaySilentIfAllocationIsRejected(Type type)
    {
        Prepare(type);
        var owner = Spawn(type);
        var count = typeof(EntityFactory).GetField("count", BindingFlags.Instance | BindingFlags.NonPublic)!;
        int previous = engine.Entities.Count;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        try
        {
            count.SetValue(engine.Entities, XSharp.Engine.Consts.MAX_ENTITIES - 8);
            typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(owner, [new Vector(200, 100)]);
            Assert.Empty(requests);
            Assert.Empty(engine.Entities.OfType<EnemyShot>());
            Assert.Empty(engine.Entities.OfType<XSharp.Enemies.X3.HeadGunnerShot>());
            Assert.Empty(engine.Entities.OfType<XSharp.Enemies.X3.CrablasterShot>());
        }
        finally { count.SetValue(engine.Entities, previous); }
    }

    [Theory]
    [InlineData(typeof(XSharp.Enemies.X3.HeadGunner), (byte) 0x13)]
    [InlineData(typeof(XSharp.Enemies.X3.HeadGunnerCustomer), (byte) 0x42)]
    public void ReviewedX3HeadGunnerProjectilesQueueTheirOwnVariantCueOncePerAllocation(Type type, byte command)
    {
        Prepare(type);
        var owner = Spawn(type);
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var fire = typeof(ContentEnemy).GetMethod("Fire", BindingFlags.Instance | BindingFlags.NonPublic)!;
        fire.Invoke(owner, [new Vector(200, 100)]);
        var shot = Assert.Single(engine.Entities.OfType<XSharp.Enemies.X3.HeadGunnerShot>());
        Assert.Equal(command == 0x42, shot.IsBallistic);
        var request = Assert.Single(requests);
        Assert.Equal(command, request.Command);
        Assert.Equal(XSharp.Engine.Content.OriginalGame.X3, request.Game);
        Assert.Equal(type.FullName, request.Source);
        // Projectile initialization must not emit the body cue a second time.
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Single(requests);
    }

    [Fact]
    public void KuwangerElevatorSoundsAtBoardingThen64And16MovementUpdatesAndArrivalOnlyOnce()
    {
        var type = typeof(XSharp.Objects.X1.BoomerKuwangerElevator);
        var definition = XSharp.Objects.X1.BoomerKuwangerElevator.Data;
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Original").AddFrame(new Box(0, 0, 160, 38), definition.Hitbox);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")[definition.Key] = sheets.Count;
        sheets.Add(sheet);
        Get<Dictionary<string, int>>("precachedPalettesByName")[definition.Key] = 0;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        XSharp.Objects.X1.BoomerKuwangerElevator elevator = engine.Entities.Create<XSharp.Objects.X1.BoomerKuwangerElevator>(new
        {
            RouteOrigin = new Vector(100, 500),
            DestinationY = (XSharp.Math.Fixed.FixedSingle) 300
        });
        elevator.Spawn();
        elevator.NotifySpawn();
        elevator.PostSpawn();
        var player = Target();
        player.Origin = (100, 500 - 19 - (player.Hitbox.Bottom - player.Origin.Y));
        player.Velocity = Vector.NULL_VECTOR;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        void Tick()
        {
            elevator.PreThink();
            elevator.DoFrame();
            elevator.PostThink();
        }
        Tick();
        Assert.Equal(0x5E, Assert.Single(requests).Command);
        for (int tick = 0; tick < 60; tick++)
            Tick();
        Assert.Single(requests);
        for (int tick = 1; tick <= 80; tick++)
        {
            Tick();
            Assert.Equal(tick < 64 ? 1 : tick < 80 ? 2 : 3, requests.Count);
        }
        elevator.Origin = (100, 299);
        Tick();
        Assert.True(elevator.Arrived);
        Assert.Equal(3, requests.Count);
        for (int tick = 0; tick < 5; tick++)
            Tick();
        Assert.Equal(new byte[] { 0x5E, 0x5F, 0x5F, 0x5D }, requests.Select(request => request.Command));
    }

    [Fact]
    public void RefleczerSoundsOnThreeReflectionsButNotOnItsFourthTerminalContact()
    {
        Prepare(typeof(XSharp.Enemies.X2.Refleczer));
        Floor();
        var type = typeof(XSharp.Enemies.X2.Refleczer).Assembly.GetType("XSharp.Enemies.X2.RefleczerBeam")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        var beam = (ContentEnemy) engine.Entities.Create(type, new
        {
            Origin = new Vector(100, 100),
            Facing = Direction.LEFT,
            NativeVelocityX = (short) 0,
            NativeVelocityY = (short) -0x100
        }).Target;
        beam.Spawn();
        beam.NotifySpawn();
        beam.PostSpawn();
        for (int frame = 0; frame < 12; frame++)
        {
            beam.PreThink();
            beam.DoFrame();
            beam.PostThink();
        }
        Assert.Empty(requests);
        for (int contact = 1; contact <= 4; contact++)
        {
            beam.Origin = (100, 189);
            type.GetProperty("NativeVelocityY")!.SetValue(beam, (short) -0x100);
            for (int frame = 0; frame < 6 && !beam.MarkedToRemove; frame++)
            {
                beam.PreThink();
                beam.DoFrame();
                beam.PostThink();
                if ((short) type.GetProperty("NativeVelocityY")!.GetValue(beam)! > 0)
                    break;
            }
            Assert.Equal(System.Math.Min(contact, 3), requests.Count);
            Assert.Equal(contact == 4, beam.MarkedToRemove);
        }
        Assert.All(requests, request => { Assert.Equal(0x2E, request.Command); Assert.Equal("Refleczer beam reflection", request.Action); });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void TubamailFallingDeathPulsesFollowGlobalFramePhaseWithoutAnExtraTerminalCue(int phase)
    {
        Prepare(typeof(XSharp.Enemies.X2.TubamailS));
        var explosion = new MemorySheet();
        explosion.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(explosion);
        var type = typeof(XSharp.Enemies.X2.TubamailS).Assembly.GetType("XSharp.Enemies.X2.Tubamail")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        var child = (ContentEnemy) engine.Entities.Create(type, new
        {
            Origin = new Vector(100, 100)
        }).Target;
        child.Spawn();
        child.NotifySpawn();
        child.PostSpawn();
        child.SmallHealthDropOdd = child.SmallAmmoDropOdd = 0;
        child.NothingDropOdd = 1;
        var requests = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        child.Break();
        Assert.Empty(requests);
        for (int tick = 1; tick <= 20; tick++)
        {
            typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!.SetValue(engine, (long) (phase + tick));
            child.PreThink();
            child.DoFrame();
            child.PostThink();
        }
        Assert.True(child.MarkedToRemove);
        Assert.Equal(Enumerable.Range(1, 20).Select(tick => (long) (phase + tick)).Where(frame => (frame & 3) == 0), requests.Select(request => request.Frame));
        Assert.Equal(5, requests.Count);
        Assert.All(requests, request => { Assert.Equal(0x23, request.Command); Assert.Equal("Tubamail falling destruction pulse", request.Action); });
    }
}
