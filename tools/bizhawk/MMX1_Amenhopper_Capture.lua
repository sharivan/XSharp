-- X1 USA449A... stage2, loaded through MMX1_StageRoute's native Stage Select.
-- Approach through ordinary Right/B inputs; stop when the first Amenhopper runs.
-- Only player invulnerability C13 is held60/restored; no stage/position/camera/palette writes.
local out,state=...
assert(gameinfo.getromhash():upper()=="449A00631208FBCC8D58209E66D0D488674B7FB1")assert(not movie.isloaded())
local function r(a)return memory.read_u8(a,"WRAM")end local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local function file(name,header)local f=assert(io.open(out.."/"..name..".csv","w"))f:write(header.."\n")return f end
local actors=file("actors","frame,slot,mode,step,x,y,vx,upward,gravity,drag,hp,wait,dropClock,anchor,jumped,airborne,anim,remaining,pose,flags,resourceFlags,tick,water,playerX,cx,cy")
local contexts=file("contexts","frame,slot,mode,playerX,water")
local terrainInput=file("terrain-inputs","frame,slot,x,y,vx,upward,gravity,airborne")
local terrainResult=file("terrain-results","frame,slot,x,y,contact,below,airborne")
local randoms=file("random","frame,slot,value,seed")
local allocations=file("allocations","frame,owner,kind,success,target,x,y")
local children=file("child-entries","frame,pc,slot,id,subtype,mode,bank")
local cues=file("cues","frame,slot,id,command")
local transit=file("transit","frame,x,y,cameraX,cameraY,mode,sub,loop,stage,checkpoint,hp")
local first=nil local childOwners={}
local function parent()return first and emu.getregister("D")==first end
event.on_bus_exec(function()
 local d=emu.getregister("D")
 if not first then
  first=d local f=assert(io.open(out.."/registers.txt","w"))
  for k,v in pairs(emu.getregisters())do f:write(k.."="..tostring(v).."\n")end f:close()
 end
 if d==first then contexts:write(table.concat({emu.framecount()+1,d,r(d+1),w(0xBAD),r(0x1F2D)},",").."\n")contexts:flush()end
end,0x82AAD0,"Amenhopper body context","System Bus")
for _,site in ipairs({0x82AB6C,0x82AC8C,0x82ACD7,0x82ADA3})do
 event.on_bus_exec(function()
  if not parent()then return end local d=first
  terrainInput:write(table.concat({emu.framecount()+1,d,t(d+4),t(d+7),w(d+0x1A),w(d+0x1C),r(d+0x1E),r(d+0x2F)},",").."\n")terrainInput:flush()
 end,site,"Amenhopper terrain input "..site,"System Bus")
end
for _,site in ipairs({0x82AB70,0x82AC90,0x82ACDB,0x82ADA7})do
 event.on_bus_exec(function()
  if not parent()then return end local d=first
  terrainResult:write(table.concat({emu.framecount()+1,d,t(d+4),t(d+7),r(d+0x2B),r(d+0x2E),r(d+0x2F)},",").."\n")terrainResult:flush()
 end,site,"Amenhopper terrain result "..site,"System Bus")
end
event.on_bus_exec(function()
 if parent()then randoms:write(table.concat({emu.framecount()+1,first,emu.getregister("A")&65535,w(0xBA6)},",").."\n")randoms:flush()end
end,0x82ADEE,"Amenhopper drop RNG return","System Bus")
for _,entry in ipairs({{0x82ABC9,1},{0x82ADF8,2}})do
 local site,kind=entry[1],entry[2]
 event.on_bus_exec(function()
  if not parent()then return end
  local success=(emu.getregister("P")&2)~=0 local target=emu.getregister("X")
  allocations:write(table.concat({emu.framecount()+1,first,kind,success and 1 or 0,target,w(first+5),kind==1 and w(0)or w(first+8)},",").."\n")allocations:flush()
  if success then childOwners[target]=first end
 end,site,"Amenhopper effect allocation "..kind,"System Bus")
end
event.on_bus_exec(function()
 local d=emu.getregister("D")
 if childOwners[d]then
  children:write(table.concat({emu.framecount()+1,0x828D97,d,r(d+10),r(d+11),r(d+1),emu.getregister("B")},",").."\n")children:flush()
 end
end,0x828D97,"Amenhopper candidate child dispatcher","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D")if d==first or childOwners[d]then
  cues:write(table.concat({emu.framecount()+1,d,r(d+10),emu.getregister("A")&255},",").."\n")cues:flush()
 end
end,0x8088A2,"Amenhopper native sound queue","System Bus")
client.SetSoundOn(false)client.speedmode(800)client.unpause()assert(savestate.load(state,true))
assert(r(0xD1)==2 and r(0xD2)==4 and r(0xD3)==4 and r(0x1F7A)==2,"Expected initialized stage2 gameplay")
local old=r(0xC13)local records=0
for i=1,4000 do
 memory.write_u8(0xC13,60,"WRAM")
 if i%30==1 then transit:write(table.concat({emu.framecount(),w(0xBAD),w(0xBB0),w(0x1E4D),w(0x1E50),r(0xD1),r(0xD2),r(0xD3),r(0x1F7A),r(0x1F81),r(0xBCF)},",").."\n")transit:flush()end
 if first and r(first)>0 and r(first+10)==32 then
  if records==0 then savestate.save(out.."/first.State",true)client.screenshot(out.."/first.png")end
  actors:write(table.concat({emu.framecount(),first,r(first+1),r(first+2),t(first+4),t(first+7),w(first+0x1A),w(first+0x1C),r(first+0x1E),r(first+0x1F),r(first+0x27),r(first+0x34),r(first+0x35),w(first+0x36),r(first+0x38),r(first+0x2F),w(first+0x14),r(first+0x13),r(first+0x17),r(first+0xF),r(first+0x11),r(0xB9C),r(0x1F2D),w(0xBAD),w(0x1E4D),w(0x1E50)},",").."\n")actors:flush()
  records=records+1 if records==1800 then break end
 end
 joypad.set(first and{}or{Right=true,B=i%65<35},1)emu.frameadvance()
 assert(r(0x1F7A)==2 and(r(0xBCF)&127)>0,"Approach left the stage or lost the player")
end
memory.write_u8(0xC13,old,"WRAM")
for _,f in ipairs({actors,contexts,terrainInput,terrainResult,randoms,allocations,children,cues,transit})do f:close()end
assert(records==1800,"Did not capture the requested native body interval")client.screenshot(out.."/final.png")client.exit()
