# X1 — Capsule hologram, small-pool admission and dialogue opening

Static X1 review connects the hologram animation flag to the small-pool window and the text task. Allocation tests a two-byte header across 31 slots and returns without publishing a window when full. The hologram has already changed phase. In the scheduler branch at $80:D293, a new occupancy byte of $01 qualifies only for the full pass. For a clean record starting at zero, the first idle request is followed by initialization on the next scheduled visit. Opening reaches 88 by 48 on its 88th visit and starts text on its 89th. XSharp should count scheduled window updates separately from elapsed video frames and preserve the distinction between window existence and text-task status.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hologram direct page | +$02 | 1 | Even byte offset in the secondary state table. The flag transition writes $02 before the window request. | `88:A7F8`, `88:A840` |
| Hologram direct page | +$03 | 1 | Per-phase initialization byte. The animation transition clears it. | `88:A829`, `88:A82D`, `88:A842`, `88:A86C` |
| Hologram direct page | +$0F | 1 | Animation flags. Bit 7 permits the window request after advancement. | `88:A83A`, `88:A83C` |
| Shared low WRAM | $1F7A | 1 | Stage index into the message byte table and selector for the stage 5 palette exception. | `88:A85E`, `83:F536` |
| ROM, assumed DBR $86 | $D4E3 | 9 | Message IDs indexed by stage. The nine-byte range covers indices 0 through 8. Only the five capsule stages have been interpreted. | `88:A861` |
| Shared low WRAM | $1F3C | 1 | Scene signal read in hologram phase $02 before the next initialization. Its producer is outside this review. | `88:A870` |
| Shared low WRAM | $1F3B | 1 | Receives the window actor ID on successful allocation. | `83:F758` |
| Shared low WRAM | $1F2C | 1 | The constructor sets bit 7 on success. This is separate from task status. | `83:F75D` |
| Shared low WRAM | $1F17 | 1 | Scheduler selector. Zero chooses the full pass and nonzero chooses the sign-filtered pass. | `80:D293`, `80:D296` |
| Shared low WRAM | $1F25 | 1 | Resource queue busy indicator. A nonzero value holds the startup request. | `83:F525`, `83:F528` |
| Shared low WRAM | $00A2 | 1 | Bit 2 requests a text-map clear before initialization. | `83:F52E` |
| Shared low WRAM | $0000 | 1 | Initially the center X argument. Reused later as a count of changed axes, ranging from zero through two. | `88:A84C`, `83:F760`, `83:F5C5`, `83:F5CE`, `83:F5D9`, `83:F5DE` |
| Small-pool record at $1928 + $20 * i, 0 <= i < 31 | +$00 | 1 | Occupancy byte. Allocation reads this and +$01 together as a word, whereas scheduling checks this byte alone and can filter on bit 7. | `82:82D8`, `83:F750`, `80:D363`, `80:D388`, `80:D38C` |
| Small-pool record at $1928 + $20 * i, 0 <= i < 31 | +$01 | 1 | Primary window state. The free-header test requires zero. Initialization increments it to enter active dispatch. | `82:82D8`, `83:F51A`, `83:F532` |
| Small-pool record at $1928 + $20 * i, 0 <= i < 31 | +$02 | 1 | During startup, zero requests a clear and nonzero selects initialization. Active byte offsets $00, $02, $04, $06 select opening, wait, closing and cleanup. | `83:F521`, `83:F52A`, `83:F534`, `83:F5B8`, `83:F5EB`, `83:F5F8` |
| Small-pool record at $1928 + $20 * i, 0 <= i < 31 | +$04 | 2 | Two independent bytes. Center X and center Y are 128 and 80 pixels respectively. | `83:F763`, `83:F769` |
| Small-pool record at $1928 + $20 * i, 0 <= i < 31 | +$06 | 1 | Message ID forwarded to the text task after expansion. | `83:F77B`, `83:F5E3` |
| Small-pool record at $1928 + $20 * i, 0 <= i < 31 | +$07 | 2 | Target half-width and half-height bytes in pixels, 88 and 48 for this caller. | `83:F76F`, `83:F775`, `83:F5C8`, `83:F5D3` |
| Small-pool record at $1928 + $20 * i, 0 <= i < 31 | +$0A | 1 | Actor ID $2A. The scheduler doubles this byte to select a dispatch word. | `83:F755`, `80:D36B`, `80:D392` |
| Small-pool record at $1928 + $20 * i, 0 <= i < 31 | +$0E | 1 | Bit 7 is cleared before dispatch. The filtered pass tests it instead for positive occupancy. | `80:D369`, `80:D390`, `80:D39B` |
| Small-pool record at $1928 + $20 * i, 0 <= i < 31 | +$1A | 2 | Current horizontal and vertical half extents in pixels. Initialization clears both, then each unequal axis increments by one per scheduled opening visit. | `83:F59B`, `83:F59D`, `83:F5CA`, `83:F5D1`, `83:F5D5`, `83:F5DC` |
| Shared low WRAM | $0060 | 1 | Text task status set to $30 on startup. The window waits for zero before scheduling closing. | `80:EA0F`, `83:F5F1` |
| Shared low WRAM | $1F32 | 1 | Message ID written by the text-start service. | `80:E9F4` |
| Shared low WRAM | $0AA1 | 14 | Destination of the initialization block move from $86:E017, before the mask helper runs. | `83:F5A8`, `83:F5AE` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `88:A837` | `EA 8E 84` | encoded | `84:8EEA` | `88:A836` | Advance the animation before reading its flags. |
| `88:A847` | `07 8F 84` | encoded | `84:8F07` | `88:A846` | Select the post-opening hologram animation. |
| `88:A868` | `4A F7 83` | encoded | `83:F74A` | `88:A867` | Open the small-pool dialogue with five argument bytes. |
| `83:F74B` | `D3 82 82` | encoded | `82:82D3` | `83:F74A` | Search for a record with a zero 16-bit header. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Sign-filtered small-pool scan. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Ordinary small-pool scan. |
| `80:F51E` | `1A F5 83` | encoded | `83:F51A` | `80:F51D` | Enter the window handler. |
| `83:F51F` | `B8 F5` | `83` | `83:F5B8` | `83:F51E` | Dispatch the active window in the same bank. |
| `83:F540` | `11 80 82` | encoded | `82:8011` | `83:F53F` | Palette service called outside stage 5. |
| `83:F5B5` | `7E F6` | `83` | `83:F67E` | `83:F5B4` | Build the initial mask. |
| `83:F5E6` | `EE E9 80` | encoded | `80:E9EE` | `83:F5E5` | Start the text task once both old extents match. |
| `83:F5EE` | `7E F6` | `83` | `83:F67E` | `83:F5ED` | Rebuild the mask on each opening update. |
| `80:EA16` | `3B 81` | `80` | `80:813B` | `80:EA15` | Register the text task through the local service. |
| `88:A821` | `29 A8` | `88` | `88:A829` | `88:A7FA` | Hologram state $00 initializes and waits for the animation flag. |
| `88:A823` | `6C A8` | `88` | `88:A86C` | `88:A7FA` | Hologram state $02 waits for a separate scene signal. |
| `80:F423` | `1D F5` | `80` | `80:F51D` | `80:D36F` | Small-pool actor $2A, word index $2A at $F3CF + 2 * $2A. The filtered scan uses the same table. |
| `83:F5BD` | `C5 F5` | `83` | `83:F5C5` | `83:F5BA` | Byte offset $00. Grow the window. |
| `83:F5BF` | `F1 F5` | `83` | `83:F5F1` | `83:F5BA` | Byte offset $02. Wait for text completion. |
| `83:F5C1` | `FB F5` | `83` | `83:F5FB` | `83:F5BA` | Byte offset $04. Close the window. |
| `83:F5C3` | `6A F6` | `83` | `83:F66A` | `83:F5BA` | Byte offset $06. Restore and retire the window. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 88:A7F8

Hologram secondary dispatch. The scene uses 8-bit accumulator and indexes, consistent with the one-byte animation selectors below.

```asm
; Source    M   X   Instruction       Interpretation
88:A7F8   8   8   LDX $02           ; Read the hologram state from its own direct page.
88:A7FA   8   8   JSR ($A821,X)     ; Use the state as a byte offset into bank $88. Offsets $00 and $02 select the two paths reviewed here.
```

### 88:A829

Begin the hologram sequence on the first visit.

```asm
; Source    M   X   Instruction       Interpretation
88:A829   8   8   LDX $03
88:A82B   8   8   BNE $88:A836      ; A nonzero substate bypasses initialization and advances the animation.
88:A82D   8   8   INC $03           ; Record that animation zero has been selected.
88:A82F   8   8   LDA #$00
88:A831   8   8   JSL $848F07       ; Start animation zero and return without attempting to open a window.
88:A835   8   8   RTS
```

### 88:A836

On animation flag bit 7, switch state before requesting the window. Absolute stores below use shared scratch bytes, distinct from hologram direct-page fields.

```asm
; Source    M   X   Instruction       Interpretation
88:A836   8   8   JSL $848EEA       ; Advance the animation before inspecting the current flags.
88:A83A   8   8   LDA $0F
88:A83C   8   8   BPL $88:A86B      ; When bit 7 of the animation flags is clear, return without requesting anything.
88:A83E   8   8   LDA #$02
88:A840   8   8   STA $02           ; Move to offset $02 before attempting to allocate the dialogue. The return path below does not roll this back.
88:A842   8   8   STZ $03           ; Reset the new substate to zero.
88:A844   8   8   LDA #$01
88:A846   8   8   JSL $848F07       ; Select animation one.
88:A84A   8   8   LDA #$80
88:A84C   8   8   STA $0000         ; Write horizontal center 128.
88:A84F   8   8   LDA #$50
88:A851   8   8   STA $0002         ; Write vertical center 80.
88:A854   8   8   LDA #$58
88:A856   8   8   STA $0004         ; Request a horizontal half extent of 88.
88:A859   8   8   LDA #$30
88:A85B   8   8   STA $0006         ; Request a vertical half extent of 48.
88:A85E   8   8   LDX $1F7A         ; Read the stage as a byte index.
88:A861   8   8   LDA $D4E3,X       ; With DBR $86 per the hologram receipt, the table gives $0D, $19, $0E, $0C and $0B at stages 2, 3, 4, 5 and 8.
88:A864   8   8   STA $0008         ; Pass the message ID as the last argument.
88:A867   8   8   JSL $83F74A       ; Ask for one small-pool window. The caller returns immediately on either outcome.
88:A86B   8   8   RTS               ; Shared return for an unfinished animation and a completed request.
```

### 88:A86C

Inspect the next hologram phase only as far as its first wait.

```asm
; Source    M   X   Instruction       Interpretation
88:A86C   8   8   LDX $03
88:A86E   8   8   BNE $88:A88C      ; An already initialized phase continues at $88:A88C.
88:A870   8   8   LDA $1F3C         ; Read a scene signal distinct from the allocator result.
88:A873   8   8   BEQ $88:A88B      ; While zero, return at $88:A88B without retrying allocation.
```

### 88:A88B

Return while the scene signal is zero.

```asm
; Source    M   X   Instruction       Interpretation
88:A88B   8   8   RTS               ; Resume the hologram dispatcher.
```

### 83:F74A

Request a slot from the shared allocator. X returns 16-bit and the accumulator returns 8-bit on both exits.

```asm
; Source    M   X   Instruction       Interpretation
83:F74A   8   8   JSL $8282D3       ; Search the small-pool records in ascending order.
83:F74E   8   8   BNE $83:F77E      ; Z clear means exhausted. Bypass every publication and parameter write.
```

### 82:82D3

Find the first empty two-byte header in 31 records of $20 bytes. REP selects 16-bit A and X for the scan.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at $1928.
82:82D8  16  16   LDA $0000,X       ; Read both occupancy and primary state as one word. A zero low byte alone is insufficient.
82:82DB  16  16   BEQ $82:833B      ; A zero word returns the slot address in X via $82:833B.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Move to the next $20-byte record.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Exclude $1D08. The last candidate is $1CE8.
82:82E6  16  16   BCC $82:82D8      ; Continue while X is below the exclusive end.
82:82E8  16  16   SEP #$20          ; Narrow only A, leaving X wide.
82:82EA   8  16   LDA #$01          ; A = 1 clears Z on exhaustion.
82:82EC   8  16   RTL
```

### 82:833B

Shared successful allocation exit reached with A and indexes wide.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set the M and Z flags explicitly. X stays 16-bit for indexed slot writes.
82:833D   8  16   RTL
```

### 83:F750

Publish the small-pool window with X still holding its 16-bit address.

```asm
; Source    M   X   Instruction       Interpretation
83:F750   8  16   INC $0000,X       ; Increment the zero low header byte to $01. The high byte remains zero.
83:F753   8  16   LDA #$2A
83:F755   8  16   STA $000A,X       ; Assign actor ID $2A in the small-pool record.
83:F758   8  16   STA $1F3B         ; Publish the same value to the scene.
83:F75B   8  16   LDA #$80
83:F75D   8  16   TSB $1F2C         ; Set bit 7 without clearing the other scene flags.
83:F760   8  16   LDA $0000
83:F763   8  16   STA $0004,X       ; Store center X in slot +$04.
83:F766   8  16   LDA $0002
83:F769   8  16   STA $0005,X       ; Store center Y in slot +$05.
83:F76C   8  16   LDA $0004
83:F76F   8  16   STA $0007,X       ; Store target half-width in slot +$07.
83:F772   8  16   LDA $0006
83:F775   8  16   STA $0008,X       ; Store target half-height in slot +$08.
83:F778   8  16   LDA $0008
83:F77B   8  16   STA $0006,X       ; Store message ID in slot +$06. This constructor never writes slot +$02.
```

### 83:F77E

Common exit for success and failure.

```asm
; Source    M   X   Instruction       Interpretation
83:F77E   8  16   SEP #$10          ; Restore 8-bit indexes before returning to the hologram.
83:F780   8   8   RTL
```

### 80:D293

Select the scheduler pass in the byte-index portion of the actor update loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the small-pool scheduling selector.
80:D296   8   8   BEQ $80:D29D      ; Zero selects the full pass at $80:D29D.
80:D298   8   8   JSR $D380         ; A nonzero selector runs the sign-filtered pass.
80:D29B   8   8   BRA $80:D2A0      ; Skip the other pass.
```

### 80:D29D

Call the ordinary small-pool pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; All occupied records qualify for dispatch in this pass.
```

### 80:D35B

Full scan. TCD makes the current record the direct page. SEP #$30 sets both byte widths before actor dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Load the base of the first small record.
80:D360  16   8   TCD               ; Set D from the current 16-bit record address.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip only when the low occupancy byte is zero.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of slot +$0E before actor execution.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the actor ID into a byte offset. $2A becomes $54.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; At $F3CF + $54 use the bank-$80 wrapper pointer.
80:D372   8   8   REP #$21          ; Clear carry and widen A before adding the stride to D.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Continue below $1D08, then restore both byte widths.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

The alternative scan dispatches only records with occupancy bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip a free low byte.
80:D38C   8   8   BPL $80:D39B      ; Positive occupancy including the newly constructed $01 goes to the side path without calling the actor.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear slot +$0E bit 7 on the negative-occupancy path.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same ID table for negative occupancy.
80:D399   8   8   BRA $80:D3A3      ; Advance to the next record.
```

### 80:D39B

Positive occupancy takes a separate conditional service before the common stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip the service when bit 7 of +$0E is clear.
80:D39F   8   8   JSL $8280B4       ; Call the shared helper instead of the actor wrapper.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Advance by $20 using the direct page as the record base.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Repeat until the common exclusive end.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F51D

Small-pool actor $2A wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:F51D   8   8   JSL $83F51A       ; Transfer to the window in bank $83. The dispatcher has selected byte operands.
80:F521   8   8   RTS
```

### 83:F51A

Select startup or steady-state processing.

```asm
; Source    M   X   Instruction       Interpretation
83:F51A   8   8   LDX $01
83:F51C   8   8   BEQ $83:F521      ; A zero primary state enters startup.
83:F51E   8   8   JMP $F5B8         ; Any nonzero value dispatches by the secondary state.
```

### 83:F521

Request the text-map clear when the resource queue is idle.

```asm
; Source    M   X   Instruction       Interpretation
83:F521   8   8   LDX $02
83:F523   8   8   BNE $83:F532      ; A nonzero secondary byte goes directly to initialization, bypassing the resource test.
83:F525   8   8   LDA $1F25
83:F528   8   8   BNE $83:F531      ; A busy queue returns with both states unchanged.
83:F52A   8   8   INC $02           ; Mark the request as issued.
83:F52C   8   8   LDA #$04
83:F52E   8   8   TSB $00A2         ; Set bit 2 in the request byte, preserving the other bits.
83:F531   8   8   RTL               ; End this scheduled update before initialization.
```

### 83:F532

Initialize the display and apply the stage-specific palette rule.

```asm
; Source    M   X   Instruction       Interpretation
83:F532   8   8   INC $01           ; Enter the active primary state.
83:F534   8   8   STZ $02           ; Select opening at byte offset zero.
83:F536   8   8   LDA $1F7A
83:F539   8   8   CMP #$05
83:F53B   8   8   BEQ $83:F543      ; Stage 5 skips transfer $12.
83:F53D   8   8   LDY #$12
83:F53F   8   8   JSL $828011       ; Request the palette transfer using Y = $12.
83:F543   8   8   LDA #$01
83:F545   8   8   STA $2105         ; Write the display mode byte.
83:F548   8   8   LDA #$04
83:F54A   8   8   TSB $00C0         ; Set bit 2 in the shared display byte.
83:F54D   8   8   LDA #$22
83:F54F   8   8   STA $2123         ; Write window selection and mirror it at $00C6.
83:F552   8   8   STA $00C6
83:F555   8   8   STZ $2124         ; Clear the remaining selection registers and mirrors.
83:F558   8   8   STZ $00C7
83:F55B   8   8   STZ $2125
83:F55E   8   8   STZ $00C8
83:F561   8   8   STZ $212A         ; Reset both window logic registers.
83:F564   8   8   STZ $212B
83:F567   8   8   LDA #$FF
83:F569   8   8   STA $2126         ; Seed opposite boundary defaults of $FF and zero.
83:F56C   8   8   STZ $2127
83:F56F   8   8   LDA #$03
83:F571   8   8   STA $212E         ; Install the layer mask and its $00CE mirror.
83:F574   8   8   STA $00CE
83:F577   8   8   LDA #$80
83:F579   8   8   STA $00C9         ; Write the first color-control shadow byte.
83:F57C   8   8   LDA $1F7B
83:F57F   8   8   CMP #$04
83:F581   8   8   BEQ $83:F587      ; The separate byte $1F7B selects the value at $00CA.
83:F583   8   8   LDA #$A0
83:F585   8   8   BRA $83:F589      ; Carry $A0 to the common write unless $1F7B was four.
```

### 83:F587

Alternate color-control choice.

```asm
; Source    M   X   Instruction       Interpretation
83:F587   8   8   LDA #$13          ; Use $13 when $1F7B equals four.
```

### 83:F589

Finish initialization, clear extents and build the first mask.

```asm
; Source    M   X   Instruction       Interpretation
83:F589   8   8   STA $00CA         ; Commit the selected control value.
83:F58C   8   8   LDA #$3F
83:F58E   8   8   STA $00CB         ; Write the three successive color shadow bytes as $3F, $5F and $9F.
83:F591   8   8   LDA #$5F
83:F593   8   8   STA $00CC
83:F596   8   8   LDA #$9F
83:F598   8   8   STA $00CD
83:F59B   8   8   STZ $1A           ; Start the live half-width at zero.
83:F59D   8   8   STZ $1B           ; Start the live half-height at zero.
83:F59F   8   8   INC $1F31         ; Increment the shared scene byte.
83:F5A2   8   8   PHB               ; Save the data bank because the block move changes it.
83:F5A3   8   8   REP #$30          ; Widen both A and the indexes for the transfer.
83:F5A5  16  16   LDX #$E017
83:F5A8  16  16   LDY #$0AA1
83:F5AB  16  16   LDA #$000D
83:F5AE  16  16   MVN $86,$00       ; Copy A + 1 = 14 bytes from $86:E017 to $00:0AA1. The encoded operand bytes are destination bank then source bank.
83:F5B1  16  16   SEP #$30          ; Restore 8-bit widths.
83:F5B3   8   8   PLB               ; Restore the saved bank.
83:F5B4   8   8   JSR $F67E         ; Build the initial mask with zero extents and return.
83:F5B7   8   8   RTL
```

### 83:F5B8

Dispatch active window phases through four program-bank words.

```asm
; Source    M   X   Instruction       Interpretation
83:F5B8   8   8   LDX $02           ; Read an even byte offset directly. The dispatch itself has no range check.
83:F5BA   8   8   JMP ($F5BD,X)     ; Jump via bank $83 entries for opening, waiting, closing or cleanup.
```

### 83:F5C5

Advance both axes independently. The change counter is evaluated after both comparisons.

```asm
; Source    M   X   Instruction       Interpretation
83:F5C5   8   8   STZ $0000         ; Reuse absolute scratch $0000 as the number of axes changed in this update.
83:F5C8   8   8   LDA $07
83:F5CA   8   8   CMP $1A
83:F5CC   8   8   BEQ $83:F5D3      ; Skip width growth only on equality with the target.
83:F5CE   8   8   INC $0000         ; Count the width change before incrementing the extent.
83:F5D1   8   8   INC $1A           ; Grow the horizontal half extent by one.
83:F5D3   8   8   LDA $08
83:F5D5   8   8   CMP $1B
83:F5D7   8   8   BEQ $83:F5DE      ; Skip height growth only on equality.
83:F5D9   8   8   INC $0000         ; Count the height change.
83:F5DC   8   8   INC $1B           ; Grow the vertical half extent by one.
83:F5DE   8   8   LDA $0000
83:F5E1   8   8   BNE $83:F5ED      ; One or two changes skip text startup even when both new extents are at target.
83:F5E3   8   8   LDA $06           ; Pass the constructor-supplied message ID in A.
83:F5E5   8   8   JSL $80E9EE       ; Start text only on a visit that changed neither axis.
83:F5E9   8   8   LDA #$02
83:F5EB   8   8   STA $02           ; Select the text wait using byte offset $02.
83:F5ED   8   8   JSR $F67E         ; Build the mask on every opening visit, including the one that starts text.
83:F5F0   8   8   RTL
```

### 80:E9EE

Initialize the text task, preserving caller status and direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:E9EE   8   8   PHX
80:E9EF   8   8   PHY
80:E9F0   8   8   PHP
80:E9F1   8   8   PHD
80:E9F2   8   8   SEP #$30          ; Select byte widths before writing the message ID.
80:E9F4   8   8   STA $1F32         ; Store the active message ID.
80:E9F7   8   8   STZ $1F35         ; Reset two text control bytes.
80:E9FA   8   8   STZ $1F37
80:E9FD   8   8   LDA #$01
80:E9FF   8   8   STA $1F33         ; Seed the next two text control bytes with one and two.
80:EA02   8   8   LDA #$02
80:EA04   8   8   STA $1F34
80:EA07   8   8   REP #$20
80:EA09  16   8   LDA #$0000
80:EA0C  16   8   TCD               ; Temporarily use direct page zero.
80:EA0D  16   8   LDX #$30
80:EA0F  16   8   STX $0060         ; Set the task byte to $30 with an 8-bit index.
80:EA12  16   8   LDA #$E6C7        ; Load the 16-bit entry value $E6C7.
80:EA15  16   8   JSR $813B         ; Hand the entry value to the local scheduler service.
80:EA18  16   8   PLD               ; Restore the actor direct page.
80:EA19  16   8   PLP               ; Recover the 8-bit caller status saved by PHP.
```

### 80:EA1A

Return on the reviewed byte-width calling path.

```asm
; Source    M   X   Instruction       Interpretation
80:EA1A   8   8   PLY               ; Restore the two indexes saved on entry.
80:EA1B   8   8   PLX
80:EA1C   8   8   RTL
```

### 83:F5F1

Wait on the text task after opening.

```asm
; Source    M   X   Instruction       Interpretation
83:F5F1   8   8   LDA $0060         ; Poll the task byte independently of the scene bit at $1F2C.
83:F5F4   8   8   BNE $83:F5FA      ; Nonzero keeps the window in the wait state.
83:F5F6   8   8   LDA #$04
83:F5F8   8   8   STA $02           ; Zero schedules closing at offset $04 for the next pass.
83:F5FA   8   8   RTL
```

## Sources

- `docs/parity/x1-capsule-hologram-source.json`
- `docs/parity/x1-capsule-dialogue-source.json`
- `docs/parity/x1-capsule-acquisition.md`
- `tools/parity/extract_x1_capsule_dialogue.py`
- `XSharp/Engine/Players/X1CapsuleDialogueWindowControl.cs`

## Open questions

- The allocator tests only the first word and the constructor does not clear +$02. A clean secondary state is an assumption about slot recycling outside these paths.
- The code does not retry a failed request in the reviewed transition. Other recovery paths and the reachability of pool exhaustion in play remain unmeasured.
- The filtered pass is identified statically. No trace establishes whether it runs during a particular capsule sequence. Other callers can invoke the full pass directly.
- The stage lookup uses DBR $86 from the existing hologram receipt. Runtime bank changes, text parsing, closing, mask rendering and the timing of the first visible glyph were not measured.
