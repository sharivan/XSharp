"""Compare X2 selector $12 countdown visits with the managed PaletteAnimation entity."""
import sys

import annotated_routines as asm
import native_visit_reports as visits
import native_x2_palette_requests as cpu


DEST = asm.ROOT / "docs/parity/native-sunset-clock"
CS_NAME = "ResearchSunsetClock.cs"
FILTER = "FullyQualifiedName~ResearchSunsetClock"
CASES = ("sunset_start0", "sunset_start4", "sunset_hp", "sunset_hold")
FILES = (
    "tools/parity/native_sunset_clock.py", "tools/parity/native_x2_palette_requests.py",
    "tools/parity/native_placements.py", "tools/parity/native_probe.py",
    "docs/parity/native-x2-palette-requests/x2.json",
    "XSharp/Engine/Entities/Logical/PaletteAnimation.cs", "XSharpShared/Engine/Levels/PaletteAnimationData.cs",
    "XSharp/Engine/BaseEngine.cs", "XSharp/Engine/IO/IRomLevelRuntime.cs",
    "XSharp/Engine/Entities/Entity.cs", "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/NativeEventActivationTests.cs", "XSharp.Tests/PaletteAnimationEntityTests.cs",
)
FIXTURE = r"""
using Moq;
using XSharp.Engine.IO;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class ResearchSunsetClock
{
    const BindingFlags Local = BindingFlags.NonPublic | BindingFlags.Instance;
    static readonly Type Host = typeof(CommonEnemyIntegrationTests);

    [Theory]
    [InlineData("start0", 0, false, false)]
    [InlineData("start4", 4, false, false)]
    [InlineData("hp", 0, true, false)]
    [InlineData("hold", 0, true, true)]
    public void VisitOrder(string id, int start, bool hpGate, bool withhold)
    {
        using var host = new CommonEnemyIntegrationTests();
        var engine = BaseEngine.Engine;
        typeof(BaseEngine).GetField("playerProfile", Local)!.SetValue(engine, PlayerProfile.X2);
        var runtime = new Mock<IRomLevelRuntime>();
        runtime.SetupGet(r => r.Type).Returns((byte)OriginalGame.X2);
        runtime.SetupGet(r => r.Level).Returns((ushort)8);
        typeof(BaseEngine).GetField("mmx", Local)!.SetValue(engine, runtime.Object);
        Assert.Equal(OriginalGame.X2,engine.CurrentGame);
        Host.GetMethod("PrepareEventSpawning", Local)!.Invoke(host, null);
        var actions = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", Local)!.GetValue(engine)!;
        actions[typeof(PaletteAnimation).AssemblyQualifiedName!] = actions[typeof(Player).AssemblyQualifiedName!];
        var player = (Player)Host.GetMethod("Target", Local)!.Invoke(host, null)!;
        player.Origin = (128, 656);
        PaletteAnimation actor = engine.Entities.Create<PaletteAnimation>(new
        {
            Program = "animations/gator-sunset.json", InitialDelay = 4800, StartFrame = start,
            UseControllerSlot = true, SpawnOnNear = true, SpawnOnCameraColumn = true,
            Respawnable = false, KillOnOffscreen = false
        });
        var data = new PaletteAnimationData
        {
            FirstColor = 80, LoopFrame = -1,
            Frames = Enumerable.Range(0,11).Select(_ => new PaletteAnimationFrame
                { Duration = 1201, Colors = new ushort[32] }).ToArray()
        };
        typeof(PaletteAnimation).GetMethod("Prepare",Local)!.Invoke(actor,[data]);
        actor.Spawn();
        Host.GetMethod("FinishSpawn", Local)!.Invoke(host, [actor]);
        Assert.True(actor.Alive && actor.Enabled && actor.RequireLivingPlayer);
        var step = Host.GetMethod("TickPalette",Local)!;
        var rows = new List<int[]>();
        for (int t = 0; t <= 18020; ++t)
        {
            bool zero = hpGate && t is 4801 or 4804;
            bool skip = withhold && t is 4800 or 4803;
            player.Health = zero ? 0 : 16;
            int frame = actor.AnimationFrame;
            int remaining = actor.Remaining;
            if (t != 0 && !skip)
                step.Invoke(host, [actor]);
            Assert.True(actor.Alive && !actor.MarkedToRemove);
            bool started = actor.Remaining > 0 && (remaining <= 0 || frame != actor.AnimationFrame);
            if (started || t == 0 || t is >=4798 and <=4806 || t is 13208 or 13209 or 18020
                || t is >=18011 and <=18017)
                rows.Add([t, actor.AnimationFrame, actor.Remaining, started ? 1 : 0, zero ? 1 : 0, skip ? 1 : 0]);
        }
        File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
            $"sunset_{id}.json"), JsonSerializer.Serialize(rows));
    }
}
"""


def schedules(report):
    normal = [r["visit"] for r in report["sunset"]]
    return dict(zip(CASES, (normal, report["late"], report["paused"], report["paused"]), strict=True))


def native():
    data = cpu.collect(asm.load_game("X2"))
    if data != asm.read_note(cpu.DEST / "x2.json"):
        raise ValueError("Changed sunset measurements")
    return schedules(data)


def analyze(trials, observations):
    if set(trials) != set(CASES) or set(observations) != set(CASES):
        raise ValueError("Unexpected sunset cases")
    reports = {}
    for key in CASES:
        rows = observations[key]
        clean = all(len(r) == 6 and all(type(v) is int for v in r) and 0 <= r[1] < 11
                    and -4800 <= r[2] <= 1201 and all(v in (0, 1) for v in r[3:]) for r in rows)
        if not clean or any(r[0] >= s[0] for r, s in zip(rows, rows[1:])):
            raise ValueError(f"Invalid sample or order for {key}")
        start = 4 if key == "sunset_start4" else 0
        if not rows or rows[0] != [0, start, -4800, 0, 0, 0] or rows[-1][0] != 18020:
            raise ValueError(f"Expected the initial and final controls in {key}")
        essential = {0, 13208, 13209, 18020, *range(4798, 4807), *range(18011, 18018)}
        if (not essential.issubset(r[0] for r in rows)
                or [r[0] for r in rows if r[4]] != ([4801, 4804] if key in CASES[2:] else [])
                or [r[0] for r in rows if r[5]] != ([4800, 4803] if key == CASES[-1] else [])):
            raise ValueError(f"Changed hold controls for {key}")
        writes = [r for r in rows if r[3]]
        if [r[1] for r in writes] != list(range(start, 11)):
            raise ValueError("A frame publication is missing or out of order")
        ref = trials[key]
        deltas = [row[0]-t for row, t in zip(writes, ref, strict=True)]
        reports[key] = dict(firstNative=ref[0], firstManaged=writes[0][0], lastNative=ref[-1],
                            lastManaged=writes[-1][0], advances=len(ref), different=sum(v != 0 for v in deltas),
                            delta=deltas, final=rows[-1][1:3])
    return reports


def documents(samples, measured, hashes=None):
    results = analyze(samples, measured)
    lines = [
        "# X2 sunset delay in the PaletteAnimation entity",
        "",
        "The [CPU request study](../native-x2-palette-requests/README.md) verifies five placements "
        "in the project X2 USA level and the frame order. Here the managed host uses the "
        "two distinct starts and checks whether the clock selects a frame on the same visit.",
        "",
        "| Case | First CPU | First XSharp | Last CPU | Last XSharp | Different selection times |",
        "| --- | ---: | ---: | ---: | ---: | ---: |",
    ]
    for name, r in results.items():
        lines.append(f"| {name} | {r['firstNative']} | {r['firstManaged']} | {r['lastNative']} | "
                     f"{r['lastManaged']} | {r['different']} / {r['advances']} |")
    lines.extend([
        "",
        "## Count from initialization",
        "",
        "Enter [selector $12](../native-code/x2/x2-event-12.md) at $80:F8D0 with one "
        "occupied slot and count that as visit zero. Its word delay at +4 is 4800. "
        "An eligible visit that decrements 1 to 0 returns without a copy. The following "
        "eligible visit performs the transfer and reloads 1200.",
        "",
        "The [.NET entity](../../../XSharp/Engine/Entities/Logical/PaletteAnimation.cs) "
        "starts directly after spawn with Remaining = −4800. The [clock](../../../XSharpShared/Engine/Levels/PaletteAnimationData.cs) "
        "counts up to zero, then selects its first frame with Remaining = 1201. It holds "
        "the final frame at Remaining = 1. No subsequent managed selection is recorded "
        "through visit 18020. The native timer reaches zero and sees a negative directory "
        "word on every subsequent eligible visit in the terminal sample.",
        "",
        "## Two independent gates",
        "",
        "Both paused CPU runs refer to the same branch. Supply $1F2C=1 at visits 4800 "
        "and 4803 and zero HP after masking at 4801 and 4804. The HP-only managed "
        "control calls the entity on every visit. The hold control also withholds the "
        "actor pass at 4800 and 4803. Compare the first affected Remaining value.",
        "",
        "| Visit | HP only | HP and hold | HP only selected | HP and hold selected |",
        "| ---: | ---: | ---: | ---: | ---: |",
    ])
    one, both = ({r[0]: r for r in measured[key]} for key in CASES[2:])
    for t in range(4799, 4807):
        lines.append(f"| {t} | {one[t][2]} | {both[t][2]} | {one[t][3]} | {both[t][3]} |")
    lines.extend([
        "",
        "This identifies the required visit schedule for the isolated clock. A change "
        "to the engine depends on whether the actual stage controller already withholds "
        "these visits. Check the outer dispatch before adding any local gate.",
        "",
        "The [fixture](../../../tools/parity/native_sunset_clock.py) sets the compatibility "
        "host to X2 stage 08, uses a stationary player and invokes the existing "
        "[TickPalette](../../../XSharp.Tests/PaletteAnimationEntityTests.cs) method. The frames "
        "have the measured duration, destination and length, with blank color arrays and "
        "no display device. No actual level load, complete scheduler or pixels are compared.",
        "",
        "The columns after the case key in `managed.csv` are visit, frame, Remaining, "
        "new selection, HP gate and withheld visit. Includes all selection changes and "
        "fixed control windows. Run with the pinned X2 image, Python 3.14 and .NET 9.",
        "",
        "```sh", "python -B tools/parity/native_sunset_clock.py --compare-managed --write",
        "python -B tools/parity/native_sunset_clock.py", "```",
    ])
    return visits.pack(("X2",), FILES, CASES, measured, results, "\n".join(lines), hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
