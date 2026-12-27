"""Compare actor-selected X3 transfers with the managed page builder and port control."""
import json
import sys

import annotated_routines as asm
import native_kurageil_ports as ports
import native_visit_reports as visits


DEST = asm.ROOT/"docs/parity/native-kurageil-cleanup"
CS_NAME = "ResearchKurageilCleanup.cs"
FILTER = "FullyQualifiedName~ResearchKurageilCleanup"
FILES = (
    "docs/parity/native-kurageil-ports/ports.json",
    "tools/parity/native_kurageil_cleanup.py",
    "tools/parity/native_kurageil_ports.py",
    "tools/parity/test_x3_kurageil_ports.py",
    "tools/parity/native_probe.py", "tools/parity/native_resource_streams.py",
    "tools/parity/native_placements.py",
    "tools/parity/native_door_maps.py", "tools/parity/test_x3_boss_defeat.py",
    "XSharp.Bosses.X3/Controllers/VoltKurageilControl.cs",
    "XSharp.Bosses.X3/Controllers/BlastHornetControl.cs",
    "XSharp.Bosses.X3/VoltKurageil.cs", "XSharp.Tests/VoltKurageilTests.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
    "EnemyExtractor/GraphicsDecoder.cs", "EnemyExtractor/RomImage.cs",
)
CASES = tuple(f"kurageil_{port}_{end}" for port in range(1, 6) for end in ("normal", "at", "next", "after"))

FIXTURE = r"""
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Bosses.X3;
using XSharp.Math.Fixed.Geometry;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class ResearchKurageilCleanup
{
    [Theory]
    [InlineData(1, -8, -1)]
    [InlineData(2, 0, -1)]
    [InlineData(3, 30, 0)]
    [InlineData(4, -64, 48)]
    [InlineData(5, 64, 48)]
    public void Record(int role, int dx, int dy)
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int Read(int address, bool single) => rom.Number(address, single ? 1 : 2);
        int ptr = Read(0x06FAF7, false) | (Read(0x06FAF9, true) << 16);
        Assert.Equal(0x29C76A, ptr);
        int size = Read(0x06FAFA, false);
        Assert.Equal(2048, size);
        var data = GraphicsDecoder.Decompress(rom.Read(ptr, 543).ToArray(), 0, size, "x3");
        Assert.Equal(543, data.ConsumedBytes);
        var pages = VoltKurageilControl.BackgroundPages(data.Bytes, rom.Read(0x06C984, 0x2F4));
        IEnumerable<int> Digest(int id)
        {
            var bytes = new byte[2048];
            for (int i = 0; i < 1024; i++)
                BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(i*2), pages[id][i]);
            return SHA256.HashData(bytes).Select(b => (int)b);
        }
        foreach (var end in new[] { "normal", "at", "next", "after" })
        {
            var c = new VoltKurageilControl();
            int opened = -1, patch = -1, active = -1, selected = 0, finished = -1, close = -1;
            int carried = 0, delta = 0, filled = -1, launch = -1, returning = -1, finalTimer = -1;
            for (int t = 0; t < 550; t++)
            {
                var aim = new Vector(256, 431);
                if (opened >= 0 || c.Phase == KurageilPhase.Tracking && c.Timer == 1)
                    aim = new Vector(c.X + dx, VoltKurageilControl.Y + dy);
                int page = carried;
                var step = c.Advance(aim, Read, opened >= 0 && t == opened + 160);
                if (filled < 0 && c.Fill == 32) filled = t;
                if (step.Started) active = t;
                if (launch < 0 && step.Shot != KurageilShot.None) launch = t;
                if (returning < 0 && c.Phase == KurageilPhase.Returning) returning = t;
                if (step.Patch is int index)
                {
                    if (opened < 0)
                    {
                        opened = t;
                        patch = index;
                        selected = (int)c.Port;
                        carried = index + 1;
                        delta = pages[carried].Where((v, i) => v != pages[0][i]).Count();
                    }
                    else
                    {
                        close = index;
                        carried = 0;
                        finished = t;
                    }
                }
                if (opened >= 0 && (end == "at" && t == opened || end == "next" && t == opened+1
                    || end == "after" && t == opened+2))
                {
                    c.Defeat();
                    carried = 0;
                    finished = t;
                }
                if (finished >= 0)
                {
                    finalTimer = c.Timer;
                    var observation = new [] {new [] { 1, filled, active, opened, selected, patch, delta,
                        launch, returning, finished, close, page, carried, (int)c.Port, (int)c.Phase,
                        finalTimer, c.Fighting ? 1 : 0, c.X }.Concat(Digest(0)).Concat(Digest(patch+1)).ToArray() };
                    var file = $"kurageil_{role}_{end}.json";
                    File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
                        file), JsonSerializer.Serialize(observation));
                    break;
                }
            }
            Assert.True(finished >= 0);
        }
    }
}
"""


COLUMNS = ("record full active choice role patch changed shot waiting stop close before after "
           "selected phase timer fighting bodyX").split()


def native():
    """The twenty actor walks are regenerated separately by native_kurageil_ports."""
    data = json.loads((ports.DEST/"ports.json").read_bytes())
    ports.check((data["game"], data["romSha1"]) == ("X3", asm.REVISIONS["X3"]), "Unexpected X3 revision")
    ports.verify_cases(data["trials"])
    return data


def analyze(data, managed):
    ports.verify_cases(data["trials"])
    ports.check(set(CASES) == set(managed), "Expected four endings for each of five port choices")
    summary = {}
    for key in CASES:
        _, which, ending = key.split("_")
        role = int(which)
        actor = data["trials"][f"{role}-{ending}"]
        reference, closing = data["trials"][f"{role}-normal"]["requests"]
        final = actor["requests"][-1]
        sample, = visits.require_visits(managed[key], 1, len(COLUMNS)+64)
        fields = dict(zip(COLUMNS, sample[:len(COLUMNS)], strict=True))
        base, opened = bytes(sample[-64:-32]).hex(), bytes(sample[-32:]).hex()
        ports.check((base, opened) == (reference["pageHistory"][0], reference["pageHistory"][-1]),
                    f"Different idle or opening page in {key}")
        ports.check((fields["role"], fields["patch"], fields["changed"], fields["bodyX"])
                    == (role, reference["request"]["selector"], reference["againstIdle"], actor["centerX"]-4352),
                    f"Different role, selector, page size or X in {key}")
        ports.check(0 <= fields["full"] < fields["active"] < fields["choice"] <= fields["stop"]
                    and fields["fighting"] in (0, 1) and fields["selected"] == 0, "Invalid controller timeline")
        before = int(ending != "at")*(1+fields["patch"])
        ports.check(fields["before"] == before and fields["after"] == 0, "Recheck the supplied wrapper policy")
        if ending == "normal":
            ports.check(fields["close"] == closing["request"]["selector"] and fields["fighting"]
                        and 0 < fields["shot"] < fields["stop"], "Expected ordinary closure")
        else:
            ports.check(fields["close"] == fields["shot"] == -1 and not fields["fighting"],
                        "Expected an interrupted attack")
        native_elapsed = final["visit"]-reference["visit"]
        host_elapsed = fields["stop"]-fields["choice"]
        summary[key] = dict(
            nativeChoice=reference["visit"], controllerChoice=fields["choice"],
            nativeElapsed=native_elapsed, controllerElapsed=host_elapsed,
            selector=final["request"]["selector"], controllerClose=fields["close"],
            openedBeforeCleanup=ending != "at", sameOpeningAndIdle=True, fields=fields,
            nativeWordsLeft=final["againstIdle"], finalMatchesIdlePolicy=final["pageHistory"][-1] == base)
    return summary



def describe(results):
    rows = []
    for role in range(1, 6):
        normal, hit = [results[f"kurageil_{role}_{label}"] for label in ("normal", "after")]
        record = normal["fields"]
        rows.append(f"| {role} | {record['patch']} | {record['changed']} | {record['shot']-record['choice']} "
                    f"| {normal['nativeElapsed']} / {normal['controllerElapsed']} | {normal['selector']} "
                    f"| {hit['selector']} | {hit['nativeWordsLeft']} |")
    return """# X3 Volt Kurageil · closing the selected port

The [CPU experiment](../native-kurageil-ports/README.md) runs the actor and
the relocated interrupt reader. The [.NET test](../../../tools/parity/native_kurageil_cleanup.py)
calls the production `VoltKurageilControl` with the same target offsets.
[The display experiment](../native-kurageil-display/README.md) checks one
controlled hit and one VRAM intervention in the original game.

| Role | Open | Words changed | Controller shot at + | Normal close + CPU / controller | Normal ID | Defeat ID | Native words left after later hit |
|---:|---:|---:|---:|---:|---:|---:|---:|
""" + "\n".join(rows) + """

## Compared inputs

- Both tests keep X at chamber coordinates (256,431) until choice,
  then supply a fixed offset from the boss. The managed controller
  starts in Approach, fills on 64, activates on 66 and selects on 96.
  The CPU walk includes initialization of the five children. Its
  corresponding visits are 66, 68 and 98. Compare relative to the
  choice. This is a difference in fixture starting points.
- `BackgroundPages` gets a full 2,048-byte idle page from stream C1 and
  the original directory with its ten lists. SHA-256 of the idle and
  selected open pages matches the CPU projection in every trial.
  All five ordinary closures reach idle. Both lower ports receive an
  explicit return on +160. The shot field is the first controller
  request and excludes the subsequent life of a projectile.
- For the three interrupted cases, the CPU receives a lethal pellet
  on selection, on +1 or on +2. The controller receives `Defeat()`
  just after `Advance` at the matched relative point. No collision
  routine or framebuffer is executed in that test. The controller
  clears its selected role. The fixture models the wrapper's animation
  choice from `VoltKurageil.OnDying` as page zero. The fields `before`
  and `after` track that supplied page policy. The two source files
  have separate receipts in [comparison.json](comparison.json).
- On the selection visit the CPU skips opening, so the final page
  agrees even if the controller has returned an opening selector.
  For a later hit on role 5, selector 6 targets the upper-right port.
  Its six runs leave the already open lower-right page unchanged.
  The only differences in final page content occur on role 5 at +1
  and +2. Retain an explicit check for a published opening before
  using this finding in the engine.

## Regeneration

[Managed samples](managed.csv) contain the case label, then
`""" + ", ".join(COLUMNS) + """`, then 32 decimal digest bytes for
the idle page and 32 for the opening page. Each word is serialized
little-endian. A missing controller event uses -1. The final X is
chamber-relative. The native selector and relative times appear in
the JSON outcomes.

Regenerate the CPU report first. Run `tools/parity/native_kurageil_cleanup.py`
to check the archived comparison. Add `--compare-managed` to take fresh
measurements with .NET and the pinned private X3 image. Use `--write` only
with a fresh comparison, after reviewing the wrapper if its inputs changed.
"""


def documents(data, managed, hashes=None):
    summary = analyze(data, managed)
    return visits.pack(("X3",), FILES, CASES, managed, summary, describe(summary), hashes)


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
