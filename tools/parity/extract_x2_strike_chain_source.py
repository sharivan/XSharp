"""Retain the first Strike Chain source review; no emulation or ROM writes.

This research receipt is separate from EnemyExtractor's runtime art export.
Neither the receipt nor recovered assembly constitutes an implemented weapon.
"""
import argparse
import hashlib
import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SHA1 = "637079014421563283CDED6AEAA0604597B2E33C"


def extract(path):
    data = Path(path).read_bytes()
    if len(data) % 32768 == 512:
        data = data[512:]
    if hashlib.sha1(data).hexdigest().upper() != SHA1:
        raise ValueError("The supported X2 USA ROM is required.")

    def read(address, count):
        offset = ((address >> 16) & 127) * 32768 + (address & 32767)
        result = data[offset:offset + count]
        if address & 32768 == 0 or len(result) != count:
            raise ValueError("Invalid bounded LoROM read.")
        return result

    def number(address, count=1):
        return int.from_bytes(read(address, count), "little")

    def span(start, end, meaning):
        raw = read(start, end - start)
        return dict(address=f"{start:06X}", length=len(raw), bytes=raw.hex().upper(),
                    sha256=hashlib.sha256(raw).hexdigest().upper(), meaning=meaning)

    for actor, trampoline, entry in [(0x0C, 0x80F995, 0x019816), (0x15, 0x80F9C2, 0x01A6A4)]:
        if number(0x80F90D + actor * 2, 2) != trampoline & 65535 or read(trampoline, 4) != b"\x22" + entry.to_bytes(3, "little"):
            raise ValueError("Unreviewed Strike Chain dispatch binding.")
    if number(0x06AF67) != 0x0C or number(0x06AF72) != 0x15:
        raise ValueError("Unreviewed selected-weapon mapping.")
    table = number(0x2FA000 + 0x47 * 3, 3)
    if table != 0x2FEEF4 or number(table, 2) != 22:
        raise ValueError("Unreviewed animation selector extent.")
    palettes = []
    for role, resource, base in [("Projectile", 0x4C, 0x30), ("Player", 0x10C, 0)]:
        descriptor = 0x060000 | number(0x06817A + resource, 2)
        # Four-byte record: count, bank05 pointer16, destination color.
        colors = 0x050000 | number(descriptor + 1, 2)
        count = number(descriptor)
        if count != 16 or number(descriptor + 4) != 0:
            raise ValueError("Unreviewed palette program extent.")
        palettes.append(dict(role=role, resource=resource, descriptor=f"{descriptor:06X}",
                             source=f"{colors:06X}", cgramColor=base + number(descriptor + 3),
                             hex=read(colors, count * 2).hex().upper()))
    return dict(schema=1, game="X2", weapon="strike_chain", romSha1=SHA1,
                status="Static source receipt for the native controller and host adapters; no full original-game parity claim",
                ordinary=dict(actor=0x0C, entry="019816", speed=1024, extensionTimer=16),
                charged=dict(actor=0x15, entry="01A6A4", speed=1536, extensionTimer=18),
                energy=dict(selection=0x0C, ordinaryInitial=number(0x06AF34, 2),
                            chargedAdditional=number(0x06AF4A, 2),
                            chargedInitial=number(0x06AF34, 2) + number(0x06AF4A, 2),
                            ordinaryImpact=128, chargedImpact=16,
                            note="Initial base plus additional charge are discounted separately. Actor-side impact debits use helmet+body helper08E2BA; charged additional cost zero does not waive the base."),
                graphics=dict(assembly=0x47, dmaTable="05A068", animationTable=f"{table:06X}", selectors=11),
                palettes=palettes, source=[
                    span(0x80F90D, 0x80F9EA, "Weapon directory and trampolines."),
                    span(0x00D0F0, 0x00D107, "Outer weapon dispatcher snapshots integer XY to22/24 every update, including return/carry updates without a terrain probe."),
                    span(0x019816, 0x019C7A, "Ordinary chain dispatch and shared rope/player/terrain helpers."),
                    span(0x01A6A4, 0x01A8DE, "Charged chain dispatch, debit/refund and attachment paths."),
                    span(0x06AF22, 0x06AF82, "Admission/cost/actor routing tables."),
                    span(0x08C43E, 0x08C452, "Selected chain0C with active shot count and1F35 ownership synthesizes Shot to retain the firing pose."),
                    span(0x01892B, 0x018963, "Shared gun placement."),
                    span(0x01849D, 0x0184E7, "Small actor03 rope link: animation, shared coordinates and removal sentinel."),
                    span(0x08B888, 0x08B902, "Common initial base and additional charge subtraction, with distinct armor discounts."),
                    span(0x08E2BA, 0x08E2C9, "Actor-side helmet+body debit discount."),
                    span(0x01D386, 0x01D397, "Attached drop bypasses its own terrain probe."),
                    span(0x01D3ED, 0x01D42A, "Attached drops use collision descriptorE282 and retain normal player collection."),
                    span(0x06E26E, 0x06E286, "Item descriptors, including attached half-extents16/6."),
                    span(0x00CB7E, 0x00CBDA, "Selected weapon projectile/player palette requests."),
                    span(table, table + 22, "Eleven relative animation entry offsets.")])


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--rom", type=Path, default=ROOT / "XSharp/Assets/ROMs/BestGame.mmx")
    parser.add_argument("--output", type=Path, default=ROOT / "docs/parity/x2-strike-chain/source.json")
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    text = json.dumps(extract(args.rom), indent=2) + "\n"
    if args.check:
        if args.output.read_text(encoding="utf-8") != text:
            raise ValueError("Strike Chain source receipt differs from the supported ROM.")
        print("Strike Chain source receipt matches the supported ROM.")
    else:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(text, encoding="utf-8")
        print("Extracted the Strike Chain source receipt; no full original-game parity claim.")


if __name__ == "__main__":
    main()
