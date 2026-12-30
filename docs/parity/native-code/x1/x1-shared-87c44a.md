# X1 — Sky Claw patrol bounds and a dive from marker nine

X1 USA v1.0, $87:C44A at headerless file offset $03C44A. The scanner claims a regular $49 in the first body slot. Two reversals cancel their own last step. A player waiting at X 389 eventually satisfies the signed patrol test at the left edge. A final horizontal step still occurs before the dive.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Body update index. | `87:C387` |
| Actor direct page | +$02 | 1 | Phase. | `87:C3D5`, `87:C44A` |
| Actor direct page | +$03 | 1 | Subphase. | `87:C40C`, `87:C419`, `87:C44C` |
| Actor direct page | +$05 | 2 | Horizontal origin, integer part. | `87:C3B4`, `87:C3B8`, `87:C423`, `87:C43B`, `87:C6DF` |
| Actor direct page | +$37 | 2 | Integer patrol anchor. | `87:C3B6`, `87:C3BA`, `87:C6E2` |
| Actor direct page | +$1A | 2 | Horizontal rate. | `87:C42A`, `87:C6EF`, `87:C6F5` |
| Low WRAM | $0BAD | 2 | Player integer X. | `87:C420`, `87:C437` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C38C` | `92 C3` | `87` | `87:C392` | `87:C389` | Constructor. |
| `87:C38E` | `C5 C3` | `87` | `87:C3C5` | `87:C389` | Update. |
| `87:C390` | `D9 C5` | `87` | `87:C5D9` | `87:C389` | Retirement. |
| `87:C404` | `0C C4` | `87` | `87:C40C` | `87:C3D7` | Patrol. |
| `87:C406` | `62 C4` | `87` | `87:C462` | `87:C3D7` | Dive. |
| `87:C408` | `D1 C4` | `87` | `87:C4D1` | `87:C3D7` | Capture. |
| `87:C411` | `17 C4` | `87` | `87:C417` | `87:C40E` | Sign. |
| `87:C413` | `35 C4` | `87` | `87:C435` | `87:C40E` | Approach. |
| `87:C3E3` | `43 9B 84` | encoded | `84:9B43` | `87:C3E2` | Weapon contact. |
| `87:C3FD` | `03 9B 84` | encoded | `84:9B03` | `87:C3FC` | Body contact. |
| `87:C401` | `B4 80 82` | encoded | `82:80B4` | `87:C400` | Visibility. |
| `87:C44F` | `FF C5` | `87` | `87:C5FF` | `87:C44E` | Patrol movement. |
| `87:C452` | `DD C6` | `87` | `87:C6DD` | `87:C451` | Distance limit. |
| `87:C600` | `3E 82 82` | encoded | `82:823E` | `87:C5FF` | Horizontal integration. |
| `87:C604` | `EA 8E 84` | encoded | `84:8EEA` | `87:C603` | Advance sequence. |
| `87:C6F8` | `3E 82 82` | encoded | `82:823E` | `87:C6F7` | Undo the crossing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C387

Body at $0E68, DBR=$86.

```asm
; Source    M   X   Instruction       Interpretation
87:C387   8   8   LDX $01
87:C389   8   8   JMP ($C38C,X)     ; Even phase offsets select the constructor, update and death entries.
```

### 87:C392

Constructor on visit 316.

```asm
; Source    M   X   Instruction       Interpretation
87:C392   8   8   JSL $84A1D0
87:C396   8   8   CPY #$04
87:C398   8   8   BCC $87:C39E      ; Take the in-range path.
```

### 87:C39E

Install contact and remember the two anchor bytes.

```asm
; Source    M   X   Instruction       Interpretation
87:C39E   8   8   JSL $82827D
87:C3A2   8   8   LDA #$02
87:C3A4   8   8   STA $12
87:C3A6   8   8   LDA #$02
87:C3A8   8   8   STA $26           ; Contact damage two.
87:C3AA   8   8   LDA #$02
87:C3AC   8   8   STA $27           ; Two hit points.
87:C3AE   8   8   LDA #$03
87:C3B0   8   8   STA $28
87:C3B2   8   8   STZ $2F
87:C3B4   8   8   LDA $05
87:C3B6   8   8   STA $37           ; Anchor low byte $AF already has bit zero set.
87:C3B8   8   8   LDA $06
87:C3BA   8   8   STA $38
87:C3BC   8   8   LDA $0B
87:C3BE   8   8   BPL $87:C3C4      ; Parameter zero is the regular variant.
```

### 87:C3C4

Complete constructor.

```asm
; Source    M   X   Instruction       Interpretation
87:C3C4   8   8   RTL               ; Return before movement.
```

### 87:C3C5

Return from initialization. Re-enter the update on the next visit.

```asm
; Source    M   X   Instruction       Interpretation
87:C3C5   8   8   JSL $82806E       ; Keep the actor inside its update window.
87:C3C9   8   8   BCC $87:C3CF
```

### 87:C3CF

The phase handler precedes the ordinary contact passes.

```asm
; Source    M   X   Instruction       Interpretation
87:C3CF   8   8   LDA $7F8378
87:C3D3   8   8   STA $11
87:C3D5   8   8   LDX $02
87:C3D7   8   8   JSR ($C404,X)     ; Offset zero during patrol, two for dive and four after acceptance.
87:C3DA   8   8   LDA #$F1
87:C3DC   8   8   STA $20
87:C3DE   8   8   LDA #$D2
87:C3E0   8   8   STA $21
87:C3E2   8   8   JSL $849B43       ; Check weapon contact with $D2F1.
87:C3E6   8   8   BEQ $87:C3F4
```

### 87:C3F4

Ordinary body contact.

```asm
; Source    M   X   Instruction       Interpretation
87:C3F4   8   8   LDA #$E8
87:C3F6   8   8   STA $20
87:C3F8   8   8   LDA #$D2
87:C3FA   8   8   STA $21
87:C3FC   8   8   JSL $849B03       ; Restore $D2E8 before the common service.
87:C400   8   8   JML $8280B4       ; Update visibility.
```

### 87:C40C

Patrol table.

```asm
; Source    M   X   Instruction       Interpretation
87:C40C   8   8   LDX $03
87:C40E   8   8   JMP ($C411,X)     ; Initialize once, then compare on each pass.
```

### 87:C417

Select the horizontal sign with word indices.

```asm
; Source    M   X   Instruction       Interpretation
87:C417   8   8   LDA #$02
87:C419   8   8   STA $03
87:C41B   8   8   REP #$30
87:C41D  16  16   LDX #$0180
87:C420  16  16   LDA $0BAD
87:C423  16  16   CMP $05
87:C425  16  16   BCS $87:C42A      ; The target is initially to the left. After recovery it is to the right.
87:C427  16  16   LDX #$FE80
87:C42A  16  16   STX $1A           ; Signed speeds in units of 1/256 pixel per visit.
87:C42C  16  16   SEP #$30
87:C42E   8   8   LDA #$00
87:C430   8   8   JSL $848F07
87:C434   8   8   RTS               ; The selection itself does not move the body.
```

### 87:C435

Select a dive before movement.

```asm
; Source    M   X   Instruction       Interpretation
87:C435   8   8   REP #$20
87:C437  16   8   LDA $0BAD
87:C43A  16   8   SEC
87:C43B  16   8   SBC $05           ; Integer player X minus integer body X.
87:C43D  16   8   CLC
87:C43E  16   8   ADC #$0004
87:C441  16   8   CMP #$0008        ; Adding four maps −4 through +3 to unsigned values below eight.
87:C444  16   8   SEP #$20
87:C446   8   8   BCS $87:C44E
87:C448   8   8   LDA #$02
87:C44A   8   8   STA $02           ; Commit phase two and reset its subphase.
87:C44C   8   8   STZ $03
87:C44E   8   8   JSR $C5FF         ; Step and advance the sequence even on a change of phase.
87:C451   8   8   JMP $C6DD         ; Bound that result.
```

### 87:C5FF

Step shared with carry.

```asm
; Source    M   X   Instruction       Interpretation
87:C5FF   8   8   JSL $82823E       ; Integrate the signed horizontal rate.
87:C603   8   8   JSL $848EEA
87:C607   8   8   RTS
```

### 87:C6DD

Integer distance from the saved anchor.

```asm
; Source    M   X   Instruction       Interpretation
87:C6DD   8   8   REP #$20
87:C6DF  16   8   LDA $05
87:C6E1  16   8   SEC
87:C6E2  16   8   SBC $37
87:C6E4  16   8   BPL $87:C6EA      ; Negate negative differences.
87:C6E6  16   8   EOR #$FFFF
87:C6E9  16   8   INC A
87:C6EA  16   8   CMP #$0040        ; Allow up to 63 pixels.
87:C6ED  16   8   BCC $87:C6FB
87:C6EF  16   8   LDA $1A
87:C6F1  16   8   EOR #$FFFF
87:C6F4  16   8   INC A
87:C6F5  16   8   STA $1A           ; Save the opposite rate.
87:C6F7  16   8   JSL $82823E       ; Move back by one step immediately.
87:C6FB  16   8   SEP #$20
87:C6FD   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-actor-sky-claw.md`
- `docs/parity/native-code/x1/x1-shared-87c6b1.md`
- `docs/parity/native-code/x1/x1-shared-87c646.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `XSharpShared/Engine/Enemies/X1/X1SkyClawControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SkyClaw.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Tests/X1SkyClawControlTests.cs`
- `tools/parity/test_x1_sky_claw_capture.py`

## Open questions

- Stage 05, checkpoint zero. Use the original foreground, scanner, READY sequence and separate player windows from test_x1_chameleon_axemax. Supply right on visits 175 through 383, then release. No position, enemy, facing or capture setup. The action and suffix share WRAM. The intervening cartridge check, external feedback, interrupts, device services and presentation are outside the probes. Visit numbers count scheduler calls.
- From visit 314 to 315 camera left moves from 159 to 161 and player X from 287 to 289. The scanner claims marker 9 ($FA2F) at (431,1624). Visit 316 initializes it. Visit 317 picks −384. Visit 318 first moves. On visits 360 and 445 the reversal leaves X at 368 and 494 respectively, unchanged from the preceding visit.
- Visit 512 ends at X 393.5. Visit 513 compares 389 to 393, enters the dive and ends at X 392. The other parameter variants and camera retirement paths remain open in this approach.
- A05 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12. X1SkyClawControl.Patrol and BoundX use the same threshold and cancellation order.
