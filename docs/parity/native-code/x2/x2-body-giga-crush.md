# X2 — Player contact damage, body armor and Giga Crush charge

In the USA X2 revision, a successful player overlap returns 1 even if the attacker's damage byte is zero or negative. Only values 1 through 127 reach the hurt writes. Body bit $04 enables mitigation for all such hits. Meter conversion additionally requires attacker direct page D >= $1318 and masked energy below $1C00. A projectile ID selects an additive word before mitigation, independent of HP lost. A newly full meter suppresses the ordinary cue even if HP then reaches zero. All 256 addressable words matched X2GigaCrushData.Charge in this checkout. XSharp should keep contact acceptance, charge eligibility, and damage as distinct decisions. The example caller establishes 8-bit registers, $08:D752 widens the indexes, and $08:D988 widens A for the charge path only.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Attacker direct page | +$26 | 1 | Signed contact damage. Only $01 through $7F enter the body and HP logic. | `08:D963`, `08:D979` |
| Attacker direct page | +$27 | 1 | Nonzero required to enter the player contact checks. The whole byte is tested. | `08:D754` |
| Attacker direct page | +$0E | 1 | Nonzero required for this overlap path. | `08:D758` |
| Attacker direct page | +$0A | 1 | Unsigned projectile ID used as a word index after masking out the adjacent byte. | `08:D99E`, `08:D9A0`, `08:D9A3` |
| Attacker direct page | +$05 | 2 | Unsigned X coordinate compared against player X to select a contact side. | `08:DA04`, `08:DA06` |
| Low WRAM | $1FD0 | 1 | Bit $04 selects the body upgrade. Both charge conversion and damage reduction require this bit. | `08:D981`, `08:D984` |
| Low WRAM | $1FCA | 2 | Bits 0 through 13 store energy, with $0100 per unit and $1C00 for 28 units. Conversion sets both upper bits. An already full meter retains its original flags. | `08:D990`, `08:D993`, `08:D9A5`, `08:D9C7` |
| ROM bank $06 | $B0E6 | 512 | Addressable window for 256 possible byte IDs with two bytes per entry. High IDs may index unrelated adjacent data. This length describes what the indexing permits. | `08:D9A3`, `08:D9A4`, `08:D9AC` |
| Low WRAM | $0000 | 1 | Absolute damage scratch, initially raw and later optionally mitigated. The attacker remains the direct page. | `08:D97B`, `08:DA15`, `08:DA24`, `08:D9E6` |
| Low WRAM | $0001 | 2 | Low byte selects the cue. Zero means ordinary, one means conversion below capacity, and $FF means full cue already requested. Only the low byte is initialized. Word arithmetic also decrements $0002 modulo 256 on saturation. | `08:D97E`, `08:D99B`, `08:D9B4`, `08:D9B7`, `08:D9CF` |
| Player $09D8 | +$27 | 1 | $09FF carries HP in the low seven bits. Bit 7 is set after a damaging hit, even when the remaining HP is zero. | `08:D9E0`, `08:D9E9`, `08:D9F0`, `08:D9FF` |
| Player $09D8 | +$05 | 2 | Player X used in an unsigned comparison. Equality takes the $40 branch. | `08:DA06` |
| Player $09D8 | +$69 | 1 | $0A41 receives $00 if the attacker is to the left and $40 otherwise. | `08:DA0D` |
| Player $09D8 | +$30 | 1 | $0A08 is incremented for positive damage before the body test. | `08:D969` |
| Player $09D8 | +$88 | 1 | A nonzero $0A60 diverts this contact test before the player overlap call. | `08:D766` |
| Player $09D8 | +$8A | 1 | $0A62 must be zero to take this player overlap path. It is incremented when positive damage is accepted. | `08:D761`, `08:D96C` |
| Player $09D8 | +$A3 | 1 | $0A7B receives $8E on entry to hurt logic and $8C when the HP payload reaches zero. | `08:D971`, `08:D9F5` |
| Player $09D8 | +$A5 | 1 | $0A7D has bit $80 cleared on damage and again on depletion. | `08:D976`, `08:D9FA` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:D3DB` | `52 D7 08` | encoded | `08:D752` | `03:D3DA` | A long call from an actor to the shared contact gate. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Overlap helper takes D and X as the participant bases. Carry set reaches the player damage jump. |
| `08:D775` | `63 D9` | `08` | `08:D963` | `08:D774` | Same-bank jump to the contact result handler. |
| `08:D9AD` | `E6 B0` | `06` | `06:B0E6` | `08:D9AC` | Absolute indexed ADC operand in the assumed gameplay data bank $06. The offset is twice the zero-extended attacker byte ID. |
| `08:D9BE` | `49 85 00` | encoded | `00:8549` | `08:D9BD` | Full-meter cue request before HP subtraction. |
| `08:D9CD` | `15 DA` | `08` | `08:DA15` | `08:D9CC` | Program-bank-relative call to the positive-damage reduction function. |
| `08:D9DD` | `49 85 00` | encoded | `00:8549` | `08:D9DC` | Ordinary or partial-conversion request with byte A. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:D3D8

Example actor call after word coordinate writes.

```asm
; Source    M   X   Instruction       Interpretation
03:D3D8  16  16   SEP #$30          ; The preceding REP #$31 at $03:D3BB widens both registers for coordinate updates. Force byte A and indexes for the contact call.
03:D3DA   8   8   JSL $08D752       ; Call the common contact gate with this actor as direct page.
```

### 08:D752

Select the player path. X and Y become words even for a caller with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10          ; Widen both indexes. A remains a byte.
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; A zero attacker +$27 skips this route.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Require a nonzero +$0E.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; A nonzero $1F1D bypasses the overlap test.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; If $0A62 is nonzero take the alternate path at $D777.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777      ; A nonzero $0A60 also takes the alternate path.
08:D76B   8  16   LDX #$09D8        ; Select player slot $09D8 as the second participant.
08:D76E   8  16   JSL $08D865       ; Test overlap using the current direct page and X. The helper returns with byte A and word indexes.
08:D772   8  16   BCC $08:D795      ; Clear carry bypasses player damage.
08:D774   8  16   JMP $D963         ; Tail jump on overlap. The RTL in this handler returns to the actor.
```

### 08:D95E

Overlap accepted with no damage.

```asm
; Source    M   X   Instruction       Interpretation
08:D95E   8  16   SEP #$10          ; Restore byte indexes.
08:D960   8   8   LDA #$01          ; Report 1 even though the hurt, charge and HP writes were skipped.
08:D962   8   8   RTL
```

### 08:D963

Accept only positive signed damage, initialize hurt state and test body ownership.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26           ; Read the attacker damage byte.
08:D965   8  16   BEQ $08:D95E      ; Zero takes the no-damage return.
08:D967   8  16   BMI $08:D95E      ; Values $80 through $FF also bypass the hurt path.
08:D969   8  16   INC $0A08         ; Increment $0A08 on a damaging overlap.
08:D96C   8  16   INC $0A62         ; Increment the same $0A62 byte checked by the contact gate.
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B         ; Set $0A7B to $8E. Lethal damage later replaces it.
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D         ; Clear only bit 7 in $0A7D.
08:D979   8  16   LDA $26           ; Reload raw damage from attacker direct page.
08:D97B   8  16   STA $0000         ; Copy damage into an absolute scratch byte, separate from the attacker.
08:D97E   8  16   STZ $0001         ; Clear only the low byte of the later word-sized cue scratch.
08:D981   8  16   LDA $1FD0
08:D984   8  16   BIT #$04          ; Test body bit 2 of $1FD0.
08:D986   8  16   BEQ $08:D9CF      ; Without body armor skip both charging and mitigation, then choose the ordinary cue.
```

### 08:D988

Check attacker slot and energy, then index the charge word by the attacker ID.

```asm
; Source    M   X   Instruction       Interpretation
08:D988   8  16   REP #$20          ; Use word A for the slot comparison, resource arithmetic and scratch increment.
08:D98A  16  16   TDC               ; Copy direct-page base D, not an attacker field, into A.
08:D98B  16  16   CMP #$1318
08:D98E  16  16   BCC $08:D9CA      ; D below $1318 skips conversion but still reaches mitigation. There is no upper-bound test here.
08:D990  16  16   LDA $1FCA
08:D993  16  16   AND #$3FFF        ; Strip the two high flags for the capacity comparison.
08:D996  16  16   CMP #$1C00
08:D999  16  16   BCS $08:D9CA      ; A meter already at or above $1C00 is left untouched. Its cue selector stays zero.
08:D99B  16  16   INC $0001         ; Increment the word at $0001. Its low byte becomes 1 on entry to the converter.
08:D99E  16  16   LDA $0A           ; Read the word at attacker +$0A.
08:D9A0  16  16   AND #$00FF        ; Discard +$0B so only the byte ID survives.
08:D9A3  16  16   ASL A             ; Multiply the ID by two to address a little-endian word.
08:D9A4  16  16   TAY               ; Y can range from $0000 through $01FE in steps of two.
08:D9A5  16  16   LDA $1FCA
08:D9A8  16  16   AND #$3FFF        ; Retain the lower 14 bits of current energy, including the fractional byte.
08:D9AB  16  16   CLC               ; Clear carry for addition.
08:D9AC  16  16   ADC $B0E6,Y       ; Add the word at DB:$B0E6+Y. With DB=$06, ID $10 adds $0080 and ID $27 adds $1C00. The following compare uses the wrapped 16-bit result.
08:D9AF  16  16   CMP #$1C00
08:D9B2  16  16   BCC $08:D9C4      ; Below $1C00, store the sum directly with both high flags set. This path does not check for a zero increment.
```

### 08:D9B4

Handle a newly full meter before computing HP loss.

```asm
; Source    M   X   Instruction       Interpretation
08:D9B4  16  16   DEC $0001         ; Decrement the scratch word from low byte $01 to $00.
08:D9B7  16  16   DEC $0001         ; Decrement again to low byte $FF, borrowing from $0002.
08:D9BA  16  16   LDA #$0018
08:D9BD  16  16   JSL $008549       ; Request cue $18. The helper saves status at $00:854B and restores it at $00:8564, preserving word A mode on return.
08:D9C1  16  16   LDA #$1C00        ; Replace the sum with the capacity $1C00.
```

### 08:D9C4

Store converted energy and merge all armored paths at the width reset.

```asm
; Source    M   X   Instruction       Interpretation
08:D9C4  16  16   ORA #$C000        ; Set both high bits, producing $DC00 on saturation.
08:D9C7  16  16   STA $1FCA         ; Write the packed meter word only after conversion.
08:D9CA  16  16   SEP #$20          ; Restore byte A. Below-pool and already-full paths join here without storing the meter.
08:D9CC   8  16   JSR $DA15         ; Apply armor reduction even if no charge was granted.
```

### 08:DA15

Reduce a positive damage byte, with a second decrement for original damage at least six.

```asm
; Source    M   X   Instruction       Interpretation
08:DA15   8  16   LDA $0000
08:DA18   8  16   DEC A             ; Subtract one from the raw value in A.
08:DA19   8  16   CMP #$01
08:DA1B   8  16   BCS $08:DA1F      ; If the result is at least one, keep it.
08:DA1D   8  16   LDA #$01          ; Raw damage one would yield zero, so restore one.
08:DA1F   8  16   CMP #$05
08:DA21   8  16   BCC $08:DA24      ; Skip the second decrement if the intermediate value is below five.
08:DA23   8  16   DEC A             ; Original damage five and six both become four.
08:DA24   8  16   STA $0000         ; Store the reduced byte for the HP subtraction.
08:DA27   8  16   RTS
```

### 08:D9CF

Choose one cue according to the low scratch byte.

```asm
; Source    M   X   Instruction       Interpretation
08:D9CF   8  16   LDA $0001         ; Read the low byte only.
08:D9D2   8  16   BMI $08:D9E0      ; Negative means the full cue was already requested. Skip directly to HP processing.
08:D9D4   8  16   BEQ $08:D9DA      ; Zero selects ordinary damage cue $0D.
08:D9D6   8  16   LDA #$0E          ; Positive selects conversion cue $0E.
08:D9D8   8  16   BRA $08:D9DC      ; Join the request at $D9DC.
```

### 08:D9DA

Common request for an ordinary hit or a conversion below capacity.

```asm
; Source    M   X   Instruction       Interpretation
08:D9DA   8  16   LDA #$0D          ; Ordinary damage without conversion uses $0D.
08:D9DC   8  16   JSL $008549       ; Request the selected cue in byte A. The same helper preserves this caller's byte mode.
```

### 08:D9E0

Subtract post-armor damage and distinguish zero, underflow and survival.

```asm
; Source    M   X   Instruction       Interpretation
08:D9E0   8  16   LDA $09FF
08:D9E3   8  16   AND #$7F          ; Strip the old high flag before subtracting.
08:D9E5   8  16   SEC
08:D9E6   8  16   SBC $0000         ; Subtract the damage scratch with no incoming borrow.
08:D9E9   8  16   STA $09FF         ; Write the provisional byte. STA preserves the subtraction flags.
08:D9EC   8  16   BEQ $08:D9F0      ; Exactly zero takes the lethal path.
08:D9EE   8  16   BPL $08:D9FD      ; A positive remainder skips the lethal writes. Negative results fall through.
08:D9F0   8  16   STZ $09FF         ; Clamp the HP payload to zero on exact depletion or underflow.
08:D9F3   8  16   LDA #$8C
08:D9F5   8  16   STA $0A7B         ; Replace $8E with $8C on depletion.
08:D9F8   8  16   LDA #$80
08:D9FA   8  16   TRB $0A7D         ; Clear bit 7 in $0A7D again.
```

### 08:D9FD

Mark the HP result and record the side of contact before returning.

```asm
; Source    M   X   Instruction       Interpretation
08:D9FD   8  16   LDA #$80
08:D9FF   8  16   TSB $09FF         ; Set bit 7 of HP on both paths. Depleted HP ends as $80 here.
08:DA02   8  16   LDA #$00
08:DA04   8  16   LDY $05           ; Load the attacker horizontal coordinate into word Y.
08:DA06   8  16   CPY $09DD         ; Compare against player X at $09D8+$05.
08:DA09   8  16   BCC $08:DA0D      ; An attacker strictly to the left leaves A at zero.
08:DA0B   8  16   LDA #$40          ; Equal or greater X selects $40.
08:DA0D   8  16   STA $0A41         ; Write the selected side byte, including on a lethal hit.
08:DA10   8  16   SEP #$10          ; Restore byte indexes.
08:DA12   8   8   LDA #$01          ; Return 1 as for a non-damaging overlap.
08:DA14   8   8   RTL
```

## Sources

- `docs/parity/player-armor-source.json`
- `tools/parity/extract_x2_giga_crush.py`
- `XSharpShared/Engine/Players/X2/X2GigaCrushControl.cs`
- `XSharpShared/Engine/Players/X2/X2GigaCrushData.g.cs`

## Open questions

- Static analysis only. This does not establish which projectile IDs occur in play, whether callers consume the contact result identically or when the high HP flag is cleared.
- The indexed read assumes gameplay DB=$06 as in the extractor. Bank setup is visible at $00:8038 and $08:800D, but this handler does not set DB itself and not every caller was traced. There is no upper slot bound or ID whitelist in the converter.
- The alternate paths at $08:D777, $08:D795 and $08:D7D0, geometric overlap details and later processing of the hurt flags are outside this slice. The cue IDs refer to requests only.
