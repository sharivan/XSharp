"""Minimal local libretro host: discard video/audio and expose checked SNES WRAM/snapshots."""

import ctypes as c
from pathlib import Path


class HeadlessSnes:
    def __init__(self, core_path, rom_path, rom):
        self.core = c.CDLL(str(Path(core_path).resolve()))
        self.callbacks = []
        self.buttons = set()
        self.loaded = False
        self.initialized = False
        self.buffer = c.create_string_buffer(rom)
        self.path = str(Path(rom_path).resolve()).encode("utf-8")

        def callback(name, result, arguments, function):
            target = c.CFUNCTYPE(result, *arguments)(function)
            self.callbacks.append(target)
            setter = getattr(self.core, "retro_set_" + name)
            setter.argtypes, setter.restype = [type(target)], None
            setter(target)

        def environment(command, data):
            if command == 3:  # GET_CAN_DUPE
                c.cast(data, c.POINTER(c.c_bool))[0] = True
                return True
            return command in (10, 11, 16, 18, 35)

        def inputs(port, device, index, button):
            if port != 0 or device != 1 or index != 0:
                return 0
            return sum(1 << value for value in self.buttons) if button == 256 else int(button in self.buttons)

        callback("environment", c.c_bool, [c.c_uint, c.c_void_p], environment)
        callback("video_refresh", None, [c.c_void_p, c.c_uint, c.c_uint, c.c_size_t], lambda *_: None)
        callback("audio_sample", None, [c.c_int16, c.c_int16], lambda *_: None)
        callback("audio_sample_batch", c.c_size_t, [c.c_void_p, c.c_size_t], lambda _, count: count)
        callback("input_poll", None, [], lambda: None)
        callback("input_state", c.c_int16, [c.c_uint] * 4, inputs)

        class GameInfo(c.Structure):
            _fields_ = [("path", c.c_char_p), ("data", c.c_void_p), ("size", c.c_size_t), ("meta", c.c_char_p)]

        class SystemInfo(c.Structure):
            _fields_ = [("name", c.c_char_p), ("version", c.c_char_p), ("extensions", c.c_char_p),
                        ("need_fullpath", c.c_bool), ("block_extract", c.c_bool)]

        def bind(name, result, arguments):
            function = getattr(self.core, "retro_" + name)
            function.argtypes, function.restype = arguments, result
            return function

        for name in ("init", "deinit", "run", "unload_game"):
            bind(name, None, [])
        bind("load_game", c.c_bool, [c.POINTER(GameInfo)])
        bind("get_system_info", None, [c.POINTER(SystemInfo)])
        bind("get_memory_size", c.c_size_t, [c.c_uint])
        bind("get_memory_data", c.c_void_p, [c.c_uint])
        bind("set_controller_port_device", None, [c.c_uint, c.c_uint])
        bind("serialize_size", c.c_size_t, [])
        bind("serialize", c.c_bool, [c.c_void_p, c.c_size_t])
        bind("unserialize", c.c_bool, [c.c_void_p, c.c_size_t])
        info = SystemInfo()
        self.core.retro_get_system_info(c.byref(info))
        self.name, self.version = info.name.decode(), info.version.decode()
        try:
            self.core.retro_init()
            self.initialized = True
            game = GameInfo(self.path, c.cast(self.buffer, c.c_void_p), len(rom), None)
            if not self.core.retro_load_game(c.byref(game)):
                raise RuntimeError("The core rejected the ROM.")
            self.loaded = True
            self.core.retro_set_controller_port_device(0, 1)
            self._refresh_ram()
        except BaseException:
            self.close()
            raise

    def _refresh_ram(self):
        if self.core.retro_get_memory_size(2) != 131072:
            raise RuntimeError("Expected 128 KiB of SNES WRAM.")
        pointer = self.core.retro_get_memory_data(2)
        if not pointer:
            raise RuntimeError("The core returned a null WRAM pointer.")
        self.ram = (c.c_ubyte * 131072).from_address(pointer)

    def run(self, buttons=()):
        self.buttons = set(buttons)
        self.core.retro_run()

    def read(self, address, size=1, signed=False):
        if address < 0 or size < 1 or address + size > len(self.ram):
            raise ValueError("WRAM read outside bounds.")
        return int.from_bytes(self.ram[address:address + size], "little", signed=signed)

    def write(self, address, value, size=1):
        raw = value.to_bytes(size, "little")
        if address < 0 or address + size > len(self.ram):
            raise ValueError("WRAM write outside bounds.")
        self.ram[address:address + size] = raw

    def snapshot(self):
        size = self.core.retro_serialize_size()
        if not 0 < size <= 64 * 1024 * 1024:
            raise RuntimeError("Invalid core snapshot size.")
        buffer = c.create_string_buffer(size)
        if not self.core.retro_serialize(buffer, size):
            raise RuntimeError("Snapshot failed.")
        return bytes(buffer)

    def restore(self, state):
        buffer = c.create_string_buffer(state)
        if not self.core.retro_unserialize(buffer, len(state)):
            raise RuntimeError("Snapshot restoration failed.")
        self._refresh_ram()

    def close(self):
        if self.loaded:
            self.core.retro_unload_game()
            self.loaded = False
        if self.initialized:
            self.core.retro_deinit()
            self.initialized = False

    def __enter__(self):
        return self

    def __exit__(self, *_):
        self.close()
