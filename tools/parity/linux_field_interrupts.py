"""Observe the P01/P02/P04 scheduler, CPU beam and interrupted return PC on Linux BizHawk 2.11."""
import argparse
import csv
from hashlib import sha256
import json
from pathlib import Path

import linux_movie_audit as audit
from linux_movie_audit import digest, require

MOVIES = {
    "P01": ("X2", "Moth Stage (begin with neons).bk2", ((471, 496),)),
    "P02": ("X3", "Frost Shield.bk2", ((719, 736), (784, 791), (824, 830), (2907, 2914), (4008, 4015))),
    "CB": ("X3", "Catfish Stage (begin).bk2", ((531, 541), (828, 836), (869, 897))),
    "CC": ("X3", "Catfish Stage (climbing to body armor).bk2", ((151, 163), (189, 193), (228, 251))),
    "CF": ("X3", "Frost Shield.bk2", ((718, 835), (2899, 2922), (3979, 3989), (4007, 4016), (4330, 4362))),
}
MODES = ("normal", "paused-a")
SITES = {
    "P01": (0x8105, 0x810A, 0x811F, 0x812B, 0x8125, 0x817C, 0x817E, 0x8186,
            0x98D6, 0x98FB, 0xCE75, 0xCEA4, 0xCEA8, 0xCF49, 0xCF4E,
            0xDC50, 0xDCD6, 0xDCD9, 0xDD15, 0xDD18, 0xDD1A, 0x9F3E, 0xD25A,
            0xD36D, 0x7E2680, 0xD2AA, 0x7E2000, 0x7E2027, 0x7E2034, 0x7E2042,
            0x08C52E, 0x089602, 0x08BE18, 0x08BE1C, 0x08BE30, 0x08BE46, 0x08BE58, 0x08BE73),
    "P02": (0x9987, 0x9C54, 0xDD59, 0x038DAE, 0x038DEC, 0x7E26C8, 0x7E26D8,
            0x7E26E5, 0x7E26F4, 0x038DF0, 0x817F, 0x812E, 0x7E2000),
}
SITES["CB"] = SITES["CC"] = SITES["CF"] = SITES["P02"] + (0x038FA7, 0x038FDF, 0x8131, 0x7E2042)
COLUMNS = ("frame pc cycles v h a x y p d db sp stacked status passes logic cd post nmi meters "
           "task wait current a1 a2 a3 a4 a5 a6 held old edge zero six ptr next row life link "
           "rng playerX playerY cameraX cameraY lengths descriptors").split()

WATCH = r"""
local records=assert(io.open(out.."beam.csv","w"))
records:write("@COLUMNS@\n")
local function wanted(i)
 return @WINDOW@
end
local function lengths()
 local endp=u(0xA6)
 if endp>0x0F00 then return "overflow" end
 local seq={}
 local k=0
 while k<endp do
  local size=b(0xF003+k)
  if size==0 then return "zero" end
  seq[#seq+1]=size
  k=k+size+4
 end
 if k~=endp then return "overrun" end
 return k>0 and table.concat(seq,"/") or "-"
end
local ids={}
local function watch(site)
 local id=event.on_bus_exec(function()
  local i=emu.framecount()+1
  if not wanted(i) then return end
  local r=emu.getregisters()
  local sp=r.S or r.SP or -1
  local stacked,status=-1,-1
  if site==0x7E2000 and 0<=sp and sp<=0x1FFB then
   stacked=t(sp+2)
   status=b(sp+1)
  end
  local lens,desc="-","-"
  if site==0x7E2000 or site==0xCF49 or site==0xDD59 then
   lens=lengths()
   if b(0xA4)>0 then desc=memory.hash_region(0x500,b(0xA4),"WRAM") end
  end
  local row={i,site,emu.totalexecutedcycles(),r.V,r.H,r.A,r.X,r.Y,r.P,r.D,r.B,sp,
   stacked,status,b(0x9CB),b(0x9CC),b(0x9CD),b(0x9CE),b(0x9CF),u(0x1F22),
   b(0x30),b(0x31),b(0xA0),b(0xA1),b(0xA2),b(0xA3),b(0xA4),b(0xA5),u(0xA6),
   u(0xA8),u(0xAA),u(0xAC),u(0),u(6),u(0x10),u(0x12),u(0x14),
   u(0x1518),u(0x1524),u(0x9D6),t(0x9DC),t(0x9DF),u(0x1E5D),u(0x1E60),lens,desc}
  records:write(table.concat(row,","),"\n")
 end,site,"SNES task observer","System Bus")
 assert(id and #id>1)
 ids[#ids+1]=id
end
local function watches(i)
 if wanted(i) and not wanted(i+1) then
  for _,id in ipairs(ids) do event.unregisterbyid(id) end
  ids={}
 elseif not wanted(i) and wanted(i+1) then
  for _,site in ipairs({@SITES@}) do watch(site) end
 end
end
"""


def script(folder, case, mode):
    game, _, windows = MOVIES[case]
    end = windows[-1][-1]
    inside = " or ".join(f"({lo}<=i and i<={hi})" for lo, hi in windows)
    events = (WATCH.replace("@COLUMNS@", ",".join(COLUMNS))
              .replace("@SITES@", ",".join(hex(pc) for pc in SITES[case])).replace("@WINDOW@", inside))
    text = audit.render(folder, game, mode)
    changes = [
        ("local LAST = 60", f"local LAST = {end}"),
        ("local function sample(i)", events+"local function sample(i)"),
        (" file:write(i)\n", " watches(i)\n file:write(i)\n"),
        (" for _,name in ipairs(dom) do file:write", " if wanted(i) then\n for _,name in ipairs(dom) do file:write"),
        (' file:write("\\n")\n local p=', ' end\n file:write(",",memory.hash_region(0,8192,"WRAM"),"\\n")\n local p='),
        (' client.screenshot(out.."native-"..i..".png")',
         ' if wanted(i) then client.screenshot(out.."native-"..i..".png") end\n records:flush()'),
        ("\nlog:close()", "\nrecords:close()\nlog:close()"),
    ]
    for old, new in changes:
        require(text.count(old) == 1, "Review the shared BizHawk script before recording")
        text = text.replace(old, new)
    return text


def reference(case):
    game, name, _ = MOVIES[case]
    path = audit.ROOT/"docs/parity/x23-movies/movies.json"
    entry, = [m for m in json.loads(path.read_bytes()) if m["movie"] == name and m["game"].upper() == game]
    return entry


def collect(folder, case, mode, emulator, movie, rom, cx4, timeout):
    game, _, _ = MOVIES[case]
    row = reference(case)
    require(digest(movie).upper() == row["movie_sha256"].upper()
            and audit.inspect(movie, rom, cx4) == (game, row["inputs"]), "Different movie, core or ROM")
    require(folder.is_absolute() and not any((p/".git").exists() for p in folder.resolve().parents),
            "Keep private evidence outside Git")
    audit.capture(folder, emulator, movie, rom, cx4, game, mode, timeout, script_text=script(folder, case, mode))
    print(case, mode, audit.playback_checks(folder, mode, game))


def selected(case):
    return [i for lo, hi in MOVIES[case][2] for i in range(lo, hi+1)]


def events(path, case):
    result = []
    start = previous = -1
    wanted = set(selected(case))
    with path.open(encoding="ascii", newline="") as stream:
        reader = csv.DictReader(stream)
        require(reader.fieldnames == COLUMNS, "Unexpected beam columns")
        for row in reader:
            require(set(row) == set(COLUMNS) and all(row.values()), "Partial beam row")
            event = {k: int(v) if k not in ("lengths", "descriptors") else v for k, v in row.items()}
            i, pc = event["frame"], event["pc"]
            require(i in wanted and start <= i and event["cycles"] > previous, "Non-monotone beam trace")
            start, previous = i, event["cycles"]
            require(pc in SITES[case] and 0 <= event["v"] < 263 and 0 <= event["h"] < 342
                    and 0 <= event["sp"] < 0x2000, "Unexpected site, beam, or stack")
            if pc == 0x7E2000:
                require(0 <= event["stacked"] < 1 << 24 and 0 <= event["status"] < 256,
                        "Missing native interrupt frame")
            else:
                require(event["stacked"] == event["status"] == -1, "Spurious interrupt frame")
            if event["lengths"] != "-":
                parts = event["lengths"].split("/")
                require(all(x.isdigit() and 0 < int(x) <= 255 for x in parts)
                        and sum(int(x)+4 for x in parts) == event["a6"], "Invalid tile cursor")
            require(event["descriptors"] == "-" or audit.SHA256.fullmatch(event["descriptors"]),
                    "Invalid descriptor digest")
            result.append(event)
    require({r["frame"] for r in result} == wanted, "Missing observations")
    return result


def validate(folder, case, mode, memory, *, checkpoints=None):
    """Keep all screenshots, WRAM, state and individual callback logs private."""
    from PIL import Image
    game = MOVIES[case][0]
    ref = reference(case)
    warnings = audit.playback_checks(folder, mode, game)
    visits = selected(case)[-1]+1
    proof = (folder/"runtime.txt").read_text(encoding="utf-8").splitlines()
    core = audit.CORES[game]
    expected = ("version 2.11 Lua 5.4", f"image SNES {audit.REVISIONS[game].upper()}",
                f"movie true true {ref['inputs']} PLAY true", f"core {core} {core}",
                f"verified {visits} {'normal' if mode == 'normal' else 'paused'} false 100 true 0")
    require(all(line in proof for line in expected), "Missing playback receipt")
    movie, rom, cx4 = folder/"recording.bk2", folder/"source.sfc", folder/"emulator/Firmware/SNES_cx4.rom"
    require(digest(movie).upper() == ref["movie_sha256"].upper()
            and audit.inspect(movie, rom, cx4) == (game, ref["inputs"]), "Private inputs do not match")
    require(len(memory) == (ref["inputs"]+1)*8192 and
            sha256(memory).hexdigest().upper() == ref["scene_sha256"].upper(), "Wrong independent trace")
    labels, states = audit.read_trace(folder/"frames.csv", mode, visits)
    require(labels == audit.FIELDS, "State header differs")
    wanted = set(selected(case) if checkpoints is None else checkpoints)
    require(bool(wanted) and all(0 <= i < visits for i in wanted), "Invalid screen selection")
    with (folder/"domains.csv").open(encoding="ascii", newline="") as stream:
        rows = list(csv.reader(stream))
    require(len(rows) == visits+1, "Truncated memory trace")
    header = rows.pop(0)
    require(header[0] == "frame" and len(set(header)) == len(header)
            and all(f"{k}:{n}" in header for k, n in audit.SIZES.items()), "Missing memory domains")
    screens = []
    for i, row in enumerate(rows):
        require(len(row) == (len(header)+1 if i in wanted else 2) and row[0] == str(i)
                and all(audit.SHA256.fullmatch(key) for key in row[1:]), f"Bad memory row at {i}")
        low = memory[i*8192:(i+1)*8192]
        require(sha256(low).hexdigest().upper() == row[-1].upper(), f"Low WRAM mismatch at {i}")
        if i in wanted:
            image = folder/f"native-{i}.png"
            with Image.open(image) as source:
                require(source.format == "PNG" and source.size in ((256, 224), (256, 239),
                        (512, 448), (512, 478)), f"Unexpected image at {i}")
                pixels = source.convert("RGBA")
                screens.append((pixels.size, sha256(pixels.tobytes()).hexdigest(), digest(image)))
    return dict(warnings=warnings, header=header, domains=rows, states=states, screens=screens,
                events=events(folder/"beam.csv", case),
                emulator=digest(folder/"emulator/EmuHawk.exe"),
                module=digest(folder/"emulator/dll"/(audit.MODULES[core]+".zst")))


def paired(case, normal, stepped, previous, *, checkpoints=None):
    memory = previous.read_bytes()
    a, b = [validate(path, case, mode, memory, checkpoints=checkpoints)
            for path, mode in zip((normal, stepped), MODES)]
    for k in ("header", "domains", "states", "screens", "events", "emulator", "module"):
        require(a[k] == b[k], f"Normal and individually advanced runs disagree on {k}")
    return a["events"], dict(samples=len(a["states"]), images=len(a["screens"]), callbacks=len(a["events"]),
                             domains=[h.split(":")[0] for h in a["header"][1:]],
                             warnings=[a["warnings"], b["warnings"]], emulator=a["emulator"], module=a["module"])


def at(rows, frame, pc):
    return [e for e in rows if e["frame"] == frame and e["pc"] == pc]


def single(rows, frame, pc):
    matches = at(rows, frame, pc)
    require(len(matches) == 1, f"Expected one visit to {pc:06X} in {frame}")
    return matches[0]


def elapsed(first, last):
    """Compare two callbacks, including any stalls and interrupts between them."""
    value = last["cycles"] - first["cycles"]
    require(value > 0, "Out of order CPU events")
    return value


def measure_x2(rows):
    result = []
    for frame in (479, 483, 490):
        def one(pc):
            return single(rows, frame, pc)

        before = one(0x7E2000)
        after = single(rows, frame+1, 0x7E2000)
        primary, finish, camera = one(0xCE75), one(0xCF49), one(0xDC50)
        direction = elapsed(one(0x08C52E), one(0x089602))
        charge = elapsed(one(0x08BE18), one(0x08BE73))
        entry = one(0x08BE18)
        require((entry["d"], entry["db"], entry["p"] & 0x38) == (0x9D8, 6, 0x30),
                "Different player or processor mode")
        require(primary["post"] == 255 and primary["held"] == 0xC100 and primary["edge"] == 0,
                "Different controller sample or admission")
        require(before["post"] == 0 and before["stacked"] == 0x8103, "Different wait loop")
        require(primary["passes"] == after["passes"] == before["passes"]+1
                and after["logic"] == before["logic"]+1, "Unexpected scheduler or logic counter")
        require(primary["cycles"] < entry["cycles"] < finish["cycles"] < camera["cycles"] < after["cycles"],
                "Wrong player or camera order")
        unserved = bool(after["post"])
        require(not unserved or (after["a4"], after["a6"], after["descriptors"], after["lengths"]) ==
                (finish["a4"], finish["a6"], finish["descriptors"], finish["lengths"]),
                "Requests changed before the busy interrupt")
        resumed = at(rows, frame+1, 0x8105)
        require(len(resumed) == int(not unserved), "Post and scan disagree")
        if unserved:
            rti = single(rows, frame+1, 0x7E2042)
            continuation = at(rows, frame+1, after["stacked"])[0]
            require(elapsed(rti, continuation) == 52 and after["sp"]+4 == continuation["sp"]
                    and continuation["p"] == after["status"], "Unmatched RTI return frame")
            cleared = single(rows, frame+1, 0x812B)
            require(cleared["post"] == 255 and cleared["cycles"] > continuation["cycles"]
                    and not at(rows, frame+1, 0xCE75), "Unexpected pass after a blocked interrupt")
            require(single(rows, frame+2, 0x7E2000)["post"] == 0 and len(at(rows, frame+2, 0x8105)) == 1,
                    "No fresh admission after the clear")
        if frame == 483:
            reads = at(rows, frame, 0xDCD6)
            require(len(reads) == 9 and len(at(rows, frame, 0xDCD9)) == 8
                    and len(at(rows, frame+1, 0xDCD6)) == 1 and len(at(rows, frame+1, 0xDCD9)) == 2,
                    "Wrong camera continuation")
            require((after["zero"], after["six"], after["row"], after["life"], after["link"]) ==
                    (0x321, 2, 0xFA20, 0x201, 0xFA34), "Check column ordinal, item owner and row")
            require(before["lengths"] == "64/64/64/64" and before["a4"] == 16 and before["a6"] == 272,
                    "Wrong incoming transfer lengths")
            copy = one(0x08BE30)
            require((copy["x"], copy["y"]) == (16, 0x138), "Different charge palette request")
        require((after["stacked"], after["post"]) ==
                {479: (0x8103, 0), 483: (0xDD18, 255), 490: (0x817E, 255)}[frame], "Changed return address")
        result.append(dict(frame=frame, saved=after["stacked"], sp=after["sp"], p=after["status"],
                           posted=after["post"], line=after["v"], h=after["h"], clock=after["cycles"],
                           main=elapsed(primary, finish), player=elapsed(one(0xCEA4), one(0xCEA8)),
                           camera=elapsed(finish, camera), direction=direction, charge=charge,
                           copy=len(at(rows, frame, 0x08BE30)), cursor=finish["a4"], tile=finish["a6"],
                           life=finish["life"], link=finish["link"]))
    return result


def x2_summary(events, proof, memory, image):
    import native_x2_post as cpu
    measures = measure_x2(events)
    paths = cpu.decomposition(image)
    # The prior displayed low WRAM, independently verified against the two
    # Linux runs, supplies the incoming direction state and charge phase.
    prior = []
    for m in measures:
        p = (m["frame"]-1)*8192+0x9D8
        prior.append([memory[p+k] for k in (0x7F, 0x80, 0x5A, 0x5B, 0x82)])
    require(prior == [[2, 4, 1, 1, 4], [0, 0, 1, 1, 4], [2, 15, 0, 0, 6]],
            "Different incoming player state")
    baseline, middle = paths["baseline"], paths["observed"]
    require([m["direction"] for m in measures] == [baseline["direction"], middle["direction"]+40,
                                                   baseline["direction"]+40], "Different direction cost")
    require([m["charge"] for m in measures] == [middle["palette"]+200, middle["palette"]+160,
                                                baseline["palette"]], "Different palette cost")
    # Count refreshes independently for the CE75..CF49 and CEA4..CEA8
    # intervals. No endpoint is inside the refresh at H~134 dots.
    for m in measures:
        for start, stop, key in ((0xCE75, 0xCF49, "main"), (0xCEA4, 0xCEA8, "player")):
            a, b = (single(events, m["frame"], pc) for pc in (start, stop))
            require(all(e["h"] < 131 or e["h"] > 145 for e in (a, b)), "Ambiguous refresh")
            count = (b["v"]-a["v"]) % 262 + int(b["h"] > 145) - int(a["h"] > 145)
            m[key+"Refreshes"] = count
            m[key+"Net"] = m[key]-40*count
    require(measures[1]["mainNet"] == 298236 + paths["total"]
            and measures[1]["playerNet"] == 21204 + paths["total"], "The approach still has a timing residual")
    return dict(schema=1, case="P01", rom=audit.REVISIONS["X2"], movie=reference("P01")["movie_sha256"],
                scene=reference("P01")["scene_sha256"], evidence=proof, prior=prior, intervals=measures, cpu=paths)


def render_x2(data):
    proof = data["evidence"]
    cpu = data["cpu"]
    a, b, c = data["intervals"]
    base, actual = cpu["baseline"], cpu["observed"]
    delta = cpu["total"]
    require(data["rom"] == audit.REVISIONS["X2"] and data["movie"] == reference("P01")["movie_sha256"]
            and data["scene"] == reference("P01")["scene_sha256"], "Different P01 revision")
    require([m["frame"] for m in (a, b, c)] == [479, 483, 490] and
            [m["saved"] for m in (a, b, c)] == [0x8103, 0xDD18, 0x817E], "Different interrupt order")
    require((proof["samples"], proof["images"]) == (497, 26) and len(proof["warnings"]) == 2,
            "Expected both P01 runs")
    require(delta == sum(cpu[k] for k in ("directionDelta", "paletteDelta")) == b["mainNet"]-298236
            == b["playerNet"]-21204, "P01 clock totals disagree")
    interrupts = []
    overview = []
    for r in (a, b, c):
        for key in ("main", "player"):
            require(r[key+"Net"] == r[key] - 40*r[key+"Refreshes"], "Bad refresh accounting")
        interrupts.append(f'| {r["frame"]} → {r["frame"]+1} | {r["clock"]:,} | {r["line"]} / {r["h"]} | '
                          f'`${r["sp"]:04X}` | `${r["p"]:02X}` | `${r["posted"]:02X}` | `$00:{r["saved"]:04X}` |')
        overview.append(f'| {r["frame"]} | {r["main"]:,} | {r["mainRefreshes"]} | {r["mainNet"]:,} | '
                        f'{r["player"]:,} | {r["playerRefreshes"]} | {r["playerNet"]:,} | '
                        f'{r["direction"]:,} | {r["charge"]:,} |')
    warnings = ", ".join(f'{r["waterboxHashMismatch"]} / {r["x11BadMatch"]}' for r in proof["warnings"])
    return f"""# P01 · X2 Moth Stage, the two missing updates

**At 483 the player used {delta:,} more intrinsic clocks than the entry-palette control.**
The display ending at 484 interrupted the ninth camera lookup. The next hold,
ending at 491, interrupted the task yield. The processor saved different
return addresses in the two cases. Both interrupts found the prior post
still pending. Neither display called the player again.

This updates the [Windows phase controls](https://github.com/sharivan/XSharp/blob/999a448e642383ac27becbd99b747a622864db12/docs/parity/x2-moth-interrupt-boundary.md)
at `999a448e`. See the [receipt](p01-moth-interrupt.json) for the two
independent runs on X2 USA `{data["rom"]}` and the input and WRAM hashes.

## Interrupt frames

Frame zero is the embedded movie state. A callback belongs to the display
it is about to finish. The clock and V/H columns come from the first
`$7E:2000` callback in the **second** display of each pair. H is the core's
horizontal counter in dots. S is the stack pointer after native interrupt
entry and before the first software push. Read P at S+1 and the 24-bit return
PC at S+2..4. The restored status and PC were checked again on the two
interrupted paths, 52 master clocks after `$7E:2042`.

| Displays | Total master clocks | V / H | S | Saved P | $09CE | Saved PC |
| --- | ---: | ---: | --- | --- | --- | --- |
{chr(10).join(interrupts)}

The [NMI](../native-code/x2/x2-interrupts.md) acknowledges the interrupt
and posts again. On 484 and 491 the running task returns to the interrupted
instruction. The [scheduler](../native-code/x2/x2-boot-scheduler.md)
clears `$09CE` at `$00:812B`. There is no `$8105` admission on either
display. At 485 and 492 the next interrupt finds zero and admits a pass.
On 480 a new pass starts directly.

At 483 the main task reached `$DCD6` nine times and returned to `$DCD9`
eight times. At NMI entry `$00=0321`, `$06=0002` and `$14=FA20`. After
the return to `$DD18` there is one more call and two returns. Column
`$19` precedes the extra life in `$1A`. The live slot at `$1518` already
has status 1, phase 2 and link `$FA34`. The pending life cannot explain the
earlier cost. At 490 the same slot remains occupied.

## Player cost under Right + Y + B

All three calls see held `$C100` and no new edge. Counts below are elapsed
master clocks between execution callbacks. The main interval runs from
`$00:CE75` to `$00:CF49`. The player interval runs from `$00:CEA4` to
`$00:CEA8`. The two net columns subtract 40 per WRAM refresh, using the
measured V/H endpoints. The last two columns retain the stalls.

| Display | Main | Refreshes | Net | Player | Refreshes | Net | C52E → 9602 | BE18 → BE73 |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(overview)}

The earlier controlled approach at display 483 cost 298,236 for the main
interval and 21,204 for X. Both residuals equal {delta:,}. Two isolated
changes on the pinned CPU account for that amount, with D=`$09D8`,
DB=`$06`, M8/X8 and decimal mode clear.

1. **Direction state adds {cpu["directionDelta"]:,}.** Before 483, X has
   `+$7F=00` and `+$80=00`. `$08:C52E` sees Right and positive facing,
   selects state 2 and reloads 20. With state 2 and nine ticks it would
   decrement to eight. The two calls through RTS cost {actual["direction"]}
   and {base["direction"]} respectively. One refresh accounts for the
   remaining 40 in the measured call.
2. **The [charge palette](../native-code/x2/x2-shared-08be18.md) adds
   {cpu["paletteDelta"]:,}.** The incoming `+$5A/5B` pair is `01/01` and
   `+$82=04`. Countdown expiry calls `$01:8000` with X=`$0010`,
   Y=`$0138`. The selector advances to 6 and the delay reloads to two.
   From `$08:BE18` up to the RTS, this takes {actual["palette"]:,} versus
   {base["palette"]} with the request off. Four refreshes make the live
   interval {b["charge"]:,}. At 479 the same request crosses five refreshes.
   At 490 the request is off.

The transfer list entering 483 had 16 bytes of descriptors and four 64-byte
runs with a total cursor of 272. At `$CF49` the next list had **32** bytes
of descriptors and eight runs of 48, 48, 24, 24, 56, 56, 16 and 16 bytes.
Their cursor was 320. These pending lengths and descriptor digest survived
to the 484 interrupt. Distinguish the work charged on this visit from the
queue to be consumed later.

## Reproduction and limits

Run `python -B tools/parity/linux_field_interrupts.py --case P01` to check
the generated document against the receipt. For an independent pair pass
`--private DIR --capture --emulator EXE --movie BK2 --rom SFC --cx4 ROM --wram FILE`.
Use the private low-WRAM recording from `linux_wram_reference.py`.
Omit `--capture` to recheck those two runs. Use `--write` with the pair
to regenerate the receipt and this page. Use
`python -B tools/parity/test_linux_field_interrupts.py` for the CPU controls.

Normal speed and individually advanced playback agreed on {proof["samples"]}
low-WRAM samples against the independent trace, {proof["images"]} images
and corresponding domain hashes at 471–496, and all {proof["callbacks"]:,}
callback rows. Each process ran muted on a private Xvfb display with
BizHawk 2.11 and BSNESv115+. Waterbox mismatch / X11 BadMatch warning
counts in run order were {warnings}. These warnings remain in the receipt.

## The other 34 clocks at display 483

The [phase test](../../../tools/parity/test_x2_moth_hold_phase.py)
compares the palette control in XSharp `999a448e` with neons. The
control enters `$00:80F8` in an even field. The recording reaches
the same poll in an odd field. From V224 after refresh, vary the
start through all 27 even positions of one 54-clock pair.
`X2NormalPlayerAdmission.Run` first spends 82 clocks restoring the
stack. It uses the default actions, a held direction and two buttons,
the two general requests of 512 and 384 bytes, and four 64-byte runs.
Both routes take 3,524 usable clocks from the posted load to `$CE75`.

Only two even-field positions reproduce the earlier `$CF49` at
V210 H714. They reach the vector at H114 and H120, both with the
return at `$8100`. The reference does not distinguish those two
entries. The native callback resolves its own entry at H122, with
the return at `$8103`. The [idle loop](p01-moth-ready.md) then takes
the branch once more after RTI. The table excludes refresh. Each
time starts at the V225 origin and includes the 94 clocks of entry.

| Boundary | Earlier control | Neons | Difference |
| --- | ---: | ---: | ---: |
| RTI opcode | 25,890 | 25,898 | +8 |
| `$CE75` | 29,466 | 29,496 | +30 |
| `$CF49` | 327,702 | 333,586 | +5,884 |
| Available to next V225 | 19,186 | 13,298 | −5,888 |

The difference in available time is **{delta:,} + 8 + 22 + 4**.
The four come from the short line 240, already behind the CPU in
the odd field. The physical beam moves from V210 H714 to V214 H1306.
This is a reduction of 6,048 elapsed clocks to V225, including four
additional refreshes crossed before `$CF49`.

The ninth [column lookup](../native-code/x2/x2-event-dispatch.md)
reaches `$00:DD15` (file `$005D15`) 13,292 usable clocks after
`$CF49`. In M16/X16, `LDY #$0001` begins six clocks before V225
and occupies 24 clocks. Its last fetch samples the pending interrupt
at H10. The CPU completes the instruction at H18, stacks `$DD18`
and enters the vector at H112. This gives the observed PC and clock.
The same calculation gives `$DD18` at reductions of 5,884 and 5,906,
and excludes 5,882 and 5,908. The player cost alone falls 30 clocks
short of the lower edge.

Run `python3 -B -m unittest test_x2_moth_hold_phase` with
`PYTHONPATH=tools/parity` for the arithmetic. Set `XSHARP_TEST_ROM_X2`
for the instruction, `XSHARP_TEST_MOTH_PAIRS` for the paired observations
and `XSHARP_TEST_CLOCK_BUILD` for the compiled sweeps. They take the
two main workload totals as inputs. Deriving that work and the
entrance phase from a free running engine is a separate comparison.
A constant extra wait would not represent the fields or task state.
"""


DEST = audit.ROOT/"docs/parity/cloud-reviews"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--case", choices=("P01", "P02"), required=True,
                        help="For the Catfish pair use native_x3_catfish_interrupts.py.")
    for name in ("private", "wram", "emulator", "movie", "rom", "cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--timeout", type=int, default=1800)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    case = args.case
    if case == "P02":
        import native_x3_interrupts as frost
    stem = "p01-moth-interrupt" if case == "P01" else "p02-frost-interrupt"
    paths = [DEST/(stem+"."+extension) for extension in ("json", "md")]
    if args.private is None:
        require(not (args.capture or args.write), "Supply a private pair before writing evidence")
        data = json.loads(paths[0].read_bytes())
    else:
        require(args.wram is not None, "Supply the independent low-WRAM trace")
        root = args.private.resolve()
        require(not any((p/".git").exists() for p in (root, *root.parents)), "Use a private non-Git folder")
        if args.capture:
            require(all(x and x.is_file() for x in (args.emulator, args.movie, args.rom, args.cx4)),
                    "Missing private inputs")
            root.mkdir(mode=0o700, parents=True, exist_ok=False)
            for mode in MODES:
                collect(root/mode, case, mode, args.emulator, args.movie, args.rom, args.cx4, args.timeout)
        traces, proof = paired(case, *(root/m for m in MODES), args.wram)
        if case == "P01":
            image = (root/MODES[0]/"source.sfc").read_bytes()
            data = x2_summary(traces, proof, args.wram.read_bytes(), image)
        else:
            data = frost.summary(traces, proof, args.wram.read_bytes())
    report = render_x2(data) if case == "P01" else frost.render(data)
    expected = [json.dumps(data, ensure_ascii=False, indent=2)+"\n", report]
    for path, text in zip(paths, expected):
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print(f"Verified {case} receipt and report" + (" against private captures." if args.private else "."))


if __name__ == "__main__":
    main()
