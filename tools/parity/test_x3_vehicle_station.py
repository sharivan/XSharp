"""X3 USA station command $26, grounded walk and Frog landing synchronization.

Run the stage 4 foreground with its real station event. Supply the camera
position, inventory, initial empty vehicle and player overlap. The scheduler
runs the normal player pass after boarding. No display, DMA or input mapping.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_placements as placements
from native_probe import C, M, N, V, Z, Probe
from test_x3_bank01_pickups import foreground
from test_x3_vehicle_controls import JUMP, RIGHT, VEHICLE, position


STATION = 0x0D18
CX, CY = 2992, 624


def station_map(image):
    event = placements.decode_directory(image, placements.DIRECTORIES["X3"])[4][2][62]
    if (event.address, event.kind, event.selector, event.parameter, event.x, event.y) != (
            0x3CDE5B, 3, 47, 10, 2896, CY):
        raise ValueError("Unexpected stage 4 station event")
    p = foreground(image, 4, 4)
    p.run(0x00DD75, limit=50000)
    for a, v in ((0x1E5D, 2624), (0x1E7A, 2623), (0x1E60, 512), (0x1E7C, 512)):
        p.put(a, v, 2)
    p.run(0x00DE3A, limit=2500)
    if (p.trace.count(0x00DED3), p.trace.count(0x02D8A7), p.word(STATION),
            p.word(STATION + 5), p.word(STATION + 8), p.word(STATION + 10),
            p.word(STATION + 12), p.byte(0x7EFB38)) != (1, 1, 1, event.x, event.y, 0x0A2F, 0xFB38, 1):
        raise ValueError("Expected ordinary column admission of the station in slot one")
    # Recenter directly. The camera movement between these two positions is not simulated.
    for a, v in ((0x1E5D, CX - 128), (0x1E60, CY - 160), (0x1E66, CX - 128), (0x1E68, CX - 128),
                 (0x1E6C, CY - 160), (0x09D6, 0x8A95), (0x09F8, 0xB404), (VEHICLE, 1)):
        p.put(a, v, 2)
    for a, v in ((0x1F18, 9), (0x09D9, 2), (0x09FF, 16), (0x1FD7, 15), (0x1F24, 1), (0x0CFB, 64)):
        p.put(a, v)
    p.trace.clear()
    p.writes.clear()
    return p


def visit(p, held=0, edge=0):
    p.put(0x0A0E, held, 2)
    p.put(0x0A12, edge, 2)
    p.put(0x09D3, 0)
    for a in range(0xE8, 0xEE):
        p.put(a, 0)
    p.run(0x00D957, limit=20000)
    if not p.trace.index(0x00D965) < p.trace.index(0x00DA3B) < p.trace.index(0x03D6B3):
        raise ValueError("Expected old player X, fixed vehicle, then station")


def meet(p, model, start):
    """Start on the lower floor at -80 or directly above the deck at the other offsets."""
    ground = start == -80
    x, y = CX + start, 607 if ground else 585
    for a, v in ((0x0CCD, x), (0x0CD0, y + 1), (0x09DD, x), (0x09E0, y)):
        p.put(a, v, 2)
    p.put(0x0D13, model)
    p.run(0x00DA3B)
    for _ in range(22 if ground else 30):
        visit(p)
    if (p.word(STATION + 5), p.word(STATION + 8)) != (CX, CY):
        raise ValueError("Expected the center loaded from the stage table")
    p.put(0x1F24, 0)
    if ground:
        if p.word(0x0CCA) != 2 or position(p) != (x * 256, y * 256):
            raise ValueError("Expected idle after boarding from the foreground")
        for tick in range(1, 37):
            held = JUMP if tick == 1 else RIGHT if model == 0 else 0
            edge = JUMP if tick == 1 else RIGHT if model == 0 and tick == 2 else 0
            visit(p, held, edge)
            if p.word(0x0CCA) == 38:
                break
        if tick != (35 if model == 3 else 36) or position(p) != (753376, 149577):
            raise ValueError("Unexpected first deck contact")
    elif p.trace.index(0x03A149) >= p.trace.index(0x03D6B3):
        raise ValueError("Expected pilot handoff before admission on the same pass")
    if not p.trace.index(0x04C021) < p.trace.index(0x04D24B) < p.trace.index(0x04D297):
        raise ValueError("Expected support before the motion command")
    if (p.word(0x0CCA), p.word(0x0D04), p.byte(STATION + 2), p.byte(STATION + 53),
            p.byte(0x0CF4), p.byte(0x1F4F)) != (38, CX, 2, 20, 4, 1):
        raise ValueError("Expected a newly accepted vehicle command")


def station_approach(image):
    """Map (model, starting X relative to station) to post-scheduler records.

    Models 0 and 3 mean Chimera and Frog. Visit zero is admission, including
    any station correction of Y after the pilot copy. Start -80 includes a
    prior mapped Jump from the ground and Right from the next visit only on
    Chimera. The other three values supply an overlap on the deck. Positions
    x,y are absolute subpixels. Pilot and previous X are integer pixels.
    The last row selects opening, before the first window setup.
    """
    base = station_map(image)
    cases = {}
    for model in (0, 3):
        for start in (-80, -32, 0, 32):
            p = deepcopy(base)
            meet(p, model, start)
            rows = []
            for tick in range(110):
                if tick:
                    visit(p)
                    if not p.trace.index(0x00DA3B) < p.trace.index(0x048000) < p.trace.index(0x03D6B3):
                        raise ValueError("Unexpected pilot order")
                    if model == 3 and start == 0 and tick == 45:
                        if not p.trace.index(0x03D804) < p.trace.index(0x00E374):
                            raise ValueError("Expected station shake test before expiration in the camera pass")
                    if p.byte(0x09DA) != 0x2C:
                        raise ValueError("Expected mounted player action")
                x, y = position(p)
                rows.append(dict(visit=tick, x=x, y=y, action=p.byte(0x0CCA), step=p.byte(0x0CCB),
                                 marker=p.byte(0x0CD7), image=p.byte(0x0CDF) & 127,
                                 pilot_x=p.word(0x09DD), pilot_y=p.word(0x09E0), previous_x=p.word(0x09FA),
                                 deck=p.byte(0x0CF4) & 4, timer=p.byte(STATION + 53),
                                 station=p.byte(STATION + 2), shake=p.byte(0x1E88),
                                 impulse=int(0x03A0EC in p.trace)))
                if rows[-1]["station"] == 4:
                    break
            cases[model, start] = rows
    return cases


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class X3VehicleStationTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_ground_approach_and_three_direct_starts_per_model(self):
        groups = station_approach(self.image)
        self.assertEqual(len(groups), 8)
        for (model, start), rows in groups.items():
            with self.subTest(model=model, start=start):
                frog = model == 3
                x0 = 753376 if start == -80 else 256 * (CX + start)
                y0 = 149577 if start == -80 else 149568
                steps = {-80: 41, -32: 27, 0: int(frog), 32: 26}[start]
                opening = (46 if start == 0 else 102) if frog else (21 if start == 0 else steps + 22)
                self.assertEqual((rows[0]["x"], rows[0]["y"], rows[0]["timer"]), (x0, y0, 20))
                self.assertEqual(rows[0]["pilot_y"], 585 if start == -80 else 584)
                self.assertEqual([r["visit"] for r in rows if r["station"] == 4], [opening])
                launch = ([10, 58] if start else [10]) if frog else []
                self.assertEqual([r["visit"] for r in rows if r["impulse"]], launch)
                for t in launch:
                    self.assertEqual((rows[t - 1]["step"], rows[t - 1]["marker"], rows[t - 1]["image"]),
                                     (16, 129, 18))
                    self.assertEqual((rows[t]["step"], rows[t]["y"], rows[t]["deck"]), (10, y0 - 768, 0))
                    self.assertEqual((rows[t + 24]["y"], rows[t + 24]["deck"]), (y0, 4))
                    self.assertEqual((rows[t + 25]["step"], rows[t + 26]["shake"]), (12, 2))
                for prev, row in zip(rows, rows[1:]):
                    t = row["visit"]
                    counts = [max(0, min(25, t - edge + 1)) for edge in launch]
                    moves = min(steps, sum(counts) if frog else t - 1)
                    rise = sum(n * 832 - 32 * n * (n + 1) for n in counts)
                    self.assertEqual((row["x"], row["y"]), (x0 + (-304 if start > 0 else 304) * moves, y0 - rise))
                    self.assertEqual((row["pilot_x"], row["previous_x"]), (row["x"] // 256, prev["pilot_x"]))
                    eligible = row["deck"] and abs(row["pilot_x"] - CX) < 2 and row["pilot_x"] == row["previous_x"]
                    self.assertEqual(row["timer"], max(0, prev["timer"] - int(bool(eligible))))
                    self.assertEqual(row["station"] == 4, bool(eligible and not prev["timer"] and not prev["shake"]))
        central = groups[3, 0]
        self.assertEqual([(central[t]["timer"], central[t]["shake"], central[t]["station"])
                          for t in (9, 33, 34, 44, 45, 46)],
                         [(11, 0, 2), (11, 0, 2), (10, 0, 2), (0, 2, 2), (0, 0, 2), (0, 0, 4)])
        self.assertEqual((central[-1]["action"], central[-1]["step"]), (38, 18))
        self.assertEqual([(r["visit"], r["action"], r["step"]) for i, r in enumerate(groups[3, -80])
                          if not i or r["step"] != groups[3, -80][i - 1]["step"]],
                         [(0, 38, 0), (1, 38, 16), (10, 38, 10), (35, 38, 12), (36, 38, 14),
                          (50, 38, 16), (58, 38, 10), (83, 38, 12), (84, 38, 18), (98, 40, 0), (99, 40, 1)])

    def test_target_test_uses_integer_distance_and_preserves_the_fraction(self):
        for dx in (-2, -1, 0, 1, 2):
            p = Probe(self.image, db=6, d=VEHICLE, p=C | N | Z)
            p.put(0x0CCC, 255)
            p.put(0x0CCD, CX + dx, 2)
            p.put(0x0D04, CX, 2)
            p.run(0x03A10C)
            self.assertEqual(p.byte(0x0CFB) & 64, 64 if dx <= 0 else 0)
            p.run(0x03A121)
            self.assertEqual((p.a, p.m, p.ix, p.byte(0x0CCC)), (abs(dx), 8, 8, 255))
            self.assertEqual(p.p & (C | Z | N), C | Z if abs(dx) == 2 else N)

    def test_command_veto_and_unmounted_target(self):
        for veto, mounted in ((True, True), (True, False), (False, True), (False, False)):
            p = Probe(self.image, db=6, d=STATION, m=16, a=CX, p=V | N | C | Z)
            flags = p.p
            p.put(0x0A7D, 0x90 if veto else 0x80)
            p.put(0x0CD3, 64 if mounted else 0)
            p.put(0x0CF8, 0xFF)
            p.put(0x0CCA, 0x0208, 2)
            p.run(0x04D24B)
            self.assertEqual((p.p, p.m, p.ix, p.d, p.db, p.word(0)), (flags, 16, 8, STATION, 6, CX))
            self.assertEqual((p.byte(0x1F4F), p.byte(0x1F1D)), (int(not veto), int(not veto and not mounted)))
            self.assertEqual((p.word(0x0D04), p.word(0x0CCA), p.byte(0x0CF8)),
                             (CX, 38, 0) if mounted and not veto else (0, 0x0208, 255))
            self.assertEqual((p.word(0x0A88), p.byte(0x0A7B), p.byte(0x0A46)),
                             (CX, 0xE6, 0x80) if not mounted and not veto else (0, 0, 0))

    def test_isolated_airborne_substeps_and_wet_frog_command_impulse(self):
        for model in range(4):
            p = Probe(self.image, db=6, d=VEHICLE)
            p.put(VEHICLE, 1)
            p.put(0x0D13, model)
            p.run(0x03941B)
            p.put(0x0CD3, 64)
            p.d, p.a, p.p = STATION, CX, p.p & ~M
            p.run(0x04D24B)
            p.d, p.p = VEHICLE, p.p | M
            p.put(0x0CCD, 2950, 2)
            p.put(0x0CD0, 560, 2)
            for i in range(19):
                if i == 2:
                    p.put(0x0CF4, 4)
                p.run(0x039F6E, limit=5000)
                ordinary_step = 2 if i < 2 else 4 if i == 2 else 6 if i < 17 else 8
                self.assertEqual(p.byte(0x0CCB), ordinary_step + (8 if model == 3 else 0))
                self.assertEqual((p.m, p.ix, p.d, p.db), (8, 8, VEHICLE, 6))
                if i == 0:
                    self.assertEqual(position(p)[1] - 560 * 256, 0 if model == 3 else 64)
                if i == 3:
                    self.assertIn(0x04D5A2, p.trace)
                    self.assertIn(0x03A6D9, p.trace)
                if i == 16:
                    self.assertEqual(p.byte(0x0CD7), 128)
            self.assertEqual(position(p)[0] - 2950 * 256, 0 if model == 3 else 304)
        # The last isolated Frog has reached step $10. Supply wet status and
        # flip the target to the left during the wait for selector three.
        p.put(0x0D04, 2900, 2)
        p.put(0x0D14, 1)
        p.put(0x0CE6, 32)
        for _ in range(7):
            p.run(0x039F6E)
        self.assertIn(0x03A0EC, p.trace)
        self.assertEqual((p.byte(0x0CFB) & 64, p.word(0x0CE2), p.word(0x0CE4),
                          p.word(0x0CE6)), (0, 65536 - 304, 768, 64))


if __name__ == "__main__":
    unittest.main()
