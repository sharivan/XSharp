"""X2/X3 Neon Jump input experiment with real upgraded arms and boots equipped."""


def armor_neon_probe(game):
    if game not in ("X2", "X3"):
        raise ValueError("The Neon Jump probe targets pinned X2/X3 revisions")
    return r'''
 local file=assert(io.open(ROOT.."/armor-neon.csv","w"))
 file:write("case,step,frame,lag,pad,state,substate,x,y,vx,vy,air_speed,contacts,animation_flags,image,script,remaining,counter,phase,stored_first,stored_second,held,pressed,armor,chips\n")
 for _,case in ipairs({{"release-only",false},{"neon-jump",true}}) do
  assert(savestate.load(ROOT.."/before.State",true))
  -- Reach headroom by normal walking, so scene graphics and triggers run naturally.
  if GAME=="X3" then
   for i=1,32 do step("neon-walk",{Right=true}) end
   for i=1,12 do step("neon-settle") end
  end
  -- Never force an upgraded shot without the matching arms. Chips are disabled.
  memory.write_u8(ARMOR,0x0A,"WRAM")
  if GAME=="X3" then memory.write_u8(0x1FD7,0,"WRAM") end
  local sawDash=false;local sawJump=false
  for tick=0,280 do
   local pad={Y=tick>=10 and tick<224,Right=tick>=211 and tick<255,
    B=tick>=211 and tick<217 or case[2] and tick>=224 and tick<255,
    A=tick>=220 and tick<240}
   step("armor-neon",pad)
   local state=memory.read_u8(0x9DA,"WRAM")
   sawDash=sawDash or state==0x54
   sawJump=sawJump or tick>=224 and state==0x4E and memory.read_s16_le(0x9F4,"WRAM")>0
   file:write(table.concat({case[1],tick,emu.framecount(),emu.islagged()and 1 or 0,
    (pad.B and 1 or 0)+(pad.A and 2 or 0)+(pad.Right and 4 or 0)+(pad.Y and 8 or 0),
    state,memory.read_u8(0x9DB,"WRAM"),memory.read_u24_le(0x9DC,"WRAM"),memory.read_u24_le(0x9DF,"WRAM"),
    memory.read_s16_le(0x9F2,"WRAM"),memory.read_s16_le(0x9F4,"WRAM"),memory.read_u16_le(0xA34,"WRAM"),
    memory.read_u8(0xA36,"WRAM"),memory.read_u8(0x9E7,"WRAM"),memory.read_u8(0x9EF,"WRAM"),
    memory.read_u16_le(0x9EC,"WRAM"),memory.read_u8(0x9EB,"WRAM"),memory.read_u8(0xA2F,"WRAM"),
    memory.read_u8(0xA30,"WRAM"),memory.read_u8(0xA66,"WRAM"),memory.read_u8(0xA67,"WRAM"),
    memory.read_u16_le(0xA0E,"WRAM"),memory.read_u16_le(0xA12,"WRAM"),memory.read_u8(ARMOR,"WRAM"),
    GAME=="X3" and memory.read_u8(0x1FD7,"WRAM") or 0},",").."\n")
  end
  file:flush()
  assert(sawDash,"Neon Jump preparation did not reach the native air dash")
  if case[2] then assert(sawJump,"Native upgraded release did not admit the fresh airborne Jump") end
 end
 file:close()
 assert(savestate.load(ROOT.."/opened.State",true))
'''.replace("GAME", '"' + game + '"').replace("ARMOR", hex(0x1FD0 if game == "X2" else 0x1FD1))
