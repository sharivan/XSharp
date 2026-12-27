"""First Sea Attacker hit on X1 USA versus an active XSharp damage request."""
from copy import deepcopy
import sys

import annotated_routines as asm
import native_sea_attacker_contact as previous
import native_visit_reports as visits
import test_x1_sea_attackers as sea


DEST = asm.ROOT / "docs/parity/native-sea-contact-timing"
FILES = (*previous.FILES, "XSharp/Engine/Partition.cs", "tools/parity/native_sea_contact_timing.py")
CS_NAME = "ResearchSeaContactTiming.cs"
FILTER = "FullyQualifiedName~ResearchSeaContactTiming"
VARIANTS = ("normal", "shift", "withdraw")
CASES = tuple(f"sea_order_{stop}_{variant}" for stop in sea.TARGETS for variant in VARIANTS)
COLUMNS = ("visit", "bodyX", "bodyY", "playerX256", "playerY", "overlap", "nominal", "hp", "bodyUpgradeHP")
MANAGED = ("visit", "xBefore", "xAfter", "yAfter", "before", "after", "events", "request", "candidate", "playerX256")
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ResearchSeaContactTiming
{
    const BindingFlags Local = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Type Host = typeof(CommonEnemyIntegrationTests);

    public sealed class Receiver : Player
    {
        public int Request { get; set; }
        protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
        {
            Assert.IsType<SeaAttacker>(attacker);
            Assert.Equal(0, Request);
            Request = damage.Floor();
            return false;
        }
    }

    [Theory]
    [InlineData(33, 1803, 168, 649, "normal")]
    [InlineData(33, 1803, 168, 649, "shift")]
    [InlineData(33, 1803, 168, 649, "withdraw")]
    [InlineData(34, 1805, 32, 648, "normal")]
    [InlineData(34, 1805, 32, 648, "shift")]
    [InlineData(34, 1805, 32, 648, "withdraw")]
    [InlineData(35, 1806, 152, 648, "normal")]
    [InlineData(35, 1806, 152, 648, "shift")]
    [InlineData(35, 1806, 152, 648, "withdraw")]
    public void ContactOrder(int last, int px, int fraction, int py, string variant)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        typeof(BaseEngine).GetField("playerProfile", Local)!.SetValue(engine, PlayerProfile.X1);
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        Host.GetMethod("PrepareEventSpawning", Local)!.Invoke(host, null);
        Host.GetMethod("Prepare", Local, null, [typeof(Type)], null)!.Invoke(host, [typeof(SeaAttacker)]);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", Local)!.GetValue(engine)!;
        actions[typeof(Receiver).AssemblyQualifiedName!] = actions[typeof(Player).AssemblyQualifiedName!];
        var partitionField = typeof(BaseEngine).GetField("partition", Local)!;
        int shift = variant == "shift" ? 1536 : 0;
        if (shift == 0)
            partitionField.SetValue(engine, Activator.CreateInstance(partitionField.FieldType,
                [new Box(0, 0, 2048, 1024), 4, 8]));
        var partition = partitionField.GetValue(engine)!;
        var query = partition.GetType().GetMethod("Query", [typeof(EntitySet<Entity>), typeof(Box), typeof(Entity), typeof(bool)])!;
        var candidates = new EntitySet<Entity>();
        Receiver player = engine.Entities.Create<Receiver>(new
        {
            Origin = new Vector(px - shift + fraction / 256.0, py),
            CheckTouchingEntities = true
        });
        typeof(Entity).GetProperty("Alive")!.SetValue(player, true);
        player.Health = 16;
        typeof(BaseEngine).GetField("player", Local)!.SetValue(engine, engine.Entities.GetReferenceTo<Player>(player));
        Assert.Same(player, engine.Player);
        typeof(Entity).GetMethod("UpdatePartition", Local)!.Invoke(player, [true]);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((px-shift, 665), false);
        Assert.Equal(px - shift - 128, engine.Camera.Left.Floor());
        Assert.Equal(537, engine.Camera.Top.Floor());
        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        clock.SetValue(engine, 55L);
        SeaAttacker body = engine.Entities.Create<SeaAttacker>(new
        {
            Origin = new Vector(1907-shift, 664), ExtendedRise = true,
            RiseBand = SeaAttackerRiseBand.Low, KillOnOffscreen = true
        });
        body.Spawn();
        Host.GetMethod("FinishSpawn", Local)!.Invoke(host, [body]);
        var before = typeof(Entity).GetMethod("PreThink", Local)!;
        var frame = typeof(Entity).GetMethod("DoFrame", Local)!;
        int state = 0;
        body.StartTouchEvent += (_, who) => { if (who == player) state |= 1; };
        body.TouchingEvent += (_, who) => { if (who == player) state |= 2; };
        body.EndTouchEvent += (_, who) => { if (who == player) state |= 4; };
        var rows = new List<int[]>();
        for (int t = 55; t <= 157; ++t)
        {
            clock.SetValue(engine, (long)t);
            state = player.Request = 0;
            before.Invoke(body, null);
            candidates.Clear();
            query.Invoke(partition, [candidates, body.TouchingBox, body, true]);
            int picked = candidates.Contains(player) ? 1 : 0;
            int px256 = (player.Origin.X.RawValue >> 8) + shift * 256;
            bool contact = body.IntersectsHitboxes(player);
            int x = body.Origin.X.Floor() + shift;
            frame.Invoke(body, null);
            Assert.True(body.Alive && body.CheckTouchingEntities && player.CheckTouchingEntities);
            rows.Add([t, x, body.Origin.X.Floor()+shift, body.Origin.Y.Floor(),
                contact ? 1 : 0, body.IntersectsHitboxes(player) ? 1 : 0, state, player.Request, picked, px256]);
            if (variant == "withdraw" && state == 1)
                player.Origin += new Vector(48, 0);
        }
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            $"sea_order_{last}_{variant}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def debit(p, armor):
    """Exercise the HP step independently with the actor and player at the first overlap."""
    q = deepcopy(p)
    if armor:
        q.put(0x1F99, 4)
    q.run(0x849D23)
    if ((q.pc, q.m, q.ix, q.d, q.db, q.a & 255) != (0x849D7D, 8, 8, sea.B, 0x86, 1)
            or tuple(q.byte(a) for a in (0xBAA, 0xBAB, 0xBD8, 0xC32, 0xC11)) != (14, 0, 1, 1, 64)
            or (0x849D43 in q.trace) != armor or 0x849D54 not in q.trace
            or not q.byte(0xBCF) & 0x80):
        raise ValueError("Unexpected debit, action or return")
    return q.byte(0xBCF) & 127


def capture(base, last):
    p = sea._begin(base)
    rows = []
    for t in range(1, 149):
        sea._right(p, t, last)
        if t < 55:
            continue
        hit = p.pc == 0x849D07
        _, _, _, _, _, _, x, y, _, _, px, py, _ = sea._sample(p, t, int(hit))
        if (p.byte(0xBCF), p.byte(0x1F99)) != (16, 0):
            raise ValueError("Unexpected initial HP or equipment")
        normal = armor = 16
        if hit:
            if ((p.d, p.db, p.m, p.ix, p.trace[-1]) != (sea.B, 0x86, 8, 16, 0x849B25)
                    or p.word(sea.B+32) != 0xCB29 or p.word(sea.P+32) != 0xA552):
                raise ValueError("Unexpected overlap or descriptor")
            normal, armor = debit(p, False), debit(p, True)
        rows.append([t, x >> 8, y >> 8, px, py >> 8, int(hit), p.byte(sea.B+38), normal, armor])
        if hit:
            return rows
    raise ValueError("Expected one contact")


def native():
    base = sea._base(asm.load_game("X1"))
    return {str(last): capture(base, last) for last in sea.TARGETS}


def first(rows, column, mask=0xFF):
    return next((r[0] for r in rows if r[column] & mask), None)


def analyze(samples, observations):
    if set(samples) != set(map(str, sea.TARGETS)) or set(observations) != set(CASES):
        raise ValueError("Expected all three launch paths and their controls")
    results = {}
    for last, (px, fraction, py, end) in sea.TARGETS.items():
        current = visits.require_visits(samples[str(last)], end-54, len(COLUMNS), first=55)
        if (any(row[5] for row in current[:-1]) or current[-1][5] != 1
                or any(row[3:5] != [px*256+fraction, py] for row in current)):
            raise ValueError("Unexpected player movement or contact time")
        primary, shifted, withdraw = [
            visits.require_visits(observations[f"sea_order_{last}_{kind}"], 103, len(MANAGED), first=55)
            for kind in VARIANTS]
        for run in (primary, shifted, withdraw):
            if any(row[6] not in (0, 1, 2, 4) or any(row[i] not in (0, 1) for i in (4, 5, 8))
                   or row[7] < 0 for row in run):
                raise ValueError("Invalid contact record")
        start = first(primary, 6, 1)
        hit = first(primary, 7)
        different = [cpu[0] for cpu, cs in zip(current, primary) if cpu[1:3] != cs[2:4] or cpu[3] != cs[9]]
        results[str(last)] = dict(cpuHit=end, gap=current[-1][1] - px, nominal=current[-1][6],
                                  hp=current[-1][7], armorHP=current[-1][8], positionChanges=different,
                                  after=first(primary, 5), candidate=first(primary, 8), before=first(primary, 4),
                                  start=start, touching=first(primary, 6, 2), request=hit,
                                  amount=None if hit is None else primary[hit-55][7],
                                  delay=None if hit is None else hit-end,
                                  sameWithShift=primary == shifted, withdrawalStart=first(withdraw, 6, 1),
                                  withdrawalEnd=first(withdraw, 6, 4), withdrawalRequest=first(withdraw, 7))
    return results


def documents(samples, measured, hashes=None):
    report = analyze(samples, measured)

    def shown(value):
        return "—" if value is None else str(value)

    lines = [
        "# X1 Sea Attacker, from the first overlap to the damage request",
        "",
        "The [direct box test](../native-sea-attacker-contact/README.md) asks whether the shapes "
        "overlap **after** each movement. Here the real managed entity pass also gathers "
        "candidates, checks contact, dispatches callbacks and moves the enemy. "
        "The two probes use the same starting visit and compare the low swimming body. "
        "All times are actor visits in a bounded trial at stage 01 marker 14.",
        "",
        "| Right through | Integer X gap | CPU contact | XSharp after movement | Candidate before movement "
        "| Exact test before movement | StartTouch | Touching | Damage request | Delay |",
        "| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |",
    ]
    for key, r in report.items():
        fields = ("gap", "cpuHit", "after", "candidate", "before", "start", "touching", "request", "delay")
        lines.append(f"| {key} | " + " | ".join(shown(r[k]) for k in fields) + " |")
    lines += [
        "",
        "## What the intervening visits do",
        "",
        "Start with the CPU setup in the [stage admission test](../../../tools/parity/test_x1_sea_attackers.py). "
        "Hold Right through the named visit and then release it. The player is stationary by visit 55 "
        "when the bodies start. Slot $0EA8 uses $86:CB29 after the transition at visit 84. "
        "The standing player at $0BA8 uses $86:A552. "
        "The [reader](../native-code/x1/x1-drop-motion.md) accepts equality at $84:9CAB. "
        "On the middle route the centers have integer X coordinates 1819 and 1805. "
        "The horizontal half-widths are 8 and 6.",
        "",
        "The managed test runs `PreThink` and `DoFrame` on the real "
        "[Sea Attacker](../../../XSharp.Enemies.X1/Enemies/Functional/SeaAttacker.cs). "
        "Before each frame it runs a separate [partition query](../../../XSharp/Engine/Partition.cs) "
        "with the same bounds, a fresh result set and no child exclusions. "
        "The isolated body has no children. [Sprite.GetTouchingBox](../../../XSharp/Engine/Entities/Sprite.cs) "
        "extends each side by one pixel. The exact test uses `IntersectsHitboxes`. "
        "The two event columns come from the entity itself. The damage column records the "
        "argument to the receiver before any armor calculation.",
        "",
        "| Middle route | X before | X after | Candidate | Exact before | Exact after | Event | Request |",
        "| ---: | ---: | ---: | ---: | ---: | ---: | --- | ---: |",
    ]
    for row in measured["sea_order_34_normal"]:
        t, x, moved, _, before, after, event, amount, candidate, _ = row
        if 145 <= t <= 149:
            label = {0: "—", 1: "StartTouch", 2: "Touching", 4: "EndTouch"}[event]
            lines.append(f"| {t} | {x} | {moved} | {candidate} | {before} | {after} | {label} | {amount} |")
    lines += [
        "",
        "In [Entity.OnFrame](../../../XSharp/Engine/Entities/Entity.cs) the existing "
        "contacts and new contacts are processed before `OnThink`. New contact raises "
        "`StartTouch`. On the next persistent contact, "
        "[Enemy.OnTouching](../../../XSharp/Engine/Entities/Enemies/Enemy.cs) calls "
        "`OnContactDamage` when this actor participates in the generic player pass. "
        "Retain both neighboring routes when checking a change to edge handling. "
        "They isolate the order of the callbacks even when the post-move test already agrees.",
        "",
        "## CPU damage and controls",
        "",
        "The route stops at $84:9D07 before the cartridge access. A separate "
        "[damage step](../native-code/x1/x1-service-849b03.md) starts at $84:9D23 "
        "(file $021D23) with the same WRAM and actor, M8/X16, D=$0EA8 and DBR=$86. "
        "No result from the cartridge access is assumed. `LDA $26` reads nominal damage. "
        "Positive damage increments $0BD8 and $0C32, then selects action $0E. "
        "Bit 2 of $1F99 shifts the debit and rounds up. The step subtracts from "
        "the low seven bits at $0BCF, sets the high bit and writes $40 to $0C11. "
        "It returns at $84:9D7D with M8/X8 and A low equal to 1.",
        "",
        "| Right through | CPU nominal | HP from 16 | HP with supplied Body | Managed amount "
        "| Changed positions | Same after translation | Withdrawal start | End | Request |",
        "| ---: | ---: | ---: | ---: | ---: | ---: | --- | ---: | ---: | ---: |",
    ]
    for key, r in report.items():
        lines.append(f"| {key} | {r['nominal']} | {r['hp']} | {r['armorHP']} | {shown(r['amount'])} "
                     f"| {len(r['positionChanges'])} | {'yes' if r['sameWithShift'] else 'no'} "
                     f"| {shown(r['withdrawalStart'])} | {shown(r['withdrawalEnd'])} "
                     f"| {shown(r['withdrawalRequest'])} |")
    lines += [
        "",
        "Position checks cover visits 55 through the first CPU overlap, using enemy integer X/Y "
        "and player X in 1/256 units. The managed player starts at the supplied resting position. "
        "The translated control subtracts 1536 from both X positions and the camera for the "
        "integration host's 1024-pixel partition. The normal control uses the original positions "
        "in a 2048-pixel partition. The withdrawal control moves the receiver 48 pixels right "
        "after `StartTouch`. A dash means the event did not occur through visit 157.",
        "",
        "The receiver records each request and declines it. Later requests are independent "
        "observations with no recoil or invulnerability. The supplied player, single actor, "
        "camera and isolated damage step cannot establish complete scene timing or resulting "
        "managed HP. This study adds no new ROM range.",
        "",
        "## Reproduction",
        "",
        "Use the pinned X1 USA image, Python 3.14 and .NET 9. In `managed.csv` the case key "
        "precedes `" + " ".join(MANAGED) + "`. Event values are 1 for start, 2 for ongoing, "
        "4 for end and 0 otherwise. `native.csv` records HP after the separate debit at the "
        "first contact. The controls reuse the same CPU route.",
        "",
        "```sh", "python -B tools/parity/native_sea_contact_timing.py --compare-managed --write",
        "python -B tools/parity/native_sea_contact_timing.py", "```",
    ]
    docs = visits.pack(("X1",), FILES, CASES, measured, report, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(("rightThrough", *COLUMNS),
                                      ([name, *r] for name, group in samples.items() for r in group))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
