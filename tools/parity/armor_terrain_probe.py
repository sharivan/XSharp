"""Controlled X1 breakable terrain experiment, not a natural stage traversal."""


def armor_terrain_probe(game):
    if game != "X1":
        raise ValueError("Terrain armor probe requires pinned X1")
    return r'''
 local f=assert(io.open(ROOT.."/armor-terrain.csv","w"))
 f:write("case,step,frame,lag,x,y,vx,vy,state,substate,bonk,contact,flags,held,seed,cells\n")
 local function placed(x,y)
  local scene=memory.read_u8(0xE800+bit.band(bit.rshift(y,8),31)*32+bit.band(bit.rshift(x,8),31),"WRAM")
  return 0x2000+scene*512+bit.band(y,240)*2+bit.band(bit.rshift(x,3),30)
 end
 for _,case in ipairs({{"helmet",1},{"no-helmet",0},{"boots",8},{"no-boots",0}}) do
  assert(savestate.load(ROOT.."/before.State",true))
  memory.write_u8(0x1F99,case[2],"WRAM")
  local collision=memory.read_u24_le(0xB92,"WRAM");local breakmap=nil
  for id=0,1022 do if memory.read_u8(collision+id,"System Bus")==60 then breakmap=id;break end end
  assert(breakmap,"Loaded stage has no native breakable metatile")
  local x=memory.read_u16_le(0xBAD,"WRAM");local y=memory.read_u16_le(0xBB0,"WRAM")
  local cells={};local seen={};local wall=case[1]=="boots" or case[1]=="no-boots"
  local function put(px,py)
   local at=placed(px,py)
   if not seen[at] then seen[at]=true;cells[#cells+1]=at;memory.write_u16_le(at,breakmap,"WRAM") end
  end
  -- Select collision3C from the currently loaded stage's actual table. Only
  -- two/five placed map words are changed. No position/camera/palette writes.
  if wall then for dy=-64,0,16 do put(x+32,y+dy) end
  else put(x-8,y-48);put(x+8,y-48) end
  for tick=0,90 do
   local keys={B=tick>=1 and tick<=45}
   if wall then keys.Right=tick>=1 and tick<=60;keys.B=tick>=1 and tick<=8 or tick>=14 and tick<=45 end
   step("terrain-"..case[1],keys)
   local values={};for _,at in ipairs(cells) do values[#values+1]=memory.read_u16_le(at,"WRAM") end
   f:write(table.concat({case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,
    memory.read_u16_le(0xBAD,"WRAM"),memory.read_u16_le(0xBB0,"WRAM"),memory.read_s16_le(0xBC2,"WRAM"),memory.read_s16_le(0xBC4,"WRAM"),
    memory.read_u8(0xBAA,"WRAM"),memory.read_u8(0xBAB,"WRAM"),memory.read_u8(0xC2C,"WRAM"),
    memory.read_u8(0xC06,"WRAM"),memory.read_u8(0xC26,"WRAM"),memory.read_u16_le(0xBDE,"WRAM"),
    memory.read_u16_le(0xBA6,"WRAM"),table.concat(values,"|")},",").."\n")
  end
  f:flush()
 end
 f:close();assert(savestate.load(ROOT.."/opened.State",true))
'''
