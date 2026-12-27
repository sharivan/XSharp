"""Compare Flame Mammoth's first landing, stagger admission and release in X1."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import test_x1_player_stagger as stagger


DEST = asm.ROOT / "docs/parity/native-mammoth-stun"
FILES = (
    "XSharp.Bosses.X1/Mammoth.cs", "XSharp.Bosses.X1/MammothAtlas.cs", "XSharp.Bosses.X1/MammothShot.cs",
    "XSharp.Bosses.X1/Controllers/MammothArt.g.cs", "XSharp.Bosses.X1/Controllers/FlameMammothControl.cs",
    "XSharp/Engine/Entities/Enemies/Bosses/Boss.cs", "XSharp/Engine/World/Layout.cs",
    "XSharp/Engine/Collision/SpriteCollider.cs", "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/Entities/PlayerControlSources.cs",
    "XSharp/Engine/Entities/PlayerSolidContacts.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
    "XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs", "XSharpShared/Engine/Collision/CollisionData.cs",
    "XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs", "XSharpShared/Math/Fixed/Geometry/Vector.cs",
    "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/NativeEventActivationTests.cs",
    "XSharp.Tests/ImportedFacingTests.cs", "XSharp.Tests/X1FlameMammothControlTests.cs",
    "tools/parity/native_probe.py", "tools/parity/native_placements.py", "tools/parity/annotated_routines.py",
    "tools/parity/native_layouts.py", "tools/parity/test_x1_bank81_effects.py",
    "tools/parity/test_x1_bank81_successors.py", "tools/parity/test_x1_bank82_successors.py",
    "tools/parity/test_x1_boss_victory.py", "tools/parity/test_x1_stage_admission.py",
    "tools/parity/test_x1_player_stagger.py", "tools/parity/native_mammoth_stun.py",
)
CS_NAME = "MammothStunResearch.cs"
FILTER = "FullyQualifiedName~ResearchMammothStun"
CASES = tuple(f"mammoth_stun_{gate}" for gate in stagger.GATES)
COLUMNS = ("visit", "bossStep", "offer", "bossX256", "bossY256", "count", "held")

FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class MammothStunResearch
{
    const BindingFlags Local = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Type Host = typeof(CommonEnemyIntegrationTests);

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(29)]
    [InlineData(30)]
    public void ResearchMammothStun(int gate)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        void Set(string name, object value) => typeof(BaseEngine).GetField(name, Local)!.SetValue(engine, value);
        Set("playerProfile", PlayerProfile.X1);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, Activator.CreateInstance(typeof(World), Local, null, [4, 32], null));
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        Set("cameraConstraints", new List<Vector>());
        engine.CameraConstraintsBox = new Box(7680, 512, 384, 224);
        for (int x = 7808; x <= 8064; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 704), CollisionData.RIGHT_CONVEYOR);
        Host.GetMethod("PrepareEventSpawning", Local)!.Invoke(host, null);
        var player = (Player)Host.GetMethod("Target", Local)!.Invoke(host, null)!;
        typeof(Player).GetMethod("ApplyConsolePhysics", Local)!.Invoke(player, [new StrictMegaManXPhysicsProfile()]);
        // Actor input only. Supply a grounded standing player outside the body.
        // No player tick, moving floor for the player, weapon, or rendering pass.
        player.Origin = (7972, 687);
        typeof(Player).GetField("state", Local)!.SetValue(player, PlayerState.STAND);
        typeof(Sprite).GetField("spriteCollider", Local)!.SetValue(player,
            typeof(Sprite).GetMethod("CreateSpriteCollider", Local)!.Invoke(player, null));
        typeof(Sprite).GetProperty("CheckCollisionWithWorld")!.SetValue(player, false);
        typeof(Sprite).GetProperty("CheckCollisionWithSolidSprites")!.SetValue(player, true);
        typeof(Player).GetField("solidContactSides", Local)!.SetValue(player, Direction.DOWN);
        Assert.True(player.Landed);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((7935, 768), false);
        void Fake(Type type, string sheet, string animation, int count) =>
            Host.GetMethod("PrepareFacingSprite", Local)!.MakeGenericMethod(type)
                .Invoke(host, [sheet, animation, count]);
        Fake(typeof(BossHealthHUD), "HP", "Guard", 1);
        Fake(typeof(Mammoth), "X1.FlameMammoth", "Body", 64);
        Mammoth boss = engine.Entities.Create<Mammoth>();
        boss.Origin = (7935, 672);
        boss.Spawn();
        Host.GetMethod("FinishSpawn", Local)!.Invoke(host, [boss]);
        var control = typeof(Mammoth).GetProperty("Control", Local)!.GetValue(boss)!;
        PropertyInfo Prop(string name) => control.GetType().GetProperty(name, Local)!;
        void Write(string name, int value)
        {
            var p = Prop(name);
            p.SetValue(control, p.PropertyType.IsEnum ? Enum.ToObject(p.PropertyType, value) : Convert.ChangeType(value, p.PropertyType));
        }
        int Read(string name) => Convert.ToInt32(Prop(name).GetValue(control));
        // Last airborne body sample at the end of visit 284.
        Write("Phase", 2);
        Write("Step", 6);
        Write("Horizontal", -480);
        Write("Upward", -1357);
        Write("X256", 7890 * 256 + 192);
        Write("Y256", 668 * 256 + 130);
        Write("Health", 32);
        Write("Animation", 3);
        typeof(Mammoth).GetMethod("SyncMotion", Local)!.Invoke(boss, null);
        var think = typeof(Mammoth).GetMethod("OnThink", Local)!;
        var rows = new List<int[]>();
        for (int t = 285; t <= 349; t++)
        {
            if (gate != 0 && (t == 285 || t == 285 + gate))
                player.InputLocked = t == 285;
            Assert.True(player.Landed);
            Assert.True(boss.Alive);
            think.Invoke(boss, null);
            rows.Add([t, Read("Step"), Read("StunClock"), Read("X256"), Read("Y256"),
                (int)typeof(Mammoth).GetField("stun", Local)!.GetValue(boss)!,
                player.IsEncounterHeldBy(boss) ? 1 : 0]);
        }
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            $"mammoth_stun_{gate}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    image = asm.load_game("X1")
    stagger.check_floor(image)
    result = {}
    for case, gate in zip(CASES, stagger.GATES):
        rows = stagger.mammoth_stun(image, gate)
        result[case] = [[r["t"], r["step"], r["offer"], r["bx"], r["by"], r["count"],
                         int(r["action"] == 0x36)] for r in rows]
    return result


def _summary(rows, gate):
    visits.require_visits(rows, stagger.FINAL - stagger.FIRST + 1, len(COLUMNS), stagger.FIRST)
    for visit, step, offer, x, y, count, held in rows:
        if (not 0 <= step <= 255 or not 0 <= offer <= 30 or not 0 <= count <= 255 or
                not 0 <= x < 1 << 24 or not 0 <= y < 1 << 24 or held not in (0, 1)):
            raise ValueError(f"Invalid landing sample at {visit}")
        if visit < stagger.FIRST + gate and held:
            raise ValueError(f"Unexpected ownership during the supplied lock at {visit}")
    first = next((r for r in rows if r[6]), None)
    after = [] if first is None else [r for r in rows if r[0] > first[0]]
    return dict(landing=next((r[0] for r in rows if r[1] == 8), None),
                xyOnFirstVisit=rows[0][3:5],
                accepted=first[0] if first else None, countAtAcceptance=first[5] if first else None,
                firstDecrease=next((r[0] for r in after if r[5] < first[5]), None),
                firstFree=next((r[0] for r in after if not r[6]), None),
                heldVisits=sum(r[6] for r in rows))


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Expected the four stagger controls")
    result = {}
    for case, gate in zip(CASES, stagger.GATES):
        a, b = samples[case], observations[case]
        before, after = _summary(a, gate), _summary(b, gate)
        pairs = list(zip(a, b))
        result[case] = dict(rows=len(a), suppliedLockVisits=gate,
                            native=before, managed=after,
                            firstDifference=next((r[0] for r, s in pairs if r != s), None),
                            firstOwnershipDifference=next((r[0] for r, s in pairs if r[6] != s[6]), None),
                            differentVisits=sum(r != s for r, s in pairs),
                            fields={key: sum(r[i] != s[i] for r, s in pairs) for i, key in enumerate(COLUMNS)})
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    def pair(a, b, field):
        return " / ".join("—" if r[field] is None else str(r[field]) for r in (a, b))
    lines = [
        "# X1 Flame Mammoth landing and player recovery", "",
        "Flame Mammoth offers 30 visits of stagger on landing. On the SNES the player "
        "spends 32 visits preparing, launching and returning to the ground before the "
        "first countdown visit. The body can offer fewer than 30 if the player is "
        "initially unavailable.", "",
        "Each pair is **SNES / XSharp**. Visits start at the admitted boss, including "
        "its entrance. First free means the first end-of-visit sample after an accepted "
        "request without action $36 or ownership by this boss. A dash indicates no "
        "such sample. It does not mean the player has already processed new controls.", "",
        "| Blocked visits | Accepted | Count sent | First decrease | First free | Held visits |",
        "|---:|---|---|---|---|---|",
    ]
    for data in result.values():
        a, b = data["native"], data["managed"]
        values = [pair(a, b, name) for name in ("accepted", "countAtAcceptance", "firstDecrease",
                                               "firstFree", "heldVisits")]
        lines.append(f"| {data['suppliedLockVisits']} | " + " | ".join(values) + " |")
    total = sum(r["rows"] for r in result.values())
    body = sum(r[:5] == s[:5] for k in CASES for r, s in zip(samples[k], observations[k]))
    count = sum(data["fields"]["count"] for data in result.values())
    held = sum(data["fields"]["held"] for data in result.values())
    lines.extend([
        "", f"Boss step, remaining offer and both coordinates agree on {body} of {total} "
        f"paired visits. The post-admission count differs on {count} visits and ownership "
        f"differs on {held} visits.", "",
        "## Original visit order", "",
        "Use stage 04 event 94, seed $1234, camera (7807,656) and the stage terrain. "
        "Reuse the first 209 entrance visits from test_x1_boss_victory. Join an active "
        "player at (7879,687) with ground contact. Press Right on 232 through 272, "
        "then release. With an empty queue on each visit, map the raw input, refresh "
        "previous integer positions and run $81:8136 up to $81:8167, then $80:D267 "
        "up to $80:D285. This includes the enemy walker before the final floor pass. "
        "The camera and queue reset are supplied. There is no video clock here.", "",
        "At t285 the actor lands at (7889 + 96/256, 671 + 255/256). $87:9732 calls "
        "$84:A008 with the remaining count. The player does not process the new action "
        "until t286. The initial script marker appears on t290. On t291 the player sets "
        "upward speed to 864. Motion starts at t292. The next floor result appears on "
        "t316 and is visible in +$5E at t317. Only step 6 at $81:92BE decrements +$85. "
        "The release on t347 clears action and step. Ordinary idle resumes at t348.", "",
        "A separate native control presses Jump only on t285. The landing actor still "
        "observes the prior floor bit. On t286 action $36 sees no floor, takes step 2, "
        "rebounds on t303 and starts step 6 on t307. It releases on t337. This input "
        "case and the two wall senders are tested in test_x1_player_stagger and are "
        "outside the managed comparison.", "",
        "## Controlled actor comparison", "",
        "The .NET 9 fixture uses the real Mammoth.OnThink, its FlameMammothControl, "
        "the actor terrain resolver and the player's encounter ownership API. It "
        "starts at the last airborne sample t284 in combat, jump step 6, 32 HP, "
        "X = 7890 + 192/256, Y = 668 + 130/256, horizontal speed −480 and upward "
        "speed −1357. The next call resolves the landing. The supporting tiles at "
        "Y=704 are right conveyor $38 from X=7808 through the tile at X=8064. "
        "The native tile reader also verifies empty cells at X=7808..8031, "
        "Y=624..703 above the sampled belt.", "",
        "The managed player is a stationary target at (7972,687) with the strict X1 "
        "profile and a supplied downward solid contact. Player motion, drawing, "
        "resource loading, prior actor admission and stage travel are outside the "
        "fixture. On nonzero controls the native $1F0C or managed InputLocked is "
        "set before t285 and cleared after the specified number of actor visits. "
        "Neither gate is inferred from normal stage play.", "",
        "In build 3f93d11e the accepted request calls BeginEncounterHold. On the very "
        "next Mammoth.OnThink the private stun decreases. On t315 ReleaseStun ends "
        "the hold even for the last accepted offer of one. The comparison isolates "
        "the countdown and ownership window. It does not equate XSharp's held flag "
        "with the individual launch and rebound substates.", "",
        "## Replay", "",
        "Both CSV files use the native.csv column order. X and Y are absolute boss "
        "positions in 1/256 pixels. Offer is the unclaimed boss counter. Count is "
        "the player timer or the actor's private stun. Held reports whether the "
        "native action is $36 or Player.IsEncounterHeldBy returns true. Input hashes "
        "and per-field differences are in comparison.json.", "",
        "Set XSHARP_TEST_ROM_X1 to the approved private image. The second command "
        "also requires .NET 9.", "",
        "~~~sh",
        "python -B tools/parity/native_mammoth_stun.py",
        "python -B tools/parity/native_mammoth_stun.py --compare-managed",
        "python -B -m unittest discover -s tools/parity -p 'test_x1_player_stagger.py'",
        "python -B -m unittest discover -s tools/parity -p 'test_native_mammoth_stun.py'",
        "~~~", "",
    ])
    docs = visits.pack(["X1"], FILES, CASES, observations, result, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([name, *r] for name in CASES for r in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
