"""Exercise the actual MSBuild audio-copy targets without building the game."""
from pathlib import Path
import subprocess
import tempfile
import unittest
import xml.etree.ElementTree as ET
import hashlib
import json
import os
import shutil
import struct
import wave

REPO = Path(__file__).resolve().parents[2]


class NativeMusicImportTests(unittest.TestCase):
    def test_resume_replaces_only_stale_x3_boss_track(self):
        shell = shutil.which("pwsh") or shutil.which("powershell")
        if not shell:
            self.skipTest("PowerShell is unavailable")
        subprocess.run([shell, "-NoProfile", "-NonInteractive", "-File",
                        str(REPO / "tools/Test-NativeMusicResume.ps1")], check=True)


class NativeAudioDistributionTests(unittest.TestCase):
    def copy_extractor_dependencies(self):
        project = ET.parse(REPO / "AudioExtractor/AudioExtractor.csproj")
        for item in project.findall(".//*[@Include]"):
            relative = item.get("Include")
            if relative.startswith("../"):
                target = self.root / "AudioExtractor" / relative
                target.parent.mkdir(parents=True, exist_ok=True)
                shutil.copy(REPO / "AudioExtractor" / relative, target)

    def test_executable_hosts_request_mp3_music_without_changing_lossless_source_assets(self):
        for name in ("XSharpDemo", "XSharp.LevelSandbox"):
            project = ET.parse(REPO / name / (name + ".csproj"))
            self.assertEqual("mp3", project.findtext(".//XSharpNativeMusicFormat"))

    def setUp(self):
        self.temporary = tempfile.TemporaryDirectory(prefix="xsharp-audio-distribution-")
        self.addCleanup(self.temporary.cleanup)
        self.root = Path(self.temporary.name)
        self.source = self.root / "source"
        self.output = self.root / "output"
        self.publish = self.root / "publish"
        for game in ("X1", "X2", "X3"):
            for relative in ("Music/song.flac", "Music/manifest.json", "Sfx/Common/manifest.json",
                             "Sfx/Clips/jump.flac", "Sfx/Clips/jump.clip.json", "source-catalog.json"):
                path = self.source / game / relative
                path.parent.mkdir(parents=True, exist_ok=True)
                path.write_text(game + "/" + relative, encoding="utf-8")
        project = ET.Element("Project")
        properties = ET.SubElement(project, "PropertyGroup")
        for key, value in {"XSharpNativeAudioRoot": self.source,
                           "TargetDir": str(self.output) + "/",
                           "PublishDir": str(self.publish) + "/"}.items():
            ET.SubElement(properties, key).text = str(value)
        ET.SubElement(project, "Import", Project=str(REPO / "build/NativeAudioAssets.targets"))
        self.project = self.root / "fixture.proj"
        ET.ElementTree(project).write(self.project, encoding="utf-8")

    def build(self, music=None, source=None, games=None, distribution=None):
        args = ["dotnet", "msbuild", str(self.project), "-nologo", "-v:quiet",
                "-t:CopyXSharpNativeAudioToOutput;CopyXSharpNativeAudioToPublish"]
        if music is not None:
            args.append("-p:XSharpNativeAudioIncludeMusic=" + str(music).lower())
        if games is not None:
            args.append("-p:XSharpNativeAudioGames=" + games.replace(";", "%3B"))
        if source is not None:
            args.append("-p:XSharpNativeAudioRoot=" + str(source))
        if distribution is not None:
            args.extend(["-p:XSharpNativeMusicFormat=" + distribution,
                         "-p:XSharpNativeMusicCacheRoot=" + str(self.root / "mp3-cache")])
        result = subprocess.run(args, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True)
        if result.returncode:
            raise subprocess.CalledProcessError(result.returncode, args, output=result.stdout, stderr=result.stdout)

    def assets(self, root):
        return root / "Assets/Sounds/Native"

    def test_tool_hash_tracks_code_but_ignores_unrelated_revision_changes(self):
        build = self.root / "build"
        build.mkdir()
        project = build / "NativeAudioExtractor.proj"
        shutil.copy(REPO / "build" / project.name, project)
        tool = self.root / "AudioExtractor"
        tool.mkdir()
        shutil.copy(REPO / "AudioExtractor/AudioExtractor.csproj", tool)
        self.copy_extractor_dependencies()
        (tool / "Data").mkdir()
        (tool / "Data/native-sound-names.json").write_text("{}")
        source = tool / "Program.cs"
        source.write_text("System.Console.WriteLine(1);")

        def fingerprint(revision):
            (tool / "Directory.Build.props").write_text(
                f"<Project><PropertyGroup><SourceRevisionId>{revision}</SourceRevisionId></PropertyGroup></Project>")
            subprocess.run(["dotnet", "msbuild", str(project), "-nologo", "-v:q"], check=True)
            return hashlib.sha256((build / "obj/native-audio-tool/app/XSharp.Tools.Audio.dll").read_bytes()).digest()

        first = fingerprint("a" * 40)
        self.assertEqual(first, fingerprint("b" * 40))
        source.write_text("System.Console.WriteLine(2);")
        self.assertNotEqual(first, fingerprint("b" * 40))

    def test_parallel_asset_projects_build_distribution_tool_once(self):
        # A separate SDK tool records actual build requests, including incremental
        # ones. All three consumers must still run their own distribution pass.
        build = self.root / "build"
        build.mkdir()
        for name in ("NativeAudioAssets.targets", "NativeAudioExtractor.proj"):
            path = REPO / "build" / name
            shutil.copy(path, build)
        tool = self.root / "AudioExtractor"
        tool.mkdir()
        (tool / "AudioExtractor.csproj").write_text("""<Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup><TargetFramework>net9.0</TargetFramework><OutputType>Exe</OutputType>
            <AssemblyName>XSharp.Tools.Audio</AssemblyName></PropertyGroup>
          <Target Name="Record" BeforeTargets="CoreCompile">
            <Touch Files="$(MSBuildProjectDirectory)/$([System.Guid]::NewGuid()).stamp" AlwaysCreate="true" />
          </Target></Project>""")
        (tool / "Program.cs").write_text("""using System;
using System.IO;
var output = args[Array.IndexOf(args, "--output") + 1];
Directory.CreateDirectory(output);
File.WriteAllText(Path.Combine(output, ".source-overrides.txt"), "");
File.WriteAllText(Path.Combine(output, "game.txt"), args[Array.IndexOf(args, "--games") + 1]);
""")
        for game in ("X1", "X2", "X3"):
            (self.root / (game + ".proj")).write_text(f"""<Project>
              <PropertyGroup>
                <XSharpNativeAudioRoot>$(MSBuildThisFileDirectory)source/</XSharpNativeAudioRoot>
                <XSharpNativeMusicCacheRoot>$(MSBuildThisFileDirectory)cache/</XSharpNativeMusicCacheRoot>
                <XSharpNativeMusicFormat>mp3</XSharpNativeMusicFormat>
                <XSharpNativeAudioGames>{game}</XSharpNativeAudioGames>
              </PropertyGroup>
              <Import Project="build/NativeAudioAssets.targets" />
            </Project>""")
        self.project.write_text("""<Project><Target Name="Run">
          <MSBuild Projects="X1.proj;X2.proj;X3.proj" Targets="PrepareXSharpNativeMusic"
                   BuildInParallel="true" />
        </Target></Project>""")
        env = {k: v for k, v in os.environ.items() if k.lower() != "xsharpnativeaudioextractorpath"}
        for prebuilt in (False, True):
            if prebuilt:
                # CI supplies the DLL explicitly. Reuse the first run's product
                # and ensure no tool project is required on the second run.
                binary = next(build.rglob("XSharp.Tools.Audio.runtimeconfig.json"))
                env["XSharpNativeAudioExtractorPath"] = str(binary.with_suffix("").with_suffix(".dll"))
                (build / "NativeAudioExtractor.proj").unlink()
                for receipt in self.root.glob("cache/*/game.txt"):
                    receipt.unlink()
            result = subprocess.run(["dotnet", "msbuild", str(self.project), "-nologo", "-m:3", "-v:q"],
                                    stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True,
                                    errors="replace", env=env)
            self.assertEqual(result.returncode, 0, result.stdout)
            self.assertEqual(len(list(tool.glob("*.stamp"))), 1)
            self.assertEqual(sorted(p.read_text() for p in self.root.glob("cache/*/game.txt")), ["X1", "X2", "X3"])

    def test_full_hosts_keep_music_by_default(self):
        self.build()
        for destination in (self.output, self.publish):
            for source in self.source.rglob("*"):
                if source.is_file():
                    self.assertEqual(source.read_bytes(), (self.assets(destination) / source.relative_to(self.source)).read_bytes())

    def test_effects_only_retains_manifests_and_named_clip_sidecars(self):
        self.build(False)
        for destination in (self.output, self.publish):
            for game in ("X1", "X2", "X3"):
                path = self.assets(destination) / game
                self.assertFalse((path / "Music").exists())
                self.assertTrue((path / "Sfx/Common/manifest.json").is_file())
                self.assertTrue((path / "Sfx/Clips/jump.clip.json").is_file())
                self.assertEqual((path / "Sfx/Clips/jump.flac").read_bytes(), (self.source / game / "Sfx/Clips/jump.flac").read_bytes())

    def test_switching_existing_build_prunes_only_generated_music(self):
        self.build(True)
        for destination in (self.output, self.publish):
            (self.assets(destination) / "keep.txt").write_text("host", encoding="utf-8")
        self.build(False)
        for destination in (self.output, self.publish):
            self.assertFalse(any(self.assets(destination).glob("*/Music")))
            self.assertEqual("host", (self.assets(destination) / "keep.txt").read_text(encoding="utf-8"))
        self.assertTrue((self.source / "X1/Music/song.flac").is_file())
        self.build(True)
        self.assertTrue((self.assets(self.output) / "X1/Music/song.flac").is_file())

    def test_penguin_demo_opts_out_without_changing_sandbox_default(self):
        project = ET.parse(REPO / "XSharpDemo/XSharpDemo.csproj")
        self.assertEqual("false", project.findtext(".//XSharpNativeAudioIncludeMusic"))
        self.assertEqual("X1", project.findtext(".//XSharpNativeAudioGames"))
        sandbox = ET.parse(REPO / "XSharp.LevelSandbox/XSharp.LevelSandbox.csproj")
        self.assertIsNone(sandbox.find(".//XSharpNativeAudioIncludeMusic"))
        self.assertIsNone(sandbox.find(".//XSharpNativeAudioGames"))

    def test_selected_game_copies_only_its_effects_and_metadata(self):
        self.build(False, games="X1")
        for destination in (self.output, self.publish):
            self.assertTrue((self.assets(destination) / "X1/Sfx/Common/manifest.json").is_file())
            self.assertTrue((self.assets(destination) / "X1/source-catalog.json").is_file())
            self.assertFalse((self.assets(destination) / "X1/Music").exists())
            self.assertFalse((self.assets(destination) / "X2").exists())
            self.assertFalse((self.assets(destination) / "X3").exists())

    def test_scope_change_prunes_generated_foreign_audio_and_preserves_source(self):
        self.build(True)
        for destination in (self.output, self.publish):
            (self.assets(destination) / "keep.txt").write_text("host", encoding="utf-8")
        self.build(False, games="X1")
        for destination in (self.output, self.publish):
            self.assertFalse((self.assets(destination) / "X2").exists())
            self.assertFalse((self.assets(destination) / "X3").exists())
            self.assertEqual("host", (self.assets(destination) / "keep.txt").read_text(encoding="utf-8"))
        self.assertTrue((self.source / "X2/Sfx/Clips/jump.flac").is_file())
        self.build(True)
        self.assertTrue((self.assets(self.output) / "X3/Music/song.flac").is_file())

    def test_explicit_multi_game_scope(self):
        self.build(games="X1;X3")
        for destination in (self.output, self.publish):
            self.assertTrue((self.assets(destination) / "X1/Music/song.flac").is_file())
            self.assertTrue((self.assets(destination) / "X3/Music/song.flac").is_file())
            self.assertFalse((self.assets(destination) / "X2").exists())

    def test_invalid_game_scope_fails_before_pruning(self):
        self.build(True)
        with self.assertRaises(subprocess.CalledProcessError):
            self.build(False, games="../X1")
        self.assertTrue((self.assets(self.output) / "X2/Music/song.flac").is_file())

    def test_overlapping_source_is_rejected_before_pruning(self):
        self.build(True)
        with self.assertRaises(subprocess.CalledProcessError):
            self.build(False, source=self.assets(self.output))
        self.assertTrue((self.assets(self.output) / "X1/Music/song.flac").is_file())

    def make_music_fixture(self):
        local = Path(os.getenv("LOCALAPPDATA", ".")) / "XSharp/AudioExtractor/ffmpeg"
        if not (os.getenv("XSHARP_FFMPEG") or shutil.which("ffmpeg") or any(local.rglob("ffmpeg.exe"))):
            self.skipTest("FFmpeg encoder is unavailable")
        # Real short lossless source: exercise encoding, validated overrides and
        # both copy targets. Ordinary effect bytes must remain byte-identical.
        pcm = b"".join(struct.pack("<hh", (i % 32 - 16) * 100, (i % 32 - 16) * 100) for i in range(3204))
        for context, command in (("Music", 17), ("Sfx/Common", 0x5B)):
            directory = self.source / "X2" / context
            if (directory / "song.flac").exists():
                (directory / "song.flac").unlink()
            path = directory / "song.wav"
            with wave.open(str(path), "wb") as audio:
                audio.setparams((2, 2, 32040, 0, "NONE", "not compressed"))
                audio.writeframes(pcm)
            entry = dict(id=command, file="song.wav", sha256=hashlib.sha256(path.read_bytes()).hexdigest().upper(),
                         pcmSha256=hashlib.sha256(pcm).hexdigest().upper(), sampleRate=32040, audioFrames=3204,
                         lossless=True, sequence={"periodTicks": 8},
                         loop=dict(startFrame=512, endFrameExclusive=3204, introTicks=1, periodTicks=8, precisionFrames=512))
            (directory / "manifest.json").write_text(json.dumps(dict(schema=3, game="x2", format="wav", entries=[entry])))
            if command == 0x5B:
                (directory / "song.clip.json").write_text(json.dumps(entry))

    def test_mp3_cache_ignores_catalog_edits_but_detects_converter_edits(self):
        self.make_music_fixture()
        tool = self.root / "AudioExtractor"
        shutil.copytree(REPO / "AudioExtractor", tool, ignore=shutil.ignore_patterns("obj", "bin", ".vs"))
        self.copy_extractor_dependencies()
        binary = self.root / "app" / "XSharp.Tools.Audio.dll"

        def prepare():
            subprocess.run(["dotnet", "build", str(tool / "AudioExtractor.csproj"), "-c", "Release",
                            "--output", str(binary.parent), "--nologo", "-v:q"], check=True)
            result = subprocess.check_output(["dotnet", str(binary), "--prepare-distribution", str(self.source),
                                              "--games", "X2", "--output", str(self.root / "cache")])
            return json.loads(result)["reused"]

        self.assertFalse(prepare())
        before = hashlib.sha256(binary.read_bytes()).digest()
        with (tool / "Data/native-sound-names.json").open("a", encoding="utf-8") as catalog:
            catalog.write(" ")
        self.assertTrue(prepare())
        self.assertNotEqual(before, hashlib.sha256(binary.read_bytes()).digest())
        with (tool / "AudioExport.cs").open("a", encoding="utf-8") as converter:
            converter.write("\n// converter revision\n")
        self.assertFalse(prepare())

    def test_mp3_overlay_updates_build_publish_and_shared_theme_without_touching_source(self):
        self.make_music_fixture()
        original = {p: p.read_bytes() for p in self.source.rglob("*") if p.is_file()}
        self.build(True, games="X2")
        self.build(True, games="X2", distribution="mp3")
        for destination in (self.output, self.publish):
            for context in ("Music", "Sfx/Common"):
                directory = self.assets(destination) / "X2" / context
                self.assertTrue((directory / "song.mp3").is_file())
                self.assertFalse((directory / "song.wav").exists())
                entry = json.loads((directory / "manifest.json").read_text())["entries"][0]
                self.assertEqual("song.mp3", entry["file"])
                self.assertEqual(44100, entry["sampleRate"])
                self.assertEqual(entry["audioFrames"], entry["loop"]["endFrameExclusive"])
            self.assertFalse((self.assets(destination) / ".native-music-cache.json").exists())
            self.assertFalse((self.assets(destination) / "X1").exists())
            clip = self.assets(destination) / "X2/Sfx/Clips/jump.flac"
            self.assertEqual(original[self.source / "X2/Sfx/Clips/jump.flac"], clip.read_bytes())
        self.build(False, games="X2", distribution="mp3")
        for destination in (self.output, self.publish):
            self.assertFalse((self.assets(destination) / "X2/Music").exists())
            self.assertTrue((self.assets(destination) / "X2/Sfx/Common/song.mp3").is_file())
        self.build(True, games="X2", distribution="source")
        for destination in (self.output, self.publish):
            for context in ("Music", "Sfx/Common"):
                directory = self.assets(destination) / "X2" / context
                self.assertTrue((directory / "song.wav").is_file())
                self.assertFalse((directory / "song.mp3").exists())
                self.assertEqual(original[self.source / "X2" / context / "manifest.json"],
                                 (directory / "manifest.json").read_bytes())
        self.assertEqual(original, {p: p.read_bytes() for p in self.source.rglob("*") if p.is_file()})


if __name__ == "__main__":
    unittest.main()
