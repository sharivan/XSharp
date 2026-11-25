-- X2 USA: native intro scene publisher and type10/sub14 ambient particles.
-- Fresh New Game or a natively initialized bike state. No stage/position/camera/palette writes.
local out,state,captureScreenshots=...
assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")assert(not movie.isloaded())
local function r(a)return memory.read_u8(a,"WRAM")end local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local function open(name,header)local f=assert(io.open(out.."/"..name..".csv","w"))f:write(header.."\n")return f end
local scene=open("scene","frame,pc,slot,id,subtype,mode,state,step,before,value,x,y,vx,upward,playerX,playerY,cameraX,cameraY")
local particles=open("ambient","life,frame,slot,mode,state,x,y,vx,upward,remaining,flags,pose,anim,drawRequest,cx,cy")
local cleanup=open("ambient-cleanup","life,frame,slot")
local active={}local draws={}local count=0 local samples=0
for _,site in ipairs({0x2AF5E3,0x2AF6B8})do
 event.on_bus_exec(function()
  local d=emu.getregister("D")local value=site==0x2AF5E3 and 0 or emu.getregister("A")&255
  scene:write(table.concat({emu.framecount()+1,site,d,r(d+10),r(d+11),r(d+1),r(d+2),r(d+3),r(0x1F53),value,t(d+4),t(d+7),w(d+0x1A),w(d+0x1C),w(0x9DD),w(0x9E0),w(0x1E5D),w(0x1E60)},",").."\n")
 end,site,"Cannon native intro scene publisher "..site,"System Bus")
end
event.on_bus_exec(function()
 local d=emu.getregister("D")
 if d>=0x1818 and d<=0x1CF8 and r(d)>0 and r(d+10)==0x10 and r(d+11)==0x14 and r(d+2)==0x10 and r(d+1)==0 then
  count=count+1 active[d]={life=count}
  if count==1 then
   local f=assert(io.open(out.."/ambient-palette.bin","wb"))
   for i=0,31 do f:write(string.char(memory.read_u8(0x140+i,"CGRAM")))end f:close()
   local v=assert(io.open(out.."/ambient-vram.bin","wb"))
   for i=0,65535 do v:write(string.char(memory.read_u8(i,"VRAM")))end v:close()
   local g=assert(io.open(out.."/ambient-graphics.csv","w"))
   g:write("frame,slot,graphicsOffset,graphicsFlags,entityFlags\n")
   g:write(table.concat({emu.framecount()+1,d,r(0x1820A),r(0x1830A),r(d+0x11)},",").."\n")g:close()
  end
 end
end,0x03EAC3,"Cannon ambient initializer","System Bus")
event.on_bus_exec(function()
 local d=emu.getregister("D")if active[d]then draws[d]=true active[d].cx=w(0x1E5D)active[d].cy=w(0x1E60)end
end,0x03EBD3,"Cannon ambient draw","System Bus")
client.SetSoundOn(false)client.speedmode(800)client.unpause()
if state then assert(savestate.load(state,true))else
 local ready=false
 for i=1,4000 do
  if r(0xD1)==4 and r(0xD2)==4 and r(0x1FAD)==0 and r(0x9D9)==2 and (r(0x9FF)&127)>0 then ready=true break end
  joypad.set({Start=i%90<2},1)emu.frameadvance()
 end
 assert(ready,"Native New Game did not reach stage00")
 for i=1,200 do joypad.set({},1)emu.frameadvance()end
end
assert(r(0x1FAD)==0,"Expected native introductory stage")local old=r(0xA43)
for i=1,1000 do
 draws={}memory.write_u8(0xA43,60,"WRAM")joypad.set({Y=i>=700 and i%70<45},1)emu.frameadvance()
 for d,context in pairs(active)do
  if r(d)==0 or r(d+10)~=0x10 then cleanup:write(table.concat({context.life,emu.framecount(),d},",").."\n")active[d]=nil
  else particles:write(table.concat({context.life,emu.framecount(),d,r(d+1),r(d+2),t(d+4),t(d+7),w(d+0x1A),w(d+0x1C),r(d+0x13),r(d+0xF),r(d+0x17),w(d+0x14),draws[d]and 1 or 0,context.cx or w(0x1E5D),context.cy or w(0x1E60)},",").."\n")end
 end
 if captureScreenshots and count>0 and samples<40 then
  client.screenshot(out.."/ambient-frame-"..emu.framecount()..".png")samples=samples+1
 end
 if i%120==0 then scene:flush()particles:flush()cleanup:flush()end
end
memory.write_u8(0xA43,old,"WRAM")scene:close()particles:close()cleanup:close()
assert(count>0,"No native introductory ambient particles observed")client.exit()
