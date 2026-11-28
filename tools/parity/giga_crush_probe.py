"""Controlled X2 body-weapon admission through the native equipment menu."""
import runpy
from pathlib import Path


def giga_crush_probe(game, pose_armor=None, raster=False, boundaries=False):
    if game != "X2":
        raise ValueError("Giga Crush probe requires X2 USA")
    if pose_armor is not None and not 0 <= pose_armor <= 15:
        raise ValueError("Invalid Giga pose armor mask")
    return r'''
 local output=assert(io.open(ROOT.."/giga-crush.csv","w"))
 output:write("case,step,frame,lag,energy,weapon,state,substate,x,y,vx,vy,image,flags,remaining,script,freeze,slot,id,routine,actor_state,actor_substate,bytes,player_bytes\n")
 local code=assert(io.open(ROOT.."/giga-crush-code.csv","w"));code:write("case,step,kind,address,value,pc,dp\n")
 local currentCase="";local currentStep=0;local active=false;local seen={}
 @RASTER_PROBE@
 local actors=assert(io.open(ROOT.."/giga-small-updates.csv","w"))
 actors:write("case,step,frame,slot,bytes,player_x,player_y,camera_x,camera_y,counter,rng\n")
 event.on_bus_exec(function()
  if not active then return end
  local at=emu.getregister("D");if at<0xB48 or at>=0xCC8 or (at-0xB48)%32~=0 then error("Unexpected Giga small-object slot") end
  local bytes={};for i=0,31 do bytes[#bytes+1]=string.format("%02X",memory.read_u8(at+i,"WRAM")) end
  actors:write(table.concat({currentCase,currentStep,emu.framecount(),at,table.concat(bytes),memory.read_u24_le(0x9DC,"WRAM"),
   memory.read_u24_le(0x9DF,"WRAM"),memory.read_u16_le(0x1E5D,"WRAM"),memory.read_u16_le(0x1E60,"WRAM"),memory.read_u8(0x9CC,"WRAM"),memory.read_u16_le(0x9D6,"WRAM")},",").."\n")
 end,0x01832A,"Giga small actor completed updates","System Bus")
 local ambientPoses=assert(io.open(ROOT.."/giga-ambient-poses.csv","w"))
 ambientPoses:write("name,cpu_frame,ppu_frame,sheet,image,attributes,tile_offset,x,y,camera_x,camera_y\n")
 local previousAmbient={};local ambientSeen={}
 local function captureAmbient()
  for _,row in ipairs(previousAmbient) do
   if not ambientSeen[row[1]] then
    ambientSeen[row[1]]=true
    for _,domain in ipairs({"VRAM","CGRAM","OAM"}) do
     local f=assert(io.open(ROOT.."/"..row[1].."-"..domain..".bin","wb"));local size=memory.getmemorydomainsize(domain)
     for at=0,size-1,1024 do
      local bytes=memory.read_bytes_as_array(at,math.min(1024,size-at),domain);local chars={};local first=bytes[0]~=nil and 0 or 1
      for i=first,first+math.min(1024,size-at)-1 do chars[#chars+1]=string.char(bytes[i]) end
      f:write(table.concat(chars))
     end;f:close()
    end
    table.insert(row,3,emu.framecount());ambientPoses:write(table.concat(row,",").."\n");ambientPoses:flush()
   end
  end
  previousAmbient={}
  if currentCase~="full" or emu.islagged() then return end
  for at=0xB48,0xCA8,32 do
   local image=memory.read_u8(at+23,"WRAM")&127;local name="giga-ambient-"..image
   if (image<6 or memory.read_u8(0x9DB,"WRAM")>=18) and not ambientSeen[name] and memory.read_u8(at,"WRAM")~=0 and memory.read_u8(at+1,"WRAM")==2 and
    memory.read_u8(at+22,"WRAM")==0x83 and memory.read_u8(at+17,"WRAM")==0x36 and memory.read_u8(at+14,"WRAM")&128~=0 then
    previousAmbient[#previousAmbient+1]={name,emu.framecount(),0x83,image,0x36,memory.read_u8(at+24,"WRAM"),memory.read_u24_le(at+4,"WRAM"),memory.read_u24_le(at+7,"WRAM"),
     memory.read_u16_le(0x1E5D,"WRAM"),memory.read_u16_le(0x1E60,"WRAM")}
   end
  end
 end
 local poses=assert(io.open(ROOT.."/giga-poses.csv","w"));poses:write("name,cpu_frame,ppu_frame,sheet,image,attributes,tile_offset,x,y,camera_x,camera_y,role\n")
 local previousPose=nil;local poseSeen={}
 local function capturePose()
  if previousPose and not poseSeen[previousPose[1][1]] then
   poseSeen[previousPose[1][1]]=true
   for _,domain in ipairs({"VRAM","CGRAM","OAM"}) do
    local f=assert(io.open(ROOT.."/"..previousPose[1][1].."-"..domain..".bin","wb"));local size=memory.getmemorydomainsize(domain)
    for at=0,size-1,1024 do
     local bytes=memory.read_bytes_as_array(at,math.min(1024,size-at),domain);local chars={};local first=bytes[0]~=nil and 0 or 1
     for i=first,first+math.min(1024,size-at)-1 do chars[#chars+1]=string.char(bytes[i]) end
     f:write(table.concat(chars))
    end
    f:close()
   end
   for _,row in ipairs(previousPose) do table.insert(row,3,emu.framecount());poses:write(table.concat(row,",").."\n") end;poses:flush()
  end
  previousPose=nil
  local image=memory.read_u8(0x9EF,"WRAM")&127
  if currentCase=="full" and image>=99 and image<=103 and not emu.islagged() then
   local name="giga-pose-"..image
   previousPose={{name,emu.framecount(),memory.read_u8(0x9EE,"WRAM"),image,
    memory.read_u8(0x9E9,"WRAM"),memory.read_u8(0x9F0,"WRAM"),memory.read_u24_le(0x9DC,"WRAM"),memory.read_u24_le(0x9DF,"WRAM"),
    memory.read_u16_le(0x1E5D,"WRAM"),memory.read_u16_le(0x1E60,"WRAM"),"base"}}
   for at=0xA98,0xCA8 do
    local sheet=memory.read_u8(at+22,"WRAM")
    if memory.read_u8(at,"WRAM")~=0 and sheet>=0x5D and sheet<=0x5F then
     previousPose[#previousPose+1]={name,emu.framecount(),sheet,memory.read_u8(at+23,"WRAM")&127,memory.read_u8(at+17,"WRAM"),memory.read_u8(at+24,"WRAM"),
      memory.read_u24_le(at+4,"WRAM"),memory.read_u24_le(at+7,"WRAM"),memory.read_u16_le(0x1E5D,"WRAM"),memory.read_u16_le(0x1E60,"WRAM"),string.format("part-%02X",sheet)}
    end
   end
  end
 end
 local updates=assert(io.open(ROOT.."/giga-crush-updates.csv","w"));updates:write("case,step,frame,phase,x,y,vx,vy,radius,inner,timer,image,flags,remaining,script,frozen,world_frozen,camera_x,camera_y\n")
 event.on_bus_exec(function()
  if active then updates:write(table.concat({currentCase,currentStep,emu.framecount(),memory.read_u8(0x9DB,"WRAM"),
   memory.read_u24_le(0x9DC,"WRAM"),memory.read_u24_le(0x9DF,"WRAM"),memory.read_s16_le(0x9F2,"WRAM"),memory.read_s16_le(0x9F4,"WRAM"),
   memory.read_u8(0xA26,"WRAM"),memory.read_u8(0xA71,"WRAM"),memory.read_u8(0xA63,"WRAM"),
   memory.read_u8(0x9EF,"WRAM"),memory.read_u8(0x9E7,"WRAM"),memory.read_u8(0x9EB,"WRAM"),memory.read_u16_le(0x9EC,"WRAM"),
   memory.read_u8(0x1F4F,"WRAM"),memory.read_u8(0x1F25,"WRAM"),memory.read_u16_le(0x1E5D,"WRAM"),memory.read_u16_le(0x1E60,"WRAM")},",").."\n") end
 end,0x089E21,"Giga committed player state","System Bus")
 for _,at in ipairs({0x1FCA,0x7E1FCA,0x1FCB,0x7E1FCB,0x9DA,0x7E09DA,0x061FCA,0x061FCB}) do
  event.on_bus_read(function(address)
   if not active or address%65536==0x9DA then return end
   local pc=emu.getregister("PC");local key=currentCase..":"..pc..":"..address
   if not seen[key] then seen[key]=true;code:write(table.concat({currentCase,currentStep,"read",address,0,pc,emu.getregister("D")},",").."\n") end
  end,at,"Giga read "..at,"System Bus")
  event.on_bus_write(function(address,value)
   if active then code:write(table.concat({currentCase,currentStep,"write",address,value,emu.getregister("PC"),emu.getregister("D")},",").."\n") end
  end,at,"Giga write "..at,"System Bus")
 end
 event.on_bus_exec(function()
  if active then code:write(table.concat({currentCase,currentStep,"sound",0,emu.getregister("A")%256,emu.getregister("PC"),emu.getregister("D")},",").."\n") end
 end,0x008549,"Giga sound","System Bus")
 @PREPARE_ART@
 for _,case in ipairs(@CASES@) do
  active=false;assert(savestate.load(ROOT.."/@MENU_STATE@",true))
  memory.write_u8(0x1FD0,case[2],"WRAM");memory.write_u16_le(0x1FCA,case[3],"WRAM")
  memory.write_u8(0x1EE2,18,"WRAM");memory.write_u8(0x1EDA,0,"WRAM");memory.write_u8(0x1EDB,0,"WRAM")
  for i=1,2 do step("giga-close",{Start=true}) end
  for i=1,90 do step("giga-settle") end
  assert(memory.read_u8(0xA0B,"WRAM")==18,"Native menu did not equip Giga Crush: "..memory.read_u8(0xA0B,"WRAM"))
  currentCase=case[1];active=true
  for tick=0,300 do
   currentStep=tick
   step("giga-"..case[1],{Y=tick>=10 and tick<=12,B=case[4] and tick>=3 and tick<=20})
   capturePose()
   captureAmbient()
   local playerBytes={};for i=0,191 do playerBytes[#playerBytes+1]=string.format("%02X",memory.read_u8(0x9D8+i,"WRAM")) end
   local base={case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,memory.read_u16_le(0x1FCA,"WRAM"),memory.read_u8(0xA0B,"WRAM"),
    memory.read_u8(0x9DA,"WRAM"),memory.read_u8(0x9DB,"WRAM"),memory.read_u24_le(0x9DC,"WRAM"),memory.read_u24_le(0x9DF,"WRAM"),
    memory.read_s16_le(0x9F2,"WRAM"),memory.read_s16_le(0x9F4,"WRAM"),memory.read_u8(0x9EF,"WRAM"),memory.read_u8(0x9E7,"WRAM"),
    memory.read_u8(0x9EB,"WRAM"),memory.read_u16_le(0x9EC,"WRAM"),memory.read_u8(0x1F4F,"WRAM")}
   local found=false
   for slot=0,8 do local at=0x10D8+slot*64
    if memory.read_u8(at,"WRAM")~=0 then
     local row={table.unpack(base)};local bytes={}
     for i=0,63 do bytes[#bytes+1]=string.format("%02X",memory.read_u8(at+i,"WRAM")) end
     for _,v in ipairs({slot,memory.read_u8(at+10,"WRAM"),memory.read_u8(at+1,"WRAM"),memory.read_u8(at+2,"WRAM"),memory.read_u8(at+3,"WRAM"),table.concat(bytes)}) do row[#row+1]=v end
     row[#row+1]=table.concat(playerBytes);output:write(table.concat(row,",").."\n");found=true
    end
   end
   if not found then output:write(table.concat(base,",")..",-1,0,0,0,0,,"..table.concat(playerBytes).."\n") end
  end
  output:flush();code:flush();updates:flush();actors:flush()
 end
 active=false;output:close();code:close();updates:close();poses:close();actors:close();ambientPoses:close();@RASTER_CLEANUP@ assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("@CASES@", '{{"edge_-32",4,0x5C00,false},{"edge_0",4,0x5C00,false},{"edge_224",4,0x5C00,false},{"edge_320",4,0x5C00,false}}' if boundaries else '{{"full",'+str(pose_armor)+',0x5C00,false}}' if pose_armor is not None else '{{"full",4,0x5C00,false},{"underfull",4,0x5BFF,false},{"no-body",0,0x5C00,false},{"airborne",4,0x5C00,true}}').replace("@MENU_STATE@", "giga-art-menu.State" if pose_armor is not None else "opened.State").replace("@PREPARE_ART@", r'''
 assert(savestate.load(ROOT.."/before.State",true))
 memory.write_u8(0x1FD0,@MASK@,"WRAM")
 memory.write_u8(0xD2,6,"WRAM");memory.write_u8(0xD6,1,"WRAM")
 local ready=false
 for i=1,1200 do
  step("giga-native-reload")
  if i>15 and memory.read_u8(0xD1,"WRAM")==4 and memory.read_u8(0xD2,"WRAM")==4 and memory.read_u8(0x9D9,"WRAM")==2 and memory.read_u8(0x9DA,"WRAM")<=8 and memory.read_u8(0xA46,"WRAM")==0 then ready=true break end
 end
 assert(ready,"Native Giga pose reload did not become playable")
 for i=1,2 do step("giga-art-open",{Start=true}) end
 for i=1,90 do step("giga-art-settle") end
 dump("giga-ready")
 savestate.save(ROOT.."/giga-art-menu.State",true)
'''.replace("@MASK@",str(pose_armor)) if pose_armor is not None else "").replace("@RASTER_PROBE@", runpy.run_path(str(Path(__file__).with_name("giga_raster_probe.py")))["giga_raster_probe"](boundaries) if raster else "").replace("@RASTER_CLEANUP@", "raster:close();" if raster else "")
