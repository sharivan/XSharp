-- Controlled service experiment, X2 USA. Start from the native bike-intro state.
-- Each probe supplies a seed before the original RNG executes. The native
-- generator and drop decoder run untouched; this is not ordinary-input/RNG parity.
local out,state=...
assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")
assert(not movie.isloaded())
client.SetSoundOn(false)client.speedmode(800)client.unpause()assert(savestate.load(state,true))
local function r(a)return memory.read_u8(a,"WRAM")end
local function body(d)return d>=0xD18 and d<=0x1098 and r(d)>0 and r(d+10)==12 and r(d+11)==0 and r(d+1)==4 end
local forced=-1
local result={}
local seeds={}local found=0
for seed=0,65535 do
 local value=(((3*seed)>>8)+seed)&255
 if not seeds[value]then seeds[value]=seed found=found+1 if found==256 then break end end
end
assert(found==256,"Could not find seeds for every low-byte result")
event.on_bus_exec(function()
 local d=emu.getregister("D")if body(d)then
 result.row=emu.getregister("A")&255 result.slot=d
 if forced>=0 then memory.write_u16_le(0x9D6,seeds[forced],"WRAM")end
 result.seed=memory.read_u16_le(0x9D6,"WRAM")
 end
end,0x08DFF5,"Cannon drop row","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D")if body(d)then
 -- DFFE is also the subtraction-loop head: retain only the first visit.
 if result.random==nil then result.random=emu.getregister("A")&255 end
 end
end,0x08DFFE,"Cannon controlled RNG return","System Bus")
event.on_bus_exec(function()
 if body(emu.getregister("D"))then result.selected=emu.getregister("X")>>1 end
end,0x08E00A,"Cannon native drop selection","System Bus")
for _,site in ipairs({0x08E03F,0x08DFD4})do
 event.on_bus_exec(function()
 if body(emu.getregister("D"))then result.allocated=(emu.getregister("P")&2)~=0 and 1 or 0 result.itemSlot=emu.getregister("X") end
 end,site,"Cannon drop item allocation "..site,"System Bus")
end
local old=r(0xA43)local ready=false
for i=1,1000 do
 for d=0xD18,0x1098,64 do
  if body(d)and r(d+2)==2 and r(d+0x1F)==1 then ready=true break end
 end
 if ready then break end
 memory.write_u8(0xA43,60,"WRAM")joypad.set({Y=i>=700 and i%70<45},1)emu.frameadvance()
end
assert(ready,"Did not reach the final native destruction update")
local snapshot=out.."/before-drop.State"savestate.save(snapshot)
local f=assert(io.open(out.."/drop-probes.csv","w"))f:write("probe,frame,slot,row,seed,originalRandom,selected,allocated,itemType,itemSubtype\n")
for value=-1,255 do
 assert(savestate.load(snapshot,true))forced=value result={allocated=-1}
 joypad.set({},1)emu.frameadvance()
 assert(result.row==4 and result.random and result.selected,"Original drop service was not observed")
 f:write(table.concat({value,emu.framecount(),result.slot,result.row,result.seed,result.random,result.selected,result.allocated,result.allocated==1 and r(result.itemSlot+10)or 0,result.allocated==1 and r(result.itemSlot+11)or 0},",").."\n")f:flush()
 if value==128 or value==216 then savestate.save(out.."/drop-"..value..".State")end
end
memory.write_u8(0xA43,old,"WRAM")f:close()client.exit()
