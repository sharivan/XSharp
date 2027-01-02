"""X2 USA Overdrive Rocket probes."""

import hashlib
import os
import struct
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from native_stage_palettes import _digest, _rgba
from native_probe import C, M, N, V, X, Z, Probe
from test_x2_bank01_pickups import foreground


def span(cpu, start, size):
    return bytes(cpu.byte(start + i) for i in range(size))


D = 0x0D18


def rocket(image):
    p = Probe(image, d=D, db=6)
    p.put(D, 1)
    p.put(D + 10, 0x3E)
    p.put(0x1FAD, 7)
    for addr, value in ((D + 5, 7424), (D + 8, 5040), (0x9DD, 7784), (0x9E0, 4972),
                        (0x1E5D, 7680), (0x1E60, 4864), (0x09D6, 0x1234)):
        p.put(addr, value, 2)
    return p


def update(p, tick):
    p.put(0x9CC, tick)
    p.put(0x9D3, 0)
    p.run(0xD211, limit=4000)


def rocket_whiten_samples(image, first_tick=1):
    """Enter the white transition at the observed post-braking position."""
    p = rocket(image)
    p.put(D + 1, 2)
    p.put(D + 2, 8)
    p.put(D + 5, 7808, 2)
    p.put(D + 7, 2686 * 256 + 208, 3)
    p.put(D + 28, 0x0400, 2)
    p.put(0x9DD, 7822, 2)
    p.put(0x1E5D, 7679, 2)
    rows = []
    for i in range(64):
        tick = (first_tick + i) & 255
        old = p.word(0x9D6)
        update(p, tick)
        rows.append(dict(visit=i + 1, tick=tick, before=old, seed=p.word(0x9D6),
                         draws=p.trace.count(0x08CB42), effect=p.trace.count(0xDA97),
                         gate=p.trace.count(0x08E10B), command=p.byte(0x9A2) if p.byte(0x9D3) else 0,
                         white=p.byte(0xCB), step=p.byte(D + 3), transfer=int(0x01CC79 in p.trace),
                         playerX=p.word(0x9DD), playerY=p.word(0x9E0), cameraX=p.word(0x1E5D),
                         cameraY=p.word(0x1E60), background=p.word(0xBF)))
    return rows


def rocket_player_samples(image, count=331, *, shoulder=None, descent_pad=None, firing=False):
    """Stage 7 terrain and ordinary $00:CE73 calls after an isolated boarding visit.

    Start with no other level records. Player and camera bounds are fixture inputs.
    Each row describes one scheduler pass after boarding. A shot is counted at
    the actual slot activation, before subsequent updates can remove it again.
    """
    p = foreground(image, 7)
    p.d = D
    p.put(D, 1)
    p.put(D + 10, 0x3E)
    for address, value in ((D + 5, 7424), (D + 8, 5040), (0x09DD, 7424), (0x09E0, 4972),
                           (0x1E5D, 7680), (0x1E60, 4864), (0x09D6, 0x1234)):
        p.put(address, value, 2)
    for tick in range(34):
        update(p, tick)
    # The synthetic descriptor isolates capacity. At the actual standing
    # height the shots enter the nose, so their slots empty much earlier.
    x, y, hitbox = (7784, 4995, 0xE647) if shoulder is None else (shoulder, 4974, 0xA153)
    for address, value in ((0x09D8, 0x0201), (0x09DA, 0), (0x09DD, x), (0x09E0, y),
                           (0x09FA, x), (0x09FC, y), (0x09FF, 16), (0x09F8, hitbox)):
        p.put(address, value, 2)
    if firing:
        p.put(0xA28, 12)
        p.put(0x9EF, 49)
    update(p, 35)
    for address, value in ((0x1E66, 7680), (0x1E68, 7680), (0x1E6C, 4864)):
        p.put(address, value, 2)
    if descent_pad is not None:
        # Checkpoint two, left shoulder. The scheduler advances $09CC
        # itself. Leave the shaft's upper limit open for this isolated
        # camera pass. The comparison starts after the countdown.
        for address, value in ((0x1E60, 4858), (0x1E62, 2), (0x1E64, 8), (0x1E6A, 0),
                               (0x1E6E, 7680), (0x1E70, 7680), (0x1E78, 0), (0x1E7E, 4864),
                               (0x1E80, 96), (0x1E82, 128), (0x1E84, 128), (0x1E86, 128),
                               (0x09F4, 0xFCC0)):
            p.put(address, value, 2)
        for address, value in ((0x09DC, 54), (0x09DF, 47), (0x1E8A, 119), (0x1E95, 128), (0x09CC, 80)):
            p.put(address, value)
        p.d = 0
        p.run(0x82A7, stop={0x82B4})  # default bindings
    for visit in range(1, count + 1):
        for address in (0x09D3, 0xE9, 0xEA, 0xA4, 0x1F38):
            p.put(address, 0)
        p.p = M | X
        if descent_pad is not None and visit >= 696:
            p.put(0xA8, descent_pad, 2)
            p.run(0x98EE, stop={0x98F6})
        p.run(0x00CE73, limit=25000)
        if shoulder is not None and visit == 119:
            p.put(0xA0B, 4)
            p.put(0xA66, 0x0404, 2)
        active = next((s for s in range(0x10D8, 0x1318, 64) if p.byte(s)), 0x10D8)
        pulse = p.byte(0x1E93) if p.byte(0x1E8A) and not p.byte(0x1E95) & 128 else 0
        yield dict(previousY=p.word(0x1E7C), pulse=pulse, logic=p.byte(0x09CC),
                   lowY=p.byte(0x09DF), lowX=p.byte(0x09DC), upward=p.word(0x09F4),
                   white=p.byte(0xCB) & 31, shake=p.byte(0x1E8A),
                   visit=visit, hitPhase=p.byte(active + 1), hitX=p.word(active + 5), hitY=p.word(active + 8),
                   selection=p.byte(0xA0B), stock=p.word(0xA66), noseHP=p.byte(D + 39) & 127,
                   image=p.byte(0x9EF) & 127, poseTimer=p.byte(0xA28), rocket=p.byte(D + 2), player=p.word(0x09DA), command=p.byte(0x0A7B),
                   timer=p.byte(0x0A63), held=p.word(0x0A0E), pressed=p.word(0x0A12),
                   request=p.trace.count(0x08B79A), admitted=p.trace.count(0x08B7EA),
                   live=p.byte(0x0A0D), firstID=p.byte(0x10E2), firstPhase=p.byte(0x10D9),
                   firstX=p.word(0x10DD), firstY=p.word(0x10E0), playerX=p.word(0x09DD),
                   playerY=p.word(0x09E0), cameraY=p.word(0x1E60),
                   gates=(p.byte(0x1F45), p.byte(0x1F4F)),
                   order=[pc for pc in p.trace if pc in (0x00CE8F, 0x089428, 0x08B7EA, 0x00D0A0,
                                                          0x00D1C1, 0x08DD43)])


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class X2Bank01Rocket(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def probe(self, d=0, **registers):
        return Probe(self.image, db=6, d=d, **registers)

    def test_cc61_every_counted_white_visit_runs_the_explosion_gate(self):
        for first in (1, 0, 254):
            rows = rocket_whiten_samples(self.image, first_tick=first)
            self.assertEqual(len(rows), 64)
            seed = 0x1234
            for r in rows:
                v, tick = r["visit"], r["tick"]
                self.assertEqual((r["gate"], r["white"], r["step"]),
                                 (v >= 3, max(0, (v - 2) // 2), 2 if v == 1 else 6 if v == 64 else 4))
                cue = v >= 3 and tick % 16 == 0
                effect = v >= 3 and tick % 4 == 0
                self.assertEqual((r["draws"], r["effect"], r["before"]), (2 * effect + cue, effect, seed))
                command = 0
                for j in range(2 * effect + cue):
                    high = (3 * seed >> 8) & 255
                    seed = high << 8 | (high + seed) & 255
                    if cue and not j:
                        command = (0x23, 0x26)[seed & 1]
                self.assertEqual((r["command"], r["seed"]), (command, seed))
                self.assertEqual((r["transfer"], r["background"]), (v == 64, -8 * v & 0xFFFF))
                self.assertEqual((r["playerX"], r["playerY"], r["cameraX"], r["cameraY"]),
                                 (6127, 96, 5984, 0) if v == 64 else (7822, 4972, 7679, 4864))
            if first == 1:
                self.assertEqual((sum(r["effect"] for r in rows), sum(bool(r["command"]) for r in rows)),
                                 (16, 4))
                self.assertEqual((sum(r["draws"] for r in rows), seed), (36, 0xC6AB))

    def prepare(self):
        p = rocket(self.image)
        p.put(0xC1, 0x13)
        p.put(0x9DD, 7423, 2)
        update(p, 0)
        self.assertEqual((p.word(D + 5), p.word(D + 8), p.byte(D + 2)), (7424, 5040, 0))
        p.put(0x9DD, 7424, 2)
        update(p, 1)
        self.assertEqual((p.word(D + 5), p.word(D + 8), p.byte(D + 2), p.byte(D + 51)), (7808, 4992, 2, 33))
        self.assertEqual(p.byte(0xC1), 0x11)
        self.assertEqual((p.word(0x1E70), p.byte(0x1E99), p.byte(0x1EAA)), (7680, 10, 10))
        self.assertEqual((p.word(D + 0x12), p.word(D + 0x14), p.byte(D + 0x27)), (0x580, 0x1F0, 127))
        for i in range(1, 34):
            update(p, i)
            self.assertEqual((p.byte(D + 1), p.byte(D + 2)), (2, 0) if i == 33 else (0, 2))
            self.assertEqual((p.byte(D + 51), p.word(0x1F42)), (33 - i, D))
            self.assertEqual(p.byte(0xC1), 0x13 if i == 33 else 0x11)
        return p

    def board(self, p, x, y):
        # An explicit descriptor with center Y -16 and half extents (8,8).
        # This tests the native two-pass correction independent of player pose selection.
        p.put(0x09F8, 0xE647, 2)
        p.put(0x09FF, 16)
        p.put(0x09E0, y, 2)
        p.put(0x09DD, x, 2)
        p.put(0x09FA, x, 2)
        update(p, 35)

    def test_cb41_distinguishes_contacts_and_uses_corrected_x_for_facing(self):
        p = self.prepare()
        for x in (7680, 7681):
            p.put(0x09DD, x, 2)
            update(p, 1)
            self.assertEqual(p.word(0x1E6E), 0 if x == 7680 else 7680)
        self.board(p, 7808, 4892)
        self.assertEqual((p.byte(D + 44), p.byte(D + 52), p.byte(D + 2)), (1, 0, 0))
        self.assertIn(0x08CD2E, p.trace)
        for x, moved in ((7784, 7784), (7808, 7802), (7825, 7831), (7833, 7833)):
            p = self.prepare()
            self.board(p, x, 4995)
            self.assertEqual((p.byte(D + 44), p.byte(D + 52), p.byte(D + 2)), (1, 1, 2))
            self.assertEqual((p.word(0x09DD), p.byte(0x0A41)), (moved, 64 if moved < 7808 else 0))
            self.assertEqual((p.byte(D + 51), p.byte(0x1E8A), p.byte(0x0A7B)), (120, 120, 0x9E))
            self.assertEqual(p.trace.count(0x08D651), 2)
            self.assertEqual(p.trace.count(0x08CC7F), 2)
            self.assertLess(p.trace.index(0x01CB3D), p.trace.index(0x01CB41))

    def test_cb15_standing_box_meets_both_walls_and_only_the_shoulders_board(self):
        # Player +$20 = $06:A153, half extents 6,14 and center one pixel above X.
        for dx, y, out_x, out_y, supported, boarded in (
                (-36, 5055, -38, 5055, 0, 0), (36, 5055, 38, 5055, 0, 0),
                (-20, 4950, -22, 4950, 0, 0), (20, 4950, 22, 4950, 0, 0),
                (0, 4870, 0, 4870, 0, 0), (0, 4871, 0, 4871, 1, 0),
                (0, 4877, 0, 4875, 1, 0), (0, 4878, -6, 4878, 0, 0),
                (26, 4973, 26, 4973, 0, 0), (26, 4974, 26, 4974, 1, 1),
                (26, 4980, 26, 4978, 1, 1), (26, 4981, 32, 4981, 0, 0),
                (-38, 4974, -38, 4974, 1, 1), (39, 4974, 39, 4974, 0, 0),
                (20, 4974, 22, 4974, 1, 1), (0, 4974, -6, 4974, 1, 1)):
            with self.subTest(dx=dx, y=y):
                p = self.prepare()
                for address, value in ((0x09F8, 0xA153), (0x09E0, y), (0x09DD, 7808 + dx),
                                       (0x09FA, 7809 + dx), (0x09FC, y - 2)):
                    p.put(address, value, 2)
                p.put(0x09FF, 16)
                update(p, 35)
                self.assertEqual(p.trace.count(0x08CC7F), 2)
                self.assertEqual((p.word(0x09DD) - 7808, p.word(0x09E0)), (out_x, out_y))
                self.assertEqual((p.byte(D + 44), p.byte(D + 52), p.byte(D + 2)),
                                 (supported, boarded, 2 * boarded))

    def test_cb41_lethal_receiver_result_restores_health_and_retains_the_platform(self):
        for hp in (1, 127):
            p = self.prepare()
            p.put(D + 0x27, hp)
            p.put(0x10D8, 1)
            p.put(0x10D9, 2)
            p.put(0x10E2, 2)
            p.put(0x10DD, 7808, 2)
            p.put(0x10E0, 4932, 2)
            p.put(0x10F8, 0xB5EA, 2)
            update(p, 1)
            self.assertEqual((p.byte(D + 1), p.word(D + 32)), (2, 0xD4F1))
            self.assertEqual((p.byte(D + 0x27), p.byte(0x10D9)), (127, 6) if hp == 1 else (245, 8))
            self.assertEqual(0x01CB4C in p.trace, hp == 1)

    def test_dd43_launch_command_preserves_low_bits_and_leaves_player_inhibition_untouched(self):
        for before in (0, 0x55, 0x7F, 0x80, 0xA5, 0xFF):
            p = Probe(self.image, d=D, db=6, x=0x31, y=0x62, a=0xF00F, p=C | V)
            p.put(0x0A7D, before)
            p.put(0x0A08, 0x35)
            p.run(0x08DD43)
            self.assertEqual((p.a, p.x, p.y, p.m, p.ix), (0xF080, 0x31, 0x62, 8, 8))
            self.assertEqual(p.p & (C | V | N | Z), C | V | N | (0 if before & 128 else Z))
            self.assertEqual(p.writes, [(0x060A7B, 0xC0), (0x060A7D, before & 127)])
            self.assertEqual(p.byte(0x0A08), 0x35)

        for left in (2, 1):
            p = rocket(self.image)
            p.put(D + 2, 2)
            p.put(D + 51, left)
            p.put(0x0A7B, 0x9E)
            p.put(0x0A7D, 0xD5)
            p.put(0x0A08, 0x35)
            p.run(0x01CBAD)
            self.assertEqual((p.byte(D + 2), p.byte(0x0A7B), p.byte(0x0A7D), p.byte(0x0A08)),
                             (4, 0xC0, 0x55, 0x35) if left == 1 else (2, 0x9E, 0xD5, 0x35))
            ordered = [0x01CBB7, 0x01CBBB, 0x08DD43, 0x08DD4A, 0x01CBC1, 0x01CBC8]
            self.assertEqual([pc for pc in p.trace if pc in ordered], ordered if left == 1 else [])

    def test_wait_selects_idle_even_with_a_live_firing_timer(self):
        for shoulder in (7781, 7835):
            rows = list(rocket_player_samples(self.image, 120, shoulder=shoulder, firing=True))
            self.assertEqual({row["poseTimer"] for row in rows}, {12})
            self.assertEqual([row["image"] for row in rows], [0] * 80 + [1] * 4 + [2] * 8 + [1] * 4 + [0] * 24)

    def test_dd43_player_consumption_and_automatic_buster_requests(self):
        rows = {r["visit"]: r for r in rocket_player_samples(self.image)}
        self.assertEqual(len(rows), 331)
        self.assertTrue(all((r["held"], r["pressed"]) == (0, 0) for r in rows.values()))
        self.assertEqual(rows[120]["order"], [0x00CE8F, 0x089428, 0x00D0A0, 0x00D1C1, 0x08DD43])
        self.assertEqual((rows[120]["rocket"], rows[120]["command"]), (4, 0xC0))
        self.assertEqual((rows[121]["player"], rows[121]["timer"], rows[121]["command"]), (0x0240, 10, 0))
        self.assertEqual((rows[131]["player"], rows[131]["timer"]), (0x0440, 200))
        self.assertEqual([i for i, r in rows.items() if r["request"]], list(range(132, 331)))
        self.assertEqual(rows[132]["order"], [0x00CE8F, 0x089428, 0x08B7EA, 0x00D0A0, 0x00D1C1])
        self.assertEqual(tuple(rows[132][k] for k in ("firstID", "firstPhase", "firstX", "firstY")),
                         (0, 2, 7800, 4987))
        self.assertEqual([rows[i]["live"] for i in range(132, 136)], [1, 2, 3, 3])
        admitted = [i for i, r in rows.items() if r["admitted"]]
        starts = (132, 162, 192, 222)
        self.assertEqual(admitted, [start + i for start in starts for i in range(3)] + list(range(252, 331)))
        self.assertTrue(all(rows[i]["gates"] == (10, 10) for i in range(121, 331)))
        self.assertEqual((rows[331]["player"], rows[331]["timer"], rows[331]["gates"]), (0x001E, 0, (0, 0)))

    def test_b430_shoulder_fire_contacts_the_nose_before_the_ascent_step(self):
        for x, offset in ((7784, 16), (7832, -16)):
            rows = {r["visit"]: r for r in rocket_player_samples(self.image, 332, shoulder=x)}
            self.assertEqual((rows[120]["selection"], rows[121]["selection"]), (4, 0))
            self.assertEqual((rows[120]["stock"], rows[121]["stock"]), (0x0404, 0))
            self.assertEqual([i for i, r in rows.items() if r["request"]], list(range(132, 331)))
            for i in range(132, 331):
                row = rows[i]
                self.assertEqual((row["live"], row["admitted"], row["image"], row["poseTimer"]),
                                 (1, 1, 49, 15), (x, i))
                self.assertEqual(row["hitX"] - x, offset, (x, i))
                self.assertEqual(row["hitY"], rows[i - 1]["playerY"] - 3, (x, i))
                remaining = (i - 131) % 43
                self.assertEqual(row["noseHP"], 127 - 3 * remaining)
                self.assertEqual(row["hitPhase"], 8 if remaining else 6, (x, i))
            self.assertEqual((rows[331]["live"], rows[331]["image"], rows[332]["image"]), (0, 49, 0))

    def test_cde2_wait_keeps_the_six_pixel_probe_after_losing_support(self):
        # $00:CF12 enables the player probe. $08:A761 cleared +$2F
        # on the pad. The subsequent air setup does not set it again.
        p = foreground(self.image, 7)
        p.d = 0x09D8
        for offset, value in ((5, 6088), (34, 6088), (32, 0xA153), (28, -1408 & 0xFFFF)):
            p.put(p.d + offset, value, 2)
        for active, air, gap, lands in ((128, 0, 6, False), (128, 0, 5, True),
                                        (128, 8, 5, False), (0, 0, 5, False), (0, 0, 3, True)):
            y = 975 - gap
            p.put(0x1F2E, active)
            p.put(p.d + 47, air)
            p.put(p.d + 7, 47)
            p.put(p.d + 8, y, 2)
            p.put(p.d + 36, y - 5, 2)
            p.run(0x08CD5E)
            self.assertEqual((p.word(p.d + 8), p.byte(p.d + 7), p.byte(p.d + 43) & 4),
                             (975 if lands else y, 47, 4 if lands else 0), (active, air, gap))
            self.assertEqual(0x08D261 in p.trace, lands)

    def test_de41_tracks_from_last_pulse_and_a73e_survives_transfer(self):
        # The paired BSNES recordings had no input after boarding. Deliberately
        # hold Right+B+A+Y from the first player visit in the new sector.
        flight = hashlib.sha256()
        arrival = hashlib.sha256()
        for r in rocket_player_samples(self.image, 862, shoulder=7784, descent_pad=0xC180):
            t = r["visit"]
            if t < 120:
                continue
            camera = struct.pack("<HHHB", r["playerY"], r["cameraY"], r["previousY"], r["pulse"])
            if t < 695:
                flight.update(camera)
            arrival.update(camera)
            arrival.update(struct.pack("<BBHHBBBHB", r["logic"], r["lowY"], r["upward"], r["player"],
                                       r["white"], r["shake"], r["image"], r["playerX"], r["lowX"]))
            if t == 299:
                self.assertEqual(r["playerY"] - r["cameraY"], -3)
            if t >= 696:
                self.assertEqual((r["held"], r["pressed"]), (0xC180, 0xC180 if t == 696 else 0), t)
                self.assertEqual((r["request"], r["live"], r["playerX"]), (0, 0, 6088), t)
                action = 0x001E if t == 697 else 0x021E if 698 <= t <= 861 else 0x041E
                self.assertEqual(r["player"], action, t)
        self.assertEqual(flight.hexdigest(), "fa984d3afd755b5decb483218a86ec7149543b7e469b3b0c4838c688bbe154b7")
        self.assertEqual(arrival.hexdigest(), "cdd7e311be23759463ebb6311f2265335f3f1b9f2c8ccc1a8a3f7299a442b5f8")

    def test_cbad_launch_flight_current_contact_transfer_and_cleanup(self):
        p = self.prepare()
        self.board(p, 7784, 4995)
        self.assertEqual(p.byte(0xC1), 0x17)
        requests = []
        for i in range(1, 121):
            update(p, i)
            if p.byte(0x9D3):
                requests.append((i, p.byte(0x9A2)))
            self.assertEqual((p.byte(0xC1), p.word(0xBF)), (0x17, 0))
            self.assertEqual((p.byte(D + 51), p.byte(D + 2)), (120 - i, 2 if i < 120 else 4))
        self.assertEqual(requests, [(i, 0x78) for i in range(8, 120, 16)] + [(120, 0x79)])
        self.assertEqual((p.word(D + 26), p.word(D + 28), p.word(D + 30), p.byte(0x0A7B)), (0, 0, 16, 0xC0))

        checkpoints = {1: (4, 4991, 240, 16), 144: (4, 4339, 128, 2304),
                       145: (6, 4330, 112, 2304), 146: (6, 4321, 128, 2288),
                       225: (6, 3812, 240, 1024), 226: (6, 3809, 0, 1024),
                       510: (6, 2690, 192, 1024), 511: (8, 2686, 208, 1024)}
        for i in range(1, 512):
            update(p, i)
            if i in checkpoints:
                self.assertEqual((p.byte(D + 2), p.word(D + 8), p.byte(D + 7), p.word(D + 28)), checkpoints[i])
            self.assertEqual((p.word(0x09E0), p.byte(D + 44)), (p.word(D + 8) + 3, 1))
            self.assertEqual((0x08DFA9 in p.trace, 0x08E10B in p.trace), (i % 32 == 0, i >= 146))
            self.assertEqual((p.byte(0xC1), p.word(0xBF)), (0x17, -8 * i & 0xFFFF))

        for address in range(0x1E66, 0x1E6E, 2):
            p.put(address, 0x5555, 2)

        # The transfer replaces all map colors, including in-flight cycles.
        # Keep the object banks separate. $00:B1A8 by itself changes only two rows.
        for address in range(0x300, 0x500):
            p.put(address, 0xA5)
        for i in range(1, 65):
            update(p, i)
            self.assertEqual(0x00E26D in p.trace, i != 64)
            self.assertEqual(p.word(0xBF), -8 * (511 + i) & 0xFFFF)
            if i < 64:
                self.assertEqual(span(p, 0x300, 256), b"\xa5" * 256)
        self.assertEqual((p.trace.count(0x018058), p.trace.count(0x00B222)), (128, 32))
        self.assertEqual(span(p, 0x400, 256), b"\xa5" * 256)
        colors = tuple(_rgba(p.word(0x300 + 2 * i), i) for i in range(128))
        self.assertEqual(_digest(colors), "b47c7614f06958b55c843e9b0020eac25f6df667d5e7bbd706e76c56f09b44db")
        self.assertLess(p.trace.index(0x018011), p.trace.index(0x00B1A8))
        self.assertLess(p.trace.index(0x00B1A8), p.trace.index(0x01CD10))
        self.assertEqual((p.word(0x9DD), p.word(0x9E0), p.word(0x1E5D), p.word(0x1E60)), (6088, 96, 5984, 0))
        self.assertEqual(tuple(p.word(a) for a in range(0x1E66, 0x1E6E, 2)), (0, 7680, 0, 792))
        self.assertEqual(tuple(p.word(a) for a in (0x1E6E, 0x1E70, 0x1E78, 0x1E7E)), (6048, 7680, 0, 792))
        self.assertEqual((p.byte(0x1FB4), p.byte(0x1F1A), p.byte(D + 53)), (1, 2, 64))
        for y in (767, 768):
            p.put(0x9E0, y, 2)
            update(p, 0)
            self.assertEqual((p.byte(D + 3), p.byte(0xCB)), (6 if y == 767 else 8, 31))
            self.assertNotIn(0x08E10B, p.trace)
        for level in range(30, -1, -1):
            update(p, 0)
            self.assertEqual(span(p, 0xCB, 3), bytes([level]) * 3)
            self.assertEqual(p.byte(D + 1), 2 if level else 4)
        self.assertEqual((p.byte(0xCA), p.byte(0x1E98), p.byte(0x1EAA)), (0, 1, 0))
        update(p, 0)
        self.assertIn(0x01CD0C, p.trace)
        self.assertEqual(span(p, D, 4), bytes(4))

    def test_cbda_latched_boarding_without_the_current_contact_does_not_carry(self):
        p = self.prepare()
        self.board(p, 7784, 4995)
        p.put(0x09FF, 0)
        for i in range(121):
            update(p, 1)
        self.assertEqual((p.byte(D + 52), p.byte(D + 44), p.byte(D + 2)), (1, 0, 4))
        self.assertEqual((p.word(D + 8), p.word(0x09E0)), (4991, 4995))
        self.assertNotIn(0x08CD2E, p.trace)


if __name__ == "__main__":
    unittest.main()
