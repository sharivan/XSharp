"""Read-only X2 and X3 movie measurements in the movie's own installed BizHawk core.

The generated Lua only reads WRAM and, optionally, CPU registers/callbacks. EmuHawk receives a private movie copy,
configuration and writable paths; no input substitution or state conversion occurs.
"""

import argparse
import csv
import hashlib
import json
import shutil
import runpy
import subprocess
import zipfile
from pathlib import Path


_BACKGROUND = runpy.run_path(str(Path(__file__).resolve().parents[1] / "bizhawk" / "background_process.py"))
BackgroundProcess = _BACKGROUND["BackgroundProcess"]
run_background = _BACKGROUND["run_background"]

ROM_SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"


def sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


X3_SHA1 = "B226F7EC59283B05C1E276E2F433893F45027CAC"


def inspect_movie(path, expected_sha1=ROM_SHA1):
    with zipfile.ZipFile(path) as archive:
        header = dict(line.split(" ", 1) for line in archive.read("Header.txt").decode("utf-8-sig").splitlines() if " " in line)
        inputs = [line for line in archive.read("Input Log.txt").decode("utf-8-sig").splitlines() if line.startswith("|")]
        sync = json.loads(archive.read("SyncSettings.json"))
    if header.get("Platform") != "SNES" or header.get("SHA1", "").upper() != expected_sha1:
        raise ValueError("Movie does not match the selected USA WRAM map.")
    if header.get("Core") != "BSNESv115+" or header.get("emuVersion") != "Version 2.11":
        raise ValueError("This capture currently supports BizHawk 2.11 / BSNESv115+ movies only.")
    if not inputs:
        raise ValueError("Movie has no input frames.")
    return header, sync, inputs


def check_scheduler_window(window, frames):
    start, end = window
    if type(start) is not int or type(end) is not int or not 1 <= start <= end <= frames or end - start >= 32:
        raise ValueError("Scheduler trace must cover 1 to 32 consecutive post-input frames inside the movie.")


def scheduler_report(output, window):
    """Reject incomplete callbacks before treating the file as a successful observation."""
    path = output / "scheduler.csv"
    start, end = window
    expected = start
    begin = None
    counts = {}
    unchanged = []
    last_cycles = last_instructions = -1
    with path.open(newline="") as stream:
        for row in csv.DictReader(stream):
            frame, event = int(row["frame"]), row["event"]
            cycles, instructions = int(row["cycles"]), int(row["instructions"])
            if frame != expected or frame > end or cycles < last_cycles or instructions < last_instructions:
                raise RuntimeError("Nonconsecutive or unordered scheduler trace.")
            if event == "begin":
                if begin is not None:
                    raise RuntimeError("Duplicate scheduler frame start.")
                begin = row
            elif begin is None:
                raise RuntimeError("Missing scheduler frame start.")
            elif event == "end":
                if instructions <= int(begin["instructions"]) or cycles <= int(begin["cycles"]):
                    raise RuntimeError("Missing scheduler execution callbacks.")
                if row["logic"] == begin["logic"]:
                    unchanged.append(frame)
                expected += 1
                begin = None
            counts[event] = counts.get(event, 0) + 1
            last_cycles, last_instructions = cycles, instructions
    if begin is not None or expected != end + 1:
        raise RuntimeError("Incomplete scheduler trace.")
    return dict(file=path.name, sha256=sha256(path), first_frame=start, last_frame=end,
                events=counts, unchanged_logic_frames=unchanged,
                scope="Read-only pre-instruction landmarks, interrupt stack returns and pre-completion writes. "
                      "PC fields, stack_p and bus addresses are hexadecimal. Other fields are decimal. "
                      "A repeated logic byte alone does not establish the cause of a missed update.")


def lua_script(output, frames, trace_window=None, scene_memory=False, trace_rng=False, control_window=None, camera_window=None,
               *, scheduler_window=None, x3=False):
    # A Lua long string avoids treating Windows paths as escape sequences.
    root = output.as_posix() + "/"
    if "]]" in root:
        raise ValueError("Output path cannot contain Lua long-string delimiters.")
    script = '''local ROOT = [[%s]]
local function main()
  assert(emu.getsystemid() == "SNES", "Wrong system")
  assert(movie.isloaded(), "No movie loaded")
  local first = emu.framecount()
  -- The 2.11 CLI can run its first movie frame before starting Lua.
  assert(first == 0 or first == 1, "Movie capture started too late")
  assert(memory.usememorydomain("WRAM"), "Missing WRAM domain")
  client.SetSoundOn(false)
  local out = assert(io.open(ROOT .. "frames.csv", "w"))
  out:write("frame,lag,stage,mode,mode_substate,x,y,vx,vy,gravity,state,substate,health,camera_x,camera_y\\n")
  local function sample()
    local row = {emu.framecount(), emu.islagged() and 1 or 0}
    for _, a in ipairs({0x1FAD,0xD1,0xD2}) do row[#row+1] = memory.read_u8(a) end
    row[#row+1] = memory.read_u24_le(0x9DC)
    row[#row+1] = memory.read_u24_le(0x9DF)
    row[#row+1] = memory.read_s16_le(0x9F2)
    row[#row+1] = memory.read_s16_le(0x9F4)
    for _, a in ipairs({0x9F6,0x9DA,0x9DB,0x9FF}) do row[#row+1] = memory.read_u8(a) end
    row[#row+1] = memory.read_u16_le(0x1E5D)
    row[#row+1] = memory.read_u16_le(0x1E60)
    out:write(table.concat(row, ",") .. "\\n")
  end
  sample()
  client.unpause()
  for frame = first + 1, %d do
    emu.frameadvance()
    assert(emu.framecount() == frame, "Nonconsecutive movie frame")
    sample()
    if frame %% 120 == 0 then out:flush() end
  end
  out:close()
  local done = assert(io.open(ROOT .. "done.txt", "w")); done:write("OK"); done:close()
end
local ok, err = xpcall(main, debug.traceback)
if not ok then
  local out = assert(io.open(ROOT .. "error.txt", "w")); out:write(tostring(err)); out:close()
end
client.exit()
''' % (root, frames)
    if trace_window is not None:
        start, end = trace_window
        instrumentation = r'''
  assert(first < TRACE_START, "Floor trace start already passed")
  local floor_log, floor_callback
  local function start_floor_trace()
    floor_log = assert(io.open(ROOT .. "floor-writes.csv", "w"))
    floor_log:write("frame,address,value,PC,D,P,A,X,Y,playerY,VX,VY,state,substate,contacts\n")
    floor_callback = event.on_bus_write(function(address, value, flags)
      local lo = address % 65536
      if (lo >= 0x9DC and lo <= 0x9E1) or (lo >= 0x9F2 and lo <= 0x9F5) or lo == 0x9DA or lo == 0x9DB or lo == 0xA03 then
        floor_log:write(string.format("%d,%06X,%02X,%06X,%04X,%02X,%04X,%04X,%04X,%06X,%04X,%04X,%02X,%02X,%02X\n",
          emu.framecount()+1, address, value % 256, emu.getregister("PC"), emu.getregister("D"), emu.getregister("P"),
          emu.getregister("A"), emu.getregister("X"), emu.getregister("Y"), memory.read_u24_le(0x9DF),
          memory.read_u16_le(0x9F2), memory.read_u16_le(0x9F4), memory.read_u8(0x9DA), memory.read_u8(0x9DB), memory.read_u8(0xA03)))
      end
    end, nil, "X2 floor contact writes", "System Bus")
  end
  local function stop_floor_trace()
    event.unregisterbyid(floor_callback)
    floor_log:close()
  end
'''.replace("TRACE_START", str(start))
        script = script.replace("  client.unpause()", instrumentation + "\n  client.unpause()")
        script = script.replace("    emu.frameadvance()", f"    if frame == {start} then start_floor_trace() end\n    emu.frameadvance()\n    if frame == {end} then stop_floor_trace() end")
    if scene_memory:
        setup = r'''
  assert(first == 0, "Scene capture requires frame zero")
  local scene = assert(io.open(ROOT .. "scene-memory.bin", "wb"))
  local unpack_bytes = table.unpack or unpack
  local function sample_scene()
    -- All dispatcher pools, the player, camera and stage globals are below $2000.
    -- Preserve raw bytes: a class-specific field must not be guessed to be a velocity or timer.
    local bytes = memory.read_bytes_as_array(0, 0x2000, "WRAM")
    local first_byte = bytes[0] ~= nil and 0 or 1
    assert(bytes[first_byte] == memory.read_u8(0, "WRAM") and
           bytes[first_byte + 0x1FFF] == memory.read_u8(0x1FFF, "WRAM"), "Unexpected memory array indexing")
    for offset = 0, 0x1FFF, 256 do
      scene:write(string.char(unpack_bytes(bytes, first_byte + offset, first_byte + offset + 255)))
    end
  end
'''
        script = script.replace("  local function sample()", setup + "\n  local function sample()")
        script = script.replace("    local row = {emu.framecount()", "    sample_scene()\n    local row = {emu.framecount()")
        script = script.replace("  out:close()\n  local done", "  out:close()\n  scene:close()\n  local done")
    if trace_rng:
        setup = r'''
  assert(first == 0, "RNG call capture requires frame zero")
  local rng_calls = assert(io.open(ROOT .. "rng-calls.csv", "w"))
  rng_calls:write("frame,seed_before,D,stack,return_pc\n")
  local rng_callback = event.on_bus_exec(function()
    local registers = emu.getregisters()
    local stack = registers.S or registers.SP or -1
    local return_pc = stack >= 0 and memory.read_u24_le((stack + 1) % 65536, "WRAM") or -1
    rng_calls:write(string.format("%d,%d,%d,%d,%d\n", emu.framecount()+1,
      memory.read_u16_le(0x9D6, "WRAM"), emu.getregister("D"), stack, return_pc))
  end, 0x08CB42, "X2 RNG entries", "System Bus")
'''
        script = script.replace("  client.unpause()", setup + "\n  client.unpause()")
        script = script.replace("  out:close()\n", "  event.unregisterbyid(rng_callback)\n  rng_calls:close()\n  out:close()\n", 1)
    if control_window is not None:
        start, end = control_window
        setup = r'''
  assert(first < CONTROL_START, "Player control trace start already passed")
  local control_log, control_callback
  local function start_control_trace()
    control_log = assert(io.open(ROOT .. "player-control.csv", "w"))
    control_log:write("frame,PC,P,D,A,X,Y,player_x,player_y,vx,vy,state,substate,contacts,previous_contacts,scratch_00,scratch_02,probe_x_offset,probe_y_offset\n")
    control_callback = event.on_bus_exec_any(function(address)
      local pc = address % 0x800000
      if not ((pc >= 0x089400 and pc < 0x08C700) or (pc >= 0x08CD5E and pc < 0x08D6B0)) then return end
      local dp, x = emu.getregister("D"), emu.getregister("X")
      if dp ~= 0x9D8 and x ~= 0x9D8 then return end
      control_log:write(string.format("%d,%06X,%02X,%04X,%04X,%04X,%04X,%d,%d,%d,%d,%d,%d,%02X,%02X,%04X,%04X,%d,%d\n",
        emu.framecount()+1,pc,emu.getregister("P"),dp,emu.getregister("A"),x,emu.getregister("Y"),
        memory.read_u24_le(0x9DC),memory.read_u24_le(0x9DF),memory.read_s16_le(0x9F2),memory.read_s16_le(0x9F4),
        memory.read_u8(0x9DA),memory.read_u8(0x9DB),memory.read_u8(0xA03),memory.read_u8(0xA36),
        memory.read_u16_le(0),memory.read_u16_le(2),memory.read_s8(0xA01),memory.read_s8(0xA02)))
    end, "X2 player control entries", "System Bus")
  end
  local function stop_control_trace()
    event.unregisterbyid(control_callback)
    control_log:close()
  end
'''.replace("CONTROL_START", str(start))
        script = script.replace("  client.unpause()", setup + "\n  client.unpause()")
        script = script.replace("    emu.frameadvance()", f"    if frame == {start} then start_control_trace() end\n    emu.frameadvance()\n    if frame == {end} then stop_control_trace() end")
    if camera_window is not None:
        start, end = camera_window
        setup = r'''
  assert(first < CAMERA_START, "Camera trace start already passed")
  local camera_control, camera_writes, camera_exec_callback, camera_write_callback
  local function camera_context()
    return string.format("%06X,%02X,%04X,%04X,%04X,%04X,%d,%d,%d,%d,%04X,%04X",
      emu.getregister("PC"),emu.getregister("P"),emu.getregister("D"),emu.getregister("A"),
      emu.getregister("X"),emu.getregister("Y"),memory.read_u24_le(0x9DC),memory.read_u24_le(0x9DF),
      memory.read_u16_le(0x1E5D),memory.read_u16_le(0x1E60),memory.read_u16_le(0),memory.read_u16_le(2))
  end
  local function start_camera_trace()
    camera_control = assert(io.open(ROOT .. "camera-control.csv", "w"))
    camera_writes = assert(io.open(ROOT .. "camera-writes.csv", "w"))
    local columns = "PC,P,D,A,X,Y,player_x,player_y,camera_x,camera_y,scratch_00,scratch_02\n"
    camera_control:write("frame," .. columns)
    camera_writes:write("frame,address,value," .. columns)
    camera_exec_callback = event.on_bus_exec_any(function(address)
      if emu.getregister("D") ~= 0x1E58 and emu.getregister("X") ~= 0x1E58 then return end
      camera_control:write(tostring(emu.framecount()+1) .. "," .. camera_context() .. "\n")
    end, "X2 camera control entries", "System Bus")
    camera_write_callback = event.on_bus_write(function(address,value,flags)
      local lo = address % 65536
      if lo < 0x1E58 or lo >= 0x1E98 then return end
      camera_writes:write(string.format("%d,%06X,%02X,",emu.framecount()+1,address,value%256) .. camera_context() .. "\n")
    end, nil, "X2 camera structure writes", "System Bus")
  end
  local function stop_camera_trace()
    event.unregisterbyid(camera_exec_callback)
    event.unregisterbyid(camera_write_callback)
    camera_control:close(); camera_writes:close()
  end
'''.replace("CAMERA_START", str(start))
        script = script.replace("  client.unpause()", setup + "\n  client.unpause()")
        script = script.replace("    emu.frameadvance()", f"    if frame == {start} then start_camera_trace() end\n    emu.frameadvance()\n    if frame == {end} then stop_camera_trace() end")
    if scheduler_window is not None:
        check_scheduler_window(scheduler_window, frames)
        start, end = scheduler_window
        setup = Path(__file__).with_name("movie_scheduler.lua").read_text(encoding="utf-8")
        setup = (setup.replace("SCHEDULER_FIRST", str(start)).replace("SCHEDULER_LAST", str(end))
                 .replace("SCHEDULER_X3", "true" if x3 else "false"))
        setup = f'  assert(first < {start}, "Scheduler trace start already passed")\n' + setup
        script = script.replace("  client.unpause()", setup + "\n  client.unpause()")
        active = f"frame >= {start} and frame <= {end}"
        script = script.replace("    emu.frameadvance()",
                                f"    if {active} then scheduler_begin(frame) end\n"
                                f"    emu.frameadvance()\n"
                                f"    if {active} then scheduler_end(frame) end")
    return script


def capture(movie, rom, bizhawk, output, timeout, trace_window=None, scene_memory=False, trace_rng=False, control_window=None, camera_window=None,
            *, x3=False, scheduler_window=None):
    movie, rom, bizhawk, output = (p.resolve() for p in (movie, rom, bizhawk, output))
    if x3 and (trace_window or control_window or camera_window or trace_rng):
        raise ValueError("CPU callbacks are pinned to X2. Use --scene-memory for X3.")
    expected_sha1 = X3_SHA1 if x3 else ROM_SHA1
    header, sync, inputs = inspect_movie(movie, X3_SHA1) if x3 else inspect_movie(movie)
    if trace_window is not None and not 1 <= trace_window[0] <= trace_window[1] <= len(inputs):
        raise ValueError("Trace window must be inside the movie's post-input frames.")
    if control_window is not None and not 1 <= control_window[0] <= control_window[1] <= len(inputs):
        raise ValueError("Player control trace window must be inside the movie's post-input frames.")
    if camera_window is not None and not 1 <= camera_window[0] <= camera_window[1] <= len(inputs):
        raise ValueError("Camera trace window must be inside the movie's post-input frames.")
    if scheduler_window is not None:
        check_scheduler_window(scheduler_window, len(inputs))
    raw = rom.read_bytes()
    raw = raw[512:] if len(raw) % 0x8000 == 512 else raw
    if hashlib.sha1(raw).hexdigest().upper() != expected_sha1:
        raise ValueError("ROM does not match the movie SHA-1.")
    if output.exists() and any(output.iterdir()):
        raise ValueError("Choose an absent or empty output directory.")
    source_hash = sha256(movie)
    config_path = bizhawk.parent / "config.ini"
    config_hash = sha256(config_path)
    config = json.loads(config_path.read_text(encoding="utf-8-sig"))
    if config.get("LastWrittenFromDetailed") != "Version 2.11":
        raise ValueError("Use the documented BizHawk 2.11 installation.")
    output.mkdir(parents=True, exist_ok=True)
    for entry in config["PathEntries"]["Paths"]:
        if entry["Type"] == "Firmware":
            path = Path(entry["Path"])
            entry["Path"] = str(path if path.is_absolute() else (bizhawk.parent / path).resolve())
        else:
            path = output / "paths" / entry["System"] / entry["Type"].replace("/", "_")
            path.mkdir(parents=True, exist_ok=True)
            entry["Path"] = str(path)
    config.update(SoundEnabled=False, SoundThrottle=False, ClockThrottle=False, VSyncThrottle=False,
                  RunInBackground=True, AcceptBackgroundInput=False, SingleInstanceMode=False,
                  StartPaused=True, SkipLagFrame=False, FrameSkip=0, AutoMinimizeSkipping=False)
    for key, value in config.items():
        if key.startswith("Recent") and isinstance(value, dict):
            value["AutoLoad"] = False
    config["PreferredCores"]["SNES"] = header["Core"]
    private_config = output / "config.json"
    private_config.write_text(json.dumps(config, indent=2), encoding="utf-8")
    private_movie = output / "source.bk2"
    shutil.copyfile(movie, private_movie)
    script = output / "capture.lua"
    source = lua_script(output, len(inputs), trace_window, scene_memory, trace_rng, control_window, camera_window,
                        scheduler_window=scheduler_window, x3=x3)
    if x3:
        source = source.replace("0x1FAD,", "0x1FAE,")
    script.write_text(source, encoding="utf-8")
    command = [str(bizhawk), "--gdi", "--chromeless", "--config=" + str(private_config),
               "--movie=" + str(private_movie), "--lua=" + str(script), str(rom)]
    startup = None
    if hasattr(subprocess, "STARTUPINFO"):
        startup = subprocess.STARTUPINFO()
        startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
        startup.wShowWindow = 0
    with (output / "process.log").open("w", encoding="utf-8") as log:
        run_background(command, cwd=bizhawk.parent, stdout=log, stderr=log, startupinfo=startup,
                       timeout=timeout, check=True)
    if sha256(movie) != source_hash or sha256(config_path) != config_hash:
        raise RuntimeError("Source movie or user configuration changed during capture.")
    if (output / "error.txt").exists():
        raise RuntimeError((output / "error.txt").read_text())
    if not (output / "done.txt").exists():
        raise RuntimeError("BizHawk exited before completing capture; see process.log.")
    with (output / "frames.csv").open(newline="") as stream:
        rows = list(csv.DictReader(stream))
    first = int(rows[0]["frame"]) if rows else -1
    if first not in (0, 1) or len(rows) != len(inputs) + 1 - first or any(int(row["frame"]) != frame + first for frame, row in enumerate(rows)):
        raise RuntimeError("Incomplete or nonconsecutive frame trace.")
    metadata = dict(movie=movie.name, movie_sha256=source_hash, header=header, sync_settings=sync,
                    input_frames=len(inputs), first_captured_frame=first, rom_sha1=expected_sha1, executable_sha256=sha256(bizhawk),
                    trace_sha256=sha256(output / "frames.csv"),
                    coordinates="X/Y are 24-bit 8-fractional-bit values; positive VY is upward.",
                    indexing="Frame n follows zero-based input line n-1. CLI startup may omit frame 0; never shift the remaining rows.")
    if scene_memory:
        scene = output / "scene-memory.bin"
        if first != 0 or scene.stat().st_size != (len(inputs) + 1) * 0x2000:
            raise RuntimeError("Incomplete scene-memory capture.")
        metadata["scene_memory"] = dict(file=scene.name, sha256=sha256(scene),
            frame_count=len(inputs) + 1, bytes_per_frame=0x2000, first_frame=0, domain="WRAM", first_address=0,
            layout="x3-usa-low-wram-v1" if x3 else "x2-usa-low-wram-v1",
            scope="Raw $0000..$1FFF includes all known dispatcher pools, player, camera and stage globals. Class-specific actor semantics and state equivalence require separate verification.")
    if trace_rng:
        metadata["rng_calls"] = dict(file="rng-calls.csv", sha256=sha256(output / "rng-calls.csv"),
            entry_address="08CB42", seed_address="0009D6", note="Read-only CPU entry callbacks; return_pc is the stacked return address before RTL increments it.")
    if control_window is not None:
        metadata["player_control"] = dict(file="player-control.csv", sha256=sha256(output / "player-control.csv"),
            first_frame=control_window[0], last_frame=control_window[1],
            scope="Read-only pre-instruction callbacks in player/controller and collision ranges with D or X identifying the player. PC/register widths are captured; this is an executed subset, not a complete CPU trace.")
    if trace_window is not None:
        metadata["floor_trace"] = dict(first_frame=trace_window[0], last_frame=trace_window[1],
                                      writes_sha256=sha256(output / "floor-writes.csv"),
                                      note="Writes are logged before completion; PC is the core's write-time program counter. Inputs and memory are unchanged.")
        sites = {}
        for address in (0x08D261, 0x08D199, 0x08BE91):
            offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF)
            sites[f"{address:06X}"] = raw[offset:offset+2].hex(" ").upper()
        metadata["floor_trace"]["rom_instruction_bytes"] = sites
    if camera_window is not None:
        for key, name in (("camera_control", "camera-control.csv"), ("camera_writes", "camera-writes.csv")):
            metadata[key] = dict(file=name, sha256=sha256(output / name),
                first_frame=camera_window[0], last_frame=camera_window[1],
                scope="Read-only camera research: pre-instruction entries with D/X identifying $1E58; pre-completion writes to $1E58..$1E97. PC/register widths and old camera coordinates are retained; this is an executed subset.")
    if scheduler_window is not None:
        metadata["scheduler"] = scheduler_report(output, scheduler_window)
    (output / "metadata.json").write_text(json.dumps(metadata, indent=2) + "\n", encoding="utf-8")
    print(f"Captured {len(inputs)} movie frames: {output}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--x3", action="store_true", help="Use the X3 USA stage byte and ROM identity.")
    parser.add_argument("--movie", type=Path, required=True)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--bizhawk", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--timeout", type=int, default=180)
    parser.add_argument("--trace-player-control", type=int, nargs=2, metavar=("FIRST", "LAST"))
    parser.add_argument("--trace-floor", type=int, nargs=2, metavar=("FIRST", "LAST"), help="Log player/contact WRAM writes during this inclusive frame window.")
    parser.add_argument("--trace-camera", type=int, nargs=2, metavar=("FIRST", "LAST"), help="Log camera-structure writes and camera-context instructions during this inclusive frame window.")
    parser.add_argument("--scene-memory", action="store_true", help="Capture raw low WRAM for every frame, including all known actor pools and camera globals.")
    parser.add_argument("--trace-rng", action="store_true", help="Log original RNG calls and their source object context throughout the movie.")
    parser.add_argument("--trace-scheduler", type=int, nargs=2, metavar=("FIRST", "LAST"),
                        help="Read scheduler and interrupt events for 1–32 consecutive post-input frames (X2 or X3).")
    args = parser.parse_args()
    capture(args.movie, args.rom, args.bizhawk, args.output, args.timeout, args.trace_floor, args.scene_memory, args.trace_rng, args.trace_player_control, args.trace_camera,
            x3=args.x3, scheduler_window=args.trace_scheduler)
