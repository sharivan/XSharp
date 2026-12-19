"""Read-only X1 Ride Armor movie capture using the installed matching BizHawk core.
Private movie/configuration and output paths follow the existing Sponge X2 capture workflow.
"""
import argparse
import hashlib
import json
import shutil
import runpy
import subprocess
import time
import zipfile
from pathlib import Path



_BACKGROUND = runpy.run_path(str(Path(__file__).resolve().parents[1] / "bizhawk" / "background_process.py"))
BackgroundProcess = _BACKGROUND["BackgroundProcess"]
run_background = _BACKGROUND["run_background"]

def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("movie", "rom", "bizhawk", "output"):
        parser.add_argument("--" + name, required=True, type=Path)
    parser.add_argument("--timeout", type=int, default=240)
    parser.add_argument("--position-write-window", type=int, nargs=2, metavar=("FIRST", "LAST"),
                        help="Read-only CPU write callbacks for player position during this movie interval")
    parser.add_argument("--rng-window", type=int, nargs=2, metavar=("FIRST", "LAST"),
                        help="Record X1 RNG entry and low WRAM return stack without modifying gameplay")
    parser.add_argument("--logic-only", action="store_true",
                        help="Allow unthrottled WRAM analysis, with no screenshots")
    parser.add_argument("--frame-advance", action="store_true",
                        help="Pause on every update without waiting for the host clock (no turbo or frame skip)")
    parser.add_argument("--audit-frames", action="store_true",
                        help="Save every PNG and hash available WRAM and PPU memory domains at each step")
    parser.add_argument("--screenshot-window", type=int, nargs=2, metavar=("FIRST", "LAST"),
                        help="Save every presented frame of an inclusive movie interval")
    args = parser.parse_args()
    if args.logic_only and args.screenshot_window:
        parser.error("--logic-only cannot be used with --screenshot-window")
    if args.logic_only and (args.frame_advance or args.audit_frames):
        parser.error("--logic-only cannot be used with --frame-advance or --audit-frames")
    if args.audit_frames and args.screenshot_window:
        parser.error("--audit-frames already captures the entire movie")
    movie, rom, emulator, output = (p.resolve() for p in (args.movie, args.rom, args.bizhawk, args.output))
    with zipfile.ZipFile(movie) as archive:
        header = dict(line.split(" ", 1) for line in archive.read("Header.txt").decode("utf-8-sig").splitlines() if " " in line)
        count = sum(line.startswith("|") for line in archive.read("Input Log.txt").decode("utf-8-sig").splitlines())
    payload = rom.read_bytes()
    if len(payload) % 32768 == 512:
        payload = payload[512:]
    sha1 = hashlib.sha1(payload).hexdigest().upper()
    if sha1 not in ("449A00631208FBCC8D58209E66D0D488674B7FB1", "C65216760BA99178100A10D98457CF11496C2097") or header.get("SHA1") != sha1:
        raise ValueError("Use the exact X1 USA/USA Rev 1 ROM identified by the movie.")
    if header.get("Platform") != "SNES" or header.get("Core") != "BSNESv115+" or header.get("emuVersion") != "Version 2.11":
        raise ValueError("The native state adapter requires BizHawk 2.11 / BSNESv115+.")
    if output.exists() and any(output.iterdir()):
        raise ValueError("Choose an absent or empty output directory.")
    output.mkdir(parents=True, exist_ok=True)
    user_config = emulator.parent / "config.ini"
    original_config_hash, original_movie_hash = digest(user_config), digest(movie)
    config = json.loads(user_config.read_text(encoding="utf-8-sig"))
    for entry in config["PathEntries"]["Paths"]:
        if entry["Type"] == "Firmware":
            path = Path(entry["Path"])
            entry["Path"] = str(path if path.is_absolute() else (emulator.parent / path).resolve())
        else:
            path = output / "paths" / entry["System"] / entry["Type"].replace("/", "_")
            path.mkdir(parents=True, exist_ok=True)
            entry["Path"] = str(path)
    # Unthrottled BSNESv115+ can reuse one video buffer for three WRAM
    # updates even with FrameSkip=0. Pixel audits need every presentation.
    video = not args.logic_only
    _BACKGROUND["configure_visual_capture"](config)
    if args.frame_advance:
        # Keep Unthrottled off. BizHawk 2.11's unthrottled signal can force
        # skipped presentations regardless of the configured FrameSkip.
        config.update(ClockThrottle=False)
    if not video:
        config.update(ClockThrottle=False, Unthrottled=True)
    for key, value in config.items():
        if key.startswith("Recent") and isinstance(value, dict):
            value["AutoLoad"] = False
    config["PreferredCores"]["SNES"] = header["Core"]
    private_config = output / "config.json"
    private_config.write_text(json.dumps(config), encoding="utf-8")
    private_movie = output / "source.bk2"
    shutil.copyfile(movie, private_movie)
    template = Path(__file__).resolve().parent.parent / "bizhawk/MMX1_RideArmor_Capture.lua"
    script = template.read_text().replace("@OUTPUT@", output.as_posix()).replace("@FRAMES@", str(count))
    first, last = args.screenshot_window or (0, 0)
    if args.screenshot_window and not 1 <= first <= last <= count:
        raise ValueError("Screenshot interval must be within the movie")
    script = (script.replace("@VIDEO@", "true" if video else "false")
              .replace("@STEP@", "true" if args.frame_advance else "false")
              .replace("@AUDIT@", "true" if args.audit_frames else "false")
              .replace("@SCREEN_FIRST@", str(first)).replace("@SCREEN_LAST@", str(last)))
    if args.position_write_window:
        first, last = args.position_write_window
        if not 1 <= first <= last <= count:
            raise ValueError("Position write interval must be within the movie")
        setup = r'''
 local positionWrites=assert(io.open(root..'position-writes.csv','w'))
 positionWrites:write('frame,address,value,pc,dp,x,y,state,substate\n')
 local positionCallback=nil
 local function startPositionTrace()
  positionCallback=event.on_bus_write(function(address,value)
   local lo=address%65536
   if lo<0xBAC or lo>0xBB1 then return end
   positionWrites:write(string.format('%d,%06X,%X,%06X,%04X,%d,%d,%d,%d\n',
    emu.framecount()+1,address,value,emu.getregister('PC'),emu.getregister('D'),
    memory.read_u24_le(0xBAC,'WRAM'),memory.read_u24_le(0xBAF,'WRAM'),
    memory.read_u8(0xBAA,'WRAM'),memory.read_u8(0xBAB,'WRAM')))
  end,nil,'X1 player position writes','System Bus')
 end
'''
        script = script.replace("@SETUP@", setup + "\n@SETUP@")
        script = script.replace("  emu.frameadvance();", f"  if frame=={first} then startPositionTrace() end\n  emu.frameadvance();")
        script = script.replace("  sample()", f"  if frame=={last} then event.unregisterbyid(positionCallback);positionWrites:close() end\n  sample()")
    if args.rng_window:
        first, last = args.rng_window
        if not 1 <= first <= last <= count:
            raise ValueError("RNG interval must be within the movie")
        setup = r"""
 local trace=assert(io.open(root..'rng.csv','w'))
 trace:write('frame,dp,seed,stack\n')
 event.on_bus_exec(function()
  local f=emu.framecount()+1
  if f<@FIRST@ or f>@LAST@ then return end
  local regs=emu.getregisters()
  local sp=assert(regs.S or regs.SP)
  trace:write(string.format('%d,%04X,%04X,', f,regs.D,memory.read_u16_le(0xBA6,'WRAM')))
  for i=1,16 do trace:write(string.format('%02X',memory.read_u8(sp+i,'WRAM'))) end
  trace:write('\n');trace:flush()
 end,0x849086,'X1 RNG calls','System Bus')
"""
        script = script.replace("@SETUP@", setup.replace("@FIRST@", str(first)).replace("@LAST@", str(last)))
    script = script.replace("@SETUP@", "")
    if "]]" in output.as_posix():
        raise ValueError("Output path contains Lua delimiters.")
    (output / "capture.lua").write_text(script, encoding="utf-8")
    command = [str(emulator), "--gdi", "--chromeless", "--config=" + str(private_config),
               "--movie=" + str(private_movie), "--lua=" + str(output / "capture.lua"), str(rom)]
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = 0
    with (output / "process.log").open("w") as log:
        start = time.perf_counter()
        run_background(command, cwd=emulator.parent, stdout=log, stderr=log, startupinfo=startup, timeout=args.timeout, check=True)
        elapsed = time.perf_counter() - start
    if original_config_hash != digest(user_config) or original_movie_hash != digest(movie):
        raise RuntimeError("The source movie or user configuration changed.")
    if (output / "error.txt").exists():
        raise RuntimeError((output / "error.txt").read_text())
    if not (output / "done.txt").exists():
        raise RuntimeError("BizHawk did not complete the capture.")
    metadata = dict(accurate_video=video, movie=movie.name, movie_sha256=original_movie_hash, rom_sha1=sha1,
                    core=header["Core"], frames=count, trace_sha256=digest(output / "frames.csv"),
                    scene_sha256=digest(output / "scene.bin"), scene_bytes_per_frame=8192,
                    scope="Original input playback and read-only low WRAM; no memory writes or input replacement.")
    metadata['capture_mode'] = 'logic-only' if not video else 'frame-advance' if args.frame_advance else 'normal'
    metadata['emulator_seconds'] = round(elapsed, 3)
    if args.audit_frames:
        metadata['memory_sha256'] = digest(output / 'domains.csv')
    if args.screenshot_window or args.audit_frames:
        first, last = args.screenshot_window or (0, count)
        metadata['screen_sha256'] = {str(i): digest(output / f'native-{i}.png') for i in range(first, last + 1)}
    if args.position_write_window:
        metadata['position_write_window'] = args.position_write_window
        metadata['position_writes_sha256'] = digest(output / 'position-writes.csv')
    if args.rng_window:
        metadata['rng_window'] = args.rng_window
        metadata['rng_sha256'] = digest(output / 'rng.csv')
    (output / "metadata.json").write_text(json.dumps(metadata, indent=2) + "\n")
    print(json.dumps(metadata))


if __name__ == "__main__":
    main()
