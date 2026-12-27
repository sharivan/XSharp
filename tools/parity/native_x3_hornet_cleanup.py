"""Compare X3 Hornet projectile retirement, command and effect admission."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_weapon_bridges import CASES as INPUTS, hornet_cleanup_runs


DEST = asm.ROOT / "docs/parity/native-x3-hornet-cleanup"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/NativeSounds.cs", "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Effects/ExplosionEffect.cs", "XSharp.Bosses.X3/BlastHornet.cs",
    "XSharp.Bosses.X3/BlastHornetProjectile.cs", "XSharp.Bosses.X3/BlastHornetProjectiles.cs",
    "XSharp.Bosses.X3/X3BossProjectiles.cs", "XSharp.Bosses.X3/Controllers/BlastHornetControl.cs",
    "XSharp.Bosses.X3/Controllers/BlastHornetBeeControl.cs", "XSharp.Bosses.X3/Controllers/HornetVolleyControl.cs",
    "XSharp.Bosses.X3/Controllers/BlastHornetTrackerControl.cs",
    "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Tests/PlayerArmFiringTests.cs",
    "tools/parity/native_probe.py", "tools/parity/test_x3_hornet_tracker.py",
    "tools/parity/test_x3_weapon_bridges.py", "tools/parity/native_x3_hornet_cleanup.py",
)
CASES = tuple(INPUTS)
COLUMNS = ("visit", "x", "y", "removed", "command", "effect", "effectX", "effectY", "returns", "expired", "locked")
CS_NAME = "X3HornetCleanup.cs"
FILTER = "FullyQualifiedName~ResearchX3HornetCleanup"
FIXTURE = r"""using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Kind = XSharp.Bosses.X3.BlastHornetControl.ShotKind;
using Phase = XSharp.Bosses.X3.BlastHornetControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ResearchX3HornetCleanup
{
    [Theory]
    [InlineData(Kind.Volley, false, 60, 110, false)]
    [InlineData(Kind.Volley, true, 124, 110, false)]
    [InlineData(Kind.Bee, false, 76, 145, false)]
    [InlineData(Kind.Bee, true, 108, 145, false)]
    [InlineData(Kind.Tracker, false, 84, 101, false)]
    [InlineData(Kind.Tracker, true, 100, 101, false)]
    [InlineData(Kind.Volley, true, 124, 110, true)]
    [InlineData(Kind.Bee, true, 108, 145, true)]
    [InlineData(Kind.Tracker, true, 100, 101, true)]
    public void Record(Kind kind, bool right, int x, int y, bool early)
    {
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        var api = typeof(BaseEngine);
        var owner = typeof(LadderGapPhysicsTests);
        var player = (Player)owner.GetMethod("PrepareEquippedX3Arms", hidden)!.Invoke(host, ["x3"])!;
        player.Origin = new Vector(114, 108);
        player.Health = 16;
        Assert.True(player.Alive && !player.Dying);
        var explosion = api.Assembly.GetType("XSharp.Engine.Entities.Effects.ExplosionEffect")!;
        var actions = (Dictionary<string, PrecacheAction>)api.GetField("precacheActions", hidden)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(BlastHornet), typeof(BossHealthHUD), typeof(BlastHornetProjectile), explosion })
        {
            var action = (PrecacheAction)Activator.CreateInstance(typeof(PrecacheAction), hidden, null, [type], null)!;
            typeof(PrecacheAction).GetProperty("Called")!.SetValue(action, true);
            actions[type.AssemblyQualifiedName!] = action;
        }
        var sheets = (List<SpriteSheet>)api.GetField("spriteSheets", hidden)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)api.GetField("spriteSheetsByName", hidden)!.GetValue(engine)!;
        foreach (var name in new[] { "X3.BlastHornet", "Explosion" })
        {
            var sheet = (SpriteSheet)Activator.CreateInstance(owner.GetNestedType("Sheet", BindingFlags.NonPublic)!, true)!;
            foreach (var title in name == "Explosion" ? new[] { name } : new[] { "Volley", "Tracker", "Bee" })
            {
                var sequence = sheet.AddFrameSquence(title);
                for (int i = 0; i < 25; i++)
                    sequence.AddFrame(new Box(0, 0, 12, 12), Box.EMPTY_BOX, 1, true);
            }
            names[name] = sheets.Count;
            sheets.Add(sheet);
        }
        var body = engine.Entities.Create<BlastHornet>().Target;
        typeof(Entity).GetProperty("Alive")!.SetValue(body, true);
        var state = typeof(BlastHornetControl).GetProperty("State")!;
        state.SetValue(body.Control, Phase.TrackerWindup);
        typeof(BlastHornetControl).GetProperty("Origin")!.SetValue(body.Control, new Vector(92, 125));
        typeof(BlastHornetControl).GetProperty("FacingRight")!.SetValue(body.Control, right);
        var group = body.Projectiles;
        group.Launch(body, new(kind, new Vector(x, y), 1, 1, 4));
        var shot = Assert.Single(engine.Entities.OfType<BlastHornetProjectile>());
        foreach (var method in new[] { "NotifySpawn", "PostSpawn" })
            typeof(Entity).GetMethod(method, hidden)!.Invoke(shot, null);
        var commands = new List<int>();
        engine.NativeSoundRequested += entry => commands.Add(entry.Command);
        var rows = new List<int[]>();
        for (int t = 1; t <= 2; t++)
        {
            if (early || t == 2) state.SetValue(body.Control, Phase.Defeat);
            int before = commands.Count;
            if (!shot.MarkedToRemove)
            {
                api.GetProperty("FrameCounter")!.SetValue(engine, engine.FrameCounter + 1);
                foreach (var method in new[] { "PreThink", "DoFrame", "PostThink" })
                    typeof(Entity).GetMethod(method, hidden)!.Invoke(shot, null);
            }
            Assert.InRange(commands.Count - before, 0, 1);
            var effect = engine.Entities.OfType<Entity>().SingleOrDefault(e => e.GetType() == explosion);
            rows.Add([t, shot.Origin.X.Floor(), shot.Origin.Y.Floor(), shot.MarkedToRemove ? 1 : 0,
                commands.Count == before ? 0 : commands.Last(), effect == null ? 0 : 1,
                effect?.Origin.X.Floor() ?? 0, effect?.Origin.Y.Floor() ?? 0, group.PendingReturns,
                group.TrackerExpired ? 1 : 0, group.TrackerLocked ? 1 : 0]);
        }
        string key = $"hornet_{kind.ToString().ToLowerInvariant()}_{(early ? "early" : right ? "right" : "left")}";
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            key + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return hornet_cleanup_runs(asm.load_game("X3"))


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected three Blast Hornet roles and three scenarios per role")
    result = {}
    for key in CASES:
        n, m = samples[key], observations[key]
        for rows in n, m:
            visits.require_visits(rows, 2, len(COLUMNS))
            for row in rows:
                if (any(row[k] not in (0, 1) for k in (3, 5, 9, 10))
                        or any(not 0 <= row[k] < 65536 for k in (1, 2, 6, 7))
                        or not 0 <= row[4] < 256 or not 0 <= row[8] <= 4
                        or not row[5] and (row[6] or row[7])):
                    raise ValueError("Invalid projectile cleanup record")
        different = {}
        for left, right in zip(n, m):
            if left != right:
                different[left[0]] = [c for c, a, b in zip(COLUMNS, left, right) if a != b]

        def snapshot(rows):
            return {"removed": next((r[0] for r in rows if r[3]), None),
                    "commands": [[r[0], r[4]] for r in rows if r[4]],
                    "effect": next((r[0] for r in rows if r[5]), None),
                    "origin": rows[-1][6:8] if rows[-1][5] else None,
                    "callbacks": rows[-1][8:]}

        result[key] = {"visits": len(n), "firstMismatch": next(iter(different), None),
                       "native": snapshot(n), "managed": snapshot(m), "different": different}
    return result


def documents(samples, observations, hashes=None):
    outcomes = analyze(samples, observations)
    table = []

    def moment(t):
        return f"t{t}" if t is not None else "—"

    def cell(snapshot):
        requests = ", ".join(f"`${command:02X}` t{t}" for t, command in snapshot["commands"]) or "—"
        xy = snapshot["origin"]
        effect = f"({xy[0]}, {xy[1]})" if xy is not None else "—"
        return f"{moment(snapshot['removed'])} | {requests} | {effect}"

    for key, result in outcomes.items():
        name, right, early = INPUTS[key]
        control = "Early, right" if early else "Right" if right else "Left"
        table.append(f"| {name.title()} | {control} | {cell(result['native'])} | {cell(result['managed'])} | "
                     f"{moment(result['firstMismatch'])} |")

    def count(early):
        cases = [v for k, v in outcomes.items() if INPUTS[k][2] == early]
        return sum(bool(v["different"]) for v in cases), len(cases)

    active, active_total = count(False)
    pending, pending_total = count(True)
    message = f"""# X3 Blast Hornet projectile retirement

With the owner entering defeat **after projectile initialization**,
{active} of {active_total} paired cases differ. In a separate control with
defeat supplied **before initialization**, {pending} of {pending_total}
cases differ. Each row compares one projectile and two scans. An em dash
means no matching event was recorded during those scans.

| Role | Case | SNES removal | SNES command | SNES effect | XSharp removal | XSharp command | XSharp effect | First difference |
|---|---|---|---|---|---|---|---|---|
{chr(10).join(table)}

## Where the order changes

The [native cleanup](../native-code/x3/x3-shared-08a2fa.md) starts at
`$08:A1DA` only for an active projectile. If `$1F54=4`, it sets role 6,
then jumps through the retirement table. At `$08:A506` a single call
to `$04:D6E0` queues command `$23` before attempting to reserve a small
effect. Success writes ID 2, parameter 5 and the integer shot origin.
Failure still reaches `$08:A50A` and clears the projectile. There is no
bee return or tracker expiry callback on this route.

In the historical managed run, `BlastHornetProjectile.OnThink` reaches
`Interrupt` before the role switch. Once the shot has initialized, the
volley and bee each request an explosion at the same coordinates as the
ROM for both facings. The tracker is removed without the explosion or its
command. This difference concerns the command request and effect slot.
The fixture records neither audio playback nor rendered pixels.

The **early** control asks what happens if defeat is already visible on
the first visit. Native `$08:A112` initializes the shot without testing
`$1F54`. XSharp evaluates the interruption on the first call. This can
also change the bee position because its first controller visit normally
replaces the launch origin with an orbit point. No room route is known
to produce this timing. These controls are independent of shield hits.

## Setup

- SNES. Supply body D=`$0D18` at (92,125), facing left or right, and X
  at (114,108). Choose one real producer, `$39:A1DA`, `$39:A1A1` or
  `$39:A211`, with a free projectile slot. Advance the real `$00:DC59`
  sweep twice and supply `$1F54=4` before t2, or t1 in the early cases.
  There is room for the effect in this comparison. The separate CPU
  capacity test holds 39 or 40 of the 40 small effect records.
- XSharp. Use the .NET 9 test host with empty sequences. Set the owner
  alive with the same origin and facing. Launch one shot through
  `BlastHornetProjectiles.Launch` at the corresponding producer position.
  Set the owner state to Defeat before the chosen visit. Run the actual
  entity methods through PostThink unless already marked for removal.
  Count command requests with `NativeSoundRequested` and the pending
  `ExplosionEffect` in the entity collection. The effect itself never
  advances. Player and boss movement, the lethal hit, full-room timing
  and managed saturation are excluded.

Each CSV has no header. The scenario key precedes
{', '.join(COLUMNS)}. The command belongs to the current visit. Effect
presence and origin persist until the end of the window. Removal means
a cleared native status or a managed removal mark. Return counts and
tracker flags are sampled on the owner.
"""
    output = visits.pack(("X3",), FILES, CASES, observations, outcomes, message, hashes)
    output["native.csv"] = "".join(
        ",".join(map(str, (key, *row))) + "\n" for key in CASES for row in samples[key])
    return output


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
