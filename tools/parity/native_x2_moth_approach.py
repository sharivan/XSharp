"""B94. Continue the checked X2 USA slope route with a synthetic pad and let the camera admit the first room."""
import argparse
from collections import Counter
from copy import copy
import json
from pathlib import Path

from linux_movie_audit import require
import native_x2_moth_slope as slope
from test_x2_pararoid_tube import _plate, AFTER, BEFORE, CELLS
from test_x2_pararoid_receivers import AUX, BODY, CAP, CENTER, JUMP, JUNK, PARTS, PLAYER, point

DEST = slope.BASE / "b94-moth-approach"
game, word = slope.game, slope.word
RIGHT, BOTH = 0x100, 0x30
LINK = 0xFB38
END = 425
MARKER = frozenset((0xDD15, 0xDD34, 0xDD51, 0xDD60, 0xDD92))
ACTOR = frozenset((0x01C36E, 0x01C39D, 0x01C3D9, 0x01C3E7, 0x01C3EE, 0x01C866,
                   0x01C870, 0x01C87A, 0x01C903, 0x01C914))
WATCH = MARKER | ACTOR | {0x08B9DD, 0x2AA8C4}


def requests(p):
    """Keep actor addresses in priority order before the CPU clears the six lengths."""
    return tuple((base, p.word(base+2*j)) for i, base in enumerate(range(0x700, 0x880, 64))
                 for j in range(p.byte(0xE8+i)))


class Approach(slope.SlopeTrace):
    """Observe player, camera and actor decisions before the original CPU step."""
    def append(self, pc):
        if pc == 0xD291:
            self.p.priority = requests(self.p)
        if pc == 0xD42A:
            self.visits.append(game.ready.state(self.p, pc, self.elapsed))
        if pc in WATCH:
            p = self.p
            if pc in MARKER and p.word(0x14) != LINK:
                return super().append(pc)
            if pc in ACTOR:
                require((p.d, p.db, p.ix) == (BODY, 6, 8), "Unexpected opening actor")
            if pc == 0x2AA8C4:
                p.cells.append((0x7E2800+p.x, p.word(0), p.word(2)))
            if pc == 0xDD15:
                require((p.m, p.ix, p.db, p.word(0x10), p.word(2), p.word(4)) ==
                        (16, 16, 0x7E, LINK+5, 224, 288), "Different admission band")
            self.visits.append(game.ready.state(p, pc, self.elapsed))
        super().append(pc)


def clone(p):
    result = copy(p)
    for key, value in vars(p).items():
        if isinstance(value, (list, dict, set)) and key != "trace":
            setattr(result, key, copy(value))
    result.trace = Approach(result, None)
    result.cells = copy(getattr(p, "cells", []))
    return result


def handoff(p, row):
    require(row.edge is None and not p.calls and p.pc == game.ready.IDLE and p.s == 0x2FF
            and row.low == game.low_wram(p) and not p.byte(0x09CE), "Expected a completed task in the wait loop")
    phase = row.phase
    return phase.at(phase.display+1), *game.ready.interrupt(row.end-game.hold.WINDOW+4*phase.odd)


def endpoint(image, root):
    """The archive ends here. Check the old observations without feeding any back."""
    p, phase, pc, offset, pads = slope.begin(image, root)
    initial = game.low_wram(p)
    rows = list(game.advance(p, phase, pc, offset, pads))
    source = slope.frames(root, slope.references()[slope.SLOPE])
    earlier = slope.record(p, initial, rows, source)
    require(earlier == json.loads(slope.DEST.with_suffix(".json").read_bytes())["playback"],
            "Changed slope recording")
    return p, rows[-1]


def synthetic(n):
    if n == 1:
        return RIGHT | BOTH
    if n <= 18:
        return RIGHT
    return JUMP if n == 81 or 404 <= n <= 408 else 0


def begin(p, last):
    require(last.phase.display == slope.LAST and slope.positions(last.low) == [2828, 431, 2700, 256] and
            (p.word(0x7EF8BA), p.word(0x7EF8BC), p.byte(0x7EFB38), p.word(0x7EFB39), p.word(0x7EFB3B)) ==
            (LINK, LINK+5, 0, 352, 0xD7FB) and not p.byte(BODY) and _plate(p) == BEFORE
            and p.byte(PLAYER+0x33) == 12,
            "Different marker or final recording sample")
    return clone(p), handoff(p, last)


def step(row):
    return row.phase.display-slope.LAST


def hooks(row):
    return [pc for pc, *_ in row.schedule if pc in WATCH]


def one(row, address):
    _, stamp, *registers = next(event for event in row.schedule if event[0] == address)
    return game.elapsed(row.phase, stamp), registers


def arrivals(p, last):
    """Only the input changes. Compare both releases of Right through step 20."""
    n = step(last)
    q = clone(p)
    result = []
    for row in game.advance(q, *handoff(q, last), (0,)*(20-n)):
        low = row.low
        x, _, cam, _ = slope.positions(low)
        result.append([step(row), x, low[PLAYER+4], cam, q.byte(0x7E0000+LINK),
                       low[BODY+2], low[0x0A08], hooks(row).count(0x01C39D)])
    return result


def jumps(p, last):
    """Move one rising edge across the release at the end of the enemy pass."""
    result = []
    for early, late in ((True, False), (True, True), (False, True)):
        q = clone(p)
        rows = list(game.advance(q, *handoff(q, last), (JUMP*early, JUMP*late, 0)))
        first, second, third = rows
        require([step(r) for r in rows] == [403, 404, 405] and first.low[0x0A08] == 0 and
                first.pad[2] == JUMP*early and hooks(first) == [0x01C914] and
                second.pad[2] == JUMP*(late and not early), "Wrong release edge")
        require(_plate(q) == AFTER and q.cells == p.cells, "Changed map after release")
        result.append([int(early), int(late), int(bool(second.pad[2])), word(second.low, PLAYER+2),
                       word(third.low, PLAYER+2), hooks(second).count(0x08B9DD)])
    return result


SLOTS = (BODY, JUNK, *PARTS, AUX, CAP)
IDS = (0x12, 0x14, 0x15, 0x215, 0x615, 0x414, 0x415, 0x815, 0xA15, 0x614, 0xC15)


def actor_checks(previous, row, q):
    i, low = step(row), row.low
    require(row.kind == "poll" and not row.edge and row.command and row.pad[0] == synthetic(i),
            f"Unexpected interrupt or controller on step {i}")
    require(sum(pc == 0xD42A for pc, *_ in row.schedule) == row.command.count,
            "Changed submission count")
    require(sum(pc == 0xCEA4 for pc, *_ in row.schedule) == 1 and
            low[0x09CC] == (previous.low[0x09CC]+1) % 256, f"Unexpected player admission on step {i}")
    require((q.byte(0x7E0000+LINK), low[0x0A08], low[PLAYER+39], low[PLAYER+0x33]) ==
            (int(i >= 17), int(18 <= i < 403), 28, 0), f"Changed occupancy, lock, HP or weapon on {i}")
    require(_plate(q) == (BEFORE if i < 284 else AFTER) and len(q.cells) == (0 if i < 284 else 8),
            f"Changed foreground on {i}")
    if i < 17:
        require(not low[BODY], "Early admission")
    if i == 17:
        require(low[BODY] == 1 and word(low, BODY+2) == 0 and not low[JUNK] and
                word(low, BODY+12) == LINK and point(q, BODY) == (2976, 352), "Wrong room marker")
    if i == 18:
        require(tuple(word(low, slot+10) for slot in SLOTS) == IDS and all(low[slot] for slot in SLOTS)
                and word(low, BODY+60) == JUNK and word(low, JUNK+51) == BODY,
                "Incomplete actor allocation")
        require((word(low, 0x1E6E), word(low, 0x1E70), word(low, 0x1E78), word(low, 0x1E7E)) ==
                (2816, 2816, 256, 256), "Wrong arena bounds")
    if 18 <= i <= 66:
        require(word(low, 0x1E5D) == min(2816, 2720+2*(i-17)), "Wrong camera movement")
    if 19 <= i <= 66:
        _, registers = one(row, 0x01C3E7)
        require(registers[0] == 2816 and (word(previous.low, 0x1E5D) == 2816) == (i == 66),
                "Camera comparison must precede this update's scroll")
    if 19 <= i <= 403:
        require(word(low, PLAYER+2) == 0x41E and slope.positions(low)[:2] == [2850, 431],
                "Unexpected player motion during lock")
    if i >= 66:
        require((low[BODY+39], low[CENTER+39]) == (36, 30), "Wrong starting HP")
    if 66 <= i <= 284:
        require(low[BODY+15] == {137: 64, 210: 64, 283: 128}.get(i, 0), "Changed opening flag")
    if 343 <= i <= 403:
        require(low[BODY+44] == 403-i, "Changed settling timer")
    if i >= 404:
        require(point(q, BODY) == point(q, CENTER) == (3022, 444), "Changed handoff position")


def totals(rows):
    commands = [r.command for r in rows]
    transfers = Counter(key for r in rows for key, _, _ in r.strobes)
    return dict(inputs=len(rows), services=sum(r.service for r in rows), dma=sum(r.dma for r in rows),
                bytes=sum(n for r in rows for _, n, _ in r.strobes), transfers=dict(transfers),
                submissions=sum(c.count for c in commands), components=sum(c.parts for c in commands),
                ticks=sum(c.ticks for c in commands), retries=sum(c.cost.extra//slope.RETRY for c in commands))


def summary(p, last, rows, controls):
    require(len(rows) == END and step(last) == 0 and all(step(row) == i for i, row in enumerate(rows, 1)),
            "Incomplete follow-up")
    require(p.cells == [(a, 2912+16*(i % 4), 336+16*(i//4)) for i, a in enumerate(CELLS)],
            "Changed address or order of the eight stores")
    stamps = []
    for i, row in enumerate(rows, 1):
        expected = []
        if i == 17:
            expected = sorted(MARKER)
        elif i == 18:
            expected = [0x01C36E, 0x01C39D, 0x01C3D9]
        elif 19 <= i <= 66:
            expected = [0x01C3E7]+([0x01C3EE, 0x01C866] if i == 66 else [])
        elif i in (138, 211):
            expected = [0x01C870]
        elif i == 284:
            expected = [0x01C87A]+[0x2AA8C4]*8
        elif i in (343, 403, 404):
            expected = [{343: 0x01C903, 403: 0x01C914, 404: 0x08B9DD}[i]]
        require(hooks(row) == expected, f"Unexpected room decisions at {i}")
        if expected and not 20 <= i <= 64:
            stamps.append([i, *[game.elapsed(row.phase, t) for pc, t, *_ in row.schedule if pc in WATCH]])
    require(one(rows[16], 0xDD51)[1][1] == 6 and one(rows[16], 0xDD92)[1][:2] == [LINK, BODY] and
            one(rows[17], 0x01C39D)[1][0] == 2848 and one(rows[283], 0x01C87A)[1][0] & 255 == 4,
            "Wrong selector or comparison")
    require(word(rows[283].low, 0xA6) == 80 and word(rows[284].low, 0xA6) == 0 and
            not any(k == "tiles" for k, _, _ in rows[283].strobes) and
            [n for k, n, _ in rows[284].strobes if k == "tiles"] == [16]*4,
            "Expected four delayed foreground transfers")
    selected = []
    for i in (16, 17, 18, 19, 65, 66, 81, 284, 285, 403, 404, 405, 425):
        low = rows[i-1].low
        x, y, cx, cy = slope.positions(low)
        require(cy == 256, "Changed camera height")
        selected.append([i, x, low[PLAYER+4], y, cx, word(low, PLAYER+2), low[0xA08], rows[i-1].command.count])
    return dict(origin=rows[0].phase.origin, first=rows[0].schedule[0][1]-rows[0].phase.origin,
                totals=totals(rows), stages=stamps, selected=selected, controls=controls)


def continue_room(p, last, *, observe=None):
    """Extend the verified endpoint with a new pad stream. Never write to an archive."""
    q, start = begin(p, last)
    previous = last
    controls, rows = {}, []
    for row in game.advance(q, *start, map(synthetic, range(1, END+1))):
        actor_checks(previous, row, q)
        if observe is not None:
            observe(q, row)
        i = step(row)
        if i in (16, 17):
            controls[str(i)] = arrivals(q, row)
        elif i == 402:
            controls["jump"] = jumps(q, row)
        rows.append(row)
        previous = row
    data = summary(q, last, rows, controls)
    verify(data)
    return q, rows[-1], data


def evidence(image, root):
    return continue_room(*endpoint(image, root))[2]


def verify(data):
    """Use the published endpoint, then check both sides of the gates and all critical stamps."""
    prior = json.loads(slope.DEST.with_suffix(".json").read_bytes())
    span = prior["survey"]["spans"][-1]
    origin = prior["playback"]["origin"]
    require(span == [569, 2700, 2828, 431, 2700, 256] and slope.LAST == 568,
            "Changed endpoint in the slope recording")
    require(data["origin"] == origin+(262*1364-2)*slope.LAST and data["first"] == 118,
            "Wrong first synthetic vector")
    require(data["totals"] == dict(inputs=425, services=3308676, dma=2865108, bytes=355744,
                                    transfers=dict(oam=425, partial=1, general=146, full=115, tiles=50),
                                    submissions=5992, components=29977, ticks=4117008, retries=61933),
            "Changed CPU, CX4 or transfer work")
    stamps = [[17, 155722, 155986, 156420, 156872, 157660], [18, 46916, 47854, 48962],
              [19, 53728], [65, 38084], [66, 54712, 54790, 59684], [138, 38156], [211, 38124],
              [284, 47708, 51116, 54730, 57642, 60554, 73408, 77022, 79934, 82846],
              [343, 45370], [403, 42978], [404, 36912]]
    require(data["stages"] == stamps, "Changed marker, alignment, foreground or release timing")
    selected = []
    for i, count in zip((16, 17, 18, 19, 65, 66, 81, 284, 285, 403, 404, 405, 425),
                        (4, 4, 4, 4, 13, 14, 14, 14, 17, 14, 14, 15, 24), strict=True):
        x, frac = {16: (2847, 62), 17: (2848, 182)}.get(i, (2850, 46))
        state = 0x204 if i < 19 else 0x41E if i <= 403 else {404: 6, 405: 0x206, 425: 0}[i]
        cam = x-128 if i < 18 else min(2816, 2720+2*(i-17))
        selected.append([i, x, frac, 426 if i == 405 else 431, cam, state, int(18 <= i < 403), count])
    require(data["selected"] == selected, "Changed movement, lock or submission count")
    require(data["controls"] == {
        "16": [[i, 2847, 62, 2719, 0, 0, 0, 0] for i in range(17, 21)],
        "17": [[i, 2848, 182, 2720, 1, 2, 0, 1] for i in range(18, 21)],
        "jump": [[1, 0, 0, 512, 512, 0], [1, 1, 0, 512, 512, 0], [0, 1, 1, 6, 520, 1]],
    }, "A controller fork changed its result")


def render(data):
    verify(data)
    total = data["totals"]
    rows = []
    for i, x, fraction, y, camera, state, lock, commands in data["selected"]:
        rows.append(f"| +{i} | {x} + {fraction}/256 | {y} | {camera} | `${state:04X}` | {lock} | {commands} |")
    return f"""# B94 · From Slope Jumps to the first Morph Moth room

**The first marker is claimed on +17. It takes one more player
update to request the lock.** After the camera arrives, the
central tube changes on +284. The eight foreground words stay
changed through release on +403 and the next jump.

## Recorded boundary

The [Slope Jumps recording](p01-moth-slope.md) ends on input 568.
Its last sample puts X at (2828, 431) and the camera at (2700, 256).
[Replay](../../../tools/parity/native_x2_moth_approach.py) starts
at the archived CPU state, checks all 569 low-WRAM samples and
reuses only the calculated state to continue. The actor marker
is still unclaimed. The earlier Neons and Burner recordings cover
different parts of this stage.

## Synthetic continuation

All plus signs count new controller samples **after** the movie.
The first predicted V225 starts at master clock {data["origin"]:,},
with vector entry at H{data["first"]}. No later recording or
independent timing observations are available for this sequence.
The CPU and resident command model continue across the boundary,
including the existing task stacks and controller history.

* Hold Right on +1 through +18. Also hold both shoulder buttons
  on +1 to return to the Buster. The weapon byte starts at 12
  and stays at zero after this update.
* Press Jump on +81 during the lock. Press again on +404 through
  +408. Leave the other inputs clear until +425. No camera,
  actor, HP, timer or map changes are supplied to the CPU.

The table gives the end of each selected update. The action word
is `$09DA..DB`, the lock byte is `$0A08` and submissions count
all entries at `$00:D42A` in this pass. Camera Y remains 256.

| Step | Player X | Y | Camera X | Action | Lock | Submissions |
|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(rows)}

## Crossing and lock

1. At camera X=2720 the [column scan](../native-code/x2/x2-event-12.md)
   at `$00:DC77` sees a new aligned 32-pixel column.
   Adding 256 selects column 93. `$7E:F8BA` and `$7E:F8BC`
   delimit one five-byte entry at `$7E:FB38`. It points to
   [stage 01 record 62](../native-placements/x2.md), `$29:D7FB`.
   Marker Y=352 is in the half-open interval [224, 512).
2. `$DD34` sees the flag clear. `$DD51` dispatches type three
   with 16-bit X=6 and DBR=`$29`. `$DD60` uses byte A to
   claim the flag in bank `$7E`. `$DD92` writes the word
   `$FB38` into the new slot at `$0D24`. It has ID `$12`
   and position (2976, 352). The actor pass has already ended.
3. The next pass runs `$01:C36E` at +18. The body, chassis
   and nine linked slots are now allocated. With 16-bit A,
   `$01:C39D` compares 2976−128 against integer X=2850.
   `$01:C3A0 BPL` falls through. The new camera limits are
   (2816, 256) and `$01:C3D9` increments the input lock.
   The player's action first shows the lock one update later.
4. There are 48 visits to `$01:C3E7` from +19 to +66. It
   compares only the camera. On +65 it still sees 2814. The
   scroll to 2816 completes later in that pass. On +66 the
   comparison passes, the body starts with 36 HP and the
   center has 30. The player keeps 28 HP throughout.

[Independent controls](../../../tools/parity/test_x2_moth_column.py)
exercise both directions, the two Y endpoints, a busy flag and
15 busy slot words. Even a nonzero high byte blocks allocation.
After exhaustion, a free slot in the same column remains unused
until another scan. A separate control starts the lock at three
and varies only HP and bit four of `$0A7D`. With nonzero low
seven HP bits and the guard clear, `$08:DCDD` requests `$9E`
and clears the lock before the actor increments it to one.
With the guard set, the service sets bit five instead. With zero
HP it returns immediately. In both cases the actor still increments
three to four. This explains why the lock byte alone does not
identify the player's action. Two forks change only the pad
through +20.

| Last Right | Result |
|---:|---|
| +16 | Camera X stays at 2719. The marker stays free. |
| +17 | X stays at 2848 + 182/256. The actor is allocated. All three visits take the equality branch and keep the lock clear. |
| +18 | X reaches 2850 + 46/256. The lock starts on +18. |

## Foreground and control return

* The [first opening](../native-code/x2/x2-shared-01c87a.md)
  begins on +66. Flag bit six set at the end of +137 and +210
  causes the two subsequent pulses on +138 and +211. Bit seven
  at the end of +283 reaches `$01:C87A` with selector four
  on +284. These events match the isolated room visits 2198,
  2270, 2343 and 2416 after subtracting 2132.
* On +284 the call starts at usable clock 47,708 after V225.
  Eight 16-bit stores at `$2A:A8C4` run from 51,116 through
  82,846. They cover four columns at X=2912, 2928, 2944 and
  2960 on Y=336 and 352. The new index words are in WRAM at
  `$7E:32AC..32B3` and `$7E:32CC..32D3` before flight.
  The request list at `$A6` reaches 80 bytes. Four 16-byte
  tile transfers start in the **next** service, +285. The
  80 bytes include four headers.
* On +343 the [landing](../native-pararoid-surfaces/README.md)
  sets a 60-update wait. On +403 `$01:C914` clears the lock
  after the player has run. A fresh Jump then reaches
  `$08:B9DD` on +404. Pressing on +403 alone or holding that
  press into +404 leaves the action at `$0200` on +404. A
  fresh +404 press gives `$0006`. The foreground stays changed
  in all three input controls.

## Engine comparison and limits

The [predicate comparison](../../../tools/parity/test_x2_moth_approach_managed.py)
checks 20 subpixel pairs against `PararoidS38Opening` at
XSharp `999a448e`. Both `CrossedEntrance` and `Aligned`
agree with the CPU here. The first missing foreground operation
in that source is at the transition from `Assembling` to
`Rising`. The phase and sequence change in
`PararoidS38Opening.Advance`. Its caller in `PararoidS38.cs`
updates the actor and issues a cue. Neither step requests
the corresponding eight foreground changes. The compiled
check covers the two predicates only. In the later
[b278f85d map and palette comparison](b94-moth-glass.md)
the host already edits all eight maps. Compare the retirement
of palette program 1E on the same visit.

The [receipt](b94-moth-approach.json) counts {total["inputs"]}
synthetic ordinary polls and one admitted player call per poll,
{total["submissions"]:,} submissions, {total["components"]:,}
component visits and {sum(total["transfers"].values())} DMA starts.
Clock offsets omit refresh. Changes to logic state, command
submission and DMA timing are checked separately. The subsequent
[BizHawk display control](b164-pararoid-display.md) checks clipping,
colors and layering on this first room and a second input path.

Run `python3 -B tools/parity/native_x2_moth_approach.py`
to check the public report. With Python 3.14, the private X2 USA
image selected via `XSHARP_TEST_ROM_X2` and the reference
directory, add `--private ROOT` to repeat the playback and
the synthetic controls. Add `--write` to regenerate the report.
Keep all recordings, snapshots and transfer contents private.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--private", type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.private:
        data = evidence(game.moth.asm.load_game("X2"), args.private)
    else:
        require(not args.write, "Private evidence is needed to write the report")
        data = json.loads(DEST.with_suffix(".json").read_bytes())
    page = render(data)
    for suffix, value in ((".md", page), (".json", json.dumps(data, indent=2)+"\n")):
        path = DEST.with_suffix(suffix)
        if args.write:
            path.write_text(value, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == value, f"Stale {path.name}")
    print("Checked B94 marker, lock, eight stores and input controls.")


if __name__ == "__main__":
    main()
