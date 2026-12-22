import json
import os
from pathlib import Path
import shutil
import subprocess
import tempfile
import unittest


@unittest.skipUnless(shutil.which("pwsh"), "PowerShell 7 required")
class RegressionRunnerTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        (self.root / "tools").mkdir()
        shutil.copy(Path(__file__).resolve().parents[1] / "Test-Regressions.ps1", self.root / "tools")
        for project in ("XSharp.Tests", "Example.Tests"):
            (self.root / project).mkdir()
            (self.root / project / (project + ".csproj")).write_text(
                "<Project><PropertyGroup><IsTestProject>true</IsTestProject></PropertyGroup></Project>")

    def run_checks(self, options, expected_failure=False):
        # Exercise the PowerShell dispatcher without recursively running this suite.
        script = r"""
        function dotnet {
            $global:LASTEXITCODE = 0
            if ($args -contains '--filter') {
                if ($env:XSHARP_MUTE_AUDIO -ne '1') { throw 'unmuted playback' }
                if ($args -notcontains 'RunConfiguration.TreatNoTestsAsError=true') { throw 'empty runs allowed' }
                if ($args -contains 'NoMatch') { $global:LASTEXITCODE = 1 }
            }
            $args -join ' '
        }
        function python { $global:LASTEXITCODE = 0 }
        $env:XSHARP_MUTE_AUDIO = 'prior'
        $location = $PWD.Path
        try { & ./tools/Test-Regressions.ps1 -NoRestore -OutputDirectory reports OPTIONS }
        catch { Write-Host $_; exit 1 }
        finally {
            if ($env:XSHARP_MUTE_AUDIO -ne 'prior' -or $PWD.Path -ne $location) { exit 2 }
        }
        exit 0
        """
        env = {key: value for key, value in os.environ.items() if not key.startswith("XSHARP_TEST_")}
        env.update(LOCALAPPDATA=str(self.root), XSHARP_TEST_MOVIES=str(self.root))
        run = subprocess.run(["pwsh", "-NoProfile", "-NonInteractive", "-Command", script.replace("OPTIONS", options)],
                             cwd=self.root, env=env, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=60)
        self.assertEqual(run.returncode, int(expected_failure), run.stdout)
        return json.loads((self.root / "reports/phases.json").read_text(encoding="utf-8-sig"))

    def test_full_run_discovers_projects_and_movies(self):
        phases = {phase["name"] for phase in self.run_checks("")}
        self.assertTrue({"dotnet-XSharp.Tests", "dotnet-Example.Tests", "verified-movies", "parity"} <= phases)

    def test_filtered_run_keeps_one_project_and_records_filter(self):
        query = "FullyQualifiedName~Lift|FullyQualifiedName~Magnetic"
        results = self.run_checks(f"-TestFilter '{query}' -TestProject Example.Tests")
        self.assertEqual([phase["name"] for phase in results if not phase.get("skipped")], ["focused-dotnet-Example.Tests"])
        self.assertGreaterEqual(results[-1]["elapsedMs"], 0)
        self.assertIn(query, Path(results[-1]["log"]).read_text(encoding="utf-8-sig"))

    def test_failure_is_reported_and_propagated(self):
        results = self.run_checks("-TestFilter NoMatch", expected_failure=True)
        self.assertEqual(results[-1]["exitCode"], 1)
