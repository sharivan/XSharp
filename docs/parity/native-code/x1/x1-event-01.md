# X1 — Unplaced camera window event and its six-byte descriptor

X1 USA 1.0, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. The type 2 selector $01 uses the word at $80:F5B2 and the JSL veneer at $80:F5FB. Its first visit either retires on any nonzero $1F2C or claims that byte and marks the slot $FF. Every admitted update computes two horizontal bounds from foreground X, builds a scanline list from the low byte of $0160 minus foreground Y and appends six bytes starting at $0AA1 plus the old $0AA0. The payload resembles an indirect HDMA window configuration, but the ordinary $80:8289 reader expects an active byte followed by six parameters at a seven-byte stride. That mismatch prevents assuming a visible window. No placements occur in the thirteen X1 streams surveyed by the repository.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event slot at D | +$00 | 1 | Status byte of a 16-byte type 2 slot. On admission $FF satisfies both $80:D3BB's nonzero test and $80:D3DC's sign-bit test. The walkers step from $1D08 to $1DF8 inclusive. | `81:F776` |
| Event slot at D | +$01 | 1 | Phase. Zero attempts admission, any nonzero value skips the gate on later calls. | `81:F762`, `81:F764`, `81:F766` |
| Event slot at D | +$0C | 2 | Optional bank $7E marker address used only by the common release target. A nonzero pointer causes one byte there to be cleared before the slot words at +$00, +$02 and +$0E are zeroed. | `81:F76D` |
| Low WRAM | $1F2C | 1 | Shared gate tested as a complete byte. Zero is incremented to one, any other initial value causes immediate retirement. | `81:F768`, `81:F76B`, `81:F771` |
| Low WRAM | $1E4D | 2 | Foreground X in whole pixels. For ordinary stage positions X <= $0800 or X >= $0B60 produces ($FF,0). Inside that range the bytes are max(0,$0900-X) and min(255,$0B60-X). | `81:F77A`, `81:F79F` |
| Low WRAM | $1E50 | 2 | Foreground Y in whole pixels. Only the low byte of 352 minus this word survives the width change. | `81:F7CD`, `81:F7D0` |
| Low WRAM | $0000 | 1 | First horizontal byte. The zero write at $81:F798 also clears $0001. | `81:F78E`, `81:F798`, `81:F7BD`, `81:F842` |
| Low WRAM | $0002 | 1 | Second horizontal byte, either a clipped right edge or zero for the inverted pair. | `81:F793`, `81:F7AD`, `81:F7B4`, `81:F7C0`, `81:F848` |
| Working list $0B22 | +$00 | 1 | First count. Three-byte entries comprise a count followed by a two-byte pointer. Zero counts can occur before the final terminator. | `81:F7E7`, `81:F801` |
| Working list $0B22 | +$01 | 2 | First pointer is $0ADE in either branch, selecting the zero pair after the conditional list copy. | `81:F7F2`, `81:F831` |
| Working list $0B22 | +$03 | 1 | Second count, either r - 128, 127 or the low byte of 224 - u. | `81:F7D9`, `81:F80F`, `81:F826` |
| Working list $0B22 | +$04 | 2 | Second pointer selects $0ADE for r >= 128, otherwise $0AE0. | `81:F7F5`, `81:F837` |
| Working list $0B22 | +$06 | 1 | Third count. A zero here ends the two-count form. | `81:F7E2`, `81:F818`, `81:F829` |
| Working list $0B22 | +$07 | 2 | Third pointer is always $0AE0, independent of its count. | `81:F7FB`, `81:F83A` |
| Working list $0B22 | +$09 | 1 | Trailing zero in the three-record construction. The shorter branch already stored zero at +$06. | `81:F7EA`, `81:F81B` |
| Working list $0B22 | +$0C | 2 | Pair of zero bytes. After the $50-byte copy from $0B22 to $0AD2 this pair occupies $0ADE. | `81:F83D` |
| Working list $0B22 | +$0E | 2 | Calculated horizontal bytes, first then second. Copied location is $0AE0. | `81:F845`, `81:F84B` |
| Low WRAM | $0AA0 | 1 | Unsigned byte cursor, advanced by six modulo 256. This handler does not check the end of the descriptor area. | `81:F84E`, `81:F86F`, `81:F871` |
| $0AA1 plus cursor | +$00 | 2 | Literal bytes $41 and $26. An indirect mode and window destination interpretation depends on how this sequence is aligned to a consumer. | `81:F853`, `81:F858` |
| $0AA1 plus cursor | +$02 | 3 | Three separate byte stores form $00:0AD2. This is a runtime WRAM address, not a ROM pointer operand. | `81:F85D`, `81:F862`, `81:F867` |
| $0AA1 plus cursor | +$05 | 1 | Final zero. It would select indirect bank zero if the six bytes were consumed as a contiguous channel payload. | `81:F86A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5FC` | `62 F7 81` | encoded | `81:F762` | `80:F5FB` | The two-byte entry for selector $01 resolves to this long-call veneer followed by RTS. |
| `81:F76E` | `87 83 82` | encoded | `82:8387` | `81:F76D` | Long tail transfer to the shared slot cleanup on a nonzero initial gate. Its RTL returns directly to the veneer. |
| `81:F7C4` | `C7 F7` | `81` | `81:F7C7` | `81:F7C3` | Program-bank call from the horizontal clipping code to the list and descriptor producer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F5FB

The $01 directory veneer follows the two-byte dispatch entry at $80:F5B2. Both slot walkers set byte widths before the indexed call.

```asm
; Source    M   X   Instruction       Interpretation
80:F5FB   8   8   JSL $81F762       ; Long call with D pointing to a 16-byte type 2 event slot. The normal path returns M8/X8.
80:F5FF   8   8   RTS               ; Return to the bank $80 slot walker. The retirement path leaves X16, which does not affect RTS.
```

### 81:F762

First update tests the entire shared gate byte.

```asm
; Source    M   X   Instruction       Interpretation
81:F762   8   8   LDA $01           ; Load the slot phase. The handler never reads the subtype at +$0B.
81:F764   8   8   BNE $81:F778      ; Any nonzero phase bypasses acquisition and goes straight to the camera calculation.
81:F766   8   8   INC $01           ; Advance from phase 0 to 1 before testing the gate.
81:F768   8   8   LDA $1F2C         ; Read all eight bits of $1F2C. Other code can also use this byte.
81:F76B   8   8   BEQ $81:F771      ; Only a completely clear gate allows admission.
81:F76D   8   8   JML $828387       ; Tail jump to the common event release. No list or descriptor is written on this path.
```

### 81:F771

Admit once, then derive the left edge when the camera is left of $0900.

```asm
; Source    M   X   Instruction       Interpretation
81:F771   8   8   INC $1F2C         ; The observed zero becomes one. No matching decrement occurs here.
81:F774   8   8   LDA #$FF
81:F776   8   8   STA $00           ; Write $FF to the event status. This passes both the nonzero and sign-bit slot filters.
81:F778   8   8   REP #$20          ; Use a 16-bit accumulator for foreground scroll arithmetic.
81:F77A  16   8   LDA $1E4D         ; Load the foreground left edge in world pixels.
81:F77D  16   8   SEC
81:F77E  16   8   SBC #$0900
81:F781  16   8   BPL $81:F798      ; For X at least $0900, take the right-edge path with M16.
81:F783  16   8   EOR #$FFFF
81:F786  16   8   INC A             ; Negate the negative difference to get $0900 minus X.
81:F787  16   8   CMP #$0100
81:F78A  16   8   BPL $81:F7B9      ; A gap of at least 256 falls outside the horizontal interval, including X = $0800.
81:F78C  16   8   SEP #$20
81:F78E   8   8   STA $0000         ; For X = $0801 through $08FF, store the positive gap as the first byte.
81:F791   8   8   LDA #$FF
81:F793   8   8   STA $0002         ; Set the second byte to $FF.
81:F796   8   8   BRA $81:F7B7      ; Bypass the other horizontal cases.
```

### 81:F798

Right edge for camera X at least $0900.

```asm
; Source    M   X   Instruction       Interpretation
81:F798  16   8   STZ $0000         ; Zero both bytes at absolute $0000 with one word write. Only the low byte feeds the pair.
81:F79B  16   8   LDA #$0B60
81:F79E  16   8   SEC
81:F79F  16   8   SBC $1E4D         ; Compute $0B60 minus foreground X.
81:F7A2  16   8   BMI $81:F7B9      ; A negative difference uses the outside pair.
81:F7A4  16   8   BEQ $81:F7B9      ; Equality is also outside.
81:F7A6  16   8   CMP #$0100
81:F7A9  16   8   SEP #$20          ; Switch to byte stores while preserving the comparison sign.
81:F7AB   8   8   BPL $81:F7B2      ; A gap of at least 256 saturates the second byte at $FF.
81:F7AD   8   8   STA $0002         ; A smaller positive difference is stored directly.
81:F7B0   8   8   BRA $81:F7B7      ; Join the accepted interval path.
```

### 81:F7B2

Saturate the upper bound and join the in-range cases.

```asm
; Source    M   X   Instruction       Interpretation
81:F7B2   8   8   LDA #$FF
81:F7B4   8   8   STA $0002         ; Set the second byte to $FF.
81:F7B7   8   8   BRA $81:F7C3      ; Keep both scratch bytes and build the list.
```

### 81:F7B9

Outside the horizontal interval.

```asm
; Source    M   X   Instruction       Interpretation
81:F7B9  16   8   SEP #$20          ; Outside branches arrive in M16. Restore byte operations.
81:F7BB   8   8   LDA #$FF
81:F7BD   8   8   STA $0000         ; First byte $FF.
81:F7C0   8   8   STZ $0002         ; Second byte zero. The inverted pair does not retire the event.
```

### 81:F7C3

Common admitted update.

```asm
; Source    M   X   Instruction       Interpretation
81:F7C3   8   8   JSR $F7C7         ; Build the list for either horizontal result, including the inverted pair.
81:F7C6   8   8   RTL               ; Return to the veneer. Phase and status remain set.
```

### 81:F7C7

Use r = ($0160 - foreground Y) & $FF. For r from 128 to 255, split the prefix across two entries.

```asm
; Source    M   X   Instruction       Interpretation
81:F7C7   8   8   REP #$20
81:F7C9  16   8   LDA #$0160
81:F7CC  16   8   SEC
81:F7CD  16   8   SBC $1E50         ; Subtract the full 16-bit camera top from 352 pixels.
81:F7D0  16   8   SEP #$20          ; Only the low byte of that difference participates in subsequent counts.
81:F7D2   8   8   CMP #$80
81:F7D4   8   8   BCC $81:F800      ; A low byte below 128 jumps to the short-prefix calculation in M8.
81:F7D6   8   8   SEC
81:F7D7   8   8   SBC #$80
81:F7D9   8   8   STA $0B25         ; Second count is r - 128. It is zero at r = 128.
81:F7DC   8   8   LDA #$60
81:F7DE   8   8   SEC
81:F7DF   8   8   SBC $0B25
81:F7E2   8   8   STA $0B28         ; Third count is 96 minus the second, modulo 256. Values r above 224 underflow.
81:F7E5   8   8   LDA #$7F
81:F7E7   8   8   STA $0B22         ; First count is fixed at 127.
81:F7EA   8   8   STZ $0B2B         ; Write a zero after the third record.
81:F7ED   8   8   REP #$20
81:F7EF  16   8   LDA #$0ADE
81:F7F2  16   8   STA $0B23         ; First pointer selects the zero pair in the copied list.
81:F7F5  16   8   STA $0B26         ; Second pointer selects the same zero pair.
81:F7F8  16   8   LDA #$0AE0
81:F7FB  16   8   STA $0B29         ; Third pointer selects the horizontal bounds.
81:F7FE  16   8   BRA $81:F83D      ; Join the pair stores with 16-bit accumulator.
```

### 81:F800

For r below 128, let u = (r - 1) & $FF. Distinguish carry from the subsequent unsigned comparison.

```asm
; Source    M   X   Instruction       Interpretation
81:F800   8   8   DEC A             ; This decrement wraps r = 0 to $FF. A value of 1 becomes zero.
81:F801   8   8   STA $0B22         ; First count is u.
81:F804   8   8   CLC
81:F805   8   8   ADC #$7F
81:F807   8   8   BCS $81:F820      ; Carry from u + 127 selects the short tail for r = 0.
81:F809   8   8   CMP #$E0
81:F80B   8   8   BCS $81:F820      ; Also use the short tail when u + 127 is at least 224, covering r = 98 through 127.
81:F80D   8   8   LDA #$7F
81:F80F   8   8   STA $0B25         ; For r from 1 to 97, write 127 as the second count.
81:F812   8   8   LDA #$60
81:F814   8   8   SEC
81:F815   8   8   SBC $0B22
81:F818   8   8   STA $0B28         ; Third count is 96 - u, reaching zero at r = 97.
81:F81B   8   8   STZ $0B2B         ; Place the terminator after record three.
81:F81E   8   8   BRA $81:F82C      ; Use the common short-prefix pointers.
```

### 81:F820

Two-count tail for r = 0 or 98 through 127.

```asm
; Source    M   X   Instruction       Interpretation
81:F820   8   8   LDA #$E0
81:F822   8   8   SEC
81:F823   8   8   SBC $0B22
81:F826   8   8   STA $0B25         ; Write (224 - u) & $FF to the second count. At r = 0 the result is $E1.
81:F829   8   8   STZ $0B28         ; Terminate at the third count byte. This path does not rewrite the following fourth count.
```

### 81:F82C

Pointer words for r below 128.

```asm
; Source    M   X   Instruction       Interpretation
81:F82C   8   8   REP #$20
81:F82E  16   8   LDA #$0ADE
81:F831  16   8   STA $0B23         ; First entry points to $0ADE, the zero pair in the copied list.
81:F834  16   8   LDA #$0AE0
81:F837  16   8   STA $0B26         ; Second entry points to $0AE0, the horizontal pair.
81:F83A  16   8   STA $0B29         ; Third entry also points to $0AE0, even if its count is zero.
```

### 81:F83D

Finish both pairs in the working list and append an unguarded six-byte descriptor.

```asm
; Source    M   X   Instruction       Interpretation
81:F83D  16   8   STZ $0B2E         ; Clear both bytes of the first pair at $0B2E. Its copied address is $0ADE.
81:F840  16   8   SEP #$20          ; Restore byte mode for pair data and descriptor writes.
81:F842   8   8   LDA $0000
81:F845   8   8   STA $0B30         ; Copy the first horizontal byte into the pair at $0B30.
81:F848   8   8   LDA $0002
81:F84B   8   8   STA $0B31         ; Copy the second horizontal byte. The pair relocates to $0AE0.
81:F84E   8   8   LDX $0AA0         ; Read a byte offset, with no free-slot scan or capacity test.
81:F851   8   8   LDA #$41
81:F853   8   8   STA $0AA1,X       ; Store $41 at offset zero of this six-byte sequence. Ordinary channel setup instead expects an active flag here when X = 0.
81:F856   8   8   LDA #$26
81:F858   8   8   STA $0AA2,X       ; Second byte $26 would select the window port if decoded as the destination field.
81:F85B   8   8   LDA #$D2
81:F85D   8   8   STA $0AA3,X       ; Start the apparent table address with $D2.
81:F860   8   8   LDA #$0A
81:F862   8   8   STA $0AA4,X       ; Complete the low word $0AD2, matching the destination of the $80:841C list copy.
81:F865   8   8   LDA #$00
81:F867   8   8   STA $0AA5,X       ; First zero byte follows the address word.
81:F86A   8   8   STA $0AA6,X       ; Second zero byte ends this six-byte sequence.
81:F86D   8   8   TXA
81:F86E   8   8   CLC
81:F86F   8   8   ADC #$06          ; Advance by six with byte arithmetic. The ordinary $80:82BA channel scan advances by seven.
81:F871   8   8   STA $0AA0         ; Publish the new cursor. Repeated updates append again without a local reset.
81:F874   8   8   RTS               ; Return to $81:F7C6 with byte widths.
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `docs/parity/native-code/x1/x1-camera-lock.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/native-code/x1/x1-sting-chameleon.md`
- `docs/parity/native-code/x1/x1-boss-door.md`

## Open questions

- The exporter switch for type 2 events in MMXCoreLoader.cs has no dedicated X1 $01 case. The surveyed streams contain no placements. No dynamic creator or playable trigger was established, so absence from these streams alone does not prove the entry unreachable.
- At $80:8289 the ordinary channel loop starts with an active byte at $0AA1,X and reads six more bytes at offsets 1 through 6. For an initial $0AA0 of zero, this producer instead places $41 at the active byte and $26 at the mode byte. It advances by six and never writes a distinct active byte. A separate adapter or alternate cursor initialization was not established.
- When enabled, $80:8413..841C copies 80 bytes from $0B22 to $0AD2. The table and pair offsets line up after this copy. Whether the list is consumed, the actual channel settings and on-screen behavior remain unverified. Neither the local cursor nor the global $1F2C latch is reset by this handler.
- All arithmetic here is static. Horizontal inequalities assume ordinary stage scroll values without signed overflow. The vertical computation deliberately records byte wrap and zero counts, including out-of-range camera positions, without asserting that any such position occurs in gameplay. Addresses apply to USA 1.0 only.
