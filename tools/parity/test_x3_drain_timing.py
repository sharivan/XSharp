"""X3 USA. Bound the CPU work around the Toxic Seahorse drain release.

NMI is invoked at an explicit boundary. Stop before RTI. Probe records requests
to MMIO, without charging DMA cycles or advancing a beam. A separate emulator
run must supply the relationship between gameplay visits and V/H positions.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
from test_x3_water_math import SLOT, configure, enter, event_pass, positions


TM = 0x39B826
TRIGGERS = (
    0x7E2073, 0x7E2093, 0x7E20B6, 0x7E21CE, 0x7E21E0, 0x7E21F2,
    0x7E2207, 0x7E221C, 0x7E2231, 0x7E226D, 0x7E22BC, 0x7E23BA,
)
OUTPUT = (0x2100, 0x212C, 0x212D, 0x2130, 0x2131, 0x420C)
DIRECT = ((0x06212C, 0x13), (0x06212D, 0), (0x062124, 0),
          (0x062130, 0), (0x062131, 0), (0x06212E, 0))


def final_table(image):
    """Configure #49 normally, then jump to the last table build from the existing room test."""
    p = enter(image)
    configure(p)
    positions(p, 4608, 1280, 4635, 1455)
    p.put(0x09DC, 24)
    p.put(0x09DA, 0x041E, 2)
    p.put(0x0A7D, 0)
    p.put(SLOT, 0x0441, 2)
    p.put(SLOT + 4, 0x05FD, 2)
    for a in (0x1F25, 0x1F26, 0x1F27):
        p.put(a, 1)
    # Grant earlier transfers and omit additional actor or command load.
    p.put(0xC1, 0x1317, 2)
    for a in (*range(0xA1, 0xA8), 0x09CE, 0x09D0, 0x09D1, 0x09D3, 0x09D4,
              0x09D5, 0x1F63, 0x1F67, 0x1F6A, 0x1F6B):
        p.put(a, 0)
    p.put(0xC3, 0x81)
    p.put(0xB4, 15)
    event_pass(p)
    if 0x39B885 not in p.trace or p.word(SLOT + 4) != 0x05FE:
        raise AssertionError("The last pre-release build did not run")
    return p


def requests(writes):
    """Reconstruct only the observed channel-zero descriptors, in issue order."""
    state = {}
    result = []
    for addr, b in writes:
        if 0x2100 <= addr & 0xFFFF < 0x4400:
            state[addr & 0xFFFF] = b
        if addr & 0xFFFF == 0x420B:
            if b != 1:
                raise AssertionError("Unexpected channel selection")
            source = state[0x4302] | state[0x4303] << 8 | state[0x4304] << 16
            count = state[0x4305] | state[0x4306] << 8
            result.append((state[0x4300], state[0x4301], source, count))
    return tuple(result)


def nmi(p):
    """Run the copied NMI body and supply completed auto-joypad reads."""
    saved = p.a, p.x, p.y, p.d, p.db, p.s
    flags = p.p
    p.put(0x4210, 0x82)
    p.put(0x4212, 0)
    p.put(0x4218, 0x0100, 2)
    p.put(0x421A, 0, 2)
    p.run(0x7E2000, stop=(0x7E2042,), limit=6000)
    if p.pc != 0x7E2042 or saved != (p.a, p.x, p.y, p.d, p.db, p.s):
        raise AssertionError("Unbalanced NMI")
    if (p.m, p.ix) != (16, 16):
        raise AssertionError("Expected word register pulls before RTI")
    p.p = flags
    dma = requests(p.writes)
    triggers = tuple(pc for pc in p.trace if pc in TRIGGERS)
    if len(triggers) != len(dma):
        raise AssertionError("Unexpected channel-zero issue site")
    return dict(count=len(p.trace), dma=dma, triggers=triggers, moves=p.trace.count(0x7E2326),
                output=tuple((a & 65535, b) for a, b in p.writes if a & 65535 in OUTPUT))


def release(p):
    """Walk the ordinary type-2 sweep and keep every PC between increment and direct TM."""
    event_pass(p)
    first = p.trace.index(0x39B861)
    last = p.trace.index(TM)
    return dict(pcs=tuple(p.trace[first:last + 1]),
                writes=tuple((a, b) for a, b in p.writes if 0x2100 <= a & 65535 < 0x2200),
                player=tuple(p.byte(a) for a in (0x0A7B, 0x0A7D, 0x0A84, 0x0A46)),
                channels=(p.byte(0x08D1), p.byte(0xC4)))


def payload(p):
    """Small controlled DMA queues. Issue only the descriptor writes in Probe."""
    p.put(0xA3, 0x3F)
    p.put(0xA4, 16)
    for i, count in enumerate((32, 64)):
        slot = 0x500 + 8 * i
        p.put(slot, 0x80)
        p.put(slot + 1, 0x6000 + i * 0x100, 2)
        p.put(slot + 3, count, 2)
        p.put(slot + 5, 0x7E6000 + i * 0x100, 3)
    p.put(0xA5, 6)
    p.put(0x0600, 0x80)
    p.put(0x0601, 0x5000, 2)
    p.put(0x0603, 2)
    p.put(0x1F67, 1)
    p.put(0x1F73, 0x6800, 2)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the X3 USA image")
class DrainTimingTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def test_prior_nmi_released_descriptor_and_later_channel_mask(self):
        p = final_table(self.image)
        pending = [p.byte(0x952 + i) for i in range(80)]
        self.assertTrue(any(pending))
        prior = nmi(p)
        self.assertEqual((prior["count"], prior["moves"]), (396, 80))
        self.assertEqual(prior["triggers"], (0x7E2073,))
        self.assertEqual(prior["dma"], ((0, 4, 0x006000, 544),))
        self.assertEqual(prior["output"], ((0x2100, 128), (0x420C, 0), (0x2130, 2), (0x2131, 127),
                                           (0x420C, 128), (0x2100, 15), (0x212C, 23), (0x212D, 19)))
        self.assertEqual([p.byte(0x902 + i) for i in range(80)], pending)
        self.assertEqual((p.byte(0x08D1), p.byte(0xC4)), (1, 128))
        self.assertEqual((p.byte(0x09CE), p.byte(0x09D0), p.word(0xA8)), (255, 0, 256))
        final = release(p)
        self.assertEqual(final["writes"], DIRECT)
        self.assertEqual(final["channels"], (0, 128))
        self.assertFalse(any(a & 65535 in (0x420C, 0xC4) for a, _ in p.writes))
        self.assertEqual((p.word(SLOT), p.byte(0x7EFAF7), p.byte(0x1F53) & 1,
                          p.word(0xC1), p.word(0xC9)), (0, 0, 0, 0x13, 0))
        # Model an NMI before the caller has cleared $09CE.
        held = nmi(p)
        self.assertEqual((held["count"], held["moves"], held["dma"]), (85, 0, ()))
        self.assertEqual(held["output"], ((0x2100, 128), (0x2100, 15), (0x212C, 19), (0x212D, 0)))
        self.assertEqual((p.byte(0x08D1), p.byte(0xC4)), (0, 128))
        # Grant the next NMI permission to consume the zero descriptor.
        p.put(0x09CE, 0)
        fresh = nmi(p)
        self.assertEqual((fresh["count"], fresh["moves"], p.byte(0xC4)), (300, 0, 0))
        self.assertEqual(fresh["output"], ((0x2100, 128), (0x420C, 0), (0x2130, 0), (0x2131, 0),
                                           (0x420C, 0), (0x2100, 15), (0x212C, 19), (0x212D, 0)))

    def test_three_player_branches_do_not_change_the_order_of_direct_stores(self):
        p = final_table(self.image)
        nmi(p)
        prefix = (0x39B861, 0x39B863, 0x39B865, 0x39B867, 0x39B86A, 0x39B86D, 0x39B86F, 0x39B876,
                  0x04D1EF, 0x04D1F2, 0x04D1F4)
        tail = (0x39B87A, 0x39B87D, 0x39B880, 0x39B883, 0x39B81C, 0x39B81E, 0x39B821, 0x39B823, TM)
        for action, flags, middle, player in (
                (0x041E, 0xA3, (0xD1F7, 0xD1FA, 0xD1FC, 0xD1FE, 0xD200, 0xD203,
                                0xD205, 0xD208, 0xD20B, 0xD20D, 0xD210), (128, 3, 5, 0)),
                (0x041E, 0xB3, (0xD1F7, 0xD1FA, 0xD1FC, 0xD211, 0xD213, 0xD216), (0, 0xB3, 69, 1)),
                (0x041C, 0xA3, (0xD1F6,), (0, 0xA3, 5, 1))):
            q = deepcopy(p)
            q.put(0x09DA, action, 2)
            q.put(0x0A7D, flags)
            q.put(0x0A84, 5)
            q.put(0x0A46, 1)
            result = release(q)
            self.assertEqual(result["pcs"], prefix + tuple(0x040000 + v for v in middle) + tail)
            self.assertEqual(result["player"], player)
            self.assertEqual(result["writes"], DIRECT)
            self.assertEqual(result["channels"], (0, 128))
            self.assertEqual([q.byte(i) for i in range(0x1F25, 0x1F28)], [0, 0, 0])
            self.assertEqual(q.word(0x09DA), action)
            self.assertEqual(q.word(SLOT + 4), 0x05FF)
            i = q.trace.index(TM)
            self.assertEqual(q.trace[i:i + 10], list(range(TM, 0x39B844, 3)))
            self.assertNotIn(0x39B89F, q.trace)
        # The previous iteration rebuilds the table without touching these ports.
        control = deepcopy(p)
        control.put(SLOT + 4, 0x05FD, 2)
        event_pass(control)
        self.assertIn(0x39B89F, control.trace)
        self.assertNotIn(0x39B876, control.trace)
        self.assertFalse(any(0x2100 <= a & 65535 < 0x2200 for a, _ in control.writes))

    def test_nmi_variants_short_circuit_transfers_and_preserve_selected_masks(self):
        p = final_table(self.image)
        for inhibited in (0x09CE, 0x09D0):
            q = deepcopy(p)
            q.put(inhibited, 0x80)
            q.put(0xA1, 1)
            row = nmi(q)
            self.assertEqual((row["count"], row["moves"], row["dma"]), (85, 0, ()))
            self.assertEqual(row["output"], ((0x2100, 128), (0x2100, 15), (0x212C, 23), (0x212D, 19)))
            self.assertNotIn(0x7E2043, q.trace)
            self.assertNotIn(0x7E2409, q.trace)
            self.assertIn(0x7E25DC, q.trace)
            self.assertEqual((q.byte(0x09CE), q.byte(0x09D0), q.byte(0xA1)), (255, 0, 1))
        q = deepcopy(p)
        q.put(0x09D1, 2)
        self.assertEqual(nmi(q)["count"], 393)
        self.assertIn(0x7E2332, q.trace)
        self.assertNotIn(0x7E2300, q.trace)
        for disp, force in ((4, 0), (0, 1), (2, 1)):
            q = deepcopy(p)
            q.put(0x09D1, disp)
            q.put(0x09D5, force)
            row = nmi(q)
            self.assertEqual(row["moves"], 0)
            self.assertIn(0x7E233F, q.trace)
            self.assertNotIn(0x7E2303, q.trace)
            self.assertNotIn(0x7E2316, q.trace)
            self.assertEqual(0x7E22EC in q.trace, not force)
            self.assertEqual(row["output"], ((0x2100, 128), (0x420C, 0), (0x2130, 2), (0x2131, 127),
                                             (0x2100, 15), (0x212C, 4)))
            self.assertEqual((q.byte(0xC4), q.byte(0x09D2)), (128, 128))

    def test_equal_instruction_counts_can_request_different_dma_lengths(self):
        p = final_table(self.image)
        for a1, a2, site, source, length in (
                (1, 0, 0x7E2093, 0x0300, 512), (1, 1, 0x7E2093, 0x0300, 512),
                (0, 1, 0x7E20B6, 0x0420, 96)):
            q = deepcopy(p)
            q.put(0xA1, a1)
            q.put(0xA2, a2)
            row = nmi(q)
            self.assertEqual((row["count"], row["moves"]), (407, 80))
            self.assertEqual(row["triggers"], (0x7E2073, site))
            self.assertEqual(row["dma"], ((0, 4, 0x006000, 544), (0, 0x22, source, length)))
            self.assertEqual(q.word(0xA1), 0)
        q = deepcopy(p)
        q.put(0x1F6B, 1)
        row = nmi(q)
        self.assertEqual((row["count"], row["dma"]), (398, ((0, 4, 0x7FC040, 544),)))
        q = deepcopy(p)
        payload(q)
        row = nmi(q)
        self.assertEqual((row["count"], row["moves"]), (549, 80))
        self.assertEqual(row["triggers"], (0x7E2073, *TRIGGERS[3:9], 0x7E226D, 0x7E226D, 0x7E22BC, 0x7E23BA))
        fills = tuple((9, 0x18, 0x7E2622, size) for size in (4096, 4096, 4096, 1024, 768, 768))
        self.assertEqual(row["dma"], ((0, 4, 0x006000, 544), *fills, (1, 0x18, 0x7E6000, 32),
                                     (1, 0x18, 0x7E6100, 64), (1, 0x18, 0x0604, 2), (1, 0x18, 0x6300, 2304)))
        self.assertEqual([q.byte(i) for i in (0xA3, 0xA4, 0xA5, 0x1F67)], [0, 0, 0, 0])

    def test_held_projectile_and_controlled_contact_queue_before_release(self):
        p = final_table(self.image)
        for address, value in ((0x09F8, 0xB404), (0x09FA, 4635), (0x09FC, 1455), (0x09DA, 0x041E)):
            p.put(address, value, 2)
        p.put(0x09FF, 10)
        # Insert one already submitted horizontal shot in a separate control.
        # It is not claimed as an actual inhabitant of the post-boss room.
        p.d = 0x1318
        for offset, value in ((0, 1), (0x0A, 0x0E), (0x0B, 2), (0x11, 0x66), (0x16, 0x28)):
            p.put(p.d + offset, value)
        p.put(p.d + 5, 4632, 2)
        p.put(p.d + 8, 1455, 2)
        p.run(0x04FB24)
        p.run(0x02D636)
        p.d = 0
        self.assertEqual(p.byte(0x1326), 0x81)

        for held, overlap, ready, count in ((True, True, False, 396), (False, False, False, 396),
                                             (False, True, False, 399), (False, True, True, 412)):
            q = deepcopy(p)
            q.put(0x1F26, int(held))
            if not overlap:
                q.put(0x1320, 1500, 2)
            # The ordinary branch is a control with the hold removed. The
            # next call is NMI directly, without any intervening player logic.
            q.run(0x00DC7B if held else 0x00DC59)
            q.d = 0
            contact = not held and overlap
            self.assertEqual(q.word(0x131D), 4632 if held else 4635)
            self.assertEqual(0x04CC5C in q.trace, not held)
            self.assertEqual(0x04CD6A in q.trace, contact)
            self.assertEqual((q.byte(0x09FF), q.byte(0x0A7B), q.byte(0x09D3)),
                             (0x86, 0x8E, 2) if contact else (10, 0, 0))
            self.assertFalse(any(q.byte(i) for i in range(0xA1, 0xA8)))
            q.put(0x2142, q.byte(0x7EFFFE) ^ int(not ready))
            result = nmi(q)
            self.assertEqual(result["count"], count)
            self.assertEqual(result["dma"], ((0, 4, 0x006000, 544),))
            self.assertEqual(q.byte(0x09D4), 2 if ready and contact else 0)
            # With no intervening player logic, the helper still sees $1E.
            self.assertEqual(release(q)["player"][0], 0x80)

    def test_full_palette_and_three_object_uploads_against_idle_queues(self):
        p = final_table(self.image)
        idle = nmi(deepcopy(p))
        p.put(0xA1, 1)
        p.put(0xA4, 24)
        for j, size in enumerate((512, 512, 32)):
            slot = 0x500 + 8 * j
            p.put(slot, 0x80)
            p.put(slot + 1, 0x6000 + 0x100 * j, 2)
            p.put(slot + 3, size, 2)
            p.put(slot + 5, 0x7E6000 + 0x200 * j, 3)
        pending = nmi(p)
        self.assertEqual((idle["count"], pending["count"]), (396, 474))
        self.assertEqual(pending["triggers"], (0x7E2073, 0x7E2093, 0x7E226D, 0x7E226D, 0x7E226D))
        self.assertEqual([d[-1] for d in pending["dma"]], [544, 512, 512, 512, 32])
        self.assertEqual(sum(d[-1] for d in pending["dma"]), 2112)
        self.assertEqual(pending["output"], idle["output"])

if __name__ == "__main__":
    unittest.main()
