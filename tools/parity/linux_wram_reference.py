"""Check full-length low WRAM and player traces against earlier X2/X3 captures.

Run with --capture in a new non-Git directory on Linux. Omit --capture to
recheck that directory offline. Only the JSON receipt on stdout is public.
"""
import argparse
from contextlib import redirect_stdout
import io
from hashlib import sha256
import json
from pathlib import Path
import shutil
import sys
from tempfile import TemporaryDirectory

import capture_bizhawk_movie as windows
import linux_movie_audit as audit
import extract_x23_movie_checks
from annotated_routines import source_sha256
from package_sea_canthller_capture import package_exit
from linux_movie_audit import ROOT, CORES, REVISIONS, digest, require


SIZE = 0x2000
FIELDS = ("frame,lag,stage,mode,mode_substate,x,y,vx,vy,gravity,state,substate,"
          "health,camera_x,camera_y").split(",")
SOURCES = ("gap-scene", "gator-capsule", "stag-final-climb")


def references(root=ROOT):
    base = root / "docs/parity"
    rows = json.loads((base / "x23-movies/movies.json").read_bytes())
    for row in rows:
        row["source"] = "docs/parity/x23-movies/movies.json"
    for key in SOURCES:
        doc = json.loads((base / (key + "-source.json")).read_bytes())
        scene = doc["scene_memory"]
        require(doc["first_captured_frame"] == scene["first_frame"] == scene["first_address"] == 0
                and doc["input_frames"] + 1 == scene["frame_count"] and scene["domain"] == "WRAM"
                and scene["bytes_per_frame"] == SIZE and doc["rom_sha1"].lower() == REVISIONS["X2"],
                f"Unexpected layout in {key}")
        rows.append(dict(movie=doc["movie"], game="x2", core=doc["header"]["Core"],
                         source=f"docs/parity/{key}-source.json",
                         inputs=doc["input_frames"], movie_sha256=doc["movie_sha256"],
                         scene_sha256=scene["sha256"], trace_sha256=doc["trace_sha256"]))
    # The older movie-captures traces begin at 1. Retain state zero in the
    # Linux data, compare only the reference's existing rows for this digest.
    early = json.loads((root / "XSharp.Tests/Fixtures/X2/movie-captures.json").read_bytes())
    for doc in early["captures"]:
        require(doc["first_captured_frame"] == 1 and doc["rom_sha1"].lower() == REVISIONS["X2"],
                "Unexpected older X2 trace")
        ref = next((v for v in rows if v["movie"] == doc["movie"]), None)
        if ref is None:
            ref = dict(movie=doc["movie"], game="x2", core=doc["header"]["Core"],
                       source="XSharp.Tests/Fixtures/X2/movie-captures.json",
                       inputs=doc["input_frames"], movie_sha256=doc["movie_sha256"])
            rows.append(ref)
        require(ref["movie_sha256"] == doc["movie_sha256"] and ref["inputs"] == doc["input_frames"]
                and "from_one" not in ref, "Conflicting revisions in X2 captures")
        ref["from_one"] = doc["trace_sha256"]
    for ref in rows:
        name = ref["movie"]
        require(name.endswith(".bk2") and "/" not in name and "\\" not in name
                and name[:-4] not in ("", ".", ".."), "Expected a local BK2 name")
        require(ref["game"] in ("x2", "x3") and ref["core"] == "BSNESv115+"
                and ref["inputs"] > 0, "Unexpected movie type")
    require(len(set(r["movie_sha256"] for r in rows)) == len(set(r["movie"] for r in rows)) == len(rows),
            "Duplicate movie reference")
    return rows


def script(root, game, count, *, scheduler_window=None):
    lua = windows.lua_script(root, count, scene_memory=True, scheduler_window=scheduler_window, x3=game == "X3")
    require(lua.count('  client.SetSoundOn(false)') == lua.count("0x1FAD,") == lua.count("done.txt") == 1,
            "Review upstream capture changes")
    lua = lua.replace("done.txt", "result.txt")
    if game == "X3":
        lua = lua.replace("0x1FAD,", "0x1FAE,")
    return lua.replace("  client.SetSoundOn(false)", f'''  client.SetSoundOn(false)
  client.speedmode(100)
  local cfg=client.getconfig()
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled and cfg.FrameSkip==0)
  assert(movie.getreadonly() and movie.startsfromsavestate() and movie.getheader()["Core"]=="BSNESv115+")
  assert(gameinfo.getromhash():upper()=="{REVISIONS[game].upper()}")''')


def memory_fields(game, data):
    """Decode the WRAM side independently of every numeric column produced by Lua."""
    def u16(pos, signed=False):
        return int.from_bytes(data[pos:pos+2], "little", signed=signed)

    def u24(pos):
        return int.from_bytes(data[pos:pos+3], "little")

    return [data[0x1FAD if game == "X2" else 0x1FAE], data[0xD1], data[0xD2],
            u24(0x9DC), u24(0x9DF), u16(0x9F2, True), u16(0x9F4, True),
            data[0x9F6], data[0x9DA], data[0x9DB], data[0x9FF], u16(0x1E5D), u16(0x1E60)]


def check_samples(folder, ref):
    n = ref["inputs"] + 1
    game = ref["game"].upper()
    path = folder / "frames.csv"
    fields, rows = audit.read_trace(path, game, n)
    require(fields == FIELDS and all(row[1] in ("0", "1") for row in rows), "Unexpected trace")
    scene = folder / "scene-memory.bin"
    require(scene.stat().st_size == SIZE * n, "Incomplete WRAM")
    h = sha256()
    with scene.open("rb") as stream:
        for i, row in enumerate(rows):
            data = stream.read(SIZE)
            h.update(data)
            require(row[2:] == list(map(str, memory_fields(game, data))), f"Trace differs from WRAM at {i}")
    actual = h.hexdigest().upper()
    lag = sum(int(row[1]) for row in rows[1:])
    if "lag_flags" in ref:
        require(lag == ref["lag_flags"] and int(rows[0][2]) == ref["stage"], "Stage or lag mismatch")
    if "scene_sha256" in ref:
        require(ref["scene_sha256"] == actual, "Low WRAM reference mismatch")
    lines = path.read_bytes().splitlines(keepends=True)
    require(all(line.endswith(b"\n") and b"\r" not in line for line in lines), "Expected LF capture")
    windows_hashes = {}
    for key, start in (("trace_sha256", 0), ("from_one", 1)):
        if key in ref:
            raw = b"".join(lines[:1] + lines[start+1:]).replace(b"\n", b"\r\n")
            value = sha256(raw).hexdigest().upper()
            require(value == ref[key], f"Windows trace mismatch from {start}")
            windows_hashes[str(start)] = value
    require("scene_sha256" in ref or windows_hashes, "Missing comparison")
    return dict(game=game, movieSha256=ref["movie_sha256"], inputs=n-1, samples=n,
                lagAfterInput=lag, lowWramSha256=actual, lowWramReference="scene_sha256" in ref,
                traceLfSha256=digest(path), matchedTraceCrlfByFirstFrame=windows_hashes)


def write_adapter(folder, ref, row, executable):
    """Make this private capture readable by extract_x23_movie_checks and XSharp.Tests."""
    movie = folder / "recording.bk2"
    source = folder / "source.bk2"
    if not source.exists():
        shutil.copyfile(movie, source)
    require(digest(source) == row["movieSha256"], "Different movie at adapter path")
    game = row["game"]
    # Use the minimal capture fields expected by the local fixture importer.
    meta = dict(movie=ref["movie"], movie_sha256=row["movieSha256"], header=dict(Core=CORES[game]),
                input_frames=row["inputs"], first_captured_frame=0, rom_sha1=REVISIONS[game].upper(),
                executable_sha256=executable, trace_sha256=row["traceLfSha256"],
                scene_memory=dict(file="scene-memory.bin", sha256=row["lowWramSha256"],
                                  frame_count=row["samples"], bytes_per_frame=SIZE, first_frame=0,
                                  domain="WRAM", first_address=0, layout=ref["game"]+"-usa-low-wram-v1"))
    dest = folder / "metadata.json"
    if dest.exists():
        require(meta == json.loads(dest.read_bytes()), "Unexpected previous adapter")
    else:
        with dest.open("x", encoding="utf-8") as out:
            out.write(json.dumps(meta, indent=2)+"\n")


def verify(folder, ref, adapter=False):
    game = ref["game"].upper()
    portable = folder / "emulator"
    movie = folder / "recording.bk2"
    require(digest(movie) == ref["movie_sha256"], "Private movie mismatch")
    require(audit.inspect(movie, folder / "source.sfc", portable / "Firmware/SNES_cx4.rom")
            == (game, ref["inputs"]), "Private recording metadata mismatch")
    require((folder / "read.lua").read_text(encoding="utf-8") == script(folder, game, ref["inputs"]),
            "Unexpected capture script or relocated private directory")
    warnings = audit.playback_checks(folder, "normal", game)
    row = check_samples(folder, ref)
    row["warnings"] = warnings
    executable = digest(portable / "EmuHawk.exe")
    module = digest(portable / "dll" / (audit.MODULES[CORES[game]]+".zst"))
    if adapter:
        write_adapter(folder, ref, row, executable)
    return row, executable, module


def capture(folder, ref, opt):
    game = ref["game"].upper()
    movie = opt.movies / ref["movie"]
    rom = getattr(opt, ref["game"])
    require(digest(movie) == ref["movie_sha256"], "Wrong private movie")
    require(audit.inspect(movie, rom, opt.cx4) == (game, ref["inputs"]), "Movie header mismatch")
    sources = (movie, rom, opt.cx4, opt.emulator)
    before = list(map(digest, sources))
    try:
        audit.capture(folder, opt.emulator, movie, rom, opt.cx4, game, "normal", opt.timeout,
                      script_text=script(folder, game, ref["inputs"]))
    finally:
        require(before == list(map(digest, sources)), "Private source changed")


def sea_reference():
    doc = json.loads((ROOT / "docs/enemies/native/sea-canthller-source.json").read_bytes())
    ref = doc["movieAndExit"]
    require(doc["romSha1"].lower() == REVISIONS["X2"] and ref["movie"] == "Sea Canthller.bk2",
            "Unexpected Sea Canthller reference")
    return ref


def sea_script(folder, ref, count):
    relative = "tools/bizhawk/MMX2_SeaCanthller_MovieAudit.lua"
    require(ref["captureScript"] == relative and "]]" not in folder.as_posix(), "Unexpected script path")
    source = (ROOT / relative).read_text(encoding="utf-8")
    require(sha256(source.encode()).hexdigest().upper() == ref["captureScriptSha256Lf"], "Changed audit script")
    prefix = "local function audit_movie(...)\n"
    source = source.replace("  client.SetSoundOn(false)", """  client.SetSoundOn(false)
  client.speedmode(100)
  local cfg=client.getconfig()
  assert(not client.GetSoundOn() and cfg.ClockThrottle and not cfg.Unthrottled and cfg.FrameSkip==0)
  assert(movie.getreadonly() and movie.startsfromsavestate() and movie.getheader()["Core"]=="BSNESv115+")
  assert(emu.framecount()==0)""")
    source = source.replace("client.exit()", "return ok,err")
    return prefix + source + f"""
end
local dir = [[{folder.as_posix()}]]
local ok,err = audit_movie(dir, {count})
local f = assert(io.open(dir.."/result.txt","w"))
f:write(ok and "OK" or tostring(err))
f:close()
client.exit()
"""


def capture_sea(folder, opt):
    ref = sea_reference()
    movie = opt.movies / ref["movie"]
    require(digest(movie) == ref["movieSha256"], "Wrong Sea Canthller recording")
    game, count = audit.inspect(movie, opt.x2, opt.cx4)
    require(game == "X2" and count == 6086, "Unexpected recording length or game")
    sources = (movie, opt.x2, opt.cx4, opt.emulator)
    before = list(map(digest, sources))
    try:
        audit.capture(folder, opt.emulator, movie, opt.x2, opt.cx4, game, "normal", opt.timeout,
                      script_text=sea_script(folder, ref, count))
    finally:
        require(before == list(map(digest, sources)), "Sea Canthller source changed")



def verify_sea(folder, builds):
    ref = sea_reference()
    movie = folder / "recording.bk2"
    portable = folder / "emulator"
    game, count = audit.inspect(movie, folder / "source.sfc", portable / "Firmware/SNES_cx4.rom")
    require(game == "X2" and count == 6086 and digest(movie) == ref["movieSha256"],
            "Unexpected Sea Canthller input")
    require((folder / "read.lua").read_text(encoding="utf-8") == sea_script(folder, ref, count),
            "Unexpected Sea Canthller capture script")
    warnings = audit.playback_checks(folder, "normal", game)
    require((digest(portable / "EmuHawk.exe"), digest(portable / "dll/bsnes.wbx.zst")) in builds,
            "Unexpected Sea Canthller build")
    audit.read_trace(folder / "scene.csv", game, count+1)
    matches = {}
    for name in ("scene.csv", "calls.csv", "snapshots.csv"):
        data = (folder / name).read_bytes()
        require(b"\r" not in data and data.endswith(b"\n"), f"Expected Linux trace in {name}")
        expected = ref["captureFiles"][name]
        require(sha256(data.replace(b"\n", b"\r\n")).hexdigest().upper() == expected,
                f"Sea Canthller {name} comparison failed")
        matches[name] = dict(rows=data.count(b"\n")-1, linuxSha256=sha256(data).hexdigest().upper(),
                             referenceCrlfSha256=expected)
    with TemporaryDirectory() as work:
        fixture = Path(work) / "exit.csv"
        n = package_exit(folder, fixture)
        require(n == 242 and digest(fixture) == ref["fixtureSha256Lf"] == digest(ROOT / ref["fixture"]),
                "Unexpected Sea Canthller exit fixture")
    return dict(game=game, movieSha256=ref["movieSha256"], inputs=count, samples=count+1,
                captureScriptSha256Lf=ref["captureScriptSha256Lf"], matches=matches, exitVisits=n,
                exitSha256Lf=ref["fixtureSha256Lf"], warnings=warnings)


def fixture_digest(path):
    # Git may check out the generated manifest as CRLF. Native CSV and
    # binary measurements must match the original bytes exactly.
    return source_sha256(path).upper() if path.suffix == ".json" else digest(path)


def verify_fixtures(base):
    """Rebuild the 11-movie fixture set privately, including the camera and actor checks."""
    with TemporaryDirectory() as work, redirect_stdout(io.StringIO()):
        folder = Path(work)
        extract_x23_movie_checks.extract(base, folder)
        result = {}
        for path in sorted(folder.iterdir()):
            expected = ROOT / "docs/parity/x23-movies" / path.name
            result[path.name] = fixture_digest(path)
            require(expected.is_file() and fixture_digest(expected) == result[path.name],
                    f"Unexpected fixture {path.name}")
    require(len(result) == 18, "Review changes to fixture set")
    return result


def run(opt):
    base = opt.output.resolve()
    require(not any((d/".git").exists() for d in (base, *base.parents)), "Choose a private non-Git directory")
    if opt.capture:
        require(sys.platform == "linux" and opt.emulator and opt.emulator.name == "EmuHawk.exe"
                and opt.movies and opt.cx4 and opt.x2 and opt.x3 and opt.timeout > 0,
                "Provide a Linux BizHawk 2.11 installation, movies, firmware and two ROMs")
        base.mkdir(mode=0o700, parents=True, exist_ok=False)
    results = []
    builds = set()
    for ref in references():
        folder = base / Path(ref["movie"]).stem
        require(not folder.is_symlink() and not (folder / ".git").exists(), "Expected private folder")
        if opt.capture:
            capture(folder, ref, opt)
        row, executable, core = verify(folder, ref, opt.adapter)
        results.append(row)
        builds.add((executable, core))
    require(len(builds) == 1, "Mixed builds")
    folder = base / "Sea Canthller"
    require(not folder.is_symlink() and not (folder / ".git").exists(), "Expected private folder")
    if opt.capture:
        capture_sea(folder, opt)
    sea = verify_sea(folder, builds)
    executable, core = builds.pop()
    return dict(scope="SNES low WRAM or selected traces. No engine or screenshot comparison.",
                core=CORES["X2"], romSha1={g: REVISIONS[g] for g in ("X2", "X3")}, cx4Sha1=audit.CX4,
                emuhawkSha256=executable, waterboxFileSha256=core, bytesPerSample=SIZE, firstFrame=0,
                lowWramReferenceStates=sum(row["samples"] for row in results if row["lowWramReference"]),
                recordings=results, seaCanthller=sea,
                fixtureHashes=verify_fixtures(base) if opt.adapter else None)


def main():
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--output", type=Path, required=True, help="Private capture directory")
    cli.add_argument("--capture", action="store_true", help="Create captures before checking")
    cli.add_argument("--adapter", action="store_true", help="Add private metadata and source copies for tests")
    cli.add_argument("--timeout", type=int, default=1200)
    for name in ("movies", "emulator", "cx4", "x2", "x3"):
        cli.add_argument("--"+name, type=Path)
    print(json.dumps(run(cli.parse_args()), indent=2))


if __name__ == "__main__":
    main()
