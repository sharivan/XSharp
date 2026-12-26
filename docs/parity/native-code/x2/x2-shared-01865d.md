# X2 — Semi-charged Buster retains its preparation hitbox for the transition update

Entry `$01:865D` at file offset `$00865D` in the unheadered image. ID one dispatches through $00:F95E and $01:8658. D identifies the current 64-byte weapon, DBR=$06, M8/X8 and decimal clear at entry. The return at $865D runs the tile service after every main state, including cleanup. The active handler culls after preparation or flight. A zero result schedules routine eight, state four, with the receiver gate set to four. The marker at +$0F can advance state before the active handler has finished refreshing the preparation hitbox. Flight alone installs the fixed $06:B5EE descriptor and moves six pixels on its first visit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D | +$01 | 3 | Outer routine, nested state and setup latch. | `01:8658`, `01:86AB`, `01:86AD`, `01:86BC`, `01:86C0`, `01:86DB`, `01:86DD`, `01:86FA` |
| Weapon D | +$0E | 1 | Visibility result from the display culler. | `01:86B2`, `01:86B6` |
| Weapon D | +$0F | 1 | Marker in bit seven, low seven bits give the preparation descriptor offset. | `01:86D5`, `01:86E8`, `01:86EA`, `01:873B`, `01:8775` |
| Weapon D | +$17 | 1 | Pending transfer flag and pose index consumed on return. | `01:865D`, `01:8707` |
| Weapon D | +$1A | 4 | Signed horizontal and upward speeds. | `01:8694`, `01:8696`, `01:870B` |
| Weapon D | +$20 | 2 | DBR-relative box pointer selected after the preparation tick or on first flight. | `01:8683`, `01:86F1`, `01:8701` |
| Weapon D | +$30 | 1 | Receiver gate, immediately set to four on cull. | `01:86C2`, `01:8732`, `01:8764` |
| Weapon D | +$31 | 2 | Tile directory at $05:9BFC. | `01:8685`, `01:8688` |
| Weapon D | +$33 | 4 | Integer X then Y at impact. | `01:8724`, `01:8728`, `01:875A`, `01:875E` |
| Low WRAM | $0A0D | 1 | Total shot count. | `01:8786`, `01:878C` |
| Low WRAM | $0A55 | 1 | Shared charged-shot count. | `01:8789`, `01:878C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:8662` | `6C 86` | `01` | `01:866C` | `01:865A` | Setup. |
| `01:8664` | `AD 86` | `01` | `01:86AD` | `01:865A` | Active. |
| `01:8666` | `14 87` | `01` | `01:8714` | `01:865A` | Reflection. |
| `01:8668` | `A9 86` | `01` | `01:86A9` | `01:865A` | Resume after lethal contact. |
| `01:866A` | `4D 87` | `01` | `01:874D` | `01:865A` | Impact or release. |
| `01:86C5` | `C9 86` | `01` | `01:86C9` | `01:86AF` | First nested phase. |
| `01:86C7` | `F6 86` | `01` | `01:86F6` | `01:86AF` | Following nested phase. |
| `01:871E` | `22 87` | `01` | `01:8722` | `01:8716` | First nested phase. |
| `01:8720` | `3B 87` | `01` | `01:873B` | `01:8716` | Following nested phase. |
| `01:8752` | `58 87` | `01` | `01:8758` | `01:874F` | First nested phase. |
| `01:8754` | `75 87` | `01` | `01:8775` | `01:874F` | Following nested phase. |
| `01:8756` | `86 87` | `01` | `01:8786` | `01:874F` | Release. |
| `01:8681` | `DE B5` | `06` | `06:B5DE` | `01:8680` | Use the first preparation descriptor. |
| `01:8686` | `FC 9B` | `05` | `05:9BFC` | `01:8685` | Set the tile-program directory word in bank five. |
| `01:86EF` | `DE B5` | `06` | `06:B5DE` | `01:86EE` | Add the preparation descriptor base even when state is now two. |
| `01:86FF` | `EE B5` | `06` | `06:B5EE` | `01:86FE` | Use the fixed flight box one visit after the transition. |
| `01:865E` | `B8 C9 08` | encoded | `08:C9B8` | `01:865D` | Run the tile service even after the release state. |
| `01:869B` | `59 D8 00` | encoded | `00:D859` | `01:869A` | Submit at the muzzle before assigning the first pose. |
| `01:86A5` | `90 C6 08` | encoded | `08:C690` | `01:86A4` | Start selector zero. |
| `01:86B3` | `59 D8 00` | encoded | `00:D859` | `01:86B2` | Submit after the nested update. |
| `01:86E0` | `73 C6 08` | encoded | `08:C673` | `01:86DF` | Tick even on the marker visit. |
| `01:86E4` | `ED 88` | `01` | `01:88ED` | `01:86E3` | Refresh X only for this weapon ID. |
| `01:8708` | `90 C6 08` | encoded | `08:C690` | `01:8707` | Select flight animation one. |
| `01:870C` | `AF D9 00` | encoded | `00:D9AF` | `01:870B` | Move six pixels on the same visit. |
| `01:8710` | `73 C6 08` | encoded | `08:C673` | `01:870F` | Advance animation after movement. |
| `01:871A` | `59 D8 00` | encoded | `00:D859` | `01:8719` | Submit after the handler, before the common tile update. |
| `01:8737` | `90 C6 08` | encoded | `08:C690` | `01:8736` | Start selector three. |
| `01:8749` | `73 C6 08` | encoded | `08:C673` | `01:8748` | Tick only on an unmarked record. |
| `01:876B` | `59 D8 00` | encoded | `00:D859` | `01:876A` | Submit before selector assignment. |
| `01:8771` | `90 C6 08` | encoded | `08:C690` | `01:8770` | Start selector two. |
| `01:877E` | `59 D8 00` | encoded | `00:D859` | `01:877D` | Submit the record. |
| `01:8782` | `73 C6 08` | encoded | `08:C673` | `01:8781` | Tick before the common tile call. |
| `01:878D` | `67 DB 00` | encoded | `00:DB67` | `01:878C` | Clear the slot header. The outer return still calls $08:C9B8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:8658

Complete the existing outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8658   8   8   LDX $01           ; The main routine selects one of five words.
01:865A   8   8   JSR ($8662,X)     ; Call the selected state.
01:865D   8   8   JSL $08C9B8       ; Run the tile service even after the release state.
01:8661   8   8   RTL               ; Return to the weapon pass.
```

### 01:8680

Continue the shared initializer after the explicit Y write.

```asm
; Source    M   X   Instruction       Interpretation
01:8680  16   8   LDA #$B5DE        ; Use the first preparation descriptor.
01:8683  16   8   STA $20
01:8685  16   8   LDA #$9BFC        ; Set the tile-program directory word in bank five.
01:8688  16   8   STA $31
01:868A  16   8   LDA #$0600
01:868D  16   8   BIT $10           ; Word BIT takes facing from bit six of +$11.
01:868F  16   8   BVS $01:8694      ; Keep the positive six-pixel speed when facing right.
01:8691  16   8   LDA #$FA00
01:8694  16   8   STA $1A
01:8696  16   8   STZ $1C           ; Clear vertical speed as a word.
01:8698  16   8   SEP #$20          ; Restore byte A after initialization.
01:869A   8   8   JSL $00D859       ; Submit at the muzzle before assigning the first pose.
01:869E   8   8   LDA #$0E
01:86A0   8   8   STA $16           ; Use group fourteen.
01:86A2   8   8   LDA #$00
01:86A4   8   8   JSL $08C690       ; Start selector zero.
01:86A8   8   8   RTS
```

### 01:86A9

Resume or enter the active path and check the culling result.

```asm
; Source    M   X   Instruction       Interpretation
01:86A9   8   8   LDA #$02          ; Offset six resumes routine two without resetting the nested phase.
01:86AB   8   8   STA $01
01:86AD   8   8   LDX $02           ; Reuse the existing preparation dispatch.
01:86AF   8   8   JSR ($86C5,X)     ; Call preparation or flight.
01:86B2   8   8   JSL $00D859       ; Submit after the nested update.
01:86B6   8   8   LDA $0E
01:86B8   8   8   BNE $01:86C4      ; Visible records keep their current phase.
01:86BA   8   8   LDA #$08
01:86BC   8   8   STA $01           ; Schedule routine eight.
01:86BE   8   8   LDA #$04
01:86C0   8   8   STA $02           ; State four points directly to cleanup.
01:86C2   8   8   STA $30           ; Suppress receiver contacts immediately.
01:86C4   8   8   RTS
```

### 01:86D5

Retain the marker and descriptor writes that determine the transition box.

```asm
; Source    M   X   Instruction       Interpretation
01:86D5   8   8   LDA $0F
01:86D7   8   8   BPL $01:86DF      ; Read the marker before ticking.
01:86D9   8   8   LDA #$02
01:86DB   8   8   STA $02           ; Switch to state two while still executing preparation.
01:86DD   8   8   STZ $03           ; Clear the launch latch for the next visit.
01:86DF   8   8   JSL $08C673       ; Tick even on the marker visit.
01:86E3   8   8   JSR $88ED         ; Refresh X only for this weapon ID.
01:86E6   8   8   REP #$20
01:86E8  16   8   LDA $0F
01:86EA  16   8   AND #$007F        ; Convert the updated animation flags to a byte offset.
01:86ED  16   8   CLC
01:86EE  16   8   ADC #$B5DE        ; Add the preparation descriptor base even when state is now two.
01:86F1  16   8   STA $20           ; The receiver pass can consume this pointer immediately.
01:86F3  16   8   SEP #$20
01:86F5   8   8   RTS
```

### 01:86F6

Flight performs its first integration immediately.

```asm
; Source    M   X   Instruction       Interpretation
01:86F6   8   8   LDX $03
01:86F8   8   8   BNE $01:870B      ; A nonzero latch skips setup only.
01:86FA   8   8   INC $03
01:86FC   8   8   REP #$20
01:86FE  16   8   LDA #$B5EE        ; Use the fixed flight box one visit after the transition.
01:8701  16   8   STA $20
01:8703  16   8   SEP #$20
01:8705   8   8   LDA #$01
01:8707   8   8   JSL $08C690       ; Select flight animation one.
01:870B   8   8   JSL $00D9AF       ; Move six pixels on the same visit.
01:870F   8   8   JSL $08C673       ; Advance animation after movement.
01:8713   8   8   RTS
```

### 01:8714

Reflected burst dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:8714   8   8   LDX $02
01:8716   8   8   JSR ($871E,X)     ; Visit the contact initializer or the marker wait.
01:8719   8   8   JSL $00D859       ; Submit after the handler, before the common tile update.
01:871D   8   8   RTS
```

### 01:8722

Reflected pose at the contact point.

```asm
; Source    M   X   Instruction       Interpretation
01:8722   8   8   REP #$31          ; Word A and indexes. The contact writes leave both fractional bytes intact.
01:8724  16  16   LDA $33
01:8726  16  16   STA $05
01:8728  16  16   LDA $35
01:872A  16  16   STA $08
01:872C  16  16   SEP #$30
01:872E   8   8   LDA #$02          ; Select the wait.
01:8730   8   8   STA $02
01:8732   8   8   INC $30           ; Increment the receiver gate.
01:8734   8   8   LDA #$03
01:8736   8   8   JSL $08C690       ; Start selector three.
01:873A   8   8   RTS
```

### 01:873B

A reflected marker exits without ticking.

```asm
; Source    M   X   Instruction       Interpretation
01:873B   8   8   LDA $0F
01:873D   8   8   BPL $01:8748      ; Positive flags keep the animation running.
01:873F   8   8   LDA #$08
01:8741   8   8   STA $01           ; Select routine eight.
01:8743   8   8   LDA #$04
01:8745   8   8   STA $02           ; Skip its pose setup by selecting state four.
01:8747   8   8   RTS
```

### 01:8748

Wait for the reflected marker.

```asm
; Source    M   X   Instruction       Interpretation
01:8748   8   8   JSL $08C673       ; Tick only on an unmarked record.
01:874C   8   8   RTS
```

### 01:874D

Impact dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:874D   8   8   LDX $02
01:874F   8   8   JMP ($8752,X)     ; Three short tails for setup, wait and release.
```

### 01:8758

Impact setup.

```asm
; Source    M   X   Instruction       Interpretation
01:8758   8   8   REP #$31          ; Copy integer contact coordinates.
01:875A  16  16   LDA $33
01:875C  16  16   STA $05
01:875E  16  16   LDA $35
01:8760  16  16   STA $08
01:8762  16  16   SEP #$30
01:8764   8   8   INC $30           ; Suppress receiver scans.
01:8766   8   8   LDA #$02
01:8768   8   8   STA $02
01:876A   8   8   JSL $00D859       ; Submit before selector assignment.
01:876E   8   8   LDA #$02
01:8770   8   8   JSL $08C690       ; Start selector two.
01:8774   8   8   RTS
```

### 01:8775

Impact advances even when scheduling cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:8775   8   8   LDA $0F
01:8777   8   8   BPL $01:877D      ; A negative marker selects the release phase.
01:8779   8   8   LDA #$04
01:877B   8   8   STA $02
01:877D   8   8   JSL $00D859       ; Submit the record.
01:8781   8   8   JSL $08C673       ; Tick before the common tile call.
01:8785   8   8   RTS
```

### 01:8786

Release the semi-charged slot.

```asm
; Source    M   X   Instruction       Interpretation
01:8786   8   8   DEC $0A0D         ; Decrement the total.
01:8789   8   8   DEC $0A55         ; Decrement the charged count.
01:878C   8   8   JSL $00DB67       ; Clear the slot header. The outer return still calls $08:C9B8.
01:8790   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-service-01892b.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-pool-f90d-06.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-service-08c9b8.md`
- `docs/parity/native-code/x2/x2-shared-01d3ed.md`
- `docs/parity/native-code/x2/x2-actor-64.md`
- `XSharp.Gameplay.X2/NativeBuster.cs`
- `XSharp.Gameplay.X2/PlayerWeaponController.cs`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `XSharpShared/Engine/Players/X2/BusterAnimationData.cs`
- `XSharp.Tests/X2BusterControlTests.cs`
- `tools/parity/test_x2_bank01_buster.py`

## Open questions

- Initialization is step zero. With firing pose two, player (100,100), right facing and initial slot fractions (128,64), steps eight and nine both use $06:B5EA. Step nine already reports state two, substate zero and flags $8C. Center offset after orientation is (+6,0) with half extents (19,9). Step ten moves from (125.5,94.25) to (131.5,94.25) and switches to $06:B5EE, offset (+5,0), half extents (22,12). The mirrored test exercises the opposite orientation.
- This matters before another frame. With $1F35, $1F25 and $1F27 clear the CPU test runs the ordinary scheduler from $00:CEAB. Weapon $10D8 publishes its descriptor at $01:86F1. The enemy pass then initializes an ID $64 receiver at $0D18 and checks that shot through $08:D79A and $08:D865. The receiver uses $06:DC0B with half extents (9,9). At Y=94 the rightward case accepts receiver X=159 and rejects 160, 161 and 162. At X=125 the vertical edge accepts Y=112 and rejects 113. The scan stops before consuming the returned carry. These coordinates are synthetic.
- X2BusterControl.Hitbox selects index 16 whenever state is nonzero. That already selects the flight box at step nine, permitting centers through X=161 in the same rightward example. Compare the externally callable hitbox at steps eight, nine and ten. The state and animation counters in NativeFlightMatchesIndependentOriginalMovieStates do not test that property. Entity collision ordering in a running stage remains to be measured.
- Independent injected contact states retain the slot fractions. The reflected selector-three sequence retires on visit 15 counted from one, while selector two retires on visit 11. Reflection skips the animation tick at its marker. Impact still advances it. An intentionally rearmed +$17 before retirement produces a 16-byte queue increment even after $00:DB67 clears the header. Normal pending-transfer frequency at release remains open.
