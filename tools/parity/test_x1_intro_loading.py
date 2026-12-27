"""X1 USA 1.1 Intro loading, from an interrupted stage task to the first gameplay tick."""
import hashlib
import json
import os
from pathlib import Path
import unittest

from audit_x1_arrival_decode import Job, literal_counts, queue, read_rom, word
from audit_x1_intro_music import estimate, streams

ROM = os.environ.get('XSHARP_TEST_ROM_X1_REV1')
CAPTURES = os.environ.get('XSHARP_TEST_X1_INTRO_CAPTURES')
RECEIPT = Path(__file__).resolve().parents[2] / 'docs/parity/x1-intro/frame-advance-first-bee.json'
# During forced blank the first NMI interrupts each decode after 148..170
# groups. The live gameplay estimate (267500) includes work absent here.
BLANK_BUDGET = 320000
# Full worker interval after NMI, before subtracting prior DMA work.
RESUME_BUDGET = 335000


def startup(rom):
    # $80:9E32 calls $B2EB with Y=0. The common page uses the same
    # decompressor as the stage queue, but its own DMA command list.
    key = rom[0x30000 + (word(rom, 0x3756F) & 0x7FFF)]
    descriptor = 0x376F7 + key * 5
    groups = (word(rom, descriptor) + 7) // 8
    source = (rom[descriptor + 4] & 127) * 32768 + (word(rom, descriptor + 2) & 32767)
    common = Job(key, groups, *literal_counts(rom, source, groups), ())
    pages = list(queue(rom, stage=0, group=0))
    # $80:B436 task $20 follows two relative pointers. $B479 sends
    # at most $400 bytes per wakeup. The zero terminator gets a wakeup.
    base = 0x321D5
    pos = base + word(rom, base + word(rom, base))
    chunks = []
    while size := word(rom, pos):
        chunks.extend(range(0, size, word(rom, 0x347D)))
        pos += 9
    return common, pages, chunks


def ready_script(rom):
    # $84:8F07 selects animation set $19 via $AF:A000 and script 0
    # via the first relative pointer. $84:8EEA advances by triples.
    pointer = 0x17A000 + 3 * 0x19
    base = (rom[pointer + 2] & 127) * 32768 + (word(rom, pointer) & 32767)
    start = base + word(rom, base)
    for offset in range(start, start + 3 * 32, 3):
        duration, flags, image = rom[offset:offset + 3]
        yield offset, duration, flags, image
        if flags & 128:
            return
    raise ValueError('READY did not terminate')


@unittest.skipUnless(ROM, 'Requires the local USA Rev 1 ROM')
class IntroLoadingTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.rom = read_rom(Path(ROM).read_bytes())

    def test_dispatch_and_work_queues(self):
        rom = self.rom
        # $D2=4 selects $80:9976. $D3 indexes its first three states.
        self.assertEqual(0x9976, word(rom, 0x1544 + 4))
        self.assertEqual([0x9989, 0x9A30, 0x9A6A], [word(rom, 0x197B + n) for n in (0, 2, 4)])
        for caller, target in [(0x99B7, 0x9D9E), (0x9DFB, 0xB577), (0x9DFE, 0x8100),
                               (0x9E32, 0xB2EB), (0x9E46, 0xB075), (0x9E51, 0xB41A),
                               (0x9A53, 0xD345)]:
            pc = caller - 0x8000
            self.assertEqual((0x20, target), (rom[pc], word(rom, pc + 1)), hex(caller))
        common, pages, chunks = startup(rom)
        self.assertEqual([(10, 512, 2200), (57, 188, 753), (58, 256, 879),
                          (59, 272, 1075), (31, 304, 1522)],
                         [(p.key, p.groups, p.literals) for p in [common] + pages])
        self.assertEqual((4, False), common.decode(0, BLANK_BUDGET))
        dma = 0
        for p in pages:
            # The stage task polls for completion. Count the whole decode,
            # even when an NMI interrupts the final, non-yielding tail.
            self.assertEqual(2, p.decode(dma, BLANK_BUDGET)[0])
            dma = p.transfers[-1]
        self.assertEqual([(47,), (64, 0, 10), (64, 0, 4), (64, 0, 12)], [p.transfers for p in pages])
        self.assertEqual(list(range(0, 0x3600, 0x400)), chunks)

    @unittest.skipUnless(CAPTURES, 'Requires the numbered Intro WRAM captures')
    def test_opening_task_scans_while_gameplay_is_held(self):
        scene = (Path(CAPTURES) / '0/scene.bin').read_bytes()
        self.assertEqual(json.loads(RECEIPT.read_bytes())['scene_sha256'], hashlib.sha256(scene).hexdigest().upper())
        rom = self.rom
        common, pages, chunks = startup(rom)
        self.assertEqual([2085, 658, 770, 958, 1369], [p.through_poll for p in [common] + pages])
        # $80:B2EB uses byte counts and a final high bit in the destination.
        pos = 0x30000 + (word(rom, 0x3756F) & 0x7FFF) + 1
        sizes = []
        while True:
            sizes.append(word(rom, pos))
            pos += 4
            if rom[pos-1] & 128:
                break
        self.assertEqual(([2048, 2048], 255), (sizes, rom[pos]))

        elapsed = 2  # $9DFD and $9E00
        continuations = set()
        dma = 0
        for job in [common] + pages:
            duration, tail = job.decode(dma, RESUME_BUDGET)
            elapsed += duration
            if tail:
                continuations.add(elapsed - 1)
            if job == common:
                elapsed += 1  # $9E45
                dma = sum(sizes) // 32
            else:
                elapsed += len(job.transfers)
                dma = job.transfers[-1]
        elapsed += 1 + len(chunks) + 1
        self.assertEqual(41, elapsed)
        height, step = word(rom, 0x19C8), word(rom, 0x19DD)
        upload = elapsed + height // step + 1
        # The active stage task becomes suspended. Its return precedes the
        # first READY allocation, so the initial call remains a fresh scan.
        ready = upload
        while scene[ready * 8192 + 0xD4] == 0:
            ready += 1
        self.assertEqual(19, ready - upload)
        continuations.update(range(upload + 1, ready))
        for sample in range(1, ready + 2):
            previous, current = (sample - 1) * 8192, sample * 8192
            scan = (scene[current+0xB9B] - scene[previous+0xB9B]) & 255
            self.assertEqual(int(sample not in continuations), scan, sample)
            self.assertEqual(scene[previous+0xB9C], scene[current+0xB9C], sample)

    def test_music_and_ready_source(self):
        rom = self.rom
        self.assertEqual(0x88B0, word(rom, 0x1A0B))  # $80:9A0A reads DB=$86
        self.assertEqual(0x11, rom[0x308B0])
        self.assertEqual([(64, 4673), (66, 1775), (68, 1981), (17, 1964)],
                         [(p.key, p.length) for p in streams(rom, rom[0x308B0])])
        # $80:D345 iterates the small-effect pool ($1928..$1CE8). Type
        # $0A calls $80:F473, which jumps long to $81:F091.
        self.assertEqual(0x1CE8, word(rom, 0x1A3F))
        self.assertEqual(10, rom[0x1A42])
        self.assertEqual(0xF473, word(rom, 0x73B9 + 2 * rom[0x1A42]))
        for pc, opcode, target in [(0x7473, 0x22, 0x81F091), (0xF0BC, 0x5C, 0x848F07),
                                   (0xF0CB, 0x5C, 0x828398), (0xF0CF, 0x22, 0x848EEA),
                                   (0xF0D3, 0x5C, 0x8280B4)]:
            self.assertEqual((opcode, target), (rom[pc], int.from_bytes(rom[pc + 1:pc + 4], 'little')), hex(pc))
        self.assertEqual(32, rom[0xF0B3])
        self.assertEqual(0x19, rom[0xF0B7])
        script = list(ready_script(rom))
        self.assertEqual((0x17AF76, 2, 0, 0), script[0])
        self.assertEqual((0x17AFC1, 8, 128, 12), script[-1])
        self.assertEqual([2] * 12 + [10] + [8] * 13, [row[1] for row in script])
        self.assertEqual(list(range(13)) + [13, 12] * 6 + [12], [row[3] for row in script])

    @unittest.skipUnless(CAPTURES, 'Requires the numbered Intro WRAM captures')
    def test_stage_task_through_first_gameplay_dispatch(self):
        rom = self.rom
        scene = (Path(CAPTURES) / '0/scene.bin').read_bytes()
        self.assertEqual(json.loads(RECEIPT.read_bytes())['scene_sha256'], hashlib.sha256(scene).hexdigest().upper())

        def ram(i):
            return scene[i * 8192:(i + 1) * 8192]

        self.assertEqual((0x102, 0x852C, 0x12C, 0x13F), tuple(word(ram(0), p) for p in range(0x30, 0x38, 2)))
        self.assertEqual((0, 0, 0, 0), tuple(ram(0)[p] for p in (0x1F7A, 0x1F81, 0x1F08, 0x1F09)))
        common, pages, chunks = startup(rom)
        # Nested $B577 at entry, one task yield, the common graphics
        # decoder and its caller's post-upload yield.
        returns = [0x9DFD, 0x9E00] + [0x9E34] * common.decode(0, BLANK_BUDGET)[0] + [0x9E45]
        self.assertEqual([352, 189, 19, 0], [word(ram(i), 0xFA) for i in range(2, len(returns) - 1)])
        dma = 0
        for page in pages:
            duration, _ = page.decode(dma, BLANK_BUDGET)
            for tick in range(duration + len(page.transfers)):
                m = ram(len(returns))
                count = 0 if tick < duration else page.transfers[tick - duration]
                self.assertEqual((page.key, tick < duration - 1, count), (m[0x98], m[0xF4], m[0x1F25]))
                returns.append(0x9E4B)
            dma = page.transfers[-1]
        returns += [0x9E4B] + [0x9E56] * (len(chunks) + 1)
        self.assertEqual([40, 96, 109, 142], [word(ram(i), 0xFA) for i, pc in enumerate(returns)
                                              if pc == 0x9E4B and ram(i)[0xF4]])
        for i, ret in enumerate(returns):
            self.assertEqual((ret, 0x99B9, 0x94DD, 0x8C5A),
                             tuple(word(ram(i), p) for p in range(0x138, 0x140, 2)), i)

        # $80:99E4 takes equality through $DC36 too. Clamping and the
        # checkpoint position writes occur only on the next, higher Y.
        row = 0x32780 + word(rom, 0x32780 + word(rom, 0x32780))
        spawn = (word(rom, row + 3), word(rom, row + 5))
        self.assertEqual((128, 256), spawn)
        height, step = word(rom, 0x19C8), word(rom, 0x19DD)
        self.assertEqual((256, 32), (height, step))
        camera = list(range(word(ram(0), 0x1E50) - height, word(ram(0), 0x1E50) + 1, step))
        song = len(returns) + len(camera)
        parts = streams(rom, rom[0x308B0])
        _, held = estimate(sum(p.length for p in parts), len(parts) - 1, 599, 164, 158)
        ready = song + held
        for i in range(song, ready):
            # Last held sample has already returned from APU polling.
            self.assertEqual((3, 255) if i + 1 < ready else (2, 0), (ram(i)[0x30], ram(i)[0xB9D]), i)
        delay = rom[0xF0B3]
        script = list(ready_script(rom))
        released = ready + 2 + delay + sum(t for _, t, _, _ in script[:-1])
        self.assertEqual((41, 50, 69, 233), (len(returns), song, ready, released))
        index, ticks = 0, script[0][1]
        for i in range(released + 2):
            m = ram(i)
            with self.subTest(sample=i):
                if i < song:
                    phase = (0, 1)
                elif i < ready:
                    phase = (2, 0)
                else:
                    phase = (2, 1) if i < released else (4, 0)
                self.assertEqual((4, *phase), tuple(m[0xD2:0xD5]))
                self.assertEqual(i >= len(returns), m[0x1F82])
                expected_y = camera[i - len(returns)] if len(returns) <= i < song else 256
                self.assertEqual((0, expected_y), (word(m, 0x1E4D), word(m, 0x1E50)))
                self.assertEqual((0, 0) if i < song else spawn, (word(m, 0xBAD), word(m, 0xBB0)))
                self.assertEqual(0xA0 if i < ready else 16, m[0xBCF])
                self.assertEqual(128 if i < ready else min(15, 2 + (i - ready) // 2), m[0xB3])
                self.assertEqual((i + 31) % 256, m[0xB9E])
                self.assertEqual((61, 0x6E54, 0) if i <= released else (62, 0xDF7D, 2),
                                 (m[0xB9C], word(m, 0xBA6), m[0xBA9]))
                self.assertEqual((ready <= i < released, ready < i < released), tuple(m[0x1CE8:0x1CEA]))
                self.assertEqual(i >= released, m[0x1F26])
                if not ready < i < released:
                    continue
                age = i - ready - 1
                self.assertEqual((128, 256 + 112), (word(m, 0x1CED), word(m, 0x1CF0)))
                self.assertEqual(max(0, delay - age), m[0x1CF4])
                self.assertEqual(0x81 if age > delay else 0, m[0x1CF6])
                if age > delay:
                    ticks -= 1
                    if not ticks:
                        index += 1
                        ticks = script[index][1]
                cursor, _, flags, image = script[index]
                self.assertEqual((10, flags, ticks, cursor & 65535, 25, image | 128),
                                 (m[0x1CF2], m[0x1CF7], m[0x1CFB], word(m, 0x1CFC), m[0x1CFE], m[0x1CFF]))
