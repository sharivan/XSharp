"""Count the ordinary X3 controller pass with the nested jobs removed."""
import os
import unittest
from native_probe import Probe
from x3_task_work import CameraTrace
from test_x2_airborne_buster_work import cost
from test_x3_task_resume import asm

# First record, stride and count, in the ordinary $00:D957 visit order.
POOLS = ((0x10D8, 64, 9), (0x0B48, 32, 12), (0x1318, 64, 8), (0x1518, 48, 16),
         (0x0D18, 64, 15), (0x1818, 32, 40), (0x1D18, 16, 16), (0x0AE8, 32, 3))


def measure(image, masks, delayed, change=None, *, include_cost=False):
    p = Probe(image, d=0, db=0)
    p.put(0x1F35, int(delayed))
    for (start, size, count), mask in zip(POOLS, masks, strict=True):
        for slot in range(count):
            if mask >> slot & 1:
                p.put(start + slot * size, 1)
    # Keep the real conditional branches, direct page, loop, JSR/JSL
    # and table reads. Each nested body including its RTS or RTL costs
    # zero here. Every synthetic active record chooses selector zero.
    jobs = (0xDA3B, 0x048000, 0xDBEF, 0xDC4C, 0xDCA9, 0xDAF0, 0xDD10,
            0x04B58A, 0xDFC6, 0xDD27, 0xE0C6, p.word(0xF527), p.word(0xF6CF), p.word(0xF6C8))
    hooks = dict.fromkeys(jobs, lambda _cpu: None)
    if change is not None:
        hooks[0xDD10] = change
    p.trace = CameraTrace(p)
    p.run(0xD957, hooks=hooks, limit=5000)
    clocks = [cost(*op, dest) for op, dest in zip(p.trace.operations, p.trace[1:] + [p.pc])]
    if include_cost:
        return p.trace.sweep(clocks), sum(clocks)
    if change is not None:
        return p.trace.sweep(clocks)
    if p.trace.sweep(clocks) != dict(Visits=masks, Measured=0):
        raise AssertionError("Incorrect slot mask or work outside empty bodies")
    if (p.trace.index(0xD9E7 if delayed else 0xD9A1) > p.trace.index(0xD9D5)) != delayed:
        raise AssertionError("Unexpected weapon traversal order")
    return sum(clocks)


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3ActorSweepWork(unittest.TestCase):
    def test_sparse_and_full_pools_charge_each_admitted_dispatch(self):
        image = asm.load_game("X3")
        controls = [[0] * 8, [(1 << size) - 1 for _, _, size in POOLS]]
        for index, (_, _, size) in enumerate(POOLS):
            for mask in (1, 1 << (size - 1), ((1 << size) - 1) // 3, (1 << size) - 1):
                slots = [0] * 8
                slots[index] = mask
                controls.append(slots)
        for masks in controls:
            extra = sum(m.bit_count() * amount for m, amount in
                        zip(masks, (40, 40, 40, 40, 40, 174, 114, 114)))
            for delayed in (False, True):
                with self.subTest(masks=masks, delayed=delayed):
                    self.assertEqual(28292 + extra, measure(image, masks, delayed))


    def test_enabling_a_late_pass_can_repeat_both_walks_with_new_occupants(self):
        image = asm.load_game("X3")
        masks = [1, 0, 0, 0, 1 << 14, 0, 0, 0]
        baseline = measure(image, masks, False)
        for later in ((0, 0), (1, 0), (2, 1), (0x1FF, 0xFFF)):
            def attach(cpu):
                cpu.put(0x1F35, 1)
                for (start, size, count), mask in zip(POOLS[:2], later):
                    for i in range(count):
                        cpu.put(start + i*size, mask >> i & 1)

            result, cost = measure(image, masks, False, attach, include_cost=True)
            self.assertEqual(dict(Visits=masks, Repeated=list(later), Measured=0), result)
            self.assertEqual(4908 + 40 * sum(mask.bit_count() for mask in later), cost - baseline)

    def test_incomplete_or_stopped_pass_cannot_enter_the_projection(self):
        image = asm.load_game("X3")
        masks = [0] * 8
        masks[4] = 1 << 14
        # Clearing the request between the two checks skips both passes.
        self.assertIsNone(measure(image, masks, True, lambda cpu: cpu.put(0x1F35, 0)))
        for delayed in (False, True):
            with self.subTest(delayed=delayed):
                # The stop byte can be set on the final enemy slot.
                self.assertIsNone(measure(image, masks, delayed, lambda cpu: cpu.put(0x1F27, 1)))


if __name__ == "__main__":
    unittest.main()
