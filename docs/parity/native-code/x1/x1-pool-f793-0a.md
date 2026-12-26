# X1 — Road Attacker shot, firing timer and contact order

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Projectile $0A has no stage placement family. The placement index instead lists type 3 actor $11 at stage 00 records 81, 82 and 84, each with parameter zero. The Road Attacker driving path reaches $81:DC6E after the normal projectile pass. Success allocates a 64-byte record at integer offsets (+24 or -24, -12), signals actor $12 and consumes one RNG draw. The sixteen delays match RoadAttackerMotion.cs, including the extra increment that yields 71, 91 or 101 eligible calls. Exhaustion retries on the next eligible call without advancing RNG. The first projectile dispatch sets speed. Later dispatches move four pixels horizontally before contact and the lifetime check. A full display list leaves a successfully tested shot alive.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X1 enemy projectile at D | +$00 | 1 | The producer activates a free record at X. Normal updates require a nonzero byte and restricted updates require a negative byte. | `81:DC78`, `80:D4AB`, `80:D4C8`, `82:83A5` |
| X1 enemy projectile at D | +$01 | 1 | Phase zero initializes, phase two moves. The allocator requires this byte and activity to be zero. | `82:835D`, `82:8BF3`, `82:8C0F`, `82:83A5` |
| X1 enemy projectile at D | +$02 | 2 | State pair cleared on release. | `82:83A7` |
| X1 enemy projectile at D | +$04 | 3 | Horizontal position with eight fractional bits. The producer writes only the integer word. Speed has no fractional component. | `81:DC98`, `82:8241`, `82:8245`, `82:8251`, `82:8259` |
| X1 enemy projectile at D | +$07 | 3 | Vertical position. The integer word begins 12 pixels above the vehicle and is not integrated by this controller. | `81:DCA1`, `82:80C6` |
| X1 enemy projectile at D | +$0A | 1 | ID $0A in the $F793 projectile directory. | `81:DC7D`, `80:D4F9` |
| X1 enemy projectile at D | +$0B | 1 | Parameter cleared by the producer. The two local phases do not branch on this byte. | `81:DC80` |
| X1 enemy projectile at D | +$0E | 1 | Display byte. Prior low bits gate contact, then the current result governs retirement. | `80:D4F7`, `84:9B09`, `82:80D6`, `82:80DD`, `82:8C00` |
| X1 enemy projectile at D | +$11 | 1 | Inherited attributes normalized as (parent & $F0) \| $20. Bit 6 controls the launch side and speed. | `81:DC85`, `82:8C27`, `82:8C2D`, `82:8C2F` |
| X1 enemy projectile at D | +$12 | 1 | Display list offset zero. | `82:8C25`, `82:80E1` |
| X1 enemy projectile at D | +$16 | 1 | Group $21, selection zero. | `82:8C17`, `82:8C1B` |
| X1 enemy projectile at D | +$18 | 1 | Cleared during initialization. | `82:8C13` |
| X1 enemy projectile at D | +$1A | 2 | Signed speed +$0400 or -$0400 in units of 1/256 pixel per moving update. | `82:8C35`, `82:8C3A`, `82:8C3D`, `82:8243` |
| X1 enemy projectile at D | +$20 | 2 | Collision descriptor address $C10D, read using DBR $86. | `82:8C42`, `84:9C0F`, `84:9C47` |
| X1 enemy projectile at D | +$22 | 2 | Previous integer X saved by the normal pass. | `80:D4ED` |
| X1 enemy projectile at D | +$24 | 2 | Previous integer Y saved by the normal pass. | `80:D4F1` |
| X1 enemy projectile at D | +$26 | 1 | Contact amount one. | `82:8C23` |
| X1 enemy projectile at D | +$27 | 1 | Health byte initialized to one and required nonzero for the target-selection path. | `82:8C21`, `84:9B05` |
| X1 enemy projectile at D | +$28 | 1 | Initialized to two. Its downstream meaning is not established here. | `82:8C11` |
| X1 enemy projectile at D | +$2C | 2 | Additional control word cleared when freeing an off-window shot. | `82:83AB` |
| Road Attacker parent at D during emission | +$05 | 2 | Integer launch X before applying the facing-dependent 24-pixel offset. | `81:DC96` |
| Road Attacker parent at D during emission | +$08 | 2 | Integer launch Y before subtracting 12. | `81:DC9B` |
| Road Attacker parent at D during emission | +$11 | 1 | Parent attributes copied to the projectile before testing bit 6. | `81:DC83`, `81:DC85`, `81:DC88` |
| Road Attacker parent at D during emission | +$36 | 1 | Byte timer. Only calls reaching the driving tail count down here. Failure retries with one and success reloads a table byte plus one. | `81:D63D`, `81:DC6E`, `81:DCB4`, `81:DCBD` |
| X1 mirrored WRAM | $0BA6 | 2 | RNG state advanced only on successful projectile allocation. | `84:9089`, `84:9094`, `84:909B` |
| X1 mirrored WRAM | $1F14 | 1 | Mode gate choosing the normal or restricted projectile pass. | `80:D24D`, `80:D250` |
| X1 mirrored WRAM | $1E4D | 2 | Integer camera X used by the lifetime check. | `82:80B9` |
| X1 mirrored WRAM | $1E50 | 2 | Integer camera Y used by the lifetime check. | `82:80C8` |
| X1 mirrored WRAM | $00E8 | 1 | Display list zero count. A full 32-entry list skips the append without clearing the display byte. | `82:810B`, `82:8110`, `82:811C` |
| X1 mirrored WRAM | $0960 | 64 | Up to 32 direct-page addresses at two-byte stride. | `82:8112`, `82:8117` |
| ROM data bank $86 | $C10D | 4 | First four bytes of the projectile collision descriptor. Offsets X and Y are zero, horizontal half-extent is three and vertical half-extent is one. | `82:8C3F`, `84:9C4E`, `84:9C59`, `84:9C80`, `84:9CCE` |
| Road Attacker parent at D during emission | +$33 | 2 | Address of the linked upper record. A successful shot uses this instead of the projectile address for the final increment. | `81:D68C`, `81:DCB6` |
| Road Attacker upper record | +$33 | 2 | Address of the firing parent stored by the reciprocal link setup. | `81:D689`, `81:DCC2` |
| Road Attacker upper record | +$3B | 1 | A successful firing attempt increments this byte through X. The upper driving substate consumes it as a nonzero signal and clears it. | `81:DCB8`, `81:DD61`, `81:DD65` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7A7` | `26 F8` | `80` | `80:F826` | `80:D4FD` | Program-bank word at $80:F793 + 2 * $0A. |
| `80:F827` | `F3 8B 82` | encoded | `82:8BF3` | `80:F826` | Full three-byte operand of the projectile bridge. |
| `82:8C09` | `0D 8C` | `82` | `82:8C0D` | `82:8BF5` | Offset zero initializes the shot. Both table words use program bank $82. |
| `82:8C0B` | `47 8C` | `82` | `82:8C47` | `82:8BF5` | Offset two performs signed horizontal movement. |
| `82:8BF9` | `03 9B 84` | encoded | `84:9B03` | `82:8BF8` | Player or vehicle contact test. |
| `82:8BFD` | `B4 80 82` | encoded | `82:80B4` | `82:8BFC` | Display and lifetime test. |
| `82:8C05` | `A3 83 82` | encoded | `82:83A3` | `82:8C04` | Tail-call the record release routine. |
| `82:8C1C` | `07 8F 84` | encoded | `84:8F07` | `82:8C1B` | Initialize the static selection. |
| `82:8C40` | `0D C1` | `86` | `86:C10D` | `82:8C3F` | Literal collision descriptor address stored at +$20 under DBR $86. |
| `82:8C48` | `3E 82 82` | encoded | `82:823E` | `82:8C47` | Horizontal motion only. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Word selected by display offset zero. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Descriptor overlap test for the player. |
| `84:9B26` | `07 9D` | `84` | `84:9D07` | `84:9B25` | Player contact response. |
| `80:D4B0` | `E9 D4` | `80` | `80:D4E9` | `80:D4AF` | Normal projectile update. |
| `80:D4CF` | `F3 D4` | `80` | `80:D4F3` | `80:D4CE` | Restricted dispatch skips the integer-position snapshot. |
| `80:D4D8` | `B4 80 82` | encoded | `82:80B4` | `80:D4D7` | Display-only refresh. |
| `81:DC73` | `58 83 82` | encoded | `82:8358` | `81:DC72` | Allocate a 64-byte projectile at X. |
| `84:9B36` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B35` | Descriptor overlap test for the vehicle. |
| `84:9B3C` | `7E 9D` | `84` | `84:9D7E` | `84:9B3B` | Vehicle response. |
| `81:DCA7` | `86 90 84` | encoded | `84:9086` | `81:DCA6` | One RNG update after successful allocation. |
| `81:DCB2` | `1B C9` | `86` | `86:C91B` | `81:DCB1` | Absolute indexed operand for sixteen byte delays under DBR $86. |
| `80:D253` | `C0 D4` | `80` | `80:D4C0` | `80:D252` | Restricted projectile pass. |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Normal projectile pass. |
| `81:D78D` | `6E DC` | `81` | `81:DC6E` | `81:D78C` | Tail transfer into the projectile producer. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Parent actor pass. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Normal actor dispatch. |
| `80:F915` | `1C FA` | `80` | `80:FA1C` | `80:D55A` | Actor ID $11 selects the Road Attacker parent. |
| `80:F917` | `21 FA` | `80` | `80:FA21` | `80:D55A` | Actor ID $12 selects the linked upper record. |
| `80:FA1D` | `41 D5 81` | encoded | `81:D541` | `80:FA1C` | Parent actor. |
| `80:FA22` | `C0 DC 81` | encoded | `81:DCC0` | `80:FA21` | Upper actor. |
| `81:D5C3` | `E1 D6` | `81` | `81:D6E1` | `81:D547` | Parent phase two, word one of the actor-specific table. |
| `81:D6ED` | `3C D7` | `81` | `81:D73C` | `81:D6E3` | Parent substate two, the driving path. |
| `81:DD0F` | `3B DD` | `81` | `81:DD3B` | `81:DCD9` | Upper phase two selects the substate directory. |
| `81:DD42` | `57 DD` | `81` | `81:DD57` | `81:DD3D` | Upper driving substate. |
| `81:DD6A` | `07 8F 84` | encoded | `84:8F07` | `81:DD69` | Upper firing response. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D4E9

Snapshot the integer position and dispatch the hostile projectile.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20          ; Widen A for two word copies in the normal pass.
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22           ; Save integer X.
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24           ; Save integer Y.
80:D4F3  16   8   SEP #$20          ; The restricted pass can enter here, bypassing both saves.
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E           ; Clear bit 7 of the display byte before the controller runs. A previous $81 becomes one.
80:D4F9   8   8   LDA $0A           ; Read the pool-local ID.
80:D4FB   8   8   ASL A             ; Double the ID in byte A. ID $0A indexes byte offset $14 and clears carry.
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Jump through the word in program bank $80 using byte X.
```

### 80:F826

Call the controller in bank $82.

```asm
; Source    M   X   Instruction       Interpretation
80:F826   8   8   JSL $828BF3       ; Long call with D at the current 64-byte projectile record.
80:F82A   8   8   RTS               ; The short return goes back to the loop that called the dispatch routine.
```

### 82:8BF3

Run one of two states, check contact, then display or free the slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8BF3   8   8   LDX $01           ; Read the phase as a byte offset. No multiplication or range check occurs here.
82:8BF5   8   8   JSR ($8C09,X)     ; Call the selected state through a bank-local word.
82:8BF8   8   8   JSL $849B03       ; Test contact using the previous display byte with bit 7 cleared. The returned contact code is ignored.
82:8BFC   8   8   JSL $8280B4       ; Test the current position against the display window after contact.
82:8C00   8   8   LDA $0E           ; Reload the new display byte.
82:8C02   8   8   BNE $82:8C08      ; Keep any nonzero result.
82:8C04   8   8   JML $8283A3       ; A zero result frees the projectile immediately, without a separate removal phase.
```

### 82:8C08

Retain the displayed record.

```asm
; Source    M   X   Instruction       Interpretation
82:8C08   8   8   RTL               ; Return to the bridge at $80:F82A.
```

### 82:8C0D

Initialize once and choose velocity from the copied facing bit.

```asm
; Source    M   X   Instruction       Interpretation
82:8C0D   8   8   LDA #$02
82:8C0F   8   8   STA $01           ; Set phase two. This dispatch does not integrate velocity.
82:8C11   8   8   STA $28           ; Store two at +$28.
82:8C13   8   8   STZ $18           ; Clear +$18.
82:8C15   8   8   LDA #$21
82:8C17   8   8   STA $16           ; Use group $21.
82:8C19   8   8   LDA #$00
82:8C1B   8   8   JSL $848F07       ; Select entry zero once. The moving state has no sequence-advance call.
82:8C1F   8   8   LDA #$01
82:8C21   8   8   STA $27           ; Enable the normal contact path.
82:8C23   8   8   STA $26           ; Set the contact amount to one.
82:8C25   8   8   STZ $12           ; Use display list offset zero.
82:8C27   8   8   LDA $11
82:8C29   8   8   AND #$F0          ; Discard the low nibble of the inherited attributes.
82:8C2B   8   8   ORA #$20
82:8C2D   8   8   STA $11           ; Force bit 5 and preserve bit 6.
82:8C2F   8   8   AND #$40
82:8C31   8   8   REP #$20          ; Only A widens. REP leaves the zero result of the facing test intact.
82:8C33  16   8   BEQ $82:8C3A      ; A clear facing bit takes the negative-speed path.
82:8C35  16   8   LDA #$0400        ; Facing bit set selects +4 pixels per moving update.
82:8C38  16   8   BRA $82:8C3D
```

### 82:8C3A

Set signed 8.8 speed and collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
82:8C3A  16   8   LDA #$FC00        ; Facing bit clear selects -4 pixels per moving update.
82:8C3D  16   8   STA $1A           ; Both paths write the signed horizontal speed.
82:8C3F  16   8   LDA #$C10D        ; Literal descriptor address under the usual X1 data bank $86.
82:8C42  16   8   STA $20           ; Use the same descriptor for both directions.
82:8C44  16   8   SEP #$20          ; Return to the common contact path with byte A.
82:8C46   8   8   RTS
```

### 82:8C47

Integrate only X on subsequent dispatches.

```asm
; Source    M   X   Instruction       Interpretation
82:8C47   8   8   JSL $82823E       ; Update all three bytes of X, leaving Y unchanged.
82:8C4B   8   8   RTS               ; Return for contact processing, even if the movement just left the display window.
```

### 82:823E

Add the speed to the low word of X and propagate carry for nonnegative motion.

```asm
; Source    M   X   Instruction       Interpretation
82:823E   8   8   PHP
82:823F   8   8   REP #$21          ; Widen A and clear carry.
82:8241  16   8   LDA $04
82:8243  16   8   ADC $1A           ; Add the signed 8.8 speed to the fractional byte and low pixel byte.
82:8245  16   8   STA $04           ; Store the result before testing the velocity sign.
82:8247  16   8   SEP #$20
82:8249   8   8   BIT $1B           ; BIT preserves the carry from the low-word addition.
82:824B   8   8   BMI $82:8255      ; Negative speed uses the high extension byte $FF.
82:824D   8   8   LDA $06
82:824F   8   8   ADC #$00          ; With positive speed add only carry to the top byte.
82:8251   8   8   STA $06
82:8253   8   8   PLP               ; Restore the caller status.
```

### 82:8254

Return after nonnegative motion.

```asm
; Source    M   X   Instruction       Interpretation
82:8254   8   8   RTL               ; The fractional byte is unchanged by this whole-pixel speed.
```

### 82:80B4

Use the display rectangle as the lifetime boundary.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; Bias the camera-relative integer X by 32.
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Unsigned comparison keeps X offsets from -32 through 287.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; Bias the Y difference by 16.
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Accept Y offsets from -16 through 239.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; A miss writes zero, causing this controller to release the slot.
82:80D8   8   8   RTL
```

### 82:80D9

Commit the new display byte and select a list.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; On success store $81. The next pass will clear its high bit before the contact gate.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Use +$12 as a byte offset. This controller initialized it to zero.
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Jump through the program-bank list table.
```

### 82:83A3

Clear the four control words of a released projectile.

```asm
; Source    M   X   Instruction       Interpretation
82:83A3   8   8   REP #$20
82:83A5  16   8   STZ $00           ; Zero activity and phase together.
82:83A7  16   8   STZ $02           ; Clear the next state pair.
82:83A9  16   8   STZ $0E           ; Clear the display and selection flags.
82:83AB  16   8   STZ $2C           ; Clear +$2C and +$2D. The position fractions and speed words are left intact.
82:83AD  16   8   SEP #$20          ; Restore byte A for the bridge return.
82:83AF   8   8   RTL
```

### 82:8358

Find the first free hostile projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; Start at $1428 with 16-bit A and indices.
82:835D  16  16   LDA $0000,X       ; Read activity and phase together.
82:8360  16  16   BEQ $82:833B      ; Both must be zero. Branch to the shared success return.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040        ; Step by 64 bytes.
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628
82:836B  16  16   BCC $82:835D      ; Stop before $1628, after eight failed probes.
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01          ; Exhaustion returns A = 1 and Z clear with word indices.
82:8371   8  16   RTL
```

### 82:833B

Successful projectile allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set Z and restore byte A. X remains the 16-bit slot address.
82:833D   8  16   RTL
```

### 84:9B03

Check prior visibility and player control gates.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10          ; Widen the indices only.
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; The initialized +$27 value of one avoids the alternate branch.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Skip contact if the display byte is zero. A normally released and reused shot therefore cannot hit on its first initialization.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; The global gate can also suppress contact.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; Either player control byte can redirect to the alternate target.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28
84:9B1C   8  16   LDX #$0BA8        ; Use the player base at $0BA8.
84:9B1F   8  16   JSL $849C0E       ; Compare the two collision descriptors.
84:9B23   8  16   BCC $84:9B3E      ; Carry clear skips the response.
84:9B25   8  16   JMP $9D07         ; Player overlap takes the shared response path.
```

### 80:D4A3

Advance the eight hostile projectile slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428        ; The first slot is $1428.
80:D4A8  16   8   TCD
80:D4A9  16   8   SEP #$30          ; Normalize both widths to eight bits before each call.
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2      ; Skip a zero activity byte.
80:D4AF   8   8   JSR $D4E9         ; Save old integer coordinates before dispatching the ID.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040        ; Advance 64 bytes in word A.
80:D4B8  16   8   CMP #$1628
80:D4BB  16   8   BCC $80:D4A8      ; Exclusive end $1628 leaves $15E8 as the last slot.
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4C0

Restricted pass spans both 64-byte pools.

```asm
; Source    M   X   Instruction       Interpretation
80:D4C0   8   8   REP #$20
80:D4C2  16   8   LDA #$1228        ; This pass starts at $1228 and includes $1428 through $15E8.
80:D4C5  16   8   TCD
80:D4C6  16   8   SEP #$30
80:D4C8   8   8   LDA $00
80:D4CA   8   8   BEQ $80:D4DB      ; Skip inactive records.
80:D4CC   8   8   BPL $80:D4D3      ; Positive activity, including the newly allocated shot value one, takes the display-only branch.
80:D4CE   8   8   JSR $D4F3         ; Negative activity enters the dispatch routine after its snapshot.
80:D4D1   8   8   BRA $80:D4DB
```

### 80:D4D3

Retain eligible display records without advancing their states.

```asm
; Source    M   X   Instruction       Interpretation
80:D4D3   8   8   LDA $0E
80:D4D5   8   8   BPL $80:D4DB      ; A clear display sign bit suppresses even the display helper.
80:D4D7   8   8   JSL $8280B4       ; Call the display test alone. There is no projectile release branch in this path.
80:D4DB   8   8   REP #$21
80:D4DD  16   8   TDC
80:D4DE  16   8   ADC #$0040
80:D4E1  16   8   CMP #$1628        ; Use the same exclusive upper limit.
80:D4E4  16   8   BCC $80:D4C5
80:D4E6  16   8   SEP #$30
80:D4E8   8   8   RTS
```

### 81:DC6E

Decrement the Road Attacker firing timer before making a request.

```asm
; Source    M   X   Instruction       Interpretation
81:DC6E   8   8   DEC $36           ; An entering zero wraps to $FF. Only an entering one triggers a request.
81:DC70   8   8   BNE $81:DCBF      ; A nonzero result returns immediately.
81:DC72   8   8   JSL $828358       ; Use the eight-slot projectile allocator. It returns byte A, word indices and Z as the result.
```

### 81:DC76

Initialize a successful shot and branch on the parent facing bit.

```asm
; Source    M   X   Instruction       Interpretation
81:DC76   8  16   BNE $81:DCBB      ; On exhaustion skip setup, RNG and linked feedback. The tail increments the expired timer to one.
81:DC78   8  16   INC $0000,X       ; Increase the zero activity byte to one. The adjacent phase remains zero.
81:DC7B   8  16   LDA #$0A
81:DC7D   8  16   STA $000A,X       ; Write ID $0A at the newly allocated slot.
81:DC80   8  16   STZ $000B,X       ; Clear its parameter.
81:DC83   8  16   LDA $11
81:DC85   8  16   STA $0011,X       ; Copy all parent attributes before the shot normalizes the low bits.
81:DC88   8  16   AND #$40
81:DC8A   8  16   REP #$21          ; Switch A to word mode and clear carry without changing Z.
81:DC8C  16  16   BEQ $81:DC93      ; Facing bit clear selects a negative offset.
81:DC8E  16  16   LDA #$0018        ; The opposite facing uses +24 pixels.
81:DC91  16  16   BRA $81:DC96
```

### 82:8255

Propagate the carry and sign of negative horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
82:8255   8   8   LDA $06
82:8257   8   8   ADC #$FF          ; An extension byte of $FF and the low-word carry update the top byte.
82:8259   8   8   STA $06
82:825B   8   8   PLP               ; Restore status.
```

### 82:825C

Return after negative motion.

```asm
; Source    M   X   Instruction       Interpretation
82:825C   8   8   RTL               ; The position update is complete.
```

### 84:9B28

Ride Armor route selected by the player control bytes.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; An inactive vehicle rejects the attempt.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; The vehicle gate at $0E48 also rejects a nonzero byte.
84:9B32   8  16   LDX #$0E18        ; Select vehicle base $0E18.
84:9B35   8  16   JSL $849C0E       ; Compare against the vehicle collision descriptor.
84:9B39   8  16   BCC $84:9B3E
84:9B3B   8  16   JMP $9D7E         ; Overlap goes to the vehicle response without a second player probe.
```

### 84:9B3E

Common no-contact return.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10          ; Restore byte indices before returning zero in A.
84:9B40   8   8   LDA #$00
84:9B42   8   8   RTL
```

### 84:9086

Advance the shared RNG only for a successfully allocated shot.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8  16   PHP
84:9087   8  16   REP #$20
84:9089  16  16   LDA $0BA6         ; Read the current state word.
84:908C  16  16   ASL A
84:908D  16  16   CLC
84:908E  16  16   ADC $0BA6         ; Compute three times that word modulo 65536.
84:9091  16  16   XBA               ; Exchange bytes so the product high byte is accessible in byte mode.
84:9092  16  16   SEP #$20
84:9094   8  16   STA $0BA7         ; Store that byte at $0BA7.
84:9097   8  16   CLC
84:9098   8  16   ADC $0BA6         ; Add it to the old low byte modulo 256.
84:909B   8  16   STA $0BA6         ; The resulting low byte is both stored and returned in A.
84:909E   8  16   PLP               ; Restore byte A and word indices for the caller.
```

### 84:909F

Return the RNG result.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8  16   RTL               ; The firing code masks it to four bits.
```

### 80:801B

Establish the normal X1 data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86          ; The absolute indexed cooldown reads and descriptor addresses assume DBR $86.
80:801D   8   8   PHA
80:801E   8   8   PLB
```

### 81:DC93

Write the child coordinates, sample a delay and signal the other parent record.

```asm
; Source    M   X   Instruction       Interpretation
81:DC93  16  16   LDA #$FFE8        ; Facing bit clear selects -24.
81:DC96  16  16   ADC $05           ; Both signed offsets add to integer parent X. Carry was cleared at $81:DC8A.
81:DC98  16  16   STA $0005,X       ; Write only the integer X word. The slot retains +$04.
81:DC9B  16  16   LDA $08
81:DC9D  16  16   CLC
81:DC9E  16  16   ADC #$FFF4        ; Subtract 12 pixels from parent Y.
81:DCA1  16  16   STA $0008,X       ; Write only integer Y. The slot retains +$07.
81:DCA4  16  16   SEP #$20
81:DCA6   8  16   JSL $849086       ; Successful attempts consume one RNG update.
81:DCAA   8  16   AND #$0F          ; Select the low nibble.
81:DCAC   8  16   XBA               ; Two byte swaps around a zero load remove the hidden high byte.
81:DCAD   8  16   LDA #$00
81:DCAF   8  16   XBA
81:DCB0   8  16   TAX               ; Transfer the zero-extended nibble to word X.
81:DCB1   8  16   LDA $C91B,X       ; The sixteen byte entries at $86:C91B contain 70, 90 or 100.
81:DCB4   8  16   STA $36           ; Set the parent timer to the selected delay before the common increment.
81:DCB6   8  16   LDX $33           ; Replace the projectile address with the linked slot address.
81:DCB8   8  16   INC $003B,X       ; Increment byte +$3B on the linked record, only after success.
```

### 81:DCBB

Success and failure both increment the timer.

```asm
; Source    M   X   Instruction       Interpretation
81:DCBB   8  16   SEP #$10          ; Both allocator routes restore byte indices.
81:DCBD   8   8   INC $36           ; Failure changes zero to one for a retry on the next eligible call. Success changes 70, 90 or 100 to 71, 91 or 101.
81:DCBF   8   8   RTS               ; The original nonzero timer path reaches this return without an increment.
```

### 84:9C0E

Reject a null projectile descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Read the descriptor word supplied at initialization.
84:9C11   8  16   BNE $84:9C16
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; A null word returns carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Reject a null target descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; The selected target must also provide a descriptor.
84:9C19   8  16   BNE $84:9C1E
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC
84:9C1D   8  16   RTL
```

### 84:9C1E

Copy integer positions and attributes, then add descriptor half-extents.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X       ; Read integer target X. Fractional position bytes do not contribute.
84:9C24  16  16   STA $0004
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006
84:9C2D  16  16   LDA $05           ; Read integer projectile X.
84:9C2F  16  16   STA $000C
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X       ; Save target attributes for the facing test.
84:9C3C   8  16   STA $0008
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009         ; Save projectile attributes.
84:9C44   8  16   LDY $0020,X       ; Y indexes the target descriptor and X indexes the projectile descriptor.
84:9C47   8  16   LDX $20
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Switch direct page to zero for scratch values.
84:9C4E   8  16   LDA $0002,X       ; The projectile horizontal half-extent at $86:C10F is three.
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y       ; Add both horizontal half-extents in byte mode.
84:9C55   8  16   STA $00
84:9C57   8  16   STZ $01
84:9C59   8  16   LDA $0003,X       ; The projectile vertical half-extent at $86:C110 is one.
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y       ; Add the vertical half-extents and clear the next byte.
84:9C60   8  16   STA $02
84:9C62   8  16   STZ $03
```

### 84:9C64

Compare the absolute distance of facing-adjusted horizontal centers.

```asm
; Source    M   X   Instruction       Interpretation
84:9C64   8  16   REP #$21
84:9C66  16  16   LDA $0000,Y       ; Sign-extend the target X offset.
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07           ; The high byte of this word contains the target attributes. Bit 6 determines the sign of the offset.
84:9C76  16  16   BVC $84:9C7C
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A
84:9C7E  16  16   STZ $10
84:9C80  16  16   LDA $0000,X       ; Read the projectile X offset, zero for this descriptor.
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08           ; Check the projectile facing bit.
84:9C90  16  16   BVC $84:9C96
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C           ; Add projectile integer X.
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; Subtract the target integer X and its offset.
84:9C9E  16  16   BPL $84:9CA6
84:9CA0  16  16   DEC $10           ; Record the negative direction and take the absolute value.
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Subtract the absolute separation from the sum of half-widths.
84:9CAD  16  16   INC A             ; Add one to the penetration amount without changing carry.
84:9CAE  16  16   STA $04
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00
84:9CBA  16  16   BCC $84:9D01      ; Carry clear means separated. Exact equality continues to Y.
```

### 84:9CBC

Compare vertical centers with the same inclusive edge rule.

```asm
; Source    M   X   Instruction       Interpretation
84:9CBC  16  16   LDA $0001,Y       ; Sign-extend the target Y offset.
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A
84:9CCC  16  16   STZ $10
84:9CCE  16  16   LDA $0001,X       ; Read the projectile Y offset, also zero.
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E           ; Add projectile Y after explicitly clearing carry.
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Subtract the two target contributions.
84:9CE5  16  16   BPL $84:9CED
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06           ; Store the absolute vertical distance.
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; Subtract distance from the sum of half-heights. Carry set includes equality.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; The following cleanup preserves this carry for the caller.
```

### 80:D24D

Choose the projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14         ; Read the mode flag in byte X.
80:D250   8   8   BEQ $80:D257      ; Zero selects the normal eight-slot pass.
80:D252   8   8   JSR $D4C0         ; Nonzero selects the restricted loop.
80:D255   8   8   BRA $80:D25A
```

### 80:D257

Run ordinary projectile updates.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; Call the loop over $1428 through $15E8.
```

### 84:9D01

Preserve the overlap result and restore direct page.

```asm
; Source    M   X   Instruction       Interpretation
84:9D01  16  16   SEP #$20          ; Narrow A without modifying carry.
84:9D03   8  16   PLD               ; Restore the projectile direct page and the original word indices.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL               ; Carry is set exactly when both distance tests pass for valid descriptors.
```

### 82:810B

Attempt to append the projectile to display list zero.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20          ; Compare the byte count against 32 records.
82:8110   8   8   BCS $82:811F      ; A full list returns with +$0E still $81. The shot survives even if no record can be queued.
82:8112   8   8   ASL A             ; Multiply the count by two for the word index.
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Append the direct-page address to the list.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Increment the count only after an append.
82:811F   8   8   RTL
```

### 81:D63B

Initial parent firing delay.

```asm
; Source    M   X   Instruction       Interpretation
81:D63B   8   8   LDA #$64
81:D63D   8   8   STA $36           ; Seed the timer to 100 in this initialization path.
```

### 81:D774

The driving path tail-calls the firing check.

```asm
; Source    M   X   Instruction       Interpretation
81:D774   8   8   JSR $DBF5         ; Check obstacles before the shot timer.
81:D777   8   8   LDA $2B
81:D779   8   8   AND #$04
81:D77B   8   8   BNE $81:D785      ; A set ground bit skips the local substate reset.
81:D77D   8   8   LDA #$FF
81:D77F   8   8   STA $2F
81:D781   8   8   STZ $02           ; Clear the driving substate on this branch. The shared tail still runs.
81:D783   8   8   STZ $03
81:D785   8   8   JSL $848EEA       ; Advance the parent sequence.
81:D789   8   8   JSR $DB3A         ; The parent condition check returns to the same firing tail.
81:D78C   8   8   JMP $DC6E         ; The jump lets the timer RTS return directly to the driving caller.
```

### 80:D267

Check the parent pool later in the same scheduler pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; This separate actor-pool mode check follows the projectile pass.
80:D26A   8   8   BEQ $80:D271      ; Zero selects the ordinary actor loop.
80:D26C   8   8   JSR $D51D         ; Otherwise use the restricted actor loop.
80:D26F   8   8   BRA $80:D274
```

### 80:D271

Run the ordinary actor loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; A shot allocated here has missed the earlier normal projectile pass.
```

### 80:D500

The parent uses a separate pool with the same stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start the normal actor pool at $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546         ; Update each active actor.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228        ; The pool ends at $1228.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Resolve the Road Attacker and its linked upper record.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear the actor display sign bit.
80:D556   8   8   LDA $0A           ; Read this actor ID independently of the projectile ID.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The $F8F3 directory has separate entries for $11 and $12.
```

### 80:FA1C

Parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA1C   8   8   JSL $81D541       ; Enter the actor that owns the firing counter.
80:FA20   8   8   RTS
```

### 80:FA21

Upper record bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FA21   8   8   JSL $81DCC0       ; Enter the actor that receives the firing indication.
80:FA25   8   8   RTS
```

### 81:D688

Create the reciprocal link when a later actor slot is available.

```asm
; Source    M   X   Instruction       Interpretation
81:D688  16  16   TDC
81:D689  16  16   STA $0033,X       ; Store the parent direct page into the upper record at +$33.
81:D68C  16  16   STX $33           ; Store the upper address into the parent at +$33.
81:D68E  16  16   LDA #$C8DF
81:D691  16  16   STA $20
81:D693  16  16   STA $38
81:D695  16  16   SEP #$20
81:D697   8  16   INC $0000,X       ; Activate the upper record.
81:D69A   8  16   LDA #$12
81:D69C   8  16   STA $000A,X       ; Set ID $12 in the actor directory.
```

### 81:D541

Select the parent phase.

```asm
; Source    M   X   Instruction       Interpretation
81:D541   8   8   LDA $3D
81:D543   8   8   TSB $11
81:D545   8   8   LDX $01           ; Use the parent phase as an even byte offset.
81:D547   8   8   JSR ($D5C1,X)     ; Phase two selects the driving state group.
```

### 81:D6E1

Parent substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
81:D6E1   8   8   LDX $02           ; Read the parent substate.
81:D6E3   8   8   JSR ($D6EB,X)     ; Offset two is the path that reaches the firing check.
81:D6E6   8   8   JSL $849B03       ; The producer returns here, before the parent contact call.
81:D6EA   8   8   RTS
```

### 81:D73C

Update driving and any transition before reaching the firing tail.

```asm
; Source    M   X   Instruction       Interpretation
81:D73C   8   8   LDA $03
81:D73E   8   8   BNE $81:D75A      ; After the first call skip the setup.
81:D740   8   8   INC $03
81:D742   8   8   LDA #$40
81:D744   8   8   TRB $11
81:D746   8   8   LDA $37
81:D748   8   8   TSB $11           ; Apply the saved facing after clearing bit 6.
81:D74A   8   8   LDA #$07
81:D74C   8   8   JSL $848F07
81:D750   8   8   STZ $1C
81:D752   8   8   SEP #$20
81:D754   8   8   LDA #$10
81:D756   8   8   STA $1F
81:D758   8   8   STZ $1E
81:D75A   8   8   JSR $DB05         ; Update parent motion.
81:D75D   8   8   JSL $8491BE
81:D761   8   8   LDA $3A
81:D763   8   8   BEQ $81:D769
81:D765   8   8   DEC $3A
81:D767   8   8   BNE $81:D774      ; A nonzero inhibition count skips the transition check.
81:D769   8   8   JSR $DAF2
81:D76C   8   8   BEQ $81:D774
81:D76E   8   8   LDA #$04
81:D770   8   8   STA $02           ; A transition can select substate four without bypassing the firing tail.
81:D772   8   8   STZ $03
```

### 81:DCC0

Upper record synchronizes to the linked parent and runs its own phase.

```asm
; Source    M   X   Instruction       Interpretation
81:DCC0   8   8   REP #$30
81:DCC2  16  16   LDX $33           ; The parent address is a word at +$33.
81:DCC4  16  16   LDA $0005,X
81:DCC7  16  16   STA $05           ; Copy integer X.
81:DCC9  16  16   LDA $0008,X
81:DCCC  16  16   STA $08           ; Copy integer Y.
81:DCCE  16  16   SEP #$20
81:DCD0   8  16   LDA $0011,X
81:DCD3   8  16   STA $11           ; Inherit the current attributes.
81:DCD5   8  16   SEP #$10
81:DCD7   8   8   LDX $01
81:DCD9   8   8   JSR ($DD0D,X)     ; The upper record uses its own table.
```

### 81:DD3B

Select the upper driving substate.

```asm
; Source    M   X   Instruction       Interpretation
81:DD3B   8   8   LDX $02
81:DD3D   8   8   JMP ($DD40,X)     ; Raw offset two leads to the consumer of the shot signal.
```

### 81:DD57

Consume the firing signal on the upper actor.

```asm
; Source    M   X   Instruction       Interpretation
81:DD57   8   8   LDA $03
81:DD59   8   8   BNE $81:DD61
81:DD5B   8   8   LDA #$03
81:DD5D   8   8   JSL $848F07
81:DD61   8   8   LDA $3B           ; Read the byte incremented after a successful projectile allocation.
81:DD63   8   8   BEQ $81:DD6D      ; Zero skips the selection change.
81:DD65   8   8   STZ $3B           ; Clear the whole byte after observing it.
81:DD67   8   8   LDA #$05
81:DD69   8   8   JSL $848F07       ; Request selection five on the upper record.
81:DD6D   8   8   JSL $848EEA       ; Advance the selection in the same call.
81:DD71   8   8   RTS
```

## Sources

- `XSharp.Enemies.X1/Enemies/Functional/RoadAttacker.cs`
- `XSharp.Enemies.X1/Enemies/Functional/RoadAttackerMotion.cs`
- `docs/enemies/projectile-review.md`
- `docs/parity/x1-intro/road-attacker-shot.md`
- `docs/parity/x1-intro/README.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`

## Open questions

- The C# helper uses the configured viewport width and height, KillOnOffscreen and a global entity limit. The reviewed native shot uses fixed camera bounds and an eight-slot allocator. The C# shot checks an unmounted player directly. The native gates can redirect to Ride Armor. A separate host vehicle path was not ruled out.
- The USA Rev 1 initialization and movement addresses in the highway notes are seven bytes later than the reviewed USA 1.0 entries. This static review did not measure frame timing, full damage responses, parent delivery and relocation behavior, queue saturation or camera behavior in play.
