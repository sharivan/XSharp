"""X3 USA. Follow the Intro checkpoint 2 route through $39:BDC2 and the final HUD increment."""
import hashlib
import os
import struct
import unittest

import native_x3_maoh_room as room


@unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X3"), "Requires X3 USA")
class MaohApproach(unittest.TestCase):
    def test_walk_begins_after_the_door_and_waits_for_the_stage_event(self):
        p = room.begin(room.asm.load_game("X3"))
        states, grants = [], []
        pilot, camera = hashlib.sha256(), hashlib.sha256()

        def tick():
            t = len(states)
            room.visit(p, t)
            view = room.snapshot(p, t)
            # The first tick after the host publishes a live player is the
            # second downward step. Keep these checks independent of READY.
            point = struct.pack("<ii", p.word(0x09DD) * 256 + p.byte(0x09DC),
                                p.word(0x09E0) * 256 + p.byte(0x09DF))
            if t >= 3:
                pilot.update(point)
                camera.update(struct.pack("<ii", *view.camera))
            states.append((view, p.word(0x09DA), p.word(0x09F2), p.byte(0x09EF)))

        while len(states) <= 1034:
            tick()
            for slot in (16, 32, 48):
                if p.byte(0x30 + slot):
                    job = room.run_job(p, slot, tick, ())
                    grants.append(job.admissions)
        self.assertEqual(grants, [11, 3, 9, 3, 8, 3, 5])
        self.assertEqual([v.door for v, *_ in states[486:489]], [8, 0, 0])
        self.assertEqual([s[1:] for s in states[487:494]], [
            (0x041E, 376, 1), (2 << 8, 0, 0), (0x041E, 0, 128), (0x0466, 0, 128),
            (0x0666, 376, 3), (0x0666, 376, 3), (0x0666, 376, 4)])
        self.assertEqual([s[0].pilot[:2] for s in states[645:649]],
                         [(6909, 383), (6910, 383), (6912, 383), (6912, 383)])
        self.assertEqual(states[648][1:], (0x0866, 376, 0))
        self.assertEqual(next(s.t for s, *_ in states if s.ready), 809)
        self.assertEqual(pilot.hexdigest(), "a9d727d1e49800bddc0663c4f5ee56fb6193f2d014c47044fc914e49bf1a6e5c")
        self.assertEqual(camera.hexdigest(), "fd9edcd9a018de6c4d2592f57d8daa01e3afe46476cf320040a7e3a4ec578856")


if __name__ == "__main__":
    unittest.main()
