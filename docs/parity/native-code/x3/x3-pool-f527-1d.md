# X3 — Blast Hornet's linked wing effect in the $F527 pool

Family 1 ID $1D has zero default stage records. The two bank $80 pool scans select $80:F63B from $80:F561, then call $02:E76F. Blast Hornet requests this child once through $39:A245. A second constructor at $01:8156 also writes $1D and a parent link using this pool. The effect copies coordinates and flags from the parent, changes selector when global $1F54 equals 4 and then submits, hides or retires according to parent byte +$34.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect slot direct page | +$00 | 1 | Nonzero is occupied. Both constructors increment the free byte to 1, so the restricted scan initially treats the slot as positive. | `39:A24D`, `01:815E`, `80:DB0F`, `80:DB34` |
| Effect slot direct page | +$01 | 1 | Even mode 0, 2 or 4. Also the high byte of the free-word test. | `39:A255`, `02:E76F`, `02:E784`, `02:E7A1`, `02:D85E` |
| Effect slot direct page | +$05 | 2 | Integer X read from the parent every normal or terminal follow update. | `02:E7D3`, `02:E7D6` |
| Effect slot direct page | +$08 | 2 | Integer Y read from the parent every follow update. | `02:E7D8`, `02:E7DB` |
| Effect slot direct page | +$0A | 1 | Pool-local effect selector $1D. Doubling indexes word $80:F561. | `39:A252`, `01:8163`, `80:DB17`, `80:DB3E` |
| Effect slot direct page | +$0E | 1 | Bit 7 marks eligibility for restricted resubmission. Active dispatch clears the bit before the effect runs. | `80:DB15`, `80:DB3C`, `80:DB47`, `02:D65F` |
| Effect slot direct page | +$11 | 1 | Parent flags copied without masking in both follow states. | `39:A262`, `02:E796`, `02:E7C1` |
| Effect slot direct page | +$12 | 1 | Even submission index 8 used by $02:D669. | `02:E77C`, `02:D663` |
| Effect slot direct page | +$16 | 1 | Assembly ID $52. Initial selector 2 changes to 3 at the global phase transition. | `02:E780`, `02:E786`, `02:E7A5` |
| Effect slot direct page | +$18 | 1 | Inherited byte copied by the Hornet constructor. No local branch on this byte. | `39:A25B`, `39:A25D` |
| Effect slot direct page | +$1E | 2 | Low-memory parent address from TDC. Both follow handlers read this word as a 16-bit X index. | `39:A268`, `01:8183`, `02:E78C`, `02:E7B7` |
| Linked parent | +$34 | 1 | Mode 4 reads this byte only after synchronizing the slot. Zero submits, positive suppresses submission and negative retires. | `02:E7C3`, `02:E7C8`, `02:E7CA` |
| Shared low RAM | +$1F29 | 1 | Scan gate. The restricted scan skips logic for positively occupied children, so a changed marker need not be observed immediately. | `80:DA16`, `3F:E29C`, `3F:E2C6` |
| Shared low RAM | +$1F54 | 1 | Published mode byte. The effect enters terminal mode only on the exact value 4. | `39:9E61`, `02:E79A` |
| Hornet owner | +$34 | 1 | Marker cleared at combat start, set to 1 during effects and $FF upon final countdown completion. | `39:9DDF`, `3F:E23D`, `3F:E28B`, `39:A13A` |
| Alternate owner | +$1E | 2 | Reciprocal pointer to the effect. The body constructor at $39:A245 does not install this reverse link. | `01:8188` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F561` | `3B F6` | `80` | `80:F63B` | `80:DB1B` | Local ID $1D times two selects this veneer. The dispatch reads a 16-bit address in bank $80. |
| `80:F561` | `3B F6` | `80` | `80:F63B` | `80:DB42` | Local ID $1D times two selects this veneer. The dispatch reads a 16-bit address in bank $80. |
| `80:F63C` | `6F E7 02` | encoded | `02:E76F` | `80:F63B` | 24-bit entry of the slot controller. |
| `80:DA1C` | `2C DB` | `80` | `80:DB2C` | `80:DA1B` | Restricted pool scan. |
| `80:DA21` | `07 DB` | `80` | `80:DB07` | `80:DA20` | Normal pool scan. |
| `02:E774` | `7A E7` | `02` | `02:E77A` | `02:E771` | Byte offset $00 in the program-bank table at $E774. Initialize. |
| `02:E776` | `8A E7` | `02` | `02:E78A` | `02:E771` | Byte offset $02 in the program-bank table at $E774. Follow and advance. |
| `02:E778` | `B5 E7` | `02` | `02:E7B5` | `02:E771` | Byte offset $04 in the program-bank table at $E774. Follow in terminal mode. |
| `02:E78F` | `D1 E7` | `02` | `02:E7D1` | `02:E78E` | Copy parent coordinates. |
| `02:E7BA` | `D1 E7` | `02` | `02:E7D1` | `02:E7B9` | Copy parent coordinates. |
| `02:E787` | `67 B9 04` | encoded | `04:B967` | `02:E786` | Select initial script. |
| `02:E7A6` | `67 B9 04` | encoded | `04:B967` | `02:E7A5` | Select terminal script. |
| `02:E7AA` | `36 D6 02` | encoded | `02:D636` | `02:E7A9` | Submit only. |
| `02:E7AE` | `36 D6 02` | encoded | `02:D636` | `02:E7AD` | Ordinary submission. |
| `02:E7B2` | `4A B9 04` | encoded | `04:B94A` | `02:E7B1` | Ordinary advancement. |
| `02:E7CE` | `28 D9 02` | encoded | `02:D928` | `02:E7CD` | Retire effect. |
| `39:A248` | `59 D8 02` | encoded | `02:D859` | `39:A247` | Checked allocation from the body. |
| `01:815B` | `59 D8 02` | encoded | `02:D859` | `01:815A` | Allocation in the reciprocal-link constructor. |
| `80:FAD5` | `A6 FC` | `80` | `80:FCA6` | `80:DD24` | Body ID $53, distinct from local effect ID $1D. |
| `80:FCA7` | `A9 9B 39` | encoded | `39:9BA9` | `80:FCA6` | Blast Hornet owner. |
| `39:9BB0` | `74 9C` | `39` | `39:9C74` | `39:9BAD` | Byte offset $00 in the program-bank table at $9BB0. Entrance. |
| `39:9BB2` | `F6 9D` | `39` | `39:9DF6` | `39:9BAD` | Byte offset $02 in the program-bank table at $9BB0. Ordinary combat. |
| `39:9BB4` | `D7 A0` | `39` | `39:A0D7` | `39:9BAD` | Byte offset $04 in the program-bank table at $9BB0. Defeat. |
| `39:9CF2` | `45 A2` | `39` | `39:A245` | `39:9CF1` | Request the linked effect. |
| `39:A0DC` | `E2 A0` | `39` | `39:A0E2` | `39:A0D9` | Byte offset $00 in the program-bank table at $A0DC. Initialize the fall. |
| `39:A0DE` | `10 A1` | `39` | `39:A110` | `39:A0D9` | Byte offset $02 in the program-bank table at $A0DC. Fall and wait for effects. |
| `39:A0E0` | `43 A1` | `39` | `39:A143` | `39:A0D9` | Byte offset $04 in the program-bank table at $A0DC. Exit. |
| `39:A137` | `C9 E1 3F` | encoded | `3F:E1C9` | `39:A136` | Shared defeat processing. |
| `3F:E1D3` | `D9 E1` | `3F` | `3F:E1D9` | `3F:E1D0` | Byte offset $00 in the program-bank table at $E1D3. First sequence. |
| `3F:E1D5` | `09 E2` | `3F` | `3F:E209` | `3F:E1D0` | Byte offset $02 in the program-bank table at $E1D3. Intermediate sequence. |
| `3F:E1D7` | `68 E2` | `3F` | `3F:E268` | `3F:E1D0` | Byte offset $04 in the program-bank table at $E1D3. Final countdown. |
| `80:C12D` | `56 81 01` | encoded | `01:8156` | `80:C12C` | Alternate owner requests linked effect. |
| `06:9BCD` | `DD F0` | `05` | `05:F0DD` | `80:C0E1` | Stage 2, nonzero +$31. $04:BCB3..BCB6 sets DBR=$05 before the conditional +$31 indexed read at $04:BCCF. |
| `06:9BD1` | `4E F3` | `05` | `05:F34E` | `80:C0E1` | Stage 4, nonzero +$31. $04:BCB3..BCB6 sets DBR=$05 before the conditional +$31 indexed read at $04:BCCF. |
| `06:9BD3` | `B0 F5` | `05` | `05:F5B0` | `80:C0E1` | Stage 5, nonzero +$31. $04:BCB3..BCB6 sets DBR=$05 before the conditional +$31 indexed read at $04:BCCF. |
| `06:9BD5` | `28 F1` | `05` | `05:F128` | `80:C0E1` | Stage 6, nonzero +$31. $04:BCB3..BCB6 sets DBR=$05 before the conditional +$31 indexed read at $04:BCCF. |
| `06:9BD9` | `3C F2` | `05` | `05:F23C` | `80:C0E1` | Stage 8, nonzero +$31. $04:BCB3..BCB6 sets DBR=$05 before the conditional +$31 indexed read at $04:BCCF. |
| `06:9BE3` | `F3 9B` | `06` | `06:9BF3` | `80:C0E6` | Stage 1 script, consumed in DBR=$06 at $80:C0F7 and subsequently after incrementing +$0C. |
| `06:9BE5` | `F5 9B` | `06` | `06:9BF5` | `80:C0E6` | Stage 2 script, consumed in DBR=$06 at $80:C0F7 and subsequently after incrementing +$0C. |
| `06:9BE7` | `F7 9B` | `06` | `06:9BF7` | `80:C0E6` | Stage 3 script, consumed in DBR=$06 at $80:C0F7 and subsequently after incrementing +$0C. |
| `06:9BE9` | `F9 9B` | `06` | `06:9BF9` | `80:C0E6` | Stage 4 script, consumed in DBR=$06 at $80:C0F7 and subsequently after incrementing +$0C. |
| `06:9BEB` | `FC 9B` | `06` | `06:9BFC` | `80:C0E6` | Stage 5 script, consumed in DBR=$06 at $80:C0F7 and subsequently after incrementing +$0C. |
| `06:9BED` | `FE 9B` | `06` | `06:9BFE` | `80:C0E6` | Stage 6 script, consumed in DBR=$06 at $80:C0F7 and subsequently after incrementing +$0C. |
| `06:9BEF` | `00 9C` | `06` | `06:9C00` | `80:C0E6` | Stage 7 script, consumed in DBR=$06 at $80:C0F7 and subsequently after incrementing +$0C. |
| `06:9BF1` | `02 9C` | `06` | `06:9C02` | `80:C0E6` | Stage 8 script, consumed in DBR=$06 at $80:C0F7 and subsequently after incrementing +$0C. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9BCB` | `031BCB` | `80:C0E1` | 8 | 2 | 2 | 16 | Optional presentation, DBR=$06. Twice $1F18 selects a word at byte indices 0,2,...,14. A zero word bypasses the $04:BCA2 request. |
| `06:9BDB` | `031BDB` | `80:C0D5` | 8 | 1 | 1 | 8 | One byte per stage minus one. X=0..7 selects the owner descriptor at +$16. |
| `06:9BE3` | `031BE3` | `80:C0E6` | 8 | 2 | 2 | 16 | All eight even indices select a nonzero script address in bank $06. The first byte is read through +$0C. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB17

Dispatch through $F527

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A           ; Use +$0A from the active slot in direct page. Eight-bit A and index registers select a word by doubling the local ID.
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Index bank $80 words with the doubled byte. This dispatch is a JSR. The veneer returns into the corresponding scan.
```

### 80:DB3E

Dispatch through $F527

```asm
; Source    M   X   Instruction       Interpretation
80:DB3E   8   8   LDA $0A           ; Use +$0A from the active slot in direct page. Eight-bit A and index registers select a word by doubling the local ID.
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Index bank $80 words with the doubled byte. This dispatch is a JSR. The veneer returns into the corresponding scan.
```

### 80:F63B

Veneer for local ID $1D

```asm
; Source    M   X   Instruction       Interpretation
80:F63B   8   8   JSL $02E76F       ; Long call preserving the slot direct page.
80:F63F   8   8   RTS               ; The target returns long. Resume the pool caller with RTS.
```

### 80:DA16

Choose a scan in the shared scheduler

```asm
; Source    M   X   Instruction       Interpretation
80:DA16   8   8   LDX $1F29         ; Read the slot scan gate $1F29.
80:DA19   8   8   BEQ $80:DA20
80:DA1B   8   8   JSR $DB2C         ; Nonzero selects the restricted updater.
80:DA1E   8   8   BRA $80:DA23
```

### 80:DA20

Ordinary scheduler choice

```asm
; Source    M   X   Instruction       Interpretation
80:DA20   8   8   JSR $DB07         ; Zero selects the normal scan.
```

### 80:DB07

Normal effect scan

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818        ; Start at $1818.
80:DB0C  16   8   TCD               ; Direct page points to the active slot.
80:DB0D  16   8   SEP #$30
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E      ; Skip zero status.
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Any nonzero status updates. Clear submission bit first.
```

### 80:DB1E

Normal scan tail

```asm
; Source    M   X   Instruction       Interpretation
80:DB1E   8   8   REP #$21
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020        ; Add $20 to the current direct page.
80:DB24  16   8   CMP #$1D18        ; Stop at $1D18, forty slots after the start.
80:DB27  16   8   BCC $80:DB0C
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

Restricted effect scan

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818
80:DB31  16   8   TCD               ; Set the same direct page and 8-bit widths.
80:DB32  16   8   SEP #$30
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F      ; Skip empty slots.
80:DB38   8   8   BPL $80:DB47      ; Only negative status updates. Positive status can resubmit without running the controller.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E           ; Clear the old submission bit before the update.
```

### 80:DB45

Skip resubmission after dispatch

```asm
; Source    M   X   Instruction       Interpretation
80:DB45   8   8   BRA $80:DB4F      ; Jump directly to slot advancement.
```

### 80:DB47

Restricted resubmission and scan tail

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; Positive status with +$0E bit 7 clear does nothing.
80:DB4B   8   8   JSL $02D636       ; Recheck submission for an already flagged slot.
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Same 32-byte stride.
80:DB55  16   8   CMP #$1D18        ; Same exclusive limit.
80:DB58  16   8   BCC $80:DB31
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 02:E76F

Wing state dispatch

```asm
; Source    M   X   Instruction       Interpretation
02:E76F   8   8   LDX $01           ; Use the state byte directly as an even offset.
02:E771   8   8   JMP ($E774,X)     ; Dispatch through bank $02 words.
```

### 02:E77A

Choose initial animation

```asm
; Source    M   X   Instruction       Interpretation
02:E77A   8   8   LDA #$08
02:E77C   8   8   STA $12           ; Submission index 8.
02:E77E   8   8   LDA #$52
02:E780   8   8   STA $16           ; Assembly ID $52.
02:E782   8   8   LDA #$02
02:E784   8   8   STA $01           ; Enter mode 2. A still holds selector 2 for $04:B967.
02:E786   8   8   JML $04B967       ; Tail directly into animation selection. This mode does not call the follow helper.
```

### 02:E78A

Follow the body and detect the phase change

```asm
; Source    M   X   Instruction       Interpretation
02:E78A   8   8   REP #$10
02:E78C   8  16   LDX $1E           ; X is the 16-bit parent link.
02:E78E   8  16   JSR $E7D1         ; Copy integer X and Y. Helper leaves A and index registers 16-bit.
02:E791   8  16   SEP #$20
02:E793   8  16   LDA $0011,X
02:E796   8  16   STA $11           ; Copy one byte of parent flags.
02:E798   8  16   SEP #$10
02:E79A   8   8   LDA $1F54         ; Phase test uses global $1F54, independent of the link.
02:E79D   8   8   CMP #$04
02:E79F   8   8   BNE $02:E7AD      ; Every value except 4 takes the normal animation path.
02:E7A1   8   8   STA $01           ; A is 4 after equal comparison. Save it as the new mode.
02:E7A3   8   8   LDA #$03
02:E7A5   8   8   JSL $04B967       ; Switch to selector 3.
02:E7A9   8   8   JML $02D636       ; Submit without advancing again.
```

### 02:E7AD

Ordinary follow tail

```asm
; Source    M   X   Instruction       Interpretation
02:E7AD   8   8   JSL $02D636       ; Perform the camera check and submission.
02:E7B1   8   8   JML $04B94A       ; Advance animation even when the preceding service culled the slot.
```

### 02:E7B5

Terminal follow branches

```asm
; Source    M   X   Instruction       Interpretation
02:E7B5   8   8   REP #$10
02:E7B7   8  16   LDX $1E
02:E7B9   8  16   JSR $E7D1         ; Continue copying position.
02:E7BC   8  16   SEP #$20
02:E7BE   8  16   LDA $0011,X
02:E7C1   8  16   STA $11           ; Continue copying flags.
02:E7C3   8  16   LDA $0034,X       ; Read parent +$34 with 16-bit X.
02:E7C6   8  16   SEP #$30          ; SEP restores register widths without changing Z or N.
02:E7C8   8   8   BEQ $02:E7A9      ; Zero branches to submit only.
02:E7CA   8   8   BMI $02:E7CD      ; High bit set requests retirement.
02:E7CC   8   8   RTL               ; Values 1 through 127 leave the slot alive without submission or animation advancement.
```

### 02:E7CD

Effect retirement

```asm
; Source    M   X   Instruction       Interpretation
02:E7CD   8   8   JML $02D928       ; Clear the three slot words with $02:D928.
```

### 02:E7D1

Integer coordinate synchronization

```asm
; Source    M   X   Instruction       Interpretation
02:E7D1   8  16   REP #$30          ; Widen both register groups.
02:E7D3  16  16   LDA $0005,X
02:E7D6  16  16   STA $05           ; Copy integer X without the fraction.
02:E7D8  16  16   LDA $0008,X
02:E7DB  16  16   STA $08           ; Copy integer Y without the fraction.
02:E7DD  16  16   RTS
```

### 02:D636

Shared camera test on submission

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract camera left.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Accept relative X in [-32,288).
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Subtract camera top.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept relative Y in [-32,256).
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear +$0E outside either range.
02:D65A   8   8   RTL
```

### 02:D65B

Mark and dispatch in-range submission

```asm
; Source    M   X   Instruction       Interpretation
02:D65B   8   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81 before index dispatch.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12           ; The effect initializes +$12 to 8.
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Indirect jump through bank $02.
```

### 02:D928

Release local slot

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear occupancy and state together.
02:D92C  16   8   STZ $02
02:D92E  16   8   STZ $0E           ; Clear submission and flags at +$0E..0F.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 02:D859

First-free effect allocation

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Start at $1818 with 16-bit A and X.
02:D85E  16  16   LDA $0000,X
02:D861  16  16   BEQ $02:D8C1      ; A zero word, including mode, means free.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Step by $20.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Exclusive limit $1D18.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Full pool returns A = 1, Z clear.
02:D872   8  16   RTL
```

### 02:D8C1

Allocator success

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z, return with A 8-bit and X 16-bit pointing to the free slot.
02:D8C3   8  16   RTL
```

### 39:A242

Hornet allocation failure

```asm
; Source    M   X   Instruction       Interpretation
39:A242   8  16   SEP #$30          ; Return with 8-bit A and X. No child fields written.
39:A244   8   8   RTS
```

### 39:A245

Hornet wing request

```asm
; Source    M   X   Instruction       Interpretation
39:A245   8   8   REP #$10
39:A247   8  16   JSL $02D859       ; Use the forty-slot effect allocator.
39:A24B   8  16   BNE $39:A242      ; Failure returns immediately.
39:A24D   8  16   INC $0000,X       ; Claim the chosen slot.
39:A250   8  16   LDA #$1D
39:A252   8  16   STA $000A,X       ; Assign $1D in this pool.
39:A255   8  16   STZ $0001,X       ; Clear initial mode and secondary byte.
39:A258   8  16   STZ $0002,X
39:A25B   8  16   LDA $18
39:A25D   8  16   STA $0018,X       ; Copy parent +$18.
39:A260   8  16   LDA $11
39:A262   8  16   STA $0011,X       ; Copy parent flags.
39:A265   8  16   REP #$20
39:A267  16  16   TDC
39:A268  16  16   STA $001E,X       ; Store the 16-bit direct page at child +$1E. No child coordinates or reverse pointer are written here.
39:A26B  16  16   SEP #$20          ; Return with A 8-bit, X still 16-bit on success.
39:A26D   8  16   RTS
```

### 01:8156

Second constructor with reciprocal link

```asm
; Source    M   X   Instruction       Interpretation
01:8156   8   8   SEP #$20
01:8158   8   8   REP #$10
01:815A   8  16   JSL $02D859       ; Request the same pool.
01:815E   8  16   INC $0000,X       ; No local failure test precedes the claim.
01:8161   8  16   LDA #$1D
01:8163   8  16   STA $000A,X       ; Same local ID $1D.
01:8166   8  16   LDA $11
01:8168   8  16   AND #$31          ; Mask parent flags by $31.
01:816A   8  16   STA $0011,X
01:816D   8  16   STZ $0001,X       ; Clear three state bytes.
01:8170   8  16   STZ $0002,X
01:8173   8  16   STZ $0003,X
01:8176   8  16   REP #$20
01:8178  16  16   LDA $05
01:817A  16  16   STA $0005,X       ; Seed X at allocation.
01:817D  16  16   LDA $08
01:817F  16  16   STA $0008,X       ; Seed Y at allocation.
01:8182  16  16   TDC
01:8183  16  16   STA $001E,X       ; Write parent D to child +$1E.
01:8186  16  16   SEP #$20
01:8188   8  16   STX $1E           ; Store the child address in parent +$1E.
01:818A   8  16   RTL
```

### 80:DD20

Body dispatch in the separate type 3 pool

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Word $80:FAD5 selects the $53 veneer.
```

### 80:FCA6

Blast Hornet veneer

```asm
; Source    M   X   Instruction       Interpretation
80:FCA6   8   8   JSL $399BA9       ; Enter the owner handler in bank $39.
80:FCAA   8   8   RTS
```

### 39:9BA9

Owner mode dispatch

```asm
; Source    M   X   Instruction       Interpretation
39:9BA9   8   8   SEP #$30          ; Force 8-bit registers.
39:9BAB   8   8   LDX $01
39:9BAD   8   8   JMP ($9BB0,X)     ; Mode 4 runs the defeat sequence.
```

### 39:9CE9

Owner requests its wing child

```asm
; Source    M   X   Instruction       Interpretation
39:9CE9   8   8   JSL $02E13F       ; Face the player before camera-relative placement.
39:9CED   8   8   LDA $11
39:9CEF   8   8   STA $38
39:9CF1   8   8   JSR $A245         ; Single attempt. On success, the callee leaves X 16-bit.
```

### 39:9CF4

Owner placement after the request

```asm
; Source    M   X   Instruction       Interpretation
39:9CF4   8  16   REP #$21          ; Shown for successful allocation. X remains 8-bit on failure and no instruction here depends on index width.
39:9CF6  16  16   LDA #$00D0
39:9CF9  16  16   ADC $1E5D
39:9CFC  16  16   STA $05           ; Camera left plus 208.
39:9CFE  16  16   LDA #$FFE0
39:9D01  16  16   CLC
39:9D02  16  16   ADC $1E60
39:9D05  16  16   STA $08           ; Camera top minus 32.
39:9D07  16  16   LDA #$FA00
39:9D0A  16  16   STA $1C
39:9D0C  16  16   STZ $1A
39:9D0E  16  16   LDA #$EAC7
39:9D11  16  16   STA $20
39:9D13  16  16   TDC
39:9D14  16  16   STA $1F1F         ; Publish body direct page.
39:9D17  16  16   SEP #$20
39:9D19   8  16   LDA #$3C
39:9D1B   8  16   STA $39           ; Either outcome starts the 60-count delay.
39:9D1D   8  16   LDA #$04
39:9D1F   8  16   STA $02
39:9D21   8  16   STA $1F55
39:9D24   8  16   STZ $03
39:9D26   8  16   STZ $01
39:9D28   8  16   LDA #$04
39:9D2A   8  16   STA $0B
39:9D2C   8  16   JML $04B967       ; Set owner selector 4.
```

### 39:9DD1

Clear the parent's terminal marker as combat begins

```asm
; Source    M   X   Instruction       Interpretation
39:9DD1   8   8   LDA #$02
39:9DD3   8   8   STA $01           ; Owner mode 2.
39:9DD5   8   8   STZ $02
39:9DD7   8   8   STZ $03
39:9DD9   8   8   STZ $3A
39:9DDB   8   8   STZ $3C
39:9DDD   8   8   STZ $36
39:9DDF   8   8   STZ $34           ; Clear +$34 used by the wing child later.
39:9DE1   8   8   LDA #$1E
39:9DE3   8   8   STA $39
```

### 39:9E4D

Publish the defeat mode observed by the wing child

```asm
; Source    M   X   Instruction       Interpretation
39:9E4D   8   8   LDA #$04
39:9E4F   8   8   STA $01           ; Owner enters mode 4.
39:9E51   8   8   STZ $02
39:9E53   8   8   STZ $03
39:9E55   8   8   STZ $3A           ; Reset defeat step.
39:9E57   8   8   LDA #$08
39:9E59   8   8   STA $0B
39:9E5B   8   8   JSL $04B967
39:9E5F   8   8   LDA $01
39:9E61   8   8   STA $1F54         ; Publish mode in $1F54. This is what the wing tests.
39:9E64   8   8   LDA $02
39:9E66   8   8   STA $1F55
39:9E69   8   8   LDA $03
39:9E6B   8   8   STA $1F56         ; Publish the other two state bytes.
39:9E6E   8   8   JSL $02D636
39:9E72   8   8   JML $04B94A
```

### 39:A0D7

Owner defeat step

```asm
; Source    M   X   Instruction       Interpretation
39:A0D7   8   8   LDX $3A           ; Step +$3A indexes three words.
39:A0D9   8   8   JMP ($A0DC,X)
```

### 39:A0E2

Initialize defeat motion

```asm
; Source    M   X   Instruction       Interpretation
39:A0E2   8   8   STZ $00CB
39:A0E5   8   8   STZ $00CC
39:A0E8   8   8   STZ $00CD
39:A0EB   8   8   STZ $3C           ; Reset floor latch.
39:A0ED   8   8   STZ $0B
39:A0EF   8   8   LDA #$02
39:A0F1   8   8   STA $3A           ; Next update checks the floor.
39:A0F3   8   8   LDA #$40
39:A0F5   8   8   STA $1E
39:A0F7   8   8   LDA #$1E
39:A0F9   8   8   STA $39           ; Delay 30.
39:A0FB   8   8   JSL $04D1CA       ; Lock player.
39:A0FF   8   8   LDA $38
39:A101   8   8   TSB $11
39:A103   8   8   REP #$20
39:A105  16   8   STZ $1C
39:A107  16   8   STZ $1A
39:A109  16   8   SEP #$20          ; Return to 8-bit A for submission.
39:A10B   8   8   JSL $02D636
39:A10F   8   8   RTL
```

### 39:A110

Wait for the floor and count down

```asm
; Source    M   X   Instruction       Interpretation
39:A110   8   8   LDA $3C
39:A112   8   8   BNE $39:A12A
39:A114   8   8   JSL $02D6F8
39:A118   8   8   JSL $04C0F7
39:A11C   8   8   LDA $2B
39:A11E   8   8   BIT #$04
39:A120   8   8   BEQ $39:A10B      ; Without floor flag bit 2 keep moving.
39:A122   8   8   INC $3C           ; Latch contact.
39:A124   8   8   STZ $1F1F
39:A127   8   8   STZ $1F20
39:A12A   8   8   LDA $39
39:A12C   8   8   BEQ $39:A132      ; Zero on entry to the countdown advances to shared effects.
39:A12E   8   8   DEC $39           ; First decrement occurs on the contact update.
39:A130   8   8   BRA $39:A10B
```

### 39:A132

Shared defeat service and marker check

```asm
; Source    M   X   Instruction       Interpretation
39:A132   8   8   LDA $3C
39:A134   8   8   BEQ $39:A10B
39:A136   8   8   JSL $3FE1C9       ; Call the shared defeat controller on the owner's direct page.
39:A13A   8   8   LDA $34           ; Negative +$34 exits the wait. The linked effect also uses this byte.
39:A13C   8   8   BMI $39:A13F
39:A13E   8   8   RTL
```

### 39:A13F

Schedule owner exit

```asm
; Source    M   X   Instruction       Interpretation
39:A13F   8   8   LDA #$04          ; Set defeat step 4 before falling through to exit.
39:A141   8   8   STA $3A
```

### 3F:E1C9

Shared defeat dispatch

```asm
; Source    M   X   Instruction       Interpretation
3F:E1C9   8   8   LDA #$7F
3F:E1CB   8   8   STA $1F4F         ; Write $7F to $1F4F.
3F:E1CE   8   8   LDX $02
3F:E1D0   8   8   JMP ($E1D3,X)     ; Index the defeat family by +$02.
```

### 3F:E23B

Write a positive marker

```asm
; Source    M   X   Instruction       Interpretation
3F:E23B   8   8   LDA #$01
3F:E23D   8   8   STA $34           ; Marker 1 suppresses terminal wing submission if that slot is updating.
3F:E23F   8   8   LDA #$04
3F:E241   8   8   STA $03           ; Advance the shared substep.
3F:E243   8   8   LDA #$29
3F:E245   8   8   JML $018000
```

### 3F:E268

Set the terminal marker

```asm
; Source    M   X   Instruction       Interpretation
3F:E268   8   8   DEC $35
3F:E26A   8   8   BNE $3F:E28D      ; Return until +$35 reaches zero.
3F:E26C   8   8   LDA $09FF
3F:E26F   8   8   AND #$7F
3F:E271   8   8   BEQ $3F:E289      ; Skip some global resets if player health bits are zero.
3F:E273   8   8   LDA $0B
3F:E275   8   8   BEQ $3F:E289
3F:E277   8   8   LDA $1FAE
3F:E27A   8   8   CMP #$0B
3F:E27C   8   8   BNE $3F:E283
3F:E27E   8   8   LDA $0CC8
3F:E281   8   8   BNE $3F:E289
3F:E283   8   8   STZ $1F45
3F:E286   8   8   STZ $1F4F
3F:E289   8   8   LDA #$FF
3F:E28B   8   8   STA $34           ; Write $FF to owner +$34. The child sees N set on its next terminal update.
3F:E28D   8   8   RTL
```

### 3F:E28E

Shared restricted-scan request

```asm
; Source    M   X   Instruction       Interpretation
3F:E28E   8   8   LDA #$7F
3F:E290   8   8   STA $1F25
3F:E293   8   8   STA $1F26
3F:E296   8   8   STA $1F27
3F:E299   8   8   STA $1F28
3F:E29C   8   8   STA $1F29         ; $1F29 = $7F selects the restricted effect scan.
3F:E29F   8   8   STA $1F2A
3F:E2A2   8   8   STA $1F2B
3F:E2A5   8   8   STA $1F2C
3F:E2A8   8   8   STA $1F45
3F:E2AB   8   8   LDA #$80
3F:E2AD   8   8   STA $00           ; Write $80 to this owner's status, not the wing status.
3F:E2AF   8   8   LDA $09FF
3F:E2B2   8   8   AND #$7F
3F:E2B4   8   8   BEQ $3F:E28D
3F:E2B6   8   8   JML $04D0E8
```

### 3F:E2BA

Restore ordinary scans

```asm
; Source    M   X   Instruction       Interpretation
3F:E2BA   8   8   STZ $1F25
3F:E2BD   8   8   STZ $1F26
3F:E2C0   8   8   STZ $1F27
3F:E2C3   8   8   STZ $1F28
3F:E2C6   8   8   STZ $1F29         ; Clear $1F29, allowing positive-status children to update again.
3F:E2C9   8   8   STZ $1F2A
3F:E2CC   8   8   STZ $1F2B
3F:E2CF   8   8   LDA #$01
3F:E2D1   8   8   STA $00           ; Set the owner status to 1.
```

### 80:C0C7

Alternate owner initialization

```asm
; Source    M   X   Instruction       Interpretation
80:C0C7   8   8   STZ $18
80:C0C9   8   8   LDA #$FF
80:C0CB   8   8   STA $10
80:C0CD   8   8   LDA #$39
80:C0CF   8   8   STA $11
80:C0D1   8   8   LDA $1F18         ; Use $1F18 in the owner setup.
80:C0D4   8   8   TAX
80:C0D5   8   8   LDA $9BDB,X
80:C0D8   8   8   STA $16
80:C0DA   8   8   LDA $1F18
80:C0DD   8   8   ASL A
80:C0DE   8   8   TAX
80:C0DF   8   8   REP #$20
80:C0E1  16   8   LDA $9BCB,X
80:C0E4  16   8   STA $31
80:C0E6  16   8   LDA $9BE3,X
80:C0E9  16   8   STA $0C
80:C0EB  16   8   LDA #$0080
80:C0EE  16   8   STA $05           ; Owner X = 128.
80:C0F0  16   8   LDA #$0070
80:C0F3  16   8   STA $08           ; Owner Y = 112.
80:C0F5  16   8   SEP #$20
80:C0F7   8   8   LDA ($0C)
80:C0F9   8   8   AND #$3F
80:C0FB   8   8   JSL $04B967
80:C0FF   8   8   LDA $31
80:C101   8   8   ORA $32
80:C103   8   8   BEQ $80:C109
80:C105   8   8   JSL $04BCA2
80:C109   8   8   LDA #$02
80:C10B   8   8   STA $12
80:C10D   8   8   LDA #$17
80:C10F   8   8   STA $00C1
80:C112   8   8   STZ $00C9
80:C115   8   8   LDA #$90
80:C117   8   8   STA $00CA
80:C11A   8   8   LDA #$1F
80:C11C   8   8   STA $35           ; Initialize +$35.
80:C11E   8   8   JSL $01819A
```

### 80:C122

Alternate request gate

```asm
; Source    M   X   Instruction       Interpretation
80:C122   8   8   LDA #$02
80:C124   8   8   STA $00D4
80:C127   8   8   LDA $1F18         ; Only value zero selects the reciprocal constructor.
80:C12A   8   8   BNE $80:C130
80:C12C   8   8   JSL $018156       ; Request the effect with this separate owner.
80:C130   8   8   RTS
```

## Sources

- `docs/bosses/review/X3-BlastHornet.md`
- `docs/bosses/review/X3-BlastHornet-details.md`
- `docs/bosses/encounters/X3-BlastHornet.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Bosses.X3/BlastHornet.cs`
- `XSharp.Bosses.X3/Controllers/BlastHornetControl.cs`
- `docs/parity/native-code/x3/x3-stage-route.md`
- `docs/parity/native-code/x3/x3-service-04bca2.md`

## Open questions

- Zero family 1 placements does not exclude runtime creation. The ID is local to $F527. The same constant written at $01:C159, $05:92D3 or $08:9C79 follows allocation from different pools. Hornet's $21 projectiles use child +$38 rather than this effect's +$1E.
- Of the two constructors, only the body path checks allocation failure. $01:815A proceeds directly to initialization. No observed runtime evidence establishes entry to the latter path under pool exhaustion or whether its caller guarantees capacity.
- Static analysis only. The copied link has no local occupancy or parent identity guard. No actual update ordering across all game modes, reuse of a freed parent, or rendered results were measured.
- Family 3 $53/00 has default placements in $01 (index 123, 8096,2208) and $0C (index 83, 3968,1152). Module.cs excludes stage 12 in the standard factory. The $80:C12C caller instead initializes a separate owner at (128,112) and tests $1F18 for zero. Its exact scene and visibility were not established.
- BlastHornetControl.Loading emits SpawnEntryEffect once based on EffectSlotFree. BlastHornet.cs supplies Engine.Entities.Count < Consts.MAX_ENTITIES, then tracks wings with a local Boolean and age, suppressing drawing by phase and current body pose. Exhaustion of the native forty-slot pool and restricted-update persistence are distinct conditions to replay. The separate native child does not consult body pose before dispatch.
- Optional --complete in test_x3_stage_preview.py verifies the $00:C0C7 mirror of this alternate owner for stages 1..8. At $00:C0FB the observed +$31, +$16 and +$0C match the three table reads for each $1F18. Only stage 1 selects the $01:8156 request at $00:C12C by testing the zero-based selector. This is a presentation controller with D=$0D18. It does not establish available effect slots in a live Blast Hornet encounter. The $05 pointers are conditional table bases, not a claim that every row is dereferenced.
