"""B61. Check the compiled X2 buster against six recorded lethal contacts."""

import json
import os
import unittest

from managed_clock_control import run_control
from managed_field_symbols import SYMBOL_CHECK, documents
import native_x2_stag_actors as actors


SOURCES = (
    "XSharp.Enemies.X2/Enemies/Functional/Morgun.cs",
    "XSharp.Enemies.Common/ContentEnemy.cs",
    "XSharp.Enemies.Common/EnemyDefinition.cs",
    "XSharp/Engine/Entities/Entity.cs",
    "XSharp.Gameplay.X2/NativeBuster.cs",
    "XSharpShared/Engine/Players/X2/X2BusterControl.cs",
    "XSharpShared/Engine/Players/X2/BusterAnimationData.cs",
    "XSharpShared/Engine/Players/X2/NativeAnimation.cs",
    "XSharpShared/Math/Fixed/Geometry/Box.cs",
    "XSharpShared/Math/Fixed/Geometry/Vector.cs",
)
# Native body acceptance, fixed acceptance, top minus each bottom, shot width and height.
# The measured descriptor precedes the other charged phase at each location.
EXPECTED = [
    "True True -13 -10 8 8",
    "True False -4 3 26 18", "True True -13 -6 48 36",
    "True True -37 -30 48 36", "True True -28 -21 26 18",
    "True True -45 -42 48 36", "True True -36 -33 26 18",
    "True True -20 -13 48 36", "True True -11 -4 26 18",
    "True False -2 5 48 36", "False False 7 14 26 18",
]


PROGRAM = r"""
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X2;
using XSharp.Enemies.X2;
#nullable disable
PREAMBLE

if (typeof(Morgun).GetMethod("GetHitbox", instance)?.DeclaringType != typeof(XSharp.Enemies.Common.ContentEnemy)
    || typeof(Morgun).GetProperty(nameof(Morgun.Data), hidden | BindingFlags.Public)?.GetValue(null) != Morgun.Data)
    throw new InvalidOperationException("Changed Morgun geometry provider");
var definition = Morgun.Data.Hitbox;
if ((definition.Left.Floor(), definition.Top.Floor(), definition.Right.Floor(), definition.Bottom.Floor())
        != (-16, -28, 20, 10))
    throw new InvalidOperationException("Different fixed body");
while (Console.ReadLine() is string line)
{
    int[] f = line.Split(' ').Select(int.Parse).ToArray();
    Vector Point(int i) => new(FixedSingle.FromSubpixels(f[i]), FixedSingle.FromSubpixels(f[i+1]));
    var origin = Point(0);
    var target = Point(2);
    bool right = f[4] != 0;
    var compare = origin + (right ? definition.Mirror(Vector.NULL_VECTOR) : definition);
    var body = origin + new Box((right ? -f[5] : f[5], f[6]), (-f[7], -f[8]), (f[7], f[8]));
    var shot = new X2BusterControl();
    shot.Initialize((byte) f[9], 2, f[10] != 0, (125, 94));
    for (int j = 0; j < f[11]; ++j)
        shot.Step((100, 100), 0, 0);
    if (!shot.CanDamage || (f[9] == 3 && shot.Preparing != (f[11] == 5)))
        throw new InvalidOperationException("Changed flight transition");
    var weapon = shot.Hitbox + target;
    var box = weapon.RoundOriginToFloor();
    bool Hit(Box enemy) => X2BusterControl.Intersects(weapon, enemy);
    int Gap(Box enemy) => box.Top.Floor() - enemy.RoundOriginToFloor().Bottom.Floor();
    Console.WriteLine($"{Hit(body)} {Hit(compare)} {Gap(body)} {Gap(compare)} {box.Width.Floor()} {box.Height.Floor()}");
}
"""


def rows(data):
    from test_x2_morgun_contacts import BODIES
    for event in data["hits"]:
        desc, x, y, _ = event["body"]
        _, kind, shape, sx, sy, *_ = event["hit"]
        right, ax, ay, shot_right, fx, fy = event["orientation"]
        index, remainder = divmod(desc-0xC805, 10)
        if remainder or index not in (0, 3):
            raise ValueError("Different body")
        for step in ((0,) if kind == 6 else ((5, 6) if shape == 0xB688 else (6, 5))):
            yield [x*256+ax, y*256+ay, sx*256+fx, sy*256+fy,
                   right, *BODIES[index], kind, shot_right, step]


def compiled(directory, data):
    lines = [" ".join(map(str, record)) for record in rows(data)]
    return run_control(directory, PROGRAM.replace("PREAMBLE", SYMBOL_CHECK),
                       [*documents(directory, SOURCES), *lines], x2_enemies=True)


@unittest.skipUnless(os.getenv("XSHARP_TEST_ACTOR_BUILD"), "Requires XSharp 999a448e actor metadata and .NET 9")
class WeaponGeometry(unittest.TestCase):
    def test_queued_and_flying_contacts(self):
        data = json.loads(actors.DEST.with_suffix(".json").read_bytes())
        result = compiled(os.environ["XSHARP_TEST_ACTOR_BUILD"], data)
        self.assertEqual(len(result), 11)
        self.assertEqual(result, EXPECTED)


if __name__ == "__main__":
    unittest.main()
