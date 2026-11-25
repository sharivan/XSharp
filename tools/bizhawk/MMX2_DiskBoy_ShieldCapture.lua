-- X2 USA: normal Stage Select and input-only charged-shot shield-break capture.
local out,stageSelectState=...
assert(type(out)=="string" and type(stageSelectState)=="string", "Supply output directory and native Stage Select state")
local source=debug.getinfo(1,"S").source:sub(2)
local folder=assert(source:match("^(.*[/\\])"))
local route=assert(loadfile(folder.."MMX2_StageRoute.lua"))()
local r=function(a)return memory.read_u8(a,"WRAM")end
local w=function(a)return memory.read_u16_le(a,"WRAM")end
local t=function(a)return memory.read_u24_le(a,"WRAM")end
client.SetSoundOn(false) client.unpause()
local f=assert(io.open(out.."/actors.csv","w"))
f:write("frame,pool,slot,id,mode,state,step,x,y,vx,vy,gravity,hp,anim,timer,pose,flags,facing,contact,f28,f33,f34,f35,f36,f37,f38,tick,px,py,p1f1e,pa07,cx,cy,seed\n")
local rng=assert(io.open(out.."/rng.csv","w")) rng:write("frame,slot,site,value\n")
for _,site in ipairs({0x058D07,0x058D1D,0x058D33})do event.on_bus_exec(function()rng:write(table.concat({emu.framecount()+1,emu.getregister("D"),site,emu.getregister("A")},",").."\n")end,site,"Disk Boy RNG "..site,"System Bus")end
local cues=assert(io.open(out.."/cues.csv","w"))cues:write("frame,slot,id,command\n")
event.on_bus_exec(function()local d=emu.getregister("D")if d>=0xD18 and d<=0x14D8 and (r(d+10)==0x49 or r(d+10)==0x4A or r(d+10)==0x20)then cues:write(table.concat({emu.framecount()+1,d,r(d+10),emu.getregister("A")&255},",").."\n")end end,0x00851E,"Disk Boy cues","System Bus")
local shots=assert(io.open(out.."/player-shots.csv","w"))shots:write("frame,slot,id,charge\n")
event.on_bus_exec(function()if emu.getregister("D")==0x9D8 then shots:write(table.concat({emu.framecount()+1,emu.getregister("D"),emu.getregister("A")&255,r(0xA31)},",").."\n")end end,0x008549,"Player cues","System Bus")
route.selectStage(stageSelectState,1,{"Up"})
client.screenshot(out.."/entry.png")
local world=assert(io.open(out.."/world.csv","w"))world:write("frame,x,y,hp,stage,checkpoint,cx,cy\n")
local charging=0
local fired=0
for i=1,1200 do
 world:write(table.concat({emu.framecount(),w(0x9DD),w(0x9E0),r(0x9FF),r(0x1FAD),r(0x1FB4),w(0x1E5D),w(0x1E60)},",").."\n")
 for _,pool in ipairs({{0xD18,0x1098,"enemy"},{0x1318,0x14D8,"projectile"}})do
  for d=pool[1],pool[2],64 do local id=r(d+10)if r(d)>0 and (id==0x49 or id==0x4A or pool[3]=="projectile" and id==0x20)then
   f:write(table.concat({emu.framecount(),pool[3],d,id,r(d+1),r(d+2),r(d+3),t(d+4),t(d+7),w(d+0x1A),w(d+0x1C),r(d+0x1E),r(d+0x27),w(d+0x14),r(d+0x13),r(d+0x17),r(d+0xF),r(d+0x11),r(d+0x2B),r(d+0x28),r(d+0x33),r(d+0x34),r(d+0x35),r(d+0x36),w(d+0x37),r(d+0x38),r(0x9CC),w(0x9DD),w(0x9E0),r(0x1F1E),r(0xA07),w(0x1E5D),w(0x1E60),w(0x9D6)},",").."\n")
  end end
 end
 if i%120==0 then f:flush()rng:flush()cues:flush()end
 local target=674
 local x=w(0x9DD)
 local shieldBroken=false
 local held=false
 for d=0xD18,0x1098,64 do if r(d)>0 and r(d+10)==0x49 then shieldBroken=r(d+0x36)~=1 held=r(d+0x37)~=0 end end
 local shoot=false
 if x>=668 and not shieldBroken and fired<1 then
  charging=charging+1
  if charging<=90 or not held then shoot=true else charging=0 fired=fired+1 end
 end
 if i==800 or i==1100 or i==1500 then client.screenshot(out.."/frame"..i..".png")end
 route.step({Right=x<target,Left=false,Y=shoot,B=x<668 and i%80<14})
end
world:close()f:close()rng:close()cues:close()shots:close()client.screenshot(out.."/final.png")client.exit()
