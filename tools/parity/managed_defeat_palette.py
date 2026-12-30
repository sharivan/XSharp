"""B52. Screenless WorldSpritePalette samples for X2 and X3 defeat effects.

Use private, trusted .NET 9 binaries and the pinned local source images.
Palette words are exchanged in memory only. Do not write the returned rows
to a report or to a committed fixture.
"""
from dataclasses import dataclass, field
from pathlib import Path


GAMES = {"CapSigma": "X3", "KaiserSigma": "X3", "FlameStag": "X2", "WireSponge": "X2"}


@dataclass(frozen=True)
class PaletteSample:
    tick: int
    active: bool
    scene: int
    words: tuple[int, ...] = field(repr=False)


def read_palettes(directory, cases, *, images=None):
    """Return one sample per (boss name, ExplodingFrameCounter, Exploding) tuple.

    'scene' is the BGR555 result for black BG entry 1. 'words' gives the
    16 BGR555 indices selected for both smoke and explosion, with clear
    entry 0. 'active' means the alternate palette object was selected.
    The caller supplies the boss state and visits, without simulating the
    earlier fight. Optional images maps X2/X3 to already loaded ROMs.
    """
    import annotated_routines as asm
    from managed_clock_control import run_control
    from native_defeat_ink import ROWS

    cases = list(cases)
    if not cases:
        return []
    games = sorted({GAMES[name] for name, _, _ in cases})
    records = [str(Path(directory).expanduser().resolve(strict=True)), str(len(games))]
    for game in games:
        image = asm.load_game(game) if images is None else images[game]
        start, _ = ROWS[game]
        words = [int.from_bytes(asm.read(image, start + i * 2, 2), "little") for i in range(1, 16)]
        records.append(" ".join([game, *map(str, words)]))
    records.extend(f"{name} {visit} {int(exploding)}" for name, visit, exploding in cases)
    output = run_control(directory, PROGRAM, records)
    samples = {}
    for line in output:
        index, tick, active, scene, *words = map(int, line.split())
        if index in samples or not 0 <= index < len(cases) or len(words) != 16 or active not in (0, 1):
            raise ValueError("Unexpected defeat palette control response")
        samples[index] = PaletteSample(tick, bool(active), scene, tuple(words))
    if len(samples) != len(cases):
        raise ValueError("Missing defeat palette sample")
    return [samples[i] for i in range(len(cases))]


PROGRAM = r"""
using System.Reflection;
using System.Runtime.Loader;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Enemies.Bosses.Sigma;
using XSharp.Engine.Graphics;
using XSharp.Graphics;

string directory = Console.ReadLine()!;
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string path = Path.Combine(directory, name.Name + ".dll");
    return File.Exists(path) ? context.LoadFromAssemblyPath(path) : null;
};
var tests = Assembly.LoadFile(Path.Combine(directory, "XSharp.Tests.dll"));
var host = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
var colors = host.GetNestedType("AnimationPalette", BindingFlags.NonPublic)!;
const BindingFlags instance = BindingFlags.Instance | BindingFlags.NonPublic;
Palette Source(string name) =>
    (Palette)Activator.CreateInstance(colors, instance, null, new object[] { name }, null)!;
int Word(Color c) => (c.R >> 3) | ((c.G >> 3) << 5) | ((c.B >> 3) << 10);
var ordinary = new Dictionary<string, Color[]>();
for (int i = int.Parse(Console.ReadLine()!); i > 0; i--)
{
    var parts = Console.ReadLine()!.Split(' ');
    var palette = new Color[16];
    palette[0] = Color.Transparent;
    for (int j = 1; j < 16; j++)
    {
        int word = int.Parse(parts[j]);
        palette[j] = new Color((word & 31) << 3, (word >> 5 & 31) << 3, (word >> 10 & 31) << 3, 255);
    }
    ordinary.Add(parts[0], palette);
}
var inputs = new List<(int Id, string Name, int Visit, bool Exploding)>();
string? line;
while ((line = Console.ReadLine()) != null)
{
    string[] parts = line.Split(' ');
    inputs.Add((inputs.Count, parts[0], int.Parse(parts[1]), parts[2] == "1"));
}
foreach (var group in inputs.GroupBy(x => x.Name))
{
    using var suite = (IDisposable)Activator.CreateInstance(host)!;
    var engine = (BaseEngine)host.GetField("engine", instance)!.GetValue(suite)!;
    object? Call(string method, params object[] args) => host.GetMethod(method, instance)!.Invoke(suite, args);
    var type = group.Key switch
    {
        "CapSigma" => typeof(CapSigma),
        "KaiserSigma" => typeof(KaiserSigma),
        _ => Assembly.Load("XSharp.Bosses.X2").GetType("XSharp.Bosses.X2." + group.Key, true)!
    };
    var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
        .GetField("precacheActions", instance)!.GetValue(engine)!;
    foreach (var entry in new[] { type, typeof(BossHealthHUD) })
        actions[entry.AssemblyQualifiedName!] = new PrecacheAction(entry) { Called = true };
    var boss = (Boss)engine.Entities.Create(type, null!).Target;
    Call("Set", "boss", engine.Entities.GetReferenceTo<Boss>(boss.Index));
    boss.Alive = true;
    using var scene = Source("scene");
    using var common = Source("effect");
    scene.SetColors(0, Enumerable.Repeat(new Color(0, 0, 0, 255), 128).ToArray());
    var source = ordinary[boss.UsesX3Defeat ? "X3" : "X2"];
    common.SetColors(0, source);
    engine.ForegroundPalette = engine.BackgroundPalette = scene;
    var burst = new BossDefeatExplosion { Palette = common };
    var smoke = new BossDefeatSmoke { Palette = common };
    if (engine.Boss != boss || burst.OriginalObjectPalette != 2 || smoke.OriginalObjectPalette != 2)
        throw new InvalidOperationException("Missing palette owner or bank");
    void Verify()
    {
        foreach (var c in group)
        {
            typeof(Boss).GetProperty(nameof(Boss.Exploding))!.SetValue(boss, c.Exploding);
            typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, c.Visit);
            // Each request is an independent render sample. Clear transient
            // outputs before evaluating this frame's lighting.
            typeof(BaseEngine).GetProperty("RenderForegroundPalette", instance)!.SetValue(engine, null);
            typeof(BaseEngine).GetProperty("RenderBackgroundPalette", instance)!.SetValue(engine, null);
            typeof(BaseEngine).GetMethod("BeginHighwayLighting", instance)!.Invoke(engine, null);
            var selected = engine.WorldSpritePalette(burst);
            if (engine.WorldSpritePalette(smoke) != selected || selected.GetColor(0) != Color.Transparent)
                throw new InvalidOperationException("Unexpected defeat bank selection");
            int tile = Word((engine.RenderForegroundPalette ?? scene).GetColor(1));
            int[] words = Enumerable.Range(0, 16).Select(i => Word(selected.GetColor(i))).ToArray();
            if (Enumerable.Range(0, 16).Any(i => source[i] != common.GetColor(i)))
                throw new InvalidOperationException("Base palette was modified");
            Console.WriteLine($"{c.Id} {boss.DefeatPaletteTick} {(selected == common ? 0 : 1)} {tile} " +
                string.Join(" ", words));
        }
    }
    Call("WithX3DefeatLighting", (Action)Verify);
}
"""
