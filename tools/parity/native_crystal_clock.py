"""Compare charged Crystal Hunter scheduling and the lower scanline move at two X2 anchors."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_crystal_clock as cpu


DEST = asm.ROOT / "docs/parity/native-crystal-clock"
FILES = ("XSharp/Engine/BaseEngine.cs", "XSharp/Engine/NativeCrystalHunter.cs", "XSharp/Engine/X1TransferTiming.cs",
         "XSharp/Engine/PlayerArmor.cs", "XSharp/Engine/PlayerWeapons.cs", "XSharp/Engine/Entities/Entity.cs",
         "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Players/SnesBusterChargeControl.cs",
         "XSharp/Engine/Entities/Effects/X2CrystalHunterTimeEffect.cs",
         "XSharpShared/Engine/Players/X2/X2CrystalHunterTimeControl.cs",
         "XSharpShared/Engine/Players/X2/X2CrystalHunterWarpControl.cs",
         "XSharpShared/Engine/Players/X2/X2CrystalHunterData.g.cs",
         "XSharp.Tests/X2WeaponDepartureTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
         "XSharp.Tests/X2SpecialWeaponSlotTests.cs", "XSharp.Tests/PlayerBusterChargeTests.cs",
         "XSharp.Tests/X2CrystalHunterWarpTests.cs", "docs/parity/x2-crystal-hunter/native-warp.json",
         "tools/parity/native_probe.py", "tools/parity/test_x2_crab_rematch.py",
         "tools/parity/test_x2_bank01_special.py", "tools/parity/test_x2_boss_victory.py",
         "tools/parity/test_x2_crystal_clock.py", "tools/parity/native_crystal_clock.py")
CLOCK = ("crystal2-clock", "crystal2-delayed")
ANCHORS = (768, 784)
CASES = (*CLOCK, *(f"crystal2-warp-{y}" for y in ANCHORS))
FIELDS = "t admitted advances present transition slow gate cleanup playerFree cameraFree".split()
WARP = "build remaining parity pulse spread first223 second223".split()
CS_NAME = "X2CrystalClockResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2CrystalClock"
FIXTURE = r"""
using System.Buffers.Binary;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CrystalClockResearch
{
    [Theory]
    [InlineData(768)]
    [InlineData(784)]
    public void ResearchX2CrystalClockWarp(int cameraY)
    {
        var warp = new X2CrystalHunterWarpControl();
        var rows = new List<int[]>();
        warp.Begin((ushort)cameraY);
        var body = new byte[2 * 223 * 2];
        for (int i = 1; i <= 180; i++)
        {
            warp.Step((ushort)cameraY);
            for (int j = 0; j < 223; j++)
            {
                BinaryPrimitives.WriteUInt16LittleEndian(body.AsSpan(j * 2), warp.First[j]);
                BinaryPrimitives.WriteUInt16LittleEndian(body.AsSpan((j + 223) * 2), warp.Second[j]);
            }
            var digest = SHA256.HashData(body);
            var row = new List<int> { i, warp.Remaining, warp.Parity, warp.PulseClock,
                warp.SpreadClock, warp.First[223], warp.Second[223] };
            for (int j = 0; j < 32; j += 4)
                row.Add(BinaryPrimitives.ReadInt32LittleEndian(digest.AsSpan(j)));
            rows.Add(row.ToArray());
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"crystal2-warp-{cameraY}.json"), JsonSerializer.Serialize(rows));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void ResearchX2CrystalClock(int delay)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        using var host = new LadderGapPhysicsTests();
        var player = (LadderGapPhysicsTests.Probe)typeof(LadderGapPhysicsTests)
            .GetMethod("PrepareX2Departure", hidden)!.Invoke(host, [BaseEngine.CrystalHunterWeaponId])!;
        var engine = BaseEngine.Engine;
        var alive = typeof(BaseEngine).GetField("aliveEntities", hidden)!;
        alive.SetValue(engine, Activator.CreateInstance(alive.FieldType));
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X2));
        var tick = typeof(LadderGapPhysicsTests).GetMethod("TickOnlyWeaponInput",
            BindingFlags.NonPublic | BindingFlags.Static)!;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var admit = typeof(BaseEngine).GetMethod("AdmitCrystalHunterGameplay", hidden)!
            .CreateDelegate<Func<bool>>(engine);
        var allowed = typeof(BaseEngine).GetMethod("CrystalHunterAllowsUpdate", hidden)!
            .CreateDelegate<Func<Entity, bool>>(engine);
        var end = typeof(BaseEngine).GetMethod("DispatchRemainingActors", hidden)!;
        var charge = typeof(Player).GetProperty("NativeBusterChargeState", hidden)!;
        var heldInput = typeof(Player).GetMethod("PushKeys", hidden)!;
        heldInput.Invoke(player, [Keys.SHOT]);
        heldInput.Invoke(player, [Keys.SHOT]);
        for (int i = 0; i < 141; i++)
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            tick.Invoke(null, [player, Keys.SHOT]);
        }
        var held = (SnesBusterChargeControl.State)charge.GetValue(player)!;
        Assert.Equal((140, 8), ((int)held.Counter, (int)held.Phase));
        var rows = new List<int[]>();
        X2CrystalHunterTimeEffect effect = null!;
        int advances = 0;
        for (int t = 0; t <= 663; t++)
        {
            bool step = admit();
            if (step)
            {
                advances++;
                clock.SetValue(engine, engine.FrameCounter + 1);
                if (t == 0)
                {
                    tick.Invoke(null, [player, Keys.NONE]);
                    effect = Assert.Single(engine.Entities.OfType<X2CrystalHunterTimeEffect>());
                    Assert.True(effect.Spawning);
                }
                // Delay one admission only as an offset control.
                if (t == delay)
                {
                    end.Invoke(engine, [Array.Empty<Entity>(), false, false]);
                    Assert.True(effect.Alive);
                }
                else if (effect.Alive && !effect.MarkedToRemove)
                {
                    foreach (var method in new[] { "PreThink", "DoFrame", "PostThink" })
                        typeof(Entity).GetMethod(method, hidden)!.Invoke(effect, null);
                }
            }
            var v = effect.OriginalState;
            rows.Add([t, step ? 1 : 0, advances, (effect.Alive && !effect.MarkedToRemove) || effect.Spawning ? 1 : 0,
                effect.Distortion.Remaining, v.SlowUpdatesRemaining, v.Gate, v.CleanupPending ? 1 : 0,
                allowed(player) ? 1 : 0, allowed(engine.Camera) ? 1 : 0]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, delay == 0 ? "crystal2-clock.json" : "crystal2-delayed.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    image = asm.load_game("X2")
    rows = cpu.clock_rows(image)
    result = {key: rows for key in CLOCK}
    for y in ANCHORS:
        result[f"crystal2-warp-{y}"] = cpu.warp_rows(image, y)
    return result


def _clock(rows):
    visits.require_visits(rows, cpu.OPPORTUNITIES, len(FIELDS), first=0)
    total = 0
    for t, step, advances, present, transition, slow, gate, pending, player, camera in rows:
        total += step
        if (any(bit not in (0, 1) for bit in (step, present, pending, player, camera))
                or advances != total or not 0 <= gate <= 255
                or not 0 <= transition <= 180 or not 0 <= slow <= 240):
            raise ValueError(f"Malformed clock at {t}")

    def first(condition):
        return next((row[0] for row in rows if condition(row)), None)

    return dict(lock=first(lambda r: r[8] == 0), slow=first(lambda r: r[5] > 0),
                skip=first(lambda r: not r[1]), pending=first(lambda r: r[7]),
                retired=first(lambda r: not r[3]), advances=total)


def _warp(rows):
    visits.require_visits(rows, 180, len(WARP) + 8)
    for row in rows:
        if (not 0 <= row[1] <= 180 or row[2] not in (0, 1)
                or any(not 0 <= field <= 65535 for field in row[3:7])
                or any(not -(1 << 31) <= word < 1 << 31 for word in row[7:])):
            raise ValueError(f"Malformed scanline build {row[0]}")


def analyze(samples, measured):
    if set(samples) != set(CASES) or set(measured) != set(CASES):
        raise ValueError("Incomplete Crystal Hunter controls")
    results = {}
    for key in CASES:
        left, right = samples[key], measured[key]
        if key in CLOCK:
            record = dict(cpu=_clock(left), managed=_clock(right))
            fields = FIELDS
        else:
            _warp(left)
            _warp(right)
            active = []
            for a, b in zip(left, right):
                va, vb = a[6 - a[2]], b[6 - b[2]]
                if va != vb:
                    active.append([a[0], va, vb])
            record = dict(active223=active, prefixChanges=[a[0] for a, b in zip(left, right) if a[7:] != b[7:]])
            fields = WARP
        record["different"] = {field: sum(a[i] != b[i] for a, b in zip(left, right))
                               for i, field in enumerate(fields)}
        record["changedRows"] = sum(a != b for a, b in zip(left, right))
        record["visits"] = len(left)
        results[key] = record
    return results


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    clock = report[CLOCK[0]]
    delayed = report[CLOCK[1]]
    clock_rows = []
    for name, values in (("65C816", clock["cpu"]), ("Same update", clock["managed"]),
                         ("Deferred control", delayed["managed"])):
        clock_rows.append("| " + name + " | " + " | ".join(str(n) for n in values.values()) + " |")
    clock_table = "\n".join(clock_rows)
    builds = []
    for y in ANCHORS:
        stats = report[f"crystal2-warp-{y}"]
        active = stats["active223"]
        first = " / ".join(map(str, active[0])) if active else "none"
        builds.append(f"| {y} | {len(stats['prefixChanges'])} | {stats['changedRows']} | {len(active)} | {first} |")
    warp_table = "\n".join(builds)
    text = f"""# X2 · Crystal Hunter release, slowdown and the last scanline

## Release clock

Take release as t0. Each later t is one opportunity to enter gameplay at
`$00:98D6`, including the skipped opportunities. Count admissions from t0.
The [stage test](../../../tools/parity/test_x2_crystal_clock.py) starts at
stage 12 checkpoint 0 on X2 USA. It uses the completed map and task stubs
from [the rematch route](../../../tools/parity/test_x2_crab_rematch.py),
adding arms bit 1 at `$1FD0` before level load. From the first `$D2=4` pass
numbered zero, press `$0010` on 40, hold `$4000` on 50–190, and give zero on
all other passes through 854. Release on 191 at (128,943) with camera (0,768)
follows an ordinary shot and the charge particle. Counter 140, phase 8
produce weapon ID `$10` in `$10D8`. No weapon slot, timer or camera is supplied.

The [actor](../native-code/x2/x2-pool-f90d-10.md) sets bit 7 and phase 6
at `$01:9CEE` and returns. The first build starts one visit later. The early
primary scan sees the old `$1F25`. The reread at `$00:CEBD` and the later
camera check already see the changed value at both t1 and t180.
The short replay used here runs the same gate and primary and secondary
passes with a prepared ID. The stage test checks all ten columns against it.

| Route | First lock | Slow armed | First skip | Cleanup pending | Retired | Admissions through t663 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{clock_table}

The managed fixture uses the X2 departure test host with equipped arms,
Crystal Hunter already selected and SHOT already down. Preloading two SHOT
samples before 141 weapon-input calls isolates charged release from the
ordinary shot. Both sides reach charge 140 and phase 8. The comparison starts
with the release call. The managed trial uses the production gate, increments
the frame counter only on admissions and calls `DispatchRemainingActors` with
no other actors. Its late-spawn pass initializes the effect. Further admitted
updates run that entity's PreThink, DoFrame and PostThink. This excludes the
rest of player movement, other actors, weapon costs, presentation and pauses.

`X2CrystalHunterTimeEffect.OnSpawn` begins the controller and calls Step.
On t0 the CPU has {samples[CLOCK[0]][0][4]} active transition ticks stored
and the managed effect has {measured[CLOCK[0]][0][4]}. The same-update trial
differs in {clock['changedRows']} of {clock['visits']} rows and in
{clock['different']['admitted']} admission decisions. Both clocks include a
skip between entering cleanup and actually retiring the actor. The control
defers only the managed late-spawn pass from t0 to t1. It differs in
{delayed['changedRows']} rows. This isolates a scheduling boundary. It does
not establish how moving an entire dispatcher would affect other entities.

## Buffer check independent of release timing

Start at build one on both sides. Compare 180 builds at each fixed Y.
The [existing BSNESv115+ capture](../x2-crystal-hunter/native-warp.json)
uses Y=784. The CPU test rechecks the complete hashes of both buffers,
clocks, hold flags, header and prepared table at that anchor. At Y=768,
the full pad route checks both CPU buffers against the shorter test.
Each prefix check covers both buffers through row 222 inclusive. The
remaining words at row 223 are compared separately, including the stale
buffer. The newly built buffer is first on post-build parity 1.

| Camera Y | Prefix differences | Builds with any difference | New row 223 differences | First build / CPU / managed |
| --- | ---: | ---: | ---: | --- |
{warp_table}

On build 65 at Y=768, the first buffer ends with words `$02F7 $0300 $0300`.
On build 66 the CPU copies all 448 bytes to the second, then
`$01:9DD0` starts the 220-byte backward move at `$7F:C9FA` to `$7F:C9FE`.
The last low byte becomes `$F7` and `$7F:C9FF` keeps `$03`. The managed
lower-half Array.Copy takes both bytes of row 221. The first buffer uses
the corresponding backward move at `$01:9D84`. Build 180 clears the channel
enable. These results concern prepared WRAM. HDMA timing and any visible
difference on the last line remain open.

## Reproduction

Set `XSHARP_TEST_ROM_X2` to the matching image. Run
`python -B tools/parity/native_crystal_clock.py` to verify the saved rows or
append `--compare-managed` for fresh measurements in the isolated .NET fixture.
The first CSV field is the case. Clock fields are `{' '.join(FIELDS)}`.
Present includes pending spawn and ends on the removal request. Timers are
zero outside their phases. The last two fields compare permissions after
dispatch, using clear `$0A46` and `$1F2B` against `CrystalHunterAllowsUpdate`.
The historical capture's `playerLock` names the longer-lived `$0A55`.
Warp fields are `{' '.join(WARP)}` followed by the SHA-256 digest of rows
0–222 of the first buffer then the second, parsed as eight little-endian
signed 32-bit integers. Buffer words are little-endian.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
