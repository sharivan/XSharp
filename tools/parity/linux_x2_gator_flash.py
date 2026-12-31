"""Private cold start, replay controls and publication timing for B404 on BSNESv115+."""
import argparse
from collections import Counter
import csv
from hashlib import sha256
from itertools import groupby
from pathlib import Path
from struct import unpack_from

import linux_movie_audit as audit
from linux_probe_series import check_inputs, private
from native_x2_gator_flash import BASE, changes, expected, require


SETUP = r"""local out=[[@ROOT@/]]
local function main()
 client.SetSoundOn(false)
 client.speedmode(100)
 client.invisibleemulation(false)
 client.setscreenshotosd(false)
 client.pause()
 local cfg=client.getconfig()
 local function settings()
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled and cfg.FrameSkip==0 and not client.isturbo())
  assert(cfg.SpeedPercent==100 and not cfg.AutoMinimizeSkipping and not client.isseeking() and not movie.isloaded())
 end
 settings()
 assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")
 assert(cfg.PreferredCores["SNES"]=="BSNESv115+" and client.getversion()=="2.11" and emu.framecount()==0)
 local function b(a) return memory.read_u8(a,"WRAM") end
 local function w(a) return memory.read_u16_le(a,"WRAM") end
 local log=assert(io.open(out.."calls.csv","w"))
 local marks=assert(io.open(out.."marks.csv","w"))
 log:write("counter,t,selector,room,state,action,step,id,hp,lock,x,y,px,py,health,camx,camy,c0,c1,c2,c3,c13,c14,c15,brightness\n")
 local applied,tick,active,replaced,ready=false,0,false,false,false
 local saved=false
 local function c(i) return memory.read_u16_le(2*i,'CGRAM') end
 local function capture(pc)
  log:write(table.concat({emu.framecount(),tick,b(0x1fb4),b(0xd2),b(0xd59),b(0xd5a),b(0xd5b),b(0xd62),b(0xd7f),b(0xa46),
   w(0xd5d),w(0xd60),w(0x9dd),w(0x9e0),b(0x9ff),w(0x1e5d),w(0x1e60),c(0),c(1),c(2),c(3),c(13),c(14),c(15),b(0xb4)},","),"\n")
 end
 local function point(a)
  return event.on_bus_exec(function()
   if a==0x00979A and not applied then
    assert(emu.framecount()==1148)
    memory.write_u8(0x1FAD,12,"WRAM")
    memory.write_u8(0x1FAE,3,"WRAM")
    for j=0,7 do memory.write_u16_le(0x1FBA+2*j,0xDC00,"WRAM") end
    applied=true
   end
   if a==0x2af0e0 and b(0x1fb4)==8 and not replaced then
    memory.write_u8(0x1fb4,9,"WRAM")
    replaced=true
   end
   if a==0x0098F6 then
    active=true
    if b(0x1fb4)==9 and b(0xd62)==0x3c and b(0xd59)==2 and b(0xd7f)==32 and not ready then
     memory.write_u8(0xd7f,1,"WRAM")
     ready=true
    end
   end
   if a~=0x98f6 then
    local r=emu.getregisters()
    marks:write(table.concat({emu.framecount(),tick,string.format("%06X",a),r.D,r.A,r.P,b(0x1fb4),b(0xd59),b(0xd5a),b(0xd7f)},","),"\n")
   end
  end,a,"Gator","System Bus")
 end
 for _,a in ipairs({0x979A,0x2af0e0,0x98F6,0x03bed8,0x03bfbe,0x03bfc3,0x08e2f1,0x08dd0c,0x08dcf5}) do
  local id=point(a)
  assert(id and #id>1)
 end
 client.unpause()
 for n=1,4400 do
  local room=b(0x1FB4)
  if b(0xD2)~=4 then tick=0 end
  local t=tick
  local right,jump=false,false
  if room==0 and t>=40 and t<=394 then
   right=true
   jump=t>=45 and t%28~=16
  elseif room==1 and t>=40 then
   right=true
   jump=t<=69 or (t>=72 and t<=98) or (t>=135 and t<=157) or (t>=160 and t<=182)
  end

  if ready and not saved then
   assert(savestate.save(out.."battle.State",true))
   saved=true
  end
  active=false
  joypad.set({Start=n%90==2 and n<1000 and not applied,Right=right,Left=false,B=jump or (ready and t%43<19),Y=ready and t%9==1,A=false,Up=false,Down=false},1)
  emu.frameadvance()
  settings()
  assert(emu.framecount()==n)
  if room==9 then capture() end
  if active then tick=tick+1 end
  if n%60==0 then log:flush() marks:flush() end
  if ready and room==1 then break end
 end
 client.pause()
 log:close() marks:close()
 assert(applied and replaced)
end
local ok,e=xpcall(main,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(e))
result:close()
client.exit()
"""

REPLAY = r"""local out=[[@ROOT@/]]
local function main()
 client.SetSoundOn(false)
 client.speedmode(100)
 client.invisibleemulation(false)
 client.setscreenshotosd(false)
 client.pause()
 local cfg=client.getconfig()
 local function settings()
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled and cfg.FrameSkip==0 and not client.isturbo())
  assert(cfg.SpeedPercent==100 and not cfg.AutoMinimizeSkipping and not client.isseeking() and not movie.isloaded())
 end
 settings()
 assert(gameinfo.getromhash():upper()=="637079014421563283CDED6AEAA0604597B2E33C")
 assert(cfg.PreferredCores["SNES"]=="BSNESv115+" and client.getversion()=="2.11" and emu.framecount()==0)
 local function b(a) return memory.read_u8(a,"WRAM") end
 local function w(a) return memory.read_u16_le(a,"WRAM") end
 local step=@STEP@
 assert(savestate.load([[@STATE@]],true))
 assert(emu.framecount()==2575 and b(0xD62)==0x3C and b(0xD7F)==1 and b(0x1FB4)==9)
 local domains={"WRAM","VRAM","CGRAM","OAM","APURAM"}
 local sizes={131072,65536,512,544,65536}
 for j,domain in ipairs(domains) do assert(memory.getmemorydomainsize(domain)==sizes[j]) end
 local file=assert(io.open(out.."frames.csv","w"))
 local raw=assert(io.open(out.."cgram.bin","wb"))
 local work=assert(io.open(out.."low.bin","wb"))
 local pulse=assert(io.open(out.."ticks.csv","w"))
 file:write("counter,tick,did,body,action,step,hp,lock,screen,x,y,WRAM,VRAM,CGRAM,OAM,APURAM\n")
 local function dump(target,domain,size,base)
  local data=memory.read_bytes_as_array(base,size,domain)
  local offset=data[0]~=nil and 0 or 1
  for i=offset,offset+size-1,256 do target:write(string.char(table.unpack(data,i,i+255))) end
 end
 local active=false
 local tick=181
 for _,pc in ipairs({0x98F6,0x03BED8,0x03BFBE,0x03BFC3,0x08E2F1,0x2ABFCB}) do
  local id=event.on_bus_exec(function()
   if pc==0x98F6 then active=true end
   local r=emu.getregisters()
   pulse:write(table.concat({emu.framecount(),tick,string.format("%06X",pc),r.D,r.A,r.P,b(0x1fb4),b(0xD59),b(0xD5A),b(0xD7F)},","),"\n")
  end,pc,"Gator color transitions","System Bus")
  assert(id and #id>1)
 end
 if not step then client.unpause() end
 for n=2576,3420 do
  active=false
  if b(0xD2)~=4 then tick=0 end
  joypad.set({Start=false,Right=false,Left=false,B=tick%43<19,Y=tick%9==1,A=false,Up=false,Down=false},1)
  if step then client.unpause() end
  emu.frameadvance()
  if step then client.pause() end
  settings()
  assert(emu.framecount()==n and client.ispaused()==step)
  local row={n,tick,active and 1 or 0,b(0xD59),b(0xD5A),b(0xD5B),b(0xD7F),b(0xA46),b(0xB4),w(0x1e5d),w(0x1e60)}
  for j,name in ipairs(domains) do row[#row+1]=memory.hash_region(0,sizes[j],name) end
  file:write(table.concat(row,","),"\n")
  dump(raw,"CGRAM",512,0)
  dump(work,"WRAM",8192,0)
  client.screenshot(out.."native-"..n..".png")
  if active then tick=tick+1 end
  if n%50==0 then file:flush() raw:flush() work:flush() pulse:flush() end
 end
 client.pause()
 file:close() raw:close() work:close() pulse:close()
end
local ok,e=xpcall(main,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(e))
result:close()
client.exit()
"""

PROBE = r""" local eventlog=assert(io.open(out.."nmi.csv","w"))
 eventlog:write("n,cycles,pc,d,a,x,y,p,c1,c2,c3,w1,w2,w3,a1,a2,v,t,phase,delay,req\n")
 local function cg(i) return memory.read_u16_le(2*i,"CGRAM") end
 for _,pc in ipairs({0x7E2000,0x7E2303,0x7E2079,0x7E2093,0x7E2096,0x7E232B,
                      0x93A8,0x93D3,0x94AC,0x951A,0x953D,0x9576,0x95D4,0x95FA,0x8118}) do
  local id=event.on_bus_exec(function()
   local r=emu.getregisters()
   eventlog:write(table.concat({emu.framecount(),emu.totalexecutedcycles(),string.format("%06X",pc),
     r.D,r.A,r.X,r.Y,r.P,cg(1),cg(2),cg(3),w(0x302),w(0x304),w(0x306),b(0xA1),b(0xA2),b(0x9CE),b(0x9D0),b(0x58),b(0x59),b(0x1F72)},","),"\n")
  end,pc,"Gator palette publication","System Bus")
  assert(id and #id>1)
 end
"""


RUNS = ("g3", "normal", "paused", "no_oil", "bus2")
SIZES = {"cgram.bin": 512, "low.bin": 8192}
HASHES = {
    "frames.csv": "141f65d44a89362ef60c15219cde3113df75ccc0aa1ef80cf020f6740d1d4eaf",
    "ticks.csv": "b984163d13cff456206d6f03bf9ec1a002f75a5641befb764ea5a1cc05a40ebf",
    "cgram.bin": "8e32e51f20934cd8e9dab8bbb928440005f461c1549f4d2e2717741d64f8bcc1",
    "low.bin": "6f89174c3f87fbac968bb8813e70ee7885eae3cb0765b5a1ac4fc2350d607cc1",
}
RGB = "e27dbf7d6b5fcf64db10101cb6c05c0a2340ee7e1a4398484e8b31456fa6f813"
PIXELS = {(1,): 93450, (2,): 1497022, (3,): 260050, (1, 3): 2414, (2, 3): 35630,
          (1, 2, 3): 269229}
WHITE = ((2761, 2762), (2773, 2774), (2785, 2787), (2891, 2892),
         (2903, 2904), (2915, 2916), (2997, 3293))
START, COUNT = 2576, 845


def script(root, name):
    require(name in RUNS and not any(ch in str(root) for ch in "[]\n\r"), "Unsafe path or invalid run")
    if name == "g3":
        return SETUP.replace("@ROOT@", str(root/name))
    data = REPLAY.replace("@ROOT@", str(root/name)).replace("@STATE@", str(root/"g3/battle.State"))
    data = data.replace("@STEP@", "true" if name == "paused" else "false")
    before = " if not step then client.unpause() end"
    if name == "no_oil":
        data = data.replace(before, " emu.setrenderplanes(true,true,false,true,true,true,true,true)\n"+before)
    if name == "bus2":
        data = (data.replace(before, PROBE+before)
                .replace('  client.screenshot(out.."native-"..n..".png")', '  if n%50==0 then eventlog:flush() end')
                .replace("file:close() raw:close()", "eventlog:close() file:close() raw:close()"))
    return data


def record(root, emulator, rom, cx4):
    root = private(root)
    require(not root.exists(), "Choose a new private folder")
    check_inputs("X2", rom, cx4)
    root.mkdir(mode=0o700)
    for name in RUNS:
        audit.capture(root/name, emulator, None, rom, cx4, "X2", "normal", 480, script_text=script(root, name),
                      x11_shm=name != "bus2")


def read_rows(path):
    with path.open(encoding="utf-8", newline="") as file:
        return list(csv.DictReader(file))


def check_files(root):
    warnings = {}
    for name in RUNS:
        folder = root/name
        require((folder/"read.lua").read_text(encoding="utf-8") == script(root, name), f"Changed script {name}")
        warnings[name] = audit.playback_checks(folder, "normal", "X2")
        require(warnings[name]["waterboxHashMismatch"] == 0, "Waterbox state changed")
        check_inputs("X2", folder/"source.sfc", folder/"emulator/Firmware/SNES_cx4.rom")
        if name == "g3":
            require((folder/"battle.State").is_file(), "Missing private starting state")
            for filename, digest in (
                ("calls.csv", "6567825563efb1ead14f04c4b7796c74a10f5d189a3382681ac6eb47dff6c9a6"),
                ("marks.csv", "5738b9269b1699988eb7119b2d11b4896d7a04468d170f885c7c8c2253976406"),
            ):
                require(sha256((folder/filename).read_bytes()).hexdigest() == digest, "Different route")
            continue
        for filename, digest in HASHES.items():
            data = (folder/filename).read_bytes()
            require(sha256(data).hexdigest() == digest, f"{name} changed {filename}")
            if filename in SIZES:
                require(len(data) == COUNT*SIZES[filename], "Incomplete memory")
    return warnings


def timings(values, *, start=START):
    n = start
    for key, group in groupby(values):
        after = n + len(list(group))
        yield n, after - 1, key
        n = after


def triples(memory, size, offset):
    return [unpack_from("<3H", memory, size*i+offset) for i in range(COUNT)]


def check_values(low, raw, *, start=START):
    work = triples(low, 8192, 0x302)
    shown = triples(raw, 512, 2)
    require(set(low[0x1F72::8192]) == {0} and set(low[0xB4::8192]) == {15}, "Control or brightness")
    require(changes(work) == changes(shown) == changes(expected(12, n) for n in range(521)), "Color order")
    first = start - START
    require(tuple((n, m) for n, m, c in timings(shown, start=start) if c == (32767,)*3) ==
            tuple((n+first, m+first) for n, m in WHITE), "White durations")
    require(sum(c != BASE[12] for c in shown) == 695, "Base durations")
    waits = [(a, b) for (a, _, _), (b, _, _) in
             zip(timings(work, start=start), timings(shown, start=start))][1:]
    require(len(waits) == 130 and waits[0] == (2657+first, 2659+first) and waits[-1] == (3352+first, 3354+first) and
            Counter(b-a for a, b in waits) == {1: 5, 2: 112, 3: 13}, "Incorrect display timing")
    return work, shown, waits


def read_rgb(folder, n):
    from PIL import Image
    with Image.open(folder/f"native-{n}.png") as image:
        require(image.size == (256, 224), "Check display size")
        return image.convert("RGB").tobytes()


def affected(first, hidden, colors):
    """Reject any off-plane change. Count ties once per pixel."""
    size = 256*224*3
    stride = 256*3
    require(len(first) == len(hidden) == size, "Invalid frame size")
    require(first[:176*stride] == hidden[:176*stride], "Unexpected difference above the oil")
    totals = Counter()
    for y in range(176, 224):
        start = y*stride
        lo, hi = start+16*3, start+240*3
        require(first[start:lo] == hidden[start:lo] and first[hi:start+stride] == hidden[hi:start+stride],
                "Changed left or right edge")
        for pos in range(lo, hi, 3):
            if first[pos:pos+3] == hidden[pos:pos+3]:
                continue
            r, g, b = first[pos:pos+3]
            word = r >> 3 | (g >> 3) << 5 | (b >> 3) << 10
            indices = tuple(i for i, c in enumerate(colors, 1) if c == word)
            require(indices, f"Unexplained BG3 color on row {y}")
            totals[indices] += 1
    return totals


def check_images(root, shown):
    digest = sha256()
    totals = Counter()
    active = 0
    for n, colors in enumerate(shown, START):
        rgb = read_rgb(root/"normal", n)
        require(rgb == read_rgb(root/"paused", n), f"Stepped image {n} differs")
        digest.update(rgb)
        delta = affected(rgb, read_rgb(root/"no_oil", n), colors)
        active += bool(delta)
        totals.update(delta)
    require(digest.hexdigest() == RGB and totals == PIXELS, "Changed RGB sequence or BG3 mask")
    return sum(totals.values()), active


def check_publication(rows, work, shown, *, start=START):
    """Follow the pending-frame gate and the full transfer between adjacent displays."""
    groups = [(int(n), list(g)) for n, g in groupby(rows, lambda r: r["n"])]
    require([n for n, _ in groups] == list(range(start-1, start+COUNT-1)), "Missing interrupt")
    full = changes_seen = 0
    for index, (n, events) in enumerate(groups[1:]):
        points = {r["pc"]: r for r in events}
        gate = points["7E2303"]
        include = not (int(gate["v"]) | int(gate["t"]))
        upload = include and int(gate["a1"]) != 0
        require(("7E2079" in points) == include and ("7E2093" in points) == upload and
                ("7E2096" in points) == upload, f"Transfer conditions at {n}")
        require(tuple(int(gate["w"+k]) for k in "123") == work[index] and
                tuple(int(gate["c"+k]) for k in "123") == shown[index], f"Entry words at {n}")
        after = tuple(int(points["7E232B"]["c"+k]) for k in "123")
        require(after == shown[index+1] == (work[index] if upload else shown[index]),
                f"Publication at {n}")
        full += upload
        changes_seen += after != shown[index]
    require((full, changes_seen) == (169, 130), "Unexpected transfers")


def verify(root):
    root = private(root)
    warnings = check_files(root)
    entry = root/"normal"
    work, shown, waits = check_values((entry/"low.bin").read_bytes(), (entry/"cgram.bin").read_bytes())
    log = root/"bus2/nmi.csv"
    require(sha256(log.read_bytes()).hexdigest() ==
            "da5fda70a1df4db90670b54eb7c92d7b84aef031c14daae7e81c04d39af9b83a", "Different interrupt log")
    check_publication(read_rows(log), work, shown)
    pixels, active = check_images(root, shown)
    require(active == COUNT, "Missing visible overlay")
    return {"changes": len(waits), "displays": active, "pixels": pixels, "warnings": warnings}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("private_folder", type=Path)
    for key in ("emulator", "rom", "cx4"):
        parser.add_argument("--"+key, type=Path)
    args = parser.parse_args()
    if args.emulator or args.rom or args.cx4:
        require(args.emulator and args.rom and args.cx4, "Provide emulator, ROM and CX4 together")
        record(args.private_folder, args.emulator.resolve(), args.rom.resolve(), args.cx4.resolve())
    print(verify(args.private_folder))


if __name__ == "__main__":
    main()
