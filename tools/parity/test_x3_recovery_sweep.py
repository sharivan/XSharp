"""Exercise recovery dispatcher branches without pricing the actors themselves."""
import os
import unittest

from test_x3_actor_sweep_work import POOLS, Probe, asm, cost, CameraTrace


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class RecoverySweepWork(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")

    def run_sweep(self, frozen=True, flags=None, slot=None, hook=None):
        p = Probe(self.image, db=0, d=0)
        for address in range(0x1F25, 0x1F2C):
            p.put(address, int(frozen))
        for address, value in (flags or {}).items():
            p.put(address, value)
        if slot:
            pool, index, header, prior = slot
            origin, stride, size = POOLS[pool]
            position = origin + stride * (index % size)
            p.put(position, header)
            p.put(position+14, prior)
        bodies = (0xDA3B, 0xDA4E, 0x048000, 0xDBEF, 0xDBF9, 0xDC4C, 0xDCA9, 0xDCB3,
                  0xDAF0, 0xDAFA, 0xDD10, 0xDD1A, 0x02D611, 0x02D636, 0x04B58A, 0xDFC6,
                  0xDD27, 0xE0C6, p.word(0xF527), p.word(0xF6CF), p.word(0xF6C8))
        hooks = dict.fromkeys(bodies, lambda cpu: None)
        if hook:
            hooks.update(hook)
        p.trace = trace = CameraTrace(p)
        p.run(0xD957, hooks=hooks, limit=5000)
        clocks = [cost(*op, pc) for op, pc in zip(trace.operations, trace[1:] + [p.pc])]
        return sum(clocks), trace.services(clocks, [(0, len(trace))], [])

    def test_each_pool_distinguishes_positive_hidden_visible_and_running_slots(self):
        base = 28292 + 8*16 - 154 - 188
        for pool in range(8):
            for header, prior, extra in ((0, 128, 0), (1, 0, 68), (1, 128, 124), (129, 0, 78)):
                with self.subTest(pool=pool, header=header, prior=prior):
                    total, row = self.run_sweep(slot=(pool, -1, header, prior))
                    if pool == 5 and header == 129:
                        extra = 212
                    if pool >= 6:
                        extra = 114 if (header & 128 or pool == 7 and header) else 0
                    self.assertEqual(base + extra, total)
                    self.assertEqual(0, row["Recovery"]["Other"])

    def test_switch_in_the_final_slot_is_still_charged(self):
        for i in (0, 15):
            def enter(cpu):
                cpu.put(0x1F28, 1)

            total, row = self.run_sweep(False, slot=(3, i, 1, 0), hook={0xDAF0: enter})
            self.assertEqual(28292 + 40 + 54, total)
            pool = row["Recovery"]["Pools"][3]
            self.assertEqual((1, 65536 - (2 << i)), (pool["Switches"], pool["Frozen"]))
            self.assertEqual(0, row["Recovery"]["Other"])

    def test_a_released_gate_resumes_its_ordinary_walker(self):
        for index, gate, target in ((0, 0x1F25, 0xDBF9), (2, 0x1F26, 0xDCB3),
                                    (3, 0x1F28, 0xDAFA), (4, 0x1F27, 0xDD1A)):
            def release(cpu):
                cpu.put(gate, 0)

            total, row = self.run_sweep(slot=(index, 0, 129, 0), hook={target: release})
            # Releasing the first gate also restores the companion walk.
            self.assertEqual(28292 + 8*16 - 154 - 188 + 78 + 54 - int(index == 0)*16, total)
            pool = row["Recovery"]["Pools"][index]
            self.assertEqual((1, 1), (pool["Switches"], pool["Frozen"]))
            self.assertEqual(0, row["Recovery"]["Other"])

    def test_ordinary_and_delayed_weapon_passes_stay_separate(self):
        self.assertNotIn("Recovery", self.run_sweep(False)[1])
        self.assertNotIn("Recovery", self.run_sweep(flags={0x1F35: 1})[1])
