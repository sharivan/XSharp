"""Compare X1 fade smoke, scatter allocation and RNG consumption on each effect visit."""
import sys

import annotated_routines as asm
import native_visit_reports as visits


DEST = asm.ROOT / "docs/parity/native-boss-scatter"
FILES = ("XSharp/Engine/Entities/Enemies/Bosses/Boss.cs", "XSharp/Engine/Entities/Player.cs",
         "XSharp/Engine/Entities/Effects/X1BossSmoke.cs", "XSharp/Engine/Entities/Effects/ExplosionEffect.cs",
         "XSharp/Engine/RNG.cs", "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/X1SmallEffectSlots.cs",
         "XSharp/Engine/Entities/SnesObjectPoolController.cs", "XSharp.Tests/CommonEnemyIntegrationTests.cs",
         "XSharp.Tests/X1ExplosionSlotTests.cs", "tools/parity/test_x1_bank84_suffixes.py",
         "tools/parity/native_boss_scatter.py")
SCENARIOS = [(phase, free) for phase in range(4) for free in range(3)]
CASES = [f"closing-{phase}-{free}" for phase, free in SCENARIOS]
COLUMNS = "tick clock draws seed smokeSlot smokeX smokeY scatterSlot scatterX scatterY".split()
FILTER = "FullyQualifiedName~ResearchBossVisits"
CS_NAME = "BossResearch.cs"
FIXTURE = r"""
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class ClosingBoss : Boss { }

    [Theory]
    [InlineData(0,0)]
    [InlineData(0,1)]
    [InlineData(0,2)]
    [InlineData(1,0)]
    [InlineData(1,1)]
    [InlineData(1,2)]
    [InlineData(2,0)]
    [InlineData(2,1)]
    [InlineData(2,2)]
    [InlineData(3,0)]
    [InlineData(3,1)]
    [InlineData(3,2)]
    public void ResearchBossVisits(int phase, int free)
    {
        PrepareExplosionSlotFixture();
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Expand").AddFrame(0, 0, 14, 14, 5);
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["TombotDust"] = sheets.Count;
        sheets.Add(sheet);
        var kind = typeof(X1BossSmoke);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[kind.AssemblyQualifiedName!] = new(kind) { Called = true };
        engine.UseOriginalObjectSlots = true;
        Assert.Equal(OriginalGame.X1, engine.CurrentGame);
        var player = Target();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1928, 32, 31).Pool;
        for (int i = free; i < 31; ++i)
            Assert.True(pool.TryAllocateAt(5000 + i, i, out _));
        var boss = new ClosingBoss { Origin = (150,70), Direction = Direction.LEFT };
        var counter = typeof(Boss).GetProperty(nameof(Boss.ExplodingFrameCounter))!;
        var visit = typeof(Boss).GetMethod("AdvanceX1Explosions", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var rows = new List<int[]>();
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        for (int t = 131; t <= 314; ++t)
        {
            Assert.Equal(free, pool.FreeCount);
            player.AlignX1LogicClock(unchecked((byte)(t+phase)));
            counter.SetValue(boss, t);
            engine.RNG.UpdateSeed(0x1234);
            draws = 0;
            visit.Invoke(boss, null);
            var smoke = engine.Entities.OfType<X1BossSmoke>().SingleOrDefault(a => a.Spawning && !a.MarkedToRemove);
            var burst = engine.Entities.OfType<ExplosionEffect>().SingleOrDefault(a => a.Spawning && !a.MarkedToRemove);
            rows.Add([t, player.X1LogicCounter, draws, engine.RNG.Value,
                      smoke == null ? -1 : smoke.NativeSlot, smoke == null ? 0 : (int)smoke.Origin.X,
                      smoke == null ? 0 : (int)smoke.Origin.Y,
                      burst == null ? -1 : ((IX1SmallPoolEffect)burst).NativeSlot,
                      burst == null ? 0 : (int)burst.Origin.X, burst == null ? 0 : (int)burst.Origin.Y]);
            smoke?.Kill();
            burst?.Kill();
        }
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(root, $"closing-{phase}-{free}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def native():
    from test_x1_bank84_suffixes import ACTOR, defeat_owner, defeat_dispatch, defeat_effect

    image = asm.load_game("X1")
    rows = {}
    for phase in range(4):
        for free in range(3):
            result = []
            for tick in range(131, 315):
                if 193 <= tick <= 282:
                    p = defeat_owner(image)
                    p.put(ACTOR+3, 18)
                    p.put(0x7FE000, 283-tick)
                    p.put(0x7FE001, 31)
                    for i in range(free):
                        p.put(0x1928+32*i, 0)
                    defeat_dispatch(p, tick + phase)
                else:
                    p = defeat_effect(image, tick, phase, free)
                if p.pc not in (0x84AA84, 0x84A46D, 0x84A96A):
                    raise ValueError(f"Unexpected native boundary at {tick}, {p.pc:06X}")
                smoke = int(p.byte(0x1928) == 1 and p.byte(0x1932) == 9)
                pending = p.pc == 0x84A46D
                burst = (p.x-0x1928)//32 if pending else -1
                if pending and (burst not in range(free) or p.byte(p.x)):
                    raise ValueError("Expected to stop at the selected, still vacant slot")
                result.append([tick, p.byte(0xB9C), p.trace.count(0x849086), p.word(0x0BA6),
                               smoke-1, p.word(0x192D) if smoke else 0, p.word(0x1930) if smoke else 0,
                               burst, p.word(0) if pending else 0, p.word(2) if pending else 0,
                               p.trace.count(0x84AA85), p.trace.count(0x84AA63), p.pc])
            rows[f"closing-{phase}-{free}"] = result
    return rows


def analyze(samples, observations):
    if any(set(group) != set(CASES) for group in (samples, observations)):
        raise ValueError("Expected four clock phases and three capacities")
    summary = []
    differences = []
    for key, (phase, free) in zip(CASES, SCENARIOS, strict=True):
        cpu = visits.require_visits(samples[key], 184, 13, 131)
        managed = visits.require_visits(observations[key], 184, 10, 131)
        ticks = []
        for a, b in zip(cpu, managed, strict=True):
            tick = a[0]
            if a[1] != (tick + phase) & 255 or b[1] != a[1]:
                raise ValueError(f"Unexpected clock at {key} tick {tick}")
            for row in (a, b):
                slots = [row[i] for i in (4, 7) if row[i] != -1]
                if (len(slots) != len(set(slots)) or any(i not in range(free) for i in slots)
                        or not 0 <= row[3] < 65536 or row[2] < 0):
                    raise ValueError(f"Invalid RNG or pool sample at {key} tick {tick}")
            if a[:10] != b:
                ticks.append(tick)
                differences.append([phase, free, tick, a[1], *a[2:10], *b[2:]])
        summary.append(dict(phase=phase, free=free, nativeSmoke=sum(r[4] >= 0 for r in cpu),
                            managedSmoke=sum(r[4] >= 0 for r in managed),
                            nativeDraws=sum(r[2] for r in cpu), managedDraws=sum(r[2] for r in managed),
                            ticks=ticks))
    return summary, differences


def documents(samples, observations, hashes=None):
    scenarios, differences = analyze(samples, observations)
    total = sum(map(len, samples.values()))
    report = dict(compared=total, differences=len(differences), scenarios=scenarios)
    md = f"""# X1 boss defeat effect decisions

The [defeat dispatch](../native-code/x1/x1-shared-84a76d.md) and
`Boss.AdvanceX1Explosions` disagree on **{len(differences)} of {total}**
independent visits. The [differing visits](differences.csv) give the draw
count, final seed, slots and positions. Slot −1 denotes absence. The
[managed samples](managed.csv) use the scenario name followed by
`{' '.join(COLUMNS)}`. The [CPU trace](native.csv) adds invocation
counts at `$84:AA85` and `$84:AA63` and the stopping PC.

| Phase | Free | Smoke CPU / C# | Draws CPU / C# | Differences | First | Last |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
"""
    for row in scenarios:
        t = row["ticks"]
        md += (f"| {row['phase']} | {row['free']} | {row['nativeSmoke']} / {row['managedSmoke']} "
               f"| {row['nativeDraws']} / {row['managedDraws']} | {len(t)} "
               f"| {t[0] if t else '—'} | {t[-1] if t else '—'} |\n")
    md += """
## Reproduction and limits

Use the pinned X1 image. Count from the first effect dispatch after the
initial hold. The observation window runs from 131 through 314 inclusive.
Each row supplies its own D=`$0E68`, DBR=`$86`, origin (150,70), seed
`$1234` and WRAM clock `$0B9C` equal to (tick + phase) modulo 256.
The player is at zero HP in the CPU fixture. The low slots at `$1928`
are the only free records among 31, with stride `$20`. Restore that
capacity and seed before every trial. The managed fixture aligns the
player clock, calls the private decision method and removes spawned
effects. The managed sprite sheet is synthetic.

At `$84:A66D` supply substep 16 through 192. Odd visits still call the
smoke test while the countdown alternates. When the low two clock bits
are zero, an available smoke slot costs two draws before the three
scatter draws. Substep 18 starts with the 90-visit hold at 193, then
31 changes at 283–313. The final change still tests scatter. A full
pool prevents a smoke draw but leaves the three scatter draws intact.
Substep 20 at 314 supplies the negative control. For a successful
scatter allocation, the native run stops at `$84:A46D` with a vacant
slot selected, before the bus-dependent continuation. Coordinates
refer to the requested effect. The probe says nothing about its first
rendered frame or how long it remains allocated.

Run `python -B tools/parity/native_boss_scatter.py` to regenerate the
comparison from the recorded C# samples. Add `--compare-managed` to
test the current checkout with .NET 9. The totals sum independent
trials. A full encounter would carry the seed and all active slots.
"""
    output = visits.pack(["X1"], FILES, CASES, observations, report, md, hashes)
    output["native.csv"] = visits.table(
        ["case", *COLUMNS, "smokeChecks", "scatterChecks", "stopPC"],
        ([key, *r[:-1], f"{r[-1]:06X}"] for key in CASES for r in samples[key]))
    cols = [side+col[0].upper()+col[1:] for side in ("cpu", "managed") for col in COLUMNS[2:]]
    output["differences.csv"] = visits.table(["phase", "free", "tick", "clock", *cols], differences)
    return output


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
