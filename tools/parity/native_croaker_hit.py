"""Compare X2 Croaker Hopper automatic buster contacts and the child after body defeat."""

import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_croaker_hit as cpu


DEST = asm.ROOT / "docs/parity/native-croaker-hit"
FILES = ("XSharp.Enemies.X2/Enemies/Functional/CroakerHopper.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperCompanion.cs",
         "XSharp.Enemies.X2/Enemies/Functional/CroakerHopperPose.cs",
         "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
         "XSharp/Engine/Entities/SnesObjectPoolController.cs", "XSharp/Engine/Entities/Entity.cs",
         "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/Entities/Enemies/Enemy.cs",
         "XSharp/Engine/Entities/Weapons/Weapon.cs", "XSharp/Engine/Entities/Weapons/BusterWeapon.cs",
         "XSharp/Engine/Entities/Weapons/BusterCharged.cs", "XSharp/Engine/Entities/Weapons/BusterSemiCharged.cs",
         "XSharp/Engine/Entities/Weapons/X2StoredBuster.cs", "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
         "XSharp/Engine/Players/BusterProfile.cs", "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/World/Layout.cs",
         "XSharp.Tests/X2CameraEnemyPoolTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X2CroakerHopperReviewTests.cs",
         "tools/parity/native_probe.py", "tools/parity/native_layouts.py", "tools/parity/native_placements.py",
         "tools/parity/native_damage_rows.py", "tools/parity/test_x2_bank08_charge_switch.py",
         "tools/parity/test_x2_bank01_pickups.py", "tools/parity/test_x2_bank02_actors.py",
         "tools/parity/test_x2_slidame_contact.py", "tools/parity/test_x2_croaker_weather.py",
         "tools/parity/test_x2_croaker_hop.py", "tools/parity/test_x2_croaker_toss.py",
         "tools/parity/test_x2_croaker_retreat.py", "tools/parity/test_x2_croaker_hit.py",
         "tools/parity/native_croaker_hit.py")
TRIALS = {f"croaker-hit-{r}-{dx}-{gate}-{early}": (r, dx, gate, early) for r, dx, gate, early in cpu.TRIALS}
EDGES = "croaker-hit-edges"
CASES = (*TRIALS, EDGES)
EXTRA = "damage canHit touching storedRoutine ownerX ownerY".split()
CS_NAME = "X2CroakerHitResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2CroakerHit"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CroakerHitResearch
{
    private const BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;

    [Theory]
    [InlineData(0, -16, 0, false)]
    [InlineData(1, -16, 0, false)]
    [InlineData(1, -32, 0, false)]
    [InlineData(1, -16, 4, false)]
    [InlineData(1, -16, 5, false)]
    [InlineData(1, -16, 0, true)]
    [InlineData(1, -32, 0, true)]
    public void ResearchX2CroakerHit(int retreat, int dx, int through, bool early)
    {
        var rows = Run(retreat, dx, through, early, 50);
        string key = $"{retreat}-{dx}-{through}-{(early ? 1 : 0)}";
        Save(key, rows);
    }

    [Fact]
    public void ResearchX2CroakerHitEdges()
    {
        var edges = new List<int[]>();
        for (int offset = -32; offset <= 32; offset++)
        {
            var rows = Run(1, offset - 16, 0, false, 6);
            edges.Add([offset, .. rows[3].Skip(1), .. rows[4].Skip(1), .. rows[5].Skip(1)]);
        }
        Save("edges", edges);
    }

    private static void Save(string key, List<int[]> rows)
    {
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"croaker-hit-{key}.json"), JsonSerializer.Serialize(rows));
    }

    private static List<int[]> Run(int retreat, int dx, int through, bool early, int visits)
    {
        using var fixture = new CommonEnemyIntegrationTests();
        var type = fixture.GetType();
        var engine = (BaseEngine)type.GetField("engine", Hidden)!.GetValue(fixture)!;
        object? Call(string name, params object?[] args) => type.GetMethod(name, Hidden)!.Invoke(fixture, args);
        Call("PrepareX2CameraPool", true);
        Call("Floor");
        int x = retreat == 1 ? 656 : 432, y = retreat == 1 ? 884 : 948;
        var world = (World)Activator.CreateInstance(typeof(World), Hidden, null, [5, 7], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((x, y), false);
        for (int i = x-16; i <= x; i += 16)
            for (int j = y+12; j <= y+44; j += 16)
                world.ForegroundLayout.AddMap((i, j), (CollisionData)59);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.PlayerBuster))!.SetValue(engine, BusterProfile.X2);
        engine.PlayerProfile = PlayerProfile.X2;
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName("x2");
        engine.UpdatePlayerWeaponsAfterPlayer = true;
        engine.UpdatePlayerPhysicsBeforeActors = early;
        Call("PrepareBusterSheet");
        var data = (EnemyDefinition)Call("Prepare", typeof(CroakerHopper))!;
        var owner = (Player)Call("Target")!;
        typeof(Player).GetMethod("CapturePhysics", Hidden)!.Invoke(owner, [engine.PlayerPhysics]);
        owner.Origin = (x+dx, y+1);
        owner.Direction = Direction.RIGHT;
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(owner, owner.Origin);
        Call("PrepareSlidameDestruction");
        Call("PrepareEnemyExplosion");
        ((Dictionary<string, int>)typeof(BaseEngine).GetField("precachedSoundsByName", Hidden)!
            .GetValue(engine)!)["Small Hit"] = 0;
        var body = (CroakerHopper)ContentEnemyRegistration.Create(engine, data, 1, new Vector(x, y));
        body.Condition = retreat == 1 ? CroakerHopperCondition.Retreat : CroakerHopperCondition.FireOnly;
        body.Spawn();
        void Finish(Sprite actor)
        {
            typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(actor, null);
            Call("FinishSpawn", actor);
        }
        Finish(body);
        Enemy? child = null;
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        var advance = typeof(BaseEngine).GetMethod("AdvanceEntityControllers", Hidden)!;
        var before = typeof(Entity).GetMethod("PreThink", Hidden)!;
        var after = typeof(Entity).GetMethod("PostThink", Hidden)!;
        bool Live(Entity? actor) => actor is { Alive: true, MarkedToRemove: false };
        var rows = new List<int[]>();
        Weapon? shot = null;
        engine.RNG.UpdateSeed(0xC8C3);
        for (int t = 1; t <= visits; t++)
        {
            clock.SetValue(engine, (long)t + 20*retreat);
            if (through != 0 && t >= 4 && t <= through+1) body.CheckTouchingEntities = t > through;
            if (t is 4 or 35)
            {
                var muzzle = new Vector(x+dx+16, y-2);
                var method = typeof(BaseEngine).GetMethod(t == 4 ? "ShootCharged" : "ShootSemiCharged", Hidden)!;
                var reference = method.Invoke(engine, t == 4 ? [owner, muzzle, null] : [owner, muzzle])!;
                shot = ((EntityReference<Weapon>)reference).Target;
                typeof(Sprite).GetMethod("CreateResources", Hidden)!.Invoke(shot, null);
            }
            if (Live(shot)) before.Invoke(shot, null);
            if (Live(body)) before.Invoke(body, null);
            if (Live(child)) before.Invoke(child, null);
            advance.Invoke(engine, [false]);
            if (!early && Live(shot)) after.Invoke(shot, null);
            if (Live(body)) after.Invoke(body, null);
            if (Live(child)) after.Invoke(child, null);
            if (t == 1)
            {
                child = engine.Entities.OfType<Enemy>().Single(s => s.GetType().Name == "CroakerHopperCompanion");
                Finish(child);
            }
            rows.Add([t, body.Health.Floor(), child!.Health.Floor(), Live(body) ? 1 : 0, Live(child) ? 1 : 0,
                Live(child) && child.CheckTouchingEntities ? 1 : 0,
                Live(child) ? (int)(child.Origin.Y.RawValue >> 8) : -1,
                Live(shot) ? shot!.Origin.X.Floor() : -1, Live(shot) ? shot!.Origin.Y.Floor() : -1,
                Live(shot) ? shot!.Damage.Floor() : -1, Live(shot) && shot!.CanHit(body) ? 1 : 0,
                Live(shot) && shot!.IsTouching(body) ? 1 : 0,
                Live(shot) && shot is X2StoredBuster b ? b.OriginalState.Routine : -1,
                owner.Origin.X.Floor(), owner.Origin.Y.Floor()]);
        }
        return rows;
    }
}
"""


def native():
    runs, edge = cpu.observations(asm.load_game("X2"))
    return {**{key: runs[r, dx] for key, (r, dx, _, _) in TRIALS.items()}, EDGES: edge}


def _validate(row, managed):
    hp, child_hp, body, child, gate, y, sx, sy = row[:8]
    if hp not in range(13) or child_hp not in range(4) or any(v not in (0, 1) for v in (body, child, gate)):
        raise ValueError("Invalid health or activity flags")
    if ((child and y not in range(1 << 24)) or (not child and y != -1)
            or ([sx, sy] != [-1, -1] and (min(sx, sy) < 0 or max(sx, sy) > 65535))):
        raise ValueError("Inconsistent child position or projectile coordinates")
    if managed:
        damage, hit, touch, routine, x, y = row[8:]
        if (damage not in range(-1, 256) or hit not in (0, 1) or touch not in (0, 1)
                or routine not in (-1, 0, 2, 4, 6, 8) or min(x, y) < 0 or max(x, y) > 65535
                or (sx == -1) != (damage == -1) or (hit and damage <= 0)
                or (damage == -1 and (touch or routine != -1))):
            raise ValueError("Invalid post-pass weapon fields")


def _trial(rows, managed):
    width = len(cpu.FIELDS) + (len(EXTRA) if managed else 0)
    for row in visits.require_visits(rows, 50, width):
        _validate(row[1:], managed)
    result = dict(bodyLoss=[r[0] for a, r in zip(rows, rows[1:]) if a[1] > r[1]],
                  childLoss=[r[0] for a, r in zip(rows, rows[1:]) if a[2] > r[2]],
                  bodyFinal=rows[-1][1], childFinal=rows[-1][2],
                  lastChild=max((r[0] for r in rows if r[4]), default=None))
    if managed:
        result["weapon"] = {str(t): dict(zip(EXTRA, rows[t-1][9:], strict=True)) for t in (4, 5, 6, 35, 36)}
    return result


def _sweep(rows, managed):
    stride = len(cpu.FIELDS)-1 + (len(EXTRA) if managed else 0)
    visits.require_visits(rows, 65, 1+3*stride, first=-32)
    table = {}
    for t in range(4, 7):
        start = 1+(t-4)*stride
        values = {r[0]: r[start:start+stride] for r in rows}
        for record in values.values():
            _validate(record, managed)
        data = dict(damaged=[x for x, r in values.items() if r[0] < 12])
        if managed:
            data.update(canHit=[x for x, r in values.items() if r[9]],
                        touching=[x for x, r in values.items() if r[10]])
        table[str(t)] = data
    return table


def analyze(samples, measured):
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Incomplete contact trials")
    report = {}
    for key in TRIALS:
        a, b = samples[key], measured[key]
        left, right = _trial(a, False), _trial(b, True)
        first, totals = {}, {}
        for row, host in zip(a, b, strict=True):
            for name, x, y in zip(cpu.FIELDS, row, host[:len(row)], strict=True):
                if x != y:
                    first.setdefault(name, dict(visit=row[0], cpu=x, managed=y))
                    totals[name] = totals.get(name, 0) + 1
        report[key] = dict(cpu=left, managed=right, differingFields=totals, firstDifference=first)
    report[EDGES] = dict(cpu=_sweep(samples[EDGES], False), managed=_sweep(measured[EDGES], True))
    return report


def _ranges(values):
    if not values:
        return "none"
    spans = [[values[0], values[0]]]
    for x in values[1:]:
        if x == spans[-1][1]+1:
            spans[-1][1] = x
        else:
            spans.append([x, x])
    return ", ".join(f"{a}..{b}" if a != b else str(a) for a, b in spans)


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    table, sweep = [], []
    for key, (r, dx, gate, early) in TRIALS.items():
        a, b = report[key]["cpu"], report[key]["managed"]
        table.append(f"| {'Retreat' if r else 'FireOnly'} | {dx} | {gate or '—'} | {early} | "
                     f"{_ranges(a['bodyLoss'])} / {_ranges(b['bodyLoss'])} | "
                     f"{_ranges(a['childLoss'])} / {_ranges(b['childLoss'])} | "
                     f"{a['lastChild']} / {b['lastChild']} |")
    for t in ("4", "5", "6"):
        a, b = (report[EDGES][side][t] for side in ("cpu", "managed"))
        sweep.append(f"| {t} | {_ranges(a['damaged'])} | {_ranges(b['damaged'])} | "
                     f"{_ranges(b['touching'])} | {_ranges(b['canHit'])} |")
    text = f"""# X2 Croaker Hopper and automatic buster hits

**One shot can defeat the body and the mounted companion in the same enemy pass.**
This needs a lethal first receiver, a visible companion and a second overlap.
With the same two firing requests, the hidden companion falls until it touches terrain.

## Timing

Visit 0 initializes the body. The [stage 02 weather test](../native-croaker-weather/README.md)
provides the controller and placements. FireOnly starts at (432,948) on logic count 0.
Retreat uses (656,884) on count 20 after the switch receives the earlier shot.
The [retreat path](../native-croaker-retreat/README.md) changes scene before visit 2.
The CPU stages a right-facing player at (bodyX + dx, bodyY + 1) on visit 4.
It requests a full shot on 4 and a semi-charged shot on 35. Both use $08:B711.
The initial muzzle is (bodyX + dx + 16, bodyY − 2). Damage, receiver HP, links,
shot state and priority all come from the cartridge.

The last three columns show CPU / managed visit numbers. A gate value suspends only
the host body's CheckTouchingEntities from visit 4 through the indicated visit,
inclusive. Early selects host player physics before actors. Both controls reuse
their respective unmodified CPU reference. Last child counts active phase 2 on CPU
and an alive child with no removal pending in the host.

| Scene | dx | Gate through | Early | Body loses HP | Child loses HP | Last child |
| --- | ---: | ---: | ---: | --- | --- | --- |
{chr(10).join(table)}

The [shared receiver](../native-code/x2/x2-actor-croaker-hopper.md) uses response
row 2 for the owner and 3 for the child. The full shot selects column 3 but
cannot hit on its first visit. The slot still holds an old descriptor in the
Retreat case. On 5 the body loses eight HP and the shot enters phase 8.
Only the semi-charged shot on 35 takes the four remaining HP. Its phase becomes
6 and +$30 stays clear. $07:A6EB posts command 4 to the mounted companion and
the child advances downward by 1/4 pixel before checking the same weapon slot.

- At dx −16 the exposed companion loses its three HP on 35. At dx −32 it
  clears the first test and loses them on 37, after the slot returns to phase 2.
- In FireOnly the companion retains +$3C=1 after release, skips its own weapon
  pass and still has three HP on terrain retirement at 45. The slot clears on 47.
- A normal second shot leaves the body at one HP, entering the nonlethal branch
  without a drop roll or a release. With the semi-charged request at a controlled
  center of (656,884), the body accepts X offsets −17..19 and Y offsets −33..15.
  The second hit needs −15..15 and −18..8 respectively, varying one axis at a time.

## Full charge at the muzzle

Each offset is muzzle X minus body X. This sweep covers all 65 integer offsets
from −32 through 32 with Retreat and the standard scheduler choice. Ranges are
inclusive. Damaged means body HP below 12 **by the end** of that visit. Touch and
CanHit sample the live weapon after the pass. A successful hit can consume its
damage before this sample. Neither diagnostic proves a callback occurred.

| Visit | CPU damaged | Managed damaged | Managed touch | Managed CanHit |
| ---: | --- | --- | --- | --- |
{chr(10).join(sweep)}

## What to replay

The fixture starts the two X2 enemies through the content loader and invokes
ShootCharged, ShootSemiCharged and AdvanceEntityControllers. It leaves automatic
touch enabled except in the two gate controls. No direct Hit call occurs.
Compare the first OnStartTouch against Weapon.Hit, the damage published by
OnThink and the persistence of a touch across visits. Also check whether the
companion receives a contact in the very pass that detaches it.
The fixture supplies the scene choice and a local floor. Early updates can move
the player, while the requested muzzle remains fixed. Neither route models
a pad recording, a full room traversal, rendering or audio.

Each [managed record](managed.csv) has the case key followed by
{", ".join(cpu.FIELDS + EXTRA)}. Child Y uses 1/256 pixel. Dimensions use pixels
otherwise. Missing coordinates and damage use −1. Stored routine is −1 for a
missing weapon or an implementation outside X2StoredBuster. The child gate
records the CPU collision call or the managed eligibility flag. The final 65 rows
contain the muzzle offset followed by the same fields without visit, repeated
for 4, 5 and 6. Run `python -B tools/parity/native_croaker_hit.py` with the
pinned X2 USA image. Add `--compare-managed` for a fresh comparison against
the recorded engine inputs. Use a separate replay receipt for another revision.
"""
    return visits.pack(("X2",), FILES, CASES, measured, report, text, hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
