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
            if ($args -contains 'NativePackages' -and
                (!$env:XSHARP_TEST_GRAPHICS_HOST -or !$env:XSHARP_TEST_LEVEL_SMOKE -or !$env:XSHARP_TEST_NATIVE_DISTRIBUTION_HOST)) {
                throw 'Missing local fixtures'
            }
            $global:LASTEXITCODE = 0
            if ($args -contains '--native-event-activation') {
                if ($env:XSHARP_MUTE_AUDIO -ne '1') { throw 'unmuted event activation' }
                if ($env:XSHARP_CVAR_PLAYER_PROFILE -or $env:XSHARP_ARMOR_LEGS) { throw 'inherited user settings' }
            }
            if ($args -contains '--filter') {
                if ($env:XSHARP_MUTE_AUDIO -ne '1') { throw 'unmuted playback' }
                if ($args -notcontains 'RunConfiguration.TreatNoTestsAsError=true') { throw 'empty runs allowed' }
                if ($args -contains 'NoMatch') { $global:LASTEXITCODE = 1 }
            }
            $args -join ' '
        }
        function python { $global:LASTEXITCODE = 0 }
        $env:XSHARP_MUTE_AUDIO = 'prior'
        $env:XSHARP_CVAR_PLAYER_PROFILE = 'x3'
        $env:XSHARP_ARMOR_LEGS = 'x3'
        $location = $PWD.Path
        try { & ./tools/Test-Regressions.ps1 -NoRestore -OutputDirectory reports OPTIONS }
        catch { Write-Host $_; exit 1 }
        finally {
            if ($env:XSHARP_MUTE_AUDIO -ne 'prior' -or $PWD.Path -ne $location) { exit 2 }
            if ($env:XSHARP_CVAR_PLAYER_PROFILE -ne 'x3' -or $env:XSHARP_ARMOR_LEGS -ne 'x3') { exit 4 }
            if ((Test-Path Env:XSHARP_TEST_NATIVE_DISTRIBUTION_HOST) -or
                (Test-Path Env:XSHARP_TEST_LEVEL_SMOKE) -or (Test-Path Env:XSHARP_TEST_GRAPHICS_HOST)) { exit 3 }
        }
        exit 0
        """
        env = {key: value for key, value in os.environ.items() if not key.startswith("XSHARP_TEST_")}
        env.update(LOCALAPPDATA=str(self.root), XSHARP_TEST_MOVIES=str(self.root))
        # The packaged-host case dispatches hundreds of probes even with fake executables.
        # Bound each child separately, including on shared runners with a CPU quota.
        timeout = int(os.environ.get("XSHARP_VALIDATION_PWSH_TIMEOUT_SECONDS", "60"))
        self.assertGreater(timeout, 0)
        run = subprocess.run(["pwsh", "-NoProfile", "-NonInteractive", "-Command", script.replace("OPTIONS", options)],
                             cwd=self.root, env=env, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, timeout=timeout)
        self.assertEqual(run.returncode, int(expected_failure), run.stdout)
        return json.loads((self.root / "reports/phases.json").read_text(encoding="utf-8-sig"))

    def test_full_run_discovers_projects_and_movies(self):
        phases = {phase["name"] for phase in self.run_checks("")}
        self.assertTrue({"dotnet-XSharp.Tests", "dotnet-Example.Tests", "verified-movies", "parity"} <= phases)

    def test_full_run_exercises_packaged_native_event_reentry_and_consumption(self):
        host = self.root / "XSharp.LevelSandbox/bin/Debug/net9.0-windows7.0"
        (host / "Assets/Sounds/Native").mkdir(parents=True)
        for game in ("X1", "X2", "X3"):
            (host / f"XSharp.Assets.{game}.dll").touch()
        records = self.run_checks("")
        phases = {p["name"]: p for p in records}
        for name in ("x3-hornet-roof", "x3-hornet-spawn", "room-doors-round-trip"):
            self.assertEqual(1, sum(p["name"] == name for p in records), name)
        self.assertEqual(len(records), len(phases), "Repeated phase names overwrite regression logs")
        for name, game, stage in (("gunvolt", "X1", "00"), ("aclanda", "X2", "02")):
            for native in (False, True):
                phase = f"native-event-{name}-slots-{native}"
                self.assertIn(phase, phases.keys())
                args = Path(phases[phase]["log"]).read_text(encoding="utf-8-sig").replace("\\", "/")
                self.assertIn(f"Levels/{game}/{stage}.xlevel 0 --native-event-activation", args)
                self.assertIn(f"--asset-package={host.as_posix()}/XSharp.Assets.{game}.dll", args)
                self.assertEqual(native, "--original-object-slots" in args)

    def test_filtered_run_keeps_one_project_and_records_filter(self):
        query = "FullyQualifiedName~Lift|FullyQualifiedName~Magnetic"
        results = self.run_checks(f"-TestFilter '{query}' -TestProject Example.Tests")
        self.assertEqual([phase["name"] for phase in results if not phase.get("skipped")], ["focused-dotnet-Example.Tests"])
        self.assertGreaterEqual(results[-1]["elapsedMs"], 0)
        self.assertIn(query, Path(results[-1]["log"]).read_text(encoding="utf-8-sig"))

    def test_failure_is_reported_and_propagated(self):
        results = self.run_checks("-TestFilter NoMatch", expected_failure=True)
        self.assertEqual(results[-1]["exitCode"], 1)

    def test_focused_run_reuses_available_release_hosts(self):
        host = self.root / "XSharp.LevelSandbox/bin/Release/net9.0-windows7.0"
        music = host / "Assets/Sounds/Native/X1/Music"
        music.mkdir(parents=True)
        (music / "manifest.json").touch()
        (music / "track.mp3").touch()
        for game in ["X1", "X2", "X3"]:
            (host / f"XSharp.Assets.{game}.dll").touch()
        smoke = self.root / "tests/XSharp.LevelSmoke/bin/Release/net9.0-windows7.0"
        smoke.mkdir(parents=True)
        (smoke / "XSharp.LevelSmoke.dll").touch()
        result = self.run_checks("-TestFilter NativePackages")
        self.assertEqual(result[-1]["name"], "focused-dotnet-XSharp.Tests")
