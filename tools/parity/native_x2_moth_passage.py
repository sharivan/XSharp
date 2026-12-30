"""P04. Follow the ten breakable cells and compare an unrecorded interval with the next Moth save."""

import argparse
from collections import Counter
from copy import copy
import json
from pathlib import Path

from linux_movie_audit import require
import native_x2_moth_reaching as reach
from native_probe import Probe
from native_x3_poll_clock import NTSC

game, slope = reach.game, reach.slope
DEST = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/p04-moth-passage"
FIRST, LAST = 233, 425
CELLS = tuple(0x7E5D2C + j*32 + k for j in range(5) for k in (0, 2))
FRAGMENTS = range(0x1818, 0x1D18, 32)
SPAWN = (0x02D281, 0x02D28A)
FLIGHT = (0x01F0C5, 0x01F0D2)
MOTION = frozenset((0x01F0F1, 0x01F0FB, 0x01F108, 0x01F11B, 0x01F11F, 0x01F123, 0x01F134, 0x01F138))
WATCH = MOTION | frozenset((0x02D218, 0x02D220, 0x02D233, 0x02D245, 0x02D272, 0x02D299, 0x02D25A, 0x02D25E,
                   0x08DB02, 0x08CB42, 0x08CBF9, 0x01F06F, 0x01F0EA))


def advance_rng(value):
    """The word update in $08:CB42. The returned low byte selects the parameter and velocity."""
    high = (value*3 >> 8) & 255
    return high << 8 | (high+value) & 255


def record(p, previous, pc, display):
    """Capture individual admissions, allocator pressure and random calls, excluding all transfer contents."""
    d = p.d
    if pc == 0x08CB42:
        fields = (previous, p.word(0x09D6))
    elif pc == 0x08DB02:
        if p.byte(d+10) != 0x64:
            return
        fields = (p.y, p.x, p.a & 255, p.byte(p.x+10), p.byte(d+40), p.byte(0x06F3A4+p.y))
    elif pc in (0x02D218, 0x02D220, 0x02D233):
        fields = (p.word(d+5), p.word(d+8), p.byte(d+39), p.byte(d+1), p.byte(d+11), p.byte(d+40))
    elif pc == 0x08CBF9:
        fields = (p.x+0x7E2800, p.word(0), p.word(2))
    elif pc == 0x02D272:
        empty = [a for a in FRAGMENTS if not p.word(a)]
        fields = (p.x, p.y, int(bool(p.p & 2)), len(empty), empty[0] if empty else None)
    elif pc in (0x01F06F, 0x01F0EA):
        if p.byte(d+10) != 0x37:
            return
        fields = (p.byte(d+11), p.word(d+5), p.word(d+8), p.word(d+26), p.word(d+28), p.word(d+12))
    elif pc in MOTION:
        if p.byte(d+10) != 0x37:
            return
        fields = (p.word(d+5), p.word(d+8), p.byte(d+4), p.byte(d+7), p.word(d+26), p.word(d+28),
                  p.word(d+12), p.byte(d+16), p.byte(d+11))
    elif pc == 0x02D299:
        fields = (p.x, p.a & 255)
    else:
        fields = (p.word(d+5), p.word(d+8), p.byte(d+39), p.word(0xA6))
    p.events.append((display, pc, d, *fields))


class Trace(reach.ReachingTrace):
    def append(self, pc):
        if pc in WATCH and FIRST <= self.p.display <= LAST:
            display = self.p.display + int(self.edge is not None and self.elapsed >= self.edge)
            record(self.p, self[-1] if self else None, pc, display)
        super().append(pc)


class Approach(reach.Reaching):
    def __init__(self, image, low, high, registers):
        super().__init__(image, low, high, registers)
        self.events = []
        self.writers = []
        self.trace = Trace(self, None)

    def _write(self, addr, value, bits):
        if 0x7E5D2C <= addr <= 0x7E5DAE and addr in CELLS:
            require(bits == 16 and self.trace[-1] == 0x08CBF9 and
                    value & 65535 == (self.word(addr)+1) & 65535, "Unexpected foreground write")
            self.writers.append([self.display, self.trace[-1], addr])
        super()._write(addr, value, bits)


def duration(start, inputs, current):
    """Count the actual NTSC fields, including the alternating four-clock short line."""
    origin = start.at(start.display+inputs).origin
    gap = (current.origin-origin+(NTSC-2)//2)//(NTSC-2)
    target = start.at(start.display+inputs+gap)
    require(gap >= 0 and (target.origin, target.odd) == (current.origin, current.odd),
            "Archive clocks do not share a V225 boundary")
    return gap


def after(row):
    edge = game.hold.WINDOW-4*row.phase.odd
    require(not row.edge, "Expected a completed task")
    return game.ready.interrupt(row.end-edge)


def continuation(p, initial, rows, goal, expected, observed):
    """The 93 zeroes are a hypothesis. Only the 967 original inputs and their states were recorded."""
    require(len(observed) == reach.LAST+1 and initial == observed[0], "Unexpected approach start")
    for i, row in enumerate(rows[:reach.LAST], 1):
        require(row.phase.display == i and row.low == observed[i], f"Approach differs at {i}")
    reference = game.low_wram(goal)
    probe = rows[reach.LAST:]
    previous = rows[reach.LAST-1]
    first = previous.phase.at(reach.LAST+1)
    target = probe[-1]
    near = [previous, *probe[-2:]]
    for a, b in zip([previous, *probe[:-1]], probe, strict=True):
        require(slope.word(b.low, 0x09D6) == advance_rng(slope.word(a.low, 0x09D6)) and
                all(b.low[k] == (a.low[k]+1) & 255 for k in (0x09CB, 0x09CC, 0x09CF)),
                "Irregular waiting clock")
    points = [[r.phase.display, sum(a != b for a, b in zip(r.low, reference, strict=True)),
               r.low[0x9CB], r.low[0x09CF], slope.word(r.low, 0x09D6), *after(r)] for r in near]
    matches = [row.phase.display for row in probe if row.low == reference]
    require(all(p.byte(a) == goal.byte(a) for a in CELLS), "Changed foreground did not persist")
    high = sum(p.byte(a) != goal.byte(a) for a in range(0x7E2800, 0x7E9C00))
    site = Counter(pc for row in probe for pc, *_ in row.schedule)
    # The task returns to the idle loop before the final wait. Compare
    # waiting registers after the repeated load of the empty post.
    require(not p.byte(0x09CE) and p.pc == game.ready.IDLE and not p.calls, "Not at idle after continuation")
    waiting = [p.a & 0xFF00, p.x, p.y, p.p & 0x7D | 2, p.d, p.db, p.s]
    required = list(game.ready.state(goal, 0, 0)[2:])
    registers = [k for k, a, b in zip(game.ready.REGS, waiting, required, strict=True) if a != b]
    source = [i for i, (a, b) in enumerate(zip(target.low, reference, strict=True)) if a != b]
    return dict(approach=rows[0].phase.origin, lowBytes=len(observed)*slope.LOW,
                start=first.origin, candidate=target.phase.at(target.phase.display+1).origin,
                registers=registers, lowDifferences=source,
                steps=len(probe), matches=matches, controls=points, expected=list(expected),
                waits=sum(r.kind == "poll" for r in probe), players=site[0xCEA4],
                transfers=sum(len(r.strobes) for r in probe), foregroundDifferences=high)


SLOT = 0x18F8
END_FORK = 290


def clear_limit(p, previous, controls):
    """Clear the stale word in an unoccupied type 1 slot and repeat the same eight inputs."""
    require(previous.phase.display == 282 and not p.word(SLOT) and p.word(SLOT+12) == 792 and
            p.pc == game.ready.IDLE and not p.calls, "Different pre-allocation state")
    other = copy(p)
    for key, value in vars(p).items():
        if isinstance(value, (list, dict)) and key not in ("trace", "_instructions"):
            setattr(other, key, copy(value))
    other.trace = Trace(other, None)
    other.put(SLOT+12, 0, 2)
    pc, offset = after(previous)
    return list(game.advance(other, previous.phase.at(283), pc, offset, controls[282:END_FORK]))


def slot(row):
    """Use only occupancy, number, selector and kinematics for a single physical slot."""
    s = row.low
    def value(off):
        return slope.word(s, SLOT+off)

    return [row.phase.display, value(0), s[SLOT+10], s[SLOT+11], value(12),
            value(5), s[SLOT+4], value(8), s[SLOT+7], value(28)]


def reused(rows, fork):
    """First distinguish the inherited value, then the resulting movement and slot lifetime."""
    first, ticks = {}, []
    original = rows[282:END_FORK]
    for row, test in zip(original, fork, strict=True):
        require(row.phase == test.phase, "Shifted comparison")
        d = [a for a, (u, v) in enumerate(zip(row.low, test.low, strict=True)) if u != v]
        ticks.append([row.phase.display, len(d), row.pc, test.pc, row.end, test.end])
        if not first and set(d)-{SLOT+12, SLOT+13}:
            first = dict(display=row.phase.display, changed=d)
    return dict(first=first, timing=ticks, previous=[slot(rows[i-1]) for i in (233, 235, 256, 271, 282)],
                original=[slot(r) for r in original], cleared=[slot(r) for r in fork])


CONTACT = 82


def resume(p, previous, pads):
    """Continue directly from the candidate wait, using the next recording's physical inputs."""
    pc, offset = after(previous)
    phase = previous.phase.at(previous.phase.display+1)
    return list(game.advance(p, phase, pc, offset, pads[:CONTACT]))


def contact(rows, memory):
    """Compare the player and controller handoff against the independent recording."""
    require(len(rows) == CONTACT, "Truncated continuation")
    mismatches = []
    handoff = []
    for i, row in enumerate(rows, 1):
        diff = sum(a != b for a, b in zip(row.low, memory[i], strict=True))
        if diff:
            mismatches.append([i, diff])
        if i in (1, 80, 81, 82):
            low = row.low
            handoff.append([i, row.pc, row.schedule[0][1]-row.phase.origin, row.end,
                            low[0x1F63], low[0x09DA], low[0x09DB], low[0x0D1B]])
    return dict(start=rows[0].phase.origin, samples=len(rows), differences=mismatches, handoff=handoff)


def execute(image, root):
    p, start, pc, offset, controls = slope.begin(image, root, slope.REACH, task=Approach)
    goal, current, next_pc, delay, capsule = slope.begin(image, root, slope.CAPSULE, task=reach.Reaching)
    require(len(controls) == reach.LAST and sorted(goal.closed) == list(CELLS), "Different archives")
    count = duration(start, len(controls), current)
    require(count == 93, "Different inter-recording duration")
    initial = game.low_wram(p)
    rows = []
    for row in game.advance(p, start, pc, offset, (*controls, *([0]*count))):
        rows.append(row)
        if row.phase.display == 282:
            fork = clear_limit(p, row, controls)
    observed = slope.frames(root, slope.references()[slope.REACH])
    gap = continuation(p, initial, rows, goal, (next_pc, delay), observed)
    joined = resume(p, rows[-1], capsule)
    gap["contact"] = contact(joined, slope.frames(root, slope.references()[slope.CAPSULE]))
    return gap, reused(rows, fork), p.events, p.writers


def signed(value):
    return value-65536 if value & 32768 else value


def position(integer, fraction):
    return (integer << 8) | fraction


def profile(events, writers):
    """Match admissions to actual pool entries, random draws, map stores and flight visits."""
    parents, children = {}, {}
    calls, sequence = [], []
    elapsed, seen = Counter(), Counter()
    clamps = []
    act = None
    changed = []
    for display, pc, d, *v in events:
        if pc == 0x08CB42:
            caller, seed = v
            if calls:
                require(seed == advance_rng(calls[-1][1]), f"Broken RNG sequence at {display}")
            calls.append((caller, seed))
        elif pc == 0x02D218:
            x, y, hp, latch, base, row = v
            if d not in parents:
                require(not latch and base == 0x1E, "Unexpected breakable placement")
                parents[d] = dict(slot=d, x=x, y=y, start=display, hp=hp, visits=0,
                                  free=[], children=[], queue=[])
            actor = parents[d]
            require((x, y) == (actor["x"], actor["y"]), "Breakable moved")
            actor["visits"] += 1
        elif pc == 0x02D220:
            require("init" not in parents[d] and v[3] == 1, "Reinitialized breakable")
            parents[d]["init"] = display
        elif pc == 0x02D233:
            require(v[2:] == [2, 1, 0x1E, 0x19], "Uninitialized receiver")
            seen[d] += 1
        elif pc == 0x08DB02:
            require("hit" not in parents[d], "Repeated hit")
            parents[d].update(hit=display, attack=v)
        elif pc == 0x02D245:
            require(act is None and v[2] == 0x80 and "hit" in parents[d], "Unexpected lethal return")
            act = parents[d]
            act.update(breakAt=display)
        elif pc == 0x02D272:
            x, y, z, empty, available = v
            require(act is parents[d] and y == 3-len(act["free"]) and z == int(empty > 0) and
                    (not z or x == available), "Lowest-free allocator or early exit")
            act["free"].append(empty)
            target = available
        elif pc == 0x02D299:
            slot, key = v
            require(act is parents[d] and slot == target and slot not in children and
                    tuple(pc for pc, seed in calls[-2:]) == SPAWN, "Unexpected allocation or draw order")
            child = dict(slot=slot, spawn=display, select=len(calls)-1, key=key, scans=0, requests=0)
            act["children"].append(child)
            children[slot] = child, act
        elif pc == 0x08CBF9:
            address, x, y = v
            if address in CELLS:
                require(act is not None and (x, y) == (act["x"], act["y"]), "Wrong changed cell")
                act.update(store=display, address=address)
                changed.append([display, pc, address])
                sequence.append(act)
        elif pc in (0x02D25A, 0x02D25E):
            require(act is parents[d] and "address" in act, "Refresh before replacement")
            act["queue"].append(v[3])
            if pc == 0x02D25E:
                act = None
        elif pc == 0x01F06F:
            child, parent = children[d]
            require(v[:3] == [child["key"], parent["x"], parent["y"]], "Different initial child")
            child.update(init=display, limit=bool(v[5]))
        elif pc == 0x01F0EA:
            child, parent = children[d]
            require(v[:3] == [(d-0x1818) & 32, parent["x"], parent["y"]] and
                    tuple(pc for pc, seed in calls[-2:]) == FLIGHT and bool(v[5]) == child["limit"],
                    "Unexpected slot parity, limit, draw order or placement")
            child.update(speed=len(calls)-1, vx=signed(v[3]), vy=signed(v[4]))
        elif pc in MOTION:
            child, parent = children[d]
            x, y, xf, yf, vx, vy, bound, counter, parity = v
            elapsed[f"{pc:06X}"] += 1
            if pc == 0x01F0F1:
                child["scans"] += 1
                before = v
            elif pc == 0x01F0FB:
                require(bound and y > bound, "Unnecessary Y correction")
                clamps.append([display, d, y, yf, bound, vy])
            elif pc == 0x01F108:
                limit = before[6]
                if limit and before[1] > limit:
                    require(y == limit and not bound and vy == (-before[5] & 65535) >> 1,
                            "Unexpected unsigned Y response")
                else:
                    require(v == before, "Altered a free flight")
            elif pc == 0x01F11B:
                child.update(release=display)
                del children[d]
            elif pc == 0x01F11F:
                move = v
            elif pc == 0x01F123:
                require(vy == (move[5]-48) & 65535 and vx == move[4] and
                        position(x, xf) == (position(move[0], move[2])+signed(vx)) & 0xFFFFFF and
                        position(y, yf) == (position(move[1], move[3])-signed(vy)) & 0xFFFFFF,
                        "Wrong fragment integration")
            else:
                request = pc == 0x01F134
                require(request == ((counter & 1) != int(bool(parity))), "Wrong slot parity")
                child["requests"] += int(request)
    require(changed == writers and len(parents) == len(sequence) == len(CELLS) and
            all(seen[d] == p["visits"] for d, p in parents.items()), "Missing breakable visits")
    rng = dict(start=calls[0][1], end=advance_rng(calls[-1][1]), count=len(calls),
               select=sum(pc in SPAWN for pc, _ in calls), speed=sum(pc in FLIGHT for pc, _ in calls))
    rng["callers"] = dict(Counter(f"{pc:06X}" for pc, _ in calls))
    return dict(parents=sequence, rng=rng, motion=dict(elapsed), clamps=clamps)


def evidence(image, root):
    gap, reuse, events, writers = execute(image, root)
    data = dict(gap=gap, reuse=reuse, **profile(events, writers))
    low = slope.frames(root, slope.references()[slope.REACH])
    data["coverage"] = observed(low, data["parents"])
    data["trail"] = trail(low)
    data["magnet"] = magnetic(image, low, events, data["rng"]["start"])
    return data


def trail(memory):
    """A word at +$0C may carry over from an unrelated occupant. Keep only transition metadata."""
    result = {}
    for d in (0x1898, 0x18F8, 0x1978):
        changes = []
        for i, low in enumerate(memory[:301]):
            fields = [slope.word(low, d), low[d+10], slope.word(low, d+12)]
            if not changes or changes[-1][1:4] != fields:
                changes.append([i, *fields, slope.word(low, d+8), low[d+7]])
        result[f"{d:04X}"] = changes
    return result


def observed(memory, parents):
    """Independently recover occupancy and initialization from end-of-field low WRAM."""
    require(len(memory) == reach.LAST+1, "Different source length")
    previous = []
    epochs, active = [], {}
    locations, counts = {}, []
    slots = range(0xD18, 0x10D8, 64)
    for i, low in enumerate(memory):
        for d in slots:
            if not low[d] or low[d+10] != 0x64:
                continue
            where = [slope.word(low, d+5), slope.word(low, d+8)]
            if d not in locations:
                locations[d] = [i, i-1, low[d+39], *where]
            start, last, hp, *fixed = locations[d]
            require(i == last+1 and fixed == where and low[d+11] == 0x1E and
                    (not low[d+1] if i == start else low[d+1] == 1 and low[d+39] == 2),
                    "Different active placement")
            locations[d][1] = i
        current = [d for d in FRAGMENTS if low[d] and low[d+10] == 0x37]
        for d in previous:
            if d not in current:
                active[d][3] = i
                del active[d]
        for d in current:
            if d not in active:
                entry = [d, i, None, None, low[d+11] if not low[d+1] else None]
                epochs.append(entry)
                active[d] = entry
            if low[d+1]:
                if active[d][2] is None:
                    active[d][2] = i
                require(low[d+11] == (d-0x1818) & 32, "Wrong physical slot parity")
            else:
                require(active[d][2] is None and low[d+11] == active[d][4],
                        "Changed fragment before initialization")
        counts.append(len(current))
        previous = current
    require(not active and sorted(locations) == sorted(p["slot"] for p in parents),
            "Unaccounted slot")
    expected = []
    for p in parents:
        require(locations[p["slot"]] == [p["start"]-1, p["store"]-1, p["hp"], p["x"], p["y"]],
                "CPU and observed parent differ")
        expected.extend([c["slot"], c["spawn"], c["init"], c["release"],
                         c["key"] if c["init"] > c["spawn"] else None] for c in p["children"])
    require(sorted(epochs) == sorted(expected), "CPU and observed fragment differ")
    peak = max(counts)
    peaks = [i for i, occupied in enumerate(counts) if occupied == peak]
    require(peaks == list(range(peaks[0], peaks[-1]+1)), "Discontinuous peak")
    return dict(physical=len({e[0] for e in epochs}), epochs=len(epochs), active=sum(counts),
                immediate=sum(e[1] == e[2] for e in epochs),
                peak=[peak, peaks[0], peaks[-1]])


X_SPEED = (-512, -256, 128, 384, -640, -384, 256, 512)
Y_SPEED = (768, 1024, 1408, 640, 896, 1152, 1280, 512)
PARENTS = (0x0D18, 0x0DD8, 0x0E18, 0x0E98, 0x0ED8, 0x0F18, 0x0F58, 0x0F98, 0x0FD8, 0x1018)


def check_children(data):
    """Replay the ordinals in each selector and velocity pair from the first RNG state."""
    rng = data["rng"]
    values = [rng["start"]]
    for _ in range(rng["count"]):
        values.append(advance_rng(values[-1]))
    require(values[-1] == rng["end"], "Wrong RNG endpoint")
    taken = set()
    fragments = []
    for p in data["parents"]:
        free, children = p["free"], p["children"]
        require(1 <= len(free) <= 4 and free == [free[0]-k for k in range(len(free))] and
                len(children) == len(free)-int(not free[-1]) and (len(children) == 4 or free[-1] == 0),
                "Wrong allocator exhaustion")
        for c in children:
            i, j = c["select"], c["speed"]
            uses = {i, i+1, j, j+1}
            require(1 <= i < i+1 < j < rng["count"] and not uses & taken, "Reused draw")
            taken |= uses
            key = 0x9E+(values[i] & 1)+(values[i+1] & 1)
            vx = X_SPEED[(values[j] >> 1) & 7]
            vy = Y_SPEED[(values[j+1] >> 1) & 7]
            require((c["key"], c["vx"], c["vy"]) == (key, vx, vy), "Wrong selector or velocity")
            require(c["slot"] in FRAGMENTS and p["breakAt"] <= c["spawn"] <= p["store"] and
                    c["spawn"] <= c["init"] < c["release"] <= LAST and c["scans"] >= 1,
                    "Wrong child clock or slot")
            # Every visit increments the counter. The final visit exits
            # through the camera test before it can request display.
            expected = sum((n & 1) != int(bool((c["slot"]-0x1818) & 32)) for n in range(1, c["scans"]))
            require(c["requests"] == expected, "Wrong display request count")
            fragments.append(c)
    require(len(taken) == 4*len(fragments) and rng["select"] == rng["speed"] == len(taken)//2,
            "Missing fragment draws")
    motion = data["motion"]
    scans = sum(c["scans"] for c in fragments)
    require(motion["01F0F1"] == motion["01F108"] == scans and motion["01F0FB"] == len(data["clamps"]) and
            motion["01F11B"] == len(fragments) and motion["01F11F"] == motion["01F123"] == scans-len(fragments)
            and motion["01F134"] == sum(c["requests"] for c in fragments) and
            motion["01F134"]+motion["01F138"] == motion["01F123"], "Missing fragment visit")
    return fragments


def request(image, sample, seed, occupied):
    """Enter the post-gate magnetic request directly. Occupancy and RNG are independent controls."""
    p = Probe(image, db=6)
    p._ram.update({0x7E0000+i: b for i, b in enumerate(sample)})
    p.d, p.p = 0x18B8, 0x34
    require(p.word(p.d+10) == 0x1B and not p.word(SLOT), "Different magnetic source or free slot")
    if occupied:
        p.put(SLOT, 0x0101, 2)
    p.put(0x09D6, seed, 2)
    p.run(0x29D0C5, stop=(0x29D151,), limit=2000)
    x = p.x
    require(p.pc == 0x29D151 and p.trace.count(0x29D11C) == 1 and
            x in FRAGMENTS and p.byte(x+10) == 0x1A, "Different request branch")
    return [p.byte(p.d+17), x, p.byte(x+11), p.word(x+5), p.word(x+8), p.word(x+12)]


def magnetic(image, memory, events, start):
    """Subtract only the first pair's random calls. Keep every other observed caller in place."""
    other = start
    count = skipped = 0
    for display, pc, d, caller, seed, *_ in events:
        if pc != 0x08CB42:
            continue
        count += 1
        if display == 290 and caller == 0x29D0C5:
            break
        if caller in SPAWN+FLIGHT:
            skipped += 1
        else:
            other = advance_rng(other)
    else:
        raise ValueError("Missing magnetic request")
    previous, low = memory[289], memory[290]
    require(d == 0x18B8 and seed == slope.word(previous, 0x09D6), "Different initial RNG state")
    cases = [request(image, previous, value, occupied) for occupied in (False, True) for value in (seed, other)]
    require(cases[0] == [low[d+17], SLOT, low[SLOT+11], slope.word(low, SLOT+5),
                         slope.word(low, SLOT+8), slope.word(low, SLOT+12)], "Different committed request")
    return dict(ordinal=count, skipped=skipped, seeds=[seed, other], cases=cases)


def check_profile(data):
    """Validate the ten source cells, the independent occupancy summary and both isolated forks."""
    parents = data["parents"]
    require(tuple(p["slot"] for p in parents) == PARENTS, "Unexpected physical order")
    for k, p in enumerate(parents):
        row, col = divmod(k, 2)
        require((p["x"], p["y"], p["address"]) == (1400-16*col, 920+16*row, CELLS[k ^ 1]),
                "Unexpected foreground order")
        require(p["start"] == p["init"] == 234 and p["visits"] == 49+4*row and
                p["hp"] == (8, 16, 1, 8, 0, 0, 0, 0, 0, 0)[k] and
                p["hit"] == p["breakAt"] == p["store"] == 283+8*row and
                p["queue"] == [16*col, 16*col+16], "Wrong update, break or refresh")
        require(p["attack"] == [0x396, 0x12D8, 2, 0x13, 0x19, 5], "Different attack column")
    require([p["free"][0] for p in parents] == [24, 20, 17, 13, 11, 7, 4, 0, 1, 0],
            "Wrong pool availability")
    callers = dict.fromkeys((f"{pc:06X}" for pc in SPAWN+FLIGHT), 29)
    callers.update(dict.fromkeys(("29D0C5", "29D0CE", "29D11C", "04D85B"), 3))
    callers["0098FB"] = 155
    require(data["rng"] == dict(start=22204, end=61326, count=283, select=58, speed=58, callers=callers),
            "Unexpected RNG accounting")
    children = check_children(data)
    require(Counter(c["key"] for c in children) == {0x9E: 10, 0x9F: 14, 0xA0: 5} and
            [c["slot"] for c in children if c["init"] == c["spawn"]] == [0x19D8, 0x1A38] and
            [c["slot"] for c in children if c["limit"]] == [0x1898, SLOT, 0x1978],
            "Unexpected fragment history")
    require(data["coverage"] == dict(physical=28, epochs=29, active=2934, immediate=2, peak=[27, 315, 375]) and
            len({c["slot"] for c in children}) == 28 and sum(c["release"]-c["spawn"] for c in children) == 2934 and
            data["motion"]["01F11F"] == 2057 and data["motion"]["01F134"] == 1028,
            "Unexpected coverage or lifetime")
    require(data["clamps"] == [[286, SLOT, 920, 8, 792, 1408], [293, 0x1978, 936, 0, 792, 1024]],
            "Different limit consumption")
    first, right, next_slot = (data["trail"][d] for d in ("1898", "18F8", "1978"))
    require([r[0] for r in first] == [0, 84, 144, 160, 197, 198, 223, 233, 234, 254, 279, 283, 284] and
            all(r[3] == 0xFA61 for r in first[7:]) and first[7][2] == 0x1B and first[-1][2] == 0x37,
            "Missing high unsigned limit")
    require([r[0] for r in right] == [0, 94, 209, 210, 235, 256, 271, 283, 284, 286, 288, 290] and
            [r[0] for r in next_slot] == [0, 128, 239, 258, 286, 291, 292, 293, 295, 299, 300] and
            right[1][1:] == next_slot[1][1:] == [513, 0x1A, 792, 960, 0] and
            all(not s[0][3] and not s[2][1] and s[3][2] == 0x31 for s in (right, next_slot)) and
            all(r[3] == 792 for r in right[1:9]+next_slot[1:7]) and
            right[-3][1:] == [257, 0x37, 0, 666, 248] and right[-1][1:] == [513, 0x1A, 792, 960, 248] and
            next_slot[-4][1:] == [257, 0x37, 0, 666, 48] and next_slot[-2][1:] == [1, 0x37, 0, 952, 48],
            "Different retained limits or fractions")
    use = data["reuse"]
    require(use["first"] == dict(display=286, changed=[0x18FF, 0x1900, 0x1901, 0x1914, 0x1915]) and
            [r[1] for r in use["timing"]] == [2, 2, 2, 5, 6, 18, 19, 49] and
            use["timing"][3][4:] == [196102, 196084] and use["timing"][4][2:4] == [0x8103, 0x8100],
            "Wrong first difference")
    old, new = use["original"], use["cleared"]
    require([(r[0], r[1], r[2]) for r in use["previous"]] == [
                (233, 257, 0x31), (235, 0, 0x31), (256, 385, 0x0B), (271, 0, 0x0B), (282, 0, 0x0B)]
            and all(r[4] == 792 and r[8] == 8 for r in use["previous"][1:]) and
            old[3][5:] == [1398, 0, 666, 248, 32016] and new[3][5:] == [1398, 0, 914, 184, 1360] and
            old[5][1] == 0 and old[7][2] == 0x1A and new[5][1] == 257 and new[7][2] == 0x37,
            "Changed reused slot")
    require(data["magnet"] == dict(ordinal=94, skipped=32, seeds=[0xB69B, 0x9F86],
                                   cases=[[31, SLOT, 128, 1348, 960, 792], [5, SLOT, 129, 1556, 960, 792],
                                          [31, 0x1978, 128, 1348, 960, 792], [5, 0x1978, 129, 1556, 960, 792]]),
            "Changed magnetic request")


def profile_text(data):

    def format_pair(right, left):
        def member(p):
            return f"${p['slot']:04X} · {p['free'][0]} / {len(p['children'])}"

        return (f"| {right['hit']} | {right['visits']} | {right['y']} | {member(right)} | {member(left)} | "
                f"${right['address'] & 65535:04X}, ${left['address'] & 65535:04X} |")

    pairs = "\n".join(format_pair(*data["parents"][k:k+2]) for k in range(0, 10, 2))
    return f"""# P04 • X2 Moth, the ten breakable cells between the two saves

**All ten cells open, even though the last four receivers
allocate just five fragments.** They draw from a pool
of forty shared slots. A retained limit in one slot moves a fragment
out of the active area, frees that slot and changes which
actor can take it next.

The [continuous CPU probe](../../../tools/parity/native_x2_moth_passage.py)
runs the original 967 inputs of *Moth Stage (reaching the
capsule)*. All 968 samples agree across the full 8 KiB of low
WRAM. Its [receipt](p04-moth-passage.json) records CPU state,
addresses, counts and the separate controls below.
The [approach](p04-moth-reaching.md) establishes the
interrupts. The [next recording](p04-moth-capsule.md) starts
with precisely these ten foreground bytes changed.

## Resolve destruction before refresh

At the end of 233 ten [type 3 receivers](../native-code/x2/x2-actor-64.md)
with ID $64 and parameter $1E occupy the two columns
X=1400 and X=1384. Their initial health bytes still
belong to previous uses of those slots. $02:D220 installs
two HP on 234. Each later receiver pair gets four more
visits than its predecessor, spread across eight displays.

At all ten contacts at $08:DB02, register X names weapon
slot $12D8, register Y indexes the resistance data at $0396
and A still holds two HP. Weapon column $13 of row $19
gives five damage for charged Spin Wheel. Each lethal return reaches
$02:D245 with $80 in the health byte. The table gives the
physical D address followed by free slots at the first
attempt and the number allocated. Map addresses are in
bank $7E and follow execution order.

| Sample | Visits | Y | Right · free / used | Left · free / used | Map words |
|---:|---:|---:|---|---|---|
{pairs}

$02:D272 checks Z after each search. Every success selects
the lowest empty word in $1818–1D17, stepping by $20. A
failure stops the four-attempt loop. The failures at $0F98,
$0FD8 and $1018 all reach $08:CBF9 anyway. Each store
increments its own 16-bit foreground word by one.
The subsequent $00:B69A requests advance $A6 from 0 to 16
to 32 on every pair.

## Separate allocation from first flight

The 29 children use 28 distinct slots. The recording has
2,934 occupied slot samples and a peak of 27 from 315
through 375. Slots $19D8 and $1A38 initialize in the same
display as their allocation. The other 27 cross an interrupt
first. The low-WRAM states independently confirm each
allocation, latch, parity and release. For the two immediate
initializations the CPU trace supplies the selector before
$01:F0E8 overwrites it with slot parity.

From 233 through 425 there are 283 visits to $08:CB42.
The ordinary $00:98FB call accounts for 155. Four magnetic
field callers contribute three each. The other **116**
split evenly between the parent and child.

* $02:D281 and $02:D28A take one bit each. The resulting
  selector is $9E ten times, $9F fourteen times and $A0 five
  times.
* $01:F0C5 and $01:F0D2 choose horizontal and upward
  velocity from separate draws. The receipt's `select` and
  `speed` are one-based indices of the first draw in each
  pair. Every draw in the full sequence follows from the
  previous RNG state.
* All 2,057 movements match the signed velocities and
  acceleration of 48 subpixels. Exactly 1,028 request the
  tighter display test at $01:F134. These requests establish
  no pixel result.

## Follow the retained Y word

Three fragments inherit a nonzero word at offset $0C. For
$1898 the value is $FA61, first seen under ID $1B on 233.
Unsigned Y never passes that value. The other two words
come from earlier magnetic objects. The recording shows
ID $1A at $18F8 on 94 and $1978 on 128, each with upper
limit $0318 (792) and Y=960. The slots clear on 209 and
239 with their limits intact. The receipt's `trail` lists
changes of occupancy, ID or limit, alongside integer Y and
its fraction.

The slot at $18F8 takes ID $31 on 210, clears on 235,
takes ID $0B on 256 and clears on 271. It keeps the limit
of 792 and a Y fraction of 8. The second
fragment on 283 takes that slot. It initializes at Y=920
with upward velocity 1,408 on 284.

On 286, $01:F0FB clamps integer Y to 792. The fraction
survives. The CPU negates the 16-bit speed and shifts right
logically. That gives 32,064. Subtracting gravity leaves
32,016. In 1/256 pixel units the result is
`792 × 256 + 8 − 32016 = 666 × 256 + 248`.

The control clears only the two-byte limit while the slot
is free at the end of 282. It reruns the next eight
recorded inputs. The first consequences outside those two
bytes occur on 286 at $18FF–1901 and $1914–1915.

| Observation | Retained | Cleared |
|---|---:|---:|
| Y at 286 | 666 + 248/256 | 914 + 184/256 |
| Upward velocity | 32,016 | 1,360 |
| End offset at 286 | 196,102 | 196,084 |
| Stacked PC at 287 | $00:8103 | $00:8100 |
| Slot at 288 | Free | ID $37 |
| Slot at 290 | ID $1A | ID $37 |

There are 49 different low-WRAM bytes by 290. A second
natural instance at $1978 starts at Y=936 with limit
792 and velocity 1,024. The same operation on 293 leaves
Y=666 + 48/256 and speed 32,208. It exits on 295.
When the slot becomes another fragment on 299, Y starts
at 952 + 48/256. Likewise the magnetic object at $18F8 on
290 starts at 960 + 248/256.

## Isolate the next magnetic request

The [magnetic controller](../native-code/x2/x2-pool-f653-1a.md)
at D=$18B8 reaches $29:D0C5 during 290. Draw 94 follows
the first eight children and their 32 draws. For a local
control, enter the request after its population check with
the low state from 289. The observed seed is $B69B. Removing
only those 32 advances from the same caller sequence gives
$9F86. A separate switch reserves $18F8. The CPU accepts
its first X candidate in each case.

| Seed | $18F8 | Timer | Allocated D | Parameter | X |
|---|---|---:|---:|---:|---:|
| $B69B | Free | 31 | $18F8 | $80 | 1348 |
| $9F86 | Free | 5 | $18F8 | $81 | 1556 |
| $B69B | Reserved | 31 | $1978 | $80 | 1348 |
| $9F86 | Reserved | 5 | $1978 | $81 | 1556 |

Only the first row reproduces the request in the recording.
The other three isolate slot selection from random state.
They do not predict how an altered stage would reach this
request.

## Check the managed primitives

The [compiled control](../../../tools/parity/test_x2_moth_breakable_control.py)
at XSharp `999a448e` confirms 2 HP, ordinary and charged
Spin Wheel damage of 1 and 5, and a replacement offset
of +1. With measured speeds injected through a direct
initializer, the shared slot pool, `ReflectFromFloor` and
`Step` reproduce both clamps and the cleared case, including
the next visit's camera test.

The subtype boundary still matters. `X2DebrisMotion.Initialize`
rejects $9E and $9F before its first random call. It also
rejects the masked $1E–20. Raw $A0 reaches a draw, but
this revision assigns that range to the Cheval family.
The isolated motion check uses `InitializePararoid` only
to inject the velocities. It does not demonstrate an
ID-$37 binding, native allocation order or complete managed
replay.
"""


HANDOFF = [[1, 0x8100, 120, 132602, 0, 0, 2, 1],
           [80, 0x8100, 110, 176268, 0, 8, 2, 0],
           [81, 0x8100, 118, 186826, 0x14, 8, 2, 2],
           [82, 0x8103, 120, 162994, 0x14, 0x1E, 2, 2]]


def verify(data):
    check_profile(data)
    gap = data["gap"]
    start, current = (reach.moth.vblank_phase(1, gap[name]) for name in ("approach", "candidate"))
    require(gap["approach"] == 2513304612 and gap["candidate"] == 2892112572 and
            gap["start"] == start.at(1+reach.LAST).origin == 2858877536 and
            gap["lowBytes"] == 968*8192 and gap["steps"] == duration(start, reach.LAST, current) == 93,
            "Changed inter-recording clocks")
    require(gap["waits"] == gap["players"] == 93 and gap["transfers"] == 119 and
            gap["matches"] == [1060] and gap["registers"] == gap["lowDifferences"] == []
            and gap["foregroundDifferences"] == 0, "Incomplete approach or continuation")
    points = gap["controls"]
    require(points == [[967, 28, 87, 24, 28228, 0x8103, 116],
                       [1059, 9, 179, 116, 34362, 0x8103, 112],
                       [1060, 0, 180, 117, 37580, 0x8100, 120]] and
            points[-1][-2:] == gap["expected"], "Changed control before the next recording")
    previous = points[0][4]
    for _ in range(gap["steps"]-1):
        previous = advance_rng(previous)
    require(previous == points[1][4] and advance_rng(previous) == points[2][4], "Changed idle RNG")
    contact = gap["contact"]
    require(contact["start"] == current.origin and contact["samples"] == CONTACT and
            contact["differences"] == [] and contact["handoff"] == HANDOFF, "Changed capsule continuation")


def render(data):
    verify(data)
    return profile_text(data)+"""
## Test the interval between the two recordings

**A neutral interval is sufficient to reproduce the next
save.** The two recordings omit the intervening inputs.
Their CPU clocks give the length independently of any
proposed controls. The approach starts at 2,513,304,612.
After its 967 inputs the next V225 H0 falls at 2,858,877,536.
The second recording starts at 2,892,112,572. Their
difference of 33,235,036 master clocks comprises 47 odd
fields of 357,364 clocks and 46 even fields of 357,368.

Starting with the CPU and memory left by the approach,
supply zero on P1 for all 93 fields. All 93 interrupts find
the CPU polling. There are 93 player visits, 119 transfer
strobes and exactly one RNG update per visit. The low-WRAM
comparison below uses the initial sample of the independent
capsule recording. The last two columns predict the next
interrupt.

| Neutral inputs | Differing bytes | $09CB | $09CF | $09D6 | Stacked PC | Vector |
|---:|---:|---:|---:|---:|---|---:|
| 0 | 28 | 87 | 24 | 28,228 | $00:8103 | +116 |
| 92 | 9 | 179 | 116 | 34,362 | $00:8103 | +112 |
| 93 | 0 | 180 | 117 | 37,580 | $00:8100 | +120 |

The last field is the only full low-WRAM match among the
93 trials along this sequence. All 29,696 bytes in the
foreground interval $7E:2800–9BFF also agree, including the
ten changed cells. A, X, Y, P, D, DB and S agree after
accounting for the wait loop's repeated load of zero. The
predicted PC and vector delay match the independent
mid-instruction analysis in the [capsule report](p04-moth-capsule.md).

Without copying the second save, apply its first 82 physical
inputs to the continuing CPU. All **671,744 bytes** in those
82 low-WRAM samples match. On input 81 the capsule claims
$1F63 with $14. Input 82 finds the script already in control.
The table numbers inputs from the beginning of the second
recording. End offsets and vector delays count clocks
available to the CPU from V225 H0, excluding line refresh.

| Input | PC | Vector | End | $1F63 | $09DA / $09DB |
|---:|---|---:|---:|---|---|
| 1 | $00:8100 | +120 | 132,602 | $00 | $00 / $02 |
| 80 | $00:8100 | +110 | 176,268 | $00 | $08 / $02 |
| 81 | $00:8100 | +118 | 186,826 | $14 | $08 / $02 |
| 82 | $00:8103 | +120 | 162,994 | $14 | $1E / $02 |

The neutral controls are synthetic. Other unrecorded inputs
could reach the same state. The check covers the intervals
and registers above. It does not compare the entire emulator
state or the rendered scene.

Run `python -m unittest test_x2_moth_passage test_x2_moth_breakable_control`
from `tools/parity`. Set `XSHARP_TEST_ROM_X2` for the four
isolated magnetic requests, `XSHARP_TEST_SCENE_DIR` for
observed slots and both for the full CPU replay. Use
`XSHARP_TEST_CLOCK_BUILD` for the compiled comparison. Point it
at the .NET 9 XSharp.Tests build of `999a448e`, including its
dependencies, X2 enemy assembly and portable PDBs. The checkout
must contain that Git object. The test checks five source documents
and the breakable policy against it before comparing the results.
Use `python native_x2_moth_passage.py` to verify the public
report or add `--private PATH` for both recordings. Add `--write`
to regenerate the report and, with private inputs, the receipt.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--private", type=Path, help="Root of the pinned scene recordings")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    receipt, report = DEST.with_suffix(".json"), DEST.with_suffix(".md")
    data = (evidence(reach.moth.asm.load_game("X2"), args.private) if args.private
            else json.loads(receipt.read_bytes()))
    page = render(data)
    if args.write:
        if args.private:
            receipt.write_text(json.dumps(data, indent=2, sort_keys=True)+"\n", encoding="utf-8")
        report.write_text(page, encoding="utf-8")
    else:
        require(json.loads(receipt.read_bytes()) == data, "Different playback evidence")
        require(report.read_text(encoding="utf-8") == page, "Stale report")
    print(f"Checked {len(data['parents'])} cells and {data['coverage']['epochs']} fragment lifetimes")


if __name__ == "__main__":
    main()
