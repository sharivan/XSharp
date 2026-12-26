"""Measure Frost Shield interception against an Earth Commander rotor."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_frost_scan import rotor_contact


DEST = asm.ROOT / "docs/parity/native-frost-rotor"
FILES = (
    "XSharp/Engine/Entities/Weapons/X3FrostShieldWeapon.cs",
    "XSharp/Engine/Players/X3ChargedFrostShieldControl.cs",
    "XSharp/Engine/Entities/INativeProjectileContact.cs",
    "XSharp.Enemies.X3/Enemies/Functional/EarthCommanderParts.cs",
    "XSharp.Enemies.X3/Enemies/Functional/EarthCommander.cs", "XSharp.Enemies.Common/EnemyDefinition.cs",
    "XSharp.Tests/FrostShieldIntegrationTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/PlayerBusterChargeTests.cs",
    "tools/parity/test_x3_frost_scan.py", "tools/parity/test_x3_bank01_pickups.py",
    "tools/parity/native_frost_rotor.py",
)
CASES = tuple(f"{kind}{delta}" for kind in ("rotor", "probe", "explicit") for delta in (33, 34, 35))
FILTER = "FullyQualifiedName~ResearchFrostRotor"
CS_NAME = "FrostRotorResearch.cs"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using Xunit;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class FrostRotorResearch
{
    const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    public sealed class ExplicitResponse : Enemy, INativeProjectileContact
    {
        public OriginalGame ProjectileGame => OriginalGame.X3;
        public byte NativeProjectileId => 3;
        public byte? ShieldResponse => 3;
        protected override Box GetHitbox() => new(-12, -16, 24, 8);
    }

    static void DeviceFreeAction(Type kind)
    {
        var action = (PrecacheAction)Activator.CreateInstance(typeof(PrecacheAction), Hidden, null, [kind], null)!;
        typeof(PrecacheAction).GetProperty("Called")!.SetValue(action, true);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", Hidden)!
            .GetValue(BaseEngine.Engine)!;
        actions[kind.AssemblyQualifiedName!] = action;
    }

    static EarthCommanderRotor SpawnRotor(Vector origin)
    {
        var engine = BaseEngine.Engine;
        T Get<T>(string name) => (T)typeof(BaseEngine).GetField(name, Hidden)!.GetValue(engine)!;
        DeviceFreeAction(typeof(EarthCommanderRotor));
        var sheetType = typeof(LadderGapPhysicsTests).GetNestedType("Sheet", BindingFlags.NonPublic)!;
        var sheet = (SpriteSheet)Activator.CreateInstance(sheetType, true)!;
        var data = EarthCommander.Data;
        EnemyDefinition.AddSequences(sheet, data);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")[data.Key] = sheets.Count;
        typeof(BaseEngine).GetField("precachedPalettes", Hidden)!.SetValue(engine, new List<Palette> { null! });
        Get<Dictionary<string, int>>("precachedPalettesByName")[data.Key] = 0;
        sheets.Add(sheet);
        var shot = engine.Entities.Create<EarthCommanderRotor>().Target;
        shot.Origin = origin;
        shot.Spawn();
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(shot, null);
        typeof(Entity).GetMethod("NotifySpawn", Hidden)!.Invoke(shot, null);
        typeof(Entity).GetMethod("PostSpawn", Hidden)!.Invoke(shot, null);
        return shot;
    }

    [Theory]
    [InlineData(33, "rotor")]
    [InlineData(34, "rotor")]
    [InlineData(35, "rotor")]
    [InlineData(33, "probe")]
    [InlineData(34, "probe")]
    [InlineData(35, "probe")]
    [InlineData(33, "explicit")]
    [InlineData(34, "explicit")]
    [InlineData(35, "explicit")]
    public void ResearchFrostRotor(int delta, string scenario)
    {
        using var host = new LadderGapPhysicsTests();
        var type = typeof(LadderGapPhysicsTests);
        var (shield, advance) = ((X3FrostShieldWeapon, Action))type.GetMethod("FormShield", Hidden)!
            .Invoke(host, [false])!;
        // CPU visit 46 follows a one-pixel integer rise of the body.
        Vector previous = shield.Origin.RoundToFloor();
        Vector center = previous + new Vector(0, delta - 13);
        Enemy shot;
        if (scenario == "explicit")
        {
            DeviceFreeAction(typeof(ExplicitResponse));
            shot = BaseEngine.Engine.Entities.Create<ExplicitResponse>().Target;
            shot.Origin = previous + new Vector(0, delta - 1);
            shot.ContactDamage = 0;
            typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(shot, true);
        }
        else if (scenario == "probe")
        {
            var proxy = (LadderGapPhysicsTests.ShieldProjectileProbe)type.GetMethod("Incoming", Hidden)!
                .Invoke(host, [center, 0, 3, 12, 4])!;
            proxy.NativeProjectileId = 3;
            shot = proxy;
        }
        else
        {
            shot = SpawnRotor(previous + new Vector(0, delta - 1));
        }
        var projectile = (IEnemyProjectile)shot;
        Assert.True(shot.Alive);
        Assert.False(shot.MarkedToRemove);
        var bounds = shot.Hitbox;
        int damage = shot.ContactDamage.Floor();
        int response = projectile.ShieldResponse ?? (byte)System.Math.Clamp(damage, 0, 255);
        advance();
        int[][] rows = [[delta, (bounds.Left - previous.X).Floor(), (bounds.Right - previous.X).Floor(),
                         (bounds.Top - previous.Y).Floor(), (bounds.Bottom - previous.Y).Floor(),
                         damage, response, projectile.ExcludeFromShieldScan ? 1 : 0, shot.MarkedToRemove ? 1 : 0]];
        string name = scenario + delta;
        var directory = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(directory, name + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""

SCHEMA = "delta left right top bottom damage response excluded removed".split()


def native():
    image = asm.load_game("X3")
    desc = asm.read(image, 0x06D14D, 4)
    if desc != bytes((0, 244, 12, 4)):
        raise ValueError("Unexpected rotor shape")
    ox, oy = ((raw ^ 128) - 128 for raw in desc[:2])
    w, h = desc[2:]
    rows = {}
    for delta, x, y, damage, response, removed in rotor_contact(image):
        if delta in rows:
            raise ValueError("Repeated rotor position")
        rows[delta] = [[delta, x + ox - w, x + ox + w, y + oy - h, y + oy + h,
                        damage, response, 0, removed]]
    return rows


def analyze(samples, observations):
    if set(samples) != {33, 34, 35} or set(observations) != set(CASES):
        raise ValueError("Expected three native positions and three managed controls per position")
    result = {}
    for key in CASES:
        delta = int(key[-2:])
        a = visits.require_visits(samples[delta], 1, len(SCHEMA), first=delta)[0]
        b = visits.require_visits(observations[key], 1, len(SCHEMA), first=delta)[0]
        for row in (a, b):
            if row[1] >= row[2] or row[3] >= row[4]:
                raise ValueError(f"Invalid bounds for {key}")
            if not 0 <= row[6] <= 255 or any(v not in (0, 1) for v in row[-2:]):
                raise ValueError(f"Invalid projectile flags for {key}")
        result[key] = dict(boundsEqual=a[1:5] == b[1:5], contactEqual=a[5] == b[5],
                           responseEqual=a[6] == b[6], exclusionEqual=a[7] == b[7],
                           removalEqual=a[8] == b[8])
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    rows = []
    for key in CASES:
        delta = int(key[-2:])
        a, b = samples[delta][0], observations[key][0]
        rows.append(f"| {key[:-2]} | {delta} | {a[3]}..{a[4]} | {b[3]}..{b[4]} | "
                    f"{a[5]}/{a[6]} | {b[5]}/{b[6]} | {a[8]} | {b[8]} |")
    equal = sum(v["boundsEqual"] for v in result.values())

    def different(kind, field):
        return sum(not r[field] for k, r in result.items() if k.startswith(kind))

    message = f"""# X3 Frost Shield against the Earth Commander rotor

Removal differs at {different("rotor", "removalEqual")} of three positions for
the real rotor. The original test projectile differs at
{different("probe", "removalEqual")} positions. A separate test projectile
with zero contact damage and explicit response 3 differs at
{different("explicit", "removalEqual")} positions. The CPU and managed
rectangles agree in {equal} of nine comparisons.

| Managed projectile | Initial Y offset | CPU top..bottom | Managed top..bottom | CPU damage/response | Managed damage/response | CPU removed | Managed removed |
|---|---:|---|---|---|---|---:|---:|
{chr(10).join(rows)}

The first two rectangles overlap the shield. The second touches its
bottom edge at +17. The third starts one pixel below. The CPU X interval
is −12 through +12 relative to the held origin. Both shield and rotor
hit tests use integer positions. Removal means a zero active byte on the
CPU and MarkedToRemove immediately after the managed weapon update.

## Why two fields matter

The [rotor initializer](../native-code/x3/x3-pool-f8d8-03.md) clears
+$26 at $04:EB42 and writes 3 to +$28 at $04:EB46.
The [shield scan](../native-code/x3/x3-shared-04cc0e.md) reads +$28.
A zero response stops the scan and leaves the projectile active.
The historical EarthCommanderRotor sets ContactDamage to zero and
inherits the nullable ShieldResponse default. Intercept falls back
to contact damage. The recorded-slot tests use the response as their
synthetic projectile's damage. Passing that control therefore does not
establish the effective response for the real rotor.

When reviewing an engine change, preserve zero contact damage and
exercise an explicit shield response of 3 for this projectile. Recheck
all three relative positions using the real type. The CPU leaves the
owner pointer and descriptor in place during a clear. The next arc can
reuse those bytes. The test named
`test_admitted_rotor_center_and_stale_descriptor_on_slot_reuse` checks
that additional CPU behavior independently. The comparison here ends
after the rotor interception decision.

## Reproduction and limits

- CPU uses stage 01 terrain, a fixed camera at (2304,1280) and a charged
  release at visit zero. The formed shield is at (2481,1435). Admit only
  the body ID $06 at the same X on visit 45, using the listed Y offsets.
  On 46 the rotor initializes, then follows the body's one-pixel integer
  rise before the delayed weapon scan. The retained +$20 descriptor
  $06:D14D supplies offset (0,−12) and half sizes (12,4).
- The device-free FormShield helper creates a left-facing charged weapon.
  The real rotor uses its own spawn method and hitbox. Its relative
  position is supplied without a moving owner. Each test drives one
  weapon OnThink with one live projectile, without ticking enemy AI.
  The probe uses Incoming from FrostShieldIntegrationTests. The explicit
  control uses the same bounds with ContactDamage=0 and ShieldResponse=3.
  Historical measurements used a small .NET 9 fixture with matching
  prebuilt research assemblies and empty test resources.
- This is a controlled placement, independent of the earlier
  [captured slot rows](../x23-movies/shield-scan.csv). Those rows
  include a removal of ID $03 at 2972. They do not supply this
  experiment's world positions or its scheduling.

Run `python -B tools/parity/native_frost_rotor.py` with `XSHARP_TEST_ROM_X3`
to verify the historical recording. Add `--compare-managed` to launch
a new comparison in the shared test assembly. Use `--write` together
with that option to update the recording. The managed CSV has no header.
Its columns are `case {" ".join(SCHEMA)}`.
"""
    files = visits.pack(("X3",), FILES, CASES, observations, result, message, hashes)
    files["native.csv"] = visits.table(SCHEMA, [samples[d][0] for d in sorted(samples)])
    return files


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
