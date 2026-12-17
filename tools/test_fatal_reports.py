"""Exercise both Release hosts before a window or audio device is created."""
import os
from pathlib import Path
import subprocess
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[1]


@unittest.skipUnless(os.name == "nt", "Windows desktop hosts")
class FatalReports(unittest.TestCase):
    def test_release_startup_failures(self):
        reports = Path(os.environ["LOCALAPPDATA"]) / "XSharp/Crashes"
        for host, dump in (("XSharpDemo", False), ("XSharp.LevelSandbox", True)):
            with self.subTest(host=host), tempfile.TemporaryDirectory() as temp:
                path = ROOT / host / "bin/Release/net9.0-windows7.0" / (host + ".dll")
                self.assertTrue(path.exists(), f"Build {host} in Release first")
                marker = Path(temp) / "missing-content-root"
                diagnostics = Path(temp) / "editor.txt"
                args = ["dotnet", str(path), f"--content-root={marker}"]
                if dump:
                    args.append(f"--editor-diagnostics={diagnostics}")
                with subprocess.Popen(args, env=dict(os.environ, XSHARP_CRASH_DUMP=str(int(dump))),
                                      stderr=subprocess.PIPE, creationflags=subprocess.CREATE_NO_WINDOW) as process:
                    _, stderr = process.communicate(timeout=45)
                    self.assertEqual(1, process.returncode, stderr)
                matches = [file for file in reports.glob(f"{host}-*-{process.pid}-*.log")
                           if str(marker) in file.read_text(encoding="utf-8")]
                self.assertEqual(1, len(matches))
                log, = matches
                text = log.read_text(encoding="utf-8")
                self.assertIn("DirectoryNotFoundException", text)
                self.assertIn("Program.MainCore", text)
                snapshot = log.with_suffix(".dmp")
                self.assertEqual(dump, snapshot.exists(), text)
                if dump:
                    self.assertIn(str(marker), diagnostics.read_text(encoding="utf-8"))
                    with snapshot.open("rb") as stream:
                        self.assertEqual(b"MDMP", stream.read(4))
                    snapshot.unlink()
                log.unlink()


if __name__ == "__main__":
    unittest.main()
