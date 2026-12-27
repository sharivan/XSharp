"""Compare X3 barrier updates across Frost Shield admission and weapon ordering."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_secondary_scan import barrier_runs


DEST = asm.ROOT / "docs/parity/native-x3-barrier-order"
FILES = (
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/FrameAdmission.cs", "XSharp/Engine/X1TransferTiming.cs",
    "XSharp/Engine/PlayerWeapons.cs", "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/PlayerBodyBarrier.cs", "XSharp/Engine/Entities/PlayerBusterCharge.cs",
    "XSharp/Engine/Entities/PlayerSpecialWeaponCharge.cs", "XSharp/Engine/Entities/SnesObjectPoolController.cs",
    "XSharp/Engine/Entities/Effects/X3BodyBarrierEffect.cs",
    "XSharp/Engine/Entities/Weapons/X3FrostShieldWeapon.cs",
    "XSharp/Engine/Players/X3ChargedFrostShieldControl.cs", "XSharp/Engine/Players/SnesBusterChargeControl.cs",
    "XSharp/Engine/Players/X3BodyBarrierControl.cs", "XSharp/Engine/Players/X3WeaponAnimation.cs",
    "XSharp/Engine/Players/X3BusterAnimationData.g.cs", "XSharpShared/Engine/Parity/ContentObjectSlotPool.cs",
    "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Tests/PlayerCaptureTests.cs",
    "XSharp.Tests/FrostShieldIntegrationTests.cs", "XSharp.Tests/PlayerBusterChargeTests.cs",
    "tools/parity/native_probe.py", "tools/parity/test_x3_bank01_pickups.py",
    "tools/parity/test_x3_frost_scan.py", "tools/parity/test_x3_secondary_scan.py",
    "tools/parity/native_x3_barrier_order.py",
)
MODES = {"idle": "No request", "launch": "Nine free", "last": "One free", "full": "Full", "held": "Held input"}
CASES = tuple(f"x3barrier_{kind}_{case}" for kind in ("normal", "enhanced") for case in MODES)
COLUMNS = ("update", "shield", "flags", "phase", "lifetime", "flicker", "visible", "script", "remaining", "free")
CS_NAME = "Barrier.cs"
FILTER = "FullyQualifiedName~ResearchX3BarrierOrder"
FIXTURE = r"""using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Games;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ResearchX3BarrierOrder
{
    [Theory]
    [InlineData("x3barrier_normal_idle", false, 0, false)]
    [InlineData("x3barrier_normal_launch", false, 0, true)]
    [InlineData("x3barrier_normal_last", false, 8, true)]
    [InlineData("x3barrier_normal_full", false, 9, true)]
    [InlineData("x3barrier_enhanced_idle", true, 0, false)]
    [InlineData("x3barrier_enhanced_launch", true, 0, true)]
    [InlineData("x3barrier_enhanced_last", true, 8, true)]
    [InlineData("x3barrier_enhanced_full", true, 9, true)]
    [InlineData("x3barrier_normal_held", false, 0, false)]
    [InlineData("x3barrier_enhanced_held", true, 0, false)]
    public void Record(string key, bool enhanced, int occupied, bool request)
    {
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        using var host = new LadderGapPhysicsTests();
        var engine = BaseEngine.Engine;
        var api = typeof(BaseEngine);
        var sheetType = typeof(LadderGapPhysicsTests).GetNestedType("Sheet", BindingFlags.NonPublic)!;
        engine.PlayerProfile = PlayerProfile.X3;
        engine.UseOriginalObjectSlots = true;
        var player = (LadderGapPhysicsTests.Probe)typeof(LadderGapPhysicsTests)
            .GetMethod("PrepareFrostShield", hidden)!.Invoke(host, null)!;
        engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3, enhanced));
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        var actions = (Dictionary<string, PrecacheAction>)api.GetField("precacheActions", hidden)!.GetValue(engine)!;
        foreach (Type type in new[] { typeof(X3BodyBarrierEffect), typeof(SnesObjectPoolController) })
        {
            var action = (PrecacheAction)Activator.CreateInstance(typeof(PrecacheAction), hidden, null, [type], null)!;
            typeof(PrecacheAction).GetProperty("Called")!.SetValue(action, true);
            actions[type.AssemblyQualifiedName!] = action;
        }
        var sheets = (List<SpriteSheet>)api.GetField("spriteSheets", hidden)!.GetValue(engine)!;
        var names = (Dictionary<string, int>)api.GetField("spriteSheetsByName", hidden)!.GetValue(engine)!;
        var sheet = (SpriteSheet)Activator.CreateInstance(sheetType, true)!;
        var sequence = sheet.AddFrameSquence("Barrier", 0);
        for (int i = 0; i < 13; i++) sequence.AddFrame(new Box(-31, -31, 64, 64), Box.EMPTY_BOX);
        names["X3 Body Barrier"] = sheets.Count;
        sheets.Add(sheet);
        api.GetField("aliveEntities", hidden)!.SetValue(engine, new EntitySet<Entity>());
        api.GetField("sprites", hidden)!.SetValue(engine,
            Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
        api.GetField("freezingSpriteExceptions", hidden)!.SetValue(engine, new EntitySet<Sprite>());
        var pool = ((SnesObjectPoolController)api.GetMethod("X3WeaponPool", hidden)!.Invoke(engine, null)!).Pool;
        Assert.Equal(9, pool.FreeCount);
        bool held = key.EndsWith("_held", StringComparison.Ordinal);
        int release = held ? 148 : 10;
        var weapon = typeof(LadderGapPhysicsTests).GetMethod("TickOnlyWeaponInput",
            BindingFlags.Static | BindingFlags.NonPublic)!;
        Assert.Equal((FixedSingle)4, typeof(Player).GetMethod("ApplyArmorDamage", hidden)!
            .Invoke(player, [(FixedSingle)8]));
        typeof(Player).GetMethod("RecoverBodyBarrier", hidden)!.Invoke(player, null);
        // Admit the barrier at the beginning of its first update. Its spawn callback
        // advances formation, and Think at FrameCounter zero must not do so again.
        var effect = Assert.Single(engine.Entities.OfType<X3BodyBarrierEffect>());
        Assert.True(((EntitySet<Entity>)api.GetField("spawnedEntities", hidden)!.GetValue(engine)!).Remove(effect));
        api.GetMethod("CompleteEntitySpawn", hidden)!.Invoke(engine, [effect]);
        var barrier = (X3BodyBarrierControl)typeof(Player).GetProperty("BodyBarrier", hidden)!.GetValue(player)!;
        var advance = api.GetMethod("AdvanceEntityControllers", hidden)!;
        var rows = new List<int[]>();
        var begin = api.GetMethod("BeginEntityUpdateFrame", hidden)!;
        var hold = api.GetMethod("HoldPlayerForCurrentUpdate", hidden)!;
        var pre = typeof(Entity).GetMethod("PreThink", hidden)!;
        var post = typeof(Entity).GetMethod("PostThink", hidden)!;
        for (int t = 0; t <= release + 2; t++)
        {
            api.GetProperty("FrameCounter")!.SetValue(engine, (long)t);
            begin.Invoke(engine, null);
            // Separate the weapon input and scheduler from player movement and scene timing.
            hold.Invoke(engine, null);
            pre.Invoke(effect, null);
            foreach (var active in engine.Entities.OfType<X3FrostShieldWeapon>().Where(w => w.Alive))
                pre.Invoke(active, null);
            if (t == release)
                for (int i = 0; i < occupied; i++) Assert.True(pool.TryAllocate(1000 + i, out _));
            if (held && t > 0)
            {
                if (t == 1) typeof(Player).GetMethod("PushKeys", hidden)!.Invoke(player, [Keys.SHOT]);
                weapon.Invoke(null, [player, t < release ? Keys.SHOT : Keys.NONE]);
            }
            if (t == release && request)
                Assert.Equal(occupied != 9, (bool)api.GetMethod("TryFireSelectedWeapon", hidden,
                    [typeof(Player), typeof(bool)])!.Invoke(engine, [player, true])!);
            if (held && t == release - 1) Assert.Equal((byte)146, player.NativeWeaponChargeCounter);
            advance.Invoke(engine, [false]);
            Assert.Equal(t > release && (request || held) && occupied != 9,
                (bool)api.GetField("x3LateWeaponPass", hidden)!.GetValue(engine)!);
            post.Invoke(effect, null);
            var shots = engine.Entities.OfType<X3FrostShieldWeapon>().Where(w => w.Alive && !w.MarkedToRemove).ToArray();
            Assert.Equal(t >= release && (request || held) && occupied != 9 ? 1 : 0, shots.Length);
            if (shots.Length > 0) Assert.True((bool)typeof(X3FrostShieldWeapon)
                .GetProperty("DelaysWeaponPassUntilAfterItems", hidden)!.GetValue(shots[0])!);
            var state = barrier.Snapshot;
            Assert.True(effect.Alive && state.Initialized);
            Assert.Equal(state.Visible, effect.Visible);
            Assert.Equal(t + 1L, effect.FrameCounter);
            rows.Add([t, shots.Length, state.Flags, state.Phase, state.Lifetime, state.Flicker,
                state.Visible ? 1 : 0, state.Script, state.Remaining, pool.FreeCount]);
        }
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            key + ".json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    return {"x3barrier_" + k: v for k, v in barrier_runs(asm.load_game("X3")).items()}


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected two armor variants and five controls")
    result = {}
    for key in CASES:
        release = 148 if key.endswith("_held") else 10
        n, m = samples[key], observations[key]
        for rows in n, m:
            visits.require_visits(rows, release + 3, len(COLUMNS), first=0)
            for row in rows:
                if (row[1] not in (0, 1) or row[6] not in (0, 1) or row[9] not in range(10)
                        or not 0 <= row[2] <= 255 or not 0 <= row[3] <= 255 or not 0 <= row[5] <= 255
                        or not 0 <= row[4] <= 65535 or not 0 <= row[7] <= 65535 or not 0 <= row[8] <= 255):
                    raise ValueError("Invalid recorded field")
        different = {}
        for left, right in zip(n, m):
            if left != right:
                different[left[0]] = [c for c, a, b in zip(COLUMNS, left, right) if a != b]

        def snapshot(rows):
            current = rows[release]
            return {"lifetimeBefore": rows[release - 1][4], "spent": rows[release - 1][4] - current[4],
                    "lifetime": current[4], "flicker": current[5], "visible": current[6],
                    "shield": current[1], "free": current[9]}

        result[key] = {"updates": len(n), "release": release, "firstMismatch": next(iter(different), None),
                       "native": snapshot(n), "managed": snapshot(m), "different": different}
    return result


def documents(samples, observations, hashes=None):
    outcomes = analyze(samples, observations)
    total = sum(o["updates"] for o in outcomes.values())
    divergent = sum(len(o["different"]) for o in outcomes.values())
    table = []
    for key, result in outcomes.items():
        _, kind, mode = key.split("_")
        first = result["firstMismatch"]
        native, managed = result["native"], result["managed"]

        def cell(row):
            state = 'yes' if row["visible"] else 'no'
            return f"{row['lifetime']} / {row['flicker']} / {state}"

        table.append(f"| {kind.title()} | {MODES[mode]} | {result['release']} | "
                     f"{native['shield']} / {managed['shield']} | {cell(native)} | {cell(managed)} | "
                     f"{first if first is not None else 'None'} |")
    message = f"""# X3 body barrier on a charged Frost Shield release

In **{divergent} of {total} sampled updates**, at least one field differs.
The table compares lifetime, flicker counter and submission eligibility
at the tested update t. Shield counts read SNES / XSharp. The first
difference is measured independently for each case from t0.

| Body | Scenario | t | Shields | SNES | XSharp | First difference |
|---|---|---:|---|---|---|---:|
{chr(10).join(table)}

## Order of visits

[The barrier and its two callers](../native-code/x3/x3-armor-shield.md)
share the ordinary and late weapon scans. On the first charged release
the ordering count `$1F35` starts at zero and increases at `$01:BAEA`.
The early auxiliary scan still runs, then `$00:D9D8` admits a second
pair. The next update begins with the count already nonzero and runs
only the late pair. The double decrement is confined to the transition
in these windows. The counter remains one visit apart afterward.

The historical managed scheduler samples `HasLateWeaponPass` before
admitting the weapon. The real charged weapon requests the late pass,
but the observed `x3LateWeaponPass` first becomes true one update later.
The barrier is a sprite effect. It receives one controller visit on the
release update and one on the next update. The first difference includes
the lifetime, flicker, submission flag and animation time remaining.
The script pointer can still match until a later animation entry.

## How to repeat the controls

- SNES. Supply raw damage eight to `$04:CE3C`, body and arms equipped,
  the normal or enhanced body selector, hurt action `$0E/00` and stage
  01 terrain. The recovery at update 21 gives the barrier its first
  visit t0, before the command queue or graphics are displayed. The
  first active phase begins on t8. This uses a controlled damage entry,
  without a collision or full-stage playthrough.
- XSharp. Use the .NET 9 physics fixture with the actual armor, barrier,
  weapon and nine-slot pool. Call `ApplyArmorDamage` and `RecoverBodyBarrier`
  directly. Admit the effect before the first controller pass, which
  leaves its first formation visit to the spawn callback. Use
  `BeginEntityUpdateFrame`, hold player movement and run PreThink,
  `AdvanceEntityControllers` and barrier PostThink. Supply the weapon
  decision separately from movement. The recorded run links the fixture
  to the existing engine and test assemblies and uses empty sprite sheets
  with the required sequences.
- Short cases. On t10 supply the charged release or no request. The
  capacity controls reserve eight or nine weapon slots immediately
  beforehand. High header bytes reserve the SNES records without
  creating actors. XSharp reserves the corresponding pool entries.
  These cases measure the nine weapon slots, leaving room for a barrier
  in the separate auxiliary pool.
- Held cases. Start with Shot already down, with no new press. Hold it
  on t1 through t147. The SNES mapped input and the managed
  `TickOnlyWeaponInput` reach charge counter 146. Release on t148.
  Neither branch supplies a charged request directly in this trial.

Both CSVs are headerless. The first column is the case key followed by
{', '.join(COLUMNS)}. The native visibility flag is bit 7 of the effect's
`+$0E` and the managed flag agrees with `effect.Visible`. Neither records
the pixels on screen. The checks end two updates after the decision.
They leave the physical controller mapping, beam timing, complete
damage and immunity paths, and auxiliary capacity outside this comparison.
"""
    output = visits.pack(("X3",), FILES, CASES, observations, outcomes, message, hashes)
    output["native.csv"] = "".join(
        ",".join(map(str, (key, *row))) + "\n" for key in CASES for row in samples[key])
    return output


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
