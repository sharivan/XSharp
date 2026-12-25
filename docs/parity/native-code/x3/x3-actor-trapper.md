# X3 — Trapper alarm geometry, linked lights and contact selection

Static X3 USA, SHA1 B226F7EC59283B05C1E276E2F433893F45027CAC. Type 3 ID $3D selects the sensor through $00:FAA9. Its three light roles all use effect $2D. The nearby 3000-update store in the alarm receipt belongs to a separate ID $40 dispatch. The fifteen packaged streams contain nine $3D markers. Stage $05 has two row-1 sensors at (608,2648) and (848,2648), row 2 at (1584,2120) and row 0 at (2464,1336). Stage $0C has five row-0 sensors at Y=1352, from X=1536 through 2048 by 128. None sets bit 7. The only type 3 ID $40 marker found is stage $09 at (2592,544), parameter zero. Placements are distinct from the three sampled controller traces. For inverted sensors the detection table and discharge XOR accept the same stationary heading only at scan angles 15 and 17 before the final recenter. The body can route contact to the vehicle slot after aiming at player coordinates. ROM tables use the X3 data bank $06 convention. Scheduler and allocator widths are shown at their respective callers.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Trapper direct page | +$01 | 1 | Main state byte offset. Initialization 0, processing 2, retirement 4. | `05:BDBF`, `05:BDDB`, `05:BE1A`, `05:BE71` |
| Trapper direct page | +$02 | 1 | Action offset into ten words. $10 emits segments and $12 waits closed. | `05:BE3E`, `05:BE4D`, `05:BE81`, `05:BF75`, `05:BF8D` |
| Trapper direct page | +$03 | 1 | Resume offset for the shared wait. Alarm completion writes zero. | `05:BDDF`, `05:BF77`, `05:BF8B` |
| Trapper direct page | +$0B | 1 | Bit 7 inverts the sensor. Bits 0 through 6 select rows 0, 1 or 2 on the supported placements. | `05:BDE1`, `05:BF55`, `05:C077`, `05:C099`, `05:C0B2`, `05:C0D8` |
| Trapper direct page | +$0E | 1 | Submission byte. A zero value starts retirement before aiming. | `05:BE3A`, `04:CB3A` |
| Trapper direct page | +$20 | 2 | Descriptor address in DB $06. Ordinary $C638 is restored immediately after the discharge call. | `05:BDF2`, `05:C0F7`, `05:C104`, `04:CC5D` |
| Trapper direct page | +$26 | 1 | Base contact power 1 before other response logic. | `02:E182`, `04:CD6E`, `04:CEC5` |
| Trapper direct page | +$27 | 1 | Initial health 5. Zero blocks the contact dispatcher. | `02:E187`, `04:CB33` |
| Trapper direct page | +$28 | 1 | Receiver index $0C, separate from the contact geometry. | `02:E18C` |
| Trapper direct page | +$34 | 1 | Countdown in body updates. Starts at 30 and closes for 150 after discharge. | `05:BE0A`, `05:BF71`, `05:BF7D`, `05:BF9C` |
| Trapper direct page | +$35 | 1 | Angles 14 through 18. The last segment samples the old heading before the contact resets to 16. | `05:BE06`, `05:C01D`, `05:BF6D`, `05:C073`, `05:C0E4` |
| Trapper direct page | +$36 | 1 | Zero-based visual row at emission, one-based count during the same update's contact test. | `05:BE7D`, `05:C022`, `05:BF5A`, `05:C0E8` |
| Trapper direct page | +$37 | 1 | Expected code on detection, then measured and possibly XOR-adjusted code on discharge. | `05:C075`, `05:C084`, `05:C0D6`, `05:C0E0`, `05:C0E2` |
| Trapper direct page | +$38 | 1 | Detection enabled while nonzero. Independent of the current sector timer. | `05:BE02`, `05:BE44`, `05:BF69`, `05:BF89` |
| Effect $2D | +$03 | 1 | Initialization role. Scanner 0, segment 2, endpoint 4. | `05:BFC3`, `05:C015`, `05:C057`, `01:FB77` |
| Effect $2D | +$1B | 1 | Saved scan angle for the two detached roles. | `05:C01F`, `05:C061` |
| Effect $2D | +$1C | 1 | The segment's pre-increment row. | `05:C024` |
| Effect $2D | +$1E | 2 | Scanner parent pointer. A raw word from TDC indexes the body using the low RAM mirror. | `05:BFE9`, `05:BFEA`, `01:FC5A`, `01:FC7A` |
| Effect pool | $1818 | 1280 | Forty records of 32 bytes, ending before $1D18. | `02:D85B`, `02:D865`, `02:D869` |
| Data bank $06 | $E3BA | 5 | Record for ID $3D. Bytes $9B, $C6, 1, 5 and $0C map to selector, resource lookup key, contact, health and receiver. | `02:E172`, `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| Data bank $06 | $C638 | 10 | Ordinary descriptor pair. Both five-byte records start with signed center (0,-1) and half extents (11,7). The geometric helper reads only bytes 0 through 3 of the selected descriptor. | `05:BDF2`, `05:C104`, `04:CC9C`, `04:CCA7`, `04:CD24` |
| Data bank $06 | $C642 | 16 | Eight local descriptor pointers. Only indices 0 through 6 are needed by the 8-step maximum. The last word points to $C698 with radius 136, beyond the supported sequences. | `05:C0F0`, `05:C0F4` |
| Data bank $06 | $C652 | 80 | Eight ten-byte pairs with zero offsets and equal half extents 24 through 136 by 16. Steps 1 and 2 share 24. Last radii for the three placements are 120, 88 and 56. | `05:C0F4`, `04:CC9C`, `04:CCA7` |
| Data bank $06 | $C6A2 | 4 | Signed scanner Y words of +55 and -55 pixels. | `05:BFD5`, `05:BFE3` |
| Data bank $06 | $C6A6 | 3 | Terminal step bytes 8, 6 and 4 for low placement indices 0, 1 and 2. | `05:BF5E` |
| Data bank $06 | $C6A9 | 3 | Half-ranges 128, 96 and 64 pixels. Native axis tests are unsigned comparisons after a word bias. | `05:C09E`, `05:C0A8`, `02:DAB1`, `02:DAD0` |
| Data bank $06 | $C6AC | 5 | Detection codes 2, 1, 0, 31, 30 in inverted scan order. At fixed heading only 1 and 31 also pass the XOR beam test. After recentering any inverted final step instead needs direction 30. | `05:C081`, `05:C0DE`, `05:BF6D` |
| Data bank $06 | $B42C | 64 | Eight groups of eight direction codes. Index bits 5 and 4 encode signs, bit 3 is the axis swap and 0 through 4 index the slope. | `04:D340`, `04:D355`, `04:D369`, `04:D38F` |
| Low RAM mirror | $0A60 | 1 | Nonzero redirects the contact test to vehicle geometry. | `04:CB48`, `04:CB4B` |
| Low RAM mirror | $0A62 | 1 | The player response increments this byte. When nonzero, dispatch takes the vehicle branch. | `04:CB43`, `04:CD77` |
| Low RAM mirror | $0CF8 | 1 | Vehicle gate checked before overlap and incremented on response. | `04:CB5E`, `04:CE93` |
| Low RAM mirror | $0CEF | 1 | Vehicle health. The path masks bit 7 before subtraction. | `04:CEBF`, `04:CEC7`, `04:CECC` |
| WRAM bank $7F | $CDA4 | 2 | The 3000-count field initialized by ID $40 parameter zero, outside the $3D state table. | `05:C13D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FAA9` | `38 FC` | `00` | `00:FC38` | `00:DD24` | Type $3D through $FA2F plus $7A. |
| `00:FAAF` | `47 FC` | `00` | `00:FC47` | `00:DD24` | Type $40 through the same directory. |
| `05:C10F` | `1B C1` | `05` | `05:C11B` | `05:C10B` | State zero of the other body. |
| `05:C134` | `38 C1` | `05` | `05:C138` | `05:C130` | Parameter zero selects the separate timer. |
| `05:BDC5` | `D1 BD` | `05` | `05:BDD1` | `05:BDC1` | Trapper state 0. |
| `05:BDC7` | `32 BE` | `05` | `05:BE32` | `05:BDC1` | Trapper state 2. |
| `05:BDC9` | `98 BE` | `05` | `05:BE98` | `05:BDC1` | Trapper state 4. |
| `05:BE94` | `52 BF` | `05` | `05:BF52` | `05:BE4F` | Action $10 discharges. |
| `05:BE96` | `7D BF` | `05` | `05:BF7D` | `05:BE4F` | Action $12 waits. |
| `00:F581` | `86 F6` | `00` | `00:F686` | `00:DB1B` | Effect $2D in the separate effect pool. |
| `01:FB6D` | `73 FB` | `01` | `01:FB73` | `01:FB69` | Light setup. |
| `01:FB6F` | `47 FC` | `01` | `01:FC47` | `01:FB69` | Light updates. |
| `01:FB7D` | `83 FB` | `01` | `01:FB83` | `01:FB79` | Scanner role. |
| `01:FB7F` | `A4 FB` | `01` | `01:FBA4` | `01:FB79` | Segment role. |
| `01:FB81` | `F0 FB` | `01` | `01:FBF0` | `01:FB79` | Endpoint role. |
| `01:FC4D` | `58 FC` | `01` | `01:FC58` | `01:FC49` | Scanner parent checks. |
| `06:C642` | `52 C6` | `06` | `06:C652` | `05:C0F4` | Half extent 24 for steps 1 and 2. |
| `06:C644` | `5C C6` | `06` | `06:C65C` | `05:C0F4` | Half extent 40 for step 3. |
| `06:C646` | `66 C6` | `06` | `06:C666` | `05:C0F4` | Half extent 56 for step 4. |
| `06:C648` | `70 C6` | `06` | `06:C670` | `05:C0F4` | Half extent 72 for step 5. |
| `06:C64A` | `7A C6` | `06` | `06:C67A` | `05:C0F4` | Half extent 88 for step 6. |
| `06:C64C` | `84 C6` | `06` | `06:C684` | `05:C0F4` | Half extent 104 for step 7. |
| `06:C64E` | `8E C6` | `06` | `06:C68E` | `05:C0F4` | Half extent 120 for step 8. |
| `06:C650` | `98 C6` | `06` | `06:C698` | `05:C0F4` | Spare radius 136 outside these placements. |
| `00:FC39` | `BF BD 05` | encoded | `05:BDBF` | `00:FC38` | Sensor entry. |
| `00:FC48` | `09 C1 05` | encoded | `05:C109` | `00:FC47` | Different timer owner. |
| `00:F687` | `67 FB 01` | encoded | `01:FB67` | `00:F686` | Light controller. |
| `05:BDD2` | `5C E1 02` | encoded | `02:E15C` | `05:BDD1` | Load body defaults. |
| `05:BE0D` | `A4 BF` | `05` | `05:BFA4` | `05:BE0C` | Mandatory scanner. |
| `05:BE49` | `73 C0` | `05` | `05:C073` | `05:BE48` | Angle and range gate. |
| `05:BE63` | `31 CB 04` | encoded | `04:CB31` | `05:BE62` | Normal body contact. |
| `05:BE75` | `36 C0` | `05` | `05:C036` | `05:BE74` | Independent endpoint. |
| `05:BF53` | `F4 BF` | `05` | `05:BFF4` | `05:BF52` | One segment attempt. |
| `05:BF7A` | `D2 C0` | `05` | `05:C0D2` | `05:BF79` | Contact follows recentering. |
| `05:BFA7` | `59 D8 02` | encoded | `02:D859` | `05:BFA6` | Scanner allocation. |
| `05:BFF7` | `59 D8 02` | encoded | `02:D859` | `05:BFF6` | Segment allocation. |
| `05:C039` | `59 D8 02` | encoded | `02:D859` | `05:C038` | Endpoint allocation. |
| `05:C087` | `08 D3 04` | encoded | `04:D308` | `05:C086` | Detection heading. |
| `05:C092` | `99 C0` | `05` | `05:C099` | `05:C091` | Facing and distance. |
| `05:C0A3` | `99 DA 02` | encoded | `02:DA99` | `05:C0A2` | Check X. |
| `05:C0AD` | `B8 DA 02` | encoded | `02:DAB8` | `05:C0AC` | Check Y. |
| `05:C0D3` | `08 D3 04` | encoded | `04:D308` | `05:C0D2` | Measure again. |
| `05:C0FC` | `31 CB 04` | encoded | `04:CB31` | `05:C0FB` | Beam contact. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Player geometry. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Vehicle geometry. |
| `05:BE84` | `A1 BE` | `05` | `05:BEA1` | `05:BE4F` | Starting wait. |
| `05:BE86` | `AE BE` | `05` | `05:BEAE` | `05:BE4F` | Increase scan angle. |
| `05:BE88` | `7D BF` | `05` | `05:BF7D` | `05:BE4F` | Hold at the first extreme. |
| `05:BE8A` | `D0 BE` | `05` | `05:BED0` | `05:BE4F` | Return toward center. |
| `05:BE8C` | `F2 BE` | `05` | `05:BEF2` | `05:BE4F` | Decrease scan angle. |
| `05:BE8E` | `7D BF` | `05` | `05:BF7D` | `05:BE4F` | Hold at the opposite extreme. |
| `05:BE90` | `14 BF` | `05` | `05:BF14` | `05:BE4F` | Return from the second extreme. |
| `05:BE92` | `3B BF` | `05` | `05:BF3B` | `05:BE4F` | Complete a sweep without a hit. |
| `05:BDCB` | `1F BE` | `05` | `05:BE1F` | `05:BDC1` | Another resume state restores main state 2 and branches to $BE32. |
| `05:BDCD` | `25 BE` | `05` | `05:BE25` | `05:BDC1` | Another resume state restores main state 2 and branches to $BE32. |
| `05:BDCF` | `2B BE` | `05` | `05:BE2B` | `05:BDC1` | Another resume state restores main state 2 and branches to $BE32. |
| `05:BE9D` | `17 D9 02` | encoded | `02:D917` | `05:BE9C` | Retirement rearms the source under either branch. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | Player overlap response. |
| `04:CB6D` | `8F CE` | `04` | `04:CE8F` | `04:CB6C` | Vehicle overlap response. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC6

Anchor the normal body pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC6  16   8   SEP #$30          ; The initial $0D18 load and TCD leave A wide. Normalize both widths before the active test. Later iterations can also arrive with word X.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip an inactive body.
00:DCCC   8   8   JSR $DD10         ; Dispatch the slot addressed by D.
```

### 00:DD1A

Index the body directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DD1A  16   8   SEP #$20          ; The normal $DD10 path copied both position words with M=16. SEP restores byte A. A separate direct call can already have byte A.
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear bit 7 of the submission byte.
00:DD20   8   8   LDA $0A           ; Double the type ID for the local pointer list.
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; $3D and $40 lead to distinct wrappers in bank zero.
```

### 00:FC38

Body call for $3D.

```asm
; Source    M   X   Instruction       Interpretation
00:FC38   8   8   JSL $05BDBF       ; Call Trapper's own main-state dispatch.
00:FC3C   8   8   RTS               ; Ordinary return is shown with byte indexes. The retirement exit can leave X wide and RTS is width-independent.
```

### 00:FC47

Identify the separate owner of the timer in the prior receipt.

```asm
; Source    M   X   Instruction       Interpretation
00:FC47   8   8   JSL $05C109       ; This is the $40 entry from the same body table.
```

### 05:C109

Follow only the adjacent timer's dispatch provenance.

```asm
; Source    M   X   Instruction       Interpretation
05:C109   8   8   LDX $01           ; Load this other actor's main state.
05:C10B   8   8   JSR ($C10F,X)     ; Offset zero enters its initializer.
05:C10E   8   8   RTL
```

### 05:C11B

Connect the separate initializer to its parameter dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:C11B   8   8   JSL $02E15C       ; Initialize this body with its own type record. The helper returns with byte widths.
05:C11F   8   8   LDA #$0C
05:C121   8   8   STA $12           ; Assign category $0C to the other body.
05:C123   8   8   LDA #$02
05:C125   8   8   STA $01           ; Select main state 2.
05:C127   8   8   STZ $02           ; Clear the local action.
05:C129   8   8   JSR $C2A5         ; The local helper ends with SEP #$30 at $05:C2B5 and RTS at $05:C2B7 before the parameter lookup.
```

### 05:C12C

Select the timer using the other actor parameter.

```asm
; Source    M   X   Instruction       Interpretation
05:C12C   8   8   LDA $0B           ; Use the other actor's parameter.
05:C12E   8   8   ASL A             ; Two bytes per local entry.
05:C12F   8   8   TAX
05:C130   8   8   JSR ($C134,X)     ; The zero parameter reaches $C138.
05:C133   8   8   RTS
```

### 05:C138

Locate the 3000-count write.

```asm
; Source    M   X   Instruction       Interpretation
05:C138   8   8   REP #$20
05:C13A  16   8   LDA #$0BB8        ; Load 3000 as a word.
05:C13D  16   8   STA $7FCDA4       ; Initialize $7F:CDA4 under ID $40. This is separate from Trapper's local counters.
```

### 05:BDBF

Trapper body state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:BDBF   8   8   LDX $01           ; The main state is already an even offset.
05:BDC1   8   8   JSR ($BDC5,X)     ; Six words precede the initializer.
05:BDC4   8   8   RTL               ; After retirement, X can still be wide. The RTL has no width-dependent operand.
```

### 05:BDD1

Install the receiver and require a scanner child.

```asm
; Source    M   X   Instruction       Interpretation
05:BDD1   8   8   JSL $02E15C       ; Initialize from the five-byte type record and return in byte mode.
05:BDD5   8   8   LDA #$06
05:BDD7   8   8   STA $12           ; Choose category 6.
05:BDD9   8   8   LDA #$02
05:BDDB   8   8   STA $01           ; Enter active state 2.
05:BDDD   8   8   STZ $02           ; Start action zero.
05:BDDF   8   8   STZ $03           ; Clear the resume action.
05:BDE1   8   8   LDA $0B
05:BDE3   8   8   BPL $05:BDE9      ; The sign bit of the placement chooses vertical inversion.
05:BDE5   8   8   LDA #$80
05:BDE7   8   8   TSB $11           ; Set bit 7 of the flags.
05:BDE9   8   8   LDA $11
05:BDEB   8   8   STA $10           ; Keep the flags for the next active pass.
05:BDED   8   8   REP #$20
05:BDEF  16   8   LDA #$C638
05:BDF2  16   8   STA $20           ; Assign the regular descriptor at DB:$C638.
05:BDF4  16   8   STZ $1A           ; Clear horizontal velocity.
05:BDF6  16   8   STZ $1C           ; Clear vertical velocity.
05:BDF8  16   8   SEP #$20
05:BDFA   8   8   STZ $1F
05:BDFC   8   8   STZ $1E
05:BDFE   8   8   STZ $2F
05:BE00   8   8   LDA #$01
05:BE02   8   8   STA $38           ; Enable aiming.
05:BE04   8   8   LDA #$10
05:BE06   8   8   STA $35           ; Start at angle 16.
05:BE08   8   8   LDA #$1E
05:BE0A   8   8   STA $34           ; Set the first wait to 30 updates.
05:BE0C   8   8   JSR $BFA4         ; The linked scanner must allocate.
05:BE0F   8   8   BNE $05:BE18      ; Failure selects retirement.
05:BE11   8   8   LDA #$01
05:BE13   8   8   JSL $04B967       ; Initialize script 1 only on success.
05:BE17   8   8   RTS
```

### 05:BE18

Scanner failure.

```asm
; Source    M   X   Instruction       Interpretation
05:BE18   8   8   LDA #$04
05:BE1A   8   8   STA $01           ; Choose main state 4.
05:BE1C   8   8   STA $02           ; Copy 4 into the action byte too.
05:BE1E   8   8   RTS
```

### 02:E15C

Resolve the physical body record for type $3D.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30
02:E160  16  16   LDA $0A           ; Read the type and discard the adjacent parameter.
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A             ; Convert to a zero-based index.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Four times the index plus its saved value gives a five-byte stride.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX               ; For $3D, X is $012C.
02:E173  16  16   STZ $1A
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Select active state.
02:E17F   8  16   LDA $E290,X
02:E182   8  16   STA $26           ; Copy contact power 1 from $06:E3BC.
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Copy initial health 5.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Copy receiver code $0C.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Copy the leading record byte $9B.
02:E193   8  16   LDA $E28F,X       ; Use the second byte $C6 as a zero-extended lookup key.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X     ; Read the mapped byte in bank $7F.
02:E19F   8  16   STA $18           ; Store the first mapped value.
02:E1A1   8  16   LDA $7F8300,X     ; Use the same index for the second map.
02:E1A5   8  16   STA $11           ; Seed actor flags before placement inversion.
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Return with byte accumulator and indexes.
02:E1AB   8   8   RTL
```

### 05:BE1F

Resume the active controller.

```asm
; Source    M   X   Instruction       Interpretation
05:BE1F   8   8   LDA #$02          ; Restore state two and jump to the ordinary visibility and activation tests.
05:BE21   8   8   STA $01
05:BE23   8   8   BRA $05:BE32
```

### 05:BE25

Resume the active controller.

```asm
; Source    M   X   Instruction       Interpretation
05:BE25   8   8   LDA #$02          ; Restore state two and jump to the ordinary visibility and activation tests.
05:BE27   8   8   STA $01
05:BE29   8   8   BRA $05:BE32
```

### 05:BE2B

Resume the active controller.

```asm
; Source    M   X   Instruction       Interpretation
05:BE2B   8   8   LDA #$02          ; Restore state two and jump to the ordinary visibility and activation tests.
05:BE2D   8   8   STA $01
05:BE2F   8   8   BRA $05:BE32
```

### 05:BE32

Order detection, discharge, weapon reception and ordinary contact.

```asm
; Source    M   X   Instruction       Interpretation
05:BE32   8   8   LDA $10
05:BE34   8   8   TSB $11           ; Merge the saved flags.
05:BE36   8   8   JSL $02D636       ; Submit against the camera margin.
05:BE3A   8   8   LDA $0E
05:BE3C   8   8   BEQ $05:BE6B      ; Zero submission suppresses all action processing.
05:BE3E   8   8   LDA $02
05:BE40   8   8   CMP #$10
05:BE42   8   8   BEQ $05:BE4D      ; An existing discharge goes straight to action dispatch.
05:BE44   8   8   LDA $38
05:BE46   8   8   BEQ $05:BE4D      ; A closed sensor also skips detection.
05:BE48   8   8   JSR $C073         ; Check angle before range.
05:BE4B   8   8   BNE $05:BE74      ; A match skips the action timer and all ordinary collision calls this update.
05:BE4D   8   8   LDX $02
05:BE4F   8   8   JSR ($BE84,X)     ; Action $10 enters the segment and beam check.
05:BE52   8   8   JSL $04CB74       ; Weapon reception runs after any temporary beam descriptor was restored.
05:BE56   8   8   BEQ $05:BE5E      ; A zero result continues to the normal tick.
05:BE58   8   8   BMI $05:BE67      ; A negative result retires the body.
05:BE5A   8   8   LDA #$0E
05:BE5C   8   8   TRB $11           ; Clear flag bits 1 through 3 on the positive path.
05:BE5E   8   8   JSL $04B94A       ; Advance the body animation.
05:BE62   8   8   JSL $04CB31       ; Check contact again using the ordinary body geometry.
05:BE66   8   8   RTS
```

### 05:BE67

Negative receiver result.

```asm
; Source    M   X   Instruction       Interpretation
05:BE67   8   8   STZ $02           ; Set the action to zero before retirement.
05:BE69   8   8   BRA $05:BE6F      ; Join the state-4 store.
```

### 05:BE6B

Camera rejection and common exit.

```asm
; Source    M   X   Instruction       Interpretation
05:BE6B   8   8   LDA #$02
05:BE6D   8   8   STA $02           ; A camera rejection stores action 2.
05:BE6F   8   8   LDA #$04
05:BE71   8   8   STA $01           ; Schedule main state 4.
05:BE73   8   8   RTS
```

### 05:BE74

Latch detection independently of endpoint availability.

```asm
; Source    M   X   Instruction       Interpretation
05:BE74   8   8   JSR $C036         ; Try the endpoint without testing its return value.
05:BE77   8   8   LDA #$2E
05:BE79   8   8   JSL $01802B       ; Issue the alarm request through the existing service.
05:BE7D   8   8   STZ $36           ; Restart the discharge count at zero.
05:BE7F   8   8   LDA #$10
05:BE81   8   8   STA $02           ; Select action $10 for the next update.
05:BE83   8   8   RTS
```

### 05:BE98

Retire regardless of action byte.

```asm
; Source    M   X   Instruction       Interpretation
05:BE98   8   8   LDA $02
05:BE9A   8   8   BNE $05:BE9C      ; The taken target and fallthrough are both $BE9C. Actions 0, 2 and 4 reach the same call.
05:BE9C   8   8   JSL $02D917       ; Rearm the source and clear the actor.
```

### 05:BEA0

Match the rearm helper's exit widths.

```asm
; Source    M   X   Instruction       Interpretation
05:BEA0   8  16   RTS               ; The shared routine returns byte A and word indexes on this path.
```

### 05:BF52

Sample the segment before the count and the contact after it.

```asm
; Source    M   X   Instruction       Interpretation
05:BF52   8   8   JSR $BFF4         ; Try a segment even on the final step.
05:BF55   8   8   LDA $0B
05:BF57   8   8   AND #$7F          ; Remove the inversion flag for the duration lookup.
05:BF59   8   8   TAY
05:BF5A   8   8   INC $36           ; Increment on every step even if allocation failed.
05:BF5C   8   8   LDA $36
05:BF5E   8   8   CMP $C6A6,Y       ; The three ordinary thresholds are 8, 6 and 4.
05:BF61   8   8   BNE $05:BF79      ; Nonterminal steps keep the old angle for contact.
05:BF63   8   8   LDA #$00
05:BF65   8   8   JSL $04B967       ; Start the closed script.
05:BF69   8   8   STZ $38           ; Disable detection.
05:BF6B   8   8   LDA #$10
05:BF6D   8   8   STA $35           ; Restore center before the final contact test.
05:BF6F   8   8   LDA #$96
05:BF71   8   8   STA $34           ; Load the 150-update cooldown.
05:BF73   8   8   LDA #$12
05:BF75   8   8   STA $02           ; Select shared wait action $12.
05:BF77   8   8   STZ $03           ; Resume action zero on expiry.
05:BF79   8   8   JSR $C0D2         ; Check the player bearing with the updated angle.
05:BF7C   8   8   RTS
```

### 05:BF7D

Waking the shared wait action.

```asm
; Source    M   X   Instruction       Interpretation
05:BF7D   8   8   DEC $34           ; Decrement once per scheduled action.
05:BF7F   8   8   BNE $05:BF99      ; Keep waiting if still nonzero.
05:BF81   8   8   LDA #$01
05:BF83   8   8   JSL $04B967       ; Select the open script.
05:BF87   8   8   LDA #$01
05:BF89   8   8   STA $38           ; Re-enable detection.
05:BF8B   8   8   LDA $03
05:BF8D   8   8   STA $02           ; Restore the saved action.
05:BF8F   8   8   BEQ $05:BF9A      ; An alarm closure resumes at zero.
05:BF91   8   8   CMP #$06
05:BF93   8   8   BEQ $05:BF9F      ; An outer turn resumes at 6.
05:BF95   8   8   CMP #$0C
05:BF97   8   8   BEQ $05:BF9F      ; The other outer turn resumes at $0C.
05:BF99   8   8   RTS
```

### 05:BF9A

Center restart.

```asm
; Source    M   X   Instruction       Interpretation
05:BF9A   8   8   LDA #$1E
05:BF9C   8   8   STA $34           ; Wait 30 updates before the first step. Detection is already enabled.
05:BF9E   8   8   RTS
```

### 05:BF9F

Resume an outer turn.

```asm
; Source    M   X   Instruction       Interpretation
05:BF9F   8   8   LDA #$0B
05:BFA1   8   8   STA $34           ; The turn reload is 11 updates.
05:BFA3   8   8   RTS
```

### 05:BFA4

Request the mandatory scanner.

```asm
; Source    M   X   Instruction       Interpretation
05:BFA4   8   8   REP #$10          ; A byte accumulator and word indexes enter the search.
05:BFA6   8  16   JSL $02D859       ; Use the effect pool, not another body slot.
```

### 02:D859

Verify physical effect allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30          ; Use a word for the availability test.
02:D85B  16  16   LDX #$1818        ; First effect is $1818.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; Both status and main state must be zero.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Step by 32 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Exclude $1D18, leaving forty candidates.
02:D86C  16  16   BCC $02:D85E      ; Continue while the unsigned address is below the bound.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Return 1 on failure with X still wide.
02:D872   8  16   RTL
```

### 02:D8C1

Return the available slot address.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and restore byte A. X remains 16-bit.
02:D8C3   8  16   RTL
```

### 05:BFAA

Link only the scanner to its body.

```asm
; Source    M   X   Instruction       Interpretation
05:BFAA   8  16   BNE $05:BFF1      ; On failure return nonzero via $BFF1.
05:BFAC   8  16   INC $0000,X       ; Mark the free slot active.
05:BFAF   8  16   LDA #$2D
05:BFB1   8  16   STA $000A,X       ; All three light roles have effect ID $2D.
05:BFB4   8  16   LDA $18
05:BFB6   8  16   STA $0018,X       ; Copy the first mapped resource.
05:BFB9   8  16   LDA $16
05:BFBB   8  16   STA $0016,X       ; Copy the parent's selector.
05:BFBE   8  16   LDA $11
05:BFC0   8  16   STA $0011,X       ; Copy the parent's flags.
05:BFC3   8  16   STZ $0003,X       ; Role zero is the persistent scanner.
05:BFC6   8  16   LDY #$0000
05:BFC9   8  16   LDA $0B
05:BFCB   8  16   STA $000B,X       ; Retain both placement and inversion.
05:BFCE   8  16   REP #$20
05:BFD0  16  16   BPL $05:BFD6      ; Test N from the byte parameter despite widening A.
05:BFD2  16  16   LDA #$0002
05:BFD5  16  16   TAY               ; The inverted scanner uses the second signed word.
05:BFD6  16  16   TYA
05:BFD7  16  16   AND #$00FF
05:BFDA  16  16   TAY
05:BFDB  16  16   LDA $05
05:BFDD  16  16   STA $0005,X       ; Copy integer X only.
05:BFE0  16  16   LDA $08
05:BFE2  16  16   CLC
05:BFE3  16  16   ADC $C6A2,Y       ; Select +55 or -55 pixels relative to the sensor's Y.
05:BFE6  16  16   STA $0008,X       ; Write integer Y without initializing fractions.
05:BFE9  16  16   TDC               ; Fetch the entire parent direct-page address.
05:BFEA  16  16   STA $001E,X       ; Store its word at child +$1E.
05:BFED  16  16   SEP #$30
05:BFEF   8   8   LDA #$00          ; Signal success by loading zero.
05:BFF1   8   8   SEP #$10          ; On failure X is still wide. On success X is already narrow. SEP returns byte indexes in both cases.
05:BFF3   8   8   RTS
```

### 05:BFF4

Allocate a segment.

```asm
; Source    M   X   Instruction       Interpretation
05:BFF4   8   8   REP #$10
05:BFF6   8  16   JSL $02D859       ; The same search returns word X and a zero flag.
```

### 05:BFFA

Snapshot the row and heading for an independent segment.

```asm
; Source    M   X   Instruction       Interpretation
05:BFFA   8  16   BNE $05:C033      ; No slot skips the writes without aborting the alarm.
05:BFFC   8  16   INC $0000,X       ; Occupy this effect record.
05:BFFF   8  16   LDA #$2D
05:C001   8  16   STA $000A,X       ; Assign ID $2D.
05:C004   8  16   LDA $18
05:C006   8  16   STA $0018,X
05:C009   8  16   LDA $16
05:C00B   8  16   STA $0016,X
05:C00E   8  16   LDA $11
05:C010   8  16   STA $0011,X       ; Copy the emitter flags.
05:C013   8  16   LDA #$02
05:C015   8  16   STA $0003,X       ; Role 2 is one segment.
05:C018   8  16   LDA $0B
05:C01A   8  16   STA $000B,X       ; Copy the placement.
05:C01D   8  16   LDA $35
05:C01F   8  16   STA $001B,X       ; Store the angle before any recenter.
05:C022   8  16   LDA $36
05:C024   8  16   STA $001C,X       ; Store the count before its increment. This is the zero-based row.
05:C027   8  16   REP #$20
05:C029  16  16   LDA $05
05:C02B  16  16   STA $0005,X       ; Copy integer X.
05:C02E  16  16   LDA $08
05:C030  16  16   STA $0008,X       ; Copy integer Y. No parent pointer is written.
05:C033  16  16   SEP #$30          ; Success enters with word A and failure with byte A. SEP makes both A and indexes bytes in either case.
05:C035   8   8   RTS
```

### 05:C036

Allocate the alarm endpoint.

```asm
; Source    M   X   Instruction       Interpretation
05:C036   8   8   REP #$10
05:C038   8  16   JSL $02D859       ; Use the effect search with word indexes.
```

### 05:C03C

Snapshot the independent endpoint.

```asm
; Source    M   X   Instruction       Interpretation
05:C03C   8  16   BNE $05:C070      ; On failure return to the unconditional alarm path.
05:C03E   8  16   INC $0000,X       ; Activate the selected slot.
05:C041   8  16   LDA #$2D
05:C043   8  16   STA $000A,X       ; Assign effect $2D.
05:C046   8  16   LDA $18
05:C048   8  16   STA $0018,X
05:C04B   8  16   LDA $16
05:C04D   8  16   STA $0016,X
05:C050   8  16   LDA $11
05:C052   8  16   STA $0011,X       ; Copy the flags.
05:C055   8  16   LDA #$04
05:C057   8  16   STA $0003,X       ; Role 4 selects the endpoint.
05:C05A   8  16   LDA $0B
05:C05C   8  16   STA $000B,X       ; Copy the parameter.
05:C05F   8  16   LDA $35
05:C061   8  16   STA $001B,X       ; Snapshot the angle but no row or parent link.
05:C064   8  16   REP #$20
05:C066  16  16   LDA $05
05:C068  16  16   STA $0005,X       ; Copy integer X.
05:C06B  16  16   LDA $08
05:C06D  16  16   STA $0008,X       ; Copy integer Y.
05:C070  16  16   SEP #$30          ; Success enters with word A and failure with byte A. Both exits force byte A and indexes.
05:C072   8   8   RTS
```

### 00:DB0D

Confirm the distinct effect directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DB0D  16   8   SEP #$30          ; After the $1818 word load or word-sized stride and TCD, restore byte A and indexes before testing the effect.
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip inactive records.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear bit 7 of the visibility field.
00:DB17   8   8   LDA $0A           ; Double the effect ID, independent of its role.
00:DB19   8   8   ASL A
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; $2D selects the word at $F581.
```

### 00:F686

Light effect wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:F686   8   8   JSL $01FB67       ; Long call to the light controller in bank 1.
00:F68A   8   8   RTS
```

### 01:FB67

Main light state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:FB67   8   8   LDX $01
01:FB69   8   8   JSR ($FB6D,X)     ; Select initialization, update or retirement.
01:FB6C   8   8   RTL
```

### 01:FB73

Decode the body-provided role.

```asm
; Source    M   X   Instruction       Interpretation
01:FB73   8   8   LDA #$02
01:FB75   8   8   STA $01           ; Advance to state two.
01:FB77   8   8   LDX $03           ; The role is a pre-scaled byte offset.
01:FB79   8   8   JSR ($FB7D,X)     ; The three words select scanner, segment or endpoint.
01:FB7C   8   8   RTS
```

### 01:FC47

Active effect dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:FC47   8   8   LDX $02
01:FC49   8   8   JSR ($FC4D,X)     ; Use the update role in +$02.
01:FC4C   8   8   RTS
```

### 01:FC58

Check the scanner's raw parent link.

```asm
; Source    M   X   Instruction       Interpretation
01:FC58   8   8   REP #$10
01:FC5A   8  16   LDX $1E           ; Load the saved slot address as word X.
01:FC5C   8  16   LDA $0000,X
01:FC5F   8  16   BEQ $01:FC8A      ; A zero parent status forces retirement.
01:FC61   8  16   LDA $0001,X
01:FC64   8  16   SEP #$10
01:FC66   8   8   CMP #$04
01:FC68   8   8   BEQ $01:FC8A      ; Parent main state 4 also retires the child. There is no type check here.
01:FC6A   8   8   JSR $FCB5         ; Update the script from the parent's action.
01:FC6D   8   8   LDA $09CC
01:FC70   8   8   AND #$01
01:FC72   8   8   BEQ $01:FC78      ; Skip camera submission on even counter values.
01:FC74   8   8   JSL $02D636       ; Submit on the odd pass.
01:FC78   8   8   REP #$10
01:FC7A   8  16   LDX $1E           ; Reload the parent link after the call.
01:FC7C   8  16   LDA $0002,X
01:FC7F   8  16   SEP #$10
01:FC81   8   8   CMP #$0E
01:FC83   8   8   BEQ $01:FC89      ; Freeze the animation tick for parent action $0E.
01:FC85   8   8   JSL $04B94A       ; Otherwise advance the scanner.
01:FC89   8   8   RTS
```

### 01:FC8A

Schedule scanner retirement.

```asm
; Source    M   X   Instruction       Interpretation
01:FC8A   8  16   SEP #$10          ; An absent parent arrives with word X. A retiring parent arrives with byte X. Normalize both paths.
01:FC8C   8   8   LDA #$04
01:FC8E   8   8   STA $01           ; Select main state 4.
01:FC90   8   8   STA $02           ; Mirror it into the action byte.
01:FC92   8   8   RTS
```

### 05:C073

Compute the required detection direction.

```asm
; Source    M   X   Instruction       Interpretation
05:C073   8   8   LDA $35
05:C075   8   8   STA $37           ; Default to the current scan angle.
05:C077   8   8   LDA $0B
05:C079   8   8   BPL $05:C086      ; Nonnegative placement keeps the ordinary target code.
05:C07B   8   8   LDA $35
05:C07D   8   8   SEC
05:C07E   8   8   SBC #$0E          ; Index the five inverted values by scan angle minus 14.
05:C080   8   8   TAY
05:C081   8   8   LDA $C6AC,Y       ; Codes for angles 14 through 18 are 2, 1, 0, 31 and 30.
05:C084   8   8   STA $37           ; Replace the expected code before aiming.
05:C086   8   8   JSL $04D308       ; Compute the current player direction.
05:C08A   8   8   CMP $37
05:C08C   8   8   BEQ $05:C091      ; Only a matching direction reaches the range checks.
05:C08E   8   8   LDA #$00          ; Return zero on a mismatch.
05:C090   8   8   RTS
```

### 05:C091

Invert the rejection result for the caller.

```asm
; Source    M   X   Instruction       Interpretation
05:C091   8   8   JSR $C099         ; Test the placement's two distances and facing.
05:C094   8   8   BNE $05:C08E      ; A nonzero rejection becomes a detection miss.
05:C096   8   8   LDA #$01          ; Return one only for an eligible target.
05:C098   8   8   RTS
```

### 05:C099

Apply two half-open distance gates and the ordinary side test.

```asm
; Source    M   X   Instruction       Interpretation
05:C099   8   8   LDA $0B
05:C09B   8   8   AND #$7F          ; Mask off only the orientation bit.
05:C09D   8   8   TAX
05:C09E   8   8   LDA $C6A9,X       ; Read an unsigned half-range from the three supported rows.
05:C0A1   8   8   TAY
05:C0A2   8   8   JSL $02DA99       ; Reject X outside [-R,R).
05:C0A6   8   8   BCS $05:C0CD      ; Carry set is rejection.
05:C0A8   8   8   LDA $C6A9,X       ; Reload the same range for Y.
05:C0AB   8   8   TAY
05:C0AC   8   8   JSL $02DAB8       ; Use the same biased word comparison on Y.
05:C0B0   8   8   BCS $05:C0CD      ; The upper Y endpoint is also excluded.
05:C0B2   8   8   LDA $0B
05:C0B4   8   8   REP #$20
05:C0B6  16   8   BMI $05:C0C1      ; BMI still sees the parameter sign after REP.
05:C0B8  16   8   LDA $08
05:C0BA  16   8   CMP $09E0         ; Compare sensor Y against player Y within the admitted range.
05:C0BD  16   8   BPL $05:C0CD      ; For ordinary orientation reject a player above or level with the sensor.
05:C0BF  16   8   BRA $05:C0C8      ; Positive downward separation passes.
```

### 05:C0C1

Apply the inverted side test.

```asm
; Source    M   X   Instruction       Interpretation
05:C0C1  16   8   LDA $08
05:C0C3  16   8   CMP $09E0         ; Compare the same Y words.
05:C0C6  16   8   BMI $05:C0CD      ; Inversion rejects only the player below the sensor. Equal Y passes this test, subject to angle.
05:C0C8  16   8   SEP #$20
05:C0CA   8   8   LDA #$00          ; Return zero for accepted range.
05:C0CC   8   8   RTS
```

### 05:C0CD

Return range rejection.

```asm
; Source    M   X   Instruction       Interpretation
05:C0CD   8   8   SEP #$20          ; Both byte and word branches restore byte A.
05:C0CF   8   8   LDA #$01          ; Return one.
05:C0D1   8   8   RTS
```

### 02:DA99

Resolve the horizontal range comparison.

```asm
; Source    M   X   Instruction       Interpretation
02:DA99   8   8   PHP               ; Save caller status including the byte widths.
02:DA9A   8   8   REP #$20
02:DA9C  16   8   TYA
02:DA9D  16   8   AND #$00FF        ; Use only Y's low byte.
02:DAA0  16   8   STA $0000         ; Stage radius R.
02:DAA3  16   8   ASL A
02:DAA4  16   8   STA $0002         ; Stage diameter 2R.
02:DAA7  16   8   LDA $09DD
02:DAAA  16   8   SEC
02:DAAB  16   8   SBC $05           ; Player X minus emitter X as a wrapping word.
02:DAAD  16   8   CLC
02:DAAE  16   8   ADC $0000         ; Bias by R after clearing carry.
02:DAB1  16   8   CMP $0002         ; Unsigned comparison against 2R.
02:DAB4  16   8   BCS $02:DAD8      ; Equality is already outside.
02:DAB6  16   8   BRA $02:DAD5      ; Return clear for inside.
```

### 02:DAB8

Resolve the vertical range comparison.

```asm
; Source    M   X   Instruction       Interpretation
02:DAB8   8   8   PHP               ; Save status for either return.
02:DAB9   8   8   REP #$20
02:DABB  16   8   TYA
02:DABC  16   8   AND #$00FF
02:DABF  16   8   STA $0000         ; Stage R.
02:DAC2  16   8   ASL A
02:DAC3  16   8   STA $0002         ; Stage 2R.
02:DAC6  16   8   LDA $09E0
02:DAC9  16   8   SEC
02:DACA  16   8   SBC $08           ; Player Y minus emitter Y.
02:DACC  16   8   CLC
02:DACD  16   8   ADC $0000         ; Add the same positive bias.
02:DAD0  16   8   CMP $0002
02:DAD3  16   8   BCS $02:DAD8      ; Reject when the unsigned word is at least 2R.
```

### 02:DAD5

Restore caller status on acceptance.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD5  16   8   PLP               ; PLP restores M and X before setting carry explicitly.
```

### 02:DAD6

Return inside.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Clear carry after PLP.
02:DAD7   8   8   RTL
```

### 02:DAD8

Restore caller status on rejection.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; Return to the caller's byte widths.
```

### 02:DAD9

Return outside.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Force carry set.
02:DADA   8   8   RTL
```

### 04:D308

Form the integer aim inputs.

```asm
; Source    M   X   Instruction       Interpretation
04:D308   8   8   PHP               ; Preserve caller status.
04:D309   8   8   REP #$20
04:D30B  16   8   LDA $05
04:D30D  16   8   STA $0000         ; Emitter integer X at absolute $0000.
04:D310  16   8   LDA $08
04:D312  16   8   STA $0002         ; Emitter Y at $0002.
04:D315  16   8   LDA $09DD
04:D318  16   8   STA $0004         ; Player X at $0004.
04:D31B  16   8   LDA $09E0
04:D31E  16   8   STA $0006         ; Player Y at $0006.
04:D321  16   8   BRA $04:D326      ; Enter the common selector with word A.
```

### 04:D326

Derive the integer selector that both angle checks consume.

```asm
; Source    M   X   Instruction       Interpretation
04:D326  16   8   SEP #$10          ; Use byte indexes with word arithmetic.
04:D328  16   8   PHD               ; Preserve the emitter direct page.
04:D329  16   8   LDA #$0000
04:D32C  16   8   TCD               ; Set D to zero for the coordinate scratch words.
04:D32D  16   8   LDX #$00
04:D32F  16   8   LDA $04
04:D331  16   8   SEC
04:D332  16   8   SBC $00           ; Compute target X minus source X modulo 65536.
04:D334  16   8   STA $08
04:D336  16   8   BPL $04:D344      ; N clear keeps the nonnegative word.
04:D338  16   8   EOR #$FFFF
04:D33B  16   8   INC A
04:D33C  16   8   STA $08           ; Store the two's-complement magnitude.
04:D33E  16   8   TXA
04:D33F  16   8   CLC
04:D340  16   8   ADC #$0020        ; Negative horizontal displacement contributes 32.
04:D343  16   8   TAX
04:D344  16   8   LDA $02
04:D346  16   8   SEC
04:D347  16   8   SBC $06           ; Reverse the Y subtraction, source minus target.
04:D349  16   8   STA $0A
04:D34B  16   8   BPL $04:D359      ; Keep nonnegative values.
04:D34D  16   8   EOR #$FFFF
04:D350  16   8   INC A
04:D351  16   8   STA $0A           ; Store the negated vertical magnitude.
04:D353  16   8   TXA
04:D354  16   8   CLC
04:D355  16   8   ADC #$0010        ; Negative Y difference contributes 16.
04:D358  16   8   TAX
04:D359  16   8   LDA $0A
04:D35B  16   8   CMP $08
04:D35D  16   8   BCS $04:D36D      ; Keep vertical major on equality.
04:D35F  16   8   PHA
04:D360  16   8   LDA $08
04:D362  16   8   STA $0A           ; Swap magnitudes if horizontal is larger.
04:D364  16   8   PLA
04:D365  16   8   STA $08           ; Keep the minor axis in $08.
04:D367  16   8   TXA
04:D368  16   8   CLC
04:D369  16   8   ADC #$0008        ; A horizontal major contributes 8.
04:D36C  16   8   TAX
04:D36D  16   8   LDA $08
04:D36F  16   8   ASL A
04:D370  16   8   ASL A
04:D371  16   8   ASL A
04:D372  16   8   STA $08           ; Save eight times minor as a word.
04:D374  16   8   LDA $0A
04:D376  16   8   ASL A
04:D377  16   8   STA $0C           ; Increment is twice major.
04:D379  16   8   LDY #$04          ; Allow at most four index increments.
04:D37B  16   8   LDA $0A
04:D37D  16   8   CMP $08
04:D37F  16   8   BCS $04:D38C      ; Stop when the current odd multiple of major reaches eight times minor.
04:D381  16   8   LDA $0A
04:D383  16   8   CLC
04:D384  16   8   ADC $0C
04:D386  16   8   STA $0A           ; Test the next multiple using word wrap.
04:D388  16   8   INX               ; Increment the selector in this octant.
04:D389  16   8   DEY
04:D38A  16   8   BNE $04:D37B      ; Stop after four attempts.
04:D38C  16   8   PLD               ; Restore the original actor direct page.
04:D38D  16   8   SEP #$20
04:D38F   8   8   LDA $B42C,X       ; Read one of the 64 octant bytes. NativeAim32 uses this ordering.
04:D392   8   8   PLP               ; Restore caller status, so the caller explicitly compares A.
```

### 04:D393

Return the direction code.

```asm
; Source    M   X   Instruction       Interpretation
04:D393   8   8   RTL               ; Both Trapper callers enter with byte registers.
```

### 05:C0D2

Check discharge bearing and temporarily substitute a square.

```asm
; Source    M   X   Instruction       Interpretation
05:C0D2   8   8   JSL $04D308       ; Use the player's current direction again regardless of the eventual collision target.
05:C0D6   8   8   STA $37           ; Save that direction.
05:C0D8   8   8   LDA $0B
05:C0DA   8   8   BPL $05:C0E2      ; Ordinary emitters use the code unchanged.
05:C0DC   8   8   LDA $37
05:C0DE   8   8   EOR #$0E          ; Inversion transforms the measured code with XOR $0E, distinct from the detection table.
05:C0E0   8   8   STA $37           ; For scan angles 14..18, accepted inverted codes are 0, 1, 30, 31 and 28.
05:C0E2   8   8   LDA $37
05:C0E4   8   8   CMP $35
05:C0E6   8   8   BNE $05:C108      ; A mismatch skips the temporary descriptor and contact routine.
05:C0E8   8   8   LDA $36           ; Load the incremented discharge step.
05:C0EA   8   8   DEC A
05:C0EB   8   8   DEC A
05:C0EC   8   8   BPL $05:C0F0      ; Keep step minus two if its byte sign is clear.
05:C0EE   8   8   LDA #$00          ; Clamp the first step to index zero.
05:C0F0   8   8   ASL A             ; Double the index for word pointers.
05:C0F1   8   8   TAY
05:C0F2   8   8   REP #$20
05:C0F4  16   8   LDA $C642,Y       ; Read the selected descriptor address from DB:$C642.
05:C0F7  16   8   STA $20           ; Temporarily replace the body descriptor.
05:C0F9  16   8   SEP #$20
05:C0FB   8   8   JSL $04CB31       ; Run the ordinary contact dispatcher with beam geometry.
05:C0FF   8   8   REP #$20
05:C101  16   8   LDA #$C638
05:C104  16   8   STA $20           ; Restore $C638 before the later weapon and body passes.
05:C106  16   8   SEP #$20
05:C108   8   8   RTS
```

### 04:CB31

Reject an actor without health.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10          ; Select word indexes for target addresses.
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; Only a nonzero +$27 proceeds.
04:CB37   8  16   JMP $CBBF         ; Otherwise return through the zero-result helper.
```

### 04:CB3A

Select the player or alternate vehicle check.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; Require actor submission.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; A nonzero $1F1D inhibits this contact pass.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; A nonzero $0A62 redirects to the vehicle path.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59      ; A nonzero $0A60 has the same effect.
04:CB4D   8  16   LDX #$09D8        ; Otherwise select player base $09D8.
04:CB50   8  16   JSL $04CC5C       ; Run the shared inclusive rectangle check.
04:CB54   8  16   BCC $04:CB6F      ; Carry clear ends contact. No fallback to a vehicle occurs on this miss.
04:CB56   8  16   JMP $CD6A         ; Carry set reaches the player response.
```

### 04:CB59

Select the vehicle in place of the player.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; An empty vehicle slot gives no contact.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F      ; A nonzero $0CF8 also blocks it.
04:CB63   8  16   LDX #$0CC8        ; Use the vehicle base for geometry.
04:CB66   8  16   JSL $04CC5C       ; The target is now the vehicle even though the aim calculation used the player.
04:CB6A   8  16   BCC $04:CB6F      ; Reject a miss.
04:CB6C   8  16   JMP $CE8F         ; Send a hit to the vehicle response.
```

### 04:CB6F

Return a suppressed or missed contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Restore byte indexes.
04:CB71   8   8   LDA #$00          ; Return zero.
04:CB73   8   8   RTL
```

### 04:CC5C

Require an emitter rectangle.

```asm
; Source    M   X   Instruction       Interpretation
04:CC5C   8  16   PHY
04:CC5D   8  16   LDY $20           ; Read the complete word at actor +$20.
04:CC5F   8  16   BNE $04:CC64      ; Continue only with a nonzero pointer.
04:CC61   8  16   PLY
04:CC62   8  16   CLC               ; Null returns carry clear.
04:CC63   8  16   RTL
```

### 04:CC64

Require a target rectangle.

```asm
; Source    M   X   Instruction       Interpretation
04:CC64   8  16   LDY $0020,X       ; Read the target descriptor through the selected slot address.
04:CC67   8  16   BNE $04:CC6C      ; A valid pointer admits geometry testing.
04:CC69   8  16   PLY
04:CC6A   8  16   CLC               ; Null returns a miss.
04:CC6B   8  16   RTL
```

### 04:CC6C

Read integer origins, flags and the first four descriptor bytes.

```asm
; Source    M   X   Instruction       Interpretation
04:CC6C   8  16   REP #$20
04:CC6E  16  16   PHX
04:CC6F  16  16   LDA $0005,X
04:CC72  16  16   STA $0004         ; Save target X.
04:CC75  16  16   LDA $0008,X
04:CC78  16  16   STA $0006         ; Save target Y.
04:CC7B  16  16   LDA $05
04:CC7D  16  16   STA $000C         ; Save emitter X.
04:CC80  16  16   LDA $08
04:CC82  16  16   STA $000E         ; Save emitter Y.
04:CC85  16  16   SEP #$20
04:CC87   8  16   LDA $0011,X
04:CC8A   8  16   STA $0008         ; Stage target flags at $08.
04:CC8D   8  16   LDA $11
04:CC8F   8  16   STA $0009         ; Stage emitter flags at $09.
04:CC92   8  16   LDY $0020,X       ; Y indexes the target rectangle.
04:CC95   8  16   LDX $20           ; X indexes the current emitter rectangle.
04:CC97   8  16   PHD
04:CC98   8  16   PEA $0000
04:CC9B   8  16   PLD               ; Switch D to the scratch area.
04:CC9C   8  16   LDA $0002,X       ; Read emitter half-width.
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y       ; Sum half-widths as bytes.
04:CCA3   8  16   STA $00
04:CCA5   8  16   STZ $01           ; Zero the upper byte of that sum.
04:CCA7   8  16   LDA $0003,X       ; Use offset 3 for half-height.
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y       ; Sum the two vertical extents.
04:CCAE   8  16   STA $02
04:CCB0   8  16   STZ $03           ; Both sums are zero-extended byte results.
```

### 04:CCB2

Account for horizontal mirroring and inclusive contact.

```asm
; Source    M   X   Instruction       Interpretation
04:CCB2   8  16   REP #$21          ; Select word A and clear carry before computing the two center offsets.
04:CCB4  16  16   LDA $0000,Y
04:CCB7  16  16   AND #$00FF
04:CCBA  16  16   BIT #$0080
04:CCBD  16  16   BEQ $04:CCC2      ; Sign-extend negative target X offsets.
04:CCBF  16  16   ORA #$FF00
04:CCC2  16  16   BIT $07
04:CCC4  16  16   BVC $04:CCCA      ; V reflects bit 6 of the target flags.
04:CCC6  16  16   EOR #$FFFF
04:CCC9  16  16   INC A
04:CCCA  16  16   STA $0A           ; Save the signed and optionally negated target offset.
04:CCCC  16  16   STZ $10
04:CCCE  16  16   LDA $0000,X
04:CCD1  16  16   AND #$00FF
04:CCD4  16  16   BIT #$0080
04:CCD7  16  16   BEQ $04:CCDC      ; Sign-extend the emitter offset independently.
04:CCD9  16  16   ORA #$FF00
04:CCDC  16  16   BIT $08
04:CCDE  16  16   BVC $04:CCE4      ; V now reflects bit 6 of the emitter flags.
04:CCE0  16  16   EOR #$FFFF
04:CCE3  16  16   INC A
04:CCE4  16  16   ADC $0C           ; Add signed offset to emitter X.
04:CCE6  16  16   SEC
04:CCE7  16  16   SBC $04
04:CCE9  16  16   SEC
04:CCEA  16  16   SBC $0A           ; Subtract the target's adjusted center.
04:CCEC  16  16   BPL $04:CCF4      ; A nonnegative result is already a distance.
04:CCEE  16  16   DEC $10
04:CCF0  16  16   EOR #$FFFF
04:CCF3  16  16   INC A
04:CCF4  16  16   STA $04           ; Save the absolute distance.
04:CCF6  16  16   LDA $00
04:CCF8  16  16   SEC
04:CCF9  16  16   SBC $04           ; Subtract distance from the extent sum. Equality leaves carry set.
04:CCFB  16  16   INC A             ; Add one for overlap depth without changing carry.
04:CCFC  16  16   STA $04
04:CCFE  16  16   BIT $0F
04:CD00  16  16   BMI $04:CD06
04:CD02  16  16   EOR #$FFFF
04:CD05  16  16   INC A
04:CD06  16  16   STA $00           ; Save directed X penetration.
04:CD08  16  16   BCC $04:CD5F      ; A horizontal gap skips Y testing.
```

### 04:CD0A

Apply vertical flips and return overlap in carry.

```asm
; Source    M   X   Instruction       Interpretation
04:CD0A  16  16   LDA $0001,Y
04:CD0D  16  16   AND #$00FF
04:CD10  16  16   BIT #$0080
04:CD13  16  16   BEQ $04:CD18
04:CD15  16  16   ORA #$FF00        ; Sign-extend the target Y offset.
04:CD18  16  16   BIT $07
04:CD1A  16  16   BPL $04:CD20      ; N reads target flag bit 7, selecting Y inversion.
04:CD1C  16  16   EOR #$FFFF
04:CD1F  16  16   INC A
04:CD20  16  16   STA $0A           ; Save the adjusted target offset.
04:CD22  16  16   STZ $10
04:CD24  16  16   LDA $0001,X
04:CD27  16  16   AND #$00FF
04:CD2A  16  16   BIT #$0080
04:CD2D  16  16   BEQ $04:CD32
04:CD2F  16  16   ORA #$FF00        ; Sign-extend the emitter offset, including the ordinary -1.
04:CD32  16  16   BIT $08
04:CD34  16  16   BPL $04:CD3A      ; Emitter flag bit 7 converts ordinary -1 to +1. Beam offsets remain zero.
04:CD36  16  16   EOR #$FFFF
04:CD39  16  16   INC A
04:CD3A  16  16   CLC
04:CD3B  16  16   ADC $0E           ; Adjust emitter Y.
04:CD3D  16  16   SEC
04:CD3E  16  16   SBC $06
04:CD40  16  16   SEC
04:CD41  16  16   SBC $0A           ; Subtract the target Y center.
04:CD43  16  16   BPL $04:CD4B      ; Use the magnitude of the signed word result.
04:CD45  16  16   DEC $10
04:CD47  16  16   EOR #$FFFF
04:CD4A  16  16   INC A
04:CD4B  16  16   STA $06
04:CD4D  16  16   LDA $02
04:CD4F  16  16   SEC
04:CD50  16  16   SBC $06           ; Unsigned half-height sum minus distance determines carry.
04:CD52  16  16   INC A             ; Equality has depth one.
04:CD53  16  16   STA $06
04:CD55  16  16   BIT $0F
04:CD57  16  16   BMI $04:CD5D
04:CD59  16  16   EOR #$FFFF
04:CD5C  16  16   INC A
04:CD5D  16  16   STA $02           ; Store directed Y penetration.
04:CD5F  16  16   SEP #$20          ; Preserve carry while restoring the accumulator width.
04:CD61   8  16   PLD               ; Restore actor D and both saved indexes.
04:CD62   8  16   PLX
04:CD63   8  16   PLY
04:CD64   8  16   RTL               ; Carry set indicates overlap on both axes.
```

### 04:CD6A

Trace a player overlap into the initial response.

```asm
; Source    M   X   Instruction       Interpretation
04:CD6A   8  16   SEP #$20
04:CD6C   8  16   REP #$10
04:CD6E   8  16   LDA $26           ; Read the emitter's contact value.
04:CD70   8  16   BEQ $04:CD65      ; Zero skips damage processing.
04:CD72   8  16   BMI $04:CD65      ; Negative values take the same early return.
04:CD74   8  16   INC $0A08         ; Increment the player response byte.
04:CD77   8  16   INC $0A62         ; Set the player gate used by later contact calls.
04:CD7A   8  16   LDA $26
04:CD7C   8  16   STA $0000         ; Copy the base damage to scratch before the later equipment logic.
04:CD7F   8  16   STZ $0001         ; Clear its high byte.
```

### 04:CE8F

Observe the alternate target's response.

```asm
; Source    M   X   Instruction       Interpretation
04:CE8F   8  16   LDA $26
04:CE91   8  16   BMI $04:CED9      ; Reject negative contact values on this branch.
04:CE93   8  16   INC $0CF8         ; Increment the vehicle gate, blocking an immediate second vehicle hit.
04:CE96   8  16   LDA #$79
04:CE98   8  16   STA $0CEE         ; Write the vehicle response byte.
04:CE9B   8  16   LDA #$40
04:CE9D   8  16   LDY $05           ; Compare emitter X to vehicle X as unsigned words.
04:CE9F   8  16   CPY $0CCD
04:CEA2   8  16   BCC $04:CEA9      ; Emitter to the left clears the direction bit.
04:CEA4   8  16   TSB $0CFB         ; Otherwise set vehicle direction bit 6.
04:CEA7   8  16   BRA $04:CEAC      ; Join the damage path.
```

### 04:CEA9

Subtract contact power from vehicle health.

```asm
; Source    M   X   Instruction       Interpretation
04:CEA9   8  16   TRB $0CFB         ; Clear the vehicle direction bit.
04:CEAC   8  16   LDA $26
04:CEAE   8  16   CMP #$08
04:CEB0   8  16   BCC $04:CEB4      ; Power below 8 needs no cap for the signed response byte.
04:CEB2   8  16   LDA #$07
04:CEB4   8  16   BIT $0CFB
04:CEB7   8  16   BVC $04:CEBC      ; Bit 6 determines the sign.
04:CEB9   8  16   EOR #$FF
04:CEBB   8  16   INC A
04:CEBC   8  16   STA $0D07         ; Write the signed response.
04:CEBF   8  16   LDA $0CEF
04:CEC2   8  16   AND #$7F          ; Strip bit 7 of vehicle health.
04:CEC4   8  16   SEC
04:CEC5   8  16   SBC $26           ; Subtract the original actor power rather than the signed response.
04:CEC7   8  16   STA $0CEF         ; Store the result.
04:CECA   8  16   BPL $04:CECF      ; N clear keeps it.
04:CECC   8  16   STZ $0CEF         ; Clamp a negative byte to zero.
04:CECF   8  16   LDA #$20
04:CED1   8  16   TSB $0D14         ; Set the vehicle's $20 response flag.
04:CED4   8  16   SEP #$10          ; Return with byte indexes.
04:CED6   8   8   LDA #$01
04:CED8   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X3-Trapper.md`
- `docs/enemies/native/trapper-alarm-source.json`
- `XSharp.Enemies.X3/Enemies/Functional/Trapper.cs`
- `XSharp.Enemies.X3/Enemies/Functional/TrapperLight.cs`
- `XSharpShared/Engine/Enemies/Native/NativeAim32.cs`
- `XSharp.Tests/X3TrapperReviewTests.cs`
- `XSharp.Tests/TrapperScanTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/05.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/12.xlevel`

## Open questions

- No new frame traces, gameplay tests or emulator runs. Stage packages show candidate placements only. Synthetic inverted cases do not establish an inverted actor in a shipped stage.
- Trapper.CheckBeamContact tests a player hitbox directly. No explicit $0CC8 vehicle choice appears in that method. Equivalent behavior through engine contact or vehicle code and exact health loss under other player states remain unproven.
- The alarm receipt includes $05:C138, but the dispatch and child writes here do not establish a Trapper call to that timer or a stage-wide alarm. Indirect side effects of other systems remain open.
- The low seven subtype bits are unchecked in the native lookups. XSharp suppresses unknown ranges. Body and effect pool reuse, exact slot identity and any behavior for malformed placements are unverified.
- The linked scanner checks an address and parent state. XSharp uses an entity reference. This review does not demonstrate early address reuse or differences in the captured sequence.
