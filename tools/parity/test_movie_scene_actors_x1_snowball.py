"""Snowball dust is program $27 of the shared X1 effect $10."""
import unittest

from movie_scene_actors_x1 import dispatch, measurements
from test_movie_scene_actors_x1 import entity, observe, record


DUST = 'Enemies.Snowball.SnowballDustEffect'


class SnowballDustTests(unittest.TestCase):
    def test_only_the_exact_type_and_program_own_the_dust_fields(self):
        dust = entity(DUST)
        self.assertEqual(0x10, dispatch('effect', dust))
        self.assertIsNone(dispatch('child', dust))
        self.assertIsNone(dispatch('effect', entity('Other.' + DUST)))
        slot = record(0x10, phase=1, parameter=0x27, size=32)
        slot[4:10] = bytes([128, 72, 25, 65, 133, 2])
        dust['position'] = [1656960 << 8, 165185 << 8]
        metrics = observe(0x1928, slot, dust)['pools']['effect']['metrics']
        self.assertEqual({'position', 'lifecycle', 'visible', 'parameter'}, set(metrics))
        self.assertTrue(all(score['equal'] == 1 for score in metrics.values()))
        dust['position'][0] -= 128 << 8
        slot[14] = 0x81
        metrics = observe(0x1928, slot, dust)['pools']['effect']['metrics']
        for name in ('position', 'visible'):
            self.assertEqual(1, metrics[name]['different'])
        self.assertNotIn('velocity', metrics)

        slot[10] = 0x31
        pool = observe(0x1928, slot, dust)['pools']['effect']
        self.assertEqual(1, pool['selectorMismatch'])
        self.assertEqual({}, pool['metrics'])
        self.assertEqual({}, measurements('effect', dust, slot))
        slot[10] = 0x10
        for program in (0, 0x0B, 0x0E, 0x28):
            slot[11] = program
            self.assertEqual({'parameter': (program, 0x27)}, measurements('effect', dust, slot))
        slot[11] = 0x27
        wrong = entity('XSharp.Enemies.X1.CrusherBurst')
        self.assertEqual({'parameter': (0x27, 0)}, measurements('effect', wrong, slot))

    def test_dust_requires_a_unique_current_owner_and_initialized_phase(self):
        dust = entity(DUST, pending=True)
        slot = record(0x10, phase=0, parameter=0x27, size=32)
        metrics = observe(0x1988, slot, dust)['pools']['effect']['metrics']
        self.assertEqual({'position', 'lifecycle', 'parameter'}, set(metrics))
        dust['slot'] = 0x19A8
        pool = observe(0x1988, slot, dust)['pools']['effect']
        self.assertEqual(1, pool['ambiguous'])
        self.assertEqual({}, pool['metrics'])

    def test_ending_dust_uses_the_recycled_bytes_and_post_scroll_window(self):
        # Independent native receipt. No reference value drives the actor adapter.
        import gzip
        from test_x1_penguin_ending import NATIVE
        scene = gzip.decompress((NATIVE / 'scene.bin.gz').read_bytes())
        def word(data, index):
            return int.from_bytes(data[index:index+2], 'little')

        ages = {}
        spawned = retired = held = visits = previous_errors = 0
        for offset in range(8192, len(scene), 8192):
            before, current = scene[offset-8192:offset], scene[offset:offset+8192]
            for address in range(0x1928, 0x1D08, 32):
                old = before[address:address+32]
                slot = current[address:address+32]
                if not slot[0] or word(slot, 10) != 0x2710:
                    if address in ages:
                        self.assertEqual(8, ages.pop(address))
                        self.assertEqual(bytes(4), slot[:4])
                        self.assertEqual(bytes(2), slot[14:16])
                        self.assertEqual(old[4:14] + old[16:], slot[4:14] + slot[16:])
                        retired += 1
                    continue
                if before[0xB9C] == current[0xB9C]:
                    self.assertEqual(old, slot)
                    held += 1
                    continue

                age = ages[address] = ages.get(address, -1) + 1
                visits += 1
                if age == 0:
                    self.assertEqual(bytes(2), old[:2])
                    self.assertEqual((old[4], old[7]), (slot[4], slot[7]))
                    self.assertEqual(old[26:], slot[26:])
                    spawned += 1
                self.assertEqual((0x2B, 0, 0x8D8B, 0x30),
                                 (slot[17], slot[18], word(slot, 22), slot[24]))
                self.assertEqual((0x80, 0x7F, 0xDC8E) if age == 8 else (0, 8 - age, 0xDC8B),
                                 (slot[15], slot[19], word(slot, 20)))

                def submits(camera):
                    x = word(slot, 5) - word(camera, 0x1E4D)
                    y = word(slot, 8) - word(camera, 0x1E50)
                    return age > 0 and -32 <= x < 288 and -16 <= y < 240
                shown = bool(slot[14] & 128)
                self.assertEqual(shown, submits(current))
                previous_errors += shown != submits(before)
        self.assertEqual({}, ages)
        self.assertEqual((57, 57, 10, 513, 2), (spawned, retired, held, visits, previous_errors))


if __name__ == '__main__':
    unittest.main()
