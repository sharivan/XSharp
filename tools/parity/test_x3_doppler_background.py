"""R47 / B194. Stage 13 secondary scroll, padded map rows and managed scene calls.

Sample a monotone camera path. Follow the native scroll service and map source
reads, with the queue drained between visits. The optional renderer control uses
empty scenes to record destination boxes. No images are created.
"""
from copy import deepcopy
from functools import lru_cache
import json
import os
from pathlib import Path
import unittest
from zipfile import ZipFile

import annotated_routines as asm
from native_probe import Probe
from test_x3_camera_follow import SCROLL, put, words


BUILD = os.environ.get("XSHARP_TEST_X3_DOPPLER_B2_MANAGED")
CAMERAS = tuple((x, 3584) for x in range(256, 1793, 16)) + tuple((1792, y) for y in range(3582, 2559, -2))
GRID = 0x7EEC00
MAPS = 0x7EA600


class SourceReads(Probe):
    record = False

    def byte(self, address):
        value = super().byte(address)
        if self.record and MAPS <= address < GRID and address % 2 == 0:
            self.sources.append((self.trace[-1], address))
        return value


def signed(value):
    return (value + 32768) % 65536 - 32768


def scene(x, y):
    col, row = (x >> 8) & 31, (y >> 8) & 31
    return row if row < 3 and col < 4 else 0


def address(x, y):
    return MAPS + scene(x, y) * 512 + ((y & 240) << 1) + ((x & 240) >> 3)


@lru_cache(maxsize=1)
def loaded():
    p = SourceReads(asm.load_game("X3"), db=6)
    p.put(0x1FAE, 13)
    p.put(0x1FB5, 0)
    p.run(0x00BD0C, limit=400000)
    p.run(0x00E552, limit=10000)
    return p


def samples(p):
    p.put(0x1E98, 1)
    for camera in CAMERAS:
        put(p, SCROLL, camera)
        p.put(0xA6, 0, 2)
        p.sources = []
        p.record = True
        p.run(0x00E0C6, limit=8000)
        p.record = False
        yield camera, tuple(map(signed, words(p, (0xB9, 0xBB))))


def rendered(spans):
    """Project the left screen column through the submitted 256-pixel scenes."""
    rows = [None] * 224
    for span in spans.split():
        code, left, top = map(int, span.split(","))
        for y in range(max(0, top), min(224, top + 256)):
            if rows[y] is not None:
                raise ValueError("Overlapping vertical scene spans")
            rows[y] = (code // 4, -left, y - top)
    return rows


def expected(x, y):
    # Relative to the host's scene grid at WORLD_OFFSET=(0,-1).
    return [(scene(x, at), x & 255, at & 255) for at in range(y + 1, y + 225)]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class DopplerBackground(unittest.TestCase):
    def test_checkpoint_and_signed_strip_sources(self):
        p = deepcopy(loaded())
        self.assertEqual(words(p, SCROLL), (256, 3584))
        self.assertEqual((p.byte(0x1E99), *words(p, (0x1E9D, 0x1EA0, 0x1EA2, 0x1EA4))),
                         (14, 0, 512, (-128) & 65535, (-3072) & 65535))
        self.assertEqual((p.word(0x09C8), p.byte(0x09CA)), (0xC200, 0x14))
        for i in range(1024):
            self.assertEqual(p.byte(GRID + i), scene((i % 32) * 256, (i // 32) * 256))
        for page in range(3):
            ids = [p.word(MAPS + 512 * page + i * 2) for i in range(256)]
            self.assertEqual(len(set(ids)), (1, 45, 118)[page])
            self.assertEqual([v == 0 for v in ids], [True] * 256 if page == 0 else [False] * 192 + [True] * 64)
        horizontal = vertical = 0
        previous = (0, 512)
        for (fx, fy), (x, y) in samples(p):
            self.assertEqual((x, y), (fx // 2 - 128, fy - 3072))
            self.assertEqual(words(p, (0x1E9D, 0x1EA0)), (x, y & 65535))
            self.assertTrue({0x00E1B6, 0x00B889} <= set(p.trace))
            if x != previous[0]:
                horizontal += 1
                self.assertEqual((len(p.sources), p.word(0xA6)), (16, 0x88))
                self.assertEqual(p.sources, [(0x00B9AA, address(x + 256, y + i * 16)) for i in range(16)])
            elif y // 8 != previous[1] // 8:
                vertical += 1
                self.assertEqual((len(p.sources), p.word(0xA6)), (18, 0xA0))
                self.assertEqual(p.sources, [(0x00BAC8, address(x + i * 16, y)) for i in range(18)])
                row = (y & 240) << 2
                self.assertEqual(words(p, (0x7EF001, 0x7EF045, 0x7EF089, 0x7EF095)),
                                 tuple(base + row for base in (0x5C00, 0x5C20, 0x5800, 0x5820)))
            else:
                self.assertEqual((p.sources, p.word(0xA6)), ([], 0))
            previous = x, y
        self.assertEqual((horizontal, vertical), (96, 128))

    @unittest.skipUnless(BUILD, "Requires the private b278f85d XSharp.Tests output directory")
    def test_undriven_background_half_x_and_repeated_zero_scene(self):
        from managed_clock_control import run_control
        with ZipFile(asm.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/13.xlevel") as level:
            point, = json.loads(level.read("checkpoints/checkpoints.json"))
            fg, bg = json.loads(level.read("layouts/layouts.json"))
            entities = json.loads(level.read("entities/entities.json"))
        self.assertEqual([(r["height"], r["width"]) for r in (fg, bg)], [(15, 11), (3, 4)])
        self.assertEqual(point["scroll"], 0)
        self.assertEqual([tuple(int(point[v][axis]) for axis in ("x", "y"))
                          for v in ("camera", "background", "forceBackground")],
                         [(256, 3584), (0, 512), (-128, -3072)])
        self.assertFalse(any(e["ClassName"] in ("env_background_follow", "env_background_scroll") for e in entities))
        directory = Path(BUILD).expanduser().resolve(strict=True)
        results = run_control(directory, PROGRAM, [str(directory)] + [f"{x} {y}" for x, y in CAMERAS])
        discrepancies = omissions = completely_missing = missed_lines = 0
        for record, ((fx, fy), (x, y)) in zip(results, samples(deepcopy(loaded())), strict=True):
            position, default, raw, padded = record.split("|")
            self.assertEqual(tuple(map(int, position.split())), (x, y))
            native = expected(x, y)
            self.assertEqual(rendered(default), expected(x, (fy - 3584) // 2 + 512), (fx, fy))
            discrepancies += rendered(default) != native
            missing = min(224, max(0, -y - 1))
            self.assertEqual(rendered(raw), [None] * missing + native[missing:], (fx, fy))
            self.assertEqual(rendered(padded), native, (fx, fy))
            omissions += missing > 0
            completely_missing += missing == 224
            missed_lines += missing
        self.assertEqual((discrepancies, omissions, completely_missing, missed_lines), (511, 256, 144, 44800))


PROGRAM = r"""
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.World;
using Box = XSharp.Math.Fixed.Geometry.Box;
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var type = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
using var suite = (IDisposable)Activator.CreateInstance(type)!;
var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(suite)!;
type.GetMethod("Set", instance)!.Invoke(suite, new object[] { "mmx", DispatchProxy.Create<IRomLevelRuntime, Level>() });
var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", instance)!.GetValue(engine)!;
actions[typeof(Checkpoint).AssemblyQualifiedName!] = new PrecacheAction(typeof(Checkpoint)) { Called = true };
var checkpoint = engine.Entities.Create<Checkpoint>().Target;
checkpoint.CameraPos = (256, 3584);
checkpoint.BackgroundPos = (0, 512);
checkpoint.ForceBackground = (-128, -3072);
checkpoint.Scroll = 0;
engine.RecordRespawnCheckpoint(checkpoint);
typeof(BaseEngine).GetProperty("CurrentStage")!.SetValue(engine, (ushort)13);
typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(15, 11, 3, 4));
engine.Camera.NoConstraints = true;
engine.Camera.Size = (256, 224);
var colors = type.GetNestedType("AnimationPalette", BindingFlags.NonPublic)!;
using var palette = (Palette)Activator.CreateInstance(colors, instance, null, new object[] { "scene" }, null)!;
using var grid = new SampleLayout(palette);
grid.Fill();
if (engine.CurrentGame != OriginalGame.X3 || BackgroundLayout.FindScroll() != null || Consts.WORLD_OFFSET != (0,-1))
    throw new InvalidOperationException("Unexpected game, background owner or world offset.");
Vector bg = checkpoint.BackgroundPos;
string? line;
while ((line = Console.ReadLine()) != null)
{
    var xy = line.Split(' ').Select(int.Parse).ToArray();
    Vector camera = (xy[0], xy[1]);
    engine.Camera.LeftTop = camera;
    if (engine.Camera.LeftTop != camera) throw new InvalidOperationException("Clipped test camera.");
    bg = BackgroundFollow.Advance(bg, camera, checkpoint.ForceBackground, BackgroundFollowMode.HalfX);
    string Draw(IBackgroundScrollSource? source = null)
    {
        grid.Calls.Clear();
        if (source == null) BackgroundLayout.RenderGrid(grid, 0);
        else BackgroundLayout.RenderGrid(grid, 0, source);
        var spans = new List<string>();
        foreach (var (code, box) in grid.Calls)
        {
            int left = (box.Left - camera.X).Floor(), top = (box.Top - camera.Y).Floor();
            if (left <= 0 && left + 256 > 0 && top < 224 && top + 256 > 0)
                spans.Add($"{code},{left},{top}");
        }
        return string.Join(" ", spans);
    }
    Console.WriteLine($"{bg.X.Floor()} {bg.Y.Floor()}|{Draw()}|{Draw(new Driven(bg))}|" +
        Draw(new Driven(bg, bg.Y < 0 ? 0 : null)));
}
public record Driven(Vector BackgroundCameraPosition, int? RepeatingSceneRow=null) : IBackgroundScrollSource
{
    public bool ControlsBackground => true;
    public bool RepeatHorizontally => false;
}
public class SampleLayout(Palette palette) : Layout(3,4)
{
    public override Palette Palette => palette;
    public override ITexture Tilemap { get; } = DispatchProxy.Create<ITexture, Level>();
    public List<(int,Box)> Calls { get; } = new();
    public void Fill()
    {
        for(int row=0; row<3; row++)
            for(int col=0; col<4; col++) scenes[row,col] = new SampleScene(row*4+col, Calls);
    }
    public override void Render(IRenderTarget target) => throw new NotSupportedException();
}
public class SampleScene(int code,List<(int,Box)> calls) : Scene(code)
{
    protected override void RefreshLayersImpl(int sr, int sc, int er, int ec) => throw new NotSupportedException();
    protected override void TesselateImpl() => throw new NotSupportedException();
    protected internal override void RenderLayer(int layer, ITexture tilemap, Palette palette, FadingControl fadingControl, Box sceneBox) =>
        calls.Add((ID,sceneBox));
}
public class Level : DispatchProxy
{
    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        if (method!.Name == "get_Type") return (byte)OriginalGame.X3;
        if (method.ReturnType == typeof(void) || !method.ReturnType.IsValueType) return null;
        return Activator.CreateInstance(method.ReturnType);
    }
}
"""


if __name__ == "__main__":
    unittest.main()
