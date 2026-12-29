"""Read-only P04 X2 power-on control. No ROM patch, state injection or command override."""
import argparse
import csv
from hashlib import sha1, sha256
import json
from pathlib import Path
from zipfile import ZipFile

import capture_bizhawk_movie as host
import linux_movie_audit as audit
import linux_wram_reference as low
from linux_movie_audit import digest, require

MOVIE = "4284DDFA18A9059375A9D37CC7DA4D8EA7477BBA942AF43EE8B3E1F8607C196F"
INPUTS = 7600
MODES = ("normal", "paused-a")
PAGES = (0, 1, 2, 12, 60, 120, 180, 240, 300, 360, 480, 600, 750, 900, 1200,
         1800, 2400, 3000, 3600, 4800, 6000, 7200, INPUTS-1, INPUTS)
SITES = (0x8000, 0x8003, 0x80B8, 0x8105, 0x8125, 0x812B, 0x819D, 0x81D7,
         0x824C, 0x825D, 0x8264, 0x8271, 0x82CD, 0x8363, 0x8372, 0x837B, 0x8456,
         0x8815, 0x8837, 0x887D, 0x8883, 0x904E, 0x9154, 0x9170, 0x9185,
         0x918B, 0x91DB, 0x9201, 0x920A, 0x9216, 0x923A, 0x972A,
         0x7E2000, 0x7E2034, 0x7E25DB)
NAMES = ("display pc cycles v h s stacked p a x y d db passes logic post nmi slot task sub "
         "timer choice input previous edge latch").split()
OBSERVER = r"""
  assert(first==0 and client.ispaused(), "Missing power-on state")
  assert(client.getversion()=="2.11" and gameinfo.getromhash():upper()=="@SHA1@")
  assert(movie.getreadonly() and not movie.startsfromsavestate())
  assert(movie.length()==@COUNT@ and movie.getheader()["Core"]=="BSNESv115+")
  local cfg=client.getconfig()
  local step=@STEP@
  client.speedmode(100)
  client.setscreenshotosd(false)
  client.invisibleemulation(false)
  local rows=assert(io.open(ROOT.."sites.csv","w"))
  rows:write("@NAMES@\n")
  local hashes=assert(io.open(ROOT.."screens.csv","w"))
  hashes:write("display,wram,vram,cgram,oam\n")
  local shots={}
  for _,i in ipairs({@PAGES@}) do shots[i]=true end
  local ids={}
  local function b(a) return memory.read_u8(a,"WRAM") end
  local function u(a) return memory.read_u16_le(a,"WRAM") end
  local function install(pc)
   local id=event.on_bus_exec(function()
    local r=emu.getregisters()
    local s=r.S or r.SP or -1
    local ret=-1
    if pc==0x7E2000 and s>=0 and s<=0x1FFB then ret=memory.read_u24_le(s+2,"WRAM") end
    local f=emu.framecount()+1
    local values={f,pc,emu.totalexecutedcycles(),r.V,r.H,s,ret,r.P,r.A,r.X,r.Y,r.D,r.B,
      b(0x9CB),b(0x9CC),b(0x9CE),b(0x9CF),b(0xA0),b(0x38),b(0x39),b(0x3B),b(0x3C),
      u(0xA8),u(0xAA),u(0xAC),b(0x1FAD)}
    rows:write(table.concat(values,","),"\n")
    if pc==0x8372 or pc==0x8883 or pc==0x918B or pc==0x9201 then
     shots[f]=true
     shots[f+1]=true
    end
   end,pc,"X2 reset observer","System Bus")
   assert(id and #id>1)
   ids[#ids+1]=id
  end
  for _,pc in ipairs({@SITES@}) do install(pc) end
  local function check(i)
   assert(not client.GetSoundOn() and not cfg.Unthrottled and cfg.ClockThrottle and cfg.FrameSkip==0)
   assert(not client.isturbo() and not client.isseeking() and cfg.SpeedPercent==100)
   assert(movie.isloaded() and movie.getreadonly() and (i==@COUNT@ or movie.mode()=="PLAY"))
   if i==1200 then
    for _,id in ipairs(ids) do event.unregisterbyid(id) end
    ids={}
   end
   if i%30==0 then rows:flush() end
   if shots[i] then
    hashes:write(table.concat({i,memory.hash_region(0,131072,"WRAM"),memory.hash_region(0,65536,"VRAM"),
                              memory.hash_region(0,512,"CGRAM"),memory.hash_region(0,544,"OAM")},","),"\n")
    client.screenshot(ROOT.."display-"..i..".png")
    hashes:flush()
   end
  end
"""


def inspect(movie, rom, cx4):
    require(digest(movie) == MOVIE, "Use the unmodified X2 power-on movie")
    header, sync, commands = host.inspect_movie(movie)
    with ZipFile(movie) as z:
        names = set(z.namelist())
    require(len(commands) == INPUTS and sync and
            all(header.get(k, "false").lower() == "false" for k in ("StartsFromSavestate", "StartsFromSaveRam"))
            and not any(n.lower().startswith(("core.", "saveram")) or n == "Core" for n in names),
            "Expected power-on with no saved core or save RAM")
    require(sha1(rom.read_bytes()).hexdigest() == audit.REVISIONS["X2"]
            and sha1(cx4.read_bytes()).hexdigest() == audit.CX4, "Different revision or firmware")


def script(folder, mode):
    require(mode in MODES, "Use standard playback or single steps")
    observer = (OBSERVER.replace("@SHA1@", audit.REVISIONS["X2"].upper())
                .replace("@COUNT@", str(INPUTS)).replace("@NAMES@", ",".join(NAMES))
                .replace("@STEP@", "false" if mode == "normal" else "true")
                .replace("@PAGES@", ",".join(map(str, PAGES))).replace("@SITES@", ",".join(map(hex, SITES))))
    code = host.lua_script(folder, INPUTS, scene_memory=True)
    pairs = (("done.txt", "result.txt"),
             ("  client.SetSoundOn(false)", "  client.SetSoundOn(false)\n"+observer),
             ("  local function sample()", "  local function sample()\n    check(emu.framecount())"),
             ("  client.unpause()", "  if not step then client.unpause() end"),
             ("    emu.frameadvance()", "    if step then client.unpause() end\n    emu.frameadvance()\n"
              "    if step then client.pause() end\n    assert(client.ispaused()==step)"),
             ("  scene:close()", "  scene:close()\n  rows:close()\n  hashes:close()"))
    for a, b in pairs:
        require(code.count(a) == 1, "Upstream movie writer changed")
        code = code.replace(a, b)
    if mode == "normal":
        # MovieEndAction=Pause takes effect between the last input and
        # sampling its result. All preceding normal frames must be running.
        code = code.replace("assert(client.ispaused()==step)",
                            f"assert(client.ispaused()==(frame=={INPUTS}))")
    return code


def capture(folder, mode, exe, movie, rom, cx4, timeout):
    inspect(movie, rom, cx4)
    require(folder.is_absolute() and not any((p/".git").exists() for p in folder.resolve().parents),
            "Use a private folder outside Git")
    audit.capture(folder, exe, movie, rom, cx4, "X2", mode, timeout, script_text=script(folder, mode))
    print(mode, audit.playback_checks(folder, mode, "X2"))


EXTRA = (447, 448, 636, 637, 754, 755, 795, 796)
VECTOR = 0x7E2000
DEST = audit.ROOT / "docs/parity/cloud-reviews/p04-power-on"
EVENTS = ((447, 0x8363), (447, 0x8372), (448, 0x8815), (636, 0x887D), (636, 0x8883),
          (637, 0x904E), (711, 0x9154), (748, 0x9170), (748, 0x9185), (754, 0x918B),
          (795, 0x9201), (795, 0x9216))
KEYS = "display pc input previous edge task sub timer choice".split()


def callbacks(folder):
    events = []
    with (folder/"sites.csv").open(encoding="ascii", newline="") as stream:
        reader = csv.DictReader(stream)
        require(reader.fieldnames == NAMES, "Unexpected register log columns")
        for raw in reader:
            require(set(raw) == set(NAMES) and all(raw.values()), "Partial CPU event")
            r = {key: int(raw[key]) for key in NAMES}
            require(1 <= r["display"] <= 1200 and r["pc"] in SITES and 0 <= r["s"] < 0x2000
                    and 0 <= r["h"] < 342 and 0 <= r["v"] < 263, "Unexpected beam or site")
            if events:
                require(r["display"] >= events[-1]["display"] and r["cycles"] > events[-1]["cycles"],
                        "Unordered CPU events")
            if r["pc"] == VECTOR:
                require(0 <= r["stacked"] < 2**24, "Missing interrupt return")
            else:
                require(r["stacked"] == -1, "Unexpected stack value")
            events.append(r)
    require(len(events) == 5735 and events[-1]["display"] == 1200, "Different observation window")
    return events


def summarize(rows):
    groups = {p: [] for p in SITES}
    lookup = {}
    for row in rows:
        groups[row["pc"]].append(row)
        lookup.setdefault((row["display"], row["pc"]), []).append(row)

    def one(f, pc):
        found = lookup.get((f, pc), ())
        require(len(found) == 1, f"Missing or repeated visit to {pc:06X} at {f}")
        return found[0]

    require([rows[k]["pc"] for k in range(3)] == [0x8000, 0x8003, 0x80B8] and
            one(3, VECTOR)["stacked"] == 0x8100 and one(3, 0x8105)["passes"] == 0,
            "Different reset entry")
    require(len(groups[VECTOR]) == len(groups[0x7E2034]) == len(groups[0x7E25DB]), "Incomplete NMI trace")
    pending = []
    for n in groups[VECTOR]:
        i = n["display"]
        post, pad = one(i, 0x7E2034), one(i, 0x7E25DB)
        require(n["cycles"] < post["cycles"] < pad["cycles"] and n["post"] == post["post"]
                and pad["post"] == 255 and post["nmi"] == (n["nmi"]+1) % 256,
                "Unexpected NMI publication")
        if n["post"]:
            require(n["post"] == 255 and n["slot"] == 0, "Different busy owner")
            pending.append(i)
    for p, value in ((0x8105, 255), (0x812B, 255), (0x8125, 0), (0x819D, 255)):
        require(all(r["post"] == value for r in groups[p]), "Unexpected scheduler acknowledgement")
    # On this movie the first three transfers share one pass.
    transfer = []
    for start, end in zip(groups[0x837B], groups[0x8456], strict=True):
        require(start["cycles"] < end["cycles"] and start["passes"] == end["passes"] and
                start["slot"] == end["slot"] == 0, "Different transfer order")
        transfer.append([start["display"], end["display"]])
    require(one(234, 0x8105)["passes"] == 0xC2 and one(321, 0x812B)["passes"] == 0xC3 and
            one(322, VECTOR)["post"] == 0 and sum(235 <= i <= 321 for i in pending) == 87 and
            not any(235 <= r["display"] <= 321 for r in groups[0x8105]), "Different first busy interval")
    require(one(447, 0x8372)["a"] & 255 == 16 and one(447, 0x812B)["latch"] == 16 and
            one(448, 0x8815)["latch"] == 0, "Opening latch not consumed")
    require(groups[0x9154][0]["display"] == 711 and groups[0x9154][-1]["display"] == 754,
            "Different title polling range")
    cases = []
    for f, pc in EVENTS:
        event = one(f, pc)
        require(event["p"] & 0x30 == 0x30 and event["d"] == 0 and event["db"] == 6
                and event["post"] == 255 and event["slot"] == 0, "Unexpected opening task or widths")
        require(event["edge"] == event["input"] & ~event["previous"], "Different controller edges")
        cases.append([event[k] for k in KEYS])
    spans = []
    for i in pending:
        if not spans or i != spans[-1][-1]+1:
            spans.append([i, i])
        else:
            spans[-1][-1] = i
    return dict(events=len(rows), vectors=len(groups[VECTOR]), starts=len(groups[0x8105]),
                clears=len(groups[0x812B]), finalClears=len(groups[0x8125]),
                restarts=len(groups[0x819D]), posted=len(pending), windows=spans, transfers=transfer,
                columns=KEYS, observations=cases)


def images(folder):
    from PIL import Image
    with (folder/"screens.csv").open(encoding="ascii", newline="") as f:
        header, *rows = csv.reader(f)
    require(header == ["display", "wram", "vram", "cgram", "oam"] and
            [int(row[0]) for row in rows] == sorted((*PAGES, *EXTRA)), "Wrong image sample list")
    result = []
    for row in rows:
        require(len(row) == 5 and all(audit.SHA256.fullmatch(d) for d in row[1:]), "Invalid domain hash")
        name = folder/f"display-{row[0]}.png"
        with Image.open(name) as source:
            require(source.size == (256, 224) and source.format == "PNG", "Unexpected power-on image")
            result.append((row, digest(name), sha256(source.convert("RGBA").tobytes()).hexdigest()))
    return result


def check(folder, mode, expected):
    folder = folder.resolve()
    inspect(folder/"recording.bk2", folder/"source.sfc", folder/"emulator/Firmware/SNES_cx4.rom")
    require((folder/"read.lua").read_text(encoding="utf-8") == script(folder, mode),
            "Different recorder or step mode")
    warnings = audit.playback_checks(folder, mode, "X2")
    low_hash = digest(folder/"scene-memory.bin")
    if expected is not None:
        require(low_hash == expected, "Power-on memory streams differ")
    ref = dict(inputs=INPUTS, game="X2", movie_sha256=MOVIE, scene_sha256=low_hash)
    info = low.check_samples(folder, ref)
    samples = callbacks(folder)
    screens = images(folder)
    return dict(game="X2", rom=audit.REVISIONS["X2"], firmware=audit.CX4, movie=MOVIE,
                emulator=digest(folder/"emulator/EmuHawk.exe"),
                module=digest(folder/"emulator/dll"/(audit.MODULES[audit.CORES["X2"]]+".zst")),
                inputs=INPUTS, samples=info["samples"], lag=info["lagAfterInput"],
                wram=low_hash, trace=info["traceLfSha256"], images=len(screens),
                cpu=summarize(samples)), warnings, samples, screens


def paired(normal, stepped):
    left, a, events, screenshots = check(normal, "normal", None)
    right, b, others, advances = check(stepped, "paused-a", left["wram"])
    require(left == right and events == others and screenshots == advances,
            "Different reports, events, domains or images")
    return dict(schema=1, **left, warnings=[a, b])

def render(data):
    cpu = data["cpu"]
    require(data["schema"] == 1 and data["movie"] == MOVIE and data["rom"] == audit.REVISIONS["X2"]
            and data["firmware"] == audit.CX4 and data["inputs"] == INPUTS and data["samples"] == INPUTS+1
            and data["lag"] == 43 and data["images"] == len(PAGES)+len(EXTRA), "Unexpected recording")
    require(all(audit.SHA256.fullmatch(data[k]) for k in ("trace", "wram", "emulator", "module")),
            "Invalid receipt digest")
    require((cpu["events"], cpu["vectors"], cpu["starts"], cpu["clears"], cpu["finalClears"],
             cpu["restarts"], cpu["posted"]) == (5735, 1160, 976, 976, 17, 126, 184),
            "Unexpected scheduler counts")
    require(cpu["vectors"] == cpu["starts"]+cpu["posted"] and
            sum(b-a+1 for a, b in cpu["windows"]) == cpu["posted"] and cpu["windows"][0] == [235, 321]
            and cpu["transfers"][:3] == [[234, 238], [238, 257], [257, 321]]
            and len(cpu["transfers"]) == 14, "Different transfer spans")
    rows = cpu["observations"]
    require(cpu["columns"] == KEYS and [tuple(e[:2]) for e in rows] == list(EVENTS), "Wrong CPU visits")
    require([r[2:5] for r in rows] == [[0x1000, 0x1000, 0]]*2 + [[0, 0x1000, 0]]
            + [[0x1000, 0, 0x1000]]*2 + [[0x1000, 0x1000, 0], [0, 0, 0]]
            + [[0x400, 0, 0x400]]*2 + [[0x1000, 0, 0x1000]] + [[0, 0, 0]]*2,
            "Held, edge and release disagree")
    require([r[-1] for r in rows] == [0]*8 + [1]*4 and [rows[j][-2] for j in (6, 7, 8, 9)] ==
            [255, 218, 240, 234], "Different choice or timer")
    entries = []
    for frame, pc, held, previous, edge, task, sub, timer, choice in rows:
        entries.append(f"| {frame} | $00:{pc:04X} | {held:04X} | {previous:04X} | {edge:04X} "
                       f"| {task:02X} / {sub:02X} | {timer:02X} | {choice} |")
    return f"""# P04 · Mega Man X2 USA from power-on

**ENG-20261229-01.** The X2 recording *Chop Register Floor Travel With CSG*
starts from power-on without a saved core or save RAM. On Linux the first
state is available **before input 1**. Both private runs reach observation
7,600. The [receipt](p04-power-on.json) contains counts and digests for
comparison. It contains no movie or machine state.

An earlier normal-speed attempt stopped before recording the last state.
The emulator automatically paused when it reached the end of the movie.
The repeated run requires uninterrupted playback up to that point, a
pause at the last sample and read-only mode throughout. The stepped run
requires the pause after each advance. The incomplete attempt is excluded.

| Check | Result |
| --- | ---: |
| Inputs, followed individually and at normal speed | {data['inputs']:,} in each run |
| Matching low-WRAM samples of 8,192 bytes, including zero | {data['samples']:,} |
| Lag flags after input, retained in the trace | {data['lag']} |
| CPU callbacks during the first 1,200 displays | {cpu['events']:,} identical |
| Encoded PNG, decoded 256 × 224 RGBA and WRAM, VRAM, CGRAM, OAM hashes | {data['images']} matching observations |

## How to compare the Windows reader

* For state zero preserve the core's initial WRAM. At this point fields
  normally used for gameplay have not been initialized. Do not infer a
  level, a valid player or a checkpoint from their first values.
* Hash the concatenation of low WRAM in display order, beginning with
  bytes $0000–1FFF of state zero. The SHA-256 is
  `{data['wram']}`. Compare the same order without suppressing lag.
  The separate trace digest in the receipt uses the Linux LF convention.
* The register callbacks use the number of the observation **after**
  the current input. At the first vector on display 3 the stacked PC
  is $00:8100. The later $00:8105 sees a pending byte of $FF and the
  old pass counter zero. The first pass enters $00:81D7.
* The [project reader](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/XSharp/Engine/Demos/MovieSceneTrace.cs#L47-L63)
  rejects this startup kind in `MovieSceneTrace.RequireStartup`.
  The legacy state-based path needs a separate power-on start before
  consuming input one. These observations test the original core only.

## Controller handoff

The rows sample registers and bytes **before** each instruction. Columns
$A8, $AA and $AC are 16-bit current, previous and rising controller bits.
The remaining columns are bytes in hex. The observed PCs run with
M8, X8, D=0 and DBR=$06 in slot zero. For these bank-zero ROM locations
subtract $8000 for the headerless file offset.

| Display | PC | $A8 | $AA | $AC | $38 / $39 | $3B | $3C |
| ---: | --- | --- | --- | --- | --- | --- | --- |
{chr(10).join(entries)}

At 447 held Start is enough to reach the store at $00:8372. The low
accumulator byte is $10. At $00:812B that byte is in $1FAD, and it is
clear by $00:8815 on 448. Treating it as a stage number during the
opening loses its temporary role. The next opening test at $00:887D
reads the high edge byte $AD. Its successful path reaches $00:8883 on
636. Holding across 637 cannot create another edge.

The [title code](../native-code/x2/x2-shared-0084ef.md) reaches its
first poll at 711. Down on 748 writes the new row at $00:9170 and
resets the timer. Start on 754 reaches $00:918B. The subsequent indirect
jump at $00:9201 dispatches through the table at $00:9204 to $00:9216.
The [CPU controls](../../../tools/parity/test_x2_power_input.py) supply
neighboring inputs independently of these movie positions.

## Why a display need not advance a task

Across 1,160 observed vectors, 184 see $09CE already set, all in slot
zero. The interrupt counter $09CF still increments. $7E:2034 publishes
$FF before the controller reader at $7E:25DB. There are 976 calls to
$00:8105 and 976 clears at $00:812B. The end-of-scan clear at $00:8125
sees zero on all 17 visits. The other observed late path at $00:819D
sees $FF on 126 visits. The [scheduler](../native-code/x2/x2-boot-scheduler.md)
and [NMI](../native-code/x2/x2-interrupts.md) explain these distinct sites.

The [transfer wrapper](../native-code/x2/x2-service-008457.md) first
runs on display 234. The three visits to $00:837B return through
$00:8456 at 238, 257 and 321. The pass stays $C3 for all three calls.
The 87 vectors at 235–321 republish the pending byte without creating
87 additional passes. The clear on 321 precedes the next normal
admission on 322. The receipt lists every observed transfer pair and
all ten intervals of a previously set post.

## Reproduce

Run `python3 -B tools/parity/linux_x2_reset_movie.py` for the public
receipt checks. For private verification supply `--private DIR` with
`normal` and `paused-a` subdirectories. To gather both in a fresh private
location outside Git also use `--capture --emulator EXE --movie BK2
--rom SFC --cx4 FIRMWARE`. Only an inspected private pair can be used
with `--write`.

Each run uses a separate Xvfb display, muted BizHawk 2.11 with Lua,
BSNESv115+, the reviewed USA ROM, CX4 and the movie's sync settings.
The probe reads the original state without supplying controller inputs
or writing memory. The stored warning counts distinguish X11 BadMatch
and Waterbox hash messages. Paired reproducibility is native evidence.
It does not establish a managed replay or scene parity.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("private", "emulator", "movie", "rom", "cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--timeout", type=int, default=3600)
    args = parser.parse_args()
    receipt, report = (DEST.with_suffix(s) for s in (".json", ".md"))
    if args.private is None:
        require(not args.capture and not args.write, "Supply the original private pair")
        data = json.loads(receipt.read_bytes())
    else:
        root = args.private.resolve()
        require(not any((p/".git").exists() for p in (root, *root.parents)), "Use private storage")
        if args.capture:
            require(all(f is not None and f.is_file() for f in (args.emulator, args.movie, args.rom, args.cx4)),
                    "Missing private inputs")
            inspect(args.movie, args.rom, args.cx4)
            root.mkdir(mode=0o700, parents=True, exist_ok=False)
            for mode in MODES:
                capture(root/mode, mode, args.emulator, args.movie, args.rom, args.cx4, args.timeout)
        data = paired(*(root/m for m in MODES))
    for path, text in ((receipt, json.dumps(data, indent=2)+"\n"), (report, render(data))):
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        require(path.read_text(encoding="utf-8") == text, f"Stale file {path.name}")
    print("Checked the P04 power-on receipt" + (" and private pair." if args.private else "."))


if __name__ == "__main__":
    main()
