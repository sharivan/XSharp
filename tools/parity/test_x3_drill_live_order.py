"""P04. Compare active OBJ slots within each list before X3 consumes it."""
from hashlib import sha256
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from movie_scene_actors import ActorComparison, SubmissionOrder
from movie_scene_armor_x3 import include_followers
from native_x3_catfish_replay import vectors
from native_x3_catfish_scheduler import replay_tasks
from native_x3_catfish_scenes import SCENES, TORNADO, load_scene
from test_x3_drill_submission import DebrisProbe

MOVIES = os.environ.get("XSHARP_TEST_MOVIES")
ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
TRACE = os.environ.get("XSHARP_TEST_X3_TORNADO_TRACE")


class ActiveLists(SubmissionOrder):
    """Supply the live list indices without modifying a recorded memory image."""

    def __init__(self, tasks):
        super().__init__("x3")
        self.tasks = tasks
        self.entries = 0
        self.duplicates = []

    def begin(self, frame, memory, player):
        super().begin(frame, memory, player)
        if frame == 0:
            return
        n, cpu = next(self.tasks)
        if n != frame or len(cpu.lists) != 1:
            raise ValueError(f"Expected one list pack on {frame}")
        for group, slots in zip((0, 1, 2, 4, 5, 6), cpu.lists.pop(), strict=True):
            if len(slots) > 32:
                raise ValueError(f"Oversized OBJ queue on {frame}")
            # A held drill may dispatch twice on admission. Preserve both
            # entries and refuse to resolve a tie using a duplicate address.
            positions = self.positions[group] = {}
            for i, slot in enumerate(slots):
                if slot in positions:
                    self.duplicates.append((frame, group, slot))
                    positions[slot] = None
                else:
                    positions[slot] = i
            self.entries += len(slots)
        cpu.claims.clear()


@unittest.skipUnless(ROOT and TRACE and MOVIES and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires US X3, private Tornado Fang recording and an unassisted trace")
class DrillLiveOrder(unittest.TestCase):
    def test_transient_lists_resolve_all_tornado_pairs(self):
        scene = load_scene(ROOT, TORNADO)
        movie = Path(MOVIES) / (TORNADO + ".bk2")
        states, digest, archive = SCENES[TORNADO]
        self.assertEqual(sha256(movie.read_bytes()).hexdigest(), archive)
        tasks = replay_tasks(asm.load_game("X3"), scene, 1, states-1, vectors(TORNADO), prepare=DebrisProbe)
        audit = ActorComparison("x3")
        audit.order = ActiveLists(tasks)

        def observe(frame, row):
            actors = include_followers(row["entities"], row["player"])
            player = row["player"] if row["other"]["timing"].get("dispatched") is not False else None
            audit.observe(frame, actors, scene.sample(frame), player)

        baseline = compare(movie, Path(TRACE), None, [Path(ROOT)], observer=observe)
        self.assertIsNone(next(tasks, None))
        self.assertEqual((baseline["comparedStates"], baseline["sceneSha256"]), (states, digest))
        self.assertEqual(audit.order.entries, 7224)
        self.assertEqual(audit.order.duplicates, [(784, 1, 0x10D8), (1820, 1, 0x10D8)])
        end = baseline["actorComparison"]
        live = audit.report()
        recorded = end.pop("sameLayerOrder")
        resolved = live.pop("sameLayerOrder")
        self.assertEqual(end, live)
        self.assertEqual(resolved, {"equal": 16132, "different": 0, "unavailable": 0})
        self.assertEqual((recorded["equal"], recorded["different"], recorded["unavailable"]), (12442, 0, 3690))
