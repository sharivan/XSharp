"""Read native X3 basic-buster slots after controlled armor selection and ordinary input."""


def buster_charge_probe(game):
    if game != "X3":
        raise ValueError("This charge-admission probe targets the pinned X3 revision")
    return r'''
 local output=assert(io.open(ROOT.."/buster-charge.csv","w"))
 output:write("case,step,frame,lag,held,armor,counter,phase,request,palette_level,palette_timer,palette,stored_first,stored_second,saber,player_state,player_substate,shots,charged_shots,weapons,before_7d,before_6e,before_a3,before_palette,before_palette_timer\n")
 local writes=assert(io.open(ROOT.."/buster-charge-writes.csv","w"))
 writes:write("frame,address,value,pc,dp\n")
 local active=true
 for _,offset in ipairs({0x57,0x58,0x59}) do
  for _,bank in ipairs({0,0x7E0000}) do
   event.on_bus_write(function(at,value)
    if active then writes:write(table.concat({emu.framecount(),at,value,emu.getregister("PC"),emu.getregister("D")},",").."\n") end
   end,0x9D8+offset+bank,"Charge "..offset..":"..bank,"System Bus")
  end
 end
 for _,case in ipairs({{"tap",1,0},{"hold19",19,0},{"hold20",20,0},{"hold21",21,0},
  {"hold79",79,0},{"hold80",80,0},{"hold81",81,0},{"hold82",82,0},
  {"base-long",205,0},{"arms140",140,2},{"arms141",141,2},{"arms201",201,2}}) do
  assert(savestate.load(ROOT.."/before.State",true))
  memory.write_u8(0x1FD1,case[3],"WRAM")
  memory.write_u8(0x1FD7,0,"WRAM")
  for tick=0,case[2]+40 do
   local held=tick>=10 and tick<10+case[2]
   local pre7d=memory.read_u8(0x9D8+0x7D,"WRAM")
   local pre6e=memory.read_u8(0x9D8+0x6E,"WRAM")
   local prea3=memory.read_u8(0x9D8+0xA3,"WRAM")
   local prePalette=memory.read_u8(0x9D8+0x82,"WRAM")
   local preTimer=memory.read_u8(0x9D8+0x5A,"WRAM")
   step("charge-"..case[1],{Y=held})
   local weapons={}
   for slot=0,7 do local b=0x10D8+slot*64
    if memory.read_u8(b,"WRAM")~=0 then weapons[#weapons+1]=slot..":"..memory.read_u8(b+10,"WRAM") end
   end
   local p=0x9D8
   local row={case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,held and 1 or 0,case[3],
    memory.read_u8(p+0x57,"WRAM"),memory.read_u8(p+0x58,"WRAM"),memory.read_u8(p+0x59,"WRAM"),
    memory.read_u8(p+0x5B,"WRAM"),memory.read_u8(p+0x5A,"WRAM"),memory.read_u8(p+0x82,"WRAM"),
    memory.read_u8(p+0x8E,"WRAM"),memory.read_u8(p+0x8F,"WRAM"),memory.read_u8(p+0xB7,"WRAM"),
    memory.read_u8(p+2,"WRAM"),memory.read_u8(p+3,"WRAM"),memory.read_u8(0xA0D,"WRAM"),memory.read_u8(0xA55,"WRAM"),table.concat(weapons,"|"),pre7d,pre6e,prea3,prePalette,preTimer}
   output:write(table.concat(row,",").."\n")
  end
  output:flush();writes:flush()
 end
 active=false;output:close();writes:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''


def buster_probe(game):
    if game != "X3":
        raise ValueError("This basic-buster probe targets the pinned X3 revision")
    return r'''
 local output=assert(io.open(ROOT.."/buster.csv","w"))
 output:write("case,step,frame,lag,slot,id,routine,state,substate,x,y,vx,vy,sheet,flags,remaining,frame_id,script,pose,player_x,player_y,charge,charge_state,player_image,hitbox,damage_flags,camera_x,camera_y\n")
 local writes=assert(io.open(ROOT.."/buster-code.csv","w"))
 writes:write("frame,address,value,pc,dp,p\n")
 local active=true
 for slot=0,7 do
  local address=0x10D8+slot*64+1
  for _,bank in ipairs({0,0x7E0000}) do
   event.on_bus_write(function(at,value)
    if active then writes:write(table.concat({emu.framecount(),at,value,emu.getregister("PC"),emu.getregister("D"),emu.getregister("P")},",").."\n") writes:flush() end
   end,address+bank,"Buster routine "..address..":"..bank,"System Bus")
  end
 end
 for _,case in ipairs({{"normal",1},{"semi",36},{"charged",100},{"dash",1,true}}) do
  assert(savestate.load(ROOT.."/before.State",true))
  memory.write_u8(0x1FD1,0,"WRAM")
  memory.write_u8(0x1FD7,0,"WRAM")
  local observed=false
  for tick=0,case[2]+100 do
   step("buster-"..case[1],{Y=tick>=10 and tick<10+case[2],A=case[3] and tick>=7 and tick<26 or false})
   for slot=0,7 do
    local b=0x10D8+slot*64
    if memory.read_u8(b,"WRAM")~=0 then
     observed=true
     local row={case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,slot,
      memory.read_u8(b+10,"WRAM"),memory.read_u8(b+1,"WRAM"),memory.read_u8(b+2,"WRAM"),memory.read_u8(b+3,"WRAM"),
      memory.read_u24_le(b+4,"WRAM"),memory.read_u24_le(b+7,"WRAM"),memory.read_s16_le(b+26,"WRAM"),memory.read_s16_le(b+28,"WRAM"),
      memory.read_u8(b+22,"WRAM"),memory.read_u8(b+15,"WRAM"),memory.read_u8(b+19,"WRAM"),memory.read_u8(b+23,"WRAM"),memory.read_u16_le(b+20,"WRAM"),memory.read_u8(b+12,"WRAM"),
      memory.read_u24_le(0x9DC,"WRAM"),memory.read_u24_le(0x9DF,"WRAM"),memory.read_u8(0x9D8+0x58,"WRAM"),memory.read_u8(0x9D8+0x59,"WRAM"),
      memory.read_u8(0x9EF,"WRAM"),memory.read_u16_le(b+32,"WRAM"),memory.read_u8(b+48,"WRAM"),memory.read_u16_le(0x1E5D,"WRAM"),memory.read_u16_le(0x1E60,"WRAM")}
     output:write(table.concat(row,",").."\n")
    end
   end
  end
  output:flush();assert(observed,"Native buster case did not create a projectile")
 end
 active=false;output:close();writes:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''
