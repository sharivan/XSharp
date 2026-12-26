"""Compare the X3 reward selectors and all possible roll bytes with XSharp."""
from collections import Counter
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x3_drop_rows as cpu


DEST = asm.ROOT / "docs/parity/native-drop-rows"
FILES = (
    "XSharp.Enemies.X3/Enemies/Functional/X3WeaponDrops.cs",
    "XSharp/Engine/RNG.cs", "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs", "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharp/Engine/Entities/EntityFactory.cs", "XSharp/Engine/Entities/Items/Item.cs",
    "XSharp/Engine/Entities/Items/SmallHealthRecover.cs", "XSharp/Engine/Entities/Items/BigHealthRecover.cs",
    "XSharp/Engine/Entities/Items/SmallAmmoRecover.cs", "XSharp/Engine/Entities/Items/BigAmmoRecover.cs",
    "XSharp/Engine/Entities/Items/LifeUp.cs", "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/RayBitNativeDropTests.cs", "tools/parity/test_x3_drop_rows.py",
    "tools/parity/native_drop_rows.py",
)
ROWS = tuple("synthetic9" if n == 9 else f"row{n}" for n in range(11))
CASES = (*ROWS, "full", "last", "selectors")
CS_NAME = "DropRowsResearch.cs"
FILTER = "FullyQualifiedName~ResearchDropRows"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class DropRowsResearch
{
    const BindingFlags Hidden = BindingFlags.Static | BindingFlags.NonPublic;
    static readonly Type Picker = typeof(WallCancer).Assembly.GetType("XSharp.Enemies.X3.X3WeaponDrops", true)!;

    sealed class Attack(byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X3;
        public byte NativeWeaponIndex => column;
        public bool UsesOriginalWeaponDamage => true;
    }

    static void Save(string name, List<int[]> lines)
    {
        string dest = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(dest, name + ".json"), JsonSerializer.Serialize(lines));
    }

    [Fact]
    public void ResearchDropRows()
    {
        var roll = Picker.GetMethod("Roll", Hidden)!;
        Type[] kinds = [typeof(SmallHealthRecover), typeof(BigHealthRecover),
                        typeof(SmallAmmoRecover), typeof(BigAmmoRecover), typeof(LifeUp)];
        for (int sample = 0; sample <= 12; sample++)
        {
            // No literal producer of row 9 was found. Probe it explicitly as a control.
            byte row = (byte)(sample > 10 ? 1 : sample);
            int busy = sample == 11 ? 16 : sample == 12 ? 15 : 0;
            string key = sample switch { 9 => "synthetic9", 11 => "full", 12 => "last", _ => "row" + sample };
            using var host = new CommonEnemyIntegrationTests();
            var engine = BaseEngine.Engine;
            var prepare = typeof(CommonEnemyIntegrationTests).GetMethod("PrepareDropSheet",
                BindingFlags.NonPublic | BindingFlags.Instance)!;
            foreach (var kind in kinds) prepare.Invoke(host, [kind]);
            engine.UseOriginalObjectSlots = true;
            var pool = SnesObjectPoolController.X3StageObjects(engine).Pool;
            byte[] memory = new byte[8192];
            for (int i = 0; i < 16; i++)
            {
                int address = 0x1518 + i * 48;
                if (i < busy) memory[address + (i & 1)] = 1;
                memory[address + 4] = 0xA7;
                memory[address + 7] = 0x3D;
                memory[address + 11] = 0x6F;
            }
            pool.ImportInitialState(memory);
            var source = new Vector(FixedSingle.FromPixelsAndSubPixels(118, 0x3A),
                                    FixedSingle.FromPixelsAndSubPixels(72, 0x7F));
            List<int[]> lines = [];
            int draws = 0;
            engine.RNG.Advanced += (_, _) => draws++;
            for (int i = 0; i < 256; i++)
            {
                Assert.Equal(16 - busy, pool.FreeCount);
                int count = engine.Entities.Count;
                engine.RNG.UpdateSeed((ushort)(((171 * i) & 255) << 8));
                draws = 0;
                roll.Invoke(null, [engine, source, row]);
                Assert.Equal(1, draws);
                Assert.Equal(257 * i, (int)engine.RNG.Value);
                int id = 0, address = 0, x = 0, y = 0;
                if (engine.Entities.Count != count)
                {
                    Assert.Equal(count + 1, engine.Entities.Count);
                    var item = engine.Entities.OfType<Item>().Single(a => pool.TryGetOwnedSlot(a.Index, out _));
                    Assert.True(pool.TryGetOwnedSlot(item.Index, out var slot));
                    id = 1 + Array.IndexOf(kinds, item.GetType());
                    Assert.InRange(id, 1, 5);
                    address = slot.Address;
                    x = item.Origin.X.RawValue >> 8;
                    y = item.Origin.Y.RawValue >> 8;
                    // No actor updates. Release the reservation before the next independent draw.
                    pool.Release(item.Index, item.Origin);
                }
                int[] result = [i, i, id, address, x, y];
                if (lines.Count > 0 && lines[^1].Skip(2).SequenceEqual(result.Skip(2))) lines[^1][1] = i;
                else lines.Add(result);
            }
            Save(key, lines);
        }
    }

    [Fact]
    public void ResearchDropRowsSelectors()
    {
        using var host = new CommonEnemyIntegrationTests();
        var select = Picker.GetMethod("SelectRow", Hidden)!;
        List<int[]> lines = [];
        for (byte col = 0; col < 38; col++)
        {
            int[] row = new int[6];
            row[0] = col;
            var shot = new Attack(col);
            byte[] defaults = [0, 2, 3, 4, 5];
            for (int k = 0; k < defaults.Length; k++)
                row[1 + k] = (byte)select.Invoke(null, [shot, defaults[k]])!;
            lines.Add(row);
        }
        Save("selectors", lines);
    }
}
"""


DEFAULTS = (0, 2, 3, 4, 5)


def groups(samples):
    """Retain the slot and both subpixel coordinates in each inclusive interval."""
    result = []
    for i, *options in samples:
        if result and result[-1][2:] == options and i == result[-1][1] + 1:
            result[-1][1] = i
        else:
            result.append([i, i, *options])
    return result


def native():
    image = asm.load_game("X3")
    source = {name: groups(cpu.classify(image, row)) for row, name in enumerate(ROWS)}
    source["last"] = groups(cpu.classify(image, 1, busy=15))
    source["full"] = groups(cpu.classify(image, 1, busy=16))
    addresses = cpu.selected_rows(image)
    variants = []
    for default in DEFAULTS:
        choices = {addresses[site] for site, row in cpu.INDEXED.items() if row == default}
        if len(choices) != 1:
            raise ValueError("Indexed sites disagree for the same default")
        variants.append(choices.pop())
    source["selectors"] = [[i, *(rows[i] for rows in variants)] for i in range(38)]
    return source


def expand(rows):
    results = []
    for row in rows:
        if len(row) != 6 or any(type(v) is not int for v in row):
            raise ValueError("Expected six integers per reward interval")
        lo, hi, kind, slot, x, y = row
        if lo != len(results) or not lo <= hi < 256 or kind not in range(6):
            raise ValueError("Missing, duplicated or invalid reward interval")
        if kind == 0:
            if slot or x or y:
                raise ValueError("Empty result cannot reserve a slot or a position")
        elif slot not in cpu.POOL or min(x, y) < 0 or max(x, y) >= 1 << 24:
            raise ValueError("Invalid item reservation")
        if results and results[-1] == row[2:]:
            raise ValueError("Adjacent equal intervals need to be joined")
        results.extend([row[2:]] * (hi - lo + 1))
    if len(results) != 256:
        raise ValueError("Incomplete draw coverage")
    return results


def selectors(rows):
    visits.require_visits(rows, 38, 1 + len(DEFAULTS), 0)
    if any(v not in range(11) for line in rows for v in line[1:]):
        raise ValueError("Unexpected selected row")
    return [value for line in rows for value in line[1:]]


def analyze(source, measured):
    if set(source) != set(CASES) or set(measured) != set(CASES):
        raise ValueError("Expected all draw and selector cases")
    outcomes = {}
    for name in CASES:
        selector = name == "selectors"
        unpack = selectors if selector else expand
        native_rows, managed_rows = unpack(source[name]), unpack(measured[name])
        mismatch = [i for i, (a, b) in enumerate(zip(native_rows, managed_rows)) if a != b]
        first = None
        if mismatch:
            i = mismatch[0]
            first = dict(native=native_rows[i], managed=managed_rows[i])
            if selector:
                first.update(column=i // len(DEFAULTS), default=DEFAULTS[i % len(DEFAULTS)])
            else:
                first.update(roll=i)
        summary = dict(compared=len(native_rows), different=len(mismatch), first=first)
        if not selector:
            for side, rows in (("native", native_rows), ("managed", managed_rows)):
                counts = Counter(line[0] for line in rows)
                summary[side] = [counts[i] for i in range(6)]
        outcomes[name] = summary
    return outcomes


def documents(samples, observations, hashes=None):
    results = analyze(samples, observations)
    present = [name for name in ROWS if name != "synthetic9"]
    total = sum(results[name]["different"] for name in present)
    selector = results["selectors"]["different"]
    pool = results["full"]["different"] + results["last"]["different"]
    unused = results["synthetic9"]
    first = unused["first"]
    initial = "none" if not first else str(first["roll"])
    lines = []
    for i, name in enumerate(ROWS):
        data = results[name]
        title = f"{i} (synthetic)" if i == 9 else str(i)
        bins = " | ".join(map(str, data["native"]))
        lines.append(f"| {title} | {bins} | {data['different']} |")
    table = "\n".join(lines)
    message = f"""# X3 reward selection and slot admission

The CPU comparison uses the US revision and the managed comparison invokes
`X3WeaponDrops.SelectRow` and `Roll` directly. Neither side simulates a level.
The 25 literal long calls to `$04:D5E5` supply ten distinct row numbers.

- **Rows with producers** had {total} differences over 2,560 draw inputs.
- The indexed selector had {selector} differences over 190 distinct input pairs.
- With 15 or 16 occupied slots there were {pool} differences over 512 extra draws.
- **Synthetic row 9** had {unused["different"]} differences over 256 inputs.
  Its first differing byte was {initial}. No tested producer selects it.

## What the table counts

Each count is the number of draw bytes producing that native result in an
empty pool. Comparison also checks the slot address and both coordinates.
These counts do not estimate how frequently a running game draws each byte.

| Input row | Empty | Small health | Big health | Small ammo | Big ammo | Life | Differences |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{table}

The historical managed default applies row 0 to synthetic input 9. Native
row 9 has 255 empty results, then one small health. The direct synthetic
test of dispatch **result** 6 in [the allocator note](../native-code/x3/x3-shared-04d66f.md)
is a different control. No tested weight prefix generates result 6. In
particular, input row 6 produces only empty slots or extra lives.

## Reproduction and limits

1. `test_x3_drop_rows.selected_rows` executes the immediate arguments at
   14 sites and the conditional arguments at 11 sites with all 38 columns.
   The identical choices for repeated defaults collapse to 38 × 5 comparisons.
   Columns 13, 22 and 33 select row 7. Columns 7 and 16 select row 8.
   Every other tested column keeps the supplied default. The CPU reads
   `$1F2F` at the checked site. The managed fixture supplies an X3 attack
   of the same column. This does not establish when a live actor chooses
   its row relative to the final attack.
2. For byte i in 0..255, seed the RNG high byte with 171 × i modulo 256
   and the low byte with zero. Both tests check exactly one draw and
   end seed 257 × i. Compare the outcome of the actual CPU and managed
   allocators. The owner is at (118,72) plus fractions (58,127)/256.
   The native pool spans sixteen records from `$1518` at stride 48.
   A newly allocated pickup takes the destination fractions (167,61)/256.
   The last-vacancy and full controls use row 1, alternating occupied
   header words 1 and 256.
3. The historical .NET 9 fixture used prebuilt test assemblies, the
   CommonEnemyIntegrationTests memory sheets and original object slots.
   Release each reservation between draws. No physics, expiration, pickup,
   actor defeat, rendering or simultaneous allocation is measured.
4. Run `python -B tools/parity/native_drop_rows.py` with
   `XSHARP_TEST_ROM_X3` to replay the CPU comparison against the recording.
   Add `--compare-managed` for a clean managed run. Add `--write` to
   replace the recording after a fresh run.

Both CSV files have no header. The draw cases record the case, first and
last inclusive byte, item class (0..5 in table order), slot and X/Y in
1/256 pixels. The `selectors` case records the case, weapon column and
selected rows for default values 0, 2, 3, 4 and 5. All interval endpoints are checked.
"""
    docs = visits.pack(("X3",), FILES, CASES, observations, results, message, hashes)
    docs["native.csv"] = "".join(
        ",".join(map(str, (name, *row))) + "\n" for name in CASES for row in samples[name])
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
