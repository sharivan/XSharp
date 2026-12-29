# X1 — Three repeated proposals during live Anglerge combat

X1 USA v1.0, $82:B046 at headerless file offset $013046. The two movement attacks each last 120 timer decrements. Both displace the player left by 320 subpixels on 119 of those visits. The third proposal of action six selects its sibling action two before the scan reservation.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$16 | 1 | Idle or flow timer. | `82:B003`, `82:B00D`, `82:B085`, `82:B0CF` |
| Actor direct page | +$18 | 1 | Last selected action. | `82:B03A`, `82:B06E` |
| Actor direct page | +$19 | 1 | Consecutive repeats. | `82:B03E`, `82:B040`, `82:B049` |
| Actor direct page | +$1F | 1 | Intensity selects the signed displacement. | `82:B0A8`, `82:B10E` |
| Low WRAM | $0BAC | 3 | Player horizontal position in subpixels. | `82:B020`, `82:B11D`, `82:B122`, `82:B131`, `82:B137` |
| Low WRAM | $1F2C | 1 | Shared reservation bit six. | `82:B055`, `82:B05C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:B007` | `6E 80 82` | encoded | `82:806E` | `82:B006` | Margin check. |
| `82:B028` | `86 90 84` | encoded | `84:9086` | `82:B027` | Action draw. |
| `82:B047` | `71 B0` | `82` | `82:B071` | `82:B046` | Pair replacement. |
| `82:B0A2` | `86 90 84` | encoded | `84:9086` | `82:B0A1` | Intensity draw. |
| `82:B0E4` | `E1 B5` | `82` | `82:B5E1` | `82:B0E3` | Direction check. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:AFFB

Arm the idle timer without spending a tick.

```asm
; Source    M   X   Instruction       Interpretation
82:AFFB   8   8   LDX $03
82:AFFD   8   8   BNE $82:B006      ; Only an existing step reaches the margin check.
82:AFFF   8   8   INC $03
82:B001   8   8   LDA #$14
82:B003   8   8   STA $16           ; Twenty visits remain.
82:B005   8   8   RTS
```

### 82:B006

All three waits run inside the admitted margins.

```asm
; Source    M   X   Instruction       Interpretation
82:B006   8   8   JSL $82806E       ; Check camera-relative position.
82:B00A   8   8   BCC $82:B00D      ; Carry clear allows the timer decrement.
```

### 82:B00D

Three identical action proposals from an unforced seed.

```asm
; Source    M   X   Instruction       Interpretation
82:B00D   8   8   DEC $16
82:B00F   8   8   BNE $82:B070      ; Reach zero on 406, 548 and 690.
82:B011   8   8   REP #$21
82:B013  16   8   LDA $0B
82:B015  16   8   AND #$0003
82:B018  16   8   ASL A
82:B019  16   8   ASL A
82:B01A  16   8   TAX               ; Variant two selects base index eight.
82:B01B  16   8   LDA $05
82:B01D  16   8   ADC #$FFC0
82:B020  16   8   CMP $0BAD         ; The player is to the right of 4318 here.
82:B023  16   8   BCC $82:B027      ; Skip the additional pair offset.
```

### 82:B027

Draw from the nearer pair.

```asm
; Source    M   X   Instruction       Interpretation
82:B027  16   8   JSL $849086       ; Draws leave $EC5A, $6082 and $964B.
82:B02B  16   8   AND #$0003
82:B02E  16   8   BEQ $82:B031
82:B030  16   8   INX               ; All three low pairs of bits are nonzero. Read index nine.
82:B031  16   8   SEP #$20
82:B033   8   8   LDA $CBB6,X       ; Bank $86 supplies six.
82:B036   8   8   STA $02
82:B038   8   8   STZ $03
82:B03A   8   8   CMP $18
82:B03C   8   8   BNE $82:B049      ; First proposal differs from the $FF sentinel.
82:B03E   8   8   INC $19           ; Increment on the next two proposals.
82:B040   8   8   LDA $19
82:B042   8   8   CMP #$02
82:B044   8   8   BCC $82:B04B      ; Keep repeat one.
82:B046   8   8   JSR $B071         ; Repeat two on 690 selects the other byte of the pair.
82:B049   8   8   STZ $19           ; Reset after a change or replacement.
82:B04B   8   8   LDA $02
82:B04D   8   8   CMP #$02
82:B04F   8   8   BNE $82:B064
82:B051   8   8   LDA $29           ; The separate part latch still permits action two.
82:B053   8   8   BEQ $82:B061
82:B055   8   8   BIT $1F2C         ; The reservation bit is free.
82:B058   8   8   BVS $82:B061
82:B05A   8   8   LDA #$40
82:B05C   8   8   TSB $1F2C         ; Reserve bit six before returning.
82:B05F   8   8   BRA $82:B064
```

### 82:B064

No prior scan detection intervenes.

```asm
; Source    M   X   Instruction       Interpretation
82:B064   8   8   LDA $3A
82:B066   8   8   BEQ $82:B06C      ; Leave the selected action intact.
```

### 82:B06C

Record the selected action for the next proposal.

```asm
; Source    M   X   Instruction       Interpretation
82:B06C   8   8   LDA $02
82:B06E   8   8   STA $18           ; History receives six, six, then two.
82:B070   8   8   RTS
```

### 82:B071

Use the sibling without consuming another draw.

```asm
; Source    M   X   Instruction       Interpretation
82:B071   8   8   TXA
82:B072   8   8   EOR #$01          ; Toggle the low index bit.
82:B074   8   8   TAX
82:B075   8   8   LDA $CBB6,X       ; Read index eight.
82:B078   8   8   STA $02           ; Replace six with two.
82:B07A   8   8   RTS
```

### 82:B07B

Arm each movement attack.

```asm
; Source    M   X   Instruction       Interpretation
82:B07B   8   8   LDX $03
82:B07D   8   8   BNE $82:B0B5      ; Re-entry spends the timer.
82:B07F   8   8   INC $03
82:B081   8   8   INC $2C
82:B083   8   8   LDA #$78
82:B085   8   8   STA $16           ; Load 120 on 407 and 549.
82:B087   8   8   STA $1F
82:B089   8   8   STZ $36
82:B08B   8   8   STZ $37
82:B08D   8   8   LDA $02
82:B08F   8   8   CMP #$06
82:B091   8   8   BNE $82:B0B4
82:B093   8   8   STZ $0000
82:B096   8   8   LDA $3A           ; No detection override.
82:B098   8   8   BNE $82:B09F
82:B09A   8   8   LDA #$03
82:B09C   8   8   STA $0000
82:B09F   8   8   STZ $3A
82:B0A1   8   8   JSL $849086       ; A separate draw determines intensity.
82:B0A5   8   8   AND $0000
82:B0A8   8   8   STA $1F           ; The observed values are two and three.
82:B0AA   8   8   BNE $82:B0B4
```

### 82:B0B4

Movement starts on the next visit.

```asm
; Source    M   X   Instruction       Interpretation
82:B0B4   8   8   RTS               ; Both intensity draws are nonzero.
```

### 82:B0CF

Spend the timer before applying displacement.

```asm
; Source    M   X   Instruction       Interpretation
82:B0CF   8   8   DEC $16
82:B0D1   8   8   BNE $82:B0E3      ; The last decrement bypasses the position adjustment.
```

### 82:B0DC

Return to idle on expiry.

```asm
; Source    M   X   Instruction       Interpretation
82:B0DC   8  16   SEP #$10
82:B0DE   8   8   STZ $02           ; Clear action.
82:B0E0   8   8   STZ $03           ; Clear substep.
82:B0E2   8   8   RTS
```

### 82:B0E3

The direction test permits both pulls.

```asm
; Source    M   X   Instruction       Interpretation
82:B0E3   8   8   JSR $B5E1         ; Check player status and position.
82:B0E6   8   8   BEQ $82:B0E2
82:B0E8   8   8   BMI $82:B0D3
82:B0EA   8   8   REP #$10
82:B0EC   8  16   LDA $02
82:B0EE   8  16   CMP #$06
82:B0F0   8  16   BEQ $82:B101      ; Action six reaches the signed lookup.
```

### 82:B101

Sign-extend the selected word across the 24-bit horizontal coordinate.

```asm
; Source    M   X   Instruction       Interpretation
82:B101   8  16   LDX #$0000
82:B104   8  16   LDA $0BD3
82:B107   8  16   BIT #$04
82:B109   8  16   BEQ $82:B10E
82:B10B   8  16   LDX #$0004        ; The player status contributes four.
82:B10E   8  16   LDA $1F
82:B110   8  16   BEQ $82:B114
82:B112   8  16   INX               ; Nonzero intensity contributes two more.
82:B113   8  16   INX
82:B114   8  16   LDY $CBAE,X       ; Index six reads $FEC0 from $86:CBB4.
82:B117   8  16   STY $1A
82:B119   8  16   SEP #$10
82:B11B   8   8   REP #$21
82:B11D  16   8   LDA $0BAC
82:B120  16   8   ADC $1A           ; Add negative 320 to the fraction and low integer byte.
82:B122  16   8   STA $0BAC
82:B125  16   8   SEP #$20
82:B127   8   8   STZ $0000
82:B12A   8   8   LDA $1B
82:B12C   8   8   BPL $82:B131
82:B12E   8   8   DEC $0000         ; Supply a high byte of $FF for sign extension.
82:B131   8   8   LDA $0BAE
82:B134   8   8   ADC $0000         ; Include carry from the low word.
82:B137   8   8   STA $0BAE         ; Complete the coordinate after player motion.
82:B13A   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-21.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-16.md`
- `docs/parity/native-code/x1/x1-pool-f336-0c.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `docs/parity/native-code/x1/x1-actor-4b.md`
- `docs/parity/native-code/x1/x1-shared-82e3ff.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_cave_path.py`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_window.py`
- `tools/parity/native_x1_stage01_columns.py`
- `tools/parity/test_x1_launch_course.py`

## Open questions

- Stage 01 checkpoint one. Use the foreground, player and READY setup of test_x1_chameleon_axemax. Execute the reset seed store. Starting on visit 175, supply controller words and consume the queues. Retain the camera, terrain, scan cursor, HP, inventory, actors and draws through visit 2419. There is no real-time interrupt, device feedback, concurrent transfer, scanline or display model.
- Walk right through 329 with jump from 288 through 325. Press shot on 357, 364 and 371. From 376 through 925 press right only with integer X below 4322 and shoot every tenth visit with remainder two. Leave the miniboss with sixteen player HP.
- Use the action and facing windows from the Sky Claw test and the fall suffix at $81:8542 on the listed falls. Retain the stack and WRAM over independent contact and effect suffixes at $84:9D23 and $84:A484. Omit the external reads and local counter updates. Four contacts and sixteen effects cannot set the sign bit from zero. Only $80:9A75 and $82:E416 may consult the respective counters.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1Anglerge.cs Idle uses the same pair selection and repeat count. X1Anglerge.Attacks.cs handles horizontal displacement. The player never tests the other side of 4318 on an action proposal in this run.
