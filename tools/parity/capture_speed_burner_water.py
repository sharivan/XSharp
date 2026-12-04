"""Controlled X2 submerged Speed Burner reference from a prepared BSNES state.

The native global waterline is set to1 to admit the real underwater branches
without relocating X, changing the stage or injecting graphics/palettes. This
is conditional controller evidence, not a natural route through a water stage.
"""
import argparse
import json
from pathlib import Path
import runpy

SUPPORT = runpy.run_path(str(Path(__file__).with_name("capture_speed_burner_trail.py")))
ROOT = SUPPORT["ROOT"]
LUA = r'''
local ROOT=[[@ROOT@]]
local function json(v)
 if type(v)=='number' or type(v)=='boolean' then return tostring(v)end
 local r={};if #v>0 then for _,x in ipairs(v)do r[#r+1]=json(x)end;return '['..table.concat(r,',')..']'end
 for k,x in pairs(v)do r[#r+1]=string.format('%q',k)..':'..json(x)end;return '{'..table.concat(r,',')..'}'
end
local function main()
 client.SetSoundOn(false);if movie.isloaded()then movie.stop()end
 assert(savestate.load(ROOT..'/source.State',true));client.unpause()
 local plumes={};local vapor={};local aliveP={};local aliveV={};local touchedP={};local touchedV={};local step=0
 local function pool(first,last,id)
  local p=emu.getregister('D')
  if p>=first and p<last and (p-first)%32==0 and memory.read_u8(p+10,'WRAM')==id then return p end
 end
 event.on_bus_exec(function()
  local p=pool(0xB48,0xCC8,6);if not p then return end
  touchedP[p]=(touchedP[p]or 0)+1
  if memory.read_u8(p+1,'WRAM')==0 then
   local row={slot=p,birthStep=step,x=memory.read_u24_le(p+4,'WRAM'),y=memory.read_u24_le(p+7,'WRAM'),
    lower=(memory.read_u8(p+11,'WRAM')&1)==0,updates={}}
   aliveP[p]=row;plumes[#plumes+1]=row
  end
 end,0x02AB37,'Water plume entry','System Bus')
 event.on_bus_exec(function()
  local p=pool(0x1818,0x1D18,0x31);if not p then return end
  touchedV[p]=(touchedV[p]or 0)+1
  if memory.read_u8(p+1,'WRAM')==0 then
   local row={slot=p,birthStep=step,x=memory.read_u24_le(p+4,'WRAM'),y=memory.read_u24_le(p+7,'WRAM'),
    compact=memory.read_u8(p+11,'WRAM')~=0,updates={}}
   aliveV[p]=row;vapor[#vapor+1]=row
  end
 end,0x01F177,'Water vapor entry','System Bus')
 memory.write_u8(0xA0B,0x10,'WRAM');memory.write_u16_le(0x1FC8,0xDC00,'WRAM')
 for i=0,65 do
  step=i;touchedP={};touchedV={};memory.write_u16_le(0x1F40,1,'WRAM')
  joypad.set({Y=i>=10 and i<12},1);emu.frameadvance()
  for _,data in ipairs({{aliveP,touchedP,6},{aliveV,touchedV,0x31}})do
   for p,row in pairs(data[1])do
    if (data[2][p]or 0)>1 then error('Multiple admitted updates in a video frame')end
    if memory.read_u8(p,'WRAM')~=0 and memory.read_u8(p+10,'WRAM')==data[3] and data[2][p] then
     local u={frame=memory.read_u8(0x9CC,'WRAM'),videoFrame=emu.framecount(),lag=emu.islagged(),
      x=memory.read_u24_le(p+4,'WRAM'),y=memory.read_u24_le(p+7,'WRAM'),
      vx=memory.read_s16_le(p+26,'WRAM'),vy=memory.read_s16_le(p+28,'WRAM'),
      image=memory.read_u8(p+23,'WRAM')&127,queue=memory.read_u8(p+18,'WRAM')}
     if data[3]==6 then
      local owner=memory.read_u16_le(p+12,'WRAM')
      local dx=(memory.read_u16_le(owner+5,'WRAM')-memory.read_u16_le(owner+34,'WRAM'))&65535
      u.ownerDelta=dx>=32768 and dx-65536 or dx;u.ownerAlive=memory.read_u8(owner,'WRAM')~=0
     end
     row.updates[#row.updates+1]=u
    elseif memory.read_u8(p,'WRAM')==0 or memory.read_u8(p+10,'WRAM')~=data[3]then data[1][p]=nil end
   end
  end
 end
 local f=assert(io.open(ROOT..'/water.json','w'));f:write(json({plumes=plumes,vapor=vapor}));f:close()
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
    args = parser.parse_args()
    receipt = SUPPORT["run_prepared_capture"](args.rom, args.state, args.output, args.emulator, LUA)
    result = json.loads((args.output / "water.json").read_text())
    if len(result["plumes"]) != 2 or not result["vapor"]:
        raise RuntimeError("Missing both plumes or independent native vapor")
    receipt.update(controlledWrites=["player selection10", "weapon energy DC00 at1FC8", "global waterline1 at1F40 before every frame"],
                   scope="Conditional submerged actor execution; no player-position, stage, graphics or palette injection",
                   **result)
    (args.output / "native-water.json").write_text(json.dumps(receipt, indent=2) + "\n", encoding="utf-8")
    print(f"Captured {len(result['plumes'])} native plumes and {len(result['vapor'])} vapor actors: {args.output}")


if __name__ == "__main__":
    main()
