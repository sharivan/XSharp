"""R11. Check the stock frame-progress delay and host transitions in a private BizHawk 2.11 install."""

import argparse
from hashlib import sha256
from pathlib import Path
import re
import subprocess

EXE = "b2d4be5e2a766a5161cc26f3af2a90753c39d64c91c54a9884171aed09e21df3"
CLIENT = "08f9578bfa36f6179fee41e5ce3a3067ce68808dc28ae206e4a5aa2bb7eca283"


def inspect(tool, binary, expected, targets):
    """Keep only candidate methods in memory. The installation is read-only."""
    if sha256(binary.read_bytes()).hexdigest() != expected:
        raise ValueError("Use the pinned Linux release")
    found = {}
    with subprocess.Popen(["mono", str(tool), str(binary)], stdout=subprocess.PIPE,
                          encoding="utf-8", errors="replace") as process:
        body = {}
        for line in process.stdout:
            line = line.strip()
            if line.startswith("IL_") and re.match(r"IL_[0-9A-Fa-f]+:", line):
                label, op = line.split(":", 1)
                body[int(label[3:], 16)] = " ".join(op.split())
            elif "// end of method " in line:
                name = line.split("// end of method ")[-1]
                for target, token in targets.items():
                    if name.endswith(target) and any(token in op for op in body.values()):
                        if target in found:
                            raise ValueError(f"Ambiguous method {target}")
                        found[target] = body
                body = {}
        if process.wait() or set(found) != set(targets):
            raise ValueError(f"Check Mono ikdasm and the selected methods {set(targets)-set(found)}")
    return found


def expect(body, targets):
    for offset, token in targets.items():
        if token not in body.get(offset, ""):
            raise ValueError(f"Missing {token} at IL_{offset:04x}")


def verify(emulator, ikdasm):
    """Read the initializer and the two consumers of the held-input and progress flags."""
    folder = emulator.parent
    conf = inspect(ikdasm, folder/"dll/BizHawk.Client.Common.dll", CLIENT,
                   {"Config::.ctor": "FrameProgressDelayMs"})["Config::.ctor"]
    expect(conf, {0x165: "stfld int32 BizHawk.Client.Common.Config::'<FrameProgressDelayMs>k__BackingField'"})
    match = re.fullmatch(r"ldc\.i4 (0x[0-9a-fA-F]+|\d+)", conf[0x160])
    if not match or int(match[1], 0) != 500:
        raise ValueError("Different frame-progress default")
    host = inspect(ikdasm, emulator, EXE, {
        "MainForm::StepRunLoop_Core": "get_FrameProgressDelayMs",
        "MainForm::StepRunLoop_Throttle": "signal_continuousFrameAdvancing",
    })
    expect(host["MainForm::StepRunLoop_Core"], {
        0x02: "Stopwatch::GetTimestamp", 0x0A: "::_frameAdvanceTimestamp", 0x0F: "sub",
        0x11: "Stopwatch::Frequency", 0x17: "div", 0x18: "ldc.r8 1000", 0x21: "mul",
        0x2A: "::get_FrameProgressDelayMs", 0x30: "clt.un", 0x32: "ldc.i4.0", 0x33: "ceq",
        0xD4: "::_runloopFrameAdvance", 0xDB: "ldc.i4.1", 0xDF: "::_frameAdvanceTimestamp",
        0xE5: "::PauseEmulator", 0xEC: "ldloc.3", 0xED: "brfalse", 0xF2: "ldc.i4.1",
        0xF3: "::_runloopFrameProgress", 0xF9: "::UnpauseEmulator",
        0x101: "::_runloopFrameAdvance", 0x109: "::PauseEmulator", 0x10F: "ldc.i4.0",
        0x110: "::_runloopFrameProgress",
    })
    expect(host["MainForm::StepRunLoop_Throttle"], {
        0x0D: "::_runloopFrameAdvance", 0x12: "::signal_frameAdvance",
        0x1E: "::_runloopFrameProgress", 0x23: "::signal_continuousFrameAdvancing",
    })
    return int(match[1], 0)


if __name__ == "__main__":
    cli = argparse.ArgumentParser(description=__doc__)
    cli.add_argument("--emulator", type=Path, required=True, help="Local Linux EmuHawk.exe")
    cli.add_argument("--ikdasm", type=Path, required=True, help="Local Mono ikdasm.exe")
    args = cli.parse_args()
    print("Verified delay in milliseconds", verify(args.emulator, args.ikdasm))
