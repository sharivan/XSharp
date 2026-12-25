# X1 — Victory exit request, centering and departure timing

On X1 USA v1.0 a positive signed $1F23, nonzero player health byte and an action other than $1A request the exit without dispatching it on that call. The next eligible dispatch uses $81:8BA7. An airborne start has its own landing loop. Grounded initialization selects a speed of 376 subpixels toward the screen center. The walk tests integer screen X before moving and accepts 127 through 129. Centering loads a 32- or 360-count word. The next call advances from substate 6 to 8 without decrementing it. The optional path requires nonzero $1F26 and a nonzero stage, plus either stage ID at least 9 or zero $1FA0. It is tested independently at timer setup, at substate 6 and at expiry. The final marker installs an upward velocity of 2726 subpixels. Movement begins on the next dispatch, then both viewport axes are checked. Widths follow the player wrapper and the local REP and SEP instructions. The airborne call enters $81:992A with A16, unlike the ordinary jump call.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page $0BA8 | +$02 | 1 | Even action-table offset. A positive request selects $1A. Crossing the extended viewport selects $18. | `81:825F`, `81:96E0`, `81:829C`, `81:96C6` |
| Player direct page $0BA8 | +$03 | 1 | Independent even selector into the eight-word table at $81:8BAC. A request resets it to zero. Landing from substate 2 also restarts it. | `81:96E2`, `81:8BA7`, `81:8BE1`, `81:8BF3`, `81:8C2B`, `81:8C50`, `81:8C8D`, `81:8CC8`, `81:8CD7`, `81:8CF7`, `81:96C8` |
| Player direct page $0BA8 | +$05 | 2 | Integer X in pixels. The controller computes the signed difference from camera X and 128 before moving. The fractional byte at +$04 does not enter the gate. | `81:8BF9`, `81:8C37`, `82:8071`, `81:9AB5` |
| Player direct page $0BA8 | +$08 | 2 | Integer Y in pixels. The bounds test uses this word after velocity integration. | `82:8080`, `81:9ABA` |
| Player direct page $0BA8 | +$0F | 1 | Animation flags. Bit 7 advances the phase. In substate $0A bit 0 is tested only while bit 7 is clear. | `81:8CD1`, `81:8CD3`, `81:8CE0`, `81:8CF1`, `81:8CF3` |
| Player direct page $0BA8 | +$1A | 2 | Signed 8.8 horizontal velocity. The walk writes +376 or -376 subpixels per update. The final rise explicitly clears the word. | `81:9942`, `81:8C12`, `81:8D03` |
| Player direct page $0BA8 | +$1C | 2 | Signed 8.8 native vertical velocity. Initial air setup writes zero. Departure writes +2726, which the common integrator subtracts from screen Y. | `81:9947`, `81:8D08` |
| Player direct page $0BA8 | +$1E | 1 | Unsigned vertical acceleration in subpixels per update squared. The bank $86 motion row for action $1A sets this to 64. | `81:994B`, `81:994E` |
| Player direct page $0BA8 | +$27 | 1 | Player health byte. Entry requires a nonzero byte without masking, so even $80 satisfies this specific test. | `81:8265`, `81:8267` |
| Player direct page $0BA8 | +$2B | 1 | Retained contact flags. Floor bit 2 selects grounded setup or ends the airborne waiting state. | `81:8BD9`, `81:8BDB`, `81:8C25`, `81:8C27` |
| Player direct page $0BA8 | +$2F | 1 | Cleared on landing in substate 2 together with +$03. Other consumers are outside this path. | `81:8C2D` |
| Player direct page $0BA8 | +$30 | 1 | Incremented each time initialization executes. Its wider interpretation is not established by this slice. | `81:8BD2` |
| Player direct page $0BA8 | +$31 | 2 | Word set to $A597 on grounded initialization before the pose helper. Its consumer is not traced here. | `81:8C17` |
| Player direct page $0BA8 | +$5B | 1 | Charge release level reset on substate 0 entry. | `81:8BD7` |
| Player direct page $0BA8 | +$64 | 1 | Progress byte written with 6 on centering and incremented on the departure marker. | `81:8C52`, `81:8CF9` |
| Player direct page $0BA8 | +$69 | 1 | Facing byte. Bit 6 is V for a 16-bit BIT starting at +$68. Grounded setup writes $40 left of center and zero otherwise. | `81:8C06`, `81:8C0B`, `81:993A` |
| Player direct page $0BA8 | +$8B | 2 | Little-endian delay word at $0C33. The only seeds here are $0020 and $0168. Substate 6 leaves the seed intact. Substate 8 decrements the entire word before checking zero. | `81:8C6D`, `81:8C6F`, `81:8C75`, `81:8C79`, `81:8CAC`, `81:8CB0` |
| Low WRAM | $1E4D | 2 | Current camera integer X used at direction selection, every centering check and departure bounds. | `81:8BFC`, `81:8C3A`, `82:8073` |
| Low WRAM | $1E50 | 2 | Current camera integer Y used to bias the vertical boundary check. | `82:8082` |
| Low WRAM | $1E70 | 8 | Four consecutive words initialized to -32, 288, -32 and 288. Their readers are not resolved by this code. | `81:8BC1`, `81:8BCA`, `81:8BC4`, `81:8BCD` |
| Low WRAM | $1F23 | 1 | Only positive signed byte values initiate the request. The final bounds failure stores $FF, which fails the entry sign check. | `81:8258`, `81:825D`, `81:8D23` |
| Low WRAM | $1F26 | 1 | Long-address read from bank 00. Nonzero is necessary for each of the three optional decisions. Each check reloads it. | `81:8C54`, `81:8C8F`, `81:8CB2` |
| Low WRAM | $1F7A | 1 | Stage ID. Zero gives the short path. Values 1 through 8 also require $1FA0 clear for the optional path. Values at least 9 skip that additional test. | `81:8C5A`, `81:8C66`, `81:8C95`, `81:8CB8` |
| Low WRAM | $1FA0 | 1 | Additional suppression byte relevant only to nonzero stage IDs below 9. Its producer is not identified here. | `81:8C61`, `81:8C9E`, `81:8CC1` |
| Motion rows in DBR $86 | $B9B1 + 3 * action | 6 | Action offsets advance by two, so rows advance by six bytes. Action $1A chooses $B9FF. Two velocity words and one acceleration byte are consumed. This path does not load the last byte. | `81:9934`, `81:9937`, `81:9944`, `81:994B` |
| Auxiliary slot in X | +$00 | 2 | A free record has both leading bytes zero. Success activates the record by incrementing only the first byte after returning to A8. | `82:82D8`, `82:82DB`, `81:9A95` |
| Auxiliary slot in X | +$0A | 2 | Two adjacent selector bytes set independently to $10 and $2D. | `81:9A9A`, `81:9A9F` |
| Auxiliary slot in X | +$05 | 2 | Integer X copied from the player after the allocation succeeds. | `81:9AB7` |
| Auxiliary slot in X | +$08 | 2 | Integer Y copied from the player after the allocation succeeds. | `81:9ABC` |
| WRAM bank $7F | $839B | 1 | The successful optional object request writes $30. Allocation failure bypasses the write. | `81:9AA9` |
| WRAM bank $7F | $829B | 1 | The same successful request writes $08 here. | `81:9AAF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `81:826A` | `DC 96` | `81` | `81:96DC` | `81:8269` | Positive gate, nonzero health and action different from $1A lead to this request. |
| `81:82B9` | `43 8B` | `81` | `81:8B43` | `81:829E` | Word at $82A1 + $18 for the action selected when the player leaves the viewport. |
| `81:82BB` | `A7 8B` | `81` | `81:8BA7` | `81:829E` | Bank $81 action word at $82A1 + $1A. The selector is already a byte offset. |
| `81:8BAC` | `BC 8B` | `81` | `81:8BBC` | `81:8BA9` | Substate 0. Initialize and check floor contact. |
| `81:8BAE` | `25 8C` | `81` | `81:8C25` | `81:8BA9` | Substate 2. Wait for a landing or move in air. |
| `81:8BB0` | `35 8C` | `81` | `81:8C35` | `81:8BA9` | Substate 4. Test screen center before moving. |
| `81:8BB2` | `8B 8C` | `81` | `81:8C8B` | `81:8BA9` | Substate 6. Advance to the delay and test the optional command gate. |
| `81:8BB4` | `AA 8C` | `81` | `81:8CAA` | `81:8BA9` | Substate 8. Decrement the word counter before testing the next branch. |
| `81:8BB6` | `D1 8C` | `81` | `81:8CD1` | `81:8BA9` | Substate 10. Poll the optional animation marker. |
| `81:8BB8` | `F1 8C` | `81` | `81:8CF1` | `81:8BA9` | Substate 12. Poll the departure marker. |
| `81:8BBA` | `17 8D` | `81` | `81:8D17` | `81:8BA9` | Substate 14. Run the final movement state. |
| `81:8BD5` | `85 9E` | `81` | `81:9E85` | `81:8BD4` | Prepare player state before the first floor test. |
| `81:8BE6` | `2A 99` | `81` | `81:992A` | `81:8BE5` | Airborne setup entered with A16 and X8. |
| `81:8BED` | `07 8F 84` | encoded | `84:8F07` | `81:8BEC` | Initialize the airborne animation on entry without floor support. |
| `81:8C1C` | `88 95` | `81` | `81:9588` | `81:8C1B` | Common pose helper reached only on the grounded branch here. |
| `81:8C21` | `07 8F 84` | encoded | `84:8F07` | `81:8C20` | Initialize the centering animation on entry with support. |
| `81:8C31` | `74 81 82` | encoded | `82:8174` | `81:8C30` | Shared acceleration and position helper for the airborne path. |
| `81:8C7E` | `07 8F 84` | encoded | `84:8F07` | `81:8C7D` | Common animation selector for both delay lengths. |
| `81:8C83` | `3E 82 82` | encoded | `82:823E` | `81:8C82` | Horizontal integration during centering. |
| `81:8C87` | `EA 8E 84` | encoded | `84:8EEA` | `81:8C86` | Advance animation after the horizontal update. |
| `81:8CA6` | `A2 87 80` | encoded | `80:87A2` | `81:8CA5` | Optional CPU-side request at the transition from substate 6 to 8. |
| `81:8CCD` | `07 8F 84` | encoded | `84:8F07` | `81:8CCC` | Optional marker-driven phase when the gate still holds at expiry. |
| `81:8CDC` | `07 8F 84` | encoded | `84:8F07` | `81:8CDB` | Shared animation selection after the optional phase or its bypass. |
| `81:8CEA` | `89 9A` | `81` | `81:9A89` | `81:8CE9` | Auxiliary object request conditioned by the old animation flags. |
| `81:8CED` | `EA 8E 84` | encoded | `84:8EEA` | `81:8CEC` | Advance the optional phase animation. |
| `81:8D0F` | `07 8F 84` | encoded | `84:8F07` | `81:8D0E` | Select the upward departure animation. |
| `81:8D13` | `EA 8E 84` | encoded | `84:8EEA` | `81:8D12` | Advance even on the call that selects the new animation. |
| `81:8D18` | `0A 82 82` | encoded | `82:820A` | `81:8D17` | Velocity integration precedes the boundary test. |
| `81:8D1C` | `6E 80 82` | encoded | `82:806E` | `81:8D1B` | Return the bounds result in carry. |
| `81:8D27` | `C2 96` | `81` | `81:96C2` | `81:8D26` | Request the final action and return without another displacement. |
| `81:9A8C` | `7B 8A 80` | encoded | `80:8A7B` | `81:9A8B` | Resource request before the slot search. |
| `81:9A90` | `D3 82 82` | encoded | `82:82D3` | `81:9A8F` | Shared ascending slot allocator for the optional effect. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 81:8258

Decide whether to bypass ordinary controller preparation for this call.

```asm
; Source    M   X   Instruction       Interpretation
81:8258   8   8   LDA $1F23
81:825B   8   8   BEQ $81:826C      ; Zero keeps ordinary action processing.
81:825D   8   8   BMI $81:826C      ; A negative byte also bypasses the request. Only $01 through $7F qualify.
81:825F   8   8   LDA $02
81:8261   8   8   CMP #$1A
81:8263   8   8   BEQ $81:826C      ; An existing action $1A must retain its current substate.
81:8265   8   8   LDA $27
81:8267   8   8   BEQ $81:826C      ; Test the full health byte for zero. This gate does not mask off bit 7.
81:8269   8   8   JMP $96DC         ; Tail jump. The RTS in the request helper cannot resume at $81:826C.
```

### 81:96DC

Publish the new action and reset its inner selector without executing the controller.

```asm
; Source    M   X   Instruction       Interpretation
81:96DC   8   8   SEP #$30          ; Force both register widths to eight bits.
81:96DE   8   8   LDA #$1A
81:96E0   8   8   STA $02           ; Set player +$02 to action $1A.
81:96E2   8   8   STZ $03           ; Clear the substate byte independently.
81:96E4   8   8   RTS               ; Return immediately with the request pending.
```

### 81:828D

On the ordinary path, run the five preliminary services before reading the action.

```asm
; Source    M   X   Instruction       Interpretation
81:828D   8   8   JSR $A058         ; The preceding gate bypasses this entire group on the update that requests the exit.
81:8290   8   8   JSR $97C8         ; Charge processing precedes the action dispatch.
81:8293   8   8   JSR $9712         ; Check directional dash input.
81:8296   8   8   JSR $9789         ; Then check dash button input.
81:8299   8   8   JSR $9A66         ; The final pre-dispatch helper can still affect action selection.
81:829C   8   8   LDX $02           ; Read the current byte offset only after these calls.
81:829E   8   8   JMP ($82A1,X)     ; The word at $82A1 plus $1A points to the departure controller in program bank $81.
```

### 81:8BA7

Dispatch the pending action through a separate eight-word substate table.

```asm
; Source    M   X   Instruction       Interpretation
81:8BA7   8   8   LDX $03           ; Read +$03 directly. The observed selectors are even byte offsets $00 through $0E.
81:8BA9   8   8   JMP ($8BAC,X)     ; Read a word from the program bank. There is no local mask or bounds check.
```

### 81:8BBC

Substate 0 initializes shared words and checks existing floor contact.

```asm
; Source    M   X   Instruction       Interpretation
81:8BBC   8   8   REP #$20
81:8BBE  16   8   LDA #$FFE0
81:8BC1  16   8   STA $1E70         ; Write -32 to the first and third boundary words.
81:8BC4  16   8   STA $1E74
81:8BC7  16   8   LDA #$0120
81:8BCA  16   8   STA $1E72         ; Write +288 to the second and fourth words.
81:8BCD  16   8   STA $1E76
81:8BD0  16   8   SEP #$20
81:8BD2   8   8   INC $30           ; Increment +$30 each time substate 0 runs, including after an airborne landing.
81:8BD4   8   8   JSR $9E85         ; Restore the selected player palette through the shared helper.
81:8BD7   8   8   STZ $5B           ; Clear the charge release level. The other charge-state fields are separate.
81:8BD9   8   8   LDA $2B
81:8BDB   8   8   BIT #$04
81:8BDD   8   8   BNE $81:8BF1      ; The retained floor bit takes the grounded branch immediately.
81:8BDF   8   8   LDA #$02
81:8BE1   8   8   STA $03           ; Otherwise select airborne substate 2 for the next dispatch.
81:8BE3   8   8   REP #$20
81:8BE5  16   8   JSR $992A         ; The motion setup receives A16 and X8 but returns with A8.
```

### 81:8BE8

The motion setup has already restored A8 before this local SEP.

```asm
; Source    M   X   Instruction       Interpretation
81:8BE8   8   8   SEP #$20          ; Reassert A8 before the selector operand.
81:8BEA   8   8   LDA #$28
81:8BEC   8   8   JSL $848F07       ; Select animation $28 and return without a movement call.
81:8BF0   8   8   RTS
```

### 81:8BF1

On the floor, choose a fixed horizontal speed toward screen X = 128.

```asm
; Source    M   X   Instruction       Interpretation
81:8BF1   8   8   LDA #$04
81:8BF3   8   8   STA $03           ; Select centering substate 4.
81:8BF5   8   8   REP #$20
81:8BF7  16   8   LDX #$00          ; X remains eight bits under REP #$20. Default the direction byte to zero.
81:8BF9  16   8   LDA $05
81:8BFB  16   8   SEC
81:8BFC  16   8   SBC $1E4D         ; Subtract camera integer X from player integer X.
81:8BFF  16   8   CMP #$0080
81:8C02  16   8   BPL $81:8C06      ; For in-view coordinates, a position at or right of 128 keeps the zero direction.
81:8C04  16   8   LDX #$40          ; Left of 128 use bit 6.
81:8C06  16   8   STX $69           ; Store only one byte.
81:8C08  16   8   LDA #$0178
81:8C0B  16   8   BIT $68           ; BIT reads the word at +$68. V observes bit 6 of +$69.
81:8C0D  16   8   BVS $81:8C12      ; Bit 6 selects +$0178. Otherwise use -$0178.
81:8C0F  16   8   LDA #$FE88
81:8C12  16   8   STA $1A           ; Commit a signed 8.8 velocity of magnitude 376 subpixels per update.
81:8C14  16   8   LDA #$A597
81:8C17  16   8   STA $31           ; Store $A597 before the setup service. The word consumer is outside this branch.
81:8C19  16   8   SEP #$20
81:8C1B   8   8   JSR $9588         ; Call the common pose helper.
81:8C1E   8   8   LDA #$2B
81:8C20   8   8   JSL $848F07       ; Select animation $2B. Movement begins on a subsequent dispatch.
81:8C24   8   8   RTS
```

### 81:8C25

Substate 2 checks for a landing before integrating motion.

```asm
; Source    M   X   Instruction       Interpretation
81:8C25   8   8   LDA $2B
81:8C27   8   8   BIT #$04
81:8C29   8   8   BEQ $81:8C30      ; With no floor bit, take the separate motion path.
81:8C2B   8   8   STZ $03           ; On floor contact reset the substate instead of falling through to centering.
81:8C2D   8   8   STZ $2F           ; Clear +$2F and return. Substate 0 can run again next time.
81:8C2F   8   8   RTS
```

### 81:8C30

Move in air once and return.

```asm
; Source    M   X   Instruction       Interpretation
81:8C30   8   8   JSL $828174       ; The shared integrator subtracts unsigned acceleration magnitudes from native velocity before moving.
81:8C34   8   8   RTS
```

### 81:8C35

Substate 4 tests the old integer position against a three-pixel acceptance window.

```asm
; Source    M   X   Instruction       Interpretation
81:8C35   8   8   REP #$20
81:8C37  16   8   LDA $05
81:8C39  16   8   SEC
81:8C3A  16   8   SBC $1E4D         ; Subtract the current camera X each call.
81:8C3D  16   8   SEC
81:8C3E  16   8   SBC #$0080        ; Subtract 128 before taking the magnitude.
81:8C41  16   8   BPL $81:8C47      ; Keep nonnegative differences. Negate the others.
81:8C43  16   8   EOR #$FFFF
81:8C46  16   8   INC A
81:8C47  16   8   CMP #$0002        ; Compare the magnitude against two before updating position.
81:8C4A  16   8   SEP #$20          ; SEP changes M but leaves the sign flag from CMP intact.
81:8C4C   8   8   BPL $81:8C82      ; A magnitude of two or more within the screen range requires one additional horizontal step.
81:8C4E   8   8   LDA #$06
81:8C50   8   8   STA $03           ; Screen X values 127, 128 and 129 instead select substate 6. No coordinate snap.
81:8C52   8   8   STA $64           ; Copy the same 6 into +$64.
81:8C54   8   8   LDA $001F26
81:8C58   8   8   BEQ $81:8C6B      ; Zero at $00:1F26 forces the short delay.
81:8C5A   8   8   LDA $1F7A
81:8C5D   8   8   CMP #$09
81:8C5F   8   8   BCS $81:8C73      ; A stage byte at least 9 selects the long delay regardless of $1FA0.
81:8C61   8   8   LDA $1FA0
81:8C64   8   8   BNE $81:8C6B      ; For lower stages a nonzero $1FA0 forces the short path.
81:8C66   8   8   LDA $1F7A
81:8C69   8   8   BNE $81:8C73      ; A remaining nonzero stage byte selects the long path.
```

### 81:8C6B

Load a 32-count delay.

```asm
; Source    M   X   Instruction       Interpretation
81:8C6B   8   8   LDA #$20
81:8C6D   8   8   STA $8B           ; Store $20 as the low byte.
81:8C6F   8   8   STZ $8C           ; Clear the high byte, preventing reuse of a previous long delay.
81:8C71   8   8   BRA $81:8C7B      ; Join the shared pose selection.
```

### 81:8C73

Load a 360-count delay.

```asm
; Source    M   X   Instruction       Interpretation
81:8C73   8   8   LDA #$68
81:8C75   8   8   STA $8B           ; Write low byte $68.
81:8C77   8   8   LDA #$01
81:8C79   8   8   STA $8C           ; High byte $01 makes the little-endian delay $0168.
```

### 81:8C7B

Finish delay setup without decrementing the counter.

```asm
; Source    M   X   Instruction       Interpretation
81:8C7B   8   8   LDA #$22
81:8C7D   8   8   JSL $848F07       ; Both delays select the same animation $22 before returning.
81:8C81   8   8   RTS
```

### 81:8C82

Continue centering only while outside the acceptance window.

```asm
; Source    M   X   Instruction       Interpretation
81:8C82   8   8   JSL $82823E       ; Move horizontally with the existing velocity. Direction is not recomputed in this substate.
81:8C86   8   8   JSL $848EEA       ; Advance animation after movement.
81:8C8A   8   8   RTS
```

### 81:8C8B

Substate 6 advances the selector and independently tests the optional command gate.

```asm
; Source    M   X   Instruction       Interpretation
81:8C8B   8   8   LDA #$08
81:8C8D   8   8   STA $03           ; Install substate 8 before any gate. This call never decrements the word counter.
81:8C8F   8   8   LDA $001F26
81:8C93   8   8   BEQ $81:8CA9      ; Skip the command if the long-address gate byte is zero.
81:8C95   8   8   LDA $1F7A
81:8C98   8   8   BEQ $81:8CA9      ; Stage zero also bypasses the command.
81:8C9A   8   8   CMP #$09
81:8C9C   8   8   BCS $81:8CA3      ; A stage byte of 9 or more takes the command path without consulting $1FA0.
81:8C9E   8   8   LDA $1FA0
81:8CA1   8   8   BNE $81:8CA9      ; For stages 1 through 8 only, a nonzero $1FA0 suppresses it.
81:8CA3   8   8   LDA #$21
81:8CA5   8   8   JSL $8087A2       ; Call the CPU command interface. The downstream process is outside this review.
81:8CA9   8   8   RTS
```

### 81:8CAA

Substate 8 decrements in word mode and repeats the optional gate only at zero.

```asm
; Source    M   X   Instruction       Interpretation
81:8CAA   8   8   REP #$20
81:8CAC  16   8   DEC $8B           ; Count down the full word. For example, $0100 becomes $00FF.
81:8CAE  16   8   SEP #$20
81:8CB0   8   8   BNE $81:8CD0      ; SEP preserves the Z flag of DEC. Any nonzero remainder returns immediately.
81:8CB2   8   8   LDA $001F26
81:8CB6   8   8   BEQ $81:8CD5      ; A zero long-address gate branches directly to the shared substate-12 setup.
81:8CB8   8   8   LDA $1F7A
81:8CBB   8   8   BEQ $81:8CD5      ; Stage zero also skips the optional phase.
81:8CBD   8   8   CMP #$09
81:8CBF   8   8   BCS $81:8CC6      ; Stages 9 and up need no further condition.
81:8CC1   8   8   LDA $1FA0
81:8CC4   8   8   BNE $81:8CD5      ; Otherwise nonzero $1FA0 skips the optional phase.
81:8CC6   8   8   LDA #$0A
81:8CC8   8   8   STA $03           ; Publish substate $0A only when the newly sampled gate allows it.
81:8CCA   8   8   LDA #$4E
81:8CCC   8   8   JSL $848F07       ; Start the optional animation and return. The marker is checked on a later call.
81:8CD0   8   8   RTS
```

### 81:8CD1

Check the optional animation marker and provide the shared transition to substate $0C.

```asm
; Source    M   X   Instruction       Interpretation
81:8CD1   8   8   LDA $0F
81:8CD3   8   8   BPL $81:8CE0      ; Bit 7 clear goes to the lower-bit check. If bit 7 is set it has priority over bit 0.
81:8CD5   8   8   LDA #$0C
81:8CD7   8   8   STA $03           ; The counter-expiry bypass and the optional animation completion both select $0C.
81:8CD9   8   8   LDA #$49
81:8CDB   8   8   JSL $848F07       ; Select animation $49, then return without advancing the animation.
81:8CDF   8   8   RTS
```

### 81:8CE0

While the optional animation is incomplete, use bit 0 to qualify a side effect.

```asm
; Source    M   X   Instruction       Interpretation
81:8CE0   8   8   LSR A             ; Move the original flag bit 0 into carry.
81:8CE1   8   8   BCC $81:8CEC      ; Clear bypasses both requests.
81:8CE3   8   8   LDA #$2D
81:8CE5   8   8   JSL $8088CD       ; Issue a CPU-side command.
81:8CE9   8   8   JSR $9A89         ; Attempt a secondary object request through the local helper.
81:8CEC   8   8   JSL $848EEA       ; Advance the animation regardless of that request.
81:8CF0   8   8   RTS
```

### 81:8CF1

Substate $0C waits for bit 7 before installing the rising motion.

```asm
; Source    M   X   Instruction       Interpretation
81:8CF1   8   8   LDA $0F
81:8CF3   8   8   BPL $81:8D12      ; With bit 7 clear, advance animation without changing velocity or substate.
81:8CF5   8   8   LDA #$0E
81:8CF7   8   8   STA $03           ; Set the final substate $0E.
81:8CF9   8   8   INC $64           ; Increment the separate progress byte.
81:8CFB   8   8   LDA #$0F
81:8CFD   8   8   JSL $8088CD       ; Issue the CPU-side transition request.
81:8D01   8   8   REP #$20
81:8D03  16   8   STZ $1A           ; Clear both bytes of horizontal velocity.
81:8D05  16   8   LDA #$0AA6
81:8D08  16   8   STA $1C           ; Set native upward speed to 2726 subpixels per update. No position is changed on this call.
81:8D0A  16   8   SEP #$20
81:8D0C   8   8   LDA #$47
81:8D0E   8   8   JSL $848F07       ; Select animation $47.
81:8D12   8   8   JSL $848EEA       ; Both paths advance animation. The transition therefore advances the newly selected animation immediately.
81:8D16   8   8   RTS
```

### 81:8D17

Substate $0E moves before checking the departure boundary.

```asm
; Source    M   X   Instruction       Interpretation
81:8D17   8   8   JSL $82820A       ; Integrate the signed velocity words into the player position.
81:8D1B   8   8   JSL $82806E       ; Test the resulting integer position against the extended viewport.
81:8D1F   8   8   BCC $81:8D16      ; Carry clear returns via the RTS of the preceding block.
81:8D21   8   8   LDA #$FF
81:8D23   8   8   STA $1F23         ; Write $FF to the lock byte. This negative value bypasses the positive request gate.
81:8D26   8   8   JMP $96C2         ; Tail jump to request action $18 and clear +$03.
```

### 81:96C2

Switch to action $18 after the player clears the extended viewport.

```asm
; Source    M   X   Instruction       Interpretation
81:96C2   8   8   SEP #$30          ; Force byte registers.
81:96C4   8   8   LDA #$18
81:96C6   8   8   STA $02           ; Install action $18 independently of the old substate.
81:96C8   8   8   STZ $03           ; Clear +$03 and return to the outer caller.
81:96CA   8   8   RTS
```

### 81:8B43

Action $18 is an empty handler at this layer.

```asm
; Source    M   X   Instruction       Interpretation
81:8B43   8   8   RTS               ; If the action survives earlier preparation on the next dispatch it immediately returns.
```

### 82:806E

Measure both integer axes against a viewport expanded by 64 pixels.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract camera X from the new integer player X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; The unsigned interval after adding 64 is [0,384).
82:807D  16   8   BCS $82:808C      ; Carry set exits immediately on horizontal failure and survives SEP.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Otherwise subtract camera Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Compare biased Y against 352. Valid screen Y runs from -64 through 287 inclusive.
82:808C  16   8   SEP #$20          ; Return A8 with carry unchanged from the relevant comparison.
82:808E   8   8   RTL
```

### 81:992A

Resolve airborne motion for the $1A action with the caller already in word accumulator mode.

```asm
; Source    M   X   Instruction       Interpretation
81:992A  16   8   LDA $02           ; A16 reads both action and substate, here $021A.
81:992C  16   8   STA $0000
81:992F  16   8   ASL A
81:9930  16   8   CLC
81:9931  16   8   ADC $0000         ; Compute three times that word using the scratch copy.
81:9934  16   8   TAX               ; X8 retains $4E. The high substate byte has no effect on this table index.
81:9935  16   8   REP #$20
81:9937  16   8   LDA $B9B1,X       ; At DBR $86, the six-byte record starts at $86:B9FF. The horizontal magnitude is zero.
81:993A  16   8   BIT $68
81:993C  16   8   BVS $81:9942      ; Bit 6 of +$69 controls the optional sign change. Zero remains zero.
81:993E  16   8   EOR #$FFFF
81:9941  16   8   INC A
81:9942  16   8   STA $1A           ; Write horizontal velocity.
81:9944  16   8   LDA $B9B3,X       ; The vertical word in the same record is also zero.
81:9947  16   8   STA $1C           ; Write vertical velocity.
81:9949  16   8   SEP #$20
81:994B   8   8   LDA $B9B5,X       ; Read the fifth byte of the record with A8.
81:994E   8   8   STA $1E           ; Install gravity $40. This excerpt ends before the common return path, which retains A8.
```

### 81:9A89

The optional marker path requests a resource before searching the auxiliary slot pool.

```asm
; Source    M   X   Instruction       Interpretation
81:9A89   8   8   LDY #$16          ; Select the resource through an 8-bit Y argument.
81:9A8B   8   8   JSL $808A7B       ; Run the resource request even if no free object will be found.
81:9A8F   8   8   JSL $8282D3       ; The slot service changes the index width. Its return flag controls the next branch.
```

### 81:9A93

On a successful allocation initialize one record and two WRAM control bytes.

```asm
; Source    M   X   Instruction       Interpretation
81:9A93   8  16   BNE $81:9ABF      ; Nonzero skips all writes and rejoins the common width reset.
81:9A95   8  16   INC $0000,X       ; Activate the record with a byte increment after a word vacancy test.
81:9A98   8  16   LDA #$10
81:9A9A   8  16   STA $000A,X       ; Write type $10.
81:9A9D   8  16   LDA #$2D
81:9A9F   8  16   STA $000B,X       ; Write subtype $2D.
81:9AA2   8  16   LDA $11
81:9AA4   8  16   STA $0011,X       ; Copy the player flags.
81:9AA7   8  16   LDA #$30
81:9AA9   8  16   STA $7F839B       ; Set $7F:839B to $30 only after allocation succeeds.
81:9AAD   8  16   LDA #$08
81:9AAF   8  16   STA $7F829B       ; Set $7F:829B to $08 on the same path.
81:9AB3   8  16   REP #$21
81:9AB5  16  16   LDA $05
81:9AB7  16  16   STA $0005,X       ; Copy integer player X. The fractional byte is not written here.
81:9ABA  16  16   LDA $08
81:9ABC  16  16   STA $0008,X       ; Copy integer player Y only.
81:9ABF  16  16   SEP #$30          ; Return to byte widths from either failure or success.
81:9AC1   8   8   RTS
```

### 82:82D3

Search 31 records in ascending order with a 32-byte stride.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Use word widths for the vacancy test regardless of incoming status.
82:82D5  16  16   LDX #$1928        ; First record is $1928.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; The first zero word transfers directly to the success return.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Advance by $20 bytes.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08
82:82E6  16  16   BCC $82:82D8      ; Continue strictly below the exclusive bound $1D08. Last candidate is $1CE8.
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Failure returns A8 = 1, Z clear and X16 at the exclusive end.
82:82EC   8  16   RTL
```

### 82:833B

Return a free auxiliary slot in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP #$22 sets M and Z together, leaving X16 at the first vacant record.
82:833D   8  16   RTL               ; The caller branches on Z and writes only on success.
```

## Sources

- `docs/parity/native-code/x1/x1-player-states.md`
- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-ride-armor.md`
- `docs/parity/native-code/x1/x1-dash-command.md`
- `docs/parity/x1-intro/README.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `docs/parity/native-code/x1/x1-stage-variant.md`
- `docs/parity/native-code/x1/x1-shotgun-ice.md`
- `XSharp/Engine/Entities/PlayerX1Victory.cs`
- `XSharp.Tests/BossVictoryTests.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/BaseEngine.cs`

## Open questions

- This is static analysis of USA v1.0. The X1 Intro README and PlayerX1Victory.cs cite USA Rev 1 addresses and timing. The pinned build has the substate table at $81:8BAC and the decrement at $81:8CAC. Do not transplant addresses between the revisions.
- PlayerX1Victory.AdvanceX1Victory keeps a separate Centered step for the Intro. The normal boss route enters Wait with 377 updates, including a 16-update allowance beyond the dispatch and 360 decrements. The native word itself is 360 on the long path. Any extra time from scheduling, command processing or a different revision needs a trace. The marker-driven pose and ascent cannot be timed from this controller alone.
- The native walk recomputes the camera-relative difference. The host Intro snapshots the center. During rise XSharp compares only against the top edge, while $82:806E checks both axes. A moving camera or a horizontal boundary crossing would distinguish these cases. Their reachability in a normal exit is unverified.
- The airborne branch assumes the usual data bank $86 for the velocity row. The display boundary consumers, external writes to the three optional-gate bytes, animation data and command processing are outside this review. No emulator, replay or project tests were run.
