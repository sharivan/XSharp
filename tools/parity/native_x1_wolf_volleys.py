"""B353. Wolf Sigma's two projectile series, hand timing, shared slots and first contacts."""
import argparse
from hashlib import sha256
from dataclasses import dataclass, field
from typing import NamedTuple

import annotated_routines as asm
from native_probe import M, X
from managed_field_symbols import source_bytes
from native_x1_factory_chute import REVISION, address, check, fork, sites
import native_x1_jedi_conversion as conversion
from native_x1_jedi_conversion import P, ROOT, T
from native_x1_jedi_slash import HIT, NEXT, STAND, shot_pass, signed
from native_x1_velguarder_handoff import ENEMY
import test_x1_sigma_handoff as sigma


DEST = asm.ROOT / "docs/parity/cloud-reviews/b353-wolf-volleys.md"
HAND, SHORT, LONG = 0x30, 0x31, 0x32
CALLS = {0x88E880: HAND, 0x88CCAB: SHORT, 0x88CCF1: LONG}
LEAD = {SHORT: 14, LONG: 2}


def selected(start, hold, used):
    p = fork(start)
    if hold:
        p.put(0x1F43, 0)
    for u in range(1193, 1197):
        if hold and u == 1193 + hold:
            p.put(0x1F43, 1)
        conversion.scan(p, u, used)
    check(not any(p.word(s) for s in ENEMY), "Occupied hostile pool")
    check(p.byte(ROOT+2) == (4, 2, 6)[hold], "Unexpected action selected")
    return p


def velocity(image, kind, parameter, flag):
    if kind == SHORT:
        pair = asm.read(image, 0x86EE37 + 4*(parameter+12), 4)
        vx, vy = [4*int.from_bytes(pair[i:i+2], "little", signed=True) for i in (0, 2)]
    else:
        vx, vy = (parameter - 16) * 64, -2048
    return (vx if flag & 64 else -vx), vy


def center(p, s):
    return 256*signed(p.word(s+5)) + p.byte(s+4), 256*signed(p.word(s+8)) + p.byte(s+7)


class PoolTrace(list):
    """Log each live slot before an interaction or removal, including the paired hand test."""
    def __init__(self, p):
        super().__init__()
        self.p, self.boxes, self.releases = p, {}, {}

    def append(self, pc):
        super().append(pc)
        if pc == 0x849B03:
            self.boxes.setdefault(self.p.d, []).append(self.p.word(self.p.d+32))
        if pc in (0x88E90D, 0x88D137, 0x88D1AD):
            p, s = self.p, self.p.d
            self.releases[s] = (pc, p.byte(s+15), p.byte(s+14), center(p, s))


@dataclass
class Shot:
    slot: int
    birth: int
    kind: int
    parameter: int
    direction: int
    origin: tuple
    fractions: tuple
    speed: tuple = ()
    phase: list = field(default_factory=list)
    boxes: list = field(default_factory=list)
    first: tuple = ()
    reset: tuple = ()
    end: int = 0
    terminal: tuple = ()


class Attempt(NamedTuple):
    u: int
    kind: int
    counter: int
    slot: int
    occupants: tuple
    timer: int
    freed: int


class Contact(NamedTuple):
    u: int
    slot: int
    kind: int
    x: int
    y: int
    descriptor: int
    damage: int


class Series(NamedTuple):
    capacity: int
    kind: int
    shots: list
    attempts: list
    peak: int
    end: int
    delay: int
    contacts: list
    mirrors: list
    near: list


def pass_shots(p, u):
    check(shot_pass(p, T+u) == NEXT and p.s == 511, "Unexpected projectile boundary")


def target(p, u, x=128, y=176):
    q = fork(p)
    q.put(0xC32, 0)
    q.put(P+39, 16)
    q.put(P+32, STAND, 2)
    q.put(P+5, x, 2)
    q.put(P+8, y, 2)
    if shot_pass(q, T+u) == HIT:
        s = q.d
        return Contact(u, s, q.byte(s+10), q.word(s+5), q.word(s+8), q.word(s+32), q.byte(s+38))
    return None


def controls(p, u, active, mirrors):
    for s, shot in active.items():
        if shot.kind == HAND:
            continue
        age = u - shot.birth
        if age == 1:
            q = fork(p)
            q.put(s+17, q.byte(s+17) ^ 64)
            pass_shots(q, u)
            v = signed(q.word(s+26)), signed(q.word(s+28))
            check(v == velocity(q.image, shot.kind, shot.parameter, shot.direction ^ 64), "Wrong mirror")
            mirrors.append(v)
        if age == LEAD[shot.kind]:
            q = fork(p)
            q.put(s+4, 0)
            q.put(s+7, 0)
            pass_shots(q, u)
            shot.reset = tuple(value // 256 for value in center(q, s))


def motion(p, u, active, trace):
    for s, shot in list(active.items()):
        age = u - shot.birth
        boxes = tuple(trace.boxes.get(s, ()))
        shot.boxes.append(boxes)
        shot.phase.append(p.byte(s+1))
        if not p.byte(s):
            shot.end = u
            shot.terminal = trace.releases[s]
            del active[s]
        if shot.kind == HAND:
            continue
        if age == 1:
            shot.speed = signed(p.word(s+26)), signed(p.word(s+28))
            check(shot.speed == velocity(p.image, shot.kind, shot.parameter, shot.direction), "Vector mismatch")
        vx, vy = shot.speed
        n = max(0, age - LEAD[shot.kind] + 1)
        x, y = shot.origin
        fx, fy = shot.fractions
        point = shot.terminal[3] if shot.end else center(p, s)
        check(point == (x*256+fx+vx*n, y*256+fy-vy*n), f"Unexpected coordinates on visit {u}")
        if n == 1:
            shot.first = tuple(value // 256 for value in point)


def retry(p, u, kind, occupants):
    """A one-scan control frees just the competing hand shot at the allocator boundary."""
    hands = [s for s, selector in occupants if selector == HAND]
    if kind == HAND or not hands:
        return 0
    q = fork(p)
    sigma._zero_word_slots(q, hands[:1])
    sigma._step(q, T+u)
    check(q.byte(hands[0]) and q.byte(hands[0]+10) == kind, "Unexpected result with one vacancy")
    return hands[0]


def walk(start, capacity, used):
    p = fork(start)
    sigma._reserve(p, ENEMY[capacity:])
    kind = SHORT if p.byte(ROOT+2) == 4 else LONG
    main = capacity == len(ENEMY)
    active, shots, attempts, contacts, mirrors = {}, [], [], [], []
    near = []
    end = delay = peak = 0
    for u in range(1197, 1551):
        if active:
            if main:
                controls(p, u, active, mirrors)
                if contact := target(p, u):
                    contacts.append(contact)
                if any(shot.kind == HAND for shot in active.values()):
                    hand = target(p, u, 26)
                    if hand and hand.kind == HAND:
                        near.append(hand)
            p.trace = PoolTrace(p)
            pass_shots(p, u)
            used.update(p.executed.keys())
            motion(p, u, active, p.trace)
            p.trace = []
        before = fork(p) if not main and p.byte(ROOT+51) == 1 else None
        occupants = tuple((s, p.byte(s+10)) for s in ENEMY if p.byte(s))
        fractions = {s: (p.byte(s+4), p.byte(s+7)) for s in ENEMY}
        index = p.byte(ROOT+56)
        sigma._step(p, T+u)
        used.update(p.executed.keys())
        born = [s for s in ENEMY if p.byte(s) and s not in active]
        calls = [CALLS[pc] for pc in p.trace if pc in CALLS]
        check(len(born) <= len(calls) <= 1, "Unexpected simultaneous allocations")
        if calls:
            slot = born[0] if born else 0
            free = retry(before, u, calls[0], occupants) if before and not slot else 0
            attempts.append(Attempt(u, calls[0], index, slot, occupants, p.byte(ROOT+51), free))
            if not slot and calls[0] != HAND:
                check(p.byte(ROOT+56) == index, "Failure spent a shot")
        if born:
            s = born[0]
            check(p.byte(s+10) == calls[0] and not p.byte(s+1), "Unexpected new phase")
            check((p.byte(s+4), p.byte(s+7)) == fractions[s], "Allocation changed fractions")
            shot = Shot(s, u, p.byte(s+10), p.byte(s+11), p.byte(s+17),
                        (p.word(s+5), p.word(s+8)), fractions[s])
            active[s] = shot
            shots.append(shot)
        peak = max(peak, len(active))
        if not end and p.byte(ROOT+2) == 0:
            end, delay = u, p.byte(ROOT+51)
        if end and not active:
            return Series(capacity, kind, shots, attempts, peak, end, delay, contacts, mirrors, near)
    raise ValueError("Series has active shots past its measured window")


SITES = (
    (0x88E880, 8, 8, "D is a $6B hand. Request one record from the common allocator."),
    (0x88E884, 8, 16, "Z clear skips this hand shot. X is a slot only on success."),
    (0x88CCA9, 8, 8, "D=$0E68. Reload 16 before testing for space."),
    (0x88CCAB, 8, 8, "Ask for a $31 slot."),
    (0x88CCAF, 8, 16, "Z clear skips child initialization and index decrement."),
    (0x88CCD5, 8, 8, "Decrement the angle. N set ends this sequence."),
    (0x88CCE9, 8, 8, "In action $06 decrement until Z is set."),
    (0x88CCEF, 8, 8, "Reload three even if the pool is full."),
    (0x88CCF1, 8, 8, "Use the same allocator for $32."),
    (0x88CCF5, 8, 16, "Z clear exits with the counter unchanged."),
    (0x88CD01, 8, 16, "A is the remaining index. Halve it for +$0B in the new slot."),
    (0x88CD1C, 8, 16, "Consume one index only after a successful birth."),
    (0x88D0DE, 16, 8, "D now identifies $31. DB=$86. Read the upward component."),
    (0x88D0EC, 16, 8, "C takes bit 6 of +$11. When set keep the table X."),
    (0x88D0F4, 16, 8, "Save the scaled horizontal velocity."),
    (0x88D10D, 8, 8, "Advance the waiting sequence once."),
    (0x88D113, 8, 8, "N clear leaves the shot waiting."),
    (0x88D117, 8, 8, "Commit phase four. Integration starts next visit."),
    (0x88D123, 8, 8, "Move before visibility and contact."),
    (0x88D131, 8, 8, "Z set from +$0E skips contact."),
    (0x88D137, 8, 8, "Tail call releases $31."),
    (0x88D156, 16, 8, "For $32 subtract 1024 from the scaled parameter."),
    (0x88D15F, 16, 8, "C clear selects negation in both baseline groups of 32."),
    (0x88D16C, 16, 8, "Signed $F800 moves down eight pixels per integration."),
    (0x88D195, 8, 8, "Move before advancing the sequence."),
    (0x88D19F, 8, 8, "N set on +$0F skips the camera and contact."),
    (0x88D1A9, 8, 8, "Tail call tests +$20 against the player."),
    (0x88D1AD, 8, 8, "Release $32 in the terminating visit."),
    (0x88E8DE, 8, 8, "For $30 test the current shape before presentation."),
    (0x88E924, 8, 8, "Test the first of the paired shapes."),
    (0x88E934, 8, 8, "Test the adjacent shape in the same visit."),
    (0x88E90D, 8, 8, "A negative marker releases the hand shot."),
)


WOLF = "XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs"


def describe(image):
    start = conversion.describe(image).saves[1192]
    used, runs = set(), {}
    for hold, capacities in ((0, (8, 3, 2)), (2, (8, 6, 5))):
        origin = selected(start, hold, used)
        for capacity in capacities:
            run = walk(origin, capacity, used)
            runs[run.kind, capacity] = run
    for pc, m, ix, _ in SITES:
        flags = (M if m == 8 else 0) | (X if ix == 8 else 0)
        check((pc, flags) in used, f"Missing executed width {m}/{ix} at {pc:06X}")
    return runs


def directory(image):
    rows = []
    for kind, expected in ((HAND, 0x88E89E), (SHORT, 0x88D0B3), (LONG, 0x88D13B)):
        pointer = 0x80F793 + 2*kind
        thunk = 0x800000 | int.from_bytes(asm.read(image, pointer, 2), "little")
        body = asm.read(image, thunk, 5)
        check(body[0] == 0x22 and int.from_bytes(body[1:4], "little") == expected, "Unexpected thunk")
        rows.append(f"| ${kind:02X} | {address(pointer)} | {address(thunk)} | {address(expected)} |")
    return "\n".join(rows)


def check_host():
    digest = sha256(source_bytes(WOLF, revision=REVISION)).hexdigest()
    check(digest == "03d20188edb833bb6da47b8f5e99f030962fb4ea2c3c9e70a656ec6225bef218",
          "Recheck the X1 Wolf Sigma override at the pinned revision")


def pressure(runs):
    rows = []
    for (selector, cap), run in runs.items():
        head = [s for s in run.shots if s.kind == selector]
        hand = [s for s in run.shots if s.kind == HAND]
        fails = [f for f in run.attempts if not f.slot]
        rows.append(f"| ${selector:02X} | {cap} | {run.peak} | {len(head)} / {len(hand)} "
                    f"| {sum(f.kind == selector for f in fails)} / {sum(f.kind == HAND for f in fails)} "
                    f"| {sum(bool(f.freed) for f in fails)} | {run.end} | {run.delay} "
                    f"| {max(s.end for s in run.shots)} |")
    return "\n".join(rows)


def vectors(short):
    rows = []
    for shot in short.shots:
        if shot.kind == SHORT:
            vx, vy = shot.speed
            rows.append(f"| {shot.birth} | ${shot.slot:04X} | {shot.parameter} | {vx}, {vy} "
                        f"| {shot.fractions} | {shot.first} | {shot.reset} | {shot.end} |")
    return "\n".join(rows)


def intervals(visits):
    ranges = []
    for u in visits:
        if ranges and ranges[-1][1] + 1 == u:
            ranges[-1][1] = u
        else:
            ranges.append([u, u])
    return ", ".join(str(a) if a == b else f"{a}–{b}" for a, b in ranges)


def contacts(short, long):
    rows = []
    for run in short, long:
        for x, events in ((128, run.contacts), (26, run.near)):
            first = events[0]
            rows.append(f"| ${run.kind:02X} | {x} | ${first.kind:02X} | {len(events)} "
                        f"| {intervals(e.u for e in events)} | ${first.slot:04X} at ({first.x},{first.y}) "
                        f"| ${first.descriptor:04X} | {first.damage} |")
    return "\n".join(rows)


def render(image, runs):
    short, long = runs[SHORT, 8], runs[LONG, 8]
    count = sum(len(run.shots) for run in runs.values())
    visits = sum(s.end - s.birth for run in runs.values() for s in run.shots)
    calls = sum(len(b) for run in runs.values() for s in run.shots for b in s.boxes)
    tree = f"https://github.com/sharivan/XSharp/blob/{REVISION}"
    return f"""# B353 · Wolf Sigma's first two projectile patterns

The two head attacks address the same eight records as the hand. With all
records free, the nine-shot fan peaks at **{short.peak} occupied slots** and
the 64-shot sweep at **{long.peak}**. The hand can delay either sequence.
During the sweep a single failed allocation pushes every remaining pair
member by three visits. A failed hand request loses that shot entirely.

This extends the individual [hand](../native-code/x1/x1-pool-f793-30.md),
[fan](../native-code/x1/x1-pool-f793-31.md) and
[sweep](../native-code/x1/x1-pool-f793-32.md) routine listings with the
actual shared scan order after [Jedi conversion](b353-jedi-conversion.md).
Run all six cases against X1 `{asm.REVISIONS["X1"]}`. The results cover
{count} committed hostile records, {visits:,} live record visits through
release and {calls:,} entries to the player contact service. Times, positions
and counters are decimal. Address pairs give SNES bus and headerless ROM offset.

## Starting point and allocation order

Use the conversion checkpoint after u1192 with the same actor at $0E68,
the two $6B hands and their inherited state. Keep the low player HP zero
and the main contact gate closed. The fan is the unmodified decision.
For the sweep hold only $1F43 at zero on u1193 and u1194, restore it to one
before u1195 and leave the random stream alone. These are alternative
first actions. Both reach their selection at u1196. The one-visit hold
instead chooses a hand command outside these measurements.

For each visit from u1197 run the hostile pool from {address(0x80D24D)}
through {address(NEXT)} if occupied, then the regular and small pools
from {address(0x80D267)}. Keep the conversion case's service boundaries,
counter resets and fixed player. The hostile slot stride is $40 from $1428
through $15E8. An object born during the regular pass has age zero and
+$01=0. Its first hostile visit comes one scan later. This ordering allows
a release and another allocation in the same visit.

| ID | $80:F793 + 2 × ID | Bank $80 thunk | JSL target |
|---|---|---|---|
{directory(image)}

The head timer is +$33 and the index is +$38. The u1226 fan starts with index
eight and requests every 16 visits. The u1256 sweep starts with 63 and
requests every three. The hand also requests a $30 at u1248 and u1351
from x57 and x26 in the fan case, at u1250 and u1353 from x58 and x27 in
the sweep case. Each hand shot fixes Y at 112.

## Capacity controls

For the smaller capacities put $0100 in the first word of each unavailable
trailing slot. Allocation requires a zero word. Dispatch sees a zero low
byte and skips those entries. Peak counts exclude these reservations.
Rescues count isolated copies of the failing regular scan in which clearing
just the competing hand shot's header admitted the requested head shot.
The main trials retain all actual occupants.

| ID | Usable | Peak | Born head / hand | Failed head / hand | Rescues | Last birth u | New +$33 | Last release u |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
{pressure(runs)}

* With three records $31 fails at u1258 and u1354, holding indices six
  and one. Removing $30 in $14A8 before each request admits that angle.
  With two records the hand itself fails on both attempts, without a retry.
* With six records $32 fails only at u1355 with index 30. The hand has
  occupied $1528 since u1353. Freeing that one slot restores the request.
  In the main case it succeeds instead at u1358 with parameter 15.
* On failure +$33 has already reloaded, and +$38 is unchanged. On the last
  success the index wraps negative, action +$02 clears and the new wait
  is sampled. Its value depends on which visit ends the volley. Keep
  processing the remaining shots after this change.

## Positions and lifetime

Signed 8.8 rates live at +$1A and +$1C. Each integration adds X and
subtracts Y from coordinates with low fractional bytes +$04 and +$07.
Allocation writes integer +$05 and +$08 and leaves those fractions
untouched. In a separate fork at the first integration, clear the two
fractions of just that record. Each first visit also has a direction
control toggling +$11 bit 6. All 73 flips reverse horizontal velocity
with unchanged vertical velocity, including zero-speed components.

### $31 fan

All nine start at (128,78) with bit 6 set. Read signed X then Y words
from {address(0x86EE37)} plus four times (12 + parameter), multiply both
by four and negate X only if the flag is clear. After ages 1–12 +$01
is two. Age 13 selects four without moving. The first integration is
age 14. Visible flight tests $D7B5 once per visit until +$0E becomes zero,
when the shot disappears before contact. Even with identical integer
origins the fraction control changes two first positions.

| Birth u | Slot | +$0B | Rates X,Y | Incoming fractions | First pixel | Zero fractions | Release u |
|---:|---|---:|---|---|---|---|---:|
{vectors(short)}

### $32 sweep

All start at (128,86) with bit 6 clear. Parameter +$0B is the index
shifted right once. The signed X rate is −64 × (parameter − 16), from
−960 to +1024 in repeated pairs. The signed Y rate is −2048. Age one
initializes. Ages 2–15 move and test $D7B9. Age 16 moves to y206 and a
negative +$0F releases the shot **before** another camera or contact
pass. All 64 retire this way. Forty-eight carry a nonzero fraction and
22 change their first integer point when reset. For example, u1271's
second parameter 29 starts moving to (125,94) instead of (124,94).

### $30 hand

Ages 1–6 test one shape, first $D86B and then $D86F for three visits each.
Ages 7–18 run two tests per visit. The first descriptor advances from
$D873 to $D893 and the second is always four bytes later. Age 19 sees
+$0F=$84 and releases without another shape test. The hand makes 30
contact calls per completed shot. A call alone does not establish a hit.

## Standing player controls

Fork each occupied baseline visit before its hostile pass with $0C32
clear, player HP 16, descriptor $A552 and Y=176. Stop on the first
arrival at {address(HIT)} before the hurt handler. The x128 rows include
all such visits. The x26 rows sample visits with a live hand projectile
and show only those in which $30 itself reaches the handler first.
The last column is the raw source byte. These independent visits cannot
be added to predict successive HP loss.

| Pattern | Player X | Trigger | Count | Admitted u | First source | First +$20 | +$26 |
|---|---:|---|---:|---|---|---|---:|
{contacts(short, long)}

## Executed checkpoints

The widths below are checked against the executed P flags. D denotes a
regular actor on allocation and the active hostile record on update.

| Bus / file | A / X,Y bits | Instruction | Effect |
|---|---|---|---|
{sites(image, SITES)}

## Engine handoff and limits

At `{REVISION[:9]}` the [WolfSigma class]({tree}/{WOLF}) specializes
the buster response only. The previous [compiled handoff](b353-jedi-conversion.md)
reports a victory after the preceding form. No late encounter clock is
claimed for that build. A future comparison can first check the newborn
phase, residual fractions, independent hand requests and slot pressure,
then test the player contact boundaries above. No host damage, movie,
rendered image, worker timing or X2/X3 counterpart is inferred here.

```sh
python -B tools/parity/native_x1_wolf_volleys.py --write
python -B tools/parity/test_x1_wolf_volleys.py -v
```

Set `XSHARP_TEST_ROM_X1` to the approved private image and make the
historical source object available locally. Omit `--write` to check the page.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    check_host()
    image = asm.load_game("X1")
    page = render(image, describe(image))
    if args.write:
        DEST.write_text(page, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == page, "Regenerate the Wolf Sigma volleys page with --write")


if __name__ == "__main__":
    main()
