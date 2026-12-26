"""Isolated USA X1 bank $80 service probes.

Use the pinned images as read-only input. A channel start is a CPU request,
not a simulated transfer. Compare control data without exporting any payload.
"""
import csv
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import C, M, N, V, X, Z, Probe


SELECT = 0x1E48
PAUSE = 0x1EC8
TRILOGY = all(os.environ.get("XSHARP_TEST_ROM_" + game) for game in ("X1", "X2", "X3"))


def ignore(cpu):
    """Substitute a service whose effects are outside this case."""


def values(cpu, addr, count):
    return tuple(cpu.byte(addr + i) for i in range(count))


def port_writes(cpu):
    return [(addr & 0xFFFF, val) for addr, val in cpu.writes
            if addr >> 16 & 127 < 64 and 0x2000 <= addr & 0xFFFF < 0x8000]


def descriptor(cpu, offset):
    at = 0x500 + offset
    return (cpu.byte(at), cpu.word(at + 1), cpu.word(at + 3),
            cpu.word(at + 5) | cpu.byte(at + 7) << 16)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for the X1 USA cases")
class X1Bank80Services(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = asm.load_game("X1")

    def probe(self, **registers):
        return Probe(self.rom, db=0x86, **registers)

    def test_89e1_all_bounded_streams_in_normal_and_zero_fill_mode(self):
        probe = self.probe()
        starts, headers, observed = set(), set(), set()
        for index in range(0x44):
            if index == 15:
                continue
            addr = 0x860000 | probe.word(0x86910B + 2 * index)
            starts.add(addr)
            for fill in (0, 0x80):
                with self.subTest(index=index, fill=fill):
                    cpu = self.probe(m=16, ix=16, a=0xAB00 | fill | index, x=0xEEEE, y=0xFFFF, p=C | V)
                    cpu.run(0x8089E1, limit=3000)
                    pos, end = addr, 0
                    while count := cpu.byte(pos):
                        self.assertLess(pos + 4 + count, addr + 256)
                        headers.add(pos)
                        self.assertEqual(values(cpu, 0x600 + end, 4),
                                         (0x80, cpu.byte(pos + 2), cpu.byte(pos + 3), 2 * count))
                        end += 4
                        for j in range(count):
                            word = 0 if fill else cpu.byte(pos + 4 + j) | cpu.byte(pos + 1) << 8
                            self.assertEqual(cpu.word(0x600 + end), word)
                            end += 2
                        pos += count + 4
                    observed.update(range(addr, pos + 1))
                    self.assertLess(end, 256)
                    self.assertEqual((cpu.x, cpu.y, cpu.a, cpu.p), (end, pos - addr, 0xAB00, M | X | V | Z))
                    self.assertEqual((cpu.d, cpu.db, cpu.word(0x10)), (0, 0x86, addr & 0xFFFF))
                    self.assertEqual([w for w in cpu.writes if w[0] == 0xA4], [(0xA4, end)])
        self.assertEqual((len(starts), len(headers)), (60, 121))
        self.assertEqual(observed, set(range(0x8691F5, 0x8698C5)))
        for index in (15, *range(0x44, 0x75)):
            self.assertEqual(probe.word(0x86910B + 2 * index), 0x98C5)

    def test_89e1_adjacent_appends_and_five_interrupt_requests(self):
        cpu = self.probe()
        cpu.run(0x80925C, stop=(0x809266,))
        self.assertEqual([v for addr, v in cpu.writes if addr == 0xA4], [16, 90])
        self.assertEqual(cpu.trace.count(0x8089E1), 2)
        cpu.db = 0x80
        cpu.run(0x808378, stop=(0x8083C5,))
        ports = port_writes(cpu)
        self.assertEqual([v for a, v in ports if a == 0x4302], [4, 12, 20, 46, 68])
        self.assertEqual([v for a, v in ports if a == 0x4305], [4, 4, 22, 18, 22])
        self.assertEqual([v for a, v in ports if a == 0x420B], [1] * 5)
        self.assertEqual(cpu.byte(0xA4), 0)

    def test_89e1_choice_wrap_and_packet_cursor_wrap_are_independent(self):
        for old, pressed, new in ((0, 0x2C, 2), (2, 0x20, 0), (1, 4, 2), (1, 0, 1)):
            cpu = self.probe()
            cpu.put(0x3C, old)
            cpu.put(0xAC, pressed)
            cpu.run(0x809271, stop=(0x8092A2,))
            self.assertEqual((cpu.byte(0x3C), cpu.byte(0xA4)), (new, 74 if pressed else 0))
            if pressed:
                self.assertEqual(cpu.word(0x10), cpu.word(0x86912B + new * 2))
                self.assertEqual(cpu.byte(0xBB0), cpu.byte(0x868875 + new))
        cpu = self.probe(a=4)
        cpu.put(0xA4, 0xF0)
        cpu.run(0x8089E1)
        self.assertEqual((cpu.byte(0xA4), cpu.word(0x6F1), cpu.word(0x6F9)), (0, 0x97C, 0x99C))
        cpu.db = 0x80
        cpu.run(0x808378, stop=(0x8083C5,))
        self.assertEqual(port_writes(cpu), [])

    @unittest.skipUnless(TRILOGY, "Set the three XSHARP_TEST_ROM paths")
    def test_89e1_counterpart_operands_and_actual_published_offsets(self):
        for game, pc, db, directory, cursor in (("X1", 0x8089E1, 0x86, 0x910B, 0xA4),
                                                ("X2", 0x008669, 6, 0x8C6F, 0xA5),
                                                ("X3", 0x008691, 6, 0x8D9A, 0xA5)):
            with self.subTest(game=game):
                image = asm.load_game(game)
                expected = bytearray(asm.read(self.rom, 0x8089E1, 100))
                expected[9:11] = directory.to_bytes(2, "little")
                expected[14:16] = (directory + 1).to_bytes(2, "little")
                expected[19] = expected[98] = cursor
                self.assertEqual(asm.read(image, pc, 100), bytes(expected))
                cpu = Probe(image, db=db, a=0x80)
                cpu.put(cursor, 2)
                cpu.run(pc, limit=3000)
                stream = db << 16 | cpu.word(db << 16 | directory)
                src, end = stream, 2
                while n := cpu.byte(src):
                    self.assertLess(src - stream + n + 4, 256)
                    self.assertEqual(values(cpu, 0x600 + end + 4, 2 * n), (0,) * (2 * n))
                    src += 4 + n
                    end += 4 + 2 * n
                self.assertEqual((cpu.byte(cursor), cpu.word(0x10)), (end, stream & 65535))
                self.assertEqual(cpu.byte(cursor ^ 1), 0)

    def test_8aea_all_sixty_four_reviewed_offsets_reach_odd_markers(self):
        starts, records, exact = set(), set(), set()
        for index in range(0, 0x80, 2):
            with self.subTest(index=index):
                cpu = self.probe(y=index, d=0x1234, p=C)
                addr = 0x860000 | cpu.word(0x8698C5 + index)
                starts.add(addr)
                cpu.run(0x808A7B)
                pos, end = addr, 0
                while not cpu.byte(pos) & 1:
                    records.add(pos)
                    size, dest = cpu.word(pos), cpu.word(pos + 2)
                    source = cpu.word(pos + 4) | cpu.byte(pos + 6) << 16
                    self.assertEqual(source & 1, 0)
                    self.assertEqual(descriptor(cpu, end), (0x80, dest, size, source))
                    self.assertLessEqual((source & 65535) + size, 65536)
                    if (source & 65535) + size == 65536:
                        exact.add(index)
                        self.assertEqual((size, source), (0x720, 0xABF8E0))
                    pos += 7
                    end += 8
                self.assertEqual((cpu.byte(0xA3), cpu.x, cpu.y), (end, end, pos - addr))
                self.assertEqual(cpu.trace.count(0x808AEA), end // 8)
                self.assertEqual((cpu.d, cpu.m, cpu.ix, cpu.p & C), (0x1234, 8, 8, 0))
        self.assertEqual((len(starts), len(records), exact), (34, 43, {0x68, 0x6A}))

    def test_8aea_bank_end_and_unaligned_overrun_including_destination_wrap(self):
        for source in (0x2000, 0x7FE0, 0xFFE0, 0xFFE1, 0xFFFE, 0xFFFF):
            for dest in (0x1234, 0xFFFA):
                with self.subTest(source=source, dest=dest):
                    cpu = self.probe(m=16, x=0xA8, y=7, a=0x20)
                    cpu.put(0x10, 0x1400, 2)
                    cpu.put(2, 0xA5A5, 2)
                    cpu.put(0x1C, 0x5A5A, 2)
                    cpu.put(0x1409, dest, 2)
                    cpu.put(0x140B, 0xAB0000 | source, 3)
                    cpu.put(0x140E, 0x7D)
                    cpu.run(0x808AEA)
                    first = min(0x20, 65536 - source)
                    tail = 0x20 - first
                    next_dest = (dest + (first + 1) // 2) & 0xFFFF
                    self.assertEqual((cpu.m, cpu.ix, cpu.x, cpu.y), (16, 8, 0xA8, 14))
                    self.assertEqual((cpu.word(0), cpu.word(0x14), cpu.word(0x18), cpu.word(0x1A)),
                                     (first, dest, source, 0x7DAB))
                    self.assertEqual((cpu.word(2), cpu.word(0x1C)), (tail, next_dest) if tail else (0xA5A5, 0x5A5A))
                    self.assertEqual(cpu.a, next_dest if tail else (source + 0x20) & 65535)
                    self.assertEqual(cpu.p & (N | Z | C), (C if tail else 0) | (Z if not cpu.a else 0)
                                     | (N if cpu.a & 0x8000 else 0))

    def test_8aea_synthetic_stream_second_descriptor_and_immediate_ports(self):
        for immediate in (False, True):
            cpu = self.probe(m=16, p=C)
            cpu.put(0x10, 0x1400, 2)
            cpu.put(0x1400, 0x20, 2)
            cpu.put(0x1402, 0x1234, 2)
            cpu.put(0x1404, 0xFFFFE1, 3)
            cpu.put(0x1407, 1)
            cpu.run(0x808B39 if immediate else 0x808A92)
            self.assertEqual((cpu.m, cpu.ix, cpu.p & C, cpu.y), (8, 8, 0, 7))
            if immediate:
                ports = port_writes(cpu)
                self.assertEqual([v for a, v in ports if a == 0x4304], [0xFF, 0])
                self.assertEqual([v for a, v in ports if a == 0x4305], [31, 1])
                self.assertEqual([v for a, v in ports if a == 0x2116], [0x34, 0x44])
                self.assertEqual([v for a, v in ports if a == 0x4303], [0xFF, 0x80])
                self.assertEqual([v for a, v in ports if a == 0x420B], [1, 1])
                self.assertEqual(cpu.byte(0xA3), 0)
            else:
                self.assertEqual(descriptor(cpu, 0), (0x80, 0x1234, 31, 0xFFFFE1))
                self.assertEqual(descriptor(cpu, 8), (0x80, 0x1244, 1, 0x008000))
                self.assertEqual(cpu.byte(0xA3), 16)
                self.assertEqual(port_writes(cpu), [])

    def test_8aea_terminal_cursor_and_immediate_guard(self):
        cpu = self.probe(y=4)
        cpu.put(0xA3, 0xF8)
        cpu.run(0x808A87)
        self.assertEqual((cpu.y, cpu.byte(0xA3), cpu.p & C), (7, 0, C))
        self.assertEqual(descriptor(cpu, 0xF8), (0x80, 0x6000, 0x140, 0xAF8000))
        cpu = self.probe(y=0x6A)
        cpu.run(0x808B19)
        self.assertEqual(cpu.trace.count(0x808AEA), 1)
        self.assertEqual([v for a, v in port_writes(cpu) if a == 0x420B], [1])
        cpu = self.probe()
        cpu.put(0xC3, 1)
        with self.assertRaisesRegex(ValueError, "Instruction limit reached"):
            cpu.run(0x808B19, limit=7)
        self.assertEqual(cpu.trace, [0x808B19] + [0x808B1C] * 6)

    @unittest.skipUnless(TRILOGY, "Set the three XSHARP_TEST_ROM paths")
    def test_8aea_split_core_is_shared_between_revisions(self):
        for game, pc, db in (("X1", 0x808AEA, 0x86), ("X2", 0x008776, 6), ("X3", 0x00879E, 6)):
            with self.subTest(game=game):
                image = asm.load_game(game)
                self.assertEqual(asm.read(image, pc, 47), asm.read(self.rom, 0x808AEA, 47))
                cpu = Probe(image, db=db, m=16, a=0x40)
                cpu.put(0x10, 0x1400, 2)
                cpu.put(0x1402, 0x4000, 2)
                cpu.put(0x1404, 0xA1FFF0, 3)
                cpu.run(pc)
                self.assertEqual((cpu.word(0), cpu.word(2), cpu.word(0x1C), cpu.p & C), (16, 48, 0x4008, C))

    def test_c262_all_board_cells_schedule_the_rectangle_before_stream_selection(self):
        board = (0x80, 1, 8, 0x80, 3, 0x80, 0x80, 4, 5, 0x80, 0x80, 7, 0x80, 6, 2, 9)
        for index, stage in enumerate(board):
            with self.subTest(index=index):
                cpu = self.probe(d=SELECT)
                for offset, val in ((3, 4), (4, index % 4), (7, index // 4), (10, 1), (22, 0x81)):
                    cpu.put(SELECT + offset, val)
                cpu.run(0x80C0C9, stop=(0x80C0F1,))
                active = 1 <= stage <= 8
                self.assertEqual((cpu.byte(SELECT + 24), cpu.byte(SELECT + 22)), (1, int(active)))
                if active:
                    self.assertEqual((cpu.byte(SELECT + 23), cpu.byte(SELECT + 25)), (stage - 1, 1))
                cpu.run(0x80C262, limit=2200)
                self.assertEqual((cpu.d, cpu.byte(0xA4), cpu.byte(SELECT + 24)), (SELECT, 240, 0))
                self.assertEqual((cpu.byte(SELECT + 22), cpu.byte(SELECT + 25)), (int(active), int(active)))
                for row in range(10):
                    header = 0x600 + row * 24
                    self.assertEqual((cpu.byte(header), cpu.word(header + 1), cpu.byte(header + 3)),
                                     (0x80, 0x92B + row * 32, 20))
                    self.assertEqual([cpu.word(header + 4 + 2 * k) for k in range(10)], [cpu.word(0x604)] * 10)
                cpu.put(0xA4, 0)
                cpu.run(0x80C262)
                self.assertEqual(cpu.byte(SELECT + 22), 0x81 if active else 0)
                self.assertEqual(cpu.byte(SELECT + 25), 2 if active else 0)
                self.assertEqual(cpu.byte(0xA4), 0)
                if active:
                    self.assertEqual(cpu.word(SELECT + 28), cpu.word(0x869C17 + 2 * (stage - 1)))

    def test_c262_all_eight_streams_row_breaks_and_repeated_end_marker(self):
        for index, cells in enumerate((67, 73, 71, 67, 63, 71, 72, 65)):
            with self.subTest(index=index):
                cpu = self.probe(d=SELECT)
                cpu.put(SELECT + 22, 1)
                cpu.put(SELECT + 23, index)
                sent, breaks = 0, 0
                row, col = 9, 11
                pos = cpu.word(0x869C17 + index * 2)
                timer = 3
                for _ in range(3 * cells + 21):
                    cpu.put(0xA4, 0)
                    cpu.run(0x80C262)
                    timer -= 1
                    before = sent
                    if timer == 0:
                        value = cpu.byte(0x860000 | pos)
                        if value == 0xFF:
                            timer = 255
                        elif value == 0xFE:
                            timer, col, row = 2, 11, row + 1
                            breaks += 1
                            pos += 1
                        else:
                            self.assertEqual((cpu.byte(0x600), cpu.word(0x601), cpu.byte(0x603), cpu.word(0x604)),
                                             (0x80, 0x800 + 32 * row + col, 2, 0x2C00 | value))
                            self.assertLess(col, 21)
                            timer, col = 3, col + 1
                            sent += 1
                            pos += 1
                    self.assertEqual(cpu.byte(0xA4), 6 * (sent - before))
                    self.assertEqual(values(cpu, SELECT + 25, 3), (timer, col, row))
                    self.assertEqual(cpu.word(SELECT + 28), pos)
                self.assertEqual((sent, breaks, timer, row), (cells, 9, 255, 18))
                for _ in range(255):
                    cpu.run(0x80C262)
                self.assertIn(0x80C2A1, cpu.trace)
                self.assertEqual((cpu.byte(SELECT + 22), cpu.byte(SELECT + 25), cpu.word(SELECT + 28)),
                                 (0x81, 255, pos))

    def test_c262_refresh_does_not_cancel_but_page_change_does(self):
        cpu = self.probe(d=SELECT)
        cpu.put(SELECT + 3, 4)
        cpu.put(SELECT + 22, 0x81)
        cpu.put(SELECT + 24, 2)
        cpu.put(SELECT + 25, 1)
        cpu.put(SELECT + 28, 0x9C27, 2)
        cpu.run(0x80C262, limit=2200)
        self.assertEqual((cpu.byte(SELECT + 22), cpu.byte(SELECT + 24), cpu.byte(SELECT + 25)), (0x81, 0, 1))
        cpu.a = 0
        cpu.run(0x80C24A, hooks={0x808BE4: ignore})
        self.assertEqual((cpu.byte(SELECT + 22), cpu.byte(SELECT + 3)), (0, 0))
        cpu.run(0x80C262)
        self.assertEqual((cpu.p & Z, cpu.word(SELECT + 28)), (Z, 0x9C27))

    def test_c590_open_chooses_stage_preload_and_does_not_wait_for_that_worker(self):
        resources = (0x1B, 0x27, 0x0D, 0x10, 0x0E, 0x44, 0x60, 0x6E, 0x0C, 0x91, 0x91, 0x94, 0x95)
        for stage, resource in enumerate(resources):
            with self.subTest(stage=stage):
                cpu = self.probe(d=PAUSE, p=C | V | Z)
                equipped = 2 * (stage % 9)
                cpu.put(0x213A, 0x77)  # Read-port fixture, no PPU state.
                cpu.put(0x1F7A, stage)
                cpu.put(0xBDB, equipped)
                cpu.put(0x1F9A, 18)
                cpu.put(0xBCF, 17)
                cpu.put(0x1F98, 0xDC)
                cpu.put(0x1F83, 0x8E)
                cpu.put(0xA2, 0x80)
                cpu.put(0xF8, 0x1234, 2)
                stages, waits, palettes = [], [], []
                hooks = {0x80B301: lambda q: stages.append(q.y), 0x808100: lambda q: waits.append(q.trace[-1]),
                         0x828011: lambda q: palettes.append((q.y, q.ix))}
                cpu.run(0x80C590, hooks=hooks, limit=4000)
                self.assertEqual((cpu.d, cpu.db, cpu.p), (PAUSE, 0x86, M | X | N | C | V))
                self.assertEqual((cpu.byte(0xB3), cpu.byte(0xA2)), (0, 0x83))
                self.assertEqual(stages, [0x48, 0x52])
                self.assertEqual(waits, [0x80C5AC, 0x80C5B4, 0x80C5BC, 0x80C5F9, 0x80C60D])
                self.assertEqual(palettes, [(0xF8, 8), (0x100 + equipped, 16)])
                self.assertEqual((cpu.byte(0x98), cpu.word(0xF8), cpu.byte(0xF4)), (resource, 0, 1))
                self.assertEqual((cpu.word(0x90), cpu.word(0x92)), (0x101, 0xB271))
                self.assertEqual((cpu.byte(0xA4), cpu.word(0x611), cpu.word(0x61E)), (32, 0x5B0B, 0x089A))
                self.assertEqual([v for a, v in port_writes(cpu) if a == 0x2100], [0x80, 0x80])
                self.assertLess(cpu.trace.index(0x80CE05), cpu.trace.index(0x80CE0A))

    def test_c590_and_c617_reverse_map_ports_and_preserve_three_independent_waits(self):
        cpu = self.probe(d=PAUSE, p=V | C)
        cpu.put(0x213A, 0xAA)
        cpu.put(0x1F7A, 7)
        cpu.put(0xBDB, 0x0E)
        cpu.put(0x1F9A, 16)
        for i in range(256):
            cpu.put(0x300 + i, i ^ 0x5A)
        cpu.run(0x80C454, stop=(0x80C484,))
        cpu.run(0x80C590, hooks={0x80B301: ignore, 0x808100: ignore, 0x828011: ignore}, limit=4000)

        def map_request(read):
            return [(0x2100, 0x80), (0x2115, 0x80), (0x4301, 0x39 if read else 0x18), (0x4304, 0x7F),
                    (0x4300, 0x81 if read else 1), (0x4302, 0), (0x4303, 0xA4), (0x4305, 0),
                    (0x4306, 0x10), (0x2116, 0), (0x2117, 0x58), (0x420B, 1)]

        self.assertEqual(port_writes(cpu)[:12], map_request(True))
        for i in range(256):
            cpu.put(0x300 + i, 0)
        cpu.put(0x400, 0xCC)
        cpu.put(0x7FC100, 0x11)
        waits, calls = [], []
        release = {0x80C633: (0xF4, 2), 0x80C651: (0x40, 3), 0x80C65C: (0x50, 4)}

        def wait(q):
            site = q.trace[-1]
            waits.append(site)
            self.assertEqual(q.d, 0)
            if site in release:
                addr, delay = release[site]
                self.assertEqual(q.byte(addr), 1)
                if waits.count(site) == delay:
                    q.put(addr, 0)

        def palette(q):
            calls.append((q.trace[-1], q.x, q.y))

        cpu.run(0x80C617, hooks={0x80B584: ignore, 0x808100: wait, 0x828011: palette, 0x828000: palette})
        self.assertEqual(port_writes(cpu), map_request(False))
        self.assertEqual(waits, [0x80C62D] + [0x80C633] * 2 + [0x80C63F] + [0x80C651] * 3 + [0x80C65C] * 4)
        self.assertEqual((cpu.word(0x42), cpu.word(0x52)), (0xB0A7, 0xB44C))
        self.assertEqual(descriptor(cpu, 0), (0x80, 0x1100, 0x2E00, 0x7F0000))
        self.assertEqual([y for _, _, y in calls], [0x6E, 0x4E, 0x1C, 0xA0])
        self.assertEqual([x for _, x, _ in calls[1:3]], [0x10, 0x20])
        self.assertEqual(values(cpu, 0x300, 256), tuple(i ^ 0x5A for i in range(256)))
        self.assertEqual(cpu.byte(0x400), 0xCC)
        self.assertEqual((cpu.d, cpu.db, cpu.p), (PAUSE, 0x86, M | X | N | C | V))

    def test_c617_already_clear_still_yields_at_each_boundary(self):
        cpu = self.probe(d=PAUSE)
        waits = []
        cpu.run(0x80C617, hooks={0x808100: lambda q: waits.append(q.trace[-1]), 0x80B584: ignore,
                                 0x80B08B: ignore, 0x80B430: ignore, 0x828000: ignore, 0x828011: ignore})
        self.assertEqual(waits, [0x80C62D, 0x80C633, 0x80C63F, 0x80C651, 0x80C65C])
        self.assertEqual([cpu.byte(a) for a in (0xF4, 0x40, 0x50)], [0, 0, 0])

    def test_c617_recorded_restore_contexts_cover_the_stage_range(self):
        data = asm.ROOT / "docs/parity/pause-menus/x1-restore-contexts.csv"
        contexts = {}
        with data.open(encoding="utf-8-sig") as stream:
            for row in csv.DictReader(stream):
                key = tuple(int(row[k]) for k in ("stage", "objectTile", "backgroundTile"))
                restored = int(row["restoredAt"])
                self.assertEqual(int(row["fadeInFirst"]), restored + 1)
                contexts.setdefault(key, []).append((int(row["repeat"]), restored))
        self.assertEqual(len(contexts), 140)
        self.assertEqual({key[0] for key in contexts}, set(range(13)))
        for samples in contexts.values():
            self.assertEqual(sorted(samples), [(1, samples[0][1]), (2, samples[0][1])])
        ticks = [s[0][1] for s in contexts.values()]
        self.assertEqual((min(ticks), max(ticks)), (24, 54))

    def test_c590_bar_cells_labels_and_ninth_slot_gate(self):
        for inventory in ((0,) * 9, (0xDC,) * 9, (0x40, 0xC1, 0x82, 0xCF, 0x54, 0x58, 0xFF, 0x60, 0x40)):
            cpu = self.probe()
            for i, packed in enumerate(inventory):
                cpu.put(0x1F88 + 2 * i, packed)
            cpu.run(0x80CA96, limit=3000)
            writes = port_writes(cpu)
            expected = []
            for i in reversed(range(9)):
                if inventory[i] & 0x40:
                    units = min(28, inventory[i] & 31)
                    expected += [0x2883 + max(0, min(4, units - 4 * j)) for j in range(7)]
                    expected += [0x2882, 0x6882]
            low = [v for a, v in writes if a == 0x2118]
            high = [v for a, v in writes if a == 0x2119]
            self.assertEqual([lo | hi << 8 for lo, hi in zip(low, high, strict=True)], expected)
            cpu.run(0x80CB2F, limit=3000)
            starts = []
            ports = {}
            for addr, val in port_writes(cpu):
                ports[addr] = val
                if addr == 0x420B:
                    starts.append((ports[0x2116] | ports[0x2117] << 8, ports[0x4305] | ports[0x4306] << 8,
                                   ports[0x4302] | ports[0x4303] << 8 | ports[0x4304] << 16))
            labels = []
            for i in reversed(range(9)):
                if inventory[i] & 0x40:
                    record = 0x860000 | cpu.word(0x86A116 + 2 * i)
                    labels.append((cpu.word(record), cpu.byte(record + 4), 0x860000 | cpu.word(record + 2)))
            self.assertEqual(starts, [(0x50A7, 16, 0x858000), (0x50C6, 18, 0x858010)] + labels)

    def test_c9ae_actor_bytes_and_live_shadows_have_different_restore_sources(self):
        source = (0xC0, 0xC1, 0xC9, 0xCA, 0xCB, 0xCC, 0xCD, 0xBA1, 0xBB6, 0xC46, 0xC66, 0xC86)
        offsets = (12, 13, 20, 21, 22, 23, 24, 25, 19, 26, 27, 28)
        original = (0x1F, 4, 3, 0x84, 5, 9, 6, 2, 0x80, 1, 0, 0x81)
        cpu = self.probe(d=PAUSE, x=0x53, y=0x77, p=V | C | Z)
        for addr, val in zip(source, original, strict=True):
            cpu.put(addr, val)
        cpu.put(0xC38, 0x81)
        cpu.run(0x80C9AE)
        self.assertEqual(tuple(cpu.byte(addr) for addr in source), (0x13, 0, 0x20, 0x81, 8, 8, 8, 0, 0, 0, 0, 0))
        self.assertEqual(port_writes(cpu), [(0x2105, 9), (0x212E, 0), (0x212F, 0),
                                            (0x2123, 0), (0x2124, 0), (0x2125, 0x20)])
        self.assertEqual((cpu.a, cpu.p, cpu.d, cpu.x, cpu.y), (0x81, M | X | V | C | N, PAUSE, 0x53, 0x77))
        self.assertEqual(tuple(cpu.byte(PAUSE + off) for off in offsets), original)
        for i, addr in enumerate((0xC6, 0xC7, 0xC8, 0xCE, 0xCF, 0xD0)):
            cpu.put(addr, 0xA0 + i)
        cpu.run(0x80CA31)
        self.assertEqual(port_writes(cpu), [(0x2123, 0xA0), (0x2124, 0xA1), (0x2125, 0xA2),
                                            (0x212E, 0xA3), (0x212F, 0xA4), (0x2105, 0xA5)])
        self.assertEqual(tuple(cpu.byte(addr) for addr in source), original)
        self.assertEqual(tuple(cpu.byte(PAUSE + off) for off in offsets), original)
        self.assertEqual((cpu.p, cpu.d, cpu.byte(0xC38), cpu.byte(0xC78)), (M | X | V | C | N, PAUSE, 0x81, 0))

    def test_c9ae_register_restore_after_hdma_records_and_before_selection(self):
        cpu = self.probe(d=PAUSE, m=16, ix=16)
        cpu.put(0xC0, 0x17)
        cpu.put(0xAA1, 0x8001, 2)
        cpu.run(0x80C482, stop=(0x80C497,))
        self.assertLess(cpu.trace.index(0x80C96E), cpu.trace.index(0x80C9AE))
        self.assertEqual((cpu.word(0xAA1), cpu.byte(0xC0)), (0, 0x13))
        cpu.run(0x80C56B, stop=(0x80C575,))
        self.assertLess(cpu.trace.index(0x80C99B), cpu.trace.index(0x80CA31))
        self.assertEqual((cpu.word(0xAA1), cpu.byte(0xC0)), (0x8001, 0x17))

    def test_cc56_all_even_capacities_and_both_refresh_bit_states(self):
        for cap in range(16, 33, 2):
            for hp in range(cap + 1):
                for flag in (0, 0x80):
                    cpu = self.probe(d=PAUSE, p=N | V | C)
                    cpu.put(0x1F9A, cap)
                    cpu.put(0xBCF, hp | flag)
                    cpu.put(0xA4, 6)
                    cpu.run(0x80CC56)
                    q = cap // 4
                    expected = [0x0882] + [0x0883 + max(0, min(4, hp - 4 * j)) for j in range(q)]
                    expected.append(0x4882 if cap % 4 == 0 else 0x0899 + max(0, hp - 4 * q))
                    self.assertEqual(values(cpu, 0x606, 4), (0x80, 0x0B, 0x5B, len(expected) * 2))
                    self.assertEqual([cpu.word(0x60A + 2 * j) for j in range(q + 2)], expected)
                    self.assertEqual((cpu.a, cpu.x, cpu.byte(0xA4)), (expected[-1], 14 + 2 * q, 14 + 2 * q))
                    self.assertEqual((cpu.p, cpu.d, cpu.byte(0xBCF)), (M | X | C | V | N, PAUSE, hp | flag))

    def test_cc56_synthetic_odd_full_pair_overruns_the_declared_packet(self):
        cpu = self.probe()
        cpu.put(0x1F9A, 17)
        cpu.put(0xBCF, 17)
        cpu.run(0x80CC56)
        self.assertEqual((cpu.byte(0x603), cpu.byte(0xA4)), (12, 18))
        self.assertEqual((cpu.word(0x60E), cpu.word(0x610)), (0x0884, 0x4882))

    def test_cc56_heal_then_debit_and_the_capped_case(self):
        for hp in (16, 17, 18):
            cpu = self.probe(d=PAUSE)
            cpu.put(PAUSE + 10, 11)
            cpu.put(PAUSE + 16, 4)
            cpu.put(PAUSE + 17, 2)
            cpu.put(0x1F84, 0x8F)
            cpu.put(0x1F9A, 18)
            cpu.put(0xBCF, hp)
            for _ in range(3):
                cpu.run(0x80C739)
                self.assertEqual((cpu.byte(0xA4), cpu.byte(0x1F84)), (0, 0x8F))
            cpu.run(0x80C739)
            prefix = 16 if hp < 18 else 0
            self.assertEqual(cpu.trace.count(0x80CC56), int(hp < 18))
            self.assertEqual((cpu.byte(0xBCF), cpu.byte(0x1F84), cpu.byte(0xA4)), (18, 0x8E, prefix + 16))
            self.assertEqual(cpu.word(0x601 + prefix), cpu.word(0x86A107))
            self.assertEqual(cpu.word(0x609 + prefix), cpu.word(0x86A107) + 32)
            self.assertEqual((cpu.word(0x604 + prefix), cpu.word(0x606 + prefix)), (0x1891, 0x5891))
            self.assertEqual((cpu.word(0x60C + prefix), cpu.word(0x60E + prefix)), (0x1898, 0x5898))

    @staticmethod
    def gauge_rows(value, capacity):
        """Expected segments after the base, with a mandatory last empty tile."""
        full, remainder = divmod(value, 8)
        result = [(64 - 16 * i, 0x80) for i in range(full)]
        if remainder:
            result.append((80 - 2 * value, 0x80))
        result.extend((64 - 2 * value - 16 * i, 0x82) for i in range((capacity - value) // 8))
        return result + [(80 - 2 * capacity, 0x82), (64 - 2 * capacity, 0x84)]

    def test_d902_clean_hp_and_idle_keep_the_same_reservation(self):
        for phase in (2, 6):
            cpu = self.probe(ix=16, a=0xABFF, x=0xFFFF, p=C | V | Z)
            cpu.put(0x1F11, phase)
            cpu.put(0xBCF, 12)
            cpu.run(0x80D7E4)
            self.assertIn(0x80D902, cpu.trace)
            self.assertEqual((cpu.pc, cpu.d, cpu.x, cpu.a, cpu.p), (0x80D90A, 0, phase, 4, M | C | V))
            self.assertEqual(cpu.writes, [(0xE4, 16), (0xE5, 4)] * (2 if phase == 2 else 1))
            self.assertEqual(cpu.word(0xE4), 0x0410)
        cpu = self.probe(ix=16, a=0xAB00, x=0xFFA0, y=0xABCD)
        cpu.run(0x80D902)
        self.assertEqual((cpu.a, cpu.x, cpu.y), (0xAB04, 0xFFA0, 0xABCD))

    def test_d902_hide_then_idle_and_optional_larger_reservation(self):
        cpu = self.probe()
        cpu.put(0x1F11, 4)
        cpu.put(0x1F12, 4)
        cpu.put(0x73D, 0x77)
        cpu.run(0x80D585, stop=(0x80D594,))
        self.assertIn(0x80D902, cpu.trace)
        self.assertIn(0x80D90B, cpu.trace)
        self.assertEqual((cpu.word(0x1F11), cpu.word(0xE4)), (0x0606, 0x0410))
        self.assertEqual([cpu.byte(addr) for addr in range(0x701, 0x73D, 4)], [0xE0] * 15)
        self.assertEqual(cpu.byte(0x73D), 0x77)
        cpu.put(0x1F0E, 0x100, 2)
        cpu.run(0x80D7E4)
        cpu.run(0x80DA24, stop=(0x80DA31,))
        self.assertEqual(cpu.word(0xE4), 0x0618)

    def test_d902_preceding_refresh_all_hp_amounts_and_mandatory_empty_tail(self):
        for capacity in range(16, 33):
            for hp in range(capacity + 1):
                cpu = self.probe(ix=16, a=0xFFFF, y=0x5643)
                cpu.put(0xBCF, hp)
                cpu.put(0x1F9A, capacity)
                cpu.run(0x80D7E4)
                rows = self.gauge_rows(hp, capacity)
                self.assertEqual((cpu.byte(0x1F11), cpu.byte(0xBCF)), (2, hp))
                self.assertEqual(values(cpu, 0x900, 4), (0xAA,) * 4)
                self.assertEqual(values(cpu, 0x700, 4), (8, 80, 0x86, 0x34))
                self.assertEqual([values(cpu, 0x700 + 4 * i, 4) for i in range(1, len(rows) + 1)],
                                 [(8, y, tile, 0x34) for y, tile in rows])
                self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p), (0x84, len(rows) * 4, 0x5643, M | N | C))
                self.assertNotIn(0x80D902, cpu.trace)
        cpu = self.probe(ix=16)
        cpu.put(0xBCF, 0xA0)
        cpu.put(0x1F9A, 16)
        cpu.run(0x80D7E4)
        self.assertEqual(cpu.byte(0xBCF), 16)
        self.assertEqual((cpu.byte(0x709), cpu.byte(0x70D)), (48, 48))

    def test_d90b_all_offsets_and_pending_integer_values_leave_the_fraction_alone(self):
        for offset in range(2, 17, 2):
            for energy in range(64):
                cpu = self.probe(ix=16, a=0xCDFF, x=0xABCD)
                addr = 0x1F86 + offset
                cpu.put(0xBDB, offset)
                cpu.put(0x1F12, 2)
                cpu.put(addr - 1, 0x73)
                cpu.put(addr, (0xC0 if offset == 2 else 0x80) | energy)
                cpu.run(0x80D90B)
                units = min(28, energy)
                rows = self.gauge_rows(units, 28)
                self.assertEqual(cpu.word(addr - 1), (0x40 | units) << 8 | 0x73)
                self.assertEqual([v for a, v in cpu.writes if a & 65535 == addr],
                                 [0x40 | units] * (2 if energy >= 28 else 1))
                self.assertEqual([values(cpu, 0x71D + 4 * i, 2) for i in range(1, len(rows) + 1)], rows)
                self.assertEqual((cpu.a, cpu.x, cpu.y, cpu.p), (0x84, len(rows) * 4, offset, M | N | C))
                cpu.run(0x80D90B)
                self.assertEqual(cpu.writes, [])
                self.assertEqual((cpu.a, cpu.y), (0x40 | units, offset))

    def test_d90b_initialization_and_zero_alias_require_different_phases(self):
        cpu = self.probe(ix=16)
        cpu.put(0x1F86, 0x8E)
        cpu.run(0x80D90B)
        self.assertEqual((cpu.byte(0x1F12), cpu.byte(0x1F86)), (6, 0x8E))
        cpu.run(0x80D90B)
        self.assertEqual(cpu.writes, [])
        cpu.put(0x1F12, 2)  # Force an inconsistent active phase with selection zero.
        cpu.run(0x80D90B)
        self.assertEqual(cpu.byte(0x1F86), 0x4E)
        cpu = self.probe(ix=16)
        cpu.put(0xBDB, 2)
        cpu.put(0x1F88, 0x4D)
        cpu.run(0x80D90B)
        self.assertEqual(values(cpu, 0x71C, 4), (24, 80, 0x20, 0x36))
        self.assertEqual([v for a, v in cpu.writes if a & 65535 == 0x1F88], [0xCD, 0x4D])
        self.assertEqual((cpu.byte(0x1F12), cpu.byte(0x73D)), (2, 0xE0))
        cpu.d, cpu.p = 0xBA8, cpu.p | X
        cpu.run(0x819A0A, stop=(0x819A3F,))
        self.assertEqual((cpu.byte(0xBDB), cpu.byte(0x1F12)), (0, 4))

    @unittest.skipUnless(TRILOGY, "Set the three XSHARP_TEST_ROM paths")
    def test_d902_and_d90b_hide_spans_and_weapon_icon_across_revisions(self):
        # Inspect low address and value of each CPU write. The X2/X3 C4
        # window is not modelled, so do not read back those destinations.
        cases = (("X1", 0x80D7E4, 0x80D90B, 0x86, 0x1F11, 0x0700, 0xBDB, 0x1F86, 0x20),
                 ("X2", 0x00D4A7, 0x00D5D1, 0x06, 0x1F22, 0x6000, 0xA0B, 0x1FB9, 0x28),
                 ("X3", 0x038FED, 0x03919F, 0x06, 0x1F22, 0x6000, 0xA0B, 0x1FBA, 0xAC))
        for game, hp, weapon, db, phase, base, selected, packed, icon in cases:
            with self.subTest(game=game):
                cpu = Probe(asm.load_game(game), db=db, ix=16)
                cpu.put(phase, 4)
                cpu.run(hp)
                self.assertEqual([a & 65535 for a, v in cpu.writes if v == 0xE0],
                                 [base + i for i in range(25 if game == "X1" else 29, 0, -4)])
                self.assertEqual(cpu.byte(phase), 6 if game == "X1" else 4)
                cpu.put(selected, 2)
                cpu.put(packed + 2, 0x5C)
                cpu.run(weapon)
                self.assertIn((base + 0x1E, icon), [(a & 65535, v) for a, v in cpu.writes])
                cpu.put(phase + 1, 4)
                cpu.run(weapon)
                start = 0x39 if game == "X1" else 0x3D
                self.assertEqual([a & 65535 for a, v in cpu.writes if v == 0xE0],
                                 [base + start - 4 * i for i in range(8)])
                self.assertEqual(cpu.byte(phase + 1), 6 if game == "X1" else 4)


if __name__ == "__main__":
    unittest.main()
