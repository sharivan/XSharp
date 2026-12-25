# X1 — Unplaced camera lock and interrupted setup

In X1 USA 1.0 (SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1), type 2 selector $0A has a valid directory entry but no placements in the 13 reviewed streams. Phase zero tests player X against 3840 pixels. The next phase requests camera limits of X = 3840 and Y = 1024, changes five scheduling bytes and calls $81:9F85. In this revision that address is the high byte of another routine's immediate operand. Entering it as an opcode gives BRK. The native vector reaches the default self-branch. The later camera-equality and release code can be read statically, but this setup path cannot be treated as a functioning camera transition. No enabled XSharp route or normal producer for this selector was established.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at $1D08 + $10 * i, i = 0..15 | +$00 | 1 | Activity byte. The ordinary pass accepts any nonzero value. The restricted pass checks bit 7. The allocator checks both this byte and phase as one word. Phase zero writes $FF when the threshold passes. | `80:D3B9`, `80:D3DA`, `81:FEA8`, `82:830C` |
| Type 2 slot at $1D08 + $10 * i, i = 0..15 | +$01 | 1 | Raw byte offset into $81:FE8C. Values $00, $02 and $04 select the threshold, setup and camera comparison. Offsets $06 and $08 share a return. There is no local range or alignment check. | `81:FE86`, `81:FE88`, `81:FEA4`, `81:FEC8`, `81:FF0E`, `81:FF11` |
| Type 2 slot at $1D08 + $10 * i, i = 0..15 | +$0A | 1 | Event ID shifted left once for the bank-$80 table. $0A selects byte offset $14 in both passes. No source parameter or marker coordinate is used on the verified threshold or setup prefix. | `80:D3BD`, `80:D3BF`, `80:D3DE`, `80:D3E0` |
| Player direct page $0BA8 | +$05 | 2 | Integer X in pixels. The comparison is unsigned and inclusive at $0F00. Neither a Y interval nor a direction-of-travel test is part of this branch. | `81:FE98`, `81:FE9B`, `81:FEA0` |
| Foreground camera at $1E48 | +$05 | 2 | Live integer X at $1E4D. The phase-four code tests $0F00 for equality before considering Y. | `81:FEE8`, `81:FEEB`, `81:FEEE` |
| Foreground camera at $1E48 | +$08 | 2 | Live integer Y at $1E50. The release comparison requires exactly $0400 pixels. | `81:FEF0`, `81:FEF3`, `81:FEF6` |
| Foreground camera at $1E48 | +$0A | 2 | Camera limit adjustment step at $1E52. The event writes only its low byte. An effective word of two requires an existing zero high byte. | `81:FEBF`, `81:FEC3` |
| Foreground camera at $1E48 | +$16 | 2 | Requested minimum X at $1E5E. The setup stores $0F00 pixels. | `81:FEB3` |
| Foreground camera at $1E48 | +$18 | 2 | Requested maximum X at $1E60. The setup stores $0F00 pixels. | `81:FEB0` |
| Foreground camera at $1E48 | +$20 | 2 | Requested minimum Y at $1E68. The setup stores $0400 pixels. | `81:FEBC` |
| Foreground camera at $1E48 | +$26 | 2 | Requested maximum Y at $1E6E. The setup stores $0400 pixels. | `81:FEB9` |
| Low WRAM | $1F13 | 5 | Five one-byte scheduling selectors for weapon and charge effects, the $1428 pool, vehicle and enemies, items, and small effects respectively. Incremented separately modulo 256. The conditional cleanup encodes clears, not decrements. | `81:FECA`, `81:FECD`, `81:FED0`, `81:FED3`, `81:FED6`, `81:FEFD`, `81:FF00`, `81:FF03`, `81:FF06`, `81:FF09` |
| Low WRAM | $1F18 | 1 | Zero selects the ordinary event pass and any nonzero value the restricted pass. The setup and conditional cleanup cover only $1F13 through $1F17. | `80:D2A0`, `80:D2A3`, `80:D2A5`, `80:D2AA` |
| Program bank $80 | $F5B0 | 70 | Directory of 35 words in the reviewed image. The event's raw ID is doubled without a local bounds check. The $0A word at $F5C4 points to the JSL followed by RTS at $80:F628. | `80:D3C1`, `80:D3E2`, `80:F628`, `80:F62C` |
| Program bank $81 | $FE8C | 10 | Five adjacent little-endian handler offsets. The two final words point at the same single-instruction return immediately before event $0B. | `81:FE88`, `81:FE96`, `81:FEAB`, `81:FEE6`, `81:FF11` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D2A6` | `D2 D3` | `80` | `80:D3D2` | `80:D2A5` | Nonzero scheduler selector chooses the restricted type 2 pass. |
| `80:D2AB` | `B1 D3` | `80` | `80:D3B1` | `80:D2AA` | Zero scheduler selector chooses the ordinary type 2 pass. |
| `80:F5C4` | `28 F6` | `80` | `80:F628` | `80:D3C1` | Selector $0A occupies byte offset $14. The restricted pass at $80:D3E2 shares this exact entry. |
| `80:F629` | `86 FE 81` | encoded | `81:FE86` | `80:F628` | The five-byte veneer performs a long call to the event and returns to the bank-$80 slot loop. |
| `81:FE8C` | `96 FE` | `81` | `81:FE96` | `81:FE88` | Phase $00. Unsigned horizontal threshold. |
| `81:FE8E` | `AB FE` | `81` | `81:FEAB` | `81:FE88` | Phase $02. Camera requests, phase write and scheduling changes before the non-returning call. |
| `81:FE90` | `E6 FE` | `81` | `81:FEE6` | `81:FE88` | Phase $04. Exact comparison of both camera coordinates. Its normal reachability is unproved. |
| `81:FE92` | `11 FF` | `81` | `81:FF11` | `81:FE88` | Phase $06. Return without retirement. |
| `81:FE94` | `11 FF` | `81` | `81:FF11` | `81:FE88` | Phase $08. Same return. No writer of this offset appears here. |
| `81:FEDA` | `85 9F` | `81` | `81:9F85` | `81:FED9` | First setup call. The destination byte is $00, which vectors through native BRK. It is also the last immediate byte at $81:9F83. Inside the item at `81:9F83`. |
| `81:FEDD` | `87 A1` | `81` | `81:A187` | `81:FEDC` | Encoded only. The normal surrounding code prepares X and Y before this instruction. |
| `81:FEE0` | `6F A2` | `81` | `81:A26F` | `81:FEDF` | Encoded only. The target overlaps the branch displacement at $81:A26E. Inside the item at `81:A26E`. |
| `81:FEE3` | `8B A2` | `81` | `81:A28B` | `81:FEE2` | Encoded only. The destination inspects a local visibility byte. |
| `81:FEFB` | `AD 9F` | `81` | `81:9FAD` | `81:FEFA` | Encoded after the equal-coordinate tests. The target overlaps the final operand byte of $81:9FAB. No valid event-service return was established. Inside the item at `81:9FAB`. |
| `00:FFAD` | `97 80 80` | encoded | `80:8097` | `00:FFAC` | The native BRK vector word at $00:FFE6 selects this trampoline, whose operand leads to a self-branch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D2A0

Select the type 2 pass after the small-effect update.

```asm
; Source    M   X   Instruction       Interpretation
80:D2A0   8   8   LDX $1F18         ; Read the independent type 2 selector. The five increments in the event stop one byte before this address.
80:D2A3   8   8   BEQ $80:D2AA      ; Zero selects ordinary processing.
80:D2A5   8   8   JSR $D3D2         ; Nonzero selects the pass admitting only negative status bytes.
80:D2A8   8   8   BRA $80:D2AD      ; Both paths rejoin at $80:D2AD.
```

### 80:D2AA

Call the ordinary event pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D2AA   8   8   JSR $D3B1         ; Visit all sixteen records in ascending order.
```

### 80:D3B1

Process any record with a nonzero status.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20          ; Widen A to load the first slot address.
80:D3B3  16   8   LDA #$1D08
80:D3B6  16   8   TCD               ; Set the direct page to the current 16-byte record.
80:D3B7  16   8   SEP #$30          ; The event call starts with 8-bit A, X and Y.
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip the slot only when the activity byte is zero.
80:D3BD   8   8   LDA $0A           ; Read the event ID from +$0A.
80:D3BF   8   8   ASL A             ; Double the byte without a local range test. Selector $0A becomes offset $14.
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Use the program bank and little-endian table. Offset $14 selects the word at $80:F5C4.
80:D3C4   8   8   REP #$21          ; Widen A and clear carry even if a phase returned with M already clear.
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Add the 16-byte stride to D.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Continue below the exclusive end $1E08.
80:D3CF  16   8   SEP #$30          ; Restore byte widths before returning.
80:D3D1   8   8   RTS
```

### 80:D3D2

Process only records marked with bit 7.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20          ; Widen A to load the first slot address.
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD               ; Set the direct page to the current 16-byte record.
80:D3D8  16   8   SEP #$30          ; The event call starts with 8-bit A, X and Y.
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; A status of $00 through $7F skips dispatch. The $FF written by phase zero passes this test.
80:D3DE   8   8   LDA $0A           ; Read the event ID from +$0A.
80:D3E0   8   8   ASL A             ; Double the byte without a local range test. Selector $0A becomes offset $14.
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Use the program bank and little-endian table. Offset $14 selects the word at $80:F5C4.
80:D3E5   8   8   REP #$21          ; Widen A and clear carry even if a phase returned with M already clear.
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010        ; Add the 16-byte stride to D.
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Continue below the exclusive end $1E08.
80:D3F0  16   8   SEP #$30          ; Restore byte widths before returning.
80:D3F2   8   8   RTS
```

### 80:F628

Bridge the bank-$80 word table to the bank-$81 handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F628   8   8   JSL $81FE86       ; The long call saves the bank and return address for the event's RTL.
80:F62C   8   8   RTS               ; Return to the selected pool loop after the long call returns.
```

### 81:FE86

Dispatch a phase through five inline words.

```asm
; Source    M   X   Instruction       Interpretation
81:FE86   8   8   LDX $01           ; Read +$01 directly as a byte offset, not an ordinal.
81:FE88   8   8   JSR ($FE8C,X)     ; Offsets $00, $02, $04, $06 and $08 have entries before the code at $81:FE96. The last two share an RTS.
81:FE8B   8   8   RTL               ; Return to $80:F62C after a phase returns. The instruction length is independent of M.
```

### 81:FE96

Phase zero waits for an unsigned horizontal threshold.

```asm
; Source    M   X   Instruction       Interpretation
81:FE96   8   8   REP #$20          ; Widen only the accumulator.
81:FE98  16   8   LDA $0BAD         ; Read the integer X word from player $0BA8 + $05.
81:FE9B  16   8   CMP #$0F00        ; Compare with $0F00 (3840 pixels).
81:FE9E  16   8   SEP #$20          ; Restore byte A while preserving the comparison carry.
81:FEA0   8   8   BCC $81:FEAA      ; Below threshold, leave both status and phase unchanged. Equality qualifies.
81:FEA2   8   8   LDA #$02
81:FEA4   8   8   STA $01           ; Select phase $02 for the next dispatch. No slot coordinate or parameter enters the test.
81:FEA6   8   8   LDA #$FF
81:FEA8   8   8   STA $00           ; Store $FF, making this slot eligible for either scheduling pass.
81:FEAA   8   8   RTS               ; No fall-through into the limit writes.
```

### 81:FEAB

Phase two fixes both requested camera ranges, then reaches a non-returning call.

```asm
; Source    M   X   Instruction       Interpretation
81:FEAB   8   8   REP #$20          ; Widen A to set whole-pixel bounds.
81:FEAD  16   8   LDA #$0F00
81:FEB0  16   8   STA $1E60         ; Set the requested maximum X to $0F00.
81:FEB3  16   8   STA $1E5E         ; Set the matching minimum X. These stores do not change the live origin directly.
81:FEB6  16   8   LDA #$0400
81:FEB9  16   8   STA $1E6E         ; Set the requested maximum Y to $0400.
81:FEBC  16   8   STA $1E68         ; Set the matching minimum Y.
81:FEBF  16   8   SEP #$20          ; Restore byte A before writing the camera step.
81:FEC1   8   8   LDA #$02
81:FEC3   8   8   STA $1E52         ; Set only the low byte of the camera step to two. The existing high byte survives.
81:FEC6   8   8   LDA #$04
81:FEC8   8   8   STA $01           ; Write phase $04 before the calls. A stored state does not prove another scheduler pass occurs.
81:FECA   8   8   INC $1F13         ; Increment the first of five independent scheduling selectors, with byte wrap.
81:FECD   8   8   INC $1F14         ; Increment the $1428 pool selector.
81:FED0   8   8   INC $1F15         ; Increment the selector shared by the vehicle and enemy passes.
81:FED3   8   8   INC $1F16         ; Increment the item selector.
81:FED6   8   8   INC $1F17         ; Increment the small-effect selector. The type 2 selector $1F18 is untouched.
81:FED9   8   8   JSR $9F85         ; The operand resolves to $81:9F85. A separate decode from that byte gives BRK with signature $9D. The native vector at $00:FFE6 holds $FFAC, which leads to the default loop.
```

### 81:FEDC

Encoded continuation after the interrupted call, with no established execution.

```asm
; Source    M   X   Instruction       Interpretation
81:FEDC   8   8   JSR $A187         ; This call would enter $81:A187 after the index setup of a different routine. The recorded byte widths are illustrative for these fixed-length opcodes.
81:FEDF   8   8   JSR $A26F         ; The encoded destination $81:A26F is also a branch displacement. It is not verified as an event helper.
81:FEE2   8   8   JSR $A28B         ; $81:A28B reads +$0E of the active direct page. Nothing here establishes the expected context.
81:FEE5   8   8   RTS               ; The preceding BRK prevents a normal return to this continuation on the path shown.
```

### 81:FEE6

Phase four compares both live camera coordinates for exact equality.

```asm
; Source    M   X   Instruction       Interpretation
81:FEE6   8   8   REP #$20          ; Analyze this independently dispatched phase with the usual byte-width entry.
81:FEE8  16   8   LDA $1E4D         ; Read the live horizontal scroll word.
81:FEEB  16   8   CMP #$0F00
81:FEEE  16   8   BNE $81:FF10      ; A mismatch goes directly to RTS with A still 16-bit. Neither greater-than nor less-than qualifies.
81:FEF0  16   8   LDA $1E50         ; Only an exact X match reaches the live vertical scroll read.
81:FEF3  16   8   CMP #$0400
81:FEF6  16   8   BNE $81:FF10      ; A Y mismatch also returns with 16-bit A.
81:FEF8  16   8   SEP #$20          ; An exact pair restores byte A.
81:FEFA   8   8   JSR $9FAD         ; This JSR targets the high operand byte of the JMP at $81:9FAB. A compatible returning helper is not established.
```

### 81:FEFD

Conditional cleanup encoding after the unresolved phase-four call.

```asm
; Source    M   X   Instruction       Interpretation
81:FEFD   8   8   STZ $1F13         ; If the call returned with byte A, these five stores would clear the same selectors incremented in setup.
81:FF00   8   8   STZ $1F14
81:FF03   8   8   STZ $1F15
81:FF06   8   8   STZ $1F16
81:FF09   8   8   STZ $1F17         ; Last such store. Clearing would discard any earlier values instead of reversing each increment.
81:FF0C   8   8   LDA #$06          ; The immediate is shown under the byte-width return assumption. This is not a proved execution path.
81:FF0E   8   8   STA $01           ; The encoded next phase is $06. This does not clear the active byte.
```

### 81:FF10

Return after a failed camera comparison.

```asm
; Source    M   X   Instruction       Interpretation
81:FF10  16   8   RTS               ; Both failed comparisons arrive with M16. The caller's RTL and veneer RTS have fixed widths and the pool loop immediately applies REP #$21.
```

### 81:FF11

Shared phase-six and phase-eight return.

```asm
; Source    M   X   Instruction       Interpretation
81:FF11   8   8   RTS               ; Both entries return without changing the slot. Neither entry retires it.
```

### 81:9F83

Check the ordinary instruction spanning the phase-two target.

```asm
; Source    M   X   Instruction       Interpretation
81:9F83  16  16   LDA #$0030        ; In the existing debris routine the accumulator is 16-bit. The word literal $0030 spans $81:9F84..9F85. Its high byte is the $00 reached by the event call.
81:9F86  16  16   STA $001E,X       ; The following word store starts with $9D, also the signature byte when decoded from $81:9F85.
```

### 81:9FAB

Check the instruction containing the phase-four call target.

```asm
; Source    M   X   Instruction       Interpretation
81:9FAB   8  16   JMP $9F17         ; This normal jump back to $81:9F17 ends at $81:9FAD. The last operand byte is exactly the address encoded by the phase-four JSR.
```

### 81:A17D

Check the setup skipped by the first encoded continuation target.

```asm
; Source    M   X   Instruction       Interpretation
81:A17D   8   8   REP #$10          ; The separate routine widens the indexes before reading its fields.
81:A17F   8  16   LDA #$00
81:A181   8  16   XBA               ; Place zero in the hidden accumulator byte before loading an index.
81:A182   8  16   LDA $0B
81:A184   8  16   TAY
81:A185   8  16   LDX $0C           ; Read the 16-bit X address at +$0C.
81:A187   8  16   LDA $003A,X       ; The unexecuted event continuation would begin here without this index setup.
```

### 81:A25F

Locate the branch operand at the next encoded destination.

```asm
; Source    M   X   Instruction       Interpretation
81:A25F   8   8   BIT $11
81:A261   8   8   BVS $81:A276      ; An alternate direction skips this path.
81:A263   8   8   JSL $828174       ; The movement call restores byte A before REP widens it for the signed-speed comparison.
81:A267   8   8   REP #$20
81:A269  16   8   LDA #$FA00
81:A26C  16   8   CMP $1A
81:A26E  16   8   BMI $81:A272      ; The relative displacement byte at $81:A26F is $02. It cannot be assumed to be an ordinary subroutine entry.
81:A270  16   8   STA $1A
81:A272  16   8   SEP #$20
81:A274   8   8   BRA $81:A287      ; This separate motion path continues at $81:A287.
```

### 81:A28B

Identify the final continuation target by its direct-page dependency.

```asm
; Source    M   X   Instruction       Interpretation
81:A28B   8   8   LDA $0E           ; Read the current record's +$0E, not a camera coordinate.
81:A28D   8   8   BEQ $81:A2C0      ; If clear, branch toward a different object's cleanup at $81:A2C0.
81:A28F   8   8   JSL $848EEA       ; Otherwise advance its script. The inactive event continuation provides no established script context.
81:A293   8   8   RTS
```

### 00:FFAC

Resolve the native BRK vector trampoline.

```asm
; Source    M   X   Instruction       Interpretation
00:FFAC   8   8   JML $808097       ; Bank zero native BRK vector $FFE6 contains $FFAC. The long jump enters the same default path used by other unhandled vectors.
```

### 80:8097

Check the default branch target.

```asm
; Source    M   X   Instruction       Interpretation
80:8097   8   8   BRA $80:8097      ; This fixed-length branch returns to itself. It contains no RTI or RTS to resume the interrupted event.
```

### 82:8307

Identify the type 2 allocation pool independently of the dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
82:8307   8   8   REP #$30          ; A and indexes become 16-bit for the slot search.
82:8309  16  16   LDX #$1D08        ; The first candidate is $1D08.
82:830C  16  16   LDA $0000,X       ; Load status and phase together. A zero activity byte alone does not guarantee that the allocator accepts the slot.
82:830F  16  16   BEQ $82:833B      ; A zero word selects the shared success return, preserving the candidate address in X.
82:8311  16  16   TXA
82:8312  16  16   CLC
82:8313  16  16   ADC #$0010        ; Advance exactly 16 bytes per occupied record.
82:8316  16  16   TAX
82:8317  16  16   CPX #$1E08
82:831A  16  16   BCC $82:830C      ; Continue only below $1E08, allowing sixteen candidates.
82:831C  16  16   SEP #$20
82:831E   8  16   LDA #$01          ; Failure returns one and leaves Z clear. No selector is installed by this allocator.
82:8320   8  16   RTL
```

### 82:833B

Return the free type 2 slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set byte A and the zero flag while retaining 16-bit X. The producer must initialize the record.
82:833D   8  16   RTL
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/native-code/x1/x1-camera-lock.md`
- `docs/parity/native-code/x1/x1-boot-scheduler.md`

## Open questions

- The pinned 13-stream inventory has no type 2 placement of $0A. The inspected exporter switch has no dedicated case for it. That absence alone would not rule out a child event. The four direct JSL references found to $82:8307 are $82:C35C, $82:F0B6, $82:F0F7 and $83:FE75. Their selector writes are $12, $10, $11 and $1B respectively. Indirect creation and other initialization routes were not exhaustively ruled out.
- The $81:9F85 entry is reported as an overlapping call target, not as a second instruction start inside the established word load. The BRK vector and default branch were verified directly. No emulator execution, alternative revision or successful transition to phase four was observed.
- The cleanup after $81:FEFA is conditional on an unproved return with byte A. On the independent mismatch path the compare returns with 16-bit A and both outer loops handle that width. No claim is made that the event restores the camera, retires its own record or performs a usable scene transition.
- Camera words and scheduling bytes are interpreted through the low WRAM mirror and the separately reviewed foreground controller. The event only requests limits. Effective position, camera convergence, simultaneous event writes and actual gameplay eligibility remain unmeasured.
