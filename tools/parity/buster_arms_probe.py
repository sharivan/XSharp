"""X2/X3 upgraded arm experiments with matching native equipment installed."""


def buster_arms_probe(game):
    if game not in ("X2", "X3"):
        raise ValueError("Upgraded arm probe targets pinned X2/X3 revisions")
    return r'''
 local output=assert(io.open(ROOT.."/buster-arms.csv","w"))
 output:write("case,step,frame,lag,slot,id,variant,routine,state,substate,x,y,vx,vy,sheet,flags,remaining,image,script,hitbox,damage_flags,timer,player_x,player_y,player_image,player_state,counter,phase,stored_first,stored_second,camera_x,camera_y,bytes\n")
 local writes=assert(io.open(ROOT.."/buster-arms-code.csv","w"))
 writes:write("case,step,frame,address,value,pc,dp\n")
 local active=true;local currentCase="";local currentStep=0
 -- $01:C42F scans $10D8 through $12D8, stopping before $1318: nine weapon slots.
 for slot=0,LAST_SLOT do
  for _,field in ipairs({1,10}) do
   for _,bank in ipairs({0,0x7E0000}) do
    local address=0x10D8+slot*64+field+bank
    event.on_bus_write(function(at,value)
     if active then writes:write(table.concat({currentCase,currentStep,emu.framecount(),at,value,emu.getregister("PC"),emu.getregister("D")},",").."\n") end
    end,address,"Arm shot "..address,"System Bus")
   end
  end
 end
 for _,case in ipairs({{"first",141,0},{"double",141,171},{"cross",201,224}}) do
  assert(savestate.load(ROOT.."/before.State",true))
  -- Arms are equipped before charging. No attacks/states are forced, and no
  -- stage/camera/player-position/palette memory is edited.
  memory.write_u8(ARMOR,2,"WRAM")
  if GAME=="X3" then memory.write_u8(0x1FD7,0,"WRAM") end
  currentCase=case[1]
  for tick=0,case[2]+150 do
   currentStep=tick
   step("arms-"..case[1],{Y=tick>=10 and tick<10+case[2] or case[3]~=0 and tick==case[3]})
   for slot=0,LAST_SLOT do local b=0x10D8+slot*64
    if memory.read_u8(b,"WRAM")~=0 then
     local bytes={};for offset=0,63 do bytes[#bytes+1]=string.format("%02X",memory.read_u8(b+offset,"WRAM")) end
     local row={case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,slot,
      memory.read_u8(b+10,"WRAM"),memory.read_u8(b+11,"WRAM"),memory.read_u8(b+1,"WRAM"),memory.read_u8(b+2,"WRAM"),memory.read_u8(b+3,"WRAM"),
      memory.read_u24_le(b+4,"WRAM"),memory.read_u24_le(b+7,"WRAM"),memory.read_s16_le(b+26,"WRAM"),memory.read_s16_le(b+28,"WRAM"),
      memory.read_u8(b+22,"WRAM"),memory.read_u8(b+15,"WRAM"),memory.read_u8(b+19,"WRAM"),memory.read_u8(b+23,"WRAM"),memory.read_u16_le(b+20,"WRAM"),
      memory.read_u16_le(b+32,"WRAM"),memory.read_u8(b+48,"WRAM"),memory.read_u8(b+55,"WRAM"),
      memory.read_u24_le(0x9DC,"WRAM"),memory.read_u24_le(0x9DF,"WRAM"),memory.read_u8(0x9EF,"WRAM"),memory.read_u8(0x9DA,"WRAM"),
      memory.read_u8(0xA2F,"WRAM"),memory.read_u8(0xA30,"WRAM"),memory.read_u8(0xA66,"WRAM"),memory.read_u8(0xA67,"WRAM"),
      memory.read_u16_le(0x1E5D,"WRAM"),memory.read_u16_le(0x1E60,"WRAM"),table.concat(bytes)}
     output:write(table.concat(row,",").."\n")
    end
   end
  end
  output:flush();writes:flush()
 end
 active=false;output:close();writes:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("GAME", '"' + game + '"').replace("LAST_SLOT", "7" if game == "X2" else "8").replace("ARMOR", "0x1FD0" if game == "X2" else "0x1FD1")
