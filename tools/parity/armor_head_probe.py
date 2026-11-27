"""Controlled X3 helmet-chip recovery; only equipment, HP and reserve setup writes."""


def armor_head_probe(game):
    if game != "X3":
        raise ValueError("Helmet recovery probe requires pinned X3")
    return r'''
 local f=assert(io.open(ROOT.."/head-recovery.csv","w"))
 local poses=assert(io.open(ROOT.."/head-recovery-poses.csv","w"))
 poses:write("name,cpu_frame,ppu_frame,sheet,image,attributes,tile_offset,x,y,camera_x,camera_y\n")
 local fx=assert(io.open(ROOT.."/head-recovery-effect.csv","w"))
 fx:write("case,step,slot,routine,sheet,image,remaining,script,flags,x,y\n")
 local previous={};local seen={}
 f:write("case,step,frame,lag,state,held,zero,initialized,remaining,hp,capacity,tank0,tank1,tank2,tank3\n")
 for _,case in ipairs({{"health",20,0},{"reserves",28,0},{"interrupt",20,0},{"no-chip",20,1}}) do
  assert(savestate.load(ROOT.."/before.State",true))
  memory.write_u8(0x1FD1,1,"WRAM")
  memory.write_u8(0x1FD7,case[3]==0 and 16 or 0,"WRAM")
  memory.write_u8(0x9FF,case[2],"WRAM")
  memory.write_u8(0x1FD2,28,"WRAM")
  -- One nearly full, one empty, one missing, one full reserve; native scan order matters.
  for i,v in ipairs({141,128,0,142}) do memory.write_u8(0x1FB6+i,v,"WRAM") end
  for tick=0,900 do
   local keys={};if case[1]=="interrupt" and tick==200 then keys.Up=true end
   step("head-"..case[1],keys)
   for _,p in ipairs(previous) do
    if not seen[p.name] then
     seen[p.name]=true
     for _,domain in ipairs({"VRAM","CGRAM","OAM"}) do
      local b=assert(io.open(ROOT.."/"..p.name.."-"..domain..".bin","wb"))
      for offset=0,memory.getmemorydomainsize(domain)-1,1024 do
       local chars={};for at=offset,math.min(offset+1023,memory.getmemorydomainsize(domain)-1) do chars[#chars+1]=string.char(memory.read_u8(at,domain)) end
       b:write(table.concat(chars))
      end
      b:close()
     end
     poses:write(table.concat({p.name,p.frame,emu.framecount(),p.sheet,p.image,p.attributes,p.tile,p.x,p.y,p.cx,p.cy},",").."\n")
    end
   end
   previous={}
   for at=0xB48,0xCA8,32 do
    if memory.read_u8(at,"WRAM")~=0 and memory.read_u8(at+10,"WRAM")==7 then
     local sheet=memory.read_u8(at+22,"WRAM");local image=bit.band(memory.read_u8(at+23,"WRAM"),127)
     fx:write(table.concat({case[1],tick,at,memory.read_u8(at+1,"WRAM"),sheet,image,
      memory.read_u8(at+19,"WRAM"),memory.read_u16_le(at+20,"WRAM"),memory.read_u8(at+15,"WRAM"),
      memory.read_u16_le(at+5,"WRAM"),memory.read_u16_le(at+8,"WRAM")},",").."\n")
     if sheet==100 and memory.read_u8(at+1,"WRAM")~=0 then
      previous[#previous+1]={name="head-flash-"..image,frame=emu.framecount(),sheet=sheet,image=image,
       attributes=memory.read_u8(at+17,"WRAM"),tile=memory.read_u8(at+24,"WRAM"),
       x=memory.read_u16_le(at+5,"WRAM"),y=memory.read_u16_le(at+8,"WRAM"),
       cx=memory.read_u16_le(0x1E5D,"WRAM"),cy=memory.read_u16_le(0x1E60,"WRAM")}
     end
    end
   end
   local row={case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,
    memory.read_u8(0x9DA,"WRAM"),memory.read_u16_le(0xA0E,"WRAM"),memory.read_u8(0xA8E,"WRAM"),
    memory.read_u8(0xA99,"WRAM"),memory.read_u16_le(0xA97,"WRAM"),
    memory.read_u8(0x9FF,"WRAM"),memory.read_u8(0x1FD2,"WRAM")}
   for i=0,3 do row[#row+1]=memory.read_u8(0x1FB7+i,"WRAM") end
   f:write(table.concat(row,",").."\n")
  end
  f:flush()
 end
 f:close();fx:close();poses:close();assert(savestate.load(ROOT.."/opened.State",true))
'''
