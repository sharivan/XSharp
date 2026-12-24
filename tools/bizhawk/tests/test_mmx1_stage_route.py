"""Exercise X1 Stage Select through the real Lua helper and a device-free menu."""

from pathlib import Path
import unittest

from lupa.lua54 import LuaError, LuaRuntime


SOURCE = Path(__file__).parents[1] / "MMX1_StageRoute.lua"
HARNESS = r"""
-- USA 449A, data bank $86. The last entry is the locked fortress.
local columns = {1,2,0,3,0,1,3,2,3} -- $9B79
local rows = {0,3,1,1,2,3,2,0,3}    -- $9B82
local cells = {                     -- $9B93
    0x80, 1,    8,    0x80,
    3,    0x80, 0x80, 4,
    5,    0x80, 0x80, 7,
    0x80, 6,    2,    9
}
local pad, previous, loading, boot
local function copy(t)
    local result = {}
    for k,v in pairs(t) do result[k] = v end
    return result
end
local function cell()
    local x,y = ram[0x1E4C],ram[0x1E4F]
    assert(x>=0 and x<=3 and y>=0 and y<=3, "invalid simulated cursor")
    return cells[1+4*y+x]
end
function menu(stage)
    ram = {[0xD1]=2, [0xD2]=0, [0xD3]=1, [0x1E49]=4, [0x1E65]=stage,
           [0x1E4C]=columns[stage], [0x1E4F]=rows[stage], [0x1F9B]=1}
    pad,previous,loading,boot = {},{},0,false
    states,files,images = {},{},{}
    frame,writes,selected,retained = 0,0,nil,0
end
function freshBoot()
    menu(1)
    ram[0xD1],ram[0xD3],ram[0x1E49],ram[0x1F9B] = 0,0,0,0
    boot = true
end
gameinfo = {getromhash=function() return "449A00631208FBCC8D58209E66D0D488674B7FB1" end}
movie = {isloaded=function() return false end}
memory = {
    read_u8=function(a,d) assert(d=="WRAM"); return ram[a] or 0 end,
    write_u8=function(a,v,d)
        assert(boot and d=="WRAM" and a==0x1F9B and v==1 and ram[a]==0)
        writes=writes+1
        ram[a]=v
    end
}
io.open = function(name,mode)
    assert(mode=="w")
    files[name]=""
    return {write=function(_,text) files[name]=files[name]..text end,
            flush=function() end, close=function() end}
end
client = {screenshot=function(name) images[name]=true end}
savestate = {
    save=function(name)
        states[name]={ram=copy(ram), previous=copy(previous), frame=frame}
        return true
    end,
    load=function(name)
        local state=assert(states[name], "missing menu snapshot")
        ram,previous,frame=copy(state.ram),copy(state.previous),state.frame
        return true
    end
}
joypad = {set=function(buttons,port) assert(port==1); pad=buttons end}
local function pressed(key) return pad[key] and not previous[key] end
-- $80:BF4D-BFDF wraps each axis and skips across the middle pair when
-- entering it from the other interior cell. Special cells retain $1E65.
local function move(axis,other,delta)
    local target=(ram[axis]+delta)&3
    if ram[other]~=0 and ram[other]~=3 and target==(delta==1 and 2 or 1) then
        target=target+delta
    end
    ram[axis]=target
    local id=cell()
    if id<0x80 and id~=9 then ram[0x1E65]=id else retained=retained+1 end
end
emu = {framecount=function() return frame end, frameadvance=function()
    frame=frame+1
    if boot then
        if frame==1 then
            ram[0xD1],ram[0xD3]=2,1
        else
            assert(ram[0x1F9B]==1, "intro flag missing at the Stage Select boundary")
            ram[0x1E49],boot=4,false
        end
    elseif loading>0 then
        loading=loading-1
        if loading==0 then
            ram[0xD2],ram[0xD3],ram[0x1F7A]=4,4,selected
            ram[0xBA9],ram[0xBCF]=2,16
        end
    elseif ram[0xD2]==0 then
        if pressed("Right") then move(0x1E4C,0x1E4F,1)
        elseif pressed("Left") then move(0x1E4C,0x1E4F,-1)
        elseif pressed("Up") then move(0x1E4F,0x1E4C,-1)
        elseif pressed("Down") then move(0x1E4F,0x1E4C,1)
        elseif pressed("Start") or pressed("B") then
            selected=cell()
            assert(selected>=1 and selected<=8, "selected a special cell using the stale ID")
            ram[0xD2],loading=2,12
        end
    end
    previous=copy(pad)
end}
menu(1)
"""


class X1StageRouteTests(unittest.TestCase):
    def setUp(self):
        self.lua = LuaRuntime()
        self.lua.execute(HARNESS)
        self.lua.globals().route = self.lua.execute(SOURCE.read_text(encoding="utf-8"))

    def test_stage_one_reaches_all_eight_stages_using_native_buttons(self):
        for stage in range(1, 9):
            with self.subTest(stage=stage):
                self.lua.globals().menu(1)
                self.lua.globals().route.selectStage("out", stage)
                self.assertEqual(self.lua.globals().selected, stage)
                self.assertTrue(self.lua.globals().route.ready(stage))
                self.lua.execute('assert(writes==0 and states["out/stage-ready.State"])')
                if stage == 4:
                    self.assertGreater(self.lua.globals().retained, 0)

    def test_retained_id_is_not_selected_at_a_corner_and_logic_only_needs_no_images(self):
        self.lua.execute("""
event = nil
freshBoot()
route.prepareStageSelect("out", false)
ram[0x1E4C],ram[0x1E4F]=0,0
assert(ram[0x1E65]==1)
route.selectStage("out",1,false)
assert(selected==1 and route.ready(1) and not next(images) and writes==1)
""")

    def test_invalid_menu_or_cursor_is_rejected_before_navigation(self):
        for address, value in ((0xD2, 4), (0x1E49, 0), (0x1E4C, 4), (0x1E4F, 255)):
            with self.subTest(address=hex(address)):
                self.lua.globals().menu(1)
                self.lua.globals().ram[address] = value
                with self.assertRaises(LuaError):
                    self.lua.globals().route.selectStage("out", 1)
                self.lua.execute("assert(frame==0 and writes==0 and not selected and not next(states))")

    def test_fresh_boot_uses_one_frame_boundary_write_without_execution_callbacks(self):
        for setup in ("event=nil", "event={}", 'event={on_bus_exec=function() error("unsupported") end}'):
            with self.subTest(setup=setup):
                self.lua.execute(setup)
                self.lua.execute(r"""
freshBoot()
route.prepareStageSelect("out")
assert(writes==1 and frame==2 and route.menuReady())
assert(states["out/stage-select.State"].ram[0x1F9B]==1)
local log=files["out/stage-select-setup.csv"]
assert(log:find("2,0,8091,0,1,frame-boundary,1",1,true))
""")


if __name__ == "__main__":
    unittest.main()
