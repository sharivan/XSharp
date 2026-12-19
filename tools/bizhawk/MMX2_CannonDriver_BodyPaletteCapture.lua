-- Add a read-only body/palette observer to the existing native intro capture.
-- Pass an explicit copy of MMX2_CannonDriver_IntroCapture.lua as argument3.
local out,state,controlCapture=...
assert(controlCapture,"Supply the existing introductory capture script")
-- Palette changes may need screenshots beyond the first 40 body images.
client.speedmode(100)
local function r(a)return memory.read_u8(a,"WRAM")end
local function w(a)return memory.read_u16_le(a,"WRAM")end
local function t(a)return memory.read_u24_le(a,"WRAM")end
local seen={}local images=0
local samples=assert(io.open(out.."/body-palettes.csv","w"))
samples:write("frame,slot,mode,step,flags,resourcePalette,pose,x,y,cameraX,cameraY\n")samples:flush()
local trace=assert(io.open(out.."/body-palette-trace.csv","w"))
trace:write("frame,slot,flags,resourcePalette,pose,x,y,cx,cy\n")trace:flush()
event.onframeend(function()
 for d=0xD18,0x1098,64 do
  if r(d)>0 and r(d+10)==12 and r(d+11)==0 and r(d+1)==2 then
   local flags=r(d+0x11)local palette=flags>>1&7
   trace:write(table.concat({emu.framecount(),d,flags,palette,r(d+0x17)&127,t(d+4),t(d+7),w(0x1E5D),w(0x1E60)},",").."\n")trace:flush()
   if images<40 then
    images=images+1 client.screenshot(out.."/body-frame-"..emu.framecount()..".png")
   end
   if not seen[palette]then
    seen[palette]=true
    samples:write(table.concat({emu.framecount(),d,r(d+1),r(d+0x3D),flags,palette,r(d+0x17)&127,t(d+4),t(d+7),w(0x1E5D),w(0x1E60)},",").."\n")samples:flush()
    local f=assert(io.open(out.."/body-palette-"..palette..".bin","wb"))
    for i=0,31 do f:write(string.char(memory.read_u8(0x100+palette*32+i,"CGRAM")))end f:close()
    client.screenshot(out.."/body-palette-"..palette..".png")
   end
  end
 end
end,"Cannon intro body palette observer")
assert(loadfile(controlCapture))(out,state)
