"""Compare X3 capsule contact through two visits after body creation."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_capsule_admission import CAPSULE_CASES, capsule_contact_runs


DEST = asm.ROOT / "docs/parity/native-x3-capsule-contact"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/Entities/Entity.cs", "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/Objects/ArmorCapsule.cs", "XSharp/Engine/Entities/Objects/ArmorCapsule.Configuration.cs",
    "XSharp/Engine/Players/X3ArmorCapsulePolicy.cs", "XSharp/Engine/Players/X3ArmorCapsuleWorldControl.cs",
    "XSharp/Engine/Players/X3CapsuleCollisionControl.cs", "XSharp/Engine/Players/X3CapsuleWorldData.g.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/ImportedFacingTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs",
    "tools/parity/native_probe.py", "tools/parity/native_placements.py",
    "tools/parity/test_x3_capsule_admission.py", "tools/parity/native_x3_capsule_contact.py",
)
CASES = tuple(CAPSULE_CASES)
COLUMNS = ("visit", "dx", "dy", "phase", "remaining", "request", "control")
CS_NAME = "X3CapsuleContact.cs"
FILTER = "FullyQualifiedName~ResearchX3CapsuleContact"
FIXTURE = r"""using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ResearchX3CapsuleContact
{
    [Theory]
    [InlineData("x3capsule_inside", 27, 27, 11, false)]
    [InlineData("x3capsule_right", 40, 40, 11, false)]
    [InlineData("x3capsule_left", -40, -40, 11, false)]
    [InlineData("x3capsule_outside", 41, 41, 11, false)]
    [InlineData("x3capsule_outside_left", -41, -41, 11, false)]
    [InlineData("x3capsule_late", 41, 40, 11, false)]
    [InlineData("x3capsule_depart", 40, 41, 11, false)]
    [InlineData("x3capsule_upper", 27, 27, -32, false)]
    [InlineData("x3capsule_above", 27, 27, -33, false)]
    [InlineData("x3capsule_lower", 27, 27, 50, false)]
    [InlineData("x3capsule_below", 27, 27, 51, false)]
    [InlineData("x3capsule_column", -40, -40, 11, true)]
    public void Record(string key, int first, int later, int dy, bool column)
    {
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        var owner = typeof(CommonEnemyIntegrationTests);
        var api = typeof(BaseEngine);
        owner.GetMethod("PrepareEventSpawning", hidden)!.Invoke(host, null);
        owner.GetMethod("PrepareFacingSprite", hidden)!.MakeGenericMethod(typeof(ArmorCapsule))
            .Invoke(host, ["X3/Capsule/ArmorCapsulePinkX3", "Original", 14]);
        engine.PlayerProfile = PlayerProfile.X3;
        api.GetProperty("GameManager")!.SetValue(engine,
            new DemoGameManager("capsule", new LevelDefinition("stage", () => new MemoryStream())));
        var player = (Player)owner.GetMethod("Target", hidden)!.Invoke(host, null)!;
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3));
        int x = column ? 288 : 128, y = column ? 114 : 128;
        player.Health = 16;
        player.Origin = new Vector(x + first, y + dy);
        var capsule = engine.Entities.Create<ArmorCapsule>(new
        {
            Game = OriginalGame.X3,
            Sequence = X3CapsuleSequence.BodyChip,
            CameraTarget = new Vector(0, 16),
            Origin = new Vector(x, y)
        }).Target;
        var rows = new List<int[]>();
        int request = 0;
        capsule.NativeRequest += (_, step) =>
        {
            Assert.Equal(0, request);
            request = (int)step.Requests;
        };
        capsule.Spawn();
        owner.GetMethod("FinishSpawn", hidden)!.Invoke(host, [capsule]);
        for (int t = 0; t <= 2; t++)
        {
            if (t == 2 && later != first) player.Origin = new Vector(x + later, y + dy);
            if (t > 0) api.GetProperty("FrameCounter")!.SetValue(engine, engine.FrameCounter + 1);
            foreach (string method in new[] { "PreThink", "DoFrame", "PostThink" })
                typeof(Entity).GetMethod(method, hidden)!.Invoke(capsule, null);
            Assert.True(capsule.Alive && !capsule.MarkedToRemove);
            Assert.False(player.PlayerSpawning || player.NoClip || player.Dying);
            var box = player.Hitbox;
            Assert.Equal((0, -1, 12, 28), (box.Center.X.Floor() - player.Origin.X.Floor(),
                box.Center.Y.Floor() - player.Origin.Y.Floor(), box.Width.Floor(), box.Height.Floor()));
            var state = capsule.ControlState!.Value;
            Assert.Equal(ArmorCapsuleAdmission.Available, state.Admission);
            rows.Add([t, player.Origin.X.Floor() - x, player.Origin.Y.Floor() - y,
                (int)state.Phase, state.AnimationRemaining, request, capsule.PlayerControlled ? 1 : 0]);
            request = 0;
        }
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            key + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return capsule_contact_runs(asm.load_game("X3"))


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected all capsule contact cases")
    result = {}
    for key in CASES:
        n, m = samples[key], observations[key]
        for rows in n, m:
            visits.require_visits(rows, 3, len(COLUMNS), first=0)
            for _, dx, dy, phase, remaining, request, control in rows:
                if (not -32768 <= dx <= 32767 or not -32768 <= dy <= 32767 or phase not in range(9)
                        or not 0 <= remaining <= 255 or not 0 <= request < 64 or control not in (0, 1)):
                    raise ValueError("Invalid capsule state")
        different = {}
        for left, right in zip(n, m):
            if left != right:
                different[left[0]] = [c for c, a, b in zip(COLUMNS, left, right) if a != b]

        def snapshot(rows):
            entry = next((row[0] for row in rows if row[5] & 2), None)
            return {"entry": entry, "dxAfterSolids": rows[1][1], "remaining": rows[2][4],
                    "control": rows[2][6]}

        result[key] = {"visits": len(n), "firstMismatch": next(iter(different), None),
                       "native": snapshot(n), "managed": snapshot(m), "different": different}
    return result


def documents(samples, observations, hashes=None):
    outcomes = analyze(samples, observations)
    total = sum(o["visits"] for o in outcomes.values())
    divergent = sum(len(o["different"]) for o in outcomes.values())
    paths = sum(bool(o["different"]) for o in outcomes.values())
    positions = sum(bool({"dx", "dy"}.intersection(fields))
                    for o in outcomes.values() for fields in o["different"].values())
    table = []
    for key, result in outcomes.items():
        dx, later, dy, _ = CAPSULE_CASES[key]
        left, right = result["native"], result["managed"]

        def moment(t):
            return f"t{t}" if t is not None else "—"

        table.append(f"| {key.removeprefix('x3capsule_')} | {dx} → {later} | {dy} | "
                     f"{left['dxAfterSolids']} / {right['dxAfterSolids']} | "
                     f"{moment(left['entry'])} / {moment(right['entry'])} | "
                     f"{left['remaining']} / {right['remaining']} | {moment(result['firstMismatch'])} |")
    message = f"""# X3 body chip capsule and first contact

**{paths} of {len(CASES)} cases** differ over {divergent} of {total} paired visits.
The player coordinates differ on {positions} visits. In the table each
pair reads SNES / XSharp. An em dash means the event was absent through t2.
The dx input is set at t0. Only the two changing cases reset it at t2.

| Case | dx input | dy | dx after t1 solids | Enter scene | Time left at t2 | First difference |
|---|---:|---:|---|---|---|---|
{chr(10).join(table)}

## How to locate the first difference

- At t0 the [capsule body](../native-code/x3/x3-capsule.md) initializes
  and returns at `$13:C0B1` without submitting. Its `+$0E` is zero.
- At t1 the scan clears only bit 7 of that byte. The solids can already
  move X. The outer check at `$13:C15E` reaches `$04:CB3C` with zero,
  bypassing the contact comparator. The tail writes `$81` at `$02:D65F`.
- At t2 the scan leaves 1, permitting the comparator to run. Acceptance
  increments `$1F4F` and posts `$9E` to `$0A7B`. The clock has advanced
  twice. A separate CPU control replacing only the previous submission
  with 1 after t0 permits acceptance on t1, while `$80` alone does not.
- In the historical XSharp build, `ArmorCapsule.OnSpawn` calls `Advance`.
  The same frame's `OnThink` skips the second call. On the next frame
  `ResolvePlayerSolids` runs before the entity computes `OuterContact`
  from the corrected player hitbox. The idle control can enter immediately
  on this result. A visit already in `WaitForCamera` keeps the idle clock
  unchanged. The pending action and the managed control owner are the local
  indicators compared here. The updates do not run player input consumption.

## Reproduction and limits

The CPU probe copies the stage 06 event stream, moves scroll X from
1055 to 1056 at Y=1824 and admits family 03 ID `$4D` from `$3C:E568`.
The first enemy sweep replaces (1328, 1936) with (1344, 1922). Use
standing X, HP 16, body equipped and no chip. The `column` case retains
the original camera coordinates. All others supply a stationary view
centering the body. Each t is one complete `$00:DCC0` sweep.

The .NET 9 test creates the real `ArmorCapsule` with the BodyChip sequence
and its ordinary ownership checks. Use an empty 14-frame sheet, the X3
profile, the equipped body, and the same relative player coordinates.
The capsule origin is (288, 114) for `column` and (128, 128) otherwise.
The camera target is supplied as (0, 16). Run Spawn and FinishSpawn at
t0 and PreThink, DoFrame and PostThink on t0, t1 and t2. Advance the
frame number before t1 and t2. The fixture records `NativeRequest`,
the control snapshot and `PlayerControlled`.

Both sides measure the actual solids and contact decision. The player
hitbox has center offset (0, −1) and half-extents (6, 14). The outer
record has offset (0, 8) and half-extents (34, 27). The two moving cases
insert or withdraw X at t2, even if already owned. Positions, inventory
and camera conditions are supplied independently of normal stage travel.
This comparison cannot establish which of these positions a live player
can reach in the first two visits. It excludes proximity activation on
the managed side, later camera convergence and delivery of the reward.

Both CSVs are headerless. The first column is the case key followed by
{', '.join(COLUMNS)}. Phases 1 and 2 denote idle and camera wait.
Requests 1 and 2 indicate initialization and scene entry. Control is the
one-owner count with a pending request on SNES and the capsule's control
property in XSharp. Each relative position is measured after the visit.
"""
    output = visits.pack(("X3",), FILES, CASES, observations, outcomes, message, hashes)
    output["native.csv"] = "".join(
        ",".join(map(str, (key, *row))) + "\n" for key in CASES for row in samples[key])
    return output


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
