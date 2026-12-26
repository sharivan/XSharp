"""Compare charged X3 Tornado Fang against the Hanging Rock response."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x3_bank01_successors as cpu


DEST = asm.ROOT / "docs/parity/native-fang-ricochet"
FILES = (
    "XSharp/Engine/Entities/Weapons/X3TornadoFangWeapon.cs", "XSharp/Engine/NativeTornadoFang.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs", "XSharp/Engine/Entities/Weapons/X3SpecialWeapon.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/EntityFactory.cs",
    "XSharp/Engine/Players/X3TornadoFangControl.cs", "XSharp/Engine/Players/X3TornadoFangData.g.cs",
    "XSharp/Engine/Players/X3WeaponHitboxes.cs", "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
    "XSharp.Enemies.X3/Enemies/Functional/HangingRock.cs", "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/ImportedFacingTests.cs", "XSharp.Tests/X3TornadoFangTests.cs",
    "tools/parity/test_x3_bank01_successors.py", "tools/parity/test_x3_frost_scan.py",
    "tools/parity/test_x3_frost_water.py", "tools/parity/native_fang_ricochet.py",
)
CONTACT = ("left25", "left27", "left28", "right25", "right27", "right28")
FORCED = {"detachLeft": "left25", "detachRight": "right25"}
CASES = (*CONTACT, *FORCED)
CS_NAME = "FangRicochetResearch.cs"
FILTER = "FullyQualifiedName~ResearchFangRicochet"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine.Sound;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Fang = XSharp.Engine.Entities.Weapons.X3TornadoFangWeapon;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class FangRicochetResearch
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    [Fact]
    public void ResearchFangRicochet()
    {
        var clock = typeof(BaseEngine).GetProperty("FrameCounter")!;
        var alive = typeof(Entity).GetProperty("Alive")!;
        var create = typeof(Sprite).GetMethod("CreateResources", Private)!;
        var hostType = typeof(CommonEnemyIntegrationTests);
        foreach (string key in new[] {"left25", "left27", "left28", "right25", "right27", "right28",
                                      "detachLeft", "detachRight"})
        {
            using var host = new CommonEnemyIntegrationTests();
            var engine = BaseEngine.Engine;
            var channel = new Mock<SoundChannel>(1f);
            channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
            void Set(string name, object value) => hostType.GetMethod("Set", Private)!.Invoke(host, [name, value]);
            Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
            Set("precachedSounds", new List<PrecachedSound> { new("Enemy Helmet Hit", "fixture") });
            Set("precachedSoundsByName", new Dictionary<string, int> { ["Enemy Helmet Hit"] = 0 });
            engine.Camera.Size = (256, 224);
            engine.Camera.SetOrigin((128, 128), false);
            Assert.Equal(new Vector(0, 0), engine.Camera.LeftTop);
            var player = (Player)hostType.GetMethod("Target", Private)!.Invoke(host, null)!;
            var prep = hostType.GetMethod("PrepareFacingSprite", Private)!;
            prep.MakeGenericMethod(typeof(Fang)).Invoke(host, ["X3 Tornado Fang", "Original", 42]);
            prep.MakeGenericMethod(typeof(HangingRock)).Invoke(host, ["GansekiCarrierRock", "Rock", 1]);
            bool right = key.StartsWith("right") || key == "detachRight";
            bool forced = key.StartsWith("detach");
            int distance = forced ? 25 : int.Parse(key[^2..]);
            Vector gun = (128 + (right ? -distance : distance), 118);
            var rock = engine.Entities.Create<HangingRock>().Target;
            rock.Origin = (128, 112);
            rock.Health = 5;
            alive.SetValue(rock, true);
            create.Invoke(rock, null);
            var shot = engine.Entities.Create<Fang>().Target;
            shot.PlayerOwner = player;
            shot.Charged = true;
            shot.Origin = gun;
            alive.SetValue(shot, true);
            create.Invoke(shot, null);
            var charge = (X3ChargedTornadoFangControl)typeof(Fang).GetField("charge", Private)!.GetValue(shot)!;
            charge.Begin(gun, right);
            charge.Step(gun, right, 12, true);
            charge.Step(gun, right, 12, true);
            typeof(Fang).GetMethod("Sync", Private)!.Invoke(shot, null);
            clock.SetValue(engine, 2L);
            int gate = forced ? -1 : shot.CanHit(rock) ? 1 : 0;
            if (forced) charge.Detach();
            else if (gate == 1) shot.Hit(rock);
            long deadline = (long)typeof(Fang).GetField("reflectionDeadline", Private)!.GetValue(shot)!;
            Assert.Equal(5, (int)rock.Health);
            List<int[]> lines = [];
            for (int t = 0; t <= 13; t++)
            {
                if (t != 0)
                {
                    clock.SetValue(engine, 2L + t);
                    charge.Step(gun, right, 12, true);
                }
                var s = charge.Snapshot;
                Assert.True(s.Alive);
                lines.Add([t, s.X - 128 * 256, s.Y - 112 * 256, s.Vx, -s.NativeVy, s.Age, s.GraphicsClock,
                           s.Attached ? 1 : 0, gate, checked((int)deadline)]);
            }
            string dest = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
            File.WriteAllText(Path.Combine(dest, key + ".json"), JsonSerializer.Serialize(lines));
        }
    }
}
"""

def native():
    return cpu.fang_runs(asm.load_game("X3"))


def _checked(samples, *, managed=False, forced=False):
    for row in visits.require_visits(samples, 14, 10 if managed else 8, 0):
        _, x, y, vx, vy, age, clock, attached = row[:8]
        if abs(x) > 0xFFFFFF or abs(y) > 0xFFFFFF or not (-32768 <= vx < 32768 and -32768 < vy <= 32768):
            raise ValueError("Invalid relative coordinate or velocity")
        if not (0 <= age <= 255 and 0 <= clock <= 255 and attached in (0, 1)):
            raise ValueError("Invalid sustain counter or attachment state")
        if managed:
            gate, deadline = row[8:]
            if (gate not in ((-1,) if forced else (0, 1)) or deadline < 0 or
                    (gate <= 0 and deadline != 0) or row[8:] != samples[0][8:]):
                raise ValueError("Invalid or changing contact receipt")
    return samples


def analyze(source, measured):
    if set(source) != set(CONTACT) or set(measured) != set(CASES):
        raise ValueError("Expected six original paths and eight managed controls")
    results = {}
    for name in CASES:
        control = name in FORCED
        key = FORCED.get(name, name)
        left = _checked(source[key])
        right = _checked(measured[name], managed=True, forced=control)
        if left[0][1:3] != right[0][1:3]:
            raise ValueError("Contact centers differ at t0")
        record = dict(source=key, explicitDetach=control, visits=len(left),
                      reflected=left[0][7] == 0, canHit=right[0][8], deadline=right[0][9])
        for part, start, end in (("position", 1, 3), ("velocity", 3, 5), ("clocks", 5, 7), ("attached", 7, 8)):
            mismatch = [i for i, (a, b) in enumerate(zip(left, right)) if a[start:end] != b[start:end]]
            first = None
            if mismatch:
                i = mismatch[0]
                first = dict(t=i, native=left[i][start:end], managed=right[i][start:end])
            record[part] = dict(different=len(mismatch), first=first)
        results[name] = record
    return results


def documents(samples, observations, hashes=None):
    results = analyze(samples, observations)
    count = sum(results[k]["visits"] for k in CONTACT)
    mismatches = sum(results[k]["position"]["different"] for k in CONTACT)
    disagree = sum(results[k]["attached"]["different"] for k in CONTACT)
    different = [k for k in CONTACT if results[k]["reflected"] != bool(results[k]["canHit"])]
    lines = []

    def first(row, part):
        where = row[part]["first"]
        return where["t"] if where else "–"

    def speed(row):
        return f"({row[3]}, {row[4]})"

    for name, result in results.items():
        left, right = samples[result["source"]], observations[name]
        gates = "manual" if result["explicitDetach"] else f"{int(result['reflected'])} / {result['canHit']}"
        lines.append(f"| {name} | {gates} | {result['deadline']} | {first(result, 'attached')} | "
                     f"{first(result, 'position')} | {first(result, 'clocks')} | "
                     f"{speed(left[1])} / {speed(right[1])} |")
    table = "\n".join(lines)
    message = f"""# X3 charged Tornado Fang against Hanging Rock

The six contact paths have **{count} paired visits**. The native reflection
response and managed CanHit gate differ in **{len(different)} of six cases**.
Attachment differs on {disagree} visits and position on {mismatches}.
Two explicit Detach controls reuse the same native contact rows and are
excluded from these totals.

The gate columns show the CPU reflection and XSharp CanHit results. The
deadline is the managed field immediately after the contact at frame 2.
First differences use t0 for the receiver response. A dash means no
difference in that field over the next thirteen weapon steps and t0.

| Case | Gate CPU / XSharp | Deadline | First attachment | First position | First clocks | t1 velocity CPU / XSharp |
| --- | --- | ---: | ---: | ---: | ---: | --- |
{table}

## Distinguishing acceptance from response

* At horizontal distances 25 and 27 the ROM runs $3C:AA18, which calls
  $04:CB74. Response $80 reaches $04:CFEF, writing weapon mode four and
  clearing the phase. The rock retains five HP. At distance 28 normal
  attachment continues. The CPU tests include a separate stage $06
  receiver with a one-pixel wider horizontal boundary.
* At the first detached update, $01:BF1B applies $01:8CA4 to positive
  $0300. Facing left sends the projectile right. Gravity changes
  the upward speed from 768 to 704 before motion. Age stays at two and
  the graphics request count at one. The last rectangle remains $BAEE.
* In the historical .NET run at distances 25 and 27, CanHit entered
  Hit and HangingRock.OnTakeDamage invoked Reflect. It left the drill
  attached with a deadline of 18, sixteen updates after frame 2.
  The retained carrier kept advancing its two clocks. The two paths
  at distance 28 remain attached on both sides.
* The manual cases bypass the receiver and invoke Detach directly.
  That call sets velocity immediately, whereas the CPU installs it on
  the next dispatch. At t1 both vertical components agree but XSharp
  moves along the facing direction. Compare both the charged Reflect
  branch and the sign in Detach when evaluating a change.

## Reproduction limits

1. Supply charge stock in a separate short control after an idle update.
   Allow the real player prepass and both weapon passes to run. The longer
   test in `test_x3_bank01_successors` independently admits ID $17 from
   held Shot on stage $01 at visit 142.
2. Relocate the player and camera to the stage $07 subtype-zero marker
   (1912,1864). Run the actual pose lookup and receiver initializer. The
   drill center is six pixels below the marker. Its hitbox has Y offset
   −6. Keep the gun fixed after contact and advance the weapon alone.
   This exercises controlled placements. No approach, camera route or
   continuous overlap is claimed.
3. The .NET 9 fixture uses historical prebuilt assemblies, in-memory
   sprite placeholders and a mock audio channel. Center the rock at
   (128,112). Initialize the production charge controller and call
   Step twice to match age two and pose 12. Use the actual weapon
   CanHit and Hit calls, then drive Step with a fixed gun and held
   input. The test isolates response from spawn, scene scheduling,
   repeated collision passes, damage to other actors and rendering.
4. Set `XSHARP_TEST_ROM_X3` and run
   `python -B tools/parity/native_fang_ricochet.py`. Use
   `--compare-managed` for a new managed execution. Include
   `--write` only to replace the recorded result.

CSV rows have no header. Both files store case, t, X and Y relative
to the support, VX, VY, age, upload count and attachment (1 or 0).
Position and velocity use 1/256 pixels with positive Y downward. Managed
rows append the initial CanHit gate (−1 for manual Detach) and deadline.
The two manual cases compare against left25 and right25 respectively.
"""
    docs = visits.pack(("X3",), FILES, CASES, observations, results, message, hashes)
    docs["native.csv"] = "".join(
        ",".join(map(str, (name, *row))) + "\n" for name in CONTACT for row in samples[name])
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
