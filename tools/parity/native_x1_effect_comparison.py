"""Compare X1 recoil, pulse markers and thaw-fragment launches with real engine methods."""
import argparse
from hashlib import sha256
import json
from pathlib import Path

import annotated_routines as asm
import test_x1_effect_tables as effects
from native_managed_fixture import run_fixture
from test_x1_effect_tables import pair_seeds, pulse_trace, thaw_samples
from test_x1_recoil import recoil_trace


DEST = asm.ROOT / "docs/parity/native-x1-effects"
CS_NAME = "RecoilComparisonTests.cs"
SELECTION = "FullyQualifiedName~ResearchRecoilOrThaw"
FILES = (
    "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerX3HyperCharge.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Effects/X1HurtPulse.cs",
    "XSharp/Engine/RNG.cs",
    "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
    "XSharp.Bosses.X1/MandrillShot.cs",
    "XSharp.Bosses.X1/Controllers/MandrillContact.cs",
    "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/PlayerCaptureTests.cs",
    "tools/parity/native_managed_fixture.py",
)
RECOIL = tuple(f"recoil-{armor}-{right}" for armor in range(2) for right in range(2))
SCHEMAS = {
    "recoil": ["visit", "takingDamage", "elapsed", "x", "y", "vx", "vy", "immune"],
    "pulses": ["age", "image", "remaining", "cursor", "flags", "advanceInRecoil", "advanceAfterCapture"],
    "fragments": ["seed", "ordinal", "dx", "dy", "vx", "up", "selector"],
}
FULL = (13, 1647, 0x0D37)


def queries():
    return [(seed, 1) for seed in pair_seeds().values()] + [(seed, 16) for seed in FULL]


TEMPLATE = r'''
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Engine.Levels;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(1, 1)]
    public void ResearchRecoilOrThawActor(int armor, int right)
    {
        var manager = new DemoGameManager("recoil", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName("x1-strict");
        var player = CapturePlayer();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var stream = new Mock<ISoundStream>();
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(stream.Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { { "X Hurt", 0 } });
        if (armor != 0) engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X1));
        player.Fall();
        player.Origin = (128, 100);
        player.Direction = right != 0 ? Direction.RIGHT : Direction.LEFT;
        player.Hurt(player, 8);
        Assert.True(player.TakingDamage);
        Assert.True(engine.UpdatePlayerPhysicsBeforeActors);
        Assert.Equal(armor != 0 ? 12 : 8, player.Health.Floor());
        var rows = new List<int[]>();
        for (int visit = 0; visit <= 34; visit++)
        {
            if (visit > 0) player.Tick(Keys.NONE);
            rows.Add([visit, player.TakingDamage ? 1 : 0, player.TakingDamageFrameCounter,
                player.Origin.X.RawValue >> 8, player.Origin.Y.RawValue >> 8,
                player.Velocity.X.RawValue >> 8, player.Velocity.Y.RawValue >> 8,
                player.IsDamageImmune ? 1 : 0]);
            if (!player.TakingDamage) break;
        }
        var root = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"recoil-{armor}-{right}.json"), JsonSerializer.Serialize(rows));
    }

    [Fact]
    public void ResearchRecoilOrThawControls()
    {
        var pulses = new List<int[]>();
        for (int age = 0; age <= 16; age++)
        {
            var frame = new X1HurtPulseFrame(age);
            pulses.Add([age, frame.Image, frame.Remaining, frame.Cursor, frame.Flags,
                frame.CanAdvance(true) ? 1 : 0, frame.CanAdvance(false) ? 1 : 0]);
        }
        int[] triggers = Enumerable.Range(1, 31).Where(X1HurtPulse.Triggered).ToArray();
        int[][] queries = __QUERIES__;
        var fragments = new List<int[]>();
        var endSeeds = new List<int>();
        foreach (var query in queries)
        {
            var rng = new RNG((ushort)query[0]);
            for (int i = 15; i >= 16 - query[1]; i--)
            {
                var data = MandrillShot.Fragment(i, rng.NextAccumulatorValue(), rng.NextAccumulatorValue());
                fragments.Add([query[0], i, data.Offset.X.Floor(), data.Offset.Y.Floor(),
                    data.Speed.X.RawValue >> 8, -(data.Speed.Y.RawValue >> 8), data.Selector]);
            }
            endSeeds.Add(rng.Value);
        }
        var root = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, "controls.json"), JsonSerializer.Serialize(new { triggers, pulses, fragments, endSeeds }));
    }
}
'''


def source():
    return TEMPLATE.replace("__QUERIES__", json.dumps(queries()))


def collect(root):
    data = json.loads((root / "controls.json").read_text(encoding="utf-8"))
    for name in RECOIL:
        data[name] = json.loads((root / f"{name}.json").read_text(encoding="utf-8"))[1:]
    return data


def managed():
    return run_fixture({CS_NAME: source()}, SELECTION, collect)


def native(image):
    out = dict(fragments=[], endSeeds=[], pulses=[])
    for name in RECOIL:
        _, armor, right = name.split("-")
        rows, _ = recoil_trace(image, 4 * int(armor), bool(int(right)))
        out[name] = [[r["visit"], int(r["action"] == 14), r["visit"] if r["action"] == 14 else 0,
                      r["x"], r["y"], r["vx"], r["vy"], int(r["timer"] != 0)] for r in rows]
        triggers = [r["visit"] for r in rows if r["requested"]]
        if triggers != out.setdefault("triggers", triggers):
            raise ValueError("Pulse request timing varies by facing or body equipment")
    rows, _ = pulse_trace(image)
    for r, follow in zip(rows, rows[1:]):
        interruption, _ = pulse_trace(image, leave=r["age"] + 1)
        out["pulses"].append([r["age"], r["image"], r["remaining"], r["cursor"], r["flags"],
                              int(bool(follow["activity"])), int(bool(interruption[-1]["activity"]))])
    for seed, free in queries():
        rows, final_seed = thaw_samples(image, seed, free)
        if len(rows) != free:
            raise ValueError("Thaw allocation prefix changed")
        out["fragments"].extend([[seed, r["ordinal"], r["dx"], r["dy"], r["vx"], r["up"], r["selector"]]
                                 for r in rows])
        out["endSeeds"].append(final_seed)
    return out


def hashes():
    files = {name: asm.ROOT / name for name in FILES}
    for name in ("native_x1_effect_comparison.py", "test_x1_recoil.py"):
        files["tools/parity/" + name] = Path(__file__).with_name(name)
    files["tools/parity/test_x1_effect_tables.py"] = Path(effects.__file__)
    return {name: asm.source_sha256(path) for name, path in files.items()}


def compare_rows(keys, expected, measured):
    if any(len(row) != len(keys) for row in [*expected, *measured]):
        raise ValueError("Inconsistent sample width")
    pairs = list(zip(expected, measured))
    changes = [i for i, (a, b) in enumerate(pairs) if a != b]
    fields = {key: sum(a[i] != b[i] for a, b in pairs) for i, key in enumerate(keys)}
    return dict(native=len(expected), managed=len(measured), compared=len(pairs), mismatchedRows=len(changes),
                differentFields=fields, firstDifference=changes[0] if changes else None)


def report(expected, measured):
    if set(expected) != set(measured):
        raise ValueError("Missing controller results")
    recoil = {}
    for name in RECOIL:
        a, b = expected[name], measured[name]
        if not a or not b or any(row[0] != i for trace in (a, b) for i, row in enumerate(trace, 1)):
            raise ValueError("Non-consecutive recoil visits")
        recoil[name] = compare_rows(SCHEMAS["recoil"], a, b)
    for readings in (expected, measured):
        spans = [(q, i) for q, free in queries() for i in range(15, 15 - free, -1)]
        if [(r[0], r[1]) for r in readings["fragments"]] != spans or len(readings["endSeeds"]) != len(queries()):
            raise ValueError("Inconsistent RNG or ordinal schedule")
    probe = expected["fragments"]
    observed = measured["fragments"]
    bursts = {}
    for index, seed in enumerate(FULL):
        lo = 256 + 16 * index
        bursts[f"{seed:04X}"] = compare_rows(SCHEMAS["fragments"], probe[lo:lo + 16], observed[lo:lo + 16])
    return dict(
        game="X1", hashes=hashes(), fixtureSha256=sha256(source().encode()).hexdigest(),
        schemas=SCHEMAS, recoil=recoil, triggersMatch=expected["triggers"] == measured["triggers"],
        pulses=compare_rows(SCHEMAS["pulses"], expected["pulses"], measured["pulses"]),
        single=compare_rows(SCHEMAS["fragments"], probe[:256], observed[:256]),
        full=bursts, total=compare_rows(SCHEMAS["fragments"], probe, observed),
        seedDifferences=sum(a != b for a, b in zip(expected["endSeeds"], measured["endSeeds"])),
        native=expected, observed=measured,
    )


def recorded(image):
    data = json.loads((DEST / "comparison.json").read_text(encoding="utf-8"))
    if data["hashes"] != hashes() or data["fixtureSha256"] != sha256(source().encode()).hexdigest():
        raise ValueError("Recoil or thaw inputs changed. Rerun the managed fixture.")
    return report(native(image), data["observed"])


def _vector(values):
    return "(" + ", ".join(str(v) for v in values) + ")"


def _json(data):
    # Keep one row per sample for legible diffs without long vertical arrays of numbers.
    header = {k: v for k, v in data.items() if k not in ("native", "observed")}
    lines = json.dumps(header, indent=2, ensure_ascii=False).splitlines()[:-1]
    lines[-1] += ","
    for section in ("native", "observed"):
        lines.append(f'  "{section}": {{')
        for i, key in enumerate(("triggers", "pulses", "fragments", "endSeeds", *RECOIL)):
            values = data[section][key]
            lines.append(f'    "{key}": [')
            lines.extend("      " + json.dumps(row) + ("," if j + 1 < len(values) else "")
                         for j, row in enumerate(values))
            lines.append("    ]" + ("," if i + 1 < len(data[section]) else ""))
        lines.append("  }" + ("," if section == "native" else ""))
    lines.append("}")
    return "\n".join(lines) + "\n"


def documents(data):
    native_data, measured = data["native"], data["observed"]
    lines = [
        "# X1 recoil, small-slot pulse and Spark Mandrill thaw", "",
        "## Player recoil", "",
        "The native fixture starts at (128, 100) with action `$0E/00`, D=`$0BA8`, DBR=`$86`, "
        "byte registers, no contacts, a fixed camera and an empty small-effect pool. One visit runs "
        "the player dispatch at `$81:829C`, including `$81:8651`, then the ordinary pass at `$80:D35B`. "
        "Right sets bit six of player +$69. Body sets bit two of $1F99. See [the action listing]"
        "(../native-code/x1/x1-shared-818651.md).",
        "",
        "The .NET fixture uses `x1-strict`, a player in free fall at rest and the same origin and facing. "
        "It equips Body where indicated and calls `player.Hurt(player, 8)` before the first neutral "
        "`Tick`. HP goes from 16 to 8 or 12. Self-contact fixes direction. "
        "`UpdatePlayerPhysicsBeforeActors` is true. This path preserves the first stationary visit "
        "through `pendingFrozenRecoil`. Each tick runs input, OnThink and DoPhysics on an empty map. "
        "Positions and velocities use subpixels, positive right and down. Each trace ends at the "
        "first post-recoil sample. The elapsed column counts active visits and resets on exit. "
        "For immunity the native column tests the new +$6B timer. The managed column tests IsDamageImmune.",
        "",
        "| Body | Facing | Exit visit ROM / .NET | First differing visit | Different shared visits | "
        "First vertical speed ROM / .NET | End position ROM / .NET |",
        "|---|---|---|---|---|---|---|",
    ]
    for name in RECOIL:
        _, armor, right = name.split("-")
        a, b = native_data[name], measured[name]
        change = data["recoil"][name]
        first = change["firstDifference"]
        lines.append(f"| {('off', 'on')[int(armor)]} | {('left', 'right')[int(right)]} | "
                     f"{len(a)} / {len(b)} | {first + 1 if first is not None else 'none'} | "
                     f"{change['mismatchedRows']} / {change['compared']} | {a[0][6]} / {b[0][6]} | "
                     f"{_vector(a[-1][3:5])} / {_vector(b[-1][3:5])} |")
    lines.extend([
        "", "The ROM shifts the upward word at `$81:868D` and selects script $4D with Body or $44 without. "
        "The previous script marker gates the exit. In the Body case the final moving visit reaches "
        "1472 downward. The next visit caps it at 1408 before reading the marker and exits without "
        "moving. The original managed trace applied the unarmored impulse and held recoil for an extra "
        "visit. `DoHurtAnimationCore` now selects the impulse and duration, and `Player.OnThink` applies "
        "the last speed limit before recovery. See [wall contact and armor tests](../player-recoil-contact.md) "
        "for contacts. This trace starts after damage selection and does not cover equipment acquisition, "
        "animation drawing or normal hit timing.",
        "", "## Pulse at the player marker", "",
        f"The neutral action calls `$81:9C66` on visits `{native_data['triggers']}`. "
        f"The managed predicate `X1HurtPulse.Triggered` accepts `{measured['triggers']}` in visits 1–31. "
        f"Comparing all shared X1HurtPulseFrame ages gives {data['pulses']['mismatchedRows']} different "
        f"rows out of {data['pulses']['compared']}.",
        "",
        "For the frame checks, a fresh effect follows the player with stable state $0E while the "
        "restricted pass still dispatches the high-bit slot. For every age a second trial writes $2E "
        "just before the next visit. The two continuation columns record whether the native slot remains "
        "active and whether the managed predicate permits that step. Birth is age zero. The terminal "
        "marker appears at age 16 and the slot clears at age 17. A live pool allocation, the overlay "
        "render and the stationary subtype $01 are outside this managed comparison. The separate "
        "[native note](../native-code/x1/x1-pool-f3cf-0b.md) covers both variants.",
        "", "## Spark Mandrill thaw", "",
        "The native burst enters `$88:A2E7` with D=$0E68 and a fixed pool capacity. "
        "Each accepted child at `$88:E939` consumes two calls to `$84:9086` and moves immediately. "
        "Starting with zero fractional bytes, the probe subtracts this first movement to recover "
        "integer offsets. Horizontal speeds are positive right and upward speeds positive up, before "
        "gravity of 48 subpixels. The managed side calls `RNG.NextAccumulatorValue` twice per ordinal "
        "and passes both results to `MandrillShot.Fragment`. Both sides visit ordinals 15 downwards.",
        "",
        "One seed per masked pair covers all 16 × 16 displacements with a single free slot. Three "
        "full bursts then test ordinal-dependent signs and offsets. These samples give equal weight "
        "to the mask pairs without estimating their in-game frequencies.",
        "",
        "| Case | Launches | Different rows | Offset X | Offset Y | Speed X | Upward speed | Selector |",
        "|---|---|---|---|---|---|---|---|",
    ])
    cases = [("One slot", data["single"])]
    cases.extend((f"Full, seed `${seed}`", value) for seed, value in data["full"].items())
    cases.append(("All", data["total"]))
    for label, values in cases:
        fields = values["differentFields"]
        lines.append(f"| {label} | {values['compared']} | {values['mismatchedRows']} | "
                     f"{fields['dx']} | {fields['dy']} | {fields['vx']} | {fields['up']} | {fields['selector']} |")
    row = next(i for i, r in enumerate(native_data["fragments"]) if r[:2] == [1647, 15])
    a, b = native_data["fragments"][row], measured["fragments"][row]
    lines.extend([
        "", f"Final RNG seeds differ in {data['seedDifferences']} of {len(queries())} trials. "
        "The probe reaches the high half of both velocity ranges. With seed `$066F` and ordinal 15, "
        f"native (vx, up) is {_vector(a[4:6])}, managed {_vector(b[4:6])}. "
        "The second mask is $3C. The word at `$86:DC58` belongs to the adjacent Launch Octopus "
        "offsets and sends the native child down by 65 subpixels after gravity. The X offsets for "
        "ordinals 4–7 come from `$86:DBE0`. See [the indexed reads]"
        "(../native-code/x1/x1-pool-f3cf-06.md). Camera culling, graphics and the relative scheduling "
        "of random draws by other actors require separate checks.",
        "", "## Reproduce", "",
        "Use the pinned X1 image and the parity Python environment. The default check recomputes the "
        "native traces and verifies the fixture and source hashes against the recorded observations. "
        "Use .NET 9 to rebuild the managed observations from tracked sources in a temporary directory.",
        "", "```sh",
        "python -B tools/parity/native_x1_effect_comparison.py",
        "python -B tools/parity/native_x1_effect_comparison.py --compare-managed --write",
        "```", "",
        "[comparison.json](comparison.json) records both sets of samples. Keys `recoil-A-R` use "
        "A=1 for Body and R=1 for right. Array columns are listed in `schemas`. The machine-readable "
        "first-difference field is zero-based. The table above reports one-based visits.",
    ])
    return {"README.md": "\n".join(lines) + "\n", "comparison.json": _json(data)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Writing requires a fresh managed comparison")
    image = asm.load_game("X1")
    data = report(native(image), managed()) if args.compare_managed else recorded(image)
    asm.verify(documents(data), DEST, args.write)
    print("Verified X1 recoil, pulse and thaw samples.")


if __name__ == "__main__":
    main()
