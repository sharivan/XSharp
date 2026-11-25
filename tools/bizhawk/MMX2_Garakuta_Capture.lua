-- X2 USA: native Stage Select/checkpoint route and normal-input Garakuta combat capture.
local out,stageSelectState=...
assert(type(out)=="string" and type(stageSelectState)=="string", "Supply output directory and Stage Select state")
local folder=assert(debug.getinfo(1,"S").source:sub(2):match("^(.*[/\\])"))
local route=assert(loadfile(folder.."MMX2_StageRoute.lua"))()
client.SetSoundOn(false) client.unpause()
local r=function(a) return memory.read_u8(a,"WRAM") end
local r16=function(a) return memory.read_u16_le(a,"WRAM") end
local r24=function(a) return memory.read_u24_le(a,"WRAM") end
local f=assert(io.open(out.."/actors.csv","w"))
f:write("frame,pool,slot,id,subtype,mode,state,step,x,y,vx,vy,gravity,hp,anim,timer,pose,flags,facing,contact,tick,layer,wait,spawnIndex,hidden,owner,arrived,px,py,cx,cy,seed\n")
local rng=assert(io.open(out.."/rng.csv","w")) rng:write("frame,slot,value\n")
event.on_bus_exec(function() rng:write(table.concat({emu.framecount()+1,emu.getregister("D"),emu.getregister("A")},",").."\n") end,0x07E528,"Garakuta piece RNG","System Bus")
local cues=assert(io.open(out.."/cues.csv","w")) cues:write("frame,slot,id,command\n")
event.on_bus_exec(function() local s=emu.getregister("D") if s>=0xD18 and s<=0x14D8 and (r(s+10)==22 or r(s+10)==4) then cues:write(table.concat({emu.framecount()+1,s,r(s+10),emu.getregister("A")&255},",").."\n") end end,0x00851E,"Garakuta cues","System Bus")
route.selectStage(stageSelectState,1,{"Up"}) route.reloadCheckpoint(1,3)
client.screenshot(out.."/entry.png")
local world=assert(io.open(out.."/world.csv","w")) world:write("frame,px,py,cx,cy,hp,stage,checkpoint\n")
for i=1,1800 do
 world:write(table.concat({emu.framecount(),r16(0x9DD),r16(0x9E0),r16(0x1E5D),r16(0x1E60),r(0x9FF),r(0x1FAD),r(0x1FB4)},",").."\n")
 for _,pool in ipairs({{0xD18,0x1098,"enemy",22},{0x1318,0x14D8,"projectile",4}}) do
  for s=pool[1],pool[2],64 do if r(s)>0 and r(s+10)==pool[4] then
   f:write(table.concat({emu.framecount(),pool[3],s,r(s+10),r(s+11),r(s+1),r(s+2),r(s+3),r24(s+4),r24(s+7),r16(s+0x1A),r16(s+0x1C),r(s+0x1E),r(s+0x27),r16(s+0x14),r(s+0x13),r(s+0x17),r(s+0xF),r(s+0x11),r(s+0x2B),r(0x9CC),r(s+0x36),r(s+0x33),r(s+0x34),r(s+0x37),r16(s+0x37),r(s+0x39),r16(0x9DD),r16(0x9E0),r16(0x1E5D),r16(0x1E60),r16(0x9D6)},",").."\n")
  end end
 end
 if i%120==0 then f:flush() rng:flush() cues:flush() world:flush() end
 route.step({Left=r16(0x9DD)>3900,Y=i%70<50,B=r16(0x9DD)>3950 and i%100<15})
end
world:close() f:close() rng:close() cues:close() client.screenshot(out.."/final.png") client.exit()
