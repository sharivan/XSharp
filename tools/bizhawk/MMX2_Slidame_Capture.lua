-- Capture Slidame in a private Mega Man X2 USA session on BSNESv115+.
-- Pass an existing output directory as the script argument. Start from power-on.
-- The setup reloads the selected stage and moves X directly to the encounter.
-- The actor code runs in the ROM. Damage probes inject a weapon overlap.
local root, probe = ...
local stage09 = probe == "stage09-exit"
local targetStage = 0
local approachX, approachY = 6455, 688
local stage09Camera = { [0x1E66]=0,[0x1E68]=2560,[0x1E6A]=0,[0x1E6C]=3872,
                        [0x1E6E]=0,[0x1E70]=2560,[0x1E78]=0,[0x1E7E]=3872 }
assert(root, "Expected a private output directory")
local log = assert(io.open(root.."/boot.txt","w"))
local function mark(...)
  log:write(table.concat({...}," ").."\n"); log:flush()
end
local function r8(a) return memory.read_u8(a,"WRAM") end
local function r16(a) return memory.read_u16_le(a,"WRAM") end
local function r24(a) return memory.read_u24_le(a,"WRAM") end
local function w8(a,v) memory.write_u8(a,v,"WRAM") end
local function w16(a,v) memory.write_u16_le(a,v,"WRAM") end
local function w24(a,v) memory.write_u24_le(a,v,"WRAM") end
local function frame(pad)
  local defaults={Up=false,Down=false,Left=false,Right=false,A=false,B=false,X=false,Y=false,L=false,R=false,Start=false,Select=false}
  for k,v in pairs(pad or {}) do defaults[k]=v end
  joypad.set(defaults,1)
  if stage09 and r8(0x1FAD)==9 and r8(0xD1)==4 and r8(0xD2)==4 and r8(0x9D9)==2 then
    for address,value in pairs(stage09Camera) do w16(address,value) end
  end
  emu.frameadvance()
end
local function active()
  return r8(0xD1)==4 and r8(0xD2)==4 and r8(0x9D9)==2 and r8(0x1FAD)==targetStage
end
local function main()
  assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")
  client.SetSoundOn(false)
  client.unpause()
  for i=1,1800 do
    frame({Start=i%120<4})
    if active() then break end
  end
  assert(active(),"intro boot")
  mark("Intro",emu.framecount(),r16(0x9DD),r16(0x9E0))
  if stage09 then
    -- Wait for the Intro to finish initializing before requesting a new stage.
    for _=1,504 do frame() end
    targetStage=9
    approachX,approachY=823,2928
    w8(0x1FAD,targetStage)
  end
  w8(0x1FB4,stage09 and 0 or 1);w8(0x1FB3,2);w8(0xD2,6);w8(0xD6,1)
  for _=1,900 do frame(); if active() then break end end
  assert(active(),"checkpoint reload")
  mark("Checkpoint",emu.framecount(),r16(0x9DD),r16(0x9E0),r16(0x1E5D),r16(0x1E60))
  for _=1,240 do
    local x=r16(0x9DD)
    if x>=approachX then break end
    w24(0x9DC,math.min(approachX,x+15)*256)
    w24(0x9DF,approachY*256)
    w16(0x9F2,0); w16(0x9F4,0);w8(0xA03,0x78)
    frame()
  end
  mark("At encounter",emu.framecount(),r16(0x9DD),r16(0x9E0),r16(0x1E5D),r16(0x1E60))
  local rows=assert(io.open(root.."/frames.csv","w"))
  rows:write("frame,tick,x,y,camera_x,camera_y,slot,id,subtype,phase,substate,object_x,object_y,vx,vy,dp37,dp33,dp1e,encounter_state,dp3e\n")
  local cues=assert(io.open(root.."/queues.csv","w")); cues:write("frame,tick,pc,slot,command\n")
  local maps=assert(io.open(root.."/maps.csv","w")); maps:write("frame,tick,x,y,map\n")
  local hooks={}
  for _, pc in ipairs({0x01AF8E,0x01B31A,0x01B322,0x01E95D,0x08E0F3}) do
    hooks[#hooks+1]=event.on_bus_exec(function()
      cues:write(string.format("%d,%d,%06X,%04X,%02X\n",emu.framecount()+1,r8(0x9CC),pc,emu.getregister("D"),emu.getregister("A")%256))
    end,pc,"Slidame queue observer","System Bus")
  end
  hooks[#hooks+1]=event.on_bus_exec(function()
    maps:write(string.format("%d,%d,%d,%d,%d\n",emu.framecount()+1,r8(0x9CC),
      r16(0),r16(2),emu.getregister("A")%65536))
  end,0x2AA8C4,"Slidame placed map writes","System Bus")
  local contact, sample, lastSampleFrame
  local nextSample = 1
  local offsets = {
    {12,0},{18,0},{21,0},{30,0},{0,0},{-3,0},{-15,0},{15,-81},
    {15,-75},{15,82},{18,-77},{18,77},{1,-83},{1,84},{8,-82},{-18,0}
  }
  if probe == "contact" then
    contact=assert(io.open(root.."/contact.csv","w"))
    contact:write("frame,slot,field_x,field_y,x_before,y_before,x_after,y_after,contacts,overlap_x,overlap_y,difference_x,difference_y,player_box\n")
    hooks[#hooks+1]=event.on_bus_exec(function()
      local slot=emu.getregister("D")
      if slot~=0x1548 and slot~=0x15D8 then return end
      if emu.framecount()==lastSampleFrame then return end
      local index=math.floor((nextSample-1)/2)+1
      if index>#offsets or (nextSample%2==1 and slot~=0x1548) or (nextSample%2==0 and slot~=0x15D8) then return end
      local fx,fy=r16(slot+5),r16(slot+8)
      local dx,dy=table.unpack(offsets[index])
      local px,py=fx+(slot==0x1548 and dx or -dx),fy+dy
      w16(0x9DD,px);w16(0x9E0,py)
      lastSampleFrame=emu.framecount()
      sample={emu.framecount()+1,slot,fx,fy,px,py}
    end,0x01D822,"Slidame contact injection","System Bus")
    for _,pc in ipairs({0x01D837,0x01D8E8}) do
      hooks[#hooks+1]=event.on_bus_exec(function()
        if not sample or emu.getregister("D")~=sample[2] then return end
        local result={r16(0x9DD),r16(0x9E0),r8(0xA04),r16(4),r16(6),r16(0),r16(2),r16(0x9F8)}
        contact:write(table.concat(sample,",")..","..table.concat(result,",").."\n")
        nextSample=nextSample+1
        sample=nil
      end,pc,"Slidame contact result","System Bus")
    end
  end
  local crushInjected, crushFrame, crushResult
  if probe == "crush" then
    hooks[#hooks+1]=event.on_bus_exec(function()
      if crushInjected or emu.getregister("D")~=0x1548 or r8(0x15D8)==0 then return end
      local left,right=r16(0x154D),r16(0x15DD)
      if right-left>28 then return end
      crushInjected=true
      local center=math.floor((left+right)/2)
      w16(0x9DD,center);w16(0x9E0,551)
      mark("Between fields",emu.framecount()+1,left,right,center,r8(0x9FF)&0x7F)
    end,0x01D822,"Slidame crush injection","System Bus")
    hooks[#hooks+1]=event.on_bus_exec(function()
      crushFrame=emu.framecount()
      mark("Crush request",crushFrame+1,r8(0xA04),r8(0x9FE),r16(0x9DD),r16(0x9E0),r8(0x9FF)&0x7F)
    end,0x01ADEF,"Slidame crush gate","System Bus")
    hooks[#hooks+1]=event.on_bus_exec(function()
      if crushFrame~=emu.framecount() then return end
      crushResult=true
      mark("Crush result",emu.framecount()+1,r8(0x9FF)&0x7F)
      crushFrame=nil
    end,0x01ADF3,"Slidame crush result","System Bus")
  end
  local earlyExit = probe == "exit-active-fields" or probe == "exit-near-target"
  local exitProbe = probe == "exit" or probe == "exit-after-damage" or earlyExit or stage09
  local exitFrame = probe == "exit-active-fields" and 2075 or probe == "exit-near-target" and 2156 or 2210
  local damageNearTarget = probe == "damage-near-target"
  local damagePhase = probe == "damage-rising" and 4
    or (probe == "damage-fields" or damageNearTarget or probe == "exit-after-damage") and 6 or nil
  local damageObserved = false
  local damagedFields
  if damagePhase then
    local injected = false
    local earliest = damagePhase == 4 and 1898 or damageNearTarget and 2179 or 2070
    hooks[#hooks+1]=event.on_bus_exec(function()
      local body=emu.getregister("D")
      if injected or r8(body+0x0A)~=4 or r8(body+1)~=damagePhase or emu.framecount()<earliest then return end
      local shot=0x10D8
      if r8(shot)~=0 then return end
      injected=true
      -- Provide a controlled overlap before the native weapon scan.
      for i=0,63 do w8(shot+i,0) end
      w8(shot,1);w8(shot+0x0A,1);w8(shot+1,2)
      w16(shot+5,r16(body+5));w16(shot+8,r16(body+8));w16(shot+0x20,0xA153)
      w8(body+0x0E,0x81)
      mark("Controlled weapon overlap",emu.framecount()+1,body,r8(body+1),r16(body+0x20),
        r8(body+0x27),r16(body+5),r16(body+8))
    end,0x01AD4E,"Slidame lethal weapon overlap","System Bus")
    hooks[#hooks+1]=event.on_bus_exec(function()
      local body=emu.getregister("D")
      if r8(body+0x0A)==4 then
        mark("Weapon hit dispatch",emu.framecount()+1,body,emu.getregister("X"))
      end
    end,0x08DA9B,"Slidame original weapon hit","System Bus")
    hooks[#hooks+1]=event.on_bus_exec(function()
      local body=emu.getregister("D")
      damageObserved=true
      mark("Body destruction",emu.framecount()+1,body,r8(body+1),r16(body+5),r16(body+8),r8(body+0x27))
    end,0x01AD5E,"Slidame body destruction","System Bus")
    hooks[#hooks+1]=event.on_bus_exec(function()
      local slot=emu.getregister("D")
      local kind=r8(slot+0x0B)&0x7F
      if r8(slot+0x0A)~=0x2B or (kind~=6 and kind~=7) then return end
      mark("Debris",emu.framecount()+1,slot,kind,r16(slot+5),r16(slot+8),r16(slot+0x1A),r16(slot+0x1C),r16(0x9D6))
    end,0x01F0DF,"Slidame fragment initialized","System Bus")
    hooks[#hooks+1]=event.on_bus_exec(function()
      local slot=emu.getregister("D")
      mark("Side destruction",emu.framecount()+1,slot,r8(slot+3),r8(slot+0x3A),r16(slot+5),r16(slot+8))
    end,0x01B1AA,"Slidame side destruction","System Bus")
    if damagePhase == 6 then
      damagedFields = assert(io.open(root.."/damaged-fields.csv","w"))
      damagedFields:write("frame,tick,slot,subtype,x_before,x_after,side_slot,target,flags_before,flags_after,timer_before,timer_after,generation\n")
      local fieldSample
      hooks[#hooks+1]=event.on_bus_exec(function()
        local slot=emu.getregister("D")
        if r8(r16(slot+0x29)+1) ~= 0x0A then return end
        local side=r16(slot+0x1E)
        fieldSample={slot=slot,side=side,x=r24(slot+4),flags=r8(side+0x37),timer=r8(side+0x38)}
      end,0x01D71A,"Slidame damaged field input","System Bus")
      for _,pc in ipairs({0x01D7D7,0x01D821}) do
        hooks[#hooks+1]=event.on_bus_exec(function()
          local slot=emu.getregister("D")
          if not fieldSample or fieldSample.slot~=slot then return end
          local side=fieldSample.side
          local result={emu.framecount()+1,r8(0x9CC),slot,r8(slot+0x0B),fieldSample.x,r24(slot+4),
            side,r16(side+0x3D),fieldSample.flags,r8(side+0x37),fieldSample.timer,r8(side+0x38),r8(side+0x3A)}
          damagedFields:write(table.concat(result,",").."\n")
          fieldSample=nil
        end,pc,"Slidame damaged field output","System Bus")
      end
    end
  end
  local exit
  local exitCompleted
  if exitProbe then
    exit=assert(io.open(root.."/exit.csv","w"))
    exit:write("frame,tick,pc,slot,phase,cursor,player_x,camera_x,body_x,body_y,reset_flag,encounter_state,recipe,map_x,map_y\n")
    for _,pc in ipairs({0x01B020,0x01B082,0x01B099,0x01B0AD}) do
      hooks[#hooks+1]=event.on_bus_exec(function()
        local slot=emu.getregister("D")
        if r8(slot+0x0A)~=4 or stage09 and r8(slot+0x0B)~=2 then return end
        local recipe=pc==0x01B082 and emu.getregister("A")%256 or ""
        local row={emu.framecount()+1,r8(0x9CC),string.format("%06X",pc),slot,r8(slot+1),r8(slot+0x3D),
          r16(0x9DD),r16(0x1E5D),r16(slot+5),r16(slot+8),r8(0x1F5D),r8(0x1F5E),recipe,
          recipe~="" and r16(0x2C) or "",recipe~="" and r16(0x2E) or ""}
        exit:write(table.concat(row,",").."\n")
        exitCompleted=exitCompleted or pc==0x01B0AD
      end,pc,"Slidame stage exit","System Bus")
    end
  end
  local function record(slot)
    if r8(slot)==0 then return end
    local typ=r8(slot+0x0A)
    if slot<0x10D8 and typ~=4 and typ~=6 then return end
    if slot>=0x1518 and slot<0x1818 and typ~=3 then return end
    if slot>=0x1818 and typ~=3 and typ~=5 and typ~=7 then return end
    -- Small object slots have only 0x20 bytes. Keep large-only fields blank.
    local large = slot < 0x1818
    local row={emu.framecount(),r8(0x9CC),r24(0x9DC),r24(0x9DF),r16(0x1E5D),r16(0x1E60),
      slot,typ,r8(slot+0x0B),r8(slot+1),r8(slot+2),r24(slot+4),r24(slot+7),
      r16(slot+0x1A),r16(slot+0x1C),large and r8(slot+0x37) or "",large and r16(slot+0x33) or "",
      r8(slot+0x1E),r8(0x1F5E),large and r8(slot+0x3E) or ""}
    rows:write(table.concat(row,",").."\n")
  end
  for i=1,exitProbe and 720 or 530 do
    local probing=contact and r8(0x1548)>0 and nextSample<=#offsets*2
    local x = probing and 6528 or approachX
    if stage09 and i>=500 then
      x=math.max(320,x-(i-500+1)*13)
    elseif exitProbe and not stage09 and emu.framecount()>=exitFrame then
      x=math.max(5800,x-(emu.framecount()-exitFrame+1)*13)
    end
    w24(0x9DC,x*256);w24(0x9DF,(probing and 551 or approachY)*256)
    w16(0x9F2,0);w16(0x9F4,0);w8(0xA03,0x78)
    frame()
    for slot=0x0D18,0x1098,0x40 do record(slot) end
    for slot=0x1518,0x17E8,0x30 do record(slot) end
    for slot=0x1818,0x1CF8,0x20 do record(slot) end
    if i%60==0 then rows:flush();cues:flush() end
  end
  for _, id in ipairs(hooks) do event.unregisterbyid(id) end
  rows:close();cues:close();maps:close()
  if damagedFields then damagedFields:close() end
  if exit then
    exit:close()
    assert(exitCompleted,"Incomplete encounter exit")
  end
  if contact then
    contact:close()
    assert(nextSample==#offsets*2+1, "Incomplete field contact capture")
  end
  if probe == "crush" then assert(crushResult, "No crush result captured") end
  if damagePhase then assert(damageObserved, "No body destruction captured") end
  mark("Complete",emu.framecount(),r16(0x1E5D),r16(0x1E60))
end
local ok,e=xpcall(main,debug.traceback)
if not ok then mark("ERROR",e) end
log:close()
client.exit()
