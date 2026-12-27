"""X1 action $22. Ordinary checkpoints, saved support and the late terrain pass.

The selected checkpoint, foreground and player slot are supplied. The player
and camera read the original directories. There are no preceding enemies,
rideable slots, map edits, preloader, interrupt clock or presentation. Use
--complete for all 43 ordinary entries, including physically present records
outside the engine's checkpoint list. The final CP3 has its own control.
"""
from copy import deepcopy
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
import annotated_routines as asm
import native_checkpoints as checkpoints
from native_probe import Probe
from test_x1_bank81_effects import foreground
from test_x1_bank82_successors import motion, select
from test_x1_player_stagger import LIMITS, P, _one


# First terrain bit 2, relative to the script $47 visit at t0.
CONTACT = ((14, 16, 22), (20, 54, 22), (20, 10, 20), (14, 10, 14),
           (20, 14, 18), (18, 82, 26), (18, 8, 14), (20, 22, 12),
           (20, 84, 18), (22, 20, 20, 20, 20), (12, 20, 16, 14),
           (22, 20, 20, 22, 22, 18), (20,))
# Set +$64=0 once after initialization. Unlisted cases land as before.
EARLY = {(1, 2): 0, (2, 2): 0, (3, 2): 0, (4, 2): 0,
         (6, 0): 2, (6, 1): 0, (6, 2): 0, (7, 0): 6, (7, 1): 8, (7, 2): 4,
         (8, 2): 0, (9, 4): 0, (10, 1): 0, (10, 3): 0,
         (11, 2): 0, (11, 3): 0, (11, 5): 0}
LONG = {(1, 1): 543, (5, 1): 527, (8, 1): 768}
FOCUSED = {(0, 0), (1, 0), (6, 1), (6, 2), (7, 2), (8, 1)}
LIMIT = 96


def _check(ok, reason):
    if not ok:
        raise ValueError(reason)


def _initialize(base, point, special=False):
    # Phase zero calls the checkpoint reader. Keep WRAM only and end the
    # probe before $81:8246. Nothing reads or writes external storage here.
    p = deepcopy(base)
    p.put(0x1F81, point)
    p.put(0x1F7F, int(special))
    p.put(0x1F9A, 16)
    p.run(0x80E60D)
    p.put(P, 1)
    p.put(P + 0x27, 16)
    select(p, P)
    p.run(0x818136, stop=(*LIMITS, 0x818167), limit=3000)
    _check(p.pc == 0x818246 and 0x80E694 in p.trace, "Missing checkpoint position or countdown")
    writes = [pc for pc in p.trace if pc in (0x8181C9, 0x8181D2)]
    _check(writes == ([0x8181C9, 0x8181D2] if special else [0x8181C9]), "Unexpected entry action")
    _check(p.word(P + 2) == (0x44 if special else 0x22), "Bad player substate")
    return p


def _timeline(seed, *, delay=None, contact=0, limit=LIMIT):
    # This is a separate test of the phase-two ABI. Start with a fresh CPU
    # and no pending calls. Do not resume any device-dependent continuation.
    p = Probe(seed.image, db=0x86)
    p._ram = deepcopy(seed._ram)
    if delay is not None:
        p.put(P + 0x64, delay)
    if contact:
        p.put(P + 0x2C, contact)
    rows = []
    for t in range(limit):
        action = _one(p, t, actors=False)
        floor = 0x8491BE in p.trace
        select(p, 0)
        p.run(0x80DDF1, stop=LIMITS, limit=10000)
        _check((p.pc, p.d, p.s) == (0x80DE28, 0, 0x1FF), "Bad camera exit")
        x, y, vx, up = motion(p, P)
        rows.append(dict(t=t, x=x, y=y, vx=vx, vy=-up,
                         action=p.byte(P + 2), sub=p.byte(P + 3), wait=p.byte(P + 0x64),
                         previous=p.byte(P + 0x5E), support=p.byte(P + 0x2B), checked=int(floor),
                         integrated=int(0x82820A in action), advanced=int(0x818A40 in action),
                         marker=p.byte(P + 15), timer=p.byte(P + 19), pose=p.byte(P + 23),
                         left=p.word(0x1E4D), top=p.word(0x1E50)))
        if not p.byte(P + 2):
            break
    return rows


def spawn_trace(image, stage, point, *, force_zero=False):
    """An ordinary physical checkpoint. Positive Y is down, in 1/256 pixel."""
    if not 0 <= stage < len(CONTACT) or not 0 <= point < len(CONTACT[stage]):
        raise ValueError("Expected an ordinary X1 checkpoint")
    seed = _initialize(foreground(image, stage), point)
    return _timeline(seed, delay=0 if force_zero else None)


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
class SpawnDelay(unittest.TestCase):
    complete = False

    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X1")

    def _verify(self, stage, point, seed, zero):
        schedule = _timeline(seed, delay=0 if zero else None)
        key = (stage, point)
        c = CONTACT[stage][point]
        if zero:
            c = EARLY.get(key, c)
        delay = 0 if zero else seed.byte(P + 0x64)
        x, y = seed.word(P + 5), seed.word(P + 8)
        self.assertEqual(c + 10, len(schedule), key)
        for t, row in enumerate(schedule):
            when = (key, zero, t)
            self.assertEqual((row["x"], row["vx"]), (256 * x, 0), when)
            target = (y + 8 * min(c, t) - int(t >= c)) % 65536
            self.assertEqual(row["y"], 256 * target, when)
            self.assertEqual(row["vy"], 2048, when)
            self.assertEqual((row["wait"], row["checked"]), (max(0, delay - t), int(t >= delay)), when)
            self.assertEqual(row["integrated"], int(0 < t <= c), when)
            self.assertEqual(row["advanced"], int(c + 2 <= t <= c + 8), when)
            self.assertEqual(row["action"], 0x22 if t < c + 9 else 0, when)
            self.assertEqual(row["sub"], 2 if t <= c else 4 if t < c + 9 else 0, when)
            if t <= c:
                self.assertEqual((row["pose"], row["timer"], row["marker"]), (188, 255, 128), when)
                self.assertFalse(row["previous"] & 4, when)
                self.assertEqual(bool(row["support"] & 4), t == c, when)
        self.assertEqual(schedule[c + 1]["previous"] & 4, 4)
        landing = schedule[c + 1:]
        self.assertEqual([r["pose"] for r in landing], [189, 189, 194, 193, 192, 191, 190, 190, 190])
        self.assertEqual([r["timer"] for r in landing], [2, 1, 1, 1, 1, 1, 1, 255, 255])
        self.assertEqual([r["marker"] for r in landing], [0] * 7 + [128, 128])
        if key in LONG:
            self.assertEqual(schedule[-1]["top"], LONG[key])
            self.assertLess(max(r["y"] // 256 - r["top"] for r in schedule), 224)

    def test_checkpoint_fall_support_and_marker_with_and_without_guard(self):
        addresses = checkpoints.directory(self.image, checkpoints.LAYOUTS["X1"])
        self.assertEqual({(s, i) for s, i, *_ in addresses},
                         {(s, i) for s, row in enumerate(CONTACT) for i in range(len(row))} | {(0, 3)})
        previous = None
        for stage, point, _, _, addr in addresses:
            if (stage, point) == (0, 3) or (not self.complete and (stage, point) not in FOCUSED):
                continue
            if stage != previous:
                previous, base = stage, foreground(self.image, stage)
            p = _initialize(base, point)
            self.assertEqual([p.word(P + 5), p.word(P + 8), p.byte(P + 0x64)],
                             [checkpoints.word(self.image, addr + i) for i in (3, 5)] +
                             [asm.read(self.image, addr + 28, 1)[0]])
            for zero in (False, True):
                with self.subTest(stage=stage, point=point, zero=zero):
                    self._verify(stage, point, p, zero)

    def test_prior_contact_is_not_masked_by_the_counter(self):
        seed = _initialize(foreground(self.image, 1), 0)
        # Substate two while the terrain call is still locked out. The
        # preceding slot may supply +$2C, which the prologue ORs with +$2B.
        seed.put(P + 3, 2)
        for mask in (0, 1, 4, 0x80, 0xFF):
            row, = _timeline(seed, contact=mask, limit=1)
            hit = bool(mask & 4)
            self.assertEqual(row["previous"], mask)
            self.assertEqual((row["sub"], row["wait"], row["integrated"], row["checked"]),
                             (4, 0, 0, 1) if hit else (2, 17, 1, 0))

    def test_final_checkpoint_selects_the_other_handler(self):
        p = _initialize(foreground(self.image, 0), 3, True)
        self.assertEqual((p.word(P + 2), p.word(P + 5), p.word(P + 8), p.byte(P + 0x64)),
                         (0x44, 8208, 895, 10))
        with self.assertRaises(ValueError):
            spawn_trace(self.image, 0, 3)


if __name__ == "__main__":
    if "--complete" in sys.argv:
        SpawnDelay.complete = True
        sys.argv.remove("--complete")
    unittest.main()
