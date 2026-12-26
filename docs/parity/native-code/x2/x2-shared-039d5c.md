# X2 — Rideroid G fist contact descriptors, equality edges and body restoration

Entry `$03:9D5C` at file offset `$019D5C` in the unheadered image. X2 USA type 3 ID $2F with D at the pilot, DBR=$06, M8, X8 and binary arithmetic. Punch, AirPunch and DashPunch call this secondary contact check before advancing their scripts. Bit 6 of the current flags enables a short-lived four-damage descriptor at $06:CDA8 plus ((flags & $30) >> 2). The signed center offset mirrors with facing. The routine tests player contact and then writes the fixed body pointer $CD9E and contact power three, even after a miss or an inhibited check.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $2F | $03 | 1 | Ground Punch entry latch. | `03:99FF`, `03:9A03` |
| Type 3 ID $2F | $0F | 1 | Animation flags, bit 7 end, bit 6 fist and bits 4 and 5 row. | `03:9A0B`, `03:9D5C`, `03:9D62`, `03:9D64` |
| Type 3 ID $2F | $20 | 2 | Bank-$06 collision descriptor pointer. | `03:9D6C`, `03:9D82`, `03:9D86` |
| Type 3 ID $2F | $26 | 1 | Four for the fist, three afterward. | `03:9D72`, `03:9D8A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:98C7` | `FF 99` | `03` | `03:99FF` | `03:984D` | Action $08 at $03:99FF. |
| `03:9D6A` | `A8 CD` | `06` | `06:CDA8` | `03:9D69` | Immediate bank-$06 fist descriptor base before marker indexing. |
| `03:9A08` | `90 C6 08` | encoded | `08:C690` | `03:9A07` | Install pose two on first entry. |
| `03:9A12` | `2E 9E` | `03` | `03:9E2E` | `03:9A11` | Completion selects Pause. |
| `03:9A15` | `5C 9D` | `03` | `03:9D5C` | `03:9A14` | Test fist contact first. |
| `03:9A18` | `73 C6 08` | encoded | `08:C673` | `03:9A17` | Advance pose two after the test. |
| `03:9B15` | `5C 9D` | `03` | `03:9D5C` | `03:9B14` | Test the same fist before the arc step. |
| `03:9BB1` | `5C 9D` | `03` | `03:9D5C` | `03:9BB0` | Test the fist before horizontal movement. |
| `03:9D75` | `52 D7 08` | encoded | `08:D752` | `03:9D74` | Use the ordinary contact gate and inclusive box routine. |
| `03:9D7D` | `1E 85 00` | encoded | `00:851E` | `03:9D7C` | Queue command $34 on a successful contact. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:984B

Existing active pilot dispatch anchoring the action words.

```asm
; Source    M   X   Instruction       Interpretation
03:984B   8   8   LDX $02           ; Read the even action offset.
03:984D   8   8   JSR ($98BF,X)     ; Call its bank $03 handler. Body submission follows at $03:9850 even if the handler just selected another action.
```

### 03:99FF

Ground Punch entry and end check.

```asm
; Source    M   X   Instruction       Interpretation
03:99FF   8   8   LDX $03           ; Test the phase latch.
03:9A01   8   8   BNE $03:9A0B
03:9A03   8   8   INC $03
03:9A05   8   8   LDA #$02
03:9A07   8   8   JSL $08C690       ; Install pose two on first entry.
03:9A0B   8   8   LDA $0F
03:9A0D   8   8   BPL $03:9A14      ; Nonnegative marker permits a contact test.
03:9A0F   8   8   LDA #$06
03:9A11   8   8   JMP $9E2E         ; Completion selects Pause.
```

### 03:9A14

Ground Punch call site.

```asm
; Source    M   X   Instruction       Interpretation
03:9A14   8   8   JSR $9D5C         ; Test fist contact first.
03:9A17   8   8   JSL $08C673       ; Advance pose two after the test.
03:9A1B   8   8   RTS
```

### 03:9B14

AirPunch call site.

```asm
; Source    M   X   Instruction       Interpretation
03:9B14   8   8   JSR $9D5C         ; Test the same fist before the arc step.
```

### 03:9BB0

DashPunch call site.

```asm
; Source    M   X   Instruction       Interpretation
03:9BB0   8   8   JSR $9D5C         ; Test the fist before horizontal movement.
```

### 03:9D5C

Conditional descriptor swap and unconditional restoration for an active marker.

```asm
; Source    M   X   Instruction       Interpretation
03:9D5C   8   8   BIT $0F           ; BIT copies the pose bit into V.
03:9D5E   8   8   BVC $03:9D8C      ; Inactive returns with all body fields intact.
03:9D60   8   8   REP #$21          ; Clear carry and widen A.
03:9D62  16   8   LDA $0F
03:9D64  16   8   AND #$0030        ; Isolate bits 4 and 5.
03:9D67  16   8   LSR A
03:9D68  16   8   LSR A             ; The second shift leaves carry clear and a byte offset divisible by four.
03:9D69  16   8   ADC #$CDA8        ; Add the base of the bank-$06 descriptor sequence.
03:9D6C  16   8   STA $20           ; Install the temporary contact pointer.
03:9D6E  16   8   SEP #$20
03:9D70   8   8   LDA #$04
03:9D72   8   8   STA $26           ; Assign power four before checking the player.
03:9D74   8   8   JSL $08D752       ; Use the ordinary contact gate and inclusive box routine.
03:9D78   8   8   BEQ $03:9D80      ; A zero result skips the command.
03:9D7A   8   8   LDA #$34
03:9D7C   8   8   JSL $00851E       ; Queue command $34 on a successful contact.
03:9D80   8   8   LDA #$9E
03:9D82   8   8   STA $20           ; Restore the low byte of the fixed body descriptor.
03:9D84   8   8   LDA #$CD
03:9D86   8   8   STA $21           ; Restore the high byte.
03:9D88   8   8   LDA #$03
03:9D8A   8   8   STA $26           ; Set power three even after a miss.
03:9D8C   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-rideroid-g.md`
- `docs/parity/native-code/x2/x2-pool-fa37-21.md`
- `docs/parity/native-code/x2/x2-shared-038128.md`
- `docs/parity/native-code/x2/x2-shared-038634.md`
- `docs/enemies/native/review/X2-RideroidG.md`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidG.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/RideroidGAnimation.cs`
- `XSharp.Tests/X2RideroidGReviewTests.cs`
- `docs/parity/native-code/x2/x2-pool-fa37-18.md`
- `XSharpShared/Engine/Consts.cs`
- `XSharpShared/Math/Fixed/Geometry/Box.cs`
- `XSharpShared/Math/Fixed/Interval.cs`
- `tools/parity/test_x2_bank03_rideroid.py`

## Open questions

- fist_overlap_samples sets the pilot at (100,100), player HP 16, standing descriptor $06:A153 with (0,−1,6,14) and both actor directions. For flags $40, $50 and $60 the bank-$06 rows hold (−6,4,9,7), (−35,4,9,7) and (−37,4,13,7). The test sweeps both axes and all corners in 534 cases. A hit requires |dx − side × reach| ≤ 15 for reaches 6 and 35 or ≤ 19 for reach 37, and |dy − 5| ≤ 21. Offsets are relative to the pilot origin. The carry from $08:D902 and $08:D949 accepts equality even though INC follows each subtraction.
- With the first descriptor and right facing, player offsets (21,5) and (22,5) give a hit and a miss. On the hit, $0A7B=$8E precedes $09FF=12 then $8C and the command at $03:9D7C. A preexisting $0A62=1 skips the overlap call. An inactive marker preserves the initial body power two. Ground Punch uses the three rows for 3, 3 and 6 visits, then six visits without a fist before selecting Pause on visit 19. The possible fourth offset is outside this observed script.
- RideroidGMotion.ShowFist selects the same reaches. RideroidG.UpdateController builds a box of width twice the radius and height 14. Box.IsOverlaping uses the default left and top inclusive, right and bottom exclusive sides. The equality cases distinguish that policy from the native test at integral positions. Results concern the isolated fist only, before the ordinary body pass, movement in airborne or dashing actions and any later player tick.
