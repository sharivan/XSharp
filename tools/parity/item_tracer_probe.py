"""Controlled original X2 helmet selection followed by ordinary Shot inputs."""


def item_tracer_probe(game):
    if game != "X2":
        raise ValueError("Item Tracer requires pinned X2 USA")
    return r'''
 local it=assert(io.open(ROOT.."/item-tracer.csv","w"))
 it:write("step,frame,lag,weapon,state,substate,mode,freeze,energy,flags,x,y,camera_x,camera_y,weapons,small\n")
 assert(savestate.load(ROOT.."/opened.State",true))
 memory.write_u8(0x1FD0,memory.read_u8(0x1FD0,"WRAM")|1,"WRAM")
 -- Match the native head-capsule high-byte write at01:CE04. The normal HUD
 -- pass clamps this filled resource;4000 is only password ownership, not ready.
 memory.write_u16_le(0x1FCC,0xFF00,"WRAM")
 memory.write_u8(0x1EE2,20,"WRAM");memory.write_u8(0x1EDA,0,"WRAM");memory.write_u8(0x1EDB,0,"WRAM")
 for i=1,2 do step("tracer-close",{Start=true}) end
 local poses=assert(io.open(ROOT.."/item-tracer-poses.csv","w"))
 poses:write("name,cpu_frame,ppu_frame,sheet,image,attributes,tile_offset,x,y,camera_x,camera_y\n")
 local previous=nil;local seen={}
 for tick=0,420 do
  step("tracer",{Y=tick==100 or tick==300})
  if previous and not seen[previous[1]]then
   for _,domain in ipairs({"VRAM","CGRAM","OAM"})do
    local f=assert(io.open(ROOT.."/"..previous[1].."-"..domain..".bin","wb"))
    for at=0,memory.getmemorydomainsize(domain)-1,1024 do
     local count=math.min(1024,memory.getmemorydomainsize(domain)-at)
     local bytes=memory.read_bytes_as_array(at,count,domain);local chars={};local first=bytes[0]~=nil and 0 or 1
     for i=first,first+count-1 do chars[#chars+1]=string.char(bytes[i])end
     f:write(table.concat(chars))
    end;f:close()
   end
   seen[previous[1]]=true;table.insert(previous,3,emu.framecount());poses:write(table.concat(previous,",").."\n")
  end
  previous=nil
  for slot=0x10D8,0x12D8,64 do
   if memory.read_u8(slot,"WRAM")~=0 and memory.read_u8(slot+10,"WRAM")==2 and(memory.read_u8(slot+14,"WRAM")&1)~=0 and(memory.read_u8(slot+16,"WRAM")&64)==0 then
    local image=memory.read_u8(slot+23,"WRAM")&127
    if not seen["X2-item-tracer-"..image]then
     previous={"X2-item-tracer-"..image,emu.framecount(),memory.read_u8(slot+22,"WRAM"),image,
      memory.read_u8(slot+17,"WRAM"),memory.read_u8(slot+24,"WRAM"),memory.read_u24_le(slot+4,"WRAM"),memory.read_u24_le(slot+7,"WRAM"),
      memory.read_u16_le(0x1E5D,"WRAM"),memory.read_u16_le(0x1E60,"WRAM")}
    end
   end
  end
  local function actors(first,last,stride)
   local rows={}
   for at=first,last,stride do
    if memory.read_u8(at,"WRAM")~=0 then
     local bytes=memory.read_bytes_as_array(at,stride,"WRAM");local hex={};local begin=bytes[0]~=nil and 0 or 1
     for i=begin,begin+stride-1 do hex[#hex+1]=string.format("%02X",bytes[i]) end
     rows[#rows+1]=string.format("%04X",at)..":"..table.concat(hex)
    end
   end
   return table.concat(rows,";")
  end
  it:write(table.concat({tick,emu.framecount(),emu.islagged()and 1 or 0,memory.read_u8(0xA0B,"WRAM"),memory.read_u8(0x9DA,"WRAM"),
   memory.read_u8(0x9DB,"WRAM"),memory.read_u8(0x1F1D,"WRAM"),memory.read_u8(0x1F4F,"WRAM"),memory.read_u16_le(0x1FCC,"WRAM"),
   memory.read_u8(0xA5F,"WRAM"),memory.read_u24_le(0x9DC,"WRAM"),memory.read_u24_le(0x9DF,"WRAM"),
   memory.read_u16_le(0x1E5D,"WRAM"),memory.read_u16_le(0x1E60,"WRAM"),actors(0x10D8,0x12D8,64),actors(0xB48,0xCA8,32)},",").."\n")
 end
 it:close();poses:close();assert(savestate.load(ROOT.."/opened.State",true))
'''
