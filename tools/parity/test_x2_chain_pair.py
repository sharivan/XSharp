"""B167. Optional Strike Chain checks against both original stage 03 swimmers."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_x2_chain_pair import commands
import native_x2_chain_pair as n


MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])


def changes(values):
    return [(i, x) for i, x in enumerate(values) if not i or x != values[i-1]]


def contact_ages(rows):
    return [(age, tuple(h.receiver for h in r.hits)) for age, r in enumerate(rows) if r.hits]


def targets(path):
    return tuple(k for point in path for k in point)


@unittest.skipUnless(REPLAY, "Use --replay or --managed with the X2 USA image")
class ChainPair(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        world = n.Swimmers(load_game("X2"))
        cls.ready, cls.pre, cls.paths = {}, {}, {}
        for reverse in (False, True):
            for right, p, actors in world.approaches(reverse):
                cls.ready[reverse, right] = p
                cls.pre[0, reverse, right] = actors
                for charged in (False, True):
                    cls.paths[0, reverse, right, charged] = tuple(n.trial(p, charged, right))
                for distance in (12, 16):
                    prefix = world.separated(reverse, right, distance)
                    cls.pre[distance, reverse, right] = (n.centers(prefix),)
                    for charged in (False, True):
                        cls.paths[distance, reverse, right, charged] = tuple(n.trial(prefix, charged, right, 4))
        if MANAGED:
            cls.engine = {}
            for line in commands(os.environ["XSHARP_TEST_CLOCK_BUILD"]):
                tag, *args = line.split()
                distance, reverse, right, charged, visit, *fields = map(int, args)
                key = (tag, distance, reverse, right, charged, visit)
                if tag not in ("PRE", "STEP") or key in cls.engine:
                    raise AssertionError("Unexpected or repeated engine visit")
                cls.engine[key] = tuple(fields)

    def test_response_table_and_postpass_inhibition(self):
        for (distance, reverse, right, charged), rows in self.paths.items():
            amount, lookup = (1, 0x06F4DD) if charged else (5, 0x06F4D4)
            duration = (48 if charged else 36) + int(not right) + int(charged and distance == 12)
            self.assertEqual(len(rows), duration)
            self.assertEqual([r.routine for r in rows], [2]*(duration-2)+[10,0])
            for r in rows:
                self.assertEqual(r.debit, (16 if charged else 128) if r.hits else 0)
                self.assertEqual(r.inhibit, 0)
                if not r.hits:
                    self.assertEqual(r.drops, 0)
                    continue
                self.assertEqual([pc for pc in r.order if pc in (n.LOOKUP, n.APPLY, n.RETURN, 0x00CEF1)],
                                 [n.LOOKUP, n.APPLY, n.RETURN]*len(r.hits)+[0x00CEF1])
                self.assertEqual(r.order.count(0x2AC588), len(r.scans))
                self.assertEqual(r.order.count(0x01A872), int(charged))
                self.assertEqual(r.drops, int(charged and r.hits[-1].routine == 6))
                for i, h in enumerate(r.hits):
                    self.assertEqual((h.row, h.address, h.response, h.previous), (3, lookup, amount, 6 if i else 2))
                    left = max(0, h.hp-amount)
                    self.assertEqual((h.remaining, h.routine, h.inhibit, h.result, h.flags),
                                     (128+left, 8, 1, 1, 0) if left else (128, 6, 0, 255, 128))
                if charged:
                    self.assertEqual(r.saved, r.phase)

    def test_simultaneous_contacts_with_original_health_and_both_orders(self):
        a, b = n.SLOTS
        for reverse in (False, True):
            for right in (False, True):
                seed = self.ready[reverse, right]
                self.assertEqual(n.point(seed, n.PLAYER), (1235 if right else 1295, 1828))
                expected = ((1260,1828),(1268,1826)) if right else ((1260,1827),(1268,1827))
                self.assertEqual(n.centers(seed), expected[::-1] if reverse else expected)
                ordinary = self.paths[0, reverse, right, False]
                charged = self.paths[0, reverse, right, True]
                self.assertEqual(contact_ages(ordinary), [(0, (a,b))])
                self.assertEqual(ordinary[0].hp, (128,128))
                self.assertEqual(ordinary[1].release, (True,True))
                self.assertEqual(sum(r.debit for r in ordinary), 128)
                self.assertEqual(contact_ages(charged), [(0,(a,)), (1,(a,)), (2,(a,)), (3,(a,b)),
                                                         (4,(b,)), (5,(b,)), (6,(b,))])
                self.assertEqual([r.hp for r in charged[:7]], [(131,4), (130,4), (129,4), (128,131),
                                                              (128,130), (128,129), (128,128)])
                self.assertEqual(changes([r.release for r in charged]),
                                 [(0,(False,False)), (4,(True,False)), (7,(True,True))])
                self.assertEqual(sum(r.debit for r in charged), 112)
                self.assertEqual([i for i, r in enumerate(charged) if r.drops], [6])
                self.assertEqual({r.tip for r in charged[:7]}, {(1260 if right else 1270, 1820)})

    def test_four_pixel_launch_difference_decides_second_kill_and_attached_item(self):
        for reverse in (False, True):
            for right in (False, True):
                first, second = n.SLOTS if right != reverse else n.SLOTS[::-1]
                for distance in (12, 16):
                    ordinary = self.paths[distance, reverse, right, False]
                    self.assertEqual(contact_ages(ordinary), [(0,(first,))])
                    rows = self.paths[distance, reverse, right, True]
                    turns = range(28 if distance == 12 else 29, 32)
                    self.assertEqual(contact_ages(rows),
                                     [(i,(first,)) for i in range(4)] + [(i,(second,)) for i in turns])
                    self.assertEqual([i for i,r in enumerate(rows) if r.drops],
                                     [3,31] if distance == 12 else [3])
                    self.assertEqual(rows[31].hits[-1].remaining, 128 if distance == 12 else 129)
                    if distance == 16:
                        self.assertTrue(all(r.link == 0 and r.phase != 8 for r in rows))
                        continue
                    self.assertEqual(rows[31].items[1], (0x1548,2,0,rows[30].tip))
                    self.assertEqual(rows[32].items[1], (0x1548,2,1,rows[30].tip))
                    self.assertIn(0x019C51, rows[32].order)
                    self.assertEqual(rows[32].tip, rows[31].tip)
                    for i in range(33,len(rows)-1):
                        r = rows[i]
                        self.assertEqual((r.link, r.phase, r.items[1]), (0x1548,8,(0x1548,2,1,rows[i-1].tip)))
                        self.assertEqual(tuple(pc for pc in r.order if pc in (0x01A84E, 0x01A853, 0x01A858)),
                                         (0x01A84E, 0x01A853, 0x01A858))
                    self.assertEqual(rows[-1].items[1][2], 0)

    def test_receiver_veto_reflection_and_zero(self):
        for charged in (False, True):
            fresh = n.fire(self.ready[False, True], charged, True)
            debit, column = (16, 21) if charged else (128, 12)
            for offset, value, branch in ((48,1,0x08D7A6), (14,0,0x08D7AA)):
                p = n.fork(fresh)
                p.put(n.BODY+offset, value)
                v = n.step(p, n.READY)
                self.assertIn(branch, v.trace)
                self.assertEqual([h.receiver for h in v.hits], [n.NEXT])
                self.assertEqual(p.byte(n.BODY+39), 4)
            for row, start, amount, hp, routine, flags in (
                    (0, 0x06F456, 128, 4, 4, 0x42), (5, 0x06F430, 0, 132, 8, 2)):
                p = n.fork(fresh)
                p.put(n.BODY+40, row)
                event = n.visit(p, n.READY)
                h, = event.hits
                self.assertEqual((h.receiver, h.address, h.response, h.remaining, h.routine, h.inhibit,
                                  h.result, h.flags), (n.BODY, start+column, amount, hp, routine, 1, 0, flags))
                self.assertEqual((event.debit, event.drops), (debit, 0))
                self.assertEqual((event.routine, event.inhibit), (2,0) if charged else (10,1))
            p = n.fork(fresh)
            p.put(n.BODY+39, 6)
            event = n.visit(p, n.READY)
            self.assertEqual(event.hp, (133 if charged else 129, 4))
            self.assertEqual([(h.receiver, h.routine, h.inhibit) for h in event.hits], [(n.BODY,8,1)])

    def test_deferred_scans_weapon_veto_hidden_tip_and_reentry(self):
        for charged in (False, True):
            fresh = n.fire(self.ready[False, True], charged, True)
            for selector, branch in ((0x1F25,0x00D0C2), (0x1F27,0x00D1E3), (0x1F35,0x00CF00)):
                p = n.fork(fresh)
                p.put(selector, 1)
                blocked = n.step(p, n.READY)
                self.assertIn(branch, blocked.trace)
                self.assertEqual(bool(blocked.scans), selector != 0x1F27)
                self.assertFalse(blocked.hits)
                p.put(selector, 0)
                self.assertTrue(n.visit(p, n.READY+1).hits)
            # Let the hook initialize with both enemy visits deferred.
            armed = n.fork(fresh)
            armed.put(0x1F27, 1)
            n.step(armed, n.READY)
            armed.put(0x1F27, 0)
            self.assertEqual(n.point(armed, n.W), (1260,1820))
            p = n.fork(armed)
            p.put(n.W+48, 1)
            v = n.step(p, n.READY+1)
            self.assertIn(0x08D7B9, v.trace)
            self.assertFalse(v.hits)
            p.put(n.W+48, 0)
            self.assertTrue(n.visit(p, n.READY+2).hits)
            p = n.fork(armed)
            p.put(n.W+14, 0)
            self.assertEqual([h.visible for h in n.visit(p, n.READY+1).hits], [0] if charged else [0,0])
            boundary = 17 if charged else 14
            p = n.fork(armed)
            p.put(n.W+5, 1260-boundary, 2)
            self.assertEqual([h.receiver for h in n.visit(p, n.READY+1).hits], [n.BODY])
            p = n.fork(armed)
            p.put(n.W+5, 1260-boundary-1, 2)
            first = n.visit(p, n.READY+1)
            self.assertFalse(first.hits)
            self.assertEqual(first.debit, 0)
            second = n.visit(p, n.READY+2)
            if charged:
                self.assertEqual(first.tip, (1254,1820))
                self.assertEqual([h.receiver for h in second.hits], [n.BODY])
            else:
                self.assertFalse(second.hits)
                self.assertEqual(second.tip, (1257,1820))
                self.assertEqual([h.receiver for h in n.visit(p, n.READY+3).hits], list(n.SLOTS))

    @unittest.skipUnless(MANAGED, "Use --managed with b278f85d")
    def test_compiled_approach_and_touch_gate(self):
        self.assertEqual(len(self.engine), 1600)
        for case, rows in self.paths.items():
            distance, reverse, right, charged = case
            with self.subTest(case=case):
                approach = self.pre[distance, reverse, right]
                for visit in (range(2,122) if distance == 0 else (4,)):
                    expected = approach[visit-1] if distance == 0 else approach[0]
                    self.assertEqual(self.engine["PRE", *case, visit], (*targets(expected),4,4))
                data = [self.engine["STEP", *case, i] for i in range(10 if distance == 0 else 32)]
                for age, result in enumerate(data):
                    # A second ordinary impact holds the engine tip at the
                    # gun one extra visit after the simultaneous native kill.
                    late = int(not charged and not distance)
                    self.assertEqual(result[:2], rows[max(0,age-1-late)].tip)
                    if late:
                        self.assertEqual(rows[age].phase, 2 if age >= 3 else 0)
                        self.assertEqual(result[15], 2 if age >= 4 else 0)
                        self.assertEqual(result[:2] != rows[max(0,age-1)].tip, age >= 5)
                    if distance or age <= (3 if charged else 0):
                        self.assertEqual(result[2:4]+result[8:10], targets(rows[age].actors))
                if distance:
                    for age, result in enumerate(data):
                        self.assertEqual((result[6],result[12]), tuple(b & 127 for b in rows[age].hp))
                        self.assertEqual(result[14:17], (rows[age].routine, rows[age].phase, rows[age].debit))
                        self.assertEqual(result[17], sum(r.drops for r in rows[:age+1]))
                    continue
                # Both receivers overlap on the decisive visit. The engine has
                # already made CanDamage false by the second touch callback.
                split = 3 if charged else 0
                self.assertEqual(data[split][4:8], (1,1,0,6))
                self.assertEqual(data[split][10:14], (1,0,4,6))
                self.assertEqual(data[split+1][11:13], (1,3 if charged else 0))
                self.assertEqual(sum(r[16] for r in data), 128 if charged else 256)
                self.assertEqual(data[-1][17], 2 if charged else 0)
                self.assertEqual([i for i, r in enumerate(data) if r[11]], [4,5,6,7] if charged else [1])


if __name__ == "__main__":
    if REPLAY:
        sys.argv[1:] = []
    unittest.main()
