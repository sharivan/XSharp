"""Compare X2 Wheel Gator arena admission and the second shoulder edge."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_gator_wave as cpu


DEST = asm.ROOT / "docs/parity/native-gator-wave"
FILES = ("XSharp/Engine/BaseEngine.cs", "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/EntityFactory.cs",
         "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
         "XSharp.Bosses.X2/Controllers/WheelGatorControl.cs", "XSharp.Bosses.X2/Controllers/WheelGatorArenaTerrain.cs",
         "XSharp.Bosses.X2/WheelGator.cs", "XSharp.Bosses.X2/WheelGatorArena.cs",
         "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Tests/X2WeaponDepartureTests.cs",
         "XSharp.Tests/X2SpecialWeaponSlotTests.cs", "XSharp.Tests/PlayerBusterChargeTests.cs",
         "XSharp.Tests/X2WheelGatorArenaTests.cs", "tests/XSharp.LevelSmoke/WheelGatorSmoke.cs",
         "tools/parity/native_probe.py", "tools/parity/test_x2_bank01_pickups.py",
         "tools/parity/test_x2_bank07_snail_entry.py", "tools/parity/test_x2_crab_rematch.py",
         "tools/parity/test_x2_gator_wave.py", "tools/parity/native_gator_wave.py")
SCHEDULE = {"approach": (204, 476), "crossing": (204, 146), "waiting": (204, 146),
            **{key: (680, 50) for key in cpu.EDGES}}
CASES = tuple(f"gator2-{key}" for key in SCHEDULE)
FIELDS = "t pressed delay cursor phase profile height256 velocity sample landing wave".split()
CS_NAME = "X2GatorWaveResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2GatorWave"
FIXTURE = r"""
using System.Buffers.Binary;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2GatorWaveResearch
{
    [Theory]
    [InlineData("approach", 204, 680)]
    [InlineData("crossing", 204, 350)]
    [InlineData("waiting", 204, 350)]
    [InlineData("held", 680, 730)]
    [InlineData("three", 680, 730)]
    [InlineData("four", 680, 730)]
    [InlineData("five", 680, 730)]
    [InlineData("swap", 680, 730)]
    public void ResearchX2GatorWave(string route, int start, int end)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        using var host = new LadderGapPhysicsTests();
        var player = (LadderGapPhysicsTests.Probe)typeof(LadderGapPhysicsTests)
            .GetMethod("PrepareX2Departure", hidden)!.Invoke(host, [BaseEngine.SpinWheelWeaponId])!;
        var engine = BaseEngine.Engine;
        var precached = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", hidden)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(WheelGator), typeof(WheelGatorArena), typeof(XSharp.Engine.Entities.HUD.HealthHUD) })
        {
            var entry = (PrecacheAction)Activator.CreateInstance(typeof(PrecacheAction),
                hidden | BindingFlags.Public, null, [type], null)!;
            typeof(PrecacheAction).GetProperty("Called")!.SetValue(entry, true);
            precached[type.AssemblyQualifiedName!] = entry;
        }
        var boss = engine.Entities.Create<WheelGator>().Target;
        var wave = engine.Entities.Create<WheelGatorArena>().Target;
        var think = typeof(WheelGatorArena).GetMethod("OnThink", hidden)!.CreateDelegate<Action>(wave);
        var heldInput = typeof(Player).GetMethod("PushKeys", hidden)!;
        var alive = typeof(Entity).GetProperty("Alive")!;
        var crossing = typeof(Player).GetProperty("CrossingBossDoor")!;
        var delay = typeof(WheelGatorArena).GetField("switchDelay", hidden)!;
        var request = typeof(WheelGatorArena).GetField("pendingWave", hidden)!;
        var cursor = typeof(WheelGatorControl.Arena).GetField("start", hidden)!;
        var age = typeof(WheelGatorControl.Arena).GetField("step", hidden)!;
        boss.Origin = wave.Origin = new Vector(3968, 1384);
        alive.SetValue(boss, route != "waiting");
        crossing.SetValue(player, route == "crossing");
        alive.SetValue(wave, true);
        typeof(WheelGatorArena).GetField("owner", hidden)!.SetValue(wave,
            engine.Entities.GetReferenceTo(boss));
        wave.Control.Advance();
        var landing = typeof(WheelGatorArena).GetMethod("LandingY", hidden)!
            .CreateDelegate<Func<Vector, int?>>(wave);
        var rows = new List<int[]>();
        var surface = new byte[128];
        var probe = new Vector(3867, 1492);
        for (int t = 204; t < end; t++)
        {
            if (t == 349)
            {
                alive.SetValue(boss, true);
                crossing.SetValue(player, false);
            }
            player.Origin = probe;
            Keys keys = t == 680 ? Keys.LWS : route switch
            {
                "held" when t > 680 && t < 688 => Keys.LWS,
                "three" when t == 683 => Keys.LWS,
                "four" when t == 684 => Keys.LWS,
                "five" when t == 685 => Keys.LWS,
                "swap" when t == 684 => Keys.RWS,
                _ => Keys.NONE
            };
            heldInput.Invoke(player, [keys]);
            if (t == 541) request.SetValue(wave, true);
            think();
            if (t < start) continue;
            int y = landing(probe) ?? 1492;
            if (route is not ("waiting" or "crossing") || t >= 349)
                Assert.Equal(y, player.Origin.Y.Floor());
            for (int i = 0; i < surface.Length; i++) surface[i] = wave.Sample(2 * i);
            var digest = SHA256.HashData(surface);
            int pressed = (player.PressedLWeaponSwitch ? 32 : 0) | (player.PressedRWeaponSwitch ? 16 : 0);
            var row = new List<int> { t, pressed, (int)delay.GetValue(wave)!,
                (int)cursor.GetValue(wave.Control)!, Convert.ToInt32(age.GetValue(wave.Control)) * 2,
                wave.Control.Profile, wave.Control.Height256, wave.Control.Velocity, wave.Sample(3867),
                y, wave.WaveActive ? 1 : 0 };
            for (int i = 0; i < 32; i += 4)
                row.Add(BinaryPrimitives.ReadInt32LittleEndian(digest.AsSpan(i)));
            rows.Add(row.ToArray());
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"gator2-{route}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return {f"gator2-{key}": rows for key, rows in cpu.samples(asm.load_game("X2")).items()}


def _checked(case, rows):
    key = case.removeprefix("gator2-")
    first, count = SCHEDULE[key]
    visits.require_visits(rows, count, len(FIELDS) + 8, first=first)
    for row in rows:
        t, pressed, delay, cursor, phase, profile, height, velocity, sample, landing, wave = row[:len(FIELDS)]
        if (pressed != cpu.raw(key, t) & ~cpu.raw(key, t - 1) or not 0 <= delay <= 4 or cursor not in range(0, 128, 2)
                or phase not in range(2, 21, 2) or not 0 <= profile <= 5 or not 0 <= height < 1 << 24
                or not -32768 <= velocity < 32768 or not 0 <= sample <= 255 or not 1280 <= landing < 1536
                or wave not in (0, 1) or any(not -(1 << 31) <= x < 1 << 31 for x in row[len(FIELDS):])):
            raise ValueError(f"Inconsistent {case} sample at {t}")
    return rows


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete Wheel Gator cases")
    report = {}
    for case in CASES:
        cpu_rows, host = _checked(case, samples[case]), _checked(case, measured[case])
        pairs = list(zip(cpu_rows, host, strict=True))
        different = {name: sum(a[i] != b[i] for a, b in pairs) for i, name in enumerate(FIELDS)}
        different["ring"] = sum(a[len(FIELDS):] != b[len(FIELDS):] for a, b in pairs)
        first = next((a[0] for a, b in pairs if a != b), None)
        changed_y = [a[0] for a, b in pairs if a[9] != b[9]]
        report[case] = dict(count=len(pairs), changedRows=sum(a != b for a, b in pairs), first=first,
                            firstLanding=changed_y[0] if changed_y else None, different=different)
    return report


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table = []
    for case, result in report.items():
        first = result["first"]
        table.append(f"| {case} | {result['count']} | {result['changedRows']} | "
                     f"{first if first is not None else 'none'} | {result['different']['ring']} | "
                     f"{result['different']['landing']} |")
    changes = "\n".join(table)
    points = []
    for key, t in (("approach", 349), ("crossing", 349), ("waiting", 349),
                   ("four", 680), ("four", 684), ("four", 705), ("swap", 705)):
        case = f"gator2-{key}"
        i = t - SCHEDULE[key][0]
        a, b = samples[case][i], measured[case][i]
        pair = lambda n: f"{a[n]} / {b[n]}"
        points.append(f"| {key} | {t} | {pair(2)} | {pair(3)} | {pair(6)} | {pair(8)} | {pair(9)} |")
    landmarks = "\n".join(points)
    text = f"""# X2 Wheel Gator arena and shoulder timing

The stage 08 checkpoint 3 CPU run first reaches the arena service on gameplay
pass 203. The first movement is on 204, while the final door still owns the
player. Admission follows on 349. Both the door and the arena run before the
body on that pass. See [door](../native-code/x2/x2-pool-f59a-07.md),
[oscillator](../native-code/x2/x2-wheel-gator.md) and
[body](../native-code/x2/x2-actor-3c.md) for the instruction listings.

## Measured branches

The .NET fixture drives `WheelGatorArena.OnThink` with a real player and boss
from a device-free host. It initializes the control once, as in `OnSpawn`.
The **approach** control gives it every subsequent native service visit. The
**crossing** case sets only the player's crossing flag and the **waiting** case
keeps only the owner inactive. Each gate is released before the call on 349.
These are controlled schedules. No XSharp level or game movie is played here.

| Case | Passes | Different rows | First difference | Ring differences | Landing differences |
| --- | ---: | ---: | ---: | ---: | ---: |
{changes}

Each pair below reads CPU / managed. Height is the oscillator in units of 1/256
pixel. The ring sample is an unsigned byte. The probe at (3867,1492) tests the
same projected landing independently of whether the host permits movement.
The CPU route's actual player Y agrees with this projection from 293 onward
through the measured switch paths. The full checkpoint test verifies this
separately. WheelGatorSmoke expected Y=1472 at the time of this comparison.
The [current room test](../x2-gator-room.md) checks Y=1469 on admission.

| Case | Pass | Delay | Cursor | Height | Sample | Landing Y |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
{landmarks}

## Order and controls

- The CPU initializes the arena at 203. Its first two motions each start at
  speed 48 and subtract three. Keep the phase changes at both 204 and 205.
- On 540 the arena runs before the boss requests a pulse. Present that request
  to the arena on 541. The control changes to profile zero on 604.
- After this aligned prefix, press L on 680. **held** holds it through 687.
  **three**, **four** and **five** release it immediately and press it again
  on 683, 684 or 685 respectively. **swap** uses R on 684 as its second edge.
- The native player checks the switch delay at `$08:BECC`. A countdown of
  one becomes zero with an immediate return. The later `$05:863D` gate can
  consume that same pass's pressed bits and reset the delay to four. Player Y
  correction still runs. In the measured host, the arena checks its local
  delay before decrementing. Track the earlier player visit separately, since
  omitting one countdown also changes eligibility.

## Reproduction and limits

From the repository root, supply the configured original X2 USA image and run
`python -B tools/parity/test_x2_gator_wave.py` for the complete CP3 path. It
uses the decoded foreground, HP 16 and seed $634B. Pass zero starts at the first
normal $D2=4 visit. Hold Right on 20 through 97 inclusive, then leave movement
neutral. The test models task boundaries, video queue consumption, NTSC status
and an idle coprocessor. It retains CPU writes to the 128 wave bytes and uses
blank device output for the presentation copy. No pixels or VBlank duration
are inferred.

`python -B tools/parity/native_gator_wave.py` checks a shorter paired service
replay against the recorded managed rows. Use `--compare-managed` to run a
fresh .NET comparison. The CPU checkpoint test checks each reduced row against
the player and arena calls, with projection and request timing as above.
The fixture supplies mapped shoulder inputs and the observed request visit.
It excludes host physics, asset loading, boss decisions and rendering.

The columns of [managed.csv](managed.csv) are case, {', '.join(FIELDS)}, then
eight signed little-endian words from SHA-256 over the 128 logical samples
ordered left to right. Each corresponds to two adjacent pixels. The phase is
the native byte offset or twice the managed step index. The wave column means
a request is outstanding when the arena returns. [comparison.json](comparison.json)
binds this measurement to its source inputs and the cartridge revision."""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
