"""Measure Frost Shield contact against Earth Commander in water."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_frost_water import wet_contacts


DEST = asm.ROOT / "docs/parity/native-frost-float"
FILES = (
    "XSharp/Engine/Entities/Weapons/X3FrostShieldWeapon.cs",
    "XSharp/Engine/Players/X3ChargedFrostShieldControl.cs",
    "XSharp/Engine/Players/X3WeaponHitboxes.cs",
    "XSharp.Tests/X3ChargedFrostShieldTests.cs", "tools/parity/test_x3_frost_scan.py",
    "XSharp.Enemies.X3/Enemies/Functional/EarthCommanderParts.cs",
    "XSharp.Enemies.X3/Enemies/Functional/EarthCommander.cs", "XSharp.Enemies.Common/EnemyDefinition.cs",
    "XSharp.Tests/FrostShieldIntegrationTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/PlayerBusterChargeTests.cs", "XSharp.Tests/X1ArmMuzzleTests.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "tools/parity/test_x3_frost_water.py", "tools/parity/test_x3_bank01_pickups.py",
    "tools/parity/native_frost_float.py",
)
CASES = tuple(f"t{visit}d{delta}" for visit in (47, 126) for delta in (12, 34, 35))
FILTER = "FullyQualifiedName~ResearchFrostFloat"
CS_NAME = "FrostFloatResearch.cs"
FIXTURE = r"""
using Moq;
using Moq.Protected;
using XSharp.Engine.Sound;
using System.Reflection;
using System.Text.Json;
using Xunit;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class FrostFloatResearch
{
    const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    static void DeviceFreeAction(Type kind)
    {
        var action = (PrecacheAction)Activator.CreateInstance(typeof(PrecacheAction), Hidden, null, [kind], null)!;
        typeof(PrecacheAction).GetProperty("Called")!.SetValue(action, true);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", Hidden)!
            .GetValue(BaseEngine.Engine)!;
        actions[kind.AssemblyQualifiedName!] = action;
    }

    static EarthCommander SpawnBody(Vector origin)
    {
        var engine = BaseEngine.Engine;
        T Get<T>(string name) => (T)typeof(BaseEngine).GetField(name, Hidden)!.GetValue(engine)!;
        DeviceFreeAction(typeof(EarthCommander));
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
        var shot = engine.Entities.Create<EarthCommander>().Target;
        shot.Origin = origin;
        shot.Spawn();
        typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(shot, null);
        typeof(Entity).GetMethod("NotifySpawn", Hidden)!.Invoke(shot, null);
        typeof(Entity).GetMethod("PostSpawn", Hidden)!.Invoke(shot, null);
        return shot;
    }

    [Theory]
    [InlineData(47, 12)]
    [InlineData(47, 34)]
    [InlineData(47, 35)]
    [InlineData(126, 12)]
    [InlineData(126, 34)]
    [InlineData(126, 35)]
    public void ResearchFrostFloat(int visit, int delta)
    {
        using var host = new LadderGapPhysicsTests();
        var type = typeof(LadderGapPhysicsTests);
        var (shield, _) = ((X3FrostShieldWeapon, Action))type.GetMethod("FormShield", Hidden)!
            .Invoke(host, [false])!;
        // Reuse the hosted entity. Install a fresh control formed with the
        // measured last attachment in a constant water column.
        var charge = new X3ChargedFrostShieldControl();
        charge.Begin((2667, 962), false);
        for (int t = 0; t < visit; t++)
        {
            charge.Step(new((2681, 1058), 164, false, t, 2560, 896, 960),
                (position, box) => new(position, 0));
        }
        var weaponType = typeof(X3FrostShieldWeapon);
        weaponType.GetField("charge", Hidden)!.SetValue(shield, charge);
        weaponType.GetMethod("Sync", Hidden)!.Invoke(shield, null);
        int y = visit == 47 ? 1050 : 975;
        var body = SpawnBody((2658, y + delta - 2));
        Assert.True(body.Alive);
        Assert.Equal(5, body.Health.Floor());
        Vector w = shield.Origin.RoundToFloor(), b = body.Origin.RoundToFloor();
        bool active = charge.CanDamage, hit = shield.CanHit(body);
        int damage = shield.Damage.Floor();
        var shape = body.Hitbox;
        var ice = shield.Hitbox;
        void Set(string field, object value) => typeof(BaseEngine).GetField(field, Hidden)!.SetValue(BaseEngine.Engine, value);
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Small Hit", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { { "Small Hit", 0 } });
        weaponType.GetMethod("OnTouching", Hidden)!.Invoke(shield, [body]);
        int[][] rows = [[visit, delta, charge.Phase, w.X.Floor(), w.Y.Floor(),
                         b.X.Floor(), b.Y.Floor(), active ? 0 : 1, damage > 0 ? 1 : 0,
                         hit ? 1 : 0, body.Health.Floor(), charge.Routine, damage,
                         ice.Left.Floor(), ice.Top.Floor(), ice.Right.Floor(), ice.Bottom.Floor(),
                         shape.Left.Floor(), shape.Top.Floor(), shape.Right.Floor(), shape.Bottom.Floor()]];
        string name = $"t{visit}d{delta}";
        var directory = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(directory, name + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""

SCHEMA = ("visit delta phase iceX iceY bodyX bodyY inhibited eligible hit bodyHp "
          "iceL iceT iceR iceB bodyL bodyT bodyR bodyB").split()
MANAGED = SCHEMA[:11] + ["routine", "damage"] + SCHEMA[11:]


def native():
    image = asm.load_game("X3")
    ice = asm.read(image, 0x06BACE, 4)
    body = asm.read(image, 0x06BCD3, 4)
    if ice[:2] != bytes(2) or body[:2] != bytes(2):
        raise ValueError("Expected centered descriptors")

    def bounds(desc, x, y):
        w, h = desc[2:]
        return [x - w, y - h, x + w, y + h]

    rows = {}
    for row in wet_contacts(image):
        key = f"t{row[0]}d{row[1]}"
        if key in rows:
            raise ValueError(f"Repeated body case {key}")
        rows[key] = [row + bounds(ice, *row[3:5]) + bounds(body, *row[5:7])]
    return rows


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected the two heights at three separations")
    result = {}
    for key in CASES:
        t, delta = map(int, key[1:].split("d"))
        a = visits.require_visits(samples[key], 1, len(SCHEMA), first=t)[0]
        b = visits.require_visits(observations[key], 1, len(MANAGED), first=t)[0]
        for row in (a, b):
            if row[1] != delta or any(v not in (0, 1) for v in row[7:10]):
                raise ValueError(f"Unexpected gate or position for {key}")
            if not 0 <= row[10] <= 5:
                raise ValueError(f"Invalid remaining health for {key}")
            for l, top, r, bottom in (row[-8:-4], row[-4:]):
                if l >= r or top >= bottom:
                    raise ValueError(f"Invalid shape for {key}")
        result[key] = dict(phaseEqual=a[2] == b[2], centersEqual=a[3:7] == b[3:7],
                           boundsEqual=a[-8:] == b[-8:], gateEqual=a[7:9] == b[7:9],
                           hitEqual=a[9] == b[9], hpEqual=a[10] == b[10])
    return result

def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    rows = []
    for key in CASES:
        a, b = samples[key][0], observations[key][0]
        rows.append(f"| {a[0]} | {a[2]} | {a[1]} | {a[6] - a[4]} | {a[8]}/{b[8]} | "
                    f"{a[9]}/{b[9]} | {a[10]}/{b[10]} | {b[12]} | {b[11]} |")
    hits = sum(not row["hitEqual"] for row in result.values())
    hp = sum(not row["hpEqual"] for row in result.values())
    gates = sum(not row["gateEqual"] for row in result.values())
    matching = sum(row["centersEqual"] and row["boundsEqual"] and row["phaseEqual"] for row in result.values())
    message = f"""# X3 wet Frost Shield against Earth Commander

Hit acceptance differs in {hits} of six controlled encounters.
Remaining body HP differs in {hp}. The two gates differ in {gates}.
Phase, integer centers and both rectangles agree in {matching}.

| Visit | Phase | Initial offset | Scan separation | Eligible CPU/.NET | Hit CPU/.NET | HP CPU/.NET | .NET damage before | .NET routine after |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(rows)}

## Scope

- [Native wet form](../native-code/x3/x3-shared-01bbb5.md).
  Run the player, weapon and enemy passes on stage $04 terrain in the
  shaft. Supply a charge with X at (2681,966) and freeze the camera
  at (2560,896). Insert ID $06 after visit 44 or 123 and observe its
  third visit. The body starts below the shield and moves up two
  integer pixels. The shield's integer center is unchanged on the
  contact visit. The test leaves the weapon inhibitor alone.
- The CPU eligibility column records passage to $04:CB95 after the
  weapon's +$30 test. Hit records entry at $04:CEDC. Separate CPU
  controls in test_x3_frost_water clear that byte after the first
  body visit. Under this intervention a separation of 32 still hits.
  At 33 the target stays at five HP. These controls do not contribute
  to the table.
- On .NET host a charged Frost Shield using the existing integration
  fixture. Give the entity a fresh controller with fixed player pose
  164 facing left at (2681,1058), the last attached pose in the
  native run. Supply surface 960, an unobstructed path and the same
  clock indices. This isolates contact after formation. Run through
  the visit before the scan and call the entity's Sync.
- Spawn a real Earth Commander at the predicted contact position
  without ticking its motion. Read eligibility from positive weapon
  damage, read Hit from CanHit and invoke OnTouching exactly once.
  The table records the body's remaining HP and the weapon's
  controller routine after the call. Historical .NET 9 measurements
  used matching prebuilt assemblies in a reduced test project with
  empty test resources and a mock channel.
- This experiment does not assert natural enemy placement in the
  shaft, a full engine update order, or parity for dry projectile
  interception. See the independent [rotor test](../native-frost-rotor/README.md).

Run `python -B tools/parity/native_frost_float.py` with `XSHARP_TEST_ROM_X3`
to verify the historical recording. Add `--compare-managed` for a new
comparison and `--write` with that option to replace the recording.
The managed CSV has no header. Its columns are `case {" ".join(MANAGED)}`.
"""
    files = visits.pack(("X3",), FILES, CASES, observations, result, message, hashes)
    files["native.csv"] = visits.table(SCHEMA, [samples[key][0] for key in CASES])
    return files


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
