"""B61. A moving player at the two common endpoints, followed by two eligible shots."""

import json
import os
from pathlib import Path
import unittest

from managed_clock_control import run_control
import native_x2_stag_contact as contacts


def records():
    return json.loads(contacts.stag.DEST.with_suffix(".json").read_bytes())["contacts"]


PROGRAM = r"""
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

while (Console.ReadLine() is string line)
{
    int[] values = line.Split(' ').Select(int.Parse).ToArray();
    Vector Origin(int at) => new(FixedSingle.FromSubpixels(values[at]*256+values[at+2]),
                                FixedSingle.FromSubpixels(values[at+1]*256+values[at+3]));
    var player = new Receiver(Origin(0) + new Box(-6, -15, 12, 28));
    var actor = new Receiver(Origin(4) + new Box(-15, -15, 14, 32));
    var a = actor.GetHitboxPart(0).RoundOriginToFloor();
    var b = player.GetHitboxPart(0).RoundOriginToFloor();
    const BoxSide closed = BoxSide.BORDERS | BoxSide.INNER;
    Console.WriteLine($"{actor.Check(player)} {actor.IntersectsHitboxes(player)} {a.IsOverlaping(b, closed, closed)}");
}

sealed class Receiver(Box region) : Entity
{
    public bool Check(Entity other) => CheckTouching(other);
    public override Box GetHitboxPart(int i) => i == 0 ? region : throw new ArgumentOutOfRangeException();
    protected override Box GetHitbox() => region;
}
"""


def pairs(items):
    return [" ".join(map(str, [*r["origins"][0][:4], *r["origins"][1][:4]])) for r in items]


class ContactChecks(unittest.TestCase):
    def test_two_true_candidates_stop_on_the_earlier_slot(self):
        items = records()
        contacts.verify(items)
        normal, disabled, reversed_order, preparing = [items[i] for i in (4, 7, 8, 9)]
        self.assertEqual([row for row in normal["events"] if row[0] == 0x08D7BF], [[0x08D7BF, 0x10D8, 1]])
        self.assertEqual([row for row in disabled["events"] if row[0] == 0x08D7BF], [[0x08D7BF, 0x1118, 1]])
        self.assertEqual([row for row in preparing["events"] if row[0] == 0x08D7BF],
                         [[0x08D7BF, 0x10D8, 0], [0x08D7BF, 0x1118, 1]])
        self.assertEqual(normal["shots"][::-1], reversed_order["shots"])

    def test_native_endpoint_and_changed_observations(self):
        items = records()
        self.assertEqual([r["states"][0][8] for r in items[3:7]], [18, 17, 18, 17])
        for group, i, j in (("events", 0, 2), ("events", 2, 1), ("origins", 0, 1),
                            ("shots", 1, 2), ("states", 0, 8), ("states", 1, 7)):
            edited = records()
            edited[4][group][i][j] += 1
            with self.subTest(field=group, row=i, offset=j), self.assertRaises(ValueError):
                contacts.verify(edited)

    @unittest.skipUnless(os.getenv("XSHARP_TEST_CLOCK_BUILD"), "Requires the compiled XSharp entity methods and .NET 9")
    def test_entity_methods_on_the_same_player_and_morgun_descriptors(self):
        items = records()
        responses = run_control(os.environ["XSHARP_TEST_CLOCK_BUILD"], PROGRAM, pairs(items))
        expected = ["False False False" if r["states"][0][8] == 18 else
                    "True True True" if r["test"][1:] == [-1, -15] else "False False True" for r in items]
        self.assertEqual(responses, expected)


if __name__ == "__main__":
    unittest.main()
