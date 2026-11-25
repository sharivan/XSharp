-- X2 USA: observe small type0D from the natively initialized introductory encounter.
local out,state=...
assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")assert(not movie.isloaded())
client.SetSoundOn(false)client.speedmode(800)client.unpause()assert(savestate.load(state,true))
local function r(a)return memory.read_u8(a,"WRAM")end local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local active={}local draws={}local count=0
local f=assert(io.open(out.."/trails.csv","w"))f:write("life,frame,slot,mode,x,y,remaining,flags,pose,anim,facing,cx,cy,drawRequest\n")
local cleanup=assert(io.open(out.."/trail-cleanup.csv","w"))cleanup:write("life,frame,slot\n")
event.on_bus_exec(function()
 local d=emu.getregister("D")
 if d>=0x1818 and d<=0x1CF8 and r(d)>0 and r(d+10)==0x0D and r(d+1)==0 then count=count+1 active[d]={life=count}end
end,0x01EC32,"Cannon firing effect initializer","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D")if active[d]then draws[d]=true active[d].cx=w(0x1E5D)active[d].cy=w(0x1E60)end
end,0x01EC54,"Cannon firing effect draw request","System Bus")
local old=r(0xA43)
for i=1,1000 do
 draws={}memory.write_u8(0xA43,60,"WRAM")joypad.set({Y=i>=700 and i%70<45},1)emu.frameadvance()
 for d,context in pairs(active)do
  if r(d)==0 or r(d+10)~=0x0D then cleanup:write(table.concat({context.life,emu.framecount(),d},",").."\n")active[d]=nil
  else f:write(table.concat({context.life,emu.framecount(),d,r(d+1),t(d+4),t(d+7),r(d+0x13),r(d+0xF),r(d+0x17),w(d+0x14),r(d+0x11),context.cx or w(0x1E5D),context.cy or w(0x1E60),draws[d]and 1 or 0},",").."\n")end
 end
 if i%120==0 then f:flush()cleanup:flush()end
end
memory.write_u8(0xA43,old,"WRAM")f:close()cleanup:close()assert(count>0,"Did not observe native Cannon Driver firing smoke")client.exit()
