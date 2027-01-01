"""Observe one controlled pause from a private X3 USA BK2 initial state.

This is an input branch. Only sample zero belongs to movie playback.
All captured images, domain hashes and callback logs stay outside Git.
"""
import argparse
from hashlib import sha256
from pathlib import Path
import csv
import json
import sys

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_x2_water import private
from linux_x3_contact_mirror import manifest, reference


LAST = 306
CLOSE = {"pulse": 126, "blocked": 126, "single": 127}
MODES = ("normal", "paused-a")
SITES = (0xC5CE, 0xC64B, 0xCB7B, 0xCB9A, 0xCBB2, 0xCBFD, 0xCC00, 0xCC03,
         0xCC1D, 0xCC27, 0xCC2A, 0xCC4F, 0xCC84, 0xC64E, 0xCB28, 0xCCA1, 0xCCA4, 0xCCA7, 0xCCA9, 0xCAD1, 0xC6D9,
         0xCCAD, 0xCCB3, 0xCB2B, 0xB47A, 0xB730, 0xB816, 0x7E226D, 0x7E2270, 0x7E2271, 0x7E227A)
FIELDS = ("frame pc cycle v h a x y d bank p stage form id length busy cursor "
          "mode dest count source expanded video").split()
WATCH = r"""
local events=assert(io.open(out.."pause.csv","w"))
events:write("@FIELDS@\n")
local function watch(site)
 local id=event.on_bus_exec(function()
  local r=emu.getregisters()
  local now=emu.totalexecutedcycles()
  local index=0x500+(r.X & 255)
  local ram,video="-","-"
  if site==0x7E226D or site==0x7E2270 or site==0x7E2271 or site==0x7E227A or site==0xCC4F or site==0xB816 or site==0xCCAD or site==0xCCB3 then
   ram=memory.hash_region(0x10000,0x2E00,"WRAM")
   video=memory.hash_region(0x2200,0x2E00,"VRAM")
  end
  local row={emu.framecount()+1,r.PC,now,r.V,r.H,r.A,r.X,r.Y,r.D,r.B,r.P,b(0x1FAE),
             b(0x1F11),b(0x98),u(0xF9),b(0xF5),b(0xA4),b(index),u(index+1),
             u(index+3),t(index+5),ram,video}
  events:write(table.concat(row,","),"\n")
  events:flush()
 end,site,"Pause source and transfer","System Bus")
 assert(id and #id>1)
end
for _,s in ipairs({@SITES@})do watch(s)end
local extra=assert(io.open(out.."context.csv","w"))
extra:write("frame,stage,checkpoint,obj,bg,first,second,overrides,saved,main,objects,maps,expand,queue,inline,rows,pad,history,pressed\n")
local pads=assert(io.open(out.."control.csv","w"))
pads:write("frame,start,held,previous,mapped,phase,substep,page,brightness,worker,prefix,video\n")
local function controls(i)
 return (i>=160 and i<=162) or (i>=8 and i<=9) or (i>=80 and i<=82) or (i==@CLOSE@)
end
local function detail(i)
 local ctx={i,b(0x1FAE),b(0x1FB5),b(0x1F18),b(0x1F19),b(0x1F60),b(0x1F61),
            b(0x1F62),b(0x1F5B),b(0x30),b(0x40),b(0x50),b(0x90),b(0xA4),b(0xA5),
            u(0xA6),u(0x0A0E),u(0x0A10),u(0x0A12)}
 extra:write(table.concat(ctx,","),"\n")
 extra:flush()
 local row={i,controls(i) and 1 or 0,u(0xA8),u(0xAA),u(0x0A12),b(0x1ED9),b(0x1EDA),b(0x1F11),b(0xB4),b(0xF5),
            memory.hash_region(0x10000,0x2E00,"WRAM"),memory.hash_region(0x2200,0x2E00,"VRAM")}
 pads:write(table.concat(row,","),"\n")
 pads:flush()
end
"""
POLICY = r"""  if site==0xCBB2 then
   assert(saved==nil)
   saved=b(0x1F5D)
   assert((saved&128)==0)
   memory.write_u8(0x1F5D,saved|128,"WRAM")
   put("availability",emu.framecount()+1,saved,b(0x1F5D))
  elseif site==0xCC03 then
   assert(saved~=nil and b(0x1F5D)==(saved|128))
   memory.write_u8(0x1F5D,saved,"WRAM")
   put("restore",emu.framecount()+1,b(0x1F5D))
   saved=nil
  end
"""
PAD = r""" local buttons={Up=false, Down=false, Left=false, Right=false, A=false, B=false,
                X=false, Y=false, L=false, R=false, Start=controls(i), Select=false}
 joypad.set(buttons,1)
 emu.frameadvance()"""


def script(folder, mode, branch):
    require(branch in CLOSE and mode in MODES, "Unknown pause branch or playback mode")
    code = audit.render(private(folder), "X3", mode)
    observer = WATCH.replace("@CLOSE@", str(CLOSE[branch])).replace("@SITES@", ",".join(map(str, SITES)))
    observer = observer.replace("@FIELDS@", ",".join(FIELDS))
    if branch == "blocked":
        observer = observer.replace("local function watch(site)", "local saved=nil\nlocal function watch(site)")
        observer = observer.replace("  local now=emu.totalexecutedcycles()", POLICY+"  local now=emu.totalexecutedcycles()")
    for old, new in (
            ("local LAST = 60", f"local LAST = {LAST}"),
            ("local function sample(i)", observer+"local function sample(i)\n detail(i)"),
            ('assert(movie.isloaded() and (movie.mode()=="PLAY" or (i==LAST and movie.length()==i)),"Movie stopped early")',
             'assert(i==0 or not movie.isloaded(),"Expected controlled pad inputs")'),
            ("\nsample(0)\n", '\nsample(0)\nmovie.stop()\nput("branch",tostring(movie.isloaded()),emu.framecount())\n'),
            ("\n emu.frameadvance()", "\n"+PAD),
            ("\nlog:close()", "\nevents:close()\nextra:close()\npads:close()\nlog:close()")):
        require(code.count(old) == 1, "Review the movie capture template")
        code = code.replace(old, new)
    return code


def capture(folder, emulator, movie, rom, firmware, mode, branch, timeout=900):
    ref = reference("climb")
    require(mode in MODES and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and
            audit.digest(movie) == ref["movie_sha256"] and timeout > 0 and
            audit.inspect(movie, rom, firmware) == ("X3", ref["inputs"]), "Wrong input, image, version or mode")
    folder = private(folder)
    require(not folder.exists(), "Choose a new private directory")
    audit.capture(folder, emulator, movie, rom, firmware, "X3", mode, timeout,
                  script_text=script(folder, mode, branch), x11_shm=False)
    return audit.playback_checks(folder, mode, "X3")


DEST = audit.ROOT/"docs/parity/native-x3-pause-staging"
CONTROL = "frame start held previous mapped phase substep page brightness worker prefix video".split()
CONTEXT = ("frame stage checkpoint obj bg first second overrides saved main objects maps expand queue inline rows "
           "pad history pressed").split()
SNAPSHOT = "frame raw pad history pressed phase substep page brightness worker".split()
SAMPLES = LAST + 1
TRACES = ("control.csv", "context.csv", "pause.csv")
REGIONS = {**audit.SIZES, "APURAM": 65536}


def table(path, header):
    """Require exact headers, widths, decimal fields and source-frame order."""
    result = []
    with path.open(encoding="utf-8", newline="") as stream:
        reader = csv.reader(stream, strict=True)
        require(next(reader, []) == header, f"Unexpected columns in {path.name}")
        for values in reader:
            row = {}
            for key, value in zip(header, values, strict=True):
                if key in ("expanded", "video", "prefix"):
                    require((header == FIELDS and value == "-") or audit.SHA256.fullmatch(value),
                            f"Invalid digest in {path.name}")
                    row[key] = value
                else:
                    require(value.isascii() and value.isdecimal(), f"Invalid {key} in {path.name}")
                    row[key] = int(value)
            result.append(row)
    if header == FIELDS:
        require(result and all(e["pc"] in SITES and 1 <= e["frame"] <= LAST and e["stage"] == 5
                               and e["busy"] in (0, 1) and e["v"] < 263 and e["h"] <= 340 for e in result)
                and all(a["cycle"] < b["cycle"] and a["frame"] <= b["frame"] for a, b in zip(result, result[1:])),
                "Invalid callback coordinates or execution order")
    else:
        require([r["frame"] for r in result] == list(range(SAMPLES)), f"Missing frame in {path.name}")
    return result


def changes(rows):
    return [r for i, r in enumerate(rows) if i == 0 or r[1:] != rows[i-1][1:]]


def pad(branch, i):
    return int(i in (8, 9, 80, 81, 82, CLOSE[branch], 160, 161, 162))


def read_inputs(branch, ctrl, ctx, states):
    for i, (a, b, state) in enumerate(zip(ctrl, ctx, states, strict=True)):
        require(a["start"] == pad(branch, i) and a["held"] == (0x1000*a["start"] if i else 0x4000)
                and a["previous"] == (ctrl[i-1]["held"] if i else 0x4000) and a["mapped"] == b["pressed"],
                f"Raw or mapped input changed at {i}")
        require([b[k] for k in CONTEXT[1:9]] == [5, 0, 2, 0, 0, 0, 0, 0] and b["main"] == 2
                and b["maps"] == 0 and state["stage"] == 5 and state["hp"] == 22, f"Context changed at {i}")
    # A release between samples can be invisible to the mapped history.
    edges = [i for i in range(92, SAMPLES) if ctx[i]["pressed"] & 0x1000]
    require(len(edges) == 1, "Expected a single closing edge")
    close, = edges
    require(ctrl[close]["phase"] == 4 and ctrl[close-1]["phase"] == 2, "No mapped close")
    snapshots = [[i, a["held"], b["pad"], b["history"], b["pressed"], a["phase"], a["substep"],
                  a["page"], a["brightness"], a["worker"]]
                 for i in range(80, close+70) for a, b in [(ctrl[i], ctx[i])]]
    resume = next((i for i in range(81, SAMPLES) if states[i]["rng"] != states[80]["rng"]), None)
    require(resume == close+69 and states[79]["rng"] != states[80]["rng"], "Gameplay RNG timing changed")
    return close, changes(snapshots)


def once(events, pc):
    rows = [e for e in events if e["pc"] == pc]
    require(len(rows) == 1, f"Expected one visit to {pc:06X}")
    return rows[0]


def decompress(events):
    starts, ends = ([e for e in events if e["pc"] == p] for p in (0xB730, 0xB816))
    spans = []
    last = -1
    for a, b in zip(starts, ends, strict=True):
        require(last < a["cycle"] < b["cycle"] and a["busy"] == 1 and b["busy"] == 0
                and a["id"] == b["id"] and b["length"] > 0, "Unpaired expansion")
        spans.append([a["id"], a["frame"], b["frame"], b["length"]])
        last = b["cycle"]
    return spans


def transfer(events, ctrl, close):
    """Compare a 0x2E00-byte window. VRAM addresses in the queue are words."""
    target = ctrl[0]["video"]
    dma = [e for e in events if e["pc"] == 0x7E226D and e["source"] >> 16 == 0x7F]
    chunk, = [e for e in dma if e["dest"] == 0x1100]
    index = events.index(chunk)
    sequence = events[index:index+4]
    require([r["pc"] for r in sequence] == [0x7E226D, 0x7E2270, 0x7E2271, 0x7E227A]
            and (chunk["mode"], chunk["count"], chunk["source"]) == (128, 0x2E00, 0x7F0000),
            "Different stage DMA")
    require(all(r["expanded"] == target and r["frame"] == close+20 and r["video"] != "-" for r in sequence)
            and [r["video"] == target for r in sequence] == [False, False, True, True]
            and sequence[0]["video"] == sequence[1]["video"] == ctrl[close+19]["video"],
            "Missing in-DMA evidence")
    post = once(events, 0xCCB3)
    require(post["cycle"] > sequence[-1]["cycle"] and post["video"] == post["expanded"] == target
            and post["frame"] == close+20, "Unexpected return after stage DMA")
    ready = next((i for i, c in enumerate(ctrl) if c["prefix"] == target), None)
    require(ready and all((c["prefix"] == target) == (ready <= i < close+20)
                          and (c["video"] == target) == (i < 104 or i >= close+20) for i, c in enumerate(ctrl)),
            "Changed expansion or VRAM identity interval")
    return dict(prefixAt=ready, dma=[[e["frame"], e["source"], e["count"], e["dest"]] for e in dma],
                raster=[[r["pc"], r["v"], r["h"], r["cycle"]-chunk["cycle"]] for r in (*sequence, post)])


def analyze(folder, branch):
    ctrl, ctx, events, states = [table(folder/name, hdr) for name, hdr in
                                 zip((*TRACES, "frames.csv"), (CONTROL, CONTEXT, FIELDS, audit.FIELDS), strict=True)]
    close, transitions = read_inputs(branch, ctrl, ctx, states)
    waits = [once(events, n) for n in (0xCCA4, 0xCCA7, 0xCCAD)]
    require([e["frame"] for e in waits] == [close+18, close+19, close+19]
            and all(e["busy"] == 0 for e in waits[1:]), "Changed wait or post")
    queue = [[i, b["rows"]] for i, b in enumerate(ctx) if i >= 80 and b["rows"]]
    objects = [[i, b["objects"]] for i, b in enumerate(ctx) if i >= 80 and b["objects"]]
    require(queue == [[close+j, 320] for j in range(11, 19)]
            and objects == [[close+j, 2] for j in range(20, 34)], "Queue residence changed")
    frames = [e["frame"] for e in events if e["pc"] == 0xC6D9]
    require(frames and frames == list(range(frames[0], close+1)), "Missing menu visit")
    require([e["frame"] for e in events if e["pc"] == 0xC5CE] == [91, frames[0]-9, *frames, close+1],
            "Changed dispatch visits")
    begin, posted, again = [once(events, n) for n in (0xCC27, 0xCC2A, 0xCC4F)]
    require([e["id"] for e in (begin, posted, again)] == [14]*3
            and [e["busy"] for e in (begin, posted, again)] == [0, 1, 1]
            and posted["frame"] == begin["frame"] == again["frame"]-1, "Changed asynchronous request")
    restored = once(events, 0xCB2B)["frame"]
    return dict(callbacks=len(events), expansions=decompress(events), firstInput=frames[0],
                inputVisits=len(frames), close=close, waitBusy=waits[0]["busy"], restore=restored,
                transitions=transitions, **transfer(events, ctrl, close))


def digest_list(rows):
    return sha256("".join(rows).encode("ascii")).hexdigest()


def check_pair(base, branch, ref, index):
    sources = [(private(base/mode), mode) for mode in MODES]
    for folder, mode in sources:
        movie = folder/"recording.bk2"
        require(audit.digest(movie) == ref["movie_sha256"] and
                audit.inspect(movie, folder/"source.sfc", folder/"emulator/Firmware/SNES_cx4.rom")
                == ("X3", ref["inputs"]), "Different movie or initial state")
        require((folder/"read.lua").read_text(encoding="utf-8") == script(folder, mode, branch),
                "Different pause observer")
        lines = (folder/"runtime.txt").read_text(encoding="utf-8").splitlines()
        expected = ["branch false 0"]
        if branch == "blocked":
            expected += ["availability 110 0 128", "restore 112 0"]
        require([s for s in lines if s.startswith(("branch ", "availability ", "restore "))] == expected,
                "Unexpected branch or availability condition")
    runs = audit.read_runs(sources, "X3", ref["inputs"], visits=SAMPLES)
    for info in runs:
        require(info["emulator"] == index["emuhawkSha256"] and info["core"] == index["waterboxFileSha256"]
                and set(info["fields"]) == {"frame", *(f"{k}:{v}" for k, v in REGIONS.items())},
                "Runtime or memory domains changed")
    audit.compare(*runs, branch)
    for name in TRACES:
        require((base/MODES[0]/name).read_bytes() == (base/MODES[1]/name).read_bytes(), f"Different {name}")
    initial, primary = base/MODES[0], runs[0]
    result = dict(pairs=SAMPLES, warnings=[r["warnings"] for r in runs],
                  files={f: audit.digest(initial/f) for f in (*TRACES, "domains.csv", "frames.csv")},
                  distinctImages=len(set(primary["pixels"])), pngListSha256=digest_list(primary["images"].values()),
                  rgbaListSha256=digest_list(primary["pixels"]), **analyze(initial, branch))
    return primary, result


def frames(data, branch):
    """Rebuild logical samples through the first observed RNG change after close."""
    report = data["branches"][branch]
    close, values = report["close"], report["transitions"]
    require(126 <= close <= 160 and values and values[0][0] == 80 and values[-1][0] <= close+69
            and all(len(r) == len(SNAPSHOT) and all(type(v) is int for v in r) for r in values)
            and all(a[0] < b[0] and a[1:] != b[1:] for a, b in zip(values, values[1:])),
            "Invalid transition sequence")
    updates = {r[0]: r[1:] for r in values}
    result = {}
    for f in range(80, close+70):
        if f in updates:
            current = updates[f]
        result[f] = dict(zip(SNAPSHOT, [f, *current], strict=True))
        r = result[f]
        require(r["raw"] == 4096*pad(branch, f) and r["pressed"] == r["pad"] & ~r["history"]
                and 0 <= r["phase"] <= 4 and r["page"] in (0, 4) and r["worker"] in (0, 1),
                f"Invalid mapped input or phase at {f}")
    return result


def validate(data):
    require(data["columns"] == SNAPSHOT and set(data["branches"]) == set(CLOSE)
            and data["romSha1"] == audit.REVISIONS["X3"] and data["movieSha256"] == reference("climb")["movie_sha256"]
            and data["pairs"] == SAMPLES*len(CLOSE) and data["core"] == audit.CORES["X3"]
            and data["cx4Sha1"] == audit.CX4, "Different X3 study")
    require(data["contrastToPulse"] == dict(blocked=dict(rows=110, states=136, pixels=118),
                                            single=dict(rows=126, states=137, pixels=129)),
            "Different first change against the early pulse")
    require([data[k] for k in ("game", "stage", "checkpoint", "objectTile", "backgroundTile")] == ["X3", 5, 0, 2, 0],
            "Different stage resources")
    for branch, report in data["branches"].items():
        samples = frames(data, branch)
        change = int(branch == "blocked")
        close = report["close"]
        press = [i for i, s in samples.items() if i >= 91 and s["pressed"]]
        require(report["pairs"] == SAMPLES and press == [close]
                and report["firstInput"] == 127-change and report["inputVisits"] == close-126+change
                and report["restore"] == close+59 and report["prefixAt"] == 125-change
                and close == (160 if branch == "pulse" else CLOSE[branch]), "Timing change")
        require(report["expansions"][3:5] == [[142-3*change, 110, 111-change, 1152-512*change],
                                              [14, 113-change, 145-change, 19456]]
                and report["waitBusy"] == int(branch != "pulse")
                and report["dma"][3:5] == [[113-change, 0x7F0000, 1152-512*change, 0x6800],
                                           [close+20, 0x7F0000, 11776, 0x1100]], "Transfer timing changed")
        require([row[0] for row in report["raster"]] == [0x7E226D, 0x7E2270, 0x7E2271, 0x7E227A, 0xCCB3]
                and [row[3] for row in report["raster"]][:4] == [0, 30, 97114, 97200], "DMA sequence changed")
        require([i for i, r in samples.items() if r["phase"] == 2] == list(range(126-change, close))
                and [i for i, r in samples.items() if r["phase"] == 4] == list(range(close, close+59))
                and samples[close+59]["brightness"] == 0 and samples[close+60]["brightness"] == 2
                and samples[close+67]["brightness"] == 15, "Menu phase or fade changed")
    return data


def verify(paths, baseline=None):
    require(set(paths) == set(CLOSE) and len({private(p) for p in paths.values()}) == len(CLOSE),
            "Use separate private directories")
    ref, index = reference("climb"), manifest()
    pairs = {name: check_pair(private(paths[name]), name, ref, index) for name in CLOSE}
    original = pairs["pulse"][0]
    if baseline is not None:
        stored = audit.read_run(private(baseline/"normal"), "normal", "X3", ref["inputs"], visits=285)
        for field in ("movie", "rom", "core", "emulator", "fields"):
            require(original[field] == stored[field], f"Different initial reference {field}")
        for field in ("states", "rows", "dimensions", "pixels"):
            require(original[field][0] == stored[field][0], f"Different initial {field}")
        require(original["images"]["0"] == stored["images"]["0"], "Different initial PNG")
    contrast = {}
    for branch in ("blocked", "single"):
        run = pairs[branch][0]
        require(run["fields"] == original["fields"], "Changed domain order")
        delta = {}
        for key in ("rows", "states", "pixels"):
            delta[key] = next((i for i, (a, b) in enumerate(zip(original[key], run[key], strict=True)) if a != b),
                              None)
        require(delta["rows"] == (110 if branch == "blocked" else 126), "Unexpected first memory change")
        contrast[branch] = delta
    return validate(dict(game="X3", stage=5, checkpoint=0, objectTile=2, backgroundTile=0,
                         core=audit.CORES["X3"], romSha1=audit.REVISIONS["X3"], cx4Sha1=audit.CX4,
                         movieSha256=ref["movie_sha256"], inputs=ref["inputs"],
                         emuhawkSha256=index["emuhawkSha256"], waterboxFileSha256=index["waterboxFileSha256"],
                         columns=SNAPSHOT, pairs=SAMPLES*len(CLOSE), contrastToPulse=contrast,
                         branches={name: pair[1] for name, pair in pairs.items()}))


def describe(data):
    lines = []
    for branch, item in data["branches"].items():
        fourth, stage = item["expansions"][3:5]
        lines.append(f"| {branch} | {CLOSE[branch]} | {fourth[0]:02X} / {fourth[3]} | {stage[1]}–{stage[2]} "
                     f"| {item['firstInput']} | {item['close']} | {item['restore']} | {item['distinctImages']} |")
    rows = "\n".join(lines)
    warnings = [w for r in data["branches"].values() for w in r["warnings"]]
    mismatch = sum(w["waterboxHashMismatch"] for w in warnings)
    x11 = sum(w["x11BadMatch"] for w in warnings)
    return f"""# X3 pause loading and return at stage 05

Frame zero is the private USA movie's initial state in BizHawk 2.11,
Lua 5.4 and BSNESv115+ with CX4. Playback stops immediately after that
sample. The following 306 steps use a controlled first pad. These are
equipment timing probes, separate from whole-scene movie parity.

Only Start is asserted, on steps 8–9, 80–82, one step listed below and
160–162. The first pair never opens the menu. Step 80 begins the fade
from brightness 15. Checkpoint 0, object tile 2, background tile 0 and
HP 22 stay constant. The stage-2 saved brightness rule is outside this
case. `$1F5B` reads zero throughout the stage-5 frame samples.

| Trial | One-step Start | Fourth ID / bytes | Stage job | First `$C6D9` | Close | Return `$CB2B` | Unique RGBA |
|---|---:|---:|---:|---:|---:|---:|---:|
{rows}

The two ordinary trials keep the recorded availability. In **blocked**
the Lua callback sets bit 7 of WRAM `$1F5D` at `$00:CBB2` on step 110 and
restores the original zero at `$00:CC03` on 112. This is the unavailable
Zero policy used by the existing stage-2 brightness probe. Only this
trial writes to WRAM. The ROM, recording and firmware remain unchanged.

## Input boundary

On page 0 the fourth expansion begins at 110 and returns through
`$00:B816` at 111. On page 4 the smaller request also ends at 110.
Both transfers go to VRAM word `$6800`. `$00:CC27` posts ID `$0E` at
113 or 112. `$F5` changes from zero to one by `$CC2A` and remains one at
`$CC4F` on the next step. The menu enters substep 2 at 117 or 116 and
starts to brighten at 118 or 117. Phase 2 starts eight steps later.
The dispatcher reaches `$C6D9` one step after that phase change.

On **pulse**, raw `$A8` sees Start at 126. Mapped `$0A0E/10/12` remain
zero. On 127 the raw button has already been released. The next edge
at 160 closes the menu. Moving the same pulse to 127 closes it there.
With **blocked**, 126 is already an eligible visit. The first changes
against **pulse** are at 110 for memory and 118 for RGBA in **blocked**,
and 126 for memory and 129 for RGBA in **single**.

## Transfer before the fade

The first 11,776 bytes at `$7F:0000` match the initial VRAM bytes
`$2200..4FFF` by step 125 on page 0, 124 on page 4. The whole expansion
is 19,456 bytes. The worker finishes at 145 or 144. The first match
thus precedes completion of the worker. The window in VRAM changes
at step 104 and returns to its initial contents at close + 20.

Relative to the mapped closing edge, `$A6` is 320 on +11 through +18.
At `$00:CCA4` on +18 the worker is still busy for **single** and
**blocked**, idle for **pulse**. It has cleared in every trial by
`$CCA7` on +19, before `$CCAD`. The mode `$80` queue entry transfers
11,776 bytes from `$7F:0000` to VRAM word `$1100` on +20. Before
`$7E:226D` at V233 H17 and at `$7E:2270` the video window still differs.
At `$7E:2271`, 97,114 reported cycles after the first callback, V42
H85 or H86, both digests match the original. `$00:CCB3` sees that
match again. The worker can reuse its buffer before the end of this
same step. A frame-end check alone misses the overlap.

`$40` reads 2 on +20 through +33. `$50` is zero at all sample boundaries.
`$CB2B` returns at +59, the fade starts at +60, brightness reaches 15
at +67 and the RNG changes again at +69. The RNG is one independent
activity marker. It cannot certify the whole gameplay update.

The [CPU study](../native-code/x3/x3-shared-00cc03.md) checks the stage
selector and resource mapping. Its synchronous worker grants do not
measure video time. The [clock comparison](../native-x3-pause-clock/README.md)
uses these live input and brightness samples separately.

## Reproduction

Run `tools/parity/linux_x3_pause_staging.py` with `--pulse DIR1`, `--blocked DIR2`
and `--single DIR3`, three distinct private folders. For new captures use
`--capture --emulator PATH --movie PATH --rom PATH --cx4 PATH` with the
input identified by [paired.json](paired.json), Mono, Xvfb and Pillow.
Supply `--baseline DIR` to check step zero against the original
[climb prefix](../native-x3-contact-mirror/movie.md). Use `--write` to
regenerate these two text files after verification. Keep every capture
folder outside Git.

Each branch compares normal speed and individually paused stepping at
100% with sound muted. The checks cover {data['pairs']} paired samples,
five memory domains, player and camera fields, dimensions, RGBA, PNG
and all three observer logs. Both modes use the same observer. Across
six runs the process logs include {mismatch} Waterbox mismatch warnings
and {x11} X11 BadMatch reports. These remain visible in the receipt.
No compared sample differed within a pair.

The receipt stores changes only for the named columns from step 80
through close + 69. Each row applies until the next change. Brightness
includes the forced blank bit. Expansion rows give ID, start, end and
byte length. DMA entries give step, bus source, length and VRAM word.
Raster rows give PC, V, H and elapsed callback cycles since `$7E:226D`.
The aggregate hashes cover private files and ordered image digests.
"""


def documents(data):
    validate(data)
    return {"paired.json": json.dumps(data, indent=2)+"\n", "README.md": describe(data)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in CLOSE:
        parser.add_argument("--"+name, type=Path, required=True)
    for name in ("baseline", "emulator", "movie", "rom", "cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--timeout", type=int, default=900)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    paths = {k: private(getattr(args, k)) for k in CLOSE}
    if args.capture:
        if not all((args.emulator, args.movie, args.rom, args.cx4)):
            parser.error("Provide --emulator, --movie, --rom and --cx4")
        require(len(set(paths.values())) == len(paths) and not any(p.exists() for p in paths.values()),
                "Choose three new private directories")
        for branch, path in paths.items():
            path.mkdir(mode=0o700, parents=True)
            for mode in MODES:
                capture(path/mode, args.emulator, private(args.movie), args.rom, args.cx4, mode, branch, args.timeout)
    data = verify(paths, args.baseline)
    for name, text in documents(data).items():
        dest = DEST/name
        if args.write:
            dest.parent.mkdir(parents=True, exist_ok=True)
            dest.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(dest.read_text(encoding="utf-8") == text, f"Different {name}")
    print(f"Compared {data['pairs']} pairs from three X3 pause branches")


if __name__ == "__main__":
    main()
