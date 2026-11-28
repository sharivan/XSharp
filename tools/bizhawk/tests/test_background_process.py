"""Validate background process lifetime without changing the user's desktop."""
import importlib.util
import os
from pathlib import Path
import subprocess
import sys
import unittest
from unittest.mock import patch

spec = importlib.util.spec_from_file_location("background_process", Path(__file__).resolve().parents[1] / "background_process.py")
background = importlib.util.module_from_spec(spec)
spec.loader.exec_module(background)


@unittest.skipUnless(os.name == "nt", "Private GUI desktops require Windows")
class BackgroundTests(unittest.TestCase):
    def setUp(self):
        self.desktops = []
        original = background._Desktop
        def create():
            result = original()
            self.desktops.append(result)
            return result
        self.factory = patch.object(background, "_Desktop", side_effect=create)
        self.factory.start()

    def tearDown(self):
        self.factory.stop()
        self.assertTrue(self.desktops)
        self.assertTrue(all(desktop.handle is None for desktop in self.desktops))

    def test_success_closes_the_private_desktop_after_collecting_output(self):
        result = background.run_background([sys.executable, "-c", "print('ready')"], stdout=subprocess.PIPE, text=True, check=True)
        self.assertEqual("ready", result.stdout.strip())
        self.assertEqual(0, result.returncode)

    def test_child_really_inherits_the_private_desktop(self):
        script = """
import ctypes
from ctypes import wintypes
api=ctypes.WinDLL('user32');kernel=ctypes.WinDLL('kernel32')
api.GetThreadDesktop.argtypes=[wintypes.DWORD];api.GetThreadDesktop.restype=wintypes.HANDLE
api.GetUserObjectInformationW.argtypes=[wintypes.HANDLE,ctypes.c_int,ctypes.c_void_p,wintypes.DWORD,ctypes.POINTER(wintypes.DWORD)]
name=ctypes.create_unicode_buffer(256);needed=wintypes.DWORD()
assert api.GetUserObjectInformationW(api.GetThreadDesktop(kernel.GetCurrentThreadId()),2,name,ctypes.sizeof(name),ctypes.byref(needed))
print(name.value)
"""
        result = background.run_background([sys.executable, "-c", script], stdout=subprocess.PIPE, text=True, check=True)
        self.assertEqual(self.desktops[0].name, result.stdout.strip())

    def test_failed_creation_also_closes_the_desktop(self):
        with self.assertRaises(OSError):
            background.BackgroundProcess([str(Path(__file__).with_name("missing-emulator.exe"))])

    def test_timeout_terminates_the_child_before_releasing_its_desktop(self):
        with self.assertRaises(subprocess.TimeoutExpired):
            background.run_background([sys.executable, "-c", "import time;time.sleep(30)"], timeout=0.1)

    def test_nonzero_exit_preserves_the_checked_process_contract(self):
        with self.assertRaises(subprocess.CalledProcessError) as error:
            background.run_background([sys.executable, "-c", "raise SystemExit(7)"], check=True)
        self.assertEqual(7, error.exception.returncode)


if __name__ == "__main__":
    unittest.main()
