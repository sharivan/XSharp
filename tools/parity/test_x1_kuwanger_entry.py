"""B72. X1 USA 1.0, stage 07, original foreground and two bounded inputs.

Run --replay for the player and camera windows. The optional movie check
uses only the headers and initial input runs of the user's two Rev 1 clips.
No movie state is imported. Initial position and room bounds are explicit.
"""
from hashlib import sha256
import os
from pathlib import Path
import sys
import unittest
from zipfile import ZipFile

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game, read
from native_probe import M
from native_x1_stage_composition import _insert
from test_x1_bank81_successors import player_probe
from test_x1_bank83_riders import level
from test_x1_elevator_follow import P, visit
from test_x1_kuwanger_locks import E, EDGES, catalog
from test_x1_pickup_walk import Window, position


LEFT, RIGHT, UP, DASH, JUMP = 0x200, 0x100, 0x800, 0x80, 0x8000
LENGTH = {"before": 98, "after": 83}
MOVIES = {
    "before": "915be37b0099ffffae99886cae7fab39382aae1a682da74ffc2f65ed872bd0f6",
    "after": "57c2ce829840e84af100ce3ebb52ef3ed804dc18cb7a0e07190660c9235f1716",
}
INITIAL = {
    "before": (391176, 700208, 1400, 2560, 2560),
    "after": (417224, 220966, 1501, 765, 0),
}
SCROLL = (0x1E4D, 0x1E50)
ACTIVE = (0x1E56, 0x1E58, 0x1E5A, 0x1E5C)


def controls(route, tick):
    if route == "before":
        if tick < 55:
            return 0
        return RIGHT | (UP if tick >= 62 else 0) | (DASH if tick >= 64 else 0) | (JUMP if tick >= 76 else 0)
    if tick < 71:
        return 0
    side = LEFT if tick <= 78 else RIGHT if tick >= 81 else 0
    return side | (DASH if tick >= 75 else 0) | (JUMP if tick >= 77 else 0)


def motion(route, tick):
    """X, Y, horizontal and upward speeds in 1/256 pixel, action word."""
    x, y, *_ = INITIAL[route]
    before = route == "before"
    walk, dash, jump, sign = (55, 64, 76, 1) if before else (71, 75, 77, -1)
    if tick < walk:
        return x, y, 0, 0, 0x200
    n = min(tick, dash - 1) - walk
    x += sign * (256 * min(4, n) + 376 * max(0, n - 5))
    if tick < dash:
        vx = 0 if n == 0 else 256 if n <= 5 else 376
        action = 2 if not n else 0x202 if n <= 4 else 4 if n == 5 else 0x204
        return x, y, sign * vx, 0, action
    x += sign * 885 * (min(tick, jump - 1) - dash + 1)
    if tick < jump:
        return x, y, sign * 885, 0, 0x214
    n = tick - jump
    if not n:
        return x, y, 0, 1363, 6
    dx = n if before else -1 + max(n - 3, 0)
    vx = 885 if before or n >= 4 else -885 if n == 1 else 0
    return x + 885*dx, y - 1363*n + 32*n*(n+1), vx, 1363 - 64*n, 0x206


def path(route):
    """Player input to each camera visit, then scroll, active bounds and requests."""
    x, y, left, top, upper = INITIAL[route]
    edges = limits = (1280, 1536, upper, 2560)
    prior_y = y // 256
    for tick in range(1, LENGTH[route] + 1):
        point = motion(route, tick)
        x, y = point[0] // 256, point[1] // 256
        left = max(edges[0], min(edges[1], x - 128))
        top = max(edges[2], min(edges[3], max(y - 128, min(top, y - 96))))
        # Region 07 opens the top while pinning the left. This jump
        # never reaches the 96-pixel release band above the prior top.
        if limits[0] == 1536:
            edges = min(left + 2, 1536), 1536, top - 2 + min(y - prior_y, 0), 2560
        hit = route == "before" and 1536 <= x < 1696 and 2688 <= y < 2752
        if hit:
            limits = 1536, 1536, 0, 2560
        yield tick, point, (left, top), edges, limits, hit
        prior_y = y


def rest_path(limited):
    """Release at 64. Continue with the lock active or absent."""
    original = 1280, 1536, 2560, 2560
    request = 1536, 1536, 0, 2560
    for t, point, origin, active, _, hit in path("before"):
        if t > 63:
            break
        yield t, point, origin, active, request if limited and hit else original, limited and hit
    for t in range(64, 134):
        left = min(1408 + 2 * (t - 64), 1536) if limited else 1408
        active = (min(left + 2, 1536), 1536, 2558, 2560) if limited else original
        # World X is pinned eight pixels inside the viewport, retaining
        # its low byte. The scroll can push a stationary player here.
        x = max(1536, left + 8) * 256 + 112
        point = x, 700208, 376 if t == 64 else 0, 0, 0 if t == 64 else 0x200
        yield t, point, (left, 2560), active, request if limited else original, limited


def support(p, x, y):
    page = p.byte(0x7EE800 + 32 * (y >> 8) + (x >> 8))
    cell = p.word(0x7E2000 + page * 512 + 32 * ((y >> 4) & 15) + 2 * ((x >> 4) & 15))
    return p.byte((p.word(0xB92) + p.byte(0xB94) * 65536) + cell)


def start(image, route):
    x, y, left, top, upper = INITIAL[route]
    p = Window(image, db=0x86)
    p._ram = level(image, 7)._ram
    p.put(0x1F80, 7)  # Spare lives, unused during these visits.
    for i, mask in enumerate(read(image, 0x86EE20, 6)):
        p.put(0x7EFFC0 + i, mask)
    model = player_probe(image)
    for offset in range(0xA0):
        p.put(P + offset, model.byte(P + offset))
    # Idle entry on solid material, boots enabled. No movement,
    # contact or camera adjustments after this setup.
    p.put(0x1F99, 8)
    p.put(P, 1)
    p.put(P + 17, 0x62 if route == "before" else 0x22)
    p.put(P + 43, 4)
    p.put(P + 46, 0x3B)
    p.put(P + 47, 0)
    p.put(P + 94, 4)
    p.put(P + 4, x, 3)
    p.put(P + 7, y, 3)
    p.start(P)
    p.a = 0x26
    p.run(0x848F07)
    p.start(0)
    for address, value in zip((*SCROLL, *ACTIVE), (left, top, 1280, 1536, upper, 2560), strict=True):
        p.put(address, value, 2)
    p.run(0x80DDF1)
    p.p &= ~M
    p.run(0x818208, stop=(0x818220,))
    if route == "before":
        event, pointer, _ = catalog(image)[7]
        _insert(p, event, E + 16)
        p.put(E + 17, 2)
        p.put(E + 20, pointer & 65535, 2)
    return p


@unittest.skipUnless(os.environ.get("XSHARP_TEST_X1_KUWANGER_MOVIES"), "Requires both private user clips")
class KuwangerInputSources(unittest.TestCase):
    def test_rev1_movie_headers_and_input_runs(self):
        directory = Path(os.environ["XSHARP_TEST_X1_KUWANGER_MOVIES"])
        for name, checksum in MOVIES.items():
            movie = directory / f"Kuwanger Stage ({name} Iceless).bk2"
            self.assertEqual(sha256(movie.read_bytes()).hexdigest(), checksum)
            with ZipFile(movie) as archive:
                lines = archive.read("Header.txt").decode("utf-8-sig").splitlines()
                header = dict(s.split(" ", 1) for s in lines if s.strip())
                self.assertEqual((header["Core"], header["SHA1"].upper()),
                                 ("BSNESv115+", "C65216760BA99178100A10D98457CF11496C2097"))
                data = archive.read("Input Log.txt").decode("utf-8-sig").splitlines()
            self.assertEqual(len(data) - 3, 1341 if name == "before" else 1409)
            for t in range(1, LENGTH[name] + 1):
                raw = controls(name, t)
                expected = "".join(button if raw & bit else "." for button, bit in
                                   (("U", UP), ("D", 0), ("L", LEFT), ("R", RIGHT), ("s", 0), ("S", 0),
                                    ("Y", 0), ("B", JUMP), ("X", 0), ("A", DASH), ("l", 0), ("r", 0)))
                self.assertEqual(data[t + 1], f"|..|{expected}|", (name, t))


REPLAY = __name__ == "__main__" and sys.argv[1:] == ["--replay"]


@unittest.skipUnless(REPLAY and os.environ.get("XSHARP_TEST_ROM_X1"), "Requires --replay and approved X1 USA 1.0")
class KuwangerEntry(unittest.TestCase):
    def check_visits(self, p, route, path_rows, *, release=False):
        previous = INITIAL[route][2:4]
        hits = []
        clips = []
        for t, point, origin, active, request, hit in path_rows:
            key = route, t
            before = tuple(map(p.word, EDGES))
            trace, _ = visit(p, 0 if release and t >= 64 else controls(route, t))
            self.assertIn(0x80DDF1, trace, key)
            self.assertEqual(tuple(map(p.word, EDGES)), before, key)
            clips.extend([t] * trace.count(0x80E131))
            vx = (p.word(P + 26) ^ 32768) - 32768
            up = (p.word(P + 28) ^ 32768) - 32768
            self.assertEqual((*position(p), vx, up, p.word(P + 2)), point, key)
            self.assertEqual(tuple(map(p.word, SCROLL)), origin, key)
            self.assertEqual(tuple(map(p.word, (0x1E6A, 0x1E6C))), previous, key)
            self.assertEqual(tuple(map(p.word, ACTIVE)), active, key)
            # Continue at the type-2 event branch. The secondary
            # background and effect passes lie outside this comparison.
            p.run(0x80D2A0, stop=(0x80D2AD,), limit=3000)
            self.assertEqual(p.pc, 0x80D2AD, key)
            self.assertIn(0x80D3B1, p.trace, key)
            self.assertEqual(p.trace.count(0x81F708), 2 * hit, key)
            self.assertEqual(tuple(map(p.word, EDGES)), request, key)
            self.assertEqual(tuple(map(p.word, ACTIVE)), active, key)
            if hit:
                hits.append(t)
            previous = origin
        return hits, clips

    def test_inputs_through_the_rise_and_the_first_region_request(self):
        image = load_game("X1")
        for route in LENGTH:
            p = start(image, route)
            self.assertEqual(p.byte(0x1F7A), 7)
            cells, floor = (range(1504, 1681, 16), 2752) if route == "before" else (range(1568, 1617, 16), 880)
            for x in cells:
                self.assertEqual(support(p, x, floor), 0x3B, (route, x))
            hits, clips = self.check_visits(p, route, path(route))
            self.assertEqual(hits, list(range(63, 90)) if route == "before" else [])
            self.assertEqual(clips, [])

    def test_releasing_at_the_crossing_with_and_without_the_resident_marker(self):
        image = load_game("X1")
        for limited in (True, False):
            p = start(image, "before")
            # Confirm the three solid cells used by the managed control.
            for x in (1520, 1536, 1552):
                self.assertEqual(support(p, x, 2752), 0x3B)
                self.assertEqual(support(p, x, 2736), 0)
            if not limited:
                p.put(E + 16, 0)
            hits, clips = self.check_visits(p, "before", rest_path(limited), release=True)
            self.assertEqual(hits, list(range(63, 134)) if limited else [])
            self.assertEqual(clips, [125, 126, 127, 128] if limited else [])


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)
