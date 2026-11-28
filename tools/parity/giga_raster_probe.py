"""Read completed native Giga window buffers and PPU shadow state at Player entry."""


def giga_raster_probe(boundaries=False):
    return r'''
 local boundaryMode=@BOUNDARIES@
 local raster=assert(io.open(ROOT.."/giga-raster.csv","w"))
 raster:write("step,frame,phase,x,y,camera_x,camera_y,radius,inner,timer,player_flags,stage,scene_mode,registers,tmw,wobjlog,table,channels,outer_a,outer_b,inner_a,inner_b,scratch_outer,scratch_inner\n")
 local function hex(at,count)
  local values=memory.read_bytes_as_array(at,count,"WRAM");local first=values[0]~=nil and 0 or 1;local parts={}
  for i=first,first+count-1 do parts[#parts+1]=string.format("%02X",values[i]) end
  return table.concat(parts)
 end
 event.on_bus_exec(function()
  if not active or currentCase~="full" and not boundaryMode then return end
  if boundaryMode then
   local relative=assert(tonumber(string.match(currentCase,"edge_(-?%d+)")))
   local phase=memory.read_u8(0x9DB,"WRAM")
   if phase~=0 and phase~=24 then memory.write_u24_le(0x9DF,(memory.read_u16_le(0x1E60,"WRAM")+relative)*256&0xFFFFFF,"WRAM") end
  end
  raster:write((boundaryMode and currentCase..":" or "")..table.concat({currentStep,emu.framecount(),memory.read_u8(0x9DB,"WRAM"),memory.read_u24_le(0x9DC,"WRAM"),memory.read_u24_le(0x9DF,"WRAM"),
   memory.read_u16_le(0x1E5D,"WRAM"),memory.read_u16_le(0x1E60,"WRAM"),memory.read_u8(0xA26,"WRAM"),memory.read_u8(0xA71,"WRAM"),memory.read_u8(0xA63,"WRAM"),
   memory.read_u8(0xA5F,"WRAM"),memory.read_u8(0x1FAD,"WRAM"),memory.read_u8(0x1EAA,"WRAM"),hex(0xC1,13),memory.read_u8(0x1FA8,"WRAM"),memory.read_u8(0x1FAB,"WRAM"),
   hex(0x952,20),hex(0x8D1,14),hex(0x1B800,512),hex(0x1C640,512),hex(0x1C840,512),hex(0x1CA40,512),hex(0x1BA00,256),hex(0x1CC40,256)},",").."\n")
  raster:flush()
 end,0x089E21,"Giga completed window state","System Bus")
'''.replace("@BOUNDARIES@","true" if boundaries else "false")
