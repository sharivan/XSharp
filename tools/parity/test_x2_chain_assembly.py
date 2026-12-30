"""B167. Elective X2 USA Strike Chain visits against Pararoid-S38 marker 118."""
import csv
import hashlib
import os
import struct
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_x2_chain_assembly import commands
import native_x2_chain_assembly as n


MANAGED = __name__ == "__main__" and sys.argv[1:] == ["--managed"]
REPLAY = MANAGED or (__name__ == "__main__" and sys.argv[1:] == ["--replay"])

UPPER, MIDDLE, LOWER = (n.Attack(t, True) for t in (2452, 2475, 2530))
CAP, MISS = n.Attack(2475, False), n.Attack(2505, False)
INNER, EDGE, FOOT = n.Attack(2505, False, 6), n.Attack(2505, False, 12), n.Attack(2550, False, 18)
REQUESTS = UPPER, MIDDLE, LOWER, CAP, MISS, INNER, EDGE, FOOT


def armor_health(row):
    armor, = (p for p in row.parts if p.descriptor == 0xC3C5)
    return armor.health & 127


def run_signature(rows):
    """Integer states at the scan and at the end of the weapon pass, in visit order."""
    digest = hashlib.sha256()
    for row in rows:
        sample = (*row.player, row.pose, *row.tip, row.routine, row.phase, row.debit,
                  armor_health(row), *(v for p in row.parts for v in (p.x, p.y)))
        digest.update(struct.pack("<17i", *sample))
    return digest.hexdigest().upper()


def mask(slots):
    return sum(1 << n.SLOTS.index(d) for d in slots)


def overlap(row, charged):
    # dx, dy, half width and half height at $06:C33E, C3FD, C3C5, C41B for this facing.
    boxes = (9,-14,8,25), (-5,-28,16,8), (-1,-13,14,22), (5,25,9,14)
    radius = 8 if charged else 5
    x, y = row.incoming
    return tuple(p.slot for p, (dx,dy,hx,hy) in zip(row.parts, boxes, strict=True)
                 if abs(x-p.x-dx) <= radius+hx and abs(y-p.y-dy) <= radius+hy)


def contacts(rows):
    return [(row.tick, mask(row.eligible)) for row in rows if row.hits]


@unittest.skipUnless(REPLAY, "Use --replay or --managed with the X2 USA image")
class ChainAssembly(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.data = dict(n.routes(load_game("X2"), REQUESTS))

    def test_scan_order_overlap_and_single_claim(self):
        self.assertEqual(n.SLOTS, (0x0D18, 0x0D98, 0x0E58, 0x0F18))
        for req in REQUESTS:
            rows = self.data[req]
            for i, r in enumerate(rows):
                self.assertEqual(r.tick, req.launch+i)
                self.assertEqual(tuple(p.slot for p in r.parts), n.SLOTS)
                self.assertEqual(tuple(p.descriptor for p in r.parts), (0xC33E, 0xC3FD, 0xC3C5, 0xC41B))
                self.assertEqual(tuple(p.attr for p in r.parts), (2,1,0,1))
                self.assertEqual(tuple(p.row for p in r.parts), (0,0,3,0))
                if i:
                    self.assertEqual((r.previous, r.incoming, r.before),
                                     (rows[i-1].player[0], rows[i-1].tip, rows[i-1].phase))
                inhibit = i and rows[i-1].inhibit
                eligible = () if inhibit else overlap(r, req.charged)
                self.assertEqual(r.eligible, eligible, (req, i))
                self.assertEqual(tuple(h.slot for h in r.hits), eligible[:1])
                stop = n.SLOTS.index(eligible[0]) if eligible else len(n.SLOTS)
                self.assertEqual(tuple(p.inhibit for p in r.parts),
                                 tuple(int(bool(inhibit) or k > stop) for k in range(4)))

    def test_table_values_hp_flags_and_energy(self):
        for req, rows in self.data.items():
            armor = 30
            for i, r in enumerate(rows):
                self.assertEqual(tuple(p.health & 127 for p in r.parts), (36,127,armor,127))
                self.assertEqual(r.debit, (128 if not i else 0) + len(r.hits)*(16 if req.charged else 128))
                for h in r.hits:
                    self.assertEqual((h.health, h.phase, h.inhibit),
                                     (r.parts[n.SLOTS.index(h.slot)].health & 127, 0, 1))
                    if h.slot == n.CENTER:
                        damage = 1 if req.charged else 5
                        armor -= damage
                        self.assertEqual((h.address, h.response, h.remaining, h.routine, h.result, h.flags),
                                         (0x06F4DD if req.charged else 0x06F4D4, damage, 128+armor, 8, 1, 0))
                    else:
                        self.assertEqual((h.address, h.response, h.remaining, h.routine, h.result, h.flags),
                                         (0x06F46B if req.charged else 0x06F462, 128, h.health, 4, 0, 0x42))
            self.assertEqual(rows[-1].routine, 0)

    def test_engine_controller_signatures_and_middle_return(self):
        # The host reads this same fixture. No actor coordinates or saved
        # states from a reference pass are supplied to either controller.
        root = Path(__file__).resolve().parents[2]
        fixture = root / "XSharp.Tests/Fixtures/Enemies/pararoid-s38-strike-chain.csv"
        with fixture.open(encoding="ascii", newline="") as stream:
            readings = list(csv.DictReader(stream))
        expected = {}
        for row in readings:
            req = n.Attack(int(row["launch"]), bool(int(row["charged"])), int(row["walk"]))
            key = int(row["parentIndex"]), req
            self.assertNotIn(key, expected)
            expected[key] = (int(row["length"]), int(row["energy"]), int(row["armor"]), row["sha256"])
        self.assertEqual(len(expected), 25)

        # Different first-free records put the body before, between or after
        # the upper guard, center and feet. The first order is the old setup.
        indices = {
            0: (0x0D18, 0x0D98, 0x0E58, 0x0F18),
            1: (0x0D58, 0x0D98, 0x0E58, 0x0F18),
            3: (0x0D58, 0x0DD8, 0x0E58, 0x0F18),
            6: (0x0D58, 0x0E18, 0x0E98, 0x0F18),
            10: (0x0D58, 0x0E18, 0x0ED8, 0x0F98),
        }
        self.assertEqual(len(self.data), len(REQUESTS))
        for parent, order in indices.items():
            requests = REQUESTS if parent in (0, 3) else (UPPER, MIDDLE, LOWER)
            data = self.data if not parent else dict(n.routes(load_game("X2"), requests, parent_index=parent))
            for req in requests:
                rows = data[req]
                self.assertEqual((len(rows), sum(r.debit for r in rows), armor_health(rows[-1]),
                                  run_signature(rows)), expected[parent, req], (parent, req))
                for r in rows:
                    self.assertEqual(tuple(p.slot for p in r.parts), order)
                    self.assertEqual(next(p.slot for p in r.parts if p.descriptor == 0xC33E),
                                     0x0D18 + 64 * parent)
                    self.assertEqual(tuple(h.slot for h in r.hits), r.eligible[:1])
            turn = next(r for r in data[MIDDLE] if r.tick == 2506)
            self.assertEqual(turn.incoming, (4026, 1964))
            if parent == 0:
                self.assertEqual([(p.x, p.y) for p in turn.parts],
                                 [(4032, 1973)] * 2 + [(4034, 1972)] * 2)
                self.assertEqual(turn.eligible, (n.BODY, n.CENTER))
            elif parent == 3:
                self.assertEqual([(p.x, p.y) for p in turn.parts],
                                 [(4034, 1973)] + [(4032, 1973)] * 3)
                self.assertEqual(turn.eligible, (0x0DD8, n.CENTER))
                self.assertEqual(data[MISS][-2].hits[0].slot, n.CENTER)
                self.assertEqual(armor_health(data[MISS][-1]), 25)
            elif parent >= 6:
                self.assertEqual(turn.eligible, (0x0E18, 0x0D18 + 64 * parent))

    def test_normal_stroke_walk_and_miss(self):
        for req, length, first, hit in (
            (CAP,20,(3930,1964),(2493,2,(4010,1963))),
            (MISS,32,(3930,1964),None),
            (INNER,17,(3946,1962),(2520,4,(4017,1962))),
            (EDGE,15,(3955,1962),(2518,4,(4014,1963))),
            (FOOT,15,(3964,1963),(2563,8,(4023,1963))),
        ):
            rows = self.data[req]
            self.assertEqual((len(rows), rows[0].incoming), (length, first))
            self.assertEqual([(*c, rows[c[0]-req.launch].incoming) for c in contacts(rows)], [hit] if hit else [])
            self.assertEqual([r.routine for r in rows], [2]*(length-2)+[10,0])
            self.assertEqual([r.inhibit for r in rows], [0]*(length-2)+[int(bool(hit))]*2)
        edge = self.data[EDGE][-2]
        self.assertEqual((edge.parts[2].x-1-edge.incoming[0], edge.hits[0].remaining & 127), (14+5,25))
        self.assertEqual(overlap(self.data[EDGE][-1], False), (n.CENTER,))

    def test_charged_frontier_and_repeated_contacts(self):
        for req, first, masks, health in (
            (UPPER,2477,[2,6,6,6,7,7,6,6,6,2],30),
            (MIDDLE,2500,[2,4,4,4,5,5,5,4,4],25),
            (LOWER,2556,[4,4,8,9,9,8],28),
        ):
            rows = self.data[req]
            self.assertEqual(contacts(rows), list(enumerate(masks, first)))
            self.assertEqual([r.player for r in rows], [(3914,1967)]*48)
            self.assertEqual([r.phase for r in rows], [0]*11+[2]*18+[4]*18+[0])
            self.assertEqual([r.saved for r in rows], [0]*11+[2]*18+[4]*19)
            self.assertEqual([r.routine for r in rows], [2]*46+[10,0])
            self.assertEqual([r.inhibit for r in rows], [0]*48)
            self.assertEqual([r.incoming for r in rows[28:32]],
                             [(4026,1964),(4032,1964),(4032,1964),(4026,1964)])
            self.assertEqual(rows[-1].parts[2].health, health)
        middle = self.data[MIDDLE]
        self.assertEqual([r.parts[2].health for r in middle[26:35]], [30,157,156,155,27,27,27,154,153])
        self.assertEqual([r.hits[0].slot for r in middle[26:34]], [n.CENTER]*3+[n.BODY]*3+[n.CENTER]*2)

    @unittest.skipUnless(MANAGED, "Use --managed with b278f85d")
    def test_managed_dispatch(self):
        checks = {req: [] for req in REQUESTS}
        headers, boxes = {}, {req: [] for req in REQUESTS}
        for line in commands(os.environ["XSHARP_TEST_CLOCK_BUILD"], self.data.items()):
            kind, launch, charged, walk, *values = line.split()
            req = n.Attack(int(launch), bool(int(charged)), int(walk))
            fields = tuple(map(int, values))
            if kind == "CHECK":
                checks[req].append(fields)
            elif kind == "BOX":
                boxes[req].append(fields)
            elif kind == "HEAD":
                headers[req] = fields
            else:
                self.fail(line)
        for req in REQUESTS:
            # Resolved damage, reflector, enabled and invincible masks, armor HP.
            self.assertEqual(headers[req], (4 if req.charged else 2, 10,14,11,30))
            self.assertEqual(boxes[req], [(0,-3,-6,2,6,1), (1,-21,-36,11,-20,1),
                                          (2,-13,-35,15,9,0), (3,-4,11,14,39,1)])
            rows = self.data[req]
            self.assertEqual(len(checks[req]), len(rows))
            differences = []
            armor = 30
            for i, (state, r) in enumerate(zip(checks[req], rows, strict=True)):
                (age, geometry, raw, actor, response, hp, routine, phase, debit,
                 broad, x, y, enabled, unmirrored) = state
                self.assertEqual(age, i)
                self.assertEqual(geometry, broad)
                self.assertEqual(raw, geometry if i < len(rows)-1 or req == EDGE else 0)
                priority = raw & 14
                self.assertEqual(actor, priority & -priority)
                if (x,y) != r.incoming:
                    differences.append((i,x,y))
                if actor:
                    if actor == 4:
                        armor = max(0, armor-(4 if req.charged else 2))
                        self.assertEqual(response, 8 if armor else 6)
                    else:
                        self.assertEqual(response, 4)
                self.assertEqual(hp, armor)
                self.assertEqual(enabled, 14 if armor else (10 if actor else 0))
                self.assertEqual(debit, (16 if req.charged else 128) if actor else 0)
                if req != EDGE and i < len(rows)-1:
                    self.assertEqual((routine,phase), (r.routine,r.phase))
                if req == EDGE and i == 13:
                    self.assertEqual((geometry, unmirrored, actor, x, y), (0,4,0,4014,1963))
            self.assertEqual(differences, [(14,4020,1963)] if req == EDGE else [])

        def answered(req):
            return [(req.launch+s[0], s[3], s[5]) for s in checks[req] if s[3]]

        self.assertEqual(answered(CAP), [(2493,2,30)])
        self.assertEqual(answered(MISS), [])
        self.assertEqual(answered(INNER), [(2520,4,28)])
        self.assertEqual(answered(EDGE), [(2519,4,28)])
        self.assertEqual(answered(FOOT), [(2563,8,30)])
        self.assertEqual(answered(UPPER), [(t,2,30) for t in range(2477,2487)])
        self.assertEqual(answered(MIDDLE), [(2500,2,30)] + [(2501+i,4,hp)
                         for i,hp in enumerate((26,22,18,14,10,6,2,0))])
        self.assertEqual([s[1:4] for s in checks[MIDDLE][28:32]], [(5,5,4)]*4)
        self.assertEqual(answered(LOWER), [(2556,4,26),(2557,4,22)] +
                         [(t,8,22) for t in range(2558,2562)])


if __name__ == "__main__":
    if REPLAY:
        sys.argv[1:] = []
    unittest.main()
