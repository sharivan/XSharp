"""Evidence checks shared by the private, scripted SNES cold starts on Linux."""
import argparse
import csv
from dataclasses import dataclass
from hashlib import sha1, sha256
import json
from pathlib import Path
import re
import sys

import linux_movie_audit as audit
from linux_movie_audit import digest, require
from linux_x2_water import SIZES, private, read_screens, rgb5, tile_pixel, u16

TOKEN = "[[private]]"


@dataclass(frozen=True)
class Trial:
    """A private Lua file, and either a cold route log or a state on that route."""
    script: str
    route: str = ""
    seed: int = 0
    pilot_hash: str = ""
    windowed: str = ""
    snes9x: bool = False


def sealed(text, trial):
    require(sha256(text.encode("utf-8")).hexdigest() in (trial.script, trial.windowed),
            "Unreviewed recipe")
    require(text.count(TOKEN) == (2 if trial.route else 1), "Unexpected path count")


def render(name, text, base, trial):
    """Substitute only the private output directory and state path."""
    sealed(text, trial)
    require(not any(c in str(base) for c in "[]\r\n\x00"), "Invalid Lua path")
    text = text.replace(TOKEN, "[[" + (base/name).as_posix() + "/]]", 1)
    if trial.route:
        state = base/trial.route/f"stage-{trial.seed}.State"
        text = text.replace(TOKEN, "[[" + state.as_posix() + "]]")
    return text


def core(game, trial=None):
    """Keep older X1 BSNES receipts readable and use Snes9x for new X1 routes."""
    if trial and trial.snes9x:
        require(game == "X1", "Snes9x series must use X1")
        return None
    return "BSNESv115+" if game == "X1" else None


def series_core(game, trials):
    selected = {audit.selected_core(game, core(game, t)) for t in trials.values()}
    require(len(selected) == 1, "Missing trials or mixed cores")
    return selected.pop()


def check_inputs(game, rom, firmware):
    require(sha1(rom.read_bytes()).hexdigest() == audit.REVISIONS[game], "Different ROM revision")
    if game != "X1":
        require(firmware and sha1(firmware.read_bytes()).hexdigest() == audit.CX4, "Different CX4")


def route_check(folder, trial):
    if trial.route:
        require((folder.parent/trial.route/f"stage-{trial.seed}.State").is_file(), "Missing state")
    if trial.pilot_hash:
        require(digest(folder/"stage.csv") == trial.pilot_hash, f"Changed route in {folder.name}")


def capture(base, game, trials, opt):
    require(sys.platform == "linux" and opt.private_recipes and opt.emulator and opt.emulator.is_file()
            and opt.emulator.name == "EmuHawk.exe" and opt.rom and opt.timeout > 0,
            "Require Linux, recipes, EmuHawk.exe, ROM and the matching firmware where applicable")
    series_core(game, trials)
    check_inputs(game, opt.rom, opt.cx4)
    recipes = private(opt.private_recipes)
    scripts = {}
    for name, spec in trials.items():
        alternate = bool(spec.windowed and opt.windowed_taps)
        path = recipes/(name+("-windowed.lua" if alternate else ".lua"))
        text = path.read_text("utf-8")
        require(sha256(text.encode("utf-8")).hexdigest() ==
                (spec.windowed if alternate else spec.script), "Different capture recipe")
        scripts[name] = render(name, text, base, spec)
    base.mkdir(mode=0o700, parents=True, exist_ok=False)
    for name, code in scripts.items():
        folder = base/name
        print("Recording", name, file=sys.stderr, flush=True)
        spec = trials[name]
        if spec.route:
            route_check(folder, spec)
        audit.capture(folder, opt.emulator, None, opt.rom, opt.cx4, game, "normal", opt.timeout,
                      script_text=code, core_override=core(game, spec))
        audit.playback_checks(folder, "normal", game, core_override=core(game, spec))
        route_check(folder, spec)


def process(folder, game, trial):
    text = (folder/"read.lua").read_text("utf-8")
    sealed(re.sub(r"\[\[[^\]\n]*\]\]", TOKEN, text), trial)
    portable = folder/"emulator"
    check_inputs(game, folder/"source.sfc", portable/"Firmware/SNES_cx4.rom")
    require(not (folder/"recording.bk2").exists() and not (folder/"error.txt").exists(),
            f"Unexpected inputs or errors in {folder.name}")
    module = audit.MODULES[audit.selected_core(game, core(game, trial))]
    build = (digest(portable/"EmuHawk.exe"), digest(portable/"dll"/(module+".zst")))
    return build, audit.playback_checks(folder, "normal", game, core_override=core(game, trial))


def provenance(folders, game, trials):
    selected = series_core(game, trials)
    builds, warnings = set(), {}
    for name, trial in trials.items():
        folder = private(folders[name])
        build, warning = process(folder, game, trial)
        builds.add(build)
        warnings[name] = warning
        if trial.route:
            require((folders[trial.route]/f"stage-{trial.seed}.State").is_file(), "Missing state")
        if trial.pilot_hash:
            require(digest(folder/"stage.csv") == trial.pilot_hash, f"Changed route in {name}")
    require(len(builds) == 1, "Mixed executable or core")
    executable, module = builds.pop()
    label = "snes9xWbxZstSha256" if selected == "Snes9x" else "bsnesWbxZstSha256"
    return dict(game=game, romSha1=audit.REVISIONS[game], emulator="BizHawk 2.11 Linux",
                core=selected, emuHawkSha256=executable, **{label: module},
                warnings=warnings,
                routes={k: t.pilot_hash for k, t in trials.items() if t.pilot_hash})


def records(folder, fields, expected, domains=SIZES):
    rows = list(csv.reader((folder/"frames.csv").read_text("ascii").splitlines()))
    require(rows and rows[0] == fields + list(domains) and all(len(r) == len(rows[0]) for r in rows)
            and [int(r[0]) for r in rows[1:]] == expected, f"Missing or unordered samples in {folder.name}")
    result = {}
    for r in rows[1:]:
        require(r[1] in ("0", "1") and all(re.fullmatch("[A-F0-9]{64}", v) for v in r[len(fields):]),
                f"Invalid frame receipt at {r[0]}")
        result[int(r[0])] = dict(zip(rows[0], r))
    return result


def layers(folders, group, planes, fields, expected, domains=SIZES):
    controls = {p: folders[group+"-"+p] for p in planes}
    require(len({digest(f/"frames.csv") for f in controls.values()}) == 1,
            f"Different memory or timing in {group}")
    return controls, records(controls["normal"], fields, expected, domains)


def memory(folder, index, row, domains=SIZES):
    blocks = {}
    for name, size in domains.items():
        if name == "APURAM":
            continue  # An in-core hash in each replay. There is no sound dump.
        data = (folder/f"{index}-{name}.bin").read_bytes()
        require(len(data) == size and sha256(data).hexdigest().upper() == row[name],
                f"Incorrect {name} block at {index}")
        blocks[name] = data
    return blocks


def colors(controls, index, hashes):
    raw = read_screens(controls, index, hashes)
    return {p: list(map(rgb5, im.getdata())) for p, im in raw.items()}


def summary(controls, hashes, rows):
    return dict(samples=len(rows), frameTableSha256=digest(controls["normal"]/"frames.csv"),
                rgbaSequences={p: h.hexdigest().upper() for p, h in hashes.items()})


def descriptor(v, layer, u, y):
    """Two horizontal screens, byte addresses. Input is the actual source texel."""
    u, y = u & 511, y & 255
    address = (0xA000 if layer == 1 else 0xB000) + (u >> 8)*0x800 + (y >> 3)*64 + ((u & 255) >> 3)*2
    return address, u16(v, address)


def lookup(v, word, x, y):
    x = (x & 7) ^ (7 if word & 0x4000 else 0)
    y = (y & 7) ^ (7 if word & 0x8000 else 0)
    ink = tile_pixel(v, 0x2000, word & 1023, x, y, 4)
    return ink + ((word & 0x1C00) >> 6) if ink else 0


def grid(v, layer, scroll):
    """Apply the scanline offset once, before looking up both descriptor and texel."""
    require(layer in (1, 2), "Expected a four-bit background")
    ox, oy = scroll
    offset = ox & 7
    result, cache = bytearray(), {}
    for sy in range(224):
        y = oy+sy+1
        line = bytearray()
        for sx in range(-offset, 256, 8):
            _, word = descriptor(v, layer, ox+sx, y)
            key = word, y & 7
            if key not in cache:
                cache[key] = bytes(lookup(v, word, x, y) for x in range(8))
            line.extend(cache[key])
        result.extend(line[offset:offset+256])
    return bytes(result)


def paired(earlier, later):
    """Compare the observed files byte for byte. Process metadata and saved states can vary."""
    require(earlier.keys() == later.keys() and earlier, "Mismatched run sets")
    result = dict.fromkeys(("csv", "png", "bin", "receipt"), 0)
    for name, left in earlier.items():
        left = private(left)
        right = private(later[name])
        require(left != right, "An independent capture directory is required")
        for kind in result:
            pattern = "receipt.txt" if kind == "receipt" else "*."+kind
            files = {p.name for p in left.glob(pattern)}
            require(files == {p.name for p in right.glob(pattern)}, f"Different {kind} inventory in {name}")
            for f in files:
                a, b = left/f, right/f
                require(not a.is_symlink() and not b.is_symlink() and not a.samefile(b)
                        and a.read_bytes() == b.read_bytes(), f"Repeated observation differs in {name}/{f}")
            result[kind] += len(files)
    require(result["csv"] and result["png"] and result["bin"], "Missing replay observations")
    return result


def verify_repeat(folders, other, game, trials):
    before = provenance(folders, game, trials)
    after = provenance(other, game, trials)
    require(before == after, "Different replay evidence or warning counts")
    return paired(folders, other)


def main(game, trials, analyze, guide):
    parser = argparse.ArgumentParser(description="Collect or verify a private SNES cold-start series")
    parser.add_argument("directory", type=Path)
    parser.add_argument("--capture", action="store_true")
    parser.add_argument("--emulator", type=Path)
    parser.add_argument("--rom", type=Path)
    parser.add_argument("--cx4", type=Path)
    parser.add_argument("--private-recipes", type=Path)
    parser.add_argument("--timeout", type=int, default=1800)
    parser.add_argument("--markdown", action="store_true")
    parser.add_argument("--repeat", type=Path, help="Compare another complete independent series")
    if any(t.windowed for t in trials.values()):
        parser.add_argument("--windowed-taps", action="store_true",
                            help="Limit the cold route PC callbacks to the reviewed observation windows")
    opt = parser.parse_args()
    base = private(opt.directory)
    if opt.capture:
        capture(base, game, trials, opt)
    folders = {k: base/k for k in trials}
    result = analyze(folders)
    if opt.repeat:
        other = {k: private(opt.repeat)/k for k in trials}
        print("Identical files", verify_repeat(folders, other, game, trials), file=sys.stderr)
    print(guide(result).rstrip() if opt.markdown else json.dumps(result, indent=2))
