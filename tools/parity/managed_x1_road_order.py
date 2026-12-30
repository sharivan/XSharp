"""Device-free X1 Road Attacker imports and actual RenderSprite arguments."""
from hashlib import sha256

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from native_x1_road_pair import REVISION, SOURCE


PATHS = (
    SOURCE,
    'XSharp.Tests/CommonEnemyIntegrationTests.cs',
    'XSharp.Tests/NativeEventActivationTests.cs',
    'XSharp.Tests/StagePaletteRetentionTests.cs',
    'XSharp.Tests/X1IntroImportTests.cs',
    'XSharp.Tests/X1ObjectOrderTests.cs',
    'XSharp.Tests/LevelReaderTests.cs',
    'XSharp/Engine/BaseEngine.cs',
    'XSharp/Engine/SnesColorComposition.cs',
    'XSharp/Engine/Entities/Sprite.cs',
    'XSharp/Engine/Entities/SnesObjectPoolController.cs',
    'XSharpShared/Engine/Parity/SnesObjectSlotPool.cs',
    'XSharp/Engine/Entities/Camera.cs',
    'XSharp/Engine/Graphics/Animation.cs',
    'XSharp/Engine/Entities/Sprite.X1ObjectOrder.cs',
    'XSharp/Engine/Graphics/SpriteSheet.cs',
    'XSharp.Enemies.Common/EnemyDefinition.cs',
    'XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs',
    'XSharp.Enemies.X1/Enemies/Functional/RoadAttacker.cs',
    'XSharp.Enemies.X1/Enemies/Functional/RoadAttacker.Import.cs',
    'XSharp.Enemies.X1/Enemies/Functional/RoadAttackerMotion.cs',
)


def records(build):
    yield from documents(build, PATHS, revision=REVISION)
    for name in (".json", ".animations.json", ".png"):
        content = source_bytes("XSharp.Enemies.X1/Assets/Enemies/RoadAttacker" + name, revision=REVISION)
        yield sha256(content).hexdigest().upper()


def observations(build):
    return run_control(build, PROGRAM, records(build), x1_enemies=True)


PROGRAM = r"""
#nullable disable
using System.Collections;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Matrix = XSharp.Math.Geometry.Matrix;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
var prepare = suite.GetMethod("PrepareStoppedRoadAttacker", instance);
var importer = suite.GetMethod("SpawnImportedActor", instance);
var ordered = suite.GetMethod("ObjectsBackToFront", hidden);
var graphicsType = suite.GetNestedType("StageGraphics", BindingFlags.NonPublic);
foreach (string name in new[] { ".json", ".animations.json", ".png" })
{
    string expected = Console.ReadLine();
    using var stream = typeof(RoadAttacker).Assembly.GetManifestResourceStream(
        "XSharp.Enemies.X1.Assets.Enemies.RoadAttacker" + name);
    if (stream == null || Convert.ToHexString(SHA256.HashData(stream)) != expected)
        throw new InvalidDataException($"Unexpected Road Attacker resource {name}");
}
foreach (int selector in new[] { 10, 128, 255, 0, 2, 4, 6, 8 })
    Console.WriteLine($"QUEUE {selector} {Sprite.ObjectDrawGroup((byte)selector)}");
foreach (bool right in new[] { true, false })
foreach (int pairs in new[] { 1, 2 })
foreach (bool front in new[] { false, true })
foreach (bool split in new[] { false, true })
{
    if ((pairs == 1 && front) || (split && !front)) continue;
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    using var graphics = (IDisposable)Activator.CreateInstance(graphicsType, instance, null, [engine], null);
    object[] args0 = [null];
    var slots = (SnesObjectPoolController)prepare.Invoke(fixture, args0);
    var ram = (byte[])args0[0];
    var spawn = importer.CreateDelegate<Action<Entity>>(fixture);
    var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", instance).GetValue(engine);
    var byName = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", instance).GetValue(engine);
    // The fixture seeds a sheet with null textures. Allocate distinct
    // blank handles so a submitted texture identifies a unique pose.
    var sheet = new BoundsSheet(engine);
    EnemyDefinition.AddSequences(sheet, RoadAttacker.Data);
    sheets[byName[RoadAttacker.Data.Key]] = sheet;
    var sequence = sheet.GetFrameSequence("Original");
    var lookup = new Dictionary<ITexture, int>();
    for (int frame = 0; frame < sequence.Count; frame++)
        lookup.Add(sequence[frame].Texture, frame);
    var player = engine.Player;
    engine.StageSize = (256, 224);
    engine.DrawScale = 1;
    engine.Camera.SetOrigin((128, 128), false);
    if (engine.Camera.Left.Floor() != 0 || engine.Camera.Top.Floor() != 0 ||
       engine.Camera.Width.Floor() != 256 || engine.Camera.Height.Floor() != 224)
        throw new InvalidDataException("Unexpected camera");
    // The player marks the position of an incumbent on this layer.
    // Keep it hidden so only the imported pair reaches RenderSprite.
    player.Visible = false;
    engine.UpdateSpriteLayer(player, player.Layer);
    if (engine.CurrentGame != XSharp.Engine.Content.OriginalGame.X1) throw new InvalidDataException("Expected X1");
    Console.WriteLine($"BEGIN {right} {pairs} {front} {split} {player.Layer} {player.Priority}");
    // The second car faces the other way, 16 pixels to the right.
    // Preserve reciprocal links and current and previous positions.
    foreach (int at in new[] { 0xee8, 0xf28 })
    {
        if (!right) ram[at + 0x11] ^= 64;
        if (pairs == 2)
        {
            ram.AsSpan(at, 64).CopyTo(ram.AsSpan(at + 128));
            ram[at + 128 + 0x11] ^= 64;
            foreach (int offset in new[] { 5, 0x22 }) ram[at + 128 + offset] += 16;
        }
    }
    if (pairs == 2)
    {
        ram[0xf68 + 0x33] = 0xa8;
        ram[0xf68 + 0x34] = 0x0f;
        ram[0xfa8 + 0x33] = 0x68;
        ram[0xfa8 + 0x34] = 0x0f;
        int entry = front ? 0xee8 : 0xf68;
        ram[entry + 0x12] = 2;
        ram[entry + 64 + 0x12] = 0;
    }
    // Admit the older high pair first, then restore the low one.
    // This changes creation order while retaining the final slot data.
    if (split)
    {
        ram[0xee8] = ram[0xf28] = 0;
        if (!RoadAttacker.TryImportPair(engine, slots, ram, spawn))
            throw new InvalidDataException("High import failed");
        ram[0xee8] = ram[0xf28] = 1;
    }
    if (!RoadAttacker.TryImportPair(engine, slots, ram, spawn))
        throw new InvalidDataException("Import failed");
    var actors = engine.Entities.OfType<Sprite>().Where(s => s is RoadAttacker or RoadAttackerBody)
        .OrderBy(s => s.Index).ToArray();
    if (actors.Length != pairs * 2) throw new InvalidDataException("Missing pair");
    int Slot(Sprite actor) => actor == player ? 0xba8 :
        slots.Pool.TryGetOwnedSlot(actor.Index, out var slot) ? slot.Address : -1;
    var callOrder = (List<Sprite>)ordered.Invoke(null, [new Sprite[] { player }.Concat(actors).ToArray()]);
    Console.WriteLine($"HELPER {string.Join(' ', callOrder.Select(Slot))}");
    var mockType = engine.GetType().GetInterfaces().Single(i => i.IsGenericType && i.Name == "IMocked`1");
    var mock = mockType.GetProperty("Mock").GetValue(engine);
    var calls = (IEnumerable)mock.GetType().GetProperty("Invocations").GetValue(mock);
    var api = calls.GetType().GetInterfaces().Single(t => t.Name == "IInvocationList");
    var clear = api.GetMethod("Clear");
    var invoke = api.Assembly.GetType("Moq.IInvocation");
    var method = invoke.GetProperty("Method");
    var arguments = invoke.GetProperty("Arguments");
    for (int t = 0; t <= 4; t++)
    {
        if (t > 0) foreach (var actor in actors.OrderBy(Slot))
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
        foreach (var actor in actors)
            Console.WriteLine($"STATUS {t} {Slot(actor)} {actor.Layer} {actor.Priority} {actor.ObjectPlane} " +
                $"{actor.ReleasedQueue?.ToString() ?? "none"} {actor.OriginalObjectPriority?.ToString() ?? "none"} " +
                $"{actor.CurrentAnimation.CurrentFrame} {actor.Origin.X.Floor()} {actor.Origin.Y.Floor()} " +
                $"{actor.Direction} {actor.Visible} {actor.OriginalObjectPalette}");
        foreach (int plane in actors.Select(s => s.ObjectPlane).Distinct().Order())
        {
            clear.Invoke(calls, null);
            engine.DrawWorldActors(plane);
            foreach (var call in calls)
            {
                if (((MethodInfo)method.GetValue(call)).Name != "RenderSprite") continue;
                var values = (IReadOnlyList<object>)arguments.GetValue(call);
                var texture = (ITexture)values[0];
                var box = (Box)values[3];
                var transform = (Matrix)values[4];
                if (transform.M22 != 1 || transform.M42 != 0 ||
                    (int)values[5] != 1 || (int)values[6] != 1)
                    throw new InvalidDataException("Unexpected scale or repetition");
                int screenX = box.Left.Floor() - engine.Camera.Left.Floor();
                int screenY = box.Top.Floor() - engine.Camera.Top.Floor();
                Console.WriteLine($"DRAW {t} {plane} {lookup[texture]} {screenX} {screenY} " +
                    $"{box.Width.Floor()} {box.Height.Floor()} {transform.M11} {transform.M41}");
            }
        }
    }
}
sealed class BoundsSheet(BaseEngine engine) : SpriteSheet
{
    public override Frame AddFrame(Box box, Box hitbox)
    {
        var texture = engine.CreateEmptyTexture((int)box.Width, (int)box.Height);
        var frame = CreateFrame(frames.Count, box-box.Origin, hitbox, texture, true);
        frames.Add(frame);
        return frame;
    }
}
"""
