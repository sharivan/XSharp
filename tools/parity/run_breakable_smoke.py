"""Run the real Crab map's Spin Wheel breakable regression muted and hidden."""
import argparse
import json
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--level", type=Path, default=ROOT / "XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel")
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()
    output = args.output.resolve()
    if output.exists() and any(output.iterdir()):
        raise RuntimeError("Use an empty output directory to avoid stale validation results")
    output.mkdir(parents=True, exist_ok=True)
    executable = ROOT / "tests/XSharp.LevelSmoke/bin/Debug/net9.0-windows7.0/XSharp.LevelSmoke.exe"
    command = [str(executable), str(args.level.resolve()), "0", "--breakables",
               "--content-root=" + str(ROOT / "XSharp.LevelSandbox/bin/Debug/net9.0-windows7.0"),
               "--asset-package=" + str(ROOT / "XSharp.Assets.X2/bin/Debug/net9.0/XSharp.Assets.X2.dll")]
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = 0
    with (output / "process.log").open("w", encoding="utf-8") as stream:
        process = subprocess.Popen(command, cwd=ROOT, stdout=stream, stderr=subprocess.STDOUT, startupinfo=startup)
        print(f"Breakable smoke: PID {process.pid}", flush=True)
        try:
            result = process.wait(timeout=220)
        except subprocess.TimeoutExpired:
            process.kill()
            process.wait()
            raise
    lines = (output / "process.log").read_text(encoding="utf-8", errors="replace").splitlines()
    if result:
        raise RuntimeError("\n".join(lines[-20:]))
    rows = [json.loads(line) for line in lines if line.startswith('{"breakables":')]
    if len(rows) != 1:
        raise RuntimeError("Missing completed breakable validation receipt")
    (output / "validation.json").write_text(json.dumps(rows[0], indent=2) + "\n", encoding="utf-8")
    print(json.dumps(rows[0]))


if __name__ == "__main__":
    main()
