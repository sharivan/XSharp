"""Read-only X2 USA scheduler, display and actor entry observer. All outputs stay private."""
import argparse
from collections import Counter
import csv
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import digest, require
import linux_wram_reference as wram

SITES = (
    0x7E2000, 0x7E2027, 0x7E2034, 0x7E2042, 0x8105, 0x812B, 0x8156, 0x817E,
    0x837B, 0x8456, 0x98D6, 0x98FB, 0xCE75, 0xCEA4, 0xCEA8, 0xCF26, 0xCF2F, 0xCF39,
    0xCF3C, 0xCF49, 0xCF4E, 0xD25A, 0xD36D, 0x7E2680, 0x7E26B4, 0x7E26C0, 0xD2AA,
    0xDC50, 0xDD18,
)
FIELDS = "display,pc,tick,v,h,sp,p,d,b,a,x,y,stackP,stackPC,task,logic,post,slot,dma,strip,palette,fx,taskstack,phase,level,stored,arm,held,pressed,random"
OBSERVER = """
  local edges=assert(io.open(ROOT.."tasks.csv","w"))
  edges:write("@FIELDS@\\n")
  local hooks={}
  local display=0
  local function b(a) return memory.read_u8(a,"WRAM") end
  local function w(a) return memory.read_u16_le(a,"WRAM") end
  local function listen(pc)
    local id=assert(event.on_bus_exec(function()
      local r=emu.getregisters()
      local s=r.S or r.SP
      local row={display,pc,emu.totalexecutedcycles(),r.V,r.H,s,r.P,r.D,r.B,r.A,r.X,r.Y,
        b(s+1),memory.read_u24_le(s+2,"WRAM"),b(0x9CB),b(0x9CC),b(0x9CE),b(0xA0),
        b(0xA4),w(0xA6),b(0xA2),b(0x9D5),w(0x34),b(0xA32),b(0xA33),b(0xA57),b(0xA58),
        w(0xA8),w(0xAC),w(0x9D6)}
      edges:write(table.concat(row,","),"\\n")
    end,pc,"X2 scheduler timing","System Bus"))
    table.insert(hooks,id)
  end
  for _,address in ipairs({@SITES@}) do listen(address) end
"""


def script(folder, count, *, lists=False):
    require("]]" not in str(folder), "Invalid Lua path")
    original = wram.script(folder, "X2", count)
    observe = OBSERVER.replace("@FIELDS@", FIELDS).replace("@SITES@", ",".join(map(str, SITES)))
    for old, new in (
        ("  client.unpause()", observe + "  client.unpause()"),
        ("    emu.frameadvance()", "    display=frame\n    emu.frameadvance()\n    edges:flush()"),
        ("  scene:close()", "  for _,id in ipairs(hooks) do event.unregisterbyid(id) end\n  edges:close()\n  scene:close()"),
    ):
        require(original.count(old) == 1, "Review the WRAM observer before instrumenting it")
        original = original.replace(old, new)
    if lists:
        for old, new in (
            ("local function sample_scene()", "local function sample_scene(target)"),
            ("scene:write(", "(target or scene):write("),
            ("  local hooks={}", '  local lists=assert(io.open(ROOT.."lists.bin","wb"))\n  local hooks={}'),
            ("      local r=emu.getregisters()", "      if pc==0xD36D then sample_scene(lists) end\n      local r=emu.getregisters()"),
            ("  edges:close()", "  lists:close()\n  edges:close()"),
        ):
            require(original.count(old) == 1, "Review the WRAM and list observers")
            original = original.replace(old, new)
    return original


def beam(tick):
    """BSNES NTSC, noninterlaced. Inputs are numbered from V225, not V0."""
    field = 262 * 1364
    pairs, local = divmod(tick, 2 * field - 4)
    odd = local >= field
    if odd:
        local -= field
        if local >= 241 * 1364 - 4:
            local += 4
    v, h = divmod(local, 1364)
    if not (odd and v == 240):
        h -= 2 * (h > 1292) + 2 * (h > 1310)
    return 2 * pairs + int(odd) - int(v < 225), v, h // 4


def read_events(path, count):
    previous = -1
    epoch = None
    entries = Counter()
    with path.open(encoding="ascii", newline="") as stream:
        raw = csv.reader(stream)
        require(next(raw, None) == FIELDS.split(","), "Unexpected X2 scheduler columns")
        for row in raw:
            require(len(row) == len(FIELDS.split(",")), "Incomplete CPU observation")
            display, pc, tick, v, h, *values = map(int, row)
            require(pc in SITES and previous < tick and not tick & 1, "Unexpected CPU site or clock")
            require(1 <= display <= count and 0 <= v < 262 and 0 <= h <= 340, "Invalid display coordinate")
            field, scanline, dot = beam(tick)
            if epoch is None:
                epoch = field - display
            require(field - display == epoch and (v, h) == (scanline, dot),
                    f"Clock disagrees with the display or beam at input {display}")
            if pc == 0x7E2000:
                entries[display] += 1
            previous = tick
            yield display, pc, tick, v, h, *values
    require(entries == Counter(range(1, count + 1)), "Expected one NMI per recorded input")


def check_lists(path, events):
    require(path.is_file() and not path.is_symlink() and
            path.stat().st_size == events[0xD36D] * 8192, "Incomplete sprite lists")


def run(opt):
    base = opt.output.resolve()
    require(not any((d / ".git").exists() for d in (base, *base.parents)), "Choose a private non-Git directory")
    references = {Path(r["movie"]).stem: r for r in wram.references() if r["game"] == "x2"}
    for name in opt.recordings:
        ref = references[name]
        folder = base / name
        require(not folder.is_symlink() and not (folder / ".git").exists(), "Choose a private recording directory")
        source = script(folder, ref["inputs"], lists=opt.lists)
        if opt.capture:
            require(sys.platform == "linux" and opt.emulator and opt.emulator.name == "EmuHawk.exe"
                    and opt.movies and opt.rom and opt.cx4 and opt.timeout > 0, "Supply local BizHawk and private inputs")
            base.mkdir(mode=0o700, parents=True, exist_ok=True)
            assets = opt.emulator, opt.movies / ref["movie"], opt.rom, opt.cx4
            before = list(map(digest, assets))
            require(before[1] == ref["movie_sha256"] and
                    audit.inspect(*assets[1:]) == ("X2", ref["inputs"]), "Unexpected private inputs")
            try:
                audit.capture(folder, *assets, "X2", "normal", opt.timeout, script_text=source, x11_shm=False)
            finally:
                require(before == list(map(digest, assets)), "Source changed during capture")
        require((folder / "read.lua").read_text(encoding="utf-8") == source, "Unexpected observer")
        movie = folder / "recording.bk2"
        require(digest(movie) == ref["movie_sha256"] and audit.inspect(
            movie, folder / "source.sfc", folder / "emulator/Firmware/SNES_cx4.rom") == ("X2", ref["inputs"]),
            "Unexpected recording or hardware")
        warnings = audit.playback_checks(folder, "normal", "X2")
        report = wram.check_samples(folder, ref)
        events = Counter(pc for _, pc, *_ in read_events(folder / "tasks.csv", ref["inputs"]))
        if opt.lists:
            check_lists(folder / "lists.bin", events)
        print(name, report["samples"], "states", sum(events.values()), "callbacks",
              events[0x8105], "admissions", events[0xCEA4], "player calls", warnings, flush=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", required=True, type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--lists", action="store_true", help="Record low WRAM at each sprite list entry")
    parser.add_argument("--timeout", type=int, default=14400)
    for key in ("emulator", "movies", "rom", "cx4"):
        parser.add_argument("--" + key, type=Path)
    parser.add_argument("recordings", nargs="+")
    run(parser.parse_args())
