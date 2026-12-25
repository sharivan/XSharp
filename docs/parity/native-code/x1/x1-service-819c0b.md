# X1 — Dash dust admission, both player call sites and the $31 effect

On the pinned X1 revision player actions $14 and $44 both call $81:9C0B before horizontal motion. The routine admits up to six successful dust allocations per counter reset. It requires a clear water bit, logic counter divisible by four, and neither (X,Y+34) nor (X,Y+16) returning raw material $11. The first match short-circuits the second probe. A full pool leaves the budget intact. The producer sets family $31, variant zero and integer position (X,Y+15) without replacing the slot fractions. The normal pool dispatcher reaches $82:F8FE through $80:F431 and $80:F540. Initialization zeros both velocities and stores vertical acceleration $10 with horizontal acceleration zero. Later updates test the previous flag byte before animation and upward motion. The separately gated post-movement family $0B request does not spend the dust budget.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$02 | 1 | Even byte offset in the action directory. Both $14 and $44 lead to the same dust routine. | `81:81D2`, `81:829C` |
| Player direct page $0BA8 | +$03 | 1 | Even offset in the action-specific word table. The standard dash resumes at $02 and the alternate movement path at $04. | `81:8904`, `81:890F`, `81:9051`, `81:90A9`, `81:90F2` |
| Player direct page $0BA8 | +$05 | 2 | Integer X in pixels, used in the unsigned alternate-action test and copied before motion. | `81:90EA`, `81:9C45` |
| Player direct page $0BA8 | +$08 | 2 | Integer Y in pixels before the 15-pixel spawn offset. | `81:9C3D` |
| Player direct page $0BA8 | +$0F | 1 | Bit 6 enables the independent family $0B request after movement on continuing paths. | `81:8992`, `81:911D` |
| Player direct page $0BA8 | +$11 | 1 | Flags copied into both new effect records. | `81:9C36`, `81:9C77` |
| Player direct page $0BA8 | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Action $44 stores -885. | `81:90A3` |
| Player direct page $0BA8 | +$29 | 1 | Signed horizontal sampling offset set to zero for the mud test. | `81:9C4D` |
| Player direct page $0BA8 | +$2A | 1 | Signed vertical sampling offset, 34 pixels then conditionally 16. The last tested offset remains in this field. | `81:9C51`, `81:9C5D` |
| Player direct page $0BA8 | +$70 | 1 | Only bit 0 suppresses dust for water. | `81:9C0B`, `81:9C0D` |
| Player direct page $0BA8 | +$75 | 1 | Unsigned count of successful dust requests, capped at six. Neither terrain rejection nor a full bank increments it. | `81:8911`, `81:90AF`, `81:9C11`, `81:9C13`, `81:9C29` |
| Low WRAM | $0B9C | 1 | Logic counter. Dust passes the phase check when bits 0 and 1 are both clear. | `81:9C17`, `81:9C1A` |
| Low WRAM | $1E4D | 2 | Integer camera X. Compare player X against this word plus 136 in action $44. | `81:909A`, `81:90E4` |
| Low WRAM | $1F17 | 1 | Zero selects the ordinary small-effect update. Nonzero uses the restricted path. | `80:D293` |
| Small effect record, D or X | +$00 | 1 | Activity byte. A new dust record has value 1. Restricted mode only dispatches handlers when bit 7 is set. | `81:9C2B`, `80:D363`, `80:D388`, `82:839A` |
| Small effect record, D or X | +$01 | 1 | Initialization state, zero at allocation and incremented on first dispatch. Release clears it together with activity. | `82:F8FE`, `82:F902`, `82:839A` |
| Small effect record, D or X | +$04 | 3 | Packed X from fraction through high integer byte. The producer writes only the two integer bytes at +$05. | `81:9C47`, `82:8211`, `82:821E` |
| Small effect record, D or X | +$07 | 3 | Packed Y with a 1/256 pixel fractional byte. Dust retains the slot fraction and writes the integer at +$08. | `81:9C42`, `82:8227`, `82:823A` |
| Small effect record, D or X | +$0A | 1 | Effect family used as a doubled 8-bit index. Family $31 dispatches through $F431 and $0B through $F3E5. | `81:9C30`, `81:9C74`, `80:D36B`, `80:D392` |
| Small effect record, D or X | +$0B | 1 | Dust sets variant zero. Nonzero selects the smaller acceleration in the $31 handler. | `81:9C33`, `82:F919`, `82:F928` |
| Small effect record, D or X | +$0F | 1 | A set sign bit at the start of a later pass releases the record before any motion on that pass. | `82:F92E`, `82:F930`, `82:839E` |
| Small effect record, D or X | +$11 | 1 | Copied player flags, then masked by $70 and combined with $04 on initialization. | `81:9C38`, `82:F906`, `82:F90C` |
| Small effect record, D or X | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units, initialized to zero. | `82:F912`, `82:81CB`, `82:820F` |
| Small effect record, D or X | +$1C | 2 | Signed upward velocity in 1/256 pixel units. Positive values decrease Y. | `82:F914`, `82:81BD`, `82:8225` |
| Small effect record, D or X | +$1E | 1 | Unsigned upward acceleration. The dash variant adds $10 per active update. | `82:F920`, `82:81B6`, `82:81B8` |
| Small effect record, D or X | +$1F | 1 | Horizontal acceleration, cleared by the word write at +$1E and read separately. | `82:F920`, `82:81C0`, `82:81C2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:82B5` | `04 89` | `81` | `81:8904` | `81:829E` | The $14 entry in the player action directory at $82A1. |
| `81:82E5` | `51 90` | `81` | `81:9051` | `81:829E` | The $44 entry leads to a second controller that also uses the dust helper. |
| `81:8909` | `0D 89` | `81` | `81:890D` | `81:8906` | Dash initialization word. |
| `81:890B` | `43 89` | `81` | `81:8943` | `81:8906` | Continued dash word. |
| `81:8944` | `0B 9C` | `81` | `81:9C0B` | `81:8943` | Dust request at the start of the active dash update. |
| `81:8988` | `3E 82 82` | encoded | `82:823E` | `81:8987` | Horizontal fixed-point movement. |
| `81:8999` | `66 9C` | `81` | `81:9C66` | `81:8998` | Secondary post-motion effect request. |
| `81:9058` | `93 90` | `81` | `81:9093` | `81:9053` | Offset two prepares the alternate leftward dash when its condition clears. |
| `81:905A` | `DE 90` | `81` | `81:90DE` | `81:9053` | Offset four tests the position threshold before attempting dust. |
| `81:9117` | `0B 9C` | `81` | `81:9C0B` | `81:9116` | Second caller of the six-emission helper. |
| `81:911A` | `3E 82 82` | encoded | `82:823E` | `81:9119` | Integrate horizontal velocity after the second caller's dust request. |
| `81:9124` | `66 9C` | `81` | `81:9C66` | `81:9123` | Independent optional family $0B request. |
| `81:9127` | `EA 8E 84` | encoded | `84:8EEA` | `81:9126` | Player sequence step. |
| `81:9C1F` | `4D 9C` | `81` | `81:9C4D` | `81:9C1E` | Raw mud comparison at up to two terrain samples. |
| `81:9C24` | `D3 82 82` | encoded | `82:82D3` | `81:9C23` | First free 32-byte record between $1928 and $1D08 exclusive. |
| `81:9C54` | `A0 90 84` | encoded | `84:90A0` | `81:9C53` | First actor-relative terrain lookup. |
| `81:9C60` | `A0 90 84` | encoded | `84:90A0` | `81:9C5F` | Conditional second terrain lookup. |
| `81:9C6A` | `D3 82 82` | encoded | `82:82D3` | `81:9C69` | Pool shared by both producers. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Restricted small-effect pool dispatch. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal walk over all 31 effect slots. |
| `80:F431` | `40 F5` | `80` | `80:F540` | `80:D36F` | Family $31 selects $F3CF + 2*$31. Both normal and restricted dispatchers use this word. |
| `80:F3E5` | `8E F4` | `80` | `80:F48E` | `80:D36F` | Family $0B selects the word at $F3CF + 2*$0B. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Common position handling for selected records. |
| `80:F48F` | `C7 F0 81` | encoded | `81:F0C7` | `80:F48E` | Secondary handler outside this dust review. |
| `80:F541` | `FE F8 82` | encoded | `82:F8FE` | `80:F540` | Verified entry for the $31 record on this revision. |
| `82:F92B` | `07 8F 84` | encoded | `84:8F07` | `82:F92A` | Start the selected sequence and return to the bank $80 veneer. |
| `82:F933` | `98 83 82` | encoded | `82:8398` | `82:F932` | Clear selected record words and return to the veneer. |
| `82:F937` | `EA 8E 84` | encoded | `84:8EEA` | `82:F936` | Advance the sequence before integrating motion. |
| `82:F93B` | `B2 81 82` | encoded | `82:81B2` | `82:F93A` | Accelerate upward and subtract horizontal acceleration. |
| `82:F93F` | `B4 80 82` | encoded | `82:80B4` | `82:F93E` | Post-motion position check. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:81C3

Player initialization selects the alternate action when $1F7F is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
81:81C3   8   8   LDA #$02
81:81C5   8   8   STA $01           ; Select the running player controller.
81:81C7   8   8   LDA #$22
81:81C9   8   8   STA $02           ; Default action is $22.
81:81CB   8   8   LDA $1F7F
81:81CE   8   8   BEQ $81:81D4      ; Leave the default when $1F7F is zero.
81:81D0   8   8   LDA #$44
81:81D2   8   8   STA $02           ; Otherwise install action $44.
```

### 81:829C

Player action dispatch with a byte index.

```asm
; Source    M   X   Instruction       Interpretation
81:829C   8   8   LDX $02           ; Load the even action as a byte offset.
81:829E   8   8   JMP ($82A1,X)     ; Fetch a program-bank word. The two relevant offsets are $14 and $44.
```

### 81:8904

Standard dash substates.

```asm
; Source    M   X   Instruction       Interpretation
81:8904   8   8   LDX $03           ; Select by the byte offset in +$03.
81:8906   8   8   JMP ($8909,X)     ; Offset zero initializes the dash. Offset two resumes at the dust request.
```

### 81:890D

Reset once on standard dash entry.

```asm
; Source    M   X   Instruction       Interpretation
81:890D   8   8   LDA #$02
81:890F   8   8   STA $03           ; Subsequent visits select the active substate.
81:8911   8   8   STZ $75           ; Reset the successful dust count before the initial active pass.
```

### 81:893D

Initial fall-through and repeated dust calls share the same code.

```asm
; Source    M   X   Instruction       Interpretation
81:893D  16   8   SEP #$20          ; Restore M8 following word stores. X remains short.
81:893F   8   8   LDA #$20
81:8941   8   8   STA $52           ; Initialize the separate movement timer.
81:8943   8   8   JSR $9C0B         ; Try dust before action, jump, support, cancellation and displacement tests.
81:8946   8   8   LDA $59
81:8948   8   8   BNE $81:8950      ; Continue with the action check independently of the allocation outcome.
```

### 81:8987

The movement step occurs later on the accepted dash path.

```asm
; Source    M   X   Instruction       Interpretation
81:8987   8   8   JSL $82823E       ; Apply signed horizontal velocity after the dust attempt.
81:898B   8   8   DEC $52           ; Decrement the movement timer independently of the emission count.
81:898D   8   8   BPL $81:8992      ; Zero or positive proceeds to the secondary effect test.
81:898F   8   8   JMP $9709         ; Expired dash bypasses the secondary request.
```

### 81:8992

A second kind of effect can be requested after movement.

```asm
; Source    M   X   Instruction       Interpretation
81:8992   8   8   BIT $0F
81:8994   8   8   BVC $81:899B      ; Skip the request when bit 6 of +$0F is clear.
81:8996   8   8   LDA #$01
81:8998   8   8   JSR $9C66         ; Submit selector 1 through the independent family $0B producer.
```

### 81:9051

Action $44 also dispatches by an even substate byte.

```asm
; Source    M   X   Instruction       Interpretation
81:9051   8   8   LDX $03           ; Read the substate from +$03.
81:9053   8   8   JMP ($9056,X)     ; Use the directory at $9056. No local bounds check precedes this jump.
```

### 81:9093

The second reset belongs to the $44 action.

```asm
; Source    M   X   Instruction       Interpretation
81:9093   8   8   LDA $0060
81:9096   8   8   BNE $81:90BE      ; Nonzero $0060 branches out before arming this dash.
81:9098   8   8   REP #$20          ; Use integer words for the camera copy and velocity.
81:909A  16   8   LDA $1E4D
81:909D  16   8   STA $1E5E         ; Copy $1E4D to $1E5E.
81:90A0  16   8   LDA #$FC8B
81:90A3  16   8   STA $1A           ; Set velocity to $FC8B, or -885 in 1/256 pixel units.
81:90A5  16   8   SEP #$20
81:90A7   8   8   LDA #$04
81:90A9   8   8   STA $03           ; Select substate four for subsequent dispatches.
81:90AB   8   8   LDA #$40
81:90AD   8   8   STA $8C           ; Write the control mask $40.
81:90AF   8   8   STZ $75           ; Reset the same dust count as standard dash entry.
```

### 81:90DE

Action $44 tests camera X plus 136 against the player.

```asm
; Source    M   X   Instruction       Interpretation
81:90DE   8   8   LDA #$40
81:90E0   8   8   STA $8C           ; Refresh the mask before the comparison.
81:90E2   8   8   REP #$21          ; Use word arithmetic with carry clear.
81:90E4  16   8   LDA $1E4D
81:90E7  16   8   ADC #$0088        ; Compute the 16-bit threshold $1E4D + $0088.
81:90EA  16   8   CMP $05           ; Compare that threshold with integer player X, unsigned.
81:90EC  16   8   SEP #$20
81:90EE   8   8   BCC $81:9116      ; Carry clear means player X is strictly greater. Only that path reaches dust.
81:90F0   8   8   LDA #$06
81:90F2   8   8   STA $03           ; At or below the threshold advance to substate six.
81:90F4   8   8   STZ $8C           ; Clear the mask on transition.
81:90F6   8   8   STZ $37           ; Clear the high command byte before the remaining transition setup.
```

### 81:9116

Both effect calls also occur on this alternate movement path.

```asm
; Source    M   X   Instruction       Interpretation
81:9116   8   8   JSR $9C0B         ; Request dust at the old position.
81:9119   8   8   JSL $82823E       ; Then integrate horizontal velocity.
81:911D   8   8   BIT $0F
81:911F   8   8   BVC $81:9126      ; Bit 6 of +$0F gates a separate post-motion request.
81:9121   8   8   LDA #$01
81:9123   8   8   JSR $9C66         ; Supply selector 1 just like the regular dash path.
81:9126   8   8   JSL $848EEA       ; Advance the player sequence after the effect calls.
81:912A   8   8   RTS
```

### 81:9C0B

Shared dust eligibility and pool request.

```asm
; Source    M   X   Instruction       Interpretation
81:9C0B   8   8   LDA $70
81:9C0D   8   8   BIT #$01
81:9C0F   8   8   BNE $81:9C4A      ; Underwater bit 0 prevents terrain sampling and allocation.
81:9C11   8   8   LDA $75
81:9C13   8   8   CMP #$06
81:9C15   8   8   BCS $81:9C4A      ; Unsigned count of six or more rejects the request.
81:9C17   8   8   LDA $0B9C
81:9C1A   8   8   BIT #$03
81:9C1C   8   8   BNE $81:9C4A      ; Both low bits of the global logic tick must be clear.
81:9C1E   8   8   JSR $9C4D         ; Check two offsets below the current integer origin.
81:9C21   8   8   BEQ $81:9C4A      ; The probe returns Z set for mud at either point.
81:9C23   8   8   JSL $8282D3       ; Scan the small-effect pool. The allocator leaves M8 and X16, with Z set on success.
```

### 81:9C27

Commit the effect and spend one successful emission.

```asm
; Source    M   X   Instruction       Interpretation
81:9C27   8  16   BNE $81:9C4A      ; Z clear returns before incrementing the count when the pool is full.
81:9C29   8  16   INC $75           ; Increment only on a successful allocation.
81:9C2B   8  16   INC $0000,X       ; Claim the slot by incrementing its first byte.
81:9C2E   8  16   LDA #$31
81:9C30   8  16   STA $000A,X       ; Assign family $31.
81:9C33   8  16   STZ $000B,X       ; Set variant zero.
81:9C36   8  16   LDA $11
81:9C38   8  16   STA $0011,X       ; Copy player +$11 into the slot before the effect masks it.
81:9C3B   8  16   REP #$21          ; Select word arithmetic and clear carry for the Y offset.
81:9C3D  16  16   LDA $08
81:9C3F  16  16   ADC #$000F
81:9C42  16  16   STA $0008,X       ; Write integer Y plus 15. Slot +$07 retains its own fraction.
81:9C45  16  16   LDA $05
81:9C47  16  16   STA $0005,X       ; Copy integer X only. Slot +$04 is unchanged.
```

### 81:9C4A

Normalize the return widths on success and all early exits.

```asm
; Source    M   X   Instruction       Interpretation
81:9C4A  16  16   SEP #$30          ; Success arrives with word registers. Early returns use M8 with X8 or X16. SEP forces M8 and X8 for all paths.
81:9C4C   8   8   RTS
```

### 81:9C4D

Short-circuit mud testing preserves the final comparison flags.

```asm
; Source    M   X   Instruction       Interpretation
81:9C4D   8   8   STZ $29           ; Set the horizontal probe offset to zero.
81:9C4F   8   8   LDA #$22
81:9C51   8   8   STA $2A           ; First vertical offset is $22 or 34 pixels.
81:9C53   8   8   JSL $8490A0       ; Read the terrain byte with the player as direct page.
81:9C57   8   8   CMP #$11          ; Compare the raw byte against $11 without masking it.
81:9C59   8   8   BEQ $81:9C65      ; A match returns immediately with Z set and +$2A still equal to 34.
81:9C5B   8   8   LDA #$10
81:9C5D   8   8   STA $2A           ; Otherwise use offset 16 at the same X.
81:9C5F   8   8   JSL $8490A0       ; Sample again. This path leaves +$2A equal to 16.
81:9C63   8   8   CMP #$11          ; The second comparison supplies Z directly to the caller.
81:9C65   8   8   RTS               ; RTS preserves the comparison result.
```

### 81:9C66

Secondary request stores its selector before allocation.

```asm
; Source    M   X   Instruction       Interpretation
81:9C66   8   8   STA $0000         ; Save the supplied selector byte in low WRAM scratch.
81:9C69   8   8   JSL $8282D3       ; Try the same slot pool as dust. X becomes 16-bit.
```

### 81:9C6D

Secondary request is independent of the water, mud and budget tests.

```asm
; Source    M   X   Instruction       Interpretation
81:9C6D   8  16   BNE $81:9C82      ; No free record means no writes to an effect.
81:9C6F   8  16   INC $0000,X       ; Claim the slot.
81:9C72   8  16   LDA #$0B
81:9C74   8  16   STA $000A,X       ; This producer writes family $0B, distinct from $31.
81:9C77   8  16   LDA $11
81:9C79   8  16   STA $0011,X       ; Copy the player's +$11 byte.
81:9C7C   8  16   LDA $0000
81:9C7F   8  16   STA $000B,X       ; Write the saved selector. No position or dust-count write occurs here.
81:9C82   8  16   SEP #$10          ; Return to 8-bit indexes.
81:9C84   8   8   RTS
```

### 80:D293

Dispatcher selection after the player and terrain passes.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; Zero selects the normal pool walk.
80:D298   8   8   JSR $D380         ; Nonzero selects a restricted walk that examines the activity sign bit.
80:D29B   8   8   BRA $80:D2A0      ; Join the frame path after the normal-walk call.
```

### 80:D29D

Normal small-effect pool call.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Process active records, including a newly claimed dust slot if still active.
```

### 80:D35B

Normal walk uses the record as direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; First record address is $1928.
80:D360  16   8   TCD               ; Install this slot as D for the handler.
80:D361  16   8   SEP #$30          ; Force byte accumulator and indexes before accessing the record.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip records with activity byte zero.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of slot +$0E before dispatch.
80:D36B   8   8   LDA $0A           ; Read family from +$0A.
80:D36D   8   8   ASL A             ; Double the family as a byte. The $31 index yields offset $62.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Call a bank $80 veneer through $F3CF + X.
80:D372   8   8   REP #$21          ; Use a word accumulator with carry clear for the next record.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance by $20 bytes from D.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop at the exclusive end $1D08.
80:D37D  16   8   SEP #$30          ; Restore byte widths on exit.
80:D37F   8   8   RTS
```

### 80:D380

Restricted walk dispatches only active records with bit 7 set.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928        ; Use the same starting record.
80:D385  16   8   TCD               ; Install each record as D.
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; An empty slot is skipped.
80:D38C   8   8   BPL $80:D39B      ; A newly claimed byte of one takes the nonnegative branch, bypassing the family handler.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear bit 7 of +$0E before the handler call.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Only negative activity bytes reach the same family table here.
80:D399   8   8   BRA $80:D3A3      ; Resume traversal.
```

### 80:D39B

Restricted-walk fallback and slot stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip the common positioning helper when +$0E bit 7 is clear.
80:D39F   8   8   JSL $8280B4       ; This path bypasses the effect logic.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Step by $20 bytes.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Repeat before $1D08.
80:D3AE  16   8   SEP #$30          ; Return with byte registers.
80:D3B0   8   8   RTS
```

### 80:F48E

Family $0B dispatch veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F48E   8   8   JSL $81F0C7       ; The secondary request has a different long target.
80:F492   8   8   RTS
```

### 80:F540

Family $31 dispatch veneer.

```asm
; Source    M   X   Instruction       Interpretation
80:F540   8   8   JSL $82F8FE       ; Long-call the dust handler in bank $82 with the slot still in D.
80:F544   8   8   RTS               ; Return to the pool walk after the far handler returns.
```

### 82:F8FE

Birth pass initializes speeds and starts the sequence without integrating.

```asm
; Source    M   X   Instruction       Interpretation
82:F8FE   8   8   LDA $01
82:F900   8   8   BNE $82:F92E      ; A nonzero +$01 selects subsequent updates.
82:F902   8   8   INC $01           ; Set the initialization byte for later calls.
82:F904   8   8   STZ $18           ; Clear +$18. The next byte $82:F905 is this instruction's operand.
82:F906   8   8   LDA $11
82:F908   8   8   AND #$70
82:F90A   8   8   ORA #$04
82:F90C   8   8   STA $11           ; Preserve bits 4 through 6 from the copied flags and force bit 2.
82:F90E   8   8   STZ $12           ; Clear +$12.
82:F910   8   8   REP #$20          ; Select a word accumulator, keeping byte indexes.
82:F912  16   8   STZ $1A           ; Zero horizontal velocity.
82:F914  16   8   STZ $1C           ; Zero upward velocity.
82:F916  16   8   LDA #$0010
82:F919  16   8   LDX $0B           ; Read the variant as an 8-bit index even though A is 16-bit.
82:F91B  16   8   BEQ $82:F920      ; Variant zero keeps $0010. Other variants use $0008.
82:F91D  16   8   LDA #$0008
82:F920  16   8   STA $1E           ; Set upward acceleration and zero the adjacent horizontal acceleration byte.
82:F922  16   8   SEP #$20
82:F924   8   8   LDA #$17
82:F926   8   8   STA $16           ; Set the sequence family field to $17.
82:F928   8   8   LDA $0B           ; Use the variant as the starting sequence selector.
82:F92A   8   8   JML $848F07       ; Tail transfer to initialization. No call to $82:81B2 on this pass.
```

### 82:F92E

Later passes check the prior flag before movement.

```asm
; Source    M   X   Instruction       Interpretation
82:F92E   8   8   LDA $0F
82:F930   8   8   BPL $82:F936      ; Continue only while +$0F bit 7 is clear.
82:F932   8   8   JML $828398       ; Release before either sequence advancement or motion.
```

### 82:F936

Sequence and motion order for surviving slots.

```asm
; Source    M   X   Instruction       Interpretation
82:F936   8   8   JSL $848EEA       ; Advance the existing sequence after the flag test.
82:F93A   8   8   JSL $8281B2       ; Apply acceleration before updating the position.
82:F93E   8   8   JML $8280B4       ; Tail transfer to the common position handler.
```

### 82:81B2

Advance both signed velocity words using separate unsigned bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:81B2   8   8   PHP
82:81B3   8   8   REP #$20          ; Use 16-bit accumulator arithmetic.
82:81B5  16   8   CLC
82:81B6  16   8   LDA $1E
82:81B8  16   8   AND #$00FF        ; Mask to the vertical acceleration byte.
82:81BB  16   8   ADC $1C
82:81BD  16   8   STA $1C           ; New upward velocity equals old upward velocity plus +$1E. This is +16 per update for dust.
82:81BF  16   8   SEC
82:81C0  16   8   LDA $1F
82:81C2  16   8   AND #$00FF        ; Isolate horizontal acceleration at +$1F.
82:81C5  16   8   SBC $1A
82:81C7  16   8   EOR #$FFFF
82:81CA  16   8   INC A
82:81CB  16   8   STA $1A           ; Negation after subtraction gives old horizontal velocity minus acceleration, zero for this variant.
82:81CD  16   8   BRA $82:820B      ; Branch to the common position integrator with status saved on the stack.
```

### 82:820B

Apply velocity to packed 24-bit coordinates with one fractional byte.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21          ; Clear carry before the low X addition.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Update X fraction and the low integer byte together.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Use a zero or $FF extension according to the sign of horizontal velocity.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06
82:821E   8   8   STA $06           ; Propagate carry into the high integer X byte.
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C
82:8227  16   8   STA $07           ; Subtract upward velocity from packed Y. Positive velocity moves upward.
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Start the sign extension at zero without changing carry.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Negative velocity requires $FF in the extension byte.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000
82:823A   8   8   STA $09           ; Propagate the borrow and sign through the high Y byte.
82:823C   8   8   PLP               ; Restore the saved caller status before RTL.
```

### 82:823D

Return on the dust update path.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The $82:81B2 caller saved byte register widths.
```

### 82:8398

Release selected slot words, leaving positions intact.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20          ; Use word stores only for the following three clears.
82:839A  16   8   STZ $00           ; Clear activity and initialization together, making the record available again.
82:839C  16   8   STZ $02           ; Clear the next state word.
82:839E  16   8   STZ $0E           ; Clear +$0E and +$0F. Fractions, velocities and acceleration are untouched.
82:83A0  16   8   SEP #$20          ; Return with byte accumulator.
82:83A2   8   8   RTL
```

## Sources

- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Effects/X1DashDust.cs`
- `XSharp.Tests/X1DashPresentationEffectsTests.cs`
- `docs/parity/iceless/landing-fix/README.md`
- `docs/parity/native-code/x1/x1-dash-command.md`
- `docs/parity/native-code/x1/x1-water-surface.md`

## Open questions

- Static review only. Existing XSharp tests cover mud cell boundaries, a full bank and retained fractions. This pass did not run them or measure live call order, special action $44, the sixth-success boundary or simultaneous $31 and $0B requests with one slot left.
- Player.cs models strict X1 dust with original slots and a phase-adjusted logic clock. Its comment at the ongoing dash emission cites $81:894D, while this image calls $81:9C0B at $81:8943. X1DashDust.cs mentions $82:F905, which here is the operand of the instruction at $82:F904. The entry resolves to $82:F8FE. These address differences alone do not establish a gameplay discrepancy.
- The meaning of $1F7F and $0060 in specific scenes and the consumer of family $0B are outside this review. The handling of later animation flags and exact visible lifetime require separate verification.
