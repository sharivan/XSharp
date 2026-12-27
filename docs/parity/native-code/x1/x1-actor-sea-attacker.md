# X1 — Sea Attacker movement, hit response and queue selection

X1 USA 1.0 review, SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1. The type 2 emitter $0F creates actor $1C in the 15-slot type 3 pool. The body dispatches its state before checking attacks and contact against the previous visibility byte. Each valid rise takes eight moves. Transformation changes the hitbox before swimming, and the threshold check precedes both movement calls. A word-sized facing update also changes the submission queue. Left clears the adjacent +$12 byte while right preserves it. The target-height setup resets that byte to four, but the second facing decision can clear it again for the entire swim. A full queue skips its pointer store without clearing the visibility byte. The stage 01 probe now executes all five marker groups and the movement tables at $86:CB10–CB23 (file $034B10–034B23). Separate paired contact tests compare the same engine controller and touching predicate with both original forms. See x1-event-0f for the preparation effect.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| X1 type 3 actor at $0E68 + $40 * slot | +$00 | 1 | Slot activity. The controller increments the allocated byte, and direct release clears the activity and phase together. | `82:FC1C`, `82:839A` |
| X1 type 3 actor at $0E68 + $40 * slot | +$01 | 1 | Phase table byte offset. Zero initializes, two rises, four holds or swims, and six destroys on the next dispatch if still allocated. | `82:A189`, `82:827F`, `82:A241`, `82:A1A0` |
| X1 type 3 actor at $0E68 + $40 * slot | +$02 | 1 | Subphase offset. Rise uses zero then two. Phase four visits zero, four and two in that order. Fatal admission clears it. | `82:A206`, `82:A22F`, `82:A246`, `82:A254`, `82:A270`, `82:A2B4`, `82:A1A2` |
| X1 type 3 actor at $0E68 + $40 * slot | +$03 | 1 | Snapshot of the current phase on nonfatal hit. The target-height transition clears it as the high byte of the +$02 store. | `82:A1A8`, `82:A246` |
| X1 type 3 actor at $0E68 + $40 * slot | +$05 | 2 | Integer X word. The emitter leaves the +$04 subpixel intact. The body stores its initial integer position as home. | `82:FC0D`, `82:A1F9`, `82:A2E6`, `87:A3EE` |
| X1 type 3 actor at $0E68 + $40 * slot | +$08 | 2 | Integer Y word. The emitter retains +$07. Rise completion requires exact integer equality. | `82:FC12`, `82:A227`, `82:A238`, `82:A23A` |
| X1 type 3 actor at $0E68 + $40 * slot | +$0A | 1 | Actor ID $1C, used as twice the ID in dispatch and twice ID minus two for setup. | `82:FC19`, `80:D556`, `82:8285` |
| X1 type 3 actor at $0E68 + $40 * slot | +$0B | 1 | The complete subtype byte. Nonzero selects alternate rise data. Bit 7 additionally admits a vertical check in the range helper. | `82:FC21`, `82:A216`, `82:A30F`, `87:A40B`, `87:A40D` |
| X1 type 3 actor at $0E68 + $40 * slot | +$0C | 2 | Parent emitter direct page, copied as a low WRAM address. Neither body removal site uses link-based rearming. | `82:FC08`, `82:A1C8`, `82:A2D3` |
| X1 type 3 actor at $0E68 + $40 * slot | +$0E | 1 | Previous visibility used by the attack and contact gates. $81 after a positive visibility test becomes $01 at dispatch. Both queue-overflow paths leave the new $81 intact. | `80:D554`, `84:9B51`, `84:9B09`, `82:80D6`, `82:80DD`, `82:8110`, `82:813A` |
| X1 type 3 actor at $0E68 + $40 * slot | +$0F | 1 | Program flags byte. The transformation transition compares it exactly with $80. | `82:A2BE`, `82:A2C0` |
| X1 type 3 actor at $0E68 + $40 * slot | +$11 | 1 | Facing bit 6 controls horizontal center mirroring. Bits 1 through 3 are saved and restored or cleared on hits. Transformation sets bits 4 and 5. | `82:A1D9`, `82:A1AE`, `82:A1B6`, `82:A276`, `82:A2F4`, `82:A304`, `84:9C3F`, `84:9C8E` |
| X1 type 3 actor at $0E68 + $40 * slot | +$12 | 1 | Queue table byte offset. Initialized to four and reset to four by rise setup. The left-facing word mask clears the adjacent high byte to zero. The right-facing OR preserves it. | `82:A1E9`, `82:A212`, `82:A2F4`, `82:A301`, `82:A304`, `82:80E1` |
| X1 type 3 actor at $0E68 + $40 * slot | +$1A | 2 | Signed 8.8 horizontal rate. Set to plus or minus four pixels and applied only in swim. Range failure replaces it with zero. | `82:A2FB`, `82:A309`, `82:A29A`, `82:A329` |
| X1 type 3 actor at $0E68 + $40 * slot | +$1C | 2 | Signed 8.8 upward speed. Subtracted from 16.8 Y. Cleared on entry to swimming and set to -6 pixels at the fall threshold. | `82:A31F`, `82:A2AE`, `82:A2B0`, `82:A32E`, `82:A29E` |
| X1 type 3 actor at $0E68 + $40 * slot | +$20 | 2 | Bank-relative collision pointer. The tall shape is replaced by the centered sphere at 40 remaining updates, before the same update's collision scan. | `82:A1F7`, `82:A27D`, `84:9C0F`, `84:9C47` |
| X1 type 3 actor at $0E68 + $40 * slot | +$26 | 1 | Contact damage initialized to two. | `82:A1E5` |
| X1 type 3 actor at $0E68 + $40 * slot | +$27 | 1 | Two initial HP. Raw zero skips collision work. The scanner strips bit 7, and the local lethal test masks it off again. | `82:A1E1`, `82:A18E`, `84:9B49`, `82:A19A` |
| X1 type 3 actor at $0E68 + $40 * slot | +$28 | 1 | Resistance row three, separate from the active box selector. | `82:8283`, `84:9E1E`, `84:9E25` |
| X1 type 3 actor at $0E68 + $40 * slot | +$30 | 1 | Zero on initialization. A nonzero value suppresses the incoming weapon scan. | `82:829F`, `84:9B4D` |
| X1 type 3 actor at $0E68 + $40 * slot | +$33 | 1 | Even byte index into the paired rise height and speed tables. The standard group emits 4, 2, 0. The alternate group emits 2, 0. | `82:FC02`, `82:A214`, `82:A30B` |
| X1 type 3 actor at $0E68 + $40 * slot | +$34 | 1 | Stored copy of the initial +$11 bits masked by $0E. | `82:A1DD`, `82:A1B2` |
| X1 type 3 actor at $0E68 + $40 * slot | +$37 | 1 | An independent byte initialized to 60. The phase-four countdown consumes +$3A. | `82:A1ED`, `82:A260` |
| X1 type 3 actor at $0E68 + $40 * slot | +$38 | 2 | Integer target height modulo 65536. | `82:A229`, `82:A23A` |
| X1 type 3 actor at $0E68 + $40 * slot | +$3A | 2 | Loaded as the word 60. Only its low byte is decremented. The thresholds are 40 for the sphere and zero for swimming. | `82:A24B`, `82:A260`, `82:A264`, `82:A2A7` |
| X1 type 3 actor at $0E68 + $40 * slot | +$3C | 2 | Integer X captured at initialization, transferred to scratch as the range reference before each swim step. | `82:A1FB`, `82:A28A`, `82:A28C` |
| ROM bank $86 | $CB10 | 6 | Three signed displacement words in pixels. Pair by equal byte offsets with the three normal rates. | `82:A223`, `82:A227` |
| ROM bank $86 | $CB16 | 4 | Two signed displacement words for nonzero subtype. | `82:A21C`, `82:A227` |
| ROM bank $86 | $CB1A | 6 | Three 8.8 rates for subtype zero. | `82:A31C`, `82:A31F` |
| ROM bank $86 | $CB20 | 4 | Two 8.8 rates for the alternate group. | `82:A315`, `82:A31F` |
| ROM bank $86 | $CB24 | 4 | Tall geometry bytes used by the box test. Signed center (+2,-4) and unsigned radii (7,19). Right-facing bit 6 gives horizontal center -2. Only the first four bytes are described. | `82:A1F4`, `84:9C4E`, `84:9C59`, `84:9C80`, `84:9CCE` |
| ROM bank $86 | $CB29 | 4 | Sphere geometry bytes used by the same test. Center (0,0), radii (8,8). | `82:A27A`, `84:9C4E`, `84:9C59`, `84:9C80`, `84:9CCE` |
| ROM bank $86 | $EFD7 | 30 | Thirty reviewed unsigned damage columns of row three. The first four are 1, 2, 4 and 4. The lookup itself applies no explicit column bound here. | `84:9E25`, `84:9E29`, `84:9E40` |
| X1 low WRAM | $00E8 | 1 | Entry count for the queue selected by byte offset zero. | `82:810B`, `82:8110`, `82:811C` |
| X1 low WRAM | $0960 | 64 | Up to 32 little-endian actor addresses at two-byte stride for selector zero. | `82:8112`, `82:8117` |
| X1 low WRAM | $00EA | 1 | Entry count for the queue selected by byte offset four. | `82:8135`, `82:813A`, `82:8146` |
| X1 low WRAM | $09E0 | 64 | Up to 32 actor addresses at two-byte stride for selector four. | `82:813C`, `82:8141` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F92B` | `53 FA` | `80` | `80:FA53` | `80:D55A` | ID $1C indexes the word at $80:F8F3 plus $38. |
| `80:FA54` | `89 A1 82` | encoded | `82:A189` | `80:FA53` | Actor wrapper enters the body controller. |
| `82:A1CD` | `D5 A1` | `82` | `82:A1D5` | `82:A18B` | Initialize through the four-word phase table in the program bank. |
| `82:A1CF` | `06 A2` | `82` | `82:A206` | `82:A18B` | Rise through the four-word phase table in the program bank. |
| `82:A1D1` | `54 A2` | `82` | `82:A254` | `82:A18B` | Hold, transform and swim through the four-word phase table in the program bank. |
| `82:A1D3` | `CF A2` | `82` | `82:A2CF` | `82:A18B` | Destroy through the four-word phase table in the program bank. |
| `82:A20C` | `10 A2` | `82` | `82:A210` | `82:A208` | Rise subphase zero establishes the height. |
| `82:A20E` | `32 A2` | `82` | `82:A232` | `82:A208` | Rise subphase two applies motion. |
| `82:A25A` | `60 A2` | `82` | `82:A260` | `82:A256` | Hold while the timer falls from 60 to 40. |
| `82:A25C` | `82 A2` | `82` | `82:A282` | `82:A256` | Swim at offset two. |
| `82:A25E` | `A7 A2` | `82` | `82:A2A7` | `82:A256` | Transformation at offset four. |
| `82:A1D6` | `7D 82 82` | encoded | `82:827D` | `82:A1D5` | Initialize the common actor state. |
| `82:A1F0` | `E0 A2` | `82` | `82:A2E0` | `82:A1EF` | Initial facing and speed. |
| `82:A2AC` | `E0 A2` | `82` | `82:A2E0` | `82:A2AB` | Second facing decision before swimming. |
| `82:A292` | `EC A3 87` | encoded | `87:A3EC` | `82:A291` | Compare against the horizontal limit before motion. |
| `82:A298` | `24 A3` | `82` | `82:A324` | `82:A297` | Force the six-pixel fall for the current step. |
| `82:A29B` | `3E 82 82` | encoded | `82:823E` | `82:A29A` | Apply horizontal motion. |
| `82:A29F` | `5D 82 82` | encoded | `82:825D` | `82:A29E` | Apply vertical motion after X. |
| `82:A193` | `43 9B 84` | encoded | `84:9B43` | `82:A192` | Scan attack slots before resolving player contact. |
| `82:A1B9` | `03 9B 84` | encoded | `84:9B03` | `82:A1B8` | Enter contact processing if the phase and hit response permit. |
| `84:9B65` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B64` | Weapon comparison against body geometry. |
| `84:9B20` | `0E 9C 84` | encoded | `84:9C0E` | `84:9B1F` | Player comparison using the same geometry. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | Route the first accepted attack to the shared damage table. |
| `82:A1BF` | `B4 80 82` | encoded | `82:80B4` | `82:A1BE` | Refresh the visibility byte and submit if possible. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Selector zero appends through $00E8 and $0960. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Selector four appends through $00EA and $09E0. |
| `82:A1C3` | `6E 80 82` | encoded | `82:806E` | `82:A1C2` | Distinct retirement range check. |
| `82:A2D4` | `98 83 82` | encoded | `82:8398` | `82:A2D3` | Direct release after requesting destruction. |
| `82:A2DC` | `7F A3 84` | encoded | `84:A37F` | `82:A2DB` | Request drop selection after release. |
| `82:A1F5` | `24 CB` | `86` | `86:CB24` | `82:A1F4` | Immediate address loaded into the actor's box field, dereferenced using DBR $86 in the collision helper. |
| `82:A27B` | `29 CB` | `86` | `86:CB29` | `82:A27A` | Immediate address of the second box descriptor used after the hold transition. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CB10` | `034B10` | `82:A223` | 3 | 2 | 2 | 6 | Standard displacement in pixels. Marker 15 emits offsets 4, 2 and 0, referencing −112, −48 and −16. Added to integer Y without changing +$07. |
| `86:CB16` | `034B16` | `82:A21C` | 2 | 2 | 2 | 4 | Extended displacement. Markers 13, 14, 16 and 17 use offsets 2 and 0 for −88 and −32. |
| `86:CB1A` | `034B1A` | `82:A31C` | 3 | 2 | 2 | 6 | Standard speed at the initial facing check and again before swimming. Selected values in descending offset order are 14, 6 and 2 pixels per visit in positive-upward 8.8 units. |
| `86:CB20` | `034B20` | `82:A315` | 2 | 2 | 2 | 4 | Extended speeds of 11 and 4 pixels per visit in descending offset order. The second facing call reads them even though the next stores clear vertical speed. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:FBF6

Emitter's body allocation. X starts short on the first attempt. The allocator sets both widths to 16 and returns M8/X16.

```asm
; Source    M   X   Instruction       Interpretation
82:FBF6   8   8   JSL $828321       ; Search fifteen $40-byte records from $0E68 to $11E8 for an empty activity/phase word.
```

### 82:FBFA

Publish the body record and its link to the controller.

```asm
; Source    M   X   Instruction       Interpretation
82:FBFA   8  16   BNE $82:FC28      ; Exhaustion stops this group.
82:FBFC   8  16   DEC $02           ; Subtract two from the emitter's remaining byte offset.
82:FBFE   8  16   DEC $02
82:FC00   8  16   LDA $02
82:FC02   8  16   STA $0033,X       ; Store an even band selector at child +$33.
82:FC05   8  16   REP #$20
82:FC07  16  16   TDC
82:FC08  16  16   STA $000C,X       ; Copy the emitter's D to child +$0C.
82:FC0B  16  16   LDA $05
82:FC0D  16  16   STA $0005,X       ; Copy integer X only.
82:FC10  16  16   LDA $08
82:FC12  16  16   STA $0008,X       ; Copy integer Y only. Both fractional bytes survive.
82:FC15  16  16   SEP #$20
82:FC17   8  16   LDA #$1C
82:FC19   8  16   STA $000A,X       ; Publish actor ID $1C.
82:FC1C   8  16   INC $0000,X       ; Activate the previously empty record.
82:FC1F   8  16   LDA $0B
82:FC21   8  16   STA $000B,X       ; Pass the whole subtype byte.
82:FC24   8  16   LDA $02
82:FC26   8  16   BNE $82:FBF6      ; Try the next lower band while the remaining count is nonzero.
```

### 80:D546

Ordinary type 3 dispatch with D at the actor. The previous visibility byte is reduced before collision work.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the old integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save the old integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Remove bit 7 from +$0E. A previously visible $81 becomes $01.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double actor ID $1C to obtain byte index $38.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The program-bank word at $80:F92B selects $80:FA53.
```

### 80:FA53

Actor wrapper.

```asm
; Source    M   X   Instruction       Interpretation
80:FA53   8   8   JSL $82A189       ; Call the Sea Attacker with M8/X8.
80:FA57   8   8   RTS               ; Return to the actor traversal.
```

### 82:A189

Execute the phase first, then test incoming attacks.

```asm
; Source    M   X   Instruction       Interpretation
82:A189   8   8   LDX $01           ; Index the four-word phase table by offsets 0, 2, 4 or 6.
82:A18B   8   8   JSR ($A1CD,X)     ; Run the selected behavior before testing hits. M8/X8 returns are required by the byte tests and byte-indexed submission.
82:A18E   8   8   LDA $27
82:A190   8   8   BEQ $82:A1BE      ; Skip both attack and player contact when the raw health byte is zero.
82:A192   8   8   JSL $849B43       ; The shared attack scan clears the high health bit and checks +$30 and the previous visibility byte.
82:A196   8   8   BEQ $82:A1B2      ; A zero result restores the saved attribute bits.
82:A198   8   8   LDA $27
82:A19A   8   8   AND #$7F          ; Only low seven bits count toward survival.
82:A19C   8   8   BNE $82:A1A6      ; A reported nonfatal hit takes the attribute-clear path.
82:A19E   8   8   LDA #$06
82:A1A0   8   8   STA $01           ; Schedule destruction as phase six.
82:A1A2   8   8   STZ $02           ; Clear the nested phase immediately.
82:A1A4   8   8   BRA $82:A1BE      ; Skip player contact. Visibility and camera removal still run.
```

### 82:A1A6

Reported hit with health remaining.

```asm
; Source    M   X   Instruction       Interpretation
82:A1A6   8   8   LDA $01
82:A1A8   8   8   STA $03           ; Remember the current phase at +$03 without changing +$01.
82:A1AA   8   8   LDA #$F1
82:A1AC   8   8   AND $11
82:A1AE   8   8   STA $11           ; Clear bits 1 through 3 of +$11 and retain facing.
82:A1B0   8   8   BRA $82:A1B8      ; Continue to player contact on this hit.
```

### 82:A1B2

Restore saved attributes on the no-hit path and finish all body updates.

```asm
; Source    M   X   Instruction       Interpretation
82:A1B2   8   8   LDA $34
82:A1B4   8   8   ORA $11
82:A1B6   8   8   STA $11           ; OR saved bits 1 through 3 into the live attribute byte.
82:A1B8   8   8   JSL $849B03       ; Test contact using the updated geometry before generating new visibility.
82:A1BC   8   8   BEQ $82:A1BE      ; The relative branch displacement is zero. Both outcomes continue at $82:A1BE.
82:A1BE   8   8   JSL $8280B4       ; Refresh visibility and attempt submission, including after initialization.
82:A1C2   8   8   JSL $82806E       ; Separately check the 64-pixel camera margins.
82:A1C6   8   8   BCC $82:A1CC      ; Carry clear preserves the record.
82:A1C8   8   8   JSL $828398       ; Release the current slot directly without following the parent link.
82:A1CC   8   8   RTL
```

### 82:A1D5

Phase zero initializes the body but performs no position step.

```asm
; Source    M   X   Instruction       Interpretation
82:A1D5   8   8   JSL $82827D       ; Shared setup enters phase two and installs resistance row three.
82:A1D9   8   8   LDA $11
82:A1DB   8   8   AND #$0E
82:A1DD   8   8   STA $34           ; Save attribute bits 1 through 3 for subsequent restoration.
82:A1DF   8   8   LDA #$02
82:A1E1   8   8   STA $27           ; Start at two HP.
82:A1E3   8   8   LDA #$02
82:A1E5   8   8   STA $26           ; Contact damage is two.
82:A1E7   8   8   LDA #$04
82:A1E9   8   8   STA $12           ; Initialize queue selector four before facing can change it.
82:A1EB   8   8   LDA #$3C
82:A1ED   8   8   STA $37           ; Write 60 at +$37. The later transformation uses +$3A instead.
82:A1EF   8   8   JSR $A2E0         ; Choose the horizontal direction and upward rate.
82:A1F2   8   8   REP #$20
82:A1F4  16   8   LDA #$CB24
82:A1F7  16   8   STA $20           ; Set the tall contact descriptor in bank $86.
82:A1F9  16   8   LDA $05
82:A1FB  16   8   STA $3C           ; Capture original integer X for the later range test.
82:A1FD  16   8   SEP #$20
82:A1FF   8   8   LDA #$00
82:A201   8   8   JSL $848F07       ; Select program zero without advancing the timer.
82:A205   8   8   RTS
```

### 82:A206

Phase two selects target setup or rising motion.

```asm
; Source    M   X   Instruction       Interpretation
82:A206   8   8   LDX $02           ; Load the byte subphase.
82:A208   8   8   JSR ($A20C,X)     ; Call by byte offset zero or two.
82:A20B   8   8   RTS
```

### 82:A210

Initialize the rise target, alternate family.

```asm
; Source    M   X   Instruction       Interpretation
82:A210   8   8   LDA #$04
82:A212   8   8   STA $12           ; Restore queue selector four even if the initial facing word cleared it.
82:A214   8   8   LDX $33           ; Use the emitted band as a byte offset.
82:A216   8   8   LDA $0B
82:A218   8   8   BEQ $82:A221      ; Subtype zero selects the three normal displacement words.
82:A21A   8   8   REP #$20
82:A21C  16   8   LDA $CB16,X       ; Read signed pixel displacements -32 or -88 for the two alternate bands.
82:A21F  16   8   BRA $82:A226      ; Join the ordinary target addition.
```

### 82:A221

Ordinary family and common target addition.

```asm
; Source    M   X   Instruction       Interpretation
82:A221   8   8   REP #$20
82:A223  16   8   LDA $CB10,X       ; Band offsets 0, 2 and 4 give -16, -48 or -112 pixels.
82:A226  16   8   CLC
82:A227  16   8   ADC $08           ; Add to the current integer Y modulo 65536.
82:A229  16   8   STA $38           ; Store target Y independently of the retained subpixel.
82:A22B  16   8   SEP #$20
82:A22D   8   8   LDA #$02
82:A22F   8   8   STA $02           ; Enter movement on the next dispatch.
82:A231   8   8   RTS
```

### 82:A232

Move upward and change phase only at exact integer height.

```asm
; Source    M   X   Instruction       Interpretation
82:A232   8   8   JSL $82825D       ; Subtract the signed 8.8 upward rate from the 16.8 position.
82:A236   8   8   REP #$20
82:A238  16   8   LDA $08
82:A23A  16   8   CMP $38
82:A23C  16   8   BNE $82:A24D      ; An unequal integer Y skips the phase change.
82:A23E  16   8   LDA #$0004
82:A241  16   8   STA $01           ; A word store sets phase four and clears +$02.
82:A243  16   8   LDA #$0000
82:A246  16   8   STA $02           ; A second word store clears both +$02 and +$03.
82:A248  16   8   LDA #$003C
82:A24B  16   8   STA $3A           ; Write 60 to +$3A and zero to +$3B.
82:A24D  16   8   SEP #$20
82:A24F   8   8   JSL $848EEA       ; Advance the current program even on the eighth and last rise move.
82:A253   8   8   RTS
```

### 82:A254

Phase four uses three handlers, visited in subphase order 0, 4, 2.

```asm
; Source    M   X   Instruction       Interpretation
82:A254   8   8   LDX $02
82:A256   8   8   JSR ($A25A,X)     ; The table is indexed by the even subphase byte, independent of visit order.
82:A259   8   8   RTS
```

### 82:A260

Hold for 20 decrements. The transition changes contact geometry immediately.

```asm
; Source    M   X   Instruction       Interpretation
82:A260   8   8   DEC $3A           ; Only the low byte of the 60-count word is decremented.
82:A262   8   8   LDA $3A
82:A264   8   8   CMP #$28
82:A266   8   8   BNE $82:A281      ; Return without a motion or program advance until 40 remains.
82:A268   8   8   LDA #$01
82:A26A   8   8   JSL $848F07       ; Start program one.
82:A26E   8   8   LDA #$04
82:A270   8   8   STA $02           ; Enter the transformation handler at subphase four.
82:A272   8   8   LDA $11
82:A274   8   8   ORA #$30
82:A276   8   8   STA $11           ; Set attribute bits 4 and 5.
82:A278   8   8   REP #$20
82:A27A  16   8   LDA #$CB29
82:A27D  16   8   STA $20           ; Replace the tall descriptor with the centered radius-eight descriptor.
82:A27F  16   8   SEP #$20
82:A281   8   8   RTS
```

### 82:A282

Swim subphase. Check range before adding horizontal motion.

```asm
; Source    M   X   Instruction       Interpretation
82:A282   8   8   REP #$20
82:A284  16   8   LDA #$0080
82:A287  16   8   STA $0000         ; Pass 128 pixels in absolute scratch.
82:A28A  16   8   LDA $3C
82:A28C  16   8   STA $0002         ; Pass the saved integer home X.
82:A28F  16   8   SEP #$20
82:A291   8   8   JSL $87A3EC       ; Test absolute horizontal distance, with an optional subtype-bit-7 vertical path.
82:A295   8   8   BEQ $82:A29A      ; Zero continues the swim.
82:A297   8   8   JSR $A324         ; Out of range forces a fall without changing subphase.
82:A29A   8   8   JSL $82823E       ; Apply horizontal velocity first.
82:A29E   8   8   JSL $82825D       ; Then subtract upward velocity from Y.
82:A2A2   8   8   JSL $848EEA       ; Advance the selected program after movement.
82:A2A6   8   8   RTS
```

### 82:A2A7

Transformation countdown reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
82:A2A7   8   8   DEC $3A           ; Decrement the same countdown byte from 40.
82:A2A9   8   8   BNE $82:A2BE      ; While nonzero inspect the current flags.
82:A2AB   8   8   JSR $A2E0         ; Re-evaluate the player's side, including the adjacent queue byte.
82:A2AE   8   8   STZ $1C           ; Clear the low byte of the selected rise speed.
82:A2B0   8   8   STZ $1D           ; Also clear the high byte, leaving a purely horizontal swim.
82:A2B2   8   8   LDA #$02
82:A2B4   8   8   STA $02           ; Set swimming subphase two.
82:A2B6   8   8   LDA #$03
82:A2B8   8   8   JSL $848F07       ; Select program three.
82:A2BC   8   8   BRA $82:A2CE      ; Return immediately. The first horizontal step comes next time.
```

### 82:A2BE

Transformation while time remains.

```asm
; Source    M   X   Instruction       Interpretation
82:A2BE   8   8   LDA $0F
82:A2C0   8   8   CMP #$80          ; Compare the complete flags byte to $80.
82:A2C2   8   8   BNE $82:A2CA      ; Any other value skips reselection.
82:A2C4   8   8   LDA #$02
82:A2C6   8   8   JSL $848F07       ; Exact $80 selects program two.
82:A2CA   8   8   JSL $848EEA       ; Advance once whether or not a program was selected.
82:A2CE   8   8   RTS
```

### 82:A2CF

Phase six handles destruction after the pending fatal update.

```asm
; Source    M   X   Instruction       Interpretation
82:A2CF   8   8   JSL $84A4AB       ; Request the shared destruction effect before releasing the body.
82:A2D3   8   8   JSL $828398       ; Free the actor without rearming its emitter.
82:A2D7   8   8   SEP #$10          ; Restore eight-bit indices before item selection.
82:A2D9   8   8   LDA #$01
82:A2DB   8   8   JSL $84A37F       ; Invoke drop selection with argument one.
82:A2DF   8   8   RTS               ; The local return resumes the common tail at $82:A18E. No immediate RTL bypasses that tail.
```

### 82:A2E0

Choose facing from an unsigned integer X comparison.

```asm
; Source    M   X   Instruction       Interpretation
82:A2E0   8   8   REP #$20
82:A2E2  16   8   LDA $0BAD
82:A2E5  16   8   SEC
82:A2E6  16   8   SBC $05           ; Subtract the actor X from player X.
82:A2E8  16   8   BCS $82:A2EF      ; Equality or player to the right means no borrow.
82:A2EA  16   8   LDA #$0000        ; A left-side player loads zero to force the later BEQ.
82:A2ED  16   8   BRA $82:A2F6      ; Carry the zero flag to the shared direction test.
```

### 82:A2EF

Right-facing path retains the adjacent queue selector.

```asm
; Source    M   X   Instruction       Interpretation
82:A2EF  16   8   LDA $11           ; Load both +$11 and +$12 as a single word.
82:A2F1  16   8   ORA #$0040        ; Set the facing bit. The result cannot be zero.
82:A2F4  16   8   STA $11           ; Write the word back. The high byte is preserved and STA leaves Z unchanged.
82:A2F6  16   8   BEQ $82:A2FF      ; Only the left-side path arrives with Z set.
82:A2F8  16   8   LDA #$0400
82:A2FB  16   8   STA $1A           ; Store +4 pixels per update in signed 8.8.
82:A2FD  16   8   BRA $82:A30B      ; Use the common upward speed selection.
```

### 82:A2FF

Left-facing path changes two bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:A2FF  16   8   LDA $11
82:A301  16   8   AND #$00BF        ; Mask the word with $00BF. This clears facing bit 6 and the entire high byte.
82:A304  16   8   STA $11           ; Write +$11 and also clear queue selector +$12.
82:A306  16   8   LDA #$FC00
82:A309  16   8   STA $1A           ; Store -4 pixels per update.
```

### 82:A30B

Choose upward rate from subtype and band.

```asm
; Source    M   X   Instruction       Interpretation
82:A30B  16   8   LDX $33           ; Read the byte offset in X8.
82:A30D  16   8   SEP #$20
82:A30F   8   8   LDA $0B
82:A311   8   8   BEQ $82:A31A      ; Zero uses the ordinary family.
82:A313   8   8   REP #$20
82:A315  16   8   LDA $CB20,X       ; Alternate word rates $0400 and $0B00 mean 4 or 11 pixels up per move.
82:A318  16   8   BRA $82:A31F      ; Both tables join the same velocity store.
```

### 82:A31A

Ordinary upward rates and common store.

```asm
; Source    M   X   Instruction       Interpretation
82:A31A   8   8   REP #$20
82:A31C  16   8   LDA $CB1A,X       ; Read $0200, $0600 or $0E00 for 2, 6 or 14 pixels per move.
82:A31F  16   8   STA $1C           ; Set the signed upward rate. Each of the five paired distances equals eight moves.
82:A321  16   8   SEP #$20
82:A323   8   8   RTS
```

### 82:A324

Repeated out-of-range setup.

```asm
; Source    M   X   Instruction       Interpretation
82:A324   8   8   REP #$20
82:A326  16   8   LDA #$0000
82:A329  16   8   STA $1A           ; Stop horizontal motion at the current X.
82:A32B  16   8   LDA #$FA00
82:A32E  16   8   STA $1C           ; Set upward rate to $FA00, giving a six-pixel fall.
82:A330  16   8   LDA #$0002
82:A333  16   8   JSL $848F07       ; Select program two with M16. The helper saves and restores status.
82:A337  16   8   SEP #$20          ; Restore M8. With unchanged X the next range test normally selects this path again.
82:A339   8   8   RTS
```

### 87:A3EC

Distance test for current X on or to the right of home.

```asm
; Source    M   X   Instruction       Interpretation
87:A3EC   8   8   REP #$20
87:A3EE  16   8   LDA $05
87:A3F0  16   8   SEC
87:A3F1  16   8   SBC $0002         ; Subtract absolute scratch home X.
87:A3F4  16   8   BCC $87:A3FE      ; Borrow takes the negative-difference branch.
87:A3F6  16   8   CMP $0000
87:A3F9  16   8   BCS $87:A433      ; A distance at least the supplied 128 already triggers the fall.
87:A3FB  16   8   JMP $A409         ; Otherwise continue to subtype handling.
```

### 87:A3FE

Negative horizontal difference and optional vertical comparison.

```asm
; Source    M   X   Instruction       Interpretation
87:A3FE  16   8   REP #$20
87:A400  16   8   EOR #$FFFF
87:A403  16   8   INC A             ; Complement plus one computes home minus current X.
87:A404  16   8   CMP $0000
87:A407  16   8   BCS $87:A433      ; Equality with the limit is already outside.
87:A409  16   8   SEP #$20
87:A40B   8   8   LDA $0B
87:A40D   8   8   AND #$80
87:A40F   8   8   BEQ $87:A42E      ; A clear subtype bit 7 skips Y. Both documented emitter variants take this path.
87:A411   8   8   REP #$20
87:A413  16   8   LDA $08
87:A415  16   8   SEC
87:A416  16   8   SBC $0008         ; Noncanonical bit 7 uses absolute scratch $0008 as a vertical origin.
87:A419  16   8   BCC $87:A423      ; A borrow selects the opposite vertical difference.
87:A41B  16   8   CMP $0004
87:A41E  16   8   BCS $87:A433      ; Compare against scratch $0004. The body did not initialize these Y inputs.
```

### 87:A420

Within the optional positive vertical limit.

```asm
; Source    M   X   Instruction       Interpretation
87:A420  16   8   JMP $A42E         ; Return the in-range result.
```

### 87:A423

Optional negative vertical difference.

```asm
; Source    M   X   Instruction       Interpretation
87:A423  16   8   REP #$20
87:A425  16   8   EOR #$FFFF
87:A428  16   8   INC A             ; Complete the two's complement magnitude.
87:A429  16   8   CMP $0004
87:A42C  16   8   BCS $87:A433      ; Reject a magnitude at least the supplied vertical limit.
```

### 87:A42E

Within range. The subtype-zero branch arrives at M8 and the vertical branch can arrive at M16.

```asm
; Source    M   X   Instruction       Interpretation
87:A42E   8   8   SEP #$20
87:A430   8   8   LDA #$00          ; Return zero and set Z.
87:A432   8   8   RTL
```

### 87:A433

Out of range.

```asm
; Source    M   X   Instruction       Interpretation
87:A433  16   8   SEP #$20
87:A435   8   8   LDA #$01          ; Return one and clear Z to request falling.
87:A437   8   8   RTL
```

### 82:80B4

Visibility test after collision processing. Relative intervals are half-open and the biased arithmetic is modulo 65536.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Compute body X minus camera left.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020        ; Add 32 pixels of horizontal margin.
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; A biased value at least 320 is outside.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50         ; Compute body Y minus camera top.
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010        ; Add a 16-pixel vertical margin.
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; A biased value below 256 enters the submission path.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear visibility but leave retirement to the subsequent check.
82:80D8   8   8   RTL
```

### 82:80D9

Enter a queue selected by the byte that the facing routine may have changed.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81 before the capacity check.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Use the raw byte as a table offset.
82:80E3   8   8   BPL $82:80E7      ; Nonnegative selectors go directly to the table.
82:80E5   8   8   LDX #$0A          ; Negative values use byte offset $0A.
82:80E7   8   8   JMP ($80EA,X)     ; Sea Attacker uses offsets $00 and $04 into program-bank words.
```

### 82:810B

Queue using $00E8 and a maximum of 32 actor pointers.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8         ; Read the current count from $00E8.
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; Return on a full queue. The earlier $81 visibility write remains in place.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Store D at $0960 plus twice the count. No activity byte is rechecked.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Increment only after saving the pointer.
82:811F   8   8   RTL
```

### 82:8135

Queue using $00EA and a maximum of 32 actor pointers.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA         ; Read the current count from $00EA.
82:8138   8   8   CMP #$20
82:813A   8   8   BCS $82:8149      ; Return on a full queue. The earlier $81 visibility write remains in place.
82:813C   8   8   ASL A
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Store D at $09E0 plus twice the count. No activity byte is rechecked.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Increment only after saving the pointer.
82:8149   8   8   RTL
```

### 82:8398

Direct release used for destruction and retirement.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the activity and phase word.
82:839C  16   8   STZ $02           ; Clear subphase and the saved phase byte.
82:839E  16   8   STZ $0E           ; Clear visibility and flags together. Health, position and owner pointer remain in the released record.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 84:9B43

Incoming attack gate, reached after phase execution and before current visibility submission.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10          ; Enable 16-bit slot indexing.
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Clear the previous high health bit in place.
84:9B4B   8  16   BEQ $84:9B79      ; Zero remaining HP bypasses weapon work.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; A nonzero local +$30 also bypasses it.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Use the retained visibility byte. A zero byte prevents the scan.
84:9B55   8  16   LDX #$1228        ; Begin at the first of eight $40-byte attack records.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Skip inactive candidates.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Skip a candidate with +$30 set.
84:9B64   8  16   JSL $849C0E       ; Compare the two current collision descriptors.
84:9B68   8  16   BCC $84:9B6D      ; Carry clear means there is no overlap.
84:9B6A   8  16   JMP $9E10         ; On the first accepted overlap, enter the shared damage path.
```

### 84:9B6D

Continue the weapon scan or return zero.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Add $40 to the candidate address.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Continue until the exclusive $1428 end.
84:9B79  16  16   SEP #$30          ; Return both widths to eight bits.
84:9B7B   8   8   LDA #$00          ; No reported hit causes attribute restoration in the body.
84:9B7D   8   8   RTL
```

### 84:9B03

Player contact begins after the attack response, except on the fatal path.

```asm
; Source    M   X   Instruction       Interpretation
84:9B03   8   8   REP #$10
84:9B05   8  16   LDA $27
84:9B07   8  16   BEQ $84:9B79      ; Zero health bypasses contact.
84:9B09   8  16   LDA $0E
84:9B0B   8  16   BEQ $84:9B3E      ; Require the previous visibility byte.
84:9B0D   8  16   LDA $1F0C
84:9B10   8  16   BNE $84:9B3E      ; Skip if the global gate is set.
84:9B12   8  16   LDA $0C32
84:9B15   8  16   BNE $84:9B28      ; A nonzero $0C32 selects a different comparison target.
84:9B17   8  16   LDA $0C30
84:9B1A   8  16   BNE $84:9B28      ; The same alternative applies for nonzero $0C30.
84:9B1C   8  16   LDX #$0BA8        ; Use player record $0BA8 on the ordinary path.
84:9B1F   8  16   JSL $849C0E       ; Compare the active descriptor, including a newly transformed sphere.
84:9B23   8  16   BCC $84:9B3E      ; Carry clear returns no contact.
84:9B25   8  16   JMP $9D07         ; The remaining player damage logic is outside the body controller.
```

### 84:9B28

Alternative contact target.

```asm
; Source    M   X   Instruction       Interpretation
84:9B28   8  16   LDA $0E18
84:9B2B   8  16   BEQ $84:9B3E      ; Require an occupied record at $0E18.
84:9B2D   8  16   LDA $0E48
84:9B30   8  16   BNE $84:9B3E      ; Skip when its +$30 byte is nonzero.
84:9B32   8  16   LDX #$0E18
84:9B35   8  16   JSL $849C0E       ; Run the same descriptor test against that target.
84:9B39   8  16   BCC $84:9B3E      ; Carry clear returns no contact.
84:9B3B   8  16   JMP $9D7E         ; Continue to the alternative contact handler.
```

### 84:9B3E

Contact miss.

```asm
; Source    M   X   Instruction       Interpretation
84:9B3E   8  16   SEP #$10
84:9B40   8   8   LDA #$00          ; Return zero with both widths eight.
84:9B42   8   8   RTL
```

### 84:9C0E

Common box test as called from the Sea Attacker attack and contact gates.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Read the body descriptor word at +$20.
84:9C11   8  16   BNE $84:9C16      ; Only a nonzero pointer continues.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; Missing body geometry returns carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Validate counterpart geometry.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X
84:9C19   8  16   BNE $84:9C1E      ; Require a second nonzero descriptor.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; A missing counterpart also returns carry clear.
84:9C1D   8  16   RTL
```

### 84:9C1E

Stage the integer centers and sum the two sets of half extents.

```asm
; Source    M   X   Instruction       Interpretation
84:9C1E   8  16   REP #$20
84:9C20  16  16   PHX
84:9C21  16  16   LDA $0005,X
84:9C24  16  16   STA $0004         ; Save counterpart integer X.
84:9C27  16  16   LDA $0008,X
84:9C2A  16  16   STA $0006         ; Save counterpart integer Y.
84:9C2D  16  16   LDA $05
84:9C2F  16  16   STA $000C         ; Save body integer X.
84:9C32  16  16   LDA $08
84:9C34  16  16   STA $000E         ; Save body integer Y.
84:9C37  16  16   SEP #$20
84:9C39   8  16   LDA $0011,X
84:9C3C   8  16   STA $0008         ; Keep the counterpart's flags at scratch $08.
84:9C3F   8  16   LDA $11
84:9C41   8  16   STA $0009         ; Keep body flags at scratch $09.
84:9C44   8  16   LDY $0020,X       ; Y points to counterpart geometry.
84:9C47   8  16   LDX $20           ; X points to Sea Attacker geometry in DBR $86.
84:9C49   8  16   PHD
84:9C4A   8  16   PEA $0000
84:9C4D   8  16   PLD               ; Use the zero direct page for work coordinates.
84:9C4E   8  16   LDA $0002,X
84:9C51   8  16   CLC
84:9C52   8  16   ADC $0002,Y
84:9C55   8  16   STA $00           ; Sum the two horizontal radii in bytes.
84:9C57   8  16   STZ $01           ; Zero-extend the sum.
84:9C59   8  16   LDA $0003,X
84:9C5C   8  16   CLC
84:9C5D   8  16   ADC $0003,Y
84:9C60   8  16   STA $02           ; Sum the two vertical radii.
84:9C62   8  16   STZ $03           ; Zero-extend the second sum.
```

### 84:9C64

Resolve horizontal center differences with facing-dependent offsets and an inclusive radius test.

```asm
; Source    M   X   Instruction       Interpretation
84:9C64   8  16   REP #$21          ; Set A16 and clear carry before forming centers.
84:9C66  16  16   LDA $0000,Y
84:9C69  16  16   AND #$00FF
84:9C6C  16  16   BIT #$0080
84:9C6F  16  16   BEQ $84:9C74      ; Sign-extend counterpart center X from a byte.
84:9C71  16  16   ORA #$FF00
84:9C74  16  16   BIT $07           ; The high byte of the BIT operand is $08. Its bit 6 supplies V.
84:9C76  16  16   BVC $84:9C7C      ; Negate the counterpart offset only when facing bit 6 is set.
84:9C78  16  16   EOR #$FFFF
84:9C7B  16  16   INC A
84:9C7C  16  16   STA $0A           ; Save the adjusted counterpart offset.
84:9C7E  16  16   STZ $10           ; Initialize the sign marker.
84:9C80  16  16   LDA $0000,X
84:9C83  16  16   AND #$00FF
84:9C86  16  16   BIT #$0080
84:9C89  16  16   BEQ $84:9C8E      ; Sign-extend the body offset. The initial form has +2 and the sphere has zero.
84:9C8B  16  16   ORA #$FF00
84:9C8E  16  16   BIT $08           ; Now the high byte is $09, containing body flags.
84:9C90  16  16   BVC $84:9C96      ; Facing right negates the tall form's +2 to -2.
84:9C92  16  16   EOR #$FFFF
84:9C95  16  16   INC A
84:9C96  16  16   ADC $0C           ; Add integer body X to the adjusted offset.
84:9C98  16  16   SEC
84:9C99  16  16   SBC $04
84:9C9B  16  16   SEC
84:9C9C  16  16   SBC $0A           ; Finish subtraction of the opposing center.
84:9C9E  16  16   BPL $84:9CA6      ; For a negative difference record the sign and take its magnitude.
84:9CA0  16  16   DEC $10
84:9CA2  16  16   EOR #$FFFF
84:9CA5  16  16   INC A
84:9CA6  16  16   STA $04           ; Save the horizontal magnitude.
84:9CA8  16  16   LDA $00
84:9CAA  16  16   SEC
84:9CAB  16  16   SBC $04           ; Subtract from the radius sum. Carry remains set at exact equality.
84:9CAD  16  16   INC A
84:9CAE  16  16   STA $04           ; Save magnitude of separation correction including the extra unit.
84:9CB0  16  16   BIT $0F
84:9CB2  16  16   BMI $84:9CB8      ; Select correction direction from the sign marker. The correction operations preserve carry.
84:9CB4  16  16   EOR #$FFFF
84:9CB7  16  16   INC A
84:9CB8  16  16   STA $00           ; Store signed correction for this axis.
84:9CBA  16  16   BCC $84:9D01      ; Reject X only when its distance exceeds the radius sum.
```

### 84:9CBC

Resolve vertical centers without horizontal mirroring and preserve the comparison carry across the return.

```asm
; Source    M   X   Instruction       Interpretation
84:9CBC  16  16   LDA $0001,Y
84:9CBF  16  16   AND #$00FF
84:9CC2  16  16   BIT #$0080
84:9CC5  16  16   BEQ $84:9CCA      ; Extend the counterpart's signed Y offset.
84:9CC7  16  16   ORA #$FF00
84:9CCA  16  16   STA $0A           ; Save that vertical offset.
84:9CCC  16  16   STZ $10           ; Reset the sign marker.
84:9CCE  16  16   LDA $0001,X
84:9CD1  16  16   AND #$00FF
84:9CD4  16  16   BIT #$0080
84:9CD7  16  16   BEQ $84:9CDC      ; The tall body descriptor contains -4 while the sphere contains zero.
84:9CD9  16  16   ORA #$FF00
84:9CDC  16  16   CLC
84:9CDD  16  16   ADC $0E           ; Add body integer Y.
84:9CDF  16  16   SEC
84:9CE0  16  16   SBC $06
84:9CE2  16  16   SEC
84:9CE3  16  16   SBC $0A           ; Finish subtracting the other center.
84:9CE5  16  16   BPL $84:9CED      ; Keep nonnegative differences and take the magnitude otherwise.
84:9CE7  16  16   DEC $10
84:9CE9  16  16   EOR #$FFFF
84:9CEC  16  16   INC A
84:9CED  16  16   STA $06           ; Save vertical magnitude.
84:9CEF  16  16   LDA $02
84:9CF1  16  16   SEC
84:9CF2  16  16   SBC $06           ; The final subtraction admits vertical equality. Later instructions leave this carry intact.
84:9CF4  16  16   INC A
84:9CF5  16  16   STA $06           ; Keep the extra unit of separation correction.
84:9CF7  16  16   BIT $0F
84:9CF9  16  16   BMI $84:9CFF      ; Use the sign marker for correction direction.
84:9CFB  16  16   EOR #$FFFF
84:9CFE  16  16   INC A
84:9CFF  16  16   STA $02           ; Save the signed Y correction.
84:9D01  16  16   SEP #$20
84:9D03   8  16   PLD               ; Restore D to the body.
84:9D04   8  16   PLX
84:9D05   8  16   PLY
84:9D06   8  16   RTL               ; Return carry set only when both axes met their inclusive tests, for ordinary in-range coordinates.
```

### 82:827D

Common initialization as used for ID $1C.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set phase two.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Set standard damage row three.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A
82:8288   8   8   ASL A             ; Double ID minus one to form offset $36.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X
82:828D   8   8   STA $16           ; Save the first setup byte.
82:828F   8   8   LDA $A5E5,X
82:8292   8   8   TAX               ; Index the prepared bank-$7F tables by the second byte.
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Save the first prepared attribute.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Initialize the flags that will later be masked and mirrored.
82:829F   8   8   STZ $30           ; Clear the local gate used by the attack scan.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Clear horizontal speed.
82:82A5  16   8   STZ $1C           ; Clear upward speed.
82:82A7  16   8   STZ $1E           ; Clear the word at +$1E.
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 84:9E10

Resolve a weapon column for the row installed at initialization. The two hitbox changes leave +$28 alone.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Save the selected attack address.
84:9E15  16  16   LDA $000A,X
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Use the zero-extended attack ID as a byte column.
84:9E1E  16  16   LDA $28
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Double the enemy row index. Row three yields six.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; At $86:EF3D read relative offset $00A0 from the directory based at $86:EF37.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the weapon column.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005         ; Clear scratch result byte five.
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Save the selected weapon ID.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004         ; Initialize the hit result flag.
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA
84:9E40   8  16   LDA $EF37,Y       ; For row three the effective byte is $86:EFD7 plus the weapon ID. The 30 reviewed entries have no high-bit handler.
```

## Sources

- `docs/enemies/native/review/X1-SeaAttacker.md`
- `docs/enemies/native/sea-attacker-source.json`
- `XSharpShared/Engine/Enemies/X1/X1SeaAttackerControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SeaAttacker.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SeaAttackerSpawner.cs`
- `XSharp.Tests/X1SeaAttackerControlTests.cs`
- `XSharp.Tests/X1SeaAttackerReviewTests.cs`
- `XSharp.Tests/SeaAttackerNativeTests.cs`
- `XSharp.Tests/SeaAttackerSourceTests.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharpShared/Math/Fixed/Geometry/Box.cs`
- `tools/parity/test_x1_sea_attackers.py`
- `tools/parity/native_sea_attacker_contact.py`

## Open questions

- The five stationary tests in test_x1_sea_attackers use the stage 01 foreground and the right-edge scanner. In the isolated actor, effect and event sweeps, visits 41 and 110 read the rate words and 42 reads the displacements. Eight moves reach the target on 50. The descriptor changes on 70, the second facing check occurs at 110, and travel reaches 128 pixels on 142. Visit 143 stops X and falls six pixels. Original phase and target stores execute, with no seed at +$20.
- The emitter's address survives at +$0C. The body's direct release clears activity, nested states and +$0E without following that link. Even after the phase-six release, RTS returns to the common body tail, which can submit the direct page again if in range. Consumption of a queued released record, retained slot state and parent lifetime still require a live trace.
- In test_marker14_player_contact_after_both_native_stores the setup supplies checkpoint-area bounds (16,6912,287,543), camera (1632,537), player (1760,656), stock equipment, object set 1 metadata and seed $1234. Movement uses the bounded actions in test_x1_bomb_slot_order. The player receives Right then neutral. The scheduler updates terrain, player position, camera and actors. Earlier crossings, full equipment history, unusual bit-7 subtypes, actual emulator timing, other revisions and the sequels remain outside this test.
- Marker 14 reserves $0E68 and $0EA8 at visit 54. At 55, $82:A1F7 (file $0121F7) writes +$20=$CB24. Visibility initially prevents contact. Both slots enter $84:9B1F on 56. At 84, $82:A27D (file $01227D) writes $CB29 and the very same update reads the replacement. The second body keeps Y=632 while swimming toward the stationary player. Holding Right for 33,34,35 visits puts its first contact at 147,146,146 respectively, measured at entry to $84:9D07 before any damage.
- The measured .NET 9 controller in native_sea_attacker_contact.py agrees on movement and shape for all 277 actor samples. With Right for 34 visits the player's X is 1805+32/256 at Y=648. The native comparison accepts body (1819,632) at the horizontal radius sum 14. Entity.CheckTouching and IntersectsHitboxes on the initialized SeaAttacker reject the equality. Adjacent 33- and 35-visit controls reach integer distances 12 and 13 and agree. This measures the predicate before damage. It does not time the managed scene, broad phase, invulnerability or HP response.
- At artificial axis and corner probes on both sides of both descriptors, one pixel inside and outside agree. All 32 integer equalities are admitted by the ROM and excluded by the managed predicate. The original facing adjustment gives X centers +2 on the left and −2 on the right in tall form. The reported trials do not imply an orientation error.
- Left-facing marker 14 queues both bodies at $0960 with effect $1928 on 55, switches the two bodies to $09E0 on 56 and returns them to the first list at 124. With an artificial count 31, the last pointer store succeeds and increments to 32. Count 32 leaves a sentinel at $0A1E untouched but still sets +$0E=$81. Final visual priority and rendering are not measured.
