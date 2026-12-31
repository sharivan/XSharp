"""B275. X2 USA. Trace the palette, camera and mode changes down the shaft to Neo Sigma."""
from collections import Counter
from dataclasses import dataclass, field
from hashlib import sha256
import json
from zipfile import ZipFile

import annotated_routines as asm
import native_camera_locks as locks
import native_layouts as layouts
import native_placements as places
from linux_movie_audit import require
from linux_x2_moth_entry import VECTOR, RTI
import native_palette_cycles as cycles
import native_stage_palettes as stages
from native_probe import Probe
from native_x2_snail_cliff import EFFECTIVE, REQUEST, words
from test_x2_bank01_pickups import foreground
from test_x2_bank29_hologram import text_states
from test_x2_crab_rematch import run, play, start, world
from test_x2_scanner_route import Resources
from test_x2_slidame_contact import fork

DEST = asm.ROOT/"docs/parity/cloud-reviews/b275-sigma-descent.md"
HOST = "12d90e3ea87b48a14846a9298e24379a6834dbf2"
REGISTERS = (0x2100, 0x2105, 0x2106, 0x212C, 0x212D, 0x2130, 0x2131, 0x2132, 0x420C)
SCROLL = (0x210D, 0x210E, 0x210F, 0x2110)
TARGETS = (0x320, 0x360, 0x3A0, 0x3C0)
SMALL = range(0x1818, 0x1D18, 32)
NEO = 0x0D18
FALL = 0x1818
SITES = frozenset((0x29C325, 0x29C36E, 0x29C3D8, 0x02EB8F, 0x01FDE6, 0x01FDC2,
                   0x2ADF44, 0x2ADF57, 0x2ADF96, 0x2ADFCA, 0x2AE02D, 0x2AE03F,
                   0x08C956, 0x08C981, 0x08C950, 0x2AE6DE, 0x2AA800, 0x08DCDD))


def initial(image):
    """Initialize variant four at checkpoint zero, then preload a controlled upper window."""
    p = foreground(image, 5)
    p.run(0x801A, stop={0x8047}, limit=4000)
    row = layouts.pointer_rows(image, layouts.GAMES["X2"])[5]
    for a, ptr in ((0x09C5, row[3]), (0x09C8, row[8])):
        p.put(a, ptr, 3)
    p.put(0x1FEC, row[3] >> 16)
    p.run(0x82A7, stop={0x82B4})
    p.run(0xCE41, limit=1400)
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    p.put(0x1FD1, 16)
    p.put(0x09D6, 0x634B, 2)
    p.put(0x1FAD, 5)
    p.put(0x1FAE, 4)
    p.put(0xD0, 2)
    p.keys, p.requests = [], []
    run(p, 0x972A, limit=50000)
    p.put(0x1FB4, 0)
    start(p)
    for _ in range(55):
        play(p)
    for k in range(3):
        p.put(0x1FD6+k, 0x81+k)
    p.put(0x213F, 0)
    for a in range(0x7F80, 0x7F92):
        p.put(a, 0)
    for a in range(0xD18, 0x1E18):
        p.put(a, 0)
    p.run(0xDB74, limit=4000)
    p.run(0xDB8B, limit=30000)
    for a, v in zip(EFFECTIVE+REQUEST, (3584, 3584, 272, 272)*2):
        p.put(a, v, 2)
    positions = (0x09DD, 0x09E0, 0x09FA, 0x09FC, 0x1E5D, 0x1E60, 0x1E7A, 0x1E7C, 0xB5, 0xB7)
    for a, v in zip(positions, (3648, 440)*2+(3584, 272)*3):
        p.put(a, v, 2)
    phase = p.word(0xD2)
    p.run(0x97EB)
    for _ in range(8):
        p.run(0x9803, limit=3000)
    p.put(0xD2, phase, 2)
    require(p.word(NEO+10) == 8 and p.word(0x1D42) == 0x0C00 and p.word(0x1D52) == 0x041A,
            "Upper room admission changed")
    return p


class Display(Probe):
    """Run the relocated vector in a copy, isolating palette and display work for one delivery."""

    def __init__(self, image):
        super().__init__(image, db=6)
        self.code = {VECTOR+i: v for i, v in enumerate(asm.read(image, 0x088000, 0x5DE))}
        for a, v, n in ((0x4210, 128, 1), (0x4212, 0, 1), (0x4218, 0, 2), (0x421A, 0, 2), (0x2142, 0, 1)):
            self.put(a, v, n)

    def deliver(self, source):
        self._ram = source._ram.copy()
        self._ram.update(self.code)
        self.d, self.db, self.a, self.x, self.y, self.s, self.p = 0, 6, 0, 0, 0, 0x1FF, 0x30
        for a in (0x09CE, 0x09D0, 0x09D1, 0x1F63, 0x09D3, 0x09D4, 0xA3, 0xA4, 0xA5, 0xA6, 0xA7, 0x7EFFFE):
            self.put(a, 0)
        self.run(VECTOR, stop={RTI}, limit=3000)
        require(self.word(0xA1) == 0 and self.pc == RTI, "Incomplete palette acknowledgement")
        regs, transfers, scroll = {}, [], []
        for addr, v in self.writes:
            r = addr & 65535
            regs[r] = v
            if r in SCROLL:
                scroll.append((r, v))
            if r == 0x420B:
                require(v == 1 and regs[0x4300] == 0, "Unexpected channel or mode")
                transfers.append((regs[0x4301], regs[0x4302] | regs[0x4303] << 8 | regs[0x4304] << 16,
                                  regs[0x4305] | regs[0x4306] << 8, regs.get(0x2121)))
        require(scroll == [(r, source.byte(0xB5+2*i+j)) for i, r in enumerate(SCROLL) for j in (0, 1)],
                "Unexpected scroll delivery")
        first = [(4, 0x6000, 544, None)]
        follow = [(34, 768, 512, 0)] if source.byte(0xA1) else [(34, 1056, 96, 144)] if source.byte(0xA2) else []
        require(transfers == first+follow, "Unexpected DMA descriptors")
        return tuple(regs.get(a) for a in REGISTERS)


@dataclass(frozen=True)
class Observation:
    tick: int
    world: tuple
    background: tuple
    effective: tuple
    requests: tuple
    player: tuple
    neo: tuple
    child: tuple
    jobs: tuple
    sites: tuple
    registers: tuple
    stores: tuple
    colors: tuple


@dataclass
class Result:
    rows: list = field(default_factory=list)
    messages: list = field(default_factory=list)
    loads: list = field(default_factory=list)
    counts: Counter = field(default_factory=Counter)
    control: list = field(default_factory=list)
    marker: int = 0
    release: int = 0


def palette(p, address):
    return bytes(p.byte(address+i) for i in range(32))


def colors(p):
    return tuple(sha256(palette(p, at)).hexdigest() for at in TARGETS)


def observe(p, t, display):
    sites = tuple(pc for pc in p.trace if pc in SITES)
    updates = tuple(at & 65535 for at, _ in p.writes if at >> 16 in (0, 5, 6, 126) and 0x300 <= at & 65535 < 0x400)
    return Observation(t, world(p), words(p, (0xB9, 0xBB)), words(p, EFFECTIVE), words(p, REQUEST),
                       (p.word(0x09DA), p.byte(0x0A03), p.byte(0x0A7B), p.byte(0x09FF)),
                       (p.byte(NEO), p.word(NEO+10), p.word(NEO+2), p.byte(NEO+0x34), p.byte(NEO+0x35)),
                       (p.word(FALL), p.word(FALL+10), p.word(FALL+20), p.byte(FALL+19)),
                       (p.byte(0x40), p.byte(0x1F18), p.byte(0x1F1A), p.byte(0xA1), p.byte(0xA2)),
                       sites, display.deliver(p), updates, colors(p))


def replay(image):
    p = initial(image)
    visit = 0
    timeline = None
    display = Display(image)
    result = Result()

    def step(_=0):
        nonlocal visit, timeline
        visit += 1
        require(p.byte(0xD2) == 4 and p.byte(0x50) != 1, "Different phase")
        p.put(0xA1, 0)
        p.put(0xA2, 0)
        play(p, 256 if result.release and visit-result.release <= 52 else 0)
        if 0xEA07 in p.trace:
            selector = next(p.byte(a+6) for a in SMALL if p.byte(a) and p.byte(a+10) == 0x2A)
            require(not timeline, "Overlapping message")
            timeline = text_states(image, selector, visit, 1)
            result.messages.append((visit, selector, len(timeline)))
        if timeline:
            for a, value in zip((0x60, 0x1F50, 0x1F51), timeline.popleft()):
                p.put(a, value)
        if 0x29C325 in p.trace:
            result.marker = visit
        if 0x29C3D8 in p.trace:
            result.release = visit
        if result.marker:
            r = observe(p, visit, display)
            result.rows.append(r)
            result.counts.update(r.sites)
            if visit == 2463:
                result.control = blocked(p)

    while visit < 3300 and not result.counts[0x2AE03F]:
        if not p.byte(0x40):
            step()
            continue
        require((p.byte(0x40), p.word(0x42)) == (1, 0xAD38), "Different asynchronous task")
        first = visit
        selector = p.byte(0x1F18)
        job = Resources(p, step)
        require(not p.byte(0x40), "Unfinished loader")
        result.loads.append((first, selector, len(job.polls), visit))
    require(result.release and result.counts[0x2AE03F] == 1, "Did not reach encounter")
    return result


def blocked(base, last=2542):
    """Withhold only the free small slots during Neo's attempt. Preserve the other state."""
    from test_x2_slidame_contact import Watch

    p = fork(base)
    require(not any(p.byte(s) for s in SMALL), "New small actor before setup")
    seen = []

    def monitor(pc):
        if pc == 0x2ADF96:
            seen.append(pc)
            for s in SMALL:
                p.put(s, 1)
        elif pc == 0x2ADFB7:
            seen.append(pc)
            for s in SMALL:
                p.put(s, 0)

    p.trace = Watch(monitor)
    rows = []
    display = Display(p.image)
    for t in range(2464, last+1):
        p.put(0xA1, 0)
        p.put(0xA2, 0)
        play(p)
        require(not p.byte(0x40) and not p.byte(FALL), "New task or child after exhaustion")
        rows.append(observe(p, t, display))
    require(seen == [0x2ADF96, 0x2ADFB7], "Unexpected retry")
    return rows


PACKAGE = places.LEVELS/"X2"/"05.xlevel"
PACKAGE_HASH = "4d2c527cb54284e455d70d9362b759ff1c55204d82a5ed972502bf9a505c0926"


def packaged():
    """Inspect only the named revision's entity metadata when the local copy matches."""
    if not PACKAGE.exists() or sha256(PACKAGE.read_bytes()).hexdigest() != PACKAGE_HASH:
        return None
    with ZipFile(PACKAGE) as z:
        items = json.loads(z.read("entities/entities.json"))
        programs = [s for s in z.namelist() if s.startswith("animations/palette-")]
    count = sum(item["ClassName"] == "env_palette_animation" for item in items)
    require(sum(item["ClassName"] == "original_object" and item["Properties"].get("id") == 103 and
                item["Properties"].get("origin") == {"x": "3712", "y": "2048"}
                for item in items) == 1, "Wrong placement")
    return count, len(programs), "animations/palette-3B.json" in programs


def cell_count(image, layer, index):
    """Count palette selectors in the native scene descriptors. No pattern data is read."""
    spec = layouts.GAMES["X2"]
    data = layouts.read_layer(layouts.Footprint(image), spec, layouts.pointer_rows(image, spec)[5], layer)
    maps = data.map_words(index)
    return data.layout, Counter((word >> 10) & 7 for m in maps for word in data.maps[m])


def shade(image, source):
    return sha256(asm.read(image, source, 32)).hexdigest()


def profile(image):
    data = []
    for i in range(5):
        source = 0x05F094+32*i
        row = asm.read(image, source, 32)
        words = [int.from_bytes(row[j:j+2], "little") for j in range(0, 32, 2)]
        data.append((source, len(set(words)), sum((v >> shift) & 31 for v in words for shift in (0, 5, 10))))
    return data


def boundaries(image, x, y, hp=16, hold=False):
    p = Probe(image, d=FALL, db=6)
    p.put(0x1FAD, 5)
    p.put(0x09FF, hp)
    p.put(0x09DD, x, 2)
    p.put(0x09E0, y, 2)
    p.put(0x1F2C, int(hold))
    p.put(FALL, 1)
    p.put(FALL+10, 0x3B33, 2)
    result = []
    for _ in range(3):
        p.run(0x01F1BB, limit=1500)
        result.append((p.word(FALL), p.byte(FALL+19), 0x08C956 in p.trace))
    return result


def verify(image, result):
    source = places.decode_directory(image, places.DIRECTORIES["X2"])[5][2]
    require([(s.address, s.kind, s.selector, s.parameter, s.x, s.y) for s in source[47:53]] == [
        (0x29E704, 3, 8, 0, 3704, 392), (0x29E70C, 2, 0, 12, 3712, 496),
        (0x29E713, 2, 26, 4, 3712, 512), (0x29E71A, 3, 103, 0, 3712, 2048),
        (0x29E721, 2, 26, 69, 3712, 2048), (0x29E728, 2, 24, 15, 3712, 2688)],
        "Stage-five markers changed")
    tables, directories, rectangles, commands = locks.decode(image, locks.LAYOUTS["X2"])
    pos = directories[tables[5]][12]
    box = rectangles[pos]
    require((pos, box[:4]) == (0x82F41A, (3744, 3680, 512, 480)), "Different shaft trigger bounds")
    require([commands[k][1:3] for k in box.commands] == [(0x1E6E, 3584), (0x1E70, 3584), (0x1E7E, 3328)],
            "Different shaft limits")
    cfg = cycles.PROFILES["X2"]
    clock = cycles._program(image, cfg, 59)
    require(cycles._box(image, cfg, 59) == [3584, 3839, 2048, 3200] and
            (clock["firstColor"], clock["count"], clock["loopFrame"], clock["period"]) == (96, 16, 4, 13),
            "Different child activation or program")
    for selector, records in ((4, ((0x05E732, 0x360), (0x05F094, 0x3C0))),
                              (5, ((0x05F134, 0x320), (0x05F1D4, 0x3A0), (0x05F094, 0x3C0)))):
        req = stages.resolve(image, stages.GAMES["X2"], 5, selector, 0)
        require(req.transfers == records, "Different crossing program")
    rows = {r.tick: r for r in result.rows}
    require((result.marker, result.release) == (1843, 2136) and list(rows) == list(range(1843, 2932)),
            "Different story cadence")
    require(result.messages == [(499, 49, 171), (1010, 50, 285), (1556, 51, 179), (1995, 20, 48)] and
            result.loads == [(11, 4, 17, 27), (2454, 15, 9, 2462), (2601, 15, 9, 2609)],
            "Different worker waits")
    require(len(result.control) == 79, "Missing blocked scan")
    for other in result.control:
        r = rows[other.tick]
        require((r.world, r.background, r.effective, r.requests, r.player, r.neo, r.jobs[:3], r.registers, r.colors[:3])
                == (other.world, other.background, other.effective, other.requests, other.player, other.neo,
                    other.jobs[:3], other.registers, other.colors[:3]), "Collateral change in control")
        require(other.colors[3] == shade(image, 0x05F094) and (r.colors[3] != other.colors[3]) == (r.tick >= 2503),
                "Different palette control")
    layout, uses = cell_count(image, True, 6)
    require(uses == {6: 1024}, "Different BG2 palette selectors")
    for t in range(2490, 2543):
        r = rows[t]
        u, v = r.background
        require(all(layout.grid[(v+j)//256*layout.width+(u+i)//256] == 6 for i in (0, 255) for j in (0, 223)),
                "Another BG2 scene intersects the gradient")
        require(r.colors[3] == shade(image, 0x05F094+32*((t-2490)//13)), "Different animated palette")
    final = shade(image, 0x05F114)
    require(asm.read(image, 0x05F114, 32) == (0x1400).to_bytes(2, "little")*16, "Different last band")
    require(all(rows[t].colors[3] == final for t in range(2542, 2932)), "Last band was replaced")
    for t in range(2464, 2932):
        index = min(4, max(0, (t-2871)//15))
        require((rows[t].colors[0], rows[t].colors[2]) ==
                (shade(image, 0x05F134+32*index), shade(image, 0x05F1D4+32*index)),
                "Different foreground or arena palette")
    return rows


def listing(image):
    for pc, m, x, note in (
        (0x29C3DC, 8, 8, "Release the upper actor slot after posting player release."),
        (0x02EB8F, 16, 16, "Write each requested bound. DBR is $02 here."),
        (0x01FDEC, 8, 8, "Store the forward stage palette nibble after a side change."),
        (0x2ADF48, 8, 8, "Request player command $9E."),
        (0x2ADF4E, 8, 8, "Select object resource set 15."),
        (0x2ADF57, 8, 8, "Wait for the asynchronous task byte to clear."),
        (0x2ADF96, 8, 8, "Try a free small slot, returning X16 and Z set on success."),
        (0x2ADFA6, 8, 16, "Write $3B into the claimed record after the $33 ID."),
        (0x2ADFB9, 8, 8, "Initialize bands one and five even on allocation failure."),
        (0x01F1FD, 8, 8, "Carry set admits the player to the palette window."),
        (0x01F206, 8, 8, "Load the program after committing state four."),
        (0x08C933, 8, 8, "Decrement only on an eligible update."),
        (0x08C950, 16, 8, "Relative jump from the displacement field after a zero duration."),
        (0x08C9A3, 16, 8, "Write one word into the palette shadow. DBR is $05."),
        (0x01FDC2, 8, 8, "Event 52 requests object graphics again."),
        (0x2ADFCD, 16, 8, "Lock the top at 3328 after support."),
        (0x2ADFD0, 16, 8, "Set the bottom to the same camera origin."),
        (0x2AE02D, 8, 8, "Copy the pair at the current offset before increasing it."),
        (0x088079, 8, 16, "Relocated to $7E:2079. Test the full palette request before the partial one."),
        (0x088093, 8, 16, "Relocated to $7E:2093. Start the 512-byte CGRAM transfer.")):
        ins = asm.decode(image, pc, m, x)
        yield (f"| `{asm.label(pc)}` | `{asm.offset(pc):06X}` | {m}/{x} | "
               f"`{ins.mnemonic} {ins.operand}` | {note} |")


def render(image, result):
    rows = verify(image, result)
    table = []
    for t, note in (
        (1843, "Zero opens the floor, no movement lock release yet."),
        (1904, "Right barrier and farewell request."),
        (2136, "Zero leaves and posts $80."),
        (2137, "X leaves the controlled state."),
        (2204, "First visit inside the shaft rectangle."),
        (2205, "Effective bottom starts moving. Camera Y still 272."),
        (2206, "First move down after the limit changes."),
        (2211, "Y crosses 512. Stage palette selector 4."),
        (2453, "Scheduler admits the boss and the second palette marker."),
        (2454, "First $67 visit requests $9E and graphics set 15."),
        (2464, "Allocate $33/3B. Initialize the other two bands."),
        (2490, "Y crosses 2048. Child activates before stage palette 5."),
        (2542, "Last distinct value of the animated band."),
        (2601, "Y crosses 2688. Another graphics request for 15."),
        (2689, "Last eligible child visit."),
        (2690, "Y passes 3199. Timer stays at nine."),
        (2735, "Camera reaches its lower bound."),
        (2743, "Support bit set at the end of the visit."),
        (2744, "Boss locks the arena and applies foreground program 10."),
        (2775, "Request $BA for the walk after the 30-count delay."),
        (2871, "Start the five-step light sequence."),
        (2931, "Last light step. Boss enters action 4.")):
        r = rows[t]
        table.append(f"| {t} | {r.world[0]}, {r.world[1]} | {r.world[3]} | {r.background[1]} | "
                     f"`{r.player[0]:04X}` | {note} |")
    changes = []
    for j, (source, count, total) in enumerate(profile(image)):
        t = 2490+13*j
        r = rows[t]
        changes.append(f"| {t} | {r.world[1]} | {r.background[1]} | `05:{r.child[2]:04X}` | "
                       f"`{asm.label(source)}` | `{asm.offset(source):06X}` | {count} | {total} |")
    n = sum(r.tick >= result.release and bool(r.jobs[3]) for r in result.rows)
    return f"""# B275. The X2 shaft darkens through a dynamically allocated palette program

Neo Sigma allocates a small actor with ID/subtype `$33/3B`
during the fall. Its five steps progressively replace **BG palette
indices 96–111**. The second stage crossing at Y = 2048 and the
child supply the same initial row. The difference first appears
**13 eligible visits later**. With just the small allocation
blocked, the same motion, stage changes and boss initialization
leave that row at its starting value.

## Continuous route

These are dispatches from `$00:9785` on the X2 USA image.
Initialize stage 5, variant 4, from checkpoint zero. After READY
and 55 neutral visits, the harness supplies all three parts,
places the player at (3648,440), sets both camera limits to
(3584,272), rebuilds the event workspace and runs eight preload
passes. The table starts in the resulting **controlled** upper
room. The CPU handles X, Zero, the room edits, camera, live
placements, small actors and Neo Sigma without position or
inventory corrections after setup.

Hold Right only on visits 2137–2188. The text helper runs separately
with Start held. Requests at 499, 1010, 1556 and 1995 take 171, 285,
179 and 48 text steps. The graphics worker starts after visit 11
and completes after 27 for set 4. The two set 15 workers span
2454–2462 and 2601–2609. Their callbacks continue actor visits.
This schedule includes the loader waits missing from the shorter
[B409 fixture](b409-zero-floor-bursts.md). The trigger positions
and instrumented instruction order are the useful comparison
points across runs with different timings.

Camera X stays at 3584 and BG2 X at 1792 throughout the drop.
The player column is the hex word at `$09DA`, low byte first in
memory. Positions are sampled after each dispatch.

| Visit | X, Y | Camera Y | BG2 Y | Player | Observation |
|---:|---|---:|---:|---|---|
{chr(10).join(table)}

## Marker and scheduler order

The [stage 5 list](../native-placements/x2.md#stage-05) places
all five shaft markers at X = 3712.

| Event | SNES | ROM | Type/ID/parameter | Y | Consequence |
|---|---|---|---|---:|---|
| 48 | `29:E70C` | `14E70C` | `02/00/0C` | 496 | Rectangle `$82:F41A` covers x = 3680–3743, y = 480–511. |
| 49 | `29:E713` | `14E713` | `02/1A/04` | 512 | Select stage palette 4 on the forward crossing. |
| 50 | `29:E71A` | `14E71A` | `03/67/00` | 2048 | Neo Sigma is admitted ahead of the player. |
| 51 | `29:E721` | `14E721` | `02/1A/45` | 2048 | Select stage palette 5 on the forward crossing. |
| 52 | `29:E728` | `14E728` | `02/18/0F` | 2688 | Request object graphics, with no palette restart. |

On each of 2204–2210 the camera event writes 3584, 3584 and 3328
to `$1E6E/$1E70/$1E7E` in that order. The effective bottom
`$1E6C` first moves to 278 on 2205. Camera Y consumes it on 2206.
Selector 4 at `$06:A02C` copies `$05:E732` to `$0360` and
`$05:F094` to `$03C0`. Selector 5 at `$06:A034` copies
`$05:F134/$05:F1D4/$05:F094` to `$0320/$03A0/$03C0`.
All transfers here are 32 bytes per row.

On 2464, `$2A:DF96` claims `$1818` and sets the child's integer
origin to (3712,3328). The placement is dynamic. This origin is
independent of the activation test. The stage 5 handler checks
the player's low seven HP bits and the rectangle at `$06:F033`.
X must be 3584–3838 and Y must be 2048–3199 inclusive. The first
small scan leaves `+$00/01 = $81/$02`. Once eligible it changes
`+$01` to 4 and loads the first row immediately. A later pause
at `$1F2C` or leaving the rectangle suspends the countdown.

## Which colors change

The program pointer at `$05:8076` leads to `$05:82B4`. Header
bytes `$C0/$10` select byte offset 192 and 16 words. Each
three-byte record sets `+$13` to 13 and `+$14` to the duration
address, followed there by a little-endian source pointer in bank
05. The sums below add the three five-bit channels of all 16
words before any display composition. They measure the palette,
without estimating final screen luminance.

| Visit | Player Y | BG2 Y | Record | Source | ROM | Distinct words | Channel sum |
|---:|---:|---:|---|---|---|---:|---:|
{chr(10).join(changes)}

The zero-duration marker at `$05:82C5` adds `$FFFC` to
`$82C6`. It returns to the last record at `$82C2`. The CPU
rewrites this flat dark-blue row (`$1400`) eleven times through
2685. On 2690 the player leaves the window. The child remains
allocated with timer 9 and the last row persists through 2931.

During the five distinct steps the entire 256 × 224 BG2 viewport
falls in scene 6. All 1,024 tile descriptors in that scene select
palette 6. This establishes which layer can show the effect.
Transparent pixels and intervening layers still affect the final
picture.

The boss separately initializes rows 1 and 5 on 2464. Starting
at 2871, `$2A:E02D` uses offsets 0, 32, 64, 96, 128 every 15
visits from `$05:F134` and `$05:F1D4`. These stores brighten the
lower arena while row 6 remains unchanged. Do not rewind the shaft
program on landing.

## Independent controls

* On 2490 the child runs before the palette event. Both write
  `$05:F094` into `$03C0`, so `$A1` reaches two. The next
  eligible delivery still performs a single full palette transfer.
* A fork after 2463 marks only the 40 free small headers occupied
  from `$2A:DF96` until `$2A:DFB7`. There is no retry. Through
  2542 all 79 player, camera, boss, selector and display register
  samples agree. Rows 1, 3 and 5 agree. Row 6 first differs on
  2503 and stays different through the end of this control.
* On each of {len(result.rows)} visits from the marker through action 4,
  a private copy runs the relocated vector from `$7E:2000`
  to `$7E:2042` with the ready gate supplied, unrelated queues
  drained and fixed port reads. This observes the CPU writes to
  the display and DMA registers. On the {2932-result.release} visits from
  Zero's release through action 4, {n} have full CGRAM requests.
  Each sets channel zero to source `$00:0300`, size 512 and
  destination `$2122` after setting `$2121` to zero.
* The final writes to `$2100/$2105/$2106/$212C/$212D` after
  release stay at `$0F/$09/$00/$13/$00`. Color math controls
  `$2130/$2131` and final HDMA enable `$420C` stay zero.
  The earlier farewell window has its own display changes and
  ends before player release. This test does not time VBlank,
  simulate the PPU or identify a display frame in a movie.

## Selected instructions

Offsets refer to the headerless ROM. M/X are widths in bits.
D selects the current actor or event until the palette copy
temporarily uses page zero. See the [camera](../native-code/x2/x2-event-00.md),
[stage crossing](../native-code/x2/x2-dynamic-trigger.md),
[small program](../native-code/x2/x2-pool-f653-33.md),
[boss setup](../native-code/x2/x2-shared-2adf85.md) and
[paired copies](../native-code/x2/x2-shared-2ae6c8.md) for the
surrounding code.

| SNES | ROM | M/X | Instruction | Effect |
|---|---|---|---|---|
{chr(10).join(listing(image))}

## Engine handoff and reproduction

At `{HOST}`
`X2NeoSigmaControl.cs` posts `ColorStep = 0` in the Darken
phase. `X2NeoSigma.cs` lines 59–70 and 137–143 apply rows 1
and 5, set the room and edit the map. The setup does not launch
the dynamic `$33/3B` program. The ordinary placement exporter in
`ROMExporter/LevelWriter.Animations.cs` lines 83–87 reads static
type 1 records. The stage package includes 20 palette animation
entities and ten distinct programs. It has the boss at (3712,2048)
and no `animations/palette-3B.json`. Its SHA-256 is
`{PACKAGE_HASH}`.

Check the one-shot allocation at boss setup, its own activity
window, the 13-visit changes at indices 96–111 and retention after
the cutoff. Preserve the two existing boss bands. The source and
package comparison leaves actual rendering in XSharp open.

From `tools/parity` set `XSHARP_TEST_ROM_X2` to the private
headerless image. Run `python -B -m unittest test_x2_sigma_descent`
or regenerate with `python -B native_x2_sigma_descent.py --write`.
The package check is separate and only applies to the hash above.
"""


def main():
    import argparse

    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X2")
    output = render(image, replay(image))
    if args.write:
        DEST.write_text(output, encoding="utf-8", newline="\n")
    elif output != DEST.read_text(encoding="utf-8"):
        raise SystemExit("Different shaft report")


if __name__ == "__main__":
    main()
