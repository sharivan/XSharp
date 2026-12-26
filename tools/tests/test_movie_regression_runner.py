"""Exercise movie discovery in the real PowerShell dispatcher without starting a host."""
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import tempfile
import unittest


X2_OPENING = ("Moth Stage (begin with neons)", "Moth Stage (begin with burner)",
              "Basic Movements", "Gator Capsule")
X2_PALETTE = ("Moth Stage (reaching the capsule)", "Moth Stage (capsule)",
              "Moth Stage (slope jumps)", "Gap Jumps", "Sea Canthller", "Stag Final Climb")
X3_PALETTE = ("Catfish Stage (heart tank)", "Catfish Stage (climbing to body armor)",
              "Catfish Stage (neons to heart tank)", "Tornado Fang")
X3_MOVIES = X3_PALETTE + ("Frost Shield", "Catfish Stage (begin)")
PENGUIN_BEGIN = "Penguin Stage (begin)"
X1_WALL_MOVIE = "X Physics Collision Regresion in XSharp"

# Use the unmodified focused entry point. Inspect paths in the test process
# and again in its PowerShell caller, including when dotnet reports failure.
FOCUSED_DISPATCH = r"""
$ErrorActionPreference = 'Stop'
$env:ProgramFiles = Join-Path $PWD 'Program Files'
function Get-MoviePaths {
    [ordered]@{
        common = $env:XSHARP_TEST_MOVIES
        corpus = $env:XSHARP_TEST_BIZHAWK_MOVIES
        penguin = $env:XSHARP_TEST_PENGUIN_BEGIN
        wall = $env:XSHARP_TEST_X1_WALL_MOVIE
        floor = $env:XSHARP_TEST_X1_FALLING_FLOOR_VIDEO
        jamminger = $env:XSHARP_TEST_X1_JAMMINGER_VIDEO
        moth = $env:XSHARP_TEST_X2_OPENINGS
        catfish = $env:XSHARP_TEST_X3_OPENING
    } | ConvertTo-Json -Compress
}
function dotnet {
    if ($args[0] -ne 'test' -or '--filter' -notin $args -or (Test-Path -LiteralPath observed.json)) {
        throw "Unexpected dotnet invocation: $args"
    }
    Get-MoviePaths | Set-Content -LiteralPath observed.json -Encoding utf8
    Write-Output "Simulated dotnet test exit $env:STUB_DOTNET_EXIT"
    $global:LASTEXITCODE = [int]$env:STUB_DOTNET_EXIT
}
function python { throw 'Unexpected Python invocation' }
$before = Get-MoviePaths
$failure = $null
$filter = 'FullyQualifiedName~LocalBizHawkCorpusWhenConfigured|FullyQualifiedName~PlayInputsStartsAtRequestedRow'
try {
    & ./tools/Test-Regressions.ps1 -NoRestore -TestFilter $filter -OutputDirectory reports
} catch {
    $failure = $_.Exception.Message
}
if ($before -cne (Get-MoviePaths)) { throw 'Movie paths were not restored' }
$expected = [int]$env:STUB_DOTNET_EXIT
if ($expected -ne 0) {
    if (!$failure -or !$failure.Contains("focused-dotnet-XSharp.Tests failed ($expected)")) {
        throw "Expected the simulated dotnet failure, got: $failure"
    }
} elseif ($failure) {
    throw $failure
}
exit 0
"""

# Stub external calls and unrelated player profile setup in a temporary copy.
# Preserve real Test-Path, movie discovery, phase selection and skip reporting.
DISPATCH = r"""
$ErrorActionPreference = 'Stop'
$env:ProgramFiles = Join-Path $PWD 'Program Files'
$source = Get-Content -Raw -LiteralPath ./tools/Test-Regressions.ps1
$ast = [System.Management.Automation.Language.Parser]::ParseInput($source, [ref]$null, [ref]$null)
$launchers = $ast.FindAll({
    param($node)
    $node -is [System.Management.Automation.Language.FunctionDefinitionAst] -and
        $node.Name -in 'Invoke-RegressionPhase', 'Invoke-PlayerStartupTest'
}, $true)
if ($launchers.Count -ne 2) { throw 'Missing regression launcher' }
$recorder = '{
    $results.Add([pscustomobject]@{
        name = $Name
        options = $CommandArguments
        x2 = $env:XSHARP_TEST_X2_MOVIES
        x3 = $env:XSHARP_TEST_X3_MOVIES
        profile = @($env:XSHARP_PLAYER, $env:XSHARP_BUSTER, $env:XSHARP_PHYSICS, $env:XSHARP_MUTE_AUDIO)
    })
}'
foreach ($launcher in $launchers | Sort-Object { $_.Extent.StartOffset } -Descending) {
    $extent = $launcher.Body.Extent
    $body = if ($launcher.Name -eq 'Invoke-RegressionPhase') { $recorder }
            else { $extent.Text.Insert(1, 'if (!($Options -match "^--(catfish-|x2-opening=|x2-palette-movie=|x3-buster-trails$)")) { return };') }
    $source = $source.Substring(0, $extent.StartOffset) + $body + $source.Substring($extent.EndOffset)
}
Set-Content -LiteralPath ./tools/Dispatch.ps1 -Value $source -Encoding utf8
function dotnet { throw 'Unexpected dotnet invocation' }
function python { throw 'Unexpected Python invocation' }
$x2 = $env:XSHARP_TEST_X2_MOVIES
$x3 = $env:XSHARP_TEST_X3_MOVIES
& ./tools/Dispatch.ps1 -NoRestore -OutputDirectory reports 3> warnings.txt
if ($x2 -cne $env:XSHARP_TEST_X2_MOVIES -or $x3 -cne $env:XSHARP_TEST_X3_MOVIES) {
    throw 'The runner changed its caller''s movie paths'
}
"""


@unittest.skipUnless(shutil.which("pwsh"), "PowerShell 7 required")
class MovieRegressionRunnerTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        (self.root / "tools").mkdir()
        shutil.copy(Path(__file__).resolve().parents[1] / "Test-Regressions.ps1", self.root / "tools")
        (self.root / "XSharp.Tests.csproj").write_text(
            "<Project><PropertyGroup><IsTestProject>true</IsTestProject></PropertyGroup></Project>")
        host = self.root / "XSharp.LevelSandbox/bin/Debug/net9.0-windows7.0"
        (host / "Assets/Sounds/Native").mkdir(parents=True)
        for game in ("X1", "X2", "X3"):
            (host / f"XSharp.Assets.{game}.dll").touch()
        self.default = self.root / "Program Files/BizHawk/Movies"

    def movies(self, folder, names):
        folder.mkdir(parents=True, exist_ok=True)
        for name in names:
            (folder / (name + ".bk2")).touch()
        return folder

    def focused_paths(self, exit_code=0, **settings):
        project = self.root / "XSharp.Tests/XSharp.Tests.csproj"
        project.parent.mkdir()
        project.touch()
        env = {k: v for k, v in os.environ.items() if not k.upper().startswith("XSHARP_TEST_")}
        env.update(LOCALAPPDATA=str(self.root), STUB_DOTNET_EXIT=str(exit_code),
                   **{k: str(v) for k, v in settings.items()})
        result = subprocess.run(["pwsh", "-NoProfile", "-NonInteractive", "-Command", FOCUSED_DISPATCH],
                                cwd=self.root, env=env, capture_output=True, timeout=60)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        phases = json.loads((self.root / "reports/phases.json").read_text(encoding="utf-8-sig"))
        self.assertEqual([(p["name"], p["exitCode"]) for p in phases if not p.get("skipped")],
                         [("focused-dotnet-XSharp.Tests", exit_code)])
        observed = json.loads((self.root / "observed.json").read_text(encoding="utf-8-sig"))
        def paths(*keys):
            return tuple(Path(observed[k]).resolve() if observed[k] else None for k in keys)
        self.capture_paths = paths("floor", "jamminger", "moth", "catfish")
        self.strict_corpus, = paths("corpus")
        self.wall_movie, = paths("wall")
        common, penguin = paths("common", "penguin")
        return self.strict_corpus or common, penguin

    def test_focused_capture_roots_supply_complete_video_and_opening_paths(self):
        x1, x2, x3 = self.root / "video", self.root / "moth", self.root / "catfish"
        for clip in ("2", "3"):
            for mode in ("normal", "stepped"):
                folder = x1 / clip / mode
                folder.mkdir(parents=True)
                (folder / "frames.csv").touch()
        for folder in (x2 / "Moth Stage (begin with neons)", x2 / "Moth Stage (begin with burner)",
                       x3 / "Catfish Stage (begin)"):
            folder.mkdir(parents=True)
            for name in ("source.bk2", "scene-memory.bin"):
                (folder / name).touch()
        self.focused_paths(XSHARP_TEST_X1_INTRO_VIDEO=x1, XSHARP_TEST_X2_CAPTURES=x2, XSHARP_TEST_X3_CAPTURES=x3)
        self.assertEqual(self.capture_paths, (x1 / "2", x1 / "3", x2, x3 / "Catfish Stage (begin)"))

    def test_focused_capture_defaults_require_complete_sets_and_keep_overrides(self):
        root = self.root / "partial"
        for relative in ("2/normal/frames.csv", "Moth Stage (begin with neons)/scene-memory.bin",
                         "Catfish Stage (begin)/source.bk2"):
            path = root / relative
            path.parent.mkdir(parents=True)
            path.touch()
        self.focused_paths(XSHARP_TEST_X1_INTRO_VIDEO=root, XSHARP_TEST_X2_CAPTURES=root, XSHARP_TEST_X3_CAPTURES=root,
                           XSHARP_TEST_X1_JAMMINGER_VIDEO=root / "custom")
        self.assertEqual(self.capture_paths, (None, root / "custom", None, None))

    def test_focused_movie_defaults_reach_managed_tests(self):
        folder = self.movies(self.default, (PENGUIN_BEGIN,)).resolve()
        self.assertEqual(self.focused_paths(), (folder, folder / (PENGUIN_BEGIN + ".bk2")))
        self.assertIsNone(self.strict_corpus)

    def test_focused_movie_common_override_restored_after_dotnet_failure(self):
        self.movies(self.default, (PENGUIN_BEGIN,))
        common = self.movies(self.root / "common movies", (PENGUIN_BEGIN,)).resolve()
        self.assertEqual(self.focused_paths(exit_code=37, XSHARP_TEST_MOVIES=common),
                         (common, common / (PENGUIN_BEGIN + ".bk2")))
        self.assertIsNone(self.strict_corpus)

    def test_focused_movie_explicit_overrides_take_priority(self):
        common = self.movies(self.root / "common movies", (PENGUIN_BEGIN,))
        corpus = self.movies(self.root / "other corpus", (PENGUIN_BEGIN,)).resolve()
        penguin = self.movies(self.root / "separate", ("renamed",)).resolve() / "renamed.bk2"
        self.assertEqual(self.focused_paths(XSHARP_TEST_MOVIES=common, XSHARP_TEST_BIZHAWK_MOVIES=corpus,
                                            XSHARP_TEST_PENGUIN_BEGIN=penguin), (corpus, penguin))
        self.assertEqual(corpus, self.strict_corpus)

    def test_focused_movie_partial_folder_keeps_corpus_without_penguin(self):
        folder = self.movies(self.default, ("Penguin Stage (entering the cave)",)).resolve()
        self.assertEqual(self.focused_paths(), (folder, None))

    def test_focused_movie_empty_folder_leaves_both_paths_unset(self):
        self.default.mkdir(parents=True)
        self.assertEqual(self.focused_paths(), (None, None))

    def test_focused_wall_movie_uses_default_bizhawk_folder(self):
        folder = self.movies(self.default, (X1_WALL_MOVIE,)).resolve()
        self.focused_paths()
        self.assertEqual(self.wall_movie, folder / (X1_WALL_MOVIE + ".bk2"))

    def test_focused_wall_movie_from_common_folder_restored_after_dotnet_failure(self):
        self.movies(self.default, (X1_WALL_MOVIE,))
        common = self.movies(self.root / "common movies", (X1_WALL_MOVIE,)).resolve()
        self.focused_paths(exit_code=37, XSHARP_TEST_MOVIES=common)
        self.assertEqual(self.wall_movie, common / (X1_WALL_MOVIE + ".bk2"))

    def test_focused_wall_movie_prefers_strict_corpus_over_common_folder(self):
        common = self.movies(self.root / "common movies", (X1_WALL_MOVIE,))
        corpus = self.movies(self.root / "strict corpus", (X1_WALL_MOVIE,)).resolve()
        self.focused_paths(XSHARP_TEST_MOVIES=common, XSHARP_TEST_BIZHAWK_MOVIES=corpus)
        self.assertEqual(self.wall_movie, corpus / (X1_WALL_MOVIE + ".bk2"))

    def test_focused_wall_movie_missing_in_strict_corpus_stays_unset(self):
        common = self.movies(self.root / "common movies", (X1_WALL_MOVIE,))
        corpus = self.movies(self.root / "strict corpus", (PENGUIN_BEGIN,))
        self.focused_paths(XSHARP_TEST_MOVIES=common, XSHARP_TEST_BIZHAWK_MOVIES=corpus)
        self.assertIsNone(self.wall_movie)

    def test_focused_wall_movie_preserves_explicit_override(self):
        corpus = self.movies(self.root / "strict corpus", (X1_WALL_MOVIE,))
        explicit = self.movies(self.root / "separate", ("renamed",)).resolve() / "renamed.bk2"
        self.focused_paths(XSHARP_TEST_BIZHAWK_MOVIES=corpus, XSHARP_TEST_X1_WALL_MOVIE=explicit)
        self.assertEqual(self.wall_movie, explicit)

    def dispatch(self, **settings):
        env = {key: value for key, value in os.environ.items() if not key.startswith("XSHARP_TEST_")}
        env.update(LOCALAPPDATA=str(self.root), **{key: str(value) for key, value in settings.items()})
        result = subprocess.run(["pwsh", "-NoProfile", "-NonInteractive", "-Command", DISPATCH],
                                cwd=self.root, env=env, capture_output=True, timeout=60)
        self.assertEqual(result.returncode, 0, result.stdout + result.stderr)
        self.warnings = (self.root / "warnings.txt").read_text(encoding="utf-8-sig")
        return json.loads((self.root / "reports/phases.json").read_text(encoding="utf-8-sig"))

    def check_routes(self, phases, x2, x3):
        managed = next(phase for phase in phases if phase["name"] == "dotnet-XSharp.Tests")
        self.assertEqual((managed["x2"], managed["x3"]), (str(x2), str(x3)))
        for option, folder, movies in (("--x2-opening=", x2, X2_OPENING),
                                       ("--x2-palette-movie=", x2, X2_PALETTE),
                                       ("--catfish-palette-movie=", x3, X3_PALETTE)):
            with self.subTest(option=option):
                paths = [Path(arg[len(option):]) for phase in phases
                         for arg in phase.get("options", []) if arg.startswith(option)]
                self.assertCountEqual(paths, [folder / (name + ".bk2") for name in movies])

    def intro_captures(self, *folders, **settings):
        video = self.root / "visual recording"
        for folder in folders:
            capture = video / folder
            capture.mkdir(parents=True)
            (capture / "metadata.json").touch()
        phases = self.dispatch(XSHARP_TEST_X1_INTRO_CAPTURES=self.root,
                               XSHARP_TEST_X1_INTRO_VIDEO=video, **settings)
        return video, {p["name"]: p for p in phases if p["name"].startswith("intro-")}

    def test_intro_captures_use_normal_frames_and_complete_step_pairs(self):
        video, phases = self.intro_captures("0/normal", "1/normal", "1/stepped")
        for name, locations in (("intro-bee-presentation", ("0/normal", "1/normal")),
                                ("intro-frame-advance", ("1/normal", "1/stepped"))):
            self.assertNotIn("skipped", phases[name])
            self.assertEqual([Path(s) for s in phases[name]["options"][1:3]], [video / d for d in locations])

    def test_intro_captures_do_not_replace_missing_normal_frames_with_stepped_frames(self):
        _, phases = self.intro_captures("0/normal", "1/stepped")
        self.assertTrue(phases["intro-bee-presentation"]["skipped"])
        self.assertTrue(phases["intro-frame-advance"]["skipped"])

    def test_intro_captures_keep_explicit_overrides(self):
        bee, step = self.root / "bee", self.root / "other"
        _, phases = self.intro_captures("0/normal", "1/normal", "1/stepped",
                                        XSHARP_TEST_X1_BEE_PRESENTATION=bee, XSHARP_TEST_X1_FRAME_ADVANCE=step)
        self.assertEqual([Path(s) for s in phases["intro-bee-presentation"]["options"][1:3]], [bee / "0", bee / "1"])
        self.assertEqual([Path(s) for s in phases["intro-frame-advance"]["options"][1:3]], [step / "normal", step / "stepped"])

    def test_full_run_reports_an_absent_wall_recording(self):
        phases = {p["name"]: p for p in self.dispatch()}
        self.assertTrue(phases["x1-wall-production"]["skipped"])

    def test_full_run_checks_saved_wall_playback(self):
        explicit = self.movies(self.root / "renamed folder", ("explicit wall",)).resolve() / "explicit wall.bk2"
        phases = {p["name"]: p for p in self.dispatch(XSHARP_TEST_X1_WALL_MOVIE=explicit)}
        options = phases["x1-wall-production"]["options"]
        self.assertEqual(options[:4], ["tools/parity/run_x1_wall_replay.py", "--movie", str(explicit), "--output"])
        self.assertEqual(Path(options[4]).name, "x1-wall")

    def test_default_bizhawk_movies_reach_managed_tests_and_all_routes(self):
        self.movies(self.default, X2_OPENING + X2_PALETTE + X3_MOVIES)
        self.check_routes(self.dispatch(), self.default, self.default)

    def test_game_override_takes_priority_over_common_folder_and_default(self):
        names = X2_OPENING + X2_PALETTE + X3_MOVIES
        self.movies(self.default, names)
        common = self.movies(self.root / "common movies", names)
        explicit = self.movies(self.root / "X3 only", X3_MOVIES)
        phases = self.dispatch(XSHARP_TEST_MOVIES=common, XSHARP_TEST_X3_MOVIES=explicit)
        self.check_routes(phases, common, explicit)

    def test_x3_buster_trail_runs_muted_even_without_movies(self):
        trail, = (p for p in self.dispatch() if "--x3-buster-trails" in p.get("options", []))
        self.assertEqual(trail["profile"], ["x3", "x3", "x3", "1"])
        self.assertEqual(Path(trail["options"][1]), self.root / "XSharp.LevelSandbox/Assets/Levels/X3/09.xlevel")
        self.assertEqual(trail["options"][2], "0")

    def test_catfish_routes_run_once_across_repeated_stage_cases(self):
        x2 = self.movies(self.root / "X2", X2_OPENING + X2_PALETTE)
        x3 = self.movies(self.root / "X3", X3_MOVIES)
        capture = self.root / "Catfish Stage (begin)"
        capture.mkdir()
        for name in ("source.bk2", "scene-memory.bin"):
            (capture / name).touch()
        phases = self.dispatch(XSHARP_TEST_X2_MOVIES=x2, XSHARP_TEST_X3_MOVIES=x3,
                               XSHARP_TEST_X3_OPENING=capture)
        self.check_routes(phases, x2, x3)
        opening = [phase["name"] for phase in phases if f"--catfish-opening={capture}" in phase.get("options", [])]
        self.assertCountEqual(opening, ["catfish-opening", "catfish-opening-slots", "catfish-controllers"])
        for phase in phases:
            name = phase["name"]
            options = phase.get("options", [])
            if name.startswith("catfish-"):
                self.assertEqual(phase["profile"], ["x3", "x3", "x3", "1"])
                self.assertEqual(Path(options[1]), self.root / "XSharp.LevelSandbox/Assets/Levels/X3/05.xlevel")
                self.assertEqual("--catfish-controllers" in options, name == "catfish-controllers")
                self.assertEqual("--original-object-slots" in options,
                                 name not in ("catfish-opening", "catfish-palette-Tornado-Fang"))
            if name.startswith(("x2-opening-", "x2-palette-")):
                self.assertEqual(phase["profile"], ["x2", "x2", "x2", "1"])
                self.assertEqual("--original-object-slots" in options,
                                 name.startswith("x2-palette-") and "Moth" not in name)

    def test_absent_movies_have_recorded_skips_and_warnings(self):
        phases = self.dispatch()
        skipped = [p["name"] + " " + p["reason"] for p in phases if p.get("skipped") and p.get("reason")]
        for game in ("x2", "x3"):
            group = re.compile(rf"(?<![a-z0-9]){game}(?![a-z0-9])", re.IGNORECASE)
            for source, messages in (("skip", skipped), ("warning", self.warnings.splitlines())):
                with self.subTest(game=game, source=source):
                    self.assertTrue(any(group.search(line) and re.search("movie|bk2", line, re.I)
                                        for line in messages), f"Missing {game} movie {source}")

    def test_incomplete_folders_only_schedule_present_movies(self):
        common = self.movies(self.root / "subset", ("Basic Movements", "Gap Jumps", "Tornado Fang"))
        phases = self.dispatch(XSHARP_TEST_MOVIES=common, XSHARP_TEST_X3_MOVIES=common)
        managed = next(p for p in phases if p["name"] == "dotnet-XSharp.Tests")
        self.assertFalse(managed["x2"] or managed["x3"])
        movies = [arg for p in phases for arg in p.get("options", []) if arg.endswith(".bk2")]
        self.assertCountEqual(movies, [f"--x2-opening={common / 'Basic Movements.bk2'}",
                                       f"--x2-palette-movie={common / 'Gap Jumps.bk2'}",
                                       f"--catfish-palette-movie={common / 'Tornado Fang.bk2'}"])
        skipped = " ".join(p["reason"] for p in phases if p.get("skipped"))
        for name in ("Stag Final Climb", "Gator Capsule", "Frost Shield", "Catfish Stage (heart tank)"):
            self.assertIn(name + ".bk2", skipped)

    def test_missing_smoke_only_movies_do_not_disable_managed_bk2_coverage(self):
        self.movies(self.default, ("Basic Movements", "Gator Capsule") + X2_PALETTE[:3] +
                    X3_PALETTE + ("Frost Shield",))
        phases = self.dispatch()
        managed = next(p for p in phases if p["name"] == "dotnet-XSharp.Tests")
        self.assertEqual((managed["x2"], managed["x3"]), (str(self.default), str(self.default)))
