-- Observe the Sea Canthller and its linked actors in Mega Man X2 USA on BSNESv115+.
-- Pass an existing private output directory. Start from power-on.
local root, frames = ...
frames = frames or 1800
assert(root, "Expected a private output directory")
local status = assert(io.open(root .. "/boot.txt", "w"))
local function mark(...)
  status:write(table.concat({...}, " ") .. "\n")
  status:flush()
end
local function r8(a) return memory.read_u8(a, "WRAM") end
local function r16(a) return memory.read_u16_le(a, "WRAM") end
local function r24(a) return memory.read_u24_le(a, "WRAM") end
local function w8(a, value) memory.write_u8(a, value, "WRAM") end
local function w16(a, value) memory.write_u16_le(a, value, "WRAM") end
local function w24(a, value) memory.write_u24_le(a, value, "WRAM") end
local function active(stage)
  return r8(0xD1) == 4 and r8(0xD2) == 4 and r8(0x9D9) == 2 and r8(0x1FAD) == stage
end
local function frame(start)
  joypad.set({Start = start == true, Up = false, Down = false, Left = false, Right = false,
    A = false, B = false, X = false, Y = false, L = false, R = false, Select = false}, 1)
  emu.frameadvance()
end
local function main()
  assert(gameinfo.getromhash():upper() == "637079014421563283CDED6AEAA0604597B2E33C", "Unexpected ROM revision")
  client.SetSoundOn(false)
  client.unpause()
  for i = 1, 1800 do
    frame(i % 120 < 4)
    if active(0) then break end
  end
  assert(active(0), "Intro boot did not finish")
  for _ = 1, 504 do frame() end

  local ticks = assert(io.open(root .. "/actors.csv", "w"))
  ticks:write("frame,tick,slot,id,phase,substate,step,x,y,vx,vy,w33,w35,w37,w39,hp,flags,camX,camY\n")
  local trace = assert(io.open(root .. "/dispatch.csv", "w"))
  trace:write("frame,tick,pc,slot,dbr,a,x,y,phase,substate,step,route,angle,targetX,targetY\n")
  local hooks = {}
  for _, pc in ipairs({0x07D762, 0x07D806, 0x07D860, 0x07D890, 0x07D8EA,
                       0x07D986, 0x07DAEA, 0x07DB57}) do
    hooks[#hooks + 1] = event.on_bus_exec(function()
      local registers = emu.getregisters()
      local slot = registers.D or emu.getregister("D")
      trace:write(string.format("%d,%d,%06X,%04X,%s,%d,%d,%d,%d,%d,%d,%d,%d,%d,%d\n",
        emu.framecount() + 1, r8(0x9CC), pc, slot, registers.DBR or registers.DB or "",
        registers.A, registers.X, registers.Y, r8(slot + 1), r8(slot + 2), r8(slot + 3),
        r16(slot + 0x35), r16(slot + 0x39), r16(0x1F53), r16(0x1F55)))
    end, pc, "Sea Canthller dispatch", "System Bus")
  end

  -- Use normal checkpoint setup to load the stage, graphics and SPC banks.
  w8(0x1FAD, 3)
  w8(0x1FB4, 1)
  w8(0x1FB3, 2)
  w8(0xD2, 6)
  w8(0xD6, 1)
  for _ = 1, 900 do
    frame()
    if active(3) then break end
  end
  assert(active(3), "Stage 03 did not load")
  mark("Checkpoint", emu.framecount(), r16(0x9DD), r16(0x9E0))
  local observedParent = false
  local observedChildren = false
  for i = 1, frames do
    if i <= 48 then
      -- Bring the camera to the placement at (384, 1216). Actor code and
      -- actor fields run without intervention after the checkpoint load.
      w24(0x9DC, 368 * 256)
      w24(0x9DF, math.min(1168, 992 + i * 5) * 256)
      w16(0x9F2, 0)
      w16(0x9F4, 0)
      w8(0xA03, 0x78)
    end
    frame()
    for slot = 0xD18, 0x1098, 0x40 do
      local id = r8(slot + 0x0A)
      if r8(slot) ~= 0 and (id == 0x29 or id == 0x2A) then
        observedParent = observedParent or id == 0x29
        observedChildren = observedChildren or id == 0x2A
        ticks:write(table.concat({emu.framecount(), r8(0x9CC), slot, id, r8(slot + 1),
          r8(slot + 2), r8(slot + 3), r24(slot + 4), r24(slot + 7), r16(slot + 0x1A),
          r16(slot + 0x1C), r16(slot + 0x33), r16(slot + 0x35), r16(slot + 0x37),
          r16(slot + 0x39), r8(slot + 0x3F), r8(slot + 0x11), r16(0x1E5D), r16(0x1E60)}, ",") .. "\n")
      end
    end
  end
  for _, hook in ipairs(hooks) do event.unregisterbyid(hook) end
  ticks:close()
  trace:close()
  assert(observedParent and observedChildren, "Capture did not activate the complete actor")
  mark("Complete", emu.framecount(), frames)
end
local ok, err = xpcall(main, debug.traceback)
if not ok then mark("Error", err) end
status:close()
client.exit()
