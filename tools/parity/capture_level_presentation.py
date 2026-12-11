"""Read-only X2 level palette/scroll/shake probe using the movie's original core.

Uses the existing private-desktop launcher and preserves the original movie/config.
No inputs or WRAM writes are substituted. The output is research data, not an
XSharp/original parity verdict. See docs/levels/native-level-animation.md.
"""
import argparse
import importlib.util
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PROBE = r'''
 local scene=assert(io.open(ROOT..'stage-memory.bin','wb'))
 local writes=assert(io.open(ROOT..'stage-writes.csv','w'))
 writes:write('frame,address,value,pc,a,x,y,d,p\n')
 local handle=event.on_bus_write(function(address,value)
  local a=address%65536
  if emu.framecount()>=140 and ((a>=0x1E7A and a<0x1EC0) or
     (a>=0x1F3A and a<0x1F60) or (a>=0x210D and a<=0x2110)) then
   writes:write(string.format('%d,%06X,%02X,%06X,%04X,%04X,%04X,%04X,%02X\n',
    emu.framecount()+1,address,value%256,emu.getregister('PC'),emu.getregister('A'),
    emu.getregister('X'),emu.getregister('Y'),emu.getregister('D'),emu.getregister('P')))
  end
 end,nil,'X2 native stage presentation','System Bus')
 local function stage_sample()
  local b=memory.read_bytes_as_array(0,0x2000,'WRAM')
  local first=b[0]~=nil and 0 or 1
  assert(b[first]==memory.read_u8(0,'WRAM') and b[first+0x1fff]==memory.read_u8(0x1fff,'WRAM'))
  for j=0,0x1fff,256 do scene:write(string.char(table.unpack(b,first+j,first+j+255))) end
 end
'''


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--movie", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--frames", type=int, default=1200)
    parser.add_argument("--rom", type=Path, default=ROOT / "XSharp/Assets/ROMs/BestGame.mmx")
    parser.add_argument("--emulator", type=Path, default=Path("C:/Program Files/BizHawk/EmuHawk.exe"))
    args = parser.parse_args()
    if not 141 <= args.frames <= 20000:
        parser.error("Choose141..20000 consecutive movie frames.")
    spec = importlib.util.spec_from_file_location("presentation_capture", Path(__file__).with_name("capture_bizhawk_movie.py"))
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    original_inspect, original_lua = module.inspect_movie, module.lua_script
    header, sync, rows = original_inspect(args.movie)
    if len(rows) < args.frames:
        parser.error("The movie is shorter than the requested measurement.")
    module.inspect_movie = lambda _: (header, sync, rows[:args.frames])

    def lua(output, frames, *options):
        script = original_lua(output, frames, *options)
        script = script.replace("  client.unpause()", PROBE + "\n  client.unpause()")
        return script.replace("    sample()", "    sample()\n    stage_sample()\n" +
                              f"    if frame=={frames} then event.unregisterbyid(handle);writes:close();scene:close() end")

    module.lua_script = lua
    module.capture(args.movie, args.rom, args.emulator, args.output, 240)
    path = args.output / "metadata.json"
    metadata = json.loads(path.read_text())
    metadata["probe"] = dict(frames=args.frames, sourceMovieFrames=len(rows),
                             writes="stage-writes.csv", memory="stage-memory.bin", readOnly=True)
    path.write_text(json.dumps(metadata, indent=2) + "\n", encoding="utf-8")


if __name__ == "__main__":
    main()
