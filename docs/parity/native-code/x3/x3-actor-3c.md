# X3 — Stage 06 delayed terrain clear after a Triad Thunder field hit

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Stage $06 placement 14 at (856,948) is the sole type 3 ID $3C entry in the reviewed placement set. Its seven-byte event starts at $3C:E529 with subtype zero. A valid charged Triad Thunder field hit, ID $12, arms a 180-call delay. One point of damage is sufficient. Positive multiples of 16 after decrement produce eleven bursts of six independent effect attempts. On expiry, stage 06 terrain patch 5 clears three columns and two rows before the next dispatch retires the actor. This differs from the X3 stage 07 HangingRock timing and from the separate stage 06 patch 7 access gate. Register widths follow the slot dispatcher and local REP and SEP instructions. The shared class and hit tables use DBR $06, while the map routine explicitly selects $05.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $3C direct page | +$01 | 1 | Lifetime byte, already a word displacement. Offsets zero, two and four select setup, activity and retirement. Six, eight and ten resume activity. | `01:CDF5`, `01:CDF7`, `01:CE11`, `01:CE2B`, `01:CE33`, `01:CE39`, `01:CE7A` |
| Type 3 ID $3C direct page | +$02 | 1 | Action byte. Zero scans weapons and two counts down. The scan does not repeat during the delay. | `01:CE13`, `01:CE42`, `01:CE44`, `01:CE64` |
| Type 3 ID $3C direct page | +$05 | 2 | Integer world X in pixels. Subtract 16 for the terrain anchor and add signed offsets for the effect positions. | `01:CE7F`, `01:CE82`, `01:CE85`, `02:DEE7` |
| Type 3 ID $3C direct page | +$08 | 2 | Integer world Y in pixels. The patch starts eight pixels above this coordinate. | `01:CE88`, `01:CE8B`, `01:CE8E`, `02:DEFD` |
| Type 3 ID $3C direct page | +$0E | 1 | The padded camera test writes $81 inside or zero outside. A zero blocks the weapon scan. It does not suppress the active countdown. | `02:D658`, `02:D65F`, `04:CB82`, `04:CB84` |
| Type 3 ID $3C direct page | +$12 | 1 | Display priority byte. Offset $0C selects a long return, so this actor does not need to submit a visible sprite through this priority handler. | `01:CE0D`, `02:D663`, `02:D669`, `02:D68E` |
| Type 3 ID $3C direct page | +$20 | 2 | Descriptor address $C624 in the ordinary data bank. Both center offsets are zero. The primary half extents are 24 and 16 pixels. | `01:CE21`, `01:CE24`, `04:CBAA` |
| Type 3 ID $3C direct page | +$27 | 1 | The class record supplies five HP. The accepted field column subtracts one, then the response sets bit 7. The actor checks the returned contact and weapon ID instead of waiting for zero HP. | `02:E187`, `04:CB7A`, `04:CF3D`, `04:CF44`, `04:CFA1`, `01:CE55`, `01:CE5C` |
| Type 3 ID $3C direct page | +$28 | 1 | Damage row eight. Its doubled index selects the displacement at $06:E4B5. | `02:E18C`, `04:CEEC`, `04:CEF1`, `04:CEF3` |
| Type 3 ID $3C direct page | +$2F | 1 | Local field lock. Setup clears it. In the scan a nonzero value rejects weapon $12. | `01:CE15`, `04:CB9C`, `04:CB9E` |
| Type 3 ID $3C direct page | +$30 | 1 | Weapon gate. The lifetime-six resume path explicitly clears it before running the active action. | `01:CE2D`, `04:CB7E`, `04:CB80` |
| Type 3 ID $3C direct page | +$34 | 1 | Remaining active countdown calls. On uninterrupted updates the six-call bursts occur at ages 4, 20, 36, 52, 68, 84, 100, 116, 132, 148 and 164 after the contact. Age 180 takes the terrain path. | `01:CE60`, `01:CE67`, `01:CE69`, `01:CE6D`, `01:CE71`, `01:CE75` |
| LoROM data bank $06 | $E3B5 | 5 | Class record at $E28E plus five times ($3C minus one). The two selection bytes are followed by values 1, 5 and 8 at slot offsets $26, $27 and $28. | `01:CE07`, `02:E17F`, `02:E184`, `02:E189`, `02:E18E` |
| LoROM data bank $06 | $E6FF | 38 | Row eight begins at $E4A5 plus $025A. Column $12 is the sole positive ordinary response. Columns $08, $0C, $11, $15 and $1E are zero. The remaining columns carry the special-response bit. The $0F ground bolt cannot substitute for the field. | `04:CEF3`, `04:CEF7`, `04:CF0E`, `04:CF11`, `04:CF3D` |
| WRAM low mirror | $1F2F | 1 | Last weapon ID from the shared overlap path. The assigned actor only inspects it after a nonzero result. | `04:CF03`, `01:CE55`, `01:CE57`, `01:CE5A` |
| LoROM data bank $06 | $C62E | 2 | Signed Y displacements +8 and -15. X displacements are immediate signed bytes -16, 0 and +16. At the authored origin each burst attempts X coordinates 840, 856 and 872 at Y 956 and then 933. | `01:CE9D`, `01:CE9F`, `01:CEBF`, `02:DEDE`, `02:DEF3` |
| WRAM low mirror | $0004 | 2 | First the packed signed displacement pair, then the child parameter $0508. The constructor reads low byte eight and high byte five separately. | `02:DED8`, `02:DEEC`, `02:DF05`, `04:D6C1`, `04:D6C7` |
| WRAM low mirror | $1818 | 1280 | Forty effect slots at stride $20. The constructor claims a free word, sets ID $02 and subtype $05, copies integer coordinates and does not write back a persistent link to this actor. | `02:D85B`, `02:D865`, `02:D869`, `04:D6B9`, `04:D6BE`, `04:D6CA`, `04:D6D5`, `04:D6DB` |
| WRAM low mirror | $002C | 4 | Two absolute coordinate words consumed with direct page zero. At this placement they hold (840,940). | `01:CE85`, `01:CE8E`, `02:C423`, `02:C496`, `02:C49F` |
| LoROM data bank $05 | $E745 | 2 | Stage 06 word displacement $004E relative to $05:E739. It selects the subtable at $05:E787. Ordinal five adds ten bytes. | `02:C418`, `02:C42C`, `02:C42F`, `02:C433` |
| LoROM data bank $05 | $EC0A | 16 | Header one, two seven-byte strip descriptors and a zero terminator. Command $86 selects three cells along X. The Y displacements are zero and sixteen. Both payload displacements are $008A and resolve to the three zero words at $05:EC94. | `02:C433`, `02:C44F`, `02:C475`, `02:C47A`, `02:C47B`, `02:C49C`, `02:C4A5`, `02:C4A8`, `02:C4C2` |
| WRAM bank $7E | $E863 | 1 | Live foreground screen ID at layout row 3 and column 3 with stride 32. The six cell words use $7E:2800 plus the screen displacement and local offsets $148, $14A, $14C, $168, $16A and $16C. These are world map columns 52 through 54 at rows 58 and 59. | `04:BF4F`, `04:BF62`, `04:BF65`, `04:BF6C`, `04:BF6E`, `02:C4C4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FAA7` | `33 FC` | `80` | `80:FC33` | `80:DD24` | Type 3 ID $3C indexes $80:FA2F plus $78. |
| `80:FC34` | `F5 CD 01` | encoded | `01:CDF5` | `80:FC33` | Event entry for the sole matching placement in the reviewed default X3 list. |
| `01:CDFB` | `07 CE` | `01` | `01:CE07` | `01:CDF7` | Lifetime offset $00 selects the handler to initialize. |
| `01:CDFD` | `3E CE` | `01` | `01:CE3E` | `01:CDF7` | Lifetime offset $02 selects the handler to refresh bounds and run the action. |
| `01:CDFF` | `4C CE` | `01` | `01:CE4C` | `01:CDF7` | Lifetime offset $04 selects the handler to release the slot. |
| `01:CE01` | `29 CE` | `01` | `01:CE29` | `01:CDF7` | Lifetime offset $06 selects the handler to resume and reset the weapon gate. |
| `01:CE03` | `31 CE` | `01` | `01:CE31` | `01:CDF7` | Lifetime offset $08 selects the handler to resume without clearing the gate. |
| `01:CE05` | `37 CE` | `01` | `01:CE37` | `01:CDF7` | Lifetime offset $0A selects the handler to resume without clearing the gate. |
| `01:CE08` | `5C E1 02` | encoded | `02:E15C` | `01:CE07` | Common type 3 initializer. Event $3C gives record offset $0127. |
| `01:CE48` | `51 CE` | `01` | `01:CE51` | `01:CE44` | Action $00 scans eligible player weapon slots. |
| `01:CE4A` | `67 CE` | `01` | `01:CE67` | `01:CE44` | Action $02 counts down and never repeats the weapon scan. |
| `01:CE3F` | `36 D6 02` | encoded | `02:D636` | `01:CE3E` | Padded bounds check and optional display submission. |
| `01:CE4D` | `28 D9 02` | encoded | `02:D928` | `01:CE4C` | Retirement clears the occupancy and lifetime word. |
| `01:CE52` | `74 CB 04` | encoded | `04:CB74` | `01:CE51` | Scan with the row and descriptor configured by the initializer. |
| `01:CE72` | `9D CE` | `01` | `01:CE9D` | `01:CE71` | Schedule six requests per burst, 66 attempts across an uninterrupted countdown. |
| `01:CE76` | `7D CE` | `01` | `01:CE7D` | `01:CE75` | Run the terrain-anchor setup on countdown call 180. |
| `01:CE99` | `11 C4 02` | encoded | `02:C411` | `01:CE98` | Stage 06 selector 5 clears the foreground at the actor-relative anchor. |
| `01:CEA6` | `D5 DE 02` | encoded | `02:DED5` | `01:CEA5` | Packed signed X in the low byte and signed Y in the high byte. |
| `01:CEB0` | `D5 DE 02` | encoded | `02:DED5` | `01:CEAF` | Packed signed X in the low byte and signed Y in the high byte. |
| `01:CEBA` | `D5 DE 02` | encoded | `02:DED5` | `01:CEB9` | Packed signed X in the low byte and signed Y in the high byte. |
| `01:CEC6` | `D5 DE 02` | encoded | `02:DED5` | `01:CEC5` | Packed signed X in the low byte and signed Y in the high byte. |
| `01:CED0` | `D5 DE 02` | encoded | `02:DED5` | `01:CECF` | Packed signed X in the low byte and signed Y in the high byte. |
| `01:CEDA` | `D5 DE 02` | encoded | `02:DED5` | `01:CED9` | Packed signed X in the low byte and signed Y in the high byte. |
| `02:D678` | `8E D6` | `02` | `02:D68E` | `02:D669` | Priority $0C uses the seventh word at $02:D66C plus $0C. |
| `02:DF09` | `AE D6 04` | encoded | `04:D6AE` | `02:DF08` | Allocate one effect using the computed integer coordinates. |
| `04:D6B4` | `59 D8 02` | encoded | `02:D859` | `04:D6B3` | Search the shared pool at $1818 with X as the output slot base. |
| `05:E791` | `0A EC` | `05` | `05:EC0A` | `02:C433` | Word at $05:E739 plus stage offset $004E plus twice selector five. The helper reads it in DBR $05. |
| `02:C4B4` | `1B BF 04` | encoded | `04:BF1B` | `02:C4B3` | The stage 06 recipe uses the foreground layout lookup. |
| `04:BF1C` | `2F BF` | `04` | `04:BF2F` | `04:BF1B` | Local foreground resolver called in program bank $04. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Dispatch a type 3 slot through the X3 event table.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20          ; Widen A to snapshot integer coordinates. Both indices are byte-sized on the ordinary slot path.
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save previous X.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save previous Y.
80:DD1A  16   8   SEP #$20          ; Restore byte A.
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the slot flags.
80:DD20   8   8   LDA $0A           ; Read the event ID.
80:DD22   8   8   ASL A             ; Double $3C to get byte offset $78.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Read the word at $80:FAA7 for this ID.
```

### 80:FC33

Call the event in bank $01.

```asm
; Source    M   X   Instruction       Interpretation
80:FC33   8   8   JSL $01CDF5       ; The bridge selects the long target regardless of DBR.
80:FC37   8   8   RTS               ; Return to the slot scan after the long return.
```

### 01:CDF5

Dispatch by lifetime byte offset.

```asm
; Source    M   X   Instruction       Interpretation
01:CDF5   8   8   LDX $01           ; Read the slot lifetime with byte X.
01:CDF7   8   8   JSR ($CDFB,X)     ; Call via one of six two-byte program-bank words. No local bounds check is visible.
01:CDFA   8   8   RTL               ; Return to the bank $80 bridge.
```

### 01:CE07

Initialize a stationary receiver with five HP and damage row eight.

```asm
; Source    M   X   Instruction       Interpretation
01:CE07   8   8   JSL $02E15C       ; Shared setup reads a five-byte class record selected by ID minus one and restores byte registers.
01:CE0B   8   8   LDA #$0C
01:CE0D   8   8   STA $12           ; Priority $0C selects a return-only display handler on the in-bounds path.
01:CE0F   8   8   LDA #$02
01:CE11   8   8   STA $01           ; Set active lifetime $02.
01:CE13   8   8   STZ $02           ; Start with the contact action.
01:CE15   8   8   STZ $2F           ; Zero the local field lock used by the special $12 weapon check.
01:CE17   8   8   STZ $1E           ; Clear the low acceleration byte.
01:CE19   8   8   STZ $1F           ; Clear the high acceleration byte.
01:CE1B   8   8   REP #$20          ; Widen A for the velocity and descriptor stores.
01:CE1D  16   8   STZ $1C           ; Clear vertical velocity.
01:CE1F  16   8   STZ $1A           ; Clear horizontal velocity.
01:CE21  16   8   LDA #$C624
01:CE24  16   8   STA $20           ; Store the in-bank address $C624 as the slot descriptor.
01:CE26  16   8   SEP #$20          ; Restore byte A before returning.
01:CE28   8   8   RTS
```

### 01:CE29

Restore active life and reset the weapon gate.

```asm
; Source    M   X   Instruction       Interpretation
01:CE29   8   8   LDA #$02
01:CE2B   8   8   STA $01           ; Write lifetime $02.
01:CE2D   8   8   STZ $30           ; Clear +$30 without reinitializing HP or the action.
01:CE2F   8   8   BRA $01:CE3E      ; Enter the active path on this same call.
```

### 01:CE31

Restore active life from offset $08.

```asm
; Source    M   X   Instruction       Interpretation
01:CE31   8   8   LDA #$02
01:CE33   8   8   STA $01           ; Write lifetime $02.
01:CE35   8   8   BRA $01:CE3E      ; Continue immediately, retaining the selected action.
```

### 01:CE37

Restore active life from offset $0A.

```asm
; Source    M   X   Instruction       Interpretation
01:CE37   8   8   LDA #$02
01:CE39   8   8   STA $01           ; Write lifetime $02.
01:CE3B   8   8   BRA $01:CE3E      ; Skip the isolated return at $CE3D and run the active handler.
```

### 01:CE3E

Refresh visibility before either action.

```asm
; Source    M   X   Instruction       Interpretation
01:CE3E   8   8   JSL $02D636       ; Refresh +$0E even when the timer is active.
01:CE42   8   8   LDX $02           ; Read the unscaled action offset.
01:CE44   8   8   JSR ($CE48,X)     ; Call through the two-word action table. A hidden actor still executes this dispatch.
01:CE47   8   8   RTS
```

### 01:CE4C

Retire on a later lifetime dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:CE4C   8   8   JSL $02D928       ; The shared service uses REP #$20 and clears slot words +$00, +$02 and +$0E before SEP #$20. This actor calls with byte indices and returns with byte indices.
01:CE50   8   8   RTS
```

### 01:CE51

Arm once on a nonzero hit result with the field ID.

```asm
; Source    M   X   Instruction       Interpretation
01:CE51   8   8   JSL $04CB74       ; Call the weapon scanner before reading the shared hit byte.
01:CE55   8   8   BEQ $01:CE66      ; Zero returns without consulting a potentially stale $1F2F.
01:CE57   8   8   LDA $1F2F         ; Read the ID recorded for the accepted contact.
01:CE5A   8   8   CMP #$12
01:CE5C   8   8   BNE $01:CE66      ; Only $12 proceeds. The charged ground bolts do not meet this comparison.
01:CE5E   8   8   LDA #$B4
01:CE60   8   8   STA $34           ; Seed the timer with $B4, or 180 active countdown calls.
01:CE62   8   8   LDA #$02
01:CE64   8   8   STA $02           ; Select action $02. There is no decrement on the arming call.
01:CE66   8   8   RTS
```

### 01:CE67

Predecrement and submit six effects on positive multiples of sixteen.

```asm
; Source    M   X   Instruction       Interpretation
01:CE67   8   8   DEC $34           ; Decrement once per countdown call regardless of +$0E.
01:CE69   8   8   BEQ $01:CE75      ; Zero transfers to the map change before any periodic effect.
01:CE6B   8   8   LDA $34
01:CE6D   8   8   AND #$0F          ; Test the low nibble of the remaining count.
01:CE6F   8   8   BNE $01:CE74      ; Nonmultiples of sixteen skip the burst.
01:CE71   8   8   JSR $CE9D         ; Remaining values 176 through 16 in steps of 16 give eleven bursts, first on countdown call four and last on call 164.
01:CE74   8   8   RTS
```

### 01:CE75

Clear terrain and queue actor retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:CE75   8   8   JSR $CE7D         ; Apply the terrain recipe while the slot is still active.
01:CE78   8   8   LDA #$04
01:CE7A   8   8   STA $01           ; Select lifetime $04. The slot is released on the next lifetime dispatch.
01:CE7C   8   8   RTS
```

### 01:CE7D

Derive the anchor from the actor's integer position.

```asm
; Source    M   X   Instruction       Interpretation
01:CE7D   8   8   REP #$21          ; Widen A for coordinate arithmetic.
01:CE7F  16   8   LDA $05
01:CE81  16   8   SEC
01:CE82  16   8   SBC #$0010        ; Subtract 16 pixels from X.
01:CE85  16   8   STA $002C         ; Write absolute scratch X, 840 for the authored placement.
01:CE88  16   8   LDA $08
01:CE8A  16   8   SEC
01:CE8B  16   8   SBC #$0008        ; Subtract eight pixels from Y.
01:CE8E  16   8   STA $002E         ; Write absolute scratch Y, 940 for this placement.
01:CE91  16   8   AND #$00FF        ; Zero the accumulator high byte before narrowing.
01:CE94  16   8   SEP #$20
01:CE96   8   8   LDA #$05          ; Select recipe 5 by ordinal.
01:CE98   8   8   JSL $02C411       ; The stage-specific decoder switches to data bank $05 for the recipe.
01:CE9C   8   8   RTS
```

### 01:CE9D

Request two rows of three effects using signed byte displacements.

```asm
; Source    M   X   Instruction       Interpretation
01:CE9D   8   8   LDY #$00          ; Read the first Y offset from table index zero.
01:CE9F   8   8   LDA $C62E,Y       ; DBR $06 gives $08, or eight pixels down.
01:CEA2   8   8   XBA               ; Put the Y byte in the hidden high accumulator before loading the low X byte.
01:CEA3   8   8   LDA #$F0
01:CEA5   8   8   JSL $02DED5       ; First row at X minus sixteen.
01:CEA9   8   8   LDA $C62E,Y
01:CEAC   8   8   XBA
01:CEAD   8   8   LDA #$00
01:CEAF   8   8   JSL $02DED5       ; First row at the original X.
01:CEB3   8   8   LDA $C62E,Y
01:CEB6   8   8   XBA
01:CEB7   8   8   LDA #$10
01:CEB9   8   8   JSL $02DED5       ; First row at X plus sixteen.
01:CEBD   8   8   LDY #$01          ; Switch to the second displacement.
01:CEBF   8   8   LDA $C62E,Y       ; Read $F1, or fifteen pixels up.
01:CEC2   8   8   XBA
01:CEC3   8   8   LDA #$F0
01:CEC5   8   8   JSL $02DED5       ; Second row at X minus sixteen.
01:CEC9   8   8   LDA $C62E,Y
01:CECC   8   8   XBA
01:CECD   8   8   LDA #$00
01:CECF   8   8   JSL $02DED5       ; Second row at the original X.
01:CED3   8   8   LDA $C62E,Y
01:CED6   8   8   XBA
01:CED7   8   8   LDA #$10
01:CED9   8   8   JSL $02DED5       ; Second row at X plus sixteen. No per-call success test suppresses the next attempt.
01:CEDD   8   8   RTS
```

### 02:D636

Compute the padded camera gate without retiring the actor.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20          ; Widen A for modular coordinate differences.
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract the camera X word.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020        ; Add 32 before the unsigned comparison.
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject relative X outside -32 through 287.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Subtract camera Y.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020        ; Apply the same bias.
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept relative Y from -32 through 255.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Outside the window clear +$0E and return to the action dispatcher.
02:D65A   8   8   RTL
```

### 02:D65B

An in-bounds receiver selects priority $0C.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; Narrow A before the flag store.
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81 to the active display byte.
02:D661   8   8   SEP #$30          ; Use byte indices.
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; The nonnegative priority $0C bypasses the fallback.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; The selected word targets a bare long return.
```

### 02:D68E

Return without queuing a sprite.

```asm
; Source    M   X   Instruction       Interpretation
02:D68E   8   8   RTL               ; The actor still runs its action on return.
```

### 04:CB74

Verify field-specific gates in the common weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Keep A byte-sized and widen the indices.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Strip HP bit 7 before checking eligibility.
04:CB7C   8  16   BEQ $04:CBBF      ; Zero HP bypasses the scan.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; A nonzero +$30 suppresses contact.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; The out-of-bounds flag suppresses contact before the timer is armed.
04:CB86   8  16   LDX #$10D8        ; Start the candidate list at $10D8.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Empty candidates advance to the next slot.
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip candidates with a nonzero +$30.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2      ; Weapon $12 takes the special path.
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3      ; Require this actor's +$2F to be zero, as set by $01:CE15.
04:CBA0   8  16   BRA $04:CBAA      ; Enter the geometric test directly.
```

### 04:CBAA

Test geometry before the shared damage lookup.

```asm
; Source    M   X   Instruction       Interpretation
04:CBAA   8  16   JSL $04CC5C       ; Enter the descriptor intersection routine with word X.
04:CBAE   8  16   BCC $04:CBB3      ; A miss advances to the next candidate.
04:CBB0   8  16   JMP $CEDC         ; An overlap selects the contact response.
```

### 04:CBB3

Advance by one weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21          ; Use word A and clear carry.
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Add $40 to the candidate base.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318        ; Upper bound $1318 is exclusive.
04:CBBD  16  16   BCC $04:CB89      ; Continue through nine possible candidates.
```

### 04:CBBF

Supply a zero result when the scan fails.

```asm
; Source    M   X   Instruction       Interpretation
04:CBBF  16  16   SEP #$30          ; Restore byte widths. The exhausted loop arrives with word A and early rejections arrive with byte A.
04:CBC1   8   8   LDA #$00          ; This zero is the condition tested at $01:CE55.
04:CBC3   8   8   RTL
```

### 04:CEDC

Resolve the actor's damage row and store the weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33           ; Clear the receiver scratch byte.
04:CEDE   8  16   REP #$20
04:CEE0  16  16   STX $1F30         ; Save the matching weapon slot base.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF        ; Keep the low byte of the candidate ID.
04:CEE9  16  16   STA $0000         ; Save its zero-extended column index.
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF        ; Keep the low byte of the receiver row.
04:CEF1  16  16   ASL A             ; Double row 8 for a byte displacement of $10.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; At $06:E4B5, read the relative row offset $025A.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add the weapon column. For $12 the combined offset is $026C.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20
04:CEFD   8  16   STZ $0005         ; Clear the response scratch byte.
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Publish the matching ID to $1F2F before the receiver checks it.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004         ; Initialize the result byte to one.
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA
04:CF0E   8  16   LDA $E4A5,Y       ; Column $12 reads one at $06:E711. The positive branch proceeds through $04:CF22 to the HP subtraction.
```

### 04:CF11

Choose the ordinary damage branch for column $12.

```asm
; Source    M   X   Instruction       Interpretation
04:CF11   8  16   BPL $04:CF22      ; A nonnegative byte takes the arithmetic path. High-bit responses use a separate dispatch.
```

### 04:CF38

One point of damage suffices to arm the timer without requiring defeat.

```asm
; Source    M   X   Instruction       Interpretation
04:CF38   8  16   LDA $27           ; For the $12 field, keep the normal response byte one and read remaining HP.
04:CF3A   8  16   AND #$7F
04:CF3C   8  16   SEC
04:CF3D   8  16   SBC $E4A5,Y       ; Subtract one for the field hit from the masked HP.
04:CF40   8  16   BMI $04:CF5C      ; A negative result takes the lethal branch.
04:CF42   8  16   BEQ $04:CF5C      ; An exact zero does so too.
04:CF44   8  16   STA $27           ; An initial five HP becomes four here.
```

### 04:CF9F

Set HP bit 7 on the processed field hit.

```asm
; Source    M   X   Instruction       Interpretation
04:CF9F   8  16   LDA #$80          ; A surviving $12 hit skips the $04, $17 and $0E branches at $04:CF6A and reaches this shared path.
04:CFA1   8  16   TSB $27           ; Set bit 7 of the remaining HP. On the first accepted field hit the raw byte is now $84.
```

### 04:CFDB

Return the actual hit result to the arming test.

```asm
; Source    M   X   Instruction       Interpretation
04:CFDB  16  16   SEP #$30          ; Restore byte registers. The response byte and auxiliary flags were stacked before the impact-position call.
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2      ; Zero secondary flag skips setting overflow.
04:CFE0   8   8   SEP #$40
04:CFE2   8   8   PLA               ; Pull the primary result last so the caller can test Z immediately.
04:CFE3   8   8   RTL
```

### 02:E17F

Resolve initial statistics from the five-byte record for ID $3C.

```asm
; Source    M   X   Instruction       Interpretation
02:E17F   8  16   LDA $E290,X       ; X holds 5 times (ID minus 1), namely $0127. The third, fourth and fifth record bytes supply the contact value, HP and damage row.
02:E182   8  16   STA $26           ; Store the third record byte, one.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Store the initial HP, five.
02:E189   8  16   LDA $E292,X       ; Read row $08 from $06:E3B9.
02:E18C   8  16   STA $28           ; Store damage row eight.
02:E18E   8  16   LDA $E28E,X       ; Read the class record's first selector. Common setup returns through SEP #$30 at $02:E1A9.
02:E191   8  16   STA $16           ; Store the first byte of the class record.
02:E193   8  16   LDA $E28F,X       ; Read the second byte.
```

### 02:DED5

Turn each packed signed offset into a request at a world position.

```asm
; Source    M   X   Instruction       Interpretation
02:DED5   8   8   PHP               ; Save the caller's byte widths.
02:DED6   8   8   REP #$20          ; Widen A to read both bytes together.
02:DED8  16   8   STA $0004         ; Save the packed pair.
02:DEDB  16   8   AND #$00FF
02:DEDE  16   8   BIT #$0080
02:DEE1  16   8   BEQ $02:DEE6      ; A clear sign bit keeps X nonnegative.
02:DEE3  16   8   ORA #$FF00        ; Extend X bit 7 to the high byte.
02:DEE6  16   8   CLC
02:DEE7  16   8   ADC $05           ; Add integer slot X.
02:DEE9  16   8   STA $0000         ; Store request X.
02:DEEC  16   8   LDA $0004
02:DEEF  16   8   XBA               ; Swap bytes to select Y.
02:DEF0  16   8   AND #$00FF
02:DEF3  16   8   BIT #$0080
02:DEF6  16   8   BEQ $02:DEFB      ; A clear sign bit keeps Y nonnegative.
02:DEF8  16   8   ORA #$FF00        ; Extend Y to a signed word.
02:DEFB  16   8   CLC
02:DEFC  16   8   CLC
02:DEFD  16   8   ADC $08           ; Add integer slot Y.
02:DEFF  16   8   STA $0002         ; Store request Y.
02:DF02  16   8   LDA #$0508
02:DF05  16   8   STA $0004         ; Store the packed parameter $0508 for the child helper.
02:DF08  16   8   JSL $04D6AE       ; Request an effect slot. Failure rejoins here without a second attempt.
02:DF0C  16   8   SEP #$20
02:DF0E   8   8   LDA #$23
02:DF10   8   8   JSL $018000       ; The follow-up helper preserves the caller's index registers.
02:DF14   8   8   PLP               ; Restore the caller's status.
```

### 02:DF15

Return to the six-call sequence.

```asm
; Source    M   X   Instruction       Interpretation
02:DF15   8   8   RTL               ; Byte widths are restored at each of these calls.
```

### 04:D6AE

Claim an independent effect slot with no persistent owner link.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AE  16   8   PHP               ; Save the word A and byte index settings used by this caller.
04:D6AF  16   8   REP #$10          ; Widen X and Y for the slot base.
04:D6B1  16  16   SEP #$20
04:D6B3   8  16   JSL $02D859       ; Probe the short-slot pool.
04:D6B7   8  16   BNE $04:D6DE      ; Failure skips all writes.
04:D6B9   8  16   INC $0000,X       ; Claim the free slot.
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Set effect ID $02.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X       ; Store $08 at child +$16.
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X       ; Store $05 at child +$0B.
04:D6CD   8  16   STZ $0018,X       ; Clear child +$18.
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X       ; Store integer X.
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Store integer Y.
04:D6DE  16  16   PLP               ; Restore entry widths. A successful request arrived at PLP with word A, a failed one with byte A.
```

### 04:D6DF

Return to the offset helper.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF  16   8   RTL               ; The $02:DF08 caller resumes with word A and byte indices.
```

### 02:D859

Bound each request by the available pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30          ; Widen A and indices for the free-word check.
02:D85B  16  16   LDX #$1818        ; First base is $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; A zero word reaches the successful return.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by $20 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Exclude $1D18, giving 40 potential effect slots.
02:D86C  16  16   BCC $02:D85E      ; Continue through the last candidate at $1CF8.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Return one when exhausted.
02:D872   8  16   RTL
```

### 02:D8C1

Report successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z. X remains a word for the constructor.
02:D8C3   8  16   RTL
```

### 02:C411

Resolve the stage 06 foreground recipe reached by selector five.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP               ; Preserve caller flags.
02:C412   8   8   SEP #$30
02:C414   8   8   XBA
02:C415   8   8   LDA #$00
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double selector five to index word offset $0A.
02:C419   8   8   TAY
02:C41A   8   8   PHD               ; Preserve the slot direct page and data bank.
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Select DBR $05 for the directory and recipe.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Use direct page zero to address absolute anchor scratch.
02:C424   8   8   REP #$31          ; Widen A and indices and clear carry.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF        ; Keep the stage byte.
02:C42C  16  16   ASL A             ; Double six to select directory offset $0C.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Word $004E at $05:E745 plus $0A yields offset $0058.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Load pointer $EC0A from $05:E791.
02:C436  16  16   STA $20           ; Set the in-bank recipe pointer.
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2         ; Initialize the foreground pass.
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE         ; Store the foreground metadata word.
02:C444  16  16   LDX #$0000
02:C447  16  16   LDA ($20)
02:C449  16  16   BNE $02:C44E      ; Selector five has a nonempty header.
02:C44B  16  16   JMP $C4EB         ; An empty entry would return immediately.
```

### 02:C44E

Read two seven-byte horizontal strips from the same clearing recipe.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A
02:C44F  16  16   BCS $02:C460      ; Header bit zero is set. Keep the zero foreground bias.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2         ; Only the alternate branch selects the second layer.
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE         ; Alternate metadata store.
02:C45D  16  16   LDX #$7E00
02:C460  16  16   STX $28           ; Store layer bias zero for this actor.
02:C462  16  16   LDY #$0001        ; Skip the one-byte header.
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6         ; Reset the pending strip state.
02:C46A  16  16   STZ $1FE4         ; Reset its accepted-cell count.
02:C46D  16  16   LDX #$0020
02:C470  16  16   STZ $1FEA         ; Zero selects the X coordinate for horizontal progression.
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F        ; Retain the low seven bits of the strip command.
02:C478  16  16   BEQ $02:C4EB      ; A zero command at $05:EC19 ends this recipe.
02:C47A  16  16   LSR A             ; Both $86 commands give a count of three.
02:C47B  16  16   BCC $02:C486      ; Carry is clear, retaining horizontal orientation.
02:C47D  16  16   LDX #$0001
02:C480  16  16   INC $1FEA         ; Two increments would select Y for a vertical strip.
02:C483  16  16   INC $1FEA
02:C486  16  16   STX $08           ; Store the selected stride.
02:C488  16  16   STA $0A           ; Store three cells remaining.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Store command flags under mask $81.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C           ; The signed X displacement is zero for both rows.
02:C498  16  16   STA $00           ; Use the same starting X, 840 pixels.
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E           ; The Y displacements are zero and sixteen.
02:C4A1  16  16   STA $02           ; Store row Y, 940 or 956 pixels.
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; Add relative displacement $008A to $EC0A for either strip.
02:C4AA  16  16   STA $24           ; The source is $05:EC94 in both cases.
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY               ; Save the next descriptor offset.
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; Skip the alternate lookup unless the layer bias is nonzero.
02:C4B3  16  16   JSL $04BF1B       ; Resolve a foreground coordinate.
02:C4B7  16  16   BRA $02:C4BD      ; Join the per-cell store.
```

### 02:C4BD

Clear six foreground map words before requesting visible updates.

```asm
; Source    M   X   Instruction       Interpretation
02:C4BD  16  16   PLY               ; Restore the next descriptor index.
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; Add the zero foreground bias.
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read one zero word.
02:C4C4  16  16   STA $7E2800,X     ; Store into the live foreground map before the visibility test.
02:C4C8  16  16   JSR $C4EF         ; Perform per-cell update bookkeeping.
02:C4CB  16  16   INC $24           ; Advance the payload pointer by two consecutive byte increments.
02:C4CD  16  16   INC $24
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Select coordinate zero, X.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010        ; Step by sixteen pixels.
02:C4D9  16  16   STA $00,X         ; Save the next column.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A           ; Decrement the cell count.
02:C4DE  16  16   BNE $02:C4AE      ; Repeat for the other cells.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8      ; Skip submission if no eligible cell was counted.
02:C4E5  16  16   JSR $C55A         ; Invoke the strip update helper.
02:C4E8  16  16   JMP $C467         ; Return to the descriptor loop.
```

### 02:C4EB

Finish the terrain operation.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore the previous data bank.
02:C4EC  16  16   PLD               ; Restore the slot direct page.
02:C4ED  16  16   PLP               ; Restore the caller's widths.
```

### 02:C4EE

Return to the arming actor.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; Resume after $01:CE98 in byte mode.
```

### 04:BF1B

Use the foreground screen map.

```asm
; Source    M   X   Instruction       Interpretation
04:BF1B  16  16   JSR $BF2F         ; Call the coordinate resolver in the same bank.
04:BF1E  16  16   RTL
```

### 04:BF2F

Resolve the six addresses without assuming a runtime screen value.

```asm
; Source    M   X   Instruction       Interpretation
04:BF2F  16  16   LDA #$E800
04:BF32  16  16   STA $10           ; Set the layout pointer low word.
04:BF34  16  16   LDA #$007E
04:BF37  16  16   STA $12           ; Complete the pointer to $7E:E800.
04:BF39  16  16   LDA $02
04:BF3B  16  16   AND #$00F0        ; Mask to the row within a 256-pixel screen.
04:BF3E  16  16   ASL A
04:BF3F  16  16   STA $04           ; Twice this value yields a row displacement in bytes.
04:BF41  16  16   LDA $00
04:BF43  16  16   AND #$00FF
04:BF46  16  16   LSR A
04:BF47  16  16   LSR A
04:BF48  16  16   LSR A
04:BF49  16  16   AND #$FFFE        ; Compute twice the local column.
04:BF4C  16  16   CLC
04:BF4D  16  16   ADC $04
04:BF4F  16  16   STA $06           ; Combine the two displacements.
04:BF51  16  16   LDA $00
04:BF53  16  16   XBA
04:BF54  16  16   AND #$001F        ; Keep the low five screen-column bits.
04:BF57  16  16   STA $04           ; Save screen column three for this placement.
04:BF59  16  16   LDA $02
04:BF5B  16  16   AND #$1F00        ; Select the screen-row bits.
04:BF5E  16  16   LSR A
04:BF5F  16  16   LSR A
04:BF60  16  16   LSR A
04:BF61  16  16   CLC
04:BF62  16  16   ADC $04           ; Add the column after multiplying the screen row by 32.
04:BF64  16  16   TAY
04:BF65  16  16   LDA [$10],Y       ; Read the active layout word at $7E:E863 for this placement.
04:BF67  16  16   AND #$00FF        ; Keep the screen ID byte only.
04:BF6A  16  16   TAY
04:BF6B  16  16   XBA
04:BF6C  16  16   ASL A             ; Shift the screen ID left by nine overall for $200 bytes per screen.
04:BF6D  16  16   CLC
04:BF6E  16  16   ADC $06           ; Add the within-screen displacement.
04:BF70  16  16   TAX               ; Return the map byte offset in X and A.
04:BF71  16  16   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/06.xlevel`
- `docs/levels/native-stage-variants.md`
- `docs/parity/native-code/x3/x3-actor-wall-cancer.md`
- `docs/enemies/native/review/X3-HangingRock.md`
- `XSharp.Enemies.X3/Enemies/Functional/HangingRock.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp/Engine/Entities/Weapons/X3TriadThunderWeapon.cs`

## Open questions

- The packaged entity at the event origin is an original_object with ID 60. Roster.cs registers HangingRock for ID $34. Shared row eight and the same weapon field do not establish an ID $3C binding. No canonical enemy name or alternate runtime binding was assumed.
- These are static dispatches and CPU writes. The camera and hit prerequisites, active layout byte, actual effect allocations, possible external lifetime changes, visible terrain refresh and passage through the cleared area were not measured in play. The lifetime resume variants are verified destinations, without a claim that every one executes.
- The six requests in each burst reuse Y as their signed-offset index. The slot search does not modify Y and the follow-up call preserves it. Pool exhaustion reduces successful allocations without changing the timer. No exact frame parity is claimed.
