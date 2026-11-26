-- Controlled terrain-return branches from naturally reached fall/up/down states.
-- Arguments: output, same-ROM first.State from the documented forest approach.
-- Supply exactly the first lookup of a selected phase (side/head/floor); keep
-- every subsequent lookup native. No entity, position, camera, palette or stage
-- fields are patched. Reusing initialized states preserves the normal loader.
local out,state=...
assert(gameinfo.getromhash():upper()=="449A00631208FBCC8D58209E66D0D488674B7FB1")assert(not movie.isloaded())
local function r(a)return memory.read_u8(a,"WRAM")end
local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local function file(name,header)local f=assert(io.open(out.."/"..name..".csv","w"))f:write(header.."\n")return f end
local inputs=file("inputs","trial,context,phase,code,frame,slot,x,y,previousX,previousY,upward,gravity,flags,airborne,below,side")
local outputs=file("results","trial,x,y,contact,below,side,airborne,gravity")
local probes=file("probes","trial,phase,ordinal,x,y,original,code")
local contexts=file("contexts","context,frame,x,y,mode,step,upward,airborne")
local actor=0xEA8 local trial=0 local context=0 local requested=0 local code=0 local phase=0 local active=false local forced=false local ordinal=0 local finished=false
local function valid()return r(actor)>0 and r(actor+10)==32 end
for _,site in ipairs({0x82AB6C,0x82AC8C,0x82ACD7,0x82ADA3})do
 event.on_bus_exec(function()
  if trial==0 or emu.getregister("D")~=actor then return end
  assert(not active)active=true phase=0 ordinal=0
  inputs:write(table.concat({trial,context,requested,code,emu.framecount()+1,actor,t(actor+4),t(actor+7),w(actor+0x22),w(actor+0x24),w(actor+0x1C),r(actor+0x1E),r(actor+0x11),r(actor+0x2F),r(actor+0x2E),r(actor+0x2D)},",").."\n")inputs:flush()
 end,site,"Amenhopper controlled terrain input "..site,"System Bus")
end
for _,entry in ipairs({{0x849315,1},{0x849473,2},{0x8495C4,3}})do
 local site,kind=entry[1],entry[2]
 event.on_bus_exec(function()if active then phase=kind end end,site,"Amenhopper controlled terrain phase "..kind,"System Bus")
end
event.on_bus_exec(function()
 if not active then return end ordinal=ordinal+1
 local original=emu.getregister("A")&255 local value=original
 if phase==requested and not forced then
  value=code forced=true emu.setregister("A",(emu.getregister("A")&0xFF00)|value)
 end
 probes:write(table.concat({trial,phase,ordinal,w(0),w(2),original,value},",").."\n")probes:flush()
end,0x84910D,"Amenhopper controlled terrain lookup","System Bus")
for _,site in ipairs({0x82AB70,0x82AC90,0x82ACDB,0x82ADA7})do
 event.on_bus_exec(function()
  if trial==0 or emu.getregister("D")~=actor then return end assert(active)
  outputs:write(table.concat({trial,t(actor+4),t(actor+7),r(actor+0x2B),r(actor+0x2E),r(actor+0x2D),r(actor+0x2F),r(actor+0x1E)},",").."\n")outputs:flush()active=false finished=true
 end,site,"Amenhopper controlled terrain result "..site,"System Bus")
end
client.SetSoundOn(false)client.speedmode(800)client.unpause()assert(savestate.load(state,true))
assert(r(0x1F7A)==2 and r(0xD1)==2 and r(0xD2)==4 and r(0xD3)==4 and valid())
local function save(name,id)
 assert(savestate.save(out.."/"..name..".State",true))
 contexts:write(table.concat({id,emu.framecount(),t(actor+4),t(actor+7),r(actor+1),r(actor+2),w(actor+0x1C),r(actor+0x2F)},",").."\n")contexts:flush()
end
save("fall",1)
for i=1,200 do
 if r(actor+1)==8 and r(actor+2)==4 and w(actor+0x1C)<32768 then save("up",2)break end
 joypad.set({},1)emu.frameadvance()assert(valid())assert(i<200,"Natural upward context not found")
end
for i=1,200 do
 if r(actor+1)==2 and r(actor+2)==2 and w(actor+0x1C)>=32768 then save("down",3)break end
 joypad.set({},1)emu.frameadvance()assert(valid())assert(i<200,"Natural downward context not found")
end
assert(savestate.load(out.."/up.State",true))
for i=1,64 do
 if r(actor+1)==8 and r(actor+2)==4 and w(actor+0x1C)>0 and w(actor+0x1C)<=64 then save("apex",4)break end
 joypad.set({},1)emu.frameadvance()assert(valid())assert(i<64,"Natural apex context not found")
end
for caseIndex,entry in ipairs({{"fall",1,3},{"up",2,1},{"up",2,2},{"down",3,1},{"down",3,3},{"apex",4,1},{"apex",4,3}})do
 for supplied=0,255 do
  trial=0 active=false assert(savestate.load(out.."/"..entry[1]..".State",true))
  context=entry[2]requested=entry[3]code=supplied forced=false finished=false
  trial=(caseIndex-1)*256+supplied+1
  joypad.set({},1)emu.frameadvance()
  assert(finished and forced and not active,"Missing controlled terrain phase")
 end
end
trial=0 for _,f in ipairs({inputs,outputs,probes,contexts})do f:close()end
