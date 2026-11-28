"""Controlled X1 breakable terrain experiment, not a natural stage traversal."""


def armor_terrain_probe(game):
    if game != "X1":
        raise ValueError("Terrain armor probe requires pinned X1")
    return r'''
 local f=assert(io.open(ROOT.."/armor-terrain.csv","w"))
 f:write("case,step,frame,lag,x,y,vx,vy,state,substate,bonk,contact,flags,held,seed,cells,player_sheet,player_image,player_remaining,player_script,player_flags,camera_x,camera_y,shake_flags,shake_remaining,shake_x,shake_y,shake_timer_x,shake_timer_y,shake_phase\n")
 local actors=assert(io.open(ROOT.."/terrain-debris.csv","w"))
 actors:write("case,step,frame,lag,slot,birth,routine,parity,tick,sheet,image,remaining,script,flags,visible,x,y,vx,vy,gravity,attributes,tile,camera_x,camera_y\n")
 local births=assert(io.open(ROOT.."/terrain-debris-births.csv","w"))
 births:write("case,step,birth,slot,subid,x,y,vx,vy,gravity\n")
 local spawns=assert(io.open(ROOT.."/terrain-debris-spawns.csv","w"))
 spawns:write("case,step,stage,boots,right,x,y,seed_before,seed_after,allocated\n")
 local poses=assert(io.open(ROOT.."/terrain-poses.csv","w"))
 local shakeReads=assert(io.open(ROOT.."/terrain-shake-reads.csv","w"));shakeReads:write("case,step,address,pc,dp\n")
 local seenReads={}
 poses:write("name,cpu_frame,ppu_frame,sheet,image,attributes,tile_offset,x,y,camera_x,camera_y,role\n")
 local active=false;local caseName="";local terrainTick=0;local born=0;local slotBirth={};local actorCamera={}
 for _,at in ipairs({0x1E78,0x1E7A,0x1E85,0x7E1E78,0x7E1E7A,0x7E1E85}) do
  event.on_bus_read(function(address)
   if not active or caseName~="helmet" or terrainTick<9 or terrainTick>11 then return end
   local pc=emu.getregister("PC");local key=address..":"..pc
   if not seenReads[key] then seenReads[key]=true;shakeReads:write(table.concat({caseName,terrainTick,address,pc,emu.getregister("D")},",").."\n") end
  end,at,"Terrain shake read "..at,"System Bus")
 end
 local spawn=nil;local previous={};local seen={}
 event.on_bus_exec(function()
  if not active then return end
  spawn={seed=memory.read_u16_le(0xBA6,"WRAM"),free=0}
  for at=0x1928,0x1CE8,32 do if memory.read_u16_le(at,"WRAM")==0 then spawn.free=spawn.free+1 end end
  spawn.row={caseName,terrainTick,memory.read_u8(0x1F7A,"WRAM"),bit.band(memory.read_u8(0xC26,"WRAM"),2)~=0 and 1 or 0,
   memory.read_s8(0xBD1,"WRAM")>=0 and 1 or 0,memory.read_u16_le(0xBAD,"WRAM"),memory.read_u16_le(0xBB0,"WRAM"),spawn.seed}
 end,0x819F12,"Terrain spawn begin","System Bus")
 event.on_bus_exec(function()
  if not active or not spawn then return end
  local free=0;for at=0x1928,0x1CE8,32 do if memory.read_u16_le(at,"WRAM")==0 then free=free+1 end end
  spawn.row[#spawn.row+1]=memory.read_u16_le(0xBA6,"WRAM");spawn.row[#spawn.row+1]=spawn.free-free
  spawns:write(table.concat(spawn.row,",").."\n");spawn=nil
 end,0x819FAE,"Terrain spawn end","System Bus")
 event.on_bus_exec(function()
  if not active then return end
  local at=emu.getregister("D")
  if at<0x1928 or at>0x1CE8 then return end
  actorCamera[at]={memory.read_u16_le(0x1E4D,"WRAM"),memory.read_u16_le(0x1E50,"WRAM")}
  if memory.read_u8(at+1,"WRAM")~=0 then return end
  born=born+1;slotBirth[at]=born
  births:write(table.concat({caseName,terrainTick,born,at,memory.read_u8(at+11,"WRAM"),
   memory.read_u24_le(at+4,"WRAM"),memory.read_u24_le(at+7,"WRAM"),memory.read_s16_le(at+26,"WRAM"),
   memory.read_s16_le(at+28,"WRAM"),memory.read_u8(at+30,"WRAM")},",").."\n")
 end,0x83F945,"Terrain debris initialization","System Bus")
 local function pose(at,role)
  if role=="debris" and bit.band(memory.read_u8(at+14,"WRAM"),128)==0 then return end
  local sheet=memory.read_u8(at+22,"WRAM");local image=bit.band(memory.read_u8(at+23,"WRAM"),127)
  local attributes=memory.read_u8(at+17,"WRAM");local tile=memory.read_u8(at+24,"WRAM")
  previous[#previous+1]={name=string.format("terrain-%d-%s-%02X-%02X-%02X-%02X",memory.read_u8(0x1F7A,"WRAM"),role,sheet,image,attributes,tile),
   frame=emu.framecount(),sheet=sheet,image=image,attributes=attributes,tile=tile,role=role,
   x=memory.read_u24_le(at+4,"WRAM"),y=memory.read_u24_le(at+7,"WRAM"),
   cx=memory.read_u16_le(0x1E4D,"WRAM"),cy=memory.read_u16_le(0x1E50,"WRAM")}
 end
 local function placed(x,y)
  local scene=memory.read_u8(0xE800+bit.band(bit.rshift(y,8),31)*32+bit.band(bit.rshift(x,8),31),"WRAM")
  return 0x2000+scene*512+bit.band(y,240)*2+bit.band(bit.rshift(x,3),30)
 end
 for _,case in ipairs({{"helmet",1},{"no-helmet",0},{"boots",8},{"no-boots",0}}) do
  assert(savestate.load(ROOT.."/before.State",true))
  memory.write_u8(0x1F99,case[2],"WRAM")
  caseName=case[1];slotBirth={};active=true;previous={}
  local collision=memory.read_u24_le(0xB92,"WRAM");local breakmap=nil
  for id=0,1022 do if memory.read_u8(collision+id,"System Bus")==60 then breakmap=id;break end end
  assert(breakmap,"Loaded stage has no native breakable metatile")
  local x=memory.read_u16_le(0xBAD,"WRAM");local y=memory.read_u16_le(0xBB0,"WRAM")
  local cells={};local placedSeen={};local wall=case[1]=="boots" or case[1]=="no-boots"
  local function put(px,py)
   local at=placed(px,py)
   if not placedSeen[at] then placedSeen[at]=true;cells[#cells+1]=at;memory.write_u16_le(at,breakmap,"WRAM") end
  end
  -- Select collision3C from the currently loaded stage's actual table. Only
  -- two/five placed map words are changed. No position/camera/palette writes.
  if wall then for dy=-64,0,16 do put(x+32,y+dy) end
  else put(x-8,y-48);put(x+8,y-48) end
  for tick=0,90 do
   terrainTick=tick
   local keys={B=tick>=1 and tick<=45}
   if wall then keys.Right=tick>=1 and tick<=60;keys.B=tick>=1 and tick<=8 or tick>=14 and tick<=45 end
   step("terrain-"..case[1],keys)
   for _,p in ipairs(previous) do if not seen[p.name] then
    seen[p.name]=true
    for _,domain in ipairs({"VRAM","CGRAM","OAM"}) do
     local out=assert(io.open(ROOT.."/"..p.name.."-"..domain..".bin","wb"))
     for offset=0,memory.getmemorydomainsize(domain)-1,1024 do
      local chars={};for at=offset,math.min(offset+1023,memory.getmemorydomainsize(domain)-1) do chars[#chars+1]=string.char(memory.read_u8(at,domain)) end
      out:write(table.concat(chars))
     end
     out:close()
    end
    poses:write(table.concat({p.name,p.frame,emu.framecount(),p.sheet,p.image,p.attributes,p.tile,p.x,p.y,p.cx,p.cy,p.role},",").."\n")
   end end
   previous={}
   if caseName=="helmet" and tick>=7 and tick<=14 then
    pose(0xBA8,"head-base")
    for at=0xC38,0xC78,32 do if memory.read_u8(at,"WRAM")~=0 then pose(at,"armor-"..memory.read_u8(at+11,"WRAM")) end end
   end
   for at=0x1928,0x1CE8,32 do if memory.read_u8(at,"WRAM")~=0 and memory.read_u8(at+10,"WRAM")==43 then
    actors:write(table.concat({caseName,tick,emu.framecount(),emu.islagged()and 1 or 0,at,slotBirth[at]or 0,
     memory.read_u8(at+1,"WRAM"),memory.read_u8(at+11,"WRAM"),memory.read_u8(at+16,"WRAM"),memory.read_u8(at+22,"WRAM"),
     memory.read_u8(at+23,"WRAM"),memory.read_u8(at+19,"WRAM"),memory.read_u16_le(at+20,"WRAM"),memory.read_u8(at+15,"WRAM"),
     bit.band(memory.read_u8(at+14,"WRAM"),128)~=0 and 1 or 0,memory.read_u24_le(at+4,"WRAM"),memory.read_u24_le(at+7,"WRAM"),
     memory.read_s16_le(at+26,"WRAM"),memory.read_s16_le(at+28,"WRAM"),memory.read_u8(at+30,"WRAM"),
     memory.read_u8(at+17,"WRAM"),memory.read_u8(at+24,"WRAM"),actorCamera[at][1],actorCamera[at][2]},",").."\n")
    pose(at,"debris")
   end end
   local values={};for _,at in ipairs(cells) do values[#values+1]=memory.read_u16_le(at,"WRAM") end
   f:write(table.concat({case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,
    memory.read_u16_le(0xBAD,"WRAM"),memory.read_u16_le(0xBB0,"WRAM"),memory.read_s16_le(0xBC2,"WRAM"),memory.read_s16_le(0xBC4,"WRAM"),
    memory.read_u8(0xBAA,"WRAM"),memory.read_u8(0xBAB,"WRAM"),memory.read_u8(0xC2C,"WRAM"),
    memory.read_u8(0xC06,"WRAM"),memory.read_u8(0xC26,"WRAM"),memory.read_u16_le(0xBDE,"WRAM"),
    memory.read_u16_le(0xBA6,"WRAM"),table.concat(values,"|"),memory.read_u8(0xBBE,"WRAM"),memory.read_u8(0xBBF,"WRAM"),
    memory.read_u8(0xBBB,"WRAM"),memory.read_u16_le(0xBBC,"WRAM"),memory.read_u8(0xBB7,"WRAM"),
    memory.read_u16_le(0x1E4D,"WRAM"),memory.read_u16_le(0x1E50,"WRAM"),memory.read_u8(0x1E78,"WRAM"),
    memory.read_u8(0x1E7A,"WRAM"),memory.read_u8(0x1E83,"WRAM"),memory.read_u8(0x1E84,"WRAM"),
    memory.read_u8(0x1E7F,"WRAM"),memory.read_u8(0x1E81,"WRAM"),memory.read_u8(0x1E85,"WRAM")},",").."\n")
  end
  f:flush()
  active=false
 end
 f:close();actors:close();births:close();spawns:close();poses:close();shakeReads:close();assert(savestate.load(ROOT.."/opened.State",true))
'''
