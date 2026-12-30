"""B98/B99. Compare the first free move to unbroken movement and test the displayed poses."""

from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import unittest

import linux_x2_moth_refill as refill
from linux_movie_audit import require
import native_x2_pararoid_shot as shot


room = refill.room
LAST_BLINK = 1138
PLAYER = 0x09D8
ITEM = 0x1518
GROUP = frozenset((PLAYER, *room.SLOPE.FIXED))
ENABLED = os.getenv("XSHARP_TEST_X2_REFILL") and os.getenv("XSHARP_TEST_ROM_X2")


def checkpoint(image, data):
    """Start on the last occupied body visit, before the game allocates the drop."""
    p = shot.chassis(image, False)
    p.d = 0
    p.p |= shot.M | shot.X
    p.run(0x00CE41, limit=1500)
    p.put(0x7F5E, 0)
    for addr, value in zip(shot.CELLS, shot.AFTER, strict=True):
        p.put(addr, value, 2)
    for i, mask in enumerate(shot.BINDINGS):
        p.put(0x7EFFC0+i, mask)
    # $01:C3A5 saves the pre-lock maximum outside the 8 KiB observation.
    # Recreate all three saved words at their writer. The +18 player has
    # moved before the body, but the camera still uses the +17 requests.
    before = room.block(data, 17)
    p.d = room.PARENT
    p.p |= shot.M | shot.X
    for a in (p.d+5, p.d+8, 0x1E70, 0x1E78, 0x1E7E):
        p.put(a, room.u16(before, a), 2)
    p.put(0x09DD, room.u16(room.block(data, 18), 0x09DD), 2)
    p.run(0x01C395, stop={0x01C3D5})
    require(p.pc == 0x01C3D5 and [p.word(a) for a in (0x7FCDB1, 0x7FCDB3, 0x7FCDB5)] ==
            [3312, 256, 256], "Incorrect pre-lock camera requests")
    p.d = 0
    for addr, value in enumerate(room.block(data, LAST_BLINK)):
        p.put(addr, value)
    require((p.word(room.PARENT), p.byte(room.PARENT+10), p.byte(room.CHASSIS),
             p.byte(ITEM), p.byte(PLAYER+39)) == (0x0401, 0x12, 0, 0, 27),
            "Expected a defeated S-38, vacant drop slot and one missing HP")
    return p


def movement(p):
    return (p.word(PLAYER+2), *(256*p.word(PLAYER+a)+p.byte(PLAYER+a-1) for a in (5, 8)),
            p.word(PLAYER+26), p.word(PLAYER+28), p.byte(PLAYER+23), p.byte(PLAYER+19))


class ControllerWindow(unittest.TestCase):
    def test_only_the_jump_button_changes(self):
        walk, jump = refill.pads(False), refill.pads(True)
        self.assertEqual(walk[:room.LAST], room.controller(False, None))
        self.assertEqual(walk[room.LAST:], (256,)*83)
        self.assertEqual([(i, a ^ b) for i, (a, b) in enumerate(zip(walk, jump, strict=True), 1)
                          if a != b], [(i, 0x8000) for i in range(1148, 1179)])

    def test_display_window_must_leave_a_following_sample(self):
        p = Path("refill")
        for n in (-1, True, 1.5, refill.END):
            with self.assertRaises(ValueError):
                room.script(p, "normal", pads=refill.pads(False), first=n)
        for view in refill.VIEWS:
            self.assertEqual(room.script(p, view), room.script(p, view, first=0))
            text = room.script(p, view, pads=refill.pads(False), first=938)
            self.assertIn("if i<1506 then return end", text)
            self.assertIn("if i>=1506 then client.screenshot", text)
            self.assertLess(text.index('block(low,"WRAM",8192)'), text.index("if i<1506 then return end"))


@unittest.skipUnless(ENABLED, "Set XSHARP_TEST_X2_REFILL and XSHARP_TEST_ROM_X2")
class RefillContact(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = refill.load_game("X2")
        cls.root = Path(os.environ["XSHARP_TEST_X2_REFILL"])
        cls.runs = refill.pair(cls.root)

    def test_first_free_input_consumes_one_script_tick(self):
        for jump, (data, _, _, _) in zip((False, True), self.runs, strict=True):
            p = checkpoint(self.image, data)
            contact = 1160 if jump else 1176
            inputs = refill.pads(jump)
            action = 6 if jump else 4
            if jump:
                pose, ticks, x, y, speed = 153, 4, 739190, 99187, 595
            else:
                pose, ticks, x, y, speed = 12, 3, 744350, 110551, 0
            for n in range(LAST_BLINK+1, refill.END+1):
                age = n-contact
                if age == 0:
                    # Paired counterfactual. Remove only occupancy before the contact pass.
                    free = deepcopy(p)
                    free.put(ITEM, 0)
                _, trace = shot.advance(p, inputs[n-1])
                self.assertEqual(shot.differences(p, room.block(data, n)), [], (jump, n))
                current = room.block(data, n)
                for a in (0x1E5D, 0x1E60, 0x1E6E, 0x1E70, 0x1E78, 0x1E7E):
                    self.assertEqual(p.word(a), room.u16(current, a), (jump, n, hex(a)))
                if n in (1139, 1140, 1141, 1142):
                    # Claim, initial draw, rising velocity setup, first integrated rise.
                    self.assertEqual((p.byte(room.PARENT), p.byte(ITEM), p.byte(ITEM+10)), (0, 1, 2))
                    self.assertEqual((p.byte(ITEM+14), p.word(ITEM+28)),
                                     ((0, 0xFFC9), (129, 0xFFC9), (1, 757), (129, 702))[n-1139])
                    self.assertEqual(0x01D49B in trace, n == 1141)
                    self.assertEqual(0x01D4BF in trace, n == 1142)
                if not 0 <= age <= 6:
                    continue
                self.assertEqual(p.byte(PLAYER+39), 27+int(age >= 4))
                self.assertEqual(p.byte(0x1F24), 0)
                self.assertEqual([p.byte(a) for a in range(0x1F25, 0x1F2C)], [int(age < 5)]*7)
                self.assertEqual(p.byte(0x0A7B), {0: 0x98, 5: 0x80 | action}.get(age, 0))
                for pc, expected in ((0x01D5EE, age == 0), (0x08DC64, age == 0),
                                     (0x08A734, 1 <= age <= 5), (0x01D62A, 1 <= age <= 4),
                                     (0x01D64D, age == 4), (0x01D65F, age == 5),
                                     (0x08DC9C, age == 5), (0x08962B, age == 6),
                                     (0x08C314, age >= 5)):
                    self.assertEqual(pc in trace, expected, (jump, n, hex(pc)))
                if age < 6:
                    self.assertEqual((p.byte(0x0A42), p.byte(0x0A7E)), (action, 2))
                    self.assertEqual(movement(p), (0x0200 | action if not age else 0x18,
                                                   x, y, 376, speed, pose, ticks))
                    if age == 0:
                        self.assertEqual(p.byte(ITEM+39), 8)
                        shot.advance(free, inputs[n-1])
                        self.assertEqual(movement(p), movement(free))
                else:
                    vy = speed-64 if jump else 0
                    self.assertEqual(movement(p), (0x0200 | action, x+376, y-vy, 376, vy, pose, ticks-1))
                    shot.advance(free, inputs[contact])
                    self.assertEqual(movement(p), movement(free))
                    self.assertEqual(free.byte(PLAYER+39), 27)
                    self.assertEqual(p.word(ITEM), 0)

    def test_blinks_and_first_free_display(self):
        for jump, (data, domains, _, _) in zip((False, True), self.runs, strict=True):
            base = self.root/("b99jump" if jump else "b99walk")
            contact = 1160 if jump else 1176
            count, visible = (478, 468) if jump else (527, 527)
            total = Counter()
            partial = {}
            displays = {}
            for n, counts, group, drop, body, losses in displayed(base, jump, self.image, data, domains):
                total.update(counts)
                w = room.block(data, n)
                if 959 <= n <= 1138:
                    self.assertTrue(w[room.PARENT])
                    self.assertEqual(counts["body"], 401 if not w[0x9CC] & 1 else 0)
                    if losses:
                        partial[n] = (len(body), losses)
                if n in (1139, 1140):
                    self.assertEqual((w[room.PARENT], w[ITEM], w[ITEM+10]), (0, 1, 2))
                self.assertEqual(len(drop), 124 if n == 1140 or 1142 <= n <= contact else 0, n)
                if contact <= n <= contact+6:
                    self.assertEqual(counts["player"], count)
                    self.assertEqual(len(group), visible if n == contact else count)
                    displays[n-contact] = group
                    if n == contact:
                        last_item = drop
            self.assertEqual(total["points"], 42629 if jump else 187061)
            self.assertEqual(total["visible"], 40771 if jump else 138284)
            if not jump:
                self.assertEqual(partial, {
                    959: (343, {0x1878: 2, 0x1898: 38, 0x10D8: 18}),
                    961: (318, {0x1878: 4, 0x1898: 37, 0x18D8: 42}),
                    963: (322, {0x1898: 35, 0x18D8: 44}),
                    965: (348, {0x18D8: 53}),
                })
            # X's unoccluded colors remain unchanged through release.
            self.assertEqual(displays[0], {k: v for k, v in displays[1].items() if k not in last_item})
            for age in range(2, 6):
                self.assertEqual(displays[age], displays[1])
            dx, dy = (1, -2) if jump else (2, 0)
            self.assertEqual(displays[6], {(x+dx, y+dy): v for (x, y), v in displays[1].items()})


def displayed(base, jump, image, data, domains):
    """Resolve queue n against the *next* OAM and pair of 256×224 screen observations."""
    folder = base/"normal"
    start = refill.first(jump)
    logic, ports = (room.records(folder, file, refill.END, first=start)
                    for file in ("logic.csv", "ports.csv"))
    watched = GROUP | {room.PARENT, ITEM}
    for n in range(start, refill.END):
        w = room.block(data, n)
        previous = room.block(data, n-1)
        require(all(p["clock"] == previous[0x9CC] for p in ports[n]) and
                tuple((p["address"]-0x60000, p["value"]) for p in ports[n]) == room.WRITES,
                f"Changed PPU writes +{n}")
        actors, reserve = room.command(folder, n, w, logic[n])
        oam, cgram, vram = room.decode(folder, n+1, domains[room.START+n+1])
        parts, entries = room.projection(image, w, actors, reserve, oam)
        owners = [0]*reserve + [p.owner for p in parts]
        _, _, rejected = room.fetch_rows(entries)
        points, cut = room.coverage(entries, vram, rejected)
        require(all(owners[i] not in watched for hits in cut.values() for i, _ in hits),
                f"Review dropped OBJ columns +{n}")
        plane = room.Plane(w, vram, cgram)
        screens = room.views(base, n, refill.VIEWS)
        counts, losses = Counter(), Counter()
        player, drop, body = {}, set(), set()
        for xy, hits in points.items():
            participants = {owners[k] for k, _ in hits}
            if participants.isdisjoint(watched):
                continue
            slot, addr = hits[0]
            label, _, expected = room.colors(entries[slot], plane.palette[addr],
                                              plane.layers(*xy), plane.palette[0])
            actual = tuple(room.rgb5(im[xy]) for im in screens)
            require(expected[:2] == actual, f"Changed screen +{n} at {xy}")
            winner = owners[slot] if label.startswith("OBJ") else label
            counts["points"] += 1
            if not participants.isdisjoint(GROUP):
                counts["player"] += 1
                if winner in GROUP:
                    player[xy] = actual[0]
            if winner == ITEM:
                drop.add(xy)
            if room.PARENT in participants:
                counts["body"] += 1
                if winner == room.PARENT:
                    body.add(xy)
                else:
                    losses[winner] += 1
        counts["visible"] = len(player)
        yield n, counts, player, drop, body, losses


if __name__ == "__main__":
    unittest.main()
