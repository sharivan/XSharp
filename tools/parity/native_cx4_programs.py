"""Review X2 and X3 USA HG51B programs separately from host 65C816 instructions."""
from collections import Counter
from dataclasses import dataclass
from functools import cache
from hashlib import sha1
import json
import struct

import annotated_routines as asm
import native_cx4_inputs as inputs


DEST = asm.ROOT/"docs/parity/native-cx4-programs"
BASE = 0x028000
PAGE_BYTES = 512
WORDS = (237, 183, 234, 246, 155, 251, 230, 191, 251, 155, 254, 141, 152, 207, 164, 0)
NAMES = {1: "MULH", 2: "MULL", 3: "MDR", 8: "ROM", 12: "RAM", 19: "MAR", 28: "DPR",
         32: "PC", 40: "P", 46: "ROMBUS", 47: "RAMBUS"}
CONSTANTS = (0, 0xFFFFFF, 0x00FF00, 0xFF0000, 0x00FFFF, 0xFFFF00, 0x800000, 0x7FFFFF,
             0x008000, 0x007FFF, 0xFF7FFF, 0xFFFF7F, 0x010000, 0xFEFFFF, 0x000100, 0x00FEFF)
IMPLICIT = {0x00: "NOP", 0x1C: "WAIT", 0x3C: "RTS", 0x40: "INC", 0xF8: "CLEAR", 0xFC: "HALT"}
ARITH = {0x48: "CMPR", 0x50: "CMP", 0x80: "ADD", 0x88: "SUBR", 0x90: "SUB", 0x98: "MUL",
         0xA0: "XNOR", 0xA8: "XOR", 0xB0: "AND", 0xB8: "OR",
         0xC0: "SHR", 0xC8: "ASR", 0xD0: "ROR", 0xD8: "SHL"}
TRANSFERS = ("", "Z", "C", "N", "V")
SHIFT = (0, 1, 8, 16)
CHECKED_FIELDS = {0x083B: (0xBC28, 0xBC08), 0x0AC4: (0x6428, 0x6408)}


def snes(index):
    """A page:PC pair packed as an integer. PC counts words, the SNES bus counts bytes."""
    if not 0 <= index < 0x1000:
        raise ValueError("Outside the surveyed CX4 pages")
    return BASE+2*index


def location(index):
    return f"{index >> 8:02X}:{index & 255:02X}"


def register(number):
    if 0x50 <= number < 0x60:
        return f"K${CONSTANTS[number-0x50]:06X}"
    if 0x60 <= number <= 0x7F:
        return f"R{number & 15}"
    if number not in NAMES:
        raise ValueError(f"Unassigned CX4 register {number:02X}")
    return NAMES[number]


@dataclass(frozen=True)
class Instruction:
    name: str
    args: str = ""
    effect: str = ""
    test: str = ""
    far: bool = False

    def display(self):
        return (self.name+" "+self.args).rstrip()


@cache
def decode(word):
    """Reject reserved classes. Group decoding follows the HG51B opcode fields."""
    if not 0 <= word < 65536:
        raise ValueError("Expected a 16-bit HG51B instruction")
    h, lo = divmod(word, 256)
    group, pair = h & 0xFC, h & 0xF8
    imm = f"#${lo:02X}"
    if group in IMPLICIT:
        op = IMPLICIT[group]
        return Instruction(op, "MAR" if op == "INC" else "",
                           {"NOP": "No register change.", "INC": "Advance external address by one byte.",
                            "WAIT": "Finish pending external access.", "CLEAR": "Clear A, P, RAM latch and DPR.",
                            "HALT": "Halt until next request.", "RTS": "Restore page and PC from stack."}[op])
    if 0x08 <= group <= 0x18 or 0x28 <= group <= 0x38:
        op = "JSR" if h & 32 else "JMP"
        test = TRANSFERS[((group & 31)-8)//4]
        far = bool(h & 2)
        action = "Save return and branch" if op == "JSR" else "Branch"
        effect = action+(" if "+test+" is set" if test else "")+(" via P." if far else " within page.")
        return Instruction(op+("."+test if test else ""), ("P:" if far else "")+f"${lo:02X}", effect, test, far)
    if group == 0x24:
        flag = "VCZN"[h & 3]
        return Instruction("SKIP", f"{flag}={lo & 1}", "Skip one word on equality.", flag)
    if h in (0x59, 0x5A):
        bits = 8 if h == 0x59 else 16
        return Instruction("SXB" if bits == 8 else "SXW", "A", f"Sign extend {bits} bits. Set NZ.")
    if pair == 0x60:
        dest = ("A", "MDR", "MAR", "P")[h & 3]
        source = imm if h & 4 else (f"R{lo & 15}" if dest == "P" else register(lo & 127))
        effect = "Load next far page." if dest == "P" else "Copy without changing flags."
        if source in ("ROMBUS", "RAMBUS"):
            effect = "Start external read at MAR."
        return Instruction("LD", f"{dest}, {source}", effect)
    if pair in (0x68, 0xE8) and h & 3 != 3:
        source = f"[DPR+${lo:02X}]" if h & 4 else "[A]"
        latch = f"RAM.{h & 3}"
        if pair == 0x68:
            return Instruction("RDRAM", f"{latch}, {source}", "Read internal byte into latch.")
        return Instruction("WRRAM", f"{source}, {latch}", "Write internal byte from latch.")
    if pair == 0x70:
        return Instruction("RDROM", f"#${word & 1023:03X}" if h & 4 else "A", "Select a 24-bit data ROM word.")
    if h in (0x7C, 0x7D):
        return Instruction("LD", ("PL, "+imm) if h == 0x7C else f"PH, #${lo & 127:02X}",
                           "Replace only the indicated bits of P.")
    if pair in ARITH:
        name = ARITH[pair]
        if h & 4:
            right = f"#{lo & 31}" if h >= 0xC0 else imm
        else:
            right = register(lo & 127)
        if h >= 0xC0:
            return Instruction(name, f"A, {right}", "Shift or rotate A. Set NZ.")
        if name == "MUL":
            return Instruction(name, f"A, {right}", "Signed product into MULH:MULL.")
        left = "A" if h & 3 == 0 else f"A<<{SHIFT[h & 3]}"
        effect = {"CMP": "Test left minus right. Set NZCV.", "CMPR": "Test right minus left. Set NZCV.",
                  "ADD": "Add into A. Set NZCV.", "SUB": "Subtract right from left into A. Set NZCV.",
                  "SUBR": "Subtract left from right into A. Set NZCV."}.get(name, "Logical result in A. Set NZ.")
        return Instruction(name, f"{left}, {right}", effect)
    if h in (0xE0, 0xE1):
        target = register(lo & 127)
        note = "Start external write at MAR." if target.endswith("BUS") else "Copy without changing flags."
        return Instruction("ST", f"{target}, {'A' if h == 0xE0 else 'MDR'}", note)
    if group == 0xF0:
        return Instruction("SWAP", f"A, R{lo & 15}", "Exchange A with a general register.")
    raise ValueError(f"Unsupported HG51B encoding ${word:04X}")


def words(image):
    block = asm.read(image, BASE, len(WORDS)*PAGE_BYTES)
    return struct.unpack("<4096H", block)


def program(image):
    result = {}
    table = words(image)
    for page, count in enumerate(WORDS):
        for i in range(256):
            pc = (page << 8) + i
            opcode = table[pc]
            if (opcode == 0xFFFF) != (i >= count):
                raise ValueError(f"Different page boundary at {location(pc)}")
            if i < count:
                result[pc] = decode(opcode)
    return result


# The same locations apply to both revisions. The two changed immediates are shown separately.
ANNOTATIONS = {
    0x0222: "Command 22. Use page 04 for left and right horizontal window boundaries.",
    0x02D9: "Tangent lookup. Only the low angle byte survives.",
    0x02DF: "Reflect angle 128 through 255 using 255 minus the input byte.",
    0x02E3: "Lookup word 300 plus the reflected or original angle, in hex.",
    0x0400: "Save R0 in R14 before lookup. R0 is scratch for both angles.",
    0x0405: "Shift the signed left tangent from 16 fractional bits to eight for R8.",
    0x0409: "Shift the signed right tangent for R9. A negative remainder rounds down.",
    0x040B: "Initialize the row pointers R10 and R11 at internal 800 and 900 hex.",
    0x0410: "Convert the X origin from pixels into the accumulator units in R12.",
    0x0413: "Add the right offset in subpixels. R13 need not start at R12.",
    0x0416: "Height is anchor Y minus scroll Y. C means the anchor is at or below the top.",
    0x041A: "For a negative height advance both positions once more than its magnitude.",
    0x0425: "Repeat through zero. Stop on the first decrement with N set.",
    0x0429: "Compare 223 against the nonnegative height. Larger values use prefix only.",
    0x0430: "Initialize remaining rows with 224 minus the height. The loop includes zero.",
    0x0432: "Add both slopes before emitting a row. Clamp each signed sum at zero.",
    0x0438: "Save the clipped left edge. The check at 04:40 can overwrite both edges.",
    0x043F: "Save the clipped right edge at the same row of the adjacent page.",
    0x0441: "Advance both row pointers. R15 still counts body iterations through zero.",
    0x044D: "Clamp a negative accumulator to zero before the next addition.",
    0x0452: "Convert to integer X, remove the camera offset, clip to 0 through 255.",
    0x045C: "Compare in subpixels. A left edge at or past scroll plus 256 disables the row.",
    0x0463: "If left is at or behind the near edge, disable only if right is too.",
    0x0466: "Restart at row 223. Write through 255 even if the body reached these rows.",
    0x047F: "No prefix at zero height. Positive heights through 223 include the anchor row.",
    0x0485: "Cap the leading disabled count at 224 writes including counter zero.",
    0x0494: "Overwrite both edge bytes with the disabled pair 255 and 0.",
    0x020D: "Command 0D. Use page 09 to scale two signed words by R2 over their length.",
    0x0210: "Command 10. Convert an angle and a signed word speed to two components.",
    0x0213: "Command 13. Use the full speed in R1. Return products shifted by eight.",
    0x0215: "Command 15. Extend both low input words before computing the length.",
    0x021D: "Discard twelve fractional bits of the root. Return the integer in R0.",
    0x021F: "Command 1F. Heading in R2 from the signed words in R0 and R1.",
    0x0232: "Save the low 24 bits of the square sum for a fixed-point square root.",
    0x0234: "Zero returns immediately. Do not enter the leading-zero loop.",
    0x0238: "Use the data ROM shortcut for multiples of 256 below 65536.",
    0x023E: "At most 24 bit pairs, including twelve fractional result bits.",
    0x023F: "Feed two high bits at a time from R3 into R2.",
    0x0247: "Skip a leading zero pair without appending a root bit.",
    0x024B: "Open one bit in the partial root R1.",
    0x0253: "Trial subtraction of four times the previous root plus one.",
    0x0254: "C set accepts the subtraction. Otherwise keep the previous remainder.",
    0x0259: "Save the smaller remainder and set the low root bit.",
    0x0267: "Return the fixed-point root. Command 15 keeps its integer part.",
    0x026C: "High byte of a nonzero 16-bit radicand divisible by 256.",
    0x026F: "Shift the 48-bit R2:R3 pair twice. R2 receives the next two bits.",
    0x0282: "Insert a one from the outgoing high bit of R3.",
    0x0288: "Read square root word at $100 plus the reduced radicand.",
    0x028C: "Signed division. R3 and R4 receive magnitudes of numerator and divisor.",
    0x0295: "Initial remainder zero. R3 doubles as the quotient shift register.",
    0x0298: "Process one of 24 numerator bits, starting at bit 23.",
    0x02A6: "Subtract the divisor. C means no borrow and accepts equality.",
    0x02AB: "Set the low quotient bit after accepting the subtraction.",
    0x02B3: "Opposite signs require a negative quotient. R0 and R1 retain the signs.",
    0x02B6: "Z from the sign mask survives the load of the quotient.",
    0x02B9: "Advance by a quarter turn for the X component.",
    0x02BA: "Vertical component enters here without the quarter turn.",
    0x02BD: "One full turn is 512 units. Keep nine bits.",
    0x02C9: "Mirror the second quadrant across index 127.",
    0x02CF: "Mirror the fourth quadrant before the lookup and negation.",
    0x02D5: "Read a positive quarter wave coefficient at $200 plus the folded index.",
    0x02D7: "Logical right shift precedes any negation. Index 111 has low byte 1.",
    0x02E8: "Negate A before shifting a reflected tangent. Also used for division magnitudes.",
    0x03DB: "Command 13 retains all 24 speed bits in R1.",
    0x03E2: "Multiply the signed reduced X coefficient by R1.",
    0x03E9: "R2 receives product bits 8 through 31. The host reads its upper word.",
    0x03F4: "R3 receives the corresponding vertical component.",
    0x0900: "Command 0D. Preserve sign-extended components in R8 and R9.",
    0x0911: "R11 receives bits 4 through 27 of X times the input scale.",
    0x091B: "R12 receives the second product reduced in the same way.",
    0x0920: "Recompute the fixed-point length from the two input words.",
    0x0923: "A length of exactly 16 uses the products already shifted by four.",
    0x092A: "First scaled component divided by the integer length.",
    0x0933: "Return second component in R4 and the saved first component in R3.",
    0x093C: "Command 10 treats the speed as a signed 16-bit word.",
    0x0946: "Arithmetic shift after the X coefficient has acquired its sign.",
    0x094E: "R2 receives bits 16 through 39 of the signed X product.",
    0x0959: "R3 receives bits 16 through 39 of the signed up product.",
    0x095B: "Command 1F preserves signs in R8 and R9 for quadrant selection.",
    0x0966: "Use the truncated nonnegative length as divisor.",
    0x096D: "Subtract one even when up is zero. At radius one the quotient is -1.",
    0x0974: "Read the low ten address bits of $280 plus the signed quotient.",
    0x0976: "The high byte supplies the first-quadrant angle.",
    0x0982: "Negative X with nonnegative up selects 256 minus the angle.",
    0x0988: "Nonnegative X with negative up selects 512 minus the angle.",
    0x098C: "Return the raw heading. 512 remains distinct from zero for the host.",
    0x098E: "Sum of the two low 24-bit squares. The caller chooses the output scale.",
    0x0998: "The sum wraps here before taking the square root.",
    0x0800: "Append. Reuse the existing buffer and jump directly to setup.",
    0x0801: "Clear. Form an internal byte pointer to $300.",
    0x0806: "R13 counts $240 groups of four consecutive bytes.",
    0x0809: "First store in one iteration of the 2304-byte clear.",
    0x0813: "Skip the loop back when R13 becomes zero.",
    0x0815: "Join both entries. Select page $0A for the far calls.",
    0x0818: "DPR=$280 for local coordinates, saved registers and count.",
    0x081A: "Start at the 24-bit segment list published by the host in R0.",
    0x081D: "Resolve low angle byte. Copy the factor pair to R6 and R7.",
    0x0823: "Resolve middle angle byte. Copy to R8 and R9.",
    0x0829: "Resolve high angle byte. Keep the pair in R10 and R11.",
    0x082A: "Read the high byte of the first near pointer.",
    0x0832: "Drop older bits and leave the near pointer in bits 23..8.",
    0x0834: "On $FFFF, skip the jump to the explicit first point.",
    0x0836: "Reuse the last projected endpoint X from $286.",
    0x0838: "Reuse the last projected endpoint Y from $289.",
    0x083B: "Insert the revision-specific bank below the first near address.",
    0x083C: "Rotate the bank into bits 23..16 and the near address into 15..0.",
    0x083D: "Fetch the first point through 0A:CD and restore the record cursor.",
    0x083E: "Transform the first point. R15 returns X and A returns Y.",
    0x0844: "Read the second address and its point through 0A:C4.",
    0x084B: "Read the fifth byte and advance to the next record.",
    0x0856: "R1 positions input bits 0 and 1 at bits 7 and 15.",
    0x0857: "Visit all samples on this segment including both ends.",
    0x0858: "Read the low byte of the count at $295.",
    0x085C: "Write the low byte only. The adjacent host write at $296 survives.",
    0x085D: "Set Z from the remaining low byte independently of the upper latch.",
    0x0860: "Return control to the host after the last record.",
    0x0861: "Move the depth origin by R12 before the three rotations.",
    0x086B: "Combine the product halves for a signed product shifted right 16.",
    0x088B: "Finish Y/Z. Each product was truncated before the sum or difference.",
    0x08B3: "Finish X/Z, keeping the new depth in R4.",
    0x08DB: "Finish X/Y. R2 and R3 now hold the rotated coordinates.",
    0x08DE: "Restore the depth origin. Neither output uses a divide by Z.",
    0x08E3: "R15 = 48 plus the high half of the signed horizontal product.",
    0x08E8: "A returns the vertical result with the same scale and bias.",
    0x08E9: "Restore the cursor and saved factors after a segment.",
    0x0A00: "Save R6 through R8 and MAR before finding coordinate differences.",
    0x0A1E: "Negative X difference sets direction bit zero in MAR.",
    0x0A2B: "Two increments encode positive travel along Y in bit one.",
    0x0A2F: "Y is dominant on equal absolute differences.",
    0x0A37: "Compute the minor X step for a Y-major segment.",
    0x0A53: "Start or continue the inclusive fixed-point walk.",
    0x0A5B: "Reuse the cached tile base when both tile indices match.",
    0x0A67: "R7 addresses a tile inside the region at $300.",
    0x0A6C: "DPR selects the two-plane row inside this tile.",
    0x0A72: "Position the two mask bits at the destination column.",
    0x0A77: "Preserve bits already present in the row.",
    0x0A84: "Repeat while the decrement has no borrow, including the zero visit.",
    0x0A89: "Call page $08 to restore MAR and R6 through R8.",
    0x0A8C: "Keep one control byte before scaling the angle by four.",
    0x0A93: "Mirror the index in odd quadrants.",
    0x0A9A: "Handle the exact quarter turn without a data ROM lookup.",
    0x0A9E: "Read the first factor at data ROM $200 plus the folded index.",
    0x0AA5: "Read the second factor from the $380 region.",
    0x0AAA: "Special maximum magnitude. R10 becomes $00FFFF and R11 zero.",
    0x0AC4: "Start the second address with the revision-specific bank.",
    0x0ACD: "A holds the complete point address for either endpoint.",
    0x0ACF: "R15 saves the record cursor. A takes the point pointer.",
    0x0ADA: "First signed big-endian component shifted left by eight.",
    0x0AE4: "Second signed big-endian component shifted left by eight.",
    0x0AEE: "Third signed big-endian component shifted left by eight.",
    0x0AF0: "Resume reading the five-byte record at its saved position.",
    0x0AF4: "A zero minor length returns zero without a reciprocal lookup.",
    0x0AF7: "Index the data ROM with the dominant length.",
    0x0AFC: "Return the low product after reducing the reciprocal by 15 bits.",
}


def catalogue(game, image):
    if game not in inputs.PROFILES or sha1(image).hexdigest() != asm.REVISIONS[game]:
        raise ValueError("Expected an X2 or X3 USA image")
    listing, table = program(image), words(image)
    for pc, inst in listing.items():
        if inst.name.startswith("J") and not inst.far:
            dest = (pc & ~255) | (table[pc] & 255)
            if dest not in listing:
                raise ValueError(f"Missing local jump target {location(dest)}")
    taken = [(snes(i << 8), 2*count) for i, count in enumerate(WORDS) if count]
    spans = inputs.intervals(image, taken)
    pages = []
    for i, count in enumerate(WORDS):
        page = i << 8
        opcodes = Counter(listing[page+k].name for k in range(count))
        pages.append(dict(page=f"{i:02X}", bus=asm.label(snes(page)), fileOffset=f"{asm.offset(snes(page)):06X}",
                          words=count, unused=256-count, mnemonics=dict(sorted(opcodes.items()))))
    return dict(game=game, romSha1=asm.REVISIONS[game], architecture="HG51B",
                words=len(listing), programBytes=2*len(listing), pages=pages, ranges=spans)


def locate(report, image, position):
    delta = position-asm.offset(BASE)
    if not 0 <= delta < len(WORDS)*PAGE_BYTES:
        raise ValueError("Outside the program cache window")
    pc, index = divmod(delta, 2)
    if pc & 255 >= report["pages"][pc >> 8]["words"]:
        raise ValueError("Outside the decoded prefix")
    op = decode(words(image)[pc])
    return dict(kind="HG51B", pc=location(pc), byte=("low", "high")[index], mnemonic=op.display(),
                comment=ANNOTATIONS.get(pc, op.effect))


def differences(images):
    a, b = (words(images[g]) for g in ("X2", "X3"))
    diff = {i: pair for i, pair in enumerate(zip(a, b, strict=True)) if pair[0] != pair[1]}
    if diff != CHECKED_FIELDS:
        raise ValueError("Recheck differing program words")
    return diff


def assembly(images):
    changed = differences(images)
    body = program(images["X2"])
    if any(k not in body for k in ANNOTATIONS):
        raise ValueError("Comment outside an instruction")
    lines = ["# X2 and X3 HG51B program listing", "",
             "See the [command study](README.md) for widths, tested entries and limits. All numbers in "
             "the first three columns are hexadecimal. Both games use the same addresses. A second "
             "mnemonic line marks the X3 form of an instruction that differs. "
             "Only the observed prefix of each page is listed.", ""]
    for page, size in enumerate(WORDS):
        if not size:
            continue
        lines += [f"## Page {page:02X}", "", "```asm",
                  "CX4    SNES    File    Instruction              Effect"]
        for pc in range(page << 8, (page << 8)+size):
            op = body[pc]
            effect = ANNOTATIONS.get(pc, op.effect)
            prefix = f"{location(pc)}  {asm.label(snes(pc))} {asm.offset(snes(pc)):06X}  "
            if pc in changed:
                for game, word in zip(("X2", "X3"), changed[pc], strict=True):
                    lines.append(f"{prefix}{decode(word).display():<24} {game}  {effect}")
            else:
                lines.append(f"{prefix}{op.display():<24} {effect}")
        lines += ["```", ""]
    return "\n".join(lines)


def documents(images):
    reports = {game: catalogue(game, image) for game, image in images.items()}
    changed = differences(images)
    report = reports["X2"]
    lines = [
        "# HG51B programs in X2 and X3", "",
        "[Commented assembly](program.md) · [X2 spans](x2.json) · [X3 spans](x3.json) · "
        "[X2 polar commands](../native-cx4-polar/README.md) · [X3 preview](../native-cx4-preview/README.md) · "
        "[Window boundaries](../native-cx4-windows/README.md) · [X2 movie checks](../native-cx4-windows/movie.md) · "
        "[Command 08 execution](segments.md) · [Input directories](../native-cx4-inputs/README.md)", "",
        f'The two cartridges contain {report["words"]:,} decoded words each '
        f'({report["programBytes"]:,} bytes). Exactly {len(changed)} words differ in the surveyed window. '
        "Both differences select the bank for point reads. The CPU supplies the list address separately. "
        "X1 has no corresponding CX4 in the project revision.", "",
        "| CX4 PC | SNES bus | Headerless file | X2 | X3 |",
        "| --- | --- | --- | --- | --- |"]
    for pc, (left, right) in changed.items():
        lines.append(f"| `{location(pc)}` | `{asm.label(snes(pc))}` | `{asm.offset(snes(pc)):06X}` | "
                     f"`{left:04X}  {decode(left).display()}` | `{right:04X}  {decode(right).display()}` |")
    lines += ["", "## Address and width conventions", "",
              "Host setup starts at `$00:80D5` in X2 and `$00:80D8` in X3. With DBR 06 and "
              "8-bit A and indices, the setup writes 44 and 01 hex to `$7F50–51`, the little-endian "
              "base `$028000` to `$7F49–4B`, then zero to `$7F4C`. The command service selects "
              "a page at `$7F4D–4E` and writes `$7F4F` to start at the selected word. "
              "A page contains 256 little-endian words, so host address = `$028000 + 512 × page + 2 × PC`. "
              "The CX4 PC counts words. Look up the low byte and the high byte separately with "
              "`native_lookup.py`.", "",
              "A and the 16 general registers are 24-bit. MDR holds external bus data, MAR the bus address, "
              "DPR the internal RAM base and P the 15-bit page for far transfers. "
              "MULH and MULL split the signed 48-bit product. RAM.0, RAM.1 and RAM.2 select one byte of "
              "the internal RAM latch. K indicates a fixed register value. NZ are sign and zero, C is "
              "carry or no borrow and V is the model's overflow flag. No V-dependent branch occurs in "
              "the command 08 tests. The probe has no cycle or cache contention model.", "",
              "Each SHA-256 span ends at the first `FFFF` of its page. The rest of the page must consist "
              "only of `FFFF`. This is a boundary observed in these images. A prefix that decodes and has "
              "valid local branch destinations can still contain unreachable words. Far transfers and "
              "dynamic dispatch require separate evidence. These words do not increment the 65C816 "
              "instruction totals.", "",
              "| Page | SNES bus | File | Decoded words | Excluded suffix words |",
              "| --- | --- | --- | ---: | ---: |"]
    for row in report["pages"]:
        label = row["page"]
        link = f"[{label}](program.md#page-{label.lower()})" if row["words"] else label
        lines.append(f'| {link} | `{row["bus"]}` | `{row["fileOffset"]}` | {row["words"]} | {row["unused"]} |')
    lines += ["", "## Verification", "",
              "Run `python -B tools/parity/native_cx4_programs.py` for both USA images. "
              "Use `--write` to regenerate the listings and the two directories. "
              "The [execution report](segments.md) has a separate check with a private CX4 data ROM. "
              "No ROM extraction step is required.", "",
              "The instruction field definitions and arithmetic follow the "
              "[ares HG51B implementation](https://github.com/ares-emulator/ares/tree/620acad1fa87ad7e04abc1994621e21932693064/ares/component/processor/hg51b). "
              "Cross-check the data word order against [BizHawk 2.11's bsnes loader]"
              "(https://github.com/TASEmulators/BizHawk/blob/2.11/waterbox/bsnescore/bsnes/sfc/cartridge/load.cpp#L447) "
              "and the [bsnes processor](https://github.com/TASEmulators/BizHawk/tree/2.11/waterbox/bsnescore/bsnes/processor/hg51b). "
              "This is a software interpretation with cartridge measurements. Hardware timing is unverified.", ""]
    files = {game.lower()+".json": json.dumps(data, indent=2)+"\n" for game, data in reports.items()}
    files.update({"README.md": "\n".join(lines), "program.md": assembly(images)})
    return files


def main():
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--write", action="store_true")
    opts = parser.parse_args()
    asm.verify(documents({g: asm.load_game(g) for g in inputs.PROFILES}), DEST, opts.write)


if __name__ == "__main__":
    main()
