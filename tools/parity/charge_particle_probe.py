"""Observe charge particle sheets, attributes and palette changes without forcing them."""


def charge_particle_probe(game):
    if game == "X1":
        # The native small-effect ABI is shared; X1 uses a different pool,
        # player countdown/phase bytes and camera. Inventory is the only write.
        return charge_particle_probe("X2").replace("0xB48", "0xC98").replace("0x1FD0", "0x1F99").replace(
            "0xA2F", "0xBFF").replace("0xA30", "0xC00").replace("0x1E5D", "0x1E4D").replace(
            "0x1E60", "0x1E50").replace("X2-charge", "X1-charge")
    if game not in ("X2", "X3"):
        raise ValueError("Charge particle capture targets the pinned X2/X3 revisions")
    return r'''
 local particles=assert(io.open(ROOT.."/charge-particles.csv","w"))
 particles:write("step,frame,lag,slot,id,routine,state,subid,sheet,image,attributes,tile,flags,remaining,script,x,y,counter,phase,bytes\n")
 local changes=assert(io.open(ROOT.."/charge-particle-writes.csv","w"))
 changes:write("step,frame,address,value,pc,dp\n")
 local poses=assert(io.open(ROOT.."/charge-particle-poses.csv","w"))
 poses:write("name,cpu_frame,ppu_frame,sheet,image,attributes,tile_offset,x,y,camera_x,camera_y\n")
 local previous={};local seen={}
 local particleStep=0;local particleActive=true
 for slot=0,11 do
  for _,field in ipairs({17,22}) do
   local address=0xB48+slot*32+field
   for _,bank in ipairs({0,0x7E0000}) do
    event.on_bus_write(function(at,value)
     if particleActive then changes:write(table.concat({particleStep,emu.framecount(),at,value,
      emu.getregister("PC"),emu.getregister("D")},",").."\n") end
    end,address+bank,"Charge particle "..(address+bank),"System Bus")
   end
  end
 end
 assert(savestate.load(ROOT.."/before.State",true))
 memory.write_u8(@ARMOR@,2,"WRAM")
 @CHIPS@
 for tick=0,245 do
  particleStep=tick
  step("charge-particles",{Y=tick>=1 and tick<=225})
  for _,p in ipairs(previous) do
   if not seen[p.name] then
    seen[p.name]=true
    for _,domain in ipairs({"VRAM","CGRAM","OAM"}) do
     local f=assert(io.open(ROOT.."/"..p.name.."-"..domain..".bin","wb"))
     local size=memory.getmemorydomainsize(domain)
     for offset=0,size-1,1024 do
      local chars={};for at=offset,math.min(offset+1023,size-1) do chars[#chars+1]=string.char(memory.read_u8(at,domain)) end
      f:write(table.concat(chars))
     end
     f:close()
    end
    poses:write(table.concat({p.name,p.frame,emu.framecount(),p.sheet,p.image,p.attributes,p.tile,p.x,p.y,p.cx,p.cy},",").."\n")
    poses:flush()
   end
  end
  previous={}
  for slot=0,11 do
   local at=0xB48+slot*32
   if memory.read_u8(at,"WRAM")~=0 then
    local bytes={};for i=0,31 do bytes[#bytes+1]=string.format("%02X",memory.read_u8(at+i,"WRAM")) end
    particles:write(table.concat({tick,emu.framecount(),emu.islagged()and 1 or 0,slot,
     memory.read_u8(at+10,"WRAM"),memory.read_u8(at+1,"WRAM"),memory.read_u8(at+2,"WRAM"),memory.read_u8(at+11,"WRAM"),
     memory.read_u8(at+22,"WRAM"),memory.read_u8(at+23,"WRAM"),memory.read_u8(at+17,"WRAM"),memory.read_u8(at+24,"WRAM"),
     memory.read_u8(at+15,"WRAM"),memory.read_u8(at+19,"WRAM"),memory.read_u16_le(at+20,"WRAM"),
     memory.read_u24_le(at+4,"WRAM"),memory.read_u24_le(at+7,"WRAM"),
     memory.read_u8(0xA2F,"WRAM"),memory.read_u8(0xA30,"WRAM"),table.concat(bytes)},",").."\n")
    if memory.read_u8(at+10,"WRAM")==1 and memory.read_u8(at+1,"WRAM")==1 then
     local sheet=memory.read_u8(at+22,"WRAM");local image=memory.read_u8(at+23,"WRAM")&127
     local attributes=memory.read_u8(at+17,"WRAM")
     previous[#previous+1]={name=string.format("@GAME@-charge-%02X-%02X-%02X",sheet,image,attributes&0xCE),
      frame=emu.framecount(),sheet=sheet,image=image,attributes=attributes,tile=memory.read_u8(at+24,"WRAM"),
      x=memory.read_u24_le(at+4,"WRAM"),y=memory.read_u24_le(at+7,"WRAM"),
      cx=memory.read_u16_le(0x1E5D,"WRAM"),cy=memory.read_u16_le(0x1E60,"WRAM")}
    end
   end
  end
  if tick==24 or tick==84 or tick==144 or tick==204 then dump("charge-particles-"..tick) end
 end
 particleActive=false;particles:close();changes:close();poses:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("@GAME@", game).replace("@ARMOR@", "0x1FD0" if game == "X2" else "0x1FD1").replace(
        "@CHIPS@", 'memory.write_u8(0x1FD7,0,"WRAM")' if game == "X3" else "")
