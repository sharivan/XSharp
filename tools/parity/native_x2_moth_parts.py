"""B95. Trace X2 USA actor admissions and command cursors without retaining output bytes."""
import argparse
import json
from pathlib import Path

from linux_movie_audit import require
from native_cx4_segments import SegmentProbe
import native_x2_moth_approach as opening
from test_x2_pararoid_receivers import BODY, JUNK, PARTS, TOP, CENTER, LOW, PLAYER, point

game, slope = opening.game, opening.slope
word = slope.word
SLOTS = (BODY, JUNK, *PARTS)
SUBMIT = 0xD42A
DEST = slope.BASE / "b95-moth-parts"


class Allocation(SegmentProbe):
    """Count command entries, attempted components and committed cursor increments."""

    def step(self):
        if self.pc == 0x20:
            require(self.dpr == 0x220+16*len(self.counts), "Unexpected command slot address")
            self.counts.append([0, 0])
        elif self.pc == 0x58:
            self.counts[-1][0] += 1
        elif self.pc == 0x96:
            require(self.dpr == self.cursor < 512, "Unexpected packed attribute destination")
        elif self.pc == 0xBA:
            require(self.dpr == self.cursor+4, "Expected one committed entry")
            self.counts[-1][1] += 1
            self.cursor += 4
        super().step()

    def measure(self, p, command, slots):
        self.counts = []
        self.cursor = p.word(0x6627)
        require(4*p.byte(0x6626) == self.cursor and self.cursor < 512, "Unexpected reserved prefix")
        require(len(slots) == command.count == p.byte(0x6620), "Submission count mismatch")
        for a in range(0x220, 0x62A):
            self.data[a] = p._ports.get(0x6000+a, 0)
        self.run(0, limit=80000)
        require(len(self.counts) == self.hits[0x20] == len(slots), "Submission tail lost to saturation")
        require(sum(attempts for attempts, _ in self.counts) == self.hits[0x58] == command.parts,
                "Changed attempted component count")
        require(sum(done for _, done in self.counts) == self.hits[0x96] == self.hits[0xBA],
                "Changed attribute or cursor writes")
        return tuple((slot, tried, done) for slot, (tried, done) in zip(slots, self.counts, strict=True))


def ordered(low, queues):
    """The first three priorities precede the fixed actor group and player."""
    early = [slot for base, slot in queues if base < 0x7C0]
    late = [slot for base, slot in queues if base >= 0x7C0]
    fixed = [slot for slot in slope.FIXED if low[slot] and low[slot+14]]
    return (*early, *fixed, *((PLAYER,) if low[PLAYER+14] else ()), *late)


def submitted(row):
    return tuple(x for pc, t, a, x, *_ in row.schedule if pc == SUBMIT)


def selected(p, row, actors=SLOTS):
    """Run the command again and report attempted and committed counts per actor."""
    slots = submitted(row)
    require(slots == ordered(row.low, p.priority), "Changed CPU submissions")
    detail = Allocation(p.image, None).measure(p, row.command, slots)
    return [[slot, tried, done] for slot, tried, done in detail if slot in actors]


# Step, scroll before the actor pass, after, total submissions, total attempts,
# one-based lower and parasite ordinal (zero if absent), parasite commits.
CHECKS = (
    (17, 2719, 2720, 4, 18, 0, 0, 0),
    (18, 2720, 2722, 4, 18, 0, 0, 0),
    (25, 2734, 2736, 4, 20, 0, 0, 0),
    (26, 2736, 2738, 13, 64, 13, 0, 0),
    (65, 2814, 2816, 13, 64, 13, 0, 0),
    (66, 2816, 2816, 14, 65, 14, 1, 1),
    (284, 2816, 2816, 14, 81, 14, 1, 16),
    (343, 2816, 2816, 17, 84, 17, 1, 16),
    (402, 2816, 2816, 13, 64, 13, 0, 0),
    (403, 2816, 2816, 14, 80, 14, 1, 16),
    (404, 2816, 2816, 14, 66, 13, 14, 2),
    (425, 2816, 2816, 24, 76, 23, 24, 2),
)
SAMPLED = frozenset(row[0] for row in CHECKS)
COUNTS = (4, 4, 2, 12, 6, 2, 11)


def attached(low):
    return [word(low, LOW+10), word(low, LOW+51), word(low, LOW+5), word(low, LOW+8),
            low[LOW+17], low[LOW+18], low[LOW+23], word(low, LOW+32), low[LOW+39], low[LOW+40]]


class Assembly:
    """Cross-check every CPU packet and execute the resident program again on the selected steps."""

    def __init__(self):
        self.rows = []
        self.samples = []
        self.counts = None

    def __call__(self, p, row):
        i, low, slots = opening.step(row), row.low, submitted(row)
        require(slots == ordered(low, p.priority), f"Changed command order on {i}")
        self.observe(row)
        if i in SAMPLED:
            self.capture(p, row)

    def observe(self, row):
        i, low, slots = opening.step(row), row.low, submitted(row)
        require(i == len(self.rows)+1 and row.command and len(slots) == row.command.count and
                [size for kind, size, _ in row.strobes if kind == "oam"] == [544], f"Missing service on {i}")
        require(bool(low[LOW]) == (i >= 18) and low[LOW+14] == low[CENTER+14] == (129 if i >= 26 else 0)
                and tuple(d for d in slots if d in PARTS) == (PARTS if i >= 26 else ()) and JUNK not in slots,
                f"Changed lower admission on {i}")
        if i >= 18:
            require(attached(low) == [0xA15, JUNK, 3022, 444, 0x29, 4, 0x8F, 0xC41B, 127, 0]
                    and low[LOW+1] == 2 and low[LOW+55] == 0
                    and all((word(low, d+5), word(low, d+8)) == (3022, 444) for d in (JUNK, CENTER))
                    and word(low, CENTER+32) == 0xC3C5 and low[CENTER+39] == 30
                    and low[CENTER+40] == (5 if i < 404 else 3), f"Changed linked actor on {i}")
        self.rows.append(row)

    def capture(self, p, row):
        i, low = opening.step(row), row.low
        slots = submitted(row)
        require((i == 17 or p.word(0x7FCDAD) == LOW) and
                tuple((q, d) for q, d in p.priority if d in PARTS) ==
                (tuple((0x07C0, d) for d in PARTS) if i >= 26 else ()), f"Unexpected priorities on {i}")
        if i >= 26:
            require(word(low, 0x07CC) == LOW, "Changed seventh slot")
        detail = selected(p, row)
        require(all(tried == done for _, tried, done in detail), f"Unexpected clipping on {i}")
        counts = [done for d, _, done in detail if d in PARTS]
        if i == 26:
            self.counts = counts
        require(counts == (self.counts if i >= 26 else []), f"Changed command on {i}")
        self.samples.append([i, word(self.rows[-2].low, 0x1E5D), word(low, 0x1E5D), len(slots), row.command.parts,
                             slots.index(LOW)+1 if LOW in slots else 0, slots.index(BODY)+1 if BODY in slots else 0,
                             sum(done for d, _, done in detail if d == BODY)])

    def report(self):
        require(len(self.rows) == opening.END, "Incomplete opening")
        data = dict(first=next(opening.step(r) for r in self.rows if r.low[LOW]),
                    attached=attached(self.rows[17].low), counts=self.counts, samples=self.samples,
                    totals=dict(updates=len(self.rows), submissions=sum(r.command.count for r in self.rows),
                                attempts=sum(r.command.parts for r in self.rows),
                                ticks=sum(r.command.ticks for r in self.rows),
                                lower=sum(LOW in submitted(r) for r in self.rows)))
        verify(data)
        return data


def verify(data):
    require(data["first"] == 18 and data["attached"] == [0xA15, JUNK, 3022, 444, 41, 4, 143, 0xC41B, 127, 0],
            "Changed receiver")
    require(data["samples"] == list(map(list, CHECKS)) and data["counts"] == list(COUNTS), "Changed command")
    require(data["totals"] == dict(updates=425, submissions=5992, attempts=29977, ticks=4117008, lower=400),
            "Changed service totals")


def enter(p, last):
    """Apply this observer to B94's exact continuation, with the same controls and boundary checks."""
    observer = Assembly()
    q, row, old = opening.continue_room(p, last, observe=observer)
    require(old == json.loads(opening.DEST.with_suffix(".json").read_bytes()), "Changed B94 receipt")
    return q, row, observer.report()


def evidence(image, root):
    return enter(*opening.endpoint(image, root))[2]


def render(data):
    verify(data)
    table = "\n".join("| +" + " | ".join(str(v) if v else "—" for v in row) + " |" for row in data["samples"])
    totals = data["totals"]
    return f"""# B95 · The lower receiver enters the first Pararoid command on +26

**The lower attachment is a separate actor.** It exists eight
updates before the camera admits it. Once admitted, its record
reaches the command on all {totals["lower"]} remaining updates
through +425. XSharp's component adapter at `999a448e` rejects
that subtype.

## Observation boundary

The [Slope Jumps movie](p01-moth-slope.md) stops at input 568.
The [B94 synthetic continuation](b94-moth-approach.md) starts at
the computed state after verifying every sample. Plus signs here
refer to that same continuation, with the same two pad controls
at entry and the same jump checks. There is no later movie
observation or pixel comparison.

## Actor and scroll

The slot at `$0F18` is free on +17. On +18 the opening allocates
[ID `$15`, subtype `$0A`](../native-code/x2/x2-actor-15.md)
and stores its address at `$7F:CDAD`. Its parent at +`$33`
is the chassis `$0D58`. The center `$0E58` and the lower receiver
both occupy (3022, 444). Their distinct contact descriptors are
`$06:C3C5` and `$06:C41B`. The lower slot keeps +`$11=$29`,
priority +`$12=4`, frame +`$17=$8F` and +`$27..28=$7F,$00`
through +425. The center's +`$28` changes from 5 to 3 at +404.

The tail at `$04:8FA5` reaches `$04:914E`. An odd `$09CC`
can bypass the test when +`$37` is nonzero. Here it stays zero.
At `$00:D859` the CPU uses 16-bit A for the two unsigned tests.
It admits `(X - scrollX + 32) & $FFFF < 320` and
`(Y - scrollY + 16) & $FFFF < 256`. Both must pass. Local
screen intervals are [−32, 288) and [−16, 240).

* On +25, scroll X **entering** the update is 2734. The lower
  origin is 288 pixels to the right. This sets +`$0E` to zero.
  Using the end scroll of 2736 would advance the request by one.
* On +26, the differences are (286, 188). +`$0E` becomes
  `$81`. The seventh word in the priority-four list is
  `$07CC=$0F18`. The parasite at `$0D18` first enters on +66.
* [Isolated controls](../../../tools/parity/test_x2_moth_packet.py)
  use both room fixtures. The second allocation at (4032, 2032)
  against (3840, 1792) is exactly on the rejected Y edge.
  Each test moves one axis across each edge, keeping the actor
  fixed. Separate forks check the odd/even bypass and capacity.
  `$EB=32` already fills the priority list. +`$0E=$81` then
  coexists with no new queue word.

## CPU submissions and component counts

The [command builder](../native-code/x2/x2-service-00d25a.md)
consumes the six list lengths before clearing them. The observer
saves the entries at `$00:D291` and checks the X registers at
`$00:D42A` for all {totals["submissions"]:,} submissions. Three
priority lists precede the fixed actors and player, then three
follow. The chassis itself has no command slot in this run.

Each row gives entering and ending camera X, all CPU submissions,
all attempted components, the one-based command ordinal for
`$0F18` and `$0D18`, then successful cursor increments for
`$0D18`. A dash means absent. The change on +404 moves the
parasite after the lower part.

| Step | Before | After | Slots | Attempts | Lower | Parasite | Parasite commits |
|---:|---:|---:|---:|---:|---:|---:|---:|
{table}

The [program observer](../../../tools/parity/native_x2_moth_parts.py)
counts entries at [CX4 PC `$20`](../native-cx4-programs/program.md),
attempts at `$58`, attribute destinations at `$96` and cursor
advances at `$BA`. Across the whole interval the timing model
counts {totals["attempts"]:,} attempts and {totals["ticks"]:,} command
ticks. The separate per-entry check runs on the table rows only.

Starting at +26, every checked row commits **4, 4, 2, 12, 6, 2, 11**
entries for the seven slots from `$0D98` through `$0F18` in
`$40`-byte steps. The lower eleven are distinct from the center
twelve. These counts describe the command cursor. The next
vertical service has a 544-byte transfer for each step through
+424. The check stops before the next upload after +425.
The later [paired display control](b164-pararoid-display.md)
checks OAM contents, object layering and the tile fetch limit.
The first visible point of the lower actor appears at Y=190
on the picture following +601 of the primary continuation.

## Isolated packet controls

The aligned first-room fixture submits the two extra parts
and the seven chassis pieces. It starts at cursor 64 and ends
at 240 after 44 commits. Reducing only `$EB` from 7 to 6 leaves
the lower actor flag and stale word intact, yet removes all
eleven lower commits. Clearing only center HP after queueing
preserves all 44. Moving vertical scroll from 256 to 768 after
queueing keeps 44 attempts and commits none. With a 127-entry
prefix the program reaches capacity after one commit. The
observer rejects that truncated command.

## XSharp comparison

In `XSharp.Enemies.X2/Enemies/Functional` at `999a448e`,
`PararoidS38.UpdateController` first creates the chassis in
the opening's Handoff branch. `PararoidS38Junk.Advance` creates
the component owner there. The native slot already exists
on +18 and reaches a command before Handoff. This timing gap
is independent of the receiver's subtype.

`PararoidS38Components` creates subtypes 2 and 4, admits 6 and
8 for limbs and handles the center separately. The adapter
tag for the center is `$84`. The [compiled constructor check](../../../tools/parity/test_x2_moth_parts_managed.py)
passes 0 and 10 to `PararoidS38ComponentMotion`. Both raise
`ArgumentOutOfRangeException` for `subtype` before loading a
script. The creation order comes from source inspection. The
control exercises the constructor only. It makes no claim about
what the existing art depicts.

For moving poses, direction and the one- and two-update histories
in both deployments see the [receiver controls](../../../tools/parity/test_x2_pararoid_receivers.py).
Run `python tools/parity/native_x2_moth_parts.py` to check this
receipt. With the private USA image and reference directory use
`--private ROOT` to repeat playback and the CPU continuation.
Add `--write` only to regenerate the two public reports.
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
    print("Checked B95 lower receiver, scroll edges and selected command cursor counts.")


if __name__ == "__main__":
    main()
