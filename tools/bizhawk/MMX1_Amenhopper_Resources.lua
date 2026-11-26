-- Passive narrow resource snapshot from the normal forest approach's first.State.
-- Run with output-directory and same-ROM state arguments; do not substitute a
-- Rev1 state or a scene reached by direct stage/player/camera/palette writes.
local out,state=...
assert(gameinfo.getromhash():upper()=="449A00631208FBCC8D58209E66D0D488674B7FB1")
assert(not movie.isloaded())assert(savestate.load(state,true))
local function r(a)return memory.read_u8(a,"WRAM")end
local function w(a)return memory.read_u16_le(a,"WRAM")end
assert(r(0xD1)==2 and r(0xD2)==4 and r(0xD3)==4 and r(0x1F7A)==2,"Expected native stage2 gameplay")
assert(r(0x18218)==0xE0 and r(0x18318)==0x29,"Unreviewed graphics18 VRAM binding")
local function dump(name,domain,address,size)
 local f=assert(io.open(out.."/"..name,"wb"))
 for i=0,size-1 do f:write(string.char(memory.read_u8(address+i,domain)))end f:close()
end
-- The native resource low flag bit selects the second OBJ tile page. Its
-- E0 tile base therefore addresses OBJ tile1E0 at VRAM byteFC00 in this state.
dump("graphics18.4bpp","VRAM",0xFC00,1024)
dump("palette-object2.bgr555","CGRAM",0x140,32)
for i=0,31 do
 assert(memory.read_u8(0x140+i,"CGRAM")==memory.read_u8(0x85B7C0+i,"System Bus"),"Unexpected native OBJ palette2")
end
local f=assert(io.open(out.."/resources.csv","w"))
f:write("frame,stage,checkpoint,playerX,playerY,cameraX,cameraY,tileBase,resourceFlags,vramBytes,paletteBytes\n")
f:write(table.concat({emu.framecount(),r(0x1F7A),r(0x1F81),w(0xBAD),w(0xBB0),w(0x1E4D),w(0x1E50),r(0x18218),r(0x18318),1024,32},",").."\n")f:close()
