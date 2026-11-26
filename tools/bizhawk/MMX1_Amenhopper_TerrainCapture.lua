-- Passive terrain-service observer around the documented native forest approach.
-- Arguments: output, native stageReadyState, ProjectileCapture copy, ControlCapture copy.
-- This script writes no emulator registers or memory. The supplied control
-- script's documented player invulnerability counter remains the only setup.
local out,state,projectileCapture,controlCapture=...
assert(gameinfo.getromhash():upper()=="449A00631208FBCC8D58209E66D0D488674B7FB1")
local function r(a)return memory.read_u8(a,"WRAM")end
local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local function file(name,header)local f=assert(io.open(out.."/"..name..".csv","w"))f:write(header.."\n")return f end
local input=file("service-inputs","query,frame,slot,x,y,previousX,previousY,vx,upward,flags,airborne,descriptor,bank,scroll,playerContext,contact,bottom,leftRight")
local result=file("service-results","query,frame,slot,x,y,contact,below,airborne")
local tiles=file("service-tiles","query,phase,ordinal,x,y,code")
local descriptors=file("service-descriptors","address,b0,b1,b2,b3,b4,b5,b6,b7,b8,b9")
local resources=file("effect-resources","frame,tileBase,flags,paletteWord0,paletteWord1,paletteWord2,paletteWord3")
local parent=nil local active=nil local phase=0 local queries=0 local ordinal=0 local seen={}
event.on_bus_exec(function()if not parent then parent=emu.getregister("D")end end,0x82AAD0,"Amenhopper terrain owner","System Bus")
for _,site in ipairs({0x82AB6C,0x82AC8C,0x82ACD7,0x82ADA3})do
 event.on_bus_exec(function()
  local d=emu.getregister("D")if d~=parent then return end
  assert(not active,"Nested parent terrain call")active=d queries=queries+1 phase=0 ordinal=0
  local descriptor=w(d+0x20)local bank=emu.getregister("B")local address=(bank<<16)|descriptor
  input:write(table.concat({queries,emu.framecount()+1,d,t(d+4),t(d+7),w(d+0x22),w(d+0x24),w(d+0x1A),w(d+0x1C),r(d+0x11),r(d+0x2F),descriptor,bank,r(0x1F2D),r(0x1F1C),r(d+0x2B),r(d+0x2E),r(d+0x2D)},",").."\n")input:flush()
  if not seen[address]then
   local row={address}for i=0,9 do row[#row+1]=memory.read_u8(address+i,"System Bus")end
   descriptors:write(table.concat(row,",").."\n")descriptors:flush()seen[address]=true
  end
 end,site,"Amenhopper terrain service input "..site,"System Bus")
end
for _,entry in ipairs({{0x849315,1},{0x849473,2},{0x8495C4,3}})do
 local site,kind=entry[1],entry[2]
 event.on_bus_exec(function()if active then phase=kind end end,site,"Amenhopper terrain phase "..kind,"System Bus")
end
event.on_bus_exec(function()
 if not active then return end ordinal=ordinal+1
 tiles:write(table.concat({queries,phase,ordinal,w(0),w(2),emu.getregister("A")&255},",").."\n")tiles:flush()
end,0x84910D,"Amenhopper native terrain code","System Bus")
for _,site in ipairs({0x82AB70,0x82AC90,0x82ACDB,0x82ADA7})do
 event.on_bus_exec(function()
  local d=emu.getregister("D")if d~=parent then return end assert(active==d)
  result:write(table.concat({queries,emu.framecount()+1,d,t(d+4),t(d+7),r(d+0x2B),r(d+0x2E),r(d+0x2F)},",").."\n")result:flush()active=nil
 end,site,"Amenhopper terrain service result "..site,"System Bus")
end
event.on_bus_exec(function()
 local d=emu.getregister("D")if r(d+10)~=12 or r(d+11)~=1 then return end
 -- Global OBJ palette2 starts at CGRAM byte140. Record the loaded palette,
 -- rather than guessing it from a different game's default palette layout.
 local row={emu.framecount()+1,r(0x18218),r(d+0x11)}
 for i=0,3 do row[#row+1]=memory.read_u16_le(0x140+i*2,"CGRAM")end
 resources:write(table.concat(row,",").."\n")resources:flush()
end,0x81F139,"Amenhopper water resource setup","System Bus")
assert(loadfile(projectileCapture))(out,state,controlCapture)
for _,f in ipairs({input,result,tiles,descriptors,resources})do f:close()end
