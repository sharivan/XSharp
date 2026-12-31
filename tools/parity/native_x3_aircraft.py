"""B356–359. X3 USA intro pose requests, part priority, palette and facing controls."""

from dataclasses import dataclass, replace

import annotated_routines as asm
from linux_movie_audit import require
from native_obj_order import Submission, address, project
import native_pose_programs as poses
from native_probe import Probe
from native_x3_object_order import Command, execute
from native_x3_object_pixels import opaque_points

X, ZERO, SABER = 0x09D8, 0x0CC8, 0x10D8
PAL = {X: 0x0CA400, ZERO: 0x0CB580, SABER: 0x0CB5A0}
BUILD = 0x0CA460  # FlightSaber at XSharp 79557df3.
CASES = (
    (X, "05:CE45", 0x00, 0x62, 0, (25, 39, 40, 41, 46, 35, 36, 27, 0)),
    (SABER, "05:E6E0", 0x50, 0x3E, 0x28, tuple(range(7, 14))),
    (ZERO, "05:D6A8", 0x4A, 0x3C, 0x30, (0, 99)),
)


@dataclass(frozen=True)
class Cell:
    actor: Submission
    assembly: int
    transfer: str
    source_pose: int
    rows: tuple
    parts: int
    opaque: int
    overlaps: int
    indices: tuple
    changed: int
    two_greys: int


def initialize(image, marker=0x40):
    """Real owner initialization, then isolated airborne dispatch on a free pool."""
    p = Probe(image, db=6, d=ZERO)
    p.put(0x1E5D, 2338, 2)
    p.put(0x1E60, 256, 2)
    p.run(0x03A85C)
    require((p.db, p.m, p.ix, p.word(ZERO+5), p.word(ZERO+8), p.byte(ZERO+17),
             p.trace.count(0x01804A), p.byte(0xA1)) == (6, 8, 8, 2594, 480, 0x3C, 2, 1),
            "Different owner initialization")
    require(bytes(p.byte(0x4C0+i) for i in range(64)) == asm.read(image, PAL[ZERO], 64),
            "Different palette requests")
    p.put(ZERO+15, marker)
    p.run(0x03A926, stop=(0x03A95F, 0x03A964))
    return p


def project_cell(image, actor, table, source, rows):
    vram, valid = bytearray(65536), bytearray(65536)
    for _, dest, size, lo, bank in rows:
        vram[2*dest:2*dest+size] = asm.read(image, bank << 16 | lo, size)
        valid[2*dest:2*dest+size] = bytes([1])*size
    cmd = Command(0, 0, (0, 0), 16, (actor,), (0,), 0, 0)
    parts = execute(image, cmd)
    points = opaque_points(parts, vram, valid)
    first = {xy: seq[0][1] & 15 for xy, seq in points.items()}
    if actor.owner == X:
        # Repeating the same body with only H cleared keeps lower-numbered parts first.
        plain = project("X3", image, (replace(actor, attr=actor.attr ^ 64),), (0, 0), 16)
        other = opaque_points(plain, vram, valid)
        require(first == {(255-x, y): seq[0][1] & 15 for (x, y), seq in other.items()},
                "Not an exact reflection about the anchor")
        changed = sum(xy not in other or other[xy][0][1] & 15 != i for xy, i in first.items())
    elif actor.owner == SABER:
        changed = sum(asm.read(image, PAL[SABER]+2*i, 2) != asm.read(image, BUILD+2*i, 2)
                      for i in first.values())
    else:
        changed = 0  # Replaced below using the preceding idle assembly.
    return (Cell(actor, address("X3", image, actor), table["targets"][actor.pose], source, rows,
                 len(parts), len(points), sum(len(seq) > 1 for seq in points.values()),
                 tuple(sorted(set(first.values()))), changed,
                 sum(i in (1, 13) for i in first.values()) if actor.owner == X else 0), first)


def measure(image):
    p = initialize(image)
    require((p.pc, p.m, p.ix, p.x, p.word(SABER+10), p.byte(SABER+17), p.byte(SABER+24),
             p.byte(SABER+60), p.byte(0x1F44)) == (0x03A95F, 8, 16, SABER, 0x8202, 0x3E, 40, 7, 7),
            "Different child allocation or attributes")
    data = poses.catalogue("X3", image)
    cells = {}
    for owner, key, group, attr, page, indices in CASES:
        table, = [t for t in data["tables"] if t["address"] == key]
        source = rows = idle = None
        for i in indices:
            poses.probe(image, data, table, i, page=page)
            if records := data["lists"][table["targets"][i]]:
                source, rows = i, tuple(poses.expected(records, page=page))
            require(rows, "No preceding transfer")
            actor = Submission(owner, "fixed" if owner == X else 0, 128, 112, attr, group, i, page)
            cell, points = project_cell(image, actor, table, source, rows)
            if owner == ZERO:
                if idle is None:
                    idle = points
                require(idle.keys() == points.keys(), "Different speaking silhouette")
                cell = replace(cell, changed=sum(idle[xy] != v for xy, v in points.items()))
            cells[owner, i] = cell
    return cells


def speech(image, signals):
    """Select $87 once, then feed only the three bytes seen before each actor visit."""
    p = Probe(image, db=6, d=ZERO)
    p.put(0x1E5D, 2338, 2)
    p.put(0x1E60, 256, 2)
    p.run(0x03A85C)
    p.put(ZERO+2, 12)
    p.put(0xA4, 0, 2)
    p.put(0x1F38, 0)
    p.run(0x03A99D, stop=(0x02D636,))

    def snapshot():
        require((p.pc, p.db, p.m, p.ix, p.byte(ZERO+60)) == (0x02D636, 6, 8, 8, 60),
                "Different submit state or wait counter")
        return (p.byte(ZERO+2), p.byte(ZERO+15), p.byte(ZERO+19), p.word(ZERO+20),
                p.byte(ZERO+23), p.trace.count(0x04B94A))

    output = [snapshot()]
    for latch, visible, mouth in signals:
        require(p.byte(ZERO+2) == 14, "Wait already ended")
        p.put(0x1F3F, latch)
        p.put(0x1F50, visible)
        p.put(0x1F51, mouth)
        p.run(0x03BAD1, stop=(0x02D636,))
        output.append(snapshot())
    return output
