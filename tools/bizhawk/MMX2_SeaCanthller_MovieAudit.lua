-- Read-only Sea Canthller trace for an already loaded X2 USA BizHawk movie.
-- Pass a private output directory and the number of recorded input rows.
local output, inputFrames = ...
assert(output and inputFrames, "Expected output directory and input frame count")

local function r8(address) return memory.read_u8(address, "WRAM") end
local function r16(address) return memory.read_u16_le(address, "WRAM") end
local function r24(address) return memory.read_u24_le(address, "WRAM") end
local function csv(file, ...)
  file:write(table.concat({...}, ",") .. "\n")
end

local status = assert(io.open(output .. "/boot.txt", "w"))
local scene = assert(io.open(output .. "/scene.csv", "w"))
local calls = assert(io.open(output .. "/calls.csv", "w"))
local snapshots = assert(io.open(output .. "/snapshots.csv", "w"))
scene:write("frame,lag,stage,mode,submode,logic,playerX,playerY,playerHP,camX,camY,cgram,bodySlot,bodyX,bodyY,bodyVX,bodyVY,bodyPhase,bodyState,bodyStep,cursor,countdown,health,attack,cooldown\n")
calls:write("frame,logic,pc,slot,role,accumulator,indexX,rng,bodyX,bodyY,bodyVX,bodyVY,phase,state,step,cursor,countdown,hp,param0,param2,param4\n")
snapshots:write("frame,reason,stage,camX,camY,cgram,vram\n")

local function main()
  assert(movie.isloaded(), "Start BizHawk with the original movie already loaded")
  assert(emu.framecount() <= 1, "Movie capture started after the first input")
  assert(gameinfo.getromhash():upper() == "637079014421563283CDED6AEAA0604597B2E33C", "Unexpected ROM revision")
  client.SetSoundOn(false)
  client.unpause()

  local hooks, shot = {}, nil
  local bodySlot, sawBody, absent = nil, false, false
  local function register(pc, role)
    hooks[#hooks + 1] = event.on_bus_exec(function()
      if r8(0x1FAD) ~= 3 then return end
      local slot = emu.getregister("D")
      local parent = role == "child" and r16(slot + 0x33) or slot
      if role ~= "map" and r8(parent + 0x0A) ~= 0x29 then return end
      if role == "map" and ((r16(0x00) ~= 296 and r16(0x02) ~= 1352) or not sawBody) then return end
      csv(calls, emu.framecount() + 1, r8(0x9CC), string.format("%06X", pc), slot, role,
        emu.getregister("A") & 255, emu.getregister("X"), r16(0x09D6),
        r24(parent + 4), r24(parent + 7), r16(parent + 0x1A), r16(parent + 0x1C), r8(parent + 1), r8(parent + 2),
        r8(parent + 3), r16(parent + 0x35), r8(parent + 0x33), r8(parent + 0x3F),
        r16(0x00), r16(0x02), r16(0x04))
      if pc == 0x039267 and not shot then shot = "searchlight" end
      if pc == 0x07DA54 then shot = "destruction" end
    end, pc, "Sea Canthller movie audit", "System Bus")
  end
  for _, pc in ipairs({0x07D80E, 0x07D890, 0x07D986, 0x07DA54, 0x07DA9E, 0x07DAEA,
                        0x07DAFC, 0x07DB0F, 0x07DC0B, 0x08E11F, 0x08E161, 0x08E00A}) do
    register(pc, "body")
  end
  for _, pc in ipairs({0x03925D, 0x039267, 0x0392F2, 0x03933B, 0x03934B, 0x0393E5}) do
    register(pc, "child")
  end
  register(0x2AA8C4, "map")

  local prevStage, prevBucket, prevPhase
  local seenSnapshot = {}
  local function snapshot(frame, reason, stage, cgram)
    if seenSnapshot[reason] then return end
    seenSnapshot[reason] = true
    csv(snapshots, frame, reason, stage, r16(0x1E5D), r16(0x1E60), cgram,
      memory.hash_region(0, memory.getmemorydomainsize("VRAM"), "VRAM"))
    client.screenshot(string.format("%s/frame-%04d-%s.png", output, frame, reason))
  end
  while true do
    local frame, stage = emu.framecount(), r8(0x1FAD)
    local cameraY = r16(0x1E60)
    local cgram = memory.hash_region(0, 0x200, "CGRAM")
    bodySlot = nil
    if stage == 3 then
      for slot = 0xD18, 0x1098, 0x40 do
        if r8(slot) ~= 0 and r8(slot + 0x0A) == 0x29 then
          bodySlot = slot
          break
        end
      end
      if prevStage ~= 3 then snapshot(frame, "stage", stage, cgram) end
      local bucket = cameraY // 256
      if bucket ~= prevBucket then snapshot(frame, "camera-y-" .. bucket, stage, cgram) end
      prevBucket = bucket
      if bodySlot then
        if not sawBody then snapshot(frame, "body", stage, cgram) end
        sawBody = true
        local phase = r8(bodySlot + 2)
        if phase ~= prevPhase then snapshot(frame, "body-phase-" .. phase, stage, cgram) end
        prevPhase = phase
      elseif sawBody and not absent then
        snapshot(frame, "body-absent", stage, cgram)
        absent = true
      end
      if shot then snapshot(frame, shot, stage, cgram) shot = nil end
    end
    local slot = bodySlot or 0
    local function body(reader, offset) return bodySlot and reader(slot + offset) or 0 end
    csv(scene, frame, emu.islagged() and 1 or 0, stage, r8(0xD1), r8(0xD2), r8(0x9CC), r24(0x9DC), r24(0x9DF),
      r8(0x9FF), r16(0x1E5D), cameraY, cgram, slot, body(r24, 4), body(r24, 7), body(r16, 0x1A), body(r16, 0x1C),
      body(r8, 1), body(r8, 2), body(r8, 3), body(r16, 0x35), body(r8, 0x33), body(r8, 0x3F), body(r8, 0x3B), body(r8, 0x3C))
    prevStage = stage
    if frame == inputFrames then break end
    if frame % 600 == 0 then
      csv(status, frame, stage, r16(0x09DD), r16(0x09E0), slot)
      status:flush() scene:flush() calls:flush() snapshots:flush()
    end
    emu.frameadvance()
  end
  for _, id in ipairs(hooks) do event.unregisterbyid(id) end
  if not sawBody then error("No Sea Canthller body was observed in the recorded inputs") end
  csv(status, "Complete", emu.framecount())
end

local ok, err = xpcall(main, debug.traceback)
if not ok then status:write("Error " .. err .. "\n") end
status:close() scene:close() calls:close() snapshots:close()
client.exit()
