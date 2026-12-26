"""Pin X1's stage character selection relative to the checkpoint transition.

The frame scheduler and PPU are outside this probe. $80:8A45 ends in a scheduler
transfer and its own behavior is covered in x1-shared-808a45. Isolate the yields,
resource completion and queue consumer. An optional comparison reads a supplied
VRAM snapshot in memory, never writing the staging payload or any image.
"""
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_resource_streams as streams
from native_probe import Probe
from test_x1_bank84_rgb import descriptors


def _check(test, message):
    if not test:
        raise ValueError(message)


def _transfer(p):
    """Only the published descriptor crosses into the NMI probe."""
    (record,) = descriptors(p)
    nmi = Probe(p.image, db=0x80)
    nmi.put(0xA3, 8)
    for n in range(8):
        nmi.put(0x500 + n, p.byte(0x500 + n))
    nmi.run(0x808332, stop=(0x808378,))
    regs = {}
    requests = []
    for address, value in nmi.writes:
        reg = address & 65535
        regs[reg] = value
        if reg == 0x420B:
            _check((value, regs[0x4300], regs[0x4301]) == (1, 1, 0x18), "Expected DMA0 to VRAM")
            requests.append((regs[0x2115], regs[0x2116] | regs[0x2117] << 8,
                             regs[0x4305] | regs[0x4306] << 8,
                             regs[0x4302] | regs[0x4303] << 8, regs[0x4304]))
    _check(not nmi.byte(0xA3) and requests == [record], "Queue consumer changed the transfer")
    p.put(0xA3, nmi.byte(0xA3))
    return record


def stage_transfer(image, stage, *, when="commonReturn", checkpoint=0, wet=0, route=0):
    """Inject only stage inputs. Return metadata for both DMA submissions.

    Enter at $D2/$D3 = 02/00 in the Intro. The two B322 waits have the same caller PC
    but see different $98 values. A bounded completion stands in for each
    worker, checked independently by the resource tests and pattern_match.
    """
    if not 0 <= stage <= 12 or when not in ("entry", "commonReturn", "worker", "released"):
        raise ValueError("Expected X1 stage 0–12 and an explicit selection point")
    p = Probe(image, db=0x86)
    p.put(0xD2, 2)
    p.run(0x80953F)
    _check((p.pc, p.word(0xD2), p.byte(0x1FA0)) == (0x8095B5, 0x1602, 0x16),
           "Intro did not select the immediate setup path")
    p.put(0x1F7F, route)
    requests = []
    waits = []
    workers = []

    def set_inputs(site):
        if when == site:
            p.put(0x1F7A, stage)
            p.put(0x1F81, checkpoint)
            p.put(0x1F88, wet)

    def suspend(q):
        site = q.trace[-1]
        waits.append(site)
        if site == 0x80994F:
            requests.append(_transfer(q))
            set_inputs("commonReturn")
        if site != 0x80B322:
            return
        _check((q.d, q.db, q.m, q.ix) == (0, 0x86, 16, 8), "Bad direct list ABI")
        _check((q.word(0x90), q.word(0x92), q.word(0xF4), q.word(0xF8), q.byte(0xA3))
               == (0x101, 0xB271, 1, 0, 0), "Bad task launch or early publication")
        resource = q.byte(0x98)
        entry, source, size = streams.descriptor("X1", image, resource)
        workers.append(dict(resource=resource, directory=entry, source=source, size=size,
                            listAddress=0x860000 | q.word(0x10)))
        if len(workers) == 2:
            set_inputs("worker")
        # The real worker records the staging start and leaves the cursor at the end.
        q.put(0x7F8000 + 2 * resource, 0, 2)
        q.put(0xF8, size, 2)
        q.put(0xF4, 0, 2)

    set_inputs("entry")
    p.run(0x80953F, hooks={0x808A45: suspend, 0x808100: suspend}, limit=30000)
    _check(waits == [0x809939, 0x809942, 0x80B322, 0x80994F, 0x80B322], "Wait order changed")
    _check((p.pc, p.s, p.d, p.db, p.m, p.ix, p.word(0xD2), p.byte(0xD4))
           == (0x809975, 0x1FF, 0, 0x86, 8, 8, 4, 0), "Bad checkpoint handoff")
    _check(p.trace.count(0x809952) == 1 and p.trace.count(0x80B305) == 2, "Bad list count")
    requests.append(_transfer(p))
    set_inputs("released")
    for worker, record in zip(workers, requests):
        mode, target, count, offset, bank = record
        _check((mode, count, offset, bank) == (0x80, worker["size"], 0, 0x7F),
               "Transfer extent differs from its resource")
        worker.update(word=target, start=target * 2, end=target * 2 + count)
    return dict(stage=p.byte(0x1F7A), checkpoint=p.byte(0x1F81), flags=p.byte(0x1F88),
                common=workers[0], patterns=workers[1])


def pattern_match(image, vram, stage):
    """Check only the requested interval of a raw 64 KiB VRAM snapshot."""
    if len(vram) != 65536:
        raise ValueError("Expected 64 KiB of byte-addressed VRAM")
    info = stage_transfer(image, stage)["patterns"]
    worker, _ = streams.probe("X1", image, info["resource"], base=0)
    return all(vram[info["start"] + i] == worker.byte(0x7F0000 + i) for i in range(info["size"]))


class StagePatternWindow(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def test_stage_change_before_the_intro_latch_can_take_a_different_path(self):
        for stage in (0, 1, 2, 6, 11):
            p = Probe(self.image, db=0x86)
            p.put(0xD2, 2)
            p.put(0x1F7A, stage)
            p.run(0x80953F, stop=(0x8095CE,))
            if stage in (0, 11):
                self.assertEqual((0x8095B5, 0x16, 0x16), (p.pc, p.byte(0xD3), p.byte(0x1FA0)))
            else:
                self.assertEqual((0x8095CE, 2, 0), (p.pc, p.byte(0xD3), p.byte(0x1FA0)))

    def test_stage_is_sampled_between_common_publication_and_the_new_worker(self):
        for stage, selected, address, size in ((0, 0x1B, 0x86F5F7, 0x4800),
                                               (1, 0x27, 0x86F5FD, 0x5E00),
                                               (2, 0x0D, 0x86F603, 0x7400),
                                               (6, 0x60, 0x86F61B, 0x4C00),
                                               (11, 0x94, 0x86F633, 0x1D40)):
            for when in ("entry", "commonReturn", "worker", "released"):
                with self.subTest(stage=stage, when=when):
                    row = stage_transfer(self.image, stage, when=when)
                    self.assertEqual(stage, row["stage"])
                    common = row["common"]
                    self.assertEqual((0x0F, 0x100, 0x1000),
                                     (common["resource"], common["start"], common["end"]))
                    info = row["patterns"]
                    early = when in ("entry", "commonReturn")
                    self.assertEqual((selected if early else 0x1B, address if early else 0x86F5F7,
                                      0x1100, 0x2200, 0x2200 + (size if early else 0x4800)),
                                     (info["resource"], info["listAddress"], info["word"],
                                      info["start"], info["end"]))

    def test_late_checkpoint_preserves_the_override_but_cannot_change_the_resource(self):
        for route in (0, 1):
            for when in ("entry", "commonReturn", "worker", "released"):
                row = stage_transfer(self.image, 11, when=when, route=route, checkpoint=4)
                self.assertEqual(4 if when == "released" else 3 * route, row["checkpoint"])
                self.assertEqual(0x94 if when in ("entry", "commonReturn") else 0x1B,
                                 row["patterns"]["resource"])

    def test_defeated_stage_flag_and_the_addressable_character_interval(self):
        for when in ("entry", "commonReturn", "worker", "released"):
            row = stage_transfer(self.image, 2, when=when, wet=0x5C)
            self.assertEqual(0x5C if when == "released" else 0xDC, row["flags"])
            tile = 0x2000 + 32 * (0x27A1 & 1023)
            self.assertEqual(0x9420, tile)
            self.assertEqual(when in ("entry", "commonReturn"), tile + 32 <= row["patterns"]["end"])
        # The fortress characters are inside both extents. A nonempty tile alone
        # does not identify the worker that supplied it.
        for word in (0x1491, 0x34A7):
            tile = 0x2000 + 32 * (word & 1023)
            self.assertLessEqual(tile + 32, 0x2200 + 0x1D40)


if __name__ == "__main__":
    unittest.main()
