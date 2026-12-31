"""X1 stage 05. Exercise both vertical rails and the return window of every Flamer lift."""
import argparse
from copy import deepcopy
from functools import lru_cache

import annotated_routines as asm
import native_x1_oam_order as oam
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import select
from test_x1_bank83_weapons import visit as weapon_visit
from test_x1_crossing_platforms import GROUPS, ITEM_PASS, crossings, enter_group, occupied, points
from test_x1_flamer_handoff import BODY, CARRIER, ENEMIES, reveal, sweep, waiting
from test_x1_platform_contacts import idle_box

DEST = asm.ROOT / "docs/parity/cloud-reviews/b310-airport-returns.md"
ENGINE = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
RAILS = {0x1778: (560, 1120, -1), 0x1718: (624, 1184, 1)}
SECOND = 0x1808
PELLET = 0x1228


def require(ok, message):
    if not ok:
        raise ValueError(message)


def _material(image):
    """Independent terrain control at both rail samples, one lookup per 16-pixel cell."""
    p = foreground(image, 5)
    cells = {}
    d = 0x1628
    for x, y, _ in RAILS.values():
        for u in range((x - 40) // 16 * 16, x + 40, 16):
            for v in range((y - 52) // 16 * 16, y + 24, 16):
                select(p, d)
                p.put(d + 5, u, 2)
                p.put(d + 8, v, 2)
                p.put(d + 41, 0, 2)
                p.run(0x8490A0)
                cells[u, v] = p.a & 255
    return cells


def _both(p):
    # Keep the two native passes together. Queues represent a single visit.
    for a in range(0xE7, 0xED):
        p.put(a, 0)
    sweep(p)


def _items(p):
    for a in range(0xE7, 0xED):
        p.put(a, 0)
    p.put(0xBD3, 0)
    p.put(0xBD4, 0)
    p.run(ITEM_PASS, limit=18000)


def _advance(p, slot):
    before = p.word(0xBB0)
    _items(p)
    require(p.trace.count(0x83EFFE) == 10 and 0x83F120 in p.trace and 0x83F129 in p.trace,
            "Expected a complete circuit group")
    require(p.byte(0xBAC) == 0x40 and p.byte(0xBAF) == 0xC0, "Player fraction changed")
    require(p.word(slot + 32) == 0xDAB1, "Missing second descriptor")
    return (p.word(0xBAD) - p.word(slot + 5), p.word(0xBB0) - p.word(slot + 8),
            p.byte(0xBD4), p.byte(slot + 44), p.trace.count(0x84AB9F), p.word(0xBB0) - before)


def _deck_image(p, slot, graphics):
    q = deepcopy(p)
    select(q, 0)
    packed = oam.pack(q)
    oam.cross_check(q, packed)
    pieces = packed.parts(slot)
    require(pieces and all((x.palette, x.priority) == (4, 2) for x in pieces), "Wrong circuit resource")
    cx, cy = q.word(slot + 5) - q.word(0x1E4D), q.word(slot + 8) - q.word(0x1E50)
    opaque = {(x-cx, y-cy) for part in pieces for (x, y), index in graphics.sample(part)}
    xs, ys = zip(*opaque)
    first_y = min(ys)
    top = [x for x, y in opaque if y == first_y]
    return len(pieces), len(opaque), min(xs), max(xs), min(ys), max(ys), len(top)


def _rails(image):
    circuit = points(GROUPS[14])
    require(len(circuit) == 10 and all(a.get("DeckOffset") == -13 and "DeckHalfHeight" not in a
                                       for a in circuit), "The authored deck height changed")
    p = enter_group(image, 0x0E)
    graphics = oam.ObjResource(image, 5, 0, 0x5A)
    graphics.seed(p)
    p.put(0x1E4D, 464, 2)
    p.put(0x1E50, 1040, 2)
    idle_box(p)
    p.put(0xBAC, 0x40)
    p.put(0xBAF, 0xC0)
    _items(p)
    rows, releases, images = {}, {}, {}
    for slot, (x, y, step) in RAILS.items():
        require((p.word(slot + 5), p.word(slot + 8), p.byte(slot + 44)) == (x, y, 0), "Rail start")
        for dx, dy in [(0, 8), (0, 9), (0, -31)] + [
                (side * u, v) for side in (-1, 1) for u, v in (
                    (21, -32), (22, -32), (20, -31), (20, -30), (21, -31),
                    (22, -31), (24, -31), (29, -31), (30, -31))]:
            q = deepcopy(p)
            q.put(0xBAD, x + dx, 2)
            q.put(0xBB0, y + dy + step, 2)
            state = _advance(q, slot)
            require(q.word(slot + 8) == y + step, "Unexpected movement")
            rows[slot, dx, dy] = state
            if dx == 0 and dy == -31:
                images[slot] = _deck_image(q, slot, graphics)
            if abs(dx) == 21 and dy == -32:
                # The original landing sets the latch. Move the player one pixel outward and
                # run two further item passes without touching either the latch or player Y.
                q.put(0xBAD, x + dx + (1 if dx > 0 else -1), 2)
                releases[slot, dx] = (_advance(q, slot), _advance(q, slot))
    return rows, releases, images


def _arrivals(image, reverse):
    """Place exactly one lift on the returning edge after ten offscreen passes."""
    group = GROUPS[15]
    event = crossings(image, group)[-1 if reverse else 0]
    initial = enter_group(image, 15, event=event)
    slots = occupied(initial, 15)
    records = points(group)
    require(len(records) == len(slots) == 12, "Unexpected number of lifts")
    rows = []
    for slot, point in reversed(list(zip(slots, records, strict=True))):
        p = deepcopy(initial)
        parameter = p.byte(slot + 11)
        x, y = (point["origin"][axis] for axis in "xy")
        require(set(point) == {"origin", "targetname", "Route", "StartSegment", "InitialFrames"},
                "The packaged lift now has additional properties")
        inside = x + 64 if reverse else x - 319
        p.put(0x1E4D, inside + (1 if reverse else -1), 2)
        p.put(0x1E50, 0 if parameter == 11 else 640, 2)
        p.put(0xBAD, x - 90, 2)
        p.put(0xBB0, 0 if parameter == 11 else 720, 2)
        for t in range(10):
            _both(p)
            if t == 0:
                require((p.word(slot + 5), p.word(slot + 8)) == (x, y), "Package origin differs")
            require(not any(p.byte(d) for d in ENEMIES), "An unrelated passenger is present")
        require(p.byte(slot + 31) == 10, "Outside counter")
        p.put(0x1E4D, inside, 2)
        _both(p)
        require(p.trace.count(0x84A1D0) == p.trace.count(0x828321) == 1, "Unexpected admission count")
        require((p.byte(BODY), p.byte(BODY + 10), p.byte(BODY + 11), p.word(BODY + 12)) ==
                (1, 0x38, 0x80, slot), "Wrong passenger")
        require(0x83E08A not in p.trace and p.byte(slot + 31) == 0, "Unexpected first follow")
        _both(p)
        height = p.word(slot + 8)
        require(0x83E08A in p.trace and p.word(BODY + 5) == x and
                p.word(BODY + 8) == (height - 19) & 65535, "Missed follow")
        rows.append((parameter, slot, x, y, height, height - 19))
    return rows


def _full(image):
    """Keep synthetic enemy occupants out of the dispatch. Only run the native item sweep."""
    p = waiting(image, 10)
    vacancy = ENEMIES[6]
    for slot in ENEMIES:
        p.put(slot, 1)
        p.put(slot + 10, 0x22)
    rows = []
    for t in range(1, 14):
        if t == 2:
            p.put(vacancy, 0, 2)
        p.put(0x1E4D, 1648 if 3 <= t <= 12 else 1649, 2)
        _items(p)
        rows.append((t, p.trace.count(0x84A1D0), p.trace.count(0x828321),
                     p.byte(CARRIER + 31), p.byte(vacancy), p.word(vacancy + 12)))
    require((p.byte(vacancy + 10), p.byte(vacancy + 11)) == (0x38, 0x80), "Missed delayed vacancy")
    return rows


def _lethal(image, delay, hp=1):
    """Hit a mounted Flamer while two links are out. Move the camera one pixel each sweep."""
    p = reveal(image, camera=1729 - delay)
    for _ in range(8):
        _both(p)
    require((p.byte(BODY + 39), p.word(BODY + 12), p.byte(BODY + 1)) == (6, CARRIER, 4), "Body setup")
    x, y = p.word(BODY + 5), p.word(BODY + 8)
    p.put(0xBAD, x - 16, 2)
    p.put(0xBB0, y + 3, 2)
    p.put(0xBB9, 64)
    p.put(0xBCF, 16)
    p.put(0xBDD, 1)
    p.put(PELLET, 1)
    weapon_visit(p)
    require((p.word(PELLET + 5), p.word(PELLET + 8), p.word(PELLET + 32)) ==
            (x, y, 0xBE1D), "Missed pellet aim")
    for slot in range(0x1928, 0x1D08, 32):
        p.put(slot, 1)
    p.put(BODY + 39, hp)
    for a in range(0xE7, 0xED):
        p.put(a, 0)
    p.run(0x80D25A, stop=(0x80D274, 0x84A46D, 0x849FBF), limit=20000)
    require(p.pc == 0x80D274 and 0x849E10 in p.trace, "Incomplete hit")
    require(p.byte(CARRIER) == 1 and p.byte(CARRIER + 10) == 15, "Lost original lift")
    require(0x84A37F not in p.trace and (0x83E0D4 in p.trace) == (hp == 1), "Wrong drop or removal")
    if hp != 1:
        return p.byte(BODY), p.byte(BODY + 39) & 127, p.word(BODY + 12)
    require([p.byte(d + 1) for d in ENEMIES if p.byte(d)] == [10, 10], "Missing fading links")
    rows = []
    for u in range(25):
        if u:
            if u <= delay:
                p.put(0x1E4D, 1729 - delay + u, 2)
            elif delay == 11 and u in (13, 23):
                p.put(0x1E4D, 1728 if u == 13 else 1729, 2)
            _both(p)
        fades = sum(p.byte(d) and p.byte(d + 1) == 10 for d in ENEMIES)
        owner = p.word(BODY + 12) if p.byte(BODY) else 0
        if p.trace.count(0x828321):
            require(0x83DF94 in p.trace and 0x83E08A not in p.trace, "Premature replacement follow")
        rows.append((u, p.word(0x1E4D), p.byte(SECOND + 31), p.trace.count(0x84A1D0),
                     p.trace.count(0x828321), fades, owner, p.word(BODY + 5), p.word(BODY + 8),
                     p.word(SECOND + 8)))
    return rows


@lru_cache(maxsize=1)
def describe(image):
    rows, releases, pictures = _rails(image)
    outside = _arrivals(image, False)
    require(outside == _arrivals(image, True), "Approach direction changed the eligible records")
    return dict(cells=_material(image), contacts=rows, releases=releases, pictures=pictures, lifts=outside,
                full=_full(image), survivor=_lethal(image, 11, 6), early=_lethal(image, 11), late=_lethal(image, 12))

def _routine_sites(image):
    for bus, m, x, note in (
        (0x83F120, 16, 8, "Test primary support after movement with D at the deck."),
        (0x83F129, 16, 8, "Use the second box on the corrected player position."),
        (0x84AB9F, 16, 8, "Store the carried integer Y before clearing the old rider."),
        (0x84ABF0, 8, 16, "Set the next rider latch on top contact."),
        (0x83F153, 8, 8, "Consume this return before the counter and slot tests."),
        (0x83F155, 8, 8, "Require at least ten outside visits."),
        (0x83F15D, 8, 8, "Find every occupied enemy $38, including fading links."),
        (0x83F167, 8, 8, "Carry set for Y ≥ 2 skips allocation."),
        (0x83F169, 8, 8, "Try the first free enemy slot."),
        (0x83E099, 16, 16, "Subtract 19 from the attached lift Y, carry set at entry."),
        (0x83E0D4, 8, 8, "Retire the mounted body while leaving the lift alive."),
    ):
        op = asm.decode(image, bus, m, x)
        yield (f"| `{asm.label(bus)}` | `{asm.offset(bus):06X}` | {m}/{x} | "
               f"`{op.mnemonic} {op.operand}` | {note} |")


def render(image, report):
    root = f"https://github.com/sharivan/XSharp/blob/{ENGINE}"
    host = root + "/XSharp/Engine/Entities/Objects/PathPlatform.cs"
    deck = []
    for dx, dy in ((-21, -32), (21, -32), (22, -32), (20, -31), (20, -30), (-21, -31),
                   (21, -31), (22, -31), (24, -31), (29, -31), (30, -31), (0, 8), (0, 9)):
        x, y, flags, rider, carried, change = report["contacts"][0x1778, dx, dy]
        deck.append(f"| {dx}, {dy} | {x}, {y} | `${flags:02X}` | {rider} |")
    leave = []
    for (slot, dx), (first, second) in report["releases"].items():
        leave.append(f"| `${slot:04X}` | {dx} → {first[0]} | {first[5]:+d} | {first[1]} | "
                     f"{second[1]} | `${second[2]:02X}` |")
    lifts = [f"| {n} | `${d:04X}` | {x}, {y} | {height} | {passenger} |"
             for n, d, x, y, height, passenger in report["lifts"]]
    return_rows = []
    for branch, times in (("early", (0, 10, 11, 12, 13, 22, 23, 24)), ("late", (10, 11, 12, 13))):
        for u in times:
            _, camera, outside, search, claim, fade, owner, x, y, _ = report[branch][u]
            body = f"{x}, {y}" if owner else "—"
            return_rows.append(f"| {branch} | {u} | {camera} | {outside} | {search} | {claim} | {fade} | {body} |")
    pieces, opaque, x0, x1, y0, y1, width = report["pictures"][0x1778]
    return f"""# B310 and B312 · Airport rail edges and passenger replacement

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`.
Stage 05 has two independent crossing groups. The small paired rails
are item `$0E`. The later lifts are `$0F`. **Only the latter try to
admit a Flamer**. A clear lift can miss its opportunity while the old
passenger's last links are disappearing.

The existing [gate and route tests](../../../tools/parity/test_x1_crossing_platforms.py)
cover all opening columns and paths. This study adds movement through
both live rail edges, terrain and opaque bounds, two-sided returns for
each lift, and the item/enemy order after a lethal hit. It uses the
native CPU and the authored [stage points]({root}/tools/levels/hooks/x1_crossings.py#L21-L43).
Coordinates are integer pixels. No input recording is required.

## B310 · Where the player is supported

Type 2 event #5 at `$85:91CE` (file `0291CE`), selector `$04`, argument
03, activates the [ten circuits](../native-code/x1/x1-pool-f336-0e.md).
The control crosses X255→256 and fixes the camera at (464,1040) for
the item sweep. Slot `$1778` starts at (560,1120) and moves up by one.
`$1718` starts at (624,1184) and moves down by one. These are the two
vertical legs near the middle of the pair.

* The stage foreground query `$84:90A0` returns material zero across
  {len(report['cells'])} distinct 16-pixel cells around the probes. This rules out a
  local solid cell at those samples. Player movement and scenery
  collision resolution are outside the item sweep.
* The first movement pose in both cases uses resource `$5A`, assembly
  `$5B` and OBJ 4 at priority 2. The CPU OAM writer emits {pieces} pieces.
  The {opaque} opaque pixels span X {x0} through {x1} and Y {y0} through {y1}
  relative to the pivot. The first opaque row is {width} pixels wide.
* The primary descriptor `$86:DAAD` (file `035AAD`) centers on (0,−13)
  with half sizes (15,6). Its top is −19. The standing receiver
  `$86:A552` has half sizes (6,14) centered on (0,−1). Thus center
  separation **21** is inclusive at Y −32. At X 22 the top latch is clear.
* The second descriptor `$86:DAB1` (file `035AB1`) has half sizes
  (23,5) at (0,−13). Its flags extend to X 29 at Y −31. Only the
  primary test sets the rider. Keep the two rectangles separate.

The table gives player offsets from the translated deck immediately
before and after the two checks, initially with no rider. Both motion
directions agree after accounting for that first movement. Each
sample executes all ten items from `$80:D2F4` with the player box from
`$81:82F6`. The [descriptor controls](../../../tools/parity/test_x1_platform_contacts.py)
explain the vertical tie rule and the second flag.

| Before X, Y | After X, Y | $0BD4 | New +$2C |
| --- | --- | --- | ---: |
{chr(10).join(deck)}

### One last carry on departure

Begin on either inclusive edge. Move the player one pixel outward on
the next visit. Reset the two player contact bytes before each pass,
retaining the actual rider latch, player Y and fractions `$40/$C0`.
[The transfer](../native-code/x1/x1-shared-84ab9f.md) still applies the
old deck displacement on the exit visit. The pass then clears the
latch. The following visit has no carry. On the rising deck the second
flag can reappear with no new support.

| Slot | Relative X | Exit Δ player Y | Exit relative Y | Next relative Y | Next $0BD4 |
| --- | --- | ---: | ---: | ---: | --- |
{chr(10).join(leave)}

In [PathPlatform at {ENGINE[:9]}]({host}#L128-L160) the circuit uses the
airport sheet but `GetHitbox` still spans ±24 horizontally. Its authored
offset is −13 and default half height 5, placing the top at −18. That
box extends nine pixels beyond the native primary half width. Check
the actual player resolver at offsets 21, 22 and 29 before and after
motion. Preserve the different primary size (24,5) for the later lifts.

## B312 · Who gets a passenger

The [crossings](../native-code/x1/x1-actor-flamer.md) at X1600 and X3424
use event selector `$04` with arguments 05 and 06. The controls use
#41 at `$85:92DF` (file `0292DF`) and #57 at `$85:9357` (file `029357`).
These create twelve item records in descending parameter order. The
parameter chooses motion. Passenger admission depends on the return
counter at `+$1F` and enemy pool state.

Start a fresh group per row and per direction. Hold the target outside
for ten item/enemy passes. Move the camera one pixel to change the
horizontal offset from 320 to 319 or from −65 to −64. The vertical
camera is 640 except for the off-route row 11, tested at zero. Both
directions admit the same target slot with an otherwise empty pool.
These are independent eligibility checks. They do not imply twelve
simultaneous enemies or natural camera access to row 11.

| Parameter | Item | Origin | Next lift Y | Next Flamer Y |
| ---: | --- | --- | ---: | ---: |
{chr(10).join(lifts)}

The body is enemy `$38`, subtype `$80`, with the item address at `+$0C`.
Only its next pass copies X and Y−19. The wrapped signed Y of −6 in
the last synthetic control follows from the same subtraction. All
12 packaged lift points have origin, route, target name, segment and
initial duration, without passenger properties. [PathPlatformPoint]({host}#L27-L39)
starts a platform. [Flamer]({root}/XSharp.Enemies.X1/Enemies/Functional/Flamer.cs#L23-L57)
can follow a carrier. Neither reviewed method supplies the dynamic
return gate. Check spawning and binding in the packaged stage.

### When a vacancy is enough

Extend [the original handoff](../../../tools/parity/test_x1_flamer_handoff.py)
until two flame links exist. A centered normal pellet reduces six HP
to five in the control. With one HP supplied, it retires the mounted
body at u0. The first lift `$1838` stays active. The destruction request
uses a full small-effect bank and skips the standalone pickup path.

The camera starts one pixel farther left in the late branch. Both
branches move right one pixel per visit until X1729, when lift `$1808`
enters the margin. The item scan executes before the enemy scan. The
table records the return counter after that visit, calls to `$84:A1D0`
and `$82:8321`, and the remaining fading links **after** both scans.
Body X and Y are slot values, including stale coordinates on allocation.

| Branch | u | Camera X | +$1F | Searches | Allocations tried | Fading links | Body X, Y |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
{chr(10).join(return_rows)}

At u11 the search still sees the two links. Both disappear later that
same visit. The earlier branch has already consumed the opportunity.
Remaining in range on u12 gives no retry. Going one pixel outside for
ten visits and returning at u23 succeeds. The later branch enters at
u12 with no surviving link and allocates immediately. In both cases
the reused body slot retains (1968,690) for its initialization, then
follows the new carrier on the next dispatch.

A separate capacity control fills all 15 enemy slots with a different
ID. The first return calls the allocator and fails. Vacating slot
`${ENEMIES[6]:04X}` on the next item sweep gives no retry until ten
outside visits and a fresh return. The successful request stores
`$1838` as the owner. The synthetic occupants never execute.

## Source checks and reproduction

The table gives accumulator/index widths in bits at each instruction.
DBR is `$86`. D names the current item or body. The link test is by ID,
independent of its health or fading state.

| Bus | Headerless offset | A/index | Instruction | Effect |
| --- | --- | --- | --- | --- |
{chr(10).join(_routine_sites(image))}

Use the [private X1 image](../native-code/README.md). Run
`python -B tools/parity/native_x1_airport_returns.py --write` to
regenerate, omit `--write` to verify and run
`python -B tools/parity/test_x1_airport_returns.py` for regression checks.
This study compares native behavior with source and package fields.
A packaged host run, the exact reported camera path and final visual
parity remain open. No X2 or X3 behavior is inferred.
"""


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    options = parser.parse_args()
    rom = asm.load_game("X1")
    text = render(rom, describe(rom))
    if options.write:
        DEST.write_text(text, encoding="utf8", newline="\n")
    elif DEST.read_text(encoding="utf8") != text:
        raise SystemExit(f"Out of date: {DEST}")
    print("Checked X1 airport rail contact and passenger return timing.")
