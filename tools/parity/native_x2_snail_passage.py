"""B72. Cross the gap on stage 06 twice, varying only the final wall jump."""
from copy import deepcopy
from functools import lru_cache
from hashlib import sha256
from itertools import groupby
import json
from pathlib import Path
import sys

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_snail_cliff as cliff

START = (4840, 687, 4712, 559)
COMMON = 295
END = 668
JUMPS = (313, 296)
REPORT = cliff.REPORT.with_name("b72-snail-passage.json")


def buttons(i, jump):
    direction = 0x0100 if 7 <= i < 40 or i >= 155 else 0x0200 if 40 <= i < 103 else 0
    return direction | (0x8000 if any(a <= i < b for a, b in
                        ((51, 75), (152, 177), (271, 295), (jump, jump+24))) else 0)


def section(p, first, end, jump):
    result = []

    def record(q, row):
        slots = tuple((a, q.byte(a+1), q.byte(a+11)) for a in range(0x1D18, 0x1E18, 16) if q.byte(a))
        result.append((row, slots))

    cliff.approach(p, end-first+1, lambda i: buttons(i, jump), first=first, block=0xD98, observe=record)
    return result


@lru_cache(maxsize=1)
def routes():
    p = cliff.position(cliff.settled(cliff.asm.load_game("X2")), START)
    if p.word(0xD98+10) != 0x0351 or p.word(0xD98+12) != 0xFC55:
        raise ValueError("Expected the last block in the third actor slot")
    prefix = section(p, 1, COMMON, JUMPS[0])
    if p.commands != [(0x127, i*16) for i in range(49)]:
        raise ValueError("Unexpected CX4 slide")
    return {jump: prefix + section(deepcopy(p), COMMON+1, END, jump) for jump in JUMPS}


def spans(steps):
    result = []
    for _, group in groupby(enumerate(steps), lambda pair: pair[1]-pair[0]):
        values = [n for _, n in group]
        result.append([values[0], values[-1]])
    return result


def summary(path):
    rows = [r for r, _ in path]

    def changes(field):
        return [[r.number, field(r)] for i, r in enumerate(rows) if not i or field(r) != field(rows[i-1])]

    events = [0x02EB8F, 0x08DF87, 0xE12B, 0x01E0C3]
    io = {f"{pc:06X}": spans(r.number for r in rows if pc in r.events) for pc in events if pc != 0xE12B}
    data = [[vars(row), slots] for row, slots in path]
    positions = [START] + [r.world for r in rows]
    return dict(calls=io, pulseCount=sum(0xE12B in r.events for r in rows),
                maxAbsCameraStep=[max(abs(b[i]-a[i]) for a, b in zip(positions, positions[1:])) for i in (2, 3)],
                health=changes(lambda r: r.player[1]), door=changes(lambda r: r.door[1]),
                requestedMaximumY=changes(lambda r: r.requested[3]),
                bottomReached=next(r.number for r in rows if r.world[3] == 512),
                rightReached=next(r.number for r in rows if r.world[2] == 5120),
                end=rows[-1].world,
                visitsSha256=sha256(json.dumps(data, sort_keys=True, separators=(",", ":")).encode()).hexdigest())


def render(paths):
    report = dict(schema=1, game="X2", stage=6, sha1=cliff.asm.REVISIONS["X2"], case="B72",
                  source="controlled approach from left ledge", start=START, shared=COMMON, visits=END,
                  wallJump={str(jump): summary(paths[jump]) for jump in JUMPS})
    return json.dumps(report, indent=2) + "\n"


if __name__ == "__main__":
    print(render(routes()), end="")
