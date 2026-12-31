"""B275/B407/B409. Trace XSharp's compiled all-parts route without changing the engine."""
from collections import defaultdict
from hashlib import sha256
import json
import os
from pathlib import Path

from managed_clock_control import run_control
from managed_field_symbols import SANDBOX_CHECK, sandbox_documents
import native_x2_sigma_descent as drop
from linux_movie_audit import require


DEST = drop.DEST.with_name("b275-sigma-descent-host.md")
BUILD = "XSHARP_TEST_X2_SHAFT_BUILD"
PATHS = (
    "XSharp.Tests/PackagedStage.cs",
    "XSharp.Tests/NativeLevelAnimationTests.cs",
    "XSharp.Tests/X2FinalRouteTests.cs",
    "XSharp.Bosses.X2/Controllers/X2FinalZeroControl.cs",
    "XSharp.Bosses.X2/Controllers/X2NeoSigmaControl.cs",
    "XSharp.Bosses.X2/X2NeoSigma.cs",
    "XSharp.Bosses.X2/X2FinalZero.cs",
    "XSharp.Bosses.X2/X2FinalProjection.cs",
    "XSharp.Bosses.X2/X2FinalEffect.cs",
    "XSharp.Bosses.X2/X2HunterBody.cs",
    "XSharp.Enemies.X2/Module.cs",
    "XSharp.Enemies.X2/X2ActorDispatcher.cs",
    "XSharp.Enemies.X2/X2EnemyExplosion.cs",
    "XSharp.Enemies.X2/X2ExplosionControl.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/SnesColorComposition.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharp/Engine/Entities/ILogicClockSource.cs",
    "XSharp/Engine/Entities/Logical/PaletteAnimation.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
)

PROGRAM = r"""
#nullable disable
#pragma warning disable CS0219
using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Bosses.X2;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X2.X2FinalZeroControl.Phase;
using Neo = XSharp.Bosses.X2.X2NeoSigmaControl.Phase;
PREAMBLE

void Log(string key, object value) => Console.WriteLine(key + " " + JsonSerializer.Serialize(value));
int[] Point(Vector v) => [v.X.Floor(), v.Y.Floor()];

AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", directory + Path.DirectorySeparatorChar);
var testRoot = tests.GetType("XSharp.Tests.NativeLevelAnimationTests");
string root = (string)testRoot.GetProperty("Root", hidden).GetValue(null);
string filePath = Path.Combine(root, "XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel");
if (Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(filePath))) != Console.ReadLine())
    throw new InvalidDataException("Unexpected stage 5 package");

var type = tests.GetType("XSharp.Tests.PackagedStage");
using var holder = (IDisposable)Activator.CreateInstance(type, true, false, true);
var game = (BaseEngine)type.GetProperty("Game", instance).GetValue(holder);
type.GetMethod("LoadX2", instance).Invoke(holder, new object[]{5, (ushort)0, false, StageVariant.X2Final});
var step = type.GetMethod("Tick", instance).CreateDelegate<Action<Keys>>(holder);
((CampaignContext)game.GameManager.Context).ZeroParts = X2ZeroParts.All;
var actor = game.Entities.OfType<X2FinalZero>().Single();
for (int i = 0; i < 370; i++) step(Keys.NONE);
var p = game.Player;
p.Origin = (3410, 440);
game.Camera.LeftTop = (3282, 272);
for (int i = 0; i < 450; i++) step(Keys.NONE);
void Start()
{
    foreach (var hud in game.Entities.OfType<X2CapsuleDialogueHUD>()) hud.InputOverride = Keys.START;
}
object Order(Sprite sprite)
{
    if (game.GetSprites(sprite.Layer)[sprite.Priority] != sprite)
        throw new InvalidDataException("Layer index mismatch");
    return new { xy = Point(sprite.Origin), sprite.Visible, sprite.Layer,
        sprite.ObjectPlane, sprite.Priority, sprite.ReleasedQueue };
}
var age = typeof(X2FinalEffect).GetField("age", instance);
SnesObjectPoolController Small() => game.Entities.OfType<SnesObjectPoolController>()
    .Single(c => c.StartAddress == 0x1818 && c.SlotSize == 32 && c.Capacity == 40);
int Free() => Small().Pool.FreeCount;
bool Owns(Sprite owner, ushort slot) => Small().Pool.TryGetOwner(slot, out int id) && owner.Index == id;

for (int t = 0; t < 5000 && actor.Control.State != Phase.Done; t++)
{
    Start();
    var prev = actor.Control.State;
    step(prev == Phase.Waiting ? Keys.RIGHT : Keys.NONE);
    var state = actor.Control.State;
    if (prev != state) Log("phase", new { t, state = state.ToString() });
    if (state is Phase.Speech or Phase.Greeting)
    {
        var projection = game.Entities.OfType<X2FinalProjection>().Single(e => e.Alive);
        Log("order", new { t, target = actor.NativeSlot, hand = projection.NativeSlot,
            zero = Order(actor), sigma = Order(projection), player = Order(p) });
    }
    if (state is Phase.Strike or Phase.Debris or Phase.Farewell)
    {
        var sparks = game.Entities.OfType<X2EnemyExplosion>().Where(e => e.Alive).Select(e =>
            new { xy = Point(e.Origin), slot = e.NativeSlotAddress, e.Visible,
                e.MarkedToRemove, owned = Owns(e, e.NativeSlotAddress),
                pose = e.OriginalState.AnimationFrame, timer = e.OriginalState.AnimationRemaining });
        var aux = game.Entities.OfType<X2FinalEffect>().Where(e => e.Alive)
            .Select(e => new { xy = Point(e.Origin), slot = e.NativeSlot, e.MarkedToRemove,
                owned = Owns(e, e.NativeSlot), age = (int)age.GetValue(e) });
        Log("floor", new { t, clock = ILogicClockSource.GetTick(actor) & 255,
            free = Free(), sparks, aux, body = Point(actor.Origin) });
    }
}

object Band(Palette pal, int first)
{
    byte[] packed = new byte[32];
    int sum = 0;
    for (int i = 0; i < 16; i++)
    {
        var c = pal.GetColor(first + i);
        int r = c.R >> 3, g = c.G >> 3, b = c.B >> 3;
        BinaryPrimitives.WriteUInt16LittleEndian(packed.AsSpan(i * 2), (ushort)(r | (g << 5) | (b << 10)));
        if (i > 0) sum += r + g + b;
    }
    return new { firstWord = BinaryPrimitives.ReadUInt16LittleEndian(packed), sum,
        hash = Convert.ToHexString(SHA256.HashData(packed.AsSpan(2))).ToLowerInvariant() };
}
object[] Bands(Palette pal) => [Band(pal, 16), Band(pal, 80), Band(pal, 96)];
var sigma = game.Entities.OfType<X2NeoSigma>().Single();
int d = 0;
game.X2ObjectGraphicsRequested += (_, selector) => Log("load", new { d, selector });
for (d = 1; d <= 1900 && sigma.Control.State != Neo.Fight; d++)
{
    Start();
    step(d <= 54 ? Keys.RIGHT : Keys.NONE);
    var fg = Bands(game.ForegroundPalette);
    var bg = Bands(game.BackgroundPalette);
    if (!fg.SequenceEqual(bg)) throw new InvalidDataException("Foreground and background differ at " + d);
    bool child = game.Entities.OfType<PaletteAnimation>().Any(a => a.Program == "animations/palette-3B.json");
    Log("drop", new { d, state = sigma.Control.State.ToString(), p.Landed, p.InputLocked,
        xy = Point(p.Origin), camera = Point(game.Camera.LeftTop), free = Free(), child, bg });
}
""".replace("PREAMBLE", SANDBOX_CHECK)


def trace(build):
    build = Path(build).expanduser().resolve(strict=True)
    inputs = [*sandbox_documents(build, PATHS, revision=drop.HOST), drop.PACKAGE_HASH.upper()]
    rows = defaultdict(list)
    for line in run_control(build, PROGRAM, inputs, x2_gameplay=True, x2_bosses=True, x2_enemies=True, moq=True):
        key, record = line.split(" ", 1)
        rows[key].append(json.loads(record))
    return dict(rows)


def native_band(image, base, step):
    """Compare the fifteen nontransparent entries. The first word is tracked separately."""
    packed = drop.asm.read(image, base + 32*step, 32)
    channels = sum((int.from_bytes(packed[i:i + 2], "little") >> shift) & 31
                   for i in range(2, 32, 2) for shift in (0, 5, 10))
    return dict(firstWord=int.from_bytes(packed[:2], "little"), sum=channels, hash=sha256(packed[2:]).hexdigest())


def coordinates(k):
    y = min(3503, 2051 + (23*k+1)//4)
    return y, min(3328, y - 128)


def vertical(rows):
    return sha256(b"".join(value.to_bytes(2, "little") for pair in rows for value in pair)).hexdigest()


MATCH = "1ae77c2d49d19ca00f4f2fa3809592d4f7e14fe41cc8ffbb8da7230a08224df4"
POSES = [5, 6, 6, 5, 5, 5, 7, 7, 7, 8, 8, 8, 9, 9, 9, 10, 10, 10, 11, 11, 13, 13]


def comparison(image, data):
    phases = {r["state"]: r["t"] for r in data["phase"]}
    orders = data["order"]
    require((phases["Projection"], phases["Speech"], phases["Cut"], phases["Greeting"],
             phases["Draw"], phases["Debris"], phases["Farewell"], phases["Done"]) ==
            (199, 579, 891, 1090, 1516, 2014, 2075, 2307), "Different route")
    require([r["t"] for r in orders] == [*range(579, 891), *range(1090, 1516)], "Speech coverage")
    for r in orders:
        require((r["target"], r["hand"]) == (0x0DD8, 0x1318), "Different actor slots")
        for name, pos, layer, index in (("zero", [3760, 441] if r["t"] < 891 else [3698, 442], 0, 2),
                                        ("sigma", [3784, 431], 0, 3), ("player", [3632, 447], 1, 0)):
            require(r[name] == dict(xy=pos, Visible=True, Layer=layer, ObjectPlane=layer,
                                    Priority=index, ReleasedQueue=None), "Different object list order")

    rows = {r["d"]: r for r in data["drop"]}
    require(list(rows) == list(range(1, 1369)), "Incomplete drop")
    require(data["load"] == [dict(d=318, selector=15), dict(d=453, selector=15)], "Graphics requests")
    for d, state in ((318, "Load"), (319, "Darken"), (320, "Descent"), (594, "Descent"), (595, "Settle"),
                     (626, "Walk"), (708, "Light"), (783, "Assemble"), (1368, "Fight")):
        require(rows[d]["state"] == state, "Different room schedule")
    require(min(i for i, r in rows.items() if r["xy"][1] >= 2048) == 342, "Different threshold")
    require([i for i, r in rows.items() if 3584 <= r["xy"][0] < 3839 and 2048 <= r["xy"][1] < 3200]
            == list(range(342, 542)), "Different activation window")
    pairs = [(rows[d]["xy"][1], rows[d]["camera"][1]) for d in range(342, 784)]
    require(pairs == [coordinates(k) for k in range(442)] and vertical(pairs) == MATCH,
            "Player and camera Y mismatch")
    require(all(rows[i]["xy"][0] == 3705 for i in range(342, 596)), "Different shaft X")
    require(all(rows[i]["camera"][0] == 3584 for i in range(342, 784)), "Camera column")
    require(all(rows[i]["free"] == 38 for i in range(318, 784)), "Occupied small slot")
    require(not any(r["child"] for r in rows.values()), "Palette actor appeared")
    shaft = [native_band(image, 0x05F094, step) for step in range(5)]
    require(all(r["bg"][2] == dict(shaft[0], firstWord=0) for r in rows.values()), "Row 6 changed")
    for d in range(320, 784):
        step = max(0, (d - 723)//15)
        for index, base in enumerate((0x05F134, 0x05F1D4)):
            expected = native_band(image, base, step)
            if 342 <= d < 723:
                expected["firstWord"] = 0
            require(rows[d]["bg"][index] == expected, "Unexpected boss palette")
    return rows, shaft


def eligible(marker, clock):
    """Project only the two masks onto the measured clock. Leave the RNG unmodified."""
    lower = [marker + k for k in range(1, 62) if (clock+k) % 8 == 0]
    upper = [marker + k for k in range(59) if (clock+k) % 16 == 0]
    later = [marker + k for k in range(1, 60) if (clock+k) % 16 == 0]
    return lower, upper, later


def floor(data):
    rows = {r["t"]: r for r in data["floor"]}
    require(list(rows) == list(range(2002, 2264)), "Floor coverage")
    seen = defaultdict(list)
    starts = []
    for t, r in rows.items():
        require(r["body"] == [3754, 442] and r["clock"] == (t-2014+3) % 256, "Marker clock")
        age = t-2014
        expected = []
        if 0 <= age <= 60:
            expected.append(dict(xy=[3688, 437], slot=0x1858, age=age, MarkedToRemove=age == 60, owned=age < 60))
        require(r["aux"] == expected, "Auxiliary slot")
        for e in r["sparks"]:
            require(e["Visible"] and e["owned"] != e["MarkedToRemove"], "Unexpected child status")
            slot = e["slot"]
            if not seen[slot] or not seen[slot][-1][1]["owned"]:
                starts.append((t, slot, *e["xy"]))
            seen[slot].append((t, e))
    require(min(r["free"] for r in rows.values()) == 35, "Pool pressure")
    require(starts == [(2027, 0x1878, 3688, 453), (2043, 0x1898, 3736, 437),
                       (2059, 0x1878, 3736, 437)], "Different children")
    for t, slot, x, y in starts:
        life = [(i, e) for i, e in seen[slot] if t <= i <= t+22]
        require([i for i, e in life] == list(range(t, t+23)), "Child visits")
        require([e["pose"] for i, e in life if e["owned"]] == POSES, "Different pose sequence")
        require(all(e["xy"] == [x, y] and e["owned"] == (i < t+22) for i, e in life),
                "Child moved or released at the wrong time")
    require(sum(map(len, seen.values())) == 69, "Unexpected children")
    return rows, starts


def check_native(image):
    """Regenerate the comparison interval from the independent CPU harness."""
    cpu = drop.verify(image, drop.replay(image))
    digest = vertical(cpu[t].world[1::2] for t in range(2490, 2932))
    require(digest == MATCH, "Different CPU positions")
    for t in range(2490, 2932):
        src = 0x05F094 + 32*min(4, (t-2490)//13)
        require(cpu[t].colors[3] == drop.shade(image, src), "Unexpected shaft row")
        require(cpu[t].world[1::2] == coordinates(t-2490), "Different CPU player/camera Y")
    return digest


def render(image, data):
    rows, shaft = comparison(image, data)
    window, starts = floor(data)
    lower, upper, later = eligible(2014, window[2014]["clock"])
    require([birth for birth, *_ in starts] == upper == later, "Unexpected upper schedule")
    records = []
    for i, row in enumerate(shaft):
        t = 342+13*i
        r = rows[t]
        records.append(f"| {t} | {t+2148} | {r['xy'][1]} | {r['camera'][1]} | {row['sum']} | "
                       f"{r['bg'][2]['sum']} | `{row['hash'][:12]}` |")
    lights = []
    for d in range(723, 784, 15):
        a, b, c = rows[d]["bg"]
        lights.append(f"| {d} | {d+2148} | {a['sum']} | {b['sum']} | {c['sum']} |")
    bursts = [f"| {t} | {t-2014} | `{window[t]['clock']:02X}` | `{slot:04X}` | {x}, {y} | {t+22} |"
              for t, slot, x, y in starts]
    return f"""# B275, B407 and B409 in the compiled X2 final route

The all-parts route in `{drop.HOST}`
leaves the shaft palette at its first step. The player and camera
Y readings match the CPU for every visit from the crossing at
2048 through the final arena light. The same run also places
Sigma after Zero in the drawing list. During the floor opening
only the upper of the two sources produces explosions.

## Reproduction

Use an existing .NET 9 Release build of `XSharp.Tests` within the
specified revision's source tree. Set `{BUILD}`
to its `bin/Release/net9.0` directory and `XSHARP_TEST_ROM_X2` to
the private USA image. From `tools/parity` run
`python -B -m unittest test_x2_sigma_descent_host`. Regenerate
with `python -B managed_x2_sigma_descent.py --write --compare-cpu`.
The extra switch reruns the [native route](b275-sigma-descent.md)
to verify the vertical motion digest and all 442 palette selections.

The probe verifies the assembly and portable symbol pairs,
{len(PATHS)+1} linked or compiled source documents and the stage 5
package SHA-256 `{drop.PACKAGE_HASH}`.
It uses the existing `PackagedStage` test fixture with original
slots and native camera bounds. The fixture uses memory graphics.
These are simulated ticks and palette reads. Screen pixels and
presentation timing remain open.

As in `X2FinalRouteTests.BothRoutesResolveTheTwoLowerEncounters`,
load variant `X2Final` at checkpoint zero with all three parts.
After 370 idle ticks, set X and the camera to (3410,440) and
(3282,272). Follow with 450 idle ticks. T starts at zero on the
next tick. Hold Right only in Waiting. Give the text HUD Start.
Zero reaches Done on T2307. D1 is the next tick. Hold Right for
D1–54 and leave movement neutral through Fight on D1368. Continue
to give the HUD Start. The probe never adds a palette, effect
or slot. Read all actors and color tables after each tick.

## B275. Align on the second crossing

The initial descent differs in schedule. The managed route
requests graphics set 15 at D318, enters Darken on D319 and
Descent on D320. A second request for 15 occurs at D453.
Both routes reach Y = 2051 with camera Y = 1923 on their
first visit across the second palette marker. X is 3705 in
XSharp and 3703 in the CPU run. The two positions stay inside
the same activation rectangle for 200 visits. On the next
visit both reach Y = 3201. Camera X is 3584. The small pool
has 38 of 40 slots free on D318–783. No palette actor named
`animations/palette-3B.json` appears on D1–1368.

For k = 0–441 from D342 or CPU visit 2490, integer player Y
is `min(3503, 2051 + floor((23k + 1) / 4))`. Camera Y is
`min(3328, player Y − 128)`. SHA-256 over player Y then camera Y
as two little-endian words per visit is the same for both
routes, `{MATCH}`. The first landing
in this interval is D595 or CPU visit 2743. This comparison
does not assume identical player X, subpixels, input duration
or identical actor scheduling before the crossing.

The trace checks the foreground and background independently.
For each band it takes the high five bits of the R, G and B
components and packs them in bits 0–4, 5–9 and 10–14. Index zero
of each band is recorded separately. In band 6 it is zero on
the host and `$1400` on the console. The table compares the
remaining 15 entries of band 6, indices 97–111. Each sum adds
their five-bit components. Digests cover all 30 little-endian
bytes. Only the first twelve hex digits are shown.

| D | CPU visit | Player Y | Camera Y | CPU sum | XSharp sum | CPU SHA-256 prefix |
|---:|---:|---:|---:|---:|---:|---|
{chr(10).join(records)}

Both XSharp copies match `{shaft[0]['hash']}`
on every tick D1–1368. The first discrepancy in the 15
entries is **D355**. The missing series matches the dynamic
`$33/3B` allocation failure control in the CPU probe through
its last sample at 2542. The native allocation succeeds in the
ordinary run. XSharp has 38 free slots on
both sides of the transition out of Darken.

The two boss bands provide a positive control. The first color
of each is `$1400` on D320–341, zero on D342–722 and `$1400`
again on D723–783. The other 15 entries in each band match the
expected source hashes from `$05:F134` and `$05:F1D4` including
step zero at setup. Their independent 15-tick interval is intact.

| D | CPU visit | Band 1 sum | Band 5 sum | XSharp band 6 sum |
|---:|---:|---:|---:|---:|
{chr(10).join(lights)}

Check the one-shot creation at the transition out of Darken in
`X2NeoSigma`. Preserve the later paired light calls. The
`PaletteAnimation.AdvanceSequence` implementation already has
a living-player gate and half-open spatial bounds. Verify the
small slot and its initial visit separately when connecting it.

## B407. Check layer insertion during both speeches

All 312 ticks T579–890 and all 426 ticks T1090–1515 report
the actors alive and visible. The probe verifies list membership
through `GetSprites(layer)[Priority]` for every entry.

| Actor | Host slot | Layer and plane | List index | ReleasedQueue | First speech | Second speech |
|---|---|---:|---:|---|---|---|
| Zero | `0DD8` | 0 | 2 | null | 3760, 441 | 3698, 442 |
| Projection | `1318` | 0 | 3 | null | 3784, 431 | 3784, 431 |
| X | — | 1 | 0 | null | 3632, 447 | 3632, 447 |

The [CPU and CX4 probe](b407-zero-sigma-order.md) uses a
different body slot, `$0D18`. Its Zero and Sigma origins agree.
`DrawWorldActors` and `RenderSnesSprites` in `SnesColorComposition.cs`
enumerate the layer in forward order. XSharp would submit Sigma
after Zero in these passes. In the native first speech Zero
wins 130 common opaque points. In the second speech the owners
do not overlap at opaque points. Check the original queue
selectors 2 and 4 at insertion. Update order alone cannot
establish drawing order.

## B409. Account for clock phase and ownership

T2014 is H, the marker. Zero is at (3754,442) and the sampled
clock is `$03`. T2075 is H+61, the transition to Farewell.
Applying the [native masks](b409-zero-floor-bursts.md) to
this clock predicts eight lower emissions on T{', T'.join(map(str, lower))}.
**None occurs**. Every active `X2EnemyExplosion` observed during
T2002–2263 belongs to the upper band. There are at least 35 free
small slots in every post-tick sample.

| T | Since H | Clock | Slot | X, Y | First tick without ownership |
|---:|---:|---|---|---|---:|
{chr(10).join(bursts)}

Each of the three holds a slot for 22 ticks and follows the
22 native pose indices. On the next tick the effect still
appears as Alive and Visible, with MarkedToRemove true and
the slot released. Count ownership using `Pool.TryGetOwner`.
Counting Alive alone adds a spurious 23rd tick.

The auxiliary `X2FinalEffect` at (3688,437) occupies `$1858`
from H through H+59. It starts with age zero. It is marked
and releases at H+60. The native producer decrements on H
and releases on H+59. The two upper windows both admit three
requests at this phase. Moving the clock low nibble to zero
would include H only on the native path. With low nibble five
the host window instead admits H+59. These two offsets are
mask projections. They were not injected into the running host.

Preserve the H+61 check on the lower path even though the
controller has changed phase. Check the upper producer's first
visit independently. A four-versus-three comparison across
fixtures with different clock phases would conflate two issues.
"""


def main():
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--compare-cpu", action="store_true")
    args = parser.parse_args()
    image = drop.asm.load_game("X2")
    if args.compare_cpu:
        check_native(image)
    report = render(image, trace(os.environ[BUILD]))
    if args.write:
        DEST.write_text(report, encoding="utf-8")
    else:
        print(report, end="")


if __name__ == "__main__":
    main()
