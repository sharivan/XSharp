-- Observe the Sea Canthller and its linked actors in Mega Man X2 USA on BSNESv115+.
-- Pass an existing private output directory. Start from power-on.
local root, frames, geometry, combat = ...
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
local function frame(start, left)
  joypad.set({Start = start == true, Up = false, Down = false, Left = left == true, Right = false,
    A = false, B = false, X = false, Y = false, L = false, R = false, Select = false}, 1)
  emu.frameadvance()
end

local function captureGeometry(hooks)
  local vectors = assert(io.open(root .. "/polar.csv", "w"))
  local angles = assert(io.open(root .. "/angle.csv", "w"))
  vectors:write("frame,controlled,angle,magnitude,vx,vy\n")
  angles:write("frame,controlled,x,y,angle\n")
  local controlled, polarIndex, angleIndex = false, 0, 0
  local direction, magnitude, vx, dx, dy
  local savedX, savedY, savedAngle, savedMagnitude
  local magnitudes = {0x20, 0x80, 0x100, 0x180, 0x200, 0x300, 0x4000, 0x7FFF}
  local function hook(pc, callback)
    hooks[#hooks + 1] = event.on_bus_exec(function()
      local slot = emu.getregister("D")
      callback(slot, emu.getregister("A") & 0xFFFF)
    end, pc, "Sea Canthller geometry", "System Bus")
  end
  -- Read the CPU's stores and loads at the Cx4 boundary. The debugger's
  -- System Bus reads of the coprocessor registers do not expose these values.
  hook(0x07D8D0, function(slot)
    if not controlled then return end
    local x = ({256, 512, -256, -512})[math.floor(angleIndex / 512) % 4 + 1]
    local y = angleIndex % 512 - 256
    savedX, savedY = r16(slot + 5), r16(slot + 8)
    w16(slot + 5, (r16(0x1F53) - x) & 0xFFFF)
    w16(slot + 8, (r16(0x1F55) + y) & 0xFFFF)
  end)
  local function signed(n) return n >= 0x8000 and n - 0x10000 or n end
  hook(0x07D8D8, function(_, a) dx = signed(a) end)
  hook(0x07D8E1, function(_, a) dy = signed(a) end)
  hook(0x07D8F3, function(slot, a)
    if controlled then
      w16(slot + 5, savedX)
      w16(slot + 8, savedY)
    end
    angles:write(string.format("%d,%d,%d,%d,%d\n",
      emu.framecount() + 1, controlled and 1 or 0, dx, dy, a & 0x1FF))
    angleIndex = angleIndex + 1
  end)
  hook(0x07DB57, function(slot)
    if not controlled then return end
    savedAngle, savedMagnitude = r16(slot + 0x39), r16(slot + 0x37)
    w16(slot + 0x39, (polarIndex % 128) * 4)
    w16(slot + 0x37, magnitudes[math.floor(polarIndex / 128) % #magnitudes + 1])
  end)
  hook(0x07DB61, function(_, a) direction = a end)
  hook(0x07DB66, function(_, a) magnitude = a end)
  hook(0x07DB7E, function(_, a) vx = signed(a) end)
  hook(0x07DB83, function(slot, a)
    if controlled then
      w16(slot + 0x39, savedAngle)
      w16(slot + 0x37, savedMagnitude)
    end
    vectors:write(string.format("%d,%d,%d,%d,%d,%d\n",
      emu.framecount() + 1, controlled and 1 or 0, direction, magnitude, vx, signed(a)))
    polarIndex = polarIndex + 1
  end)
  return {
    beforeFrame = function(i)
      if i == 750 then
        controlled, polarIndex, angleIndex = true, 0, 0
        mark("Controlled geometry", emu.framecount() + 1)
      end
      if not controlled then return end
      for slot = 0xD18, 0x1098, 0x40 do
        if r8(slot) ~= 0 and r8(slot + 0x0A) == 0x29 then
          w24(slot + 4, 128 * 256)
          w24(slot + 7, 1200 * 256)
          return
        end
      end
    end,
    close = function()
      vectors:close()
      angles:close()
    end
  }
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
  local input = assert(io.open(root .. "/body-input.csv", "w"))
  input:write("frame,tick,playerX,attack,cooldown\n")
  local maps = assert(io.open(root .. "/maps.csv", "w"))
  maps:write("frame,tick,x,y,map\n")
  local hooks = {}
  local shots, beam, beamInputs, windows, beamStart
  local routeProbe = combat == "exit-early" or combat == "exit-late"
  local lifecycle, destroyed
  if routeProbe then
    lifecycle = assert(io.open(root .. "/lifecycle.csv", "w"))
    lifecycle:write("frame,tick,pc,slot,vx,vy,x,y,phase,state,step,cursor,countdown,life,playerX,attack,cooldown,rng,a,tempX,tempY\n")
    for _, pc in ipairs({0x07D80E, 0x07DA54, 0x07DA9E, 0x07DAA2, 0x07DB0F, 0x07DC0B,
                         0x08E11F, 0x08E161, 0x08E00A}) do
      hooks[#hooks + 1] = event.on_bus_exec(function()
        local slot = emu.getregister("D")
        if r8(slot + 0x0A) ~= 0x29 then return end
        local cursor = r16(slot + 0x35)
        local early = combat == "exit-early" and cursor == 0x0D
        local late = combat == "exit-late" and cursor == 0xDB and r8(slot + 2) == 0x0A
        if pc == 0x07D80E and not destroyed and (early or late) then
          w8(slot + 0x3F, 0)
          destroyed = emu.framecount() + 1
          mark("Controlled destruction", destroyed, cursor)
        end
        lifecycle:write(table.concat({emu.framecount() + 1, r8(0x9CC), string.format("%06X", pc), slot,
          r16(slot + 0x1A), r16(slot + 0x1C), r24(slot + 4), r24(slot + 7), r8(slot + 1),
          r8(slot + 2), r8(slot + 3), cursor, r8(slot + 0x33), r8(slot + 0x3F),
          r16(0x9DD), r8(slot + 0x3B), r8(slot + 0x3C), r16(0x9D6),
          emu.getregister("A") & 255, r16(0), r16(2)}, ",") .. "\n")
      end, pc, "Sea Canthller lifecycle", "System Bus")
    end
  end
  local beamVisual = combat == "beam-visual"
  local beamMove = combat == "beam-motion"
  if combat == "beam" or beamVisual or beamMove then
    beam = assert(io.open(root .. "/searchlight.csv", "w"))
    beam:write("frame,tick,pc,slot,step,angleWord,blend,command,partX,partY,playerX,playerY,playerVX,playerVY,player26,playerHealth,player0A62,window0,window1,windowMix,aim\n")
    for _, pc in ipairs({0x0391F9, 0x039233, 0x03925D, 0x039261, 0x039267, 0x0392B1,
                         0x0392CF, 0x0392F2, 0x039331, 0x03933B, 0x03934B, 0x03963F}) do
      hooks[#hooks + 1] = event.on_bus_exec(function()
        local slot = emu.getregister("D")
        local parent = r16(slot + 0x33)
        if pc == 0x039267 and not beamStart then
          beamStart = emu.framecount() + 1
          mark("Searchlight acquired", beamStart)
        end
        beam:write(table.concat({emu.framecount() + 1, r8(0x9CC), string.format("%06X", pc),
          slot, r8(slot + 3), r16(slot + 0x1E), r8(0xC5), r8(parent + 0x3B), r16(slot + 5), r16(slot + 8),
          r24(0x9DC), r24(0x9DF), r16(0x9F2), r16(0x9F4), r8(0x9FE), r8(0x9FF), r8(0xA62),
          r8(0x8ED), r8(0x8F4), r8(0x1FAB), r16(0x7F86)}, ",") .. "\n")
      end, pc, "Sea Canthller searchlight", "System Bus")
    end
    if beamVisual or beamMove then
      beamInputs = assert(io.open(root .. "/searchlight-inputs.csv", "w"))
      beamInputs:write("frame,tick,step,angleWord,bounces,x,y,playerX,playerY,camX,camY,health,hurt,command,disabled,teardown\n")
      for _, pc in ipairs({0x0391BF, 0x0391F9, 0x0392B1, 0x039375}) do
        hooks[#hooks + 1] = event.on_bus_exec(function()
          local slot = emu.getregister("D")
          beamInputs:write(table.concat({emu.framecount() + 1, r8(0x9CC), r8(slot + 3), r16(slot + 0x1E),
            r8(slot + 0x37), r16(slot + 5), r16(slot + 8), r16(0x9DD), r16(0x9E0),
            r16(0x1E5D), r16(0x1E60), r8(0x9FF), r8(0xA62), r8(r16(slot + 0x33) + 0x3B),
            r8(0x1F5D), r8(0x1F5A)}, ",") .. "\n")
        end, pc, "Sea Canthller searchlight inputs", "System Bus")
      end
    end
    if beamVisual then
      windows = assert(io.open(root .. "/searchlight-windows.csv", "w"))
      windows:write("frame,tick,camX,camY,sourceX,sourceY,leftAngle,rightAngle,width,blend,red,green,blue,left,right\n")
      local function edge(address)
        local bytes = memory.read_bytes_as_array(address, 225, "WRAM")
        local first = bytes[0] ~= nil and 0 or 1
        local hex = {}
        for row = 1, 225 do hex[row] = string.format("%02X", bytes[first + row - 1]) end
        return table.concat(hex)
      end
      hooks[#hooks + 1] = event.on_bus_exec(function()
        local tick = r8(0x9CC)
        local slot = emu.getregister("D")
        local narrow = r8(slot + 3) == 4
        local angle = r8(slot + 0x1F) - 128
        local spread = narrow and 0 or 16
        local address = (tick & 1) == 0 and 0x1E000 or 0x1E200
        windows:write(table.concat({emu.framecount() + 1, tick,
          r16(0x1E5D), r16(0x1E60), r16(slot + 5) + 23, r16(slot + 8) + 24,
          angle - spread, angle + spread, narrow and 256 or 0,
          r8(0xC5), r8(0xCB), r8(0xCC), r8(0xCD), edge(address), edge(address + 0x100)}, ",") .. "\n")
      end, 0x0396C7, "Sea Canthller Cx4 window output", "System Bus")
    end
  elseif combat and not routeProbe then
    assert(combat == "passive" or combat == "volley" or combat == "bubble" or combat == "volley-flight",
      "Unexpected combat probe")
    shots = assert(io.open(root .. "/projectiles.csv", "w"))
    shots:write("frame,tick,slot,id,kind,phase,state,step,x,y,vx,vy,frameId,script,remaining,flags,render,life,heading,turn,steeringTimer,playerX,playerY,camX,camY\n")
  end
  for _, pc in ipairs({0x07D762, 0x07D806, 0x07D860, 0x07D890, 0x07D8EA,
                       0x07D986, 0x07DA0A, 0x07DAEA, 0x07DB49, 0x07DB57,
                       0x03925D, 0x0392F2, 0x0393E5}) do
    hooks[#hooks + 1] = event.on_bus_exec(function()
      local registers = emu.getregisters()
      local slot = registers.D or emu.getregister("D")
      trace:write(string.format("%d,%d,%06X,%04X,%s,%d,%d,%d,%d,%d,%d,%d,%d,%d,%d\n",
        emu.framecount() + 1, r8(0x9CC), pc, slot, registers.DBR or registers.DB or "",
        registers.A, registers.X, registers.Y, r8(slot + 1), r8(slot + 2), r8(slot + 3),
        r16(slot + 0x35), r16(slot + 0x39), r16(0x1F53), r16(0x1F55)))
    end, pc, "Sea Canthller dispatch", "System Bus")
  end
  if combat == "volley-flight" then
    -- Keep the volley in flight long enough to observe the homing phase.
    -- Override only the camera and map rejection results, leaving motion,
    -- the player's inputs, contact and the lifetime counter intact.
    hooks[#hooks + 1] = event.on_bus_exec(function()
      emu.setregister("P", emu.getregister("P") & 0xFE)
    end, 0x03DE0D, "Sea Canthller controlled projectile bounds", "System Bus")
    hooks[#hooks + 1] = event.on_bus_exec(function()
      emu.setregister("A", emu.getregister("A") & 0xFF00)
    end, 0x03DE1B, "Sea Canthller controlled projectile terrain", "System Bus")
  end
  local combatCommand = ({volley = 2, bubble = 4, ["volley-flight"] = 2})[combat]
  local forcedCombat = false
  hooks[#hooks + 1] = event.on_bus_exec(function()
    local slot = emu.getregister("D")
    if combatCommand and not forcedCombat and r16(slot + 0x35) == 0x0D then
      w8(slot + 0x3B, combatCommand)
      forcedCombat = true
      mark("Controlled combat", emu.framecount() + 1, combatCommand)
    end
    input:write(string.format("%d,%d,%d,%d,%d\n", emu.framecount() + 1, r8(0x9CC),
      r16(0x9DD), r8(slot + 0x3B), r8(slot + 0x3C)))
  end, 0x07D80E, "Sea Canthller body inputs", "System Bus")
  hooks[#hooks + 1] = event.on_bus_exec(function()
    maps:write(string.format("%d,%d,%d,%d,%d\n", emu.framecount() + 1, r8(0x9CC),
      r16(0), r16(2), emu.getregister("A") & 0xFFFF))
  end, 0x2AA8C4, "Sea Canthller map writes", "System Bus")
  local calibration = geometry and captureGeometry(hooks)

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
    elseif routeProbe and not destroyed then
      -- Controlled traversal keeps X near the body so the original controller
      -- can reach later waypoints without a timed stage playthrough.
      for slot = 0xD18, 0x1098, 0x40 do
        if r8(slot) ~= 0 and r8(slot + 0x0A) == 0x29 then
          w24(0x9DC, (r16(slot + 5) + 20) * 256)
          w24(0x9DF, (r16(slot + 8) + 28) * 256)
          w16(0x9F2, 0)
          w16(0x9F4, 0)
          w8(0xA03, 0x78)
          break
        end
      end
    end
    if calibration then calibration.beforeFrame(i) end
    local moved = beamMove and beamStart and emu.framecount() >= beamStart and emu.framecount() < beamStart + 64
    frame(false, moved)
    if beamVisual and (i == 228 or i == 257 or i == 296 or i == 471) then
      client.screenshot(root .. "/frame-" .. emu.framecount() .. ".png")
    end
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
    if shots then
      for slot = 0x1318, 0x14D8, 0x40 do
        local id = r8(slot + 0x0A)
        if r8(slot) ~= 0 and (id == 0x12 or id == 0x13) then
          shots:write(table.concat({emu.framecount(), r8(0x9CC), slot, id, r8(slot + 0x0B),
            r8(slot + 1), r8(slot + 2), r8(slot + 3), r24(slot + 4), r24(slot + 7),
            r16(slot + 0x1A), r16(slot + 0x1C), r8(slot + 0x17) & 127, r16(slot + 0x14), r8(slot + 0x13),
            r8(slot + 0x0F), r8(slot + 0x0E), r8(slot + 0x3D), r8(slot + 0x39),
            r8(slot + 0x3C), r8(slot + 0x37), r16(0x9DD), r16(0x9E0), r16(0x1E5D), r16(0x1E60)}, ",") .. "\n")
        end
      end
    end
  end
  for _, hook in ipairs(hooks) do event.unregisterbyid(hook) end
  if calibration then calibration.close() end
  ticks:close()
  trace:close()
  input:close()
  maps:close()
  if shots then shots:close() end
  if beam then beam:close() end
  if beamInputs then beamInputs:close() end
  if windows then windows:close() end
  if lifecycle then lifecycle:close() end
  assert(not routeProbe or destroyed, "The route did not reach the requested destruction point")
  assert(not combatCommand or forcedCombat, "Controlled command did not run")
  assert(observedParent and observedChildren, "Capture did not activate the complete actor")
  mark("Complete", emu.framecount(), frames)
end
local ok, err = xpcall(main, debug.traceback)
if not ok then mark("Error", err) end
status:close()
client.exit()
