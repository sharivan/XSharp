"""Shared in-memory controls for the X2 stage 02 and 05 action plans."""
from pathlib import Path
import os
import unittest

from managed_clock_control import run_control
from managed_field_symbols import SANDBOX_CHECK


FIELD_REVISION = "ca446c283199bf107b5a92f8aff9a1259dec39bd"
# Zero-based event indices for type 0 / $11 and the common type 3 / $36 marker.
HUNTER = {2: ((66,), 69), 5: ((81, 93), 96)}
PACKAGE_CONTROL = r"""
string path = Console.ReadLine()!;
// A variant changes one JSON array in a private memory stream. The stage on disk is read only.
LevelPackage ReadVariant(string? name, int removed)
{
    if (name == null) return LevelPackage.Read(path);
    using var copy = new MemoryStream();
    copy.Write(File.ReadAllBytes(path));
    copy.Position = 0;
    using (var zip = new ZipArchive(copy, ZipArchiveMode.Update, true))
    {
        var entry = zip.GetEntry(name)!;
        JsonArray array;
        using (var input = entry.Open()) array = JsonNode.Parse(input)!.AsArray();
        array.RemoveAt(removed);
        entry.Delete();
        using var output = zip.CreateEntry(name).Open();
        JsonSerializer.Serialize(output, array);
    }
    copy.Position = 0;
    return LevelPackage.Read(copy);
}
var package = ReadVariant(null, 0);
var actions = LevelEntityLoader.Prepare(package);
// Isolate the new actions without touching either level file or the enemy modules.
int[] checks = package.Stage switch {
    2 => [66,69],
    5 => [81,93,96],
    _ => throw new InvalidDataException("Expected Wire Sponge or Magna Centipede")
};
bool CapturedObject(Action<BaseEngine> a) => a.Target != null &&
    a.Target.GetType().GetField("position",instance)!=null && a.Target.GetType().GetField("id",instance)!=null;
foreach (int idx in checks)
{
    var reduced = LevelEntityLoader.Prepare(ReadVariant("events/native.json",idx));
    Console.WriteLine($"Door {idx} {actions.Count-reduced.Count} {reduced.Count(CapturedObject)}");
}
"""


def check_placement_indices(case, events, stage):
    doors, marker = HUNTER[stage]
    case.assertEqual([i for i, e in enumerate(events) if (e["type"], e["id"]) == (0, 0x11)], list(doors))
    case.assertEqual([i for i, e in enumerate(events) if (e["type"], e["id"], e["subtype"]) == (3, 0x36, 0)],
                     [marker])
    for i in doors:
        case.assertEqual(events[i]["index"], i)
        case.assertLess(events[i]["subtype"] & 127, 10)


class FieldPlan:
    """The two historical controls retain their expected plan and source hashes."""

    variable = "XSHARP_TEST_CLOCK_BUILD"
    revision = None
    bank_variable = "XSHARP_TEST_SCANNER_BANK"

    @classmethod
    def observations(cls, program, inputs):
        if not os.environ.get(cls.variable):
            raise unittest.SkipTest("Requires the matching .NET 9 build in " + cls.variable)
        build = Path(os.environ[cls.variable])
        lines = [row.split() for row in run_control(
            build, program.replace("PREAMBLE", SANDBOX_CHECK), inputs(build, revision=cls.revision),
            x2_enemies=True, x2_gameplay=True)]
        cls.variants = [row[1:] for row in lines if row[0] == "Door"]
        return [row for row in lines if row[0] != "Door"]

    def test_independent_hunter_entrance_actions(self):
        doors, marker = HUNTER[self.stage]
        n = int(self.revision is not None)
        objects = "39" if self.stage == 2 else "50"
        self.assertEqual(self.variants, [[str(i), str(n), objects] for i in doors] +
                         [[str(marker), str(n*len(doors)), objects]])
