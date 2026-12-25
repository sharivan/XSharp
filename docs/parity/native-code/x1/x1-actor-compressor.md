# X1 — Compressor pressure, plate carry and impact support

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Enemy $39 uses five even states. Its two interactions with $2A have different selection rules. Waiting accepts any active $2A within 40 integer X pixels with mask $02 clear at +$0F, independently of Y. On terrain impact a different helper returns the first eligible overlapping enemy in slot order. Only if that first ID is $2A does the Compressor subtract six pixels from its own integer Y. Neither scan establishes a persistent child link. The final plate contact can also carry the player by integer motion before terrain correction. Stage 04 has four type 3 placements at X 4576, 4818, 4978 and 5232, all Y 263 and subtype zero. The packaged entities are original_object records with ID 57. There are no direct type 3 placements of $2A in that stream. Nearby type 2 selector $1C instances can allocate it dynamically. These facts establish code and placement, not a witnessed overlap.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$01 | 1 | Even state byte. Zero initializes, two waits, four shakes, six descends and eight holds then rises. | `83:E1BC`, `82:827F`, `83:E28E`, `83:E2C3`, `83:E2EF`, `83:E36F`, `83:E3CE` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$05 | 2 | Integer X. Tremor writes only the low byte. Descent and ascent restore both bytes. | `83:E23A`, `83:E2E8`, `83:E39F`, `83:E3D8` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$08 | 2 | Integer logical Y. Display and lifetime add 48. Initialization subtracts 17 and impact support can subtract six more. | `83:E1E3`, `83:E200`, `83:E238`, `83:E38D` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$0C | 2 | Optional reservation offset in WRAM bank $7E. Zero bypasses release. | `82:838B`, `82:8394` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$0E | 1 | Activity field. A zero byte prevents the impact search. | `84:9B8C`, `80:D554` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$1C | 2 | Signed upward velocity in units of 1/256 pixel. Starts at -512 and becomes +384 on return. | `83:E22E`, `83:E394`, `83:E3C8` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$1E | 1 | Descent acceleration magnitude of 80 velocity units per enabled move. | `83:E242`, `83:E349` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$20 | 2 | Current descriptor address relative to DB. The two shapes are installed separately for player and weapon checks. | `83:E1C6`, `83:E1D3`, `83:E3E6`, `83:E3F7`, `84:9C0F` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$22 | 4 | Previous integer X and Y words recorded by ordinary dispatch and read by the plate carry service. | `80:D54A`, `80:D54E`, `82:C714`, `82:C720` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$27 | 1 | Health byte. The impact query writes back the low seven bits before testing. | `83:E215`, `84:9B84` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$2C | 1 | Each shape starts with $80. Top contact sets bit zero. Only the plate result remains for carry. | `83:E3EC`, `83:E3FD`, `82:D82E`, `83:E34D` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$2E | 1 | Nonzero result below the body selects impact. | `83:E35B`, `83:E35F` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$33 | 2 | Adjusted home Y. Rising uses the sign of integer Y minus home. | `83:E236`, `83:E3C1` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$35 | 1 | Movement count. One for first descent, 44 on impact, one per return step and 32 after crossing home. | `83:E223`, `83:E341`, `83:E373`, `83:E3AB`, `83:E3B1`, `83:E3D2` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$36 | 2 | Saved integer home X. Shake does not rewrite it. | `83:E23C`, `83:E39D`, `83:E3D6` |
| Compressor D=$0E68 + $40 * i, 0 <= i < 15 | +$38 | 1 | Tremor clock. Odd and even values after decrement select different displacements. | `83:E227`, `83:E2CB`, `83:E2CF`, `83:E2F3` |
| Candidate enemy in the 15-slot bank | +$0A | 1 | Pressure tests the ID before geometry. The post-impact search reads it only after a first successful overlap. | `83:E265`, `84:9BB0`, `83:FF1E` |
| Candidate enemy in the 15-slot bank | +$0F | 1 | Mask $02 rejects pressure candidates. The impact helper omits this test. | `83:E26B`, `83:E26D` |
| Each record in the impact pair | +$30 | 1 | Must be zero for both self and candidate in the impact scan. | `84:9B88`, `84:9BA5` |
| Low WRAM scratch | $0002 | 2 | Signed player contact displacement used by the descent sign check. During wait the same word holds the saved direct page. | `83:E258`, `83:E2A0`, `83:E306`, `82:D826` |
| Low WRAM scratch | $0006 | 2 | Inclusive vertical overlap on valid geometry. The descent postpass clamps this to three for underside reversal. | `82:D7F3`, `82:D833`, `83:E2FE`, `83:E319`, `83:E322` |
| Low WRAM | $0BB0 | 2 | Player integer Y can change through shallow contact, reversal and then carry. | `82:D86C`, `83:E325`, `82:C726` |
| DB=$86, $D156 plate or $D160 column | +$00 | 10 | Two five-byte groups. Each begins with signed offsets and unsigned half extents. Plate is 0,48,30,16 and column is 0,-20,13,54. The fifth bytes are zero. | `83:E3E3`, `83:E3F4`, `83:E1C3`, `83:E1D0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F965` | `E4 FA` | `80` | `80:FAE4` | `80:D55A` | Enemy directory at $80:F8F3, byte offset $72 for ID $39. |
| `80:FAE5` | `BC E1 83` | encoded | `83:E1BC` | `80:FAE4` | Enemy veneer for the Compressor body. |
| `83:E205` | `0F E2` | `83` | `83:E20F` | `83:E1BE` | Bank $83 state table, byte offset 0 for initialize. The five words end immediately before initialization. |
| `83:E207` | `4B E2` | `83` | `83:E24B` | `83:E1BE` | Bank $83 state table, byte offset 2 for wait. The five words end immediately before initialization. |
| `83:E209` | `CB E2` | `83` | `83:E2CB` | `83:E1BE` | Bank $83 state table, byte offset 4 for tremor. The five words end immediately before initialization. |
| `83:E20B` | `F9 E2` | `83` | `83:E2F9` | `83:E1BE` | Bank $83 state table, byte offset 6 for descent. The five words end immediately before initialization. |
| `83:E20D` | `A8 E3` | `83` | `83:E3A8` | `83:E1BE` | Bank $83 state table, byte offset 8 for hold and return. The five words end immediately before initialization. |
| `83:E3E4` | `60 D1` | `86` | `86:D160` | `83:E3E3` | Column descriptor immediate stored into +$20. Assumes DB=$86. |
| `83:E3F5` | `56 D1` | `86` | `86:D156` | `83:E3F4` | Plate descriptor immediate stored into +$20. Assumes DB=$86. |
| `83:E210` | `7D 82 82` | encoded | `82:827D` | `83:E20F` | Set shared defaults including initial active state. |
| `83:E1CB` | `43 9B 84` | encoded | `84:9B43` | `83:E1CA` | Column weapon check. |
| `83:E1D8` | `43 9B 84` | encoded | `84:9B43` | `83:E1D7` | Plate weapon check. |
| `83:E1EC` | `6E 80 82` | encoded | `82:806E` | `83:E1EB` | Camera-relative lifetime gate. |
| `83:E1F2` | `87 83 82` | encoded | `82:8387` | `83:E1F1` | Release the optional reservation and clear the enemy. |
| `83:E2FA` | `E1 E3` | `83` | `83:E3E1` | `83:E2F9` | Player resolution before the descending postpass. |
| `83:E3EF` | `D0 D7 82` | encoded | `82:D7D0` | `83:E3EE` | Column pass. |
| `83:E400` | `D0 D7 82` | encoded | `82:D7D0` | `83:E3FF` | Plate pass. |
| `83:E354` | `0E C7 82` | encoded | `82:C70E` | `83:E353` | Move the carried player before terrain correction. |
| `83:E358` | `BE 91 84` | encoded | `84:91BE` | `83:E357` | Terrain correction and below result. |
| `83:E37C` | `7E 9B 84` | encoded | `84:9B7E` | `83:E37B` | Post-impact first-overlap query. |
| `84:9BAB` | `0E 9C 84` | encoded | `84:9C0E` | `84:9BAA` | Use 16-bit X for the other enemy slot. |
| `83:E3BA` | `5D 82 82` | encoded | `82:825D` | `83:E3B9` | Fixed vertical motion on return. |
| `80:F683` | `A0 FE 83` | encoded | `83:FEA0` | `80:F682` | Type 2 selector $1C, a separate pressure actor producer. |
| `83:FEAA` | `B9 FE` | `83` | `83:FEB9` | `83:FEA2` | Second word of the producer phase table, selected at byte offset two. |
| `83:FEC3` | `D0 A1 84` | encoded | `84:A1D0` | `83:FEC2` | Count existing matching enemy records. |
| `83:FF09` | `21 83 82` | encoded | `82:8321` | `83:FF08` | Request a slot from the main enemy bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D546

Snapshot integer coordinates and dispatch a 64-byte enemy record.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20          ; The ordinary pass widens A before saving prior positions.
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Previous integer X is later read by the carry helper.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y alongside it.
80:D550  16   8   SEP #$20          ; Select byte A. Indexes are bytes on entry from the enemy pass.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the activity field before the controller.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double ID $39 to $72.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The program-bank word at $80:F8F3+$72 selects $80:FAE4.
```

### 80:FAE4

Enter the Compressor body.

```asm
; Source    M   X   Instruction       Interpretation
80:FAE4   8   8   JSL $83E1BC       ; Long operand targets the controller in bank $83. D is still the enemy record.
```

### 80:FAE8

Return to the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:FAE8   8   8   RTS               ; The live path normally returns with byte indexes. The retirement path can leave X wide. RTS has no width-dependent operands.
```

### 83:E1BC

Dispatch the current phase, check both weapon boxes and test lifetime at a shifted Y.

```asm
; Source    M   X   Instruction       Interpretation
83:E1BC   8   8   LDX $01           ; Load a byte offset, not an ordinal. Valid observed values are $00, $02, $04, $06 and $08.
83:E1BE   8   8   JSR ($E205,X)     ; Call through five little-endian words in program bank $83. The caller resumes here after each state.
83:E1C1   8   8   REP #$20
83:E1C3  16   8   LDA #$D160
83:E1C6  16   8   STA $20           ; Select the column descriptor at DB:$D160.
83:E1C8  16   8   SEP #$20
83:E1CA   8   8   JSL $849B43       ; Check weapon interaction for the column first.
83:E1CE   8   8   REP #$20
83:E1D0  16   8   LDA #$D156
83:E1D3  16   8   STA $20           ; Replace the descriptor with the plate at DB:$D156.
83:E1D5  16   8   SEP #$20
83:E1D7   8   8   JSL $849B43       ; Run the same weapon check again with the plate.
83:E1DB   8   8   REP #$20
83:E1DD  16   8   LDA $08
83:E1DF  16   8   CLC
83:E1E0  16   8   ADC #$0030
83:E1E3  16   8   STA $08           ; Temporarily add 48 pixels to integer Y. Its fraction remains untouched.
83:E1E5  16   8   SEP #$20
83:E1E7   8   8   JSL $8280B4       ; Update visibility with the shifted origin.
83:E1EB   8   8   JSL $82806E       ; Check the wider lifetime window at that same origin.
83:E1EF   8   8   BCC $83:E1F8      ; Carry clear takes the live path and reverses the temporary shift.
83:E1F1   8   8   JSL $828387       ; Carry set releases the record and, if present, the WRAM reservation.
83:E1F5   8   8   JMP $E204         ; The retired branch skips restoring Y and reaches RTL directly.
```

### 83:E1F8

Restore the logical origin of a retained Compressor.

```asm
; Source    M   X   Instruction       Interpretation
83:E1F8   8   8   REP #$20
83:E1FA  16   8   LDA $08
83:E1FC  16   8   SEC
83:E1FD  16   8   SBC #$0030
83:E200  16   8   STA $08           ; Undo the 48-pixel shift by a word store.
83:E202  16   8   SEP #$20
83:E204   8   8   RTL               ; Shared long return. The displayed widths describe the retained path.
```

### 83:E20F

Initialize the wait state, motion and origin.

```asm
; Source    M   X   Instruction       Interpretation
83:E20F   8   8   JSL $82827D       ; The common initializer writes phase two and clears initial motion.
83:E213   8   8   LDA #$01
83:E215   8   8   STA $27           ; Set health to one, then clear the selector at +$28.
83:E217   8   8   STZ $28
83:E219   8   8   LDA #$04
83:E21B   8   8   STA $26           ; Set contact damage to four.
83:E21D   8   8   LDA #$04
83:E21F   8   8   STA $12           ; Write control byte four to +$12.
83:E221   8   8   LDA #$01
83:E223   8   8   STA $35           ; The first descent has a one-count movement gate.
83:E225   8   8   LDA #$14
83:E227   8   8   STA $38           ; Set the tremor clock to decimal 20.
83:E229   8   8   REP #$20
83:E22B  16   8   LDA #$FE00
83:E22E  16   8   STA $1C           ; Initial signed upward velocity is -512 units, or two pixels downward.
83:E230  16   8   LDA $08
83:E232  16   8   SEC
83:E233  16   8   SBC #$0011
83:E236  16   8   STA $33           ; Store placement Y minus 17 as the home threshold.
83:E238  16   8   STA $08           ; Use that same integer Y for the logical origin.
83:E23A  16   8   LDA $05
83:E23C  16   8   STA $36           ; Remember integer home X before the low-byte shake.
83:E23E  16   8   SEP #$20
83:E240   8   8   LDA #$50
83:E242   8   8   STA $1E           ; Set acceleration to 80 units per enabled descent update.
83:E244   8   8   LDA #$00
83:E246   8   8   JSL $848F07       ; Select the initial animation.
83:E24A   8   8   RTS
```

### 83:E24B

Waiting first searches the whole enemy bank for a qualifying pressure actor.

```asm
; Source    M   X   Instruction       Interpretation
83:E24B   8   8   REP #$20
83:E24D  16   8   LDA $05
83:E24F  16   8   STA $0000         ; Save Compressor integer X at absolute scratch $0000.
83:E252  16   8   LDA $08
83:E254  16   8   STA $0004         ; Save its integer Y at $0004 for the later player fallback.
83:E257  16   8   TDC
83:E258  16   8   STA $0002         ; Preserve the original direct page at $0002.
83:E25B  16   8   LDA #$0E68
83:E25E  16   8   TCD               ; Point D at the candidate record, initially $0E68.
83:E25F  16   8   SEP #$20
83:E261   8   8   LDA $00
83:E263   8   8   BEQ $83:E293      ; Skip a zero activity byte.
83:E265   8   8   LDA $0A
83:E267   8   8   CMP #$2A
83:E269   8   8   BNE $83:E293      ; Require candidate enemy ID $2A.
83:E26B   8   8   LDA $0F
83:E26D   8   8   AND #$02          ; Use mask $02, the second least significant bit, not mask $04.
83:E26F   8   8   CMP #$02
83:E271   8   8   BEQ $83:E293      ; Reject a candidate with that bit set. This scan has no descriptor, Y, health or +$30 gate.
83:E273   8   8   REP #$20
83:E275  16   8   LDA $05
83:E277  16   8   SEC
83:E278  16   8   SBC $0000         ; Subtract the saved Compressor X from candidate X as a 16-bit word.
83:E27B  16   8   BCS $83:E281      ; Carry means no borrow. Otherwise take the magnitude with complement plus one.
83:E27D  16   8   EOR #$FFFF
83:E280  16   8   INC A
83:E281  16   8   CMP #$0028
83:E284  16   8   BCS $83:E293      ; Reject distance 40 or larger. Distance 39 passes.
83:E286  16   8   LDA $0002
83:E289  16   8   TCD               ; Restore Compressor D before changing its state.
83:E28A  16   8   SEP #$20
83:E28C   8   8   LDA #$04
83:E28E   8   8   STA $01           ; Set phase four without testing player position.
83:E290   8   8   JMP $E2C5         ; Still run the common contact pass on the request visit.
```

### 83:E293

Continue the pressure scan or apply the independent player gate.

```asm
; Source    M   X   Instruction       Interpretation
83:E293   8   8   REP #$21          ; Unify byte and word rejection paths with 16-bit A and clear carry.
83:E295  16   8   TDC
83:E296  16   8   ADC #$0040        ; Advance candidate D by $40 bytes.
83:E299  16   8   CMP #$1228
83:E29C  16   8   BCC $83:E25E      ; Loop below $1228 exclusive, covering 15 records through $11E8.
83:E29E  16   8   REP #$20
83:E2A0  16   8   LDA $0002
83:E2A3  16   8   TCD               ; Restore the Compressor before the player check.
83:E2A4  16   8   LDA $0BAD
83:E2A7  16   8   SEC
83:E2A8  16   8   SBC $0000         ; Compute player X minus saved Compressor X.
83:E2AB  16   8   BCS $83:E2B1      ; Branch on unsigned borrow rather than the sign of the difference.
83:E2AD  16   8   EOR #$FFFF
83:E2B0  16   8   INC A
83:E2B1  16   8   CMP #$0020
83:E2B4  16   8   BCS $83:E2C5      ; At 32 pixels or farther skip activation.
83:E2B6  16   8   LDA $0BB0
83:E2B9  16   8   SEC
83:E2BA  16   8   SBC $0004         ; Compare player Y with the saved logical Y.
83:E2BD  16   8   BCC $83:E2C5      ; A player above the logical origin cannot trigger this fallback.
83:E2BF  16   8   SEP #$20
83:E2C1   8   8   LDA #$04
83:E2C3   8   8   STA $01           ; Equality on Y qualifies and requests tremor.
83:E2C5   8   8   SEP #$20          ; Restore byte A for all paths including a successful pressure request.
83:E2C7   8   8   JSR $E3E1         ; Call column and plate resolution even when the state did not change.
83:E2CA   8   8   RTS
```

### 83:E2CB

Count down the tremor and prepare the odd displacement.

```asm
; Source    M   X   Instruction       Interpretation
83:E2CB   8   8   DEC $38           ; Predecrement before selecting parity.
83:E2CD   8   8   BEQ $83:E2ED      ; Zero changes state without another X change.
83:E2CF   8   8   LDA $38
83:E2D1   8   8   AND #$01
83:E2D3   8   8   BEQ $83:E2DD      ; Even values choose the opposite displacement.
83:E2D5   8   8   LDA #$02
83:E2D7   8   8   STA $0000         ; Odd values store two for the byte subtraction.
83:E2DA   8   8   JMP $E2E2
```

### 83:E2DD

Apply a displacement only to the low integer X byte.

```asm
; Source    M   X   Instruction       Interpretation
83:E2DD   8   8   LDA #$FE
83:E2DF   8   8   STA $0000         ; Even values store $FE, equivalent to subtracting -2.
83:E2E2   8   8   LDA $05
83:E2E4   8   8   SEC
83:E2E5   8   8   SBC $0000         ; Both signs share the same byte subtraction.
83:E2E8   8   8   STA $05           ; The page byte and subpixel fraction are not part of the write.
83:E2EA   8   8   JMP $E2F5         ; Continue to contact resolution.
```

### 83:E2ED

Set descent for the next dispatch while retaining ordinary contact now.

```asm
; Source    M   X   Instruction       Interpretation
83:E2ED   8   8   LDA #$06
83:E2EF   8   8   STA $01           ; Set phase six. No descent integration occurs here.
83:E2F1   8   8   LDA #$14
83:E2F3   8   8   STA $38           ; Reload the next tremor clock to 20.
83:E2F5   8   8   JSR $E3E1         ; This is still the ordinary two-shape pass.
83:E2F8   8   8   RTS
```

### 83:E2F9

Descent resolves contacts and reverses a shallow plate push before testing support.

```asm
; Source    M   X   Instruction       Interpretation
83:E2F9   8   8   JSR $E3E1         ; Both shape checks precede even a delayed movement update.
83:E2FC   8   8   REP #$20
83:E2FE  16   8   LDA $0006
83:E301  16   8   CMP #$0008
83:E304  16   8   BCS $83:E33F      ; Skip reversal for unsigned vertical depth >= 8.
83:E306  16   8   LDA $0002
83:E309  16   8   BMI $83:E33F      ; A negative signed vertical displacement also skips it.
83:E30B  16   8   LDA $0006
83:E30E  16   8   CMP #$0004
83:E311  16   8   LDA #$D156        ; The immediate load does not change carry from CMP. This is not a descriptor store.
83:E314  16   8   BCC $83:E31C      ; Preserve depths zero through three.
83:E316  16   8   LDA #$0003
83:E319  16   8   STA $0006         ; Clamp larger admitted depths to three.
83:E31C  16   8   REP #$20
83:E31E  16   8   LDA $0BB0
83:E321  16   8   SEC
83:E322  16   8   SBC $0006
83:E325  16   8   STA $0BB0         ; Subtract the bounded depth from integer player Y.
83:E328  16   8   SEP #$20
83:E32A   8   8   LDA $0C06
83:E32D   8   8   AND #$04
83:E32F   8   8   BNE $83:E338      ; Bit 2 of the saved player contact byte is sufficient for the next check.
83:E331   8   8   LDA $0BD3
83:E334   8   8   AND #$04
83:E336   8   8   BEQ $83:E33F      ; Otherwise require bit 2 of the other player contact byte.
83:E338   8   8   JSL $849B03       ; Recheck contact through the shared damage gate. Calling it is not proof of health loss.
83:E33C   8   8   JMP $E33F         ; Join the movement clock path.
```

### 83:E33F

Advance descent, carry the player and evaluate impact support.

```asm
; Source    M   X   Instruction       Interpretation
83:E33F   8   8   SEP #$20
83:E341   8   8   DEC $35
83:E343   8   8   BNE $83:E39B      ; A nonzero countdown suppresses movement and impact testing while still restoring X and advancing animation.
83:E345   8   8   LDA #$01
83:E347   8   8   STA $35           ; Reload a one-count interval for continuous descent.
83:E349   8   8   JSL $8281E8       ; Apply acceleration and integrate the Compressor position.
83:E34D   8   8   LDA $2C
83:E34F   8   8   AND #$7F          ; Mask out the $80 seed. The plate check is the last writer of the contact latch.
83:E351   8   8   BEQ $83:E357      ; No low-bit result skips carry.
83:E353   8   8   JSL $82C70E       ; Carry by integer displacement before the terrain solver changes the final position.
83:E357   8   8   JSL $8491BE       ; Resolve terrain with the current plate descriptor.
83:E35B   8   8   LDA $2E
83:E35D   8   8   CMP #$00
83:E35F   8   8   BEQ $83:E39B      ; Zero in +$2E keeps descent running.
83:E361   8   8   LDA #$10
83:E363   8   8   JSL $84A333       ; Request a camera response with argument $10.
83:E367   8   8   LDA #$3D
83:E369   8   8   JSL $8088A2       ; Send the impact control request once before entering the hold.
83:E36D   8   8   LDA #$08
83:E36F   8   8   STA $01           ; Select phase eight.
83:E371   8   8   LDA #$2C
83:E373   8   8   STA $35           ; Load 44 for the first return countdown.
83:E375   8   8   LDA #$01
83:E377   8   8   JSL $848F07       ; Select impact animation one.
83:E37B   8   8   JSL $849B7E       ; Scan for the first eligible overlapping enemy. Unlike the pressure test, this helper is not restricted to $2A.
83:E37F   8   8   BEQ $83:E38F      ; Z set skips adjustment, including no match.
83:E381   8   8   CMP #$2A
83:E383   8   8   BNE $83:E38F      ; A different first overlapping enemy prevents the adjustment, even if a later $2A would overlap.
83:E385   8   8   REP #$20
83:E387  16   8   LDA $08
83:E389  16   8   SEC
83:E38A  16   8   SBC #$0006
83:E38D  16   8   STA $08           ; Subtract exactly six integer pixels from the Compressor only for returned ID $2A.
83:E38F  16   8   REP #$20          ; Unify both adjustment outcomes in word A.
83:E391  16   8   LDA #$0180
83:E394  16   8   STA $1C           ; Set signed upward speed $0180, or 1.5 pixels per motion update.
83:E396  16   8   SEP #$20
83:E398   8   8   JMP $E39B         ; Finish through the normal descent tail.
```

### 83:E39B

Finish every descent visit.

```asm
; Source    M   X   Instruction       Interpretation
83:E39B   8   8   REP #$20
83:E39D  16   8   LDA $36
83:E39F  16   8   STA $05           ; Restore integer home X even when no movement was allowed.
83:E3A1  16   8   SEP #$20
83:E3A3   8   8   JSL $848EEA       ; Advance animation once.
83:E3A7   8   8   RTS
```

### 83:E3A8

Hold, then rise until the integer position passes home.

```asm
; Source    M   X   Instruction       Interpretation
83:E3A8   8   8   JSR $E3E1         ; Resolve both shapes while held as well as while rising.
83:E3AB   8   8   DEC $35
83:E3AD   8   8   BNE $83:E3D4      ; Skip movement while the decremented count is nonzero.
83:E3AF   8   8   LDA #$01
83:E3B1   8   8   STA $35           ; After the first expiration, move every visit.
83:E3B3   8   8   LDA #$00
83:E3B5   8   8   JSL $848F07       ; Request selector zero before the upward move.
83:E3B9   8   8   JSL $82825D       ; Integrate signed vertical speed without the descent acceleration.
83:E3BD   8   8   REP #$20
83:E3BF  16   8   LDA $08
83:E3C1  16   8   CMP $33
83:E3C3  16   8   BPL $83:E3D4      ; Test N from the 16-bit comparison. Equality continues the rise. No snap to the home coordinate occurs.
83:E3C5  16   8   LDA #$FE00
83:E3C8  16   8   STA $1C           ; Restore initial downward speed on crossing.
83:E3CA  16   8   SEP #$20
83:E3CC   8   8   LDA #$02
83:E3CE   8   8   STA $01           ; Return to waiting.
83:E3D0   8   8   LDA #$20
83:E3D2   8   8   STA $35           ; Leave 32 in the movement clock. Wait and tremor do not decrement it, so it delays the next descent.
83:E3D4   8   8   REP #$20
83:E3D6  16   8   LDA $36
83:E3D8  16   8   STA $05           ; Restore integer home X on all branches.
83:E3DA  16   8   SEP #$20
83:E3DC   8   8   JSL $848EEA       ; Advance the current animation.
83:E3E0   8   8   RTS
```

### 83:E3E1

Resolve the column and plate in order, resetting the carry latch between them.

```asm
; Source    M   X   Instruction       Interpretation
83:E3E1   8   8   REP #$20
83:E3E3  16   8   LDA #$D160
83:E3E6  16   8   STA $20           ; Column center is (0,-20) with half extents (13,54).
83:E3E8  16   8   SEP #$20
83:E3EA   8   8   LDA #$80
83:E3EC   8   8   STA $2C           ; Seed +$2C with $80 before the first call.
83:E3EE   8   8   JSL $82D7D0       ; Resolve column against the player.
83:E3F2   8   8   REP #$20
83:E3F4  16   8   LDA #$D156
83:E3F7  16   8   STA $20           ; Plate center is (0,+48) with half extents (30,16).
83:E3F9  16   8   SEP #$20
83:E3FB   8   8   LDA #$80
83:E3FD   8   8   STA $2C           ; Discard the column result in +$2C, retaining any prior player position changes.
83:E3FF   8   8   JSL $82D7D0       ; Resolve the plate last. The descent gate tests this result.
83:E403   8   8   RTS
```

### 84:9B7E

Impact support returns the first qualifying overlap, not a filtered search for $2A.

```asm
; Source    M   X   Instruction       Interpretation
84:9B7E   8   8   REP #$10          ; Widen indexes only. The accumulator remains a byte for flags and IDs.
84:9B80   8  16   LDA $27
84:9B82   8  16   AND #$7F
84:9B84   8  16   STA $27           ; Strip bit 7 from the current health byte in place.
84:9B86   8  16   BEQ $84:9BC5      ; No remaining health exits with Z set.
84:9B88   8  16   LDA $30
84:9B8A   8  16   BNE $84:9BC5      ; Nonzero self +$30 also suppresses this search.
84:9B8C   8  16   LDA $0E
84:9B8E   8  16   BEQ $84:9BC5      ; Self +$0E must be nonzero.
84:9B90   8  16   LDX #$0E68        ; Start at the lowest main enemy slot.
84:9B93   8  16   REP #$20
84:9B95  16  16   TDC
84:9B96  16  16   STA $0000         ; Resave current D for each iteration, since overlap uses scratch space.
84:9B99  16  16   SEP #$20
84:9B9B   8  16   CPX $0000
84:9B9E   8  16   BEQ $84:9BB9      ; Exclude the calling slot by address.
84:9BA0   8  16   LDA $0000,X
84:9BA3   8  16   BEQ $84:9BB9      ; Require nonzero candidate activity.
84:9BA5   8  16   LDA $0030,X
84:9BA8   8  16   BNE $84:9BB9      ; Reject a candidate with nonzero +$30. The waiting scan used +$0F instead.
84:9BAA   8  16   JSL $849C0E       ; Test actual overlap. The current shape after player resolution is the plate.
84:9BAE   8  16   BCC $84:9BB9      ; On a miss, advance the slot. No ID has yet been tested.
84:9BB0   8  16   LDA $000A,X       ; Read the first overlapping enemy ID into A, establishing Z for the caller.
84:9BB3   8  16   STX $0000         ; Expose the matching 16-bit slot address in scratch $0000. This store preserves Z.
84:9BB6   8  16   SEP #$10          ; Narrow indexes. SEP #$10 does not overwrite the Z result of the ID load.
84:9BB8   8   8   RTL               ; Return immediately. A first ID zero would return Z set without continuing the search.
```

### 84:9BB9

Advance the impact search and force no-match status.

```asm
; Source    M   X   Instruction       Interpretation
84:9BB9   8  16   REP #$21          ; Set word A and clear carry.
84:9BBB  16  16   TXA
84:9BBC  16  16   ADC #$0040        ; Move one $40-byte record.
84:9BBF  16  16   TAX
84:9BC0  16  16   CMP #$1228
84:9BC3  16  16   BCC $84:9B93      ; Continue while the next address is below $1228.
84:9BC5  16  16   SEP #$32          ; Force byte A and indexes and set Z. The caller must test Z before interpreting A.
84:9BC7   8   8   RTL
```

### 84:9C0E

Require a nonzero current descriptor for shared overlap.

```asm
; Source    M   X   Instruction       Interpretation
84:9C0E   8  16   PHY
84:9C0F   8  16   LDY $20           ; Use the 16-bit descriptor in the current record.
84:9C11   8  16   BNE $84:9C16      ; A nonzero descriptor continues to the other record.
84:9C13   8  16   PLY
84:9C14   8  16   CLC               ; An absent descriptor returns carry clear.
84:9C15   8  16   RTL
```

### 84:9C16

Require a second descriptor on the candidate.

```asm
; Source    M   X   Instruction       Interpretation
84:9C16   8  16   LDY $0020,X       ; Read the candidate word with the 16-bit slot address.
84:9C19   8  16   BNE $84:9C1E      ; Only a pair of nonzero descriptors can enter the geometry path.
84:9C1B   8  16   PLY
84:9C1C   8  16   CLC               ; A missing candidate descriptor is a miss.
84:9C1D   8  16   RTL
```

### 82:D7D0

Select the player for the common contact pass.

```asm
; Source    M   X   Instruction       Interpretation
82:D7D0   8   8   PHP               ; Preserve the incoming CPU status.
82:D7D1   8   8   SEP #$20
82:D7D3   8   8   REP #$10
82:D7D5   8  16   LDA $0BCF
82:D7D8   8  16   AND #$7F
82:D7DA   8  16   BEQ $82:D7E5      ; Skip when the low seven bits of player health are zero.
82:D7DC   8  16   LDX #$0BA8
82:D7DF   8  16   JSL $849C0E       ; Test the current shape against player record $0BA8.
82:D7E3   8  16   BCS $82:D7E7      ; Carry set enters depth resolution. A missing overlap bypasses it.
82:D7E5   8  16   PLP               ; The early return restores the saved status.
```

### 82:D7E6

Return from the skipped player test.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E6   8   8   RTL               ; This call entered in byte mode.
```

### 82:D7E7

Use horizontal pushout for inclusive vertical depth of eight or more.

```asm
; Source    M   X   Instruction       Interpretation
82:D7E7   8  16   REP #$20
82:D7E9  16  16   LDA $0BAD
82:D7EC  16  16   SEC
82:D7ED  16  16   SBC $0BCA
82:D7F0  16  16   STA $0008         ; Save the difference between current and previous integer player X.
82:D7F3  16  16   LDA $0006
82:D7F6  16  16   CMP #$0008
82:D7F9  16  16   BCC $82:D823      ; Depth below eight uses the vertical branch.
82:D7FB  16  16   LDX #$0002
82:D7FE  16  16   LDA $0004
82:D801  16  16   CMP #$0008
82:D804  16  16   BCC $82:D809      ; Limit unsigned horizontal depth to seven before decrementing.
82:D806  16  16   LDA #$0007
82:D809  16  16   DEC A             ; Leave one pixel of the inclusive depth, so maximum motion is six.
82:D80A  16  16   LDY $0000
82:D80D  16  16   BPL $82:D816      ; Keep positive motion for nonnegative signed overlap. Otherwise negate and select contact bit zero.
82:D80F  16  16   LDX #$0001
82:D812  16  16   EOR #$FFFF
82:D815  16  16   INC A
82:D816  16  16   CLC
82:D817  16  16   ADC $0BAD
82:D81A  16  16   STA $0BAD         ; Write the displaced integer X.
82:D81D  16  16   TXA
82:D81E  16  16   TSB $0BD4         ; OR the selected horizontal contact into the player contact word.
82:D821  16  16   BRA $82:D873      ; Skip vertical resolution.
```

### 82:D823

Above-plate contact marks the caller for potential carry.

```asm
; Source    M   X   Instruction       Interpretation
82:D823  16  16   LDX #$0008
82:D826  16  16   LDY $0002
82:D829  16  16   BPL $82:D845      ; A nonnegative signed displacement instead selects the underside.
82:D82B  16  16   LDA #$0001
82:D82E  16  16   TSB $2C           ; Set bit zero of the caller latch by a word TSB. The $80 seed is retained.
82:D830  16  16   LDX #$0004        ; Mark floor contact with bit 2.
82:D833  16  16   LDA $0006
82:D836  16  16   CMP #$0004
82:D839  16  16   BCC $82:D83E      ; Limit depth to three before subtracting one.
82:D83B  16  16   LDA #$0003
82:D83E  16  16   DEC A             ; The resulting upward correction is zero to two pixels.
82:D83F  16  16   EOR #$FFFF
82:D842  16  16   INC A
82:D843  16  16   BRA $82:D868      ; Join the common player Y write.
```

### 82:D845

The Compressor seed bypasses the generic underside damage branch.

```asm
; Source    M   X   Instruction       Interpretation
82:D845  16  16   SEP #$20
82:D847   8  16   LDA $2C           ; Read the byte set to $80 before both calls.
82:D849   8  16   BMI $82:D85B      ; Its sign bit routes directly to the bounded downward adjustment at $82:D85B.
```

### 82:D85B

Apply the bounded vertical correction and contact mask.

```asm
; Source    M   X   Instruction       Interpretation
82:D85B   8  16   REP #$20
82:D85D  16  16   LDA $0006
82:D860  16  16   CMP #$0004
82:D863  16  16   BCC $82:D868      ; An underside depth below four is used as is.
82:D865  16  16   LDA #$0003        ; Cap greater depths at three without the top-side decrement.
82:D868  16  16   CLC
82:D869  16  16   ADC $0BB0
82:D86C  16  16   STA $0BB0         ; Adjust player integer Y. Descent can undo this movement in the caller.
82:D86F  16  16   TXA
82:D870  16  16   TSB $0BD4         ; Record the contact direction in the player contact word.
82:D873  16  16   PLP               ; Restore caller flags and register widths.
```

### 82:D874

Return from contact resolution.

```asm
; Source    M   X   Instruction       Interpretation
82:D874   8   8   RTL               ; Return in byte mode to the Compressor.
```

### 82:C70E

Carry the player by integer deltas before terrain resolution.

```asm
; Source    M   X   Instruction       Interpretation
82:C70E   8   8   PHP
82:C70F   8   8   REP #$20
82:C711  16   8   LDA $05
82:C713  16   8   SEC
82:C714  16   8   SBC $22           ; Subtract previous integer X from the moving actor X.
82:C716  16   8   CLC
82:C717  16   8   ADC $0BAD
82:C71A  16   8   STA $0BAD         ; Add the signed difference to player integer X.
82:C71D  16   8   LDA $08
82:C71F  16   8   SEC
82:C720  16   8   SBC $24           ; Compute the corresponding integer Y delta.
82:C722  16   8   CLC
82:C723  16   8   ADC $0BB0
82:C726  16   8   STA $0BB0         ; Apply that displacement to player Y. No fraction is copied and no plate geometry is tested again.
82:C729  16   8   SEP #$20
82:C72B   8   8   PLP               ; Restore the saved caller status.
```

### 82:C72C

Return to the terrain call.

```asm
; Source    M   X   Instruction       Interpretation
82:C72C   8   8   RTL               ; The next instruction on this path is $83:E357.
```

### 82:806E

Set retirement carry using camera-relative coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:806E   8   8   REP #$20
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; Compare the 16-bit modular result (X - camera X + 64) against 384.
82:807D  16   8   BCS $82:808C      ; At or beyond the unsigned bound, retain set carry without testing Y.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Otherwise compare (temporary Y - camera Y + 64) against 352. Temporary Y is logical Y plus 48.
82:808C  16   8   SEP #$20          ; SEP restores byte A while preserving the final carry.
82:808E   8   8   RTL
```

### 82:8387

Release the optional reservation and clear the local slot header.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Load the two-byte reservation offset.
82:838D   8  16   BEQ $82:8398      ; Zero skips the external clear.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Set DB=$7E temporarily.
82:8394   8  16   STZ $0000,X       ; Clear one reservation byte at $7E:offset.
82:8397   8  16   PLB               ; Restore the prior bank.
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear three words spanning +$00..+$03 and +$0E..+$0F.
82:839C  16  16   STZ $02
82:839E  16  16   STZ $0E
82:83A0  16  16   SEP #$20          ; Only A is narrowed here. The tail returns with 16-bit indexes.
82:83A2   8  16   RTL
```

### 82:827D

The shared initializer selects the first active phase.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Write byte state two, which dispatches to waiting.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; The shared default selector three is overridden by the Compressor after initialization.
```

### 80:F682

A separate type 2 event can produce the pressure actor.

```asm
; Source    M   X   Instruction       Interpretation
80:F682   8   8   JSL $83FEA0       ; The $1C event veneer targets $83:FEA0, not the enemy $39 entry.
```

### 83:FEA0

Locate the emitting phase in the separate event controller.

```asm
; Source    M   X   Instruction       Interpretation
83:FEA0   8   8   LDX $01
83:FEA2   8   8   JSR ($FEA8,X)     ; Phase two uses the second local word at $FEAA.
83:FEA5   8   8   JMP $FF64         ; Event lifetime processing follows the selected handler.
```

### 83:FEB9

Identify the parameter-zero event branch used near the Compressors.

```asm
; Source    M   X   Instruction       Interpretation
83:FEB9   8   8   JSR $FF36         ; Test the player separation constraints before counting actors.
83:FEBC   8   8   BNE $83:FF33      ; A nonzero result postpones the attempt.
83:FEBE   8   8   LDA #$2A
83:FEC0   8   8   STA $0A           ; Temporarily use ID $2A as the lookup key.
83:FEC2   8   8   JSL $84A1D0       ; The count service scans enemy slots and returns twice the number of matches in Y.
83:FEC6   8   8   LDA #$1C
83:FEC8   8   8   STA $0A           ; Restore event ID $1C before proceeding.
83:FECA   8   8   TYA
83:FECB   8   8   CMP #$08
83:FECD   8   8   BPL $83:FF33      ; With at most fifteen matches, byte Y >= 8 means at least four existing actors. Skip this visit.
83:FECF   8   8   REP #$20
83:FED1  16   8   DEC $02           ; Decrease the event countdown as a word.
83:FED3  16   8   BNE $83:FF33      ; Nonzero leaves the generator waiting.
83:FED5  16   8   LDA $0B
83:FED7  16   8   AND #$00FF
83:FEDA  16   8   BNE $83:FEE4      ; Other parameters select different intervals outside this excerpt.
83:FEDC  16   8   LDA #$00F0
83:FEDF  16   8   STA $02           ; Parameter zero reloads 240 before trying allocation.
83:FEE1  16   8   JMP $FF06         ; Proceed to the shared spawn branch.
```

### 83:FF06

Ask for an enemy record from the event path.

```asm
; Source    M   X   Instruction       Interpretation
83:FF06  16   8   SEP #$20          ; Restore byte A after the word counter update.
83:FF08   8   8   JSL $828321       ; Return with M=8 and X=16. Allocation can fail even after the interval is reloaded.
```

### 83:FF0C

Create the independent $2A record without assigning a Compressor owner.

```asm
; Source    M   X   Instruction       Interpretation
83:FF0C   8  16   BNE $83:FF33      ; No space skips all candidate writes.
83:FF0E   8  16   REP #$20
83:FF10  16  16   LDA $05
83:FF12  16  16   STA $0005,X       ; Copy the event integer X into the allocated record.
83:FF15  16  16   LDA $08
83:FF17  16  16   STA $0008,X       ; Copy event integer Y as well.
83:FF1A  16  16   SEP #$20
83:FF1C   8  16   LDA #$2A
83:FF1E   8  16   STA $000A,X       ; Set enemy ID $2A.
83:FF21   8  16   INC $0000,X       ; Activate the new record by incrementing its leading byte.
83:FF24   8  16   PHX
83:FF25   8  16   JSL $849086       ; Use one generator call with the slot address saved on the stack.
83:FF29   8  16   AND #$02
83:FF2B   8  16   BEQ $83:FF2F      ; Map bit one to either zero or one.
83:FF2D   8  16   LDA #$01
83:FF2F   8  16   PLX
83:FF30   8  16   STA $000B,X       ; Write that byte as the subtype. There is no parent pointer assignment in this path.
83:FF33   8  16   SEP #$30          ; Restore byte widths before returning to the event.
83:FF35   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X1-Compressor.md`
- `docs/enemies/native/compressor-source.json`
- `XSharp.Enemies.X1/Enemies/Functional/Compressor.cs`
- `XSharp.Enemies.X1/Enemies/Functional/CompressorMotion.cs`
- `XSharp.Enemies.X1/Roster.cs`
- `XSharp.Tests/X1CompressorReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel`
- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`

## Open questions

- Static local review only. No emulator, native-stage trace or managed tests were run. The bank $86 descriptor reads use the game data-bank convention. The enemy dispatcher provides an eight-bit index and byte A, corroborated by the byte state immediates. Local REP and SEP instructions define the word operations. Code after shared calls uses the normal return widths for these paths.
- Compressor.PressureActorPresent is a supplied Boolean. It cannot itself distinguish active slots, the mask, distance or which enemy overlaps first. CompressorMotion.Advance does not perform the six-pixel impact adjustment. The archived source describes bit 2, but the precise mask for the wait test is $02, bit 1 with zero-based numbering.
- Compressor.PushPlayer uses host Landed for the descending underside check. The native branch consults two RAM bits, then calls a second overlap gate. The managed method does not itself apply the later +$22/+$24 motion delta. Whether other engine services compensate in a particular update needs a trace.
- The type 2 $1C path establishes a possible producer, not an attached child or guaranteed contact. The three nearby parameter-zero placements start at X 4464, 4720 and 5072, Y 265. All are outside the strict 40-pixel wait gate of every placed Compressor at birth. Movement, successful reservation, update order and the live $2A flags must be checked. Other $1C variants and full $2A behavior are outside this review.
- The plate postpass inspects scratch words without testing overlap carry again. A failed or skipped overlap need not supply a fresh signed depth pair. No claim is made that stale scratch implies actual damage. Final damage, exceptional weapon responses, camera shake timing and the complete offscreen reload sequence remain unverified.
