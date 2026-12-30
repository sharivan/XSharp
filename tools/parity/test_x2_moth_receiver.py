"""P01. Exact half-cycle ties, in-flight debits and saved-Z controls for Moth."""
from dataclasses import replace
import json
import os
from pathlib import Path
from struct import pack_into
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_receiver as rx


def receipt():
    return json.loads(rx.DEST.with_suffix(".json").read_bytes())


def synthetic(invisible=True):
    """Small mapped prefix with arbitrary clocks and a sequence crossing zero."""
    head = b"ActivatedWaterboxHost_v1"+rx.BLOCK+bytes(32)
    pos = len(head)+16
    payload = pos+2*rx.LIMIT
    data = bytearray(payload+3*rx.PAGE)
    data[:len(head)] = head
    pack_into("<QQ", data, len(head), rx.HOST, rx.LIMIT*rx.PAGE)
    data[pos+rx.LIMIT+rx.INVISIBLE] = int(invisible)
    for i, addr in enumerate((rx.SMP, rx.CPU, rx.COUNTER)):
        page, off = divmod(addr, rx.PAGE)
        data[pos+page] = 2
        data[pos+rx.LIMIT+page] = 1
        here = payload+i*rx.PAGE+off
        if addr == rx.SMP:
            pack_into("<H", data, here+8, 0x720)
            data[here+11] = data[here+0x84] = 255
            pack_into("<Qq", data, here+32, 2050560, 21477272)
        elif addr == rx.CPU:
            for offset, value in ((8, 0x83FA), (14, 50), (16, 0x7450), (20, 0x135), (0x28, 0x83F9)):
                pack_into("<H", data, here+offset, value)
            pack_into("<Q", data, here+0x48, 21477272)
        else:
            pack_into("<Q", data, here, 21477272*8+2)
    return bytes(data)


class ReceiverTests(unittest.TestCase):
    def test_cx4_debit_precedes_the_saved_half_step(self):
        from unittest.mock import patch
        at = 0x5AD978
        page = bytearray(rx.PAGE)
        initial = 3502136336
        with patch.object(rx, "pages", return_value={at//rx.PAGE: page}):
            pack_into("<Qq", page, at % rx.PAGE-8, 20000000, 4091808)
            self.assertEqual(rx.device_phase(b"", initial, 2), 4091808)
            for ahead in (0, 1, 4, 12):
                with self.assertRaises(ValueError):
                    rx.device_phase(b"", initial, ahead)
            pack_into("<Qq", page, at % rx.PAGE-8, 20000000, 4091808-21477272)
            self.assertEqual(rx.device_phase(b"", initial, 2), 4091808-21477272)
            pack_into("<Qq", page, at % rx.PAGE-8, 19999999, 4091808)
            with self.assertRaises(ValueError):
                rx.device_phase(b"", initial, 2)

    def test_movie_digest_precedes_archive_read(self):
        from unittest.mock import Mock
        movie = Mock()
        movie.read_bytes.return_value = b"not an archive"
        with self.assertRaisesRegex(ValueError, "Unexpected movie"):
            rx.read_verified_state(movie, "0"*64)

    def test_stack_pages_are_the_last_four_visible_before_the_thread_set(self):
        prefix = rx.BLOCK+bytes(32+16)
        flags = bytearray(rx.LIMIT)
        dirty = bytearray(rx.LIMIT)
        for i in (0xA674, 0xA680, 0xA68C, 0xA698):
            flags[i], dirty[i] = 5, 1
        page = bytearray(rx.PAGE)
        pack_into("<Q", page, 0xEC8, rx.HOST+0x10EBB8)
        pack_into("<Q", page, 0xF28, rx.HOST+0x11EB17)
        tail = page+bytes(3*rx.PAGE)+b"GuestThreadSet"
        data = prefix+flags+dirty+bytes(rx.PAGE)+tail
        self.assertEqual(rx.cpu_page(data), page)
        self.assertEqual(rx.trailing_fetch(rx.cpu_page(data), 2), 6)
        dirty[0xA699] = 1
        self.assertEqual(rx.cpu_page(data+b"x"), page)
        for wrong in (data[:-1], data+bytes(rx.PAGE-len(b"GuestThreadSet"))+b"GuestThreadSet",
                      prefix+flags+dirty+tail, prefix+flags+dirty+bytes(3*rx.PAGE)+b"GuestThreadSet"):
            with self.assertRaises(ValueError):
                rx.cpu_page(wrong)

    def test_visible_dirty_pages_skip_the_invisible_section_in_both_states(self):
        a = rx.decode(synthetic())
        self.assertEqual(rx.decode(synthetic(False)), a)
        self.assertEqual((a.debt, a.remaining, a.cursor, a.sequence), (2, 50, 0x7450, 255))
        with self.assertRaises(ValueError):
            rx.pages(synthetic(), [rx.INVISIBLE])
        with self.assertRaises(ValueError):
            rx.decode(synthetic()[:-1])

    def test_missing_dirty_bit_or_wrong_saved_instruction(self):
        data = synthetic()
        head = len(b"ActivatedWaterboxHost_v1")+len(rx.BLOCK)+32
        pos = head+16
        for k in (0, head, pos+rx.SMP//rx.PAGE, pos+rx.LIMIT+rx.SMP//rx.PAGE,
                  len(data)-3*rx.PAGE+rx.SMP%rx.PAGE+8, len(data)-2*rx.PAGE+rx.CPU%rx.PAGE+0x28):
            other = bytearray(data)
            other[k] ^= 1
            with self.subTest(k=k), self.assertRaises(ValueError):
                rx.decode(other)
        with self.assertRaises(ValueError):
            _ = replace(rx.decode(data), clock=3).debt

    def test_clock_recovery_includes_uncharged_cpu_substeps(self):
        seed = rx.decode(synthetic())
        for d in range(0, 13, 2):
            changed = replace(seed, origin=seed.origin-2+d)
            self.assertEqual(changed.debt, d)
            self.assertEqual(rx.Receiver.start(changed).at, seed.clock-d*seed.receiver_rate)

    def test_before_at_and_after_port_edges(self):
        self.assertEqual([rx.acknowledged(t, 57) for t in (56, 57, 58)], [False, False, True])
        # Q = 30 + 7*2 = 44. One equal poll shifts the next sample to 76.
        for w, q, waits in ((43, 44, 0), (44, 44, 0), (45, 76, 1), (76, 76, 1), (77, 108, 2)):
            self.assertEqual(rx.next_poll(30, w, 2), (q, waits))

    def test_counter_rollover_and_terminal_branch_are_independent(self):
        for terminal, ticks in ((False, 65), (True, 129)):
            for y in (0, 1, 254, 255):
                seed = replace(rx.decode(synthetic()), sequence=y)
                device = rx.Receiver.start(seed)
                start = device.at
                self.assertEqual(device.respond(terminal)-start, seed.cpu_rate*(ticks+4*int(y == 255)))
                self.assertEqual(device.y, (y+1) % 256)

    def test_interrupted_comparison_preserves_the_flag_until_branch(self):
        # Enter just as V225 starts. The first strobe is at 26. On a
        # tie CMP must return Z clear even though the wait spans readiness.
        for ack, expected in ((25, 1), (26, 2), (27, 2)):
            p = rx.Active(dict(cycles=225*1364))
            count = p.sample(0x83EB, ack, 1)
            self.assertEqual((count, len(p.interrupts), p.interrupts[0][0]), (expected, 1, 0x83EE))
            self.assertEqual([e[0] for e in p.events].count(0x83EB), expected)

    def test_terminal_token_and_bank_wrap_are_bounded(self):
        # A two-byte remainder, first CPU read crosses the bank boundary.
        seed = rx.Seed(225*1364, 2, 0x7FFF, 0, 21477272, 2050560,
                       (-(225*1364-2)*2050560) % 21477272)
        p = rx.Active(dict(cycles=seed.origin))
        p.run_block(seed)
        self.assertEqual([e[0] for e in p.events].count(0x83E5), 1)
        self.assertEqual(p.events[-1][0], 0x8456)
        for case in (replace(seed, remaining=0), replace(seed, cursor=0x7FFB), replace(seed, sequence=249)):
            with self.assertRaises(ValueError):
                rx.Active(dict(cycles=seed.origin)).run_block(case)

    def test_receipt_and_page_reject_a_different_result(self):
        self.assertEqual(rx.render(receipt()), rx.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for key in ("polls", "uncharged", "firstReady", "elapsed", "groups", "remaining", "callbacks", "last"):
            data = receipt()
            data[key] += 1
            with self.subTest(key=key), self.assertRaises(ValueError):
                rx.verify(data)
        for section, key in (("negative", 0), ("histogram", "12"), ("returns", "83EE"), ("passes", "1")):
            data = receipt()
            data[section][key] += 1
            with self.assertRaises(ValueError):
                rx.verify(data)

    @unittest.skipUnless(all(os.getenv("XSHARP_TEST_"+k) for k in ("MOTH_TIMING", "MOTH_PAIRS", "SCENE_DIR")),
                         "Optional Moth timing captures, paired inputs and independent WRAM reference")
    def test_receiver_from_both_private_starts(self):
        paths = [Path(os.environ["XSHARP_TEST_"+k]) for k in ("MOTH_TIMING", "MOTH_PAIRS", "SCENE_DIR")]
        self.assertEqual(rx.evidence(*paths), receipt())


if __name__ == "__main__":
    unittest.main()
