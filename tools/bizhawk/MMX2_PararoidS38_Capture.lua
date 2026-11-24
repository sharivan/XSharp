local out, checkpoint = ...
local status=assert(io.open(out.."/boot.txt","w"))
local trace=assert(io.open(out.."/trace.csv","w"))
local frames=assert(io.open(out.."/frames.csv","w"))
local function csv(file,...)
  file:write(table.concat({...},",").."\n")
end
local function r8(a) return memory.read_u8(a,"WRAM") end
local function r16(a) return memory.read_u16_le(a,"WRAM") end
local function r24(a) return memory.read_u24_le(a,"WRAM") end
local function w8(a,v) memory.write_u8(a,v,"WRAM") end
local function w24(a,v) memory.write_u24_le(a,v,"WRAM") end
local function level(n) return r8(0xD1)==4 and r8(0xD2)==4 and r8(0x9D9)==2 and r8(0x1FAD)==n end
local function step(start, right, left, jump, shot)
  joypad.set({Start=start,Right=right,Left=left,B=jump,Y=shot},1)
  emu.frameadvance()
end
local function log(file, frame, pc, slot, a)
  csv(file,frame,r8(0x9CC),pc,slot,r8(slot+0x0A),r8(slot+0x0B),r8(slot+1),r8(slot+2),r8(slot+3),r24(slot+4),r24(slot+7),
    r16(slot+0x1A),r16(slot+0x1C),r8(slot+0x27),r8(slot+0x0F),r8(slot+0x11),r8(slot+0x33),r8(slot+0x36),r8(slot+0x39),
    r8(slot+0x3B),r16(slot+0x3C),r8(slot+0x13),r16(slot+0x14),r8(slot+0x17),
    r24(0x9DC),r24(0x9DF),r16(0x1E5D),r16(0x1E60),a)
end
local function main()
  assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")
  client.SetSoundOn(false)
  client.unpause()
  for i=1,1800 do
    step(i%120<4,false,false,false,false)
    if level(0) then break end
  end
  assert(level(0))
  for _=1,504 do step(false,false,false,false,false) end
  w8(0x1FAD,1) w8(0x1FB4,checkpoint) w8(0x1FB3,2) w8(0xD2,6) w8(0xD6,1)
  for _=1,900 do
    step(false,false,false,false,false)
    if level(1) then break end
  end
  assert(level(1))
  local head="frame,tick,pc,slot,id,subtype,phase,state,substate,x,y,vx,vy,hp,flags,render,gate,timer,hop,schedule,link,animTimer,animScript,pose,playerX,playerY,camX,camY,a\n"
  trace:write(head) frames:write(head)
  for _,site in ipairs({0x01C31A,0x01C395,0x01C3DF,0x01C422,0x01C823,0x01C834,0x01C866,0x01C870,0x01C8AD,0x01C96F,0x01C981}) do
    event.on_bus_exec(function()
      local slot=emu.getregister("D")
      if r8(slot+0x0A)==0x12 then log(trace,emu.framecount()+1,string.format("%06X",site),slot,emu.getregister("A") & 255) end
    end,site,"Pararoid S-38","System Bus")
  end
  csv(status,"Checkpoint",emu.framecount(),r16(0x9DD),r16(0x9E0))
  status:flush()
  if checkpoint==1 then
    for i=1,60 do
      w24(0x9DC,2890*256)
      w24(0x9DF,351*256)
      step(false,false,false,false,false)
    end
  end
  if checkpoint==3 then
    -- Controlled approach to the second placement behind the vertical passage.
    for i=1,45 do
      w24(0x9DC,3864*256)
      w24(0x9DF,(1550+i*7)*256)
      step(false,false,false,false,false)
    end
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
    local right=checkpoint==1 and x<2880
    local left=checkpoint==3 and x>3860
    step(false,right,left,(right or left) and i%58<24,i%22<10)
  end
  csv(status,"Complete",emu.framecount(),count)
end
local ok,err=xpcall(main,debug.traceback)
if not ok then status:write("Error "..err.."\n") end
status:close() trace:close() frames:close()
client.exit()