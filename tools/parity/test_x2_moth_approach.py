"""X2 USA coupled first and second stored shots on the stage 01 foreground.

Join the player at the first airborne action. Bring up both hanging enemies
and Disk Boy before that join. Hold the ordinary controls across 61 admitted
main calls. No interrupt service, elapsed frame numbers or captured pacing.
"""
import os
from pathlib import Path
import unittest

from annotated_routines import load_game
from native_placements import DIRECTORIES, decode_directory
from native_probe import M, Probe, X
from test_x2_airborne_buster_work import PLAYER, PlayerTrace, player
from test_x2_airborne_search import launch, scan, clocks
from test_x2_disk_boy_ascent import reset


ROOT = Path(__file__).resolve().parents[2] / "XSharp.Tests/Fixtures/Armor"
BOY, FRONT, BACK, SHIELD = 0xD18, 0xD58, 0xD98, 0xDD8
FRAGMENTS = range(0x1838, 0x18F8, 32)


def place(p, events, index, d):
    event = events[index]
    assert event.kind == 3 and event.parameter == 0
    p.put(d, 1)
    p.put(d + 5, event.x, 2)
    p.put(d + 8, event.y, 2)
    p.put(d + 10, event.selector)
    p.put(d + 12, 0xFA02 + 5 * index, 2)


def approach(image):
    p = launch(image)
    first = player(image, script=0xA3F3, ticks=2, charge=0, buttons=0x8100,
                   vx=885, vy=1363, x=159011, y=223521)
    for a in range(PLAYER, PLAYER + 240):
        p.put(a, first.byte(a))
    p.put(PLAYER + 2, 0x4E)
    p.put(PLAYER + 3, 0)
    p.put(PLAYER + 0x8E, 2)
    p.put(PLAYER + 0x31, 0x9609, 2)
    p.put(PLAYER + 0x2F, 8)
    for a, value in ((0x1E5D, 493), (0x1E60, 760), (0x1E9D, 246), (0x1EA0, 380)):
        p.put(a, value, 2)
    p.put(0x9CC, 34)
    p.put(0x7F8300 + p.byte(0x6A36E), 43)

    # Keep the starting decision bands explicit. The earlier approach to
    # these placements is a setup control, outside the 61 player visits.
    events = decode_directory(image, DIRECTORIES["X2"])[1][2]
    place(p, events, 3, FRONT)
    place(p, events, 4, BACK)
    for i in range(34):
        if i == 2:
            place(p, events, 5, BOY)
        reset(p)
        p.put(PLAYER + 5, 576 if i < 14 else 586 if i < 28 else 612, 2)
        p.run(0xD1C1, limit=40000)
        p.d = 0
        p.p |= M | X
        p.run(0xD008, limit=40000)
    p.put(PLAYER + 5, 621, 2)
    # With one ordinary draw per visit, this is the predecessor of
    # the observed $79B9 drop. No further seed is written by the test.
    p.put(0x9D6, 0x6BAA, 2)
    return p


def advance(p, pad):
    p.run(0x08CB42)
    reset(p)
    old = p.word(PLAYER + 0x36)
    p.put(PLAYER + 0x36, pad, 2)
    p.put(PLAYER + 0x3A, pad & ~old, 2)
    p.run(0xCE75, stop={0xCF49}, limit=60000)
    assert p.pc == 0xCF49


def visits(image):
    p = approach(image)
    i = 0
    for count, pad in ((15, 0x8100), (6, 0x8000), (5, 0x8100), (6, 0x8000),
                       (6, 0x8100), (7, 0x100), (16, 0xC100)):
        for _ in range(count):
            advance(p, pad)
            i += 1
            yield i, p


def intervals(p, costs, start):
    return [sum(costs[k:p.trace.index(start + 4, k) + 1]) for k, pc in enumerate(p.trace) if pc == start]


def signed(p, address):
    return (p.word(address) ^ 32768) - 32768


def position(p, address):
    return p.word(address + 1) * 256 + p.byte(address)


def scheduler(image, requested):
    """First slot through arrival at $812B, with or without a new object request."""
    p = Probe(image, db=6, m=8, ix=8)
    p.trace = PlayerTrace(p)
    p.x = 0x10
    if requested:
        for a, v in ((0x40, 0x101), (0x42, 0xAD38), (0x46, 0x017F), (0x1FAD, 1), (0x1F18, 12)):
            p.put(a, v, 2)
    p.run(0x810A, stop={0x812B})
    assert p.pc == 0x812B
    if requested:
        assert (p.byte(0x98), p.word(0x40), p.word(0x90), p.word(0x92), p.byte(0xF5)) == (
            0x36, 0x102, 0x101, 0xB25E, 1)
    work = clocks(p)
    end = p.trace.index(0x8118)
    assert sum(work[:end]) == (2276 if requested else 100)
    assert sum(work[end:]) == 1008
    taken = {"BEQ", "BNE", "BRA"}
    elapsed = 0
    for (item, _, _), following, cost in zip(p.trace.operations, p.trace[1:] + [p.pc], work, strict=True):
        elapsed += cost
        idle = (item.mnemonic in ("XBA", "RTS", "REP", "SEP") or cost == 14 or
                (item.mnemonic in taken and following != item.bus + 2))
        sample = elapsed - (6 if idle else 8)
        yield f"{int(requested)},{item.bus:04X},{following:04X},{sample},{elapsed},{int(cost == 14)}"


def scheduler_table(image):
    return ["requested,pc,next,sample,end,implied",
            *scheduler(image, False), *scheduler(image, True)]


def controls(image):
    main = ["visit,main,player,seed,descriptor,charge,trigger,x256,y256,cameraX,cameraY,bgX,bgY,body,"
            "shield,reploid,script,ticks,pose,flags,qE8,qE9,qEA,qEB,qEC,qED,search"]
    debris = ["visit,slot,intrinsic,counter,x256,y256,vx,vy,script,ticks,frame,flags,queued"]
    for visit, p in visits(image):
        if visit <= 47:
            p.d = 0
            p.p |= M | X
            scan(p)
            if visit == 39:
                assert [p.word(s + 12) for s in (0x1818, 0x1D18, 0x1D28)] == [0xFA25, 0xFA2A, 0xFA2F]
            continue
        costs = clocks(p)
        body, = intervals(p, costs, 0xFDC7)
        shield, = intervals(p, costs, 0xFDCC)
        reploid, = intervals(p, costs, 0xFCB3)
        fragments = intervals(p, costs, 0xF7AE)
        # $D008 receives the new camera, after the enemy and item passes.
        assert [s for s in range(0x1818, 0x1D18, 32) if p.byte(s)] == [0x1818, *FRAGMENTS]
        assert p.byte(0x1822) == 0x3B
        assert intervals(p, costs, 0xF7FE) == [104 + 540]
        queued = [p.word(0x780 + 2 * k) for k in range(p.byte(0xEA))]
        for d, c in zip(FRAGMENTS, fragments, strict=True):
            assert p.byte(d + 10) == 0x2B
            values = [visit, d, c - 104, p.byte(d + 16), position(p, d + 4), position(p, d + 7),
                      signed(p, d + 26), signed(p, d + 28), p.word(d + 20), p.byte(d + 19),
                      p.byte(d + 23), p.byte(d + 15), int(d in queued)]
            debris.append(",".join(map(str, values)))
        # The shield keeps the low visibility bit of its last draw.
        # Only the owner is submitted, before the alternating fragments.
        assert [d for d in queued if d >= BOY and d < 0x10D8] == [BOY]
        assert p.byte(SHIELD + 14) == 1
        assert p.word(0x7C0 + 2 * (p.byte(0xEB) - 1)) == BACK
        values = [visit, sum(costs), sum(costs[p.trace.index(0xCEA4):p.trace.index(0xCEA8)]),
                  p.word(0x9D6), p.word(PLAYER + 32), p.byte(PLAYER + 87), p.byte(PLAYER + 0xA5),
                  position(p, PLAYER + 4), position(p, PLAYER + 7),
                  *(p.word(a) for a in (0x1E5D, 0x1E60, 0x1E9D, 0x1EA0)),
                  body, shield, reploid, p.word(BACK + 20), p.byte(BACK + 19), p.byte(BACK + 23),
                  p.byte(BACK + 15), *(p.byte(a) for a in range(0xE8, 0xEE))]
        p.d = 0
        p.p |= M | X
        values.append(scan(p))
        main.append(",".join(map(str, values)))
    return main, debris


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the X2 USA image")
class MothApproach(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_first_shot_releases_the_support_and_the_drop_precedes_the_hop(self):
        samples = (ROOT.parents[2] / "docs/parity/x23-movies/neons.csv").read_text().splitlines()
        early = {int(f[2]) - 428: f for line in samples if (f := line.split(","))[0] == "x2"
                 and 428 < int(f[2]) <= 483}
        self.assertEqual(44, len(early))
        for visit, p in visits(self.image):
            if visit in early:
                actual = [p.byte(PLAYER + 2), p.byte(PLAYER + 3),
                          position(p, PLAYER + 4), position(p, PLAYER + 7),
                          signed(p, PLAYER + 26), signed(p, PLAYER + 28),
                          p.word(PLAYER + 20), p.byte(PLAYER + 19)]
                self.assertEqual([int(early[visit][k]) for k in (4, 5, 6, 7, 8, 9, 11, 12)],
                                 actual, visit)
            if visit == 6:
                self.assertEqual((4, 0), (p.byte(BACK + 2), p.byte(BACK + 3)))
            elif visit == 9:
                self.assertEqual((4, 0, 128), tuple(p.byte(FRONT + k) for k in (2, 3, 39)))
            elif visit == 10:
                self.assertEqual(8, p.byte(FRONT + 39))
            elif visit == 14:
                self.assertEqual((4, 0, 128), tuple(p.byte(FRONT + k) for k in (1, 2, 39)))
            elif visit == 15:
                self.assertEqual((0x79B9, 2), (p.word(0x9D6), p.byte(0x1818 + 10)))
            elif visit == 16:
                self.assertEqual((0x2F44, 0, 128), (p.word(0x9D6), p.byte(FRONT), p.byte(FRONT + 7)))
                self.assertEqual([0x2B] * 6, [p.byte(d + 10) for d in FRAGMENTS])
            elif visit == 29:
                self.assertEqual((0xCB27, 6, 2), (p.word(0x9D6), p.byte(BOY + 2), p.byte(BOY + 3)))
            elif visit == 47:
                self.assertEqual((0xB045, 1, 16, 2), (p.word(PLAYER + 32), p.byte(PLAYER + 0x57),
                                                     p.byte(PLAYER + 0x80), p.byte(PLAYER + 0xA5)))
                self.assertEqual((565, 723), (p.word(0x1E5D), p.word(0x1E60)))
                self.assertEqual((0x7015, 81), (p.word(0x9D6), p.byte(0x9CC)))
            elif visit == 55:
                self.assertEqual((0xB045, 9, 10), (p.word(PLAYER + 32), p.byte(PLAYER + 0x57), p.byte(PLAYER + 0xA5)))
        self.assertEqual(61, visit)

    def test_new_graphics_request_and_inactive_slot_scan(self):
        path = ROOT / "x2-object-slot-samples.csv"
        self.assertEqual(path.read_text().splitlines(), scheduler_table(self.image))

    def test_tracer_marker_checks_outer_camera_bounds_before_its_link(self):
        p = launch(self.image)
        d = 0x1818
        for x, y, base in ((-64, -64, 540), (319, 287, 540), (-65, 0, 688), (320, 0, 688),
                           (0, -65, 836), (0, 288, 836)):
            for link in (0, 0xFA25):
                p.d = d
                p.p |= M | X
                p.put(d, 1)
                p.put(d + 5, p.word(0x1E5D) + x, 2)
                p.put(d + 8, p.word(0x1E60) + y, 2)
                p.put(d + 10, 0x3B)
                p.put(d + 12, link, 2)
                p.trace.clear()
                p.run(0x018A95)
                self.assertEqual(int(base == 540), p.byte(d))
                self.assertEqual(base + (148 if link and base != 540 else 0), sum(clocks(p)))

    def test_main_intervals_and_individual_fragment_submissions(self):
        for rows, suffix in zip(controls(self.image), ("main", "fragments"), strict=True):
            reference = ROOT / ("x2-moth-approach-" + suffix + ".csv")
            self.assertEqual(reference.read_text().splitlines(), rows)
