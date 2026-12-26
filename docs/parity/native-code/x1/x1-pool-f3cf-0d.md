# X1 — RT-55J claw chain spacing, links and release

X1 USA 1.0. No type 1 placement selects small effect $0D. The stage 02 event $1D at index 23 creates regular actor $09. Two arm branches request projectile $07 with different subtypes. Both can request ten effect segments at initialization. Each segment points to the claw through +$0C and the body through +$1A. A nonzero body +$37 starts free flight before testing whether the claw is still active. A nonzero claw +$37 only stops sequence advancement while the position keeps updating. Let a be claw +$31, x be its current integer X and k the ordinal 1 through 10. The hardware quotient q is the low word of k times abs(a minus x), divided by ten with truncation. With inherited bit 6 clear the new X is a + 10 - q. With that bit set the new X is a - 10 + q. Repeated addition and the low-word formula agree for all 655360 distance and ordinal combinations.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small effect, direct page | +$00 | 1 | Status. Positive entries run on the normal path but take only the display branch on the restricted scan. | `80:D363`, `80:D388`, `80:D38C` |
| Small effect, direct page | +$0A | 1 | ID in the small-effect table. Doubling this value produces a byte index into bank $80. | `80:D36B`, `80:D392` |
| Small effect, direct page | +$01 | 1 | Three even phases. Zero initializes, two tracks the two links and four flies independently of the spacing calculation. | `81:F1E1`, `81:F1EE`, `81:F2A3` |
| Small effect, direct page | +$05 | 2 | Integer X overwritten with the interpolated point while attached. | `81:B127`, `81:F278` |
| Small effect, direct page | +$08 | 2 | Initial integer Y copied from the owner. | `81:B12C` |
| Small effect, direct page | +$0B | 1 | Ordinal 1 through 10. It determines spacing, initial sequence and flight submission parity. | `81:B13B`, `81:F1FE`, `81:F238`, `81:F2B1` |
| Small effect, direct page | +$0C | 2 | Primary owner link in the low WRAM mirror. Even detached segments still use it for inherited flags. | `81:B130`, `81:F1DD`, `81:F211`, `81:F21B`, `81:F225` |
| Small effect, direct page | +$0E | 1 | Visibility byte checked for release only after a matching-parity flight submission. | `81:F2BE` |
| Small effect, direct page | +$11 | 1 | Inherited flags. The word read at +$10 places bit 6 of this byte at word bit 14. | `81:F1DF`, `81:F24E`, `81:F262` |
| Small effect, direct page | +$12 | 1 | Queue selector two. | `81:F1FC` |
| Small effect, direct page | +$16 | 1 | Resource selector $16. | `81:F1F8` |
| Small effect, direct page | +$18 | 1 | Resource base byte from $7F:8216. | `81:F1F4` |
| Small effect, direct page | +$1A | 2 | Secondary link copied from the primary owner. Released segments overwrite it with signed horizontal speed. | `81:B135`, `81:F20B`, `81:F290` |
| Small effect, direct page | +$1C | 2 | Absolute distance, then shifted anchor or quotient while attached. On release the same word becomes upward velocity. | `81:F234`, `81:F260`, `81:F26E`, `81:F299` |
| Small effect, direct page | +$1E | 1 | Gravity of 64 subpixels per update squared after release. | `81:F29F` |
| Primary owner through +$0C | +$00 | 1 | Active status. Zero frees the segment if the secondary link has not already triggered release. | `81:F211` |
| Primary owner through +$0C | +$05 | 2 | Owner integer X used to compute absolute separation. | `81:F22B` |
| Primary owner through +$0C | +$31 | 2 | Anchor for the signed ten-pixel correction and fractional span. | `81:F227`, `81:F25D` |
| Primary owner through +$0C | +$37 | 1 | Nonzero suppresses sequence advancement while linked. | `81:F21B` |
| Secondary link through +$1A | +$37 | 1 | Nonzero triggers the free-flight transition before the owner status check. | `81:F20B` |
| CPU arithmetic registers | $4204 | 2 | Low 16 bits of distance times ordinal, used as the dividend. | `81:F242` |
| CPU arithmetic registers | $4206 | 1 | Divisor ten starts division. | `81:F247` |
| CPU arithmetic registers | $4214 | 2 | Unsigned quotient rounded down. | `81:F266` |
| WRAM mirror | $0B9C | 1 | Parity source used only after movement in flight. | `81:F2B3` |
| Projectile owner, direct page | +$0C | 2 | Upstream actor address copied into each segment as the secondary link. | `81:AE20`, `81:B133` |
| Projectile owner, direct page | +$31 | 2 | Adjusted initial X saved before the ten requests. | `81:AEC8` |
| Projectile slot at X | +$0C | 2 | Body address passed to the projectile before any effects are built. | `81:CE0C`, `81:CE81` |
| Projectile owner, direct page | +$37 | 1 | Cleared on projectile initialization and set on lateral contact. Its linked effect pauses only sequence advancement. | `81:AE96`, `81:AF3F` |
| RT-55J body | +$36 | 1 | Result latch for allocation and return. | `81:CDE0`, `81:CE16`, `81:CE8D` |
| RT-55J body | +$39 | 1 | Incremented after successful projectile allocation. | `81:CE11`, `81:CE86` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3E9` | `98 F4` | `80` | `80:F498` | `80:D36F` | ID $0D selects this word at twice the ID relative to $F3CF, in program bank $80. |
| `80:F499` | `DB F1 81` | encoded | `81:F1DB` | `80:F498` | The three-byte operand reaches the assigned controller and retains the normal data bank. |
| `81:F1E6` | `EC F1` | `81` | `81:F1EC` | `81:F1E3` | Initial setup, displacement $00. |
| `81:F1E8` | `09 F2` | `81` | `81:F209` | `81:F1E3` | Linked state, displacement $02. |
| `81:F1EA` | `A9 F2` | `81` | `81:F2A9` | `81:F1E3` | Free flight, displacement $04. |
| `81:F206` | `07 8F 84` | encoded | `84:8F07` | `81:F205` | Initialize the selected sequence. |
| `81:F216` | `98 83 82` | encoded | `82:8398` | `81:F215` | Release on inactive owner while attached. |
| `81:F220` | `EA 8E 84` | encoded | `84:8EEA` | `81:F21F` | Advance only if the owner marker is zero. |
| `81:F27D` | `B4 80 82` | encoded | `82:80B4` | `81:F27C` | Submit a linked segment. |
| `81:F283` | `86 90 84` | encoded | `84:9086` | `81:F282` | Random horizontal sign and magnitude. |
| `81:F293` | `86 90 84` | encoded | `84:9086` | `81:F292` | Random upward velocity. |
| `81:F2A6` | `B4 80 82` | encoded | `82:80B4` | `81:F2A5` | Submit on release without advancing physics. |
| `81:F2AA` | `EA 8E 84` | encoded | `84:8EEA` | `81:F2A9` | Advance in free flight. |
| `81:F2AE` | `E8 81 82` | encoded | `82:81E8` | `81:F2AD` | Integrate gravity and both motion axes. |
| `81:F2BB` | `B4 80 82` | encoded | `82:80B4` | `81:F2BA` | Submit on equal parity. |
| `81:F2C3` | `98 83 82` | encoded | `82:8398` | `81:F2C2` | Direct release on tested offscreen result. |
| `81:B116` | `D3 82 82` | encoded | `82:82D3` | `81:B115` | Request a small-effect slot. |
| `80:F7A1` | `17 F8` | `80` | `80:F817` | `80:D4FD` | Projectile ID $07 in the $F793 directory. |
| `80:F818` | `1E AE 81` | encoded | `81:AE1E` | `80:F817` | The projectile is the primary link stored by each $0D effect. |
| `81:AE78` | `8A AE` | `81` | `81:AE8A` | `81:AE26` | Owner phase zero initializes the anchor and requests attached effects. |
| `81:AEDE` | `12 B1` | `81` | `81:B112` | `81:AEDD` | Request ordinals 1 through 10 with a direct link to this projectile. |
| `80:F905` | `F4 F9` | `80` | `80:F9F4` | `80:D55A` | Actor $09 in the regular enemy table. |
| `80:F9F5` | `03 CC 81` | encoded | `81:CC03` | `80:F9F4` | Entry tied to the type 2 event $1D by the room review. |
| `81:CC6F` | `B4 CD` | `81` | `81:CDB4` | `81:CC09` | Regular body phase eight selects the arm subphases. |
| `81:CDD5` | `EA 8E 84` | encoded | `84:8EEA` | `81:CDD4` | Advance the ordinary arm sequence. |
| `81:CDE5` | `58 83 82` | encoded | `82:8358` | `81:CDE4` | Request an ordinary projectile. |
| `81:CE5B` | `58 83 82` | encoded | `82:8358` | `81:CE5A` | Request the alternate projectile. |
| `81:CDF9` | `38 CF` | `81` | `81:CF38` | `81:CDF8` | Select the contact response. |
| `81:AF20` | `BE 91 84` | encoded | `84:91BE` | `81:AF1F` | Check projectile terrain. |
| `81:CDBB` | `D4 CD` | `81` | `81:CDD4` | `81:CDB6` | Subphase two requests the ordinary claw. |
| `81:CDBF` | `4A CE` | `81` | `81:CE4A` | `81:CDB6` | Subphase six requests the alternate claw. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Run ordinary projectile processing. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Run restricted effect processing. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Run ordinary effect processing. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Normal small-effect dispatcher

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at direct page $1928.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30          ; Normalize both widths for each status and selector.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip an empty status byte.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of the former visibility value.
80:D36B   8   8   LDA $0A           ; The ID is local to the small-effect pool.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Double the byte ID and call the selected program-bank word.
```

### 80:D372

Ascending scan with a 32-byte stride

```asm
; Source    M   X   Instruction       Interpretation
80:D372   8   8   REP #$21          ; Normalize A and clear carry after each controller.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Advance one $20-byte record.
80:D378  16   8   CMP #$1D08        ; The $1D08 limit excludes the address following 31 slots.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Restricted scan of the same directory

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD               ; Use the same direct-page layout.
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip an empty status byte.
80:D38C   8   8   BPL $80:D39B      ; Positive status does not advance the controller here.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E
80:D392   8   8   LDA $0A           ; Only a negative status reaches this selector.
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same ID displacement and bridge as the ordinary scan.
80:D399   8   8   BRA $80:D3A3
```

### 80:D39B

Restricted scan can submit without advancing

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; For positive status, skip submission if the visibility sign bit is clear.
80:D39F   8   8   JSL $8280B4       ; Recheck the viewport without running the assigned effect.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; The record stride and end address are unchanged.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 82:82D3

Small-effect allocation shares the same bounds

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30          ; Force word A and indices before the search.
82:82D5  16  16   LDX #$1928        ; Start at the first $1928 record.
82:82D8  16  16   LDA $0000,X
82:82DB  16  16   BEQ $82:833B      ; Select the first zero status and phase word.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020        ; Search ascending in $20-byte steps.
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Stop before $1D08.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; Return byte A = 1 and clear Z on failure. X stays wide.
82:82EC   8  16   RTL
```

### 82:833B

Return a free candidate to the producer

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, leaving X wide. The producer writes the status.
82:833D   8  16   RTL
```

### 80:F498

Small-effect ID $0D bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F498   8   8   JSL $81F1DB       ; Long call to the bank $81 controller with byte registers.
80:F49C   8   8   RTS               ; Return to the appropriate small-effect pass.
```

### 81:F1DB

Refresh inherited flags before every state

```asm
; Source    M   X   Instruction       Interpretation
81:F1DB   8   8   LDY #$11
81:F1DD   8   8   LDA ($0C),Y       ; Read the byte at offset $11 through the word at +$0C. This precedes any owner status check, including during free flight.
81:F1DF   8   8   STA $11           ; Store the inherited flags in this slot.
81:F1E1   8   8   LDX $01
81:F1E3   8   8   JMP ($F1E6,X)     ; The primary phase is an even byte offset into three words in program bank $81.
```

### 81:F1EC

Set up one of ten ordinal positions

```asm
; Source    M   X   Instruction       Interpretation
81:F1EC   8   8   LDA #$02
81:F1EE   8   8   STA $01           ; Select phase two before falling through into the linked state.
81:F1F0   8   8   LDA $7F8216
81:F1F4   8   8   STA $18           ; Copy the shared $7F:8216 byte.
81:F1F6   8   8   LDA #$16
81:F1F8   8   8   STA $16           ; Select resource $16.
81:F1FA   8   8   LDA #$02
81:F1FC   8   8   STA $12           ; Request queue displacement two.
81:F1FE   8   8   LDA $0B
81:F200   8   8   AND #$06          ; Only ordinal bits 1 and 2 affect the sequence.
81:F202   8   8   LSR A
81:F203   8   8   ADC #$07          ; The prior mask guaranteed bit 0 was clear, so LSR left carry clear. The selector is seven plus the two-bit value.
81:F205   8   8   JSL $848F07       ; Initialize before checking either linked state.
```

### 81:F209

Test the secondary link before owner validity

```asm
; Source    M   X   Instruction       Interpretation
81:F209   8   8   LDY #$37
81:F20B   8   8   LDA ($1A),Y       ; While attached, +$1A is a second slot address. Read offset $37 through that address.
81:F20D   8   8   BNE $81:F280      ; Any nonzero value enters the free-flight setup even if the primary owner is inactive.
81:F20F   8   8   LDY #$00
81:F211   8   8   LDA ($0C),Y       ; With that byte zero, read the primary owner status.
81:F213   8   8   BNE $81:F219
81:F215   8   8   JML $828398       ; If the owner is now inactive, release directly.
```

### 81:F219

Conditional sequence advance, absolute spacing and repeated addition

```asm
; Source    M   X   Instruction       Interpretation
81:F219   8   8   LDY #$37
81:F21B   8   8   LDA ($0C),Y       ; Test +$37 on the primary owner, independently of the secondary link.
81:F21D   8   8   BNE $81:F223      ; A nonzero value suppresses sequence advancement, while spacing is still updated.
81:F21F   8   8   JSL $848EEA
81:F223   8   8   REP #$30          ; Switch both A and the indices to words for owner access.
81:F225  16  16   LDX $0C
81:F227  16  16   LDA $0031,X       ; Read the owner anchor at +$31.
81:F22A  16  16   SEC
81:F22B  16  16   SBC $0005,X       ; Subtract the current owner integer X.
81:F22E  16  16   BCS $81:F234
81:F230  16  16   EOR #$FFFF        ; On borrow, invert and increment to recover the absolute unsigned distance.
81:F233  16  16   INC A
81:F234  16  16   STA $1C           ; Save the word for repeated addition.
81:F236  16  16   SEP #$10
81:F238  16   8   LDX $0B           ; The ordinal is a byte, supplied in the range one through ten.
81:F23A  16   8   DEX
81:F23B  16   8   BEQ $81:F242      ; One needs no extra addition. Larger ordinals repeat until X reaches zero.
81:F23D  16   8   CLC
81:F23E  16   8   ADC $1C           ; A contains distance times ordinal modulo 65536 on exit.
81:F240  16   8   BRA $81:F23A      ; Branch back to the decrement, preserving the accumulated word.
```

### 81:F242

Divide by ten and choose the anchor correction

```asm
; Source    M   X   Instruction       Interpretation
81:F242  16   8   STA $4204         ; Write the low word of the product to the hardware dividend register.
81:F245  16   8   LDX #$0A
81:F247  16   8   STX $4206         ; Write a byte divisor of ten. Quotient is read later at $4214.
81:F24A  16   8   REP #$10
81:F24C  16  16   LDX $0C           ; Reload the primary owner address as a word.
81:F24E  16  16   LDA $10           ; The high byte of this word is +$11, copied from the owner.
81:F250  16  16   ASL A
81:F251  16  16   ASL A
81:F252  16  16   BCS $81:F259      ; Two shifts transfer its bit 6 into carry. With that bit clear use anchor plus ten.
81:F254  16  16   LDA #$000A
81:F257  16  16   BRA $81:F25C      ; Continue to the common anchor addition.
```

### 81:F259

Compute a mirrored position around the shifted anchor

```asm
; Source    M   X   Instruction       Interpretation
81:F259  16  16   LDA #$FFF6        ; For bit 6 set, begin at minus ten.
81:F25C  16  16   CLC
81:F25D  16  16   ADC $0031,X       ; Add the owner anchor at +$31.
81:F260  16  16   STA $1C           ; The distance scratch is now the adjusted anchor.
81:F262  16  16   LDA $10
81:F264  16  16   ASL A
81:F265  16  16   ASL A
81:F266  16  16   LDA $4214         ; Read the unsigned integer quotient. LDA preserves the reconstructed facing carry.
81:F269  16  16   BCS $81:F275      ; For bit 6 set, branch to add the quotient.
81:F26B  16  16   TAX
81:F26C  16  16   LDA $1C
81:F26E  16  16   STX $1C           ; Otherwise put the quotient into scratch after loading the anchor.
81:F270  16  16   SEC
81:F271  16  16   SBC $1C           ; The clear-bit result is anchor plus ten minus the quotient.
81:F273  16  16   BRA $81:F278      ; Both paths write only the integer X word.
```

### 81:F275

Commit linked X and submit without local culling

```asm
; Source    M   X   Instruction       Interpretation
81:F275  16  16   CLC
81:F276  16  16   ADC $1C           ; The set-bit result is anchor minus ten plus the quotient.
81:F278  16  16   STA $05           ; The linked state leaves Y at the value copied by the producer.
81:F27A  16  16   SEP #$30
81:F27C   8   8   JML $8280B4       ; The service can clear visibility, but the linked state has no local branch to remove an offscreen slot.
```

### 81:F280

Replace the link and scratch with free-flight velocity

```asm
; Source    M   X   Instruction       Interpretation
81:F280   8   8   REP #$20
81:F282  16   8   JSL $849086       ; The random service restores word A. This is a separate draw for each released slot.
81:F286  16   8   AND #$07FF        ; Mask the returned accumulator to eleven bits.
81:F289  16   8   LSR A
81:F28A  16   8   BCC $81:F290      ; Use the discarded low bit as the sign. Magnitude is zero through 1023 subpixels.
81:F28C  16   8   EOR #$FFFF
81:F28F  16   8   INC A
81:F290  16   8   STA $1A           ; Overwrite the secondary pointer with horizontal velocity.
81:F292  16   8   JSL $849086       ; Take a second draw for the upward component.
81:F296  16   8   AND #$07FF
81:F299  16   8   STA $1C           ; Store zero through 2047 subpixels of upward speed.
81:F29B  16   8   SEP #$20
81:F29D   8   8   LDA #$40
81:F29F   8   8   STA $1E           ; Gravity is 64 subpixels per active flight visit.
81:F2A1   8   8   LDA #$04
81:F2A3   8   8   STA $01           ; Phase four no longer accesses the old secondary pointer.
81:F2A5   8   8   JML $8280B4       ; Submit immediately. No gravity or movement runs on this transition.
```

### 81:F2A9

Free-flight motion runs on both parities

```asm
; Source    M   X   Instruction       Interpretation
81:F2A9   8   8   JSL $848EEA       ; Advance the sequence before movement.
81:F2AD   8   8   JSL $8281E8       ; Apply gravity and integrate both velocity words.
81:F2B1   8   8   LDA $0B
81:F2B3   8   8   EOR $0B9C         ; Compare the ordinal parity with bit 0 of the counter at $0B9C.
81:F2B6   8   8   LSR A
81:F2B7   8   8   BCC $81:F2BA      ; Equal parity selects the viewport test.
81:F2B9   8   8   RTL               ; Unequal parity returns without a local offscreen test. This is also the visible return.
```

### 81:F2BA

Only the selected parity can retire an offscreen flying slot

```asm
; Source    M   X   Instruction       Interpretation
81:F2BA   8   8   JSL $8280B4       ; Run the viewport and queue service on matching parity.
81:F2BE   8   8   LDA $0E
81:F2C0   8   8   BNE $81:F2B9      ; Retain a nonzero visibility result.
81:F2C2   8   8   JML $828398       ; Clear the slot if this tested visit is offscreen.
```

### 81:B112

Request segment ordinals beginning at one

```asm
; Source    M   X   Instruction       Interpretation
81:B112   8   8   LDA #$01          ; The first argument is one, not a zero-based index.
81:B114   8   8   PHA               ; Save the byte ordinal before the allocator changes A.
81:B115   8   8   JSL $8282D3       ; Request a small-effect slot. Initial and repeated attempts can have different X widths. The allocator forces both widths to words.
```

### 81:B119

Set up the two links and increment the segment ordinal

```asm
; Source    M   X   Instruction       Interpretation
81:B119   8  16   BNE $81:B146      ; Failure bypasses creation and discards the stacked argument at $B146.
81:B11B   8  16   INC $0000,X       ; Claim the zero status byte in the returned record.
81:B11E   8  16   LDA #$0D
81:B120   8  16   STA $000A,X       ; This ID is $0D in the small-effect pool.
81:B123   8  16   REP #$20
81:B125  16  16   LDA $05
81:B127  16  16   STA $0005,X       ; Copy integer X.
81:B12A  16  16   LDA $08
81:B12C  16  16   STA $0008,X       ; Copy integer Y. Linked updates subsequently change only X.
81:B12F  16  16   TDC               ; The current direct page is the primary owner.
81:B130  16  16   STA $000C,X       ; Store the owner address at child +$0C.
81:B133  16  16   LDA $0C           ; Read the owner link at +$0C as a word.
81:B135  16  16   STA $001A,X       ; Copy that second address to child +$1A. Release will reuse this word for horizontal velocity.
81:B138  16  16   SEP #$20
81:B13A   8  16   PLA               ; Pop the saved byte even after the word-sized copy sequence.
81:B13B   8  16   STA $000B,X       ; The argument selects the point along the span.
81:B13E   8  16   INC A
81:B13F   8  16   CMP #$0B          ; Stop after ordinal ten.
81:B141   8  16   BCC $81:B114      ; Each successful iteration resumes at the push, not the one initializer.
81:B143   8  16   SEP #$10          ; Restore byte indices on completion.
81:B145   8   8   RTS
```

### 81:B146

Stop a partial set immediately on exhaustion

```asm
; Source    M   X   Instruction       Interpretation
81:B146   8  16   SEP #$30          ; Restore byte widths before removing the pending argument.
81:B148   8   8   PLA               ; Balance the stack. There is no rollback of earlier successes here.
81:B149   8   8   RTS
```

### 84:9086

The random return word differs from the stored seed

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16   8   PHP               ; This caller entered with word A, so PLP will expose the accumulator high byte again.
84:9087  16   8   REP #$20
84:9089  16   8   LDA $0BA6
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6         ; Compute three times the old word modulo 65536.
84:9091  16   8   XBA               ; After exchange, the low byte of the product is the hidden high accumulator byte.
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; The high byte of the product becomes the new seed high byte.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6         ; Add that byte to the old low byte modulo 256.
84:909B   8   8   STA $0BA6         ; Replace only the seed low byte. The returned high byte still comes from the low product byte.
84:909E   8   8   PLP               ; The control code masks the accumulator immediately after return.
```

### 84:909F

Restore the word result to the caller

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16   8   RTL               ; Return to the first or second masked draw in the release branch.
```

### 80:D4F9

The primary owner uses the projectile directory

```asm
; Source    M   X   Instruction       Interpretation
80:D4F9   8   8   LDA $0A           ; This selector belongs to the projectile pool.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; ID seven selects a different table from the child effect ID.
```

### 80:F817

Bridge for the owner

```asm
; Source    M   X   Instruction       Interpretation
80:F817   8   8   JSL $81AE1E       ; Call the owner routine in bank $81.
80:F81B   8   8   RTS
```

### 81:AE1E

Owner flags also come from a linked slot

```asm
; Source    M   X   Instruction       Interpretation
81:AE1E   8   8   LDY #$11
81:AE20   8   8   LDA ($0C),Y       ; Read the upstream actor flags at offset $11.
81:AE22   8   8   STA $11           ; Segments subsequently copy these flags from this owner.
81:AE24   8   8   LDX $01
81:AE26   8   8   JSR ($AE78,X)     ; Run the projectile phase before contact handling.
```

### 81:AE8A

Prime the owner and choose its starting side

```asm
; Source    M   X   Instruction       Interpretation
81:AE8A   8   8   LDA #$02
81:AE8C   8   8   STA $01           ; Select the next projectile phase.
81:AE8E   8   8   STZ $18
81:AE90   8   8   STZ $3A
81:AE92   8   8   LDA #$02
81:AE94   8   8   STA $12
81:AE96   8   8   STZ $37           ; Clear the owner marker sampled by each segment.
81:AE98   8   8   LDA #$16
81:AE9A   8   8   STA $16
81:AE9C   8   8   LDA #$06
81:AE9E   8   8   JSL $848F07       ; Initialize its sequence before calculating an anchor.
81:AEA2   8   8   LDA $11
81:AEA4   8   8   ASL A
81:AEA5   8   8   ASL A             ; Put inherited facing in carry.
81:AEA6   8   8   REP #$20
81:AEA8  16   8   BCS $81:AEB7      ; Set carry chooses the positive branch.
81:AEAA  16   8   LDA #$FA00        ; With clear carry, use a negative horizontal velocity.
81:AEAD  16   8   STA $1A
81:AEAF  16   8   LDA $05
81:AEB1  16   8   SEC
81:AEB2  16   8   SBC #$0024        ; Shift the integer X coordinate left by 36 pixels before storing the anchor.
81:AEB5  16   8   BRA $81:AEC2
```

### 81:AEB7

Preserve the initial anchor and construct the span

```asm
; Source    M   X   Instruction       Interpretation
81:AEB7  16   8   LDA #$0600        ; Set positive horizontal velocity.
81:AEBA  16   8   STA $1A
81:AEBC  16   8   LDA $05
81:AEBE  16   8   CLC
81:AEBF  16   8   ADC #$0024        ; Adjust X by 36 pixels to the right for set carry.
81:AEC2  16   8   STA $05           ; The left and right paths meet at the integer X write.
81:AEC4  16   8   STZ $1C
81:AEC6  16   8   LDA $05
81:AEC8  16   8   STA $31           ; Preserve this X as the common anchor at +$31.
81:AECA  16   8   LDA #$C0BC
81:AECD  16   8   STA $20
81:AECF  16   8   SEP #$20
81:AED1   8   8   LDA #$30
81:AED3   8   8   STA $1F
81:AED5   8   8   STZ $1E
81:AED7   8   8   LDA #$01
81:AED9   8   8   STA $27
81:AEDB   8   8   STZ $28
81:AEDD   8   8   JSR $B112         ; Allocate the small effects once. No successful-count check follows.
81:AEE0   8   8   LDA $0B
81:AEE2   8   8   BMI $81:AEE5      ; The later subtype branch runs after the allocation loop.
81:AEE4   8   8   RTS
```

### 80:D556

Regular actor directory for the upstream body

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Actor $09 doubles to byte displacement $12.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; This directory is separate from projectile $07 and small effect $0D.
```

### 80:F9F4

RT-55J body bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F9F4   8   8   JSL $81CC03       ; Enter the body controller with the regular slot as direct page.
80:F9F8   8   8   RTS
```

### 81:CC03

Body phase dispatch

```asm
; Source    M   X   Instruction       Interpretation
81:CC03   8   8   LDA $33
81:CC05   8   8   TSB $11
81:CC07   8   8   LDX $01           ; Read the primary displacement.
81:CC09   8   8   JSR ($CC67,X)     ; Offset eight reaches the arm controls.
```

### 81:CDD4

Ordinary arm request

```asm
; Source    M   X   Instruction       Interpretation
81:CDD4   8   8   JSL $848EEA       ; Advance the governing sequence.
81:CDD8   8   8   LDA $0F
81:CDDA   8   8   BNE $81:CE18      ; Nonzero flags bypass this allocation attempt.
81:CDDC   8   8   LDA #$04
81:CDDE   8   8   STA $02           ; Select the next subphase before requesting the projectile.
81:CDE0   8   8   STZ $36           ; Reset the result latch.
81:CDE2   8   8   REP #$10
81:CDE4   8  16   JSL $828358       ; Request a projectile record, independently of the small-effect capacity.
```

### 81:CDE8

Install ordinary projectile $07 and its upstream pointer

```asm
; Source    M   X   Instruction       Interpretation
81:CDE8   8  16   BNE $81:CE14      ; Allocation failure bypasses every projectile write.
81:CDEA   8  16   INC $0000,X
81:CDED   8  16   LDA #$07
81:CDEF   8  16   STA $000A,X       ; The projectile ID is seven, separate from the small effects it will request.
81:CDF2   8  16   STZ $000B,X       ; The ordinary branch writes subtype zero.
81:CDF5   8  16   STZ $0028,X
81:CDF8   8  16   JSR $CF38         ; Choose the contact response before copying position.
81:CDFB   8  16   REP #$20
81:CDFD  16  16   LDA $08
81:CDFF  16  16   CLC
81:CE00  16  16   ADC #$000B
81:CE03  16  16   STA $0008,X       ; Store body integer Y plus 11.
81:CE06  16  16   LDA $05
81:CE08  16  16   STA $0005,X       ; Copy body integer X.
81:CE0B  16  16   TDC
81:CE0C  16  16   STA $000C,X       ; Store the body address at projectile +$0C. It becomes the secondary link of each segment.
81:CE0F  16  16   SEP #$30
81:CE11   8   8   INC $39           ; Increment the body attachment count on success.
81:CE13   8   8   RTS
```

### 81:CE14

Failed ordinary request

```asm
; Source    M   X   Instruction       Interpretation
81:CE14   8  16   SEP #$30          ; Restore byte widths before returning.
81:CE16   8   8   INC $36           ; Increment the result latch instead of creating an owner.
81:CE18   8   8   RTS
```

### 81:CE4A

Alternate arm request

```asm
; Source    M   X   Instruction       Interpretation
81:CE4A   8   8   JSL $848EEA
81:CE4E   8   8   LDA $0F
81:CE50   8   8   BNE $81:CE98      ; Only the zero flag case proceeds.
81:CE52   8   8   LDA #$08
81:CE54   8   8   STA $02           ; Choose the next body subphase.
81:CE56   8   8   STZ $36
81:CE58   8   8   REP #$10
81:CE5A   8  16   JSL $828358       ; Search the same projectile pool.
```

### 81:CE5E

Alternate projectile shares the segment constructor

```asm
; Source    M   X   Instruction       Interpretation
81:CE5E   8  16   BNE $81:CE8B      ; On failure no owner exists to build the segments.
81:CE60   8  16   INC $0000,X
81:CE63   8  16   LDA #$07
81:CE65   8  16   STA $000A,X       ; Use the same projectile ID seven.
81:CE68   8  16   LDA #$80
81:CE6A   8  16   STA $000B,X       ; Set subtype $80, tested after the segment call at $AEDD.
81:CE6D   8  16   STZ $0026,X       ; Clear this projectile contact byte.
81:CE70   8  16   REP #$20
81:CE72  16  16   LDA $08
81:CE74  16  16   CLC
81:CE75  16  16   ADC #$000B
81:CE78  16  16   STA $0008,X       ; Use the same Y plus 11.
81:CE7B  16  16   LDA $05
81:CE7D  16  16   STA $0005,X
81:CE80  16  16   TDC
81:CE81  16  16   STA $000C,X       ; Again store the body address as the projectile link.
81:CE84  16  16   SEP #$30
81:CE86   8   8   INC $39           ; Increment the body attachment count.
81:CE88   8   8   STZ $38
81:CE8A   8   8   RTS
```

### 81:CE8B

Alternate allocation failure

```asm
; Source    M   X   Instruction       Interpretation
81:CE8B   8  16   SEP #$30
81:CE8D   8   8   INC $36           ; The failure path increments the result latch with no segment requests.
```

### 81:AE4D

The secondary marker also changes projectile state

```asm
; Source    M   X   Instruction       Interpretation
81:AE4D   8   8   LDA $01
81:AE4F   8   8   CMP #$10
81:AE51   8   8   BEQ $81:AE6D      ; A projectile already in terminal state skips the test.
81:AE53   8   8   LDY #$37
81:AE55   8   8   LDA ($0C),Y       ; Read offset $37 of the upstream body through the projectile link.
81:AE57   8   8   BEQ $81:AE6D      ; Zero leaves the current projectile state intact.
81:AE59   8   8   LDA #$10
81:AE5B   8   8   STA $01           ; A nonzero marker selects terminal phase $10 and clears both substate bytes.
81:AE5D   8   8   STZ $02
81:AE5F   8   8   STZ $03
81:AE61   8   8   STZ $27           ; Clear projectile HP.
```

### 81:AF1F

An example of a different marker on the projectile

```asm
; Source    M   X   Instruction       Interpretation
81:AF1F   8   8   JSL $8491BE       ; Refresh terrain for the outgoing projectile.
81:AF23   8   8   LDA $2B
81:AF25   8   8   AND #$03          ; Either lateral contact bit is sufficient.
81:AF27   8   8   BEQ $81:AF46      ; No side contact bypasses the marker write below.
```

### 81:AF35

The owner marker can hold the attached sequence

```asm
; Source    M   X   Instruction       Interpretation
81:AF35   8   8   LDA #$3C
81:AF37   8   8   STA $38           ; Load 60 into the projectile countdown.
81:AF39   8   8   LDA #$06
81:AF3B   8   8   STA $01           ; Select projectile phase six.
81:AF3D   8   8   LDA #$01
81:AF3F   8   8   STA $37           ; Set the projectile marker. The attached segment checks this byte only for sequence advancement.
81:AF41   8   8   LDA #$02
81:AF43   8   8   STA $26
81:AF45   8   8   RTS
```

### 87:FBE1

Regular body link from the stage 02 event

```asm
; Source    M   X   Instruction       Interpretation
87:FBE1   8  16   INC $0000,X       ; The room event has already obtained a regular slot.
87:FBE4   8  16   LDA #$09
87:FBE6   8  16   STA $000A,X       ; Install the RT-55J body selector. The claw and chain allocations occur later.
```

### 81:CDB4

Arm subphase directory

```asm
; Source    M   X   Instruction       Interpretation
81:CDB4   8   8   LDX $02
81:CDB6   8   8   JMP ($CDB9,X)     ; The second and fourth words select two producers of the same projectile ID.
```

### 80:D4A3

Projectile slots have a separate iteration range

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; The projectile owner lives in one of eight slots beginning at $1428.
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2
80:D4AF   8   8   JSR $D4E9         ; Dispatch each occupied projectile.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Records have a 64-byte stride.
80:D4B8  16   8   CMP #$1628        ; Stop before $1628.
80:D4BB  16   8   BCC $80:D4A8
```

### 80:D257

Normal projectile pass precedes effect processing

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; On the ordinary path a new segment can enter the later effect pass.
```

### 80:D293

Select the effect pass

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; The pass choice depends on $1F17.
80:D296   8   8   BEQ $80:D29D
80:D298   8   8   JSR $D380         ; Restricted updates do not run new positive-status records.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Run the ordinary effect pass

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; Visit every occupied small-effect slot after the ordinary projectile pass.
```

## Sources

- `docs/parity/native-code/x1/x1-event-1d.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/bosses/encounters/X1-StingChameleon.md`
- `XSharp/Engine/RNG.cs`

## Open questions

- The linked-segment interpretation follows the two pointers, ordered placement, marker tests and shared constructor. The regular enemy, projectile and effect selectors belong to different tables. Recognition of the room and parent alone does not prove that all ten requests succeed.
- The width change at $81:F280 reuses the secondary pointer as a velocity word. The top-level flag read through the primary pointer still runs in free flight. Whether that pointer is ever stale or reused in play remains unknown.
- The attached state submits without testing the visibility return. In flight only matching parity can retire an offscreen segment here. No emulator trace, timing test or claim of managed parity is included.
