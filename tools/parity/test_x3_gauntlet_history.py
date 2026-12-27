"""X3 USA staged source ownership on the Crush Crawfish transfers.

Exercise the object and expansion tasks and both copied DMA consumers.
Never retain art. The optional --complete run also plays the selected
level entry and the pad approach. Count grants, not hardware frames.
"""
from collections import Counter, deque
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_object_programs as programs
import native_resource_streams as streams
import native_stage_jobs as stage_jobs
from test_x3_gauntlet_rooms import LastPC, Reload, TAIL


COMPLETE = __name__ == "__main__" and "--complete" in sys.argv
if COMPLETE:
    sys.argv.remove("--complete")
ALIASES = {(0, 24): 0x089068, (6, 10): 0x088CF7, (12, 9): 0x089068, (15, 5): 0x0891A2}
SECOND = range(0x7F2100, 0x7F2300)
MASK = 0xA5


def digest(p, span=TAIL):
    return sha256(bytes(p.byte(a) for a in span)).hexdigest()


class Staging(Reload):
    """Track writes and publication boundaries without simulating a video device."""

    def __init__(self, image):
        super().__init__(image)
        self.stores = Counter()
        self.publications = []
        self.secondary = []
        self.retired = []
        self.addresses = []
        self.history = None
        self.first = None
        self.entry = None
        self.observed = {}
        self.pad = []
        self.reloads = []
        self.checkpoint = None

    def _write(self, addr, value, bits):
        if addr in TAIL:
            self.stores[self.grants, self.byte(0x98), self.trace[-1]] += 1
        super()._write(addr, value, bits)

    def drain(self):
        start = len(self.transfers)
        super().drain()
        if self.grants == 5 and self.entry:
            self.history = digest(self)
        for grant, address, count, dest in self.transfers[start:]:
            if address < TAIL.stop and address + count > TAIL.start:
                self.publications.append((grant, address, count, dest, digest(self)))
            if address < SECOND.stop and address + count > SECOND.start:
                self.secondary.append((grant, address, count, dest, digest(self, SECOND)))

    def __contains__(self, pc):
        if pc == 0x00815A:
            if self.checkpoint is None:
                self.retired.append((self.grants, self.byte(0xA0), self.word(0x40), self.word(0xF9),
                                     self.s, self.db, self.d, self.m, self.ix))
                return self.byte(0xA0) == 0x10
        elif pc == 0x00B365 and self.byte(0x98) == 0x5F:
            self.addresses.append((self.grants, self.db << 16 | self.y, self.a, self.word(0), self.m, self.ix))
        elif pc == 0x009ABC:
            self.entry = (self.grants, self.byte(0x1FAE), self.byte(0x1FB5))
            if self.checkpoint == 1:
                self.put(0x1FB5, 1)
        elif pc == 0x009C28:
            if self.first is None:
                self.first = self.grants
            self.put(0xA8, inputs(self.checkpoint, self.grants - self.first), 2)
            return False
        elif pc == 0x01EC47:
            self.pad.append((self.grants, self.d, self.byte(self.d + 11)))
        elif pc == 0x009F26:
            self.reloads.append((self.grants, self.byte(0x1FB5), self.byte(0x1FE0)))
        elif pc == 0x00998C:
            if self.first is not None:
                self.observed[self.grants - self.first] = (
                    self.word(0x09DD), self.word(0x09E0), self.word(0x09DA), self.byte(0x0A7B),
                    self.byte(0x1FB5), self.byte(0x1FE0), self.byte(0x1F18), self.word(0xD2),
                    self.byte(0x09FF) & 127)
            return bool(self.finishes and self.finishes[-1][1] == 9 and self.grants >= self.finishes[-1][0] + 2)
        return super().__contains__(pc)

    def _grants(self, limit, hooks=None):
        self.running = True
        self.trace = LastPC()
        self.writes = deque(maxlen=32)
        self.run(0x0080FB, stop=self, limit=limit, hooks=hooks or {})

    def single(self, stage, selector, *, register=None):
        """Inject the two source keys but use the ROM's registration and dispatch."""
        initial = register or (stage, selector)
        self.put(0x1FAE, initial[0])
        self.put(0x1F18, initial[1])
        self.run(0x00B1DC, stop=self)
        if (self.word(0x40), self.word(0x42), self.starts) != (0x0101, 0xB1FC, [(0, 0, 0, initial[1])]):
            raise ValueError("Unexpected object registration")
        if register:
            self.put(0x1FAE, stage)
            self.put(0x1F18, selector)
        self._grants(650000)
        if any(self.calls.frames.values()):
            raise ValueError("Unexpected pending subroutine at object retirement")

    def play(self, checkpoint):
        """Select stage 0C before the common load. Only CP1 overrides the reset checkpoint."""
        self.checkpoint = checkpoint
        for addr, value in ((0x1FAE, 12), (0x1FD2, 32), (0x1FB2, 1), (0xD0, 2), (0xD1, 2), (0xD2, 4),
                            (0x30, 1), (0x7EFFC2, 0x20)):
            self.put(addr, value)
        self.put(0x7EFFC0, 0x8040, 2)
        self.put(0x32, 0x9987, 2)
        self._grants(9000000, dict.fromkeys((0x0083D5, 0x0084CA), lambda _: None))
        # The fade helper is canceled by the reload with two suspended calls.
        canceled = [(("RTS", 0x023D), 0x008678), (("RTS", 0x023B), 0x00863E)]
        if {s: calls for s, calls in self.calls.frames.items() if calls} != {0x40: canceled}:
            raise ValueError("Unexpected scheduler return state")


def inputs(checkpoint, t):
    if checkpoint == 1:
        return (0x100 if t < 133 else 0) | (0x80 if 92 <= t < 133 else 0) | (0x8000 if 94 <= t < 104 else 0)
    if checkpoint == 0:
        buttons = 0
        if 30 <= t < 72 or 270 <= t < 895:
            buttons |= 0x0100
        if 97 <= t < 169:
            buttons |= 0x0200
        if 270 <= t < 303 or 741 <= t < 772 or 792 <= t < 832 or 854 <= t < 895:
            buttons |= 0x0080
        if (282 <= t < 303 or 306 <= t < 337 or 743 <= t < 748 or 798 <= t < 812
                or 856 <= t < 866):
            buttons |= 0x8000
        return buttons
    raise ValueError("Unknown checkpoint")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class X3GauntletHistoryTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_four_aliases_publish_before_the_next_worker(self):
        # The first four cases supply the stage and selector before registration.
        # Also swap both keys after registration to verify when they are consumed.
        for stage, selector, registered in (
                (0, 24, None), (6, 10, None), (12, 9, None), (15, 5, None), (12, 9, (6, 10))):
            with self.subTest(stage=stage, selector=selector, initial=registered):
                p = Staging(self.image)
                for a in TAIL:
                    p.put(a, (a ^ MASK) & 255)
                for a in SECOND:
                    p.put(a, (a ^ MASK) & 255)
                before, second = digest(p), digest(p, SECOND)
                p.single(stage, selector, register=registered)
                first = ALIASES[stage, selector]
                jobs = [(1, first, 0x5F)]
                workers = [(1, 0x5F, 0)]
                stops = [(1, 0x60, 0x0102, 0x14E0, 0x02BF, 6, 0, 8, 16)]
                end, size = 8, 0x14E0
                if stage == 6:
                    end, size = 10, 0x1640
                    jobs.append((8, first + 6, 0x19))
                    workers.append((8, 0x19, 0x14E0))
                    stops.append((8, 0x60, 0x0102, 0x1640, 0x02BF, 6, 0, 8, 16))
                elif stage == 15:
                    end, size = 13, 0x2100
                    jobs.append((8, first + 6, 0xD2))
                    workers.append((8, 0xD2, 0x14E0))
                    stops.append((8, 0x60, 0x0102, 0x2100, 0x02BF, 6, 0, 8, 16))
                stops.append((end, 0x10, 0, size, 0x017F, 6, 0, 8, 16))
                self.assertEqual((p.jobs, p.workers, p.retired), (jobs, workers, stops))
                self.assertEqual(p.finishes, [(end, selector, size)])
                self.assertEqual(p.addresses, [(2 + i, 0x08DB88 + 3 * i, i * 1024, 0x120 if i == 5 else 1024, 16, 16)
                                               for i in range(6)])
                rows = [(2 + i, 0x7F0000 + (i << 10), 0x400, 0x7400 + (i << 9)) for i in range(5)]
                rows.append((7, 0x7F1400, 0x120, 0x7E00))
                if stage == 6:
                    rows.append((9, 0x7F14E0, 0x160, 0x7F00))
                elif stage == 15:
                    rows.extend((9 + i, 0x7F14E0 + (i << 10), 0x400, 0x6000 + (i << 9)) for i in range(3))
                    rows.append((12, 0x7F20E0, 0x220, 0x6600))
                self.assertEqual(p.transfers, rows)
                self.assertEqual(p.publications[0], (7, 0x7F1400, 0x120, 0x7E00, before))
                self.assertEqual(p.tail_owners[TAIL.start - 1], (1, 0x5F, 0x00B7AC))
                if stage == 6:
                    self.assertNotEqual(before, digest(p))
                    self.assertEqual(p.publications[1:], [(9, 0x7F14E0, 0x160, 0x7F00, digest(p))])
                    self.assertEqual(p.stores, {(8, 0x19, 0x00B7AC): 42, (8, 0x19, 0x00B7EB): 22})
                elif stage == 15:
                    self.assertNotEqual(before, digest(p))
                    self.assertEqual(p.publications[1:], [(9, 0x7F14E0, 0x400, 0x6000, digest(p))])
                    self.assertEqual(p.stores, {(8, 0xD2, 0x00B7AC): 22, (8, 0xD2, 0x00B7EB): 42})
                    self.assertEqual(p.secondary, [(12, 0x7F20E0, 0x220, 0x6600, second)])
                    self.assertEqual(digest(p, SECOND), second)
                else:
                    self.assertEqual((len(p.publications), p.stores, digest(p)), (1, {}, before))

    def test_only_specific_stage_programs_can_replace_this_history(self):
        table = programs.catalogue("X3", self.image)
        sets = {row["address"]: row for row in table["loadSets"]}
        aliases, overlap = {}, {}
        for stage, listing in enumerate(table["stages"]):
            for selector, addr in enumerate(listing["selectors"]):
                for row in sets[addr]["records"]:
                    index = int(row["resource"], 16)
                    base = 0x7F0000 + row["stagingOffset"]
                    end = base + row["outputBytes"]
                    if index == 0x5F:
                        aliases[stage, selector] = programs.snes(addr)
                        self.assertEqual((base, end, base + row["requestedBytes"]),
                                         (0x7F0000, TAIL.start, TAIL.stop))
                    if stage == 12 and base < TAIL.stop and end > TAIL.start:
                        self.assertLessEqual(base, TAIL.start)
                        self.assertGreaterEqual(end, TAIL.stop)
                        overlap[selector] = index
        self.assertEqual(aliases, ALIASES)
        self.assertEqual(overlap, {4: 0x23, 5: 0x5A, 6: 0x59, 7: 0x99, 8: 0xCD, 10: 0x1D, 11: 0x26})
        self.assertEqual(streams.descriptor("X3", self.image, 0x5F), (0x06F90D, 0x22E10E, 0x14E0))
        self.assertEqual(streams.descriptor("X3", self.image, 0xD2), (0x06FB4C, 0x2ADA50, 0xC20))
        self.assertEqual(streams.descriptor("X3", self.image, 0x7B), (0x06F999, 0x25C547, 0x48C0))
        root = stage_jobs.PROFILES["X3"].root
        directory = stage_jobs.directory(self.image, root, streams.WORKERS["X3"].directory)
        self.assertEqual((root + 28, directory[14]), (0x06F3DF, 0x06F4F9))
        resource, chunks = stage_jobs.parse(self.image, directory[14], directory[14] + 6)
        self.assertEqual((resource, len(chunks), chunks[0]["bytes"], chunks[0]["destinationWord"]),
                         (0x7B, 1, 0x48C0, "1100"))
        # Both directory levels add their word offsets to the same SNES base.
        for (stage, selector), target in ALIASES.items():
            root = 0x088623
            slot = root + programs.word(self.image, root + 2 * stage) + 2 * selector
            self.assertEqual(root + programs.word(self.image, slot), target)
        self.assertEqual(0x08D7C9 + programs.word(self.image, 0x08D887), 0x08DB88)

    if COMPLETE:
        def test_room_path_keeps_the_stage_load_through_the_last_transfer(self):
            for checkpoint in (1, 0):
                with self.subTest(start=checkpoint):
                    p = Staging(self.image)
                    p.play(checkpoint)
                    self.assertEqual((p.pc, p.db, p.d, p.s, p.m, p.ix), (0x00998C, 6, 0, 0x013F, 8, 8))
                    self.assertEqual(p.entry, (5, 12, 0))
                    self.assertEqual(p.stores, {(5, 0x7B, 0x00B7AC): 59, (5, 0x7B, 0x00B7EB): 5})
                    self.assertEqual(p.history, "4aa6225243db0bc772ce9b6bf3dc83f524fb98da3a6c41a4f4032fddac41f60c")
                    self.assertEqual(digest(p), p.history)
                    self.assertEqual([g for g, pc, resource in p.jobs if resource == 0x5F], [p.grants - 9])
                    pad = 132 if checkpoint else 894
                    decision = pad + 58
                    boss = p.first + decision + 138
                    self.assertEqual(p.first, 215 if checkpoint else 218)
                    if not checkpoint:
                        self.assertEqual(p.observed[0], (384, 256, 0x22, 0, 0, 0, 0, 4, 16))
                        self.assertEqual(p.observed[156][:3] + p.observed[156][-1:], (354, 721, 0x20E, 14))
                        self.assertEqual(p.observed[384][:5], (485, 1119, 0x204, 0x98, 0))
                        self.assertEqual((p.observed[630][4], p.observed[636][4]), (0, 1))
                        self.assertIn((854, 0x2F, 0), p.workers)
                        self.assertIn((856, 0x19, 0x1C0), p.workers)
                    self.assertEqual([t for t, d, subtype in p.pad if subtype == 8], [p.first + pad])
                    self.assertEqual(p.observed[pad][:7], (1112, 1298, 0x204, 0x9E, 1, 0, 1))
                    self.assertEqual(p.observed[decision][:8], (1136, 1311, 0x1C, 0, 6, 9, 1, 14))
                    self.assertEqual(p.reloads, [(p.first + decision + 1, 6, 9)])
                    self.assertEqual(p.observed[decision + 138][:7], (2864, 1199, 0, 0x9E, 6, 9, 9))
                    self.assertEqual(p.starts[-1], (boss, 0x0D98, 0, 9))
                    self.assertEqual(p.workers[-1], (boss, 0x5F, 0))
                    self.assertEqual(p.finishes[-1], (boss + 7, 9, 0x14E0))
                    self.assertEqual(p.tail_owners[TAIL.start - 1], (boss, 0x5F, 0x00B7AC))
                    self.assertEqual(p.publications, [(boss + 6, 0x7F1400, 0x120, 0x7E00, p.history)])
                    self.assertEqual((p.word(0x1F1F), p.grants), (0x0D98, boss + 9))


if __name__ == "__main__":
    unittest.main()
