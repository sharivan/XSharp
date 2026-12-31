"""B353. Follow a complete commanded $6B trip from the same owner that selects both volleys."""
import argparse
from typing import NamedTuple

import annotated_routines as asm
from native_probe import M, X
from native_x1_factory_chute import REVISION, address, check, fork, position, sites
import native_x1_jedi_conversion as conversion
from native_x1_jedi_conversion import P, ROOT, T
from native_x1_jedi_slash import HIT, STAND, signed
from native_x1_velguarder_handoff import ENEMY
import native_x1_wolf_volleys as volleys
import test_x1_sigma_handoff as sigma


DEST = asm.ROOT / "docs/parity/cloud-reviews/b353-wolf-hand.md"
RIGHT, LEFT = sigma.HANDS
PRODUCT = (0x80CF02, 0x80CF17)
BOUNDARIES = (sigma.STOP, HIT, *(pc for pc in sigma.FRONTIERS if pc != PRODUCT[0]))


class Watch(list):
    """Record intermediates before later collision tests reuse the same scratch words."""
    def __init__(self, p):
        super().__init__()
        self.p = p
        self.direction = self.distance = self.command = None
        self.products, self.boxes = [], []
        self.home = ()

    def append(self, pc):
        super().append(pc)
        p = self.p
        if pc in PRODUCT:
            (a, x), (b, y) = p.writes[-2:]
            check((a, b, x, p.db, p.m) == (0x864202, 0x864203, y, 0x86, 16), "Unexpected multiplier")
            check(len(self.products) < 2 and pc == PRODUCT[len(self.products)], "Unexpected product order")
            self.products.append(x)
            p.put(0x4216, x*y, 2)
        if pc == 0x88CC8E:
            self.command = p.word(0x1F40)
        if p.d == RIGHT:
            if pc == 0x88E657:
                self.distance = p.word(0)
            if pc in (0x88E628, 0x88E696):
                self.direction = p.a & 255
                if pc == 0x88E696:
                    self.home = p.word(4), p.word(6)
            if pc in (0x84AB77, 0x84AB4C, 0x849B03):
                self.boxes.append(p.word(RIGHT+32))


class Row(NamedTuple):
    action: int
    state: int
    step: int
    center: tuple
    fractions: tuple
    rate: tuple
    wait: int
    target: tuple
    direction: int | None
    home: tuple
    products: tuple
    distance: int | None
    rider: int
    player: tuple
    flags: int
    phase: int
    command: tuple
    reload: int
    shot: tuple


class Study(NamedTuple):
    rows: dict
    aims: dict
    trips: dict
    shifted: dict
    overlap: dict
    riding: dict
    hits: dict


def visit(p, u, used, *, contact=False):
    if any(p.byte(s) for s in ENEMY):
        volleys.pass_shots(p, u)
    # Match sigma._step. Allow the two verified distance reads and stop on a player hit.
    sigma.select(p, 0)
    for addr in (0xA3, 0xA5, 0xA6, 0x1F25, 0xBD4, *range(0xE8, 0xEE)):
        p.put(addr, 0)
    p.put(0xB9C, T+u)
    if contact:
        p.put(0xC32, 0)
        p.put(P+39, 16)
    t = p.trace = Watch(p)
    p.run(0x80D267, stop=BOUNDARIES, limit=16000, hooks={0x8087A2: lambda q: None})
    used.update(p.executed.keys())
    t.p = None
    if t.products:
        check(t.distance is not None and len(t.products) == 2, "Incomplete hand distance")
        for port in (0x4216, 0x4217):
            del p._ports[port]
    p.trace = []
    if contact and p.pc == HIT:
        return p.d, position(p, p.d), p.word(p.d+32), p.byte(p.d+38)
    check((p.pc, p.s, p.db, p.m, p.ix) == (sigma.STOP, 511, 0x86, 8, 8), "Unexpected regular exit")
    check(t.boxes == [0xD859, 0xD867, 0xD863], "Missing hand contact stage")
    if contact:
        return None
    rate = signed(p.word(RIGHT+26)), signed(p.word(RIGHT+28))
    if t.direction is not None:
        pair = asm.read(p.image, 0x86EE37+4*t.direction, 4)
        scale = 2 if t.products else 1
        check(rate == tuple(scale*signed(int.from_bytes(pair[i:i+2], 'little')) for i in (0, 2)),
              "Unexpected hand vector")
    born = tuple((s, p.byte(s+10), position(p, s)) for s in ENEMY if p.byte(s) and not p.byte(s+1))
    return Row(p.byte(ROOT+2), p.byte(RIGHT+1), p.byte(RIGHT+2), position(p, RIGHT),
               (p.byte(RIGHT+4), p.byte(RIGHT+7)), rate, p.byte(RIGHT+56),
               (p.word(RIGHT+57), p.word(RIGHT+59)), t.direction, t.home, tuple(t.products), t.distance,
               p.byte(RIGHT+44), position(p, P), p.byte(0xBD4), p.byte(RIGHT+55),
               (t.command, p.word(0x1F40)), p.byte(ROOT+51), born)


def baseline(start, used):
    p = volleys.selected(start, 1, used)
    check((p.word(0x1F40), p.word(RIGHT+1), p.word(LEFT+1), p.word(P+32)) == (1, 6, 0x208, STAND),
          "Wrong commanded hand")
    rows, saves, hits = {}, {}, {}
    for u in range(1197, 1394):
        if u in (1233, 1234, 1316):
            saves[u] = fork(p)
        if 1234 <= u <= 1362:
            hit = visit(fork(p), u, used, contact=True)
            if hit:
                hits[u] = hit
        rows[u] = visit(p, u, used)
    return rows, saves, hits


def move_player(p, x, y):
    p.put(P+5, x, 2)
    p.put(P+8, y, 2)


def alternatives(saves, used):
    aims, trips = {}, {}
    for x, y in [(x, 176) for x in range(115, 145)] + [(198, y) for y in range(112, 118)]:
        p = fork(saves[1233])
        move_player(p, x, y)
        aim = visit(p, 1233, used)
        first = visit(p, 1234, used)
        aims[x, y] = aim, first
        if x in (124, 125, 126, 127):
            path = {1233: aim, 1234: first}
            for u in range(1235, 1420):
                path[u] = visit(p, u, used)
                if not path[u].action:
                    break
            check(not path[u].action, "The hand never acknowledged its command")
            trips[x] = path
    p = fork(saves[1234])
    move_player(p, 80, 176)
    shifted = {u: visit(p, u, used) for u in range(1234, 1394)}
    return aims, trips, shifted


def platforms(start, used):
    x, y = position(start, RIGHT)
    overlap, riding = {}, {}
    for dx, dy in ([(i, -28) for i in range(-23, 24)] + [(0, i) for i in range(-31, 1) if i != -28]):
        p = fork(start)
        move_player(p, x+dx, y+dy)
        overlap[dx, dy] = visit(p, 1316, used)
        if dx == 0 and dy == -28:
            for flag in (0, 4):
                q = fork(p)
                q.put(0xBD3, flag)
                riding[flag] = {u: visit(q, u, used) for u in range(1317, 1363 if not flag else 1318)}
    return overlap, riding


def measure(start, used):
    rows, saves, hits = baseline(start, used)
    aims, trips, shifted = alternatives(saves, used)
    overlap, riding = platforms(saves[1316], used)
    return Study(rows, aims, trips, shifted, overlap, riding, hits)


SITES = (
    (0x88CC8E, 16, 8, "D=$0E68. Read both command bytes before either hand moves."),
    (0x88CC93, 8, 8, "Z clear holds action two. The intervening SEP leaves Z intact."),
    (0x88CC9E, 8, 8, "Only when both commands clear, install the new wait."),
    (0x88E618, 8, 8, "D=$0EA8. Tick the lead-in program."),
    (0x88E61E, 8, 8, "N clear keeps the hand in the lead-in."),
    (0x88E624, 8, 8, "Aim from hand to player. The result in A is a sector."),
    (0x88E62D, 16, 8, "X is sector times four, DB=$86. Read the horizontal component."),
    (0x88E637, 16, 8, "Store twice the upward component after doubling X as well."),
    (0x88E63C, 16, 8, "Copy the integer X coordinate of the player."),
    (0x88E644, 16, 8, "Copy integer Y. These two words persist across the trip."),
    (0x88E653, 16, 8, "Send hand and target coordinates through scratch $00–$07."),
    (0x80CF02, 16, 16, "D=0. Read the product for the larger magnitude."),
    (0x80CF17, 16, 16, "Read the product for the smaller magnitude."),
    (0x88E657, 16, 8, "D restored. Load the distance before the platform tests reuse scratch."),
    (0x88E65E, 8, 8, "After two right shifts keep the low byte as the trip duration."),
    (0x88E663, 8, 8, "Integrate the outbound position first."),
    (0x88E667, 8, 8, "Byte decrement. Z set selects the hold."),
    (0x88E671, 8, 8, "Store 60 in the same field."),
    (0x88E676, 8, 8, "On the last stationary visit select return without moving."),
    (0x88E681, 8, 8, "Compute the home point from the orbit phase."),
    (0x88E692, 8, 8, "Recompute a sector toward home on every return visit."),
    (0x88E6A5, 16, 8, "Integrate the unscaled return rates."),
    (0x88E6B8, 16, 8, "C set for a vertical miss of two pixels or more."),
    (0x88E6CB, 8, 8, "C set for the corresponding horizontal miss."),
    (0x88E6EC, 8, 8, "Request a $30 in the hostile pool."),
    (0x88E710, 8, 8, "Acknowledge only the right-hand command."),
    (0x88E80E, 16, 8, "Install $D859 first. Run platform carry and contact."),
    (0x84AB86, 8, 8, "Z clear if bit two of the old or current flags blocks prior carry."),
    (0x84AB93, 16, 8, "Write the player X shifted by the hand's integer displacement."),
    (0x84AB9F, 16, 8, "Apply the integer Y displacement."),
    (0x84ABA4, 8, 8, "Consume the previous rider latch before retesting."),
    (0x84ABF0, 8, 16, "Latch a new rider after resolving top contact."),
    (0x84ABF4, 8, 16, "Set player flag $04."),
    (0x88E817, 16, 8, "Test the secondary shape $D867."),
    (0x88E827, 8, 8, "With the defeat flag clear, test $D863 for a regular hit."),
)


def describe(image):
    used = set()
    study = measure(conversion.describe(image).saves[1192], used)
    executed(used)
    return study


def executed(used):
    for pc, m, ix, _ in SITES:
        flags = (M if m == 8 else 0) | (X if ix == 8 else 0)
        check((pc, flags) in used, f"Missing executed width {m}/{ix} at {pc:06X}")


def stages(rows):
    lines = []
    for u in (1197, 1232, 1233, 1234, 1249, 1255, 1256, 1315, 1316, 1317, 1358, 1359, 1360,
              1361, 1362, 1380, 1391, 1392, 1393):
        r = rows[u]
        command = f"{r.command[0]} → {r.command[1]}"
        sector = r.direction if r.direction is not None else "—"
        lines.append(f"| {u} | {r.action} | {r.state},{r.step} | {r.center} | {r.fractions} | {sector} "
                     f"| {r.wait} | {r.phase} | {command} | {r.reload} |")
    return "\n".join(lines)


def boundaries(aims):
    lines = []
    for key, (row, first) in aims.items():
        if key[0] not in (124, 125, 126, 127, 128, 131, 132, 141, 142, 198):
            continue
        lines.append(f"| {key} | {row.products} | {row.distance} | {row.direction} | {row.rate} "
                     f"| {row.wait} | {first.center} | {first.step},{first.wait} |")
    return "\n".join(lines)


def journeys(trips):
    lines = []
    for x, path in trips.items():
        hold, home, shot = [next(u for u, r in path.items() if r.step == step) for step in (6, 10, 12)]
        lines.append(f"| {x} | {hold} | {path[hold].center} | {home} | {path[home].center} "
                     f"| {shot} | {max(path)-1} | {max(path)} | {path[max(path)].reload} |")
    return "\n".join(lines)


def support(overlap):
    lines = []
    for dx, dy in ((-22, -28), (-21, -28), (21, -28), (22, -28), (0, -29), (0, -28),
                   (0, -27), (0, -20), (0, -19), (0, -7), (0, -6)):
        r = overlap[dx, dy]
        lines.append(f"| {dx},{dy} | {r.player} | {r.rider} | ${r.flags:02X} |")
    return "\n".join(lines)


def directory(image):
    rows = []
    for step in range(0, 14, 2):
        pointer = 0x88E5FD + step
        target = 0x880000 | int.from_bytes(asm.read(image, pointer, 2), "little")
        rows.append(f"| {step} | {address(pointer)} | {address(target)} |")
    return "\n".join(rows)


def render(image, study):
    tree = f"https://github.com/sharivan/XSharp/blob/{REVISION}"
    return f"""# B353 · Wolf Sigma's commanded hand, rider and hit windows

With X at (128,176), the right hand at (198,112) takes **23 outward steps**
and waits 60 scans at (133,177). Its 46 return steps can carry a standing
player from (133,149) to (198,84). Leaving X on the floor instead gives
{len(study.hits)} separate opportunities for a hit. The first extra overlap
flag appears a visit before the first possible hit.

## Scope and material

This follows [R206]({tree}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r206-x1-final-encounter-b353)
in X1 USA 1.0, SHA-1 `{asm.REVISIONS["X1"]}`. Start from the same
[u1192 conversion checkpoint](b353-jedi-conversion.md) as the
[first volleys](b353-wolf-volleys.md). Hold only $1F43 at zero on u1193
and restore it before u1194. The existing random stream then chooses
the right-hand branch. By the end of u1196 the owner $65 in $0E68 has
+$02=2, the command word $1F40 is one and the $6B records in $0EA8 and
$0EE8 are in states (6,0) and (8,2). The second hand independently
emits a $30 in $1428 on u1249 at (57,112). The right later reuses the
same slot on u1380 at (198,112).

The previous [scan control](../../../tools/parity/test_x1_sigma_handoff.py)
entered the command tail directly. Here the preparatory marker, target
and distance calculation, both motion phases and the firing marker all
execute. The [hand listing](../native-code/x1/x1-actor-6b.md) gives the
static controller. Read u as consecutive admitted scans. Run the hostile
pass before the regular and small pools with the same service boundaries
as the two volleys. Omit the player's own movement pass. Main-path body
contact stays closed and player HP retains its zero low bits. The controls
below change player inputs to the collision and direction services only.

Address pairs are bus and headerless file offset. Coordinates, sector
numbers, steps, timers and indices are decimal. Dollar-prefixed values
are hexadecimal.

## Timing and return

The following values are **after** each scan except for the separate
command sample when the earlier owner polls. +$01 selects the hand state,
+$02 its step, +$38 the countdown and +$37 the orbit phase. +$04 and +$07
are fractions in units of 1/256 pixel.

| u | Owner +$02 | State,step | Position | Fractions | Sector read | +$38 | +$37 | Command poll → end | Owner +$33 |
|---:|---:|---|---|---|---:|---:|---:|---|---:|
{stages(study.rows)}

* u1233 samples the player and stores two words at +$39 and +$3B. The
  direction helper returns sector 20. The table at {address(0x86EE37)}
  supplies two signed words per sector. The doubled rates (−722,−722)
  add to X and subtract from Y. Movement starts on u1234. The starting
  Y fraction is 128, so the first integer point is (195,115).
* u1256 writes 60 to the same timer. Its final decrement on u1316 changes
  the step to eight without displacement. On each scan from u1317 to
  u1362 the hand computes home (198,112) from phase 24 and aims again.
  The unscaled rates are (361,361) for sector four except on u1358 and
  u1360 when sector five gives (409,307). On u1361 both integer misses
  are exactly two. The arrival test needs both below two after movement.
* The return ends at the same integer center with fractions (96,236).
  The two markers follow after 18 and 12 visits. On u1392 the owner has
  already polled before the hand clears $1F40. On u1393 the owner reads
  zero and loads 56. The right hand resumes its orbit, advancing to
  phase 25 on this scan.
* In a separate replay move the player to (80,176) immediately before
  u1234. Across {len(study.shifted)} visits every measured hand position,
  rate, latched target, command, shot and owner delay agrees with the
  baseline. Only the player position and overlap flags change.

## Distance and adjacent targets

The probe supplies only the SNES unsigned 8 × 8 product on each verified
$4216 read after the corresponding pair of $4202 and $4203 writes.
[The distance code](../native-code/x1/x1-shared-80ceb0.md) computes
the result read at {address(0x88E657)}. It returns 94 for axis lengths
70 and 64. Two shifts and a byte store produce 23. The direction and
timer can change on different one-pixel boundaries.

From immediately before u1233 change the player integers for
{len(study.aims)} independent pairs of launch and first-motion visits.
These include x115–144 at y176 and the short vertical controls below.
Magnitudes are listed before squaring.

| Player | Magnitudes | Distance | Sector | Rates | Initial timer | First position | Next step,timer |
|---|---|---:|---:|---|---:|---|---|
{boundaries(study.aims)}

At (198,115) and (198,116) the first move is identical. A starting
timer of zero wraps to 255, while one arms the 60-visit hold immediately.
The close cases end there. Their reachability in play and the eventual
effect of leaving camera bounds remain open.

The four floor controls below continue to the owner's release. Moving
from x124 to x125 changes direction at equal duration. Moving from x126
to x127 changes duration without changing direction.

| Target X | Start hold u | Hold position | Home u | Arrival | Shot u | Acknowledge u | Owner free u | New wait |
|---:|---:|---|---:|---|---:|---:|---:|---:|
{journeys(study.trips)}

## Rider and contact controls

The interactive tail tests three descriptors in bank $86 in order.
[$84:AB77](../native-code/x1/x1-shared-84ab9f.md) uses {address(0x86D859)}
for prior carry and a new support test. The flag test uses {address(0x86D867)}.
The regular contact service uses {address(0x86D863)}. These are distinct
tests even when the same position reaches more than one of them.

At u1316 fork {len(study.overlap)} standing cases with no prior rider.
The two cuts are x offsets −23 through +23 at y offset −28, and y offsets
−31 through zero at x offset zero. The hand center is (133,177) and X uses
descriptor $A552. +$2C is the hand's rider latch. $0BD4 is the player's
current flags byte.

| Initial offset | Player after scan | +$2C | $0BD4 |
|---|---|---:|---|
{support(study.overlap)}

At y offset −28 the supporting span is x offsets −21 through +21.
At the center the y span is −28 through −7. A new latch can coincide
with $80 in the flag byte. Starting at (133,149) sets the latch without
moving X. With $0BD3 clear, all 46 return visits retain support exactly
28 pixels above the hand. Setting only bit two of $0BD3 before the first
return step suppresses the carry. The fresh overlap still corrects Y to
147 but X stays at 133 instead of moving to 134. The extended control
holds the old flags clear, so a full player and terrain loop can differ.

For a separate hit test keep X at (128,176). Fork each visit u1234–1362
after the previous main scan, run any hostile pass with the original
gate, then set HP to 16 and clear $0C32 only for the regular pass. Stop
at {address(HIT)} before the hurt response. Only $0EA8 arrives, with
descriptor $D863 and raw +$26=8. The interval is u1252–1325, from (144,166)
to (145,164). In the closed main case $0BD4=$88 already on u1251 and
through u1326, then $80 on u1327 and zero on u1328. The flag alone would
misclassify both edges. These forks measure eligibility, without adding
successive damage or simulating player invulnerability.

## Dispatch and executed instructions

In state six the secondary byte indexes a bank-local table directly.
Each pair stores a little-endian target in program bank $88.

| +$02 | Word location | Target |
|---:|---|---|
{directory(image)}

The executed width bits are checked for every listed site.

| Bus / file | A / X,Y bits | Instruction | Effect |
|---|---|---|---|
{sites(image, SITES)}

## Engine comparison and regeneration

The [pinned WolfSigma class]({tree}/{volleys.WOLF}) at `{REVISION[:9]}`
provides a buster response override. The [compiled transition](b353-jedi-conversion.md)
already ended the encounter before this command. These are native comparison
points for the eventual engine sequence. A real player's inputs, repeated
damage, rendered frames and hardware timing remain to be checked. No
corresponding X2 or X3 command is assumed.

```sh
python -B tools/parity/native_x1_wolf_hand.py --write
python -B tools/parity/test_x1_wolf_hand.py -v
```

Set `XSHARP_TEST_ROM_X1` to the approved private image with the historical
source object available. Omit `--write` to check the page.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    volleys.check_host()
    image = asm.load_game("X1")
    page = render(image, describe(image))
    if args.write:
        DEST.write_text(page, encoding="utf-8", newline="\n")
    check(DEST.read_text(encoding="utf-8") == page, "Regenerate the Wolf Sigma hand page with --write")


if __name__ == "__main__":
    main()
