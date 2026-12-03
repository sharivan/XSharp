"""Measure X3 saber/air-dash jump admission using inventory preparation and pad inputs."""


def saber_neon_probe(game):
    if game != "X3":
        raise ValueError("Saber Neon targets the pinned X3 revision")
    return r'''
 assert(savestate.load(ROOT.."/before.State",true))
 for i=1,32 do step("saber-headroom",{Right=true}) end
 for i=1,12 do step("saber-settle") end
 -- Inventory preparation only: boots and Z-Saber; no coordinate/contact writes.
 memory.write_u8(0x1FD1,8,"WRAM")
 memory.write_u8(0x1FD7,0,"WRAM")
 memory.write_u8(0x1FB2,0x80,"WRAM")
 local prep=assert(io.open(ROOT.."/saber-prepare.csv","w"))
 prep:write("step,state,hp,counter,phase,level,saber,lock,held,ownership\n")
 for i=1,210 do
  step("saber-charge",{Y=true})
  prep:write(table.concat({i,memory.read_u8(0x9DA,"WRAM"),memory.read_u8(0x9FF,"WRAM"),
   memory.read_u8(0xA2F,"WRAM"),memory.read_u8(0xA30,"WRAM"),memory.read_u8(0xA33,"WRAM"),
   memory.read_u8(0xA8F,"WRAM"),memory.read_u8(0xA55,"WRAM"),memory.read_u16_le(0xA0F,"WRAM"),
   memory.read_u8(0x1FB2,"WRAM")},",").."\n")
 end
 prep:close()
 step("saber-release")
 for i=1,90 do step("saber-retire") end
 assert(memory.read_u8(0xA8F,"WRAM")~=0,"Missing native stored saber")
 assert(memory.read_u8(0xA66,"WRAM")==0 and memory.read_u8(0xA67,"WRAM")==0,"Unexpected arm stocks in the boots-only fixture")
 assert(memory.read_u8(0xA55,"WRAM")==0,"Blocking projectile did not retire")
 savestate.save(ROOT.."/saber-ready.State",true)
 local file=assert(io.open(ROOT.."/saber-neon.csv","w"))
 file:write("case,step,frame,lag,pad,state,substate,x,y,vx,vy,air_speed,contacts,flags,image,script,remaining,held,pressed,saber,weapon\n")
 for _,up in ipairs({false,true}) do
  for _,dashEnd in ipairs({23,30}) do
  for offset=-2,4 do
   assert(savestate.load(ROOT.."/saber-ready.State",true))
   for tick=0,60 do
    local pad={Right=true,B=tick>=10 and tick<16 or tick>=24+offset and tick<55,
     A=tick>=20 and tick<dashEnd or tick>=45 and tick<60,Up=up and tick>=20 and tick<dashEnd,
     Y=tick==24}
    step("saber-neon",pad)
    file:write(table.concat({(up and "up" or "horizontal")..(dashEnd==23 and "-recovery-" or "-dash-")..offset,tick,emu.framecount(),emu.islagged()and 1 or 0,
     (pad.B and 1 or 0)+(pad.A and 2 or 0)+(pad.Right and 4 or 0)+(pad.Y and 8 or 0)+(pad.Up and 16 or 0),
     memory.read_u8(0x9DA,"WRAM"),memory.read_u8(0x9DB,"WRAM"),
     memory.read_u24_le(0x9DC,"WRAM"),memory.read_u24_le(0x9DF,"WRAM"),
     memory.read_s16_le(0x9F2,"WRAM"),memory.read_s16_le(0x9F4,"WRAM"),memory.read_u16_le(0xA34,"WRAM"),
     memory.read_u8(0xA36,"WRAM"),memory.read_u8(0x9E7,"WRAM"),memory.read_u8(0x9EF,"WRAM"),
     memory.read_u16_le(0x9EC,"WRAM"),memory.read_u8(0x9EB,"WRAM"),
     memory.read_u16_le(0xA0E,"WRAM"),memory.read_u16_le(0xA12,"WRAM"),
     memory.read_u8(0xA8F,"WRAM"),memory.read_u8(0xA0B,"WRAM")},",").."\n")
   end
   file:flush()
  end
  end
 end
 file:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''
