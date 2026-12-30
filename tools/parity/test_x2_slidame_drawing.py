"""B37. Compare five Slidame shafts with the registered and fallback X2 actor banks.

Run this file with --replay. The display and player controller are outside this check.
"""
from collections import Counter, defaultdict
from dataclasses import replace
from functools import lru_cache
import json
import os
from pathlib import Path
import sys
import unittest
from unittest.mock import patch

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_field_symbols import DEC29, source_bytes
from managed_x2_slidame_drawing import draw
import test_x2_slidame_submissions as cpu
from test_x2_slidame_exit import raw
from test_x2_slidame_submissions import (
    ANCHOR_Y, CLOCK, EVENTS, HEAD, RISE, Submission, envelope, frame, markers, palettes, parts, visit,
)


DECEMBER_29 = __name__ == "__main__" and sys.argv[1:] == ["--replay", "--dec29"]
REPLAY = __name__ == "__main__" and (sys.argv[1:] == ["--replay"] or DECEMBER_29)
IMMEDIATE, TICK, WAIT, COMBINED, DEFAULT_POOLS = 1, 2, 4, 7, 8
ORDER = ("body", "rotor", "mount", "device", "joint", "front")
NAMES = {
    "XSharp.Enemies.X2.Slidame": HEAD,
    "X2.SlidameIntro": 4,
    "X2.SlidameFortress": 0x95,
}
PALETTES = {HEAD: "X2.Slidame", 4: "X2.SlidameIntro", 0x95: "X2.SlidameFortress"}


def placements(lines, image):
    """Consume only frame references, camera coordinates, script clocks and transforms."""
    colors = palettes(image)
    groups = tuple(NAMES.values())
    commands = defaultdict(dict)
    turns = {}
    seen = set()
    for line in lines:
        row = line.split()
        if row[0] == "BEGIN":
            mounted, index, offset, mask = row[1:]
            trial = int(mask), mounted == "True"
            window = int(index), int(offset)
        elif row[0] == "ROW":
            group = groups[int(row[1])]
            if colors[group].upper() != row[2]:
                raise ValueError(f"Unexpected row for sprite group {group}")
            seen.add((trial, window, group))
        elif row[0] == "MOV":
            _, event, age, generation, right, delta, pose = row
            turn = trial, int(event), int(age), right == "True"
            if turn in turns:
                raise ValueError("Duplicate joint clock")
            turns[turn] = int(generation), int(delta), int(pose)
        elif row[0] == "VISIT":
            event, tick, offset, cx, cy = map(int, row[2:])
            key = event, tick, offset
            if (window != (event, offset) or key in commands[trial] or trial[1] != (row[1] == "True")
                    or any((trial, window, group) not in seen for group in groups)):
                raise ValueError(f"Unverified draw at {key}")
            drawings = []
            commands[trial][key] = (drawings, (cx, cy))
        elif row[0] == "DRAW":
            _, plane, name, pose, palette, *fields = row
            group = NAMES[name]
            if plane != "0" or palette != PALETTES[group]:
                raise ValueError(f"Unexpected draw plane or palette at {key}")
            x, y, w, h, scale_x, translation = map(int, fields)
            if scale_x not in (-1, 1) or min(w, h) <= 0:
                raise ValueError(f"Unexpected draw transform at {key}")
            if scale_x == -1:
                x = translation - x - w
            drawings.append(Submission(group, int(pose), scale_x == -1, x, y, x + w, y + h))
        else:
            raise ValueError(f"Unexpected test output {row[0]}")
    return commands, turns


def body_envelopes(image, source):
    """Compare the packaged actor's declared dimensions and pivots with its native group."""
    data = json.loads(source)
    if len(data["Frames"]) != 32 or data["EventId"] != 4:
        raise ValueError("Unexpected Slidame actor definition")
    diagnostic = {tuple(color) for color in data["Palette"]}
    if len(diagnostic) != 16 or any(c[0] != c[1] or c[1] != c[2] for c in diagnostic):
        raise ValueError("Unexpected diagnostic grayscale row")
    for pose, item in enumerate(data["Frames"]):
        x, y = -item["OriginX"], -item["OriginY"]
        pieces = list(parts("X2", image, frame(image, HEAD, pose)))
        if (x, y, x + item["Width"], y + item["Height"]) != envelope(pieces):
            raise ValueError(f"Unexpected body metadata for pose {pose}")


def command_windows(image):
    """Follow the two outer slots through the handoff to inward motion."""
    by_x = {event.x: variant for variant, (_, event) in markers(image).items()}
    checked = set()

    def instrument(p, counter):
        mx = p.word(0x1E5D) + 128
        layout = by_x[mx]
        age = counter - CLOCK[layout] - RISE[layout]
        if age not in (74, 75, 76) or p.word(0x1E60) != ANCHOR_Y[layout] - 64:
            return visit(p, counter)
        writes = set()
        writer = p._write

        def capture(address, value, bits):
            writes.add((p.trace[-1], address))
            writer(address, value, bits)

        with patch.object(p, "_write", capture):
            result = visit(p, counter)
        for slot, sign in ((0x1A58, -1), (0x1A78, 1)):
            if (p.byte(slot + 10), p.byte(slot + 1), p.byte(slot + 23) & 127, p.byte(slot + 19)) != (
                    7, 6 if age == 74 else 8, 24 if age == 74 else 25, 2 if age == 75 else 1):
                raise ValueError(f"Changed joint script or state at event {EVENTS[layout]} +{age}")
            if raw(p, slot + 5) - mx * 256 != sign * (74 * 256 - (128 if age == 76 else 0)):
                raise ValueError("Unexpected first generation position")
            if age >= 75 and p.word(slot + 26) != ((-sign * 128) & 0xFFFF):
                raise ValueError("Unexpected return speed")
            for pc, address, expected in ((0x01E9E4, slot + 1, 74), (0x01E9FD, slot + 26, 75),
                                          (0x01EA06, slot + 1, 75), (0x00D9B6, slot + 4, 76)):
                if ((pc, address) in writes) != (age == expected):
                    raise ValueError(f"Unexpected joint store at {pc:06X} for event {EVENTS[layout]} +{age}")
        checked.add((layout, age))
        return result

    with patch.object(cpu, "visit", instrument):
        receipts = dict(cpu.samples(image))
    if len(checked) != 15 or len(receipts) != 1971:
        raise ValueError("Incomplete Slidame command window")
    return receipts


def role(s):
    if s.group != HEAD:
        return "front"
    if s.pose < 6:
        return "rotor"
    if s.pose <= 13:
        return "body"
    if s.pose <= 19:
        return "mount"
    if s.pose <= 23:
        return "device"
    return "joint"

def predicted(source, tick, age, mask):
    """Testable consequences of three independent scheduling decisions."""
    result = []
    joints = 0
    # The last two queued joints have the highest surviving generation.
    for item in reversed(source):
        kind = role(item)
        if not mask & IMMEDIATE and tick == 0 and kind in ("rotor", "mount"):
            continue
        if kind == "joint":
            joints += 1
            if not mask & IMMEDIATE and age in range(1, 34, 4) and joints <= 2:
                continue
            if 75 <= age <= 206:
                # Poses 24 and 25 each last two visits. One animation
                # tick of delay changes every other pose and its Y.
                dy = dx = 0
                if not mask & TICK and age % 2:
                    dy = 1 if item.pose == 24 else -1
                if not mask & WAIT and joints <= 2:
                    # A half-pixel lead rounds through the integer on
                    # opposite visits for the two mirrored sides.
                    if item.mirror and age % 2:
                        dx = -1
                    if not item.mirror and age % 2 == 0:
                        dx = 1
                item = replace(item, pose=item.pose + dy, left=item.left + dx,
                               right=item.right + dx, top=item.top + dy, bottom=item.bottom + dy)
        result.append(item)
    return sorted(reversed(result), key=lambda item: ORDER.index(role(item)))


def intersections(image, commands):
    """Count intersecting component bounds at the top camera, without evaluating pixel opacity."""
    @lru_cache(None)
    def relative(group, pose, mirror):
        cells = list(parts("X2", image, frame(image, group, pose)))
        left, top, right, _ = envelope(cells)
        return [(right - x - size if mirror else x - left, y - top, size)
                for x, y, _, _, size in cells]

    def boxes(s):
        return [(s.left + x, s.top + y, s.left + x + size, s.top + y + size)
                for x, y, size in relative(s.group, s.pose, s.mirror) if -15 <= s.top + y < 224]

    counts = Counter()
    for (_, _, offset), receipt in commands.items():
        if offset != -64:
            continue
        for i, a in enumerate(receipt.submissions):
            for b in receipt.submissions[i + 1:]:
                if a.left >= b.right or a.right <= b.left or a.top >= b.bottom or a.bottom <= b.top:
                    continue
                if any(max(x, u, 0) < min(r, h, 256) and max(y, v, 0) < min(d, j, 224)
                       for x, y, r, d in boxes(a) for u, v, h, j in boxes(b)):
                    counts[role(a), role(b)] += 1
    return counts


# Counts per shaft except the middle three single-decision controls,
# which run only on the Intro. Columns are views with different drawing
# multisets, unmatched CPU envelopes and unmatched managed envelopes.
DIFFERENCES = {
    0: (142, 698, 678),
    DEFAULT_POOLS: (142, 698, 678),
    IMMEDIATE: (132, 678, 678),
    TICK: (142, 152, 132),
    WAIT: (76, 632, 612),
    COMBINED: (0, 0, 0),
}


@unittest.skipUnless(REPLAY, "Run this file with --replay for both activations and the five command windows")
class SlidameDrawing(unittest.TestCase):
    def test_complete_draws(self):
        image = load_game("X2")
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).expanduser().resolve(strict=True)
        self.check_build(build, image, revision=DEC29 if DECEMBER_29 else None)

    def check_build(self, build, image, *, revision=None):
        definition = source_bytes("XSharp.Enemies.X2/Assets/Enemies/Slidame.json", revision=revision)
        body_envelopes(image, definition)
        source = command_windows(image)
        for i, index in enumerate(EVENTS):
            window = {k: q for k, q in source.items() if k[0] == index}
            self.assertEqual(cpu.signature(window), cpu.EXPECTED[i][-1])
        observed, turns = placements(draw(build, image, revision=revision), image)
        self.check_draws(source, observed, turns)
        # An order change is a separate question from a change of frame
        # or bounds. Compare intersections only at the component level.
        counts = intersections(image, source)
        self.assertEqual(counts, {
            ("body", "rotor"): 1901, ("body", "mount"): 856, ("body", "device"): 310,
            ("body", "joint"): 2135, ("device", "joint"): 3850, ("joint", "joint"): 1685,
            ("device", "front"): 1301, ("mount", "front"): 48,
        })
        self.assertFalse([pair for pair in counts if ORDER.index(pair[0]) > ORDER.index(pair[1])])

    def check_draws(self, source, observed, turns):
        top = {key for key in source if key[2] == -64}
        self.assertEqual(len(top), 1901)
        self.assertEqual(set(observed), {(mask, False) for mask in DIFFERENCES} |
                         {(0, True), (DEFAULT_POOLS, True)})
        self.assertEqual(len(turns), 224)
        for trial in ((0, True), (DEFAULT_POOLS, False), (DEFAULT_POOLS, True)):
            self.assertEqual(set(observed[0, False]), set(observed[trial]))
            for key in observed[trial]:
                self.assertEqual(observed[0, False][key], observed[trial][key], (trial, key))
        for trial, rows in observed.items():
            mask, mounted = trial
            events = EVENTS if mask in (0, DEFAULT_POOLS, COMBINED) else EVENTS[:1]
            keys = set(source) if mask in (0, DEFAULT_POOLS) else {k for k in top if k[0] in events}
            self.assertEqual(set(rows), keys)
            offscreen = Counter()
            fronts = submitted = visible = 0
            for event in events:
                with self.subTest(mask=mask, mounted=mounted, event=event):
                    self.check_joint_clock(trial, turns, event)
                    changed = missing = surplus = order_only = 0
                    for key in sorted(k for k in rows if k[0] == event):
                        _, tick, offset = key
                        issued, camera = rows[key]
                        self.assertEqual(camera, source[key].camera)
                        queued = source[key].submissions
                        expected = [s for s in queued if s.visible]
                        actual = [s for s in issued if s.visible]
                        submitted += len(issued)
                        visible += len(actual)
                        emitted = [s for s in issued if role(s) == "front"]
                        self.assertEqual(emitted, [s for s in queued if role(s) == "front"], key)
                        fronts += len(emitted)
                        if offset != -64:
                            self.assertEqual(actual, expected, key)
                            offscreen.update(role(s) for s in issued if role(s) != "front")
                            continue
                        self.assertEqual(len(issued), len(actual))
                        age = tick - RISE[EVENTS.index(event)]
                        self.assertEqual(actual, predicted(expected, tick, age, mask), key)
                        delta = Counter(expected)
                        delta.subtract(actual)
                        changed += any(delta.values())
                        missing += sum(v for v in delta.values() if v > 0)
                        surplus -= sum(v for v in delta.values() if v < 0)
                        order_only += actual != expected and not any(delta.values())
                    self.assertEqual((changed, missing, surplus), DIFFERENCES[mask])
                    if mask == COMBINED:
                        self.assertEqual(order_only, 208)
            if mask in (0, DEFAULT_POOLS):
                self.assertEqual((submitted, visible, fronts), (22473, 21533, 3635))
                self.assertEqual(offscreen, {"body": 70, "rotor": 70, "device": 140, "joint": 580})

    def check_joint_clock(self, trial, turns, event):
        # Generation nine is still the outermost pair for these visits.
        # Managed positions have sixteen fractional bits. Stage CPU
        # positions have eight fractional bits.
        mask, _ = trial
        for age in range(74, 78):
            steps = max(0, age - 74 - int(bool(mask & WAIT)))
            distance = (74 << 16) - steps * (1 << 15)
            second_pose = (75, 76) if mask & TICK else (76, 77)
            for right in (False, True):
                actual = turns[trial, event, age, right]
                self.assertEqual(actual, (9, distance if right else -distance, 24 + int(age in second_pose)))


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)
