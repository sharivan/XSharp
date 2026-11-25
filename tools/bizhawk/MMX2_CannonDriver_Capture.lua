-- X2 USA: initialized Stage Select/checkpoint route. Optional debug transit is
-- explicit evidence context; it must not be described as an ordinary-input route.
local out,stageSelectState,checkpoint,debugTransit,probe=...
checkpoint=checkpoint or 3
assert(probe==nil or probe=="light" or probe=="selectors","Expected no probe or an explicit light/selectors probe")
assert(type(out)=="string" and type(stageSelectState)=="string","Supply output directory and Stage Select state")
local folder=assert(debug.getinfo(1,"S").source:sub(2):match("^(.*[/\\])"))
local route=assert(loadfile(folder.."MMX2_StageRoute.lua"))()
local r=function(a)return memory.read_u8(a,"WRAM")end
local w=function(a)return memory.read_u16_le(a,"WRAM")end
local t=function(a)return memory.read_u24_le(a,"WRAM")end
client.SetSoundOn(false) client.unpause()
local actors=assert(io.open(out.."/actors.csv","w"))
actors:write("frame,pool,slot,id,subtype,mode,state,step,x,y,vx,vy,gravity,hp,anim,timer,pose,flags,facing,contact,tick,f33,f34,f35,f36,f37,f38,f39,f3a,f3b,f3c,f3d,f3e,owner,px,py,cx,cy,seed\n")
local cues=assert(io.open(out.."/cues.csv","w")) cues:write("frame,slot,id,command\n")
local allocations=assert(io.open(out.."/allocations.csv","w")) allocations:write("frame,owner,id,success\n")
for _,entry in ipairs({{0x038F0E,1},{0x038F95,2}})do
 local site,id=entry[1],entry[2]
 event.on_bus_exec(function() allocations:write(table.concat({emu.framecount()+1,emu.getregister("D"),id,(emu.getregister("P")&2)~=0 and 1 or 0},",").."\n")end,site,"Cannon allocation "..id,"System Bus")
end
local cleanup=assert(io.open(out.."/cleanup.csv","w")) cleanup:write("frame,slot,owner,id\n")
local services=assert(io.open(out.."/services.csv","w")) services:write("frame,slot,service,value,px,py\n")
event.on_bus_exec(function()
 local d=emu.getregister("D")
 services:write(table.concat({emu.framecount()+1,d,10,r(0x9CC),w(0x9DD),w(0x9E0)},",").."\n")
end,0x038FC1,"Cannon pursuit context","System Bus")
local probes=assert(io.open(out.."/probe.csv","w"))probes:write("frame,slot,offset,before,after\n")
local death=assert(io.open(out.."/death.csv","w"))
death:write("frame,slot,tick,state,x,y,timer,fade,step\n")
local deathEvents=assert(io.open(out.."/death-events.csv","w"))
deathEvents:write("frame,slot,kind,value,x,y\n")
for _,entry in ipairs({{0x08E119,1},{0x08E131,2},{0x08E148,3},{0x08E161,4},{0x00D834,5},{0x039035,6},{0x08E0C7,7}})do
 local site,kind=entry[1],entry[2]
 event.on_bus_exec(function()
  local d=emu.getregister("D")
  if d>=0xD18 and d<=0x1098 and r(d)>0 and r(d+10)==12 and r(d+1)==4 then
   local value=kind<=3 and (emu.getregister("A")&65535) or
    kind==7 and ((emu.getregister("P")&2)~=0 and 1 or 0) or 0
   deathEvents:write(table.concat({emu.framecount()+1,d,kind,value,w(0),w(2)},",").."\n")
  end
 end,site,"Cannon death observation "..kind,"System Bus")
end
-- Observe helper returns at their callers. These are comparison inputs, not
-- trajectory corrections inferred from the recorded resulting projectile state.
for _,entry in ipairs({{0x02D6B0,1},{0x02D6F0,2},{0x02D682,3},{0x02D688,4},{0x02D68E,5}})do
 local site,kind=entry[1],entry[2]
 event.on_bus_exec(function()
  local d=emu.getregister("D")
  if d>=0x1318 and d<=0x14D8 and r(d+10)==1 then
   local p=emu.getregister("P")
   local value=kind==2 and (emu.getregister("A")&255) or
    kind==1 and ((p&2)~=0 and 1 or 0) or kind==5 and ((p&1)~=0 and 1 or 0) or ((p&2)==0 and 1 or 0)
   services:write(table.concat({emu.framecount()+1,d,kind,value,w(0x9DD),w(0x9E0)},",").."\n")
  end
 end,site,"Cannon heavy helper "..kind,"System Bus")
end
for _,entry in ipairs({{0x04CC87,6},{0x04CCC0,7},{0x04CCC8,8},{0x04CC81,9}})do
 local site,kind=entry[1],entry[2]
 event.on_bus_exec(function()
  local d=emu.getregister("D")
  if d>=0x1318 and d<=0x14D8 and r(d+10)==2 then
   local p=emu.getregister("P")
   local value=(kind==6 or kind==7) and (emu.getregister("A")&255) or
    kind==9 and ((p&1)~=0 and 1 or 0) or ((p&2)==0 and 1 or 0)
   services:write(table.concat({emu.framecount()+1,d,kind,value,w(0x9DD),w(0x9E0)},",").."\n")
  end
 end,site,"Cannon light helper "..kind,"System Bus")
end
for _,entry in ipairs({{0x02D744,1},{0x04CCFC,2}})do
 local site,id=entry[1],entry[2]
 event.on_bus_exec(function()local d=emu.getregister("D") cleanup:write(table.concat({emu.framecount()+1,d,w(d+0x37),id},",").."\n")end,site,"Cannon cleanup "..id,"System Bus")
end
event.on_bus_exec(function()
 local d=emu.getregister("D")
 if d>=0xD18 and d<=0x14D8 and (r(d+10)==12 or d>=0x1318 and (r(d+10)==1 or r(d+10)==2))then
  cues:write(table.concat({emu.framecount()+1,d,r(d+10),emu.getregister("A")&255},",").."\n")
 end
end,0x00851E,"Cannon Driver cues","System Bus")
route.selectStage(stageSelectState,1,{"Up"}) route.reloadCheckpoint(1,checkpoint)
-- Match the retained S-38 route: finish the checkpoint's native teleport first.
if checkpoint==3 then for _=1,95 do route.step()end end
client.screenshot(out.."/entry.png")
local debugTool
if debugTransit then
 debugTool=assert(loadfile(folder.."MMX2_Debug_BizHawk.lua"))({manual=true,noForm=true})
 debugTool.toggleNoClip()
end
local world=assert(io.open(out.."/world.csv","w")) world:write("frame,x,y,hp,stage,checkpoint,cx,cy\n")
local climbed=false
local climbTicks=0
local actorRecords=0
-- Follow the native corridors, not the diagonal through the intervening walls.
-- CP3 -> left ladder -> lower corridor -> S-38 arena -> palette/camera events
-- at 4224/1888 and 4448/1904 -> Cannon Driver. Matches the retained normal-input
-- S-38 approach; no camera, palette, sprite-loader or ROM state is forced here.
local waypoints={{4224,1695},{3384,1695},{3384,1903},{3904,1903},{4070,1903},{4224,1887},{4448,1903},{4528,1935},{4704,1935}}
local waypoint=1
local arenaComplete=false
local arenaStarted=false
local arenaReady=0
local arenaDefeated=false
local chassisRequested=false
local defeatWait=0
local arenaInvulnerability
local probeApplied=false
local probeInvulnerability
local probeFrame
local selectorPhase=0
local transit=assert(io.open(out.."/transit.csv","w"))
transit:write("frame,waypoint,noClip,arenaReady,defeated,parent,mode,state,step,hp\n")
for i=1,3200 do
 world:write(table.concat({emu.framecount(),w(0x9DD),w(0x9E0),r(0x9FF),r(0x1FAD),r(0x1FB4),w(0x1E5D),w(0x1E60)},",").."\n")
 for _,pool in ipairs({{0xD18,0x1098,"enemy"},{0x1318,0x14D8,"projectile"}})do
  for d=pool[1],pool[2],64 do local id=r(d+10)
   if r(d)>0 and (pool[3]=="enemy" and id==12 or pool[3]=="projectile" and (id==1 or id==2))then
    actorRecords=actorRecords+1
    actors:write(table.concat({emu.framecount(),pool[3],d,id,r(d+11),r(d+1),r(d+2),r(d+3),t(d+4),t(d+7),w(d+0x1A),w(d+0x1C),r(d+0x1E),r(d+0x27),w(d+0x14),r(d+0x13),r(d+0x17),r(d+0xF),r(d+0x11),r(d+0x2B),r(0x9CC),r(d+0x33),r(d+0x34),r(d+0x35),r(d+0x36),r(d+0x37),r(d+0x38),r(d+0x39),r(d+0x3A),r(d+0x3B),r(d+0x3C),r(d+0x3D),r(d+0x3E),w(d+0x37),w(0x9DD),w(0x9E0),w(0x1E5D),w(0x1E60),w(0x9D6)},",").."\n")
   end
  end
 end
 if i%120==0 then actors:flush()cues:flush()world:flush()allocations:flush()cleanup:flush()services:flush()end
 if i==650 or i==1000 then client.screenshot(out.."/frame"..i..".png")end
 local x=w(0x9DD)
 for d=0xD18,0x1098,64 do
  if r(d)>0 and r(d+10)==12 and r(d+1)==4 then
   death:write(table.concat({emu.framecount(),d,r(0x9CC),r(d+2),t(d+4),t(d+7),r(d+0x1F),r(d+0x38),r(d+0x3C)},",").."\n")
  end
 end
 if i%120==0 then death:flush()deathEvents:flush()end
 if probe=="light" or probe=="selectors" then
  for d=0xD18,0x1098,64 do
   if not probeApplied and r(d)>0 and r(d+10)==12 and r(d+1)==2 and r(d+0x27)==40 and r(d+0x3D)>=2 then
    local offset,value=probe=="light" and 0x35 or 0x36,probe=="light" and 4 or 2
    probes:write(table.concat({emu.framecount(),d,offset,r(d+offset),value},",").."\n")
    memory.write_u8(d+offset,value,"WRAM")probeInvulnerability=r(0xA43)probeApplied=true probeFrame=emu.framecount()
   end
  end
  if probeApplied then
   memory.write_u8(0xA43,60,"WRAM")
   if probe=="selectors" then
    local age=emu.framecount()-probeFrame
    local phase=age>=600 and 3 or age>=400 and 2 or age>=200 and 1 or 0
    if phase>selectorPhase then
     for d=0xD18,0x1098,64 do
      if r(d)>0 and r(d+10)==12 and r(d+1)==2 then
       local value=phase==1 and 4 or phase==2 and 6 or 2
       probes:write(table.concat({emu.framecount(),d,0x34,r(d+0x34),value},",").."\n")
       memory.write_u8(d+0x34,value,"WRAM")selectorPhase=phase break
      end
     end
    end
   end
  end
 end
 local parent=0
 for d=0xD18,0x1098,64 do if r(d)>0 and r(d+10)==0x12 then parent=d break end end
 transit:write(table.concat({emu.framecount(),waypoint,debugTool and debugTool.noClip and 1 or 0,arenaReady,arenaDefeated and 1 or 0,parent,parent>0 and r(parent+1) or 0,parent>0 and r(parent+2) or 0,parent>0 and r(parent+3) or 0,r(0x9FF)},",").."\n")
 if i%120==0 then transit:flush()end
 if debugTool and (debugTool.noClip or not arenaComplete) then
  local y=w(0x9E0)
  if waypoint==6 and not arenaComplete then
   -- Complete the native intro/handoff before requesting the parent's already
   -- investigated teardown. Killing an uninitialized chassis can strand its lock.
   if not arenaStarted then
    debugTool.toggleNoClip()arenaStarted=true arenaInvulnerability=r(0xA43)
    client.screenshot(out.."/arena.png")
   end
   -- Preserve ordinary player/cutscene logic during the arena handoff while
   -- retaining the debug transit's protection. Restore this byte before leaving.
   memory.write_u8(0xA43,60,"WRAM")
   for d=0xD18,0x1098,64 do
    if r(d)>0 and r(d+10)==0x12 and r(d+1)==2 and not arenaDefeated then
     arenaReady=arenaReady+1
     if arenaReady>=240 then
      local child=w(d+0x3C)
      if not chassisRequested and child>=0xD18 and child<=0x1098 and r(child)>0 and r(child+10)==0x14 then
       -- The second encounter owns a chassis/parts graph. Request its native
       -- destruction first; deleting only the head leaves live raw owner links.
       memory.write_u8(child+0x39,r(child+0x39)|1,"WRAM")chassisRequested=true
      end
      local linked=false
      for c=0xD18,0x1098,64 do if r(c)>0 and (r(c+10)==0x14 or r(c+10)==0x15)then linked=true break end end
      if chassisRequested and not linked then
       memory.write_u8(d+1,4,"WRAM")memory.write_u8(d+2,0,"WRAM")memory.write_u8(d+0x27,0,"WRAM")
       arenaDefeated=true defeatWait=220
      end
     end
    end
   end
   if arenaDefeated then
    if defeatWait>0 then defeatWait=defeatWait-1
    else arenaComplete=true memory.write_u8(0xA43,arenaInvulnerability,"WRAM")debugTool.toggleNoClip()end
   end
   route.step()
  elseif waypoint>#waypoints then debugTool.toggleNoClip() route.step()
  else
   local p=waypoints[waypoint]
   if math.abs(x-p[1])<=6 and math.abs(y-p[2])<=6 then waypoint=waypoint+1 route.step()
   elseif i%2==0 then
    -- Six-pixel debug steps with neutral frames average three pixels/update,
    -- leaving the native camera/resource queues time to follow the corridor.
    if math.abs(x-p[1])>6 then route.step({Left=x>p[1],Right=x<p[1]})
    else route.step({Up=y>p[2],Down=y<p[2]})end
   else route.step()end
  end
 else
 if checkpoint==3 and (climbTicks>0 or x>=4302) and not climbed then climbTicks=climbTicks+1 end
 if climbTicks>=850 then climbed=true end
 local target=climbed and 4620 or 4304
 route.step({Right=checkpoint==3 and x<target and (climbed or climbTicks==0),Left=checkpoint==4 and x>4848,
  Up=checkpoint==3 and not climbed and climbTicks>0,
  B=checkpoint==3 and climbed and x<4580 and i%60<15,
  Y=(climbed and x<4500 or i>2400) and i%70<45})
 end
end
actors:close()cues:close()world:close()allocations:close()cleanup:close()services:close()probes:close()transit:close()death:close()deathEvents:close()client.screenshot(out.."/final.png")
if probeInvulnerability then memory.write_u8(0xA43,probeInvulnerability,"WRAM")end
if debugTool then debugTool.shutdown()end
assert(actorRecords>0,"Navigation did not reach Cannon Driver; this is not a parity capture")
client.exit()
