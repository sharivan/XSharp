"""B355. Private extra observer for the X3 aircraft small-pool producers."""
import argparse
from pathlib import Path
import sys

import linux_x3_aircraft as flight
from linux_movie_audit import require


LAST = 2418
SITES = (0x07FD20, 0x07FD33, 0x07FDD3, 0x07FD36, 0x07BBF4, 0x07BC2C, 0x07C42E,
         0x04D6FB, 0x04D6AE, 0x04D6DE, 0x02D859, 0x02D8C1, 0x02F414)
EXTRA = r"""
local trail=assert(io.open(out.."trails.csv","w"))
trail:write("frame,site,tick,logic,divider,rng,caller,d,a,x,y,p,slot,id,wx,wy,vx,vy,attr,group,pose,queue,camx,camy,w0,w2,w4,w6,w8,biascb,attrcb,player,mode\n")
local function inspect(site)
 local r=emu.getregisters()
 local sp=r.S or r.SP
 local caller=u(sp+1)+65536*b(sp+3)+1
 local slot=r.D
 if site==0x07FDD3 or site==0x04D6DE or site==0x02D8C1 then slot=r.X end
 if slot>0x1FE0 then slot=0 end
 local row={emu.framecount()+1,site,emu.totalexecutedcycles(),b(0x9CB),b(0x9CC),u(0x9D6),
  caller,r.D,r.A,r.X,r.Y,r.P,slot,u(slot+10),u(slot+5),u(slot+8),u(slot+26),u(slot+28),
  b(slot+17),b(slot+22),b(slot+23),b(slot+18),u(0x1E5D),u(0x1E60),
  u(0),u(2),u(4),u(6),u(8),b(0x182CB),b(0x183CB),b(0x09E9),b(0x1F5D)}
 trail:write(table.concat(row,","),"\n")
end
local function register()
for _,site in ipairs({@SITES@}) do
 local id=event.on_bus_exec(function() inspect(site) end,site,"Flight "..site,"System Bus")
 assert(id and id~="")
end
"""


def script(folder, *, paused=False):
    base = flight.script(folder)
    observer = EXTRA.replace("@SITES@", ",".join(map(hex, SITES)))
    ports = ",".join(map(hex, flight.REGS))
    for before, after in (
        (ports, ports+",0x2111,0x2112"),
        ("local function register()", observer),
        (f"for n=1,{flight.LAST} do", f"for n=1,{LAST} do"),
        ("   if n%32==0 then", '''   store(n.."-LOW","WRAM",0,8192)
   store("map-"..memory.hash_region(0,65536,"VRAM"),"VRAM",0,65536)
   if n%32==0 then trail:flush()'''),
        (" events:close()", " trail:close()\n events:close()"),
    ):
        require(base.count(before) == 1, "Review the original flight observer before recording")
        base = base.replace(before, after)
    if paused:
        before = "  emu.frameadvance()\n  assert(emu.framecount()==n and not client.ispaused())"
        require(base.count(before) == 1, "Review the advance boundaries")
        base = base.replace(" client.unpause()\n for n=1,", " for n=1,").replace(before,
            "  client.unpause()\n  emu.frameadvance()\n  client.pause()\n"
            "  assert(emu.framecount()==n and client.ispaused())")
    return base


def capture(folder, emulator, rom, cx4, timeout, *, paused=False):
    root = flight.private(folder)
    require(not root.exists() and sys.platform == "linux" and emulator.name == "EmuHawk.exe" and timeout > 0,
            "Use a new private folder and the Linux BizHawk build")
    flight.check_inputs("X3", rom, cx4)
    root.parent.mkdir(mode=0o700, parents=True, exist_ok=True)
    flight.audit.capture(root, emulator, None, rom, cx4, "X3", "normal", timeout,
                         script_text=script(root, paused=paused), x11_shm=False)
    return flight.audit.playback_checks(root, "paused" if paused else "normal", "X3")


def compare_paused(folder, other):
    """Compare each display, five domain hashes and all trace payloads to the paused run."""
    from PIL import Image

    folder = flight.private(folder)
    other = flight.private(other)
    require(other != folder, "Paired runs must have separate outputs")
    flight.audit.playback_checks(other, "paused", "X3")
    require((other / "read.lua").read_text(encoding="utf-8") == script(other, paused=True),
            "Different paused observer")
    require(not (other / "recording.bk2").exists(), "Unexpected movie input")
    for name in ("source.sfc", "emulator/EmuHawk.exe", "emulator/dll/bsnes.wbx.zst",
                 "emulator/Firmware/SNES_cx4.rom", "domains.csv", "states.csv", "events.csv", "trails.csv"):
        require(flight.audit.digest(folder / name) == flight.audit.digest(other / name),
                f"Paused input, memory or timing mismatch in {name}")
    payloads = {p.name for p in folder.glob("*.bin")}
    require(payloads == {p.name for p in other.glob("*.bin")}, "Different paused payload list")
    for name in payloads:
        require((folder / name).read_bytes() == (other / name).read_bytes(), f"Different paused data in {name}")
    for t in range(LAST+1):
        name = f"native-{t}.png"
        with Image.open(folder / name) as a, Image.open(other / name) as b:
            require(a.size == b.size == (256, 224) and
                    a.convert("RGB").tobytes() == b.convert("RGB").tobytes(),
                    f"Different paused display {t}")
    return LAST+1


def receipt(base):
    """Verify the complete observer run against the previously recorded neutral control."""
    import csv
    from hashlib import sha256
    from PIL import Image
    from linux_x3_contact_mirror import manifest

    root = flight.private(base)
    normal = flight.receipt(root / "normal")
    folder = root / "trails"
    portable = folder / "emulator"
    flight.check_inputs("X3", folder / "source.sfc", portable / "Firmware/SNES_cx4.rom")
    require(not (folder / "recording.bk2").exists() and
            (folder / "read.lua").read_text(encoding="utf-8") == script(folder), "Different observer or inputs")
    ref = manifest()
    require(flight.audit.digest(portable / "EmuHawk.exe") == ref["emuhawkSha256"] and
            flight.audit.digest(portable / "dll/bsnes.wbx.zst") == ref["waterboxFileSha256"], "Different build")
    warnings = flight.audit.playback_checks(folder, "normal", "X3")

    def table(name):
        with (folder/name).open(encoding="utf-8", newline="") as stream:
            return list(csv.DictReader(stream))

    domains, states = table("domains.csv"), table("states.csv")
    require(domains == normal["domains"][:LAST+1] and states == normal["states"][:LAST+1-flight.FIRST],
            "A memory domain or flight state differs on the observed prefix")
    raw = (folder / "events.csv").read_bytes()
    header, *body = raw.splitlines(keepends=True)
    common = header+b"".join(line for line in body if int(line.split(b",", 2)[1]) & 65535 not in (0x2111, 0x2112))
    reference = (root / "normal/events.csv").read_bytes().splitlines(keepends=True)
    expected = reference[0]+b"".join(line for line in reference[1:] if int(line.split(b",", 1)[0]) <= LAST)
    require(raw.endswith(b"\n") and common == expected,
            "Check callback and command order in the observer")
    pictures, work = sha256(), sha256()
    unique, maps = set(), {}
    for t in range(LAST+1):
        def rgb(path):
            with Image.open(path / f"native-{t}.png") as picture:
                require(picture.size == (256, 224), "Different screenshot size")
                return picture.convert("RGB").tobytes()

        current = rgb(folder)
        require(current == rgb(root / "normal"), f"Different displayed image {t}")
        pictures.update(current)
        if t < flight.FIRST:
            continue
        key = states[t-flight.FIRST]["vram"]
        if key not in unique:
            require(flight.audit.digest(folder / f"obj-{key}.bin") == key, f"Different OBJ bank at {t}")
            unique.add(key)
        full = domains[t]["VRAM"]
        if full not in maps:
            vram = (folder / f"map-{full}.bin").read_bytes()
            require(len(vram) == 65536 and sha256(vram).hexdigest().upper() == full, f"Different VRAM {t}")
            maps[full] = sha256(vram[0xC000:]).hexdigest().upper()
        require(maps[full] == key, f"OBJ on a different VRAM page at {t}")
        for domain in ("CGRAM", "OAM"):
            require(flight.audit.digest(folder / f"{t}-{domain}.bin") == domains[t][domain],
                    f"Different {domain} at {t}")
        low = (folder / f"{t}-LOW.bin").read_bytes()
        require(len(low) == 8192 and low[0x9CC] == int(states[t-flight.FIRST]["tick"]),
                f"Different CPU clock at {t}")
        work.update(low)
    rows = [{key: int(value) for key, value in row.items()} for row in table("trails.csv")]
    require(all(r["site"] in SITES and flight.FIRST <= r["frame"] <= LAST for r in rows)
            and all(a["tick"] < b["tick"] for a, b in zip(rows, rows[1:])), "Unexpected hook sequence")
    return dict(frames=LAST+1, states=states, domains=domains, rows=rows, warnings=warnings, rgb=pictures.hexdigest(),
                low=work.hexdigest(), events=flight.audit.digest(folder / "trails.csv").lower())


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("folder", "emulator", "rom", "cx4"):
        parser.add_argument(key, type=Path)
    parser.add_argument("--timeout", type=int, default=3600)
    parser.add_argument("--paused", action="store_true", help="Pause after each frame before reading the display")
    print(capture(**vars(parser.parse_args())))
