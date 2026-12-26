"""Compare X1 event-created platforms and the mounted Flamer controller with .NET 9."""
import argparse
from hashlib import sha256
import json
from pathlib import Path
import re

import annotated_routines as asm
from native_managed_fixture import run_fixture
from test_x1_crossing_platforms import GROUPS, platform_traces, points, reentry_trace
from test_x1_flamer_handoff import chain_trace

DEST = asm.ROOT / "docs/parity/native-x1-platforms"
FILES = (
    "XSharp/Engine/Entities/Objects/PathPlatform.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp.Enemies.X1/Enemies/Functional/Flamer.cs",
    "XSharp.Enemies.X1/Enemies/Functional/FlamerFlame.cs",
    "XSharp.Enemies.X1/Enemies/Functional/FlamerMotion.cs",
    "XSharp.Enemies.X1/Assets/Enemies/Flamer.animations.json",
    "XSharp.Tests/PathPlatformTests.cs",
    "XSharp.Tests/FlamerTests.cs",
    "tools/levels/hooks/x1_crossings.py",
    "tools/parity/native_managed_fixture.py",
)
PRIOR = (0, 1, 7)
FACING = {"left": 1900, "right": 2032}

FIXTURE = r'''
using System.Text.Json;
using System.Reflection;
using Moq;
using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.World;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Util;
using Xunit;

namespace XSharp.Tests;

public sealed class NativePlatformComparisonTests
{
    private sealed record PathQuery(int X, int Y, string Route, int Start, int Initial, int Offset, int Height, int Count);

    private static int[][] PathPositions(PathQuery query, int? restart)
    {
        var previous = BaseEngine.Engine;
        var engine = new Mock<BaseEngine>().Object;
        void Field(string name, object value) =>
            typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, value);
        void Start(Entity e) => typeof(BaseEngine)
            .GetMethod("CompleteEntitySpawn", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, [e]);
        try
        {
            typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, engine);
            typeof(BaseEngine).GetProperty("Entities")!.SetValue(engine, new EntityFactory());
            typeof(BaseEngine).GetProperty("RNG")!.SetValue(engine, new RNG(1));
            typeof(BaseEngine).GetProperty("World")!.SetValue(engine, new World(12, 16));
            Field("precachedPalettesByName", new Dictionary<string, int>());
            Field("precachedPalettes", new List<Palette> { null! });
            Field("spriteSheetsByName", new Dictionary<string, int>());
            Field("spriteSheets", new List<SpriteSheet>());
            foreach (var name in new[] { "spawnedEntities", "removedEntities", "aliveEntities" })
                Field(name, new EntitySet<Entity>());
            Field("partition", new Partition<Entity>(new Box(0, 0, 4096, 3072), 16, 12));
            Field("sprites", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS).Select(_ => new List<Sprite>()).ToArray());
            Field("huds", Enumerable.Range(0, Consts.NUM_SPRITE_LAYERS)
                .Select(_ => new List<XSharp.Engine.Entities.HUD.HUD>()).ToArray());
            var actions = new Dictionary<string, PrecacheAction>();
            foreach (var t in new[] { typeof(Camera), typeof(Player), typeof(PathPlatformPoint), typeof(PathPlatform) })
                actions[t.AssemblyQualifiedName!] = new PrecacheAction(t) { Called = true };
            Field("precacheActions", actions);
            Camera camera = engine.Entities.Create<Camera>(new { Width = (FixedSingle)256, Height = (FixedSingle)224 });
            Field("camera", engine.Entities.GetReferenceTo(camera));
            engine.Camera.SetOrigin(128, 128, false);
            Player player = engine.Entities.Create<Player>(new { Origin = new Vector(150, 100), CheckTouchingEntities = false });
            player.Alive = true;
            player.Health = 32;
            Field("player", engine.Entities.GetReferenceTo(player));
            var point = engine.Entities.Create<PathPlatformPoint>(new
            {
                Origin = new Vector(query.X, query.Y), query.Route,
                StartSegment = query.Start, InitialFrames = query.Initial,
                DeckOffset = query.Offset, DeckHalfHeight = query.Height
            }).Target;
            point.Spawn();
            Start(point);
            PathPlatform StartChild()
            {
                point.StartPath();
                point.StartPath();
                var child = Assert.Single(engine.Entities.OfType<PathPlatform>());
                Start(child);
                return child;
            }
            var platform = StartChild();
            void Visit()
            {
                platform.PreThink();
                platform.DoFrame();
                platform.PostThink();
            }
            if (restart is int prior)
            {
                for (int i = 0; i < prior; i++) Visit();
                point.StopPath();
                Assert.True(platform.MarkedToRemove);
                typeof(BaseEngine).GetMethod("RemoveEntity", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .Invoke(engine, [platform, false]);
                platform = StartChild();
            }
            var rows = new List<int[]>();
            for (int i = 0; i <= query.Count; i++)
            {
                if (i > 0) Visit();
                rows.Add([platform.Origin.X.RawValue >> 8, platform.Origin.Y.RawValue >> 8]);
            }
            return rows.ToArray();
        }
        finally
        {
            typeof(BaseEngine).GetProperty("Engine")!.SetValue(null, previous);
        }
    }

    private static object[] Chain(int[][] carrier, int x, int y)
    {
        var body = new FlamerMotion((0,0), Direction.LEFT, true);
        var links = new List<FlamerFlameMotion>();
        bool Emit(byte part, byte distance, Direction facing)
        {
            links.Add(new FlamerFlameMotion(part, distance, facing));
            return true;
        }
        var rows = new List<object>();
        for (int i = 0; i < carrier.Length; i++)
        {
            if (i > 0)
            {
                int oldCount = links.Count;
                body.Advance(body.Origin, (x,y), Emit, (carrier[i][0], carrier[i][1]));
                for (int j = 0; j < oldCount; j++)
                    links[j].Advance(body, true, Emit);
            }
            rows.Add(new
            {
                body = new int[] { body.Mode, body.Wait, body.Origin.X.Floor(), body.Origin.Y.Floor(),
                                   body.History(0), body.History(1), body.History(2), body.History(3) },
                links = links.Where(q => !q.Finished).Select(q => new int[]
                    { q.Part, q.Mode, q.Wait, q.Distance, q.Origin.X.Floor(), q.Origin.Y.Floor() }).ToArray()
            });
        }
        return rows.ToArray();
    }

    [Fact]
    public void ResearchNativePlatforms()
    {
        var queries = JsonSerializer.Deserialize<PathQuery[]>("""__PATHS__""")!;
        var positions = queries.Select(q => PathPositions(q, null)).ToArray();
        var prior = new[] { 0, 1, 7 };
        var reuse = prior.Select(k => PathPositions(queries[22] with { Count = 120 }, k)).ToArray();
        var carrier = positions[21].Skip(10).Take(95).Select(p => new[] { p[0] >> 8, p[1] >> 8 }).ToArray();
        var left = Chain(carrier, 1900, 695);
        var right = Chain(carrier, 2032, 695);
        var result = new { positions, reuse, left, right };
        var dir = Environment.GetEnvironmentVariable("XSHARP_RESEARCH_RESULTS")!;
        File.WriteAllText(Path.Combine(dir, "platforms.json"), JsonSerializer.Serialize(result));
    }
}
'''


def source():
    queries = []
    for group in GROUPS.values():
        for point in points(group):
            origin = point["origin"]
            if not re.fullmatch(r"[0-9.,;x+-]+", point["Route"]):
                raise ValueError("Unexpected route syntax")
            queries.append(dict(X=origin["x"], Y=origin["y"], Route=point["Route"], Start=point["StartSegment"],
                                Initial=point.get("InitialFrames", 0), Offset=point.get("DeckOffset", -5),
                                Height=point.get("DeckHalfHeight", 5), Count=group.visits))
    if (len(queries) != 32 or (queries[21]["X"], queries[21]["Y"]) != (1968, 728)
            or (queries[22]["X"], queries[22]["Y"]) != (1560, 2048)):
        raise ValueError("Review the carrier and returning platform indices")
    return FIXTURE.lstrip("\n").replace("__PATHS__", json.dumps(queries, separators=(",", ":")))


def managed():
    def collect(root):
        return json.loads((root / "platforms.json").read_text(encoding="utf-8"))
    return run_fixture({"NativePlatformComparisonTests.cs": source()},
                       "FullyQualifiedName~ResearchNativePlatforms", collect, enemy_definitions=True)


def native(image):
    tracks = [track for selector in GROUPS for track in platform_traces(image, selector)]
    reentry = [[row[:2] for row in reentry_trace(image, k, 120)] for k in PRIOR]
    data = dict(positions=tracks, reuse=reentry)
    for name, x in FACING.items():
        frames = chain_trace(image, player=(x, 695))
        if [row["carrier"] for row in frames] != [[x // 256, y // 256] for x, y in tracks[21][10:105]]:
            raise ValueError("Mounted carrier differs from the platform trace")
        data[name] = [dict(body=r["body"], links=r["links"]) for r in frames]
    return data


def encode(rows):
    """Keep the initial position followed by runs of identical displacements, losslessly."""
    start = list(rows[0])
    runs = []
    for (x0, y0), (x, y) in zip(rows, rows[1:]):
        step = [x - x0, y - y0]
        if not runs or runs[-1][:2] != step:
            runs.append(step + [1])
        else:
            runs[-1][2] += 1
    return dict(start=start, steps=runs)


def decode(record, visits):
    x, y = record["start"]
    result = [[x, y]]
    for dx, dy, count in record["steps"]:
        if any(type(v) is not int for v in (dx, dy, count)) or not 1 <= count <= visits - len(result) + 1:
            raise ValueError("Invalid displacement run length or value")
        for _ in range(count):
            x += dx
            y += dy
            result.append([x, y])
    if len(result) != visits + 1:
        raise ValueError("Displacement runs do not account for every visit")
    return result


def _packed(result):
    data = {name: [encode(rows) for rows in result[name]] for name in ("positions", "reuse")}
    for key in FACING:
        data[key] = [r["body"] + [v for link in r["links"] for v in link] for r in result[key]]
    return data


def _unpacked(records):
    counts = [g.visits for g in GROUPS.values() for _ in g.selectors]
    result = dict(positions=[decode(r, n) for r, n in zip(records["positions"], counts, strict=True)],
                  reuse=[decode(r, 120) for r in records["reuse"]])
    for key in FACING:
        result[key] = []
        for row in records[key]:
            if len(row) not in (8, 14, 20, 26, 32):
                raise ValueError("Unexpected Flamer record")
            result[key].append(dict(body=row[:8], links=[row[i:i+6] for i in range(8, len(row), 6)]))
    return result


def _changes(left, right):
    return [i for i, (a, b) in enumerate(zip(left, right, strict=True)) if tuple(a) != tuple(b)]


def _restart(steps, left, right):
    def times(rows):
        hold = next(i for i, r in enumerate(rows[1:]) if r[0] == rows[i][0])
        resume = next(i for i, r in enumerate(rows) if i > hold and r[0] < rows[hold][0])
        return [hold, resume]

    changed = _changes(left, right)
    edges = []
    for i, ((x, y), (u, v)) in enumerate(zip(left, right, strict=True)):
        if not edges or edges[-1][1:] != [x - u, y - v]:
            edges.append([i, x - u, y - v])
    return dict(prior=steps, changed=len(changed), native=times(left), managed=times(right), deltas=edges)


def _hashes():
    files = {name: asm.ROOT / name for name in FILES}
    for name in ("native_x1_platform_comparison.py", "test_x1_crossing_platforms.py", "test_x1_flamer_handoff.py"):
        files["tools/parity/" + name] = Path(__file__).with_name(name)
    return {name: sha256(file.read_bytes()).hexdigest() for name, file in files.items()}


def report(expected, measured):
    receipt = _packed(measured)
    if _unpacked(receipt) != measured:
        raise ValueError("Managed results changed during compression")
    groups, i = [], 0
    for selector, group in GROUPS.items():
        changed = []
        for slot, param in enumerate(group.selectors):
            visits = _changes(expected["positions"][i], measured["positions"][i])
            if visits:
                changed.append(dict(slot=slot, parameter=f"{param:02X}", visits=visits))
            i += 1
        groups.append(dict(selector=f"{selector:02X}", stage=group.stage, count=len(group.selectors),
                           visits=group.visits, differences=changed))
    if i != len(expected["positions"]):
        raise ValueError("Unexpected platform population")
    reuse = [_restart(before, a, b) for before, a, b in zip(PRIOR, expected["reuse"], measured["reuse"], strict=True)]
    chains = []
    for key in FACING:
        count = len(expected[key])
        deltas = [i for i, (a, b) in enumerate(zip(expected[key], measured[key], strict=True)) if a != b]
        chains.append(dict(direction=key, samples=count, differences=deltas))
    return dict(schemaVersion=1, game="X1", romSha1=asm.REVISIONS["X1"], hashes=_hashes(),
                fixtureSha256=sha256(source().encode()).hexdigest(), groups=groups, reentry=reuse, chains=chains,
                observed=receipt)


def recorded(image):
    data = json.loads((DEST / "comparison.json").read_text(encoding="utf-8"))
    if data["hashes"] != _hashes() or data["fixtureSha256"] != sha256(source().encode()).hexdigest():
        raise ValueError("Platform comparison inputs changed. Recheck the managed run.")
    return report(native(image), _unpacked(data["observed"]))


def documents(data):
    lines = [
        "# X1 moving platforms and the mounted Flamer", "",
        "These measurements start at the type 2 event `04` controller at `81:F91A`. The placement "
        "directory supplies the crossing coordinate and parameter. The player samples the integer "
        "positions immediately below and at the boundary. The ordinary item pass at `80:D2F4` "
        "runs from initialization through all visits below. The camera and player are held near "
        "the gate for the trajectory runs. No global frame duration, natural spawn order or rider "
        "response is assumed.", "",
        "## Initial paths", "",
        "Each .NET 9 case creates a `PathPlatformPoint` from the package origin, route, start phase, "
        "initial time and deck fields. It calls `StartPath` twice to test idempotence and requires a "
        "single child. It completes the spawn and calls `PreThink`, `DoFrame` and `PostThink` on "
        "that child. A mock engine and empty world isolate motion. The comparison uses the full "
        "coordinate pair in 1/256-pixel units after initialization and after each movement visit.", "",
        "| Stage | Item | Instances | Visits each | Changed paths |",
        "| ---: | --- | ---: | ---: | ---: |",
    ]
    for r in data["groups"]:
        lines.append(f"| {r['stage']} | `{r['selector']}` | {r['count']} | {r['visits']} | {len(r['differences'])} |")
    lines.extend([
        "", "All 32 starts and 18,992 subsequent positions agree. The result includes the extra "
        "stage 5 lift with selector `0B` at (728,2). The ROM fetches its X through the first Y "
        "record, its anchor from the next two bytes and its offset from the first phase. The "
        "controller starts downward with 62 visits to its initial endpoint. This proves the "
        "allocated state and motion under the test inputs. Its visibility in gameplay is open.", "",
        "## Re-entering the first fortress group", "",
        "In stage 9, event 11 at X=1024 creates item `13`. After the given number of movement "
        "visits the player goes to X=1023 and returns to 1024. The ROM removes all seven headers "
        "and reallocates the same slots, with no intervening activity. XSharp stops the point's "
        "child, completes its removal, then calls `StartPath` again. Visit zero is the new "
        "initialization. The endpoint visit is the last rightward movement. Resume is the first "
        "movement to the left after 64 stationary visits.", "",
        "| Prior visits | Native endpoint / resume | XSharp endpoint / resume | Different samples out of 121 |",
        "| ---: | ---: | ---: | ---: |",
    ])
    for r in data["reentry"]:
        lines.append(f"| {r['prior']} | {r['native'][0]} / {r['native'][1]} | "
                     f"{r['managed'][0]} / {r['managed'][1]} | {r['changed']} |")
    lines.extend([
        "", "The removal at `81:FB98` clears only bytes 0–3. The new actor rewrites integer X and "
        "retains the fraction in `+04`. With seven prior visits, slot `1628` keeps 224 subpixels "
        "and reaches 1616 on visit 49. The fresh managed child starts on 1560 exactly and reaches "
        "1616.25 on visit 50. Native X minus managed X is +224 subpixels on visits 0–49, −64 on "
        "50–113 and −352 on 114–120. The one-visit control keeps 32 subpixels without changing "
        "the hold timing. The zero-visit control agrees throughout. Recording the live lifetime of "
        "the trigger, item occupancy and reuse frequency would determine the gameplay impact.", "",
        "## Flamer handoff", "",
        "The carrier cases use stage 5 event 41, then execute `80:D25A` through both ordinary "
        "passes, stopping at `80:D274`. The camera starts at (1648,640) for ten visits. On "
        "return to (1728,640), the carrier in `1838` requests a mounted body. Visit zero is "
        "the first admitted sweep. The body in `0E68` still has the empty slot's zero origin. "
        "On visit 1 it follows the lift at Y−19. At camera X=1729, carrier `1808` already "
        "qualifies earlier in slot order and wins the only body opportunity.", "",
        "For the paired comparison the player is at (1900,695) or (2032,695). The managed "
        "fixture explicitly supplies a mounted `FlamerMotion` with the same zero origin. "
        "It passes the moving carrier coordinates measured from the matching managed platform "
        "and advances each `FlamerFlameMotion` starting one visit after construction. The ROM "
        "initializes each new link in a later slot in the same sweep. The comparison covers "
        "95 samples per direction. The body, four Y history words and all live link records "
        "agree. The links initialize on visits 4, 5, 21 and 37. The fourth finishes extending "
        "on 53. All fade on 83 and are absent on 94.", "",
        "The fixture supplies the owner explicitly and allows successful emissions. It does "
        "not test managed carrier creation, actor scheduling or a full enemy pool. The native "
        "tests separately check exhaustion, an existing link blocking a body, and the successor "
        "request before owner validation. A zero health byte alone does not invalidate the "
        "owner at `83:E13B`. The managed wrapper also checks health when determining the "
        "owner-alive argument. Live removal order remains a separate question.", "",
        "## Reproduction", "",
        "With the pinned X1 image configured, run `python tools/parity/native_x1_platform_comparison.py`. "
        "The default checks the source fingerprints and repeats the ROM probes against "
        "[recorded .NET observations](comparison.json). Use `--compare-managed` for a fresh "
        "temporary tracked-source build and add `--write` to regenerate after review. The first "
        "measurement used the same fixture source in a reduced xUnit project with assemblies "
        "from that build and the enemy metadata enabled.", "",
        "In `observed`, each trajectory stores the initial X and Y and triples of X step, Y step "
        "and repeat count in subpixel units. `reentry.deltas` gives the first visit of each "
        "constant difference and the two signed differences. Each Flamer row stores body mode, "
        "wait, X, Y and four Y history words. Each following sextet stores part, mode, wait, "
        "distance, X and Y in creation order. Flamer positions are integer pixels. All stage "
        "and event numbers use decimal. Item IDs and addresses use hexadecimal.", "",
        "Canonical notes are `x1-pool-f336-0e`, `x1-actor-flamer`, `x1-pool-f336-13` and "
        "`x1-pool-f336-14`.",
    ])
    text = json.dumps(data, indent=2)
    text = re.sub(r"\[\s*-?\d+(?:,\s*-?\d+)*\s*\]", lambda m: json.dumps(json.loads(m.group())), text)
    return {"README.md": "\n".join(lines) + "\n", "comparison.json": text + "\n"}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--compare-managed", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.write and not args.compare_managed:
        parser.error("Writing requires a fresh managed comparison")
    image = asm.load_game("X1")
    data = report(native(image), managed()) if args.compare_managed else recorded(image)
    asm.verify(documents(data), DEST, args.write)
    print("Verified X1 platform and mounted Flamer samples.")


if __name__ == "__main__":
    main()
