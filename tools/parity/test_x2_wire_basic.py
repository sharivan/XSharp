"""P04 and B90. Separate the orb reservation from the automatic transition and the hold."""

from copy import deepcopy
import csv
import json
import os
from pathlib import Path
import re
import unittest

from managed_clock_control import run_control
from managed_field_symbols import DEC29, SYMBOL_CHECK, documents, source_bytes
import native_x2_wire_basic as b


def receipt():
    return json.loads(b.DEST.with_suffix(".json").read_bytes())


class FirstHold(unittest.TestCase):
    def test_indirect_channels_and_refresh(self):
        phase = b.Phase(2005, 3300224544, False)
        costs = list(b.requests(phase))
        self.assertEqual(len(costs), 225)
        self.assertEqual(sum(cost == 88 for _, cost in costs), 6)
        self.assertEqual(costs[-1], (37*1324+223*1324+1064, 80))
        self.assertEqual([point for point, _ in costs[1:]], list(range(costs[1][0], costs[-1][0]+1, 1324)))
        visit = receipt()["visits"][12]
        self.assertEqual(visit["returned"]-visit["checks"][3], 78970+63*40+4088)
        self.assertEqual(visit["checks"][-1]-phase.at(2006).origin, 18952+14*40)

    def test_camera_columns_and_next_step(self):
        live, _, foreground, background, neither = receipt()["columns"]
        for altered in (foreground, background, neither):
            self.assertEqual(altered["rows"][1]["player"], live["rows"][2]["player"])
            self.assertEqual(sum(item[5] for item in live["layers"])-sum(item[5] for item in altered["layers"]),
                             28942*len(altered["suppressed"]))
        self.assertEqual([live["camera"]-r["camera"] for r in (foreground, background, neither)],
                         [31382, 31374, 62796])

    def test_reservation_without_queue_edit(self):
        active, absent, preset, clean = receipt()["bands"]
        self.assertEqual(active["visits"], absent["visits"])
        self.assertEqual(active["rows"][0][8], 600)
        self.assertEqual(preset["rows"][0][8], 489)
        for pair in ((active, absent), (preset, clean)):
            self.assertEqual(pair[0]["rows"][0][-1]-pair[1]["rows"][0][-1], 21650)
        for band in (active, preset):
            self.assertEqual(band["rows"][0][6], 64)

    def test_report_and_altered_controls(self):
        data = receipt()
        self.assertEqual(b.render(data), b.DEST.with_suffix(".md").read_text(encoding="utf-8"))
        for path in (("playback", "edges", 0, 3), ("playback", "players"), ("carries", 0, 1),
                     ("bands", 0, "rows", 2, 6), ("bands", 2, "rows", 2, 8), ("bands", 1, "visits", 2, 1),
                     ("columns", 1, "differences", 2, 0), ("columns", 3, "layers", 1, 5),
                     ("columns", 0, "rows", 1, "command"), ("columns", 4, "rows", 1, "calls"),
                     ("visits", 1, "queue", 0), ("visits", 3, "hdma"), ("visits", 8, "input", 2),
                     ("visits", 12, "checks", 3), ("visits", 12, "next_seed")):
            changed = deepcopy(data)
            parent = changed
            for name in path[:-1]:
                parent = parent[name]
            parent[path[-1]] += 1
            with self.subTest(path=path), self.assertRaises(ValueError):
                b.verify(changed)


def observations(name):
    text = source_bytes("XSharp.Tests/"+name+".cs", revision=DEC29).decode("utf-8-sig")
    rows = re.findall(r"\bnew\(((?:\d+L?|true|false)(?:,\s*(?:\d+L?|true|false)){12,16})\)", text)
    return [[int(item.strip().rstrip("L").replace("true", "1").replace("false", "0")) for item in row.split(",")]
            for row in rows]


@unittest.skipUnless(os.getenv("XSHARP_TEST_DEC29_BUILD"), "Requires the ec8ed7b1 source revision")
class PinnedHistory(unittest.TestCase):
    def test_independent_inputs_and_callbacks(self):
        data = receipt()
        visits = data["visits"]
        self.assertEqual([r["input"]+r["checks"] for r in visits], observations("X2SpriteSmallPoolTests"))
        observed = observations("X2WeatherHandlerTests")
        self.assertEqual([[r["checks"][3], *r["input"][4:7], r["next_seed"], *r["input"][10:12],
                           r["returned"], r["checks"][4]] for r in visits], [[r[0], *r[3:7], *r[10:14]] for r in observed])
        fixture = json.loads(source_bytes("XSharp.Tests/Fixtures/X2/basic-weather-source.json", revision=DEC29))
        self.assertEqual(fixture["scene_memory"]["sha256"], data["reference"]["scene_sha256"])
        self.assertEqual(fixture["movie_sha256"], data["reference"]["movie_sha256"])
        table = source_bytes("docs/parity/handoff-2026-12-27/metrics.csv", revision=DEC29)
        results = {r["field"]: r for r in csv.DictReader(table.decode("utf-8-sig").splitlines())
                   if r["movie"] == data["reference"]["movie"]}
        for field in ("position", "camera", "rng", "logicCounter", "imageTimer"):
            self.assertEqual(int(results[field]["first_difference"]), b.HOLD)
        self.assertEqual([int(results[key]["first_difference"]) for key in ("velocity", "health")], [2166, 2825])
        self.assertEqual(int(results["position"]["unavailable"]), 143)


def selected_input(p, phase, at):
    """Pass the state at $CF2F to a local component. Keep expanded inputs private."""
    h, v = b.position(phase, at)
    selected = {0xC4, 0x1F4F, 0x1FAD, 0x1FD1}
    for begin, end in ((0xE8, 0xEE), (0x8DF, 0x8EE), (0x9CB, 0xA57), (0xAE8, 0xB48),
                       (0x1E58, 0x1E80), (0x1F1F, 0x1F30)):
        selected.update(range(begin, end))
    for d in (0x916, 0x936):
        selected.update(range(d, d+24, 3))
    for d in range(0x1518, 0x1D18, 32):
        if p.byte(d):
            selected.update(range(d, d+32))
    selected.update(range(0x1D18, 0x1E18, 16))
    values = [p.display, at, h, v, int(not phase.odd), *b.queue(p)]
    for index in sorted(selected):
        if p.byte(index):
            values.extend([index, p.byte(index)])
    return " ".join(map(str, values))


SOURCES = (
    "XSharpShared/Engine/Parity/SnesNtscCpuClock.cs",
    "XSharp.Gameplay.X2/X2SpriteCommandClock.cs",
    "XSharp.Gameplay.X2/X2SpriteCommandClock.Task.cs",
    "XSharp.Gameplay.X2/X2SpritePreparationClock.cs",
    "XSharp.Gameplay.X2/X2SpritePreparationClock.SmallObjects.cs",
    "XSharp.Gameplay.X2/X2SpritePreparationClock.Weather.cs",
    "XSharp.Gameplay.X2/X2WeatherHandler.cs",
    "XSharp.Gameplay.X2/X2WeatherSelection.cs",
    "XSharp.Gameplay.X2/X2WeatherTransition.cs",
    "XSharp.Tests/X2SpriteSmallPoolTests.cs",
    "XSharp.Tests/X2WeatherHandlerTests.cs",
)


PROGRAM = r"""
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
#nullable disable
""" + SYMBOL_CHECK + r"""
#nullable enable

static void Word(byte[] bank, int offset, ushort value) =>
    BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(offset), value);

// Selector five, and an empty placement directory as used by the
// independent managed after-camera clock tests.
byte[] bounds = new byte[32768], events = new byte[32768];
Word(bounds, 0x6E5B + 8 * 5 + 2, 384);
Word(bounds, 0x6E5B + 8 * 5 + 6, 8191);
Word(events, 0x53D5, 0xD3F1);
Word(events, 0x53D7, 0xD3F2);
events[0x53F1] = 255;
while (Console.ReadLine() is string line)
{
    long[] argsIn = line.Split(' ').Select(long.Parse).ToArray();
    byte[] memory = new byte[8192];
    for (int j = 8; j < argsIn.Length; j += 2)
        memory[(int)argsIn[j]] = checked((byte)argsIn[j+1]);
    long start = argsIn[1];
    var clock = new SnesNtscCpuClock(start, (int)argsIn[2], (int)argsIn[3], argsIn[4] != 0);
    var queue = new X2WeatherQueueInput((ushort)argsIn[5], (byte)argsIn[6], (byte)argsIn[7]);
    try {
        var pass = X2SpriteCommandClock.PrepareAfterCamera(clock, memory, queue, bounds, events);
        var pool = pass.SmallObjects ?? throw new InvalidOperationException("Missing pool");
        var guard = pool.PaletteVisits.Single();
        var weather = pool.Weather ?? throw new InvalidOperationException("Missing weather");
        Console.WriteLine($"{argsIn[0]} {pool.PoolEntry} {guard.HandlerEntry} {guard.HandlerReturn} " +
            $"{pool.WeatherEntry} {clock.MasterCycles} {weather.HandlerReturn} {weather.NextSeed} " +
            $"{weather.IntrinsicMasterCycles} {pass.ListsEntry} {pass.Work.NmiEntry ?? 0}");
    } catch (Exception ex) {Console.WriteLine($"{argsIn[0]} ERR {ex.Message}");}
}
"""


def measured(build, records):
    records = [*documents(build, SOURCES, revision=DEC29), *records]
    return [list(map(int, r.split())) for r in run_control(build, PROGRAM, records, x2_gameplay=True)]


def expected(visit):
    sample = visit["sample"]
    return [sample, *visit["checks"], visit["returned"], visit["next_seed"], visit["cpu"],
            visit["lists"], 3300582028 if sample == b.CROSS else 0]


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR") and os.getenv("XSHARP_TEST_ROM_X2"),
                     "Requires the private USA image and Basic Movements recording")
class ContinuousClock(unittest.TestCase):
    def test_inputs_1_to_2008_and_controlled_variants(self):
        records = []

        def at_camera(p, phase, at):
            records.append(selected_input(p, phase, at))

        root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        data = b.evidence(b.moth.asm.load_game("X2"), root, observe=at_camera)
        self.assertEqual(data, receipt())
        build = os.getenv("XSHARP_TEST_DEC29_BUILD")
        if build:
            self.assertEqual(measured(build, records), [expected(r) for r in data["visits"]])


if __name__ == "__main__":
    unittest.main()
