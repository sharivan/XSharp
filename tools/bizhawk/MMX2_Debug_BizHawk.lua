-- Mega Man X2 USA debug controls v0.3 for BizHawk 2.11 / BSNESv115+ and Snes9x.
-- Open from Tools > Lua Console. WRAM changes only; no ROM patches or CPU hooks.
-- Both cores keep their ordinary execution path. UI refresh is limited to 10 Hz.
-- Movement matches XSharp: 6 pixels/update, 15 with the configured Dash action;
-- reversing horizontal facing consumes one stationary horizontal update.
-- ROM-specific entry points are guarded by the complete ROM SHA-1.
local options = ...
if type(options) ~= "table" then options = {} end
local initiallyPaused = true
if client and client.ispaused then initiallyPaused = client.ispaused() end

assert(emu.getsystemid() == "SNES", "Abra Mega Man X2 USA no core SNES.")
assert(gameinfo.getromhash():upper() == "637079014421563283CDED6AEAA0604597B2E33C",
    "Este script requer a ROM original Mega Man X2 USA (SHA-1 637079014421563283CDED6AEAA0604597B2E33C).")
assert(memory.usememorydomain("WRAM"), "O core deve disponibilizar WRAM.")

-- The deprecated bit.* API logs a warning on every call in BizHawk 2.11.
-- Native Lua operators avoid both .NET interop and console repaint/log traffic.
local function bitand(a,b) return a & b end
local function bitor(a,b) return a | b end
-- Waterbox memory access has a nontrivial monitor cost in Snes9x. Read a few
-- small plain-WRAM blocks per callback and flush changed blocks once, instead
-- of entering the core separately for every field/byte. CPU execution is stopped
-- during these callbacks, so unchanged bytes remain those of the same snapshot.
local ramBlocks = {{start=0xD0,size=8},{start=0x9C8,size=192},{start=0x1E58,size=40},
    {start=0x1F18,size=157},{start=0xFFC2,size=1}}
local ramOwner, ramBatch = {}, false
for _, block in ipairs(ramBlocks) do
    for address=block.start,block.start+block.size-1 do ramOwner[address]=block end
end
local function r8(a)
    local block = ramBatch and ramOwner[a]
    if block then return block.bytes[a-block.start+1] end
    return memory.read_u8(a, "WRAM")
end
local function r16(a)
    if ramBatch then return r8(a)+r8(a+1)*256 end
    return memory.read_u16_le(a, "WRAM")
end
local function r24(a)
    if ramBatch then return r16(a)+r8(a+2)*65536 end
    return memory.read_u24_le(a, "WRAM")
end
local function w8(a, v)
    v = v % 256
    if r8(a) == v then return end
    local block = ramBatch and ramOwner[a]
    if block then block.bytes[a-block.start+1]=v;block.dirty=true
    else memory.write_u8(a, v, "WRAM") end
end
local function w16(a, v)
    v = v % 65536
    if ramBatch then w8(a,v);w8(a+1,math.floor(v/256));return end
    if r16(a) ~= v then memory.write_u16_le(a, v, "WRAM") end
end
local function w24(a, v)
    v = v % 16777216
    if ramBatch then w16(a,v);w8(a+2,math.floor(v/65536));return end
    if r24(a) ~= v then memory.write_u24_le(a, v, "WRAM") end
end
local header = memory.getmemorydomainsize("CARTROM") % 32768 == 512 and 512 or 0
local function rom8(a)
    return memory.read_u8(math.floor(a / 65536) % 128 * 32768 + a % 32768 + header, "CARTROM")
end
local function rom16(a) return rom8(a) + rom8(a + 1) * 256 end
local function rom24(a) return rom16(a) + rom8(a + 2) * 65536 end
local function clamp(n, low, high) return math.max(low, math.min(high, n)) end
local function signed16(n) return n >= 32768 and n - 65536 or n end



local P = 0x09D8
local checkpointBase = 0x86A4C5
local cameraAddresses = {0x1E66, 0x1E68, 0x1E6A, 0x1E6C, 0x1E6E, 0x1E70, 0x1E78, 0x1E7E}
local tool = {cameraUnlocked = false, noClip = false, maximumSpeed = false, closed = false,
    status = "Pronto. M: camera; N: no clip; Ctrl+N/P: checkpoints.", hookUpdates = 0}
local previousKeys, callbackIds, stageCache = {}, {}, {}
local cameraSaved, lastUnlocked, pendingCheckpoint
local lastStage = r8(0x1FAD)
local form, labels, buttons = nil, {}, {}
local function withRam(action)
    if not tool.cameraUnlocked and not tool.noClip and not pendingCheckpoint then action();return end
    for _, block in ipairs(ramBlocks) do
        block.bytes=memory.read_bytes_as_array(block.start,block.size,"WRAM");block.dirty=false
    end
    ramBatch=true
    local ok,failure=xpcall(action,debug.traceback)
    ramBatch=false
    if not ok then error(failure) end
    for _, block in ipairs(ramBlocks) do
        if block.dirty then memory.write_bytes_as_array(block.start,block.bytes,"WRAM") end
    end
end
local noClipSaved, flightState
local displayTicks, lastRefreshTick = 0, nil
local function normalPlay() return r8(0xD1) == 4 and r8(0xD2) == 4 end
local function ready() return normalPlay() and r8(P + 1) == 2 and bitand(r8(P + 0x27), 0x7F) > 0 and r8(0x1F37) == 0 end
local function stageData(stage)
    if stage > 12 then return nil end
    if stageCache[stage] then return stageCache[stage] end
    -- Stage pointer lists are not in stage-number order (Sponge/Stag share a
    -- boundary). Use the next greater list offset, not the next stage number.
    local start = rom16(checkpointBase + stage * 2)
    local finish = 65535
    for s = 0, 12 do
        local offset = rom16(checkpointBase + s * 2)
        if offset > start then finish = math.min(finish, offset) end
        finish = math.min(finish, rom16(checkpointBase + offset))
    end
    local count = (finish - start) / 2
    assert(count >= 1 and count <= 16 and count == math.floor(count), "Tabela de checkpoints invalida.")
    count = math.floor(count)
    local layout = rom24(0x868888 + stage * 3)
    local width, height = rom8(layout) * 256, rom8(layout + 1) * 256
    assert(width >= 256 and height >= 256, "Dimensoes do mapa invalidas.")
    local result = {count = count, width = width, height = height, checkpoints = {}}
    for cp = 0, count - 1 do
        local address = checkpointBase + rom16(checkpointBase + start + cp * 2)
        local x, y = rom16(address + 4), rom16(address + 6)
        -- Some native entries intentionally spawn outside the visible layout
        -- (Overdrive entry 4 starts at X=1F10 for a 1F00-wide map).
        result.checkpoints[cp] = {address = address, x = x, y = y,
            cameraX = rom16(address + 8), cameraY = rom16(address + 10)}
    end
    stageCache[stage] = result
    return result
end
tool.stageData = stageData

local function say(message)
    tool.status = message
    if not tool.closed and labels.status then forms.settext(labels.status, message) end
end
local function readCamera()
    local values = {}
    for i, address in ipairs(cameraAddresses) do values[i] = r16(address) end
    return values
end
local function restoreCamera()
    if cameraSaved and normalPlay() and cameraSaved.stage == r8(0x1FAD) then
        for i, address in ipairs(cameraAddresses) do w16(address, cameraSaved.values[i]) end
    end
    cameraSaved, lastUnlocked = nil, nil
end
function tool.toggleCamera()
    if tool.closed then return end
    if tool.cameraUnlocked then restoreCamera() end
    tool.cameraUnlocked = not tool.cameraUnlocked
    tool.prepare()
    say(tool.cameraUnlocked and "Travas internas da camera desativadas; limite externo do mapa preservado."
        or "Travas da camera restauradas.")
end
local function leaveNoClip()
    if normalPlay() and r8(P + 1) == 2 and bitand(r8(P + 0x27), 0x7F) > 0 then
        -- Resume ordinary falling, rather than resurrecting an obsolete ladder
        -- or wall-kick continuation at the new debug position.
        w8(P + 2, 8); w8(P + 3, 0)
        w16(P + 0x1A, 0); w16(P + 0x1C, 0)
        w8(P + 0x64, 0); w8(P + 0xA3, 0)
        if noClipSaved then w8(P + 0x6B, noClipSaved.invulnerability) end
    end
    noClipSaved, flightState = nil, nil
end
function tool.toggleNoClip()
    if tool.closed then return end
    if tool.noClip then leaveNoClip() end
    tool.noClip = not tool.noClip
    tool.prepare()
    say(tool.noClip and "No clip ativado: direcional, 6 px/update; Dash, 15 px/update."
        or "No clip desativado; fisica normal retomada.")
end
function tool.toggleMaximumSpeed()
    if tool.closed then return end
    tool.maximumSpeed = not tool.maximumSpeed
    tool.prepare()
    say(tool.maximumSpeed and "Boost fixo ativado: 15 px/update no no clip."
        or "Boost fixo desativado: 6 px/update; segure Dash para 15.")
end
function tool.changeCheckpoint(delta)
    if tool.closed then return end
    if not ready() and not pendingCheckpoint then say("Entre na fase e aguarde X terminar de aparecer."); return end
    local stage = r8(0x1FAD)
    local data = stageData(stage)
    if not data then say("Esta cena nao possui uma tabela de checkpoints suportada."); return end
    local current = pendingCheckpoint and pendingCheckpoint.target or r8(0x1FB4)
    local target = (current + delta) % data.count
    if not pendingCheckpoint then
        restoreCamera()
        if tool.noClip then leaveNoClip() end
        pendingCheckpoint = {stage = stage, target = target, age = 0, sawLoading = false, lives = r8(0x1FB3)}
        -- Native death/reload preparation handles video, event pools and stage
        -- resources. A temporary life guard is restored after each loading frame.
        w8(0xD2, 6); w8(0xD6, 1)
    else pendingCheckpoint.target = target end
    w8(0x1FB4, target)
    tool.prepare()
    say(string.format("Carregando checkpoint %d/%d pelo fluxo original, sem consumir vida...", target, data.count - 1))
end

local function unlockCamera()
    if tool.closed or not tool.cameraUnlocked or not normalPlay() then return end
    local data = stageData(r8(0x1FAD))
    if not data then return end
    local current = readCamera()
    if not cameraSaved then cameraSaved = {stage = r8(0x1FAD), values = current}
    elseif lastUnlocked then
        -- Keep newly authored trigger bounds while the visible camera is free.
        -- Effective bounds may interpolate, so detect changes in requests only.
        for i = 5, 8 do
            if current[i] ~= lastUnlocked[i] then
                cameraSaved.values[i] = current[i]
                local effective = i - 4
                cameraSaved.values[effective] = current[effective] ~= lastUnlocked[effective]
                    and current[effective] or current[i]
            end
        end
    end
    local bounds = {0, data.width - 256, 0, data.height - 224, 0, data.width - 256, 0, data.height - 224}
    for i, address in ipairs(cameraAddresses) do
        if current[i] ~= bounds[i] then w16(address,bounds[i]) end
    end
    lastUnlocked = bounds
end
function tool.prepare()
    if tool.closed then return end
    local stage = r8(0x1FAD)
    if stage ~= lastStage then
        tool.cameraUnlocked, tool.noClip, tool.maximumSpeed = false, false, false
        cameraSaved, lastUnlocked, pendingCheckpoint, noClipSaved, flightState = nil, nil, nil, nil, nil
        lastStage = stage
        say("Fase alterada: controles de depuracao desativados.")
    end
    if tool.noClip and ready() and not pendingCheckpoint then
        if not noClipSaved then noClipSaved = {health = bitand(r8(P + 0x27), 0x7F), invulnerability = r8(P + 0x6B)} end
        -- Native state 18 dispatches directly to RTS (08:A734). Its normal
        -- invulnerability path holds 6B, and 64 skips late CD5E collision.
        -- No CPU debugger, register changes or executable patches are needed.
        w8(P + 2, 0x18); w8(P + 3, 0); w8(P + 0x64, 1); w8(P + 0x6B, 1)
        w8(P + 0xA3, 0); w16(P + 0xA7, 0)
    end
    if pendingCheckpoint then
        w8(0x1FB4, pendingCheckpoint.target)
        -- Let native reload prepare every resource. A temporary extra life
        -- avoids game-over at zero lives; the completed frame restores the count.
        w8(0x1FB3, r8(0xD2) == 6 and math.max(1, pendingCheckpoint.lives) or pendingCheckpoint.lives)
    end
    unlockCamera()
end
local function padDown(pad, name) return pad[name] or pad["P1 " .. name] end
local function dashDown(pad)
    -- E536..E5A5 normalizes SNES buttons, then FFC2 maps the Dash action.
    -- Reading the current emulator pad avoids a one-update-old A0E value.
    local normalized = 0
    for _, entry in ipairs({{"B",128},{"Y",64},{"A",32},{"X",16},{"L",8},{"R",4},{"Select",2},{"Start",1}}) do
        if padDown(pad, entry[1]) then normalized = normalized + entry[2] end
    end
    local mask = r8(0xFFC2)
    return mask ~= 0 and bitand(normalized, mask) == mask
end
function tool.beforeFrame()
    tool.prepare()
    flightState = nil
    if tool.closed or not tool.noClip or not ready() or pendingCheckpoint then return end
    local data = stageData(r8(0x1FAD))
    if not data then return end
    -- Use the movie/controller input path rather than only physical host input.
    local pad = joypad.get(1)
    local speed = (tool.maximumSpeed or dashDown(pad)) and 15 or 6
    local horizontal = padDown(pad,"Left") and -1 or padDown(pad,"Right") and 1 or 0
    local vertical = padDown(pad,"Up") and -1 or padDown(pad,"Down") and 1 or 0
    local oldRight = bitand(r8(P + 0x11),0x40) ~= 0
    local newRight = horizontal ~= 0 and horizontal > 0 or horizontal == 0 and oldRight
    local dx = horizontal ~= 0 and newRight ~= oldRight and 0 or horizontal * speed
    local dy = vertical * speed
    if horizontal ~= 0 then
        local facing = newRight and 0x40 or 0
        w8(P + 0x69, facing); w8(P + 0x11,bitor(bitand(r8(P + 0x11),0xBF),facing))
    end
    local x,y = r24(P + 4),r24(P + 7)
    flightState = {x=clamp(x+dx*256,0,data.width*256-1),y=clamp(y+dy*256,0,data.height*256-1),vx=dx*256,vy=-dy*256}
    w16(P + 0x22,math.floor(x/256)); w16(P + 0x24,math.floor(y/256))
    w24(P + 4,flightState.x);w24(P + 7,flightState.y)
    w16(P + 0x1A,flightState.vx);w16(P + 0x1C,flightState.vy)
    tool.hookUpdates = tool.hookUpdates + 1
end
local function controlDown(keys)
    return keys.Control or keys.ControlKey or keys.Ctrl or keys.LeftControl or keys.RightControl
        or keys.LControlKey or keys.RControlKey or keys.ControlLeft or keys.ControlRight
end
function tool.poll(keys)
    if tool.closed then return end
    local ctrl = controlDown(keys)
    if keys.M and not previousKeys.M and not ctrl then tool.toggleCamera() end
    if keys.N and not previousKeys.N then
        if ctrl then tool.changeCheckpoint(1) else tool.toggleNoClip() end
    end
    if keys.P and not previousKeys.P and ctrl then tool.changeCheckpoint(-1) end
    previousKeys = keys
end
local function observeFrame()
    if tool.closed then return end
    displayTicks = displayTicks + 1
    if flightState and noClipSaved and tool.noClip and not pendingCheckpoint and r8(0x1FAD) == lastStage then
        -- Camera clamps and camera abyss damage run independently of player
        -- movement. Repair only this debug frame, before any native death tick.
        w24(P + 4,flightState.x);w24(P + 7,flightState.y)
        w16(P + 0x1A,flightState.vx);w16(P + 0x1C,flightState.vy)
        w8(P + 0x27,noClipSaved.health);w8(P + 0xA3,0)
        if r8(0xD1)==4 and r8(0xD2)==6 then w8(0xD2,4);w8(0xD6,0) end
    end
    if pendingCheckpoint then w8(0x1FB3,pendingCheckpoint.lives) end
    local stage = r8(0x1FAD)
    if stage ~= lastStage then
        tool.cameraUnlocked, tool.noClip, tool.maximumSpeed = false, false, false
        cameraSaved, lastUnlocked, pendingCheckpoint, noClipSaved, flightState = nil, nil, nil, nil, nil
        lastStage = stage
        say("Fase alterada: controles de depuracao desativados.")
    end
    if pendingCheckpoint then
        local job = pendingCheckpoint
        job.age = job.age + 1
        if not normalPlay() then job.sawLoading = true end
        if job.age > 900 then pendingCheckpoint = nil; say("Recarga nao terminou em 900 quadros; pedido cancelado.")
        elseif job.sawLoading and ready() then
            pendingCheckpoint = nil
            say(string.format("Checkpoint %d carregado. Vida e recursos recarregados pelo jogo.", job.target))
        end
    end
    -- Stage triggers may author new requests during the frame. Retain them for
    -- restoration, then reassert the debug bounds without re-running preparation.
    unlockCamera()
end
function tool.refresh(force)
    if tool.closed or not form then return end
    if not force and lastRefreshTick and displayTicks - lastRefreshTick < 6 then return end
    lastRefreshTick = displayTicks
    local stage = r8(0x1FAD)
    local data = stageData(stage)
    local target = pendingCheckpoint and pendingCheckpoint.target or r8(0x1FB4)
    forms.settext(labels.stage, string.format("Fase: %02X    Checkpoint: %d / %s    Modo: %02X/%02X",
        stage, target, data and tostring(data.count - 1) or "?", r8(0xD1), r8(0xD2)))
    forms.settext(labels.player, string.format("X: %9.4f  Y: %9.4f    Estado: %02X/%02X",
        r24(P + 4) / 256, r24(P + 7) / 256, r8(P + 2), r8(P + 3)))
    forms.settext(labels.speed, string.format("VX: %+8.4f  VY: %+8.4f (positivo para cima)    HP: %d",
        signed16(r16(P + 0x1A)) / 256, signed16(r16(P + 0x1C)) / 256, r8(P + 0x27)))
    forms.settext(labels.camera, string.format("Camera: %04X,%04X    Limites X: %04X..%04X  Y: %04X..%04X",
        r16(0x1E5D), r16(0x1E60), r16(0x1E66), r16(0x1E68), r16(0x1E6A), r16(0x1E6C)))
    local fast = tool.maximumSpeed or bitand(r8(P + 0x36), 0x80) ~= 0
    forms.settext(labels.debug, string.format("Camera livre: %s   No clip: %s   Velocidade: %d px/update\nRNG: %04X   Contador logico: %02X   Updates no clip: %d",
        tool.cameraUnlocked and "SIM" or "NAO", tool.noClip and "SIM" or "NAO", fast and 15 or 6,
        r16(0x9D6), r8(0x9CC), tool.hookUpdates))
    forms.settext(buttons.camera, tool.cameraUnlocked and "M - Restaurar travas da camera" or "M - Liberar travas da camera")
    forms.settext(buttons.noclip, tool.noClip and "N - Desativar no clip" or "N - Ativar no clip")
    forms.settext(buttons.boost, tool.maximumSpeed and "Usar velocidade normal (6)" or "Fixar velocidade maxima (15)")
end
function tool.shutdown()
    if tool.closed then return end
    restoreCamera()
    if tool.noClip then leaveNoClip() end
    tool.closed = true
    for _, id in ipairs(callbackIds) do event.unregisterbyid(id) end
    if form then pcall(forms.destroy, form) end
end
callbackIds[#callbackIds + 1] = event.onframestart(function() withRam(tool.beforeFrame) end, "XSharp X2 debug - input")
callbackIds[#callbackIds + 1] = event.onframeend(function() withRam(observeFrame) end, "XSharp X2 debug - frame")
callbackIds[#callbackIds + 1] = event.onloadstate(function()
    -- A loaded state owns its RAM: never restore a snapshot from the old state.
    tool.cameraUnlocked, tool.noClip, tool.maximumSpeed = false, false, false
    cameraSaved, lastUnlocked, pendingCheckpoint, previousKeys, noClipSaved, flightState = nil, nil, nil, {}, nil, nil
    lastStage = r8(0x1FAD)
    say("Save state carregado: controles desativados; nenhuma escrita aplicada ao state.")
end, "XSharp X2 debug - state")
callbackIds[#callbackIds + 1] = event.onexit(tool.shutdown, "XSharp X2 debug - exit")

if not options.noForm then
    form = forms.newform(650, 430, "Mega Man X2 USA - XSharp debug v0.3", tool.shutdown)
    forms.label(form, "X2 USA | BizHawk 2.11: BSNESv115+ / Snes9x | v0.3 sem hooks de CPU", 12, 10, 615, 23)
    buttons.camera = forms.button(form, "M - Liberar travas da camera", tool.toggleCamera, 12, 41, 305, 32)
    buttons.noclip = forms.button(form, "N - Ativar no clip", tool.toggleNoClip, 327, 41, 305, 32)
    buttons.boost = forms.button(form, "Fixar velocidade maxima (15)", tool.toggleMaximumSpeed, 12, 82, 305, 32)
    forms.label(form, "Ou segure o botao Dash configurado no jogo.", 327, 87, 305, 24)
    forms.button(form, "Ctrl+P - Checkpoint anterior", function() tool.changeCheckpoint(-1) end, 12, 123, 305, 32)
    forms.button(form, "Ctrl+N - Proximo checkpoint", function() tool.changeCheckpoint(1) end, 327, 123, 305, 32)
    labels.stage = forms.label(form, "", 12, 170, 620, 24, true)
    labels.player = forms.label(form, "", 12, 197, 620, 24, true)
    labels.speed = forms.label(form, "", 12, 224, 620, 24, true)
    labels.camera = forms.label(form, "", 12, 251, 620, 24, true)
    labels.debug = forms.label(form, "", 12, 278, 620, 48, true)
    labels.status = forms.label(form, tool.status, 12, 334, 620, 54)
    tool.form = form
end
tool.refresh()
-- Opening a modeless form can pause an emulator configured to pause on focus
-- loss. Preserve a running session, but never unpause a deliberately paused one.
if not initiallyPaused then client.unpause() end
if options.manual then return tool end
local ok, failure = xpcall(function()
    while not tool.closed do
        tool.poll(input.get())
        tool.refresh()
        -- Yield without requesting forced frame steps while the user is paused.
        emu.yield()
    end
end, debug.traceback)
tool.shutdown()
if not ok then error(failure) end
