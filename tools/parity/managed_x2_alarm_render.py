"""B227. Measure X2 stage 5 color-pass calls and replay the moving spotlight on the CPU."""
from collections import Counter
from dataclasses import dataclass
from pathlib import Path
import os
import json
from managed_clock_control import run_control
from managed_field_symbols import SANDBOX_CHECK, sandbox_documents
from native_x2_sigma_descent import HOST, PACKAGE_HASH
import annotated_routines as asm
from test_x2_bank01_pickups import foreground
from test_x2_centipede_alarm import fixed_color, transfer
from native_probe import Probe
from linux_movie_audit import require


DEST = asm.ROOT/"docs/parity/cloud-reviews/b227-alarm-render.md"
BUILD = "XSHARP_TEST_X2_SHAFT_BUILD"
PATHS = (
    "XSharp.Tests/PackagedStage.cs",
    "XSharp.Tests/NativeLevelAnimationTests.cs",
    "XSharp.Tests/SnesPassCapture.cs",
    "XSharp.Tests/LevelReaderTests.cs",
    "XSharp.Enemies.X2/Enemies/Functional/BleckerSpotlight.cs",
    "XSharp.Enemies.X2/Enemies/Functional/CentipedeAlarmActor.cs",
    "XSharp.Enemies.X2/Enemies/Functional/Blecker.cs",
    "XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerSearchlight.cs",
    "XSharp/Engine/BaseEngine.cs",
    "XSharp/Engine/CentipedeAlarmColor.cs",
    "XSharp/Engine/SnesColorComposition.cs",
    "XSharp/Engine/X2SearchlightWindow.cs",
    "XSharpShared/Graphics/Snes/SnesWindowColorFrame.cs",
)
PROGRAM = r"""
#nullable disable
#pragma warning disable CS0219
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using Moq;
using Moq.Protected;
using System.Runtime.InteropServices;
PREAMBLE
AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", directory + Path.DirectorySeparatorChar);
var testRoot = tests.GetType("XSharp.Tests.NativeLevelAnimationTests");
string root = (string)testRoot.GetProperty("Root", hidden).GetValue(null);
string filePath = Path.Combine(root, "XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel");
if (Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(filePath))) != Console.ReadLine())
    throw new InvalidDataException("Unexpected stage 5 package");
var type = tests.GetType("XSharp.Tests.PackagedStage");
var cap = tests.GetType("XSharp.Tests.SnesPassCapture");
void Case(StageVariant variant, int scale, bool jump)
{
    using var holder = (IDisposable)Activator.CreateInstance(type, true, true, true);
    var game = (BaseEngine)type.GetProperty("Game", instance).GetValue(holder);
    type.GetMethod("LoadX2", instance).Invoke(holder, new object[]{5, (ushort)0, true, variant});
    if (game.CurrentStage != 5 || game.X2FinalStage != (variant == StageVariant.X2Final))
        throw new InvalidDataException("Different stage variant");
    var tick = type.GetMethod("Tick", instance).CreateDelegate<Action<Keys>>(holder);
    var render = type.GetMethod("TickAndRender", instance).CreateDelegate<Action<Keys>>(holder);
    for (int t = 0; t < 370; t++) tick(Keys.NONE);
    var p = game.Player;
    p.GodMode = true;
    p.Origin = (730, 440);
    game.Camera.LeftTop = (602, 272);
    for (int t = 0; t < 100; t++) tick(Keys.NONE);
    int width = 256*scale, height = 224*scale;
    using var capture = (IDisposable)Activator.CreateInstance(cap, game, width, height, true);
    int reads = 0, writes = 0;
    var calls = Mock.Get(game).Invocations;
    var submitted = new List<string>();
    var samples = new List<int>();
    Mock.Get(game).Protected().SetupGet<bool>("SupportsSnesFixedWhite").Returns(true);
    cap.GetProperty("Read").SetValue(capture, (Action<ITexture,int[]>)((tex, pixels) =>
    {
        if (tex.Width != width || tex.Height != height || pixels.Length != width*height)
            throw new InvalidDataException("Read size mismatch");
        reads++;
        pixels[0] = unchecked((int)0xFF182038);
        var sprites = game.GetSprites(0).Concat(game.GetSprites(1));
        var drawn = calls.Reverse().TakeWhile(c => c.Method.Name != "SetRenderTarget").Reverse()
            .Where(c => c.Method.Name == "RenderSprite")
            .Select(c => sprites.FirstOrDefault(s => s.Alive && s.Visible &&
                ReferenceEquals(c.Arguments[1], s.Palette))?.GetType().Name ?? "other");
        submitted.Add(string.Join(",", drawn));
    }));
    cap.GetProperty("Upload").SetValue(capture, (Action<ITexture>)(tex =>
    {
        if (tex.Width != width || tex.Height != height)
            throw new InvalidDataException("Upload size mismatch");
        writes++;
        var surface = tex.LockRectangle();
        try { samples.Add(Marshal.ReadInt32(surface.DataPointer)); }
        finally { tex.UnlockRectangle(); }
    }));
    var colors = (SnesWindowColorFrame)typeof(BaseEngine).GetField("snesColor", instance).GetValue(game);
    for (int t = 0; t < 295; t++)
    {
        reads = writes = 0;
        submitted.Clear();
        samples.Clear();
        Keys keys = t < 118 ? Keys.RIGHT : Keys.NONE;
        if ((t >= 40 && t < 76) || (jump && t >= 125 && t < 162)) keys |= Keys.JUMP;
        render(keys);
        var source = game.Entities.OfType<Sprite>()
            .Where(s => s is IX2SpotlightColor && s.Alive && !s.MarkedToRemove)
            .Select(s => new { x = s.Origin.X.Floor(), y = s.Origin.Y.Floor(),
                s.ControllerPriority, s.Visible, red = ((IX2SpotlightColor)s).AlarmRed });
        var graphics = game.GetSprites(0).Concat(game.GetSprites(1))
            .Where(s => s.Alive && s.Visible && !s.IsWorldGeometry && s.OriginalObjectPalette is >= 4 and <= 7)
            .Select(s => new { kind = s.GetType().Name, plane = s.ObjectPlane, palette = s.OriginalObjectPalette });
        var windows = game.Entities.OfType<IX2SearchlightWindow>().Count();
        Console.WriteLine(JsonSerializer.Serialize(new { variant = variant.ToString(), scale, jump, t, reads, writes,
            submitted, samples, red = reads > 0 ? (int)colors.Red : -1, windows, x = p.Origin.X.Floor(),
            y = p.Origin.Y.Floor(), cx = game.Camera.LeftTop.X.Floor(), cy = game.Camera.LeftTop.Y.Floor(),
            source, graphics }));
    }
}
foreach (var path in new[]{StageVariant.Original, StageVariant.X2Final})
{
    Case(path, 1, true);
    Case(path, 4, false);
    Case(path, 4, true);
    GC.Collect();
}
""".replace("PREAMBLE", SANDBOX_CHECK)


def trace(build):
    build = Path(build).expanduser().resolve(strict=True)
    inputs = [*sandbox_documents(build, PATHS, revision=HOST), PACKAGE_HASH.upper()]
    return [json.loads(r) for r in run_control(build, PROGRAM, inputs, x2_gameplay=True, x2_enemies=True, moq=True)]


@dataclass(frozen=True)
class Sample:
    x: int
    y: int
    phase: int
    count: int
    alarm: int
    control: int
    raw: int
    red: int
    detected: bool
    tile: bool
    submitted: bool


def actor(image, frames):
    """Feed the host's integer player and camera path to the actual moving slot at $29:9975."""
    source = asm.read(image, 0x29E5F1, 8)
    y = int.from_bytes(source[1:3], "little")
    x = int.from_bytes(source[5:7], "little") & 0x1FFF
    require((source[0], x, y, source[3], source[4]) == (3, 825, 376, 85, 0), "Different placement")
    require(asm.read(image, 0x06A153, 4) == bytes((0, 255, 6, 14)), "Player descriptor")
    require(asm.read(image, 0x06D88F, 4) == bytes((0, 0, 16, 16)), "Light descriptor")
    p = foreground(image, 5)
    p.d = d = 0x0DD8
    for a, n in ((d, 1), (d+5, x), (d+8, y), (d+10, source[3]), (0x09D8, 0x0201),
                 (0x09F8, 0xA153), (0x09FF, 16)):
        p.put(a, n, 2)
    io = Probe(image, db=0, ix=16)
    output = []
    for t in range(-32, len(frames)):
        q = frames[max(t, 0)]
        for a, val in ((0x09DD, q["x"]), (0x09E0, q["y"]), (0x1E5D, q["cx"]), (0x1E60, q["cy"])):
            p.put(a, val, 2)
        p.put(0x09CC, (t+1) & 255)
        p.put(0xED, 0)
        p.put(d+14, p.byte(d+14) & 127)
        p.run(0x299975)
        require((p.d, p.db, p.m, p.ix, p.s) == (d, 6, 8, 8, 0x1FF), "Different processor state")
        if t < 0:
            continue
        submitted = bool(p.byte(0xED))
        require(not submitted or (p.byte(0xED), p.word(0x0840)) == (1, d), "Different OBJ submission")
        stores = transfer(p, io)
        require(stores[0] == (0x2131, p.byte(0xCA)), "Unexpected math selection")
        r, g, b = fixed_color([value for a, value in stores if a == 0x2132])
        require((r, g, b) == (p.byte(0xCB) & 31, 0, 0), "Different fixed color")
        output.append(Sample(p.word(d+5), p.word(d+8), p.byte(d+1), p.byte(d+0x33), p.byte(0x1F57),
                             p.byte(0xCA), p.byte(0xCB), r, 0x2999FF in p.trace, 0x08CB5C in p.trace, submitted))
    return output


def pixel(red):
    level = min(31, 3+red)
    return 0xFF002139 | ((level << 3 | level >> 2) << 16)


def payload(scale, passes):
    """One 32-bit transfer each way at the requested scale, excluding staging."""
    return 256*224*scale*scale*8*passes


def group(data):
    cases = {}
    for r in data:
        key = (r["variant"], r["scale"], r["jump"])
        cases.setdefault(key, []).append({k: v for k, v in r.items() if k not in ("variant", "scale", "jump")})
    keys = {(path, scale, jump) for path in ("Original", "X2Final")
            for scale, jump in ((1, True), (4, True), (4, False))}
    require(set(cases) == keys, "Unexpected stage, target or input")
    for (_, _, jumping), rows in cases.items():
        require([r["t"] for r in rows] == list(range(295)), "Incomplete sample window")
        require(rows == cases["Original", 4, jumping], "Routes or scales disagree")
    return cases


def compare(image, data):
    cases = group(data)
    native = {}
    for hit in (False, True):
        frames = cases["Original", 4, hit]
        reference = native[hit] = actor(image, frames)
        for t, (r, q) in enumerate(zip(frames, reference, strict=True)):
            require(r["windows"] == 0 and len(r["source"]) == 1, "Different stage 5 light count")
            light = r["source"][0]
            require((light["x"], light["y"], light["Visible"]) == (q.x, q.y, q.submitted),
                    f"Different sweep or OBJ list on {t}")
            require(q.detected == q.tile == (hit and t == 131), f"Different contact on {t}")
            require(q.alarm == int(hit and 131 <= t < 260), "Different shared alarm")
            require(q.control == (19 if hit and t >= 131 else 0), "Different native color gate")
            red = (t-132) & 31 if hit and 132 <= t < 260 else 0
            require(light["red"] == (red if hit and 131 <= t <= 260 else None), "Unexpected host red writer")
            require(bool(red) == bool(q.red), "Gate mismatch")
            n = 3 if red else 0
            require((r["reads"], r["writes"], r["red"]) == (n, n, red or -1), "Different pass count")
            require([value & 0xFFFFFFFF for value in r["samples"]] == [pixel(red)]*n,
                    "Unexpected synthetic sample")
            expected = [dict(kind="Blecker", plane=0, palette=7)]
            if q.submitted:
                expected.append(dict(kind="BleckerSpotlight", plane=0, palette=6))
            require(r["graphics"] == expected, "Different eligible sprites")
            names = "Blecker,BleckerSpotlight" if q.submitted else "Blecker"
            require(r["submitted"] == (["", names, ""] if red else []), "Different middle layer")
    return cases, native


def render(image, data):
    cases, native = compare(image, data)
    active = cases["Original", 4, True]
    groups = []
    for (route, scale, hit), frames in sorted(cases.items()):
        reads = sum(r["reads"] for r in frames)
        writes = sum(r["writes"] for r in frames)
        gated = sum(bool(r["reads"]) for r in frames)
        groups.append(f"| {route} | {scale}× | {'Yes' if hit else 'No'} | {gated} | {reads} | {writes} | "
                      f"{payload(scale, reads)/2**20:g} |")
    observed = []
    for t in (130, 131, 132, 133, 149, 150, 163, 164, 181, 213, 245, 259, 260, 261):
        r = active[t]
        q = native[True][t]
        level = r["source"][0]["red"]
        observed.append(f"| {t} | {r['y']} | {q.x} | {int(q.submitted)} | {q.phase} / {q.count} | "
                        f"{q.raw} | {q.red} | {'—' if level is None else level} | {r['reads']} |")
    mismatch = [r["t"] for r, q in zip(active, native[True]) if (r["source"][0]["red"] or 0) != q.red]
    require(mismatch == [start+i for start in (150, 182, 214, 246) for i in range(14)], "Color intervals")
    owners = Counter(tuple(r["submitted"]) for r in active if r["reads"])
    return f"""# B227. Centipede and Final Stage each complete three passes per red frame

The first moving light in stage 5 is a sprite. Its sweep alone
triggers **zero color readbacks** in both tested routes. The
red alarm adds three reads and three uploads on each of 124
rendered ticks. At 4× this represents **21 MiB per active tick**
of 32-bit pixel data in the two directions. The count comes from
the actual XSharp layer dispatch in `{HOST}`.

## Six renders of the first corridor

This test follows [B62's isolated color check](b62-centipede-alarm.md)
and its [software pass measurements](b62-alarm-passes.md).
Here the level package, number of writers, eligible sprites and
number of passes are observed together. The host uses
`PackagedStage` with stored sprite frames, original slots, native
camera bounds and `SnesPassCapture` with a logical blend target.
The fixed-white capability is enabled as on the DX9 host.

For each route load stage 5, checkpoint zero in level test.
After 370 neutral updates, enable GodMode, set player (730,440)
and camera (602,272) and run 100 more neutral updates. Keep
the stage actors under ordinary control. Call `TickAndRender`
on T0–294 with Right held on T0–117 and Jump on T40–75.
Only the contact runs also hold Jump on T125–161. On this jump
X rises into the moving light
at T131. Without the second jump the light keeps moving and
all 295 ticks complete without a color pass.

| Route | Scale | Second jump | Active ticks | Reads | Uploads | Combined MiB |
|---|---:|---|---:|---:|---:|---:|
{chr(10).join(groups)}

Each read and upload is checked for the entire target size,
256 × 224 or 1024 × 896. The physical target remains selected
for the alarm even with a 256 × 224 blend target present.
The test supplies zeroes and a single opaque probe word
`$FF182038` on readback. It reads that word back from the
uploaded texture after CPU color composition. All three calls
on every active tick produce the expected five-bit result for
the host's own red setting. The mock captures calls without a
GPU. The MiB figures are calculated as width × height × 4 × 2
per completed pair. They exclude staging, texture padding and
drawing. No estimate of Windows frame time follows.

## What each pass contains

* None of the {len(data):,} rendered ticks contains an
  `IX2SearchlightWindow` entity. That projection path is used by
  `SeaCanthllerSearchlight`. Here `BleckerSpotlight` is an
  `IX2SpotlightColor` writer. The presence of a moving light
  does not by itself identify the window path.
* `RenderStageColor` first finishes the combined lower maps.
  The middle pass covers one uninterrupted run of plane 0
  sprites. The last finishes the upper foreground. The trace
  identifies sprite submissions by palette reference between
  the latest render-target switch and the readback. The first
  and last passes have no sprite submissions.
* In the middle pass the block uses OBJ palette 7 on all 124
  active ticks. It is alone on {owners["", "Blecker", ""]} of them.
  On the other {owners["", "Blecker,BleckerSpotlight", ""]}, the light with
  palette 6 follows in the same pass. The eligible sprite list is unchanged
  between the two stage variants. The alternating visibility
  changes the number of sprite submissions without opening
  another pass.
* `SnesWindowColorFrame.FixedWhiteAddition` requires math
  enable `$37` and equal components. The alarm's `$13` and
  red-only settings take the general path in `FinishSnesPass`.
  `DX9Engine.ReadSnesColorPixels` lines 57–70 call
  `GetRenderTargetData` for that path. This last link is a
  source check. The capture measures the calls up to the
  readback and the subsequent uploads using memory textures.

## Moving-source CPU control

The [actor listing](../native-code/x2/x2-actor-blecker-spotlight.md)
and [visibility lists](../native-code/x2/x2-service-00d834.md)
cover the full routines. This replay supplies each measured
integer player and camera position to the X2 USA CPU harness
on the original stage 5 foreground. It exercises just the
moving actor, its dependencies and the fixed-color stores.
It does not simulate a second player or replay movie input.

Start type 3 ID `$55` route 0 from `$29:E5F1`, ROM `$14E5F1`,
at (825,376). Use D = `$0DD8`, DBR = `$06`, 8-bit accumulator
and index registers. Supply 32 preliminary visits with the
T0 coordinates to align the measured sweep. Use `T + 1`
modulo 256 for `$09CC` to align the observed draw parity.
Clear the list count and presentation bit before each visit.
The resulting X and Y and selector 8 submission match the
host on all 295 ticks with the jump and all 295 without it.

The player descriptor at `$06:A153` (ROM `$032153`) has offsets
(0,−1) and radii (6,14). The light at `$06:D88F` (ROM
`$03588F`) has zero offsets and radii (16,16). At T130 the
player's top is 393 and the light ends at 392. At T131 X is
at (837,404), camera (709,280), and the light at (819,376).
The CPU passes the overlap and foreground tests on that visit.
It freezes the remaining sweep count at 49 until T261.

| T | Player Y | Light X | OBJ | Phase / sweep count | Raw `$CB` | CPU red | XSharp red | Reads |
|---:|---:|---:|---:|---|---:|---:|---:|---:|
{chr(10).join(observed)}

A dash means no host write. The shared native alarm clears on
T260. The harness leaves `$CA` at `$13` with red zero. During
recovery the first difference is T150, on the nineteenth visit
after detection. The host and CPU reds differ on {len(mismatch)}
ticks. The active versus inactive decision agrees throughout.
The other eligible sprites in this test never divide the single
OBJ run. More complex rooms can split it.

| SNES | Headerless ROM | M/X | Instruction | Role |
|---|---|---|---|---|
| `29:99C3` | `1499C3` | 8/16 | `JSL $08D865` | Test the player receiver with X = $09D8. Carry clear misses. |
| `29:99E5` | `1499E5` | 8/8 | `JSL $08CB5C` | Query the player tile. An exact $0F rejects. |
| `29:99FF` | `1499FF` | 8/8 | `INC $1F57` | Start the shared alarm before returning to presentation. |
| `29:9A84` | `149A84` | 8/8 | `BNE $29:9A8E` | A masked value other than one bypasses the full timer reload. |
| `29:9A96` | `149A96` | 8/8 | `STA $CB` | Store the whole channel byte. Later port writes select its red component. |
| `29:9AB5` | `149AB5` | 8/8 | `JSL $00D859` | Offer the recovering light on odd sums of clock and route. |
| `00:D88C` | `00588C` | 8/8 | `JMP ($D88F,X)` | Selector 8 leads to $00:D904 and appends D to $0840 with count $ED. |

## Reproduction and next measurement

Set `{BUILD}` to the pinned build's
`XSharp.Tests/bin/Release/net9.0` directory in its source tree
and `XSHARP_TEST_ROM_X2` to the private USA image. The probe
checks {len(PATHS)+1} linked or compiled sources against the portable symbols
and verifies the [stage package](b275-sigma-descent.md).
From `tools/parity` run `python -B -m unittest test_x2_alarm_render`
or regenerate with `python -B managed_x2_alarm_render.py --write`.

For the reported slowdown compare the second jump with its
control at the same camera. Time the three DX9 reads separately
from the managed transfers, color operation, draw calls and
present. The moving-only interval still needs Windows profiling
if it is slow with zero readbacks. Preserve the alternating
light and block order and check the color discrepancy separately.
"""


if __name__ == "__main__":
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    report = render(asm.load_game("X2"), trace(os.environ[BUILD]))
    if args.write:
        DEST.write_text(report, encoding="utf-8")
    else:
        print(report, end="")
