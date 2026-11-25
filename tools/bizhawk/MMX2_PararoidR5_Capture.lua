-- X2 USA. Stage Select, checkpoint 3 and a normal-input approach to R-5/Garakuta.
local out,stageSelectState=...
assert(type(out)=="string" and type(stageSelectState)=="string", "Supply output directory and Stage Select state")
local folder=assert(debug.getinfo(1,"S").source:sub(2):match("^(.*[/\\])"))
local route=assert(loadfile(folder.."MMX2_StageRoute.lua"))()
client.SetSoundOn(false) client.unpause()
local r=function(a) return memory.read_u8(a,"WRAM") end
local r16=function(a) return memory.read_u16_le(a,"WRAM") end
local r24=function(a) return memory.read_u24_le(a,"WRAM") end
local f=assert(io.open(out.."/actors.csv","w"))
f:write("frame,slot,id,subtype,mode,state,step,x,y,vx,vy,gravity,hp,anim,timer,pose,flags,facing,contact,playerX,playerY,camX,camY,tick,f32,f33,f34,f35,f36,f37,f38,f39,f3a,f3b,f3c,f3d,f3e,f3f,seed,playerPose,held,pressed,playerState,playerFlags,rawHigh,playerHp\n")
local cues=assert(io.open(out.."/cues.csv","w")) cues:write("frame,slot,id,command\n")
event.on_bus_exec(function() local s=emu.getregister("D") if s>=0xD18 and s<=0x1098 then cues:write(table.concat({emu.framecount()+1,s,r(s+10),emu.getregister("A")&255},",").."\n") end end,0x00851E,"Common enemy cues","System Bus")
local rng=assert(io.open(out.."/rng.csv","w")) rng:write("frame,slot,site,value\n")
for _,site in ipairs({0x01B5BD,0x01B8C2}) do
 event.on_bus_exec(function() local slot=emu.getregister("D") if r(slot+10)==11 then rng:write(table.concat({emu.framecount()+1,slot,site,emu.getregister("A")},",").."\n") end end,site,"R5 random site "..site,"System Bus")
end
local context=assert(io.open(out.."/context.csv","w")) context:write("frame,slot,site,pose,rawHigh,actionEdges,status,px,py,playerState,playerFlags,playerHp\n")
for _,site in ipairs({0x01B449,0x01B63F,0x01B6BF,0x01B8BA}) do
 event.on_bus_exec(function() local slot=emu.getregister("D") if r(slot+10)==11 then context:write(table.concat({emu.framecount()+1,slot,site,emu.getregister("A")&255,r(0xA11),r16(0xA78),emu.getregister("P"),r16(0x9DD),r16(0x9E0),r16(0x9D9),r(0x9E9),r(0x9FF)},",").."\n") end end,site,"R5 context "..site,"System Bus")
end
route.selectStage(stageSelectState,1,{"Up"})
route.reloadCheckpoint(1,3)
client.screenshot(out.."/entry.png")
for i=1,1400 do
 for s=0xD18,0x1098,64 do
  if r(s)>0 then
   local a={emu.framecount(),s,r(s+10),r(s+11),r(s+1),r(s+2),r(s+3),r24(s+4),r24(s+7),r16(s+0x1A),r16(s+0x1C),r(s+0x1E),r(s+0x27),r16(s+0x14),r(s+0x13),r(s+0x17),r(s+0xF),r(s+0x11),r(s+0x2B),r16(0x9DD),r16(0x9E0),r16(0x1E5D),r16(0x1E60),r(0x9CC)}
   for o=0x32,0x3F do a[#a+1]=r(s+o) end a[#a+1]=r16(0x9D6) a[#a+1]=memory.read_u8(0x2F0000+r16(0x9EC)+2,"System Bus") a[#a+1]=r16(0xA78) a[#a+1]=r16(0xA7A) a[#a+1]=r16(0x9D9) a[#a+1]=r(0x9E9) a[#a+1]=r(0xA11) a[#a+1]=r(0x9FF)
   f:write(table.concat(a,",").."\n")
  end
 end
 if i%120==0 then f:flush() cues:flush() rng:flush() context:flush() end
 route.step({Left=r16(0x9DD)>3440,B=i%100<15})
end
f:close() rng:close() context:close() cues:close() client.screenshot(out.."/final.png") client.exit()
