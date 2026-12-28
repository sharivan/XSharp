"""Check the project graph used by the device-free comparison builds."""
from pathlib import Path
import unittest
from unittest.mock import patch
import xml.etree.ElementTree as ET

import native_managed_fixture as fixture


class ManagedFixtureProjects(unittest.TestCase):
    def test_tracked_object_and_asset_projects_skip_extractors_but_keep_code_references(self):
        names = ["XSharp.Objects.X1", "XSharp.Enemies.X1", "XSharp.Assets.X2", "XSharp.Tests"]
        paths = [Path(name, name + ".csproj") for name in names]
        files = b"\0".join(path.as_posix().encode() for path in paths)

        def collect(root):
            for path in paths:
                with self.subTest(project=str(path)):
                    source = ET.parse(fixture.asm.ROOT / path)
                    copy = ET.parse(root / path)
                    self.assertTrue(source.findall("Import"))
                    self.assertEqual([], copy.findall("Import"))
                    for tag in ("ProjectReference", "PackageReference", "Compile"):
                        query = "ItemGroup/" + tag
                        self.assertEqual([e.attrib for e in source.findall(query)],
                                         [e.attrib for e in copy.findall(query)])
                    resources = copy.findall("ItemGroup/EmbeddedResource")
                    self.assertEqual(["Assets/Enemies/*.json"] if path.parent.name == "XSharp.Enemies.X1" else [],
                                     [item.get("Include") for item in resources])

        with patch.object(fixture.subprocess, "check_output", return_value=files), \
                patch.object(fixture.subprocess, "run") as run:
            fixture.run_fixture({}, "fixture", collect, enemy_definitions=True)
        run.assert_called_once()
