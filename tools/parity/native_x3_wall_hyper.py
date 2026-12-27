"""Compare X3 wall Hyper Charge against controlled weapon-pool reservations."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x3_wall_hyper as cpu


DEST = asm.ROOT / "docs/parity/native-x3-wall-hyper"
FILES = (
    "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/PlayerArmFiring.cs",
    "XSharp/Engine/Entities/PlayerBusterCharge.cs", "XSharp/Engine/Entities/PlayerX3HyperCharge.cs",
    "XSharp/Engine/Players/SnesBusterChargeControl.cs", "XSharp/Engine/NativeHyperCharge.cs",
    "XSharp/Engine/PlayerArmBuster.cs", "XSharp/Engine/PlayerWeapons.cs",
    "XSharpShared/Engine/Players/X3/X3HyperChargeControl.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs", "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharp.Tests/PlayerArmFiringTests.cs", "XSharp.Tests/PlayerBusterChargeTests.cs",
    "XSharp.Tests/PlayerHyperChargeTests.cs", "XSharp.Tests/PlayerWallArmFiringTests.cs",
    "tools/parity/test_x3_bank01_pickups.py", "tools/parity/test_x3_player_actions.py",
    "tools/parity/test_x3_wall_hyper.py", "tools/parity/native_x3_wall_hyper.py",
)
SETUP = {"hyper_wall_" + name: values for name, values in cpu.CASES.items()}
CASES = tuple(SETUP)
COLUMNS = ("phase", "first", "second", "energy", "newCore", "newBuster")
CS_NAME = "WallHyper.cs"
FILTER = "FullyQualifiedName~ResearchX3WallHyper"
FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Gameplay.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ResearchX3WallHyper
{
    [Theory]
    [InlineData("open", 0, 0, false)]
    [InlineData("discount", 0, 0, false)]
    [InlineData("full1", 1, 0, true)]
    [InlineData("full3", 3, 0, true)]
    [InlineData("hold1", 1, 0, false)]
    [InlineData("hold3", 3, 0, false)]
    [InlineData("one1", 1, 1, true)]
    [InlineData("one3", 3, 1, true)]
    public void Record(string key, int limitAt, int free, bool release)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        engine.UseOriginalObjectSlots = true;
        var player = (LadderGapPhysicsTests.Probe)typeof(LadderGapPhysicsTests)
            .GetMethod("PrepareEquippedX3Arms", hidden)!.Invoke(host, ["x3"])!;
        // Use the scalar energy account without preparing audiovisual assets.
        engine.RegisterSpecialWeapon(new(BaseEngine.HyperChargeWeaponId, "Hyper Charge", 0x1C00, 0x400)
        {
            InitialEnergy = 0
        }, _ => false);
        typeof(BaseEngine).GetField("nativeHyperChargeRegistered", hidden)!.SetValue(engine, true);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3, true));
        if (key == "discount")
        {
            engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X3));
            engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3));
        }
        Assert.True(engine.TrySelectWeapon(BaseEngine.HyperChargeWeaponId));
        var tick = typeof(LadderGapPhysicsTests)
            .GetMethod("TickOnlyWeaponInput", BindingFlags.NonPublic | BindingFlags.Static)!;
        var controller = (SnesObjectPoolController)typeof(BaseEngine)
            .GetMethod("X3WeaponPool", hidden)!.Invoke(engine, null)!;
        var pool = controller.Pool;
        Assert.Equal(9, pool.FreeCount);
        const string hyper = BaseEngine.HyperChargeWeaponId;
        Assert.True(engine.TrySetWeaponEnergy(hyper, 0x1C00));
        player.GetType().GetMethod("Slide", hidden)!.Invoke(player, [Direction.RIGHT]);
        player.Direction = Direction.RIGHT;
        player.Velocity = (0, FixedSingle.FromSubpixels(128));
        typeof(Player).GetField("wallSlideFrameCounter", hidden)!.SetValue(player, 12);
        var charge = typeof(Player).GetProperty("NativeBusterChargeState", hidden)!;
        var mode = typeof(Player).GetProperty("HyperChargeState", hidden)!;
        var rows = new List<int[]>();
        var occupied = new List<int>();
        int Primary() => engine.Entities.OfType<X3ArmOrbWeapon>().Count();
        int Secondary() => engine.Entities.OfType<NativeX3Buster>().Count();
        for (int t = 0; t < 7; t++)
        {
            if (limitAt != 0 && t == limitAt)
            {
                for (int index = 5000; pool.FreeCount > free; index++)
                {
                    Assert.True(pool.TryAllocate(index, out _));
                    occupied.Add(index);
                }
                Assert.NotEmpty(occupied);
            }
            if (release && t == limitAt + 1)
            {
                foreach (int index in occupied) pool.Release(index, Vector.NULL_VECTOR);
                Assert.True(pool.HasFree);
            }
            if (limitAt != 0 && (t == limitAt || (!release && t > limitAt)))
                Assert.Equal(free, pool.FreeCount);
            int first = Primary(), second = Secondary();
            tick.Invoke(null, [player, Keys.RIGHT | (t is 1 or 3 or 5 ? Keys.SHOT : Keys.NONE)]);
            Assert.True(player.WallSliding);
            var state = (SnesBusterChargeControl.State)charge.GetValue(player)!;
            var active = (X3HyperChargeControl.State)mode.GetValue(player)!;
            rows.Add([t, active.Phase, state.FirstStored, state.SecondStored,
                engine.GetWeaponEnergy(hyper), Primary() - first, Secondary() - second]);
        }
        string root = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"hyper_wall_{key}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return {"hyper_wall_" + name: rows for name, rows in cpu.hyper_runs(asm.load_game("X3")).items()}


def _summary(rows):
    visits.require_visits(rows, 7, len(COLUMNS) + 1, 0)
    for _, phase, first, second, energy, core, buster in rows:
        if phase not in (0, 2, 4) or not (0 <= first <= 2 and 0 <= second <= 2 and 0 <= energy <= 0x1C00):
            raise ValueError("Invalid Hyper Charge state or resource")
        if core not in (0, 1) or buster not in (0, 1):
            raise ValueError("Expected one primary of each type at most")
    return dict(core=[r[0] for r in rows if r[5]], buster=[r[0] for r in rows if r[6]],
                finalEnergy=rows[-1][4], finalStocks=rows[-1][2:4])


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected the eight wall scenarios")
    results = {}
    for key in CASES:
        a, b = samples[key], observations[key]
        data = dict(count=len(a), native=_summary(a), managed=_summary(b))
        changed = [r[0] for r, s in zip(a, b) if r != s]
        data["changed"] = changed
        for c, field in enumerate(COLUMNS, 1):
            diff = [[r[0], r[c], s[c]] for r, s in zip(a, b) if r[c] != s[c]]
            data[field] = dict(different=len(diff), first=diff[0] if diff else None,
                               last=diff[-1] if diff else None)
        results[key] = data
    return results


def documents(samples, observations, hashes=None):
    outcomes = analyze(samples, observations)
    table = []
    for key, info in outcomes.items():
        def pair(field):
            def display(value):
                if field == "finalStocks":
                    return ",".join(map(str, value))
                if isinstance(value, list):
                    return ",".join(f"t{v}" for v in value) or "–"
                return str(value)
            return " / ".join(display(info[source][field]) for source in ("native", "managed"))

        label = key.removeprefix("hyper_wall_")
        changed = info["changed"]
        where = "–"
        if changed:
            t = changed[0]
            first = [f"{field} {samples[key][t][i]}/{observations[key][t][i]}"
                     for i, field in enumerate(COLUMNS, 1) if info[field]["first"] and info[field]["first"][0] == t]
            where = f"t{t} " + ", ".join(first)
        table.append(f"| {label} | {pair('core')} | {pair('buster')} | {pair('finalStocks')} | "
                     f"{pair('finalEnergy')} | {len(changed)} | {where} |")

    total = sum(row["count"] for row in outcomes.values())
    differences = sum(len(row["changed"]) for row in outcomes.values())
    message = f"""# X3 Hyper Charge during wall slide

Each pair is SNES CPU / XSharp. A dash means no primary of that type
started in the sample, or no difference occurred. Stocks are the first
and second bytes in that order. Across {total} paired visits,
{differences} differ in at least one field.

| Case | Core | Buster | Stocks at t6 | Energy at t6 | Visits different | First difference |
| --- | --- | --- | --- | --- | ---: | --- |
{chr(10).join(table)}

## Inputs and reservations

Begin with no stored shots, 7168 energy units (`$1C00`), X3 arm chip and
Hyper Charge selected. Hold Right on the supplied wall and press Shot on
t1, t3 and t5, releasing it in between. Visit zero runs with no Shot.
The suffix 1 or 3 identifies the visit when capacity changes, immediately
before the player update.

- **open** starts with nine free weapon slots. **discount** also equips
  the helmet and body. A successful primary costs 1024 or 512 respectively.
- **full** reserves every remaining slot for one visit. **hold** maintains
  exhaustion through t6. **one** leaves exactly one free slot for one visit.
  Only synthetic reservations are released. Both sides check capacity at
  the intervention. The number of independent reservations can differ
  because the managed fixture omits projectile updates.

## Why the order matters

The [wall return](../native-code/x3/x3-shared-04ae9b.md) closes the
[Hyper selection and debit](../native-code/x3/x3-hyper-charge.md) path.
On the CPU the first and second stocks clear at `$04:AB1D` and
`$04:AE77`, before `$02:D8C4` checks nine words. On the second attempt
the limit reload and command `$05` at `$04:AE9B..AEAA` run even on
failure. The builder skips `$04:A52F`, then accepted
[core](../native-code/x3/x3-pool-f7a8-1d.md) and
[buster](../native-code/x3/x3-pool-f7a8-03.md) initializers call
`$04:A556` at `$01:C102` and `$01:8FB4`. A rejected allocation has no
such initializer and costs nothing.

With the first allocation denied for one visit, the CPU can use stock
two on t3. With only the second denied on t3, the CPU has no stock left
for t5 and the live core prevents a new pair. Continuous exhaustion from
t1 leaves no core or buster, so a new pair can start on t5 despite the
pool still being full. With one free slot on t1 the core survives and
the orbiter search fails. The table counts that single core only.

In the recorded managed build, `UpdateHyperChargeInput` fills both
stocks and `BeginNativeArmShot` attempts immediate wall fire.
`EmitNativeArmShot` calls `ConsumeStored` and `SpendHyperShot` only if
`FireX3StoredArmShot` succeeds. Compare the failed stock byte first,
then eligibility for the next button edge. The active slide, first
stock and second stock all matter when checking a fix.

## Reproduce

1. Point `XSHARP_TEST_ROM_X3` to the reviewed USA image and run
   `python -B tools/parity/native_x3_wall_hyper.py` for the native replay
   against the stored managed rows. Use `--compare-managed` for a fresh
   .NET measurement and also `--write` only to replace the recording.
2. The CPU case in `test_x3_wall_hyper.py` supplies action `$12`, weapon
   `$12`, contact 1 and the original stage 04 foreground. The player
   visit `$04:8000` precedes the weapon pass `$00:DB9F`. The test frees
   frame queues and resets `$1F1E` before each visit. A synthetic slot
   word `$0200` reserves capacity without activating a fabricated weapon.
   Independent full-pool tests repeat the failed player visits with
   active low bytes removed before the weapon pass. No ROM code is hooked.
3. The managed fixture calls `TickOnlyWeaponInput` with a right slide at
   count 12 and a nine-slot original pool. It prepares the scalar energy
   account and registration flag directly to avoid loading presentation
   assets. The original measurement used .NET 9 and a test project
   referencing previously built research assemblies. No shot lifetime,
   wall approach, movement, terrain or sound is compared.
4. Both CSV files are headerless. Read case, t, phase, first stock,
   second stock, energy, new cores and new stored busters. The last two
   are CPU initialization calls or changes in managed entity counts.
   Each field in `comparison.json` reports the first and last difference
   as [t, native value, managed value].
"""
    output = visits.pack(("X3",), FILES, CASES, observations, outcomes, message, hashes)
    output["native.csv"] = "".join(
        ",".join(map(str, (key, *row))) + "\n" for key in CASES for row in samples[key])
    return output


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
