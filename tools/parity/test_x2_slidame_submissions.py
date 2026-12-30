"""B37. Numeric X2 Slidame CPU queues and HG51B command receipts.

Run --replay for the five encounter windows. The output is counts,
bounding boxes and palette checks. No image, OAM dump or tile data is saved.
"""
from dataclasses import dataclass
from hashlib import sha256
import os
from pathlib import Path
import sys
from types import SimpleNamespace
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
import native_object_programs as objects
from native_sprite_assemblies import pointer, parts
from native_placements import DIRECTORIES, decode_directory
from native_probe import Probe
from native_x2_moth_parts import Allocation, game, opening
from test_x2_slidame_closure import ANCHORS
from test_x2_slidame_contact import fork
from test_x2_slidame_exit import BODY, CLOCK, FIELDS, RISE, SIDES, SMALL, encounter, markers, visit


EVENTS = (56, 55, 40, 21, 82)
ANCHOR_Y = (*ANCHORS, 1442, 258)
SELECTORS = (6, 2, 3, 4, 8)
SPLITTERS = ((50, 0x56), (54, 0x32), (39, 0x43), (19, 0x54), (81, 0x98))
HEAD = 2
FRONTS = (4, 0x95)
# Group, graphics key, palette row address. The three resources are
# identified by build/StageEffectResources.targets in the reference build.
RESOURCES = {2: (0, 0x05B1A0), 4: (2, 0x05B1E0), 0x95: (0x9C, 0x05C640)}


def frame(image, group, pose):
    return pointer(image, pointer(image, 0x0D8000 + 3 * group) + 3 * pose)


def envelope(pieces):
    """Half-open aggregate. No tile or per-piece output."""
    return (min(x for x, _, _, _, _ in pieces), min(y for _, y, _, _, _ in pieces),
            max(x + size for x, _, _, _, size in pieces), max(y + size for _, y, _, _, size in pieces))


@dataclass(frozen=True, order=True)
class Submission:
    group: int
    pose: int
    mirror: bool
    left: int
    top: int
    right: int
    bottom: int

    @property
    def visible(self):
        return self.right > 0 and self.left < 256 and self.bottom > 0 and self.top < 224

    @property
    def size(self):
        return self.right - self.left, self.bottom - self.top


@dataclass(frozen=True)
class Receipt:
    submissions: tuple
    attempts: int
    committed: int
    camera: tuple


def palettes(image):
    """Identify rows by digest, without serializing their color words."""
    return {g: sha256(read(image, source, 32)).hexdigest() for g, (_, source) in RESOURCES.items()}


def cross(image, variant):
    """Forward side of the neighboring object-set splitter, from the negative side."""
    stage, marker = markers(image)[variant]
    index, parameter = SPLITTERS[variant]
    row = decode_directory(image, DIRECTORIES["X2"])[stage][2][index]
    if (row.kind, row.selector, row.parameter) != (2, 0x15 if stage == 0 else 0x18, parameter):
        raise ValueError("Changed object-set splitter")
    slot = 0x1D18
    q = Probe(image, db=6, d=slot, s=0x13B, m=16)
    q.put(0x1FAD, stage)
    q.put(0x1F18, row.parameter >> 4)
    q.put(0x09DD, marker.x - 73, 2)
    q.put(0x09E0, marker.y, 2)
    q.put(slot, 1)
    q.put(slot + 2, 2)
    q.put(slot + 5, row.x, 2)
    q.put(slot + 8, row.y, 2)
    q.put(slot + 10, row.selector)
    q.put(slot + 11, row.parameter)
    q.put(0x46, 0x17F, 2)
    q.run(0x01FD64, limit=300)
    if (q.byte(0x1F18), q.byte(slot + 2), q.word(0x40), q.word(0x42)) != (SELECTORS[variant], 0, 0x101, 0xAD38):
        raise ValueError("Unexpected object-set request")
    return q.byte(0x1F18)


def bindings(image, table, stage, selector):
    # Execute the two object metadata tables and actual palette writes.
    # The existing probe only simulates worker completion and queue drainage.
    p, _ = objects.probe_set("X2", image, table, stage, selector)
    bindings = {}
    for group in (HEAD, FRONTS[stage != 0]):
        resource, source = RESOURCES[group]
        tile, attr = p.byte(0x7F8200 + resource), p.byte(0x7F8300 + resource)
        address = 0x400 + 32 * ((attr >> 1) & 7)
        if bytes(p.byte(i) for i in range(address, address + 32)) != read(image, source, 32):
            raise ValueError("Object palette selector did not publish the expected row")
        bindings[group] = tile, attr
    return bindings, {k: v for k, v in p._ram.items() if 0x7F8200 <= k < 0x7F8400}


def pack(p, expected, ready):
    # Queue creation is complete. Preserve the low actor state and
    # mirror only the host submission ports with the shared CPU probe.
    q = fork(ready)
    q.trace = []
    q._ram = p._ram.copy()
    # No player or fixed-slot presentation in these actor-only controls.
    if q.byte(0x09D8 + 14) or any(q.byte(d) and q.byte(d + 14) for d in (0x0B08, 0x0B28, 0x0AE8)):
        raise ValueError("Unexpected fixed-slot or player submission")
    slots = tuple(slot for _, slot in opening.requests(q))
    q.run(0xD25A, stop=(0xD29D,), limit=12000)
    if (q.pc, q.trace.count(0xD42A), q.byte(0x6620), q.word(0x6627)) != (0xD29D, len(slots), len(slots), 64):
        raise ValueError("Unexpected packing boundary or HUD reservation")
    camera = q.word(0x6621), q.word(0x6623)
    if camera != (p.word(0x1E5D), p.word(0x1E60)):
        raise ValueError("Different command camera")
    rows = []
    for i, slot in enumerate(slots):
        group, pose = q.byte(slot + 22), q.byte(slot + 23) & 127
        tile, attr = expected[group]
        if slot not in (BODY, *SMALL, *SIDES, *FIELDS) or (group == HEAD) == (slot in FIELDS):
            raise ValueError("Unexpected submitted actor or group")
        address = frame(p.image, group, pose)
        base = 0x6220 + 16 * i
        flip = q.byte(slot + 17) & 192
        if (q.word(base), q.word(base + 2), q.byte(base + 4), q.byte(base + 5),
                q.byte(base + 6), q.word(base + 7) | q.byte(base + 9) << 16) != (
                q.word(slot + 5), q.word(slot + 8), attr, tile, flip, address):
            raise ValueError(f"Changed stage binding or pointer at slot {slot:04X}")
        rows.append((group, pose, q.word(base) - camera[0], q.word(base + 2) - camera[1],
                     attr, tile, flip, list(parts("X2", p.image, address))))
    attempts = sum(len(row[-1]) for row in rows)
    command = SimpleNamespace(parts=attempts, count=len(slots))
    device = Allocation(p.image, None)
    counts = device.measure(q, command, slots)
    cursor = 64
    submissions = []
    for (_, attempted, done), (group, pose, x, y, attr, tile, flip, pieces) in zip(counts, rows, strict=True):
        if attempted != len(pieces) or flip & 128:
            raise ValueError("Unexpected Slidame piece count or vertical flip")
        mirror = bool(flip & 64)
        l, u, r, b = envelope(pieces)
        submissions.append(Submission(group, pose, mirror, x + (-r if mirror else l), y + u,
                                      x + (-l if mirror else r), y + b))
        first = cursor
        for dx, dy, index, flags, size in pieces:
            if flags & 14:
                raise ValueError("Unexpected per-piece palette override")
            px, py = x + (-dx - size if mirror else dx), y + dy
            # PC 00:84..86 accepts Y + 15 below 239. PC 00:96
            # commits the attribute. PC 00:BA advances the cursor.
            if not -15 <= py < 224:
                continue
            if tuple(device.data[cursor:cursor + 4]) != (
                    px & 255, py & 255, (tile + index) & 255, ((flags & 0xCE) | attr) ^ flip):
                raise ValueError(f"Unexpected HG51B component at offset {cursor} for group {group}, pose {pose}")
            cursor += 4
        if cursor - first != done * 4:
            raise ValueError("Unexpected per-actor commit count")
    if cursor != device.cursor:
        raise ValueError("Unexpected end of command")
    return Receipt(tuple(submissions), attempts, (cursor - 64) // 4, camera)


def offsets(variant):
    return (64, 208, 320, 448) if variant == 4 else (64, 208, 320)


def ages(variant):
    return (75, 113, 169, 170, 201, 202) if variant == 3 else (75, 113, 201, 202)


def samples(image, variants=range(len(EVENTS))):
    table = objects.catalogue("X2", image)
    placements = markers(image)
    ready = game.cx.Ready(image)
    for variant in variants:
        index = EVENTS[variant]
        stage, event = placements[variant]
        if event.index != index or event.parameter != variant:
            raise ValueError("Changed encounter marker")
        expected, attributes = bindings(image, table, stage, cross(image, variant))
        p = encounter(image, (stage, event))
        p._ram.update(attributes)
        rise = RISE[variant]
        for t in range(rise + 216):
            for address in range(0xE8, 0xEE):
                p.put(address, 0)
            anchor = ANCHOR_Y[variant]
            y = max(anchor, event.y - (t * 672 + 255) // 256)
            if t - rise in ages(variant):
                for offset in offsets(variant):
                    q = fork(p)
                    q.put(0x1E60, anchor + offset, 2)
                    visit(q, CLOCK[variant] + t)
                    yield (index, t, offset), pack(q, expected, ready)
            p.put(0x1E60, y - 64, 2)
            visit(p, CLOCK[variant] + t)
            yield (index, t, -64), pack(p, expected, ready)


# The first two height bands in the Intro share the last 16 pixels
# vertically. Their columns are adjacent. The other joins meet end to end.
# Rows are top, bottom, left pose, right pose relative to the stationary
# body, using half-open bounds before screen clipping.
BANDS = (
    ((-59, 85, 0, 0), (69, 213, 1, 1), (213, 357, 2, 2)),
    ((-11, 53, 0, 0), (53, 181, 1, 1), (181, 309, 2, 2), (309, 437, 9, 9)),
    ((-3, 61, 0, 0), (61, 189, 1, 6), (189, 317, 1, 2), (317, 381, 4, 7), (381, 509, 5, 8)),
    ((-3, 61, 0, 0), (61, 125, 0, 0), (125, 253, 3, 3), (253, 381, 3, 3), (381, 509, 9, 9)),
    ((-3, 61, 6, 0), (61, 125, 6, 14), (125, 253, 10, 1), (253, 317, 11, 15),
     (317, 445, 12, 5), (445, 509, 13, 15)),
)
CENTERS = (
    (0, 0, 0), (0, 0, 0, 0), (0, 0, 16, 16, 0), (0, 0, 0, 0, 0), (0, -16, -32, -32, -16, 0),
)
CLEARANCES = {
    75: ((159, 127, 127), (159, 127, 127, 127), (159, 127, 127, 127, 127),
         (159, 95, 95, 95, 95), (159, 127, 127, 127, 127, 127)),
    113: ((121, 89, 89), (121, 89, 89, 89), (121, 89, 89, 89, 89),
          (121, 57, 57, 57, 57), (121, 89, 89, 89, 89, 89)),
    201: ((33, 1, 2), (33, 1, 2, 2), (33, 1, 2, 2, 2), (64, 0, 2, 2, 2), (33, 1, 1, 2, 2, 2)),
    202: ((32, 0, 2), (32, 0, 2, 2), (32, 0, 1, 2, 2), (64, 0, 2, 2, 2), (32, 0, 0, 1, 1, 1)),
}


def front_bands(samples, variant, age):
    """Join the camera projections at a common time, keeping only envelope bounds."""
    bands = set()
    for camera in (-64, *offsets(variant)):
        key = EVENTS[variant], RISE[variant] + age, camera
        for s in samples[key].submissions:
            if s.group == HEAD:
                continue
            bands.add((s.top + camera, s.bottom + camera, s.left - 128, s.right - 128, s.pose, s.mirror))
    left = sorted(row for row in bands if row[5])
    right = sorted(row for row in bands if not row[5])
    if variant == 4:
        # Event 82 has five left fronts and six right fronts. Its first
        # left pose spans the two top right poses. Divide that one span
        # only for comparisons at a common height.
        if len(left) != 5 or left[0][:2] != (-3, 125) or left[0][4] != 6:
            raise ValueError("Unexpected stage 09 uppermost left band")
        first = left[0]
        left[:1] = [(-3, 61, *first[2:]), (61, 125, *first[2:])]
    return list(zip(left, right, strict=True))


def signature(records):
    """Order-sensitive numeric summary. Includes the command camera and clipping."""
    digest = sha256()
    for key, value in sorted(records.items()):
        digest.update(repr((key, value.camera, value.attempts, value.committed,
                            [tuple(vars(s).values()) for s in value.submissions])).encode("ascii"))
    return digest.hexdigest()


# Visits, queued sprites, screen-intersecting bounds, pieces attempted,
# pieces committed, largest non-HUD count, digest of the ordered receipts.
EXPECTED = (
    (333, 4050, 4050, 13688, 12642, 68, "c2ed5db73d377da6c6d6ecb8b8a4309578e68b8e38013f8cabaad2be538b03ac"),
    (382, 4205, 4189, 12809, 12415, 60, "6b03e1fe4de961417df9abb15f88d6c4c86a31f8f7e6ce773fe071b8f32d0477"),
    (403, 4292, 4268, 13227, 12769, 61, "2d67ec5244284d97781115d0f5f3ede7b16f8e0a149626c39782aae7d285f7f3"),
    (409, 4602, 4590, 14611, 12937, 61, "4defd61e0e5908e595d7ddf6f247ded3c22bc47f59d6bdb80d9d1850eea7a075"),
    (444, 4564, 4536, 15032, 13414, 61, "cf691bc2de8c983a27ad1cf5adf7b49c55c0222b07288c0a0edbc67a5afe29a6"),
)


REPLAY = __name__ == "__main__" and sys.argv[1:] == ["--replay"]


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Set XSHARP_TEST_ROM_X2 to the X2 USA image")
class SlidameSubmissions(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.image = load_game("X2")

    def test_splitter_and_first_command(self):
        table = objects.catalogue("X2", self.image)
        ready = game.cx.Ready(self.image)
        placements = markers(self.image)
        self.assertEqual(set(placements), set(range(5)))
        for variant, (stage, marker) in placements.items():
            with self.subTest(event=EVENTS[variant]):
                expected, attributes = bindings(self.image, table, stage, cross(self.image, variant))
                if stage == 0:
                    self.assertEqual(expected, {2: (0x90, 0x2B), 4: (0xC0, 0x2D)})
                elif variant == 4:
                    self.assertEqual(expected, {2: (0, 0x29), 0x95: (0x40, 0x2B)})
                else:
                    self.assertEqual(expected, {2: (0x80, 0x2D), 0x95: (0xC0, 0x2F)})
                p = encounter(self.image, (stage, marker))
                p._ram.update(attributes)
                p.put(0x1E60, marker.y - 64, 2)
                visit(p, CLOCK[variant])
                command = pack(p, expected, ready)
                self.assertEqual((command.attempts, command.committed), (18, 18))
                self.assertEqual(command.submissions, (
                    Submission(HEAD, 8, False, 112, 58, 144, 82),
                    Submission(HEAD, 1, False, 116, 49, 140, 65),
                    Submission(HEAD, 14, False, 109, 65, 147, 75),
                ))

    @unittest.skipUnless(REPLAY, "Run this file with --replay for all five shafts")
    def test_complete_windows(self):
        receipts = dict(samples(self.image))
        self.assertEqual(len(receipts), 1971)
        for variant, event in enumerate(EVENTS):
            rows = {key: value for key, value in receipts.items() if key[0] == event}
            self.check_window(rows, variant)
            for age, expected in CLEARANCES.items():
                self.check_bands(rows, variant, age, expected[variant])
            if variant == 3:
                self.check_bands(rows, variant, 169, (65, 1, 2, 2, 2))
                self.check_bands(rows, variant, 170, (64, 0, 2, 2, 2))

    def check_bands(self, rows, variant, age, widths):
        bands = front_bands(rows, variant, age)
        self.assertEqual(len(bands), len(widths))
        for n, width in enumerate(widths):
            with self.subTest(variant=variant, age=age, band=n):
                left, right = bands[n]
                self.assertEqual(left[:2], right[:2])
                self.assertEqual((*left[:2], left[4], right[4]), BANDS[variant][n])
                self.assertEqual((left[3] - left[2], right[3] - right[2]), (16, 16))
                self.assertEqual(right[2] - left[3], width)
                # The center can move half a pixel as sides advance on different visits.
                shift = CENTERS[variant][n]
                self.assertLessEqual(abs(left[3] + right[2] - 2 * shift), 1)

    def check_window(self, rows, variant):
        self.assertEqual((len(rows), sum(len(q.submissions) for q in rows.values()),
                          sum(s.visible for q in rows.values() for s in q.submissions),
                          sum(q.attempts for q in rows.values()), sum(q.committed for q in rows.values()),
                          max(q.committed for q in rows.values()), signature(rows)), EXPECTED[variant])
        for (_, t, offset), command in rows.items():
            if offset != -64:
                continue
            age = t - RISE[variant]
            head, *others = command.submissions
            self.assertFalse(head.mirror)
            self.assertEqual(head.group, HEAD)
            self.assertEqual((head.left, head.size), (112, (32, 24)))
            self.assertEqual(head.pose, 8 + 2 * ((t + 1) % 12 // 4) + int((t + 1) % 4 == 3))
            rotor, = [s for s in others if s.group == HEAD and s.pose < 6]
            self.assertEqual(rotor.pose, (t + 1) % 6)
            self.assertEqual(rotor.size, ((32, 24, 12, 8, 12, 24)[rotor.pose], 16))
            self.assertEqual(rotor.bottom - head.top, 7 - head.pose % 2)
            mount = [s for s in others if s.group == HEAD and 14 <= s.pose < 20]
            self.assertEqual(len(mount), int(age < 0 or age >= 209))
            if mount:
                self.assertEqual(mount[0].size[0], 38)
            if age == 33:
                self.assertEqual(sum(s.group == HEAD and s.pose >= 24 for s in others), 18)
            if age == 74:
                self.assertEqual(len(command.submissions), 22)
            self.assertEqual(sum(s.group != HEAD for s in others), (4, 4, 4, 6, 5)[variant] if age >= 75 else 0)


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)
