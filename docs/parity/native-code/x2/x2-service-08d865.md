# X2 — Inclusive receiver and candidate hitbox overlap

Static X2 USA review of the long call at $08:D865. D addresses the receiver, X the candidate. Byte A and sixteen-bit indexes follow the caller at $08:D79A and $08:D7AF. Each nonzero +$20 word selects four bytes in the caller data bank. Signed center offsets are applied to integer coordinates, with independent horizontal mirroring via each +$11 bit $40. For each axis define delta as the receiver center minus the candidate center, wrapped to a signed word. The extent sum wraps to a byte before comparison. Carry is set for inclusive contact on both axes. On success the depth equals the sum minus the absolute delta plus one, and the signed result is positive for a negative delta and negative otherwise. A horizontal miss skips the vertical calculation. D, X and Y are restored and A returns in byte mode.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Receiver record at original D | +$05 | 2 | Integer X in pixels, excluding the fraction at +$04. | `08:D884` |
| Receiver record at original D | +$08 | 2 | Integer Y in pixels, excluding the fraction at +$07. | `08:D889` |
| Receiver record at original D | +$11 | 1 | Bit $40 negates the signed horizontal offset, independently of the candidate. | `08:D896`, `08:D898`, `08:D8E5` |
| Receiver record at original D | +$20 | 2 | Nonzero word offset into the caller data bank. Loaded into X after candidate positions are saved. | `08:D866`, `08:D89E` |
| Candidate record at original X | +$05 | 2 | Integer X in pixels before descriptor adjustment. | `08:D878` |
| Candidate record at original X | +$08 | 2 | Integer Y in pixels before descriptor adjustment. | `08:D87E` |
| Candidate record at original X | +$11 | 1 | Bit $40 negates the signed candidate horizontal offset. | `08:D890`, `08:D893`, `08:D8CB` |
| Candidate record at original X | +$20 | 2 | Nonzero word descriptor offset. Loaded into Y for indexed reads. | `08:D86D`, `08:D89B` |
| Descriptor selected by either +$20 word in DBR | +$00 | 1 | Signed horizontal center offset in pixels. Each object applies its own bit $40 mirror after sign extension. | `08:D8BD`, `08:D8D7` |
| Descriptor selected by either +$20 word in DBR | +$01 | 1 | Signed vertical center offset in pixels. No mirroring is applied to this byte. | `08:D913`, `08:D925` |
| Descriptor selected by either +$20 word in DBR | +$02 | 1 | Unsigned horizontal half extent in pixels. The two bytes are added modulo 256. | `08:D8A5`, `08:D8A9` |
| Descriptor selected by either +$20 word in DBR | +$03 | 1 | Unsigned vertical half extent in pixels. The two bytes are added modulo 256. | `08:D8B0`, `08:D8B4` |
| Low memory scratch with D zero | $0000 | 2 | Zero-extended sum of horizontal half extents, then signed horizontal depth. On contact the value is negative for a receiver on or to the right of the candidate center. | `08:D8AC`, `08:D8AE`, `08:D8FF`, `08:D90F` |
| Low memory scratch with D zero | $0002 | 2 | Zero-extended sum of vertical half extents, then signed vertical depth. A horizontal miss leaves the sum in place. | `08:D8B7`, `08:D8B9`, `08:D946`, `08:D956` |
| Low memory scratch with D zero | $0004 | 2 | Candidate integer X, then absolute horizontal difference, then inclusive depth. Interpret depth as a successful overlap only when the relevant carry is set. | `08:D87B`, `08:D8F0`, `08:D8FD`, `08:D902`, `08:D905` |
| Low memory scratch with D zero | $0006 | 2 | Candidate integer Y, then absolute vertical difference, then inclusive depth. A horizontal miss leaves the candidate Y unchanged. | `08:D881`, `08:D937`, `08:D944`, `08:D949`, `08:D94C` |
| Low memory scratch with D zero | $0008 | 1 | Candidate orientation flags. The word read at $07 places bit six of this byte in V. | `08:D893`, `08:D8CB` |
| Low memory scratch with D zero | $0009 | 1 | Receiver orientation flags. The word read at $08 places bit six of this byte in V. | `08:D898`, `08:D8E5` |
| Low memory scratch with D zero | $000A | 2 | Candidate signed offset, initially for X and then for Y. | `08:D8D3`, `08:D8F3`, `08:D921`, `08:D93A` |
| Low memory scratch with D zero | $000C | 2 | Receiver integer X before adding the oriented offset. | `08:D886`, `08:D8ED` |
| Low memory scratch with D zero | $000E | 2 | Receiver integer Y before adding the vertical offset. | `08:D88B`, `08:D934` |
| Low memory scratch with D zero | $0010 | 2 | Per-axis sign marker, $FFFF for a negative wrapped delta and zero otherwise. The word BIT at $0F places byte $10 bit seven in N. | `08:D8D5`, `08:D8F7`, `08:D907`, `08:D923`, `08:D93E`, `08:D94E` |
| Crystal Hunter direct page | +$20 | 2 | Temporary descriptor $B698 during the player test, then ordinary descriptor $B69C. The two consecutive four-byte entries leave the bottom at +21 but move the top from -21 to -9 pixels for the test. | `01:8FB6`, `01:8FD6` |
| Player record at $09D8 | +$1B | 1 | Signed high byte of horizontal velocity. The contact branch compares the magnitude of this high byte, so a negative nonintegral velocity can classify differently from its positive counterpart. | `01:8FC1`, `01:8FC6`, `01:8FC9` |
| Crystal Hunter direct page | +$02 | 1 | Main state set to $0A when the temporary rectangle intersects the player and the signed high-byte magnitude reaches three. | `01:8FCF` |
| Crystal Hunter direct page | +$03 | 1 | Substate cleared when entering state $0A. | `01:8FD1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:8ED3` | `B1 8F` | `01` | `01:8FB1` | `01:8ED2` | Program-bank address of the temporary contact test. |
| `01:8ED6` | `77 8F` | `01` | `01:8F77` | `01:8ED5` | Common continuation after the descriptor test. |
| `01:8FB4` | `98 B6` | `06` | `06:B698` | `01:8FB3` | The immediate word loaded into X and stored at receiver +$20 selects the temporary rectangle with DBR $06. |
| `01:8FBC` | `65 D8 08` | encoded | `08:D865` | `01:8FBB` | Long call to the overlap helper with player X address $09D8. |
| `01:8FD4` | `9C B6` | `06` | `06:B69C` | `01:8FD3` | Immediate address of the ordinary four-byte descriptor restored after the contact test. Bank $06 comes from the surrounding weapon context. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Long call from the weapon scan to the shared overlap helper. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Same-bank transfer to the accepted-contact handler. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:8ED2

One Crystal Hunter caller distinguishes the temporary contact check from the common continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:8ED2   8   8   JSR $8FB1         ; Call the temporary descriptor test with eight-bit registers.
01:8ED5   8   8   JMP $8F77         ; Resume the common path after the ordinary descriptor is restored.
```

### 01:8FB1

Crystal Hunter temporarily swaps the receiver descriptor while testing player contact.

```asm
; Source    M   X   Instruction       Interpretation
01:8FB1   8   8   REP #$10          ; Word indexes let the helper use both descriptor addresses and the player slot. The reviewed JSR callers use byte A and indexes.
01:8FB3   8  16   LDX #$B698        ; With DBR $06, select offset (0, +6) and radii (16, 15).
01:8FB6   8  16   STX $20           ; Replace the receiver descriptor for this test.
01:8FB8   8  16   LDX #$09D8        ; Use the player at $09D8 as candidate.
01:8FBB   8  16   JSL $08D865       ; Check the temporary rectangle with the shared overlap routine.
01:8FBF   8  16   BCC $01:8FD3      ; On a miss restore the ordinary descriptor without changing the receiver state.
01:8FC1   8  16   LDA $09F3         ; Read the signed high byte at player +$1B. The low fractional byte is not used.
01:8FC4   8  16   BPL $01:8FC9      ; Nonnegative high bytes skip negation.
01:8FC6   8  16   EOR #$FF          ; Complement and increment in byte mode to obtain the magnitude of the high byte.
01:8FC8   8  16   INC A
01:8FC9   8  16   CMP #$03
01:8FCB   8  16   BMI $01:8FD3      ; Values below three skip the state change after CMP #$03.
01:8FCD   8  16   LDA #$0A
01:8FCF   8  16   STA $02           ; Set the receiver state to $0A only on the accepted path.
01:8FD1   8  16   STZ $03           ; Clear the receiver substate.
01:8FD3   8  16   LDX #$B69C        ; All paths restore offset (0, 0) and radii (16, 21) from the adjacent descriptor.
01:8FD6   8  16   STX $20           ; Write the ordinary descriptor pointer back to the receiver.
01:8FD8   8  16   SEP #$10          ; Restore eight-bit indexes.
01:8FDA   8   8   RTS               ; Return to the caller with byte A and indexes.
```

### 08:D79A

Receiver caller establishes the register widths used for the weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50          ; Clear the index-width flag and V. A remains eight bits.
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F
08:D7A0   8  16   STA $27           ; Update the receiver value after clearing bit seven.
08:D7A2   8  16   BEQ $08:D7D0      ; Skip empty receivers.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; A nonzero collision gate prevents the scan.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; A zero receiver byte at +$0E also prevents the scan.
08:D7AC   8  16   LDX #$10D8        ; Load the first weapon record as a word address.
```

### 08:D7AF

One iteration of the weapon scan calls the overlap service.

```asm
; Source    M   X   Instruction       Interpretation
08:D7AF   8  16   SEP #$20          ; Explicitly select eight-bit A for record tests.
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4      ; Skip an empty slot.
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip candidates whose collision gate is set.
08:D7BB   8  16   JSL $08D865       ; Pass receiver in D and candidate slot in X. The call preserves both.
08:D7BF   8  16   BCC $08:D7C4      ; A clear carry rejects the pair and advances the slot scan.
08:D7C1   8  16   JMP $DA9B         ; Only a set carry reaches the contact handler.
```

### 08:D865

Preserve the caller index and require a receiver descriptor.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY               ; Push sixteen-bit Y.
08:D866   8  16   LDY $20           ; Read the receiver descriptor pointer as a word relative to the original D.
08:D868   8  16   BNE $08:D86D      ; Only a nonzero pointer permits the second check.
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; Null receiver descriptor returns C clear without preparing contact scratch.
08:D86C   8  16   RTL
```

### 08:D86D

Check the candidate descriptor before touching the coordinate scratch.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; Read a word from candidate +$20 using the data bank.
08:D870   8  16   BNE $08:D875      ; Begin coordinate setup only if both pointers are nonzero.
08:D872   8  16   PLY
08:D873   8  16   CLC               ; A missing candidate pointer also returns C clear.
08:D874   8  16   RTL
```

### 08:D875

Snapshot integer positions and orientation before repurposing the registers.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20          ; Widen A. X and Y remain sixteen bits.
08:D877  16  16   PHX               ; Save the original candidate slot address.
08:D878  16  16   LDA $0005,X
08:D87B  16  16   STA $0004         ; Copy the candidate integer X. Fractional byte +$04 is excluded.
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006         ; Copy the candidate integer Y. Fractional byte +$07 is excluded.
08:D884  16  16   LDA $05
08:D886  16  16   STA $000C         ; Save the receiver integer X.
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E         ; Save the receiver integer Y.
08:D88E  16  16   SEP #$20          ; Use byte A for both orientation reads.
08:D890   8  16   LDA $0011,X
08:D893   8  16   STA $0008         ; Place candidate flags in scratch $08.
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009         ; Place receiver flags in scratch $09.
08:D89B   8  16   LDY $0020,X       ; Y becomes the candidate descriptor address.
08:D89E   8  16   LDX $20           ; X becomes the receiver descriptor address. The slot address is on the stack.
08:D8A0   8  16   PHD               ; Save the original direct page.
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Install D zero from the pushed word. Indexed descriptor reads still use DBR.
```

### 08:D8A5

Add the two half extents at byte width before zero extension.

```asm
; Source    M   X   Instruction       Interpretation
08:D8A5   8  16   LDA $0002,X       ; Receiver horizontal radius is descriptor byte two.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y       ; Add the candidate horizontal radius in byte mode.
08:D8AC   8  16   STA $00           ; Store only the low eight bits of the sum.
08:D8AE   8  16   STZ $01           ; Force its high byte to zero.
08:D8B0   8  16   LDA $0003,X       ; Repeat for the vertical radius at descriptor byte three.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y       ; A fresh CLC excludes any overflow of the horizontal sum.
08:D8B7   8  16   STA $02           ; Store the low byte of the vertical sum.
08:D8B9   8  16   STZ $03           ; Zero the high byte independently of carry.
08:D8BB   8  16   REP #$21          ; REP clears M and C. The carry stays clear through the offset setup until ADC at $D8ED.
```

### 08:D8BD

Sign-extend and mirror horizontal offsets independently.

```asm
; Source    M   X   Instruction       Interpretation
08:D8BD  16  16   LDA $0000,Y       ; Load the candidate offset pair. Mask off the upper byte before testing bit seven.
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB      ; A nonnegative offset needs no extension.
08:D8C8  16  16   ORA #$FF00        ; Sign-extend the candidate horizontal offset to a word.
08:D8CB  16  16   BIT $07           ; Word BIT at $07 reads V from bit six of $08, the candidate flags.
08:D8CD  16  16   BVC $08:D8D3      ; A clear mirror flag retains the signed offset.
08:D8CF  16  16   EOR #$FFFF        ; Complement then increment to negate the candidate offset.
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A           ; Retain the oriented candidate offset.
08:D8D5  16  16   STZ $10           ; Initialize the word sign marker to zero.
08:D8D7  16  16   LDA $0000,X       ; Repeat extraction for the receiver descriptor.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5      ; Skip extension if the receiver offset is nonnegative.
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08           ; Word BIT at $08 now tests bit six of $09, the receiver flags.
08:D8E7  16  16   BVC $08:D8ED      ; Skip negation if the receiver mirror flag is clear.
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
```

### 08:D8ED

Compute the signed horizontal result and reject separation before processing Y.

```asm
; Source    M   X   Instruction       Interpretation
08:D8ED  16  16   ADC $0C           ; Add the receiver X using the clear carry established at $D8BB.
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04           ; Subtract candidate X.
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A           ; Subtract its oriented offset with a fresh SEC. The sign is taken from this wrapped word.
08:D8F5  16  16   BPL $08:D8FD      ; Nonnegative deltas keep the sign marker at zero.
08:D8F7  16  16   DEC $10           ; A negative delta sets the marker to $FFFF before taking its magnitude.
08:D8F9  16  16   EOR #$FFFF
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04           ; Replace candidate X with the absolute center difference.
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Unsigned subtraction sets carry exactly when the horizontal radii cover the distance.
08:D904  16  16   INC A             ; Increment the depth for inclusive edges without changing carry.
08:D905  16  16   STA $04           ; Save the depth word before applying direction.
08:D907  16  16   BIT $0F           ; Word BIT at $0F reads N from the high bit of scratch byte $10.
08:D909  16  16   BMI $08:D90F      ; Retain positive depth for a negative receiver-minus-candidate delta.
08:D90B  16  16   EOR #$FFFF        ; Otherwise negate the depth, including the exact-center tie.
08:D90E  16  16   INC A
08:D90F  16  16   STA $00           ; Store signed horizontal depth, replacing the radius sum.
08:D911  16  16   BCC $08:D958      ; Use the original subtraction carry. On a miss, the remaining vertical scratch still holds input values.
```

### 08:D913

Sign-extend vertical offsets without testing the horizontal mirror flag.

```asm
; Source    M   X   Instruction       Interpretation
08:D913  16  16   LDA $0001,Y       ; Read the candidate offset at byte one. Discard the neighboring radius byte.
08:D916  16  16   AND #$00FF
08:D919  16  16   BIT #$0080
08:D91C  16  16   BEQ $08:D921      ; Skip the high-byte fill if bit seven is clear.
08:D91E  16  16   ORA #$FF00        ; Sign-extend the candidate vertical offset.
08:D921  16  16   STA $0A           ; Replace the previous horizontal adjustment.
08:D923  16  16   STZ $10           ; Reset the sign marker for the second axis.
08:D925  16  16   LDA $0001,X       ; Read the receiver vertical offset.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933      ; Skip sign extension for nonnegative offsets.
08:D930  16  16   ORA #$FF00        ; Fill the high byte on a negative offset.
```

### 08:D933

Compute the vertical result and preserve the final overlap carry.

```asm
; Source    M   X   Instruction       Interpretation
08:D933  16  16   CLC               ; Start the vertical center calculation with carry clear.
08:D934  16  16   ADC $0E           ; Add the receiver integer Y.
08:D936  16  16   SEC
08:D937  16  16   SBC $06           ; Subtract candidate integer Y.
08:D939  16  16   SEC
08:D93A  16  16   SBC $0A           ; Subtract the signed candidate offset separately.
08:D93C  16  16   BPL $08:D944      ; The wrapped word determines which side to report.
08:D93E  16  16   DEC $10           ; Set the negative-delta marker and take the magnitude.
08:D940  16  16   EOR #$FFFF
08:D943  16  16   INC A
08:D944  16  16   STA $06           ; Replace candidate Y with the absolute distance.
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Carry is set for an inclusive vertical hit. The horizontal test has already succeeded.
08:D94B  16  16   INC A             ; Add one to the depth without modifying carry.
08:D94C  16  16   STA $06           ; Save the depth before applying its direction.
08:D94E  16  16   BIT $0F           ; Test the sign marker through the high byte of a word starting at $0F.
08:D950  16  16   BMI $08:D956      ; Keep positive depth only if the delta was negative.
08:D952  16  16   EOR #$FFFF        ; Negate for nonnegative deltas, including ties.
08:D955  16  16   INC A
08:D956  16  16   STA $02           ; Store the signed vertical result. Both hit and miss fall through to the common exit.
```

### 08:D958

Restore the caller environment without changing the result carry.

```asm
; Source    M   X   Instruction       Interpretation
08:D958  16  16   SEP #$20          ; Select eight-bit A. Carry remains the result of the failed horizontal or final vertical subtraction.
08:D95A   8  16   PLD               ; Restore the receiver direct page.
08:D95B   8  16   PLX               ; Restore the original candidate record in X.
08:D95C   8  16   PLY               ; Restore the caller Y. PLY changes N and Z, so carry is the overlap result.
08:D95D   8  16   RTL               ; Long return with word indexes and byte A.
```

## Sources

- `docs/parity/native-code/x2/x2-bubble-splash-orbit.md`
- `XSharpShared/Engine/Players/X2/X2BusterControl.cs`
- `XSharpShared/Engine/Players/X2/X2CrystalHunterCollision.cs`
- `docs/parity/x2-crystal-hunter/README.md`
- `docs/parity/x2-crystal-hunter/ordinary.asm`
- `XSharp/Engine/Entities/Weapons/X2CrystalHunterWeapon.cs`
- `XSharpShared/Math/Fixed/FixedSingle.cs`

## Open questions

- Crystal Hunter speed gate. X2CrystalHunterWeapon.OnThink uses the same temporary rectangle but compares speed.Abs >= 3 on a FixedSingle derived from requested displacement or velocity. The ROM first takes the signed high byte at $09F3 and then its magnitude. Assuming identical signed 8.8 inputs, the ROM accepts -2.5 ($FD80) and rejects +2.5 ($0280), while a full magnitude check rejects both. An arithmetic enumeration of all 65,536 input words isolates 255 differences, from -767 through -513 subpixels per update inclusive. This is a static predicate comparison. It does not demonstrate that these inputs occur at impact or that both systems sample the same movement.
- X2BusterControl.Intersects rounds origins down and uses inclusive edge comparisons, consistent for ordinary integer boxes. It works with managed box edges and does not explicitly reproduce byte-truncated radius sums or signed-word center subtraction. An artificial combined radius of $100 becomes zero in the native routine. Reachability with actual stage descriptors and gameplay impact have not been established.
- X2CrystalHunterCollision.PlayerContact uses gaps without the native plus one. Compare its gap threshold seven with a native depth of eight before interpreting a difference. The caller owns push policy. This review establishes the incoming depth and sign only.
- The descriptor bank comes from the caller. $06 follows the retained Crystal Hunter context for $B698 and $B69C. The helper leaves DBR unchanged and assumes the absolute scratch area aliases the low memory reached with D zero. There is no descriptor bounds or type check. No emulator or managed test execution was performed.
