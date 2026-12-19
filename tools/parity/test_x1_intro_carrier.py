"""X1 Intro carrier slot reservation, BG2 transfer, flight and handoff."""
import os
from pathlib import Path
import unittest

from audit_x1_arrival_decode import read_rom
from x1_intro_carrier import audit_carrier, carrier_requests, expected_carrier

ROM = os.environ.get('XSHARP_TEST_ROM_X1_REV1')
CAPTURES = os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES')


class IntroCarrierTests(unittest.TestCase):
    def setUp(self):
        self.frame = bytearray(8192)
        self.x = memoryview(self.frame)[0xE68:0xEA8]
        self.x[0] = 1
        self.x[10] = 0x1A
        self.ship = dict(slot=0xE68, startup=0, engineTimer=0, retired=0, phase=None, step=None, turn=None, drop=None,
                         horizontal=None, bob=None, finished=None)
        self.actor = dict(type='RoadAttackerCarrier', MarkedToRemove=False, carrier=self.ship)

    def check_ship(self, valid=True):
        self.assertEqual((1, valid), audit_carrier([self.actor], self.frame))

    def test_audio_queue_crosses_end_and_preserves_repeated_commands(self):
        scene = bytearray(8192 * 2)
        scene[0xBA3] = 30
        scene[8192 + 0xBA3] = 6
        scene[8192 + 0xB72 + 30:8192 + 0xB72 + 32] = bytes([0x19, 0x18])
        scene[8192 + 0xB72:8192 + 0xB72 + 6] = bytes([0x09, 0x18, 0x19, 0, 0x18, 0])
        self.assertEqual([], carrier_requests(scene, 0))
        self.assertEqual([0x19, 0x19, 0x18], carrier_requests(scene, 1))
        scene[8192 + 0xBA3] = 30
        self.assertEqual([], carrier_requests(scene, 1))

    def test_reservation_is_distinct_from_dormant_placement(self):
        self.x[0x33:0x39] = bytes.fromhex('0A 00 00 04 F0 15')
        self.check_ship()
        self.ship['slot'] = 0xEA8
        self.check_ship(False)
        self.ship['slot'] = None
        self.check_ship(False)
        self.x[0] = 0
        self.assertEqual((0, True), audit_carrier([self.actor], self.frame))
        self.ship['slot'] = 0xE68
        self.assertEqual((0, False), audit_carrier([self.actor], self.frame))

    def test_pages_use_bg2_rows_and_one_handoff_tick(self):
        self.x[0x39] = self.ship['engineTimer'] = 30
        self.x[0x14:0x16] = (336).to_bytes(2, 'little')
        for phase in (2, 4):
            self.x[2] = phase
            for row in range(17):
                self.frame[0x1E90:0x1E92] = (592 - row * 16).to_bytes(2, 'little')
                self.check_ship(False)
                self.ship['startup'] += 1
                self.check_ship()
        self.x[1:3] = bytes((2, 0))
        self.ship['startup'] = 35
        self.check_ship()

    def test_flight_owns_the_timers_only_after_their_first_native_writes(self):
        self.x[1:3] = bytes((2, 2))
        self.x[0x39] = self.ship['engineTimer'] = 29
        self.x[0x33:0x39] = bytes.fromhex('0A 00 00 04 FF FF')
        self.ship.update(startup=36, phase=2, step=0, turn=0, drop=0, horizontal=0, bob=-1, finished=False)
        self.check_ship()
        self.x[2] = 4
        self.ship['phase'] = 4
        self.x[0x35:0x37] = bytes((120, 0))
        self.check_ship(False)
        self.ship['drop'] = 120
        self.check_ship()
        self.x[2] = 6
        self.x[0x33] = 200
        self.x[0x1A:0x1C] = bytes.fromhex('A0 FE')
        self.ship.update(phase=6, turn=200, horizontal=-11)
        self.check_ship()
        for key in ('turn', 'drop', 'horizontal', 'bob', 'step', 'retired', 'engineTimer'):
            self.ship[key] += 1
            self.check_ship(False)
            self.ship[key] -= 1

    def test_camera_hold_uses_byte_timer_and_departure_keeps_the_slot(self):
        self.x[1:4] = bytes((2, 10, 4))
        self.x[0x0E] = 2
        self.x[0x1A] = 128
        self.x[0x33:0x39] = bytes.fromhex('31 AB 3D 00 01 00')
        self.ship.update(startup=36, retired=2, phase=10, step=4, turn=49, drop=61, horizontal=4, bob=1, finished=False)
        self.check_ship()
        self.x[1:4] = bytes((4, 10, 24))
        self.x[0x33:0x35] = bytes(2)
        self.ship.update(step=24, turn=0)
        self.check_ship(False)
        self.ship['finished'] = True
        self.check_ship()
        self.actor['MarkedToRemove'] = True
        self.check_ship(False)

    @unittest.skipUnless(ROM, 'Requires X1 USA Rev 1')
    def test_stage_actor_dispatch(self):
        rom = read_rom(Path(ROM).read_bytes())
        def at(address, expected):
            offset = (address >> 16 & 0x7F) * 0x8000 + (address & 0x7FFF)
            data = bytes.fromhex(expected)
            self.assertEqual(data, rom[offset:offset + len(data)], hex(address))
        at(0x82FB62, '22 21 83 82 D0 EF FE 00 00 A9 1A 9D 0A 00')
        at(0x8893BA, 'A9 02 85 02 A9 FA 22 16 A3 84')
        at(0x8893C4, 'A9 18 22 A2 88 80')
        at(0x889439, 'C6 39 D0 15 A9 1E 85 39 C2 20 A5 08 C9 00 01 E2 20 90 06 A9 19 22 A2 88 80')
        at(0x8894A5, 'A9 02 85 02 C2 20 64 1A A9 80 FF 85 1C 60')
        at(0x8894F8, 'C2 20 C6 33 D0 05 A2 04 86 02 60 C6 35')
        at(0x8895DC, 'C6 33 D0 10 A9 06 85 03')
        at(0x88969C, 'A9 18 22 A2 88 80')
        at(0x88970E, 'AD 2C 1F 30 04 A9 04 85 01 60')
        at(0x8088D4, 'E2 31 AE A3 0B 9D 72 0B 98 9D 73 0B E8 E8 8A 29 1E 8D A3 0B')

    @unittest.skipUnless(CAPTURES, 'Requires the numbered Intro WRAM captures')
    def test_all_movie_states_and_shared_boundaries(self):
        previous = None
        for clip, count in enumerate((0, 0, 0, 0, 241, 490, 2922)):
            raw = memoryview((Path(CAPTURES) / str(clip) / 'scene.bin').read_bytes())
            poses = {i // 8192: value for i in range(0, len(raw), 8192)
                     if (value := expected_carrier(raw[i:i + 8192])) is not None}
            self.assertEqual(count, len(poses), clip)
            self.assertEqual(previous, poses.get(0), clip)
            previous = poses.get(len(raw) // 8192 - 1)
            if clip == 4:
                self.assertEqual(list(range(37)), [poses[i]['startup'] for i in range(930, 967)])
                self.assertEqual(120, poses[1094]['drop'])
                self.assertEqual(200, poses[1095]['turn'])
            elif clip == 5:
                self.assertEqual((125, 45), (poses[0]['turn'], poses[0]['drop']))
                self.assertEqual((1, 2), (poses[236]['retired'], poses[475]['retired']))
            elif clip == 6:
                self.assertEqual((4, 49), (poses[0]['step'], poses[0]['turn']))
                self.assertFalse(poses[2692]['finished'])
                self.assertTrue(poses[2693]['finished'])
                self.assertEqual(poses[2693], poses[2921])

    @unittest.skipUnless(CAPTURES, 'Requires the numbered Intro WRAM captures')
    def test_native_sound_countdown_before_motion(self):
        # Reference-only. +$39 runs once per dispatch of the flight controller.
        # A reset requests the audio cue only if the incoming hull Y is >= 256.
        for clip, ticks, resets, cues in [(4, 205, 6, 6), (5, 489, 17, 17), (6, 2653, 88, 31)]:
            raw = memoryview((Path(CAPTURES) / str(clip) / 'scene.bin').read_bytes())
            observed = wrapped = requested = 0
            for i in range(8192, len(raw), 8192):
                previous, current = raw[i - 8192:i], raw[i:i + 8192]
                actor = previous[0xE68:0xEA8]
                if actor[10] != 0x1A or actor[1] != 2:
                    continue
                timer = actor[0x39]
                if previous[0xB9C] != current[0xB9C]:
                    observed += 1
                    timer -= 1
                    if timer == 0:
                        timer = 30
                        wrapped += 1
                        requested += int.from_bytes(actor[8:10], 'little') >= 256
                self.assertEqual(timer, current[0xE68 + 0x39], (clip, i // 8192))
            self.assertEqual((ticks, resets, cues), (observed, wrapped, requested))

    @unittest.skipUnless(CAPTURES, 'Requires the numbered Intro WRAM captures')
    def test_native_ship_commands_in_audio_ring(self):
        # $80:88A2 enqueues command and pan at $0B72, then advances +2
        # modulo 32. Check the command independently of its stereo position.
        for clip, counts in [(4, (1, 6)), (5, (0, 17)), (6, (1, 31))]:
            raw = memoryview((Path(CAPTURES) / str(clip) / 'scene.bin').read_bytes())
            commands = []
            for i in range(8192, len(raw), 8192):
                prev, now = raw[i - 8192:i], raw[i:i + 8192]
                old, ship = prev[0xE68:0xEA8], now[0xE68:0xEA8]
                expected = []
                if old[0] and old[10] == 0x1A:
                    if old[1] == 2 and old[0x39] == 1 and prev[0xB9C] != now[0xB9C] and old[9] >= 1:
                        expected.append(0x19)
                    if (old[1] == 0 and old[2] == 0 and ship[2] == 2) or (old[3] == 16 and ship[3] == 18):
                        expected.append(0x18)
                start = prev[0xBA3]
                added = [now[0xB72 + ((start + j) & 31)] for j in range(0, (now[0xBA3] - start) & 31, 2)]
                actual = [cmd for cmd in added if cmd in (0x18, 0x19)]
                self.assertEqual(expected, actual, (clip, i // 8192))
                self.assertEqual(actual, carrier_requests(raw, i // 8192))
                commands.extend(actual)
            self.assertEqual(counts, (commands.count(0x18), commands.count(0x19)))


if __name__ == '__main__':
    unittest.main()
