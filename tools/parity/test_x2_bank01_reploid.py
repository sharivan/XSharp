"""X2 USA Hanged Reploid probes."""

from copy import deepcopy
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT, load_game
from native_probe import Probe


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


def arm_shot(p, x, y, slot=0x10D8):
    # Synthetic ID 2 overlap uses the real $06:B5EA descriptor.
    p.put(slot, 1)
    p.put(slot + 1, 2)
    p.put(slot + 10, 2)
    p.put(slot + 0x20, 0xB5EA, 2)
    p.put(slot + 5, x, 2)
    p.put(slot + 8, y, 2)


def hanging_actor(image):
    d = 0x0D18
    p = Probe(image, db=6, d=d)
    p.put(d, 1)
    p.put(d + 10, 0x11)
    p.put(d + 5, 373, 2)
    p.put(d + 8, 872, 2)
    p.put(0x1818, 1)
    p.put(0x7F8300 + p.byte(0x06A36E), 43)
    p.put(0x9DD, 324, 2)
    p.put(0x9E0, 879, 2)
    p.put(0x1E5D, 196, 2)
    p.put(0x1E60, 760, 2)
    p.run(0xD211)
    p.run(0xD211)
    return p


def head_overlap_samples(image, ys=(838, 859, 864, 890)):
    """Replay a body hit, then offer one independent shot to both upper zones."""
    rows = []
    for step in (0, 6, 8):
        p = hanging_actor(image)
        d = p.d
        arm_shot(p, 374, 880)
        p.run(0xD211)
        p.put(0x10D8, 0)
        p.put(0x9DD, 341 if step == 8 else 324, 2)
        for _ in range(80):
            if p.byte(d + 2) == 8 and p.byte(d + 3) == step:
                break
            p.run(0xD211, limit=3500)
        else:
            raise AssertionError(f"Missing surviving-head step {step}")
        state = p
        for y in ys:
            p = deepcopy(state)
            slot = 0x1118
            arm_shot(p, 374, y, slot)
            desc = 0x060000 + p.word(slot + 0x20)
            dx, dy, hw, hh = span(p, desc, 4)
            center_x = p.word(slot + 5) + ((dx ^ 128) - 128)
            center_y = p.word(slot + 8) + ((dy ^ 128) - 128)
            row = dict(actorX=p.word(d + 5), actorY=p.word(d + 8), facing=p.byte(d + 17),
                       state=p.byte(d + 2), step=step, playerX=p.word(0x9DD), shotX=p.word(slot + 5),
                       shotY=y, shotFacing=p.byte(slot + 17), boxX=center_x - hw, boxY=center_y - hh,
                       width=2 * hw, height=2 * hh)
            p.put(0x9D3, 0)
            p.put(0x9D6, 0xD0, 2)
            p.run(0xD211, limit=3500)
            head = any(pc in p.trace for pc in (0x01C192, 0x01C1E0, 0x01C126))
            support = 0x01C114 in p.trace
            row.update(zone=1 if support else (2 if head else 0), nextRoutine=p.byte(d + 1),
                       nextState=p.byte(d + 2), nextStep=p.byte(d + 3), burst=p.trace.count(0x08E0F0),
                       drop=p.trace.count(0x08DFF5), item=p.word(0x1522), seed=p.word(0x9D6),
                       support=p.word(d + 0x36), hp=p.byte(d + 0x27), command=p.byte(0x9A2) if p.byte(0x9D3) else 0)
            rows.append(row)
    return rows


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank01Reploid(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def opening_map(self, p):
        # Index a synthetic scene map by tile type. Only the supplied 16x12
        # collision cells are populated. Their $3B type maps to solidity $3B.
        path = ROOT / "XSharp.Tests/Fixtures/Enemies/hanged-reploid-maps.txt"
        p.put(0x9C2, 0x7EB000, 3)
        p.put(0x7EB03B, 0x3B)
        for i, line in enumerate(path.read_text().splitlines()):
            for j, tile in enumerate(bytes.fromhex(line)):
                x, y = 320 + j * 16, 832 + i * 16
                index = x // 256
                p.put(0x7EE800 + index + 32 * (y // 256), index)
                p.put(0x7E2800 + 512 * index + 32 * (y // 16 % 16) + 2 * (x // 16 % 16), tile, 2)

    def capture(self, name):
        path = ROOT / "docs/enemies/native/captures" / f"hanged-reploid-{name}.csv"
        with path.open(newline="") as stream:
            return [{k: int(v) for k, v in r.items()} for r in csv.DictReader(stream)]

    def initial_state(self, rows):
        init = rows[0]
        d = init["slot"]
        p = self.probe(d)
        self.opening_map(p)
        p.put(0x1818, 1)  # first effect slot occupied, support allocated at $1838
        p.put(d, 1)
        p.put(d + 10, init["id"])
        p.put(d + 4, init["x"], 3)
        p.put(d + 7, init["y"], 3)
        p.put(0x7F8300 + p.byte(0x06A36E), rows[1]["facing"])  # scene attributes
        return d, p

    def check_actor(self, p, r, opening=False):
        d = r["slot"]
        single = dict(id=10, mode=1, state=2, step=3, hp=39, timer=19, pose=23, flags=15, facing=17)
        pairs = dict(vx=26, vy=28, anim=20, chain=54)
        if opening:
            single.update(gravity=30, contact=43, hop=53, timer33=51)
            pairs.update(swayAnchor=56)
        else:
            single.update(f35=53, f33=51)
        values = {k: p.byte(d + n) for k, n in single.items()}
        values.update({k: p.word(d + n) for k, n in pairs.items()})
        values.update(x=p.word(d + 5) * 256 + p.byte(d + 4), y=p.word(d + 8) * 256 + p.byte(d + 7))
        self.assertEqual(values, {k: r[k] for k in values}, (r["frame"], d))

    def test_dispatch_replays_all_1013_opening_visits_and_18_commands(self):
        rows = self.capture("opening")
        requests = [tuple(r.values()) for r in self.capture("opening-cues")]
        self.assertEqual((len(rows), len(requests)), (1014, 18))
        d, p = self.initial_state(rows)
        actual = []
        for r in rows[1:]:
            for addr, key in ((0x9DD, "playerX"), (0x9E0, "playerY"), (0x1E5D, "camX"), (0x1E60, "camY")):
                p.put(addr, r[key], 2)
            for addr in (*range(0xE9, 0xEF), 0xA4, 0x9D3):
                p.put(addr, 0)
            p.d = d
            p.run(0xD211, limit=3500)
            self.check_actor(p, r, opening=True)
            if p.byte(0x9D3):
                self.assertEqual(p.byte(0x9D3), 2, r["frame"])
                actual.append((r["frame"], d, p.byte(d + 10), p.byte(0x9A2)))
        self.assertEqual(actual, requests)

    def test_surviving_head_733_visits_with_real_receiver_and_593_hostile_shot_rows(self):
        rows = self.capture("head-actors")
        requests = [tuple(r.values()) for r in self.capture("head-cues")]
        hit, = self.capture("head-zones")
        self.assertEqual((len(rows), len(requests), hit["selector"], hit["descriptor"]), (1327, 13, 4, 0xC2F4))
        d, p = self.initial_state(rows)
        slots = range(0x1318, 0x1518, 64)
        active = set()
        actual = []
        visits = 0
        for r in rows[1:]:
            frame = r["frame"]
            if r["slot"] == d:
                self.assertFalse(active)
                visits += 1
                p.put(0x9DD, r["px"], 2)
                p.put(0x9E0, r["py"], 2)
                p.put(0x1E5D, r["px"] - 128, 2)
                p.put(0x1E60, 760, 2)
                for addr in (*range(0xE9, 0xEF), 0xA4, 0x9D3):
                    p.put(addr, 0)
                if frame == hit["frame"]:
                    arm_shot(p, 374, 880)
                if frame == hit["frame"] + 1:
                    p.put(0x10D8, 0)
                # Hostile shots precede the parent, so a new shot retains mode zero.
                before = {s for s in slots if p.byte(s) and not p.byte(s + 2)}
                p.run(0xD15A, limit=3500)
                if p.byte(0x9D3):
                    self.assertEqual(p.byte(0x9D3), 2)
                    self.assertIn(0x02D7FC, p.trace)
                    slot, = (s for s in before if p.byte(s + 2) == 2)
                    actual.append((frame, slot, p.byte(slot + 10), p.byte(0x9A2)))
                    p.put(0x9D3, 0)
                p.d = d
                p.run(0xD211, limit=3500)
                if frame == hit["frame"]:
                    self.assertIn(0x01BF35, p.trace)
                if p.byte(0x9D3):
                    self.assertEqual(p.byte(0x9D3), 2)
                    actual.append((frame, d, p.byte(d + 10), p.byte(0x9A2)))
                active = {s for s in slots if p.byte(s)}
            else:
                active.remove(r["slot"])
            self.check_actor(p, r)
        self.assertFalse(active)
        self.assertEqual(visits, 733)
        self.assertEqual(actual, requests)

    def test_c192_zone_order_over_243_vertical_samples(self):
        rows = head_overlap_samples(self.image, ys=range(810, 891))
        self.assertEqual(len(rows), 243)
        for r in rows:
            step, y = r["step"], r["shotY"]
            self.assertEqual((r["actorX"], r["actorY"], r["facing"], r["state"]), (374, 872, 43, 8))
            self.assertEqual((r["shotX"], r["shotFacing"], r["boxX"], r["boxY"], r["width"], r["height"]),
                             (374, 0, 349, y - 9, 38, 18))
            first_head = 845 if step else 863
            zone = 1 if 814 <= y < first_head else (2 if first_head <= y <= 873 else 0)
            self.assertEqual(r["zone"], zone, (step, y))
            immediate = zone == 2 and step != 0
            normal = step or 2
            target = (4, 4, step) if immediate else (2, 8, (normal, 10, 12)[zone])
            self.assertEqual((r["nextRoutine"], r["nextState"], r["nextStep"]), target)
            self.assertEqual((r["support"], r["hp"]), (0, 0 if immediate else 128) if zone else (0x1838, 1))
            burst = immediate or step == 0
            self.assertEqual((r["burst"], r["command"]), (burst, 0x23 if burst else 0))
            self.assertEqual((r["drop"], r["item"], r["seed"]),
                             (1, 0x202, 0x2D2) if immediate else (0, 0, 0xD0))

    def test_c242_falling_head_probes_before_gravity_and_defers_the_drop(self):
        for y in (963, 964):
            p = hanging_actor(self.image)
            d = p.d
            self.opening_map(p)
            p.put(d + 2, 8)
            p.put(d + 3, 10)
            p.put(d + 8, y, 2)
            p.put(d + 0x36, 0, 2)
            p.put(0x9D6, 0xD0, 2)
            p.run(0xD211)
            self.assertIn(0x01C242, p.trace)
            self.assertNotIn(0x08DFF5, p.trace)
            landed = y == 964
            self.assertEqual((p.byte(d + 3), p.word(d + 8), p.byte(d + 7), p.word(d + 0x1C), p.byte(d + 43)),
                             (12, 967, 0, 0, 4) if landed else (10, 963, 64, 0xFFC0, 0))
            if landed:
                p.run(0xD211)
                self.assertEqual(span(p, d + 1, 3), bytes((4, 4, 12)))
                self.assertEqual((p.word(0x1522), p.word(0x1520), p.word(0x09D6)), (0x202, 967, 0x02D2))
                self.assertLess(p.trace.index(0x08E0F0), p.trace.index(0x08DFF5))

    def test_body_burst_restores_y_and_consumes_all_fragment_attempts_even_when_full(self):
        for free in (0, 2, 6):
            p = hanging_actor(self.image)
            d = p.d
            arm_shot(p, 374, 880)
            p.run(0xD211)
            p.put(0x10D8, 0)
            for slot in range(0x1858 + free * 32, 0x1D18, 32):
                p.put(slot, 1)
            p.run(0xD211)
            self.assertEqual((p.word(d + 8), p.word(d + 0x1A), p.byte(d + 0x35)), (872, 0, 6))
            self.assertEqual((p.byte(d + 3), p.byte(d + 0x27), p.byte(0x9A2)), (2, 1, 0x23))
            self.assertEqual((p.word(0x1862), p.word(0x185D), p.word(0x1860)),
                             (0x502, 374, 884) if free else (0, 0, 0))
            p.run(0xD211, limit=3000)
            self.assertEqual((p.trace.count(0xDA97), p.byte(d + 0x35)), (5, 0))
            self.assertEqual((p.byte(d + 3), p.byte(d + 0x33)), (4, 40))
            children = [p.word(slot + 10) for slot in range(0x1878, 0x1918, 32)]
            self.assertEqual(children, [0x982B - i * 256 if i + 1 < free else 0 for i in range(5)])

    def test_bf9b_hop_uses_right_on_equality_then_retains_direction_until_cycle_end(self):
        for player in (372, 373, 374):
            p = hanging_actor(self.image)
            d = p.d
            p.put(d + 2, 4)
            p.put(d + 3, 6)
            p.put(0x9DD, player, 2)
            p.run(0xD211)
            right = player >= 373
            vx = 384 if right else -384
            self.assertEqual((p.byte(d + 17) & 64, p.word(d + 0x3A)), (64 * right, vx & 0xFFFF))
            self.assertEqual((p.word(d + 26), p.word(d + 28), p.byte(d + 53)), (vx & 0xFFFF, 512, 0))
            p.put(0x9DD, 360 if right else 390, 2)
            for offset, upward in ((5, 512), (10, 896)):
                p.put(d + 3, 12)
                p.put(d + 15, 0x80)
                p.run(0xD211)
                self.assertEqual((p.byte(d + 3), p.byte(d + 53)), (8, offset))
                self.assertEqual((p.word(d + 26), p.word(d + 28)), (vx * (offset // 5) & 0xFFFF, upward))
                self.assertEqual((p.word(d + 20), p.byte(d + 19)), (0xADC8, 7))
            p.put(d + 3, 12)
            p.put(d + 15, 0x80)
            p.put(d + 51, 1)
            p.run(0xD211)
            self.assertEqual((p.byte(d + 3), p.byte(d + 51)), (12, 0))
            p.run(0xD211)
            self.assertEqual(p.byte(d + 3), 6)

    def test_c00c_side_contact_stops_horizontal_motion_after_integration(self):
        p = hanging_actor(self.image)
        d = p.d
        self.opening_map(p)
        p.put(d + 2, 4)
        p.put(d + 3, 10)
        p.put(d + 5, 442, 2)
        p.put(d + 8, 935, 2)
        p.put(d + 26, 384, 2)
        p.put(d + 28, 576, 2)
        p.run(0xD211, limit=3500)
        self.assertLess(p.trace.index(0xD98D), p.trace.index(0x08CD5E))
        self.assertEqual((p.byte(d + 43), p.byte(d + 3), p.byte(0x9D3)), (1, 10, 0))
        self.assertEqual((p.word(d + 5), p.byte(d + 4), p.word(d + 8)), (442, 128, 933))
        self.assertEqual((p.word(d + 26), p.word(d + 28)), (0, 512))


if __name__ == "__main__":
    unittest.main()
