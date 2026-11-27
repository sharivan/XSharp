"""Controlled armor/input experiment inserted into the private pause capture host.

Inventory is intentionally written; player position, stage triggers, collision and
palettes come from the supplied normally initialized native state.
"""


def armor_dash_probe(game):
    if game not in ("X2", "X3"):
        raise ValueError("The airborne armor dash probe supports X2/X3")
    return r'''
 local file=assert(io.open(ROOT.."/armor-dash.csv","w"))
 file:write("case,step,frame,lag,pad,state,substate,x,y,vx,vy,air_speed,timer,contacts,dash_latch,chip_budget,animation_flags,held,pressed,extra_jump\n")
 local cases={
  {"no-boots",0,0,false,false,31},
  {"horizontal",8,0,false,false,31},
  {"release",8,0,false,false,18},
  {"repeat",8,0,false,true,31},
 }
 local debug=assert(io.open(ROOT.."/armor-registers.txt","w"))
 local observations={}
 local tracing=true
 local probeTick=-1
 if GAME=="X3" then
  for _,addr in ipairs({0x04C988,0x04C9E1,0x04A6FE,0x048315,0x84C988,0x84C9E1,0x84A6FE,0x848315}) do
   event.on_bus_exec(function()
    if tracing and (observations[addr] or 0)<8 and probeTick>=4 and probeTick<=8 then
     observations[addr]=(observations[addr] or 0)+1
     debug:write("gate="..addr.."\n")
     debug:write("mapped="..memory.read_u8(PLAYER+0x3B,"WRAM").."\n")
     debug:write("tick="..probeTick.."\n")
     for key,value in pairs(emu.getregisters()) do debug:write(tostring(key).."="..tostring(value).."\n") end
     debug:flush()
    end
   end,addr,"Armor jump admission "..addr,"System Bus")
  end
 end
 if GAME=="X3" then
  cases[#cases+1]={"upward",8,0,true,false,47}
  cases[#cases+1]={"up-release",8,0,true,false,18}
  cases[#cases+1]={"chip-horizontal",8,128,false,true,31}
  cases[#cases+1]={"chip-upward",8,128,true,true,47,58}
 end
 for _,case in ipairs(cases) do
  local observedAirDash=false
  assert(savestate.load(ROOT.."/before.State",true))
  -- Walk within the normally initialized X3 intro scene. No coordinate,
  -- collision, camera or palette writes are used to prepare this experiment.
  if GAME=="X3" then
   for i=1,32 do step("armor-walk-to-headroom",{Right=true}) end
   for i=1,12 do step("armor-walk-settle") end
  end
  memory.write_u8(ARMOR,case[2],"WRAM")
  if GAME=="X3" then memory.write_u8(0x1FD7,case[3],"WRAM") end
  for tick=0,125 do
   probeTick=tick
   -- X3's idle /00 entry returns without testing fresh Jump. Releasing
   -- walking at tick 4 initializes idle at tick 5; press Jump after that entry.
   local jumpAt=GAME=="X3" and 7 or 5
   local pad={B=tick>=jumpAt and tick<65,Right=tick<4,
     A=tick>=14 and tick<case[6] or case[5] and tick>=(case[7]or 42) and tick<(case[7]or 42)+(case[4]and 33 or 17),
     Up=case[4] and tick>=14}
   step("armor-dash",pad)
   local nativeState=memory.read_u8(PLAYER+2,"WRAM")
   observedAirDash=observedAirDash or nativeState==0x54 or nativeState==0x68
   local row={case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,
    (pad.B and 1 or 0)+(pad.A and 2 or 0)+(pad.Up and 4 or 0)+(pad.Right and 8 or 0),
    memory.read_u8(PLAYER+2,"WRAM"),memory.read_u8(PLAYER+3,"WRAM"),
    memory.read_u24_le(PLAYER+4,"WRAM"),memory.read_u24_le(PLAYER+7,"WRAM"),
    memory.read_s16_le(PLAYER+26,"WRAM"),memory.read_s16_le(PLAYER+28,"WRAM"),
    memory.read_u16_le(PLAYER+0x5C,"WRAM"),memory.read_u8(PLAYER+0x52,"WRAM"),
    memory.read_u8(PLAYER+0x5E,"WRAM"),memory.read_u8(PLAYER+0x7E,"WRAM"),
    memory.read_u8(PLAYER+0xC2,"WRAM"),memory.read_u8(PLAYER+0x0F,"WRAM"),
    memory.read_u16_le(PLAYER+0x36,"WRAM"),memory.read_u16_le(PLAYER+0x3A,"WRAM"),memory.read_u8(PLAYER+0x3C,"WRAM")}
   file:write(table.concat(row,",").."\n")
  end
  file:flush()
  if case[1]=="horizontal" then assert(observedAirDash,"The supplied state did not admit a jump/air dash; inspect headroom, controls and native admission trace") end
 end
 tracing=false
 file:close();debug:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("GAME", '"' + game + '"').replace("ARMOR", str(0x1FD0 if game == "X2" else 0x1FD1)).replace("PLAYER", str(0x9D8))
