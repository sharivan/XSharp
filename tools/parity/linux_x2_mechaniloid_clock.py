"""Read the X2 USA CF-0 scheduler at both admissions in BizHawk 2.11."""

import argparse
from hashlib import sha256
from itertools import groupby, islice
from pathlib import Path
import sys

from linux_movie_audit import require
from linux_x2_mechaniloid import audit, check_inputs, pad_lines, ppu, private, read_pad


LENGTH = 6920
SAMPLES = (*range(5388, 5470), *range(6834, 6917))
DOMAINS = "242575a8842af81c4ea1a013b89fb1f29e886002d360aad142cee36fe94e9b21"
INTERRUPTS = "64d03dfe35fa28116ab489c91af55843a82f9eef7821b7953174ab8238c0ba0b"
PORT_LENGTH = 6870
PORT_SAMPLES = (*range(5388, 5421), *range(6834, 6867))
APPROACH_SAMPLES = (*range(5128, 5421), *range(6580, 6867))
PORT_DOMAINS = "56a16cf020685acae3fa239efa4e4e98f466dbc577dcc7fdb3aa9474c573627a"
PORT_INTERRUPTS = "d95dedac6f1f874b41568e9601f6d51778a377d048f994bc9d80eaf0a732ed3e"
PORT_COMPARISONS = "aaa09ea90b31ce42177bf886921343cb56d6548100cc542d37c646efdea9b3d5"
PORT_SNAPSHOTS = "f530cb3a8cc319e0e551bd3c9eab98bae8dc646b84efc4b5d954c7997e714f59"
HATCH_CLOCKS = "56441986c216a9367a2007bb2778420720d85a463c14ac1c7e6cf0fa3414584d"
HATCH_SNAPSHOTS = "5bbbb4befd751b9b182d71391ad24a06e4aab2c490a780e710025bc5eb65ded1"
APPROACH_INTERRUPTS = "8a80fecde24f79e9a52e37483646078b9ce9cae9de016d0a0148fb31f4b2c822"
APPROACH_COMPARISONS = "aaa09ea90b31ce42177bf886921343cb56d6548100cc542d37c646efdea9b3d5"
APPROACH_SNAPSHOTS = "29986f98c18ddb1e6ac9879366becc35a831844165b1ab3d3c55f9dc6b5317fe"
APPROACH_CLOCKS = "0ec0976fb83db3a19525b83e2145396e8e05f8d1b0e4ba4b85890a9a0b50ea90"
APPROACH_HATCH = "fe74ae4199054d5902b509dd9ea439150bedd927cee20159bfb9aaa5b15470b2"
# Record only the control comparison bit. Never inspect a transfer's payload.
PORT_OPEN = r""" local f=assert(io.open(out.."pad.tsv","w"))
 local irqs=assert(io.open(out.."interrupts.csv","w"))
 local field=0
 local hand=assert(io.open(out.."handshake.csv","w"))
 hand:write("field,site,cycles,ack\n")
 irqs:write("field,site,cycles,v,h,pc,sp,p,d,db,ps,ret,frame,logic,latch,video,busy,owner,decoder,task,taskStack,strip,fx,random,link\n")
 local function mark(pc)
   local r=emu.getregisters()
   if pc==0x83B9 or pc==0x83CA or pc==0x83EE or pc==0x83FE or pc==0x844A then
     hand:write(field,",",pc,",",emu.totalexecutedcycles(),",",math.floor(r.P/2)%2,"\n")
     return
   end
   local s=r.S or r.SP
   local line={field,pc,emu.totalexecutedcycles(),r.V,r.H,r.PC,s,r.P,r.D,r.B,
      b(s+1),memory.read_u24_le(s+2,"WRAM"),b(0x9CB),b(0x9CC),b(0x9CE),b(0x9CF),b(0x9D0),
      b(0x40),b(0x90),b(0xA0),w(0x34),w(0xA6),b(0x9D5),w(0x9D6),b(0x1F39)}
   irqs:write(table.concat(line,","),"\n")
   if pc==0x01DDCF or pc==0x07934F or pc==0x008457 or pc==0x00B1A8 or pc==0x00CF26 or pc==0x00CF49 or pc==0x00812B then
      dump(field.."-"..pc,"WRAM",131072)
   end
 end
 local sites={0x7E2000,0x7E2027,0x7E2034,0x7E2042,0x7E2079,0x7E2096,0x7E209A,0x7E20B9,0x7E20BB,0x7E23C3,
    0x7E2407,0x7E226D,0x7E2303,0x008105,0x00810A,0x008118,0x00812B,0x008148,0x008156,0x008157,0x008175,0x00819D,
    0x008457,0x008465,0x00837B,0x0083B9,0x0083CA,0x0083EE,0x0083FE,0x00844A,0x008456,0x008462,0x008404,
    0x0098FB,0x00CE75,0x00CEA4,0x00CEA8,0x00CEAB,0x00CECA,0x00CED7,0x00CEE4,0x00CEF1,0x00CF1A,0x00CF1E,0x00CF26,
    0x00CF2F,0x00CF49,0x00CF4E,0x00D25A,0x00D36D,0x00DC50,0x00DD18,0x009F3E,0x08BE18,0x08BE58,
    0x07934F,0x079362,0x079366,0x079373,0x079377,0x07937B,0x01DDCF,0x00AD18,0x00AD38,0x00AD6F,0x00ADBC,
    0x00B1A8,0x00B236,0x00B25E}
"""
OPEN = r""" local f=assert(io.open(out.."pad.tsv","w"))
 local irqs=assert(io.open(out.."interrupts.csv","w"))
 local field=0
 irqs:write("field,site,cycles,v,h,pc,sp,p,d,db,a,x,y,ps,ret,frame,logic,latch,video,busy,owner,ownerStack,decoder,slotStack,active,key,remaining,tile,palette,graphics,units,state,wait,player,sub,charge,delay,select,task,taskStack,ownerDelay,decoderDelay,strip,fx,arm,stored,held,pressed,random,default5,attributes5,actor11,fg,playerFlags,floor,request,low,lock\n")
 local function mark(pc)
   local r=emu.getregisters()
   local s=r.S or r.SP
   local line={field,pc,emu.totalexecutedcycles(),r.V,r.H,r.PC,s,r.P,r.D,r.B,r.A,r.X,r.Y,
      b(s+1),memory.read_u24_le(s+2,"WRAM"),b(0x9CB),b(0x9CC),b(0x9CE),b(0x9CF),b(0x9D0),
      b(0x40),w(0x44),b(0x90),w(0x94),b(0xF5),b(0x98),w(0xFB),b(0xA1),b(0xA2),b(0xA4),
      b(0x1F38),b(0xD19),b(0xD4B),b(0x9DA),b(0x9DB),b(0xA33),b(0xA32),b(0xA5A),
      b(0xA0),w(0x34),b(0x41),b(0x91),w(0xA6),b(0x9D5),b(0xA58),b(0xA57),w(0xA8),w(0xAC),w(0x9D6),
      b(0x18205),b(0x18305),b(0xD29),b(0x1F2E),b(0x9E9),b(0xA07),b(0xA7B),b(0xA4B),b(0xA46)}
   irqs:write(table.concat(line,","),"\n")
 end
 local sites={0x7E2000,0x7E2027,0x7E2034,0x7E2042,0x7E2079,0x7E2096,0x7E209A,0x7E20B9,0x7E20BB,0x7E23C3,
    0x7E2407,0x7E226D,0x7E2303,0x008105,0x00810A,0x008118,0x00812B,0x008148,0x008156,0x008157,0x008175,0x00817E,
    0x008184,0x008186,0x00819D,0x0098FB,0x00CE75,0x00CEA4,0x00CEA8,0x00CEAB,0x00CECA,0x00CED7,0x00CEE4,
    0x00CEF1,0x00CF1A,0x00CF1E,0x00CF26,0x00CF2F,0x00CF49,0x00CF4E,0x00D25A,0x00D36D,0x00DC50,0x00DD18,0x009F3E,0x08BE18,0x08BE58,
    0x07934F,0x07937B,0x079380,0x0793D7,0x0793D8,0x0793E4,0x01DDCF,0x00AD18,0x00AD38,0x00AD6F,0x00ADBC,0x00B1A8,0x00B236,
    0x00B25E,0x00B33A,0x00B342}
"""
HOOKS = r""" local handles={}
 local function observe(pc,mirror)
    local id=event.on_bus_exec(function() mark(pc) end,pc+mirror,"CF-0 timing","System Bus")
    assert(id and #id>1)
    table.insert(handles,id)
 end
 local function observe_window(n)
   field=n
   local watch=(n>=5388 and n<=5469 or n>=6834 and n<=6916)
   if watch and #handles==0 then
      for _,pc in ipairs(sites) do
        observe(pc,0)
        if pc<0x7E0000 then observe(pc,0x800000) end
      end
   elseif not watch and #handles~=0 then
      for _,id in ipairs(handles) do event.unregisterbyid(id) end
      handles={}
   end
 end
"""
OBSERVE = r"""   f:write(n,'\t',token=='-' and '' or token,'\n')
   if #handles~=0 then
    mark(-1)
    dump(n,'WRAM',131072)
    irqs:flush()
   end
   if n%100==0 then hashes:flush();f:flush() end"""


HATCH_OPEN = r""" local door=assert(io.open(out.."hatch.csv","w"))
 door:write("field,site,cycles,d,sp,p,db,a,x,y\n")
 local function hatch(pc,r)
   if pc~=0x00CED7 and pc~=0x01DDBB and pc~=0x01DDC8 and pc~=0x01DDCB then return false end
   if b(0x1518)==0xFF and b(0x1519)==8 then
     door:write(table.concat({field,pc,emu.totalexecutedcycles(),r.D,r.S or r.SP,r.P,r.B,r.A,r.X,r.Y},","),"\n")
     dump("hatch_"..field.."_"..pc,"WRAM",131072)
   end
   return pc~=0x00CED7
 end
"""


def observe_hatch(lua, approach=False):
    """Add control probes without inserting extra rows in the pinned port histories."""
    observer = HATCH_OPEN
    if approach:
        # $CED7 also precedes creation and the moving hatch. Keep the three
        # inner dispatch probes restricted to the stationary wait.
        observer = observer.replace("==8 then", "==8 or pc==0x00CED7 and (field<5388 or field>=6580 and field<6834) then")
    lua = lua.replace(" local function mark(pc)", observer + " local function mark(pc)")
    lua = lua.replace("   local r=emu.getregisters()\n   if pc==0x83B9",
                      "   local r=emu.getregisters()\n   if hatch(pc,r) then return end\n   if pc==0x83B9")
    lua = lua.replace("0x01DDCF,0x00AD18", "0x01DDBB,0x01DDC8,0x01DDCB,0x01DDCF,0x00AD18")
    lua = lua.replace(" hand:close()", " door:close()\n hand:close()")
    require(lua.count("if hatch(pc,r)") == 1 and lua.count("door:close()") == 1 and
            lua.count("0x01DDBB,0x01DDC8,0x01DDCB") == 1, "Unexpected hatch observer")
    return lua


def snapshots(folder, pattern):
    observed = sha256()
    for name in sorted(folder.glob(pattern)):
        observed.update(name.name.encode("ascii"))
        observed.update(name.read_bytes())
    return observed.hexdigest()


def pads(ports=False):
    return list(islice(pad_lines(read_pad()), PORT_LENGTH if ports else LENGTH))


def script(folder, ports=False, hatch=False, approach=False):
    hatch = hatch or approach
    ports = ports or hatch
    tokens = (line.split("\t")[1].strip() for line in pads(ports))
    commands = " ".join(str(len(list(group))) + (button or "-") for button, group in groupby(tokens))
    if ports:
        hooks = HOOKS.replace("n<=5469", "n<=5420").replace("n<=6916", "n<=6866")
        if approach:
            hooks = hooks.replace("n>=5388", "n>=5128").replace("n>=6834", "n>=6580")
        opening, length = PORT_OPEN + hooks, PORT_LENGTH
        observe = OBSERVE.replace("    irqs:flush()", "    irqs:flush()\n    hand:flush()")
    else:
        opening, length, observe = OPEN + HOOKS, LENGTH, OBSERVE
    lua = ppu.controller_script(folder, "normal", "X2", length, commands, opening, observe)
    # The existing graphical comparator owns the images. This run only needs
    # the five independent domain digests, observer events and WRAM.
    lua = lua.replace("   client.screenshot(out..n..'.png')\n", "")
    lua = lua.replace("   joypad.set(keys,1)", "   observe_window(n)\n   joypad.set(keys,1)")
    lua = lua.replace(" hashes:close()", " irqs:close()\n hashes:close()")
    if ports:
        lua = lua.replace(" hashes:close()", " hand:close()\n hashes:close()")
    require("client.screenshot(" not in lua and lua.count("observe_window(n)") == 2 and
            lua.count(" irqs:close()") == 1, "Unexpected controller template")
    return observe_hatch(lua, approach) if hatch else lua


def capture(folder, emulator, rom, firmware, timeout, ports=False, hatch=False, approach=False):
    folder = private(folder)
    require(not folder.exists() and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and timeout > 0,
            "Choose a fresh private directory and BizHawk 2.11 on Linux")
    installed = emulator.parent / "Firmware/SNES_cx4.rom"
    if installed.is_file():
        firmware = installed
    require(firmware is not None, "Missing CX4 in the active installation and no private fallback supplied")
    check_inputs("X2", rom, firmware)
    audit.capture(folder, emulator, None, rom, firmware, "X2", "normal", timeout,
                  script_text=script(folder, ports, hatch, approach), x11_shm=False)


def verify(folder, compare=None, ports=False, hatch=False, approach=False):
    hatch = hatch or approach
    ports = ports or hatch
    length, samples = (PORT_LENGTH, PORT_SAMPLES) if ports else (LENGTH, SAMPLES)
    if approach:
        samples = APPROACH_SAMPLES
    folder = private(folder)
    check_inputs("X2", folder / "source.sfc", folder / "emulator/Firmware/SNES_cx4.rom")
    require((folder / "read.lua").read_text(encoding="utf-8") == script(folder, ports, hatch, approach), "Unexpected observer")
    warnings = audit.playback_checks(folder, "normal", "X2")
    require((folder / "pad.tsv").read_text(encoding="ascii") == "".join(pads(ports)), "Controller input differs")
    hashes = (folder / "domains.csv").read_bytes()
    require(sha256(hashes).hexdigest() == (PORT_DOMAINS if ports else DOMAINS), "Domain history differs from the normal run")
    interrupts = APPROACH_INTERRUPTS if approach else PORT_INTERRUPTS if ports else INTERRUPTS
    require(sha256((folder / "interrupts.csv").read_bytes()).hexdigest() == interrupts,
            "Different scheduler trace")
    if ports:
        comparisons = APPROACH_COMPARISONS if approach else PORT_COMPARISONS
        require(sha256((folder / "handshake.csv").read_bytes()).hexdigest() == comparisons,
                "Different port comparison results")
        require(snapshots(folder, "*-*-WRAM.bin") == (APPROACH_SNAPSHOTS if approach else PORT_SNAPSHOTS),
                "Different state at the observed calls")
    if hatch:
        require(sha256((folder / "hatch.csv").read_bytes()).hexdigest() == (APPROACH_CLOCKS if approach else HATCH_CLOCKS),
                "Different hatch dispatch")
        require(snapshots(folder, "hatch_*-WRAM.bin") == (APPROACH_HATCH if approach else HATCH_SNAPSHOTS),
                "Different state at hatch dispatch")
    rows = hashes.decode("ascii").splitlines()
    if compare is not None:
        compare = private(compare)
        require(folder != compare and rows == (compare / "domains.csv").read_text().splitlines()[:length + 1],
                "Expected independent matching domain histories")
    for n in samples:
        name = f"{n}-WRAM.bin"
        ram = (folder / name).read_bytes()
        require(len(ram) == 131072 and sha256(ram).hexdigest().upper() == rows[n].split(",")[1],
                f"WRAM disagrees with the digest on field {n}")
        if compare is not None:
            require(ram[:8192] == (compare / name).read_bytes(), f"Low WRAM differs on field {n}")
    return dict(fields=length, samples=len(samples), warnings=warnings)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path, help="Private run outside Git. Verify an existing run by default.")
    parser.add_argument("--compare", type=Path, help="Normal run of linux_x2_mechaniloid.py")
    parser.add_argument("--capture", action="store_true", help="Request a fresh controller-only replay")
    parser.add_argument("--ports", action="store_true",
                        help="Read the comparison bit during the two original control-port waits")
    parser.add_argument("--hatch", action="store_true",
                        help="Include the earlier item and map visits in both port windows (implies --ports)")
    parser.add_argument("--approach", action="store_true",
                        help="Start before both hatch appearances and track the entire wait (implies --hatch)")
    parser.add_argument("--emulator", type=Path)
    parser.add_argument("--rom", type=Path)
    parser.add_argument("--firmware", type=Path, help="Private fallback if the active CX4 is missing")
    parser.add_argument("--timeout", type=int, default=42000)
    args = parser.parse_args()
    if args.capture:
        if not args.emulator or not args.rom:
            parser.error("Capture requires --emulator and --rom")
        capture(args.output, args.emulator, args.rom, args.firmware, args.timeout, args.ports, args.hatch, args.approach)
    print(verify(args.output, args.compare, args.ports, args.hatch, args.approach))


if __name__ == "__main__":
    main()
