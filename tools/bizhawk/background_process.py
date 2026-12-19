"""Launch automated BizHawk instances on a private, non-input Windows desktop.

SW_HIDE alone is insufficient: EmuHawk can activate its form after startup.
An isolated desktop lets it create/render windows without taking the user's
foreground. No desktop switch, global focus setting or user config is changed.
"""
import ctypes
from ctypes import wintypes
import os
import subprocess
import types
import uuid


def configure_visual_capture(config):
    """Keep each frameadvance paired with a new PPU presentation in a private config."""
    config.update(SoundEnabled=False, SoundThrottle=False, ClockThrottle=True,
                  VSyncThrottle=False, SuperHawkThrottle=False, Unthrottled=False,
                  SpeedPercent=100, SpeedPercentAlternate=100, TurboSeek=False, RunInBackground=True,
                  AcceptBackgroundInput=False, SingleInstanceMode=False, StartPaused=True,
                  SkipLagFrame=False, FrameSkip=0, AutoMinimizeSkipping=False)


class _Desktop:
    def __init__(self):
        self.name = "XSharp.BizHawk." + uuid.uuid4().hex
        self.api = ctypes.WinDLL("user32", use_last_error=True)
        self.api.CreateDesktopW.argtypes = [wintypes.LPCWSTR, wintypes.LPCWSTR, ctypes.c_void_p,
                                           wintypes.DWORD, wintypes.DWORD, ctypes.c_void_p]
        self.api.CreateDesktopW.restype = wintypes.HANDLE
        self.api.CloseDesktop.argtypes = [wintypes.HANDLE]
        self.api.CloseDesktop.restype = wintypes.BOOL
        self.handle = self.api.CreateDesktopW(self.name, None, None, 0, 0x01FF, None)
        if not self.handle:
            raise ctypes.WinError(ctypes.get_last_error())

    def close(self):
        if self.handle:
            self.api.CloseDesktop(self.handle)
            self.handle = None


class _StartupInfo(ctypes.Structure):
    _fields_ = [("cb",wintypes.DWORD),("lpReserved",wintypes.LPWSTR),("lpDesktop",wintypes.LPWSTR),("lpTitle",wintypes.LPWSTR),
                ("dwX",wintypes.DWORD),("dwY",wintypes.DWORD),("dwXSize",wintypes.DWORD),("dwYSize",wintypes.DWORD),
                ("dwXCountChars",wintypes.DWORD),("dwYCountChars",wintypes.DWORD),("dwFillAttribute",wintypes.DWORD),
                ("dwFlags",wintypes.DWORD),("wShowWindow",wintypes.WORD),("cbReserved2",wintypes.WORD),
                ("lpReserved2",ctypes.c_void_p),("hStdInput",wintypes.HANDLE),("hStdOutput",wintypes.HANDLE),("hStdError",wintypes.HANDLE)]


class _StartupInfoEx(ctypes.Structure):
    _fields_ = [("StartupInfo",_StartupInfo),("lpAttributeList",ctypes.c_void_p)]


class _ProcessInfo(ctypes.Structure):
    _fields_ = [("hProcess",wintypes.HANDLE),("hThread",wintypes.HANDLE),("pid",wintypes.DWORD),("tid",wintypes.DWORD)]


class _CreationApi:
    """Replace only this Popen instance's CreateProcess call, not global APIs.

    CPython's wrapper omits STARTUPINFO.lpDesktop. All ordinary subprocess
    quoting, handle filtering, pipe cleanup and process ownership stay in Popen.
    """
    def __init__(self, original, desktop):
        self.original, self.desktop = original, desktop

    def __getattr__(self, name):
        return getattr(self.original, name)

    def CreateProcess(self, executable, command, process_security, thread_security, inherit, flags, environment, cwd, startup):
        if process_security is not None or thread_security is not None:
            raise ValueError("Custom process security is unsupported by the background emulator launcher")
        api = ctypes.WinDLL("kernel32", use_last_error=True)
        api.CreateProcessW.argtypes = [wintypes.LPCWSTR,wintypes.LPWSTR,ctypes.c_void_p,ctypes.c_void_p,wintypes.BOOL,
            wintypes.DWORD,ctypes.c_void_p,wintypes.LPCWSTR,ctypes.c_void_p,ctypes.POINTER(_ProcessInfo)]
        api.CreateProcessW.restype = wintypes.BOOL
        api.InitializeProcThreadAttributeList.argtypes = [ctypes.c_void_p,wintypes.DWORD,wintypes.DWORD,ctypes.POINTER(ctypes.c_size_t)]
        api.InitializeProcThreadAttributeList.restype = wintypes.BOOL
        api.UpdateProcThreadAttribute.argtypes = [ctypes.c_void_p,wintypes.DWORD,ctypes.c_size_t,ctypes.c_void_p,
            ctypes.c_size_t,ctypes.c_void_p,ctypes.c_void_p]
        api.UpdateProcThreadAttribute.restype = wintypes.BOOL
        api.DeleteProcThreadAttributeList.argtypes = [ctypes.c_void_p]
        info = _StartupInfoEx(); info.StartupInfo.cb = ctypes.sizeof(info)
        info.StartupInfo.lpDesktop = self.desktop.name
        for name in ("dwFlags","wShowWindow","hStdInput","hStdOutput","hStdError"):
            setattr(info.StartupInfo, name, getattr(startup, name) or 0)
        attributes = startup.lpAttributeList or {}
        if set(attributes) - {"handle_list"}:
            raise ValueError("Unsupported background process attribute")
        allocation = None
        try:
            handles = attributes.get("handle_list")
            if handles:
                size = ctypes.c_size_t()
                api.InitializeProcThreadAttributeList(None, 1, 0, ctypes.byref(size))
                allocation = ctypes.create_string_buffer(size.value)
                if not api.InitializeProcThreadAttributeList(allocation, 1, 0, ctypes.byref(size)):
                    raise ctypes.WinError(ctypes.get_last_error())
                info.lpAttributeList = ctypes.cast(allocation, ctypes.c_void_p)
                handle_array = (wintypes.HANDLE * len(handles))(*handles)
                if not api.UpdateProcThreadAttribute(info.lpAttributeList, 0, 0x20002, handle_array, ctypes.sizeof(handle_array), None, None):
                    raise ctypes.WinError(ctypes.get_last_error())
            block = None if environment is None else ctypes.create_unicode_buffer(
                "\0".join(key + "=" + value for key,value in sorted(environment.items(),key=lambda item:item[0].upper())) + "\0\0")
            line = ctypes.create_unicode_buffer(command)
            process = _ProcessInfo()
            if not api.CreateProcessW(executable, line, None, None, inherit, flags | 0x00080000 | 0x00000400,
                block, cwd, ctypes.byref(info), ctypes.byref(process)):
                raise ctypes.WinError(ctypes.get_last_error())
            return process.hProcess, process.hThread, process.pid, process.tid
        finally:
            if info.lpAttributeList:
                api.DeleteProcThreadAttributeList(info.lpAttributeList)


class BackgroundProcess(subprocess.Popen):
    """Popen lifetime owns its private desktop until the child has exited.

    Keep the handle across startup: closing it immediately after CreateProcess
    races the child's opening of its GUI desktop. Failed launches close it too.
    """
    def __init__(self, args, **kwargs):
        self._desktop = None
        if os.name == "nt":
            self._desktop = _Desktop()
            startup = kwargs.get("startupinfo") or subprocess.STARTUPINFO()
            startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
            startup.wShowWindow = 0
            kwargs["startupinfo"] = startup
            kwargs["env"] = dict(kwargs.get("env") or os.environ, __COMPAT_LAYER="RunAsInvoker")
        try:
            if self._desktop is not None:
                original = subprocess.Popen._execute_child
                namespace = dict(original.__globals__)
                namespace["_winapi"] = _CreationApi(namespace["_winapi"], self._desktop)
                execute = types.FunctionType(original.__code__, namespace, original.__name__, original.__defaults__, original.__closure__)
                self._execute_child = types.MethodType(execute, self)
            super().__init__(args, **kwargs)
        except BaseException:
            self._close_desktop()
            raise

    def _close_desktop(self):
        if self._desktop is not None:
            self._desktop.close()
            self._desktop = None

    def poll(self):
        result = super().poll()
        if result is not None:
            self._close_desktop()
        return result

    def wait(self, timeout=None):
        result = super().wait(timeout=timeout)
        self._close_desktop()
        return result


def run_background(args, *, timeout=None, check=False, **kwargs):
    """The run/check/timeout subset used by the repository's capture tools."""
    with BackgroundProcess(args, **kwargs) as process:
        try:
            output, error = process.communicate(timeout=timeout)
        except BaseException:
            process.kill()
            process.communicate()
            raise
        result = subprocess.CompletedProcess(args, process.returncode, output, error)
        if check:
            result.check_returncode()
        return result
