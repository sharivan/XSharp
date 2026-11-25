-- X2 USA: observe heavy projectile receiver/terrain fields after native New Game.
-- Supply a natively initialized bike-intro state; no position/stage/palette writes.
local out,state=...
assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")assert(not movie.isloaded())
local function r(a)return memory.read_u8(a,"WRAM")end
local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local f=assert(io.open(out.."/heavy-receivers.csv","w"))
f:write("frame,slot,site,x,y,offsetX,offsetY,collider,hp,damage,damageClass,disabled,visible,weapon,result\n")
local actors=assert(io.open(out.."/heavy-receiver-actors.csv","w"))
actors:write("life,frame,slot,mode,state,step,x,y,vx,timer,remaining,flags,pose,anim,collider,damage,disabled\n")
local active={}local count=0
for _,site in ipairs({0x02D670,0x02D6B0,0x02D6EC,0x02D6F0,0x02D67E,0x02D682,0x02D684,0x02D688,0x02D68E,0x02D692,0x02D739,0x08DA9B})do
 event.on_bus_exec(function()
  local d=emu.getregister("D")if d<0x1318 or d>0x14D8 or r(d)==0 or r(d+10)~=1 then return end
  local x=emu.getregister("X")
  if site==0x02D670 then count=count+1 active[d]=count end
  local result=site==0x02D68E and (emu.getregister("P")&1)or emu.getregister("A")&255
  if site==0x02D6B0 then result=(emu.getregister("P")&2)~=0 and 1 or 0 end
  f:write(table.concat({emu.framecount()+1,d,site,t(d+4),t(d+7),r(d+0x29),r(d+0x2A),w(d+0x20),r(d+0x27),r(d+0x26),r(d+0x28),r(d+0x30),r(d+0x0E),site==0x08DA9B and r(x+10)or -1,result},",").."\n")
 end,site,"Cannon heavy receiver "..site,"System Bus")
end
client.SetSoundOn(false)client.speedmode(800)client.unpause()assert(savestate.load(state,true))
local old=r(0xA43)
for i=1,1000 do
 memory.write_u8(0xA43,60,"WRAM")joypad.set({Y=i>=700 and i%70<45},1)emu.frameadvance()
 for d,life in pairs(active)do
  if r(d)==0 or r(d+10)~=1 then active[d]=nil
  else actors:write(table.concat({life,emu.framecount(),d,r(d+1),r(d+2),r(d+3),t(d+4),t(d+7),w(d+0x1A),r(d+0x39),r(d+0x13),r(d+0xF),r(d+0x17),w(d+0x14),w(d+0x20),r(d+0x26),r(d+0x30)},",").."\n")end
 end
 if i%120==0 then f:flush()actors:flush()end
end
memory.write_u8(0xA43,old,"WRAM")f:close()actors:close()assert(count==3,"Expected three naturally fired heavy projectiles")client.exit()
