-- Stage selection and same-stage checkpoint reload for Mega Man X2 (USA).
local route = {}
local revision = "637079014421563283CDED6AEAA0604597B2E33C"
local checkpointDirectory = 0x86A4C5
local directions = { Up=true, Down=true, Left=true, Right=true }

local function r8(a) return memory.read_u8(a, "WRAM") end
local function w8(a,v) memory.write_u8(a, v, "WRAM") end
local function rom16(a)
    return memory.read_u16_le((a >> 16 & 0x7F) * 0x8000 + (a & 0x7FFF), "CARTROM")
end

local function checkpointCount(stage)
    local start = rom16(checkpointDirectory + stage * 2)
    local finish = 0xFFFF
    for i=0,12 do
        local offset = rom16(checkpointDirectory + i * 2)
        if offset > start then finish = math.min(finish, offset) end
        finish = math.min(finish, rom16(checkpointDirectory + offset))
    end
    return (finish - start) / 2
end

function route.step(pad)
    joypad.set(pad or {}, 1)
    emu.frameadvance()
end

local function tap(button)
    for _=1,2 do route.step({[button]=true}) end
    for _=1,8 do route.step() end
end

function route.ready(stage,checkpoint)
    return r8(0xD1) == 4 and r8(0xD2) == 4 and r8(0x1FAD) == stage and
        r8(0x1FB4) == checkpoint and r8(0x9D9) == 2 and (r8(0x9FF) & 0x7F) > 0
end

local function waitForStage(stage,checkpoint,limit)
    for _=1,limit do
        if route.ready(stage, checkpoint) then return end
        route.step()
    end
    error(string.format("Stage %02X checkpoint %d did not become playable (mode %02X/%02X, stage %02X, checkpoint %d)",
        stage, checkpoint, r8(0xD1), r8(0xD2), r8(0x1FAD), r8(0x1FB4)))
end

function route.selectStage(state, stage, menuMoves, snapshot)
    assert(gameinfo.getromhash():upper() == revision, "Unexpected Mega Man X2 ROM revision")
    assert(not movie.isloaded(), "Use a private BizHawk session for an interactive route")
    assert(type(state) == "string", "Supply a save state taken on the native Stage Select screen")
    assert(math.type(stage) == "integer" and stage >= 1 and stage <= 8, "Expected a selectable Maverick stage")
    assert(type(menuMoves) == "table", "Supply directional inputs from the saved menu cursor")
    for _,button in ipairs(menuMoves) do assert(directions[button], "Unexpected Stage Select direction") end
    assert(savestate.load(state,true), "Could not load the Stage Select save state")
    assert(r8(0xD1) == 0 and r8(0xD2) == 1 and r8(0x1FD2) == 1,
        "Save state is outside the initialized Stage Select screen")
    if snapshot then snapshot("StageSelect") end
    for _,button in ipairs(menuMoves) do tap(button) end
    tap("Start")
    assert(r8(0x1FAD) == stage, "Stage Select confirmed a different Maverick")
    -- The original can run a preview with a temporary stage ID before loading checkpoint zero.
    waitForStage(stage, 0, 2400)
    if snapshot then snapshot("StageReady") end
end

function route.reloadCheckpoint(stage, checkpoint, snapshot)
    assert(math.type(stage) == "integer" and stage >= 1 and stage <= 8, "Expected a selectable Maverick stage")
    local count = checkpointCount(stage)
    assert(math.type(checkpoint) == "integer" and checkpoint >= 0 and checkpoint < count, "Invalid checkpoint")
    local current = r8(0x1FB4)
    assert(route.ready(stage, current), "Select the stage and wait for its initial spawn before changing checkpoints")
    if checkpoint == current then return end
    local lives = r8(0x1FB3)
    -- Reuse the current stage's death/reload path after its resources are initialized.
    w8(0x1FB3, math.max(1,lives))
    w8(0x1FB4, checkpoint)
    w8(0xD2, 6)
    w8(0xD6, 1)
    local ready, failure = pcall(waitForStage, stage, checkpoint, 1200)
    w8(0x1FB3, lives)
    if not ready then error(failure,0) end
    if snapshot then snapshot("CheckpointReady") end
end

return route
