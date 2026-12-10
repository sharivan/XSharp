"""Run the real native-SDL MSBuild target without PowerShell7 in PATH.

The cached binary is a tiny hash-validated fixture: no source download, C++
compiler, engine, original asset or user configuration is required by this test.
"""
import hashlib
import json
import os
from pathlib import Path
import shutil
import subprocess
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
DOTNET = shutil.which("dotnet")
WINDOWS_PS = Path(os.environ.get("SystemRoot", "C:/Windows")) / "System32/WindowsPowerShell/v1.0/powershell.exe"


@unittest.skipUnless(os.name == "nt" and DOTNET and WINDOWS_PS.is_file(), "Requires Windows PowerShell and dotnet")
class NativeSdlPowerShellTests(unittest.TestCase):
    def setUp(self):
        self.temporary = tempfile.TemporaryDirectory(prefix="xsharp native powershell ")
        self.addCleanup(self.temporary.cleanup)
        self.root = Path(self.temporary.name)
        project = self.root / "XSharpSDL"
        tools = self.root / "tools"
        project.mkdir(); tools.mkdir()
        self.project = project / "XSharpSDL.csproj"
        shutil.copyfile(ROOT / "XSharpSDL/XSharpSDL.csproj", self.project)
        shutil.copyfile(ROOT / "tools/Build-NativeSDL.ps1", tools / "Build-NativeSDL.ps1")
        shutil.copyfile(ROOT / "tools/NativeSDL.Patch.ps1", tools / "NativeSDL.Patch.ps1")
        shutil.copyfile(ROOT / "tools/NativeSDL.ColorLookup.ps1", tools / "NativeSDL.ColorLookup.ps1")
        (tools / "native").mkdir()
        shutil.copyfile(ROOT / "tools/native/ColorLookup.hlsl", tools / "native/ColorLookup.hlsl")
        native = project / "native/win-x64"
        native.mkdir(parents=True)
        binary = b"cached binary fixture; not a distributable SDL library"
        (native / "SDL2.dll").write_bytes(binary)
        (native / "SDL2-LICENSE.txt").write_text("fixture", encoding="utf-8")
        (native / "build.json").write_text(json.dumps({
            "sourceSha256": "7A3C207B8509EDC487D658DF357AD764CD852D68FE248D307B25C0741D52FDF0",
            "patch": "xsharp-color-lut-v2", "architecture": "x64",
            "patchSourceFingerprint": ":".join(hashlib.sha256((tools / name).read_bytes()).hexdigest().upper()
                for name in ("NativeSDL.Patch.ps1", "NativeSDL.ColorLookup.ps1", "native/ColorLookup.hlsl")),
            "binarySha256": hashlib.sha256(binary).hexdigest().upper(),
        }), encoding="utf-8")
        self.environment = dict(os.environ)
        self.environment["PATH"] = os.pathsep.join(part for part in os.environ["PATH"].split(os.pathsep)
            if part and not (Path(part.strip('"')) / "pwsh.exe").is_file())
        self.assertIsNone(shutil.which("pwsh", path=self.environment["PATH"]))

    def run_target(self, *extra):
        return subprocess.run([DOTNET, "msbuild", str(self.project), "-nologo", "-verbosity:detailed",
            "-t:BuildXSharpNativeSDL", "-p:Configuration=Release", *extra],
            cwd=self.root, env=self.environment, capture_output=True, text=True, timeout=60)

    def test_release_native_target_uses_system_powershell_without_pwsh_on_path(self):
        result = self.run_target()
        self.assertEqual(0, result.returncode, (result.stdout + result.stderr)[-7000:])
        self.assertIn("Using cached SDL2 release-2.32.10", result.stdout)

    def test_explicit_interpreter_override_is_not_silently_ignored(self):
        missing = self.root / "missing native shell.exe"
        result = self.run_target("-p:XSharpNativePowerShell=" + str(missing))
        self.assertNotEqual(0, result.returncode, result.stdout + result.stderr)
        self.assertIn(str(missing), result.stdout + result.stderr)

    def run_patch(self, text):
        source = self.root / "native source.c"
        source.write_bytes(text.encode("utf-8"))
        runner = self.root / "apply patch.ps1"
        helper = (self.root / "tools/NativeSDL.Patch.ps1").as_posix().replace("'", "''")
        target = source.as_posix().replace("'", "''")
        runner.write_text(f"$ErrorActionPreference='Stop'\n. '{helper}'\nSet-XSharpSdlAdapterSource -Path '{target}'\n", encoding="utf-8")
        result = subprocess.run([str(WINDOWS_PS), "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass",
            "-File", str(runner)], env=self.environment, capture_output=True, text=True, timeout=30)
        return result, source

    def test_adapter_patch_is_idempotent_across_lf_and_crlf(self):
        upstream = "header\nresult = IDXGIFactory2_EnumAdapters(data->dxgiFactory, 0, &data->dxgiAdapter);\nfooter\n"
        result, source = self.run_patch(upstream)
        self.assertEqual(0, result.returncode, result.stdout + result.stderr)
        first = source.read_text(encoding="utf-8")
        self.assertIn('SDL_GetHint("XSHARP_D3D11_ADAPTER")', first)
        self.assertNotIn("EnumAdapters(data->dxgiFactory, 0,", first)
        crlf = first.replace("\n", "\r\n")
        result, source = self.run_patch(crlf)
        self.assertEqual(0, result.returncode, result.stdout + result.stderr)
        self.assertEqual(crlf.encode("utf-8"), source.read_bytes())

    def test_unreviewed_native_source_is_rejected_without_rewriting(self):
        text = "unreviewed vendor source\r\n"
        result, source = self.run_patch(text)
        self.assertNotEqual(0, result.returncode)
        self.assertIn("Unexpected SDL adapter-selection source", result.stdout + result.stderr)
        self.assertEqual(text.encode("utf-8"), source.read_bytes())

    def test_color_patch_replacement_is_strict_and_idempotent(self):
        source = self.root / "color source.c"
        source.write_text("before\nold marker\nafter\n", encoding="utf-8")
        helper = (self.root / "tools/NativeSDL.ColorLookup.ps1").as_posix().replace("'", "''")
        target = source.as_posix().replace("'", "''")
        code = (f"$ErrorActionPreference='Stop'; . '{helper}'; "
                f"Update-XSharpNativeSource '{target}' 'old marker' 'new reviewed marker'; "
                f"Update-XSharpNativeSource '{target}' 'old marker' 'new reviewed marker'")
        result = subprocess.run([str(WINDOWS_PS), "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-Command", code],
                                capture_output=True, text=True, timeout=30)
        self.assertEqual(0, result.returncode, result.stdout + result.stderr)
        self.assertEqual("before\nnew reviewed marker\nafter\n", source.read_text(encoding="utf-8"))
        ambiguous = b"old marker\nold marker\n"
        source.write_bytes(ambiguous)
        result = subprocess.run([str(WINDOWS_PS), "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass", "-Command", code],
                                capture_output=True, text=True, timeout=30)
        self.assertNotEqual(0, result.returncode)
        self.assertEqual(ambiguous, source.read_bytes())

    def test_changed_shader_invalidates_the_native_binary_receipt(self):
        (self.root / "tools/native/ColorLookup.hlsl").write_text("changed shader fixture", encoding="utf-8")
        cache = self.root / "cache"
        cache.mkdir()
        (cache / "release-2.32.10.zip").write_bytes(b"invalid offline archive fixture")
        result = subprocess.run([str(WINDOWS_PS), "-NoProfile", "-NonInteractive", "-ExecutionPolicy", "Bypass",
            "-File", str(self.root / "tools/Build-NativeSDL.ps1"), "-CacheDirectory", str(cache)],
            env=self.environment, capture_output=True, text=True, timeout=30)
        self.assertNotEqual(0, result.returncode)
        self.assertIn("SDL source archive hash mismatch", result.stdout + result.stderr)
        self.assertNotIn("Using cached SDL2", result.stdout)


if __name__ == "__main__":
    unittest.main()
