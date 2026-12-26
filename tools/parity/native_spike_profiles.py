"""Compare base spike damage across X1, X2 and X3, including a direct ceiling callback control."""
import sys

import annotated_routines as asm
import native_visit_reports as visits


DEST = asm.ROOT / "docs/parity/native-spike-profiles"
GAMES = ("X1", "X2", "X3")
FLAGS = {"up": 8, "right": 4, "down": 3, "left": 9}
FILES = ("XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/PlayerBodyBarrier.cs",
         "XSharp/Engine/Entities/Sprite.cs", "XSharp/Engine/PlayerArmor.cs",
         "XSharp/Engine/Collision/SpriteCollider.cs", "XSharpShared/Engine/Consts.cs",
         "XSharpShared/Engine/PlayerPhysicsProfile.cs", "XSharp.Tests/PlayerCaptureTests.cs",
         "XSharp.Tests/LadderGapPhysicsTests.cs", "tools/parity/test_x1_bank84_suffixes.py",
         "tools/parity/test_x2_bank08_spikes.py", "tools/parity/test_x2_bank01_pickups.py",
         "tools/parity/test_x3_collision_dynamic.py", "tools/parity/native_spike_profiles.py")
CASES = [f"profile-{g.lower()}-{side}-{i}" for g in GAMES for side in FLAGS for i in range(4)]
CASES += [f"profile-x2-manual-{i}" for i in range(4)]
CS_NAME = "ProfileResearch.cs"
FILTER = "FullyQualifiedName~ResearchSpikesByProfile"
FIXTURE = r"""
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using XSharp.Engine.Levels;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x1", "up", 0)]
    [InlineData("x1", "up", 1)]
    [InlineData("x1", "up", 2)]
    [InlineData("x1", "up", 3)]
    [InlineData("x1", "right", 0)]
    [InlineData("x1", "right", 1)]
    [InlineData("x1", "right", 2)]
    [InlineData("x1", "right", 3)]
    [InlineData("x1", "down", 0)]
    [InlineData("x1", "down", 1)]
    [InlineData("x1", "down", 2)]
    [InlineData("x1", "down", 3)]
    [InlineData("x1", "left", 0)]
    [InlineData("x1", "left", 1)]
    [InlineData("x1", "left", 2)]
    [InlineData("x1", "left", 3)]
    [InlineData("x2", "up", 0)]
    [InlineData("x2", "up", 1)]
    [InlineData("x2", "up", 2)]
    [InlineData("x2", "up", 3)]
    [InlineData("x2", "right", 0)]
    [InlineData("x2", "right", 1)]
    [InlineData("x2", "right", 2)]
    [InlineData("x2", "right", 3)]
    [InlineData("x2", "down", 0)]
    [InlineData("x2", "down", 1)]
    [InlineData("x2", "down", 2)]
    [InlineData("x2", "down", 3)]
    [InlineData("x2", "left", 0)]
    [InlineData("x2", "left", 1)]
    [InlineData("x2", "left", 2)]
    [InlineData("x2", "left", 3)]
    [InlineData("x3", "up", 0)]
    [InlineData("x3", "up", 1)]
    [InlineData("x3", "up", 2)]
    [InlineData("x3", "up", 3)]
    [InlineData("x3", "right", 0)]
    [InlineData("x3", "right", 1)]
    [InlineData("x3", "right", 2)]
    [InlineData("x3", "right", 3)]
    [InlineData("x3", "down", 0)]
    [InlineData("x3", "down", 1)]
    [InlineData("x3", "down", 2)]
    [InlineData("x3", "down", 3)]
    [InlineData("x3", "left", 0)]
    [InlineData("x3", "left", 1)]
    [InlineData("x3", "left", 2)]
    [InlineData("x3", "left", 3)]
    [InlineData("x2", "manual", 0)]
    [InlineData("x2", "manual", 1)]
    [InlineData("x2", "manual", 2)]
    [InlineData("x2", "manual", 3)]
    public void ResearchSpikesByProfile(string profile, string side, int mode)
    {
        var manager = new DemoGameManager("spikes", new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName(profile);
        var player = CapturePlayer();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var stream = new Mock<ISoundStream>();
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(stream.Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("X Hurt", "fixture.wav") });
        Set("precachedSoundsByName", new Dictionary<string, int> { { "X Hurt", 0 } });
        if (mode % 2 != 0) player.MakeInvincible(60);
        if (mode >= 2) engine.EquipArmor(ArmorParts.Body, new(profile == "x1" ? OriginalGame.X1 : profile == "x2" ? OriginalGame.X2 : OriginalGame.X3));
        Assert.Equal((FixedSingle)16, player.Health);
        engine.World.ForegroundLayout.AddMap((128, 96), CollisionData.NON_LETHAL_SPIKE);
        if (side == "down")
        {
            player.Fall();
            player.Origin = (136, 80);
            player.Origin += (0, 95 - player.CollisionBox.Bottom);
            player.Velocity = (0, 1);
        }
        else if (side is "up" or "manual")
        {
            player.Fall();
            player.Origin = (136,128);
            player.Origin += (0,112 - player.CollisionBox.Top);
            player.Velocity = (0,-3);
        }
        else if (side == "left")
        {
            player.Walk(Direction.LEFT);
            player.Origin = (160,104);
            player.Origin += (144 - player.CollisionBox.Left,0);
            player.Velocity = (-1,0);
        }
        else
        {
            player.Walk(Direction.RIGHT);
            player.Origin = (112, 104);
            player.Origin += (127 - player.CollisionBox.Right, 0);
            player.Velocity = (1, 0);
        }
        var rows = new List<int[]>();
        for (int visit = 1; visit <= 4; visit++)
        {
            player.Tick(side == "left" ? Keys.LEFT : side == "right" ? Keys.RIGHT : Keys.NONE);
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            int previous = (bool)typeof(Sprite).GetProperty("WasBlockedUp", flags)!.GetValue(player)! ? 1 : 0;
            int deferred = (bool)typeof(Player).GetProperty("UsesDeferredWorldCeilingContact", flags)!.GetValue(player)! ? 1 : 0;
            int before = player.Health.Floor();
            if (side == "manual" && visit == 1)
            {
                Assert.True(player.TouchingNonLethalSpikeUp);
                typeof(Player).GetMethod("OnBlockedUp", flags)!.Invoke(player, null);
            }
            rows.Add([visit, player.Health.Floor(), player.TakingDamage ? 1 : 0,
                      player.LandedOnNonLethalSpike ? 1 : 0, player.TouchingNonLethalSpikeRight ? 1 : 0,
                      player.Origin.X.RawValue, player.Origin.Y.RawValue, player.IsDamageImmune ? 1 : 0,
                      player.TouchingNonLethalSpikeUp ? 1 : 0, player.TouchingNonLethalSpikeLeft ? 1 : 0, before, previous, deferred]);
        }
        var root = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"profile-{profile}-{side}-{mode}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    import test_x1_bank84_suffixes as x1
    import test_x2_bank08_spikes as x2
    import test_x3_collision_dynamic as x3
    events = {}
    for game, helper in (("X1", x1), ("X2", x2)):
        for args, row in helper.spike_damage(asm.load_game(game)).items():
            events[(game, *args)] = row
    # Two corroborating X3 layouts. The enhanced controls are in native-spike-damage.
    locations = {4: ("right", 4026, 1136, 4025, 1136, 4025, 1136, 1),
                 8: ("down", 5688, 1185, 5688, 1184, 5688, 1185, 4)}
    for (stage, armor, immune), (raw, hp, _) in x3.spike_damage(asm.load_game("X3")).items():
        if armor < 2:
            side, *fields = locations[stage]
            events["X3", stage, side, armor, immune] = (raw, hp, *fields)
    return events


def analyze(events, measured):
    if set(measured) != set(CASES):
        raise ValueError("Expected all four directions and four ceiling controls")
    expected = {"X1": {2: ("up", "down"), 7: ("left", "right"), 11: ("up", "down")},
                "X2": {0: ("down",), 1: ("down",), 4: ("down",), 9: tuple(FLAGS)},
                "X3": {4: ("right",), 8: ("down",)}}
    keys = {(game, stage, direction, armor, immune) for game, stages in expected.items()
            for stage, sides in stages.items() for direction in sides
            for armor in (0, 1) for immune in (False, True)}
    if set(events) != keys:
        raise ValueError("Missing or extra pinned-image contact")
    for key in CASES:
        records = visits.require_visits(measured[key], 4, 13)
        _, _, direction, mode = key.split("-")
        sensor = FLAGS["up" if direction == "manual" else direction]
        if int(mode) % 2 and not any(r[sensor] == 1 for r in records):
            raise ValueError(f"Immune control did not touch the requested surface in {key}")
        if any(not 0 <= r[1] <= 16 or any(r[i] not in (0, 1) for i in (2, 3, 4, 7, 8, 9, 11, 12))
               for r in records):
            raise ValueError(f"Invalid player sample in {key}")
    rows = []
    for game, stage, side, armor, immune in sorted(events):
        value = events[game, stage, side, armor, immune]
        key = f"profile-{game.lower()}-{side}-{2*armor+immune}"
        rows.append([game, stage, side, armor, int(immune), *value, measured[key][-1][1]])
    return rows


def documents(events, measured, hashes=None):
    rows = analyze(events, measured)
    count = sum(r[-1] != r[6] for r in rows)
    lines = [
        "# Nonlethal spike contacts by game and direction", "",
        f"From 16 HP, the final health values differ in {count} of {len(rows)} comparisons. "
        "Each native row uses a specific foreground in a pinned image. Multiple stages share "
        "the managed control for the same profile, direction, body and immunity. "
        "The [per-contact table](contacts.csv) retains all native positions and flags.", "",
        "## Damage by surface", "",
        "Pairs are remaining HP without and with body armor, in that order. The immunity column "
        "uses the same pair for the native and managed probes. Dashes mean no native trial in "
        "this set. A direction describes how the player approaches the surface.", "",
        "| Game | Direction | Native stages | Request | Native HP | Managed HP | Immune native / managed |",
        "| --- | --- | --- | ---: | --- | --- | --- |"]
    for game in GAMES:
        for side in FLAGS:
            cases = [r for r in rows if r[0] == game and r[2] == side]
            stages = sorted(set(r[1] for r in cases))
            def pair(index, immune):
                if not stages:
                    return "–"
                groups = [sorted({r[index] for r in cases if r[3] == armor and r[4] == immune})
                          for armor in (0, 1)]
                return ", ".join(" or ".join(map(str, group)) for group in groups)
            def managed_pair(flag):
                return ", ".join(str(measured[f"profile-{game.lower()}-{side}-{mode}"][-1][1])
                                 for mode in (flag, 2+flag))
            locations = ", ".join(f"{stage:02X}" for stage in stages) or "–"
            requests = ", ".join(map(str, sorted(set(r[5] for r in cases)))) or "–"
            lines.append(f"| {game} | {side} | {locations} | {requests} | {pair(6, 0)} | "
                         f"{managed_pair(0)} | {pair(6, 1)} / {managed_pair(1)} |")
    manual = []
    for mode in range(4):
        auto = measured[f"profile-x2-up-{mode}"]
        direct = measured[f"profile-x2-manual-{mode}"]
        manual.append(dict(mode=mode, sensed=direct[0][8], latched=direct[0][11], deferred=direct[0][12],
                           beforeDirect=direct[0][10], afterDirect=direct[0][1], ordinary=auto[-1][1]))
    lines += [
        "", "## Isolating the X2 ceiling", "",
        "Use two fresh fixtures with identical setup. One runs ordinary physics. The other calls "
        "`Player.OnBlockedUp` once immediately after its first tick, while the upper spike sensor "
        "is active. The direct call tests the damage callback in isolation. It does not describe "
        "an additional hit from gameplay.", "",
        "| Armor | Immune | Sensor | Previous ceiling latch | Deferred | Ordinary final HP | Before callback | After callback |",
        "| --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for r in manual:
        lines.append(f"| {'Body' if r['mode'] >= 2 else 'None'} | {'Yes' if r['mode'] % 2 else 'No'} | "
                     f"{r['sensed']} | {r['latched']} | {r['deferred']} | {r['ordinary']} | "
                     f"{r['beforeDirect']} | {r['afterDirect']} |")
    lines += [
        "", "Check the ordering of `ResolveWorldCeilingPenetration`, `BlockedUp`, "
        "`WasBlockedUp` and `ConsumeCeilingContact`. In the deferred world-only path, "
        "`BlockedUp` can require the latch while the transition in `Sprite` expects it to be "
        "clear to call `OnBlockedUp`. The direct control separates that admission question from "
        "the amount passed to `Hurt`. A full room replay would still be needed to extend the finding.", "",
        "## What the probes exercise", "",
        "- [X1 ceiling and material checks](../native-code/x1/x1-shared-849495.md), "
        "[X2 hazard requests](../native-code/x2/x2-shared-08d509.md) and "
        "[X3 contacts](../native-code/x3/x3-shared-04c8e4.md) execute the original tile checks "
        "at supplied player positions. The request byte alone cannot prove damage. The contact "
        "flags and low seven HP bits are recorded separately. The X3 positions repeat the "
        "[two verified layouts](../native-spike-damage/README.md), which also cover enhanced armor.",
        "- The managed tests create a single nonlethal spike tile at (128,96) and run "
        "four Player ticks on a fresh device-free host with the named physics profile. The ceiling "
        "case starts with top 112 and vertical speed −3. The floor case uses bottom 95 and speed 1. "
        "For left and right motion use the near horizontal edge at 144 and 127 respectively, "
        "with speed 1 toward the tile. Body equipment belongs to the corresponding game. "
        "Immunity is a 60-tick protection, independent of equipment.",
        "- Compare base requests, contact admission and armor reduction before changing the shared "
        "`NON_LETHAN_SPIKE_DAMAGE` constant. The profiles run on translated, synthetic geometry. "
        "No wall kick, lethal material, chip, second hit or complete level is part of this comparison.", "",
        "## Raw observations", "",
        "The [managed records](managed.csv) start with a case key. Mode 0 means no body, "
        "1 means no body with immunity, 2 means body, 3 means body with immunity. The next fields "
        "give visit, HP, taking damage, floor sensor, right sensor, raw X/Y in 1/65536 pixels, "
        "immunity, upper sensor, left sensor, pre-callback HP, previous ceiling latch and deferred "
        "ceiling status. The latch and deferred status are sampled after the ordinary tick and "
        "before any direct callback. Native stage and coordinates in the CSV use decimal notation.", "",
        "Use `python -B tools/parity/native_spike_profiles.py` with all three revisions. "
        "Use `--compare-managed` for a clean .NET 9 run of all 52 cases. "
        "Use `--compare-managed --write` to record reviewed observations."]
    report = dict(comparisons=len(rows), different=count, directControls=manual)
    result = visits.pack(GAMES, FILES, CASES, measured, report, "\n".join(lines), hashes)
    result["contacts.csv"] = visits.table(["game", "stage", "direction", "body", "immune", "request",
                                            "nativeHP", "x", "y", "previousX", "previousY",
                                            "resolvedX", "resolvedY", "flags", "managedHP"], rows)
    return result


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
