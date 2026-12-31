"""B195. Follow the live Kaiser transition on X3 USA, keeping all data private."""
import argparse
import csv
from dataclasses import dataclass
from hashlib import sha256
from pathlib import Path
import sys
from typing import Callable

import linux_movie_audit as audit
import linux_x3_doppler_ascent as ascent
import native_x3_object_order as order
from linux_movie_audit import require
from linux_probe_series import check_inputs
from linux_x2_water import private
from linux_x3_object_order import EXEC
from linux_x3_trapper_floor import DOMAINS, SAMPLE

MODES = ascent.MODES
BODY = 0x0D58
PARTS = (0x0D98, 0x0DD8, 0x0E18)
FIRST, LAST = 4088, 7500
INPUTS = (*ascent.INPUTS, (LAST-ascent.LAST, "."))
PRODUCTS = ("events.csv", "domains.csv", "input.csv", "low.bin", "calls.csv")
HEADER = ascent.HEADER + ",hp,actor,weapon,xpos,ypos"
STATES = frozenset((FIRST,))
CONTROLS = r"""
  if n>@FIRST@ then
   local k=b(0xD62)
   local press=0
   if b(0x1F3F)&128~=0 then press=128 end
   if b(0xD59)==2 and (k==0x5E or k==0x5F) then
    if not combat[k] then
     combat[k]=n
     if k==0x5F then
      for _,t in ipairs({0,1,2,3,4,5,6,67,68,69,70,151,152,153,154,175,176,177,178,179,180,190,191,192,193}) do
       states[n+t]=true
      end
     end
    end
    local t=n-combat[k]+1
    if k==0x5E then
     if t>=50 and t%15==5 then press=0x4000 end
    else
     if t<185 then press=press|0x4000 end
     if t<=171 then press=press|0x200 end
     if t>=176 and t<=186 then press=press|0x100 end
     if t>=146 and t<=165 or t>=170 and t<=201 then press=press|0x8000 end
    end
   end
   pads[n]=press
   input:write(n,",",press,"\n")
  end
"""
ON_HIT = r"""
    if a==0x04CF38 and r.D==0xD58 then
     local k=b(0xD62)
     assert((k==0x5E or k==0x5F) and not hit[k] and b(0xD7F)&127==32)
     hit[k]=now
     memory.write_u8(0xD7F,1,"WRAM")
    end
    if a==0x059A6E or a==0x059AE4 or a==0x059E04 or a==0x0597F1 or a==0x059E1E
       or a==0x04CF38 and r.D==0xD58 then
     for j=0,6 do states[now+j]=true end
    end
"""

REGS = (0x2100, 0x2101, 0x2102, 0x2103, 0x2105, 0x2107, 0x2108, 0x210B,
        0x210D, 0x210E, 0x210F, 0x2110, 0x212C, 0x212D, 0x212E, 0x212F,
        0x2130, 0x2131, 0x420C)
BANKS = (0, 3, 5, 6, 7, 8)
SITES = (0x009ABC, 0x04CF38, 0x04CF5C, 0x05979C, 0x0597C9, 0x0597F1, 0x059948,
         0x05998B, 0x059A26, 0x059A6E, 0x059AE4, 0x059AF6, 0x059B25,
         0x059C9D, 0x059E04, 0x059E1E, 0x059E43, 0x059E67, 0x059FAE)
# Store the state and the two palette buffers from WRAM, then physical OAM/CGRAM.
RANGES = ((0x00A0, 96), (0x03A0, 32), (0x0480, 32), (0x09C0, 128),
          (0x0D58, 256), (0x1E50, 240), (0x1F40, 128), (0x1C9E0, 32), (0x1CBE0, 32))
SIZE = sum(n for _, n in RANGES) + 544 + 512
OBSERVE = r"""
 local events=assert(io.open(out.."events.csv","w"))
 events:write("frame,at,tick,v,h,pc,logic,value,x,caller,id,px,py,attr,group,pose,bias,camx,camy,held\n")
 local function observe(at,value)
  local n=emu.framecount()+1
  if n<@FIRST@ then return end
  local r=emu.getregisters()
  local row={n,at,emu.totalexecutedcycles(),r.V,r.H,r.PC,b(0x9CC),value}
  if at==0x038F70 or at==0x038DAE then
   local x,caller=0,0
   if at==0x038F70 then
    x=r.X
    assert(x>=0 and x<=0x1FE0)
    caller=u((r.S or r.SP)+1)+1
   end
   row={n,at,row[3],r.V,r.H,r.PC,row[7],value,x,caller,u(x+10),
        u(x+5),u(x+8),b(x+17),b(x+22),b(x+23),b(x+24),u(0x1E5D),u(0x1E60),b(0xE4)}
  end
  events:write(table.concat(row,","),"\n")
 end
 local function register()
  for _,site in ipairs({@EXEC@}) do
   local id=event.on_bus_exec(function() observe(site,0) end,site,"Order "..site,"System Bus")
   assert(id and #id>1)
  end
  for _,bank in ipairs({@BANKS@}) do
   for _,reg in ipairs({@REGS@}) do
    local site=bank*65536+reg
    local id=event.on_bus_write(function(at,value) observe(at,value%256) end,site,"PPU "..site,"System Bus")
    assert(id and #id>1)
   end
  end
 end
 local function keep(target,domain,offset,length)
  local bytes=memory.read_bytes_as_array(offset,length,domain)
  local k=bytes[0]~=nil and 0 or 1
  for p=k,k+length-1,256 do
   target:write(string.char(table.unpack(bytes,p,math.min(p+255,k+length-1))))
  end
 end
 local states={@STATES@}
 local input=assert(io.open(out.."input.csv","w"))
 local combat,hit={},{}
 local firstBG,firstOBJ=nil,nil
 local function display(n)
  sample(n)
  client.screenshot(out.."native-"..n..".png")
  if n>=@FIRST@ then
   for _,r in ipairs({@RANGES@})do keep(low,"WRAM",r[1],r[2])end
   keep(low,"OAM",0,544)
   keep(low,"CGRAM",0,512)
   if b(0xD62)==0x5F and b(0xD59)==0 then
    if b(0xD5A)==10 and b(0xD5B)>=6 then
     local function any(offset)
      for j=2,31 do if b(offset+j)~=0 then return true end end
     end
     if not firstBG and any(0x3A0) then firstBG=n end
     if not firstOBJ and any(0x480) then firstOBJ=n end
    end
    if b(0xD5A)==10 and b(0xD5B)==8 and b(0xD7F)&127==32 then states[n]=true end
   end
   if firstBG and n-firstBG<=6 or firstOBJ and n-firstOBJ<=6 then states[n]=true end
   if states[n] then
    local vram=assert(io.open(out.."vram-"..n..".bin","wb"))
    keep(vram,"VRAM",0,65536)
    vram:close()
   end
   low:flush()
   log:flush()
   events:flush()
   input:flush()
  end
 end
 display(0)
"""


def script(folder, mode):
    """Reuse the ascent's checks and input driver, extending the observer for the fight."""
    root = private(folder)
    require(mode in MODES and not any(c in str(root) for c in ("]]", "\r", "\n")), "Bad mode or path")
    source = ascent.LUA
    begin = source.index("  if n>=@FIRST@ then")
    end = source.index(" end\n assert(applied)", begin)
    source = source[:begin] + "  display(n)\n" + source[end:]
    source = (source.replace(" local applied=false", SAMPLE+OBSERVE+" local applied=false")
              .replace("  supply(n)", "  if n==@FIRST@ then register() end\n"+CONTROLS+"  supply(n)")
              .replace("b(0x1FE0)}", "b(0x1FE0),b(0xD7F),b(0xD62),b(r.X+10),u(r.X+5),u(r.X+8)}")
              .replace('    log:write(table.concat(values,","),"\\n")',
                       '    log:write(table.concat(values,","),"\\n")'+ON_HIT)
              .replace(" low:close()", " input:close()\n events:close()\n samples:close()\n low:close()"))
    replacements = dict(PAD=ascent.program(INPUTS), STEP=str(mode == "paused").lower(),
                        ROM=audit.REVISIONS["X3"].upper(), FIRST=str(FIRST), LAST=str(LAST),
                        HEADER=HEADER, SITES=",".join(map(hex, SITES)), EXEC=",".join(map(hex, EXEC)),
                        BANKS=",".join(map(str, BANKS)), REGS=",".join(map(hex, REGS)),
                        RANGES=",".join(f"{{{a},{n}}}" for a, n in RANGES),
                        STATES=",".join(f"[{n}]=true" for n in sorted(STATES)))
    # Template surgery keeps the exact startup and stepping policy of the original ascent.
    for marker in (SAMPLE, OBSERVE, CONTROLS, ON_HIT, "samples:close()"):
        require(source.count(marker) == 1, "Incomplete observer")
    for key, value in replacements.items():
        token = f"@{key}@"
        require(token in source, f"Missing template parameter {key}")
        source = source.replace(token, value)
    return source.replace("@OUT@", root.as_posix())


@dataclass(frozen=True)
class Trial:
    last: int
    sites: tuple
    snapshots: frozenset
    observer: Callable[[Path, str], str]
    delay: int
    release: int = 185


OPENING = Trial(LAST, SITES, STATES, script, 0)


def capture(folder, emulator, rom, firmware, mode, timeout, trial=OPENING):
    folder = private(folder)
    check_inputs("X3", rom, firmware)
    require(not folder.exists() and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and timeout > 0,
            "Use a fresh private folder and BizHawk 2.11")
    folder.parent.mkdir(mode=0o700, parents=True, exist_ok=True)
    audit.capture(folder, emulator, None, rom, firmware, "X3", "normal", timeout,
                  script_text=trial.observer(folder, mode), x11_shm=False)
    return audit.playback_checks(folder, mode, "X3")


def events(folder, last_frame=LAST):
    """Recover short port rows and the full state at each producer and submission."""
    with (folder/"events.csv").open("r", encoding="ascii", newline="") as stream:
        data = csv.reader(stream, strict=True)
        header = next(data, [])
        require(header == ("frame,at,tick,v,h,pc,logic,value,x,caller,id,px,py,attr,"
                           "group,pose,bias,camx,camy,held").split(","), "Changed events schema")
        last = (FIRST, 0)
        for values in data:
            require(len(values) in (8, 20), "Missing device event fields")
            e = dict(zip(header, map(int, values)))
            addr = e["at"]
            require(len(values) == (20 if addr in (order.PACK, order.START) else 8)
                    and (addr in EXEC or (addr >> 16 in BANKS and addr & 65535 in REGS))
                    and last[0] <= e["frame"] <= last_frame and last[1] < e["tick"], "Malformed event or clock")
            last = e["frame"], e["tick"]
            yield e


def state(raw, n):
    require(type(n) is int and FIRST <= n and len(raw) >= (n-FIRST+1)*SIZE,
            "Missing room state")
    off = (n-FIRST)*SIZE
    data = memoryview(raw)[off:off+SIZE]
    return data[:-1056], data[-1056:-512], data[-512:]


def read(low, addr, width=1, *, signed=False):
    off = 0
    for base, size in RANGES:
        if base <= addr and addr+width <= base+size and width in (1, 2):
            start = off + addr - base
            return int.from_bytes(low[start:start+width], "little", signed=signed)
        off += size
    raise ValueError(f"Not captured at {addr:05X}")


def receipt(folder, mode, trial=OPENING):
    """Bind WRAM, domains and the observer to the same core and input revision."""
    from linux_x3_contact_mirror import manifest

    identity = manifest()
    portable = folder/"emulator"
    check_inputs("X3", folder/"source.sfc", portable/"Firmware/SNES_cx4.rom")
    require(not (folder/"recording.bk2").exists(), "Unexpected movie")
    require((folder/"read.lua").read_text(encoding="utf-8") == trial.observer(folder, mode),
            "Different observer or inputs")
    require(audit.digest(portable/"EmuHawk.exe") == identity["emuhawkSha256"] and
            audit.digest(portable/"dll"/"bsnes.wbx.zst") == identity["waterboxFileSha256"],
            "Unexpected BizHawk or SNES core")
    warnings = audit.playback_checks(folder, mode, "X3")
    require(warnings["waterboxHashMismatch"] == 0, "Waterbox module mismatch")
    low = (folder/"low.bin").read_bytes()
    require(len(low) == SIZE*(trial.last-FIRST+1), "Truncated or excess room data")
    domains = ascent.domain_history(folder/"domains.csv", trial.last)
    for n in range(FIRST, trial.last+1):
        _, oam, cgram = state(low, n)
        for domain, blob in (("OAM", oam), ("CGRAM", cgram)):
            require(sha256(blob).hexdigest().upper() == domains[n][1+DOMAINS.index(domain)],
                    f"Different {domain} at display {n}")
    snapshots = {int(p.stem[5:]) for p in folder.glob("vram-*.bin")}
    require(trial.snapshots <= snapshots and all(FIRST <= n <= trial.last for n in snapshots), "Unexpected VRAM states")
    for n in snapshots:
        image = (folder/f"vram-{n}.bin").read_bytes()
        require(len(image) == 65536 and sha256(image).hexdigest().upper() == domains[n][2],
                f"Different VRAM at display {n}")
    with (folder/"calls.csv").open("r", encoding="ascii", newline="") as port:
        records = csv.reader(port, strict=True)
        require(next(records, None) == HEADER.split(","), "Different callback schema")
        visits = [tuple(map(int, row)) for row in records]
    require(visits and visits[0][:2] == (828, 0x009ABC), "Missing controlled stage selection")
    require(all(len(row) == len(HEADER.split(",")) and row[1] in trial.sites for row in visits)
            and all(FIRST <= b[0] <= trial.last and a[0] <= b[0] and a[2] < b[2]
                    for a, b in zip(visits, visits[1:])), "Unexpected callback order")
    return low, visits, domains, warnings


def compare(paths, histories, trial=OPENING):
    """Check the complete RGBA history and every domain for both private runs."""
    from PIL import Image
    require(len(paths) == len(histories) == 2 and all(len(h) == trial.last+1 for h in histories),
            "Expected both complete runs")
    pixels = sha256()
    for n, (left, right) in enumerate(zip(*histories, strict=True)):
        for domain, a, b in zip(DOMAINS, left[1:], right[1:], strict=True):
            require(a == b, f"{domain} differs on display {n}")
        buffers = []
        for folder in paths:
            with Image.open(folder/f"native-{n}.png") as image:
                require(image.format == "PNG" and image.size == (256, 224), f"Unexpected frame {n}")
                buffers.append(image.convert("RGBA").tobytes())
        require(buffers[0] == buffers[1], f"Different displayed pixels at {n}")
        pixels.update(buffers[0])
        if n == ascent.LAST:
            require(pixels.hexdigest() == "4e701d5f22f07cac21c54174c2a11c77a47de465ec1eb3713e565e7568da3848",
                    "Different images during the ascent")
    return pixels.hexdigest()


def controls(raw, trial=OPENING):
    """Rebuild all extended inputs from the state *before* their display."""
    from native_x3_kaiser_wall import controls as wall

    began = {}
    for n in range(FIRST+1, trial.last+1):
        low = state(raw, n-1)[0]
        actor = read(low, BODY+10)
        mask = 128 if read(low, 0x1F3F) & 128 else 0
        if read(low, BODY+1) == 2 and actor in (0x5E, 0x5F):
            t = n - began.setdefault(actor, n) + 1
            if actor == 0x5E:
                if t >= 50 and t % 15 == 5:
                    mask = 0x4000
            else:
                mask |= wall(max(1, t-trial.delay), trial.release)
        yield n, mask


def pairs(base, trial=OPENING):
    """Verify the two complete starts before using individual controller observations."""
    paths = tuple(private(private(base) / mode) for mode in MODES)
    left, right = [receipt(p, mode, trial) for p, mode in zip(paths, MODES, strict=True)]
    require(left[:2] == right[:2], "Room state or callbacks differ")
    require({p.name for p in paths[0].glob("vram-*.bin")} == {p.name for p in paths[1].glob("vram-*.bin")},
            "Different VRAM inventory")
    for p in paths:
        early = b"".join((p/"domains.csv").read_bytes().splitlines(keepends=True)[:ascent.LAST+2])
        require(sha256(early).hexdigest().upper() ==
                "5750BA97A5D1ACCD6113C7EF22B9F64D5D95D3C5BA07B2B4DB9127B5A88C426D",
                "Different domain sequence during the ascent")
        require((p/"input.csv").read_bytes() == b"".join(f"{n},{mask}\n".encode("ascii")
                                                        for n, mask in controls(left[0], trial)),
                "Changed input after dialogue")
    for name in PRODUCTS:
        require(audit.digest(paths[0]/name) == audit.digest(paths[1]/name), f"Unequal {name}")
    buffers = compare(paths, (left[2], right[2]), trial)
    return paths[0], left[0], left[1], buffers, (left[3], right[3])


def main(trial=OPENING):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--base", type=Path, required=True)
    for name in ("emulator", "rom", "cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--timeout", type=int, default=3600)
    parser.add_argument("--capture", action="store_true")
    args = parser.parse_args()
    base = private(args.base)
    if args.capture:
        if not all((args.emulator, args.rom, args.cx4)):
            parser.error("--capture requires the emulator, X3 ROM and CX4 paths")
        for mode in MODES:
            capture(base/mode, args.emulator, args.rom, args.cx4, mode, args.timeout, trial)
    path, raw, calls, buffers, warnings = pairs(base, trial)
    print(len(raw)//SIZE, "room samples,", len(calls), "callbacks,", sum(1 for _ in events(path, trial.last)),
          "device and submission observations,", trial.last+1, "images and domain hashes per run", warnings)
    print("Complete RGBA", buffers)
    for name in PRODUCTS:
        print(name, audit.digest(path/name))


if __name__ == "__main__":
    main()
