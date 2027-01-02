"""Visual Studio must rebuild the packages used by LevelSandbox on F5."""

import re
import unittest
from pathlib import Path
from xml.etree import ElementTree


ROOT = Path(__file__).resolve().parents[2]


class SandboxSolutionTests(unittest.TestCase):
    def test_sandbox_configurations_build_the_game_packages(self):
        solution = (ROOT / "XSharp.sln").read_text(encoding="utf-8-sig")
        projects = dict(re.findall(r'^Project\(.*?\) = "([^"]+)", "[^"]+", "([^"]+)"', solution, re.M))
        builds = set(re.findall(r'^\s*({[^}]+})\.(.+?)\.Build\.0 = ', solution, re.M))
        sandbox = "XSharp.LevelSandbox"
        configs = {config for guid, config in builds if guid == projects[sandbox]}
        self.assertTrue(configs)
        project = ElementTree.parse(ROOT / sandbox / f"{sandbox}.csproj")
        references = {Path(item.attrib["Include"].replace("\\", "/")).stem
                      for item in project.iter("ProjectReference")}
        for game in ("X1", "X2", "X3"):
            package = f"XSharp.Assets.{game}"
            with self.subTest(package=package):
                self.assertIn(package, references)
                enabled = {config for guid, config in builds if guid == projects[package]}
                self.assertFalse(configs - enabled, f"{package} skipped by Visual Studio in {sorted(configs - enabled)}")
