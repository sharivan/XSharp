"""Record charged X2 Crystal Hunter's admitted updates and native HDMA tables.

Uses a prepared BSNES state without moving X or injecting palettes/graphics.
Only arm ownership, weapon selection and energy are controlled; native input
emits the charge. Stock-core video/lag and actor-update markers stay separate.
"""
import argparse
import json
import hashlib
import struct
from pathlib import Path
import runpy

ROOT = Path(__file__).resolve().parents[2]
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
 local touched={};local actors={};local rows={};local seen=false;local after=0
 event.on_bus_exec(function()
  local p=emu.getregister('D')
  if p>=0x10D8 and p<0x1318 and (p-0x10D8)%64==0 and memory.read_u8(p+10,'WRAM')==0x10 then
   touched[p]=(touched[p] or 0)+1;actors[p]=true
  end
 end,0x019CCF,'Crystal Hunter charged actor10 entry','System Bus')
 local function words(start,count)
  local result={};for i=0,count-1 do result[#result+1]=memory.read_u16_le(start+i*2,'WRAM')end;return result
 end
 local function bytes(start,count)
  local result={};for i=0,count-1 do result[#result+1]=memory.read_u8(start+i,'WRAM')end;return result
 end
 memory.write_u8(0x1FD0,memory.read_u8(0x1FD0,'WRAM')|2,'WRAM')
 memory.write_u8(0xA0B,2,'WRAM');memory.write_u16_le(0x1FBA,0xDC00,'WRAM')
 for i=0,1050 do
  touched={};joypad.set({Y=i>=10 and i<170,Right=@MOVE@ and i>=170 and i<370},1);emu.frameadvance()
  local active=false
  for p in pairs(actors)do
   if (touched[p] or 0)>1 then error('Multiple actor entries per video frame need an instruction-level trace')end
   if memory.read_u8(p,'WRAM')~=0 and memory.read_u8(p+10,'WRAM')==0x10 then
    seen=true;active=true
    rows[#rows+1]={opportunity=i,videoFrame=emu.framecount(),lag=emu.islagged(),admitted=touched[p]~=nil,
     frame=memory.read_u8(0x9CC,'WRAM'),slot=p,routine=memory.read_u8(p+1,'WRAM'),
     pulseClock=memory.read_u16_le(p+0x37,'WRAM'),parity=memory.read_u8(p+0x39,'WRAM'),
     spreadClock=memory.read_u16_le(p+0x3A,'WRAM'),timer=memory.read_u8(p+0x3C,'WRAM'),
     cameraY=memory.read_u16_le(0x1E60,'WRAM'),gate=memory.read_u8(0x1F32,'WRAM'),
     playerX=memory.read_u16_le(0x9DD,'WRAM'),playerY=memory.read_u16_le(0x9E0,'WRAM'),
     playerRoutine=memory.read_u8(0x9D9,'WRAM'),playerLock=memory.read_u8(0xA55,'WRAM'),freeze=bytes(0x1F25,7),
     header=bytes(0x8D1,7),hdmaPrefix=bytes(0x902,16),hdma=bytes(0x952,10),
     first=words(0x1C640,224),second=words(0x1C840,224)}
   end
  end
  if seen and not active then after=after+1;if after>=3 then break end end
 end
 assert(seen,'Native charged actor10 was not emitted')
 local f=assert(io.open(ROOT..'/warp.json','w'));f:write(json(rows));f:close()
 local done=assert(io.open(ROOT..'/done.txt','w'));done:write('complete');done:close();client.exit()
end
local ok,err=pcall(main)
if not ok then local f=assert(io.open(ROOT..'/error.txt','w'));f:write(tostring(err));f:close();client.exit()end
'''


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, default=ROOT / "XSharp/Assets/ROMs/BestGame.mmx")
    parser.add_argument("--state", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--emulator", type=Path, default=Path(r"C:\Program Files\BizHawk\EmuHawk.exe"))
    parser.add_argument("--move", action="store_true", help="Hold Right during the transition to measure native movement admission")
    args = parser.parse_args()
    helper = runpy.run_path(str(ROOT / "tools/parity/capture_speed_burner_trail.py"))
    receipt = helper["run_prepared_capture"](args.rom, args.state, args.output, args.emulator, LUA.replace("@MOVE@", "true" if args.move else "false"))
    rows = json.loads((args.output / "warp.json").read_text())
    transition = [row for row in rows if row["routine"] == 2 and row["admitted"]]
    if not transition or not any(row["routine"] == 4 for row in rows):
        raise RuntimeError("Both native transition and slowdown phases are required")
    receipt.update(controlledWrites=["arm ownership bit02 at1FD0", "selection02 at0A0B", "energyDC00 at1FBA"],
                   scope="Prepared actor10 HDMA/update evidence; no stage/camera/palette/graphics injection",
                   transitionRightHeld=args.move,
                   rows=rows)
    (args.output / "native-warp.json").write_text(json.dumps(receipt, indent=2) + "\n", encoding="utf-8")
    summary = {key: value for key, value in receipt.items() if key != "rows"}
    summary["validationScope"] = "All 180 admitted distortion builds: both 224-word buffers, clocks, parity and HDMA enable. No rendered-pixel equivalence claim."
    summary["rows"] = []
    for row in rows:
        if not row["admitted"] or not (row["routine"] == 2 or row["routine"] == 4 and row["timer"] == 240):
            continue
        compact = {key: value for key, value in row.items() if key not in ("first", "second")}
        for key in ("first", "second"):
            compact[key + "Sha256"] = hashlib.sha256(struct.pack("<224H", *row[key])).hexdigest().upper()
        summary["rows"].append(compact)
    if len(summary["rows"]) != 180:
        raise RuntimeError("The complete 180-update transition was not captured")
    (args.output / "native-warp-summary.json").write_text(json.dumps(summary, indent=2) + "\n", encoding="utf-8")
    print(f"Captured {len(transition)} admitted transition rows and {len(rows)} video opportunities: {args.output}")


if __name__ == "__main__":
    main()
