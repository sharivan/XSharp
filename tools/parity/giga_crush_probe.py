"""Controlled X2 body-weapon admission through the native equipment menu."""


def giga_crush_probe(game):
    if game != "X2":
        raise ValueError("Giga Crush probe requires X2 USA")
    return r'''
 local output=assert(io.open(ROOT.."/giga-crush.csv","w"))
 output:write("case,step,frame,lag,energy,weapon,state,substate,x,y,vx,vy,image,flags,remaining,script,freeze,slot,id,routine,actor_state,actor_substate,bytes,player_bytes\n")
 local code=assert(io.open(ROOT.."/giga-crush-code.csv","w"));code:write("case,step,kind,address,value,pc,dp\n")
 local currentCase="";local currentStep=0;local active=false;local seen={}
 local updates=assert(io.open(ROOT.."/giga-crush-updates.csv","w"));updates:write("case,step,frame,phase,x,y,vx,vy,radius,inner,timer,image,flags,remaining,script,frozen,world_frozen,camera_x,camera_y\n")
 event.on_bus_exec(function()
  if active then updates:write(table.concat({currentCase,currentStep,emu.framecount(),memory.read_u8(0x9DB,"WRAM"),
   memory.read_u24_le(0x9DC,"WRAM"),memory.read_u24_le(0x9DF,"WRAM"),memory.read_s16_le(0x9F2,"WRAM"),memory.read_s16_le(0x9F4,"WRAM"),
   memory.read_u8(0xA26,"WRAM"),memory.read_u8(0xA71,"WRAM"),memory.read_u8(0xA63,"WRAM"),
   memory.read_u8(0x9EF,"WRAM"),memory.read_u8(0x9E7,"WRAM"),memory.read_u8(0x9EB,"WRAM"),memory.read_u16_le(0x9EC,"WRAM"),
   memory.read_u8(0x1F4F,"WRAM"),memory.read_u8(0x1F25,"WRAM"),memory.read_u16_le(0x1E5D,"WRAM"),memory.read_u16_le(0x1E60,"WRAM")},",").."\n") end
 end,0x089E21,"Giga committed player state","System Bus")
 for _,at in ipairs({0x1FCA,0x7E1FCA,0x1FCB,0x7E1FCB,0x9DA,0x7E09DA,0x061FCA,0x061FCB}) do
  event.on_bus_read(function(address)
   if not active or address%65536==0x9DA then return end
   local pc=emu.getregister("PC");local key=currentCase..":"..pc..":"..address
   if not seen[key] then seen[key]=true;code:write(table.concat({currentCase,currentStep,"read",address,0,pc,emu.getregister("D")},",").."\n") end
  end,at,"Giga read "..at,"System Bus")
  event.on_bus_write(function(address,value)
   if active then code:write(table.concat({currentCase,currentStep,"write",address,value,emu.getregister("PC"),emu.getregister("D")},",").."\n") end
  end,at,"Giga write "..at,"System Bus")
 end
 event.on_bus_exec(function()
  if active then code:write(table.concat({currentCase,currentStep,"sound",0,emu.getregister("A")%256,emu.getregister("PC"),emu.getregister("D")},",").."\n") end
 end,0x008549,"Giga sound","System Bus")
 for _,case in ipairs({{"full",4,0x5C00,false},{"underfull",4,0x5BFF,false},{"no-body",0,0x5C00,false},{"airborne",4,0x5C00,true}}) do
  active=false;assert(savestate.load(ROOT.."/opened.State",true))
  memory.write_u8(0x1FD0,case[2],"WRAM");memory.write_u16_le(0x1FCA,case[3],"WRAM")
  memory.write_u8(0x1EE2,18,"WRAM");memory.write_u8(0x1EDA,0,"WRAM");memory.write_u8(0x1EDB,0,"WRAM")
  for i=1,2 do step("giga-close",{Start=true}) end
  for i=1,90 do step("giga-settle") end
  assert(memory.read_u8(0xA0B,"WRAM")==18,"Native menu did not equip Giga Crush: "..memory.read_u8(0xA0B,"WRAM"))
  currentCase=case[1];active=true
  for tick=0,300 do
   currentStep=tick
   step("giga-"..case[1],{Y=tick>=10 and tick<=12,B=case[4] and tick>=3 and tick<=20})
   local playerBytes={};for i=0,191 do playerBytes[#playerBytes+1]=string.format("%02X",memory.read_u8(0x9D8+i,"WRAM")) end
   local base={case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,memory.read_u16_le(0x1FCA,"WRAM"),memory.read_u8(0xA0B,"WRAM"),
    memory.read_u8(0x9DA,"WRAM"),memory.read_u8(0x9DB,"WRAM"),memory.read_u24_le(0x9DC,"WRAM"),memory.read_u24_le(0x9DF,"WRAM"),
    memory.read_s16_le(0x9F2,"WRAM"),memory.read_s16_le(0x9F4,"WRAM"),memory.read_u8(0x9EF,"WRAM"),memory.read_u8(0x9E7,"WRAM"),
    memory.read_u8(0x9EB,"WRAM"),memory.read_u16_le(0x9EC,"WRAM"),memory.read_u8(0x1F4F,"WRAM")}
   local found=false
   for slot=0,8 do local at=0x10D8+slot*64
    if memory.read_u8(at,"WRAM")~=0 then
     local row={table.unpack(base)};local bytes={}
     for i=0,63 do bytes[#bytes+1]=string.format("%02X",memory.read_u8(at+i,"WRAM")) end
     for _,v in ipairs({slot,memory.read_u8(at+10,"WRAM"),memory.read_u8(at+1,"WRAM"),memory.read_u8(at+2,"WRAM"),memory.read_u8(at+3,"WRAM"),table.concat(bytes)}) do row[#row+1]=v end
     row[#row+1]=table.concat(playerBytes);output:write(table.concat(row,",").."\n");found=true
    end
   end
   if not found then output:write(table.concat(base,",")..",-1,0,0,0,0,,"..table.concat(playerBytes).."\n") end
  end
  output:flush();code:flush();updates:flush()
 end
 active=false;output:close();code:close();updates:close();assert(savestate.load(ROOT.."/opened.State",true))
'''
