"""Inspect the live X2 camera, beam, graphics decoder and player state at each neutral decision."""
import argparse
from pathlib import Path
from hashlib import sha256

import linux_movie_audit as audit
from linux_movie_audit import require
from linux_probe_series import check_inputs, private
import linux_x2_pause_rooms as rooms


def render(folder):
    # Retain the same pad entry and neutral input used to locate the Start
    # forks. Omit their separate restores and log the scheduler latches.
    script = rooms.render(folder)
    for before, after in (
        ("for point=2,9 do", "for _,point in ipairs({4,5,7,8}) do"),
        ("for pass=1,2 do", "for pass=1,1 do"),
        ("cy,rng,id", "cy,rng,id,clock,slot,decoder,units,action,subaction,vy,pose,floor,slot1,id1,mode1,step1,x1,slot2,id2,mode2,step2,x2"),
        ("b(body()+10)", "b(body()+10),b(0x9CC),b(0x40),b(0xF5),b(0x1F38),"
                         "b(0x9DA),b(0x9DB),w(0x9F4),b(0x9EF),b(0xA03),"
                         "b(0xD58),b(0xD62),b(0xD59),b(0xD5A),w(0xD5D),"
                         "b(0xD98),b(0xDA2),b(0xD99),b(0xD9A),w(0xD9D)"),
    ):
        require(script.count(before) == 1, "Review the shared rematch control")
        script = script.replace(before, after)
    return script


def record(folder, emulator, rom, firmware):
    check_inputs("X2", rom, firmware)
    audit.capture(folder, emulator, None, rom, firmware, "X2", "normal", 450, script_text=render(folder), x11_shm=False)


def check(rows, controls):
    neutral = [r for r in controls if r["branch"] == -1 and r["room"] in (4, 5, 7, 8)]
    require(len(rows) == len(neutral) and all(all(actual[k] == value for k, value in ref.items())
            for actual, ref in zip(rows, neutral)), "The added probes changed a neutral route")
    def visits(point):
        return [r for r in rows if r["room"] == point and r["visit"] >= 0]
    crab, stag, snail, ostrich = map(visits, (4, 5, 7, 8))
    require((crab[0]["action"], crab[1]["action"], crab[0]["xlock"]) == (34, 30, 128),
            "Wrong Crab takeover")
    require([(r["action"], r["subaction"], r["xlock"]) for r in stag[63:66]] ==
            [(34, 4, 0), (0, 0, 128), (30, 4, 128)], "Wrong Stag takeover")
    require(all(r["clock"] == (200 + r["visit"]) & 255 for r in snail), "Wrong Snail clock")
    require([r["slot"] for r in snail] == [1] + [2] * 42 + [0] * (len(snail)-43) and
            not snail[17]["decoder"] and snail[42]["sub"] == 2 and snail[43]["sub"] == 4,
            "Slot one and the decoder are separate")
    require([(r["action"], r["subaction"], r["vy"], r["floor"] & 4, r["xlock"])
             for r in ostrich[30:33]] == [(34, 4, 0xF800, 0, 0), (0, 0, 0xF800, 4, 0), (0, 2, 0, 4, 128)],
            "Ostrich needs idle with previous contact")
    require([(r["mode1"], r["x1"]) for r in ostrich[33:35]] == [(4, 1408), (4, 1546)]
            and [(r["slot1"], r["mode2"], r["x2"]) for r in ostrich[122:126]] ==
            [(1, 2, 1722), (1, 2, 1714), (1, 2, 1714), (0, 2, 1714)] and
            [(r["slot2"], r["step"]) for r in ostrich[205:207]] == [(0, 2), (0, 4)],
            "Wrong projection transfer")


def compare(left, right, reference):
    require(len({left.resolve(), right.resolve(), reference.resolve()}) == 3, "Use distinct captures")
    observations, first = rooms.read(left, render)
    other, second = rooms.read(right, render)
    raw = (left / "rooms.csv").read_bytes()
    require(observations == other and raw == (right / "rooms.csv").read_bytes(), "Different observations")
    controls, _ = rooms.read(reference)
    rooms.check(controls)
    check(observations, controls)
    return len(observations), sha256(raw).hexdigest(), first, second


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("reference", type=Path)
    parser.add_argument("folders", type=Path, nargs=2)
    for name in ("emulator", "rom", "cx4"):
        parser.add_argument("--" + name, type=Path)
    args = parser.parse_args()
    paths = tuple(private(folder) for folder in args.folders)
    if args.emulator or args.rom or args.cx4:
        require(args.emulator and args.rom and args.cx4 and paths[0] != paths[1]
                and not any(path.exists() for path in paths), "Use two fresh folders and all three inputs")
        for folder in paths:
            record(folder, args.emulator.resolve(), args.rom.resolve(), args.cx4.resolve())
    print(compare(*paths, private(args.reference)))
