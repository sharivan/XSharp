"""X2 B65. Locate each Strike Chain command relative to admission and late dispatch."""
import argparse
import json

import annotated_routines as asm
import test_x2_strike_receivers as receivers
from test_x2_strike_receivers import BODY, PLAYER, W, Watch, clear, counterfire, fork


DEST = asm.ROOT / "docs/parity/cloud-reviews/b65-strike-commands"
DIRECT = 0x08B79A
FALL = 0x0898CD
MODES = (
    "open", "edge-off", "count-1", "count-2", "pending", "lock", "busy",
    "8 slots", "9 slots", "low $00", "low $FF", "one unit", "late lock",
    "bit 6", "late pass",
)


def setup(p, image, charged):
    # Use the same prepared player and four receiver visits as the B51 control.
    counterfire(p, image, 12, 4 if charged else 0)
    p.d = PLAYER
    p.put(PLAYER + 17, 0)
    p.put(PLAYER + 59, 0 if charged else 64)
    p.put(PLAYER + 2, 8)
    p.put(PLAYER + 3, 1)
    p.put(0x09D3, 30)  # Last pair, to exercise wrap.
    p.put(0x09D4, 30)


def prepare(p, mode):
    values = {
        "edge-off": (PLAYER + 0x3B, 0), "count-1": (PLAYER + 0x35, 1),
        "count-2": (PLAYER + 0x35, 2), "pending": (0x1F1E, 13),
        "lock": (PLAYER + 0xA5, 4), "busy": (PLAYER + 0x7D, 1),
        "low $00": (0x1FC4, 0xC000, 2), "low $FF": (0x1FC4, 0xC0FF, 2),
        "one unit": (0x1FC4, 0xC100, 2), "late lock": (PLAYER + 0x3D, 1),
        "bit 6": (PLAYER + 0x87, 64), "late pass": (0x1F35, 255),
    }
    if mode in values:
        p.put(*values[mode])
    elif mode in ("8 slots", "9 slots"):
        for i in range(int(mode[0])):
            p.put(W + 64 * i, 1)
    elif mode != "open":
        raise ValueError(mode)


def run_gate(p, entry):
    if entry == FALL:
        p.run(entry, stop={0x0898DC}, limit=5000)
    elif entry == DIRECT:
        p.a = 4
        p.run(entry, limit=5000)
    else:
        raise ValueError(entry)


def events(p, log, age):
    def watch(pc):
        if pc in (0x008549, 0x00851E):
            log.append((age, p.trace[-1], pc, p.a & 255, p.d, p.m, p.ix, p.byte(0x09D3)))
    return Watch(watch)


def ring(p):
    # No consumer runs in these slices. The starting offset is $1E.
    return [p.word(0x09A2 + ((30 + i) & 31)) for i in range(0, (p.byte(0x09D3) - 30) & 31, 2)]


def admission(start, image, entry, charged, mode):
    p = fork(start)
    setup(p, image, charged)
    prepare(p, mode)
    before = p.word(0x1FC4)
    slot = W + (512 if mode == "8 slots" else 0)
    command, table, armed = [], [], []

    def watch(pc):
        if pc == 0x08C513:
            table.append((p.db, p.x, p.m, p.ix, p.byte((p.db << 16) + 0xAFC4 + p.x)))
        if pc == 0x008549:
            command.append((p.trace[-1], p.a & 255, p.d, p.m, p.ix, p.byte(0x1F1E),
                            p.byte(slot), p.byte(PLAYER + 0x35)))
        if pc in (0x08B737, 0x08B7EA):
            armed.append(p.x)

    p.trace = Watch(watch)
    run_gate(p, entry)
    actors = [i for i in range(9) if p.byte(W + i * 64) and p.byte(W + i * 64 + 10) in (12, 21)]
    pairs = ring(p)
    if pairs != [a[1] for a in command]:
        raise AssertionError((entry, charged, mode, pairs, command))
    return dict(actors=actors, table=table, calls=command, pairs=pairs, armed=armed,
                delta=before - p.word(0x1FC4), post=p.byte(0x1F1E),
                subtype=p.byte(slot + 11), count=p.byte(PLAYER + 0x35),
                bit6=p.byte(PLAYER + 0x87) & 64)


def retry(start, charged, *, reset=True, step=False):
    p = fork(start)
    p.d = PLAYER
    if reset:
        p.run(0x00CE8F, stop={0x00CE92})
    p.put(PLAYER + 0x3B, 0 if charged else 64)
    p.put(PLAYER + 0x59, 4 if charged else 0)
    p.put(0x09D3, 30)
    p.put(0x09D4, 30)
    before = p.word(0x1FC4)
    log = []
    p.trace = events(p, log, -1)
    run_gate(p, FALL)
    active = 0x08B737 in p.trace
    energy = before - p.word(0x1FC4)
    if step:
        p.trace = events(p, log, 0)
        p.run(0x00CEAB, stop={0x00CF10}, limit=38000)
    return (active, energy, before - p.word(0x1FC4), p.byte(PLAYER + 0x35),
            [r[3] for r in log if r[2] == 0x8549])


def lifetime(start, image, charged):
    p = fork(start)
    setup(p, image, charged)
    log = []
    p.trace = events(p, log, -1)
    run_gate(p, FALL)
    same = retry(p, charged, reset=False)
    samples = []
    for age in range(60):
        cursor = p.byte(0x09D3)
        clear(p, 4 + age)
        p.put(0x09D3, cursor)
        p.trace = events(p, log, age)
        p.run(0x00CEAB, stop={0x00CF10}, limit=38000)
        if age == 0 or p.byte(W + 1) == 10 or not p.byte(W):
            samples.append((age, p.byte(W + 1), p.byte(PLAYER + 0x35),
                            p.byte(PLAYER + 0x7D), p.byte(0x1F35),
                            retry(p, False, step=True), retry(p, True, step=True)))
        if not p.byte(W):
            break
    else:
        raise AssertionError("Chain did not retire")
    if [w & 255 for w in ring(p)] != [call[3] for call in log]:
        raise AssertionError("A ring writer is missing or out of order")
    return dict(last=age, calls=log, commands=ring(p), same=same, samples=samples)


def collect():
    receivers.StrikeReceivers.setUpClass()
    case = receivers.StrikeReceivers()
    starts = {x: case._prefix(9, 75, x - 1832, 6, 4) for x in (1888, 1923)}
    gates = {(entry, charged, mode): admission(starts[1888], case.image, entry, charged, mode)
             for entry in (FALL, DIRECT) for charged in (False, True) for mode in MODES}
    routes = {(x, charged): lifetime(p, case.image, charged)
              for x, p in starts.items() for charged in (False, True)}
    return gates, routes


def validate(gates, routes):
    def check(label, actual, wanted):
        if actual != wanted:
            raise AssertionError((label, actual, wanted))

    check("matrix", set(gates), {(e, c, m) for e in (FALL, DIRECT)
                                for c in (False, True) for m in MODES})
    for (entry, charged, mode), gate in gates.items():
        early = mode in ("count-2", "pending", "lock", "9 slots", "low $00", "low $FF")
        early |= charged and mode in ("count-1", "busy")
        early |= not charged and entry == FALL and mode == "edge-off"
        active = not early and mode != "late lock"
        idx = 8 if mode == "8 slots" else 0
        initial = {"count-1": 1, "count-2": 2}.get(mode, 0)
        calls = []
        post = (13 if mode == "pending" else 0) if early else (22 if charged else 13)
        if charged and not early:
            calls.append((0x08C518, 0x47, PLAYER, 8, 8, post, 0, initial))
        if mode == "bit 6":
            calls.append((0x08B72D if entry == FALL else 0x08B7E0, 3, PLAYER, 8, 16, post, 0, initial))
        expected = dict(actors=[idx] if active else [],
                        table=[] if early else [(6, 12 + int(charged), 8, 8, 71 if charged else 255)],
                        calls=calls, pairs=[c[1] for c in calls],
                        armed=[W + idx * 64] if active else [], delta=0 if early else 128,
                        post=post, subtype=int(mode == "late pass"), count=initial + int(active), bit6=0)
        check((entry, charged, mode), gate, expected)

    check("routes", set(routes), {(x, c) for x in (1888, 1923) for c in (False, True)})
    for (x, charged), route in routes.items():
        near = x == 1888
        last = 24 if near else 36
        first = (15 if near else 20) if charged else (7 if near else 16)
        calls = [(-1, 0x08C518, 0x8549, 0x47, PLAYER, 8, 8, 30) if charged else
                 (0, 0x01985C, 0x8549, 0x46, W, 8, 8, 30)]
        if charged:
            calls.extend((first + i, 0x08DB0D, 0x851E, 0x20, BODY, 8, 16, i * 2) for i in range(3))
        calls.append((first + (3 if charged else 0), 0x08E0F3, 0x851E, 0x23, BODY, 8, 8, 6 if charged else 0))
        check((x, charged, "calls"), route["calls"], calls)
        check((x, charged, "ring"), route["commands"],
              [calls[0][3]] + [((0xE3 if near else 0xD2) << 8) | c[3] for c in calls[1:]])
        check("same visit", route["same"], (False, 0, 0, 1, []))
        check("end", route["last"], last)
        expected = [(age, phase, 1, int(charged), 255,
                     (True, 128, 0, count, []), (False, 0, 0, count, []))
                    for age, phase, count in ((0, 2, 1), (last - 1, 10, 0))]
        expected.append((last, 0, 0, 0, 0, (True, 128, 128, 1, [70]), (True, 128, 128, 1, [71])))
        check((x, charged, "retry"), route["samples"], expected)


def receipt(gates, routes):
    validate(gates, routes)
    rows = []
    for mode in MODES:
        forms = []
        for entry in (FALL, DIRECT):
            for charged in (False, True):
                g = gates[entry, charged, mode]
                label = "early exit"
                if g["table"]:
                    label = "slot " + str(g["actors"][0]) if g["actors"] else "no activation"
                    if g["subtype"]:
                        label += " subtype 1"
                    if g["pairs"]:
                        label += " " + " ".join(f"${v:02X}" for v in g["pairs"])
                forms.append(label)
        rows.append([mode, *forms])
    return {"game": "X2 USA", "admissions": len(gates), "gates": rows,
            "routes": [[x, int(c), r["last"], [a[0] for a in r["calls"]],
                        [f"${v:04X}" for v in r["commands"]]] for (x, c), r in sorted(routes.items())]}


# These are already reviewed instructions. Decode them again under the widths
# of this path without adding any duplicate entries to the research census.
SITES = (
    (0x08B71D, 16, "Publish the resolved actor ID plus one."),
    (0x08B720, 16, "Common player command helper. X is a free record."),
    (0x08B7D3, 16, "Second admission site, same table and helper."),
    (0x08C513, 8, "DB=$06. Selection $0C plus (request == 4)."),
    (0x08C516, 8, "Negative $FF skips the player call."),
    (0x08C518, 8, "Charged $47. D still identifies the player."),
    (0x08C51C, 8, "Restore 16-bit indexes before pulling the slot."),
    (0x08B733, 16, "A nonzero +$3D now suppresses activation."),
    (0x08B737, 16, "Activate after incrementing the player count."),
    (0x019829, 8, "Subtype zero proceeds. Otherwise refund and retire."),
    (0x01985A, 8, "Ordinary hook selects $46 in its first visit."),
    (0x01985C, 8, "D identifies the hook. Queue the zero-argument pair."),
)


def listing(image):
    lines = []
    for pc, width, why in SITES:
        ins = asm.decode(image, pc, 8, width)
        text = (ins.mnemonic + " " + ins.operand).strip()
        lines.append(f"{asm.label(pc)}  {asm.offset(pc):06X}  8 {width:2d}  {text:<15}  ; {why}")
    return lines


def render(data):
    matrix = "\n".join("| " + " | ".join(row) + " |" for row in data["gates"])
    paths = "\n".join(f"| {x} | {'charged' if c else 'ordinary'} | {last} | "
                      + ", ".join(map(str, ticks)) + " | " + ", ".join(words) + " |"
                      for x, c, last, ticks, words in data["routes"])
    code = "\n".join(data["listing"])
    return f"""# B65 · X2 Strike Chain launch and recovery

**The charged request queues $47 on the player.** The ordinary
request reaches a negative table byte and waits for the first
hook visit to queue $46. Checking only the two hook constructors
misses the charged command. The tests check the producer and its
command ring. Audibility, mixing and speaker output remain open.

## Trace to the two producers

USA SHA-1 `{asm.REVISIONS["X2"]}`. Player D=$09D8,
selection +$33=$0C. Request +$59=0 uses $06:AFD0 (file
$032FD0, value $FF). Request 4 uses $06:AFD1 (file $032FD1,
value $47). The signed branch tests N. The saved slot in X
survives the temporary change of index width. The table result
reaches the ring after the debit and before the active bit.
These are selected instructions, with the intervening blocks
in the linked listings.

```asm
; bus    file    M  X   instruction
{code}
```

See [admission](../native-code/x2/x2-weapon-slots.md),
[the table](../native-code/x2/x2-shared-08c4f0.md),
[the ordinary hook](../native-code/x2/x2-shared-019858.md)
and [the ring](../native-code/x2/x2-service-008549.md).

## {data["admissions"]} request probes

Falling runs $08:98CD up to $08:98DC. The second path enters
$08:B79A with A=4 and therefore bypasses the falling edge test.
Each cell gives the slot, if activated, and any command from
the **player**. The selected actor is $0C or $15. The initial
energy is $DC00 and the undiscounted debit is $0080 on either
path. Early exits leave the energy unchanged.

| Change | Falling ordinary | Falling charged | Second ordinary | Second charged |
|---|---|---|---|---|
{matrix}

- Count +$35 reaches the limit +$67 at two. For request 4,
  one live action or +$7D nonzero already vetoes this selection
  in $08:B837. The ordinary request bypasses that extra test.
- A pending $1F1E or +$A5 bit 2 blocks both. The last of nine
  64-byte records is at $12D8. The allocator checks both
  header bytes. A balance of $C0FF fails the $3F00 test and
  $C100 succeeds. A provisional ID may exist in an inactive slot.
- A late +$3D lock leaves the debit and $1F1E in place.
  The charged command is already queued with no live hook.
  The ordinary path issues no launch command in this case.
- +$87 bit 6 queues a separate $03 after the selection helper,
  then clears. A nonzero $1F35 sets subtype one. The ordinary
  setup refunds that request without issuing $46.

## Four complete hook lifetimes

The [B51 fixture](../native-code/x2/x2-shared-07df4f.md)
places the stage 09 laser at event 75. X faces left at Y=1318.
The falling request is visit −1. Age zero is the first
$00:CEAB–CF10 slice. The slices keep the write cursor and
hold off consumption. The first write wraps from $1E to zero.
The low byte of each little-endian pair is the command.

| X | Form | Release age | Command ages | Ring words |
|---:|---|---:|---|---|
{paths}

$08:DB0D requests $20 on a surviving hit. $08:E0F3 requests $23
on defeat. Both call $00:851E with a position-dependent high
byte in this scene. Neither reissues a launch command.

A same-visit retry is blocked by $1F1E. In a fork, run the
$00:CE8F clear before trying a new edge. At age zero and on the
last routine-ten visit, a charged retry fails before spending
energy. An ordinary retry reserves a subtype-one hook and gets
its $0080 back on the next pass, without $46. After release the
count, +$7D and $1F35 are zero. The next request issues exactly
one launch command of the appropriate kind. These are explicit
request controls with fixed player inputs, outside free gameplay.

## Implementation handoff

At XSharp `999a448e`, `X2StrikeChainControl.Begin` sets
`SoundRequested` to null for a charged hook. The registration
in `NativeStrikeChain.cs` routes both forms through
`FireStrikeChain`. The inspected `TryFireSelectedWeapon` and
allocation path have no corresponding $47 dispatch. Check the
player admission point before adding anything to the hook.
Guard against a second command on the next visit. The reported
silence still needs a Windows audio check. No inference about
X1 or X3 follows from this X2 table.

Run `python tools/parity/native_x2_strike_commands.py` to
check the public [receipt](b65-strike-commands.json).
With `XSHARP_TEST_ROM_X2` set to the local image, use `--rom`
to repeat the experiment and `--rom --write` to regenerate both
files. No emulator, recordings or audio output are required.
"""


def measure():
    data = receipt(*collect())
    data["listing"] = listing(receivers.StrikeReceivers.image)
    return data


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.rom:
        parser.error("Regeneration requires --rom")
    record = DEST.with_suffix(".json")
    data = measure() if args.rom else json.loads(record.read_text(encoding="utf-8"))
    for path, text in ((record, json.dumps(data, indent=2) + "\n"), (DEST.with_suffix(".md"), render(data))):
        if args.write:
            path.write_text(text, encoding="utf-8")
        elif text != path.read_text(encoding="utf-8"):
            raise SystemExit("Stale " + path.name)
    print("Checked B65 command matrix and four X2 hook lifetimes")


if __name__ == "__main__":
    main()
