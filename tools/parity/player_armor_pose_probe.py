"""Capture native player pose/PPU pairs without forcing player actions or images.

Equipment is the only gameplay memory changed. Each PPU dump is labelled with
the preceding CPU sprite request, because the SNES render queue is consumed at
the next NMI. Consumers must still validate OAM alignment before using pixels.
"""


def player_armor_pose_probe(game):
    if game not in ("X2", "X3"):
        raise ValueError("Player armor pose capture requires the pinned X2/X3 ROM")
    return r'''
 local poses=assert(io.open(ROOT.."/player-armor-poses.csv","w"))
 poses:write("name,case,cpu_frame,ppu_frame,sheet,image,raw_image,state,x,y,attributes,tile_offset,camera_x,camera_y,armor\n")
 local seen={}
 local updates=assert(io.open(ROOT.."/player-armor-pose-updates.csv","w"))
 updates:write("case,frame,sheet,image,state,substate,flags,remaining,script,x,y,vx,vy,counter,phase,first,second,request,aux,shot_timer,held,pressed,weapons\n")
 local function cpuPose()
  return {frame=emu.framecount(),sheet=memory.read_u8(0x9EE,"WRAM"),image=memory.read_u8(0x9EF,"WRAM"),
   state=memory.read_u8(0x9DA,"WRAM"),x=memory.read_u24_le(0x9DC,"WRAM"),y=memory.read_u24_le(0x9DF,"WRAM"),
   attributes=memory.read_u8(0x9E9,"WRAM"),tile=memory.read_u8(0x9F0,"WRAM"),
   cx=memory.read_u16_le(0x1E5D,"WRAM"),cy=memory.read_u16_le(0x1E60,"WRAM"),
   armor=memory.read_u8(@ARMOR@,"WRAM")}
 end
 local previous=cpuPose()
 local function captureStep(case,pad)
  step("armor-pose-"..case,pad)
  local current=cpuPose()
  local weapons={}
  for slot=0,@LAST_SLOT@ do
   local at=0x10D8+slot*64
   if memory.read_u8(at,"WRAM")~=0 then
    weapons[#weapons+1]=table.concat({slot,memory.read_u8(at+10,"WRAM"),memory.read_u8(at+1,"WRAM"),
     memory.read_u8(at+2,"WRAM"),memory.read_u8(at+17,"WRAM"),memory.read_u8(at+60,"WRAM"),
     memory.read_u24_le(at+4,"WRAM"),memory.read_u24_le(at+7,"WRAM"),
     memory.read_s16_le(at+26,"WRAM"),memory.read_s16_le(at+28,"WRAM")},":")
   end
  end
  updates:write(table.concat({case,current.frame,current.sheet,current.image,current.state,
   memory.read_u8(0x9DB,"WRAM"),memory.read_u8(0x9E7,"WRAM"),memory.read_u8(0x9EB,"WRAM"),
   memory.read_u16_le(0x9EC,"WRAM"),current.x,current.y,memory.read_s16_le(0x9F2,"WRAM"),memory.read_s16_le(0x9F4,"WRAM"),
   memory.read_u8(0xA2F,"WRAM"),memory.read_u8(0xA30,"WRAM"),memory.read_u8(0xA66,"WRAM"),memory.read_u8(0xA67,"WRAM"),
   memory.read_u8(0xA31,"WRAM"),memory.read_u8(0xA81,"WRAM"),memory.read_u8(@SHOT_TIMER@,"WRAM"),
   memory.read_u16_le(0xA0F,"WRAM"),memory.read_u16_le(0xA13,"WRAM"),table.concat(weapons,"|")},",").."\n")
  local p=previous
  if p.state==0x4A or p.state==0x4C or p.state==0x4E or p.state==0x50 or p.state==0x68 or p.state==0x10 or p.state==0x12 then
   local name=string.format("@GAME@-pose-%02X-%02X",p.sheet,p.image&127)
   if not seen[name] then
    seen[name]=true
    for _,domain in ipairs({"VRAM","CGRAM","OAM"}) do
     local n=memory.getmemorydomainsize(domain)
     local f=assert(io.open(ROOT.."/"..name.."-"..domain..".bin","wb"))
     for at=0,n-1,1024 do
      local bytes=memory.read_bytes_as_array(at,math.min(1024,n-at),domain)
      local first=bytes[0]~=nil and 0 or 1 local chars={}
      for j=first,first+math.min(1024,n-at)-1 do chars[#chars+1]=string.char(bytes[j]) end
      f:write(table.concat(chars))
     end
     f:close()
    end
    client.screenshot(ROOT.."/"..name..".png")
    poses:write(table.concat({name,case,p.frame,emu.framecount(),p.sheet,p.image&127,p.image,p.state,
     p.x,p.y,p.attributes,p.tile,p.cx,p.cy,p.armor},",").."\n")
    poses:flush()
   end
  end
  previous=current
 end
 local function reset(equipment)
  assert(savestate.load(ROOT.."/before.State",true))
  memory.write_u8(@ARMOR@,equipment,"WRAM")
  @CHIP_RESET@
  -- Follow the existing native intro floor to headroom. No position, camera,
  -- palette, animation, state or collision fields are written.
  if "@GAME@"=="X3" then
   for i=1,32 do step("armor-pose-headroom",{Right=true}) end
  end
  for i=1,12 do step("armor-pose-settle") end
  previous=cpuPose()
 end
 for _,case in ipairs({"ground","air"}) do
  reset(2)
  for i=1,202 do captureStep(case,{Y=true}) end
  if case=="air" then
   for i=1,8 do captureStep(case,{Y=true,B=true}) end
  end
  for i=1,80 do captureStep(case,{Y=i==17,B=case=="air"}) end
 end
 reset(2)
 for i=1,202 do captureStep("wall-charge",{Y=true}) end
 local foundWall=false
 for tick=1,180 do
  captureStep("wall-approach",{Y=true,Right=true,B=tick<=24})
  if memory.read_u8(0x9DA,"WRAM")==0x12 then foundWall=true break end
 end
 if foundWall then
  for tick=1,60 do captureStep("wall-fire",{Right=true,Y=tick==17}) end
 end
 local wallResult=assert(io.open(ROOT.."/wall-pose-result.txt","w"))
 wallResult:write(foundWall and "Reached wall slide by normal controller input" or "No wall slide reached; wall behavior is not covered by this capture")
 wallResult:close()
 if "@GAME@"=="X3" then
  reset(8)
  for tick=0,70 do
   captureStep("upward",{Right=tick<4,B=tick>=7 and tick<65,A=tick>=14 and tick<47,Up=tick>=14})
  end
 end
 poses:close()
 updates:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("@GAME@", game).replace("@ARMOR@", "0x1FD0" if game == "X2" else "0x1FD1").replace(
        "@SHOT_TIMER@", "0xA28").replace("@LAST_SLOT@", "7" if game == "X2" else "8").replace(
        "@CHIP_RESET@", 'memory.write_u8(0x1FD7,0,"WRAM")' if game == "X3" else "")
