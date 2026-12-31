"""Measure X3 USA Doppler I in a private BSNESv115+ process.

Select stage 10, checkpoint 2 at $00:9ABC before the stage loader runs.
The throw trial also supplies a full health bar before control returns.
No hand or boss coordinates, input states or RNG values are injected in combat.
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
TRIALS = {"fusion": (1200, 3400), "damage": (2670, 3030),
          "grab": (2670, 3290), "throw": (2670, 3290), "miss": (2670, 3060), "high": (2670, 3060),
          "aim": (2720, 2830)}
RASTER_TRIALS = {f"raster{delay}": delay for delay in (24, 27, 28, 29, 31, 32)}
TRIALS.update({trial: (2070 if delay == 24 else 2220, 2320) for trial, delay in RASTER_TRIALS.items()})
RASTER_SITES = (0x078C11, 0x078C14, 0x078C2A, 0x078C5B, 0x078C6D, 0x04B90F, 0x04B943, 0x04B92F)
HAND_TRIALS = ("grab", "throw", "miss", "high")
SITES = (0x009ABC, 0x0083D5, 0x0084BC, 0x0084E1, 0x01802B, 0x04D1CA, 0x04D1EF, 0x078AA3, 0x078BCF, 0x078BF1,
         0x078C32, 0x058E14, 0x058F89, 0x058F92, 0x058FB9, 0x32F41C, 0x32F5BA, 0x08B170, 0x089A28,
         0x089B39, 0x089B58, 0x089B6B, 0x089B79, 0x089B94)
AIM_SITES = (0x32F6AB, 0x04D315, 0x04D31B, 0x04D326, 0x04D38F, 0x32F6AF, 0x32F6C7, 0x32F457,
             0x32F45F, 0x32F4B7, 0x32F329, 0x32F369, 0x32F591, 0x32F63A, 0x059164, 0x05917B,
             0x05919C, 0x0591AD)
AIM_HEADER = ",hx,hy,px,py,ix,iy,tx,ty,low,high,inc,anim,hvx,hvy"
AIM_FIELDS = (",w(0xD5D),w(0xD60),w(0x9DD),w(0x9E0),w(0),w(2),w(4),w(6),w(8),w(10),w(12),"
              "b(0xD6F),w(0xD72),w(0xD74)")
HEADER = "n,pc,clock,d,a,x,y,action,step,image,timer,contact,hp,gate"
# Only the fusion study needs the tile maps and pattern data. The
# existing VRAM hash in samples.csv selects a page, stored once at its
# first occurrence. The independent display checks never infer tiles
# from the submitted XSharp images.
FUSION_VRAM = r"""  if not saved[parts[3]] then
   saved[parts[3]]=true
   local v=assert(io.open(out.."vram.bin",n==@FIRST@ and "wb" or "ab"))
   assert(memory.getmemorydomainsize("VRAM")==65536)
   local bytes=memory.read_bytes_as_array(0,65536,"VRAM")
   local first=bytes[0]~=nil and 0 or 1
   for p=first,65535+first,256 do v:write(string.char(table.unpack(bytes,p,p+255)))end
   v:close()
  end
"""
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
 local saved={}
 local function record(n)
  local parts={n}
  for _,name in ipairs({"WRAM","VRAM","CGRAM","OAM","APURAM"})do
   parts[#parts+1]=memory.hash_region(0,memory.getmemorydomainsize(name),name)
  end
@VRAM@  frame:write(table.concat(parts,","),"\n")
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
    local values={now,a,emu.totalexecutedcycles(),r.D,r.A,r.X,r.Y,b(0x9DA),b(0x9DB),b(0x9EF),b(0x9EB),b(0xA36),b(0xD3F),b(0x1FB2)@AIM@}
    log:write(table.concat(values,","),"\n")
   end
  end,a,"Doppler I visit","System Bus")
  assert(id and #id>1)
 end
 for _,s in ipairs({@SITES@})do watch(s)end
 if not STEP then client.unpause() end
 for n=1,@LAST@ do
  @HEALTH@local inRoom = w(0x1E5D)==5632
  local fight = inRoom and b(0x1F54)==2
  local turn=@TURN@
  joypad.set({Start=n==636 or n==720,Right=n>=@RIGHT@ and not inRoom@RUN@,Left=@LEFT@,
    B=@ADVANCE@@JUMP@, Y=fight and @FIRE@, A=false,Up=false,Down=false},1)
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
    aim = trial == "aim"
    if aim:
        trial = "high"
    sites = SITES + AIM_SITES if aim else SITES
    jump = "inRoom and not fight and (n-@SHIFT@)%6<2"
    if trial in RASTER_TRIALS:
        sites += RASTER_SITES
        # Move the final advance only. This shifts the color window
        # through the grounded idle cycle without modifying game state.
        delay = RASTER_TRIALS[trial]
        jump = ("inRoom and not fight and ((n<2096 and (n-@SHIFT@)%6<2) or "
                f"(n>={2100+delay} and (n-{delay}-@SHIFT@)%6<2))")
    hands = trial in HAND_TRIALS
    damage = trial == "damage"
    extra_jump = " or fight and turn<14" if damage else ""
    if hands:
        start = 2766 if trial == "miss" else 2770
        extra_jump = f" or fight and n>={start} and n<{start+25}"
    if trial == "high":
        extra_jump = " or fight and ((n>=2746 and n<2766) or (n>=2775 and n<2795) or (n>=2800 and n<2820))"
    left = "fight and n>=2736 and n<2807" if trial == "high" else "false"
    run = " or n>=2800 and n<2823" if trial == "miss" else ""
    preparation = ""
    if trial == "throw":
        preparation = """if n==2669 then
   assert(b(0x1FD2)==16 and b(0x9FF)==16 and b(0x1F54)~=2)
   memory.write_u8(0x1FD2,32,"WRAM")
   memory.write_u8(0x9FF,32,"WRAM")
  end
  """
    root = private(folder)
    require(mode in MODES and not any(c in str(root) for c in ("]]", "\r", "\n")), "Bad mode or path")
    return (LUA.replace("@ADVANCE@", jump).replace("@STEP@", str(mode == "paused").lower()).replace("@OUT@", root.as_posix())
            .replace("@VRAM@", FUSION_VRAM if trial == "fusion" else "")
            .replace("@ROM@", audit.REVISIONS["X3"].upper()).replace("@FIRST@", str(first))
            .replace("@LAST@", str(last)).replace("@HEADER@", HEADER + AIM_HEADER if aim else HEADER)
            .replace("@AIM@", AIM_FIELDS if aim else "")
            .replace("@TURN@", "(n-2712)%72" if damage else "n%24")
            .replace("@LEFT@", left).replace("@RUN@", run)
            .replace("@RIGHT@", "1238" if hands else "1230").replace("@SHIFT@", "8" if hands else "0")
            .replace("@JUMP@", extra_jump).replace("@HEALTH@", preparation)
            .replace("@FIRE@", "(turn==8 or turn==16 or turn==25)" if damage else "false" if hands else "turn<3")
            .replace("@SITES@", ",".join(f"0x{pc:06X}" for pc in sites)))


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


def hand_fingerprint(root, first, trial):
    """The same signed, little-endian 8.8 samples as the packaged stage test."""
    from struct import pack

    last = {"high": 2978, "miss": 2978, "grab": 3149, "throw": 3261}[trial]
    raw = (root / "low.bin").read_bytes()
    digest = sha256()

    def actor(address):
        offset = (t - first) * 9248 + address
        return raw[offset:offset+64]

    def position(row):
        return (int.from_bytes(row[4:7], "little") - (5632 << 8),
                int.from_bytes(row[7:10], "little") - (1792 << 8))

    for t in range(2720, last + 1):
        player, boss = actor(0x9D8), actor(0xDD8)
        digest.update(pack("<6i", *position(player), player[39] & 127, *position(boss), boss[23] & 127))
        for slot in (0xD58, 0xD98):
            hand = actor(slot)
            if hand[1] != 2:
                digest.update(pack("<i", -1))
                continue
            vx = int.from_bytes(hand[26:28], "little", signed=True)
            vy = -int.from_bytes(hand[28:30], "little", signed=True)
            digest.update(pack("<5i", hand[23] & 127, *position(hand), vx, vy))
    return digest.hexdigest().upper()


def check_aim(root, first):
    """Read the pre-wall X actually used by the palm, then check the end of that update."""
    with (root/"calls.csv").open() as f:
        calls = [r for r in csv.DictReader(f) if int(r["d"]) == 0xD58 and 2796 <= int(r["n"]) <= 2800]
    raw = (root/"low.bin").read_bytes()
    targets = []
    for n, target, index in zip(range(2796, 2801), (21, 20, 21, 21, 22), (43, 42, 43, 42, 43)):
        trace = [r for r in calls if int(r["n"]) == n and int(r["pc"]) in (0x04D315, 0x04D38F, 0x32F6AF)]
        require([int(r["pc"]) for r in trace] == [0x04D315, 0x04D38F, 0x32F6AF], f"Palm aim order {n}")
        load, select, result = trace
        require(int(load["px"]) == int(select["tx"]) == 5632 + target and
                int(load["py"]) == int(select["ty"]) and
                int(load["hx"]) == int(select["ix"]) and int(load["hy"]) == int(select["iy"]),
                f"Original source or target {n}")
        require(int(select["x"]) == index and int(result["a"]) & 31 == index - 16, f"Aim sector {n}")
        start = (n - first)*9248
        require(int.from_bytes(raw[start+0x9DD:start+0x9DF], "little") == 5632 + 22, f"Late wall stop {n}")
        speed = tuple(int.from_bytes(raw[start+k:start+k+2], "little", signed=True) for k in (0xD72, 0xD74))
        require(speed == ((-914, 456) if index == 42 else (-818, 614)), f"Stored palm speed {n}")
        targets.append(target)
    return targets


def check_hands(root, first, trial):
    """Check enemy visits, stored speeds, the player pass and both return paths."""
    raw = (root/"low.bin").read_bytes()
    hook, fist, player = 0xD58, 0xD98, 0x9D8

    def record(n, d):
        k = (n-first)*9248 + d
        return raw[k:k+64]

    def word(row, p):
        return int.from_bytes(row[p:p+2], "little")

    def point(n, d):
        row = record(n, d)
        return ((word(row, 5)-5632)*256 + row[4], (word(row, 8)-1792)*256 + row[7])

    def speed(n, d):
        row = record(n, d)
        # Native positive Y velocity is upward.
        return (int.from_bytes(row[26:28], "little", signed=True),
                -int.from_bytes(row[28:30], "little", signed=True))

    def hp(n):
        return record(n, player)[0x27] & 127

    with (root/"calls.csv").open() as f:
        calls = [(int(q['n']), int(q['pc']), int(q['d'])) for q in csv.DictReader(f)]

    def visits(address, d):
        return [n for n, pc, slot in calls if pc == address and slot == d]

    def extend(d, n, x, y, duration):
        for age in range(duration+1):
            row = record(n+age, d)
            require(point(n+age, d) == (x*256-age*64, y*256), f"Windup {n+age}")
            require(word(row, 32) == 0xEA21 and row[56] == duration-age, f"Hand contact {n+age}")
            if age < duration:
                require(speed(n+age, d)[0] == -64 and row[3] == 0, f"Windup speed {n+age}")

    def recall(d, start, dock):
        """The horizontal integrator preserves Y and the helper adjusts one pixel."""
        require(visits(0x08B170, d) == list(range(start, dock+1)), "Retraction visits")
        for n in range(start, dock+1):
            x, y = point(n-1, d)
            boss_x, boss_y = point(n, 0xDD8)
            dy = boss_y//256 - y//256
            y += 256 if dy >= 4 else -256 if dy <= -4 else 0
            require(point(n, d) == (x+512, y) and speed(n, d) == (512, speed(n-1, d)[1]),
                    f"Diagonal {d:04X} at {n}")
            docked = abs((x+512)//256 - boss_x//256) < 8
            require(docked == (n == dock) and record(n, d)[1] == (4 if docked else 2), f"Dock at {n}")

    def check_throw():
        carrier = 0xE18
        require(record(3149, carrier)[10:12] == bytes((0x43, 6)), "No carrier")
        require(record(3150, player)[2] == 0x16 and record(3151, player)[2] == 8, "Release action")
        require(record(3154, carrier)[43] == 2 and record(3154, 0x1E89)[0] == 47, "Wall impact")
        for n in range(3149, 3203):
            require(point(n, hook) == point(3148, hook) and point(n, fist) == point(3148, fist),
                    f"Hand moved with X at {n}")
            require(point(n, carrier) == (max(20, 36-4*(n-3149))*256, 143*256), f"Carrier at {n}")
            if n > 3149:
                x, y = point(n, player)
                require((x//256, y//256) == (max(22, 36-4*(n-3150)), 143), f"Throw at {n}")
            if n >= 3154:
                require(record(n, carrier)[56] == 3202-n, f"Wall hold {n}")
        require(record(3202, carrier)[1] == 4 and record(3202, 0xA7B)[0] == 0x88, "Wall release")
        recall(hook, 3203, 3258)
        recall(fist, 3203, 3259)
        return dict(punch=3149, wall=3154, release=3202, retract=3203, dock=[3258, 3259])

    def check_return():
        # Left wall jumps take X above the hook. A delayed run escapes below it.
        wall, x, y = (2817, 22*256+202, 71*256+250) if trial == "high" else (2814, 22*256+86, 155*256+224)
        launch = wall+7
        fast = launch+64
        contact = fast+23
        dock = contact+64
        extend(fist, launch, 128, 143, 64)
        require(point(wall-1, hook) == (x+256, y), "Palm before the wall")
        for n in range(wall, contact+1):
            require(point(n, hook) == (x, y) and record(n, hook)[3] == 14 and
                    speed(n, hook) == (512, 0), f"Wall wait {n}")
        for n in range(fast, contact):
            require(point(n, fist) == ((112-4*(n-fast))*256, 143*256) and
                    speed(n, fist) == (-1024, 0), f"Free punch {n}")
        require(point(contact, fist) == (22*256, 143*256) and speed(contact, fist) == (512, 0),
                "Fist wall contact")
        require(all(hp(n) == 16 for n in range(2743, dock+1)), "Unexpected damage")
        recall(hook, contact+1, dock)
        recall(fist, contact+1, dock)
        return dict(wall=[wall, contact], retract=contact+1, dock=[dock, dock])

    extend(hook, 2743, 140, 141, 40)
    require(visits(0x32F41C, hook)[0] == 2744, "Open hand dispatch")
    if trial in ("miss", "high"):
        return check_return()

    initial = 32 if trial == "throw" else 16
    require((hp(2807), hp(2808), hp(2878), hp(2879), hp(3148), hp(3149)) ==
            (initial, initial-6, initial-6, initial-12, initial-12, max(0, initial-18)), "Hand damage")
    require(point(2807, hook) == point(2808, hook) == (37*256+202, 137*256+178), "Probe before motion")
    require(point(2808, player) == (27*256+224, 155*256+30), "Early player transfer")
    for n in range(2809, 3150):
        previous = point(n-1, hook)
        x, y = point(n, player)
        require((x//256, y//256) == (previous[0]//256, max(34, previous[1]//256)), f"Grip {n}")
        action = 0x16 if n < 2880 else 0x0E if n < 2910 else 8
        require(record(n, player)[2] == action, f"Captured action {n}")
    for n in range(2808, 3149):
        row = record(n, hook)
        if n < 2848:
            state, vy, y = 4, 32, 137*256+178+(n-2808)*32
        elif n < 2975:
            state, vy, y = 6, -1024, max(20, 142-4*(n-2848))*256+178
        elif n < 3035:
            state, vy, y = 8, 32, 20*256+178+(n-2975)*32
        else:
            state, vy, y = (10 if n < 3058 else 12), 1024, min(120, 28+4*(n-3035))*256+50
        require((row[3], speed(n, hook), point(n, hook)) ==
                (state, (0, vy), (37*256+202, y)), f"Lift or hold {n}")
    extend(fist, 3065, 128, 143, 64)
    require(visits(0x32F5BA, fist)[0] == 3066, "Second hand dispatch")
    for n in range(3129, 3149):
        require(point(n, fist) == ((112-4*(n-3129))*256, 143*256) and
                speed(n, fist) == (-1024, 0), f"Punch {n}")
    if trial == "throw":
        return check_throw()
    require(record(3149, 0xA7B)[0] == 0x8C, "Lethal punch")
    return dict(grab=2808, ceiling=2879, lower=3058, punch=3149)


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
            if (root / "vram.bin").exists() or (other / "vram.bin").exists():
                from x3_godkarmachine_fusion import entry_digests
                report["entry"] = entry_digests(root, first)
                require(report["entry"] == entry_digests(other, first), "Fusion entry differs")
            report["timing"] = check_fusion(root, first)
            report["wallImpacts"] = check_waves(root, first)
        elif args.trial in RASTER_TRIALS:
            from x3_godkarmachine_fusion import raster_window
            report["window"] = raster_window(root, first)
            require(report["window"] == raster_window(other, first), "Window scanout differs")
        elif args.trial == "aim":
            report["aimTargets"] = check_aim(root, first)
        elif args.trial in HAND_TRIALS:
            report["hands"] = check_hands(root, first, args.trial)
        else:
            report["damage"] = check_damage(root, first)
        if args.trial in ("fusion", "damage"):
            report["audio"] = check_audio(other)
        report["core"] = "BSNESv115+"
    else:
        require(all((args.emulator, args.rom, args.cx4)), "Provide --emulator, --rom and --cx4")
        report = capture(root, args.emulator, args.rom, args.cx4, args.mode, args.timeout, args.trial)
    print(json.dumps(report, indent=2))


if __name__ == "__main__":
    main()
