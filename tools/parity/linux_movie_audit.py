"""Audit SNES movie playback on Linux. The default compares 60 inputs three times.

Use --benchmark-inputs to compare clocked and unpaced video capture. All
measurements must agree with continuous playback at normal speed.

Only the printed receipt is suitable for the research handoff. Keep the output
directory private. Requires the original BizHawk 2.11 Linux release, Mono, Xvfb,
xauth and Pillow. Use the recorded sync settings, without input injection.
"""
import argparse
from hashlib import sha1, sha256
from io import BytesIO
import json
import os
from pathlib import Path
import runpy
import shutil
import signal
import subprocess
import sys
from tempfile import TemporaryDirectory
from time import perf_counter
from zipfile import ZipFile

from audit_research_symbols import REVISIONS, ROOT
from compare_frame_advance import SHA256, digest, read_trace, repeated_images


LAUNCH = runpy.run_path(str(ROOT/"tools"/"bizhawk"/"background_process.py"))
CORES = {"X1": "Snes9x", "X2": "BSNESv115+", "X3": "BSNESv115+"}
MODULES = {"Snes9x": "snes9x.wbx", "BSNESv115+": "bsnes.wbx"}
CX4 = "a002f4efba42775a31185d443f3ed1790b0e949a"
VISITS = 61
MODES = ("paused-a", "paused-b", "normal")
NO_WAIT_VIDEO = ("paused-no-wait", "normal-no-wait")
FAST_WRAM = "wram-no-wait"
FIELDS = "frame,lag,stage,x256,y256,action,step,hp,rng,cameraX,cameraY".split(",")
SIZES = {"WRAM": 131072, "VRAM": 65536, "CGRAM": 512, "OAM": 544}
LUA = r"""
local out = [[@ROOT@/]]
local function main()

local STEP = @STEP@
local CORE = "@CORE@"
local SHA1 = "@SHA1@"
local LAST = @LAST@
client.SetSoundOn(false)
client.pause()
client.speedmode(100)
client.setscreenshotosd(false)
client.invisibleemulation(false)
local f=assert(io.open(out.."runtime.txt","w"))
local function put(...) f:write(table.concat({...}," "),"\n"); f:flush() end
put("version",client.getversion(),_VERSION)
put("image",emu.getsystemid(),gameinfo.getromhash())
put("movie",tostring(movie.isloaded()),tostring(movie.startsfromsavestate()),movie.length(),movie.mode(),tostring(movie.getreadonly()))
local cfg=client.getconfig()
put("core",tostring(movie.getheader()["Core"]),tostring(cfg.PreferredCores['SNES']))
assert(client.getversion()=="2.11" and emu.getsystemid()=="SNES","Unexpected platform or version")
assert(gameinfo.getromhash():upper()==SHA1,"Wrong ROM")
assert(movie.isloaded() and movie.startsfromsavestate() and movie.getreadonly() and movie.mode()=="PLAY" and movie.length()>=LAST,"Expected a read-only movie from a savestate")
assert(movie.getheader()["Core"]==CORE and cfg.PreferredCores['SNES']==CORE,"Unexpected core")
assert(emu.framecount()==0,"Missing initial frame")
local present={}
for _,name in pairs(memory.getmemorydomainlist()) do present[name]=memory.getmemorydomainsize(name); put("available",name,present[name]) end
assert(present.WRAM==131072 and present.VRAM==65536,"No SNES video or working RAM")
local dom={}
local file=assert(io.open(out.."domains.csv","w"))
file:write("frame")
for _,name in ipairs({"WRAM","VRAM","CGRAM","OAM","CARTRAM","APURAM"}) do
 if present[name] and present[name]>0 then
  dom[#dom+1]=name
  file:write(",",name,":",present[name])
 end
end
file:write("\n")
local log=assert(io.open(out.."frames.csv","w"))
log:write("frame,lag,stage,x256,y256,action,step,hp,rng,cameraX,cameraY\n")
local function u(a) return memory.read_u16_le(a,"WRAM") end
local function b(a) return memory.read_u8(a,"WRAM") end
local function t(a) return memory.read_u24_le(a,"WRAM") end
local function sample(i)
 assert(emu.framecount()==i and not client.isturbo() and not client.isseeking(),"Nonconsecutive, turbo or seek")
 assert(client.ispaused()==(STEP or i==0),"Unexpected pause status")
 assert(not client.GetSoundOn() and @CLOCK@ and not cfg.Unthrottled and cfg.SpeedPercent==100 and cfg.FrameSkip==0 and not cfg.AutoMinimizeSkipping,"Unexpected sound or clock settings")
 assert(movie.isloaded() and (movie.mode()=="PLAY" or (i==LAST and movie.length()==i)),"Movie stopped early")
 file:write(i)
 for _,name in ipairs(dom) do file:write(",",memory.hash_region(0,present[name],name)) end
 file:write("\n")
 local p=@PLAYER@
 local c=@CAMERA@
 local fields={i,emu.islagged() and 1 or 0,b(@STAGE@),t(p+4),t(p+7),b(p+2),b(p+3),b(p+39),u(@RNG@),u(c),u(c+3)}
 log:write(table.concat(fields,","),"\n")
 client.screenshot(out.."native-"..i..".png")
 file:flush()
 log:flush()
end
sample(0)
if not STEP then client.unpause() end
for i=1,LAST do
 if STEP then client.unpause() end
 emu.frameadvance()
 if STEP then client.pause() end
 sample(i)
end
client.pause()
put("verified",LAST+1,STEP and "paused" or "normal",tostring(client.GetSoundOn()),cfg.SpeedPercent,tostring(cfg.ClockThrottle),cfg.FrameSkip)
log:close()
file:close()
f:close()
end
local ok,e=xpcall(main,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(e))
result:close()
client.exit()
"""


def require(condition, message):
    if not condition:
        raise ValueError(message)


def inspect(movie, rom, firmware, *, power_on=False):
    """Read only the BK2 metadata. Let EmuHawk load its own state."""
    with ZipFile(movie) as z:
        names = z.namelist()
        require(len(names) == len(set(names)), "Duplicate movie entries")
        for filename in ("Header.txt", "Input Log.txt", "SyncSettings.json"):
            require(z.getinfo(filename).file_size <= 32 * 1024 * 1024, f"Unexpected size for {filename}")
        header = dict(row.split(" ", 1) for row in z.read("Header.txt").decode("utf-8-sig").splitlines()
                      if " " in row)
        count = sum(line.startswith(b"|") for line in z.read("Input Log.txt").splitlines())
        settings = json.loads(z.read("SyncSettings.json"))
        states = [n for n in ("Core.bin.zst", "Core.bin", "Core", "Core.txt") if n in names]
        if power_on:
            require(all(v.lower() == "false" for k, v in header.items() if k.lower().startswith("startsfrom"))
                    and not any(n.lower().startswith(("core.", "saveram", "savestate")) or n.lower() == "core"
                                for n in names), "Expected a reset movie without saved state or SaveRAM")
        else:
            require(header.get("StartsFromSavestate", "").lower() == "true" and len(states) == 1
                    and z.getinfo(states[0]).file_size > 0, "A BK2 with one embedded initial state is required")
    require(header.get("Platform") == "SNES" and header.get("emuVersion") == "Version 2.11",
            "Expected a BizHawk 2.11 SNES recording")
    require(count >= VISITS - 1 and settings, "Need at least 60 inputs and recorded sync settings")
    actual = sha1(rom.read_bytes()).hexdigest()
    require(actual == header.get("SHA1", "").lower(), "Movie and ROM revisions differ")
    game = next((k for k, v in REVISIONS.items() if actual == v), None)
    require(game in CORES and header.get("Core") == CORES[game], "Expected the project's pinned revision and core")
    require(not power_on or game == "X2", "Only the X2 reset path has been reviewed")
    if game in ("X2", "X3"):
        # A reset BK2 may omit the firmware line. Still verify the supplied
        # image here and its actual use in playback_checks.
        expected = header.get("SNES_Firmware_CX4", CX4 if power_on else "")
        require(expected.lower() == CX4 and firmware is not None
                and firmware.is_file() and sha1(firmware.read_bytes()).hexdigest() == CX4,
                f"Provide the matching private CX4 firmware with SHA-1 {CX4}")
    return game, count


def through_last_input(script):
    """Permit a normal-speed auto-pause only on the actual final input. Stay read-only."""
    old = 'assert(client.ispaused()==(STEP or i==0),"Unexpected pause status")'
    require(script.count(old) == 1, "Review Lua pause guard")
    new = ('assert(movie.getreadonly(),"Writable movie")\n'
           ' local last=i==LAST and movie.length()==i\n'
           ' assert(client.ispaused()==(STEP or i==0) or (last and not STEP and client.ispaused()),'
           '"Unexpected pause status")')
    return script.replace(old, new)


def render(root, game, mode, *, inputs=VISITS-1):
    require(type(inputs) is int and inputs >= VISITS - 1, "Invalid input count")
    require(mode in MODES + NO_WAIT_VIDEO and "]]" not in root.as_posix(), "Invalid mode or Lua path")
    values = dict(LAST=str(inputs), STEP="false" if mode in ("normal", "normal-no-wait") else "true", CORE=CORES[game],
                  CLOCK="not cfg.ClockThrottle" if mode in NO_WAIT_VIDEO else "cfg.ClockThrottle",
                  SHA1=REVISIONS[game].upper(), PLAYER="0xBA8" if game == "X1" else "0x9D8",
                  CAMERA="0x1E4D" if game == "X1" else "0x1E5D",
                  STAGE={"X1": "0x1F7A", "X2": "0x1FAD", "X3": "0x1FAE"}[game],
                  RNG="0xBA6" if game == "X1" else "0x9D6", ROOT=root.as_posix())
    result = LUA
    for key, value in values.items():
        result = result.replace("@"+key+"@", value)
    return result


def selected_core(game, override=None):
    """Allow a BSNES instrumented X1 cold start without changing BK2 defaults."""
    if override is not None:
        require(game == "X1" and override == "BSNESv115+", "Unsupported observer core")
        return override
    return CORES[game]


def settings_for(game, *, core_override=None, mode="normal"):
    config = dict(LastWrittenFromDetailed="Version 2.11", LastWrittenFrom="2.11",
                  PreferredCores={"SNES": selected_core(game, core_override)}, SoundEnabledNormal=False,
                  SoundEnabledRWFF=False, DisplayFPS=False, DisplayFrameCounter=False,
                  DisplayInput=False, DisplayLagCounter=False, DisplayMessages=False,
                  DisplayMovieInfo=False, DisplayStatusBar=False, SaveWindowPosition=False,
                  CheckForUpdates=False)
    LAUNCH["configure_visual_capture"](config)
    # Unthrottled can reuse the previous video buffer even with FrameSkip=0.
    if mode in NO_WAIT_VIDEO or mode == FAST_WRAM:
        config["ClockThrottle"] = False
        config["Unthrottled"] = mode == FAST_WRAM
    return config


def environment(root, portable, temporary):
    home = root/"home"
    for folder in (home, home/".config", home/".cache", home/".local"):
        folder.mkdir(mode=0o700)
    env = dict(os.environ, HOME=str(home), XDG_CONFIG_HOME=str(home/".config"),
               XDG_CACHE_HOME=str(home/".cache"), XDG_DATA_HOME=str(home/".local"),
               TMPDIR=temporary, SDL_AUDIODRIVER="dummy", ALSOFT_DRIVERS="null",
               MONO_CRASH_NOFILE="1", MONO_WINFORMS_XIM_STYLE="disabled", LIBGL_ALWAYS_SOFTWARE="1")
    for key in ("DISPLAY", "WAYLAND_DISPLAY", "XAUTHORITY", "DBUS_SESSION_BUS_ADDRESS"):
        env.pop(key, None)
    for key, extra in (("LD_LIBRARY_PATH", [portable/"dll", portable]), ("MONO_PATH", [portable/"dll"])):
        env[key] = os.pathsep.join([str(p) for p in extra] + [p for p in env.get(key, "").split(os.pathsep) if p])
    return env


def capture(root, emulator, movie, rom, firmware, game, mode, timeout, *, script_text=None,
            core_override=None, x11_shm=True):
    """Use a new display, home, core process and portable directory per trial."""
    require(movie is None or core_override is None, "Cannot override the recording core")
    config_data = settings_for(game, core_override=core_override, mode=mode)
    if mode == FAST_WRAM:
        require(script_text and "client.invisibleemulation(true)" in script_text
                and "screenshot" not in script_text.lower(), "Expected a logic-only WRAM observer")
    if movie is None:
        require(script_text is not None and mode == "normal", "Cold starts require a normal-speed observer")
    root.mkdir(mode=0o700)
    portable = root/"emulator"
    portable.mkdir()
    for name in ("EmuHawk.exe", "EmuHawk.exe.config", "defctrl.json"):
        shutil.copyfile(emulator.parent/name, portable/name)
    for name in ("dll", "gamedb", "Shaders"):
        shutil.copytree(emulator.parent/name, portable/name)
    (portable/"Firmware").mkdir()
    if game in ("X2", "X3"):
        shutil.copyfile(firmware, portable/"Firmware/SNES_cx4.rom")
    shutil.copyfile(rom, root/"source.sfc")
    (root/"source.sfc").chmod(0o400)
    if movie is not None:
        shutil.copyfile(movie, root/"recording.bk2")
    config = root/"config.json"
    config.write_text(json.dumps(config_data), encoding="utf-8")
    script = root/"read.lua"
    script.write_text(render(root, game, mode) if script_text is None else script_text, encoding="utf-8")
    display = "-screen 0 1200x900x24 -nolisten tcp"
    if not x11_shm:
        display += " -extension MIT-SHM"
    cmd = ["xvfb-run", "-a", "-s", display, "mono", "EmuHawk.exe",
           "--gdi", "--chromeless", f"--config={config}",
           *([f"--movie={root/'recording.bk2'}"] if movie is not None else []),
           f"--lua={script}", str(root/"source.sfc")]
    # Mono creates a Unix socket under TMPDIR. Long run paths can exceed
    # the kernel's sockaddr_un limit, independently of the movie filename.
    with TemporaryDirectory(prefix="bh-") as temporary, (root/"process.log").open("w") as log:
        require(len(os.fsencode(temporary)) <= 60, "Choose a shorter TMPDIR for Mono IPC")
        with LAUNCH["BackgroundProcess"](cmd, cwd=portable, env=environment(root, portable, temporary),
                                         start_new_session=True, stdout=log, stderr=subprocess.STDOUT) as proc:
            try:
                status = proc.wait(timeout=timeout)
            except subprocess.TimeoutExpired:
                os.killpg(proc.pid, signal.SIGKILL)
                proc.wait()
                raise
    require(status == 0, f"{mode} exited with {status}. Check the private log")
    require(not (root/"error.txt").exists(), f"{mode} Lua failure. Check the private error.txt")
    result = (root/"result.txt").read_text(encoding="utf-8")
    require(result == "OK", f"{mode} Lua failure. {result}")
    require(digest(rom) == digest(root/"source.sfc") and
            (movie is None or digest(movie) == digest(root/"recording.bk2")),
            "Private input copy changed")


def playback_checks(root, mode, game, *, core_override=None):
    """Validate the portable configuration, EmuHawk log and Lua completion."""
    require(core_override is None or not (root/"recording.bk2").exists(), "Recording core changed")
    core = selected_core(game, core_override)
    config = json.loads((root/"config.json").read_text(encoding="utf-8-sig"))
    for key in ("SoundEnabled", "SoundThrottle", "SkipLagFrame",
                "TurboSeek", "FrameSkip", "AutoMinimizeSkipping", "AcceptBackgroundInput"):
        require(not config[key], f"{mode} unexpected {key}")
    require(config["Unthrottled"] is (mode == FAST_WRAM) and
            config["ClockThrottle"] is (mode not in (*NO_WAIT_VIDEO, FAST_WRAM)) and
            config["SpeedPercent"] == 100 and
            config["PreferredCores"]["SNES"] == core and config["StartPaused"],
            f"{mode} clock, core or startup changed")
    log = (root/"process.log").read_text(encoding="utf-8", errors="replace")
    require(f"`{MODULES[core]}`" in log, f"{mode} missing Waterbox module")
    if game in ("X2", "X3"):
        require("SNES+CX4 : "+CX4.upper() in log, f"{mode} missing active CX4 receipt")
    warnings = dict(waterboxHashMismatch=log.count("Unexpected MemoryBlock hash mismatch."),
                    x11BadMatch=log.count("Error: BadMatch"))
    require((root/"result.txt").read_text(encoding="utf-8") == "OK", f"{mode} incomplete script")
    return warnings


def _metadata(root, mode, game, count, visits):
    require(mode != FAST_WRAM, "Expected a video observer")
    require(type(visits) is int and VISITS <= visits <= count+1, "Invalid movie prefix")
    warnings = playback_checks(root, mode, game)
    proof = (root/"runtime.txt").read_text(encoding="utf-8").splitlines()
    core = CORES[game]
    pause = "normal" if mode in ("normal", "normal-no-wait") else "paused"
    throttle = "false" if mode in NO_WAIT_VIDEO else "true"
    expected = ("version 2.11 Lua 5.4", f"image SNES {REVISIONS[game].upper()}",
                f"movie true true {count} PLAY true", f"core {core} {core}",
                f"verified {visits} {pause} false 100 {throttle} 0")
    require(all(line in proof for line in expected), f"{mode} invalid Lua receipt")
    fields, rows = read_trace(root/"domains.csv", mode, visits)
    labels, states = read_trace(root/"frames.csv", mode, visits)
    require(labels == FIELDS, f"{mode} wrong trace format")
    required = SIZES if game in ("X2", "X3") else {k: SIZES[k] for k in ("WRAM", "VRAM")}
    require(all(f"{k}:{n}" in fields for k, n in required.items()) and
            len({s.split(":")[0] for s in fields}) == len(fields), f"{mode} unexpected domains")
    for row in rows:
        require(all(SHA256.fullmatch(v) for v in row[1:]), f"{mode} malformed digest at {row[0]}")
    for state in states:
        require(state[1] in ("0", "1") and all(k.isdecimal() for k in state),
                f"{mode} invalid trace at {state[0]}")
    return dict(fields=fields, rows=rows, states=states, images={}, warnings=warnings,
                pixels=[], dimensions=[], movie=digest(root/"recording.bk2"),
                rom=sha1((root/"source.sfc").read_bytes()).hexdigest(),
                emulator=digest(root/"emulator"/"EmuHawk.exe"),
                core=digest(root/"emulator"/"dll"/(MODULES[core]+".zst")))


def measure_images(runs, visits):
    """Read every file. Share one decode for equal bytes within this frame only."""
    from PIL import Image

    for i in range(visits):
        decoded = {}
        for root, mode, record in runs:
            data = (root/f"native-{i}.png").read_bytes()
            if data not in decoded:
                with Image.open(BytesIO(data)) as im:
                    require(im.format == "PNG" and im.width in (256, 512) and 200 <= im.height <= 512,
                            f"{mode} unexpected frame shape at {i}")
                    decoded[data] = (im.size, sha256(im.convert("RGBA").tobytes()).hexdigest(),
                                     sha256(data).hexdigest().upper())
            size, rgba, png = decoded[data]
            record["dimensions"].append(size)
            record["pixels"].append(rgba)
            record["images"][str(i)] = png


def read_runs(sources, game, count, *, visits=VISITS):
    """Validate each (folder, mode) pair and read the same prefix in lockstep."""
    runs = [(root, mode, _metadata(root, mode, game, count, visits)) for root, mode in sources]
    measure_images(runs, visits)
    return [record for _, _, record in runs]


def read_run(root, mode, game, count, *, visits=VISITS):
    """Read the legacy 61 samples or an explicit contiguous prefix of a longer movie."""
    return read_runs([(root, mode)], game, count, visits=visits)[0]


def compare(primary, other, mode):
    visits = len(primary["rows"])
    require(visits >= VISITS and len(other["rows"]) == visits, f"{mode} unequal or short movie prefixes")
    for key in ("movie", "rom", "emulator", "core", "fields"):
        require(primary[key] == other[key], f"{mode} different {key}")
    for i in range(visits):
        for key, names in (("rows", primary["fields"]), ("states", FIELDS)):
            for name, a, b in zip(names, primary[key][i], other[key][i], strict=True):
                require(a == b, f"{mode} different {name} at frame {i}")
        for key in ("dimensions", "pixels"):
            require(primary[key][i] == other[key][i], f"{mode} different {key} at frame {i}")
        require(primary["images"][str(i)] == other["images"][str(i)], f"{mode} different PNG at frame {i}")


def framebuffer(root, primary):
    """Check the independent display saved with the movie, when available."""
    from PIL import Image

    with ZipFile(root/"recording.bk2") as movie:
        if "Framebuffer.bmp" not in movie.namelist():
            return "absent"
        require(movie.getinfo("Framebuffer.bmp").file_size <= 2 * 1024 * 1024, "Unexpected framebuffer size")
        with Image.open(BytesIO(movie.read("Framebuffer.bmp"))) as saved:
            require(saved.format == "BMP" and saved.size == primary["dimensions"][0],
                    "Unexpected initial framebuffer format or dimensions")
            return "match" if sha256(saved.convert("RGBA").tobytes()).hexdigest() == primary["pixels"][0] else "different"


def summarize(root, game, count, *, modes=MODES, visits=VISITS):
    first, *others = read_runs([(root/m, m) for m in modes], game, count, visits=visits)
    require(first["rom"] == REVISIONS[game], "Unexpected private ROM")
    warnings = {modes[0]: first["warnings"]}
    for mode, other in zip(modes[1:], others, strict=True):
        warnings[mode] = other["warnings"]
        compare(first, other, mode)
    fields, rows = first["fields"], first["rows"]
    different = {name: len({r[i] for r in rows}) for i, name in enumerate(fields) if i > 0}
    def sequence(items):
        return sha256(b"".join(bytes.fromhex(x) for x in items)).hexdigest()
    return dict(game=game, romSha1=first["rom"], core=CORES[game],
                cx4Sha1=CX4 if game != "X1" else None, warnings=warnings,
                movieSha256=first["movie"], movieInputs=count, emuhawkSha256=first["emulator"],
                waterboxFileSha256=first["core"], inputs=visits-1, samplesPerRun=visits, runs=modes,
                initialFramebuffer=framebuffer(root/modes[0], first),
                domainDistinctHashes=different, imageSizes=sorted(set(first["dimensions"])),
                distinctImages=len(set(first["pixels"])),
                repeats=repeated_images(first["images"], fields, rows),
                domainsCsvSha256=digest(root/modes[0]/"domains.csv"),
                statesCsvSha256=digest(root/modes[0]/"frames.csv"),
                pngSequenceSha256=sequence(first["images"].values()),
                rgbaSequenceSha256=sequence(first["pixels"]))


def main():
    args = argparse.ArgumentParser(description=__doc__)
    for name in ("movie", "rom", "emulator", "output"):
        args.add_argument("--"+name, type=Path, required=True)
    args.add_argument("--cx4", type=Path)
    args.add_argument("--timeout", type=int, default=120)
    args.add_argument("--benchmark-inputs", type=int, metavar="N",
                      help="Compare N inputs at normal speed and without clock waits, with and without pausing")
    opt = args.parse_args()
    require(sys.platform == "linux" and opt.emulator.name == "EmuHawk.exe", "Use EmuHawk.exe on Linux")
    game, count = inspect(opt.movie, opt.rom, opt.cx4)
    benchmark = opt.benchmark_inputs is not None
    inputs = opt.benchmark_inputs if benchmark else VISITS - 1
    require(VISITS - 1 <= inputs <= count, "Choose a prefix from 60 to the movie length")
    modes = ("normal", "paused-a", *NO_WAIT_VIDEO) if benchmark else MODES
    sources = [opt.rom, opt.movie, opt.emulator]
    if game != "X1":
        sources.append(opt.cx4)
    before = list(map(digest, sources))
    root = opt.output.resolve()
    require(not any((parent/".git").exists() for parent in (root, *root.parents)),
            "Place the private audit outside any Git checkout")
    root.mkdir(mode=0o700, parents=True, exist_ok=False)
    try:
        seconds = {}
        for mode in modes:
            script = render(root/mode, game, mode, inputs=inputs)
            if inputs == count:
                script = through_last_input(script)
            start = perf_counter()
            capture(root/mode, opt.emulator, opt.movie, opt.rom, opt.cx4, game, mode, opt.timeout,
                    script_text=script)
            seconds[mode] = round(perf_counter() - start, 3)
        receipt = summarize(root, game, count, modes=modes, visits=inputs + 1)
        if benchmark:
            receipt["captureSeconds"] = seconds
        require(receipt["movieSha256"] == before[1], "Unexpected private movie")
    finally:
        require(list(map(digest, sources)) == before, "A source file changed during capture")
    text = json.dumps(receipt, indent=2)
    (root/"receipt.json").write_text(text+"\n", encoding="utf-8")
    print(text)


if __name__ == "__main__":
    main()
