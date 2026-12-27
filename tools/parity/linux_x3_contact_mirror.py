"""Check X3 vertical contact offsets against the BSNESv115+ comparator in selected private movies."""
import argparse
from collections import Counter
import csv
from hashlib import sha256
import json
from pathlib import Path
import sys

import linux_movie_audit as audit
from linux_movie_audit import digest, require
import linux_wram_reference as wram
from linux_x2_water import private

WINDOWS = {
    "climb": ("C1BBD12A24A9358A47CAF0CC04A63EB63F93CCE5D0CAEBBF18477EFAA48F5B9A", 1363, 284),
    "begin": ("82F2A504C0F3F5857042BAB3B8760D0A5D716940773E90AFA0FED1997BFA1871", 1354, 1104),
    "shield": ("C27E5E86DA25DFAA072368F04FFC2FA726844B8B5B878F1A61A3C78E7611F71C", 5515, 2072),
}
MODES = ("normal", "paused-a")
OBJECT = "slot active phase state id flags x y ptr".split()
COLUMNS = (["frame", "visit", "db", "p", "saved"]+[side+k for side in ("a", "b") for k in OBJECT]+
           "last ret carry yA yB depthX depthY signedX signedY".split())
PC = 0x04CC5C
RETURNS = (0x04CC63, 0x04CC6B, 0x04CD64)
SITES = (PC, 0x04CD20, 0x04CD3A, *RETURNS)
OBSERVER = r"""
local events=assert(io.open(out.."events.csv","w"))
local low=assert(io.open(out.."low.bin","wb"))
events:write("@FIELDS@\n")
local visits,cur,ya,yb=0,nil,-1,-1
local function obj(d)
 return {d,b(d),b(d+1),b(d+2),b(d+10),b(d+17),u(d+5),u(d+8),u(d+32)}
end
local function target(x)
 return x==0xC079 or x==0xD211 or x==0xBDC3 or x==0xD173
end
local function enter()
 local r=emu.getregisters()
 visits=visits+1
 local a,x=r.D&65535,r.X&65535
 if not (a<0x1fe0 and x<0x1fe0 and (target(u(a+32)) or target(u(x+32)))) then return end
 assert(cur==nil and r.PC==0x04CC5C)
 cur={emu.framecount()+1,visits,r.B,r.P,r.Y&65535}
 for _,v in ipairs(obj(a))do cur[#cur+1]=v end
 for _,v in ipairs(obj(x))do cur[#cur+1]=v end
 ya,yb=-1,-1
end
local function watch(pc)
 local id=event.on_bus_exec(function()
  if pc==0x04CC5C then enter() return end
  if cur==nil then return end
  if pc==0x04CD20 then yb=emu.getregister("A")&65535 return end
  if pc==0x04CD3A then ya=emu.getregister("A")&65535 return end
  local tail={emu.framecount()+1,pc,emu.getregister("P")&1,ya,yb,u(4),u(6),u(0),u(2)}
  for _,v in ipairs(tail)do cur[#cur+1]=v end
  events:write(table.concat(cur,","),"\n")
  events:flush()
  cur=nil
 end,pc,"X3 vertical offset","System Bus")
 assert(id and #id>1)
end
for _,pc in ipairs({@PCS@})do watch(pc)end
local function save()
 local s=memory.read_bytes_as_array(0,8192,"WRAM")
 local first=s[0]~=nil and 0 or 1
 for n=0,8191,256 do low:write(string.char(table.unpack(s,first+n,first+n+255)))end
end
"""


def reference(name):
    key, length, last = WINDOWS[name]
    ref, = [v for v in wram.references() if v["movie_sha256"] == key]
    require(ref["inputs"] == length and ref["game"] == "x3" and ref["core"] == audit.CORES["X3"]
            and 60 <= last < length, "Different X3 movie reference")
    return ref


def script(folder, mode, name):
    code = audit.render(private(folder), "X3", mode)
    setup = OBSERVER.replace("@PCS@", ",".join(map(str, SITES))).replace("@FIELDS@", ",".join(COLUMNS))
    for old, new in (("local LAST = 60", f"local LAST = {WINDOWS[name][2]}"),
                     ("local function sample(i)", setup+"local function sample(i)\n save()"),
                     ("\nlog:close()", '\nassert(cur==nil)\nput("calls",visits)\nevents:close()\nlow:close()\nlog:close()')):
        require(code.count(old) == 1, "Review the movie capture template")
        code = code.replace(old, new)
    return code


def capture(base, emulator, movie, rom, cx4, name, timeout=2200):
    require(sys.platform == "linux" and emulator.name == "EmuHawk.exe" and emulator.is_file() and timeout > 0,
            "Expected the BizHawk 2.11 Linux release")
    ref = reference(name)
    require(digest(movie) == ref["movie_sha256"] and audit.inspect(movie, rom, cx4) == ("X3", ref["inputs"]),
            "Wrong movie, cartridge or CX4")
    base = private(base)
    base.mkdir(mode=0o700)
    for mode in MODES:
        folder = base/mode
        audit.capture(folder, emulator, movie, rom, cx4, "X3", mode, timeout,
                      script_text=script(folder, mode, name), x11_shm=False)
        print(name, mode, audit.playback_checks(folder, mode, "X3"), file=sys.stderr, flush=True)


def manifest():
    doc = json.loads((audit.ROOT/"docs/parity/cloud-reviews/linux-wram.json").read_bytes())
    require(doc["core"] == audit.CORES["X3"] and doc["cx4Sha1"] == audit.CX4 and
            doc["romSha1"]["X3"] == audit.REVISIONS["X3"] and doc["bytesPerSample"] == wram.SIZE,
            "Review reference identity")
    return doc


def source(full, ref, index):
    folder = private(full/Path(ref["movie"]).stem)
    want, = [row for row in index["recordings"] if row["movieSha256"] == ref["movie_sha256"]]
    check = wram.check_samples(folder, ref)
    require(check == {k: v for k, v in want.items() if k != "warnings"}, "Different WRAM series")
    return folder/"scene-memory.bin"


def survey(full):
    """Find frame-end candidates. A stale pointer can survive slot reuse."""
    from annotated_routines import load_game, offset
    import struct

    totals = {}
    images = {g: load_game(g) for g in ("X2", "X3")}
    index = manifest()
    groups = (("body", 0x0D18, 0x10D8, 64), ("weapon", 0x10D8, 0x1318, 64),
              ("projectile", 0x1318, 0x1518, 64), ("item", 0x1518, 0x1818, 48))
    slots = [(pool, base) for pool, start, end, step in groups for base in range(start, end, step)]
    addr = struct.Struct("<H")
    for ref in wram.references():
        game = ref["game"].upper()
        row = totals.setdefault(game, dict(movies=0, frames=0, candidates=0, phaseZero=0, records=Counter()))
        row["movies"] += 1
        row["frames"] += ref["inputs"] + 1
        with source(full, ref, index).open("rb") as f:
            for _ in range(ref["inputs"] + 1):
                block = f.read(wram.SIZE)
                for pool, slot in slots:
                    if not block[slot] or not block[slot+17] & 128:
                        continue
                    ptr = addr.unpack_from(block, slot+32)[0]
                    if not 0x8000 <= ptr <= 0xFFFC or not images[game][offset(0x060001 + ptr)]:
                        continue
                    row["candidates"] += 1
                    if not block[slot+1]:
                        row["phaseZero"] += 1
                        continue
                    row["records"][f"{pool} {block[slot+10]:02X} {ptr:04X}"] += 1
    for row in totals.values():
        row["records"] = dict(sorted(row["records"].items()))
    return totals


def to_signed(n, bits):
    return n - (1 << bits) if n >> (bits - 1) else n


TARGET = {0xBDC3: (0x11, 0x0D18), 0xC079: (0x16, 0x0D18), 0xD211: (0x0A, 0x1318), 0xD173: (0x04, 0x1318)}
FIELDS = ("carry", "ret", "yA", "yB", "depthX", "depthY", "signedX", "signedY")


def rows(folder, calls, last):
    previous = 0
    frame = 0
    with (folder/"events.csv").open(encoding="ascii", newline="") as f:
        reader = csv.reader(f)
        require(next(reader) == COLUMNS, "Different contact columns")
        for data in reader:
            require(len(data) == len(COLUMNS), "Missing contact field")
            r = dict(zip(COLUMNS, map(int, data)))
            require(0 <= r["p"] < 256 and 0 <= r["saved"] < 65536 and
                    all(0 <= r[side+k] < (65536 if k in ("slot", "x", "y", "ptr") else 256)
                        for side in ("a", "b") for k in OBJECT), "Out-of-range comparator input")
            require(frame <= r["frame"] == r["last"] <= last and previous < r["visit"] <= calls,
                    "Nonmonotonic frame or visit")
            frame, previous = r["frame"], r["visit"]
            require(r["db"] == 6 and r["p"] & 0x38 == 0x20 and r["ret"] == RETURNS[-1] and
                    r["aptr"] in TARGET and 0x8000 <= r["bptr"] <= 0xFFFC and
                    r["bptr"] not in TARGET and r["bflags"] < 128 and
                    r["carry"] in (0, 1) and r["aactive"] == 1 and r["aphase"] != 0,
                    f"Review changed comparator input at visit {previous}")
            kind, base = TARGET[r["aptr"]]
            end = 0x10D8 if base == 0x0D18 else 0x1518
            require(r["aid"] == kind and r["aslot"] in range(base, end, 64) and
                    (r["bslot"] == 0x09D8 or r["bslot"] in range(0x10D8, 0x1318, 64)),
                    f"Review unexpected actors at visit {previous}")
            yield r


def replay(image, r, clear=False):
    from native_probe import C, Probe

    p = Probe(image, db=r["db"], d=r["aslot"], x=r["bslot"], y=r["saved"], m=8, ix=16, p=r["p"])
    for side in ("a", "b"):
        s = r[side+"slot"]
        for delta, field, size in ((5, "x", 2), (8, "y", 2), (17, "flags", 1), (32, "ptr", 2)):
            value = r[side+field]
            if field == "flags" and side == "a" and clear:
                value &= 127
            p.put(s+delta, value, size)
    # Both loads below belong to one RTL routine. No external calls cross
    # the two observation boundaries. Keep the same stack and direct page.
    p.run(PC, stop=(0x04CD20,))
    ya = yb = -1
    if p.pc == 0x04CD20:
        yb = p.a
        p.run(p.pc, stop=(0x04CD3A,))
        require(p.pc == 0x04CD3A, "Missing oriented receiver displacement")
        ya = p.a
        p.run(p.pc, stop=RETURNS)
    require(p.pc == RETURNS[-1] and p.m == 8 and p.ix == 16 and p.db == 6 and
            (p.s, p.d, p.x, p.y) == (0x1FF, r["aslot"], r["bslot"], r["saved"]),
            f"Unbalanced X3 comparator at visit {r['visit']}")
    return dict(carry=p.p&C, ret=p.pc, yA=ya, yB=yb, depthX=p.word(4), depthY=p.word(6),
                signedX=p.word(0), signedY=p.word(2))


def first_change(row, result):
    return dict(frame=row["frame"], visit=row["visit"], receiver=f"{row['aptr']:04X}",
                peer=f"{row['bptr']:04X}", carry=row["carry"], clearedCarry=result["carry"],
                y=to_signed(row["yA"], 16), clearedY=to_signed(result["yA"], 16),
                contact=to_signed(row["signedY"], 16), clearedContact=to_signed(result["signedY"], 16))


def compare_calls(image, events):
    groups = {}
    changes = Counter()
    horizontal = []
    for r in events:
        tag = f"{r['aptr']:04X}"
        group = groups.setdefault(tag, dict(calls=0, first=r["frame"], last=0, reflected=0,
                                           vertical=0, hits=0, changes=0, changedHits=0, carryChanges=0))
        group["calls"] += 1
        group["last"] = r["frame"]
        group["reflected"] += r["aflags"] >> 7
        group["vertical"] += int(r["yA"] != -1)
        group["hits"] += r["carry"]
        actual = replay(image, r)
        require(all(actual[k] == r[k] for k in FIELDS), f"Different native comparator at visit {r['visit']}")
        if r["aptr"] == 0xD173:
            # Reverse only this receiver's X offset. Preserve the original
            # Y flag and peer to isolate the observed horizontal difference.
            flipped = replay(image, dict(r, aflags=r["aflags"] ^ 0x40))
            horizontal.append((r["ax"]-r["bx"], to_signed(r["depthX"], 16), to_signed(flipped["depthX"], 16),
                               r["carry"], flipped["carry"]))
        other = replay(image, r, True) if r["aflags"] & 128 else actual
        changed = tuple(k for k in FIELDS if actual[k] != other[k])
        if changed:
            changes[",".join(changed)] += 1
            group["changes"] += 1
            group["changedHits"] += r["carry"]
            group["carryChanges"] += int(r["carry"] != other["carry"])
            group.setdefault("firstChange", first_change(r, other))
            if r["carry"]:
                group.setdefault("firstChangedHit", first_change(r, other))
    result = dict(receivers=dict(sorted(groups.items())), changedFields=dict(sorted(changes.items())))
    if horizontal:
        result["arcSignCheck"] = [dict(distance=dx, depth=depth, flippedDepth=flip,
                                        carry=old, flippedCarry=new, count=n)
                                  for (dx, depth, flip, old, new), n in sorted(Counter(horizontal).items())]
    return result


def check_pair(base, name, image, full, index):
    ref = reference(name)
    last = WINDOWS[name][2]
    samples = last + 1
    with source(full, ref, index).open("rb") as f:
        prefix = f.read(samples*wram.SIZE)
    runs = []
    counts = []
    for mode in MODES:
        folder = private(base/mode)
        movie = folder/"recording.bk2"
        firmware = folder/"emulator/Firmware/SNES_cx4.rom"
        require(digest(movie) == ref["movie_sha256"] and
                audit.inspect(movie, folder/"source.sfc", firmware) == ("X3", ref["inputs"]),
                f"Different {name} input")
        require((folder/"read.lua").read_text(encoding="utf-8") == script(folder, mode, name),
                f"Different observer in {name} {mode}")
        require((folder/"low.bin").read_bytes() == prefix, f"Changed low WRAM in {name} {mode}")
        info = audit.read_run(folder, mode, "X3", ref["inputs"], visits=samples)
        require(info["emulator"] == index["emuhawkSha256"] and info["core"] == index["waterboxFileSha256"],
                f"Different runtime in {name} {mode}")
        lines = (folder/"runtime.txt").read_text(encoding="utf-8").splitlines()
        calls, = [int(s.split()[1]) for s in lines if s.startswith("calls ")]
        runs.append(info)
        counts.append(calls)
    audit.compare(*runs, MODES[1])
    require(counts[0] == counts[1] and digest(base/MODES[0]/"events.csv") == digest(base/MODES[1]/"events.csv"),
            f"Different callbacks in {name}")
    initial = base/MODES[0]
    data = compare_calls(image, rows(initial, counts[0], last))
    primary = runs[0]
    return dict(movieSha256=ref["movie_sha256"], inputs=ref["inputs"], last=last,
                pairs=samples, calls=counts[0], **data, warnings=[r["warnings"] for r in runs],
                files={f: digest(initial/f) for f in ("events.csv", "low.bin", "domains.csv", "frames.csv")},
                pngListSha256=sha256("".join(primary["images"].values()).encode("ascii")).hexdigest(),
                rgbaListSha256=sha256("".join(primary["pixels"]).encode("ascii")).hexdigest())


def verify(bases, full):
    from annotated_routines import load_game

    image = load_game("X3")
    index = manifest()
    pairs = {k: check_pair(private(bases[k]), k, image, full, index) for k in WINDOWS}
    receivers = [r for p in pairs.values() for r in p["receivers"].values()]
    totals = {key: sum(r[key] for r in receivers)
              for key in ("calls", "reflected", "vertical", "hits", "changes", "changedHits", "carryChanges")}
    return dict(scope="X3 comparator calls in three movie prefixes and a separate X2/X3 frame-end survey",
                core=audit.CORES["X3"], romSha1=audit.REVISIONS["X3"], cx4Sha1=audit.CX4,
                emuhawkSha256=index["emuhawkSha256"], waterboxFileSha256=index["waterboxFileSha256"],
                survey=survey(private(full)), pairs=sum(p["pairs"] for p in pairs.values()),
                calls=sum(p["calls"] for p in pairs.values()), selected=totals, windows=pairs)


DEST = audit.ROOT/"docs/parity/native-x3-contact-mirror"


def describe(data):
    totals = data["selected"]
    x2, x3 = [data["survey"][game] for game in ("X2", "X3")]
    table = []
    for name, window in data["windows"].items():
        for key, rec in window["receivers"].items():
            table.append(f"| {name} | {key} | {rec['first']}–{rec['last']} | {rec['calls']:,} | "
                         f"{rec['reflected']} | {rec['vertical']} | {rec['hits']} | {rec['changes']} | "
                         f"{rec['changedHits']} |")
    return f"""# X3 vertical contact centers in three movie prefixes

[Managed and CPU controls](README.md) · [Aggregated receipts](movie.json) · [Private verifier](../../../tools/parity/linux_x3_contact_mirror.py)

Two independent runs per prefix agreed on **{data['pairs']:,} pairs of frames**
including the restored state for each recording. Of {data['calls']:,} calls to
[`$04:CC5C`](../native-code/x3/x3-buster-hit.md), {totals['calls']:,} involved
one of the four selected descriptors. Replaying these calls from the
project image reproduced all eight checked fields, including the two
intermediate offsets when the horizontal test succeeded. Clearing bit 7
on the receiver alone changed {totals['changes']} vertical depths and signed
corrections, including {totals['changedHits']} contacts, with
**{totals['carryChanges']} carry changes**. This modification is confined
to the offline control.

## Where the offsets mattered

“Bit 7” counts incoming receivers with that flag. “Y test” counts calls
that passed the horizontal check. “Hits” counts set carry on return.
“Changed hits” counts original hits with a changed intermediate or result
field. Frame intervals give the first and last selected calls.

| Prefix | Pointer in bank 06 | Frames | Calls | Bit 7 | Y test | Hits | Changed | Changed hits |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
{chr(10).join(table)}

- At climb frame 107, call 74, `$C079` against `$BB1A` uses −2.
  Substituting +2 moves the signed Y result from −33 to −29. Neither hits.
  The first carried difference for this receiver is frame 222, call 952.
- At begin frame 348, call 110, `$BDC3` against `$B80F` uses −2.
  Substituting +2 changes −17 to −13. Both hit.
- At shield frames 2046–2058, `$D173` against `$B404` already fails X.
  Keeping bit 7 and toggling only horizontal bit 6 is a second control.
  The 13 origin differences are 75 or 76. Inclusive X depth changes
  from −68 or −69 to −44 or −45. Every value is negative. These calls
  cannot establish a live damage difference for the rotating arc.

## What was read

D addresses the receiver and X addresses the peer. At entry A is eight
bits, indexes are sixteen bits and DBR is 06. +`$05` and +`$08` are
integer coordinates. +`$11` contains the two signs and +`$20` addresses
the four-byte descriptor. The Lua observer saves A just before
`$04:CD20` (peer) and `$04:CD3A` (receiver), then the return PC, carry and
words `$04`, `$06`, `$00`, `$02`. A horizontal miss leaves both observer
sentinels at −1. The unused Y words then still hold the peer Y coordinate
and sum of vertical half-extents. The sentinels differ from observed
word `$FFFF`. No actor update, HP change or movement is inferred from
those words.

A separate frame-end scan over {x2['movies'] + x3['movies']} low-WRAM traces
covers {x2['frames']:,} X2 and {x3['frames']:,} X3 samples. It checks body,
weapon, hostile projectile and item slots with nonzero +`$00`, bit 7 at
+`$11`, a mapped word at +`$20` and a nonzero second descriptor byte.
X2 has {x2['candidates']} such candidates. Of {x3['candidates']:,} in X3,
{x3['phaseZero']} have phase zero and may retain the previous occupant's
pointer. The remaining {sum(x3['records'].values()):,} are frame-slot
observations. They motivated the four filters. Only the callbacks prove
actual reader visits. X1 and X2 use horizontal orientation at their
[corresponding entry points](../../../tools/parity/test_x1_contact_comparator.py).

## Reproduction

Keep the three matched movies, the project cartridge, CX4, screenshots
and generated states outside Git. Use the [full low-WRAM reference](../cloud-reviews/linux-wram.json)
and the project parity environment. The Linux runs use BizHawk 2.11,
BSNESv115+, muted audio, 100% clock, no frame skipping, Xvfb and Lua.
Each of the six processes reported one Waterbox memory hash warning
and two X11 BadMatch warnings. The runs agree under those conditions.
The comparison includes WRAM, VRAM, CGRAM, OAM and APURAM digests,
sample fields, callback rows, PNG bytes and decoded RGBA. The first
8 KiB of each WRAM frame also match the earlier scan.

```sh
python -B tools/parity/linux_x3_contact_mirror.py --full "$WRAM" \\
  --climb "$CLIMB" --begin "$BEGIN" --shield "$SHIELD"
```

To capture, use three new private output directories and add
`--capture --emulator "$EMUHAWK" --movies "$MOVIES" --rom "$XSHARP_TEST_ROM_X3" --cx4 "$CX4"`.
The movie names and hashes come from the input manifest. The survey
also needs `XSHARP_TEST_ROM_X2`. Add `--write` to refresh only this page
and its numerical receipt. To run the optional test, export
`XSHARP_TEST_X3_MIRROR_FULL` and the same prefix followed by `CLIMB`,
`BEGIN` and `SHIELD` in place of `FULL`.
"""


def documents(data):
    return {"movie.json": json.dumps(data, indent=2)+"\n", "movie.md": describe(data)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for option in ("full", *WINDOWS):
        parser.add_argument("--"+option, required=True, type=Path)
    for option in ("emulator", "movies", "rom", "cx4"):
        parser.add_argument("--"+option, type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--timeout", type=int, default=2200)
    parser.add_argument("--write", action="store_true")
    args = parser.parse_args()
    paths = {k: private(getattr(args, k)) for k in WINDOWS}
    full = private(args.full)
    require(len(set(paths.values())) == len(paths), "Use separate private directories")
    if args.capture:
        if not all((args.emulator, args.movies, args.rom, args.cx4)):
            parser.error("Provide --emulator, --movies, --rom and --cx4")
        require(not any(p.exists() for p in paths.values()), "Use new output directories")
        for name, path in paths.items():
            capture(path, args.emulator, private(args.movies/reference(name)["movie"]),
                    args.rom, args.cx4, name, args.timeout)
    data = verify(paths, full)
    for name, content in documents(data).items():
        dest = DEST/name
        if args.write:
            dest.write_text(content, encoding="utf-8", newline="\n")
        else:
            require(dest.read_text(encoding="utf-8") == content, f"Different {name}")
    print(f"Compared {data['pairs']} frame pairs and {data['selected']['calls']} X3 rectangle calls")


if __name__ == "__main__":
    main()
