"""R48. Compare the live X3 encounter class and its two indexed color paths."""
import argparse
from dataclasses import dataclass
from pathlib import Path

import annotated_routines as asm
from linux_movie_audit import require
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from managed_x3_kaiser_clock import TARGET, REVISION
from native_defeat_ink import ROWS

SOURCES = (
    "XSharp.Bosses.X3/Controllers/DopplerSigmaOpening.cs",
    "XSharp.Bosses.X3/DopplerSigma.cs",
    "XSharp.Bosses.X3/DopplerSigmaDefeat.cs",
    "XSharp.Bosses.X3/DopplerSigmaHull.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.X3Defeat.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.DefeatEffects.cs",
    "XSharp/Engine/Graphics/X2DefeatPalette.cs",
    "XSharp/Engine/Graphics/Animation.cs",
    "XSharp/Engine/NativeObjectBank.cs",
    "XSharp/Engine/HighwayLighting.cs",
    "XSharp/Engine/Entities/Effects/BossDefeatExplosion.cs",
    "XSharp/Engine/Entities/Effects/BossDefeatSmoke.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharpShared/Graphics/Color.cs",
    "XSharp.Tests/PaletteAnimationEntityTests.cs",
    "XSharp.Tests/X3BossDefeatTests.cs",
)
BOSS = "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs"
HOST = "XSharp.Tests/CommonEnemyIntegrationTests.cs"
USING = r"""
using Moq;
using XSharp.Engine.Collision;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
"""
PROGRAM = r"""
var host = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
var colors = host.GetNestedType("AnimationPalette", BindingFlags.NonPublic)!;
var module = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(directory, "XSharp.Bosses.X3.dll"));
var owner = module.GetType("XSharp.Bosses.X3.DopplerSigma", true)!;
var open = module.GetType("XSharp.Bosses.X3.DopplerSigmaOpening", true)!;
var shell = module.GetType("XSharp.Bosses.X3.DopplerSigmaHull", true)!;
// Keep the real lighting fixture without loading unrelated enemy art.
object suite = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(host);
var engine = new Mock<BaseEngine>().Object;
host.GetField("engine", instance)!.SetValue(suite, engine);
object? call(string method, params object[] args) => host.GetMethod(method, instance)!.Invoke(suite, args);
Palette source(string name) => (Palette)Activator.CreateInstance(colors, instance, null, new object[] {name}, null)!;
int word(Color c) => (c.R >> 3) | ((c.G >> 3) << 5) | ((c.B >> 3) << 10);
Color[] inputRow()
{
    string[] values = Console.ReadLine()!.Split(' ');
    var row = new Color[16];
    for (int i=1; i<row.Length; i++)
    {
        int w = int.Parse(values[i]);
        row[i] = new Color((w & 31) << 3, (w >> 5 & 31) << 3, (w >> 10 & 31) << 3, 255);
    }
    return row;
}
typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, new EntityFactory());
typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, new RNG(1));
typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(4,4));
call("Set", "precachedPalettesByName", new Dictionary<string,int>());
call("Set", "precachedPalettes", new List<Palette>{null!});
call("Set", "spriteSheetsByName", new Dictionary<string,int>());
call("Set", "spriteSheets", new List<SpriteSheet>());
call("Set", "spawnedEntities", new EntitySet<Entity>());
call("Set", "removedEntities", new EntitySet<Entity>());
call("Set", "partition", new Partition<Entity>(new Box(0,0,1024,1024),4,4));
var actions = new Dictionary<string, PrecacheAction>();
foreach (var type in new[] {owner, shell, typeof(BossHealthHUD), typeof(Camera), typeof(Player),
    typeof(ExplosionEffect), typeof(XSharp.Engine.Entities.Enemies.Enemy)})
    actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) {Called = true};
call("Set", "precacheActions", actions);
Camera camera = engine.Entities.Create<Camera>(new {Width=(FixedSingle)256, Height=(FixedSingle)224});
call("Set", "camera", engine.Entities.GetReferenceTo(camera));
var boss = (Boss)engine.Entities.Create(owner, null!).Target;
call("Set", "boss", engine.Entities.GetReferenceTo<Boss>(boss.Index));
boss.Alive = true;
object intro = Activator.CreateInstance(open, [true])!;
open.GetProperty("Combat", instance)!.SetValue(intro, true);
owner.GetProperty("Opening", instance)!.SetValue(boss, intro);
bool read(string name) => (bool)owner.GetProperty(name, instance)!.GetValue(boss)!;
using var scene = source("scene");
using var sheet = source("shell");
using var armor = source("armor");
using var effects = source("effect");
var normal = inputRow();
var ordinary = inputRow();
scene.SetColors(80, normal);
sheet.SetColors(0, normal);
armor.SetColors(0, normal);
effects.SetColors(0, ordinary);
boss.Palette = armor;
var hull = (Sprite)Activator.CreateInstance(shell)!;
hull.Palette = sheet;
var burst = new BossDefeatExplosion {Palette = effects};
var smoke = new BossDefeatSmoke {Palette = effects};
engine.ForegroundPalette = engine.BackgroundPalette = scene;
if (engine.Boss != boss || !read("Kaiser") || !read("ControlsBackground") ||
    hull.OriginalObjectPalette != 4 || boss.OriginalObjectPalette != 4 ||
    burst.OriginalObjectPalette != 2 || smoke.OriginalObjectPalette != 2)
    throw new InvalidOperationException("Unexpected owner or palette selector");
string values(Palette p, int start=0) =>
    string.Join(" ", Enumerable.Range(1, 15).Select(i => word(p.GetColor(i+start))));
void verify()
{
    typeof(Boss).GetProperty(nameof(Boss.Exploding))!.SetValue(boss, true);
    for (int t=153; t<=702; t++)
    {
        if (t<=642)
            typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!.SetValue(boss, t);
        else if (t<=673)
            owner.GetMethod("OnThink", instance)!.Invoke(boss, null);
        else
            owner.GetMethod("AdvanceExit", instance)!.Invoke(boss, [null]);
        typeof(BaseEngine).GetProperty("RenderForegroundPalette", instance)!.SetValue(engine, null);
        typeof(BaseEngine).GetProperty("RenderBackgroundPalette", instance)!.SetValue(engine, null);
        typeof(BaseEngine).GetMethod("BeginHighwayLighting", instance)!.Invoke(engine, null);
        var bg = engine.RenderBackgroundPalette ?? scene;
        string tiles = values(bg, 80);
        string layer = values(engine.WorldSpritePalette(hull));
        string actor = values(engine.WorldSpritePalette(boss));
        var selected = engine.WorldSpritePalette(burst);
        if (engine.WorldSpritePalette(smoke) != selected || selected.GetColor(0) != Color.Transparent)
            throw new InvalidOperationException("Wrong effect row");
        var delay = owner.GetField("exitTimer", instance)!.GetValue(boss);
        int bit(bool x) => x ? 1 : 0;
        Console.WriteLine($"{t} {boss.ExplodingFrameCounter} {boss.DefeatPaletteTick} {bit(boss.Exploding)} " +
            $"{bit(read("PartsVisible"))} {bit(read("HullVisible"))} {delay} {bit(selected != effects)} " +
            $"{tiles} {layer} {actor} {values(selected)}");
    }
}
call("WithX3DefeatLighting", (Action)verify);
"""


def program():
    preamble = SYMBOL_CHECK.replace("Console.ReadLine()", "Console.ReadLine()!")
    preamble = preamble.replace("meta.DebugMetadataHeader.Id", "meta.DebugMetadataHeader!.Id")
    preamble = "\n".join(line for line in preamble.splitlines() if not line.startswith("const BindingFlags hidden"))
    return USING + preamble + PROGRAM


def sources():
    for revision in (REVISION,TARGET):
        require(b"data.Write(rom, offset(0x0CE40E), 32);" in
                source_bytes("build/StageEffectResources.targets", revision=revision), "Different hull input")
    for path in SOURCES:
        require(source_bytes(path, revision=REVISION) == source_bytes(path, revision=TARGET),
                f"Different target document {path}")
    require(source_bytes(HOST, revision=TARGET).split(b"private EnemyDefinition Prepare")[0] ==
            source_bytes(HOST, revision=REVISION).split(b"private EnemyDefinition Prepare")[0], "Different host setup")
    added = b"    public virtual bool PausesX3PaletteCycles => false;\n"
    require(source_bytes(BOSS, revision=TARGET).replace(added, b"") == source_bytes(BOSS, revision=REVISION),
            "Different Boss methods")


def control(directory):
    directory = directory.resolve(strict=True)
    image = asm.load_game("X3")
    sources()
    commands = list(documents(directory, (*SOURCES, BOSS, HOST), revision=REVISION))
    for address in (0x0CE4E8, ROWS["X3"][0]):
        commands.append(" ".join(str(int.from_bytes(asm.read(image, address+2*i, 2), "little")) for i in range(16)))
    return run_control(directory, program(), commands, moq=True)


@dataclass(frozen=True)
class Managed:
    visit: int
    counter: int
    age: int
    exploding: int
    links: int
    visible: int
    delay: int
    alternate: int
    tile: tuple
    hull: tuple
    armor: tuple
    effects: tuple


@dataclass(frozen=True)
class Native:
    visit: int
    phase: int
    main: int
    step: int
    delay: int
    offset: tuple
    tile: tuple
    armor: tuple
    effects: tuple


def parse(lines):
    rows = {}
    for line in lines:
        a = tuple(map(int, line.split()))
        require(len(a) == 68 and a[0] == len(rows)+153 and all(0 <= c <= 32767 for c in a[8:]),
                "Malformed palette sample")
        row = Managed(*a[:8], *(a[i:i+15] for i in range(8,68,15)))
        rows[row.visit] = row
    require(len(rows) == 550, "Incomplete color control")
    return rows


def worker(image):
    """Run the task slot once per visit. Keep the caller and reset separate from palette updates."""
    from native_probe import Probe
    from test_x3_b52_sigma import PaletteSlot, row
    from test_x3_banks3c_3f import PALETTE_PHASES

    body = 0x0D58
    p = Probe(image, db=6, d=body)
    p.put(0x56, p.word(0x06806B), 2)
    p.put(body+58, 4)
    p.put(0x1F5D, 1)
    p.put(0xC1, 19)
    original, active = (row(p, addr) for addr in ROWS["X3"])
    for start, colors in ((0x03A0, row(p, 0x0CE4E8)), (0x0480, row(p, 0x0CE4E8)), (0x0440, original)):
        for i, color in enumerate(colors):
            p.put(start+2*i, color, 2)
    task = PaletteSlot(p)
    results = {}
    phases = []
    for t in range(153,703):
        if t == 153:
            p.run(0x3FE2CF, stop=(0x3FE2D9,))
            require(0x01805B in p.trace and row(p) == active, "Missing defeat colors")
        elif t == 154:
            p.run(0x3FE214, stop=(0x3FE393,))
            require((p.word(0x50), p.word(0x52), p.word(0x56)) == (257, 0x96F6, 0x01BF), "Wrong task")
        elif t == 643:
            p.run(0x3FE22A, stop=(0x3FE243,))
            require(p.byte(body+52) == 1 and p.byte(0x58) == 5, "Unexpected hide control")
            p.run(0x059DFE)
        elif 644 <= t <= 673:
            p.run(0x059E10, stop=(0x059E30,))
            if t == 673:
                require(0x01804A in p.trace and row(p) == original, "Missing ordinary colors")
                p.run(0x059E36)
        elif t > 673:
            p.run(0x059E3F)
        if 154 <= t <= 674:
            task.step()
            phase = p.byte(0x58)
            if not phases or phase != phases[-1][1]:
                phases.append((t-153, phase))
        require(row(p) == (active if t < 673 else original), f"Different effect row after {t}")
        colors = [tuple(v & 32767 for v in row(p,start)[1:]) for start in (0x03A0,0x0480,0x0440)]
        results[t] = Native(t, p.byte(0x58), p.byte(0xC1), p.byte(body+58), p.byte(body+57),
                            (p.word(0x1EA2),p.word(0x1EA4)), *colors)
    require(tuple(phases) == PALETTE_PHASES and p.byte(0x50) == 0 and not task.frames,
            "Unexpected task status or retirement")
    return results


def segments(indices):
    """Return exact contiguous inclusive ranges, sorting no evidence implicitly."""
    spans = []
    for i in indices:
        if spans and spans[-1][1]+1 == i:
            spans[-1] = (spans[-1][0],i)
        else:
            require(not spans or spans[-1][1] < i, "Unexpected update order")
            spans.append((i,i))
    return tuple(spans)


def label(indices):
    return ", ".join(str(a) if a == b else f"{a}–{b}" for a,b in segments(indices))


def compare(native, managed):
    require(tuple(native) == tuple(managed) == tuple(range(153,703)), "Different comparison window")
    result = {"tile":{}, "hull":{}, "armor":{}, "effects":{}}
    for t, m in managed.items():
        n = native[t]
        require((m.counter,m.age,m.exploding) == (min(t,673), min(t,673)-154, int(t<673)),
                f"Different explosion clock on {t}")
        require(m.visible == m.links == (t<643) == bool(n.main & 2), f"Different visibility on {t}")
        require(m.delay == (703-t if t >= 673 else 0) and m.alternate == (t>=154),
                f"Different wait or color selection at {t}")
        require(n.step == (4 if t<643 else 6 if t<673 else 8) and
                n.delay == (0 if t<643 else 673-t if t<673 else 703-t), f"Different native phase at {t}")
        require(n.offset == ((0,0) if t<673 else (32768,32768)), "Different offset replacement")
        require(m.hull == m.armor, f"Different hull and armor colors on {t}")
        for name in result:
            source = n.tile if name == "hull" else getattr(n,name)
            target = getattr(m,name)
            require(len(source) == len(target) == 15, "Different opaque palette width")
            mismatch = tuple(i for i,(a,b) in enumerate(zip(source,target,strict=True),1) if a!=b)
            if mismatch:
                result[name][t] = mismatch
    return result


DEST = asm.ROOT / "docs/parity/cloud-reviews/b195-kaiser-tint.md"
SITES = (
    (0x3FE2D3, 8, 8, "Select the defeat row."),
    (0x3FE2D5, 8, 8, "Copy into OBJ 2. Task not posted yet."),
    (0x3FE219, 8, 8, "A contains the address $96F6. X selects slot $20."),
    (0x3FE21B, 8, 8, "Install the task for the following scheduler pass."),
    (0x3FE22A, 8, 8, "Read the phase left by the previous pass."),
    (0x3FE22D, 8, 8, "The worker's hide status is five."),
    (0x3FE23D, 8, 8, "Publish one in +$34 for this caller."),
    (0x059E04, 8, 8, "A=$11. Drop BG2 from the main-screen shadow."),
    (0x059E10, 8, 8, "Count down 30 calls in substate six."),
    (0x059E16, 8, 8, "Clear bit zero. A=1."),
    (0x059E1E, 8, 16, "Replace both offsets with $8000 via STX here and at $9E21."),
    (0x059E2A, 8, 16, "X=$00A0, Y=$001C. Reload the ordinary OBJ 2 row."),
    (0x059E3F, 8, 8, "Count down another 30 calls before the message."),
)


def listing(image):
    lines = ["; Bus       File    A  X   Instruction"]
    for address, m, x, comment in SITES:
        item = asm.decode(image,address,m,x)
        code = f"{item.mnemonic} {item.operand}".strip()
        lines.append(f"${asm.label(address)}  ${asm.offset(address):06X} {m:2} {x:2}   {code:17} ; {comment}")
    return "\n".join(lines)


def render(image, result):
    visible = {t: entries for t,entries in result["hull"].items() if t < 643}
    cyan = {t: entries for t,entries in visible.items() if 308 <= t <= 339}
    def summary(name, key):
        values = result[key]
        return f"| {name} | {len(values)} | {sum(map(len, values.values()))} | {label(values)} |"
    return f"""# B195 · The Kaiser hull follows a different color ramp in XSharp

ENG-20261229-16 and B52, X3 USA. The compiled encounter hides
the hull and all three links on visit 643, the same update that
clears BG2 in the native main-screen shadow. Before that point the
managed hull selector differs from the original BG2 row on
**{len(visible)} visits**. The normal managed background selector
matches the native row throughout this visible interval.

Here `t=0` is the lethal hit on Kaiser. This compares
the [indexed map and actor planes](b195-kaiser-display.md)
at the palette source, before transfer and drawing. Each sample
uses the state after the named update. Display cadence, clipping and
occlusion need independent checks.

## Compare one input color row through both paths

The private input is the same 16-word target from `$0C:E4E8`
(file `$0664E8`) on the tile bank and the object bank. We test
indices 1–15. The transparent entry is excluded. For effects, use
the ordinary OBJ 2 input from `$0C:B0E0`. The original loader and
XSharp select the alternate row independently.

| Comparison | Visits with differences | Unequal index samples | Inclusive visits |
| --- | ---: | ---: | --- |
{summary("BG2 against managed background", "tile")}
{summary("BG2 against DopplerSigmaHull", "hull")}
{summary("OBJ 4 against DopplerSigma", "armor")}
{summary("OBJ 2 against both effect selectors", "effects")}

* The first split is at 248, palette age 94. The tile path starts
  adding green. The object path retains the blue ramp alone. Ages
  154–185 are visits 308–339. The hull differs at every tested
  entry on {len(cyan)} of those visits, a total of
  {sum(map(len,cyan.values()))} unequal samples. Both paths reach
  white together at 316–317, 326–327 and 336–337.
* The hull and armor selectors give identical colors on all 550
  visits. The visible differences end at 521. At 522 both native
  banks have reached white. Later differences at 674–702 occur
  with the hull and links already hidden.
* The OBJ 2 comparison separates the explosion and smoke colors
  from the scene tint. Only indices 2–6 and 12 differ, on the
  selector boundaries and during the second wait. Both selectors
  agree across 154–672, including the entire burst window.

### The two waits exercise different clocks

The slot begins at 154. Its post-update phase changes at visits
216, 308, 400, 522, 642 and 674, ending at `$FF`. The caller
reads phase five one update after 642. With D=`$0D58`, it
publishes +$34=1 and writes `$11` to `$C1`. At 673 the first
30-count wait expires. The two offsets become `$8000` and the
ordinary effect row is reloaded. At 674 the palette task restores
the tile and armor baselines. At 702 the second timer has one
update left.

The compiled `DopplerSigma.OnThink` runs from a supplied count
of 642 through 673. `FinishExplosion` calls `NotifyDefeated` on
673 and starts a delay of 30. The next 29 calls to `AdvanceExit`
decrement that timer to one. `ExplodingFrameCounter` stays at 673.
`DefeatPaletteTick` therefore stays at 519. The exception in
[`HasDefeatPalette`](https://github.com/sharivan/XSharp/blob/{TARGET}/XSharp/Engine/HighwayLighting.cs#L207-L214)
still selects the alternate effects and the last +1 tint on every
sample of that delay. The original slot retires independently.
This comparison stops before the message allocation.

### Selected original instructions

Widths are in bits. Offsets use a headerless LoROM image. The
actor has DBR=`$06`. The palette task has its own stack and D=0.

```asm
{listing(image)}
```

## Engine references and controls

[`DopplerSigmaHull`](https://github.com/sharivan/XSharp/blob/{TARGET}/XSharp.Bosses.X3/DopplerSigmaHull.cs)
reports original object palette 4. With an indexed source and no
presentation override, [the animation path](https://github.com/sharivan/XSharp/blob/{TARGET}/XSharp/Engine/Graphics/Animation.cs#L357-L358)
uses `WorldSpritePalette`. Its OBJ 4–7 branch applies the actor
tint to the hull. Testing the generic background palette alone
misses that difference. The [resource builder](https://github.com/sharivan/XSharp/blob/{TARGET}/build/StageEffectResources.targets#L574-L581)
also reads the earlier row at `$0C:E40E`. The equal inputs here
isolate the selector from that separate starting-color difference.

The compiled control uses .NET 9 Release at `{REVISION[:9]}`.
Assembly IDs and {len(SOURCES)+2} portable PDB documents are checked.
Against `{TARGET[:9]}`, {len(SOURCES)} documents are identical.
The base boss adds a property. The relevant test setup is unchanged.
The fixture uses the actual `DopplerSigma`, `DopplerSigmaHull`,
`BossDefeatExplosion`, `BossDefeatSmoke` and engine palette
methods with the in-memory test host. It sets the opening to Kaiser
combat and supplies counts 153–642. The host setup omits unrelated
enemy rosters and precaching. No packaged sheet, game input or
Windows renderer is exercised.

The CPU control supplies the two identical color rows, ordinary
effects, main mask, transition flag and boss substate. It executes
the copy, task post, all 521 admissions of `$00:96F6`, hide,
offset reset and both waits through 702. It skips the rest of the
fight and the sound calls. The asynchronous task writes the shared
WRAM after each actor update. See the
[independent actor and palette clocks](b195-kaiser-clock.md).
No equivalent X1 or X2 Kaiser scene is inferred.

Set `XSHARP_TEST_ROM_X3` to the private USA revision and
`XSHARP_TEST_X3_KAISER_BUILD` to the trusted test output directory.
From `tools/parity` run

```sh
python -B managed_x3_sigma_exit.py --directory "$XSHARP_TEST_X3_KAISER_BUILD"
python -B -m unittest test_x3_sigma_exit_managed
```

Add `--write` to the first command to regenerate. Only counts and
instruction references leave the two controls.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--directory", type=Path, required=True)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X3")
    result = compare(worker(image), parse(control(args.directory)))
    note = render(image, result)
    if args.write:
        DEST.write_text(note, encoding="utf-8")
    elif DEST.read_text(encoding="utf-8") != note:
        raise SystemExit("Kaiser tint report is stale")
    print("Verified 550 Kaiser updates with four 15-entry palette comparisons")


if __name__ == "__main__":
    main()
