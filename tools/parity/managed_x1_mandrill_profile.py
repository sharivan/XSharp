"""B321–323. Exercise Mandrill, both live sparks and the boss freeze callback."""
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from managed_x1_armadillo_rebound import BUILD, REVISION, fragments

SOURCES = (
    "XSharp.Bosses.X1/Controllers/MandrillArt.g.cs",
    "XSharp.Bosses.X1/Controllers/MandrillContact.cs",
    "XSharp.Bosses.X1/Controllers/SparkMandrillControl.cs",
    "XSharp.Bosses.X1/Controllers/X1BossCombat.cs",
    "XSharp.Bosses.X1/Mandrill.cs",
    "XSharp.Bosses.X1/MandrillAtlas.cs",
    "XSharp.Bosses.X1/MandrillShot.cs",
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/Entities/Effects/X1BossSmoke.cs",
    "XSharp/Engine/Entities/Effects/X1LemonImpact.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/EntityFactory.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerArmFiring.cs",
    "XSharp/Engine/Entities/PlayerGunOrigin.cs",
    "XSharp/Engine/Entities/PlayerX1ControllerDispatch.cs",
    "XSharp/Engine/Entities/PlayerX1GunPose.cs",
    "XSharp/Engine/Entities/PlayerX1Victory.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.X1.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Weapons/BusterLemon.cs",
    "XSharp/Engine/Entities/Weapons/BusterWeapon.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/FadingControl.cs",
    "XSharp/Engine/Graphics/Animation.cs",
    "XSharp/Engine/Graphics/SpriteSheet.cs",
    "XSharp/Engine/Graphics/X1DefeatPalette.cs",
    "XSharp/Engine/PlayerProfiles.cs",
    "XSharp/Engine/Players/BusterProfile.cs",
    "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp/Engine/RNG.cs",
    "XSharp/Engine/World/ForegroundLayout.cs",
    "XSharp/Engine/World/Layout.cs",
    "XSharp/Engine/X1SmallEffectSlots.cs",
    "XSharpShared/Engine/Collision/CollisionData.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
    "XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs",
    "XSharpShared/Engine/Enemies/X1/X1MissileControl.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
    "XSharpShared/Engine/SnesRandom.cs",
    "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
    "XSharpShared/Graphics/Color.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
)

PROGRAM = r"""
#nullable disable
using Moq;
using Moq.Protected;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
var think = typeof(Mandrill).GetMethod("OnThink", instance);
var spark = typeof(MandrillShot).GetMethod("OnThink", instance);
var effects = typeof(BaseEngine).GetMethod("HandleScreenEffects", instance);
while (Console.ReadLine() is string line)
{
    var c = line.Split(' ').Select(int.Parse).ToArray();
    bool fortress = c[0] == 11, strict = c[1] == 1;
    int mode = c[2];
    string key = $"{c[0]} {c[1]} {mode}";
    bool entrance = mode == 0, discharge = mode == 2;
    int playerX = entrance || discharge ? 152 : 35;
    int playerY = entrance ? 72 : discharge ? 162 : 166;
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    FieldInfo Field(string name) => typeof(BaseEngine).GetField(name, instance);
    void Assign(string name, object value) => Field(name).SetValue(engine, value);
    T Read<T>(string name) => (T)Field(name).GetValue(engine);
    typeof(BaseEngine).GetProperty("RNG").SetValue(engine, new RNG(1));
    typeof(BaseEngine).GetProperty("FadingControl", instance).SetValue(engine, new FadingControl());
    var actions = Read<Dictionary<string, PrecacheAction>>("precacheActions");
    foreach (var type in new[] { typeof(Mandrill), typeof(MandrillShot), typeof(X1BossSmoke),
             typeof(Boss), typeof(BossHealthHUD), typeof(Player), typeof(Weapon), typeof(BusterLemon),
             typeof(BusterWeapon), typeof(SnesObjectPoolController) })
        actions[type.AssemblyQualifiedName] = new PrecacheAction(type) { Called = true };
    SpriteSheet Sheet(string name)
    {
        var sheets = Read<List<SpriteSheet>>("spriteSheets");
        var sheet = (SpriteSheet)Activator.CreateInstance(suite.GetNestedType("Sheet", BindingFlags.NonPublic));
        Read<Dictionary<string, int>>("spriteSheetsByName")[name] = sheets.Count;
        sheets.Add(sheet);
        return sheet;
    }
    Weapon.AddSequences(Sheet("X Weapons"));
    var body = Sheet(MandrillAtlas.Sheet).AddFrameSquence("Body");
    for (int i = 0; i < 31; i++)
        body.AddFrame(new Box(0, 0, 24, 24), Box.EMPTY_BOX, 1, true);
    var channel = new Mock<SoundChannel>(1f);
    channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
    Assign("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
    Assign("precachedSoundsByName", new Dictionary<string, int> { ["Small Hit"] = 0,
        ["Big Hit"] = 0, ["Boss Explosion"] = 0, ["Boss Final Explode"] = 0 });
    Assign("precachedSounds", new List<PrecachedSound> { new("Small Hit", "fixture") });
    Assign("aliveEntities", Activator.CreateInstance(Field("aliveEntities").FieldType));
    Assign("freezingSpriteExceptions", Activator.CreateInstance(Field("freezingSpriteExceptions").FieldType));
    Assign("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
    engine.PlayerProfile = strict ? PlayerProfile.X1Strict : PlayerProfile.X1;
    engine.PlayerBuster = BusterProfile.X1Strict;
    var origin = new Vector(playerX, playerY);
    Player player = engine.Entities.Create<Player>(new { Origin = origin, CheckTouchingEntities = false });
    // Isolate captured physics from the configured bundle and the Buster in the crossed runs.
    bool captureStrict = mode == 4 ? !strict : strict;
    player.CapturePhysics((captureStrict ? PlayerProfile.X1Strict : PlayerProfile.X1).Physics);
    player.Alive = player.GodMode = true;
    player.Health = 32;
    Assign("player", engine.Entities.GetReferenceTo(player));
    engine.Camera.NoConstraints = true;
    engine.Camera.SetOrigin((256, 256), false);
    engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
    engine.NativeSoundRequested += _ => {};
    player.Direction = Direction.RIGHT;
    typeof(Sprite).GetMethod("PlaceWithoutCollision", instance).Invoke(player, [origin]);

    var b = engine.Entities.Create<Mandrill>().Target;
    b.CreateResources();
    b.Fortress = fortress;
    b.Origin = new Vector(entrance || discharge ? 208 : 64, entrance ? 72 : 162);
    b.Direction = Direction.LEFT;
    b.Alive = true;
    b.Visible = false;
    int hp = mode == 3 ? 2 : 1;
    b.Health = entrance ? 0 : hp;
    b.CheckTouchingEntities = false;
    typeof(BaseEngine).GetProperty("Boss", instance).SetValue(engine, b);
    var encounter = fortress ? SparkMandrillEncounter.FortressRefight : SparkMandrillEncounter.PowerPlant;
    var control = new SparkMandrillControl(encounter, b.Origin.X.Floor() << 8, b.Origin.Y.Floor() << 8);
    typeof(Mandrill).GetProperty("Control", instance).SetValue(b, control);
    void Tick(int t) => typeof(BaseEngine).GetProperty("FrameCounter", instance).SetValue(engine, (long)t);
    void Set(string name, object value) => typeof(SparkMandrillControl).GetProperty(name, instance).SetValue(control, value);
    void Begin(Sprite s)
    {
        s.CreateResources();
        engine.spawnedEntities.Remove(s);
        s.NotifySpawn();
        s.PostSpawn();
        s.CheckTouchingEntities = false;
    }
    if (entrance)
    {
        // Enter the timed state without invoking door or presentation services.
        var initial = control.Advance(new SparkMandrillInput(playerX));
        if (!initial.LockPlayer || control.Brightness != 1) throw new InvalidDataException("First visit");
        for (int t = 2; t <= 212; t++)
        {
            Tick(t);
            think.Invoke(b, null);
            var f = engine.FadingControl;
            var level = f.FadingLevel;
            if (level.X != level.Y || level.Y != level.Z || level.W != 0 ||
                f.FadingColor.R != 255 || f.FadingColor.G != 255 || f.FadingColor.B != 255)
                throw new InvalidDataException("Expected white RGB fade");
            byte[] ramp = new byte[32];
            for (int i = 0; i < 32; i++)
            {
                int v = i * 8;
                var color = FadingControl.Apply(new Color(v, v, v, 255), f);
                if (color.R != color.G || color.R != color.B || color.A != 255)
                    throw new InvalidDataException("Unexpected neutral color");
                ramp[i] = color.R;
            }
            Console.WriteLine($"{key} {t} {control.State} {control.Brightness} {System.Math.Round(31 * level.X)} " +
                $"{b.Visible} {b.Pose} {b.CurrentAnimation?.CurrentFrame ?? -1} {b.PaletteName} {Convert.ToHexString(ramp)}");
        }
        continue;
    }

    Set("Health", hp);
    Set("State", discharge ? SparkMandrillState.DischargeStart : SparkMandrillState.Impact);
    Set("Timer", 2);
    Set("Animation", (byte)11);
    typeof(Mandrill).GetMethod("SelectPose", instance).Invoke(b, null);
    if (discharge)
    {
        for (int i = 3; i < c.Length; i += 3)
            engine.World.ForegroundLayout.AddMap((c[i], c[i + 1]), (CollisionData)c[i + 2]);
        var hash = System.Security.Cryptography.SHA256.HashData(MandrillArt.Palettes);
        for (int j = 0; j <= 10; j++)
        {
            Tick(430 + j);
            think.Invoke(b, null);
            if ((control.State == SparkMandrillState.DischargeRelease) != (j == 10))
                throw new InvalidDataException("Wrong launch tick");
        }
        var shots = engine.Entities.OfType<MandrillShot>().ToArray();
        Console.WriteLine($"{key} P {Convert.ToHexString(hash)} {b.PaletteName} {shots.Length}");
        foreach (var s in shots) Begin(s);
        for (int t = 441; t <= 561; t++)
        {
            Tick(t);
            for (int i = 0; i < shots.Length; i++)
            {
                var s = shots[i];
                spark.Invoke(s, null);
                Console.WriteLine($"{key} {t} {i} {s.Spark.State} {s.Origin.X.Floor()} {s.Origin.Y.Floor()} " +
                    $"{s.CurrentAnimation.CurrentFrame} {s.PaletteName} {s.Visible} {s.MarkedToRemove}");
            }
        }
        continue;
    }

    Tick(477);
    player.ShootLemon();
    var pellet = engine.Entities.OfType<BusterLemon>().Single();
    Begin(pellet);
    pellet.PreThink();
    pellet.DoFrame();
    pellet.PostThink();
    int old = b.Pose;
    Console.WriteLine($"{key} B {pellet.Origin.X.Floor()} {pellet.Origin.Y.Floor()} {old}");
    think.Invoke(b, null);
    for (int u = 0; u <= (mode == 3 ? 0 : 374); u++)
    {
        if (u > 0)
        {
            Tick(477 + u);
            if (u == 61)
            {
                // Freeze the effect pool at capacity. Only the body and effect controllers run.
                for (int slot = 0; slot < 31; slot++)
                {
                    if (engine.FindFreeX1SmallEffectSlot(31) is not int free) break;
                    var smoke = engine.Entities.Create<X1BossSmoke>().Target;
                    smoke.NativeSlot = free;
                    smoke.Alive = true;
                }
                if (engine.FindFreeX1SmallEffectSlot(31) != null) throw new InvalidDataException("Effect pool");
            }
            effects.Invoke(engine, null);
            if (u > 60) think.Invoke(b, null);
        }
        Console.WriteLine($"{key} {u} {b.UseX1DefeatSequence} {control.State} {control.Health} " +
            $"{b.Pose} {b.CurrentAnimation?.CurrentFrame ?? -1} {b.Visible} {engine.FreezingSpritesFrameCounter} " +
            $"{b.ExplodingFrameCounter} {b.Exploding} {b.Origin.X.Floor()} {b.Origin.Y.Floor()}");
    }
}
"""


def verify_sources():
    for path in SOURCES:
        old, new = (fragments(path, revision) for revision in (BUILD, REVISION))
        if path.endswith("/Boss.cs"):
            new = new.replace(b"    public virtual bool PausesX3PaletteCycles => false;\n", b"")
        if old != new:
            raise ValueError("Review changes in " + path)
        if path.endswith("/Player.cs"):
            def capture(revision):
                body = source_bytes(path, revision=revision)
                begin = body.index(b"    internal void CapturePhysics(")
                return body[begin:body.index(b"    public Player()", begin)]
            if capture(BUILD) != capture(REVISION):
                raise ValueError("Review captured physics")


def commands(build, rooms):
    verify_sources()
    directory = Path(build).expanduser().resolve(strict=True)
    rows = list(documents(directory, SOURCES, revision=BUILD))
    for stage, room in rooms.items():
        for strict in (0, 1):
            for mode in range(5):
                cells = room.terrain if mode == 2 else ()
                values = [stage, strict, mode, *(v for cell in cells for v in cell)]
                rows.append(" ".join(map(str, values)))
    return run_control(directory, PROGRAM, rows, x1_bosses=True, x1_enemies=True, moq=True)
