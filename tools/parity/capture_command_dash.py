"""Capture X1/X2/X3 double-tap parsing in a muted, background BizHawk.

Accepts the capture_pause_menu.py arguments; --probe-armor-dash is inserted by
this host and replaced with this experiment. Supply a normally initialized
--state. Only inventory is written: no position, camera, palette or state hacks.
"""
import importlib.util
import json
from pathlib import Path
import sys


def command_dash_probe(game):
    base = 0xBA8 if game == "X1" else 0x9D8
    armor = {"X1": 0x1F99, "X2": 0x1FD0, "X3": 0x1FD1}[game]
    accepted_sites = {"X1": [0x819754, 0x819761],
                      "X2": [0x08BB22, 0x08BB2E, 0x08BB3D],
                      "X3": [0x04A909, 0x04A91B, 0x04A92A]}[game]
    return r'''
 local file=assert(io.open(ROOT.."/command-dash.csv","w"))
 file:write("case,step,frame,lag,held,fresh,state,substate,parser,direction,remaining,accepted,latch,x,y,vx,vy,wall_buffer\n")
 local accepted=false
 for _,site in ipairs(SITES) do
  local function hit() accepted=true end
  event.on_bus_exec(hit,site,"Command dash request "..site,"System Bus")
  event.on_bus_exec(hit,bit.bxor(site,0x800000),"Command dash mirror "..site,"System Bus")
 end
 local cases={}
 for gap=2,14 do cases[#cases+1]={"right-"..gap,"Right",gap,8,false} end
 cases[#cases+1]={"left","Left",4,8,false}
 cases[#cases+1]={"release","Right",4,8,false,18}
 cases[#cases+1]={"no-boots","Right",4,0,false}
 cases[#cases+1]={"opposite","Right",4,8,false,nil,true}
 cases[#cases+1]={"held","Right",4,8,false,nil,false,true}
 if GAME~="X1" then cases[#cases+1]={"air-right","Right",4,8,true} end
 if GAME=="X3" then
  cases[#cases+1]={"up-air","Up",4,8,true}
  cases[#cases+1]={"up-air-release","Up",4,8,true,22}
  cases[#cases+1]={"up-ground","Up",4,8,false}
  cases[#cases+1]={"up-no-boots","Up",4,0,true}
 end
 for _,case in ipairs(cases) do
  assert(savestate.load(ROOT.."/before.State",true))
  if GAME=="X3" then
   for i=1,32 do step("command-headroom",{Right=true}) end
   for i=1,12 do step("command-settle") end
  else for i=1,12 do step("command-settle") end end
  memory.write_u8(ARMOR,case[4],"WRAM")
  if GAME=="X3" then memory.write_u8(0x1FD7,0,"WRAM") end
  for tick=0,53 do
   local first=case[5] and 14 or 10
   local pad={B=case[5] and tick>=7 and tick<42}
   pad[case[2]]=tick==first or tick>=first+case[3] and tick<(case[6]or 48) or case[8] and tick>=first
   if case[7] and tick==first+2 then pad.Left=true end
   accepted=false
   step("command-dash",pad)
   local function u(offset) return memory.read_u8(PLAYER+offset,"WRAM") end
   file:write(table.concat({case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,
    memory.read_u16_le(PLAYER+0x36,"WRAM"),memory.read_u16_le(PLAYER+0x3A,"WRAM"),
    u(2),u(3),u(0x54),u(0x53),u(0x51),accepted and 1 or 0,u(0x7E),
    memory.read_u24_le(PLAYER+4,"WRAM"),memory.read_u24_le(PLAYER+7,"WRAM"),
    memory.read_s16_le(PLAYER+26,"WRAM"),memory.read_s16_le(PLAYER+28,"WRAM"),u(0x56)},",").."\n")
  end
  file:flush()
 end
 file:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("SITES", "{" + ",".join(map(str, accepted_sites)) + "}").replace("GAME", '"' + game + '"').replace("PLAYER", str(base)).replace("ARMOR", str(armor))


def main():
    spec = importlib.util.spec_from_file_location("command_capture_host", Path(__file__).with_name("capture_pause_menu.py"))
    host = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(host)
    host.armor_dash_probe = command_dash_probe
    if "--probe-armor-dash" not in sys.argv:
        sys.argv.append("--probe-armor-dash")
    host.main()
    output=Path(sys.argv[sys.argv.index("--output")+1]).resolve()
    manifest=json.loads((output/"manifest.json").read_text(encoding="utf-8"))
    manifest.update(controlledCommandDash=True,scope="Native command dash parser/admission experiment; inventory-only setup, initialized stage state, no coordinate/camera/palette writes. Not full-stage parity.")
    (output/"manifest.json").write_text(json.dumps(manifest,indent=2)+"\n",encoding="utf-8")


if __name__ == "__main__":
    main()
