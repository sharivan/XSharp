"""Compare X3 Parasitic Bomb carrier motion and target order with XSharp."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x3_weapon_pool_gaps as cpu


DEST = asm.ROOT / "docs/parity/native-bomb-seek"
FILES = (
    "XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs", "XSharp/Engine/NativeParasiticBomb.cs",
    "XSharp/Engine/Entities/Weapons/X3RideArmorShotControl.cs", "XSharp/Engine/Entities/Weapons/X3WeaponArea.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/EntityFactory.cs",
    "XSharp/Engine/Players/X3GravityWellData.g.cs", "XSharpShared/Engine/Enemies/Native/NativeAim32.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs", "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/ImportedFacingTests.cs", "XSharp.Tests/ParasiticBombTests.cs",
    "tools/parity/test_x3_weapon_pool_gaps.py", "tools/parity/native_bomb_seek.py",
)
PATHS = ("empty", "single", "later", "farFirst", "nearFirst", "retired", "coincident")
CASES = (*PATHS, "seekLifetime", "anchorLifetime")
CS_NAME = "BombSeekResearch.cs"
FILTER = "FullyQualifiedName~ResearchBombSeek"
FIXTURE = r"""
using System.Buffers.Binary;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Bomb = XSharp.Engine.Entities.Weapons.X3ParasiticBombWeapon;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class BombSeekResearch
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    public sealed class Receiver : Enemy
    {
        public bool Anchor;
        public override BombReaction ParasiticBombReaction => Anchor ? BombReaction.Anchor : BombReaction.Seek;
    }

    static byte[] Program()
    {
        // Synthetic pose timing. Only the switch at update 27 is relevant.
        byte[] data = new byte[496];
        data[2] = 0x20;
        data[4] = 0x30;
        data[0x20] = 27;
        data[0x23] = 1;
        data[0x24] = 128;
        data[0x30] = 255;
        // Reuse the two signed movement tables already compiled into XSharp.
        var tables = typeof(BaseEngine).Assembly.GetType("XSharp.Engine.Players.X3GravityWellData", true)!;
        int offset = 240;
        foreach (string name in new[] {"Pull", "Speeds"})
        {
            var words = (short[])tables.GetField(name, BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!;
            foreach (short value in words)
            {
                BinaryPrimitives.WriteInt16LittleEndian(data.AsSpan(offset), value);
                offset += 2;
            }
        }
        Assert.Equal(data.Length, offset);
        return data;
    }

    [Fact]
    public void ResearchBombSeek()
    {
        var clock = typeof(BaseEngine).GetProperty("FrameCounter")!;
        var alive = typeof(Entity).GetProperty("Alive")!;
        var think = typeof(Bomb).GetMethod("OnThink", Private)!;
        var target = typeof(Bomb).GetField("target", Private)!;
        var hostType = typeof(CommonEnemyIntegrationTests);
        foreach (string key in new[] {"empty", "single", "later", "farFirst", "nearFirst", "retired",
                                      "coincident", "seekLifetime", "anchorLifetime"})
        {
            using var host = new CommonEnemyIntegrationTests();
            var engine = BaseEngine.Engine;
            engine.Camera.Size = (256, 224);
            engine.Camera.SetOrigin((128, 128), false);
            Assert.Equal(new Vector(0, 0), engine.Camera.LeftTop);
            var player = (Player)hostType.GetMethod("Target", Private)!.Invoke(host, null)!;
            var prep = hostType.GetMethod("PrepareFacingSprite", Private)!;
            prep.MakeGenericMethod(typeof(Bomb)).Invoke(host, ["X3 Parasitic Bomb", "Original", 1]);
            prep.MakeGenericMethod(typeof(Receiver)).Invoke(host, ["Probe", "Original", 1]);
            typeof(BaseEngine).GetField("bombProgram", Private)!.SetValue(engine, Program());
            clock.SetValue(engine, 0L);
            Receiver Make(Vector origin, bool live)
            {
                var r = engine.Entities.Create<Receiver>().Target;
                r.Origin = origin;
                r.Health = 8;
                alive.SetValue(r, live);
                return r;
            }
            var captive = Make((128, 112), true);
            bool expiry = key.EndsWith("Lifetime");
            captive.Anchor = key == "anchorLifetime";
            var first = Make(key == "nearFirst" ? (144, 112) : (208, 144), !expiry && key != "empty" && key != "later");
            var second = Make(key == "nearFirst" || key == "coincident" ? (208, 144) : (144, 112),
                              key == "farFirst" || key == "nearFirst" || key == "coincident");
            Assert.True(first.Index < second.Index);
            var shot = engine.Entities.Create<Bomb>().Target;
            shot.PlayerOwner = player;
            shot.Origin = captive.Origin;
            shot.Velocity = (3, 0);
            alive.SetValue(shot, true);
            typeof(Sprite).GetMethod("CreateResources", Private)!.Invoke(shot, null);
            Assert.True((bool)typeof(Bomb).GetMethod("TryAttach", Private)!.Invoke(shot, [captive])!);
            List<int[]> lines = [];
            for (int n = 1; n <= (expiry ? 280 : 39); n++)
            {
                int t = n - 27;
                if (t == 5 && key == "later") alive.SetValue(first, true);
                if (t == 7 && key == "retired")
                {
                    alive.SetValue(first, false);
                    alive.SetValue(second, true);
                }
                clock.SetValue(engine, (long)n);
                think.Invoke(shot, null);
                if (expiry)
                {
                    if (!shot.MarkedToRemove) continue;
                    lines.Add([t]);
                    break;
                }
                Assert.False(shot.MarkedToRemove);
                if (t < 0) continue;
                var chosen = (EntityReference<Enemy>?) target.GetValue(shot);
                int index = chosen?.Target == first ? 1 : chosen?.Target == second ? 2 : 0;
                lines.Add([t, shot.Origin.X.RawValue >> 8, shot.Origin.Y.RawValue >> 8,
                           shot.Velocity.X.RawValue >> 8, shot.Velocity.Y.RawValue >> 8, index]);
            }
            Assert.Equal(expiry ? 1 : 13, lines.Count);
            string dest = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
            File.WriteAllText(Path.Combine(dest, key + ".json"), JsonSerializer.Serialize(lines));
        }
    }
}
"""

def native():
    image = asm.load_game("X3")
    return {**cpu.seek_runs(image), "seekLifetime": [[cpu.lifetime(image, 6)]],
            "anchorLifetime": [[cpu.lifetime(image, 14)]]}


def _checked(rows):
    for _, x, y, vx, vy, lock in visits.require_visits(rows, 13, 6, 0):
        if not (0 <= x <= 0xFFFFFF and 0 <= y <= 0xFFFFFF):
            raise ValueError("Coordinates must fit unsigned 16.8")
        if not (-32768 <= vx < 32768 and -32768 < vy <= 32768):
            raise ValueError("Unexpected signed 8.8 speed")
        if lock not in (0, 1, 2):
            raise ValueError("Unexpected target index")
    return rows


def _expiry(rows):
    if len(rows) != 1 or len(rows[0]) != 1 or type(rows[0][0]) is not int or not 1 <= rows[0][0] <= 255:
        raise ValueError("Expected one positive termination visit")
    return rows[0][0]


def analyze(source, measured):
    if set(source) != set(CASES) or set(measured) != set(CASES):
        raise ValueError("Expected seven target paths and two lifetimes")
    result = {}
    for case in CASES:
        if case not in PATHS:
            t, u = _expiry(source[case]), _expiry(measured[case])
            result[case] = dict(native=t, managed=u, difference=u - t)
            continue
        left, right = _checked(source[case]), _checked(measured[case])
        record = {"visits": len(left)}
        for key, start, end in (("position", 1, 3), ("velocity", 3, 5), ("target", 5, 6)):
            mismatch = [i for i, (a, b) in enumerate(zip(left, right)) if a[start:end] != b[start:end]]
            first = None
            if mismatch:
                i = mismatch[0]
                first = dict(t=i, native=left[i][start:end], managed=right[i][start:end])
            record[key] = dict(different=len(mismatch), first=first)
        for name, rows in (("native", left), ("managed", right)):
            record[name] = [[r[0], r[5]] for i, r in enumerate(rows) if i == 0 or rows[i - 1][5] != r[5]]
        result[case] = record
    return result


def documents(samples, observations, hashes=None):
    out = analyze(samples, observations)
    count = sum(out[k]["visits"] for k in PATHS)

    def changes(key):
        return sum(out[k][key]["different"] for k in PATHS)

    def labels(row, side):
        return ", ".join(f"{t}→{slot}" for t, slot in row[side])

    def start(row, field):
        first = row[field]["first"]
        return first["t"] if first else "–"

    def state(side, case, t):
        x, y, vx, vy, target = side[case][t][1:]
        return f"({x}, {y}), ({vx}, {vy}), {target}"

    lines = []
    for case in PATHS:
        row = out[case]
        lines.append(f"| {case} | {labels(row, 'native')} | {labels(row, 'managed')} | "
                     f"{start(row, 'position')} | {start(row, 'velocity')} | {start(row, 'target')} |")
    table = "\n".join(lines)
    checkpoints = "\n".join(
        f"| {key} | {t} | {state(samples, key, t)} | {state(observations, key, t)} |"
        for key, t in (("empty", 1), ("empty", 4), ("empty", 5), ("farFirst", 4),
                       ("nearFirst", 4), ("retired", 8), ("later", 8)))
    seek, anchor = out["seekLifetime"], out["anchorLifetime"]
    message = f"""# X3 Parasitic Bomb steering and target retention

The seven controlled trajectories contain **{count} paired weapon visits**.
Position differs on {changes("position")}, velocity on {changes("velocity")}
and selected target on {changes("target")}. The last column gives the first
visit where the two implementations choose different targets. An en dash
means the field agreed throughout that path.

| Path | CPU t→slot | XSharp t→slot | First position | First velocity | First target |
| --- | --- | --- | ---: | ---: | ---: |
{table}

Slot 0 means no lock. Slot 1 is the first eligible address in the two-slot
fixture ($0D58). Slot 2 is the next ($0D98). Positions and velocities below
are in 1/256 pixels with Y increasing down.

| Path | t | CPU position, velocity, slot | XSharp position, velocity, slot |
| --- | ---: | --- | --- |
{checkpoints}

## What to check in the controller

* At $01:9835, a carrier without a lock attempts a scan on each fourth
  visit. Failure advances the angle once, halves signed speeds and jumps
  to $01:979C. It skips movement and pose advancement on that visit.
  The three intervening visits use the existing velocity. The historical
  XSharp OnThink increments angle and moves on each targetless visit.
* A successful scan uses $01:9927. The comparisons at $01:99C7 and
  $01:99CF leave the list offset at zero for ordinary distances. The
  historical FindTarget uses Improves if either absolute difference falls.
  Compare farFirst against nearFirst and coincident before changing order.
* After lock, $01:987D uses the original address on each fourth update
  without rescanning. In retired its old coordinates stay in memory.
  ValidTarget lets the historical managed controller choose the new enemy.
  An additional CPU control writes different coordinates at the same
  address and observes a new heading despite an ineligible mode.
* Independent no-target runs measured entry into termination. Seek reports
  **{seek['native']} CPU / {seek['managed']} managed**, Anchor
  **{anchor['native']} CPU / {anchor['managed']} managed**. The first native
  Anchor visit at $01:98C2 initializes the latch before countdown begins.
  The CPU signal is $01:99EF switching to mode $0A. The managed signal is
  MarkedToRemove. The later pool cleanup is outside these counts.

## Controlled inputs and replay

1. Supply one overlap at (128,112), VX +3 pixels per update, fixed camera
   origin (0,0). Run $04:CB74, attachment and the weapon walker. Earth
   Commander gives Seek and Wall Cancer gives Anchor. Time zero is the
   transition to carrying after the wrap animation. The CPU supplies
   eligible row-three targets without advancing their controllers.
2. Far is (208,144) and near is (144,112). Empty omits both. Single
   provides far in the first slot. Later activates that slot before t5.
   Retired disables it and activates near in the second before t7.
   FarFirst and nearFirst vary insertion order. Coincident uses far twice.
3. The historical .NET 9 fixture uses prebuilt XSharp assemblies, an
   isolated Receiver, TryAttach and OnThink. Entity indices preserve
   insertion order. A synthetic pose program changes phase at update 27.
   The two signed movement arrays already compiled as Pull and Speeds
   supply the 64 words at $06:E10E and the 64 words at $06:E18E. No art,
   player route, target physics, subsequent damage or rendering is tested.
   Rolling terrain has separate CPU controls in test_x3_weapon_pool_gaps.
4. Set `XSHARP_TEST_ROM_X3` and run
   `python -B tools/parity/native_bomb_seek.py` to replay the CPU against
   recorded managed inputs. Add `--compare-managed` for fresh managed
   execution. Only add `--write` when updating the recording.

CSV rows have no header. Trajectories store case, t, X, Y, VX, VY and
target slot. Each lifetime case stores only case and first termination t.
"""
    docs = visits.pack(("X3",), FILES, CASES, observations, out, message, hashes)
    docs["native.csv"] = "".join(
        ",".join(map(str, (name, *row))) + "\n" for name in CASES for row in samples[name])
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
