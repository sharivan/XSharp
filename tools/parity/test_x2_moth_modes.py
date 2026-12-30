"""P01. Idle-port races, retained high echo, header-only reads and both saved states."""
from copy import deepcopy
from dataclasses import replace
import json
import os
from pathlib import Path
import unittest
from unittest.mock import patch

import native_x2_moth_modes as modes


def receipt():
    return json.loads(modes.DEST.with_suffix(".json").read_bytes())


def start():
    seed = modes.rx.Seed(0, 1, 0, 0, 21477272, 2050560, 0)
    return modes.Start(seed, ((12, 548), (1934,)), 7300, 16384)


class ModeTiming(unittest.TestCase):
    def test_zero_mask_reset_and_three_empty_scans(self):
        self.assertEqual(modes.reset_cycles(), 4036)
        state = start()
        c = state.seed.cpu_rate
        for primary in (False, True):
            low, high, empty, retry = modes.mode_clock(state, 1000*c, 1340*c, primary)
            self.assertEqual((low-1000*c, high-low, empty, retry), ((8606+16*primary)*c, 14*c, 3, 0))
            self.assertFalse(modes.rx.acknowledged(low, low))
            self.assertTrue(modes.rx.acknowledged(low+1, low))
            self.assertFalse(modes.rx.acknowledged(low+1+6*state.seed.receiver_rate, high))

    def test_one_tick_either_side_of_the_two_sample_window(self):
        state = start()
        c = state.seed.cpu_rate
        origin = 1000*c
        first = origin+137*c
        second = first+8*c
        times = []
        for write in (first-1, first, first+1, second, second+1):
            low, high, idle, miss = modes.mode_clock(state, origin, write, False)
            times.append((low, idle, miss))
        base = times[0][0]
        self.assertEqual(times, [(base, 0, 0), (base, 0, 0), (base+24*c, 0, 1),
                                 (base+24*c, 0, 1), (base+92*c, 1, 0)])

    def test_first_nonempty_header_on_both_sides_of_the_receiver_read(self):
        c = start().seed.cpu_rate
        for high in (8620*c, 8636*c):
            at = high+7*c
            self.assertEqual(modes.first_header(high, at-1, c), at+73*c)
            self.assertEqual(modes.first_header(high, at, c), at+73*c)
            self.assertEqual(modes.first_header(high, at+1, c), at+93*c)

    def test_reject_timer_crossing_instead_of_assuming_an_idle_poll(self):
        state = start()
        c = state.seed.cpu_rate
        for pulse in (981, 1000, 1150, 1358):
            with self.assertRaisesRegex(ValueError, "Timer zero"):
                modes.mode_clock(replace(state, first_pulse=pulse), 1000*c, 1340*c, False)
        with self.assertRaisesRegex(ValueError, "Unaligned"):
            modes.mode_clock(state, 1000*c+1, 1340*c, False)

    def test_header_walk_never_indexes_destination_or_body(self):
        class Counts:
            def __len__(self):
                return 0x180000

            def __getitem__(self, slot):
                # Only the little-endian count at the start of each header is available.
                known = {9*32768+n: length for n, length in ((0, 11), (15, 100), (119, 0))}
                if slot.stop != slot.start+2:
                    raise AssertionError("Unexpected access size")
                return known[slot.start].to_bytes(2, "little")

        with patch.object(modes.moth.asm, "read", return_value=bytes(3)) as read:
            self.assertEqual(modes.count_headers(Counts(), 5), (11, 100))
            read.assert_called_once_with(unittest.mock.ANY, 0x09800F, 3)
            read.return_value = b"\xfe\x7f\x00"
            with self.assertRaises(ValueError):
                modes.count_headers(Counts(), 5)
            for bad in (0, 255):
                with self.assertRaises(ValueError):
                    modes.count_headers(Counts(), bad)

    def test_receipt_consistency_and_changed_totals(self):
        data = receipt()
        self.assertEqual(modes.render(data), modes.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for key in ("callbacks", "polls", "words", "elapsed", "reset"):
            altered = deepcopy(data)
            altered[key] += 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                modes.verify(altered)
        data["modes"][0][2] += 1
        data["modes"][1][2] -= 1
        with self.assertRaises(ValueError):
            modes.verify(data)


KEYS = ("MOTH_TIMING", "MOTH_PAIRS", "SCENE_DIR")


@unittest.skipUnless(all(os.getenv("XSHARP_TEST_"+k) for k in KEYS), "Optional private Moth recordings")
class ModesReplay(unittest.TestCase):
    def test_two_full_predictions_before_group_comparison(self):
        paths = [Path(os.environ["XSHARP_TEST_"+k]) for k in KEYS]
        self.assertEqual(modes.evidence(*paths), receipt())

    def test_a_changed_high_echo_or_frame_invalidates_the_join(self):
        folder = Path(os.environ["XSHARP_TEST_MOTH_TIMING"])/"MN"
        image = (folder/"source.sfc").read_bytes()
        raw = modes.rx.read_state(folder/"recording.bk2", "MN")
        for address in (modes.rx.SMP+0x85, modes.WRAM+0x136, modes.RECEIVER+0xC3, modes.rx.SMP+0x92):
            data = bytearray(raw)
            page, index = divmod(address, modes.rx.PAGE)
            modes.rx.pages(data, {page})[page][index] ^= 1
            with self.subTest(address=address), self.assertRaises(ValueError):
                modes.decode_start(image, data)


if __name__ == "__main__":
    unittest.main()
