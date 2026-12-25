# X1 — Chill Penguin attack selection, recovery and hit overrides

On X1 SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1, enemy $02 reaches combat at $81:B61F. This revision calls the selector at $81:C00F. The previous action is already twice its row number. Multiplication by eight gives a 16-byte stride. In output order ice, lever, slide, jump, breath, counts among the 16 nibble values are [1,2,7,2,4], [2,1,2,7,4], [4,2,1,2,7], [7,4,2,1,2] and [4,7,2,2,1]. Each row contains its own action once. Actual frequencies depend on the incoming seed sequence. The slide draws at 30 to 29. Ice, lever, jump and breath draw at 1 to 0. Recoil clears the action before drawing, so it uses the ice row. A rejected breath returns to ice without a draw. The attack runs before hit checks, which can replace its choice without undoing the RNG advance. XSharp SelectAttack and StepSlide model the table and unusual slide branch. Static arithmetic checks matched all 80 selector bytes to the XSharp threshold rows and all 65,536 input seeds to the RNG formulas in binary mode. Both enemy sweeps force byte widths. The restricted sweep additionally requires slot bit 7 and omits the coordinate snapshot. The RNG saves and restores P. The $86 data bank is consistent with bank setup at $80:801B and the ROM table used by the existing exhaustive test.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Penguin direct page | +$00 | 1 | Slot state. Nonzero enables ordinary dispatch. The restricted pass additionally requires bit 7 set. | `80:D508`, `80:D525`, `80:D529` |
| Penguin direct page | +$01 | 1 | Even byte displacement into the phase table. Introduction $02 hands off to combat $04, then a fatal hit selects $06. | `81:B50C`, `81:B616`, `81:B6A2` |
| Penguin direct page | +$02 | 1 | Introduction substate during phase $02. During phase $04 this is ice $00, lever $02, slide $04, jump $06, breath $08 or recoil $0A. Only the first five have random-choice rows. | `81:B577`, `81:B618`, `81:B62C`, `81:B675`, `81:B686`, `81:BA21`, `81:BB3A`, `81:C00F`, `81:C025` |
| Penguin direct page | +$03 | 1 | Even byte displacement into the selected action subtable. Cleared on each random draw and breath rejection. Extended recoil writes $02 directly. | `81:B677`, `81:B68A`, `81:B886`, `81:BA23`, `81:BB12`, `81:C027` |
| Penguin direct page | +$0A | 1 | Enemy ID. Value $02 indexes the Penguin long-call stub after multiplication by two. | `80:D556` |
| Penguin direct page | +$0F | 1 | Animation marker byte. A set high bit ends the wait in the lever and jump recovery transitions. | `81:B761`, `81:B865`, `81:B9D3` |
| Penguin direct page | +$11 | 1 | Bit 6 is facing. The slide toggles it on a bounce and recoil uses it to choose a velocity sign. Bits 1 through 3 are conditionally cleared during flashing. | `81:B66C`, `81:B671`, `81:B6D4`, `81:B909`, `81:B90D`, `81:BAE0` |
| Penguin direct page | +$17 | 1 | Image marker and index. Bits 0 through 6 select a byte from the image-to-box map. | `81:B641` |
| Penguin direct page | +$1A | 2 | Signed horizontal velocity. Slide reversal negates the word. Recoil landing halves it while restoring the sign bit. | `81:B8F1`, `81:B905`, `81:BAEE`, `81:BB1D`, `81:BB1F` |
| Penguin direct page | +$20 | 2 | Short data pointer. Combat stages $C42D, then writes $C437 plus the scaled image-map value before the weapon test. | `81:B628`, `81:B654` |
| Penguin direct page | +$27 | 1 | Remaining HP in bits 0 through 6. Zero selects defeat even after a recoil substate was written. | `81:B69A`, `81:B69C` |
| Penguin direct page | +$28 | 1 | Response byte written after the action. It becomes $09 or $05 according to +$35, then zero if +$39 is nonzero. | `81:B639`, `81:B63F` |
| Penguin direct page | +$2B | 1 | Post-motion contact flags. Bits 0 and 1 gate horizontal rebound. Bit 2 advances the airborne recoil substate. | `81:B8F7`, `81:BB0C` |
| Penguin direct page | +$34 | 1 | Action-local countdown in updates. Ice loads 120. Lever, slide, jump and breath load 30. Slide draws while the decremented value is nonzero. | `81:B779`, `81:B875`, `81:B920`, `81:B929`, `81:B9E3`, `81:BA9C` |
| Penguin direct page | +$35 | 1 | Hit timer. When nonzero, blocks local hit processing after the common helper. A nonfatal accepted hit starts at $46 and ends that update at $45. | `81:B633`, `81:B65E`, `81:B664`, `81:B6BE` |
| Penguin direct page | +$37 | 1 | Recoil timer in updates. The two setups use 20 and 60. Expiry in the air waits until the grounded handler is reached. | `81:BACC`, `81:BAD8`, `81:BB23`, `81:BB27`, `81:BB36`, `81:BB4A` |
| Penguin direct page | +$38 | 1 | Ordinary recoil enable byte. A zero skips the normal override, leaving the special comparisons active. | `81:B666`, `81:B91C`, `81:BA05`, `81:BA27`, `81:BAA6` |
| Penguin direct page | +$39 | 1 | Nonzero forces response byte +$28 to zero. Slide completion clears this gate. | `81:B63B`, `81:B922` |
| Object pool $1428, stride $40 | +$00 | 1 | Nonzero slot activity required by the breath veto. The scan stops before $1628. | `81:BA09`, `81:BA0E`, `81:BA2E`, `81:BA32` |
| Object pool $1428, stride $40 | +$0A | 1 | Only ID $1A qualifies for the veto. | `81:BA13`, `81:BA16` |
| Object pool $1428, stride $40 | +$0B | 1 | A nonzero subtype of an active $1A forces the next ice dispatch. | `81:BA1A`, `81:BA1D` |
| Low WRAM mirror | $0000 | 1 | Absolute temporary row offset preserved across the RNG call. | `81:C014`, `81:C01E` |
| Low WRAM mirror | $0BA6 | 2 | Little-endian shared RNG state. The high byte becomes high(3 times old word modulo 65536). Add that byte to the old low byte modulo 256 to obtain the returned low byte. | `84:9089`, `84:908E`, `84:9094`, `84:9098`, `84:909B` |
| Low WRAM mirror | $1F1D | 1 | Hit classification. Values $0A and $13 force extended recoil regardless of the ordinary gate. | `81:B679`, `81:B67C`, `81:B680` |
| ROM data bank $86 | $C45B | 80 | Five rows of sixteen byte offsets into the action dispatch. Index is eight times the previous action plus the low nibble of the new RNG state. | `81:C022` |
| Low WRAM mirror | $1F15 | 1 | Zero selects the full enemy sweep. Nonzero selects the restricted sweep, which calls the ID dispatcher only on high-bit active slots. | `80:D267` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D26D` | `1D D5` | `80` | `80:D51D` | `80:D26C` | Restricted pass. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary pass. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Snapshot position before ID dispatch. |
| `80:D52C` | `50 D5` | `80` | `80:D550` | `80:D52B` | Restricted pass directly enters the ID dispatcher without snapshotting integer coordinates. |
| `80:F8F7` | `D1 F9` | `80` | `80:F9D1` | `80:D55A` | Enemy ID $02, offset four in the program-bank word table. |
| `80:F9D2` | `0C B5 81` | encoded | `81:B50C` | `80:F9D1` | Long call to the Penguin phase dispatcher. |
| `81:B513` | `77 B5` | `81` | `81:B577` | `81:B50E` | Introduction phase $02. |
| `81:B515` | `1F B6` | `81` | `81:B61F` | `81:B50E` | Combat phase $04. |
| `81:B517` | `4D BB` | `81` | `81:BB4D` | `81:B50E` | Defeat phase $06. |
| `81:B588` | `14 B6` | `81` | `81:B614` | `81:B579` | Substate $08 ends the introduction. |
| `81:B6E9` | `F5 B6` | `81` | `81:B6F5` | `81:B62E` | Action $00 selects ice. Each target dispatches by +$03. |
| `81:B6EB` | `8C B7` | `81` | `81:B78C` | `81:B62E` | Action $02 selects lever. Each target dispatches by +$03. |
| `81:B6ED` | `84 B8` | `81` | `81:B884` | `81:B62E` | Action $04 selects slide. Each target dispatches by +$03. |
| `81:B6EF` | `31 B9` | `81` | `81:B931` | `81:B62E` | Action $06 selects jump. Each target dispatches by +$03. |
| `81:B6F1` | `F2 B9` | `81` | `81:B9F2` | `81:B62E` | Action $08 selects breath. Each target dispatches by +$03. |
| `81:B6F3` | `B5 BA` | `81` | `81:BAB5` | `81:B62E` | Action $0A selects recoil. Each target dispatches by +$03. |
| `81:B6FE` | `7C B7` | `81` | `81:B77C` | `81:B6F7` | Ice recovery entry indexed by the even substate offset. |
| `81:B79B` | `78 B8` | `81` | `81:B878` | `81:B78E` | Lever recovery entry indexed by the even substate offset. |
| `81:B88F` | `25 B9` | `81` | `81:B925` | `81:B886` | Slide recovery entry indexed by the even substate offset. |
| `81:B940` | `E6 B9` | `81` | `81:B9E6` | `81:B933` | Jump recovery entry indexed by the even substate offset. |
| `81:B9FF` | `A9 BA` | `81` | `81:BAA9` | `81:B9F4` | Breath recovery entry indexed by the even substate offset. |
| `81:B9F7` | `01 BA` | `81` | `81:BA01` | `81:B9F4` | First breath substate scans object slots. |
| `81:BABA` | `C6 BA` | `81` | `81:BAC6` | `81:BAB7` | Ordinary setup. |
| `81:BABC` | `D2 BA` | `81` | `81:BAD2` | `81:BAB7` | Extended setup. |
| `81:BABE` | `00 BB` | `81` | `81:BB00` | `81:BAB7` | Ordinary airborne recoil. |
| `81:BAC0` | `2A BB` | `81` | `81:BB2A` | `81:BAB7` | Ordinary grounded recoil. |
| `81:BAC2` | `00 BB` | `81` | `81:BB00` | `81:BAB7` | Extended airborne recoil shares the motion path. |
| `81:BAC4` | `2A BB` | `81` | `81:BB2A` | `81:BAB7` | Extended grounded recoil shares the return to row zero. |
| `81:B789` | `0F C0` | `81` | `81:C00F` | `81:B788` | Ice calls the same selector. |
| `81:B881` | `0F C0` | `81` | `81:C00F` | `81:B880` | Lever calls the same selector. |
| `81:B92E` | `0F C0` | `81` | `81:C00F` | `81:B92D` | Slide calls the same selector. |
| `81:B9EF` | `0F C0` | `81` | `81:C00F` | `81:B9EE` | Jump calls the same selector. |
| `81:BAB2` | `0F C0` | `81` | `81:C00F` | `81:BAB1` | Breath calls the same selector. |
| `81:BB3D` | `0F C0` | `81` | `81:C00F` | `81:BB3C` | Recoil calls the same selector. |
| `81:C018` | `86 90 84` | encoded | `84:9086` | `81:C017` | Long call that advances the shared word seed. |
| `81:B659` | `43 9B 84` | encoded | `84:9B43` | `81:B658` | Long call to the shared player-weapon scan. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D267

Choose the enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; Test the enemy-update gate.
80:D26A   8   8   BEQ $80:D271      ; Zero selects the full sweep.
80:D26C   8   8   JSR $D51D         ; Otherwise use the restricted pass.
80:D26F   8   8   BRA $80:D274      ; Skip the full sweep when the restricted pass returns.
```

### 80:D271

Schedule the full enemy sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Call the ordinary loop for a zero gate.
```

### 80:D500

Process all occupied enemy records on the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start the direct page at the first enemy.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Set both accumulator and index widths to eight.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Only empty slots are skipped here.
80:D50C   8   8   JSR $D546         ; Save current integer coordinates and dispatch by enemy ID.
80:D50F   8   8   REP #$21          ; Choose word A and clear carry.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance the direct page by one record.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Continue through $11E8, excluding $1228.
80:D51A  16   8   SEP #$30          ; Restore byte widths.
80:D51C   8   8   RTS
```

### 80:D51D

Only update high-bit enemy records on the restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68        ; Seed the direct page with the first enemy record.
80:D522  16   8   TCD               ; TCD also receives each subsequent record address from the loop tail.
80:D523  16   8   SEP #$30          ; Force byte accumulator and byte indices before reading the active flag.
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538      ; Skip an empty record.
80:D529   8   8   BPL $80:D530      ; Other positive records skip ID dispatch, regardless of +$0A.
80:D52B   8   8   JSR $D550         ; Bit 7 set selects normal enemy dispatch.
80:D52E   8   8   BRA $80:D538      ; Continue to the next record after its handler returns.
```

### 80:D538

Advance through 15 enemy records.

```asm
; Source    M   X   Instruction       Interpretation
80:D538   8   8   REP #$21          ; Clear carry and select a word accumulator.
80:D53A  16   8   TDC
80:D53B  16   8   ADC #$0040        ; Add a $40-byte stride to the current direct page.
80:D53E  16   8   CMP #$1228
80:D541  16   8   BCC $80:D522      ; Install the next base only below exclusive end $1228.
80:D543  16   8   SEP #$30          ; Leave both widths at eight.
80:D545   8   8   RTS
```

### 80:D546

Snapshot integer position only on the ordinary pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Store the current integer X before dispatch.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Store the current integer Y before dispatch.
```

### 80:D550

Resolve the enemy ID in program bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:D550  16   8   SEP #$20          ; The ordinary pass falls through with word A. The restricted pass calls this SEP with byte A. Both paths leave byte A and byte indexes.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit 7 of the slot flag before its handler.
80:D556   8   8   LDA $0A           ; Read the enemy ID.
80:D558   8   8   ASL A             ; Double the byte ID for a word table.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $02 selects $F8F7 in this program bank.
```

### 80:F9D1

Bridge an RTS-based dispatcher to a long-call handler.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D1   8   8   JSL $81B50C       ; Select the Penguin controller in bank $81.
80:F9D5   8   8   RTS               ; Finish the near call from the actor loop.
```

### 81:B50C

Select a life-cycle phase.

```asm
; Source    M   X   Instruction       Interpretation
81:B50C   8   8   LDX $01           ; Use +$01 as a byte displacement.
81:B50E   8   8   JMP ($B511,X)     ; Offsets $00, $02, $04 and $06 select entry, introduction, combat and defeat.
```

### 81:B577

Select the final handoff from the introduction.

```asm
; Source    M   X   Instruction       Interpretation
81:B577   8   8   LDX $02           ; During phase $02, +$02 is still an introduction substate.
81:B579   8   8   JSR ($B580,X)     ; Offset $08 leads to the opening attack setup.
81:B57C   8   8   JML $8280B4       ; Tail-call the shared update after returning from the introduction step.
```

### 81:B614

Enter combat without spending a random draw.

```asm
; Source    M   X   Instruction       Interpretation
81:B614   8   8   LDA #$04
81:B616   8   8   STA $01           ; Write phase $04 for the next dispatch.
81:B618   8   8   STZ $02           ; Set action $00 for the opening volley. This code does not write +$03.
81:B61A   8   8   JSL $849FFE       ; Call the common handoff routine, then return to $81:B57C.
81:B61E   8   8   RTS
```

### 81:B61F

Run the selected action before applying the damage response.

```asm
; Source    M   X   Instruction       Interpretation
81:B61F   8   8   LDA $33
81:B621   8   8   TSB $11           ; Merge the mask from +$33 into the slot flags.
81:B623   8   8   REP #$20
81:B625  16   8   LDA #$C42D
81:B628  16   8   STA $20           ; Install the initial word pointer before running the action.
81:B62A  16   8   SEP #$20          ; Return to a byte accumulator. X is still eight bits from the enemy loop.
81:B62C   8   8   LDX $02           ; Read the current even byte offset.
81:B62E   8   8   JSR ($B6E9,X)     ; Near-call the action. A draw inside this call updates +$02 and +$03 before the hit test.
81:B631   8   8   LDA #$09
81:B633   8   8   LDX $35
81:B635   8   8   BEQ $81:B639      ; Use $09 when the hit timer is clear, otherwise $05.
81:B637   8   8   LDA #$05
81:B639   8   8   STA $28           ; Store the provisional response value.
81:B63B   8   8   LDA $39
81:B63D   8   8   BEQ $81:B641      ; Retain this value when +$39 is clear.
81:B63F   8   8   STZ $28           ; A nonzero gate forces zero before the collision call.
81:B641   8   8   LDA $17
81:B643   8   8   AND #$7F
81:B645   8   8   TAX
81:B646   8   8   LDA $C4AB,X       ; Index the image-to-box map with the low seven bits of +$17.
81:B649   8   8   ASL A
81:B64A   8   8   ASL A
81:B64B   8   8   REP #$20
81:B64D  16   8   AND #$00FF        ; Limit the scaled index to one byte after the width change.
81:B650  16   8   CLC
81:B651  16   8   ADC #$C437
81:B654  16   8   STA $20           ; Set the pointer to $C437 plus the low byte of four times the image-map value.
81:B656  16   8   SEP #$20
81:B658   8   8   JSL $849B43       ; Run the shared player-weapon test after the action.
81:B65C   8   8   BEQ $81:B6BA      ; Zero result bypasses the local reaction.
81:B65E   8   8   LDA $35
81:B660   8   8   BNE $81:B6BA      ; An existing hit timer also bypasses the local reaction.
81:B662   8   8   LDA #$46
81:B664   8   8   STA $35           ; Start the $46 hit timer. A surviving actor decrements it later on this same pass.
81:B666   8   8   LDA $38
81:B668   8   8   BEQ $81:B679      ; A clear gate skips ordinary recoil but still reaches both special comparisons.
81:B66A   8   8   LDA #$40
81:B66C   8   8   TRB $11           ; Clear the facing bit before merging the hit mask.
81:B66E   8   8   LDA $1F1B
81:B671   8   8   TSB $11           ; OR the bits from $1F1B into the flags.
81:B673   8   8   LDA #$0A
81:B675   8   8   STA $02           ; Override the selected attack with recoil.
81:B677   8   8   STZ $03           ; Start ordinary recoil at substate zero.
81:B679   8   8   LDA $1F1D
81:B67C   8   8   CMP #$0A
81:B67E   8   8   BEQ $81:B684      ; Value $0A takes the special response.
81:B680   8   8   CMP #$13
81:B682   8   8   BNE $81:B694      ; Only $13 joins $0A here. Other values keep the current action and substate.
81:B684   8   8   LDA #$0A
81:B686   8   8   STA $02           ; Force recoil even if the ordinary gate was clear.
81:B688   8   8   LDA #$02
81:B68A   8   8   STA $03           ; Select the longer recoil entry.
81:B68C   8   8   LDA #$4A
81:B68E   8   8   JSL $8088A2       ; Issue command $4A.
81:B692   8   8   BRA $81:B69A      ; Rejoin the HP test.
```

### 81:B694

Finish the hit and select defeat if HP reached zero.

```asm
; Source    M   X   Instruction       Interpretation
81:B694   8   8   LDA #$13
81:B696   8   8   JSL $8088A2       ; Issue command $13 only on the ordinary branch.
81:B69A   8   8   LDA $27           ; Special and ordinary responses meet here.
81:B69C   8   8   AND #$7F
81:B69E   8   8   BNE $81:B6BA      ; Any remaining HP in bits 0..6 keeps combat active.
81:B6A0   8   8   LDA #$06
81:B6A2   8   8   STA $01           ; Select defeat instead of continuing recoil.
81:B6A4   8   8   STZ $02           ; Clear the selected action.
81:B6A6   8   8   STZ $03           ; Clear the selected substate.
81:B6A8   8   8   LDA #$01
81:B6AA   8   8   STA $0BD8         ; Set $0BD8 to one.
81:B6AD   8   8   STA $1F0C         ; Set $1F0C to one as well.
81:B6B0   8   8   LDA #$04
81:B6B2   8   8   JSL $848F07       ; Request script $04.
81:B6B6   8   8   JML $8280B4       ; Leave combat through the shared actor update.
```

### 81:B6BA

Apply the post-hit counter and common return path.

```asm
; Source    M   X   Instruction       Interpretation
81:B6BA   8   8   LDA $35
81:B6BC   8   8   BEQ $81:B6D6      ; A zero timer bypasses decrement and flashing.
81:B6BE   8   8   DEC $35           ; The newly initialized $46 becomes $45 on a nonfatal hit.
81:B6C0   8   8   LDA $02
81:B6C2   8   8   CMP #$0A
81:B6C4   8   8   BNE $81:B6CC      ; Other actions go directly to the timer-bit test.
81:B6C6   8   8   LDA $03
81:B6C8   8   8   CMP #$08
81:B6CA   8   8   BCS $81:B6D6      ; Recoil substates $08 and $0A skip the flag clear.
81:B6CC   8   8   LDA $35
81:B6CE   8   8   LSR A
81:B6CF   8   8   LSR A
81:B6D0   8   8   BCC $81:B6D6      ; Two shifts test bit 1 of the decremented timer.
81:B6D2   8   8   LDA #$0E
81:B6D4   8   8   TRB $11           ; Clear flag bits 1 through 3 when this bit is set.
81:B6D6   8   8   JSL $849B03       ; Call the shared contact routine.
81:B6DA   8   8   LDA $0BCF
81:B6DD   8   8   AND #$7F
81:B6DF   8   8   BNE $81:B6E5      ; If the low seven bits of player HP are nonzero, skip the write.
81:B6E1   8   8   LDA #$01
81:B6E3   8   8   STA $30           ; Set +$30 when player HP is zero.
81:B6E5   8   8   JML $8280B4       ; Tail-call the shared actor update.
```

### 81:B6F5

Dispatch the ice action.

```asm
; Source    M   X   Instruction       Interpretation
81:B6F5   8   8   LDX $03
81:B6F7   8   8   JMP ($B6FA,X)     ; The third word selects final volley recovery.
```

### 81:B761

Arm ice recovery after the volley.

```asm
; Source    M   X   Instruction       Interpretation
81:B761   8   8   LDA $0F
81:B763   8   8   BPL $81:B77B      ; Wait for the high marker in +$0F.
81:B765   8   8   JSL $84AC9B       ; Face the player at this marker.
81:B769   8   8   LDA $36
81:B76B   8   8   BNE $81:B77B      ; Do not enter recovery while attempts remain.
81:B76D   8   8   LDA #$04
81:B76F   8   8   STA $03           ; Set the recovery offset to $04.
81:B771   8   8   LDA #$00
81:B773   8   8   JSL $848F07       ; Select idle script zero.
81:B777   8   8   LDA #$78
81:B779   8   8   STA $34           ; Set 120 recovery updates.
81:B77B   8   8   RTS
```

### 81:B77C

Track the player during ice recovery.

```asm
; Source    M   X   Instruction       Interpretation
81:B77C   8   8   JSL $848EEA       ; Advance the script.
81:B780   8   8   JSL $84AC9B       ; Refresh facing before the timer test.
81:B784   8   8   DEC $34           ; Count down once per update.
81:B786   8   8   BNE $81:B78B      ; Defer the draw until the decrement reaches zero.
81:B788   8   8   JSR $C00F         ; Draw from the ice row.
81:B78B   8   8   RTS
```

### 81:B78C

Dispatch the lever action.

```asm
; Source    M   X   Instruction       Interpretation
81:B78C   8   8   LDX $03
81:B78E   8   8   JMP ($B791,X)     ; The sixth word selects final recovery.
```

### 81:B861

Arm lever recovery.

```asm
; Source    M   X   Instruction       Interpretation
81:B861   8   8   JSL $848EEA       ; Step the current animation.
81:B865   8   8   LDA $0F
81:B867   8   8   BPL $81:B877      ; Wait for the high marker.
81:B869   8   8   LDA #$0A
81:B86B   8   8   STA $03           ; Advance to offset $0A.
81:B86D   8   8   LDA #$00
81:B86F   8   8   JSL $848F07       ; Select idle script zero.
81:B873   8   8   LDA #$1E
81:B875   8   8   STA $34           ; Arm a 30-update countdown.
81:B877   8   8   RTS
```

### 81:B878

Leave the lever action.

```asm
; Source    M   X   Instruction       Interpretation
81:B878   8   8   JSL $848EEA       ; Advance animation first.
81:B87C   8   8   DEC $34           ; Count down once per update.
81:B87E   8   8   BNE $81:B883      ; Skip the draw while nonzero.
81:B880   8   8   JSR $C00F         ; Draw from the lever row.
81:B883   8   8   RTS
```

### 81:B884

Dispatch the slide.

```asm
; Source    M   X   Instruction       Interpretation
81:B884   8   8   LDX $03
81:B886   8   8   JMP ($B889,X)     ; Offsets $00, $02, $04 and $06 select preparation, marker wait, movement and recovery.
```

### 81:B8E7

Distinguish a stopped slide from a wall bounce.

```asm
; Source    M   X   Instruction       Interpretation
81:B8E7   8   8   JSL $828174       ; One directional movement path. The other rejoins at $81:B8EB.
81:B8EB   8   8   JSL $8491BE       ; Update arena contact before deciding whether to reverse.
81:B8EF   8   8   REP #$20
81:B8F1  16   8   LDA $1A           ; Load the complete horizontal velocity word.
81:B8F3  16   8   SEP #$20
81:B8F5   8   8   BEQ $81:B910      ; SEP changed the width but preserved Z. A stopped slide goes to recovery before the wall test.
81:B8F7   8   8   LDA $2B
81:B8F9   8   8   AND #$03
81:B8FB   8   8   BEQ $81:B924      ; Neither side contacted. Return without touching speed or facing.
81:B8FD   8   8   REP #$20
81:B8FF  16   8   LDA $1A
81:B901  16   8   EOR #$FFFF
81:B904  16   8   INC A
81:B905  16   8   STA $1A           ; Negate the saved speed in 16-bit arithmetic.
81:B907  16   8   SEP #$20
81:B909   8   8   LDA $11
81:B90B   8   8   EOR #$40
81:B90D   8   8   STA $11           ; Toggle facing bit 6 after reversing.
81:B90F   8   8   RTS
```

### 81:B910

Enter the short slide recovery.

```asm
; Source    M   X   Instruction       Interpretation
81:B910   8   8   LDA #$06
81:B912   8   8   STA $03           ; Choose recovery offset $06.
81:B914   8   8   LDA #$00
81:B916   8   8   JSL $848F07       ; Select idle script zero.
81:B91A   8   8   LDA #$01
81:B91C   8   8   STA $38           ; Re-enable ordinary recoil.
81:B91E   8   8   LDA #$1E
81:B920   8   8   STA $34           ; Store 30, like the other short recoveries.
81:B922   8   8   STZ $39           ; Remove the forced-zero gate on +$28.
81:B924   8   8   RTS
```

### 81:B925

Apply the inverted slide condition.

```asm
; Source    M   X   Instruction       Interpretation
81:B925   8   8   JSL $848EEA       ; Advance the idle script.
81:B929   8   8   DEC $34           ; The ordinary first update decrements $1E to $1D.
81:B92B   8   8   BEQ $81:B930      ; Only zero skips selection, the opposite of the other recoveries.
81:B92D   8   8   JSR $C00F         ; Draw immediately from the slide row on the normal path.
81:B930   8   8   RTS
```

### 81:B931

Dispatch the jump.

```asm
; Source    M   X   Instruction       Interpretation
81:B931   8   8   LDX $03
81:B933   8   8   JMP ($B936,X)     ; Offset $0A selects recovery.
```

### 81:B9CF

Arm jump recovery.

```asm
; Source    M   X   Instruction       Interpretation
81:B9CF   8   8   JSL $848EEA       ; Advance the script.
81:B9D3   8   8   LDA $0F
81:B9D5   8   8   BPL $81:B9E5      ; Wait for the high marker.
81:B9D7   8   8   LDA #$0A
81:B9D9   8   8   STA $03           ; Select offset $0A.
81:B9DB   8   8   LDA #$00
81:B9DD   8   8   JSL $848F07       ; Select idle script zero.
81:B9E1   8   8   LDA #$1E
81:B9E3   8   8   STA $34           ; Set the countdown to 30.
81:B9E5   8   8   RTS
```

### 81:B9E6

Leave the jump.

```asm
; Source    M   X   Instruction       Interpretation
81:B9E6   8   8   JSL $848EEA       ; Advance the script.
81:B9EA   8   8   DEC $34           ; Count down once per update.
81:B9EC   8   8   BNE $81:B9F1      ; A nonzero remainder defers selection.
81:B9EE   8   8   JSR $C00F         ; Draw from the jump row.
81:B9F1   8   8   RTS
```

### 81:B9F2

Dispatch breath.

```asm
; Source    M   X   Instruction       Interpretation
81:B9F2   8   8   LDX $03
81:B9F4   8   8   JMP ($B9F7,X)     ; The first word selects an object scan. The fifth selects recovery.
```

### 81:BA01

Reject breath when a matching sculpture is already active.

```asm
; Source    M   X   Instruction       Interpretation
81:BA01   8   8   JSL $84AC9B       ; Face the player before testing any slots.
81:BA05   8   8   STZ $38           ; Suppress ordinary recoil during the scan.
81:BA07   8   8   REP #$30          ; Use word indices to reach the object pool.
81:BA09  16  16   LDX #$1428        ; Start at the first record.
81:BA0C  16  16   SEP #$20          ; Read byte fields while retaining the 16-bit index.
81:BA0E   8  16   LDA $0000,X
81:BA11   8  16   BEQ $81:BA2A      ; Skip empty slots.
81:BA13   8  16   LDA $000A,X
81:BA16   8  16   CMP #$1A
81:BA18   8  16   BNE $81:BA2A      ; Require object ID $1A.
81:BA1A   8  16   LDA $000B,X
81:BA1D   8  16   BEQ $81:BA2A      ; Skip subtype zero.
81:BA1F   8  16   SEP #$10          ; Restore byte indices before the early return.
81:BA21   8   8   STZ $02           ; Force ice without calling the random selector.
81:BA23   8   8   STZ $03           ; Start ice at its entry point on the next dispatch.
81:BA25   8   8   LDA #$01
81:BA27   8   8   STA $38           ; Allow ordinary recoil again.
81:BA29   8   8   RTS
```

### 81:BA2A

Try the next object slot or admit breath.

```asm
; Source    M   X   Instruction       Interpretation
81:BA2A   8  16   REP #$20          ; Switch to a word accumulator for the address arithmetic.
81:BA2C  16  16   TXA
81:BA2D  16  16   CLC
81:BA2E  16  16   ADC #$0040        ; Advance by $40, without modifying the object.
81:BA31  16  16   TAX
81:BA32  16  16   CMP #$1628
81:BA35  16  16   BCC $81:BA0C      ; Continue below $1628. The eight visited addresses end at $15E8.
81:BA37  16  16   SEP #$30          ; Restore byte accumulator and index widths on exhaustion.
81:BA39   8   8   LDA #$01
81:BA3B   8   8   JSL $848F07       ; Request script $01.
81:BA3F   8   8   LDA #$02
81:BA41   8   8   STA $03           ; No matching sculpture was found. Continue breath at offset $02.
81:BA43   8   8   RTS
```

### 81:BA8B

Arm breath recovery.

```asm
; Source    M   X   Instruction       Interpretation
81:BA8B   8   8   JSL $848EEA       ; Advance animation.
81:BA8F   8   8   JSR $BF0C         ; Run the breath effect helper before ticking the phase timer.
81:BA92   8   8   DEC $34           ; Consume one phase tick.
81:BA94   8   8   BNE $81:BAA8      ; A nonzero result stays in this phase.
81:BA96   8   8   LDA #$08
81:BA98   8   8   STA $03           ; Select offset $08.
81:BA9A   8   8   LDA #$1E
81:BA9C   8   8   STA $34           ; Replace the expired phase timer with 30 recovery ticks.
81:BA9E   8   8   LDA #$00
81:BAA0   8   8   JSL $848F07       ; Select idle script zero.
81:BAA4   8   8   LDA #$01
81:BAA6   8   8   STA $38           ; Allow ordinary recoil again.
81:BAA8   8   8   RTS
```

### 81:BAA9

Leave breath.

```asm
; Source    M   X   Instruction       Interpretation
81:BAA9   8   8   JSL $848EEA       ; Advance the script.
81:BAAD   8   8   DEC $34           ; Count down once per update.
81:BAAF   8   8   BNE $81:BAB4      ; A nonzero remainder defers selection.
81:BAB1   8   8   JSR $C00F         ; Draw from the breath row.
81:BAB4   8   8   RTS
```

### 81:BAB5

Dispatch two recoil variants.

```asm
; Source    M   X   Instruction       Interpretation
81:BAB5   8   8   LDX $03
81:BAB7   8   8   JMP ($BABA,X)     ; Offsets zero and two have separate setup. Offsets four and eight share airborne code, six and ten share grounded code.
```

### 81:BAC6

Set ordinary recoil duration.

```asm
; Source    M   X   Instruction       Interpretation
81:BAC6   8   8   LDA #$04
81:BAC8   8   8   STA $03           ; Advance to airborne offset $04.
81:BACA   8   8   LDA #$14
81:BACC   8   8   STA $37           ; Initialize a 20-count timer.
81:BACE   8   8   LDA #$04
81:BAD0   8   8   BRA $81:BADC      ; Join the common setup with script $04.
```

### 81:BAD2

Set extended recoil duration and initialize both variants.

```asm
; Source    M   X   Instruction       Interpretation
81:BAD2   8   8   LDA #$08
81:BAD4   8   8   STA $03           ; Advance to airborne offset $08.
81:BAD6   8   8   LDA #$3C
81:BAD8   8   8   STA $37           ; Initialize a 60-count timer.
81:BADA   8   8   LDA #$0D
81:BADC   8   8   JSL $848F07       ; Select script $0D for extended recoil, or $04 from the ordinary branch.
81:BAE0   8   8   LDA $11
81:BAE2   8   8   ASL A
81:BAE3   8   8   ASL A
81:BAE4   8   8   REP #$20
81:BAE6  16   8   LDA #$0100
81:BAE9  16   8   BCC $81:BAEE      ; Bit 6 clear preserves positive horizontal speed.
81:BAEB  16   8   LDA #$FF00
81:BAEE  16   8   STA $1A           ; Store +$0100 or -$0100.
81:BAF0  16   8   LDA #$0221
81:BAF3  16   8   STA $1C           ; Set the vertical word to $0221.
81:BAF5  16   8   SEP #$20
81:BAF7   8   8   LDA #$40
81:BAF9   8   8   STA $1E           ; Set the vertical increment byte to $40.
81:BAFB   8   8   LDA #$FF
81:BAFD   8   8   STA $2F           ; Write $FF to the movement flag.
81:BAFF   8   8   RTS
```

### 81:BB00

Count down in the air and change substates on support.

```asm
; Source    M   X   Instruction       Interpretation
81:BB00   8   8   JSL $8281E8       ; Apply the airborne update.
81:BB04   8   8   JSL $848EEA       ; Advance the selected animation.
81:BB08   8   8   JSL $8491BE       ; Refresh arena contacts.
81:BB0C   8   8   LDA $2B
81:BB0E   8   8   AND #$04
81:BB10   8   8   BEQ $81:BB23      ; Without bit 2, skip the landing transition.
81:BB12   8   8   INC $03           ; Two increments take $04 to $06 or $08 to $0A.
81:BB14   8   8   INC $03
81:BB16   8   8   REP #$20
81:BB18  16   8   LDA $1A
81:BB1A  16   8   AND #$8000
81:BB1D  16   8   LSR $1A           ; Shift the speed word right.
81:BB1F  16   8   TSB $1A           ; Reinsert bit 15 so negative speed is halved arithmetically.
81:BB21  16   8   SEP #$20
81:BB23   8   8   LDA $37
81:BB25   8   8   BEQ $81:BB29      ; Do not underflow a timer that expired while airborne.
81:BB27   8   8   DEC $37           ; Consume a tick even on the landing update.
81:BB29   8   8   RTS
```

### 81:BB2A

Wait until a grounded update starts with a zero timer.

```asm
; Source    M   X   Instruction       Interpretation
81:BB2A   8   8   JSL $82823E       ; Apply grounded motion before testing the timer.
81:BB2E   8   8   JSL $848EEA       ; Advance animation.
81:BB32   8   8   JSL $8491BE       ; Refresh arena contacts.
81:BB36   8   8   LDA $37
81:BB38   8   8   BNE $81:BB4A      ; Nonzero takes the decrement-only return, even when it falls to zero.
81:BB3A   8   8   STZ $02           ; Erase action $0A. It would otherwise index past the five valid rows.
81:BB3C   8   8   JSR $C00F         ; Draw using row zero, then keep the drawn action.
81:BB3F   8   8   LDA #$00
81:BB41   8   8   JSL $848F07       ; Select script zero after the draw.
81:BB45   8   8   JSL $84AC9B       ; Face the player before returning.
81:BB49   8   8   RTS
```

### 81:BB4A

Finish a timed grounded recoil update.

```asm
; Source    M   X   Instruction       Interpretation
81:BB4A   8   8   DEC $37           ; Decrement and return without drawing on this update.
81:BB4C   8   8   RTS
```

### 81:C00F

Select the next attack using a 5 by 16 byte matrix.

```asm
; Source    M   X   Instruction       Interpretation
81:C00F   8   8   LDA $02           ; Read one of $00, $02, $04, $06 or $08. No bounds check is present.
81:C011   8   8   ASL A
81:C012   8   8   ASL A
81:C013   8   8   ASL A             ; The third shift produces row starts $00, $10, $20, $30 and $40.
81:C014   8   8   STA $0000         ; Save the byte offset in absolute scratch, independent of the actor direct page.
81:C017   8   8   JSL $849086       ; Advance the shared RNG once and receive its low byte in A.
81:C01B   8   8   AND #$0F          ; Reduce the new low byte to an index from zero through fifteen.
81:C01D   8   8   CLC
81:C01E   8   8   ADC $0000         ; Add the saved row with carry cleared. The maximum effective index is $4F.
81:C021   8   8   TAX
81:C022   8   8   LDA $C45B,X       ; Read one action byte from DBR:$C45B..$C4AA. The next byte begins the image-to-box map.
81:C025   8   8   STA $02           ; Store the even byte offset for the next dispatch.
81:C027   8   8   STZ $03           ; Restart the substate even for a repeated attack.
81:C029   8   8   RTS
```

### 84:9086

Compute the byte used by the selector.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8   8   PHP               ; Save flags, including the caller width bits.
84:9087   8   8   REP #$20
84:9089  16   8   LDA $0BA6         ; Load the old little-endian seed as a word.
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6         ; With carry cleared, compute three times the original seed modulo $10000.
84:9091  16   8   XBA               ; XBA exposes the high byte of the product in A. The low byte of the product remains in B, distinct from the new high seed byte.
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; Overwrite only the high byte of the seed with this value.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6         ; Add the old low byte to the new high byte with no incoming carry.
84:909B   8   8   STA $0BA6         ; Store the new low byte modulo 256. This byte remains in A.
84:909E   8   8   PLP               ; Restore the saved status. This caller entered with both widths at eight.
```

### 84:909F

Return to the selector with restored widths.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8   8   RTL               ; RTL returns to the nibble mask at $81:C01B.
```

## Sources

- `MegaEDXCore/Research/mmx1-penguin-rematch.json`
- `docs/bosses/encounters/X1-PenguinRematch.md`
- `XSharp/Engine/Entities/Enemies/Bosses/ChillPenguin/ChillPenguin.cs`
- `XSharp.Tests/ChillPenguinAttackTests.cs`
- `docs/parity/penguin-fight/README.md`
- `XSharp/Engine/RNG.cs`

## Open questions

- The local rematch catalog and the fight write-up label their revisions differently. Use the pinned bytes for addresses. In particular, $81:C019 lies inside the RNG call operand on this image.
- DBR $86 during combat is an assumption supported by initialization and data layout. No live register trace was collected. The opcode for reading $C45B,X does not itself encode the bank.
- The common collision helpers, timing of script markers, and actual player-hit sequences need separate review. The matrix alone does not verify frame-by-frame RNG consumption or XSharp parity. The formula checks did not execute the C# engine.
