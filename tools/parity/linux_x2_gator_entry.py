"""B404. Compare the controlled stage-12 preload with the earlier late selection.

The late observation in linux_x2_gator_flash remains an independent negative
control. Counts refer to each run's own display counter, without shifting RGB.
"""
import argparse
from collections import Counter
from hashlib import sha256
import json
from pathlib import Path
from struct import unpack

import linux_x2_gator_flash as flash
from linux_probe_series import check_inputs, private
from native_x2_gator_flash import require

START = 2546
SAMPLES = (1310, 2600, 2761)
REPORT = Path(__file__).resolve().parents[2] / "docs/parity/cloud-reviews/b404-gator-entry.json"
OBSERVE = """  if room==9 then capture() end
  if n%60==0 then log:flush() end
  if n==1310 or n==2600 or n==2761 then
   client.screenshot(out.."native-"..n..".png")
   local f=assert(io.open(out.."tile-"..n..".bin","wb"))
   for j=0,65535,128 do
      local v=memory.read_bytes_as_array(j,128,"VRAM")
      local i=v[0]~=nil and 0 or 1
      f:write(string.char(table.unpack(v,i,i+127)))
   end
   f:close()
  end"""


def script(root, name):
    text = flash.script(root, name)
    if name == "g3":
        return (text.replace("0x00979A", "0x009761")
                .replace("{0x979A,", "{0x9761,0x9769,0x979A,")
                .replace("assert(emu.framecount()==1148)", "assert(emu.framecount()==1100 and b(0x1FAD)==0)")
                .replace("  if room==9 then capture() end", OBSERVE))
    return text.replace("==2575", "==2545").replace("2576,3420", "2546,3390")


def record(root, emulator, rom, cx4):
    check_inputs("X2", rom, cx4)
    root.mkdir(mode=0o700)
    for name in flash.RUNS:
        flash.audit.capture(root/name, emulator, None, rom, cx4, "X2", "normal", 480,
                            script_text=script(root, name), x11_shm=name != "bus2")


def characters(image):
    import native_stage_jobs as jobs
    import native_resource_streams as streams

    report = jobs.catalogue("X2", image)
    job = report["stages"][12]
    require((job["selector"], job["resource"]) == ("1C", "6C"), "Different stage 12 descriptor")
    _, queue = jobs.probe(image, report, 0x1C, deferred=False)
    require(len(queue) == 1 and unpack("<BHHHB", queue[0]) == (128, 0x1100, 12288, 0, 127), "Different DMA")
    p, _ = streams.probe("X2", image, 0x6C)
    return bytes(p.byte(0x7F0000 + i) for i in range(12288))


def check_patterns(data, expected):
    require(len(expected) == 12288 and len(data) == 65536 and data[0x2200:0x5200] == expected,
            "Stage 12 patterns missing from VRAM")


def verify(root):
    results = {}
    base = root/"normal"
    for name in flash.RUNS:
        folder = root/name
        require((folder/"read.lua").read_text(encoding="utf-8") == script(root, name), "Observer changed")
        check_inputs("X2", folder/"source.sfc", folder/"emulator/Firmware/SNES_cx4.rom")
        results[name] = flash.audit.playback_checks(folder, "normal", "X2")
        require(results[name]["waterboxHashMismatch"] == 0, "Changed worker memory")
        if name != "g3":
            for filename in flash.HASHES:
                data = (folder/filename).read_bytes()
                require(data == (base/filename).read_bytes(), f"Different {name} {filename}")
                if filename in flash.SIZES:
                    require(len(data) == flash.COUNT*flash.SIZES[filename], "Truncated memory")
    g3 = root/"g3"
    marks = (g3/"marks.csv").read_text().splitlines()
    require(marks[0].startswith("1100,0,009761,") and marks[1].startswith("1100,0,009769,0,284,")
            and marks[2].startswith("1119,0,00979A,"), "Stage selector was late")
    expected = characters((g3/"source.sfc").read_bytes())
    for n in SAMPLES:
        check_patterns((g3/f"tile-{n}.bin").read_bytes(), expected)
    low = (base/"low.bin").read_bytes()
    require(set(low[0x1FAD::8192]) == {12} and set(low[0x1FAE::8192]) == {3}, "Wrong stage")
    work, shown, waits = flash.check_values(low, (base/"cgram.bin").read_bytes(), start=START)
    rows = flash.read_rows(root/"bus2/nmi.csv")
    flash.check_publication(rows, work, shown, start=START)
    white = [[a, b] for a, b, color in flash.timings(shown, start=START) if color == (32767,)*3]
    index = bytearray()
    mask = Counter()
    rgb = sha256()
    for n, colors in enumerate(shown, START):
        frame = flash.read_rgb(base, n)
        require(frame == flash.read_rgb(root/"paused", n), f"Paused display {n}")
        delta = flash.affected(frame, flash.read_rgb(root/"no_oil", n), colors)
        require(bool(delta), f"No visible oil at {n}")
        mask.update(delta)
        index.extend(sha256(frame).digest())
        rgb.update(frame)
    require(rgb.hexdigest() != flash.RGB and mask != flash.PIXELS, "Lost the negative control")
    files = ["g3/marks.csv", "g3/calls.csv", "bus2/nmi.csv", *("normal/"+f for f in flash.HASHES)]
    return dict(core="BSNESv115+", warnings=results, stage=12, selector=28, resource=108,
                patternBytes=len(expected), patternSha256=sha256(expected).hexdigest(), patternDisplays=list(SAMPLES),
                firstDisplay=START, displays=len(index)//32, rgb24Index=sha256(index).hexdigest(),
                rgb24=rgb.hexdigest(), transfers=sum(r["pc"] == "7E2093" for r in rows),
                changes=len(waits), firstTransfer=list(waits[0]), lastTransfer=list(waits[-1]), white=white,
                bg3Pixels=sum(mask.values()), byIndex={",".join(map(str, k)): v for k, v in mask.items()},
                files={f: sha256((root/f).read_bytes()).hexdigest() for f in files})


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("private_folder", type=Path)
    for key in ("emulator", "rom", "cx4"):
        parser.add_argument("--"+key, type=Path)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    root = private(args.private_folder)
    if args.emulator or args.rom or args.cx4:
        require(args.emulator and args.rom and args.cx4, "Supply all three inputs")
        record(root, args.emulator.resolve(), args.rom.resolve(), args.cx4.resolve())
    result = verify(root)
    if args.write:
        REPORT.write_text(json.dumps(result, indent=2, sort_keys=True)+"\n", encoding="utf-8")
    require(result == json.loads(REPORT.read_text(encoding="utf-8")), "Different B404 evidence")
    print({key: result[key] for key in ("firstDisplay", "displays", "changes", "bg3Pixels", "rgb24Index")})


if __name__ == "__main__":
    main()
