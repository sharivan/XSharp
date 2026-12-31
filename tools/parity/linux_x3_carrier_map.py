"""B355. Collect only the last missing display bank after the earlier trail capture."""
import argparse
from hashlib import sha256
from pathlib import Path

import linux_x3_aircraft as aircraft
from linux_movie_audit import require
from linux_x2_water import private


PAGE = "4A832AEB22832C46464A2A10CE69D4BFCABF1276B0D767E168C3A535A07BFC82"
FILE = f"map-{PAGE}.bin"


def script(folder):
    original = aircraft.script(folder, False)
    first = original.index(" local function display(n)")
    last = original.index(" display(0)")
    extra = f''' local function display(n)
  if n==2422 then store("map-{PAGE}","VRAM",0,65536) end
 end
'''
    lua = (original[:first] + extra + original[last:]).replace(
        f"for n=1,{aircraft.LAST} do", "for n=1,2422 do").replace(
        f"if n=={aircraft.FIRST} then register()end", "")
    require("for n=1,2422 do" in lua and "then register()" not in lua, "Changed cold start")
    return lua


def capture(folder, emulator, rom, cx4, timeout=3600):
    root = private(folder)
    require(not root.exists() and emulator.name == "EmuHawk.exe" and timeout > 0, "New private Linux capture")
    aircraft.check_inputs("X3", rom, cx4)
    root.parent.mkdir(mode=0o700, parents=True, exist_ok=True)
    aircraft.audit.capture(root, emulator, None, rom, cx4, "X3", "normal", timeout,
                           script_text=script(root), x11_shm=False)
    warnings = aircraft.audit.playback_checks(root, "normal", "X3")
    require(sha256((root/FILE).read_bytes()).hexdigest().upper() == PAGE, "Different final VRAM")
    return warnings


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("folder", "emulator", "rom", "cx4"):
        parser.add_argument(name, type=Path)
    parser.add_argument("--timeout", type=int, default=3600)
    print(capture(**vars(parser.parse_args())))
