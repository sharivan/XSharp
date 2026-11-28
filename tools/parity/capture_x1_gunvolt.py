"""Native X1 Gun Volt/upgraded-buster experiments using a reusable charged state.

Pass capture_pause_menu.py options. First run: --x1-stage 6
--x1-stage-armor 2 --wait-frames 0. Later runs can use --state gunvolt-ready.State
only from the same core. New X1 runs use Snes9x; the historical BSNES capture
remains offline evidence and its states must not be loaded in Snes9x.
Only player invulnerability C13 is held; no enemy, collision, palette, position,
camera, shot or RNG state is forced. All approach, jumping and firing use input.
"""
import importlib.util
from pathlib import Path
import sys


def probe(game):
    if game!="X1":raise ValueError("Gun Volt probe requires pinned X1")
    return r'''
 local P=0xBA8
 local function r(a)return memory.read_u8(a,"WRAM")end
 local function w(a)return memory.read_u16_le(a,"WRAM")end
 local function t(a)return memory.read_u24_le(a,"WRAM")end
 local function advance(label,pad)
  memory.write_u8(0xC13,255,"WRAM") -- Player safety only, not an enemy/collision shortcut.
  step(label,pad)
 end
 local function findGun()
  for slot=0xE68,0x1227,64 do
   if r(slot)~=0 and r(slot+10)==0x29 and (r(slot+0x27)&127)>0 then return slot end
  end
 end
 assert(savestate.load(ROOT.."/before.State",true))
 assert((r(0x1F99)&2)~=0,"Equip arms before native stage/graphics initialization")
 local preparation=assert(io.open(ROOT.."/gunvolt-preparation.csv","w"))
 preparation:write("step,player_x,player_y,gun_slot,gun_x,gun_y,countdown,phase,palette\n")
 local target=findGun()
 for tick=0,900 do
  target=findGun()
  local distance=target and (w(target+5)-w(P+5)) or 9999
  if target and distance>0 and distance<=220 and r(P+0x57)==0 and r(P+0x58)==4 and r(P+2)==0 then break end
  local moving=not target or distance>200
  advance("gunvolt-charge-approach",{Y=true,Right=moving,B=moving and (r(P+0x5E)&1)~=0 and tick%40<20})
  preparation:write(table.concat({tick,t(P+4),t(P+7),target or 0,target and t(target+4)or 0,target and t(target+7)or 0,r(P+0x57),r(P+0x58),r(P+0x5B)},",").."\n")
  if tick==900 then error("Could not prepare a charged grounded Gun Volt encounter; inspect natural route/headroom")end
 end
 preparation:close()
 target=assert(findGun(),"Gun Volt disappeared during preparation")
 savestate.save(ROOT.."/gunvolt-ready.State",true)
 client.screenshot(ROOT.."/gunvolt-ready.png")
 local events=assert(io.open(ROOT.."/gunvolt-hits.csv","w"))
 events:write("case,step,frame,pc,target,weapon,id,variant,hp,receiver,weapon_flags,weapon_state,weapon_substate\n")
 local name="";local tick=-1;local tracing=false
 for _,site in ipairs({0x849E10,0x849E69,0x849E75,0x849E94})do
  for _,address in ipairs({site,bit.bxor(site,0x800000)})do
   event.on_bus_exec(function()
    local dp=emu.getregister("D")
    if not tracing or dp~=target or r(target+10)~=0x29 then return end
    local shot=emu.getregister("X")
    events:write(table.concat({name,tick,emu.framecount()+1,address,target,shot,r(shot+10),r(shot+11),r(target+0x27)&127,r(target+0x28),r(shot+0x30),r(shot+2),r(shot+3)},",").."\n")
   end,address,"Gun Volt native weapon damage "..address,"System Bus")
  end
 end
 local frames=assert(io.open(ROOT.."/gunvolt-frames.csv","w"))
 frames:write("case,step,frame,lag,pad,player_x,player_y,player_state,charged,gun_x,gun_y,gun_hp,gun_state,receiver\n")
 local weapons=assert(io.open(ROOT.."/gunvolt-weapons.csv","w"))
 weapons:write("case,step,frame,slot,id,variant,routine,state,substate,x,y,vx,vy,damage_flags,collider,animation_flags,remaining,image,sheet\n")
 local poses=assert(io.open(ROOT.."/muzzle-poses.csv","w"))
 poses:write("name,cpu_frame,ppu_frame,sheet,image,attributes,tile_offset,x,y,camera_x,camera_y\n")
 local seen={};local previous=nil
 for _,case in ipairs({{"far",160,0},{"near",64,0},{"point-blank",24,0},{"air-low",64,4},{"air-high",64,12}})do
  assert(savestate.load(ROOT.."/gunvolt-ready.State",true));name=case[1];target=assert(findGun())
  for i=1,240 do
   if w(target+5)-w(P+5)<=case[2]then break end
   advance("gunvolt-case-approach",{Y=true,Right=true})
   if i==240 then error("Natural approach blocked for "..name)end
  end
  for i=1,8 do advance("gunvolt-case-settle",{Y=true})end
  for i=1,case[3]do advance("gunvolt-case-jump",{Y=true,B=true})end
  savestate.save(ROOT.."/gunvolt-"..name.."-charged.State",true)
  tracing=true;previous=nil
  for i=0,180 do
   tick=i
   local shot=i==8 or i==20 or i==32 or i==60 or i==90 or i==120 or i==150
   local pad={Y=shot,B=case[3]>0 and i<16}
   advance("gunvolt-"..name,pad)
   if previous and not seen[previous.name]then
    local p=previous;seen[p.name]=true
    for _,domain in ipairs({"VRAM","CGRAM","OAM"})do
     local f=assert(io.open(ROOT.."/"..p.name.."-"..domain..".bin","wb"))
     for offset=0,memory.getmemorydomainsize(domain)-1,1024 do
      local chars={};for at=offset,math.min(offset+1023,memory.getmemorydomainsize(domain)-1)do chars[#chars+1]=string.char(memory.read_u8(at,domain))end
      f:write(table.concat(chars))
     end
     f:close()
    end
    poses:write(table.concat({p.name,p.frame,emu.framecount(),p.sheet,p.image,p.attributes,p.tile,p.x,p.y,p.cx,p.cy},",").."\n")
   end
   previous=nil
   frames:write(table.concat({name,i,emu.framecount(),emu.islagged()and 1 or 0,(shot and 1 or 0)+(pad.B and 2 or 0),
    t(P+4),t(P+7),r(P+2),r(P+0x7D),t(target+4),t(target+7),r(target+10)==0x29 and(r(target+0x27)&127)or 0,r(target+2),r(target+0x28)},",").."\n")
   for slot=0x1228,0x1427,64 do
    if r(slot)~=0 then
     weapons:write(table.concat({name,i,emu.framecount(),slot,r(slot+10),r(slot+11),r(slot+1),r(slot+2),r(slot+3),t(slot+4),t(slot+7),memory.read_s16_le(slot+26,"WRAM"),memory.read_s16_le(slot+28,"WRAM"),r(slot+0x30),w(slot+0x20),r(slot+15),r(slot+19),r(slot+23),r(slot+22)},",").."\n")
     if r(slot+10)==29 and(r(slot+14)&1)~=0 then
      local image=r(slot+23)&127;local attrs=r(slot+17)
      previous={name=string.format("X1-muzzle-%02X-%02X",image,attrs&0xC0),frame=emu.framecount(),sheet=r(slot+22),image=image,
       attributes=attrs,tile=r(slot+24),x=t(slot+4),y=t(slot+7),cx=w(0x1E4D),cy=w(0x1E50)}
     end
    end
   end
   if i==0 or i==12 or i==28 then client.screenshot(ROOT.."/gunvolt-"..name.."-"..i..".png")end
  end
  tracing=false;events:flush();frames:flush();weapons:flush()
 end
 events:close();frames:close();weapons:close();poses:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''


def main():
    spec=importlib.util.spec_from_file_location("gunvolt_host",Path(__file__).with_name("capture_pause_menu.py"))
    host=importlib.util.module_from_spec(spec);spec.loader.exec_module(host);host.armor_dash_probe=probe
    if "--probe-armor-dash"not in sys.argv:sys.argv.append("--probe-armor-dash")
    host.main()


if __name__=="__main__":main()
