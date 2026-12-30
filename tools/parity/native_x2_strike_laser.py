"""B51. Compare the X2 stage 09 wall laser and hook in the CPU and a .NET 9 control."""
import argparse
from hashlib import sha256
import json
import os
from pathlib import Path
from typing import NamedTuple

from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
import test_x2_strike_receivers as cpu


DEST = ROOT / "docs/parity/cloud-reviews/b51-strike-laser"
STAGE = ROOT / "XSharp.LevelSandbox/Assets/Levels/X2/09.xlevel"
PACKAGE = "0f1769a76df469d6ac3bbadaf28b5486a92e8335078f28dd8056037d83113150"
SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/IntroRoadDropTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/RayBitNativeDropTests.cs",
    "XSharp.Tests/SlidameControlTests.cs",
    "XSharp.Tests/X2EncounterTerrain.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Entities/Weapons/X2StrikeChainWeapon.cs",
    "XSharp.Enemies.Common/ContentEnemy.cs",
    "XSharp.Enemies.Common/ContentEnemyRegistration.cs",
    "XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs",
    "XSharp.Enemies.X2/Enemies/Functional/BariteLaser.cs",
    "XSharp.Enemies.X2/Enemies/Functional/X2CommonDamage.cs",
    "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
    "XSharpShared/Engine/Players/X2/X2StrikeChainControl.cs",
    "XSharpShared/Engine/Players/X2/X2StrikeChainTerrain.cs",
)
CASES = [(x, charged) for x in (1888, 1923) for charged in (0, 1)]


def inputs(build):
    if sha256(STAGE.read_bytes()).hexdigest() != PACKAGE:
        raise ValueError("Unexpected stage 09 package")
    yield from documents(build, SOURCES)
    yield str(STAGE)
    for x, charged in CASES:
        for mask in range(8):
            yield f"{charged} {mask} {x}"


def managed(build):
    return run_control(build, CONTROL.replace("PREAMBLE", SYMBOL_CHECK),
                       inputs(build), x2_gameplay=True, x2_enemies=True)


CONTROL = r"""
using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
#nullable disable
PREAMBLE
#nullable enable
var type = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests", true)!;
using var stream = File.OpenRead(Console.ReadLine()!);
var package = LevelPackage.Read(stream);
var e = package.Entries["events/native.json"][75];
int N(string key) => e.GetProperty(key).GetInt32();
if (N("x")!=1832 || N("y")!=1312 || N("id")!=45 || N("subtype")!=65 || N("index")!=75 || N("type")!=3) throw new Exception("Unknown marker");
while (Console.ReadLine() is string line)
{
    int[] v = Array.ConvertAll(line.Split(' '), int.Parse);
    bool charged = v[0] != 0;
    using var test = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine", instance)!.GetValue(test)!;
    object? Call(string key, params object?[] args) => type.GetMethod(key,instance)!.Invoke(test,args);
    engine.PlayerProfile = PlayerProfile.X2;
    engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX2;
    Call("PrepareEventSpawning");
    Call("EncounterTerrain", package, new Box(1712, 1104, 368, 304));
    engine.Camera.NoConstraints = true;
    engine.Camera.SetOrigin((1920,1248), false);
    var data = (EnemyDefinition)Call("Prepare",typeof(BariteLaser))!;
    var player = (Player)Call("Target")!;
    player.Origin = (v[2],1318);
    player.Direction = Direction.LEFT;
    player.CapturePhysics(engine.PlayerPhysics);
    Call("PrepareSlidameDestruction");
    Call("PrepareEnemyExplosion");
    Call("PrepareDropSheet",typeof(XSharp.Engine.Entities.Items.SmallHealthRecover));
    ((Dictionary<string,int>)typeof(BaseEngine).GetField("precachedSoundsByName", instance)!
        .GetValue(engine)!)["Small Hit"] = 0;
    var body = (BariteLaser)ContentEnemyRegistration.Create(engine, data, (ushort)N("subtype"), new Vector(N("x"),N("y")));
    body.Spawn();
    typeof(Sprite).GetMethod("CreateResources", instance)!.Invoke(body,null);
    Call("CompleteSpawns");
    var tick=type.GetMethod("TickRecoveryActor",hidden)!;
    void Tick() => tick.Invoke(null, [body]);
    Console.Write($"Begin {v[2]} {v[0]} {v[1]}");
    for (int i=0; i<4; i++)
    {
        Tick();
        Console.Write($" {body.Origin.X.Floor()} {(body.BlockedLeft ? 1 : 0)}");
    }
    Console.WriteLine();
    // Change a single receiver only, after its independent wall approach.
    // Bit 1 keeps the facing applied by BariteLaser.Shape. Bit 2 moves the
    // anchor to the adjacent pixel. Bit 0 selects the receiver damage row.
    if ((v[1]&2)!=0) body.DefaultDirection=body.Direction;
    if ((v[1]&4)!=0) body.Origin += new Vector(1,0);
    var hook = new X2StrikeChainWeapon { Charged=charged, Direction=Direction.LEFT, Alive=true };
    // Hold the input and the initial attachment offset constant.
    var field = new Field(hook, player);
    hook.Control.Begin(player.Origin+(-25,-8),false,charged);
    for (int t=0; t<50; t++)
    {
        int cue=hook.Control.SoundRequested ?? 0;
        int before=body.Health.Floor();
        hook.Origin=hook.Control.Origin;
        int tip=hook.Origin.X.Floor();
        var incoming = hook.Control.Snapshot;
        var selected = (v[1]&1) == 0 ? hook.BaseDamage : X2CommonDamage.ClassThree[hook.NativeWeaponIndex];
        hook.Damage = hook.Control.CanDamage ? selected : 0;
        int power = hook.Damage.Floor();
        var bounds=body.GetHitboxPart(0);
        int hit = body.Alive && !body.MarkedToRemove && before>0 && hook.CanHit(body) ? 1:0;
        if (hit!=0) hook.Hit(body);
        int result = hook.Control.Snapshot.Routine;
        if (body.Alive && !body.MarkedToRemove) Tick();
        hook.Control.Step(field);
        var s=hook.Control.Snapshot;
        Console.WriteLine($"{t} {body.Origin.X.Floor()} {body.Origin.Y.Floor()} {tip} {incoming.Phase} {power} {hit} {before} {body.Health.Floor()} "+
            $"{result} {s.Routine} {s.Phase} {s.X>>8} {s.Y>>8} {s.Timer} {s.Contact} {s.Material} {player.Origin.X.Floor()} {hook.Control.EnergyDebit} {field.Drops} {cue} "+
            $"{bounds.Left.Floor()} {bounds.Right.Floor()} {hook.Hitbox.Left.Floor()} {hook.Hitbox.Right.Floor()} "+
            $"{(int)body.Direction} {(int)body.DefaultDirection} {(hook.Control.Alive ? 1 : 0)}");
        if (!hook.Control.Alive) break;
    }
}
sealed class Field(X2StrikeChainWeapon hook, Player player) : IX2StrikeChainWorld
{
    public int Drops;
    public X2StrikeChainPlayer Player => new(player.Origin,player.Origin.X.Floor(),new(-25,-8),false,true);
    public void DropItem(Vector origin) => Drops++;
    public X2StrikeChainContact Probe(Vector origin, Vector velocity) => ((IX2StrikeChainWorld)hook).Probe(origin,velocity);
    public bool TryGrab(Vector origin) => false;
    public void Carry(Vector origin) => throw new Exception("Unexpected pickup");
    public void Release() { }
    public void PullPlayer(Vector origin) => player.Origin = origin;
    public void StopPlayerFall() => player.Velocity = (0,0);
}
"""


class Visit(NamedTuple):
    hit: int
    before: int
    after: int
    active: int
    player: int
    debit: int
    drops: int
    # Storage after deallocation has no corresponding live managed object.
    hook: tuple | None


def native():
    cpu.StrikeReceivers.setUpClass()
    case = cpu.StrikeReceivers()
    rows, starts, edges = {}, {}, {}
    for x, charged in CASES:
        p = case._prefix(9, 75, x - 1832, 6, 0)
        start = []
        for i in range(4):
            cpu._scan(p, i, i - 4)
            start.append((p.word(cpu.BODY + 5), p.byte(cpu.BODY + 43) & 3))
        if (p.word(cpu.BODY + 32), p.byte(cpu.BODY + 17) & 64) != (0xCD8A, 64):
            raise AssertionError("Unexpected receiver shape or facing")
        starts[x, charged] = start
        cpu._fire(p, case.image, charged, False)
        path = []
        for age in range(50):
            hp = p.byte(cpu.BODY + 39) & 127
            energy = p.word(0x1FC4)
            if (x, charged, age) in ((1888, 0, 7), (1923, 1, 20)):
                # At exactly one radius beyond the right edge, move just the
                # incoming tip. Keep the same body and original actor order.
                tip = p.word(cpu.W + 5)
                if p.word(cpu.W + 32) != (0xBA17 if charged else 0xB790):
                    raise AssertionError("Unexpected weapon shape")
                bits = []
                for delta in (-2, -1, 0, 1, 2):
                    q = cpu.fork(p)
                    q.put(cpu.W + 5, tip + delta, 2)
                    bits.append(len(cpu._scan(q, age + 4, age).hits))
                edges[charged] = (tip, bits)
            scan = cpu._scan(p, age + 4, age)
            for hit in scan.hits:
                if (hit.receiver, hit.row, hit.address, hit.debit) != (
                        cpu.BODY, 3, 0x06F4DD if charged else 0x06F4D4, 1 if charged else 5):
                    raise AssertionError(hit)
            active = int(bool(p.byte(cpu.W)))
            live = (scan.main, scan.phase, scan.x, scan.y, p.byte(cpu.W + 55),
                    p.byte(cpu.W + 43), scan.material) if active else None
            path.append(Visit(len(scan.hits), hp, p.byte(cpu.BODY + 39) & 127, active,
                              scan.player[0], energy - scan.energy, scan.drops, live))
            if not active:
                break
        else:
            raise AssertionError("Hook never released")
        rows[x, charged] = path
    return rows, starts, edges


def parse(lines):
    paths, starts, boxes = {}, {}, {}
    key = None
    for line in lines:
        if line.startswith("Begin "):
            values = list(map(int, line.split()[1:]))
            key = tuple(values[:3])
            if key in paths or len(values) != 11:
                raise ValueError("Duplicate or truncated case")
            paths[key] = []
            starts[key] = list(zip(values[3::2], values[4::2], strict=True))
            drops = 0
            continue
        row = list(map(int, line.split()))
        if key is None or len(row) != 28 or row[0] != len(paths[key]):
            raise ValueError("Malformed managed visit")
        age, body_x, body_y, tip, phase, power, hit, before, after, response = row[:10]
        x, charged, mask = key
        if age == 0:
            boxes[key] = (body_x, body_y, *row[21:23], power, row[20])
        if hit:
            radius = 8 if charged else 5
            if row[23:25] != [tip - radius, tip + radius]:
                raise ValueError("Managed hook shape changed")
            if response != (8 if after else 6):
                raise ValueError("Wrong nonlethal or lethal transition")
        live = tuple(row[10:17]) if row[27] else None
        paths[key].append(Visit(hit, before, after, row[27], row[17], row[18], row[19] - drops, live))
        drops = row[19]
    if set(paths) != {(x, c, m) for x, c in CASES for m in range(8)}:
        raise ValueError("Incomplete set of managed cases")
    if any(not rows or rows[-1].active or any(not r.active for r in rows[:-1]) for rows in paths.values()):
        raise ValueError("Truncated hook or data past release")
    return paths, starts, boxes


def describe(path):
    return dict(visits=len(path), hits=[i for i, r in enumerate(path) if r.hit],
                hp=[r.after for r in path if r.hit], endX=path[-1].player,
                debit=sum(r.debit for r in path),
                drops=[i for i, r in enumerate(path) if r.drops])


def differences(original, actual):
    common = [i for i, (a, b) in enumerate(zip(original, actual)) if a != b]
    # Count an early release separately from differences in the shared prefix.
    return [len(common), max(0, len(original) - len(actual)), max(0, len(actual) - len(original))]


def compare(original, control):
    native_paths, anchors, edges = original
    paths, starts, boxes = control
    if any(s != [(1831, 0), (1831, 2), (1831, 0), (1831, 0)] for s in anchors.values()):
        raise AssertionError("Native wall attachment changed")
    if edges != {0: (1847, [1, 1, 1, 0, 0]), 1: (1850, [1, 1, 1, 0, 0])}:
        raise AssertionError("Unexpected edge controls")
    if len(starts) != 32 or len(set(map(tuple, starts.values()))) != 1:
        raise AssertionError("Inconsistent approach before a diagnostic change")
    rows = []
    for x, charged in CASES:
        native_path = native_paths[x, charged]
        cases = []
        for mask in range(8):
            key = (x, charged, mask)
            path = paths[key]
            anchor = 1830 + int(bool(mask & 4))
            midpoint = anchor + (3 if mask & 2 else -3)
            power = ((1 if charged else 5) if mask & 1 else (4 if charged else 2))
            expected = (anchor, 1312, midpoint - 8, midpoint + 8, power, 0 if charged else 70)
            if boxes[key] != expected:
                raise AssertionError((key, boxes[key], expected))
            if mask == 7 and path != native_path:
                raise AssertionError((key, differences(native_path, path)))
            cases.append(dict(mask=mask, **describe(path), different=differences(native_path, path)))
        rows.append(dict(x=x, charged=charged, original=describe(native_path), controls=cases))
    return dict(game="X2 USA", revision="999a448e642383ac27becbd99b747a622864db12",
                package=PACKAGE, approach=[list(v) for v in next(iter(starts.values()))],
                cases=rows)


def verify(report):
    if report.get("game") != "X2 USA" or report["package"] != PACKAGE or report["approach"] != [
            [1831, 0], [1830, 1], [1830, 1], [1830, 1]]:
        raise ValueError("Wrong package or wall approach")
    if [(r["x"], r["charged"]) for r in report["cases"]] != CASES:
        raise ValueError("Unexpected route order")
    common = set(range(8))
    for case in report["cases"]:
        n, forms = case["original"], case["controls"]
        charged, near = case["charged"], case["x"] == 1888
        age = (15 if near else 20) if charged else (7 if near else 16)
        expected = dict(visits=25 if near else 37, hits=list(range(age, age + (4 if charged else 1))),
                        hp=[3, 2, 1, 0] if charged else [0],
                        endX=(1858 if near else 1857) if charged else (1852 if near else 1923),
                        debit=64 if charged else 128, drops=[age + 3] if charged else [])
        if n != expected or [f["mask"] for f in forms] != list(range(8)):
            raise ValueError("Unexpected native ticks or missing control")
        for f in forms:
            diff, missing, extra = f["different"]
            if min(diff, missing, extra) < 0 or diff > min(f["visits"], n["visits"]) or (
                    n["visits"] - missing != f["visits"] - extra or missing and extra):
                raise ValueError("Inconsistent overlap")
            if any(f["different"]):
                common.discard(f["mask"])
            elif any(f[k] != value for k, value in n.items()):
                raise ValueError("Inconsistent exact result")
    if common != {7}:
        raise ValueError("Check interaction between row, facing and wall contact")


def render(report):
    verify(report)
    def series(items):
        return ", ".join(map(str, items)) or "–"

    total = sum(f["visits"] for case in report["cases"] for f in case["controls"])
    rows = []
    for case in report["cases"]:
        x, charged = case["x"], case["charged"]
        for tag, r in (("CPU", case["original"]), ("XSharp", case["controls"][0])):
            rows.append(f"| {x} | {'charged' if charged else 'ordinary'} | {tag} | {series(r['hits'])} | "
                        f"{series(r['hp'])} | {r['debit']} | {series(r['drops'])} | {r['endX']} | {r['visits']} |")
    matrix = []
    for m in range(8):
        flags = ["yes" if m & k else "–" for k in (1, 2, 4)]
        values = ["/".join(map(str, case["controls"][m]["different"])) for case in report["cases"]]
        matrix.append("| " + " | ".join([str(m), *flags, *values]) + " |")
    return f"""# B51 · X2 Strike Chain against the wall laser

**At the candidate wall, an ordinary hit defeats the four-HP
laser. A charged hook needs four successive contacts.** XSharp
`999a448e` leaves two HP on the ordinary path and defeats the
target on the first charged hit. Replacing damage alone still
starts the hits late on every route.

## Which laser

The [placement search](../native-code/x2/x2-shared-07df4f.md)
examined 32 direct markers in 13 stage streams. Stage 09 event 75
is the only right-facing candidate with two higher mount requests
to its right in the tested window. Event 75 is type 3, ID $2D,
parameter $41 at (1832, 1312). Events 74 and 84 are supporting
evidence. The player report does not uniquely establish a stage.
This test isolates the direct laser and keeps the packaged terrain.

## Separate attachment, facing and damage

1. **Wall.** The USA CPU runs $07:DF20 (file $03DF20) and
   $07:DF24 with D=$0D18, DB=$06, M8/X8. The first movement
   reaches 1831. On visit two, +$2B bit 1 is set and X stays
   1831. The compiled body goes 1831, 1830, 1830, 1830 as
   `BlockedLeft` goes false, true, true, true. Inspect the last
   pixel of the terrain correction before changing the marker.
2. **Facing.** The [laser shape](../native-code/x2/x2-actor-barite-laser.md)
   at $06:CD8A (file $034D8A) has offset −3 and half-width 8.
   Facing right puts the center at 1834 and the inclusive edges at
   1826 and 1842. `BariteLaser.Shape` already flips the offset.
   `Entity.Hitbox` mirrors the result again because `DefaultDirection`
   is left. At the managed anchor the interval is 1819–1835.
   Both width and facing matter. Check other callers of the shared
   shape before choosing where to apply the one mirror.
3. **Damage.** At $08:DAD4 (file $045AD4), D=$0D18,
   X=$10D8, DB=$06, M8/X16, row 3 reads $06:F4D4 for
   weapon $0C and $06:F4DD for $15. The values are 5 and 1.
   The compiled base damages are 2 and 4. The compiled row
   `X2CommonDamage.ClassThree` already contains 5 and 1 at those
   indexes. Check the receiver path for this laser before changing
   a global weapon constant. See [survival and reflection](../native-code/x2/x2-shared-08db02.md)
   for other receivers. Bosses and invulnerability need their own rules.

**Edge test.** The ordinary shape $06:B790 has radius 5 and the
charged shape $06:BA17 has radius 8. Fork the incoming hook at
age 7 on the near ordinary path and age 20 on the far charged
path. Center 1847 or 1850 respectively gives contact. Offsets
−2, −1 and zero hit. Offsets +1 and +2 miss. This distinguishes
an inclusive edge from strict overlap.

## Four paths through release

Age zero is the first weapon pass after a falling request.
X faces left at Y=1318. The attack checks the incoming tip before
the late hook step. HP is listed after each contact. Debit excludes
the initial $80 launch cost. Drops count the charged request
at $01:A866 separately from enemy loot. End X includes the pull.

| Start X | Form | Source | Hit ages | HP | Debit | Drop age | End X | Visits |
|---:|---|---|---|---|---:|---|---:|---:|
{chr(10).join(rows)}

A surviving hit goes to routine 8. A lethal hit goes to 6.
Ordinary routine 8 requests cleanup instead of continuing to the
wall. Charged contact returns to the saved phase, so a live
receiver can take damage again on the next visit. The near fourth
hit occurs in phase 6 while X begins moving. The far ordinary
hook reverses and returns. See also [B65](b65-strike-commands.md).

## Eight independent settings

Each cell counts **different shared visits / missing visits /
extra visits**. Compare the hit flag, both HP readings, active
state, X of the player, contact debit and charged drop request.
While live, also compare routine, phase, tip X and Y, timer,
contact and material. Storage after release has no managed peer.
The initial allocator and the control constructor are outside
this comparison. Mask 0 uses the existing damage and collision
logic. The three switches operate solely in the test fixture.

| Mask | Row 3 | Single mirror | +1 anchor | 1888 ordinary | 1888 charged | 1923 ordinary | 1923 charged |
|---:|---|---|---|---|---|---|---|
{chr(10).join(matrix)}

Only mask 7 matches all 124 reference visits. A single mirror
without the extra pixel suffices on two of the four paths when
combined with row 3. The other two exercise the exact boundary.
The +1 control isolates a correction at this wall. It does not
establish a general coordinate offset.

## Reproduce

The [comparison](../../../tools/parity/native_x2_strike_laser.py)
checks the stage digest, 20 source documents and compiled symbols
at `{report["revision"]}`. It uses the real laser, collision,
`Weapon.Hit`, hook state machine and terrain probe for {total}
managed visits. The fixture calls the steps explicitly, uses a
fixed gun offset (−25, −8), applies the pull, counts item requests
and omits loose pickups, other actors, full player motion and
rendering. The power assignment follows the damage branch of
`Sync`. The diagnostic switches leave the assemblies unchanged.
The independent CPU series uses the approved X2 USA image. These
tests do not certify the full stage or the screenshot.

Run `python tools/parity/native_x2_strike_laser.py` for the public
[receipt](b51-strike-laser.json). For both live paths, set
`XSHARP_TEST_ROM_X2` and `XSHARP_TEST_CLOCK_BUILD` to the private
image and the .NET 9 XSharp.Tests output directory with portable
symbols and the X2 enemy assembly. Add `--compare` to verify both
inputs or `--compare --write` to regenerate the report and receipt.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare:
        parser.error("Regeneration requires --compare")
    path = DEST.with_suffix(".json")
    if args.compare:
        data = compare(native(), parse(managed(Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]))))
    else:
        data = json.loads(path.read_bytes())
    for target, text in ((path, json.dumps(data, indent=2) + "\n"), (DEST.with_suffix(".md"), render(data))):
        if args.write:
            target.write_text(text, encoding="utf-8")
        elif target.read_text(encoding="utf-8") != text:
            raise SystemExit("Stale " + target.name)
    print("Checked four B51 routes at eight managed settings")


if __name__ == "__main__":
    main()
