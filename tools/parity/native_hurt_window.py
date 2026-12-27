"""Compare accepted X2 damage, contact admission and the first player recovery update."""
import re
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x2_late_actor_steps as cpu


DEST = asm.ROOT / "docs/parity/native-hurt-window"
FILES = (
    "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/PlayerX3HyperCharge.cs",
    "XSharp/Engine/Entities/PlayerBodyBarrier.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Graphics/Animation.cs", "XSharp/Engine/Graphics/SpriteSheet.cs",
    "XSharpShared/Engine/Consts.cs", "XSharpShared/Engine/PlayerPhysicsProfile.cs",
    "XSharp.Tests/ArmorAirDashTests.cs", "XSharp.Tests/LadderGapPhysicsTests.cs",
    "XSharp.Tests/PlayerArmFiringTests.cs", "XSharp.Tests/PlayerBusterChargeTests.cs",
    "XSharp.Tests/PlayerCaptureTests.cs", "tools/parity/test_x2_bank08_player.py",
    "tools/parity/test_x2_bank08_spikes.py", "tools/parity/test_x2_late_actor_steps.py",
    "tools/parity/native_hurt_window.py",
)
CASES = tuple(f"hurt2-{armor}-{wall}" for armor, wall in cpu.SCENARIOS)
CS_NAME = "X2HurtWindowResearch.cs"
FILTER = "FullyQualifiedName~ResearchX2HurtWindow"
NATIVE = ("t x y requestedX requestedY vx vy hurt timer action step left contact nextContact marker "
          "remaining wallExit scriptExit gravity floorReset effect inhibit combined hp").split()
MANAGED = ("t x y vx vy hurt invincible landed elapsed state blocked events firstEventAge "
           "left locked hp").split()


def durations(source):
    """Use only the timing from the host sequence. Reject unrecognized overloads or loops."""
    marker = 'sequence = spriteSheet.AddFrameSquence("TakingDamage");'
    if source.count(marker) != 1:
        raise ValueError("Expected one TakingDamage sequence")
    block = source.split(marker)[1].split("sequence = spriteSheet.AddFrameSquence(")[0]
    entries = re.findall(r"sequence\.AddFrame\(([^()]*)\);", block)
    if not entries or block.count("sequence.AddFrame(") != len(entries):
        raise ValueError("Unexpected timing source")
    clock = []
    for entry in entries:
        args = entry.split(",")
        if len(args) != 7 or not args[-1].strip().isdigit() or int(args[-1]) <= 0:
            raise ValueError("Unexpected frame duration or loop")
        clock.append(int(args[-1]))
    return clock


FIXTURE = r"""
using Moq;
using Moq.Protected;
using XSharp.Engine.Sound;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2HurtWindowResearch
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 1)]
    [InlineData(0, 2)]
    [InlineData(1, 2)]
    [InlineData(0, 3)]
    [InlineData(1, 3)]
    [InlineData(0, 4)]
    [InlineData(1, 4)]
    public void ResearchX2HurtWindow(int armor, int wall)
    {
        const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        var sheets = (List<SpriteSheet>)typeof(BaseEngine).GetField("spriteSheets", hidden)!.GetValue(engine)!;
        var hurt = sheets[0].AddFrameSquence("TakingDamage");
        foreach (var duration in new[] { __DURATIONS__ })
            hurt.AddFrame(new Box(0, 0, 32, 34), Consts.HITBOX, duration);
        var player = (LadderGapPhysicsTests.Probe)typeof(LadderGapPhysicsTests)
            .GetMethod("PrepareEquippedX3Arms", hidden)!.Invoke(host, ["x2"])!;
        engine.EquipArmor(ArmorParts.Legs, null);
        engine.EquipArmor(ArmorParts.Arms, null);
        if (armor != 0)
            engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X2));
        typeof(Player).GetMethod("ApplyConsolePhysics", hidden)!.Invoke(player, [engine.PlayerPhysics]);
        Assert.Equal(armor != 0, engine.PlayerArmorEquipment.Body?.Game == OriginalGame.X2);
        var layout = engine.World.ForegroundLayout;
        for (int x = 0; x < 256; x += 16)
            layout.AddMap((x, 192), CollisionData.SOLID);
        if (wall != 0)
            for (int y = 128; y < 192; y += 16)
                layout.AddMap((112, y), CollisionData.SOLID);
        player.Origin = (wall >= 3 ? 137 : 136, 175);
        player.GetType().GetMethod("ConfirmFloorContact", hidden)!.Invoke(player, null);
        Assert.True(player.Landed);
        var tick = player.GetType().GetMethod("Tick", hidden)!;
        void Set(string name, object value) => typeof(BaseEngine).GetField(name, hidden)!.SetValue(engine, value);
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["X Hurt"] = 0 });
        player.Direction = Direction.RIGHT;
        Assert.Equal(16, player.Health.Floor());
        player.Hurt(player, 2);
        Assert.True(player.TakingDamage);
        int Unit(FixedSingle value) => value.RawValue >> 8;
        int contact = 0, firstEvent = -1;
        player.BlockedLeftEvent += _ =>
        {
            contact++;
            if (contact == 1) firstEvent = player.TakingDamageFrameCounter;
        };
        var rows = new List<int[]>();
        for (int t = 1; t <= 32; t++)
        {
            if (t != 1) tick.Invoke(player, [wall >= 2 && (wall != 4 || t >= 6) ? Keys.LEFT : Keys.NONE, true]);
            rows.Add([t, Unit(player.Origin.X), Unit(player.Origin.Y), Unit(player.Velocity.X), Unit(player.Velocity.Y),
                player.TakingDamage ? 1 : 0, player.Invincible ? 1 : 0, player.Landed ? 1 : 0,
                player.TakingDamageFrameCounter, (int)player.State, player.BlockedLeft ? 1 : 0, contact,
                firstEvent, player.PressingLeft ? 1 : 0, player.InputLocked ? 1 : 0, player.Health.Floor()]);
        }
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, $"hurt2-{armor}-{wall}.json"), JsonSerializer.Serialize(rows));
    }
}
""".replace("__DURATIONS__", ", ".join(map(str, durations((asm.ROOT / FILES[0]).read_text(encoding="utf-8")))))


def native():
    image = asm.load_game("X2")
    return {f"hurt2-{a}-{w}": cpu.hurt_samples(image, a, w) for a, w in cpu.SCENARIOS}


def first(rows, key, expected=1):
    return next((r["t"] for r in rows if r[key] == expected), None)


def analyze(samples, measured):
    if set(samples) != set(CASES) or set(measured) != set(CASES):
        raise ValueError("Expected all ten recoil scenarios")
    outcomes = {}
    for key in CASES:
        armor, wall = map(int, key.split("-")[1:])
        left = samples[key]
        if any(set(r) != set(NATIVE) for r in left):
            raise ValueError("Invalid CPU fields")
        visits.require_visits([list(r[k] for k in NATIVE) for r in left], 32, len(NATIVE))
        raw = visits.require_visits(measured[key], 32, len(MANAGED))
        right = [dict(zip(MANAGED, r, strict=True)) for r in raw]
        x = 137 if wall >= 3 else 136
        if any((r["x"], r["y"], r["hurt"]) != (x*256, 175*256, 1) for r in (left[0], right[0])):
            raise ValueError("Mismatched starting position or hurt request")
        events = 0
        for a, b in zip(left, right, strict=True):
            button = int(wall >= 2 and a["t"] >= (6 if wall == 4 else 2))
            if (a["left"], b["left"], b["locked"]) != (button, button, 0):
                raise ValueError("Unexpected held input or input lock")
            if any(b[k] not in (0, 1) for k in ("hurt", "invincible", "landed", "blocked")):
                raise ValueError("Invalid managed state bit")
            if any(a[k] not in (0, 1) for k in ("hurt", "wallExit", "scriptExit", "gravity", "floorReset", "effect")):
                raise ValueError("Invalid CPU state bit")
            if not events <= b["events"] or b["elapsed"] < 0:
                raise ValueError("Invalid contact or update count")
            if b["firstEventAge"] < -1 or (b["firstEventAge"] == -1) != (b["events"] == 0):
                raise ValueError("Missing or spurious wall observation")
            if events and b["firstEventAge"] != right[b["t"]-2]["firstEventAge"]:
                raise ValueError("First contact age changed")
            events = b["events"]
        exit_cpu, exit_host = first(left, "hurt", 0), first(right, "hurt", 0)
        if exit_cpu is None or sum(a["wallExit"] + a["scriptExit"] for a in left) != 1:
            raise ValueError("Expected one CPU exit")
        mismatch = [a["t"] for a, b in zip(left, right, strict=True) if a["hurt"] != b["hurt"]]
        motion = [a["t"] for a, b in zip(left, right, strict=True) if (a["x"], a["y"]) != (b["x"], b["y"])]
        outcomes[key] = dict(
            armor=armor, x=x, wall=bool(wall), samples=len(left), heldFrom=first(left, "left"),
            cpuHP=left[0]["hp"], managedHP=right[0]["hp"],
            cpuEntryVY=left[0]["vy"], managedEntryVY=right[0]["vy"],
            cpuFirstWall=next((a["t"] for a in left if a["contact"] & 2), None),
            managedFirstWall=first(right, "blocked"), managedFirstEvent=first(right, "events"),
            managedEvents=events, managedEventAge=right[-1]["firstEventAge"] if events else None,
            cpuExit=exit_cpu, managedExit=exit_host, cpuExitAction=left[exit_cpu-1]["action"],
            cpuTimerStart=first(left, "timer", 60), managedInvincibleStart=first(right, "invincible"),
            differentRecoilVisits=len(mismatch), firstRecoilDifference=mismatch[0] if mismatch else None,
            firstPositionDifference=motion[0] if motion else None,
            differentHPVisits=sum(a["hp"] != b["hp"] for a, b in zip(left, right, strict=True)),
        )
    return outcomes


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)
    different = sum(r["differentRecoilVisits"] for r in report.values())
    hp = sum(r["differentHPVisits"] for r in report.values())
    lines = []
    for r in report.values():
        cells = [r["armor"], r["x"], "yes" if r["wall"] else "no", r["heldFrom"], r["cpuFirstWall"],
                 r["managedFirstEvent"], r["managedEventAge"], r["cpuExit"], r["managedExit"],
                 r["differentRecoilVisits"], r["firstPositionDifference"]]
        lines.append("| " + " | ".join("—" if n is None else str(n) for n in cells) + " |")
    text = f"""# X2 damage and the first update out of recoil

[CPU steps](../native-code/x2/x2-shared-089a1a.md) ·
[Trajectory controls](../../../tools/parity/test_x2_late_actor_steps.py) ·
[Managed replay](../../../tools/parity/native_hurt_window.py)

With the same two-point request, the X2 USA CPU starts at an upward
speed of 512 subpixels per update without Body and 256 with Body.
The historical [player](../../../XSharp/Engine/Entities/PlayerX3HyperCharge.cs)
uses 512 in both cases. CPU and managed recoil states differ on **{different}
of 320** paired visits. HP differs on **{hp}** visits. The accepted hit
leaves 14 HP without Body and 15 with it.

**Exit** is the first observation outside action $0E on the CPU or
outside TakingDamage in C#. Visit one captures the initial impulse in
each run. The CPU contact column gives the first visit with the left
contact available to the action. The C# event records the first
BlockedLeft callback and its TakingDamageFrameCounter. A dash means
the condition was absent through the 32 samples. Position refers to the
player origin after terrain resolution.

| Body | X | Wall | Left held from | CPU contact | C# event | Event age | CPU exit | C# exit | Recoil mismatches | First position difference |
| ---: | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(lines)}

## Why moving the start one pixel matters

- At X=136, the C# wall event occurs once at age two.
  [Player.OnBlockedLeft](../../../XSharp/Engine/Entities/Player.cs)
  requires age four. Continuous contact generates no further callback.
  The CPU reads the combined contact every visit. With left held, it
  sees the matching direction on visit six, starts 60 in +$6B, selects
  $12/00 and integrates once more before the terrain pass.
- At X=137, the first C# event occurs at age four. Left held from two
  ends recoil on five. Starting left one visit later than the event,
  on six, leaves C# in recoil through 28. Both inputs trigger the CPU
  exit on eight. The no-input wall control at X=136 confirms that
  contact without held direction is insufficient in both systems.
- Without a wall request, the CPU observes the old script sign before
  advancing the script. Its first idle update is 31 without Body or
  22 with Body. In the neutral X=136 runs the first ground reset
  occurs on 18 or 10. An additional CPU control at Y=96 yields the
  same release times into falling $08/02. The timer expires 60
  visits after the exit but the combined inhibit saved earlier in
  that update remains set through the decrement to zero.

## Reproduce the control

1. Set a fixed camera and face right, at rest and at 16 HP. Use a
   synthetic solid floor at Y=192, starting Y=175. For wall cases,
   add the solid column X=112..127, Y=128..191. Supply the listed
   horizontal held state directly, with no new directional edge
   required by the CPU wall branch.
2. The CPU test calls $08:DBE4 before the first $00:CE73. The player
   consumes $8E on visit one. Later passes combine the previous +$2B
   and +$2C at $08:943A. The CPU rows also sample requested position
   when $00:CF12 runs before terrain correction. With Body, X=136
   and left from two, the correction on six adds two integer Y pixels.
3. The managed fixture equips X2 Body when selected, uses the X2
   physics profile and calls `player.Hurt(player, 2)`. Visit one is
   the state immediately after that call. Later visits run
   [Probe.Tick](../../../XSharp.Tests/LadderGapPhysicsTests.cs)
   with animation enabled. Each invokes input, OnThink, OnPostRender
   and physics in that order. The test adds an empty TakingDamage
   sequence to the device-free sheet, using only the durations read
   from [Player.cs](../../../XSharp/Engine/Entities/Player.cs). The
   historical sequence totals 28 advances. Collision callbacks and
   OnAnimationEnd are live. No sheet image or sound is required.
4. Preserve the separate clocks when comparing an engine change.
   Verify the body-specific impulse before movement, the marker seen
   on entry, and continuous wall eligibility versus the single event.
   This test isolates those transitions. It cannot establish the
   scheduler alignment of a real hit between actor and render passes,
   the duration of managed protection after release, or whole-room
   parity. Probe.Tick omits the Sprite.OnPostThink countdown.

Run `python -B tools/parity/native_hurt_window.py` with
`XSHARP_TEST_ROM_X2` set to the pinned image for the CPU replay.
Add `--compare-managed` to repeat the .NET measurement. The
[receipt](comparison.json) records the input hashes and per-case
observations. [CPU columns](native.csv) include the current and next
contact flags. [Managed rows](managed.csv) contain
`case {" ".join(MANAGED)}` with no header.
Positions and velocities use 1/256 pixel units, positive downward.
Cases are `hurt2-body-mode` with modes 0 through 4 in table order.
See [X1 recoil](../native-x1-effects/README.md) for its separate
free-fall setup. The CPU test also compares X3 action dispatch with
supplied contacts and both body settings.
"""
    docs = visits.pack(["X2"], FILES, CASES, measured, report, text, hashes)
    docs["native.csv"] = visits.table(["case", *NATIVE],
                                      ([key, *(r[k] for k in NATIVE)] for key in CASES for r in samples[key]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
