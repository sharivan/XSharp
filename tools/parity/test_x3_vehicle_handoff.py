"""X3 vehicle replacement at the stage 4 station and the separate $2E selector.

Execute scheduled fixed vehicle, player and station passes with the real map
and a supplied camera and inputs. The posted worker gets serial CPU grants
in a shared scratch map. Queue cursors are reset between passes without
emulating NMI, display or hardware. The $2E tests supply an unproven action.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, N, V, Z, Probe
from test_x3_boot_tail import Retired
from test_x3_vehicle_controls import JUMP, LEFT, RIGHT, SHOT, UP, VEHICLE, boarded, position, vehicle_visit
from test_x3_vehicle_station import CX, CY, STATION, meet, station_map, visit


DOWN = 0x0400
RESOURCES = ((0x32, 960), (0x33, 2048), (0x34, 1376), (0x3A, 1184))


class StationLoad(Probe):
    """Run slot $10 and its normal nested slot $60, before the next actor visit."""

    isolated = 16

    def byte(self, addr):
        if self.pc == 0x8106 and addr & 0xFFFF == 0x09CE:
            return 1
        if self.pc == 0x810F and addr == 0x30 + self.x and self.x != self.isolated:
            return 0
        return super().byte(addr)


def run_load(p):
    model = p.byte(STATION + 52)
    if (p.word(0x40), p.word(0x42), p.byte(0xF2), p.byte(0xA4)) != (0x101, 0xB51C, 0xD0 + 2 * model, 0):
        raise ValueError("Expected one new station task and an empty transfer queue")
    q = StationLoad(p.image, db=6, x=16)
    q._ram = p._ram
    for slot in (16, 96):
        q.put(slot + 0x36, q.word(0x068067 + slot // 8), 2)
    q.run(0x813C, stop=Retired(q), limit=50000)
    resource, length = RESOURCES[model]
    if (q.pc, q.s, q.p & 0x30, q.db, q.d, q.x, q.trace.count(0xB51C), q.trace.count(0xB730),
            q.byte(0x40), q.byte(0x90), q.byte(0xF5), q.word(0x98), q.word(0xF9),
            q.byte(0xA4), q.byte(0x500), q.word(0x501), q.word(0x503), q.word(0x505), q.byte(0x507)) != (
                0x811B, 0x17F, 0x30, 6, 0, 16, 1, 1, 0, 0, 0, resource, length,
                8, 128, 0x7400, length, 0, 127):
        raise ValueError("Unexpected model job, transfer metadata or worker exit")
    return resource


def station_deployment(image):
    """Return post-scheduler rows by visit from the centered admission at zero.

    Stage 4 has all models available and camera top 464. Start on Frog
    for confirm and Chimera for cancel. Model and selection are zero-based.
    Positions x and y are absolute subpixels. Pilot positions are pixels.
    The slot retains stale fields whenever present is zero. A zero resource
    means no task in that visit. Only the cancel case walks off and back.
    """
    histories = {}
    for route, initial, last in (("confirm", 3, 479), ("cancel", 0, 317)):
        p = station_map(image)
        meet(p, initial, 0)
        rows = []
        previous = 0
        for t in range(last + 1):
            if route == "confirm":
                held = {100: DOWN, 102: DOWN, 104: SHOT}.get(t, 0)
            else:
                held = LEFT if 132 <= t <= 186 else {75: DOWN, 77: DOWN, 78: JUMP,
                                                    187: JUMP, 188: RIGHT, 189: RIGHT}.get(t, 0)
            if t:
                p.put(0xA4, 0)
                visit(p, held, held & ~previous)
            previous = held
            resource = run_load(p) if 0x03DA0F in p.trace else 0
            if 0x03A149 in p.trace and t:
                order = (0x0395A6, 0x03A149, 0x0395B3, 0x01804A, 0x0395C9, 0x0395D2,
                         0x0395D5, 0x048000, 0x03D6B3)
                first = p.trace.index(order[0])
                indexes = [p.trace.index(pc, first) for pc in order]
                if indexes != sorted(indexes):
                    raise ValueError("Unexpected reboarding order")
            x, y = position(p)
            rows.append(dict(visit=t, held=held, x=x, y=y, pilot_x=p.word(0x09DD), pilot_y=p.word(0x09E0),
                             station=p.byte(STATION + 2), timer=p.byte(STATION + 53),
                             selection=p.byte(STATION + 52), present=p.byte(VEHICLE),
                             model=p.byte(0x0D13), mode=p.byte(0x0CC9), action=p.byte(0x0CCA),
                             step=p.byte(0x0CCB), health=p.byte(0x0CEF), flags=p.byte(0x0CD3),
                             hold=p.byte(0x1F4F), resource=resource, reset=int(0x03D87B in p.trace),
                             handoff=int(0x0395AC in p.trace), released=int(0x04D188 in p.trace)))
        histories[route] = rows
    return histories


def changes(rows, key):
    return [(r["visit"], r[key]) for i, r in enumerate(rows) if not i or r[key] != rows[i - 1][key]]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3VehicleHandoffTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_menu_replacement_and_cancel_then_reopen_in_the_actor_pass(self):
        routes = station_deployment(self.image)
        rows = routes["confirm"]
        self.assertEqual(changes(rows, "station"),
                         [(0, 2), (46, 4), (47, 6), (99, 8), (104, 10), (156, 16), (157, 18), (234, 20),
                          (264, 22), (265, 24), (266, 26), (386, 28), (416, 30), (478, 14)])
        self.assertEqual(changes(rows, "selection"), [(0, 3), (47, 0), (100, 1), (102, 2)])
        self.assertEqual(changes(rows, "present"), [(0, 1), (265, 0), (416, 1)])
        self.assertEqual(changes(rows, "model"), [(0, 3), (416, 2)])
        self.assertEqual(changes(rows, "mode"), [(0, 2), (416, 0), (417, 2)])
        self.assertEqual(changes(rows, "action"), [(0, 38), (50, 40), (416, 42), (478, 2)])
        self.assertEqual(changes(rows, "flags"), [(0, 64), (417, 0), (418, 64)])
        self.assertEqual(changes(rows, "hold"), [(0, 1), (478, 0)])
        self.assertEqual(changes(rows, "resource"), [(0, 0), (266, 52), (267, 0)])
        self.assertEqual([r["visit"] for r in rows if r["handoff"]], [418])
        self.assertEqual([r["visit"] for r in rows if r["released"]], [478])
        self.assertEqual([(r["step"], r["timer"], r["x"], r["y"], r["pilot_x"], r["pilot_y"])
                          for r in rows[416:419]],
                         [(0, 60, 765952, 149824, 2993, 584), (0, 59, 765952, 149568, 2993, 584),
                          (2, 58, 765952, 149568, 2992, 584)])
        self.assertEqual([r["timer"] for r in rows[416:478]], list(range(60, -1, -1)) + [255])
        self.assertEqual([r["step"] for r in rows[418:]], [2] * 60 + [0, 1])
        rows = routes["cancel"]
        self.assertEqual(changes(rows, "station"),
                         [(0, 2), (21, 4), (22, 6), (74, 8), (78, 10), (130, 12), (131, 14),
                          (186, 0), (189, 2), (264, 4), (265, 6), (317, 8)])
        self.assertEqual(changes(rows, "selection"), [(0, 0), (75, 1), (77, 2), (265, 0)])
        self.assertEqual(changes(rows, "hold"), [(0, 1), (131, 0), (189, 1)])
        self.assertEqual([r["visit"] for r in rows if r["reset"]], [22, 265])
        self.assertEqual([r["visit"] for r in rows if r["released"]], [131])
        self.assertEqual((rows[186]["pilot_x"] - CX, rows[189]["pilot_x"] - CX), (-65, -63))
        self.assertEqual({(r["resource"], r["present"], r["model"], r["flags"], r["handoff"])
                          for r in rows}, {(0, 1, 0, 64, 0)})

    def test_each_model_job_and_raw_creation_before_boarding(self):
        for model in range(4):
            with self.subTest(model=model):
                p = Probe(self.image, db=6, d=STATION)
                p.put(STATION + 52, model)
                p.put(STATION + 2, 24)
                p.run(0x03DA0F)
                self.assertEqual(run_load(p), RESOURCES[model][0])
                # Isolate the last countdown. The previous model left stale
                # fractions, low HP and mounted status in the unoccupied slot.
                p.put(STATION + 5, CX, 2)
                p.put(STATION + 8, CY, 2)
                p.put(STATION + 2, 28)
                p.put(STATION + 53, 1)
                for a, v in ((0x0CCC, 0xAA), (0x0CCF, 0xBB), (0x0CEF, 1), (0x0CD3, 64)):
                    p.put(a, v)
                p.run(0x03DA30)
                self.assertEqual((p.byte(VEHICLE), p.byte(0x0CC9), p.word(0x0CCA), p.byte(0x0D13)),
                                 (1, 0, 42, model))
                self.assertEqual((position(p), p.byte(0x0CEF), p.byte(0x0CD3)),
                                 ((CX * 256, (CY - 39) * 256 + 187), 1, 64))
                p.d = VEHICLE
                p.run(0x03941B)
                self.assertEqual((p.byte(0x0CC9), p.byte(0x0CEF), p.byte(0x0CD3), p.word(0x0CE8)),
                                 (2, 32, 0, 0xB50D))
                p.run(0x0395A6)
                self.assertEqual((p.d, p.db, p.m, p.ix, p.pc), (VEHICLE, 6, 8, 8, 0x0395D9))
                self.assertEqual((p.word(0x0CCA), p.byte(0x0CD3), p.word(0x0CE8), p.byte(0x0CDF)),
                                 (0x022A, 64, 0xB503, 128))
                self.assertEqual((p.word(0x09F8), p.word(0x0A09), p.byte(0x0A7B), p.byte(0x1F22),
                                  p.word(0x09DD), p.word(0x09E0)), (0xB51B, 0xD568, 0xAC, 10, CX, CY - 39))
                self.assertEqual(p.word(0x10), (0x856E, 0x8717, 0x871C, 0x8721)[model])
                self.assertEqual([a & 65535 for a, _ in p.writes if 0x480 <= a & 65535 < 0x500],
                                 list(range(0x480, 0x4A0)))
                p.p |= C | V | N | Z
                p.run(0x0395A6)
                self.assertEqual((p.a & 255, p.p & (C | V | N | Z), p.writes), (1, C | V, []))
                self.assertEqual(p.trace, [0x0395A6, 0x0395A8, 0x0395C9, 0x0395CB, 0x0395CC, 0x0395D9])

    def test_step_one_installs_only_the_scripts(self):
        for blocked in (0, 1):
            p = Probe(self.image, d=VEHICLE, db=6)
            p.run(0x03941B)
            p.put(0x0CCA, 0x012A, 2)
            p.put(0x0D06, blocked)
            p.put(0x0A53, 8)
            p.put(0x09DB, 2)
            p.run(0x0395A6)
            self.assertNotIn(0x03A149, p.trace)
            self.assertNotIn(0x01804A, p.trace)
            self.assertIn(0x04B967, p.trace)
            self.assertEqual((p.word(0x0CCA), p.word(0x0CE8), p.byte(0x0CD3), p.byte(0x0CDF)),
                             (0x022A, 0xB50D, 0, 128))
            self.assertEqual((p.byte(0x0A53), p.byte(0x09DB)), (8, 2) if blocked else (0, 0))

    def test_injected_pose_action_priority_and_mounted_position_overwrite(self):
        p = boarded(self.image, 0)
        p.put(0x0CCA, 46, 2)
        for mask, key, first, result in ((LEFT | RIGHT | UP | DOWN, 0x09DD, 127, 0x039568),
                                         (RIGHT | UP | DOWN, 0x09DD, 129, 0x039570),
                                         (UP | DOWN, 0x09E0, 158, 0x039578), (DOWN, 0x09E0, 160, 0x039580)):
            vehicle_visit(p, mask, mask)
            self.assertLess(p.trace.index(result), p.trace.index(0x0394F8))
            self.assertEqual([v for a, v in p.writes if a & 65535 == key],
                             [first, 128 if key == 0x09DD else 159])
            self.assertEqual((p.word(0x09DD), p.word(0x09E0), p.word(0x0CCA)), (4224, 1439, 46))
        vehicle_visit(p, LEFT, 0)
        self.assertIn(0x039560, p.trace)
        vehicle_visit(p, JUMP | LEFT, JUMP | LEFT)
        self.assertEqual(p.trace.count(0x03A39E), 2)
        self.assertNotIn(0x039563, p.trace)
        p.put(0x0D12, 45)
        vehicle_visit(p, SHOT | JUMP, SHOT | JUMP)
        self.assertEqual([v for a, v in p.writes if a & 65535 == 0x09EF], [174, 46])
        self.assertEqual(p.trace.count(0x03A39E), 2)
        self.assertEqual((p.byte(0x0D12), p.byte(0x0CDF), p.word(0x0CCA)), (46, 46, 46))

    def test_pose_index_wrap_and_difference_sign(self):
        p = boarded(self.image, 0)
        p.d = VEHICLE
        p.put(0x0D03, SHOT >> 8)
        for i in range(1, 48):
            p.put(0xA4, 0)
            p.run(0x039546)
            self.assertEqual((p.d, p.db, p.m, p.ix, p.p & C, p.byte(0xA4)),
                             (VEHICLE, 6, 8, 8, int(i == 47), 24))
            self.assertEqual((p.byte(0x0D12), p.byte(0x0CDF), p.byte(0x09EF)), (i % 47,) * 3)
        # The subtraction sign is independent of carry. Stop before any
        # frame lookup when supplying an index outside the canonical loop.
        for seed, expected in ((0xAD, 0), (0xAE, 0xAF)):
            p.put(0x0D12, seed)
            p.run(0x039546, stop=(0x03958D,))
            self.assertEqual((p.a & 255, p.byte(0x0D12), p.p & C), (expected, expected, C))


if __name__ == "__main__":
    unittest.main()
