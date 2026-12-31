"""B361. Compare the X3 Mac load request with the package's available background states."""
import argparse
from dataclasses import dataclass
from pathlib import Path

import annotated_routines as asm
from linux_movie_audit import require
from managed_clock_control import run_control
from managed_field_symbols import documents, source_bytes
import managed_x3_maoh_plane as maoh
from test_x3_intro_identity import PAUSES, intro_passes, handoff_start

DEST = maoh.DEST.with_name("b361-mac-transfer.md")

SOURCES = (*maoh.host.SOURCES[:7],"XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs",
           "XSharp/Engine/Entities/Player.cs","XSharp/Engine/Entities/IPlayerControlSource.cs",
           "XSharp/Engine/Entities/Camera.cs","XSharp/Engine/IO/JsonLevelLoader.cs",
           "XSharp/Engine/IO/LevelPackage.cs","XSharp.Enemies.X3/Intro/Mac.cs",
           "XSharp.Enemies.X3/Intro/X3MacCaptureControl.cs","XSharp.Tests/X3MacCaptureTests.cs")
CHECK = r"""
    engine.Camera.Size = (256,224);
    engine.Camera.SetOrigin((4384+128,1536+128),false);
    var states = package.AvailableResourceStates.ToArray();
    if (states.Length != 112) throw new InvalidDataException("Changed package");
    var prop = XSharp.Engine.Entities.Triggers.DynamicProperty.BACKGROUND_TILE;
    package.ValidateDynamicSelectors(prop, 2);
    bool missing = false;
    try { package.ValidateDynamicSelectors(prop, 1); }
    catch (InvalidDataException ex) when (ex.Message.Contains("BACKGROUND_TILE=1")) { missing = true; }
    if (!missing) throw new InvalidDataException("Selector one is now available");
    int paired = 0;
    foreach (var state in states.Where(s => s.BackgroundTile==0))
    {
        if (!states.Contains(state with { BackgroundTile = 2 }))
            throw new InvalidDataException("Missing second bank");
        try { package.ForResources(state with { BackgroundTile = 1 }); }
        catch (InvalidDataException ex) when (ex.Message.Contains("Unknown level resource state")) { paired++; }
    }
    if (paired != 56) throw new InvalidDataException("Unexpected package states");
    var current = states.Single(s => s.ObjectTile == 4 && s.BackgroundTile == 0 && s.Palette == 4);
    typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentResourceState))!.SetValue(engine, current);
    var donor = typeof(XSharp.Enemies.X3.Mac);
    var script = donor.Assembly.GetType("XSharp.Enemies.X3.X3MacCaptureControl", true)!;
    var control = new XSharp.Enemies.X3.Mac();
    var capture = Activator.CreateInstance(script,true)!;
    var phase = script.GetProperty("Phase", instance)!;
    var timer = script.GetProperty("Timer", instance)!;
    var field = donor.GetField("objectWork", instance)!;
    donor.GetField("capture", instance)!.SetValue(control, capture);
    donor.GetField("entering", instance)!.SetValue(control, true);
    phase.SetValue(capture, Enum.ToObject(phase.PropertyType,26));
    timer.SetValue(capture,60);
    int flag(string name) => (bool)script.GetProperty(name, instance)!.GetValue(capture)! ? 1:0;
    for (int t=1; t<=total; t++)
    {
        if (t==2 && amount!=0) field.SetValue(control,amount-1);
        ((IPlayerControlSource)control).AdvancePlayerControl(player);
        if (!player.Landed || engine.CurrentResourceState != current)
            throw new InvalidDataException($"Changed floor control or active route at {t}");
        Console.WriteLine($"{profile} {amount} {t} {Convert.ToInt32(phase.GetValue(capture))} {timer.GetValue(capture)} " +
            $"{field.GetValue(control)} {flag("LoadObjects")} {flag("LoadBackground")} {flag("Completed")} " +
            $"{engine.BackgroundTile} {paired}");
    }
}
"""


def program():
    marker = '    set("freezingSpriteExceptions"'
    source = maoh.program()
    require(source.count(marker)==1,"Changed X3 host setup")
    return source.split(marker)[0]+CHECK


def run(directory):
    sources()
    directory = directory.resolve(strict=True)
    commands=list(documents(directory,SOURCES,revision=maoh.host.REVISION))
    commands.append(str(maoh.PACKAGE))
    for profile in maoh.PROFILES:
        for amount in (0,4,8,20):
            commands.append(f"{profile} 16 {amount} {62+(amount or 3)}")
    return run_control(directory,program(),commands,x3_enemies=True)


def sources():
    for path in SOURCES:
        if path.endswith("/Player.cs"):
            # The test supplies the post-entry state and no player physics.
            continue
        require(source_bytes(path,revision=maoh.host.REVISION) == source_bytes(path,revision=maoh.REVISION),
                f"Changed source {path}")
    name = maoh.PACKAGE.relative_to(asm.ROOT).as_posix()
    for revision in (maoh.host.REVISION,maoh.REVISION):
        require(source_bytes(name,revision=revision) == maoh.PACKAGE.read_bytes(),"Changed X3 package")


@dataclass(frozen=True)
class Trial:
    stalls: int
    grants: int
    start: int
    end: int
    floor: int
    release: int
    phases: tuple
    timers: tuple
    landed: int


def watch(cpu, pauses):
    """Read the owner after the fixed and player passes but before the next task service."""
    original_run = cpu.run
    samples = []
    def observe(pc,**options):
        result = original_run(pc,**options)
        if pc == 0x00D957:
            samples.append(tuple(cpu.byte(a) for a in
                                 (0x0CC8,0x0CCA,0x0D04,0x0040,0x0050,0x1F18,0x1F19,0x0A03)))
        return result

    cpu.run = observe
    try:
        return intro_passes(cpu,pauses), samples
    finally:
        del cpu.run


def original(image):
    """Use the original post-ceiling setup to vary the activity of slot $10."""
    results = []
    for pauses in ((),(1,),PAUSES[:5],PAUSES):
        p = handoff_start(image)
        data,samples = watch(p,pauses)
        first,last = data["jobs"]
        begin, end, slot, pc, grants = first
        tile, finish, worker, service, duration = last
        require((begin,end,slot,pc,grants)==(1,len(pauses)+3,16,0xB1FC,len(pauses)+3),
                "Different object job")
        require((tile,finish,worker,service,duration)==(end+1,end+8,32,0xB5CC,8),"Different tile job")
        require(tuple(r[0] for r in data["reader"]["pauses"]) == tuple(pauses),"Changed yield sequence")
        release = data["heights"][-1][0]
        actions = {pc:t for t,pc in data["events"]}
        require(tuple(actions[pc] for pc in (0x03ACB6,0x03ACCE,0x03ACDC,0x03ACF5)) ==
                (1,tile,release,release),"Different owner events")
        require((p.byte(0x1F18),p.byte(0x1F19),p.byte(0x0CC8)) == (2,0,0),"Changed release fields")
        phases = tuple(max((r[0],r[3]) for r in data["transitions"] if r[0]<=t)[1]
                       for t in range(1,release+1))
        floor = phases.index(32)+1
        require(floor == tile+60 and release == floor+1, "Changed floor admission")
        require(len(samples)==release+1 and samples[0][:7] == (1,26,60,0,0,2,0), "Changed takeover fields")
        for t,(active,offset,timer,job,task,obj,bg,flags) in enumerate(samples[1:],1):
            require((active,offset,timer) == (int(t<release),phases[t-1],min(60,max(0,floor-t))),
                    "Unexpected fixed slot state or timer")
            require((obj,bg) == (15 if t<release else 2,int(tile<=t<release)),
                    "Unexpected object or background selector")
            require((bool(job),bool(task)) == (t<=grants,tile<=t<=finish),"Different task admission")
        landed = next(i for i,v in enumerate(samples) if v[7]&4)
        require(landed<floor and samples[-1][7]&4, "Different floor timing")
        results.append(Trial(len(pauses),grants,tile,finish,floor,release,phases,
                             tuple(v[2] for v in samples[1:]),landed))
    return tuple(results)


def compare(trials,lines):
    """The host starts on the load visit. Counts above three are supplied once at the next call."""
    it = iter(lines)
    groups = []
    for profile in maoh.PROFILES:
        rows = []
        for trial in trials:
            amount = trial.grants if trial.stalls else 0
            sequence = []
            for tick,phase in enumerate(trial.phases,1):
                name,*fields = next(it).split()
                extra,t,mode,timer,busy,objects,background,done,bank,missing = map(int,fields)
                require((name,extra,t)==(profile,amount,tick),"Different profile sequence")
                expected_timer = trial.timers[t-1]
                expected_job = 2 if t==1 else max(0,trial.grants-t)
                require((mode,timer,busy)==(phase,expected_timer,expected_job),f"Changed managed call {t}")
                require((objects,background,done)==(int(t==1),int(t==trial.start),int(t==trial.release)),
                        "Difference in load or floor signal")
                require((bank,missing)==(0,56),"Different package selector coverage")
                sequence.append((mode,timer,busy,objects,background,done,bank))
            rows.append(tuple(sequence))
        groups.append(tuple(rows))
    require(groups[0] == groups[1] and next(it,None) is None, "Profile difference or trailing calls")
    return groups[0]

SITES = (
    (0x03AC67,8,8,"Seed 60 on the entry call."),
    (0x03AC69,8,8,"D=$0CC8. Store in +$3C at $0D04."),
    (0x03ACB6,8,8,"Read the current object route, two on this path."),
    (0x03ACB9,8,8,"Save it in the fixed slot."),
    (0x03ACBD,8,8,"Install temporary route $0F."),
    (0x03ACC0,8,8,"Post the object service in slot $10."),
    (0x03ACC9,8,8,"Read object status before advancing the wait."),
    (0x03ACCC,8,8,"Z clear returns without consuming any timer ticks."),
    (0x03ACD4,8,8,"Store the background selector, A=1."),
    (0x03ACD7,8,8,"Request $00:B5CC in slot $20."),
    (0x03ABD1,8,8,"At step $1E decrement +$3C, even if slot $20 is active."),
    (0x03ABD3,8,8,"With Z clear the floor check is still ineligible."),
    (0x03ACDF,8,8,"At step $20 test bit two of $0A03."),
    (0x03ACE1,8,8,"Z set means remain in this step."),
    (0x03ACEB,8,8,"Restore the saved object route."),
    (0x03ACEE,8,8,"Clear only the tile request byte."),
    (0x03ACF5,8,8,"Retire the fixed slot."),
)


def table(trials,rows):
    output = []
    for t,group in zip(trials,rows,strict=True):
        first, = [i for i,record in enumerate(group,1) if record[4]]
        output.append(f"| {t.stalls} | {t.grants} | {t.start} | {t.end} | {first} | {t.floor} | {t.release} |")
    return "\n".join(output)


def render(image,trials,rows):
    total = sum(len(r) for r in rows)
    target = f"https://github.com/sharivan/XSharp/blob/{maoh.REVISION}"
    return f"""# B361 · Mac's load signal reaches the controller but leaves the package on bank zero

**The first request is on visit 4 with uninterrupted loading.**
The compiled `IPlayerControlSource.AdvancePlayerControl` raises
`LoadBackground` through its fixed actor for one visit.
The engine's background selector stays zero, including during
that call. The level package rejects selector one for all 56
object and palette combinations. These are separate checks
for the [Mac room character discrepancy](b361-mac-room.md).

## Follow the fixed slot across the grant boundary

Use the [original takeover](../native-code/x3/x3-shared-03ac7c.md)
after the ceiling has opened. Entry is visit zero. The SNES
executes the character handoff and sets 60 at `$0CC8+$3C`.
Begin the compiled comparison at the next call, step `$1A`,
with the same timer and the entry accepted. Count one call
per visit. All columns except the first two are visit numbers.
The last two columns are equal on the CPU and the host.

| Reader yields | Object grants | Native tile request | Last tile service | Managed signal | Floor test enabled | Release |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{table(trials,rows)}

* The first row uses the actual [Mac handler]({target}/XSharp.Enemies.X3/Intro/Mac.cs#L220-L254)
  with no change to its work counter. It sets three when
  `LoadObjects` is true on visit 1 and decrements immediately.
  The outgoing values are 2, 1 and 0. On visit 4
  [the control]({target}/XSharp.Enemies.X3/Intro/X3MacCaptureControl.cs#L130-L145)
  leaves `WaitForLoad` and requests the background.
* Other rows exercise schedules that require more than three
  grants. The CPU receives one high status at the first resource
  poll, the first five polls from the prior 17-yield schedule,
  or all 17 of those designated polls. The host is supplied
  the corresponding remaining work **once**, before visit 2.
  Keeping the built-in count of three would leave the request
  at visit 4, up to 17 calls early in these controls.
* After each owner and player pass, before the next job
  service, CPU status `$0040` is nonzero through the last
  object grant. The next call posts slot `$20` and sets
  `$1F19=1`. The timer is still 60 then. On the next visit
  it becomes 59 while `$0050` remains active. The eighth
  and final tile service sees 53. Polling tile completion
  before starting this timer would introduce a new delay.
* Player floor bit two at `$0A03` first appears at
  {trials[0].landed} in each CPU run. The owner waits until
  after the timer reaches zero to test it. On release the
  object route returns from `$0F` to `$02` and the tile
  request clears. There is no reverse tile upload at that
  point. Keep the last transfer distinct from its request byte.

The four schedules give {total} fixed-slot calls per profile.
The step, timer, object and tile signals and completion agree
at every tested call under the stated inputs. Both the X3
and strict X1 profiles keep package state (4,0,4). This is
the test state for object, background and palette respectively.
Its first selector is a packaged scene value. The temporary
SNES job selector is a separate field.

## What the package rejects

Read stage 00 with the actual `LevelPackage.Read` and bind
its `JsonLevelLoader` to the test engine. The 112 available
states contain 56 triples with background zero. For each,
keeping object and palette unchanged and substituting two
gives another available triple. Substituting one causes
[`ForResources`]({target}/XSharp/Engine/IO/LevelPackage.cs#L149-L158)
to report an unknown state. The independent
[`ValidateDynamicSelectors`]({target}/XSharp/Engine/IO/LevelPackage.cs#L47-L66)
check also accepts two and rejects one.

The fixed actor's signal alone does not change the selected
resource state. The caller handles `LoadObjects` but has no
matching selector write for `LoadBackground`. Exposing the
signal to a resource consumer would still require a valid
bank in the package. Check the replacement foreground tiles
at the [existing room coordinates](b361-mac-room.md#camera-crossing-and-the-linked-actors)
after the seven publications, and keep them separate from
[Maoh's later bank two](b362-maoh-plane.md).

### Selected instructions

A and X give widths in bits. File offsets assume headerless
LoROM. The owner is at D=`$0CC8`. All step numbers in the
comments are byte offsets into its dispatch.

```asm
{maoh.listing(image,SITES)}
```

## Boundaries and regeneration

The compiled control uses .NET 9 Release `ce0f310a6`. It
checks 16 portable PDB documents, including Mac and the fixed
actor. Fifteen are identical at `78be450ea`. Player code
changed. The host supplies a grounded player throughout, calls
the control source directly and reads the engine state
afterward. It skips the entry itself, source selection,
player physics, HUD, room traversal, graphics upload and
rendering. No additional caller is inferred. The original CPU
uses the post-ceiling fixture and the checked reader yields
from [the takeover tests](../../../tools/parity/test_x3_intro_identity.py).
This comparison is specific to X3 stage 00.

Set `XSHARP_TEST_ROM_X3` to the pinned private USA image and
`XSHARP_TEST_X3_STAGE_BUILD` to the trusted test output.
From `tools/parity` run

```sh
python -B managed_x3_mac_transfer.py --directory "$XSHARP_TEST_X3_STAGE_BUILD"
python -B -m unittest test_x3_mac_transfer_managed
```

Add `--write` to regenerate the report.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--directory",type=Path,required=True)
    parser.add_argument("--write",action="store_true")
    args = parser.parse_args()
    image = asm.load_game("X3")
    trials = original(image)
    result = render(image,trials,compare(trials,run(args.directory)))
    if args.write:
        DEST.write_text(result,encoding="utf-8")
    elif DEST.read_text(encoding="utf-8") != result:
        raise SystemExit("Mac transfer report is stale")
    print("Verified four grant schedules and all 56 missing package states")


if __name__ == "__main__":
    main()
