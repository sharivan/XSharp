"""X3 USA family wrappers with real indirect calls and return instructions."""
import os
import unittest

from native_probe import Probe
from test_x2_airborne_buster_work import cost
from test_x3_actor_sweep_work import POOLS
from test_x3_task_resume import asm
from x3_task_work import CameraTrace


@unittest.skipUnless(os.path.isfile(os.environ.get("XSHARP_TEST_ROM_X3", "")), "Requires X3 USA")
class X3ActorWrapperWork(unittest.TestCase):
    def test_records_save_position_and_dispatch_or_return(self):
        image = asm.load_game("X3")
        # Select an ordinary external call and, where present, a bare RTS.
        tables = ((0xF7A8, 0, 0x25), (0xF8A4, 0, None), (0xF8D8, 0, 0x31),
                  (0xF49B, 1, 0), (0xFA2F, 1, 0), (0xF527, 1, 0),
                  (0xF6CF, 0, 0x0A), (0xF6C8, 0, None))
        for pool, (table, call, empty) in enumerate(tables):
            for selector in (call, empty):
                if selector is None:
                    continue
                for high in (0, 128):
                    for delayed in (False, True):
                        family = selector | high
                        with self.subTest(pool=pool, family=family, delayed=delayed):
                            p = Probe(image, d=0, db=0)
                            page = POOLS[pool][0]
                            p.put(0x1F35, int(delayed))
                            p.put(page, 1)
                            p.put(page+5, 0xA1B2, 2)
                            p.put(page+8, 0xC3D4, 2)
                            p.put(page+10, family)
                            p.put(page+14, 0xA7)
                            stub, entry = p.word(table + 2*selector), 0
                            hooks = dict.fromkeys((0xDA3B, 0x048000, 0x04B58A, 0xDFC6, 0xDD27, 0xE0C6),
                                                  lambda _cpu: None)
                            seen = []
                            if selector == call:
                                entry = p.word(stub+1) | p.byte(stub+3) << 16
                                hooks[entry] = lambda q: seen.append(q.d)
                            p.trace = trace = CameraTrace(p)
                            p.run(0xD957, hooks=hooks, limit=5000)
                            clocks = [cost(*op, dest) for op, dest in zip(trace.operations, trace[1:] + [p.pc])]
                            result = trace.sweep(clocks)
                            self.assertEqual([page] if entry else [], seen)
                            self.assertEqual(0x27 if pool < 6 else 0xA7, p.byte(page+14))
                            if pool < 5:
                                expected = (0, 0) if pool == 1 else (0xA1B2, 0xC3D4)
                                self.assertEqual(expected, (p.word(page+34), p.word(page+36)))
                            work = (360, 186, 360, 360, 360, 0, 0, 0)[pool] + (104 if entry else 42)
                            self.assertEqual(work, result["Measured"])
                            row = dict(Pool=pool, Family=family, Stub=stub, Entry=entry)
                            self.assertEqual(dict(Calls=[row], Other=0), result["Wrappers"])


if __name__ == "__main__":
    unittest.main()
