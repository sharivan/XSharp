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


def entrance_palette(image):
    """Execute the actual CP0 preload, READY and first 39 player dispatches."""
    from test_ready_palette_dispatch import x2
    from test_x2_crab_rematch import play

    for n, boot in enumerate(x2(image, 1)):
        assert not boot.byte(0x1818)
    assert n == 164 and boot.word(0x1E60) == 512
    for tick in range(1, 40):
        play(boot)
        assert boot.byte(PLAYER + 1) == 2 and boot.byte(0x9CC) == tick
        if tick < 37:
            assert not boot.byte(0x1818)
        else:
            assert boot.word(0x1E60) == 632 + (tick - 37) * 8
            assert boot.byte(0x1819) == (tick - 37) * 2
            assert (boot.word(0x1822), boot.word(0x1824)) == (0x2033, 0xFA07)
    assert (boot.word(0x182C), boot.byte(0x182B)) == (0x8128, 12)

    # The paired player count gives 240 active samples at 428 (189..428).
    # Carry only the palette actor across the gap. During these calls X
    # stays inside its activation window and no palette pause is requested.
    # The final 34 of those 240 calls are in approach().
    for _ in range(40, 207):
        boot.d = 0x1818
        boot.p |= M | X
        boot.put(0xA1, 0)
        boot.run(0x01F1BB)
    return boot


def approach(image, with_palette=False):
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
    p.put(0x9CC, 240 if with_palette else 34)
    p.put(0x7F8300 + p.byte(0x6A36E), 43)

    # Keep the starting decision bands explicit. The earlier approach to
    # these placements is a setup control, outside the 61 player visits.
    events = decode_directory(image, DIRECTORIES["X2"])[1][2]
    place(p, events, 3, FRONT)
    place(p, events, 4, BACK)
    if with_palette:
        boot = entrance_palette(image)
        # Reserve $1818 before either support takes ownership of a slot.
        for a in range(0x1818, 0x1838):
            p.put(a, boot.byte(a))
        for a in (0x1E66, 0x1E68, 0x1E6A, 0x1E6C, 0x1E6E, 0x1E70, 0x1E78, 0x1E7E):
            p.put(a, boot.word(a), 2)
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


def visits(image, with_palette=False, stored=False):
    p = approach(image, with_palette)
    if stored:
        # First airborne shot, before either stock has been released.
        # $09CC was already $8F at the start of the recording. It stays
        # put through READY. Preserve the six vacant slots' low Y bytes.
        p.put(0x9CC, (0x8F + 240) & 255)
        for offset, value in ((0x50, 255), (0x52, 8), (0x53, 1), (0x57, 200), (0x58, 0),
                              (0x5A, 1), (0x5B, 1), (0x7F, 2), (0x80, 12), (0x82, 6)):
            p.put(PLAYER + offset, value)
        for base, count, stride in ((0x10D8, 9, 64), (0xB48, 12, 32)):
            for address in range(base, base + count * stride, stride):
                p.put(address + 4, 0)
                p.put(address + 7, 0)
        p.put(0x1838 + 7, 128)
        for address in range(0x1858, 0x18F8, 32):
            p.put(address + 7, 64)
    i = 0
    for count, pad in ((15, 0x8100), (6, 0x8000), (5, 0x8100), (6, 0x8000),
                       (6, 0x8100), (7, 0x100), (16, 0xC100)):
        for _ in range(count):
            advance(p, pad)
            i += 1
            yield i, p


def stored_work(image):
    """Hold the controls through both shots. No clock or subsequent state inputs."""
    yield "visit,main,player,body,logic,sequence,timer,level,countdown,selector,second,full,partial,command"
    for visit, p in visits(image, True, stored=True):
        if visit >= 48:
            cost = clocks(p)
            calls = p.trace.count(0x8549)
            assert calls <= 1
            command = 7 if 0x8BE6F in p.trace else 6 if 0x8B09A in p.trace else 0
            assert bool(command) == bool(calls)
            body, = intervals(p, cost, 0xFDC7)
            player_cost = sum(cost[p.trace.index(0xCEA4):p.trace.index(0xCEA8)])
            values = [visit, sum(cost), player_cost, body, p.byte(0x9CC),
                      *(p.byte(PLAYER + offset) for offset in (0x7F, 0x80, 0x5B, 0x5A, 0x82, 0x8F)),
                      p.byte(0xA1), p.byte(0xA2), command]
            yield ",".join(map(str, values))
        p.d = 0
        p.p |= M | X
        scan(p)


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


def pending_uploads(p, visit):
    assert p.byte(0xA3) == 0 and p.byte(0xA4) % 8 == 0
    general = bytes(p.byte(0x500 + n) for n in range(p.byte(0xA4)))
    sizes = bytearray()
    cursor = 0
    while cursor < p.word(0xA6):
        length = p.byte(0x7EF003 + cursor)
        assert length
        sizes.append(length)
        cursor += length + 4
    assert cursor == p.word(0xA6)
    return f"{visit},{p.byte(0x1F38)},{cursor},{sizes.hex().upper()},{general.hex().upper()}"


def controls(image, with_palette=False):
    main = ["visit,main,player,seed,descriptor,charge,trigger,x256,y256,cameraX,cameraY,bgX,bgY,body,"
            "shield,reploid,script,ticks,pose,flags,qE8,qE9,qEA,qEB,qEC,qED,search"]
    if with_palette:
        main[0] += ",palette,cursor,remaining,posted"
    debris = ["visit,slot,intrinsic,counter,x256,y256,vx,vy,script,ticks,frame,flags,queued"]
    uploads = ["visit,units,tileBytes,tileSizesHex,descriptorsHex"]
    marker = 0x1838 if with_palette else 0x1818
    slots = range(marker + 32, marker + 7 * 32, 32)
    for visit, p in visits(image, with_palette):
        if visit <= 47:
            if with_palette:
                assert p.word(0x1822) == 0x2033 and p.byte(0x1819) == 4
                if visit == 47:
                    assert p.byte(0x9CC) == 31
                    assert (p.word(0x182C), p.byte(0x182B)) == (0x812E, 4)
            p.d = 0
            p.p |= M | X
            scan(p)
            if visit == 39:
                assert [p.word(s + 12) for s in (marker, 0x1D18, 0x1D28)] == [0xFA25, 0xFA2A, 0xFA2F]
            continue
        costs = clocks(p)
        body, = intervals(p, costs, 0xFDC7)
        shield, = intervals(p, costs, 0xFDCC)
        reploid, = intervals(p, costs, 0xFCB3)
        fragments = intervals(p, costs, 0xF7AE)
        # $D008 receives the new camera, after the enemy and item passes.
        assert [s for s in range(0x1818, 0x1D18, 32) if p.byte(s)] == list(range(0x1818, slots.stop, 32))
        assert p.byte(marker + 10) == 0x3B
        assert intervals(p, costs, 0xF7FE) == [104 + 540]
        queued = [p.word(0x780 + 2 * k) for k in range(p.byte(0xEA))]
        for d, c in zip(slots, fragments, strict=True):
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
        if with_palette:
            uploads.append(pending_uploads(p, visit))
            palette, = intervals(p, costs, 0xF7D6)
            values.extend([palette - 104, p.word(0x182C), p.byte(0x182B), p.byte(0xA1)])
        p.d = 0
        p.p |= M | X
        values.insert(26, scan(p))
        if visit == 55:
            # $DCD6 JSR through $DDB4 RTS, ninth of ten vertical strip
            # calls. Locate the interrupt polls with the preceding BNE
            # and the final RTS (last cycle internal in both cases).
            calls = [i for i, pc in enumerate(p.trace) if pc == 0xDCD6]
            assert len(calls) == 10
            a = calls[8]
            b = p.trace.index(0xDDB4, a)
            assert p.trace[a - 1] == 0xDCE3 and p.trace[b + 1] == 0xDCD9
            work = clocks(p)
            assert (sum(work[:a]) - 6, sum(work[:b + 1]) - 6) == (10248, 12424)
            k = p.trace.index(0xDD15, a)
            assert (sum(work[:k]) - 8, sum(work[:k + 1]) - 8) == (10920, 10944)
        main.append(",".join(map(str, values)))
    return (main, debris, uploads) if with_palette else (main, debris)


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

    def test_stored_display_runs_before_the_launch_and_changes_the_transfer_request(self):
        path = ROOT / "x2-moth-stored-work.csv"
        self.assertEqual(path.read_text().splitlines(), list(stored_work(self.image)))

    def test_palette_startup_uses_both_header_bytes_and_releases_duplicate_links(self):
        for slot, occupied, matches, linked, expected in (
                (0, 1, 0, True, 7598), (1, 3, 2, True, 7808), (1, 7, 2, True, 8018),
                (39, (1 << 40) - 1, 0, False, 15788),
                (1, 3, 1, False, 732), (1, 3, 1, True, 880), (0, 3, 2, True, 1170),
                (0, 0x8D, 0x80, True, 2670), (0, 1 << 39 | 1, 1 << 39, False, 7862),
                (0, 1 << 39 | 13, 1 << 39, True, 8430), (0, 1 << 39 | 3, 1 << 39 | 2, True, 1170)):
            with self.subTest(slot=slot, occupied=occupied, matches=matches, linked=linked):
                owner = 0x1818 + slot * 32
                p = Probe(self.image, db=6, d=owner)
                p.trace = PlayerTrace(p)
                for i in range(40):
                    if occupied & (1 << i):
                        a = 0x1818 + i * 32
                        p.put(a, 0x100, 2)
                        p.put(a + 10, 0x2033 if matches & (1 << i) else 0x2133, 2)
                p.put(owner, 1, 2)
                p.put(owner + 10, 0x2033, 2)
                if linked:
                    p.put(owner + 12, 0xFA07, 2)
                    p.put(0x7EFA07, 1)
                p.run(0x01F1BB, limit=3000)
                self.assertEqual(expected, sum(clocks(p)))
                duplicate = bool(matches & ~(1 << slot))
                self.assertEqual(0 if duplicate else 0x281, p.word(owner))
                self.assertEqual(int(linked and not duplicate), p.byte(0x7EFA07))

    def test_camera_lock_and_palette_use_separate_pools_during_teleport(self):
        for busy in (0, 1, 7, 39, 40):
            with self.subTest(busy=busy):
                p = launch(self.image)
                for address in (0x7EFA02, 0x7EFA07):
                    p.put(address, 0)
                for i in range(40):
                    p.put(0x1818 + 32 * i, 0x100 if i < busy else 0, 2)

                def strip(before):
                    for address, value in ((0x1E7A, 0), (0x1E5D, 0), (0x1E7C, before), (0x1E60, before + 8)):
                        p.put(address, value, 2)
                    p.d = 0
                    p.p |= M | X
                    return scan(p)

                self.assertEqual(13366, strip(600))
                self.assertEqual(0xFA02, p.word(0x1D24))
                self.assertEqual(11690, strip(608))
                self.assertEqual(11690, strip(616))
                self.assertEqual(0, p.byte(0x7EFA07))
                self.assertEqual(19314 if busy == 40 else 13366 + 174 * busy, strip(624))
                self.assertIn(0xDA97, p.trace)
                self.assertEqual(int(busy < 40), p.byte(0x7EFA07))
                if busy < 40:
                    slot = 0x1818 + busy * 32
                    self.assertEqual([1, 128, 896, 0x2033, 0xFA07],
                                     [p.word(slot + i) for i in (0, 5, 8, 10, 12)])
                self.assertEqual(19314 if busy == 40 else 11690, strip(632))

    def test_tracer_header_search_precedes_the_splitter_and_lock(self):
        for busy in (0, 1, 7, 8, 9, 39, 40):
            with self.subTest(busy=busy):
                p = launch(self.image)
                for i in range(40):
                    # A high byte alone keeps the header occupied.
                    p.put(0x1818 + 32 * i, 0x100 if i < busy else 0, 2)

                def column(previous):
                    for address, value in ((0x1E7A, previous), (0x1E5D, 545), (0x1E7C, 760), (0x1E60, 760)):
                        p.put(address, value, 2)
                    p.d = 0
                    p.p |= M | X
                    return scan(p)

                self.assertEqual(646, column(544))
                self.assertEqual(14530 if busy == 40 else 8582 + 174 * busy, column(543))
                self.assertIn(0xDA97, p.trace)
                self.assertEqual([0xFA2A, 0xFA2F], [p.word(i + 12) for i in (0x1D18, 0x1D28)])
                self.assertEqual(int(busy < 40), p.byte(0x7EFA25))
                if busy < 40:
                    slot = 0x1818 + busy * 32
                    self.assertEqual([1, 816, 768, 0x3B, 0xFA25],
                                     [p.word(slot + i) for i in (0, 5, 8, 10, 12)])
                    self.assertEqual(3380, column(543))
                    self.assertNotIn(0xDA97, p.trace)

    def test_tracer_marker_checks_outer_camera_bounds_before_its_link(self):
        p = launch(self.image)
        d = 0x1818
        for x, y, base in ((-64, -64, 540), (319, 287, 540), (-65, 0, 680), (320, 0, 680),
                           (0, -65, 828), (0, 288, 828)):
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

    def test_teleport_placement_precedes_both_support_owners(self):
        for rows, suffix in zip(controls(self.image, True), ("main", "fragments", "uploads"), strict=True):
            reference = ROOT / ("x2-moth-approach-entry-" + suffix + ".csv")
            self.assertEqual(reference.read_text().splitlines(), rows)

    def test_main_intervals_and_individual_fragment_submissions(self):
        for rows, suffix in zip(controls(self.image), ("main", "fragments"), strict=True):
            reference = ROOT / ("x2-moth-approach-" + suffix + ".csv")
            self.assertEqual(reference.read_text().splitlines(), rows)
