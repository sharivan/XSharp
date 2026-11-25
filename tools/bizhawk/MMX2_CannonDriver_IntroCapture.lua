-- X2 USA stage 00: native New Game, or its saved state during the bike intro.
-- No stage/position/camera/palette writes or no-clip transit are used.
local out,state=...
assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")
assert(not movie.isloaded())
local function r(a)return memory.read_u8(a,"WRAM")end
local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local function rom(a)return memory.read_u8((a>>16&127)*32768+(a&32767),"CARTROM")end
local function open(name,header)local f=assert(io.open(out.."/"..name..".csv","w"))f:write(header.."\n")return f end
local actors=open("actors","frame,slot,mode,state,step,x,y,vx,upward,gravity,hp,timer,heavyCount,heavyTimer,anim,remaining,pose,flags,facing,tick,scene")
local events=open("events","frame,slot,kind,value,x,y")
local contexts=open("contexts","frame,slot,tick,scene")
local floors=open("floors","frame,slot,x,y,contact")
local floorInputs=open("floor-inputs","frame,slot,x,y,previousX,previousY,upward,flags,airborne,collider,centerX,centerY,halfWidth,halfHeight,inset")
local floorProbes=open("floor-probes","frame,slot,phase,x,y,terrain")
local floorActor,floorPhase=nil,0
local allocations=open("allocations","frame,owner,id,success")
local cleanup=open("cleanup","frame,slot,owner,id")
local cues=open("cues","frame,slot,id,command")
local function body(d)return d>=0xD18 and d<=0x1098 and r(d)>0 and r(d+10)==12 and r(d+11)==0 end
local function recordEvent(kind,value,x,y)local d=emu.getregister("D") if body(d) and r(d+1)==2 then events:write(table.concat({emu.framecount()+1,d,kind,value,x or 0,y or 0},",").."\n")end end
for _,entry in ipairs({{0x03B5D4,1},{0x03B5F9,2},{0x03B60A,3},{0x03B617,4},{0x08E119,5},{0x08E131,6},{0x08E148,7},{0x08E161,8},{0x08E0C7,9},{0x038DDE,10},{0x08DFA9,11}})do
 local site,kind=entry[1],entry[2]
 event.on_bus_exec(function()
  local d=emu.getregister("D") if not body(d) or r(d+1)~=2 then return end
  local value=0 local x,y=0,0
  if kind==1 or kind==9 or kind==10 then value=(emu.getregister("P")&2)~=0 and 1 or 0
  elseif kind==2 or kind==3 or kind==5 or kind==6 or kind==7 then value=emu.getregister("A")&65535
  elseif kind==11 then value=emu.getregister("A")&255 end
  if kind==4 then local target=emu.getregister("X")x=w(target+5)y=w(target+8)
  elseif kind==8 then x=w(0)y=w(2)
  elseif kind==10 then x=r(d+0x1F)+0x8B end
  recordEvent(kind,value,x,y)
 end,site,"Cannon intro event "..kind,"System Bus")
end

event.on_bus_exec(function()
 local d=emu.getregister("D") if body(d) then contexts:write(table.concat({emu.framecount()+1,d,r(0x9CC),r(0x1F53)},",").."\n")end
end,0x038D9C,"Cannon intro input context","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D") if body(d) then floors:write(table.concat({emu.framecount()+1,d,t(d+4),t(d+7),r(d+0x2B)},",").."\n")end
 floorActor=nil
end,0x038E44,"Cannon intro floor return","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D") if not body(d) then return end
 floorActor=d floorPhase=0 local collider=w(d+0x20)
 floorInputs:write(table.concat({emu.framecount()+1,d,t(d+4),t(d+7),w(d+0x22),w(d+0x24),w(d+0x1C),r(d+0x11),r(d+0x2F),collider,
  rom(0x060000+collider+5),rom(0x060000+collider+6),rom(0x060000+collider+7),rom(0x060000+collider+8),rom(0x060000+collider+9)},",").."\n")
 floorInputs:flush()
end,0x08CD5E,"Cannon intro terrain input","System Bus")
for _,entry in ipairs({{0x08CEB5,1},{0x08D00E,2},{0x08D14E,3}})do
 local site,phase=entry[1],entry[2]
 event.on_bus_exec(function()if floorActor then floorPhase=phase end end,site,"Cannon terrain phase "..phase,"System Bus")
end
event.on_bus_exec(function()
 if not floorActor then return end
 floorProbes:write(table.concat({emu.framecount()+1,floorActor,floorPhase,w(0),w(2),emu.getregister("A")&255},",").."\n")floorProbes:flush()
end,0x08CBC9,"Cannon intro terrain query result","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D") if body(d) then allocations:write(table.concat({emu.framecount()+1,d,1,(emu.getregister("P")&2)~=0 and 1 or 0},",").."\n")end
end,0x038E87,"Cannon intro heavy allocation","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D") cleanup:write(table.concat({emu.framecount()+1,d,w(d+0x37),1},",").."\n")
end,0x02D744,"Cannon intro heavy cleanup","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D") if body(d) or d>=0x1318 and d<=0x14D8 and r(d+10)==1 then
 cues:write(table.concat({emu.framecount()+1,d,r(d+10),emu.getregister("A")&255},",").."\n")end
end,0x00851E,"Cannon intro cues","System Bus")
client.SetSoundOn(false)client.speedmode(800)client.unpause()
if state then
 assert(savestate.load(state,true))
else
 assert(emu.framecount()<2,"Start on a fresh ROM boot, or supply a native intro state")
 local ready=false
 for i=1,4000 do
  if r(0xD1)==4 and r(0xD2)==4 and r(0x1FAD)==0 and r(0x9D9)==2 and (r(0x9FF)&127)>0 then ready=true break end
  joypad.set({Start=i%90<2},1)emu.frameadvance()
 end
 assert(ready,"Native new-game path did not reach introductory stage")
 for i=1,200 do joypad.set({},1)emu.frameadvance()end
end
assert(r(0x1FAD)==0 and r(0xD1)==4,"Expected natively initialized introductory stage")
local oldInvulnerability=r(0xA43)local records=0
for i=1,1000 do
 for d=0xD18,0x1098,64 do
  if body(d) then
   records=records+1
   actors:write(table.concat({emu.framecount(),d,r(d+1),r(d+2),r(d+0x3D),t(d+4),t(d+7),w(d+0x1A),w(d+0x1C),r(d+0x1E),r(d+0x27),r(d+0x1F),r(d+0x3B),r(d+0x3C),w(d+0x14),r(d+0x13),r(d+0x17),r(d+0xF),r(d+0x11),r(0x9CC),r(0x1F53)},",").."\n")
  end
 end
 -- Protect X after the original bike sequence. No actor state is forced.
 memory.write_u8(0xA43,60,"WRAM")
 joypad.set({Y=i>=700 and i%70<45},1)emu.frameadvance()
 if i%120==0 then actors:flush()events:flush()contexts:flush()floors:flush()allocations:flush()cleanup:flush()cues:flush()end
end
memory.write_u8(0xA43,oldInvulnerability,"WRAM")
actors:close()events:close()contexts:close()floors:close()floorInputs:close()floorProbes:close()allocations:close()cleanup:close()cues:close()
client.screenshot(out.."/final.png")assert(records>0,"Did not reach native introductory Cannon Driver")client.exit()
