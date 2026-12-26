"""Compare X2 defeat controller timing and X3 Snow Rider upper-cell response."""
import argparse
from hashlib import sha256
import json
import math

import annotated_routines as asm
from native_managed_fixture import run_fixture
from test_x2_bank00_defeat import X2Bank00Defeat
from test_x3_banks08_3f import snow_rider_upper_steps


DEST = asm.ROOT/"docs/parity/native-actor-comparison"
FILES = ("XSharp/Engine/Entities/Enemies/Bosses/Boss.cs", "XSharp/Engine/FadingControl.cs",
         "XSharp.Bosses.X2/FlameStag.cs", "XSharp.Enemies.X3/Enemies/Functional/SnowRider.cs",
         "XSharp.Tests/CommonEnemyIntegrationTests.cs", "XSharp.Tests/X3SnowRiderReviewTests.cs",
         "tools/parity/native_actor_comparison.py", "tools/parity/native_managed_fixture.py",
         "tools/parity/test_x2_bank00_defeat.py", "tools/parity/test_x3_banks08_3f.py")
FIXTURE = r"""
using System.Collections.Generic;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class FadeProbe : Boss
    {
        public void Advance() => base.OnThink();
        protected override void PlayExplosionEnd() { }
    }

    private static void ResearchRecord(string name, object data)
    {
        var root = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        System.IO.File.WriteAllText(System.IO.Path.Combine(root, name), JsonSerializer.Serialize(data));
    }

    [Fact]
    public void ResearchX2BossDefeatLevels()
    {
        var runtime = new Moq.Mock<XSharp.Engine.IO.IRomLevelRuntime>();
        runtime.SetupGet(r => r.Type).Returns((byte) OriginalGame.X2);
        Set("mmx", runtime.Object);
        Assert.Equal(OriginalGame.X2, engine.CurrentGame);
        typeof(BaseEngine).GetProperty("FadingControl")!.SetValue(engine, new FadingControl());
        var sheet = new MemorySheet();
        sheet.AddFrameSquence("Explosion").AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        var sheets = Get<List<SpriteSheet>>("spriteSheets");
        Get<Dictionary<string, int>>("spriteSheetsByName")["Explosion"] = sheets.Count;
        sheets.Add(sheet);
        var probe = new FadeProbe();
        typeof(Boss).GetProperty("Exploding")!.SetValue(probe, true);
        var levels = new List<float[]>();
        for (int tick = 0; tick <= 521; ++tick)
        {
            Assert.Equal(tick, probe.ExplodingFrameCounter);
            probe.Advance();
            var bg = engine.World.BackgroundLayout.FadingControl.FadingLevel;
            var fg = engine.World.ForegroundLayout.FadingControl.FadingLevel;
            Assert.Equal(fg, bg);
            Assert.Equal(bg.X, bg.Y);
            Assert.Equal(bg.X, bg.Z);
            var flash = engine.FadingControl.FadingLevel;
            Assert.Equal(flash.X, flash.Y);
            Assert.Equal(flash.X, flash.Z);
            levels.Add([flash.X, bg.X, probe.FadingControl.FadingLevel.X, probe.FadingControl.FadingLevel.W]);
        }
        ResearchRecord("levels.json", levels);
    }

    [Fact]
    public void ResearchX3SnowRiderUpperCell()
    {
        var rider = StartSnowRider(100);
        engine.World.ForegroundLayout.AddMap((112, 96), (CollisionData) 1);
        var samples = new List<int[]>();
        for (int tick = 0; tick < 4; ++tick)
        {
            StepSnowRider(rider);
            samples.Add([(int)(rider.Origin.X.DoubleValue*256), (int)(rider.Origin.Y.DoubleValue*256),
                         rider.CurrentAnimation.CurrentFrame]);
        }
        ResearchRecord("rider.json", samples);
    }
}
"""
SELECTION = ("FullyQualifiedName~ResearchX2BossDefeatLevels|FullyQualifiedName~ResearchX3SnowRiderUpperCell")


def managed():
    def collect(root):
        return {key: json.loads((root/(key+".json")).read_text(encoding="utf-8")) for key in ("levels", "rider")}
    return run_fixture({"DefeatResearch.cs": FIXTURE}, SELECTION, collect, enemy_definitions=True)


def native_palette(image):
    fixture = X2Bank00Defeat()
    fixture.image = image
    _, history, _, states = fixture.run_palette_task(0)
    samples, starts = [], []
    for elapsed, (a, b, status, wait, site) in history.items():
        if elapsed != len(samples):
            raise ValueError("Gap in the X2 wait history")
        if site == 0x9628:
            starts.append(elapsed)
        samples.extend([[a, b, status]] * (wait or 1))
    return dict(samples=samples, flashStart=starts, states=[list(pair) for pair in states])


def analyze(native, managed):
    levels, rider = managed["levels"], managed["rider"]
    if (len(levels) != 522 or any(len(row) != 4 or any(type(n) not in (int, float)
            or not math.isfinite(n) or not 0 <= n <= 1 for n in row) for row in levels)):
        raise ValueError("Expected 522 normalized RGBA control samples")
    if (len(rider) != 4 or any(len(row) != 3 or any(type(n) is not int for n in row) for row in rider)):
        raise ValueError("Expected four player-relative movement samples")
    flashes = [t for t, row in enumerate(levels) if row[0] == 1 and (not t or levels[t-1][0] != 1)]
    dim = [t for t, row in enumerate(levels) if t and row[1] < levels[t-1][1]]
    changes = [i for i, (a, b) in enumerate(zip(native["rider"], rider, strict=True), 1) if a[:2] != b[:2]]
    return dict(managedFlashStart=flashes, decreasingLayoutTicks=dim, differentPositions=changes)


def report(images, output, hashes=None):
    original = dict(defeat=native_palette(images["X2"]),
                    rider=[list(row) for row in snow_rider_upper_steps(images["X3"])])
    if hashes is None:
        hashes = {p: sha256((asm.ROOT/p).read_bytes()).hexdigest() for p in FILES}
    return dict(revisions={g: asm.REVISIONS[g] for g in ("X2", "X3")}, inputs=hashes,
                native=original, managed=output, comparison=analyze(original, output))


def documents(d):
    n, m, c = d["native"], d["managed"], d["comparison"]
    ticks = lambda seq: ", ".join(map(str, seq)) or "none"
    lines = [
        "# X2 defeat timing and X3 Snow Rider movement", "",
        "The [samples](samples.json) include both revision identifiers and hashes of the test inputs. "
        "These tests compare control decisions in isolation. Neither is a recorded scene.", "",
        "## X2 defeat palette", "",
        "[00:93A8](../native-code/x2/x2-shared-0093a8.md) begins at zero with `$1F72 = 0`. "
        "Each wait advances the native count by its requested duration. The CPU visits the first "
        "word in each selected range with an initially black palette. At 00:9628 the script has "
        "just requested white for two counts. The full-range flash test is in "
        "[00:95FA](../native-code/x2/x2-shared-0095fa.md). The third value of each native sample "
        "is the task status at `$0058`.", "",
        "The managed counter starts at zero on a test subclass with `Exploding` set. "
        "It calls the original `Boss.OnThink` for 522 consecutive visits in the X2 context. "
        "The end sound is suppressed, no player is attached and the test uses memory-only sheets. "
        "The four measured levels are the global RGB level, the common foreground and background "
        "RGB level, the boss RGB level and the boss alpha level after each call. The fixture asserts "
        "equal layer levels and equal global and layer RGB channels. "
        "`FlameStag.OnThink` reads the counter after the base update for its own phase checks.", "",
        f"The native flash starts are {ticks(n['defeat']['flashStart'])}. The global managed "
        f"level reaches one at {ticks(c['managedFlashStart'])}. "
        "The native final return covers counts 489 through 520. Managed layout levels decrease "
        f"on {len(c['decreasingLayoutTicks'])} visits. The table aligns numeric counters "
        "for inspection. No equivalence of scheduler units, colors on screen or frames is assumed.", "",
        "| Count | Native $0300 | Native $0480 | $0058 | Global | Layouts | Boss | Boss alpha |",
        "| ---: | --- | --- | --- | ---: | ---: | ---: | ---: |"]
    for t in (0, 62, 70, 72, 150, 151, 162, 182, 246, 390, 391, 421, 488, 489, 520):
        a, b, status = n["defeat"]["samples"][t]
        levels = " | ".join(f"{v:.6g}" for v in m["levels"][t])
        lines.append(f"| {t} | `{a:04X}` | `{b:04X}` | `{status:02X}` | {levels} |")
    lines += [
        "", "## X3 Snow Rider", "",
        "Start the mounted [actor](../native-code/x3/x3-shared-08bdf5.md) and target at (100,100). "
        "In the forward column put material 1 at (112,96), leaving the lower sample empty. "
        "The first four movement visits use the existing `X3SnowRiderReviewTests` setup on the "
        "managed side and the cartridge slot sweep on the native side. The final managed field is "
        "the animation frame. Native state and timer are separate observations. Positions use "
        "1/256 pixel units in both traces.", "",
        "| Visit | Native X | Native Y | State | Timer | Managed X | Managed Y | Frame |",
        "| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |"]
    for i, (a, b) in enumerate(zip(n["rider"], m["rider"], strict=True), 1):
        lines.append(f"| {i} | "+" | ".join(map(str, a+b))+" |")
    lines += [
        "", f"Differing position visits are {ticks(c['differentPositions'])}. "
        "The native upper hit bypasses the lower test and enters the wait state. "
        "Recheck the upper-only, lower-only, both and neither cases in both directions when "
        "changing `SnowRider.UpdateController`. Keep the signed underflow check on the wait byte.", "",
        "## Verification", "",
        "Set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3` to the pinned USA revisions. Run "
        "`python -B tools/parity/native_actor_comparison.py` to re-evaluate the reference. "
        "Add `--compare-managed` to build and run the device-free .NET 9 tests using a temporary "
        "copy of the tracked projects. The in-memory enemy catalog requires the existing "
        "`Assets/Enemies/*.json` sidecars. The fixture excludes images, ROMs, extraction imports and "
        "other asset items. Use `--compare-managed --write` after reviewing changes to either model.", ""]
    return {"README.md": "\n".join(lines), "samples.json": json.dumps(d, separators=(",", ":"))+"\n"}


def recorded(images):
    d = json.loads((DEST/"samples.json").read_text(encoding="utf-8"))
    return report(images, d["managed"], d["inputs"])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Writing requires a fresh managed comparison")
    images = {g: asm.load_game(g) for g in ("X2", "X3")}
    d = report(images, managed()) if args.compare_managed else recorded(images)
    print(d["comparison"])
    asm.verify(documents(d), DEST, args.write)


if __name__ == "__main__":
    main()
