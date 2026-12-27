"""Compare Overdrive Ostrich's observed blade slot handoff with the X2 controller."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_ostrich_blades as cpu


DEST = asm.ROOT / "docs/parity/native-blade-reuse"
FILES = ("XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs",
         "XSharp.Bosses.X2/Controllers/OverdriveBladeControl.cs",
         "XSharp.Bosses.X2/OverdriveOstrich.cs", "XSharp.Bosses.X2/OverdriveBlade.cs",
         "XSharp.Tests/X2OverdriveBladeControlTests.cs",
         "XSharpShared/Math/Fixed/FixedSingle.cs", "XSharpShared/Math/Fixed/Geometry/Vector.cs",
         "tools/parity/native_probe.py", "tools/parity/native_cx4_bridge.py",
         "tools/parity/native_cx4_polar.py", "tools/parity/native_cx4_segments.py",
         "tools/parity/test_x2_bank29_serges.py", "tools/parity/test_x2_ostrich_volley.py",
         "tools/parity/test_x2_ostrich_blades.py", "tools/parity/native_blade_reuse.py")
MODES = ("clean", "reused", "supplied")
CASES = ("blade2-single", "blade2-threshold", "blade2-impact", *(f"blade2-{mode}-{i}" for mode in MODES for i in range(5)))
COLUMNS = "t phase x y frame remaining visible heading magnitude".split()
CS_NAME = "X2BladeReuseResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2BladeReuse"
FIXTURE = r"""
using System.Text.Json;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Blade = XSharp.Bosses.X2.OverdriveBladeControl;
using Boss = XSharp.Bosses.X2.OverdriveOstrichControl;

namespace XSharp.Tests;

public sealed class X2BladeReuseResearch
{
    [Fact]
    public void ResearchX2BladeReuse()
    {
        int[] residualX = [2, 0, 0, 0, 0];
        int[] residualY = [161, 0, 128, 0, 0];
        var output = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;

        void Probe(string name, int x, int y, bool right, int index, int count, int hit = 0,
                   bool counterfactual = false)
        {
            var b = new Blade();
            b.Initialize(new Boss.Output
            {
                Spawn = index < 0 ? Boss.Emission.SingleBlade : Boss.Emission.FiveBlades,
                SpawnRight = right,
                SpawnOrigin = new Vector(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8))
            }, index < 0 ? 0 : index);

            var rows = new List<int[]>();
            int contacts = 0;
            for (int t = 1; t <= count; t++)
            {
                bool moving = b.Mode == Blade.State.Flight;
                int before = b.Magnitude;
                b.Advance(5944, 939, 5880, 792, _ =>
                {
                    if (t != hit) return false;
                    contacts++;
                    return true;
                });
                // Controlled replay only. Preserve motion and replace just the next speed.
                if (counterfactual && moving)
                {
                    int next = (before + 1) & 65535;
                    int native = ((next - 768) & 32768) != 0 ? 1280 : next;
                    typeof(Blade).GetProperty("Magnitude")!.SetValue(b, native);
                }
                int phase = b.Mode switch
                {
                    Blade.State.SpinUp or Blade.State.Rising => 2,
                    Blade.State.Flight or Blade.State.Falling => 4,
                    Blade.State.Impact => 6,
                    Blade.State.Inactive => 0,
                    _ => throw new System.InvalidOperationException()
                };
                rows.Add([t, phase, b.Origin.X.RawValue >> 8, b.Origin.Y.RawValue >> 8, b.Frame,
                          b.Remaining, b.Visible ? 1 : 0, b.Angle, b.Magnitude]);
            }
            Assert.Equal(hit == 0 ? 0 : 1, contacts);
            File.WriteAllText(Path.Combine(output, name + ".json"), JsonSerializer.Serialize(rows));
        }

        Probe("blade2-single", 5940 * 256, 875 * 256, false, -1, 96);
        Probe("blade2-threshold", 5940 * 256, 875 * 256, false, -1, 96, counterfactual: true);
        Probe("blade2-impact", 5912 * 256, 785 * 256, true, 2, 50, 40);
        for (int i = 0; i < 5; i++)
        {
            foreach (string control in new[] { "clean", "reused", "supplied" })
            {
                bool carry = control == "supplied";
                Probe($"blade2-{control}-{i}", 5950 * 256 + (carry ? residualX[i] : 0),
                      821 * 256 + (carry ? residualY[i] : 0), false, i, 16);
            }
        }
    }
}
"""


def normalize(t, slot, angle=0, speed=0):
    header, x, y, frame, remaining, display, _, _ = slot
    return [t, header >> 8, x, y, frame, remaining, int(bool(display)), angle, speed]


def prior(image, single):
    """Replay just the predecessors of the two slots with residual positions."""
    p = cpu.Probe(image, db=6, d=cpu.BODY)
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    for addr, value in ((0x1E5D, 5880), (0x1E60, 792), (cpu.BODY + 5, 5966 if single else 5909),
                        (cpu.BODY + 8, 880 if single else 797), (0x09DD, 5944),
                        (0x09E0, 939), (0x09F8, 0xA153)):
        p.put(addr, value, 2)
    for addr, value in ((cpu.BODY + 17, 0x29 if single else 0x69), (0x09E6, 1), (0x09D9, 2),
                        (0x09FF, 12), (0x1F22, 2)):
        p.put(addr, value)
    cpu.release(p, single)
    d = cpu.FIRST if single else cpu.PROJECTILES[2]
    rows, contacts = [], []
    with cpu.SynchronousMath(image, cpu.Sine()).attach(p):
        for t in range(1, 97 if single else 51):
            cpu.projectile_turn(p)
            if 0x08D963 in p.trace:
                contacts.append(t)
            rows.append(normalize(t, cpu.slot(p, d), p.word(d + 55), p.word(d + 57)))
    if contacts != ([] if single else [40]) or p.word(d):
        raise ValueError("Predecessor contact or retirement did not reproduce")
    return rows


def native():
    image = asm.load_game("X2")
    samples = {"blade2-single": prior(image, True), "blade2-impact": prior(image, False)}
    residues = tuple(tuple(v & 255 for v in rows[-1][2:4]) for rows in samples.values())
    if residues != (cpu.FRACTIONS[0], cpu.FRACTIONS[2]):
        raise ValueError("Unexpected retained slot coordinates")
    samples["blade2-threshold"] = samples["blade2-single"]
    controls = {clean: cpu.reuse_samples(image, clean=clean) for clean in (False, True)}
    for mode in MODES:
        for i in range(5):
            samples[f"blade2-{mode}-{i}"] = [normalize(t, row[i])
                                            for t, row in enumerate(controls[mode == "clean"], 1)]
    return samples


def analyze(samples, measured):
    if set(samples) != set(CASES) or set(measured) != set(CASES):
        raise ValueError("Incomplete or unexpected blade trials")
    results = {}
    for key in CASES:
        left, right = samples[key], measured[key]
        count = {"blade2-single": 96, "blade2-threshold": 96, "blade2-impact": 50}.get(key, 16)
        for rows in (left, right):
            visits.require_visits(rows, count, len(COLUMNS))
            for row in rows:
                if row[1] not in (0, 2, 4, 6) or row[6] not in (0, 1):
                    raise ValueError("Invalid blade state or display bit")
        differences = {}
        pixel_changes = []
        for a, b in zip(left, right):
            if (a[2] // 256, a[3] // 256) != (b[2] // 256, b[3] // 256):
                pixel_changes.append(a[0])
            for name, u, v in zip(COLUMNS, a, b):
                if u != v:
                    differences.setdefault(name, []).append(a[0])
        results[key] = dict(visits=count, different=differences, integerPosition=pixel_changes,
                            finalCPU=left[-1][1:], finalManaged=right[-1][1:])
    return results

def boundaries(rows):
    changes = [r[0] for r in rows if r[7] != rows[0][7]]
    released = [r[0] for r in rows if r[1] == 0]
    return rows[7][8], changes[0] if changes else None, released[0] if released else None


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    speeds = []
    for name, data, case in (("65C816", samples, "single"), ("Managed", measured, "single"),
                             ("Managed with post-projection intervention", measured, "threshold")):
        speed, turn, retire = boundaries(data["blade2-" + case])
        speeds.append(f"| {name} | {speed} | {turn} | {retire} |")
    controls = []
    for mode in MODES:
        keys = [f"blade2-{mode}-{i}" for i in range(5)]
        integer = sum(len(report[key]["integerPosition"]) for key in keys)
        visible = sum(len(report[key]["different"].get("visible", [])) for key in keys)
        final = [" / ".join(str(source[key][-1][3] // 256) for key in keys) for source in (samples, measured)]
        controls.append(f"| {mode} | {integer} | {visible} | {final[0]} | {final[1]} |")
    movement = report["blade2-single"]["different"].get("x", [])
    observed = report["blade2-impact"]["different"].get("visible", [])
    counter = report["blade2-threshold"]["different"]
    speed_table = "\n".join(speeds)
    slot_table = "\n".join(controls)
    text = f"""# X2 · Overdrive Ostrich blade lifetime and reuse

The [CPU test](../../../tools/parity/test_x2_ostrich_blades.py) starts stage
seven at checkpoint three with seed `$63D4`, waits for the real resource task
and keeps input neutral. Count the first ordinary `$D2=4` pass as t0.
The three body choices at 694, 911 and 1018 select volley, single, volley.
The fixture supplies the checkpoint, seed, foreground, presentation boundaries,
division response and synchronous CX4 completion. It measures CPU logic.
Device latency, image composition and a cold-start path to that seed remain open.

## Single projectile

The [single-shot routine](../native-code/x2/x2-shared-08fb12.md) allocates
`$1318` on t974. The projectile scan has already passed. Count t975 as visit
one. Replay its integer origin (5940,875), left facing, player (5944,939),
camera (5880,792). Both sides use the current magnitude before updating it.
The projection starts on visit eight. At `$08:FD3F` the CPU compares the
incremented word with `$0300`. A negative subtraction result falls through
to the replacement `$0500`. The historical `OverdriveBladeControl.Project`
and its test expect replacement when the increment reaches the threshold.

| Trial | Speed after visit 8 | First changed heading | First inactive visit |
| --- | ---: | ---: | ---: |
{speed_table}

First different X visit is {movement[0] if movement else 'absent'}.
The intervention is a diagnostic trial in a separate controller instance.
After each flight visit it sets just the next magnitude to the CPU branch
result, preserving that visit's movement and all steering and culling.
Different columns in this trial are {', '.join(counter) or 'none'}.
Each trace lasts 96 visits, holding the retired slot still until the end.
No engine source or ROM code changes during either run.

## Reused slots

The [volley study](../native-code/x2/x2-shared-08fc4b.md) follows the first
impact at slot `$1398`. In the short reproduction the CPU checks actual
player overlap. The managed callback accepts only the observed visit 40.
Different display flags occur on visits {', '.join(map(str, observed)) or 'none'}.
At t852 the cleared CPU slot receives `+$0E=$81` again. The subsequent
`$00:D43F` read of its attributes confirms a presentation record with frame
20. Final pixels are unmeasured.

The second volley uses integer origin (5950,821) on t1108. Compare 16 visits
per child, five children per row. The first and third slots retain fractions
(2,161) and (0,128) in 1/256 pixels. Both sides start with integer positions
in the clean control. In the reused trial only the CPU starts with the observed
residues. In the supplied trial the test passes those same fractions into
`Initialize` directly. All trials use the same fixed camera and player.
The five final heights are in request order after column placement.

| Control | Integer position differences / 80 | Visibility differences / 80 | CPU Y | Managed Y |
| --- | ---: | ---: | --- | --- |
{slot_table}

The standalone managed fixture tests the blade controller with body emission
arguments. Entity creation, real pool pressure and the managed frame of first
admission remain separate questions. The results distinguish handoff inputs
from internal movement. Horizontal relocation stores the integer word alone.

## Reproduction

Use the X2 USA image specified by `XSHARP_TEST_ROM_X2`. Run
`python -B tools/parity/native_blade_reuse.py` to verify the retained
observations or add `--compare-managed` for a new .NET run. The managed CSV
starts with the trial name and then `{' '.join(COLUMNS)}`. Position and speed
use 1/256 pixels. The phase column uses even native offsets and zero for an
inactive slot. `visible` is the CPU latch or the controller visibility flag.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
