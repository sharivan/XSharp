"""Observe the three X2 polar commands and test the managed heading and velocity helper."""
import argparse
from hashlib import sha256
import json
from math import asin, isqrt, pi, sin
from pathlib import Path

import annotated_routines as asm
from native_cx4_bridge import SynchronousMath
from native_cx4_segments import FIRMWARE, SegmentProbe, data_rom, signed
from native_managed_fixture import run_fixture
import native_visit_reports as visits


DEST = asm.ROOT/"docs/parity/native-cx4-polar"
SOURCE = "XSharpShared/Engine/Parity/X2Cx4Geometry.cs"
CS_NAME = "Cx4PolarControls.cs"
FILTER = "FullyQualifiedName~ResearchCx4Polar"
CASES = ("polar-head", "polar-velocity")
SPEEDS = (1, 128, 256, 322, 323, 324, 384, 512, 768, 1024, 1536, 1920, 1984, 2048, 4096, 8192, -1024, 32767, -32768)
LOCAL = tuple((x, y) for x in range(-8, 9) for y in range(-8, 9))
MAP = tuple((x, y) for x in (-1023, -512, -256, -100, -1, 0, 1, 100, 256, 512, 1023)
            for y in (-1023, -512, -224, -127, -42, -1, 0, 1, 42, 127, 224, 512, 1023)
            if (x, y) not in LOCAL)
WRAP = ((4095, 0), (4095, 90), (4095, 91), (4096, 0), (4096, 1), (-4096, -1),
        (3000, 3000), (4096, 4096), (32767, -32768), (-32768, 32767))
PAIRS = LOCAL+MAP+WRAP
FIXTURE = r"""
using System.Text.Json;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class Cx4PolarControls
{
    static void Write(string name, List<int[]> rows)
    {
        string root = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, name+".json"), JsonSerializer.Serialize(rows));
    }

    [Fact]
    public void ResearchCx4PolarHeading()
    {
        (int, int)[] trials = [PAIRS];
        var rows = new List<int[]>();
        foreach (var (dx, up) in trials)
            rows.Add([dx, up, X2Cx4Geometry.Heading(dx, up)]);
        Write("polar-head", rows);
    }

    [Fact]
    public void ResearchCx4PolarVelocity()
    {
        int[] speeds = [SPEEDS];
        var rows = new List<int[]>();
        foreach (int speed in speeds)
        for (int angle = 0; angle < 512; ++angle)
        {
            var v = X2Cx4Geometry.Velocity(angle, speed);
            Assert.Equal(0, v.X.RawValue & 255);
            Assert.Equal(0, v.Y.RawValue & 255);
            rows.Add([angle, speed, v.X.RawValue >> 8, -(v.Y.RawValue >> 8)]);
        }
        Write("polar-velocity", rows);
    }
}
""".replace("PAIRS", ", ".join(map(str, PAIRS))).replace("SPEEDS", ", ".join(map(str, SPEEDS)))


def digest(value):
    return sha256(json.dumps(value, sort_keys=True, separators=(",", ":")).encode()).hexdigest()


def measured():
    return run_fixture({CS_NAME: FIXTURE}, FILTER, lambda root: visits.read_cases(root, CASES),
                       enemy_definitions=True)


def columns(samples):
    if set(samples) != set(CASES):
        raise ValueError("Incomplete managed studies")
    left, right = (samples[key] for key in CASES)
    for rows, inputs, n in ((left, PAIRS, 3), (right, [(a,s) for s in SPEEDS for a in range(512)], 4)):
        if len(rows) != len(inputs) or any(len(row) != n or tuple(row[:2]) != inputs[k]
                or any(type(i) is not int for i in row) for k, row in enumerate(rows)):
            raise ValueError("Unexpected managed polar input or result")
    return left, right


def vector(d, pc, x, y, visit=None):
    d.gpr[:] = [x & 65535, y & (0xFFFFFF if pc == 0x13 else 65535)]+[0]*14
    d.run(0x0200+pc, limit=5000, visit=visit)
    return [signed(w) for w in d.gpr[:5]]


def host_heading(image, firmware):
    from test_x2_bank03_sea_canthller import beam, PART
    p = beam(image)
    trials = []
    with SynchronousMath(image, firmware).attach(p) as probe:
        for x, up in ((-100, 42), (100, 42), (-100, -42), (0, 0), (1, 0), (-1, 0), (100, -1)):
            p.put(0x09DD, 423-x, 2)
            p.put(0x09E0, 421+up, 2)
            for site, angle, size in ((0x039508, 32, 16), (0x03952F, 224, 4)):
                p.put(PART+31, angle)
                p.put(PART+56, 0xAF)
                p.run(site)
                call = probe.calls[-1]
                if call.pc != 31 or call.args != (x & 65535, up & 65535):
                    raise ValueError("Unexpected searchlight inputs")
                actual = call.result[2]
                hit, saved = bool(p.p & 2), p.byte(PART+56)
                if (hit, saved) != (angle-size < actual <= angle+size, actual if actual < 256 else 0xAF):
                    raise ValueError("Unexpected heading acceptance or save")
                trials.append([x, up, size, angle, actual, saved, int(hit)])
    if len(probe.calls) != len(trials):
        raise ValueError("Expected one heading command per visit")
    return trials


def host_moth(image, firmware):
    from test_x2_bank03_moth import cocoon, BODY
    cases = []
    for phase in (0, 1, 64, 128, 163, 224, 255):
        for transform, side in ((False, 0), (True, 0), (True, 1), (True, 2), (True, 3)):
            p = cocoon(image)
            p.put(BODY+3, 0 if transform else 6)
            p.put(BODY+52, 1)
            p.put(BODY+43, side)
            p.put(BODY+39, 11 if side & 1 else 17)
            p.put(BODY+26, 0x5588, 2)
            p.put(0x1F53, (phase << 8) | 0xFE, 2)
            with SynchronousMath(image, firmware).attach(p) as probe:
                p.run(0x03B05D if transform else 0x03AC17)
            call, = probe.calls
            if call.pc != 0x13 or call.args != (phase, 1024):
                raise ValueError("Unexpected release arguments")
            wanted = [signed(v >> 8, 16) for v in call.result[2:4]]
            if transform and side:
                wanted[0] = 1 if side == 1 else -1
            actual = [signed(p.word(BODY+k), 16) for k in (26, 28)]
            if actual != wanted:
                raise ValueError("Release override or middle-word conversion changed")
            cases.append([phase, int(transform), side, *actual])
    return cases


def measure(image, firmware, observations):
    heading, velocity = columns(observations)
    d = SegmentProbe(image, firmware)
    mismatch = []
    heads = []
    addresses = []

    def capture(core):
        if core.pc == 0x970:
            addresses.append([signed(core.a)])
        if core.pc == 0x974:
            addresses[-1].append(core.a & 1023)

    for x, up, expected in heading:
        native = vector(d, 31, x, up, capture)
        radius = isqrt((x*x+up*up) & 0xFFFFFF)
        if native[1] != radius:
            raise ValueError(f"Unexpected radius at {x}/{up}")
        row = [x, up, radius, native[2], expected & 511]
        if native[2] != expected & 511:
            mismatch.append(row)
        heads.append(row)
    if len(addresses) != len(heading) or any(((0x280+q) & 1023) != a for q, a in addresses):
        raise ValueError("Unexpected index into the data ROM")
    detail = [[x, y, q, a] for (x, y, *_), (q, a) in zip(heads, addresses)
              if (x, y) in WRAP or (x, y) in ((0, 0), (1, 0), (-1, 0), (2, 0), (100, -1))]
    if [i for i in range(128) if firmware[512+i] & 255 == 1] != [111]:
        raise ValueError("Review the sine entries affected by negation after the first shift")
    if any(firmware[512+i] != sine(i) for i in range(128)):
        raise ValueError("Review the calculated quarter wave")
    vectors = []
    changes = []
    for k, speed, vx, vy in velocity:
        reduced = vector(d, 16, k, speed)[2:4]
        expanded = vector(d, 19, k, speed)[2:4]
        if [signed(value >> 8, 16) for value in expanded] != reduced:
            raise ValueError("Different command 13 middle words")
        if reduced != [component(k+128, speed), component(k, speed)]:
            raise ValueError("Coefficient reduction or signed product changed")
        row = [k, speed, *reduced, vx, vy]
        vectors.append(row)
        if reduced != [vx, vy]:
            changes.append(row)
    use = {f"{pc >> 8:02X}:{pc & 255:02X}": n for pc, n in sorted(d.hits.items())}
    outcomes = {pc: [d.decisions[int(pc.replace(':', ''), 16), flag] for flag in (False, True)]
                for pc in use if any(d.decisions[int(pc.replace(':', ''), 16), f] for f in (False, True))}
    return dict(romSha1=asm.REVISIONS["X2"], cx4Sha1=FIRMWARE, source=SOURCE,
                sourceSha256=sha256((asm.ROOT/SOURCE).read_bytes()).hexdigest(),
                fixtureSha256=sha256(FIXTURE.encode()).hexdigest(),
                managedSha256=digest(observations), angles=len(heads), velocities=len(vectors),
                headingSha256=digest(heads), velocitySha256=digest(vectors),
                headingDiff=mismatch, velocityDiff=changes, quotients=detail, visits=use, branches=outcomes,
                searchlight=host_heading(image, firmware), moth=host_moth(image, firmware))


def sine(index):
    return int(sin(pi*index/256)*(1 << 24))


def component(angle, speed, *, managed=False):
    index = angle & 127
    if angle & 128:
        index = 127-index
    coefficient = sine(index)
    if not managed:
        coefficient >>= 1
    if angle & 256:
        coefficient = -coefficient
    return (speed * (coefficient >> (8 if managed else 7))) >> 16


def model():
    """Project the historical helper independently. It never replaces a measured --execute run."""
    heads = []
    for x, up in PAIRS:
        i = min(127, (abs(up)*128-1)//isqrt(x*x+up*up)) if up else 0
        a = int(asin(i/128)*256/pi)
        if x < 0:
            a = 256-a
        if up < 0:
            a = -a
        heads.append([x, up, ((a+256) & 511)-256])
    velocities = [[a, s, component(a+128, s, managed=True), component(a, s, managed=True)]
                  for s in SPEEDS for a in range(512)]
    return dict(zip(CASES, (heads, velocities)))



def documents(report):
    managed = model()
    if (report["managedSha256"] != digest(managed) or report["fixtureSha256"] != sha256(FIXTURE.encode()).hexdigest()
            or report["romSha1"] != asm.REVISIONS["X2"] or report["cx4Sha1"] != FIRMWARE
            or report["source"] != SOURCE):
        raise ValueError("Review the measured polar inputs and helper projection")
    hd = report["headingDiff"]
    vd = report["velocityDiff"]
    equivalent = sum((raw & 511) == angle for x, up, length, raw, angle in hd)
    beyond = sum((x, up) in WRAP for x, up, *_ in hd)
    branches = report["branches"]
    lines = ["# X2 CX4 heading and polar velocity", "",
             f'The raw heading and masked managed result differed on {len(hd)} of {report["angles"]} pairs. '
             f'Of those, {equivalent} encode the same direction after reduction modulo 512 and {beyond} '
             'belong to overflow probes. The two unit displacements on the horizontal axis reach the word '
             'immediately before the inverse sine table. '
             f'Velocity differed by one subpixel in a single component on {len(vd)} of {report["velocities"]:,} trials.', "",
             "[Program listing](../native-cx4-programs/program.md#page-02) · "
             "[Inputs and traces](x2.json) · [Probe](../../../tools/parity/native_cx4_polar.py) · "
             "[Managed helper](../../../"+SOURCE+")", "",
             "## Command 1F and the saved angle", "",
             "The installed port service selects page 02. Command 1F begins at SNES `02:843E`, "
             "file `01043E`. At `09:5B` it sign-extends the low words of R0 and R1 to 24 bits, "
             "keeping dx and up in R8 and R9. `09:8E` retains only the low 24 bits of dx² + up². "
             "`02:32` supplies the root and `09:65` shifts it right by 12. The resulting integer radius "
             "is in R1. A 24-step division at `02:8C` uses (128 × |up| − 1) in R0 and this radius "
             "as the divisor. `09:74` reads the low ten bits of 0x280 plus the signed quotient. "
             "The high byte of that word and the saved signs select the quadrant. `09:8C` stores the "
             "result in R2 without a final nine-bit mask.", "",
             "The managed column shows `Heading(dx, up) & 511`. Its zero-up shortcut skips division. "
             "For (±1, 0) the original divides −1 by one. It selects word 0x27F. For (2, 0) the "
             "quotient truncates to zero and selects 0x280. For (0, 0) the loop still runs, returns "
             "+1 and selects 0x281. Both final headings for the zero vector are zero.", "",
             "| dx | up | Radius | Raw R2 | Managed | Interpretation |",
             "| ---: | ---: | ---: | ---: | ---: | --- |"]
    for x, up, radius, raw, cs in hd:
        kind = "Wrapped square sum" if (x, up) in WRAP else (
            "Same modulo 512" if (raw & 511) == cs else "Word 0x27F")
        lines.append(f"| {x} | {up} | {radius} | {raw} | {cs} | {kind} |")
    lines.extend(["",
        "At (4095, 90) the square sum still fits. At (4095, 91) the stored sum wraps to 90 "
        "and the radius drops to 9. The full-width length in the managed calculation does not wrap. "
        "The large inputs test arithmetic limits. Reachability from an active enemy remains open.", "",
        "### Sea Canthller", "",
        "The [wide test](../native-code/x2/x2-shared-03924f.md#039508) and "
        "[narrow test](../native-code/x2/x2-shared-039331.md#03952f) enter with M8/X8, "
        "D=0D58 hex. They take a 16-bit result from `$7F86` and reject values ≥256 before writing "
        "the low byte to +38 hex. The saved byte starts at AF hex. Otherwise the accepted range is "
        "(angle − half width, angle + half width]. They return in M8 with Z set for acceptance. "
        "The probe uses an active player and samples both calls with their own widths.", "",
        "| dx | up | Width / 2 | Angle | Raw R2 | Saved byte | Z |",
        "| ---: | ---: | ---: | ---: | ---: | ---: | ---: |"])
    lines.extend("| "+" | ".join(map(str, row))+" |" for row in report["searchlight"])
    lines.extend(["",
        "For (100, −1) a premature mask would replace the saved byte with zero. "
        "The [managed sweep](../../../XSharp.Enemies.X2/Enemies/Functional/SeaCanthllerSearchlight.cs) "
        "compares the masked heading directly. Neither chosen window accepts zero, 1 or 255. "
        "No change of hit decision follows for these specific small offsets.", "",
        "## Commands 10 and 13", "",
        "Command 10 enters at `02:8420`, file `010420`. `09:3C` sign-extends the low word "
        "of R1. Command 13 enters at `02:8426`, file `010426` and jumps to `03:DB` with "
        "the full signed 24-bit speed. Both mask R0 to nine bits and use X at angle +128 and up "
        "at angle. The index is the low seven bits, complemented when bit 7 is set. "
        "`02:D7` shifts the unsigned coefficient right once, then `02:E8` negates it if bit 8 "
        "is set. Arithmetic right shift by seven precedes each signed 24 × 24 product. "
        "Command 10 stores product bits 16–39 in R2 and R3. Command 13 stores bits 8–31. "
        "Reading the upper two bytes of each 24-bit command 13 result reproduced both signed "
        "command 10 low words for every trial with a sign-extended speed.", "",
        "The managed helper negates before a single shift by eight. For a negative component, "
        "the intermediate rounding changes the coefficient only when the low byte of the positive "
        "word is 1. The 128 checked entries have exactly one such index, 111. Its four negative "
        "uses explain every velocity difference. The neighboring speeds 322 and 324 agree, as do "
        "1920 and 2048. A speed appearing in an actor does not establish that it reaches these angles.", "",
        "| Heading | Speed | CX4 X | CX4 up | Managed X | Managed up |",
        "| ---: | ---: | ---: | ---: | ---: | ---: |"])
    lines.extend("| "+" | ".join(map(str, row))+" |" for row in vd)
    lines.extend(["", "### Morph Moth", "",
        "Both [release paths](../native-code/x2/x2-pool-fa37-22.md#03ac17) at `03:AC17` and "
        "[`03:B05D`](../native-code/x2/x2-morph-moth.md#03b05d) pass the phase and speed 1024 to command 13. There are seven phases and five "
        "paths per phase. At phase 163 the unmodified signed speeds at +1A and +1C hex are −427 "
        "and 925. The transformation keeps the Y word. Side 1 writes +1 to X. Sides 2 and 3 write −1. "
        "The JSON records phase, transformation flag, side, X and up. The tests stop at the stored words.", "",
        "## Verification", "",
        f'The direct commands executed {len(report["visits"])} distinct HG51B words and reached both '
        f'outcomes at {sum(all(v) for v in branches.values())} of {len(branches)} conditional sites. '
        "`02:92` sees no negative divisor in the radius calls. Host trials are separate. "
        "The JSON includes the ordered comparison digests, the exceptional rows, visit counts, "
        "false/true outcomes and selected [dx, up, quotient, data address] records. No coefficient "
        "table, original data ROM or movie is required to inspect the reports.", "",
        "Set `XSHARP_TEST_ROM_X2` to the supported USA image. Use the private CX4 data ROM and "
        "the .NET 9 SDK for an independent rerun with fresh C# outputs.", "", "```sh",
        'python -B tools/parity/native_cx4_polar.py --cx4 "$XSHARP_TEST_CX4" --execute',
        "```", "",
        "Add `--write` to regenerate both files after a reviewed run. Omitting `--execute` checks "
        "the device with a separate projection of the historical helper and the saved managed digest. "
        "The two managed tests use memory-only fixtures. They have no frame pacing, renderer or audio. "
        "All CX4 results here come from a bounded interpreter. Host busy timing, actual encounters "
        "and complete-scene equivalence remain open.", ""])
    return {"README.md": "\n".join(lines), "x2.json": json.dumps(report, indent=2)+"\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--cx4", required=True, type=Path, help="private CX4 data ROM")
    parser.add_argument("--execute", action="store_true", help="collect new managed outputs with .NET")
    parser.add_argument("--write", action="store_true", help="regenerate the comparison")
    args = parser.parse_args()
    if args.write and not args.execute:
        parser.error("--write requires fresh managed measurements with --execute")
    image = asm.load_game("X2")
    firmware = data_rom(args.cx4)
    observations = measured() if args.execute else model()
    report = measure(image, firmware, observations)
    asm.verify(documents(report), DEST, args.write)
    print(f'Checked {report["angles"]} headings and {report["velocities"]} velocities')


if __name__ == "__main__":
    main()
