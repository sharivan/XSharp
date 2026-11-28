"""Read-only native sound-entry research in a movie's original BizHawk core.

Keeps the source ROM/movie/configuration intact. No WRAM writes, input replacement,
audio dumps or per-instruction trace; only the two reviewed CPU queue entries run callbacks.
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

PROFILES = {
    "449A00631208FBCC8D58209E66D0D488674B7FB1": ("X1", 0x8088A2, 0x8088CD, 0x1F7A, 0xBAC, 0xBAF, 0xBAA),
    "C65216760BA99178100A10D98457CF11496C2097": ("X1", 0x8088A2, 0x8088CD, 0x1F7A, 0xBAC, 0xBAF, 0xBAA),
    "637079014421563283CDED6AEAA0604597B2E33C": ("X2", 0x00851E, 0x008549, 0x1FAD, 0x9DC, 0x9DF, 0x9DA),
}


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def inspect(movie, rom):
    with zipfile.ZipFile(movie) as archive:
        header = dict(line.split(" ", 1) for line in archive.read("Header.txt").decode("utf-8-sig").splitlines() if " " in line)
        count = sum(line.startswith("|") for line in archive.read("Input Log.txt").decode("utf-8-sig").splitlines())
    payload = rom.read_bytes()
    if len(payload) % 32768 == 512:
        payload = payload[512:]
    sha1 = hashlib.sha1(payload).hexdigest().upper()
    if sha1 not in PROFILES or header.get("SHA1", "").upper() != sha1:
        raise ValueError("Movie and supported source ROM must have the identical SHA1.")
    if header.get("Platform") != "SNES" or header.get("Core") != "BSNESv115+" or header.get("emuVersion") != "Version 2.11" or not count:
        raise ValueError("Use a nonempty BizHawk 2.11 / BSNESv115+ SNES movie.")
    return header, count, sha1, PROFILES[sha1]


def lua(profile, output, frames):
    game, positioned, centered, stage, player_x, player_y, state = profile
    root = output.as_posix() + "/"
    if "]]" in root:
        raise ValueError("Output path contains Lua delimiters.")
    return '''local ROOT = [[%s]]
local function main()
  assert(emu.getsystemid()=="SNES" and movie.isloaded(), "Expected original SNES movie")
  assert(memory.usememorydomain("WRAM"), "Missing WRAM")
  local first=emu.framecount(); assert(first==0, "Sound capture must start at movie frame zero")
  client.SetSoundOn(false)
  local out=assert(io.open(ROOT.."sound-calls.csv","w"))
  out:write("frame,queue_pc,command,D,P,S,stack_return,jsl_call_site,stage,player_x,player_y,player_state,player_substate,dp_01,dp_0a,dp_0b,dp_0f,dp_13,dp_17\\n")
  local function capture()
    local r=emu.getregisters(); local stack=r.S or r.SP
    assert(stack and stack>=0 and stack<65533, "Unsupported native stack")
    local ret=memory.read_u24_le(stack+1,"WRAM")
    -- JSL pushes the address of its final operand byte. This is only a
    -- candidate caller: a tail jump or non-JSL stack must be checked statically.
    local caller=math.floor(ret/65536)*65536+(ret%%65536-3)%%65536
    local dp=emu.getregister("D")
    local function field(offset) return dp>=0 and dp+offset<8192 and memory.read_u8(dp+offset,"WRAM") or -1 end
    out:write(string.format("%%d,%%06X,%%02X,%%04X,%%02X,%%04X,%%06X,%%06X,%%d,%%d,%%d,%%d,%%d,%%d,%%d,%%d,%%d,%%d,%%d\\n",
      emu.framecount()+1,emu.getregister("PC"),emu.getregister("A")%%256,emu.getregister("D"),emu.getregister("P"),stack,ret,caller,
      memory.read_u8(%d,"WRAM"),memory.read_u24_le(%d,"WRAM"),memory.read_u24_le(%d,"WRAM"),
      memory.read_u8(%d,"WRAM"),memory.read_u8(%d,"WRAM"),field(1),field(10),field(11),field(15),field(19),field(23)))
  end
  local positioned=event.on_bus_exec(capture,%d,"Native positioned sound entries","System Bus")
  local centered=event.on_bus_exec(capture,%d,"Native centered sound entries","System Bus")
  assert(positioned and centered,"Missing execution callbacks")
  client.unpause()
  for frame=1,%d do
    emu.frameadvance(); assert(emu.framecount()==frame,"Nonconsecutive movie frame")
    if frame%%120==0 then out:flush() end
  end
  event.unregisterbyid(positioned); event.unregisterbyid(centered); out:close()
  local done=assert(io.open(ROOT.."done.txt","w")); done:write("OK"); done:close()
end
local ok,err=xpcall(main,debug.traceback)
if not ok then local f=assert(io.open(ROOT.."error.txt","w")); f:write(tostring(err)); f:close() end
client.exit()
''' % (root, stage, player_x, player_y, state, state + 1, positioned, centered, frames)


def valid_jsl(payload, caller, queue_pc):
    """Validate only the observed stack candidate's opcode/target, not A data flow or ownership."""
    if not 0 <= caller <= 0xFFFFFF or caller >> 16 in (0x7E, 0x7F) or caller & 65535 < 32768:
        return False
    offset = ((caller >> 16) & 127) * 32768 + (caller & 32767)
    code = payload[offset:offset + 4]
    return len(code) == 4 and code[0] == 0x22 and int.from_bytes(code[1:], "little") & 0x7FFFFF == queue_pc & 0x7FFFFF


def capture(movie, rom, emulator, output, frames=0, timeout=180):
    movie, rom, emulator, output = (p.resolve() for p in (movie, rom, emulator, output))
    header, count, sha1, profile = inspect(movie, rom)
    if frames < 0 or frames > count:
        raise ValueError("Requested frames must fit the movie.")
    count = frames or count
    if output.exists() and any(output.iterdir()):
        raise ValueError("Choose an absent or empty output directory.")
    output.mkdir(parents=True, exist_ok=True)
    config_path = emulator.parent / "config.ini"
    protected = {p: digest(p) for p in (movie, rom, config_path)}
    config = json.loads(config_path.read_text(encoding="utf-8-sig"))
    for entry in config["PathEntries"]["Paths"]:
        if entry["Type"] == "Firmware":
            path = Path(entry["Path"])
            entry["Path"] = str(path if path.is_absolute() else (emulator.parent / path).resolve())
        else:
            path = output / "paths" / entry["System"] / entry["Type"].replace("/", "_")
            path.mkdir(parents=True, exist_ok=True); entry["Path"] = str(path)
    config.update(SoundEnabled=False, SoundThrottle=False, ClockThrottle=False, VSyncThrottle=False,
                  Unthrottled=True, RunInBackground=True, AcceptBackgroundInput=False,
                  SingleInstanceMode=False, StartPaused=True, SkipLagFrame=False)
    for key, value in config.items():
        if key.startswith("Recent") and isinstance(value, dict):
            value["AutoLoad"] = False
    config["PreferredCores"]["SNES"] = header["Core"]
    private_config, private_movie = output / "config.json", output / "source.bk2"
    private_config.write_text(json.dumps(config), encoding="utf-8"); shutil.copyfile(movie, private_movie)
    (output / "capture.lua").write_text(lua(profile, output, count), encoding="utf-8")
    command = [str(emulator), "--gdi", "--chromeless", "--config=" + str(private_config),
               "--movie=" + str(private_movie), "--lua=" + str(output / "capture.lua"), str(rom)]
    startup = subprocess.STARTUPINFO(); startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW; startup.wShowWindow = 0
    try:
        with (output / "process.log").open("w") as log:
            run_background(command, cwd=emulator.parent, stdout=log, stderr=log, startupinfo=startup, timeout=timeout, check=True)
    finally:
        if any(digest(path) != before for path, before in protected.items()):
            raise RuntimeError("A protected source movie, ROM or emulator configuration changed.")
    if (output / "error.txt").exists():
        raise RuntimeError((output / "error.txt").read_text())
    if not (output / "done.txt").exists():
        raise RuntimeError("The native sound capture did not finish.")
    payload = rom.read_bytes(); payload = payload[512:] if len(payload) % 32768 == 512 else payload
    with (output / "sound-calls.csv").open() as stream:
        rows = list(csv.DictReader(stream))
    verified = sum(valid_jsl(payload, int(row["jsl_call_site"], 16), int(row["queue_pc"], 16)) for row in rows)
    core_image = emulator.parent / "dll" / "bsnes.wbx.zst"
    metadata = dict(game=profile[0], romSha1=sha1, movie=movie.name, movieSha256=protected[movie],
                    core=header["Core"], frames=count, traceSha256=digest(output / "sound-calls.csv"),
                    executableSha256=digest(emulator), coreImageSha256=digest(core_image) if core_image.exists() else None,
                    scriptSha256=digest(output / "capture.lua"), queueEntries=len(rows), validatedJslCandidates=verified,
                    scope="Read-only queue-entry/register/stack observations. Caller candidates require static JSL validation; no input or RAM edits.")
    (output / "metadata.json").write_text(json.dumps(metadata, indent=2) + "\n", encoding="utf-8")
    return metadata


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for argument in ("movie", "rom", "bizhawk", "output"):
        parser.add_argument("--" + argument, required=True, type=Path)
    parser.add_argument("--frames", type=int, default=0)
    parser.add_argument("--timeout", type=int, default=180)
    args = parser.parse_args()
    print(json.dumps(capture(args.movie, args.rom, args.bizhawk, args.output, args.frames, args.timeout)))
