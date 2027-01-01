"""Private video observations of X3 Frost Shield. Keep all binary output outside Git."""
import argparse
from pathlib import Path

import linux_movie_audit as audit
from linux_wram_reference import references
from linux_movie_audit import digest, require

MOVIE = "Frost Shield.bk2"
LAST = 5515
# Preceding, published and following frames around the queued sprite records.
TASKS = (*range(1129, 1177), 2760, 3137, 3508, 3819, 4573, 5294)
SCREENS = sorted({t + i for t in TASKS for i in range(-1, 5)})


def script(folder, mode):
    text = audit.through_last_input(audit.render(folder, "X3", mode, inputs=LAST))
    screen = ' client.screenshot(out.."native-"..i..".png")'
    require(text.count(screen) == 1, "Review the shared observer")
    selected = ",".join(f"[{i}]=true" for i in SCREENS)
    return text.replace("local function sample(i)", "local wanted={" + selected + "}\nlocal function sample(i)").replace(
        screen, ''' client.screenshot(out.."native-"..i..".png")
 if wanted[i] then
  local raw=assert(io.open(out.."video-"..i..".bin","wb"))
  for _,name in ipairs({"OAM","CGRAM","VRAM"}) do
   for at=0,present[name]-1,1024 do
    local n=math.min(1024,present[name]-at)
    local data=memory.read_bytes_as_array(at,n,name)
    local first=data[0]~=nil and 0 or 1
    local pixels={}
    for j=first,first+n-1 do pixels[#pixels+1]=string.char(data[j]) end
    raw:write(table.concat(pixels))
   end
  end
  raw:close()
 end''')


def collect(root, mode, emulator, movies, rom, cx4):
    require(not any((p / ".git").exists() for p in (root, *root.parents)), "Choose a private output directory")
    movie = movies / MOVIE
    ref = next(r for r in references() if r["movie"] == MOVIE)
    sources = (emulator, movie, rom, cx4)
    before = list(map(digest, sources))
    require(before[1] == ref["movie_sha256"] and audit.inspect(movie, rom, cx4) == ("X3", LAST),
            "Unexpected movie or hardware")
    root.mkdir(mode=0o700, parents=True, exist_ok=True)
    folder = root / mode
    try:
        audit.capture(folder, emulator, movie, rom, cx4, "X3", mode, 900,
                      script_text=script(folder, mode), x11_shm=False)
    finally:
        require(before == list(map(digest, sources)), "Capture changed a source")
    print(mode, audit.playback_checks(folder, mode, "X3"))


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("output", "emulator", "movies", "rom", "cx4"):
        parser.add_argument("--" + name, required=True, type=Path)
    parser.add_argument("--mode", choices=("normal", "paused-a"), required=True)
    args = parser.parse_args()
    collect(args.output.resolve(), args.mode, args.emulator, args.movies, args.rom, args.cx4)
