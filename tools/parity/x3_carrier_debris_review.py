"""Regenerate B355, X3 carrier crash and the small-pool fragments."""
import argparse
from pathlib import Path

import native_x3_carrier_debris as study


DEST = study.asm.ROOT/"docs/parity/cloud-reviews/b355-carrier-debris.md"


def location(bus):
    return f"${study.asm.label(bus)} / ${study.asm.offset(bus):06X}"


def selected(image):
    rows = []
    for addr, m, x, note in (
        (0x07C3DF, 8, 8, "Subtract gravity and integrate the clamped downward velocity."),
        (0x07C3E3, 8, 8, "Resolve terrain. The replay supplies the observed result of this call."),
        (0x07C3E9, 8, 8, "Test bit two of the field at +2B. Clear goes to the airborne burst."),
        (0x07C3EF, 8, 8, "Set carrier mode four. +02 is cleared next."),
        (0x07C3F5, 8, 8, "Copy queue +12 to absolute scratch. $0001 becomes zero."),
        (0x07C3FD, 8, 8, "Pass subtypes 2 through 16 as byte A."),
        (0x07C401, 8, 8, "Carry set stops the loop on the first failed request."),
        (0x02D85E, 16, 16, "Require a zero word, including the mode byte."),
        (0x02D9D5, 8, 16, "Claim the slot selected in X."),
        (0x02D9F1, 8, 16, "Keep the parameter in +0B until the small-pool visit."),
        (0x02DA00, 16, 16, "Clear absolute scratch, leaving the slot's own +0C word intact."),
        (0x02DA05, 16, 16, "Copy integer X. +04 keeps its old fraction."),
        (0x02DA0A, 16, 16, "Copy integer Y. +07 keeps its old fraction."),
        (0x00DB1B, 8, 8, "Index by twice $2B. $00:F57D contains $F67C."),
        (0x00F67C, 8, 8, "Dispatch the shared fragment worker."),
        (0x02FD5E, 8, 16, "Select a script in group $27 using the incoming parameter."),
        (0x02FD6D, 16, 16, "Set the two acceleration bytes to $30 and zero."),
        (0x02FD6F, 16, 16, "First draw selects horizontal velocity with mask $000E."),
        (0x02FD7C, 16, 16, "Second draw selects upward velocity with the same mask."),
        (0x02FD92, 8, 16, "Replace +0B with (D minus $1818) AND $20."),
        (0x02FDA9, 8, 8, "Latch activity bit six for nonpositive incoming upward speed."),
        (0x02FDAD, 16, 8, "Read a possible per-slot Y limit. All fifteen have zero here."),
        (0x02FDC4, 8, 8, "Increment age even on the release visit."),
        (0x02FDC6, 8, 8, "Compare pre-motion position with the wide camera window."),
        (0x02FDD5, 8, 8, "Outside the window, release this $2B before moving."),
        (0x02FDD9, 8, 8, "Subtract acceleration before applying both velocities."),
        (0x02FDDD, 8, 8, "Advance the pose timer."),
        (0x02FDE3, 8, 8, "Carry receives the low bit of age."),
        (0x02FDE8, 8, 8, "For +0B=$20 skip odd ages."),
        (0x02FDEC, 8, 8, "For +0B=0 skip even ages."),
        (0x02FDEE, 8, 8, "Test the narrower post-motion window before queueing."),
    ):
        ins = study.asm.decode(image, addr, m, x)
        rows.append(f"| {location(addr)} | {m}/{x} | `{ins.mnemonic} {ins.operand}` | {note} |")
    return "\n".join(rows)


def render(image, result):
    pieces, commands, stats = result
    study.require(study.fingerprint(commands) == study.COMMAND_SHA, "Unexpected impact sequence")
    study.require(study.asm.read(image, 0x00F57D, 2) == b"\x7c\xf6", "Different worker")
    owners = []
    for j, f in enumerate(pieces):
        owners.append(f"| ${f.owner:04X} | {j+2} | {j+9} | {location(f.script)} | "
                      f"{f.vx} | {f.vy} | {f.first}–{f.last} | {f.entries} | {f.released} |")
    total = sum(f.entries for f in pieces)
    return f"""# B355, X3 carrier impact and the 15 small fragments

X3 USA, SHA-1 `{study.asm.REVISIONS["X3"]}`. The carrier hits the floor
at opening update **1138**, completed video observation **2357**.
The effect queue receives **zero** fragment requests on that update.
The next two receive seven and eight. The last request is at 2429
and the last two records release at 2435.

This follows [the airborne bursts](b355-aircraft-trails.md) and
[carrier routine](../native-code/x3/x3-actor-17.md) through the ground
branch. X3 uses the small pool here. The projectile table entry $2B
belongs to another pool. No equivalent scene is asserted for X1 or X2.

## Before and after the crash

At 2356, D=$0D18 has mode 2, substate 2, integer coordinates
(2690, 1166), Y fraction $60 and signed upward velocity −1472.
The cap is −1408 before acceleration. Integration produces 1172.$20
and the observed contact corrects this to 1174.$20. The playback
supplies this terrain result and +$2B=$04. It tests the motion before
the terrain call and the entire allocation loop afterward.
The carrier enters mode 4, holds one visit at 2358 and releases at 2359.
On contact it makes no further body submission.

The previous seed at $09D6 is $5160. One ordinary draw reaches $F454,
the seed in all 30 entry and success callbacks. At those callbacks
$09CB=$68, $09CC=$73 and the camera is (2560, 1022). The fragment
pass uses the final (2560, 1024). The producer takes no random draws.
The small-pool scheduler initializes each success once in address order.
Two draws per success give $D89A before the next update. With N available
slots, the loop issues min(N+1, 15) requests and takes 2 × min(N, 15)
draws in the subsequent pass. The first failure ends the loop.
Tests cover capacities 0 through 16 with alternating holes.

The pool has 40 slots of 32 bytes at $1818–$1D17. The first seven
activity words are occupied. At $18F8 a retired $0502 leaves the
first vacancy. Allocation keeps the existing fractional coordinates,
copies the integer words, group +$16, bias +$18, attributes +$11 and
queue +$12. Here every fragment begins at the same integer origin
with zero fractions, group $27, bias zero, attributes $69 and queue 4.
The activity byte starts at one and the worker changes mode zero to one.
The subtype gives the initial script. Only afterward does the worker
repurpose +$0B for the blinking phase. A free slot with a stale nonzero
+$0C can impose a separate Y bound. A synthetic test exercises that branch.

## Selected executed instructions

The first column pairs SNES bus and headerless LoROM file offset.
DBR=$06. The two widths are accumulator and index bits before each
instruction. At $02:D9C0 the caller passes M8/X8. A successful request
restores the saved status, clears carry and returns its input parameter
in byte A. The final successful comparison against $10 sets carry and
zero again. The caller returns at $07:C40C with M8/X8 and D=$0D18.

| Bus / file | M/X | Decoded instruction | Effect |
| --- | --- | --- | --- |
{selected(image)}

## Motion and lifetime

The draw service at {location(0x04BE35)} uses the high byte of
three times the seed as the next high byte and adds it to the old
low byte modulo 256. The mask selects eight signed words in each table.

| Bus / file | Field | 1/256 pixels per update |
| --- | --- | --- |
| {location(0x06DAE6)} | +$1A, X | {", ".join(map(str, study.speeds(image, 0x06DAE6)))} |
| {location(0x06DAF6)} | +$1C, upward Y | {", ".join(map(str, study.speeds(image, 0x06DAF6)))} |

The three-byte pointer at {location(0x3F8075)} gives
{location(0x3F9B4D)}. Add the relative word at twice the input
subtype to this base. Each script repeats one pose with a 16-visit
timer at +$13. The pose at +$17 keeps bit 7 set. For age a at +$10,
including zero at allocation, X=2690×256+a×VX and
Y=1174×256−a×VY+24×a×(a+1). The independent formulas use the
initial speeds in the table and apply to these observed records only.

The release window before motion is X [−64, 320), Y [−64, 288)
relative to the camera. For the allowed parity, the submission
window after motion is X [−32, 288), Y [−32, 256).
The six queues are separate. Here $00EB counts up to 32 pointers at
$07C0. A full queue can reject the pointer while retaining +$0E=$81.
A missing entry alone does not mean the record has been freed.

Each range below refers to CPU submissions every second visit,
before the subsequent OAM transfer. The final column is the first
vacant observation. Speeds and poses are decimal.

| Slot | Subtype | Pose | Script bus / file | VX | VY | CPU range | Entries | Free |
| --- | ---: | ---: | --- | ---: | ---: | --- | ---: | ---: |
{chr(10).join(owners)}

The 15 lifetimes have {stats['live']:,} occupied snapshots.
Phase admits {stats['attempts']} submission attempts. The narrower window
rejects {stats['attempts']-total}, leaving **{total}**. The first and last
packets with debris reach OAM processing at 2359 and 2430.
These numbers count actor requests. They do not measure pixel parity.

## Engine handoff and verification

At `78be450ea58391343df487a277d8339b13e9d38e`,
`X3IntroControl.AdvanceCarrier` sets `CarrierBreak` and clears
`CarrierPresent` at lines 263–264. `X3IntroScene` then calls
`X3IntroTrail.Emit`. Its airborne branch requires `CarrierPresent`.
I found no consumer of `CarrierBreak` there. Check the seed after opening
update 1138, actual pool vacancies, the empty first submission and the
subsequent alternating submissions before comparing the visible poses.

The cold-start controls use [the earlier private captures](b355-aircraft-trails.md).
The held run adds button A at 2418 and keeps complete low WRAM through
the last release. The neutral observer and held run agree on all fifteen
records from 2356 through 2418. The pool replay checks all 40 records
from 2357 through 2413. Another producer claims $1818 on 2414. From
2414 through 2435 only the fifteen relevant slots are checked.
This gives 2,610 independent 32-byte comparisons, plus the body and
queue checks. The neutral run and held run both match every command
including slot, queue, integer coordinates, attributes, group, pose,
bias and two-byte ID. The SHA-256 of those decimal CSV rows in CPU order
with an LF per record is `{study.COMMAND_SHA}`.

Use `XSHARP_TEST_ROM_X3` for the headerless image and set
`XSHARP_TEST_X3_AIRCRAFT` to the private directory with `normal`,
`trails` and `held` from the earlier studies. From `tools/parity` run
`python -B -m unittest test_x3_carrier_debris`.
`python -B x3_carrier_debris_review.py --write` regenerates the report
from the ROM. Add `--captures "$XSHARP_TEST_X3_AIRCRAFT"` to repeat
the three-run comparison before rendering. Keep every capture outside Git.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--captures", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = study.asm.load_game("X3")
    result = study.verify(args.captures, image) if args.captures else study.replay(image)
    text = render(image, result)
    if args.write:
        DEST.write_text(text, encoding="utf-8", newline="\n")
    elif DEST.read_text(encoding="utf-8") != text:
        raise SystemExit("Different B355 debris")


if __name__ == "__main__":
    main()
