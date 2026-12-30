"""B96 through B98. Controller-only continuation of the first X2 USA Pararoid room."""
import argparse
from collections import Counter
import json
from pathlib import Path

from linux_movie_audit import require
import native_x2_moth_parts as parts
from native_x2_moth_parts import game, opening, ordered, slope, submitted, SUBMIT, word
from test_x2_pararoid_receivers import (BODY, JUNK, PARTS, TOP, CENTER, LOW, PLAYER, SHOT, FIRE, JUMP,
                                        LIMB_A, LIMB_B)
from test_x2_pararoid_full_hp import FIRST
from test_x2_moth_clipping import HEIGHTS
from test_x2_pararoid_teardown import Observation, QUEUE, FALLS

DEST = slope.BASE / "b96-moth-finish"


MARKERS = (0x0485D6, 0x0485DC, 0x0489BC, 0x01C918, 0x08DAD4, 0x08DCDD, 0x08E0C9, 0x00DB5C)
CUTS = (426, 464, 465, 534, 588, 600, 601, 642, 643, 644, 806, 807, 808, 867, 897, 899, 937, 938, 958,
        959, 960, 961, 965, 973, 980, 1000, 1020, 1040, 1060, 1064, 1065, 1066, 1067, 1125, 1137, 1138,
        1139, 1140, 1146, 1147)


class Pass(slope.SlopeTrace):
    """Watch the actor queue, the six priority lengths, command inputs and contact sites."""
    def append(self, pc):
        p = self.p
        if pc == 0xD291:
            p.priority = opening.requests(p)
        elif pc == SUBMIT:
            self.visits.append(game.ready.state(p, pc, self.elapsed))
        elif pc in QUEUE or pc in (0x01C918, 0x08DAD4, 0x08D79A, 0x08D752, 0x08E0C9, 0x00DB5C):
            p.obs.sample(pc)
        if pc in MARKERS:
            p.obs.marks.append((pc, p.d, p.a, p.x, p.y, p.m, p.ix, p.db, p.byte(JUNK+57), p.byte(PLAYER+39)))
        super().append(pc)


class Vitals(Pass):
    """Locate the previous CPU instruction when the player's HP byte changes."""
    def append(self, pc):
        hp = self.p.byte(PLAYER+39)
        if hp != getattr(self, "hp", hp):
            self.p.obs.changes.append((self.previous_pc, pc, self.hp, hp, self.p.d))
        self.hp, self.previous_pc = hp, pc
        super().append(pc)


def keys(n):
    """Arrive from the left. Reuse the published room control's first shot timing."""
    if n < 562:
        return opening.RIGHT if n >= 535 else 0
    if n <= 643:
        return FIRST.held(n+2132)
    if 821 <= n <= 882:
        return 0x200
    pad = opening.RIGHT if 907 <= n <= 939 else 0
    if 937 <= n <= 963 and n % 2:
        pad |= FIRE
    if 947 <= n <= 963:
        pad |= JUMP
    return pad


def advance(p, last, stop, pad=keys, *, tracer=Pass):
    start = opening.step(last)
    q = opening.clone(p)
    q.trace = tracer(q, None)
    q.obs = Observation(q)
    q.obs.marks = []
    q.obs.changes = []
    q.priority = ()
    controls = (pad(i) for i in range(start+1, stop+1))
    previous = last
    for row in game.advance(q, *opening.handoff(q, last), controls):
        i = opening.step(row)
        require(row.kind == "poll" and not row.edge and row.command and row.pad[0] == pad(i)
                and row.low[0x09CC] == (previous.low[0x09CC]+1) % 256 and
                sum(pc == 0xCEA4 for pc, *_ in row.schedule) == 1, f"Unexpected admission on {i}")
        require(opening._plate(q) == opening.AFTER, "Changed foreground")
        require(ordered(row.low, q.priority) == submitted(row), f"Changed priority order on {i}")
        for base, off, actor in q.obs.queues:
            require(word(row.low, base+off) == actor and (base, actor) in q.priority,
                    f"Lost queue entry on {i}")
        yield q, row, q.obs
        previous = row
        q.obs = Observation(q)
        q.obs.marks = []
        q.obs.changes = []
        q.priority = ()


CENTER_HITS = (601, 603, 605, 615, 617, 619, 629, 631, 633, 643)
FREE_HITS = (938, 939, 941, 943, 945, 947, 949, 951, 953, 955, 957, 959)
FREE_POINTS = ((2908, 427), (2907, 426), *((2896, 428),)*4,
               *((2905, y) for y in (415, 406, 396, 389, 383, 378)))
EFFECTS = ((0x1878, 2895, 398), (0x1918, 2895, 382), (0x18D8, 2895, 398),
           (0x1878, 2895, 382), (0x1918, 2911, 398), (0x18D8, 2895, 382),
           (0x1878, 2911, 382), (0x1858, 2895, 382), (0x1838, 2911, 398),
           (0x1858, 2895, 382), (0x1838, 2895, 398))
FINAL_EFFECT = EFFECTS[-1][0]
FRACTIONS = {LIMB_A: 64, LIMB_B: 0, PARTS[1]: 54, PARTS[4]: 160, TOP: 224}
END = 1147


def coordinates(low, d):
    return word(low, d+5), word(low, d+8)


def marks(obs, pc):
    return [m for m in obs.marks if m[0] == pc]


def contact(i, low, obs):
    """Read the active receiver and projectile at the native debit, before HP is changed."""
    calls = marks(obs, 0x08DAD4)
    require(len(calls) == len(obs.hits) <= 1, f"Overlapping debits on {i}")
    if not calls:
        return []
    (receiver, slot, (x, y), hp, address, damage), = obs.hits
    (_, d, _, a, b, m, ix, db, _, _), = calls
    require((d, a, b+0x06F3A4, m, ix, db) == (receiver, slot, address, 8, 16, 6),
            f"Wrong debit registers on {i}")
    return [i, receiver, slot, x, y, hp, address, damage, low[receiver+39]]


def hit_schedule():
    result = []
    for pos, i in enumerate(CENTER_HITS):
        before = 30-3*pos
        result.append([i, CENTER, SHOT+64*(pos % 3), 3005, 428, before, 0x06F4C8, 3, 128+before-3])
    for pos, (i, xy) in enumerate(zip(FREE_HITS, FREE_POINTS, strict=True)):
        before = 36-3*pos
        result.append([i, BODY, SHOT+(64 if pos == 1 else 0), *xy, before, 0x06F4A2, 3, 128+before-3])
    return result


def gate(i, low, obs):
    """Return the event numbers from live calls. Bit one is consumed before the end of the pass."""
    comparison = marks(obs, 0x0485D6)
    require(len(comparison) <= 1, f"Repeated chassis gate on {i}")
    if comparison:
        (_, slot, _, _, _, m, x, db, bits, _), = comparison
        require((slot, m, x, db, low[JUNK+57]) == (JUNK, 8, 8, 6, bits & ~2)
                and (bits == 3) == bool(marks(obs, 0x0485DC)), f"Unexpected chassis decision on {i}")
    require(obs.release == bool(marks(obs, 0x01C918)), f"Lost handoff on {i}")
    if i == 937:
        (_, d, a, x, _, m, ix, db, _, _), = marks(obs, 0x0489BC)
        require((d, a & 255, x, m, ix, db) == (JUNK, 14, BODY, 8, 16, 6) and
                word(low, BODY+2) == 14, "Wrong request to the earlier slot")
    if i == 938:
        require([entry[0] for entry in obs.marks[:2]] == [0x01C918, 0x08DAD4] and
                word(low, BODY+32) == 0xC320 and low[BODY+51] == 0, "Changed free receiver")
    if i == 643:
        require([entry[0] for entry in obs.marks[:2]] == [0x08DAD4, 0x08E0C9] and
                obs.scans == [BODY, TOP, CENTER], "Changed lethal hit order")
    if 643 <= i <= 937:
        require(low[JUNK+57] == 1 and low[BODY+51] == ((i-643) & 255) and word(low, BODY+32) == 0xC33E,
                f"Changed request or attached timer on {i}")
    if 644 <= i <= 937:
        scans = [BODY, CENTER] if i == 899 else [CENTER]
        require(obs.scans == scans == obs.touches and low[CENTER+39] == 0,
                f"Unexpected receiver after center defeat on {i}")
    if 643 <= i <= 1066:
        require(word(low, JUNK) == (0x201 if i < 807 else 0x401 if i < 1065 else 0),
                f"Changed chassis lifetime on {i}")
        for d in (CENTER, LOW):
            require(word(low, d) == (0x201 if i < 1065 else 0x401 if i == 1065 else 0)
                    and coordinates(low, d) == coordinates(low, JUNK), f"Changed followers on {i}")
    if 897 <= i <= 1066:
        require(coordinates(low, LOW) == (2912, 406+(i-897)//2), f"Changed fall on {i}")
    return [pc for pc in (0x0485DC, 0x0489BC, 0x01C918) if marks(obs, pc)]


def queue(i, low, obs, slots):
    """Check the original post-acceptance order, including slots cleared earlier on that same pass."""
    expected = set((CENTER, LOW)) if i <= 1066 else set()
    for d, delay in FALLS.items():
        age = i-807-delay+1
        if age <= 0:
            require(low[d+7] == FRACTIONS[d], f"Lost earlier subpixel fraction on {i}")
            expected.add(d)
        elif age <= 33:
            delta_y = word(low, d+8)-word(low, 0x1E60)
            require(256*delta_y+low[d+7] == 256*150+FRACTIONS[d]+32*age*(age+1)
                    and word(low, d+28) == 65536-64*age and low[d+55] == 1
                    and (d in obs.retired) == (age == 33), f"Changed limb retirement on {i}")
            if delta_y < 240 and low[0x09CC] % 2 == 0:
                expected.add(d)
    group = [d for d in PARTS if d in expected]
    require(obs.group(0x7C0, PARTS) == group == [d for d in slots if d in PARTS],
            f"Changed parts on {i}")
    if i < 938:
        require(obs.group(0x800, (BODY,)) == [BODY] and slots.index(BODY) > slots.index(LOW),
                f"Unexpected attached body on {i}")
    if 938 <= i <= 1066 and BODY in slots:
        require(slots.index(BODY) < slots.index(CENTER), f"Unexpected free body order on {i}")
    require((JUNK in obs.retired) == (i == 1065) and (CENTER in obs.retired) == (i == 1066)
            and (LOW in obs.retired) == (i == 1066), f"Changed retirement on {i}")


def ending(i, low, obs, slots):
    age = i-959
    tick = low[0x09CC]
    require(tick == (i+171) % 256, f"Lost logic phase on {i}")
    if i >= 938:
        expected = age <= 0 or age < 180 and tick % 2 == 0
        require(obs.group(0x740, (BODY,)) == ([BODY] if expected else []) and
                slots.count(BODY) == int(expected), f"Unexpected parasite queue on {i}")
    if 0 <= age < 180:
        require(coordinates(low, BODY) == (2899, 382) and word(low, BODY) == 0x401
                and word(low, BODY+2) == (0x202 if age else 0x200) and low[BODY+39] == 128
                and low[BODY+14] == (129 if expected else 1) and low[BODY+23] == 0xB1
                and low[BODY+44] == (180-age if age else 0) and low[BODY+48] == 0
                and word(low, BODY+32) == 0xC32A, f"Changed blink on {i}")
    if age >= 180:
        require(word(low, BODY) == word(low, BODY+14) == 0, f"Unexpected body after defeat on {i}")
    if age == 180:
        require(obs.scans == obs.touches == [BODY] and word(low, 0x1522) == 0x0002
                and coordinates(low, 0x1518) == (2899, 382), "Changed final scan or item")
    require((BODY in obs.retired) == (age == 180), f"Changed body retirement on {i}")
    require(len(obs.effects) == int(0 < age <= 180 and tick % 16 == 0), f"Changed effect phase on {i}")
    if i >= 1125:
        require((FINAL_EFFECT in slots) == (i < END) and (FINAL_EFFECT in obs.retired) == (i == END)
                and word(low, FINAL_EFFECT) == (0x101 if i < END else 0), f"Changed last effect on {i}")
    if obs.effects:
        (slot, x, y, args), = obs.effects
        require(args == 0x0508 and word(low, slot+10) == 0x502 and coordinates(low, slot) == (x, y),
                f"Unexpected effect allocation on {i}")
        return [i, slot, x, y]
    return []


def sample(i, low, detail):
    """The fixed pose in the fall allows a separate vertical sweep to predict both slot counts."""
    actors = {d: (tried, done) for d, tried, done in detail}
    if i < 1067:
        for d, tried in ((CENTER, 12), (LOW, 11)):
            require(d in actors and actors[d][0] == tried, f"Changed component attempts on {i}")
        screen_y = word(low, CENTER+8)-word(low, 0x1E60)
        if 937 <= i <= 1066:
            require(word(low, CENTER+5)-word(low, 0x1E5D) == 96 and low[CENTER+23] == 0 and
                    low[LOW+23] == 143 and (low[CENTER+17] & 0xC1, low[LOW+17] & 0xC1) == (0, 1),
                    "Changed clipping control")
        expected = next(((a, b) for y, a, b in reversed(HEIGHTS) if screen_y >= y), (12, 11))
        actual = (actors[CENTER][1], actors[LOW][1])
        require(actual == expected, f"Changed center or lower cursor on {i}")
    else:
        require(CENTER not in actors and LOW not in actors, f"Stale request on {i}")
        screen_y, actual = None, (None, None)
    body = actors.get(BODY)
    if body:
        require(body[0] == body[1], f"Unexpected parasite clipping on {i}")
    effect = actors.get(FINAL_EFFECT) if i >= 1125 else None
    return [i, screen_y, *actual, body[1] if body else None, effect[1] if effect else None]


def analyze(records):
    submissions = attempts = ticks = 0
    hits, events, blasts, samples, comparisons = [], [], [], [], []
    entries = Counter()
    launches = []
    first = opening.END+1
    require(len(records) == END-opening.END, "Incomplete follow-up")
    for n, (row, obs, detail) in enumerate(records, first):
        low, slots = row.low, submitted(row)
        require(opening.step(row) == n and row.command.count == len(slots)
                and [size for kind, size, _ in row.strobes if kind == "oam"] == [544],
                f"Lost service on {n}")
        submissions += len(slots)
        attempts += row.command.parts
        ticks += row.command.ticks
        entries.update(d for d in slots if d in parts.SLOTS)
        require(low[PLAYER+39] == (28 if n < 959 else 27), f"Changed player HP on {n}")
        if 589 <= n <= 643:
            prior = records[n-first-1][0].low
            launches.extend([n, j] for j in range(3) if low[SHOT+64*j] and not prior[SHOT+64*j])
        if hit := contact(n, low, obs):
            hits.append(hit)
        if current := marks(obs, 0x0485D6):
            comparisons.append((n, current[0][8]))
        for pc in gate(n, low, obs):
            events.append([n, pc])
        queue(n, low, obs, slots)
        if blast := ending(n, low, obs, slots):
            blasts.append(blast)
        require((n in CUTS) == (detail is not None), f"Wrong sample step on {n}")
        if detail is not None:
            samples.append(sample(n, low, detail))
    require(launches == [[589+14*g+2*j, j] for g in range(4) for j in range(3)], "Changed Buster arrivals")
    frames = []
    previous = ()
    for row, _, _ in records:
        low = row.low
        n = opening.step(row)
        if n > 1066:
            break
        require(coordinates(low, LOW) == coordinates(low, CENTER) == coordinates(low, JUNK)
                and low[LOW+17] == 41 and low[LOW+39] == 127 and low[LOW+40] == 0,
                f"Lost active lower attachment on {n}")
        current = (low[JUNK+55], low[CENTER+23], low[LOW+23])
        if current != previous:
            frames.append([n, *current])
            previous = current
    return dict(totals=dict(updates=len(records), submissions=submissions, attempts=attempts, ticks=ticks),
                slots=[entries[d] for d in parts.SLOTS], frames=frames, hits=hits, events=events, blasts=blasts, samples=samples,
                tests=[comparisons[0][0], comparisons[-1][0], len(comparisons),
                       sum(bits == 1 for i, bits in comparisons), sum(bits == 3 for i, bits in comparisons)])


def play(p, last):
    """Use one uninterrupted primary run, keeping forks independent of the next visit."""
    require(opening.step(last) == opening.END, "Expected the end of B95")
    records, saved = [], {}
    for q, row, obs in advance(p, last, END):
        n = opening.step(row)
        detail = parts.selected(q, row, parts.SLOTS+(FINAL_EFFECT,)) if n in CUTS else None
        records.append((row, obs, detail))
        if n in (587, 630, 946, 958):
            saved[n] = opening.clone(q), row
    data = analyze(records)
    data["controls"] = controls(saved)
    verify(data)
    return data


def fractions(last, rows):
    """The movie ends with vacant headers and surviving fractions at these addresses."""
    require(opening.step(last) == 0 and all(word(last.low, d) == 0 for d in FRACTIONS),
            "Expected vacant slots at the recording boundary")
    require(len(rows) == opening.END and all(r.low[d+7] == f for d, f in FRACTIONS.items() for r in (last, *rows)),
            "Changed inherited subpixels")


def evidence(image, root):
    p, start = opening.endpoint(image, root)
    observer = parts.Assembly()
    q, last, first = opening.continue_room(p, start, observe=observer)
    require(first == json.loads(opening.DEST.with_suffix(".json").read_bytes()) and
            observer.report() == json.loads(parts.DEST.with_suffix(".json").read_bytes()), "Changed opening")
    fractions(start, observer.rows)
    return play(q, last)


def impacts(row, obs):
    """A different shot can hit each receiver in one update. Preserve the order."""
    low = row.low
    result = []
    for hit, mark in zip(obs.hits, marks(obs, 0x08DAD4), strict=True):
        d, source, (x, y), before, address, value = hit
        require(mark[1] == d and mark[3:8] == (source, address-0x06F3A4, 8, 16, 6),
                "Changed receiver registers")
        result.append([opening.step(row), d, source, x, y, *coordinates(low, d), before,
                       low[d+39], address, value, low[source+1]])
    return result


def upper(snapshot, press):
    pad = lambda n: keys(n) | (JUMP if press <= n <= 589 else 0)
    for _, row, obs in advance(*snapshot, 604, pad):
        if obs.hits:
            require(obs.scans == [BODY, TOP, CENTER, LOW], "Unexpected scan order")
            return impacts(row, obs)
    raise ValueError("Missed upper control")


def lower(snapshot, launch):
    pad = lambda n: FIRE if n == launch else 0
    earlier, path = [], []
    for _, row, obs in advance(*snapshot, 657, pad):
        i, low = opening.step(row), row.low
        if i <= 633:
            if obs.hits:
                earlier.append(contact(i, low, obs))
            continue
        if i >= launch+12:
            path.append([i, *coordinates(low, SHOT), *coordinates(low, CENTER), low[SHOT+1],
                         low[CENTER+39], low[JUNK+57]])
        if obs.hits:
            require(earlier == hit_schedule()[7:9], "Changed hits from two shots already in flight")
            return dict(path=path, hits=impacts(row, obs))
    raise ValueError("Missed lower control")


def keep_ground(snapshot):
    hits = []
    for _, row, obs in advance(*snapshot, 963, lambda n: keys(n) & ~JUMP):
        if obs.hits:
            hits.extend(impacts(row, obs))
    return dict(hits=hits, end=[*coordinates(row.low, PLAYER), row.low[PLAYER+39], row.low[BODY+39]])


def last_hit(snapshot, fire):
    pad = lambda n: keys(n) if fire or n != 959 else keys(n) & ~FIRE
    result = []
    for _, row, obs in advance(*snapshot, 960, pad, tracer=Vitals):
        i, low = opening.step(row), row.low
        require((i == 959 and fire) == bool(obs.hits), f"Changed final shot on {i}")
        if obs.hits:
            require(contact(i, low, obs) == hit_schedule()[-1] and marks(obs, 0x08DAD4)[0][-1] == 28,
                    "Unexpected debit order")
        result.append([i, low[BODY+1], low[BODY+39], low[PLAYER+39],
                       [list(change) for change in obs.changes]])
    return result


def controls(saved):
    return dict(early=upper(saved[587], 588), simultaneous=upper(saved[587], 589),
                lastCenter=lower(saved[630], 638), lower=lower(saved[630], 639),
                noJump=keep_ground(saved[946]), final=last_hit(saved[958], True),
                noFire=last_hit(saved[958], False))


def expected_samples():
    opening_y = {600: 184, 601: 183, 642: 163, 643: 162, 644: 162}
    for i in CUTS:
        y, center, lower_count, body, blast = (None,)*5
        if i <= 1066:
            y = opening_y.get(i, 188 if i <= 588 else 150+max(i-897, 0)//2)
            center, lower_count = next(((a, b) for h, a, b in reversed(HEIGHTS) if y >= h), (12, 11))
        if i < 938:
            body = 2
        elif i == 938:
            body = 14
        elif i < 959 or i < 1139 and (i+171) % 2 == 0:
            body = 16
        if 1125 <= i < END:
            blast = 2 if i == 1146 else 4
        yield [i, y, center, lower_count, body, blast]


def expected_final(action, health):
    return [[959, action, health, 27, [[0x08D9E9, 0x08D9EC, 28, 27, BODY],
                                     [0x08D9FF, 0x08DA02, 27, 155, BODY],
                                     [0x00D566, 0x00D569, 155, 27, 0]]],
            [960, action, health, 27, [[0x00D4C7, 0x00D4CA, 27, 155, 0],
                                     [0x00D566, 0x00D569, 155, 27, 0]]]]


def expected_controls():
    return dict(
        early=[[599, TOP, SHOT, 3001, 415, 3022, 441, 127, 127, 0x06F456, 128, 4]],
        simultaneous=[[601, TOP, SHOT+64, 3001, 423, 3022, 440, 127, 127, 0x06F456, 128, 4],
                      [601, CENTER, SHOT, 3005, 428, 3022, 439, 30, 155, 0x06F4C8, 3, 8]],
        lastCenter=dict(path=[[650, 3005, 428, 3022, 415, 6, 128, 1]],
                        hits=[[650, CENTER, SHOT, 3005, 428, 3022, 415, 3, 128, 0x06F4C8, 3, 6]]),
        lower=dict(path=[[651, 3005, 428, 3022, 414, 2, 3, 0],
                         [652, 3011, 428, 3022, 414, 2, 3, 0],
                         [653, 3017, 428, 3024, 413, 4, 3, 0]],
                   hits=[[653, LOW, SHOT, 3017, 428, 3024, 413, 127, 127, 0x06F456, 128, 4]]),
        noJump=dict(hits=[[947, BODY, SHOT, 2896, 428, 2912, 425, 21, 146, 0x06F4A2, 3, 8],
                          [949, BODY, SHOT, 2896, 428, 2911, 420, 18, 143, 0x06F4A2, 3, 8]],
                    end=[2880, 431, 28, 15]),
        final=expected_final(4, 128), noFire=expected_final(2, 3))


def verify(data):
    require(data["totals"] == dict(updates=722, submissions=12523, attempts=46516, ticks=6651019),
            "Changed follow-up length or service")
    require(data["slots"] == [623, 0, 484, 454, 395, 641, 454, 395, 641], "Changed receiver submissions")
    require(data["hits"] == hit_schedule(), "Changed receiver order or HP")
    require(data["events"] == [[807, 0x0485DC], [937, 0x0489BC], [938, 0x01C918]] and
            data["tests"] == [668, 807, 140, 139, 1], "Changed release decision")
    require(data["blasts"] == [[965+16*i, *row] for i, row in enumerate(EFFECTS)], "Changed effects")
    require(data["samples"] == list(expected_samples()), "Changed component admission")
    require(data["controls"] == expected_controls(), "Changed controller fork")
    require(data["frames"] == [
        [426, 2, 0, 143], [670, 4, 0, 143], [678, 4, 3, 143], [679, 4, 3, 166],
        [686, 6, 3, 166], [687, 6, 4, 167], [716, 8, 4, 167], [743, 10, 4, 167],
        [744, 10, 0, 143], [745, 10, 3, 166], [747, 10, 5, 168], [754, 10, 3, 168],
        [755, 10, 3, 166], [760, 10, 0, 166], [761, 10, 0, 143]], "Changed attachment sequence")


def render(data):
    verify(data)
    rows = "\n".join("| +" + " | ".join("—" if v is None else str(v) for v in row) + " |"
                     for row in data["samples"] if row[0] in (643, 644, 807, 938, 959, 960, 961, 980,
                                                             1000, 1020, 1040, 1065, 1066, 1067,
                                                             1125, 1137, 1138, 1139, 1146, 1147))
    totals = data["totals"]
    return f"""# B96–B98 · X2 USA, first Pararoid fight from Slope Jumps

**The center survives as a submitted actor for 423 more updates
after its HP reaches zero. The attached parasite can then take
damage as a free body. On defeat it stays in its slot for 180
passes, submitting on 90 of them.**

## Boundary and input

The [movie](p01-moth-slope.md) ends at 568. All plus signs count
**synthetic** controller samples after that endpoint. The
[runner](../../../tools/parity/native_x2_moth_finish.py) verifies
the recorded prefix and reuses the [room entrance](b94-moth-approach.md)
and [attachment checks](b95-moth-parts.md) through +425. The
following {totals["updates"]} updates continue from that computed
state. No additional camera, HP, counters, actor placements or
RNG values are supplied.

| Start | End inclusive | Held input |
|---:|---:|---|
| +535 | +587 | Right |
| +589 | +643 | Fire on odd updates |
| +821 | +882 | Left |
| +907 | +939 | Right |
| +937 | +963 | Fire on odd updates |
| +947 | +963 | Jump |

Combine overlapping rows. Leave all other inputs clear through
+1147. There is one player service and one logic counter advance
on every update. The eight rewritten foreground words persist.
The observer verifies priority order against all
{totals["submissions"]:,} CPU submissions. The command model counts
{totals["attempts"]:,} component attempts and {totals["ticks"]:,}
ticks in this extension. A [separate display check](b164-pararoid-display.md)
now repeats the synthetic inputs on BSNESv115+ and follows
the primary command through +1146. The final command on +1147
has no paired display.

## B97 · One pixel changes the receiver

Twelve regular projectiles occupy the three slots starting at
`$10D8`. The four volleys start at +589, +603, +617 and +631.
Each creates three shots two updates apart. The [center](../native-code/x2/x2-shared-0489e9.md)
takes three points at +601, +603, +605, +615, +617, +619,
+629, +631, +633 and +643. All ten arrive at (3005, 428).
At `$08:DAD4` the byte accumulator, 16-bit X and Y, DBR 6
and D identify the receiver, projectile and damage lookup.
The center uses `$06:F4C8`. Its first raw post-hit HP is
`$9B` and its last is `$80`, with zero in the low seven bits.

**Upper control.** From +587 add Jump to +588 and +589.
The first shot deflects at `$0D98` on +599. Add Jump only
on +589 and two shots reach distinct receivers on +601.
The top accepts slot `$1118` first at (3001, 423), leaves
127 HP and changes the shot action to 4. The center then
accepts `$10D8` at (3005, 428), drops from 30 to 27 and
changes that shot action to 8. Deflection uses `$06:F456=$80`.
The same-step observations preserve this order.

**Lower control.** Fork the same +630 state twice. Remove the
remaining input stream and launch a single shot at +638 or
+639. Two older projectiles still hit at +631 and +633, leaving
three HP in both forks. At the first comparison the projectile
and both X coordinates match. The sole positional difference
is one pixel in receiver Y.

| Launch | Update | Shot | Center and lower origin | Shot action | Result |
|---:|---:|---|---|---:|---|
| +638 | +650 | (3005, 428) | (3022, 415) | 6 | Center loses its last 3 HP |
| +639 | +651 | (3005, 428) | (3022, 414) | 2 | Still travelling |
| +639 | +652 | (3011, 428) | (3022, 414) | 2 | Still travelling |
| +639 | +653 | (3017, 428) | (3024, 413) | 4 | Lower deflection, center stays at 3 |

For this projectile, (−17, +13) reaches the center and
(−17, +14) passes. At (−7, +15) the lower receiver gets
the same deflection byte as the top. Keep this separate from
the raw hitbox dimensions. The [isolated receiver tests](../../../tools/parity/test_x2_pararoid_receivers.py)
cover the descriptor boundaries and both deployments.

## B96 · The request waits for the chassis action

On +643 the center posts bit zero of chassis +`$39`. The scan
stops after the center on that lethal update. On +644 the raw
HP byte becomes zero. Both center and lower slots keep the
chassis's current integer position. Their independent +`$17`
frames continue changing. For example, the center switches
from 0 to 3 at +678, the lower from `$8F` to `$A6` at +679.
They return to 0 and `$8F` at +760 and +761. The lower
+`$11` stays `$29` in this run.

| Update | CPU decision |
|---:|---|
| +668 | First [action comparison](../native-code/x2/x2-actor-pararoid-s38.md) at `$04:85D6` |
| +806 | 139th consecutive comparison with flags equal to one |
| +807 | Flags equal three. `$04:85DC` selects lifecycle four. The final flags again equal one |
| +808, +867, +897 | Two limbs, two delayed pieces, then the top start falling |
| +899 | Attached body +`$33` wraps from 255 to zero. The body joins the center scan for one pass |
| +937 | `$04:89BC` posts `$0E` to the earlier body slot with X=`$0D18`, M8 and X16 |
| +938 | [First free action](../native-code/x2/x2-shared-01c918.md) at `$01:C918` before the first body debit |
| +1065 | [Chassis retirement](../native-code/x2/x2-shared-048994.md). The center and lower enter lifecycle four |
| +1066 | Both follower headers clear. Both still reach the priority queue and command |
| +1067 | Neither follower is submitted |

The request takes 164 updates to reach acceptance and 131 more
to reach the free controller. An unconditional delay of 225
from the same hit would expire at +868, **70 updates early**.
This gives another action history for the [earlier controlled
comparison](../native-chassis-detach/README.md).

### Motion and inherited fractions

The headers for the five released parts are vacant in the last
movie sample. Their Y fractions at +`$07` already contain 64,
0, 54, 160 and 224 at `$0E18`, `$0ED8`, `$0DD8`, `$0E98`
and `$0D98`, respectively. The CPU retains them through allocation
and integer attachment. The verified starting screen Y is
150 plus the retained fraction. The per-visit increase in
256ths is 64 times the fall age, starting at one. All five
retire on visit 33. The [camera and fraction controls](b96-moth-fall.md)
explain why the aligned fixture took 37.

### Command clipping

The [40 sampled packets](b96-moth-finish.json) include the rows
below. The center attempts twelve components, the lower eleven,
until both disappear from the command. The last four columns
count cursor increments in the resident program. A zero means
the slot was submitted. A dash means absent. Screen Y refers
to the attached pair. The last effect is the request at +1125.

| Step | Screen Y | Center | Lower | Parasite | Last effect |
|---:|---:|---:|---:|---:|---:|
{rows}

The chassis descends from world Y=406 by half a pixel per
update from +898. At +1066 the last pair still passes the
CPU's [−16, 240) vertical range. The [independent sweep](../../../tools/parity/test_x2_moth_clipping.py)
changes only the camera after queueing, using 55 integer screen
heights and a fixed horizontal displacement of 96. Its first
partial lower count occurs at 191, first partial center count
at 215 and first zero lower count at 222. In the [command](../native-cx4-programs/program.md),
PC `$84` adds 15 to each component Y and `$85..86`
rejects biased values at least 239. The same-frame values
7 and 0 therefore coexist with both headers already cleared.
The model checks a 544-byte transfer each service without
retaining its contents. Final pixels, occlusion, per-line limits
and the mapping from these IDs to visible anatomy remain open.

## B98 · Last shot, alternating requests and cleanup

The released body starts with 36 HP and uses descriptor
`$06:C320`. Twelve regular hits for three at `$06:F4A2`
arrive first on +938 and then every other update from +939
through +959. Omitting the final jump from +947 leaves 15 HP
at +963. The [aligned full-HP test](../../../tools/parity/test_x2_pararoid_full_hp.py)
uses a different charged opener. Its action clocks and first
damage amount should stay attached to that fixture.

The final hit occurs on the same pass as damage to X. The
debit hook first sees X at 28. `$08:D9E9` then stores 27,
`$08:D9FF` sets bit seven, and the [HUD tail](../native-code/x2/x2-shared-00d4bb.md)
at `$00:D566` clears it. Removing only Fire on +959 leaves
the body alive with 3 HP and preserves all three writes to X.
On +960 both forks still end with X at 27.

On +959 the defeated body at (2899, 382) keeps frame `$B1`.
It has lifecycle four, HP byte `$80` and +`$30` zero.
The first countdown value at +960 is 179. Through +1138 the
body keeps that origin and frame and submits to `$0740`
on even values of `$09CC`. The first is 106 on +959. There
are 90 such submissions. Eleven explosion requests occur
every 16 updates from +965 to +1125 inclusive. The last
uses `$1838` at (2895, 398).

The last parasite submission is +1137. The body retires on
+1139 with a final scan and item word `$0002` at `$1522`.
The last effect is still submitted through +1146. It retires
on +1147. These are distinct deadlines.

## XSharp at 999a448e

The [compiled checks](../../../tools/parity/test_x2_moth_blink_managed.py)
read the Release assembly under `XSharp.Enemies.X2`.
`PararoidS38Armor.OnBreak` stores 225. Source inspection shows
`PararoidS38Components.Advance` derives its active flag from
armor health while an armor receiver exists. The compiled
`PararoidS38CenterVisual.Advance` passes that argument directly
to the visibility setter. This loses the long interval of
center submissions after the lethal hit.

`PararoidS38.OnBreak` writes visibility false. The compiled
defeat branch returns immediately after `AdvanceDefeat`, before
the later visibility-true path. The arena starts at 180 and
does not assign visibility in its own update. That countdown
agrees with the CPU lifetime. The alternating body requests
are missing. The compiled pure `DefeatEffect` function accepts
exactly 64 of 1,024 clock-and-offset combinations, consistent
with the 16-tick cadence. The four offset pairs use X deltas
−4 and 12 and Y deltas 0 and 16.

The local test projection lacks embedded enemy resources.
The comparison inspects compiled assignments and executes the
pure effect calculation. It does not run an entire managed
room, repeat its RNG history or compare rendered output.

Run `python tools/parity/native_x2_moth_finish.py` for the
public checks. With private X2 USA and the reference directory,
add `--private ROOT` to replay from the archive and test all
seven controller forks. Add `--write` to regenerate the report.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--private", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.private:
        data = evidence(game.moth.asm.load_game("X2"), args.private)
    else:
        require(not args.write, "Private evidence required to write")
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    for suffix, content in ((".md", render(data)), (".json", json.dumps(data, indent=2)+"\n")):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(content, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == content, f"Stale {path.name}")
    print("Checked B96–B98 release, shot controls, component counts and defeat.")


if __name__ == "__main__":
    main()
