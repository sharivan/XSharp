"""Compare X1 player/camera/PPU association after a natural Penguin stage entry.

Uses the existing private muted Snes9x/Stage Select workflow. The sole runtime
write is player invulnerability; motion and camera are controlled by inputs.
"""
import importlib.util
import json
from pathlib import Path
import sys


def probe(game):
    if game != "X1":
        raise ValueError("This reference targets the reviewed X1 USA layout.")
    return r'''
 local csv=assert(io.open(ROOT..'/camera-presentation.csv','w'))
 csv:write('case,step,frame,lag,x,y,vx,vy,state,substate,cameraX,cameraY\n')
 local available={}
 for _,domain in ipairs(memory.getmemorydomainlist())do available[domain]=true end
 for _,name in ipairs({'walk','dash','jump'}) do
  assert(savestate.load(ROOT..'/before.State',true))
  for tick=1,140 do
   memory.write_u8(0xC13,255,'WRAM') -- Safety only; no position/camera/collision writes.
   local pad={Right=true}
   if name=='dash' then pad.A=tick>=8 end
   if name=='jump' then pad.B=tick>=24 and tick<=48 end
   step('camera-'..name,pad)
   local function u(at)return memory.read_u16_le(at,'WRAM')end
   local function t(at)return memory.read_u24_le(at,'WRAM')end
   local row={name,tick,emu.framecount(),emu.islagged()and 1 or 0,t(0xBAC),t(0xBAF),
    memory.read_s16_le(0xBC2,'WRAM'),memory.read_s16_le(0xBC4,'WRAM'),memory.read_u8(0xBAA,'WRAM'),
    memory.read_u8(0xBAB,'WRAM'),u(0x1E4D),u(0x1E50)}
   csv:write(table.concat(row,',')..'\n')
   if tick>=60 and tick<=68 then
    client.screenshot(ROOT..'/camera-'..name..'-'..tick..'.png')
    local f=assert(io.open(ROOT..'/camera-'..name..'-'..tick..'-WRAM.bin','wb'))
    for at=0,0x1fff,256 do
     local b=memory.read_bytes_as_array(at,256,'WRAM');local first=b[0]~=nil and 0 or 1
     f:write(string.char(table.unpack(b,first,first+255)))
    end
    f:close()
    if available['OAM']then
     local o=assert(io.open(ROOT..'/camera-'..name..'-'..tick..'-OAM.bin','wb'))
     local n=memory.getmemorydomainsize('OAM')
     for at=0,n-1 do o:write(string.char(memory.read_u8(at,'OAM')))end
     o:close()
    end
   end
  end
 end
 csv:close()
 assert(savestate.load(ROOT..'/opened.State',true))
'''


def main():
    spec = importlib.util.spec_from_file_location("camera_capture_host", Path(__file__).with_name("capture_pause_menu.py"))
    host = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(host)
    host.armor_dash_probe = probe
    if "--probe-armor-dash" not in sys.argv:
        sys.argv.append("--probe-armor-dash")
    host.main()
    root = Path(sys.argv[sys.argv.index("--output") + 1])
    path = root / "manifest.json"
    data = json.loads(path.read_text(encoding="utf-8"))
    data.update(scope="Native input-only walk/dash/jump motion after Stage Select; invulnerability only. Camera/PPU association reference, not full XSharp parity.")
    path.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()
