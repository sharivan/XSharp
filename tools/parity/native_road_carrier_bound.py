"""Compare X1 Road Attacker carrier flight, stops and integer delivery requests."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x1_road_readers as road


DEST = asm.ROOT / "docs/parity/native-road-carrier-bound"
FILES = (
    "XSharp.Enemies.X1/Enemies/Functional/RoadAttackerCarrier.cs",
    "XSharp.Enemies.X1/Enemies/Functional/RoadAttacker.cs",
    "XSharp.Tests/IntroRoadDropTests.cs",
    "XSharp.Tests/RoadAttackerSpawnTests.cs", "XSharpShared/Math/Fixed/Geometry/Vector.cs",
    "XSharpShared/Engine/Consts.cs", "XSharp/Engine/X1TransferTiming.cs",
    "XSharp/Engine/Entities/Camera.cs", "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "tools/parity/native_probe.py", "tools/parity/native_placements.py", "tools/parity/annotated_routines.py",
    "tools/parity/native_checkpoints.py", "tools/parity/native_camera_preload.py", "tools/parity/native_layouts.py",
    "tools/parity/native_object_programs.py", "tools/parity/test_x1_stage_admission.py",
    "tools/parity/native_x1_stage_composition.py", "tools/parity/test_x1_bank81_effects.py",
    "tools/parity/test_x1_bank81_successors.py", "tools/parity/test_x1_bee_capacity.py",
    "tools/parity/test_x1_carrier_readers.py", "tools/parity/test_x1_bomb_slot_order.py",
    "tools/parity/test_x1_road_readers.py", "tools/parity/native_road_carrier_bound.py",
)
CS_NAME = "RoadCarrierBoundResearch.cs"
FILTER = "FullyQualifiedName~ResearchRoadCarrierBound"
CASES = ("carrier_flight", *(f"carrier_{name}" for name in road.BOUNDS))
COLUMNS = road.COLUMNS

FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class RoadCarrierBoundResearch
{
    const BindingFlags Fields = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

    [Theory]
    [InlineData("flight", 7040, 0)]
    [InlineData("lower_inside", 7042, -11)]
    [InlineData("lower_cross", 7041, -11)]
    [InlineData("upper_inside", 7486, 11)]
    [InlineData("upper_cross", 7487, 11)]
    [InlineData("upper_reduced", 7487, 11)]
    [InlineData("upper_actual", 7743, 11)]
    public void ResearchRoadCarrierBound(string scenario, int x, int horizontal)
    {
        bool active = scenario == "flight";
        Type type = typeof(RoadAttackerCarrier).Assembly.GetType("XSharp.Enemies.X1.RoadCarrierMotion", true)!;
        var motion = Activator.CreateInstance(type, Fields, null, [x, active ? 256 : 320], null)!;
        var advance = type.GetMethod("Advance", Fields)!;
        object signals = Activator.CreateInstance(advance.GetParameters()[7].ParameterType)!;
        int Read(string name) => Convert.ToInt32(type.GetField(name, Fields)!.GetValue(motion));
        T Property<T>(string name) => (T)type.GetProperty(name, Fields)!.GetValue(motion)!;
        void Put(string name, int value) => type.GetField(name, Fields)!.SetValue(motion, value);
        if (!active)
        {
            Put("Phase", 6);
            Put("Horizontal", horizontal);
            Put("TurnTimer", 2);
            Put("DropTimer", 2);
        }
        // The player X port is sampled only when choosing a direction.
        // Use the six observed native inputs at that cut. The callback
        // passes the two selector bits without replaying unrelated RNG.
        var draws = new Dictionary<int, (int mask, int player)>
        {
            [366] = (4, 7252),
            [467] = (4, 7401),
            [569] = (0, 7550),
            [771] = (6, 7673),
            [832] = (6, 7674),
            [893] = (0, 7673)
        };
        var rows = new List<int[]>();
        for (int age = active ? 237 : 1; age <= (active ? 1024 : 1); age++)
        {
            int selector = -1, px = -1, emitX = -1, emitY = -1;
            int Next()
            {
                Assert.Equal(-1, selector);
                selector = draws[age].mask;
                return selector;
            }
            void Emit(Vector origin)
            {
                Assert.Equal(-1, emitX);
                emitX = origin.X.Floor();
                emitY = origin.Y.Floor();
            }
            if (active && draws.TryGetValue(age, out var draw))
                px = draw.player;
            advance.Invoke(motion, [px, age % 2 == 0, (Func<int>)Next, (Action<Vector>)Emit,
                0, null, false, signals]);
            var position = Property<Vector>("Position");
            rows.Add([age, Read("Phase"), Read("TurnTimer"), Read("DropTimer"),
                position.X.RawValue >> 8, position.Y.RawValue >> 8, Read("Horizontal") * 32,
                Read("EngineTimer"), Property<bool>("EnginePulseRequested") ? 1 : 0,
                selector, px, emitX, emitY]);
        }
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            $"carrier_{scenario}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def controls(image):
    return {f"carrier_{name}": [road._row(road.controlled_step(image, *args), 1)]
            for name, args in road.BOUNDS.items()}


def native():
    image = asm.load_game("X1")
    return {"carrier_flight": road.highway_trace(image)[0], **controls(image)}


def _check(key, rows):
    full = key == "carrier_flight"
    visits.require_visits(rows, 788 if full else 1, len(COLUMNS), 237 if full else 1)
    prior = 0 if full else 6
    for row in rows:
        age, phase, turn, drop, x, y, vx, timer, pulse, draw, player, emit_x, emit_y = row
        if phase not in (2, 4, 6, 8) or min(turn, drop, x, y, timer) < 0 or pulse not in (0, 1):
            raise ValueError(f"Malformed carrier state at {age}")
        if prior == 4:
            if draw not in (0, 2, 4, 6) or player < 0:
                raise ValueError(f"Missing turn input at {age}")
        elif (draw, player) != (-1, -1):
            raise ValueError(f"Unexpected turn input at {age}")
        if prior == 8:
            if min(emit_x, emit_y) < 0:
                raise ValueError(f"Missing delivery coordinate at {age}")
        elif (emit_x, emit_y) != (-1, -1):
            raise ValueError(f"Unexpected delivery coordinate at {age}")
        prior = phase


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Unexpected flight scenarios")
    result = {}
    for key in CASES:
        baseline, measured = samples[key], observations[key]
        _check(key, baseline)
        _check(key, measured)
        if any(a[9:11] != b[9:11] for a, b in zip(baseline, measured)):
            raise ValueError("Unpaired turn inputs")
        changed = [(a, b) for a, b in zip(baseline, measured) if a != b]
        result[key] = dict(
            rows=len(baseline), differences=len(changed),
            firstAge=changed[0][0][0] if changed else None,
            lastAge=changed[-1][0][0] if changed else None,
            fields={column: sum(a[i] != b[i] for a, b in changed) for i, column in enumerate(COLUMNS)},
            firstNative=changed[0][0] if changed else [], firstManaged=changed[0][1] if changed else [],
            deliveries=[dict(age=a[0], native=a[-2:], managed=b[-2:])
                        for a, b in zip(baseline, measured) if a[11] != -1 or b[11] != -1])
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    flight = result["carrier_flight"]
    fields = flight["fields"]
    lines = [
        "# X1 Road Attacker carrier flight and delivery bounds", "",
        f"The stage $00 trial compares {flight['rows']} calls to the carrier's flight controller. "
        f"Horizontal position differs on {fields['x']} samples, velocity on "
        f"{fields['vx']} and requested vehicle X on {fields['emitX']}. "
        "See `comparison.json` for each field count and the first unequal sample in each trial.", "",
        "## First changed motion", "",
    ]
    if flight["differences"]:
        a, b = flight["firstNative"], flight["firstManaged"]
        lines.extend([f"At visit {a[0]} the ROM returns X={a[4]/256:.8g}, VX={a[6]/256:.8g}. "
                      f"XSharp returns X={b[4]/256:.8g}, VX={b[6]/256:.8g}. X is in pixels and VX is in pixels per visit.", ""])
    else:
        lines.extend(["The flight samples agree.", ""])
    lines.extend([
        "In $88:9719 with +$3A zero the upper test compares integer X minus 64 to $1E58 plus 256. "
        "The active camera ceiling is 7424, so reaching 7744 stores 7743. The lower store writes "
        "7040. Both stores stop the carrier and leave +$04 intact. Visits 885 and 893 retain "
        "fractions 0 and 3/8 respectively at the upper stop.", "",
        "In the measured RoadCarrierMotion.Advance, Step below four limits the entire fixed-point "
        "coordinate to 7040 through 7487⅞. This is a separate bound from the camera constraint "
        "with right edge 7680 requested in RoadAttackerCarrier. The motion method has no ceiling "
        "argument. Observe the requested position in the callback before any managed allocation.", "",
        "| Visit | Native request (X, Y) | XSharp request (X, Y) | Native X − XSharp X |",
        "| ---: | ---: | ---: | ---: |",
    ])
    for delivery in flight["deliveries"]:
        x, y = delivery["native"]
        u, v = delivery["managed"]
        lines.append(f"| {delivery['age']} | {x}, {y} | {u}, {v} | {x-u} |")
    lines.extend([
        "", "## Single-step controls", "",
        "These start at whole pixels during phase 6 on an odd tick. They supply the listed "
        "limit to the ROM only. The reduced 7168 ceiling tests the same integer stopping "
        "coordinate as the managed bound. It is an artificial input, outside the main trace.", "",
        "| Trial | Initial X | Initial VX | $1E58 | Native X | Native VX | XSharp X | XSharp VX |",
        "| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ])
    for name, (x, vx, limit) in road.BOUNDS.items():
        key = f"carrier_{name}"
        r, s = samples[key][0], observations[key][0]
        lines.append(f"| {name} | {x} | {vx/8:.8g} | {limit} | {r[4]/256:.8g} | {r[6]/256:.8g} | "
                     f"{s[4]/256:.8g} | {s[6]/256:.8g} |")
    lines.extend([
        "", "## Scope and reproduction", "",
        "A visit counts one supplied logic tick from an isolated highway setup. The native scanner "
        "admits marker 87 at $85:858B. Checkpoint 1 bounds, camera, player (6720, 432), stock "
        "equipment, the original foreground and a $1234 random seed are initial conditions. The "
        "player receives Right via the bounded movement path in test_x1_bomb_slot_order. Later "
        "coordinates come from player, terrain, camera and event updates. There is no continuous "
        "playthrough from stage start, hardware timing measurement or override of later positions.", "",
        "At visit 200 player X reaches 7008 and the event requests checkpoint 2 and horizontal "
        "camera limits 6976 and 7424. Allocation follows at 201. Two CPU-side BG2 transfers and "
        "a phase change precede flight at 237. The run ends after visit 1024, before the next "
        "projectile contact reaches $84:9D07. One earlier vehicle leaves by distance at 622. "
        "The carrier completion count stays zero.", "",
        "The .NET 9 fixture calls RoadCarrierMotion.Advance on its real state and supplies even "
        "ticks, the six observed turn inputs, zero completions and empty handoff signals. It "
        "checks the controller and its emission callback only. The native requests create real "
        "vehicles during the same ordinary actor sweep. The managed test does not exercise slot "
        "allocation, the player, the camera, the complete scene or rendering. Verification of a "
        "specific behavioral change still requires checking those integrations.", "",
        "Use the header in `native.csv` for both recordings. Positions and VX use 1/256 pixel "
        "with right and down positive. Player X and requested vehicle coordinates are integer "
        "pixels. The random field is a byte offset after masking with six. Unused inputs and "
        "requests are −1. The pulse column records the command branch only.", "",
        "Set `XSHARP_TEST_ROM_X1` for native replay. The fresh managed comparison requires .NET 9.", "",
        "```sh",
        "python -B tools/parity/native_road_carrier_bound.py",
        "python -B tools/parity/native_road_carrier_bound.py --compare-managed",
        "python -B -m unittest discover -s tools/parity -p test_native_road_carrier_bound.py",
        "```", "",
    ])
    docs = visits.pack(["X1"], FILES, CASES, observations, result, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([name, *r] for name in CASES for r in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
