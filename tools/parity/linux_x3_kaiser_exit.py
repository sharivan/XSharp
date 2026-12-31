"""R48. Follow two private clocks to the Kaiser hit and the BG2 handoff."""
import argparse
from bisect import bisect_left
from pathlib import Path

import annotated_routines as asm
from linux_movie_audit import digest, require
import linux_x3_kaiser_display as display
import linux_x3_kaiser_live as live
import linux_x3_kaiser_release as release
import native_x3_kaiser_redirect as redirect
from native_x3_object_order import START, match

DEST = display.DEST.with_name("b195-kaiser-exit.md")
BODY, SHOT, WEAPON = live.BODY, redirect.SHOT, redirect.WEAPON

HASHES = {
    "timed": (
        "ad7f7b43a5cee3886c4859863da3ea2de38e9e4b1a951c03ca5cfb0337deb16d",
        "417DF9BE1CBF54D2B9FDA8202E398DBEC0097A2DE7622FB50711C71814CB33FD",
        "B41F90A0048AFA57D015D2F1033064D1FCAA89C84F6447E785031248AD87882A",
        "797A3A59FBA274CFB8397D9CE63EA971958E10495E9B44B15D07822705515415",
        "0FFEA82DD821B83FABD837B90B6CA4E90E669E2A604975C9F34A4B4E35736AB4",
        "24C90813993878703BCFD34C4633CE4D5EF8456CCBC90A5EA2DEF5C9FB091F34",
    ),
    "lift": (
        "e767caf88d0ff182dce2032fb0f1d324baa6b1373d106df3ae6c424ded48ba52",
        "FAA30740C9E2E4355DEEC60069A29C3CB9384CA48AFB4E1A1B59E3874F52DD2B",
        "D38036ACEE98172DDC8F6B39605DF72434C5C083C424128B73A7F7F3BCD5F093",
        "1ACE00C2933748D12F99F0E5B0EE6B4E5101F23B576C75E4DD03281B98C43491",
        "2AE46A400CC1269F22AB39D492096BC49B28A044A9083CB0FCAEB04D59ACE3CA",
        "12D79C391181169AC390B7E9F2ECB42002CD58004229F7EA1C5E03CFD273A8FC",
    ),
}


def read(base, route):
    path, raw, visits, pixels, warnings = release.read_pair(base, route)
    hashes = (pixels, *(digest(path/name) for name in live.PRODUCTS))
    require(hashes == HASHES[route], "Different cold-start control")
    require(all(pair["waterboxHashMismatch"] == 0 for pair in warnings), "Unexpected module identity")
    return display.Scene(path, raw, visits, asm.load_game("X3")), hashes, warnings


class Clock:
    """Link each actor callback to its next submitted list by master cycles."""
    def __init__(self, scene, form):
        require(form in (0x5E, 0x5F), "Different Sigma form")
        self.scene = scene
        self.form = form
        self.starts = [(r["tick"], r["frame"]) for r in live.events(scene.folder, scene.last) if r["at"] == START]
        require([r[1] for r in self.starts] == [c.start for c in scene.commands], "Different command boundaries")
        self.contact, = [r for r in scene.visits if r[1] == 0x04CF38 and r[3] == BODY and r[20] == form]
        self.hit = self.contact[0]
        self.origin = self.index(self.contact)
        self.end = 5488 if form == 0x5E else scene.last+1
        self.visits = [r for r in scene.visits if self.hit <= r[0] < self.end]

    def index(self, row):
        i = bisect_left(self.starts, (row[2], 0))
        require(i < len(self.starts), "Missing submission after callback")
        return i

    def update(self, row):
        return self.index(row) - self.origin

    def command(self, t):
        i = self.origin+t
        require(0 <= i < len(self.starts), "Requested a missing command")
        return self.scene.commands[i]

    def rows(self, pc):
        return [r for r in self.visits if r[1] == pc]

    def one(self, pc):
        row, = self.rows(pc)
        return row


def prefix(a, b):
    """Find the first actual input, domain and compact-state differences."""
    def first(left, right):
        return next(i for i, (x, y) in enumerate(zip(left, right)) if x != y)

    def domain(scene):
        return (scene.folder/"domains.csv").read_bytes().splitlines()[1:]

    def buttons(scene):
        return (scene.folder/"input.csv").read_bytes().splitlines()

    button = first(buttons(a), buttons(b)) + live.FIRST + 1
    ram = first(domain(a), domain(b))
    stamp = live.FIRST + first(a.raw, b.raw) // live.SIZE
    return button, ram, stamp


def directions(scene):
    """Use recorded controller edges independently of commands or shadow writes."""
    history = dict(tuple(map(int, line.split(","))) for line in (scene.folder/"input.csv").read_text().splitlines())
    jump = []
    release_y = []
    for n in range(6399, 6603):
        if history[n] & 32768 and not history[n-1] & 32768:
            jump.append(n)
        if not history[n] & 16384 and history[n-1] & 16384:
            release_y.append(n)
    return tuple(jump), tuple(release_y)


def sample(scene, n):
    """Pair CPU state, pending list and the currently displayed one at n."""
    commands = [c for c in scene.commands if c.start == n]
    display_command, dma = scene.active(n)
    oam = scene.state(n)[1]
    require(match(scene.image, display_command, oam), f"Different OAM on display {n}")
    shot = [(a.owner, kind, a.x, a.y) for c in commands
            for a, kind in zip(c.actors, c.kinds, strict=True) if a.owner in (SHOT, WEAPON)]
    player = (scene.field(n, 0x09DD, 2), scene.field(n, 0x09E0, 2), scene.field(n, 0x09FF) & 127)
    return n, player, scene.field(n, BODY+39) & 127, scene.field(n, 0x09CC), tuple(shot), display_command.start, dma


def view(scene, n):
    """Re-evaluate the occupied BG2 points with and without the observed mask."""
    from collections import Counter
    from PIL import Image
    from native_obj_order import mode1_winner, row_budget, unpack

    c, dma = scene.active(n)
    _, oam, colors = scene.state(n)
    require(match(scene.image, c, oam), f"Different submitted objects at {n}")
    ports = dict(scene.ports[dma])
    for t in range(dma+1, n+1):
        require(not any(r in scene.writes[t] for r in range(0x210D, 0x2111)), "Scroll during a hold")
        ports.update(scene.ports[t])
    require(ports[0x212C] in (0x11, 0x13) and tuple(ports[a] for a in
            (0x2100, 0x2105, 0x212D, 0x2130, 0x2131)) == (15, 9, 0, 0, 0), f"Different display mode at {n}")
    require(scene.ports[dma][0x2102] == scene.ports[dma][0x2103] == 0, "Unexpected OAM origin")
    fx, fy, h, v = scene.scrolls(dma)
    enabled = bool(ports[0x212C] & 2)
    vram = scene.vram(n)
    page = display.high_page(vram)
    require(len(page) == 5822, f"Changed Kaiser map at {n}")
    points = {((x-h) & 255, (y-v-1) & 255): i for (x, y), i in page.items() if (y-v-1) & 255 < 224}
    entries = unpack(oam)
    sprites = display.oam_points(entries, vram, points)
    unsafe = {y for y in {p[1] for p in points} if any(
        count > limit for count, limit in zip(row_budget(entries, y), (32, 34), strict=True))}
    with Image.open(scene.folder/f"native-{n}.png") as image:
        frame = image.convert("RGB")
    counts = Counter()
    sample_point = None
    for (x, y), bg in points.items():
        if y in unsafe:
            counts["skip"] += 1
            continue
        layers = {}
        indices = {"backdrop": 0, "BG2H": bg}
        _, tile = display.descriptor(vram, 1, fx+x, fy+y+1)
        if color := display.lookup(vram, tile, fx+x, fy+y+1):
            layers[1] = bool(tile & 8192)
            indices["BG1H" if layers[1] else "BG1L"] = color
        obj, index = sprites.get((x, y), (None, None))
        if obj is not None:
            indices[f"OBJ{obj.priority}"] = index
        hidden = mode1_winner(9, obj, layers)
        shown = mode1_winner(9, obj, {**layers, 2:True})
        winner = shown if enabled else hidden
        recorded = display.rgb5(frame.getpixel((x, y)))
        require(recorded == display.palette(colors, indices[winner]), f"Wrong mask result at {n} ({x},{y})")
        counts["checked"] += 1
        if shown != hidden:
            counts["changes"] += 1
            if display.palette(colors, indices[shown]) != display.palette(colors, indices[hidden]):
                counts["distinct"] += 1
                if sample_point is None:
                    sample_point = x, y, indices[shown], indices[hidden]
    return n, c.start, dma, ports[0x212C], h, v, counts, sample_point


def exercise(scene, early):
    """Use the same combat setup as the charge scan. Compare both variants up to their first hit."""
    model = redirect.Observe(redirect.prepare(scene))
    masks = dict(live.controls(scene.raw, release.trial(early)))
    last = 190 if early else 174
    commands = {c.start:c for c in scene.commands if redirect.ROOT < c.start <= redirect.ROOT+last}
    submissions = {SHOT: [], WEAPON: []}
    for t in range(1, last+1):
        n = t+redirect.ROOT
        mask = model.step(t, 20 if early else 0, 205 if early else 185)
        require(mask == masks[n], f"Different pad at {n}")
        for a, width in (*redirect.CHECKS, (0x09EF, 1), (0x09F2, 2)):
            value = model.cpu.word(a) if width == 2 else model.cpu.byte(a)
            require(value == scene.field(n, a, width), f"Different field {a:04X} on {n}")
        require(model.cpu.byte(0x09FF) & 127 == scene.field(n, 0x09FF) & 127, f"Player HP on {n}")
        for actor in commands[n].actors:
            if actor.owner in submissions:
                xy = model.cpu.word(actor.owner+5), model.cpu.word(actor.owner+8)
                require((actor.x, actor.y) == xy, f"Different projectile at {n}")
                submissions[actor.owner].append(t)
    require(model.launch == [(94, 0, SHOT, 1, 8, 16)] and model.vectors == [(64, 0, 0xFE00)],
            "Different launch or vertical aim")
    return model, submissions


def missed(scene):
    require(directions(scene) == ((6544, 6568), (6583,)), "Unexpected aligned jump")
    require(scene.at(0x04CF38) == scene.at(0x04CF5C) == [4647]
            and not scene.at(0x059E04) and not scene.at(0x059E1E), "Aligned control defeated Kaiser")
    require(sample(scene, 6532) == (6532, (1814, 2735, 3), 32, 40,
                                   ((SHOT, 0x062C, 1812, 2583),), 6531, 6532), "Different turn")
    require(sample(scene, 6572) == (6572, (1814, 2682, 0), 32, 80,
                                   ((SHOT, 0x062C, 1812, 2663),), 6571, 6572), "Different lethal contact")
    require((scene.field(6571, 0x09FF), scene.field(6572, 0xD2), scene.field(6572, 0xD6),
             scene.field(6573, 0x09DA, 2)) == (3, 6, 240, 0x020C), "Missing death wait")
    frames = []
    for n in range(6573, 6605):
        command, dma = scene.active(n)
        require(dma == n and command.start == n-1 and match(scene.image, command, scene.state(n)[1]),
                "Different death wait admission")
        shots = [(a.x, a.y) for a in command.actors if a.owner == SHOT]
        require(shots == ([(1812, 2663)] if n <= 6603 else []), "Different number of retained commands")
        if shots:
            frames.append(n)
    return frames


def clocks(clock):
    """Separate the hide marker, both 30-count waits and the first physical enable change."""
    scene = clock.scene
    hide, reset, text = (clock.one(pc) for pc in (0x059E04, 0x059E1E, 0x059E43))
    require((clock.update(hide), clock.update(reset), clock.update(text)) == (643, 673, 703),
            "Different defeat delays")
    require(hide[3] == reset[3] == text[3] == BODY and hide[4] & 255 == 17 and reset[5] == 32768,
            "Different layer store or offset")
    require((hide[7] & 48, reset[7] & 48, text[7] & 48) == (48, 32, 48), "Different post-defeat widths")
    require((hide[0],reset[0],text[0]) == (7331,7391,7469), "Different callback displays")
    for t in range(643, 703):
        start = clock.command(t).start
        require(scene.field(start, BODY+57) == (673 if t < 673 else 703)-t and
                scene.field(start, BODY+58) == (6 if t < 673 else 8), f"Different delay on {start}")
        require(scene.field(start, 0x1F5D) & 1 == int(t < 673), f"Different layer flag on {start}")
        require(scene.field(start, 0x00C1) == 17, "Missing disabled layer")
    changed = next(e for e in live.events(scene.folder, scene.last) if
                   e["tick"] > hide[2] and e["at"] & 65535 == 0x212C and e["value"] == 17)
    return hide, reset, text, changed


def hit(clock):
    """Check the unmodified response byte before and after the one-HP hook."""
    scene = clock.scene
    require(directions(scene) == ((6524, 6548), (6583,)), "Different early jumps")
    require(scene.at(0x04CF38) == scene.at(0x04CF5C) == [4647, 6588], "Different pair of hits")
    for n,action,pose,facing in ((6547,0x0212,0x27,0x22),(6548,0x0010,0x27,0x22),
                                 (6549,0x0210,0x2A,0x22),(6582,0x0208,0x1A,0x62),
                                 (6583,0x0208,0x23,0x62),(6584,0x0208,0x24,0x62)):
        require((scene.field(n,0x09DA,2),scene.field(n,0x09EF),scene.field(n,0x09E9)) ==
                (action,pose,facing), f"Different kick or release image on {n}")
    compare, = [r for r in clock.rows(0x04CF0E) if r[3] == BODY and r[5] == WEAPON]
    lethal = clock.one(0x04CF5C)
    old = clock.contact
    require(compare[2] < old[2] < lethal[2] and compare[0] == old[0] == lethal[0] == 6588,
            "Unexpected lethal path")
    require(all((r[3], r[5], r[6], r[7] & 48, r[20]) == (BODY, WEAPON, 0x04BD, 32, 95)
                for r in (compare, old, lethal)), "Unexpected contact registers")
    require(asm.read(scene.image, 0x06E4A5+old[6], 1) == bytes([2]) and
            (old[19], lethal[19], lethal[4] & 255, lethal[7] & 131) == (32, 1, 255, 128),
            "Different hit points, subtraction or flags")
    require(scene.field(6588, BODY+1) == 4 and scene.field(6588, BODY+39) & 127 == 0,
            "Missing defeat state")
    require(scene.field(6588, 0x09FF) & 127 == 3, "Player took damage")
    require(sample(scene,6588) == (6588,(1829,2647,3),0,96,
                                   ((WEAPON,3,1860,2635),(SHOT,0x062C,1812,2695)),6587,6588),
            "Different two-shot contact geometry")
    require(not any(r[3] in display.KAISER and r[5] == WEAPON for r in clock.rows(0x04CF19)),
            "Unexpected reflection")
    return compare, old, lethal


def components(c):
    return tuple((a.owner, k) for a, k in zip(c.actors, c.kinds, strict=True)
                 if a.owner in display.KAISER and k & 255 in (0x44, 0x5F))


def admission(clock, changed):
    scene = clock.scene
    n = changed["frame"]
    before, held, after = (scene.active(t) for t in (n-1,n,n+1))
    require(before == held == (clock.command(642), n-1) and after == (clock.command(643), n+1),
            "Unexpected BG2 mask or DMA order")
    require(scene.state(n)[1] == scene.state(n-1)[1] != scene.state(n+1)[1], "Unexpected OAM hold")
    for t in range(0, 643):
        c = clock.command(t)
        kinds = ((0x085F if t < 2 else 0x045F), *display.KINDS[1:])
        require(components(c) == tuple(zip(display.KAISER,kinds,strict=True)), f"Missing actor at visit {t}")
    for t in range(643, 704):
        require(not components(clock.command(t)), f"Late Sigma at visit {t}")
    for i in range(clock.hit, clock.command(703).start+1):
        c, dma = scene.active(i)
        require(match(scene.image, c, scene.state(i)[1]), f"Different OAM at display {i}")
        require(scene.writes[i][0x212C] == [19 if i < n else 17], f"Different mask at {i}")
    require((changed["pc"],changed["v"],changed["h"]) == (0x7E2339,225,301), "Different mask writer")
    return before[0].start, before[1], after[0].start, after[1]


def bus_rows(scene, ns):
    result = []
    for n in ns:
        c, dma = scene.active(n)
        fx, fy, h, v = scene.scrolls(dma)
        result.append((n, c.start, dma, len(components(c)), scene.field(n, 0xC1),
                       scene.ports[n][0x212C], scene.field(n, 0x1EA2, 2),
                       scene.field(n, 0x1EA4, 2), h, v))
    return result


def calls(model, submissions, early):
    require(model.redirect == [(134, 1812, 2583, *((1813, 2702) if early else (1814, 2735)), 2, 0)],
            "Different redirect")
    if early:
        require(not model.hurt and model.responses == [(190, BODY, 0x04BD, 2)] and
                model.cpu.byte(BODY+39) == 0x9E, "Different full-health result")
    else:
        require(model.hurt == [(174, SHOT, 0x062C, 0xF115, 1812, 2663, 1814, 2682, 8, 251, 160)]
                and not model.responses, "Different lethal missile")
        require(submissions == {SHOT:list(range(96,175)), WEAPON:[]}, "Different aligned submissions")
    return len(submissions[SHOT]), len(submissions[WEAPON])


SITES = (
    (0x04CF38, 8, 16, "After the hook, D=$0D58, +$27 is one."),
    (0x04CF3D, 8, 16, "Y=$04BD into bank $06. One minus two gives $FF after SEC."),
    (0x04CF40, 8, 16, "N set, Z and C clear. Skip the ordinary HP store."),
    (0x04CF5C, 8, 16, "Clear +$27. X=$10D8 still identifies the attacking record."),
    (0x059DFA, 8, 8, "Call the shared boss defeat worker."),
    (0x059DFE, 8, 8, "Read +$34. One is sufficient here."),
    (0x059E00, 8, 8, "While zero, return without changing the main mask."),
    (0x059E04, 8, 8, "A=$11. Disable BG2 in the shadow, leaving BG1 and OBJ."),
    (0x059E09, 8, 8, "Set substate six."),
    (0x059E0D, 8, 8, "Start the first wait at 30."),
    (0x088334, 8, 8, "Copied to $7E:2334. Read the shadow during NMI."),
    (0x088336, 8, 8, "Runs at $7E:2336. Publish the main mask."),
    (0x059E10, 8, 8, "Substate six decrements the timer. Return if nonzero."),
    (0x059E16, 8, 8, "A=1. Clear bit zero of the transition byte."),
    (0x059E1B, 8, 16, "After REP #$10, choose the offset sentinel."),
    (0x059E1E, 8, 16, "Replace the horizontal offset."),
    (0x059E21, 8, 16, "Replace the vertical offset."),
    (0x059E2A, 8, 16, "X=$00A0, Y=$001C. Request the ordinary effect row."),
    (0x059E32, 8, 8, "Call between the offsets and the reload. Its duration was not hooked."),
    (0x059E38, 8, 8, "Start another 30 updates."),
    (0x059E3C, 8, 8, "Switch to substate eight."),
    (0x059E3F, 8, 8, "Substate eight decrements the timer."),
    (0x059E43, 8, 8, "Select message $1F on zero."),
    (0x059E48, 8, 8, "Submit the selector via $0008."),
    (0x059E54, 8, 8, "Substate ten polls the sign of $1F3F."),
    (0x059E61, 8, 16, "Substate twelve asks for an enemy record. Retry if Z clear."),
    (0x059E6C, 8, 16, "On success, select actor $60."),
)


def listing(image, sites=SITES):
    rows = ["; Bus       File    A  X   Instruction"]
    for pc, m, x, note in sites:
        item = asm.decode(image, pc, m, x)
        code = f"{item.mnemonic} {item.operand}".strip()
        rows.append(f"${asm.label(pc)}  ${asm.offset(pc):06X} {m:2} {x:2}   {code:17} ; {note}")
    return "\n".join(rows)


def palette_clock(clock):
    """Keep the command age through holds. Match 45 opaque colors per physical sample."""
    from managed_x3_sigma_exit import worker

    scene = clock.scene
    rows = worker(scene.image)
    producers = {c.start:i-clock.origin for i,c in enumerate(scene.commands)}
    timing = {}
    for n in range(clock.hit,clock.command(703).start+1):
        c, dma = scene.active(n)
        t = producers[c.start]
        if t not in rows:
            continue
        timing.setdefault(t,[]).append(n)
        colors = scene.state(n)[2]
        expected = rows[t]
        for start, reference in ((80,expected.tile),(192,expected.armor),(160,expected.effects)):
            actual = tuple(display.palette(colors,start+i) for i in range(1,16))
            require(reference == actual, f"Changed physical bank {start} on {n}, update {t}")
    require(tuple(timing) == tuple(range(153,703)), "Different palette control admissions")
    times = (timing[153][0],timing[248][0],timing[673][0],timing[674][0],timing[702][-1])
    require(times == (6743,6873,7439,7441,7469), "Different physical palette boundaries")
    return times, sum(map(len,timing.values()))


def hold(clock, reset):
    """The timer reload, next list and first new DMA have separate timestamps."""
    scene = clock.scene
    first = reset[0]
    resumed = clock.command(673).start
    require((first,resumed,clock.command(674).start) == (7391,7437,7439), "Different second wait")
    for n in range(first,7439):
        require(scene.active(n) == (clock.command(672),first), f"Unexpected transfer before {n}")
        require((scene.field(n,0x09CC), scene.field(n,BODY+57), scene.field(n,BODY+58)) ==
                ((1,0,6) if n<resumed else (1,30,8)), f"Unexpected timer during {n}")
        require((scene.field(n,0x1EA2,2),scene.field(n,0x1EA4,2)) == (32768,32768), "Offset during hold")
        if n > first:
            require(not any(scene.writes[n][a] for a in range(0x210D,0x2111)), "Scroll during the hold")
    require(not clock.rows(0x059E67) and not clock.rows(0x059FAE), "Unexpected virus entry")
    require(all(scene.writes[n][0x212C] == [17 if n<7473 else 21] for n in range(7469,scene.last+1)),
            "Different dialogue layer timing")


def ledger(scene):
    """Describe the PPU timing separately from the counter decrements."""
    clock = Clock(scene, 0x5F)
    hit(clock)
    hide, reset, text, change = clocks(clock)
    admitted = admission(clock, change)
    shifted = change["frame"]
    most = len(scene.commands)-clock.origin-1
    frames = (hide[0], shifted, shifted+1, reset[0], reset[0]+1, clock.command(673).start,
              clock.command(674).start, clock.command(675).start, text[0])
    details = bus_rows(scene, frames)
    checks = tuple(view(scene,n) for n in (*range(hide[0],hide[0]+7),reset[0],reset[0]+1))
    hold(clock,reset)
    return (clock.hit, hide[0], reset[0], text[0], shifted, change["v"], change["h"], most,
            admitted, details, checks, palette_clock(clock))


def proof(base, opening):
    first = redirect.evidence(opening)
    aligned, left, warnings = read(base, "timed")
    require(prefix(first, aligned) == (6495,6495,6495), "Different opening")
    require(len(missed(aligned)) == 31, "Changed shot duration")
    counts = calls(*exercise(aligned, False), False)
    del first
    early, right, notes = read(base, "lift")
    require(prefix(aligned, early) == (6524,6524,6524), "Different input split")
    second = calls(*exercise(early, True), True)
    return (early.image, left, right, (warnings,notes), counts, second, ledger(early))


def matrices(details, checks):
    states = []
    for n, start, dma, count, c1, tm, dx, dy, h, v in details:
        states.append(f"| {n} | {start} | {dma} | {count} | `${c1:02X}` | `${tm:02X}` | "
                      f"`${dx:04X},${dy:04X}` | `${h:04X},${v:04X}` |")
    screens = []
    for n, _, _, _, _, _, totals, point in checks:
        text = "none" if point is None else f"{point[0]},{point[1]} • {point[2]}/{point[3]}"
        screens.append(f"| {n} | {totals['checked']} | {totals['skip']} | "
                       f"{totals['changes']} | {totals['distinct']} | {text} |")
    return "\n".join(states), "\n".join(screens)


def render(image, left, right, warnings, counts, second, values):
    n, hidden, reset, message, shown, v, h, last, admitted, details, checks, (times,total) = values
    rows, screens = matrices(details, checks)
    return f"""# B195 · The Kaiser BG2 handoff after a lethal hit

ENG-20261229-16, R48, X3 USA. **Display {shown} is the first
with BG2 disabled after the hit.** The actor writes the shadow on
{hidden}, its 643rd update after contact. The offsets change on
{reset}, another 30 actor updates later. There is no need to clear
the tilemap for this transition. **OAM still contains all four
Kaiser records on {shown}.** Their final list is held for this
display. The next transfer removes them on {admitted[3]}.

## Keep both wall controls

Follow the [opening](b195-kaiser-display.md) through the 49 held
displays. Keep Y pressed through 6582 and release on 6583 in
both new controls. The movement reproduces the
[earlier CPU predictions](b195-kaiser-redirect.md). Each cell
below uses a physical display number. The shot turns at 6532 in
both runs and takes the same vertical vector.

| Movement | B starts | X at the turn | First fatal contact | Result |
| --- | --- | --- | --- | --- |
| Aligned | 6544 and 6568 | 1814,2735 | 6572 | Missile at 1812,2663 kills X before release |
| Start 20 visits earlier | 6524 and 6548 | 1813,2702 | {n} | Charge reaches the body at +5 from release |

The first input, five-domain record and compact-state differences
all occur at 6495 between opening and aligned, then 6524 between
aligned and early. In the aligned case X goes from three HP to
zero at (1814,2682). The last shot position remains submitted
on 6573–6603 and disappears from physical OAM on 6604. Kaiser
stays at 32 HP. No second-form defeat hook fires on that route.

In the early case, `$04:CF0E` selects `$06:E4A5+$04BD`, response
2, with D=`$0D58` and X=`$10D8`. The full-health CPU control
retains 30 HP. The display test changes only the receiver's HP
from 32 to one at the first positive `$04:CF38` for each form,
after the response was selected. On {n} the subtract produces
`$FF`, N set and Z and C clear. `$04:CF5C` clears HP. X still
has three HP at (1829,2647). The Buster is at (1860,2635).
The missile is still present at (1812,2695) in the newly
produced list. This is a controlled defeat, with a real projectile
contact and a deliberately shortened fight.

From the first player visit on 6399 through the contact, the
comparison with the CPU checks each input, action, position,
attribute, pose, velocities, charge, HP magnitude, logic clock,
RNG and both boss coordinates. It also checks {counts[0]} missile
submissions on the aligned route, then {second[0]} missile and
{second[1]} Buster submissions on the early route. The CPU setup
uses the same reconstruction as the redirect test.

## From the caller to the hardware

`t=0` is the command list following the hit, indexed by master
cycles. For subsequent updates count producers at `$03:8DAE`.
Each physical sample uses the last completed producer before the
most recent admitted transfer at `$7E:2043`. The screen can hold
one list for more than one display. `$C1` and the offsets are
the end-of-display WRAM values. `$212C` and the scroll are the
values used on that display.

| Display | Producer | DMA | Kaiser records | `$C1` | `$212C` | `$1EA2,$1EA4` | `$210F,$2110` |
| ---: | ---: | ---: | ---: | --- | --- | --- | --- |
{rows}

* The last four-record producer starts at {admitted[0]}. Its first
  admitted transfer is {admitted[1]}. The producer at {admitted[2]}
  omits the body and all three links. Its transfer is {admitted[3]}.
  The held OAM bytes match the preceding display exactly. Before
  removal the packed body kind is `$085F` on updates zero and one,
  then `$045F` through 642. The three `$44` IDs retain their subtypes.
  All observed OAM states from the hit through the message request
  agree with their lists.
* The first `$11` main-screen store after the hide callback occurs
  at V={v}, H={h}, reported PC `$7E:2339`, just after
  [the store at `$7E:2336`](../native-code/x3/x3-shared-39b89f.md).
  The already populated page stays in VRAM.
* Substate six counts down from 30. On update 673, bit zero of
  `$1F5D` clears and 16-bit X replaces both offsets. The ordinary
  effect row is requested separately. Both waits count 30 updates,
  spanning {reset-hidden} and {message-reset} physical displays here.
  The timer is still zero in substate six on 7391–7436. It reloads
  to 30 with substate eight on 7437, when the producer for update
  673 finally starts. The prior transfer remains active through
  7438. No scroll writes occur on 7392–7438. The next transfer
  uses `$8480,$8B00` on 7439. The two `$8000` values are offsets.
* At update 703, display {message}, `$05:9E43` selects message `$1F`.
  The main mask becomes `$15` on 7473, adding BG3 while BG2 stays
  disabled through 7750. The trace includes {last} complete
  producers after contact. It ends before `$05:9E67` or
  `$05:9FAE`. The [later allocation](../native-code/x3/x3-shared-05979c.md)
  has a separate isolated CPU control.

The 15 nontransparent entries of each of BG2 palette 5, OBJ 4
and OBJ 2 match the [independent CPU task](b195-kaiser-tint.md)
across {total} physical displays, {times[0]}–{times[-1]} inclusive,
when indexed by the displayed producer. This includes the color
split on {times[1]}, the ordinary OBJ 2 row on {times[2]} and
restoration of the other two rows on {times[3]}. Using the
callback display as the transfer date would put the restored
effect colors {times[2]-reset} displays too early.

### Compare the occupied page under both masks

For each selected display, keep its actual scroll, BG1, object
data and CGRAM. Recompute the high BG2 winner with the bit clear
and set. The actual mask must reproduce the observed RGB5 color.
This second calculation separates the enable bit from the later
retirement of the four records. The source page has 5,822 opaque
points. The screen clips some rows. The skip column excludes lines
above 32 objects or 34 eight-pixel slivers.

| Display | Checked | Skipped | Different winner | Different color | Example x,y • shown/hidden CGRAM index |
| ---: | ---: | ---: | ---: | ---: | --- |
{screens}

Display 7332 changes the winning layer at 3,543 points but the
flash makes every color at those points identical. The first
distinguishable difference after the mask change is on 7335.
At (96,68), for example, index 40 wins with BG2 hidden. Re-enabling
BG2 would give index 95. Both are tested against that display's
own palette.
These checks compare the actual display with its own alternate
mask, without carrying a palette or a sprite position from a
different display.

### Selected instructions

A and X are widths in bits. File offsets assume headerless LoROM.
The actor uses DBR=`$06`. The two bank-eight instructions are
shown at their source addresses before the WRAM copy.

```asm
{listing(image)}
```

## Engine checks and reproduction

The [compiled timer control](b195-kaiser-tint.md) checks the
`ce0f310a6` build against the relevant sources at `8a7af9301`.
The Kaiser controllers and defeat palette methods are unchanged
in `78be450ea`. The
[wall-shot change](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp/Engine/Entities/PlayerGunOrigin.cs#L28-L39)
at `97d851baa` affects the outgoing slide pose in the engine.
The early control changes action `$09DA` from `$0212` to
`$0010` on 6548, then to `$0210` on 6549. Y is released 35
displays after that second B edge. Through 6582–6584, action is
`$0208`, attribute `$09E9` is `$62` and image `$09EF` moves
through `$1A,$23,$24`. This release does not test firing on
the kick request itself. No managed shot was executed on the
newer revision.
Use producer age for the controller comparison. Check the main
mask on each display even between DMA admissions. This encounter
is specific to X3. No whole-scene parity is inferred.

From `tools/parity`, keep the opening pair in
`XSHARP_TEST_KAISER_LIVE` and both new pairs under another
private directory in `XSHARP_TEST_KAISER_CONTROLS`. Use the
same USA ROM, CX4 and Linux BizHawk 2.11 build as the opening.

```sh
for route in timed lift
do
  python -B linux_x3_kaiser_release.py --base "$XSHARP_TEST_KAISER_CONTROLS" --route "$route" --capture \\
    --emulator "$EMUHAWK" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
done
python -B linux_x3_kaiser_exit.py --base "$XSHARP_TEST_KAISER_CONTROLS" --opening "$XSHARP_TEST_KAISER_LIVE"
```

Add `--write` to the last command to regenerate the report.
For each input variant both normal and paused runs start cold,
use Xvfb and muted audio and advance one frame at a time. Compare
7,751 RGBA images per run, including frame zero, every WRAM, VRAM,
CGRAM, OAM and APURAM hash, the input, compact state, device log
and the callbacks. Each VRAM snapshot is checked against its
whole-domain hash. The runs had {", ".join(str(i["x11BadMatch"]) for pair in warnings for i in pair)}
X11 BadMatch warnings respectively and zero Waterbox hash
mismatches. Keep every capture outside Git.

| Route | RGBA SHA-256 | Domain file SHA-256 |
| --- | --- | --- |
| Aligned | `{left[0].upper()}` | `{left[2]}` |
| Early | `{right[0].upper()}` | `{right[2]}` |
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    parser.add_argument("--opening", type=Path, required=True)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    result = proof(args.base,args.opening)
    report = render(*result)
    if args.write:
        DEST.write_text(report,encoding="utf-8")
    elif report != DEST.read_text(encoding="utf-8"):
        raise SystemExit("Kaiser exit report is stale")
    print("Verified both wall routes through the post-defeat message request")


if __name__ == "__main__":
    main()
