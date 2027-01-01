"""B206. Paired Wire Sponge apertures, native terrain probes and package controls."""
import argparse
from hashlib import sha256
from io import BytesIO
import json
from pathlib import Path
from zipfile import ZipFile

import annotated_routines as asm
from linux_movie_audit import require
from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
import native_layouts as layouts
from native_probe import Probe
from test_x2_bank01_pickups import foreground
from test_x2_bank08_spikes import prepare
from test_x2_slidame_contact import fork, Watch

DEST = asm.ROOT / "docs/parity/cloud-reviews/b206-sponge-pipe"
PACKAGE = layouts.LEVELS / "X2" / "02.xlevel"
SHA = "843cdae02d1f3ea4d1a2e187ed566a4bd336ef58517d1203f1bd548eea0fe6c9"
REVISION = "ce0f310a6cdcdf87e155493f6df2f85840e8997f"
SOURCES = ("XSharp.Tests/LadderGapPhysicsTests.cs", "XSharp.Tests/X2FallCornerContactTests.cs",
           "XSharp/Engine/Entities/Player.cs", "XSharp/Engine/World/Layout.cs", "XSharp/Engine/IO/LevelPackage.cs",
           "XSharp/Engine/BaseEngine.cs", "XSharp.Enemies.X2/X2WeatherHelper.cs",
           "XSharp/Engine/Entities/IX2WeatherSource.cs")
TOPS = (592, 720)
STRIP = (0x158, 0x159, 0x096, 0x097, 0x095, 0x095, 0x14E, 0x14F)
INPUTS = [(top, x, before, fraction) for top in TOPS for before in (top-18, top-17)
          for fraction in (0, 255) for x in range(1880, 1992)]


def digest(rows):
    return sha256(json.dumps(rows, separators=(",", ":")).encode("ascii")).hexdigest()


def packaged():
    raw = PACKAGE.read_bytes()
    require(sha256(raw).hexdigest() == SHA, "Expected stage 02 from the recorded revision")
    return ZipFile(BytesIO(raw))


def material_check(image):
    spec = layouts.GAMES["X2"]
    addresses = layouts.pointer_rows(image, spec)[2]
    require(addresses[:5] == (0x12810E, 0x12D180, 0x16B3E8, 0x18BAB8, 0x16E757), "Different stage directory")
    fg = layouts.read_layer(layouts.Footprint(image), spec, addresses, False)
    info = fg.layout
    cells = [fg.map_words(i) for i in range(info.count)]

    def at(x, y):
        scene = info.grid[(y >> 8)*info.width+(x >> 8)]
        offset = (y & 240)+((x >> 4) & 15)
        return cells[scene][offset]

    starts = [(x, y) for y in range(0, 256*info.height, 16) for x in range(0, 256*info.width-112, 16)
              if at(x, y) == STRIP[0] and tuple(at(x+16*k, y) for k in range(8)) == STRIP]
    require(starts == [(1872, y) for y in TOPS], "Different aperture count")
    # Both lips must fit inside the same storm-selection interval, the shaft
    # must be clear at the top and X must have two rows of open headroom.
    exposed = []
    for y in range(32, 1024, 16):
        for x in range(1344, 1984, 16):
            if fg.materials[at(x-16, y)] != 59 or fg.materials[at(x, y)]:
                continue
            end = next((k for k in range(x+16, 1985, 16) if fg.materials[at(k, y)]), None)
            if end and fg.materials[at(end, y)] == 59 and not any(
                    fg.materials[at(a, b)] for a in range(x-16, end+16, 16) for b in (y-16, y-32)):
                exposed.append((x-16, y))
    require(exposed == starts, "Other paired supports in the storm interval")
    require((info.width, info.height) == (25, 5), "Different stage dimensions")
    require(all(fg.materials[at(x, y)] == 59 for x in (1696, 1712) for y in (640, 720)),
            "Different enclosed pocket")
    for y in TOPS:
        require(info.grid[(y >> 8)*info.width+7] == 28, "Different scene")
        for dy in (0, 16, 32, 48):
            require([fg.materials[at(x, y+dy)] for x in range(1872, 2000, 16)] == [59]+[0]*6+[59],
                    "Material boundary changed")

    def check(z):
        records = json.loads(z.read("tilemaps/ForegroundTilemap.json"))["maps"]
        tileset = json.loads(z.read("tilesets/ForegroundTileset.json"))["tiles"]
        tiles = {s["id"]: s["data"] for s in tileset}
        layouts.compare_descriptors(records, fg)
        stripe = []
        for y in TOPS:
            for j in range(64):
                inner = []
                for x in range(1888, 1984):
                    cell = records[at(x, y+j)]["cells"][(j >> 3) & 1][(x >> 3) & 1]
                    u = (x & 7) ^ (7 if cell["mirrored"] else 0)
                    v = (j & 7) ^ (7 if cell["flipped"] else 0)
                    require(not cell["upLayer"] and tiles[cell["tile"]][v][u] != 0 and
                            cell["palette"] in (1, 2), "Different cutout or priority")
                    if cell["palette"] == 1:
                        inner.append(x)
                require(inner == list(range(inner[0], inner[-1]+1)), "Non-contiguous palette band")
                stripe.append([inner[0], inner[-1]])
        return stripe

    with packaged() as z:
        read = lambda name: json.loads(z.read(name+".json"))
        layout = next(t for t in read("layouts/layouts") if t["name"] == "ForegroundLayout")
        require(layouts.compare_grid(layout, read("scenes/scenes"), read("blocks/blocks"),
                                     "ForegroundTilemap", fg) == 0, "Unexpected map omission")
        base = check(z)
        paths = {row["path"] for row in read("resources/index") if row["path"]}
        require(len(paths) == 5, "Different snapshot count")
        for name in sorted(paths):
            with ZipFile(BytesIO(z.read(name))) as alternate:
                require(check(alternate) == base, "Different packaged palette bands")
    bands = [[1896, 1975], [1896, 1967], [1904, 1975], [1896, 1975]]
    require(base == [r for r in bands for _ in range(8)]*4, "Unexpected visual bands")
    return bands


def expected(top, x, before, fraction):
    grounded = before+17 == top and (x <= 1893 or x >= 1978)
    return [256*x+fraction, 256*(before+1-int(grounded)), 4*int(grounded)]


def probe(p, x, y, dx, dy, fraction=0, override=8, light=0, face=0):
    q = fork(p)
    prepare(q, x, y, x-dx, y-dy, 0, 0)
    q.put(0x09DC, fraction)
    q.put(0x0A07, override)
    q.put(0x1F53, light)
    q.put(0x09E9, face)
    seen = []
    current = []

    def capture(pc):
        if pc == 0x08D15A:
            current[:] = [(q.byte(0x0A01) ^ 128)-128, q.byte(0x0A02)]
        if pc == 0x08CBC4 and current:
            current.extend((q.x, q.y))
        if pc == 0x08D15D:
            require((q.m, q.ix, q.x) == (8, 16, 0x09D8) and len(current) == 4, "Different sample state")
            seen.append([*current, q.a & 255])
            current.clear()

    q.trace = Watch(capture)
    q.run(0x00CF10, stop={0x00CF21}, limit=4000)
    require(q.pc == 0x00CF21 and 0x08CD5E in q.trace and q.trace.count(0x08D18E) == len(seen),
            "Missed terrain pass")
    row = [256*q.word(0x09DD)+q.byte(0x09DC), 256*q.word(0x09E0)+q.byte(0x09DF), q.byte(0x0A03)]
    return row, seen, q.byte(0x0A05), q.byte(0x0A06)


EDGES = [(top, x, top-17, frac) for top in TOPS for x in (1894, 1978) for frac in range(256)]


def displaced(top, x, before, fraction):
    whole, sub = divmod(256*x+fraction-128, 256)
    return expected(top, whole, before, sub)


# In execution order for a right-hand support reached with wind. The player also
# reads a directional surface before motion. Keep the later material lookup.
LANDMARKS = {
    0x00CEA4: "Enter player update with prior contacts.",
    0x089952: "Read the signed fall speed limit at D+$5F.",
    0x00D928: "Commit velocity after subtracting gravity.",
    0x00D9CC: "Commit fraction and low byte of Y before terrain.",
    0x00CED4: "Scan positive projectiles including the linked helper.",
    0x08FD8D: "Subtract half a pixel from the low word with C set.",
    0x08FD90: "Store the fraction and low byte of X.",
    0x08FD9A: "Store the high byte after propagating borrow.",
    0x00CF12: "Select the player terrain mode with A=$80.",
    0x00CF1A: "Run when $1F2B is clear.",
    0x08CDFD: "Read the signed vertical center, then add the radius.",
    0x08CE12: "Try the center first.",
    0x08CE2A: "Subtract the horizontal radius for the left probe.",
    0x08CE41: "Add the radius for the final right probe.",
    0x08CBB5: "Read the map word at the right edge.",
    0x08CBC4: "Read its material via $16:E757 plus Y.",
    0x08D18E: "Dispatch $3B through X=$0076.",
    0x08D265: "Clear the depth override after flat support.",
    0x08D199: "Write the floor bit to $0A03.",
}


def capture_path(q):
    rows = []
    remaining = iter(LANDMARKS)
    target = next(remaining)

    def capture(pc):
        nonlocal target
        if pc == target:
            ins = asm.decode(q.image, pc, q.m, q.ix)
            rows.append([pc, q.m, q.ix, ins.mnemonic+" "+ins.operand])
            target = next(remaining, None)

    q.trace = Watch(capture)
    return rows


def weather(image, base):
    """Pair the ROM weather selection with a separate occupied projectile pass."""
    candidates, calm, wind = [], [], []
    for top in TOPS:
        for x in (1894, 1978):
            for seed in range(4):
                q = Probe(image, db=6, d=0x1878)
                q.put(0x09D6, seed, 2)
                q.put(0x09DD, x, 2)
                q.put(0x09E0, top-17, 2)
                q.run(0x07FF03)
                require((q.x, q.y, q.byte(0)) == (9, 8+seed, 8), "Different command band")
                candidates.append(q.byte(0))
    route = []
    for top, x, before, fraction in EDGES:
        for mode, rows in ((0, calm), (8, wind)):
            q = fork(base)
            prepare(q, x, before, x, before-1, 0, 0)
            for address, value in ((0x09DC, fraction), (0x0A07, 8), (0x09D8, 1), (0x09D9, 2),
                                   (0x09DA, 8), (0x09DB, 2), (0x09F6, 64), (0x1F53, 3),
                                   (0x1318, 1), (0x1322, 0x19), (0x1878, 1), (0x1882, 0x19),
                                   (0x187A, mode), (0x1879, 2), (0x187B, 4), (0x1E59, 4)):
                q.put(address, value)
            for address, value in ((0x0A37, 0xFA80), (0x09F4, 0xFF40),
                                   (0x134F, 0x1878), (0x1E5D, x-128),
                                   (0x1E60, top-120), (0x1E7A, x-128), (0x1E7C, top-120)):
                q.put(address, value, 2)
            if (top, x, fraction, mode) == (592, 1978, 128, 8):
                route = capture_path(q)
            q.run(0x00CE9F, stop={0x00CF21}, limit=18000)
            require(q.word(0x09F4) == 0xFF00 and q.word(0x09DA) == 0x0208 and q.pc == 0x00CF21
                    and q.trace.index(0x08995A) < q.trace.index(0x00D9CC) < q.trace.index(0x08FD4C)
                    and q.trace.index(0x08FD4C) < q.trace.index(0x00CF10)
                    < q.trace.index(0x08CD5E) and q.trace.count(0x08FD90) == int(bool(mode)),
                    "Projectile and player order changed")
            if mode:
                require(q.trace.index(0x08FD90) < q.trace.index(0x08FD9A) < q.trace.index(0x00CF10),
                        "Missing pre-terrain wind store")
            row = [256*q.word(0x09DD)+q.byte(0x09DC), 256*q.word(0x09E0)+q.byte(0x09DF), q.byte(0x0A03)]
            predict = displaced if mode else expected
            require(row == predict(top, x, before, fraction), "Different wind contact")
            rows.append(row)
    require([r[0] for r in route] == list(LANDMARKS), "Different falling route")
    return dict(route=route, candidates=len(candidates), calm=digest(calm), wind=digest(wind), count=len(wind),
                gains=sum(a[2] < b[2] for a, b in zip(calm, wind, strict=True)),
                losses=sum(a[2] > b[2] for a, b in zip(calm, wind, strict=True)))


def study(image):
    bands = material_check(image)
    require(list(asm.read(image, 0x06A158, 5)) == [0, 255, 6, 17, 8], "Different terrain descriptor")
    for k, target in ((0, 0xD22A), (59, 0xD242)):
        require(int.from_bytes(asm.read(image, 0x08D1AA+2*k, 2), "little") == target, "Changed dispatch")
    base = foreground(image, 2)
    landings, sides, depths, witnesses = [], [], [], []
    for top, x, before, frac in INPUTS:
        row, samples, wall, floor = probe(base, x, before+1, 0, 1, frac)
        require(row == expected(top, x, before, frac) and floor == (59 if row[-1] else 0) and wall == 0,
                f"Landing changed at {x},{before}")
        require([s[0] for s in samples] == [0, -6, 6][:len(samples)] and
                all(s[1] == 16 for s in samples), "Different sample order")
        if before == top-17 and frac == 0 and x in (1893, 1894, 1977, 1978):
            witnesses.append([x, top, samples])
        landings.append(row)
    for top in TOPS:
        for x in (1893, 1894, 1977, 1978):
            step = -1 if x < 1936 else 1
            for y in range(top+18, top+48):
                row, _, wall, _ = probe(base, x, y, step, 0)
                contact = 2 if x == 1893 else 1 if x == 1978 else 0
                require(row == [256*(x-step*int(bool(contact))), 256*y, contact] and wall == (59 if contact else 0),
                        f"Side contact changed at {x},{y}")
                sides.append(row)
            for face in (0, 64):
                for light in (0, 1, 3):
                    for override in (0, 8):
                        for y in range(top-23, top-15):
                            row, samples, _, _ = probe(base, x, y, 0, 1, override=override, light=light, face=face)
                            depth = 16 if override else 22
                            hit = x in (1893, 1978) and y+depth >= top
                            require(row == [256*x, 256*(top-17 if hit else y), 4*int(hit)] and
                                    all(s[1] == depth for s in samples), "Lookahead changed")
                            depths.append(row)
    return dict(weather=weather(image, base), bands=bands, witnesses=witnesses, landing=digest(landings), sides=digest(sides),
                depths=digest(depths), counts=[len(landings), len(sides), len(depths)],
                supported=sum(bool(r[2]) for r in landings))


CONTROL = r"""#nullable disable
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
""" + SYMBOL_CHECK + r"""
_ = hidden;
var fixture = tests.GetType("XSharp.Tests.LadderGapPhysicsTests", true);
var prepare = fixture.GetMethod("X2FallingAtStep", instance);
using var stream = File.OpenRead(Console.ReadLine());
var data = LevelPackage.Read(stream).Entries;
var layout = data["layouts/layouts.json"][0].GetProperty("scenes");
var scenes = data["scenes/scenes.json"];
var blocks = data["blocks/blocks.json"];
var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
CollisionData Cell(int x, int y)
{
    int scene = layout[y/256][x/256].GetInt32();
    int block = scenes[scene].GetProperty("blocks")[y/32%8][x/32%8].GetInt32();
    int map = blocks[block].GetProperty("maps")[y/16%2][x/16%2].GetInt32();
    return (CollisionData)maps[map].GetProperty("collision").GetByte();
}
while (Console.ReadLine() is string line)
{
    var f = line.Split(' ').Select(int.Parse).ToArray();
    int top = f[0], dx = 1760, dy = top-192;
    using var suite = (IDisposable)Activator.CreateInstance(fixture);
    var engine = (BaseEngine)fixture.GetField("engine", instance).GetValue(suite);
    for (int row=top-32; row<top+48; row+=16)
        for (int col=1856; col<2016; col+=16)
            engine.World.ForegroundLayout.AddMap((col-dx, row-dy), Cell(col, row));
    int x = f[1]-dx, y = f[2]-dy;
    var args0 = new object[] { false, 256*x+f[3], 256*y, 0, -192, Keys.NONE };
    var p = (Player)prepare.Invoke(suite, args0);
    void Set(string field, object value) => typeof(BaseEngine).GetField(field, instance).SetValue(engine, value);
    Set("player", engine.Entities.GetReferenceTo(p));
    var bag = (Dictionary<string, PrecacheAction>)typeof(BaseEngine).GetField("precacheActions", instance).GetValue(engine);
    foreach (var type in new[] { typeof(Storm), typeof(X2WeatherHelper) })
        bag[type.AssemblyQualifiedName] = new PrecacheAction(type) { Called=true };
    Storm owner = engine.Entities.Create<Storm>();
    X2WeatherHelper helper = engine.Entities.Create<X2WeatherHelper>();
    owner.Alive = helper.Alive = true;
    owner.CameraEventSlotAddress = 0x1878;
    owner.MovesAir = f[4] != 0;
    helper.Bind(owner, owner.CameraEventSlotAddress);
    Set("aliveEntities", new EntitySet<Entity> { p, owner, helper });
    engine.UpdatePlayerPhysicsBeforeActors = f[5] == 1;
    helper.PreThink();
#if CURRENT_PIPE
    if (helper.UpdateAfterCamera || !helper.UpdateBeforePlayerMotion) throw new InvalidDataException();
#else
    if (!helper.UpdateAfterCamera || helper.UpdateBeforePlayerMotion) throw new InvalidDataException();
#endif
    if (f[4] == 1) engine.AdvanceAfterCameraControllers(false);
    p.PreThink();
    engine.AdvanceEntityControllers(false);
    engine.CompleteEntityPostThink(p);
    int contact = p.Landed ? 4 : 0;
    if (f[4] != 1) engine.AdvanceAfterCameraControllers(false);
    if (!helper.Alive || helper.MarkedToRemove) throw new InvalidDataException();
    int mx = (int)(p.Origin.X.DoubleValue*256)+256*dx;
    int my = (int)(p.Origin.Y.DoubleValue*256)+256*dy;
    Console.WriteLine($"{mx} {my} {(p.Landed ? 4 : 0)} {contact}");
}

// Supply only the linked owner's two outputs. No queue or transition is reconstructed.
public sealed class Storm : Entity, IX2WeatherSource
{
    public byte? AppliedWeather => 3;
    public bool MovesAir { get; set; }
    public void RestoreWeather(ReadOnlySpan<byte> lowRam, byte logicCounter) => throw new NotSupportedException();
    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
"""


def compare(build):
    with packaged():
        pass
    request = [*documents(build, SOURCES, revision=REVISION), str(PACKAGE)]
    groups = (("landing", INPUTS, 0, 1), ("before", EDGES, 1, 1),
              ("beforeLate", EDGES, 1, 0),
              ("afterEarly", EDGES, 2, 1), ("afterLate", EDGES, 2, 0))
    for _, cases, order, early in groups:
        request.extend(" ".join(map(str, (*r, order, early))) for r in cases)
    lines = run_control(Path(build), CONTROL, request, x2_enemies=True)
    require(len(lines) == sum(len(cases) for _, cases, _, _ in groups), "Incomplete player run")
    records = iter(lines)
    result = dict(revision=REVISION, count=len(lines))
    for key, cases, order, _ in groups:
        rows = [list(map(int, next(records).split())) for _ in cases]
        predict = displaced if order else expected
        differs = [0, 0, 0, 0]
        for case, row in zip(cases, rows, strict=True):
            x, y, support = predict(*case)
            for i, (actual, target) in enumerate(zip(row, (x, y, support, support), strict=True)):
                differs[i] += int(actual != target)
        result[key] = dict(digest=digest(rows), differs=differs)
    return result


def verify(data):
    n, h = data["native"], data["managed"]
    require(data["rom"] == asm.REVISIONS["X2"] and data["package"] == SHA and
            h["revision"] == REVISION, "Wrong B206 inputs")
    require(n["bands"] == [[1896, 1975], [1896, 1967], [1904, 1975], [1896, 1975]],
            "Aperture decoration changed")
    require(n["counts"] == [896, 240, 768] and n["supported"] == 112, "Incomplete terrain sweep")
    require(n["sides"] == "b2d9b2bd59b2f543d32a60e10ef28083ff4b0e40f5e951e40d34b3e440c841f5" and
            n["depths"] == "9f9ade148e4ca84aec045cd57647841521f31ef25e0b1711abe634ebe945ebcd",
            "Changed side or depth results")
    witnesses = []
    for top in TOPS:
        for x in (1893, 1894, 1977, 1978):
            seen = []
            for dx in (0, -6, 6):
                index = (x+dx-1872)//16
                address = 0x38AA+2*index+2*(top-592)
                raw = int(index in (0, 7))*59
                seen.append([dx, 16, address, STRIP[index], raw])
                if raw:
                    break
            witnesses.append([x, top, seen])
    require(n["witnesses"] == witnesses, "Unexpected center or foot sample")
    w = n["weather"]
    landing = [expected(*case) for case in INPUTS]
    calm = [expected(*case) for case in EDGES]
    wind = [displaced(*case) for case in EDGES]
    require(n["landing"] == digest(landing), "Unexpected landing boundary")
    require((w["count"], w["candidates"], w["gains"], w["losses"]) == (1024, 16, 256, 256)
            and w["wind"] == digest(wind) and w["calm"] == digest(calm), "Different storm boundary")
    require([r[0] for r in w["route"]] == list(LANDMARKS)
            and digest(w["route"]) == "f450d087b6c459694d1dd7b95b161abc2706454b01fe7dc43e49c8b9f14a5678", "Different instruction path")
    require(h["count"] == 4992, "Incomplete C# matrix")
    # In the observed late visit, Y and the pre-helper flag still use the old X.
    # The final getter can lose a contact when leaving the right lip.
    delayed = [[b[0], a[1], a[2] & b[2], a[2]] for a, b in zip(calm, wind, strict=True)]
    for key, rows in (("landing", landing), ("before", wind), ("beforeLate", wind),
                      ("afterEarly", delayed), ("afterLate", delayed)):
        late = key.startswith("after")
        target = rows if late else [r+[r[2]] for r in rows]
        require(h[key]["digest"] == digest(target) and
                h[key]["differs"] == ([0, 512, 256, 512] if late else [0]*4), f"Unexpected {key} comparison")


def read():
    data = json.loads(DEST.with_suffix(".json").read_bytes())
    verify(data)
    return data


def render(data):
    verify(data)
    n, h = data["native"], data["managed"]
    path = "\n".join(
        f"{asm.label(pc)}  {asm.offset(pc):06X}  {m:2d} {ix:2d}  {op:<16}  {LANDMARKS[pc]}"
        for pc, m, ix, op in n["weather"]["route"])
    examples = []
    for x, top, samples in n["witnesses"]:
        if top == TOPS[0]:
            hits = " → ".join(f"{x+dx} / ${0x2800+off:04X} / ${tile:03X} / ${mat:02X}"
                               for dx, _, off, tile, mat in samples)
            examples.append(f"| {x} | {hits} | ${samples[-1][-1] and 4:02X} |")
    return f"""# X2 B206 | Wire Sponge pipe edges in a storm

**On the two tested openings, X can land with his center six pixels past
the last solid pixel.** The outermost foot still touches the solid lip. Moving
one more pixel removes support. With an active wind helper the original shifts X
half a pixel left **before** that decision. XSharp {REVISION[:9]} moves X after
the terrain step. In {h['afterEarly']['differs'][1]} of {n['weather']['count']} storm trials this changes the resulting Y by one pixel.

The [R59 report](https://github.com/sharivan/XSharp/blob/{REVISION}/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r59-sponge-pipe-edge-b206)
has no player coordinates. These are candidate sites for a comparison, and the
single-update discrepancy below is reproducible independently of that identification.
All positions are world pixels unless stated. The [numeric record](b206-sponge-pipe.json)
pins X2 USA SHA-1 `{data['rom']}`.

## Which edge carries X

Both openings begin at X=1888, one at Y=592, the other at Y=720. In the first
storm interval (1312 < X ≤ 1984, Y < 1024), these are the only exposed pairs
found with both solid $3B lips inside the interval, an intervening run of $00
and two empty rows immediately overhead. The narrower pocket at X=1696..1727,
Y=656..719 is closed by $3B above and below. The broader space at Y=864
continues past the weather boundary.

| Center X | Probe X / $7E offset / map / raw material, Y=592 | $0A03 |
| ---: | --- | ---: |
{chr(10).join(examples)}

For the second opening add $0100 to the WRAM offsets. The empty interval
1888..1983 spans 96 pixels. The centers that can fall straight through span
**1894..1977**, or 84 pixels. On the left, X=1893 is the sixth empty
column when counted from X=1888. At contact the corrected center Y is 575 or 703.
Across {n['counts'][0]} vertical trials, {n['supported']} accepted support. The counters include both top
rows, X=1880..1991, starting Y=top−18 or top−17, and X fractions 0 or 255.

The {n['counts'][1]} side trials advance one pixel toward each wall at 30 consecutive depths
from top+18 through top+47. At X=1893 the left obstruction sets $02 and
returns X to 1894. At X=1978 the right obstruction sets $01 and returns X to 1977.
The adjacent open controls keep $00. $0A05 retains the wall material and
$0A06 the last floor sample. In {n['counts'][2]} depth controls, facing bit $40 and published
weather $1F53=0, 1 or 3 leave the boundary unchanged. With player mode $1F2E=$80,
setting +$2F to zero extends the foot from +16 to +22. A falling value of
eight suppresses those extra six pixels. Flat support clears +$2F.

## What the packaged foreground draws

Stage $02 uses the following bus and headerless ROM offsets.

| Source | Bus | File |
| --- | --- | --- |
| Foreground layout | $12:810E | $09010E |
| Scene table | $12:D180 | $095180 |
| Block table | $16:B3E8 | $0B33E8 |
| BG1 map descriptors | $18:BAB8 | $0C3AB8 |
| Material bytes | $16:E757 | $0B6757 |
| Terrain descriptor | $06:A153 | $032153 |
| Floor handlers | $08:D1AA | $0451AA |

The 25 × 5 scene grid resolves both tops to scene 28. The eight map words
across X=1872..1999 are $158, $159, $096, $097, $095, $095, $14E, $14F.
For the four lip cells $158/$159 and $14E/$14F the descriptors are at
$18:C578/C580 and $18:C528/C530. The material bytes at
$16:E8AF/E8B0 and $16:E8A5/E8A6 read $3B/$00 and $00/$3B.

All 32,000 foreground map positions match the stage package. The base plus
five distinct resource snapshots agree on every one of 12,288 sampled points
in the two 96 × 64 apertures per version. Each point has a nonzero color index
within its tile and low BG1 priority. Palette 2 trim reaches into the $00
cells. The continuous palette 1 band follows these bounds, repeated each
32 rows.

| Relative rows | First X | Last X | Width |
| --- | ---: | ---: | ---: |
{chr(10).join(f"| {8*i}..{8*i+7} | {a} | {b} | {b-a+1} |" for i,(a,b) in enumerate(n["bands"]))}

Thus the apparent opening depends on which pixels the observer treats as the
pipe. This measures tile membership and opacity only. Final RGB, weather
blending, the player's opaque footprint and any actor covering the lip require
a matching rendered frame.

## Wind reaches the landing test

At each boundary and both heights all four low RNG choices at $07:FF03
return candidate eight (16 trials). The $06:E91B limit table selects index
9 and $06:E938 supplies entries 8..11. This identifies the weather candidate
only. The [owner and helper](../native-code/x2/x2-pool-fa37-19.md) still
require the active transition, a live link and nonzero movement.

The two runs differ only in the linked owner's mode. Both keep $1F53=3.
The projectile at $1318 has ID $19, with +$37 pointing to occupied owner
$1878, ID $19, whose +$02 is 0 or 8. The control with zero isolates the
wind gate. For each mode the probe executes $00:CE9F through the stop
before $00:CF21 with M8/X8, DB=$06, D=0 at entry. X has 16 HP, no input,
phase/action/substate 02/08/02 at $09D9..DB, horizontal velocity zero and
vertical velocity −192 in 1/256 pixel units. The limit at $0A37 is $FA80.
Gravity $40 at $09F6 leaves velocity −256, advancing Y from top−17 to top−16.
The sweep covers all 256 fractions at both critical centers and heights.

| Input X | Fraction | Mode 0 support | Mode 8 integer X | Mode 8 support |
| ---: | ---: | --- | ---: | --- |
| 1894 | 0..127 | no | 1893 | yes |
| 1894 | 128..255 | no | 1894 | no |
| 1978 | 0..127 | yes | 1977 | no |
| 1978 | 128..255 | yes | 1978 | yes |

Mode eight therefore gains {n['weather']['gains']} left contacts and loses {n['weather']['losses']} right contacts.
The following selected instructions ran in this order at X=1978+128/256
on the upper aperture. M and X are widths in bits. The helper runs with
D=$1318, X=$1878. The terrain sampler uses D=0, X=$09D8 between lookups.

```text
Bus     File     M  X  Instruction       Effect
{path}
```

The [floor pass](../native-code/x2/x2-terrain-slopes.md) uses descriptor
bytes +5..+9 of 0, −1, 6, 17, 8. The contact offsets are +$29 and +$2A.
$08:D1AA points to $D22A for empty material. $08:D220 points to $D242
for $3B. The accepted flat response sets bit 2 in +$2B and terminates the
center, left, right search. The captured material witness format is
`[offsetX, offsetY, index from $7E:2800, map word, raw material]`.

## Engine check

A headless .NET 9 probe against `{REVISION}`
loads `02.xlevel` via `LevelPackage.Read`. For each case it follows the
packaged scenes, blocks and map collisions and installs a 10 × 5 cell
neighborhood in the device-free `LadderGapPhysicsTests` world, translating
the aperture to X=128..223, top=192. The fixture's additional terrain starts
at Y=256, outside the sampled range. `X2FallingAtStep` prepares the player.
A minimal owner supplies mode and published byte to the original
`X2WeatherHelper`. No transitions or screen output run in this fixture.

`BaseEngine.AdvanceEntityControllers` and `CompleteEntityPostThink` process
the player. `AdvanceAfterCameraControllers` dispatches the helper. The
ordering control invokes that last method first, with no other active
after-camera controller. The count of differences against the ROM in each
column is independent. “Motion” samples `Landed` immediately after player
motion. “Final” reads it after both visits.

| Order | Cases | X | Y | Motion | Final |
| --- | ---: | ---: | ---: | ---: | ---: |
| Wind disabled | 896 | 0 | 0 | 0 | 0 |
| Ordinary order, early player physics on | 1,024 | 0 | 512 | 512 | 256 |
| Ordinary order, early player physics off | 1,024 | 0 | 512 | 512 | 256 |
| Helper first, early player physics on | 1,024 | 0 | 0 | 0 | 0 |
| Helper first, early player physics off | 1,024 | 0 | 0 | 0 | 0 |

For X=1894+0/256 and top=592 both end at X=1893.5. XSharp ends at Y=576
with no support. The ROM ends at Y=575 with bit $04. At X=1978+0/256 both
end at X=1977.5. The managed player first lands at Y=575, then the final
getter loses contact without lowering Y. The ROM ends at Y=576, unsupported.
This explains why comparing only the final contact flag misses half the cases.

For a local reproduction, log X fraction, Y, helper presence, owner mode,
+$2F and floor flags at the same boundaries. Test the half-pixel shift after
player integration and before terrain, preserving the later weather-owner visit.
The reordered C# control isolates the timing dependency on these vertical
falls. It does not establish an equivalent schedule for horizontal input,
walls, missed helper allocation, attacks or a full session. The measured
difference belongs to this X2 revision and host commit only.

## Regeneration

From `tools/parity`, `python -B native_x2_sponge_pipe.py --verify` checks
the committed record and report offline. Add `--rom` with
`XSHARP_TEST_ROM_X2` set to rerun the CPU and package sweep. Add
`--build "$XSHARP_TEST_X2_PIPE_BUILD"` to rerun the managed comparison.
Supply a trusted Release net9.0 test output directory for the pinned revision
with portable symbols. The control checks assembly/PDB identities and the
source hashes of eight documents, including the scheduler, helper and player.
Use `--rom --build "$XSHARP_TEST_X2_PIPE_BUILD" --write` to replace both
artifacts. Run `python -B -m unittest -v test_x2_sponge_pipe` for regression
and negative controls. No playable input, image or tile data is included.
"""


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    operation = cli.add_mutually_exclusive_group(required=True)
    operation.add_argument("--write", action="store_true")
    operation.add_argument("--verify", action="store_true")
    cli.add_argument("--rom", action="store_true", help="Replay native X2 and the stage package")
    cli.add_argument("--build", type=Path, help="Trusted compiled test output at the pinned revision")
    args = cli.parse_args()
    if args.write and not (args.rom and args.build):
        cli.error("--write requires both --rom and --build")
    data = dict(rom=asm.REVISIONS["X2"], package=SHA) if args.write else read()
    if args.rom:
        data["native"] = study(asm.load_game("X2"))
    if args.build:
        data["managed"] = compare(args.build)
    body = render(data)
    for extension, text in ((".json", json.dumps(data, sort_keys=True, indent=2)+"\n"), (".md", body)):
        path = DEST.with_suffix(extension)
        if args.write:
            path.write_text(text, encoding="utf-8")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Out of date {path.name}")
    print(f"B206 verified. CPU replay {args.rom}, managed replay {bool(args.build)}.")


if __name__ == "__main__":
    main()
