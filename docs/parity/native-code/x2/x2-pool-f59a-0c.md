# X2 — Family 0 $0C falling record, grip gate and ten-fragment retirement

The $F59A pool selects $07:F543 for ID $0C. Its retention test precedes motion. A shared latch can suppress gravity and the terrain query while leaving the ordinary sequence and visibility path active. Terrain code $3E switches to one independent fragment reservation per dispatch, with retry on pool exhaustion. Leaving the retention band instead bypasses all fragment requests. Both routes rejoin a guarded counter decrement before releasing the slot.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Family 0 record at D | +$00 | 1 | Activity and alternate-pass sign gate. Records begin at $1518 with stride $30. | `80:CFA9`, `80:CFCB`, `00:DB5E` |
| Family 0 record at D | +$01 | 1 | Even state offset. Values zero, two and four select setup, active logic and retirement. | `07:F543`, `07:F57D`, `07:F58A`, `07:F5BC` |
| Family 0 record at D | +$02 | 1 | Retirement flag. Zero permits emission. One follows the final request and four indicates a range exit. | `07:F57F`, `07:F58C`, `07:F5BE`, `07:F5C1`, `07:F5CB` |
| Family 0 record at D | +$04 | 3 | X in 16.8 format with the fractional byte first. | `00:D9B6`, `00:D9C3`, `07:F5FC` |
| Family 0 record at D | +$07 | 3 | Y in 16.8 format. Decreasing vertical velocity increases Y. | `00:D9CC`, `00:D9DF`, `07:F601` |
| Family 0 record at D | +$0A | 1 | Table ID $0C for this path. | `80:D001` |
| Family 0 record at D | +$0E | 1 | Visibility byte. The dispatch clears its high bit before the controller runs. | `80:CFFF`, `00:D87B`, `00:D882` |
| Family 0 record at D | +$11 | 1 | Attributes combined with an index-dependent mask for each child. | `07:F558`, `07:F60F` |
| Family 0 record at D | +$12 | 1 | Visibility selector four at setup. | `07:F566`, `00:D886` |
| Family 0 record at D | +$16 | 1 | Sequence group six. | `07:F55C` |
| Family 0 record at D | +$18 | 1 | Lookup result from $7F:8204. | `07:F552` |
| Family 0 record at D | +$1A | 2 | Signed horizontal velocity. | `07:F570`, `00:D936`, `00:D9B4` |
| Family 0 record at D | +$1C | 2 | Signed vertical velocity. | `07:F572`, `00:D928`, `00:D9CA` |
| Family 0 record at D | +$1E | 2 | Vertical decrement $40 followed by horizontal decrement zero. | `07:F568`, `07:F56C`, `00:D91D`, `00:D92B` |
| Family 0 record at D | +$20 | 2 | Setup word $E677. | `07:F577` |
| Family 0 record at D | +$22 | 4 | Previous integer X and Y in the ordinary pass. | `80:CFF5`, `80:CFF9` |
| Family 0 record at D | +$27 | 1 | Outstanding fragment count. An unsuccessful allocation leaves it intact. | `07:F5B8`, `07:F5C7`, `07:F5EB`, `07:F60B` |
| Family 0 record at D | +$29 | 3 | Signed X and Y sample offsets zero and eight, followed by a zero byte from the overlapping word write. | `07:F59D`, `07:F5A2`, `08:CB78`, `08:CB8B` |
| WRAM bank $7F | $CD6C | 1 | Shared Mecha Arm latch. This reader tests the entire byte. | `07:F591` |
| WRAM bank $7F | $CD80 | 1 | Shared byte decremented only when nonzero. | `07:F619`, `07:F620` |
| ROM data bank $06 | $E681 | 10 | Ten one-byte masks indexed in reverse. In ascending address order they cycle $00, $40, $80, $C0 twice and then $00, $40. | `07:F611` |
| Effect at X | +$0A | 2 | Effect ID $2B followed by a flagged parameter with low index zero, one or two. | `07:F5E5`, `07:F5F1`, `01:F076`, `01:F083` |
| Effect at X | +$0C | 2 | Auxiliary word cleared on reservation. | `07:F5F9` |
| Effect at X | +$11 | 1 | Parent attributes OR the per-fragment mask. | `07:F615` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5B2` | `08 F6` | `80` | `80:F608` | `80:D005` | Family 0 ID $0C contributes $18 to the $F59A word table. |
| `07:F548` | `4E F5` | `07` | `07:F54E` | `07:F545` | State offset $00 selects initialization. |
| `07:F54A` | `82 F5` | `07` | `07:F582` | `07:F545` | State offset $02 selects retention and motion. |
| `07:F54C` | `C1 F5` | `07` | `07:F5C1` | `07:F545` | State offset $04 selects retirement. |
| `80:F6A9` | `AE F7` | `80` | `80:F7AE` | `80:D01C` | Effect $2B has offset $56 in the $F653 table. |
| `80:CFAE` | `F1 CF` | `80` | `80:CFF1` | `80:CFAD` | Save coordinates and enter the selector. |
| `80:CFD2` | `FB CF` | `80` | `80:CFFB` | `80:CFD1` | Negative activity dispatches without copying positions. |
| `80:CFDB` | `34 D8 00` | encoded | `00:D834` | `80:CFDA` | Process the visible slot while withholding normal actor logic. |
| `80:F609` | `43 F5 07` | encoded | `07:F543` | `80:F608` | Call the three-state controller with D at its record. |
| `07:F561` | `90 C6 08` | encoded | `08:C690` | `07:F560` | Initialize sequence nine. |
| `07:F583` | `13 D8 00` | encoded | `00:D813` | `07:F582` | Compute carry from the two camera-relative bounds. |
| `07:F598` | `19 D9 00` | encoded | `00:D919` | `07:F597` | Advance signed velocity and position. |
| `07:F5A7` | `5C CB 08` | encoded | `08:CB5C` | `07:F5A6` | Query terrain at integer X and Y plus eight. |
| `07:F5AF` | `73 C6 08` | encoded | `08:C673` | `07:F5AE` | Advance the sequence on a miss or while held. |
| `07:F5B3` | `59 D8 00` | encoded | `00:D859` | `07:F5B2` | Tail-call the narrower visibility test. |
| `07:F5CE` | `F0 E0 08` | encoded | `08:E0F0` | `07:F5CD` | Attempt one further effect at the current coordinates. |
| `07:F5D4` | `1E 85 00` | encoded | `00:851E` | `07:F5D3` | Tail-call the CPU request handler after the helper returns. |
| `07:F5DA` | `97 DA 00` | encoded | `00:DA97` | `07:F5D9` | Search the independent $20-byte slot pool. |
| `07:F625` | `5C DB 00` | encoded | `00:DB5C` | `07:F624` | Tail-call the common slot reset. |
| `08:CB5D` | `60 CB` | `08` | `08:CB60` | `08:CB5C` | Enter the local coordinate sampler. |
| `08:CBB3` | `3C CC` | `08` | `08:CC3C` | `08:CBB2` | Resolve the map offset from scratch coordinates. |
| `80:F7AF` | `68 F0 01` | encoded | `01:F068` | `80:F7AE` | Dispatch to the independent fragment controller. |
| `01:F06D` | `F1 F0` | `01` | `01:F0F1` | `01:F06C` | Existing fragments jump to the update body. |
| `08:E0F4` | `1E 85 00` | encoded | `00:851E` | `08:E0F3` | Invoke the CPU request path before reserving the last effect. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | Request one more effect slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CFA1

Ordinary family 0 pass

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20
80:CFA3  16   8   LDA #$1518        ; Begin at the first $30-byte slot.
80:CFA6  16   8   TCD
80:CFA7  16   8   SEP #$30          ; Restore byte A and byte indexes per slot.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip unused slots.
80:CFAD   8   8   JSR $CFF1         ; Save coordinates and enter the selector.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE      ; Switch advance path if the update gate changes.
80:CFB5   8   8   REP #$21
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030
80:CFBB  16   8   CMP #$1818        ; End before $1818 after sixteen slots.
80:CFBE  16   8   BCC $80:CFA6
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 80:CFC3

Alternate family 0 admission

```asm
; Source    M   X   Instruction       Interpretation
80:CFC3   8   8   REP #$20
80:CFC5  16   8   LDA #$1518
80:CFC8  16   8   TCD
80:CFC9  16   8   SEP #$30          ; Both registers are byte width here.
80:CFCB   8   8   LDA $00
80:CFCD   8   8   BEQ $80:CFDE      ; Skip unused slots.
80:CFCF   8   8   BPL $80:CFD6      ; Positive activity takes the visibility-only branch.
80:CFD1   8   8   JSR $CFFB         ; Negative activity dispatches without copying positions.
80:CFD4   8   8   BRA $80:CFDE
```

### 80:CFD6

Alternate advance and visibility

```asm
; Source    M   X   Instruction       Interpretation
80:CFD6   8   8   LDA $0E
80:CFD8   8   8   BPL $80:CFDE      ; Skip the helper if bit seven is clear.
80:CFDA   8   8   JSL $00D834       ; Process the visible slot while withholding normal actor logic.
80:CFDE   8   8   LDA $1F28
80:CFE1   8   8   BEQ $80:CFB0      ; Recheck the ordinary path if the gate clears.
80:CFE3   8   8   REP #$21
80:CFE5  16   8   TDC
80:CFE6  16   8   ADC #$0030        ; Use the same record width as the ordinary pass.
80:CFE9  16   8   CMP #$1818
80:CFEC  16   8   BCC $80:CFC8
80:CFEE  16   8   SEP #$30
80:CFF0   8   8   RTS
```

### 80:CFF1

Coordinate snapshot and indirect call target

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Preserve the integer X coordinate.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24           ; Preserve the integer Y coordinate.
80:CFFB  16   8   SEP #$20          ; Shared entrance for both callers.
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear only the high visibility bit.
80:D001   8   8   LDA $0A
80:D003   8   8   ASL A             ; Double the family-local identifier.
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; JMP uses a word from program bank $80 and inherits the existing JSR return.
```

### 80:F608

Family 0 bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F608   8   8   JSL $07F543       ; Call the three-state controller with D at its record.
80:F60C   8   8   RTS               ; Return to the pool scan.
```

### 07:F543

Even state offsets

```asm
; Source    M   X   Instruction       Interpretation
07:F543   8   8   LDX $01           ; Index by the state byte directly.
07:F545   8   8   JMP ($F548,X)     ; Read the target word in bank $07 without another shift.
```

### 07:F54E

Initialize motion and state

```asm
; Source    M   X   Instruction       Interpretation
07:F54E   8   8   LDA $7F8204
07:F552   8   8   STA $18           ; Use slot four from the first lookup.
07:F554   8   8   LDA $7F8304
07:F558   8   8   STA $11           ; Load the corresponding attribute byte.
07:F55A   8   8   LDA #$06
07:F55C   8   8   STA $16           ; Choose group six.
07:F55E   8   8   LDA #$09
07:F560   8   8   JSL $08C690       ; Initialize sequence nine.
07:F564   8   8   LDA #$04
07:F566   8   8   STA $12           ; Select the visibility helper offset.
07:F568   8   8   STZ $1F           ; No horizontal decrement.
07:F56A   8   8   LDA #$40
07:F56C   8   8   STA $1E           ; Subtract $40 per motion update from the vertical velocity.
07:F56E   8   8   REP #$20
07:F570  16   8   STZ $1A           ; Clear horizontal velocity.
07:F572  16   8   STZ $1C           ; Start with zero vertical velocity.
07:F574  16   8   LDA #$E677
07:F577  16   8   STA $20           ; Preserve this word without assuming its target bank.
07:F579  16   8   SEP #$20
07:F57B   8   8   LDA #$02
07:F57D   8   8   STA $01           ; Set the next state to two.
07:F57F   8   8   STZ $02
07:F581   8   8   RTL               ; Wait for another dispatch before testing range.
```

### 07:F582

Bypass the burst on range rejection

```asm
; Source    M   X   Instruction       Interpretation
07:F582   8   8   JSL $00D813       ; Compute carry from the two camera-relative bounds.
07:F586   8   8   BCC $07:F58F      ; Carry clear admits the record.
07:F588   8   8   LDA #$04
07:F58A   8   8   STA $01           ; Select retirement.
07:F58C   8   8   STA $02           ; Set a nonzero substate for direct removal on the next visit.
07:F58E   8   8   RTL
```

### 07:F58F

Grip suppression, motion and terrain

```asm
; Source    M   X   Instruction       Interpretation
07:F58F   8   8   SEP #$30
07:F591   8   8   LDA $7FCD6C       ; Read the byte also used by Mecha Arm.
07:F595   8   8   BNE $07:F5AE      ; Any nonzero value skips motion and terrain without comparing this slot address.
07:F597   8   8   JSL $00D919       ; Advance signed velocity and position.
07:F59B   8   8   REP #$20
07:F59D  16   8   STZ $29           ; Zero the horizontal offset and the adjacent byte.
07:F59F  16   8   LDA #$0008
07:F5A2  16   8   STA $2A           ; Overwrite the second byte with eight and clear the next byte.
07:F5A4  16   8   SEP #$20
07:F5A6   8   8   JSL $08CB5C       ; Query terrain at integer X and Y plus eight.
07:F5AA   8   8   CMP #$3E
07:F5AC   8   8   BEQ $07:F5B6      ; Only equality with $3E enters the burst.
07:F5AE   8   8   JSL $08C673       ; Advance the sequence on a miss or while held.
07:F5B2   8   8   JML $00D859       ; Tail-call the narrower visibility test.
```

### 07:F5B6

Begin staged retirement

```asm
; Source    M   X   Instruction       Interpretation
07:F5B6   8   8   LDA #$0A
07:F5B8   8   8   STA $27           ; Require ten successful fragment allocations.
07:F5BA   8   8   LDA #$04
07:F5BC   8   8   STA $01           ; Switch to state four.
07:F5BE   8   8   STZ $02           ; Clear the removal substate so the burst can run.
07:F5C0   8   8   RTL
```

### 07:F5C1

Choose removal, ordinary fragment or final request

```asm
; Source    M   X   Instruction       Interpretation
07:F5C1   8   8   LDX $02
07:F5C3   8   8   BNE $07:F619      ; Any nonzero substate goes directly to cleanup.
07:F5C5   8   8   SEP #$30
07:F5C7   8   8   LDA $27
07:F5C9   8   8   BNE $07:F5D7      ; Positive remaining count attempts one fragment.
07:F5CB   8   8   INC $02           ; Mark complete before the final allocation, even if that allocation fails.
07:F5CD   8   8   JSL $08E0F0       ; Attempt one further effect at the current coordinates.
07:F5D1   8   8   LDA #$23
07:F5D3   8   8   JML $00851E       ; Tail-call the CPU request handler after the helper returns.
```

### 07:F5D7

Reserve from the secondary pool

```asm
; Source    M   X   Instruction       Interpretation
07:F5D7   8   8   REP #$10          ; Use word indexes for absolute WRAM offsets.
07:F5D9   8  16   JSL $00DA97       ; Search the independent $20-byte slot pool.
07:F5DD   8  16   BEQ $07:F5E0      ; Z set means X is available.
07:F5DF   8  16   RTL               ; A failed attempt keeps the count for the next visit.
```

### 07:F5E0

Commit a single fragment

```asm
; Source    M   X   Instruction       Interpretation
07:F5E0   8  16   INC $0000,X       ; Mark the chosen slot active.
07:F5E3   8  16   LDA #$2B
07:F5E5   8  16   STA $000A,X       ; The secondary ID is $2B.
07:F5E8   8  16   LDA $27
07:F5EA   8  16   DEC A
07:F5EB   8  16   STA $27           ; Commit the post-decrement count n only after success.
07:F5ED   8  16   LSR A
07:F5EE   8  16   LSR A
07:F5EF   8  16   ORA #$80
07:F5F1   8  16   STA $000B,X       ; Parameter is $80 OR floor(n/4), producing two $82, four $81 and four $80 records.
07:F5F4   8  16   REP #$20
07:F5F6  16  16   LDA #$0000
07:F5F9  16  16   STZ $000C,X       ; Clear both bytes of the auxiliary word.
07:F5FC  16  16   LDA $05
07:F5FE  16  16   STA $0005,X       ; Copy integer X without the fractional byte.
07:F601  16  16   LDA $08
07:F603  16  16   STA $0008,X       ; Copy integer Y.
07:F606  16  16   SEP #$20
07:F608   8  16   LDA #$00
07:F60A   8  16   XBA               ; Zero the high accumulator byte for the index transfer.
07:F60B   8  16   LDA $27
07:F60D   8  16   TXY               ; Save the child address in Y.
07:F60E   8  16   TAX               ; X now indexes n from nine down to zero.
07:F60F   8  16   LDA $11
07:F611   8  16   ORA $E681,X       ; Combine the parent attributes with a mask from the data bank.
07:F614   8  16   TYX               ; Restore the child address.
07:F615   8  16   STA $0011,X       ; Write the resulting flags.
07:F618   8  16   RTL               ; End this dispatch even if n reached zero.
```

### 07:F619

Guarded decrement and release

```asm
; Source    M   X   Instruction       Interpretation
07:F619   8   8   LDA $7FCD80
07:F61D   8   8   BEQ $07:F624      ; A zero shared count stays zero.
07:F61F   8   8   DEC A
07:F620   8   8   STA $7FCD80       ; Store one less for either termination route.
07:F624   8   8   JML $00DB5C       ; Tail-call the common slot reset.
```

### 00:DB5C

Release the current record

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear activity and state.
00:DB60  16   8   STZ $02           ; Clear substate and its neighbor.
00:DB62  16   8   STZ $0E           ; Clear the visibility word. Other bytes may survive.
00:DB64  16   8   SEP #$20
00:DB66   8   8   RTL
```

### 00:D813

Retention window

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; Unsigned comparison after adding $40 admits X differences from -64 through 319.
00:D822  16   8   BCS $00:D831      ; Carry set short-circuits Y.
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Y must fall in the inclusive interval -64 through 287.
00:D831  16   8   SEP #$20          ; Return byte A with carry intact.
00:D833   8   8   RTL
```

### 00:D919

Signed 8.8 velocity update

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF        ; Limit the vertical decrement to a byte.
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Negating the difference gives old vertical velocity minus the decrement.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Apply the same rule to horizontal velocity.
00:D938  16   8   BRA $00:D9B0      ; Integrate before restoring the saved flags.
```

### 00:D9B0

Position integration

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A           ; Add horizontal velocity to the fraction and low integer byte.
00:D9B6  16   8   STA $04
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Propagate sign and carry into the high X byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract vertical velocity, moving downward by a quarter pixel on the first free update from rest.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Propagate sign and borrow to the high Y byte.
00:D9E1   8   8   PLP               ; Restore flags saved at $00:D919.
```

### 00:D9E2

Return from the motion path

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; Return at the original byte widths.
```

### 08:CB5C

Terrain query wrapper

```asm
; Source    M   X   Instruction       Interpretation
08:CB5C   8   8   JSR $CB60         ; Enter the local coordinate sampler.
08:CB5F   8   8   RTL
```

### 08:CB60

Switch to scratch direct page

```asm
; Source    M   X   Instruction       Interpretation
08:CB60   8   8   PHD
08:CB61   8   8   PHX
08:CB62   8   8   PHP
08:CB63   8   8   REP #$30
08:CB65  16  16   TDC
08:CB66  16  16   TAX               ; Keep the actor address in X.
08:CB67  16  16   LDA #$0000
08:CB6A  16  16   TCD               ; Use direct page zero for scratch words.
08:CB6B  16  16   SEP #$20
08:CB6D   8  16   BRA $08:CB76      ; Enter the ordinary signed displacement path.
```

### 08:CB76

Form the sample and read the code

```asm
; Source    M   X   Instruction       Interpretation
08:CB76   8  16   STZ $01
08:CB78   8  16   LDA $29,X
08:CB7A   8  16   BPL $08:CB7E      ; Sign extend the horizontal displacement.
08:CB7C   8  16   DEC $01
08:CB7E   8  16   CLC
08:CB7F   8  16   ADC $05,X         ; Add it to integer X.
08:CB81   8  16   STA $00
08:CB83   8  16   LDA $06,X
08:CB85   8  16   ADC $01
08:CB87   8  16   STA $01
08:CB89   8  16   STZ $03
08:CB8B   8  16   LDA $2A,X
08:CB8D   8  16   BPL $08:CB91      ; Sign extend the vertical displacement.
08:CB8F   8  16   DEC $03
08:CB91   8  16   CLC
08:CB92   8  16   ADC $08,X         ; Add it to integer Y.
08:CB94   8  16   STA $02
08:CB96   8  16   AND #$F0
08:CB98   8  16   STA $0A
08:CB9A   8  16   LDA $09,X
08:CB9C   8  16   ADC $03
08:CB9E   8  16   STA $03
08:CBA0   8  16   STA $0B
08:CBA2   8  16   LDA $00
08:CBA4   8  16   AND #$0F
08:CBA6   8  16   INC A
08:CBA7   8  16   STA $0C
08:CBA9   8  16   LDA $02
08:CBAB   8  16   AND #$0F
08:CBAD   8  16   INC A
08:CBAE   8  16   STA $0E
08:CBB0   8  16   REP #$20
08:CBB2  16  16   JSR $CC3C         ; Resolve the map offset from scratch coordinates.
08:CBB5  16  16   LDA $7E2800,X     ; Read the word used as the lookup index.
08:CBB9  16  16   TAY
08:CBBA  16  16   LDA $09C2
08:CBBD  16  16   STA $10           ; Copy the low and high address bytes.
08:CBBF  16  16   LDA $09C4
08:CBC2  16  16   STA $12           ; Copy the bank and adjacent byte.
08:CBC4  16  16   LDA [$10],Y       ; Fetch through the resulting long pointer plus Y.
08:CBC6  16  16   AND #$00FF        ; Retain only the low code byte.
08:CBC9  16  16   PLP               ; Restore the saved byte widths.
```

### 08:CBCA

Return to the actor direct page

```asm
; Source    M   X   Instruction       Interpretation
08:CBCA   8   8   PLX
08:CBCB   8   8   PLD               ; Restore the current record base.
08:CBCC   8   8   RTS
```

### 00:D859

Narrow visibility window

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; X range is -32 through 287.
00:D868  16   8   BCS $00:D879      ; Reject outside X before examining Y.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Y range is -16 through 239.
00:D877  16   8   BCC $00:D87E      ; Carry clear selects the visible case.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear visibility without ending the controller.
00:D87D   8   8   RTL
```

### 00:D87E

Visible case

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Mark the slot visible.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Use +$12, initialized to four here.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Pass to the visibility helper selected in bank $00.
```

### 00:DA97

Effect allocation

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30
00:DA99  16  16   LDX #$1818        ; Search from $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; Both bytes of the header must be zero.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Step by $20.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; Stop before $1D18, giving forty records.
00:DAAA  16  16   BCC $00:DA9C
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return nonzero on exhaustion.
00:DAB0   8  16   RTL
```

### 00:DAFF

Successful allocation

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Return byte A, word indexes and Z set.
00:DB01   8  16   RTL
```

### 80:D008

Independent effect pass

```asm
; Source    M   X   Instruction       Interpretation
80:D008   8   8   REP #$20
80:D00A  16   8   LDA #$1818        ; Start the $1818 pool.
80:D00D  16   8   TCD
80:D00E  16   8   SEP #$30
80:D010   8   8   LDA $00
80:D012   8   8   BEQ $80:D01F      ; Skip empty records.
80:D014   8   8   LDA #$80
80:D016   8   8   TRB $0E
80:D018   8   8   LDA $0A           ; Fetch the effect ID.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Double-ID indexing uses the effect table in bank $80.
80:D01F   8   8   REP #$21
80:D021  16   8   TDC
80:D022  16   8   ADC #$0020
80:D025  16   8   CMP #$1D18        ; Enforce the same upper bound as the allocator.
80:D028  16   8   BCC $80:D00D
80:D02A  16   8   SEP #$30
80:D02C   8   8   RTS
```

### 80:F7AE

Fragment bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F7AE   8   8   JSL $01F068       ; Dispatch to the independent fragment controller.
80:F7B2   8   8   RTS
```

### 01:F068

Fragment initialization gate

```asm
; Source    M   X   Instruction       Interpretation
01:F068   8   8   LDA $01
01:F06A   8   8   BEQ $01:F06F      ; Zero state selects setup.
01:F06C   8   8   JMP $F0F1         ; Existing fragments jump to the update body.
```

### 01:F06F

Fragment parameter consumption

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01           ; Mark the record initialized.
01:F071   8   8   REP #$20
01:F073  16   8   LDA #$EB38
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37
01:F07A  16   8   BNE $01:F07F      ; ID $2B retains the ordinary table selection.
01:F07C  16   8   LDA #$ED34
01:F07F  16   8   STA $0E
01:F081  16   8   REP #$10
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Mask off the high parameter bit before computing the record offset.
01:F088  16  16   ASL A             ; Start multiplying the remaining index by four.
```

### 08:E0F0

Last request preparation

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Invoke the CPU request path before reserving the last effect.
08:E0F7   8   8   REP #$20
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Stage X in scratch.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002         ; Stage Y in scratch.
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; Stage the effect configuration bytes.
08:E109  16   8   BRA $08:E0BF      ; Branch to the common allocator.
```

### 08:E0BF

Last effect is optional

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF  16   8   REP #$10
08:E0C1  16  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; Request one more effect slot.
08:E0C7   8  16   BNE $08:E0EE      ; Failure restores status without changing parent state.
08:E0C9   8  16   INC $0000,X
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; On success select effect ID two.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Install the staged parameter.
08:E0DD   8  16   STZ $0018,X
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X       ; Store the staged X.
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Store the staged Y.
08:E0EE  16  16   PLP               ; Restore the status saved by the request wrapper.
```

### 08:E0EF

Last effect return

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF   8   8   RTL               ; Return to the completion tail.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-mecha-arm.md`
- `XSharp.Enemies.X2/Enemies/Functional/MechaArm.cs`
- `docs/parity/native-code/x2/x2-actor-barrier-attacker.md`
- `docs/parity/native-code/x2/x2-actor-sole-solar.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`

## Open questions

- The supplied placement tuples contain no family 0 ID $0C. A dynamic creator, stage and named identity remain unresolved. In particular $07:BF57 requests another pool before writing ID $0C. A shared latch with Mecha Arm alone cannot establish ownership.
- The absolute OR table assumes the usual X2 data bank $06. The state words use program bank $07. Dispatcher and bridge addresses use the $80 mirror. The role of the word $E677 at +$20 and the origin of the shared count at $7F:CD80 remain open.
- Offsets describe successful calls under ordinary CPU status. Motion examples assume no external velocity or position writes. Calls are counted by dispatch, with no claim about on-screen timing. No emulator traces, full child lifetime or exact managed counterpart were verified.
