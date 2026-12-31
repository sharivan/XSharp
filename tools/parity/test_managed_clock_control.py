"""Test the disposable .NET project with synthetic empty assemblies and a mock SDK."""
import os
from pathlib import Path
import subprocess
import sys
from tempfile import TemporaryDirectory
import unittest
from unittest.mock import patch
from xml.etree import ElementTree

sys.path.insert(0, str(Path(__file__).resolve().parent))
import managed_clock_control as driver


class ManagedClockTests(unittest.TestCase):
    def setUp(self):
        root = TemporaryDirectory()
        self.addCleanup(root.cleanup)
        self.path = Path(root.name)/"test & build"
        self.path.mkdir()
        for name in ("XSharpShared.dll", "XSharp.dll"):
            (self.path/name).touch()

    def test_sources_are_private_and_controls_are_muted(self):
        calls = []

        def run(cmd, **opts):
            self.assertTrue(opts["check"])
            self.assertEqual(cmd[0], "dotnet")
            root = opts["cwd"]
            calls.append(root)
            self.assertNotEqual(root, self.path)
            self.assertEqual(opts["env"]["XSHARP_MUTE_AUDIO"], "1")
            self.assertEqual(opts["env"]["XSHARP_TEST_AUDIO_DEVICE"], "0")
            self.assertEqual(opts["env"]["XSHARP_TEST_ROM_X3"], str(Path("sample.sfc").resolve()))
            self.assertEqual((root/"Program.cs").read_text(), "Example")
            cfg = ElementTree.parse(root/"NuGet.Config")
            self.assertIsNotNone(cfg.find("packageSources/clear"))
            project = ElementTree.parse(root/"Control.csproj")
            self.assertEqual(project.findtext("PropertyGroup/AssemblyName"), "XSharp.Tests")
            refs = project.findall("ItemGroup/Reference")
            self.assertEqual({Path(e.get("HintPath")) for e in refs}, set(self.path.resolve().iterdir()))
            if len(calls) == 1:
                self.assertEqual(cmd[1:3], ["build", "Control.csproj"])
                self.assertIn("--disable-build-servers", cmd)
                return subprocess.CompletedProcess(cmd, 0)
            self.assertEqual(opts["input"], "A\nB\n")
            return subprocess.CompletedProcess(cmd, 0, stdout="1\n2\n")

        with patch.dict(os.environ, XSHARP_TEST_ROM_X3="sample.sfc"), patch.object(driver.subprocess, "run", run):
            self.assertEqual(driver.run_control(self.path, "Example", iter(["A", "B"])), ["1", "2"])
        self.assertEqual(len(calls), 2)
        self.assertEqual(calls[0], calls[1])
        self.assertFalse(calls[0].exists())

    def test_missing_sources_and_bad_records_do_not_launch_sdk(self):
        with patch.object(driver.subprocess, "run") as run:
            with self.assertRaisesRegex(ValueError, r"Missing XSharp\.Bosses\.X1\.dll"):
                driver.run_control(self.path, "test", [], x1_bosses=True)
            with self.assertRaisesRegex(ValueError, r"Missing XSharp\.Gameplay\.X2\.dll"):
                driver.run_control(self.path, "test", [], x2_gameplay=True)
            for source, records in ((" ", []), (None, []), ("test", [1]), ("test", ["A\nB"]), ("test", ["\r"])):
                with self.subTest(source=source, records=records), self.assertRaises(ValueError):
                    driver.run_control(self.path, source, records)
            (self.path/"XSharp.dll").unlink()
            with self.assertRaisesRegex(ValueError, "Missing XSharp.dll"):
                driver.run_control(self.path, "test", [])
            run.assert_not_called()

    def test_explicit_x2_project_reference(self):
        (self.path/"XSharp.Gameplay.X2.dll").touch()

        def run(cmd, **opts):
            project = ElementTree.parse(opts["cwd"]/"Control.csproj")
            refs = project.findall("ItemGroup/Reference")
            self.assertEqual([r.get("Include") for r in refs], ["XSharpShared", "XSharp", "XSharp.Gameplay.X2"])
            return subprocess.CompletedProcess(cmd, 0, stdout="ok\n")

        with patch.object(driver.subprocess, "run", run):
            self.assertEqual(driver.run_control(self.path, "test", [], x2_gameplay=True), ["ok"])

    def test_explicit_x1_boss_reference(self):
        (self.path/"XSharp.Bosses.X1.dll").touch()

        def run(cmd, **opts):
            project = ElementTree.parse(opts["cwd"]/"Control.csproj")
            refs = project.findall("ItemGroup/Reference")
            self.assertEqual([r.get("Include") for r in refs], ["XSharpShared", "XSharp", "XSharp.Bosses.X1"])
            return subprocess.CompletedProcess(cmd, 0, stdout="ok\n")

        with patch.object(driver.subprocess, "run", run):
            self.assertEqual(driver.run_control(self.path, "Example", [], x1_bosses=True), ["ok"])

    def test_invalid_sdk_project_is_discarded_after_failure(self):
        with patch.object(driver.subprocess, "run", side_effect=subprocess.CalledProcessError(1, ["dotnet"])) as run:
            with self.assertRaises(subprocess.CalledProcessError):
                driver.run_control(self.path, "Example", [])
        self.assertFalse(Path(run.call_args.kwargs["cwd"]).exists())


if __name__ == "__main__":
    unittest.main()
