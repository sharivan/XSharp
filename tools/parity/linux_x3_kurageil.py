"""Observe the X3 USA lower-right port after a controlled loss of the body."""
import argparse
import csv
from hashlib import sha256
import json
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_probe_series import check_inputs
from linux_x2_water import private


MODES = ("normal", "paused")
ROUTES = ("observed", "restored")
LUA = r"""
local STEP,CONTROL=@STEP@,@CONTROL@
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
 local function w(a)return memory.read_u16_le(a,"WRAM")end
 local frame=assert(io.open(out.."samples.csv","w"))
 frame:write("frame,WRAM,VRAM,CGRAM,OAM,APURAM\n")
 local function record(n)
  local parts={n}
  for _,name in ipairs({"WRAM","VRAM","CGRAM","OAM","APURAM"})do
   parts[#parts+1]=memory.hash_region(0,memory.getmemorydomainsize(name),name)
  end
  frame:write(table.concat(parts,","),"\n")
  frame:flush()
  client.screenshot(out.."native-"..n..".png")
 end
 local log=assert(io.open(out.."effects.csv","w"))
 log:write("frame,site,stage,cp,x,y,hp,action,step,left,top,body,id,mode,phase,sub,bx,by,bhp,timer,port,returned,flag,length,main,subscreen,chain,p1,p2,p3,p4,p5,acc,xreg,v,h,vmain,dest,size,bg2\n")
 local function row(n,site,see)
  local boss=0
  for a=0xD18,0x1098,64 do
   if b(a)~=0 and b(a+10)==0x4A and b(a+11)==0 then boss=a;break end
  end
  local video=see and memory.hash_region(0xb000,0x800,"VRAM") or "-"
  local a=boss
  local r=emu.getregisters()
  local src=0x600+((r.X-4)&255)
  local line={n,site,b(0x1fae),b(0x1fb5),w(0x9dd),w(0x9e0),b(0x9ff),b(0x9da),b(0x9db),w(0x1e5d),w(0x1e60),boss,b(a+10),b(a+1),b(a+2),b(a+3),w(a+5),w(a+8),b(a+39),b(a+57),b(0x1cd90),b(0x1cd96),b(0xa7b),b(0xa5),b(0xc1),b(0xc2),b(0xd2),b(a+67),b(a+131),b(a+195),b(a+259),b(a+323),r.A&255,r.X,r.V,r.H,b(src),w(src+1),b(src+3),video}
  log:write(table.concat(line,","),"\n")
  log:flush()
 end
 local applied,hit,restored=false,false,0
 local saved={}
 local function watch(a)
  local id=event.on_bus_exec(function()
   local now=emu.framecount()+1
   if a==0x9ABC and not applied then
    row(now,"before",false)
    memory.write_u8(0x1FAE,11,"WRAM")
    memory.write_u8(0x1FAF,1,"WRAM")
    memory.write_u8(0x1FB5,2,"WRAM")
    memory.write_u8(0x1FD8,b(0x1fd8)|0x10,"WRAM")
    applied=true
   end

   if a==0x3CB949 and now==2024 then
    assert(not hit)
    hit=true
    local d=emu.getregister("D")
    assert(b(d+10)==74 and b(d+11)==0 and b(0x10D8)==0)
    row(now,"seed",true)
    local function put(pos,value)memory.write_u8(pos,value,"WRAM")end
    local function word(pos,value)memory.write_u16_le(pos,value,"WRAM")end
    put(d+39,1)
    word(0x10D8,0x0201)
    word(0x10F2,0x0600)
    word(0x10F8,0xB7FB)
    put(0x10E9,0x44)
    put(0x10E2,0)
    local box=0x60000+w(d+32)
    word(0x10DD,w(d+5)+memory.read_s8(box,"System Bus"))
    word(0x10E0,w(d+8)+memory.read_s8(box+1,"System Bus"))
   end
   if a==0x9ABC or now>=2020 then
    row(now,string.format("%06X",a),true)
   end
  end,a,"Kurageil location","System Bus")
  assert(id and #id>1)
 end
 for _,s in ipairs({0x9abc,0x9b44,0x3cb666,0x3cb75b,0x3cb99d,0x3cbe48,0x3cbeac,0x3cb971,0x3cb949,0x04cf5c,0x7e22bc,0x7e22ca,
                    0x7e2336,0x7e233b,0x3cbbec,0x3cbbf4,0x3cbeb9,0x3cbec1,0x3cbc04})do watch(s)end
 if not STEP then client.unpause() end
 for n=1,2090 do
  local right=n>=1230 and n<=2023
  joypad.set({Start=n==636 or n==720,Right=right,Left=false,B=false,Y=false,A=n>=1994 and n<=2023,Up=false,Down=false},1)
  if STEP then client.unpause() end
  emu.frameadvance()
  if STEP then client.pause() end
  assert(emu.framecount()==n and client.ispaused()==STEP and not movie.isloaded())
  settings()
  if n==2022 then
   for address=0xB000,0xB7FE,2 do saved[address]=memory.read_u16_le(address,"VRAM")end
  end
  if n==2025 and CONTROL then
   row(n,"control",true)
   for address=0xB000,0xB7FE,2 do
    if saved[address]~=memory.read_u16_le(address,"VRAM") then
     memory.write_u16_le(address,saved[address],"VRAM")
     restored=restored+1
    end
   end
   assert(restored==30)
  end
  if n>=1200 then row(n,"state",n>=2020) end
  if n>=2020 then record(n) end
 end
 assert(applied and hit and restored==(CONTROL and 30 or 0))
 frame:close()
 client.pause()
 log:close()
end
local ok,err=xpcall(trial,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(err))
result:close()
client.exit()
"""


def script(folder, mode, route):
    root = private(folder)
    require(not any(c in str(root) for c in ("]]", "\r", "\n")) and mode in MODES and route in ROUTES, "Unexpected output or trial")
    return (LUA.replace("@STEP@", str(mode == "paused").lower()).replace("@CONTROL@", str(route == "restored").lower())
            .replace("@OUT@", root.as_posix()).replace("@ROM@", audit.REVISIONS["X3"].upper()))


def capture(folder, emulator, rom, firmware, mode, route, timeout=720):
    """Run from boot in isolation. The Lua script enforces the stepping mode."""
    folder = private(folder)
    check_inputs("X3", rom, firmware)
    require(not folder.exists() and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and timeout > 0,
            "Choose a new private output and the BizHawk 2.11 Linux executable")
    audit.capture(folder, emulator, None, rom, firmware, "X3", "normal", timeout,
                  script_text=script(folder, mode, route), x11_shm=False)
    return audit.playback_checks(folder, mode, "X3")


DEST = audit.ROOT/"docs/parity/native-kurageil-display"
NATIVE = audit.ROOT/"docs/parity/native-kurageil-ports/ports.json"
WINDOW = range(2020, 2091)
DOMAINS = ("WRAM", "VRAM", "CGRAM", "OAM", "APURAM")
COLUMNS = ("frame site stage cp x y hp action step left top body id mode phase sub bx by bhp timer "
           "port returned flag length main subscreen chain p1 p2 p3 p4 p5 acc xreg v h vmain dest size bg2").split()


def pixels(path):
    from PIL import Image
    with Image.open(path) as im:
        require(im.format == "PNG" and im.size == (256, 224), "Different SNES output size")
        return im.convert("RGBA").tobytes()


def visual_difference(left, right):
    require(len(left) == len(right) == 256*224*4, "Unexpected RGBA buffer")
    if left == right:
        return None
    # Compare complete scanlines first. Changed pixels in one line share
    # the same vertical bound and count once even if all four bytes differ.
    total, xmin, ymin, xmax, ymax = 0, 256, 224, -1, -1
    pitch = 256 * 4
    for y in range(224):
        start = pitch * y
        a, b = left[start:start+pitch], right[start:start+pitch]
        if a == b:
            continue
        row = [x for x, (p, q) in enumerate(zip(memoryview(a).cast("I"),
                                                memoryview(b).cast("I"), strict=True)) if p != q]
        total += len(row)
        xmin, xmax = min(xmin, row[0]), max(xmax, row[-1])
        ymin, ymax = min(ymin, y), y
    return [total, xmin, ymin, xmax, ymax]


def domains(folder):
    with (folder/"samples.csv").open(encoding="ascii", newline="") as stream:
        reader = csv.reader(stream, strict=True)
        require(next(reader) == ["frame", *DOMAINS], "Unexpected memory domain order")
        rows = list(reader)
    for i, row in zip(WINDOW, rows, strict=True):
        require(len(row) == 6 and row[0] == str(i) and all(audit.SHA256.fullmatch(v) for v in row[1:]),
                f"Different domain trace at {i}")
    return [r[1:] for r in rows]


def contrast(a, b):
    first, second = domains(a), domains(b)
    changes, images = [], []
    for i, left, right in zip(WINDOW, first, second, strict=True):
        delta = [key for key, x, y in zip(DOMAINS, left, right, strict=True) if x != y]
        require(delta == (["VRAM"] if i >= 2025 else []), f"Unexpected memory difference at {i}")
        if delta:
            changes.append(i)
        filename = f"native-{i}.png"
        diff = visual_difference(pixels(a/filename), pixels(b/filename))
        expected = [677, 57, 30, 112, 68] if i >= 2027 and i % 2 else None
        require(diff == expected, f"Pixel change at {i}")
        if diff:
            images.append(i)
    return dict(firstVram=changes[0], vramSteps=len(changes), changedImages=images,
                changedPixels=677, inclusiveBounds=[57, 30, 112, 68])


def observations(folder):
    with (folder/"effects.csv").open(encoding="ascii", newline="") as stream:
        reader = csv.reader(stream, strict=True)
        require(next(reader) == COLUMNS, "Unknown observer format")
        result = [{k: (v if k in ("site", "bg2") else int(v)) for k, v in zip(COLUMNS, r, strict=True)}
                  for r in reader]
    require([r["frame"] for r in result if r["site"] == "state"] == list(range(1200, 2091))
            and all(a["frame"] <= b["frame"] for a, b in zip(result, result[1:])), "Missing samples")
    return result


def sites(frame, route):
    order = []
    if frame in (2023, 2025):
        order.extend(["7E22BC"]*6+["7E22CA"])
    order.extend(("7E2336", "7E233B"))
    if frame == 2022:
        order.append("3CB99D")
    if frame == 2024:
        order.append("seed")
    if frame <= 2024:
        order.append("3CB949")
    if frame == 2024:
        order.extend(("04CF5C", "3CB971", "3CBEAC"))
    if frame in (2022, 2024):
        order.append("3CBE48")
    if frame >= 2056:
        order.append("3CBC04")
    if frame >= 2025:
        order.extend(("3CBBEC", "3CBBF4"))
    if frame == 2025 and route == "restored":
        order.append("control")
    return [*order, "state"]


def analyze(rows, route, evidence):
    """Join the two original CPU requests to the actual pre-DMA and post-DMA pages."""
    require(route in ROUTES and evidence["romSha1"] == audit.REVISIONS["X3"], "Wrong X3 trial")
    requests = evidence["trials"]["5-after"]["requests"]
    first, last = requests
    require([(r["visit"], r["request"]["selector"], r["request"]["length"], r["againstIdle"])
             for r in requests] == [(98, 3, 92, 30), (100, 6, 62, 30)], "Wrong CPU trace")
    idle, opened = [first["pageHistory"][idx].upper() for idx in (0, -1)]
    require(idle != opened and last["pageHistory"] == [opened.lower()]*7, "Different cleanup page")
    expected = [(828, "before"), (828, "009ABC")]+[(n, "state") for n in range(1200, 2020)]
    expected.extend((n, site) for n in WINDOW for site in sites(n, route))
    require([(r["frame"], r["site"]) for r in rows] == expected, "Unexpected visit order")
    require([(r["stage"], r["cp"]) for r in rows[:2]] == [(0, 0), (11, 2)], "Invalid admission")
    states = {r["frame"]: r for r in rows if r["site"] == "state"}
    require(next(i for i, r in states.items() if r["id"] == 74 and r["body"]) == 1368,
            "First body observation changed")
    for i in range(1878, 1944):
        s = states[i]
        require((s["sub"], s["timer"], s["bhp"]) == (4, 2-i%2, (i-1878)//2), f"Health fill at {i}")
    for i in range(1944, 1993):
        s = states[i]
        require((s["mode"], s["action"], s["step"], s["flag"], s["timer"], s["port"])
                == (2, 30, 4, 128, 30, 0), f"Changed initial hold at {i}")
    for i in range(1993, 2022):
        s = states[i]
        require((s["mode"], s["flag"], s["timer"], s["port"]) == (2, 0, 2022-i, 0),
                f"Different preselection clock at {i}")

    batches = {i: [] for i in WINDOW}
    for r in rows:
        if r["frame"] in batches:
            batches[r["frame"]].append(r)
    masks, effects = [], []
    for i, events in batches.items():
        lookup = {r["site"]: r for r in events}
        s = states[i]
        require((s["stage"], s["cp"], s["body"], s["id"], s["by"]) == (11, 2, 0x0D18, 74, 536),
                f"Changed boss identification at {i}")
        previous = states[i-1]
        main, sub = lookup["7E2336"], lookup["7E233B"]
        pair = [main["acc"], sub["acc"]]
        require(pair == [previous["main"], previous["subscreen"]]
                == [main["main"], sub["subscreen"]] and 225 <= main["v"] <= sub["v"] < 262,
                f"Different mask publication at {i}")
        masks.append([i, *pair, s["main"], s["subscreen"]])
        if i >= 2025:
            first_store, second_store = lookup["3CBBEC"], lookup["3CBBF4"]
            require([first_store["acc"], second_store["acc"]] == [n ^ 2 for n in pair]
                    == [s["main"], s["subscreen"]]
                    and first_store["main"] == main["acc"] and second_store["main"] == s["main"]
                    and second_store["subscreen"] == sub["acc"], f"Mask toggle changed at {i}")
            require((s["mode"], s["timer"], s["sub"]) == (4, max(0, 2055-i), 2 if i >= 2056 else 0),
                    f"Different defeat delay at {i}")
        if i in (2022, 2024):
            request = first if i == 2022 else last
            packet = request["request"]
            require((lookup["3CBE48"]["acc"], s["length"]) == (packet["selector"], packet["length"]),
                    "Missed queue publication")
        else:
            require(s["length"] == 0, "Queue was still occupied")
        if i in (2023, 2025):
            request = first if i == 2023 else last
            packet = request["request"]
            runs = [r for r in events if r["site"] == "7E22BC"]
            require(all(r["vmain"] == 128 and r["acc"] == 1 and r["length"] == packet["length"] for r in runs)
                    and [[r["xreg"]-4, r["dest"], r["size"]] for r in runs] == packet["transfers"],
                    "Unexpected DMA registers")
            end = lookup["7E22CA"]
            require(end["length"] == end["xreg"] == packet["length"] and
                    [r["bg2"].lower() for r in [*runs, end]] == request["pageHistory"],
                    "Different intermediate BG2 page")
            effects.append(dict(frame=i, selector=packet["selector"], runs=len(runs), bytesQueued=packet["length"],
                                wordsChanged=request["modifiedWords"], wordsLeft=request["againstIdle"]))
        if i == 2022:
            decision = lookup["3CB99D"]
            require([decision[k] for k in ("x", "y", "bx", "by", "bhp", "port", "timer")]
                    == [4700, 687, 4629, 536, 32, 0, 112] and (s["p5"], s["port"]) == (2, 5),
                    "Changed selection")
        if i == 2024:
            require([lookup[k]["bhp"] for k in ("seed", "3CB949", "04CF5C", "3CB971")] == [32, 1, 1, 128]
                    and [lookup["3CBEAC"][k] for k in ("mode", "acc", "xreg")] == [4, 6, 5]
                    and (s["bhp"], s["p5"], s["flag"]) == (0, 0, 158), "Changed lethal hit")
        if i == 2025 and route == "restored":
            require(lookup["control"]["bg2"] == opened, "Unexpected control baseline")
        restored = route == "restored" and i >= 2025
        require(s["bg2"] == (idle if i <= 2022 or restored else opened), f"Changed BG2 state at {i}")
    return dict(firstBody=1368, fillBegin=1878, full=1942, active=1944, firstTick=1993, choice=2022,
                hit=2024, transition=2056, events=len(rows)-len(states), transfers=effects, masks=masks)



def measure_pair(base, route, native, identity):
    logs, warnings, pictures = [], [], []
    for mode in MODES:
        folder = private(base/mode)
        portable = folder/"emulator"
        check_inputs("X3", folder/"source.sfc", portable/"Firmware/SNES_cx4.rom")
        require(not (folder/"recording.bk2").exists() and
                (folder/"read.lua").read_text(encoding="utf-8") == script(folder, mode, route),
                f"Wrong input or altered {route} observer")
        require(audit.digest(portable/"EmuHawk.exe") == identity["emuhawkSha256"]
                and audit.digest(portable/"dll"/"bsnes.wbx.zst") == identity["waterboxFileSha256"],
                "Unexpected EmuHawk or core")
        warnings.append(audit.playback_checks(folder, mode, "X3"))
        rows = observations(folder)
        summary = analyze(rows, route, native)
        domains(folder)
        require({p.name for p in folder.glob("native-*.png")} == {f"native-{i}.png" for i in WINDOW},
                f"Wrong image count in {mode}")
        logs.append([audit.digest(folder/key) for key in ("samples.csv", "effects.csv")])
        images = []
        for i in WINDOW:
            path = folder/f"native-{i}.png"
            images.append([audit.digest(path), sha256(pixels(path)).hexdigest().upper()])
        pictures.append(images)
    require(logs[0] == logs[1] and pictures[0] == pictures[1], f"Different execution modes in {route}")
    return dict(memorySha256=logs[0][0], eventsSha256=logs[0][1], warnings=warnings,
                images=pictures[0], summary=summary), rows


def verify(paths):
    from linux_x3_contact_mirror import manifest

    identity = manifest()
    native = json.loads(NATIVE.read_bytes())
    require(set(paths) == set(ROUTES) and len({p.resolve() for p in paths.values()}) == 2,
            "Choose two distinct private trials")
    studies, logs = {}, {}
    for route in ROUTES:
        studies[route], logs[route] = measure_pair(private(paths[route]), route, native, identity)
    restored = [r for r in logs["restored"] if r["site"] != "control"]
    require(all(dict(a, bg2=None) == dict(b, bg2=None) for a, b in zip(logs["observed"], restored, strict=True)),
            "Unexpected additional state changes")
    difference = contrast(*(paths[k]/"normal" for k in ROUTES))
    masks = studies["observed"]["summary"]["masks"]
    visible = [i for i, main, sub, _, _ in masks if i > 2025 and main & sub & 2]
    require(visible == difference["changedImages"], "Unexpected relationship to mask writes")
    result = dict(game="X3", romSha1=audit.REVISIONS["X3"], cx4Sha1=audit.CX4,
                  core=audit.CORES["X3"], emuhawkSha256=identity["emuhawkSha256"],
                  waterboxFileSha256=identity["waterboxFileSha256"], observerSha256=sha256(LUA.encode()).hexdigest(),
                  requestsSha256=audit.digest(NATIVE), commonObservations=len(restored),
                  modes=list(MODES), firstFrame=WINDOW.start, lastFrame=WINDOW.stop-1, pairs=2*len(WINDOW),
                  difference=difference, trials=studies)
    return validate(result)


def validate(data):
    """Validate the public receipt independently of the presence of private captures."""
    from linux_x3_contact_mirror import manifest

    identity = manifest()
    require(all(data[k] == identity[k] for k in ("emuhawkSha256", "waterboxFileSha256")),
            "Different runtime digests")
    require((data["game"], data["romSha1"], data["cx4Sha1"], data["core"]) ==
            ("X3", audit.REVISIONS["X3"], audit.CX4, audit.CORES["X3"]), "Unexpected SNES revision or core")
    require(data["observerSha256"] == sha256(LUA.encode()).hexdigest()
            and data["requestsSha256"] == audit.digest(NATIVE), "Changed script or comparison inputs")
    require((data["modes"], data["firstFrame"], data["lastFrame"], data["pairs"], data["commonObservations"])
            == (list(MODES), 2020, 2090, 142, 1228) and set(data["trials"]) == set(ROUTES),
            "Unexpected window, mode or trial")
    delta = data["difference"]
    require(delta == dict(firstVram=2025, vramSteps=66, changedImages=list(range(2027, 2090, 2)),
                          changedPixels=677, inclusiveBounds=[57, 30, 112, 68]), "Changed control differences")
    for route, record in data["trials"].items():
        require(all(audit.SHA256.fullmatch(record[key]) for key in ("memorySha256", "eventsSha256"))
                and len(record["images"]) == len(WINDOW)
                and all(len(row) == 2 and all(audit.SHA256.fullmatch(s) for s in row) for row in record["images"]),
                "Invalid per-mode digests")
        require(record["warnings"] == [dict(waterboxHashMismatch=0, x11BadMatch=2)]*2,
                "Recheck environment warnings")
        summary = record["summary"]
        require([summary[k] for k in ("firstBody", "fillBegin", "full", "active", "firstTick", "choice",
                                      "hit", "transition", "events")]
                == [1368, 1878, 1942, 1944, 1993, 2022, 2024, 2056, 337+int(route == "restored")],
                "Changed actor timeline")
        require(summary["transfers"] == [
            dict(frame=2023, selector=3, runs=6, bytesQueued=92, wordsChanged=30, wordsLeft=30),
            dict(frame=2025, selector=6, runs=6, bytesQueued=62, wordsChanged=0, wordsLeft=30)],
            "Changed display operations")
        previous = [23, 19]
        for i, row in zip(WINDOW, summary["masks"], strict=True):
            now = [21, 17] if i >= 2025 and i % 2 else [23, 19]
            require(row == [i, *previous, *now], f"Changed publication or mirror on {i}")
            previous = now
    a, b = (data["trials"][k]["images"] for k in ROUTES)
    for i, x, y in zip(WINDOW, a, b, strict=True):
        require([v != w for v, w in zip(x, y, strict=True)] == [i in delta["changedImages"]]*2,
                f"Different PNG or RGBA relationship on {i}")
    return data



def describe(data):
    return """# X3 stage 11 · the last open port

What remains visible when the selected attachment uses the wrong closing
list? A [CPU walk](../native-kurageil-ports/README.md) found that selector
6 does not touch the already open lower-right port. In the original
renderer, returning those 30 words to idle changes 677 pixels on 32 of the
71 images. [The controller comparison](../native-kurageil-cleanup/README.md)
documents the corresponding XSharp policy. The pixel count comes from two
paths in the original renderer.

## Controlled power-on trial

Use the X3 USA image and CX4 identified by the [paired receipt](paired.json).
Each route starts from power-on, with the first advance numbered 1. There is
no recording or imported state. Input is scripted. The route and lethal
hit are interventions, so this result establishes no complete scene.

| Advance | Input or observation |
|---:|---|
| 636, 720 | Press Start on each of these single advances. |
| 828 | At the first `$00:9ABC` supply stage 11 decimal, `$1FAF=1`, checkpoint 2 and set bit 4 of `$1FD8`. |
| 1230–2023 | Hold Right. Hold A as well on 1994–2023. |
| 1368 | First active event `$4A` in the watched body slot, at `$0D18`. |
| 1878–1944 | The fill starts with counter 2, reaches 32 HP on 1942 and changes mode from 0 to 2 on 1944. |
| 1944–1992 | The first choice timer holds at 30. X remains at action `$1E`, step 4 with `$0A7B=80` in hex. The 48 advances after 1944 do not decrement the timer. |
| 1993–2022 | The first decrement gives 29 on 1993. On selection, `$3C:B99D` sees X at (4700,687), body at (4629,536) with 32 HP. Port 5 requests selector 3 and queues 92 bytes. |
| 2023 | The copied reader performs six runs to 34 VRAM words. Exactly 30 change. |
| 2024 | Before `$3C:B949` supply one HP and an overlapping normal pellet in free slot `$10D8`. The scan enters `$04:CF5C`, then `$3C:B971` sets defeat mode. At `$3C:BEAC` the child has X register 5 and accumulator 6. |
| 2025 | All six runs from the 62-byte cleanup leave the lower-right page unchanged. The control alone now restores exactly 30 differing words in VRAM from the idle page saved at the end of 2022. |
| 2055–2056 | The defeat timer reaches zero on 2055. `$3C:BC04` enters the transition on 2056. The mask alternation continues through the sampled end on 2090. |

At `$7E:22BC` each recorded header has `VMAIN=80` in hex. The check
joins X minus 4, destination, byte count and the hash of VRAM
`$B000..B7FF` to the CPU record before each transfer. It checks the
last page at `$7E:22CA`. The reported page is 2,048 bytes. Queue
sizes include the four-byte headers. The activation wait is an
observation on this route. The current probe does not identify its cause.

## Why only alternating images change

The [NMI reader](../native-code/x3/x3-interrupts.md) takes the previous
step's main and sub mirrors at `$7E:2336` and `$7E:233B` for stores to
`$212C` and `$212D`. The [actor](../native-code/x3/x3-actor-4a.md)
later toggles bit 1 of both mirrors at `$3C:BBEC` and `$3C:BBF4`.

| Advance | Published masks | End mirrors | Result |
|---:|---|---|---|
| 2025 | `17 / 13` | `15 / 11` | The intervention follows this image. |
| 2026 | `15 / 11` | `17 / 13` | BG2 disabled, images equal. |
| 2027 | `17 / 13` | `15 / 11` | BG2 enabled, 677 pixels differ. |
| 2028 | `15 / 11` | `17 / 13` | BG2 disabled, images equal. |

Masks are hexadecimal. Every subsequent enabled image through 2089
differs at exactly 677 pixel positions within inclusive bounds x 57–112
and y 30–68 in the 256 × 224 output. The other 39 images agree.
All five domain hashes agree through 2024. Only VRAM differs from 2025
through 2090. After excluding the page hash and the single intervention
marker, all 1,228 observations match across the two routes.

## Reproduce

On Linux, use the original BizHawk 2.11 build with BSNESv115+, Mono, Xvfb,
xauth and Pillow. Run `tools/parity/linux_x3_kurageil.py` with `--observed`
and `--restored` pointing to distinct private directories outside Git.
To capture, use new directories and add `--capture --emulator PATH/EmuHawk.exe
--rom PATH --cx4 PATH`. Omit those four flags to check existing runs.
Use `--write` to regenerate the two public reports after validation.

For each route, normal playback at 100% and paused single advances agree
on every event, memory sample and PNG and RGBA buffer across 2020–2090.
The emulator runs muted, with clock throttle on and frame skip disabled.
Each log has two X11 BadMatch warnings and no Waterbox hash mismatch.
The receipt lists pairs of PNG and RGBA digests in frame order and mask
rows as advance, published main and sub, end main and sub. The template
digest excludes local paths. All images and emulator files stay private.
"""


def documents(data):
    validate(data)
    return {"paired.json": json.dumps(data, indent=2)+"\n", "README.md": describe(data)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ROUTES:
        parser.add_argument("--"+key, type=Path, required=True)
    for key in ("emulator", "rom", "cx4"):
        parser.add_argument("--"+key, type=Path)
    parser.add_argument("--timeout", type=int, default=720)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    paths = {k: private(getattr(args, k)) for k in ROUTES}
    if args.capture:
        if not all((args.emulator, args.rom, args.cx4)):
            parser.error("Capture requires --emulator, --rom and --cx4")
        a, b = paths.values()
        require(a != b and a not in b.parents and b not in a.parents and not a.exists() and not b.exists(),
                "Choose two new independent private directories")
        for route, base in paths.items():
            base.mkdir(mode=0o700, parents=True)
            for mode in MODES:
                capture(base/mode, args.emulator, args.rom, args.cx4, mode, route, args.timeout)
    data = verify(paths)
    for name, text in documents(data).items():
        target = DEST/name
        if args.write:
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(target.read_text(encoding="utf-8") == text, f"Stale display report {name}")
    print(f"Verified {data['pairs']} pairs and {len(data['difference']['changedImages'])} changed images")


if __name__ == "__main__":
    main()
