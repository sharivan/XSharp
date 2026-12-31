"""P01. Observe the original Moth OBJ command and the following BSNES display."""
import argparse
from collections import defaultdict
import csv
from dataclasses import dataclass
from hashlib import sha256
from pathlib import Path
from shutil import disk_usage

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_x2_water import private
from linux_wram_reference import references


@dataclass(frozen=True)
class Series:
    movie: str
    inputs: int
    code: str


NEONS = Series("Moth Stage (begin with neons).bk2", 917, "MN")
BURNER = Series("Moth Stage (begin with burner).bk2", 797, "MB")
SLOPE = Series("Moth Stage (slope jumps).bk2", 568, "MS")
MOVIES = {"neons": NEONS, "burner": BURNER, "slope": SLOPE}
MODES = "normal", "paused-a"
BLOCKS = {"VRAM": 65536, "CGRAM": 512, "OAM": 544, "low": 8192, "queues": 8192}
# Keep the common callback names unchanged to verify both archived observers.
OBSERVER = r"""
local streams={}
for _,name in ipairs({"VRAM","CGRAM","OAM","low","queues"}) do
 streams[name]=assert(io.open(out..name..".bin","wb"))
end
local function store(target,domain,n)
 local a=memory.read_bytes_as_array(0,n,domain)
 local first=a[0]~=nil and 0 or 1
 for p=first,n+first-1,256 do
  streams[target]:write(string.char(table.unpack(a,p,math.min(p+255,n+first-1))))
 end
end
local calls=assert(io.open(out.."calls.csv","w"))
local ports=assert(io.open(out.."ports.csv","w"))
local frame=0
local function hook(site)
 local id=event.on_bus_exec(function()
  local r=emu.getregisters()
  calls:write(table.concat({frame,site,emu.totalexecutedcycles(),r.X,b(0x9CC),b(0xE4)},","),"\n")
  if site==0xD36D then store("queues","WRAM",8192) end
 end,site,"Neons submission "..site,"System Bus")
 assert(id and #id>1)
end
for _,site in ipairs({0xD36D,0xD42A,0xD29D,0x8105,0xCEA4}) do hook(site) end
for _,base in ipairs({0,0x60000}) do
 for _,reg in ipairs({0x2100,0x2101,0x2105,0x2107,0x2108,0x2109,0x210B,0x210C,0x2123,0x2124,0x2125,
                      0x212C,0x212D,0x212E,0x212F,0x2130,0x2131,0x420C}) do
  local bus=base+reg
  local id=event.on_bus_write(function(at,value)
   local r=emu.getregisters()
   ports:write(table.concat({frame,at,value%256,r.PC,b(0x9CC),r.V,r.H},","),"\n")
  end,bus,"Neons display port "..bus,"System Bus")
  assert(id and #id>1)
 end
end
local function observe()
 store("low","WRAM",8192)
 store("VRAM","VRAM",65536)
 store("CGRAM","CGRAM",512)
 store("OAM","OAM",544)
end
"""


def script(folder, mode, series=NEONS):
    text = audit.through_last_input(audit.render(folder, "X2", mode))
    for old, new in (("local LAST = 60", f"local LAST = {series.inputs}"),
                     ("local function sample(i)", OBSERVER+"local function sample(i)"),
                     (" file:write(i)", " observe()\n file:write(i)"),
                     (" emu.frameadvance()", " frame=i\n emu.frameadvance()"),
                     ("\nlog:close()", "\nfor _,stream in pairs(streams) do stream:close() end\n"
                                      "calls:close()\nports:close()\nlog:close()")):
        require(text.count(old) == 1, "Review the shared display guards")
        text = text.replace(old, new)
    return text


def check_inputs(movie, rom, firmware, series=NEONS):
    ref = next(r for r in references() if r["game"] == "x2" and r["movie"] == series.movie)
    require(audit.digest(movie) == ref["movie_sha256"] and ref["inputs"] == series.inputs and
            audit.inspect(movie, rom, firmware) == ("X2", series.inputs), "Different movie or hardware")


def capture(folder, emulator, movies, rom, firmware, series=NEONS):
    movie = movies / series.movie
    check_inputs(movie, rom, firmware, series)
    require(not folder.exists() and disk_usage(folder.parent).free >= 768 * 2**20,
            "Use a fresh private directory with 768 MiB available")
    folder.mkdir(mode=0o700)
    for mode in MODES:
        path = folder / mode
        print("Starting", mode, flush=True)
        audit.capture(path, emulator, movie, rom, firmware, "X2", mode, 600,
                      script_text=script(path, mode, series))
        print("Complete", mode, audit.playback_checks(path, mode, "X2"), flush=True)


def verify(folder, series=NEONS):
    runs = []
    for mode in MODES:
        path = folder / mode
        check_inputs(path / "recording.bk2", path / "source.sfc", path / "emulator/Firmware/SNES_cx4.rom", series)
        require((path / "read.lua").read_text(encoding="utf-8") == script(path, mode, series), "Unexpected observer")
        runs.append(audit.read_run(path, mode, "X2", series.inputs, visits=series.inputs+1))
    normal, paused = runs
    audit.compare(normal, paused, "paused")
    require(set(normal["dimensions"]) == {(256, 224)}, "Unexpected native picture size")
    for name in (*[s+".bin" for s in BLOCKS], "ports.csv", "calls.csv"):
        require(audit.digest(folder / MODES[0] / name) == audit.digest(folder / MODES[1] / name),
                f"Different {name} between normal and paused playback")
    for name, size in BLOCKS.items():
        if name == "queues":
            continue
        path = folder / MODES[0] / (name+".bin")
        require(path.stat().st_size == size*(series.inputs+1), f"Truncated {name}")
        if name == "low":
            continue
        column = normal["fields"].index(f"{name}:{size}")
        with path.open("rb") as stream:
            for n, row in enumerate(normal["rows"]):
                require(sha256(stream.read(size)).hexdigest().upper() == row[column].upper(),
                        f"Wrong {name} at display {n}")
    return normal


def rgb24_index(path, series=NEONS):
    """One unscaled RGB24 SHA-256 per displayed frame, no cropping or offsets."""
    from PIL import Image

    result = bytearray()
    for t in range(series.inputs+1):
        with Image.open(path / f"native-{t}.png") as image:
            require(image.mode == "RGB" and image.size == (256, 224), f"Non-native display {t}")
            result.extend(sha256(image.tobytes()).digest())
    return bytes(result)


def video_registers(row, admitted):
    """Validate every observed PPU register before using the last brightness."""
    setup = [(0x420C, 0), (0x2105, 9), (0x2130, 0), (0x2131, 0),
             (0x2123, 0), (0x2124, 0), (0x2125, 2), (0x2109, 10),
             (0x210C, 0), (0x420C, 0)] if admitted else []
    require(len(row) == 4+len(setup), "Incomplete display register writes")
    level = row[-3][1]
    require(0 <= level <= 15 and
            row == [(0x2100, 128), *setup, (0x2100, level), (0x212C, 23), (0x212D, 0)],
            "Unexpected X2 display mode")
    return level


def command(image, w, rows):
    from linux_x2_pararoid_order import ordered, u16
    from native_obj_order import project, Submission

    require(len(w) == 8192 and w[0xE4] == 16 and max(w[0xE8:0xEE]) <= 32, "Unexpected HUD or queues")
    queues = [(0x700+64*k, u16(w, 0x700+64*k+2*i))
              for k, count in enumerate(w[0xE8:0xEE]) for i in range(count)]
    slots = ordered(w, queues)
    require(len(slots) <= 64 and all(0 < s < len(w)-24 for s in slots), "Invalid actor slot")
    require([pc for pc, *_ in rows] == [0xD36D]+[0xD42A]*len(slots)+[0xD29D] and
            tuple(x for _, x, _, _ in rows[1:-1]) == slots and
            all(clock == w[0x9CC] and reserved == 16 for _, _, clock, reserved in rows),
            "Unexpected command order")
    records = [Submission(s, i, u16(w, s+5), u16(w, s+8), w[s+17], w[s+22], w[s+23], w[s+24])
               for i, s in enumerate(slots)]
    return project("X2", image, records, (u16(w, 0x1E5D), u16(w, 0x1E60)), w[0xE4])


def check_fetch_limit(path, t, entries, rejected, registers):
    """Compare the complete clipped lines and count colors lost to the 34-column limit."""
    from linux_x2_pararoid_order import Plane, coverage, pixels, rgb5
    from native_obj_order import mode1_winner

    def read(name):
        size = BLOCKS[name]
        with (path / (name + ".bin")).open("rb") as stream:
            stream.seek(size * t)
            data = stream.read(size)
            require(len(data) == size, f"Missing {name} at {t}")
            return data

    require(registers[0xB4] == 15, "Clipping control needs full brightness")
    plane = Plane(registers, read("VRAM"), read("CGRAM"))
    points, cut = coverage(entries, plane.vram, rejected)
    changed = 0

    def color(obj, layers):
        flags = {k: bool(word & 0x2000) for k, (word, _) in layers.items()}
        win = mode1_winner(9, None if not obj else entries[obj[0][0]], flags)
        if win == "backdrop":
            return plane.palette[0]
        if win.startswith("OBJ"):
            return plane.palette[obj[0][1]]
        return layers[int(win[2])][1]

    with pixels(path, t) as screen:
        for y in rejected:
            for x in range(256):
                layers = plane.layers(x, y)
                kept = points.get((x, y))
                shown = color(kept, layers)
                require(rgb5(screen.getpixel((x, y))) == shown, f"Clipped line differs at {t}: ({x},{y})")
                lost = cut.get((x, y))
                if lost and (not kept or lost[0][0] < kept[0][0]):
                    changed += color(lost, layers) != shown
    return changed


def presentation(path, series=NEONS, *, on_command=None):
    """Follow actual submissions across the posted waits and compare accepted slots."""
    from linux_x2_pararoid_order import fetch_rows
    from native_obj_order import unpack

    calls, ports = defaultdict(list), defaultdict(list)
    with (path / "calls.csv").open(newline="") as stream:
        for row in csv.reader(stream):
            t, pc, _, x, clock, reserved = map(int, row)
            require(1 <= t <= series.inputs, "Call beyond the movie")
            calls[t].append((pc, x, clock, reserved))
    with (path / "ports.csv").open(newline="") as stream:
        for row in csv.reader(stream):
            t, bus, value, *_ = map(int, row)
            require(1 <= t <= series.inputs, "Port beyond the movie")
            ports[t].append((bus & 0xFFFF, value))
    image = (path / "source.sfc").read_bytes()
    oam, low = [(path / name).read_bytes() for name in ("OAM.bin", "low.bin")]
    require(len(oam) == (series.inputs+1)*544 and len(low) == (series.inputs+1)*8192, "Incomplete display stream")
    last, registers = oam[:544], low[:8192]
    # $7E:232B loads $B4 into INIDISP. A suspended game may already be lit.
    views = sha256(registers[0xB5:0xBD]+registers[0xB4:0xB5])
    clipped = {}
    pending = None
    posted = players = submits = records = accepted = displayed = objects = tiles = 0
    with (path / "queues.bin").open("rb") as stream:
        for t in range(1, series.inputs+1):
            rows = calls[t]
            admitted = bool(rows and rows[0][0] == 0x8105)
            table = oam[544*t:544*(t+1)]
            entries = unpack(table)
            if admitted:
                rows = rows[1:]
                if pending is None:
                    require(posted == 0 and table == last, "Unexplained initial upload")
                else:
                    require(all(p.entry == entries[p.entry.slot] for p in pending) and
                            all(e.y == 240 for e in entries[16+len(pending):]), f"Wrong OBJ at {t}")
                    displayed += 1
                    pending = None
                registers = low[8192*(t-1):8192*t]
                posted += 1
            else:
                require(table == last, f"OAM changed on a denied post {t}")
            level = video_registers(ports[t], admitted)
            views.update(registers[0xB5:0xBD]+bytes([level]))
            if level:
                count, columns, rejected = fetch_rows(entries)
                if rejected:
                    changed = check_fetch_limit(path, t, entries, rejected, registers)
                    clipped[t] = rejected, changed
                objects, tiles = max(objects, count), max(tiles, columns)
            if rows and rows[0][0] == 0xCEA4:
                rows = rows[1:]
                players += 1
            if rows:
                require(pending is None, f"Overwritten pending command at {t}")
                pending = command(image, stream.read(8192), rows)
                if on_command is not None:
                    on_command(t, tuple(row[1] for row in rows[1:-1]))
                submits += 1
                records += len(rows)-2
                accepted += len(pending)
            last = table
        require(not stream.read(1) and pending is not None, "Unexplained queue tail")
    return dict(posts=posted, players=players, commands=submits, records=records,
                parts=accepted, uploads=displayed, max_objects=objects, max_tiles=tiles,
                oam=sha256(oam).hexdigest(), views=views.hexdigest(), **({"clipped": clipped} if clipped else {}))


def analyze(folder, *, series=NEONS, write=False):
    normal = verify(folder, series)
    path = folder / MODES[0]
    result = presentation(path, series)
    index = rgb24_index(path, series)
    target = folder / "rgb24.sha256"
    require(not target.is_symlink(), "Do not follow an RGB index symlink")
    if target.exists():
        require(target.read_bytes() == index, "RGB24 index differs from native screens")
    elif write:
        with target.open("xb") as stream:
            stream.write(index)
    return dict(displays=len(normal["rows"]), rgb24=sha256(index).hexdigest(), **result)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    for name in ("emulator", "movies", "rom", "cx4"):
        parser.add_argument("--"+name, type=Path)
    parser.add_argument("--movie", choices=MOVIES, default="neons")
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--index", action="store_true", help="Store missing binary RGB24 hashes privately")
    args = parser.parse_args()
    series = MOVIES[args.movie]
    folder = private(args.output)
    if args.capture:
        require(all((args.emulator, args.movies, args.rom, args.cx4)), "Supply all private inputs")
        capture(folder, args.emulator, args.movies, args.rom, args.cx4, series)
    print(analyze(folder, series=series, write=args.capture or args.index))


if __name__ == "__main__":
    main()
