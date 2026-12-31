"""B343. Dispatch the compiled room and eye receivers with a real X1 BusterLemon."""
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
from managed_x1_armadillo_rebound import BUILD, REVISION, fragments

SOURCES = (
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Bosses.X1/RangdaRoom.cs",
    "XSharp.Bosses.X1/RangdaPart.cs",
    "XSharp.Bosses.X1/RangdaShot.cs",
    "XSharp.Bosses.X1/Controllers/RangdaPattern.cs",
    "XSharp.Bosses.X1/Controllers/X1BossCombat.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/HUDLayouts.cs",
    "XSharp/Engine/X1TransferTiming.cs",
    "XSharp/Engine/X1SmallEffectSlots.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharp/Engine/RNG.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/EntityFactory.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerGunOrigin.cs",
    "XSharp/Engine/Entities/PlayerX1GunPose.cs",
    "XSharp/Engine/Entities/PlayerArmFiring.cs",
    "XSharp/Engine/Entities/Weapons/BusterLemon.cs",
    "XSharp/Engine/Entities/Weapons/BusterWeapon.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Effects/X1LemonImpact.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.X1.cs",
    "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp/Engine/Players/BusterProfile.cs",
    "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
    "XSharpShared/Engine/Enemies/Native/NativeAim32.cs",
    "XSharpShared/Engine/Enemies/X1/X1FlammingleData.g.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharpShared/Engine/SnesRandom.cs",
    "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
)

PROGRAM = r"""
#nullable disable
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Bosses.X1;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
var timer = typeof(RangdaPart).GetField("timer", instance);
var step = typeof(RangdaPart).GetField("step", instance);
var dispatch = typeof(BaseEngine).GetMethod("DispatchRemainingActors", instance);
while (Console.ReadLine() is string line)
{
    var c = line.Split(' ').Select(int.Parse).ToArray();
    int playerX = c[0], launch = c[2], delay = c[3];
    bool lethal = c.Length == 5;
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    FieldInfo Field(string name) => typeof(BaseEngine).GetField(name, instance);
    void Assign(string name, object value) => Field(name).SetValue(engine, value);
    T Read<T>(string name) => (T)Field(name).GetValue(engine);
    typeof(BaseEngine).GetProperty("RNG").SetValue(engine, new RNG(1));
    var actions = Read<Dictionary<string, PrecacheAction>>("precacheActions");
    foreach (var type in new[] { typeof(RangdaRoom), typeof(RangdaPart), typeof(RangdaShot), typeof(Boss),
             typeof(BossHealthHUD), typeof(Player), typeof(Weapon), typeof(BusterLemon),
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
    var body = Sheet("Rangda");
    foreach (string name in RangdaPart.Poses.Append("Shot"))
        body.AddFrameSquence(name).AddFrame(new Box(0, 0, 24, 24), Box.EMPTY_BOX, 1, true);
    var channel = new Mock<SoundChannel>(1f);
    channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
    Assign("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
    Assign("precachedSoundsByName", new Dictionary<string, int> { ["Small Hit"] = 0 });
    Assign("precachedSounds", new List<PrecachedSound> { new("Small Hit", "fixture") });
    Assign("aliveEntities", Activator.CreateInstance(Field("aliveEntities").FieldType));
    Assign("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
    engine.PlayerProfile = PlayerProfile.X1Strict;
    engine.PlayerBuster = BusterProfile.X1Strict;
    Player player = engine.Entities.Create<Player>(new { Origin = new Vector(playerX, 86), CheckTouchingEntities = false });
    player.Alive = true;
    player.Health = 32;
    Assign("player", engine.Entities.GetReferenceTo(player));
    engine.Camera.NoConstraints = true;
    engine.Camera.SetOrigin((256, 256), false);
    engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
    engine.NativeSoundRequested += _ => {};
    player.Direction = playerX < 128 ? Direction.RIGHT : Direction.LEFT;
    typeof(Sprite).GetMethod("PlaceWithoutCollision", instance).Invoke(player, [new Vector(playerX, 86)]);

    // As in the room CPU fixture, the small-effect pool is full.
    var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
    for (int slot = 0; slot < 31; slot++)
        if (!effects.TryAllocate(300 + slot, out _)) throw new InvalidDataException("Reserve small slot");
    if (engine.FindFreeX1SmallEffectSlot(31) != null) throw new InvalidDataException("Unreserved effect");
    var room = engine.Entities.Create<RangdaRoom>().Target;
    room.CreateResources();
    room.Origin = (224, 128);
    room.Health = 32;
    room.Alive = true;
    room.CheckTouchingEntities = false;
    if (!(bool)typeof(RangdaRoom).GetMethod("Admit", instance).Invoke(room, null))
        throw new InvalidDataException("Room admission");
    var parts = engine.Entities.OfType<RangdaPart>().ToArray();
    void Start(Sprite s)
    {
        s.CreateResources();
        engine.spawnedEntities.Remove(s);
        s.NotifySpawn();
        s.PostSpawn();
        s.CheckTouchingEntities = false;
    }
    foreach (var actor in parts) Start(actor);
    if (lethal) parts.Single(p => p.Origin.X.Floor() == (playerX == 80 ? 184 : 72)).Health = 1;
    typeof(RangdaRoom).GetProperty("Phase", instance).SetValue(room, RangdaRoom.Stage.Choose);
    engine.RNG.UpdateSeed((ushort)c[1]);
    Entity[] actors = [room, ..parts];
    if (!parts.Select(p => p.Origin.X.Floor()).SequenceEqual(new[] { 184, 72, 128 }) ||
        actors.Any(e => e.ControllerPriority != 0))
        throw new InvalidDataException("Unexpected room order");
    BusterLemon shot = null;
    RangdaPart eye = null;
    int damage = 0;
    foreach (var part in parts)
        part.TakeDamageEvent += (_, attacker, _) => {
            if (attacker != shot || part != eye) throw new InvalidDataException("Unexpected contact");
            damage++;
        };

    int stop = launch < 0 ? 140 : launch < 80 ? 34 : 109;
    int first = -1;
    for (int t = 0; t < stop; t++)
    {
        typeof(BaseEngine).GetProperty("FrameCounter", instance).SetValue(engine, (long)t);
        if (t == launch)
        {
            player.ShootLemon();
            shot = engine.Entities.OfType<BusterLemon>().Single();
            Start(shot);
            if (shot.NativeWeaponIndex != 0 || shot.X1ShotPool?.Pool is not { UsesNativeSlots: true } pool ||
                !pool.TryGetOwnedSlot(shot.Index, out var slot) || slot.Address != 0x1228)
                throw new InvalidDataException("Pellet slot");
        }
        if (shot is { Alive: true, MarkedToRemove: false })
        {
            shot.PreThink();
            shot.DoFrame();
            if (!shot.MarkedToRemove) shot.PostThink();
        }
        bool live = shot is { Alive: true, MarkedToRemove: false };
        int x = live ? shot.Origin.X.Floor() : -1;
        int y = live ? shot.Origin.Y.Floor() : -1;
        int power = live ? shot.Damage.Floor() : 0;
        var active = actors.Where(a => a.Alive && !a.MarkedToRemove).ToArray();
        foreach (var actor in active) actor.PreThink();
        dispatch.Invoke(engine, [active, false, false, false]);
        eye ??= parts.Single(a => a.Busy);
        int time = (int)timer.GetValue(eye);
        // Inject two visits only in the diagnostic run and only after issue.
        if (t == 0 && delay != 0) timer.SetValue(eye, time += delay);
        int count = engine.Entities.OfType<RangdaShot>().Count();
        if (lethal)
        {
            if (damage != 0 && first < 0) first = t;
            var survivor = parts.Single(p => !p.IsNose && p != eye);
            int attack = (int)(RangdaAttack)typeof(RangdaPart).GetField("attack", instance).GetValue(survivor);
            int repeats = (int)typeof(RangdaPart).GetField("shots", instance).GetValue(survivor);
            int point = -1, gate = -1;
            if (live && damage != 0)
            {
                var retained = shot.X1ShotPool.Pool;
                point = retained.ReadRetainedWord(shot.Index, 0x33);
                gate = retained.ReadRetainedByte(shot.Index, 0x30);
            }
            Console.WriteLine($"L {line} {t} {room.Phase} {eye.Health.Floor()} {room.Health.Floor()} " +
                $"{(eye.MarkedToRemove ? 1 : 0)} {damage} {(survivor.Busy ? 1 : 0)} {2 * attack} {repeats} " +
                $"{engine.RNG.Value} {point} {gate} {x}");
            if (first >= 0 && first + 3 == t) break;
            continue;
        }
        Console.WriteLine($"{line} {t} {room.Phase} {eye.CurrentAnimationName} {(eye.AcceptShots ? 1 : 0)} " +
            $"{eye.Origin.X.Floor()} {eye.Health.Floor()} {step.GetValue(eye)} {time} {x} {y} {power} " +
            $"{damage} {count} {room.Health.Floor()} {eye.Cooldown} {engine.RNG.Value}");
        if (damage != 0 && first < 0) first = t;
        if (!eye.Busy || first >= 0 && first + 1 == t) break;
    }
}
"""


def commands(build, cases):
    for path in SOURCES:
        old, new = (fragments(path, rev) for rev in (BUILD, REVISION))
        if path.endswith("/Boss.cs"):
            new = new.replace(b"    public virtual bool PausesX3PaletteCycles => false;\n", b"")
        if old != new:
            raise ValueError("Review changes in " + path)
    directory = Path(build).expanduser().resolve(strict=True)
    rows = list(documents(directory, SOURCES, revision=BUILD))
    rows.extend(" ".join(map(str, case)) for case in cases)
    return run_control(directory, PROGRAM, rows, x1_bosses=True, x1_enemies=True, moq=True)
