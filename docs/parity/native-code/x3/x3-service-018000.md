# X3 — Signed actor offset and request admission at weapon contact

The CPU producer at $01:8000 always reaches $01:8032. It takes integer actor X from D+$05, subtracts player X at $09DD with word wrap, and tests bit 15 of the difference. In binary mode the companion byte is clamp(floor(signed16(actorX - playerX) / 2), -127, 127). Differences of -1 and +1 produce -1 and 0. Saturation begins at -253 and +254, and the result never uses -128. The caller controls admission. In the $80 contact handler, column $12 omits the request and lock increment but still sets the same result bytes. The linked-object branch never calls this producer. X and Y are stacked at caller width before the producer switches to byte indices. No request payloads or playback data are included.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Calling actor direct page | +$05 | 2 | Integer horizontal coordinate in pixels, read as a word. The reviewed boss transition replaces its low byte immediately before the call. | `01:8008`, `13:E824` |
| Low WRAM | $09DD | 2 | Player integer X in pixels, subtracted before the signed half-distance calculation. | `01:800B` |
| Toxic Seahorse direct page | +$39 | 1 | Countdown byte. The transition that submits the request runs only on reaching zero. | `13:E816` |
| Low WRAM | $0000 | 2 | Weapon-slot address saved while X carries the special handler selector. | `04:CF13`, `04:CF1C`, `04:CFEC`, `04:D00F` |
| Low WRAM | $0004 | 1 | Primary contact result. Both special handlers clear it independently of request admission. | `04:D007`, `04:D030` |
| Low WRAM | $0005 | 1 | Secondary result incremented by the reflection handler even when the request was skipped. This is distinct from D+$05. | `04:D00A` |
| Weapon slot indexed by X | +$01 | 1 | Routine byte. Reflection selects 4 while the linked-object handlers select 6. | `04:CFF1`, `04:D014` |
| Weapon slot indexed by X | +$0A | 1 | Weapon column. Value $12 suppresses the reflection request. | `04:CFF7` |
| Weapon slot indexed by X | +$30 | 1 | Lock byte incremented on the same path as the reflection request. | `04:CFFE` |
| Receiver direct page | +$33 | 2 | Weapon address stored by the linked-object path. | `04:D028` |
| Weapon slot indexed by X | +$38 | 2 | Receiver direct-page address saved as the reciprocal link. | `04:D02B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `13:E82D` | `00 80 01` | encoded | `01:8000` | `13:E82C` | Long call after the actor rewrites the low byte of its X coordinate. |
| `04:D004` | `00 80 01` | encoded | `01:8000` | `04:D003` | Long call taken by the reflection handler except for column $12. |
| `04:CF35` | `00 80 01` | encoded | `01:8000` | `04:CF34` | Ordinary contact caller that relies on word Y surviving the request. |
| `04:CFE4` | `EC CF` | `04` | `04:CFEC` | `04:CF19` | Response $80 selects byte offset 0 in the program-bank table. |
| `04:CFE6` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Response $82 selects offset 2 and the linked-object handler. |
| `04:CFE8` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Response $84 selects offset 4 with the same code and a distinct saved selector. |
| `04:CFEA` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Response $86 selects offset 6 with the same code and a distinct saved selector. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:8000

Preserve caller state and handle a negative wrapped horizontal difference.

```asm
; Source    M   X   Instruction       Interpretation
01:8000   8   8   PHX               ; The shown caller has byte indices. A contact caller instead pushes both bytes of X and Y before the width change.
01:8001   8   8   PHY               ; Save Y with the same incoming index width as X.
01:8002   8   8   PHP               ; Save incoming status before changing either width.
01:8003   8   8   REP #$20          ; Select word A. The previously hidden high byte participates in the stack save.
01:8005  16   8   SEP #$10          ; Use byte indices for the companion byte and common writer.
01:8007  16   8   PHA               ; Retain the original accumulator word while calculating the displacement.
01:8008  16   8   LDA $05           ; Read the integer X word at the caller direct page. This is the receiver for the weapon-contact path.
01:800A  16   8   SEC               ; Subtract without an incoming borrow.
01:800B  16   8   SBC $09DD         ; Subtract player integer X as a 16-bit word. This routine does not adjust the sign using overflow.
01:800E  16   8   BPL $01:801E      ; Use the nonnegative path whenever the wrapped difference has bit 15 clear.
01:8010  16   8   LSR A             ; Discard bit 0. For a negative odd difference the result rounds down after restoring the sign bit.
01:8011  16   8   ORA #$8000        ; Reinsert bit 15 to implement an arithmetic right shift by one on the negative path.
01:8014  16   8   CMP #$FF81        ; Compare the signed half-distance to -127. The difference from this threshold fits a signed word.
01:8017  16   8   BPL $01:8027      ; Keep the computed value when it is at least -127.
01:8019  16   8   LDA #$FF81        ; Clamp more negative results to -127.
01:801C  16   8   BRA $01:8027      ; Join the common transfer into byte Y.
```

### 01:801E

Limit nonnegative differences and pass a signed byte to the shared writer.

```asm
; Source    M   X   Instruction       Interpretation
01:801E  16   8   LSR A             ; Logical shift of 0 through 32767 yields 0 through 16383.
01:801F  16   8   CMP #$007F        ; Compare with the positive limit of 127.
01:8022  16   8   BMI $01:8027      ; A negative compare result means the shifted value is below 127.
01:8024  16   8   LDA #$007F        ; Use 127 from a positive difference of 254 onward.
01:8027  16   8   TAY               ; TAY keeps the low byte because X and Y are byte-sized. Both negative paths also join here.
01:8028  16   8   PLA               ; Recover the input accumulator word before the common writer selects its low byte.
01:8029  16   8   BRA $01:8032      ; Always join $01:8032 with word A and byte Y. No occupancy or distance-based rejection occurs here.
```

### 13:E816

Toxic Seahorse commits its new low X byte before making a position-dependent request.

```asm
; Source    M   X   Instruction       Interpretation
13:E816   8   8   DEC $39           ; Decrement the action timer as a byte.
13:E818   8   8   BNE $13:E838      ; A nonzero result returns without the transition or request.
13:E81A   8   8   JSL $04BE35       ; The transition obtains a new selector from the shared generator.
13:E81E   8   8   AND #$07          ; Restrict the selector to 0 through 7.
13:E820   8   8   TAX
13:E821   8   8   LDA $ECEA,X       ; Read one byte from the eight positions indexed by X in the current data bank.
13:E824   8   8   STA $05           ; Only the low integer X byte changes here. The helper subsequently reads both bytes at +$05.
13:E826   8   8   LDA #$0A
13:E828   8   8   STA $03           ; Set the substate before the request. Its operand preparation is outside this block.
```

### 13:E82C

Use the new horizontal position at the byte-index call site.

```asm
; Source    M   X   Instruction       Interpretation
13:E82C   8   8   JSL $018000       ; The incoming M and X are byte-sized on this boss action path. The saved direct page remains the actor.
13:E830   8   8   DEC $09           ; The following decrement occurs after the position sample and uses byte A width.
13:E832   8   8   LDA #$11
13:E834   8   8   JSL $04B967       ; Run the pose change and then return.
13:E838   8   8   RTS
```

### 04:CF0B

Select the request-producing special handler by a zero-extended response offset.

```asm
; Source    M   X   Instruction       Interpretation
04:CF0B   8  16   LDA #$00          ; Prepare zero for the high accumulator byte.
04:CF0D   8  16   XBA               ; XBA puts zero in the hidden high byte so that a later TAX into word X zero-extends the selector.
04:CF0E   8  16   LDA $E4A5,Y       ; The weapon scan supplies a word Y offset into the row data. The response itself is one byte.
04:CF11   8  16   BPL $04:CF22      ; Nonnegative responses take the ordinary path instead of using the local handler table.
04:CF13   8  16   STX $0000         ; Save the word weapon-slot address before reusing X as a handler offset.
04:CF16   8  16   AND #$7F          ; Strip bit 7. The remaining value is already a byte offset and is not doubled.
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; Read a program-bank word from $04:CFE4 plus the offset. Only offset zero leads to the conditional request among the four reviewed words.
04:CF1C   8  16   LDX $0000         ; Restore the weapon address from scratch after either handler returns.
04:CF1F   8  16   JMP $CFA3         ; Join the result path without taking the ordinary HP subtraction.
```

### 04:CFEC

Decide whether the reflection handler submits a request.

```asm
; Source    M   X   Instruction       Interpretation
04:CFEC   8  16   LDX $0000         ; Recover the weapon address in word X. D remains the receiver, so the helper measures receiver X rather than weapon X.
04:CFEF   8  16   LDA #$04
04:CFF1   8  16   STA $0001,X       ; Set weapon routine 4 for both outcomes.
04:CFF4   8  16   STZ $0002,X       ; Clear the next weapon state before the eligibility test.
04:CFF7   8  16   LDA $000A,X       ; Read the weapon column byte.
04:CFFA   8  16   CMP #$12
04:CFFC   8  16   BEQ $04:D007      ; Column $12 bypasses both the +$30 increment and the request. It still reaches the result writes.
04:CFFE   8  16   INC $0030,X       ; Increment the weapon lock byte once for other columns. The subsequent payload load is omitted.
```

### 04:D003

Submit the eligible request and return the same reflection status on both paths.

```asm
; Source    M   X   Instruction       Interpretation
04:D003   8  16   JSL $018000       ; Call with byte A and word indices. PHX and PHY in the producer therefore each save two bytes.
04:D007   8  16   STZ $0004         ; Set the primary result to zero even when the request was skipped.
04:D00A   8  16   INC $0005         ; Increment the secondary result. The return path at $04:CFDD uses this byte to decide whether to set V.
04:D00D   8  16   RTS               ; Return to the special handler dispatcher in bank $04.
```

### 04:D00E

The other three verified table entries link two objects without invoking this request producer.

```asm
; Source    M   X   Instruction       Interpretation
04:D00E   8  16   TXY               ; Preserve the handler byte offset in word Y before recovering the slot.
04:D00F   8  16   LDX $0000         ; Read the word weapon-slot address saved by the dispatcher.
04:D012   8  16   LDA #$06
04:D014   8  16   STA $0001,X       ; Set weapon routine 6.
04:D017   8  16   LDA #$FF
04:D019   8  16   STA $0002,X       ; Write $FF into the weapon state byte.
04:D01C   8  16   TYA
04:D01D   8  16   STA $0003,X       ; Store the low byte of the original handler offset in weapon +$03.
04:D020   8  16   LDA #$0A
04:D022   8  16   STA $01           ; Set the receiver routine to $0A.
04:D024   8  16   REP #$20
04:D026  16  16   STA $33           ; The temporary word store is immediately overwritten by STX.
04:D028  16  16   STX $33           ; Save the weapon-slot address in the receiver at +$33.
04:D02A  16  16   TDC               ; Transfer the receiver direct-page base into word A.
04:D02B  16  16   STA $0038,X       ; Save the reciprocal receiver address in weapon +$38.
04:D02E  16  16   SEP #$20          ; Restore byte A without narrowing the index registers.
04:D030   8  16   STZ $0004         ; Clear the primary result without making a position request.
04:D033   8  16   RTS
```

### 04:CF34

Verify that the ordinary contact path still uses the wide row index after a request.

```asm
; Source    M   X   Instruction       Interpretation
04:CF34   8  16   JSL $018000       ; The caller enters with word indices. The common writer restores status at $01:8046 before PLY and PLX, so the original word Y is recovered.
04:CF38   8  16   LDA $27           ; Reload HP instead of relying on a preserved accumulator. The final PLX also recomputes N and Z.
04:CF3A   8  16   AND #$7F
04:CF3C   8  16   SEC               ; Set carry explicitly for the subtraction.
04:CF3D   8  16   SBC $E4A5,Y       ; Read the original selected damage byte using the restored word Y.
```

## Sources

- `docs/bosses/review/X3-BlizzardBuffalo-details.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/native-code/x3/x3-toxic-seahorse.md`
- `docs/parity/native-code/x3/x3-camera-scroll.md`
- `XSharp/Engine/NativeSounds.cs`
- `XSharp.Bosses.X3/BlizzardBuffalo.cs`

## Open questions

- The arithmetic assumes binary mode and the low WRAM mapping used by the reviewed callers. The routine does not clear decimal mode or select a new data bank. A large coordinate difference wraps modulo 65536 before the sign test.
- This covers CPU-side admission and the join into the common writer. Payload loads are omitted. Consumer timing, queue contention, hardware behavior and playback were not tested.
- BaseEngine.PlayNativeSound in XSharp/Engine/NativeSounds.cs has no actor-to-player offset parameter. The Blizzard Buffalo adapter supplies a context and optional channel, so these call sites alone cannot establish equivalent position handling.
- Only the verified indexed handler offsets 0, 2, 4 and 6 are described. The dispatch masks bit 7 but does not check alignment or bounds. No other response codes are inferred.
