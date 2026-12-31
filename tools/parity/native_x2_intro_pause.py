"""B403. Test Start on the way into X2's Ostrich rematch, independently of player control."""
import argparse
from copy import copy


import annotated_routines as asm
from test_x2_ostrich_rematch import route, through_upper_pad

DEST = asm.ROOT/"docs/parity/cloud-reviews/b403-rematch-pause.md"
NATIVE = (0, 31, 32, 33, 34, 122, 205, 206, 235, 296, 314, 356, 416, 418, 448, 480, 481, 482, 483)
NEIGHBORS = (31, 32, 33, 235, 448, 480, 481, 482, 483)
# Address, value, size in bytes, expected last gate (zero for acceptance).
CONTROLS = (
    (0x1F24, 1, 1, 0x9F55),
    (0x1F4F, 16, 1, 0x9F41),
    (0x0A56, 1, 1, 0x9F47),
    (0x09FF, 128, 1, 0x9F4E),
    (0x0A0E, 4096, 2, 0x9F55),
    (0x0A46, 0, 1, 0),
)
GATES = (0x9F41, 0x9F47, 0x9F4E, 0x9F55, 0x9F6C)


def require(condition, message):
    if not condition:
        raise ValueError(message)


def sample(t):
    return 2318+t+(30 if t >= 34 else 0)+(49 if t >= 483 else 0)


def decision(t):
    return sample(t)+{33: 30, 482: 49}.get(t, 0)


def phase(t):
    if t < 32:
        return 0, 0, 0
    if t == 32:
        return 0, 2, 0
    if t >= 482:
        return 2, 4, 0 if t == 482 else 4
    return 0, 6, 2+2*sum(t >= change for change in (206, 235, 296, 314, 356, 416))


def meter(t):
    hp = min(32, max(0, (t-416)//2))
    return hp | (128 if 418 <= t <= 480 and not t % 2 else 0)


def branch(before, address=None, value=None, size=None, last=0):
    q = copy(before)
    for key in ("_ram", "_ports", "requests", "keys", "trace", "writes", "executed", "branch_results"):
        setattr(q, key, copy(getattr(before, key)))
    if address is not None:
        q.put(address, value, size)
    route.drain(q)
    q.put(0xA8, 0x1000, 2)
    route.run(q, stop=(0x9F72,))
    require((0xE52E in q.trace) == (address != 0x1F24), "Unexpected input sampling")
    expected = GATES[:GATES.index(last or 0x9F6C)+1]
    require(tuple(pc for pc in q.trace if pc in GATES) == expected, f"Gate mismatch {address}")
    require((q.byte(0x1F37), 0x9F72 == q.pc) == (int(not last), not last), "Wrong route")
    return q


def replay(image):
    p = through_upper_pad(image)[0]
    for t in range(510):
        q = branch(p)
        require(q.word(0xA12) == 4096 and q.byte(0xA46) == (128 if 32 <= t < 482 else 0),
                f"Edge or lock on {t}")
        if t in NATIVE:
            require(tuple(q.byte(i) for i in (0xD19, 0xD1A, 0xD1B)) == phase(t), f"Boss state on {t}")
            require(q.byte(0xD3F) == meter(t), f"Fill marker on {t}")
        if t in NEIGHBORS:
            for test in CONTROLS:
                addr, value, size, last = test
                if addr == 0xA56 and t in (32, 483):
                    last = 0
                other = branch(p, addr, value, size, last)
                if addr == 0xA56:
                    require((0x0896A9 in other.trace) == (t in (32, 483)) and
                            other.byte(addr) == (0 if t in (32, 483) else 1),
                            f"Transient inhibit at {t}")
            require((0x08DCF5 in q.trace, 0x08DD0C in q.trace) == (t == 32, t == 482),
                    f"Wrong movement lock at {t}")
        route.play(p)
        require(not p.byte(0x1F37) and 0x9F55 in p.trace and 0x9F6C not in p.trace,
                f"Neutral branch on {t}")


REV = "12d90e3ea87b48a14846a9298e24379a6834dbf2"


OPS = (
    (0x0098EE, 8, "LDA $1F24", "nonzero skips new mapped input"),
    (0x0098F3, 8, "JSR $E52E", "update mapped history"),
    (0x00E565, 16, "STA $0A12", "replace the edge word"),
    (0x0098F6, 8, "LDA $1F37", "nonzero routes to pause or restore"),
    (0x0098FF, 8, "JSR $CE73", "includes player dispatch"),
    (0x0896A7, 8, "LDA #$01", "mask bit zero"),
    (0x0896A9, 8, "TRB $7E", "D=$09D8, clear $0A56 bit zero"),
    (0x0894B5, 8, "TRB $7E", "separate mask $08 leaves bit zero alone"),
    (0x08DCF5, 8, "STA $0A46", "t32, set player control hold $80"),
    (0x08DD0C, 8, "STZ $0A46", "t482, release control"),
    (0x009902, 8, "JSR $DC50", "stage processing"),
    (0x009905, 8, "JSR $9F3E", "test the request after world work"),
    (0x009F41, 8, "BNE $00:9F9C", "reject nonzero $1F4F"),
    (0x009F47, 8, "BCS $00:9F9C", "LSR put bit zero of $0A56 in C"),
    (0x009F4E, 8, "BEQ $00:9F9C", "reject zero low seven HP bits"),
    (0x009F55, 8, "BEQ $00:9F9C", "require mapped $0A13 bit 4"),
    (0x009F6C, 8, "STA $1F37", "set routing byte to one"),
    (0x00C0B8, 8, "LDX $01", "D=$1ED8, read menu phase"),
    (0x00C183, 8, "JSR $C4EC", "phase two, active menu handler"),
)


def decode(image):
    for pc, width, op, _ in OPS:
        current = asm.decode(image, pc, width, 8)
        require(current.mnemonic+" "+current.operand == op, f"Wrong instruction {pc:06X}")


def calendar():
    rows = []
    for t in NATIVE:
        state = "/".join(f"{n:02X}" for n in phase(t))
        rows.append(f"| {t} | {sample(t)} | {decision(t)} | {decision(t)+41} | {state} | "
                    f"${meter(t):02X} | ${128 if 32 <= t < 482 else 0:02X} |")
    return "\n".join(rows)


def render():
    sources = f"https://github.com/sharivan/XSharp/blob/{REV}/"
    code = [f"{asm.label(pc)}  {asm.offset(pc):06X}  {m:2}  8  {op:14}  ; {meaning}"
            for pc, m, op, meaning in OPS]
    return f"""# B403 · X2 Start during the Ostrich rematch

**The player control hold at $0A46 permits pause.** Sample Start
before actor work and test the resulting edge after it. An edge
already sampled survives a long actor task. A one-frame tap inside
the same task can go entirely unseen.

[Field report]({sources}docs/parity/cloud-reviews/status-2026-12-31.md#L794) ·
[Rematch camera](b400-b401-rematch-camera.md) ·
[Input mapper](../native-code/x2/x2-pause-return.md#00e52e) ·
[Pause code](../native-code/x2/x2-pause-open.md#009f3e)

## What the original accepts

The bounded CPU test follows the [upper-right pad](../../../tools/parity/test_x2_ostrich_rematch.py).
Fork a fresh Start ($1000 in the raw word at $A8) before each of
**510** ordinary gameplay updates. The neutral branch remains in
gameplay. All 510 forks reach $00:9F72 with $1F37=1. This includes
the **450** tests with $0A46=$80 at the decision. The CPU fixture
supplies queue completion and blank transformation windows and
stops before saving the menu background. Test the remaining call
chain on the original core.

Two independent cold starts on Linux BizHawk 2.11, BSNESv115+
and X2 USA `637079014421563283CDED6AEAA0604597B2E33C` agree on
3,005 callback records. The only initial setup at counter 1148
selects fortress stage 12, substage 3 and eight weapon words $DC00.
Use the [first pad](linux-x2-rematch.md) and go right in the hub.
The [observer](../../../tools/parity/linux_x2_intro_pause.py) supplies
the jump windows. Each branch returns to the same private state,
verifies the full WRAM hash and advances the neutral path. Two X11
BadMatch warnings per run and no Waterbox hash mismatch were recorded.
These are normal-speed execution traces. No image comparison is claimed.

The t column counts visits to $00:98F6 in the rematch from zero.
Other times are the emulator counters before the associated displays.
In each of these **19** branches press Start for one display at the
sample counter. The remap runs at $00:E52E. The decision column
records the store at $00:9F6C, the active column records $00:C183.
The three state bytes are $0D19..1B. The meter at $0D3F retains
bit 7 on fill updates until later work clears it.

| t | Sample | Decision | Active | State | Meter | $0A46 |
| ---: | ---: | ---: | ---: | --- | --- | --- |
{calendar()}

At t33 the decision follows the sample by 30 displays. At t482
the difference is 49. The other 17 samples reach the store on
their own display. All reach the interactive phase 41 displays
after that store. Neither an animation change nor the end of the
life bar is a prerequisite.

## Distinguish a missed poll from a rejected request

In each of four additional pairs, a one-display tap fails to
produce an edge in the next four decisions. Keep the same input
held through the indicated poll and it reaches the menu.

| Tap at counter | First subsequent sample and store | Interactive |
| ---: | ---: | ---: |
| 2352 or 2381 | 2382 | 2423 |
| 2831 or 2879 | 2880 | 2921 |

The other gates still apply. The 54 CPU controls change one input
field at t31, 32, 33, 235, 448, 480, 481, 482 and 483. Setting
$1F24 skips remapping with a previously clear edge. Setting
$1F4F=$10 rejects before the HP check. Setting $09FF=$80 leaves
zero low HP bits. A prior Start at $0A0E produces no new edge.
Clearing $0A46 permits all nine requests. Seeding $0A56 bit zero
blocks seven. At t32 and t483 [the player state](../native-code/x2/x2-player-states.md)
clears that bit at $08:96A9 before admission. The [common end](../native-code/x2/x2-shared-089481.md)
at $08:94B5 clears bit three instead.

## Selected instructions

File offsets refer to the headerless image. M and X are operand
widths in bits. D is zero on the stage path, $09D8 in the player
handler, $0D18 at the two boss stores and $1ED8 in the menu.

```text
Bus      File    M  X   Instruction
{chr(10).join(code)}
```

## XSharp at `{REV[:9]}`

The [menu check]({sources}XSharp/Engine/NativePauseMenu.cs#L178-L185)
runs [before ordinary world work]({sources}XSharp/Engine/BaseEngine.cs#L2576).
The [player predicate]({sources}XSharp/Engine/Entities/Player.cs#L5957-L5958)
requires a free input latch. [Ostrich]({sources}XSharp.Bosses.X2/OverdriveOstrich.cs#L140-L149)
uses that latch to hold X. Test admission independently of control
and preserve the other eligibility checks. Do not let moving the
check skip the first lock, the first meter gain or the camera
requests on the last locked visit.

The [compiled control](../../../tools/parity/managed_x2_intro_pause.py)
checks 29 source documents and their assembly identities, then
uses the [rematch fixture]({sources}XSharp.Tests/X2RematchAdmissionTests.cs#L26-L52)
in two initial poses. All 16 isolated players can pause before the
first actor visit. With X standing, all eight actors take ownership
and suppress the player predicate. With X walking, seven do so.
[Flame Stag]({sources}XSharp.Bosses.X2/FlameStag.cs#L87-L96)
claims the room while [waiting for X to stand]({sources}XSharp.Bosses.X2/Controllers/FlameStagControl.cs#L129-L145).
That case leaves the predicate true.

With boss ownership and introduction still set, clearing only
`InputLocked` restores eligibility in all 15 blocked cases. Restoring
its previous value restores every previous result. Ending the
encounter releases all eight players in either pose. This isolates
the managed predicate. The test uses the existing fixture's small
scene and does not invoke the whole menu. The original-core result
above is specific to Ostrich. Check other original rooms separately.

## Reproduce

From `tools/parity`, run `python -B native_x2_intro_pause.py` to
check the page and `--write` to regenerate it. Add `--rom` with
`XSHARP_TEST_ROM_X2` for the CPU branches. For the two cold starts supply new
private folders outside Git with the same parent.

```sh
python -B linux_x2_intro_pause.py "$PRIVATE/cold1" "$PRIVATE/cold2" \\
  --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X2" --cx4 "$CX4"
python -B linux_x2_intro_pause.py "$PRIVATE/cold1" "$PRIVATE/cold2"
python -B -m unittest test_x2_intro_pause
```

Run `python -B managed_x2_intro_pause.py "$XSHARP_TEST_B403_BUILD"`
with the trusted Release test directory and its portable symbols.
The optional tests read that variable and `XSHARP_TEST_B403_PAIR`
for the parent of the two private core runs. The research build
omits audio content deployment and runs with output muted.
The cold-start receipt covers the two route selections, all 491
neutral visits, the 27 branches and the active menu dispatches.
Only the digest is stored in the checker.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.rom:
        image = asm.load_game("X2")
        decode(image)
        replay(image)
    asm.verify({DEST.name: render()}, DEST.parent, args.write)
    print("Verified the X2 rematch pause study.")


if __name__ == "__main__":
    main()
