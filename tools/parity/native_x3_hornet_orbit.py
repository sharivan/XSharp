"""X3 USA. Compare the orbit and the single tracker dispatch decision independently."""
import argparse
from collections import Counter
from itertools import product
from pathlib import Path

import annotated_routines as asm
from managed_clock_control import run_control
from managed_field_symbols import DEC29, SYMBOL_CHECK, documents, source_bytes
from native_probe import Probe, C, N, Z

PAGE = asm.ROOT / "docs/parity/cloud-reviews/x3-hornet-orbit.md"
CURRENT = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
BODY, SHOT = 0x0D18, 0x1318
FLAGS = (0, 64, 128, 192)
CAPACITY = (0, 1, 2, 3, 4, 132)


def require(value, message):
    if not value:
        raise ValueError(message)


def flight(image, tracking, reverse, clock, old):
    p = Probe(image, db=6, d=BODY, y=0x58)
    p.put(0x09CC, clock)
    p.put(BODY + 4, 0x1FA765, 3)
    p.put(BODY + 7, 0x0866E5, 3)
    p.put(BODY + 2, 8 if tracking else 2)
    p.put(BODY + 58, old)
    p.put(BODY + 60, reverse)
    accesses = []
    original = p._data

    def watch(name, mode, arg, pc):
        if pc in (0x39A18E, 0x39A198):
            require((name, mode, p.db, p.m, p.ix) == ("LDA", "wx", 6, 8, 8), "Changed orbit read")
            accesses.append((pc, p.x, p._effective(mode, arg)))
        return original(name, mode, arg, pc)

    p._data = watch
    p.run(0x39A160)
    distance = 2 if (tracking or reverse) and not clock & 1 else 1
    index = (old + (-distance if reverse and not tracking else distance)) & 255
    x, y = 0x06EAE5 + index, 0x06EBE5 + (index & 127)
    require(accesses == [(0x39A18E, index, x), (0x39A198, index & 127, y)], "Wrong index")
    raw_y = p.byte(y) + 8
    expected = (index, 0x1F0065 | (p.byte(x) << 8), 0x0800E5 | ((raw_y & 255) << 8))
    actual = (p.byte(BODY + 58), p.word(BODY + 4) | (p.byte(BODY + 6) << 16),
              p.word(BODY + 7) | (p.byte(BODY + 9) << 16))
    require(actual == expected, "Path or retained fractions changed")
    require((p.d, p.db, p.m, p.ix, p.x, p.y, p.a & 255) == (BODY, 6, 8, 8, index & 127, 88, raw_y & 255),
            "Unexpected orbit return registers")
    expected_flags = (C if raw_y > 255 else 0) | (N if raw_y & 128 else 0) | (Z if not raw_y & 255 else 0)
    require(p.p & (C | Z | N) == expected_flags, "Unexpected orbit return flags")
    return actual


def dispatch(image, flags, capacity, free):
    p = Probe(image, db=6, d=BODY)
    for offset, value in ((0, 1), (1, 2), (2, 8), (3, 8), (10, 0x53),
                          (22, 0x52), (39, 17), (59, capacity), (63, flags)):
        p.put(BODY + offset, value)
    p.put(BODY + 5, 8100, 2)
    p.put(BODY + 8, 2150, 2)
    for slot in range(SHOT + 64 * free, 0x1518, 64):
        p.put(slot + 1, 1)
    p.run(0x39A091)
    attempt = int(0x39A1A1 in p.trace)
    made = int(0x39A1B1 in p.trace)
    phase = p.byte(BODY + 3)
    remaining = p.byte(BODY + 59)
    sent = p.byte(SHOT + 11) if made else 0
    expected = 12 if flags and capacity != 4 else 8 if capacity == 0 else 10
    require((phase, attempt, made) == (expected, int(expected == 10), int(expected == 10 and free)),
            "Changed signal decision")
    require((remaining, sent) == (capacity - made, (128 | remaining) if made else 0),
            "Changed capacity or bee parameter")
    if made:
        require((p.byte(SHOT + 10), p.byte(SHOT + 55), p.word(SHOT + 56),
                 p.word(SHOT + 5), p.word(SHOT + 8)) == (0x21, 2, BODY, 8084, 2170), "Wrong bee")
    require((p.d, p.db, p.m, p.ix) == (BODY, 6, 8, 8), "Unexpected dispatch width")
    return phase, remaining, attempt, made, sent


def samples(image):
    path = {key: flight(image, *key) for key in product((0, 1), (0, 1), (0, 1), range(256))}
    signals = {key: dispatch(image, *key) for key in product(FLAGS, CAPACITY, (0, 1))}
    return path, signals


CONTROL = "XSharp.Bosses.X3/Controllers/BlastHornetControl.cs"
SOURCES = (CONTROL, "XSharpShared/Math/Fixed/FixedSingle.cs", "XSharpShared/Math/Fixed/Geometry/Vector.cs")
PROGRAM = r"""
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var assembly = Assembly.LoadFrom(Path.Combine(directory,"XSharp.Bosses.X3.dll"));
var actor = assembly.GetType("XSharp.Bosses.X3.BlastHornetControl", true)!;
var fly = actor.GetMethod("Fly", instance)!;
var index = actor.GetProperty("OrbitIndex", instance)!;
var reverse = actor.GetField("reverse", instance)!;
var place = actor.GetProperty("Origin", instance)!;
Vector origin = new(0x1FA7 + FixedSingle.FromSubpixels(101), 0x0866 + FixedSingle.FromSubpixels(229));
object NewActor() => Activator.CreateInstance(actor, origin)!;
var hornet = NewActor();
for (int tracking = 0; tracking < 2; tracking++)
for (int turn = 0; turn < 2; turn++)
for (int clock = 0; clock < 2; clock++)
for (int phase = 0; phase < 256; phase++)
{
    place.SetValue(hornet, origin);
    index.SetValue(hornet,phase);
    reverse.SetValue(hornet, turn==1);
    fly.Invoke(hornet, new object[] {clock,tracking==1});
    var v=(Vector)place.GetValue(hornet)!;
    Console.WriteLine($"F {tracking} {turn} {clock} {phase} {index.GetValue(hornet)} {v.X.RawValue>>8} {v.Y.RawValue>>8}");
}
var input = actor.GetNestedType("Input")!;
var state = actor.GetProperty("State", instance)!;
var shots = actor.GetProperty("BeesRemaining", instance)!;
var tracker = actor.GetMethod("AdvanceTracker", instance)!;
var returned = actor.GetField("beesReturned", instance)!;
var constructor = input.GetConstructors().Single(c => c.GetParameters().Length>1);
foreach (int flags in new[] {0,64,128,192})
foreach (int count in new[] {0,1,2,3,4,132})
foreach (int free in new[] {0,1})
{
    var owner = NewActor();
    shots.SetValue(owner,count & 127);
    returned.SetValue(owner, count == 132);
    state.SetValue(owner,Enum.Parse(state.PropertyType, "Dispatch"));
    object[] args2 = constructor.GetParameters().Select(p => p.Name switch
    {
        "Player" or "Camera" => (object)origin,
        "FreeShots" => free,
        "TrackerFinished" => flags != 0,
        _ => p.DefaultValue!
    }).ToArray();
    var result=tracker.Invoke(owner,new[] {constructor.Invoke(args2)})!;
    var batch=result.GetType().GetProperty("Shots")!.GetValue(result)!;
    object Field(string field) => batch.GetType().GetProperty(field)!.GetValue(batch)!;
    int sub=state.GetValue(owner)!.ToString() switch {"Dispatch"=>8, "BeeDelay"=>10, "EndSignal"=>12, _=>throw new Exception()};
    Console.WriteLine($"D {flags} {count} {free} {sub} {shots.GetValue(owner)} {Field("Attempts")} {Field("Count")} {Field("FirstArgument")}");
}
"""


def compiled(directory):
    directory = Path(directory).resolve(strict=True)
    inputs = documents(directory, SOURCES, revision=DEC29)
    return run_control(directory, PROGRAM, inputs)



def compare(lines, path, signals):
    remaining = {"F": set(path), "D": set(signals)}
    for line in lines:
        kind, values = line.split(" ", 1)
        row = tuple(map(int, values.split()))
        require(kind in remaining, "Unknown controller result")
        key = row[:4 if kind == "F" else 3]
        require(key in remaining[kind], "Repeated or unknown input")
        remaining[kind].remove(key)
        if kind == "F":
            require(row[4:] == path[key], f"Changed flight {key}")
        else:
            state, raw, attempts, made, argument = signals[key]
            require(len(row) == 8 and (state, raw & 127, attempts, made, argument) ==
                    (*row[3:7], row[7] if made else 0), f"Changed dispatch {key}")
    require(not any(remaining.values()), "Incomplete comparison")


def verify_source():
    for name in SOURCES:
        require(source_bytes(name, revision=DEC29) == source_bytes(name, revision=CURRENT),
                "Changed code " + name)


SITES = (
    (0x39A162, "Phase $08 uses the tracking clock regardless of reversal."),
    (0x39A16F, "Even tracking visits add a second step."),
    (0x39A17C, "Even reversed visits decrement a second time."),
    (0x39A186, "Ordinary forward flight takes one step on either parity."),
    (0x39A18E, "Read the new whole-byte phase in DBR $06."),
    (0x39A195, "Fold the vertical phase to seven bits."),
    (0x39A198, "Use the folded index to read raw Y."),
    (0x39A19C, "C clear on entry. Retain the other coordinate bytes."),
    (0x39A093, "Test either lock or expiry in the owner byte."),
    (0x39A099, "Compare the entire capacity byte, including bit seven."),
    (0x39A09F, "With Z set, wait at substate eight."),
    (0x39A0A1, "Request a free shot before changing to delay."),
    (0x39A0A9, "Install the closing signal before substate twelve."),
)


def listing(image):
    for address, note in SITES:
        op = asm.decode(image, address, 8, 8)
        yield (f"| `{asm.label(address)}` | `{asm.offset(address):06X}` | "
               f"`{op.mnemonic} {op.operand}` | {note} |")


def orbit(path, tracking, reverse, start):
    index = 0
    for age in range(1, 513):
        index = path[tracking, reverse, (start + age - 1) & 1, index][0]
        if not index and age % 2 == 0:
            return age
    raise ValueError("Unclosed orbit")


def render(image, path, signals):
    counts = Counter(s[0] for s in signals.values())
    cycles = [orbit(path, t, r, c) for t, r, c in product((0, 1), repeat=3)]
    require(cycles == [256, 256] + [512] * 6, "Phase and clock changed")
    require(counts == {8: 2, 10: 16, 12: 30}, "Changed decision count")
    url = "https://github.com/sharivan/XSharp/blob/"
    sites = "\n".join(listing(image))
    return f"""# X3 USA · Blast Hornet orbit and empty swarm capacity

**With four bees out and no tracker notification the owner waits.**
A later notification ends that wait. A full projectile pool with
positive capacity has a different effect. It postpones the next request
without spending capacity.

The [earlier listing](../native-code/x3/x3-blast-hornet.md) left this
as a comparison to check. The isolated CPU and the compiled control
agree on {len(path):,} flight updates and all {len(signals)} measured dispatch decisions.
These tests address the X3 boss only. The X1 and X2 games have no
instance of this encounter.

## Orbit input, registers and result

Use the X3 USA image `{asm.REVISIONS["X3"]}`. At $39:A160 set D to
$0D18, A and index widths to eight bits, DBR to $06 and Y to $58.
The initial position is $1FA7 plus 101/256 horizontally and $0866
plus 229/256 vertically. Cross all 256 input phases at +$3A with
main phase +$02 equal to 2 or 8, both values of bit zero in +$3C
and both parities of $09CC. Sample **after** the phase change.

| Mode | Odd counter | Even counter | Return of phase and parity |
|---|---:|---:|---:|
| Forward, main 2 | +1 | +1 | {cycles[0]} |
| Reverse, main 2 | −1 | −2 | {cycles[2]} |
| Tracking, main 8, either reversal bit | +1 | +2 | {cycles[4]} |

The last column composes the measured transitions from phase 0
with alternating counter parity. It assumes the mode stays fixed.
A live boss can change its mode before closing this orbit.

X comes from $06:EAE5 (file $036AE5, 256 bytes). Y comes from
$06:EBE5 (file $036BE5, 128 bytes) plus eight. The high integer
byte and the fractional byte of each coordinate survive. On return X
holds the masked index, Y is still $58 and low A contains the new
low Y coordinate. C, N and Z reflect the vertical addition. The
separate return-to-path target at $39:9F50 uses raw Y.

## Signal decision at $39:A091

Set local +$03 to 8. Cross +$3F values $00, $40, $80 and $C0
with +$3B values $00…$04 and $84, each with zero or one free
projectile record. In the managed fixture represent $84 by capacity
four with the all-returned flag already set. Some combinations are
independent branch controls and may never arise in the room.

| Notification | Raw count | Result | Cases |
|---|---|---|---:|
| Neither bit | $00 | Remain in dispatch, no attempt | {counts[8]} |
| Neither bit with nonzero count, or a notification with exactly $04 | See condition | Attempt and enter delay | {counts[10]} |
| Either bit | Any tested value except $04 | End signal | {counts[12]} |

Of the 16 attempts, {sum(r[3] for r in signals.values())} succeed. A successful
slot at $1318 receives ID $21, role 2, owner $0D18 and the decremented
capacity OR $80 as its argument. A rejected attempt still enters delay.
The comparison checks substate, low seven capacity bits, attempts, writes
and the argument only when allocated. Tracking movement is a separate
test. The managed call advances the body before making this decision,
so spawn coordinates are excluded from that comparison.

The [projectile and enemy passes](../../../tools/parity/test_x3_banks08_3f.py)
also exercise a missed tracker then four actual launches at 66, 93, 120
and 147. With no return or expiry, 174 through 199 stay in dispatch.
Setting $40 on the following visit reaches substate twelve. For live
child callbacks see the [tracker checks](../../../tools/parity/test_x3_hornet_tracker.py).

## Selected instructions

The listed instructions enter with A8 and X8. The child allocator
widens the index registers and restores byte widths before returning.

| SNES | File | Instruction | Role |
|---|---|---|---|
{sites}

## Reproduction and limits

The [compiled build]({url}{DEC29}/{CONTROL}#L357-L418) is pinned to
`{DEC29}`. Portable symbols check the control and both fixed-point
sources. These three files agree with `{CURRENT}`, including the
[flight helper]({url}{CURRENT}/{CONTROL}#L457-L465). The comparison
invokes Fly and AdvanceTracker in isolation. Room admission, full
projectile lifetimes, hit resolution and rendered frames are separate.

In `tools/parity` set the approved private X3 image path. Use a local
.NET 9 integration build with portable symbols for the optional check.

```sh
python -B native_x3_hornet_orbit.py --write
python -B native_x3_hornet_orbit.py --assemblies "$XSHARP_TEST_HORNET_ASSEMBLIES"
python -B -m unittest test_x3_hornet_orbit test_x3_hornet_orbit_host
```
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--assemblies", type=Path)
    parser.add_argument("--write", action="store_true")
    options = parser.parse_args()
    image = asm.load_game("X3")
    path, signals = samples(image)
    if options.assemblies:
        verify_source()
        compare(compiled(options.assemblies), path, signals)
    text = render(image, path, signals)
    if options.write:
        PAGE.write_text(text, encoding="utf-8", newline="\n")
    else:
        require(PAGE.read_text(encoding="utf-8") == text, "Regenerate Hornet report")
    print(f"{len(path)} flight steps and {len(signals)} decisions checked")


if __name__ == "__main__":
    main()
