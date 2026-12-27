"""X1 checkpoint falls in standard and strict player physics."""
import json
import re
import sys
from zipfile import ZipFile

import annotated_routines as asm
import native_visit_reports as visits
from native_probe import Probe
import test_x1_spawn_delay as spawn


DEST = asm.ROOT / "docs/parity/native-spawn-delay"
PACKAGES = {s: f"XSharp.LevelSandbox/Assets/Levels/X1/{s:02d}.xlevel" for s in (0, 6, 7, 11)}
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs", "XSharp/Engine/World/Layout.cs", "XSharp/Engine/World/Scene.cs",
    "XSharp/Engine/World/Block.cs", "XSharpShared/Engine/Collision/CollisionData.cs",
    "XSharpShared/Engine/Consts.cs", "XSharpShared/Engine/Functions.cs", "XSharpShared/Engine/PlayerPhysicsProfile.cs",
    "XSharpShared/Engine/MegaManXPhysicsProfile.cs", "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
    "XSharpShared/Math/Fixed/FixedSingle.cs", "XSharpShared/Math/Fixed/Geometry/Vector.cs",
    "XSharp.Tests/LadderGapPhysicsTests.cs", *PACKAGES.values(),
    "tools/parity/native_probe.py", "tools/parity/annotated_routines.py", "tools/parity/native_checkpoints.py",
    "tools/parity/native_layouts.py", "tools/parity/test_x1_bank81_effects.py",
    "tools/parity/test_x1_bank82_successors.py", "tools/parity/test_x1_boss_victory.py",
    "tools/parity/test_x1_stage_admission.py", "tools/parity/test_x1_player_stagger.py",
    "tools/parity/test_x1_spawn_delay.py", "tools/parity/native_spawn_delay.py",
)
CS_NAME = "SpawnDelayResearch.cs"
FILTER = "FullyQualifiedName~ResearchSpawnDelay"
COLUMNS = ("tick", "dx256", "dy256", "vy256", "counter", "world", "support", "substate")
GUARD = {(0, 0): 14, (6, 0): 8, (6, 1): 8, (6, 2): 8, (7, 0): 8, (7, 1): 18, (7, 2): 8, (11, 5): 12}


def _key(stage, index, delay, full, strict):
    return f"spawn_delay_{stage}_{index}_{delay}_{full}_{strict}"


SCENARIOS = {_key(s, i, d, full, strict): (s, i, d, full, strict)
             for (s, i), guard in GUARD.items() for d in (guard, 0)
             for full in (0, 1) for strict in (0, 1)}
CASES = tuple(SCENARIOS)

FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class SpawnDelayResearch
{
    const BindingFlags Local = BindingFlags.NonPublic | BindingFlags.Instance;

    [Theory]
    [InlineData(0, 0, 14, 14, 0, "24:52,25:53,26:53,27:59,28:59,29:59")]
    [InlineData(6, 0, 8, 18, 0, "6:59,7:59,8:59,30:59,31:59,32:59")]
    [InlineData(6, 1, 8, 8, 0, "0:59,1:59,2:59,3:59,4:59,5:59,15:59,16:59,17:59,18:59,19:59,20:59")]
    [InlineData(6, 2, 8, 14, 0, "0:59,1:59,2:59,3:59,4:59,5:59,6:59,7:59,8:59,9:59,10:59,11:59,12:59,13:59,14:59,24:59,25:59,26:59,27:59,28:59,29:59")]
    [InlineData(7, 0, 8, 20, 0, "12:59,13:59,14:59,33:59,34:59,35:59,36:59,37:59,38:59")]
    [InlineData(7, 1, 18, 22, 0, "15:59,16:19,17:59,19:18,22:18,25:18,36:59,37:59,38:59,39:59,40:59,41:59")]
    [InlineData(7, 2, 8, 12, 0, "9:59,10:59,11:59,21:59,22:59,23:59")]
    [InlineData(11, 5, 12, 18, 0, "0:59,1:59,2:59,3:59,4:59,5:59,6:59,7:59,8:59,9:59,10:59,11:59,12:59,13:59,14:59,15:59,16:59,17:59,18:59,19:59,20:59,30:59,31:59,32:59,33:59,34:59,35:59")]
    public void ResearchSpawnDelay(int stage, int point, int guard, int floorTick, int offset, string terrain)
    {
        foreach (int profile in new[] { 0, 1 })
        foreach (int delay in new[] { guard, 0 })
        foreach (bool full in new[] { false, true })
        {
            using var host = new LadderGapPhysicsTests();
            var engine = BaseEngine.Engine;
            engine.PlayerPhysics = profile == 0 ? PlayerPhysicsProfile.MegaManX : PlayerPhysicsProfile.MegaManXStrict;
            var cells = new Dictionary<int, int>();
            if (full)
                for (int k = 0; k < 3 * (floorTick / 2 + 3); k++) cells[k] = 0;
            foreach (string item in terrain.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                var values = item.Split(':').Select(int.Parse).ToArray();
                cells[values[0]] = values[1];
            }
            foreach (var (key, value) in cells)
            {
                int x = 112 + key % 3 * 16;
                int y = 128 + key / 3 * 16;
                engine.World.ForegroundLayout.AddMap((x, y), (CollisionData)value);
            }
            var start = new Vector(128 + offset, 128);
            LadderGapPhysicsTests.Probe player = engine.Entities.Create<LadderGapPhysicsTests.Probe>(new { Origin = start });
            object Call(string name, params object[] args) => player.GetType().GetMethod(name, Local)!.Invoke(player, args)!;
            Call("Prepare", engine.PlayerPhysics);
            player.Origin = start;
            Call("BeginTeleport", (byte)delay);
            var rows = new List<int[]>();
            var timer = typeof(Player).GetField("spawnCollisionUpdatesRemaining", Local)!;
            for (int tick = 0; tick <= floorTick + 1; tick++)
            {
                if (tick > 0)
                    Call("Tick", Keys.NONE, true);
                int x = (player.Origin.X - start.X).RawValue / FixedSingle.FromSubpixels(1).RawValue;
                int y = (player.Origin.Y - start.Y).RawValue / FixedSingle.FromSubpixels(1).RawValue;
                int vy = player.Velocity.Y.RawValue / FixedSingle.FromSubpixels(1).RawValue;
                rows.Add([tick, x, y, vy, Convert.ToInt32(timer.GetValue(player)),
                    player.CheckCollisionWithWorld ? 1 : 0, player.Landed ? 1 : 0,
                    player.State == PlayerState.SPAWN ? 2 : player.State == PlayerState.SPAWN_END ? 4 : 0]);
                if (player.State != PlayerState.SPAWN)
                    break;
            }
            var file = $"spawn_delay_{stage}_{point}_{delay}_{(full ? 1 : 0)}_{profile}.json";
            File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!, file),
                JsonSerializer.Serialize(rows));
        }
    }
}
"""


def _check(value, why):
    if not value:
        raise ValueError(why)


def _fixture_cells():
    """Check the actual test inputs, including their staging in the translated world."""
    pattern = r'\[InlineData\((\d+), (\d+), (\d+), (\d+), (\d+), "([\d,:]+)"\)\]'
    cells = {}
    for s, i, guard, floor, offset, values in re.findall(pattern, FIXTURE):
        key = int(s), int(i)
        _check(key not in cells and int(guard) == GUARD.get(key) and
               int(floor) == spawn.CONTACT[key[0]][key[1]] and int(offset) == 0, f"Bad checkpoint case {key}")
        grid = [0] * (3 * (int(floor) // 2 + 3))
        for item in values.split(","):
            n, value = map(int, item.split(":"))
            _check(0 <= n < len(grid) and not grid[n] and 0 < value <= 255, f"Bad material at {key} index {n}")
            grid[n] = value
        cells[key] = grid
    _check(set(cells) == set(GUARD), "Wrong set of managed checkpoint strips")
    return cells


def _package(stage):
    # Material zero is significant even in a map with no visible tiles.
    with ZipFile(asm.ROOT / PACKAGES[stage]) as z:
        def read(key):
            return json.loads(z.read(key))

        _check(read("level.json")["checkpointTeleportTimers"] is True, "Timer opt-in missing")
        cp = {r["id"]: r for r in read("checkpoints/checkpoints.json")}
        front = next(r["scenes"] for r in read("layouts/layouts.json") if r["name"] == "ForegroundLayout")
        scenes = {r["id"]: r["blocks"] for r in read("scenes/scenes.json")}
        blocks = {r["id"]: r for r in read("blocks/blocks.json")}
        maps = {r["id"]: r["collision"] for r in read("tilemaps/ForegroundTilemap.json")["maps"]}

    def material(x, y):
        scene = front[y // 256][x // 256]
        block = scenes[scene][y // 32 % 8][x // 32 % 8]
        _check(blocks[block]["tilemap"] == "ForegroundTilemap", "Unexpected terrain source")
        index = blocks[block]["maps"][y // 16 % 2][x // 16 % 2]
        _check(min(scene, block, index) >= 0, f"Missing map at X1/{stage:02X} ({x},{y})")
        return index, maps[index]

    return cp, material


def _verify_strip(seed, cp, material, point, grid):
    """Compare all three columns in ROM, package and the managed test."""
    x0, y0 = (seed.word(spawn.P + n) for n in (5, 8))
    stage = seed.byte(0x1F7A)
    expected = (x0, y0, GUARD[stage, point])
    row = cp[point]
    _check((int(row["spawn"]["x"]), int(row["spawn"]["y"]), row["teleportCollisionDelay"]) == expected and
           seed.byte(spawn.P + 0x64) == expected[2], f"Seed mismatch at {stage}/{point}")
    p = Probe(seed.image, db=0x86, d=0x0E68)
    p._ram = seed._ram.copy()
    ids = []
    for n, value in enumerate(grid):
        x = x0 + (n % 3 - 1) * 16
        y = y0 + n // 3 * 16
        p.put(p.d + 5, x, 2)
        p.put(p.d + 8, y, 2)
        p.put(p.d + 0x29, 0, 2)
        p.run(0x8490A0)
        index, packaged = material(x, y)
        _check(packaged == value == p.a & 255, f"Different material at X1/{stage:02X} ({x},{y})")
        ids.append(index)
    return ids


def _sample(rows, seed):
    x0, y0 = (seed.word(spawn.P + n) * 256 for n in (5, 8))
    # The checkpoint, not the first post-terrain sample, defines displacement.
    return [[r["t"], r["x"] - x0, r["y"] - y0, r["vy"], r["wait"], r["checked"],
             int(bool(r["support"] & 4)), r["sub"]] for r in rows]


def native():
    image = asm.load_game("X1")
    cells = _fixture_cells()
    result = {}
    for s in PACKAGES:
        base = spawn.foreground(image, s)
        cp, material = _package(s)
        for (stage, point), guard in GUARD.items():
            if stage != s:
                continue
            seed = spawn._initialize(base, point)
            _verify_strip(seed, cp, material, point, cells[s, point])
            for delay in (guard, 0):
                c = spawn.CONTACT[s][point]
                if not delay:
                    c = spawn.EARLY.get((s, point), c)
                rows = spawn._timeline(seed, delay=None if delay else 0, limit=c + 2)
                _check(len(rows) == c + 2 and rows[-1]["sub"] == 4 and rows[-2]["sub"] == 2 and
                       rows[-2]["support"] & 4, f"Wrong landing in {s}/{point}")
                result[s, point, delay] = _sample(rows, seed)
    return result


def _summary(rows, guard, limit):
    _check(2 <= len(rows) <= limit + 2, "Truncated or excessive trace")
    visits.require_visits(rows, len(rows), len(COLUMNS), first=0)
    for t, x, y, speed, timer, enabled, hit, step in rows:
        _check(x == 0 and -256 <= y <= 256 * 224 and 0 <= speed <= 2048 and
               0 <= timer <= guard and enabled in (0, 1) and hit in (0, 1) and step in (2, 4),
               f"Invalid spawn sample on tick {t}")
        _check(step == 2 or t == len(rows) - 1, "Past first landing step")
    _check(rows[-1][7] == 4 or len(rows) == limit + 2, "Missing last tick")
    return dict(samples=len(rows), firstWorld=next((r[0] for r in rows if r[5]), None),
                firstFloor=next((r[0] for r in rows if r[6]), None),
                firstLanding=next((r[0] for r in rows if r[7] == 4), None),
                finalY256=rows[-1][2], finalVY256=rows[-1][3])


def analyze(samples, observed):
    _check(set(samples) == {(s, i, d) for s, i, d, _, _ in SCENARIOS.values()} and set(observed) == set(CASES),
           "Incomplete spawn comparison")
    result = {}
    for key, (s, i, d, full, strict) in SCENARIOS.items():
        a, b = samples[s, i, d], observed[key]
        limit = spawn.CONTACT[s][i]
        native_row = _summary(a, d, limit)
        managed_row = _summary(b, d, limit)
        paired = list(zip(a, b))
        different = [r[0] for r, q in paired if r != q]
        result[key] = dict(stage=s, point=i, delay=d, layout="explicit" if full else "sparse",
                           profile="x1-strict" if strict else "x1",
                           native=native_row, managed=managed_row, paired=len(paired),
                           firstDifference=different[0] if different else len(paired) if len(a) != len(b) else None,
                           differentPairedTicks=len(different), unpairedTicks=abs(len(a) - len(b)),
                           fields={c: sum(r[j] != q[j] for r, q in paired) for j, c in enumerate(COLUMNS)})
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)

    def show(t):
        return "—" if t is None else str(t)

    lines = [
        "# X1 checkpoint collision timing", "",
        "The last decrement can reopen terrain in the same update. With the recorded "
        "checkpoint delays and explicit empty cells, all eight strict-profile traces "
        "match the original through entry to the landing animation. Standard X1 enables "
        "the terrain check one update later on all eight.", "",
        "## Checkpoints with the recorded delay and all cells present", "",
        "Each triple gives the first world check, the first floor bit and the start of "
        "the landing pose. Distances are vertical pixels from the checkpoint. The "
        "last column compares standard X1 to the original at the end of the first "
        "update on which the original checks terrain.", "",
        "| Stage / point | Delay | Original | x1-strict | x1 | Y at expiry, original / x1 |",
        "|---|---:|---|---|---|---|",
    ]

    def triple(item):
        return " / ".join(show(item[name]) for name in ("firstWorld", "firstFloor", "firstLanding"))

    for (s, i), d in GUARD.items():
        strict, normal = (_key(s, i, d, 1, profile) for profile in (1, 0))
        native_row = result[strict]["native"]
        ys = f"{samples[s, i, d][d][2] / 256:g} / {observations[normal][d][2] / 256:g}"
        lines.append(f"| {s:02X}/{i} | {d} | {triple(native_row)} | {triple(result[strict]['managed'])} "
                     f"| {triple(result[normal]['managed'])} | {ys} |")
    lines.extend([
        "", "The two entries that land on the last decrement are 00/0 and 06/1. At t14 "
        "and t8 respectively, standard X1 descends one pixel farther. Its next tick "
        "clamps to the same height with vertical velocity zero. The original and "
        "x1-strict retain +8 pixels per update. In the remaining six, standard X1 "
        "starts the landing animation on contact, one visit earlier.", "",
        "## Why a missing map matters", "",
        "The only sparse-layout differences with the recorded delays and x1-strict "
        "are below. All three foot probes leave a solid cell on the final decrement. "
        "The next cell exists with collision code zero in each Sandbox package. "
        "The map number is decimal, including the valid map zero. The synthetic "
        "sparse case omits every cell of material zero. A dash means no pose "
        "transition within the paired test window.", "",
        "| Stage / point | Old map | Next map | All cells, x1-strict | Sparse, x1-strict | Sparse last Y |",
        "|---|---:|---:|---|---|---:|",
    ])
    for (s, i), d in GUARD.items():
        strict, sparse = (_key(s, i, d, flag, 1) for flag in (1, 0))
        if observations[strict] == observations[sparse]:
            continue
        cp, field = _package(s)
        x, y = (int(cp[i]["spawn"][axis]) for axis in ("x", "y"))
        old, new = [field(x, y + tick * 8 + 16)[0] for tick in (d - 1, d)]
        a, b = result[strict]["managed"], result[sparse]["managed"]
        lines.append(f"| {s:02X}/{i} | {old} | {new} | {triple(a)} | {triple(b)} | {b['finalY256'] / 256:g} |")
    lines.extend([
        "", "Player.DoPhysics checks whether the old foot is in a solid block and "
        "the next map explicitly reports a nonsolid material. With a missing map, "
        "the nullable comparison to false fails. This reproduces an early catch "
        "in the sparse harness. The corresponding packaged cells are present.", "",
        "## Inputs and limits", "",
        "The 8 checkpoint strips cross two delays, two terrain representations and "
        "two player profiles. A zero delay is a separate forced control, including "
        "cases that begin embedded in terrain. The original's late pass can detect "
        "that floor on t0. The managed t0 is the state after BeginTeleport, before "
        "any Tick. These controls do not describe a new route to the checkpoint.", "",
        "The CPU measurement uses the original foreground, the checkpoint address "
        "at $80:E6A4, player entry at $81:8136 and terrain at $81:9D5D. "
        "[Action $22](../native-code/x1/x1-shared-8189f0.md) documents the device "
        "boundary and the separate active-player test. Each checkpoint seed stops "
        "before $81:8246. Tick zero initializes script $47. Subsequent ticks integrate "
        "until contact. The next player prologue reads the saved support bit. "
        "The harness ends on entry to step 4.", "",
        "The managed fixture reuses LadderGapPhysicsTests.Probe. Each run creates "
        "a fresh player at (128,128), with an integer translation that preserves "
        "the map grid. The three-column strip starts one cell left of the "
        "checkpoint and extends one row below the expected floor. Every material "
        "is checked against $84:90A0, the package layout and the supplied test values. "
        "The fixture calls Tick with no keys and animation enabled. It stops "
        "at the first SPAWN_END or one update after the normal guarded floor tick. "
        "This excludes later animation duration, actor contacts, changing terrain, "
        "campaign setup and visual timing.", "",
        "## Reading the records", "",
        "Case names in `managed.csv` end in decimal stage, checkpoint, delay, "
        "complete-layout flag and strict-profile flag. `native.csv` omits the final "
        "two flags because all four managed variants share the same CPU measurement. "
        "The columns after the case name are " + ", ".join(COLUMNS) + ". "
        "X and Y are relative subpixels. Down is positive. The world flag is the "
        "late terrain call on the CPU and CheckCollisionWithWorld on the managed "
        "side. Support is bit 2 of +$2B or Landed. SPAWN and SPAWN_END map to "
        "2 and 4. `comparison.json` separates unpaired ticks from differences "
        "between observations at the same tick.", "",
        "## Reproduction", "",
        "Set XSHARP_TEST_ROM_X1 to the approved private image. A fresh managed "
        "comparison requires .NET 9.", "",
        "~~~sh",
        "python -B tools/parity/native_spawn_delay.py",
        "python -B tools/parity/native_spawn_delay.py --compare-managed",
        "python -B tools/parity/test_x1_spawn_delay.py --complete",
        "python -B -m unittest discover -s tools/parity -p 'test_native_spawn_delay.py'",
        "~~~",
    ])
    docs = visits.pack(["X1"], FILES, CASES, observations, result, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS], (
        [f"spawn_delay_{s}_{i}_{d}", *r] for (s, i, d), rows in samples.items() for r in rows))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
