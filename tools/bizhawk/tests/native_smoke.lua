-- Opt-in real-emulator regression. The Python driver supplies private paths.
-- This intentionally manipulates a private emulator session, not a source movie.
local config = assert(..., "Use run_native_smoke.py with an isolated emulator.")
local output = assert(io.open(config.output .. "/native-results.txt", "w"))
local function log(message) output:write(message .. "\n");output:flush() end
local function r8(a) return memory.read_u8(a,"WRAM") end
local function r16(a) return memory.read_u16_le(a,"WRAM") end
local function r24(a) return memory.read_u24_le(a,"WRAM") end
local function w8(a,v) memory.write_u8(a,v,"WRAM") end
local function w24(a,v) memory.write_u24_le(a,v,"WRAM") end
local function pad(values)
    local buttons={Up=false,Down=false,Left=false,Right=false,A=false,B=false,X=false,Y=false,L=false,R=false,Start=false,Select=false}
    for key,value in pairs(values or {}) do buttons[key]=value end
    joypad.set(buttons,1)
end
local tool
local function frame(values)
    pad(values);emu.frameadvance()
    if tool then input.get();tool.poll({});tool.refresh() end
end
local function run()
    assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")
    client.SetSoundOn(false)
    if config.state then savestate.load(config.state)
    elseif movie.isloaded() then movie.stop()
    else
        client.unpause()
        for i=1,1800 do frame({Start=i%120<4}) end
        assert(r8(0xD1)==4 and r8(0xD2)==4,"Cold boot did not reach gameplay.")
        -- Complete normal initialization before requesting another stage.
        w8(0x1FAD,2);w8(0x1FB4,1);w8(0x1FB3,2);w8(0xD2,6);w8(0xD6,1)
        for _=1,900 do frame();if r8(0xD2)==4 and r8(0x9D9)==2 then break end end
    end
    assert(r8(0x1FAD)==2 and r8(0xD1)==4 and r8(0xD2)==4)
    client.unpause()
    local state=config.output.."/ready.State"
    savestate.save(state)
    local samples=config.samples or 600
    local function benchmark(name, moving)
        local started=os.clock()
        for i=1,samples do frame(moving and ((i%60<30) and {Right=true,A=true} or {Left=true,A=true}) or nil) end
        local elapsed=os.clock()-started
        log(string.format("%s: %d frames / %.6f seconds = %.3f fps",name,samples,elapsed,samples/elapsed))
        return {frames=samples,seconds=elapsed,fps=samples/elapsed}
    end
    local baseline=benchmark("baseline")
    savestate.load(state);client.unpause()
    tool=assert(loadfile(config.tool))({manual=true})
    client.unpause()
    assert(forms.gettext(tool.form):find("v0.3"))
    local expectedCounts={6,5,3,6,3,8,5,5,4,3,2,3,10}
    for stage=0,12 do assert(tool.stageData(stage).count==expectedCounts[stage+1]) end
    local x,y=r24(0x9DC),r24(0x9DF)
    w8(0x9E9,(r8(0x9E9)&0xBF)|0x40);w8(0xA41,0x40)
    tool.toggleNoClip();frame({Right=true});assert(r24(0x9DC)==x+1536 and r24(0x9DF)==y)
    x=r24(0x9DC);frame({Right=true,A=true});assert(r24(0x9DC)==x+3840)
    x=r24(0x9DC);frame({Left=true});assert(r24(0x9DC)==x)
    frame({Left=true});assert(r24(0x9DC)==x-1536)
    log("PASS: 6/15-pixel movement, retained fractions and one-update reversal")
    local health=r8(0x9FF)&0x7F
    y=r24(0x9DF)
    for _=1,20 do frame({Down=true,A=true}) end
    assert(r24(0x9DF)==y+20*3840 and r8(0x9FF)==health and r8(0xD2)==4)
    w24(0x9DF,y)
    log("PASS: floor/abyss traversal without entering the native death update")
    -- Camera restoration has its own unchanged stage/trigger starting state.
    savestate.load(state);client.unpause()
    for _=1,30 do frame() end
    tool.toggleNoClip()
    local original={r16(0x1E6E),r16(0x1E70),r16(0x1E78),r16(0x1E7E)}
    tool.toggleCamera();frame()
    assert(r16(0x1E6E)==0 and r16(0x1E70)==6144 and r16(0x1E78)==0 and r16(0x1E7E)==1056)
    tool.toggleCamera()
    assert(r16(0x1E6E)==original[1] and r16(0x1E70)==original[2] and r16(0x1E78)==original[3] and r16(0x1E7E)==original[4])
    tool.toggleCamera()
    log("PASS: camera map bounds and restoration")
    local idle=benchmark("no_clip_camera_form_idle")
    local moving=benchmark("no_clip_camera_form_moving",true)
    tool.toggleNoClip();w8(0x1FB3,0)
    local function checkpoint(delta)
        local target=(r8(0x1FB4)+delta)%3
        tool.changeCheckpoint(delta)
        local completed=false
        for _=1,900 do frame();if tool.status:find("carregado%.") then completed=true;break end end
        assert(completed and r8(0x1FB4)==target and r8(0x1FB3)==0)
        assert(r16(0x9DD)==tool.stageData(2).checkpoints[target].x)
    end
    checkpoint(1);checkpoint(-1)
    log("PASS: next/previous native checkpoint reload at zero lives")
    tool.shutdown();assert(tool.closed)
    local report=assert(io.open(config.output.."/native-report.json","w"))
    report:write(string.format('{"core":"%s","rom_sha1":"%s","samples_per_phase":%d,"baseline_fps":%.6f,"idle_fps":%.6f,"moving_fps":%.6f,"passed":true,"scope":"Private Sponge integration, live modeless form, sound disabled, GDI; performance is environment-specific and not original-game parity."}\n',
        config.core,gameinfo.getromhash(),samples,baseline.fps,idle.fps,moving.fps))
    report:close();log("PASS")
end
local ok,failure=xpcall(run,debug.traceback)
if tool then tool.shutdown() end
if not ok then log(failure) end
output:close();client.exit()
