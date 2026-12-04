"""Run the muted, hidden Crystal Hunter integration fixture on a native renderer.

Build tests/XSharp.LevelSmoke first. Generated audio is read from the Sandbox's
existing content tree instead of copied into the smoke host. No ROM is loaded.
"""
import argparse
import json
import subprocess
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--backend", choices=["direct3d9", "direct3d11", "opengl"], required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--slots", action="store_true")
    parser.add_argument("--content-root", type=Path, default=ROOT / "XSharp.LevelSandbox/bin/Debug/net9.0-windows7.0")
    args = parser.parse_args()
    output = args.output.resolve()
    if output.exists() and any(output.iterdir()):
        raise RuntimeError("Use an empty output directory to avoid stale validation results")
    output.mkdir(parents=True, exist_ok=True)
    executable = ROOT / "tests/XSharp.LevelSmoke/bin/Debug/net9.0-windows7.0/XSharp.LevelSmoke.exe"
    command = [str(executable), "--penguin", "0", "--crystal-hunter",
               "--asset-package=" + str(ROOT / "XSharp.Assets.X2/bin/Debug/net9.0/XSharp.Assets.X2.dll"),
               "--content-root=" + str(args.content_root.resolve()), "--capture=" + str(output / "frame.png")]
    if args.backend != "direct3d9":
        command.append("--native-sdl=" + args.backend)
        # The embedded Penguin package contains its X1 capsule even when the
        # player uses X2 equipment; mount that level dependency for the SDL host.
        command.append("--asset-package=" + str(ROOT / "XSharp.Assets.X1/bin/Debug/net9.0/XSharp.Assets.X1.dll"))
    if args.slots:
        command.append("--original-object-slots")
    startup = subprocess.STARTUPINFO()
    startup.dwFlags |= subprocess.STARTF_USESHOWWINDOW
    startup.wShowWindow = 0
    log = output / "process.log"
    with log.open("w", encoding="utf-8") as stream:
        process = subprocess.Popen(command, cwd=ROOT, stdout=stream, stderr=subprocess.STDOUT, startupinfo=startup)
        print(f"{args.backend}: PID {process.pid}", flush=True)
        try:
            result = process.wait(timeout=220)
        except subprocess.TimeoutExpired:
            process.kill()
            process.wait()
            raise
    lines = log.read_text(encoding="utf-8", errors="replace").splitlines()
    if result:
        raise RuntimeError("\n".join(lines[-20:]))
    rows = [json.loads(line) for line in lines if line.startswith('{"crystalHunter":')]
    if len(rows) != 1 or not rows[0].get("verticalScrollGpuSamples"):
        raise RuntimeError("Missing completed Crystal Hunter/GPU receipt")
    receipt = {"backend": args.backend, "originalObjectSlots": args.slots, **rows[0]}
    (output / "validation.json").write_text(json.dumps(receipt, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(receipt))


if __name__ == "__main__":
    main()
