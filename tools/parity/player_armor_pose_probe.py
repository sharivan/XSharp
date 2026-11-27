"""Capture native player pose/PPU pairs without forcing player actions or images.

By default only equipment inventory is changed. The explicit reload option
uses the original stage dispatcher and an optional validated checkpoint. No
position, palette or animation is forced. Each PPU dump is labelled with
the preceding CPU sprite request, because the SNES render queue is consumed at
the next NMI. Consumers must still validate OAM alignment before using pixels.
"""


def player_armor_pose_probe(game, reload_stage=False, checkpoint=None):
    if game not in ("X2", "X3"):
        raise ValueError("Player armor pose capture requires the pinned X2/X3 ROM")
    if checkpoint is not None and (not reload_stage or not 0 <= checkpoint < 32):
        raise ValueError("A validated checkpoint selection requires native stage reload")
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
   local name=string.format("@GAME@-pose-%02X-%02X-a%02X",p.sheet,p.image&127,p.armor&15)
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
  @RELOAD_STAGE@
  -- Follow the existing native intro floor to headroom. No position, camera,
  -- palette, animation, state or collision fields are written.
  if "@GAME@"=="X3" then
   for i=1,32 do step("armor-pose-headroom",{Right=true}) end
  end
  for i=1,12 do step("armor-pose-settle") end
  previous=cpuPose()
 end
 for _,configuration in ipairs({{"ground",2,17},{"ground-unbuffered",2,40},{"ground-full",15,40},{"air",2,17},{"air-full",15,17}}) do
  local case,equipment,secondPress=configuration[1],configuration[2],configuration[3]
  local airborne=case:sub(1,3)=="air"
  reset(equipment)
  for i=1,202 do captureStep(case,{Y=true}) end
  if airborne then
   for i=1,8 do captureStep(case,{Y=true,B=true}) end
  end
  for i=1,80 do captureStep(case,{Y=i==secondPress,B=airborne}) end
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
  for _,equipment in ipairs({8,10,15}) do
   reset(equipment)
   for tick=0,70 do
    captureStep("upward",{Right=tick<4,B=tick>=7 and tick<65,A=tick>=14 and tick<47,Up=tick>=14})
   end
  end
 end
 poses:close()
 updates:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("@GAME@", game).replace("@ARMOR@", "0x1FD0" if game == "X2" else "0x1FD1").replace(
        "@SHOT_TIMER@", "0xA28").replace("@LAST_SLOT@", "7" if game == "X2" else "8").replace(
        "@CHIP_RESET@", 'memory.write_u8(0x1FD7,0,"WRAM")' if game == "X3" else "").replace(
        "@RELOAD_STAGE@", r'''
  -- The stage is already initialized by the source movie/state. Run its own
  -- checkpoint reload after changing inventory, so native gameplay resources
  -- are rebuilt. The optional checkpoint is validated against the ROM table;
  -- no stage, position, camera or palette value is forced.
  local stage=memory.read_u8(@STAGE@,"WRAM")
  local checkpoint=memory.read_u8(@CHECKPOINT@,"WRAM")
  @CHECKPOINT_SELECT@
  memory.write_u8(0xD2,6,"WRAM")
  memory.write_u8(0xD6,1,"WRAM")
  local ready=false
  for tick=1,1200 do
   step("armor-pose-native-reload")
   if tick>15 and memory.read_u8(0xD1,"WRAM")==4 and memory.read_u8(0xD2,"WRAM")==4 and
    memory.read_u8(0x9D9,"WRAM")==2 and memory.read_u8(0x9DA,"WRAM")<=8 and
    memory.read_u8(0xA46,"WRAM")==0 and (memory.read_u8(0x9FF,"WRAM")&127)>0 then ready=true break end
  end
  assert(ready,"Native armor pose checkpoint reload did not become playable")
  assert(memory.read_u8(@STAGE@,"WRAM")==stage,"Native reload changed stages")
  assert(memory.read_u8(@CHECKPOINT@,"WRAM")==checkpoint,"Native reload changed checkpoints")
  dump("armor-ready-"..equipment)
'''.replace("@CHECKPOINT_SELECT@", r'''
  local directory=@DIRECTORY@
  local function rom16(address)
   return memory.read_u16_le(((address>>16)&127)*32768+(address&32767),"CARTROM")
  end
  local start=rom16(directory+stage*2)
  local finish=65535
  for level=0,@LAST_LEVEL@ do
   local offset=rom16(directory+level*2)
   if offset>start then finish=math.min(finish,offset) end
   finish=math.min(finish,rom16(directory+offset))
  end
  assert(@TARGET@<(finish-start)//2,"Requested checkpoint is outside the original stage table")
  checkpoint=@TARGET@
  memory.write_u8(@CHECKPOINT@,checkpoint,"WRAM")
'''.replace("@DIRECTORY@", "0x86A4C5" if game == "X2" else "0x86A8E4").replace(
            "@LAST_LEVEL@", "12" if game == "X2" else "14").replace("@TARGET@", str(checkpoint)) if checkpoint is not None else "").replace(
            "@STAGE@", "0x1FAD" if game == "X2" else "0x1FAE").replace(
            "@CHECKPOINT@", "0x1FB4" if game == "X2" else "0x1FB5") if reload_stage else "")
