"""Compare independently scheduled X3 Crush Crawfish, the three Triad nodes and player capture."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
from test_x3_bank01_pickups import foreground
from test_x3_crawfish_capture import crawfish

DEST = asm.ROOT / "docs/parity/native-crawfish-capture"
FILES = (
    "XSharp.Bosses.X3/CrushCrawfish.cs", "XSharp.Bosses.X3/Controllers/CrushCrawfishControl.cs",
    "XSharp.Bosses.X3/Controllers/CrushCrawfishContact.cs", "XSharp/Engine/Entities/Player.cs",
    "XSharp/Engine/Entities/PlayerCaptureDamage.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Enemies/Enemy.cs", "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs",
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/Entities/Weapons/Weapon.cs",
    "XSharp/Engine/Players/X3TriadNode.cs", "XSharp/Engine/Entities/Weapons/X3TriadThunderWeapon.cs",
    "XSharp.Tests/X3SpecialWeaponSlotTests.cs", "XSharp.Tests/GravityWellIntegrationTests.cs",
    "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Tests/PlayerBusterChargeTests.cs",
    "XSharp.Tests/FrostShieldIntegrationTests.cs", "XSharp.Tests/PlayerCaptureTests.cs", "tools/parity/test_x3_bank01_pickups.py", "tools/parity/test_x3_boss_defeat.py",
    "tools/parity/test_x3_doppler_defeat.py", "tools/parity/test_x3_player_actions.py", "tools/parity/test_x3_crawfish_capture.py",
    "tools/parity/native_crawfish_capture.py",
)
CASES = tuple(f"x{x}s{s}" for x, s in ((6290, 2), (6290, 3), (6290, 4), (6290, -1),
                                        (6289, 3), (6291, 3), (6288, 4), (6287, 4), (6286, 4)))
FILTER = "FullyQualifiedName~ResearchCrawfishCapture"
MANAGED = ("tick x y hp bossX bossY mode state step timer health cooldown grab release hold captured "
           "accepted column nodeX nodeY armed").split()
CS_NAME = "CrawfishCaptureResearch.cs"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X3;
using XSharp.Engine.Sound;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(6290, 2)]
    [InlineData(6290, 3)]
    [InlineData(6290, 4)]
    [InlineData(6290, -1)]
    [InlineData(6289, 3)]
    [InlineData(6291, 3)]
    [InlineData(6288, 4)]
    [InlineData(6287, 4)]
    [InlineData(6286, 4)]
    public void ResearchCrawfishCapture(int x, int fire)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        var player = PrepareGravityHost();
        engine.UseOriginalObjectSlots = true;
        RegisterTriadForSlotTests();
        var channel = new Mock<SoundChannel>(1f);
        channel.Protected().Setup<ISoundStream>("CreateSoundStream").Returns(new Mock<ISoundStream>().Object);
        Set("soundChannels", Enumerable.Repeat(channel.Object, 8).ToList());
        Set("precachedSounds", new List<PrecachedSound> { new("Small Hit", "fixture"), new("X Hurt", "fixture") });
        Set("precachedSoundsByName", new Dictionary<string, int> { ["Small Hit"] = 0, ["X Hurt"] = 1 });
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        player.Origin = (x - 6144, 175);
        player.Velocity = Vector.NULL_VECTOR;

        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine)
            .GetField("precacheActions", hidden)!.GetValue(engine)!;
        foreach (var type in new[] { typeof(CrushCrawfish), typeof(BossHealthHUD) })
            actions[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var boss = engine.Entities.Create<CrushCrawfish>().Target;
        typeof(Entity).GetProperty(nameof(Entity.Alive))!.SetValue(boss, true);
        typeof(Sprite).GetMethod("InitializeHealth", hidden)!.Invoke(boss, [(FixedSingle)32]);
        boss.Visible = true;
        var control = new CrushCrawfishControl((32, 128));
        typeof(CrushCrawfish).GetProperty(nameof(CrushCrawfish.Control))!.SetValue(boss, control);
        var resolve = typeof(CrushCrawfish).GetMethod("ResolveWeapons", hidden)!;
        var capture = typeof(CrushCrawfish).GetMethod("ApplyCapture", hidden)!;
        var grab = typeof(CrushCrawfish).GetMethod("CanGrab", hidden)!;
        var input = new CrushCrawfishInput((0, 0), player.Origin) { PlayerGrounded = true, FloorY = 167 };
        for (int i = 0; i < 400 && control.Mode == 0; i++) control.Advance(input);
        Assert.Equal(2, control.Mode);
        Assert.Equal(new Vector(192, 167), control.Origin);
        Assert.True(player.CanBeCapturedBy(boss));

        static int Bit(bool value) => value ? 1 : 0;
        var rows = new List<int[]>();
        X3TriadThunderWeapon[] nodes = [];
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int t = 0; t <= 13; t++)
        {
            clock.SetValue(engine, engine.FrameCounter + 1);
            player.PushKeys(t == fire ? Keys.SHOT : Keys.NONE);
            if (t == fire)
            {
                Assert.True(engine.TryFireSelectedWeapon(player, false));
                nodes = engine.Entities.OfType<X3TriadThunderWeapon>().OrderBy(w => w.PartIndex).ToArray();
                Assert.Equal(3, nodes.Length);
                foreach (var node in nodes)
                {
                    node.CreateResources();
                    node.NotifySpawn();
                    node.PostSpawn();
                }
            }
            foreach (var node in nodes)
            {
                node.PreThink();
                node.DoFrame();
                node.PostThink();
            }
            int column = -1;
            bool owner = player.CaptureOwner == boss;
            var tick = input with
            {
                Player = player.Origin, FrameCounter = t,
                PlayerState = owner ? (byte)0x16 : (byte)0,
                PlayerAlive = owner || player.CanBeCapturedBy(boss),
                Overlap = origin => (bool)grab.Invoke(boss, [origin])!
            };
            control.Advance(tick, () =>
            {
                var hit = (CrushCrawfishContact.ResolvedHit?)resolve.Invoke(boss, null);
                if (hit != null) column = hit.Value.WeaponId;
                return hit;
            });
            capture.Invoke(boss, [player]);
            var first = nodes.FirstOrDefault();
            rows.Add([t, player.Origin.X.Floor() + 6144, player.Origin.Y.Floor() + 1536, player.Health.Floor(),
                      control.Origin.X.Floor() + 6144, control.Origin.Y.Floor() + 1536,
                      control.Mode, control.State, control.Step, control.Timer, control.Health, control.HitCooldown,
                      Bit(control.GrabStarted), Bit(control.ReleasePlayer), Bit(control.HoldPlayer),
                      Bit(player.CaptureOwner == boss), Bit(control.DamageAccepted), column,
                      first == null ? 0 : first.Origin.X.Floor() + 6144,
                      first == null ? 0 : first.Origin.Y.Floor() + 1536, Bit(first != null && first.Damage > 0)]);
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"x{x}s{fire}.json"), JsonSerializer.Serialize(rows));
    }
}
"""

NATIVE = ("tick x y hp action phase pending firstPost override lock immunity bossX bossY mode state step "
          "timer health cooldown grab release hold captured hitFlag column nodeX nodeY nodeStatus").split()


def native():
    image = asm.load_game("X3")
    base = foreground(image, 6, 6)
    samples = {}
    for key in CASES:
        x, shot = map(int, key[1:].split("s"))
        samples[key] = [[row[field] for field in NATIVE] for row in crawfish(image, x, shot, base=base)]
    return samples

def _rows(data, columns):
    return [dict(zip(columns, row)) for row in visits.require_visits(data, 14, len(columns), first=0)]


def _first(rows, predicate):
    return next((r["tick"] for r in rows if predicate(r)), None)


def _profile(rows):
    grab = _first(rows, lambda r: r["grab"])
    hit = _first(rows, lambda r: r["health"] < 32)
    return dict(grab=grab, debit=hit, column=None if hit is None else rows[hit]["column"],
                release=_first(rows, lambda r: r["release"]),
                heldPosition=_first(rows, lambda r: r["hold"]),
                capture=_first(rows, lambda r: r["captured"]),
                playerDebit=_first(rows, lambda r: r["hp"] < 16),
                finalPlayerHP=rows[-1]["hp"], finalBossHP=rows[-1]["health"])


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Missing or extra Crawfish trials")
    result = {}
    for name in CASES:
        x, shot = map(int, name[1:].split("s"))
        a = _rows(samples[name], NATIVE)
        b = _rows(observations[name], MANAGED)
        for rows in (a, b):
            start = rows[0]
            if [start[k] for k in ("x", "y", "hp", "bossX", "bossY", "health")] != [x, 1711, 16, 6336, 1703, 32]:
                raise ValueError(f"Different combat start in {name}")
            for r in rows:
                if any(r[k] not in (0, 1) for k in ("grab", "release", "hold", "captured")):
                    raise ValueError(f"Unexpected control flag in {name}")
                active = 0 <= shot <= r["tick"]
                if active != bool(r["nodeX"] and r["nodeY"]):
                    raise ValueError(f"Unexpected node life in {name}")
        cpu, managed = _profile(a), _profile(b)
        cpu.update(post=_first(a, lambda r: r["firstPost"] == 0x96),
                   override=_first(a, lambda r: r["override"] != 0),
                   hurt=_first(a, lambda r: r["action"] == 0x0E))
        # Compare a retained $96 with an owner assignment separately from
        # comparing the state at the end of each scheduler pass.
        decisions = [l["tick"] for l, r in zip(a, b)
                     if l["grab"] and r["grab"] and (l["pending"] == 0x96) != bool(r["captured"])]
        groups = dict(boss="bossX bossY mode state step timer health cooldown",
                      position="x y", playerHP="hp", trigger="grab", leader="nodeX nodeY", capture="captured")
        differences = {group: [l["tick"] for l, r in zip(a, b) if any(l[k] != r[k] for k in fields.split())]
                       for group, fields in groups.items()}
        differences["handoff"] = decisions
        result[name] = dict(x=x, shot=shot, cpu=cpu, managed=managed, differentTicks=differences)
    return result

def _show(value):
    return "–" if value is None else str(value)


def documents(samples, observations, hashes=None):
    report = analyze(samples, observations)
    lines = []
    for key, r in report.items():
        a, b = r["cpu"], r["managed"]
        first = next(iter(r["differentTicks"]["handoff"]), None)
        values = (r["x"], r["shot"] if r["shot"] >= 0 else None, a["grab"], b["grab"],
                  a["debit"], b["debit"], a["override"], a["capture"], b["capture"],
                  b["release"], first, a["finalPlayerHP"], b["finalPlayerHP"])
        lines.append("| " + " | ".join(map(_show, values)) + " |")
    agreements = sum(14 - len(r["differentTicks"]["boss"]) for r in report.values())
    decisions = sum(len(r["differentTicks"]["handoff"]) for r in report.values())
    main = report["x6290s3"]
    late = report["x6290s4"]
    message = f"""# X3 Crush Crawfish and Triad Thunder on the same visit

The first body dash can request capture during the same update in which
a Triad node hits the boss. This is the body attack, separate from the
detached pincer. In the recorded trials, {agreements} of {14 * len(report)}
matched visits agree on the boss's X, Y, mode, action, step, timer,
health and cooldown. There are {decisions} decisions where both sides
attempt to grab and disagree on the handoff.

At X=6290 with Shot on t3, the CPU first executes player action $16 at
t{_show(main["cpu"]["capture"])}. The managed controller first attempts to grab on
t{_show(main["managed"]["grab"])} and first requests release on t{_show(main["managed"]["release"])}.
At the end of t13, CPU and managed player HP are {main["cpu"]["finalPlayerHP"]}
and {main["managed"]["finalPlayerHP"]}. With Shot on t4, the final HP
values are {late["cpu"]["finalPlayerHP"]} and {late["managed"]["finalPlayerHP"]}.

## First occurrences and controls

C denotes the CPU and M the managed fixture. Times count from the first
combat visit, t0. A dash means the input was absent or the condition did
not occur through t13. Hit is the first boss HP debit. Replace is an
additional nonzero write overwriting $96 on the same visit. Active is
the first CPU $16 action, owner the first managed assignment. Split
compares a retained $96 at the end of a grab visit against actual managed
ownership, even though the CPU action runs on the following visit.

| Initial X | Shot | Grab C | Grab M | Hit C | Hit M | Replace C | Active C | Owner M | Release M | Split | HP C | HP M |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
{chr(10).join(lines)}

## CPU evidence

The pinned X3 USA foreground for stage 6 supplies the floor beneath X
at Y=1711. The camera stays at (6144,1536), the player has 16 HP, the
uncharged weapon selector is 6 and $1FBF is $5C00. Family 3 event 127
at (6176,1664) supplies the $54 body. The test starts from room-ready
positioning and jumps to the final health pulse with body Y=1703.
Combat starts at (6336,1703) with 32 HP. No other placements, entrance
dialogue or physical pad polling run. The ordinary $00:D957 scheduler
sees held and fresh Shot on just one pass, with no substituted combat
calls. Transfer cursors are cleared between visits.

- At X=6290 on t11, $03:D30D accepts the 40-pixel separation after the
  dash. With X=6289 the 41-pixel gap misses. On t12 the analogous edge
  is between X=6287 and X=6286. $03:D31A (file $01D31A) calls
  $04:D034 (file $025034) and writes $96 to $0A7B after the player ran.
- With Shot on t3, the leading node reaches (6290,1671) on t11.
  $03:D1EF calls $04:CB74. Column 9 against receiver $17 removes
  three HP, bypassing $03:D20B. The nonlethal weakness test at
  $03:D296 (file $01D296) reads the current $09DA, still zero, and
  branches over $03:D29D. At t12 $04:9353 runs with the new action
  $16, while the boss takes its recovery path instead of $03:D352.
- With Shot on t4 or without a shot at X=6290, the t11 body-contact
  path reaches $04:CD74. The player loses one HP and $8E overwrites
  $96. At t12 the boss writes the held coordinates at $03:D352 while
  the player executes $0E. A weakness at that point still skips release.
- Separate CPU tests seed +$30=1 and +$6B. A count of 11 permits this
  contact. At 12, $04:801B caches the inhibition in +$8A before the
  counter expires. $04:CB46 redirects the contact to an absent alternate
  target. At 13, $03:D209 skips contact. With an established $16 at t12,
  $03:D29D calls $04:D0C0, posting $88 for t13. A separate 3-HP boss
  takes $03:D244 on t11 and posts $9E on t12. These are CPU controls
  outside the nine paired cases.

See the [body dispatch](../native-code/x3/x3-actor-54.md),
[player directory](../native-code/x3/x3-shared-04823f.md) and
[contact review](../../bosses/review/crush-crawfish/Contact.md).

## Managed measurement and limits

The fixture uses the X3 player profile and the original object slots.
It translates the camera to (0,0), supplies the player position, advances
CrushCrawfishControl through the introduction with FloorY=167, and
checks the first combat origin. A single TryFireSelectedWeapon call
creates three uncharged nodes. Their spawn and PreThink, DoFrame and
PostThink run in part order, with one common frame clock. The controller
calls CanGrab and ResolveWeapons on an actual CrushCrawfish. The latter
runs CheckFirstX3Weapon. ApplyCapture then runs on the real player.
Resource placeholders and silent mock channels satisfy the test host.

The reviewed ReceiveHit sets ReleasePlayer on simultaneous weakness
and GrabStarted. ApplyCapture checks both flags before TryCapture.
ResolveWeapons suppresses body damage while GrabStarted or HoldPlayer
is set. At X=6290 with Shot on t3, the recorded managed player first
loses HP on t{_show(main["managed"]["playerDebit"])}. At that point neither flag protects the managed
player. With Shot on t4 the CPU has already replaced the pending capture
by the time the weapon hits. Check the post order and the next contact
together. The managed player does not run Tick or terrain physics here.
The boss wrapper's full OnThink, the live room, rendering and inputs
after hurt or release are outside the comparison. Later position and
leader differences cannot independently establish a physics bug.

The recording used a reduced .NET 9 test project with the fixture and
matching XSharp.Tests sources linked against prebuilt research assemblies.
The managed fixture computes each path without consuming the CPU rows.
Player and node coordinates in both files are world pixels. The CPU
release column marks execution of $03:D29D. Managed release is a
controller request, which may precede any owner assignment. The native
node status is +$30 after collision and is not the managed armed flag.

- `native.csv` contains a header and the full CPU rows.
- `managed.csv` uses the shared headerless format in this order.
  `case {" ".join(MANAGED)}`
- `comparison.json` stores the source fingerprints, per-case first
  occurrences and all differing visit indices for the selected fields.

Set `XSHARP_TEST_ROM_X3` and run
`python -B tools/parity/native_crawfish_capture.py` to replay.
Use `--compare-managed` for a fresh managed measurement and
`--compare-managed --write` to update the record.
"""
    files = visits.pack(("X3",), FILES, CASES, observations, report, message, hashes)
    files["native.csv"] = visits.table(["case", *NATIVE],
                                      ([key, *row] for key in CASES for row in samples[key]))
    return files


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
