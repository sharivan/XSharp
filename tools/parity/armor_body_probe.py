"""Controlled X3 body-barrier protocol experiment, not a natural-hit movie."""


def armor_body_probe(game):
    if game != "X3":
        raise ValueError("Body-barrier probe requires pinned X3")
    return r'''
 local output=assert(io.open(ROOT.."/body-barrier.csv","w"))
 output:write("case,step,frame,lag,flags,slot,routine,state,ttl,flicker,remaining,image,script,x,y,player_state\n")
 for _,case in ipairs({{"normal",0,0},{"enhanced",64,0},{"normal-consumed",0,80},{"enhanced-consumed",64,80}}) do
  local saved={};local previousImage=nil
  assert(savestate.load(ROOT.."/before.State",true))
  -- Controlled inventory + post-hit request and native hurt entry. No position,
  -- camera, stage, graphics or palette writes. Native recovery allocates the effect.
  memory.write_u8(0x1FD1,4,"WRAM");memory.write_u8(0x1FD7,case[2],"WRAM")
  memory.write_u8(0x1FFF,case[2]==0 and 128 or 32,"WRAM")
  memory.write_u8(0x9DA,14,"WRAM");memory.write_u8(0x9DB,0,"WRAM")
  for tick=0,380 do
   -- Model the normal barrier's consumed request bit only. The enhanced
   -- damage helper retains its request bit, so this case is an unchanged control.
   if tick==case[3] and tick~=0 and case[2]==0 then
    memory.write_u8(0x1FFF,bit.band(memory.read_u8(0x1FFF,"WRAM"),127),"WRAM")
   end
   step("body-"..case[1],{})
   -- OAM/VRAM visible now belongs to the preceding update's render queue.
   -- Retain only small PPU buffers, not a savestate per animation image.
   if previousImage and not saved[previousImage] and case[3]==0 then
    saved[previousImage]=true
    for _,domain in ipairs({"VRAM","CGRAM","OAM"}) do
     local f=assert(io.open(ROOT.."/barrier-"..case[1].."-"..previousImage.."-"..domain..".bin","wb"))
     local bytes={};for i=0,memory.getmemorydomainsize(domain)-1 do bytes[#bytes+1]=string.char(memory.read_u8(i,domain)) end
     f:write(table.concat(bytes));f:close()
    end
   end
   previousImage=nil
   local found=false
   for b=0xB48,0xCA8,32 do
    if memory.read_u8(b,"WRAM")~=0 and memory.read_u8(b+10,"WRAM")==4 then
     found=true
     local phase=memory.read_u8(b+2,"WRAM")
     if phase==0 or tick==29 or memory.read_u8(b+28,"WRAM")==3 then previousImage=memory.read_u8(b+23,"WRAM") end
     output:write(table.concat({case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,memory.read_u8(0x1FFF,"WRAM"),b,
      memory.read_u8(b+1,"WRAM"),memory.read_u8(b+2,"WRAM"),memory.read_u16_le(b+26,"WRAM"),memory.read_u8(b+28,"WRAM"),
      memory.read_u8(b+19,"WRAM"),memory.read_u8(b+23,"WRAM"),memory.read_u16_le(b+20,"WRAM"),
      memory.read_u16_le(b+5,"WRAM"),memory.read_u16_le(b+8,"WRAM"),memory.read_u8(0x9DA,"WRAM")},",").."\n")
     if tick==50 then dump("body-"..case[1]) end
    end
   end
   if not found then output:write(table.concat({case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,memory.read_u8(0x1FFF,"WRAM"),0,0,0,0,0,0,0,0,0,0,memory.read_u8(0x9DA,"WRAM")},",").."\n") end
  end
  output:flush()
 end
 output:close();assert(savestate.load(ROOT.."/opened.State",true))
'''
