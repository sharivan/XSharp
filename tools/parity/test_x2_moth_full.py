"""ENG-20261229-05. Later worker interruptions and both complete Moth entrances."""
import json
import os
from pathlib import Path
import sys
from types import SimpleNamespace
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_x2_moth_full as full
from native_cx4_segments import SegmentProbe
from native_probe import Probe

game = full.game


def receipt():
    return json.loads(full.DEST.with_suffix(".json").read_bytes())


class FullControl(unittest.TestCase):
    def test_restrict_sampling_to_the_reviewed_stack_and_idle_cycles(self):
        for op in ("PLA", "PLY"):
            self.assertEqual(game.sampling(op, "i", 36), (8, False))
        self.assertEqual(game.sampling("NOP", "i", 14), (6, True))
        self.assertEqual(game.sampling("PHY", "i", 30), (8, False))
        self.assertEqual(game.sampling("RTS", "i", 42), (6, False))
        for op, mode, clocks in (("NOP", "i", 16), ("RTS", "i", 44), ("RTS", "a", 42),
                                 ("PHY", "i", 22), ("PLY", "i", 28), ("PLA", "i", 28)):
            with self.subTest(op=op, mode=mode, clocks=clocks), self.assertRaises(ValueError):
                game.sampling(op, mode, clocks)

    def test_fresh_entry_replaces_only_the_expected_producer_continuation(self):
        words = {0x40: 0x103, 0x42: 0xAD38, 0x44: 0x174, 0x46: 0x17F}
        frames = (("RTS", 0x17C), ("RTS", 0x179))
        p = SimpleNamespace(x=0x10, s=0x17F, calls=[], saved={0: (), 0x10: frames},
                            byte={0xA0: 0x10}.__getitem__, word=words.__getitem__)
        for address, value in words.copy().items():
            words[address] ^= 1
            with self.subTest(address=address), self.assertRaises(ValueError):
                full.fresh_stack(p)
            words[address] = value
        p.saved[0x10] = frames[:1]
        with self.assertRaises(ValueError):
            full.fresh_stack(p)
        p.saved[0x10] = frames
        p.calls.append(frames[0])
        with self.assertRaises(ValueError):
            full.fresh_stack(p)
        p.calls.clear()
        self.assertTrue(full.fresh_stack(p))
        self.assertEqual(p.saved, {0: ()})
        self.assertFalse(full.fresh_stack(p))

    def test_retained_worker_clears_the_post_only_after_the_producer(self):
        rows = [dict(pc=pc, current=owner, post=post) for pc, owner, post in (
            (0x8186, 96, 255), (0x819D, 96, 255), (0x8105, 96, 255),
            (0x8156, 0, 255), (0xCEA4, 0, 255), (0x8156, 16, 255),
            (0x812B, 16, 255), (0x8156, 96, 0), (0x8186, 96, 0),
        )]
        full.retained_order(rows)
        for at, field in ((0, "post"), (1, "current"), (5, "post"), (6, "post"), (7, "post")):
            with self.subTest(at=at, field=field), self.assertRaises(ValueError):
                altered = [r.copy() for r in rows]
                altered[at][field] ^= 255
                full.retained_order(altered)
        with self.assertRaises(ValueError):
            full.retained_order(rows[:5]+rows[6:])

    def test_rebuild_report_and_verify_counts(self):
        self.assertEqual(full.render(receipt()), full.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("MN", "first", 2), ("MB", "active", -1, -1), ("MN", "restarts", 0),
                     ("MB", "origins", 0, 1), ("MN", "instructions"), ("MB", "splits"),
                     ("MB", "producer", "flags", 0), ("MN", "producer", "suspensions", "decoder", 1),
                     ("MN", "hud", "toggle"), ("MB", "hud", "release"),
                     ("MN", "costs", "delays", 3), ("MB", "costs", "resumed"),
                     ("MN", "later", "workers", "008156"), ("MB", "complete", "workers", "00B28B")):
            item = receipt()
            ref = item
            for value in path[:-1]:
                ref = ref[value]
            ref[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                full.verify(item)
        for key in full.full.END:
            for section in ("complete", "later"):
                for field, value in receipt()[key][section].items():
                    if isinstance(value, int):
                        item = receipt()
                        item[key][section][field] += 1
                        with self.subTest(key=key, section=section, field=field), self.assertRaises(ValueError):
                            full.verify(item)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Supply X2 USA")
class FullCpu(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = full.moth.asm.load_game("X2")

    def crossing(self, start, boundary, width=8):
        p = Probe(self.image, db=6, m=width, ix=16)
        p._ram.update({0x7E0000+i: 0 for i in range(8192)})
        p.s = 0x2BD
        p.put(p.s+1, 0x4123, 2)
        p.trace = game.TraceGame(p, None)
        p.trace.edge = boundary
        p.run(start, stop=game.Until(p.trace, -1), limit=10)
        return p

    def test_burner_497_nop_is_two_clocks_too_early(self):
        p = self.crossing(0xB2FD, 4, 16)
        self.assertEqual(p.trace, [0xB2FD, 0xB2FE])
        self.assertEqual((p.pc, p.a, p.s), (0xB2FF, 0x4123, 0x2BF))
        self.assertEqual(p.trace.poll, (0xB2FE, 10, 38, 46))
        early = self.crossing(0xB2FD, 2, 16)
        self.assertEqual((early.pc, early.s), (0xB2FE, 0x2BD))
        self.assertEqual(early.trace.poll, (0xB2FD, -2, 6, 14))

    def test_burner_508_post_after_negative_bit_was_already_tested(self):
        p = self.crossing(0xB30B, 120)
        self.assertEqual(p.trace, [0xB30B, 0x8184, 0x8186, 0x8189, 0x818B])
        self.assertEqual((p.pc, p.s), (0xB30E, 0x2BD))
        self.assertEqual(p.trace.poll, (0x818B, -4, 32, 38))

    def test_word_index_push_and_pull_sample_the_last_byte(self):
        push = self.crossing(0xB2CD, 16)
        self.assertEqual((push.s, push.trace.poll), (0x2BB, (0xB2CD, -16, 6, 14)))
        pull = self.crossing(0xB2E3, 22)
        self.assertEqual((pull.s, pull.y, pull.trace.poll), (0x2BF, 0x4123, (0xB2E3, -22, 6, 14)))

    def scheduler(self, slot, stack):
        p = Probe(self.image, db=6, x=slot, s=stack)
        p.trace = game.Trace(p)
        p.put(0xA0, slot)
        p.put(0x09CE, 255)
        return p

    def test_scan_cost_changes_with_the_producer_status(self):
        for state, pc, sp, expected in ((0, 0x812B, 0x138, 1258), (1, 0xAD38, 0x17F, 428),
                                        (2, 0x8156, 0x179, 554)):
            p = self.scheduler(0, 0x138)
            p.put(0x40, 0x100 | state, 2)
            p.put(0x42, 0xAD38, 2)
            p.put(0x44, 0x174, 2)
            p.put(0x46, 0x17F, 2)
            p.put(0x175, 0x24)
            p.run(0x817E, stop=(0xAD38, 0x8156, 0x812B), limit=120)
            self.assertEqual((p.pc, p.s, p.trace.elapsed), (pc, sp, expected))
            self.assertEqual(p.byte(0x9CE), 255)
        for pc, sp, expected in ((0x817E, 0x174, 1030), (0x8157, 0x17F, 1106)):
            p = self.scheduler(0x10, sp)
            p.run(pc, stop=(0x812B,), limit=120)
            self.assertEqual((p.pc, p.x, p.trace.elapsed), (0x812B, 0x60, expected))

    def test_decoder_post_survives_until_the_returning_scan(self):
        p = self.scheduler(0x60, 0x2BA)
        p._status(0x24)
        p.run(0x8186, stop=(0x819D,))
        self.assertEqual((p.trace.elapsed, p.s, p.word(0x90), p.word(0x94)), (318, 0x2B5, 0x102, 0x2B5))
        p.run(0x819D, stop=(0x8105,))
        self.assertEqual((p.trace.elapsed, p.s, p.byte(0x9CE)), (154, 0x2FF, 255))
        p.put(0x30, 0x102, 2)
        p.put(0x34, 0x138, 2)
        p.put(0x139, 0x34)
        p.run(0x8105, stop=(0x8156,))
        self.assertEqual((p.trace.elapsed, p.s, p.byte(0x9CE)), (450, 0x13B, 255))
        # Skip the two ordinary tasks. Slot six still has its real saved frame.
        p.x = 0x60
        p.run(0x812B, stop=(0x8156,))
        self.assertEqual((p.trace.elapsed, p.s, p.byte(0x9CE)), (360, 0x2BA, 0))
        # BIT retained V from the post, while PLX cleared N and Z.
        self.assertEqual((p.word(0x90), p.x, p.p), (0x103, 0x60, 0x64))

    def test_heart_tank_reads_the_seven_flags_initialized_by_the_cpu(self):
        low = bytearray(8192)
        low[0x1FAD] = 1
        low[0x1FD1] = low[0x9FF] = 26
        low[0x09E6], low[0x09DD], low[0x09E0] = 1, 40, 80
        p = full.Entrance(self.image, low)
        p.display = 1
        with self.assertRaises(ValueError):
            p.byte(0x06601B)
        p.run(0xD25A, stop=(0xD291,), limit=2500)
        self.assertEqual((p.pc, p.byte(0x6626), p.word(0x6627)), (0xD291, 16, 64))
        flags = sorted(full.HUD)
        prior = [p.byte(a) for a in flags]
        self.assertEqual(p.hud[1, full.INITIALIZE], 7)
        p.run(0xD291, stop=(0xD2AA,), limit=2500)
        self.assertEqual((p.pc, p.byte(0x6620), p.calls), (0xD2AA, 1, []))
        # Vary the reservation count and byte offset independently.
        # Only addresses touched by the device matter for this control.
        for count, start in ((16, 64), (16, 24), (6, 28), (7, 28)):
            unit = SegmentProbe(self.image, None)
            for addr in range(0x220, 0x62A):
                unit.data[addr] = p._ports.get(0x6000+addr, 0)
            unit.data[0x626] = count
            unit.data[0x627:0x629] = start.to_bytes(2, "little")
            unit.run(0, limit=80000)
            self.assertEqual(min(unit.stores), start)
            self.assertFalse(any(unit.reads[a-0x066000] for a in flags))
            touched = [a for a in flags if unit.stores[a-0x066000]]
            self.assertEqual(touched, [flags[-1]] if start == 24 else [])
        p._status(0x34)
        p.run(0x01E52C, limit=100)
        self.assertEqual([a for a, _ in p.writes], flags[::-1])
        self.assertEqual([p.byte(a) ^ v for a, v in zip(flags, prior)], [4]*7)
        p.run(0x01E53D, limit=100)
        self.assertEqual([p.byte(a) for a in flags], prior)
        for a in (0x066000, 0x066002, 0x06601F):
            with self.assertRaises(ValueError):
                p.byte(a)

    def test_snapshot_and_empty_vehicle_costs_are_separate_from_player_admission(self):
        for snapshot, vehicle, clocks in ((0, 0, 596), (0, 1, 612), (1, 0, 442), (1, 1, 458)):
            for inhibit in (0, 1):
                with self.subTest(snapshot=snapshot, vehicle=vehicle, inhibit=inhibit):
                    p = Probe(self.image, db=6, m=8, ix=8)
                    p.trace = game.Trace(p)
                    p.put(0x09DD, 735, 2)
                    p.put(0x09E0, 784, 2)
                    p.put(0x1F2B, snapshot)
                    p.put(0x1F27, vehicle)
                    p.put(0x1F24, inhibit)
                    p.run(0xCE75, stop=(0xCEA4, 0xCEA8), limit=60)
                    self.assertEqual((p.pc, p.trace.elapsed),
                                     (0xCEA8, clocks+6) if inhibit else (0xCEA4, clocks))
                    self.assertEqual((p.word(0x9FA), p.word(0x9FC)), (0, 0) if snapshot else (735, 784))
                    self.assertEqual((0xCF60 in p.trace, 0xCF4F in p.trace), (bool(vehicle), not vehicle))
                    self.assertEqual(p.byte(0x09CC), 1)


@unittest.skipUnless(os.getenv("XSHARP_TEST_MOTH_FULL") and os.getenv("XSHARP_TEST_SCENE_DIR"),
                     "Supply private full-length Moth controls and reference samples")
class FullReplay(unittest.TestCase):
    def test_predict_every_display_from_the_archive_and_then_check_both_modes(self):
        data = full.evidence(Path(os.environ["XSHARP_TEST_MOTH_FULL"]), Path(os.environ["XSHARP_TEST_SCENE_DIR"]))
        full.verify(data)
        self.assertEqual(data, receipt())


if __name__ == "__main__":
    unittest.main()
