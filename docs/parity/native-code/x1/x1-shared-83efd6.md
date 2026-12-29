# X1 — From the first checkpoint to eight lower-cave rock attempts

X1 USA v1.0, $83:EFD6 at headerless file offset $01EFD6. A camera at (1216,430) admits scanner and producer together. Every thirtieth producer visit claims a real actor slot before the second filter runs. The first four requests fail at the horizontal bound. The next two fall. The seventh is close enough to draw and fail a separate proximity roll. The eighth survives.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0BAD | 2 | Live player X. | `83:BC50` |
| Producer direct page | +$0B | 1 | Excluded high nibble. | `83:EF77`, `83:EFBC`, `83:EFC0` |
| Producer direct page | +$1A | 1 | Countdown after initialization and periodic reload. | `83:EF7B`, `83:EFAE`, `83:EFB4` |
| Producer direct page | +$29 | 1 | Signed X offset also used for the material test. | `83:EFC2`, `83:EFE8` |
| Actor direct page | +$05 | 2 | Candidate X. | `83:BC3D`, `83:BC4D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:BBD7` | `DF BB` | `83` | `83:BBDF` | `83:BBD4` | Initialize. |
| `83:BBD9` | `A6 BC` | `83` | `83:BCA6` | `83:BBD4` | Wait above the cave. |
| `83:BBDB` | `BF BC` | `83` | `83:BCBF` | `83:BBD4` | Fall and rebound. |
| `83:BBDD` | `6A BD` | `83` | `83:BD6A` | `83:BBD4` | Placed weapon scanner. |
| `83:EF72` | `86 90 84` | encoded | `84:9086` | `83:EF71` | Initial draw. |
| `83:EFB7` | `86 90 84` | encoded | `84:9086` | `83:EFB6` | Periodic draw. |
| `83:EFC9` | `A0 90 84` | encoded | `84:90A0` | `83:EFC8` | Material. |
| `83:EFD1` | `21 83 82` | encoded | `82:8321` | `83:EFD0` | Free slot. |
| `83:BC4A` | `98 83 82` | encoded | `82:8398` | `83:BC49` | Remove the candidate. |
| `83:BC61` | `86 90 84` | encoded | `84:9086` | `83:BC60` | Proximity draw. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:EF49

Unrestricted cave with camera already in horizontal range.

```asm
; Source    M   X   Instruction       Interpretation
83:EF49  16   8   AND #$FFF0        ; Round camera X down to a multiple of sixteen.
83:EF4C  16   8   CLC
83:EF4D  16   8   ADC #$0088        ; Offset by 136 before selecting a signed displacement.
83:EF50  16   8   STA $05
83:EF52  16   8   LDA $1E50
83:EF55  16   8   CMP #$0140        ; Top 430 on admission satisfies this lower bound.
83:EF58  16   8   BCC $83:EF61
83:EF5A  16   8   SEP #$20
83:EF5C   8   8   LDX $01
83:EF5E   8   8   JMP ($EF69,X)     ; Item phase chooses initialization or an ordinary visit.
```

### 83:EF6D

First item visit on 1492.

```asm
; Source    M   X   Instruction       Interpretation
83:EF6D   8   8   LDA #$02
83:EF6F   8   8   STA $01
83:EF71   8   8   JSL $849086       ; Draw from the running scheduler.
83:EF75   8   8   AND #$F0
83:EF77   8   8   STA $0B           ; First stored exclusion $70.
83:EF79   8   8   LDA #$1E
83:EF7B   8   8   STA $1A           ; The same visit decrements this count.
83:EF7D   8   8   REP #$10
```

### 83:EFAE

Every thirtieth visit.

```asm
; Source    M   X   Instruction       Interpretation
83:EFAE   8   8   DEC $1A
83:EFB0   8   8   BNE $83:EFFD      ; Expiration visits are 1521 through 1731 by thirty.
83:EFB2   8   8   LDA #$1E
83:EFB4   8   8   STA $1A
83:EFB6   8   8   JSL $849086       ; Exactly one new draw on each of these eight attempts.
83:EFBA   8   8   AND #$F0
83:EFBC   8   8   CMP $0B
83:EFBE   8   8   BEQ $83:EFB6
83:EFC0   8   8   STA $0B           ; Keep the new selection even if the actor later fails.
83:EFC2   8   8   STA $29
83:EFC4   8   8   LDA #$20
83:EFC6   8   8   STA $2A           ; Probe at Y plus 32.
83:EFC8   8   8   JSL $8490A0
83:EFCC   8   8   CMP #$34
83:EFCE   8   8   BCS $83:EFFD      ; Each material sample here is below $34.
83:EFD0   8   8   JSL $828321       ; Search the regular pool.
```

### 83:EFD4

Regular actor admission at the selected position.

```asm
; Source    M   X   Instruction       Interpretation
83:EFD4   8  16   BNE $83:EFFB
83:EFD6   8  16   INC $0000,X       ; The first four slots are immediately retired in the later actor pass.
83:EFD9   8  16   LDA #$18
83:EFDB   8  16   STA $000A,X       ; Actor $18.
83:EFDE   8  16   STZ $000B,X       ; Subtype zero.
83:EFE1   8  16   REP #$20
83:EFE3  16  16   LDA $08
83:EFE5  16  16   STA $0008,X       ; Copy 616.
83:EFE8  16  16   LDA $29
83:EFEA  16  16   AND #$00FF
83:EFED  16  16   BIT #$0080
83:EFF0  16  16   BEQ $83:EFF5      ; Both displacement signs occur.
83:EFF2  16  16   ORA #$FF00        ; Sign extend a negative multiple of sixteen.
83:EFF5  16  16   CLC
83:EFF6  16  16   ADC $05
83:EFF8  16  16   STA $0005,X       ; Store the candidate X.
83:EFFB  16  16   SEP #$30
83:EFFD   8   8   RTL
```

### 83:BBD2

Common selector $18 entry.

```asm
; Source    M   X   Instruction       Interpretation
83:BBD2   8   8   LDX $01
83:BBD4   8   8   JMP ($BBD7,X)     ; The scanner and generated rocks use distinct phases.
```

### 83:BBDF

Initialization.

```asm
; Source    M   X   Instruction       Interpretation
83:BBDF   8   8   JSL $82827D
83:BBE3   8   8   LDA $0B
83:BBE5   8   8   BEQ $83:BC26      ; Subtype zero enters the rock checks.
```

### 83:BC26

Initialize rock contact fields and test horizontal limits.

```asm
; Source    M   X   Instruction       Interpretation
83:BC26   8   8   LDA #$04
83:BC28   8   8   STA $12
83:BC2A   8   8   LDA #$01
83:BC2C   8   8   STA $27           ; One HP.
83:BC2E   8   8   STA $26
83:BC30   8   8   LDA #$00
83:BC32   8   8   JSL $848F07
83:BC36   8   8   REP #$20
83:BC38  16   8   LDA #$CA9C
83:BC3B  16   8   STA $20           ; Rock box.
83:BC3D  16   8   LDA $05
83:BC3F  16   8   CMP #$0C20
83:BC42  16   8   BCS $83:BC49      ; 3104 excluded.
83:BC44  16   8   CMP #$05E0
83:BC47  16   8   BCS $83:BC4D      ; Require at least 1504.
```

### 83:BC49

Drop a failed candidate.

```asm
; Source    M   X   Instruction       Interpretation
83:BC49   8   8   JML $828398       ; Shared by range and proximity failure. The latter arrives in byte mode.
```

### 83:BC4D

Second filter approaches the actual player.

```asm
; Source    M   X   Instruction       Interpretation
83:BC4D  16   8   LDA $05
83:BC4F  16   8   SEC
83:BC50  16   8   SBC $0BAD         ; Subtract player X.
83:BC53  16   8   BCS $83:BC59
83:BC55  16   8   EOR #$FFFF
83:BC58  16   8   INC A             ; Finish absolute value for a negative difference.
83:BC59  16   8   CMP #$0018
83:BC5C  16   8   SEP #$20
83:BC5E   8   8   BCS $83:BC6A      ; Skip the extra draw at distances of at least 24.
83:BC60   8   8   JSL $849086       ; Only 1701 takes this draw among the eight candidates.
83:BC64   8   8   AND #$0F
83:BC66   8   8   CMP #$0A
83:BC68   8   8   BCC $83:BC49      ; Low nibble seven is below ten.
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
- On 1491 player (1344,526) admits marker 19 at (1472,608) in $0E68 and 20 at (1472,616) in $1628. The next pass leaves timer 29. Selected offsets $F0, $10, $80, $A0, $E0, $70, $00 and $90 give X 1384, 1464, 1368, 1432, 1544, 1736, 1672 and 1576. On 1701 player X 1667 differs from the seventh candidate by five and the final RNG value is $5867.
- A08 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1CaveControllers.cs and X1CaveRock.cs express the same generator-before-actor distinction, signed offsets and proximity thresholds. The zero-state fallback, repeated high nibbles and a full pool are outside this run.
