-- X2 USA: load Stage Select, select Morph Moth, and approach using normal input.
local out, stageSelectState = ...
assert(type(out)=="string" and type(stageSelectState)=="string", "Supply output directory and native Stage Select state")
local source=debug.getinfo(1,"S").source:sub(2)
local folder=assert(source:match("^(.*[/\\])"))
local route=assert(loadfile(folder.."MMX2_StageRoute.lua"))()
client.SetSoundOn(false) client.unpause()
local r=function(a) return memory.read_u8(a,"WRAM") end
local r16=function(a) return memory.read_u16_le(a,"WRAM") end
local r24=function(a) return memory.read_u24_le(a,"WRAM") end
local f=assert(io.open(out.."/actors.csv","w"))
f:write("frame,slot,id,subtype,mode,state,step,x,y,vx,vy,gravity,hp,anim,timer,pose,flags,facing,contact,playerX,playerY,camX,camY,tick,chain,hop,timer33,swayAnchor,seed\n")
local cues=assert(io.open(out.."/cues.csv","w")) cues:write("frame,slot,id,command\n")
event.on_bus_exec(function()
 local s=emu.getregister("D")
 if s>=0xD18 and s<=0x1098 and r(s+10)==0x11 then cues:write(table.concat({emu.framecount()+1,s,r(s+10),emu.getregister("A")&255},",").."\n") end
end,0x00851E,"Morph Moth enemy cues","System Bus")
route.selectStage(stageSelectState,1,{"Up"})
client.screenshot(out.."/entry.png")
local world=assert(io.open(out.."/world.csv","w"))
world:write("frame,stage,checkpoint,px,py,cx,cy,actors\n")
for i=1,1200 do
 local ids={}
 for a=0xD18,0x1098,64 do if r(a)>0 then ids[#ids+1]=string.format("%X:%02X",a,r(a+10)) end end
 world:write(table.concat({emu.framecount(),r(0x1FAD),r(0x1FB4),r16(0x9DD),r16(0x9E0),r16(0x1E5D),r16(0x1E60),table.concat(ids,":")},",").."\n")

 for s=0xD18,0x1098,64 do
  if r(s)>0 and r(s+10)==0x11 then
   f:write(table.concat({emu.framecount(),s,r(s+10),r(s+11),r(s+1),r(s+2),r(s+3),r24(s+4),r24(s+7),r16(s+0x1A),r16(s+0x1C),r(s+0x1E),r(s+0x27),r16(s+0x14),r(s+0x13),r(s+0x17),r(s+0xF),r(s+0x11),r(s+0x2B),r16(0x9DD),r16(0x9E0),r16(0x1E5D),r16(0x1E60),r(0x9CC),r16(s+0x36),r(s+0x35),r(s+0x33),r16(s+0x38),r16(0x9D6)},",").."\n")
  end
 end
 route.step({Right=r16(0x9DD)<480,B=i%90<20})
end
f:close() cues:close() world:close() client.screenshot(out.."/final.png") client.exit()
