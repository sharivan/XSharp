# X2 — Spare lives, heart grants and death recovery

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. The session begins with two spare lives and sixteen maximum HP. The death delay starts at 240 and can end early via $1F1C. Testing spares before decrement allows a final retry from one to zero. Stage $0C forces checkpoint one. Already zero selects mode $0A and restores two spares once an intervening state machine returns. Heart item $0B merges ownership before testing capacity. After admission, eighty actor calls precede grants at calls 84 and 88 and gate release at 89. Capacity 31 permits only the first grant and release at call 85. Counts assume uninterrupted actor processing. The session uses byte selectors and program-bank words. The item scheduler sets M8/X8 and the health dispatcher sets M8/X16.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low RAM | $00D0 | 1 | Offset zero initializes the session, two dispatches regular modes. | `00:9631`, `00:9639`, `00:9692` |
| Low RAM | $00D1 | 1 | Mode four permits retries. Mode $0A handles no spares and leaves mode zero. | `00:96AE`, `00:99B4`, `00:99E1`, `00:9D60` |
| Low RAM | $00D2 | 1 | Stage byte offset. Zero for setup, four for play and six for the death delay. | `00:9785`, `00:9915`, `00:99B6`, `00:99E3`, `00:9D62` |
| Low RAM | $00D3 | 1 | Inner selector cleared on either death outcome. Zero permits first-pass setup. | `00:979A`, `00:99B8`, `00:99E5`, `00:9D64` |
| Low RAM | $00D6 | 1 | Death-delay byte in substate six. Loaded with 240 and decremented before testing. | `00:9919`, `00:9986` |
| Low RAM | $09FF | 1 | Current HP in bits zero through six. Bit 7 requests refresh. Death tests the entire byte, while item eligibility masks bit 7. | `00:990E`, `00:9D6B`, `00:D50E`, `00:D520`, `00:D566`, `01:D40B`, `01:E4EA`, `01:E4EF` |
| Low RAM | $1F1C | 1 | Nonzero permits an early life decision while the delay is still positive. | `00:9996`, `00:9999`, `00:9D95` |
| Low RAM | $1F1D | 1 | Nonzero blocks heart pickup before testing overlap. | `01:D412`, `01:D415` |
| Low RAM | $1F22 | 1 | Even offset into the five-word health display table. Two reaches the marked-HP clamp. | `00:D4AA`, `00:D4AE` |
| Low RAM | $1F25 | 7 | Acquisition gates set and cleared together. Item processing rereads $1F28 after each slot. | `01:E48E`, `01:E497`, `01:E4A0`, `00:CFB0`, `00:CFDE`, `01:E502`, `01:E50B`, `01:E514` |
| Low RAM | $1F4F | 1 | Acquisition byte set to six on accepted contact. Routine four clears it separately. | `01:E3EF`, `01:E42A`, `01:E458`, `01:E525` |
| Low RAM | $1FAD | 1 | Stage index. Stage $0C explicitly overrides the checkpoint during retry. | `00:9647`, `00:99BD`, `01:E369` |
| Low RAM | $1FB3 | 1 | Spare lives. Starts at two, saturates at nine and is tested before decrement. | `00:966A`, `00:99AA`, `00:99AF`, `00:9D5D`, `01:DA6F`, `01:DA76`, `01:DA81` |
| Low RAM | $1FB4 | 1 | Checkpoint index. Only stage $0C forces one at this retry site. | `00:99C6` |
| Low RAM | $1FB5 | 1 | Stage initialization marker. Nonzero skips one call and still enters the checkpoint loader. | `00:9678`, `00:97DB`, `00:97E8`, `00:9D20` |
| Low RAM | $1FD1 | 1 | Maximum HP. Starts at sixteen and rises toward 32. | `00:966F`, `00:D518`, `00:D51D`, `01:E47C`, `01:E4D9`, `01:E4E7` |
| Low RAM | $1FD3 | 1 | Heart ownership bitset. Overlapping placement masks reject duplicates. Merged before testing capacity. | `00:967B`, `01:E352`, `01:E479` |
| Low RAM | $1518 | 768 | Sixteen item records of $30 bytes. The exclusive limit is $1818. | `00:CFA3`, `00:CFB8`, `00:CFBB`, `00:CFC5`, `00:CFE6`, `00:CFE9` |
| Heart tank actor direct page | +$00 | 1 | Status bit 7 permits acquisition to advance in the gated pass. | `00:CFCB`, `00:CFCF`, `01:E4A8`, `01:E51D` |
| Heart tank actor direct page | +$01 | 1 | Lifecycle offsets zero, two and four select initialization, active work and retirement. | `01:E345`, `01:E35D`, `01:E485`, `01:E519` |
| Heart tank actor direct page | +$02 | 1 | Three accepted-contact paths change the physical state to six. | `01:E3A2`, `01:E3EB`, `01:E426`, `01:E454` |
| Heart tank actor direct page | +$03 | 1 | Reset on accepted contact. Offsets zero, two, four and six select admission, delay, grant and release. | `01:E3ED`, `01:E428`, `01:E456`, `01:E463`, `01:E48A`, `01:E4C3`, `01:E4FE` |
| Heart tank actor direct page | +$0B | 1 | Ownership mask tested and merged directly. | `01:E350`, `01:E477` |
| Heart tank actor direct page | +$20 | 2 | Box offset selected according to +$28. | `01:E382`, `01:E554`, `01:E55B` |
| Heart tank actor direct page | +$26 | 1 | Four-dispatch divider untouched during the eighty-step delay. | `01:E4AC`, `01:E4D1`, `01:E4D7` |
| Heart tank actor direct page | +$27 | 1 | Delay of eighty actor calls, then a count of two possible grants. | `01:E4B4`, `01:E4BD`, `01:E4C7`, `01:E4F8` |
| Heart tank actor direct page | +$28 | 1 | Zero selects the default box. | `01:E361`, `01:E54D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9643` | `47 96` | `00` | `00:9647` | `00:963B` | Initialize session. |
| `00:9645` | `AE 96` | `00` | `00:96AE` | `00:963B` | Regular mode table. |
| `00:96B3` | `BF 96` | `00` | `00:96BF` | `00:96B0` | Post-transition selector gate. |
| `00:96B7` | `85 97` | `00` | `00:9785` | `00:96B0` | Stage processing. |
| `00:96BD` | `1A 9D` | `00` | `00:9D1A` | `00:96B0` | No-lives mode. |
| `00:978A` | `9A 97` | `00` | `00:979A` | `00:9787` | Checkpoint entry. |
| `00:978E` | `D6 98` | `00` | `00:98D6` | `00:9787` | Active-play HP test. |
| `00:9790` | `86 99` | `00` | `00:9986` | `00:9787` | Death delay and life decision. |
| `00:D4B3` | `04 D5` | `00` | `00:D504` | `00:D4AE` | Health refresh and capacity clamp. |
| `00:F5B0` | `03 F6` | `00` | `00:F603` | `00:D005` | Item $0B selects the word at $F59A plus twice its ID. |
| `01:E34A` | `50 E3` | `01` | `01:E350` | `01:E347` | Heart initialization. |
| `01:E34C` | `95 E3` | `01` | `01:E395` | `01:E347` | Active item. |
| `01:E34E` | `25 E5` | `01` | `01:E525` | `01:E347` | Retirement. |
| `01:E3A7` | `AF E3` | `01` | `01:E3AF` | `01:E3A4` | Initial movement. |
| `01:E3A9` | `F6 E3` | `01` | `01:E3F6` | `01:E3A4` | Falling. |
| `01:E3AB` | `35 E4` | `01` | `01:E435` | `01:E3A4` | Grounded contact. |
| `01:E3AD` | `63 E4` | `01` | `01:E463` | `01:E3A4` | Acquisition. |
| `01:E468` | `70 E4` | `01` | `01:E470` | `01:E465` | Admission. |
| `01:E46A` | `BD E4` | `01` | `01:E4BD` | `01:E465` | Setup delay. |
| `01:E46C` | `CA E4` | `01` | `01:E4CA` | `01:E465` | Grant divider. |
| `01:E46E` | `02 E5` | `01` | `01:E502` | `01:E465` | Release gates. |
| `00:9909` | `5A D2` | `00` | `00:D25A` | `00:9908` | Shared stage pass before the HP test. |
| `00:9994` | `5A D2` | `00` | `00:D25A` | `00:9993` | Same pass during death delay. |
| `00:9D59` | `41 EF` | `00` | `00:EF41` | `00:9D58` | State machine before lives reset. |
| `00:97E4` | `67 9D` | `00` | `00:9D67` | `00:97E3` | Load checkpoint on first entry and retry. |
| `00:9D79` | `90 E6` | `00` | `00:E690` | `00:9D78` | Resolve stage and checkpoint. |
| `00:D260` | `A7 D4` | `00` | `00:D4A7` | `00:D25F` | Health refresh dispatcher. |
| `01:D9B6` | `6D DA` | `01` | `01:DA6D` | `01:D9B5` | Extra-life award. |
| `00:CFAE` | `F1 CF` | `00` | `00:CFF1` | `00:CFAD` | Item dispatch with coordinate snapshot. |
| `00:CFD2` | `FB CF` | `00` | `00:CFFB` | `00:CFD1` | Gated dispatch without coordinate snapshot. |
| `00:F604` | `45 E3 01` | encoded | `01:E345` | `00:F603` | Heart tank lifecycle. |
| `01:E3A0` | `4B E5` | `01` | `01:E54B` | `01:E39F` | Refresh the box offset. |
| `01:D41D` | `65 D8 08` | encoded | `08:D865` | `01:D41C` | Check player overlap. |
| `01:E3E4` | `0B D4 01` | encoded | `01:D40B` | `01:E3E3` | First-state eligibility. |
| `01:E41F` | `0B D4 01` | encoded | `01:D40B` | `01:E41E` | Falling eligibility. |
| `01:E44D` | `0B D4 01` | encoded | `01:D40B` | `01:E44C` | Grounded eligibility. |
| `01:E3F3` | `63 E4` | `01` | `01:E463` | `01:E3F2` | Acquire from initial motion. |
| `01:E42E` | `63 E4` | `01` | `01:E463` | `01:E42D` | Acquire while falling. |
| `01:E45C` | `63 E4` | `01` | `01:E463` | `01:E45B` | Acquire while grounded. |
| `01:E529` | `5C DB 00` | encoded | `00:DB5C` | `01:E528` | Remove the collected item. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9631

Dispatch the outer session mode.

```asm
; Source    M   X   Instruction       Interpretation
00:9631   8   8   STZ $D0           ; Zero the outer state and next three selector bytes.
00:9633   8   8   STZ $D1
00:9635   8   8   STZ $D2
00:9637   8   8   STZ $D3
00:9639   8   8   LDX $D0
00:963B   8   8   JSR ($9643,X)     ; Index two bank-$00 words with D0.
00:963E   8   8   JSR $815F         ; Common update boundary after each handler.
00:9641   8   8   BRA $00:9639      ; Read the mode again.
```

### 00:9647

Initialize the session with two spares, sixteen maximum HP and no heart bits.

```asm
; Source    M   X   Instruction       Interpretation
00:9647   8   8   STZ $1FAD         ; Clear the stage index and adjacent progression bytes.
00:964A   8   8   STZ $1FAE
00:964D   8   8   STZ $1FAF
00:9650   8   8   STZ $1FB0
00:9653   8   8   STZ $1FB1
00:9656   8   8   STZ $1FB2
00:9659   8   8   STZ $1FD5         ; Reset a second group through $1FD9.
00:965C   8   8   STZ $1FD6
00:965F   8   8   STZ $1FD7
00:9662   8   8   STZ $1FD8
00:9665   8   8   STZ $1FD9
00:9668   8   8   LDA #$02
00:966A   8   8   STA $1FB3         ; Set two spare lives.
00:966D   8   8   LDA #$10
00:966F   8   8   STA $1FD1         ; Set initial capacity to sixteen.
00:9672   8   8   STZ $1FD0
00:9675   8   8   STZ $1FD2         ; Reset the mode-zero gate.
00:9678   8   8   STZ $1FB5         ; Clear the stage initialization marker.
00:967B   8   8   STZ $1FD3         ; Clear the collected heart mask.
00:967E   8   8   REP #$20          ; Use word stores for the next four bytes.
00:9680  16   8   STZ $1FB6
00:9683  16   8   STZ $1FB8
00:9686  16   8   SEP #$20          ; Resume byte A.
00:9688   8   8   JSR $9FDB         ; Run the next initialization service.
00:968B   8   8   LDA #$40
00:968D   8   8   STA $1FCF         ; Write the session byte at $1FCF.
00:9690   8   8   LDA #$02
00:9692   8   8   STA $D0           ; Select the regular dispatcher at offset two.
00:9694   8   8   STZ $D1           ; Start in mode zero.
00:9696   8   8   STZ $D2           ; Reset the substate.
00:9698   8   8   LDX #$00
00:969A   8   8   JSR $87AF         ; First setup call with X zero.
00:969D   8   8   LDX #$01
00:969F   8   8   JSR $87AF         ; Repeat for X one.
00:96A2   8   8   JSR $859D         ; Begin the shared reset sequence.
00:96A5   8   8   JSR $DA55
00:96A8   8   8   JSR $87FC
00:96AB   8   8   JMP $86CD         ; Tail-call its final service.
```

### 00:96AE

Choose the session mode.

```asm
; Source    M   X   Instruction       Interpretation
00:96AE   8   8   LDX $D1           ; D1 is an even byte offset.
00:96B0   8   8   JMP ($96B3,X)     ; Six words cover offsets zero through $0A. Stage mode is $04.
```

### 00:96BF

Enter the mode-zero gate after the no-lives sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:96BF   8   8   LDX $D2
00:96C1   8   8   BNE $00:96F2      ; A nonzero D2 skips setup. The no-lives path cleared it.
00:96C3   8   8   INC $D2           ; Mark setup started. Later routing lies outside this excerpt.
```

### 00:9785

Choose the stage substate.

```asm
; Source    M   X   Instruction       Interpretation
00:9785   8   8   LDX $D2           ; Read D2 within mode four.
00:9787   8   8   JMP ($978A,X)     ; Eight program-bank words include entry, active play and death delay.
```

### 00:98D6

Test the first active-play gate.

```asm
; Source    M   X   Instruction       Interpretation
00:98D6   8   8   LDA $1F32
00:98D9   8   8   BPL $00:98EE      ; A nonnegative gate proceeds normally.
00:98DB   8   8   INC $1F32         ; Increment the gated counter.
00:98DE   8   8   LDA #$80
00:98E0   8   8   TSB $1F32         ; Retain its high bit.
00:98E3   8   8   LDA $1F32
00:98E6   8   8   AND $1F33
00:98E9   8   8   BEQ $00:98EE      ; Zero intersection resumes processing.
00:98EB   8   8   JMP $9947         ; Skip this HP test on the alternate path.
```

### 00:98EE

Begin the death delay when the full HP byte is zero after stage processing.

```asm
; Source    M   X   Instruction       Interpretation
00:98EE   8   8   LDA $1F24
00:98F1   8   8   BNE $00:98F6      ; Skip one service when $1F24 is set.
00:98F3   8   8   JSR $E52E
00:98F6   8   8   LDA $1F37
00:98F9   8   8   BNE $00:9948      ; Another pending transition bypasses the HP test.
00:98FB   8   8   JSL $08CB42       ; Call the bank-$08 update before the shared passes.
00:98FF   8   8   JSR $CE73         ; First service also run during the delay.
00:9902   8   8   JSR $DC50         ; Second service also run while waiting.
00:9905   8   8   JSR $9F3E         ; Additional active-play call.
00:9908   8   8   JSR $D25A         ; Includes the health display dispatcher.
00:990B   8   8   STZ $1F71         ; Clear $1F71 before reading HP.
00:990E   8   8   LDA $09FF         ; Read the complete HP byte including bit 7.
00:9911   8   8   BNE $00:9929      ; Nonzero continues outside the death branch.
00:9913   8   8   LDA #$06
00:9915   8   8   STA $D2           ; Select stage substate six.
00:9917   8   8   LDA #$F0
00:9919   8   8   STA $D6           ; Seed a byte delay of 240 decrements.
00:991B   8   8   REP #$20          ; Widen A for three word clears.
00:991D  16   8   STZ $0A0E         ; Clear $0A0E through $0A13 in three stores.
00:9920  16   8   STZ $0A10
00:9923  16   8   STZ $0A12
00:9926  16   8   SEP #$20          ; Restore byte A.
00:9928   8   8   RTS
```

### 00:9986

Spend a spare after the delay or early-exit condition.

```asm
; Source    M   X   Instruction       Interpretation
00:9986   8   8   DEC $D6           ; Decrement before testing.
00:9988   8   8   BEQ $00:999B      ; Zero skips the three waiting services.
00:998A   8   8   INC $09CC         ; Advance the shared counter while waiting.
00:998D   8   8   JSR $CE73         ; Run the first waiting service.
00:9990   8   8   JSR $DC50         ; Run the second service.
00:9993   8   8   JSR $D25A         ; Run the shared stage pass.
00:9996   8   8   LDA $1F1C
00:9999   8   8   BEQ $00:99E7      ; Return through $99E7 while $1F1C is zero. A nonzero byte shortens the delay.
00:999B   8   8   LDY #$04
00:999D   8   8   JSR $84EF         ; Begin the transition common to both outcomes.
00:99A0   8   8   LDA #$F1
00:99A2   8   8   JSR $8507         ; Second transition call.
00:99A5   8   8   LDA #$04
00:99A7   8   8   JSR $81BD         ; Last call before reading spare lives.
00:99AA   8   8   LDA $1FB3         ; Read the counter before decrementing.
00:99AD   8   8   BEQ $00:99DF      ; Already zero selects the no-lives path without wrapping.
00:99AF   8   8   DEC $1FB3         ; One to zero still grants a retry.
00:99B2   8   8   LDA #$04
00:99B4   8   8   STA $D1           ; Keep stage mode four.
00:99B6   8   8   STZ $D2           ; Select the stage entry substate.
00:99B8   8   8   STZ $D3           ; Clear the first-pass marker.
00:99BA   8   8   JSR $8619         ; Perform shared transition setup.
00:99BD   8   8   LDA $1FAD
00:99C0   8   8   CMP #$0C
00:99C2   8   8   BNE $00:99C9      ; Only stage $0C receives this explicit override.
00:99C4   8   8   LDA #$01
00:99C6   8   8   STA $1FB4         ; Force checkpoint one.
00:99C9   8   8   LDX #$00
00:99CB   8   8   JSR $87AF         ; Set up X zero.
00:99CE   8   8   LDX #$01
00:99D0   8   8   JSR $87AF         ; Repeat for X one.
00:99D3   8   8   JSR $859D         ; Begin reset services.
00:99D6   8   8   JSR $DA55
00:99D9   8   8   JSR $87FC
00:99DC   8   8   JMP $86CD         ; Tail-call the last service with retry selectors already set.
```

### 00:99DF

Select mode $0A when no spare was available.

```asm
; Source    M   X   Instruction       Interpretation
00:99DF   8   8   LDA #$0A
00:99E1   8   8   STA $D1           ; Write $0A to D1.
00:99E3   8   8   STZ $D2           ; Reset D2.
00:99E5   8   8   STZ $D3           ; Clear D3.
00:99E7   8   8   RTS               ; The waiting path also returns here without changing mode.
```

### 00:9D1A

Finish the no-lives mode and restore two spares.

```asm
; Source    M   X   Instruction       Interpretation
00:9D1A   8   8   JSR $8619         ; Begin the transition.
00:9D1D   8   8   STZ $09D1         ; Clear $09D1.
00:9D20   8   8   STZ $1FB5         ; Clear the stage initialization marker.
00:9D23   8   8   STZ $1FD9         ; Reset $1FD9.
00:9D26   8   8   LDA #$17
00:9D28   8   8   STA $00C1         ; Set the transition parameter.
00:9D2B   8   8   JSR $859D         ; Begin setup.
00:9D2E   8   8   JSR $87FC
00:9D31   8   8   LDX #$10
00:9D33   8   8   LDY #$00
00:9D35   8   8   JSL $018000       ; Call the first bank-$01 service.
00:9D39   8   8   LDY #$12
00:9D3B   8   8   JSL $018011       ; Call the next service.
00:9D3F   8   8   JSR $815F         ; Reach the common update boundary.
00:9D42   8   8   LDX #$00
00:9D44   8   8   JSR $87AF         ; Set up index zero.
00:9D47   8   8   LDX #$01
00:9D49   8   8   JSR $87AF         ; Repeat with one.
00:9D4C   8   8   JSR $859D         ; Run the remaining resets.
00:9D4F   8   8   JSR $DA55
00:9D52   8   8   JSR $87FC
00:9D55   8   8   JSR $86CD
00:9D58   8   8   JSR $EF41         ; Run an intervening state machine before restoring lives.
00:9D5B   8   8   LDA #$02
00:9D5D   8   8   STA $1FB3         ; Reset spares to two after that service returns.
00:9D60   8   8   STZ $D1           ; Select mode zero, without directly calling the new-session initializer.
00:9D62   8   8   STZ $D2           ; Clear the mode substate.
00:9D64   8   8   STZ $D3           ; Clear the inner selector.
00:9D66   8   8   RTS
```

### 00:979A

Enter the stage setup selected by a retry.

```asm
; Source    M   X   Instruction       Interpretation
00:979A   8   8   LDX $D3
00:979C   8   8   BNE $00:9803      ; D3 zero allows first-pass setup.
00:979E   8   8   LDA #$02
00:97A0   8   8   LDX #$00
00:97A2   8   8   JSL $7E2686       ; Call the relocated WRAM entry at runtime address $7E:2686.
00:97A6   8   8   LDA #$01
00:97A8   8   8   STA $7F4C         ; Set the setup byte.
00:97AB   8   8   INC $D3           ; Mark this pass complete.
00:97AD   8   8   LDX #$00
00:97AF   8   8   JSR $87AF         ; Set up index zero.
00:97B2   8   8   LDX #$01
00:97B4   8   8   JSR $87AF         ; Repeat with one.
00:97B7   8   8   LDY #$20
00:97B9   8   8   JSR $AFB6         ; Run the first setup request.
00:97BC   8   8   JSR $86CD
00:97BF   8   8   JSR $815F         ; Reach the update boundary.
00:97C2   8   8   LDA #$00
00:97C4   8   8   STA $7F8400       ; Clear the long-addressed setup byte.
00:97C8   8   8   REP #$20
00:97CA  16   8   LDA $09D6
00:97CD  16   8   STA $7F8406       ; Copy the word from $09D6 to working RAM.
00:97D1  16   8   SEP #$20
00:97D3   8   8   LDY #$2A
00:97D5   8   8   JSR $AFB6         ; Run the second request.
00:97D8   8   8   JSR $815F
00:97DB   8   8   LDA $1FB5         ; Check the stage marker.
00:97DE   8   8   BNE $00:97E3      ; Nonzero skips only the next call.
00:97E0   8   8   JSR $DB74         ; Extra setup for a clear marker.
00:97E3   8   8   JSR $9D67         ; Both paths load the checkpoint.
00:97E6   8   8   LDA #$01
00:97E8   8   8   STA $1FB5         ; Set the stage marker to one.
```

### 00:9D67

Stage the HP byte and resolve the checkpoint.

```asm
; Source    M   X   Instruction       Interpretation
00:9D67   8   8   REP #$10          ; Widen indexes while keeping A byte-sized.
00:9D69   8  16   LDA #$A0
00:9D6B   8  16   STA $09FF         ; Write $A0, or 32 plus the refresh bit. No capacity read occurs at this store.
00:9D6E   8  16   REP #$10
00:9D70   8  16   LDA #$09
00:9D72   8  16   STA $00CF         ; Write the loader selector.
00:9D75   8  16   STZ $09D1         ; Clear $09D1.
00:9D78   8  16   JSR $E690         ; Return the checkpoint displacement in X.
00:9D7B   8  16   LDA $A4C5,X       ; Copy four consecutive selectors from the record in the established data bank $06.
00:9D7E   8  16   STA $1F18
00:9D81   8  16   LDA $A4C6,X
00:9D84   8  16   STA $1F19
00:9D87   8  16   LDA $A4C7,X
00:9D8A   8  16   STA $1F1A
00:9D8D   8  16   LDA $A4C8,X
00:9D90   8  16   STA $1F1B         ; Publish the last selector.
00:9D93   8  16   SEP #$10          ; Restore byte indexes.
00:9D95   8   8   STZ $1F1C         ; Clear the byte that can end the death delay early.
```

### 00:D25A

Set health-service widths in the shared stage pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D25A   8   8   PHP               ; Save caller flags.
00:D25B   8   8   SEP #$20          ; Use byte A.
00:D25D   8   8   REP #$10          ; Widen indexes.
00:D25F   8  16   JSR $D4A7         ; Call the health display dispatcher first.
```

### 00:D4A7

Dispatch the health update.

```asm
; Source    M   X   Instruction       Interpretation
00:D4A7   8  16   LDA #$00
00:D4A9   8  16   XBA               ; Put zero in the hidden accumulator byte.
00:D4AA   8  16   LDA $1F22         ; Read the display selector.
00:D4AD   8  16   TAX               ; Transfer it zero-extended to X.
00:D4AE   8  16   JMP ($D4B1,X)     ; Offset two in this five-word table reaches the marked-HP path.
```

### 00:D504

Gate the health refresh by bit 7.

```asm
; Source    M   X   Instruction       Interpretation
00:D504   8  16   LDA #$10
00:D506   8  16   STA $E4           ; Reset the descriptor.
00:D508   8  16   STZ $E5
00:D50A   8  16   LDA #$04
00:D50C   8  16   STA $E6           ; Finish setup.
00:D50E   8  16   LDA $09FF         ; Read the raw HP byte.
00:D511   8  16   BMI $00:D516      ; Bit 7 requests a capacity comparison.
00:D513   8  16   JMP $D5C6         ; Clear bit 7 skips this comparison.
```

### 00:D516

Clamp marked health on this refresh path.

```asm
; Source    M   X   Instruction       Interpretation
00:D516   8  16   AND #$7F          ; Keep seven HP bits.
00:D518   8  16   CMP $1FD1         ; Compare current HP against capacity.
00:D51B   8  16   BCC $00:D523      ; Keep a smaller current value.
00:D51D   8  16   LDA $1FD1         ; Use the maximum on equality or excess.
00:D520   8  16   STA $09FF         ; Write capacity to the player HP byte.
00:D523   8  16   STA $00           ; Stage the health count for processing.
```

### 00:D564

Consume the refresh bit after count processing.

```asm
; Source    M   X   Instruction       Interpretation
00:D564   8  16   LDA #$80
00:D566   8  16   TRB $09FF         ; Clear bit 7 only.
00:D569   8  16   LDA $1FD1         ; Reload maximum HP.
```

### 01:D9A1

Check an extra-life pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:D9A1   8   8   LDA $09FF
01:D9A4   8   8   AND #$7F          ; Ignore bit 7 of HP.
01:D9A6   8   8   BEQ $01:D9B8      ; Zero HP skips the award.
01:D9A8   8   8   REP #$10
01:D9AA   8  16   LDX #$09D8        ; Use the full player slot base in X.
01:D9AD   8  16   JSL $08D865       ; Test player contact.
01:D9B1   8  16   SEP #$10          ; Narrow indexes without losing carry.
01:D9B3   8   8   BCC $01:D9B8      ; Carry clear rejects collection.
01:D9B5   8   8   JMP $DA6D         ; Enter the capped award logic.
```

### 01:D9B8

Return without an extra life.

```asm
; Source    M   X   Instruction       Interpretation
01:D9B8   8   8   JSL $08C673       ; Run the actor update on a miss.
01:D9BC   8   8   RTS
```

### 01:DA6D

Leave nine unchanged and correct counts above nine.

```asm
; Source    M   X   Instruction       Interpretation
01:DA6D   8   8   LDA #$09
01:DA6F   8   8   CMP $1FB3         ; Compare constant nine against the unsigned count, in that order.
01:DA72   8   8   BEQ $01:DA84      ; Equality skips all changes.
01:DA74   8   8   BCS $01:DA7B      ; With equality excluded, carry set means the count is below nine.
01:DA76   8   8   STA $1FB3         ; Clamp a count above nine to nine.
01:DA79   8   8   BRA $01:DA84      ; Skip the increment.
```

### 01:DA7B

Increment below the cap and retire the pickup.

```asm
; Source    M   X   Instruction       Interpretation
01:DA7B   8   8   LDA #$1A
01:DA7D   8   8   JSL $008549       ; Only the genuine award path makes this request.
01:DA81   8   8   INC $1FB3         ; Add one spare.
01:DA84   8   8   LDA #$04
01:DA86   8   8   STA $01           ; All outcomes select routine four.
01:DA88   8   8   RTS
```

### 00:CFA1

Dispatch ordinary item slots and watch for a newly set gate.

```asm
; Source    M   X   Instruction       Interpretation
00:CFA1   8   8   REP #$20
00:CFA3  16   8   LDA #$1518        ; Start at $1518.
00:CFA6  16   8   TCD               ; Install the current actor base in D.
00:CFA7  16   8   SEP #$30          ; Select M8/X8.
00:CFA9   8   8   LDA $00
00:CFAB   8   8   BEQ $00:CFB0      ; Skip inactive records.
00:CFAD   8   8   JSR $CFF1         ; Snapshot position and dispatch.
00:CFB0   8   8   LDA $1F28         ; Read the gate again after dispatch.
00:CFB3   8   8   BNE $00:CFDE      ; A pickup setting $1F28 selects the gated loop.
00:CFB5   8   8   REP #$21
00:CFB7  16   8   TDC
00:CFB8  16   8   ADC #$0030        ; Advance by $30 bytes.
00:CFBB  16   8   CMP #$1818        ; $1818 is exclusive, giving sixteen records.
00:CFBE  16   8   BCC $00:CFA6      ; Continue below that bound.
00:CFC0  16   8   SEP #$30
00:CFC2   8   8   RTS
```

### 00:CFC3

Advance only negative-status items in the gated pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CFC3   8   8   REP #$20
00:CFC5  16   8   LDA #$1518        ; Use the same first slot.
00:CFC8  16   8   TCD               ; Set D to the next item.
00:CFC9  16   8   SEP #$30          ; Restore byte registers.
00:CFCB   8   8   LDA $00
00:CFCD   8   8   BEQ $00:CFDE      ; Skip empty slots.
00:CFCF   8   8   BPL $00:CFD6      ; Positive status can only enter the visibility path.
00:CFD1   8   8   JSR $CFFB         ; Status bit 7 lets the heart actor advance while gated.
00:CFD4   8   8   BRA $00:CFDE      ; Resume the gate test.
```

### 00:CFD6

Recheck the gate after each slot.

```asm
; Source    M   X   Instruction       Interpretation
00:CFD6   8   8   LDA $0E
00:CFD8   8   8   BPL $00:CFDE      ; Skip a nonnegative visibility marker.
00:CFDA   8   8   JSL $00D834       ; Refresh visibility without invoking the actor.
00:CFDE   8   8   LDA $1F28         ; Read $1F28 after the current record.
00:CFE1   8   8   BEQ $00:CFB0      ; Clearing the gate returns to ordinary iteration for later slots in this pass.
00:CFE3   8   8   REP #$21
00:CFE5  16   8   TDC
00:CFE6  16   8   ADC #$0030        ; Add the $30-byte stride.
00:CFE9  16   8   CMP #$1818        ; Compare with the exclusive bound.
00:CFEC  16   8   BCC $00:CFC8      ; Repeat the gated pass below that limit.
00:CFEE  16   8   SEP #$30
00:CFF0   8   8   RTS
```

### 00:CFF1

Snapshot ordinary item coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:CFF1   8   8   REP #$20
00:CFF3  16   8   LDA $05
00:CFF5  16   8   STA $22           ; Save integer X.
00:CFF7  16   8   LDA $08
00:CFF9  16   8   STA $24           ; Save integer Y. Gated dispatch skips both copies.
```

### 00:CFFB

Dispatch an item by twice its ID.

```asm
; Source    M   X   Instruction       Interpretation
00:CFFB  16   8   SEP #$20          ; SEP narrows A on the M16 ordinary path and leaves the M8 gated path unchanged.
00:CFFD   8   8   LDA #$80
00:CFFF   8   8   TRB $0E           ; Clear visibility bit 7.
00:D001   8   8   LDA $0A           ; Load the item ID.
00:D003   8   8   ASL A             ; Double it to index words.
00:D004   8   8   TAX
00:D005   8   8   JMP ($F59A,X)     ; ID $0B selects the word at $F5B0.
```

### 00:F603

Call the heart tank actor.

```asm
; Source    M   X   Instruction       Interpretation
00:F603   8   8   JSL $01E345       ; Enter bank $01 with D at the slot.
00:F607   8   8   RTS               ; Return to the scheduler.
```

### 01:E345

Dispatch the heart tank lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
01:E345   8   8   LDX $01           ; Read the even routine byte.
01:E347   8   8   JMP ($E34A,X)     ; Offsets zero, two and four select initialization, active work and retirement.
```

### 01:E350

Reject an already owned heart mask.

```asm
; Source    M   X   Instruction       Interpretation
01:E350   8   8   LDA $0B           ; Read the placement mask.
01:E352   8   8   BIT $1FD3         ; Check its intersection with the collected bits.
01:E355   8   8   BEQ $01:E35B      ; An empty intersection permits initialization.
01:E357   8   8   JML $00DB5C       ; Otherwise remove the item.
```

### 01:E35B

Initialize an unowned heart tank.

```asm
; Source    M   X   Instruction       Interpretation
01:E35B   8   8   LDA #$02
01:E35D   8   8   STA $01           ; Select routine two.
01:E35F   8   8   STZ $12
01:E361   8   8   STZ $28           ; Clear the alternate box selector.
01:E363   8   8   LDA $7F8236
01:E367   8   8   STA $18           ; Store the auxiliary byte.
01:E369   8   8   LDX $1FAD         ; Index a byte table with the stage.
01:E36C   8   8   LDA $AF78,X
01:E36F   8   8   STA $0000         ; Stage that value in low RAM.
01:E372   8   8   LDA $7F8336
01:E376   8   8   ORA $0000
01:E379   8   8   STA $11           ; Write combined actor flags.
01:E37B   8   8   STA $2F           ; Keep the same byte in a second slot field.
01:E37D   8   8   REP #$20
01:E37F  16   8   LDA #$E66D
01:E382  16   8   STA $20           ; Store default box offset $E66D.
01:E384  16   8   SEP #$20
01:E386   8   8   JSL $00D859       ; Run the actor update.
01:E38A   8   8   LDA #$38
01:E38C   8   8   STA $16           ; Set the assembly index.
01:E38E   8   8   LDA #$00
01:E390   8   8   JSL $08C690       ; Initialize the selector.
01:E394   8   8   RTL
```

### 01:E395

Check item retention.

```asm
; Source    M   X   Instruction       Interpretation
01:E395   8   8   JSL $00D813       ; Run the shared check.
01:E399   8   8   BCC $01:E39F      ; Carry clear keeps the item.
01:E39B   8   8   JML $00DB4B       ; Otherwise use the alternate removal path.
```

### 01:E39F

Select motion or acquisition.

```asm
; Source    M   X   Instruction       Interpretation
01:E39F   8   8   JSR $E54B         ; Refresh the box offset first.
01:E3A2   8   8   LDX $02           ; Read the physical state.
01:E3A4   8   8   JMP ($E3A7,X)     ; The fourth word selects acquisition.
```

### 01:E3AF

Initialize motion.

```asm
; Source    M   X   Instruction       Interpretation
01:E3AF   8   8   LDX $03
01:E3B1   8   8   BNE $01:E3C4      ; Skip repeated setup.
01:E3B3   8   8   INC $03           ; Mark initialization complete.
01:E3B5   8   8   REP #$20
01:E3B7  16   8   STZ $1A           ; Clear horizontal speed.
01:E3B9  16   8   STZ $1C           ; Clear vertical speed.
01:E3BB  16   8   SEP #$20
01:E3BD   8   8   LDA #$37
01:E3BF   8   8   STA $1E           ; Set the vertical acceleration byte.
01:E3C1   8   8   STZ $1F           ; Clear horizontal acceleration.
01:E3C3   8   8   RTL
```

### 01:E3C4

Transition to falling.

```asm
; Source    M   X   Instruction       Interpretation
01:E3C4   8   8   LDA $2B
01:E3C6   8   8   BIT #$08
01:E3C8   8   8   BNE $01:E3D6      ; Contact bit $08 takes the transition.
01:E3CA   8   8   JSL $00D919       ; Apply the movement helper.
01:E3CE   8   8   JSL $00D859       ; Refresh actor state.
01:E3D2   8   8   LDA $1D
01:E3D4   8   8   BPL $01:E3DF      ; Nonnegative vertical high byte permits the first pickup test.
01:E3D6   8   8   LDA #$02
01:E3D8   8   8   STA $02           ; Choose state two.
01:E3DA   8   8   STZ $1C           ; Clear both vertical speed bytes.
01:E3DC   8   8   STZ $1D
01:E3DE   8   8   RTL
```

### 01:E3DF

Enter the reward from the first physical state.

```asm
; Source    M   X   Instruction       Interpretation
01:E3DF   8   8   JSL $01D386       ; Run shared preparation.
01:E3E3   8   8   JSL $01D40B       ; Check player eligibility.
01:E3E7   8   8   BEQ $01:E3F5      ; Return on zero.
01:E3E9   8   8   LDA #$06
01:E3EB   8   8   STA $02           ; Choose state six.
01:E3ED   8   8   STZ $03           ; Reset its step.
01:E3EF   8   8   STA $1F4F         ; Publish six to the shared acquisition byte.
01:E3F2   8   8   JMP $E463         ; Begin acquisition immediately.
```

### 01:E3F5

Return on a contact miss.

```asm
; Source    M   X   Instruction       Interpretation
01:E3F5   8   8   RTL               ; No acquisition state changed.
```

### 01:E3F6

Test contact while falling and on the first grounded update.

```asm
; Source    M   X   Instruction       Interpretation
01:E3F6   8   8   LDA $2B
01:E3F8   8   8   BIT #$04
01:E3FA   8   8   BEQ $01:E402      ; Skip the floor transition when bit $04 is clear.
01:E3FC   8   8   STZ $2F           ; Clear the secondary field on floor contact.
01:E3FE   8   8   LDA #$04
01:E400   8   8   STA $02           ; Select state four.
01:E402   8   8   JSL $00D919       ; Move before checking the speed limit.
01:E406   8   8   REP #$20
01:E408  16   8   LDA $1C
01:E40A  16   8   CMP #$FB00
01:E40D  16   8   BPL $01:E414      ; Branch on the sign of the comparison against $FB00.
01:E40F  16   8   LDA #$FB00
01:E412  16   8   STA $1C           ; Store the limit on the negative-result path.
01:E414  16   8   SEP #$20
01:E416   8   8   JSL $00D859       ; Refresh the actor.
01:E41A   8   8   JSL $01D386       ; Prepare the contact check.
01:E41E   8   8   JSL $01D40B       ; Apply the common eligibility test.
01:E422   8   8   BEQ $01:E430      ; A miss skips acquisition.
01:E424   8   8   LDA #$06
01:E426   8   8   STA $02           ; Choose state six.
01:E428   8   8   STZ $03           ; Reset its step.
01:E42A   8   8   STA $1F4F         ; Publish the acquisition state.
01:E42D   8   8   JMP $E463         ; Dispatch acquisition now.
```

### 01:E430

Finish the falling update on a miss.

```asm
; Source    M   X   Instruction       Interpretation
01:E430   8   8   JSL $08C673       ; Advance the shared actor service.
01:E434   8   8   RTL
```

### 01:E435

Check floor support.

```asm
; Source    M   X   Instruction       Interpretation
01:E435   8   8   JSL $01D386       ; Run the item helper.
01:E439   8   8   LDA $2B
01:E43B   8   8   BIT #$04
01:E43D   8   8   BNE $01:E448      ; Floor contact permits the grounded test.
01:E43F   8   8   LDA #$02
01:E441   8   8   STA $02           ; Otherwise return to state two.
01:E443   8   8   STZ $1C           ; Clear both vertical speed bytes.
01:E445   8   8   STZ $1D
01:E447   8   8   RTL
```

### 01:E448

Accept a grounded contact.

```asm
; Source    M   X   Instruction       Interpretation
01:E448   8   8   JSL $00D859       ; Refresh before testing.
01:E44C   8   8   JSL $01D40B       ; Check eligibility and overlap.
01:E450   8   8   BEQ $01:E45E      ; Zero skips acquisition.
01:E452   8   8   LDA #$06
01:E454   8   8   STA $02           ; Choose state six.
01:E456   8   8   STZ $03           ; Reset its step.
01:E458   8   8   STA $1F4F         ; Set the shared acquisition byte to six.
01:E45B   8   8   JMP $E463         ; Enter the first step on this update.
```

### 01:E45E

Finish a missed grounded contact.

```asm
; Source    M   X   Instruction       Interpretation
01:E45E   8   8   JSL $08C673       ; Run the noncollection update.
01:E462   8   8   RTL
```

### 01:D40B

Require positive HP, a clear gate and player overlap.

```asm
; Source    M   X   Instruction       Interpretation
01:D40B   8   8   LDA $09FF
01:D40E   8   8   AND #$7F
01:D410   8   8   BEQ $01:D427      ; Zero low-seven-bit HP blocks collection.
01:D412   8   8   LDA $1F1D
01:D415   8   8   BNE $01:D427      ; Nonzero $1F1D also blocks it.
01:D417   8   8   REP #$10
01:D419   8  16   LDX #$09D8        ; Load the full player base $09D8.
01:D41C   8  16   JSL $08D865       ; Test overlap.
01:D420   8  16   SEP #$10          ; Restore byte indexes without losing carry.
01:D422   8   8   BCC $01:D427      ; Clear carry rejects the contact.
01:D424   8   8   LDA #$01          ; Return one on success.
01:D426   8   8   RTL
```

### 01:D427

Reject a heart contact.

```asm
; Source    M   X   Instruction       Interpretation
01:D427   8   8   LDA #$00          ; Zero makes the caller take the miss branch.
01:D429   8   8   RTL
```

### 01:E463

Dispatch four acquisition steps.

```asm
; Source    M   X   Instruction       Interpretation
01:E463   8   8   LDX $03           ; Read an even byte offset.
01:E465   8   8   JMP ($E468,X)     ; Index four bank-$01 words without further scaling.
```

### 01:E470

Record ownership before testing capacity.

```asm
; Source    M   X   Instruction       Interpretation
01:E470   8   8   LDA $09FF
01:E473   8   8   AND #$7F          ; Mask the HP refresh bit.
01:E475   8   8   BEQ $01:E483      ; Zero health retires the item before recording ownership.
01:E477   8   8   LDA $0B           ; Read the placement mask.
01:E479   8   8   TSB $1FD3         ; OR it into the heart bitset even at capacity 32.
01:E47C   8   8   LDA $1FD1
01:E47F   8   8   CMP #$20          ; Compare maximum HP against 32.
01:E481   8   8   BCC $01:E488      ; Start the timed sequence only below the cap.
01:E483   8   8   LDA #$04
01:E485   8   8   STA $01           ; Otherwise select retirement.
01:E487   8   8   RTL
```

### 01:E488

Start acquisition and gate the other actor passes.

```asm
; Source    M   X   Instruction       Interpretation
01:E488   8   8   LDA #$02
01:E48A   8   8   STA $03           ; Choose delay step two.
01:E48C   8   8   LDA #$01
01:E48E   8   8   STA $1F25         ; Set the first of seven consecutive gates.
01:E491   8   8   STA $1F26
01:E494   8   8   STA $1F27
01:E497   8   8   STA $1F28         ; Set the item gate, reread after this actor returns.
01:E49A   8   8   STA $1F29
01:E49D   8   8   STA $1F2A
01:E4A0   8   8   STA $1F2B         ; Set the final gate.
01:E4A3   8   8   STA $09E6         ; Set the separate player byte $09E6.
01:E4A6   8   8   LDA #$80
01:E4A8   8   8   TSB $00           ; Force negative status to remain eligible for gated updates.
01:E4AA   8   8   LDA #$04
01:E4AC   8   8   STA $26           ; Arm the four-update divider before the setup delay.
01:E4AE   8   8   JSL $08DC64       ; Call acquisition setup.
01:E4B2   8   8   LDA #$50
01:E4B4   8   8   STA $27           ; Load 80 subsequent actor calls.
01:E4B6   8   8   LDA #$19
01:E4B8   8   8   JSL $008549       ; Run the shared request service.
01:E4BC   8   8   RTL
```

### 01:E4BD

Reuse the expired delay byte as a grant count.

```asm
; Source    M   X   Instruction       Interpretation
01:E4BD   8   8   DEC $27           ; Decrement once per dispatch.
01:E4BF   8   8   BNE $01:E4C9      ; Wait for zero.
01:E4C1   8   8   LDA #$04
01:E4C3   8   8   STA $03           ; Select step four without running its divider yet.
01:E4C5   8   8   LDA #$02
01:E4C7   8   8   STA $27           ; Two possible grants remain.
01:E4C9   8   8   RTL
```

### 01:E4CA

Grant one capacity point and one current HP every fourth eligible update.

```asm
; Source    M   X   Instruction       Interpretation
01:E4CA   8   8   LDA $09FF
01:E4CD   8   8   AND #$7F
01:E4CF   8   8   BEQ $01:E4FC      ; Zero masked HP schedules release before decrementing the divider.
01:E4D1   8   8   DEC $26           ; Decrement the divider.
01:E4D3   8   8   BNE $01:E500      ; Nonzero skips the grant but still reaches the toggle loop.
01:E4D5   8   8   LDA #$04
01:E4D7   8   8   STA $26           ; Reload four.
01:E4D9   8   8   LDA $1FD1
01:E4DC   8   8   INC A             ; Increment capacity in A.
01:E4DD   8   8   CMP #$20
01:E4DF   8   8   BCC $01:E4E7      ; Below 32 skip the clamp.
01:E4E1   8   8   LDA #$06
01:E4E3   8   8   STA $03           ; At the cap select release even if another grant remains.
01:E4E5   8   8   LDA #$20
01:E4E7   8   8   STA $1FD1         ; Write the new maximum, capped at 32 for normal inputs.
01:E4EA   8   8   INC $09FF         ; Increment current HP on the same update.
01:E4ED   8   8   LDA #$80
01:E4EF   8   8   TSB $09FF         ; Set bit 7 to request refresh.
01:E4F2   8   8   LDA #$15
01:E4F4   8   8   JSL $008549       ; Run the request service once per grant.
01:E4F8   8   8   DEC $27           ; Consume one grant.
01:E4FA   8   8   BNE $01:E500      ; A remaining grant preserves any cap-triggered release selection.
01:E4FC   8   8   LDA #$06
01:E4FE   8   8   STA $03           ; Select release if out of HP or grants.
01:E500   8   8   BRA $01:E52C      ; All paths end in the seven-entry toggle loop.
```

### 01:E502

Lift the gates one update after the last grant.

```asm
; Source    M   X   Instruction       Interpretation
01:E502   8   8   STZ $1F25         ; Start clearing the seven gates.
01:E505   8   8   STZ $1F26
01:E508   8   8   STZ $1F27
01:E50B   8   8   STZ $1F28         ; Later slots can now resume ordinary iteration.
01:E50E   8   8   STZ $1F29
01:E511   8   8   STZ $1F2A
01:E514   8   8   STZ $1F2B         ; Clear the final gate. These stores do not include $09E6.
01:E517   8   8   LDA #$04
01:E519   8   8   STA $01           ; Schedule routine four for a later removal pass.
01:E51B   8   8   LDA #$80
01:E51D   8   8   TRB $00           ; Clear the negative-status override.
01:E51F   8   8   JSL $08DC9C       ; Run the release service.
01:E523   8   8   BRA $01:E53D      ; Restore the affected entries.
```

### 01:E525

Retire the collected item.

```asm
; Source    M   X   Instruction       Interpretation
01:E525   8   8   STZ $1F4F         ; Clear the shared acquisition byte after the release update.
01:E528   8   8   JML $00DB5C       ; Tail-call removal.
```

### 01:E52C

Toggle a flag in seven four-byte entries.

```asm
; Source    M   X   Instruction       Interpretation
01:E52C   8   8   LDX #$18          ; Offsets run from $18 to zero.
01:E52E   8   8   LDA $6003,X
01:E531   8   8   EOR #$04          ; Toggle bit two.
01:E533   8   8   STA $6003,X       ; Update $6003 plus the offset.
01:E536   8   8   DEX
01:E537   8   8   DEX
01:E538   8   8   DEX
01:E539   8   8   DEX
01:E53A   8   8   BPL $01:E52E      ; Continue with stride minus four through zero.
01:E53C   8   8   RTL
```

### 01:E53D

Restore the same seven bytes.

```asm
; Source    M   X   Instruction       Interpretation
01:E53D   8   8   LDX #$18
01:E53F   8   8   LDA #$34
01:E541   8   8   STA $6003,X       ; Write the fixed restoration value.
01:E544   8   8   DEX
01:E545   8   8   DEX
01:E546   8   8   DEX
01:E547   8   8   DEX
01:E548   8   8   BPL $01:E53F      ; Repeat down to offset zero.
01:E54A   8   8   RTL
```

### 01:E54B

Choose an alternate box for a nonzero item flag.

```asm
; Source    M   X   Instruction       Interpretation
01:E54B   8   8   REP #$10          ; Widen X and Y.
01:E54D   8  16   LDA $28
01:E54F   8  16   BEQ $01:E558      ; A zero flag selects the default.
01:E551   8  16   LDX #$E282
01:E554   8  16   STX $20           ; Store alternate offset $E282.
01:E556   8  16   BRA $01:E55D      ; Skip the default store.
```

### 01:E558

Use the default box and restore index width.

```asm
; Source    M   X   Instruction       Interpretation
01:E558   8  16   LDX #$E66D
01:E55B   8  16   STX $20           ; Store $E66D for zero.
01:E55D   8  16   SEP #$10          ; Return with byte indexes on either path.
01:E55F   8   8   RTS
```

## Sources

- `XSharp/Engine/NativeX2HeartTank.cs`
- `XSharp.Tests/X2HeartTankTimingTests.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `docs/parity/native-code/x2/x2-stage-select.md`
- `docs/parity/native-code/x2/x2-checkpoint-loader.md`

## Open questions

- Static review only. No emulator or project tests ran. The managed timing test covers capacities 26, 31 and 32. It does not establish native ownership mask ordering or every gated actor schedule.
- Native step four checks masked HP every invocation. NativeX2HeartTank.cs checks at grant callbacks. An asynchronous HP change between grants needs a separate comparison.
- GameManager.OnPlayerDeath decrements the player life property. LevelTestGameManager overrides it with an empty method. Those methods alone do not establish native countdown, checkpoint override or campaign game-over behavior.
- The review identifies entry to the no-lives mode and its return state. Choices inside $00:EF41, indirect transition effects and exact screen timing remain open. The HP clamp was established for selector two, without assuming a specific selector on every loading frame.
