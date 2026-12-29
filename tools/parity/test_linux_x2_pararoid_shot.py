"""B162. Separate native hit boxes from the opacity of the attacking actor and X."""
from collections import Counter
import os
from pathlib import Path
import unittest

import linux_x2_pararoid_order as room
from linux_movie_audit import require
from native_x2_pararoid_shot import paired, END

PLAYER, SHOT = 0x9D8, 0x1318
PLAYER_GROUP = frozenset((PLAYER, *room.SLOPE.FIXED))
VISITS = (541, 542, 543, 1107, 1108, 1109, *range(1219, END))


def gap(a, b):
    """Distance between nearest pixel centers in the maximum norm, zero for an intersection."""
    return min((max(abs(x-u), abs(y-v)) for x, y in a for u, v in b), default=None)


def inspect(base):
    """Run on the six contact-adjacent body commands and on all final shot commands with a display."""
    low, domains, _, warnings = paired(base)
    folder = base/"normal"
    image = room.asm.load_game("X2")
    require((folder/"source.sfc").read_bytes() == image, "Decoder and movie revisions differ")
    logic = room.records(folder, "logic.csv", END)
    ports = room.records(folder, "ports.csv", END)
    output = {}
    for s in VISITS:
        w = room.block(low, s)
        previous = room.block(low, s-1)
        require(all(r["clock"] == previous[0x9CC] for r in ports[s]) and
                [(p["address"]-0x60000, p["value"]) for p in ports[s]] == list(room.WRITES),
                f"Unexpected PPU state +{s}")
        actors, reserve = room.command(folder, s, w, logic[s])
        oam, cgram, vram = room.decode(folder, s+1, domains[room.START+s+1])
        packed, entries = room.projection(image, w, actors, reserve, oam)
        owners = [0]*reserve+[p.owner for p in packed]
        _, _, rejected = room.fetch_rows(entries)
        points, cut = room.coverage(entries, vram, rejected)
        plane = room.Plane(w, vram, cgram)
        screens = room.views(base, s, room.FLIGHT[:2])
        target = 0xD98 if s < 1000 else room.FAR if s < 1200 else SHOT
        effects = {a.owner for a in actors if 0x1818 <= a.owner < 0x1D18 and w[a.owner+10] == 0x2B}
        ids = PLAYER_GROUP | {target} | effects
        require(all(owners[i] not in ids for hits in cut.values() for i, _ in hits),
                f"Check columns dropped by fetch on +{s}")
        body, group, threat, visible = set(), set(), set(), set()
        winners, debris = Counter(), Counter()
        debris_first = None
        first = None
        for (x, y), hits in sorted(points.items(), key=lambda t: (t[0][1], t[0][0])):
            participants = {owners[i] for i, _ in hits}
            if not participants.intersection(ids):
                continue
            slot, addr = hits[0]
            label, _, expected = room.colors(entries[slot], plane.palette[addr], plane.layers(x, y), plane.palette[0])
            colors = tuple(room.rgb5(im[x, y]) for im in screens)
            require(expected[:2] == colors, f"Unexpected pixel +{s} at {x},{y} with {label}")
            if PLAYER in participants:
                body.add((x, y))
            if PLAYER_GROUP.intersection(participants):
                group.add((x, y))
            winner = owners[slot] if label.startswith("OBJ") else label
            if winner in effects:
                debris["visible"] += 1
                if (x, y) in group:
                    debris["overPlayer"] += 1
                if target in participants:
                    debris["overAttacker"] += 1
                    if debris_first is None:
                        debris_first = (x, y, winner, slot, addr)
            if target not in participants:
                continue
            threat.add((x, y))
            winners[winner] += 1
            if winner == target:
                visible.add((x, y))
                if first is None:
                    first = (x, y, slot, addr, colors[0])
        records = [(a.x, a.y, a.queue, a.attr, a.group, a.pose & 127) for a in actors if a.owner == target]
        cells = [e for e in entries[:len(owners)] if owners[e.slot] == target]
        output[s] = dict(hp=w[0x9FF], actor=records, cells=cells, winners=dict(winners), first=first,
                         masks=(len(body), len(group), len(threat), len(visible)),
                         effects=(len(effects), dict(debris), debris_first),
                         overlaps=(len(body & threat), len(group & threat)), gap=gap(group, threat))
    return output, warnings



class Masks(unittest.TestCase):
    def test_separation_in_pixel_centers(self):
        before = {(11, 10), (10, 11)}
        self.assertIsNone(gap(before, set()))
        self.assertEqual(gap(before, {(10, 11)}), 0)
        self.assertEqual(gap(before, {(11, 11)}), 1)
        self.assertEqual(gap(before, {(40, 27), (8, 8)}), 3)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2") and os.getenv("XSHARP_TEST_PARAROID_SHOT"),
                     "Requires X2 USA and both private shot trials")
class DisplayedHits(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rows, cls.warnings = inspect(Path(os.environ["XSHARP_TEST_PARAROID_SHOT"]))
        print("Renderer warnings", cls.warnings)

    def test_upper_guard_has_an_earlier_overlap(self):
        self.assertEqual([self.rows[s]["hp"] for s in (541, 542, 543)], [28, 27, 27])
        self.assertEqual([self.rows[s]["overlaps"] for s in (541, 542, 543)],
                         [(45, 45), (63, 63), (21, 21)])
        r = self.rows[542]
        self.assertEqual(r["masks"], (517, 527, 265, 141))
        self.assertEqual(r["winners"], {0x1A58: 61, 0xD98: 141, 0xB28: 58, PLAYER: 5})
        self.assertEqual(r["first"], (196, 151, 49, 207, 5252))
        self.assertEqual(r["effects"], (2, {"visible": 120, "overAttacker": 61}, (194, 151, 0x1A58, 28, 198)))
        self.assertEqual(self.rows[541]["effects"],
                         (3, {"visible": 208, "overAttacker": 4}, (187, 157, 0x1978, 27, 207)))

    def test_far_arm_has_no_shared_opaque_point(self):
        steps = (1107, 1108, 1109)
        self.assertEqual([self.rows[s]["hp"] for s in steps], [27, 26, 26])
        self.assertEqual([self.rows[s]["gap"] for s in steps], [17, 13, 5])
        r = self.rows[1108]
        self.assertEqual(r["actor"], [(3035, 381, 4, 0x69, 0x14, 36)])
        self.assertEqual(r["masks"], (353, 355, 201, 66))
        self.assertEqual(r["winners"], {0xE98: 135, room.FAR: 66})
        self.assertEqual(r["first"], (233, 136, 66, 207, 5252))
        self.assertEqual(r["effects"], (0, {}, None))

    def test_shot_before_and_after_rebound(self):
        for s in range(1219, END):
            r = self.rows[s]
            self.assertEqual(r["hp"], 26 if s < 1235 else 25)
            self.assertEqual(r["overlaps"], (0, 0))
            if s <= 1221 or s in (1236, 1238):
                self.assertEqual((r["actor"], r["cells"], r["gap"]), ([], [], None))
                continue
            actor, = r["actor"]
            self.assertEqual(actor[2:], (0, 0x29, 0x14, 47))
            entry, = r["cells"]
            self.assertEqual((entry.slot, entry.side, entry.tile, entry.attr), (16, 8, 0x5C, 0x29))
            self.assertEqual(r["masks"][2:], (53, 53))
            self.assertEqual(r["winners"], {SHOT: 53})
        self.assertEqual([self.rows[s]["gap"] for s in range(1222, END)],
                         [38, 35, 33, 31, 29, 25, 22, 18, 16, 13, 12, 8, 5, 3, None, 1, None, 5])
        self.assertEqual(self.rows[1222]["first"], (215, 146, 16, 207, 5252))
        self.assertEqual(self.rows[1235]["first"], (169, 149, 16, 207, 5252))
        self.assertEqual(self.rows[1235]["effects"], (0, {}, None))
        self.assertEqual(self.rows[1235]["cells"][0], room.Entry(16, 166, 149, 0x5C, 0x29, 8))


if __name__ == "__main__":
    unittest.main()
