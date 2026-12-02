"""Verify and retain the common interpolated volume curve in all three SPC drivers."""
import argparse
import csv
import hashlib
import json
from pathlib import Path

REVISIONS = {"X1": ("ShittyDash.mmx", "449A00631208FBCC8D58209E66D0D488674B7FB1"),
             "X2": ("BestGame.mmx", "637079014421563283CDED6AEAA0604597B2E33C"),
             "X3": ("ZeroIsJegue.mmx", "B226F7EC59283B05C1E276E2F433893F45027CAC")}


def extract(directory):
    rows, expected = [], [0,12,25,38,51,64,76,89,102,115,128,140,153,179,204,230,255]
    for game, (name, sha1) in REVISIONS.items():
        rom = (directory / name).read_bytes()
        if hashlib.sha1(rom).hexdigest().upper() != sha1:
            raise ValueError("Unsupported " + game)
        upload = rom[:32768].index(bytes.fromhex("8402C23029FF0085000A6500AA"))
        address = int.from_bytes(rom[upload+14:upload+17], "little")
        p = ((address & 0x7F0000) >> 1) | (address & 32767)
        cursor = (((address >> 16) + rom[p+2]) & 127) * 32768 + (int.from_bytes(rom[p:p+2], "little") & 32767)
        ram, sources = bytearray(65536), []
        for _ in range(128):
            n, target = int.from_bytes(rom[cursor:cursor+2], "little"), int.from_bytes(rom[cursor+2:cursor+4], "little")
            cursor += 4
            if not n:
                break
            data = rom[cursor:cursor+n]
            if len(data) != n or target + n > 65536:
                raise ValueError("Bad driver upload")
            ram[target:target+n] = data; sources.append((target, n, cursor)); cursor += n
        else:
            raise ValueError("Unterminated driver upload")
        code = ram.index(bytes.fromhex("4BA47CFEFBC4A5EBA4F6"))
        table = int.from_bytes(ram[code+10:code+12], "little") - 1
        if list(ram[table:table+17]) != expected:
            raise ValueError("Trilogy curves differ")
        first, end = code-12, table+17
        source = next(file + first - at for at, n, file in sources if at <= first and end <= at+n)
        raw = bytes(ram[first:end]); capture = Path("docs/parity/pause-menus") / (game.lower()+"-music-volume.csv")
        samples = list(csv.DictReader(capture.open()))
        if len(samples) != 320 or {int(r["dd"]) for r in samples} != {255}:
            raise ValueError("Unreviewed pause accumulator fraction")
        rows.append(dict(game=game, romSha1=sha1, apuAddress=f"{first:04X}", fileOffset=source,
            bytes=raw.hex().upper(), sha256=hashlib.sha256(raw).hexdigest().upper(), table=f"{table:04X}", curve=expected,
            pauseCapture=str(capture).replace("\\", "/"), pauseCaptureSha256Lf=hashlib.sha256(capture.read_text().encode()).hexdigest().upper(),
            samples=320, ddLowByte=255))
    return dict(schema=1, drivers=rows, fullAmplitude=254, pausedAmplitude=102, relativePausedGain=102/254,
        scope="Static driver curve equality plus existing original APU captures. DD high-byte128 is evaluated at80FF, full-scale atFFFF. Relative gain avoids applying the normal driver attenuation twice to decoded PCM. Sub-frame phase and exact DSP quantization remain separate.")


def main():
    p = argparse.ArgumentParser(description=__doc__); p.add_argument("--rom-dir", type=Path, required=True); p.add_argument("--check", action="store_true")
    args = p.parse_args(); path = Path("docs/parity/trilogy-volume-curve-source.json")
    text = json.dumps(extract(args.rom_dir), indent=2)+"\n"
    if args.check:
        if path.read_text(encoding="utf-8") != text:
            raise ValueError("Stale trilogy curve receipt")
    else:
        path.write_text(text, encoding="utf-8")
    print("Verified" if args.check else "Extracted", "trilogy volume curve and960 retained APU samples")


if __name__ == "__main__":
    main()
