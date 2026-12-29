"""ENG-20261229-02. Compare the first task and transfer producers at two X2 USA entrances."""
import argparse
import csv
import json
from pathlib import Path

import annotated_routines as asm
from native_probe import Probe
from native_x3_poll_clock import NTSC, Phase
import linux_field_interrupts as live
from linux_movie_audit import require

END = 495
CLIPS = {"MN": "neons", "MB": "burner"}
SCREENS = (0, 1, 22, 23, 24, 25, 137, 138, 188, 189, 190, 210, 211, 214, 227, 475, 483, 484, 490, 491, 495)
SITES = (0x8105, 0x811F, 0x8125, 0x812B, 0x817C, 0x817E, 0x8186, 0x837B, 0x8429,
         0x8484, 0x98D6, 0x98FB, 0xCE75, 0xCEA4, 0xCEA8, 0xCF49, 0xCF4E,
         0xD25A, 0xD36D, 0x7E2680, 0xD2AA, 0x7E2000, 0x7E2027, 0x7E2034, 0x7E2042)
WRITTEN = "frame bus value pc cycles v h a x y p d db sp".split()
for key, name in CLIPS.items():
    live.MOVIES[key] = "X2", f"Moth Stage (begin with {name}).bk2", ((1, END),)
    live.SITES[key] = SITES

TRANSFERS = r"""
local ports=assert(io.open(out.."ports.csv","w"))
ports:write("@WRITTEN@\n")
local function change(i,at,value)
 local r=emu.getregisters()
 local row={i,at,value%256,r.PC,emu.totalexecutedcycles(),r.V,r.H,r.A,r.X,r.Y,r.P,r.D,r.B,r.S or r.SP or -1}
 ports:write(table.concat(row,","),"\n")
end
local function writes()
 change(0,0,0)
 for _,base in ipairs({0,0x060000,0x070000,0x080000,0x030000}) do
  for _,reg in ipairs({0x420B,0x420C,0x4300,0x4301,0x4302,0x4303,0x4304,0x4305,0x4306,
    0x09CE,0x09CC,0x00A1,0x00A2,0x00A4,0x00A6,0x1F22}) do
   local bus=base+reg
   local id=event.on_bus_write(function(at,value)
    change(emu.framecount()+1,at,value)
   end,bus,"Task DMA and producer "..bus,"System Bus")
   assert(id and #id>1)
  end
 end
end
local function screen(i) return @SCREENS@ end
writes()
"""


def script(folder, case, mode, *, screens=None, changes=TRANSFERS):
    script_text = live.script(folder, case, mode)
    if screens is None:
        screens = SCREENS
    if case.endswith("W"):
        changes = changes.replace("0x080000,0x030000", "0x080000,0x030000,0x010000,0x020000,0x7E0000")
    ports = changes.replace("@WRITTEN@", ",".join(WRITTEN)).replace(
        "@SCREENS@", " or ".join(f"i=={n}" for n in screens))
    for old, new in [
        ("local function sample(i)", ports+"local function sample(i)"),
        (" if wanted(i) then\n for _,name", " if screen(i) then\n for _,name"),
        (" if wanted(i) then client.screenshot", " if screen(i) then client.screenshot"),
        (" records:flush()", " records:flush()\n ports:flush()"),
        ("\nrecords:close()", "\nports:close()\nrecords:close()"),
    ]:
        require(script_text.count(old) == 1, "Review the shared field script")
        script_text = script_text.replace(old, new)
    return script_text


def collect(folder, case, mode, emulator, movie, rom, cx4, timeout):
    ref = live.reference(case)
    require(live.digest(movie).upper() == ref["movie_sha256"] and
            live.audit.inspect(movie, rom, cx4) == ("X2", ref["inputs"]), "Different movie or game")
    require(folder.is_absolute() and not any((p/".git").exists() for p in folder.resolve().parents),
            "Use a private location outside Git")
    live.audit.capture(folder, emulator, movie, rom, cx4, "X2", mode, timeout,
                       script_text=script(folder, case, mode))
    print(case, mode, live.audit.playback_checks(folder, mode, "X2"))


# The second set adds instruction callbacks. Some stores use mirrored low
# WRAM in a bank other than zero or six, so a limited write log alone
# cannot identify every producer.
EXTRA = (0x8773, 0xAECF, 0xAEE2, 0xB038, 0xB0DC, 0xB186, 0xB55A, 0xB696,
         0xB787, 0x08CA56, 0x08E397, 0x2AAAC7, 0x08BE30, 0x08BE46)
for key in CLIPS:
    live.MOVIES[key+"W"] = live.MOVIES[key]
    live.SITES[key+"W"] = SITES + EXTRA

VECTOR, RTI, ADMIT, READY, PLAYER = 0x7E2000, 0x7E2042, 0x8105, 0x98D6, 0xCEA4
DMA = {0x7E2076: "oam", 0x7E2096: "full", 0x7E20B9: "partial", 0x7E2270: "general", 0x7E2454: "tiles"}
DEST = live.DEST / "p01-moth-entry"


def writes(path):
    with path.open(encoding="ascii", newline="") as stream:
        reader = csv.DictReader(stream)
        require(reader.fieldnames == WRITTEN, "Unexpected register trace")
        rows = [{k: int(v) for k, v in r.items()} for r in reader]
    require(rows and rows[0]["bus"] == rows[0]["frame"] == 0 and
            all(a["frame"] <= b["frame"] <= END and a["cycles"] < b["cycles"] and
                0 <= b["value"] < 256 and b["bus"] for a, b in zip(rows, rows[1:])),
            "Truncated or reordered write trace")
    return rows


def vblank_phase(display, cycles):
    """Recover phase at V225 from an absolute BSNESv115+ NTSC counter with a cold even origin."""
    elapsed = cycles-225*1364
    require(display > 0 and elapsed >= 0 and not elapsed % 2, "Expected an integral VBlank half-dot")
    _, within = divmod(elapsed, 2*NTSC-4)
    odd = within >= NTSC
    h = within-NTSC*int(odd)
    require(h < 1364, "Expected V225")
    return Phase(display, cycles-h, odd)


def clock(initial, events, ports):
    require(initial["pc"] == 0x83FA and initial["v"] == 225 and initial["h"] == 0 and
            initial["p"] == 0x65 and initial["sp"] == 0x135 and
            initial["db"] == 6 and initial["d"] == 0 and initial["x"] > 0, "Unexpected power or loop state")
    phase = vblank_phase(1, initial["cycles"])
    require(phase.odd and phase.origin == initial["cycles"] and
            all(phase.matches(r) for r in events) and all(phase.matches(r) for r in ports),
            "Clock drift in a CPU or transfer callback")
    first = live.single(events, 1, VECTOR)
    require(first["stacked"] == 0x83DF and first["status"] == initial["p"] and
            first["sp"] == initial["sp"]-4 and live.elapsed(initial, first) == 114 and
            all(first[k] == initial[k] for k in ("x", "y", "a", "d", "db")), "Wrong taken branch")
    return phase


def effect(image, memory):
    """From one sample after the handoff, run the original phase-two code with a ready device."""
    p = Probe(image, db=6, d=0)
    p.run(0xCE41, limit=1400)
    p._ram.update({0x7E0000+k: v for k, v in enumerate(memory[23*8192:24*8192])})
    p.put(0x7F5E, 0)
    p.put(0x6620, 0)
    seed = p.word(0x9D6)
    requests = []
    write = p._write

    def observe(addr, value, bits):
        if addr == 0x700006:
            requests.append((p.trace[-1], value, bits))
        else:
            write(addr, value, bits)

    p._write = observe
    watched = (*range(0x1CF8, 0x1D18), 0xD0, 0xD1, 0xD2, 0xD3, 0x1F39)
    visible = []
    for i in range(24, 189):
        p.run(0x9785, limit=4500)
        require(all(p.byte(addr) == memory[i*8192+addr] for addr in watched),
                f"Different READY effect or phase at {i}")
        require(p.word(0xD2) == (0x0102 if i < 188 else 4) and bool(p.byte(0x1CF8)) == (i < 188),
                "Wrong release gate")
        if i > 24:
            require([pc for pc in p.trace if pc in (0xD008, 0xDDDC, 0xDEDC, 0xD25A)] ==
                    [0xD008, 0xDDDC, 0xDEDC, 0xD25A], "Unexpected pool and camera order")
        if p.byte(0x1D06):
            visible.append(i)
    require(requests == [(0x985F, seed, 16)] and visible == list(range(58, 188)),
            "Repeated setup or changed display window")
    p.run(0x9785, stop=(READY,), limit=30)
    require(p.pc == READY and p.byte(0x1F39) == 1, "Missing release")
    return dict(checked=165*len(watched), setup=1, updates=164, draw=len(visible), release=188)


def transfer_rows(ports, end=END):
    """Keep only transfer lengths and control registers. Never access payload bytes."""
    reg, result = {}, {i: [] for i in range(1, end+1)}
    for row in ports:
        addr, value = row["bus"] & 0xFFFF, row["value"]
        if 0x4300 <= addr <= 0x4306:
            reg[addr-0x4300] = value
        elif addr == 0x420B:
            require(value == 1 and row["pc"] in DMA and len(reg) == 7, "Unexpected channel or writer")
            kind = DMA[row["pc"]]
            length = reg[5]+256*reg[6]
            require(length > 0 and (reg[0], reg[1]) == ((0, 4) if kind == "oam" else
                    (0, 0x22) if kind in ("full", "partial") else (1, 0x18)), "Unexpected DMA setup")
            result[row["frame"]].append((kind, length, row["cycles"]))
            reg[5] = reg[6] = 0
    return result


def check_list(vector, rti, commands):
    if vector["post"]:
        require(not commands, "Blocked handler issued a transfer")
        return
    require(vector["a4"] % 8 == 0 and vector["a3"] == 0, "Misaligned or unsupported descriptor queue")
    uploads = [] if vector["lengths"] == "-" else [int(v) for v in vector["lengths"].split("/")]
    require(sum(n+4 for n in uploads) == vector["a6"], "Lengths do not match the tile cursor")
    expected = [("oam", 544)]
    if vector["a1"]:
        expected.append(("full", 512))
    elif vector["a2"]:
        expected.append(("partial", 96))
    expected.extend(("general", None) for _ in range(vector["a4"]//8))
    expected.extend(("tiles", size) for size in uploads)
    require(len(commands) == len(expected) and all(a == b and (size is None or size == length)
            and vector["cycles"] < when < rti["cycles"]
            for (a, length, when), (b, size) in zip(commands, expected)), "Unexpected transfer list")


def grouping(events, end=END):
    groups = {i: [] for i in range(1, end+1)}
    for e in events:
        groups[e["frame"]].append(e)
    return groups


def measure(case, events, ports, extra, memory):
    anchor = clock(ports[0], events, ports[1:])
    require(all(anchor.matches(e) for e in extra), "Producer clock mismatch")
    transfers = transfer_rows(ports[1:])
    blocks, owners = grouping(events), grouping(extra)
    sums = {key: [0, 0] for key in DMA.values()}
    starts, players, holds, acknowledgements = [], [], [], []
    saved = {}
    for i, block in blocks.items():
        vector = live.single(block, i, VECTOR)
        rti = live.single(block, i, RTI)
        before = memory[(i-1)*8192:i*8192]
        require(all(vector[k] == before[a] for k, a in (
                ("passes", 0x9CB), ("logic", 0x9CC), ("post", 0x9CE), ("nmi", 0x9CF), ("a4", 0xA4))),
                f"Counter or descriptor mismatch at {i}")
        if vector["post"]:
            holds.append(i)
        main, player = live.at(block, i, ADMIT), live.at(block, i, PLAYER)
        require(len(main) == int(not vector["post"]) and len(player) == len(live.at(block, i, READY))
                == int(bool(main) and i >= 189), f"Unexpected task admission at {i}")
        if main:
            starts.append(i)
            require(main[0]["cycles"] > rti["cycles"] and main[0]["post"] == 255, "Early task")
        if player:
            players.append(i)
            gate = live.single(block, i, READY)
            pipeline = [main[0], gate, live.single(block, i, 0x98FB), live.single(block, i, 0xCE75),
                        player[0], live.single(block, i, 0xCEA8)]
            require(all(x["cycles"] < y["cycles"] for x, y in zip(pipeline, pipeline[1:])) and
                    player[0]["logic"] == (gate["logic"]+1)%256, "Changed player order")
        for e in live.at(block, i, 0x812B):
            acknowledgements.append(i)
        if i <= 23:
            saved[vector["stacked"]] = saved.get(vector["stacked"], 0)+1
        check_list(vector, rti, transfers[i])
        for kind, length, _ in transfers[i]:
            sums[kind][0] += 1
            sums[kind][1] += length
    require(saved == {0x83DF: 1, 0x83EB: 11, 0x83EE: 10, 0x83CA: 1}, "Changed initial loop")
    require(holds == list(range(1, 24))+([484, 491] if case == "MN" else []), "Different held posts")
    require(starts[0] == 24 and players[0] == 189 and acknowledgements[0] == 23 and
            len(live.at(blocks[23], 23, 0x811F)) == 6, "Lost first task handoff")
    require(all([(k, size) for k, size, _ in transfers[i]] == [("oam", 544)] for i in range(24, 190)),
            "Unexpected transfer before player entry")
    row = live.single(owners[189], 189, 0x08CA56)
    left = live.single(blocks[189], 189, PLAYER)
    right = live.single(blocks[189], 189, 0xCEA8)
    early = live.at(owners[189], 189, 0x8773)
    require(left["cycles"] < row["cycles"] < right["cycles"] and row["d"] == 0x9D8
            and row["db"] == 5 and row["p"] & 0x30 == 0x20 and row["a"] & 255 == right["a4"]
            and right["a4"] == row["a4"]+16 and len(early) == int(case == "MB"), "Wrong player producer")
    if early:
        require(left["cycles"] < early[0]["cycles"] < row["cycles"] and
                early[0]["x"] == row["a4"] == 16, "Wrong earlier descriptor pair")
    require([n for _, n, _ in transfers[190]] == ([544] if case == "MN" else [544, 96, 384, 64])+[224, 64],
            "Wrong first list")
    strip = live.single(owners[211], 211, 0xB696)
    require(strip["a"] == 160 and strip["a6"] == 0 and strip["db"] == 0x18 and
            [n for k, n, _ in transfers[212] if k == "tiles"] == [64, 64, 8, 8] and
            all(k != "tiles" for i in range(1, 212) for k, _, _ in transfers[i]), "Wrong first strip")
    return dict(starts=len(starts), players=len(players), holds=len(holds), acknowledgements=len(acknowledgements),
                lastTwelve=sum(i >= 484 for i in players), dma=sums,
                firstSizes=[n for _, n, _ in transfers[190]], producers=len(extra))


def compare(sets, memories):
    left, right = (memories[k] for k in CLIPS)
    require(left[:138*8192] == right[:138*8192] and left[138*8192:139*8192] != right[138*8192:139*8192],
            "Different first input-state divergence")
    # The phase at the first player call must survive the earlier divergence
    # of the two controller words. Keep absolute clock values private.
    callbacks = {}
    for pc in (VECTOR, RTI, ADMIT, READY, PLAYER, 0xCEA8, 0x812B):
        paths = [[(e["frame"], e["cycles"]) for e in sets[k] if e["pc"] == pc] for k in CLIPS]
        first = next(((a, b) for a, b in zip(*paths) if a != b), None)
        require(first and first[0][0] == first[1][0], "No common callback for the first clock change")
        callbacks[f"{pc:06X}"] = [first[0][0], first[1][1]-first[0][1]]
    return callbacks


def private(base, previous_root):
    result = dict(schema=1, rom=live.audit.REVISIONS["X2"], cases={})
    sets, memories = {}, {}
    for case in CLIPS:
        normal, stepped, extended = (base/case/key for key in (*live.MODES, "writers"))
        previous = previous_root / Path(live.MOVIES[case][1]).stem / "scene-memory.bin"
        memory = memories[case] = previous.read_bytes()
        events, proof = live.paired(case, normal, stepped, previous, checkpoints=SCREENS)
        sets[case] = events
        mode = "normal" if case == "MN" else "paused-a"
        more = live.validate(extended, case+"W", mode, memory, checkpoints=SCREENS)
        require(all(more[k] == proof[k] for k in ("module", "emulator")), "Producer build changed")
        require([e for e in more["events"] if e["pc"] in SITES] == events,
                "Adding producer observations affected a common site")
        extra = [e for e in more["events"] if e["pc"] in EXTRA]
        ports = writes(normal/"ports.csv")
        require(ports == writes(stepped/"ports.csv") == writes(extended/"ports.csv"),
                "Register and write callbacks differ")
        image = (normal/"source.sfc").read_bytes()
        metrics = measure(case, events, ports, extra, memory)
        proof["warnings"].append(more["warnings"])
        result["cases"][case] = dict(proof=proof, ports=len(ports), ready=effect(image, memory), **metrics)
    result["firstClockChanges"] = compare(sets, memories)
    return result


def verify(data):
    require(data["schema"] == 1 and data["rom"] == live.audit.REVISIONS["X2"] and
            set(data["cases"]) == set(CLIPS), "Wrong cases or revision")
    for case, (ports, callbacks, producers, lost) in {"MN": (13253, 10944, 396, 2),
                                                       "MB": (13558, 11231, 393, 0)}.items():
        row = data["cases"][case]
        proof = row["proof"]
        require((proof["samples"], proof["images"], proof["callbacks"]) == (END+1, len(SCREENS), callbacks)
                and row["ports"] == ports and row["producers"] == producers and len(proof["warnings"]) == 3
                and proof["domains"] == ["WRAM", "VRAM", "CGRAM", "OAM", "APURAM"] and
                all(live.audit.SHA256.fullmatch(proof[k]) for k in ("module", "emulator")), "Playback evidence")
        require(row["ready"] == dict(checked=6105, setup=1, updates=164, draw=130, release=188),
                "Wrong READY release or display interval")
        require(row["starts"] == END-23-lost == row["acknowledgements"]-1 and
                row["players"] == row["starts"]-165 and row["holds"] == 23+lost and row["lastTwelve"] == 12-lost,
                "Admission conservation failed")
        require(row["firstSizes"] == ([544, 224, 64] if case == "MN" else [544, 96, 384, 64, 224, 64]),
                "Wrong first DMA sequence")
        occupied = row["dma"]
        require(occupied["oam"] == [row["starts"], 544*row["starts"]] and
                occupied["full"] == ([24, 12288] if case == "MN" else [38, 19456]) and
                occupied["partial"] == ([124, 11904] if case == "MN" else [88, 8448]) and
                occupied["general"] == ([171, 61152] if case == "MN" else [195, 73856]) and
                occupied["tiles"] == ([522, 24464] if case == "MN" else [576, 28224]), "Transfer totals")
    require(data["firstClockChanges"] == {
        "7E2000": [190, -14], "7E2042": [190, 6320], "008105": [190, 6360],
        "0098D6": [190, 6360], "00CEA4": [190, 6360], "00CEA8": [189, 20642],
        "00812B": [189, 25910]}, "First clock difference moved")


def render(data):
    verify(data)
    rows = data["cases"]
    table = []
    for key, title in (("oam", "OAM"), ("full", "Full CGRAM"), ("partial", "Partial CGRAM"),
                       ("general", "General VRAM"), ("tiles", "Tile strips")):
        counts = [" / ".join(f"{v:,}" for v in rows[k]["dma"][key]) for k in CLIPS]
        table.append(f"| {title} | {counts[0]} | {counts[1]} |")
    return f"""# P01 · Entering Moth Stage from an active transfer in X2 USA

**ENG-20261229-02.** Both entrances already have a running task at
sample zero. They reach the first player call at **the same clock**.
The first difference among the measured player entry and return clocks
is at `$00:CEA8` after that call. Apply the resulting requests at the
next admitted NMI. A delay chosen by stage or movie cannot model the
difference between the entrances.

## Starting state and admission

- The CPU reports `$00:83FA` on the initial sample at V225 H0. This is
  the displacement byte of `BNE` at `$00:83F9` (file `$0003F9`).
  Stacked P is `$65`, A is eight bits and X and Y are sixteen. Z is
  clear after the nonzero count. D is zero, DBR is six and S moves
  from `$0135` to `$0131` on entry. The first vector callback follows
  after 114 master clocks and stacks `$00:83DF`. The [port loop](../native-code/x2/x2-service-008457.md)
  owns this interval. Its contents are immaterial here.
- Recover the field **from the initial master counter alone**. In
  this BSNESv115+ NTSC mode take the even field at power-on as zero.
  Subtract 225 × 1,364 from the counter and divide by 714,732,
  the length of two non-interlaced fields. A remainder below 357,368
  selects the even field. Otherwise subtract 357,368 and select the
  odd field. The residual is H in master clocks at V225. Both starts
  give odd parity and zero residual. This uses the counter preserved
  in the state. A low-WRAM block or a newly zeroed clock cannot
  establish the same phase.
- All later CPU and port callbacks are independent checks of that
  choice. Three X3 controls at V225 also agree with the parity and
  half-dot inferred from their callbacks. This predicts the beam
  grid. The arrival of an instruction on that grid still depends
  on the interrupted work and the handler.
- The first **23** vectors find `$09CE=FF`. The return PCs fall at
  `$83DF` once, `$83EB` eleven times, `$83EE` ten times and `$83CA`
  once. None admits a new pass. On display 23 the task yields, the
  [scheduler](../native-code/x2/x2-boot-scheduler.md) checks six
  descriptors at `$00:811F` and clears the post at `$00:812B`.
  At 24 the new post reaches `$00:8105 INC $09CB`.

## How the first player task becomes eligible

The [READY gate](../native-code/x2/x2-shared-0098b7.md) is independent
of post admission. Starting from sample 23, a separate 65C816 execution
of `$00:9785` performs the one-time setup and 164 repeated updates.
On the repeated path it dispatches the effects, updates the two cameras,
prepares the display and only then tests `$1CF8`. The draw byte at
`$1D06` is nonzero on 130 updates, from 58 through 187. At 188 the last
effect slot is clear. The CPU writes `$D2=04`, clears `$D3` and increments
`$1F39`. The following dispatch reaches `$00:98D6`.

This control compares all 32 bytes of the slot and five phase bytes on
every pass, 6,105 comparisons per route. It supplies a ready device and
observes the single seed request without retaining a store to `$70:0006`.
Its purpose is to recover the gate. Timing comes from the separate
emulator observations. The first 138 low-WRAM samples agree across
routes. The data differ from sample 138, before the clock changes.

At 189 the [player path](../native-code/x2/x2-life-cycle.md) reaches
the update gate, the RNG call at `$00:98FB`, `$00:CE75`, `INC $09CC` at
`$00:CE8C` and `$00:CEA4 JSL $089428`. All 165 earlier admitted passes
and this first player pass enter with only the 544-byte OAM DMA.

## Who builds the first two lists

- The neons route publishes two descriptors at
  [`$08:CA56`](../native-code/x2/x2-service-08c9b8.md). With D at
  `$09D8` and DBR at five, a byte store advances the exclusive cursor
  `$A4` from zero to 16. The burner route first commits 16 bytes at
  [`$00:8773`](../native-code/x2/x2-shared-008707.md). Its `$08:CA56`
  then advances the cursor to 32. Both writes precede `$00:CEA8`.
- At 190 the neons transfers are 544, 224 and 64 bytes in order.
  Burner issues 544, 96, 384, 64, 224 and 64. The 96-byte CGRAM transfer
  requires `$A1=0` and nonzero `$A2`. When `$A1` is set, the 512-byte
  transfer takes priority. Each eight-byte general descriptor drives
  one transfer. All of these transfers use channel zero.
- On 211, [`$00:B696`](../native-code/x2/x2-shared-00b441.md) writes
  160 to `$00A6` with 16-bit A and DBR `$18`. On 212 the first tile
  list transfers 64, 64, 8 and 8 bytes. Four four-byte headers account
  for the other 16 cursor bytes. Using the entire cursor as DMA length
  overcharges the work.

From neons to burner the recorded player return at 189 moves later by
20,642 master clocks. The scheduler clear moves by 25,910. At 190
the vector is 14 clocks earlier, RTI is 6,320 later and the first
player call is 6,360 later. These are diagnostic differences between
two native paths. Neither is an offset to add to the managed clock.

## Controls through display 495

Each cell counts transfers and payload bytes. The checks reconstruct
the DMA sizes at the channel trigger, verify the observed destination
and match queue consumption to the pending post on every display.

| Transfer | Neons | Burner |
| --- | ---: | ---: |
{chr(10).join(table)}

| Diagnostic | Neons | Burner |
| --- | ---: | ---: |
| CPU callbacks in each paired run | 10,944 | 11,231 |
| Initial register row plus writes | 13,253 | 13,558 |
| Additional producer callbacks | 396 | 393 |
| Passes at `$8105` | 470 | 472 |
| Player calls at `$CEA4` | 305 | 307 |
| Player calls during 484–495 | 10 | 12 |

The [two held posts](p01-moth-interrupt.md) at 484 and 491 remain
specific to the neons path within these observations. A later callback
can execute before the vector on the same display. At 491, `$00:817C`
precedes `$7E:2000`. Select the vector by PC, not by row position.
The continuous, unpaced engine comparison from the starting state
remains open.

## Reproduction

Two normal and two individually advanced read-only movie runs use
muted BizHawk 2.11 on Linux with Xvfb, BSNESv115+ and CX4. Each pair
agrees on 496 samples, all measured CPU and write callbacks and 21
chosen images and domain checks. A third pass per route enables
additional producer hooks. All common CPU and write rows still agree.
The [receipt](p01-moth-entry.json) records the executable, module,
warnings and totals. No replay, state, image or transfer contents are
needed for the public check.

Run `python3 -B tools/parity/linux_x2_moth_entry.py`. With the private
evidence, add `--private DIR --reference-dir ROOT`. Use `MN` and `MB`
subdirectories containing `normal`, `paused-a` and `writers`. ROOT
contains each reference recording directory with `scene-memory.bin`.
To record from scratch, use a fresh DIR and add `--capture --emulator
EXE --movies FOLDER --rom SFC --cx4 FIRMWARE`. Add `--write` only to
regenerate the two public files after all comparisons.
"""


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("private", "reference-dir", "emulator", "movies", "rom", "cx4"):
        parser.add_argument("--"+key, type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--timeout", type=int, default=1600)
    args = parser.parse_args()
    source, doc = (DEST.with_suffix(s) for s in (".json", ".md"))
    if args.private is None:
        require(not (args.capture or args.write or args.reference_dir), "Supply the private runs")
        data = json.loads(source.read_bytes())
    else:
        base = args.private.resolve()
        require(args.reference_dir and args.reference_dir.is_dir(), "Missing reference directory")
        require(not any((p/".git").exists() for p in (base, *base.parents)), "Use a private path outside Git")
        if args.capture:
            require(args.movies and args.movies.is_dir() and all(p and p.is_file()
                    for p in (args.emulator, args.rom, args.cx4)), "Missing private inputs")
            base.mkdir(mode=0o700, parents=True, exist_ok=False)
            for case in CLIPS:
                root = base/case
                root.mkdir(mode=0o700)
                movie = args.movies/live.MOVIES[case][1]
                for mode in live.MODES:
                    collect(root/mode, case, mode, args.emulator, movie, args.rom, args.cx4, args.timeout)
                mode = "normal" if case == "MN" else "paused-a"
                collect(root/"writers", case+"W", mode, args.emulator, movie, args.rom, args.cx4, args.timeout)
        data = private(base, args.reference_dir)
    for path, text in ((source, json.dumps(data, indent=2)+"\n"), (doc, render(data))):
        if args.write:
            path.write_text(text, encoding="utf-8", newline="\n")
        require(path.read_text(encoding="utf-8") == text, f"Stale {path.name}")
    print("Verified both Moth entrances and the first 495 display decisions.")


if __name__ == "__main__":
    main()
