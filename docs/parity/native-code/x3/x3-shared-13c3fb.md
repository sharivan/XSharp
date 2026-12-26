# X3 — Nine capsule walkouts, controller restoration and the two barrier requests

$13:C3FB (headerless file offset $09C3FB). The 60-visit release delay saves six live bindings and temporarily installs the default map. Each of nine valid stage keys selects duration and held-button records. The script writes the input words after the current player visit. On the terminator it runs the reward callback before restoring the saved bindings. Stages five and six request a barrier through $04:87F6, including when no small effect is free.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Capsule | +$03 | 1 | Even offsets $0C, $0E and $10. | `13:C261`, `13:C3D8`, `13:C412` |
| Capsule | +$34 | 1 | Release delay, predecremented each visit. | `13:C3CF` |
| Capsule | +$3C | 1 | Next script displacement in bytes, advanced three per record. | `13:C3DA`, `13:C406`, `13:C43D` |
| Capsule | +$3D | 1 | Remaining duration initialized to one, then reloaded from each record. | `13:C3DE`, `13:C3FB`, `13:C431` |
| Capsule | +$3E | 2 | Held controller word reused throughout a record. | `13:C436`, `13:C43B`, `13:C44B` |
| WRAM | $7E:FFC0 | 6 | Live controller bindings overwritten only during the walkout. | `13:C3E2`, `13:C3F3`, `13:C429` |
| WRAM | $7F:F008 | 6 | Saved controller bindings. | `13:C3E6`, `13:C425` |
| Low WRAM | $00A8 | 6 | New held, prior held and pressed, three little-endian words. | `13:C445`, `13:C448`, `13:C44D`, `13:C456` |
| Low WRAM | $1FAE | 1 | Stage byte used independently for script and reward directories. | `13:C3FF`, `13:C5BD` |
| Low WRAM | $1FFF | 1 | Barrier request and allocated flags. Normal $80/$40, enhanced $20/$10. | `13:C5EB`, `13:C5F5`, `04:87F6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:C272` | `CF C3` | `13` | `13:C3CF` | `13:C263` | Phase $0C runs the delay. |
| `13:C274` | `FB C3` | `13` | `13:C3FB` | `13:C263` | Phase $0E advances the script. |
| `13:C421` | `BD C5` | `13` | `13:C5BD` | `13:C420` | Resolve a callback from the stage reward. |
| `13:C5EF` | `F6 87 04` | encoded | `04:87F6` | `13:C5EE` | Issue the normal barrier request. |
| `13:C5F9` | `F6 87 04` | encoded | `04:87F6` | `13:C5F8` | Issue the enhanced barrier request. |
| `04:87F7` | `FA 87` | `04` | `04:87FA` | `04:87F6` | Invoke the existing barrier allocator in bank $04. |
| `13:C5C8` | `DB C5` | `13` | `13:C5DB` | `13:C5C5` | Helmet callback for stage seven. |
| `13:C5CA` | `DA C5` | `13` | `13:C5DA` | `13:C5C5` | No extra work on stage eight. |
| `13:C5CC` | `E9 C5` | `13` | `13:C5E9` | `13:C5C5` | Normal barrier on stage five. |
| `13:C5CE` | `DA C5` | `13` | `13:C5DA` | `13:C5C5` | No extra work on stage two. |
| `13:C5D0` | `DA C5` | `13` | `13:C5DA` | `13:C5C5` | No extra work on stage one. |
| `13:C5D2` | `DA C5` | `13` | `13:C5DA` | `13:C5C5` | No extra work on stage three. |
| `13:C5D4` | `F3 C5` | `13` | `13:C5F3` | `13:C5C5` | Enhanced barrier on stage six. |
| `13:C5D6` | `DA C5` | `13` | `13:C5DA` | `13:C5C5` | No extra work on stage four. |
| `13:C5D8` | `DA C5` | `13` | `13:C5DA` | `13:C5C5` | No extra work on stage ten. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E0E3` | `0360E3` | `13:C3EF` | 6 | 1 | 1 | 6 | Default button mapping copied in reverse order. |
| `06:CD0A` | `034D0A` | `13:C402` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 1. Stage 1 walkout displacement. |
| `06:CCFB` | `034CFB` | `13:C5C0` | 1 | 1 | 1 | 1 | Operand `06:CCFA`, first byte index 1. Stage 1 reward key. |
| `06:CD64` | `034D64` | `13:C409` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 91. Stage 1 terminator. |
| `06:CD5B` | `034D5B` | `13:C409`, `13:C433`, `13:C438` | 3 | 3 | 1 + 1 + 1 | 9 | Operand `06:CD09`, first byte index 82. Stage 1 duration and held records. |
| `06:CD0B` | `034D0B` | `13:C402` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 2. Stage 2 walkout displacement. |
| `06:CCFC` | `034CFC` | `13:C5C0` | 1 | 1 | 1 | 1 | Operand `06:CCFA`, first byte index 2. Stage 2 reward key. |
| `06:CD3A` | `034D3A` | `13:C409` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 49. Stage 2 terminator. |
| `06:CD1F` | `034D1F` | `13:C409`, `13:C433`, `13:C438` | 9 | 3 | 1 + 1 + 1 | 27 | Operand `06:CD09`, first byte index 22. Stage 2 duration and held records. |
| `06:CD0C` | `034D0C` | `13:C402` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 3. Stage 3 walkout displacement. |
| `06:CCFD` | `034CFD` | `13:C5C0` | 1 | 1 | 1 | 1 | Operand `06:CCFA`, first byte index 3. Stage 3 reward key. |
| `06:CD8A` | `034D8A` | `13:C409` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 129. Stage 3 terminator. |
| `06:CD7B` | `034D7B` | `13:C409`, `13:C433`, `13:C438` | 5 | 3 | 1 + 1 + 1 | 15 | Operand `06:CD09`, first byte index 114. Stage 3 duration and held records. |
| `06:CD0D` | `034D0D` | `13:C402` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 4. Stage 4 walkout displacement. |
| `06:CCFE` | `034CFE` | `13:C5C0` | 1 | 1 | 1 | 1 | Operand `06:CCFA`, first byte index 4. Stage 4 reward key. |
| `06:CD7A` | `034D7A` | `13:C409` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 113. Stage 4 terminator. |
| `06:CD65` | `034D65` | `13:C409`, `13:C433`, `13:C438` | 7 | 3 | 1 + 1 + 1 | 21 | Operand `06:CD09`, first byte index 92. Stage 4 duration and held records. |
| `06:CD0E` | `034D0E` | `13:C402` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 5. Stage 5 walkout displacement. |
| `06:CCFF` | `034CFF` | `13:C5C0` | 1 | 1 | 1 | 1 | Operand `06:CCFA`, first byte index 5. Stage 5 reward key. |
| `06:CD5A` | `034D5A` | `13:C409` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 81. Stage 5 terminator. |
| `06:CD51` | `034D51` | `13:C409`, `13:C433`, `13:C438` | 3 | 3 | 1 + 1 + 1 | 9 | Operand `06:CD09`, first byte index 72. Stage 5 duration and held records. |
| `06:CD0F` | `034D0F` | `13:C402` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 6. Stage 6 walkout displacement. |
| `06:CD00` | `034D00` | `13:C5C0` | 1 | 1 | 1 | 1 | Operand `06:CCFA`, first byte index 6. Stage 6 reward key. |
| `06:CD94` | `034D94` | `13:C409` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 139. Stage 6 terminator. |
| `06:CD8B` | `034D8B` | `13:C409`, `13:C433`, `13:C438` | 3 | 3 | 1 + 1 + 1 | 9 | Operand `06:CD09`, first byte index 130. Stage 6 duration and held records. |
| `06:CD10` | `034D10` | `13:C402` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 7. Stage 7 walkout displacement. |
| `06:CD01` | `034D01` | `13:C5C0` | 1 | 1 | 1 | 1 | Operand `06:CCFA`, first byte index 7. Stage 7 reward key. |
| `06:CD1E` | `034D1E` | `13:C409` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 21. Stage 7 terminator. |
| `06:CD15` | `034D15` | `13:C409`, `13:C433`, `13:C438` | 3 | 3 | 1 + 1 + 1 | 9 | Operand `06:CD09`, first byte index 12. Stage 7 duration and held records. |
| `06:CD11` | `034D11` | `13:C402` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 8. Stage 8 walkout displacement. |
| `06:CD02` | `034D02` | `13:C5C0` | 1 | 1 | 1 | 1 | Operand `06:CCFA`, first byte index 8. Stage 8 reward key. |
| `06:CD50` | `034D50` | `13:C409` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 71. Stage 8 terminator. |
| `06:CD3B` | `034D3B` | `13:C409`, `13:C433`, `13:C438` | 7 | 3 | 1 + 1 + 1 | 21 | Operand `06:CD09`, first byte index 50. Stage 8 duration and held records. |
| `06:CD13` | `034D13` | `13:C402` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 10. Stage 10 walkout displacement. |
| `06:CD04` | `034D04` | `13:C5C0` | 1 | 1 | 1 | 1 | Operand `06:CCFA`, first byte index 10. Stage 10 reward key. |
| `06:CD9E` | `034D9E` | `13:C409` | 1 | 1 | 1 | 1 | Operand `06:CD09`, first byte index 149. Stage 10 terminator. |
| `06:CD95` | `034D95` | `13:C409`, `13:C433`, `13:C438` | 3 | 3 | 1 + 1 + 1 | 9 | Operand `06:CD09`, first byte index 140. Stage 10 duration and held records. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 13:C261

D=$0D18 for the capsule, DBR=$06, M8/X8. Walkout phases share the acquisition dispatch.

```asm
; Source    M   X   Instruction       Interpretation
13:C261   8   8   LDX $03           ; The phase byte is a displacement.
13:C263   8   8   JMP ($C266,X)     ; Tail jump through the program-bank table. No further arithmetic on X.
```

### 13:C3CF

Release delay, binding backup and temporary defaults. Both loops run in descending index order.

```asm
; Source    M   X   Instruction       Interpretation
13:C3CF   8   8   DEC $34           ; Predecrement the 60-visit timer.
13:C3D1   8   8   BNE $13:C3FA
13:C3D3   8   8   STZ $0A08         ; Remove the hurt gate.
13:C3D6   8   8   LDA #$0E
13:C3D8   8   8   STA $03           ; Switch to the walkout state.
13:C3DA   8   8   STZ $3C           ; The initial script displacement is zero.
13:C3DC   8   8   LDA #$01
13:C3DE   8   8   STA $3D           ; Set remaining to one so the next call immediately loads the first record.
13:C3E0   8   8   LDX #$05
13:C3E2   8   8   LDA $7EFFC0,X     ; Read active bindings from $7E:FFC5 down to $7E:FFC0.
13:C3E6   8   8   STA $7FF008,X     ; Back up those values to $7F:F00D down to $7F:F008.
13:C3EA   8   8   DEX
13:C3EB   8   8   BPL $13:C3E2
13:C3ED   8   8   LDX #$05
13:C3EF   8   8   LDA $06E0E3,X     ; Read the six absolute-long ROM bytes.
13:C3F3   8   8   STA $7EFFC0,X     ; Install the default map for the following player visits.
13:C3F7   8   8   DEX
13:C3F8   8   8   BPL $13:C3EF      ; DEX makes N=1 after index zero, terminating this loop.
13:C3FA   8   8   RTS
```

### 13:C3FB

Consume a duration or find the next record. An $FF duration runs the callback and restores controls immediately.

```asm
; Source    M   X   Instruction       Interpretation
13:C3FB   8   8   DEC $3D           ; Remaining counts the load visit. Nonzero after decrement reuses the held word at +$3E.
13:C3FD   8   8   BNE $13:C443
13:C3FF   8   8   LDX $1FAE         ; The stage byte selects a displacement from $06:CD09.
13:C402   8   8   LDA $CD09,X
13:C405   8   8   CLC               ; Clear carry for an eight-bit addition. The reviewed record offsets fit without wrapping.
13:C406   8   8   ADC $3C
13:C408   8   8   TAX
13:C409   8   8   LDA $CD09,X       ; Read the next duration from the same base plus the computed byte index.
13:C40C   8   8   CMP #$FF          ; Only $FF is a terminator on this path.
13:C40E   8   8   BNE $13:C431
13:C410   8   8   LDA #$10
13:C412   8   8   STA $03           ; The next dispatch will see phase $10.
13:C414   8   8   DEC $1F63         ; Decrement three counters around a second clear of $0A08.
13:C417   8   8   DEC $1F45
13:C41A   8   8   STZ $0A08
13:C41D   8   8   DEC $1F4F
13:C420   8   8   JSR $C5BD         ; Run the stage callback before the saved mapping is restored.
13:C423   8   8   LDX #$05
13:C425   8   8   LDA $7FF008,X     ; Restore six saved bytes, descending from index five.
13:C429   8   8   STA $7EFFC0,X
13:C42D   8   8   DEX
13:C42E   8   8   BPL $13:C425
13:C430   8   8   RTS               ; No held or edge update through $13:C443 on the terminator.
```

### 13:C431

The held word is little endian. Only the input operations widen A. X and Y stay in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
13:C431   8   8   STA $3D           ; Accept this duration for the new record.
13:C433   8   8   LDA $CD0A,X       ; Fetch low and high held bytes immediately after the duration.
13:C436   8   8   STA $3E
13:C438   8   8   LDA $CD0B,X
13:C43B   8   8   STA $3F
13:C43D   8   8   INC $3C           ; Advance the byte displacement by three.
13:C43F   8   8   INC $3C
13:C441   8   8   INC $3C
13:C443   8   8   REP #$20          ; Widen A.
13:C445  16   8   LDA $00A8
13:C448  16   8   STA $00AA         ; Save old $00A8 at $00AA.
13:C44B  16   8   LDA $3E
13:C44D  16   8   STA $00A8         ; Write new held state to $00A8.
13:C450  16   8   EOR $00AA         ; XOR with the previous held word and mask with new held. Only rising edges remain.
13:C453  16   8   AND $00A8
13:C456  16   8   STA $00AC         ; Store the pressed word at $00AC.
13:C459  16   8   SEP #$20          ; Return to byte A.
13:C45B   8   8   RTS
```

### 13:C5BD

The reward key is distinct from the script displacement.

```asm
; Source    M   X   Instruction       Interpretation
13:C5BD   8   8   LDX $1FAE
13:C5C0   8   8   LDA $CCFA,X       ; Read the stage reward key from the DBR $06 table.
13:C5C3   8   8   ASL A             ; Double the key for a short pointer table.
13:C5C4   8   8   TAX
13:C5C5   8   8   JMP ($C5C8,X)     ; Jump in bank $13. Stage seven re-enters the helmet path documented separately.
```

### 13:C5DA

Keys 1, 3, 4, 5, 7 and 8 have no additional work.

```asm
; Source    M   X   Instruction       Interpretation
13:C5DA   8   8   RTS               ; Return to $13:C423 to restore the bindings.
```

### 13:C5E9

Stage five, reward key two.

```asm
; Source    M   X   Instruction       Interpretation
13:C5E9   8   8   LDA #$80
13:C5EB   8   8   TSB $1FFF         ; Set normal barrier request $80.
13:C5EE   8   8   JSL $0487F6       ; Enter the long-call bridge in the player bank.
13:C5F2   8   8   RTS
```

### 13:C5F3

Stage six, reward key six.

```asm
; Source    M   X   Instruction       Interpretation
13:C5F3   8   8   LDA #$20
13:C5F5   8   8   TSB $1FFF         ; Set enhanced barrier request $20.
13:C5F8   8   8   JSL $0487F6       ; Call the same bridge.
13:C5FC   8   8   RTS
```

### 04:87F6

Keep the capsule direct page across the bridge. The allocator uses absolute and indexed addressing here.

```asm
; Source    M   X   Instruction       Interpretation
04:87F6   8   8   JSR $87FA         ; The short helper prefers the normal request. Successful allocation sets $40 or $10 in addition to the request.
04:87F9   8   8   RTL               ; RTL to the stage callback with byte widths, even after an unsuccessful slot search.
```

## Sources

- `docs/parity/native-code/x3/x3-capsule.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-04a81c.md`
- `docs/parity/native-code/x3/x3-armor-shield.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/parity/armor-capsules.md`
- `docs/parity/x3-capsule-overlay-source.json`
- `XSharp/Engine/Players/X3ArmorCapsuleAcquisitionControl.cs`
- `XSharp/Engine/Players/X3BodyBarrierControl.cs`
- `XSharp/Engine/Entities/Objects/ArmorCapsule.cs`
- `XSharp/Engine/Entities/PlayerBodyBarrier.cs`

## Open questions

- Regression. test_x3_player_requests.py executes the phase dispatcher and validates all 43 script records and nine terminators against the existing overlay extraction. Stages 1 through 8 then 10 hold input for 64, 248, 208, 272, 80, 64, 96, 410 and 64 visits. The isolated control also runs $00:E49E after every supplied word to check the binding conversion. The full stage 6 fixture uses scheduler order, with the player consuming the prior input.
- In that fixture t0 requests the player pose. Release phase $0C expires at t60 and the default bindings survive through t124. The first 16 neutral visits are t61 through t76. The script requests Right at t77 and the player receives the edge at t78. Mapped Right lasts through t109. X stays at 1344+119/256 through t78, advances one pixel at t79, and reaches 1385+47/256 by t109. At t125 the reward callback runs before the six custom bytes are restored.
- Stages five and six select normal and enhanced barrier requests. Isolated $13:C420 trials with zero or eleven occupied headers allocate type four at $0B48 or $0CA8 and leave $1FFF=$C0 or $30. Twelve occupied header words leave $80 or $20 pending. An explicit second allocator invocation after freeing a record succeeds. One further invocation clears the pending bits without allocating again. This is a controlled retry, with no timing claim for a future gameplay call.
- X3ArmorCapsuleAcquisitionControl and ArmorCapsule already implement the release delay and forced inputs. The host reports completion after the script. PlayerBodyBarrier.RecoverBodyBarrier checks the general entity limit at hurt recovery. I found no corresponding barrier allocation in ArmorCapsule.ApplyAcquisition at script completion. Compare the stage callbacks and the twelve-header pool explicitly. The stage seven override remains covered by x3-shared-04a81c. No X1 or X2 capsule is assigned this X3 reward layout.
