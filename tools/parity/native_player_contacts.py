"""Compare two X1 player contact boundaries with temporary, device-free managed tests."""
import argparse
from hashlib import sha256
from itertools import groupby
import json

import annotated_routines as asm
from native_managed_fixture import run_fixture
import test_x1_bank81_actors as actors


DEST = asm.ROOT/"docs/parity/native-player-contacts"
FILES = ("XSharp/Engine/Entities/Player.cs", "XSharp.Tests/PlayerCaptureTests.cs",
         "XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Bosses.X1/Octopus.cs",
         "XSharp.Bosses.X1/Controllers/LaunchOctopusControl.cs",
         "XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs",
         "XSharp.Enemies.X1/Enemies/Functional/IntroArmorEncounter.cs",
         "tools/parity/native_managed_fixture.py", "tools/parity/native_player_contacts.py",
         "tools/parity/test_x1_bank81_actors.py")
HORIZONTAL = range(-15, 16)
VERTICAL = range(-23, 24)
FIXTURE = r"""
using XSharp.Bosses.X1;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using System.Text.Json;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void ResearchX1PlayerContacts()
    {
        var player = CapturePlayer();
        var owner = Captor();
        var control = new LaunchOctopusControl(128,112);
        player.Origin = new Vector(FixedSingle.FromSubpixels(32785),FixedSingle.FromSubpixels(28905));
        Assert.True(player.TryCapture(owner));
        var samples = new System.Collections.Generic.List<int[]>();
        for (int i = 0; i < 481; ++i)
        {
            Assert.True(player.SetCapturedPose(owner, (control.X, control.Y + 32), false, false));
            samples.Add(new[] {(int)(player.Origin.X.DoubleValue*256),(int)(player.Origin.Y.DoubleValue*256)});
        }
        var accepted = new System.Collections.Generic.List<int[]>();
        for(int x = -15; x <= 15; ++x)
            for(int y = -23; y <= 23; ++y)
                if (new IntroStunMotion((130,128)).Touches((130+x,128+y),6,14))
                    accepted.Add(new[] {x,y});
        var path = System.Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        System.IO.File.WriteAllText(System.IO.Path.Combine(path,"contacts.json"),
            JsonSerializer.Serialize(new { samples, accepted }));
    }
}
"""


def managed():
    def collect(root):
        return json.loads((root/"contacts.json").read_text(encoding="utf-8"))
    selection = ("FullyQualifiedName~ResearchX1PlayerContacts|"
                 "FullyQualifiedName~CaptureKeepsPhysicalInputButSuppressesPlayerMotionAndOtherCollisionControllers")
    return run_fixture({"ContactResearch.cs": FIXTURE}, selection, collect)


def native(image):
    cpu = actors.captured_player(image)
    if actors.position(cpu, actors.P) != (32785, 28905):
        raise ValueError("Unexpected capture starting point")
    samples = []
    for _ in range(481):
        actors.hold_step(cpu)
        samples.append(list(actors.position(cpu, actors.P)))
    fixture = actors.Bank81Actors()
    fixture.rom = image
    accepted = []
    for dx in HORIZONTAL:
        for dy in VERTICAL:
            cpu = fixture.stun_shot()
            cpu.put(actors.SHOT + 14, 1)
            actors.put_fields(cpu, actors.P, {5: 130 + dx, 8: 129 + dy}, 2)
            cpu.run(0x81B3D9, stop=(actors.PRESENT, 0x849D07))
            if 0x849C0E not in cpu.trace or cpu.pc not in (0x849D07, actors.PRESENT):
                raise ValueError("Shot missed the standing-player overlap test")
            if cpu.pc == 0x849D07:
                accepted.append([dx, dy])
    return dict(samples=samples, accepted=accepted)


def compact(result):
    for pair in result["samples"] + result["accepted"]:
        if len(pair) != 2 or any(type(n) is not int for n in pair):
            raise ValueError("Expected integer coordinate pairs")
    hits = set(map(tuple, result["accepted"]))
    if (len(result["samples"]) != 481 or len(hits) != len(result["accepted"])
            or any(x not in HORIZONTAL or y not in VERTICAL for x, y in hits)):
        raise ValueError("Incomplete capture, duplicate hit or unexpected grid coordinate")
    return dict(poses=[dict(count=len(list(g)), position=p) for p, g in groupby(result["samples"])],
                hits=len(hits), rows=["".join("#" if (x, y) in hits else "." for x in HORIZONTAL)
                                      for y in VERTICAL])


def expand(data):
    if any(type(p["count"]) is not int or not 1 <= p["count"] <= 481 for p in data["poses"]):
        raise ValueError("Invalid pose count")
    if sum(p["count"] for p in data["poses"]) != 481:
        raise ValueError("Incomplete capture")
    return dict(samples=[p["position"] for p in data["poses"] for _ in range(p["count"])],
                accepted=[[x, y] for y, row in zip(VERTICAL, data["rows"], strict=True)
                          for x, hit in zip(HORIZONTAL, row, strict=True) if hit == "#"])


def compare(original, output):
    n, m = compact(original), compact(output)
    changes = [i for i, (p, q) in enumerate(zip(original["samples"], output["samples"], strict=True), 1) if p != q]
    a, b = (set(map(tuple, r["accepted"])) for r in (original, output))
    return dict(native=n, managed=m, differentPoses=len(changes), firstPose=changes[0] if changes else None,
                commonHits=len(a & b), nativeOnly=len(a - b), managedOnly=len(b - a))


def report(image, output, hashes=None):
    if hashes is None:
        hashes = {p: sha256((asm.ROOT/p).read_bytes()).hexdigest() for p in FILES}
    return dict(game="X1", romSha1=asm.REVISIONS["X1"], inputs=hashes, **compare(native(image), output))



def documents(d):
    n, m = d["native"], d["managed"]
    def display(index):
        return ", ".join(f"{pair['count']} × {tuple(pair['position'])}" for pair in index["poses"])
    lines = [
        "# X1 captured position and stun overlap", "",
        f"USA 1.0 `{d['romSha1']}`. The [observations](contacts.json) contain the pose runs, "
        "every overlap decision and the hashes of the fixture and relevant sources. "
        "These are two isolated decisions, independent of scene playback.", "",
        "## Launch Octopus", "",
        "At [81:C7CD](../native-code/x1/x1-shared-81c7cd.md), enter a hold through 81:C766. "
        "Start the boss at (128,112) and the player there with fractions (17,233) in 1/256 pixel units. "
        "Use 32 player health, no escape presses and no vortex child. Run the player action then the "
        "boss logic through the final lift. Suppress the palette request and stop at presentation. "
        "The managed probe uses `CapturePlayer` (legacy physics), `Captor` and `TryCapture`. "
        "It repeats the position argument used by `Octopus.OnThink` with a fixed control position. "
        "It measures `SetCapturedPose` independently of damage, ownership cancellation and release.", "",
        "| Measurement | Consecutive visits × (X, Y) in 1/256 pixel units |", "| --- | --- |",
        f"| Native | {display(n)} |", f"| Managed | {display(m)} |", "",
        f"Different positions on {d['differentPoses']} of 481 visits. First differing visit "
        f"{d['firstPose'] if d['firstPose'] else 'absent'}. For a fix, check both the integer destination "
        "and the incoming player fractions. The native hold stores the integer words independently.", "",
        "## Intro stun shot", "",
        "Run [81:B3F9](../native-code/x1/x1-shared-81b3f9.md) via 81:B3D9 with previous visibility set. "
        "The standing descriptor places the center one pixel above the player's origin. Relative to the "
        "shot's integer position (130,128) after motion, vary the player center by X = −15…15 and "
        "Y = −23…23. Count entry to 84:9D07 after 84:9C0E. The managed predicate is "
        "`IntroStunMotion.Touches` with half extents (6,14) as supplied to the same integer comparison. "
        "Rows in the JSON advance Y, columns advance X, and `#` denotes a hit.", "",
        "| Trials | Native hits | Managed hits | Both hit | Native only | Managed only |",
        "| ---: | ---: | ---: | ---: | ---: | ---: |",
        f"| {len(HORIZONTAL)*len(VERTICAL)} | {n['hits']} | {m['hits']} | {d['commonHits']} | "
        f"{d['nativeOnly']} | {d['managedOnly']} |", "",
        "The native overlap includes the perimeter at absolute X = 14 or absolute Y = 22 when "
        "the other axis is in range. The grid stops before the contact service. Whether it actually "
        "stuns a particular player requires that service and the player's eligibility checks.", "",
        "## Reproduction", "",
        "Run `python -B tools/parity/native_player_contacts.py` with `XSHARP_TEST_ROM_X1` set. "
        "Add `--compare-managed` to collect new managed observations in a temporary copy of the "
        "tracked sources using .NET 9 and the unit test packages. Resource imports and asset items "
        "are excluded as in the [wall comparison](../native-wall-dash/README.md). The separate "
        "capture test also checks suppression of motion while physical input changes. "
        "Review any changed call sites or field definitions before using `--compare-managed --write`.", ""]
    return {"README.md": "\n".join(lines), "contacts.json": json.dumps(d, indent=2)+"\n"}


def recorded(image):
    prior = json.loads((DEST/"contacts.json").read_text(encoding="utf-8"))
    return report(image, expand(prior["managed"]), prior["inputs"])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Writing requires a fresh managed comparison")
    image = asm.load_game("X1")
    d = report(image, managed()) if args.compare_managed else recorded(image)
    print({k: d[k] for k in ("differentPoses", "firstPose", "commonHits", "nativeOnly", "managedOnly")})
    asm.verify(documents(d), DEST, args.write)


if __name__ == "__main__":
    main()
