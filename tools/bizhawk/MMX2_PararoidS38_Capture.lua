local out, checkpoint, probe, stageSelectState, menuMoves = ...
local script = debug.getinfo(1,"S").source:sub(2)
local folder = assert(script:match("^(.*[/\\])"),"Load the capture with its full path")
local route = assert(loadfile(folder.."MMX2_StageRoute.lua"))()
local approach = assert(loadfile(folder.."MMX2_PararoidS38_Approach.lua"))().new(checkpoint)
local status=assert(io.open(out.."/boot.txt","w"))
local trace=assert(io.open(out.."/trace.csv","w"))
local frames=assert(io.open(out.."/frames.csv","w"))
local draws, particles, components
local function csv(file,...)
  file:write(table.concat({...},",").."\n")
end
local function r8(a) return memory.read_u8(a,"WRAM") end
local function r16(a) return memory.read_u16_le(a,"WRAM") end
local function r24(a) return memory.read_u24_le(a,"WRAM") end
local function w8(a,v) memory.write_u8(a,v,"WRAM") end
local function step(start, right, left, jump, shot)
  joypad.set({Start=start,Right=right,Left=left,B=jump,Y=shot},1)
  emu.frameadvance()
end

local function recordEntry(label)
  csv(status,label,emu.framecount(),r8(0x1FAD),r8(0x1FB4),r16(0x9DD),r16(0x9E0),
    r16(0x1E5D),r16(0x1E60),memory.hash_region(0,0x100,"CGRAM"))
  status:flush()
  client.screenshot(out.."/"..label..".png")
end

local function findBody()
  for slot=0xD18,0x1098,0x40 do
    if r8(slot)~=0 and r8(slot+0x0A)==0x12 then return slot end
  end
  return 0
end
local function log(file, frame, pc, slot, a)
  csv(file,frame,r8(0x9CC),pc,slot,r8(slot+0x0A),r8(slot+0x0B),r8(slot+1),r8(slot+2),r8(slot+3),r24(slot+4),r24(slot+7),
    r16(slot+0x1A),r16(slot+0x1C),r8(slot+0x27),r8(slot+0x0F),r8(slot+0x11),r8(slot+0x33),r8(slot+0x36),r8(slot+0x39),
    r8(slot+0x3B),r16(slot+0x3C),r8(slot+0x13),r16(slot+0x14),r8(slot+0x17),
    r24(0x9DC),r24(0x9DF),r16(0x1E5D),r16(0x1E60),a,r8(slot+0x1E),r8(0x1F53),r16(0x9D6))
end

local function captureDetachment()
  assert(checkpoint==3,"Use checkpoint 3 for the controlled detachment probe")
  for i=1,2000 do
    local slot=findBody()
    assert(slot~=0,"The Pararoid disappeared during the detachment probe")
    if i==420 then
      local child=r16(slot+0x3C)
      assert(child>=0xD18 and child<=0x1098 and r8(child+0x0A)==0x14,
        "Expected the linked native chassis")
      -- Isolate the destruction handshake after loading and approaching normally.
      -- Natural part damage and its explosion must be checked separately.
      w8(child+0x39,r8(child+0x39)|1)
      csv(status,"ForcedLinkedDestruction",emu.framecount(),child)
    end
    log(frames,emu.framecount(),"-",slot,0)
    for small=0x1818,0x1CF8,0x20 do
      if r8(small)~=0 and r8(small+0x0A)==0x2B then
        csv(particles,emu.framecount(),small,r8(small+1),r8(small+0x0B),r24(small+4),r24(small+7),
          r16(small+0x1A),r16(small+0x1C),r8(small+0x1E),r8(small+0x10),r8(small+0x16),r8(small+0x18),
          r16(small+0x14),r8(small+0x13),r8(small+0x17),r8(small+0x0F),r8(small+0x11),r8(small+0x0E),
          r16(0x1E5D),r16(0x1E60))
      end
    end
    for actor=0xD18,0x1098,0x40 do
      if r8(actor)~=0 and (r8(actor+0x0A)==0x14 or r8(actor+0x0A)==0x15) then
        csv(components,emu.framecount(),r8(0x9CC),actor,r8(actor+0x0A),r8(actor+0x0B),r8(actor+1),
          r8(actor+2),r8(actor+3),r24(actor+4),r24(actor+7),r8(actor+0x27),r8(actor+0x26),
          r8(actor+0x16),r8(actor+0x18),r16(actor+0x14),r8(actor+0x13),r8(actor+0x17),r8(actor+0x0F),
          r8(actor+0x11),r8(actor+0x37),r16(actor+0x33),r8(0x1CD90),
          r16(0x1CD91),r16(0x1CD93),r16(0x1CD95),r16(0x1CD97),
          r16(0x1CD99),r16(0x1CD9B),r16(0x1CD9D),r16(0x1CD9F),
          r8(actor+0x10),r16(actor+0x31),r16(0x18000+r8(actor+0x10)*2))
      end
    end
    route.step()
    if i%120==0 then
      frames:flush()
      trace:flush()
      draws:flush()
      particles:flush()
      components:flush()
    end
  end
  recordEntry("DetachedBody")
end

local function captureArena()
  local arena=assert(io.open(out.."/arena.csv","w"))
  csv(arena,"frame,tick,left,top,minX,maxX,minY,maxY,input,slot,phase,substate,timer,hp")
  local handoff,defeat=nil,nil
  for _=1,1050 do
    local slot=findBody()
    local frame=emu.framecount()
    if slot~=0 and r8(slot+3)==10 and not handoff then handoff=frame end
    if handoff and frame==handoff+240 and slot~=0 then
      -- Isolate teardown from the native weapon damage table.
      w8(slot+1,4) w8(slot+2,0) w8(slot+0x27,0)
      defeat=frame
      csv(status,"ForcedDeath",frame,slot)
    end
    csv(arena,frame,r8(0x9CC),r16(0x1E5D),r16(0x1E60),r16(0x1E6E),r16(0x1E70),
      r16(0x1E78),r16(0x1E7E),r8(0x0A08),slot,r8(slot+1),r8(slot+2),r8(slot+0x2C),r8(slot+0x27))
    step(false,false,false,false,false)
    if defeat and frame>defeat+195 then break end
  end
  arena:close()
  csv(status,"Complete",emu.framecount(),findBody())
end

local function captureCombat()
  local combat=assert(io.open(out.."/combat.csv","w"))
  csv(combat,"frame,tick,playerX,playerY,camY,x,y,vx,vy,bodyState,action,step,time,proc,n,pose,dir,g,contact,seed,cue")
  local cue=0
  for _,site in ipairs({0x048754,0x04880C,0x04890B}) do
    event.on_bus_exec(function() cue=emu.getregister("A")&255 end,site,"Old robot command","System Bus")
  end
  for i=1,1680 do
    local body=findBody()
    local child=r16(body+0x3C)
    if r8(body+0x0A)==0x12 and child>=0xD18 and child<=0x1098 and r8(child+0x0A)==0x14 then
      csv(combat,emu.framecount(),r8(0x9CC),r16(0x9DD),r16(0x9E0),r16(0x1E60),r24(child+4),r24(child+7),
        r16(child+0x1A),r16(child+0x1C),r8(child+2),r8(child+3),r8(child+0x27),r8(child+0x18),
        r8(child+0x35),r8(child+0x36),r8(child+0x37),r8(child+0x11),r8(child+0x1E),r8(child+0x2B),r16(0x09D6),cue)
    end
    cue=0
    local x=r24(0x9DC)/256
    step(false,x<2880,false,x<2880 and i%58<24,i%22<10)
    if i%120==0 then combat:flush() end
  end
  combat:close()
  csv(status,"Complete",emu.framecount())
end

local function main()
  client.SetSoundOn(false)
  client.unpause()
  route.selectStage(stageSelectState,1,menuMoves,recordEntry)
  route.reloadCheckpoint(1,checkpoint,recordEntry)
  if checkpoint==3 then for _=1,95 do route.step() end end
  local head="frame,tick,pc,slot,id,subtype,phase,state,substate,x,y,vx,vy,hp,flags,render,gate,timer,hop,schedule,link,animTimer,animScript,pose,playerX,playerY,camX,camY,a,gravity,gravityIndex,rng\n"
  trace:write(head) frames:write(head)
  local sites={0x01C31A,0x01C395,0x01C3DF,0x01C422,0x01C823,0x01C834,0x01C866,0x01C870,0x01C8AD,0x01C96F,0x01C981}
  if probe=="arena-exit" then
    for _,site in ipairs({0x01C9B7,0x01C9D4,0x00851E}) do table.insert(sites,site) end
  end
  if probe=="detach" then table.insert(sites,0x01C918) end
  if probe=="detach" then
    particles=assert(io.open(out.."/particles.csv","w"))
    csv(particles,"frame,slot,mode,subtype,x,y,vx,vy,gravity,counter,animGroup,tileBase,anim,timer,pose,flags,render,visible,camX,camY")
    components=assert(io.open(out.."/components.csv","w"))
    csv(components,"frame,tick,slot,id,subtype,mode,state,step,x,y,hp,damage,animGroup,tileBase,anim,timer,pose,flags,render,flash,parent,historyIndex,history0X,history0Y,history1X,history1Y,history2X,history2Y,history3X,history3Y,resource,transferTable,resourceBase")
    draws=assert(io.open(out.."/draws.csv","w"))
    csv(draws,"frame,pc,value")
    for _,site in ipairs({0x01C4A8,0x01C595,0x01C627,0x01C9ED,0x01CA23}) do
      event.on_bus_exec(function()
        csv(draws,emu.framecount()+1,string.format("%06X",site),emu.getregister("A") & 0xFFFF)
      end,site,"Pararoid RNG consumption","System Bus")
    end
  end
  for _,site in ipairs(sites) do
    event.on_bus_exec(function()
      local slot=emu.getregister("D")
      if r8(slot+0x0A)==0x12 then log(trace,emu.framecount()+1,string.format("%06X",site),slot,emu.getregister("A") & 255) end
    end,site,"Pararoid S-38","System Bus")
  end
  csv(status,"Checkpoint",emu.framecount(),r16(0x9DD),r16(0x9E0))
  status:flush()
  local approachFrame=0
  for i=1,2400 do
    approachFrame=i-1
    local slot=findBody()
    if slot~=0 and r8(slot+1)>=2 then
      recordEntry("Actor")
      break
    end
    assert(i<2400,"The normal-input approach did not reach the Pararoid")
    route.step(approach(i,r16(0x9DD),r16(0x9E0)))
  end
  if probe=="detach" then
    captureDetachment()
    return
  end
  if probe=="arena-exit" then
    captureArena()
    return
  end
  if probe=="combat" then
    captureCombat()
    return
  end
  local count=0
  local first=nil
  for i=1,1200 do
    local x,y=r24(0x9DC)/256,r24(0x9DF)/256
    if i%120==1 then
      csv(status,i,emu.framecount(),x,y,r16(0x1E5D),r16(0x1E60),count)
      status:flush() trace:flush() frames:flush()
    end
    for slot=0xD18,0x1098,0x40 do
      local id=r8(slot+0x0A)
      if r8(slot)~=0 and (id==0x12 or id==0x14) then
        log(frames,emu.framecount(),"-",slot,0) count=count+1
        if id==0x12 and not first then
          first=emu.framecount()
          csv(status,"FirstActor",first,slot,r8(slot+0x0B))
          client.screenshot(out.."/actor.png")
        end
      end
    end
    route.step(approach(approachFrame+i,x,y))
  end
  csv(status,"Complete",emu.framecount(),count)
end
local ok,err=xpcall(main,debug.traceback)
if not ok then status:write("Error "..err.."\n") end
status:close() trace:close() frames:close()
if draws then draws:close() end
if particles then particles:close() end
if components then components:close() end
client.exit()
