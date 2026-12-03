"""Check a reviewed Hadouken screenshot association without asserting XY parity."""
import json
from pathlib import Path
import runpy


def main():
    root = Path(__file__).resolve().parents[2]
    read = runpy.run_path(str(root / "tools/Compare-NativeSpritePixels.py"))["read_png"]
    assets = root / "XSharp.Assets.X1/Techniques"
    metadata = json.loads((assets / "HadoukenProjectileX1.json").read_text())
    width, _, atlas = read(assets / "HadoukenProjectileX1.png")
    screen_width, _, screen = read(root / "docs/parity/secret-techniques/x1-hadouken-native.png")
    frame = metadata["Frames"][2]
    matched = total = 0
    for y in range(frame["Height"]):
        for x in range(frame["Width"]):
            color = atlas[(frame["Top"] + y) * width + frame["Left"] + x]
            if not color[3]:
                continue
            sx = 169 + x - frame["Origin"][0]
            sy = 156 + y - frame["Origin"][1]
            reference = screen[sy * screen_width + sx]
            # The original core's RGB565 green conversion differs from the
            # exporter's RGB888 expansion. Compare the original five-bit channels.
            matched += tuple(c >> 3 for c in color[:3]) == tuple(c >> 3 for c in reference[:3])
            total += 1
    if (matched, total) != (237, 237):
        raise ValueError(f"Hadouken palette/OAM reference mismatch: {matched}/{total}")
    print("Hadouken screenshot association: 237/237 opaque pixels; not a position/latency comparison")


if __name__ == "__main__":
    main()
