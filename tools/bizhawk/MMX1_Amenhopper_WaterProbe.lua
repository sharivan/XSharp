-- Controlled source-branch probe, NOT an unmodified stage/water reference.
-- Start from the native Stage Select/forest approach used by ControlCapture.
-- Supply terrain results, two side-probe codes and a clear projectile/player
-- receiver result. Each overridden value is logged beside its original value.
-- No stage, player position, camera, palette, resource or RNG fields are written.
-- Arguments: output, stageReadyState, ProjectileCapture copy, ControlCapture copy.
local out,state,projectileCapture,controlCapture=...
assert(gameinfo.getromhash():upper()=="449A00631208FBCC8D58209E66D0D488674B7FB1")
assert(not movie.isloaded())
local function r(a)return memory.read_u8(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local function w(a)return memory.read_u16_le(a,"WRAM")end
local function file(name,header)local f=assert(io.open(out.."/"..name..".csv","w"))f:write(header.."\n")return f end
local patches=file("controlled-terrain","frame,slot,kind,originalX,originalY,originalContact,originalBelow,x,y,contact,below,airborne")
local header="frame,slot,mode,subtype,x,y,offset,anim,remaining,pose,flags,draw,water"
local splashInput=file("splash-inputs",header)
local splashOutput=file("splashes",header)
local splashCleanup=file("splash-cleanup",header)
local sounds=file("splash-cues","frame,slot,command")
local points=file("point-terrain","frame,slot,x,y,original,value")
local receivers=file("controlled-services","frame,slot,kind,original,value")
local parent=nil local shots={}local splashes={}local queries={}
local runQueries=0 local pointCode=nil local entries=0
local function splashRow(f,d)
 f:write(table.concat({emu.framecount()+1,d,r(d+1),r(d+11),t(d+4),t(d+7),r(d+0x19),w(d+0x14),r(d+0x13),r(d+0x17)&127,r(d+15),r(d+14),r(0x1F2D)},",").."\n")f:flush()
end
event.on_bus_exec(function()if not parent then parent=emu.getregister("D")end end,0x82AAD0,"Water probe owner","System Bus")
for _,entry in ipairs({{0x82ABC9,1},{0x82ADF8,2}})do
 local site,kind=entry[1],entry[2]
 event.on_bus_exec(function()
  if emu.getregister("D")==parent and(emu.getregister("P")&2)~=0 then
   local d=emu.getregister("X")if kind==1 then splashes[d]=true else shots[d]={count=0}end
  end
 end,site,"Water probe allocation "..kind,"System Bus")
end
for _,site in ipairs({0x82AB6C,0x82AC8C,0x82ACD7,0x82ADA3,0x828E06,0x828E19,0x828E4A})do
 event.on_bus_exec(function()
  local d=emu.getregister("D")if d==parent or shots[d]then queries[d]={x=t(d+4),y=t(d+7),airborne=r(d+0x2F)}end
 end,site,"Water probe query "..site,"System Bus")
end
for _,site in ipairs({0x82AB70,0x82AC90,0x82ACDB,0x82ADA7,0x828E0A,0x828E1D,0x828E4E})do
 event.on_bus_exec(function()
  local d=emu.getregister("D")local query=queries[d]if not query then return end
  local kind=d==parent and 1 or 2
  local below=13
  local contact=0
  if kind==1 and site==0x82AB70 then entries=entries+1 below=entries%2==0 and 14 or 13 end
  if kind==1 and(site==0x82AC90 or site==0x82ACDB)then
   runQueries=runQueries+1
   if runQueries==20 or runQueries==60 then
    contact=site==0x82AC90 and 2 or 1 pointCode=runQueries==20 and 0x34 or 0x33
   end
  end
  if kind==2 then shots[d].count=shots[d].count+1 below=shots[d].count>=4 and 13 or 0 end
  patches:write(table.concat({emu.framecount()+1,d,kind,t(d+4),t(d+7),r(d+0x2B),r(d+0x2E),query.x,query.y,contact,below,query.airborne},",").."\n")patches:flush()
  memory.write_u24_le(d+4,query.x,"WRAM")memory.write_u24_le(d+7,query.y,"WRAM")
  memory.write_u8(d+0x2B,contact,"WRAM")memory.write_u8(d+0x2E,below,"WRAM")memory.write_u8(d+0x2F,query.airborne,"WRAM")
  queries[d]=nil
 end,site,"Water probe supplied terrain "..site,"System Bus")
end
for _,site in ipairs({0x82ACA2,0x82ACED})do
 event.on_bus_exec(function()
  if emu.getregister("D")~=parent then return end assert(pointCode)
  local original=emu.getregister("A")&255
  local dx=r(parent+0x29)local dy=r(parent+0x2A)if dx>=128 then dx=dx-256 end if dy>=128 then dy=dy-256 end
  points:write(table.concat({emu.framecount()+1,parent,w(parent+5)+dx,w(parent+8)+dy,original,pointCode},",").."\n")points:flush()
  emu.setregister("A",(emu.getregister("A")&0xFF00)|pointCode)pointCode=nil
 end,site,"Amenhopper supplied side probe "..site,"System Bus")
end
event.on_bus_exec(function()
 local d=emu.getregister("D")if not shots[d]then return end
 local original=(emu.getregister("P")&2)==0 and 1 or 0
 receivers:write(table.concat({emu.framecount()+1,d,1,original,0},",").."\n")receivers:flush()
 emu.setregister("P",emu.getregister("P")|2)
end,0x828DA8,"Amenhopper supplied clear player receiver","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D")if splashes[d]then splashRow(splashInput,d)end
end,0x81F11D,"Amenhopper splash entry","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D")if splashes[d]then splashRow(splashOutput,d)end
end,0x81F199,"Amenhopper splash return","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D")if splashes[d]then splashRow(splashCleanup,d)splashes[d]=nil end
end,0x828398,"Amenhopper splash removal","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D")if splashes[d]then sounds:write(table.concat({emu.framecount()+1,d,emu.getregister("A")&255},",").."\n")sounds:flush()end
end,0x8088A2,"Amenhopper splash sound observer","System Bus")
assert(loadfile(projectileCapture))(out,state,controlCapture)
for _,f in ipairs({patches,splashInput,splashOutput,splashCleanup,sounds,points,receivers})do f:close()end
