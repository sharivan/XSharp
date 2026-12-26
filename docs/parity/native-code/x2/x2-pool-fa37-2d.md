# X2 — Sigma Virus owns projectile ID $2D as a moving contact column

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. The $FA37 selector $2D belongs to the eight-slot $1318 pool, outside the placement families. The type 3 controller $5E identified as Sigma Virus by the boss catalog requests the column on its ninth setup decrement, records its slot address at $0892 and advances even on allocation failure. The owner counts 105 sweep updates. The child has no local movement or lifetime timer. It initializes once, then tests contact. The owner copies X during the sweep, leaves Y at the original spawn offset of +64, and clears the slot on timeout or a separate cleanup path. The static ownership chain is distinct from unrelated $2D writes in the $1818 and $0D18 pools.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile at $1318 + $40 * slot | +$00 | 1 | Positive header one is chosen after the allocator finds a zero word. Held scans skip logic for a positive header. | `00:DB21`, `2A:DB49`, `80:D188`, `00:DB69` |
| Projectile at $1318 + $40 * slot | +$01 | 1 | Byte offset into two local words. The required free header word makes this zero on allocation. Two increments arm contact on a later update. | `02:DF4F`, `02:DF6B`, `02:DF6D` |
| Projectile at $1318 + $40 * slot | +$05 | 2 | Integer X copied from the owner on spawn and linked sweep updates. Copied into +$22 by the ordinary scan. | `2A:DB55`, `2A:D5AE`, `80:D1AC`, `80:D1AE` |
| Projectile at $1318 + $40 * slot | +$08 | 2 | Integer Y initialized to owner Y plus 64. No Y update is present in the child or the reviewed sweep copy. | `2A:DB59`, `2A:DB5B`, `2A:DB5E`, `80:D1B0`, `08:D889` |
| Projectile at $1318 + $40 * slot | +$0A | 1 | Projectile ID $2D selects the FA37 word and the meter increment row. | `2A:DB4E`, `80:D1BA`, `08:D99E`, `08:D9AC` |
| Projectile at $1318 + $40 * slot | +$0E | 1 | Nonzero is required for contact. The initialized value one does not request held presentation. | `02:DF5B`, `08:D758`, `80:D191` |
| Projectile at $1318 + $40 * slot | +$20 | 2 | Descriptor assembled from two separate byte stores. Under DBR $06 it resolves to $06E20E with zero center offsets and half-extents 8 horizontal and 64 vertical. | `02:DF65`, `02:DF69`, `08:D866`, `08:D89E`, `08:D8A5`, `08:D8B0` |
| Projectile at $1318 + $40 * slot | +$26 | 1 | Raw strength six. Player response uses either six or four depending on the reduction flag. Alternate target paths subtract six directly. | `02:DF61`, `08:D963`, `08:D979`, `08:DA5B`, `08:DA84` |
| Projectile at $1318 + $40 * slot | +$27 | 1 | Contact enabled by a nonzero value. Initialized to one. | `02:DF5D`, `08:D754`, `08:D756` |
| Type 3 owner $5E | +$02 | 1 | Combat offset $0C selects the sweep. During terminal lifetime, offset four takes the alternate cleanup path. | `2A:D1C5`, `2A:D1C7`, `2A:D679`, `2A:D67B` |
| Type 3 owner $5E | +$03 | 1 | Nine subphases at offsets zero through $10. Setup $0C attempts allocation, $0E sweeps and $10 returns to action two. | `2A:D469`, `2A:D584`, `2A:D61F`, `2A:D636` |
| Type 3 owner $5E | +$13 | 1 | Direction index zero or one according to the sign of the low integer X byte. DBR $06 gives movement operands +448 and -448 in 8.8 units. | `2A:D49B`, `2A:D49F`, `2A:D4A1`, `2A:D599`, `2A:D5A2` |
| Type 3 owner $5E | +$39 | 1 | Shared phase timer. After positioning, eight eligible calls precede reloading $69. That value counts 105 sweep steps including the final release step, even without a child. | `2A:D53C`, `2A:D54E`, `2A:D55B`, `2A:D618`, `2A:D61C` |
| Type 3 owner $5E | +$3A | 1 | Auxiliary eight-call cadence active with a nonzero projectile link. Initialized at zero and reloaded to seven on underflow. | `2A:D57C`, `2A:D5B6`, `2A:D5BC` |
| Absolute low WRAM | $0892 | 2 | Address of the linked projectile during this attack. Cleared before search and written only on success. Cleanup takes any nonzero word directly as D without testing ID or clearing the saved word. Other actors can reuse the same absolute address. | `2A:DB35`, `2A:DB46`, `2A:D5A7`, `2A:DCE2`, `2A:DCE8` |
| Absolute low WRAM | $0898 | 1 | Pre-spawn delay starts at zero, reaches $F7 on the ninth decrement and increases toward zero during recovery. | `2A:D567`, `2A:D575`, `2A:D578`, `2A:D62A` |
| Absolute low WRAM | $1F26 | 1 | Projectile hold. A nonzero value favors restricted scanning. | `80:D169`, `80:D197`, `80:D19A` |
| Absolute low WRAM | $1FD0 | 1 | Bit two admits the player strength reduction and potential meter update. | `08:D981`, `08:D984`, `08:D986`, `08:D9CC` |
| Absolute low WRAM | $1FCA | 2 | Meter with lower 14 bits as the counter. The projectile increment is $80 under DBR $06. The charge branch clamps to $1C00 and sets both high bits. | `08:D990`, `08:D9AC`, `08:D9C1`, `08:D9C7` |
| Absolute low WRAM | $09FF | 1 | Player HP in bits zero through six. Subtraction saturates at zero for the reviewed strengths and sets the high marker. | `08:D9E0`, `08:D9E6`, `08:D9F0`, `08:D9FF` |
| Absolute low WRAM | $0CEF | 1 | Alternate target HP-like byte. Low seven bits are reduced by raw strength before setting bit seven. | `08:DA55`, `08:DA5B`, `08:DA67`, `08:DA7E`, `08:DA84`, `08:DA90` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FB7A` | `4F DF 02` | encoded | `02:DF4F` | `80:FB79` | Controller for ID $2D. |
| `80:FA91` | `79 FB` | `80` | `80:FB79` | `80:D1BE` | Offset $5A. ID $2D in the program-bank word table. |
| `02:DF55` | `59 DF` | `02` | `02:DF59` | `02:DF51` | Offset $00. Arm the contact column. |
| `02:DF57` | `70 DF` | `02` | `02:DF70` | `02:DF51` | Offset $02. Test contact. |
| `80:FC4A` | `30 FE` | `80` | `80:FE30` | `80:D225` | Offset $BC. Type 3 ID $5E supplies the owner logic. |
| `2A:D0DF` | `C1 D1` | `2A` | `2A:D1C1` | `2A:D0D6` | Offset $02. Combat. |
| `2A:D0E1` | `74 D6` | `2A` | `2A:D674` | `2A:D0D6` | Offset $04. Terminal owner phase. |
| `2A:D1E9` | `69 D4` | `2A` | `2A:D469` | `2A:D1C7` | Offset $0C. Column attack. |
| `2A:D46E` | `80 D4` | `2A` | `2A:D480` | `2A:D46B` | Offset $00. Prepare. |
| `2A:D470` | `88 D4` | `2A` | `2A:D488` | `2A:D46B` | Offset $02. Choose the side. |
| `2A:D472` | `FA D4` | `2A` | `2A:D4FA` | `2A:D46B` | Offset $04. Prepare movement. |
| `2A:D474` | `21 D5` | `2A` | `2A:D521` | `2A:D46B` | Offset $06. Wait for positioning. |
| `2A:D476` | `43 D5` | `2A` | `2A:D543` | `2A:D46B` | Offset $08. Arm the sweep length. |
| `2A:D478` | `62 D5` | `2A` | `2A:D562` | `2A:D46B` | Offset $0A. Wait for the last busy flag. |
| `2A:D47A` | `6F D5` | `2A` | `2A:D56F` | `2A:D46B` | Offset $0C. Delay and request the slot. |
| `2A:D47C` | `89 D5` | `2A` | `2A:D589` | `2A:D46B` | Offset $0E. Sweep and own the release timer. |
| `2A:D47E` | `24 D6` | `2A` | `2A:D624` | `2A:D46B` | Offset $10. Recover and exit. |
| `2A:D6AC` | `04 D7` | `2A` | `2A:D704` | `2A:D67B` | Offset $04. Alternate cleanup under the player flag. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Snapshot before projectile dispatch. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Restricted entry. |
| `2A:E581` | `E5 DA 00` | encoded | `00:DAE5` | `2A:E580` | Attempt owner creation. |
| `80:FE31` | `D4 D0 2A` | encoded | `2A:D0D4` | `80:FE30` | Owner bridge. |
| `2A:D57F` | `33 DB` | `2A` | `2A:DB33` | `2A:D57E` | Request the contact column. |
| `2A:DB41` | `1C DB 00` | encoded | `00:DB1C` | `2A:DB40` | Projectile search. |
| `2A:D61D` | `E0 DC` | `2A` | `2A:DCE0` | `2A:D61C` | Release at timeout. |
| `2A:D718` | `E0 DC` | `2A` | `2A:DCE0` | `2A:D717` | Release during terminal phase. |
| `2A:DCEC` | `67 DB 00` | encoded | `00:DB67` | `2A:DCEB` | Clear the child. |
| `02:DF71` | `52 D7 08` | encoded | `08:D752` | `02:DF70` | Contact test. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Player overlap. |
| `08:D775` | `63 D9` | `08` | `08:D963` | `08:D774` | Apply player response. |
| `08:D785` | `65 D8 08` | encoded | `08:D865` | `08:D784` | Alternate overlap. |
| `08:D790` | `72 DA` | `08` | `08:DA72` | `08:D78F` | Alternate nonzero ID. |
| `08:D793` | `28 DA` | `08` | `08:DA28` | `08:D792` | Alternate zero ID. |
| `08:D9CD` | `15 DA` | `08` | `08:DA15` | `08:D9CC` | Conditional strength adjustment. |
| `2A:D4A9` | `B0 DA` | `06` | `06:DAB0` | `2A:D4A8` | Two target X words $0E24 and $0EDC. |
| `2A:D5A3` | `C4 DA` | `06` | `06:DAC4` | `2A:D5A2` | Two signed 8.8 movement operands selected by twice the side. |
| `2A:D5FF` | `57 DB` | `06` | `06:DB57` | `2A:D5FE` | Destination words $097E and $098E for the packed bounds. |
| `08:D9AD` | `E6 B0` | `06` | `06:B0E6` | `08:D9AC` | Charge increments indexed by twice the projectile ID. $2D selects $06B140. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Projectile scan over eight $40-byte slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318
80:D15F  16   8   TCD               ; Install the direct page from the 16-bit slot base.
80:D160  16   8   SEP #$30          ; Use byte registers for header tests and local selectors.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; An empty byte skips dispatch.
80:D166   8   8   JSR $D1AA         ; Snapshot coordinates and call the slot handler.
80:D169   8   8   LDA $1F26         ; Check whether normal scanning should continue.
80:D16C   8   8   BNE $80:D197
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040
80:D174  16   8   CMP #$1518        ; Stop before $1518.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted projectile scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Ignore an empty header.
80:D188   8   8   BPL $80:D18F      ; The producer sets the header to one, so this path normally skips its logic.
80:D18A   8   8   JSR $D1B4         ; Only negative headers use the restricted update entry.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Restricted presentation and common hold handoff.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Bit 7 of +$0E must be set for presentation. The column initializes it to zero.
80:D193   8   8   JSL $00D859
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; A released hold resumes ordinary progression.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040        ; Use the same $40-byte stride.
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Snapshot and dispatch through the bank-$80 projectile directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Previous integer X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Previous integer Y.
80:D1B4  16   8   SEP #$20          ; Restricted updates enter after the copies.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Discard bit 7 before running the handler.
80:D1BA   8   8   LDA $0A           ; Load the projectile ID and double it.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; ID $2D selects word $80FA91.
```

### 80:FB79

Program-bank bridge for ID $2D.

```asm
; Source    M   X   Instruction       Interpretation
80:FB79   8   8   JSL $02DF4F       ; Enter the assigned controller by long call with its record in D.
80:FB7D   8   8   RTS               ; Return to the slot loop.
```

### 02:DF4F

Two-state projectile entry.

```asm
; Source    M   X   Instruction       Interpretation
02:DF4F   8   8   LDX $01           ; Read the even routine byte directly.
02:DF51   8   8   JSR ($DF55,X)     ; Call one of two word targets in bank $02.
02:DF54   8   8   RTL               ; Return without local movement, presentation or a camera test.
```

### 02:DF59

Initialize without testing contact on the same update.

```asm
; Source    M   X   Instruction       Interpretation
02:DF59   8   8   LDA #$01
02:DF5B   8   8   STA $0E           ; Set the low flag to one with bit 7 clear.
02:DF5D   8   8   STA $27           ; Enable the shared contact gate.
02:DF5F   8   8   LDA #$06
02:DF61   8   8   STA $26           ; Raw contact strength six.
02:DF63   8   8   LDA #$0E
02:DF65   8   8   STA $20           ; Write low descriptor byte $0E.
02:DF67   8   8   LDA #$E2
02:DF69   8   8   STA $21           ; Write high descriptor byte $E2.
02:DF6B   8   8   INC $01           ; Two increments advance state zero to two.
02:DF6D   8   8   INC $01
02:DF6F   8   8   RTS               ; Return before contact.
```

### 02:DF70

Repeated contact check.

```asm
; Source    M   X   Instruction       Interpretation
02:DF70   8   8   JSL $08D752       ; The shared routine handles the player or alternate target.
02:DF74   8   8   RTS               ; Ignore the returned accumulator and retain the slot.
```

### 00:DB1C

Projectile allocation search.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; First projectile slot.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Only a zero header word is eligible.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Add one record stride.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Loop below the exclusive limit.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns Z clear with X still wide.
00:DB35   8  16   RTL
```

### 00:DAFF

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Force byte A and set Z. X retains the free address as a word.
00:DB01   8  16   RTL
```

### 2A:DB33

Reset owner scratch before attempting a projectile allocation.

```asm
; Source    M   X   Instruction       Interpretation
2A:DB33   8   8   REP #$20
2A:DB35  16   8   STZ $0892         ; Clear the entire previous link word.
2A:DB38  16   8   STZ $097E         ; Clear two additional words before the request.
2A:DB3B  16   8   STZ $098E
2A:DB3E  16   8   SEP #$20
2A:DB40   8   8   JSL $00DB1C       ; Returns with byte A and word X.
```

### 2A:DB44

Initialize an independent projectile and retain the address globally.

```asm
; Source    M   X   Instruction       Interpretation
2A:DB44   8  16   BNE $2A:DB6F      ; Failure skips the slot writes and three success flags.
2A:DB46   8  16   STX $0892         ; Retain the projectile slot in a shared word.
2A:DB49   8  16   INC $0000,X       ; Increment zero to one. The high header byte remains zero for initialization.
2A:DB4C   8  16   LDA #$2D
2A:DB4E   8  16   STA $000A,X       ; Assign projectile ID $2D.
2A:DB51   8  16   REP #$20
2A:DB53  16  16   LDA $05
2A:DB55  16  16   STA $0005,X       ; Copy owner integer X.
2A:DB58  16  16   CLC
2A:DB59  16  16   LDA $08
2A:DB5B  16  16   ADC #$0040        ; Offset owner integer Y by 64.
2A:DB5E  16  16   STA $0008,X       ; Write the initial center of the column.
2A:DB61  16  16   SEP #$30
2A:DB63   8   8   LDA #$01
2A:DB65   8   8   STA $08E6         ; Set $08E6, $08ED and $00C4 to one on success.
2A:DB68   8   8   STA $08ED
2A:DB6B   8   8   STA $00C4
2A:DB6E   8   8   RTS
```

### 2A:DB6F

Pool exhaustion returns without a live link.

```asm
; Source    M   X   Instruction       Interpretation
2A:DB6F   8  16   SEP #$10          ; Return to byte indexes. $0892 is still zero.
2A:DB71   8   8   RTS
```

### 2A:D56F

Subtract one from the setup byte and spawn only below $F8.

```asm
; Source    M   X   Instruction       Interpretation
2A:D56F   8   8   CLC
2A:D570   8   8   LDA $0898
2A:D573   8   8   ADC #$FF          ; Byte addition with $FF and carry clear subtracts one modulo 256.
2A:D575   8   8   STA $0898
2A:D578   8   8   CMP #$F8
2A:D57A   8   8   BCS $2A:D588      ; Starting from zero, values $FF through $F8 wait. The ninth result $F7 proceeds.
2A:D57C   8   8   STZ $3A           ; Clear the auxiliary countdown.
2A:D57E   8   8   JSR $DB33         ; Try to obtain the column slot.
2A:D581   8   8   STZ $08AA         ; Clear the cadence byte regardless of success.
2A:D584   8   8   INC $03           ; Advance subphase by two even if the slot pool is full.
2A:D586   8   8   INC $03
2A:D588   8   8   RTS
```

### 2A:D589

Sweep the parent and conditionally copy X to the child.

```asm
; Source    M   X   Instruction       Interpretation
2A:D589   8   8   DEC $08AA
2A:D58C   8   8   BPL $2A:D599      ; Skip the command while the decremented byte is nonnegative.
2A:D58E   8   8   LDA #$08
2A:D590   8   8   STA $08AA         ; Reload eight after underflow.
2A:D593   8   8   LDA #$77
2A:D595   8   8   JSL $00851E
2A:D599   8   8   LDA $13           ; Use twice +$13 as a word-table offset.
2A:D59B   8   8   ASL A
2A:D59C   8   8   TAX
2A:D59D   8   8   REP #$30
2A:D59F  16  16   CLC
2A:D5A0  16  16   LDA $04
2A:D5A2  16  16   ADC $DAC4,X       ; At DBR $06 offsets zero and two supply $01C0 and $FE40.
2A:D5A5  16  16   STA $04           ; Update the fraction and low X byte of the owner.
2A:D5A7  16  16   LDX $0892         ; Look up the retained address.
2A:D5AA  16  16   BEQ $2A:D5B1      ; A null link suppresses the copy.
2A:D5AC  16  16   LDA $05
2A:D5AE  16  16   STA $0005,X       ; Copy current integer X only. Child Y remains the spawn coordinate.
2A:D5B1  16  16   TXA
2A:D5B2  16  16   SEP #$30
2A:D5B4   8   8   BEQ $2A:D610      ; Z from the 16-bit TXA survives SEP. Skip auxiliary work if there is no link.
```

### 2A:D610

The same owner countdown advances with or without a child.

```asm
; Source    M   X   Instruction       Interpretation
2A:D610   8   8   LDA $08A6
2A:D613   8   8   EOR #$02
2A:D615   8   8   STA $08A6         ; Toggle bit one of $08A6.
2A:D618   8   8   DEC $39           ; Decrement the parent timer.
2A:D61A   8   8   BNE $2A:D623      ; Wait until the byte becomes zero.
2A:D61C   8   8   JSR $DCE0         ; Release the projectile if present.
2A:D61F   8   8   INC $03           ; Advance the owner subphase by two.
2A:D621   8   8   INC $03
2A:D623   8   8   RTS
```

### 2A:DCE0

Release the linked slot using a temporary direct page.

```asm
; Source    M   X   Instruction       Interpretation
2A:DCE0   8   8   REP #$20
2A:DCE2  16   8   LDA $0892         ; Read the global address as a word.
2A:DCE5  16   8   BEQ $2A:DD01      ; A null address skips release and flag changes.
2A:DCE7  16   8   PHD
2A:DCE8  16   8   TCD               ; Use the child address as D.
2A:DCE9  16   8   SEP #$30
2A:DCEB   8   8   JSL $00DB67       ; Clear only the selected slot words.
2A:DCEF   8   8   PLD               ; Restore owner D.
2A:DCF0   8   8   STZ $08E6         ; Clear $08E6 and $08ED.
2A:DCF3   8   8   STZ $08ED
2A:DCF6   8   8   LDA $00C4
2A:DCF9   8   8   AND #$ED          ; Clear bits one and four of $00C4. This does not clear bit zero.
2A:DCFB   8   8   STA $00C4
2A:DCFE   8   8   LDA #$FF          ; Return $FF on the non-null path. The saved pointer itself remains in $0892.
2A:DD00   8   8   RTS
```

### 2A:DD01

Null-link cleanup.

```asm
; Source    M   X   Instruction       Interpretation
2A:DD01  16   8   SEP #$30          ; Restore byte widths and return.
2A:DD03   8   8   RTS
```

### 00:DB67

Slot clear for the linked projectile.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Reset header and routine.
00:DB6B  16   8   STZ $02           ; Reset secondary state.
00:DB6D  16   8   STZ $0E           ; Clear the contact and presentation word.
00:DB6F  16   8   STZ $2C           ; Clear the auxiliary word at +$2C.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 08:D752

Common contact gate and ordinary player path.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Zero +$27 exits immediately.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Require nonzero +$0E.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; A global hold also suppresses contact.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Either player status byte can redirect the target.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8        ; Ordinary player record.
08:D76E   8  16   JSL $08D865       ; Carry reports rectangle overlap.
08:D772   8  16   BCC $08:D795      ; A miss returns zero.
08:D774   8  16   JMP $D963         ; A hit enters player response with byte A and word indexes.
```

### 08:D777

Alternate contact target.

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8
08:D77A   8  16   BEQ $08:D795      ; Require an active $0CC8 record.
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795      ; Skip if its +$30 is already nonzero.
08:D781   8  16   LDX #$0CC8
08:D784   8  16   JSL $08D865       ; Compare against the alternate record.
08:D788   8  16   BCC $08:D795      ; A miss returns zero.
08:D78A   8  16   LDA $0CD2         ; Its ID selects the response path.
08:D78D   8  16   BEQ $08:D792
08:D78F   8  16   JMP $DA72         ; Nonzero ID.
```

### 08:D792

Zero-ID alternate target.

```asm
; Source    M   X   Instruction       Interpretation
08:D792   8  16   JMP $DA28         ; Use the response that also writes a signed horizontal value.
```

### 08:D795

No eligible contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; Return byte indexes with A zero.
08:D797   8   8   LDA #$00
08:D799   8   8   RTL
```

### 08:D7D0

Disabled contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0   8  16   SEP #$30          ; Normalize both widths and return zero.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:D865

Require the source rectangle.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; Fetch the two-byte descriptor at +$20.
08:D868   8  16   BNE $08:D86D
08:D86A   8  16   PLY
08:D86B   8  16   CLC               ; A null pointer is an immediate miss.
08:D86C   8  16   RTL
```

### 08:D86D

Require the target rectangle.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; Fetch the indexed target descriptor.
08:D870   8  16   BNE $08:D875
08:D872   8  16   PLY
08:D873   8  16   CLC               ; Null also misses.
08:D874   8  16   RTL
```

### 08:D875

Compare source and target rectangles along both axes.

```asm
; Source    M   X   Instruction       Interpretation
08:D875   8  16   REP #$20
08:D877  16  16   PHX
08:D878  16  16   LDA $0005,X       ; Copy target X and Y to scratch.
08:D87B  16  16   STA $0004
08:D87E  16  16   LDA $0008,X
08:D881  16  16   STA $0006
08:D884  16  16   LDA $05           ; Copy the column center.
08:D886  16  16   STA $000C
08:D889  16  16   LDA $08
08:D88B  16  16   STA $000E
08:D88E  16  16   SEP #$20
08:D890   8  16   LDA $0011,X       ; Retain target and source attribute bytes.
08:D893   8  16   STA $0008
08:D896   8  16   LDA $11
08:D898   8  16   STA $0009
08:D89B   8  16   LDY $0020,X       ; Index the target shape with Y and the source shape with X.
08:D89E   8  16   LDX $20
08:D8A0   8  16   PHD
08:D8A1   8  16   PEA $0000
08:D8A4   8  16   PLD               ; Use page zero temporarily.
08:D8A5   8  16   LDA $0002,X       ; Add horizontal half-extents as bytes. The column contributes eight.
08:D8A8   8  16   CLC
08:D8A9   8  16   ADC $0002,Y
08:D8AC   8  16   STA $00
08:D8AE   8  16   STZ $01
08:D8B0   8  16   LDA $0003,X       ; Add vertical half-extents. The column contributes 64.
08:D8B3   8  16   CLC
08:D8B4   8  16   ADC $0003,Y
08:D8B7   8  16   STA $02
08:D8B9   8  16   STZ $03
08:D8BB   8  16   REP #$21
08:D8BD  16  16   LDA $0000,Y       ; Sign-extend the target horizontal offset.
08:D8C0  16  16   AND #$00FF
08:D8C3  16  16   BIT #$0080
08:D8C6  16  16   BEQ $08:D8CB
08:D8C8  16  16   ORA #$FF00
08:D8CB  16  16   BIT $07
08:D8CD  16  16   BVC $08:D8D3      ; Use the target orientation bit to decide whether to negate the offset.
08:D8CF  16  16   EOR #$FFFF
08:D8D2  16  16   INC A
08:D8D3  16  16   STA $0A
08:D8D5  16  16   STZ $10
08:D8D7  16  16   LDA $0000,X       ; The source horizontal offset is zero for $06E20E.
08:D8DA  16  16   AND #$00FF
08:D8DD  16  16   BIT #$0080
08:D8E0  16  16   BEQ $08:D8E5
08:D8E2  16  16   ORA #$FF00
08:D8E5  16  16   BIT $08
08:D8E7  16  16   BVC $08:D8ED
08:D8E9  16  16   EOR #$FFFF
08:D8EC  16  16   INC A
08:D8ED  16  16   ADC $0C           ; Form the adjusted source center.
08:D8EF  16  16   SEC
08:D8F0  16  16   SBC $04
08:D8F2  16  16   SEC
08:D8F3  16  16   SBC $0A           ; Subtract the adjusted target center.
08:D8F5  16  16   BPL $08:D8FD      ; Negate negative differences to obtain ordinary absolute distance.
08:D8F7  16  16   DEC $10
08:D8F9  16  16   EOR #$FFFF
08:D8FC  16  16   INC A
08:D8FD  16  16   STA $04
08:D8FF  16  16   LDA $00
08:D901  16  16   SEC
08:D902  16  16   SBC $04           ; Carry set includes equality with the sum of horizontal extents.
08:D904  16  16   INC A
08:D905  16  16   STA $04
08:D907  16  16   BIT $0F
08:D909  16  16   BMI $08:D90F
08:D90B  16  16   EOR #$FFFF
08:D90E  16  16   INC A
08:D90F  16  16   STA $00
08:D911  16  16   BCC $08:D958      ; Borrow rejects before any vertical test.
08:D913  16  16   LDA $0001,Y       ; Obtain the signed vertical offset of the target.
08:D916  16  16   AND #$00FF
08:D919  16  16   BIT #$0080
08:D91C  16  16   BEQ $08:D921
08:D91E  16  16   ORA #$FF00
08:D921  16  16   STA $0A
08:D923  16  16   STZ $10
08:D925  16  16   LDA $0001,X       ; The column has zero vertical offset.
08:D928  16  16   AND #$00FF
08:D92B  16  16   BIT #$0080
08:D92E  16  16   BEQ $08:D933
08:D930  16  16   ORA #$FF00
08:D933  16  16   CLC
08:D934  16  16   ADC $0E
08:D936  16  16   SEC
08:D937  16  16   SBC $06
08:D939  16  16   SEC
08:D93A  16  16   SBC $0A           ; Compute the vertical difference.
08:D93C  16  16   BPL $08:D944
08:D93E  16  16   DEC $10
08:D940  16  16   EOR #$FFFF
08:D943  16  16   INC A
08:D944  16  16   STA $06
08:D946  16  16   LDA $02
08:D948  16  16   SEC
08:D949  16  16   SBC $06           ; Subtract distance from the sum of vertical extents. Equality passes.
08:D94B  16  16   INC A
08:D94C  16  16   STA $06
08:D94E  16  16   BIT $0F
08:D950  16  16   BMI $08:D956
08:D952  16  16   EOR #$FFFF
08:D955  16  16   INC A
08:D956  16  16   STA $02
08:D958  16  16   SEP #$20          ; Carry survives the width change and register restores.
08:D95A   8  16   PLD
08:D95B   8  16   PLX
08:D95C   8  16   PLY
08:D95D   8  16   RTL
```

### 08:D95E

Accepted contact without positive damage.

```asm
; Source    M   X   Instruction       Interpretation
08:D95E   8  16   SEP #$10          ; Return one with byte indexes.
08:D960   8   8   LDA #$01
08:D962   8   8   RTL
```

### 08:D963

Player response and conditional damage adjustment.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26
08:D965   8  16   BEQ $08:D95E      ; Zero strength exits without the health write.
08:D967   8  16   BMI $08:D95E      ; Negative strengths use that exit too.
08:D969   8  16   INC $0A08         ; Increase the player status bytes.
08:D96C   8  16   INC $0A62
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B         ; Request action $8E.
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D
08:D979   8  16   LDA $26
08:D97B   8  16   STA $0000         ; Store the raw strength in scratch.
08:D97E   8  16   STZ $0001
08:D981   8  16   LDA $1FD0
08:D984   8  16   BIT #$04
08:D986   8  16   BEQ $08:D9CF      ; If $1FD0 bit two is clear, skip the adjustment entirely.
08:D988   8  16   REP #$20
08:D98A  16  16   TDC
08:D98B  16  16   CMP #$1318        ; A column slot is at or above the $1318 threshold.
08:D98E  16  16   BCC $08:D9CA
08:D990  16  16   LDA $1FCA
08:D993  16  16   AND #$3FFF
08:D996  16  16   CMP #$1C00
08:D999  16  16   BCS $08:D9CA      ; A full masked meter bypasses the added charge but still runs the reduction.
08:D99B  16  16   INC $0001
08:D99E  16  16   LDA $0A
08:D9A0  16  16   AND #$00FF        ; Double the projectile ID for a word lookup.
08:D9A3  16  16   ASL A
08:D9A4  16  16   TAY
08:D9A5  16  16   LDA $1FCA
08:D9A8  16  16   AND #$3FFF
08:D9AB  16  16   CLC
08:D9AC  16  16   ADC $B0E6,Y       ; Under DBR $06, ID $2D adds the word $0080 at $06B140.
08:D9AF  16  16   CMP #$1C00
08:D9B2  16  16   BCC $08:D9C4      ; If reaching the cap, change the scratch command selector and clamp the meter.
08:D9B4  16  16   DEC $0001
08:D9B7  16  16   DEC $0001
08:D9BA  16  16   LDA #$0018
08:D9BD  16  16   JSL $008549
08:D9C1  16  16   LDA #$1C00
08:D9C4  16  16   ORA #$C000
08:D9C7  16  16   STA $1FCA         ; Publish the meter with the high flags set.
08:D9CA  16  16   SEP #$20
08:D9CC   8  16   JSR $DA15         ; Reduce the raw strength six to four on the bit-two path.
08:D9CF   8  16   LDA $0001
08:D9D2   8  16   BMI $08:D9E0      ; Negative scratch selector skips the next command.
08:D9D4   8  16   BEQ $08:D9DA
08:D9D6   8  16   LDA #$0E
08:D9D8   8  16   BRA $08:D9DC
```

### 08:D9DA

Issue a response command before applying damage.

```asm
; Source    M   X   Instruction       Interpretation
08:D9DA   8  16   LDA #$0D
08:D9DC   8  16   JSL $008549       ; Both nonnegative selector cases call the same service.
```

### 08:D9E0

Apply player health loss and choose the reaction side.

```asm
; Source    M   X   Instruction       Interpretation
08:D9E0   8  16   LDA $09FF
08:D9E3   8  16   AND #$7F          ; Strip bit seven from player health.
08:D9E5   8  16   SEC
08:D9E6   8  16   SBC $0000         ; Subtract effective strength.
08:D9E9   8  16   STA $09FF
08:D9EC   8  16   BEQ $08:D9F0      ; Zero or a negative result reaches the depleted branch.
08:D9EE   8  16   BPL $08:D9FD
08:D9F0   8  16   STZ $09FF         ; Clamp low health to zero.
08:D9F3   8  16   LDA #$8C
08:D9F5   8  16   STA $0A7B         ; Replace the prior request with $8C.
08:D9F8   8  16   LDA #$80
08:D9FA   8  16   TRB $0A7D
08:D9FD   8  16   LDA #$80
08:D9FF   8  16   TSB $09FF         ; Set the high marker after either health outcome.
08:DA02   8  16   LDA #$00
08:DA04   8  16   LDY $05
08:DA06   8  16   CPY $09DD         ; Compare source X against player X.
08:DA09   8  16   BCC $08:DA0D
08:DA0B   8  16   LDA #$40
08:DA0D   8  16   STA $0A41         ; Select zero on the left or $40 otherwise.
08:DA10   8  16   SEP #$10
08:DA12   8   8   LDA #$01
08:DA14   8   8   RTL
```

### 08:DA15

Conditional strength reduction.

```asm
; Source    M   X   Instruction       Interpretation
08:DA15   8  16   LDA $0000
08:DA18   8  16   DEC A             ; First decrement the positive input.
08:DA19   8  16   CMP #$01
08:DA1B   8  16   BCS $08:DA1F      ; Enforce a minimum of one.
08:DA1D   8  16   LDA #$01
08:DA1F   8  16   CMP #$05
08:DA21   8  16   BCC $08:DA24      ; Values still at least five receive a second decrement.
08:DA23   8  16   DEC A
08:DA24   8  16   STA $0000         ; Six therefore becomes four.
08:DA27   8  16   RTS
```

### 08:DA28

Alternate record with ID zero.

```asm
; Source    M   X   Instruction       Interpretation
08:DA28   8  16   LDA $26
08:DA2A   8  16   BMI $08:DA6F      ; The positive strength of six is eligible.
08:DA2C   8  16   INC $0CF8         ; Mark the target and set its response byte.
08:DA2F   8  16   LDA #$79
08:DA31   8  16   STA $0CEE
08:DA34   8  16   LDA #$00
08:DA36   8  16   LDY $05
08:DA38   8  16   CPY $0CCD         ; Compare centers to select direction.
08:DA3B   8  16   BCC $08:DA3F
08:DA3D   8  16   LDA #$40
08:DA3F   8  16   STA $0CFB
08:DA42   8  16   LDA $26
08:DA44   8  16   CMP #$08
08:DA46   8  16   BCC $08:DA4A      ; The signed displacement magnitude is capped at seven.
08:DA48   8  16   LDA #$07
08:DA4A   8  16   BIT $0CFB
08:DA4D   8  16   BVC $08:DA52
08:DA4F   8  16   EOR #$FF
08:DA51   8  16   INC A
08:DA52   8  16   STA $0D07         ; Write the horizontal response.
08:DA55   8  16   LDA $0CEF
08:DA58   8  16   AND #$7F
08:DA5A   8  16   SEC
08:DA5B   8  16   SBC $26           ; Subtract raw strength directly from the low seven bits of $0CEF.
08:DA5D   8  16   STA $0CEF
08:DA60   8  16   BPL $08:DA65
08:DA62   8  16   STZ $0CEF
08:DA65   8  16   LDA #$80
08:DA67   8  16   TSB $0CEF         ; Mark the updated byte.
08:DA6A   8  16   SEP #$10
08:DA6C   8   8   LDA #$01
08:DA6E   8   8   RTL
```

### 08:DA72

Alternate record with nonzero ID.

```asm
; Source    M   X   Instruction       Interpretation
08:DA72   8  16   LDA $26
08:DA74   8  16   BMI $08:DA98      ; Only a negative strength skips this response.
08:DA76   8  16   INC $0CF8         ; Mark the alternate contact.
08:DA79   8  16   LDA #$79
08:DA7B   8  16   STA $0CEE
08:DA7E   8  16   LDA $0CEF
08:DA81   8  16   AND #$7F
08:DA83   8  16   SEC
08:DA84   8  16   SBC $26           ; Use the same raw subtraction without the displacement write.
08:DA86   8  16   STA $0CEF
08:DA89   8  16   BPL $08:DA8E
08:DA8B   8  16   STZ $0CEF
08:DA8E   8  16   LDA #$80
08:DA90   8  16   TSB $0CEF         ; Mark the updated byte.
08:DA93   8  16   SEP #$10
08:DA95   8   8   LDA #$01
08:DA97   8   8   RTL
```

### 80:D211

Trace the producer through the type 3 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20          ; The owner uses the actor pool, distinct from its projectile.
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; Double the type 3 ID.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Use the bank-$80 word at $FC4A for $5E.
```

### 80:FE30

Type 3 ID $5E bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE30   8   8   JSL $2AD0D4       ; Enter the Sigma Virus controller.
80:FE34   8   8   RTS               ; Return to the actor scan.
```

### 2A:D0D4

Owner lifetime states.

```asm
; Source    M   X   Instruction       Interpretation
2A:D0D4   8   8   LDX $01
2A:D0D6   8   8   JSR ($D0DD,X)     ; Offset two dispatches combat. Offset four includes a separate cleanup.
2A:D0D9   8   8   JSR $DCC7         ; Continue through a shared owner helper.
2A:D0DC   8   8   RTL
```

### 2A:D1C1

Owner combat call chain.

```asm
; Source    M   X   Instruction       Interpretation
2A:D1C1   8   8   JSL $08E2E5
2A:D1C5   8   8   LDX $02           ; Load the action offset.
2A:D1C7   8   8   JSR ($D1DD,X)     ; Offset $0C selects the sweep sequence.
2A:D1CA   8   8   JSR $DA18         ; Post-action helpers run after the selected subphase returns.
2A:D1CD   8   8   JSR $D939
2A:D1D0   8   8   JSR $DB72
2A:D1D3   8   8   JSR $DD04
2A:D1D6   8   8   JSR $DC56
2A:D1D9   8   8   JSR $DCB8
2A:D1DC   8   8   RTS
```

### 2A:D469

Owner column attack table.

```asm
; Source    M   X   Instruction       Interpretation
2A:D469   8   8   LDX $03           ; Byte subphase indexes nine program-bank words.
2A:D46B   8   8   JMP ($D46E,X)     ; The final three offsets create, update and finish the attack.
```

### 2A:D480

First owner subphase.

```asm
; Source    M   X   Instruction       Interpretation
2A:D480   8   8   JSR $DA71         ; Issue the setup call.
2A:D483   8   8   INC $03           ; Advance the subphase by two.
2A:D485   8   8   INC $03
2A:D487   8   8   RTS
```

### 2A:D488

Choose direction and calculate the preliminary positioning timer.

```asm
; Source    M   X   Instruction       Interpretation
2A:D488   8   8   LDA $0888
2A:D48B   8   8   ORA $0889
2A:D48E   8   8   ORA $088A
2A:D491   8   8   BNE $2A:D4F9      ; Wait for all three busy bytes to clear.
2A:D493   8   8   STZ $3C
2A:D495   8   8   STZ $3D
2A:D497   8   8   STZ $3E
2A:D499   8   8   LDX #$00
2A:D49B   8   8   STZ $13           ; Initialize side zero.
2A:D49D   8   8   LDA $05
2A:D49F   8   8   BPL $2A:D4A5      ; Test bit 7 of the low integer X byte.
2A:D4A1   8   8   INC $13           ; Select side one for a negative byte.
2A:D4A3   8   8   LDX #$02
2A:D4A5   8   8   REP #$20
2A:D4A7  16   8   SEC
2A:D4A8  16   8   LDA $DAB0,X       ; Two initial destinations use the side times two.
2A:D4AB  16   8   SBC $05
2A:D4AD  16   8   STA $0884
2A:D4B0  16   8   STA $7F80
2A:D4B3  16   8   SEC
2A:D4B4  16   8   LDA #$0D60
2A:D4B7  16   8   SBC $08           ; Use $0D60 as the Y destination.
2A:D4B9  16   8   STA $0886
2A:D4BC  16   8   STA $7F83
2A:D4BF  16   8   SEP #$20
2A:D4C1   8   8   STZ $7F82
2A:D4C4   8   8   STZ $7F85
2A:D4C7   8   8   LDA #$02
2A:D4C9   8   8   LDY #$15
2A:D4CB   8   8   JSL $7E2683       ; First shared calculation in WRAM.
2A:D4CF   8   8   REP #$20
2A:D4D1  16   8   LDA $7F80
2A:D4D4  16   8   STA $7F81
2A:D4D7  16   8   LDA #$0280
2A:D4DA  16   8   STA $7F83
2A:D4DD  16   8   SEP #$20
2A:D4DF   8   8   STZ $7F80
2A:D4E2   8   8   STZ $7F85
2A:D4E5   8   8   LDA #$02
2A:D4E7   8   8   LDY #$05
2A:D4E9   8   8   JSL $7E2683       ; Second shared calculation in WRAM.
2A:D4ED   8   8   LDA $7F80
2A:D4F0   8   8   BNE $2A:D4F3      ; An output of zero is raised to one.
2A:D4F2   8   8   INC A
2A:D4F3   8   8   STA $39           ; Preliminary wait, independent of the later 105-call sweep.
2A:D4F5   8   8   INC $03
2A:D4F7   8   8   INC $03
2A:D4F9   8   8   RTS
```

### 2A:D4FA

Cache positioning parameters.

```asm
; Source    M   X   Instruction       Interpretation
2A:D4FA   8   8   REP #$20
2A:D4FC  16   8   LDA $0884
2A:D4FF  16   8   STA $7F80         ; Read back the X displacement.
2A:D502  16   8   LDA $0886
2A:D505  16   8   STA $7F83         ; Read back the Y displacement.
2A:D508  16   8   SEP #$20
2A:D50A   8   8   LDA #$02
2A:D50C   8   8   LDY #$1F
2A:D50E   8   8   JSL $7E2683       ; Invoke the WRAM helper for this operation.
2A:D512   8   8   LDA $7F86
2A:D515   8   8   STA $14           ; Preserve its two result bytes at +$14 and +$15.
2A:D517   8   8   LDA $7F87
2A:D51A   8   8   STA $15
2A:D51C   8   8   INC $03
2A:D51E   8   8   INC $03
2A:D520   8   8   RTS
```

### 2A:D521

First two preliminary waits.

```asm
; Source    M   X   Instruction       Interpretation
2A:D521   8   8   REP #$20
2A:D523  16   8   LDA $14
2A:D525  16   8   STA $7F80
2A:D528  16   8   LDA #$0280
2A:D52B  16   8   STA $7F83
2A:D52E  16   8   SEP #$20
2A:D530   8   8   JSR $D9E3         ; Apply the positioning helper.
2A:D533   8   8   DEC $39
2A:D535   8   8   BNE $2A:D542      ; Remain until the preliminary byte reaches zero.
2A:D537   8   8   JSR $DA71
2A:D53A   8   8   LDA #$08
2A:D53C   8   8   STA $39           ; Reload eight for the next phase.
2A:D53E   8   8   INC $03
2A:D540   8   8   INC $03
2A:D542   8   8   RTS
```

### 2A:D543

Load the sweep duration before the column exists.

```asm
; Source    M   X   Instruction       Interpretation
2A:D543   8   8   LDA $0888
2A:D546   8   8   ORA $0889
2A:D549   8   8   ORA $088A
2A:D54C   8   8   BNE $2A:D561      ; Any busy byte pauses this eight-call countdown.
2A:D54E   8   8   DEC $39
2A:D550   8   8   BNE $2A:D561      ; Wait for the eighth eligible decrement.
2A:D552   8   8   LDA #$70
2A:D554   8   8   LDX #$00
2A:D556   8   8   JSR $DA49
2A:D559   8   8   LDA #$69
2A:D55B   8   8   STA $39           ; Set +$39 to $69, or 105. The two following setup phases do not decrement it.
2A:D55D   8   8   INC $03           ; Advance to the final busy check.
2A:D55F   8   8   INC $03
2A:D561   8   8   RTS
```

### 2A:D562

Begin the short pre-spawn countdown.

```asm
; Source    M   X   Instruction       Interpretation
2A:D562   8   8   LDA $0888
2A:D565   8   8   BNE $2A:D56E      ; Wait while the first busy byte is nonzero.
2A:D567   8   8   STZ $0898         ; Start the shared countdown byte at zero.
2A:D56A   8   8   INC $03           ; Advance to the decrement phase.
2A:D56C   8   8   INC $03
2A:D56E   8   8   RTS
```

### 2A:D5B6

Link-dependent auxiliary cadence.

```asm
; Source    M   X   Instruction       Interpretation
2A:D5B6   8   8   DEC $3A
2A:D5B8   8   8   BPL $2A:D5DB      ; Skip while the decremented byte is nonnegative.
2A:D5BA   8   8   LDA #$07
2A:D5BC   8   8   STA $3A           ; Reload seven. With the initial zero this fires on the first and then every eighth linked update.
2A:D5BE   8   8   LDA $08
2A:D5C0   8   8   PHA
2A:D5C1   8   8   LDA $05
2A:D5C3   8   8   PHA
2A:D5C4   8   8   LDX $13
2A:D5C6   8   8   CLC
2A:D5C7   8   8   ADC $DAD8,X       ; Take the side-dependent X displacement.
2A:D5CA   8   8   STA $05
2A:D5CC   8   8   CLC
2A:D5CD   8   8   LDA #$C0
2A:D5CF   8   8   STA $08
2A:D5D1   8   8   JSL $08E0F0       ; Issue the auxiliary call after X has already been copied into the projectile.
2A:D5D5   8   8   PLA
2A:D5D6   8   8   STA $05           ; Restore both temporary low coordinate bytes.
2A:D5D8   8   8   PLA
2A:D5D9   8   8   STA $08
```

### 2A:D5DB

Link-dependent bounds before the common countdown.

```asm
; Source    M   X   Instruction       Interpretation
2A:D5DB   8   8   LDA $09CB
2A:D5DE   8   8   AND #$0F          ; Use the low four bits of the external counter.
2A:D5E0   8   8   TAX
2A:D5E1   8   8   LDA $DAC8,X
2A:D5E4   8   8   STA $00CB
2A:D5E7   8   8   SEC
2A:D5E8   8   8   LDA $05
2A:D5EA   8   8   SBC #$08          ; Left bound from low X minus eight.
2A:D5EC   8   8   XBA
2A:D5ED   8   8   CLC
2A:D5EE   8   8   LDA $05
2A:D5F0   8   8   ADC #$08          ; Right bound from low X plus eight.
2A:D5F2   8   8   XBA
2A:D5F3   8   8   REP #$30
2A:D5F5  16  16   PHA
2A:D5F6  16  16   LDA $08A6
2A:D5F9  16  16   TAY
2A:D5FA  16  16   EOR #$0002
2A:D5FD  16  16   TAX
2A:D5FE  16  16   LDA $DB57,Y       ; Select the destination using the current buffer offset.
2A:D601  16  16   TAY
2A:D602  16  16   PLA
2A:D603  16  16   STA $0000,Y       ; Publish the packed bounds.
2A:D606  16  16   SEP #$20
2A:D608   8  16   LDA $DB53,X
2A:D60B   8  16   STA $08F0
2A:D60E   8  16   SEP #$10          ; Both links and null links continue at the timer.
```

### 2A:D624

Recover the setup byte and return the owner to another action.

```asm
; Source    M   X   Instruction       Interpretation
2A:D624   8   8   CLC
2A:D625   8   8   LDA $0898
2A:D628   8   8   ADC #$01          ; Increment $F7 back toward zero.
2A:D62A   8   8   STA $0898
2A:D62D   8   8   BMI $2A:D638      ; Keep waiting while bit 7 is set.
2A:D62F   8   8   STZ $0898
2A:D632   8   8   LDA #$02
2A:D634   8   8   STA $02           ; Return to owner action two.
2A:D636   8   8   STZ $03           ; Reset the subphase.
2A:D638   8   8   RTS
```

### 2A:D674

Terminal state has a separate cleanup path.

```asm
; Source    M   X   Instruction       Interpretation
2A:D674   8   8   LDA #$7F
2A:D676   8   8   STA $1F4F
2A:D679   8   8   LDX $02           ; Read the terminal phase offset.
2A:D67B   8   8   JSR ($D6A8,X)     ; Offset four reaches the guarded release.
```

### 2A:D704

Alternate release during the terminal state.

```asm
; Source    M   X   Instruction       Interpretation
2A:D704   8   8   LDA $0A03
2A:D707   8   8   BIT #$04
2A:D709   8   8   BEQ $2A:D72C      ; Skip while $0A03 bit two is clear.
2A:D70B   8   8   LDX #$00
2A:D70D   8   8   LDA $09DD
2A:D710   8   8   BMI $2A:D714
2A:D712   8   8   LDX #$40
2A:D714   8   8   STX $0A41         ; Write the reaction direction.
2A:D717   8   8   JSR $DCE0         ; Use the same address-only cleanup as the sweep timeout.
2A:D71A   8   8   JSR $DA71
2A:D71D   8   8   STZ $0898         ; Clear the setup byte.
2A:D720   8   8   STZ $089E
2A:D723   8   8   STZ $089D
2A:D726   8   8   STZ $33
2A:D728   8   8   INC $02           ; Advance the terminal phase.
2A:D72A   8   8   INC $02
2A:D72C   8   8   RTS
```

### 2A:E580

The original $67 controller attempts a body allocation.

```asm
; Source    M   X   Instruction       Interpretation
2A:E580   8   8   JSL $00DAE5       ; Separate actor allocation for $5E. Stage $05 event 50 directly supplies $67.
```

### 2A:E584

Initialize the owner when a body slot is available.

```asm
; Source    M   X   Instruction       Interpretation
2A:E584   8  16   BNE $2A:E59C      ; Failure skips the replacement writes.
2A:E586   8  16   INC $0000,X
2A:E589   8  16   LDA #$5E
2A:E58B   8  16   STA $000A,X       ; Select type 3 ID $5E.
2A:E58E   8  16   REP #$20
2A:E590  16  16   LDA #$0E80
2A:E593  16  16   STA $0005,X       ; Initialize owner X at $0E80.
2A:E596  16  16   LDA #$0D80
2A:E599  16  16   STA $0008,X       ; Initialize owner Y at $0D80.
2A:E59C  16  16   SEP #$30
2A:E59E   8   8   JML $00DB5C       ; The former actor is released on either outcome.
```

### 08:DA6F

Negative-strength alternate exit.

```asm
; Source    M   X   Instruction       Interpretation
08:DA6F   8  16   SEP #$90          ; Return with N set and byte indexes. Strength six does not use this path.
08:DA71   8   8   RTL
```

### 08:DA98

Negative-strength alternate exit for nonzero ID.

```asm
; Source    M   X   Instruction       Interpretation
08:DA98   8  16   SEP #$90          ; Restore byte indexes and signal N set.
08:DA9A   8   8   RTL
```

## Sources

- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-actor-fishern.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-actor-barite-laser.md`
- `docs/parity/native-code/x2/x2-actor-chop-register.md`

## Open questions

- The boss identity follows the local catalog and checked $67 to $5E replacement code. Stage $05 index 50 places $67. The projectile has no direct event family. A full boss activation and defeat route, scheduling order and actual player contacts were not replayed. The 105-step duration counts owner sweep updates and need not equal the number of child contact calls.
- The data-bank-relative tables and descriptor use the X2 catalog convention DBR $06. A live register trace and the internals of the preliminary WRAM routines at $7E2683 were outside this review. The column label refers only to its contact extents.
- The saved address survives cleanup. No runtime slot reuse or repeated release of a different actor was observed. This scratch location also serves other controllers, so the field meaning is local to this attack.
