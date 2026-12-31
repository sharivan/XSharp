"""B195. Cross-check the compiled Kaiser controller on the measured combat clock."""
import argparse
from pathlib import Path

from linux_movie_audit import require
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
import native_x3_kaiser_redirect as native

REVISION = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
TARGET = "8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b"
BASE = "XSharp.Bosses.X3/"
AIM = BASE+"Controllers/BlastHornetControl.cs"
SOURCE = (
    BASE+"Controllers/DopplerSigmaBattle.cs",
    BASE+"Controllers/DopplerSigmaOpening.cs",
    BASE+"DopplerSigmaFight.cs",
    BASE+"DopplerSigmaShot.cs",
    BASE+"DopplerSigma.cs",
    BASE+"DopplerSigmaDefeat.cs",
    BASE+"DopplerSigmaPart.cs",
    BASE+"DopplerSigmaHull.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
    "XSharpShared/Engine/Enemies/Native/NativeAim32.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.X3Defeat.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.DefeatEffects.cs",
    "XSharp/Engine/Graphics/X2DefeatPalette.cs",
    AIM,
)
DEST = native.DEST.with_name("b195-kaiser-clock.md")
USING = r"""
using Vector = XSharp.Math.Fixed.Geometry.Vector;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Enemies.Common.Native;
"""
PROGRAM = r"""
var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(directory, "XSharp.Bosses.X3.dll"));
var actor = assembly.GetType("XSharp.Bosses.X3.DopplerSigmaBattle", true)!;
var owner = assembly.GetType("XSharp.Bosses.X3.DopplerSigma", true)!;
var opening = assembly.GetType("XSharp.Bosses.X3.DopplerSigmaOpening", true)!;
var child = assembly.GetType("XSharp.Bosses.X3.DopplerSigmaPart", true)!;
object body(bool kaiser)
{
    object target = Activator.CreateInstance(owner)!;
    object intro = Activator.CreateInstance(opening, [kaiser])!;
    opening.GetProperty("Combat", instance)!.SetValue(intro, true);
    owner.GetProperty("Opening", instance)!.SetValue(target, intro);
    return target;
}
void priority(Type type, object target, int kind)
{
    object value(string name) => type.GetProperty(name, instance)!.GetValue(target)!;
    Console.WriteLine($"priority {kind} {value("OriginalObjectPalette")} {value("OriginalObjectPriority")}");
}
priority(owner, body(true), -1);
foreach (int kind in new [] {4, 0, 2})
{
    object link = Activator.CreateInstance(child)!;
    child.GetProperty("Kind", instance)!.SetValue(link, (byte)kind);
    priority(child, link, kind);
}
var hornet = assembly.GetType("XSharp.Bosses.X3.BlastHornetControl", true)!;
var aim = hornet.GetMethod("Aim", BindingFlags.Static | BindingFlags.Public)!;
var velocity = hornet.GetMethod("VelocityFor", BindingFlags.Static | BindingFlags.Public)!;
var path = Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!;
var rom = File.ReadAllBytes(path);
if (Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(rom)) != "B226F7EC59283B05C1E276E2F433893F45027CAC")
    throw new InvalidDataException("Different X3 USA image");
Func<int, bool, int> read = (address, single) =>
{
    if ((address >> 16) != 0x3F || address < 0x3FC9EE)
        throw new InvalidDataException("Different Kaiser script bank");
    int at = ((address >> 16) & 127) * 0x8000 + (address & 0x7FFF);
    return single ? rom[at] : rom[at] | rom[at+1] << 8;
};
var spawn = new Vector(1812, 2583);
foreach (var target in new []{new Vector(1824,2652),new Vector(1814,2735),new Vector(1813,2702)})
{
    int angle = (int)aim.Invoke(null, [spawn, target])!;
    var v = (Vector)velocity.Invoke(null, [angle])!;
    Console.WriteLine($"aim {angle} {v.X.RawValue} {v.Y.RawValue}");
}
foreach (int clock in new [] {162, 59})
{
    var target = body(true);
    object battle = owner.GetProperty("Battle", instance)!.GetValue(target)!;
    object property(string name) => actor.GetProperty(name, instance)!.GetValue(battle)!;
    var pose = (NativeSpriteAnimation)actor.GetField("pose", instance)!.GetValue(battle)!;
    actor.GetProperty("Feedback", instance)!.SetValue(battle, 128);
    actor.GetMethod("PrepareKaiser")!.Invoke(battle, [1]);
    actor.GetMethod("Start")!.Invoke(battle, [new Vector(1972,2688), true, read]);
    Func<int> random = () => throw new InvalidDataException("Early random request");
    for (int t=1; t<=190; t++)
    {
        Func<int,int,bool> fire = (kind, index) =>
        {
            Console.WriteLine($"fire {clock} {t} {kind} {index}");
            return true;
        };
        actor.GetMethod("AdvanceKaiser")!.Invoke(battle, [2735, (clock+t)&255, random, read, fire]);
        var origin = (Vector)property("Origin");
        var camera = (Vector)owner.GetProperty("BackgroundCameraPosition", instance)!.GetValue(target)!;
        if (camera.X.Floor() != (int)property("BackgroundX") || camera.Y.Floor() != (int)property("BackgroundY"))
            throw new InvalidOperationException("Camera applies another transformation");
        var fields = new object[] {
            clock, t, property("Action"), property("Step"), origin.X.Floor(), origin.Y.Floor(),
            camera.X.Floor(), camera.Y.Floor(), pose.ScriptAddress, property("Image"),
            property("Flags"), property("Remaining"), property("Periodic"), property("Timer")
        };
        Console.WriteLine("actor " + string.Join(" ", fields));
    }
}
foreach (bool kaiser in new [] {false, true})
{
    var plan = (X3DefeatSchedule)owner.GetProperty("X3Defeat", instance)!.GetValue(body(kaiser))!;
    Console.WriteLine($"plan {plan.WorkerVisit} {plan.PaletteVisit} {plan.HideVisit} {plan.DoneVisit} {plan.ExitVisit}");
    int delay=1;
    for (int t=1; t<=plan.HideVisit; t++)
        if (plan.NextBurst(t, ref delay) is byte stage)
            Console.WriteLine($"burst {plan.WorkerVisit} {t-plan.PaletteVisit} {stage}");
}
"""


def program():
    preamble = SYMBOL_CHECK.split("var tests =")[0].replace("Console.ReadLine()", "Console.ReadLine()!")
    preamble = preamble.replace("meta.DebugMetadataHeader.Id", "meta.DebugMetadataHeader!.Id")
    preamble = "\n".join(line for line in preamble.splitlines() if not line.startswith("const BindingFlags hidden"))
    return USING+preamble+PROGRAM


def sources():
    """Pin the release. The target moved only the angle call and lookup out of this helper."""
    for path in SOURCE[:-1]:
        require(source_bytes(path, revision=REVISION) == source_bytes(path, revision=TARGET),
                f"Changed managed file {path}")
    previous = source_bytes(AIM, revision=REVISION).decode()
    target = source_bytes(AIM, revision=TARGET).decode()
    shared = source_bytes(BASE+"X3BossProjectiles.cs", revision=TARGET).decode()
    require("public static int Aim(Vector origin, Vector target) => X3BossProjectiles.Aim(origin, target);" in target,
            "Different aim forwarding")
    expression = "Aim(Vector origin, Vector target) => NativeAim32.Select("
    table = "private static ReadOnlySpan<byte> Octants =>"
    for pattern in (expression, table):
        require(previous.count(pattern) == shared.count(pattern) == 1
                and previous.split(pattern)[1].split(";")[0] == shared.split(pattern)[1].split(";")[0],
                "New angle expression or octants")
    def velocity(source):
        return source.split("public static Vector VelocityFor(int angle) =>")[1].split("    }")[0]
    require(velocity(previous) == velocity(target), "Different velocity or component helper")


def run(directory):
    directory = directory.resolve(strict=True)
    native.asm.load_game("X3")
    sources()
    commands = list(documents(directory, SOURCE, revision=REVISION))
    return run_control(directory, program(), commands)


def parse(lines):
    actors = {162: [], 59: []}
    groups = {name: [] for name in ("aim", "fire", "plan", "burst", "priority")}
    for line in lines:
        kind, *columns = line.split()
        values = tuple(map(int, columns))
        if kind == "actor":
            require(len(values) == 14 and values[0] in actors, "Unexpected actor sample")
            clock, t = values[:2]
            require(t == len(actors[clock])+1, "Skipped or repeated combat update")
            actors[clock].append(values[2:])
        else:
            require(kind in groups, "Unknown controller output")
            groups[kind].append(values)
    require(all(len(branch) == 190 for branch in actors.values()), "Incomplete combat output")
    require(groups["fire"] == [(162, 94, 6, 1), (59, 69, 6, 1)], "Unexpected periodic allocation")
    require(groups["aim"] == [(15, 31744, 126976), (16, 0, 131072), (16, 0, 131072)],
            "Different angles or scaled velocity")
    require(groups["priority"] == [(-1, 4, 3), (4, 4, 3), (0, 4, 3), (2, 4, 3)],
            "Revisit managed OBJ properties")
    require(groups["plan"] == [(34, 95, 584, 676, 677), (93, 154, 643, 735, 673)],
            "Different managed worker schedule")
    bursts = groups["burst"]
    require(len(bursts) == 86 and {b[0] for b in bursts[:43]} == {34} and {b[0] for b in bursts[43:]} == {93}
            and [b[1:] for b in bursts[:43]] == [b[1:] for b in bursts[43:]],
            "Different relative burst times")
    return actors, groups


def snapshot(scene, t):
    n = t+native.ROOT
    def body(offset, width=1):
        return scene.field(n, native.BODY+offset, width)

    x, y = (scene.field(n, address, 2) for address in (0x1EA2, 0x1EA4))
    require((x >> 8, y >> 8) == (255, 244), "Different high bytes")
    return (body(2), body(3), body(5, 2), body(8, 2), x & 255, y & 255, body(20, 2),
            body(23) & 127, body(15), body(19), body(53), body(57))


def compare(scene, actors, groups):
    from test_x3_b52_sigma import BURSTS

    require(tuple(row[1] for row in groups["burst"][:13]) == BURSTS, "Different early schedule")
    require([s[1] for s in groups["fire"]] == [94, 69], "Unexpected combat phase")
    for t, (primary, other) in enumerate(zip(actors[162], actors[59], strict=True), 1):
        diff = [j for j, (a, b) in enumerate(zip(primary, other, strict=True)) if a != b]
        require(diff == ([10] if 69 <= t < 94 else []), "Different clock sensitivity")
    rows = []
    for t in range(1, 150):
        n = native.ROOT+t
        expected = snapshot(scene, t)
        actual = actors[162][t-1]
        require(actual[:-1] == expected[:-1] and (actual[-1], expected[-1]) == (0, 2),
                f"Different Kaiser fields on {n}")
        require(scene.field(n, 0x09CC) == (162+t) & 255, "Different logic clock")
        commands, dma = scene.active(n+1)
        require(commands.start == commands.returned == n and dma == n+1, "Changed command latency")
        observed = tuple(((kind >> 8 if a.owner != native.BODY else -1), (a.attr >> 1) & 7,
                          (a.attr >> 4) & 3, a.queue)
                         for a, kind in zip(commands.actors, commands.kinds, strict=True)
                         if a.owner in native.display.KAISER)
        require(observed == ((-1, 4, 3, 6), (4, 4, 3, 6), (0, 4, 3, 6), (2, 4, 2, 6)),
                "Different native part priorities")
        require([o[0] for o, c in zip(observed, groups["priority"], strict=True) if o[:3] != c] == [2],
                "Revisit the linked part comparison")
        fx, fy, h, v = scene.scrolls(dma)
        sx, sy = (scene.field(n, a, 2) for a in (0xB9, 0xBB))
        require((fx, fy) == commands.camera == (1792, 2560) and (h, v) == (sx, sy),
                f"Changed scroll phase on {dma}")
        require((h, v) == (((fx >> 1)+scene.field(n, 0x1EA2, 2)) & 65535,
                           (fy+scene.field(n, 0x1EA4, 2)) & 65535), f"Changed camera formula on {dma}")
        require(((h-actual[4]) & 255, (v-actual[5]) & 255) == (128, 0), "Recheck page displacement")
        rows.append((t, n, dma, actual[2], actual[3], actual[4], actual[5], h, v-65536))
    return rows


def vectors(image, groups):
    from struct import unpack
    result = []
    for angle, vx, vy in groups["aim"]:
        entry = 0x06E18E+4*angle
        dx, dy = unpack("<hh", native.asm.read(image, entry, 4))
        require((vx, vy) == (256*dx, -256*dy), "Different velocity components")
        result.append((angle, dx, dy))
    return result


def measure(scene, lines):
    actors, groups = parse(lines)
    return compare(scene, actors, groups), vectors(scene.image, groups)


def render(rows, aims):
    samples = []
    for t in (1, 2, 3, 67, 68, 94, 134, 137, 149):
        _, n, dma, x, y, u, v, h, k = rows[t-1]
        samples.append(f"| {t} | {n} | {x},{y} | {u},{v} | {dma} | {h},{k} | {h & 255},{k & 255} |")
    directions = []
    for player, (angle, x, y) in zip(("1824,2652", "1814,2735", "1813,2702"), aims, strict=True):
        directions.append(f"| {player} | {angle} | `$06:{0xE18E+angle*4:04X}` | {x},{y} | {256*x},{-256*y} |")
    return f"""# B195 · Compiled Kaiser controller on the original combat clock

The controller follows the body for **149 consecutive updates**.
Two presentation differences persist on every checked update.
The compiled combat camera returns the two local offset bytes.
On the 256-pixel BG2 page its horizontal value is 128 pixels
away from the SNES scroll. Also, the compiled priority property
for part `$44/02` returns 3 where the SNES command selects 2.

The comparison uses the [displayed opening](b195-kaiser-display.md)
and the [missile experiment](b195-kaiser-redirect.md). The end of
the original branch is the first lethal contact with X. All values
in the host columns come from a private Release build. The test
calls the controller and property getters directly. The Windows
renderer, scene update loop and collision handling remain outside
this comparison.

## Combat movement and display

Supply the admitted room at (1972,2688), positive feedback `$80`
from part 4 and periodic index 1. Set the opening fields to the
Kaiser combat context. Grant the periodic request. No other
projectile or random draw is requested. Compare the low bytes of
`$1EA2/$1EA4` to the host camera and use the full words separately.

For **149 of 149** updates, the action, step, integer X and Y,
both local offset bytes, script cursor, masked image, marker,
remaining duration and periodic index agree. The inactive timer
is 2 in `$0D58+$39` and 0 on the host throughout this window.
The first landing is later. A raw timer comparison would flag
a difference before the move consumes its landing countdown.

| t | Producer | Body X,Y | Host camera | DMA | BG2 H,V | H,V mod 256 |
| ---: | ---: | --- | --- | ---: | --- | --- |
{chr(10).join(samples)}

Every producer starts and ends on the same display. The following
DMA carries its shadow words `$B9/$BB` to `$210F/$2110`. With
foreground (1792,2560), add 896 to the horizontal word and 2560
to the vertical one. The preserved high bytes are `$FF` and `$F4`.
Take modulo 65536 for the register writes. The single-page sample
then wraps horizontally and vertically at 256. The extra scanline
in the pixel lookup is separate from this register comparison.
See [the 65816 camera calculation](b195-kaiser-layers.md) for
`$05:9A6E`, `$00:E28E` and `$7E:20D2`.

The native packer `$03:8F70` sees queue 6 and OBJ palette 4 for
the owner and three links in order 4, 0, 2. Their priorities are
3, 3, 3, 2 on all 149 lists. The four compiled getters return
3, 3, 3, 3. At `8a7af9301` check `DopplerSigmaHull.UpdatePosition`,
which positions the two repeats using `BackgroundCameraPosition`,
and `DopplerSigmaPart.OriginalObjectPriority`. The offset arithmetic
explains the horizontal difference at this camera. Other rooms
and cameras need their own scroll modes.

## Keep the two clocks separate

Using `$09CC=162` at the boundary gives one request on t94,
`$2C/06` with index 1. Changing only the starting clock to 59,
as in the [isolated opening](b195-doppler-final.md), moves the
request to t69. Only the periodic index among the sampled fields
changes, on t69–93. Both host branches are checked through t190.
The other 41 updates after t149 are a host comparison only.

The compiled aim and velocity helpers also accept the three
observed or controlled target positions at the turn (1812,2583).
The native bank stores signed 8.8 components. Managed
`FixedSingle.RawValue` uses 16.16 and the opposite vertical sign.

| Target X,Y | Angle | Native entry | Native VX,VY | Host raw VX,VY |
| --- | ---: | --- | --- | --- |
{chr(10).join(directions)}

Aiming down the same vertical line fits both later approaches.
These component checks leave terrain contact and projectile
retirement in the complete engine to a separate replay.

## Defeat schedule from the compiled owner

Read the actual `X3Defeat` property for each form. The visited
indices below are relative to the respective lethal hit. Each
schedule gives 43 burst requests at equal relative ages, including
the first 13 checked against `test_x3_b52_sigma.py`. World slot
availability and held pictures can change the observed result.

| Form | Worker | Palette | Hide | Worker done | Exit |
| --- | ---: | ---: | ---: | ---: | ---: |
| Cap | 34 | 95 | 584 | 676 | 677 |
| Kaiser | 93 | 154 | 643 | 735 | 673 |

Kaiser uses the 30-visit exit delay from hide, before the general
worker completion. Compare that delay with `$05:9E10` and the
separate 30-count interval at `$05:9E3F`. This table is a prediction
for the defeat sequence. X1 and X2 have no counterpart to this room.

## Reproduction

Use `XSHARP_TEST_ROM_X3` with the USA image, SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`, the private opening
pair, .NET 9 and the trusted test build from `{REVISION}`.

```sh
python -B tools/parity/managed_x3_kaiser_clock.py --base PRIVATE --directory BUILD
```

Add `--write` to regenerate. Use `XSHARP_TEST_KAISER_LIVE` and
`XSHARP_TEST_X3_KAISER_BUILD` for the private tests. Portable
PDBs must match the three assemblies and all {len(SOURCE)} source
documents. The source comparison against `{TARGET}`
checks {len(SOURCE)-1} identical documents. The earlier build calls
`NativeAim32.Select` directly. In the target `BlastHornetControl`
forwards to `X3BossProjectiles`. The selector expression, octants
and velocity computation are checked across that move. Only the
earlier build was executed.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    parser.add_argument("--directory", type=Path, required=True)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    scene = native.evidence(args.base)
    report = render(*measure(scene, run(args.directory)))
    if args.write:
        DEST.write_text(report, encoding="utf-8")
    elif report != DEST.read_text(encoding="utf-8"):
        raise SystemExit("Compiled Kaiser clock report is stale")
    print("Verified 2 x 190 managed calls, 149 native traces and 596 priority records")


if __name__ == "__main__":
    main()
