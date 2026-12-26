"""X1 Bee Blader admission, conditional rotor birth and first descent."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x1_bee_admission as bee


DEST = asm.ROOT / "docs/parity/native-bee-admission"
EXTRA_DEFINITIONS = ("XSharp.Bosses.X1",)
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/X1SmallEffectSlots.cs", "XSharp/Engine/RNG.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/CameraEventSpawner.cs",
    "XSharp/Engine/Entities/SnesObjectPoolController.cs", "XSharp/Engine/Content/EnemyContentRegistry.cs",
    "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs", "XSharpShared/Engine/Parity/SnesObjectSlotPool.cs",
    "XSharp.Bosses.X1/Assets/Enemies/BeeBlader.json", "XSharp.Bosses.X1/Assets/Enemies/BeeBladerDeck.json",
    "XSharp.Bosses.X1/BeeBlader.cs", "XSharp.Bosses.X1/BeeBladerMotion.cs", "XSharp.Bosses.X1/BeeBladerDeck.cs",
    "XSharp.Bosses.X1/BeeBladerRotor.cs", "XSharp.Bosses.X1/BeeBladerShot.cs",
    "XSharp.Bosses.X1/HighwayImpactDebris.cs", "XSharp.Bosses.X1/HighwayImpactDebrisMotion.cs",
    "XSharp.Enemies.Common/EnemyDefinition.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
    "tools/parity/native_probe.py", "tools/parity/native_placements.py", "tools/parity/native_layouts.py",
    "tools/parity/native_camera_preload.py", "tools/parity/native_object_programs.py",
    "tools/parity/test_x1_stage_admission.py", "tools/parity/test_x1_bank81_effects.py",
    "XSharp/Engine/Levels/CameraEventScanner.cs", "XSharp/Engine/Entities/Camera.cs",
    "XSharp/Engine/PlayerProfiles.cs", "XSharp/Engine/Players/PlayerProfile.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Bosses.X1/Module.cs", bee.CSV,
    "tools/parity/test_x1_bank82_successors.py", "tools/parity/test_x1_bank83_riders.py",
    "tools/parity/test_x1_bee_admission.py", "tools/parity/native_bee_admission.py",
)
TRIALS = tuple(bee.trials())
CASES = tuple(f"bee_admit_{clip}_{name}" for clip, name, *_ in TRIALS)
FILTER = "FullyQualifiedName~ResearchBeeAdmission"
CS_NAME = "BeeAdmissionResearch.cs"


def _cases():
    rows = []
    for clip, name, used, busy, top, release, fx, fy, px in TRIALS:
        values = ", ".join(map(str, (used, busy, top, release, fx, fy, *px)))
        rows.append(f'    [InlineData({clip}, "{name}", {values})]')
    return "\n".join(rows)


FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Bosses.X1;
using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class BeeAdmissionResearch
{
    const BindingFlags Instance = BindingFlags.NonPublic | BindingFlags.Instance;
    const BindingFlags Static = BindingFlags.NonPublic | BindingFlags.Static;
    static readonly Type Rotor = typeof(BeeBlader).Assembly.GetType("XSharp.Bosses.X1.BeeBladerRotor")!;
    static readonly Type Host = typeof(LadderGapPhysicsTests);

    static T EngineField<T>(string name) =>
        (T)typeof(BaseEngine).GetField(name, Instance)!.GetValue(BaseEngine.Engine)!;

    static void Prepare(Type type)
    {
        var action = (PrecacheAction)Activator.CreateInstance(typeof(PrecacheAction), Instance, null, [type], null)!;
        typeof(PrecacheAction).GetProperty("Called")!.SetValue(action, true);
        EngineField<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = action;
        if (type == Rotor) return;
        var data = (EnemyDefinition)type.GetField("Data", Static)!.GetValue(null)!;
        var sheet = (SpriteSheet)Activator.CreateInstance(Host.GetNestedType("Sheet", BindingFlags.NonPublic)!, true)!;
        EnemyDefinition.AddSequences(sheet, data);
        var sheets = EngineField<List<SpriteSheet>>("spriteSheets");
        EngineField<Dictionary<string, int>>("spriteSheetsByName")[data.Key] = sheets.Count;
        EngineField<Dictionary<string, int>>("precachedPalettesByName")[data.Key] = 0;
        sheets.Add(sheet);
    }

    [Theory]
__PATTERNS__
    public void ResearchBeeAdmission(int clip, string name, int used, int busy, int top, int release,
        int fx, int fy, params int[] players)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        typeof(BaseEngine).GetField("cameraConstraints", Instance)!.SetValue(engine, new List<Vector>());
        typeof(BaseEngine).GetField("playerProfile", Instance)!.SetValue(engine, PlayerProfile.X1);
        typeof(CommonEnemyIntegrationTests).GetMethod("PrepareEventSpawning", Instance)!.Invoke(host, null);
        var player = (Player)typeof(CommonEnemyIntegrationTests).GetMethod("Target", Instance)!.Invoke(host, null)!;
        engine.UseOriginalObjectSlots = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        Assert.Same(player, engine.Player);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        Assert.True((bool)typeof(BeeBlader).GetProperty("UsesX1Timing", Static)!.GetValue(null)!);
        Prepare(typeof(BeeBlader));
        Prepare(Rotor);
        var objects = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = 0; i < used; ++i) Assert.True(objects.TryAllocate(2000+i, out _));
        for (int i = 0; i < busy; ++i) Assert.True(effects.TryAllocate(3000+i, out _));
        if (used < 15)
        {
            Assert.True(objects.TryAllocate(2100, out _));
            objects.Release(2100, (FixedSingle.FromSubpixels(fx), FixedSingle.FromSubpixels(fy)));
        }
        // X1 module registration values for the two original $22 markers.
        int x = 2804 + 640*clip;
        int left = x - (top == 352 ? 128 : 276);
        engine.Camera.SetOrigin(left + 128, top + 128, false);
        Assert.Equal(left, engine.Camera.Left.Floor());
        Assert.Equal(top, engine.Camera.Top.Floor());
        player.Origin = (players[0], top + 96);
        var ship = engine.Entities.Create<BeeBlader>(new { Origin = new Vector(x, 320) }).Target;
        ship.DeckCenterX = x - 132;
        ship.DeckSurfaceY = clip == 1 ? 400 : 368;
        ship.Place(respawnable: false);
        var observer = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var scanner = (CameraEventScanner)typeof(CameraEventSpawner).GetField("scanner", Instance)!.GetValue(observer)!;
        scanner.Reset((ushort)(left - (top == 352 ? 0 : 1)), (ushort)(top + (top == 352 ? 1 : 0)));
        observer.OnCameraUpdated();
        var trace = new List<int[]>();
        void Row(int t)
        {
            var rotor = engine.Entities.SingleOrDefault(e => e.GetType() == Rotor && (e.Alive || e.Spawning));
            var motion = typeof(BeeBlader).GetProperty("Motion", Instance)!.GetValue(ship);
            int phase = motion == null ? 0 : Convert.ToInt32(motion.GetType().GetField("Phase", Instance)!.GetValue(motion));
            int slot = (!ship.Alive && !ship.Spawning) || ship.MarkedToRemove ? 0 :
                (ushort)typeof(Entity).GetProperty("CameraEventSlotAddress", Instance)!.GetValue(ship)!;
            int owner = rotor == null ? 0 : (ushort)Rotor.GetProperty("OwnerAddress", Instance)!.GetValue(rotor)!;
            int child = rotor == null ? 0 : 0x1928 + 32*(int)Rotor.GetProperty("NativeSlot")!.GetValue(rotor)!;
            trace.Add([t, slot, phase, slot == 0 ? 0 : ship.Origin.X.RawValue >> 8,
                slot == 0 ? 0 : ship.Origin.Y.RawValue >> 8, child, owner, objects.FreeCount, effects.FreeCount]);
        }
        Row(0);
        // Finish births first. Move the player at the pre-actor boundary.
        // Count the rotor reservation without ticking the managed child.
        typeof(BaseEngine).GetMethod("CompleteGameplaySpawns", Instance)!.Invoke(engine, null);
        for (int t = 1; t < players.Length; ++t)
        {
            if (t == release)
                effects.Release(3030, Vector.NULL_VECTOR);
            if (ship.Alive && !ship.MarkedToRemove)
            {
                typeof(Entity).GetMethod("PreThink", Instance)!.Invoke(ship, null);
                player.Origin = (players[t], top + 96);
                typeof(Entity).GetMethod("DoFrame", Instance)!.Invoke(ship, null);
                Assert.Equal((long)t, ship.FrameCounter);
            }
            Row(t);
        }
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            $"bee_admit_{clip}_{name}.json"), JsonSerializer.Serialize(trace));
    }
}
""".replace("__PATTERNS__", _cases())


def native():
    image = asm.load_game("X1")
    try:
        return {key: bee.bee_admission(image, *trial)[0] for key, trial in zip(CASES, TRIALS)}
    finally:
        bee._base.cache_clear()


def _diff(a, b):
    for left, right in zip(a, b):
        if left != right:
            return dict(visit=left[0], values={
                name: [x, y] for name, x, y in zip(bee.COLUMNS, left, right) if x != y})
    return None


def _summary(rows):
    child = next((r for r in rows if r[5]), None)
    return dict(reservation=rows[0][1], release=next((r[0] for r in rows[1:] if rows[0][1] and not r[1]), None),
                child=child[5] if child else 0, birth=child[0] if child else None,
                descent=next((r[0] for r in rows if r[2] == 4), None),
                motion=next((r[0] for r in rows if r[2] == 4 and r[4] != 240 << 8), None))


def _check(rows, trial, key):
    _, _, used, busy, _, release, _, _, players = trial
    visits.require_visits(rows, len(players), len(bee.COLUMNS), first=0)
    for t, s, phase, x, y, child, owner, actors, effects in rows:
        if s and (s != 0xE68 + used*64 or used == 15 or not rows[0][1]):
            raise ValueError(f"Invalid actor reservation at {key}/{t}")
        if s and t and not rows[t - 1][1]:
            raise ValueError(f"Unexpected actor re-entry at {key}/{t}")
        occupied = busy - int(0 < release <= t)
        if child and (not s or not t or occupied == 31 or child != 0x1928 + occupied*32 or owner != s):
            raise ValueError(f"Invalid rotor reservation at {key}/{t}")
        if (not child and owner) or (not s and (x or y or phase)):
            raise ValueError(f"Stale fields on absent object at {key}/{t}")
        if not (0 <= x < 1 << 24 and 0 <= y < 1 << 24) or phase not in (0, 2, 4) or (not t and phase):
            raise ValueError(f"Invalid phase or position at {key}/{t}")
        if actors != 15 - used - bool(s) or effects != 31 - occupied - bool(child):
            raise ValueError(f"Unexpected free counts at {key}/{t}")


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Unexpected Bee Blader scenarios")
    result = {}
    for key, trial in zip(CASES, TRIALS):
        clip, name, used, busy, top, release, fx, fy, players = trial
        native_rows, managed_rows = samples[key], observations[key]
        for rows in (native_rows, managed_rows):
            _check(rows, trial, key)
        x = 2804 + 640*clip
        up = top == 352
        left = x - (128 if up else 276)
        result[key] = dict(clip=clip, control=name, event=40 + 8*clip,
                           occupiedActors=used, occupiedEffects=busy, freeLastBefore=release or None,
                           marker=[x, 320], fractions=[fx, fy], playerX=list(players),
                           fromCamera=[left - int(not up), top + int(up)], camera=[left, top],
                           native=_summary(native_rows), managed=_summary(managed_rows),
                           firstDifference=_diff(native_rows, managed_rows))
    return result


def _value(n):
    return "—" if n is None else str(n)


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    matches = [key for key, item in report.items() if item["firstDifference"] is None]
    lines = []
    for item in report.values():
        a, b = item["native"], item["managed"]
        mismatch = item["firstDifference"]
        note = "Match"
        if mismatch:
            field, (u, v) = next(iter(mismatch["values"].items()))
            note = f'Visit {mismatch["visit"]}, {field} {u} / {v}'
        pairs = [f'{_value(a[k])} / {_value(b[k])}' for k in ("birth", "descent", "motion")]
        lines.append(f'| {item["clip"]} | {item["control"]} | {note} | ' + " | ".join(pairs) + " |")
    message = f"""# X1 highway Bee Blader admission

The two type 3, ID `$22` records are event 40 at `$85:841A` and event 48
at `$85:8459`. The first record selects deck 0 at (2804, 320), the
second deck 1 at (3444, 320). This comparison covers the reservation,
initialization, first rotor request and beginning of descent. The
[rotor listing](../native-code/x1/x1-pool-f3cf-1f.md) also covers its
later use. See [deck impacts](../native-bee-capacity/README.md) for
the separate wreck comparison.

{len(matches)} of {len(CASES)} cases agree on every sampled field. Each pair
below gives USA 1.0 first, followed by the recorded .NET run. Visit 0
is the camera scan. Visit 1 is the first opportunity to update the
body. A dash marks an event absent from this short interval.

| Deck | Control | First difference | Rotor visit | Phase 4 | First motion |
| --- | --- | --- | --- | --- | --- |
{chr(10).join(lines)}

## Controls

- `recorded` reads the first 19 consecutive player X positions and the
  two initial actor fractions from each USA Rev 1 clip in
  [bee-blader.csv](../x1-intro/bee-blader.csv). The native tests verify
  the corresponding body phase, position and horizontal camera limits.
  The cartridge under test is USA 1.0. The traces contain no controller
  replay. They hold the camera fixed after crossing the placement strip.
- `front`, `last` and `actorsFull` use a rightward camera step at Y=256,
  with player X held 148 pixels before the marker. Preoccupied actor
  and effect counts are 0/0, 14/30 and 15/0 respectively.
  `effectsFull` holds 31 effects. `retry` and `retryLate` free the last
  slot just before visit 2 or 3. Occupied records are inert.
- `threshold` and `early` put the player at marker X minus 128 or 127 on
  visit 1. These controlled jumps isolate when the wait check begins.
  `lastTop` and `pastTop` compare camera tops 304 and 305 after the
  body moves to Y=240. The near window includes relative Y of -64.
- `equal`, `past`, `enter` and `leave` use a synthetic upward scan from
  Y=353 to 352. Player X at scan and visit 1 is respectively equal/equal,
  +1/+1, +1/equal or equal/+1 relative to the marker. `leaveOnRetry`
  keeps X equal for the first full-pool attempt and places it one pixel
  beyond for the second. These are controlled inputs. Reachability from
  ordinary highway play has not been established for these camera heights,
  jumps or saturation cases.

## Decision order

1. `$80:DC4C` reserves an actor. The first body visit reaches
   `$82:B8E9` through `$80:D546`. The integer X comparison rejects a
   player strictly beyond the marker. `$82:8387` clears both the actor
   header and its placement flag. Equality goes to the rotor allocator.
2. `$82:82D3` needs a zero **word** at one of 31 effect slots. On
   exhaustion `$82:B8DC` resets the phase to zero, preserving the
   placement and original Y. The next visit samples player X again.
   On success the actor and child point at each other. The full pass
   reaches the new rotor later on the same update. The rotor copies the
   body coordinates only on its next attached visit.
3. Initialization leaves phase 2 and Y=240. A subsequent visit inside
   the near window advances to 4 only when player X is strictly greater
   than body X minus 128. The first movement is 1512 subpixels on the
   following visit. The two recorded starts enter 4 at visits 14 and 15.
4. To diagnose a difference, inspect `CameraEventSpawner.Scan`,
   `BeeBlader.CanSpawnFromProximity`, `OnPostSpawn` and `OnThink`.
   Sampling at reservation or post-spawn precedes the player's movement.
   The initial `BeeBladerRotor.Emit` call and the first motion check need
   separate observations. A failed request can leave a live actor without
   a rotor. Compare the later free count and recheck of player X.

## Measurement boundaries

The fixture sets the X1 profile and original slot mode, uses the two
registration values from the boss module, then runs the camera observer,
spawn completion and the body's real `PreThink` and `DoFrame` callbacks.
The player is repositioned between those callbacks. The first player
position also applies at spawn completion. Resource metadata is prepared
without rendering. The comparison counts the managed child's reservation
and parent address. The child stays queued and receives no managed tick.
The CPU tests separately exercise the child and verify its preserved
fractions and speeds. No whole-stage, weapon, contact-damage, camera
motion or visual parity is claimed.

[Native rows](native.csv) include the header. [Managed rows](managed.csv)
use the same column order without a header. Slot addresses are decimal
and zero means absent. Body X and Y are in subpixels, 256 per pixel.
Counts are free records after the callback. [Inputs and outcomes](comparison.json)
include player X for every sample, camera coordinates, capacities,
first differing fields, source hashes and the cartridge identity.

Run `python -B tools/parity/native_bee_admission.py` to repeat the native
half and check the existing record. Use `--compare-managed` to repeat the
.NET half and append `--write` only to replace the historical observation.
"""
    files = visits.pack(("X1",), FILES, CASES, observations, report, message, hashes)
    files["native.csv"] = visits.table(["case", *bee.COLUMNS],
                                        ([key, *row] for key in CASES for row in samples[key]))
    return files


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
