"""Store provenance, exact rectangle reads and independent edge controls for X2 and X3."""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from audit_research_symbols import evidence_ranges, verify
from native_probe import Probe, C, M
import native_x23_contact_boxes as contacts


GAMES = {
    # Entry, standing player descriptor, a normal shot producer and its STA.
    "X2": (0x08D865, 0xA153, 0x0185D9, 0x0185DC),
    "X3": (0x04CC5C, 0xB404, 0x0188F5, 0x0188F8),
}
EXPECTED = {
    # Named methods, distinct stores, boxes, non-qualifying rows, X reads, Y reads, no Y.
    "X2": (32, 68, 56, 60, 6013, 1322, 5),
    "X3": (26, 42, 41, 39, 3747, 2046, 7),
}
AVAILABLE = all(os.environ.get("XSHARP_TEST_ROM_" + g) for g in GAMES)


@unittest.skipUnless(AVAILABLE, "Requires the approved X2 and X3 USA revisions")
class SlotControls(unittest.TestCase):
    def verify_store(self, game):
        image = asm.load_game(game)
        start, player, load, store = GAMES[game]
        p = Probe(image, db=6, d=0x0D18, x=0x09D8, y=0x4498, ix=16, m=16)
        p.put(p.x+32, player, 2)
        p.run(load, stop=(store+2,))
        selected = p.word(p.d+32)
        self.assertEqual(selected, int.from_bytes(asm.read(image, load+1, 2), "little"))
        p.p |= M
        p.run(start)
        # The high byte is unchanged, but a fixture write breaks provenance.
        p.put(0x7E0000+p.d+33, selected >> 8)
        p.run(start)
        self.assertEqual((p.d, p.x, p.y, p.m, p.ix), (0x0D18, 0x09D8, 0x4498, 8, 16))

    def test_x2_slot(self):
        self.verify_store("X2")

    def test_x3_slot(self):
        self.verify_store("X3")


@unittest.skipUnless(AVAILABLE, "Requires the approved X2 and X3 USA revisions")
class ContactDescriptors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.images = {g: asm.load_game(g) for g in GAMES}

    def test_original_store_ends_at_the_same_value_write(self):
        for game, image in self.images.items():
            name = f"{__name__}.SlotControls.test_{game.lower()}_slot"
            rows = contacts.observer(game, image).execute([name])
            load, store = GAMES[game][-2:]
            with self.subTest(game=game):
                receiver = [(r["origin"], r["source"], r["store"], contacts.READERS[game].counts(r)[0])
                            for r in rows if r["index"] == "X"]
                self.assertCountEqual([("immediate", f"{load:06X}", f"{store:06X}", 1),
                                       ("input", None, None, 1)], receiver)
                self.assertEqual(["input"], [r["origin"] for r in rows if r["index"] == "Y"])

    def test_cached_readings_cover_only_verified_four_byte_operands(self):
        for game, image in self.images.items():
            with self.subTest(game=game):
                data = contacts.recorded(game, image)
                asm.verify(contacts.documents(data), contacts.DEST)
                boxes = data["boxes"]
                self.assertEqual(EXPECTED[game], (data["tests"], data["producerCount"], len(boxes),
                                                  len(data["controls"]), sum(b["calls"] for b in boxes),
                                                  sum(b["vertical"] for b in boxes),
                                                  sum(not b["vertical"] for b in boxes)))
                filename = f"docs/parity/native-x23-contact-boxes/{game.lower()}.json"
                physical = set()
                for g, addr, size, digest in evidence_ranges(data, filename):
                    self.assertEqual((game, 4), (g, size))
                    physical.update(verify(image, addr, size, digest, filename))
                self.assertEqual(4*len(boxes), len(physical))
                self.assertEqual(data["distinctBytes"], len(physical))
                self.assertEqual([], list(evidence_ranges(dict(data, romSha1="0"*40), filename)))
                qualified = [i for box in boxes for i in box["witnesses"]]
                self.assertCountEqual(qualified + data["controls"], range(len(data["witnesses"])))
                stores = {data["witnesses"][i]["store"] for i in qualified}
                self.assertEqual(set(contacts.ROUTES[game]["stores"]), stores)

    def test_bad_inputs_cannot_turn_into_evidence(self):
        for game, image in self.images.items():
            rows = contacts.recorded(game, image)["witnesses"]
            with self.subTest(game=game), self.assertRaisesRegex(ValueError, "revision"):
                contacts.report(game, self.images["X3" if game == "X2" else "X2"], rows)
            for origin, change in (("input", {"store": "0188F8"}), ("immediate", {"index": "S"}),
                                   ("immediate", {"reads": {}}), ("immediate", {"slot": "0D19"}),
                                   ("immediate", {"store": "018010"}), ("immediate", {"at": "86B404"}),
                                   ("immediate", {"source": "008888"}), ("immediate", {"at": "06FFFF"})):
                damaged = deepcopy(rows)
                next(row for row in damaged if row["origin"] == origin).update(change)
                with self.subTest(game=game, change=change), self.assertRaises(ValueError):
                    contacts.report(game, image, damaged)

    def test_inclusive_edges_with_each_axis_flag_against_a_standing_peer(self):
        for game, image in self.images.items():
            entry, player = GAMES[game][:2]
            self.assertEqual(asm.read(image, 0x060000+player, 4), bytes((0, 255, 6, 14)))
            for b in contacts.recorded(game, image)["boxes"]:
                w, h = b["halfWidth"] + 6, b["halfHeight"] + 14
                for flags in (0, 0x40, 0x80, 0xC0):
                    p = Probe(image, db=6, d=0x0D18, x=0x09D8, y=0xDA37, ix=16)
                    p.put(p.d+5, 256, 2)
                    p.put(p.d+8, 256, 2)
                    p.put(p.d+17, flags)
                    p.put(p.d+32, int(b["at"][2:], 16), 2)
                    p.put(p.x+32, player, 2)
                    cx = 256 + (-b["x"] if flags & 0x40 else b["x"])
                    cy = 257 + (-b["y"] if game == "X3" and flags & 0x80 else b["y"])
                    for sign in (-1, 1):
                        for dx, dy in ((sign*w, 0), (sign*(w+1), 0), (0, sign*h), (0, sign*(h+1))):
                            with self.subTest(game=game, at=b["at"], flags=flags, dx=dx, dy=dy):
                                p.put(p.x+5, cx+dx, 2)
                                p.put(p.x+8, cy+dy, 2)
                                p.run(entry)
                                self.assertEqual(bool(p.p & C), abs(dx) <= w and abs(dy) <= h)
                                self.assertEqual(max(contacts.READERS[game].reads) in p.trace, abs(dx) <= w)
                                self.assertEqual((p.d, p.x, p.y, p.m, p.ix), (0x0D18, 0x09D8, 0xDA37, 8, 16))
                                if p.p & C:
                                    self.assertEqual(p.word(0 if dx else 2), sign & 0xFFFF)


if __name__ == "__main__":
    unittest.main()
