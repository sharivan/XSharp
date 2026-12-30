"""B72. Hold X inside each Kuwanger lock while its camera limits converge.

Run this file with --replay, adding --dec29 to check the second managed
build. The native check uses only X1 USA 1.0. No movie is required.
"""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import load_game
from managed_clock_control import run_control
from managed_field_symbols import DEC29
from native_x1_stage_composition import _insert
from test_x1_iceless_camera import BAND, EFFECTIVE, SCROLL
from test_x1_kuwanger_locks import E, EDGES, WRITES, Records, catalog
from test_x1_kuwanger_regions_managed import LOAD, PREAMBLE, package


DECEMBER_29 = __name__ == "__main__" and sys.argv[1:] == ["--replay", "--dec29"]
REPLAY = __name__ == "__main__" and (sys.argv[1:] == ["--replay"] or DECEMBER_29)


# One controlled incoming window per stage 07 region. All scene limits
# are possible scroll origins, not the full viewport bounds. No movie.
START = (
    (0, 5888, 0, 0, 5888, 5888),
    (64, 5120, 0, 1024, 5120, 5120),
    (0, 5168, 0, 0, 5120, 5888),
    (1024, 5120, 1024, 1024, 4352, 5120),
    (1008, 5120, 0, 1024, 5120, 5120),
    (1064, 4352, 1024, 1280, 4352, 4352),
    (1024, 4392, 1024, 1024, 4352, 5120),
    (1408, 2560, 1280, 1536, 2560, 2560),
    (1536, 1600, 1536, 1536, 0, 2560),
    (1504, 1648, 1280, 1536, 0, 2560),
    (1280, 616, 1280, 1280, 0, 2560),
    (1320, 616, 1280, 1536, 0, 2560),
    (1280, 0, 1280, 1280, 0, 0),
    (1280, 40, 1280, 1280, 0, 2560),
)


def pose(p):
    return tuple(p.byte(a) + p.word(a + 1) * 256 for a in (0x0BAC, 0x0BAF))


def coordinates(event):
    return event.x * 256 + 69, event.y * 256 + 183


def visits(image, index, region):
    """Initialize a resident lock and an ordinary 128/96..128 camera."""
    event, pointer, _ = region
    p = Records(image, db=0x86)
    p.commands = []
    p.put(0x1F7A, 7)
    _insert(p, event, E)
    left, top, *active = START[index]
    for addr, value in zip((*SCROLL, *EFFECTIVE, *BAND),
                           (left, top, *active, 96, 128, 128, 128), strict=True):
        p.put(addr, value, 2)
    p.put(0x1E48, 1, 2)
    x, y = coordinates(event)
    p.put(0x0BAC, x, 3)
    p.put(0x0BAF, y, 3)
    p.put(0x0BCA, x // 256, 2)
    p.put(0x0BCC, y // 256, 2)
    # Phase zero establishes both movement caps ($80:DE47..DE4F)
    # and copies active limits into the four request words.
    p.run(0x80DDF1, hooks={0x80B5E6: lambda cpu: None}, stop=(0x80E159,), limit=1300)
    if (p.pc, p.word(0x1E48), p.word(0x1E52), p.word(0x1E54)) != (0x80DE28, 0x201, 2, 8):
        raise ValueError("Changed camera initialization")
    if tuple(map(p.word, (*EDGES, *EFFECTIVE, *SCROLL))) != (*active, *active, left, top):
        raise ValueError("Unexpected initial limits")
    for tick in range(80):
        x, y = pose(p)
        p.put(0x0BCA, x // 256, 2)
        p.put(0x0BCC, y // 256, 2)
        p.d = 0
        transfers = []
        p.run(0x80DDF1, hooks={0x80B5E6: lambda cpu: transfers.append(cpu.d)}, stop=(0x80E159,), limit=1300)
        if (p.pc, p.m, p.ix, p.db, p.s, p.d, transfers) != (0x80DE28, 8, 8, 0x86, 0x1FF, 0, [0x1E48]):
            raise ValueError(f"Unexpected camera return for region {index} visit {tick}")
        scroll = tuple(map(p.word, SCROLL))
        active = tuple(map(p.word, EFFECTIVE))
        previous = (p.word(0x1E6A), p.word(0x1E6C))
        if scroll != (p.word(0xB4), p.word(0xB6)):
            raise ValueError("Changed published scroll")
        p.commands = []
        p.run(0x80D3B1, limit=3000)
        if (p.pc, p.d, p.m, p.ix, p.s, p.db) != (0x80D3D1, 0x1DF8, 8, 8, 0x1FF, 0x86):
            raise ValueError("Unexpected event scan return")
        if p.commands != [(E, a, b) for a, b in WRITES[index]]:
            raise ValueError(f"Unexpected writes {p.commands}")
        if p.word(E + 4) != (pointer & 65535) or p.word(E) != 0x201:
            raise ValueError("Unexpected region retirement")
        yield (*pose(p), *scroll, *active, *map(p.word, EDGES), int(bool(p.commands)), *previous)


def prediction(event, index, *, indexed=True):
    """Stationary focus, no shake, fixed 128 by 96..128 follow band."""
    left, top, *active = START[index]
    x, y = coordinates(event)
    target_x, focus_y = x // 256 - 128, y // 256
    limits = active.copy()
    for axis, value in WRITES[index]:
        limits[axis] = value

    def move(value, target, low, high):
        step = max(-8, min(8, target - value))
        return max(low, min(high, value + step))

    for t in range(80):
        previous = left, top
        left = move(left, target_x, *active[:2])
        target_y = min(max(top, focus_y - 128), focus_y - 96)
        top = move(top, target_y, *active[2:])
        if t or not indexed:
            # Indexed callbacks preserve the old window on visit zero.
            # At the unindexed boundary the horizontal edges and the
            # opening bottom edge are allowed to advance immediately.
            for j, (limit, origin, delta) in enumerate(zip(
                    limits, (left, left, top, top),
                    (target_x - left, target_x - left, focus_y - top - 96, focus_y - top - 128), strict=True)):
                if not t and (j == 2 or (j == 3 and limit < active[j])):
                    continue
                if active[j] == limit:
                    continue
                # A closing edge is at most two pixels inside the view.
                # An opening edge can release when focus catches up.
                if j % 2:
                    active[j] = max(limit, origin - 2) if limit < origin else (
                        limit if -2 <= delta <= 0 else min(limit, origin + 2))
                else:
                    active[j] = min(limit, origin + 2) if limit > origin else (
                        limit if -2 <= delta <= 0 else max(limit, origin - 2))
        yield (x, y, left, top, *active, *limits, 1, *previous)


def records(build, regions, *, revision=None):
    yield from package(build, regions, revision=revision)
    for i, (event, _, rect) in enumerate(regions):
        yield " ".join(map(str, (*coordinates(event), *START[i], rect.left, rect.top)))


PROGRAM = PREAMBLE + r"""
var data = Enumerable.Range(0, 14).Select(_ => Read()).ToArray();
foreach (string policy in new[] { "slots", "ordinary", "tagged", "untagged" })
for (int i = 0; i < data.Length; ++i)
{
    bool original = policy is "slots" or "untagged";
""" + LOAD + r"""
    int[] cfg = data[i];
    int left = cfg[2], top = cfg[3];
    engine.CameraConstraintsBox = new Box(cfg[4], cfg[6], cfg[5] - cfg[4] + 256, cfg[7] - cfg[6] + 224);
    player.Origin = (FixedSingle.FromSubpixels(cfg[0]), FixedSingle.FromSubpixels(cfg[1]));
    player.UpdatePartition(true);
    var camera = engine.Camera;
    camera.FocusOn = player;
    camera.SetOrigin((left + 128, top + 128), false);
    camera.RestoreX1Follow(cfg[4], cfg[5], player.Origin.X.Floor(), (left, top),
        (cfg[6], cfg[7], player.Origin.Y.Floor()));
    var trigger = triggers.Single(c => c.Hitbox.Left == cfg[8] && c.Hitbox.Top == cfg[9]);
    if (trigger.X1RegionIndex != (original ? (byte?)i : null)) throw new InvalidOperationException("Wrong index");
    if (!trigger.Spawning && !trigger.Alive) trigger.Spawn();
    trigger.NotifySpawn();
    trigger.PostSpawn();
    trigger.UpdatePartition(true);
    if (policy == "tagged") trigger.X1RegionIndex = (byte)i;
    if (policy == "untagged") trigger.X1RegionIndex = null;
    int count = 0;
    trigger.ApplyLimitsEvent += (_, _) => count++;
    for (int tick = 0; tick < 80; ++tick)
    {
        player.UpdatePartition(true);
        count = 0;
        trigger.DoFrame();
        camera.PostThink();
        if (trigger.MarkedToRemove || !trigger.Alive) throw new InvalidDataException("Unexpected retirement");
        var edge = camera.FollowSnapshot;
        var bounds = engine.CameraConstraintsBox;
        Console.WriteLine($"STEP {policy} {i} {tick} {player.Origin.X.RawValue / 256} {player.Origin.Y.RawValue / 256} " +
            $"{camera.Left.Floor()} {camera.Top.Floor()} {edge.Left ?? bounds.Left.Floor()} " +
            $"{edge.Right ?? (bounds.Right.Floor() - 256)} {edge.Top?.Floor() ?? bounds.Top.Floor()} " +
            $"{(edge.Bottom?.Floor() ?? bounds.Bottom.Floor()) - 224} {bounds.Left.Floor()} " +
            $"{bounds.Right.Floor() - 256} {bounds.Top.Floor()} {bounds.Bottom.Floor() - 224} {count} " +
            $"{camera.PreviousScroll.X.Floor()} {camera.PreviousScroll.Y.Floor()}");
    }
}
"""


@unittest.skipUnless(REPLAY, "Run this file with --replay for 14 phase-zero entries and 1,120 follow visits")
class KuwangerConvergence(unittest.TestCase):
    def test_stationary_focus_with_all_four_active_and_requested_limits(self):
        image = load_game("X1")
        for i, region in enumerate(catalog(image)):
            pairs = zip(visits(image, i, region), prediction(region[0], i), strict=True)
            for tick, (observed, expected) in enumerate(pairs):
                self.assertEqual(observed, expected, (i, tick))

    @unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires a supported .NET 9 test build")
    def test_loader_policy_and_independent_index_controls(self):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        regions = catalog(load_game("X1"))
        inputs = records(build, regions, revision=DEC29 if DECEMBER_29 else None)
        self.check_rows(regions, run_control(build, PROGRAM, inputs))

    def check_rows(self, regions, lines):
        self.assertEqual(len(lines), 4480)
        rows = iter(lines)
        for policy in ("slots", "ordinary", "tagged", "untagged"):
            indexed = policy in ("slots", "tagged")
            changed, scroll, limits = set(), set(), set()
            for i, (event, _, _) in enumerate(regions):
                control = prediction(event, i, indexed=indexed)
                for tick, (expected, target) in enumerate(zip(control, prediction(event, i), strict=True)):
                    actual = next(rows).split()
                    self.assertEqual(actual[:4], ["STEP", policy, str(i), str(tick)])
                    observed = tuple(map(int, actual[4:]))
                    self.assertEqual(observed, expected, (policy, i, tick))
                    if observed != target:
                        changed.add((i, tick))
                    if observed[2:4] != target[2:4]:
                        scroll.add((i, tick))
                    if observed[4:8] != target[4:8]:
                        limits.add((i, tick))
            self.assertEqual(scroll, set() if indexed else {(6, t) for t in range(1, 9)})
            self.assertEqual((len(limits), len(changed)), (0, 0) if indexed else (20, 21))


if __name__ == "__main__":
    unittest.main(argv=[sys.argv[0]] if REPLAY else None)
