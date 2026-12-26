"""Follow X1 stage 02 and 0B pool map requests to the channel-zero register writes.

Use checkpoint entry, controlled camera deltas and separate CPU consumption of
each published map queue. No graphics, audio, movie or save state is produced.
"""
from collections import Counter
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from native_probe import M, Probe
import native_x1_flooded_pools as pools
from test_x1_stage_admission import _clear_lists, _omit, _wait, STOP


def check(condition, message):
    if not condition:
        raise ValueError(message)


class Screen:
    """Collect CPU-requested words only. No simulated DMA, raster or NMI scheduling."""

    def __init__(self):
        self.requests = []
        self.payloads = []
        self.destinations = {}
        self.batches = []

    def drain(self, cpu):
        size = cpu.word(0xA5)
        if not size:
            return
        check(size < 0x800, "Map queue overflow")
        # Feed only the published bytes and the end offset to the native consumer.
        q = Probe(cpu.image, db=0x80)
        q.put(0xA5, size, 2)
        for i in range(size):
            q.put(0x7EF000 + i, cpu.byte(0x7EF000 + i))
        q.run(0x80BA09, limit=3000)
        check((q.pc, q.word(0xA5), q.s, q.m, q.ix) == (0x80BA68, 0, 0x1FF, 8, 8),
              "Bad map consumer return")
        regs = {}
        offset = 0
        first = len(self.requests)
        for address, value in q.writes:
            port = address & 0xFFFF
            regs[port] = value
            if port != 0x420B:
                continue
            check((value, regs[0x4300], regs[0x4301]) == (1, 1, 0x18), "Expected DMA0 to VRAM")
            source = regs[0x4302] | regs[0x4303] << 8 | regs[0x4304] << 16
            count = regs[0x4305] | regs[0x4306] << 8
            target = regs[0x2116] | regs[0x2117] << 8
            mode = regs[0x2115]
            check(source == 0x7EF004 + offset and count and not count % 2 and mode in (0x80, 0x81),
                  "Unexpected map transfer parameters")
            check((mode, target, count) == (q.byte(source - 4), q.word(source - 3), q.byte(source - 1)),
                  "DMA request differs from queue")
            offset += 4 + count
            self.requests.append((mode, target, source, count))
            payload = tuple(q.word(source + i) for i in range(0, count, 2))
            self.payloads.append(payload)
            for i, word in enumerate(payload):
                address = target + (32 if mode == 0x81 else 1) * i
                check(0x5000 <= address < 0x6000, "Map request leaves BG1/BG2")
                self.destinations[address] = word, len(self.requests) - 1
        check(offset == size, "Record lengths must consume the entire queue")
        self.batches.append((size, first, len(self.requests)))
        cpu.put(0xA5, q.word(0xA5), 2)

    def wait(self, cpu):
        self.drain(cpu)
        _wait(cpu)

    def read(self, x, y, back):
        # 64x32 screen entries, split into two consecutive 32x32 VRAM pages.
        page = (0x5800 if back else 0x5000) + ((x >> 8) & 1) * 1024
        return self.destinations[page + ((y >> 3) & 31) * 32 + ((x >> 3) & 31)]

    def source(self, dest):
        word, index = self.destinations[dest]
        mode, base, address, count = self.requests[index]
        step = 32 if mode == 0x81 else 1
        delta, remainder = divmod(dest - base, step)
        check(not remainder and 0 <= delta < count // 2, "Last writer missed its reported word")
        return word, mode, address + 2 * delta


def admission(image, checkpoint, screen, stage=11, flag=0):
    # Retain both native map preloads and the real directory decoder.
    p = Probe(image, db=0x86)
    for a, value in ((0x1F7A, stage), (0x1F88, flag), (0x1F81, checkpoint), (0x1F9A, 16), (0x1F11, 6), (0x1F12, 6),
                     (0xC0, 0x17), (0xB3, 15), (0xD2, 6)):
        p.put(a, value)
    # Omit transition reset and resource staging and stop at the audio-command boundary.
    hooks = {0x808A45: _omit, 0x80B301: _omit, 0x808100: screen.wait}
    for t in range(12):
        if t >= 9:
            _clear_lists(p)
        p.run(0x809976, hooks=hooks, stop=(0x8087B0, *STOP), limit=260000)
        check(p.pc not in STOP and (p.pc == 0x8087B0) == (t == 9), "Unexpected stage-entry exit")
        if not t:
            check(all(p.trace.count(a) == 1 for a in (0x80BAD7, 0x80B584, 0x80B58D)), "Missing preload")
            check(p.trace.count(0x80B5A2) == 14, "Expected two groups of seven row waits")
        screen.drain(p)
    return p


def advance(p, dx, dy, screen):
    check(not p.word(0xA5), "Undrained previous queue")
    x, y = p.word(0x1E4D), p.word(0x1E50)
    for address, value in ((0x1E4D, x + dx), (0x1E50, y + dy), (0x1E6A, x), (0x1E6C, y)):
        p.put(address, value, 2)
    _clear_lists(p)
    # Execute only the gated upload and publication tail of foreground follow.
    # The absent parent would have saved D and status for $80:DE26.
    saved = p.d, p.p, p.db
    p.d, p.p = 0x1E48, p.p & ~M
    p.run(0x80DE15, stop=(0x80DE26, *STOP), limit=12000)
    check(p.pc == 0x80DE26 and 0x80B5E6 in p.trace and p.s == 0x1FF, "No foreground update")
    p.d, p.p, p.db = saved
    p.run(0x80DEF1, stop=STOP, limit=12000)
    fortress = p.byte(0x1F7A) == 11
    track = 0x80DFCA if fortress else 0x80DFDD
    check(p.pc == 0x80DF1D and 0x80B5F4 in p.trace and track in p.trace and p.s == 0x1FF,
          "No background update")
    bg = [x + dx, y + dy] if fortress else [(x + dx) // 2, y + dy - 256]
    check([p.word(a) for a in (0xB4, 0xB6, 0xB8, 0xBA)] == [x + dx, y + dy, *bg], "BG2 detached")
    screen.drain(p)


OFF, ON = ["17", "00", "00", "00", "00"], ["17", "15", "02", "7F", "00"]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Set XSHARP_TEST_ROM_X1 for X1 USA")
class PoolTransfers(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def preload(self, stage, cp, flag=0):
        screen = Screen()
        p = admission(self.image, cp, screen, stage=stage, flag=flag)
        self.assertEqual((p.d, p.db, p.m, p.ix, p.s), (0, 0x86, 8, 8, 0x1FF))
        base = 0x988000 if stage == 2 else 0x95A350
        self.assertEqual([p.word(a) | p.byte(a + 2) << 16 for a in (0xB95, 0xB98)], [base] * 2)
        self.assertEqual(pools._ports(p), OFF)
        self.assertEqual([size for size, _, _ in screen.batches], [320] * 7 + [640] + [320] * 7)
        self.assertEqual(screen.batches[7], (640, 56, 72))
        self.assertEqual([(mode, dest >= 0x5800) for mode, dest, _, _ in screen.requests],
                         [(128, False)] * 64 + [(128, True)] * 64)
        return p, screen

    def visible(self, p, screen, back):
        layer = pools.Layer(self.image, p.byte(0x1F7A), back, p)
        x, y = (p.word(0xB8), p.word(0xBA)) if back else (p.word(0xB4), p.word(0xB6))
        # The display test is on source rows y+1 through y+224 inclusive.
        count = 0
        for u in range(x & ~7, x + 256, 8):
            for v in range((y + 1) & ~7, y + 225, 8):
                expected, source = layer.descriptor(u, v)
                self.assertEqual(screen.read(u, v, back)[0], expected, (u, v, hex(source)))
                count += 1
        return count

    def fortress(self, cp, expected_x, expected_y):
        p, screen = self.preload(11, cp)
        initial = 1536 if cp == 3 else 2704
        self.assertEqual([p.word(a) for a in (0xB4, 0xB6, 0xB8, 0xBA)], [initial, 512] * 2)
        if cp == 4:
            self.assertEqual(pools._event_visit(p, 2832, 624)["ports"], OFF)
        # Match adjacent coordinates on either side of the activation test.
        control, dry = deepcopy(p), deepcopy(screen)
        on, off = ((1664, 656), (1664, 655)) if cp == 3 else ((2815, 624), (2816, 624))
        self.assertEqual(pools._event_visit(control, *off)["ports"], OFF)
        result = pools._event_visit(p, *on)
        self.assertEqual(result["ports"], ON)
        self.assertEqual(result["writers"], ["81:F708"] * 4 if cp == 3 else ["81:FC24"])
        for actor, target, ports in ((control, dry, OFF), (p, screen, ON)):
            # No player path or follow clamp is asserted. Drive both gates
            # through the same 4 px camera steps and final 3 px Y step.
            for y in range(512, expected_y, 4):
                advance(actor, 0 if cp == 3 else -4, min(expected_y - y, 4), target)
            self.assertEqual(pools._ports(actor), ports)
            self.assertEqual([actor.word(a) for a in (0xB4, 0xB6, 0xB8, 0xBA)], [expected_x, expected_y] * 2)
        self.assertEqual(screen.requests, dry.requests)
        self.assertEqual(screen.batches, dry.batches)
        self.assertTrue(screen.payloads == dry.payloads, "The event changed at least one map word")
        self.assertEqual([self.visible(p, screen, back) for back in (False, True)], [896, 896])
        return p, screen

    def test_cp3_vertical_wrap_writes_both_layers_even_outside_the_enable_rectangle(self):
        p, s = self.fortress(3, 1536, 719)
        self.assertEqual((len(s.requests), sum(row[3] for row in s.requests)), (328, 11808))
        self.assertEqual(Counter(m for m, *_ in s.requests), {0x80: 328})
        # At screen (32,48) word index 4 in each VRAM page
        # comes from a matching row packet, eight bytes into its payload.
        self.assertEqual(s.source(0x5004), (0x1491, 0x80, 0x7EF00C))
        self.assertEqual(s.source(0x5804), (0x34A7, 0x80, 0x7EF0AC))
        self.assertEqual(s.read(1578, 859, True)[0], 0x34AF)

        # Independent boundary case using the same decoded grids. One map
        # column before the original checkpoint forces a 1+16+1 row split.
        probe = Screen()
        p.d = 0
        p.put(0x1E8D, 1520, 2)
        p.put(0x1E90, 512, 2)
        p.run(0x80B58D, hooks={0x808100: probe.wait}, limit=40000)
        probe.drain(p)
        self.assertEqual(p.trace.count(0x80B88A), 16)
        self.assertEqual([size for size, _, _ in probe.batches], [336] * 8)
        self.assertEqual(len(probe.requests), 96)
        self.assertEqual([(dest, size) for mode, dest, _, size in probe.requests[:6]],
                         [(0x5FDE, 4), (0x5FFE, 4), (0x5BC0, 64),
                          (0x5BE0, 64), (0x5FC0, 4), (0x5FE0, 4)])
        layer = pools.Layer(self.image, 11, True)
        for y in range(512, 768, 8):
            for x in range(1520, 1808, 8):
                self.assertEqual(probe.read(x, y, True)[0], layer.descriptor(x, y)[0])

    def test_cp4_horizontal_wrap_overwrites_both_rows_with_columns_on_both_sides_of_the_gate(self):
        _, s = self.fortress(4, 2560, 655)
        self.assertEqual((len(s.requests), sum(row[3] for row in s.requests)), (336, 14112))
        self.assertEqual(Counter(m for m, *_ in s.requests), {0x80: 264, 0x81: 72})
        # The same pair of descriptors appears at screen (96,112) this time.
        self.assertEqual(s.source(0x500C), (0x1491, 0x81, 0x7EF004))
        self.assertEqual(s.source(0x580C), (0x34A7, 0x81, 0x7EF08C))
        self.assertEqual(s.read(2700, 824, True)[0], 0x34AF)

    def test_chameleon_variant_changes_bg1_requests_but_leaves_bg2_and_color_math_alone(self):
        screens = []
        for flag, descriptor in ((0, 0), (0x5C, 0x27A1)):
            p, s = self.preload(2, 0, flag)
            self.assertEqual(pools._event_visit(p, 128, 624)["ports"], OFF)
            for _ in range(48):
                advance(p, 4, 0, s)
            self.assertEqual([p.word(a) for a in (0xB4, 0xB6, 0xB8, 0xBA)], [192, 512, 96, 256])
            self.assertEqual(pools._ports(p), OFF)
            self.assertEqual((len(s.requests), sum(row[3] for row in s.requests)), (200, 9216))
            self.assertEqual([self.visible(p, s, back) for back in (False, True)], [928, 928])
            # Screen (96,192) reads different world positions on the two planes.
            self.assertEqual(s.source(0x5704), (descriptor, 0x81, 0x7EF034))
            self.assertEqual(s.source(0x5B18), (0x180B, 0x80, 0x7EF0D4))
            screens.append(s)
        dry, wet = screens
        self.assertEqual(dry.requests, wet.requests)
        changed = [dest for i, (_, dest, _, _) in enumerate(dry.requests) if dry.payloads[i] != wet.payloads[i]]
        self.assertTrue(changed and all(address < 0x5800 for address in changed))


if __name__ == "__main__":
    unittest.main()
