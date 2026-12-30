"""P04 and B61. Compare the X2 Stag Final Climb pipes with isolated actor dispatches."""

import argparse
from collections import Counter
from hashlib import sha1, sha256
import json
from pathlib import Path

import annotated_routines as asm
from linux_movie_audit import require
from native_probe import Probe


BASE = asm.ROOT / "docs/parity"
DEST = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/p04-stag-vents"
LAST = 3487
LOW = 8192
MOVIE = "Stag Final Climb.bk2"
ACTORS = range(0x0D18, 0x10D8, 64)
GAS, FIRE = 0xCDD8, 0xCDDD


def reference():
    """Read the movie identity and checked low-WRAM digest independently of the controls."""
    source = json.loads((BASE / "stag-final-climb-source.json").read_bytes())
    table = json.loads((BASE / "cloud-reviews/linux-wram.json").read_bytes())
    row, = [r for r in table["recordings"] if r["movieSha256"] == source["movie_sha256"]]
    require(source["movie"] == MOVIE and row["game"] == "X2" and row["inputs"] == LAST and
            row["lowWramReference"] and table["core"] == source["header"]["Core"] == "BSNESv115+",
            "Different Stag recording")
    return dict(movie=MOVIE, inputs=LAST, movie_sha256=row["movieSha256"], scene_sha256=row["lowWramSha256"])


def samples(root):
    row = reference()
    data = (root / Path(row["movie"]).stem / "scene-memory.bin").read_bytes()
    require(len(data) == LOW*(LAST+1) and sha256(data).hexdigest().upper() == row["scene_sha256"],
            "Different low-WRAM samples")
    return tuple(memoryview(data)[i:i+LOW] for i in range(0, len(data), LOW))


def word(data, offset):
    return data[offset] | data[offset+1] << 8


def pipe(data, d):
    return data[d] and data[d+10] == 0x30


def fields(low, d):
    return [low[d+1], low[d+51], low[d+2], low[d+52], word(low, d+32), low[d+14]]


class Frame(dict):
    """Discard writes after this control. Read low WRAM only from the supplied starting sample."""

    def __init__(self, low):
        super().__init__()
        self.low = low

    def get(self, key, default=0):
        if key in self:
            return self[key]
        if 0x7E0000 <= key < 0x7E2000:
            return self.low[key-0x7E0000]
        raise ValueError(f"Control would read unobserved RAM at {key:06X}")


class ContactTrace(list):
    def __init__(self, p):
        super().__init__()
        self.p = p

    def clear(self):
        super().clear()
        self.winner = []
        self.tests = 0

    def append(self, pc):
        if pc == 0x08D8A5:
            self.tests += 1
        elif pc == 0x08D80D:
            p = self.p
            d = p.word(0)
            require(not self.winner and d in ACTORS, "Repeated geometric winner")
            self.winner = [d, p.a & 255, p.word(d+32), p.byte(d+59)]
        super().append(pc)


def archived_setup(root):
    """$00:DA38 and DA3E read the actor's two setup bytes from the initial object table."""
    import native_x2_moth_receiver as rx
    from native_x2_moth_modes import WRAM

    row = reference()
    saved = rx.read_verified_state(root / Path(row["movie"]).stem / "recording.bk2", row["movie_sha256"])
    cells = {key: divmod(WRAM+key-0x7E0000, rx.PAGE) for key in (0x7F823D, 0x7F833D)}
    pages = rx.pages(saved, {index for index, _ in cells.values()})
    return {key: pages[index][off] for key, (index, off) in cells.items()}


class Dispatch(Probe):
    """Replay one actor from the prior sample. Keep the decoded instructions between trials."""

    def __init__(self, image, high):
        require(sha1(image).hexdigest() == asm.REVISIONS["X2"], "Different X2 revision")
        super().__init__(image, db=6)
        self.high = high
        self.trace = ContactTrace(self)

    def actor(self, previous, d, edits=()):
        require(d in ACTORS and pipe(previous, d), "Expected one occupied Gas Pipe")
        require(not previous[0x09CE], "Actor dispatch held by an earlier post")
        self._ram = Frame(previous)
        self._ram.update(self.high)
        self.db, self.d, self.p, self.s = 6, d, 0x34, 0x01FF
        self.a = self.x = self.y = 0
        self.put(0x09CC, previous[0x09CC]+1)
        for address, value in edits:
            self.put(address, value)
        self.run(0x00D211, limit=4000)
        require(0x02CB2F in self.trace and self.s == 0x01FF, "Different actor entry or return")
        return bytes(self._ram.get(0x7E0000+d+i) for i in range(64))


def marker(low, d):
    index, remainder = divmod(word(low, d+12)-0xFA02, 5)
    require(not remainder and 0 <= index <= 255, "Unexpected marker status address")
    return index


def observed(memory):
    """Count independent slot histories. The occupation at sample i is input for the test at i+1."""
    require(len(memory) == LAST+1 and all(not pipe(memory[i], d) for i in (0, -1) for d in ACTORS),
            "Expected the complete occupied lifetimes")
    lives, active, phases = [], {}, Counter()
    held, fired = [], []
    targets = 0
    for i, low in enumerate(memory):
        if i:
            previous = memory[i-1]
            hold = bool(previous[0x09CE])
            require(all(low[a] == (previous[a]+int(not hold)) & 255 for a in (0x09CB, 0x09CC)),
                    "Different actor clock")
            if hold:
                held.append([i, len(active)])
            targets += sum(low[d] != 0 and low[d+10] == 0x1F for d in ACTORS)
        require(low[0x09FF] & 127 == 18, "Player health changed")
        for d in ACTORS:
            if not pipe(low, d):
                if d in active:
                    require(previous[d+1] == 4 and not low[d], "Missing deferred release")
                    active[d][-1] = i
                    del active[d]
                continue
            life, burn, mode, timer, shape, gate = fields(low, d)
            if d not in active:
                require(life == 0, "Missing placement")
                entry = [marker(low, d), d, i, None]
                lives.append(entry)
                active[d] = entry
                phases["placed"] += 1
                continue
            require(marker(low, d) == active[d][0], "Unexpected marker change")
            if life == 4:
                phases["release"] += 1
            elif burn:
                require(life == 2 and burn == 2 and mode in (0, 2, 4) and shape == (GAS if not mode else FIRE),
                        "Unexpected ignition state")
                phases[{0: "queued", 2: "burn", 4: "close"}[mode]] += 1
                if not mode:
                    fired.append([i, d])
            else:
                require(life == 2 and mode in (0, 2) and shape == GAS, "Unexpected gas state")
                phases["gas" if mode else "wait"] += 1
    counts = Counter(index for index, *_ in lives)
    return dict(phases=dict(phases), occupied=sum(end-start for _, _, start, end in lives),
                held=held, ignitions=fired, placements=[[k, counts[k]] for k in sorted(counts)], morgun=targets)


def scan(p, memory):
    """Check the 64 bytes of every source slot after dispatch. No actor outcomes become call inputs."""
    for i, (previous, current) in enumerate(zip(memory, memory[1:]), 1):
        for d in ACTORS:
            if not pipe(previous, d):
                continue
            target = current[d:d+64]
            if previous[0x09CE]:
                require(target == previous[d:d+64], f"Held pipe moved on {i}")
                continue
            result = p.actor(previous, d)
            require(result == target, f"Different pipe at {i}, D={d:04X}")
            t = p.trace
            yield [i, d, t.tests, t.winner, len(t), 0x02CBFA in t, 0x02CB85 in t, 0x08D7E7 in t, 0x02CBA3 in t]


def geometry(low, d, target):
    """Relative tail center, combined half-extents and relative fractions before rounding."""
    from test_x2_morgun_vents import TAILS
    selector, rem = divmod(word(low, target+32)-0xC850, 5)
    require(not rem and 0 <= selector < len(TAILS) and low[d+17] & 64 and word(low, d+32) == GAS,
            "Different tail or vent")
    x, y, rx, ry = TAILS[selector]
    if low[target+17] & 64:
        x = -x
    return [word(low, target+5)+x-word(low, d+5)+4, word(low, target+8)+y-word(low, d+8),
            rx+19, ry+12, low[target+4]-low[d+4], low[target+7]-low[d+7]]


def queue(p, low, d, edit=()):
    result = p.actor(low, d, edit)
    return [bool(0x02CBA3 in p.trace), p.trace.winner, *fields(result, 0)[1:5]]


def controls(p, memory, i, d, winner):
    """Shift a single byte for the early visit and withdraw publication separately at actual ignition."""
    target, identity, descriptor, published = winner
    earlier, previous, current, following = memory[i-2:i+2]
    require(identity == 0x1F and published == 1 and word(previous, target+32) == descriptor and
            previous[target+59] == 1 and word(current, d+32) == GAS and word(following, d+32) == FIRE,
            "Unexpected ignition or first burn")
    change = target+32 if word(earlier, target+32) != descriptor else d+14
    value = descriptor & 255 if change == target+32 else 1
    original = queue(p, earlier, d)
    early = queue(p, earlier, d, [(change, value)])
    normal = queue(p, previous, d)
    off = queue(p, previous, d, [(target+59, 0)])
    require(not original[0] and early[0] and normal[0] and not off[0] and early[1] == normal[1] == winner and
            off[1] == [*winner[:3], 0] and off[2:4] == [0, 2] and early[2:4] == normal[2:4] == [2, 0] and
            early[4] == normal[4]+1 and original[4:] == early[4:] and normal[4:] == off[4:],
            "Unexpected prior-gate or publication control")
    return dict(display=i, pipe=d, target=target, markers=[marker(current, d), marker(previous, target)],
                descriptor=descriptor, change=[change, earlier[change], value],
                geometry=[geometry(low, d, target) for low in (earlier, previous, current)],
                countdown=[early[4], normal[4], following[d+52]],
                prior=[earlier[d+14], previous[d+14]], compare=[original[1], off[1]])


def player(memory):
    """Limits of the historical health and image comparison."""
    table = []
    for i in (498, 499, 500):
        low = memory[i]
        table.append([i, word(low, 0x09DD), word(low, 0x09E0),
                      low[0x09DA], low[0x09DB], low[0x09EB], low[0x09FF]])
    return table


def late_position(p, memory):
    """Use the later slot's final coordinates one visit early at display 421."""
    d, target = 0x0E58, 0x0E98
    base, later = memory[420], memory[421]
    results = []
    for delta in (-1, 0, 1):
        low = bytearray(base)
        low[target+4:target+10] = later[target+4:target+10]
        low[target+8] += delta
        pair = geometry(low, d, target)
        ignited, hit, *_ = queue(p, low, d)
        require(ignited == bool(hit) == (abs(pair[1]) <= pair[3]), "Unexpected vertical boundary")
        results.append([delta, *pair, ignited])
    return results


def descent(p, memory):
    """Controlled actor call at a measured player position, with and without queued ignition."""
    result = []
    for i in (498, 499, 500):
        low = bytearray(memory[i-1])
        low[0x09DC:0x09E2] = memory[i][0x09DC:0x09E2]
        for d in (0x0D98, 0x0E18, 0x0E58):
            require(pipe(low, d), "Missing vent beside the player")
            regular = p.actor(low, d)
            primary = [int(0x02CBFA in p.trace), p.byte(0x09FF)]
            require(regular == memory[i][d:d+64] and p.byte(0x09FF) == 18, "Unexpected pipe or damage")
            if d != 0x0E58:
                forced = p.actor(low, d, [(d+51, 2), (d+2, 0)])
                require(0x02CBFA in p.trace and word(forced, 32) == FIRE, "Missing first contact")
                primary.append(p.byte(0x09FF))
            else:
                primary.append(None)
            result.append([i, d, word(low, d+5), word(low, d+8), regular[52], *primary])
    return result


def withdrawn(p, memory, winners):
    """An earlier retiring Morgun remains in the previous sample. Isolate occupancy and publication."""
    require(len(winners) == 1, "Unexpected rejected geometrical winners")
    i, d, hit = winners[0]
    target = hit[0]
    previous, current = memory[i-1:i+1]
    require(target < d and previous[target+1] == 4 and previous[target+39] == 128 and
            not current[target] and not previous[target+59], "Expected an earlier retiring actor")
    cases = []
    for edits in ((), [(target+59, 1)], [(target, 0)], [(target, 0), (target+59, 1)]):
        triggered, pair, *_ = queue(p, previous, d, edits)
        cases.append([triggered, pair])
    return dict(display=i, pipe=d, target=target, markers=[marker(previous, d), marker(previous, target)],
                cases=cases)


def summarize(p, memory, visits):
    """Keep addresses, comparison counts, contact spans and early and late controls."""
    import native_placements as placements

    source = observed(memory)
    stage = placements.decode_directory(p.image, placements.DIRECTORIES["X2"])[4][2]
    require([row.index for row in stage if (row.kind, row.selector) == (3, 0x30)] ==
            [k for k, _ in source["placements"]], "Unexpected gas-pipe markers")
    winners, counts = Counter(), Counter()
    fires, active, discarded = [], {}, []
    for i, d, tests, winner, steps, contact, scan_gas, eligible, queued in visits:
        counts.update(slots=1, tests=tests, instructions=steps, contacts=int(contact),
                      scans=int(scan_gas), eligible=int(eligible))
        previous, low = memory[i-1], memory[i]
        row = stage[marker(previous, d)]
        require((row.x, row.y, row.parameter) == (word(previous, d+5), word(previous, d+8), previous[d+11]),
                "Different gas-pipe marker position or parameter")
        if winner:
            winners[f"{winner[1]:02X}"] += 1
            require(eligible and tests, "Winner before the candidate loop")
            if not queued:
                discarded.append((i, d, winner))
        if queued:
            require(not contact and d not in active and winner and word(low, d+32) == GAS,
                    "Unexpected ignition")
            event = controls(p, memory, i, d, winner)
            target = stage[event["markers"][1]]
            require((target.kind, target.selector) == (3, 0x1F), "Different candidate marker")
            event["span"] = [i+1, None, 0]
            fires.append(event)
            active[d] = event
        elif contact:
            require(d in active and word(low, d+32) == FIRE, "Contact while emitting gas")
            span = active[d]["span"]
            span[1], span[2] = i, span[2]+1
        elif d in active:
            event = active.pop(d)
            event["end"] = [i, low[d+1], low[d+52], word(low, d+32)]
    require(not active and source["ignitions"] == [[fire["display"], fire["pipe"]] for fire in fires],
            "Different contact histories")
    return dict(observed=source, calls=dict(counts), winners=dict(winners), fires=fires,
                late=late_position(p, memory), players=player(memory), descent=descent(p, memory),
                withdrawn=withdrawn(p, memory, discarded))


def evidence(image, root):
    memory = samples(root)
    p = Dispatch(image, archived_setup(root))
    return summarize(p, memory, scan(p, memory))


def geometry_hits(vector):
    """Separate the integer-inclusive test from the two fixed-point boxes supplied to the control."""
    x, y, width, height, fx, fy = vector
    native = abs(x) <= width and abs(y) <= height
    boxes = abs(x*256+fx) < width*256 and abs(y*256+fy) < height*256
    return native, boxes


def verify(data):
    source = data["observed"]
    phases = source["phases"]
    require(phases == dict(placed=57, wait=2692, gas=8711, queued=4, burn=319, close=30, release=57) and
            sum(phases.values()) == source["occupied"] == 11870 and source["morgun"] == 711,
            "Different occupied records")
    require(source["placements"] == [[68, 2], [69, 2], [72, 4], [74, 5], [75, 5], [77, 2], [78, 2], [80, 2],
                                     [82, 6], [83, 3], [88, 5], [91, 3], [93, 3], [94, 4], [95, 4], [96, 5]] and
            sum(n for _, n in source["placements"]) == phases["placed"], "Different placement multiplicity")
    require(source["held"] == [[216, 6], [254, 5], [763, 7], [768, 7], [1276, 6],
                               [1323, 7], [1328, 5], [2041, 5], [2616, 6]], "Wrong retained slots")
    totals = data["calls"]
    require(totals == dict(slots=11816, instructions=5624294, tests=38819, contacts=345, scans=8610, eligible=7144)
            and totals["slots"] + sum(n for _, n in source["held"]) == source["occupied"] and
            data["winners"] == {"1F": 5}, "Incomplete dispatch coverage")
    events = data["fires"]
    require(source["ignitions"] == [[f["display"], f["pipe"]] for f in events] ==
            [[261, 0x0E98], [421, 0x0E58], [721, 0x0E58], [1310, 0x0E58]], "Different queued states")
    require([f["markers"] for f in events] == [[75, 87], [72, 71], [74, 87], [74, 87]] and
            [f["change"] for f in events] == [[0x0F78, 0x82, 0x50], [0x0E66, 0, 1],
                                             [0x0E66, 0, 1], [0x0EF8, 0x7D, 0x87]] and
            [f["prior"] for f in events] == [[1, 129], [0, 129], [0, 129], [1, 1]],
            "Different early controls")
    require([f["span"] for f in events] == [[262, 341, 80], [422, 526, 105], [722, 778, 55], [1311, 1417, 105]]
            and [f["end"] for f in events] == [[342, 4, 11, FIRE], [527, 2, 120, GAS],
                                                [779, 4, 36, FIRE], [1418, 2, 120, GAS]]
            and sum(f["span"][2] for f in events) == totals["contacts"], "Unexpected contact period")
    for event, timer, target, descriptor in zip(events, (191, 236, 237, 235),
                                               (0xF58, 0xE98, 0xDD8, 0xED8),
                                               (0xC850, 0xC87D, 0xC85F, 0xC887), strict=True):
        a, b, n = event["span"]
        require(sum(a <= i <= b for i, _ in source["held"]) + n == b-a+1 and
                event["countdown"] == [timer+1, timer, 90] and
                event["target"] == target and event["descriptor"] == descriptor and
                event["compare"] == [[], [target, 0x1F, descriptor, 0]], "Different contact or winner")
    require([f["geometry"][1] for f in events] == [[-16, -14, 27, 21, 96, 48], [11, 20, 27, 21, 32, 48],
                                                  [1, -4, 24, 21, 64, 215], [-14, 15, 28, 19, 16, 8]],
            "Changed winning geometry")
    tests = [geometry_hits(v) for f in events for v in f["geometry"]]
    require([i for i, (native, _) in enumerate(tests) if not native] == [0, 9] and
            [i for i, (_, boxes) in enumerate(tests) if not boxes] == [0, 5, 9] and
            data["late"] == [[delta, 13, 21+delta, 27, 21, 96, 80, delta <= 0] for delta in (-1, 0, 1)] and
            events[1]["geometry"][2] == data["late"][1][1:-1], "Changed vertical edge")
    require(data["players"] == [[i, 2737, y, 8, 2, timer, 18]
                                for i, y, timer in ((498, 876, 2), (499, 882, 1), (500, 888, 4))],
            "Different natural descent")
    expected = []
    for i in (498, 499, 500):
        expected.extend(([i, 0x0D98, 2730, 903, 581-i, 0, 18, 18 if i == 498 else 0x90],
                         [i, 0x0E18, 2746, 839, 612-i, 0, 18, 18],
                         [i, 0x0E58, 2646, 743, 512-i, 1, 18, None]))
    require(data["descent"] == expected, "Unexpected forced contact")
    require(data["withdrawn"] == dict(display=2056, pipe=0x0ED8, target=0x0E58, markers=[77, 76],
                                      cases=[[False, [0x0E58, 0x1F, 0xC823, 0]],
                                             [True, [0x0E58, 0x1F, 0xC823, 1]], [False, []], [False, []]]),
            "Changed retirement or publication")


def render(data):
    verify(data)

    def line(f):
        k, a, b = f["change"]
        i, j, n = f["span"]
        return (f"| {f['display']} | {f['markers'][0]} · ${f['pipe']:04X} "
                f"| {f['markers'][1]} · ${f['target']:04X} | ${f['descriptor']:04X} "
                f"| ${k:04X} from ${a:02X} to ${b:02X} | {i}–{j} ({n}) |")

    table = "\n".join(line(f) for f in data["fires"])
    return f"""# P04 and B61 • X2 Stag, four ignitions during the final climb

**The nearest pipe at the historical health difference is
still emitting gas.** On 499 the player's HP stays at 18.
In a controlled call, arming just that pipe before entry
first causes damage at the same position. The recording
shows four actual ignitions elsewhere in the climb.

## Which states the probe checks

[Stag Final Climb](../stag-final-climb-source.json) has
3,488 samples. The fifteen enemy slots contain **11,870
occupied Gas Pipe records** and 711 occupied Morgun records.
All sixteen pipe markers appear. Their 57 admissions each
lead to setup and eventual release.

The [isolated CPU test](../../../tools/parity/native_x2_stag_vents.py)
takes each previously occupied pipe, advances the shared
$09CC counter and calls $00:D211 at its original D address.
The other actors remain at the preceding sample. Two initial
table bytes from the verified save supply the reads at
$00:DA38 and $00:DA3E. Every other RAM read comes from the
previous 8 KiB or writes within that call. The probe refuses
any other read of high WRAM.

All **11,816 dispatches** reproduce the next 64 bytes of
their slot, including the 57 releases. The nine repeated
logic counts account for 54 further unchanged slots.
Together these checks cover 759,680 bytes. This compares
individual actor outcomes with measured inputs. It does
not predict the initial placement from the camera or
verify every intermediate comparison in a full actor pass.

The [receipt](p04-stag-vents.json) counts 5,624,294 CPU
instructions, 8,610 entries into $08:D7D5, 7,144 visits
past the caller gate and 38,819 rectangle comparisons.
The last count includes player checks. Five searches
select a Morgun. Four queue ignition.

## Separate prior presentation from the tail position

The [pipe](../native-code/x2/x2-actor-gas-pipe.md) checks
its previous presentation state at $08:D7E3. Geometry then
selects the first overlapping actor. For a Morgun, offset
$3B must be nonzero for $02:CBA3 to queue ignition. On the
queueing visit the pipe keeps the gas descriptor $CDD8.
The next visit installs $CDDD, sets a timer of 90 and calls
the player contact routine.

The table gives marker index and physical slot. The
one-byte changes are **separate controls** applied to
the preceding visit. Each makes that earlier call queue
ignition. With the original state restored, clearing
only the winning actor's $3B on the actual visit preserves
the geometric match and prevents ignition.

| Queued | Pipe | Morgun | Tail | Earlier call | Contact interval (calls) |
|---:|---|---|---|---|---|
{table}

* At 260 and 1309 changing just the low byte of the later
  slot's tail pointer suffices. The pointer in the table
  becomes available by the end of that display.
* At 420 and 720 the existing tail already overlaps.
  Setting the pipe's prior gate at $0E66 to 1 admits the
  comparison one visit early. Normally that visit sets
  the field to $81 for the next call.
* Two burns leave the camera interval before closing. On
  342 and 779 they select release with 11 and 36 ticks left.
  The other two finish with 105 player checks each. They
  return to the 120-visit wait on 527 and 1418. The entire
  route accounts for 345 calls at $02:CBFA.

## Why dispatch order matters at 421

The [published tail](../native-code/x2/x2-shared-02cb81.md)
is $C87D. The pipe at $0E58 precedes its source at $0E98.
With the coordinates from 420, vertical center separation
is 20 + 48/256 pixels. The sum of the vertical half-extents
is 21. Both the CPU and XSharp's fixed-point box test
accept this pair.

In a control, give the same pipe call the Morgun's final
coordinates from 421. The CPU compares integer positions
inclusively. The [compiled control](../../../tools/parity/test_x2_stag_vent_control.py)
uses the same centers and sizes in `Box.IsOverlaping` at
XSharp `999a448e`. It checks twelve geometry samples across
the four ignitions, with and without the fractional bytes.

| Position source | Vertical distance | CPU | Box |
|---|---:|---|---|
| Before dispatch | 20 + 48/256 | Hit | Hit |
| Later position | 21 + 80/256 | Hit | Miss |

The CPU also accepts the later position one pixel higher
and rejects it one pixel lower. Even removing the fraction
at exactly 21 leaves the default box comparison disjoint.
This alternate ordering is a boundary test. The four
observed winning pairs all pass both comparisons.

## Inspect the historical first health difference

The December 27 movie metrics at `999a448e` first differ
on health at 499. Image and image timer first become
unavailable there. Native samples 498, 499 and 500 keep
action $08/$02 with image timers 2, 1 and 4. X stays at
2737 while Y advances through 876, 882 and 888.

At 499 the two nearby pipes are at (2730, 903) and
(2746, 839), with gas timers 82 and 113. The burning pipe
at (2646, 743) still has 13 ticks. Only that distant pipe
calls player contact. For a separate test, take each
previous sample and supply the measured player coordinates
at the next contact. In one nearby slot set offsets $33
and $02 to 2 and 0, selecting pending ignition.

| Input | Player Y | Observed HP | Arm $0D98 | Arm $0E18 |
|---:|---:|---:|---:|---:|
| 498 | 876 | 18 | 18 | 18 |
| 499 | 882 | 18 | 16 | 18 |
| 500 | 888 | 18 | 16 | 18 |

Each call starts independently. The raw damage result
$90 marks a hit with 16 HP left. The experiment locates
a possible contact boundary. The historical metrics do
not identify the damaging object in XSharp.

## A fifth comparison on 2056

The earlier synthetic test at marker 76 ignites two pipes.
In this recording the Morgun at $0E58 ends 2055 with
HP byte $80, lifetime 4 and publication zero. Its slot is
free at the end of 2056. Freezing the preceding sample for
the pipe at $0ED8 still lets the scanner choose $0E58
with descriptor $C823. The publication test rejects it.
Setting only $3B to one admits ignition. Clearing the
earlier slot's occupancy removes that winner in both cases.

This fifth match belongs to the isolated control. The
recorded outcome is no ignition. Matching the final bytes
of the pipe alone cannot establish which candidates were
present when its own scan began.

Run `python -m unittest test_x2_stag_vents test_x2_stag_vent_control`
from `tools/parity`. Set `XSHARP_TEST_SCENE_DIR` for the
recorded slots and add `XSHARP_TEST_ROM_X2` for all isolated
dispatches. Set `XSHARP_TEST_CLOCK_BUILD` for the compiled
comparison. The checks do not require rendered output.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--private", type=Path, help="Root of the pinned scene recordings")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    receipt, report = DEST.with_suffix(".json"), DEST.with_suffix(".md")
    data = evidence(asm.load_game("X2"), args.private) if args.private else json.loads(receipt.read_bytes())
    page = render(data)
    if args.write:
        if args.private:
            receipt.write_text(json.dumps(data, indent=2, sort_keys=True)+"\n", encoding="utf-8")
        report.write_text(page, encoding="utf-8")
    else:
        require(json.loads(receipt.read_bytes()) == data, "Different actor outcomes")
        require(report.read_text(encoding="utf-8") == page, "Stale report")
    print(f"Checked {data['calls']['slots']:,} Gas Pipe dispatches and {len(data['fires'])} ignitions")


if __name__ == "__main__":
    main()
