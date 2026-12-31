"""B397 checks with invented payload bytes and a data-only resource assembly."""
import hashlib
import json
import os
import shutil
import subprocess
import tempfile
import unittest
from pathlib import Path


SCRIPT = Path(__file__).resolve().parents[1] / "Get-X3BattleEvidence.ps1"
PWSH = shutil.which("pwsh")


@unittest.skipUnless(PWSH, "PowerShell 7 required")
class BattleEvidence(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.root = Path(tmp.name)
        self.music = self.root / "Assets/Sounds/Native/X3/Music"
        self.music.mkdir(parents=True)
        self.track = self.music / "private-name.mp3"
        self.track.write_bytes(b"arbitrary fixture bytes")
        self.entry = dict(id=34, file=self.track.name, captureBanks=[81, 78, 79, 80, 82],
                          sha256=hashlib.sha256(self.track.read_bytes()).hexdigest())
        self.manifest = self.music / "manifest.json"

    def publish(self, *entries):
        self.manifest.write_text(json.dumps(dict(schema=3, game="x3", entries=entries)), encoding="utf-8")

    def run_probe(self, *args, fails=False):
        result = subprocess.run([PWSH, "-NoLogo", "-NoProfile", "-NonInteractive", "-File", str(SCRIPT),
                                 "-Installation", str(self.root), *args], text=True, capture_output=True,
                                timeout=60)
        if fails:
            self.assertNotEqual(result.returncode, 0)
            return
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertNotIn(self.track.name, result.stdout)
        self.assertNotIn(str(self.root), result.stdout)
        self.assertNotIn("arbitrary fixture", result.stdout)
        return json.loads(result.stdout)

    def test_mismatch_and_missing_bank_are_reported_without_writing_over_evidence(self):
        self.publish(dict(id=22, file="wrong-number.mp3"), self.entry)
        target = self.root / "report.json"
        report = self.run_probe("-OutputFile", str(target))
        self.assertEqual([], report["issues"])
        self.assertEqual(self.entry["sha256"].upper(), report["trackSha256"])
        self.assertEqual("file", report["trackSource"])
        del self.entry["captureBanks"]
        self.publish(self.entry)
        self.track.write_bytes(b"replacement")
        self.assertEqual(["bank-51-unconfirmed", "track-hash-mismatch"], self.run_probe()["issues"])
        self.run_probe("-OutputFile", str(target), fails=True)
        self.assertEqual(report, json.loads(target.read_text(encoding="utf-8")))

    def test_missing_inputs_and_unsafe_manifest_paths(self):
        self.assertEqual(["missing-manifest"], self.run_probe()["issues"])
        self.publish(self.entry, self.entry)
        self.assertEqual(["missing-or-duplicate-command"], self.run_probe()["issues"])
        self.publish(self.entry)
        self.track.unlink()
        self.assertEqual(["missing-track"], self.run_probe()["issues"])
        self.publish(dict(self.entry, file="../other.mp3"))
        self.run_probe(fails=True)

    @unittest.skipUnless(shutil.which("dotnet"), "SDK required to package the fixture")
    def test_mounted_resources_win_over_an_unrelated_loose_copy(self):
        self.publish(self.entry)
        project = self.root / "XSharp.Assets.X3.csproj"
        project.write_text("""<Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup><TargetFramework>net9.0</TargetFramework></PropertyGroup>
          <ItemGroup>
            <EmbeddedResource Include="Assets/Sounds/Native/X3/Music/*">
              <LogicalName>Sounds/Native/X3/Music/%(Filename)%(Extension)</LogicalName>
            </EmbeddedResource>
          </ItemGroup>
        </Project>""", encoding="utf-8")
        subprocess.run(["dotnet", "build", str(project), "-c", "Release", "-p:NuGetAudit=false",
                        "-p:UseSharedCompilation=false"], check=True, cwd=self.root, timeout=120,
                       env=dict(os.environ, DOTNET_CLI_TELEMETRY_OPTOUT="1"))
        shutil.copy(self.root / "bin/Release/net9.0/XSharp.Assets.X3.dll", self.root)
        self.track.write_bytes(b"unrelated")
        self.publish()
        report = self.run_probe()
        self.assertEqual([], report["issues"])
        for key in ("manifest", "track"):
            self.assertEqual("assembly", report[key + "Source"])
            self.assertTrue(report[key + "ShadowsFile"])
        self.assertEqual(self.entry["sha256"].upper(), report["trackSha256"])
