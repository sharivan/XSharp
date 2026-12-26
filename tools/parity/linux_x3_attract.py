"""Check X3 stage 00 checkpoint 1. Share the private power-on window checks across games."""
import argparse
import csv
from dataclasses import dataclass
from hashlib import sha256
import json
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import digest, require
from linux_probe_series import check_inputs, private

SITES = (0x0089EC, 0x008BE1, 0x008D1E, 0x0588B2)
BYTES = {"task": 0x30, "loader": 0x40, "map": 0x50, "light": 0x70, "level": 0xB4,
         "family": 0x38, "index": 0x39, "init": 0x3A, "phase": 0x3B, "sub": 0x3C,
         "video": 0x09CB, "logic": 0x09CC, "stage": 0x1FAE, "cp": 0x1FB5, "skip": 0x1FB6,
         "ready": 0x1CF8, "step": 0x1CF9, "item": 0x1D02, "flag": 0x1F39,
         "player": 0x09D8, "action": 0x09DA, "hp": 0x09FF, "state": 0x18400,
         "actor": 0x0D18, "id": 0x0D22, "a": 0x1818, "b": 0x1838}
WORDS = {"savedY": 0xD6, "left": 0x1E5D, "top": 0x1E60, "previous": 0x1E7C,
         "x": 0x09DD, "y": 0x09E0, "seed": 0x09D6, "buttons": 0x0A0E,
         "actorX": 0x0D1D, "actorY": 0x0D20}
MODES = ("normal", "paused")
LIMIT = 16000
POST = 6
DOMAINS = {"WRAM": 131072, "VRAM": 65536, "CGRAM": 512, "OAM": 544, "APURAM": 65536}


@dataclass(frozen=True)
class Window:
    sites: tuple
    bytes: dict
    words: dict
    limit: int
    post: int
    stop: int | None = None
    anchor: int = 0x0089EC
    dispatch: int = 0x008BE1
    reader: int = 0x0588B2
    game: str = "X3"
    arm_at: int | None = None

    @property
    def domains(self):
        # BizHawk 2.11 exposes only the two RAM domains in this list on Snes9x.
        if self.game == "X1":
            return {k: DOMAINS[k] for k in ("WRAM", "VRAM")}
        return DOMAINS

    @property
    def columns(self):
        return ["frame", "site", "visit", "reads", *self.bytes, *self.words]


ENTRY = Window(SITES, BYTES, WORDS, LIMIT, POST)
COLUMNS = ENTRY.columns
LUA = r"""
local out=[[@ROOT@/]]
local STEP=@STEP@
local function main()
 client.SetSoundOn(false)
 client.speedmode(100)
 client.invisibleemulation(false)
 client.setscreenshotosd(false)
 client.pause()
 local cfg=client.getconfig()
 assert(client.getversion()=="2.11" and _VERSION=="Lua 5.4")
 assert(gameinfo.getromhash():upper()=="@SHA@" and cfg.PreferredCores["SNES"]=="BSNESv115+")
 assert(emu.getsystemid()=="SNES" and not movie.isloaded() and emu.framecount()==0)
 local bytes={@BYTE@}
 local words={@WORD@}
 local sizes={@SIZE@}
 local domains={@DOMAINS@}
 local states=assert(io.open(out.."states.csv","w"))
 local data=assert(io.open(out.."domains.csv","w"))
 states:write("@HEADER@\n")
 data:write("frame,@LABELS@\n")
 states:flush()
 data:flush()
 local progress=assert(io.open(out.."progress.csv","w"))
 progress:write("frame,state,phase,stage,clock\n")
 local start,visit,reads,last=false,-1,0,0
 local function row(site,i)
  local r={i,site,visit,reads}
  for _,a in ipairs(bytes)do r[#r+1]=memory.read_u8(a,"WRAM")end
  for _,a in ipairs(words)do r[#r+1]=memory.read_u16_le(a,"WRAM")end
  states:write(table.concat(r,","),"\n")
 end
 local ids={}
 local function watch(address)
  local label=string.format("%06X",address)
  local id=event.on_bus_exec(function()
   if address==0x@ANCHOR@ then start=true end
   if not start then return end
   if address==0x@DISPATCH@ then visit=visit+1 end
   if address==0x@READER@ then
    reads=reads+1
@STOP@
   end
   row(label,emu.framecount()+1)
  end,address,"X3 entry "..label,"System Bus")
  assert(id)
  ids[#ids+1]=id
 end
 local armed=false
 if not STEP then client.unpause() end
 for i=1,@LIMIT@ do
  if not armed and memory.read_u8(0x39,"WRAM")==4 then
   armed=true
   for _,a in ipairs({@SITES@})do watch(a)end
  end
  while emu.framecount()<i do
   if client.ispaused() then client.unpause() end
   emu.yield()
  end
  if STEP then client.pause() end
  assert(emu.framecount()==i and not client.isturbo() and not client.isseeking() and client.ispaused()==STEP)
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled and cfg.SpeedPercent==100 and cfg.FrameSkip==0 and not cfg.AutoMinimizeSkipping)
  if i%30==0 or i>=5900 then
   progress:write(table.concat({i,memory.read_u8(0x39,"WRAM"),memory.read_u8(0x3B,"WRAM"),
    memory.read_u8(0x1FAE,"WRAM"),memory.read_u8(0x09CB,"WRAM")},","),"\n")
   progress:flush()
  end
  if start then
   row("end",i)
   local r={i}
   for k,name in ipairs(domains)do r[#r+1]=memory.hash_region(0,sizes[k],name)end
   data:write(table.concat(r,","),"\n")
   client.screenshot(out.."native-"..i..".png")
   data:flush()
   states:flush()
  end
  if i==last then break end
 end
 client.pause()
 for _,id in ipairs(ids)do event.unregisterbyid(id)end
 progress:close()
 states:close()
 data:close()
 assert(reads>0 and emu.framecount()==last,"Title reader not reached")
end
local ok,e=xpcall(main,debug.traceback)
local result=assert(io.open(out.."result.txt","w"))
result:write(ok and "OK" or tostring(e))
result:close()
client.exit()
"""


def render(folder, mode, window=ENTRY):
    folder = private(folder)
    require(mode in MODES and not any(c in str(folder) for c in ("\n", "\r", "]]", "@")), "Unsafe run path")
    require(window.game in ("X2", "X3"), "This template requires execution callbacks")
    if window.stop is not None:
        gate = "" if window.stop == window.anchor else " and reads>0"
        stop = (f"   end\n   if address==0x{window.stop:06X}{gate} and last==0 then\n"
                f"    last=emu.framecount()+1+{window.post}")
    else:
        stop = f"    if reads==1 then last=emu.framecount()+1+{window.post} end"
    values = dict(ROOT=str(folder), STEP="true" if mode == "paused" else "false",
                  SHA=audit.REVISIONS[window.game].upper(), BYTE=",".join(map(str, window.bytes.values())),
                  WORD=",".join(map(str, window.words.values())), SIZE=",".join(map(str, DOMAINS.values())),
                  DOMAINS=",".join(map(json.dumps, DOMAINS)), LABELS=",".join(DOMAINS),
                  HEADER=",".join(window.columns), SITES=",".join(map(str, window.sites)),
                  STOP=stop, LIMIT=str(window.limit), ANCHOR=f"{window.anchor:06X}",
                  DISPATCH=f"{window.dispatch:06X}", READER=f"{window.reader:06X}")
    code = LUA
    if window.game == "X2":
        code = code.replace("X3 entry ", "X2 title ").replace('0x1FAE,"WRAM"', '0x1FAD,"WRAM"')
    if window.arm_at is not None:
        require(1 <= window.arm_at <= window.limit, "Observer starts beyond the run")
        arm = "i==1" if window.arm_at == 1 else f"i>={window.arm_at}"
        code = code.replace('memory.read_u8(0x39,"WRAM")==4 then', arm+" then")
    for k, v in values.items():
        code = code.replace("@"+k+"@", v)
    return code


def capture(base, emulator, rom, cx4, timeout=660, *, window=ENTRY, script=render):
    require(sys.platform == "linux" and emulator.name == "EmuHawk.exe" and emulator.is_file() and timeout > 0,
            "Expected the Linux release of BizHawk 2.11")
    check_inputs(window.game, rom, cx4)
    base = private(base)
    base.mkdir(mode=0o700, parents=True, exist_ok=False)
    for mode in MODES:
        folder = base/mode
        # Cold start. The Lua observer controls when it pauses after each advance.
        audit.capture(folder, emulator, None, rom, cx4, window.game, "normal", timeout,
                      script_text=script(folder, mode, window), x11_shm=window == ENTRY)
        print(mode, audit.playback_checks(folder, mode, window.game), file=sys.stderr, flush=True)


DEST = audit.ROOT/"docs/parity/native-attract-inputs"
GROUPS = dict(phase="phase sub", camera="savedY left top previous", player="x y",
              banner="ready step item flag", playback="state logic buttons seed",
              action="action", hp="hp")


def match_visit(cpu, end, t):
    count = 0
    for k, cols in GROUPS.items():
        values = cpu[k]
        if not isinstance(values, tuple):
            values = (values,)
        for field, value in zip(cols.split(), values, strict=True):
            if field == "savedY" and t == 0:
                # Prior title scratch. The checkpoint first takes ownership at $8C78.
                continue
            require(value == end[field], f"CPU differs on visit {t}, {field}")
            count += 1
    return count


def read_states(path, window=ENTRY):
    columns = window.columns
    column_set = set(columns)
    labels = {f"{pc:06X}" for pc in window.sites}
    result = []
    visit, reads = -1, 0
    with path.open(encoding="ascii", newline="") as source:
        rows = csv.DictReader(source)
        require(rows.fieldnames == columns, "Wrong event fields")
        for raw in rows:
            require(set(raw) == column_set and all(raw.values()), "Missing or extra field")
            item = {k: v if k == "site" else int(v) for k, v in raw.items()}
            site = item["site"]
            require(0 < item["frame"] <= window.limit and site in labels | {"end"}, "Wrong site or frame")
            if result:
                previous = result[-1]
                require(item["frame"] == previous["frame"] + (previous["site"] == "end"),
                        "Gaps, duplicate samples or callbacks after the end of a frame")
                require(site != f"{window.anchor:06X}" or window.anchor == window.dispatch, "Extra title load")
            else:
                require(site == f"{window.anchor:06X}", "Missing title load")
            visit += site == f"{window.dispatch:06X}"
            reads += site == f"{window.reader:06X}"
            require((item["visit"], item["reads"]) == (visit, reads), "Incorrect visit counter")
            require(all(0 <= item[k] <= 255 for k in window.bytes) and
                    all(0 <= item[k] <= 65535 for k in window.words),
                    "Out of range WRAM field")
            result.append(item)
    require(result and result[-1]["site"] == "end" and reads, "Missing end of observation")
    if window.arm_at is not None:
        require(result[0]["frame"] >= window.arm_at, "Sample before the observer started")
    if window.stop == window.anchor:
        require(window.anchor == window.dispatch and result[0]["frame"] == window.arm_at and
                result[-1]["frame"] == window.arm_at+window.post, "Wrong fixed observation window")
    elif window.stop is not None:
        stops = [r for r in result if r["site"] == f"{window.stop:06X}"]
        require(len(stops) == 1 and stops[0]["reads"] == reads and
                result[-1]["frame"] == stops[0]["frame"]+window.post, "Missing exit or follow-through")
    else:
        require(reads == 1+window.post, "Missing reads")
    return result


def read_pair_member(folder, mode, window=ENTRY, *, script=render, decode=read_states):
    from PIL import Image
    folder = private(folder)
    domains = window.domains
    check_inputs(window.game, folder/"source.sfc", folder/"emulator/Firmware/SNES_cx4.rom")
    require(not (folder/"recording.bk2").exists() and
            (folder/"read.lua").read_text(encoding="utf-8") == script(folder, mode, window), "Changed capture")
    warnings = audit.playback_checks(folder, mode, window.game)
    state = decode(folder/"states.csv", window)
    frames = [r["frame"] for r in state if r["site"] == "end"]
    with (folder/"domains.csv").open(encoding="ascii", newline="") as source:
        rows = csv.reader(source)
        require(next(rows, None) == ["frame", *domains], "Wrong memory domains")
        memory = list(rows)
    require(len(memory) == len(frames), "Missing memory rows")
    visual = []
    for frame, row in zip(frames, memory, strict=True):
        require(len(row) == len(domains)+1 and row[0] == str(frame) and
                all(audit.SHA256.fullmatch(v) for v in row[1:]), f"Wrong memory row for {frame}")
        path = folder/f"native-{frame}.png"
        with Image.open(path) as im:
            require(im.format == "PNG" and im.width in (256, 512) and 200 <= im.height <= 512,
                    f"Wrong shape on frame {frame}")
            visual.append((im.size, digest(path), sha256(im.convert("RGBA").tobytes()).hexdigest()))
    emulator = folder/"emulator"
    module = audit.MODULES[audit.CORES[window.game]]
    return dict(coreFileSha256=digest(emulator/"dll"/(module+".zst")),
                emuHawkSha256=digest(emulator/"EmuHawk.exe"), warnings=warnings, frames=frames, states=state,
                memory=memory, visual=visual,
                hashes={k: digest(folder/k) for k in ("states.csv", "domains.csv", "progress.csv")})


def common_frames(first, second):
    """Compare like WRAM addresses. A column label can denote different addresses in two windows."""
    (a, left), (b, right) = first, second
    left_names = {(addr, size): k for size, material in enumerate((a.bytes, a.words), 1)
                  for k, addr in material.items()}
    pairs = [(left_names[addr, size], k) for size, material in enumerate((b.bytes, b.words), 1)
             for k, addr in material.items() if (addr, size) in left_names]
    shared = sorted(left.keys() & right.keys())
    require(pairs and shared, "No comparable samples")
    for frame in shared:
        x, y = left[frame], right[frame]
        require(x[1:] == y[1:], f"Different memory or image at {frame}")
        for u, v in pairs:
            require(x[0][u] == y[0][v], f"Different {u} at {frame}")
    return dict(first=shared[0], last=shared[-1], frames=len(shared), fields=len(pairs)*len(shared))


def changes(ends, field):
    return [[r["frame"], r[field]] for n, r in enumerate(ends) if not n or ends[n-1][field] != r[field]]


def check_path(states, image):
    from test_x3_attract_entry import entry_path
    _, header, cpu = entry_path(image)
    require(header == (0xF822, 0, 1, 1), "Changed selector-zero header")
    ends = [r for r in states if r["site"] == "end"]
    calls = [r for r in states if r["site"] == "008BE1"]
    polls = [r for r in states if r["site"] == "008D1E"]
    reads = [r for r in states if r["site"] == "0588B2"]
    require(len(calls) == len(cpu) == 183 and all(r["stage"] == 0 and r["cp"] == 1 for r in ends),
            "Wrong checkpoint or dispatch count")
    require([r["visit"] for r in polls] == list(range(12, 176)) and
            [r["visit"] for r in reads] == list(range(176, 183)), "Changed READY or input calls")
    require(all(calls[r["visit"]]["frame"] == r["frame"] for r in polls+reads),
            "A poll or input read crossed a frame boundary")
    last = {r["visit"]: r for r in ends}
    require(set(last) == set(range(-1, 183)), "Incomplete visit capture")
    require(all(last[i]["frame"]+1 == calls[i+1]["frame"] for i in range(-1, 182)),
            "Changed frame attribution")
    checked = sum(match_visit(r, last[i], i) for i, r in enumerate(cpu))
    scratch = dict(cpu=cpu[0]["camera"][0], console=last[0]["savedY"])
    require(scratch == {"cpu": 0, "console": 1279}, "Review initial title scratch")
    require((last[4]["actor"], last[4]["a"], last[4]["b"]) == (0, 0, 0)
            and tuple(last[5][k] for k in ("actor", "id", "actorX", "actorY", "a", "b")) ==
            (1, 2, 2720, 1152, 1, 1), "Unexpected admission")
    require(last[10]["x"] == 2688 and last[10]["y"] == 1024 and last[11]["item"] == 10,
            "Wrong player or READY")
    return dict(loader=states[0]["frame"], dispatch=[r["frame"] for r in calls[:3]],
                polls=[polls[0]["frame"], polls[-1]["frame"], len(polls)],
                reader=[reads[0]["frame"], reads[-1]["frame"], len(reads)],
                firstInputVisit=reads[0]["visit"], stage=header[1], checkpoint=header[2],
                visits=len(calls), comparedFields=checked, scratch=scratch,
                landmarks={str(i): last[i]["frame"] for i in (0, 1, 5, 9, 10, 11, 12, 175, 176, 182)},
                transitions={k: changes(ends, k) for k in
                             ("phase", "state", "loader", "light", "level", "ready", "top", "previous")})


def verify_window(base, window, check, *, script=render, decode=read_states):
    a, b = (read_pair_member(base/mode, mode, window, script=script, decode=decode) for mode in MODES)
    for k in ("coreFileSha256", "emuHawkSha256", "frames", "states"):
        require(a[k] == b[k], f"Different {k}")
    for i, frame in enumerate(a["frames"]):
        for k, j in enumerate(window.domains, 1):
            require(a["memory"][i][k] == b["memory"][i][k], f"Different {j} at frame {frame}")
        for k, name in enumerate(("dimensions", "PNG", "pixels")):
            require(a["visual"][i][k] == b["visual"][i][k], f"Different {name} at frame {frame}")
    require(a["hashes"] == b["hashes"], "Different pre-roll, states or memory logs")
    timeline = check(a, (base/MODES[0]/"source.sfc").read_bytes(), base/MODES[0])
    return dict(romSha1=audit.REVISIONS[window.game], cx4Sha1=None if window.game == "X1" else audit.CX4,
                core=audit.CORES[window.game],
                coreFileSha256=a["coreFileSha256"], emuHawkSha256=a["emuHawkSha256"],
                modes=list(MODES), domains=[f"{k}:{n}" for k, n in window.domains.items()],
                frames=len(a["frames"]), callbacks=len(a["states"])-len(a["frames"]), **timeline,
                hashes=a["hashes"], pngListSha256=sha256("".join(v[1] for v in a["visual"]).encode()).hexdigest(),
                rgbaListSha256=sha256("".join(v[2] for v in a["visual"]).encode()).hexdigest(),
                warnings={mode: run["warnings"] for mode, run in zip(MODES, (a, b), strict=True)})


def verify(base):
    return verify_window(base, ENTRY, lambda run, image, _: check_path(run["states"], image))


def describe(data):
    loader, calls, marks = data["loader"], data["dispatch"], data["landmarks"]
    first, last, count = data["reader"]
    return f"""# X3 · From the title loader to the first automatic input

On the project X3 revision, selector zero reaches the input reader at **frame {first}**.
This is **visit {data['firstInputVisit']}** of $00:8BE1. Frame zero is power-on.
Visit zero is the first dispatch of the loaded scene. A single visit can span
more than one video frame while the scheduler runs other work.

[Annotated setup](../native-code/x3/x3-shared-008c65.md) · [Input counts](x3.md) · [Measurements](movie.json) · [Verifier](../../../tools/parity/linux_x3_attract.py)

## Stage 00, checkpoint 1

The two isolated processes started cold on BSNESv115+ without a movie, input
injection or a loaded state. The first $00:89EC call was observed before the
header copy. An execution callback belongs to the frame it is about to finish.
The table uses completed video frame numbers. All ranges are inclusive.

| Frames | Dispatch visits | Evidence |
| ---: | ---: | --- |
| {loader}–{calls[0]-1} | Before 0 | The loader replaces stage $11 with stage 00. The prior value at $7F:8400 is $50. |
| {calls[0]}–{marks['0']} | 0 | The first call clears that byte. The prior logic clock at $09CC is $C8. |
| {calls[1]}–{marks['1']} | 1 | The scene reads seed $F822, installs camera (2560,1024) and backs up by 256. At the end its previous top is 736. |
| {calls[2]}–{marks['9']} | 2–9 | Camera top moves from 800 through 1024 by 32. The first actor and two small records appear at {marks['5']}. Equality still runs the scan. |
| {marks['10']} | 10 | The player coordinates become (2688,1024). The previous camera top catches up to 1024. |
| {marks['11']} | 11 | The slot at $1CF8 becomes active with ID $0A. |
| {data['polls'][0]}–{data['polls'][1]} | 12–175 | All {data['polls'][2]} executions of $00:8D1E precede the first reader call. The final pass clears the slot and sets $1F39. |
| {first}–{last} | 176–182 | The {count} calls at $05:88B2 keep the input word at $4000 after each update. Y holds twice at 1024 then reaches 1064. |

The full camera setup takes {marks['1']-calls[1]+1} video frames on this path.
During it, slot $40 has value 2 at frame ends 11743–11751. Slot $70 has
value 2 at 11765–11794, while $B4 reaches 15 at 11793. These are snapshots
at frame ends. They cannot exclude a shorter job completing within one frame.

## CPU comparison

The [probe](../../../tools/parity/test_x3_attract_entry.py) starts with the
title's clock $C8, old seed $28EE and scratch byte $50 from $7F:8400.
It follows the header copy and every main dispatch through visit 182. It
grants jobs immediately and runs auxiliary tasks serially. These assumptions
allow comparison by visit, without using the probe as a video clock.

At the last frame of each visit compare the phase and substate, four camera
words, player X and Y, four READY and handoff bytes, input state, logic clock,
button word, seed, player action and HP. All {data['comparedFields']:,} applicable values
agree. The one excluded field is $D6 at visit zero. It still holds $04FF
on the console and zero in the CPU fixture. Both contain 1024 after the
first camera store at $00:8C78. A separate assertion preserves this difference.
The [opening trace](intro.md) identifies the earlier byte write. Starting
there brings the [continuous CPU comparison](exit.md) to 3,294 matched fields.

The two captures contain {data['frames']} matching consecutive images from frame
{loader} through {last}. Compare the PNG files, decoded RGBA, WRAM, VRAM, CGRAM,
OAM and APURAM at every frame, and all {data['callbacks']} execution callbacks.
The startup log before {loader} is a partial state trace without images.
No XSharp scene or equivalence after visit 182 is established here.

## Reproduction

Use two private Xvfb processes with BizHawk 2.11 for Linux, Lua 5.4, the project
USA X3 image and CX4. Both use 100% speed, clock throttle, sound off and zero
frame skip. The Lua loop yields until the next emulator count and rejects
a skipped count, turbo or seek. The paused run stops before reading every
completed frame. The continuous control samples those frames without pausing.
The logs contain two X11 BadMatch warnings each and no Waterbox hash warning.

Run from the repository root. Choose a new directory outside Git for capture.

```sh
p=tools/parity/linux_x3_attract.py
python -B "$p" --capture --output "$PRIVATE" --emulator "$EMU" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"
python -B "$p" --output "$PRIVATE"
```

Add `--write` to regenerate the public aggregate and this guide.
Set `XSHARP_TEST_X3_TITLE_PAIR` to the private directory for the optional regression.
The input files, captures and logs remain private.
"""


def reproduction(data, script, variable, game="X3"):
    bad = [x["x11BadMatch"] for x in data["warnings"].values()]
    water = [x["waterboxHashMismatch"] for x in data["warnings"].values()]
    return f"""## Repeat with the project {game} revision

Two private BizHawk 2.11 Linux processes started the cartridge on
BSNESv115+ with CX4, Lua 5.4, muted audio, a 100% throttled clock and
zero frame skip. Neither injected any controller input. Each used its
own Xvfb display with MIT-SHM disabled. A continuous run and a second
run paused before each sample agreed on all {data['frames']:,} images
(PNG and decoded RGBA), {data['callbacks']:,} bus callbacks and one hash
per frame for WRAM, VRAM, CGRAM, OAM and APURAM. The normal and paused
logs contain {bad[0]} and {bad[1]} X11 BadMatch warnings, respectively.
Waterbox hash warnings total {sum(water)}. This checks repeatability on
one core. No full XSharp scene was compared.

Run from the repository root with Python and Pillow. Use a new private
directory outside Git. Replace `--capture` with `--write` on an existing
capture to regenerate the public report. For the optional regression,
set `{variable}` to this directory.

```sh
p=tools/parity/linux_{game.lower()}_attract{("_"+script) if script else ""}.py
python -B "$p" --capture --output "$PRIVATE" --emulator "$EMU" --rom "$XSHARP_TEST_ROM_{game}" --cx4 "$CX4"
python -B "$p" --output "$PRIVATE"
```

Keep all ROMs, firmware, states, inputs, images and raw logs private."""


def run_cli(description, name, timeout, window, check, description_for, *, script=render):
    cli = argparse.ArgumentParser(description=description)
    cli.add_argument("--output", type=Path, required=True, help="Private directory outside Git")
    cli.add_argument("--capture", action="store_true")
    cli.add_argument("--write", action="store_true", help="Regenerate the aggregate and guide")
    cli.add_argument("--timeout", type=int, default=timeout)
    for param in ("emulator", "rom", "cx4"):
        cli.add_argument("--"+param, type=Path)
    args = cli.parse_args()
    if args.capture:
        if not (args.emulator and args.rom and (window.game == "X1" or args.cx4)):
            cli.error("Provide --emulator and --rom. X2 and X3 also require --cx4")
        capture(args.output, args.emulator, args.rom, args.cx4, args.timeout, window=window, script=script)
    data = check(private(args.output))
    for ext, text in ((".md", description_for(data)), (".json", json.dumps(data, indent=2)+"\n")):
        path = DEST/(name+ext)
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        else:
            require(path.read_text(encoding="utf-8") == text, f"Changed {name}{ext}")
    print(f"Verified {data['frames']} images and {data['callbacks']} callbacks")


def main():
    run_cli(__doc__, "movie", 660, ENTRY, verify, describe)


if __name__ == "__main__":
    main()
