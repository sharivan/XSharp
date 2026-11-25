-- X2 USA: one ground-level buster hit leaves the first Morph Moth Reploid's head.
-- Only normal controller inputs are used after the initialized native Stage Select.
local out, stageSelectState = ...
assert(type(out)=="string" and type(stageSelectState)=="string", "Supply output directory and native Stage Select state")
local source=debug.getinfo(1,"S").source:sub(2)
local folder=assert(source:match("^(.*[/\\])"))
local route=assert(loadfile(folder.."MMX2_StageRoute.lua"))()
local r=function(a)return memory.read_u8(a,"WRAM")end
local w=function(a)return memory.read_u16_le(a,"WRAM")end
local t=function(a)return memory.read_u24_le(a,"WRAM")end
client.SetSoundOn(false) client.unpause()
local f=assert(io.open(out.."/actors.csv","w"))
f:write("frame,slot,id,mode,state,step,x,y,vx,vy,hp,anim,timer,pose,flags,facing,px,py,tick,chain,f35,f33\n")
local hits=assert(io.open(out.."/zones.csv","w"))hits:write("frame,slot,state,step,selector,descriptor,result,px,py\n")
local cues=assert(io.open(out.."/cues.csv","w"))cues:write("frame,slot,id,command\n")
event.on_bus_exec(function()local d=emu.getregister("D")if d>=0xD18 and d<=0x14D8 and (r(d+10)==0x11 or r(d+10)==3)then cues:write(table.concat({emu.framecount()+1,d,r(d+10),emu.getregister("A")&255},",").."\n")end end,0x00851E,"Head cues","System Bus")
local sel={}
event.on_bus_exec(function()local d=emu.getregister("D")sel[d]=emu.getregister("A")&255 end,0x01C298,"Hanged zone entry","System Bus")
event.on_bus_exec(function()local d=emu.getregister("D")local v=emu.getregister("A")&255 if v~=0 then hits:write(table.concat({emu.framecount()+1,d,r(d+2),r(d+3),sel[d] or -1,w(d+0x20),v,w(0x9DD),w(0x9E0)},",").."\n") end end,0x01C2A9,"Hanged zone result","System Bus")
route.selectStage(stageSelectState,1,{"Up"})
local world=assert(io.open(out.."/world.csv","w"))
world:write("frame,x,y\n")
for i=1,900 do
 world:write(table.concat({emu.framecount(),w(0x9DD),w(0x9E0)},",").."\n")
 for _,pool in ipairs({{0xD18,0x1098},{0x1318,0x14D8}})do for d=pool[1],pool[2],64 do local id=r(d+10)if r(d)>0 and (id==0x11 or pool[1]==0x1318 and id==3)then
 f:write(table.concat({emu.framecount(),d,id,r(d+1),r(d+2),r(d+3),t(d+4),t(d+7),w(d+0x1A),w(d+0x1C),r(d+0x27),w(d+0x14),r(d+0x13),r(d+0x17),r(d+0xF),r(d+0x11),w(0x9DD),w(0x9E0),r(0x9CC),w(d+0x36),r(d+0x35),r(d+0x33)},",").."\n") end end end
 if i==370 or i==410 or i==470 then client.screenshot(out.."/frame"..i..".png")end
 if i%60==0 then f:flush()hits:flush()end
 local x=w(0x9DD)
 route.step({Right=x<(i>340 and 340 or 324),Left=x>(i>340 and 343 or 327),Y=i==301,B=x<320 and i%80<12})
end
f:close()hits:close()world:close()cues:close()client.screenshot(out.."/final.png")client.exit()
