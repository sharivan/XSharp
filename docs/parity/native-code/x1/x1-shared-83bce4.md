# X1 — Two cave rocks settle at different floor heights in one approach

X1 USA v1.0, $83:BCE4 at headerless file offset $01BCE4. Two concurrently active rocks start 30 visits apart at the same Y. The first rebounds at 728 and the second at 712. Both solidify before the scanner shot, with distinct velocities and post-rebound durations.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Falling phase. | `83:BCB0` |
| Actor direct page | +$1C | 2 | Vertical velocity. | `83:BCB7`, `83:BCD3`, `83:BCE4` |
| Actor direct page | +$1E | 1 | Vertical decrement. | `83:BC9C` |
| Actor direct page | +$36 | 1 | Bounce count. The phase transition clears it. | `83:BCBB`, `83:BCDB`, `83:BCE6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:BC7D` | `A0 90 84` | encoded | `84:90A0` | `83:BC7C` | Ceiling sample. |
| `83:BCA7` | `EA 8E 84` | encoded | `84:8EEA` | `83:BCA6` | Advance script. |
| `83:BCC4` | `E8 81 82` | encoded | `82:81E8` | `83:BCC3` | Integrate. |
| `83:BCC8` | `BE 91 84` | encoded | `84:91BE` | `83:BCC7` | Terrain. |
| `83:BD01` | `11 91 84` | encoded | `84:9111` | `83:BD00` | Edit map. |
| `83:BD05` | `D7 B8 80` | encoded | `80:B8D7` | `83:BD04` | Queue update. |
| `83:BD09` | `98 83 82` | encoded | `82:8398` | `83:BD08` | Clear slot. |
| `83:BD12` | `0E 9C 84` | encoded | `84:9C0E` | `83:BD11` | Check player. |
| `83:BD45` | `21 BF` | `83` | `83:BF21` | `83:BD44` | Check Crag Man. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:BC76

Entry for accepted rocks.

```asm
; Source    M   X   Instruction       Interpretation
83:BC76   8   8   STZ $29
83:BC78   8   8   LDA #$F7
83:BC7A   8   8   STA $2A           ; Probe nine pixels above the center.
83:BC7C   8   8   JSL $8490A0
83:BC80   8   8   CMP #$34
83:BC82   8   8   BCS $83:BC92      ; Both initial probes here reach the ceiling test.
```

### 83:BC92

Filter the ceiling.

```asm
; Source    M   X   Instruction       Interpretation
83:BC92   8   8   CMP #$34
83:BC94   8   8   BNE $83:BC9A      ; Both samples differ from $34.
```

### 83:BC9A

Initialize the falling constants.

```asm
; Source    M   X   Instruction       Interpretation
83:BC9A   8   8   LDA #$40
83:BC9C   8   8   STA $1E           ; Up-positive decrement 64.
83:BC9E   8   8   LDA #$FF
83:BCA0   8   8   STA $2F
83:BCA2   8   8   JML $8280B4
```

### 83:BCA6

Phase two waits on the script flag.

```asm
; Source    M   X   Instruction       Interpretation
83:BCA6   8   8   JSL $848EEA
83:BCAA   8   8   LDA $0F
83:BCAC   8   8   BEQ $83:BD0C      ; Wait while zero.
83:BCAE   8   8   LDA #$04
83:BCB0   8   8   STA $01           ; Change to four after sixteen visits.
83:BCB2   8   8   REP #$20
83:BCB4  16   8   LDA #$FE00
83:BCB7  16   8   STA $1C           ; Velocity −512, without changing Y yet.
83:BCB9  16   8   SEP #$20
83:BCBB   8   8   STZ $36           ; Clear old bounce count in the reused slot.
83:BCBD   8   8   BRA $83:BD0C
```

### 83:BCBF

Resolve a landing and decide between rebound and map placement.

```asm
; Source    M   X   Instruction       Interpretation
83:BCBF   8   8   JSL $848EEA
83:BCC3   8   8   JSL $8281E8       ; Integrate movement.
83:BCC7   8   8   JSL $8491BE       ; Resolve the actual foreground.
83:BCCB   8   8   LDA $2B
83:BCCD   8   8   AND #$04
83:BCCF   8   8   BEQ $83:BD0C      ; Only floor contact tests the bounce.
83:BCD1   8   8   REP #$20
83:BCD3  16   8   LDA $1C
83:BCD5  16   8   EOR #$FFFF
83:BCD8  16   8   INC A             ; Negate the incoming word before shifting twice.
83:BCD9  16   8   LSR A
83:BCDA  16   8   LSR A
83:BCDB  16   8   LDX $36
83:BCDD  16   8   BEQ $83:BCE4      ; The first landing always rebounds.
83:BCDF  16   8   CMP #$0100
83:BCE2  16   8   BCC $83:BCEC      ; Later rebound below 256 selects the map edit.
83:BCE4  16   8   STA $1C           ; 496 on 1680 and 464 on 1708.
83:BCE6  16   8   INC $36           ; Track an actual bounce.
83:BCE8  16   8   SEP #$20
83:BCEA   8   8   BRA $83:BD0C
```

### 83:BCEC

Both second landings.

```asm
; Source    M   X   Instruction       Interpretation
83:BCEC  16   8   REP #$20
83:BCEE  16   8   LDA #$0227
83:BCF1  16   8   STA $0008         ; Install map index $0227.
83:BCF4  16   8   LDA $05
83:BCF6  16   8   STA $0000         ; Final rock X.
83:BCF9  16   8   LDA $08
83:BCFB  16   8   STA $0002         ; Final rock Y.
83:BCFE  16   8   SEP #$20
83:BD00   8   8   JSL $849111       ; Write the backing cell.
83:BD04   8   8   JSL $80B8D7       ; Queue the visible update.
83:BD08   8   8   JML $828398       ; Free the slot.
```

### 83:BD0C

Continue if still airborne or rebounding.

```asm
; Source    M   X   Instruction       Interpretation
83:BD0C   8   8   REP #$10
83:BD0E   8  16   LDX #$0BA8
83:BD11   8  16   JSL $849C0E       ; Test the player.
83:BD15   8  16   SEP #$10
83:BD17   8   8   BCC $83:BD3E      ; Miss on this path.
```

### 83:BD3E

Other possible removal conditions.

```asm
; Source    M   X   Instruction       Interpretation
83:BD3E   8   8   JSL $849B43       ; Weapon test.
83:BD42   8   8   BNE $83:BD57
83:BD44   8   8   JSR $BF21         ; Separate Crag Man overlap.
83:BD47   8   8   BNE $83:BD57
83:BD49   8   8   JSL $82806E       ; Camera bounds.
83:BD4D   8   8   BCS $83:BD53
83:BD4F   8   8   JML $8280B4
```

## Sources

- `docs/parity/native-code/x1/x1-actor-18.md`
- `docs/parity/native-code/x1/x1-pool-f336-0d.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/native_x1_cave.py`
- `tools/parity/test_x1_cave.py`
- `docs/levels/x1-chameleon-arena.md`
- `tools/parity/test_x1_cave_path.py`

## Open questions

- Stage 02 checkpoint zero, no armor. Use the foreground and READY setup from test_x1_chameleon_axemax. Execute the reset seed store. From visit 175 use only raw controls and queue consumption. No alignment, manual slot placement, terrain edits, inventory change or selected RNG draw. Visit numbers count scheduler calls. The probe excludes cartridge operations, interrupt delivery, concurrent transfers and presentation.
- Hold right through 1711. Use the fifteen jump intervals listed in JUMPS and press shot every twelfth visit with remainder one from 1001 through 1299. At 1000 the player is at (870,655) with six HP. At 1325 the player has three HP at (1176,687). The wall kick on 1360, arrival on the ledge by 1440 and last jump from 1475 through 1518 carry the camera past the pair of markers. Press shot alone on 1720. Otherwise idle after 1711.
- Use the reviewed action and facing windows. Stop at $81:8526 on the sixteen specified falls and use $81:8542 independently. The six contacts on 362, 454, 546, 751, 842 and 1128 stop at $84:9D07 and continue at $84:9D23. Five effect allocations stop at $84:A46D and continue at $84:A484. Retain WRAM and the return stack without supplying readbacks or counter updates. Only the scheduler sign test can read the omitted contact counter. Six increments from zero would still leave that bit clear. The probe rejects effect-counter reads.
- Creation on 1641 and 1671 precedes phase four on 1657 and 1687. The rebounds occur 23 and 21 visits later, then the two edits on 1693 and 1719 at (1544,728) and (1736,712). Each replaces $0287 with $0227, changing class zero to $34. The addresses are $7E:63A0 and $7E:6398. The CPU commits to backing memory while the probe omits the video transfers.
- A08 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1CaveRock.cs tests age sixteen, an upward decrement of 64, quarter-speed rebounds and the threshold 256 after a previous bounce. This route exercises both floor heights without player contact on either rock.
