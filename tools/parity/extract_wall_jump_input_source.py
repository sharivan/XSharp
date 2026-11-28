"""Extract the pinned X2 wall-kick input/preparation source receipt."""
import argparse
import hashlib
import json
from pathlib import Path

SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"
RANGES = [
    (0x089A8C, 0x089ACC, "State10 dispatches by substate. Initialization selects substate02, timer4, retained wall direction, dust/sound and animation; it never tests fresh Jump."),
    (0x089ACC, 0x089AE4, "Substate02 decrements timer4 through0 and returns through the no-motion path. Its only input test is Shot40, not Jump80. Thus fresh Jump cannot restart preparation."),
    (0x089AE4, 0x089B17, "Timer underflow selects substate04, timer8, initializes impulse viaBE74 and horizontal speed0178/0375, and returns without displacement. This is preparation update6 in the engine clock."),
    (0x089B17, 0x089B96, "Substate04 checks ceiling08 first, then fresh Jump80 at9B2F. Eligible headroom/wall probes can request BA47 before the first moving update; preserve this legitimate re-kick window instead of banning every active wall-kick request."),
    (0x08BA47, 0x08BA57, "Accepted request stores wall direction in4F, clears counters55/6C and selects state10 throughC664."),
]


def extract(rom):
    if hashlib.sha1(rom).hexdigest().upper() != SHA1:
        raise ValueError("Unsupported X2 ROM revision")
    spans = []
    for start, end, interpretation in RANGES:
        offset = ((start >> 16) & 127) * 32768 + (start & 32767)
        data = rom[offset:offset + end - start]
        if len(data) != end - start:
            raise ValueError("Truncated source range")
        spans.append(dict(address=f"{start:06X}", length=len(data), bytes=data.hex().upper(),
                          sha256=hashlib.sha256(data).hexdigest().upper(), interpretation=interpretation))
    return dict(schema=1, game="X2", romSha1=SHA1,
                method="Static original-ROM controller review; no emulator state writes or live-original parity claim.", ranges=spans)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--rom", type=Path, required=True)
    p.add_argument("--output", type=Path, default=Path("docs/parity/x2-wall-kick-input-source.json"))
    p.add_argument("--check", action="store_true")
    args = p.parse_args()
    data = extract(args.rom.read_bytes())
    if args.check:
        if json.loads(args.output.read_text()) != data:
            raise ValueError("Stale wall-kick source receipt")
    else:
        args.output.write_text(json.dumps(data, indent=2) + "\n", encoding="utf-8")
    print("Verified" if args.check else "Extracted", "X2 wall-kick input source")


if __name__ == "__main__":
    main()
