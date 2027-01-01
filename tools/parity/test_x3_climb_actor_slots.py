"""P04. Suspended projectile speeds, the belt controller and the capsule debris pass."""
from collections import Counter, namedtuple
from hashlib import sha256
import os
from pathlib import Path
import unittest

import annotated_routines as asm
from compare_movie_scene import compare
from movie_scene_actors import ActorComparison, SubmissionOrder
from movie_scene_armor_x3 import include_followers
from native_x3_catfish_replay import vectors
from native_x3_catfish_scenes import CLIMB, SCENES, load_scene, word
from native_x3_catfish_scheduler import TaskProbe, replay_tasks
from test_x3_drill_live_order import ActiveLists
from test_x3_drill_submission import DebrisProbe

ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
MOVIES = os.environ.get("XSHARP_TEST_MOVIES")
TRACE = os.environ.get("XSHARP_TEST_X3_CATFISH_CLIMB_TRACE")
TREAD = "XSharp.Enemies.X3.Caterkiller+TreadRecord"


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Catfish captures")
class ClimbActorSlots(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.scene = load_scene(ROOT, CLIMB)
        cls.image = asm.load_game("X3")

    def dispatch(self, n, seed):
        p = TaskProbe(self.image, self.scene.sample(n - 1))
        pc = p.admit(self.scene.pad(n), word(self.scene.sample(n), 0x02FD))
        seed(p)
        p.run(pc, stop=(0x9C54,), limit=60000)
        return p

    def test_suspension_leaves_both_words_intact_until_the_launch(self):
        for n, slot, expected, anchor in (
                (115, 0x1318, None, 1072), (116, 0x1318, None, 1072),
                (145, 0x1318, None, 1072), (146, 0x1318, (-409, -307), 1072),
                (160, 0x1358, None, 928), (162, 0x1358, None, 928),
                (191, 0x1358, None, 928), (193, 0x1358, (-457, -228), 928)):
            with self.subTest(display=n):
                def seed(p):
                    p.put(slot + 26, 336, 2)
                    p.put(slot + 28, -752 & 65535, 2)

                p = self.dispatch(n, seed)
                self.assertEqual((anchor, 1606), (p.word(slot + 5), p.word(slot + 8)))
                self.assertEqual(tuple(v & 65535 for v in expected or (336, -752)),
                                 (p.word(slot + 26), p.word(slot + 28)))

    def test_arm_core_clear_and_buster_anchor_do_not_replace_the_speed(self):
        for n, site in ((196, 0x02D933), (214, 0x018FB2), (217, 0x01901F), (218, 0x019054)):
            with self.subTest(display=n):
                def seed(p):
                    p.put(0x10F2, 336, 2)
                    p.put(0x10F4, -752 & 65535, 2)

                p = self.dispatch(n, seed)
                self.assertIn(site, p.trace)
                self.assertEqual(2048 if n == 218 else 336, p.word(0x10F2))
                self.assertEqual(-752 & 65535, p.word(0x10F4))

    def test_the_tread_and_all_seven_capsule_debris_requests_replace_the_queue(self):
        for n, sites, slots in (
                (151, (0x07A585, 0x02F947), (0x1918,)),
                (223, (0x02D9E5,), (0x1898, 0x18B8, 0x18D8, 0x18F8, 0x1918, 0x19B8, 0x19D8))):
            def seed(p):
                for address in slots:
                    p.put(address + 18, 10)

            p = self.dispatch(n, seed)
            for site in sites:
                self.assertIn(site, p.trace)
            self.assertEqual([6] * len(slots), [p.byte(d + 18) for d in slots])
            if n == 151:
                self.assertEqual((0x27, 0x0E18), (p.byte(0x1922), p.word(0x1932)))
            else:
                self.assertEqual([0x2B] * 7, [p.byte(d + 10) for d in slots])

    def test_reflected_spark_draws_before_its_delayed_first_dispatch(self):
        for n, visible, site in ((268, True, 0x04F4B3), (269, False, 0x04F254), (270, True, 0x04F2B4)):
            p = self.dispatch(n, lambda _: None)
            self.assertIn(site, p.trace)
            self.assertEqual(visible, bool(p.byte(0x1326) & 128))
            self.assertEqual(visible, 0x1318 in self.entries(p, 4))

    def test_both_caterkiller_charges_select_queue_two_before_first_emission(self):
        def seed(p):
            for d in (0x1318, 0x1358):
                p.put(d + 18, 8)

        p = self.dispatch(294, seed)
        self.assertEqual(2, p.trace.count(0x04EDA1))
        self.assertEqual([2, 2], [p.byte(d + 18) for d in (0x1318, 0x1358)])
        self.assertEqual([0x0B48], self.entries(p, 2))
        p = self.dispatch(295, lambda _: None)
        self.assertEqual([0x1858], self.entries(p, 1))
        self.assertEqual([0x0B48, 0x1318, 0x1358], self.entries(p, 2))

    @staticmethod
    def entries(p, queue):
        index = (0, 1, 2, 4, 5, 6).index(queue)
        return [p.word(0x700 + 64 * index + 2 * i) for i in range(p.byte(0xE8 + index))]


OrderSample = namedtuple("OrderSample", "duplicates entries counts retiring_shots")


def climb(*limits):
    """Read and validate the whole trace once. Freeze each prefix before continuing."""
    last = max(limits)
    snapshots = {}
    scene = load_scene(ROOT, CLIMB)
    movie = Path(MOVIES) / (CLIMB + ".bk2")
    states, digest, archive = SCENES[CLIMB]
    if sha256(movie.read_bytes()).hexdigest() != archive:
        raise ValueError("Expected the pinned Catfish climb")
    held, issues = [], []
    outcomes, fields = Counter(), Counter()
    pauses = vectors(CLIMB)

    def admitted():
        for frame, cpu in replay_tasks(asm.load_game("X3"), scene, 1, last, pauses, prepare=DebrisProbe):
            # Only the six lists are needed beyond this yield. Keep
            # the live processor state and discard earlier opcode visits.
            cpu.trace.clear()
            if not cpu.lists:
                held.append(frame)
                continue
            yield frame, cpu

    def record(row):
        n, address = row["frame"], row["address"]
        if n:
            outcomes[row["outcome"]] += 1
        else:
            fields["initial"] += row["outcome"] == "matched"
        for key, measure in row.get("fields", {}).items():
            if measure["status"] == "different" and len(issues) < 5:
                issues.append((n, address, key, measure))
            if measure["status"] != "equal":
                continue
            if key == "pending":
                fields["pending"] += 1
            if row.get("type") == TREAD:
                fields[key] += 1
            if key == "velocity" and (address == 0x1318 and 116 <= n <= 145 or
                                       address == 0x1358 and 162 <= n <= 192 or
                                       address == 0x10D8 and 214 <= n <= 217):
                fields["retained"] += 1

    retiring_shots = []

    def observe_pair(frame, address, peer, native, managed):
        # Both Caterkiller shots submit before entering mode 4.
        if frame == 374 and (address in (0x1318, 0x1358) or peer in (0x1318, 0x1358)):
            retiring_shots.append((address, peer, native, managed))

    tasks = admitted()
    live = ActiveLists(tasks)
    live.observer = observe_pair
    audit = ActorComparison("x3", observer=record)
    previous = None

    def observe(n, row):
        nonlocal previous
        if n > last:
            return
        memory = scene.sample(n)
        # A vector inside $00:B7xx can resume the worker and still
        # complete a new pack. Use both counters to distinguish a held
        # display. ActiveLists checks the independent CPU yield number.
        counters = bytes(memory[0x9CB:0x9CD])
        audit.order = SubmissionOrder("x3") if counters == previous else live
        previous = counters
        actors = include_followers(row["entities"], row["player"])
        player = row["player"] if row["other"]["timing"].get("dispatched") is not False else None
        audit.observe(n, actors, memory, player)
        if n in limits:
            order = OrderSample(live.duplicates.copy(), live.entries, live.counts.copy(), retiring_shots.copy())
            snapshots[n] = outcomes.copy(), fields.copy(), issues.copy(), order, held.copy()

    try:
        result = compare(movie, Path(TRACE), None, [Path(ROOT)], observer=observe)
        if (result["comparedStates"], result["sceneSha256"]) != (states, digest) or next(tasks, None) is not None:
            raise ValueError("Incomplete Catfish observations")
    finally:
        tasks.close()
    return tuple(snapshots[n] for n in limits)


@unittest.skipUnless(ROOT and TRACE and MOVIES and os.environ.get("XSHARP_TEST_ROM_X3"),
                     "Requires the unassisted climb trace, recording, captures and US X3")
class ClimbLiveActors(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.before_split, cls.after_split, cls.complete = climb(236, 320, SCENES[CLIMB][0] - 1)

    def test_separate_tread_records_match_the_owner_and_script(self):
        outcomes, fields, _, _, _ = self.before_split
        self.assertEqual({"matched": 3872}, outcomes)
        for field in ("position", "routine", "command", "ownerSlot", "queue", "drawRequested",
                      "animationFrame", "animationRemaining"):
            self.assertEqual(22, fields[field], field)

    def test_both_suspended_shots_and_the_anchored_buster_keep_their_speed(self):
        _, fields, issues, _, _ = self.before_split
        self.assertEqual(65, fields["retained"])
        self.assertEqual([], issues)

    def test_the_seven_pieces_follow_the_physical_slot_order_after_the_third_hold(self):
        _, _, _, live, held = self.before_split
        self.assertEqual([155, 161, 192], held)
        self.assertEqual([], live.duplicates)
        self.assertEqual(1969, live.entries)
        self.assertEqual({"equal": 11753, "different": 0, "unavailable": 0}, live.counts)

    def test_the_earlier_copy_has_one_initialization_visit_without_a_draw(self):
        outcomes, _, issues, _, _ = self.after_split
        self.assertEqual([], issues)
        self.assertEqual({"matched": 5072}, outcomes)

    def test_both_charges_follow_the_dust_and_keep_slot_order(self):
        _, _, _, live, held = self.after_split
        self.assertEqual([155, 161, 192, 237, 239, 242, 245, 249], held)
        self.assertEqual([], live.duplicates)
        self.assertEqual({"equal": 13532, "different": 0, "unavailable": 0}, live.counts)
        self.assertEqual(2509, live.entries)

    def test_each_active_pack_and_every_slot_agree_through_the_capsule(self):
        outcomes, fields, issues, live, held = self.complete
        self.assertEqual(11, fields["initial"])
        self.assertEqual({"matched": 15440}, outcomes)
        self.assertEqual([], issues)
        self.assertEqual(2728, fields["pending"])
        self.assertEqual([155, 161, 192, 237, 239, 242, 245, 249], held)
        self.assertEqual([], live.duplicates)
        self.assertEqual(5034, live.entries)
        self.assertCountEqual([
            (0x1318, 0x09D8, 1, 1),
            (0x1358, 0x09D8, 1, 1),
            (0x1358, 0x1318, 0, 0),
        ], live.retiring_shots)
        self.assertEqual(18909, live.counts["equal"] - len(live.retiring_shots))
        self.assertEqual({"equal": 18912, "different": 0, "unavailable": 0}, live.counts)
