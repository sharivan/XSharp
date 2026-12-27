"""Exercise the bounded scheduler callbacks without starting an emulator."""
import csv
from pathlib import Path
import tempfile
import unittest

from lupa.lua54 import LuaRuntime

if __package__:
    from . import capture_bizhawk_movie as capture
else:
    import capture_bizhawk_movie as capture


HOST = r"""
local frame, ticks, pc, sp = 0, 4294967340, 0x008100, 0x2FF
local dp, index = 0, 3
local mem = {[0x9CC]=41, [0x9CE]=255, [0x9CF]=5}
local function u8(a) return mem[a] or 0 end
local function u16(a) return u8(a) + u8(a+1)*256 end
local function u24(a) return u16(a) + u8(a+2)*65536 end
memory = {usememorydomain=function(name) return name=="WRAM" end,
  read_u8=u8, read_u16_le=u16, read_u24_le=u24, read_s16_le=u16,
  read_bytes_as_array=function() local b={} for i=0,8191 do b[i]=u8(i) end return b end}
movie = {isloaded=function() return true end}
client = {SetSoundOn=function() end, unpause=function() end, exit=function() end}
emu = {getsystemid=function() return "SNES" end, islagged=function() return false end,
  framecount=function() return frame end, totalexecutedcycles=function() return ticks end,
  getregisters=function() return {PC=pc, S=sp, D=dp, P=36, E=0, H=32, V=225, X=index, Y=2, A=1} end}
local exec, write
event = {
  on_bus_exec_any=function(f, name, domain)
    assert(not exec and domain=="System Bus") exec=f return "exec" end,
  on_bus_write=function(f, address, name, domain)
    assert(not write and address==nil and domain=="System Bus") write=f return "write" end,
  unregisterbyid=function(id)
    if id=="exec" then exec=nil elseif id=="write" then write=nil else error(id) end end}
local function visit(a)
  pc=a
  ticks=ticks+24
  if exec then exec(a) end
end
function emu.frameadvance()
  assert((exec~=nil)==(frame>=1 and frame<=2))
  assert((write~=nil)==(exec~=nil))
  if frame==1 then
    mem[0x18E2],mem[0x18EE],mem[0x18EF]=0x10,0x17,0x86
    dp=0x18D8
    visit(0x80F72B)
    visit(0x03EAC3)
    visit(0x80F72F)
    dp,index=0,0x18D8
    visit(0x00D42A)
    visit(0x00D484)
    visit(0x00D485)
    visit(0x00D49B)
    visit(0x7E2680)
    visit(0x00D2AA)
    visit(0x80B2DA)
    sp=0x2FB
    mem[sp+1],mem[sp+2],mem[sp+3],mem[sp+4]=0x24,0xDE,0xB2,0x80
    visit(x3 and 0x1FF3 or 0x1FEF)
    visit(0x7E2000)
    visit(0x7E2034)
    pc=0x7E2037
    write(0x0609CE, 255)
    write(0x7F09CE, 123)
    mem[0x7E2042 % 65536]=0x40
    visit(0x7E2042)
    sp=0x2FF
    visit(0x80B2DE)
  elseif frame==2 then
    sp=0x2FB
    visit(x3 and 0x1FF7 or 0x1FF3)
    visit(0x7E23C0)
    mem[0x2408]=0x40
    visit(0x7E2408)
    sp=0x2FF
    visit(0x80B2DE)
    visit(x3 and 0x812E or 0x812B)
    write(0x7E09CE, 0)
    mem[0x9CE]=0
    visit(x3 and 0x8108 or 0x8105)
    visit(0x00CE75)
    write(0x0009CC,42)
    mem[0x9CC]=42
  end
  frame=frame+1
end
"""


class SchedulerCaptureTests(unittest.TestCase):
    def test_default_has_no_extra_hooks(self):
        source = capture.lua_script(Path("unused"), 40)
        self.assertNotIn("scheduler.csv", source)
        self.assertNotIn("event.on_bus_", source)

    def test_rejects_out_of_range_or_oversized_window(self):
        for window in ((0, 1), (4, 3), (10, 51), (1, 33)):
            with self.subTest(window=window), self.assertRaises(ValueError):
                capture.lua_script(Path("unused"), 50, scheduler_window=window)

    def run_host(self, out, x3=False):
        lua = LuaRuntime()
        lua.globals().x3 = x3
        source = capture.lua_script(out, 4, scene_memory=True, scheduler_window=(2, 3), x3=x3)
        for forbidden in ("memory.write", "joypad.", "savestate.", "client.screenshot"):
            self.assertNotIn(forbidden, source)
        lua.execute(HOST)
        lua.execute(source)
        if (out / "error.txt").exists():
            self.fail((out / "error.txt").read_text())
        self.assertEqual("OK", (out / "done.txt").read_text())
        self.assertEqual(5 * 8192, (out / "scene-memory.bin").stat().st_size)
        with (out / "scheduler.csv").open(newline="") as stream:
            return list(csv.DictReader(stream))

    def test_native_interrupts_controls_and_mirrored_write_sites(self):
        for x3 in (False, True):
            with self.subTest(x3=x3), tempfile.TemporaryDirectory() as name:
                out = Path(name)
                rows = self.run_host(out, x3)
                self.assertEqual({"2", "3"}, {r["frame"] for r in rows})
                self.assertGreater(int(rows[0]["cycles"]), 2**32)
                events = {r["event"]: r for r in rows}
                self.assertEqual("80B2DA", events["nmi-vector"]["previous_pc"])
                self.assertEqual("80B2DE", events["nmi"]["stack_pc"])
                self.assertEqual("24", events["nmi"]["stack_p"])
                self.assertEqual("80B2DE", events["resume"]["pc"])
                self.assertEqual("7E23C0", events["irq"]["pc"])
                self.assertEqual("00812E" if x3 else "00812B", events["ack-slot"]["pc"])
                self.assertEqual(not x3, "main" in events)
                self.assertEqual(not x3, "sprite-record" in events)
                self.assertEqual(not x3, "handler" in events)
                if not x3:
                    self.assertEqual("03EAC3", events["handler"]["pc"])
                    self.assertEqual("80F72F", events["handler-return"]["pc"])
                    for key in ("handler", "sprite-record", "sprite-index", "sprite-fetch", "sprite-return"):
                        self.assertEqual(0x18D8, int(events[key]["actor"]))
                        self.assertEqual(0x10, int(events[key]["actor_id"]))
                        self.assertEqual(0x17, int(events[key]["sheet"]))
                        self.assertEqual(0x86, int(events[key]["image"]))
                    self.assertLess(int(events["cx4"]["cycles"]), int(events["cx4-return"]["cycles"]))
                writes = [r for r in rows if r["event"] == "write"]
                self.assertEqual(["0609CE", "7E09CE", "0009CC"], [r["address"] for r in writes])
                self.assertEqual("7E2034", writes[0]["pc"])
                self.assertEqual("7E2037", writes[0]["cpu_pc"])
                self.assertEqual("41", writes[-1]["logic"])
                self.assertEqual("42", rows[-1]["logic"])
                report = capture.scheduler_report(out, (2, 3))
                self.assertEqual([2], report["unchanged_logic_frames"])
                self.assertEqual(1, report["events"]["nmi"])
                self.assertEqual(1, report["events"]["irq"])

    def test_missing_terminal_boundary_is_not_complete(self):
        with tempfile.TemporaryDirectory() as name:
            out = Path(name)
            self.run_host(out)
            trace = out / "scheduler.csv"
            trace.write_text("\n".join(trace.read_text().splitlines()[:-1]) + "\n")
            with self.assertRaises(RuntimeError):
                capture.scheduler_report(out, (2, 3))


if __name__ == "__main__":
    unittest.main()
