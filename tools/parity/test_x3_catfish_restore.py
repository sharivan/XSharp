"""B72 and P04. Catfish capsule state ownership on the Climb recording."""
from collections import Counter
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from native_probe import Probe
from native_x3_catfish_replay import replay_tasks, vectors, TaskProbe
from native_x3_catfish_scenes import CLIMB, load_scene
from test_x3_camera_follow import REQUEST, put, words
from test_x3_capsule_restore import H, OLD, NARROW, SAVE, advance, fixture
from test_x3_catfish_camera import BIN, ROOT, pack, read


ROM = os.environ.get("XSHARP_TEST_ROM_X3")
GATES = (0x1F50, 0x1F3F, 0x1F51, 0x0060, 0x1F5F, 0x1FB2)
FIELDS = (0, 1, 2, 3, 0x0F, 0x13, 0x17, 0x35, 0x36, 0x37)


def sequence(scene, image, *, late=False):
    p = Probe(image, db=6)
    p._ram.update({0x7E0000 + i: v for i, v in enumerate(scene.sample(928))})
    put(p, SAVE, read(scene.sample(919), REQUEST))
    for t in range(929, 1315):
        prior, row = scene.sample(t - 1), scene.sample(t)
        if not p.byte(H):
            break
        for a in GATES:
            p.put(a, (row if late else prior)[a])
        # The message task can own another reference to the scene.
        p.put(0x1F4F, prior[0x1F4F])
        events = advance(p)
        yield t, p, 0x02D636 in events


PROGRAM = r"""
using XSharp.Engine.Players;

int B(bool b) => b ? 1 : 0;
foreach (int stage in new[] {5, 6, 10})
    Console.WriteLine(B(new X3ArmorCapsuleHologramControl(stage).MirrorSourceFacing));
var control = new X3ArmorCapsuleHologramControl(5);
string? line;
while ((line = Console.ReadLine()) != null)
{
    int[] a = Array.ConvertAll(line.Split(' '), int.Parse);
    var step = control.Advance(new(a[0] != 0, (a[1] & 128) != 0, (byte)a[2], a[3] != 0,
        (a[4] & 4) != 0, (a[5] & 3) != 0));
    var s = control.Snapshot;
    Console.WriteLine($"{s.Phase} {B(step.Initialize)} {B(step.Draw)} {step.AnimationFlags} {step.Image} "
        + $"{s.AnimationRemaining} {s.BlinkRemaining} {B(s.BlinkHidden)} {s.PreviousMouth} "
        + $"{B(step.RestorePlayerAndCamera)} {B(step.ReleaseSceneLock)} {B(step.Remove)}");
}
"""


def expected_phase(t):
    for stop, phase in (
        (928, "MaterializeStart"), (964, "Materialize"), (1057, "WaitForDialogue"),
        (1274, "SpeakingFirst"), (1275, "ExtensionDecision"), (1276, "DematerializeStart"),
        (1312, "Dematerialize"), (1313, "Retire"), (1314, "Removed"),
    ):
        if t <= stop:
            return phase
    raise ValueError(t)


@unittest.skipUnless(ROOT and ROM, "Requires X3 Climb and the pinned ROM")
class CatfishRestore(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = asm.load_game("X3")
        cls.scene = load_scene(ROOT, CLIMB)

    def test_full_tasks_need_the_four_camera_words_across_the_gap(self):
        scene = self.scene
        v = vectors(CLIMB)
        saved = {}

        class WithBackup(TaskProbe):
            def __init__(self, image, prior):
                super().__init__(image, prior)
                self._ram.update(saved)

        # Start at two separate task boundaries. Every task checks all low WRAM.
        (_, begin), = replay_tasks(self.image, scene, 920, 920, v)
        self.assertEqual(words(begin, SAVE), OLD)
        self.assertEqual(words(begin, REQUEST), NARROW)
        saved.update((a, begin.byte(a)) for a in range(0x7FF000, 0x7FF008))
        with self.assertRaisesRegex(AssertionError, r"sample 1313, first low-WRAM difference at \$1E66"):
            list(replay_tasks(self.image, scene, 1313, 1313, v))
        for t, p in replay_tasks(self.image, scene, 1313, 1314, v, prepare=WithBackup):
            self.assertEqual(words(p, REQUEST), OLD)
            self.assertEqual(p.byte(H), int(t == 1313))
            self.assertEqual(p.byte(0x0A7B), 0x80 if t == 1313 else 0)

    def test_continuous_actor_uses_pre_update_dialogue_signals(self):
        counts = Counter()
        for t, p, draw in sequence(self.scene, self.image):
            row = self.scene.sample(t)
            self.assertEqual([p.byte(H + i) for i in FIELDS], [row[H + i] for i in FIELDS], t)
            self.assertEqual(draw, bool(row[H + 14] & 128), t)
            self.assertEqual(words(p, REQUEST), read(row, REQUEST), t)
            self.assertEqual(p.byte(0x0A54), row[0x0A54], t)
            if t in (1313, 1314):
                self.assertEqual(p.byte(0x1F4F), row[0x1F4F])
            if t == 1313:
                self.assertEqual(p.byte(0x0A7B), 0x80)
            counts["visits"] += 1
            counts["draws"] += draw
            for pc in (0x04B967, 0x04B94A, 0x05CA0E, 0x05C9CB, 0x04D1EF):
                counts[pc] += p.trace.count(pc)
        self.assertEqual(counts, {"visits": 386, "draws": 289, 0x04B967: 19, 0x04B94A: 238,
                                  0x05CA0E: 1, 0x05C9CB: 1, 0x04D1EF: 1})
        wrong, restore, release = [], [], []
        for t, p, _ in sequence(self.scene, self.image, late=True):
            row = self.scene.sample(t)
            wrong.extend((t, i, p.byte(H + i), row[H + i]) for i in FIELDS if p.byte(H + i) != row[H + i])
            if 0x05C9E4 in p.trace:
                restore.append(t)
            if 0x05CA07 in p.trace:
                release.append(t)
        self.assertEqual(wrong[0], (1057, 3, 2, 0))
        self.assertEqual((restore, release), ([1312], [1313]))

    @unittest.skipUnless(BIN, "Requires the 999a448e .NET build")
    def test_managed_controller_phase_visibility_and_restore_signals(self):
        from managed_clock_control import run_control

        rows = [pack(*(self.scene.sample(t - 1)[a] for a in GATES)) for t in range(928, 1315)]
        lines = iter(run_control(Path(BIN).resolve(strict=True), PROGRAM, rows))
        for stage in (5, 6, 10):
            p = fixture(self.image, stage)
            self.assertEqual(int(next(lines)), (p.byte(H + 0x11) >> 6) & 1, stage)
        for t in range(928, 1315):
            phase, *values = next(lines).split()
            self.assertEqual(phase, expected_phase(t), t)
            row = self.scene.sample(t)
            active = 929 <= t <= 1313
            expected = [int(t == 928), int(bool(row[H + 14] & 128)),
                        row[H + 15] if active else 0, row[H + 0x17] & 127 if active else 0,
                        row[H + 0x13] if t != 928 else 0, row[H + 0x35], row[H + 0x36], row[H + 0x37],
                        int(t == 1313), int(t == 1314), int(t == 1314)]
            self.assertEqual(list(map(int, values)), expected, t)
        self.assertIsNone(next(lines, None))


if __name__ == "__main__":
    unittest.main()
