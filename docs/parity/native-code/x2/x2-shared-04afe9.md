# X2 — Magna Centipede grab handshake, struggle deadline and grip pulse

Entry `$04:AFE9` at file offset `$022FE9` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $34 body or its indicated companion. Body action $10 uses eight explicit phases. The pull must first publish a nonzero reply. The grip caches 33 minus current masked HP as an escape threshold. Its sixty-count deadline is tested before advancing the marker, repositioning the player and counting edges. Surviving that deadline increments a capped drain level and starts the pulse. The throw script consumes its cue before the next marker is loaded.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $34 role 0 | +$03 | 1 | Even phase offsets. The ordinary sequence is 0, 2, 12, 4, 6, 8, 14, 10. | `04:AFD4`, `04:AFEB`, `04:AFFC`, `04:B012`, `04:B02F`, `04:B03F`, `04:B07B`, `04:B09D`, `04:B0B4` |
| Type 3 ID $34 role 0 | +$0F | 1 | Marker. Bit seven ends a phase, bit six requests the throw and bit four suppresses positioning. | `04:AFF6`, `04:B08B`, `04:B097`, `04:B0AE`, `04:B0BB`, `04:B622` |
| Type 3 ID $34 role 0 | +$27 | 1 | Body HP in low seven bits when calculating the escape target. | `04:B01A`, `04:B01C` |
| Type 3 ID $34 role 0 | +$34 | 1 | Pull timeout 120, grip and pulse intervals 60 apiece. | `04:B016`, `04:B029`, `04:B039`, `04:B043`, `04:B072`, `04:B0A1` |
| Type 3 ID $34 role 0 | +$36 | 1 | Arrival bit seven and capture bit zero. Phase four tests the entire byte. | `04:AFEF`, `04:B00C`, `04:B5FA` |
| Type 3 ID $34 role 0 | +$37 | 1 | Count of struggle edges, reused as pulse amplitude. | `04:B018`, `04:B045`, `04:B670`, `04:B67A`, `04:B67F`, `04:B684` |
| Type 3 ID $34 role 0 | +$38 | 1 | Signed pulse step of sixteen in either direction. | `04:B049`, `04:B682`, `04:B68A`, `04:B69A` |
| Type 3 ID $34 role 0 | +$39 | 1 | Cumulative drain level, normally zero through four. | `04:B04B`, `04:B04F`, `04:B053` |
| Type 3 ID $34 role 0 | +$3A | 1 | Cached threshold 33 minus masked HP. | `04:B024`, `04:B67C` |
| Low WRAM | $09DD | 2 | Player integer X. | `04:B60A`, `04:B646` |
| Low WRAM | $09E0 | 2 | Player integer Y. | `04:B61A`, `04:B662` |
| Low WRAM | $0A12 | 2 | Two fresh-input bytes. | `04:B668`, `04:B66B` |
| Low WRAM | $0A41 | 1 | Bit six toggles per counted edge. | `04:B672`, `04:B677` |
| Low WRAM | $1FAC | 1 | Pulse mirror. Cleared on the transition to throw. | `04:B076`, `04:B69E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:AFD9` | `E9 AF` | `04` | `04:AFE9` | `04:AFD6` | Grab phase offset $00. |
| `04:AFDB` | `F6 AF` | `04` | `04:AFF6` | `04:AFD6` | Grab phase offset $02. |
| `04:AFDD` | `0C B0` | `04` | `04:B00C` | `04:AFD6` | Grab phase offset $04. |
| `04:AFDF` | `39 B0` | `04` | `04:B039` | `04:AFD6` | Grab phase offset $06. |
| `04:AFE1` | `72 B0` | `04` | `04:B072` | `04:AFD6` | Grab phase offset $08. |
| `04:AFE3` | `8B B0` | `04` | `04:B08B` | `04:AFD6` | Grab phase offset $0A. |
| `04:AFE5` | `97 B0` | `04` | `04:B097` | `04:AFD6` | Grab phase offset $0C. |
| `04:AFE7` | `AE B0` | `04` | `04:B0AE` | `04:AFD6` | Grab phase offset $0E. |
| `04:AFF4` | `52 B3` | `04` | `04:B352` | `04:AFF3` | Request selector $0E. |
| `04:B001` | `1E 85 00` | encoded | `00:851E` | `04:B000` | Request cue $72. |
| `04:B007` | `52 B3` | `04` | `04:B352` | `04:B006` | Request selector $13. |
| `04:B00A` | `94 B3` | `04` | `04:B394` | `04:B009` | Advance the body script. |
| `04:B027` | `F4 B5` | `04` | `04:B5F4` | `04:B026` | Issue capture and place the player. |
| `04:B034` | `52 B3` | `04` | `04:B352` | `04:B033` | Select recovery $0F. |
| `04:B037` | `94 B3` | `04` | `04:B394` | `04:B036` | Advance once even on the selector-change visit. |
| `04:B058` | `52 B3` | `04` | `04:B352` | `04:B057` | Request selector $11. |
| `04:B05B` | `94 B3` | `04` | `04:B394` | `04:B05A` | Load any new marker before positioning. |
| `04:B05E` | `20 B6` | `04` | `04:B620` | `04:B05D` | Place the player according to that marker. |
| `04:B061` | `68 B6` | `04` | `04:B668` | `04:B060` | Count fresh input and compare with the cached threshold. |
| `04:B06C` | `52 B3` | `04` | `04:B352` | `04:B06B` | Request selector $0F. |
| `04:B06F` | `0B B7` | `04` | `04:B70B` | `04:B06E` | Clear the capture bit and invoke the common release. |
| `04:B080` | `52 B3` | `04` | `04:B352` | `04:B07F` | Request throw selector $14. |
| `04:B083` | `7F B6` | `04` | `04:B67F` | `04:B082` | Update output and any peak cue. |
| `04:B086` | `94 B3` | `04` | `04:B394` | `04:B085` | Advance the body marker. |
| `04:B089` | `20 B6` | `04` | `04:B620` | `04:B088` | Place X using that updated marker. |
| `04:B092` | `8F B3` | `04` | `04:B38F` | `04:B091` | Enter action zero and reset phase. |
| `04:B095` | `94 B3` | `04` | `04:B394` | `04:B094` | Continue the recovery script. |
| `04:B0A4` | `17 B3` | `04` | `04:B317` | `04:B0A3` | Attempt a pull role. |
| `04:B0A9` | `52 B3` | `04` | `04:B352` | `04:B0A8` | Start selector $10 without checking the allocation result. |
| `04:B0AC` | `94 B3` | `04` | `04:B394` | `04:B0AB` | Advance the selector before a later visit tests it again. |
| `04:B0B9` | `52 B3` | `04` | `04:B352` | `04:B0B8` | Request $0F without advancing yet. |
| `04:B0C0` | `14 B7` | `04` | `04:B714` | `04:B0BF` | Request role three before this script advances. |
| `04:B0C3` | `94 B3` | `04` | `04:B394` | `04:B0C2` | Advance and publish the new marker. |
| `04:B0C6` | `20 B6` | `04` | `04:B620` | `04:B0C5` | Update the player only when bit four of that new marker is clear. |
| `04:B5F5` | `AC DB 08` | encoded | `08:DBAC` | `04:B5F4` | Request the player capture transition. |
| `04:B694` | `1E 85 00` | encoded | `00:851E` | `04:B693` | Issue command $73. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CEF6` | `034EF6` | `04:B62D` | 4 | 2 | 2 | 8 | Four signed offset pairs. Only the low byte is taken here. |
| `06:CEF7` | `034EF7` | `04:B649` | 4 | 2 | 2 | 8 | Low Y bytes plus adjacent overread. The final adjacent byte is discarded. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:AFD4

Existing grab dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:AFD4   8   8   LDX $03           ; Load the even phase byte.
04:AFD6   8   8   JMP ($AFD9,X)     ; Jump through the local phase table.
```

### 04:AFE9

Grab opening.

```asm
; Source    M   X   Instruction       Interpretation
04:AFE9   8   8   LDA #$02
04:AFEB   8   8   STA $03           ; Switch to phase two.
04:AFED   8   8   LDA #$80
04:AFEF   8   8   TRB $36           ; Clear only the arrival bit.
04:AFF1   8   8   LDA #$0E
04:AFF3   8   8   JMP $B352         ; Request selector $0E.
```

### 04:AFF6

End of first windup.

```asm
; Source    M   X   Instruction       Interpretation
04:AFF6   8   8   LDA $0F
04:AFF8   8   8   BPL $04:B009      ; A nonnegative marker repeats the script.
04:AFFA   8   8   LDA #$0C
04:AFFC   8   8   STA $03           ; Switch to phase twelve.
04:AFFE   8   8   LDA #$72
04:B000   8   8   JSL $00851E       ; Request cue $72.
04:B004   8   8   LDA #$13
04:B006   8   8   JMP $B352         ; Request selector $13.
```

### 04:B009

First windup still active.

```asm
; Source    M   X   Instruction       Interpretation
04:B009   8   8   JMP $B394         ; Advance the body script.
```

### 04:B00C

Consume a helper reply before touching the timeout.

```asm
; Source    M   X   Instruction       Interpretation
04:B00C   8   8   LDA $36           ; Read all eight bits, with no mask.
04:B00E   8   8   BEQ $04:B029      ; Only zero goes to the timeout.
04:B010   8   8   LDA #$06
04:B012   8   8   STA $03           ; Start phase six.
04:B014   8   8   LDA #$3C
04:B016   8   8   STA $34           ; Load sixty.
04:B018   8   8   STZ $37           ; Clear the struggle count.
04:B01A   8   8   LDA $27
04:B01C   8   8   AND #$7F          ; Mask off the freshness bit.
04:B01E   8   8   EOR #$FF          ; Negate the remaining HP.
04:B020   8   8   INC A
04:B021   8   8   CLC
04:B022   8   8   ADC #$21          ; Add 33 to obtain the escape target.
04:B024   8   8   STA $3A
04:B026   8   8   JMP $B5F4         ; Issue capture and place the player.
```

### 04:B029

No reply or pull timeout.

```asm
; Source    M   X   Instruction       Interpretation
04:B029   8   8   DEC $34           ; Decrement the body timer.
04:B02B   8   8   BNE $04:B036      ; Advance the current script while waiting.
04:B02D   8   8   LDA #$0A
04:B02F   8   8   STA $03           ; On expiry enter phase ten.
04:B031   8   8   LDA #$0F
04:B033   8   8   JSR $B352         ; Select recovery $0F.
04:B036   8   8   JMP $B394         ; Advance once even on the selector-change visit.
```

### 04:B039

Grip expiry takes priority over escape.

```asm
; Source    M   X   Instruction       Interpretation
04:B039   8   8   DEC $34           ; Spend a visit before counting another edge.
04:B03B   8   8   BNE $04:B05A      ; Keep holding on a nonzero result.
04:B03D   8   8   LDA #$08
04:B03F   8   8   STA $03           ; Switch to the pulse phase.
04:B041   8   8   LDA #$3C
04:B043   8   8   STA $34           ; Reload sixty.
04:B045   8   8   STZ $37           ; Clear the amplitude.
04:B047   8   8   LDA #$10
04:B049   8   8   STA $38           ; Seed a positive sixteen step.
04:B04B   8   8   INC $39           ; Increment the cumulative drain level.
04:B04D   8   8   LDA #$04
04:B04F   8   8   CMP $39
04:B051   8   8   BCS $04:B055      ; Retain ordinary levels through four.
04:B053   8   8   STA $39           ; Clamp above four.
04:B055   8   8   LDA #$11
04:B057   8   8   JMP $B352         ; Request selector $11.
```

### 04:B05A

Grip continuation and early release.

```asm
; Source    M   X   Instruction       Interpretation
04:B05A   8   8   JSR $B394         ; Load any new marker before positioning.
04:B05D   8   8   JSR $B620         ; Place the player according to that marker.
04:B060   8   8   JSR $B668         ; Count fresh input and compare with the cached threshold.
04:B063   8   8   BCC $04:B071      ; Carry clear keeps the grip.
04:B065   8   8   LDA #$0A
04:B067   8   8   STA $03           ; Escape switches to recovery.
04:B069   8   8   LDA #$0F
04:B06B   8   8   JSR $B352         ; Request selector $0F.
04:B06E   8   8   JMP $B70B         ; Clear the capture bit and invoke the common release.
```

### 04:B071

Grip retained.

```asm
; Source    M   X   Instruction       Interpretation
04:B071   8   8   RTS               ; Return without changing phase.
```

### 04:B072

End of the pulse interval.

```asm
; Source    M   X   Instruction       Interpretation
04:B072   8   8   DEC $34           ; Spend one of sixty counts.
04:B074   8   8   BNE $04:B082      ; Nonterminal visits perform the pulse update.
04:B076   8   8   STZ $1FAC         ; Clear the global output.
04:B079   8   8   LDA #$0E
04:B07B   8   8   STA $03           ; Enter phase fourteen.
04:B07D   8   8   LDA #$14
04:B07F   8   8   JMP $B352         ; Request throw selector $14.
```

### 04:B082

Pulse continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:B082   8   8   JSR $B67F         ; Update output and any peak cue.
04:B085   8   8   JSR $B394         ; Advance the body marker.
04:B088   8   8   JMP $B620         ; Place X using that updated marker.
```

### 04:B08B

Recovery completion.

```asm
; Source    M   X   Instruction       Interpretation
04:B08B   8   8   LDA $0F
04:B08D   8   8   BPL $04:B094      ; A nonnegative marker delays the return.
04:B08F   8   8   LDA #$00
04:B091   8   8   JMP $B38F         ; Enter action zero and reset phase.
```

### 04:B094

Delayed completion.

```asm
; Source    M   X   Instruction       Interpretation
04:B094   8   8   JMP $B394         ; Continue the recovery script.
```

### 04:B097

Second windup end and helper request.

```asm
; Source    M   X   Instruction       Interpretation
04:B097   8   8   LDA $0F
04:B099   8   8   BPL $04:B0AB      ; Wait for marker bit seven.
04:B09B   8   8   LDA #$04
04:B09D   8   8   STA $03           ; Enter phase four.
04:B09F   8   8   LDA #$78
04:B0A1   8   8   STA $34           ; Load the body timer with 120.
04:B0A3   8   8   JSR $B317         ; Attempt a pull role.
04:B0A6   8   8   LDA #$10
04:B0A8   8   8   JMP $B352         ; Start selector $10 without checking the allocation result.
```

### 04:B0AB

Second windup continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:B0AB   8   8   JMP $B394         ; Advance the selector before a later visit tests it again.
```

### 04:B0AE

Throw completion.

```asm
; Source    M   X   Instruction       Interpretation
04:B0AE   8   8   LDA $0F
04:B0B0   8   8   BPL $04:B0BB      ; Test the old end marker before the launch cue.
04:B0B2   8   8   LDA #$0A
04:B0B4   8   8   STA $03           ; Switch to recovery.
04:B0B6   8   8   LDA #$0F
04:B0B8   8   8   JMP $B352         ; Request $0F without advancing yet.
```

### 04:B0BB

One throw request and marker handoff.

```asm
; Source    M   X   Instruction       Interpretation
04:B0BB   8   8   BIT $0F           ; Read V from bit six of the current marker.
04:B0BD   8   8   BVC $04:B0C2      ; Skip launch while clear.
04:B0BF   8   8   JSR $B714         ; Request role three before this script advances.
04:B0C2   8   8   JSR $B394         ; Advance and publish the new marker.
04:B0C5   8   8   JMP $B620         ; Update the player only when bit four of that new marker is clear.
```

### 04:B5F4

Initial capture coordinates.

```asm
; Source    M   X   Instruction       Interpretation
04:B5F4   8   8   JSL $08DBAC       ; Request the player capture transition.
04:B5F8   8   8   LDA #$01
04:B5FA   8   8   TSB $36           ; Set the low bit without clearing the arrival reply.
04:B5FC   8   8   REP #$21
04:B5FE  16   8   LDA #$0018
04:B601  16   8   BIT $32           ; Word BIT takes the facing flag from +$33.
04:B603  16   8   BVC $04:B608
04:B605  16   8   LDA #$FFE8        ; Choose −24 instead of +24 for right-facing.
04:B608  16   8   ADC $05
04:B60A  16   8   STA $09DD         ; Publish the grip X integer.
04:B60D  16   8   LDA #$FFD5
04:B610  16   8   BIT $32           ; Read inversion from the same orientation byte.
04:B612  16   8   BPL $04:B617
04:B614  16   8   LDA #$002B        ; Inversion selects +43 instead of −43.
04:B617  16   8   CLC
04:B618  16   8   ADC $08
04:B61A  16   8   STA $09E0         ; Publish the grip Y integer.
04:B61D  16   8   SEP #$20
04:B61F   8   8   RTS
```

### 04:B620

Marker-indexed signed grip offsets.

```asm
; Source    M   X   Instruction       Interpretation
04:B620   8   8   REP #$20
04:B622  16   8   LDA $0F
04:B624  16   8   BIT #$0010        ; Bit four blocks both writes.
04:B627  16   8   BNE $04:B665
04:B629  16   8   AND #$000F        ; Use the low nibble directly as a byte index.
04:B62C  16   8   TAX
04:B62D  16   8   LDA $CEF6,X       ; Read a word beginning at the X component.
04:B630  16   8   AND #$00FF        ; Keep only its first byte.
04:B633  16   8   BIT #$0080
04:B636  16   8   BEQ $04:B63B
04:B638  16   8   ORA #$FF00        ; Sign extend a negative X offset.
04:B63B  16   8   BIT $32
04:B63D  16   8   BVC $04:B643      ; V clear keeps X. V set reflects it.
04:B63F  16   8   EOR #$FFFF
04:B642  16   8   INC A
04:B643  16   8   CLC
04:B644  16   8   ADC $05
04:B646  16   8   STA $09DD         ; Publish integer X.
04:B649  16   8   LDA $CEF7,X       ; The second word overlaps the first by one byte.
04:B64C  16   8   AND #$00FF        ; Keep only the low byte, discarding the adjacent read.
04:B64F  16   8   BIT #$0080
04:B652  16   8   BEQ $04:B657
04:B654  16   8   ORA #$FF00        ; Sign extend negative Y.
04:B657  16   8   BIT $32
04:B659  16   8   BPL $04:B65F      ; N set reflects Y.
04:B65B  16   8   EOR #$FFFF
04:B65E  16   8   INC A
04:B65F  16   8   CLC
04:B660  16   8   ADC $08
04:B662  16   8   STA $09E0         ; Publish integer Y.
04:B665  16   8   SEP #$20
04:B667   8   8   RTS
```

### 04:B668

Struggle edges and threshold.

```asm
; Source    M   X   Instruction       Interpretation
04:B668   8   8   LDA $0A12
04:B66B   8   8   ORA $0A13         ; OR both fresh-input bytes.
04:B66E   8   8   BEQ $04:B67A      ; A zero input skips only the increment and flip.
04:B670   8   8   INC $37           ; Increment once for any nonzero result.
04:B672   8   8   LDA $0A41
04:B675   8   8   EOR #$40          ; Toggle player bit six.
04:B677   8   8   STA $0A41
04:B67A   8   8   LDA $37
04:B67C   8   8   CMP $3A           ; Compare even without a new input. Carry set permits escape.
04:B67E   8   8   RTS
```

### 04:B67F

Triangular pulse and peak cue.

```asm
; Source    M   X   Instruction       Interpretation
04:B67F   8   8   LDA $37
04:B681   8   8   CLC
04:B682   8   8   ADC $38           ; Add the signed step modulo 256.
04:B684   8   8   STA $37
04:B686   8   8   BNE $04:B68C
04:B688   8   8   LDX #$10          ; At zero reverse towards positive.
04:B68A   8   8   STX $38
04:B68C   8   8   CMP #$70          ; Test for the peak 112.
04:B68E   8   8   BNE $04:B69C
04:B690   8   8   PHA               ; Preserve the amplitude across the command.
04:B691   8   8   LDA #$73
04:B693   8   8   JSL $00851E       ; Issue command $73.
04:B697   8   8   PLA
04:B698   8   8   LDX #$F0          ; Reverse with signed −16.
04:B69A   8   8   STX $38
04:B69C   8   8   ORA #$03          ; Force the low two output bits high.
04:B69E   8   8   STA $1FAC         ; Store the value after the peak test.
04:B6A1   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-magna-centipede.md`
- `docs/parity/native-code/x2/x2-shared-04b538.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/bosses/review/magna-centipede/Capture.md`
- `docs/bosses/review/magna-centipede/Timing.md`
- `XSharp.Bosses.X2/MagnaCentipedeCapture.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeCaptureControl.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeControl.cs`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeAnimation.cs`
- `XSharp.Tests/X2MagnaCentipedeCaptureTests.cs`
- `XSharp.Tests/X2MagnaCentipedeControlTests.cs`
- `docs/parity/native-code/x2/x2-shared-04b6a2.md`
- `tools/parity/test_x2_bank04_pull.py`

## Open questions

- Start at the first action-$10 dispatch with body (7616,1467), player (7636,1424), HP 32 and 16. As in the $04:B254 test, the fixed target is four pixels right of X. Run the body and linked roles in $00:D1C1 order. The charge cue is on 56, role-two request on 89 and capture on 91. Player command $96 and body flags $81 appear then. The first post-capture body visit uses marker zero and places the player at (7642,1424).
- At 151 with no struggle edges the first drain level is set and the pulse starts from zero. The first output at 152 is $13. Peak $73 and its cue occur on 158, 172, 186 and 200. The terminal visit at 211 clears $1FAC and enters phase fourteen. On 235 the new $46 marker places the player at (7614,1433). On 236 that existing marker requests role three and advances to $10, suppressing the new grip write. This pulse measurement concerns WRAM and CPU command order only.
- Apply HP 1, 16 and 32 with bit seven also set. The thresholds are 32, 17 and 1. Nonzero in either or both fresh-button bytes increments the count only once per visit and toggles $0A41 bit six. A preexisting sufficient count can finish on a visit starting with two remaining, even with no new edge. A visit starting with one selects the drain first. The request counter is capped at four for ordinary inputs. If role two cannot be allocated, the body still waits 120 visits. The expiry path selects $0F and advances its script once in the same visit.
- MagnaCentipedeControl.Grab preserves the regular threshold and pulse cadence. It uses a separate CaptiveArrived value while the native phase-four check accepts any nonzero +$36, including bit zero left behind by an incomplete release. The probes exercise ordinary arrival and the full-pool timeout. They do not establish which stale flag combinations are reachable during normal gameplay.
