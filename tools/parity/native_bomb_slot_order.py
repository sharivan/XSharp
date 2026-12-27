"""Compare simultaneous projectile retirement and launch from separately admitted Bomb Been carriers."""
import sys

import annotated_routines as asm
import native_bomb_salvo as single
import native_visit_reports as visits
import test_x1_bomb_slot_order as order


DEST = asm.ROOT / "docs/parity/native-bomb-slot-order"
FILES = (*single.FILES, "tools/parity/test_x1_bomb_slot_order.py", "tools/parity/native_bomb_slot_order.py")
CS_NAME = "BombSlotOrderResearch.cs"
FILTER = "FullyQualifiedName~ResearchBombSlotOrder"
SCENES = {f"order_{first}_{claim}_{mode}": (first, claim, mode) for first, claim, mode in order.CASES}
EARLY = {"order_57_69_early": "order_57_69_legs", "order_64_46_early": "order_64_46_target"}
CASES = (*SCENES, *EARLY)
COLUMNS = order.COLUMNS


FIXTURE = r"""using System.Reflection;
using System.Text.Json;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.BombBeen;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class BombSlotOrderResearch
{
    const BindingFlags Local = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Type Host = typeof(CommonEnemyIntegrationTests);
    static T Field<T>(string name) =>
        (T)typeof(BaseEngine).GetField(name, Local)!.GetValue(BaseEngine.Engine)!;

    [Theory]
    [InlineData(57, 68, "legs")]
    [InlineData(57, 69, "legs")]
    [InlineData(57, 70, "legs")]
    [InlineData(57, 69, "stock")]
    [InlineData(57, 69, "early")]
    [InlineData(64, 45, "target")]
    [InlineData(64, 46, "target")]
    [InlineData(64, 47, "target")]
    [InlineData(64, 46, "early")]
    public void ResearchBombSlotOrder(int initial, int claim, string mode)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        typeof(BaseEngine).GetField("playerProfile", Local)!.SetValue(engine, PlayerProfile.X1);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        var world = (World)Activator.CreateInstance(typeof(World), Local, null, [4, 32], null)!;
        typeof(BaseEngine).GetProperty("World")!.SetValue(engine, world);
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        Host.GetMethod("PrepareEventSpawning", Local)!.Invoke(host, null);
        Host.GetMethod("PrepareEnemyExplosion", Local)!.Invoke(host, null);
        var player = (Player)Host.GetMethod("Target", Local)!.Invoke(host, null)!;
        engine.UseOriginalObjectSlots = true;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        engine.Camera.NoConstraints = true;
        bool road = initial == 57;
        bool legs = mode != "stock";
        bool early = mode == "early";
        int first = initial, second = road ? 60 : 67, third = 60;
        int vacancy = road ? 185 : 162;
        int horizon = road ? 206 : 181;
        var bodies = new Dictionary<int, BombBeen>();
        var shots = new Dictionary<(int,int), BombBeenBomb>();
        // Target inputs, independently compared with the integer positions
        // produced by the ROM. Managed player physics is outside this fixture.
        int PlayerX(int t)
        {
            if (!road)
            {
                int moved = System.Math.Clamp(t - claim + 44, 0, 44);
                int back = System.Math.Max(0, t - claim - 2);
                return 4384 + System.Math.Max(0, moved*376/256 - back*376/256);
            }
            int elapsed = System.Math.Min(t, claim) - (claim == 70 ? 1 : 0);
            int pixels = System.Math.Clamp(elapsed - 1, 0, 4);
            int running = System.Math.Max(0, elapsed - 6);
            int returning = System.Math.Max(0, t - claim);
            int shift = System.Math.Min(1, returning) * 376
                + System.Math.Clamp(returning - 1, 0, 26) * (legs ? 885 : 376);
            return 4064 + ((claim == 68 ? 240 : 0) + pixels*256 + running*376 - shift)/256;
        }
        void SetCamera(int center)
        {
            engine.Camera.SetOrigin(center, 384, false);
            Assert.Equal(center - 128, engine.Camera.Left.Floor());
            Assert.Equal(256, engine.Camera.Top.Floor());
            Assert.Equal(256, engine.Camera.Width.Floor());
            Assert.Equal(224, engine.Camera.Height.Floor());
            Assert.Equal(544, engine.Camera.LiveBoundingBox.Bottom.Floor());
        }
        SetCamera(PlayerX(0));
        // Collision classes only. The ROM test checks the same stationary
        // terrain windows on the independent stage-zero foreground.
        int Material(int x, int y)
        {
            if (road)
            {
                bool solid = x == 3984 && y >= 368 && y <= 400 ||
                    (x == 4064 || x == 4080) && y >= 368 && y <= 496 ||
                    x >= 4096 && y >= 368 && y <= 400;
                if (!solid) return 0;
                return y == 368 ? (x >= 4096 ? 0x35 : 0x34) : 0x3B;
            }
            if (x == 4384 || x == 4400 || x == 4480 || y < 336 || y > (x < 4448 ? 368 : 496))
                return 0;
            return y == 336 && x != 4432 ? (x == 4352 ? 0x35 : 0x34) : 0x3B;
        }
        for (int x = road ? 3984 : 4352; x <= (road ? 4176 : 4480); x += 16)
            for (int y = 256; y <= 560; y += 16)
                if (Material(x, y) != 0)
                    world.ForegroundLayout.AddMap((x, y), (CollisionData)Material(x, y));
        void Fake(Type type, string sheet, string animation, int count) =>
            Host.GetMethod("PrepareFacingSprite", Local)!.MakeGenericMethod(type)
                .Invoke(host, [sheet, animation, count]);
        Fake(typeof(BombBeenBomb), "EmptyBomb", "Guard", 1);
        Fake(typeof(BombBeen), "BombBeen", "Flying", 3);
        var sheet = Field<List<SpriteSheet>>("spriteSheets").Last();
        foreach (var (name, count) in new[] { ("DroppingBombs", 21), ("PostDroppingBombs", 9),
                                              ("BombDropped", 1), ("BombPlanted", 32),
                                              ("BombIdle", 1), ("BombAboutToExplode", 34) })
        {
            var sequence = sheet.AddFrameSquence(name);
            for (int i = 0; i < count; i++)
                sequence.AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        }
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8).Pool;
        void AddBody(int marker, int x, int y)
        {
            BombBeen bee = engine.Entities.Create<BombBeen>();
            bee.SpawnOnCameraColumn = true;
            bee.Spawn();
            Host.GetMethod("FinishSpawn", Local)!.Invoke(host, [bee]);
            bee.Origin = (x, y);
            bee.Direction = x < player.Origin.X ? Direction.RIGHT : Direction.LEFT;
            bodies.Add(marker, bee);
        }
        var rows = new List<int[]>();
        for (int t = 0; t <= horizon; t++)
        {
            int px = PlayerX(t), py = road ? (t == 0 ? 352 : 351) : 272;
            player.Origin = (px, py);
            if (t == 0)
                AddBody(first, road ? 4192 : 4528, road ? 286 : 272);
            if (t == claim + 1)
                AddBody(second, road ? 4288 : 4589, 304);
            if (!road && t == claim + 4)
                AddBody(third, 4288, 304);
            foreach (var projectile in shots.Values)
                if (projectile.Spawning)
                    Host.GetMethod("FinishSpawn", Local)!.Invoke(host, [projectile]);
            void Step(Entity actor, string name)
            {
                typeof(Entity).GetMethod(name, Local)!.Invoke(actor, null);
            }
            if (early && t == vacancy)
            {
                var outgoing = shots[(first, road ? 1 : 0)];
                Assert.True(outgoing.Alive && !outgoing.MarkedToRemove);
                Assert.True(pool.TryGetOwnedSlot(outgoing.Index, out _));
                foreach (var step in new[] { "PreThink", "DoFrame", "PostThink" })
                    Step(outgoing, step);
                Assert.True(outgoing.MarkedToRemove);
                Assert.False(pool.TryGetOwnedSlot(outgoing.Index, out _));
            }
            var actors = bodies.Values.Cast<Entity>().Concat(shots.Values)
                .Where(actor => actor.Alive && !actor.MarkedToRemove).ToArray();
            foreach (var method in new[] { "PreThink", "DoFrame", "PostThink" })
            {
                foreach (var actor in actors)
                {
                    if (!actor.Alive || actor.MarkedToRemove)
                        continue;
                    Step(actor, method);
                    if (method != "DoFrame" || actor is not BombBeen)
                        continue;
                    int source = bodies.Single(kvp => ReferenceEquals(kvp.Value, actor)).Key;
                    foreach (var projectile in engine.Entities.OfType<BombBeenBomb>())
                        if (!shots.Values.Any(old => ReferenceEquals(old, projectile)))
                        {
                            Assert.True(projectile.Spawning);
                            int ordinal = shots.Keys.Count(key => key.Item1 == source);
                            shots.Add((source, ordinal), projectile);
                        }
                }
                if (method == "DoFrame")
                    foreach (var projectile in shots.Values)
                        if (projectile.Alive && projectile.MarkedToRemove)
                            Host.GetMethod("FinishRemoval", Local)!.Invoke(host, [projectile]);
            }
            // The native camera updates after the carrier pass.
            SetCamera(px);
            void Sample(int marker, int ordinal)
            {
                Sprite entity = ordinal < 0 ? bodies.GetValueOrDefault(marker)
                    : shots.GetValueOrDefault((marker, ordinal));
                int address = 0, phase = -1, x = 0, y = 0, vx = 0, vy = 0;
                if (entity != null && (entity.Alive || entity.Spawning) && !entity.MarkedToRemove)
                {
                    if (entity is BombBeenBomb shot)
                    {
                        Assert.True(pool.TryGetOwnedSlot(shot.Index, out var slot));
                        address = slot.Address;
                        phase = shot.OriginalPhase;
                    }
                    else phase = ((BombBeen)entity).OriginalPhase;
                    x = entity.Origin.X.RawValue >> 8;
                    y = entity.Origin.Y.RawValue >> 8;
                    vx = entity.Velocity.X.RawValue >> 8;
                    vy = entity.Velocity.Y.RawValue >> 8;
                }
                rows.Add([t, marker, ordinal, address, phase, x, y, vx, vy, px, py, engine.Camera.Left.Floor()]);
            }
            Sample(first, -1);
            Sample(second, -1);
            if (!road) Sample(third, -1);
            Sample(first, 0);
            Sample(first, 1);
            Sample(second, 0);
            if (road) Sample(first, 2);
            else Sample(third, 0);
        }
        Assert.Equal(4, shots.Count);
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            $"order_{initial}_{claim}_{mode}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    image = asm.load_game("X1")
    runs = {key: order.slot_order_trace(image, *scene)[0] for key, scene in SCENES.items()}
    for early, source in EARLY.items():
        runs[early] = runs[source]
    return runs


def _check(key, rows):
    first = SCENES[EARLY.get(key, key)][0]
    roles = order.roles(first)
    horizon = 207 if first == 57 else 182
    if len(rows) != horizon * len(roles):
        raise ValueError("Incomplete carrier or projectile timeline")
    count = len(roles)
    for t in range(horizon):
        group = rows[t*count:(t+1)*count]
        held = set()
        for (source, ordinal), row in zip(roles, group):
            if (len(row) != len(COLUMNS) or any(type(n) is not int for n in row) or
                    row[:3] != [t, source, ordinal]):
                raise ValueError("Bad sample order or content")
            _, _, _, slot, phase, x, y, vx, vy, px, py, left = row
            if left != px - 128 or row[-3:] != group[0][-3:]:
                raise ValueError("Samples disagree about camera or target")
            if phase == -1:
                if any((slot, x, y, vx, vy)):
                    raise ValueError("Invalid inactive sample")
            elif ordinal < 0:
                if slot or phase not in (2, 4, 6, 8, 10):
                    raise ValueError("Invalid carrier sample")
            elif phase not in (0, 2, 4, 6, 8) or slot not in (0x1428, 0x1468, 0x14A8, 0x14E8):
                raise ValueError("Invalid child sample")
            elif slot in held:
                raise ValueError("Duplicate projectile reservation")
            else:
                held.add(slot)


def _events(rows, first):
    second = 60 if first == 57 else 67
    following = [57, 2] if first == 57 else [60, 0]
    selected = [row for row in rows if row[1:3] == [second, 0]]
    first_request = next((r for r in selected if r[4] == 0), None)
    next_request = next((r for r in rows if r[1:3] == following and r[4] == 0), None)
    if first_request is None or next_request is None:
        raise ValueError("Missing selected carrier request")
    return dict(request=first_request, following=next_request, floor=next((r for r in selected if r[4] == 4), []))


def analyze(samples, observations):
    if set(samples) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Unexpected slot-order scenarios")
    result = {}
    for key in CASES:
        baseline, measured = samples[key], observations[key]
        _check(key, baseline)
        _check(key, measured)
        first = SCENES[EARLY.get(key, key)][0]
        changes = [(a, b) for a, b in zip(baseline, measured) if a != b]
        result[key] = dict(
            native=_events(baseline, first), managed=_events(measured, first),
            rows=len(baseline), differences=len(changes),
            firstAge=changes[0][0][0] if changes else None,
            lastAge=changes[-1][0][0] if changes else None,
            affected=[list(pair) for pair in sorted({tuple(a[1:3]) for a, b in changes})],
            fields={name: sum(a[i] != b[i] for a, b in changes) for i, name in enumerate(COLUMNS[3:], 3)})
    return result


def documents(samples, observations, hashes=None):
    result = analyze(samples, observations)
    lines = [
        "# X1 Bomb Been slot order across camera admissions", "",
        "The stage $00 foreground and the fixed vertical limits of checkpoint 1 at $86:A80F are used "
        "throughout. The selected starting column is already in view at age 0. All later claims use "
        "the original scanner after the controller pass. Marker numbers and visit counts are decimal. "
        "A claim is the creation of a pending record. Its first controller step comes one visit later.", "",
        "## Observed reservations", "",
        "The first pair of addresses belongs to the first bomb of the newly admitted carrier. "
        "The following pair belongs to the next projectile requested by any of the selected carriers. "
        "Each trial name gives the initial marker, the second carrier's claim age and the control.", "",
        "| Trial | Request age | ROM | XSharp | Next age | ROM | XSharp | Changed rows / total |",
        "|---|---:|---:|---:|---:|---:|---:|---:|",
    ]
    for name, data in result.items():
        nr, mr = (data[k]["request"] for k in ("native", "managed"))
        nf, mf = (data[k]["following"] for k in ("native", "managed"))
        lines.append(f"| {name} | {nr[0]} | ${nr[3]:04X} | ${mr[3]:04X} | "
                     f"{nf[0]} | ${nf[3]:04X} | ${mf[3]:04X} | "
                     f"{data['differences']} / {data['rows']} |")
    lines += [
        "", "The two central timings also test whether the inherited fractions persist to the "
        "first floor contact of the new carrier's projectile.", "",
        "| Trial | ROM age | ROM X | ROM Y | XSharp age | XSharp X | XSharp Y |",
        "|---|---:|---:|---:|---:|---:|---:|",
    ]

    def center(row):
        return f"{row[0]} | {row[5]/256:g} | {row[6]/256:g}" if row else "— | — | —"

    for name in EARLY.values():
        before, after = (center(result[name][k]["floor"]) for k in ("native", "managed"))
        lines.append(f"| {name} | {before} | {after} |")
    lines += [
        "", "## Two carriers with player action updates", "",
        "The marker at $85:84A0 (57) starts at (4192,286). The player starts idle at (4064,352) with "
        "ground contact. Hold Right for 69 visits, Left for one, then Left with Dash for 26 and "
        "release. The camera advances from (3936,256) to (4032,256), crossing the $85:84B7 column "
        "(60) on visit 69 with player X=4160.53125. Its controller runs on 70. The earlier claim "
        "starts X with fraction 240/256. The later claim inserts one neutral visit before Right.", "",
        "The native movement trial runs $80:E559, the $81:813C contact sample, $81:8258 action "
        "dispatch, $81:818F facing publication and $81:9D5D terrain resolution. The initial values "
        "are supplied once. No subsequent position, action, timer or velocity is forced. The surrounding "
        "player wrapper, a secondary contact input and secondary background updates are isolated. "
        "This is a bounded controller experiment. It establishes no route from reset.", "",
        "The stock trial has $1F99=0. The player stops at X=4120.875, to the right of the first "
        "carrier. Its first two bombs plant on the road. The legs trials deliberately grant $1F99=$08 "
        "in the intro. This is a synthetic equipment state. The leftward dash beginning at 71 in "
        "the claim-69 case puts the player at X=4069.1796875 on 114. The carrier aims left. The "
        "second projectile falls below the road and leaves $1468 on 185. The next reservation consumes "
        "the same record with fractions (128,192) and velocity (−384,2880). The third bomb of marker "
        "57 requests a slot on 187.", "",
        "## Three carriers with supplied target coordinates", "",
        "The second setup starts marker 64 ($85:84D6) at (4528,272). Target X starts at 4384, "
        "moves 44 visits at 376/256 pixels per visit, holds two and retraces the displacement. "
        "Y stays at 272. These target coordinates are artificial. Walking and jumping controls on "
        "the original foreground reach an unmodelled device boundary at $81:8526 on visits 7 and "
        "23 respectively. Both controls stop there.", "",
        "With the middle timing the native camera reaches (4320,256) on 46. Marker 67 at $85:84ED "
        "runs on 47. Reversal claims marker 60 on the left on 49 and its first update is 50. The "
        "first projectile of 64 drops through the gap X=4384..4415. Its removal and the first "
        "request of 67 coincide on 162, recycling $1428 with fractions (0,64). Marker 60 requests "
        "its first projectile on 165. Moving the claim by one visit tests each side of the boundary.", "",
        "## Controller ordering and limits", "",
        "The ROM test traces each cleanup store at $82:83A5 and every successful request at $82:A043 "
        "with the current direct page, shot ordinal and actual slot address. $80:D257 runs projectiles "
        "before $80:D271 visits the carriers. $80:D28A then updates the camera and $80:9A9D scans "
        "newly exposed columns after the scheduler returns.", "",
        "The .NET 9 fixture uses the real BombBeen and BombBeenBomb controllers with original object "
        "slots. It supplies the integer player positions and marker dispatch times, checking the "
        "coordinates against native rows. It uses stationary collision classes checked on the "
        "original foreground and inert animation sequences. In the ordinary controller order "
        "DoFrame can request the next slot before the old owner retires in PostThink. The early "
        "trials advance only that outgoing bomb before the reservation on the same visit. They verify "
        "its own death event frees the slot. No manual reassignment is made.", "",
        "The affected cases test one actor ordering under explicit constraints. They do not measure "
        "managed player input, managed marker admission, a complete game loop, rendering or other "
        "titles. The stock trial is the equipment control for the particular buttons above. "
        "Live reachability of a conflicting request under ordinary intro conditions remains open.", "",
        "Both CSV files use the column order in `native.csv`. The historical `managed.csv` omits "
        "the header. A marker with ordinal −1 identifies a body after its first dispatch. Child "
        "ordinals start at zero. Phase −1 means absent, and phase 0 means a reserved child awaiting "
        "initialization. Body addresses are outside the comparison and stored as zero. Addresses and "
        "phases are decimal. X, Y, VX and VY use 1/256 pixel with right and down positive. Target "
        "and camera coordinates use integer pixels. `comparison.json` keeps the input hashes and "
        "selected request and first-floor samples.", "",
        "Set `XSHARP_TEST_ROM_X1` to the approved image for a native replay. The fresh managed "
        "comparison also requires .NET 9.", "",
        "```sh",
        "python -B tools/parity/native_bomb_slot_order.py",
        "python -B tools/parity/native_bomb_slot_order.py --compare-managed",
        "python -B -m unittest discover -s tools/parity -p test_native_bomb_slot_order.py",
        "```", "",
    ]
    docs = visits.pack(["X1"], FILES, CASES, observations, result, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(["case", *COLUMNS],
                                      ([name, *r] for name in CASES for r in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
