"""Capture X2 small06 dry trails from a prepared BSNES state, without moving X.

Only Speed Burner ownership/energy and selection are set. Native input emits
the weapon; its original allocators, RNG, controllers and resource loaders run.
The capture is conditional evidence for this actor, not a controller-only route.
"""
import argparse
import hashlib
import json
from pathlib import Path
import runpy
import subprocess

ROOT = Path(__file__).resolve().parents[2]
ROM_SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"
LUA = r'''
local ROOT=[[@ROOT@]]
local function json(value)
 if type(value)=='number' or type(value)=='boolean' then return tostring(value) end
 local rows={}
 if #value>0 then
  for _,v in ipairs(value)do rows[#rows+1]=json(v)end
  return '['..table.concat(rows,',')..']'
 end
 for k,v in pairs(value)do rows[#rows+1]=string.format('%q',k)..':'..json(v)end
 return '{'..table.concat(rows,',')..'}'
end
local function main()
 client.SetSoundOn(false)
 if movie.isloaded() then movie.stop() end
 assert(savestate.load(ROOT..'/source.State',true));client.unpause()
 local births={};local active={};local touched={};local step=0
 local function small()
  local p=emu.getregister('D')
  if p>=0xB48 and p<0xCC8 and (p-0xB48)%32==0 and memory.read_u8(p+10,'WRAM')==6 then return p end
 end
 event.on_bus_exec(function()
  local p=small()
  if p then touched[p]=(touched[p] or 0)+1 end
  if p and memory.read_u8(p+1,'WRAM')==0 and memory.read_u8(p+11,'WRAM')<128 then
   local row={slot=p,birthStep=step,x=memory.read_u24_le(p+4,'WRAM'),y=memory.read_u24_le(p+7,'WRAM'),
    right=(memory.read_u8(p+17,'WRAM')&64)~=0,random={},updates={}}
   active[p]=row;births[#births+1]=row
  end
 end,0x02AAA4,'Speed Burner small06 entry','System Bus')
 event.on_bus_exec(function()
  local p=small();local row=p and active[p]
  if row and #row.random<5 then row.random[#row.random+1]=emu.getregister('A')&255 end
 end,0x08CB5B,'Speed Burner small06 RNG return','System Bus')
 memory.write_u8(0xA0B,0x10,'WRAM')
 memory.write_u16_le(0x1FC8,0xDC00,'WRAM')
 for i=0,65 do
  step=i;touched={};joypad.set({Y=i>=10 and i<12},1);emu.frameadvance()
  for p,row in pairs(active) do
   if (touched[p] or 0)>1 then error('Multiple actor updates in one video frame require an instruction-level trace') end
   if memory.read_u8(p,'WRAM')~=0 and memory.read_u8(p+10,'WRAM')==6 and touched[p] then
    row.updates[#row.updates+1]={frame=memory.read_u8(0x9CC,'WRAM'),videoFrame=emu.framecount(),lag=emu.islagged(),
     x=memory.read_u24_le(p+4,'WRAM'),y=memory.read_u24_le(p+7,'WRAM'),
     vx=memory.read_s16_le(p+26,'WRAM'),vy=memory.read_s16_le(p+28,'WRAM'),
     timer=memory.read_u8(p+16,'WRAM'),image=memory.read_u8(p+23,'WRAM')&127,
     draw=(memory.read_u8(p+14,'WRAM')&1)~=0}
   elseif memory.read_u8(p,'WRAM')==0 or memory.read_u8(p+10,'WRAM')~=6 then active[p]=nil end
  end
 end
 local f=assert(io.open(ROOT..'/trails.json','w'));f:write(json(births));f:close()
 local done=assert(io.open(ROOT..'/done.txt','w'));done:write('complete');done:close()
 client.exit()
end
local ok,err=pcall(main)
if not ok then local f=assert(io.open(ROOT..'/error.txt','w'));f:write(tostring(err));f:close();client.exit() end
'''


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def run_prepared_capture(rom, state, output, emulator, lua):
    """Shared X2 capture setup. The supplied Lua must emit done/error markers.

    This helper only prepares a private environment; each probe validates its
    own observations and labels every controlled native-memory write.
    """
    rom, state, output, emulator = [p.resolve() for p in (rom, state, output, emulator)]
    if hashlib.sha1(rom.read_bytes()).hexdigest().upper() != ROM_SHA1:
        raise ValueError("The supported headerless X2 USA ROM is required")
    if output.exists() and any(output.iterdir()):
        raise ValueError("Use an absent or empty output directory")
    config_path = emulator.parent / "config.ini"
    protected = {p: digest(p) for p in (rom, state, config_path)}
    output.mkdir(parents=True, exist_ok=True)
    (output / "source.State").write_bytes(state.read_bytes())
    config = json.loads(config_path.read_text(encoding="utf-8-sig"))
    for entry in config["PathEntries"]["Paths"]:
        if entry["Type"] == "Firmware":
            path = Path(entry["Path"])
            entry["Path"] = str(path if path.is_absolute() else (emulator.parent / path).resolve())
        else:
            path = output / "paths" / entry["System"] / entry["Type"].replace("/", "_")
            path.mkdir(parents=True, exist_ok=True)
            entry["Path"] = str(path)
    config.update(SoundEnabled=False, SoundThrottle=False, ClockThrottle=False, VSyncThrottle=False,
                  Unthrottled=True, RunInBackground=True, AcceptBackgroundInput=False,
                  SingleInstanceMode=False, StartPaused=True, SkipLagFrame=False, FrameSkip=0)
    config["PreferredCores"]["SNES"] = "BSNESv115+"
    for key, value in config.items():
        if key.startswith("Recent") and isinstance(value, dict):
            value["AutoLoad"] = False
    (output / "config.json").write_text(json.dumps(config), encoding="utf-8")
    script = output / "capture.lua"
    script.write_text(lua.replace("@ROOT@", output.as_posix()), encoding="utf-8")
    run = runpy.run_path(str(ROOT / "tools/bizhawk/background_process.py"))["run_background"]
    with (output / "process.log").open("w") as log:
        run([str(emulator), "--gdi", "--chromeless", "--config=" + str(output / "config.json"),
             "--lua=" + str(script), str(rom)], timeout=90, check=True,
            cwd=emulator.parent, stdout=log, stderr=subprocess.STDOUT)
    for path, expected in protected.items():
        if digest(path) != expected:
            raise RuntimeError("A protected input changed: " + str(path))
    if (output / "error.txt").exists():
        raise RuntimeError((output / "error.txt").read_text())
    if not (output / "done.txt").exists():
        raise RuntimeError("Capture did not complete")
    return dict(schema=1, game="X2", core="BSNESv115+", romSha1=ROM_SHA1,
                   sourceStateSha256=protected[state], emulatorSha256=digest(emulator),
                   coreLibrarySha256=digest(emulator.parent / "dll/bsnes.wbx.zst"),
                   coreTimingSettings={key: value for key, value in config.get("CoreSyncSettings", {}).get(
                       "BizHawk.Emulation.Cores.Nintendo.BSNES.BsnesCore", {}).items()
                       if key in ("FastPPU", "FastDSP", "FastCoprocessors", "Hotfixes", "Entropy", "RegionOverride")},
                   scriptSha256=digest(script))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, default=ROOT / "XSharp/Assets/ROMs/BestGame.mmx")
    parser.add_argument("--state", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--emulator", type=Path, default=Path(r"C:\Program Files\BizHawk\EmuHawk.exe"))
    args = parser.parse_args()
    receipt = run_prepared_capture(args.rom, args.state, args.output, args.emulator, LUA)
    output = args.output.resolve()
    trails = json.loads((output / "trails.json").read_text())
    if not trails or any(len(row["random"]) != 5 or not row["updates"] for row in trails):
        raise RuntimeError("Missing native actor06 initialization or five-draw RNG evidence")
    receipt.update(controlledWrites=["player selection10", "weapon energy DC00 at1FC8"],
                   scope="Prepared-state actor06 admitted updates with separate video/lag markers; no movement or stage/palette injection",
                   trails=trails)
    (output / "native-trails.json").write_text(json.dumps(receipt, indent=2) + "\n", encoding="utf-8")
    print(f"Captured {len(trails)} native dry trails with five RNG draws each: {output}")


if __name__ == "__main__":
    main()
