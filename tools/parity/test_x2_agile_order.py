"""B418. Controlled X2 USA BG2 and OBJ projection after the normal room entry."""

from hashlib import sha256
import json
import os
from pathlib import Path
from struct import unpack
import sys
import unittest

import annotated_routines as asm
import native_layouts as layouts
from native_obj_order import Submission, mode1_winner, project
from native_object_pixels import object_page, opaque_points
from native_object_programs import catalogue
from native_probe import M, X
import native_resource_streams as streams
from x2_agile_room import BODY, LEFT, RIGHT, enter, tick

RECEIPT = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/b418-agile-order.json"
CENTER = (131, 155)


def require(value, label):
    if not value:
        raise AssertionError(label)


def hull_page(image):
    spec = layouts.GAMES["X2"]
    row = layouts.pointer_rows(image, spec)[11]
    scene = layouts.read_layer(layouts.Footprint(image), spec, row, True)
    table = 0x060000 | int.from_bytes(asm.read(image, 0x06F831 + 2*11 + 4, 2), "little")
    key, count, dest = unpack("<BHH", asm.read(image, table, 5))
    require((key, count, dest) == (0x6B, 0x2B80, 0x9100), "unexpected stage stream")
    worker, _ = streams.probe("X2", image, key)
    data = bytearray(32768)
    start = (2*dest - 0x2000) & 65535
    for address, value in worker.writes:
        if 0x7F0000 <= address < 0x7F0000 + count:
            data[start + address - 0x7F0000] = value
    cells = [scene.map_words(i) for i in scene.layout.grid]

    def pixel(x, y):
        maps = cells[(y >> 8)*scene.layout.width + (x >> 8)]
        number = maps[y & 240 | (x >> 4) & 15]
        word = scene.maps[number][2*((y >> 3) & 1) + ((x >> 3) & 1)]
        if not word & 0x2000:
            return 0
        left = (word & 1023)*32
        require(start <= left < start + count, "high BG2 tile outside the loaded stream")
        u = x & 7 if word & 0x4000 else 7 - (x & 7)
        v = 7 - (y & 7) if word & 0x8000 else y & 7
        dot = sum(((data[left + 2*v + off] >> u) & 1) << b for b, off in enumerate((0, 1, 16, 17)))
        return ((word >> 10) & 7)*16 + dot if dot else 0
    return pixel


def submissions(p):
    # $00:D88C..D904, the three lists used by this family. Read both
    # address order and count, even when a lower record was just freed.
    for i in range(5):
        for n in range(p.byte(0xE9 + i)):
            d = p.word(0x740 + 64*i + 2*n)
            require(p.byte(d + 18) == 2*i, "unexpected queue selector")
            yield Submission(d, 2*i, p.word(d+5), p.word(d+8), p.byte(d+17),
                             p.byte(d+22), p.byte(d+23), p.byte(d+24))


def actor_key(p, actor):
    if actor.owner in (LEFT, RIGHT):
        require((actor.queue, actor.attr & 63) == (4, 0x2D), "arm")
        return 1 if actor.owner == LEFT else 2
    variant = p.byte(actor.owner + 11)
    require(variant in (0, 2, 4) and (actor.queue, actor.attr & 63) ==
            (0 if variant == 0 else 2, 0x2B), "flash / split")
    return 3 + variant + ((actor.attr >> 6) & 1)


def capture(image, p, frame, obj, pixel):
    actors = list(submissions(p))
    keys = {a.owner: actor_key(p, a) for a in actors}
    require(len(set(keys.values())) == len(actors), "ambiguous actor key")
    parts = project("X2", image, actors, (3072, 3072), 0)
    points = opaque_points(parts, *obj)
    scroll = (p.word(0x1E9D), p.word(0x1EA0))
    winners, over = bytearray(256*224), bytearray(256*224)
    conflicts = 0
    for (x, y), hits in points.items():
        first = hits[0][0]
        winners[256*y+x] = keys[first.owner]
        conflicts += len({part.owner for part, _ in hits}) > 1
        color = pixel(scroll[0]+x, scroll[1]+y+1)
        if mode1_winner(9, first.entry, {2: True} if color else {}) == "BG2H":
            over[256*y+x] = color
    return dict(frame=frame, scroll=scroll, order=list(keys.values()), shared=conflicts,
                covered=sum(bool(c) for c in over), winners=sha256(winners).hexdigest().upper(),
                cover=sha256(over).hexdigest().upper())


def follow(image, seed, last):
    p = enter(image)
    require(p.first_attack_clock == 162, "room entry changed")
    p.put(0x9D6, seed, 2)
    # The satellite's DMA and Cx4 service calls are outside the CPU projection.
    services = {address: lambda cpu: None for address in (0x7E2689, 0x7E2680, 0x08E303)}
    for frame in range(last + 1):
        p.d = 0
        p.p |= M | X
        p.run(0x98FB, stop={0x98FF}, limit=128)
        tick(p, frame, services=services if seed == 91 else None)
        require(p.word(0x1F42) == BODY, "missing BG2 owner")
        p.d = 0
        p.p |= M | X
        p.run(0xCF29, stop={0xCF2F}, limit=50000)
        require(p.pc == 0xCF2F and p.word(0x1F42) == 0, "unconsumed BG2 owner")
        yield frame, p


def collect():
    image = asm.load_game("X2")
    obj = object_page("X2", image, catalogue("X2", image), 11, 2, {0x8D})[:2]
    pixel = hull_page(image)
    result = {}
    for seed in (284, 8, *CENTER, 139, 16):
        samples = (59, 63, 76, 79, 80, 82, 84, 89) if seed in CENTER else (59, 74, 92)
        result[seed] = [capture(image, p, frame, obj, pixel)
                        for frame, p in follow(image, seed, max(samples)) if frame in samples]
    for seed in CENTER:
        row = next(row for row in result[seed] if row["frame"] == 82)
        require((row["covered"], row["shared"]) == (1080, 218), "unexpected center crossing")
    return result


@unittest.skipUnless(os.environ.get("XSHARP_TEST_ROM_X2"), "Requires the supplied X2 USA revision")
class AgileOrder(unittest.TestCase):
    def test_six_extension_columns(self):
        self.assertEqual(RECEIPT.read_text(), json.dumps(collect(), indent=2) + "\n")

    def test_child_that_reuses_an_earlier_record_waits_for_the_next_sweep(self):
        children = (0x1318, 0x1358, 0x1398, 0x13D8, 0x1418)
        for frame, p in follow(asm.load_game("X2"), 131, 85):
            def snapshot(d):
                return p.byte(d + 11), p.byte(d + 1), bool(p.byte(d + 14) & 128), p.word(d + 5), p.word(d + 8)
            if frame == 80:
                self.assertEqual([(2, 2, False, 3098, 3115), (4, 2, False, 3098, 3115)],
                                 [snapshot(d) for d in children[2:4]])
            if frame == 84:
                self.assertEqual((2, 0, False, 3308, 3115), snapshot(children[0]))
                self.assertEqual((4, 2, False, 3302, 3115), snapshot(children[4]))
            if frame == 85:
                self.assertEqual((2, 2, False, 3302, 3115), snapshot(children[0]))
                self.assertEqual((4, 2, True, 3302, 3118), snapshot(children[4]))

    def test_volley_and_satellite_priority_edge(self):
        for frame, p in follow(asm.load_game("X2"), 91, 115):
            actors = list(submissions(p))
            for actor in actors:
                if actor.owner == 0xDD8:
                    self.assertEqual((2, 0x29 if frame < 113 else 0x39), (actor.queue, actor.attr))
                else:
                    self.assertEqual((6, 4, 0x29), (p.byte(actor.owner+11), actor.queue, actor.attr & 63))
            if frame in (87, 112, 113):
                self.assertEqual([0xDD8, 0x1318, 0x1358, 0x1398, 0x13D8, 0x1418],
                                 [a.owner for a in actors])


if __name__ == "__main__":
    if sys.argv[1:] == ["--write"]:
        RECEIPT.write_text(json.dumps(collect(), indent=2) + "\n")
    else:
        unittest.main()
