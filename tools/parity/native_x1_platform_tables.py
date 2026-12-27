"""X1 Hover Platform and Turn Cannon record consumers from controlled camera entries."""
import argparse
from copy import deepcopy
import csv
from functools import lru_cache
from hashlib import sha1, sha256
import json

import annotated_routines as asm
import native_object_programs as programs
import native_placements as placements
import test_x1_stage_admission as entry
from test_x1_anglerge import STOP, _require
from test_x1_bank82_successors import select
from test_x1_bank83_riders import ACTOR, SMALL, level
from test_x1_bee_capacity import Reads


DEST = asm.ROOT / "docs/parity/native-x1-platform-tables"
BASE, MOUNT, SHOT = ACTOR, ACTOR+64, 0x1428
FIRST, AFTER = 0x86CA3F, 0x86CA9C
STOP_AT = (*STOP, 0x8087A2)
SETS = {6: 4, 7: 8, 10: 4}
PATHS = {0: (6, 52), 1: (6, 50), 0x80: (7, 39)}
# Half-open ranges. The two horizontal shot positions have no upside-down adjustment.
READS = (
    (0xCA3F, 0xCA43, "platform rider"),
    (0xCA44, 0xCA49, "platform terrain"),
    (0xCA49, 0xCA4D, "secondary rider test"),
    (0xCA4D, 0xCA51, "cannon body"),
    (0xCA57, 0xCA5B, "shot contact"),
    (0xCA5C, 0xCA64, "horizontal shot origins"),
    (0xCA6C, 0xCA7C, "diagonal shot origins"),
    (0xCA7C, 0xCA9C, "smoke origins"),
)


@lru_cache(maxsize=1)
def _directory(image):
    _require(sha1(image).hexdigest() == asm.REVISIONS["X1"], "Unrecognized X1 image")
    return placements.decode_directory(image, placements.DIRECTORIES["X1"]), programs.catalogue("X1", image)


@lru_cache(maxsize=3)
def _area(image, stage):
    directory, sets = _directory(image)
    p = level(image, stage)
    p.put(0x0BC8, 0xA552, 2)
    p.run(0x80DB70, limit=4000)
    p.run(0x80DB87, limit=30000)
    p.run(0x80E60D, limit=2000)
    # Use only the metadata bytes for a set containing resource $87.
    # The preceding object-set crossings and uploads are outside the test.
    objects, _ = programs.probe_set("X1", image, sets, stage, SETS[stage])
    for address, value in objects.writes:
        if 0x7F8200 <= address < 0x7F8400:
            p.put(address, value)
    return p, directory[stage][2]


def admit(image, stage, index):
    base, records = _area(image, stage)
    p = deepcopy(base)
    row = records[index]
    claimed = entry._right(p, records, (row.column-8)*32, row.y-122, row.x-128)
    _require(row.kind == 3 and row.selector in (22, 23) and (index, BASE) in claimed, "Wrong placement")
    return p, row, claimed


def start(image, kind):
    p, row, claimed = admit(image, *PATHS[kind])
    _require(claimed == [(row.index, BASE)], "Unexpected concurrent marker")
    if kind & 128:
        _require((row.selector, row.parameter) == (22, 129), "Unexpected platform")
    else:
        _require((row.selector, row.parameter) == (23, kind), "Unexpected fixed cannon")
    entry.layers._camera(p, row.x-128, row.y-96, row.x-95)
    p.put(0xBB0, row.y+70, 2)
    return p, row, MOUNT if kind & 128 else BASE


def visit(p, t, slot=BASE):
    """Single real actor dispatch. No shot or effect pass."""
    select(p, slot)
    entry._clear_lists(p)
    p.put(0xB9C, t & 255)
    end = {22: 0x80FA39, 23: 0x80FA3E}[p.byte(slot+10)]
    p.run(0x80D546, stop=STOP_AT, limit=18000)
    _require((p.pc, p.m, p.ix, p.db, p.s) == (end, 8, 8, 0x86, 0x1FF), "Bad actor return")


def _shot(p, slot):
    """Run one of the two shot handlers directly at D=slot."""
    call = {19: 0x83A652, 39: 0x83AE3F}[p.byte(slot+10)]
    select(p, slot)
    entry._clear_lists(p)
    p.run(call, stop=STOP_AT, limit=5000)
    _require(p.pc not in STOP_AT and (p.m, p.ix, p.db, p.s) == (8, 8, 0x86, 0x1FF), "Bad shot return")


def _relative(p, slot, c):
    return [p.word(slot+5)-p.word(c+5), p.word(slot+8)-p.word(c+8)]


def _snapshot(p, c):
    return [p.byte(c), p.byte(c+1), p.byte(c+2), p.byte(c+15), p.byte(c+19), p.word(c+20),
            p.byte(c+23), p.byte(c+57), p.byte(BASE+54) if c == MOUNT else 0]


def fixture_digest(data):
    """Hash the tracked CSV using Git newlines, independent of core.autocrlf."""
    return sha256(data.replace(b"\r\n", b"\n")).hexdigest()


def _cycle(image, kind, seen):
    """Run the mounted $80 from $07 and the inverted fixed $01 from $06."""
    p, row, c = start(image, kind)
    path = asm.ROOT / "XSharp.Tests/Fixtures/TurnCannon" / f"turn-cannon-original-{kind:02x}.csv"
    with path.open(newline="") as f:
        rows = csv.reader(f)
        next(rows)
        expected = [list(map(int, r)) for r in rows]
    mounted = c == MOUNT
    changes, bursts, samples = [], [], []
    previous = None
    for t in range(1, 192):
        with Reads(p, FIRST, AFTER) as reads:
            if mounted:
                visit(p, t)
            visit(p, t, c)
        seen.extend(reads)
        got = [t-1, *_snapshot(p, c)]
        _require(got == expected[t-1], f"Cycle differs from {path.name} at visit {t}")
        samples.append(got)
        if mounted:
            _require((p.byte(BASE+53), p.word(BASE+51), p.word(c+51), p.byte(c+11)) ==
                     (1, c, BASE, kind), "Broken platform link")
            _require(_relative(p, c, BASE) == [0, -17], "Incorrect mount position")
            state = p.word(BASE+26), p.byte(BASE+54)
            if state != previous:
                changes.append(dict(visit=t, x=p.word(BASE+5), fraction=p.byte(BASE+4),
                                    velocity=(state[0] ^ 0x8000)-0x8000, pause=state[1]))
                previous = state
        if 0x879A28 in p.trace or 0x879A5D in p.trace:
            n = len(bursts)
            shot, smoke = SHOT+128*n, SMALL+64*n
            _require([p.byte(shot+j+10) for j in (0, 64)] == [39 if not n else 19]*2, "Wrong shot")
            _require([p.byte(smoke+j+10) for j in (0, 32)] == [9]*2, "Wrong smoke")
            bursts.append(dict(visit=t, marker=p.byte(c+15), shotID=f"{p.byte(shot+10):02X}",
                               shots=[_relative(p, shot+j, c) for j in (0, 64)],
                               smoke=[_relative(p, smoke+j, c) for j in (0, 32)],
                               sourceReads=[asm.label(a) for _, a in reads if a >= 0x86CA5C]))
    _require([b["visit"] for b in bursts] == [82, 191], "Unexpected marker order")
    stage, index = PATHS[kind]
    return dict(stage=f"{stage:02X}", marker=index, address=asm.label(row.address),
                fileOffset=f"{asm.offset(row.address):06X}", parameter=f"{row.parameter:02X}",
                cannon=f"{kind:02X}", set=SETS[stage], origin=[row.x, row.y], changes=changes,
                visits=len(samples), fixture=path.name, sha256Fixture=fixture_digest(path.read_bytes()),
                bursts=bursts)


def launch(image, mode):
    """A fixed cannon and one explicit paired constructor, with the camera re-centered."""
    _require(mode in ("flat", "up", "down"), "Unknown launch mode")
    p, row, c = start(image, int(mode == "down"))
    entry.layers._camera(p, row.x-128, row.y-112, row.x-96)
    visit(p, 1, c)
    select(p, c)
    p.run(0x879A26 if mode == "flat" else 0x879A5B, stop=STOP_AT, limit=3000)
    _require(p.pc in (0x879A5A, 0x879A8F), "Launch failed")
    _require([p.byte(SHOT+i+10) for i in (0, 64)] == [19 if mode == "flat" else 39]*2, "Missing shots")
    return p


def _contacts(image, seen):
    """Off-axis player checks for the fixed cannon and its active shot."""
    p = launch(image, "flat")
    p.put(0xC32, 0)
    p.put(0xBB6, 0x81)
    for slot in (BASE, SHOT):
        p.put(0xBAD, p.word(slot+5), 2)
        p.put(0xBB0, p.word(slot+8)+60, 2)
        with Reads(p, FIRST, AFTER) as log:
            if slot == BASE:
                visit(p, 2)
            else:
                _shot(p, slot)
                _shot(p, slot)
        _require(0x849C0E in p.trace and p.byte(slot), "No body comparison")
        seen.extend(log)


def _direct_control(image):
    """Y=$08/$0C has no producer in the two horizontal calls at $87:9A31/$87:9A49."""
    p, row, _ = start(image, 0)
    visit(p, 1)
    starts = []
    with Reads(p, FIRST, AFTER) as reads:
        for y in (8, 12):
            select(p, BASE)
            p.run(0x879A26, stop=(0x879A31,))
            _require(p.pc == 0x879A31 and p.ix == 16 and p.y == 0, "Expected a fresh horizontal call")
            p.y = y
            p.run(0x879A31, stop=(0x879A34,))
            _require(p.pc == 0x879A34, "Constructor did not return")
            starts.append(dict(y=y, offset=_relative(p, p.x, BASE), vx=(p.word(p.x+26)^0x8000)-0x8000))
            p.run(0x879A58)
    _require(sorted(a for _, a in reads) == list(range(0x86CA64, 0x86CA6C)), "Unexpected control reads")
    return starts


def report(image):
    seen = []
    runs = [_cycle(image, kind, seen) for kind in (0x80, 1)]
    _contacts(image, seen)
    sources = {a for _, a in seen}
    spans = []
    for lo, hi, role in READS:
        a, b = 0x860000+lo, 0x860000+hi
        pcs = sorted({asm.label(pc) for pc, addr in seen if a <= addr < b})
        _require(pcs and set(range(a, b)) <= sources, f"Incomplete read for {role}")
        spans.append(dict(role=role, fileOffset=f"{asm.offset(a):06X}", readers=pcs,
                          **asm.receipt(image, a, b-a)))
    _require(sources == {0x860000+s for a, b, _ in READS for s in range(a, b)}, "Unexpected extra read")
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], runs=runs, cpuBytes=len(sources),
                ranges=spans, artificialHorizontalY=_direct_control(image))


def documents(data):
    lines = [
        "# X1 Hover Platform and Turn Cannon table reads", "",
        f"X1 USA 1.0, SHA-1 `{data['romSha1']}`. The native camera scanner admits the original marker with "
        "an otherwise empty actor pool. The setup loads the original foreground and object metadata for "
        "the indicated set. It then holds the camera at marker X minus 128 and Y minus 96, sets player "
        "`+$8A` to one and executes only the platform and cannon slots. The fixtures use the same image "
        "and a controlled intro scene. Their frame zero corresponds to visit one here.", "",
        "| Stage | Marker | Bus | File | Set | Origin | Parameter | Cannon | Visits matching stored trace |",
        "| --- | ---: | --- | --- | ---: | --- | --- | --- | ---: |",
    ]
    for run in data["runs"]:
        lines.append(f"| `{run['stage']}` | {run['marker']} | `{run['address']}` | `{run['fileOffset']}` | "
                     f"{run['set']} | {tuple(run['origin'])} | `${run['parameter']}` | `${run['cannon']}` | "
                     f"{run['visits']} |")
    lines += [
        "",
        "Both controlled entries match the first 191 rows of their Snes9x fixtures in "
        "[XSharp.Tests](../../../XSharp.Tests/Fixtures/TurnCannon), including the first two bursts. "
        "The mounted trace also compares the platform pause byte. The fixed cannon has no parent, "
        "so that column is zero. No new emulator input was used.", "",
        "## Mounted motion", "",
        "Slot `$0E68` creates `$0EA8` at the platform integer X and Y minus 17. "
        "On the creation visit the cannon already runs. Later visits dispatch the platform first. "
        "The following rows record every velocity or pause change after both slots, with X in pixels, "
        "fraction in 1/256 pixel and signed velocity in 1/256 pixel per visit.", "",
        "| Visit | X | Fraction | Velocity | Pause |",
        "| ---: | ---: | ---: | ---: | ---: |",
    ]
    for r in data["runs"][0]["changes"]:
        lines.append(f"| {r['visit']} | {r['x']} | {r['fraction']} | {r['velocity']} | {r['pause']} |")
    lines += [
        "",
        "## Launch offsets", "",
        "The test holds children in their slots without dispatching them. All pairs below are signed "
        "integer offsets from the current cannon center. The [observations](x1.json) include each "
        "burst's indexed reads in execution order.", "",
        "| Cannon | Visit | Marker | Shot ID | Projectiles | Smoke |",
        "| --- | ---: | ---: | --- | --- | --- |",
    ]
    for run in data["runs"]:
        for r in run["bursts"]:
            shots, smoke = (" and ".join(str(tuple(x)) for x in r[k]) for k in ("shots", "smoke"))
            lines.append(f"| `${run['cannon']}` | {r['visit']} | {r['marker']} | `${r['shotID']}` | "
                         f"{shots} | {smoke} |")
    lines += [
        "", "## CPU receipts", "",
        "Separate fixed-cannon and active-shot checks clear `$0C32` and place a visible player at the same "
        "X and 60 pixels below each slot. The resulting vertical misses examine the complete four-byte "
        "contact records. The script only records bytes fetched by the listed instructions.", "",
        "| Bus | File | Size | Consumer | Instructions |",
        "| --- | --- | ---: | --- | --- |",
    ]
    for r in data["ranges"]:
        pcs = ", ".join(f"`{pc}`" for pc in r["readers"])
        lines.append(f"| `{r['address']}` | `{r['fileOffset']}` | {r['length']} | "
                     f"{r['role']} | {pcs} |")
    lines += [
        "",
        f"These paths read {data['cpuBytes']} distinct bytes in `$86:CA3F..CA9B`. "
        "They do not read `$CA43`, `$CA51..CA56` or `$CA5B`. The horizontal shot path at "
        "`$87:9A90` sees Y zero and four even for an inverted cannon. The smoke helper adds eight "
        "for that orientation. A separate control forces Y eight and twelve at the first shot constructor. "
        "Those calls read `$CA64..CA6B` and both choose positive X velocity, even for the negative "
        "origin offset. No ordinary producer for those indices was found. The eight injected bytes "
        "stay outside `ranges`.", "",
        "## Reproduction", "",
        "Set `XSHARP_TEST_ROM_X1` to the approved image.", "",
        "```sh",
        "python -B tools/parity/native_x1_platform_tables.py --write",
        "python -B tools/parity/native_x1_platform_tables.py",
        "python -B -m unittest discover -s tools/parity -p test_x1_platform_tables.py",
        "```", "",
    ]
    return {"README.md": "\n".join(lines), "x1.json": json.dumps(data, indent=2)+"\n"}


def _signed(word):
    return (word ^ 0x8000)-0x8000


def flight(image, mode):
    """Paired shots in a centered 256 by 224 viewport. Positive Y points down."""
    p = launch(image, mode)
    c, left, top = BASE, p.word(0x1E4D), p.word(0x1E50)
    _require((p.word(c+5)-left, p.word(c+8)-top) == (128, 112), "Unexpected cannon origin")
    samples = []
    for i, s in enumerate((SMALL, SMALL+32)):
        _require((p.byte(s), p.byte(s+10)) == (1, 9), "Missing smoke")
        samples.append([-2, i, 0, 0, p.word(s+5)-left, p.word(s+8)-top, 256, 224])
    timer = 57 if mode == "flat" else 56
    for tick in range(-1, 101):
        for i, s in enumerate((SHOT, SHOT+64)):
            if tick > 0 and p.byte(s):
                p.put(0x0B9C, tick)
                _shot(p, s)
            if not p.byte(s):
                samples.append([tick, i, 0, 0, 0, 0, 0, 0])
                continue
            if tick > 0:
                _require(p.byte(s+timer) == 97-tick, "Shot lifetime differs")
            x = 256*(p.word(s+5)-left)+p.byte(s+4)
            y = 256*(p.word(s+8)-top)+p.byte(s+7)
            samples.append([tick, i, 1, s, x, y, _signed(p.word(s+26)), -_signed(p.word(s+28))])
    return samples


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true", help="Refresh the CPU table receipts")
    args = parser.parse_args()
    data = report(asm.load_game("X1"))
    asm.verify(documents(data), DEST, args.write)
    print(f"Verified {data['cpuBytes']} CPU bytes in {len(data['ranges'])} ranges.")


if __name__ == "__main__":
    main()
