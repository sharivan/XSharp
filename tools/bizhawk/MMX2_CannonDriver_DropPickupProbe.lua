-- Verify the native objects created by the drop decoder. Controlled HP/invulnerability
-- and ordinary rightward input stay within the already initialized encounter room.
local out,snapshots=...
assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")assert(not movie.isloaded())
client.SetSoundOn(false)client.speedmode(800)client.unpause()
local function r(a)return memory.read_u8(a,"WRAM")end local function w(a)return memory.read_u16_le(a,"WRAM")end
local function item(d)return d>=0x1518 and d<0x1818 and r(d)>0 and r(d+10)==2 end
local code=assert(io.open(out.."/item-code.csv","w"))code:write("probe,frame,pc,target,slot,id,subtype\n")
local log=assert(io.open(out.."/pickup.csv","w"))log:write("probe,frame,hp,x,y,items\n")
local cues=assert(io.open(out.."/pickup-cues.csv","w"))cues:write("probe,frame,slot,id,command\n")
local probe=-1 local seen={}
for _,site in ipairs({0x00F5D6,0x80F5D6})do local pc=site
 event.on_bus_exec(function()local d=emu.getregister("D")
 if item(d)and not seen[pc]then seen[pc]=true code:write(table.concat({probe,emu.framecount()+1,pc,0x01D42A,d,2,r(d+11)},",").."\n")code:flush()end
 end,pc,"Native life-energy trampoline "..pc,"System Bus")
end
event.on_bus_exec(function()local d=emu.getregister("D")if item(d)then
 cues:write(table.concat({probe,emu.framecount()+1,d,2,emu.getregister("A")&255},",").."\n")cues:flush()end
end,0x008549,"Native life-energy fast cue","System Bus")
for _,value in ipairs({128,216})do
 probe=value seen={}assert(savestate.load(snapshots.."/drop-"..value..".State",true))memory.write_u8(0x9FF,1,"WRAM")
 for i=1,240 do
  memory.write_u8(0xA43,60,"WRAM")joypad.set({Right=w(0x9DD)<4144},1)emu.frameadvance()
  if i%10==0 then local count=0 for d=0x1518,0x17E8,48 do if item(d)then count=count+1 end end
   log:write(table.concat({probe,emu.framecount(),r(0x9FF),w(0x9DD),w(0x9E0),count},",").."\n")log:flush()end
 end
end
code:close()log:close()cues:close()client.exit()
