"""Observe X3 Stage Select calls and scheduler grants from a private BK2 seed.

No image, state or input data belongs in the published report. Branch on
the first game-mode dispatch after leaving the movie in read-only mode.
"""
import argparse
import csv
from hashlib import sha256
import json
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_x2_water import private
from linux_x3_contact_mirror import reference

LAST = {"some": 190, "all": 190, "later": 372}
MODES = ("normal", "paused-a")
SETUPS = {"some": (0xA5, 1), "all": (0xFF, 1), "later": (0xFF, 0)}
SITES = (0x99F9, 0x9A10, 0x9A3D, 0xC203, 0xC236, 0xC247, 0xC24F, 0xC26B, 0xC273, 0xC27B, 0xC283, 0xC286, 0xC2AE, 0xB47A, 0xC2FB, 0xC304, 0xC311, 0xC31A, 0xC32A, 0xC32E,
         0xC331, 0xC33A, 0xC20D, 0xC343, 0x03807D, 0x0380C4, 0x8162, 0x8178, 0x817F, 0x80FB, 0x810B,
         0x814B, 0x8159, 0x7E2000, 0x7E200B, 0x7E227F, 0x7E22BC, 0x7E22CA, 0x7E203E, 0x7E2042)
COLUMNS = ("frame site cycles v h a x y p d db sp mode latch sub phase action owned progress prior "
           "status main task index wait stack endOffset nextPtr").split()
WATCH = r"""
local events=assert(io.open(out.."dispatch.csv","w"))
events:write("@HEADER@\n")
local seeded=false
local function owned()
 local value=0
 for j=0,7 do value=value|(((b(0x1FBC+2*j)>>6)&1)<<j) end
 return value
end
local function set(addr,v)
 memory.write_u8(addr,v,"WRAM")
 assert(b(addr)==v)
end
local function watch(site)
 local id=event.on_bus_exec(function()
  local r=emu.getregisters()
  local f=emu.framecount()+1
  if site==0x99F9 and not seeded then
   assert(r.D==0 and b(0xD1)==4)
   put("admit",f,b(0xD1),b(0xD2),b(0x1FD3),owned(),b(0x1FAF),b(0x1FB2),r.D)
   set(0xD1,0)
   set(0xD2,0)
   set(0x1FD3,1)
   set(0x1FAF,@PROGRESS@)
   set(0x1FB2,b(0x1FB2)&0xDF)
   for j=0,7 do
    local addr=0x1FBC+2*j
    set(addr,(b(addr)&0xBF)|(((@MASK@>>j)&1)<<6))
   end
   seeded=true
  end
  if not seeded then return end
  local row={f,site,emu.totalexecutedcycles(),r.V,r.H,r.A,r.X,r.Y,r.P,r.D,r.B,r.S or r.SP or -1,
             b(0xD1),b(0xD2),b(0xD3),b(0x1E59),b(0x1E5A),owned(),b(0x1FAF),b(0x1FB2),
             b(0x09CE),b(0x30),b(0xA0),b(0x1EF8),u(0x1E88),u(0x1E8C),b(0xA5),u(0x10)}
  events:write(table.concat(row,","),"\n")
  events:flush()
 end,site,"Stage Select scheduling","System Bus")
 assert(id and #id>1)
end
for _,s in ipairs({@SITES@}) do watch(s) end
"""
PAD = r""" joypad.set({Up=false, Down=false, Left=false, Right=false, A=false, B=false,
             X=false, Y=false, L=false, R=false, Start=false, Select=false},1)
 emu.frameadvance()"""


def script(folder, mode, branch):
    require(mode in MODES and branch in SETUPS, "Unknown scheduler probe")
    mask, progress = SETUPS[branch]
    sites = SITES+(0xC3F9, 0xC3FF, 0xC403) if branch == "later" else SITES
    observer = WATCH.replace("@HEADER@", ",".join(COLUMNS)).replace("@SITES@", ",".join(map(str, sites)))
    observer = observer.replace("@PROGRESS@", str(progress)).replace("@MASK@", str(mask))
    code = audit.render(private(folder), "X3", mode)
    for old, new in (
            ("local LAST = 60", f"local LAST = {LAST[branch]}"),
            ("local function sample(i)", observer+"local function sample(i)"),
            ('assert(movie.isloaded() and (movie.mode()=="PLAY" or (i==LAST and movie.length()==i)),"Movie stopped early")',
             'assert(i==0 or not movie.isloaded(),"Expected controlled pad inputs")'),
            ("\nsample(0)\n", '\nsample(0)\nmovie.stop()\nput("branch",tostring(movie.isloaded()),emu.framecount())\n'),
            ("\n emu.frameadvance()", "\n"+PAD),
            ("\nlog:close()", "\nevents:close()\nassert(seeded)\nlog:close()")):
        require(code.count(old) == 1, "Review the original movie audit")
        code = code.replace(old, new)
    return code


def capture(folder, emulator, movie, rom, firmware, mode, branch, timeout=900):
    ref = reference("climb")
    require(mode in MODES and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and
            audit.digest(movie) == ref["movie_sha256"] and timeout > 0 and
            audit.inspect(movie, rom, firmware) == ("X3", ref["inputs"]), "Wrong input or core")
    folder = private(folder)
    require(not folder.exists(), "Choose a new private directory")
    audit.capture(folder, emulator, movie, rom, firmware, "X3", mode, timeout,
                  script_text=script(folder, mode, branch), x11_shm=False)
    return audit.playback_checks(folder, mode, "X3")


DEST = audit.ROOT/"docs/parity/native-x3-select-tasks"
ORDER = [4, 1, 5, 6, 8, 3, 2, 7]
# Frame at the call, selector, frame at the DMA writes, published end, list base.
PACKETS = "writer selector drain end pointer".split()
# Before the call, at the scheduler save, NMI entry, NMI return and task resume.
GRANTS = "call resume bit directPage descriptor savedStack restoredStack status".split()


def expected(branch):
    mask, _ = SETUPS[branch]
    start = 119 if branch == "some" else 103
    entries = [(j, value) for j, value in enumerate(ORDER) if mask & (1 << j)]
    calls = [(start+i, k) for i, (_, k) in enumerate(entries)]
    if branch == "all":
        calls.insert(0, (102, 0))
    if branch == "later":
        calls.append((288, 0))
    return calls, entries


def selected(data, pc):
    return [r for r in data if r["site"] == pc]


def single(data, pc, frame):
    rows = [r for r in selected(data, pc) if r["frame"] == frame]
    require(len(rows) == 1, f"Expected one {pc:06X} observation on {frame}")
    return rows[0]


def event_rows(path, branch):
    events = []
    allowed = set(SITES)
    if branch == "later":
        allowed.update((0xC3F9, 0xC3FF, 0xC403))
    with path.open(encoding="utf-8", newline="") as src:
        table = csv.reader(src, strict=True)
        require(next(table) == COLUMNS, "Review the scheduler fields")
        for row in table:
            require(len(row) == len(COLUMNS) and all(v.isdecimal() for v in row), "Invalid trace row")
            r = dict(zip(COLUMNS, map(int, row), strict=True))
            require(0 < r["frame"] <= LAST[branch] and r["site"] in allowed and r["v"] <= 262 and r["h"] <= 341
                    and (not events or r["frame"] >= events[-1]["frame"] and r["cycles"] > events[-1]["cycles"]),
                    "Out of order or unknown observation")
            events.append(r)
    return events


def summarize(events, branch):
    calls, entries = expected(branch)
    mask, progress = SETUPS[branch]
    writers = selected(events, 0x03807D)
    require([(r["frame"], r["a"] & 255) for r in writers] == calls, "Changed writer calls")
    require(all((r["owned"], r["progress"], r["d"], r["db"], r["p"] & 48, r["endOffset"]) ==
                (mask, progress, 0x1E58, 6, 48, 0) for r in writers), "Unexpected dispatch environment")
    packets, grants, dma = [], [], []
    start = selected(events, 0xC31A)
    require(len(start) == 1 and start[0]["frame"] == (119 if branch == "some" else 103), "Incorrect ownership scan")
    for writer in writers:
        t, selector = writer["frame"], writer["a"] & 255
        publication = single(events, 0x0380C4, t)
        length, last = (80, 75) if selector else (56, 52)
        pointer = 0x9CF9+76*(selector-1) if selector else 0x9CC4
        require((publication["x"], publication["y"], publication["nextPtr"], publication["d"],
                 publication["endOffset"]) == (length, last, pointer, 0, 0), "Cursor changed before publication")
        end = t+1
        consume = single(events, 0x7E227F, end)
        clear = single(events, 0x7E22CA, end)
        require((consume["d"], consume["endOffset"], clear["x"], clear["endOffset"]) ==
                (0, length, length, length), "Unexpected transfer boundary")
        packets.append([t, selector, end, length, pointer])
        dma.extend((end, 4+i*(16 if selector else 14), length) for i in range(5 if selector else 4))
        if not selector:
            require(single(events, 0xC311 if branch == "all" else 0xC3FF, t)["endOffset"] == 0,
                    "Missing common request")
            continue
        bit = entries[len(grants)][0]
        caller = single(events, 0xC32A, t)
        before = single(events, 0xC32E, t)
        require(caller["x"] == bit and (before["x"], before["y"], before["d"], before["sp"]) ==
                (80, 75, 0x1E58, 0x135), "Wrong scheduler call")
        sites = [(t, 0xC32E), (t, 0x8162), (t, 0x8178), (t, 0x817F), (t, 0x80FB),
                 (end, 0x7E2000), (end, 0x7E200B), (end, 0x7E227F), (end, 0x7E22CA),
                 (end, 0x7E203E), (end, 0x7E2042), (end, 0x810B), (end, 0x814B),
                 (end, 0x8159), (end, 0xC331)]
        run = [single(events, site, frame) for frame, site in sites]
        require(all(a["cycles"] < b["cycles"] for a, b in zip(run, run[1:])), "Reordered scheduler steps")
        require([r["d"] for r in run] == [0x1E58]*6+[0]*4+[0x1E58]*5, "D not restored across NMI")
        require([r["endOffset"] for r in run] == [80]*9+[0]*6, "Wrong queue clear point")
        require([r["wait"] for r in run[3:]] == [0x0102]*9+[2, 3, 3] and
                all((r["index"], r["main"], r["stack"]) == (0, 3, 0x130) for r in run[3:]),
                "Wrong descriptor or stack address")
        saved, resumed = run[3], run[-1]
        require((run[1]["sp"], saved["sp"], run[-2]["sp"], resumed["sp"]) == (307, 304, 307, 309)
                and (resumed["p"], resumed["x"], resumed["y"]) == (before["p"], 80, 75),
                "Stack, status or indexes changed")
        grants.append([t, end, bit, resumed["d"], saved["wait"], saved["stack"], resumed["sp"], resumed["p"]])
    require([(r["frame"], r["x"], r["endOffset"]) for r in selected(events, 0x7E22BC)] == dma,
            "Wrong set of inline DMA writes")
    require(len(selected(events, 0xC32E)) == len(selected(events, 0xC331)) == len(grants), "Extra waits")
    final = grants[-1][1]
    finish = single(events, 0xC33A, final)
    leave = single(events, 0xC20D, final)
    require((finish["x"], finish["a"] & 255, finish["sp"], leave["phase"], leave["action"], leave["sp"]) ==
            (7, mask, 311, 4, 0, 313), "Wrong loop completion or stack depth")
    timer = [[r["frame"], r["a"] & 255] for r in selected(events, 0xC3F9)][:6]
    require(timer == ([[284+i, 120-i] for i in range(6)] if branch == "later" else []), "Bad delay clock")
    return dict(packets=packets, grants=grants, completion=final, dmaWrites=len(dma), timer=timer,
                events=len(events))


def digest(values):
    return sha256(("\n".join(values)+"\n").encode("ascii")).hexdigest()


def replay(folder, branch):
    from linux_x3_contact_mirror import manifest
    ref, index = reference("climb"), manifest()
    sources = [(private(folder/mode), mode) for mode in MODES]
    for root, mode in sources:
        require((root/"read.lua").read_text(encoding="utf-8") == script(root, mode, branch), "Different observer")
        require(audit.inspect(root/"recording.bk2", root/"source.sfc", root/"emulator/Firmware/SNES_cx4.rom")
                == ("X3", ref["inputs"]), "Different input or core")
        status = (root/"runtime.txt").read_text(encoding="utf-8").splitlines()
        require([s for s in status if s.startswith(("branch ", "admit "))] ==
                ["branch false 0", "admit 1 4 4 64 192 0 0 0"], "Different seed or game-mode transition")
    pair = audit.read_runs(sources, "X3", ref["inputs"], visits=LAST[branch]+1)
    for data in pair:
        require(data["movie"] == ref["movie_sha256"] and data["rom"] == audit.REVISIONS["X3"]
                and data["emulator"] == index["emuhawkSha256"] and data["core"] == index["waterboxFileSha256"]
                and set(data["fields"]) == {"frame", "APURAM:65536", *(f"{k}:{v}" for k, v in audit.SIZES.items())},
                "Runtime or domains changed")
    audit.compare(*pair, branch)
    left, right = [folder/m for m in MODES]
    files = {}
    for f in ("frames.csv", "domains.csv", "dispatch.csv"):
        require((left/f).read_bytes() == (right/f).read_bytes(), "Different paired trace "+f)
        files[f] = audit.digest(left/f)
    measured = summarize(event_rows(left/"dispatch.csv", branch), branch)
    return dict(pairs=LAST[branch]+1, files=files, pngSequence=digest(pair[0]["images"].values()),
                pixelSequence=digest(pair[0]["pixels"]), warnings=[r["warnings"] for r in pair], **measured)


def collect(paths):
    require(set(paths) == set(SETUPS) and len({private(p) for p in paths.values()}) == len(SETUPS),
            "Use three separate observation directories")
    cases = {name: replay(private(paths[name]), name) for name in SETUPS}
    return dict(game="X3", romSha1=audit.REVISIONS["X3"], core=audit.CORES["X3"], cx4Sha1=audit.CX4,
                movieSha256=reference("climb")["movie_sha256"], packetFields=PACKETS, grantFields=GRANTS,
                branches=cases)


def validate(info):
    require((info["game"], info["romSha1"], info["movieSha256"], info["core"], info["cx4Sha1"]) ==
            ("X3", audit.REVISIONS["X3"], reference("climb")["movie_sha256"], audit.CORES["X3"], audit.CX4),
            "Different movie or system")
    require(info["packetFields"] == PACKETS and info["grantFields"] == GRANTS and
            set(info["branches"]) == set(SETUPS), "Wrong comparison schema")
    for name, data in info["branches"].items():
        require(set(data["files"]) == {"frames.csv", "domains.csv", "dispatch.csv"} and
                all(audit.SHA256.fullmatch(v) for v in [*data["files"].values(), data["pixelSequence"],
                                                         data["pngSequence"]]), "Invalid trace identity")
        require(data["pairs"] == LAST[name]+1 and len(data["warnings"]) == 2 and data["events"] ==
                {"some": 2374, "all": 2602, "later": 5692}[name], "Different observations")
        calls, entries = expected(name)
        target = [[t, k, t+1, 80 if k else 56, (0x9CF9+76*(k-1)) if k else 0x9CC4] for t, k in calls]
        require(data["packets"] == target and data["dmaWrites"] == sum(5 if k else 4 for t, k in calls),
                "Different transfer count or pointer")
        grants = [[t, t+1, bit, 0x1E58, 0x102, 0x130, 0x135, 0x74 if bit == 6 else 0x34]
                  for (t, k), (bit, _) in zip((p for p in calls if p[1]), entries, strict=True)]
        require(data["grants"] == grants and data["completion"] == grants[-1][1], "Different task or grant")
        require(data["timer"] == ([[284+i, 120-i] for i in range(6)] if name == "later" else []),
                "Different timer path")
    return info


def documents(info):
    validate(info)
    rows = info["branches"]
    lines = [
        "# X3 Stage Select saves its loop on the screen's direct page",
        "",
        "**The screen resumes after each weapon transfer.** The next weapon",
        "sees an empty queue. The [Stage Select listing](../native-code/x3/x3-shared-03807d.md)",
        "leaves a question about direct-page addressing at `$00:C32E`. In the",
        "three private trials below the grant uses the temporary page throughout.",
        "The [byte-list checks](../native-select-packets/README.md) separately",
        "verify the source reads and channel-zero writes on the CPU.",
        "",
        "| Ownership | Progress | Common request | Weapon requests | Phase 4 | Inline DMA writes | Matched samples |",
        "| --- | ---: | ---: | --- | ---: | ---: | ---: |",
    ]
    for name, (mask, progress) in SETUPS.items():
        d = rows[name]
        common = next((str(t) for t, k, *_ in d["packets"] if not k), "none")
        first, last = d["grants"][0][0], d["grants"][-1][0]
        lines.append(f"| `${mask:02X}` | {progress} | {common} | {first}–{last} | {d['completion']} "
                     f"| {d['dmaWrites']} | {d['pairs']} |")
    warnings = [w for d in rows.values() for w in d["warnings"]]
    lines.extend([
        "",
        "Frames start at the loaded movie state (0). The engine requests",
        "selectors 4, 5, 3 and 7 for mask `$A5`. With all bits present the order",
        "is 4, 1, 5, 6, 8, 3, 2, 7. The full-inventory branches differ only in",
        "their supplied `$1FAF`. The same four-record common request moves from",
        "102 to 288. In the delayed branch `$00:C3F9` sees 120 on 284, 116 on",
        "288 and 115 on 289. None of the individual weapon grants moves.",
        "",
        "## One wait and resume",
        "",
        "1. `$00:C32A` calls `$03:807D` with D=`$1E58`. Each weapon writes",
        "   80 bytes. At `$00:C32E` X=80 and Y=75 are byte offsets. The saved",
        "   mask and bit number remain on the stack. S is `$0135`.",
        "2. `$00:8162` saves X, Y and P. `$00:8178` reads D+`$A0` at `$1EF8`,",
        "   which holds zero here. At `$00:817F` the word at `$1E88` is `$0102`",
        "   and `$1E8C` holds S=`$0130`. The ordinary task at `$0030` remains 3.",
        "3. The next NMI enters with D=`$1E58`, changes D to zero, reaches",
        "   `$7E:227F` with cursor 80 and starts five transfers. At `$7E:22CA`",
        "   X and the published end both equal 80. By `$7E:203E` the cursor is",
        "   zero. At `$7E:2042` D is `$1E58` again.",
        "4. `$00:810B` scans that page. At `$00:814B` the high byte of the",
        "   saved word is zero. At `$00:8159` the state is 3 and S=`$0133`.",
        "   `$00:C331` resumes with X, Y, P and S as at the call. P is `$74` for",
        "   bit 6 and `$34` otherwise. `BIT $9C76,X` supplies V from the mask",
        "   byte at `$06:9C76+X`. The loop then restores its index and mask.",
        "5. After the final wait `$00:C33A` sees X=7, the original mask in A.low",
        "   and S=`$0137`. At `$00:C20D` the screen is in phase 4, action zero.",
        "",
        "## Scope and verification",
        "",
        "Each run loads the private X3 stage 05 climb movie with BSNESv115+",
        "and CX4 in BizHawk 2.11 on Linux. After sample zero the script stops",
        "the read-only movie, supplies neutral input and changes WRAM once at",
        "the first `$00:99F9`. It clears `$D1/$D2`, sets `$1FD3` to 1, supplies",
        "the indicated `$1FAF` and ownership bits, and clears `$1FB2` bit 5.",
        "These are controlled transitions. The ordinary route into this menu",
        "and full-scene XSharp parity are separate questions.",
        "",
        f"Normal and individually paused runs matched at all {sum(d['pairs'] for d in rows.values())} samples.",
        "Checks include the complete captured event logs, PNG bytes, decoded",
        "pixels, game fields and WRAM, VRAM, CGRAM, OAM and APURAM hashes.",
        "Both paths were muted at 100 percent with clock throttle and no frame",
        f"skipping. The six runs logged {sum(w['waterboxHashMismatch'] for w in warnings)} Waterbox mismatch warnings",
        f"and {sum(w['x11BadMatch'] for w in warnings)} X11 BadMatch reports. Repetition establishes consistency",
        "in this environment. It cannot certify interchange with another host.",
        "",
        "The [receipt](observed.json) includes the grants, requests and digests.",
        "Use `python tools/parity/linux_x3_select_tasks.py --help` for private",
        "capture and replay. Pair the three directories using `--verify` in the",
        "order `some all later`. Rebuild the report from those directories with",
        "`--write`. Retain all images, machine state and logs outside Git.",
        "",
    ])
    return {"README.md": "\n".join(lines), "observed.json": json.dumps(info, indent=2)+"\n"}


def main():
    import annotated_routines as asm
    parser = argparse.ArgumentParser(description=__doc__)
    options = parser.add_mutually_exclusive_group()
    options.add_argument("--capture", type=Path, metavar="FRESH_DIR")
    options.add_argument("--verify", type=Path, nargs=3, metavar=("SOME", "ALL", "LATER"))
    parser.add_argument("--branch", choices=SETUPS)
    for key in ("emulator", "movie", "rom", "firmware"):
        parser.add_argument("--"+key, type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    if args.capture:
        inputs = (args.emulator, args.movie, args.rom, args.firmware)
        if not args.branch or not all(inputs) or args.write:
            parser.error("Capture needs --branch --emulator --movie --rom --firmware and a fresh private directory")
        base = private(args.capture)
        base.mkdir(mode=0o700, exist_ok=False)
        for mode in MODES:
            print(mode, capture(base/mode, *(path.resolve() for path in inputs), mode, args.branch))
        replay(base, args.branch)
        return
    if args.verify:
        data = collect(dict(zip(SETUPS, args.verify, strict=True)))
    else:
        data = json.loads((DEST/"observed.json").read_bytes())
    asm.verify(documents(data), DEST, args.write)
    print("Verified 20 weapon waits and two common requests in three controlled pairs.")


if __name__ == "__main__":
    main()
