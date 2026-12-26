"""Check X2 buster pose and facing on a stage-twelve landing."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x2_bank08_landing import BUTTONS, NATIVE, SCENARIOS, floor_gun_samples


DEST = asm.ROOT / "docs/parity/native-floor-gun"
FILES = ("XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/PlayerGunOrigin.cs",
         "XSharp/Engine/Entities/PlayerBusterCharge.cs", "XSharp/Engine/BaseEngine.cs",
         "XSharp.Gameplay.X2/PlayerWeaponController.cs", "XSharp.Gameplay.X2/X2GunPoseClock.cs",
         "XSharp.Gameplay.X2/NativeBuster.cs", "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
         "XSharpShared/Engine/Players/X2/BusterAnimationData.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
         "tools/parity/test_x2_crab_rematch.py", "tools/parity/test_x2_bank01_pickups.py",
         "tools/parity/test_x2_bank08_landing.py", "tools/parity/native_floor_gun.py")
MANAGED = "visit x y vx vy state count allocations pose shotRight sourceX sourceY shotX shotY facing".split()
SCENE_NAMES = ("Shot", "Shot + Left", "Shot + Right", "Shot + Left + Jump")
CASES = [f"x2floor-{tick}-{mode}" for tick, mode in SCENARIOS]
COLUMNS = ("x", "y", "vx", "vy", "count", "state", "facing", "pose", "shotRight", "sourceX", "sourceY", "shotX", "shotY")
STATES = {2: 0, 3: 2, 4: 4, 5: 6, 6: 6, 7: 8, 8: 10}
CS_NAME = "CrabFloorGunResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2FloorGun"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    public static IEnumerable<object[]> ResearchX2FloorGunCases()
    {
        for(int t=79;t<=84;t++)
            for(int mode=0;mode<=3;mode++)
                yield return new object[]{t,mode};
    }

    [Theory]
    [MemberData(nameof(ResearchX2FloorGunCases))]
    public void ResearchX2FloorGun(int shotTick,int mode)
    {
        const BindingFlags priv = BindingFlags.NonPublic | BindingFlags.Instance;
        var precache = (Dictionary<string,PrecacheAction>)typeof(BaseEngine).GetField("precacheActions",priv)!.GetValue(engine)!;
        foreach(var t in new[]{typeof(PlayerWeaponController),typeof(NativeBuster)})
            precache[t.AssemblyQualifiedName!] = new PrecacheAction(t){Called=true};
        var sheets = (Dictionary<string,int>)typeof(BaseEngine).GetField("spriteSheetsByName",priv)!.GetValue(engine)!;
        sheets["X Weapons"]=0;
        var ctrl=engine.Entities.Create<PlayerWeaponController>().Target;
        NativeBuster? weapon=null;
        var req=ObserveWeaponRequestsWithoutAllocatingEntities(p=>
        {
            weapon=(NativeBuster)typeof(PlayerWeaponController).GetMethod("Create",priv)!.Invoke(
                ctrl,new object[]{p,PlayerWeaponKind.Lemon,false})!;
        });
        engine.PlayerProfile=PlayerProfile.X2;
        engine.PlayerBuster=BusterProfile.X2;
        var player=StandingPlayer(PlayerPhysicsProfile.FromName("x2"));
        player.Origin=(128,303);
        player.Direction=Direction.RIGHT;
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        int Sub(FixedSingle value)=>value.RawValue>>8;
        var output=new List<int[]>();
        for(int t=40;t<=shotTick;t++)
        {
            Keys keys=t>=44 && t<60 ? Keys.JUMP: Keys.NONE;
            if(t==shotTick) keys=Keys.SHOT|(mode==0?Keys.NONE:mode==1?Keys.LEFT:mode==2?Keys.RIGHT:Keys.LEFT|Keys.JUMP);
            ctrl.BeforePlayerUpdate(player);
            player.Tick(keys,animate:true);
            ctrl.AfterPlayerMotion(player);
            var aim=player.RequestedPhysicsOrigin;
            var gun=weapon==null?Vector.NULL_VECTOR:X2BusterControl.GunOrigin(aim,weapon.PoseIndex,weapon.FacingRight);
            output.Add([t,Sub(player.Origin.X),Sub(player.Origin.Y)+640*256,Sub(player.Velocity.X),Sub(player.Velocity.Y),
                (int)player.State,player.LandingUpdatesRemaining,req.Count,weapon?.PoseIndex??255,
                weapon?.FacingRight==true?1:0,Sub(aim.X),Sub(aim.Y)+640*256,
                gun.X.Floor(),gun.Y.Floor()+640,player.Direction==Direction.RIGHT?1:0]);
        }
        Assert.Equal(PlayerWeaponKind.Lemon,Assert.Single(req));
        var root=System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root,$"x2floor-{shotTick}-{mode}.json"),JsonSerializer.Serialize(output));
    }
}
"""


def native():
    return floor_gun_samples(asm.load_game("X2"))


def verify_timeseries(rows, tick, managed):
    columns = MANAGED if managed else NATIVE
    visits.require_visits([[r[k] for k in columns] for r in rows], tick - 39, len(columns), first=40)
    first = rows[0]
    if (first["x"], first["y"], first["vx"], first["vy"], first["facing"]) != (32768, 241408, 0, 0, 1):
        raise ValueError("Wrong initial position, direction or velocity")
    for r in rows:
        if r["facing"] not in (0, 1) or r["shotRight"] not in (0, 1):
            raise ValueError("Invalid facing")
        if managed and r["state"] not in STATES:
            raise ValueError("Unexpected managed state")
        if r["allocations"] != int(r["visit"] == tick):
            raise ValueError("Expected exactly one final request")
        if r["visit"] != tick:
            if r["pose"] != 255:
                raise ValueError("Unexpected early pose")
            continue
        if r["pose"] & 1 or not 0 <= r["pose"] <= 126:
            raise ValueError("Invalid pose displacement")
        if (r["shotX"] > r["sourceX"] // 256) != bool(r["shotRight"]):
            raise ValueError("Expected the shot in front of the chosen firing side")


def analyze(samples, observations):
    if set(samples) != set(SCENARIOS) or set(observations) != set(CASES):
        raise ValueError("Expected every input and timing combination")
    result = {}
    for key, params in zip(CASES, SCENARIOS, strict=True):
        tick, mode = params
        raw = visits.require_visits(observations[key], tick - 39, len(MANAGED), first=40)
        host = [dict(zip(MANAGED, values, strict=True)) for values in raw]
        cpu = samples[params]
        verify_timeseries(host, tick, True)
        verify_timeseries(cpu, tick, False)
        diffs = {}
        for a, b in zip(cpu, host, strict=True):
            for column in COLUMNS:
                if column in ("sourceX", "sourceY", "shotX", "shotY") and a["visit"] != tick:
                    continue
                if a[column] != (STATES[b[column]] if column == "state" else b[column]):
                    diffs.setdefault(column, []).append(a["visit"])
        def shot(r):
            return {k: r[k] for k in ("pose", "shotRight", "sourceX", "sourceY", "shotX", "shotY")}
        result[key] = dict(tick=tick, buttons=f"{BUTTONS[mode]:04X}", input=SCENE_NAMES[mode],
                           attempts=cpu[-1]["attempts"], cpu=shot(cpu[-1]), managed=shot(host[-1]),
                           differentVisits=diffs)
    return result


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    mismatches = [r for r in report.values() if r["differentVisits"]]
    def point(place):
        return f'{place["pose"]} · ({place["shotX"]}, {place["shotY"]})'
    table = [f'| {r["tick"]} | {r["input"]} | {point(r["cpu"])} | {point(r["managed"])} |'
             for r in mismatches]
    text = f"""# X2 buster on a vertical landing

[Fall and Land](../native-code/x2/x2-shared-0898cd.md) ·
[CPU test](../../../tools/parity/test_x2_bank08_landing.py) ·
[Managed fixture](../../../tools/parity/native_floor_gun.py) ·
[Comparison](comparison.json)

{len(mismatches)} of {len(report)} single-shot branches differ. Each row
gives the byte displacement for the gun pose and the initial projectile
position in pixels. A separate [CPU file](native.csv) records the first
weapon slot and all preceding player visits. The [managed file](managed.csv)
retains the associated controller samples.

| Visit | Buttons | CPU pose · (X, Y) | C# pose · (X, Y) |
| ---: | --- | --- | --- |
{chr(10).join(table)}

## Which update owns the shot

The first physical floor correction occurs on visit 79. The weapon has
already used the requested position, two pixels below the eventual
player position. On visit 80, the Fall body still has first access to
the shot request. The contact bit then enters Land. With Left held,
the CPU tries the common fire helper a third time in Walk. Only one
weapon is initialized. The first reservation retains pose 12.

On that visit, inspect the timing of the X2 ground pose capture in
[Player](../../../XSharp/Engine/Entities/Player.cs) relative to
[PlayerWeaponController.Create](../../../XSharp.Gameplay.X2/PlayerWeaponController.cs).
The managed gun uses pose 14 in this recording. The contact result,
player coordinates and requested position match. The one-pixel vertical
difference is already present in pose selection.

A simultaneous Jump and Left edge exposes another decision. On visits
80..82 the CPU takes Jump before processing held Left. Visit 84 also
selects Jump before changing facing in the idle dispatcher. Check the
facing supplied at weapon creation separately from the gun pose. On
visit 83 the CPU still processes fire before landing expires. It ignores
both Jump and Left on this visit, and both implementations agree.

## Reproduction and limits

- Start X2 USA stage 12 at checkpoint zero with the selector, completed
  map and task boundaries of the [pad test](../../../tools/parity/test_x2_crab_rematch.py).
  Count from the first gameplay visit. Hold B on visits 44..59 only.
  Fork the neutral route before each visit 79..84. Press Y once alone,
  with Left, with Right or with Left and B. Each fork ends after that visit.
- The .NET 9 test uses the production X2 profile, a local solid floor,
  starting player (128,303) and the same input from visit 40. Add 640
  to Y for comparison. The CPU fixture checks the traversed floor
  columns against the real map. No actor or event comparison is implied.
- The engine test brackets player input and physics with the weapon
  observer. The registered request callback invokes the X2 controller’s
  real creation method for one lemon and retains its pose and facing.
  It returns without spawning a live weapon. Apply the production
  X2BusterControl.GunOrigin to RequestedPhysicsOrigin after movement,
  with zero slot fractions as in the CPU trial. Later projectile motion,
  video, sound and the optional module’s installation are outside this test.
- Source coordinates and velocities are in 1/256 pixels, positive Y down.
  Compare source and shot positions only on the firing visit. The count
  is the landing timer. The two managed upward states map to ROM action 6.
  The managed columns after the case name are `{' '.join(MANAGED)}`.

Run `python -B tools/parity/native_floor_gun.py` with
`XSHARP_TEST_ROM_X2` set. Use `--compare-managed` for a fresh comparison
and add `--write` to update the recording.
"""
    docs = visits.pack(("X2",), FILES, CASES, observations, report, text, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE], (
        [key, *(r[k] for k in NATIVE)] for key, params in zip(CASES, SCENARIOS, strict=True)
        for r in samples[params]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
