"""Capture Hadouken from a naturally initialized X1 stage in private muted Snes9x.

Uses capture_pause_menu.py's protected-source/background host. Only inventory,
capacity and HP are set; stage selection, travel, player actions, collisions,
graphics loads and palettes remain native. No coordinate/state/palette writes.
"""
import importlib.util
import json
from pathlib import Path
import sys


def probe(game):
    if game != "X1":
        raise ValueError("This focused Hadouken experiment requires X1")
    return r'''
 assert(savestate.load(ROOT.."/before.State",true))
 assert(memory.read_u8(0x1F7A,"WRAM")==8,"Expected naturally initialized Penguin stage")
 memory.write_u8(0x1F7E,0x80,"WRAM")
 memory.write_u8(0x1F9A,0x20,"WRAM")
 memory.write_u8(0xBCF,0x20,"WRAM")
 for i=1,8 do step("hadouken-ready") end
 assert(memory.read_u8(0xBAA,"WRAM")==0,"Expected grounded idle at stage entry")
 local csv=assert(io.open(ROOT.."/hadouken.csv","w"))
 csv:write("relative,frame,lag,state,substate,parser,timer,health,x,y,vx,vy,image_raw,flags,raw_plus22,weapon_slot,routine,weapon_x,weapon_y,weapon_vx,weapon_flags,weapon_image_raw\n")
 local observed=false
 for relative=0,87 do
  local pad={}
  if relative==2 then pad.Down=true end
  if relative==3 then pad.Down=true pad.Right=true end
  if relative==4 then pad.Right=true end
  if relative==5 then pad.Right=true pad.Y=true end
  step("hadouken",pad)
  local function b(at)return memory.read_u8(at,"WRAM")end
  if b(0xBAA)==0x42 then observed=true end
  local weapon=nil
  for at=0x1228,0x13E8,0x40 do
   if b(at)~=0 and b(at+10)==4 then weapon=at break end
  end
  local row={relative,emu.framecount(),emu.islagged()and 1 or 0,b(0xBAA),b(0xBAB),b(0xC27),b(0xC28),b(0xBCF),
   memory.read_u24_le(0xBAC,"WRAM"),memory.read_u24_le(0xBAF,"WRAM"),memory.read_s16_le(0xBC2,"WRAM"),memory.read_s16_le(0xBC4,"WRAM"),
   b(0xBBF),b(0xBB7),b(0xBCA),weapon or 0}
  if weapon then
   for _,offset in ipairs({1})do row[#row+1]=b(weapon+offset)end
   row[#row+1]=memory.read_u24_le(weapon+4,"WRAM") row[#row+1]=memory.read_u24_le(weapon+7,"WRAM")
   row[#row+1]=memory.read_s16_le(weapon+26,"WRAM") row[#row+1]=b(weapon+15) row[#row+1]=b(weapon+23)
  else for i=1,6 do row[#row+1]=0 end end
  csv:write(table.concat(row,",").."\n") csv:flush()
  -- Consecutive simulation is retained. These PPU buffers are labelled by
  -- video frame, not claimed to belong to this frame's post-NMI CPU request.
  if relative==12 or relative==28 or relative==36 or relative==44 then dump("hadouken-"..relative) end
 end
 csv:close()
 assert(observed,"The native Hadouken command did not enter action42")
 assert(savestate.load(ROOT.."/opened.State",true))
'''


def main():
    spec = importlib.util.spec_from_file_location("hadouken_capture_host", Path(__file__).with_name("capture_pause_menu.py"))
    host = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(host)
    host.armor_dash_probe = probe
    if "--probe-armor-dash" not in sys.argv:
        sys.argv.append("--probe-armor-dash")
    host.main()
    root = Path(sys.argv[sys.argv.index("--output") + 1])
    path = root / "manifest.json"
    data = json.loads(path.read_text(encoding="utf-8"))
    data.update(controlledHadouken=True, scope="Natural X1 stage initialization plus inventory/HP-only Hadouken admission. Consecutive input/CPU trace, screenshots and only PPU domains exposed by the selected core; no claim of XSharp gameplay parity.")
    path.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()
