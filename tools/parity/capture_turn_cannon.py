"""Capture original X1 USA cannon updates through a local Snes9x libretro core.

The experiment injects a cannon into an idle intro-stage scene. The optional
parent is an inactive object slot used only to observe its pause flag. This
isolates the cannon's cycle; it does not validate rolling-platform movement.
No ROM, core, emulator state or user configuration is modified on disk.
"""

import argparse
import csv
import ctypes as c
import hashlib
import json
from pathlib import Path


def capture(rom_path, core_path, output, frames):
    rom = rom_path.read_bytes()
    rom_sha1 = hashlib.sha1(rom).hexdigest().upper()
    if rom_sha1 != "449A00631208FBCC8D58209E66D0D488674B7FB1":
        raise ValueError("This probe requires the headerless Mega Man X USA revision documented in TurnCannonParity.md.")
    core = c.CDLL(str(core_path.resolve()))
    callbacks = []  # Keep native callback targets alive until retro_deinit.
    buttons = set()

    def callback(name, result, arguments):
        def register(function):
            target = c.CFUNCTYPE(result, *arguments)(function)
            callbacks.append(target)
            setter = getattr(core, "retro_set_" + name)
            setter.argtypes = [type(target)]
            setter.restype = None
            setter(target)
            return function
        return register

    @callback("environment", c.c_bool, [c.c_uint, c.c_void_p])
    def environment(command, data):
        if command == 3:  # GET_CAN_DUPE
            c.cast(data, c.POINTER(c.c_bool))[0] = True
            return True
        return command in (10, 11, 16, 18, 35)  # Accepted pixel format/descriptors/variables/geometry.

    @callback("video_refresh", None, [c.c_void_p, c.c_uint, c.c_uint, c.c_size_t])
    def video(*_):
        pass

    @callback("audio_sample", None, [c.c_int16, c.c_int16])
    def audio(*_):
        pass

    @callback("audio_sample_batch", c.c_size_t, [c.c_void_p, c.c_size_t])
    def audio_batch(_, count):
        return count

    @callback("input_poll", None, [])
    def poll():
        pass

    @callback("input_state", c.c_int16, [c.c_uint] * 4)
    def input_state(port, device, index, button):
        if port != 0 or device != 1:
            return 0
        if button == 256:
            return sum(1 << value for value in buttons)
        return int(button in buttons)

    class GameInfo(c.Structure):
        _fields_ = [("path", c.c_char_p), ("data", c.c_void_p), ("size", c.c_size_t), ("meta", c.c_char_p)]

    class SystemInfo(c.Structure):
        _fields_ = [("name", c.c_char_p), ("version", c.c_char_p), ("extensions", c.c_char_p),
                    ("need_fullpath", c.c_bool), ("block_extract", c.c_bool)]

    for name in ("retro_init", "retro_deinit", "retro_run", "retro_unload_game"):
        getattr(core, name).restype = None
        getattr(core, name).argtypes = []
    core.retro_load_game.argtypes = [c.POINTER(GameInfo)]
    core.retro_load_game.restype = c.c_bool
    core.retro_get_system_info.argtypes = [c.POINTER(SystemInfo)]
    core.retro_get_system_info.restype = None
    core.retro_get_memory_data.argtypes = [c.c_uint]
    core.retro_get_memory_data.restype = c.c_void_p
    core.retro_get_memory_size.argtypes = [c.c_uint]
    core.retro_get_memory_size.restype = c.c_size_t
    core.retro_set_controller_port_device.argtypes = [c.c_uint, c.c_uint]
    core.retro_serialize_size.restype = c.c_size_t
    for name in ("retro_serialize", "retro_unserialize"):
        getattr(core, name).argtypes = [c.c_void_p, c.c_size_t]
        getattr(core, name).restype = c.c_bool
    info = SystemInfo()
    core.retro_get_system_info(c.byref(info))
    loaded = False
    core.retro_init()
    try:
        buffer = c.create_string_buffer(rom)
        game = GameInfo(str(rom_path.resolve()).encode(), c.cast(buffer, c.c_void_p), len(rom), None)
        if not core.retro_load_game(c.byref(game)):
            raise RuntimeError("The core could not load the ROM.")
        loaded = True
        core.retro_set_controller_port_device(0, 1)
        if core.retro_get_memory_size(2) != 131072:
            raise RuntimeError("The core did not expose 128 KiB SNES WRAM.")
        ram = (c.c_ubyte * 131072).from_address(core.retro_get_memory_data(2))

        def read(address, size=1):
            return int.from_bytes(ram[address:address + size], "little")

        def write(address, value, size=1):
            for index, byte in enumerate(value.to_bytes(size, "little")):
                ram[address + index] = byte

        # Fixed startup sequence for this revision/core. Fail on a different scene instead of tracing title/menu RAM.
        for frame in range(1500):
            buttons = {3} if frame < 1200 and frame % 120 == 20 else set()
            core.retro_run()
        buttons = set()
        if (read(0xBA9), read(0xBCF), read(0x1E4D, 2), read(0x1E50, 2)) != (2, 16, 0, 256):
            raise RuntimeError("Startup did not reach the expected idle intro-stage state.")
        state_size = core.retro_serialize_size()
        state = c.create_string_buffer(state_size)
        if not core.retro_serialize(state, state_size):
            raise RuntimeError("The core could not snapshot the test scene.")
        output.mkdir(parents=True, exist_ok=True)
        files = {}
        for subtype in (0, 1, 0x80, 0x81):
            if not core.retro_unserialize(state, state_size):
                raise RuntimeError("The core could not restore the test scene.")
            ram = (c.c_ubyte * 131072).from_address(core.retro_get_memory_data(2))
            slot = 0xE68
            parent = 0xEA8
            for offset in range(0x40):
                ram[slot + offset] = 0
                ram[parent + offset] = 0
            write(slot, 1)
            write(slot + 0xA, 0x17)
            write(slot + 0xB, subtype)
            write(slot + 5, read(0x1E4D, 2) + 208, 2)
            write(slot + 8, read(0x1E50, 2) + 64, 2)
            if subtype & 0x80:
                write(slot + 0x33, parent, 2)
            rows = []
            for frame in range(frames):
                core.retro_run()
                if read(slot) != 1 or read(slot + 0xA) != 0x17:
                    raise RuntimeError(f"Cannon was removed or replaced at frame {frame}.")
                rows.append([frame, *[read(slot + offset, size) for offset, size in
                             ((0, 1), (1, 1), (2, 1), (0xF, 1), (0x13, 1), (0x14, 2), (0x17, 1), (0x39, 1))],
                             read(parent + 0x36)])
            name = f"turn-cannon-original-{subtype:02x}.csv"
            with (output / name).open("w", newline="", encoding="utf-8") as stream:
                writer = csv.writer(stream)
                writer.writerow("frame active state substate flags timer pointer image countdown base_pause".split())
                writer.writerows(rows)
            files[name] = hashlib.sha256((output / name).read_bytes()).hexdigest().upper()
        metadata = {"rom_sha1": rom_sha1, "core_sha256": hashlib.sha256(core_path.read_bytes()).hexdigest().upper(),
                    "core": info.name.decode(), "version": info.version.decode(), "frames": frames,
                    "slot": "7E:0E68", "parent_pause": "7E:0EDE", "files_sha256": files}
        (output / "capture.json").write_text(json.dumps(metadata, indent=2) + "\n", encoding="utf-8")
        print(json.dumps(metadata, indent=2))
    finally:
        if loaded:
            core.retro_unload_game()
        core.retro_deinit()


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", required=True, type=Path)
    parser.add_argument("--core", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    parser.add_argument("--frames", type=int, default=500)
    args = parser.parse_args()
    if not 227 <= args.frames <= 100000:
        parser.error("--frames must be between 227 and 100000")
    capture(args.rom, args.core, args.output, args.frames)
