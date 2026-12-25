# X3 — Notor Banger volley interruption and launch offsets

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Enemy $08 uses independent body, effect and projectile records. Each of 57 type-three placements in 15 X3 event streams matched a unique seven-byte record in bank $3C. Stages 00, 01, 02, 03, 04, 08 and 09 contain 55, with two more in the alternate stage 11 package stream. Parameter counts are 42 zero, 12 one and three $80. Byte dispatch and explicit REP and SEP switches establish the widths. The shot offset at +$39 is a word. A refused smoke request leaves that word unchanged. Shell placement uses all 16 bits but its later vector selection consumes only the low byte. Only integer coordinates are copied into either new slot. Neither launch writes a parent pointer.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy direct page | +$01 | 1 | Outer mode, even byte offset zero through ten. Four selects removal. | `07:879F`, `07:8829`, `07:883C` |
| Enemy direct page | +$02 | 1 | Action offset 0..8 in ordinary mode. Zero versus nonzero selects defeat versus silent removal in mode four. | `07:880E`, `07:882B`, `07:8840`, `07:898A` |
| Enemy direct page | +$03 | 1 | Next action two during idle. Jump phase offset zero through six while action eight runs. | `07:87E2`, `07:8859`, `07:88F0`, `07:8960`, `07:8981` |
| Enemy direct page | +$0B | 1 | Parameter bit zero requests a jump and bit seven permits offscreen suspension. Other bits do not affect either test. | `00:DF65`, `07:882E`, `07:8830`, `07:88CF`, `07:88D1` |
| Enemy direct page | +$0F | 1 | Current script flags. Bit seven is tested before shot bit six. | `07:8891`, `07:8893`, `07:8895`, `04:B9A4` |
| Enemy direct page | +$11 | 1 | Facing is bit 6, copied to the shell independently of the saved offset. | `02:E14E`, `02:E154`, `07:8A16`, `07:8A18`, `07:8A70` |
| Enemy direct page | +$1A | 4 | Two signed Q8 words. Positive vertical speed is upward. Failed support clears only the low X and high Y bytes twice. Landing clears both whole words. | `07:890E`, `07:891A`, `07:8956`, `07:8958`, `07:89E2`, `07:89E4`, `07:89E6`, `07:89E8` |
| Enemy direct page | +$1E | 2 | Vertical and horizontal acceleration bytes. Jump and unsupported descent write gravity 64. | `07:8920`, `07:895A`, `07:89E0` |
| Enemy direct page | +$35 | 1 | Idle counter, initially 30, then 90 without jumping or 30 after a landing. | `07:87CF`, `07:8855`, `07:88DF`, `07:897B` |
| Enemy direct page | +$36 | 1 | Near flag latched at aim expiry. Zero means far, one means near. | `07:885F`, `07:886B`, `07:8A76` |
| Enemy direct page | +$37 | 1 | Volley count loaded with three. A latched terminal consumes one, but a later terminal is required to see zero. | `07:8883`, `07:88AB`, `07:88B5` |
| Enemy direct page | +$38 | 1 | Shot latch, set before allocation. Support loss and landing do not clear it. A latched terminal consumes it even when spawning failed. | `07:87CB`, `07:8899`, `07:889D`, `07:88B3`, `07:88B9` |
| Enemy direct page | +$39 | 2 | Saved muzzle byte offset. Smoke success writes a word. Failure skips that write. The shell builder reads the whole word. | `07:8A80`, `07:8A44`, `07:8A22` |
| Enemy direct page | +$3B | 1 | Object set captured at initialization for the bit-seven suspension policy. | `07:87BB`, `07:8835` |
| Shell direct page | +$1E | 2 | Initially the parent muzzle word. Only the low byte indexes launch vectors. Initialization replaces both bytes with gravity 64 and horizontal acceleration zero. | `07:8A37`, `04:EA9F`, `04:EAAF`, `04:EAB1` |
| Shell direct page | +$28 | 1 | Receiver seeded as three on allocation and replaced with two during initialization. | `02:D8FC`, `04:EAB7` |
| Shell direct page | +$02 | 1 | Removal discriminator. Impact starts at zero and increments after an explosion. Leaving the lifetime region stores four to skip it. | `04:EB0A`, `04:EB10`, `04:EB17`, `04:EB1F` |
| Bank $06 | $E2B1 | 5 | ID eight record at $E28E + 5 * 7. Assembly four, resource two, contact damage two, HP nine, receiver three. | `02:E16C`, `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |
| Bank $06 | $BCE7 | 16 | Four signed pixel-offset pairs at stride four. Left far (-16,-25), left near (0,-30), right far (16,-25), right near (0,-30). These are the offsets constructed by successful smoke requests. | `07:8A27`, `07:8A30`, `07:8A86`, `07:8A8F` |
| Bank $06 | $D13D | 16 | Four signed Q8 launch pairs at the same offsets, in subpixels per update. Left far (-768,768), left near (-160,1536), right far (768,768), right near (160,1536). | `04:EAA1`, `04:EAA6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA3F` | `2F FB` | `00` | `00:FB2F` | `00:DD24` | Enemy ID $08. |
| `00:FB30` | `9F 87 07` | encoded | `07:879F` | `00:FB2F` | Long call to the body. |
| `00:F8DC` | `43 F9` | `00` | `00:F943` | `00:DCBD` | Projectile ID $02. |
| `00:F944` | `85 EA 04` | encoded | `04:EA85` | `00:F943` | Long call to the shell. |
| `00:F547` | `FF F5` | `00` | `00:F5FF` | `00:DB1B` | Small effect ID $10. |
| `00:F600` | `63 F2 02` | encoded | `02:F263` | `00:F5FF` | Long call to the effect handler. |
| `07:87A4` | `B0 87` | `07` | `07:87B0` | `07:87A1` | Initialize. |
| `07:87A6` | `02 88` | `07` | `07:8802` | `07:87A1` | Ordinary update. |
| `07:87A8` | `8A 89` | `07` | `07:898A` | `07:87A1` | Death or silent retirement. |
| `07:87AA` | `EA 87` | `07` | `07:87EA` | `07:87A1` | Timed reaction. |
| `07:87AC` | `F6 87` | `07` | `07:87F6` | `07:87A1` | Resume ordinary update. |
| `07:87AE` | `FE 87` | `07` | `07:87FE` | `07:87A1` | External reaction. |
| `07:8843` | `4D 88` | `07` | `07:884D` | `07:8810` | Aim. |
| `07:8845` | `77 88` | `07` | `07:8877` | `07:8810` | Prepare. |
| `07:8847` | `91 88` | `07` | `07:8891` | `07:8810` | Fire. |
| `07:8849` | `CB 88` | `07` | `07:88CB` | `07:8810` | Recover. |
| `07:884B` | `F0 88` | `07` | `07:88F0` | `07:8810` | Jump or drop. |
| `07:88F5` | `FD 88` | `07` | `07:88FD` | `07:88F2` | Take off. |
| `07:88F7` | `2D 89` | `07` | `07:892D` | `07:88F2` | Rise or switch script. |
| `07:88F9` | `3C 89` | `07` | `07:893C` | `07:88F2` | Apply motion. |
| `07:88FB` | `75 89` | `07` | `07:8975` | `07:88F2` | Land and wait. |
| `02:F2AC` | `CE F2` | `02` | `02:F2CE` | `02:F2A9` | Effect $10 substate zero. |
| `07:88A6` | `3D 8A` | `07` | `07:8A3D` | `07:88A5` | Local smoke request. |
| `07:88A9` | `F9 89` | `07` | `07:89F9` | `07:88A8` | Tail jump to the independent shell request. |
| `07:8A41` | `59 D8 02` | encoded | `02:D859` | `07:8A40` | Long call searching 40 effects. |
| `07:89FC` | `DE D8 02` | encoded | `02:D8DE` | `07:89FB` | Long call searching eight shells. |
| `04:EA8A` | `96 EA` | `04` | `04:EA96` | `04:EA87` | Load vector. |
| `04:EA8C` | `E6 EA` | `04` | `04:EAE6` | `04:EA87` | Fly. |
| `04:EA8E` | `17 EB` | `04` | `04:EB17` | `04:EA87` | Retire or explode. |
| `04:EA90` | `D0 EA` | `04` | `04:EAD0` | `04:EA87` | Timed reaction. |
| `04:EA92` | `DC EA` | `04` | `04:EADC` | `04:EA87` | Resume flight. |
| `04:EA94` | `E2 EA` | `04` | `04:EAE2` | `04:EA87` | External reaction. |
| `02:D83D` | `A7 D8` | `02` | `02:D8A7` | `02:D834` | Body allocator for type three. |
| `3F:800C` | `8C 82 3F` | encoded | `3F:828C` | `04:B97C` | Assembly four control pointer. The low word and the bank at $3F:800E are read separately. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D9BB

Unmasked projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9BB   8   8   JSR $DC59         ; Process existing projectile slots before this update reaches enemy bodies.
```

### 00:D9D5

Unmasked enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9D5   8   8   JSR $DCC0         ; Body dispatch can allocate a shell after the ordinary projectile pass.
```

### 00:DA20

Unmasked small-effect pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DA20   8   8   JSR $DB07         ; A new smoke effect can be visited later in the same update.
```

### 00:DB07

Select the small-effect veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:DB07   8   8   REP #$20
00:DB09  16   8   LDA #$1818        ; First slot $1818.
00:DB0C  16   8   TCD
00:DB0D  16   8   SEP #$30          ; Select byte widths.
00:DB0F   8   8   LDA $00
00:DB11   8   8   BEQ $00:DB1E      ; Skip empty slots.
00:DB13   8   8   LDA #$80
00:DB15   8   8   TRB $0E           ; Clear the high submission bit.
00:DB17   8   8   LDA $0A
00:DB19   8   8   ASL A
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; ID $10 uses byte offset $20 into this word table.
```

### 00:DCA9

Select the shell veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:DCA9   8   8   REP #$20
00:DCAB  16   8   LDA $05
00:DCAD  16   8   STA $22           ; Save old integer position before motion.
00:DCAF  16   8   LDA $08
00:DCB1  16   8   STA $24
00:DCB3  16   8   SEP #$20
00:DCB5   8   8   LDA #$80
00:DCB7   8   8   TRB $0E           ; Clear only bit 7 of +$0E. A previous $81 leaves $01.
00:DCB9   8   8   LDA $0A
00:DCBB   8   8   ASL A             ; Double projectile ID two.
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; Dispatch via $00:F8DC.
```

### 00:DCC0

Iterate the enemy records.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; First slot $0D18.
00:DCC5  16   8   TCD
00:DCC6  16   8   SEP #$30          ; Force byte A and indexes after choosing D.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip zero activity.
00:DCCC   8   8   JSR $DD10         ; Snapshot position before dispatch.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A changed mask redirects the loop.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; Step $40 through 15 records below $10D8.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Select the enemy veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save old integer X and Y at +$22 and +$24.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear submission bit 7.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; Double ID $08 to byte offset $10.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Use the word at $00:FA3F.
```

### 00:DF34

Dispatch a camera-admitted record.

```asm
; Source    M   X   Instruction       Interpretation
00:DF34  16  16   LDA ($18)
00:DF36  16  16   AND #$000F        ; Mask the low type nibble of the event record in bank $3C.
00:DF39  16  16   ASL A
00:DF3A  16  16   TAX
00:DF3B  16  16   JSL $02D832       ; Double type three to select the body pool.
```

### 00:DF3F

Populate a body record without clearing its tail.

```asm
; Source    M   X   Instruction       Interpretation
00:DF3F   8  16   BNE $00:DF7F      ; Exit on allocation failure. Success leaves a word slot index in X.
00:DF41   8  16   SEP #$20
00:DF43   8  16   PHB
00:DF44   8  16   LDA #$7E
00:DF46   8  16   PHA
00:DF47   8  16   PLB
00:DF48   8  16   LDA #$01
00:DF4A   8  16   STA ($14)         ; Mark the source in WRAM.
00:DF4C   8  16   PLB
00:DF4D   8  16   LDY #$0001
00:DF50   8  16   LDA ($18),Y
00:DF52   8  16   INY
00:DF53   8  16   STA $0008,X       ; Copy integer Y.
00:DF56   8  16   LDA ($18),Y
00:DF58   8  16   INY
00:DF59   8  16   STA $0009,X
00:DF5C   8  16   LDA ($18),Y
00:DF5E   8  16   INY
00:DF5F   8  16   STA $000A,X       ; Copy ID.
00:DF62   8  16   LDA ($18),Y
00:DF64   8  16   INY
00:DF65   8  16   STA $000B,X       ; Copy the placement parameter.
00:DF68   8  16   LDA ($18),Y
00:DF6A   8  16   INY
00:DF6B   8  16   STA $0005,X       ; Copy integer X, masking high flags from the next source byte.
00:DF6E   8  16   LDA ($18),Y
00:DF70   8  16   AND #$1F
00:DF72   8  16   STA $0006,X
00:DF75   8  16   INC $0000,X       ; Set activity.
00:DF78   8  16   REP #$20
00:DF7A  16  16   LDA $14
00:DF7C  16  16   STA $000C,X       ; Attach the source marker pointer. No blanket slot clear occurs.
```

### 00:F5FF

Small effect $10 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F5FF   8   8   JSL $02F263       ; Call the bank $02 effect entry.
00:F603   8   8   RTS
```

### 00:F943

Projectile $02 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:F943   8   8   JSL $04EA85       ; Call the bank $04 shell controller.
00:F947   8   8   RTS
```

### 00:FB2F

Enemy $08 veneer.

```asm
; Source    M   X   Instruction       Interpretation
00:FB2F   8   8   JSL $07879F       ; Call the bank $07 controller.
00:FB33   8   8   RTS
```

### 02:D832

Choose the allocator.

```asm
; Source    M   X   Instruction       Interpretation
02:D832  16  16   REP #$30
02:D834  16  16   JMP ($D837,X)     ; Program-bank vector at offset six for body events.
```

### 02:D859

Search the small-effect pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818
02:D85E  16  16   LDA $0000,X       ; Test the first word of each 32-byte slot.
02:D861  16  16   BEQ $02:D8C1      ; Zero selects the shared success exit.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E      ; Forty slots cover [$1818,$1D18).
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; On failure return Z clear with byte A.
02:D872   8  16   RTL
```

### 02:D8A7

Allocate an enemy body for a type three event.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7  16  16   REP #$30
02:D8A9  16  16   LDX #$0D18
02:D8AC  16  16   LDA $0000,X       ; Only the first word determines whether a body slot is free.
02:D8AF  16  16   BEQ $02:D8C1      ; A free record is returned without clearing its payload.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Advance by 64 below $10D8.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Failure returns Z clear.
02:D8C0   8  16   RTL
```

### 02:D8C1

Return a free body or effect slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M and Z, leaving the slot address in word X.
02:D8C3   8  16   RTL
```

### 02:D8DE

Scan the independent projectile pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Only test the activity and mode word.
02:D8E6  16  16   BEQ $02:D8F8      ; A zero word branches to receiver initialization.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3      ; Eight 64-byte slots cover [$1318,$1518).
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Failure returns Z clear.
02:D8F7   8  16   RTL
```

### 02:D8F8

Seed the projectile receiver.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Store default receiver three before the shell controller installs receiver two.
02:D8FF   8  16   SEP #$22          ; Set Z to report success.
02:D901   8  16   RTL
```

### 02:D917

Rearm an optional body marker before resetting a slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C
02:D91D   8  16   BEQ $02:D928      ; Zero marker offset bypasses the WRAM store.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Select bank $7E.
02:D924   8  16   STZ $0000,X       ; Clear the pointed-to byte.
02:D927   8  16   PLB               ; Restore the bank before resetting the record.
```

### 02:D928

Reset the body or smoke record.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8  16   REP #$20
02:D92A  16  16   STZ $00           ; Clear the first two words and +$0E..+$0F. The body path has word indexes, direct smoke entry has byte indexes. No operand uses the indexes.
02:D92C  16  16   STZ $02
02:D92E  16  16   STZ $0E           ; This is the last clear. +$39..+$3A remain untouched.
02:D930  16  16   SEP #$20
02:D932   8  16   RTL
```

### 02:D933

Reset the projectile record.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Clear activity, mode, action and substate.
02:D937  16   8   STZ $02
02:D939  16   8   STZ $0E           ; Reset submission and script flags.
02:D93B  16   8   STZ $2C           ; Also clear +$2C..+$2D. Fractions at +$04 and +$07 survive these stores.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:DA99

Classify range with unsigned wrapped arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
02:DA99   8   8   PHP
02:DA9A   8   8   REP #$20
02:DA9C  16   8   TYA
02:DA9D  16   8   AND #$00FF
02:DAA0  16   8   STA $0000         ; Keep the low radius byte as a word.
02:DAA3  16   8   ASL A
02:DAA4  16   8   STA $0002
02:DAA7  16   8   LDA $09DD
02:DAAA  16   8   SEC
02:DAAB  16   8   SBC $05           ; Subtract body integer X from player integer X.
02:DAAD  16   8   CLC
02:DAAE  16   8   ADC $0000         ; Add the radius modulo 65536.
02:DAB1  16   8   CMP $0002
02:DAB4  16   8   BCS $02:DAD8      ; Unsigned result at least twice the radius returns carry set.
02:DAB6  16   8   BRA $02:DAD5      ; Smaller results return carry clear.
```

### 02:DAD5

Restore flags on an inside result.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD5  16   8   PLP               ; Restore caller widths before setting the result.
```

### 02:DAD6

Report inside the range.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Explicitly return clear carry.
02:DAD7   8   8   RTL
```

### 02:DAD8

Restore flags on an outside result.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; Restore caller widths.
```

### 02:DAD9

Report outside the range.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Explicitly return set carry.
02:DADA   8   8   RTL
```

### 02:E13F

Face by the sign bit of the wrapped difference.

```asm
; Source    M   X   Instruction       Interpretation
02:E13F   8   8   PHP
02:E140   8   8   REP #$20
02:E142  16   8   LDA $09DD
02:E145  16   8   SEC
02:E146  16   8   SBC $05           ; Subtract body integer X from player integer X as a word.
02:E148  16   8   SEP #$20
02:E14A   8   8   BPL $02:E152      ; SEP preserves N. A nonnegative result including zero faces right.
02:E14C   8   8   LDA #$40
02:E14E   8   8   TRB $11           ; A negative result clears bit 6.
02:E150   8   8   BRA $02:E156      ; Join status restore.
```

### 02:E152

Set right-facing and restore status.

```asm
; Source    M   X   Instruction       Interpretation
02:E152   8   8   LDA #$40
02:E154   8   8   TSB $11           ; Set bit 6 only.
02:E156   8   8   PLP               ; Restore the caller widths.
```

### 02:E157

Return the facing update.

```asm
; Source    M   X   Instruction       Interpretation
02:E157   8   8   RTL               ; The result is in +$11.
```

### 02:E15C

Derive the enemy record from the one-based ID.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear +$30 and +$31 only.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF
02:E165  16  16   DEC A             ; Convert the low ID byte to a zero-based ordinal.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add the original ordinal to four times itself. ID eight yields offset 35.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Clear three motion words.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Enter mode two.
02:E17F   8  16   LDA $E290,X       ; Read contact damage from record byte two.
02:E182   8  16   STA $26
02:E184   8  16   LDA $E291,X       ; Read HP from byte three.
02:E187   8  16   STA $27
02:E189   8  16   LDA $E292,X       ; Read receiver from byte four.
02:E18C   8  16   STA $28
02:E18E   8  16   LDA $E28E,X       ; Byte zero selects the assembly.
02:E191   8  16   STA $16
02:E193   8  16   LDA $E28F,X       ; Zero-extend byte one into the resource index via XBA.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X     ; Read the resource and flags from parallel WRAM arrays.
02:E19F   8  16   STA $18
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11
02:E1A7   8  16   STZ $10           ; Clear +$10. No write to the muzzle word appears in this initializer.
02:E1A9   8  16   SEP #$30          ; Return with both widths eight.
02:E1AB   8   8   RTL
```

### 02:F263

Observe effect mode written by the muzzle routine.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01
02:F265   8   8   BNE $02:F2A7      ; Mode one bypasses the alternate parameter-driven initializer.
```

### 02:F2A7

Select stationary smoke substate.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02
02:F2A9   8   8   JMP ($F2AC,X)     ; Use the zero word offset initialized by the body.
```

### 02:F2CE

Inspect the previous script marker before advancing.

```asm
; Source    M   X   Instruction       Interpretation
02:F2CE   8   8   LDA $0F
02:F2D0   8   8   BPL $02:F2D6      ; Without bit 7 advance and submit.
02:F2D2   8   8   JML $02D928       ; Otherwise free the effect record immediately.
```

### 02:F2D6

Advance smoke without displacement.

```asm
; Source    M   X   Instruction       Interpretation
02:F2D6   8   8   JSL $04B94A       ; Step the script.
02:F2DA   8   8   JML $02D636       ; Submit without calling a position integrator.
```

### 04:B94A

Advance a script without touching the actor shot latch.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13           ; Decrement its byte timer.
04:B950   8   8   BNE $04:B9AF      ; A positive or wrapped result retains all marker bits.
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB               ; Use bank $3F.
04:B956   8   8   REP #$21
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003        ; Each control step occupies three bytes.
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; A clear bit 7 selects the following step.
04:B961  16   8   STA $14
04:B963  16   8   ADC ($14)         ; A terminal step instead consumes its relative link.
04:B965  16   8   BRA $04:B998      ; Install the resulting cursor.
```

### 04:B967

Select a script and install its first timer and flags.

```asm
; Source    M   X   Instruction       Interpretation
04:B967   8   8   PHP
04:B968   8   8   PHB
04:B969   8   8   REP #$30
04:B96B  16  16   STA $000E         ; Save the requested selector in absolute scratch.
04:B96E  16  16   LDA $16
04:B970  16  16   AND #$00FF
04:B973  16  16   STA $000C
04:B976  16  16   ASL A
04:B977  16  16   CLC
04:B978  16  16   ADC $000C
04:B97B  16  16   TAX
04:B97C  16  16   LDA $3F8000,X     ; Read the low word of the assembly pointer at three times the assembly number.
04:B980  16  16   STA $14
04:B982  16  16   SEP #$20
04:B984   8  16   LDA $3F8002,X     ; Read the bank of that same pointer.
04:B988   8  16   PHA
04:B989   8  16   PLB               ; Switch DB for the relative selector table.
04:B98A   8  16   REP #$20
04:B98C  16  16   LDA $000E
04:B98F  16  16   AND #$00FF
04:B992  16  16   ASL A             ; Double the low selector byte for a word offset.
04:B993  16  16   TAY
04:B994  16  16   LDA ($14),Y       ; For assembly four, selectors eight and nine read relative words at $3F:829C and $3F:829E.
04:B996  16  16   ADC $14
04:B998  16  16   STA $14           ; Install the step cursor.
04:B99A  16  16   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Set the countdown from byte zero.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Install flags from byte one. Neither script selection nor ordinary stepping clears +$38.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17
04:B9AF   8   8   PLB               ; Restore DB.
04:B9B0   8   8   PLP               ; Restore caller status.
```

### 04:B9B1

Return to the controller.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; The reviewed controller calls use byte A and indexes.
```

### 04:EA85

Dispatch the projectile from its own direct page.

```asm
; Source    M   X   Instruction       Interpretation
04:EA85   8   8   LDX $01
04:EA87   8   8   JMP ($EA8A,X)     ; Use +$01 as an even offset into a separate six-word table.
```

### 04:EA96

Consume only the low saved byte before reusing the word for acceleration.

```asm
; Source    M   X   Instruction       Interpretation
04:EA96   8   8   SEP #$10          ; Force byte indexes even when A becomes a word.
04:EA98   8   8   REP #$20
04:EA9A  16   8   LDA #$D133
04:EA9D  16   8   STA $20           ; Install the paired shell boxes at $06:D133.
04:EA9F  16   8   LDY $1E           ; Y receives one byte from +$1E. Unlike body position lookup, this cannot use +$1F.
04:EAA1  16   8   LDA $D13D,Y       ; Read signed horizontal speed at $06:D13D + Y.
04:EAA4  16   8   STA $1A
04:EAA6  16   8   LDA $D13F,Y       ; Read signed upward speed at $06:D13F + Y.
04:EAA9  16   8   STA $1C
04:EAAB  16   8   SEP #$20
04:EAAD   8   8   LDA #$40
04:EAAF   8   8   STA $1E           ; Replace the low index byte with gravity $40.
04:EAB1   8   8   STZ $1F           ; Discard the high index byte by clearing horizontal acceleration.
04:EAB3   8   8   STZ $30
04:EAB5   8   8   LDA #$02
04:EAB7   8   8   STA $28           ; Receiver two replaces allocator default three.
04:EAB9   8   8   LDA #$04
04:EABB   8   8   STA $12           ; Replace submission selector six with four.
04:EABD   8   8   LDA #$02
04:EABF   8   8   STA $26           ; Set contact damage two.
04:EAC1   8   8   LDA #$01
04:EAC3   8   8   STA $27           ; Set one HP.
04:EAC5   8   8   LDA #$0B
04:EAC7   8   8   JSL $04B967       ; Select script $0B.
04:EACB   8   8   LDA #$02
04:EACD   8   8   STA $01           ; Enter flight. Initialization does not move or submit the shell.
04:EACF   8   8   RTL
```

### 04:EAD0

Timed shell reaction.

```asm
; Source    M   X   Instruction       Interpretation
04:EAD0   8   8   LDA $33
04:EAD2   8   8   BMI $04:EAD8      ; A negative reaction byte skips countdown.
04:EAD4   8   8   DEC $30
04:EAD6   8   8   BNE $04:EAE6      ; Nonzero after decrement takes the ordinary flight path.
04:EAD8   8   8   JML $02DB3F       ; Otherwise tail-call the reaction service.
```

### 04:EADC

Resume shell flight.

```asm
; Source    M   X   Instruction       Interpretation
04:EADC   8   8   LDA #$02
04:EADE   8   8   STA $01           ; Restore ordinary mode two.
04:EAE0   8   8   BRA $04:EAE6      ; Fall back into flight by branch.
```

### 04:EAE2

Forward the external reaction.

```asm
; Source    M   X   Instruction       Interpretation
04:EAE2   8   8   JML $02DDF6       ; Use the same external entry as the body.
```

### 04:EAE6

Separate lifetime, physical contact and submission.

```asm
; Source    M   X   Instruction       Interpretation
04:EAE6   8   8   JSL $02D58A       ; Test the old origin against the extended camera window.
04:EAEA   8   8   BCS $04:EB0E      ; Outside the margin use silent removal.
04:EAEC   8   8   JSL $02D6F8       ; Integrate with gravity before terrain.
04:EAF0   8   8   JSL $04C0F7       ; Resolve contact flags.
04:EAF4   8   8   LDA $2B
04:EAF6   8   8   AND #$0F
04:EAF8   8   8   BNE $04:EB0A      ; Any low-nibble terrain flag selects impact.
04:EAFA   8   8   JSL $04CB74       ; Check weapons before player contact.
04:EAFE   8   8   BNE $04:EB0A      ; Any nonzero result selects impact.
04:EB00   8   8   JSL $04CB31       ; Check player or vehicle.
04:EB04   8   8   BNE $04:EB0A      ; A nonzero result selects impact.
04:EB06   8   8   JML $02D636       ; Only the survivor submits its new position.
```

### 04:EB0A

Mark an impact.

```asm
; Source    M   X   Instruction       Interpretation
04:EB0A   8   8   STZ $02           ; Clear the removal discriminator.
04:EB0C   8   8   BRA $04:EB12      ; Select mode four.
```

### 04:EB0E

Mark a silent exit or join the common retirement request.

```asm
; Source    M   X   Instruction       Interpretation
04:EB0E   8   8   LDA #$04
04:EB10   8   8   STA $02           ; Store four as the silent exit discriminator.
04:EB12   8   8   LDA #$04
04:EB14   8   8   STA $01           ; Both paths defer handling until the next dispatch.
04:EB16   8   8   RTL
```

### 04:EB17

Run the explosion once if pending.

```asm
; Source    M   X   Instruction       Interpretation
04:EB17   8   8   LDA $02
04:EB19   8   8   BNE $04:EB22      ; Nonzero discriminator skips the effect.
04:EB1B   8   8   JSL $04D6E0       ; Request the explosion.
04:EB1F   8   8   INC $02           ; A subsequent visit frees the shell.
04:EB21   8   8   RTL
```

### 04:EB22

Release the projectile record.

```asm
; Source    M   X   Instruction       Interpretation
04:EB22   8   8   JML $02D933       ; Tail-call the projectile reset routine.
```

### 07:879F

Dispatch outer body mode.

```asm
; Source    M   X   Instruction       Interpretation
07:879F   8   8   LDX $01           ; Raw even offset from +$01.
07:87A1   8   8   JMP ($87A4,X)     ; Six local words cover offsets zero through ten.
```

### 07:87B0

Initialize the weapon body.

```asm
; Source    M   X   Instruction       Interpretation
07:87B0   8   8   JSL $02E15C       ; The common initializer sets mode two and loads the five-byte enemy record.
07:87B4   8   8   LDA #$08
07:87B6   8   8   STA $12
07:87B8   8   8   LDA $1F18
07:87BB   8   8   STA $3B           ; Snapshot object graphics set $1F18.
07:87BD   8   8   STZ $1F
07:87BF   8   8   STZ $1E           ; Zero both acceleration bytes.
07:87C1   8   8   JSL $02E13F       ; Choose initial direction from integer X.
07:87C5   8   8   LDA $11
07:87C7   8   8   STA $10           ; Remember display flags.
07:87C9   8   8   STZ $30
07:87CB   8   8   STZ $38           ; Clear the shot latch. This is a byte store and leaves +$39 and +$3A alone.
07:87CD   8   8   LDA #$1E
07:87CF   8   8   STA $35           ; Arm a 30-update idle.
07:87D1   8   8   REP #$20
07:87D3  16   8   LDA #$BCDD
07:87D6  16   8   STA $20           ; Set bank $06 box offset $BCDD and clear both velocity words.
07:87D8  16   8   STZ $1A
07:87DA  16   8   STZ $1C
07:87DC  16   8   SEP #$20
07:87DE   8   8   STZ $02           ; Begin with action zero.
07:87E0   8   8   LDA #$02
07:87E2   8   8   STA $03           ; Store the next action, two, at +$03.
07:87E4   8   8   LDA #$00
07:87E6   8   8   JML $04B967       ; Select script zero and return through the shared helper.
```

### 07:87EA

Reaction mode six.

```asm
; Source    M   X   Instruction       Interpretation
07:87EA   8   8   LDA $33
07:87EC   8   8   BMI $07:87F2      ; A negative +$33 bypasses timer decrement.
07:87EE   8   8   DEC $30
07:87F0   8   8   BNE $07:8802      ; A nonzero result after decrement continues the normal body update.
07:87F2   8   8   JML $02DB3F       ; Otherwise transfer to shared reaction processing.
```

### 07:87F6

Return from reaction.

```asm
; Source    M   X   Instruction       Interpretation
07:87F6   8   8   LDA #$02
07:87F8   8   8   STA $01           ; Restore mode two.
07:87FA   8   8   STZ $30           ; Clear +$30.
07:87FC   8   8   BRA $07:8802      ; Resume normal processing immediately.
```

### 07:87FE

External reaction path.

```asm
; Source    M   X   Instruction       Interpretation
07:87FE   8   8   JML $02DDF6       ; Use the shared routine at $02:DDF6.
```

### 07:8802

Submit before action, then check contacts before advancing the script.

```asm
; Source    M   X   Instruction       Interpretation
07:8802   8   8   LDA $10
07:8804   8   8   TSB $11           ; Merge the saved flags into +$11.
07:8806   8   8   JSL $02D636       ; Submit the current position.
07:880A   8   8   LDA $0E
07:880C   8   8   BEQ $07:882E      ; Zero submission diverts to the offscreen test.
07:880E   8   8   LDX $02
07:8810   8   8   JSR ($8843,X)     ; Select one of five local actions.
07:8813   8   8   JSL $04CB74       ; Weapon pass runs even when the action fired a shell.
07:8817   8   8   BEQ $07:881F      ; A zero result branches directly to player contact.
07:8819   8   8   BMI $07:8827      ; A negative result selects death, skipping player contact and script advancement.
07:881B   8   8   LDA #$0E
07:881D   8   8   TRB $11           ; Other nonzero results clear bits $0E.
07:881F   8   8   JSL $04CB31       ; Try player or vehicle contact.
07:8823   8   8   JML $04B94A       ; Advance the script on a surviving body.
```

### 07:8827

Select lethal removal.

```asm
; Source    M   X   Instruction       Interpretation
07:8827   8   8   LDA #$04
07:8829   8   8   STA $01           ; Mode four with a zero +$02 runs the effects path next.
07:882B   8   8   STZ $02
07:882D   8   8   RTL
```

### 07:882E

Suspend or remove an offscreen body.

```asm
; Source    M   X   Instruction       Interpretation
07:882E   8   8   LDA $0B
07:8830   8   8   BPL $07:883A      ; Parameter bit 7 clear selects silent removal.
07:8832   8   8   LDA $1F18
07:8835   8   8   CMP $3B
07:8837   8   8   BNE $07:883A      ; Retain only while the saved object set matches.
07:8839   8   8   RTL               ; Suspension bypasses action, contacts and script advancement.
```

### 07:883A

Schedule silent retirement.

```asm
; Source    M   X   Instruction       Interpretation
07:883A   8   8   LDA #$04
07:883C   8   8   STA $01           ; Select mode four.
07:883E   8   8   LDA #$02
07:8840   8   8   STA $02           ; A nonzero +$02 bypasses death effects.
07:8842   8   8   RTL
```

### 07:884D

Aim and snapshot the range.

```asm
; Source    M   X   Instruction       Interpretation
07:884D   8   8   JSL $02E13F       ; Face the player before decrementing the idle timer.
07:8851   8   8   LDA $11
07:8853   8   8   STA $10
07:8855   8   8   DEC $35
07:8857   8   8   BNE $07:8874      ; Early visits still check ground support.
07:8859   8   8   LDA $03
07:885B   8   8   STA $02           ; Move +$03 into the action byte.
07:885D   8   8   STZ $03
07:885F   8   8   STZ $36           ; Default to far.
07:8861   8   8   LDY #$40
07:8863   8   8   JSL $02DA99       ; Test radius 64 against the wrapped integer difference.
07:8867   8   8   BCS $07:886D      ; Carry set keeps far.
07:8869   8   8   LDA #$01
07:886B   8   8   STA $36           ; Inside [-64,64) select near.
07:886D   8   8   LDA $36
07:886F   8   8   INC A
07:8870   8   8   JSL $04B967       ; Select script one or two.
07:8874   8   8   JMP $89D4         ; End through the support helper.
```

### 07:8877

Arm a volley at the preparation marker.

```asm
; Source    M   X   Instruction       Interpretation
07:8877   8   8   LDA $0F
07:8879   8   8   BPL $07:888E      ; A clear bit 7 keeps waiting.
07:887B   8   8   LDA #$04
07:887D   8   8   STA $02           ; Switch to action four.
07:887F   8   8   STZ $35           ; Clear timer +$35 only.
07:8881   8   8   LDA #$03
07:8883   8   8   STA $37           ; Set the count to three without clearing +$38.
07:8885   8   8   LDA $36
07:8887   8   8   CLC
07:8888   8   8   ADC #$08
07:888A   8   8   JSL $04B967       ; Select script eight or nine. Both start with six ticks of bit 6 set.
07:888E   8   8   JMP $89D4         ; Check support after selecting the script.
```

### 07:8891

Admit a shot only on an unconsumed fire marker.

```asm
; Source    M   X   Instruction       Interpretation
07:8891   8   8   LDA $0F
07:8893   8   8   BMI $07:88AB      ; Terminal bit 7 wins over bit 6.
07:8895   8   8   BIT #$40
07:8897   8   8   BEQ $07:88C8      ; No fire marker takes the support path.
07:8899   8   8   LDA $38
07:889B   8   8   BNE $07:88C8      ; An existing shot latch suppresses a second launch.
07:889D   8   8   INC $38           ; Set the latch before either allocation, including when both pools are full.
07:889F   8   8   LDA #$58
07:88A1   8   8   JSL $01802B       ; Issue the command before spawning.
07:88A5   8   8   JSR $8A3D         ; Try the smoke effect first.
07:88A8   8   8   JMP $89F9         ; Tail-call the shell builder. Its RTS returns to the weapon pass, skipping the support probe.
```

### 07:88AB

Consume a latched shot at a terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
07:88AB   8   8   LDA $37
07:88AD   8   8   BEQ $07:88B9      ; Only a count already zero selects recovery.
07:88AF   8   8   LDA $38
07:88B1   8   8   BEQ $07:88C8      ; No latch leaves the count unchanged.
07:88B3   8   8   STZ $38           ; Clear the latch.
07:88B5   8   8   DEC $37           ; Decrement the shot count.
07:88B7   8   8   BRA $07:88C8      ; Probe support even on the decrement from one to zero.
```

### 07:88B9

Leave the volley.

```asm
; Source    M   X   Instruction       Interpretation
07:88B9   8   8   STZ $38           ; Clear the latch on the ordinary exit.
07:88BB   8   8   LDA #$06
07:88BD   8   8   STA $02           ; Select action six.
07:88BF   8   8   LDA $36
07:88C1   8   8   CLC
07:88C2   8   8   ADC #$03
07:88C4   8   8   JSL $04B967       ; Select script three or four.
07:88C8   8   8   JMP $89D4         ; Converge on the ground check.
```

### 07:88CB

Choose the optional jump.

```asm
; Source    M   X   Instruction       Interpretation
07:88CB   8   8   LDA $0F
07:88CD   8   8   BPL $07:88ED      ; Wait for the terminal marker.
07:88CF   8   8   LDA $0B
07:88D1   8   8   AND #$01
07:88D3   8   8   BEQ $07:88DD      ; Parameter bit zero clear chooses the longer rest.
07:88D5   8   8   LDA #$08
07:88D7   8   8   STA $02           ; Select the jump dispatcher.
07:88D9   8   8   STZ $03           ; Set jump phase zero.
07:88DB   8   8   BRA $07:88ED      ; Check support first, which can replace the takeoff phase.
```

### 07:88DD

Recover without a jump.

```asm
; Source    M   X   Instruction       Interpretation
07:88DD   8   8   LDA #$5A
07:88DF   8   8   STA $35           ; Rest for 90 visits.
07:88E1   8   8   STZ $02
07:88E3   8   8   LDA #$02
07:88E5   8   8   STA $03           ; Record preparation as the next action.
07:88E7   8   8   LDA #$00
07:88E9   8   8   JSL $04B967       ; Return to idle script zero.
07:88ED   8   8   JMP $89D4         ; Always check the ground.
```

### 07:88F0

Dispatch jump phase as a second byte offset.

```asm
; Source    M   X   Instruction       Interpretation
07:88F0   8   8   LDX $03
07:88F2   8   8   JMP ($88F5,X)     ; Use four bank $07 words indexed by +$03.
```

### 07:88FD

Choose takeoff velocity from facing bit 6.

```asm
; Source    M   X   Instruction       Interpretation
07:88FD   8   8   JSL $02E13F       ; Refresh direction at launch.
07:8901   8   8   LDA $11
07:8903   8   8   STA $10           ; Save facing flags.
07:8905   8   8   BIT #$40
07:8907   8   8   REP #$20
07:8909  16   8   BEQ $07:8912      ; REP changes width without changing the bit test. Clear takes the negative X branch.
07:890B  16   8   LDA #$0200
07:890E  16   8   STA $1A           ; Set X speed to +512 subpixels per update.
07:8910  16   8   BRA $07:8917      ; Join vertical setup.
```

### 07:8912

Initialize jump movement without integrating.

```asm
; Source    M   X   Instruction       Interpretation
07:8912  16   8   LDA #$FE00
07:8915  16   8   STA $1A           ; Negative X speed is -512 subpixels per update.
07:8917  16   8   LDA #$0400
07:891A  16   8   STA $1C           ; Store +1024 vertical subpixels, positive up.
07:891C  16   8   SEP #$20
07:891E   8   8   LDA #$40
07:8920   8   8   STA $1E           ; Gravity is 64 subpixels per update squared.
07:8922   8   8   LDA #$02
07:8924   8   8   STA $03           ; Advance to phase two.
07:8926   8   8   LDA #$05
07:8928   8   8   JSL $04B967       ; Choose script five. No displacement in this branch.
07:892C   8   8   RTS
```

### 07:892D

Test the rising script before applying motion.

```asm
; Source    M   X   Instruction       Interpretation
07:892D   8   8   LDA $0F
07:892F   8   8   BPL $07:893C      ; While the terminal flag is clear, run the shared motion path.
07:8931   8   8   LDA #$04
07:8933   8   8   STA $03           ; Otherwise set phase four.
07:8935   8   8   LDA #$06
07:8937   8   8   JSL $04B967       ; Select script six and return without moving on this visit.
07:893B   8   8   RTS
```

### 07:893C

Integrate first, then resolve contact flags in priority order.

```asm
; Source    M   X   Instruction       Interpretation
07:893C   8   8   JSL $02D6F8       ; Apply acceleration and integrate fixed-point position.
07:8940   8   8   JSL $04C0F7       ; Resolve terrain contact.
07:8944   8   8   LDA $2B
07:8946   8   8   BIT #$04
07:8948   8   8   BNE $07:8954      ; Floor wins over ceiling and sides.
07:894A   8   8   BIT #$08
07:894C   8   8   BNE $07:896A      ; Ceiling takes priority over either side.
07:894E   8   8   BIT #$03
07:8950   8   8   BNE $07:8970      ; Either side selects X stop.
07:8952   8   8   BRA $07:8974      ; No contact keeps the motion state.
```

### 07:8954

Land and clear all six motion bytes.

```asm
; Source    M   X   Instruction       Interpretation
07:8954   8   8   REP #$20
07:8956  16   8   STZ $1A           ; Zero both velocity words.
07:8958  16   8   STZ $1C
07:895A  16   8   STZ $1E           ; This word store clears both acceleration bytes too.
07:895C  16   8   SEP #$20
07:895E   8   8   LDA #$06
07:8960   8   8   STA $03           ; Enter phase six without changing +$38.
07:8962   8   8   LDA #$07
07:8964   8   8   JSL $04B967       ; Select landing script seven.
07:8968   8   8   BRA $07:8974      ; Return to action dispatch.
```

### 07:896A

Stop vertical speed at the ceiling.

```asm
; Source    M   X   Instruction       Interpretation
07:896A   8   8   STZ $1C           ; Clear both vertical bytes, retaining acceleration.
07:896C   8   8   STZ $1D
07:896E   8   8   BRA $07:8974      ; Skip side handling.
```

### 07:8970

Stop horizontal speed at a side wall.

```asm
; Source    M   X   Instruction       Interpretation
07:8970   8   8   STZ $1A           ; Clear both horizontal bytes.
07:8972   8   8   STZ $1B
07:8974   8   8   RTS               ; Return from movement.
```

### 07:8975

On the landing marker, schedule another aim phase.

```asm
; Source    M   X   Instruction       Interpretation
07:8975   8   8   LDA $0F
07:8977   8   8   BPL $07:8989      ; While bit 7 is clear remain landed.
07:8979   8   8   LDA #$1E
07:897B   8   8   STA $35           ; Restore 30 idle visits.
07:897D   8   8   STZ $02           ; Reset action but leave the shot latch unchanged.
07:897F   8   8   LDA #$02
07:8981   8   8   STA $03           ; Set the next action to two.
07:8983   8   8   LDA #$00
07:8985   8   8   JSL $04B967       ; Select idle script zero.
07:8989   8   8   RTS
```

### 07:898A

Separate a silent release from the first defeat update.

```asm
; Source    M   X   Instruction       Interpretation
07:898A   8   8   LDA $02
07:898C   8   8   BNE $07:89D0      ; A nonzero action takes the direct slot-release path.
07:898E   8   8   INC $02           ; Mark the death pass consumed before any allocation.
07:8990   8   8   LDX $1F2F         ; Index the drop override with shared $1F2F.
07:8993   8   8   LDA $BC26,X
07:8996   8   8   BEQ $07:89A3      ; Zero selects row two.
07:8998   8   8   DEC A
07:8999   8   8   BEQ $07:899F      ; Override one selects row seven.
07:899B   8   8   LDA #$08
07:899D   8   8   BRA $07:89A5      ; Other values select row eight.
```

### 07:899F

Use the first override.

```asm
; Source    M   X   Instruction       Interpretation
07:899F   8   8   LDA #$07
07:89A1   8   8   BRA $07:89A5      ; Join the drop call with row seven.
```

### 07:89A3

Roll once before four independent effect calls.

```asm
; Source    M   X   Instruction       Interpretation
07:89A3   8   8   LDA #$02
07:89A5   8   8   JSL $04D5E5       ; Roll the selected drop before requesting fragments.
07:89A9   8   8   LDA #$02
07:89AB   8   8   STA $0000         ; Set scratch parameters two and $2B.
07:89AE   8   8   LDA #$2B
07:89B0   8   8   STA $0001
07:89B3   8   8   LDA #$0C
07:89B5   8   8   JSL $02D9C0       ; First selector $0C.
07:89B9   8   8   LDA #$0D
07:89BB   8   8   JSL $02D9C0       ; Next selector $0D.
07:89BF   8   8   LDA #$0E
07:89C1   8   8   JSL $02D9C0       ; Next selector $0E.
07:89C5   8   8   LDA #$0F
07:89C7   8   8   JSL $02D9C0       ; Final selector $0F.
07:89CB   8   8   JML $04D6E0       ; Tail-call the explosion helper.
```

### 07:89D0

Release the body on the next removal pass.

```asm
; Source    M   X   Instruction       Interpretation
07:89D0   8   8   JML $02D917       ; The marker-clear path frees the record without clearing the saved muzzle word.
```

### 07:89D4

Probe support with a partial velocity reset on failure.

```asm
; Source    M   X   Instruction       Interpretation
07:89D4   8   8   JSL $04C0F7       ; Check terrain without first applying acceleration.
07:89D8   8   8   LDA $2B
07:89DA   8   8   BIT #$04
07:89DC   8   8   BNE $07:89F8      ; Bit 2 set preserves the current action.
07:89DE   8   8   LDA #$40
07:89E0   8   8   STA $1E           ; Load gravity for the next motion pass.
07:89E2   8   8   STZ $1A           ; Byte A clears only low X velocity.
07:89E4   8   8   STZ $1D           ; Clear only high vertical velocity.
07:89E6   8   8   STZ $1A           ; Repeat the low X store.
07:89E8   8   8   STZ $1D           ; Repeat the high Y store. Neither +$1B nor +$1C is written here.
07:89EA   8   8   LDA #$08
07:89EC   8   8   STA $02           ; Select the jump dispatcher without touching shot latch +$38.
07:89EE   8   8   LDA #$04
07:89F0   8   8   STA $03           ; Enter phase four directly.
07:89F2   8   8   LDA #$06
07:89F4   8   8   JSL $04B967       ; Set script six. Integration starts later.
07:89F8   8   8   RTS
```

### 07:89F9

Construct the shell using the saved word even after smoke rejection.

```asm
; Source    M   X   Instruction       Interpretation
07:89F9   8   8   REP #$10          ; Select word indexes. A remains a byte for allocation and flag stores.
07:89FB   8  16   JSL $02D8DE       ; Search the eight projectile slots.
07:89FF   8  16   BNE $07:8A3A      ; A full pool skips shell initialization, with the body latch already set.
07:8A01   8  16   INC $0000,X       ; Activate the new record.
07:8A04   8  16   LDA #$02
07:8A06   8  16   STA $000A,X       ; Install projectile ID two.
07:8A09   8  16   STZ $0001         ; Absolute scratch $0001 is cleared. This instruction has no X index.
07:8A0C   8  16   LDA $18
07:8A0E   8  16   STA $0018,X       ; Copy body resource and assembly bytes.
07:8A11   8  16   LDA $16
07:8A13   8  16   STA $0016,X
07:8A16   8  16   LDA $11
07:8A18   8  16   STA $0011,X       ; Copy the current flags separately from the cached muzzle.
07:8A1B   8  16   LDA #$06
07:8A1D   8  16   STA $0012,X       ; Initial submission selector six is overwritten at shell initialization.
07:8A20   8  16   REP #$20
07:8A22  16  16   LDY $39           ; Read both +$39 and +$3A as a 16-bit Y. No mask precedes the two table reads.
07:8A24  16  16   LDA $05
07:8A26  16  16   CLC
07:8A27  16  16   ADC $BCE7,Y       ; Signed X offset at $06:BCE7 + Y.
07:8A2A  16  16   STA $0005,X       ; Write only integer X at child +$05.
07:8A2D  16  16   LDA $08
07:8A2F  16  16   CLC
07:8A30  16  16   ADC $BCE9,Y       ; Signed Y offset from the second word of the same row.
07:8A33  16  16   STA $0008,X       ; Write only integer Y at child +$08.
07:8A36  16  16   TYA
07:8A37  16  16   STA $001E,X       ; Copy the entire offset into the shell at +$1E..+$1F.
07:8A3A  16  16   SEP #$30          ; Restore byte widths on success or failure.
07:8A3C   8   8   RTS
```

### 07:8A3D

Allocate smoke and compute the muzzle table byte offset only on success.

```asm
; Source    M   X   Instruction       Interpretation
07:8A3D   8   8   PHP
07:8A3E   8   8   REP #$10          ; Byte A and word indexes.
07:8A40   8  16   JSL $02D859       ; Search the effect pool before computing the index.
07:8A44   8  16   BNE $07:8AA1      ; Failure jumps to PLP without writing the cached muzzle word.
07:8A46   8  16   INC $0000,X       ; Activate the selected effect record.
07:8A49   8  16   LDA #$10
07:8A4B   8  16   STA $000A,X       ; ID $10 selects the small-effect handler.
07:8A4E   8  16   LDA #$01
07:8A50   8  16   STA $0001,X       ; Set mode one so default initialization is skipped.
07:8A53   8  16   STZ $0002,X       ; Substate zero selects stationary smoke.
07:8A56   8  16   STZ $0003,X
07:8A59   8  16   STZ $0018,X
07:8A5C   8  16   LDA #$34
07:8A5E   8  16   STA $0011,X
07:8A61   8  16   LDA #$17
07:8A63   8  16   STA $0016,X       ; Assign assembly $17.
07:8A66   8  16   LDA #$02
07:8A68   8  16   STA $0012,X
07:8A6B   8  16   LDY #$0000        ; Start the 16-bit row ordinal at zero.
07:8A6E   8  16   LDA $11
07:8A70   8  16   BIT #$40
07:8A72   8  16   BEQ $07:8A76      ; If facing right add two.
07:8A74   8  16   INY
07:8A75   8  16   INY
07:8A76   8  16   LDA $36
07:8A78   8  16   BEQ $07:8A7B      ; Near range adds one.
07:8A7A   8  16   INY
07:8A7B   8  16   REP #$20          ; Widen A before scaling the ordinal by four bytes.
07:8A7D  16  16   TYA
07:8A7E  16  16   ASL A
07:8A7F  16  16   ASL A
07:8A80  16  16   STA $39           ; Write a word, including the zero high byte. Defined offsets are 0, 4, 8 and 12.
07:8A82  16  16   TAY
07:8A83  16  16   LDA $05
07:8A85  16  16   CLC
07:8A86  16  16   ADC $BCE7,Y       ; Add the signed integer X offset.
07:8A89  16  16   STA $0005,X       ; Leave the effect X fraction untouched.
07:8A8C  16  16   LDA $08
07:8A8E  16  16   CLC
07:8A8F  16  16   ADC $BCE9,Y       ; Add the signed integer Y offset.
07:8A92  16  16   STA $0008,X       ; Leave the effect Y fraction untouched.
07:8A95  16  16   PHD
07:8A96  16  16   TXA
07:8A97  16  16   TCD               ; Switch D from the body to the effect record.
```

### 07:8A98

Initialize smoke animation and restore the body direct page.

```asm
; Source    M   X   Instruction       Interpretation
07:8A98  16  16   SEP #$30          ; Both widths were words at entry. Narrow both for script selection.
07:8A9A   8   8   LDA #$00
07:8A9C   8   8   JSL $04B967       ; Select script zero on the effect itself.
07:8AA0   8   8   PLD               ; Restore D only on successful allocation.
```

### 07:8AA1

Restore caller flags on either allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
07:8AA1   8  16   PLP               ; Failure arrives with byte A and word indexes. Success already has byte indexes. PLP is width independent.
```

### 07:8AA2

Return to the shell request.

```asm
; Source    M   X   Instruction       Interpretation
07:8AA2   8   8   RTS               ; Both paths resume with byte registers.
```

## Sources

- `docs/enemies/native/review/X3-NotorBanger.md`
- `XSharp.Enemies.X3/Enemies/Functional/NotorBanger.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3MovementTrail.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`
- `XSharp.Tests/X3NotorBangerReviewTests.cs`
- `XSharp.Tests/X3NotorBangerCombatTests.cs`
- `docs/parity/native-code/x3/x3-proximity.md`

## Open questions

- Potential interruption discrepancy. Both firing scripts begin with bit 6 set for six ticks. Lose support on the visit after a shot, before the terminal marker. The local drop, landing, idle and preparation paths leave +$38 set. If no other writer intervenes, the next volley suppresses its first launch and consumes one count at the terminal. NotorBanger.cs instead clears fired when arming. The existing support-loss test stops before another volley. This is a static branch prediction, not a live reproduction.
- Managed muzzleIndex is a byte reset at spawn. The reviewed native release, allocation, event import and body initialization stores leave +$39..+$3A untouched. No uninterrupted trace proves which residue a reused slot contains at its first failed smoke request. Successful smoke always writes a valid zero-high-byte offset.
- HoldGround clears both velocity words in C#. Native byte stores leave +$1B and +$1C untouched. Ordinary stationary velocities start at zero. No reachable nonzero residual case or visible error is asserted.
- Static code and metadata checks only. Live event admission, external reaction behavior, mixed contact ordering and original actor timing remain unverified.
