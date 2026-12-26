# X1 — Player shot command selection between weapon admission and slot activation

The only two direct JSR sites found in bank $81 call this routine after publishing actor ID plus one but before claiming a slot. It reads the player weapon selector and pending request independently of the actor ID. Buster requests two and eight directly select four and two. Otherwise a byte table uses the selector plus one only for request four. Its sole negative entry suppresses ordinary Fire Wave submission. Both callers then make an independent bit-six test for $17. Every decision here is CPU-side. The queue append and the later activation test are separate.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D = $0BA8 | +$33 | 1 | Raw even selector, zero for Buster. This byte already includes the pair stride and is read again after mapping. | `81:9FFD`, `81:A01D`, `81:94CE`, `81:951A` |
| Player D = $0BA8 | +$34 | 1 | High byte included by the earlier word-index energy lookup at +$33. The command service itself reads only the selector low byte. | `81:94D4` |
| Player D = $0BA8 | +$59 | 1 | Pending request. Zero selector uses special direct cases two and eight. Four selects the alternate entry of every table pair. | `81:98A2`, `81:94A5`, `81:94F3`, `81:A001`, `81:A015`, `81:93E0`, `81:94A2` |
| Player D = $0BA8 | +$87 | 1 | Bit six is set at the warmup threshold, then cleared before an independent $17 request on release or when consumed after command selection. | `81:986D`, `81:9888`, `81:93D2`, `81:93D8`, `81:9464`, `81:946A` |
| Player D = $0BA8 | +$37 | 1 | Held input, with bit six selecting continued charge. | `81:9840`, `81:984F`, `81:9880` |
| Player D = $0BA8 | +$3B | 1 | New button bits. Bit six can enter either firing helper even when the pending request is zero. | `81:8429`, `81:89C5` |
| Player D = $0BA8 | +$57 | 1 | Charge counter, tested at 150 after decrement, 80 before decrement and one after decrement. | `81:984C`, `81:985F`, `81:9861`, `81:98AE`, `81:98B2`, `81:98C7` |
| Player D = $0BA8 | +$58 | 1 | Charge phase offset zero, two or four. | `81:9835`, `81:9848`, `81:9869`, `81:98A4` |
| Player D = $0BA8 | +$5B | 1 | Release level. The byte lookup yields a request, distinct from the final command. | `81:9877`, `81:989B`, `81:989D`, `81:98CE` |
| Player D = $0BA8 | +$7D | 1 | Charged ownership. Nonzero blocks mapping requests above one and gates the charge controller. | `81:97C8`, `81:94AD`, `81:93BC`, `81:944E` |
| Player D = $0BA8 | +$35 | 1 | Active weapon count. A successful local activation increments it after the optional command writes. | `81:93AB`, `81:943D`, `81:93E6`, `81:9476` |
| Player D = $0BA8 | +$67 | 1 | Quota. The unsigned comparison rejects equality. | `81:93AD`, `81:943F` |
| Player D = $0BA8 | +$3D | 1 | A nonzero byte suppresses local activation after mapping and both command opportunities. | `81:93E2`, `81:9472` |
| Player D = $0BA8 | +$02 | 1 | Action offset. The highlighted gate examples are four and $20. The release filter checks the same byte. | `81:829C`, `81:98D5` |
| Player D = $0BA8 | +$50 | 1 | Firing pose delay, written only when the actor-indexed pose gate permits it. | `81:93FE`, `81:948E` |
| Weapon record $1228 + $40 * i | +$00 | 2 | Status and phase word. A free candidate has both zero. The first byte stays unclaimed through the command call. | `82:8343`, `81:93E8`, `81:9478` |
| Weapon record $1228 + $40 * i | +$0A | 1 | Candidate ID stored before admission returns and independent from the selector used to choose a command. | `81:94BC`, `81:94CB`, `81:952C`, `81:952F` |
| Weapon record $1228 + $40 * i | +$0B | 1 | Variant cleared at local activation through the preserved slot address. | `81:93EB`, `81:947B` |
| Weapon record $1228 + $40 * i | +$3C | 1 | Pose offset doubled by each caller, with the extra marker contribution only on the variable path. | `81:941E`, `81:9496` |
| WRAM | $1F0D | 1 | One-based marker published before calling the selector. It suppresses a second attempt even if the first misses the final local gate. | `80:D21C`, `81:93B1`, `81:93CC`, `81:9443`, `81:945E` |
| WRAM | $1F85 + selector | 2 | Packed special energy. Base and optional additional costs are committed before the command call. | `81:94D6`, `81:94ED`, `81:950F` |
| WRAM | $1F99 | 1 | Bit one permits charging a nonzero selector and enables the last held-charge level. | `81:97D0`, `81:98BC` |
| WRAM | $0B72 | 32 | Sixteen pairs of command then auxiliary byte. Both firing routes supply zero for the auxiliary byte. | `80:88D9`, `80:88DD` |
| WRAM | $0BA3 | 1 | Queue write offset, advanced by two with mask $1E. Starting at $1E and appending twice writes offsets $1E and zero and leaves two. | `80:88D6`, `80:88E3`, `80:88E5` |
| ROM DB $86 | $BA71 | 5 | Release levels zero to four select requests zero, four, eight, two and one respectively. | `81:989F` |
| ROM DB $86 | $BA76 | 5 | Base actor ID by request shifted right once. For the known request domain the bytes are 0, 1, 2, 2, 3 at offsets zero through four. | `81:94B9` |
| ROM DB $86 | $BB0E | 18 | CPU command pairs in hex for ordinary and request-four paths by selector. $00 gives 01/05, $02 gives 60/02, $04 gives 66/2A, $06 gives 65/2A, $08 gives FF/61, $0A gives 63/02, $0C gives 68/68, $0E gives 62/02, $10 gives 01/02. FF suppresses enqueue. Zero-selector requests two and eight bypass this lookup. | `81:A017`, `81:A01D`, `81:A020`, `81:A023` |
| ROM DB $86 | $BB1F | 25 | The last byte of the preceding pair lookup is also the base of the pose lookup. The latter uses actor ID plus one, so index zero is skipped here. Its zero entries within indexes 1 through 24 are $12, $13 and $15. | `81:93F7`, `81:9487` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D22D` | `2E 81 81` | encoded | `81:812E` | `80:D22C` | Establish the player direct page for firing and charge processing. |
| `81:819A` | `9E 81` | `81` | `81:819E` | `81:8162` | Player phase offset $00 selects the word in bank $81. |
| `81:819C` | `58 82` | `81` | `81:8258` | `81:8162` | Player phase offset $02 selects the word in bank $81. |
| `81:8291` | `C8 97` | `81` | `81:97C8` | `81:8290` | Prepare or clear the pending release request before action dispatch. |
| `81:82A5` | `03 84` | `81` | `81:8403` | `81:829E` | Player action offset four selects the variable-pose example. |
| `81:82C1` | `A0 89` | `81` | `81:89A0` | `81:829E` | Player action offset $20 selects the fixed-pose example. |
| `81:8408` | `0C 84` | `81` | `81:840C` | `81:8405` | Action four substep offset $00 selects the word in bank $81. |
| `81:840A` | `25 84` | `81` | `81:8425` | `81:8405` | Action four substep offset $02 selects the word in bank $81. |
| `81:8432` | `A8 93` | `81` | `81:93A8` | `81:8431` | One actual entry into the first caller. |
| `81:89CE` | `2B 94` | `81` | `81:942B` | `81:89CD` | One actual entry into the second caller. |
| `81:93C1` | `3E 83 82` | encoded | `82:833E` | `81:93C0` | First caller uses the eight-slot allocator. |
| `81:93C7` | `A5 94` | `81` | `81:94A5` | `81:93C6` | Admission and energy handling for the variable-pose route. |
| `81:93D0` | `FA 9F` | `81` | `81:9FFA` | `81:93CF` | Variable-pose caller, returning at $81:93D2. |
| `81:93DD` | `CD 88 80` | encoded | `80:88CD` | `81:93DC` | Independent optional second append, now with word indices. |
| `81:93EF` | `3D 9D` | `81` | `81:9D3D` | `81:93EE` | Conditional buster supplement after activation. |
| `81:9453` | `3E 83 82` | encoded | `82:833E` | `81:9452` | Second caller uses the same eight weapon slots. |
| `81:9459` | `A5 94` | `81` | `81:94A5` | `81:9458` | Admission and energy handling for the fixed-pose route. |
| `81:9462` | `FA 9F` | `81` | `81:9FFA` | `81:9461` | Fixed-pose caller, returning at $81:9464. |
| `81:946F` | `CD 88 80` | encoded | `80:88CD` | `81:946E` | Independent optional second append on the fixed route. |
| `81:947F` | `3D 9D` | `81` | `81:9D3D` | `81:947E` | Optional buster supplement after activation. |
| `81:97EF` | `CD 88 80` | encoded | `80:88CD` | `81:97EE` | Independent charge cancellation request. |
| `81:983A` | `40 98` | `81` | `81:9840` | `81:9837` | Charge phase offset $00 selects the word in bank $81. |
| `81:983C` | `4F 98` | `81` | `81:984F` | `81:9837` | Charge phase offset $02 selects the word in bank $81. |
| `81:983E` | `80 98` | `81` | `81:9880` | `81:9837` | Charge phase offset $04 selects the word in bank $81. |
| `81:9872` | `CD 88 80` | encoded | `80:88CD` | `81:9871` | Separate charge-start command. |
| `81:987E` | `34 9E` | `81` | `81:9E34` | `81:987D` | Allocate the associated record without changing the published level. |
| `81:988D` | `CD 88 80` | encoded | `80:88CD` | `81:988C` | Charge release command, independent of the later selector. |
| `81:9891` | `D5 98` | `81` | `81:98D5` | `81:9890` | Player state exclusion test. |
| `81:9D4A` | `3E 83 82` | encoded | `82:833E` | `81:9D49` | Optional second search, with indices already wide. |
| `81:9E35` | `ED 82 82` | encoded | `82:82ED` | `81:9E34` | Search a separate pool for a charge record. |
| `81:A026` | `CD 88 80` | encoded | `80:88CD` | `81:A025` | Queue one optional two-byte CPU command with byte indices. |
| `81:C31A` | `A2 88 80` | encoded | `80:88A2` | `81:C319` | Spatial producer, shown to distinguish the adjacent zero-auxiliary path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:801B

Normal CPU bank setup.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; Load $86 in byte mode.
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Pop into DB. The later selectors use absolute operands in this data bank, separately from program bank $81.
```

### 80:88A2

Adjacent spatial entry for comparison only.

```asm
; Source    M   X   Instruction       Interpretation
80:88A2   8   8   PHX
80:88A3   8   8   PHY
80:88A4   8   8   PHP
80:88A5   8   8   REP #$20          ; This entry uses word arithmetic before joining the same producer.
80:88A7  16   8   SEP #$10
80:88A9  16   8   PHA
80:88AA  16   8   LDA $05
80:88AC  16   8   SEC
80:88AD  16   8   SBC $0BAD         ; Take the caller X coordinate minus player X.
80:88B0  16   8   BPL $80:88C0      ; Nonnegative differences branch to the positive clamp.
80:88B2  16   8   LSR A
80:88B3  16   8   ORA #$8000        ; Reconstruct the sign after halving a negative word.
80:88B6  16   8   CMP #$FF81
80:88B9  16   8   BPL $80:88C9
80:88BB  16   8   LDA #$FF81        ; Clamp the lower extreme to minus 127.
80:88BE  16   8   BRA $80:88C9      ; Join with the computed auxiliary byte.
```

### 80:88C0

Spatial entry continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:88C0  16   8   LSR A
80:88C1  16   8   CMP #$007F
80:88C4  16   8   BMI $80:88C9      ; Keep a halved value below 127.
80:88C6  16   8   LDA #$007F        ; Otherwise clamp to 127.
80:88C9  16   8   TAY               ; Supply its low byte through Y and recover the saved command word.
80:88CA  16   8   PLA
80:88CB  16   8   BRA $80:88D4      ; Skip the zero-argument prologue at $88CD.
```

### 80:88CD

Zero-auxiliary long entry.

```asm
; Source    M   X   Instruction       Interpretation
80:88CD   8   8   PHX               ; Save X and Y using the actual caller width. The selector calls with byte indices, while the later independent $17 requests call with word indices.
80:88CE   8   8   PHY
80:88CF   8   8   PHP               ; Preserve status including carry and widths.
80:88D0   8   8   SEP #$10
80:88D2   8   8   LDY #$00          ; Force a zero auxiliary byte. This route does not read position.
```

### 80:88D4

Common two-byte producer.

```asm
; Source    M   X   Instruction       Interpretation
80:88D4   8   8   SEP #$31          ; Set byte widths and carry after saving the incoming status.
80:88D6   8   8   LDX $0BA3         ; Read the write offset, assumed even and below 32.
80:88D9   8   8   STA $0B72,X       ; Store the command before changing A.
80:88DC   8   8   TYA
80:88DD   8   8   STA $0B73,X       ; Write the auxiliary byte next.
80:88E0   8   8   INX               ; Advance X twice.
80:88E1   8   8   INX
80:88E2   8   8   TXA
80:88E3   8   8   AND #$1E          ; Mask to an even byte offset in [0,30], wrapping 30 to zero.
80:88E5   8   8   STA $0BA3         ; Publish the new tail after both payload bytes. No read-offset check occurs here.
80:88E8   8   8   PLP               ; Restore the saved carry and widths. A still contains the new tail.
```

### 80:88E9

Command return, shown for the shared selector.

```asm
; Source    M   X   Instruction       Interpretation
80:88E9   8   8   PLY               ; Restore Y then X. The $17 calls restore word indices here using their matching stack widths.
80:88EA   8   8   PLX
80:88EB   8   8   RTL               ; Long return. The caller sees its original carry, with N and Z from the final pull.
```

### 80:D21A

Main update, clear the one-pass marker.

```asm
; Source    M   X   Instruction       Interpretation
80:D21A   8   8   SEP #$20          ; Use byte A.
80:D21C   8   8   STZ $1F0D         ; Clear $1F0D before the player call.
80:D21F   8   8   LDX $1F15
80:D222   8   8   BEQ $80:D229      ; Select the preliminary actor path.
80:D224   8   8   JSR $D2C1
80:D227   8   8   BRA $80:D22C      ; Both routes join the same player update.
```

### 80:D229

Main player call.

```asm
; Source    M   X   Instruction       Interpretation
80:D229   8   8   JSR $D2B3
80:D22C   8   8   JSL $81812E       ; Enter the player handler through a real bank-$81 long call.
80:D230   8   8   STZ $0BD4         ; Clear $0BD4 after that service.
```

### 81:812E

Player update before phase processing.

```asm
; Source    M   X   Instruction       Interpretation
81:812E   8   8   PHP
81:812F   8   8   PHD               ; Preserve the previous direct page.
81:8130   8   8   SEP #$30          ; Force both A and indices to byte width.
81:8132   8   8   PEA $0BA8         ; Push the player base $0BA8.
81:8135   8   8   PLD               ; Load D from the stack.
81:8136   8   8   JSL $849ACD
81:813A   8   8   STA $65
81:813C   8   8   LDA $2B
81:813E   8   8   ORA $2C
81:8140   8   8   STA $5E
81:8142   8   8   LDA $1F0C
81:8145   8   8   ORA $30
81:8147   8   8   ORA $89
81:8149   8   8   STA $8A
81:814B   8   8   JSR $9AC2
81:814E   8   8   JSR $9B23
81:8151   8   8   JSR $9FD7
81:8154   8   8   LDA $02
81:8156   8   8   CMP #$40
81:8158   8   8   BNE $81:815C
81:815A   8   8   STZ $37
81:815C   8   8   LDA $8C
81:815E   8   8   TSB $37
81:8160   8   8   LDX $01
81:8162   8   8   JSR ($819A,X)     ; Call the player phase with that direct page.
```

### 81:8258

Player phase two precondition.

```asm
; Source    M   X   Instruction       Interpretation
81:8258   8   8   LDA $1F23
81:825B   8   8   BEQ $81:826C      ; Multiple status paths continue at $826C.
81:825D   8   8   BMI $81:826C
81:825F   8   8   LDA $02
81:8261   8   8   CMP #$1A
81:8263   8   8   BEQ $81:826C
81:8265   8   8   LDA $27
81:8267   8   8   BEQ $81:826C
81:8269   8   8   JMP $96DC         ; A positive global value outside the two local exceptions diverts from normal control.
```

### 81:826C

Charge processing precedes action selection.

```asm
; Source    M   X   Instruction       Interpretation
81:826C   8   8   LDA $6B
81:826E   8   8   BEQ $81:8287      ; Skip the local timer when already zero.
81:8270   8   8   LDA $0B9C
81:8273   8   8   AND #$01
81:8275   8   8   STA $0E
81:8277   8   8   LDA $02
81:8279   8   8   CMP #$18
81:827B   8   8   BEQ $81:8287
81:827D   8   8   DEC $6B
81:827F   8   8   BNE $81:8287
81:8281   8   8   LDA #$01
81:8283   8   8   STA $0E
81:8285   8   8   STZ $30
81:8287   8   8   LDA $56
81:8289   8   8   BEQ $81:828D
81:828B   8   8   DEC $56           ; Decrement the second timer if active.
81:828D   8   8   JSR $A058
81:8290   8   8   JSR $97C8         ; Run the charge controller before choosing the player movement action.
81:8293   8   8   JSR $9712
81:8296   8   8   JSR $9789
81:8299   8   8   JSR $9A66
81:829C   8   8   LDX $02           ; Load a byte offset from +$02.
81:829E   8   8   JMP ($82A1,X)     ; Two relevant dispatch entries below lead to distinct pose helpers.
```

### 81:8403

Action four substeps.

```asm
; Source    M   X   Instruction       Interpretation
81:8403   8   8   LDX $03
81:8405   8   8   JMP ($8408,X)     ; Both steps can reach the same fire gate.
```

### 81:840C

First action-four visit.

```asm
; Source    M   X   Instruction       Interpretation
81:840C   8   8   LDA #$02
81:840E   8   8   STA $03           ; Advance to step two before the initial pose request.
81:8410   8   8   REP #$20
81:8412  16   8   LDA #$0178
81:8415  16   8   STA $5C
81:8417  16   8   SEP #$20
81:8419   8   8   JSR $992A
81:841C   8   8   LDA #$09
81:841E   8   8   CLC
81:841F   8   8   ADC $6F
81:8421   8   8   JSL $848F07       ; Select the pose and fall into the fire gate.
```

### 81:8425

Variable-pose fire gate.

```asm
; Source    M   X   Instruction       Interpretation
81:8425   8   8   LDA $59
81:8427   8   8   BNE $81:842F      ; A pending request bypasses the button test.
81:8429   8   8   LDA $3B
81:842B   8   8   BIT #$40
81:842D   8   8   BEQ $81:8434      ; Without a request require input bit six.
81:842F   8   8   LDA #$09
81:8431   8   8   JSR $93A8         ; Use argument nine. Continue with ordinary player logic after the helper.
```

### 81:8434

Resume action four.

```asm
; Source    M   X   Instruction       Interpretation
81:8434   8   8   LDA $3B           ; Reload the input byte whether the firing helper ran or not.
81:8436   8   8   BIT #$80
```

### 81:89A0

Action $20 setup.

```asm
; Source    M   X   Instruction       Interpretation
81:89A0   8   8   LDX $03
81:89A2   8   8   BNE $81:89C1      ; Any latched visit reaches the same firing gate.
81:89A4   8   8   INC $03
81:89A6   8   8   REP #$20
81:89A8  16   8   LDA #$0178
81:89AB  16   8   STA $5C
81:89AD  16   8   LDA #$A552
81:89B0  16   8   STA $20
81:89B2  16   8   SEP #$20
81:89B4   8   8   LDA #$08
81:89B6   8   8   STA $4E           ; Initialize the delay to eight.
81:89B8   8   8   LDA #$16
81:89BA   8   8   CLC
81:89BB   8   8   ADC $6F
81:89BD   8   8   JSL $848F07       ; Select the recovery pose before testing the pending request.
```

### 81:89C1

Fixed-pose fire gate.

```asm
; Source    M   X   Instruction       Interpretation
81:89C1   8   8   LDA $59
81:89C3   8   8   BNE $81:89CB      ; A pending request bypasses the button test.
81:89C5   8   8   LDA $3B
81:89C7   8   8   BIT #$40
81:89C9   8   8   BEQ $81:89D0      ; Without a request require input bit six.
81:89CB   8   8   LDA #$16
81:89CD   8   8   JSR $942B         ; Use argument $16. The timer continues whether or not a shot is admitted.
```

### 81:89D0

Resume action $20.

```asm
; Source    M   X   Instruction       Interpretation
81:89D0   8   8   DEC $4E           ; Decrement the local timer independently of admission.
```

### 81:93A8

Variable-pose firing helper, before slot admission.

```asm
; Source    M   X   Instruction       Interpretation
81:93A8   8   8   STA $0000         ; Save the pose argument.
81:93AB   8   8   LDA $35
81:93AD   8   8   CMP $67
81:93AF   8   8   BCS $81:9426      ; Reject when the active count is at least the quota.
81:93B1   8   8   LDA $1F0D
81:93B4   8   8   BNE $81:9426      ; Reject a prior one-based marker in this pass.
81:93B6   8   8   LDA $33
81:93B8   8   8   CMP #$08
81:93BA   8   8   BNE $81:93C0      ; Only selector eight checks ownership this early.
81:93BC   8   8   LDA $7D
81:93BE   8   8   BNE $81:9426
81:93C0   8   8   JSL $82833E       ; Search for a free weapon slot. Both exits return word indices.
```

### 81:93C4

First confirmed caller.

```asm
; Source    M   X   Instruction       Interpretation
81:93C4   8  16   BNE $81:9426      ; A failed scan skips mapping and command selection.
81:93C6   8  16   JSR $94A5         ; Map the request with X pointing at the free slot.
81:93C9   8  16   BEQ $81:9426      ; Z set rejects even if A retains a nonzero fractional energy byte.
81:93CB   8  16   INC A             ; Increment the actor ID to a one-based marker.
81:93CC   8  16   STA $1F0D         ; Publish it before the shared call.
81:93CF   8  16   JSR $9FFA         ; JSR $9FFA uses bank $81 and a two-byte operand. X and Y both contain the candidate address.
```

### 81:93D2

First caller after the service.

```asm
; Source    M   X   Instruction       Interpretation
81:93D2   8  16   BIT $87           ; BIT reads V from bit six of player +$87. It does not use a success flag from the selector.
81:93D4   8  16   BVC $81:93E0      ; Skip the second command when that bit is clear.
81:93D6   8  16   LDA #$40
81:93D8   8  16   TRB $87           ; Clear the bit before appending $17.
81:93DA   8  16   LDA #$17
81:93DC   8  16   JSL $8088CD
81:93E0   8  16   STZ $59           ; Consume the request immediately on this route.
81:93E2   8  16   LDA $3D
81:93E4   8  16   BNE $81:9426      ; Nonzero +$3D exits after marker publication and any command writes.
81:93E6   8  16   INC $35
81:93E8   8  16   INC $0000,X       ; Increment through the restored word X, then clear the slot variant.
81:93EB   8  16   STZ $000B,X
81:93EE   8  16   JSR $9D3D
81:93F1   8  16   LDA $1F0D
81:93F4   8  16   AND #$FF
81:93F6   8  16   TAY               ; Replace Y with the one-based marker. No reliance on its former high byte.
81:93F7   8  16   LDA $BB1F,Y
81:93FA   8  16   BEQ $81:9426      ; A zero pose gate exits with the slot already active.
```

### 81:93FC

Variable-pose continuation.

```asm
; Source    M   X   Instruction       Interpretation
81:93FC   8  16   LDA #$10
81:93FE   8  16   STA $50           ; Load the local firing timer only on a nonzero pose gate.
81:9400   8  16   STZ $6F
81:9402   8  16   LDA $13
81:9404   8  16   STA $0001         ; Preserve the current delay.
81:9407   8  16   PHX               ; Save the candidate index around sequence selection.
81:9408   8  16   LDA $0F
81:940A   8  16   AND #$0F
81:940C   8  16   CLC
81:940D   8  16   ADC $0000         ; Add the marker low nibble to the original pose argument.
81:9410   8  16   JSL $848F07
81:9414   8  16   PLX
81:9415   8  16   LDA $0F
81:9417   8  16   AND #$0F
81:9419   8  16   CLC
81:941A   8  16   ADC $0000
81:941D   8  16   ASL A
81:941E   8  16   STA $003C,X       ; Store the doubled offset calculated with the updated marker.
81:9421   8  16   LDA $0001
81:9424   8  16   STA $13           ; Restore the saved delay.
```

### 81:9426

Variable-pose common return.

```asm
; Source    M   X   Instruction       Interpretation
81:9426   8  16   SEP #$10          ; Normalize byte indices. Early rejection can reach SEP with byte indices already selected.
81:9428   8   8   STZ $59           ; Clear the request even on rejection.
81:942A   8   8   RTS
```

### 81:942B

Fixed-pose firing helper, before slot admission.

```asm
; Source    M   X   Instruction       Interpretation
81:942B   8   8   STA $0000         ; Save the fixed pose argument.
81:942E   8   8   LDA $809E75
81:9432   8   8   CMP $81853A
81:9436   8   8   BEQ $81:943D      ; Both comparison paths rejoin before testing the quota.
81:9438   8   8   LDA #$80
81:943A   8   8   TSB $1F9E
81:943D   8   8   LDA $35
81:943F   8   8   CMP $67
81:9441   8   8   BCS $81:94A0      ; Reject a full quota.
81:9443   8   8   LDA $1F0D
81:9446   8   8   BNE $81:94A0      ; Reject an existing one-pass marker.
81:9448   8   8   LDA $33
81:944A   8   8   CMP #$08
81:944C   8   8   BNE $81:9452      ; Only selector eight has the early ownership condition.
81:944E   8   8   LDA $7D
81:9450   8   8   BNE $81:94A0
81:9452   8   8   JSL $82833E       ; The same search widens indices before either exit.
```

### 81:9456

Second confirmed caller.

```asm
; Source    M   X   Instruction       Interpretation
81:9456   8  16   BNE $81:94A0      ; A full pool bypasses both shared services.
81:9458   8  16   JSR $94A5         ; Map or reject the request.
81:945B   8  16   BEQ $81:94A0      ; Exit when Z is set.
81:945D   8  16   INC A
81:945E   8  16   STA $1F0D         ; Commit the incremented actor marker.
81:9461   8  16   JSR $9FFA         ; JSR $9FFA in program bank $81 uses the same A8 and X16 contract.
```

### 81:9464

Second caller after the service.

```asm
; Source    M   X   Instruction       Interpretation
81:9464   8  16   BIT $87           ; Read bit six of player +$87 independently of returned A and carry.
81:9466   8  16   BVC $81:9472
81:9468   8  16   LDA #$40
81:946A   8  16   TRB $87           ; Consume the bit when present.
81:946C   8  16   LDA #$17
81:946E   8  16   JSL $8088CD       ; Append $17 even when the shared lookup suppressed its own record.
81:9472   8  16   LDA $3D           ; This path reaches the local activation test with +$59 still intact.
81:9474   8  16   BNE $81:94A0      ; Nonzero prevents the following increments without undoing the marker.
81:9476   8  16   INC $35
81:9478   8  16   INC $0000,X       ; Activate the record addressed by restored X.
81:947B   8  16   STZ $000B,X
81:947E   8  16   JSR $9D3D
81:9481   8  16   LDA $1F0D
81:9484   8  16   AND #$FF
81:9486   8  16   TAY               ; Reload Y from the marker.
81:9487   8  16   LDA $BB1F,Y
81:948A   8  16   BEQ $81:94A0      ; A zero pose gate skips only the later pose writes.
```

### 81:948C

Fixed-pose continuation.

```asm
; Source    M   X   Instruction       Interpretation
81:948C   8  16   LDA #$10
81:948E   8  16   STA $50           ; Load the firing timer.
81:9490   8  16   STZ $6F
81:9492   8  16   LDA $0000
81:9495   8  16   ASL A
81:9496   8  16   STA $003C,X       ; Store twice the original argument directly in the candidate.
81:9499   8  16   LDA $0000
81:949C   8  16   JSL $848F07       ; Select the saved pose without a marker adjustment.
```

### 81:94A0

Fixed-pose common return.

```asm
; Source    M   X   Instruction       Interpretation
81:94A0   8  16   SEP #$10          ; Narrow the indices after any width of incoming rejection path.
81:94A2   8   8   STZ $59           ; Consume the request at common exit.
81:94A4   8   8   RTS
```

### 81:94A5

Early mapper rejection.

```asm
; Source    M   X   Instruction       Interpretation
81:94A5   8  16   LDA $59
81:94A7   8  16   BEQ $81:94B4      ; Requests zero and one bypass the charged ownership test.
81:94A9   8  16   CMP #$01
81:94AB   8  16   BEQ $81:94B4
81:94AD   8  16   LDA $7D           ; Requests above one require player +$7D to be zero.
81:94AF   8  16   BEQ $81:94B4
81:94B1   8  16   LDA #$00          ; Load zero to return Z set.
81:94B3   8  16   RTS
```

### 81:94B4

Provisional actor choice.

```asm
; Source    M   X   Instruction       Interpretation
81:94B4   8  16   TXY               ; Copy the entire candidate address into Y.
81:94B5   8  16   LDA $59
81:94B7   8  16   LSR A             ; Halve the request for the actor table. This differs from the exact request comparisons at $9FFA.
81:94B8   8  16   TAX
81:94B9   8  16   LDA $BA76,X
81:94BC   8  16   STA $000A,Y       ; Store the provisional ID.
81:94BF   8  16   BNE $81:94CE
81:94C1   8  16   LDA $55
81:94C3   8  16   BEQ $81:94CE
81:94C5   8  16   LDA $63
81:94C7   8  16   BNE $81:94CE
81:94C9   8  16   LDA #$06
81:94CB   8  16   STA $000A,Y       ; The zero-ID case can instead select six when the two player conditions hold.
81:94CE   8  16   LDA $33
81:94D0   8  16   BEQ $81:952F      ; Weapon selector zero skips the special energy path.
```

### 81:94D2

Special-selector cost path before the command call.

```asm
; Source    M   X   Instruction       Interpretation
81:94D2   8  16   REP #$20
81:94D4  16  16   LDX $33           ; Word X consumes player +$33 and +$34. The ordinary selector domain assumes +$34 zero.
81:94D6  16  16   LDA $1F85,X
81:94D9  16  16   BIT #$3F00
81:94DC  16  16   BEQ $81:9533      ; Reject zero whole points via $9533, preserving Z from BIT.
81:94DE  16  16   AND #$3FFF
81:94E1  16  16   SEC
81:94E2  16  16   SBC $BA92,X       ; Debit the base amount and clamp a negative result.
81:94E5  16  16   BPL $81:94EA
81:94E7  16  16   LDA #$0000
81:94EA  16  16   ORA #$C000
81:94ED  16  16   STA $1F85,X       ; Commit this debit before testing the charge request.
81:94F0  16  16   STZ $0004         ; Zero the additional ID offset.
81:94F3  16  16   LDA $59
81:94F5  16  16   AND #$00FF
81:94F8  16  16   CMP #$0004
81:94FB  16  16   BNE $81:9518      ; Only exact request four uses the second cost and +9.
81:94FD  16  16   LDA $1F85,X
81:9500  16  16   AND #$3FFF
81:9503  16  16   SEC
81:9504  16  16   SBC $BAA4,X       ; The supplement can saturate separately.
81:9507  16  16   BPL $81:950C
81:9509  16  16   LDA #$0000
81:950C  16  16   ORA #$C000
81:950F  16  16   STA $1F85,X
81:9512  16  16   LDA #$0009
81:9515  16  16   STA $0004         ; Save nine before returning to the byte calculation.
```

### 81:9518

Special actor ID calculation.

```asm
; Source    M   X   Instruction       Interpretation
81:9518  16  16   SEP #$20
81:951A   8  16   LDA $33
81:951C   8  16   CMP #$02
81:951E   8  16   BNE $81:9524      ; Selector two has a separate variant clear.
81:9520   8  16   TYX
81:9521   8  16   STZ $000B,X
81:9524   8  16   LSR A             ; Halve the weapon selector.
81:9525   8  16   CLC
81:9526   8  16   ADC #$06          ; Add six, then the saved zero or nine.
81:9528   8  16   CLC
81:9529   8  16   ADC $0004
81:952C   8  16   STA $000A,Y       ; Write the special actor ID. The later command routine independently reads the original selector and request.
```

### 81:952F

Mapper success path.

```asm
; Source    M   X   Instruction       Interpretation
81:952F   8  16   LDA $000A,Y       ; Read the mapped actor byte, which may be zero.
81:9532   8  16   TYX               ; TYX sets N and Z from the nonzero slot address and restores word X. A valid zero-ID shot therefore passes the caller BEQ.
```

### 81:9533

Return mapper flags.

```asm
; Source    M   X   Instruction       Interpretation
81:9533   8  16   SEP #$20          ; SEP preserves Z from either TYX on success or BIT on the empty-energy path. A may also arrive here in word mode.
81:9535   8  16   RTS
```

### 81:97C8

Charge controller gate.

```asm
; Source    M   X   Instruction       Interpretation
81:97C8   8   8   LDA $7D
81:97CA   8   8   BNE $81:97F8      ; An existing charged owner bypasses the controller.
81:97CC   8   8   LDA $27
81:97CE   8   8   BEQ $81:97F8      ; Zero health also returns.
81:97D0   8   8   LDA $1F99
81:97D3   8   8   BIT #$02
81:97D5   8   8   BNE $81:97DB      ; Upgrade bit one permits a nonzero weapon selector to pass this check.
81:97D7   8   8   LDA $33
81:97D9   8   8   BNE $81:97E4      ; Without it a special selector goes to reset.
81:97DB   8   8   LDA $7C
81:97DD   8   8   BNE $81:97E4
81:97DF   8   8   LDA $1F23
81:97E2   8   8   BEQ $81:97F9      ; A clear global gate reaches the live state machine.
81:97E4   8   8   BIT $87
81:97E6   8   8   BVC $81:97F2      ; Only bit six requests the cancellation command.
81:97E8   8   8   LDA #$40
81:97EA   8   8   TRB $87
81:97EC   8   8   LDA #$17
81:97EE   8   8   JSL $8088CD
81:97F2   8   8   STZ $58           ; Clear phase, charge level and divider on this reset path.
81:97F4   8   8   STZ $5B
81:97F6   8   8   STZ $5A
81:97F8   8   8   RTS
```

### 81:97F9

Charge cadence before request generation.

```asm
; Source    M   X   Instruction       Interpretation
81:97F9   8   8   LDA $5B
81:97FB   8   8   BEQ $81:9831      ; A zero level proceeds directly to the state gate.
81:97FD   8   8   LDA $0E
81:97FF   8   8   BEQ $81:9831      ; Zero visibility does the same.
81:9801   8   8   DEC $5A
81:9803   8   8   BNE $81:9831      ; Wait until the local divider expires.
81:9805   8   8   LDA #$02
81:9807   8   8   STA $5A
81:9809   8   8   LDX $82
81:980B   8   8   REP #$30
81:980D  16  16   LDY $BAD2,X
81:9810  16  16   BEQ $81:981B      ; A zero table entry uses the alternate service.
81:9812  16  16   LDX #$0010
81:9815  16  16   JSL $828000
81:9819  16  16   BRA $81:9829      ; Both service paths restore byte widths.
```

### 81:981B

Charge phase switch.

```asm
; Source    M   X   Instruction       Interpretation
81:981B  16  16   LDA $33
81:981D  16  16   AND #$00FF
81:9820  16  16   CLC
81:9821  16  16   ADC #$0100
81:9824  16  16   TAY
81:9825  16  16   JSL $828011
81:9829  16  16   SEP #$30          ; Return to byte state before dispatch.
81:982B   8   8   LDA $82
81:982D   8   8   EOR #$02
81:982F   8   8   STA $82
81:9831   8   8   LDA $6E
81:9833   8   8   BNE $81:97F8      ; Nonzero +$6E skips the switch.
81:9835   8   8   LDX $58
81:9837   8   8   JMP ($983A,X)     ; Index by the current phase byte.
```

### 81:9840

Start charge.

```asm
; Source    M   X   Instruction       Interpretation
81:9840   8   8   LDA $37
81:9842   8   8   BIT #$40
81:9844   8   8   BEQ $81:984E      ; Ignore a clear held bit.
81:9846   8   8   LDA #$02
81:9848   8   8   STA $58           ; Enter phase two.
81:984A   8   8   LDA #$B4
81:984C   8   8   STA $57           ; Load 180.
81:984E   8   8   RTS
```

### 81:984F

Early release.

```asm
; Source    M   X   Instruction       Interpretation
81:984F   8   8   LDA $37
81:9851   8   8   BIT #$40
81:9853   8   8   BNE $81:985F      ; A still-held bit takes the countdown route.
81:9855   8   8   STZ $58           ; Otherwise clear phase and level without publishing a request here.
81:9857   8   8   JSR $9E85
81:985A   8   8   STZ $5B
81:985C   8   8   STZ $5A
81:985E   8   8   RTS
```

### 81:985F

Reach the first threshold.

```asm
; Source    M   X   Instruction       Interpretation
81:985F   8   8   DEC $57
81:9861   8   8   LDA $57
81:9863   8   8   CMP #$96
81:9865   8   8   BNE $81:984E      ; Continue only when the post-decrement value reaches 150.
81:9867   8   8   LDA #$04
81:9869   8   8   STA $58           ; Enter phase four.
81:986B   8   8   LDA #$40
81:986D   8   8   TSB $87           ; Set bit six of player +$87.
81:986F   8   8   LDA #$03
81:9871   8   8   JSL $8088CD       ; Issue the independent start request.
81:9875   8   8   LDA #$03
81:9877   8   8   STA $5B           ; Set charge level three.
81:9879   8   8   STA $5A
81:987B   8   8   STZ $82
81:987D   8   8   JSR $9E34         ; Attempt the optional associated record.
```

### 81:9880

Release in phase four.

```asm
; Source    M   X   Instruction       Interpretation
81:9880   8   8   LDA $37
81:9882   8   8   BIT #$40
81:9884   8   8   BNE $81:98AE      ; Held bit six continues counting.
81:9886   8   8   LDA #$40
81:9888   8   8   TRB $87           ; Ordinary release clears the bit later tested by both callers.
81:988A   8   8   LDA #$17
81:988C   8   8   JSL $8088CD       ; Append $17 here before preparing the request. This explains why the post-selector $17 is conditional.
81:9890   8   8   JSR $98D5
81:9893   8   8   BEQ $81:98A4      ; A disallowed player action skips publication.
81:9895   8   8   LDA $7D
81:9897   8   8   BEQ $81:989D
81:9899   8   8   LDA #$04
81:989B   8   8   STA $5B           ; The alternate ownership branch selects level four.
81:989D   8   8   LDX $5B
81:989F   8   8   LDA $BA71,X       ; For levels zero through four the requests at $86:BA71 are $00, $04, $08, $02 and $01.
81:98A2   8   8   STA $59           ; Store the request before clearing the charge fields.
81:98A4   8   8   STZ $58
81:98A6   8   8   JSR $9E85
81:98A9   8   8   STZ $5B
81:98AB   8   8   STZ $5A
81:98AD   8   8   RTS
```

### 81:98AE

Continued hold.

```asm
; Source    M   X   Instruction       Interpretation
81:98AE   8   8   LDA $57
81:98B0   8   8   BEQ $81:98D4      ; A zero count returns immediately.
81:98B2   8   8   DEC $57
81:98B4   8   8   LDY #$00
81:98B6   8   8   LDX #$02
81:98B8   8   8   CMP #$50          ; Compare the pre-decrement value with 80.
81:98BA   8   8   BEQ $81:98CE      ; On equality select level two, mapping to request eight.
81:98BC   8   8   LDA $1F99
81:98BF   8   8   BIT #$02
81:98C1   8   8   BEQ $81:98D4      ; Without the upgrade do not select level one.
81:98C3   8   8   LDY #$04
81:98C5   8   8   LDX #$01
81:98C7   8   8   LDA $57
81:98C9   8   8   CMP #$01
81:98CB   8   8   BEQ $81:98CE      ; With it, post-decrement one selects level one, mapping to request four.
81:98CD   8   8   RTS
```

### 81:98CE

Store reached level.

```asm
; Source    M   X   Instruction       Interpretation
81:98CE   8   8   STX $5B           ; Write the release index and restart its divider.
81:98D0   8   8   STX $5A
81:98D2   8   8   STY $82
81:98D4   8   8   RTS
```

### 81:98D5

Release-state filter.

```asm
; Source    M   X   Instruction       Interpretation
81:98D5   8   8   LDA $02           ; Test action +$02 against offsets $0E, $16, $18, $22, $2E, $36 and $42.
81:98D7   8   8   CMP #$0E
81:98D9   8   8   BEQ $81:98F1
81:98DB   8   8   CMP #$16
81:98DD   8   8   BEQ $81:98F1
81:98DF   8   8   CMP #$18
81:98E1   8   8   BEQ $81:98F1
81:98E3   8   8   CMP #$22
81:98E5   8   8   BEQ $81:98F1
81:98E7   8   8   CMP #$2E
81:98E9   8   8   BEQ $81:98F1
81:98EB   8   8   CMP #$36
81:98ED   8   8   BEQ $81:98F1
81:98EF   8   8   CMP #$42
81:98F1   8   8   RTS               ; Return the comparison Z flag for the branch at $9893.
```

### 81:9D3D

After activation, distinguish the optional record from an extra command.

```asm
; Source    M   X   Instruction       Interpretation
81:9D3D   8  16   LDA $33
81:9D3F   8  16   BNE $81:9D58      ; Only the zero weapon selector can request this record.
81:9D41   8  16   LDA $000A,X
81:9D44   8  16   CMP #$02
81:9D46   8  16   BNE $81:9D58      ; Require the primary actor ID to be two.
81:9D48   8  16   PHX
81:9D49   8  16   JSL $82833E       ; Search once more while preserving the primary index.
81:9D4D   8  16   BNE $81:9D57      ; A failed search restores X and returns.
81:9D4F   8  16   INC $0000,X
81:9D52   8  16   LDA #$1D
81:9D54   8  16   STA $000A,X       ; Store actor $1D. This path never calls the command selector a second time.
81:9D57   8  16   PLX
81:9D58   8  16   RTS
```

### 81:9E34

Optional charge record.

```asm
; Source    M   X   Instruction       Interpretation
81:9E34   8   8   JSL $8282ED       ; This is a different allocator from the firing slots.
```

### 81:9E38

Restore byte registers before checking release.

```asm
; Source    M   X   Instruction       Interpretation
81:9E38   8  16   BNE $81:9E42      ; On failure skip the writes.
81:9E3A   8  16   DEC $0000,X       ; Decrement the free activity byte to $FF.
81:9E3D   8  16   LDA #$01
81:9E3F   8  16   STA $000A,X       ; Set ID one in this other pool.
81:9E42   8  16   SEP #$10          ; Normalize X whether allocated or not.
81:9E44   8   8   RTS
```

### 81:9FFA

Shared service, D = $0BA8, A8 and X16 on entry.

```asm
; Source    M   X   Instruction       Interpretation
81:9FFA   8  16   PHX               ; Push the complete two-byte weapon-slot address. Both callers obtained word X from the allocator and mapper.
81:9FFB   8  16   SEP #$10          ; Shrink indices only. This clears both high index bytes, including the unsaved high byte of Y.
81:9FFD   8   8   LDA $33           ; Read the selected weapon from player +$33. The marker value present in A at entry is discarded.
81:9FFF   8   8   BNE $81:A013      ; Any nonzero selector goes straight to the table path.
81:A001   8   8   LDA $59
81:A003   8   8   CMP #$02
81:A005   8   8   BEQ $81:A00F      ; With selector zero, request two goes to the direct four branch.
81:A007   8   8   CMP #$08
81:A009   8   8   BNE $81:A013      ; Requests other than eight and two take the table path.
81:A00B   8   8   LDA #$02          ; Request eight chooses command two. The successful CMP left carry set.
81:A00D   8   8   BRA $81:A025      ; Both direct cases bypass the table and sign test.
```

### 81:A00F

Direct selector-zero request two.

```asm
; Source    M   X   Instruction       Interpretation
81:A00F   8   8   LDA #$04          ; Load command four with carry still set by the equal comparison.
81:A011   8   8   BRA $81:A025      ; Join the enqueue call.
```

### 81:A013

Table selection and optional enqueue.

```asm
; Source    M   X   Instruction       Interpretation
81:A013   8   8   LDA #$00          ; Begin with an offset contribution of zero.
81:A015   8   8   LDX $59           ; Read the pending request as a single byte.
81:A017   8   8   CPX #$04
81:A019   8   8   BNE $81:A01C      ; Only request four selects the second byte of a pair.
81:A01B   8   8   INC A             ; Add one before the selector addition.
81:A01C   8   8   CLC               ; Clear carry independently of the preceding comparison.
81:A01D   8   8   ADC $33           ; Add the selector, already an even byte displacement in the normal domain. It is not doubled here.
81:A01F   8   8   TAX
81:A020   8   8   LDA $BB0E,X       ; Read a byte from DB $86 at $BB0E plus the computed index.
81:A023   8   8   BMI $81:A029      ; Bit seven suppresses the entire queue call. The $FF entry for selector eight is the sole negative among these eighteen bytes.
81:A025   8   8   JSL $8088CD       ; The full operand selects $80:88CD. Its auxiliary byte is zero.
```

### 81:A029

Common return.

```asm
; Source    M   X   Instruction       Interpretation
81:A029   8   8   REP #$10          ; Widen the indices before recovering the original slot address. Y remains zero-extended from its low byte.
81:A02B   8  16   PLX               ; Restore X and set N and Z from that word. For the eight valid slot addresses both are clear.
81:A02C   8  16   RTS               ; Return to the same program bank. A holds either the skipped byte or the advanced queue offset. Neither caller branches on that value.
```

### 81:C30A

Independent example of the spatial entry.

```asm
; Source    M   X   Instruction       Interpretation
81:C30A   8   8   BIT #$02
81:C30C   8   8   BEQ $81:C328      ; A clear bit skips this separate request.
81:C30E   8   8   REP #$20
81:C310  16   8   LDA #$C5E3
81:C313  16   8   STA $20
81:C315  16   8   SEP #$20          ; Narrow A before loading a command.
81:C317   8   8   LDA #$2F
81:C319   8   8   JSL $8088A2       ; This call uses $80:88A2, unlike the player fire selector.
81:C31D   8   8   LDA #$08
81:C31F   8   8   STA $0000
81:C322   8   8   STZ $0001
81:C325   8   8   JSR $C3C1
```

### 81:C328

Spatial example continuation.

```asm
; Source    M   X   Instruction       Interpretation
81:C328   8   8   JSL $848EEA       ; Both paths continue here.
81:C32C   8   8   RTS
```

### 82:82ED

Separate charge pool.

```asm
; Source    M   X   Instruction       Interpretation
82:82ED   8   8   REP #$30
82:82EF  16  16   LDX #$0C98        ; Start at $0C98.
82:82F2  16  16   LDA $0000,X
82:82F5  16  16   BEQ $82:833B      ; A free leading word uses the same success return as the weapon search.
82:82F7  16  16   TXA
82:82F8  16  16   CLC
82:82F9  16  16   ADC #$0020        ; Step by $20 here.
82:82FC  16  16   TAX
82:82FD  16  16   CPX #$0E18        ; Stop before $0E18.
82:8300  16  16   BCC $82:82F2
82:8302  16  16   SEP #$20
82:8304   8  16   LDA #$01          ; Failure returns one with word indices.
82:8306   8  16   RTL
```

### 82:833B

Allocator success return.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; SEP sets Z and narrows A. The successful leading word was zero and X remains wide.
82:833D   8  16   RTL
```

### 82:833E

Eight player weapon records.

```asm
; Source    M   X   Instruction       Interpretation
82:833E   8   8   REP #$30          ; Widen both register classes.
82:8340  16  16   LDX #$1228        ; Start at $1228.
82:8343  16  16   LDA $0000,X       ; A free record requires a zero leading word.
82:8346  16  16   BEQ $82:833B      ; Branch to the common success return.
82:8348  16  16   TXA
82:8349  16  16   CLC
82:834A  16  16   ADC #$0040        ; Advance by $40.
82:834D  16  16   TAX
82:834E  16  16   CPX #$1428        ; End before $1428.
82:8351  16  16   BCC $82:8343
82:8353  16  16   SEP #$20
82:8355   8  16   LDA #$01          ; Full pool returns one with Z clear and word X.
82:8357   8  16   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-buster-charge.md`
- `docs/parity/native-code/x1/x1-service-81942b.md`
- `docs/parity/native-code/x1/x1-service-8088cd.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/Players/BusterProfile.cs`
- `XSharp/Engine/PlayerBuster.cs`
- `XSharp/Engine/Entities/Weapons/X1ArmBusterWeapon.cs`
- `XSharp.Tests/BusterProfileTests.cs`
- `XSharp/Engine/NativeChameleonSting.cs`
- `XSharp/Engine/Players/X1ChameleonStingData.g.cs`
- `XSharp/Engine/NativeRollingShield.cs`
- `XSharp/Engine/Players/X1RollingShieldData.g.cs`
- `XSharp/Engine/NativeBoomerangCutter.cs`
- `XSharp/Engine/NativeShotgunIce.cs`

## Open questions

- The caller contract requires byte A and word indices. PHX pushes two bytes before SEP truncates X and Y. PLX restores the original slot and sets N and Z from it. Y retains only its low byte. With normal even selectors and binary arithmetic, the two direct equality paths return carry set and the table paths return carry clear, including the skipped entry. Carry is not a queue success indication.
- XSharp BusterProfile.ShotCommand and the separate arm-shot spawn match 1, 4, 2 and 5 for standard, semi, full and upgraded shots. The Chameleon Sting, Rolling Shield, Boomerang Cutter and Shotgun Ice command pairs match their managed selectors. These managed paths request commands on or after creation. The ROM can enqueue before +$3D suppresses local activation. The code comparison alone does not establish whether this produces an observable difference.
- The trace covers normal release levels and the supported even selectors under DB $86. No range guard protects the byte addition in this routine. The two player action entries are examples of callers of the pose helpers. Other movement actions, downstream queue processing and runtime timing were not tested.
