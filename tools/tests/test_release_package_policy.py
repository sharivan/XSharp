"""Execute the release workflow's real PowerShell validation on tiny packages.

The package checks stub 7z. The test selection check records dotnet calls.
No original audio, build output, Git refs or remote workflow is mutated.
"""
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import tempfile
import unittest
from urllib.parse import unquote
import xml.etree.ElementTree as ET

REPO = Path(__file__).resolve().parents[2]
WORKFLOW = REPO / ".github/workflows/msbuild.yml"


def workflow_script(text, name):
    step = text.split(f"      - name: {name}", 1)[1]
    body = step.split("        run: |", 1)[1].splitlines()[1:]
    lines = []
    for line in body:
        if line.strip() and not line.startswith("          "):
            break
        lines.append(line[10:] if line.strip() else "")
    return "\n".join(lines)


def pack_script(text):
    script = workflow_script(text, "Verify and pack both builds")
    if "$packages" not in script:
        raise ValueError("The release verification step was not found")
    return script


@unittest.skipUnless(shutil.which("pwsh"), "PowerShell 7 is required")
class ReleaseAudioWorkflowTests(unittest.TestCase):
    def test_release_runs_ost_comparison_and_playback_ranges_with_both_roots(self):
        step = workflow_script(WORKFLOW.read_text(encoding="utf-8"), "Verify distributed MP3 music and decoded loops")
        # Observe the environment when the test command runs, before any later assignments.
        recorder = r"""
$ErrorActionPreference = 'Stop'
function dotnet {
    if ($args[0] -eq 'test') {
        [ordered]@{
            command = $args
            source = $env:XSHARP_TEST_NATIVE_AUDIO
            distribution = $env:XSHARP_TEST_NATIVE_DISTRIBUTION_HOST
        } | ConvertTo-Json -Compress | Add-Content -LiteralPath calls.jsonl
    } elseif ('--verify-assets' -notin $args) { throw "Unexpected dotnet invocation: $args" }
    $global:LASTEXITCODE = 0
}
"""
        with tempfile.TemporaryDirectory(prefix="release audio ") as folder:
            workspace = Path(folder).resolve()
            source = workspace / "XSharp/Assets/Sounds/Native"
            host = workspace / "staged outputs/Sandbox"
            for game in ("X1", "X2", "X3"):
                (source / game).mkdir(parents=True)
                manifest = host / "Assets/Sounds/Native" / game / "Music/manifest.json"
                manifest.parent.mkdir(parents=True)
                manifest.write_text('{"format":"mp3"}', encoding="utf-8")
            script = workspace / "verify.ps1"
            script.write_text(recorder + step, encoding="utf-8")
            env = {k: v for k, v in os.environ.items()
                   if k.upper() not in ("XSHARP_TEST_NATIVE_AUDIO", "XSHARP_TEST_NATIVE_DISTRIBUTION_HOST")}
            env.update(GITHUB_WORKSPACE=str(workspace), SANDBOX_OUTPUT_PATH=str(host.relative_to(workspace)),
                       RUNNER_TEMP=str(workspace))
            result = subprocess.run(["pwsh", "-NoProfile", "-File", str(script)], cwd=workspace,
                                    env=env, capture_output=True, text=True)
            self.assertEqual(0, result.returncode, result.stdout + result.stderr)
            calls = workspace / "calls.jsonl"
            self.assertTrue(calls.is_file(), "The release step did not invoke dotnet test")
            tests = [json.loads(line) for line in calls.read_text(encoding="utf-8-sig").splitlines()]
            project = workspace / "XSharp.Audio.Tests/XSharp.Audio.Tests.csproj"
            audio = [call for call in tests if (workspace / call["command"][1]).resolve() == project]
            self.assertEqual(1, len(audio), tests)
            call = audio[0]
            self.assertEqual(source, Path(call["source"] or ""))
            self.assertEqual(host, Path(call["distribution"] or ""))
            args = call["command"]
            self.assertIn("--filter", args)
            # Match the two fully qualified test names against the VSTest OR filter.
            clauses = [term.strip(" ()") for term in args[args.index("--filter") + 1].split("|")]
            for method in ("NativeDistributionPackageTests.DistributedOstOmitsCoverArtAndPreservesTheEntireDecodedTrack",
                           "NativeCollectionTests.ExistingAuthoredMusicTimeRangesStillFitTheirDecodedFiles"):
                name = "XSharp.Audio.Tests." + method
                self.assertTrue(any(term == "FullyQualifiedName=" + name or
                                    term.startswith("FullyQualifiedName~") and term.split("~", 1)[1] in name
                                    for term in clauses), (name, clauses))


@unittest.skipUnless(shutil.which("dotnet"), "MSBuild is required")
class IncrementalDemoMusicTests(unittest.TestCase):
    def test_compact_ost_preserves_text_padding_audio_and_unknown_formats(self):
        def size(n):
            return bytes((n >> shift) & 127 for shift in (21, 14, 7, 0))

        def frame(name, value):
            return name + size(len(value)) + bytes(2) + value

        def tag(body):
            return b"ID3\x04\0\0" + size(len(body)) + body + b"mpeg payload"

        title = frame(b"TIT2", b"title")
        art = frame(b"APIC", b"x" * 17000)
        other = frame(b"TPE1", b"artist") + bytes(20)
        tracks = {
            "covered": tag(title + art + other),
            "bare": tag(title + other),
            "multiple": tag(art + art),
            "flagged": tag(art).replace(b"ID3\x04\0\0", b"ID3\x04\0\x40"),
            "invalid": tag(art + b"junk"),
            "truncated": tag(art)[:-32],
            "other": b"unknown",
        }
        with tempfile.TemporaryDirectory(prefix="ost copies ") as tmp:
            root = Path(tmp)
            build = root / "build"
            build.mkdir()
            for name in ("AuthoredMusic.targets", "PrepareOstCopies.cs"):
                shutil.copyfile(REPO / "build" / name, build / name)
            source = root / "XSharp/Assets/Sounds/OST/X1"
            source.mkdir(parents=True)
            for key, data in tracks.items():
                (source / (key + ".mp3")).write_bytes(data)
            project = root / "test.proj"
            project.write_text("""<Project>
              <PropertyGroup><IntermediateOutputPath>obj/</IntermediateOutputPath></PropertyGroup>
              <ItemGroup>
                <_SourceItemsToCopyToOutputDirectory Include="$(MSBuildProjectDirectory)/XSharp/Assets/Sounds/OST/X1/*.mp3" />
                <ResolvedFileToPublish Include="@(_SourceItemsToCopyToOutputDirectory)" />
              </ItemGroup>
              <Import Project="build/AuthoredMusic.targets" />
              <Target Name="Check" DependsOnTargets="PrepareBuildOst;PreparePublishOst">
                <Copy SourceFiles="@(_SourceItemsToCopyToOutputDirectory)" DestinationFolder="bin" />
                <Copy SourceFiles="@(ResolvedFileToPublish)" DestinationFolder="publish" />
              </Target>
            </Project>""")
            subprocess.run(["dotnet", "msbuild", str(project), "-target:Check", "-nologo"], check=True)
            for key, data in tracks.items():
                filename = key + ".mp3"
                self.assertEqual((source / filename).read_bytes(), data)
                for folder in ("bin", "publish"):
                    expected = tracks["bare"] if key == "covered" else data
                    self.assertEqual((root / folder / filename).read_bytes(), expected)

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
                legacy = Path("Assets/Sounds/X2/X Semi Charged Shot.wav")
                (output / legacy).parent.mkdir(parents=True)
                shutil.copyfile(REPO / "XSharp" / legacy, output / legacy)
            command = ["dotnet", "msbuild", str(project), "-nologo",
                       "-target:PrunePenguinBuildMusic;PrunePenguinPublishMusic",
                       f"-p:TargetDir={build.as_posix()}/", f"-p:PublishDir={publish.as_posix()}/"]
            result = subprocess.run(command, capture_output=True, text=True)
            self.assertEqual(0, result.returncode, result.stdout + result.stderr)
            for output in (build, publish):
                self.assertFalse((output / legacy).exists())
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

    def test_demo_native_copy_preserves_shared_sandbox_outputs(self):
        project = REPO / "XSharpDemo/XSharpDemo.csproj"
        markers = ("X1/Music/preserve.txt", "X2/Sfx/preserve.txt", "X3/Music/preserve.txt")
        with tempfile.TemporaryDirectory(prefix="xsharp-copy-target-") as folder:
            root = Path(folder)
            source = root / "source"
            source.mkdir()
            (source / "README.md").write_bytes(b"demo copy marker")
            # Run each target separately so a refusal at build time cannot mask publication.
            for target in ("Output", "Publish"):
                for shared in (False, True):
                    with self.subTest(target=target, shared=shared):
                        case = root / f"{target}-{shared}"
                        build, publish = case / "build", case / "publish"
                        output = build if target == "Output" else publish
                        native = output / "Assets/Sounds/Native"
                        for relative in markers:
                            path = native / relative
                            path.parent.mkdir(parents=True, exist_ok=True)
                            path.write_bytes(relative.encode("ascii"))
                        (output / "XSharpDemo.dll").touch()
                        (output / "XSharp.Assets.X1.dll").touch()
                        if shared:
                            (output / "XSharp.LevelSandbox.dll").touch()

                        command = ["dotnet", "msbuild", str(project), "-nologo",
                                   f"-target:CopyXSharpNativeAudioTo{target}",
                                   f"-p:TargetDir={build.as_posix()}/", f"-p:PublishDir={publish.as_posix()}/",
                                   f"-p:XSharpNativeAudioRoot={source}", "-p:XSharpNativeMusicFormat=source"]
                        result = subprocess.run(command, capture_output=True, text=True)
                        log = result.stdout + result.stderr
                        copied = native / "README.md"
                        if shared:
                            if result.returncode:
                                self.assertRegex(log, r"(?i)sandbox|shared", log)
                                self.assertFalse(copied.exists(), log)
                            for relative in markers:
                                self.assertTrue((native / relative).is_file(), relative)
                                self.assertEqual(relative.encode("ascii"), (native / relative).read_bytes())
                        else:
                            self.assertEqual(0, result.returncode, log)
                            self.assertEqual(b"demo copy marker", copied.read_bytes())
                            for relative in markers:
                                self.assertFalse((native / relative).exists(), relative)

    def test_deduplicates_only_unmodified_embedded_effects_in_demo_outputs(self):
        with tempfile.TemporaryDirectory(prefix="xsharp-native-dedup-") as folder:
            root = Path(folder)
            source, build, publish = (root / n for n in ("source", "build", "publish"))
            clip = Path("X1/Sfx/Clips/test.wav")
            custom = Path("X1/Sfx/Clips/custom.wav")
            new = Path("X1/Sfx/Clips/new.wav")
            (source / clip).parent.mkdir(parents=True)
            for name in (clip, custom, new):
                (source / name).write_bytes(b"original")
            for output in (build, publish):
                native = output / "Assets/Sounds/Native"
                (native / clip).parent.mkdir(parents=True)
                (output / "XSharpDemo.dll").touch()
                (output / "XSharp.Assets.X1.dll").touch()
                (native / clip).write_bytes(b"original")
                (native / custom).write_bytes(b"modified")
            command = ["dotnet", "msbuild", str(REPO / "XSharpDemo/XSharpDemo.csproj"), "-nologo",
                       "-target:CopyXSharpNativeAudioToOutput;CopyXSharpNativeAudioToPublish",
                       f"-p:TargetDir={build.as_posix()}/", f"-p:PublishDir={publish.as_posix()}/",
                       f"-p:XSharpNativeAudioRoot={source}", "-p:XSharpNativeMusicFormat=source"]
            result = subprocess.run(command, capture_output=True, text=True)
            self.assertEqual(0, result.returncode, result.stdout + result.stderr)
            for output in (build, publish):
                native = output / "Assets/Sounds/Native"
                self.assertFalse((native / clip).exists())
                self.assertFalse((native / new).exists())
                self.assertEqual(b"modified", (native / custom).read_bytes())
            self.assertEqual(b"original", (source / clip).read_bytes())


@unittest.skipUnless(shutil.which("pwsh"), "PowerShell 7 is required")
@unittest.skipUnless(shutil.which("dotnet"), "The .NET SDK is required for the asset fixture")
class ReleasePackagePolicyTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        # Compile a resource-only fixture once. No ROM, original media or host build needed.
        temp = tempfile.TemporaryDirectory(prefix="xsharp-demo-bank-")
        cls.addClassCleanup(temp.cleanup)
        root = Path(temp.name)
        data = b"synthetic-audio"
        (root / "shot.bin").write_bytes(data)
        (root / "common.json").write_text(json.dumps({"entries": [
            {"id": 4, "file": "../Clips/shot.flac", "sha256": hashlib.sha256(data).hexdigest()}
        ]}), encoding="utf-8")
        (root / "catalog.json").write_text("{}", encoding="utf-8")
        (root / "aliases.json").write_text("{}", encoding="utf-8")
        (root / "Bank.csproj").write_text("""<Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup><TargetFramework>net9.0</TargetFramework></PropertyGroup>
          <ItemGroup>
            <EmbeddedResource Include="shot.bin" LogicalName="Sounds/Native/X1/Sfx/Clips/shot.flac" />
            <EmbeddedResource Include="common.json" LogicalName="Sounds/Native/X1/Sfx/Common/manifest.json" />
            <EmbeddedResource Include="catalog.json" LogicalName="Sounds/Native/X1/source-catalog.json" />
            <EmbeddedResource Include="aliases.json" LogicalName="Sounds/Native/X1/Sfx/context-aliases.json" />
          </ItemGroup>
        </Project>""", encoding="utf-8")
        subprocess.run(["dotnet", "build", "Bank.csproj", "--nologo", "-v:q", "-p:NuGetAudit=false"],
                       cwd=root, check=True)
        cls.bank = (root / "bin/Debug/net9.0/Bank.dll").read_bytes()

        # Mirror the engine's transitive X1 WAV copy list using names only.
        # The demo excludes the legacy X2 shot and six OST tracks, no X1 WAVs.
        project = ET.parse(REPO / "XSharp/XSharp.csproj")
        cls.demo_effects = set()
        for item in project.findall("./ItemGroup/Content[@Include]"):
            if item.findtext("CopyToOutputDirectory") not in ("Always", "PreserveNewest", "IfDifferent"):
                continue
            effect = Path(unquote(item.attrib["Include"]).replace("\\", "/"))
            if effect.parent == Path("Assets/Sounds/X1") and effect.suffix.lower() == ".wav":
                cls.demo_effects.add(effect)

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
            if output == self.demo:
                (self.demo / "XSharp.Assets.X1.dll").write_bytes(self.bank)
                continue
            for game in games:
                for manifest in ("source-catalog.json", "Sfx/context-aliases.json", "Sfx/Common/manifest.json"):
                    self.write(output / "Assets/Sounds/Native" / game / manifest)
                if output == self.sandbox:
                    self.write(output / "Assets/Sounds/Native" / game / "Music/manifest.json")
        self.ost = self.demo / "Assets/Sounds/OST/X1/12 - Chill Penguin.mp3"
        self.write(self.ost)
        for track in ("19 - Boss Intro.mp3", "20 - Boss Battle.mp3", "21 - Boss Defeated.mp3"):
            self.write(self.ost.parent / track)
        self.write(self.demo / "Assets/Sounds/Native/README.md")
        for effect in self.demo_effects:
            self.write(self.demo / effect)
        self.write(self.sandbox / "Assets/Sounds/OST/X1/05 - Sigma Intro 1.mp3")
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
            env={**os.environ, "GITHUB_WORKSPACE": str(REPO),
                 "DEMO_OUTPUT_PATH": str(self.demo), "SANDBOX_OUTPUT_PATH": str(self.sandbox),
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

    def test_demo_rejects_extra_ost_files_regardless_of_format(self):
        for name in ("unused.flac", "unused.wav", "backup/track.bin"):
            with self.subTest(name=name):
                path = self.ost.parent / name
                self.write(path)
                try:
                    self.rejected("Unused Demo OST")
                finally:
                    path.unlink()

    def test_demo_rejects_loose_music_outside_ost(self):
        for relative in ("Assets/Sounds/NativeMusicMp3/cache/X1/Music/unused.mp3",
                         "Assets/Sounds/X1/unused.flac", "backup/extra.MP3", "backup/stage.wav"):
            with self.subTest(relative=relative):
                path = self.demo / relative
                self.write(path)
                try:
                    self.rejected("Unused Demo OST")
                finally:
                    path.unlink()

    def test_demo_requires_all_declared_x1_effects(self):
        self.assertIn(Path("Assets/Sounds/X1/Door Closing.wav"), self.demo_effects)
        for effect in self.demo_effects:
            (self.demo / effect).unlink()
        self.rejected(f"Missing required Demo effects ({len(self.demo_effects)})")

    def test_demo_rejects_a_single_missing_player_effect(self):
        (self.demo / "Assets/Sounds/X1/08 - MMX - X Jump.wav").unlink()
        self.rejected("Missing required Demo effects (1)")

    def test_demo_requires_the_unescaped_effect_path_to_be_a_file(self):
        effect = self.demo / "Assets/Sounds/X1/56 - MMX - Enemy Die (1).wav"
        effect.unlink()
        effect.mkdir()
        self.rejected("Missing required Demo effects (1)")

    def test_demo_rejects_undeclared_x1_wav(self):
        self.write(self.demo / "Assets/Sounds/X1/undeclared-stage.wav")
        self.rejected("Unused Demo OST")

    def test_demo_rejects_wav_listed_without_copy_metadata(self):
        self.write(self.demo / "Assets/Sounds/X1/54 - MMX - Eagle's Tornado.wav")
        self.rejected("Unused Demo OST")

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
        (self.demo / "XSharp.Assets.X1.dll").write_bytes(
            self.bank.replace(b"Common/manifest.json", b"Common/manifest.fake"))
        self.rejected("Missing packaged audio manifest")

    def test_demo_rejects_corrupt_embedded_effect(self):
        (self.demo / "XSharp.Assets.X1.dll").write_bytes(
            self.bank.replace(b"synthetic-audio", b"corrupted-audio"))
        self.rejected("Invalid embedded effect")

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

    def test_demo_rejects_foreign_assembly_in_nested_publish_folder(self):
        for name in ("XSharp.Assets.X2.dll", "XSharp.Assets.X3.Menus.dll"):
            with self.subTest(name=name):
                path = self.demo / "old-publish" / name
                self.write(path)
                self.rejected("Unused game assembly")
                path.unlink()

    def test_demo_rejects_foreign_game_audio(self):
        self.write(self.demo / "Assets/Sounds/Native/X2/Sfx/Common/manifest.json")
        self.rejected("Unused game audio")

    def test_demo_rejects_foreign_legacy_audio(self):
        self.write(self.demo / "Assets/Sounds/X2/X Semi Charged Shot.wav")
        self.rejected("Unused game audio")

    def test_demo_rejects_a_second_copy_of_packaged_effects(self):
        self.write(self.demo / "Assets/Sounds/Native/X1/Sfx/Clips/duplicate.flac")
        self.rejected("Duplicate native audio")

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
        for game in ("X1", "X2", "X3"):
            self.write(self.demo / f"XSharp.Assets.{game}.dll")
            for manifest in ("source-catalog.json", "Sfx/context-aliases.json", "Sfx/Common/manifest.json"):
                self.write(self.demo / "Assets/Sounds/Native" / game / manifest)
        result = self.run_policy(source.stdout)
        self.assertNotEqual(0, result.returncode)
        self.assertIn("Missing packaged audio manifest", result.stdout + result.stderr)
        self.assertIn("Music", result.stdout + result.stderr)


if __name__ == "__main__":
    unittest.main()
