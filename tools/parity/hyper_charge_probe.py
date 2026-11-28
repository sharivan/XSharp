"""X3 Hyper Charge inventory/resource setup followed by ordinary Shot inputs.

This is a logic probe, not a costume/palette or controller-only unlock route.
It does not move Player/camera or force an actor/controller state.
"""


def hyper_charge_probe(game):
    if game != "X3":
        raise ValueError("Hyper Charge requires pinned X3 USA")
    return r'''
 local hf=assert(io.open(ROOT.."/hyper-charge.csv","w"))
 local hw=assert(io.open(ROOT.."/hyper-charge-writes.csv","w"))
 hf:write("case,step,frame,energy,weapon,state,substate,held,pressed,first,second,charge_phase,palette,hyper_phase,flags,charged_count,image,slots,extra\n")
 hw:write("case,step,frame,address,value,pc,dp\n")
 local hyperCase="";local hyperStep=0;local hyperActive=false
 for _,address in ipairs({0x1FCB,0x1FCC,0x061FCB,0x061FCC,0x7E1FCB,0x7E1FCC}) do
  event.on_bus_write(function(at,value)
   if hyperActive then hw:write(table.concat({hyperCase,hyperStep,emu.framecount(),at,value,emu.getregister("PC"),emu.getregister("D")},",").."\n") end
  end,address,"Hyper energy "..address,"System Bus")
 end
 event.on_bus_exec(function()
  if not hyperActive then return end
  local slots={}
  for i=0,8 do local at=0x10D8+i*64
   if memory.read_u8(at,"WRAM")~=0 then slots[#slots+1]=i..":"..memory.read_u8(at+10,"WRAM") end
  end
  hf:write(table.concat({hyperCase,hyperStep,emu.framecount(),memory.read_u16_le(0x1FCB,"WRAM"),
   memory.read_u8(0xA0B,"WRAM"),memory.read_u8(0x9DA,"WRAM"),memory.read_u8(0x9DB,"WRAM"),
   memory.read_u16_le(0xA0E,"WRAM"),memory.read_u16_le(0xA12,"WRAM"),memory.read_u8(0xA66,"WRAM"),memory.read_u8(0xA67,"WRAM"),
   memory.read_u8(0xA30,"WRAM"),memory.read_u8(0xA5A,"WRAM"),memory.read_u8(0xA96,"WRAM"),memory.read_u8(0xA84,"WRAM"),
   memory.read_u8(0xA55,"WRAM"),memory.read_u8(0x9EF,"WRAM"),table.concat(slots,";"),memory.read_u8(0xA8F,"WRAM")},",").."\n")
 end,0x04AA46,"Hyper controller entry","System Bus")
 for _,case in ipairs({{"full",15,0xDC00},{"arms-only",2,0xDC00},{"underfull",2,0xDBFF},{"last",2,0xC100},{"hold",15,0xDC00},{"drain",2,0xDC00},{"switch",15,0xDC00}}) do
  hyperActive=false;assert(savestate.load(ROOT.."/before.State",true))
  memory.write_u8(0x1FD1,case[2],"WRAM");memory.write_u8(0x1FD7,0x20,"WRAM")
  memory.write_u16_le(0x1FCB,case[3],"WRAM");memory.write_u8(0xA0B,0x12,"WRAM")
  hyperCase=case[1];hyperActive=true
  for tick=0,240 do
   hyperStep=tick
   -- Controlled resource exhaustion after the first shot; controller state,
   -- stocks, position, palette and camera are never written.
   if case[1]=="drain" and tick==26 then memory.write_u16_le(0x1FCB,0xC001,"WRAM") end
   step("hyper-"..case[1],{Y=tick>=10 and (case[1]=="hold" and tick<180 or tick%12==10),
    L=case[1]=="switch" and tick==60,R=case[1]=="switch" and tick==90})
  end
  hf:flush();hw:flush()
 end
 hyperActive=false;hf:close();hw:close();assert(savestate.load(ROOT.."/opened.State",true))
'''
