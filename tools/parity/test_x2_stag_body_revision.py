"""B61. Compare Morgun paths and lethal shot bounds across the two field builds."""

from collections import Counter
from hashlib import sha256
import json
import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
from managed_field_symbols import DEC29, SYMBOL_CHECK, documents, source_bytes
import native_x2_stag_actors as actors
from test_x2_morgun_contacts import BODIES, ROWS
import test_x2_stag_weapons as weapons

SOURCES = weapons.SOURCES + (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X2MorgunPathTests.cs",
    "XSharp.Tests/X2MorgunReviewTests.cs",
    "XSharp.Tests/StagePaletteRetentionTests.cs",
    "XSharp.Tests/LevelReaderTests.cs",
    "XSharp/Engine/Collision/X2TerrainSweep.cs",
    "XSharp/Engine/Entities/Sprite.cs",
    "XSharp/Engine/RNG.cs",
    "XSharp/Engine/IO/JsonLevelLoader.cs",
    "XSharp/Engine/IO/LevelPackage.cs",
    "XSharp.Enemies.Common/Native/OriginalAnimatedEnemy.cs",
    "XSharpShared/Engine/Enemies/Native/NativeSpriteAnimation.cs",
    "XSharpShared/Math/Fixed/FixedSingle.cs",
)
LEVEL = "XSharp.LevelSandbox/Assets/Levels/X2/04.xlevel"
DIGEST = "a7b75a0e3f821688cd24b46a1a8bb62fd37c1c75de17fd9b4e3b919db428e06c"
TERRAIN = ((-2, 0, 7, 12), (0, -2, 13, 10), (0, -1, 8, 10), (-6, 3, 6, 6),
           (15, 0, 11, 13), (2, 0, 11, 8), (8, 3, 12, 9))
word = actors.word

PROGRAM = r"""
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X2;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using System.Security.Cryptography;
#nullable disable
PREAMBLE

var cases = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true);
var paths = tests.GetType("XSharp.Tests.LevelReaderTests",true).GetMethod("ImportedResourceLevels");
string level = ((IEnumerable<object[]>)paths.Invoke(null,null)).Select(a => (string)a[0])
    .Single(path => path.EndsWith(Path.Combine("X2","04.xlevel")));
if (Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(level))) != Console.ReadLine())
    throw new InvalidDataException("Different Stag package");
var setup = cases.GetMethod("SetupMorgunPath",instance);
var step = cases.GetMethod("StepMorgun",hidden);
var animation = typeof(OriginalAnimatedEnemy).GetField("OriginalAnimation",instance);
object Field(Morgun a, string name) => typeof(Morgun).GetField(name,instance).GetValue(a);
FixedSingle Unit(int n) => FixedSingle.FromSubpixels(n);
int Sub(FixedSingle n)
{
    if ((n.RawValue & 255) != 0) throw new InvalidDataException("Subpixel rounding");
    return n.RawValue >> 8;
}
string Bounds(Box b) => $"{Sub(b.Left)} {Sub(b.Top)} {Sub(b.Right)} {Sub(b.Bottom)}";
int[] Line() => Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

while (Console.ReadLine() is string line)
{
    int[] h = line.Split(' ').Select(int.Parse).ToArray();
    using var test = (IDisposable)Activator.CreateInstance(cases);
    var actor = (Morgun)setup.Invoke(test,[h[0] >> 8, h[1] >> 8, h[2] != 0, (ushort)0]);
    var engine = (BaseEngine)cases.GetField("engine", instance).GetValue(test);
    actor.Origin = (Unit(h[0]),Unit(h[1]));
    for (int i = 0; i < h[3]; ++i)
    {
        int[] f = Line();
        if (f[0] >= 0)
        {
            engine.RNG.UpdateSeed((ushort)f[0]);
            engine.RNG.NextValue();
        }
        step.Invoke(null,[actor]);
        if (actor.ControllerAge != i+1 || actor.CheckTouchingEntities != (i>=2))
            throw new InvalidOperationException("Unexpected controller or contact age");
        if (i == 0) continue;
        var script = (NativeSpriteAnimation)animation.GetValue(actor);
        string position = $"{Sub(actor.Origin.X)} {Sub(actor.Origin.Y)} {Convert.ToInt32(actor.Direction==Direction.RIGHT)}";
        string motion = $"{Field(actor,"mode")} {Field(actor,"substate")} {Field(actor,"vx")} {Field(actor,"vy")} {Convert.ToInt32(Field(actor,"willFire"))}";
        string pose = $"{script.ScriptAddress} {script.Remaining} {script.Flags} {script.Frame} {Field(actor,"body")}";
        Console.WriteLine($"{position} {motion} {pose} {Bounds(actor.Hitbox)} {Bounds(actor.CollisionBox)}");
        for (int w=0; w<f[1]; ++w)
        {
            int[] shot = Line();
            var buster = new X2BusterControl();
            buster.Initialize((byte)shot[0],2,shot[1]!=0,(125,94));
            for (int j=0;j<shot[2];j++) buster.Step((100,100),0,0);
            if (!buster.CanDamage || (shot[0]==3 && buster.Preparing!=(shot[2]==5)))
                throw new InvalidOperationException("Different weapon phase");
            var weapon = buster.Hitbox + new Vector(Unit(shot[3]),Unit(shot[4]));
            var box = weapon.RoundOriginToFloor();
            var gap = box.Top.Floor() - actor.Hitbox.RoundOriginToFloor().Bottom.Floor();
            Console.WriteLine($"{X2BusterControl.Intersects(weapon,actor.Hitbox)} {gap} {box.Width.Floor()} {box.Height.Floor()}");
        }
    }
}

// Separate forced selectors. Leave the body field and both providers untouched.
foreach (bool right in new[]{false,true})
{
    using var test = (IDisposable)Activator.CreateInstance(cases);
    var actor = (Morgun)setup.Invoke(test,[2672,264,right,(ushort)1]);
    step.Invoke(null,[actor]);
    var flags = typeof(NativeSpriteAnimation).GetProperty("Flags",instance);
    var mode = typeof(Morgun).GetField("mode",instance);
    for (int hi=0;hi<4;hi++)
        for (int k=0;k<14;k++)
        {
            mode.SetValue(actor,(byte)0);
            flags.SetValue(animation.GetValue(actor),(byte)((hi<<6)+k));
            step.Invoke(null,[actor]);
            Console.WriteLine($"{Field(actor,"body")} {Bounds(actor.Hitbox-actor.Origin)} {Bounds(actor.CollisionBox-actor.Origin)}");
        }
}
""".replace("PREAMBLE", SYMBOL_CHECK)


def point(low, d):
    return (word(low, d+5)*256 + low[d+4], word(low, d+8)*256 + low[d+7])


def bounds(x, y, right, shape):
    dx, dy, rx, ry = shape
    cx, cy = x+(-dx if right else dx)*256, y+dy*256
    return [cx-rx*256, cy-ry*256, cx+rx*256, cy+ry*256]


def signed(value):
    return (value ^ 32768)-32768


def fields(before, after, slot):
    x, y = point(after, slot)
    right = int(bool(after[slot+17] & 64))
    body = ROWS[before[slot+15] & 15]
    return [x, y, right, after[slot+2], after[slot+3], signed(word(after, slot+26)), signed(word(after, slot+28)),
            after[slot+54], word(after, slot+20), after[slot+19], after[slot+15], after[slot+23] & 127, body,
            *bounds(x, y, right, BODIES[body]), *bounds(x, y, right, TERRAIN[body])]


def study(memory, data, *, fractions=True):
    """Inputs are the slot at admission, visit count, external RNG and weapon probes only."""
    inputs, expected = [], []
    hits = {hit["display"]: hit for hit in data["hits"]}
    choices = {(r[0], r[1]) for r in data["rng"]}
    probes = iter(weapons.EXPECTED)
    for marker, d, start, end in data["observed"]["spans"]:
        initial = memory[start]
        x, y = point(initial, d)
        indices = [i for i in range(start+1, end+1)
                   if not memory[i-1][0x09CE] and memory[i][d+1] in (2, 4)]
        if not fractions:
            x, y = x & ~255, y & ~255
        inputs.append([x, y, initial[d+11] & 64, len(indices)])
        for n, i in enumerate(indices):
            before, after = memory[i-1], memory[i]
            shot = hits.get(i)
            tests = list(weapons.rows({"hits": [shot]})) if shot and d == shot["slot"] else []
            inputs.append([word(before, 0x09D6) if (i, marker) in choices else -1, len(tests)])
            if not n:
                continue
            expected.append((i, marker, fields(before, after, d)))
            for row in tests:
                inputs.append([*row[9:], *row[2:4]])
                accept, _, gap, _, w, h = next(probes).split()
                expected.append((i, marker, [accept, gap, w, h]))
    if next(probes, None):
        raise ValueError("Missing weapon checks")
    return [" ".join(map(str, row)) for row in inputs], expected


def compiled(build, lines):
    return run_control(build, PROGRAM, [*documents(build, SOURCES, revision=DEC29), DIGEST.upper(), *lines],
                       x2_enemies=True, x2_gameplay=True)


def receipt():
    data = json.loads(actors.DEST.with_suffix(".json").read_bytes())
    actors.verify(data)
    return data


class BodyBounds(unittest.TestCase):
    def test_each_lethal_contact_and_both_facings(self):
        records = list(weapons.rows(receipt()))
        self.assertEqual(len(records), 11)
        for row, text in zip(records, weapons.EXPECTED, strict=True):
            x, y, sx, sy, right, dx, dy, rx, ry, kind, shot_right, phase = row
            w, h = map(int, text.split()[-2:])
            body = bounds(x, y, right, (dx, dy, rx, ry))
            self.assertEqual((body[2]-body[0], body[3]-body[1]), (512*rx, 512*ry))
            self.assertEqual((body[2]+body[0])//2, x+(1 if not right else -1)*dx*256)
            self.assertEqual((w, h), (8, 8) if kind == 6 else (26, 18) if phase == 5 else (48, 36))
        self.assertEqual(bounds(0, 0, False, TERRAIN[3]), [-3072, -768, 0, 2304])
        self.assertEqual(bounds(0, 0, True, TERRAIN[3]), [0, -768, 3072, 2304])

    def test_invalid_revision_is_rejected_before_loading_symbols(self):
        for bad in ("HEAD", "", DEC29[:-1], "-"*40):
            with self.assertRaises(ValueError):
                source_bytes(SOURCES[0], revision=bad)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_FIELD_SOURCE") == "1", "Requires both XSharp revisions")
    def test_pin_both_geometry_providers(self):
        path = "XSharp.Enemies.X2/Enemies/Functional/Morgun.cs"
        # The projectile has always supplied its own box in this file.
        def has_body_override(revision):
            actor, projectile = source_bytes(path, revision=revision).split(b"internal sealed class MorgunFlame")
            self.assertIn(b"override Box GetHitbox()", projectile)
            return b"override Box GetHitbox()" in actor

        self.assertFalse(has_body_override(None))
        self.assertTrue(has_body_override(DEC29))
        self.assertEqual(sha256(source_bytes(LEVEL, revision=DEC29)).hexdigest(), DIGEST)
        self.assertEqual(len(list(documents(".", SOURCES, revision=DEC29))), len(SOURCES)+2)


@unittest.skipUnless(os.getenv("XSHARP_TEST_SCENE_DIR"), "Requires the private Stag low-WRAM capture")
class ActiveBodies(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.root = Path(os.environ["XSHARP_TEST_SCENE_DIR"])
        cls.memory = actors.vents.samples(cls.root)
        cls.data = receipt()
        cls.inputs, cls.expected = study(cls.memory, cls.data)

    def test_admission_active_and_retirement_windows(self):
        self.assertEqual(actors.observed(self.memory), self.data["observed"])
        headers = [[int(x) for x in r.split()] for r in self.inputs if len(r.split()) == 4]
        self.assertEqual([h[3] for h in headers], [112, 133, 76, 99, 46, 62, 70, 58, 37])
        self.assertEqual([(x & 255, y & 255) for x, y, _, _ in headers if x & 255 or y & 255],
                         [(0, 247), (224, 167), (96, 48), (240, 136)])
        self.assertEqual(sum(int(r.split()[0]) != -1 for r in self.inputs if len(r.split()) == 2), 11)
        bodies = [r for _, _, r in self.expected if len(r) == 21]
        self.assertEqual(Counter(r[12] for r in bodies), {0: 137, 1: 24, 2: 58, 3: 120, 5: 345})
        self.assertEqual(sum(ROWS[r[10] & 15] != r[12] for r in bodies), 31)
        self.assertEqual(len(self.expected)-len(bodies), 11)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_ROM_X2"), "Requires the approved X2 image and private initial state")
    def test_body_table_and_incoming_marker_at_the_weapon_scan(self):
        image = actors.vents.asm.load_game("X2")
        p = actors.Dispatch(image, actors.setup(image, self.root))
        self.assertEqual(tuple(p.byte(0x06C7F7+k) & 15 for k in range(14)), ROWS)
        for index, pair in enumerate(zip(BODIES, TERRAIN, strict=True)):
            for offset, shape in zip((0, 5), pair, strict=True):
                address = 0x06C805 + 10*index + offset
                raw = [p.byte(address+j) for j in range(4)]
                self.assertEqual(tuple(v-256 if j < 2 and v >= 128 else v for j, v in enumerate(raw)), shape)
        outcomes = Counter()
        for i, (before, after) in enumerate(zip(self.memory, self.memory[1:]), 1):
            if before[0x09CE]:
                continue
            for slot, kind in actors.occupied(before):
                if kind != actors.MORGUN:
                    continue
                self.assertEqual(p.call(before, slot), after[slot:slot+64], (i, slot))
                selected = bool(p.trace.body)
                outcomes[(before[slot+1], selected, 0x02BC85 in p.trace)] += 1
                self.assertEqual(0x02BC62 in p.trace, selected)
                if selected:
                    row = ROWS[before[slot+15] & 15]
                    x, y = point(after, slot)
                    self.assertEqual(p.trace.body, [0xC805+10*row, x//256, y//256, 0], (i, slot))
                    self.assertEqual(0x02B9AD in p.trace, after[slot+1] == 4)
        self.assertEqual(outcomes, {(0, False, False): 9, (2, True, True): 678, (2, True, False): 6,
                                    (2, False, False): 3, (4, False, False): 6, (6, False, False): 3})

    @unittest.skipUnless(os.getenv("XSHARP_TEST_DEC29_BUILD"), "Requires private ec8ed7b1 assemblies and .NET 9")
    def test_all_nine_lifetimes_and_admission_fraction_control(self):
        zero, expected = study(self.memory, self.data, fractions=False)
        self.assertEqual(expected, self.expected)
        outputs = compiled(os.environ["XSHARP_TEST_DEC29_BUILD"], self.inputs+zero)
        n = len(expected)
        self.assertEqual(len(outputs), 2*n+112)
        changes, gaps = Counter(), []
        for (i, marker, target), full, cleared in zip(expected, outputs[:n], outputs[n:2*n], strict=True):
            self.assertEqual(full.split(), list(map(str, target)), (i, marker))
            trial = cleared.split()
            if len(target) == 4:
                self.assertEqual([trial[0], *trial[2:]], [target[0], *target[2:]])
                if target[1] != trial[1]:
                    gaps.append((i, int(target[1]), int(trial[1])))
                continue
            values = list(map(int, trial))
            self.assertEqual(values[2:13], target[2:13], (i, marker))
            x, y, right = values[:3]
            row = target[12]
            self.assertEqual(values[13:], bounds(x, y, right, BODIES[row])+bounds(x, y, right, TERRAIN[row]))
            changes["fixed"] += int(values[:2] != target[:2])
            dx, dy = (x//256 != target[0]//256), (y//256 != target[1]//256)
            changes["integer"] += int(dx or dy)
            changes["x"] += int(dx)
            changes["y"] += int(dy)
        self.assertEqual(changes, {"fixed": 360, "integer": 231, "x": 99, "y": 181})
        self.assertEqual(gaps, [(1766, -45, -44), (1766, -36, -35)])

        selected = iter(outputs[2*n:])
        for right in (False, True):
            for high in range(4):
                for marker, row in enumerate(ROWS):
                    line = [row, *bounds(0, 0, right, BODIES[row]), *bounds(0, 0, right, TERRAIN[row])]
                    self.assertEqual(list(map(int, next(selected).split())), line, (right, high, marker))


if __name__ == "__main__":
    unittest.main()
