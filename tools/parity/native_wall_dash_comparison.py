"""Compare the four strict X1 wall-kick traces using a temporary, device-free xUnit fixture."""
import argparse
from hashlib import sha256
import json
import os
from pathlib import Path
import shutil
import subprocess
from tempfile import TemporaryDirectory
import xml.etree.ElementTree as ET

import annotated_routines as asm
from test_x1_bank81_successors import wall_kick_trace


DEST = asm.ROOT/"docs/parity/native-wall-dash"
FIXTURE = r"""
using XSharp.Engine;
using XSharp.Engine.Entities;
using System.Text.Json;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(3, false)]
    [InlineData(4, false)]
    [InlineData(3, true)]
    [InlineData(4, true)]
    public void ResearchStrictX1WallKick(int delay, bool held)
    {
        var player = ReserveStrictX1WallDash();
        var dash = held ? Keys.DASH : Keys.NONE;
        var logs = new System.Collections.Generic.List<object>();
        void Capture() => logs.Add(new
        {
            age = player.WallJumpAge,
            wall = player.WallJumping,
            dash = player.PressingDash,
            remaining = (int)player.CommandDashSnapshot.WallRemaining,
            x = (int)(player.Origin.X.DoubleValue * 256),
            y = (int)(player.Origin.Y.DoubleValue * 256),
            vx = (int)(player.Velocity.X.DoubleValue * 256),
            vy = (int)(player.Velocity.Y.DoubleValue * 256)
        });
        Capture();
        for (var i = 0; i < delay; ++i)
        {
            player.Tick(dash);
            Capture();
        }
        Assert.True(player.CanWallJump);
        for (var i = 0; i < 6; ++i)
        {
            player.Tick(dash | Keys.JUMP);
            Capture();
        }
        Assert.True(player.WallJumping);
        Assert.Equal(6, player.WallJumpAge);
        Assert.Equal(held, player.PressingDash);
        var path = System.Environment.GetEnvironmentVariable("WALL_RESEARCH_RESULTS")!;
        System.IO.File.WriteAllText(System.IO.Path.Combine(path, $"wall-{delay}-{held}.json"),
            JsonSerializer.Serialize(logs));
    }
}
"""
FILES = ("XSharp/Engine/Entities/Player.cs", "XSharp.Tests/CommandDashTests.cs",
         "XSharp.Tests/LadderGapPhysicsTests.cs", "tools/parity/native_wall_dash_comparison.py")
FIELDS = ("x", "y", "vx", "vy", "remaining")
CASES = [(n, held) for n in (3, 4) for held in (False, True)]


def read_rows(directory):
    return {f"{n}-{held}": json.loads((directory/f"wall-{n}-{held}.json").read_text(encoding="utf-8"))
            for n, held in CASES}


def managed():
    """Build copies of the tracked C# sources. Skip asset items and extraction imports."""
    with TemporaryDirectory(prefix="wall-kick-") as directory:
        root = Path(directory)
        paths = subprocess.check_output(["git", "ls-files", "-z", "--", "*.cs", "*.csproj", "global.json"],
                                        cwd=asm.ROOT).decode().rstrip("\0").split("\0")
        for name in paths:
            relative = Path(name)
            if (relative.parts[0] in ("tools", "docs") or relative.is_absolute() or ".." in relative.parts
                    or not (asm.ROOT/relative).is_file()):
                continue
            target = root/relative
            target.parent.mkdir(parents=True, exist_ok=True)
            if relative.suffix != ".csproj":
                shutil.copyfile(asm.ROOT/relative, target)
                continue
            project = ET.parse(asm.ROOT/relative)
            for group in project.findall("ItemGroup"):
                for child in list(group):
                    if child.tag in ("None", "Content", "EmbeddedResource", "Resource"):
                        group.remove(child)
            if relative.parent.name in ("XSharp.Tests", "XSharp.Enemies.X1"):
                for item in project.findall("Import"):
                    project.getroot().remove(item)
            project.write(target)
        (root/"XSharp.Tests"/"WallResearch.cs").write_text(FIXTURE, encoding="utf-8")
        env = dict(os.environ, WALL_RESEARCH_RESULTS=str(root), DOTNET_CLI_TELEMETRY_OPTOUT="1", DOTNET_NOLOGO="1")
        selection = ("FullyQualifiedName~ResearchStrictX1WallKick|"
                     "FullyQualifiedName~StrictX1WallDashRequiresEligibleBoots")
        subprocess.run(["dotnet", "test", "XSharp.Tests/XSharp.Tests.csproj", "-c", "Release", "-m:3",
                        "--filter", selection], cwd=root, env=env, check=True, timeout=900)
        return read_rows(root)


def report(image, output):
    cases = []
    for n, held in CASES:
        native = wall_kick_trace(image, n, held)[:7+n]
        player = output[f"{n}-{held}"]
        if len(native) != len(player) or len(native) != 7+n:
            raise ValueError("Wrong number of ticks")
        changes = []
        for tick, (expected, actual) in enumerate(zip(native, player), 1):
            for key in FIELDS:
                if type(expected[key]) is not int or type(actual[key]) is not int:
                    raise ValueError("Positions, rates and counter must be integers")
                if expected[key] != actual[key]:
                    changes.append(dict(tick=tick, field=key, native=expected[key], managed=actual[key]))
        cases.append(dict(delay=n, held=held, original=native, player=player, differences=changes))
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], cases=cases,
                inputs={key: sha256((asm.ROOT/key).read_bytes()).hexdigest() for key in FILES})


def documents(data):
    lines = [
        "# Strict X1 wall-kick reservation", "",
        f"X1 USA 1.0 `{data['romSha1']}`. [Native listing](../native-code/x1/x1-shared-81873c.md), "
        "[complete traces and source hashes](traces.json). Each row begins with a Dash press beside a "
        "right wall at X=240, player at (230,250), falling at one pixel per update with X1 boots. "
        "Maintain or release Dash for the delay and six subsequent Jump updates. Compare at the end "
        "of each update. An upward velocity has a negative sign and all coordinates use 1/256 pixel units.", "",
        "| Delay | Dash | Ticks | Counter at impulse | Native X rate | Managed X rate | First difference |",
        "| ---: | --- | ---: | ---: | ---: | ---: | --- |",
    ]
    for case in data["cases"]:
        n, p = case["original"][-1], case["player"][-1]
        changes = case["differences"]
        first = f"{changes[0]['field']} on tick {changes[0]['tick']}" if changes else "None"
        action = "held" if case["held"] else "released"
        lines.append(f"| {case['delay']} | {action} | {len(case['player'])} | {n['remaining']} | "
                     f"{n['vx']} | {p['vx']} | {first} |")
    lines += [
        "", "## Interpretation", "",
        "The native impulse test reads the remaining reservation on wall-jump update six. "
        "Holding the original edge does not issue a second reservation. Compare the managed "
        "`PressingDash` and `commandWallDashRemaining` inputs at that decision before changing "
        "other profiles. Shared fields checked every tick are X, Y, horizontal and vertical rates "
        "and the remaining reservation. The managed trace also includes wall-jump age and held input. "
        "These are isolated collision and input tests. They stop at the prepared impulse and do not "
        "measure subsequent displacement, camera, animation or a complete stage.", "",
        "## Reproduce", "",
        "`python -B tools/parity/native_wall_dash_comparison.py` checks the committed trace against the "
        "cartridge fixture. Add `--compare-managed` to run the six existing release and equipment "
        "tests plus four new observations. This needs the .NET 9 SDK and the test project's NuGet "
        "dependencies. The comparison builds an isolated copy of the tracked C# sources and project "
        "references, without asset items or the two projects' resource extraction imports. "
        "It uses the original device-free `ReserveStrictX1WallDash` and `Player.Tick` fixture. "
        "Use `--compare-managed --write` to replace the measurements after reviewing engine changes.", ""]
    return {"README.md": "\n".join(lines), "traces.json": json.dumps(data, indent=2)+"\n"}


def recorded(image):
    prior = json.loads((DEST/"traces.json").read_text(encoding="utf-8"))
    output = {f"{c['delay']}-{c['held']}": c["player"] for c in prior["cases"]}
    data = report(image, output)
    data["inputs"] = prior["inputs"]
    return data


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Writing requires a fresh managed comparison")
    image = asm.load_game("X1")
    data = report(image, managed()) if args.compare_managed else recorded(image)
    for case in data["cases"]:
        print(case["delay"], case["held"], case["differences"])
    asm.verify(documents(data), DEST, args.write)


if __name__ == "__main__":
    main()
