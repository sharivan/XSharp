"""Measure the three attract-mode input readers without exporting movie data."""
import argparse
from dataclasses import dataclass
from hashlib import sha1
import json

import annotated_routines as asm
from native_object_programs import intervals, snes, word
from native_probe import Probe


DEST = asm.ROOT/"docs/parity/native-attract-inputs"
HEADER = 0x7F8406
PAIRS = 0x7F8440
PREFIX = PAIRS-HEADER
LIMIT = 0x1BFE


@dataclass(frozen=True)
class Profile:
    table: int
    bank: int
    loader: int
    stage_jobs: int
    entry: int
    input_word: int
    random: int
    clock: int
    stage: int
    checkpoint: int
    review: str


PROFILES = {
    "X1": Profile(0x868878, 0x8C, 0x80901C, 0x80B301, 0x80E2D2, 0x0BDE, 0x0BA6,
                  0x0B9C, 0x1F7A, 0x1F81, "x1-shared-80e3df"),
    "X2": Profile(0x068745, 0x0C, 0x008C2C, 0x00AFB6, 0x00E28B, 0x0A0E, 0x09D6,
                  0x09CC, 0x1FAD, 0x1FB4, "x2-shared-008fdb"),
    "X3": Profile(0x0687FB, 0x0C, 0x0089EC, 0x00B47A, 0x0588B2, 0x0A0E, 0x09D6,
                  0x09CC, 0x1FAE, 0x1FB5, "x3-service-0588b2"),
}


def unpack(first, second):
    """The effective countdown of zero is 256 DEC operations."""
    high = first & 0xCF | second >> 2 & 0x10
    low = first & 0x30 | second & 0x80
    return high << 8 | low, second & 63 or 256


def describe(data):
    """Accept the bounded records on the three revisions, including the final lookahead."""
    if len(data) < PREFIX+4:
        raise ValueError("Truncated header or first pair")
    length = int.from_bytes(data[7:9], "little")
    if not 2 <= length <= LIMIT or length & 1 or len(data) < PREFIX+length+2:
        raise ValueError("Bad declared length or missing countdown lookahead")
    runs = [unpack(data[i], data[i+1]) for i in range(PREFIX, PREFIX+length, 2)]
    duration = sum(d for _, d in runs)
    first_word = previous = data[PREFIX] << 8
    changes = edge_visits = edge_bits = inactive = zero = 0
    for i, (keys, n) in enumerate(runs):
        zero += n == 256
        visits = n-(i == 0)
        if visits:
            rising = keys & ~previous
            changes += keys != previous
            edge_visits += bool(rising)
            edge_bits += rising.bit_count()
            if not keys:
                inactive += visits
            previous = keys
    return dict(stage=data[5], checkpoint=data[6], clock=data[4],
                pairBytes=length, pairs=len(runs), zeroCounts=zero,
                minimum=min(n for _, n in runs), maximum=max(n for _, n in runs),
                visits=1+duration, ordinary=duration-1, neutralOrdinary=inactive,
                changes=changes, risingVisits=edge_visits, risingBits=edge_bits,
                setupNonzero=bool(first_word), setupRewritesDecoded=first_word != runs[0][0],
                postEndCount=data[PREFIX+length+1] & 63)


def catalogue(game, image):
    if sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Unrecognized revision for the title input reader")
    p = PROFILES[game]
    entries = 1 if game == "X1" else 3
    starts = [word(image, p.table+2*i) for i in range(entries)]
    lengths = [1+word(image, p.table+2*(entries+i)) for i in range(entries)]
    if len(set(zip(starts, lengths))) != 1 or starts[0] < 0x8000:
        raise ValueError("Check selector aliases and LoROM window")
    start = p.bank << 16 | starts[0]
    rom = min(lengths[0], 0x10000-starts[0])
    if lengths[0]-rom != int(game == "X1"):
        raise ValueError("Unexpected movement across the bank end")
    detail = describe(asm.read(image, start, rom))
    return dict(game=game, romSha1=asm.REVISIONS[game], table=asm.label(p.table), entries=entries,
                source=asm.label(start), romBytes=rom, moved=lengths[0], first=asm.label(start+PREFIX),
                lastCount=asm.label(start+PREFIX+detail["pairBytes"]+1), **detail,
                spans=intervals(image, [(p.table, 4*entries), (start, rom)]))


def load(image, report, selector):
    """Run from PHB through the handoff to the stage request (before JSR on X1)."""
    g = report["game"]
    p = PROFILES[g]
    modulus = 2 if g == "X1" else 3
    if not 0 <= selector < modulus:
        raise ValueError("Unreviewed title counter")
    cpu = Probe(image, db=p.table >> 16)
    cpu.put(0x7EFFC7, selector)
    cpu.put(0, 0xB6)  # Distinguish the X1 wrapped read from another file byte.
    cpu.put(HEADER-1, 0x7D)
    cpu.put(HEADER+report["moved"], 0x7D)
    boundary = 0x809070 if g == "X1" else p.stage_jobs
    cpu.run(p.loader, stop={boundary}, limit=8300)
    source = asm.read(image, snes(report["source"]), report["romBytes"])
    expected = source+(b"\xB6" if g == "X1" else b"")
    received = bytes(cpu.byte(HEADER+i) for i in range(len(expected)))
    if (cpu.pc != boundary or expected != received or
            (cpu.byte(HEADER-1), cpu.byte(HEADER+len(expected))) != (0x7D, 0x7D) or
            (cpu.db, cpu.m, cpu.ix, cpu.d, cpu.s) != (p.table >> 16, 8, 8, 0, 0x1FF) or
            (cpu.byte(p.stage), cpu.y) != (report["stage"], 4+2*report["stage"]) or
            cpu.byte(0x7EFFC7) != (selector+1) % modulus):
        raise ValueError(f"{g} loader disagrees with the paired directory at index {selector}")
    return cpu


def controller(cpu, p):
    return tuple(cpu.word(p.input_word+offset) for offset in (0, 2, 4))


def replay(image, report):
    """Check the live reader after every uninterrupted call, without the scene scheduler."""
    game = report["game"]
    p = PROFILES[game]
    data = asm.read(image, snes(report["source"]), report["romBytes"])
    cpu = load(image, report, 0)
    original = 0x86AB
    cpu.put(p.random, original, 2)
    cpu.put(p.input_word, 0xA5F0, 2)
    cpu.run(p.entry)
    previous = data[PREFIX] << 8
    if (controller(cpu, p) != (previous,)*3 or cpu.word(0x7F8402) != original or
            cpu.byte(0x7F8400) != 2 or cpu.word(0x7F8408) or cpu.byte(0x7F8401) != data[PREFIX+1] & 63 or
            cpu.word(p.random) != (word(image, snes(report["source"])) if game == "X1" else original) or
            (cpu.byte(p.clock), cpu.byte(p.stage), cpu.byte(p.checkpoint)) != tuple(
                report[key] for key in ("clock", "stage", "checkpoint"))):
        raise ValueError(f"{game} header setup mismatch")
    cpu.put(p.random, 0x5052, 2)
    count = 1
    for cursor in range(0, report["pairBytes"], 2):
        start = PREFIX+cursor
        keys, duration = unpack(data[start], data[start+1])
        for remaining in range(duration-(cursor == 0), 0, -1):
            cpu.run(p.entry)
            count += 1
            if (controller(cpu, p) != (keys, previous, keys & ~previous) or
                    (cpu.byte(0x7F8400), cpu.word(0x7F8408), cpu.byte(0x7F8401)) != (2, cursor, remaining & 255)
                    or (cpu.m, cpu.ix, cpu.d, cpu.db, cpu.s) != (8, 8, 0, p.table >> 16, 0x1FF)):
                raise ValueError(f"{game} mismatch at visit {count}, byte index {cursor}")
            previous = keys
    cpu.run(p.entry)
    count += 1
    if (count != report["visits"] or controller(cpu, p) != (0, 0, 0) or
            (cpu.byte(0x7F8400), cpu.word(0x7F8408), cpu.byte(0x7F8401)) !=
            (4, report["pairBytes"], report["postEndCount"]) or cpu.word(p.random) != original):
        raise ValueError(f"{game} terminal cursor, seed or input mismatch")
    cpu.put(p.input_word, 0xBE52, 2)
    cpu.put(p.random, 0x5042, 2)
    cpu.run(p.entry)
    if controller(cpu, p) != (0, 0, 0) or cpu.word(p.random) != 0x5042:
        raise ValueError(f"{game} state four must only clear input")
    return count


def locate(report, image, position):
    """Classify a file byte without disclosing controller sequences."""
    table = asm.offset(snes(report["table"]))
    count = report["entries"]
    if table <= position < table+4*count:
        pair = (position-table)//2
        return dict(kind="moveSizeMinusOne" if pair >= count else "sourceOffset", selector=pair % count)
    base = asm.offset(snes(report["source"]))
    offset = position-base
    if not 0 <= offset < report["romBytes"]:
        raise ValueError("Outside the title move")
    if offset < PREFIX:
        key = {0: "seed", 1: "seed", 2: "cursorSlot", 3: "cursorSlot", 4: "clock", 5: "stage",
               6: "checkpoint", 7: "length", 8: "length", PREFIX-1: "setupDiscardedLow"}
        last = {"X1": 0x22, "X2": 0x29, "X3": 0x27}[report["game"]]
        default = "progression" if 10 <= offset <= last else "otherHeader"
        if report["game"] == "X3" and offset == last:
            default = "readWithoutStore"
        return dict(kind=key.get(offset, default), offset=offset)
    if offset < PREFIX+report["pairBytes"]:
        index = (offset-PREFIX)//2
        return dict(kind="durationAndFlags" if offset & 1 else "buttons", pair=index)
    if offset == PREFIX+report["pairBytes"]+1:
        return dict(kind="terminalLookahead")
    return dict(kind="copiedOnly", offset=offset)


def render_game(d):
    g = d["game"]
    p = PROFILES[g]
    source = snes(d["source"])
    extra = {
        "X1": "The caller discards the selector with LDA #$0000, despite rotating a counter modulo two. "
              "The move wraps its source index after $8C:FFFF. Its 8,193rd read uses the low WRAM "
              "mirror at $8C:0000. The ROM receipt ends at $8C:FFFF. On setup the original seed is "
              "saved before the header word replaces it.",
        "X2": "The three word offsets alias, as do the three counts. The earlier scene instruction "
              "at $00:8E98 writes the header seed. The reader itself only saves the live word. See "
              "[the loader](../native-code/x2/x2-additional-checkpoints-06.md) and the full "
              "[state zero review](../native-code/x2/x2-shared-00e4d5.md).",
        "X3": "The three word offsets alias, as do their counts. The [scene](../native-code/x3/"
              "x3-service-0089f3.md) writes the header seed at $00:8C5B. The reader only saves the "
              "live word. It reads progression byte $842D without a corresponding store. Its last "
              "two clears use DBR $7F and leave bank-zero $1FAF and $1FB2 intact.",
    }[g]
    lines = [
        f"# {g} title input reader", "", f"USA SHA-1 `{d['romSha1']}`. "
        f"[Annotated assembly](../native-code/{g.lower()}/{p.review}.md) and [receipts]({g.lower()}.json).", "",
        "| Item | SNES | File offset | Use |", "| --- | --- | --- | --- |",
    ]
    for name, address, use in (
            ("Move preparation", p.loader, "D zero, byte registers and DBR matching the table bank"),
            ("Paired directory", p.table, f"{d['entries']} near offset(s), then as many counts minus one"),
            ("Header", source, f"WRAM $7F:8406, stage {d['stage']:02X}, checkpoint {d['checkpoint']:02X}, "
                               f"clock ${d['clock']:02X}"),
            ("First pair", source+PREFIX, f"{d['pairBytes']} bytes at $7F:8440"),
            ("Last duration read", snes(d["lastCount"]), "Read after cursor advance and before the stop check"),
            ("Staging", p.stage_jobs, f"Y=${4+d['stage']*2:02X} at entry"),
            ("Input", p.entry, f"Current, previous and new words at ${p.input_word:04X}, "
                               f"${p.input_word+2:04X}, ${p.input_word+4:04X}")):
        lines.append(f"| {name} | `{asm.label(address)}` | `{asm.offset(address):06X}` | {use} |")
    lines += ["", extra, "", "## Uninterrupted calls", "",
              f"The stored counts range from {d['minimum']} to {d['maximum']} effective calls. "
              f"Zero counts occur {d['zeroCounts']} times. The first word on setup is "
              f"{'nonzero' if d['setupNonzero'] else 'zero'}. The overwrite "
              f"{'changes' if d['setupRewritesDecoded'] else 'preserves'} the initially decoded value "
              "on this particular input.", "",
              f"Of {d['ordinary']:,} ordinary visits, {d['neutralOrdinary']:,} emit a zero current word. "
              f"The word changes {d['changes']:,} times. There are {d['risingBits']:,} new bits on "
              f"{d['risingVisits']:,} visits. These figures exclude setup and terminal clearing. "
              f"Visit {d['visits']:,} restores the saved seed to ${p.random:04X}, enters state four "
              f"and clears all words. The speculative count retained there is ${d['postEndCount']:02X}.", "",
              "See the [shared format and test boundary](README.md).", ""]
    return "\n".join(lines)


def documents(reports):
    files = {}
    lines = [
        "# Attract-mode input counts", "",
        "These are calls to the title demonstration reader in each supplied USA image. The scene can omit "
        "a call, divert through another routine, or leave early on death or interruption. The counts assume "
        "continuous admission. A clock in rendered frames requires a scheduler trace.", "",
        "| Game | Source | ROM bytes copied | MVN bytes | Pairs | Ordinary reads | Visits through stop |",
        "| --- | --- | ---: | ---: | ---: | ---: | ---: |",
    ]
    for g, d in reports.items():
        k = g.lower()
        files[k+".json"] = json.dumps(d, indent=2)+"\n"
        files[k+".md"] = render_game(d)
        lines.append(f"| [{g}]({k}.md) | `{d['source']}` | {d['romBytes']:,} | {d['moved']:,} | "
                     f"{d['pairs']:,} | {d['ordinary']:,} | {d['visits']:,} |")
    lines += [
        "", "## Count the visits", "",
        "The move starts at $7F:8406. The header supplies the stage at +5, checkpoint at +6 and a "
        "little-endian byte length at +7. The cursor at $8408 counts by two relative to $8440. "
        "Offsets into the program-bank dispatch table are 0, 2 and 4.", "",
        "1. **Setup** reads the first pair, loads its duration, saves a seed and clears the cursor. "
        "A final unaligned word read at $843F with mask $FF00 writes the same word to current, previous "
        "and rising input. This replaces the provisional button decode. Setup uses one visit of the first pair.",
        "2. **Countdown** decrements an eight-bit counter. Zero at entry wraps to 255. Expiry advances "
        "the 16-bit cursor and fetches the next count before checking equality with $1BFE or an unsigned "
        "cursor at least equal to the declared byte length. For an admitted pair (a,b), the high button "
        "byte is `(a & $CF) | ((b >> 2) & $10)`. The low byte is `(a & $30) | (b & $80)`. "
        "The rising word is current AND complement of previous. Duration comes from bits 0 through 5 of b.",
        "3. **Stop** restores the seed and clears all three input words on the expiration visit. "
        "Subsequent calls clear the words again without repeating the restore. Total visits through "
        "the first stop equal one plus the sum of effective durations. The terminal lookahead is a single "
        "byte beyond the unused first byte of the next pair.", "",
        "## Verification and limits", "",
        "`python -B tools/parity/native_attract_inputs.py --write --execute-all` verifies the input "
        "images, executes every valid title selection and follows each distinct reader to its first stop. "
        "It checks the three words, countdown, cursor and state on every admitted input, then checks a "
        "second clear with a different seed. Run without `--write` to check the reports. "
        "The receipts include the whole ROM transfer and the directory. The address lookup distinguishes "
        "fields, controls, the last count read and bytes only copied. This leaves the purpose of unused "
        "bytes open. No movie or controller stream is exported.", "",
        "For X3, [the power-on trace](movie.md) follows checkpoint 1 through seven reads. "
        "The first input is accepted on visit 176 at frame 11930. The [CPU setup]"
        "(../native-code/x3/x3-shared-008c65.md) explains the sweep and READY transition.", "",
        "A [longer opening trace](intro.md) identifies the high byte left in camera scratch. "
        "The [first natural exit](exit.md) follows all 6,417 X3 calls across 6,419 video frames. "
        "The [switch to Zero](zero.md) measures both Y stores, the interrupted reader and forced blank.", "",
        "The [X2 demonstration](x2-playback.md) has 5,833 reader entries on 5,877 active video frames. "
        "The [X1 demonstration](x1-playback.md) has 8,976 inferred reads on 9,587 active frames. "
        "The X1 frame samples include 93 extra Fire Wave edges after the reader and two admissions of "
        "the first checkpoint marker.", "",
        "XSharp's `DemoController` consumes external recordings through `BaseEngine`. That API alone "
        "does not establish the title reader's first-word rule or admission gates. Compare actual input "
        "words immediately before and after the first accepted call and the final active pass in a title trace.",
        ""]
    files["README.md"] = "\n".join(lines)
    return files


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    parser.add_argument("--execute-all", action="store_true")
    args = parser.parse_args()
    reports = {}
    for g in PROFILES:
        image = asm.load_game(g)
        reports[g] = catalogue(g, image)
        if args.execute_all:
            for selector in range(1, 2 if g == "X1" else 3):
                load(image, reports[g], selector)
            print(g, replay(image, reports[g]), "visits through the first stop")
    asm.verify(documents(reports), DEST, args.write)
    print("Verified the title inputs on all three revisions.")


if __name__ == "__main__":
    main()
