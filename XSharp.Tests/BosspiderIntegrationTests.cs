using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.MegaEDX;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class BosspiderIntegrationTests : IDisposable
{
    private readonly BaseEngine engine = new Mock<BaseEngine>().Object;
    private readonly BaseEngine previousEngine;

    public BosspiderIntegrationTests()
    {
        previousEngine = BaseEngine.Engine;
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
        typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, new EntityFactory());
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(2, 2));
        typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, new RNG(1));
        engine.Content.RegisterModule(new XSharp.Bosses.X1.X1BossesModule());
        SetField("precachedPalettesByName", new Dictionary<string, int>());
        var sheet = new TestSpriteSheet();
        var poses = sheet.AddFrameSquence("Original");
        for (int frame = 0; frame < 22; frame++)
            poses.AddFrame(new Box(0, 0, 65, 74), Bosspider.HITBOX, 1, frame == 0);
        var hp = new TestSpriteSheet();
        foreach (string name in new[] { "HPTop", "HPBottom", "HPMiddle", "HPMiddleEmpty", "RideArmor", "Zero", "X1Boss", "Boss", "Doppler", "W", "DopplerPrototype", "X" })
            hp.AddFrameSquence(name).AddFrame(new Box(0, 0, 14, 4), new Box(0, 0, 14, 4), 1, true);
        SetField("spriteSheetsByName", new Dictionary<string, int> { ["Bosspider"] = 0, ["HP"] = 1 });
        SetField("spriteSheets", new List<SpriteSheet> { sheet, hp });
        SetField("spawnedEntities", new EntitySet<Entity>());
        SetField("removedEntities", new EntitySet<Entity>());
        SetField("partition", new Partition<Entity>(new Box(0, 0, 512, 512), 2, 2));
        SetField("precacheActions", new[] { typeof(Bosspider), typeof(BossHealthHUD), typeof(Petitpider), typeof(Camera) }
            .ToDictionary(type => type.AssemblyQualifiedName!, type => new PrecacheAction(type) { Called = true }));
        Camera camera = engine.Entities.Create<Camera>(new
        {
            Width = (XSharp.Math.Fixed.FixedSingle) 256,
            Height = (XSharp.Math.Fixed.FixedSingle) 224
        });
        SetField("camera", engine.Entities.GetReferenceTo(camera));
    }

    private void SetField(string name, object value)
    {
        typeof(BaseEngine)
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);
    }

    private Bosspider Spawn()
    {
        Bosspider boss = engine.AddBosspider(0, (128, 224));
        boss.Spawn();
        boss.NotifySpawn();
        boss.PostSpawn();
        return boss;
    }

    private static void Tick(Entity entity)
    {
        entity.PreThink();
        entity.DoFrame();
        entity.PostThink();
    }

    [Fact]
    public void OriginalEventCreatesBossAndItsHealthHud()
    {
        var rom = new MMXCoreLoader();
        typeof(MMXCore).GetProperty("Type")!.SetValue(rom, (byte) 0);
        SetField("mmx", rom);
        var boss = Assert.IsType<Bosspider>(engine.AddObjectEvent(0x63, 0, (128, 224)));
        Assert.Same(boss, engine.Boss);
        Assert.NotNull(boss.HealthHUD);
        Assert.Same(boss, boss.HealthHUD.Boss);
    }

    [Fact]
    public void SpawnStartsProtectedAndDisablesWorldCollisions()
    {
        var boss = Spawn();
        Assert.True(boss.Alive);
        Assert.False(boss.CheckCollisionWithWorld);
        Assert.False(boss.CheckCollisionWithSolidSprites);
        Assert.False(boss.KillOnOffscreen);
        Assert.Equal(0, boss.Health);
        Assert.Equal(32, boss.MaxHealth);
        Assert.Equal(8, boss.ContactDamage);
        Assert.Equal(HitResponse.REFLECT, boss.HitResponse);
        Assert.Equal(BosspiderState.INTRODUCING, boss.State);
        Assert.Equal(2, boss.Animations.Count);
    }

    [Fact]
    public void OriginalRoomEventAnchorsRoutesToTheArenaInsteadOfItsOffCenterSpawn()
    {
        // Sigma I's actual event is X=$16C8; its four route lanes are $1638..$16C8.
        Bosspider boss = engine.AddBosspider(0, (0x16C8, 224));
        boss.Spawn();
        boss.NotifySpawn();
        boss.PostSpawn();
        var offset = (Vector) typeof(Bosspider).GetField("arenaOffset", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(boss)!;
        Assert.Equal(new Vector(0x1600, 0), offset);
    }

    [Fact]
    public void RealEntityFramesCompleteDescentVulnerabilityAndRetreat()
    {
        var boss = Spawn();
        boss.Health = 32;
        boss.State = BosspiderState.WAITING;
        bool vulnerable = false;
        bool retreating = false;
        int frame;
        for (frame = 0; frame < 600; frame++)
        {
            Tick(boss);
            vulnerable |= boss.State == BosspiderState.VULNERABLE;
            retreating |= boss.State == BosspiderState.RETREATING;
            if (retreating && boss.State == BosspiderState.WAITING)
                break;
        }
        Assert.True(frame < 600);
        Assert.True(vulnerable);
        Assert.True(retreating);
        Assert.Equal(Vector.NULL_VECTOR, boss.Velocity);
        Assert.InRange(boss.Origin.Y.Floor(), 221, 223);
    }

    [Fact]
    public void MovementSoundCountsOnlyTravelUpdatesAndKeepsItsPhaseAcrossPausesAndTurns()
    {
        var boss = Spawn();
        boss.Health = 32;
        boss.Origin = (80, 260);

        typeof(Bosspider).GetField("descentStep", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(boss, (FixedSingle) 4);
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        boss.State = BosspiderState.DESCENDING;
        for (int i = 0; i < 4; i++)
            Tick(boss);
        Assert.Empty(requests);
        Tick(boss);
        Assert.Single(requests);
        Tick(boss);
        boss.Velocity = Vector.NULL_VECTOR;
        boss.State = BosspiderState.VULNERABLE;
        for (int i = 0; i < 10; i++)
            Tick(boss);
        Assert.Single(requests);

        boss.Velocity = (4, 0);
        boss.State = BosspiderState.TRAVERSING;
        for (int i = 0; i < 2; i++)
            Tick(boss);
        Assert.Single(requests);
        Tick(boss);
        Assert.Equal(2, requests.Count);
        for (int i = 0; i < 4; i++)
            Tick(boss);
        Assert.Equal(3, requests.Count);
        Assert.All(requests, request => { Assert.Equal(0x43, request.Command); Assert.Equal("Bosspider movement", request.Action); });
    }

    [Fact]
    public void EntityFactoryStateRestoresTheNextMovementCueOnTheSameUpdate()
    {
        // Keep the factory snapshot independent of the dynamic Moq host's defeat callback.
        Bosspider boss = engine.Entities.Create<Bosspider>(new
        {
            Origin = new Vector(128, 224)
        });
        boss.Spawn();
        boss.NotifySpawn();
        boss.PostSpawn();
        boss.Health = 32;
        boss.Origin = (80, 260);

        typeof(Bosspider).GetField("descentStep", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(boss, (FixedSingle) 4);
        boss.State = BosspiderState.DESCENDING;
        for (int i = 0; i < 6; i++)
            Tick(boss);
        int index = boss.Index;
        using var saved = new MemoryStream();
        using (var writer = new EngineBinarySerializer(saved))
            engine.Entities.Serialize(writer);
        var expected = new List<(Vector Origin, int Image)>();
        var requests = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        engine.NativeSoundRequested += requests.Add;
        for (int i = 0; i < 3; i++)
        {
            Tick(boss);
            expected.Add((boss.Origin, boss.CurrentAnimation.CurrentFrame));
        }
        Assert.Single(requests);
        using (var restoredBytes = new MemoryStream(saved.ToArray()))
        using (var reader = new EngineBinarySerializer(restoredBytes))
        {
            engine.Entities.Deserialize(reader);
            reader.Resolve();
        }
        var restored = Assert.IsType<Bosspider>(engine.Entities[index]);
        requests.Clear();
        for (int i = 0; i < 3; i++)
        {
            Tick(restored);
            Assert.Equal(expected[i], (restored.Origin, restored.CurrentAnimation.CurrentFrame));
            Assert.Equal(i == 2 ? 1 : 0, requests.Count);
        }
        Assert.Equal(0x43, Assert.Single(requests).Command);
    }

    [Fact]
    public void SpawnPauseCreatesFourChildrenWithFactoryParametersAndParentLifetime()
    {
        var boss = Spawn();
        boss.State = BosspiderState.SPAWNING;
        for (int frame = 0; frame <= Bosspider.SPAWN_FRAME; frame++)
            Tick(boss);
        var children = engine.Entities.Items.OfType<Petitpider>().ToArray();
        Assert.Equal(4, children.Length);
        for (int index = 0; index < children.Length; index++)
        {
            var child = children[3 - index];
            child.NotifySpawn();
            child.PostSpawn();
            Assert.True(child.Alive);
            Assert.Same(boss, child.Shooter);
            Assert.Equal((byte)6, child.ReleasedQueue);
            Assert.Equal((byte)2, child.OriginalObjectPriority);
            Assert.Equal((byte)4, child.OriginalObjectPalette);
            Assert.Equal("Bosspider", child.PaletteName);
            Assert.Equal(Petitpider.GetSpawnVariant(index), child.Variant);
            Assert.Equal(Petitpider.GetSpawnVelocity(index), child.Velocity);
            Assert.Equal(2, child.Health);
            Assert.Equal(4, child.ContactDamage);
            Assert.True(child.CheckCollisionWithWorld);
        }
        boss.Kill();
        foreach (var child in children)
        {
            Tick(child);
            Assert.True(child.MarkedToRemove);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void LaunchConsumesTheTuplePrefixOnlyForUnoccupiedChildSlots(int available)
    {
        var boss = Spawn();
        boss.State = BosspiderState.SPAWNING;
        for (int step = 0; step < Bosspider.SPAWN_FRAME; step++) Tick(boss);
        var wave = engine.Entities.Items.OfType<Petitpider>().ToArray();
        Assert.Equal(4, wave.Length);
        foreach (var child in wave)
        {
            child.NotifySpawn();
            child.PostSpawn();
        }
        foreach (var child in wave.TakeLast(available)) child.Kill();
        boss.State = BosspiderState.RETREATING;
        boss.State = BosspiderState.SPAWNING;
        for (int step = 0; step < Bosspider.SPAWN_FRAME; step++) Tick(boss);
        var active = engine.Entities.Items.OfType<Petitpider>().Where(c => !c.MarkedToRemove).ToArray();
        Assert.Equal(4, active.Length);
        var fresh = active.Except(wave).ToArray();
        Assert.Equal(available, fresh.Length);
        for (int i = 0; i < available; i++)
        {
            Assert.Equal(Petitpider.GetSpawnVelocity(3 - i), fresh[i].InitialVelocity);
            Assert.Equal(boss.Origin + Petitpider.GetSpawnOffset(3 - i), fresh[i].Origin);
        }
    }

    [Theory]
    [InlineData(0, 4)]
    [InlineData(1, 2)]
    public void ChildLandingConsumesTheMarkerBeforeWalking(int variant, int period)
    {
        var boss = Spawn();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        for (int x = 32; x <= 224; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 192), CollisionData.SOLID);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(new Vector(128, 192), false);
        Petitpider child = engine.Entities.Create<Petitpider>(new
        {
            Origin = new Vector(128, 148),
            Shooter = boss,
            Variant = variant,
            InitialVelocity = Vector.NULL_VECTOR
        });
        child.Spawn();
        child.NotifySpawn();
        child.PostSpawn();
        for (int frame = 0; frame < 48 && child.State == PetitpiderState.FLYING; frame++)
        {
            Assert.Equal(4, child.CurrentAnimation.CurrentFrame);
            Tick(child);
        }
        var floor = child.Origin;
        for (int step = 0; step < 33; step++)
        {
            Assert.Equal(PetitpiderState.LANDING, child.State);
            Assert.Equal(floor, child.Origin);
            int expected = step switch { < 16 => 5, < 18 => 6, < 20 => 7, < 30 => 8, < 32 => 7, _ => 6 };
            Assert.Equal(expected, child.CurrentAnimation.CurrentFrame);
            Tick(child);
        }
        for (int t = 0; t < 12; t++)
        {
            Assert.Equal(PetitpiderState.WALKING, child.State);
            Assert.Equal(5 + t / period % 2, child.CurrentAnimation.CurrentFrame);
            Assert.Equal(Petitpider.GetWalkingSpeed(variant), child.Velocity.X.Abs);
            Tick(child);
        }
    }

    [Theory]
    [InlineData(false, 0, 0)]
    [InlineData(true, 0, 0)]
    [InlineData(false, 1, 0)]
    [InlineData(true, 1, 0)]
    [InlineData(false, 0, 64)]
    [InlineData(true, 0, 64)]
    [InlineData(false, 1, 223)]
    [InlineData(true, 1, 223)]
    public void PetitpiderTurnsUpTheWallWhenItsCollisionSweepStopsBeforeTheTileProbe(bool left, int variant, int fraction)
    {
        var boss = Spawn();
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>()).Returns<int>(id => new Mock<Scene>(id).Object);
        for (int x = 32; x <= 192; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 192), CollisionData.SOLID);
        for (int y = 128; y < 192; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 64 : 160, y), CollisionData.SOLID);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(new Vector(128, 192), false);
        Petitpider child = engine.Entities.Create<Petitpider>(new
        {
            Origin = new Vector(FixedSingle.FromPixelsAndSubPixels(left ? 96 : 144, fraction), 185),
            Shooter = boss,
            Variant = variant,
            InitialVelocity = Vector.NULL_VECTOR
        });
        child.Spawn();
        child.NotifySpawn();
        child.PostSpawn();
        child.Direction = left ? Direction.LEFT : Direction.RIGHT;
        child.State = PetitpiderState.WALKING;
        child.Velocity = (Petitpider.GetWalkingSpeed(variant) * child.Direction.GetHorizontalSignal(), 0);
        bool contacted = false;
        for (int frame = 0; frame < 32 && child.State != PetitpiderState.CLIMBING; frame++)
        {
            Tick(child);
            contacted |= left ? child.BlockedLeft : child.BlockedRight;
        }
        Assert.True(contacted, "The real world sweep must reach the wall before the climb transition.");
        Assert.Equal(PetitpiderState.CLIMBING, child.State);
        Assert.False(child.CheckCollisionWithWorld);
        Assert.Equal(Vector.UP_VECTOR * Petitpider.GetWalkingSpeed(variant), child.Velocity);
        var origin = child.Origin;
        for (int frame = 1; frame <= 8; frame++)
        {
            Assert.Equal(9 + (frame / (variant == 0 ? 4 : 2)) % 2, child.CurrentAnimation.CurrentFrame);
            Tick(child);
        }
        Assert.Equal(origin.X, child.Origin.X);
        Assert.Equal(origin.Y - 8 * Petitpider.GetWalkingSpeed(variant), child.Origin.Y);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FirstFortressDoorReleasesTheBossAfterTheBarAndDrawsAllArrivalSteps(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true);
        stage.LoadX1(9, 4, levelTest: true);
        var game = stage.Game;
        var boss = Assert.IsType<Bosspider>(game.Boss);
        for (int t = 0; t < 330; t++) stage.Tick();
        for (int t = 0; t < 900 && !boss.Alive; t++)
        {
            game.Player.Invincible = true;
            stage.Tick(Keys.RIGHT);
        }
        Assert.True(boss.Alive);
        for (int t = 0; t < 180 && !boss.Visible; t++)
        {
            Assert.Equal(224, boss.Origin.Y);
            stage.Tick();
        }
        Assert.Equal(32, boss.Health);
        Assert.True(boss.Visible);
        Assert.Equal(0, boss.CurrentAnimation.CurrentFrame);
        for (int step = 1; step <= 16; step++)
        {
            stage.TickAndRender(Keys.NONE);
            Assert.Equal(FixedSingle.FromSubpixels(224 * 256 + step * 640), boss.Origin.Y);
            Assert.Equal(step / 4 % 4, boss.CurrentAnimation.CurrentFrame);
        }
        stage.Tick();
        Assert.Equal(BosspiderState.WAITING, boss.State);
        Assert.Equal(Vector.NULL_VECTOR, boss.Velocity);
        Assert.False(game.Player.InputLocked);
        game.RNG.UpdateSeed(0x1234);
        for (int t = 143; t <= 445; t++)
        {
            Tick(boss);
            // Event $63's first scan is t0. Each axis changes on entry
            // to an endpoint cell, never by snapping to the rail center.
            int image = t switch
            {
                < 190 => (t - 142) / 4 % 4,
                <= 252 => 0,
                < 348 => (t - 252) / 4 % 4,
                <= 356 => 21,
                < 366 => 17,
                < 373 => 18,
                _ => (System.Math.Min(t, 444) - 372) / 4 % 4
            };
            Assert.Equal(image, boss.CurrentAnimation.CurrentFrame);
            if (t is 191 or 195 or 196 or 372 or 373)
            {
                var layout = game.World.ForegroundLayout;
                int[] maps = t is 196 or 372 ? [0xA6, 0xA7, 0xA7, 0xA8] : [0xA5, 0, 0, 0xA5];
                for (int i = 0; i < 4; i++)
                    Assert.Same(game.ResolveLevelMap("ForegroundTilemap", maps[i]),
                        layout.GetMapFrom((0x1660 + 16 * i, 411)));
            }
            switch (t)
            {
                case 191: Assert.Equal(0xE7EE, game.RNG.Value); break;
                case 252: Check(BosspiderState.DESCENDING, 5832, 264, 0, 0); break;
                case 294: Check(BosspiderState.TRAVERSING, 5832, 369, -4, 0); break;
                case 307: Check(BosspiderState.DESCENDING, 5780, 369, 0, 4); break;
                case 311: Check(BosspiderState.TRAVERSING, 5780, 385, -4, 0); break;
                case 323: Check(BosspiderState.DESCENDING, 5732, 385, 0, 4); break;
                case 331: Check(BosspiderState.TRAVERSING, 5732, 417, 4, 0); break;
                case 344: Check(BosspiderState.DESCENDING, 5784, 417, 0, 4); break;
                case 348: Check(BosspiderState.VULNERABLE, 5784, 433, 0, 0); break;
                case 373: Check(BosspiderState.RETREATING, 5784, 433, 0, 0); break;
                case 443: Check(BosspiderState.RETREATING, 5784, 223, 0, -3); break;
                case 444: Check(BosspiderState.WAITING, 5784, 223, 0, 0); break;
                case 445: Assert.Equal(0xB7A5, game.RNG.Value); break;
            }
        }
        void Check(BosspiderState state, int x, int y, int vx, int vy)
        {
            Assert.Equal(state, boss.State);
            Assert.Equal(new Vector(x, y), boss.Origin);
            Assert.Equal(new Vector(vx, vy), boss.Velocity);
        }
    }

    [Fact]
    public void FloorEntryShowsTheShutterBeforeAdmittingHitsAndAdvancesTheOpenEye()
    {
        var boss = Spawn();
        boss.Health = 32;
        boss.State = BosspiderState.DESCENDING;
        boss.Origin = (200, 432);

        Tick(boss);
        Assert.Equal(BosspiderState.VULNERABLE, boss.State);
        Assert.Equal(HitResponse.REFLECT, boss.HitResponse);
        Assert.Equal(21, boss.CurrentAnimation.CurrentFrame);
        for (int i = 1; i <= 24; i++)
        {
            Tick(boss);
            Assert.Equal(HitResponse.ACCEPT, boss.HitResponse);
            Assert.Equal(i <= 8 ? 21 : i < 18 ? 17 : 18, boss.CurrentAnimation.CurrentFrame);
        }
        var position = boss.Origin;
        Tick(boss);
        Assert.Equal(position, boss.Origin);
        Assert.Equal(BosspiderState.RETREATING, boss.State);
        Assert.Equal(HitResponse.REFLECT, boss.HitResponse);
        Assert.Equal(0, boss.CurrentAnimation.CurrentFrame);
        Tick(boss);
        Assert.Equal(position - new Vector(0, 3), boss.Origin);
    }

    private static Bosspider EnterFirstRoute(PackagedStage stage)
    {
        stage.LoadX1(9, 4, levelTest: true);
        var game = stage.Game;
        var boss = Assert.IsType<Bosspider>(game.Boss);
        for (int t = 0; t < 330; t++) stage.Tick();
        for (int t = 0; t < 1350 && boss.State != BosspiderState.WAITING; t++)
        {
            game.Player.Invincible = true;
            stage.Tick(game.BossBattle ? Keys.NONE : Keys.RIGHT);
        }
        Assert.Equal(BosspiderState.WAITING, boss.State);
        game.RNG.UpdateSeed(0x1234);
        return boss;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void APlayerPelletChangesTheBodyPaletteForOneDraw(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true);
        var boss = EnterFirstRoute(stage);
        var game = stage.Game;
        for (int t = 143; t < 357; t++)
            stage.Tick();
        Assert.Equal(BosspiderState.VULNERABLE, boss.State);
        Assert.Equal(HitResponse.ACCEPT, boss.HitResponse);
        game.Player.Invincible = true;
        game.Player.Direction = Direction.RIGHT;
        // The full stage consumes RNG outside the actor pass. Use the same
        // offset as the CPU fixture, relative to the lane actually selected.
        game.Player.Origin = boss.PixelOrigin - (16, 7);
        for (int t = 357; t <= 381; t++)
        {
            stage.TickAndRender(t == 357 ? Keys.SHOT : Keys.NONE);
            Assert.Equal(31, boss.Health);
            Assert.Equal(381 - t, boss.RemainingInvincibilityFrames);
            Assert.Equal(t < 381, boss.Invincible);
            var row = game.GetPaletteByName(t == 357 ? "flashingPalette" : "Bosspider");
            Assert.NotNull(row);
            var texture = boss.SpriteSheet.GetFrameSequence("Original")[boss.CurrentAnimation.CurrentFrame].Texture;
            var draw = Assert.Single(Mock.Get(game).Invocations.Where(c =>
                c.Method.Name == nameof(BaseEngine.RenderSprite) && ReferenceEquals(c.Arguments[0], texture)));
            Assert.Same(row, draw.Arguments[1]);
        }
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 349)]
    [InlineData(false, 357)]
    [InlineData(false, 372)]
    [InlineData(true, 0)]
    [InlineData(true, 349)]
    [InlineData(true, 357)]
    [InlineData(true, 372)]
    public void BodyFlashesOnlyOnAcceptedImpactAndBridgesKeepTheirOwnObjectRow(bool originalSlots, int hit)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true);
        var boss = EnterFirstRoute(stage);
        var game = stage.Game;
        Assert.Equal((byte)4, boss.ReleasedQueue);
        Assert.Equal((byte)2, boss.OriginalObjectPriority);
        var calls = Mock.Get(game).Invocations;
        for (int t = 143; t <= 397; t++)
        {
            Tick(boss);
            if (t == hit || hit == 349 && t == 369 || hit == 0 && t is 348 or 373)
            {
                // Check both reflected boundaries and an otherwise valid hit
                // while the previous hit's invulnerability timer is running.
                Assert.Equal(t is 348 or 373 ? HitResponse.REFLECT : HitResponse.ACCEPT, boss.HitResponse);
                game.Player.Hurt(boss, 1);
            }
            if (t is < 191 or > 196 and < 348) continue;
            bool damaged = hit > 0 && t >= hit;
            Assert.Equal(damaged ? 31 : 32, boss.Health);
            Assert.Equal(damaged ? System.Math.Max(0, hit + 24 - t) : 0, boss.RemainingInvincibilityFrames);
            Assert.True(boss.Visible);
            bool flash = t == hit;
            Assert.Equal((byte)(flash ? 0 : 4), boss.OriginalObjectPalette);
            string body = flash ? "flashingPalette" : "Bosspider";
            Assert.Equal(body, boss.PaletteName);
            calls.Clear();
            boss.Render(null!);
            var draws = calls.Where(c => c.Method.Name == nameof(BaseEngine.RenderSprite)).ToArray();
            int bridges = t is >= 191 and < 196 or >= 373 and < 378 ? 8 : 0;
            Assert.Equal(1 + bridges, draws.Length);
            Assert.All(draws, draw => Assert.Equal(XSharp.Graphics.Format.L8,
                Assert.IsType<LevelReaderTests.MemoryTexture>(draw.Arguments[0]).Format));
            var bodyRow = Assert.IsAssignableFrom<Palette>(draws[^1].Arguments[1]);
            Assert.Same(game.GetPaletteByName(body), bodyRow);
            if (flash)
                for (int i = 1; i < 16; i++)
                    Assert.Equal(((256 - i * 8) << 16) | 0xF8F8, bodyRow.GetColor(i).ToBgra() & 0xFFFFFF);
            else
                Assert.Equal(0x38B8A0, bodyRow.GetColor(1).ToBgra() & 0xFFFFFF);
            Assert.All(draws.Take(bridges), draw =>
            {
                var row = Assert.IsAssignableFrom<Palette>(draw.Arguments[1]);
                Assert.Equal("Bosspider.Bridge", row.Name);
                Assert.Equal(0xF8F8F8, row.GetColor(1).ToBgra() & 0xFFFFFF);
                Assert.Equal(0x809860, row.GetColor(9).ToBgra() & 0xFFFFFF);
            });
            Assert.Equal(body, boss.PaletteName);
        }
    }

    [Fact]
    public void FortressStageSetNineContainsTheCompleteBossBroodAndBridgeGroup()
    {
        using var stream = typeof(Bosspider).Assembly.GetManifestResourceStream("X1Fortress.9F.bin");
        Assert.NotNull(stream);
        var art = BaseEngine.ReadObjectGroup(stream, maxHeight: 96);
        Assert.Equal(22, art.Frames.Length);
        Assert.Equal(4, art.Frames.Take(4).Select(f => Convert.ToHexString(
            System.Security.Cryptography.SHA256.HashData(System.Runtime.InteropServices.MemoryMarshal.AsBytes(f.Pixels.AsSpan())))).Distinct().Count());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DefeatHoldsTheLastEyePoseExpandsFromTheCenterAndHandsOffOnce(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true);
        stage.LoadX1(9, 4, levelTest: true);
        var game = stage.Game;
        var boss = Assert.IsType<Bosspider>(game.Boss);
        for (int t = 0; t < 330; t++) stage.Tick();
        for (int t = 0; t < 1350 && boss.State != BosspiderState.VULNERABLE; t++)
        {
            game.Player.Invincible = true;
            stage.Tick(game.BossBattle ? Keys.NONE : Keys.RIGHT);
        }
        Assert.Equal(BosspiderState.VULNERABLE, boss.State);
        int pose = boss.CurrentAnimation.CurrentFrame;
        int notifications = 0;
        boss.BossDefeatedEvent += (_, _) => notifications++;
        var sounds = new List<XSharp.Engine.Sound.NativeSoundRequest>();
        game.NativeSoundRequested += sounds.Add;
        boss.Die();
        Assert.Equal(40, game.FreezingSpritesFrames);
        int brightness = 1;
        var rows = new byte[224];
        for (int t = 1; t <= 488; t++)
        {
            sounds.Clear();
            if (t is 40 or 41 or 297 or 314 or 371)
                stage.TickAndRender(Keys.NONE);
            else
                stage.Tick();
            Assert.Equal(t <= 40, game.FreezingSprites);
            Assert.Equal(pose, boss.CurrentAnimation.CurrentFrame);
            Assert.True(boss.Visible);
            Assert.Equal(0, notifications);
            int clock = game.Player.X1LogicCounter;
            Assert.Equal(t is >= 42 and <= 296 && (clock & 3) == 0,
                sounds.Any(s => s.Command is >= 0x93 and <= 0x96));
            Assert.Equal(t == 314, sounds.Any(s => s.Command == 0x21));
            if (t < 297) continue;
            if (t > 297 && (clock & 1) == 0 && brightness < 31) brightness++;
            if (t <= 313)
                rows = [.. rows[1..113], (byte)brightness, .. rows[112..223]];
            else
            {
                rows[8..117].CopyTo(rows, 0);
                rows[105..214].CopyTo(rows, 115);
                Array.Fill(rows, (byte)brightness, 108, 8);
            }
            CheckRows();
        }
        stage.TickAndRender(Keys.NONE);
        Assert.False(boss.Visible);
        brightness = 31;
        do
        {
            Array.Fill(rows, (byte)brightness);
            CheckRows();
            stage.Tick();
            Assert.Equal(0, notifications);
            if ((game.Player.X1LogicCounter & 1) == 0) brightness--;
        } while (brightness != 0);
        Array.Clear(rows);
        CheckRows();
        stage.Tick();
        Assert.Equal(1, notifications);
        stage.Tick();
        Assert.Equal(1, notifications);
        Assert.True(!boss.Alive || boss.MarkedToRemove);

        void CheckRows()
        {
            var mock = Mock.Get(game);
            mock.Invocations.Clear();
            boss.RenderSceneOverlay(game);
            var runs = mock.Invocations.Where(c => c.Method.Name == nameof(BaseEngine.FillRectangle)).ToArray();
            int index = 0;
            for (int row = 0; row < rows.Length; row++)
            {
                if (rows[row] == 0) continue;
                int first = row;
                while (row + 1 < rows.Length && rows[row + 1] == rows[first]) row++;
                var expected = game.WorldBoxToScreen(game.Camera.LeftTop + new Box(0, first, 256, row - first + 1));
                var arguments = runs[index++].Arguments;
                Assert.Equal(expected, Assert.IsType<XSharp.Math.Geometry.RectangleF>(arguments[0]));
                var color = Assert.IsType<XSharp.Graphics.Color>(arguments[1]);
                Assert.Equal(rows[first] * 255 / 31, color.R);
                Assert.Equal(color.R, color.G);
                Assert.Equal(color.R, color.B);
            }
            Assert.Equal(index, runs.Length);
        }
    }

    public void Dispose()
    {
        typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previousEngine);
    }

    private sealed class TestSpriteSheet : SpriteSheet
    {
        public override Frame AddFrame(Box boundingBox, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, boundingBox, hitbox, null!, true);
            frames.Add(frame);
            return frame;
        }
    }
}
