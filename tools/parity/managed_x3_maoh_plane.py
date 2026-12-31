"""B362. Audit X3 Maoh's packaged background clock under the managed door freeze."""
import argparse
from copy import deepcopy
from dataclasses import dataclass
from pathlib import Path

import native_x3_maoh_room as native
from linux_movie_audit import require
from managed_field_symbols import documents, source_bytes
from managed_clock_control import run_control
import managed_x3_refill_jump as host
from linux_x3_kaiser_exit import listing

REVISION = "78be450ea58391343df487a277d8339b13e9d38e"
PACKAGE = native.asm.ROOT/"XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel"
SOURCES = (*host.SOURCES[:7],
           "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
           "XSharp/Engine/Entities/Player.cs",
           "XSharp/Engine/Entities/Entity.cs",
           "XSharp/Engine/Entities/Logical/BackgroundFollow.cs",
           "XSharp/Engine/Entities/Logical/LogicalEntity.cs",
           "XSharp/Engine/Entities/Logical/ParallaxPlane.cs",
           "XSharp/Engine/Entities/Objects/BossDoor.cs",
           "XSharp/Engine/Entities/Camera.cs",
           "XSharp/Engine/IO/EntitySchema.cs",
           "XSharp/Engine/IO/JsonLevelLoader.cs",
           "XSharp/Engine/IO/LevelPackage.cs",
           "XSharp/Engine/HUDLayouts.cs")
PROBE = r"""
    void set(string name, object value) =>
        type.GetMethod("Set", instance)!.Invoke(suite, [name, value]);

    set("customLevel", new JsonLevelLoader(package));
    if (engine.CurrentGame != OriginalGame.X3 || engine.CurrentStage != 0)
        throw new InvalidOperationException("Expected X3 stage 00");
    set("freezingSpriteExceptions", new EntitySet<Sprite>());
    engine.Camera.Size = (256,224);
    var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", instance)!.GetValue(engine)!;
    actions[typeof(ParallaxPlane).AssemblyQualifiedName!] = new PrecacheAction(typeof(ParallaxPlane)) {Called = true};
    ParallaxPlane plane = engine.Entities.Create<ParallaxPlane>();
    var properties = package.Entries["entities/entities.json"].EnumerateArray()
        .Single(e => e.GetProperty("ClassName").GetString() == "env_parallax_plane").GetProperty("Properties");
    var schema = EntitySchema.Describe("env_parallax_plane", typeof(ParallaxPlane));
    plane.ApplyLevelProperties(EntitySchema.ReadProperties(schema, properties));
    if (plane.ActivationX != 6672 || plane.BackgroundTileBank != 2 || plane.BackgroundSwitchFrame != 132 ||
        plane.StartDelay != 140 || plane.FadeFrames != 127 || plane.KillOnOffscreen || plane.SpawnOnNear)
        throw new InvalidDataException("Different plane");
    package.ValidateDynamicSelectors(XSharp.Engine.Entities.Triggers.DynamicProperty.BACKGROUND_TILE, 2);
    var selected = package.DefaultResources with { BackgroundTile = 2 };
    if (!package.AvailableResourceStates.Contains(selected))
        throw new InvalidDataException("Missing selector two");
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine, selected);
    plane.Alive = true;
    plane.StartDelay = int.Parse(fields[5]);
    set("aliveEntities", new EntitySet<Entity>(plane));
    for (int t=0; t<=total; t++)
    {
        int[] sample = Array.ConvertAll(Console.ReadLine()!.Split(' '), int.Parse);
        player.Origin = (sample[0], sample[1]);
        engine.Camera.SetOrigin((sample[2]+128, sample[3]+128),false);
        if (player.Origin.X.Floor() != sample[0] || engine.Camera.LeftTop.X.Floor() != sample[2] ||
            player.Origin.Y.Floor() != sample[1] || engine.Camera.LeftTop.Y.Floor() != sample[3])
            throw new InvalidDataException($"Position changed on {t}, player {player.Origin}, camera {engine.Camera.LeftTop}");
        if (t==235 && amount!=0)
        {
            player.StartBossDoorCrossing(fields[4] != "locked");
            engine.FreezeSprites(player);
            player.InputLocked = true;
        }
        if (t==487 && amount!=0)
        {
            player.StopBossDoorCrossing();
            engine.UnfreezeSprites();
            player.InputLocked = false;
        }
        engine.BeginEntityUpdateFrame();
        if (engine.Freezing || engine.Paused || player.Freezed || !engine.CanUpdateGameplayEntity(plane))
            throw new InvalidOperationException($"Global hold on {t}");
        bool crossing = amount != 0 && t >= 235 && t < 487;
        if (engine.FreezingSprites != crossing || player.InputLocked != crossing ||
            player.CrossingBossDoor != crossing || player.DoorHoldsCameraTriggers != (crossing && fields[4] != "locked"))
            throw new InvalidOperationException($"Different door state on {t}");
        if (sample[4] != 0)
        {
            plane.PreThink();
            engine.AdvanceAfterCameraControllers(engine.FreezingSprites);
        }
        if (player.Origin.X.Floor() != sample[0] || engine.Camera.LeftTop.X.Floor() != sample[2] ||
            player.Origin.Y.Floor() != sample[1] || engine.Camera.LeftTop.Y.Floor() != sample[3])
            throw new InvalidDataException($"Unexpected movement at {t}");
        int bit(bool b) => b?1:0;
        var pos = plane.BackgroundCameraPosition;
        Console.WriteLine($"{fields[0]} {fields[4]} {fields[6]} {t} {bit(engine.FreezingSprites)} {bit(player.InputLocked)} " +
            $"{plane.FrameCounter} {bit(plane.ControlsBackground)} {bit(plane.Active)} {plane.BackgroundDarkness} " +
            $"{plane.FadeRemaining} {pos.X.Floor()} {pos.Y.Floor()} {plane.Scroll.X.Floor()} {plane.Scroll.Y.Floor()}");
    }
}
"""


def program():
    prefix = host.program().split("    player.Origin =")[0]
    prefix = prefix.replace("string? line;","var package = LevelPackage.Read(Console.ReadLine()!);\nstring? line;")
    return "using XSharp.Engine.Graphics;\nusing XSharp.Engine.IO;\nusing XSharp.Engine.Entities.Logical;\n"+prefix+PROBE



@dataclass(frozen=True)
class Route:
    views: tuple
    history: tuple
    jobs: tuple
    addresses: dict


SITES = (0x39BCEB,0x39BD11,0x39BD19,0x39BD94,0x39BDC2,0x02E936,0x02E963)


def cpu(image):
    """Branch after the BG2 reset, before the first object service."""
    current = native.begin(image)
    snapshots, history, jobs = [], [], []
    hits = {pc:[] for pc in SITES}
    emitted = False

    def step():
        t = len(snapshots)
        native.visit(current,t)
        for pc in SITES:
            if pc in current.trace:
                hits[pc].append(t)
        row = native.snapshot(current,t)
        snapshots.append(row)
        pos = current.word(0xBD), current.word(0xBF)
        history.append(pos)
        if 0x39BEF9 in current.trace:
            require((current.word(native.EVENT+8), current.word(native.EVENT+5)) == pos, "Different BG3 history")

    def advance(until,pause):
        nonlocal emitted
        while len(snapshots) <= until:
            step()
            for slot in (16,32,48):
                if current.byte(0x30+slot):
                    first = len(snapshots)-1
                    entry = current.word(0x32+slot)
                    inject = pause and entry == 0xB1FC and not emitted
                    task = native.run_job(current,slot,step,(1,) if inject else ())
                    if inject:
                        emitted = True
                    jobs.append((first,len(snapshots)-1,entry,task.admissions,
                                 getattr(task,"polls",0),tuple(getattr(task,"pauses",()))))
    advance(620,False)
    require(len(snapshots)==621 and hits[0x39BD19]==[620], "Different reset")
    baseline = deepcopy((current,snapshots,history,jobs,hits))
    result = []
    for pause in (False,True):
        if pause:
            current,snapshots,history,jobs,hits = baseline
        advance(1034,pause)
        result.append(Route(tuple(snapshots),tuple(history),tuple(jobs),hits))
    return tuple(result)

DEFAULTS = ("free","locked","panel","released","gated","skipped","loaded")
EXTRA = ("fixed","loaded")
PROFILES = ("x3","x1-strict")
DEST = native.DEST.with_name("b362-maoh-plane.md")


def sources():
    for path in SOURCES:
        original = source_bytes(path,revision=host.REVISION)
        current = source_bytes(path,revision=REVISION)
        if path.endswith("/Player.cs"):
            a = b"internal bool DoorHoldsCameraTriggers"
            b = b"public void WalkTo(Vector dest"
            require(original.split(a)[1].split(b)[0] == current.split(a)[1].split(b)[0],
                    "Different player door methods")
        elif path.endswith("/BossDoor.cs"):
            for code in (b"player.StartBossDoorCrossing(SinglePanel);",b"Engine.FreezeSprites(player, effect);",
                         b"Engine.Player.InputLocked = true;",b"Engine.Player.StopBossDoorCrossing();",
                         b"Engine.UnfreezeSprites();"):
                require(code in original and code in current, "Different door callbacks")
            require(b"internal bool RoomPanel => X3VerticalPass;" in current
                    and b"internal bool RoomPanel => X3VerticalPass &&" in original, "Different panel types")
        else:
            require(current == original,f"Changed source {path}")
    for revision in (host.REVISION,REVISION):
        require(source_bytes(PACKAGE.relative_to(native.asm.ROOT).as_posix(),revision=revision) ==
                PACKAGE.read_bytes(),"Changed packaged X3 stage")
    require(native.package() == (6672,132,140,127,30,6910,157),"Changed level settings")


def delay(route):
    """Include the first post-reset visit, the six service durations and the restoration pass."""
    grants = sum(row[3] for row in route.jobs if row[0] > 620)
    return 132 + 1 + grants + 1


def call(t, policy, duration):
    if policy not in DEFAULTS+EXTRA or duration < 140:
        raise ValueError("Unexpected clock control")
    if policy in ("free","locked","panel"):
        return True
    if policy == "released":
        return t >= 487
    if policy == "skipped" and 488+140 <= t < 488+duration:
        return False
    return t >= 488


def commands(routes):
    yield str(PACKAGE)
    for profile in PROFILES:
        for k,route in enumerate(routes):
            duration = delay(route)
            for policy in DEFAULTS if k == 0 else EXTRA:
                wait = duration if policy=="loaded" else delay(routes[0]) if policy=="fixed" else 140
                yield f"{profile} 16 {int(policy!='free')} {len(route.views)-1} {policy} {wait} {k}"
                for v in route.views:
                    yield " ".join(map(str,(*v.pilot[:2],*v.camera,int(call(v.t,policy,duration)))))


def run(directory,routes):
    directory = directory.resolve(strict=True)
    sources()
    stream = list(documents(directory,SOURCES,revision=host.REVISION))
    stream.extend(commands(routes))
    return run_control(directory,program(),stream)


@dataclass(frozen=True)
class Plane:
    count: int
    controls: int
    active: int
    darkness: int
    remaining: int
    bg2: tuple
    bg3: tuple


def parse(lines,routes):
    """Validate both profile sweeps independently before comparing every output field."""
    samples = iter(lines)
    by_group = {}
    for profile in PROFILES:
        for k,route in enumerate(routes):
            duration = delay(route)
            for policy in DEFAULTS if k==0 else EXTRA:
                rows, calls = [], 0
                for t in range(len(route.views)):
                    fields = next(samples).split()
                    require(len(fields)==15 and fields[:3]==[profile,policy,str(k)],"Different control order")
                    n,frozen,locked,age,owns,active,darkness,remaining,bx,by,sx,sy = map(int,fields[3:])
                    expected = int(policy!="free" and 235<=t<487)
                    calls += call(t,policy,duration)
                    require((n,frozen,locked,age)==(t,expected,expected,calls),
                            f"Changed controller admission, {profile}, {policy}, {t}")
                    require(owns in (0,1) and active in (0,1) and 0 <= darkness <= 31 and 0 <= remaining <= 127,
                            "Changed field width")
                    rows.append(Plane(age,owns,active,darkness,remaining,(bx,by),(sx,sy)))
                if profile==PROFILES[0]:
                    by_group[k,policy] = tuple(rows)
                else:
                    require(by_group[k,policy] == tuple(rows),f"Profile difference on {policy}")
    require(next(samples,None) is None, "Trailing host records")
    return by_group


def milestones(rows):
    """The color may be clear before the descending counter expires."""
    def first(predicate):
        return next(i for i,x in enumerate(rows) if predicate(x))
    return (first(lambda x:x.remaining), first(lambda x:x.controls), first(lambda x:x.active),
            first(lambda x:x.active and not x.remaining), first(lambda x:x.active and x.bg2[1]>1136),
            first(lambda x:x.active and x.bg2[1]>=1293))


def mismatches(route,rows):
    fade, scroll, plane = [], [], []
    for v,bg3,r in zip(route.views,route.history,rows,strict=True):
        if any((channel&31) != r.darkness for channel in v.fade):
            fade.append(v.t)
        if v.t>=620 and (not r.controls or v.bg2!=r.bg2):
            scroll.append(v.t)
        if v.t>=route.addresses[0x39BD94][0] and (not r.active or bg3!=r.bg3):
            plane.append(v.t)
    return tuple(fade),tuple(scroll),tuple(plane)

DISPATCH = (
    (0x39BCE4,16,8,"Event $10. Compare X to the threshold 6672."),
    (0x39BCE9,8,8,"SEP left C intact. Carry clear keeps waiting."),
    (0x39BCEB,8,8,"Carry set. Two increments select phase two."),
    (0x39BCF0,8,8,"Count from one. Bits 2–6 set the fade shadows."),
    (0x39BD11,8,8,"At 124, set $C1 to $13 and wait eight calls."),
    (0x39BD19,8,8,"After the wait, reset BG2 and set its offsets."),
    (0x39BD30,8,8,"Z clear on busy $0040. Do not post the first selector yet."),
    (0x39BD41,8,8,"Request the first object service."),
    (0x00B762,16,16,"First poll from the reader before the first control byte."),
    (0x008187,16,16,"Narrow A. This caller retains word indexes."),
    (0x008189,8,16,"N follows the high bit of the supplied status."),
    (0x00818C,8,16,"The extra yield takes this branch on poll one."),
    (0x39BD56,8,8,"Wait on $0040 before each tile request."),
    (0x39BD67,8,8,"Test the tile busy bit in $1F5D."),
    (0x39BD69,8,8,"Wait for bit two to clear."),
    (0x39BD75,8,8,"Tile selector five ends the sequence."),
    (0x39BD80,8,8,"Initialize the BG3 history with an X offset of 192."),
    (0x39BD8D,8,8,"Restore $17. Fall through to the first descending visit."),
    (0x39BD94,8,8,"Update BG3 before decrementing the fade."),
    (0x39BD97,8,8,"Start at 127. Preserve Z from DEC across the writes."),
    (0x39BDAA,8,8,"If the counter is still nonzero, return before the wait."),
    (0x39BDC2,8,8,"After the following 30 visits, publish one."),
    (0x02E928,16,8,"Maoh. Check X against 6910 before reading readiness."),
    (0x02E934,16,8,"Return if the low byte of $7F:CDA0 is zero."),
    (0x02E937,16,8,"Store D=$0D18 as the boss reference."),
    (0x02E965,16,8,"Increase BG2 Y offset once after decrementing body Y."),
)


def table(rows,routes):
    lines = []
    headings = {"free":"Free", "locked":"Lock", "panel":"Lock plus trigger hold",
                "released":"Start on release", "gated":"Start on event",
                "skipped":"Skip calls", "loaded":"Service count", "fixed":"Fixed delay"}
    for (k,name),samples in rows.items():
        times = milestones(samples)
        totals = [len(values) for values in mismatches(routes[k],samples)]
        cells = [str(k),headings[name],*map(str,times),*map(str,totals)]
        lines.append("| "+" | ".join(cells)+" |")
    return "\n".join(lines)


def verify(routes,rows):
    for k,route in enumerate(routes):
        require(len(route.views)==1035 and delay(route)==165+k,"Different route length or job count")
        require([r[2:4] for r in route.jobs] ==
                [(0xB1FC,11),(0xB1FC,3+k),(0xB5CC,9),(0xB1FC,3),(0xB5CC,8),(0xB1FC,3),(0xB5CC,5)],
                "Different object and tile sequence")
        require(route.jobs[1][4:] == (1655,((1,1,96,130,8192,698),) if k else ()),
                "Different stack or resource yield")
        expected = ([488],[612],[620],list(range(653+k,780+k)),[809+k],[810+k],list(range(811+k,968+k)))
        require(tuple(route.addresses.values()) == expected,"Different transition code")
        require(mismatches(route,rows[k,"loaded"]) == ((),(),()), "Different timing under supplied grants")
        require(route.history[653+k] == (576,0) and route.views[653+k].layers == 0x17 and
                route.views[652+k].layers == 0x13, "Changed first BG3 tracking step")
    require(routes[0].views[:621] == routes[1].views[:621], "Different fork point")
    require(rows[0,"panel"] == rows[0,"locked"] == rows[0,"free"],"Door hold changed the controller")


def render(image,routes,rows):
    verify(routes,rows)
    baseline, held = routes
    switched = rows[0,"panel"]
    extended = rows[0,"loaded"]
    skipped = rows[0,"skipped"]
    target = f"https://github.com/sharivan/XSharp/blob/{REVISION}"
    return f"""# B362 · Maoh's background keeps counting during the door lock

**The packaged plane latches 107 visits before the original
event.** With the X3 stage 00 player and camera positions,
both X3 and visiting strict X1 give the same result. Freezing
sprites, holding player input and setting the camera trigger
hold still let the plane run. At the native door release on
visit 487 its background darkness is already
{switched[487].darkness} of 31. The event has yet to start the fade.

## Door, fade and rise

The [original checkpoint 2 control](b362-maoh-room.md) supplies
one player position and one camera position per gameplay visit.
At 381 the player reaches X=6672 while the door is in mode six.
The [event record](../native-code/x3/x3-event-0f.md) already
exists, but its dispatch begins at 487. Only the following call
on 488 takes the threshold branch. The first increase to
darkness one is at 492.

In the compiled host the first threshold crossing starts the
plane on 381. The first nonzero darkness is at 385. BG2
ownership starts at 513 and the BG3 scenery becomes
active at 521. The original BG2 reset is at 620. The BG3
main-screen bit returns on 653. This is a comparison between
the managed `Active` transition and the native restoration.
Neither is a timestamp for an observed display.

The table gives the first visit for each change. Start means
threshold accepted. Switch means `ControlsBackground` becomes
true. Descend means `Active` and the first decrement of the
127-count fade. Done is counter zero. First and last rise
use the motion from Y=1136 to 1293. The last three columns
count visits with at least one unequal field in each group.

| Extra reader yields | Managed control | Start | Switch | Descend | Done | First rise | Last rise | Fade | BG2 | BG3 |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{table(rows,routes)}

* **Free, lock and lock plus trigger hold.** Dispatch on every
  visit. The last two add the door calls at 235 and 487,
  using both values of `DoorHoldsCameraTriggers`. All 1,035
  results agree between these three runs, including the
  plane's frame counter. The [sprite freeze]({target}/XSharp/Engine/BaseEngine.cs#L2688-L2703)
  excludes sprites outside the exception set. The plane
  inherits `LogicalEntity`. It passes the
  [after-camera test]({target}/XSharp/Engine/BaseEngine.cs#L2419-L2428).
* **Start on release or event.** Delay the first call until
  487 or 488. Starting on release is still one visit early
  for the switch. Starting on the event matches the switch
  but leaves the descending fade 25 visits early.
* **Skip calls.** Start on 488 and suppress 628–652. This
  gives exactly the observed darkness. It loses 36 visits
  of BG2 agreement, from 628 through 663. At 653 the
  managed scroll is {skipped[653].bg2}, compared to
  {extended[653].bg2} with continuous tracking.
* **Service count.** Start on 488. Keep the switch at elapsed
  132 and supply a delay derived from the actual loader calls.
  Both profiles match the 1,035 sets of low five fade bits
  and the 415 BG2 positions from the reset onward. They also
  match all {len(baseline.views)-653} active BG3 positions
  on the first route and {len(held.views)-654} on the second.
* **Fixed delay.** Reuse the first route's 165 on the second
  route. A one-visit lead changes 31 fade samples,
  157 BG2 positions and 16 BG3 positions.

## Count the service visits

After the switch, slot `$10` runs `$00:B1FC` and slot
`$20` runs `$00:B5CC` for each of the three requests.
The six durations on the first route are 3, 9, 3, 8, 3
and 5 visits. There is one completion dispatch after the
last job, then the restoration. The observed delay is
132 + 31 + 2 = {delay(baseline)}. The
[package expression]({target}/ROMExporter/LevelWriter.Animations.cs#L127-L144)
uses 132 + 6 + 2 = 140, the immediate completion case.
The earlier 11-visit request at 487 starts before reset
and is excluded.

The second route forks just after 620. Supply the high bit
of `$09CE` at only the first `$00:8189` status poll of
the first post-reset object service. The reader is in slot
`$60` for resource `$82` with 8,192 bytes remaining.
The loader takes four visits instead of three. It still
makes 1,655 polls. Each saved stack returns with P, S, X
and Y checked. The other five service durations stay fixed.
The observed delay becomes {delay(held)}. These two schedules
are CPU controls, so neither delay is a universal constant.

On the baseline the BG2 position is (0,0) at 620,
(3372,880) at 621 and (3648,1136) at 653. At that last
step, the BG3 target is (832,0) and history starts at (192,0).
The first corrected X is 576, one page before the target.
The original [boss routine](../native-code/x3/x3-actor-50.md)
reads the ready flag on 810 after its publication on 809.
Its first rise on 811 increments `$1EA4` from 1008 to 1009.
With camera Y=258, the actual BG2 Y becomes 1138.
The offset is incremented 157 times. The managed comparison
uses both camera coordinates, including the shake.

### Selected instructions

A and X give widths in bits. File offsets assume headerless
LoROM. Event D is `$1D78`. Actor D is `$0D18`.

```asm
{listing(image,DISPATCH)}
```

## Engine boundaries and reproduction

The .NET 9 Release build is `ce0f310a6`. This test checks 19
portable PDB documents. Seventeen match `78be450ea` byte for
byte. In the other two, the player entry and release methods
and the relevant door calls agree. [The newer door]({target}/XSharp/Engine/Entities/Objects/BossDoor.cs#L80-L86)
uses the single-panel hold for the X3 vertical passage. The
control calls both variants directly. Movement changes during
crossing do not enter the test because each player position
comes from the original X3 run.

The test reads the actual stage package, validates selector
two and applies the authored plane properties through
`EntitySchema`. The stage is bound to the in-memory player
fixture. Bank two is preselected so its setter needs no new
graphics allocation. The plane is the only entity in the
post-camera set. The test calls `PreThink` and
`AdvanceAfterCameraControllers`, with sprite freeze and
player lock supplied on the stated interval. The camera is
positioned without fixture map clamping. The two delay
experiments change the controller inputs in memory.
The [plane code]({target}/XSharp/Engine/Entities/Logical/ParallaxPlane.cs#L71-L126)
and the package remain unchanged.

The original comparison masks `$CB–$CD` to five bits,
checks `$1E9D,$1EA0` after the reset and uses
`$BD,$BF` only after the first native tracking call.
It does not compare the preexisting scenery on either plane.
Door physics, natural input in the visiting profile, asset
uploads and frame presentation need a complete stage run.
This encounter is specific to X3.

Set `XSHARP_TEST_ROM_X3` to the private USA image and
`XSHARP_TEST_X3_STAGE_BUILD` to the trusted test output.
From `tools/parity` run

```sh
python -B managed_x3_maoh_plane.py --directory "$XSHARP_TEST_X3_STAGE_BUILD"
python -B -m unittest test_x3_maoh_plane_managed
```

Add `--write` to regenerate the report.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--directory",type=Path,required=True)
    parser.add_argument("--write",action="store_true")
    args = parser.parse_args()
    image = native.asm.load_game("X3")
    routes = cpu(image)
    result = render(image,routes,parse(run(args.directory,routes),routes))
    if args.write:
        DEST.write_text(result,encoding="utf-8")
    elif DEST.read_text(encoding="utf-8") != result:
        raise SystemExit("Maoh plane report is stale")
    print("Verified the packaged Maoh plane on two loading schedules and both profiles")


if __name__ == "__main__":
    main()
