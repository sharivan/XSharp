-- Read-only child observer around MMX1_Amenhopper_Capture.lua(output,state).
-- Argument3 is an explicit snapshot of that control-capture script.
local out,state,controlCapture=...
assert(controlCapture and gameinfo.getromhash():upper()=="449A00631208FBCC8D58209E66D0D488674B7FB1")
local function r(a)return memory.read_u8(a,"WRAM")end local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local function file(name,header)local f=assert(io.open(out.."/"..name..".csv","w"))f:write(header.."\n")return f end
local header="life,frame,slot,mode,x,y,upward,gravity,remaining,anchor,hp,contact,airborne,anim,animRemaining,pose,flags,draw"
local input=file("projectile-inputs",header)
local output=file("projectiles",header)
local cleanup=file("projectile-cleanup",header)
local rng=file("projectile-random","life,frame,slot,value,seed")
local before=file("projectile-terrain-inputs","life,frame,slot,x,y,upward,gravity,airborne")
local after=file("projectile-terrain-results","life,frame,slot,x,y,contact,below,airborne")
local services=file("projectile-services","life,frame,slot,kind,value")
local sounds=file("projectile-cues","life,frame,slot,command")
local parent=nil local owners={}local active={}local count=0
local function row(f,d,life,frame)
 f:write(table.concat({life,frame,d,r(d+1),t(d+4),t(d+7),w(d+0x1C),r(d+0x1E),r(d+0x37),w(d+0x38),r(d+0x27),r(d+0x2B),r(d+0x2F),w(d+0x14),r(d+0x13),r(d+0x17)&127,r(d+0xF),r(d+0xE)},",").."\n")f:flush()
end
event.on_bus_exec(function()if not parent then parent=emu.getregister("D")end end,0x82AAD0,"Amenhopper child owner","System Bus")
event.on_bus_exec(function()
 if emu.getregister("D")==parent and(emu.getregister("P")&2)~=0 then owners[emu.getregister("X")]=true end
end,0x82ADF8,"Amenhopper child reservation","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D")if not owners[d]then return end
 if r(d+1)==0 then count=count+1 active[d]={life=count}end
 local current=assert(active[d],"Missing child initialization")current.frame=emu.framecount()+1
 row(input,d,current.life,current.frame)
end,0x828D97,"Amenhopper child input","System Bus")
event.onframeend(function()
 for d,current in pairs(active)do
  if current.frame==emu.framecount()and r(d)>0 and r(d+10)==12 then row(output,d,current.life,emu.framecount())end
 end
end,"Amenhopper child output")
event.on_bus_exec(function()
 local d=emu.getregister("D")local current=active[d]if not current then return end
 row(cleanup,d,current.life,emu.framecount()+1)active[d]=nil owners[d]=nil
end,0x8283A3,"Amenhopper child removal","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D")local current=active[d]if current then
  rng:write(table.concat({current.life,emu.framecount()+1,d,emu.getregister("A")&65535,w(0xBA6)},",").."\n")rng:flush()
 end
end,0x828DFE,"Amenhopper child RNG return","System Bus")
for _,site in ipairs({0x828E06,0x828E19,0x828E4A})do
 event.on_bus_exec(function()
  local d=emu.getregister("D")local current=active[d]if current then
   before:write(table.concat({current.life,emu.framecount()+1,d,t(d+4),t(d+7),w(d+0x1C),r(d+0x1E),r(d+0x2F)},",").."\n")before:flush()
  end
 end,site,"Amenhopper child terrain input "..site,"System Bus")
end
for _,site in ipairs({0x828E0A,0x828E1D,0x828E4E})do
 event.on_bus_exec(function()
  local d=emu.getregister("D")local current=active[d]if current then
   after:write(table.concat({current.life,emu.framecount()+1,d,t(d+4),t(d+7),r(d+0x2B),r(d+0x2E),r(d+0x2F)},",").."\n")after:flush()
  end
 end,site,"Amenhopper child terrain result "..site,"System Bus")
end
for _,entry in ipairs({{0x828DA8,1},{0x828DAE,2},{0x828DC0,3}})do
 local site,kind=entry[1],entry[2]
 event.on_bus_exec(function()
  local d=emu.getregister("D")local current=active[d]if not current then return end
  local value=kind==3 and r(d+0xE)or((emu.getregister("P")&2)==0 and 1 or 0)
  services:write(table.concat({current.life,emu.framecount()+1,d,kind,value},",").."\n")services:flush()
 end,site,"Amenhopper child receiver "..kind,"System Bus")
end
event.on_bus_exec(function()
 local d=emu.getregister("D")local current=active[d]if current then
  sounds:write(table.concat({current.life,emu.framecount()+1,d,emu.getregister("A")&255},",").."\n")sounds:flush()
 end
end,0x8088A2,"Amenhopper child sound","System Bus")
assert(loadfile(controlCapture))(out,state)
for _,f in ipairs({input,output,cleanup,rng,before,after,services,sounds})do f:close()end
