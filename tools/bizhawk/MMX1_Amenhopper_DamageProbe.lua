-- Controlled CONTACT-service probe using real normal buster shots/receivers.
-- Arguments: output, same-ROM native forest first.State. Positions/stage,
-- palettes/resources, enemy HP, damage tables, RNG and drop rows are untouched.
-- Hold/restore only player C13 invulnerability; supply carry on the target's
-- first eligible normal-buster overlap test. Body gets two actual shots; child
-- gets one. This proves receiver/drop/audio order, not natural shot collision.
local out,state=...
assert(gameinfo.getromhash():upper()=="449A00631208FBCC8D58209E66D0D488674B7FB1")assert(not movie.isloaded())
local function r(a)return memory.read_u8(a,"WRAM")end
local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local events=assert(io.open(out.."/events.csv","w"))
events:write("order,case,frame,kind,slot,value,hp,x,y,weapon,weaponId,seed,weaponMode,weaponCollider\n")
local case=0 local target=nil local hits=0 local ordinal=0 local done=false local weapon=0
local firstDropIteration=false
local function row(kind,value)
 ordinal=ordinal+1 local d=target or 0
 events:write(table.concat({ordinal,case,emu.framecount()+1,kind,d,value,r(d+0x27),t(d+4),t(d+7),weapon,weapon==0 and 255 or r(weapon+10),w(0xBA6),weapon==0 and 0 or r(weapon+1),weapon==0 and 0 or w(weapon+0x20)},",").."\n")events:flush()
end
event.on_bus_exec(function()
 if case==2 and not target and emu.getregister("D")==0xEA8 and(emu.getregister("P")&2)~=0 then
  target=emu.getregister("X")row("reserve",target)
 end
end,0x82ADF8,"Amenhopper damage target child","System Bus")
event.on_bus_exec(function()
 if not target or emu.getregister("D")~=target or hits>=(case==1 and 2 or 1)then return end
 local x=emu.getregister("X")
 if r(x)>0 and r(x+10)==0 and r(x+0x30)==0 and r(x+1)==2 and w(x+0x20)~=0 then
  weapon=x row("contactOriginalCarry",emu.getregister("P")&1)
  emu.setregister("P",emu.getregister("P")|1)hits=hits+1 row("contactSuppliedCarry",1)
 end
end,0x849B68,"Amenhopper supplied normal-buster overlap","System Bus")
for _,site in ipairs({0x82AADD,0x828DAE})do
 event.on_bus_exec(function()
  if target and emu.getregister("D")==target then
   local value=emu.getregister("A")&255 if value~=0 then row("receiver",value)end
  end
 end,site,"Amenhopper native weapon return "..site,"System Bus")
end
event.on_bus_exec(function()if target and emu.getregister("D")==target then row("dropArgument",emu.getregister("A")&255)firstDropIteration=true end end,0x84A37F,"Amenhopper native drop argument","System Bus")
event.on_bus_exec(function()
 if target and emu.getregister("D")==target then
  row(firstDropIteration and"dropRng"or"dropResidual",emu.getregister("A")&255)
  row(firstDropIteration and"dropStartIndex"or"dropIndexBeforeIncrement",emu.getregister("X")&255)firstDropIteration=false
 end
end,0x84A388,"Amenhopper native drop random","System Bus")
event.on_bus_exec(function()if target and emu.getregister("D")==target then row("dropChoice",(emu.getregister("X")&255)>>1)end end,0x84A394,"Amenhopper native drop dispatch","System Bus")
for _,entry in ipairs({{0x84A355,1},{0x84A3CD,2}})do
 local site,kind=entry[1],entry[2]
 event.on_bus_exec(function()
  if target and emu.getregister("D")==target then row("itemType",kind)row("itemSubtype",emu.getregister("A")&255)end
 end,site,"Amenhopper native pickup factory "..kind,"System Bus")
end
for _,site in ipairs({0x84A37A,0x84A3F2})do
 event.on_bus_exec(function()
  if target and emu.getregister("D")==target then
   local x=emu.getregister("X")row("allocatedItemSlot",x)row("allocatedItemType",r(x+10))row("allocatedItemSubtype",r(x+11))
  end
 end,site,"Amenhopper completed pickup allocation "..site,"System Bus")
end
event.on_bus_exec(function()if target and emu.getregister("D")==target then row("cue",emu.getregister("A")&255)end end,0x8088A2,"Amenhopper damage source sound","System Bus")
for _,site in ipairs({0x828387,0x8283A3})do
 event.on_bus_exec(function()if target and emu.getregister("D")==target then row("cleanup",r(target+1))done=true end end,site,"Amenhopper damage cleanup "..site,"System Bus")
end
client.SetSoundOn(false)client.speedmode(800)client.unpause()
for current=1,2 do
 case=0 target=nil assert(savestate.load(state,true))
 assert(r(0x1F7A)==2 and r(0xD1)==2 and r(0xD2)==4 and r(0xD3)==4 and r(0xEA8+10)==32)
 local old=r(0xC13)case=current target=current==1 and 0xEA8 or nil hits=0 done=false weapon=0 local shooting=0
 for i=1,1400 do
  memory.write_u8(0xC13,60,"WRAM")
  if target then shooting=shooting+1 end
  joypad.set(target and{Y=shooting%20<3}or{},1)emu.frameadvance()
  if done then break end assert(i<1400,"Target was not destroyed by the controlled buster contact")
 end
 assert(hits==(current==1 and 2 or 1),"Missing actual normal-buster hits")memory.write_u8(0xC13,old,"WRAM")
end
case=0 events:close()
