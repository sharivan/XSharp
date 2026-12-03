-- X1 USA449A...: native Stage Select, then native stage/checkpoint initialization.
-- Fresh-boot preparation marks only the introductory stage as completed at the
-- original809539 decision or the initialized Stage Select frame boundary.
-- No stage/position/camera/palette writes are used.
local route={}
local revision="449A00631208FBCC8D58209E66D0D488674B7FB1"
local function r(a)return memory.read_u8(a,"WRAM")end
function route.step(pad)joypad.set(pad or{},1)emu.frameadvance()end
local function tap(button)
 for i=1,2 do route.step({[button]=true})end
 for i=1,8 do route.step()end
end
function route.menuReady()
 return r(0xD1)==2 and r(0xD2)==0 and r(0xD3)==1 and r(0x1E49)==4
end
function route.ready(stage)
 return r(0xD1)==2 and r(0xD2)==4 and r(0xD3)==4 and r(0x1F7A)==stage and r(0xBA9)==2 and(r(0xBCF)&127)>0
end
function route.prepareStageSelect(out)
 assert(gameinfo.getromhash():upper()==revision,"Expected original USA449A... ROM, not Rev1")
 assert(not movie.isloaded()and emu.framecount()<2,"Prepare Stage Select on a fresh private boot")
 local writes=0
 local function prepareIntroCompletion(pc,allowWaiting)
  if writes==0 and r(0xD1)==2 and r(0xD2)==0 and(r(0xD3)==0 or allowWaiting and r(0xD3)==1)then
   assert(r(0x1F9B)==0,"Unexpected prior introductory completion state")
   memory.write_u8(0x1F9B,1,"WRAM")writes=writes+1
   local f=assert(io.open(out.."/stage-select-setup.csv","w"))
   f:write("frame,pc,address,before,value,method,phase\n"..table.concat({emu.framecount()+1,pc,0x1F9B,0,1,allowWaiting and"frame-boundary"or"instruction",r(0xD3)},",").."\n")f:close()
  end
 end
 -- Cores may report the canonical LoROM bank or its low-bank CPU mirror.
 -- Both reach the same reviewed instruction; the one-write guard is shared.
 event.on_bus_exec(function()prepareIntroCompletion(0x809539,false)end,0x809539,"X1 native Stage Select progression setup","System Bus")
 event.on_bus_exec(function()prepareIntroCompletion(0x009539,false)end,0x009539,"X1 native Stage Select progression setup mirror","System Bus")
 for i=1,4000 do
  -- New-game initialization clears1F9B before assigning D1=02/D2=00.
  -- The first Stage Select task sets D3=01, waits for its native transfers,
  -- then reads1F9B at809562. Snes9x can use that frame boundary without a
  -- CPU execution callback; scene/menu/position/palette bytes are untouched.
  prepareIntroCompletion(0,true)
  if route.menuReady()then
   assert(writes==1,"Native Stage Select did not use the reviewed setup")
   savestate.save(out.."/stage-select.State",true)
   client.screenshot(out.."/stage-select.png")return
  end
  route.step({Start=i%90<2})
 end
 error(string.format("Stage Select did not initialize: D1/D2/D3=%02X/%02X/%02X, menu=%02X, writes=%d",r(0xD1),r(0xD2),r(0xD3),r(0x1E49),writes))
end
function route.selectStage(out,stage)
 assert(gameinfo.getromhash():upper()==revision and not movie.isloaded())
 assert(math.type(stage)=="integer"and stage>=1 and stage<=8)
 assert(route.menuReady(),"Start from the initialized native Stage Select")
 -- Explore cursor movement with native button inputs and same-ROM snapshots.
 -- No write to the menu cursor or selected-stage byte is needed.
 local first=r(0x1E65)local queue={{cursor=first}}local seen={[first]=true}local head=1
 savestate.save(out.."/menu-"..first..".State",true)
 local log=assert(io.open(out.."/menu-route.csv","w"))log:write("from,button,to\n")
 local found=false
 while head<=#queue do
  local node=queue[head]head=head+1
  assert(savestate.load(out.."/menu-"..node.cursor..".State",true))
  if node.cursor==stage then found=true break end
  for _,button in ipairs({"Up","Down","Left","Right"})do
   assert(savestate.load(out.."/menu-"..node.cursor..".State",true))tap(button)
   assert(route.menuReady(),"Directional input left Stage Select")
   local cursor=r(0x1E65)log:write(table.concat({node.cursor,button,cursor},",").."\n")log:flush()
   if not seen[cursor]then
    seen[cursor]=true savestate.save(out.."/menu-"..cursor..".State",true)
    queue[#queue+1]={cursor=cursor}
   end
  end
 end
 log:close()assert(found,"Could not reach the requested stage through native menu inputs")
 tap("Start")if route.menuReady()then tap("B")end
 for i=1,2400 do
  if route.ready(stage)then
   for j=1,150 do route.step()end
   assert(route.ready(stage),"Stage spawn did not remain valid")
   savestate.save(out.."/stage-ready.State",true)client.screenshot(out.."/stage-ready.png")return
  end
  route.step()
 end
 error(string.format("Native stage did not load: expected%02X, got%02X, D1/D2/D3=%02X/%02X/%02X, player=%02X/%02X",stage,r(0x1F7A),r(0xD1),r(0xD2),r(0xD3),r(0xBA9),r(0xBAA)))
end
return route
