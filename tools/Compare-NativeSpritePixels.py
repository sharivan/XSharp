"""Compare unflipped extracted sprite pixels with native screenshots, without image dependencies.

This diagnostic matches opaque RGB at SNES five-bit precision. Searching nearby
video frames/rows establishes asset correspondence, not simulation/video parity.
Trace coordinates are unsigned native 8.8 values; poses may contain bit7.
"""
import argparse
import collections
import hashlib
import json
import re
import struct
import zlib
from pathlib import Path


def read_png(path, *, max_rows=None):
    """Return width, decoded height and row-major RGBA pixels.

    max_rows optionally limits reconstruction to the first rows of a tall
    atlas. The complete inflated scanline extent is still checked.
    """
    if max_rows is not None and max_rows < 0:
        raise ValueError("max_rows must be nonnegative.")
    encoded = path.read_bytes()
    if encoded[:8] != b"\x89PNG\r\n\x1a\n":
        raise ValueError(f"Not a PNG: {path}")
    position, compressed, palette, alpha = 8, b"", b"", b""
    while position < len(encoded):
        count = struct.unpack(">I", encoded[position:position + 4])[0]
        kind = encoded[position + 4:position + 8]
        data = encoded[position + 8:position + 8 + count]
        position += 12 + count
        if kind == b"IHDR":
            width, height, depth, color_type, _, _, interlace = struct.unpack(">IIBBBBB", data)
        elif kind == b"IDAT":
            compressed += data
        elif kind == b"PLTE":
            palette = data
        elif kind == b"tRNS":
            alpha = data
    if depth != 8 or interlace != 0 or color_type not in (2, 3, 6):
        raise ValueError("Only noninterlaced 8-bit RGB, RGBA and indexed PNGs are supported.")
    channels = {2: 3, 3: 1, 6: 4}[color_type]
    decoded, position, pixels = zlib.decompress(compressed), 0, []
    previous = bytearray(width * channels)
    if len(decoded) != height * (width * channels + 1):
        raise ValueError("Unexpected PNG scanline extent.")
    if max_rows is not None:
        height = min(height, max_rows)
    for _ in range(height):
        filter_type = decoded[position]
        row = bytearray(decoded[position + 1:position + 1 + width * channels])
        position += 1 + width * channels
        if filter_type > 4:
            raise ValueError("Unknown PNG row filter.")
        for index in range(len(row)):
            left = row[index - channels] if index >= channels else 0
            above = previous[index]
            corner = previous[index - channels] if index >= channels else 0
            prediction = left + above - corner
            distances = [abs(prediction - left), abs(prediction - above), abs(prediction - corner)]
            paeth = [left, above, corner][distances.index(min(distances))]
            row[index] = (row[index] + [0, left, above, (left + above) // 2, paeth][filter_type]) & 255
        if color_type == 6:
            pixels.extend(tuple(row[index:index + 4]) for index in range(0, len(row), 4))
        elif color_type == 2:
            pixels.extend(tuple(row[index:index + 3]) + (255,) for index in range(0, len(row), 3))
        else:
            pixels.extend(tuple(palette[index * 3:index * 3 + 3]) +
                          (alpha[index] if index < len(alpha) else 255,) for index in row)
        previous = row
    return width, height, pixels


def compare(arguments):
    import csv
    metadata = json.loads(arguments.metadata.read_text(encoding="utf-8"))
    frames = {frame.get("Index", index): frame for index, frame in enumerate(metadata["Frames"])}
    width, _, atlas = read_png(arguments.sheet)
    source_rows = collections.defaultdict(list)
    with arguments.trace.open(encoding="utf-8", newline="") as stream:
        for row in csv.DictReader(stream):
            if row["drawRequest"] == "1":
                source_rows[int(row["frame"])].append({key: int(value) for key, value in row.items()})
    samples = {}
    for index, frame in frames.items():
        points = []
        for y in range(frame["Height"]):
            for x in range(frame["Width"]):
                pixel = atlas[(frame["Top"] + y) * width + frame["Left"] + x]
                if pixel[3]:
                    points.append((x, y, tuple(channel // 8 for channel in pixel[:3])))
        samples[index] = points
    hits, best, image_count, native_hashes = [], [], 0, {}
    for file in sorted(arguments.capture_dir.glob(arguments.pattern)):
        video_frame = int(re.search(r"(\d+)$", file.stem).group(1))
        native_width, native_height, native = read_png(file)
        image_count += 1
        native_hashes[file.name] = hashlib.sha256(file.read_bytes()).hexdigest().upper()
        for lag in arguments.lags:
            for row in source_rows[video_frame + lag]:
                index = row["pose"] & 127
                frame, points = frames[index], samples[index]
                if len(points) < arguments.min_pixels:
                    continue
                pivot = frame.get("Origin", [frame.get("OriginX", 0), frame.get("OriginY", 0)])
                x = (row["x"] >> arguments.fraction_bits) - row["cx"] - pivot[0]
                y = (row["y"] >> arguments.fraction_bits) - row["cy"] - pivot[1]
                for dy in arguments.y_offsets:
                    if x < 0 or x + frame["Width"] > native_width or y + dy < 0 or y + dy + frame["Height"] > native_height:
                        continue
                    matching = sum(tuple(channel // 8 for channel in native[(y + dy + py) * native_width + x + px][:3]) == color
                                   for px, py, color in points)
                    candidate = dict(videoFrame=video_frame, actorFrame=video_frame + lag,
                                     life=row.get("life"), pose=index, pixels=len(points), matching=matching,
                                     x=x, y=y + dy, lag=lag, yOffset=dy)
                    if matching == len(points):
                        hits.append(candidate)
                    best.append(candidate)
    return dict(scope="Opaque five-bit RGB correspondence for unflipped sprites; not frame/position/occlusion parity.",
                images=image_count, matches=hits,
                best=sorted(best, key=lambda candidate: candidate["matching"] / candidate["pixels"], reverse=True)[:5],
                hashPolicy="PNG bytes unchanged; JSON/CSV line endings normalized to LF.",
                nativeScreenshots=native_hashes,
                sourceSha256={path.as_posix(): hashlib.sha256(path.read_bytes().replace(b"\r\n", b"\n")
                              if path.suffix.lower() in (".json", ".csv") else path.read_bytes()).hexdigest().upper()
                              for path in (arguments.sheet, arguments.metadata, arguments.trace)})


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--capture-dir", type=Path, required=True)
    parser.add_argument("--sheet", type=Path, required=True)
    parser.add_argument("--metadata", type=Path, required=True)
    parser.add_argument("--trace", type=Path, required=True)
    parser.add_argument("--report", type=Path, required=True)
    parser.add_argument("--pattern", default="ambient-frame-*.png")
    parser.add_argument("--lags", default="-2,-1,0,1,2", type=lambda value: [int(part) for part in value.split(",")])
    parser.add_argument("--y-offsets", default="-2,-1,0,1,2", type=lambda value: [int(part) for part in value.split(",")])
    parser.add_argument("--fraction-bits", type=int, default=8)
    parser.add_argument("--min-pixels", type=int, default=8)
    options = parser.parse_args()
    result = compare(options)
    options.report.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(json.dumps(dict(images=result["images"], fullMatches=len(result["matches"]),
                          poses=sorted({match["pose"] for match in result["matches"]}))))
