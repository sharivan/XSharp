"""Compare three X3 hitboxes and both Earth Commander arcs with the managed engine."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x3_mirror_contacts as cpu


DEST = asm.ROOT/"docs/parity/native-x3-contact-mirror"
FILES = (
    "XSharp.Enemies.X3/Enemies/Functional/Crablaster.cs",
    "XSharp.Enemies.X3/Enemies/Functional/MetaCapsule.cs",
    "XSharp.Enemies.X3/Enemies/Functional/MetaCapsuleShot.cs",
    "XSharp.Enemies.X3/Enemies/Functional/EarthCommander.cs",
    "XSharp.Enemies.X3/Enemies/Functional/EarthCommanderParts.cs",
    "XSharp.Enemies.X3/Enemies/Functional/X3EnemyContact.cs",
    "XSharp/Engine/Players/X3BusterControl.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharp.Tests/X3EarthCommanderReviewTests.cs", "XSharp.Tests/X3TrapperReviewTests.cs",
    "XSharp.Tests/X3EnemyVolleySlotTests.cs", "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "tools/parity/native_x3_contact_mirror.py", "tools/parity/test_x3_mirror_contacts.py",
)
MIRRORS = tuple("mirror_"+name for name in cpu.DESCRIPTORS)
ARCS = tuple(f"arc_{side}_{v:02X}" for side in cpu.SIDES for v in cpu.ARC)
CASES = MIRRORS + ARCS
MIRROR_COLUMNS = ("side", "defaultLeft", "cx", "cy", "rx", "ry",
                  "left", "outsideLeft", "right", "outsideRight", "upper", "outsideUpper", "lower", "outsideLower")
ARC_COLUMNS = ("visit", "bodyRight", "childRight", "inverted", "variant", "cx", "cy", "rx", "ry",
               "pointLeft", "minusOne", "center", "plusOne", "pointRight", "outsideLeft", "outsideRight",
               "playerCX", "playerCY", "playerRX", "playerRY", "playerDX", "playerDY", "request")
CS_NAME = "ContactMirrorResearch.cs"
FILTER = "FullyQualifiedName~ResearchContactMirror"
FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ContactMirrorResearch
{
    [Theory]
    [InlineData("crab", typeof(Crablaster), typeof(Crablaster))]
    [InlineData("capsule", typeof(MetaCapsule), typeof(MetaCapsule))]
    [InlineData("spark", typeof(MetaCapsule), typeof(MetaCapsuleShot))]
    public void ResearchContactMirror(string name, Type family, Type type)
    {
        using var host = new CommonEnemyIntegrationTests();
        typeof(CommonEnemyIntegrationTests).GetMethod("Prepare", BindingFlags.NonPublic | BindingFlags.Instance,
            new[] { typeof(Type) })!.Invoke(host, new object[] { family });
        var sprite = (Sprite)BaseEngine.Engine.Entities.Create(type, new
        {
            Origin = new Vector(256.75, 256.25)
        }).Target;
        var rows = new List<int[]>();
        for (int side = 0; side < 4; side++)
        {
            sprite.Direction = (side & 1) == 0 ? Direction.LEFT : Direction.RIGHT;
            sprite.UpsideDown = (side & 2) != 0;
            var box = sprite.Hitbox;
            int x = box.Center.X.Floor(), y = box.Center.Y.Floor();
            int Edge(int dx, int dy) => X3BusterControl.Intersects(box, new Box(x + dx, y + dy, 0, 0)) ? 1 : 0;
            int rx = box.Width.Floor() / 2, ry = box.Height.Floor() / 2;
            rows.Add(new[] { side, sprite.DefaultDirection == Direction.LEFT ? 1 : 0,
                x - sprite.Origin.X.Floor(), y - sprite.Origin.Y.Floor(), rx, ry,
                Edge(-rx, 0), Edge(-rx - 1, 0), Edge(rx, 0), Edge(rx + 1, 0),
                Edge(0, -ry), Edge(0, -ry - 1), Edge(0, ry), Edge(0, ry + 1) });
        }
        string root = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, "mirror_" + name + ".json"), JsonSerializer.Serialize(rows));
    }

    [Theory]
    [InlineData("left", -40)]
    [InlineData("same", 0)]
    [InlineData("right", 40)]
    public void ResearchContactMirrorArc(string name, int dx)
    {
        using var host = new CommonEnemyIntegrationTests();
        object Call(string method) => typeof(CommonEnemyIntegrationTests)
            .GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(host, null)!;
        var body = (EarthCommander) Call("SpawnEarthCommanderForContact");
        var player = (Player) Call("CreateX3ContactTarget");
        player.Origin = body.Origin + (dx, 80);
        var tick = typeof(CommonEnemyIntegrationTests)
            .GetMethod("TickEarthCommander", BindingFlags.NonPublic | BindingFlags.Static)!;
        void Step(Sprite sprite) => tick.Invoke(null, new object[] { sprite, 1 });
        Step(body);
        var engine = BaseEngine.Engine;
        var rotor = Assert.Single(engine.Entities.OfType<EarthCommanderRotor>());
        Step(rotor);
        Step(rotor);
        rotor.Break();
        player.Origin = body.Origin + (dx, 80);
        Step(body);
        Call("CompleteSpawns");
        var sparks = engine.Entities.OfType<EarthCommanderArc>().OrderBy(a => a.ControllerPriority).ToArray();
        Assert.Equal(2, sparks.Length);
        var attempts = (List<int>)player.GetType().GetProperty("Contacts")!.GetValue(player)!;
        foreach (var spark in sparks)
        {
            var rows = new List<int[]>();
            Assert.True(spark.Rotating);
            int half = spark.Mirrored ? 16 : 12;
            int yOffset = spark.Mirrored ? 0 : -12;
            int playerRadius = player.Hitbox.Width.Floor()/2;
            int extent = half*2 + playerRadius;
            int[] positions = { 0, 0, -extent-1, -extent, -half, 0, half, extent, extent+1 };
            for (int t = 0; t < positions.Length; t++)
            {
                attempts.Clear();
                int ox = player.Hitbox.Center.X.Floor() - player.Origin.X.Floor();
                int oy = player.Hitbox.Center.Y.Floor() - player.Origin.Y.Floor();
                player.Origin = spark.Origin + (positions[t]-ox, yOffset-oy);
                Step(spark);
                var box = spark.Hitbox;
                int x = spark.Origin.X.Floor(), y = spark.Origin.Y.Floor();
                int cx = box.Center.X.Floor() - x, cy = box.Center.Y.Floor() - y;
                int rx = box.Width.Floor() / 2, ry = box.Height.Floor() / 2;
                int Point(int px) =>
                    X3BusterControl.Intersects(box, new Box(x + px, y + cy, 0, 0)) ? 1 : 0;
                rows.Add(new[] { t, body.Direction == Direction.RIGHT ? 1 : 0,
                    spark.Direction == Direction.RIGHT ? 1 : 0, spark.UpsideDown ? 1 : 0,
                    spark.Mirrored ? 128 : 129, cx, cy, rx, ry, Point(-rx*2), Point(-1),
                    Point(0), Point(1), Point(rx*2), Point(-rx*2-1), Point(rx*2+1), ox, oy,
                    playerRadius, player.Hitbox.Height.Floor()/2,
                    player.Hitbox.Center.X.Floor() - x, player.Hitbox.Center.Y.Floor() - y,
                    attempts.Count == 0 ? 0 : Assert.Single(attempts) });
            }
            string root = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
            string variant = spark.Mirrored ? "80" : "81";
            File.WriteAllText(Path.Combine(root, "arc_" + name + "_" + variant + ".json"),
                JsonSerializer.Serialize(rows));
        }
    }
}
"""


def native():
    image = asm.load_game("X3")
    return {**cpu.mirrors(image), **cpu.arcs(image)}


def analyze(samples, measured):
    result = {}
    if any(set(data) != set(CASES) for data in (samples, measured)):
        raise ValueError("Unexpected X3 contact cases")
    for name in CASES:
        columns, count = (MIRROR_COLUMNS, 4) if name in MIRRORS else (ARC_COLUMNS, 9)
        for data in (samples, measured):
            visits.require_visits(data[name], count, len(columns), first=0)
        rows = list(zip(samples[name], measured[name], strict=True))
        changes = {}
        for i, field in enumerate(columns):
            differences = [[a[0], a[i], b[i]] for a, b in rows if a[i] != b[i]]
            if differences:
                changes[field] = differences
        item = dict(count=count, changedRows=sum(a != b for a, b in rows), differences=changes)
        if name in ARCS:
            item["playerChecks"] = [[a[0], a[20], a[-1], b[-1]] for a, b in rows if a[0] >= 2]
        result[name] = item
    return result


def describe(result, samples, measured):
    table = []
    for name in ARCS:
        a, b = samples[name], measured[name]
        checks = result[name]["playerChecks"]
        changed = [str(x) for t, x, left, right in checks if left != right]
        left = ", ".join(str(x) for _, x, damage, _ in checks if damage)
        right = ", ".join(str(x) for _, x, _, damage in checks if damage)
        table.append(f"| {name.split('_')[1]} | {a[1][4]:02X} | {a[1][1]} | {a[1][2]} | "
                     f"{a[1][5]} / {b[1][5]} | {left or 'none'} | {right or 'none'} | {len(changed)} |")
    diff = sum(a != b for name in ARCS for _, _, a, b in result[name]["playerChecks"])
    count = sum(len(result[name]["playerChecks"]) for name in ARCS)
    same = sum(result[name]["count"] - result[name]["changedRows"] for name in MIRRORS)
    return f"""# X3 contact offsets and Earth Commander arcs

[Movie controls](movie.md) · [Per-field differences](comparison.json) · [CPU tests](../../../tools/parity/test_x3_mirror_contacts.py) · [Managed fixture](../../../tools/parity/native_x3_contact_mirror.py)

The rotating pair disagrees on **{diff} of {count} player contact attempts**
after submission. The direction flags and the vertical centers agree.
The first horizontal center is already on opposite sides at initialization.
That persists after the orientation changes on the first active visit.

## Reproduce the side change

Break the rotor with the player 40 pixels to the left of the owner.
Follow the second arc (`$81`). After one active visit, bit 6 is clear,
both sides put the center 12 pixels above the origin and both use
half-extents (12,12). The cartridge places the horizontal center at
+12 and the managed box at −12. At t3 a player center 30 pixels to the
left touches only the managed rectangle. At t7 the opposite edge, 30
pixels to the right, touches only the native rectangle. Both request
three at the shared center and neither requests damage one pixel past
the outer edges.

The X offsets below are relative to the projected child origin.
The first column is the player's side before rotor loss. The two bits
are the body and child horizontal attributes after the first active
visit. Contact columns list the tested offsets that request damage.

| Player | Variant | Body | Child | Native / managed center X | Native contacts | Managed contacts | Changed |
| --- | --- | ---: | ---: | --- | --- | --- | ---: |
{chr(10).join(table)}

## Native path and scope

- [Rotor loss and allocation](../native-code/x3/x3-actor-earth-commander.md) enter at `$07:9C54`
  (file `$039C54`) with A8, X16, DBR `$06` and D `$0D18`. The fixture
  supplies the loss decision. `$02:E13F` sets bit 6 for a nonnegative
  wrapped player X difference. `$07:9C5C` reverses it. The real allocator
  receives two requests in order, even if the first fails. A single free
  slot gets `$80`. Each child saves D at +`$3E`. The even child reverses
  horizontal facing immediately. The odd child copies it.
- [Child initialization](../native-code/x3/x3-pool-f8d8-04.md)
  enters `$04:EC1E` (file `$026C1E`) with byte widths. t0 initializes the
  pose index at two and the countdown at five. `$04:ECDA` flips bit 7
  only for `$81`. `$04:ED33` doubles +`$0B` in A16, then truncates in X8.
  The words at `$06:D157` and `$06:D159` select `$06:D15F` and `$06:D173`.
  Their first bytes are positive 16 and 12, respectively. The first
  active dispatch enters `$04:EC79` and reverses bit 6 because +`$38`
  holds the owner's attributes with that bit inverted. The next visits
  keep a fixed owner. A countdown of zero advances the pose and reloads
  six, preserving the descriptor selected by the variant.
- [Player gate](../native-code/x3/x3-actor-crablaster.md)
  `$04:CB31` requires the previous submission and checks vehicle and
  inhibition bytes. The test holds those gates open from t2. It uses
  the native projection through `$04:ED4F` with a stationary parent record
  and +1 upward speed, then supplies the display flag. The only pose hook
  is `$04:B967`. Camera, animation advance and OAM are outside the test.
- [Rectangle comparison](../native-code/x3/x3-buster-hit.md)
  `$04:CC5C` (file `$024C5C`) negates a signed X offset for bit 6 and
  a signed Y offset for bit 7. The point controls supply a zero-sized
  peer. The player controls instead use `$06:B404` (file `$033404`),
  center (0,−1) and half-extents (6,14). A set carry at `$04:CB54`
  reaches the player branch `$04:CB56`. We record the nominal +`$26`
  amount before the damage service. The managed target logs the same
  kind of attempt and declines the damage. Neither column measures HP.

## Managed path

The fixture calls the existing X3 enemy integration setup, enables original
projectile slots, breaks the rotor and steps each spawned arc with the owner
held fixed. [EarthCommanderArc](../../../XSharp.Enemies.X3/Enemies/Functional/EarthCommanderParts.cs)
selects a negative local X center. A left-facing sprite retains that sign.
[The existing arc test](../../../XSharp.Tests/X3EarthCommanderReviewTests.cs)
explicitly checks the right edge at the origin for that direction.
Compare the local box with the positive cartridge displacement before
changing the facing logic. Keep the odd child's vertical inversion and
the shared inclusive overlap test. This comparison covers the rotating
pair. It leaves the regular volley and a whole-stage damage outcome open.

## Independent edge controls

For Crablaster (`$06:BDC3`), Meta Capsule (`$06:C079`) and its shot
(`$06:D211`), **{same} of 12** manually oriented box rows agree.
Each row checks center, two half-extents, four inclusive edges and the
neighbor one pixel outside each edge. Side bits 0 and 1 select right
and upside down. The second column records the managed default facing
against a supplied left-facing baseline. These controls bypass spawning.

## Regeneration

Run from the XSharp root with the pinned headerless X3 image selected
by `XSHARP_TEST_ROM_X3`. Use the .NET 9 SDK for a fresh engine comparison.
The last command updates the measurements and the source fingerprints.

```sh
python -B tools/parity/native_x3_contact_mirror.py
python -B tools/parity/native_x3_contact_mirror.py --compare-managed
python -B tools/parity/native_x3_contact_mirror.py --compare-managed --write
```

[Native rows](native.csv) and [managed rows](managed.csv) have no header.
Read each line as case name followed by the columns below. Arc request
values are zero or three. For the point checks, one means inclusive overlap.

- Mirror rows use `{', '.join(MIRROR_COLUMNS)}`.
- Arc rows use `{', '.join(ARC_COLUMNS)}`.
"""


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    docs = visits.pack(("X3",), FILES, CASES, observations, result,
                       describe(result, samples, observations), hashes)
    data = []
    for key in CASES:
        data.extend(",".join(map(str, [key, *row])) for row in samples[key])
    docs["native.csv"] = "\n".join(data)+"\n"
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
