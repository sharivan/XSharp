"""X1 stage 05, checkpoint one through two independent approaches to Storm Eagle."""
import argparse
import json
from functools import lru_cache
from itertools import groupby
from struct import unpack

import annotated_routines as asm
import native_placements as placements
import native_x1_flooded_pools as layers
import native_x1_oam_order as oam
import native_x1_stage_composition as video
from native_x1_cave import _map_writes, _cell
from test_x1_airport_glass import initial, entry, select
from test_x1_bank83_weapons import visit as weapon_visit
from test_x1_boarding_overlap import Passenger, visit
from test_x1_airport_route import (Airport, M, P, DECK, OTHER, LAST, DAMAGE, FALLS, begin, fork,
                                   upper, lower, camera, marker, buttons, tick, location)

DEST = asm.ROOT / "docs/parity/cloud-reviews/b314-airport-scene.md"
EVIDENCE = DEST.with_suffix(".json")
ENGINE = "79557df3ad0057453b814c19d0a5fc44f185ef4f"
ENEMIES = tuple(range(0xE68, 0x1228, 64))
SHOTS = tuple(range(0x1428, 0x1628, 64))


def require(ok, message):
    if not ok:
        raise ValueError(message)


def _pieces(p, source, slot):
    parts = []
    for record, index, piece in source.items:
        if record == slot:
            row = video._oam(p, index)
            parts.append((row["x"], row["y"], int(row["attribute"], 16), row["size"]))
    return tuple(parts)


def _count(p, slots, kind):
    return tuple((d, p.byte(d+1)) for d in slots if p.byte(d) and p.byte(d+10) == kind)


def _snapshot(p, source, pcs):
    slots = (P, DECK, LAST)
    return dict(camera=camera(p), player=location(p, P), action=p.byte(P+2), hit=p.byte(P+43),
                support=p.byte(P+44), pose=p.byte(P+23) & 127,
                rider=p.byte(DECK+44), attr=p.byte(DECK+17),
                frame=p.byte(DECK+23) & 127, gate=p.word(LAST),
                gate_frame=p.byte(LAST+23) & 127,
                actors=_count(p, ENEMIES, 0x50), shots=_count(p, SHOTS, 0x13),
                markers=(p.byte(marker(98)),p.byte(marker(100))),
                player_group=p.byte(P+22), deck_shape=p.word(DECK+32),
                oam=tuple(_pieces(p, source, d) for d in slots),
                calls=tuple(addr for addr in pcs if addr in (0x849111, 0x87C0E3, 0x87C200, 0x849FFE, 0x87D9B7)))


def _observed(p, held, fall=False, contact=None):
    p.trace = source = oam.Provenance(p)
    pcs = tick(p, held, fall=fall, contact=contact)
    return _snapshot(p, source, pcs)


def _approach(image):
    p = Airport(begin(image, stage=5, point=1))
    q = fork(p, share=True)
    q.p &= ~M
    q.run(0x808077, stop=(0x80807D,), limit=4)
    require((location(p, P), camera(p), p.word(0xBA6)) == ((3440, 0), (3312, 0), 0x0D37), "Wrong READY")
    rows = {}
    for t in range(175, 2651):
        if t < 2100:
            tick(p, buttons(t), fall=t in FALLS, contact=DAMAGE.get(t))
        else:
            rows[t] = _observed(p, buttons(t), t in FALLS, DAMAGE.get(t))
    return p, rows


def _route(base, gate):
    p = fork(base)
    capture = 3201 if gate else 2828
    falls = (3182,) if gate else (2670, 2724, 2743, 2810)
    rows = {}
    for t in range(2651, capture+763):
        if t == capture+411:
            p.put(0x40, 0, 2)
        held = (upper(p, t) if gate else lower(t)) if t <= capture+410 else 0
        rows[t] = _observed(p, held, t in falls)
    return rows


def _runs(rows, start, end, key, origin=0):
    result = []
    for value, times in groupby(range(start, end + 1), key=lambda t: key(rows[t])):
        group = list(times)
        result.append([group[0] - origin, group[-1] - origin, *value])
    return result


def _route_summary(rows, gate):
    start = 3201 if gate else 2828
    require(0x87C0E3 in rows[start]["calls"] and 0x87C200 in rows[start+411]["calls"] and
            0x849FFE in rows[start+761]["calls"] and 0x87D9B7 in rows[start+762]["calls"],
            "Unexpected boarding or release")
    snapshots = []
    for u in (-1, 0, 1, 2, 4, 8, 12, 16, 17, 18, 79, 80, 159, 160, 161, 227, 228, 350, 410,
              411, 412, 471, 731, 760, 761, 762):
        r = rows[start+u]
        snapshots.append([u, *r["player"], *r["camera"], r["action"], r["pose"], r["hit"], r["support"],
                          r["rider"], len(r["oam"][0]), len(r["oam"][1])])
    result = dict(start=start, samples=snapshots,
                  cannon=_runs(rows, 2651, start+762, lambda r: (len(r["actors"]),len(r["shots"]),*r["markers"])),
                  contact=_runs(rows, start, start+410, lambda r: (r["action"], r["hit"], r["support"], r["rider"]), start),
                  movement=_runs(rows, start, start+410, lambda r: (r["frame"], r["attr"] & 64,
                                 r["deck_shape"], len(r["oam"][1])), start),
                  pose=_runs(rows, start, start+762, lambda r: (r["action"], r["player_group"], r["pose"]), start))
    if gate:
        result["gate"] = _runs(rows, 2834, 3046, lambda r: (
            r["gate"] >> 8, r["gate_frame"], r["action"], len(r["oam"][2]),
            sorted({(part[2] >> 4) & 3 for part in r["oam"][2]}),
            r["calls"].count(0x849111)))
        result["travel"] = [[t, *rows[t]["camera"], *rows[t]["player"]] for t in (2835,2887,2962,3046)]
    return result


def replay(image):
    p, rows = _approach(image)
    prefix = _runs(rows, 2100, 2650, lambda r: (len(r["actors"]),len(r["shots"]),*r["markers"]))
    routes = {}
    for gate in (True, False):
        branch = "gate" if gate else "lower"
        routes[branch] = _route_summary(_route(p, gate), gate)
    return dict(prefix=prefix, **routes)


def _art(image):
    bg = layers.Layer(image, 5, False)
    data = layers.jobs.catalogue("X1", image)
    slot = data["stages"][5]
    _, queue = layers.jobs.probe(image, data, int(slot["selector"], 16), deferred=False)
    raw, = queue
    mode, dest, size, offset, bank = unpack("<BHHHB", raw)
    require((mode, dest, offset, bank) == (128, 0x1100, 0, 127) and size <= slot["outputBytes"],
            "Wrong stage character transfer")
    jobs = layers.tiles.catalogue("X1", image)
    require(len(jobs["stages"][5]["selectors"]) == 1, "Additional character selectors")
    transfers = [unpack("<BHHHB", raw) for raw in layers.tiles.probe(image, jobs, 5, 0)[1]]
    worker = layers.streams.probe("X1", image, int(slot["resource"], 16), base=0)[0]
    chars = layers._patterns(image) + bytes(worker.byte(0x7F0000 + j) for j in range(size))
    cells = {}
    for c in (0x81, 0x82, 0x83, 0x16D, 0x17A, 0x16F, 0x17C, 0x188):
        masks = set()
        pixels = 0
        for word in bg.maps[c]:
            at = 0x1000 + 16 * (word & 1023)
            require(all(at+16 <= dest or at >= dest + length//2 for _, dest, length, _, _ in transfers),
                    "Dynamic overwrite")
            masks.add((word >> 13 & 1, word >> 10 & 7))
            pixels += sum(bool(layers._ink(chars, word, x, y)) for y in range(8) for x in range(8))
        (priority, palette), = masks
        cells[c] = priority, palette, pixels
    return cells


def _deck(image):
    p = Passenger(image, d=DECK, db=0x86)
    graphics = oam.ObjResource(image, 5, 6, 0x26)
    graphics.seed(p)
    p.put(0x1F80, 5)
    p.put(0x1F7A, 5)
    p.put(0x1E4D, 6080, 2)
    p.put(0x1E50, 240, 2)
    for off, value in ((0, 1), (10, 0x48), (5, 5632), (8, 208)):
        p.put(DECK + off, value, 2)
    for off, value in ((1, 2), (2, 4), (17, 32), (39, 16)):
        p.put(P + off, value)
    for off, value in ((5, 6208), (8, 354), (32, 0xA552), (34, 6208), (36, 354)):
        p.put(P + off, value, 2)
    visit(p)
    rows = []
    for u in range(228):
        for addr in range(0xE7, 0xED):
            p.put(addr, 0)
        p.put(0x1E4D, p.word(DECK + 5) - 128, 2)
        p.put(0x1E50, p.word(DECK + 8) - 112, 2)
        visit(p)
        if u not in (0, 4, 8, 12, 16, 17, 79, 80, 159, 160, 161, 227):
            continue
        parts, pixels = _deck_picture(p, graphics, False)
        reversed_parts, mirror = _deck_picture(p, graphics, True)
        require({(-x-1, y): ink for (x, y), ink in pixels.items()} == mirror, "Not an exact mirror")
        require(all((a.palette, a.priority, a.attr ^ b.attr) == (5, 2, 64)
                    for a, b in zip(parts, reversed_parts, strict=True)), "Unexpected tile flip")
        left = sum(x < 0 for x, y in pixels)
        extents = (min(x for x, y in pixels), max(x for x, y in pixels)) if pixels else None
        rows.append((u, p.word(DECK + 8), p.byte(DECK + 17), p.byte(DECK + 23) & 127,
                     len(parts), left, len(pixels) - left, extents))
    return rows


def _deck_picture(p, graphics, flip):
    """Change only the display copy after physics has completed."""
    q = fork(p)
    select(q, 0)
    if flip:
        q.put(DECK + 17, q.byte(DECK + 17) ^ 64)
    packed = oam.pack(q)
    oam.cross_check(q, packed)
    parts = packed.parts(DECK)
    pixels = {}
    cx = q.word(DECK + 5) - q.word(0x1E4D)
    cy = q.word(DECK + 8) - q.word(0x1E50)
    for part in parts:
        for (x, y), ink in graphics.sample(part):
            pixels.setdefault((x - cx, y - cy), ink)
    return parts, pixels


def _claim(p, events, number):
    left = 32 * (events[number].column - 8)
    select(p, 0)
    return entry._right(p, events, left, 64, left + 128)


def _actor(p, d, clock):
    entry._clear_lists(p)
    select(p, d)
    p.put(0xB9C, clock)
    p.run(0x80D546, stop=(0x84A46D, 0x849D07, 0x849FBF), limit=15000)
    require(p.pc in (0x80FB5B, 0x80FB33) and p.s == 0x1FF, "Actor exit")


def _column(image, events, number, kill):
    p = initial(image)
    (index, d), = _claim(p, events, number)
    require((index, d, p.word(d + 12)) == (number, DECK, marker(number) & 65535), "Unexpected claim")
    x, y = location(p, d)
    p.put(0x1E4D, x - 128, 2)
    p.put(0x1E50, y - 96, 2)
    _actor(p, d, 1)
    require((p.byte(d+39), p.byte(d+14)) == (13, 129), "Expected visible cannon")
    if kill:
        for slot in range(0x1928, 0x1D08, 32):
            p.put(slot, 1)
        p.put(0xBAD, x - 16, 2)
        p.put(0xBB0, y + 3, 2)
        p.put(0xBB9, 64)
        p.put(0xBCF, 16)
        p.put(0xBDD, 1)
        p.put(0x1228, 1)
        weapon_visit(p)
        p.put(d + 39, 1)
        _actor(p, d, 2)
        require(0x87D3FA in p.trace and not p.byte(d), "Missed lethal pellet")
    else:
        p.put(0x1E4D, x + 400, 2)
        _actor(p, d, 2)
        _actor(p, d, 3)
        require((p.byte(d), p.byte(d + 14)) == (1, 0), "Unexpected cull")
    again = _claim(p, events, number)
    require(not again and p.byte(marker(number)) == 1, "Marker was rearmed")
    p.put(0x1E4D, x - 128, 2)
    if p.byte(d):
        _actor(p, d, 4)
    return p.byte(d), p.byte(d + 14) if p.byte(d) else 0, p.byte(marker(number))


def _fresh(image, events, point):
    p = Airport(begin(image, stage=5, point=point))
    require(not any(p.byte(marker(n)) for n in (98, 100)), "Fresh claim already occupied")
    require(not _count(p, ENEMIES, 0x50), "Unexpected initial cannon")
    for number in (98, 100):
        require(_claim(fork(p), events, number) == [(number, DECK)], "Fresh scanner rejection")
    return camera(p), p.byte(0x1F45)


def _items(p):
    entry._clear_lists(p)
    select(p, 0)
    p.run(0x80D2F4, limit=30000)


def _cell_values(p, addresses):
    return tuple((p.word(a), int(_cell(p, a)["collision"], 16)) for a in addresses)


def _live(image, events):
    """Retain the same two bodies and their first rounds up to each independent clear path."""
    p = Airport(initial(image))
    for n, slot in ((97, DECK), (98, OTHER), (99, 0x1628), (100, 0x0EE8)):
        require(_claim(p, events, n) == [(n, slot)], "Placement order")
    p.put(0x1E4D, 6010, 2)
    p.put(0x1E50, 127, 2)
    p.put(0xBAD, 6138, 2)
    p.put(0xBB0, 239, 2)
    p.put(0xBCF, 16)
    p.put(0xBAA, 4)
    p.put(0xBC2, 0xFE88, 2)
    _items(p)
    _actor(p, DECK, 1)
    for t in range(1, 21):
        for d in (OTHER, 0x0EE8):
            _actor(p, d, t)
        require(len(_count(p, SHOTS, 0x13)) == (2 if t == 20 else 0), "Unexpected shot clock")
    require(len(_count(p, ENEMIES, 0x50)) == 2, "Expected two cannons")
    exits = []
    for gate in (False, True):
        q = fork(p)
        if not gate:
            q.put(0xBAD, 6212, 2)
            q.put(0xBB0, 356, 2)
            q.put(0x1E50, 220, 2)
            _actor(q, DECK, 21)
            require(0x87C35F in q.trace and 0x84A28B in q.trace, "Missed lower clearance")
            require(not _count(q, ENEMIES, 0x50) and not _count(q, SHOTS, 0x13), "Lower survivors")
        _items(q)
        require(not _count(q, ENEMIES, 0x50) and not _count(q, SHOTS, 0x13), "Unexpected survivors")
        exits.append((q.word(DECK), q.word(0x1628), *(q.byte(marker(v)) for v in (98, 99, 100))))
    require(0x84A1A6 in q.trace and 0x84A28B in q.trace, "Missing gate clear")
    addresses = [int(a, 16) for a in _map_writes(q)]
    opened = _cell_values(q, addresses)
    q.d = 0x1628
    q.run(0x81EDBC, limit=15000)
    require([int(a, 16) for a in _map_writes(q)] == addresses[:3], "Closing column")
    closed = _cell_values(q, addresses)
    require(_cell_values(p, addresses) == closed, "Original map not restored")
    return exits, list(zip(addresses, closed, opened, strict=True))


def _panels(image):
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[5][2]
    p = initial(image)
    graphics = oam.ObjResource(image, 5, 6, 0x19)
    graphics.seed(p)
    require(_claim(p, events, 99) == [(99, 0x1628)], "Missing panel")
    p.put(0x1E4D, 6010, 2)
    p.put(0x1E50, 127, 2)
    _items(p)
    d = 0x1628
    rows = []
    for frame in range(9):
        q = fork(p)
        entry._clear_lists(q)
        select(q, d)
        q.put(d + 23, frame)
        q.run(0x8280B4)
        select(q, 0)
        packed = oam.pack(q)
        oam.cross_check(q, packed)
        parts = packed.parts(d)
        pixels = {xy for part in parts for xy, color in graphics.sample(part)}
        require(all((part.priority, part.palette) == (3, 6) for part in parts), "Panel attributes")
        rows.append((frame, q.byte(d+17), len(parts), len(pixels)))
    return rows


@lru_cache(maxsize=1)
def controls(image):
    events = placements.decode_directory(image, placements.DIRECTORIES["X1"])[5][2]
    columns = {(n, kill): _column(image, events, n, kill) for n in (98, 100) for kill in (False, True)}
    restarts = {point: _fresh(image, events, point) for point in (1, 2)}
    exits, maps = _live(image, events)
    return dict(columns=columns, restarts=restarts, exits=exits, maps=maps, art=_art(image),
                deck=_deck(image), gate=_panels(image))

def _locations(image):
    for pc, note in (
        (0x87C08F, "Set facing using $40 in A."),
        (0x87C0CA, "Skip presentation when the unsigned Y comparison cleared carry."),
        (0x81ECE9, "Clear eligible enemies except the boarding record."),
        (0x81ECED, "Remove hostile shots."),
        (0x81ED04, "Queue the panel on the contact visit."),
        (0x81ED49, "Move X with D at the player. No panel request in the travel loop."),
        (0x81ED93, "Write the three original gate cells."),
        (0x87C0E6, "Start player action $46."),
        (0x87C0EA, "Clear other regular actors at capture."),
        (0x87C0ED, "Clear hostile shots at capture."),
        (0x87D3FA, "Release the destroyed cannon without rearming its marker."),
    ):
        insn = asm.decode(image, pc, 8, 8)
        yield (f"| `{asm.label(pc)}` | `{asm.offset(pc):06X}` | `{insn.mnemonic} {insn.operand}` | "
               f"{note} |")


def _serialize(rows):
    def layout(value, indent):
        if isinstance(value, dict):
            entries = [json.dumps(key) + ": " + layout(item, indent+"  ") for key, item in value.items()]
            left, right = "{", "}"
        elif isinstance(value, list):
            entries = [json.dumps(row) for row in value]
            left, right = "[", "]"
        else:
            return json.dumps(value)
        line = "\n" + indent + "  "
        return left + line + ("," + line).join(entries) + "\n" + indent + right
    return layout(rows, "") + "\n"


def render(image, data, rows):
    root = f"https://github.com/sharivan/XSharp/blob/{ENGINE}"
    deck = root + "/XSharp.Bosses.X1/EagleBoarding.cs"
    gate = root + "/XSharp.Objects.X1/X1AirportGate.cs"
    lift = [f"| {u} | {y} | {frame} | {pieces} | {left} | {right} |"
            for u, y, attr, frame, pieces, left, right, extent in data["deck"]]
    cells = []
    for addr, (a, old), (b, new) in data["maps"]:
        hi, palette, opacity = data["art"][b]
        cells.append(f"| `${addr:06X}` | `${a:04X}` | `${b:04X}` | `${old:02X} → ${new:02X}` | "
                     f"{hi} | {palette} | {opacity} |")
    panel = []
    for first, last, phase, frame, action, count, priorities, edits in rows["gate"]["gate"]:
        span = str(first) if first == last else f"{first}–{last}"
        ink = data["gate"][frame][3] if count else 0
        if count:
            require(priorities == [3] and data["gate"][frame][2] == count, "Route and isolated panel disagree")
        panel.append(f"| {span} | {phase} | `${action:02X}` | {frame} | {count} | {ink} | {edits} |")
    scroll = [f"| {t} | {cx}, {cy} | {x}, {y} |" for t, cx, cy, x, y in rows["gate"]["travel"]]
    contacts = []
    samples = {branch: {v[0]: v for v in rows[branch]["samples"]} for branch in ("gate", "lower")}
    for u in (-1, 0, 1, 2, 4, 8, 12, 16, 17, 79, 159, 160, 161, 227, 350, 410, 411, 412, 471, 761, 762):
        _, x, y, cx, cy, action, pose, hit, support, rider, body, count = samples["gate"][u]
        _, lx, ly, *_ = samples["lower"][u]
        latch = rider if u < 412 else "—"
        contacts.append(f"| {u} | {x}, {y} | {lx}, {ly} | `${action:02X}` | {pose} | "
                        f"`${hit:02X}/${support:02X}` | {latch} | {body} | {count} |")
    actors = [f"| {a}–{b} | {enemies} | {shots} | {one} | {two} |"
              for a, b, enemies, shots, one, two in rows["prefix"]]
    return f"""# B314–317 · Storm Eagle boarding and cannon lifetime

X1 USA 1.0, SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`.
The [two existing approaches](../native-airport-route/README.md) now
include player poses, contact bytes, panel and deck OAM, and both cannon
claims. A separate control leaves **both cannons and their first shots
alive** until the gate or lift takes control. Both paths remove them.

**Clocks.** t is the stage visit from checkpoint one. u0 is lift contact
at t3201 via the gate or t2828 on the lower path. Each branch retains
the preceding input, records, terrain edits and camera. The controls use
[the route runner](../../../tools/parity/test_x1_airport_route.py) and its
existing split calls for external operations. As in the route test, the
OBJ request is available before u411. Timings are conditional on that
choice. There is no device response, movie playback or final PPU capture.

## B314 · Which side carries the tall section

The [boarding actor](../native-code/x1/x1-shared-87c242.md) sets
`+$11.6` before selecting animation 2, group `$29`. The table uses the
actor in a centered camera with stage 05 object set 6 and resource
`$26` loaded. The display writer uses `$6B`, OBJ palette 5, priority 2.
The left column counts unique opaque pixels at negative X relative to
the pivot. The right column includes X zero. On a second display copy
only, toggling `$40` flips each part's horizontal bit and maps every
opaque coordinate `(x,y)` to `(−x−1,y)`, with the same local color.

| u | Deck Y | Image | Pieces | Left pixels | Right pixels |
| ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(lift)}

The submitted footprint spans X −52 through 38. The large asymmetric
part is on the **left**. The last visible deck is Y288 at u160. At
Y287 the presentation test skips the whole deck despite continued
movement. No final orientation can be read from an OBJ at u227.
The rectangles `$86:D29C` and `$86:D2A0` (file `03529C` and `0352A0`)
have signed X offset −5 before facing, +5 after facing, half width 43
and half height 8. Their Y offsets change from 23 to 7. Keep that +5
center when testing a draw correction.

At [XSharp {ENGINE[:9]}]({deck}#L44-L61) the actor faces right and
disables direction mirroring. [The group comparison]({root}/XSharp.Tests/X1AirportTests.cs#L25-L36)
checks the packaged frames. Check the draw transform separately against
the left/right counts. [ResolveContact]({deck}#L188-L197) already uses +5.

## B315 · The open doorway during transit

The [gate](../native-code/x1/x1-pool-f336-16.md) is event 99 at (6120,231).
The table covers **every** visit from the last waiting step through
release. Each range has the same values. Pieces and priority come from
the ordinary display writer. The ink count uses the matching isolated
frame of group `$1B`, object set 6, resource `$19`. The unoccluded counts
apply before any overlap with X or the stage. An image number without a
submission can remain in memory.

| t | Gate phase | X action | Image | OBJ pieces | Opaque panel pixels | Map writes |
| --- | ---: | --- | ---: | ---: | ---: | ---: |
{chr(10).join(panel)}

| t | Camera X, Y | Player X, Y |
| ---: | --- | --- |
{chr(10).join(scroll)}

The last opening submission is t2886. There are no panel pieces from
t2887 through t2962 inclusive. The 75 travel steps at −116/256 take
place on t2888–2962. The first closing submission follows on t2963. The opening instead leaves a two-column BG1 doorway. The
first three cells return to the original descriptors at closure.
For each cell the following priority and palette values apply to all
four open-state characters. The stage character transfer and its dynamic
writes were checked for overlap. The three old gate cells use priority
0 and palette 7. Their open replacements have priority 1 and collision 0.

| WRAM | Before and after | Open | Collision | Priority | Palette | Opaque BG pixels |
| --- | --- | --- | --- | ---: | ---: | ---: |
{chr(10).join(cells)}

Every presented panel piece uses priority 3. At the pinned host revision
[the sprite is hidden during travel]({gate}#L84-L109). The native lack
of a panel during this interval agrees with that choice. A missing
doorway should be checked against [the map changes]({root}/XSharp/Engine/X1AirportPrograms.cs#L69-L73),
BG priority and the first closing submission. A raw visible flag alone
cannot establish whether the assembled scene is correct.

## B316 · Contact, pose and carry are different observations

The two runs initially keep the incoming airborne image 27 on the
capture update. At u1 the player already shows image 0 with action
`$46`. The rider latch at deck `+$2C` clears on u2–16 during folding.
Support resumes on u17. Image 0 lasts through u80, then images 0–2 cycle
while held. A continuous falling pose across the fold is
inconsistent with the observed player script. Contact flags alone
would misclassify the intervening visits.

| u | Gate X, Y | Lower X, Y | Action | Image | $0BD3/$0BD4 | Rider | Player pieces | Deck pieces |
| ---: | --- | --- | --- | ---: | --- | ---: | ---: | ---: |
{chr(10).join(contacts)}

The flags and counts shown are from the gate path. The independent
[record](b314-airport-scene.json) retains both paths. The boarding
slot is released on u412. The player's held action persists through
u760. Compare [the host hold]({deck}#L209-L230), [fold]({deck}#L89-L112)
and [release]({deck}#L159-L175) independently. Verify the transition
from the incoming image on the update after capture, even if the
ordinary grounded flag is clear. The host sets the rider on capture
and first resolves support again in [Moving]({deck}#L114-L133). Its
folding branch keeps the latch across the native gap at u2–16.

## B317 · The two cannon markers and both cleanup paths

The checkpoint-one route uses the [cannon](../native-code/x1/x1-actor-death-rogumer-cannon.md)
at events 98 and 100, coordinates (6086,178) and (6190,178). The first
two count columns track occupied `$50` bodies and `$13` rounds. The last
two are source-marker bytes. The player takes the two projectile hits
at t2330 and t2442. Both bodies are gone before the route fork.

| t | Bodies | Rounds | #98 | #100 |
| --- | ---: | ---: | ---: | ---: |
{chr(10).join(actors)}

Both paths keep zero such actors and shots through u762, the first
boss weapon test. That observation alone cannot test cleanup of live
cannons. Four independent controls isolate what the markers mean.

* **Untouched.** Each scanner claim initializes 13 HP. Two actor
  visits with camera X 400 beyond its anchor clear visibility while
  keeping its slot and marker. Crossing the admission column again
  produces no duplicate. Restoring the camera presents the same slot.
* **Destroyed.** A centered pellet at one remaining HP with the small
  pool full takes `$87:D3FA`. The body is freed while the marker stays
  claimed. A new column scan admits no replacement in that stage state.
* **Fresh start.** READY at checkpoint one (3312,0) or two (6672,0)
  leaves both claims free. Forcing the original columns independently
  can admit each cannon. The normal [checkpoint-two route](../../../tools/parity/test_x1_eagle_checkpoint.py)
  starts east of both. A claim is local to a stage load.
* **Live pair.** Scan events 97–100. Dispatch each cannon twenty times
  with X at (6138,239), leaving shots pending in `$1428` and `$1468`.
  On copies of that exact state, gate contact at (6138,239) and lower
  lift contact at (6212,356) each remove both enemies and both shots.
  The lift survives. The upper route starts gate phase 4. The lower
  route removes the waiting gate on its next item visit. All three
  markers 98–100 stay claimed in both controls.

The host [gate]({gate}#L80-L87) and [lift]({deck}#L221-L230) both
contain removal loops. Log the two source claims, entity identities,
pending shots and any later spawn when comparing the reported build.
A global ban on future checkpoint spawns would exceed this evidence.

## Source locations and reproduction

The selected instructions have 8-bit accumulator and index widths,
DBR `$86` and direct page at the active record unless indicated.

| Bus | Headerless offset | Instruction | Effect |
| --- | --- | --- | --- |
{chr(10).join(_locations(image))}

The JSON uses decimal numbers. Runs include both endpoints. `prefix`
and `cannon` append counts of bodies and rounds and marker bytes 98
and 100 to t ranges. `gate` appends phase, gate frame, player action,
pieces, priority list and edit count. `travel` is t, camera XY and
player XY. Relative u ranges `contact` append action, the two contact
bytes and rider. `movement` appends deck frame, facing mask, descriptor
and piece count. `pose` appends player action, group and frame.
`samples` follows the B316 table with one route's XY and camera XY.

With the [private image](../native-code/README.md), run
`python -B tools/parity/native_x1_airport_scene.py --replay --write`
to rebuild both approaches and the report. Without `--replay` it uses
the recorded route summaries and executes the short controls. Omit
`--write` to compare and run `python -B tools/parity/test_x1_airport_scene.py`
for regression checks. X2 and X3 are outside this study.
"""


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--replay", action="store_true", help="Run both longer stage approaches")
    parser.add_argument("--write", action="store_true", help="Refresh the report and any replayed metadata")
    args = parser.parse_args()
    rom = asm.load_game("X1")
    route = replay(rom) if args.replay else json.loads(EVIDENCE.read_text(encoding="utf8"))
    text = render(rom, controls(rom), route)
    if args.write:
        if args.replay:
            EVIDENCE.write_text(_serialize(route), encoding="utf8", newline="\n")
        DEST.write_text(text, encoding="utf8", newline="\n")
    elif EVIDENCE.read_text(encoding="utf8") != _serialize(route) or DEST.read_text(encoding="utf8") != text:
        raise SystemExit("Stale airport scene evidence")
    print("Checked X1 airport boarding, gate presentation, rider and cannon cleanup.")
