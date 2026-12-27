"""Contrast inclusive CPU edges, the common entity query and game-specific buster tests."""
import json
from pathlib import Path
import sys

import annotated_routines as asm
from native_probe import C, Probe
import native_visit_reports as visits


DEST = asm.ROOT / "docs/parity/native-contact-edges"
GAMES = {
    # Rectangle reader, DBR, standing peer pointer, receiver and peer direct pages.
    "X1": (0x849C0E, 0x86, 0xA552, 0x1628, 0x0BA8),
    "X2": (0x08D865, 0x06, 0xA153, 0x0D18, 0x09D8),
    "X3": (0x04CC5C, 0x06, 0xB404, 0x0D18, 0x09D8),
}
INPUTS = {"X1": "docs/parity/native-x1-contact-boxes/x1.json",
          "X2": "docs/parity/native-x23-contact-boxes/x2.json",
          "X3": "docs/parity/native-x23-contact-boxes/x3.json"}
FILES = (
    "tools/parity/native_contact_edges.py", "tools/parity/native_probe.py", *INPUTS.values(),
    "XSharp/Engine/Entities/Entity.cs", "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs", "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
    "XSharp/Engine/Players/X3BusterControl.cs",
)
FILTER = "FullyQualifiedName~ResearchRectangleBoundaries"
CS_NAME = "ResearchRectangleBoundaries.cs"
CASES = tuple(g.lower()+"_contact_edges" for g in GAMES)
DIRECTIONS = ((-1, 0), (1, 0), (0, -1), (0, 1), (-1, -1), (1, -1), (-1, 1), (1, 1))
FLAGS = (0, 0x40, 0x80, 0xC0)


def descriptors(game):
    """Use only physical boxes with at least one retained original pointer store."""
    src = asm.read_note(asm.ROOT/INPUTS[game])
    if src["game"] != game or src["romSha1"] != asm.REVISIONS[game]:
        raise ValueError("Mismatched source revision")
    if len(src["boxes"]) != src["descriptorCount"] or not src["boxes"]:
        raise ValueError("Incomplete box list")
    previous = 0
    for item, region in zip(src["boxes"], src["ranges"], strict=True):
        address = asm.address(item["at"])
        if (region["address"] != asm.label(address) or region["length"] != 4
                or not item["witnesses"] or address <= previous):
            raise ValueError("Invalid box ordering or missing witness")
        previous = address
        yield (address, item["x"], item["y"], item["halfWidth"], item["halfHeight"])


def fixture():
    values = {case: list(descriptors(game)) for game, case in zip(GAMES, CASES, strict=True)}
    return r'''using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class ResearchRectangleBoundaries
{
    private sealed class Target : Entity
    {
        private readonly Box shape;
        public Target(Box shape) { this.shape = shape; }
        protected override Box GetHitbox() => shape;
        public override Box Hitbox => shape;
        public bool Contact(Target other) => CheckTouching(other);
    }

    [Fact]
    public void CompareEdgesUsingActualBoxQueries()
    {
        var samples = JsonSerializer.Deserialize<Dictionary<string, int[][]>>(
            @"__VALUES__")!;
        var directions = new (int sx, int sy)[] {
            (-1,0), (1,0), (0,-1), (0,1), (-1,-1), (1,-1), (-1,1), (1,1)
        };
        foreach (var (key, rows) in samples)
        {
            int game = key[1] - '0';
            var observed = new List<int[]>();
            foreach (var row in rows)
            foreach (int f in new int[] { 0, 64, 128, 192 })
            {
                int dx = (f & 64) != 0 ? -row[1] : row[1];
                int dy = game == 3 && (f & 128) != 0 ? -row[2] : row[2];
                int x = 256 + dx, y = 256 + dy;
                var body = new Box(new Vector(x + 0.75, y + 0.25),
                    new Vector(-row[3],-row[4]), new Vector(row[3],row[4]));
                var current = new Target(body);
                int bit = 1, common = 0, direct = 0, swapped = 0, buster = 0;
                foreach (int d in new int[] { -1, 0, 1 })
                foreach (var (sx, sy) in directions)
                {
                    int px = x + sx*(row[3] + 6 + d), py = y + sy*(row[4] + 14 + d);
                    var player = new Box(new Vector(px + 0.125, py + 0.875),
                        new Vector(-6,-14), new Vector(6,14));
                    var peer = new Target(player);
                    if (current.Contact(peer)) common |= bit;
                    if (current.IntersectsHitboxes(peer)) direct |= bit;
                    if (peer.IntersectsHitboxes(current)) swapped |= bit;
                    if (game == 2 && X2BusterControl.Intersects(body, player)) buster |= bit;
                    if (game == 3 && X3BusterControl.Intersects(body, player)) buster |= bit;
                    bit <<= 1;
                }
                observed.Add(new[] { observed.Count, row[0], f, x, y, common, direct,
                                     swapped, game == 1 ? -1 : buster });
            }
            File.WriteAllText(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!,
                                           key + ".json"), JsonSerializer.Serialize(observed));
        }
    }
}
'''.replace("__VALUES__", json.dumps(values, separators=(",", ":")).replace('"', '""'))


FIXTURE = fixture()


def native_game(game):
    start, bank, standing, receiver, peer = GAMES[game]
    image = asm.load_game(game)
    if asm.read(image, (bank << 16) + standing, 4) != bytes((0, 255, 6, 14)):
        raise ValueError("Unexpected standing descriptor")
    rows = []
    for address, bx, by, w, h in descriptors(game):
        if (asm.read(image, address, 4) != bytes((bx & 255, by & 255, w, h))
                or address >> 16 != bank or not (0 < w <= 249 and 0 < h <= 241)):
            raise ValueError("Descriptor or extent outside the reviewed sweep")
        for flags in FLAGS:
            p = Probe(image, db=bank, d=receiver, x=peer, ix=16)
            # Low fractions deliberately differ. The reader loads integer words.
            p.put(receiver+4, 192)
            p.put(receiver+5, 256, 2)
            p.put(receiver+7, 64)
            p.put(receiver+8, 256, 2)
            p.put(receiver+17, flags)
            p.put(receiver+32, address & 65535, 2)
            p.put(peer+32, standing, 2)
            p.put(peer+4, 32)
            p.put(peer+7, 224)
            x = 256 + (-bx if flags & 0x40 else bx)
            y = 256 + (-by if game == "X3" and flags & 0x80 else by)
            bit, hits = 1, 0
            for d in (-1, 0, 1):
                for sx, sy in DIRECTIONS:
                    p.put(peer+5, x + sx*(w+6+d), 2)
                    p.put(peer+8, y + sy*(h+14+d) + 1, 2)
                    p.run(start)
                    if p.p & C:
                        hits |= bit
                    bit <<= 1
            rows.append([len(rows), address, flags, x, y, hits])
    return rows


def native():
    return {name: native_game(g) for g, name in zip(GAMES, CASES, strict=True)}


def contrasts(samples, observed):
    if set(samples) != set(CASES) or set(observed) != set(CASES):
        raise ValueError("Incomplete cross-game comparison")
    summary = {}
    for game, key in zip(GAMES, CASES, strict=True):
        count = len(FLAGS)*len(tuple(descriptors(game)))
        cpu = visits.require_visits(samples[key], count, 6, first=0)
        engine = visits.require_visits(observed[key], count, 9, first=0)
        result = dict(positions=24*count, testedBoxes=count//len(FLAGS))
        names = ["touch", "intersects", "swapped"]
        if game != "X1":
            names.append("buster")
        for column, method in enumerate(names, 5):
            differences = [0]*3
            first = None
            for native_row, managed_row in zip(cpu, engine, strict=True):
                if native_row[:5] != managed_row[:5] or (game == "X1" and managed_row[-1] != -1):
                    raise ValueError("Inconsistent box, selector, center or query")
                if not all(0 <= v < 1 << 24 for v in (native_row[5], managed_row[column])):
                    raise ValueError("Invalid result bitfield")
                diff = native_row[5] ^ managed_row[column]
                if diff and first is None:
                    i = (diff & -diff).bit_length()-1
                    first = dict(address=asm.label(native_row[1]), flags=native_row[2],
                                 direction=list(DIRECTIONS[i % 8]), offset=i//8-1,
                                 native=(native_row[5] >> i) & 1, managed=(managed_row[column] >> i) & 1)
                for i in range(3):
                    differences[i] += ((diff >> (8*i)) & 255).bit_count()
            result[method] = dict(inside=differences[0], edge=differences[1], outside=differences[2], first=first)
        summary[game] = result
    return summary


def documents(samples, measured, hashes=None):
    summary = contrasts(samples, measured)
    total = sum(row["positions"] for row in summary.values())
    lines = [
        "# Inclusive rectangle boundaries in three original readers",
        "",
        f"Compare {total:,} pairs of supplied single rectangles. The [X1 stores](../native-x1-contact-boxes/README.md), "
        "[X2 stores](../native-x23-contact-boxes/x2.md) and [X3 stores](../native-x23-contact-boxes/x3.md) "
        "establish the descriptor addresses. The sweeps then inject each address directly. "
        "This second experiment cannot add a range, prove a spawn or certify the collision route for a particular actor.",
        "",
        "## Differences from carry at return",
        "",
        "The three count columns give mismatches for each method. Calls with the same positions are kept separate. "
        "Do not add their counts together. Each box appears with four combinations of bits 6 and 7 and eight directions.",
        "",
        "| Game | Boxes | Comparisons per method | XSharp query | One pixel inside | Exact edge or corner | One pixel outside |",
        "| --- | ---: | ---: | --- | ---: | ---: | ---: |",
    ]
    methods = {"touch": "Entity.CheckTouching (BOX)", "intersects": "Entity.IntersectsHitboxes",
               "swapped": "IntersectsHitboxes, reversed", "buster": "BusterControl.Intersects"}
    for game, result in summary.items():
        for code, title in methods.items():
            if code not in result:
                continue
            row = result[code]
            lines.append(f"| {game} | {result['testedBoxes']} | {result['positions']:,} | `{title}` "
                         f"| {row['inside']:,} | {row['edge']:,} | {row['outside']:,} |")
    lines.extend([
        "",
        "## Reproduction and scope",
        "",
        "The CPU fixture enters with M8/X16 and supplies the peer through X. The current slot has base "
        "(256.75,256.25), and the standing peer has center shift (0,−1), half extents (6,14) "
        "and fractional coordinates (0.125,0.875). The descriptor's signed X offset follows bit 6. "
        "Only X3 mirrors the vertical shift with bit 7. In both fixtures centers are supplied after "
        "the documented orientation transform. This isolates comparison from actor-specific box construction.",
        "",
        "| Game | Reader | DBR | Current D | Peer X | Peer descriptor |",
        "| --- | --- | --- | --- | --- | --- |",
    ])
    for g, (pc, bank, standing, current, peer) in GAMES.items():
        lines.append(f"| {g} | `{asm.label(pc)}` | `{bank:02X}` | `{current:04X}` | `{peer:04X}` | `{standing:04X}` |")
    lines.extend([
        "",
        "For example, set the X1 receiver pointer to $CB29. Its center has no shift and its half extents are (8,8). "
        "With peer integer Y=257 and X=269,270,271 the CPU returns carry 1,1,0. At X=270 the horizontal "
        "depth is +1. This is a useful boundary for a route that reaches the same pointer pair.",
        "",
        "The C# fixture supplies world boxes to a minimal Entity with one part. It calls the actual "
        "CheckTouching and IntersectsHitboxes methods, including the reversed query. The common path floors "
        "box origins and uses the default sides of Box.IsOverlaping. The X2 and X3 buster helpers use explicit "
        "inclusive extrema. No equivalent X1 helper is substituted. No damage, graphics, motion, room "
        "admission or frame scheduling is exercised. Verify the effective route and the convention used "
        "to construct each box before changing an engine-wide overlap rule.",
        "",
        "## Files",
        "",
        "In [native.csv](native.csv), columns after the case are zero-based row, SNES address as a decimal "
        "integer, orientation byte, center X, center Y and the carry mask. [managed.csv](managed.csv) "
        "has the same first five numeric fields and then masks for CheckTouching, IntersectsHitboxes, "
        "reversed IntersectsHitboxes and the game's buster helper (−1 for X1).",
        "",
        "Bits 0..7 are one pixel inside, 8..15 exactly at the combined half extents, and 16..23 one pixel "
        "outside. Within each octet the order is left, right, up, down, upper left, upper right, lower left "
        "and lower right. The diagonal directions move both coordinates. The index of the first difference "
        "and its direction are recorded in [comparison.json](comparison.json).",
        "",
        "Regenerate with the three pinned USA cartridges, Python 3.14 and .NET 9.",
        "",
        "```sh",
        "python -B tools/parity/native_contact_edges.py --compare-managed --write",
        "python -B tools/parity/native_contact_edges.py",
        "```",
    ])
    docs = visits.pack(GAMES, FILES, CASES, measured, summary, "\n".join(lines), hashes)
    docs["native.csv"] = visits.table(("case", "row", "address", "flags", "x", "y", "carry"),
                                       ([name, *row] for name in CASES for row in samples[name]))
    return docs


if __name__ == "__main__":
    visits.command(sys.modules[__name__])
