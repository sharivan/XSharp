"""Pair original X3 Hangerter contact with the managed Buster and suspension controls."""
import json
import sys

import annotated_routines as asm
import native_visit_reports as visits

DEST = asm.ROOT/"docs/parity/native-hangerter-contact"
CS_NAME = "ResearchHangerterContact.cs"
FILTER = "FullyQualifiedName~ResearchHangerterContact"
POINTS = {
    "center": (0, 0), "right": (28, 0), "past_right": (29, 0), "left": (-28, 0), "past_left": (-29, 0),
    "top": (0, -13), "above": (0, -14), "bottom": (0, 13), "below": (0, 14),
    "corner": (-28, 13), "outside": (28, -14),
}
CASES = tuple("hangerter_"+k for k in POINTS)

FIXTURE = r"""using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("center", 0, 0)]
    [InlineData("right", 28, 0)]
    [InlineData("past_right", 29, 0)]
    [InlineData("left", -28, 0)]
    [InlineData("past_left", -29, 0)]
    [InlineData("top", 0, -13)]
    [InlineData("above", 0, -14)]
    [InlineData("bottom", 0, 13)]
    [InlineData("below", 0, 14)]
    [InlineData("corner", -28, 13)]
    [InlineData("outside", 28, -14)]
    public void ResearchHangerterContact(string label, int dx, int dy)
    {
        engine.PlayerBuster = BusterProfile.X3;
        PrepareBusterSheet();
        var owner = Target();
        owner.Origin = (192, 156);
        Floor();
        engine.Camera.SetOrigin((128, 112), false);
        engine.UpdatePlayerPhysicsBeforeActors = true;
        PrepareVictoroidEffects();
        // Only the hanger advances. Keep the vehicle in its spawn queue.
        PrepareFacingSprite<ChimeraRideArmor>(nameof(ChimeraRideArmor), "Chimera", 1);
        var cargo = Get<List<SpriteSheet>>("spriteSheets")[^1];
        foreach (var model in new[] { "Kangaroo", "Hawk", "Frog" })
            cargo.AddFrameSquence(model).AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var body = CreateHangerter(0);
        Get<Dictionary<string, int>>("precachedSoundsByName")["Small Hit"] = 0;
        NativeX3Buster Pellet()
        {
            NativeX3Buster shot = engine.Entities.Create<NativeX3Buster>(new
            {
                PlayerOwner = owner, WeaponId = (byte)0, OverrideProfile = BusterProfile.X3,
                InitialDirection = Direction.RIGHT, Origin = body.Origin + (dx, 3+dy)
            });
            shot.Spawn();
            StartArmWeapon(shot);
            for (int i = 0; i < 3 && shot.Damage == 0; i++)
            {
                shot.PreThink();
                shot.DoFrame();
            }
            shot.Origin = body.Origin + (dx, 3+dy);
            Assert.True(shot.Damage > 0);
            Assert.Equal(8, shot.Hitbox.Width.Floor());
            Assert.Equal(8, shot.Hitbox.Height.Floor());
            Assert.Equal(48, body.Hitbox.Width.Floor());
            Assert.Equal(18, body.Hitbox.Height.Floor());
            return shot;
        }
        var records = new List<int[]>();
        var pellet = Pellet();
        for (int t = 1; t <= 4; t++)
        {
            if (t == 3)
            {
                pellet.Kill();
                pellet = Pellet();
            }
            if (t == 4) pellet.Kill();
            int touch = t < 4 && pellet.CanHit(body) ? 1 : 0;
            StepHangerter(body);
            records.Add([t, dx, dy, touch, body.Health.Floor(), body.PendingDestruction ? 1 : 0,
                body.ReleaseRequested ? 1 : 0, body.MarkedToRemove ? 1 : 0, body.ControllerAge,
                body.Visible ? 1 : 0, body.CurrentAnimation.CurrentFrame]);
        }
        var path = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(path, "hangerter_"+label+".json"), JsonSerializer.Serialize(records));
    }
}
"""


FILES = (
    "docs/parity/native-column-contacts/observed.json",
    "tools/parity/native_column_contacts.py", "tools/parity/native_hangerter_contact.py",
    "tools/parity/test_x3_column_contacts.py",
    "tools/parity/native_probe.py", "tools/parity/native_actor_headers.py",
    "tools/parity/native_kurageil_ports.py", "tools/parity/test_x3_drill_shaft.py",
    "tools/parity/native_x23_contact_boxes.py", "tools/parity/native_contact_watch.py",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/BusterProfileTests.cs",
    "XSharp.Tests/PlayerArmFiringTests.cs", "XSharp.Tests/X3HangerterReviewTests.cs",
    "XSharp.Tests/X3BladyReviewTests.cs", "XSharp.Tests/X3VictoroidCombatTests.cs",
    "XSharp.Tests/ImportedFacingTests.cs", "XSharp.Enemies.X3/Assets/Enemies/Hangerter.json",
    "XSharp.Enemies.X3/Enemies/Functional/Hangerter.cs", "XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs",
    "XSharp.Enemies.X3/X3EnemyDamage.cs", "XSharp.Enemies.X3/X3EnemyDamageData.g.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharp/Engine/Entities/Weapons/NativeX3Buster.cs",
    "XSharp/Engine/Entities/Weapons/Weapon.cs", "XSharp/Engine/Players/X3BusterControl.cs",
    "XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs",
)
COLUMNS = "visit dx dy canHit health pending release removed age visible pose".split()


def native():
    import native_column_contacts as c
    data = json.loads((c.DEST/"observed.json").read_bytes())
    c.validate(data)
    if c.POINTS != POINTS:
        raise ValueError("Changed reference positions")
    return data["hangerter"]


def analyze(reference, managed):
    if reference.keys() != POINTS.keys() or set(managed) != set(CASES):
        raise ValueError("Wrong set of offsets")
    examples = {}
    for name, (dx, dy) in POINTS.items():
        rows = visits.require_visits(managed["hangerter_"+name], 4, len(COLUMNS))
        original = visits.require_visits(reference[name], 4, 9)
        old, new = [], []
        for sample, controller in zip(original, rows):
            t, x, y, can_hit, hp, pending, release, removed, age, visible, pose = controller
            if (x, y) != (dx, dy) or any(v not in (0, 1) for v in (can_hit, pending, release, removed, visible)):
                raise ValueError("Invalid pellet placement or controller flag")
            old.append([sample[1], int(sample[2] == 4), int(sample[3] == 4), 1-sample[4]])
            new.append([hp, pending, release, removed])
        differences = [i for i, (a, b) in enumerate(zip(old, new), 1) if a != b]
        examples[name] = dict(offset=[dx, dy], original=old, controller=new, differences=differences,
                              eligibility=[row[3] for row in rows], age=[row[8] for row in rows])
    return examples



def describe(results):
    matched = sum(4-len(ex["differences"]) for ex in results.values())
    table = []
    for name, result in results.items():
        def show(seq):
            return " ".join(map(str, seq))
        hp = [r[0] for r in result["controller"]]
        table.append(f'| {name} | {show(result["offset"])} | {show(result["eligibility"])} | {show(hp)} | '
                     f'{show(result["age"])} | {show(result["differences"]) or "none"} |')
    return f"""# X3 Hangerter · Previous submission and the ordinary pellet

The [stage 01 comparison](../native-column-contacts/README.md) pairs
11 offsets of an ID-zero Buster pellet with 11 controller tests.
**{matched} of 44 visits** agree on all four compared values. Each row of
[the report](comparison.json) stores health, pending death, release and
retirement, in that order. The SNES indicators are low HP, phase 4,
`$0CCB` equal to 4 and a cleared slot. The XSharp indicators are
`Health`, `PendingDestruction`, `ReleaseRequested` and `MarkedToRemove`.

| Test | dx dy | CanHit by visit | Controller HP | Controller age | Different visits |
|---|---|---|---|---|---|
""" + "\n".join(table) + """

The 48×18 receiver center is three pixels below its origin. The 8×8
pellet can touch at absolute separations 28 and 13, including the corner.
The adjacent outside offsets isolate each limit. The helper calls
`CanHit` before each of the first three hanger updates. At center
it already returns true on visit 1, but the previous submission is
absent. The pellet stays in place. Health first drops from five to two
on visit 2. A fresh pellet on 3 leaves zero HP and pending destruction.
The age stops at two. Only visit 4 publishes release and retirement.

## Controlled scope

The [controller](../../../XSharp.Enemies.X3/Enemies/Functional/Hangerter.cs)
runs through `PreThink`, `DoFrame` and `PostThink` with early player physics
enabled. The fixture brings a `NativeX3Buster` to positive damage, then
places it at the specified contact point. It replaces the first shot
before step 3 and removes the replacement before step 4. The SNES test
supplies two weapon slots with the corresponding receiver-relative
positions. Neither run simulates the flight to that position.

The ordinary hanger creates a vehicle. The managed vehicle stays queued
with placeholder frame sequences for its four model names. The study
tests the hanger's release request. It leaves actual vehicle movement,
link recovery, acquisition, player collision, draw state equivalence and
scene parity open. The idle age, visibility and pose in
[managed.csv](managed.csv) are controller observations only. Each line
contains the scenario key followed by visit, dx, dy, CanHit, health,
pending, release, removal, age, visibility and pose. The final eligibility
is zero because the projectile has been removed.

Run `python tools/parity/native_column_contacts.py` with the pinned
X3 image to recheck the native observations. Then run
`python tools/parity/native_hangerter_contact.py` for the archived
measurements or add `--compare-managed` to exercise .NET 9. The
`--write` option requires a fresh managed run.
"""


def documents(data, managed, hashes=None):
    results = analyze(data, managed)
    return visits.pack(("X3",), FILES, CASES, managed, results, describe(results), hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
