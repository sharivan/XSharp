"""B64. Separate the actor's OBJ eligibility metadata from its base color lookup."""
from collections import Counter
from hashlib import sha256
import os
import subprocess
from pathlib import Path
import sys
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from annotated_routines import ROOT
from managed_clock_control import run_control
from managed_field_symbols import REVISION, SYMBOL_CHECK, documents, source_bytes

SOURCES = (
    "XSharp.Tests/CommonEnemyIntegrationTests.cs",
    "XSharp.Tests/X2EncounterTerrain.cs",
    "XSharp.Tests/X2InstallerStageTests.cs",
    "XSharp.Tests/X2CentipedeShaftTests.cs",
    "XSharp.Tests/X2CentipedeShaftPresentationTests.cs",
    "XSharp.Enemies.Common/EnemyDefinition.cs",
    "XSharp.Enemies.Common/ContentEnemy.cs",
    "XSharp.Enemies.X2/Enemies/Functional/Installer.cs",
    "XSharp.Enemies.X2/Enemies/Functional/InstallerMotion.cs",
    "XSharp.Enemies.X2/Enemies/Functional/Blecker.cs",
    "XSharp/Engine/SnesColorComposition.cs",
    "XSharp/Engine/HighwayLighting.cs",
    "XSharp/Engine/CentipedeAlarmColor.cs",
)


def inputs(build):
    yield from documents(build, SOURCES)
    for name in ("Installer", "Blecker"):
        for suffix in ("json", "png"):
            path = f"XSharp.Enemies.X2/Assets/Enemies/{name}.{suffix}"
            yield sha256(source_bytes(path)).hexdigest().upper()


PROGRAM = r"""
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using System.Security.Cryptography;
#nullable disable
PREAMBLE
#nullable enable
var type = tests.GetType("XSharp.Tests.CommonEnemyIntegrationTests",true)!;
foreach (var name in new[]{"Installer","Blecker"})
foreach (var suffix in new[]{"json","png"})
{
    var path = $"XSharp.Enemies.X2.Assets.Enemies.{name}.{suffix}";
    using var stream = typeof(Installer).Assembly.GetManifestResourceStream(path)
        ?? throw new InvalidDataException("Absent bank " + path);
    if (Convert.ToHexString(SHA256.HashData(stream)) != Console.ReadLine())
        throw new InvalidDataException("Resource mismatch " + path);
}
foreach (var (pattern,gate,x,y) in new[]{(0,1761,1816,424),(3,2409,2584,392),(7,6481,6568,1320)})
{
    using var test = (IDisposable)Activator.CreateInstance(type)!;
    var engine = (BaseEngine)type.GetField("engine",instance)!.GetValue(test)!;
    var actor = (Installer)type.GetMethod("StartInstaller",instance)!.Invoke(test,
        [pattern,gate,new Box(x-216,y-120,464,512),false])!;
    engine.Player.Origin = (gate,y-80);
    var step = type.GetMethod("StepInstaller",hidden)!;
    for (int t=0;t<400 && !actor.MarkedToRemove;t++)
    {
        Console.WriteLine($"{pattern} {t} {actor.OriginalObjectPalette} {actor.CurrentAnimation.CurrentFrame} {actor.PaletteName == Installer.Data.Key} {actor.Visible}");
        step.Invoke(null,[actor]);
    }
}
using (var test = (IDisposable)Activator.CreateInstance(type)!)
{
    var pair = type.GetMethod("LoadBleckerRecess",instance)!.Invoke(test,[true])!;
    var blocks = (Blecker[])pair.GetType().GetField("Item2")!.GetValue(pair)!;
    foreach (var b in blocks)
        Console.WriteLine($"pair {b.Origin.X.Floor()} {b.OriginalObjectPalette} {b.CurrentAnimation.CurrentFrame} {b.PaletteName == Blecker.Data.Key} {b.Visible}");
}
""".replace("PREAMBLE", SYMBOL_CHECK)

@unittest.skipUnless(os.getenv("XSHARP_TEST_FIELD_SOURCE") == "1", "Requires both source revisions")
class RevisionCheck(unittest.TestCase):
    def test_scoped_files_through_december_29_report(self):
        paths = (*SOURCES, "XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel",
                 *(f"XSharp.Enemies.X2/Assets/Enemies/{name}.{suffix}"
                   for name in ("Installer", "Blecker") for suffix in ("json", "png")))
        self.assertEqual(len(paths), 18)
        commit = "ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7"
        actual = subprocess.check_output(["git", "ls-tree", "-r", "--name-only", commit, "--", *paths],
                                         cwd=ROOT, text=True).splitlines()
        self.assertCountEqual(actual, paths)
        self.assertEqual(subprocess.check_output(["git", "diff", "--name-only", REVISION, commit, "--", *paths],
                                                 cwd=ROOT), b"")


@unittest.skipUnless(os.environ.get("XSHARP_TEST_CLOCK_BUILD"), "Requires a reference .NET 9 test build")
class CentipedeColors(unittest.TestCase):
    def test_installer_source_key_and_obj_eligibility_are_independent(self):
        build = Path(os.environ["XSHARP_TEST_CLOCK_BUILD"]).resolve(strict=True)
        rows = run_control(build, PROGRAM, inputs(build), x2_enemies=True, x2_gameplay=True)
        self.assertEqual(rows[-2:], ["pair 6320 6 3 True True", "pair 6382 6 3 True True"])
        expected = [(0, t, 4 if t <= 252 else 5) for t in range(293)]
        expected.extend((3, t, 5) for t in range(174))
        expected.extend((7, t, 4) for t in range(124))
        self.assertEqual(len(rows)-2, len(expected))
        poses = Counter()
        for line, key in zip(rows[:-2], expected, strict=True):
            pattern, t, bank, pose, same_key, visible = line.split()
            self.assertEqual((int(pattern), int(t), int(bank)), key)
            self.assertEqual((same_key, visible), ("True", "True"))
            poses[int(pattern), int(bank), int(pose)] += 1
        self.assertEqual(len(poses), 24)
        for i, k, waiting, locks in ((0, 4, 209, 4), (0, 5, 29, 1), (3, 5, 152, 2), (7, 4, 113, 1)):
            self.assertEqual(poses[i, k, 0], waiting)
            self.assertEqual([poses[i, k, j] for j in range(3, 8)], [2*locks]*4 + [3*locks])


if __name__ == "__main__":
    unittest.main()
