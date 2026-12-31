"""Measure X3 USA Doppler I in a private BSNESv115+ process.

Select stage 10, checkpoint 2 at $00:9ABC before the stage loader runs.
From there both officers, the player and the projectiles run unmodified.
Capture each trial in normal and paused modes, then compare their folders.
Only diagnostic counters and hashes belong in research receipts.
"""
import argparse
import csv
import json
from hashlib import sha256
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_probe_series import check_inputs
from linux_x2_water import private

MODES = ("normal", "paused")
TRIALS = {"fusion": (1200, 3400), "damage": (2670, 3030)}
SITES = (0x009ABC, 0x0083D5, 0x0084BC, 0x0084E1, 0x01802B, 0x04D1CA, 0x04D1EF, 0x078AA3, 0x078BCF, 0x078BF1,
         0x078C32, 0x058E14, 0x058F89, 0x058F92, 0x058FB9, 0x32F41C, 0x32F5BA, 0x08B170, 0x089A28,
         0x089B39, 0x089B58, 0x089B6B, 0x089B79, 0x089B94)
HEADER = "n,pc,clock,d,a,x,y,action,step,image,timer,contact,hp,gate"
LUA = r"""
local STEP=@STEP@
local out=[[@OUT@/]]
local function trial()
 client.SetSoundOn(false)
 client.speedmode(100)
 client.invisibleemulation(false)
 client.setscreenshotosd(false)
 client.pause()
 local cfg=client.getconfig()
 local function settings()
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled and cfg.SpeedPercent==100 and cfg.FrameSkip==0 and not cfg.AutoMinimizeSkipping and not client.isturbo() and not client.isseeking())
 end
 settings()
 assert(gameinfo.getromhash():upper()=="@ROM@" and cfg.PreferredCores["SNES"]=="BSNESv115+" and not movie.isloaded() and emu.framecount()==0)
 local function b(a)return memory.read_u8(a,"WRAM")end
 local low=assert(io.open(out.."low.bin","wb"))
 local log=assert(io.open(out.."calls.csv","w"))
 log:write("@HEADER@\n")
 local function w(a)return memory.read_u16_le(a,"WRAM")end
 local frame=assert(io.open(out.."samples.csv","w"))
 frame:write("frame,WRAM,VRAM,CGRAM,OAM,APURAM\n")
 local audio=assert(io.open(out.."audio.csv","w"))
 audio:write("frame,changed,volume,sequence,directory,bank51,bank60\n")
 local cursors={}
 local function record(n)
  local parts={n}
  for _,name in ipairs({"WRAM","VRAM","CGRAM","OAM","APURAM"})do
   parts[#parts+1]=memory.hash_region(0,memory.getmemorydomainsize(name),name)
  end
  frame:write(table.concat(parts,","),"\n")
  frame:flush()
  client.screenshot(out.."native-"..n..".png")
  if n%15==0 or b(0x1f54)==2 then
   local changed,volume=0,0
   for j=0,7 do
    local pos=memory.read_u8(j,"APURAM")+memory.read_u8(8+j,"APURAM")*256
    if pos~=cursors[j] and pos>=0xdd0 and pos<0x11c1 then changed=changed|(1<<j) end
    cursors[j]=pos
    if memory.read_u8(0x228+j,"APURAM")~=0 then volume=volume|(1<<j) end
   end
   audio:write(n,",",changed,",",volume,",",memory.hash_region(0xdd0,0x3f1,"APURAM"),",",memory.hash_region(0x39a8,20,"APURAM"),",",
     memory.hash_region(0x39b4,4,"APURAM"),",",memory.hash_region(0x3400,0x32b,"APURAM"),"\n")
   audio:flush()
  end
 end
 local applied=false
 local function watch(a)
  local id=event.on_bus_exec(function()
   local now=emu.framecount()+1
   if a==0x9ABC and not applied then
    assert(now==828)
    memory.write_u8(0x1FAE,10,"WRAM")
    memory.write_u8(0x1FAF,1,"WRAM")
    memory.write_u8(0x1FB5,2,"WRAM")
    memory.write_u8(0x1FB2,b(0x1FB2)&0xF0,"WRAM")
    applied=true
   end
   if now>=@FIRST@ or a==0x9ABC then
    local r=emu.getregisters()
    local values={now,a,emu.totalexecutedcycles(),r.D,r.A,r.X,r.Y,b(0x9DA),b(0x9DB),b(0x9EF),b(0x9EB),b(0xA36),b(0xD3F),b(0x1FB2)}
    log:write(table.concat(values,","),"\n")
   end
  end,a,"Doppler I visit","System Bus")
  assert(id and #id>1)
 end
 for _,s in ipairs({@SITES@})do watch(s)end
 if not STEP then client.unpause() end
 for n=1,@LAST@ do
  local inRoom = w(0x1E5D)==5632
  local fight = inRoom and b(0x1F54)==2
  local turn=@TURN@
  joypad.set({Start=n==636 or n==720,Right=n>=1230 and not inRoom,Left=false,
    B=inRoom and not fight and n%6<2@JUMP@, Y=fight and @FIRE@, A=false,Up=false,Down=false},1)
  if STEP then client.unpause() end
  emu.frameadvance()
  if STEP then client.pause() end
  assert(emu.framecount()==n and client.ispaused()==STEP and not movie.isloaded())
  settings()
  if n>=@FIRST@ then
   local bytes=memory.read_bytes_as_array(0,8192,"WRAM")
   local first=bytes[0]~=nil and 0 or 1
   for p=first,8191+first,256 do
    low:write(string.char(table.unpack(bytes,p,p+255)))
   end
   for _,domain in ipairs({"CGRAM","OAM"}) do
    local bytes=memory.read_bytes_as_array(0,memory.getmemorydomainsize(domain),domain)
    local start=bytes[0]~=nil and 0 or 1
    low:write(string.char(table.unpack(bytes,start,start+memory.getmemorydomainsize(domain)-1)))
   end
   record(n)
   low:flush()
   log:flush()
  end
 end
 assert(applied)
 low:close()
 frame:close()
 audio:close()
 log:close()
 client.pause()
end
local ok,err=xpcall(trial,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(err))
result:close()
client.exit()
"""


def script(folder, mode, trial):
    first, last = TRIALS[trial]
    damage = trial == "damage"
    root = private(folder)
    require(mode in MODES and not any(c in str(root) for c in ("]]", "\r", "\n")), "Bad mode or path")
    return (LUA.replace("@STEP@", str(mode == "paused").lower()).replace("@OUT@", root.as_posix())
            .replace("@ROM@", audit.REVISIONS["X3"].upper()).replace("@FIRST@", str(first))
            .replace("@LAST@", str(last)).replace("@HEADER@", HEADER)
            .replace("@TURN@", "(n-2712)%72" if damage else "n%24")
            .replace("@JUMP@", " or fight and turn<14" if damage else "")
            .replace("@FIRE@", "(turn==8 or turn==16 or turn==25)" if damage else "turn<3")
            .replace("@SITES@", ",".join(f"0x{pc:06X}" for pc in SITES)))


def capture(folder, emulator, rom, firmware, mode, timeout, trial):
    folder = private(folder)
    check_inputs("X3", rom, firmware)
    require(not folder.exists() and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and timeout > 0,
            "Use a fresh private folder and BizHawk 2.11")
    audit.capture(folder, emulator, None, rom, firmware, "X3", "normal", timeout,
                  script_text=script(folder, mode, trial), x11_shm=False)
    return audit.playback_checks(folder, mode, "X3")


def compare(root_normal, root_paused, first, last):
    """Require all five domains, raw samples, hook visits and rendered pixels."""
    from PIL import Image
    warnings = {}
    for root, mode in zip((root_normal, root_paused), MODES):
        warnings[mode] = audit.playback_checks(root, mode, "X3")
        require((root/"low.bin").stat().st_size == 9248*(last-first+1), "Missing sample")
        with (root/"samples.csv").open() as f:
            samples = list(csv.DictReader(f))
        require(list(map(lambda r: int(r['frame']), samples)) == list(range(first, last+1)), "Frame gap")
        require(all(len(r) == 6 and all(r[k] for k in ('WRAM','VRAM','CGRAM','OAM','APURAM')) for r in samples),
                "Missing domain")
    hashes = {}
    for name in ("samples.csv", "low.bin", "calls.csv", "audio.csv"):
        def read(path):
            if name == "calls.csv": # The extra upload observer does not modify the bus.
                return b"".join(line for line in path.read_bytes().splitlines(keepends=True)
                                if not line.split(b",")[1] == b"33749")
            return path.read_bytes()
        if not (root_normal/name).exists() and name == "audio.csv":
            continue
        a, b = [read(root/name) for root in (root_normal,root_paused)]
        require(a == b, f"Mismatch in {name}")
        hashes[name] = sha256(a).hexdigest()
    pixels = sha256()
    for t in range(first,last+1):
        frames = []
        for root in (root_normal,root_paused):
            with Image.open(root/f"native-{t}.png") as pic:
                require(pic.size == (256,224), f"Unexpected size {pic.size}")
                frames.append(pic.convert("RGBA").tobytes())
        require(frames[0] == frames[1], f"Pixel difference at {t}")
        pixels.update(frames[0])
    return dict(first=first,last=last,count=last-first+1,warnings=warnings,
                hashes=hashes,rgba=pixels.hexdigest())


def check_fusion(root, first):
    # Frames denote completed BSNES visits. The video presents the writes
    # one visit later. X and the HUD are outside the BG1/BG2 white window.
    low = (root/"low.bin").read_bytes()
    def row(n):
        return low[(n-first)*9248:(n-first+1)*9248]

    def word(n, p):
        return int.from_bytes(row(n)[p:p+2], 'little')

    def colors(n):
        return [(word(n, p) >> k) & 31
                for p in range(0x21c0, 0x2200, 2) for k in (0, 5, 10)]

    calls = list(csv.DictReader((root/"calls.csv").read_text().splitlines()))
    def visits(addr):
        return [int(v['n']) for v in calls if int(v['pc']) == addr]

    require(visits(0x078bcf) == [2182] and visits(0x078bf1) == list(range(2183, 2213)) and
            visits(0x078c32) == list(range(2213, 2278)), "Changed merge or window dispatch")
    require(visits(0x058f89) == [2678] and visits(0x0084bc) == [2678], "Changed fight cue")
    normal = colors(2182)
    for t in range(2182, 2278):
        dx = min(24, t - 2182)
        require((word(t, 0xd5d), word(t, 0xd9d)) == (5792 + dx, 5840 - dx), f"Officer X at {t}")
        require((word(t, 0xd60), word(t, 0xda0)) == (1952, 1952), f"Officer Y at {t}")
        require(colors(t) == [min(31, value + max(0, t - 2183)) for value in normal],
                f"Officer colors at {t}")
    for t in range(2212, 2277):
        k = t - 2212
        radius = min(k, 15) + 2 * min(16, max(0, k - 15)) + 4 * max(0, k - 31)
        require(row(t)[0xd4d:0xd4f] == bytes((max(0, 176-radius), min(255, 176+radius))),
                f"Window edges at {t}")
    # $05:8E65 initializes the two actor rows. $02:E1FD visits $02:E016
    # every eight ticks, moving each component toward its own saved value.
    # The backdrop slot at $10 stays zero. OBJ and BG DMA lag WRAM by one.
    bg = list(range(0x2022, 0x2100, 2))
    obj = list(range(0x2180, 0x21c0, 2))
    saved = {p: word(2542, p) for p in bg + obj}
    for t in range(2278, 2543):
        require(word(t, 0x2020) == 0, f"Backdrop slot changed at {t}")
        threshold = min(31, 31 - (t - 2294) // 8)
        for p in (bg if t < 2297 else bg + obj):
            expected = sum(max(threshold, (saved[p] >> k) & 31) << k for k in (0, 5, 10))
            require(word(t - 1, p - 0x1d00) == word(t, p) == expected,
                    f"Restore at {t} CGRAM byte {p - 0x2000:03X}")
    for t in range(2612, 2678):
        require(row(t)[0xdff] & 127 == (t - 2612) // 2, f"HP fill at {t}")
    require(row(2678)[0xdff] == 32, "Incomplete fill")
    return dict(merge=30, convergence=24, window=65, reveal=335, fill=66)


def check_waves(root, first):
    """Use dispatch counts, as a hit stop can span multiple video frames."""
    low = (root / "low.bin").read_bytes()
    calls = list(csv.DictReader((root / "calls.csv").read_text().splitlines()))

    def steps(pc, slot=None):
        return [(int(r["n"]), int(r["d"])) for r in calls if int(r["pc"]) == pc and
                (slot is None or int(r["d"]) == slot)]

    def state(n, d):
        p = 9248 * (n - first) + d
        return low[p:p + 0x40]

    def position(data):
        return (int.from_bytes(data[4:7], "little") - (5632 << 8),
                int.from_bytes(data[7:10], "little") - (1792 << 8))

    impacts = steps(0x089b39)
    require(len(impacts) == 3, "Expected three complete waves")
    for t, slot in impacts:
        visits = [n for n, _ in steps(0x089a28, slot) if n >= t][:5]
        split = visits[-1]
        require((split, slot) in steps(0x089b58) and (split, slot) in steps(0x089b6b),
                f"Split timing at {t}")
        for n, image in zip(visits, (149, 150, 150, 151, 151), strict=True):
            wave = state(n, slot)
            require(position(wave) == (32 << 8, 138 << 8) and wave[0x17] == image,
                    f"Wall impact pose at {n}")
        children = [d for n, d in steps(0x089b79) if n == split]
        for child, dy, length, end in zip(children, (4, -4), (11, 29), (183, 24), strict=True):
            data = state(split, child)
            require(position(data) == (32 << 8, 138 << 8) and data[0x17] == 152,
                    f"Split origin at {split}")
            require(data[0x11] == (0xbb if dy > 0 else 0x3b) and
                    int.from_bytes(data[0x1a:0x1c], "little") == 0 and
                    int.from_bytes(data[0x1c:0x1e], "little", signed=True) == -dy * 256,
                    f"Split orientation and velocity at {split}")
            travel = [n for n, _ in steps(0x089b94, child) if split < n <= split + 52]
            require(len(travel) == length, f"Split length at {split}")
            for i, n in enumerate(travel, 1):
                data = state(n, child)
                y = end if i == length else 138 + dy * i
                require(position(data) == (32 << 8, y << 8) and data[3] == (8 if i == length else 6),
                        f"Vertical motion at {n}")
    return [t for t, _ in impacts]


def check_damage(root, first):
    from PIL import Image
    low = (root/"low.bin").read_bytes()
    def row(n):
        return low[(n-first)*9248:(n-first+1)*9248]

    def lower(n):
        with Image.open(root/f"native-{n}.png") as pic:
            return pic.convert("RGB").crop((130, 162, 177, 188)).tobytes()

    baseline = lower(2880)
    visits = {int(v["n"]) for v in csv.DictReader((root/"calls.csv").read_text().splitlines())
              if int(v["pc"]) == 0x058f92}
    hits, age, bright = [], 0, False
    for t in range(2713, 3031):
        actor = row(t)
        if actor[0xdff] < row(t-1)[0xdff]:
            hits.append(t)
        if not hits:
            continue
        if t in visits:
            age = 0 if t == hits[-1] else age + 1
            bright = age == 0 or (age < 60 and not actor[0x9cc] & 2)
        require(actor[0xe0f] == max(0, 60-age), f"Invincibility at {t}")
        require(actor[0xde9] == (0x31 if bright else 0x39), f"OBJ attribute at {t}")
        if t <= 2942:
            require(lower(t) == baseline, f"BG2 vanished at {t}")
    require(hits == [2881, 2953], "Unexpected hit count or timing")
    return dict(hits=hits, duration=60)


def check_audio(root):
    # Report upload selection and data movement only. Neither an active
    # cursor nor a nonzero volume proves that a given voice is audible.
    calls = list(csv.DictReader((root/"calls.csv").read_text().splitlines()))
    # The longer input also covers death and a second upload of stage $17.
    uploads = [int(call["a"]) & 255 for call in calls
               if int(call["pc"]) == 0x0083d5 and int(call["n"]) <= 2712]
    require(uploads == [0x4e, 0x4f, 0x50, 0x52, 0x22], "Unexpected ordered uploads")
    rows = list(csv.DictReader((root/"audio.csv").read_text().splitlines()))
    play = [r for r in rows if 2712 <= int(r["frame"]) <= 2975]
    require(len(play) == 264, "Incomplete APU observations")
    masks = [int(r["changed"]) for r in play[1:]]
    counts = [sum(1 for m in masks if m & (1 << bit)) for bit in range(8)]
    require(all(counts) and len({r["sequence"] for r in play}) == 1, "Cursor or resource changed")
    before = next(r for r in rows if int(r["frame"]) == 2670)
    require(before["sequence"] != play[0]["sequence"], "Stage sequence remained loaded")
    require(all(before[k] == r[k] for r in play for k in ("bank51","bank60")), "Unexpected bank replacement")
    return dict(uploads=uploads, activeCursorUpdates=counts, first=2712, last=2975)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("trial", choices=TRIALS)
    parser.add_argument("mode", choices=(*MODES, "compare"))
    parser.add_argument("folder", type=Path)
    parser.add_argument("--paused", type=Path, help="Paused capture for compare mode")
    parser.add_argument("--emulator", type=Path)
    parser.add_argument("--rom", type=Path)
    parser.add_argument("--cx4", type=Path)
    parser.add_argument("--timeout", type=int, default=2400)
    args = parser.parse_args()
    root = private(args.folder)
    if args.mode == "compare":
        require(args.paused is not None, "Provide the second folder with --paused")
        other = private(args.paused)
        require(other != root, "Expected independent recordings")
        first, last = TRIALS[args.trial]
        report = compare(root, other, first, last)
        if args.trial == "fusion":
            report["timing"] = check_fusion(root, first)
            report["wallImpacts"] = check_waves(root, first)
        else:
            report["damage"] = check_damage(root, first)
        report["audio"] = check_audio(other)
        report["core"] = "BSNESv115+"
    else:
        require(all((args.emulator, args.rom, args.cx4)), "Provide --emulator, --rom and --cx4")
        report = capture(root, args.emulator, args.rom, args.cx4, args.mode, args.timeout, args.trial)
    print(json.dumps(report, indent=2))


if __name__ == "__main__":
    main()
