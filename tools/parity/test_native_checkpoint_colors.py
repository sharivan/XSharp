"""B89. Compare the stage-wide copy and the checkpoint selector together.

Check the physical selectors against the approved local images and the
package bindings for those stage and inventory pairs. Skip the independent
resource jobs between the three CPU windows. No graphics generation,
interrupt emulation, palette values or on-screen claims.
"""
from collections import Counter
from io import BytesIO
import json
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
import native_stage_palettes as stage
from annotated_routines import load_game


COPIES = {
    "X1": (0x809DEF, 0x809DFB, 0x828011),
    "X2": (0x009E66, 0x009E72, 0x018011),
    "X3": (0x00A260, 0x00A272, 0x01805B),
}


def palette(p):
    return tuple(stage._rgba(p.word(0x300+2*i), i) for i in range(128))


def differences(a, b):
    return tuple(sum(a[i] != b[i] for i in range(r*16+1, r*16+16)) for r in range(8))


def inputs(game, level, selectors):
    """Only one binding per selector. The full cross-check is in native_stage_palettes."""
    path = stage.placements.LEVELS / game / f"{level:02d}.xlevel"
    if not path.is_file():
        return {}
    result = {}
    with ZipFile(path) as archive:
        context = json.loads(archive.read("level.json"))
        if (context["game"], context["stageId"], context["sourceSha1"].lower()) != (
                game, level, stage.asm.REVISIONS[game]):
            raise ValueError("Wrong level source")
        for state in json.loads(archive.read("resources/index.json")):
            key = state["palette"]
            if key in selectors and key not in result:
                if state["path"] is None:
                    result[key] = stage._bindings(archive, game, level)
                else:
                    with ZipFile(BytesIO(archive.read(state["path"]))) as snapshot:
                        result[key] = stage._bindings(snapshot, game, level)
    return result


def initialize(image, game, level, point, extra):
    spec = stage.GAMES[game]
    p = stage.Reader(image, spec, level, extra)
    p.put(spec.stage+7, point)
    p.run(spec.checkpoint, stop=(spec.resume,))
    start, stop, call = COPIES[game]
    p.run(start, stop=(stop,), limit=4200)
    stores = [a & 65535 for a, _ in p.writes if 0x300 <= a & 65535 < 0x400]
    if p.pc != stop or call not in p.trace or stores != list(range(0x300, 0x400)):
        raise ValueError(f"Unexpected base writer for {game} {level:02X}/{point}")
    return p


def restart(image, game, level, point, extra):
    p = initialize(image, game, level, point, extra)
    spec = p.spec
    selector = p.byte(spec.selector)
    req = stage.resolve(image, spec, level, selector, extra)
    p.check(spec.call, selector, req, (spec.call+3,))
    return p


def measure(image, game):
    directory = stage.checkpoints.directory(image, stage.checkpoints.LAYOUTS[game])
    by_stage = {}
    for level, point, _, _, address in directory:
        by_stage.setdefault(level, []).append((point, stage.asm.read(image, address+2, 1)[0]))
    results = []
    for level, cases in by_stage.items():
        rows = inputs(game, level, {selector for _, selector in cases})
        for point, selector in cases:
            for extra in stage._extras(game, level):
                p = restart(image, game, level, point, extra)
                key = (level, point, selector, extra)
                if p.byte(p.spec.selector) != selector:
                    raise ValueError(f"Wrong {game} selector {key}")
                if selector not in rows:
                    results.append((*key, None))
                    continue
                expected = rows[selector][extra]
                delta = differences(palette(p), expected)
                if any(delta):
                    written = rows_written(p)
                    if any(delta[row] for row in written):
                        raise ValueError(f"Difference in a written row in {game} at {key}")
                    # Counterfactual control matching the cumulative package construction.
                    q = initialize(image, game, level, point, 0)
                    for group in range(selector+1):
                        apply(q, group, 0)
                    if extra:
                        # The alternate is applied to a clone of the cumulative primary.
                        q.put(0x1F95 if level == 4 else 0x1F8F, 0x4000, 2)
                        for group in range(selector+1):
                            apply(q, group, extra)
                    if palette(q) != expected:
                        raise ValueError(f"Cumulative requests differ in {game} at {key}")
                results.append((*key, delta))
    return results


def rows_written(p):
    return {((a & 65535)-0x300)//32 for a, _ in p.writes if 0x300 <= a & 65535 < 0x400}


def apply(p, index, extra):
    """Issue a separate selector command in the same stage, preserving prior writes."""
    spec = p.spec
    p.put(spec.selector, index)
    request = stage.resolve(p.image, spec, p.byte(spec.stage), index, extra)
    p.check(spec.call, index, request, (spec.call+3,))


def crossing(p, marker, extra):
    """Carry the entire working bank through a controlled one-pixel forward crossing."""
    spec, d = p.spec, p.spec.slot
    if marker.kind != 2 or marker.selector != 0x17:
        raise ValueError("Expected a horizontal palette marker")
    p.put(d, 1, 2)
    p.put(d+2, 0, 2)
    p.put(d+10, marker.selector)
    p.put(d+11, marker.parameter)
    for base in (d, spec.player, spec.camera):
        p.put(base+5, marker.x, 2)
        p.put(base+8, marker.y, 2)
    p.put(spec.player+5, marker.x-1, 2)
    p.run(spec.events, limit=500)
    if spec.loader in p.trace or p.word(d) != 0x0201:
        raise ValueError("Unexpected request on admission")
    p.put(spec.player+5, marker.x, 2)
    selector = marker.parameter & 15
    request = stage.resolve(p.image, spec, p.byte(spec.stage), selector, extra)
    p.check(spec.events, selector, request)
    if spec.forward not in p.trace:
        raise ValueError("Expected the nonnegative side handler")


class CheckpointColors(unittest.TestCase):
    def _records(self, game, matched, missing, changed):
        result = measure(load_game(game), game)
        self.assertEqual(Counter("absent" if delta is None else "changed" if any(delta) else "matched"
                                 for *_, delta in result),
                         Counter(matched=matched, changed=len(changed), absent=len(missing)))
        self.assertEqual({tuple(key) for *key, delta in result if delta is None}, missing)
        self.assertEqual({tuple(key): delta for *key, delta in result if delta and any(delta)}, changed)

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_x1_checkpoints_and_both_inventory_variants(self):
        self._records("X1", 47, set(), {
            (4, 2, 4, 5): (0, 4, 0, 13, 0, 0, 0, 0),
            (9, 2, 4, 0): (0, 0, 0, 0, 15, 0, 0, 0),
            (9, 3, 5, 0): (0, 0, 0, 14, 15, 0, 15, 15),
        })

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the approved X2 USA image")
    def test_x2_checkpoints(self):
        self._records("X2", 57, {(3, 4, 6, 0), (5, 5, 6, 0), (12, 2, 1, 0)}, {
            (0, 2, 3, 0): (0, 0, 0, 0, 0, 0, 0, 15),
            (0, 4, 3, 0): (0, 0, 0, 0, 0, 0, 0, 15),
            (3, 1, 9, 0): (6, 0, 15, 0, 0, 0, 15, 15),
        })

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the approved X3 USA image")
    def test_x3_checkpoints(self):
        self._records("X3", 48, {(0, 3, 8, 0), (14, 0, 0, 0), (14, 1, 0, 0), (14, 2, 0, 0)}, {
            (4, 2, 7, 0): (0, 0, 0, 7, 0, 13, 5, 0),
        })

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X1"), "Requires the approved X1 USA image")
    def test_x1_six_entry_through_marker_four(self):
        image = load_game("X1")
        marker = stage.placements.decode_directory(image, stage.placements.DIRECTORIES["X1"])[6][2][4]
        self.assertEqual((marker.address, marker.x, marker.y), (0x8594F4, 416, 800))
        snapshot = inputs("X1", 6, {4})[4]
        for extra in (0, 5):
            p = restart(image, "X1", 6, 0, extra)
            self.assertEqual(p.byte(p.spec.selector), 0)
            first = palette(p)
            crossing(p, marker, extra)
            self.assertEqual(p.byte(p.spec.selector), 4)
            self.assertEqual(rows_written(p), {2, 3, 7} if extra else {7})
            self.assertEqual(differences(palette(p), first), (0, 0, 0, 15 if extra else 0, 0, 0, 0, 0))
            self.assertEqual(differences(palette(p), snapshot[extra]), (0, 0, 0 if extra else 12, 0, 0, 0, 15, 0))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X3"), "Requires the approved X3 USA image")
    def test_x3_hornet_crossings_reach_the_checkpoint_without_entrance_programs(self):
        image = load_game("X3")
        events = stage.placements.decode_directory(image, stage.placements.DIRECTORIES["X3"])[1][2]
        p = restart(image, "X3", 1, 0, 0)
        q = restart(image, "X3", 1, 1, 0)
        self.assertEqual((p.byte(p.spec.selector), q.byte(q.spec.selector)), (0, 2))
        self.assertEqual(rows_written(q), set(range(1, 8)))
        self.assertEqual((events[39].address, events[39].x), (0x3CD284, 2688))
        crossing(p, events[39], 0)
        self.assertEqual((p.byte(p.spec.selector), rows_written(p)), (1, {5, 7}))
        self.assertEqual(differences(palette(p), palette(q)), (0, 0, 0, 0, 15, 0, 15, 0))
        self.assertEqual((events[46].address, events[46].x), (0x3CD2BA, 2944))
        crossing(p, events[46], 0)
        self.assertEqual((p.byte(p.spec.selector), rows_written(p)), (2, set(range(1, 8))))
        self.assertTrue(palette(p) == palette(q))
        self.assertEqual((p.byte(0x1FB5), q.byte(0x1FB5)), (0, 1))


if __name__ == "__main__":
    unittest.main()
