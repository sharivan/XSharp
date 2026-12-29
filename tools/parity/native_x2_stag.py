"""P04. Predict the scheduler returns in the X2 Stag Final Climb recording."""

import argparse
from collections import Counter
from copy import copy
import json
from pathlib import Path

from linux_movie_audit import require
import native_x2_field_seed as seed
from native_x2_stag_vents import reference, LAST

game, slope, moth, rx, reach = seed.game, seed.slope, seed.moth, seed.rx, seed.reach
BASE = moth.live.DEST
DEST = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/p04-stag-climb"
DETAIL = (216, 254, 763, 768, 1276, 1323, 1328, 2041, 2616)
WINDOW = frozenset(i+j for i in DETAIL for j in (-1, 0, 1))
PIPE_WINDOW = range(490, 511)
PIPE_SITES = frozenset((0x02CB2F, 0x02CB51, 0x02CB6E, 0x02CB81, 0x02CB89, 0x02CBA3,
                        0x02CBB6, 0x02CBBD, 0x02CBFA, 0x02CC07, 0x08D752, 0x02CC19))
SITES = frozenset((0xD42A, 0xD44A, 0xD44D, 0xD44F, 0xD47E, 0xD480, 0xD481, 0xD482,
                   0xD4C7, 0xD4EC, 0xD4EE, 0xD520, 0xD566, 0xD38B, 0xD38D, 0xD39B,
                   0xD3D1, 0xD3D3, 0x817A, 0x9905, 0x9F3E))


class StagTrace(reach.ReachingTrace):
    @staticmethod
    def final_cycle(op, mode, cycles):
        if (op, mode, cycles) in (("CMP", "d", 24), ("CMP", "m", 16)):
            # Direct byte read at $00:D38B with D=0, operand fetch at $00:8130.
            return 8, False
        return reach.ReachingTrace.final_cycle(op, mode, cycles)


class Climb(reach.Reaching):
    map_stage = 4

    def __init__(self, image, low, high, registers):
        super().__init__(image, low, high, registers)
        self.trace = StagTrace(self, None)
        self.health = []

    def service(self, pc, phase, offset, pad):
        self.extra_sites = SITES if phase.display in WINDOW else ()
        if phase.display in PIPE_WINDOW:
            self.extra_sites = PIPE_SITES
        return super().service(pc, phase, offset, pad)

    def _write(self, addr, value, bits):
        if addr & 65535 == 0x09FF and getattr(self, "display", 0) in (1275, 1276):
            require(bits == 8 and self._address(addr) == 0x7E09FF, "Unreviewed health store")
            self.health.append([self.display, self.trace[-1], self.byte(addr), value & 255])
        super()._write(addr, value, bits)


def restore(image, data):
    """Recover the pending operand read from the checked save, before any observed gameplay samples."""
    p, phase, pc_mar, debt, page = seed.restore(Climb, image, data, (0x8A00, 0xD800))
    require(pc_mar == (0x8102, 0x8101) and debt == 2 and (p.a, p.x, p.y, p.byte(0x1F18)) == (0x100, 255, 0, 3),
            "Unexpected wait-loop state")
    seed.verify_stack(page, ((0xED8, 0x10EBB8),))
    return p, phase, game.ready.BRANCH, 32-(8+4+debt)+94


def begin(image, root):
    row = reference()
    archive = slope.directory(root, row) / "recording.bk2"
    data = rx.read_verified_state(archive, row["movie_sha256"])
    return (*restore(image, data), slope.pads(archive, LAST))


def after(row):
    require(not row.edge and row.command, "Expected an idle wait")
    return game.ready.interrupt(row.end-game.hold.WINDOW+4*row.phase.odd)


def fork(p, previous):
    """Copy the inactive waiting context. Each trial owns its CPU registers and writable state."""
    require(p.pc == game.ready.IDLE and not p.calls and not p.scan and not previous.edge and
            p.s == 0x2FF and game.low_wram(p) == previous.low, "Wrong fork boundary")
    other = copy(p)
    for key, value in vars(p).items():
        if isinstance(value, (list, dict, set)) and key not in ("trace", "_instructions"):
            setattr(other, key, copy(value))
    other.trace = StagTrace(other, None)
    return other


def vent_fork(p, previous, controls, slot):
    """Leave one emitting pipe in the same queued state as a successful ignition."""
    require(previous.phase.display == 497 and slot in (0x0D98, 0x0E18) and
            p.word(slot+1) == 0x0202 and p.byte(slot+10) == 0x30 and not p.byte(slot+51) and
            p.word(slot+32) == 0xCDD8, "Different emitting pipe")
    other = fork(p, previous)
    other.put(slot+51, 2)
    other.put(slot+2, 0)
    write = other._write
    changes = []

    def follow(address, value, bits):
        a = address & 65535
        if a in (0x09DA, 0x09DB, 0x09FF, 0x0A43) and other._address(address) == 0x7E0000+a:
            n, old = value & 255, other.byte(address)
            if n != old and (a != 0x09FF or other.display == 499):
                changes.append([other.display, other.trace[-1], a, old, n])
        write(address, value, bits)

    other._write = follow
    terms = []
    end = 531 if slot == 0x0D98 else 501
    for row in game.advance(other, previous.phase.at(498), *after(previous), controls[497:end]):
        i, low = row.phase.display, row.low
        require(low[0x09FF] == (16 if slot == 0x0D98 and i >= 499 else 18) and not row.edge and
                low[0x0A43] == (590-i if i >= 530 else 0), "Unexpected descent control")
        if i <= 501 or i in (527, 529, 530, 531):
            terms.append([i, slope.word(low, 0x09DD), slope.word(low, 0x09E0), low[0x09FF],
                          low[0x09DA], low[0x09DB], low[0x09EB], low[0x0A43], low[slot+52],
                          row.pc, vector(row), row.end])
    return dict(slot=slot, changes=changes, states=terms)


def state_of(low, d):
    return [low[d], low[d+1], low[d+2], low[d+3], slope.word(low, d+5), slope.word(low, d+8),
            slope.word(low, d+32), low[d+39], low[d+51], low[d+52], low[d+59]]


def encounter(row):
    low = row.low
    return [row.phase.display, *[state_of(low, d) for d in (0x10D8, 0x0E58, 0x0ED8)],
            low[0x09FF], row.pc, vector(row)]


class FinalTrace(StagTrace):
    """Track weapon publication and the later pipe scan within the same dispatch."""

    def append(self, pc):
        p = self.p
        if p.display == 2055 and pc == 0xCEBD and not p.absent:
            require(not p.weapon and p.word(0x10D8+32) == 0xB68C, "Unexpected first flight shape")
            p.weapon = [self.elapsed, p.word(0x10D8+5), p.word(0x10D8+8)]
            if p.retain_shape:
                p.put(0x10D8+32, 0x88)
        if pc in (0x02B992, 0x08DAD4, 0x02BC85, 0x02B9AD, 0x02BC05) and p.d == 0x0E58:
            p.decisions.append([p.display, pc, p.word(p.d+32), p.byte(p.d+39), p.byte(p.d+59)])
        if pc == 0x02CBA3:
            p.decisions.append([p.display, pc, p.d, p.byte(p.d+51), p.byte(p.d+2)])
        if p.d == 0x0ED8 and pc == 0x02CB81:
            if p.variant == "stale" and p.display == 2055:
                require(p.byte(0x0E59) == 4 and not p.byte(0x0E93), "Expected a retiring actor")
                p.put(0x0E93, 1)
            p.checks.append([p.display, p.byte(0x0E58), p.word(0x0E78),
                             p.byte(0x0E93), p.word(0x0EE0), None, None])
        if p.d == 0x0ED8 and p.x == 0x0E58 and pc in (0x08D801, 0x08D805):
            if pc == 0x08D801:
                p.checks[-1][-2] = self.elapsed
            else:
                p.checks[-1][-1] = p.p & 1
        super().append(pc)


VARIANTS = ("original", "shape", "absent", "near", "edge", "stale")


def shot_fork(p, previous, controls, variant):
    """Follow the last Morgun and pipe together with identical controller input."""
    require(previous.phase.display == 2054 and variant in VARIANTS and
            p.word(0x10D8) == 0x201 and p.byte(0x10D8+10) == 3 and p.word(0x10D8+32) == 0xB688 and
            p.word(0x0E58) == 0x201 and p.byte(0x0E58+10) == 0x1F and p.word(0x0E58+32) == 0xC85F and
            p.word(0x0ED8) == 0x201 and p.byte(0x0ED8+10) == 0x30 and p.word(0x0ED8+32) == 0xCDD8,
            "Different weapon, Morgun or pipe")
    other = fork(p, previous)
    other.retain_shape = variant == "shape"
    other.weapon, other.decisions = [], []
    other.variant, other.checks = variant, []
    other.absent = variant in ("absent", "near", "edge")
    if other.absent:
        other.put(0x10D8, 0)

    if variant in ("near", "edge"):
        require(other.word(0x0EE0) == 295, "Different vent origin")
        other.put(0x0EE0, (292 if variant == "near" else 291) & 255)
    other.trace = FinalTrace(other, None)
    terms = []
    for row in game.advance(other, previous.phase.at(2055), *after(previous), controls[2054:2057]):
        terms.append(encounter(row))
    return dict(variant=variant, weapon=other.weapon, decisions=other.decisions, checks=other.checks, states=terms)


def early(p, previous, controls):
    """Use the same CPU and inputs with an earlier waiting vector for one service."""
    require(previous.phase.display == 214 and p.pc == game.ready.IDLE and not p.calls,
            "Wrong fork boundary")
    other = fork(p, previous)
    pc, offset = after(previous)
    require((pc, offset) == (game.ready.BRANCH, 134), "Different phase control")
    return list(game.advance(other, previous.phase.at(215), pc, 118, controls[214:217]))


def at(row, pc):
    """Instruction starts in usable clocks. Absolute timestamps in the schedule include refresh."""
    return [[game.elapsed(row.phase, t), a, x, y, flags, d, sp]
            for site, t, a, x, y, flags, d, _, sp in row.schedule if site == pc]


def vector(row):
    site, = at(row, moth.VECTOR)
    return site[0]


def player(row):
    low = row.low
    def value(a, size):
        return int.from_bytes(low[a:a+size], "little", signed=True)

    return [row.phase.display, low[0x09CB], low[0x09CE], value(0x09DC, 3), value(0x09DF, 3),
            value(0x09F2, 2), value(0x09F4, 2), *slope.positions(low)[2:], low[0x09EB], slope.word(low, 0x09D6)]


def alternatives(rows, control):
    result = []
    for i, trial in enumerate(control, 215):
        row = rows[i-1]
        require(row.phase == trial.phase, "Shifted first interruption")
        diff = [j for j, (a, b) in enumerate(zip(row.low, trial.low, strict=True)) if a != b]
        result.append([i, row.pc, vector(row), trial.pc, vector(trial), diff])
    return result


def clock(row, before):
    """Follow one interrupted task through the NMI and any unfinished submission."""
    command = before.command or row.command
    require(command and not (row.command and before.command), "Expected one command across the two fields")
    require(row.kind == "blocked" and not row.strobes and not at(row, 0xCEA4), "Incorrect service gate")
    changed = [a for a in range(0x09D0, 0x1E62) if before.low[a] != row.low[a]]
    return dict(display=row.phase.display, entry=vector(before), edge=list(before.edge), resume=row.pc,
                vector=vector(row), absolute=next(t for pc, t, *_ in row.schedule if pc == moth.VECTOR),
                changed=changed, slots=[*before.low[0x30:0x32], *row.low[0x30:0x32]], end=row.end,
                command=[command.display, command.count, command.parts, command.ticks, command.entry,
                         command.cost.page_reads, command.cost.command_reads])


def collect(p, initial, rows, trial, memory):
    require(len(rows) == LAST and len(memory) == LAST+1 and initial == memory[0], "Different initial state")
    totals, kinds, sites, transfers = (Counter() for _ in range(4))
    previous = initial
    repeats, edges, selectors = [], [], []
    for i, row in enumerate(rows, 1):
        low = row.low
        require(row.phase.display == i and low == memory[i], f"Different Stag low WRAM at {i}")
        visits = len(at(row, 0xCEA4))
        require(visits <= 1 and low[0x09CB] == (previous[0x09CB]+visits) & 255 and
                low[0x09CF] == (previous[0x09CF]+1) & 255 and not low[0x1F63] and
                (row.kind == "blocked") == bool(previous[0x09CE]), "Unexpected task or controller ownership")
        if not visits:
            repeats.append(clock(row, rows[i-2]))
        if row.edge:
            require(i < LAST and vector(rows[i]) == row.edge[3]+94,
                    "Different entry delay after interruption")
            edges.append([i, *row.edge, rows[i].pc])
        if previous[0x1F18] != low[0x1F18]:
            selectors.append([i, previous[0x1F18], low[0x1F18]])
        kinds[row.kind] += 1
        totals.update(cpu=row.service, dma=row.dma)
        sites.update(f"{pc:06X}" for pc, *_ in row.schedule)
        for kind, size, _ in row.strobes:
            transfers[kind] += 1
            totals["bytes"] += size
        c = row.command
        if c:
            totals.update(submissions=c.count, components=c.parts, ticks=c.ticks,
                          reads=c.cost.page_reads+c.cost.command_reads)
        previous = low
    require(not p.old_table and not p.old_count and not rows[-1].edge, "Unfinished last visit")
    first = [[i, f"{pc:06X}", *v] for i in (215, 216)
             for pc in (0xD42A, 0xD47E, 0xD480, 0xD481, 0xD482) for v in at(rows[i-1], pc)]
    return dict(origin=rows[0].phase.origin, first=[rows[0].pc, vector(rows[0])],
                bytes=len(memory)*slope.LOW, holds=repeats, edges=edges, selectors=selectors,
                health=p.health, controls=alternatives(rows, trial), carries=p.carries,
                players=[player(rows[i-1]) for i in (214, 215, 216, 217, 1275, 1276, LAST)], dispatch=first,
                totals=dict(totals), sites=dict(sites), transfers=dict(transfers), kinds=dict(kinds))


def historical():
    """Keep the archived motion comparison separate from the counterfactual CPU windows."""
    results = []
    for label, assisted in (("autonomous", False), ("cadence-diagnostic", True)):
        file = BASE.parent / ("stag-camera-request-fix-" + label + "-audit.json")
        doc = json.loads(file.read_bytes())
        require(doc["movie_sha256"] == reference()["movie_sha256"] and doc["input_results"] == LAST and
                doc["reference_cadence_assistance"] == assisted, "Different Stag comparator")
        joint = doc["metrics"]["joint"]
        results.append([joint["exact_input_results"], joint["first_difference"]])
        if not assisted:
            sample = doc["first_difference_observation"]
            results[-1].extend([[int(sample[name+"_"+metric]) for metric in ("x", "y", "vx", "vy")]
                                for name in ("original", "xsharp")])
    return results


def finish(data, rows, vents, weapons, contacts):
    expected = [encounter(row) for row in rows[2054:2057]]
    require(weapons[0]["states"] == expected, "Different unforked weapon path")
    data["historical"] = historical()
    data["descent"] = vents
    data["passage"] = weapons
    data["contacts"] = contacts
    data["resumed"] = []
    for row in rows:
        if row.kind == "retained":
            i = row.phase.display
            data["resumed"].append([i, row.pc, vector(row), rows[i-2].low[0x09CE], len(at(row, 0xCEA4)),
                                    rows[i-2].low[0x09CB], row.low[0x09CB]])
    for record in contacts[0]["states"]:
        i = record[0]
        row = rows[i-1]
        low = row.low
        require(record == [i, row.pc, vector(row), row.end, None, low[0x09CB], low[0x09CE], low[0x09DA],
                           low[0x09FF], low[0x0E59], low[0x10D9], low[0x1119], row.kind],
                "Different contact baseline")
    data["observed"] = []
    for i in (498, 499, 500, 501, 527, 529, 530, 531):
        low = rows[i-1].low
        data["observed"].append([i, slope.word(low, 0x09DD), slope.word(low, 0x09E0), low[0x09FF],
                                 low[0x09DA], low[0x09DB], low[0x09EB], low[0x0A43],
                                 low[0x0D98+52], low[0x0E18+52]])
    return data


def evidence(image, root):
    """Run with initial archive state and pad stream. Load observations after the last input."""
    import native_x2_stag_contact as contact

    p, phase, pc, offset, pads = begin(image, root)
    initial = game.low_wram(p)
    rows = []
    for row in game.advance(p, phase, pc, offset, pads):
        rows.append(row)
        if row.phase.display == 214:
            trial = early(p, row, pads)
        elif row.phase.display == 497:
            vents = [vent_fork(p, row, pads, slot) for slot in (0x0E18, 0x0D98)]
        elif row.phase.display == 2054:
            weapons = [shot_fork(p, row, pads, variant) for variant in VARIANTS]
            simultaneous = contact.contacts(p, row, pads)
    return finish(collect(p, initial, rows, trial, slope.frames(root, reference())), rows, vents, weapons,
                  simultaneous)


def verify_passage(plans):
    """Separate surviving tail, withdrawn publication and exact vertical equality."""
    require(tuple(p["variant"] for p in plans) == VARIANTS, "Missing final-pipe control")
    for plan in plans:
        name, states, checks = plan["variant"], plan["states"], plan["checks"]
        require([r[0] for r in states] == [2055, 2056, 2057] and all(r[-3] == 18 for r in states),
                "Unexpected passage")
        trigger = name in ("edge", "stale")
        absent = name in ("absent", "near", "edge")
        late = name == "shape"
        require(plan["weapon"] == ([] if absent else [29704, 2628, 331]), "Different weapon point")
        actual = [i for i, pc, *_ in plan["decisions"] if pc == 0x08DAD4]
        require(actual == ([] if absent else [2055+late]), "Unexpected weapon decision")
        ignitions = [entry for entry in plan["decisions"] if entry[1] == 0x02CBA3]
        require(ignitions == ([[2055, 0x02CBA3, 0x0ED8, 0, 2]] if trigger else []), "Unexpected fire queue")
        y = {"near": 292, "edge": 291}.get(name, 295)
        require(len(checks) == (1 if trigger else 3), "Missing gas visit")
        for j, entry in enumerate(checks):
            i, present, descriptor, published, vent_y, visit, carry = entry
            live = absent or (late and j == 0)
            test = absent or j <= late
            require((i, present, descriptor, published, vent_y) == (
                2055+j, int(test), 0xC85F if live else 0xC823, int(live or name == "stale"), y),
                "Unexpected state at the pipe")
            if test:
                # Gas center (2658,y), radii (19,12). The unreflected candidate
                # has a C85F tail or a C823 body when publication is withdrawn.
                cx, cy, rx, ry = (2659, 270, 5, 9) if live else (2640, 299, 7, 16)
                require(visit and carry == int(abs(cx-2658) <= rx+19 and abs(cy-y) <= ry+12),
                        "Unexpected geometry result")
            else:
                require(visit is carry is None, "Examined an empty earlier slot")
        for j, (_, weapon, target, pipe, *_) in enumerate(states):
            require(target[4:6] == [2648, 298] and pipe[4:6] == [2662, y], "Moved target or gas")
            require(pipe[6] == (0xCDDD if trigger and j else 0xCDD8) and
                    pipe[8:10] == ([2, (225, 90, 89)[j]] if trigger else [0, 225-j]), "Different pipe state")
            if absent:
                require(not weapon[0] and target[0:2] == [1, 2] and target[6:8] == [0xC85F, 1] and target[10] == 1,
                        "Unexpected survival")
            else:
                require(weapon[4:6] == [2628-8*j, 331] and weapon[6] == (0xB688 if late and j == 0 else 0xB68C)
                        and target[1] == (2 if j < late else 4 if j == late else 0), "Different retirement")
    original, changed = plans[:2]
    require(original["checks"][0][-2] == 161444 and changed["checks"][0][-2] == 157166 and
            changed["checks"][1][-2] == 157056, "Different time of candidate comparison")


def verify_descent(data):
    upper, lower = data["descent"]
    require(data["observed"][:3] == [
        [498, 2737, 876, 18, 8, 2, 2, 0, 83, 114], [499, 2737, 882, 18, 8, 2, 1, 0, 82, 113],
        [500, 2737, 888, 18, 8, 2, 4, 0, 81, 112],
    ] and all(r[3] == 18 and not r[7] for r in data["observed"]), "Different native descent")
    require([upper["slot"], lower["slot"]] == [0x0E18, 0x0D98] and
            [r[:8] for r in upper["states"]] == [r[:8] for r in data["observed"][:4]] and
            upper["changes"] == [[499, 0xD4C7, 0x09FF, 18, 146], [499, 0xD520, 0x09FF, 146, 18]],
            "Different upper control")
    require(lower["changes"][:5] == [
        [499, 0x08D9E9, 0x09FF, 18, 16], [499, 0x08D9FF, 0x09FF, 16, 144],
        [499, 0x00D566, 0x09FF, 144, 16], [500, 0x08C664, 0x09DA, 8, 14], [500, 0x08C666, 0x09DB, 2, 0]
    ] and [r for r in lower["changes"] if r[2] == 0x0A43] == [
        [530, 0x089A2D, 0x0A43, 0, 60], [531, 0x0895EF, 0x0A43, 60, 59]
    ], "Different damage order")
    require([r[:9] for r in lower["states"]] == [
        [498, 2737, 876, 18, 8, 2, 2, 0, 90], [499, 2737, 882, 16, 8, 2, 1, 0, 89],
        [500, 2737, 882, 16, 14, 2, 4, 0, 88], [501, 2737, 880, 16, 14, 2, 3, 0, 87],
        [527, 2745, 911, 16, 14, 2, 2, 0, 61], [529, 2745, 911, 16, 14, 2, 4, 0, 59],
        [530, 2745, 911, 16, 0, 0, 4, 60, 58], [531, 2745, 911, 16, 0, 2, 80, 59, 57]
    ], "Different damage control")


def verify_boundary(data):
    first, following = data["holds"][:2]
    require(data["origin"] == 13124215884 and data["first"] == [0x8103, 112] and
            first == dict(display=216, entry=134, edge=[0xD480, 8, 16, 24], resume=0xD481, vector=118,
                          absolute=13201049694, changed=[], slots=[3, 0, 2, 1], end=13402,
                          command=[216, 2, 9, 2363, 6634, 13, 33]) and
            following["slots"] == [2, 1, 2, 1], "Different first hold or delayed post")
    require(data["historical"] == historical() and data["historical"][1] == [LAST, None] and
            data["historical"][0] == [215, 216, data["players"][2][3:7], data["players"][3][3:7]],
            "Changed historical comparator")
    require(data["players"][1:4] == [
        [215, 169, 255, 697341, 310562, -885, 1107, 2560, 1117, 4, 6892],
        [216, 169, 0, 697341, 310562, -885, 1107, 2560, 1117, 4, 6892],
        [217, 170, 0, 696456, 309519, -885, 1043, 2560, 1113, 3, 20540],
    ], "Unexpected first player transition")
    require(data["dispatch"][3] == [215, "00D47E", 346864, 24, 0x09D8, 16, 4, 0, 0x0132] and
            data["dispatch"][-3:] == [
                [216, "00D480", 8, 24, 0x09D8, 16, 4, 0, 0x0132],
                [216, "00D481", 5454, 48, 0x09D8, 16, 4, 0, 0x0132],
                [216, "00D482", 5468, 48, 0x09D8, 16, 4, 0, 0x0132],
            ], "Different instruction across the interrupt")
    require(data["controls"] == [
        [215, 0x8103, 134, 0x8103, 118, [0x14]], [216, 0xD481, 118, 0xD482, 116, [0x130]],
        [217, 0x8100, 116, 0x8103, 132, [0x2FD]],
    ], "Changed phase control")
    require(data["health"] == [
        [1275, 0xD4C7, 18, 146], [1276, 0xD520, 146, 18], [1276, 0xD566, 18, 18]
    ] and [(h["display"], h["changed"]) for h in data["holds"] if h["changed"]] == [(1276, [0x09FF])],
            "Different HUD acknowledgement")
    for hold in data["holds"]:
        require((hold["display"] == 254) == (hold["slots"] == [2, 1, 2, 1]), "Different scheduler task")
        start = moth.vblank_phase(1, data["origin"])
        ph = start.at(hold["display"])
        require(hold["absolute"] == reach.cx.stamp(ph, hold["vector"]), "Different handler entry time")
        d, count, parts, ticks, offset, page, work = hold["command"]
        cost = reach.timing(start.at(d), offset, ticks)
        require((page, work) == (cost.page_reads, cost.command_reads), "Different status polls")


def verify(data):
    import native_x2_stag_contact as contact

    verify_boundary(data)
    verify_descent(data)
    verify_passage(data["passage"])
    contact.verify(data["contacts"])
    holds = data["holds"]
    require(tuple(h["display"] for h in holds) == DETAIL and data["bytes"] == (LAST+1)*slope.LOW and
            data["selectors"] == [[3211, 3, 4]], "Different holds or actor set")
    admitted = LAST-len(DETAIL)
    sites = data["sites"]
    require(data["totals"] == dict(bytes=3466960, components=63972, cpu=31425858, dma=28031958,
                                   reads=214185, submissions=9236, ticks=11615754) and
            data["transfers"] == dict(full=872, general=2253, oam=3478, partial=440, tiles=4542) and
            data["players"][-1] == [3487, 104, 0, 774929, 106307, 0, 0, 2816, 287, 3, 52999],
            "Changed full-route counters")
    require(all(sites[a] == LAST for a in ("7E2000", "7E2042")) and
            all(sites[a] == admitted for a in ("008105", "00CEA4", "00CEA8", "00CF49", "00D25A", "00D36D",
                                               "7E2680", "00D2AA", "00812B")) and
            data["transfers"]["oam"] == admitted and sites["02CBFA"] == 21 and sites["02CB81"] == 42,
            "Different handler or actor visits")
    edges = {i: [site, start, point, end, resume] for i, site, start, point, end, resume in data["edges"]}
    require(len(edges) == len(data["edges"]) == len(holds)+len(data["resumed"]) and
            data["kinds"] == {"poll": LAST-len(edges), "blocked": len(holds), "retained": len(data["resumed"])},
            "Changed interruption count")
    require(data["resumed"][:3] == [[244, 0x8132, 116, 0, 1, 196, 197],
                                    [2358, 0x8130, 114, 0, 1, 255, 0], [2367, 0x8134, 114, 0, 1, 8, 9]],
            "Wrong task continuation")
    require([r[0] for r in data["resumed"][3:]] == [3212, *range(3215, 3229), *range(3236, 3247)],
            "Changed load-set return schedule")
    for i, pc, delay, post, visits, before, after_logic in data["resumed"]:
        require([delay-94, pc] == edges[i-1][-2:] and (post, visits, after_logic) == (0, 1, (before+1) & 255),
                "Incorrect retained admission")
    phase = moth.vblank_phase(1, data["origin"])
    for h in holds:
        i = h["display"]
        require(h["edge"]+[h["resume"]] == edges[i-1] and h["edge"][-1]+94 == h["vector"],
                "Incorrect blocked return")
        if h["resume"] == 0xD2AA:
            d, _, _, ticks, at_command, _, _ = h["command"]
            ph = phase.at(d)
            end = at_command+reach.timing(ph, at_command, ticks).intrinsic
            require(d == i-1 and h["edge"] == list(game.masked_rtl(end, game.hold.WINDOW-4*ph.odd)),
                    "Incorrect masked return")
    require(data["edges"][:12] == [
        [215, 0xD480, 8, 16, 24, 0xD481], [243, 0x8130, 6, 14, 22, 0x8132],
        [253, 0x817A, -20, 10, 18, 0x817C], [762, 0xD38B, 0, 16, 24, 0xD38D],
        [767, 0xD3D1, -10, 6, 14, 0xD3D3], [1275, 0xD4EC, 12, 20, 28, 0xD4EE],
        [1322, 0xD44A, 0, 30, 38, 0xD44D], [1327, 0x9905, -22, 16, 24, 0x9F3E],
        [2040, 0x7E26D4, 1470, 1506, 1514, 0xD2AA], [2357, 0x812E, -10, 12, 20, 0x8130],
        [2366, 0x8132, 4, 12, 20, 0x8134], [2615, 0x7E26D4, 2754, 2790, 2798, 0xD2AA],
    ], "Different polling points")
    require(data["carries"] == [[216, 2, 0, 2], [763, 1, 3, 4], [768, 4, 0, 4],
                                 [1276, 0, 3, 3], [1323, 3, 1, 4]], "Different split submission")


def render(data):
    verify(data)
    totals = data["totals"]
    table = "\n".join(
        f"| {h['display']} | {h['entry']} | ${h['edge'][0]:06X} | {h['edge'][1]:+} | {h['edge'][2]:+} | "
        f"${h['resume']:04X} | {h['vector']} | {h['command'][0]} | {h['command'][3]} |"
        for h in data["holds"])
    return f"""# P04 and B61 · Stag Final Climb from the suspended wait loop

At display **216** the program resumes an unfinished submission.
The player keeps the coordinates from 215. The [archived XSharp
comparison](../stag-camera-request-fix-autonomous-audit.json) is
already at the coordinates and velocities of 217. The first hold
begins inside the packing loop, before the CX4 command is issued.

## Start with the saved CPU and controller log

The [predictor](../../../tools/parity/native_x2_stag.py) consumes
the [pinned recording](../stag-final-climb-source.json) and USA X2
revision. It takes initial CPU and WRAM state from the archive,
rebuilds stage 04's active map and checks the active extents against
the save. The saved PC is $8102 with the bus at $8101. The Waterbox
CPU thread has the second read half active at stack offset $ED8,
returning to module offset $10EBB8. CPU debt two and the coprocessor
phase agree. Fourteen clocks of the 32-clock absolute load have
elapsed. The next line-225 origin is **{data['origin']}** and the
branch at $8103 is the first saved return PC. The vector starts
18 + 94 = 112 clocks after that origin.

The complete run uses the remaining 3,487 controller states. No
later low WRAM, player position, interrupt PC or wait count drives
the run. Compare the final predictions to all **{data['bytes']:,}
low-WRAM bytes** across 3,488 samples, including the initial state.
Every byte agrees. The [receipt](p04-stag-climb.json) counts
{data['sites']['00CEA4']:,} player calls, {totals['submissions']:,}
submissions, {totals['components']:,} components, {totals['ticks']:,}
CX4 ticks and {totals['reads']:,} status reads. The transfer sizes
total {totals['bytes']:,} bytes. The comparison measures low WRAM.
The instruction times and intervening stores below are predictions.

## First loss of a player call

Player coordinates and speed are in 1/256 pixel units. Positive
vertical velocity points upward. Camera coordinates are in pixels.

| Display | Logic | $09CE | X | Y | VX | VY | Camera | Image timer | $09D6 |
|---:|---:|---:|---:|---:|---:|---:|---|---:|---:|
| 215 | 169 | 255 | 697341 | 310562 | −885 | 1107 | 2560, 1117 | 4 | 6892 |
| 216 | 169 | 0 | 697341 | 310562 | −885 | 1107 | 2560, 1117 | 4 | 6892 |
| 217 | 170 | 0 | 696456 | 309519 | −885 | 1043 | 2560, 1113 | 3 | 20540 |

The second STA $14 at $00:D47E starts at usable clock 346864 on
215. X is $09D8, Y is $0010, A is 24, P is $04 and S is $0132.
The store completes eight clocks into 216. ASL at $00:D480 tests
interrupts at +16. Its final cycle becomes an eight-clock read,
leaving A at 48 on completion at +24. The vector starts at +118.
The program resumes at $00:D481 at +5454 and enters $7E:2680 at
+6634. Two submissions and nine components cost 2,363 CX4 ticks.
The status loops read 13 and 33 times. The task reaches its wait
at +13402. The next player visit is on 217.

One control holds the same PC at the preceding interrupt but moves
the vector on 215 from +134 to +118. The next saved PC becomes
$D482 with vector +116. Both runs miss the same player call. The
only differing low bytes on 215, 216 and 217 are $0014, $0130 and
$02FD respectively. Matching position alone cannot distinguish
the two phases. The older [assisted diagnostic](../stag-camera-request-fix-cadence-diagnostic-audit.json)
matches all 3,487 motion results with reference cadence.

## All nine holds

The entry column gives the previous vector offset. Start and test
are relative to the next line-225 boundary, in usable clocks. The
saved PC is in bank zero. Command means the display of $7E:2680.

| Display | Entry | Interrupted PC | Start | Test | Saved PC | Vector | Command | CX4 ticks |
|---:|---:|---|---:|---:|---|---:|---:|---:|
{table}

* On 254 the command already finished. The scheduler resumes at
  $817C. On 2041 and 2616 the command ran with NMI masked. The
  restored mask and RTL permit entry after +1514 and +2798.
* On 216, 763, 768, 1276 and 1323 the task needs its earlier
  submission state. The numbers packed before and after the
  interruption are 2+0, 1+3, 4+0, 0+3 and 3+1.
* The only change in $09D0–1E61 on a hold occurs on 1276. A store
  at $D4C7 on 1275 changed $09FF from $12 to $92. The HUD store
  at $D520 on 1276 clears the high bit. $D566 writes $12 again.
  Both samples have 18 HP.
* Displays 244, 2358 and 2367 interrupt the task scan. On 3211
  $1F18 changes from 3 to 4. The load then accounts for 26 further
  returns on 3212, 3215–3228 and 3236–3246. All 29 resumptions
  reach $CEA4 once. An interrupted worker does not imply a repeated
  logic count.

## The first health difference is a separate question

The December 27 movie metrics at 999a448e first differ in health
on 499 and invincibility on 527. Native HP stays at 18 throughout
this recording. The [earlier pipe study](p04-stag-vents.md) tested
each moment independently. Here the control starts at the end of
497, changes only +$33 to 2 and +$02 to zero on **one** nearby
emitter and follows the same input without supplying later player
positions. The controls are hypothetical.

| Display | Native Y and HP | Armed $0D98 Y and HP | $09DA | $0A43 |
|---:|---|---|---:|---:|
| 498 | 876, 18 | 876, 18 | $08 | 0 |
| 499 | 882, 18 | 882, 16 | $08 | 0 |
| 500 | 888, 18 | 882, 16 | $0E | 0 |
| 527 | 911, 18 | 911, 16 | $0E | 0 |
| 530 | 911, 18 | 911, 16 | $00 | 60 |
| 531 | 911, 18 | 911, 16 | $00 | 59 |

The last two columns refer to the armed control. At 499 $08:D9E9
subtracts two, $08:D9FF sets bit seven and $00:D566 acknowledges
the result. $08:C664 sets the hurt action on 500. $08:9A2D sets
invincibility on 530. Arming $0E18 separately preserves HP and
the original player positions through 501. The first control
reproduces the onset of the HP difference, but misses the historical
timer difference by three displays. The engine's damaging object
remains unidentified.

## Marker 76 between live gas scans

The weapon and actor tests on 2055 use the same uninterrupted
visit. The [earlier isolated check](p04-stag-actors.md) records
the historical fixed rectangle at 999a448e. The newer XSharp
revision ec8ed7b1 selects a body from the incoming marker.

1. The lower pipe at $0E18, marker 78, tests the tail $C85F in
   $0E58 with publication 1. Carry is clear at $08:D805.
2. The Morgun at $0E58, marker 76, still holds $C85F at $02:B986.
   The incoming marker is $43. By $02:B989 the body is $C823 and
   publication is zero. This remains true after movement at
   $02:B98E. Its origin is (2648 + 16/256, 298 + 200/256).
3. X at (2653,344) misses this body. $02:B992 starts the weapon
   check. ID $03 at $10D8 stays at (2628,331) but its descriptor
   advanced to $B68C. It wins for damage eight. The second shot,
   ID $06 at $1118, has moved from (2622,333) to (2616,333).
4. The upper pipe at $0ED8, marker 77, overlaps the body with
   carry set. Publication is zero so gas continues. The earlier
   actor slot is already empty at this comparison on 2056. This
   explains why the prior-sample control previously found a
   candidate one display later.

Retaining only $B688 at the weapon-to-actor boundary leaves the
Morgun alive through 2055. The same shot moves left eight and
kills it on 2056. Without that shot the published tail survives
through 2057. Its center (2659,270) and the gas center (2658,295)
differ by 25 vertically for combined radius 21. Raising the pipe
three pixels still misses. Raising it four queues ignition. A
separate control restoring +$3B to 1 on the retiring body just
before the later scan also queues ignition. Both controls enter
the 90-count burn on 2056. Neither ignition occurs here in the
recording.

## Simultaneous contact controls

The [slot-order probe](../../../tools/parity/native_x2_stag_contact.py)
uses the two active weapons. On a separate fork move the second
weapon before its update to (2646,299). It reaches (2640,299)
on the body. Change the player's starting Y by −14. All three
slots remain active at the start of their normal updates.

| Test after weapon motion | Scanned shots | Winner | Response address | Damage |
|---|---|---|---|---:|
| Both eligible | $10D8 | $03 | $06:F4CB | 8 |
| First +$30 set | $1118 | $06 | $06:F4CE | 5 |
| Swap the two records | $10D8 | $06 | $06:F4CE | 5 |
| First still $B688 | $10D8 then $1118 | $06 | $06:F4CE | 5 |

Before the weapon scan, the player's $A153 and body $C823
rectangles separate by 13 and 30 in integer centers. Both are
equal to the sums of the radii. $08:D963 accepts the corner.
HP is already $91 at $02:B992. X finishes 2055 at 17 HP in
action $08 and starts the hurt action $0E on 2056. The same
order holds with the original second shot left at its recorded
position. The two extra controls below separate each axis.

| X and Y after movement | CPU | Entity.CheckTouching | Closed sides at floored origins |
|---|---|---|---|
| 2653, 331 | Miss | Miss | Miss |
| 2653, 330 | Hit | Miss | Hit |
| 2654, 330 | Miss | Miss | Miss |
| 2652, 329 | Hit | Hit | Hit |

The [compiled comparison](../../../tools/parity/test_x2_stag_contact.py)
supplies the same player and actor rectangles to the generic
Entity methods. These compare individual parts after flooring
their origins. Testing closed sides on both boxes admits the
corner. At ec8ed7b1 Morgun enables touching after its initial
visits. The control isolates rectangle eligibility. It does
not run the engine's complete spatial query or damage callbacks.

The last weapon variant also crosses a timing boundary. On
2055 the store at $00:812B starts 30 clocks before line 225 and
finishes two clocks after it. The boundary sample still reads
$09CE = $FF. The next instruction sees zero. The vector on 2056
starts at +126 with return $8130 and reaches the player once.
A rule based solely on the sampled latch would add a false hold
in this synthetic branch.

## Reproduce

Run `python -m unittest test_x2_stag test_x2_stag_contact` in
`tools/parity`. Set `XSHARP_TEST_SCENE_DIR` and
`XSHARP_TEST_ROM_X2` for the private replay. Set
`XSHARP_TEST_CLOCK_BUILD` for the compiled comparison.
`python native_x2_stag.py` checks the public files. The
`--private` option accepts the recording root. Visible layers,
the full XSharp actor pass and the missing autonomous hold in the
historical build require separate checks.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--private", type=Path, help="Root of the pinned scene recordings")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    receipt, report = DEST.with_suffix(".json"), DEST.with_suffix(".md")
    data = evidence(moth.asm.load_game("X2"), args.private) if args.private else json.loads(receipt.read_bytes())
    page = render(data)
    if args.write:
        if args.private:
            receipt.write_text(json.dumps(data, indent=2, sort_keys=True)+"\n", encoding="utf-8")
        report.write_text(page, encoding="utf-8")
    else:
        require(json.loads(receipt.read_bytes()) == data, "Different Stag predictions")
        require(report.read_text(encoding="utf-8") == page, "Stale Stag report")
    print(f"Checked {data['bytes']:,} low-WRAM bytes and {len(data['holds'])} holds.")


if __name__ == "__main__":
    main()
