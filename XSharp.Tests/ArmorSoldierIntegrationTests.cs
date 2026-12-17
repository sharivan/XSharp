using System.Reflection;
using Moq;
using Moq.Protected;
using XSharp.Engine.World;
using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.Common;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareArmorContent()
    {
        Prepare(typeof(ArmorSoldier));
        Prepare(typeof(ArmorSoldierPilot));
        Prepare(typeof(ArmorSoldierExplosion));
        var riderType = typeof(RideArmor).Assembly.GetType("XSharp.Objects.X1.RideArmorRider")!;
        foreach (var d in new[] { RideArmor.Data, (OriginalObjectDefinition) riderType.GetProperty("Data")!.GetValue(null)! })
        {
            var sheet = new MemorySheet();
            var sequence = sheet.AddFrameSquence("Original");
            sequence.Hitbox = d.Hitbox;
            foreach (var f in d.Art.Frames)
                sequence.AddFrame(f.OriginX, f.OriginY, f.Left, f.Top, f.Width, f.Height, 1, sequence.Count == 0);
            var sheets = Get<List<SpriteSheet>>("spriteSheets");
            Get<Dictionary<string, int>>("spriteSheetsByName")[d.Key] = sheets.Count;
            sheets.Add(sheet);
            Get<Dictionary<string, int>>("precachedPalettesByName")[d.Key] = 0;
        }
        foreach (var type in new[] { typeof(RideArmor), typeof(RideArmor).Assembly.GetType("XSharp.Objects.X1.RideArmorRider")!,
            typeof(ArmorSoldier).Assembly.GetType("XSharp.Enemies.X1.ArmorSoldierShot")!, typeof(ArmorSoldierDebris), typeof(ArmorSoldierExplosion) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
    }
    [Fact]
    public void RideArmorRiderPunchAdvancesOnTheSelectorEntryUpdate()
    {
        PrepareArmorContent();
        var type = typeof(RideArmor).Assembly.GetType("XSharp.Objects.X1.RideArmorRider")!;
        var rider = (Sprite) engine.Entities.Create(type, new
        {
            Origin = new Vector(100, 100)
        }).Target;
        rider.Spawn();
        rider.CreateResources();
        rider.NotifySpawn();
        var advance = type.GetMethod("Advance")!;
        // Native frames 368..377 (excluding held update 373): initialize AND decrement on entry.
        foreach (int frame in new[] { 3, 3, 3, 4, 4, 4, 4, 5, 5 })
        {
            advance.Invoke(rider, new object[] { (byte) 2 });
            Assert.Equal(frame, rider.CurrentAnimation.CurrentFrame);
        }
    }
    private ArmorSoldier SpawnSoldier(ushort subtype = 0)
    {
        ArmorSoldier actor = engine.Entities.Create<ArmorSoldier>(new
        {
            Origin = new Vector(100, 100),
            Subtype = subtype
        });
        actor.Spawn();
        actor.CreateResources();
        actor.NotifySpawn();
        actor.PostSpawn();
        return actor;
    }
    [Fact]
    public void ArmorSoldierCreatesOneNeutralVehicleAndWaitsSixtyTicksBeforeBoardingJump()
    {
        PrepareArmorContent();
        Target();
        var actor = SpawnSoldier();
        Assert.False(actor.Armored);
        Assert.Equal(3, (int) actor.Health);
        Assert.Equal(2, (int) actor.ContactDamage);
        Assert.Null(actor.Definition.Profile.DeathChildType);
        var vehicle = Assert.Single(engine.Entities.OfType<RideArmor>());
        Assert.True(vehicle.NativeEventPlacement);
        Assert.Equal(new Vector(100, 100), vehicle.Origin);
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        for (int i = 0; i < 59; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        Assert.Equal(0, actor.NativeState);
        actor.PreThink();
        actor.DoFrame();
        actor.PostThink();
        Assert.Equal(2, actor.NativeState);
    }
    [Fact]
    public void ArmorSoldierHighSubtypeStartsOccupiedWithoutCreatingAnExtraPilotOrVehicle()
    {
        PrepareArmorContent();
        Target();
        var actor = SpawnSoldier(0x80);
        Assert.True(actor.Armored);
        Assert.Equal(16, (int) actor.Health);
        Assert.Equal(1, (int) actor.ContactDamage);
        Assert.Equal(new Vector(100, 84), actor.Origin);
        Assert.Empty(engine.Entities.OfType<RideArmor>());
        Assert.Empty(engine.Entities.OfType<ArmorSoldierPilot>());
    }
    [Fact]
    public void ArmorSoldierGunnerEmitsTheNativeSmallOrbWithFixedHorizontalVelocityAndLifetime()
    {
        PrepareArmorContent();
        Target();
        var pilot = Spawn(typeof(ArmorSoldierPilot));
        for (int i = 0; i < 60 && !engine.Entities.Any(e => e.GetType().Name == "ArmorSoldierShot"); i++)
        {
            pilot.PreThink();
            pilot.DoFrame();
            pilot.PostThink();
        }
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), e => e.GetType().Name == "ArmorSoldierShot");
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.KillOnOffscreen = false;
        Assert.Equal(55, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Width);
        Assert.Equal((FixedSingle) 8, shot.CurrentAnimation.CurrentFrameBoundingBox.Height);
        Assert.Equal(1, (int) shot.Health);
        Assert.Equal(1, (int) shot.ContactDamage);
        var before = shot.Origin;
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        Assert.Equal(new Vector(3, 0), shot.Velocity);
        Assert.Equal(before + (3, 0), shot.Origin);
        for (int i = 1; i < 41; i++)
        {
            shot.PreThink();
            shot.DoFrame();
            shot.PostThink();
        }
        Assert.False(shot.MarkedToRemove);
        shot.PreThink();
        shot.DoFrame();
        shot.PostThink();
        Assert.True(shot.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ArmorSoldierAndNeutralVehicleFactoriesCoexistInBothRegistrationOrders(bool reverse)
    {
        PrepareArmorContent();
        IGameContentModule[] modules = [new X1EnemiesModule(), new X1ObjectsModule()];
        foreach (var module in reverse ? modules.Reverse() : modules)
            engine.Content.RegisterModule(module);
        Assert.True(engine.Content.TryCreate(OriginalGame.X1, 0x2F, engine, 1, (120, 130), out var vehicle));
        Assert.IsType<RideArmor>(vehicle);
        Assert.Equal(new Vector(120, 130), vehicle.Origin);
        Assert.True(engine.Content.TryCreate(OriginalGame.X1, 0x2F, engine, 0, (120, 130), out var soldier));
        Assert.IsType<ArmorSoldier>(soldier);
        Assert.True(engine.Content.TryCreate(OriginalGame.X1, 0x2F, engine, 0x80, (120, 130), out soldier));
        Assert.IsType<ArmorSoldier>(soldier);
    }
    [Theory]
    [InlineData(false, 11)]
    [InlineData(true, 6)]
    public void RideArmorNativeFistRespectsTargetImmunityWithNormalOrDashDamage(bool dash, int remainingHealth)
    {
        PrepareArmorContent();
        Target();
        RideArmor armor = engine.Entities.Create<RideArmor>(new
        {
            Origin = new Vector(100, 100)
        });
        armor.Spawn();
        armor.NotifySpawn();
        armor.PostSpawn();
        var enemy = SpawnSoldier(0x80);
        enemy.Origin = (135, 100);
        PerformVehiclePunch(armor, dash);
        Assert.Equal(remainingHealth, enemy.Health.Floor());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RideArmorFistBreaksCurrentMotorOnce(bool dash)
    {
        PrepareArmorContent();
        Target();
        RideArmor armor = engine.Entities.Create<RideArmor>(new { Origin = new Vector(100, 100) });
        armor.Spawn();
        armor.NotifySpawn();
        armor.PostSpawn();
        var type = typeof(XSharp.Engine.Entities.Objects.Breakable);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var motor = engine.Entities.Create<XSharp.Engine.Entities.Objects.Breakable>(new
        {
            Origin = new Vector(135, 100), Bounds = new Box(default, (-16, -32), (16, 32)),
            StartingHealth = (FixedSingle)15, AcceptedWeapons = "ride_armor", WeaponDamage = "ride_armor=16",
            ReplaceMapOnBreak = false
        }).Target;
        motor.Spawn();
        motor.NotifySpawn();
        motor.PostSpawn();
        int breaks = 0;
        motor.Broken += _ => breaks++;
        PerformVehiclePunch(armor, dash);
        Assert.Equal(1, breaks);
        Assert.True(motor.MarkedToRemove);
    }

    private static void PerformVehiclePunch(RideArmor armor, bool dash)
    {
        armor.Control.Reset(1);
        armor.Control.Mount();
        for (int tick = 0; tick < 200 && armor.Control.State != RideArmorState.Idle; tick++)
            armor.Control.Step(Keys.NONE, Keys.NONE, true, false, false);
        armor.Control.Step(Keys.NONE, Keys.NONE, true, false, false);
        if (dash)
            armor.Control.Step(Keys.RIGHT | Keys.DASH, Keys.DASH, true, false, false);
        armor.Control.Step(Keys.SHOT | (dash ? Keys.DASH : Keys.NONE), Keys.SHOT, true, false, false);
        var punch = typeof(RideArmor).GetMethod("Punch", BindingFlags.Instance | BindingFlags.NonPublic)!;
        for (int tick = 0; tick < 12; tick++)
        {
            armor.Control.Step(dash ? Keys.DASH : Keys.NONE, Keys.NONE, true, false, false);
            if (armor.Control.PunchActive)
                punch.Invoke(armor, null);
        }
    }
    [Theory]
    [InlineData(-129, 0, true)]
    [InlineData(-128, 0, false)]
    [InlineData(383, 0, false)]
    [InlineData(384, 0, true)]
    [InlineData(0, -129, true)]
    [InlineData(0, -128, false)]
    [InlineData(0, 255, false)]
    [InlineData(0, 256, true)]
    public void RideArmorViewportReleaseKeepsNativeMarginsAndBottomRemoval(int x, int y, bool removed)
    {
        PrepareArmorContent();
        RideArmor armor = engine.Entities.Create<RideArmor>(new
        {
            Origin = engine.Camera.LeftTop + (x, y)
        });
        armor.Spawn();
        armor.NotifySpawn();
        armor.PostSpawn();
        armor.PreThink();
        armor.DoFrame();
        Assert.Equal(removed, armor.MarkedToRemove);
    }
    [Theory]
    [InlineData(256, false)]
    [InlineData(351, false)]
    [InlineData(352, true)]
    public void RideArmorUsesTheScrollingMarginWhenTheStageBottomIsLower(int y, bool removed)
    {
        PrepareArmorContent();
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((128, 128), false);
        RideArmor armor = engine.Entities.Create<RideArmor>(new { Origin = engine.Camera.LeftTop + (0, y) });
        armor.Spawn();
        armor.NotifySpawn();
        armor.PostSpawn();
        armor.PreThink();
        armor.DoFrame();
        Assert.Equal(removed, armor.MarkedToRemove);
    }

    [Theory]
    [InlineData(1216600, 219778, -659, 1217624, 219119)] // 68: leave the side
    [InlineData(1222744, 216784, -275, 1223768, 216509)] // 74: feet overlap the incline
    [InlineData(1224792, 216298, -147, 1224792, 216151)] // 76: solid roof edge
    [InlineData(1224792, 216049, 45, 1224792, 214558)]   // 79: contact on descent
    [InlineData(1224792, 214558, 64, 1225816, 214110)]   // 81: slope after the state handoff
    public void RideArmorSweepsThePenguinIglooCorner(int x, int y, int dy, int expectedX, int expectedY)
    {
        PrepareArmorContent();
        // Localize the captured subpixel positions and the igloo's first three columns.
        static Vector Local(int x, int y) => new(FixedSingle.FromSubpixels(x - 4672 * 256),
            FixedSingle.FromSubpixels(y - 768 * 256));
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        var layout = engine.World.ForegroundLayout;
        for (int col = 0; col < 3; col++)
        {
            int left = 96 + 16 * col;
            layout.AddMap((left, 96), (CollisionData)(col == 2 ? 59 : col + 1));
            layout.AddMap((left, 112), (CollisionData)(col == 2 ? 59 : 57));
            layout.AddMap((left, 128), (CollisionData)59);
        }
        RideArmor armor = engine.Entities.Create<RideArmor>(new { Origin = Local(x, y) });
        armor.Spawn();
        armor.NotifySpawn();
        armor.PostSpawn();
        armor.Velocity = (4, FixedSingle.FromSubpixels(dy));
        typeof(Sprite).GetMethod("DoPhysics", BindingFlags.NonPublic | BindingFlags.Instance,
            null, [typeof(Sprite), typeof(Vector)], null)!.Invoke(armor, [null, armor.Velocity]);
        Assert.Equal(Local(expectedX, expectedY), armor.Origin);
    }

    [Fact]
    public void RideArmorProbesKeepTheNativeFloorOffsetAndIgnoreTheFootBandAsAWall()
    {
        PrepareArmorContent();
        RideArmor armor = engine.Entities.Create<RideArmor>(new
        {
            Origin = new Vector(100, 100)
        });
        armor.Spawn();
        armor.NotifySpawn();
        armor.PostSpawn();
        Assert.Equal((FixedSingle) 85, armor.CollisionBox.Left);
        Assert.Equal((FixedSingle) 115, armor.CollisionBox.Right);
        Assert.Equal((FixedSingle) 69, armor.CollisionBox.Top);
        Assert.Equal((FixedSingle) 133, armor.CollisionBox.Bottom);
    }
    [Fact]
    public void RideArmorPunchDamagesIglooOnSuccessiveFramesLikeTheSourceMovie()
    {
        PrepareArmorContent();
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        Type type = typeof(XSharp.Engine.Entities.Enemies.Igloo);
        actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        XSharp.Engine.Entities.Enemies.Igloo igloo = engine.Entities.Create<XSharp.Engine.Entities.Enemies.Igloo>(new
        {
            Origin = new Vector(100, 100)
        });
        igloo.Spawn();
        igloo.NotifySpawn();
        igloo.PostSpawn();
        RideArmor armor = engine.Entities.Create<RideArmor>(new
        {
            Origin = new Vector(100, 100)
        });
        armor.Spawn();
        armor.NotifySpawn();
        armor.PostSpawn();
        Assert.Equal(16, igloo.Health.Floor());
        armor.Hurt(igloo, 5);
        Assert.Equal(11, igloo.Health.Floor());
        armor.Hurt(igloo, 5);
        Assert.Equal(6, igloo.Health.Floor());
        armor.Hurt(igloo, 5);
        Assert.Equal(1, igloo.Health.Floor());
    }
}
