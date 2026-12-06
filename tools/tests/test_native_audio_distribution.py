"""Exercise the actual MSBuild audio-copy targets without building the game."""
from pathlib import Path
import subprocess
import tempfile
import unittest
import xml.etree.ElementTree as ET

REPO = Path(__file__).resolve().parents[2]


class NativeAudioDistributionTests(unittest.TestCase):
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

    def build(self, music=None, source=None, games=None):
        args = ["dotnet", "msbuild", str(self.project), "-nologo", "-v:quiet",
                "-t:CopyXSharpNativeAudioToOutput;CopyXSharpNativeAudioToPublish"]
        if music is not None:
            args.append("-p:XSharpNativeAudioIncludeMusic=" + str(music).lower())
        if games is not None:
            args.append("-p:XSharpNativeAudioGames=" + games.replace(";", "%3B"))
        if source is not None:
            args.append("-p:XSharpNativeAudioRoot=" + str(source))
        subprocess.run(args, check=True, stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True)

    def assets(self, root):
        return root / "Assets/Sounds/Native"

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


if __name__ == "__main__":
    unittest.main()
