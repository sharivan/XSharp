"""X3 USA. Stage 00 placement 99, fixed actors $08 and $0A, and player exits.

Short cases drive the stage event column and selected actor or dialogue gates.
--complete enters the stage task before the checkpoint-three redirects, grants
the other tasks normally under the existing model and bounds the last visit.
No transcript, image or sound data is retained. Counts are CPU visits.
"""
from copy import deepcopy
import json
import os
from pathlib import Path
import sys
import unittest
import zipfile

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from test_x3_player_requests import waiting, EVENT
from test_x3_bank03_successors import FIXED, setup_jobs, drain, geometry
from test_x3_gauntlet_history import Staging


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")


def at_column(image):
    """Use real event parsing and admission. Supply camera and position near CP3."""
    e = placements.decode_directory(image, placements.DIRECTORIES["X3"])[0][2][99]
    if (e.address, e.kind, e.selector, e.parameter, e.x, e.y, e.flags) != (0x3CD154, 1, 25, 0, 7104, 685, 4):
        raise ValueError(e)
    p = waiting(image, 0, 7008, 512, 6912, 512)
    setup_jobs(p)
    p.run(0x00DD75, limit=55000)
    for a, v in ((0x1E5D, 6848), (0x1E7A, 6847), (0x1E60, 512), (0x1E7C, 512)):
        p.put(a, v, 2)
    p.run(0x00DE3A, limit=12000)
    if (p.word(EVENT + 10), geometry(p, EVENT), p.word(EVENT + 12)) != (25, (7104, 685), 0xFBF1):
        raise ValueError("Expected the isolated record in the first event slot")
    p.put(0x1E5D, 6912, 2)
    p.put(0x1E7A, 6912, 2)
    p.put(0x09DA, 34, 2)
    return p


def admitted(initial, mode, flags, old=0):
    p = deepcopy(initial)
    p.put(0xD2, mode)
    p.put(0x1FB2, flags)
    p.put(FIXED, old)
    drain(p, 0)
    if old:
        event_only(p)
    else:
        p.run(0x00D957, limit=20000)
    return p


def event_only(p):
    p.d = EVENT
    p.run(0x08D6EC, limit=5000)


def fixed_only(p, tick):
    p.d = 0
    drain(p, tick)
    p.put(0x09CB, tick & 255)
    p.run(0x00DA3B, limit=8000)
    if (p.pc, p.d, p.db, p.m, p.ix) != (0x00DA4D, FIXED, 6, 8, 8):
        raise ValueError("Unexpected fixed actor return")


class CheckpointRedirect(Staging):
    """Task entry at the two earlier exits. No previous boss or damage tick is implied."""

    def __init__(self, image, temporary, flags):
        super().__init__(image)
        self.checkpoint = 0
        self.requests, self.milestones, self.states = [], [], []
        self.last = None
        self.pad_reads = 0
        for a, v in ((0x1FAE, 1), (0x1FB5, 2), (0x1FD2, 32), (0x1FD3, 1), (0x1FD5, 1),
                     (0x1FB2, flags), (0x1F1C, 128 if temporary else 0), (0xB4, 15),
                     (0xD0, 2), (0xD1, 4), (0xD2, 6 if temporary else 10), (0xD3, 0 if temporary else 2),
                     (0xD6, 1), (0x30, 1), (0x7EFFC2, 32)):
            self.put(a, v)
        for a in range(0x1FBC, 0x1FCC, 2):
            self.put(a, 0x5C)
        self.put(0x7EFFC0, 0x8040, 2)
        self.put(0x32, 0x9987, 2)

    def byte(self, addr):
        # Probe has advanced the PC over the operand. Supply mapped high-byte
        # bit 7 to the two text-worker reads only. Bit 4 stays clear.
        if self.pc in (0x00E72B, 0x00E978) and addr & 65535 == 0x0A0F:
            self.pad_reads += 1
            return 128
        return super().byte(addr)

    def __contains__(self, pc):
        if pc in (0x009E02, 0x009EE3, 0x009A85):
            return True
        if pc == 0x02FCB1:
            self.requests.append((self.grants, self.d, self.a & 255))
        if pc in (0x009D02, 0x009DD8, 0x009E24, 0x00A0B4, 0x00A578, 0x00A1C9,
                  0x08D6F7, 0x03B043, 0x03AFE2, 0x08D77D, 0x03B0CD, 0x03A9FF, 0x04A0FF, 0x00A15E):
            self.milestones.append((self.grants, pc))
        if pc == 0x00998C:
            current = (self.word(FIXED), self.byte(FIXED + 2))
            if current != self.last:
                self.last = current
                self.states.append((self.grants, *current, *geometry(self, FIXED)))
            if self.grants > 2000:
                raise ValueError("Expected the checkpoint handoff")
        return super().__contains__(pc)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3IntroWindow(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.column = at_column(cls.image)

    def test_the_export_retains_the_event_without_an_entity_at_its_origin(self):
        path = asm.ROOT / "XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel"
        with zipfile.ZipFile(path) as archive:
            events = json.loads(archive.read("events/native.json"))
            entities = json.loads(archive.read("entities/entities.json"))
        self.assertEqual(events[99], dict(index=99, type=1, id=25, subtype=0, x=7104, y=685, match=0, flags=4))
        self.assertFalse(any(v["Properties"].get("origin") == {"x": "7104", "y": "685"} for v in entities))

    def test_the_scan_precedes_the_fixed_header_store_and_does_not_reserve_it(self):
        for mode, flags in ((10, 1), (10, 65), (16, 1), (16, 65)):
            p = admitted(self.column, mode, flags)
            short = mode == 16
            self.assertLess(p.trace.index(0x00DA3B), p.trace.index(0x048000))
            self.assertLess(p.trace.index(0x048000), p.trace.index(0x08D6F7))
            self.assertNotIn(0x03A822, p.trace)
            self.assertEqual((p.word(EVENT), p.word(EVENT + 2), p.byte(EVENT + 31), p.byte(0x1F5F)),
                             (0x0201, 0, 83, 0) if short else (0x0201, 256, 61, 4))
            self.assertEqual((p.word(FIXED), p.byte(FIXED + 10), p.byte(FIXED + 2)),
                             (0x08FF if short else 0x0AFF, 1, 0))
            fixed_only(p, 1)
            if short:
                self.assertIn(0x03AFE2, p.trace)
                self.assertEqual(geometry(p, FIXED), (7056, 679))
            elif flags & 64:
                self.assertIn(0x03A9FF, p.trace)
                self.assertEqual(p.word(FIXED), 0x0A00)
            else:
                self.assertIn(0x03B055, p.trace)
                self.assertEqual(geometry(p, FIXED), (6976, 511))
        # Force a nonempty header only at event entry. DEC 1 becomes zero.
        p = admitted(self.column, 10, 1, old=1)
        self.assertEqual((p.word(FIXED), p.byte(FIXED + 10)), (0x0A00, 1))

    def test_short_route_keeps_one_owner_pose_after_the_first_release(self):
        p = admitted(self.column, 16, 65)
        for t, expected in enumerate((2, 2, 4, 4, 6, 6), 1):
            p.put(0x1F3F, 128 if t in (3, 4, 6) else 0)
            fixed_only(p, t)
            self.assertEqual(p.byte(FIXED + 2), expected)
            self.assertEqual((p.byte(FIXED + 22), p.word(FIXED + 49), p.byte(FIXED + 67)), (75, 0xDB47, 28))
            self.assertEqual((geometry(p, FIXED), p.word(FIXED + 26), p.word(FIXED + 28)),
                             ((7056, 679), 0, 2726))
            self.assertEqual(0x03B01D in p.trace, t == 6)
            self.assertEqual(0x03BAEE in p.trace, t == 5)

    def test_long_entry_requires_action_22_and_negative_post_integration_difference(self):
        p = admitted(self.column, 10, 1)
        p.put(0x09DA, 0)
        fixed_only(p, 1)
        self.assertIn(0x03B054, p.trace)
        self.assertEqual(p.byte(FIXED + 2), 0)
        p.put(0x09DA, 34)
        fixed_only(p, 2)
        self.assertEqual((p.word(FIXED + 49), p.byte(FIXED + 22), p.word(FIXED + 28)), (0xD6A8, 74, 0xF55A))
        for y, check in ((639, False), (640, False), (641, True), (640 + 0x8000, True), (641 + 0x8000, False)):
            q = deepcopy(p)
            # Hold velocity at zero to isolate CMP/BPL, including the signed wrap.
            q.put(FIXED + 28, 0, 2)
            q.put(FIXED + 8, y, 2)
            fixed_only(q, 3)
            self.assertEqual(0x04C0F7 in q.trace, check)

    def test_floor_marker_four_supplied_windows_and_owner_cleanup(self):
        p = admitted(self.column, 10, 1)
        changes = []
        probes = []
        for t in range(1, 72):
            before = p.byte(FIXED + 2)
            if t in range(31, 39):
                p.put(0x1F3F, 128 if t & 1 else 0)
            if t == 42:
                p.put(0x09DA, 52)
            fixed_only(p, t)
            if 0x04C0F7 in p.trace:
                probes.append(t)
            if before != p.byte(FIXED + 2):
                changes.append((t, p.byte(FIXED + 2)))
            if t in (17, 18):
                self.assertEqual((geometry(p, FIXED), p.byte(FIXED + 43), p.byte(FIXED + 17)),
                                 ((6976, 679), 4, 44 if t == 17 else 108))
            if t == 24:
                self.assertEqual(p.byte(FIXED + 15), 128)
            if t >= 25:
                self.assertEqual((p.byte(FIXED + 60), p.byte(FIXED + 67)), (60, 80))
            if t in (50, 51, 70):
                self.assertEqual((p.word(FIXED + 28), p.word(FIXED + 8)), (2726, {50: 679, 51: 668, 70: 466}[t]))
            self.assertEqual(0x03B0CD in p.trace, t == 42)
            self.assertEqual(0x03A9D6 in p.trace, t == 50)
            self.assertEqual(0x03A9FA in p.trace, t == 70)
            self.assertEqual(p.byte(FIXED) != 0, t < 71)
        self.assertEqual(probes, [14, 15, 16, 17])
        self.assertEqual(changes, [(1, 2), (17, 4), (25, 6)] + [(31 + j, 8 + j * 2) for j in range(8)]
                         + [(42, 24), (50, 26), (70, 28)])
        self.assertIn(0x03A9FF, p.trace)

    def test_selector_lists_still_advance_after_a_failed_window_allocation(self):
        for mode, flags, requests in ((10, 1, [61, 21, 22, 151]), (10, 65, [61, 150]), (16, 65, [83])):
            for capacity in ("open", "one_late", "full"):
                p = admitted(self.column, mode, flags)
                if capacity != "open":
                    for a in range(EVENT + 32, 0x1D18, 32):
                        p.put(a, 1)
                # Only this event advances. Supply the ready player and force
                # the busy bit clear between requests, leaving prior slots live.
                p.put(0x09DA, 0)
                for j, selector in enumerate(requests):
                    if j == 2 and capacity == "one_late":
                        p.put(EVENT + 32, 0)
                    p.put(0x1F3F, 0)
                    event_only(p)
                    self.assertIn(0x02FCB1, p.trace)
                    ok = capacity == "open" or (capacity == "one_late" and j == 2)
                    self.assertEqual((p.byte(EVENT + 2), p.byte(EVENT + 30), p.byte(EVENT + 31)),
                                     (2, j, selector))
                    self.assertEqual((p.byte(0x0A7B), p.byte(0x1F3F)), (158, 128 if ok else 0))
                    if ok:
                        slot = EVENT + 32 * (j + 1 if capacity == "open" else 1)
                        self.assertEqual((p.byte(slot + 10), p.byte(slot + 6)), (42, selector & 127))
                    self.assertEqual(0x08D794 in p.trace, bool(j and flags == 1))
                    self.assertEqual(0x08D78F in p.trace, bool(j and flags == 65))
                p.put(0x1F3F, 0)
                event_only(p)
                self.assertNotIn(0x02FCB1, p.trace)
                self.assertIn(0x08D77D, p.trace)
                self.assertEqual((p.byte(EVENT + 2), p.byte(0x0A7B), p.byte(0x1F5F) & 4), (6, 180, 0))

    def test_animation_hold_delays_the_next_event_request(self):
        p = admitted(self.column, 10, 1)
        event_only(p)
        self.assertNotIn(0x02FCB1, p.trace)
        p.put(0x09DA, 0)
        event_only(p)
        p.put(0x1F50, 3)
        p.put(0x1F51, 1)
        event_only(p)
        self.assertEqual((p.byte(EVENT + 2), p.byte(EVENT + 30)), (4, 0))
        self.assertNotIn(0x04B94A, p.trace)
        p.put(0x1F3F, 0)
        event_only(p)
        self.assertEqual((p.byte(EVENT + 2), p.byte(EVENT + 30)), (4, 0))
        p.put(0x1F50, 0)
        p.put(0x1F51, 0)
        event_only(p)
        self.assertIn(0x04B94A, p.trace)
        self.assertEqual((p.byte(EVENT + 2), p.byte(EVENT + 30)), (2, 0))
        event_only(p)
        self.assertEqual((p.byte(EVENT + 2), p.byte(EVENT + 30)), (2, 1))

    if COMPLETE:
        def test_temporary_checkpoint_restores_the_first_stage_after_the_short_exchange(self):
            p = CheckpointRedirect(self.image, True, 1)
            p._grants(3500000)
            self.assertEqual((p.pc, p.word(0xE0), p.byte(0x1FAE), p.byte(0x1FB5)), (0x009A85, 513, 1, 2))
            self.assertEqual(p.requests, [(175, 0x1878, 83)])
            self.assertEqual(p.milestones, [(1, 0x009D02), (34, 0x00A0B4), (94, 0x00A578), (99, 0x00A1C9),
                                            (143, 0x08D6F7), (144, 0x03AFE2), (538, 0x08D77D),
                                            (570, 0x04A0FF), (570, 0x00A15E)])
            self.assertEqual(p.states, [(33, 0, 0, 0, 0), (143, 0x08FF, 0, 0, 0),
                                        (144, 0x08FF, 2, 7056, 679), (176, 0x08FF, 4, 7056, 679),
                                        (538, 0x08FF, 6, 7056, 679)])
            self.assertEqual(p.pad_reads, 242)

        def test_regular_redirect_runs_four_windows_before_the_last_player_signal(self):
            p = CheckpointRedirect(self.image, False, 1)
            p._grants(7500000)
            self.assertEqual((p.pc, p.grants, p.trace.total, p.pad_reads), (0x009EE3, 1605, 6994816, 1462))
            self.assertEqual((p.byte(0x1FAE), p.byte(0x1FB5), p.byte(0x1F36)), (0, 3, 255))
            self.assertEqual(p.requests, [(119, 0x1878, 61), (1058, 0x1878, 21), (1125, 0x1878, 22),
                                          (1433, 0x1878, 23)])
            self.assertEqual(p.milestones, [(38, 0x009DD8), (38, 0x009E24), (38, 0x00A578), (43, 0x00A1C9),
                                            (87, 0x08D6F7), (88, 0x03B043), (1573, 0x08D77D),
                                            (1575, 0x03B0CD), (1604, 0x03A9FF), (1605, 0x04A0FF)])
            phases = [88, 104, 112, 120, 1058, 1059, 1125, 1126, 1433, 1434, 1573, 1575, 1583, 1603]
            self.assertEqual(p.states, [(77, 0, 0, 0, 0), (87, 0x0AFF, 0, 0, 0)]
                             + [(g, 0x0AFF, i * 2, 6976, 512 if i == 1 else 466 if i == 14 else 679)
                                for i, g in enumerate(phases, 1)] + [(1604, 0x0A00, 28, 6976, 466)])

        def test_suppression_removes_the_owner_but_keeps_the_two_event_windows(self):
            p = CheckpointRedirect(self.image, False, 65)
            p._grants(6600000)
            self.assertEqual((p.pc, p.grants, p.trace.total, p.pad_reads), (0x009EE3, 1446, 6267749, 1312))
            self.assertEqual((p.byte(0x1FAE), p.byte(0x1FB5), p.byte(0x1F36)), (0, 3, 255))
            self.assertEqual(p.requests, [(119, 0x1878, 61), (1058, 0x1878, 22)])
            self.assertEqual(p.milestones, [(38, 0x009DD8), (38, 0x009E24), (38, 0x00A578), (43, 0x00A1C9),
                                            (87, 0x08D6F7), (88, 0x03B043), (88, 0x03A9FF),
                                            (1414, 0x08D77D), (1446, 0x04A0FF)])
            self.assertEqual(p.states, [(77, 0, 0, 0, 0), (87, 0x0AFF, 0, 0, 0), (88, 0x0A00, 0, 0, 0)])


if __name__ == "__main__":
    unittest.main()
