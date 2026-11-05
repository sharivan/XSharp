"""Read-only X2 movie measurements in the movie's own installed BizHawk core.

The generated Lua only reads WRAM. EmuHawk receives a private movie copy,
configuration and writable paths; no input substitution or state conversion occurs.
"""

import argparse
import csv
import hashlib
import json
import shutil
import subprocess
import zipfile
from pathlib import Path

ROM_SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"


def sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def inspect_movie(path):
    with zipfile.ZipFile(path) as archive:
        header = dict(line.split(" ", 1) for line in archive.read("Header.txt").decode("utf-8-sig").splitlines() if " " in line)
        inputs = [line for line in archive.read("Input Log.txt").decode("utf-8-sig").splitlines() if line.startswith("|")]
        sync = json.loads(archive.read("SyncSettings.json"))
    if header.get("Platform") != "SNES" or header.get("SHA1", "").upper() != ROM_SHA1:
        raise ValueError("This WRAM map requires Mega Man X2 USA (documented SHA-1).")
    if header.get("Core") != "BSNESv115+" or header.get("emuVersion") != "Version 2.11":
        raise ValueError("This capture currently supports BizHawk 2.11 / BSNESv115+ movies only.")
    if not inputs:
        raise ValueError("Movie has no input frames.")
    return header, sync, inputs


def lua_script(output, frames, trace_window=None):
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
    return script


def capture(movie, rom, bizhawk, output, timeout, trace_window=None):
    movie, rom, bizhawk, output = (p.resolve() for p in (movie, rom, bizhawk, output))
    header, sync, inputs = inspect_movie(movie)
    if trace_window is not None and not 1 <= trace_window[0] <= trace_window[1] <= len(inputs):
        raise ValueError("Trace window must be inside the movie's post-input frames.")
    raw = rom.read_bytes()
    raw = raw[512:] if len(raw) % 0x8000 == 512 else raw
    if hashlib.sha1(raw).hexdigest().upper() != ROM_SHA1:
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
                  StartPaused=True, SkipLagFrame=False)
    for key, value in config.items():
        if key.startswith("Recent") and isinstance(value, dict):
            value["AutoLoad"] = False
    config["PreferredCores"]["SNES"] = header["Core"]
    private_config = output / "config.json"
    private_config.write_text(json.dumps(config, indent=2), encoding="utf-8")
    private_movie = output / "source.bk2"
    shutil.copyfile(movie, private_movie)
    script = output / "capture.lua"
    script.write_text(lua_script(output, len(inputs), trace_window), encoding="utf-8")
    command = [str(bizhawk), "--gdi", "--chromeless", "--config=" + str(private_config),
               "--movie=" + str(private_movie), "--lua=" + str(script), str(rom)]
    startup = None
    if hasattr(subprocess, "STARTUPINFO"):
        startup = subprocess.STARTUPINFO()
        startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
        startup.wShowWindow = 0
    with (output / "process.log").open("w", encoding="utf-8") as log:
        subprocess.run(command, cwd=bizhawk.parent, stdout=log, stderr=log, startupinfo=startup,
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
                    input_frames=len(inputs), first_captured_frame=first, rom_sha1=ROM_SHA1, executable_sha256=sha256(bizhawk),
                    trace_sha256=sha256(output / "frames.csv"),
                    coordinates="X/Y are 24-bit 8-fractional-bit values; positive VY is upward.",
                    indexing="Frame n follows zero-based input line n-1. CLI startup may omit frame 0; never shift the remaining rows.")
    if trace_window is not None:
        metadata["floor_trace"] = dict(first_frame=trace_window[0], last_frame=trace_window[1],
                                      writes_sha256=sha256(output / "floor-writes.csv"),
                                      note="Writes are logged before completion; PC is the core's write-time program counter. Inputs and memory are unchanged.")
        sites = {}
        for address in (0x08D261, 0x08D199, 0x08BE91):
            offset = ((address & 0x7F0000) >> 1) | (address & 0x7FFF)
            sites[f"{address:06X}"] = raw[offset:offset+2].hex(" ").upper()
        metadata["floor_trace"]["rom_instruction_bytes"] = sites
    (output / "metadata.json").write_text(json.dumps(metadata, indent=2) + "\n", encoding="utf-8")
    print(f"Captured {len(inputs)} movie frames: {output}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--movie", type=Path, required=True)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--bizhawk", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--timeout", type=int, default=180)
    parser.add_argument("--trace-floor", type=int, nargs=2, metavar=("FIRST", "LAST"), help="Log player/contact WRAM writes during this inclusive frame window.")
    args = parser.parse_args()
    capture(args.movie, args.rom, args.bizhawk, args.output, args.timeout, args.trace_floor)
