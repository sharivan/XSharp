"""B345. Invoke the compiled cut, freeze gate, child controller and slot release."""
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from managed_x1_armadillo_rebound import BUILD, REVISION

SOURCES = (
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Bosses.X1/Mammoth.cs",
    "XSharp.Bosses.X1/MammothShot.cs",
    "XSharp.Bosses.X1/MammothAtlas.cs",
    "XSharp.Bosses.X1/Controllers/FlameMammothControl.cs",
    "XSharp.Bosses.X1/Controllers/MammothArt.g.cs",
    "XSharp.Bosses.X1/Controllers/MammothFlameArt.g.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/X1TransferTiming.cs",
    "XSharp/Engine/FadingControl.cs",
    "XSharp/Engine/Graphics/Animation.cs",
    "XSharp/Engine/PlayerProfiles.cs",
    "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp/Engine/RNG.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharp/Engine/Entities/Effects/X1BossSmoke.cs",
    "XSharp/Engine/Graphics/X1DefeatPalette.cs",
    "XSharpShared/Graphics/Color.cs",
    "XSharp/Engine/Entities/Camera.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/EntityFactory.cs",
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerX1ControllerDispatch.cs",
    "XSharp/Engine/Entities/PlayerX1Victory.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.X1.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs",
)

PROGRAM = r"""
#nullable disable
using Moq;
using Moq.Protected;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Engine.Entities.Effects;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var suite = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
var effects = typeof(BaseEngine).GetMethod("HandleScreenEffects", instance);
var dispatch = typeof(BaseEngine).GetMethod("DispatchRemainingActors", instance);
var contact = typeof(FlameMammothControl).GetMethod("CombatContact", instance);
while (Console.ReadLine() is string line)
{
    int[] values = line.Split(' ').Select(int.Parse).ToArray();
    int stage = values[0], lethal = values[1], bias = values[2], mode = values[3];
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    FieldInfo Field(string name) => typeof(BaseEngine).GetField(name, instance);
    void Assign(string name, object value) => Field(name).SetValue(engine, value);
    T Read<T>(string name) => (T)Field(name).GetValue(engine);
    typeof(BaseEngine).GetProperty("RNG").SetValue(engine, new RNG(1));
    typeof(BaseEngine).GetProperty("FadingControl", instance).SetValue(engine, new FadingControl());
    var actions = Read<Dictionary<string, PrecacheAction>>("precacheActions");
    foreach (var type in new[] { typeof(Mammoth), typeof(MammothTrunk), typeof(Player), typeof(Boss),
                                typeof(BossHealthHUD), typeof(X1BossSmoke), typeof(SnesObjectPoolController) })
        actions[type.AssemblyQualifiedName] = new PrecacheAction(type) { Called = true };
    var sheets = Read<List<SpriteSheet>>("spriteSheets");
    var sheet = (SpriteSheet)Activator.CreateInstance(suite.GetNestedType("Sheet", BindingFlags.NonPublic));
    Read<Dictionary<string, int>>("spriteSheetsByName")[MammothAtlas.Sheet] = sheets.Count;
    sheets.Add(sheet);
    var body = sheet.AddFrameSquence("Body");
    for (int i = 0; i < 90; i++)
        body.AddFrame(new Box(0, 0, 24, 24), Box.EMPTY_BOX, 1, true);
    var channel = new Mock<SoundChannel>(1f);
    channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
    Assign("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
    Assign("precachedSoundsByName", new Dictionary<string, int> { ["Boss Explosion"] = 0, ["Boss Final Explode"] = 0 });
    Assign("precachedSounds", new List<PrecachedSound> { new("Silence", "fixture") });
    Assign("aliveEntities", Activator.CreateInstance(Field("aliveEntities").FieldType));
    Assign("freezingSpriteExceptions", Activator.CreateInstance(Field("freezingSpriteExceptions").FieldType));
    Assign("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
    engine.PlayerProfile = mode == 4 ? PlayerProfile.X1 : PlayerProfile.X1Strict;
    engine.UseOriginalObjectSlots = engine.UpdatePlayerPhysicsBeforeActors = true;
    Player player = engine.Entities.Create<Player>(new { Origin = new Vector(96, 140), CheckTouchingEntities = false });
    player.CapturePhysics(engine.PlayerProfile.Physics);
    player.Alive = true;
    player.Health = 32;
    Assign("player", engine.Entities.GetReferenceTo(player));
    engine.Camera.NoConstraints = true;
    engine.Camera.Size = new Vector(256, 224);
    engine.Camera.SetOrigin((128, 128), false);
    if (engine.Camera.LeftTop != new Vector(0, 0)) throw new InvalidDataException("Camera");
    void Tick(int t) => typeof(BaseEngine).GetProperty("FrameCounter", instance).SetValue(engine, (long)(t + bias));
    Tick(419);
    player.AlignX1LogicClock(unchecked((byte)419));
    var b = engine.Entities.Create<Mammoth>().Target;
    b.CreateResources();
    b.Fortress = stage == 11;
    b.Origin = new Vector(122, 159);
    b.Direction = Direction.LEFT;
    b.Alive = b.Visible = true;
    b.Health = mode >= 3 ? 1 : 30;
    b.CheckTouchingEntities = false;
    typeof(BaseEngine).GetProperty("Boss", instance).SetValue(engine, b);
    var control = new FlameMammothControl(122, 159, b.Fortress);
    typeof(Mammoth).GetProperty("Control", instance).SetValue(b, control);
    void Set(string name, object value) => typeof(FlameMammothControl).GetProperty(name, instance).SetValue(control, value);
    Set("Phase", MammothPhase.Combat);
    Set("Health", (byte)(mode >= 3 ? 1 : 30));
    Set("TrunkStrength", (byte)1);
    var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15);
    if (!pool.TryReserveUntilDeath(b, out var slot) || slot.Address != 0x0E68)
        throw new InvalidDataException("Body reservation");
    var trunk = MammothTrunk.Attach(b).Target;
    trunk.CreateResources();
    engine.spawnedEntities.Remove(trunk);
    typeof(BaseEngine).GetMethod("CompleteEntitySpawn", instance).Invoke(engine, [trunk]);
    trunk.Follow(1, false);
    Entity[] active = [trunk];
    if (b.ControllerPriority != 0 || trunk.ControllerPriority != 1 ||
        !pool.Pool.TryGetOwnedSlot(trunk.Index, out var initial) || initial.Address != 0x0EA8)
        throw new InvalidDataException("Child order");
    int Slot() => pool.Pool.TryGetOwnedSlot(trunk.Index, out var owned) ? owned.Address : 0;
    // The third cutter is lethal on the attached branch. Compare strict and ordinary physics.
    if (mode >= 3)
    {
        Tick(420);
        object[] hit = [new MammothInput(96, 140, WeaponColumn: 13), new MammothResult()];
        contact.Invoke(control, hit);
        var result = (MammothResult)hit[1];
        if (!result.StartDefeat || result.DetachTrunk || control.TrunkStrength != 1 ||
            control.Health != 0 || result.TrunkAnimation != 21)
            throw new InvalidDataException("Expected the attached defeat path");
        typeof(Sprite).GetMethod("InitializeHealth", instance).Invoke(b, [(FixedSingle)0]);
        b.Visible = !b.UseX1DefeatSequence;
        trunk.Follow(result.TrunkAnimation, false);
        b.Die();
        var gray = new Color(128, 128, 128, 255);
        var think = typeof(Mammoth).GetMethod("OnThink", instance);
        for (int u = 0; u <= (mode == 3 ? 374 : 602); u++)
        {
            Tick(420 + u);
            if (u == 61)
            {
                for (int i = 0; i < 31; i++)
                {
                    var smoke = engine.Entities.Create<X1BossSmoke>().Target;
                    smoke.NativeSlot = i;
                    smoke.Alive = true;
                }
                if (engine.FindFreeX1SmallEffectSlot(31) != null) throw new InvalidDataException("Effect pool");
            }
            if (u > 0) effects.Invoke(engine, null);
            if (u > 60) think.Invoke(b, null);
            bool frozenHere = engine.FreezingSprites;
            if (!frozenHere) trunk.PreThink();
            dispatch.Invoke(engine, [active, frozenHere, frozenHere, false]);
            if (!frozenHere && !trunk.MarkedToRemove) trunk.PostThink();
            var cb = FadingControl.Apply(gray, b.FadingControl);
            var ct = FadingControl.Apply(gray, trunk.FadingControl);
            Console.WriteLine($"{line} {u} {b.UseX1DefeatSequence} {b.ExplodingFrameCounter} {b.Visible} " +
                $"{cb.R} {cb.A} {trunk.CurrentAnimation.CurrentFrame} {trunk.Visible} {ct.R} {ct.A} {trunk.MarkedToRemove} {Slot()}");
        }
        continue;
    }
    // Direct one-step boundary controls use the last measured pre-release velocity.
    if (mode == 2)
    {
        Tick(lethal);
        trunk.Follow(null, true);
        var point = Mammoth.Offset(values[4], values[5] - 880);
        typeof(Sprite).GetMethod("PlaceWithoutCollision", instance).Invoke(trunk, [point]);
        trunk.Velocity = Mammoth.Offset(0, 864);
        trunk.PreThink();
        dispatch.Invoke(engine, [active, false, false, false]);
        if ((trunk.Origin.X.RawValue >> 8) != values[4] || (trunk.Origin.Y.RawValue >> 8) != values[5])
            throw new InvalidDataException("Unexpected final position");
        Console.WriteLine($"{line} {trunk.Visible} {trunk.MarkedToRemove} {Slot()}");
        continue;
    }
    for (int t = 420; t <= 530; t++)
    {
        Tick(t);
        if (player.X1LogicCounter != (byte)t) throw new InvalidDataException("Logical clock");
        if (t > lethal) effects.Invoke(engine, null);
        bool frozen = engine.FreezingSprites;
        int u = t - lethal;
        // Mode 1 isolates the native child cadence. It leaves both host clocks and the child code intact.
        bool scheduled = t > 420 && (u <= 1 || u >= 62);
        if (mode == 0 ? !frozen : scheduled) trunk.PreThink();
        if (mode == 1 && t == 421) trunk.Follow(null, true);
        if (t == 420 || t == lethal)
        {
            byte column = (byte)(t == 420 ? 13 : 27);
            object[] args2 = [new MammothInput(96, 140, WeaponColumn: column), new MammothResult()];
            contact.Invoke(control, args2);
            var step = (MammothResult)args2[1];
            if (step.DetachTrunk != (t == 420) || step.StartDefeat != (t == lethal) ||
                control.TrunkStrength != 0 || control.Health != (t == 420 ? 29 : 0))
                throw new InvalidDataException("Cut or lethal contact");
            typeof(Sprite).GetMethod("InitializeHealth", instance).Invoke(b, [(FixedSingle)(int)control.Health]);
            if (mode == 0 || t != 420) trunk.Follow(step.TrunkAnimation, step.DetachTrunk);
            if (step.StartDefeat) b.Die();
        }
        // Pass the frozen status captured before the contact. The live callback can change it mid-list.
        if (mode == 0)
        {
            dispatch.Invoke(engine, [active, frozen, frozen, false]);
            if (!engine.FreezingSprites && !trunk.MarkedToRemove) trunk.PostThink();
        }
        else
        {
            if (t == 420) continue;
            if (scheduled)
            {
                trunk.DoFrame();
                if (!trunk.MarkedToRemove) trunk.PostThink();
            }
        }
        Console.WriteLine($"{line} {t} {engine.FreezingSprites} {trunk.Origin.Y.RawValue >> 8} " +
                          $"{trunk.Velocity.Y.RawValue >> 8} {trunk.CurrentAnimation.CurrentFrame} {trunk.Visible} " +
                          $"{trunk.MarkedToRemove} {Slot()}");
        if (trunk.MarkedToRemove) break;
    }
}
"""


def reference(path, revision):
    data = source_bytes(path, revision=revision)
    if path.endswith("/Player.cs"):
        logic = data.index(b"    public byte X1LogicCounter")
        capture = data.index(b"    internal void CapturePhysics(")
        return (data[logic:data.index(b"    private PlayerState state =", logic)],
                data[capture:data.index(b"    public Player()", capture)])
    if path.endswith("/Boss.cs"):
        data = data.replace(b"    public virtual bool PausesX3PaletteCycles => false;\n", b"")
    return data


def commands(build, cases):
    for path in SOURCES:
        if reference(path, BUILD) != reference(path, REVISION):
            raise ValueError("Review changes in " + path)
    directory = Path(build).expanduser().resolve(strict=True)
    records = list(documents(directory, SOURCES, revision=BUILD))
    records.extend(" ".join(map(str, case)) for case in cases)
    return run_control(directory, PROGRAM, records, x1_bosses=True, x1_enemies=True, moq=True)
