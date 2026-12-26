# X3 — Attract input state machine, progress restore and packed button transitions

$05:88B2 (headerless file $0288B2) is a JSL target in X3. Entry requires M8/X8, D zero, and a low WRAM mirror in DBR, here $06. The wrapper copies the old input, then borrows DBR $7F for the playback header. Dispatch consumes an even byte offset, with no range check. Each branch returns to PLP then PLD then PLB and RTL. Thus D, DBR, stack depth, M/X and C/V survive, but final N/Z reflect the restored DBR. A, its hidden high byte and X are scratch. Y survives the reviewed byte-width entry. The entry at $05:88C1 is not reached by the preceding unconditional jump. Compare X2 $00:E28B and X1 $80:E2D2, which return through RTS.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7F | $8400 | 1 | Even state and byte offset in the dispatch table. | `05:89A0`, `05:89B8`, `05:8A49` |
| Bank $7F | $8401 | 1 | Count modulo 256. The first count includes the setup visit. | `05:89D8`, `05:8A22`, `05:8A28`, `05:8A3A` |
| Bank $7F | $8402 | 2 | Seed saved only on initialization. | `05:8A07`, `05:8A4C`, `05:8A53` |
| Bank $7F | $8408 | 2 | Even byte offset relative to $8440. | `05:8A0A`, `05:8A2D`, `05:8A32`, `05:8A5C` |
| Bank $7F | $840A | 3 | Clock, stage and checkpoint. | `05:89BE`, `05:89C5`, `05:89CC` |
| Bank $7F | $840D | 2 | Exclusive byte limit. The final read is two bytes beyond the last valid pair start plus one. | `05:8A42` |
| Bank $7F | $8440 + X | 2 | Interleaved input flags and duration. A terminal read touches only byte one. | `05:8A35`, `05:8A5F`, `05:8A66`, `05:8A73`, `05:8A7A` |
| Direct page | $00 | 1 | Temporary high or low button group. Last written on a normal decode. | `05:89E0`, `05:8A64`, `05:8A78` |
| Low WRAM | $0A0E | 6 | Current, previous and rising word. All three are equal on setup and zero on stop. | `05:88B2`, `05:88B5`, `05:8A13`, `05:8A17`, `05:8A1B`, `05:8A92`, `05:8A9C`, `05:8AA0`, `05:8AA4` |
| Low WRAM | $09D6 | 2 | Random seed. The terminal state restores the value saved in state zero. | `05:8A03`, `05:8A4F`, `05:8A56` |
| Bank $7F | $8410 | 30 | Six scalar reads, 22 contiguous bytes and two extra reads. The final one has no matching store. | `05:8AE7`, `05:8B03`, `05:8B0A`, `05:8B11`, `05:8B18`, `05:8B1D` |
| Low WRAM | $1FBB | 22 | Progression range between the scalar destinations. | `05:8B20` |
| Bank $7F | $1FAF | 1 | Clear in the selected bank, three bytes below the second clear. | `05:8B27`, `05:8B2A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:88BF` | `97 89` | `05` | `05:8997` | `05:88BE` | Same-bank tail. |
| `05:89A4` | `AA 89` | `05` | `05:89AA` | `05:89A3` | Base of the unscaled near-word table. |
| `05:89AA` | `B0 89` | `05` | `05:89B0` | `05:89A3` | Offset 0. Initialize. |
| `05:89AC` | `20 8A` | `05` | `05:8A20` | `05:89A3` | Offset 2. Count and advance. |
| `05:89AE` | `97 8A` | `05` | `05:8A97` | `05:89A3` | Offset 4. Clear only. |
| `05:89BC` | `E7 8A` | `05` | `05:8AE7` | `05:89BB` | Progression restore with the header bank still selected. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:88B2

Save a complete previous word even though the reader enters in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
05:88B2   8   8   LDA $0A0E         ; Read current low from the caller bank.
05:88B5   8   8   STA $0A10         ; Publish previous low.
05:88B8   8   8   LDA $0A0F         ; Read current high.
05:88BB   8   8   STA $0A11         ; Publish previous high.
05:88BE   8   8   JMP $8997         ; Tail into the wrapper with the original long return address.
```

### 05:8997

Use a near call through the table in program bank $05.

```asm
; Source    M   X   Instruction       Interpretation
05:8997   8   8   PHB               ; Save the caller bank.
05:8998   8   8   PHD               ; Save D without changing it.
05:8999   8   8   PHP               ; Save P after the second input byte load.
05:899A   8   8   SEP #$30          ; Use byte registers for header and slot offset.
05:899C   8   8   LDA #$7F          ; Select WRAM bank $7F.
05:899E   8   8   PHA               ; Stage the bank byte on the stack.
05:899F   8   8   PLB               ; Establish DBR. Direct operands still use bank zero.
05:89A0   8   8   LDX $8400         ; Load offset 0, 2 or 4 directly, without doubling.
05:89A3   8   8   JSR ($89AA,X)     ; JSR to the word in bank $05. Each selected body ends in RTS.
05:89A6   8   8   PLP               ; Undo REP changes in the selected body.
```

### 05:89A7

After PLP the supported caller is back in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
05:89A7   8   8   PLD               ; Restore D. Its N/Z are temporary.
05:89A8   8   8   PLB               ; Restore DBR and set final N/Z.
05:89A9   8   8   RTL               ; Return to $00:8D63.
```

### 05:89B0

State zero installs the header. The final three stores replace both earlier button stores.

```asm
; Source    M   X   Instruction       Interpretation
05:89B0   8   8   LDA #$00          ; Reset the phase flag.
05:89B2   8   8   STA $001F39       ; This is a bank-zero address even while DBR is $7F.
05:89B6   8   8   LDA #$02          ; Prepare state two.
05:89B8   8   8   STA $8400         ; The next admitted call will count down.
05:89BB   8   8   JSR $8AE7         ; Restore progression and two bank-local clear bytes.
05:89BE   8   8   LDA $840A         ; Read header +4.
05:89C1   8   8   STA $0009CC       ; Install the low scene clock.
05:89C5   8   8   LDA $840B         ; Read header +5.
05:89C8   8   8   STA $001FAE       ; Replace the stage selected by the loader.
05:89CC   8   8   LDA $840C         ; Read header +6.
05:89CF   8   8   STA $001FB5       ; Set the checkpoint without a bounds test.
05:89D3   8   8   LDA $8441         ; Read the second byte in the first pair.
05:89D6   8   8   AND #$3F          ; Only bits 0 through 5 supply duration.
05:89D8   8   8   STA $8401         ; Install a byte count, possibly zero.
05:89DB   8   8   LDA $8440         ; Read the first byte in the pair.
05:89DE   8   8   AND #$CF          ; Keep bits 7,6,3..0 for the high button byte.
05:89E0   8   8   STA $00           ; Save them at direct offset zero.
05:89E2   8   8   LDA $8441         ; Reload packed duration and two button flags.
05:89E5   8   8   LSR A             ; Shift packed bit 6 towards bit 4.
05:89E6   8   8   LSR A             ; Complete the two shifts.
05:89E7   8   8   AND #$10          ; Isolate that flag.
05:89E9   8   8   ORA $00           ; Combine the high button bits.
05:89EB   8   8   STA $000A0F       ; Transient high input. A later word store overwrites it.
05:89EF   8   8   LDA $8440         ; Read the first byte again.
05:89F2   8   8   AND #$30          ; Keep bits 5 and 4 for the low byte.
05:89F4   8   8   STA $00           ; Replace direct scratch.
05:89F6   8   8   LDA $8441         ; Read packed flag 7.
05:89F9   8   8   AND #$80          ; Keep its original bit position.
05:89FB   8   8   ORA $00           ; Merge both sources.
05:89FD   8   8   STA $000A0E       ; Transient low input. The later word store always clears it.
05:8A01   8   8   REP #$20          ; Only A becomes wide.
05:8A03  16   8   LDA $0009D6       ; Read the current seed, previously initialized at $00:8C5B on the scene path.
05:8A07  16   8   STA $8402         ; Save it for the terminal transition. Unlike X1, this body does not load a new seed here.
05:8A0A  16   8   STZ $8408         ; Reset the byte cursor to the first pair.
05:8A0D  16   8   LDA $843F         ; The unaligned load spans the byte before the pairs and pair byte zero.
05:8A10  16   8   AND #$FF00        ; Keep the raw first byte in the high half. Discard the byte at $843F.
05:8A13  16   8   STA $000A0E       ; Overwrite current input.
05:8A17  16   8   STA $000A10       ; Set previous equal to current.
05:8A1B  16   8   STA $000A12       ; Set edge equal to current as well, including the nonzero first word on this revision.
05:8A1F  16   8   RTS               ; Return M16/X8 for restoration by the wrapper.
```

### 05:8A20

State two tests the next duration before both stopping conditions.

```asm
; Source    M   X   Instruction       Interpretation
05:8A20   8   8   REP #$10          ; Use 16-bit X and Y but retain M8.
05:8A22   8  16   LDA $8401         ; Fetch the remaining count.
05:8A25   8  16   DEC A             ; Decrement modulo 256. An input of zero becomes $FF.
05:8A26   8  16   BEQ $05:8A2D      ; A one expires on this call.
05:8A28   8  16   STA $8401         ; The current pair remains active.
05:8A2B   8  16   BRA $05:8A5C      ; Decode at the existing cursor.
```

### 05:8A2D

The expired pair advances before checking the terminal cursor.

```asm
; Source    M   X   Instruction       Interpretation
05:8A2D   8  16   LDX $8408         ; Read the byte offset.
05:8A30   8  16   INX               ; Advance one byte.
05:8A31   8  16   INX               ; Finish advancing one pair.
05:8A32   8  16   STX $8408         ; Publish even on the terminal visit.
05:8A35   8  16   LDA $8441,X       ; Read the potential next duration before either comparison.
05:8A38   8  16   AND #$3F          ; Remove packed buttons.
05:8A3A   8  16   STA $8401         ; Publish the next count even when the pair is outside the declared extent.
05:8A3D   8  16   CPX #$1BFE        ; Compare the full 16-bit offset for equality with $1BFE.
05:8A40   8  16   BEQ $05:8A47      ; Stop on exact equality, not a general upper bound.
05:8A42   8  16   CPX $840D         ; Compare against the unaligned length at header +7.
05:8A45   8  16   BCC $05:8A5C      ; Only a strict unsigned smaller offset admits another pair.
05:8A47   8  16   LDA #$04          ; Choose the stopped state.
05:8A49   8  16   STA $8400         ; Publish it before restoring the seed.
05:8A4C   8  16   LDA $8402         ; Read the old low byte.
05:8A4F   8  16   STA $0009D6       ; Restore random low.
05:8A53   8  16   LDA $8403         ; Read the saved high byte.
05:8A56   8  16   STA $0009D7       ; Restore random high.
05:8A5A   8  16   BRA $05:8A97      ; Fall into the common input clear by branch.
```

### 05:8A5C

In-range pair. The only edge calculation is current AND complement of previous.

```asm
; Source    M   X   Instruction       Interpretation
05:8A5C   8  16   LDX $8408         ; Reload the published byte cursor.
05:8A5F   8  16   LDA $8440,X       ; Read pair byte zero.
05:8A62   8  16   AND #$CF          ; Keep high group bits 7,6,3..0.
05:8A64   8  16   STA $00           ; Save in direct scratch.
05:8A66   8  16   LDA $8441,X       ; Read byte one.
05:8A69   8  16   LSR A             ; Shift flag 6 down once.
05:8A6A   8  16   LSR A             ; Shift again to bit 4.
05:8A6B   8  16   AND #$10          ; Select bit 4 only.
05:8A6D   8  16   ORA $00           ; Merge with the high group.
05:8A6F   8  16   STA $000A0F       ; Store current high.
05:8A73   8  16   LDA $8440,X       ; Reload byte zero.
05:8A76   8  16   AND #$30          ; Select low group bits 5 and 4.
05:8A78   8  16   STA $00           ; Overwrite scratch.
05:8A7A   8  16   LDA $8441,X       ; Read byte one.
05:8A7D   8  16   AND #$80          ; Select its top bit only.
05:8A7F   8  16   ORA $00           ; Merge with the low group.
05:8A81   8  16   STA $000A0E       ; Store current low.
05:8A85   8  16   REP #$20          ; Widen A. X and Y stay wide.
05:8A87  16  16   LDA $000A10       ; Read both previous bytes.
05:8A8B  16  16   EOR #$FFFF        ; Complement the word.
05:8A8E  16  16   AND $000A0E       ; Keep newly set bits only.
05:8A92  16  16   STA $000A12       ; Write the edge word.
05:8A96  16  16   RTS               ; RTS with M16/X16 to the restoring wrapper.
```

### 05:8A97

State four and the terminal tail. The tail may enter with wide indexes, which are unused.

```asm
; Source    M   X   Instruction       Interpretation
05:8A97   8   8   REP #$20          ; Use a word for all clears.
05:8A99  16   8   LDA #$0000        ; Produce a zero word.
05:8A9C  16   8   STA $000A0E       ; Clear current.
05:8AA0  16   8   STA $000A10       ; Clear previous.
05:8AA4  16   8   STA $000A12       ; Clear edge.
05:8AA8  16   8   RTS               ; Do not restore the seed again on a subsequent state-four call.
```

### 05:8AE7

Progression restore called in state zero, with M8/X8 and DBR $7F.

```asm
; Source    M   X   Instruction       Interpretation
05:8AE7   8   8   LDA $8410         ; Read header +$0A.
05:8AEA   8   8   STA $001FB7       ; Write the first of four consecutive progression bytes.
05:8AEE   8   8   LDA $8411         ; Read header +$0B.
05:8AF1   8   8   STA $001FB8       ; Write the second.
05:8AF5   8   8   LDA $8412         ; Read header +$0C.
05:8AF8   8   8   STA $001FB9       ; Write the third.
05:8AFC   8   8   LDA $8413         ; Read header +$0D.
05:8AFF   8   8   STA $001FBA       ; Write the fourth.
05:8B03   8   8   LDA $8414         ; Read header +$0E.
05:8B06   8   8   STA $001FD2       ; The destination is one byte above the next destination.
05:8B0A   8   8   LDA $8415         ; Read header +$0F.
05:8B0D   8   8   STA $001FD1       ; Complete the reversed pair.
05:8B11   8   8   LDA $842C         ; Read header +$26.
05:8B14   8   8   STA $001FD4       ; Write the extra progression byte.
05:8B18   8   8   LDA $842D         ; Read +$27. No store uses this value in X3.
05:8B1B   8   8   LDX #$15          ; Start at index 21 for 22 byte copies.
05:8B1D   8   8   LDA $8416,X       ; Read a byte from $842B down to $8416.
05:8B20   8   8   STA $001FBB,X     ; Copy to bank zero $1FD0 down to $1FBB.
05:8B24   8   8   DEX               ; Decrement the byte index.
05:8B25   8   8   BPL $05:8B1D      ; Repeat through index zero. The last decrement gives $FF.
05:8B27   8   8   STZ $1FAF         ; Absolute STZ still uses bank $7F. It leaves bank-zero $1FAF alone.
05:8B2A   8   8   STZ $1FB2         ; This clear also targets bank $7F.
05:8B2D   8   8   RTS               ; Return with the last copied byte in A, X=$FF, N set and Z clear.
```

## Sources

- `tools/parity/native_notes/x3-service-0089f3.json`
- `docs/parity/native-code/x3/x3-shared-0086f5.md`
- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-shared-00e4d5.md`
- `docs/parity/native-code/x2/x2-shared-008fdb.md`
- `docs/parity/native-code/x1/x1-shared-80e3df.md`
- `tools/parity/test_native_attract_inputs.py`
- `docs/parity/native-attract-inputs/x3.md`
- `XSharp/Engine/Demos/DemoController.cs`
- `XSharp/Engine/BaseEngine.cs`

## Open questions

- Compare the three words immediately after setup, then test a zero duration, expiry, a cursor crossing the declared length and a repeated call after state four. The reports measure admitted calls only.
- XSharp DemoController plays a user recording through BaseEngine. This does not establish title playback from these packed headers or the same rule for the first edge word. A matched title trace is still needed.
- The two final STZ instructions address bank $7F even though the neighboring progression stores name bank zero. Their intended effect and the meaning of the unused byte read at $842D remain open.
