-- X2 USA: observe the eight introductory pieces from a native bike-intro state.
local out,state=...
assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")assert(not movie.isloaded())
client.SetSoundOn(false)client.speedmode(800)client.unpause()assert(savestate.load(state,true))
local function r(a)return memory.read_u8(a,"WRAM")end local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local active={}local phase={}
local f=assert(io.open(out.."/fragments.csv","w"))
f:write("frame,slot,subtype,seed,cx,cy,x,y,vx,vy,counter,remaining,flags,pose,anim,parity,phaseRequest\n")
local cleanup=assert(io.open(out.."/fragment-cleanup.csv","w"))cleanup:write("frame,slot,cx,cy\n")
event.on_bus_exec(function()
 local d=emu.getregister("D")local subtype=r(d+11)
 if d>=0x1818 and d<=0x1CF8 and r(d)>0 and r(d+10)==0x2B and r(d+1)==0 and subtype>=0x8B and subtype<=0x92 then
 active[d]={subtype=subtype,seed=w(0x9D6)}
 end
end,0x01F068,"Cannon piece initializer","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D")if active[d]then active[d].cx=w(0x1E5D)active[d].cy=w(0x1E60)end
end,0x01F10C,"Cannon piece culling context","System Bus")
event.on_bus_exec(function()local d=emu.getregister("D")if active[d]then phase[d]=true end
end,0x01F134,"Cannon piece phase draw request","System Bus")
local old=r(0xA43)local records=0
for i=1,1000 do
 phase={}
 memory.write_u8(0xA43,60,"WRAM")joypad.set({Y=i>=700 and i%70<45},1)emu.frameadvance()
 for d,context in pairs(active)do
  local cx,cy=context.cx or w(0x1E5D),context.cy or w(0x1E60)
  if r(d)==0 or r(d+10)~=0x2B then cleanup:write(table.concat({emu.framecount(),d,cx,cy},",").."\n")active[d]=nil
  else records=records+1 f:write(table.concat({emu.framecount(),d,context.subtype,context.seed,cx,cy,t(d+4),t(d+7),w(d+0x1A),w(d+0x1C),r(d+0x10),r(d+0x13),r(d+0xF),r(d+0x17),w(d+0x14),r(d+0xB),phase[d]and 1 or 0},",").."\n")end
 end
 if i%120==0 then f:flush()cleanup:flush()end
end
memory.write_u8(0xA43,old,"WRAM")f:close()cleanup:close()assert(records>0,"Did not capture Cannon Driver pieces")client.exit()
