"""X2/X3 upgraded arm experiments with matching native equipment installed."""


def buster_arms_probe(game):
    if game == "X1":
        return x1_buster_arms_probe()
    if game not in ("X2", "X3"):
        raise ValueError("Upgraded arm probe targets pinned X2/X3 revisions")
    return r'''
 local output=assert(io.open(ROOT.."/buster-arms.csv","w"))
 output:write("case,step,frame,lag,slot,id,variant,routine,state,substate,x,y,vx,vy,sheet,flags,remaining,image,script,hitbox,damage_flags,timer,player_x,player_y,player_image,player_state,counter,phase,stored_first,stored_second,camera_x,camera_y,bytes\n")
 local writes=assert(io.open(ROOT.."/buster-arms-code.csv","w"))
 writes:write("case,step,frame,address,value,pc,dp\n")
 local active=true;local currentCase="";local currentStep=0
 local poseOutput=assert(io.open(ROOT.."/arm-weapon-poses.csv","w"))
 poseOutput:write("name,cpu_frame,ppu_frame,sheet,image,attributes,tile_offset,x,y,camera_x,camera_y,id,variant\n")
 local previousRequests={}; local seenWeaponPoses={}
 local trails=assert(io.open(ROOT.."/buster-trails.csv","w"))
 trails:write("case,step,frame,slot,id,variant,parent,routine,sheet,image,attributes,tile,x,y,counter,bytes\n")
 local trailCode=assert(io.open(ROOT.."/buster-trail-code.csv","w"))
 trailCode:write("case,step,frame,pc,dp,value\n")
 if GAME=="X3" then
  for slot=0,39 do for _,bank in ipairs({0,0x7E0000}) do
   local address=0x1818+slot*32+22
   event.on_bus_write(function(at,value)
    if active and memory.read_u8((at&0xFFFF)-12,"WRAM")==52 then
     trailCode:write(table.concat({currentCase,currentStep,emu.framecount(),emu.getregister("PC"),emu.getregister("D"),value},",").."\n")
    end
   end,address+bank,"X3 buster trail "..(address+bank),"System Bus")
  end end
 end
 local function capturePreviousWeaponPoses()
  for _,p in ipairs(previousRequests) do
   if not seenWeaponPoses[p.name] then
    seenWeaponPoses[p.name]=true
    for _,domain in ipairs({"VRAM","CGRAM","OAM"}) do
     local f=assert(io.open(ROOT.."/"..p.name.."-"..domain..".bin","wb"))
     local size=memory.getmemorydomainsize(domain)
     for offset=0,size-1,1024 do
      local bytes={}
      for at=offset,math.min(offset+1023,size-1) do bytes[#bytes+1]=string.char(memory.read_u8(at,domain)) end
      f:write(table.concat(bytes))
     end
     f:close()
    end
    poseOutput:write(table.concat({p.name,p.frame,emu.framecount(),p.sheet,p.image,p.attributes,p.tile,
     p.x,p.y,p.cx,p.cy,p.id,p.variant},",").."\n")
    poseOutput:flush()
   end
  end
  previousRequests={}
 end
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
 for _,case in ipairs({{"first",141,0},{"double",141,171},{"cross",201,224},{"charged",110,0,0}}) do
  assert(savestate.load(ROOT.."/before.State",true))
  previousRequests={}
  -- Arms are equipped before charging. No attacks/states are forced, and no
  -- stage/camera/player-position/palette memory is edited.
  memory.write_u8(ARMOR,case[4] or 2,"WRAM")
  if GAME=="X3" then memory.write_u8(0x1FD7,0,"WRAM") end
  currentCase=case[1]
  for tick=0,case[2]+150 do
   currentStep=tick
   step("arms-"..case[1],{Y=tick>=10 and tick<10+case[2] or case[3]~=0 and tick==case[3]})
   capturePreviousWeaponPoses()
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
     if GAME=="X3" and (row[6]==29 or row[6]==3 or row[6]==31 or row[6]==32) and (row[8]==2 or row[8]==6) and
      (memory.read_u8(b+14,"WRAM")&1)~=0 then
      local image=row[18]&127
      local attributes=memory.read_u8(b+17,"WRAM")
      previousRequests[#previousRequests+1]={
       name=string.format("X3-weapon-%02X-%02X-%02X-v%02X-%02X",row[6],row[15],image,row[7],attributes&0xC0),
       frame=emu.framecount(),sheet=row[15],image=image,attributes=attributes,
       tile=memory.read_u8(b+24,"WRAM"),x=row[11],y=row[12],cx=row[31],cy=row[32],id=row[6],variant=row[7]}
     end
    end
   end
   if GAME=="X3" then for slot=0,39 do local b=0x1818+slot*32
    if memory.read_u8(b,"WRAM")~=0 and memory.read_u8(b+10,"WRAM")==52 then
     local bytes={};for i=0,31 do bytes[#bytes+1]=string.format("%02X",memory.read_u8(b+i,"WRAM")) end
     local image=memory.read_u8(b+23,"WRAM")&127;local sheet=memory.read_u8(b+22,"WRAM")
     local attributes=memory.read_u8(b+17,"WRAM");local variant=memory.read_u8(b+11,"WRAM")
     local x=memory.read_u24_le(b+4,"WRAM");local y=memory.read_u24_le(b+7,"WRAM")
     trails:write(table.concat({case[1],tick,emu.framecount(),slot,52,variant,memory.read_u16_le(b+12,"WRAM"),
      memory.read_u8(b+1,"WRAM"),sheet,memory.read_u8(b+23,"WRAM"),attributes,memory.read_u8(b+24,"WRAM"),x,y,
      memory.read_u8(0x9CB,"WRAM"),table.concat(bytes)},",").."\n")
     if (memory.read_u8(b+14,"WRAM")&1)~=0 then
      previousRequests[#previousRequests+1]={name=string.format("X3-weapon-34-%02X-%02X-v%02X-%02X",sheet,image,variant,attributes&0xC0),
       frame=emu.framecount(),sheet=sheet,image=image,attributes=attributes,tile=memory.read_u8(b+24,"WRAM"),x=x,y=y,
       cx=memory.read_u16_le(0x1E5D,"WRAM"),cy=memory.read_u16_le(0x1E60,"WRAM"),id=52,variant=variant}
     end
    end
   end end
  end
  output:flush();writes:flush();trails:flush();trailCode:flush()
 end
 active=false;output:close();writes:close();poseOutput:close();trails:close();trailCode:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("GAME", '"' + game + '"').replace("LAST_SLOT", "7" if game == "X2" else "8").replace("ARMOR", "0x1FD0" if game == "X2" else "0x1FD1")


def x1_buster_arms_probe():
    """Only inventory writes; direction and charge are prepared by normal input."""
    return r'''
 local charge=assert(io.open(ROOT.."/x1-arm-charge.csv","w"))
 charge:write("case,step,frame,lag,held,armor,countdown,phase,palette_level,palette_timer,palette,sound_active,request,before_charged,before_health,before_cancel,before_lock,before_visible\n")
 local shots=assert(io.open(ROOT.."/x1-arm-shots.csv","w"))
 shots:write("case,step,frame,lag,slot,id,variant,routine,state,substate,x,y,vx,vy,sheet,flags,remaining,image,script,hitbox,damage_flags,timer,mode,trail_index,player_x,player_y,player_pose,camera_x,camera_y,bytes\n")
 local poses=assert(io.open(ROOT.."/x1-arm-poses.csv","w"))
 poses:write("name,cpu_frame,ppu_frame,sheet,image,attributes,tile_offset,x,y,camera_x,camera_y,role,variant\n")
 local trace=assert(io.open(ROOT.."/x1-arm-trails.csv","w"))
 trace:write("case,step,frame,slot,variant,parent,x,y,sheet,image,attributes,render_class,bytes\n")
 local code=assert(io.open(ROOT.."/x1-arm-trail-writes.csv","w"))
 code:write("case,step,frame,address,value,pc,dp\n")
 local active=true;local currentCase="";local currentTick=0;local previous={};local seen={}
 for slot=0,11 do
  local address=0xC98+slot*32+22
  for _,bank in ipairs({0,0x7E0000}) do
   event.on_bus_write(function(at,value)
    if active then code:write(table.concat({currentCase,currentTick,emu.framecount(),at,value,emu.getregister("PC"),emu.getregister("D")},",").."\n") end
   end,address+bank,"X1 arm trail "..(address+bank),"System Bus")
  end
 end
 local function remember(at,role)
  if (memory.read_u8(at+14,"WRAM")&1)==0 then return end
  local image=memory.read_u8(at+23,"WRAM")&127;local attributes=memory.read_u8(at+17,"WRAM")
  if memory.read_u8(at+22,"WRAM")~=14 or image<12 or image>20 then return end
  previous[#previous+1]={name=string.format("X1-arm-%02X-%02X",image,attributes&0xC0),frame=emu.framecount(),
   sheet=14,image=image,attributes=attributes,tile=memory.read_u8(at+24,"WRAM"),
   x=memory.read_u24_le(at+4,"WRAM"),y=memory.read_u24_le(at+7,"WRAM"),
   cx=memory.read_u16_le(0x1E4D,"WRAM"),cy=memory.read_u16_le(0x1E50,"WRAM"),role=role,variant=memory.read_u8(at+11,"WRAM")}
 end
 for _,case in ipairs({{"semi",40,0,false},{"full",110,0,false},{"arm-right",200,2,false},{"arm-left",200,2,true}}) do
  assert(savestate.load(ROOT.."/before.State",true))
  previous={};currentCase=case[1]
  memory.write_u8(0x1F99,case[3],"WRAM")
  for tick=1,12 do step("x1-arm-settle",{Left=case[4] and tick<=2}) end
  local p=0xBA8
  for tick=0,case[2]+96 do
   currentTick=tick
   local frozen=memory.read_u8(p+0x7D,"WRAM")
   local health=memory.read_u8(p+0x27,"WRAM")
   local cancelled=memory.read_u8(p+0x7C,"WRAM")~=0 or memory.read_u8(0x1F23,"WRAM")~=0
   local locked=memory.read_u8(p+0x6E,"WRAM")
   local visible=memory.read_u8(p+0x0E,"WRAM")
   step("x1-arm-"..case[1],{Y=tick>=10 and tick<10+case[2]})
   for _,pose in ipairs(previous) do
    if not seen[pose.name] then
     seen[pose.name]=true
     for _,domain in ipairs({"VRAM","CGRAM","OAM"}) do
      local f=assert(io.open(ROOT.."/"..pose.name.."-"..domain..".bin","wb"));local size=memory.getmemorydomainsize(domain)
      for offset=0,size-1,1024 do
       local chars={};for at=offset,math.min(offset+1023,size-1) do chars[#chars+1]=string.char(memory.read_u8(at,domain)) end
       f:write(table.concat(chars))
      end
      f:close()
     end
     poses:write(table.concat({pose.name,pose.frame,emu.framecount(),pose.sheet,pose.image,pose.attributes,pose.tile,
      pose.x,pose.y,pose.cx,pose.cy,pose.role,pose.variant},",").."\n");poses:flush()
    end
   end
   previous={}
   charge:write(table.concat({case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,
    (memory.read_u8(p+0x37,"WRAM")&0x40)~=0 and 1 or 0,case[3],
    memory.read_u8(p+0x57,"WRAM"),memory.read_u8(p+0x58,"WRAM"),memory.read_u8(p+0x5B,"WRAM"),
    memory.read_u8(p+0x5A,"WRAM"),memory.read_u8(p+0x82,"WRAM"),(memory.read_u8(p+0x87,"WRAM")&0x40)~=0 and 1 or 0,
    memory.read_u8(p+0x59,"WRAM"),frozen,health,cancelled and 1 or 0,locked,visible},",").."\n")
   for slot=0,7 do local b=0x1228+slot*64
    if memory.read_u8(b,"WRAM")~=0 then
     local bytes={};for offset=0,63 do bytes[#bytes+1]=string.format("%02X",memory.read_u8(b+offset,"WRAM")) end
     shots:write(table.concat({case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,slot,
      memory.read_u8(b+10,"WRAM"),memory.read_u8(b+11,"WRAM"),memory.read_u8(b+1,"WRAM"),memory.read_u8(b+2,"WRAM"),memory.read_u8(b+3,"WRAM"),
      memory.read_u24_le(b+4,"WRAM"),memory.read_u24_le(b+7,"WRAM"),memory.read_s16_le(b+26,"WRAM"),memory.read_s16_le(b+28,"WRAM"),
      memory.read_u8(b+22,"WRAM"),memory.read_u8(b+15,"WRAM"),memory.read_u8(b+19,"WRAM"),memory.read_u8(b+23,"WRAM"),memory.read_u16_le(b+20,"WRAM"),
      memory.read_u16_le(b+32,"WRAM"),memory.read_u8(b+48,"WRAM"),memory.read_u8(b+56,"WRAM"),memory.read_u8(b+57,"WRAM"),memory.read_u8(b+58,"WRAM"),
      memory.read_u24_le(p+4,"WRAM"),memory.read_u24_le(p+7,"WRAM"),memory.read_u8(b+60,"WRAM"),
      memory.read_u16_le(0x1E4D,"WRAM"),memory.read_u16_le(0x1E50,"WRAM"),table.concat(bytes)},",").."\n")
     if memory.read_u8(b+10,"WRAM")==2 and memory.read_u8(b+11,"WRAM")==0 then remember(b,"core") end
    end
   end
   for slot=0,11 do
    local at=0xC98+slot*32;local parent=memory.read_u16_le(at+12,"WRAM")
    if memory.read_u8(at,"WRAM")~=0 and memory.read_u8(at+10,"WRAM")==0 and parent>=0x1228 and parent<0x1428 then
     local bytes={};for i=0,31 do bytes[#bytes+1]=string.format("%02X",memory.read_u8(at+i,"WRAM")) end
     trace:write(table.concat({case[1],tick,emu.framecount(),slot,memory.read_u8(at+11,"WRAM"),parent,
      memory.read_u24_le(at+4,"WRAM"),memory.read_u24_le(at+7,"WRAM"),memory.read_u8(at+22,"WRAM"),
      memory.read_u8(at+23,"WRAM"),memory.read_u8(at+17,"WRAM"),memory.read_u8(at+18,"WRAM"),table.concat(bytes)},",").."\n")
     remember(at,"trail")
    end
   end
   if case[3]==2 and (tick==case[2]+18 or tick==case[2]+28) then dump("x1-"..case[1].."-"..tick) end
  end
  charge:flush();shots:flush()
 end
 active=false;charge:close();shots:close();poses:close();trace:close();code:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''
