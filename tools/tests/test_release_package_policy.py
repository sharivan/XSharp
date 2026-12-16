"""Execute the release workflow's real PowerShell validation on tiny packages.

Only 7z is stubbed: these tests verify package admission, not ZIP compression.
No original audio, build output, Git refs or remote workflow is mutated.
"""
import json
import os
from pathlib import Path
import shutil
import subprocess
import tempfile
import unittest

REPO = Path(__file__).resolve().parents[2]
WORKFLOW = REPO / ".github/workflows/msbuild.yml"


def pack_script(text):
    step = text.split("      - name: Verify and pack both builds", 1)[1]
    body = step.split("        run: |", 1)[1].splitlines()[1:]
    lines = []
    for line in body:
        if line.strip() and not line.startswith("          "):
            break
        lines.append(line[10:] if line.strip() else "")
    if not lines or "$packages" not in "\n".join(lines):
        raise ValueError("The release verification step was not found")
    return "\n".join(lines)


@unittest.skipUnless(shutil.which("dotnet"), "MSBuild is required")
class IncrementalDemoMusicTests(unittest.TestCase):
    def test_prunes_only_unchanged_fortress_copies_in_demo_outputs(self):
        project = REPO / "XSharpDemo/XSharpDemo.csproj"
        music = Path("Assets/Sounds/OST/X1")
        source = REPO / "XSharp" / music
        with tempfile.TemporaryDirectory(prefix="penguin-ost-") as folder:
            build, publish = Path(folder) / "build", Path(folder) / "publish"
            for output in (build, publish):
                (output / music).mkdir(parents=True)
                (output / "XSharpDemo.dll").touch()
                for name in ("05 - Sigma Intro 1.mp3", "12 - Chill Penguin.mp3"):
                    shutil.copyfile(source / name, output / music / name)
                (output / music / "06 - Sigma Boss Battle.mp3").write_bytes(b"custom")
            command = ["dotnet", "msbuild", str(project), "-nologo",
                       "-target:PrunePenguinBuildMusic;PrunePenguinPublishMusic",
                       f"-p:TargetDir={build.as_posix()}/", f"-p:PublishDir={publish.as_posix()}/"]
            result = subprocess.run(command, capture_output=True, text=True)
            self.assertEqual(0, result.returncode, result.stdout + result.stderr)
            for output in (build, publish):
                self.assertFalse((output / music / "05 - Sigma Intro 1.mp3").exists())
                self.assertTrue((output / music / "12 - Chill Penguin.mp3").is_file())
                self.assertEqual(b"custom", (output / music / "06 - Sigma Boss Battle.mp3").read_bytes())
            # Shared output folders still serve full-game hosts.
            (build / "XSharp.LevelSandbox.dll").touch()
            track = "05 - Sigma Intro 1.mp3"
            shutil.copyfile(source / track, build / music / track)
            result = subprocess.run(command, capture_output=True, text=True)
            self.assertEqual(0, result.returncode, result.stdout + result.stderr)
            self.assertTrue((build / music / track).is_file())


@unittest.skipUnless(shutil.which("pwsh"), "PowerShell 7 is required")
class ReleasePackagePolicyTests(unittest.TestCase):
    def setUp(self):
        self.temporary = tempfile.TemporaryDirectory(prefix="xsharp-release-policy-")
        self.root = Path(self.temporary.name).resolve()
        self.assertEqual(Path(tempfile.gettempdir()).resolve(), self.root.parent)
        self.addCleanup(self.temporary.cleanup)
        self.demo, self.sandbox, self.levels = (self.root / n for n in ("demo", "sandbox", "levels"))
        for name, output in (("XSharpDemo", self.demo), ("XSharp.LevelSandbox", self.sandbox)):
            for suffix in ("exe", "dll", "deps.json", "runtimeconfig.json"):
                self.write(output / f"{name}.{suffix}")
            assets = ["XSharp.Assets.Common.dll", "XSharp.Assets.X1.dll", "XSharp.Assets.X1.Menus.dll", "SDL2.dll", "SDL2-LICENSE.txt"]
            games = ("X1",) if output == self.demo else ("X1", "X2", "X3")
            if output == self.sandbox:
                assets += ["XSharp.Assets.X2.dll", "XSharp.Assets.X3.dll"]
            for asset in assets:
                self.write(output / asset)
            for game in games:
                for manifest in ("source-catalog.json", "Sfx/context-aliases.json", "Sfx/Common/manifest.json"):
                    self.write(output / "Assets/Sounds/Native" / game / manifest)
                if output == self.sandbox:
                    self.write(output / "Assets/Sounds/Native" / game / "Music/manifest.json")
        self.ost = self.demo / "Assets/Sounds/OST/X1/12 - Chill Penguin.mp3"
        self.write(self.ost)
        for track in ("19 - Boss Intro.mp3", "20 - Boss Battle.mp3", "21 - Boss Defeated.mp3"):
            self.write(self.ost.parent / track)
        catalog = json.dumps({"levels": [{"asset": "X1/00.xlevel"}]})
        for root in (self.levels, self.sandbox / "Assets/Levels"):
            self.write(root / "catalog.json", catalog)
            self.write(root / "X1/00.xlevel", "unchanged-level")

    def write(self, path, text="fixture"):
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(text, encoding="utf-8")

    def run_policy(self, text=None):
        script = self.root / "verify.ps1"
        # Scope the stub to this child process. The real validation and all
        # manifest/catalog/hash/ROM guards still execute unmodified.
        prefix = "function 7z { $global:LASTEXITCODE = 0; Write-Output 'archive-check' }\n"
        script.write_text(prefix + pack_script(text or WORKFLOW.read_text(encoding="utf-8")), encoding="utf-8")
        return subprocess.run(["pwsh", "-NoProfile", "-File", str(script)], cwd=self.root,
            env={**os.environ, "DEMO_OUTPUT_PATH": str(self.demo), "SANDBOX_OUTPUT_PATH": str(self.sandbox),
                 "SANDBOX_LEVELS_PATH": str(self.levels), "RELEASE_TAG": "fixture"},
            capture_output=True, text=True)

    def rejected(self, message):
        result = self.run_policy()
        self.assertNotEqual(0, result.returncode, result.stdout)
        self.assertIn(message, result.stdout + result.stderr)

    def test_minimal_penguin_demo_and_full_sandbox_pass(self):
        result = self.run_policy()
        self.assertEqual(0, result.returncode, result.stdout + result.stderr)
        self.assertEqual(4, result.stdout.count("archive-check"))

    def test_demo_rejects_unused_fortress_music(self):
        self.write(self.ost.parent / "05 - Sigma Intro 1.mp3")
        result = self.run_policy()
        self.assertNotEqual(0, result.returncode)
        self.assertIn("Unused Demo OST", result.stderr)

    def test_demo_requires_the_native_sdl_library(self):
        (self.demo / "SDL2.dll").unlink()
        self.rejected("Missing release file")

    def test_sandbox_requires_the_native_sdl_license(self):
        (self.sandbox / "SDL2-LICENSE.txt").unlink()
        self.rejected("Missing release file")

    def test_sandbox_still_requires_each_native_music_manifest(self):
        (self.sandbox / "Assets/Sounds/Native/X3/Music/manifest.json").unlink()
        self.rejected("Missing packaged audio manifest")

    def test_demo_still_requires_common_sfx_metadata(self):
        (self.demo / "Assets/Sounds/Native/X1/Sfx/Common/manifest.json").unlink()
        self.rejected("Missing packaged audio manifest")

    def test_demo_requires_common_and_x1_asset_assemblies(self):
        (self.demo / "XSharp.Assets.Common.dll").unlink()
        self.rejected("Missing release file")

    def test_sandbox_still_requires_x2_asset_assembly(self):
        (self.sandbox / "XSharp.Assets.X2.dll").unlink()
        self.rejected("Missing release file")

    def test_demo_rejects_foreign_game_assemblies(self):
        for game in ("X2", "X3"):
            for kind in ("Assets", "Enemies", "Objects", "Bosses", "Gameplay"):
                with self.subTest(game=game, kind=kind):
                    path = self.demo / f"XSharp.{kind}.{game}.dll"
                    self.write(path)
                    self.rejected("Unused game assembly")
                    path.unlink()

    def test_demo_rejects_foreign_game_audio(self):
        self.write(self.demo / "Assets/Sounds/Native/X2/Sfx/Common/manifest.json")
        self.rejected("Unused game audio")

    def test_demo_requires_its_actual_penguin_soundtrack(self):
        self.ost.unlink()
        self.rejected("Missing required release asset")

    def test_demo_cannot_regress_to_packaging_unused_native_music(self):
        self.write(self.demo / "Assets/Sounds/Native/X1/Music/manifest.json")
        self.rejected("Unused native music must not be included")

    def test_original_rom_guard_is_preserved(self):
        self.write(self.demo / "Assets/ROMs/ShittyDash.mmx")
        self.rejected("Original ROMs must not be included")

    def test_level_hash_guard_is_preserved(self):
        self.write(self.sandbox / "Assets/Levels/X1/00.xlevel", "changed")
        self.rejected("Packaged LevelSandbox level differs from source")

    def test_reported_release_validator_incorrectly_required_x2_for_minimal_demo(self):
        source = subprocess.run(["git", "show", "eac70a95:.github/workflows/msbuild.yml"], cwd=REPO, capture_output=True, text=True)
        if source.returncode:
            self.skipTest("The reported workflow revision is not present")
        result = self.run_policy(source.stdout)
        self.assertNotEqual(0, result.returncode)
        self.assertIn("Missing release file", result.stdout + result.stderr)
        self.assertIn("XSharp.Assets.X2.dll", result.stdout + result.stderr)

    def test_v104_validation_reproduces_the_remote_failure(self):
        source = subprocess.run(["git", "show", "v1.0.4:.github/workflows/msbuild.yml"],
            cwd=REPO, capture_output=True, text=True)
        if source.returncode:
            self.skipTest("The historical v1.0.4 tag is not present")
        # Restore the historical all-game Demo fixture so this older test still
        # isolates the obsolete music requirement, rather than the newer X1 boundary.
        for game in ("X2", "X3"):
            self.write(self.demo / f"XSharp.Assets.{game}.dll")
            for manifest in ("source-catalog.json", "Sfx/context-aliases.json", "Sfx/Common/manifest.json"):
                self.write(self.demo / "Assets/Sounds/Native" / game / manifest)
        result = self.run_policy(source.stdout)
        self.assertNotEqual(0, result.returncode)
        self.assertIn("Missing packaged audio manifest", result.stdout + result.stderr)
        self.assertIn("Music", result.stdout + result.stderr)


if __name__ == "__main__":
    unittest.main()
