"""B37/B38. Compare the 999a448e packaged Slidame placement with the CPU trajectories."""
import os
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from managed_clock_control import run_control
from annotated_routines import ROOT
from managed_field_symbols import SYMBOL_CHECK, documents, source_bytes
from test_x2_slidame_closure import CASES, ROWS, player, positions, row_after
from test_x2_slidame_managed import SOURCES


def records(build):
    for level in ("00", "09"):
        name = f"XSharp.LevelSandbox/Assets/Levels/X2/{level}.xlevel"
        if (ROOT / name).read_bytes() != source_bytes(name):
            raise ValueError("Wrong stage package " + level)
    yield from documents(build, (*SOURCES,
                                 "XSharp/Engine/Entities/Effects/WallSlideEffect.cs",
                                 "XSharp/Engine/Graphics/SpriteSheet.cs"))
    yield str(ROOT)


PROGRAM = r"""
#nullable disable
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
var suite = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true);
AppContext.SetData("APP_CONTEXT_BASE_DIRECTORY", Console.ReadLine() + Path.DirectorySeparatorChar);
var open = suite.GetMethod("LoadSlidamePlacement", instance);
var tick = suite.GetMethod("StepSlidamePlayer", instance);
var fall = suite.GetMethod("FallAtX2Encounter", hidden);
var armed = typeof(Sprite).GetField("breakable", instance);
int Q(FixedSingle value)
{
    if (value.RawValue % 256 != 0)
        throw new InvalidOperationException("Subpixel precision mismatch");
    return value.RawValue / 256;
}
string Front(BaseEngine engine, Sprite body)
{
    var rows = new List<string>();
    foreach (Sprite sprite in engine.Entities.OfType<Sprite>())
    {
        if (!sprite.Alive || sprite.MarkedToRemove)
            continue;
        var type = sprite.GetType();
        int kind, visible = 0;
        if (sprite == body) kind = 0;
        else if (type.Name == "SlidameSideDevice") kind = 1;
        else if (type.Name == "SlidameField")
        {
            kind = 2 + (int)type.GetProperty("FieldType", instance).GetValue(sprite);
            visible = (bool)type.GetField("contactVisible", instance).GetValue(sprite) ? 1 : 0;
        }
        else continue;
        rows.Add($"{kind},{Q(sprite.Origin.X)},{Q(sprite.Origin.Y)},{visible}");
    }
    return string.Join(" ", rows);
}

void Run(int index, int dx, int dy, int wall, int crush, string mode)
{
    using var fixture = (IDisposable)Activator.CreateInstance(suite);
    var setup = (System.Runtime.CompilerServices.ITuple)open.Invoke(fixture, [index]);
    var engine = (BaseEngine)suite.GetField("engine", instance).GetValue(fixture);
    var body = (Sprite)setup[0];
    var player = (Player)setup[1];
    // Probe.Prepare does not register a sequence for the optional wall effect.
    // Supply an empty, non-colliding duration in the in-memory test fixture.
    if (mode == "side")
        engine.GetSpriteSheetByName("X Effects").AddFrameSquence("WallSlideEffect")
            .AddFrame(new Box(0, 0, 8, 8), Box.EMPTY_BOX, 1, false);
    var marker = body.PixelOrigin;
    engine.Camera.LeftTop = marker - (128, 112);
    fall.Invoke(null, [player, marker + (dx, dy), Direction.LEFT]);
    player.Health = 16;
    // Probe.Prepare sets Alive directly, bypassing Sprite.OnSpawn.
    if (mode != "fixture")
        player.GetType().GetMethod("EnableDamage", instance).Invoke(player, []);
    int first = index == 40 ? 115 : 51;
    int t = 0;
    void Log(string stage) => Console.WriteLine($"CRUSH {stage} {index} {mode} {t} {Q(player.Origin.X)} " +
        $"{Q(player.Origin.Y)} {Q(player.ControllerVelocity.X)} {Q(player.ControllerVelocity.Y)} " +
        $"{player.State} {player.Health.Floor()} {player.Freezed} {armed.GetValue(player)}");
    player.HealthChangedEvent += (_, hp) => { if (hp <= 0) Log("health"); };
    int last = mode == "side" ? wall + 44 : mode == "survive" ? crush + 25 : crush + 3;
    for (; t <= last; t++)
    {
        Keys input = Keys.NONE;
        if (mode == "survive")
        {
            int walk = index == 40 ? 241 : 6;
            int down = index == 40 ? 253 : index == 55 ? 53 : 47;
            input = t < walk ? Keys.NONE : t < down ? Keys.RIGHT : t < down + 44 ? Keys.DOWN : Keys.NONE;
        }
        else if (mode == "side")
            input = t <= wall ? Keys.NONE : Keys.LEFT | Keys.JUMP;
        else if (t == crush && mode != "idle")
            input = Keys.JUMP;
        else if (t == crush + 1 || t == crush + 3)
            input = Keys.JUMP;
        // The encounter fixture always advances actors. Mirror the player-only
        // branch of BaseEngine.cs:2613 after a lethal contact.
        if (player.Freezed && !engine.FreezingSprites)
        {
            suite.GetMethod("SetSlidameFrame", instance).Invoke(fixture, [first + t]);
            player.GetType().GetMethod("Tick", instance).Invoke(player, [input, true]);
        }
        else
            tick.Invoke(fixture, [body, player, first + t, input]);
        Log("after");
        Console.WriteLine($"BODY {index} {t} {mode} {Front(engine, body)}");
        if (mode == "jump" || mode == "survive")
        {
            if (t >= crush - 111)
            {
                var fg = engine.World.ForegroundLayout;
                foreach (int row in new[] { -208, -112, -16, 16, 32 })
                {
                    var ids = Enumerable.Range(-6, 12).Select(column => fg.GetMapAtCell(
                        (marker.Y.Floor() + row) >> 4, (marker.X.Floor() >> 4) + column)?.ID ?? -1);
                    Console.WriteLine($"SPAN {index} {mode} {t} {row} {string.Join(",", ids)}");
                }
            }
        }
    }
}
foreach (string mode in new[] { "jump", "survive" })
{
    Run(40, -40, 31, 280, 360, mode);
    Run(55, -40, 15, 259, 339, mode);
    Run(56,   0, 63, 289, 290, mode);
}
Run(40, -40, 31, 280, 360, "side");
Run(55, -40, 15, 259, 339, "side");
Run(40, -40, 31, 280, 360, "fixture");
Run(40, -40, 31, 280, 360, "idle");
"""


def motion(case, mode, t):
    x, y, vx, vy, state, hp = player(case, mode, t)
    if mode == "side" and 4 <= t - case.first <= 23:
        # The CPU retains action 06 through the rising animation.
        state = "GOING_UP"
    if mode == "fixture" and t > case.crush:
        # This negative control has zero HP but was never armed for Break().
        age = t - case.crush
        y -= 1299
        if age == 1:
            vy, state = -1299, "JUMP"
        else:
            y += 64 if age == 2 else 192
            vy, state = 64 * (age - 1), "FALL"
    if mode != "fixture" and hp == 0:
        vy, state = 0, "DYING"
    return x, y, vx, vy, state, hp, state == "DYING", mode != "fixture"


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires the 999a448e test build and .NET 9")
class ManagedSlidameClosure(unittest.TestCase):
    def test_head_devices_fields_foreground_and_player(self):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        players, actors, spans, lethal = {}, {}, {}, {}
        for line in run_control(build, PROGRAM, records(build)):
            data = line.split()
            if not data:
                continue
            if data[0] == "CRUSH":
                _, stage, index, mode, t, x, y, vx, vy, state, hp, frozen, armed = data
                key = int(index), mode, int(t)
                table = lethal if stage == "health" else players
                self.assertIn(stage, ("health", "after"))
                self.assertNotIn(key, table)
                table[key] = (int(x), int(y), int(vx), int(vy), state, int(hp), frozen == "True", armed == "True")
            if data[0] == "BODY":
                _, index, t, mode, *rows = data
                key = int(index), mode, int(t)
                self.assertNotIn(key, actors)
                actors[key] = tuple(sorted(tuple(map(int, row.split(","))) for row in rows))
            if data[0] == "SPAN":
                _, index, mode, t, row, ids = data
                key = int(index), mode, int(t), int(row)
                self.assertNotIn(key, spans)
                spans[key] = tuple(map(int, ids.split(",")))

        self.assertEqual((len(players), len(actors), len(spans), len(lethal)), (3425, 3425, 3780, 5))
        for case in CASES:
            index = case.marker
            ends = {"jump": case.crush + 3, "survive": case.parked}
            if case.layout:
                ends["side"] = case.first + 44
            if index == 40:
                ends.update(fixture=case.crush + 3, idle=case.crush + 3)
            initial = {}
            for mode, end in ends.items():
                if mode in ("jump", "idle", "fixture"):
                    key = index, mode, case.crush
                    self.assertEqual(lethal[key], (*player(case, mode, case.crush), False, mode != "fixture"), key)
                for t in range(end + 1):
                    key = index, mode, t
                    self.assertEqual(players[key], motion(case, mode, t), key)
                    live = min(t, case.crush) if mode in ("jump", "idle") else t
                    self.assertEqual(actors[key], positions(case, live), key)
                    release = case.crush - 111
                    if mode in ("jump", "survive") and t >= release:
                        for row in ROWS:
                            cells = spans[*key, row]
                            self.assertEqual(len(cells), 12, key)
                            if t == release and mode == "jump":
                                initial[row] = cells
                            expected = row_after(case, initial[row], row, live - release)
                            self.assertEqual(cells, expected, (*key, row))


if __name__ == "__main__":
    unittest.main()
