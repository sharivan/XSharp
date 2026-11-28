"""Run the opt-in Lua regression in an isolated BizHawk configuration."""
import argparse
import hashlib
import json
from pathlib import Path
import shutil
import runpy
import subprocess
import zipfile



_BACKGROUND = runpy.run_path(str(Path(__file__).resolve().parents[1] / "background_process.py"))
BackgroundProcess = _BACKGROUND["BackgroundProcess"]
run_background = _BACKGROUND["run_background"]

def sha256(path):
    return hashlib.sha256(path.read_bytes()).hexdigest().upper()


def lua_path(path):
    value = path.resolve().as_posix()
    if "]]" in value:
        raise ValueError("A test path contains a Lua long-string delimiter.")
    return "[[" + value + "]]"


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--emulator", type=Path, required=True)
    parser.add_argument("--rom", type=Path, required=True)
    parser.add_argument("--config-template", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--core", choices=["BSNESv115+", "Snes9x"], required=True)
    initial = parser.add_mutually_exclusive_group()
    initial.add_argument("--movie", type=Path)
    initial.add_argument("--state", type=Path)
    parser.add_argument("--samples", type=int, default=600)
    args = parser.parse_args()
    if args.samples < 120:
        parser.error("Use at least 120 samples per performance phase.")
    rom = args.rom.read_bytes()
    if len(rom) % 32768 == 512:
        rom = rom[512:]
    if hashlib.sha1(rom).hexdigest().upper() != "637079014421563283CDED6AEAA0604597B2E33C":
        parser.error("The test requires the pinned Mega Man X2 USA ROM.")
    if args.movie:
        with zipfile.ZipFile(args.movie) as archive:
            header = dict(line.split(" ", 1) for line in archive.read("Header.txt").decode("utf-8-sig").splitlines() if " " in line)
        if header.get("Core") != args.core:
            parser.error("The movie state belongs to a different core.")
    output = args.output.resolve()
    output.mkdir(parents=True, exist_ok=False)
    configuration = json.loads(args.config_template.read_text(encoding="utf-8-sig"))
    configuration["PreferredCores"]["SNES"] = args.core
    configuration["StartPaused"] = True
    configuration["Unthrottled"] = True
    for entry in configuration["PathEntries"]["Paths"]:
        if entry["Type"] != "Firmware":
            path = output / "paths" / entry["System"] / entry["Type"].replace("/", "_")
            path.mkdir(parents=True, exist_ok=True)
            entry["Path"] = str(path)
    config_path = output / "config.json"
    config_path.write_text(json.dumps(configuration), encoding="utf-8")
    test = Path(__file__).with_name("native_smoke.lua")
    tool = test.parent.parent / "MMX2_Debug_BizHawk.lua"
    fields = ["core=" + json.dumps(args.core), "output=" + lua_path(output),
              "tool=" + lua_path(tool), "samples=" + str(args.samples)]
    if args.state:
        fields.append("state=" + lua_path(args.state))
    script = output / "run.lua"
    script.write_text("assert(loadfile(" + lua_path(test) + "))({" + ",".join(fields) + "})\n", encoding="utf-8")
    arguments = [str(args.emulator.resolve()), "--gdi", "--chromeless", "--config=" + str(config_path)]
    movie_hash = sha256(args.movie) if args.movie else None
    if args.movie:
        movie_copy = output / "source.bk2"
        shutil.copyfile(args.movie, movie_copy)
        arguments.append("--movie=" + str(movie_copy))
    arguments += ["--lua=" + str(script), str(args.rom.resolve())]
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = 0
    with (output / "process.log").open("w") as log:
        process = BackgroundProcess(arguments, cwd=args.emulator.resolve().parent, stdout=log, stderr=log, startupinfo=startup)
        try:
            process.wait(timeout=150)
        except subprocess.TimeoutExpired:
            process.terminate()
            process.wait()
            raise
    if args.movie and sha256(args.movie) != movie_hash:
        raise RuntimeError("The source movie changed during the private test.")
    report_path = output / "native-report.json"
    if process.returncode or not report_path.exists():
        raise RuntimeError("Native smoke test failed; inspect " + str(output / "native-results.txt"))
    report = json.loads(report_path.read_text(encoding="utf-8-sig"))
    report["script_sha256"] = hashlib.sha256(tool.read_text(encoding="utf-8-sig").replace("\r\n", "\n").encode()).hexdigest().upper()
    report["source_movie_sha256"] = movie_hash
    report_path.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(report, indent=2))


if __name__ == "__main__":
    main()
