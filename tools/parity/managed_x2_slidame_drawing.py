"""B37. Device-free actor-layer comparison for the pinned Slidame packages."""

from hashlib import sha256

from annotated_routines import ROOT, read
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from test_x2_slidame_managed import SOURCES
from test_x2_slidame_submissions import frame, parts


def resource_hash(name, *, revision=None):
    entry = f'"{name}" ? "'
    text = source_bytes("build/StageEffectResources.targets", revision=revision).decode("utf-8-sig")
    rows = [line.split(entry)[1].split('"')[0] for line in text.splitlines() if entry in line]
    if len(rows) != 1 or len(rows[0]) != 64:
        raise ValueError("Expected a single pinned stage resource")
    return rows[0]


def records(build, image, offsets, trials, *, revision=None):
    for level in ("00", "09"):
        path = f"XSharp.LevelSandbox/Assets/Levels/X2/{level}.xlevel"
        if (ROOT / path).read_bytes() != source_bytes(path, revision=revision):
            raise ValueError("Wrong stage package " + level)
    yield from documents(build, (*SOURCES,
        "XSharp.Tests/X2RoomGraphicsTests.cs",
        "XSharp.Tests/StagePaletteRetentionTests.cs",
        "XSharp.Tests/LevelReaderTests.cs",
        "XSharp.Tests/X2SlidamePresentationTests.cs",
        "XSharp.Enemies.X2/Enemies/Functional/SlidameArt.cs",
        "XSharp.Enemies.Common/EnemyDefinition.cs",
        "XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs",
        "XSharp/Engine/Entities/EntitySet.cs",
        "XSharp/Engine/Entities/SnesObjectPoolController.cs",
        "XSharp/Engine/IO/SpriteLayers.cs",
        "XSharp/Engine/FrameAdmission.cs",
        "XSharp/Engine/X1TransferTiming.cs",
        "XSharp/Engine/Stages/Stage.cs",
        "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
        "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
        "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
        "XSharp.Enemies.Common/ContentEnemy.cs",
        "XSharp/Engine/SnesColorComposition.cs",
        "XSharp/Engine/CentipedeAlarmColor.cs",
        "XSharp/Engine/MorphMothBeamColor.cs",
        "XSharp/Engine/X3StageFlash.cs",
        "XSharp/Engine/Graphics/SpriteSheet.cs",
        "XSharp/Engine/Graphics/Animation.cs",
        "XSharp/Engine/Graphics/Palette.cs",
        "XSharp/Engine/HighwayLighting.cs",
        "XSharp/Engine/HUDLayouts.cs",
        "XSharp/Engine/NativeObjectArt.cs",
        "XSharp/Engine/NativeObjectBank.cs",
        "XSharp/Engine/AssetPackages.cs",
        "XSharp/Engine/Stages/StageEntityBindings.cs",
        "XSharpShared/Math/Geometry/Matrix.cs",
    ), revision=revision)
    yield str(ROOT)
    yield " ".join(map(str, offsets))
    yield " ".join(map(str, trials))
    for name, group, count in (("SlidamePalette", 0, 0), ("SlidameIntro", 4, 3), ("SlidameFortress", 0x95, 16)):
        yield resource_hash(name, revision=revision)
        if group:
            directory = sha256()
            for pose in range(count):
                origin = frame(image, group, pose)
                entries = list(parts("X2", image, origin))
                directory.update(read(image, origin, 1 + 4 * len(entries)))
            yield directory.hexdigest().upper()
    for name in ("Slidame.json", "Slidame.animations.json", "Slidame.exit.json"):
        metadata = source_bytes("XSharp.Enemies.X2/Assets/Enemies/" + name, revision=revision)
        yield sha256(metadata).hexdigest().upper()


PROGRAM = r"""
#nullable disable
using System.Collections;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X2;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", Console.ReadLine() + Path.DirectorySeparatorChar);
var offsets = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
var trials = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
var open = suite.GetMethod("LoadSlidamePlacement", instance);
var prepare = suite.GetMethod("PrepareRoomGraphics", instance);
var tick = suite.GetMethod("SetSlidameFrame", instance);
var finish = suite.GetMethod("FinishRemoval", instance);
var spawn = suite.GetMethod("FinishSpawn", instance);
var advance = typeof(OriginalAnimatedEnemy).GetMethod("AdvanceOriginalAnimation", instance);
var resources = new[] { "SlidamePalette", "SlidameIntro", "SlidameFortress" };
var paletteNames = new[] { "X2.Slidame", "X2.SlidameIntro", "X2.SlidameFortress" };
foreach (string name in resources)
{
    string expected = Console.ReadLine();
    int tiles = name == "SlidameIntro" ? 30 : name == "SlidameFortress" ? 22 : 0;
    string directoryHash = tiles == 0 ? null : Console.ReadLine();
    foreach (var source in new[] { tests, typeof(Slidame).Assembly })
    {
        using var stream = source.GetManifestResourceStream($"Objects/X2/{name}.bin");
        if (stream == null || Convert.ToHexString(SHA256.HashData(stream)) != expected)
            throw new InvalidDataException($"Unexpected resource {name} in {source.GetName().Name}");
        if (tiles > 0)
        {
            // Skip the color row and transfer. Compare the ordered
            // assembly metadata including every component and flag.
            stream.Position = 32 + 32 * tiles;
            if (Convert.ToHexString(SHA256.HashData(stream)) != directoryHash)
                throw new InvalidDataException($"Changed assembly directory in {name}");
        }
    }
}
foreach (string name in new[] { "Slidame.json", "Slidame.animations.json", "Slidame.exit.json" })
{
    string expected = Console.ReadLine();
    using var stream = typeof(Slidame).Assembly.GetManifestResourceStream("XSharp.Enemies.X2.Assets.Enemies." + name);
    if (stream == null || Convert.ToHexString(SHA256.HashData(stream)) != expected)
        throw new InvalidDataException($"Unexpected actor metadata {name}");
}
const int Immediate = 1, Tick = 2, Wait = 4, Combined = Immediate | Tick | Wait;
const int DefaultPools = 8;
foreach (int mask in trials)
foreach (bool mounted in new[] { false, true })
foreach (int offset in offsets)
foreach (var (index, anchor, rise, first) in new[] {
    (56, 410, 105, 51), (55, 3338, 154, 51), (40, 2466, 175, 115),
    (21, 1442, 175, 51), (82, 258, 212, 51) })
{
    if (offset == 448 && index != 82) continue;
    if (mask != 0 && mask != DefaultPools && (mounted || offset != -64 || mask != Combined && index != 56))
        continue;
    var started = new HashSet<SlidameTrail>();
    Console.WriteLine($"BEGIN {mounted} {index} {offset} {mask}");
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    using var graphics = (IDisposable)prepare.Invoke(fixture, [mounted]);
    var key = Slidame.Data.Key;
    var fragments = new[] { "X2.SlidameIntro", "X2.SlidameFortress" };
    // The device-free input probe replaces the sheet dictionaries when
    // LoadSlidamePlacement prepares its player. Keep the two precached
    // front banks and put them back before the first controller visit.
    typeof(SlidameArt).GetMethod("Precache", hidden).Invoke(null, null);
    for (int i = 0; i < resources.Length; i++)
    {
        string path = $"Objects/X2/{resources[i]}.bin";
        if (engine.AssetExistsForPrecache(path) != mounted)
            throw new InvalidDataException($"Unexpected asset route {path}");
        using var stream = mounted
            ? engine.OpenAssetForPrecache(path)
            : typeof(Slidame).Assembly.GetManifestResourceStream(path);
        using var reader = new BinaryReader(stream);
        var expected = NativeObjectArt.ReadColors(reader);
        var palette = engine.GetPaletteByName(paletteNames[i]);
        if (palette == null || palette.Count != 16) throw new InvalidDataException("Missing palette");
        for (int j = 0; j < 16; j++)
        {
            int alphaMask = j == 0 ? 0xFFFFFF : -1;
            if (palette.GetColor(j).ToBgra() != (expected[j] & alphaMask))
                throw new InvalidDataException($"Changed color {resources[i]} {j}");
        }
        stream.Position = 0;
        Console.WriteLine($"ROW {i} {Convert.ToHexString(SHA256.HashData(reader.ReadBytes(32)))}");
    }
    var fronts = fragments.Select(engine.GetSpriteSheetByName).ToArray();
    var setup = (System.Runtime.CompilerServices.ITuple)open.Invoke(fixture, [index]);
    var body = (Sprite)setup[0];
    var player = (Player)setup[1];
    // PrepareX2EncounterPlayer opts into the original slot limits.
    // The two encounter pools must capture the intended policy at creation.
    bool bounded = mask != DefaultPools;
    var pools = engine.Entities.OfType<SnesObjectPoolController>()
        .Where(p => p.StartAddress is 0x1818 or 0x1518);
    if (pools.Any()) throw new InvalidDataException("Encounter pools already exist");
    engine.UseOriginalObjectSlots = bounded;
    var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", instance).GetValue(engine);
    var byName = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", instance).GetValue(engine);
    for (int i = 0; i < fragments.Length; i++)
    {
        byName.Add(fragments[i], sheets.Count);
        sheets.Add(fronts[i]);
    }
    // The fixture body has geometry but no texture handles. Bind the
    // same EnemyDefinition sequences to empty regions of their real size.
    var sheet = new BoundsSheet(engine);
    EnemyDefinition.AddSequences(sheet, Slidame.Data);
    sheets[byName[key]] = sheet;
    typeof(Sprite).GetProperty(nameof(Sprite.SpriteSheetName), instance).SetValue(body, key);
    foreach (var animation in body.Animations) animation.OnDeviceReset();
    if (body.PaletteName != paletteNames[0]) throw new InvalidDataException("Missing body palette");
    // The input fixture calls NotifySpawn and PostSpawn itself and
    // omits render enrollment. The body is the sole initial sprite.
    // Resolve the package layer and attach it once without replaying
    // either callback. Later births use the production enrollment path.
    body.ResolveSpawnLayer(engine.CurrentLevelPackage.ActorLayer);
    if (engine.GetSprites(body.Layer).Count != 0) throw new InvalidDataException("Unexpected initial render list");
    ((ISet<Entity>)engine.AliveEntities).Add(body);
    engine.UpdateSpriteLayer(body, body.Layer);
    var spawned = (ISet<Entity>)typeof(BaseEngine).GetField("spawnedEntities", instance).GetValue(engine);
    var removed = (ISet<Entity>)typeof(BaseEngine).GetField("removedEntities", instance).GetValue(engine);
    spawned.Remove(body);
    spawned.Remove(player);
    player.Visible = false;
    engine.StageSize = (256, 224);
    engine.DrawScale = 1;
    var marker = body.PixelOrigin;
    var visible = typeof(BaseEngine).GetMethod("GameplayLayerVisible", instance);
    var drawSprites = typeof(BaseEngine).GetField("drawSprites", instance);
    var mockType = engine.GetType().GetInterfaces().Single(i => i.IsGenericType && i.Name == "IMocked`1");
    var mock = mockType.GetProperty("Mock").GetValue(engine);
    var calls = (IEnumerable)mock.GetType().GetProperty("Invocations").GetValue(mock);
    var api = calls.GetType().GetInterfaces().Single(t => t.Name == "IInvocationList");
    var clear = api.GetMethod("Clear");
    var invoke = api.Assembly.GetType("Moq.IInvocation");
    var method = invoke.GetProperty("Method");
    var arguments = invoke.GetProperty("Arguments");
    var lookup = new Dictionary<ITexture, (string Name, int Pose)>();
    foreach (var name in new[] { key, "X2.SlidameIntro", "X2.SlidameFortress" })
    {
        var current = engine.GetSpriteSheetByName(name);
        var sequence = current.GetFrameSequence("Original");
        for (int frame = 0; frame < sequence.Count; frame++)
        {
            var item = sequence[frame];
            if (item.Texture == null) throw new InvalidDataException($"Missing texture {name} {frame}");
            lookup.Add(item.Texture, (name, frame));
        }
    }
    for (int t = 0; t <= rise + 215; ++t)
    {
        int y = System.Math.Max(anchor,marker.Y.Floor() - (t * 672 + 255) / 256);
        int age = t - rise;
        if (age > 202 && offset != -64) break;
        bool sample = offset == -64 || age is 75 or 113 or 201 or 202 || index == 21 && age is 169 or 170;
        engine.Camera.LeftTop = (marker.X.Floor() - 128, y + (sample ? offset : -64));
        tick.Invoke(fixture, [first+t]);
        engine.BeginEntityUpdateFrame();
        engine.HoldPlayerForCurrentUpdate();
        engine.CompleteGameplaySpawns();
        foreach (var entity in engine.AliveEntities)
            if (engine.CanUpdateGameplayEntity(entity) && entity != engine.Camera)
                entity.PreThink();
        engine.AdvanceEntityControllers(false);
        if (age == 75 && (pools.Count() != 2 || pools.Any(p => p.Pool.UsesNativeSlots != bounded)))
            throw new InvalidDataException("Unexpected field or joint pool policy");
        foreach (var dead in removed.ToArray())
            finish.Invoke(fixture, [dead]);
        removed.Clear();
        foreach (var entity in engine.AliveEntities.Where(e => !e.UpdateAfterCamera && e != engine.Camera).ToArray())
            if (!entity.MarkedToRemove)
                engine.CompleteEntityPostThink(entity);
        // Controlled alternatives run in independent fixtures. Only
        // these encounter-specific comparisons touch actor state.
        var moving = new List<(SlidameTrail Joint, Vector Origin)>();
        if ((mask & Wait) != 0 && age >= 75)
            foreach (var trail in engine.AliveEntities.OfType<SlidameTrail>())
                if (!trail.MarkedToRemove && trail.Owner.Target.Returning &&
                    trail.Owner.Target.Generation == trail.Generation && started.Add(trail))
                    moving.Add((trail, trail.Origin));
        engine.AdvanceAfterCameraControllers(false);
        if ((mask & Immediate) != 0)
        {
            // Same admission and PreThink as InitializeLateSpawns,
            // limited to the two small-slot types born in this order.
            foreach (var born in spawned.Where(e => e is SlidameAttachment or SlidameTrail).ToArray())
            {
                if (!born.UpdateAfterCamera || born.MarkedToRemove || !spawned.Remove(born))
                    throw new InvalidOperationException("Unexpected pending small slot");
                spawn.Invoke(fixture, [born]);
                born.PreThink();
            }
        }
        if ((mask & Tick) != 0 && age == 74)
        {
            int joints = 0;
            foreach (var trail in engine.AliveEntities.OfType<SlidameTrail>())
            {
                if (!trail.Owner.Target.Returning) throw new InvalidOperationException("Expected return transition");
                advance.Invoke(trail, null);
                joints++;
            }
            if (joints != 18) throw new InvalidOperationException("Missing return joint");
        }
        foreach (var (joint, old) in moving)
        {
            var dx = (joint.Origin.X - old.X).RawValue;
            if (dx != FixedSingle.FromSubpixels((short)(joint.Owner.Target.Right ? -128 : 128)).RawValue)
                throw new InvalidOperationException($"Unexpected first movement {age} {joint.Generation} {dx}");
            joint.Origin = old;
        }
        if ((mask & Wait) != 0 && age == 206 && started.Count != 18)
            throw new InvalidOperationException($"Unexpected moving joints {started.Count}");
        foreach (var entity in engine.AliveEntities.Where(e => e.UpdateAfterCamera && e != engine.Camera).ToArray())
            if (!entity.MarkedToRemove)
                engine.CompleteEntityPostThink(entity);
        if (offset == -64 && age is 74 or 75 or 76 or 77)
        {
            foreach (var item in engine.Entities.OfType<SlidameTrail>().Where(t => t.Alive &&
                !t.MarkedToRemove && t.Owner.Target.Generation == t.Generation))
                Console.WriteLine($"MOV {index} {age} {item.Generation} {item.Owner.Target.Right} " +
                    $"{item.Origin.X.RawValue - marker.X.RawValue} {item.CurrentAnimation?.CurrentFrame}");
        }
        if (sample)
        {
            if (engine.Editing || !(bool)drawSprites.GetValue(engine)
                || !(bool)visible.Invoke(engine, ["actors"])
                || engine.ConfigureX2WorldColor() || engine.ConfigureX3StageFlash())
                throw new InvalidDataException("Unexpected actor pass");
            var selected = engine.Entities.OfType<Sprite>().Where(s =>
                s.GetType().Name.StartsWith("Slidame") && s.Alive && !s.MarkedToRemove).ToArray();
            var planes = selected.Select(s => s.ObjectPlane).Distinct().Order().ToArray();
            Console.WriteLine($"VISIT {mounted} {index} {t} {offset} " +
                $"{engine.Camera.Left.Floor()} {engine.Camera.Top.Floor()}");
            foreach (var plane in planes)
            {
                clear.Invoke(calls, null);
                engine.DrawWorldActors(plane);
                foreach (var call in calls)
                {
                    var m = (MethodInfo)method.GetValue(call);
                    if (m.Name != "RenderSprite") continue;
                    var values = (IReadOnlyList<object>)arguments.GetValue(call);
                    var texture = (ITexture)values[0];
                    var palette = (Palette)values[1];
                    var box = (Box)values[3];
                    var transform = (Matrix)values[4];
                    var (name, pose) = lookup[texture];
                    if (transform.M11 is not (1 or -1) || transform.M22 != 1 || transform.M42 != 0 ||
                        (int)values[5] != 1 || (int)values[6] != 1)
                        throw new InvalidDataException("Unexpected Slidame transform");
                    string expected = name == key ? paletteNames[0] : name;
                    if (palette == null || !ReferenceEquals(palette, engine.GetPaletteByName(expected)))
                        throw new InvalidDataException($"Unexpected draw palette for {name} {pose}");
                    if (name != key)
                    {
                        var current = engine.GetSpriteSheetByName(name);
                        var set = current.GetType().GetProperty("OpaqueFrames", instance);
                        var opaque = (HashSet<ITexture>)set.GetValue(current);
                        if (!opaque.Contains(texture)) throw new InvalidDataException("Empty indexed front");
                    }
                    int screenX = box.Left.Floor() - engine.Camera.Left.Floor();
                    int screenY = box.Top.Floor() - engine.Camera.Top.Floor();
                    Console.WriteLine($"DRAW {plane} {name} {pose} {palette.Name} {screenX} {screenY} " +
                        $"{box.Width.Floor()} {box.Height.Floor()} {transform.M11} {transform.M41}");
                }
            }
        }
    }
}
sealed class BoundsSheet(BaseEngine engine) : SpriteSheet
{
    public override Frame AddFrame(Box box, Box hitbox)
    {
        var texture = engine.CreateEmptyTexture((int)box.Width, (int)box.Height);
        var frame = CreateFrame(frames.Count, box - box.Origin, hitbox, texture, true);
        frames.Add(frame);
        return frame;
    }
}
"""


def draw(build, image, *, revision=None):
    # Separate runs bound the lifetime of the memory-device fixtures.
    # Each invocation authenticates the same inputs before dispatch.
    lower = (64, 208, 320, 448)
    for offsets, trials in (((-64,), (0, 8, 1, 2, 4, 7)), (lower, (0,)), (lower, (8,))):
        lines = records(build, image, offsets, trials, revision=revision)
        yield from run_control(build, PROGRAM, lines, x2_enemies=True)
