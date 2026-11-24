"""Device-free checks of the ordered native stage-entry route. Requires lupa."""

from pathlib import Path
import unittest

from lupa.lua54 import LuaError, LuaRuntime


SOURCE = Path(__file__).parents[1] / "MMX2_StageRoute.lua"
HARNESS = r"""
ram = {[0x1FAD] = 3, [0x1FD2] = 1, [0xD2] = 1, [0x1FB3] = 2}
rom, writes, snapshots = {}, {}, {}
local directory = (0x86 & 0x7F)*0x8000 + (0xA4C5 & 0x7FFF)
for stage=0,12 do
    rom[directory+stage*2] = 26+stage*10
    rom[directory+26+stage*10] = 156
end
memory = {
    read_u8=function(a,d) assert(d=="WRAM"); return ram[a] or 0 end,
    read_u16_le=function(a,d) assert(d=="CARTROM"); return assert(rom[a]) end,
    write_u8=function(a,v,d)
        assert(d=="WRAM")
        assert(a==0x1FB4 or a==0x1FB3 or a==0xD2 or a==0xD6)
        ram[a]=v
        writes[#writes+1]=a
    end
}
local pad, selected, preview = {}, false, 0
joypad = {set=function(p,n) assert(n==1); pad=p end}
emu = {frameadvance=function()
    if (ram[0xD1] or 0)==0 and not selected and pad.Up then selected=true end
    if selected and ram[0x1FAD]==3 and (ram[0xD1] or 0)==0 and pad.Start then
        ram[0x1FAD]=1
        preview=14
    elseif preview>0 then
        preview=preview-1
        if preview>0 and preview<3 then ram[0xD1]=2; ram[0x1FAD]=13 end
        if preview==0 then
            ram[0x1FAD]=1; ram[0xD1]=4; ram[0xD2]=4; ram[0x9D9]=2; ram[0x9FF]=32
        end
    elseif ram[0xD2]==6 and not stall then
        ram[0xD2]=4
        ram[0x1FB3]=ram[0x1FB3]-1
    end
end}
savestate = {load=function(name)
    if name=="gameplay.State" then ram[0xD1]=4; ram[0xD2]=4 end
    return true
end}
gameinfo = {getromhash=function() return "637079014421563283CDED6AEAA0604597B2E33C" end}
movie = {isloaded=function() return false end}
function mark(label) snapshots[#snapshots+1]=label end
"""


class StageRouteTests(unittest.TestCase):
    def setUp(self):
        self.lua = LuaRuntime()
        self.lua.execute(HARNESS)
        self.lua.globals().route = self.lua.execute(SOURCE.read_text(encoding="utf-8"))

    def test_selects_with_buttons_then_reloads_in_same_stage(self):
        self.lua.execute(r"""
route.selectStage("menu.State",1,{"Up"},mark)
assert(#writes==0 and route.ready(1,0))
route.reloadCheckpoint(1,1,mark)
assert(route.ready(1,1) and ram[0x1FB3]==2)
route.reloadCheckpoint(1,3,mark)
assert(route.ready(1,3) and ram[0x1FB3]==2)
assert(table.concat(snapshots,",")=="StageSelect,StageReady,CheckpointReady,CheckpointReady")
""")

    def test_refuses_gameplay_save_or_checkpoint_before_stage_load(self):
        with self.assertRaisesRegex(LuaError, "outside the initialized Stage Select"):
            self.lua.execute('route.selectStage("gameplay.State",1,{"Up"})')
        with self.assertRaisesRegex(LuaError, "wait for its initial spawn"):
            self.lua.execute("route.reloadCheckpoint(1,1)")
        self.lua.execute("assert(#writes==0)")

    def test_restores_lives_after_a_checkpoint_timeout(self):
        self.lua.execute('route.selectStage("menu.State",1,{"Up"}); ram[0x1FB3]=0; stall=true')
        with self.assertRaisesRegex(LuaError, "did not become playable"):
            self.lua.execute("route.reloadCheckpoint(1,1)")
        self.lua.execute("assert(ram[0x1FB3]==0)")


if __name__ == "__main__":
    unittest.main()
