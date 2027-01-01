"""P02. Supplement the end-of-display order check with live US X3 lists."""
from base64 import b64decode
from collections import Counter
from hashlib import sha256
import json
import os
from pathlib import Path
import sys
import unittest

from compare_movie_scene import compare, open_binary
from native_x3_catfish_scenes import FROST, SCENES, load_scene, word


CLOCK = os.environ.get("XSHARP_TEST_X3_CLOCK")
ROOT = os.environ.get("XSHARP_TEST_X3_CAPTURES")
MOVIES = os.environ.get("XSHARP_TEST_MOVIES")
TRACE = os.environ.get("XSHARP_TEST_X3_FROST_TRACE")
# Hash only the sample number and the six counted pointer prefixes from
# the CPU projection. Actor costing and later stale list bytes are unrelated.
PREFIX_DIGEST = "039cbd1fa4b7299b99cc27b10c7affe1bb1cce8f61e863d9ecf44bc64c2366ab"


def prefixes(folder):
    for part in ("continuous", "continuation", "terminal"):
        with (folder / (part + ".jsonl")).open() as source:
            for line in source:
                row = json.loads(line)
                yield row["Sample"], b64decode(row["Memory"], validate=True)


def positions(memory, recorded, frame, digest, duplicates):
    if len(memory) != 8192 or len(recorded) != 8192 or memory[0x9CB:0x9CD] != recorded[0x9CB:0x9CD]:
        raise ValueError(f"Misaligned CPU projection on {frame}")
    digest.update(frame.to_bytes(2, "little"))
    slots = {}
    for group, selector in enumerate((10, 0, 2, 4, 6, 8)):
        count = memory[0xE8 + group]
        if count > 32:
            raise ValueError(f"Oversized OBJ list on {frame}")
        start = 0x700 + group * 64
        end = start + count * 2
        digest.update(bytes([count]))
        digest.update(memory[start:end])
        active = recorded[0xE8 + group]
        if active and (active != count or memory[start:end] != recorded[start:end]):
            raise ValueError(f"Conflicting active list on {frame}")
        for offset in range(start, end, 2):
            address = word(memory, offset)
            if not 0 < address < 8192 - 18:
                raise ValueError(f"Invalid OBJ address on {frame}")
            tag = recorded[address + 18]
            if (10 if tag & 128 else tag) != selector or memory[address + 18] != tag:
                raise ValueError(f"Conflicting OBJ selector on {frame}")
            # A retired record can leave its pointer in the list. The
            # actor comparison independently requires a live owner.
            if not recorded[address]:
                continue
            if address in slots:
                duplicates.append((frame, group, address))
                slots[address] = (group, slots[address][1], offset)
            else:
                slots[address] = (group, offset, offset)
    return slots


def read_lists(scene, folder):
    digest, duplicates, held = sha256(), [], set()
    lists, entries = {}, 0
    previous = 12  # The first gameplay pass follows the pause return.
    for frame, memory in prefixes(folder):
        if frame == previous + 2 and previous in lists:
            # A discarded post finishes the same task. The held display
            # has the previous task's submissions, with no additional pack.
            before, after = scene.sample(previous), scene.sample(previous + 1)
            if before[0x9CB:0x9CD] != after[0x9CB:0x9CD]:
                raise ValueError("Skipped a gameplay task")
            for address in lists[previous]:
                if any(before[address+i] != after[address+i] for i in (0, 1, 10, 18)):
                    raise ValueError("Changed owner or selector while holding a submission")
            held.add(previous + 1)
            lists[previous + 1] = lists[previous]
        elif frame != previous + 1:
            raise ValueError("Out-of-order CPU task")
        lists[frame] = positions(memory, scene.sample(frame), frame, digest, duplicates)
        entries += sum(memory[0xE8:0xEE])
        previous = frame
    if previous != len(scene) - 1 or digest.hexdigest() != PREFIX_DIGEST:
        raise ValueError("Unexpected Frost Shield OBJ prefixes")
    return lists, held, duplicates, entries


def same_list(slots, address, peer, *, unique=True):
    current, other = slots.get(address), slots.get(peer)
    if current is None or other is None or current[0] != other[0]:
        return None
    if unique and (current[1] != current[2] or other[1] != other[2]):
        return None
    # A separate check can report a relation true for every occurrence.
    # Never select a single occurrence or resolve interleaved addresses.
    if current[2] < other[1]:
        return 1
    if other[2] < current[1]:
        return 0
    return None


def live_order(trace):
    scene = load_scene(ROOT, FROST)
    lists, held, duplicates, entries = read_lists(scene, Path(CLOCK) / FROST)
    states, pin, archive = SCENES[FROST]
    movie = Path(MOVIES) / (FROST + ".bk2")
    if sha256(movie.read_bytes()).hexdigest() != archive:
        raise ValueError("Expected the pinned Frost Shield recording")
    counts = Counter(equal=0, different=0, unavailable=0)
    resolved, repeated, trails = Counter(), Counter(), Counter()
    first = {}

    def check(frame, address, peer, native, managed):
        slots = lists.get(frame, {})
        live = same_list(slots, address, peer)
        if live is not None and native is not None and live != native:
            raise ValueError(f"Contradictory OBJ order at {frame}")
        if native is None and live is not None and managed is not None:
            native = live
            resolved["held" if frame in held else "new"] += 1
        outcome = ("unavailable" if native is None or managed is None else
                   "equal" if native == managed else "different")
        counts[outcome] += 1
        if any(0x1818 <= x < 0x1D18 and scene.sample(frame)[x+10] == 0x32 for x in (address, peer)):
            trails[outcome] += 1
        if outcome != "equal":
            first.setdefault(outcome, (frame, address, peer, native, managed))
        if native is None and managed is not None:
            relation = same_list(slots, address, peer, unique=False)
            if relation is not None:
                repeated["equal" if relation == managed else "different"] += 1

    report = compare(movie, Path(trace), None, [Path(ROOT)], order_observer=check)
    if report["comparedStates"] != states or report["sceneSha256"] != pin:
        raise ValueError("Incomplete Frost Shield trace")
    recorded = report["actorComparison"]["sameLayerOrder"]
    if sum(counts.values()) != sum(recorded[k] for k in counts):
        raise ValueError("Lost a recorded order pair")
    return dict(states=states, tasks=len(lists)-len(held), held=len(held), entries=entries,
                duplicates=duplicates, recorded=recorded, resolved=resolved, supplemented=counts,
                repeatedOccurrences=repeated, trails=trails, first=first)


class ListRestrictions(unittest.TestCase):
    def test_duplicate_and_missing_addresses_stay_unavailable(self):
        row = bytearray(8192)
        row[0xE9] = 4
        for n, slot in enumerate((0x1018, 0x1118, 0x1158, 0x1118)):
            row[slot] = 1
            row[0x740 + 2*n:0x742 + 2*n] = slot.to_bytes(2, "little")
        duplicates = []
        slots = positions(row, row, 1, sha256(), duplicates)
        self.assertEqual([(1, 1, 0x1118)], duplicates)
        self.assertEqual(1, same_list(slots, 0x1018, 0x1158))
        self.assertEqual(0, same_list(slots, 0x1158, 0x1018))
        self.assertIsNone(same_list(slots, 0x1118, 0x1158))
        self.assertIsNone(same_list(slots, 0x1018, 0x1198))
        self.assertIsNone(same_list(slots, 0x1118, 0x1158, unique=False))
        self.assertIsNone(same_list(slots, 0x1018, 0x1118))
        self.assertEqual(1, same_list(slots, 0x1018, 0x1118, unique=False))

    def test_an_active_prefix_cannot_be_replaced(self):
        cpu, recorded = bytearray(8192), bytearray(8192)
        recorded[0xE9] = 1
        with self.assertRaisesRegex(ValueError, "Conflicting active list"):
            positions(cpu, recorded, 4, sha256(), [])
        cpu[0xE9] = 33
        with self.assertRaisesRegex(ValueError, "Oversized"):
            positions(cpu, recorded, 4, sha256(), [])


@unittest.skipUnless(CLOCK and ROOT, "Requires the US X3 task projection and Frost Shield capture")
class LiveOrder(unittest.TestCase):
    def test_each_gameplay_display_has_one_live_or_held_prefix(self):
        scene = load_scene(ROOT, FROST)
        lists, held, duplicates, entries = read_lists(scene, Path(CLOCK) / FROST)
        self.assertEqual(set(range(13, 5516)), set(lists))
        self.assertEqual((5482, 21, 28907), (len(lists) - len(held), len(held), entries))
        self.assertEqual([(f, 1, 0x10D8) for f in (2760, 3508, 3819, 4573, 5294)], duplicates)
        for f in held:
            self.assertIs(lists[f-1], lists[f])
        self.assertNotIn(0x1418, lists[3137])

    @unittest.skipUnless(TRACE, "Requires the unassisted trace")
    def test_full_stage_reserves_the_actual_ice_and_dash_slots(self):
        from native_x3_frost_spark_probe import dash_slots
        from test_x3_catfish_managed_frost_freeze import active

        scene = load_scene(ROOT, FROST)
        totals = Counter()
        kinds = {"X3DashDust": 49, "X3GroundDashSpark": 11}
        with open_binary(Path(TRACE)) as stream:
            for t, line in zip(range(5516), stream, strict=True):
                row = json.loads(line)
                self.assertEqual((row["frame"], row["assisted"]), (t, False))
                ice, dash = {}, {}
                for entity in row["entities"].values():
                    name = entity["type"].split(".")[-1]
                    if name not in kinds and name != "X3FrostFragment":
                        continue
                    for slot in entity["ownedSlots"] or ():
                        self.assertNotIn(slot, ice, t)
                        self.assertNotIn(slot, dash, t)
                        if name in kinds:
                            dash[slot] = kinds[name]
                        else:
                            x, y = entity["position"]
                            ice[slot] = [(x >> 8) - (1280 << 8), (y >> 8) - (896 << 8)]
                        totals[name] += 1
                memory = scene.sample(t)
                self.assertEqual(ice, active(memory), t)
                self.assertEqual(dash, dash_slots(memory), t)
        self.assertEqual(totals, {"X3FrostFragment": 4855, "X3DashDust": 4714, "X3GroundDashSpark": 454})

    @unittest.skipUnless(MOVIES and TRACE, "Requires the original movie and unassisted trace")
    def test_single_occurrences_match_and_repeated_submissions_are_checked_separately(self):
        result = live_order(TRACE)
        observed = result["recorded"]
        self.assertEqual({"equal": 1993}, result["trails"])
        self.assertEqual((89359, 0, 36063), tuple(observed[k] for k in ("equal", "different", "unavailable")))
        self.assertEqual({"new": 35055, "held": 998}, result["resolved"])
        self.assertEqual({"equal": 125412, "different": 0, "unavailable": 10},
                         result["supplemented"], result["first"])
        self.assertEqual({"equal": 10}, result["repeatedOccurrences"])


@unittest.skipUnless(ROOT and os.environ.get("XSHARP_TEST_ROM_X3"), "Requires US X3 and Frost Shield")
class ShieldInitialization(unittest.TestCase):
    def test_the_charged_parent_is_packed_twice_on_initialization(self):
        import annotated_routines as asm
        from native_x3_catfish_scheduler import replay_tasks
        from native_x3_frost_schedule import FROST_VECTORS
        from test_x3_frost_submission_order import observe

        image, scene = asm.load_game("X3"), load_scene(ROOT, FROST)
        for frame in (2760, 3508, 3819, 4573, 5294):
            (_, cpu), = replay_tasks(image, scene, frame, frame, FROST_VECTORS, prepare=observe)
            trace = cpu.trace
            self.assertEqual(trace.memory[0x10E2], 0x16)
            self.assertIn(0x01BB21, trace)
            self.assertIn(0x01BBDB, trace)
            self.assertEqual(trace.groups[1][:2], (0x10D8, 0x10D8))
            self.assertEqual(trace.packed.count(0x10D8), 2)


if __name__ == "__main__":
    if sys.argv[1:] == ["--trace"]:
        print(json.dumps(live_order(TRACE), indent=2))
    else:
        unittest.main()
