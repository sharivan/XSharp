# X1 — Small $05 links in Hoganmer's five-record chain

X1 USA's small $05 has no type 1 stage placement. The main $01 Hoganmer instead requests projectile $01 through $83:B109. That projectile reserves exactly five small records through $81:A96F. It places the links between itself and the main owner, rolls back partial groups, and assigns distinct release paths on normal return and owner loss. The child follows the producer's attributes while attached. Its own movement and alternating offscreen test begin only after scatter.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small direct page | +$00 | 1 | Nonzero activity for the normal pass. The restricted pass executes this controller only if bit 7 is set. | `80:D363`, `80:D388`, `80:D38C` |
| Small direct page | +$0A | 1 | Local selector $05 doubled in byte mode to $0A for both program-bank word lookups. | `80:D36B`, `80:D392` |
| Small direct page | +$0E | 1 | Dispatch clears bit 7. A skipped positive active record may receive only the visibility service depending on this bit. | `80:D369`, `80:D390`, `80:D39B` |
| Small $05 | +$01 | 1 | Outer displacement 0 initializes, 2 follows owner attributes, 4 enters the free-motion or removal table. | `81:EF6B`, `81:EF79`, `81:A928`, `81:A95E` |
| Small $05 | +$02 | 1 | Inside phase 4, offsets 0, 2 and 4 mean initialize free motion, step or remove. The producer writes this explicitly. | `81:EF9C`, `81:EFA9`, `81:A92B`, `81:A961` |
| Small $05 | +$04 | 3 | Fraction plus little-endian integer X. Only the integer is initialized or redistributed until free movement. | `81:A99A`, `81:AA63`, `81:AAF4`, `82:820D`, `82:821E` |
| Small $05 | +$07 | 3 | Fraction plus little-endian integer Y. Free movement subtracts positive-up vertical speed. | `81:A99F`, `81:AA70`, `81:AAFF`, `82:8223`, `82:823A` |
| Small $05 | +$0B | 1 | Scatter velocity offset 0, 2, 4, 6 or 8. The adjacent two-word windows overlap by one word. This is not an ordinal scaled by four. | `81:A92F`, `81:EFB5`, `81:EFBA`, `81:EFC7` |
| Small $05 | +$0C | 2 | Pointer to intermediate producer, stored from its direct-page base. Used with X16 while attached. | `81:A9A2`, `81:A9A3`, `81:EF92`, `81:EF94` |
| Small $05 | +$11 | 1 | Attributes copied from the producer. Scatter merges WRAM $7F:8300 and uses the resulting bit 6 to choose the sign of VX. | `81:A989`, `81:EF97`, `81:EFAF`, `81:EFB3`, `81:EFBD` |
| Small $05 | +$12 | 1 | Display dispatch displacement initialized to zero. | `81:EF7B`, `82:80E1` |
| Small $05 | +$16 | 1 | Script family 2, selector $0A chosen on initialization. | `81:EF83`, `81:EF87` |
| Small $05 | +$18 | 1 | Copied from the intermediate producer on allocation. | `81:A982`, `81:A984` |
| Small $05 | +$1A | 2 | Signed horizontal 8.8 speed. Select the first word and optionally negate before integration. | `81:EFBA`, `81:EFC5`, `82:8191`, `82:820F` |
| Small $05 | +$1C | 2 | Signed vertical 8.8 speed from the next word. Subtract $40 before each integration. | `81:EFC7`, `81:EFCA`, `82:8183`, `82:8225` |
| Small $05 | +$1E | 1 | Unsigned vertical speed decrement $40 per movement call. | `81:EFD2`, `82:8178` |
| Small $05 | +$1F | 1 | Unsigned horizontal speed decrement cleared at scatter setup. | `81:EFCE`, `82:8186` |
| Projectile producer | +$29 | 10 | Five 16-bit child addresses at +$29, +$2B, +$2D, +$2F, +$31. Allocated from the high displacement down and independent of contiguous availability. | `81:A9A8`, `81:A9BA`, `81:A924`, `81:A95A`, `81:AA5A`, `81:AA79`, `81:AA7B`, `81:AA80`, `81:AA82` |
| Projectile producer | +$33 | 2 | Pointer to upper owner, used to copy attributes, check health, set the placement anchor and signal completion. | `81:A7B5`, `81:A7DD`, `81:A88B`, `81:A8DC`, `81:A9C6` |
| Projectile producer | +$03 | 1 | Counting visits for the outbound, holding and return substates. Movement occurs only for the nonzero decrements on the two travel legs. | `81:A882`, `81:A8A2`, `81:A8AC`, `81:A8B5`, `81:A8BF`, `81:A8D6` |
| Absolute WRAM | $0B9C | 1 | Bit 0 gates visibility and retirement while moving freely. Even skips the visibility check but still moves. | `81:EFD9`, `81:EFDD`, `81:A93D` |
| DB=$86 control table | $DBC8 | 12 | For five even indices in ascending order, the first/second word pairs in hex are 0340/03A0, 03A0/0270, 0270/0280, 0280/0380 and 0380/03E0. | `81:EFBA`, `81:EFC7`, `81:A92F` |
| Main Hoganmer | +$36 | 1 | Completion byte cleared at launch, incremented on projectile allocation failure, link allocation failure or completed return. | `83:AFC3`, `83:AFCA`, `81:A88D`, `81:A8DE`, `83:AFE5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Filtered update pass. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal update pass. |
| `80:F3D9` | `70 F4` | `80` | `80:F470` | `80:D36F` | Normal pass reads the $05 word from bank $80. |
| `80:F3D9` | `70 F4` | `80` | `80:F470` | `80:D396` | Alternate pass uses the same $05 word. |
| `80:F471` | `6B EF 81` | encoded | `81:EF6B` | `80:F470` | Full long operand for the selected controller. |
| `81:EF71` | `77 EF` | `81` | `81:EF77` | `81:EF6D` | Initialize. Bank $81 outer word. |
| `81:EF73` | `8C EF` | `81` | `81:EF8C` | `81:EF6D` | Track the owner attribute. Bank $81 outer word. |
| `81:EF75` | `9C EF` | `81` | `81:EF9C` | `81:EF6D` | Select the secondary state. Bank $81 outer word. |
| `81:EFA1` | `A7 EF` | `81` | `81:EFA7` | `81:EF9E` | Initialize free motion. Bank $81 inner word. |
| `81:EFA3` | `D9 EF` | `81` | `81:EFD9` | `81:EF9E` | Update motion. Bank $81 inner word. |
| `81:EFA5` | `EC EF` | `81` | `81:EFEC` | `81:EF9E` | Clear the record. Bank $81 inner word. |
| `81:A975` | `D3 82 82` | encoded | `82:82D3` | `81:A974` | Request one small record. |
| `81:EF7E` | `B4 80 82` | encoded | `82:80B4` | `81:EF7D` | Initial bounds service. |
| `81:EF88` | `07 8F 84` | encoded | `84:8F07` | `81:EF87` | Script initializer. |
| `81:EF8D` | `B4 80 82` | encoded | `82:80B4` | `81:EF8C` | Visibility before copying the owner attribute. |
| `81:EFD5` | `B4 80 82` | encoded | `82:80B4` | `81:EFD4` | Visibility on release into motion. |
| `81:EFE0` | `B4 80 82` | encoded | `82:80B4` | `81:EFDF` | Conditional visibility update. |
| `81:EFE8` | `74 81 82` | encoded | `82:8174` | `81:EFE7` | Update velocity and position. |
| `81:EFED` | `98 83 82` | encoded | `82:8398` | `81:EFEC` | Clear the slot. |
| `81:A96B` | `A3 83 82` | encoded | `82:83A3` | `81:A96A` | Clear the producer. |
| `81:A79F` | `A5 A7` | `81` | `81:A7A5` | `81:A79B` | Producer initialization. |
| `81:A7A1` | `D2 A7` | `81` | `81:A7D2` | `81:A79B` | Producer linked phase. |
| `81:A7A3` | `EB A8` | `81` | `81:A8EB` | `81:A79B` | Producer scatter phase. |
| `81:A804` | `0C A8` | `81` | `81:A80C` | `81:A7D4` | Initialize group. |
| `81:A806` | `A2 A8` | `81` | `81:A8A2` | `81:A7D4` | Outbound motion. |
| `81:A808` | `B5 A8` | `81` | `81:A8B5` | `81:A7D4` | Hold and reverse. |
| `81:A80A` | `D6 A8` | `81` | `81:A8D6` | `81:A7D4` | Return and clear. |
| `81:A8F0` | `F6 A8` | `81` | `81:A8F6` | `81:A8ED` | Scatter children. |
| `81:A8F2` | `3D A9` | `81` | `81:A93D` | `81:A8ED` | Independent movement. |
| `81:A8F4` | `55 A9` | `81` | `81:A955` | `81:A8ED` | Clear entire group. |
| `81:A885` | `6F A9` | `81` | `81:A96F` | `81:A884` | Request five small $05 children. |
| `81:A8B3` | `C4 A9` | `81` | `81:A9C4` | `81:A8B2` | Outbound placement. |
| `81:A8E9` | `C4 A9` | `81` | `81:A9C4` | `81:A8E8` | Return placement. |
| `80:F793` | `F9 F7` | `80` | `80:F7F9` | `80:D4FD` | Alias at projectile index zero. |
| `80:F795` | `F9 F7` | `80` | `80:F7F9` | `80:D4FD` | Producer projectile ID 1. |
| `80:F7FA` | `99 A7 81` | encoded | `81:A799` | `80:F7F9` | Long call from producer bridge. |
| `81:AA8A` | `92 AA` | `81` | `81:AA92` | `81:AA76` | Coordinate ordering index 0 in program bank $81. |
| `81:AA8C` | `BF AA` | `81` | `81:AABF` | `81:AA76` | Coordinate ordering index 2 in program bank $81. |
| `81:AA8E` | `BF AA` | `81` | `81:AABF` | `81:AA76` | Coordinate ordering index 4 in program bank $81. |
| `81:AA90` | `92 AA` | `81` | `81:AA92` | `81:AA76` | Coordinate ordering index 6 in program bank $81. |
| `81:AB08` | `10 AB` | `81` | `81:AB10` | `81:AB05` | Speed variant index 0 in program bank $81. |
| `81:AB0A` | `15 AB` | `81` | `81:AB15` | `81:AB05` | Speed variant index 2 in program bank $81. |
| `81:AB0C` | `1A AB` | `81` | `81:AB1A` | `81:AB05` | Speed variant index 4 in program bank $81. |
| `81:AB0E` | `1F AB` | `81` | `81:AB1F` | `81:AB05` | Speed variant index 6 in program bank $81. |
| `81:AA7E` | `EC AA` | `81` | `81:AAEC` | `81:AA7D` | First inner midpoint. |
| `81:AA85` | `EC AA` | `81` | `81:AAEC` | `81:AA84` | Second inner midpoint. |
| `80:F8F5` | `CC F9` | `80` | `80:F9CC` | `80:D55A` | Main ID 1 is Hoganmer. |
| `80:F9CD` | `81 AE 83` | encoded | `83:AE81` | `80:F9CC` | Hoganmer long call. |
| `83:AE91` | `D0 AE` | `83` | `83:AED0` | `83:AE83` | Main active state. |
| `83:AFC6` | `09 B1` | `83` | `83:B109` | `83:AFC5` | Main requests a projectile. |
| `83:B10A` | `58 83 82` | encoded | `82:8358` | `83:B109` | Projectile allocator. |
| `83:AEFE` | `9B AF` | `83` | `83:AF9B` | `83:AED2` | Action offset 4 selects the throw. |
| `83:AFA0` | `A8 AF` | `83` | `83:AFA8` | `83:AF9D` | Prepare. |
| `83:AFA2` | `B9 AF` | `83` | `83:AFB9` | `83:AF9D` | Await marker. |
| `83:AFA4` | `E5 AF` | `83` | `83:AFE5` | `83:AF9D` | Await completion. |
| `83:AFA6` | `F4 AF` | `83` | `83:AFF4` | `83:AF9D` | Post-throw phase. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D293

Select the restricted small-record pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17
80:D296   8   8   BEQ $80:D29D      ; A zero $1F17 selects the regular pass instead.
80:D298   8   8   JSR $D380         ; Use the sign-filtered pass for nonzero.
80:D29B   8   8   BRA $80:D2A0
```

### 80:D29D

Regular small-record pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; The main scheduler chooses the full pool walk.
```

### 80:D35B

Normal pass through 31 direct pages of $20 bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928
80:D360  16   8   TCD               ; Start D at $1928. SEP #$30 forces byte A and indices for every slot.
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip empty slots. Either sign of nonzero +$00 qualifies here.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of +$0E before dispatch.
80:D36B   8   8   LDA $0A           ; Multiply local +$0A by two in byte mode.
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Program bank $80 supplies the word at $F3CF+$0A.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08        ; Advance in ascending order to the exclusive bound $1D08.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Alternate pass through the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3
80:D38C   8   8   BPL $80:D39B      ; After the zero test only negative activity reaches the controller.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear +$0E bit 7 for a dispatched slot.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Same program-bank lookup and byte widths as $80:D36F.
80:D399   8   8   BRA $80:D3A3
```

### 80:D39B

Restricted pass for positive activity and common stepping.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; A positive active header bypasses the state routine. Only negative +$0E invokes the bounds service.
80:D39F   8   8   JSL $8280B4
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08        ; Stop before $1D08 after stepping by $20.
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F470

Small $05 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F470   8   8   JSL $81EF6B       ; Long call uses the full three-byte target in bank $81. RTL returns here for the local RTS.
80:F474   8   8   RTS
```

### 81:EF6B

Dispatch by +$01 with M8/X8 inherited from the pool.

```asm
; Source    M   X   Instruction       Interpretation
81:EF6B   8   8   LDX $01           ; The state is already an even byte displacement. No additional shift or validation.
81:EF6D   8   8   JSR ($EF71,X)     ; Read a word in program bank $81 and push a short return.
81:EF70   8   8   RTL               ; Each state eventually uses RTS. This RTL returns to the bridge.
```

### 81:EF77

State zero starts the attached record.

```asm
; Source    M   X   Instruction       Interpretation
81:EF77   8   8   LDA #$02
81:EF79   8   8   STA $01           ; Select state 2 and clear the display-order byte.
81:EF7B   8   8   STZ $12
81:EF7D   8   8   JSL $8280B4       ; Bounds check precedes script selection.
81:EF81   8   8   LDA #$02
81:EF83   8   8   STA $16           ; Use family 2.
81:EF85   8   8   LDA #$0A
81:EF87   8   8   JSL $848F07       ; Start selector $0A. No advance call occurs here.
81:EF8B   8   8   RTS
```

### 81:EF8C

State 2 copies a byte from a linked record.

```asm
; Source    M   X   Instruction       Interpretation
81:EF8C   8   8   JSL $8280B4       ; Apply camera-relative visibility to the current position first.
81:EF90   8   8   REP #$10
81:EF92   8  16   LDX $0C           ; Load the full owner address with 16-bit X.
81:EF94   8  16   LDA $0011,X
81:EF97   8  16   STA $11           ; Copy the owner's current +$11. This path has no local ownership test or position copy.
81:EF99   8  16   SEP #$10
81:EF9B   8   8   RTS
```

### 81:EF9C

State 4 dispatches a secondary byte.

```asm
; Source    M   X   Instruction       Interpretation
81:EF9C   8   8   LDX $02
81:EF9E   8   8   JMP ($EFA1,X)     ; A short indirect jump through bank $81 words keeps the original $EF6D return on the stack.
```

### 81:EFA7

Secondary state 0 sets free motion.

```asm
; Source    M   X   Instruction       Interpretation
81:EFA7   8   8   LDA #$02
81:EFA9   8   8   STA $02           ; Select secondary state 2 for future updates.
81:EFAB   8   8   LDA $11
81:EFAD   8   8   AND #$F0          ; Keep the high nibble of +$11 and OR in the entire byte at $7F:8300.
81:EFAF   8   8   ORA $7F8300
81:EFB3   8   8   STA $11
81:EFB5   8   8   LDA $0B           ; Use +$0B directly as a byte offset. The two word loads are two bytes apart.
81:EFB7   8   8   TAX
81:EFB8   8   8   REP #$20
81:EFBA  16   8   LDA $DBC8,X
81:EFBD  16   8   BIT $10           ; BIT on +$10 as a word sets V from +$11 bit 6.
81:EFBF  16   8   BVS $81:EFC5      ; A set bit keeps the first word. Otherwise take its two's complement.
81:EFC1  16   8   EOR #$FFFF
81:EFC4  16   8   INC A
81:EFC5  16   8   STA $1A
81:EFC7  16   8   LDA $DBCA,X
81:EFCA  16   8   STA $1C           ; Install the second word unchanged.
81:EFCC  16   8   SEP #$20
81:EFCE   8   8   STZ $1F
81:EFD0   8   8   LDA #$40
81:EFD2   8   8   STA $1E           ; Combined with +$1F=0, the $40 byte yields vertical deceleration only.
81:EFD4   8   8   JSL $8280B4       ; Recompute visibility at the existing coordinates.
81:EFD8   8   8   RTS
```

### 81:EFD9

Secondary state 2 uses the low bit of the shared counter.

```asm
; Source    M   X   Instruction       Interpretation
81:EFD9   8   8   LDA $0B9C
81:EFDC   8   8   LSR A             ; Carry receives $0B9C bit 0.
81:EFDD   8   8   BCC $81:EFE7      ; Even skips the bounds check.
81:EFDF   8   8   JSL $8280B4       ; Odd updates check visibility first.
81:EFE3   8   8   LDA $0E
81:EFE5   8   8   BEQ $81:EFEC      ; Odd updates with +$0E cleared branch into the common slot release.
81:EFE7   8   8   JSL $828174       ; Common position and velocity step.
81:EFEB   8   8   RTS
```

### 81:EFEC

Secondary state 4 releases this slot.

```asm
; Source    M   X   Instruction       Interpretation
81:EFEC   8   8   JSL $828398       ; Clear the header and flags via the shared service, then return through the outer dispatch.
81:EFF0   8   8   RTS
```

### 81:A96F

Allocate all five linked records in descending pointer order.

```asm
; Source    M   X   Instruction       Interpretation
81:A96F   8   8   REP #$10
81:A971   8  16   LDY #$0008        ; Start the byte displacement at 8 and step down by 2, through zero.
81:A974   8  16   JSL $8282D3       ; Each success sets Z and selects X in the small pool. The helper preserves Y.
81:A978   8  16   BNE $81:A9B3      ; Allocation failure rolls back the already reserved records.
81:A97A   8  16   INC $0000,X
81:A97D   8  16   LDA #$05
81:A97F   8  16   STA $000A,X       ; The $05 byte identifies the controller through $80:F3CF.
81:A982   8  16   LDA $18
81:A984   8  16   STA $0018,X       ; Copy +$18 and +$11 from the producer.
81:A987   8  16   LDA $11
81:A989   8  16   STA $0011,X
81:A98C   8  16   REP #$21
81:A98E  16  16   LDA #$0004
81:A991  16  16   BIT $10           ; Test producer attribute bit 6 after clearing carry. Keep +4 when clear and use -4 when set.
81:A993  16  16   BVC $81:A998
81:A995  16  16   LDA #$FFFC
81:A998  16  16   ADC $05
81:A99A  16  16   STA $0005,X       ; Apply the X offset. The Y word is copied unchanged.
81:A99D  16  16   LDA $08
81:A99F  16  16   STA $0008,X
81:A9A2  16  16   TDC
81:A9A3  16  16   STA $000C,X       ; TDC supplies the 16-bit producer address to child +$0C.
81:A9A6  16  16   SEP #$20
81:A9A8   8  16   STX $29,Y         ; Save the child address to producer +$29,Y. X and Y remain wide here.
81:A9AA   8  16   DEY
81:A9AB   8  16   DEY
81:A9AC   8  16   BPL $81:A974
81:A9AE   8  16   LDA #$01          ; Return A=1, Z clear after five successes.
81:A9B0   8  16   SEP #$10
81:A9B2   8   8   RTS
```

### 81:A9B3

Roll back a partial group on allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
81:A9B3   8  16   CPY #$0008        ; Y=8 leaves nothing to undo. Otherwise increase Y by two before loading the preceding success.
81:A9B6   8  16   BEQ $81:A9C1
81:A9B8   8  16   INY
81:A9B9   8  16   INY
81:A9BA   8  16   LDX $29,Y
81:A9BC   8  16   STZ $0000,X       ; Clear only the child's activity byte. The saved addresses remain.
81:A9BF   8  16   BRA $81:A9B3
```

### 81:A9C1

Failure return.

```asm
; Source    M   X   Instruction       Interpretation
81:A9C1   8  16   SEP #$12          ; Set Z and narrow the indices. The caller tests Z, not the value in A.
81:A9C3   8   8   RTS
```

### 81:A955

Producer directs all five small children to release.

```asm
; Source    M   X   Instruction       Interpretation
81:A955   8   8   REP #$10
81:A957   8  16   LDY #$0008
81:A95A   8  16   LDX $29,Y         ; Follow the same five words in reverse address order.
81:A95C   8  16   LDA #$04
81:A95E   8  16   STA $0001,X       ; Set each child's +$01 and +$02 both to 4. Their next dispatch selects the clear handler.
81:A961   8  16   STA $0002,X
81:A964   8  16   DEY
81:A965   8  16   DEY
81:A966   8  16   BPL $81:A95A
81:A968   8  16   SEP #$10
81:A96A   8   8   JSL $8283A3       ; Clear the producer after setting all child states.
81:A96E   8   8   RTS
```

### 82:82D3

Select the first free small record.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8  16   REP #$30
82:82D5  16  16   LDX #$1928
82:82D8  16  16   LDA $0000,X       ; Check the full two-byte header.
82:82DB  16  16   BEQ $82:833B      ; The shared exit leaves X wide and forces Z.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Increment by $20 until reaching $1D08. Exhaustion sets A=1 and clears Z.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01
82:82EC   8  16   RTL
```

### 82:833B

Shared successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Return in M8/X16 with Z set.
82:833D   8  16   RTL
```

### 82:8398

Release the selected small record.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear both bytes of +$00, +$02 and +$0E, covering both state bytes. The owner pointer is retained.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 82:8174

The shared routine updates velocities before position.

```asm
; Source    M   X   Instruction       Interpretation
82:8174   8   8   PHP
82:8175   8   8   REP #$20
82:8177  16   8   SEC
82:8178  16   8   LDA $1E
82:817A  16   8   AND #$00FF
82:817D  16   8   SBC $1C           ; Compute zero-extended +$1E minus the vertical velocity, then negate the result.
82:817F  16   8   EOR #$FFFF
82:8182  16   8   INC A
82:8183  16   8   STA $1C           ; Store VY minus $0040 in this case.
82:8185  16   8   SEC
82:8186  16   8   LDA $1F
82:8188  16   8   AND #$00FF        ; Only the low byte at +$1F matters despite the adjacent byte read.
82:818B  16   8   SBC $1A
82:818D  16   8   EOR #$FFFF
82:8190  16   8   INC A
82:8191  16   8   STA $1A           ; Analogously subtract +$1F from VX. Here the value is zero.
82:8193  16   8   BRA $82:820B      ; Branch into the common integrator with a wide accumulator.
```

### 81:A799

The intermediate producer has its own state table.

```asm
; Source    M   X   Instruction       Interpretation
81:A799   8   8   LDX $01
81:A79B   8   8   JSR ($A79F,X)     ; Program bank $81. Offset 2 drives the attached group. Offset 4 scatters or clears it.
81:A79E   8   8   RTL
```

### 81:A7A5

Intermediate setup.

```asm
; Source    M   X   Instruction       Interpretation
81:A7A5   8   8   LDA #$02
81:A7A7   8   8   STA $01           ; Enter producer phase 2 with health 2.
81:A7A9   8   8   STA $27
81:A7AB   8   8   STZ $28
81:A7AD   8   8   LDA #$02
81:A7AF   8   8   STA $26
81:A7B1   8   8   STZ $12
81:A7B3   8   8   REP #$10
81:A7B5   8  16   LDX $33           ; +$33 points one level farther up the ownership chain.
81:A7B7   8  16   LDA $0011,X
81:A7BA   8  16   STA $11           ; Copy the upper owner's attributes.
81:A7BC   8  16   LDX #$C06A
81:A7BF   8  16   STX $20
81:A7C1   8  16   SEP #$10
81:A7C3   8   8   JSL $8280B4
81:A7C7   8   8   LDA #$02
81:A7C9   8   8   STA $16
81:A7CB   8   8   LDA #$09
81:A7CD   8   8   JSL $848F07       ; Select family 2 script 9, distinct from the small record's selector $0A.
81:A7D1   8   8   RTS
```

### 81:A7D2

Producer executes its own substate before checking its upper owner.

```asm
; Source    M   X   Instruction       Interpretation
81:A7D2   8   8   LDX $02
81:A7D4   8   8   JSR ($A804,X)     ; Invoke one of four byte-indexed substates.
81:A7D7   8   8   JSL $8280B4
81:A7DB   8   8   REP #$10
81:A7DD   8  16   LDX $33
81:A7DF   8  16   LDA $0011,X
81:A7E2   8  16   STA $11           ; Refresh the producer's attribute from the upper owner.
81:A7E4   8  16   LDA $0027,X
81:A7E7   8  16   AND #$7F          ; If masked upper-owner health reaches zero, set producer state 4 and substate 0.
81:A7E9   8  16   BNE $81:A7F1
81:A7EB   8  16   LDA #$04
81:A7ED   8  16   STA $01
81:A7EF   8  16   STZ $02
81:A7F1   8  16   SEP #$10
81:A7F3   8   8   LDA $30
81:A7F5   8   8   PHA
81:A7F6   8   8   STZ $30
81:A7F8   8   8   JSL $849B43       ; Interaction test with +$30 temporarily clear, followed by contact.
81:A7FC   8   8   PLA
81:A7FD   8   8   STA $30
81:A7FF   8   8   JSL $849B03
81:A803   8   8   RTS
```

### 81:A880

At the end of producer setup, request all five children together.

```asm
; Source    M   X   Instruction       Interpretation
81:A880   8   8   LDA #$25
81:A882   8   8   STA $03           ; Prime a 37-visit counter.
81:A884   8   8   JSR $A96F         ; Single local caller of the group allocator.
81:A887   8   8   BNE $81:A897      ; Z clear indicates all five were created.
81:A889   8   8   REP #$10
81:A88B   8  16   LDX $33
81:A88D   8  16   INC $0036,X       ; Failure increments the upper owner's +$36 and clears the producer. Its caller at $A7D7 still has a tail.
81:A890   8  16   SEP #$10
81:A892   8   8   JSL $8283A3
81:A896   8   8   RTS
```

### 81:A897

Success keeps the producer active.

```asm
; Source    M   X   Instruction       Interpretation
81:A897   8   8   LDA #$02
81:A899   8   8   STA $16
81:A89B   8   8   LDA #$09
81:A89D   8   8   JSL $848F07       ; Reload its selector 9.
81:A8A1   8   8   RTS
```

### 81:A8A2

Outbound counter.

```asm
; Source    M   X   Instruction       Interpretation
81:A8A2   8   8   DEC $03
81:A8A4   8   8   BNE $81:A8AF      ; Nonzero updates move and distribute the linked children.
81:A8A6   8   8   LDA #$04
81:A8A8   8   8   STA $02
81:A8AA   8   8   LDA #$10
81:A8AC   8   8   STA $03           ; On expiry load a 16-visit hold.
81:A8AE   8   8   RTS
```

### 81:A8AF

Outbound movement.

```asm
; Source    M   X   Instruction       Interpretation
81:A8AF   8   8   JSR $AB03         ; Advance the producer.
81:A8B2   8   8   JMP $A9C4         ; Tail-call the placement routine with the five slot addresses.
```

### 81:A8B5

Hold followed by reversal.

```asm
; Source    M   X   Instruction       Interpretation
81:A8B5   8   8   DEC $03
81:A8B7   8   8   BNE $81:A8D5      ; Wait until zero.
81:A8B9   8   8   LDA #$06
81:A8BB   8   8   STA $02
81:A8BD   8   8   LDA #$25
81:A8BF   8   8   STA $03           ; Initialize a second 37-visit timer and negate both velocity words.
81:A8C1   8   8   REP #$20
81:A8C3  16   8   LDA $1A
81:A8C5  16   8   EOR #$FFFF
81:A8C8  16   8   INC A
81:A8C9  16   8   STA $1A
81:A8CB  16   8   LDA $1C
81:A8CD  16   8   EOR #$FFFF
81:A8D0  16   8   INC A
81:A8D1  16   8   STA $1C
81:A8D3  16   8   SEP #$20
81:A8D5   8   8   RTS
```

### 81:A8D6

On return expiry release the group.

```asm
; Source    M   X   Instruction       Interpretation
81:A8D6   8   8   DEC $03
81:A8D8   8   8   BNE $81:A8E5      ; Nonzero visits move as in the outbound state.
81:A8DA   8   8   REP #$10
81:A8DC   8  16   LDX $33
81:A8DE   8  16   INC $0036,X       ; Increment upper-owner +$36.
81:A8E1   8  16   SEP #$10
81:A8E3   8   8   BRA $81:A955      ; Take the explicit group-clear path.
```

### 81:A8E5

Return movement.

```asm
; Source    M   X   Instruction       Interpretation
81:A8E5   8   8   JSR $AB03
81:A8E8   8   8   JMP $A9C4         ; Redistribute the children after moving.
```

### 81:A8EB

Producer phase 4 uses three substate words.

```asm
; Source    M   X   Instruction       Interpretation
81:A8EB   8   8   LDX $02
81:A8ED   8   8   JMP ($A8F0,X)     ; Jump with the original short return address still stacked.
```

### 81:A8F6

Upper-owner loss causes a distinct release into free motion.

```asm
; Source    M   X   Instruction       Interpretation
81:A8F6   8   8   LDA #$02
81:A8F8   8   8   STA $02           ; Advance the producer's own substate.
81:A8FA   8   8   LDA $11
81:A8FC   8   8   AND #$F0
81:A8FE   8   8   ORA $7F8300
81:A902   8   8   STA $11
81:A904   8   8   REP #$20
81:A906  16   8   LDA #$0300
81:A909  16   8   BIT $10
81:A90B  16   8   BVS $81:A910
81:A90D  16   8   LDA #$FD00
81:A910  16   8   STA $1A           ; Producer starts with horizontal speed +$300 or -$300, vertical speed $300.
81:A912  16   8   LDA #$0300
81:A915  16   8   STA $1C
81:A917  16   8   SEP #$20
81:A919   8   8   STZ $1F
81:A91B   8   8   LDA #$40
81:A91D   8   8   STA $1E
81:A91F   8   8   REP #$10
81:A921   8  16   LDY #$0008
81:A924   8  16   LDX $29,Y         ; Follow child words +$31 through +$29.
81:A926   8  16   LDA #$04
81:A928   8  16   STA $0001,X       ; Set each main child phase to 4 and its secondary phase to zero.
81:A92B   8  16   STZ $0002,X
81:A92E   8  16   TYA
81:A92F   8  16   STA $000B,X       ; Copy only low Y to +$0B. Its values 8, 6, 4, 2 and 0 are byte offsets.
81:A932   8  16   DEY
81:A933   8  16   DEY
81:A934   8  16   BPL $81:A924
81:A936   8  16   SEP #$10
81:A938   8   8   JSL $8280B4
81:A93C   8   8   RTS
```

### 81:A93D

Moving producer checks the same counter bit as the small record.

```asm
; Source    M   X   Instruction       Interpretation
81:A93D   8   8   LDA $0B9C
81:A940   8   8   LSR A
81:A941   8   8   BCC $81:A950      ; Even visits go straight to motion.
81:A943   8   8   JSL $8280B4
81:A947   8   8   LDA $0E
81:A949   8   8   BNE $81:A950
81:A94B   8   8   JSL $8283A3       ; Odd and outside clears just the producer.
81:A94F   8   8   RTS
```

### 81:A950

Producer motion.

```asm
; Source    M   X   Instruction       Interpretation
81:A950   8   8   JSL $828174       ; Reuse the velocity update service.
81:A954   8   8   RTS
```

### 82:820B

Integrate velocity into 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add horizontal signed 8.8 speed to X starting with the fractional byte.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Carry and sign extension reach the X high byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract positive-up vertical speed from Y, again starting with its fraction.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Sign-extend the high-byte subtraction.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore saved flags and widths.
```

### 82:823D

Return to the byte-mode motion caller.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; Long return.
```

### 82:80B4

Visibility service checks camera-relative coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject unsigned X minus camera X plus 32 when at least 320.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Pass only if unsigned Y minus camera Y plus 16 is below 256.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; An out-of-bounds visit clears the flag byte.
82:80D8   8   8   RTL
```

### 82:80D9

In-range visibility.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Store $81.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Dispatch through display order. Small $05 initializes this offset to zero.
```

### 80:801B

Initial data bank.

```asm
; Source    M   X   Instruction       Interpretation
80:801B   8   8   LDA #$86
80:801D   8   8   PHA
80:801E   8   8   PLB               ; Install DB=$86. Absolute velocity table reads assume this bank, separate from program-bank dispatch.
```

### 80:D4A3

The intermediate producer uses a separate 64-byte pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D4A3   8   8   REP #$20
80:D4A5  16   8   LDA #$1428
80:D4A8  16   8   TCD               ; Normal pass starts with D=$1428 and forces byte widths.
80:D4A9  16   8   SEP #$30
80:D4AB   8   8   LDA $00
80:D4AD   8   8   BEQ $80:D4B2
80:D4AF   8   8   JSR $D4E9         ; Run the projectile dispatcher before the later small update.
80:D4B2   8   8   REP #$21
80:D4B4  16   8   TDC
80:D4B5  16   8   ADC #$0040
80:D4B8  16   8   CMP #$1628        ; Stop at $1628.
80:D4BB  16   8   BCC $80:D4A8
80:D4BD  16   8   SEP #$30
80:D4BF   8   8   RTS
```

### 80:D4E9

Projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D4E9   8   8   REP #$20
80:D4EB  16   8   LDA $05
80:D4ED  16   8   STA $22
80:D4EF  16   8   LDA $08
80:D4F1  16   8   STA $24
80:D4F3  16   8   SEP #$20
80:D4F5   8   8   LDA #$80
80:D4F7   8   8   TRB $0E
80:D4F9   8   8   LDA $0A           ; Selector 1 doubles to offset 2.
80:D4FB   8   8   ASL A
80:D4FC   8   8   TAX
80:D4FD   8   8   JMP ($F793,X)     ; Read program-bank word $80:F795. Word zero aliases the same bridge.
```

### 80:F7F9

Intermediate controller bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F7F9   8   8   JSL $81A799       ; A long call enters $81:A799.
80:F7FD   8   8   RTS
```

### 81:A80C

Producer direction preparation, attribute bit 6 set.

```asm
; Source    M   X   Instruction       Interpretation
81:A80C   8   8   LDA #$02
81:A80E   8   8   STA $02           ; Select outbound movement.
81:A810   8   8   LDA $35
81:A812   8   8   BIT $11
81:A814   8   8   BVC $81:A82B      ; When clear take the alternate selection.
81:A816   8   8   CMP #$0C
81:A818   8   8   BMI $81:A823
81:A81A   8   8   LDX #$0C
81:A81C   8   8   CMP #$18
81:A81E   8   8   BMI $81:A822
81:A820   8   8   LDX #$04
81:A822   8   8   TXA
81:A823   8   8   CMP #$04
81:A825   8   8   BPL $81:A83E      ; The set-bit path enforces a lower bound of 4 on the selected direction.
81:A827   8   8   LDA #$04
81:A829   8   8   BRA $81:A83E
```

### 81:A82B

Prepare signed producer speeds and select the motion variant.

```asm
; Source    M   X   Instruction       Interpretation
81:A82B   8   8   CMP #$1C
81:A82D   8   8   BMI $81:A831
81:A82F   8   8   LDA #$1C
81:A831   8   8   CMP #$14
81:A833   8   8   BPL $81:A83E
81:A835   8   8   LDX #$14
81:A837   8   8   CMP #$08
81:A839   8   8   BPL $81:A83D
81:A83B   8   8   LDX #$1C
81:A83D   8   8   TXA
81:A83E   8   8   ASL A             ; Scale the chosen direction by four for DB:$EEB7 and DB:$EEB9.
81:A83F   8   8   ASL A
81:A840   8   8   TAX
81:A841   8   8   STZ $0B
81:A843   8   8   REP #$21
81:A845  16   8   LDA $EEB7,X
81:A848  16   8   ASL A
81:A849  16   8   STA $1A           ; Double the horizontal word. A negative value adds two to the variant.
81:A84B  16   8   BPL $81:A855
81:A84D  16   8   INC $0B
81:A84F  16   8   INC $0B
81:A851  16   8   EOR #$FFFF
81:A854  16   8   INC A
81:A855  16   8   LSR A
81:A856  16   8   LSR A
81:A857  16   8   LSR A
81:A858  16   8   LSR A
81:A859  16   8   LSR A
81:A85A  16   8   LSR A
81:A85B  16   8   SEP #$20
81:A85D   8   8   STA $1F           ; Save the absolute horizontal value shifted down six bits.
81:A85F   8   8   REP #$20
81:A861  16   8   CLC
81:A862  16   8   LDA $EEB9,X
81:A865  16   8   ASL A
81:A866  16   8   STA $1C           ; Double the vertical word. A negative value adds four.
81:A868  16   8   BPL $81:A876
81:A86A  16   8   INC $0B
81:A86C  16   8   INC $0B
81:A86E  16   8   INC $0B
81:A870  16   8   INC $0B
81:A872  16   8   EOR #$FFFF
81:A875  16   8   INC A
81:A876  16   8   LSR A
81:A877  16   8   LSR A
81:A878  16   8   LSR A
81:A879  16   8   LSR A
81:A87A  16   8   LSR A
81:A87B  16   8   LSR A
81:A87C  16   8   SEP #$20
81:A87E   8   8   STA $1E           ; Save its absolute value shifted down six bits.
```

### 81:A9C4

Calculate the span between the moving producer and the upper owner's anchor.

```asm
; Source    M   X   Instruction       Interpretation
81:A9C4   8   8   REP #$31
81:A9C6  16  16   LDY $33           ; Read the upper owner pointer. Anchor X is owner X+8 if attribute bit 6 is set and X-8 otherwise.
81:A9C8  16  16   LDA #$0008
81:A9CB  16  16   BIT $10
81:A9CD  16  16   BVS $81:A9D2
81:A9CF  16  16   LDA #$FFF8
81:A9D2  16  16   ADC $0005,Y
81:A9D5  16  16   STA $0000
81:A9D8  16  16   LDA $0008,Y
81:A9DB  16  16   STA $0002         ; Save the owner's unmodified Y.
81:A9DE  16  16   SEP #$10
81:A9E0  16   8   LDA $05
81:A9E2  16   8   SEC
81:A9E3  16   8   SBC $0000
81:A9E6  16   8   BPL $81:A9EC
81:A9E8  16   8   EOR #$FFFF
81:A9EB  16   8   INC A
81:A9EC  16   8   STA $4204
81:A9EF  16   8   LDX #$06
81:A9F1  16   8   STX $4206         ; Divide the absolute horizontal difference by six using the hardware divider.
81:A9F4  16   8   LDA $08
81:A9F6  16   8   SEC
81:A9F7  16   8   SBC $0002
81:A9FA  16   8   BPL $81:AA00
81:A9FC  16   8   EOR #$FFFF
81:A9FF  16   8   INC A
81:AA00  16   8   STA $0006
81:AA03  16   8   NOP
81:AA04  16   8   LDA $4214
81:AA07  16   8   STA $0004
81:AA0A  16   8   LDA $0006
81:AA0D  16   8   STA $4204
81:AA10  16   8   STX $4206         ; Repeat for Y after saving the X quotient.
81:AA13  16   8   REP #$10
81:AA15  16  16   LDX #$0000
81:AA18  16  16   LDA $05
81:AA1A  16  16   CMP $0000
81:AA1D  16  16   BPL $81:AA2C
81:AA1F  16  16   INX               ; Set offset bit 1 if the producer X comparison is negative.
81:AA20  16  16   INX
81:AA21  16  16   STA $0008
81:AA24  16  16   LDA $0000
81:AA27  16  16   STA $000A
81:AA2A  16  16   BRA $81:AA35
```

### 81:AA2C

Sort endpoints per coordinate.

```asm
; Source    M   X   Instruction       Interpretation
81:AA2C  16  16   STA $000A
81:AA2F  16  16   LDA $0000
81:AA32  16  16   STA $0008
81:AA35  16  16   LDA $4214         ; Store the second quotient.
81:AA38  16  16   STA $0006
81:AA3B  16  16   LDA $08
81:AA3D  16  16   CMP $0002
81:AA40  16  16   BPL $81:AA51
81:AA42  16  16   INX               ; Negative Y comparison adds four to the dispatch offset.
81:AA43  16  16   INX
81:AA44  16  16   INX
81:AA45  16  16   INX
81:AA46  16  16   STA $000C
81:AA49  16  16   LDA $0002
81:AA4C  16  16   STA $000E
81:AA4F  16  16   BRA $81:AA5A
```

### 81:AA51

Place the center, end-adjacent and remaining two children.

```asm
; Source    M   X   Instruction       Interpretation
81:AA51  16  16   STA $000E
81:AA54  16  16   LDA $0002
81:AA57  16  16   STA $000C
81:AA5A  16  16   LDY $29           ; The +$29 child receives the midpoint formed by word addition and logical right shift.
81:AA5C  16  16   LDA $05
81:AA5E  16  16   CLC
81:AA5F  16  16   ADC $0000
81:AA62  16  16   LSR A
81:AA63  16  16   STA $0005,Y
81:AA66  16  16   STA $0010
81:AA69  16  16   LDA $08
81:AA6B  16  16   CLC
81:AA6C  16  16   ADC $0002
81:AA6F  16  16   LSR A
81:AA70  16  16   STA $0008,Y
81:AA73  16  16   STA $0012
81:AA76  16  16   JSR ($AA8A,X)     ; Select interpolation orientation from the coordinate comparisons.
81:AA79  16  16   LDX $2B
81:AA7B  16  16   LDY $2F
81:AA7D  16  16   JSR $AAEC         ; +$2F is halfway between +$2B and center.
81:AA80  16  16   LDX $2D
81:AA82  16  16   LDY $31
81:AA84  16  16   JSR $AAEC         ; +$31 is halfway between +$2D and center.
81:AA87  16  16   SEP #$30
81:AA89   8   8   RTS
```

### 81:AA92

Positive-slope placement.

```asm
; Source    M   X   Instruction       Interpretation
81:AA92  16  16   LDY $2B
81:AA94  16  16   LDA $0008
81:AA97  16  16   CLC
81:AA98  16  16   ADC $0004
81:AA9B  16  16   STA $0005,Y       ; Place +$2B one quotient from the lower X and lower Y endpoints.
81:AA9E  16  16   LDA $000C
81:AAA1  16  16   CLC
81:AAA2  16  16   ADC $0006
81:AAA5  16  16   STA $0008,Y
81:AAA8  16  16   LDY $2D
81:AAAA  16  16   LDA $000A
81:AAAD  16  16   SEC
81:AAAE  16  16   SBC $0004
81:AAB1  16  16   STA $0005,Y       ; Place +$2D one quotient back from the upper endpoints.
81:AAB4  16  16   LDA $000E
81:AAB7  16  16   SEC
81:AAB8  16  16   SBC $0006
81:AABB  16  16   STA $0008,Y
81:AABE  16  16   RTS
```

### 81:AABF

Negative-slope placement.

```asm
; Source    M   X   Instruction       Interpretation
81:AABF  16  16   LDY $2B
81:AAC1  16  16   LDA $0008
81:AAC4  16  16   CLC
81:AAC5  16  16   ADC $0004
81:AAC8  16  16   STA $0005,Y       ; Pair low X plus its quotient with high Y minus its quotient.
81:AACB  16  16   LDA $000E
81:AACE  16  16   SEC
81:AACF  16  16   SBC $0006
81:AAD2  16  16   STA $0008,Y
81:AAD5  16  16   LDY $2D
81:AAD7  16  16   LDA $000A
81:AADA  16  16   SEC
81:AADB  16  16   SBC $0004
81:AADE  16  16   STA $0005,Y       ; Use the other endpoint pair for +$2D.
81:AAE1  16  16   LDA $000C
81:AAE4  16  16   CLC
81:AAE5  16  16   ADC $0006
81:AAE8  16  16   STA $0008,Y
81:AAEB  16  16   RTS
```

### 81:AAEC

Two inner links use averaged coordinates.

```asm
; Source    M   X   Instruction       Interpretation
81:AAEC  16  16   LDA $0005,X
81:AAEF  16  16   CLC
81:AAF0  16  16   ADC $0010
81:AAF3  16  16   LSR A
81:AAF4  16  16   STA $0005,Y       ; Set the selected destination X to the half sum with center.
81:AAF7  16  16   LDA $0008,X
81:AAFA  16  16   CLC
81:AAFB  16  16   ADC $0012
81:AAFE  16  16   LSR A
81:AAFF  16  16   STA $0008,Y       ; Repeat for integer Y. No fractional coordinate is initialized.
81:AB02  16  16   RTS
```

### 81:AB03

Producer speed variant selection.

```asm
; Source    M   X   Instruction       Interpretation
81:AB03   8   8   LDX $0B
81:AB05   8   8   JMP ($AB08,X)     ; The index is two for negative X plus four for negative Y at preparation.
```

### 81:AB10

Producer motion variant 0.

```asm
; Source    M   X   Instruction       Interpretation
81:AB10   8   8   JSL $828174       ; Long call to the shared signed-speed update.
81:AB14   8   8   RTS
```

### 81:AB15

Producer motion variant 1.

```asm
; Source    M   X   Instruction       Interpretation
81:AB15   8   8   JSL $828195       ; Long call to the shared signed-speed update.
81:AB19   8   8   RTS
```

### 81:AB1A

Producer motion variant 2.

```asm
; Source    M   X   Instruction       Interpretation
81:AB1A   8   8   JSL $8281B2       ; Long call to the shared signed-speed update.
81:AB1E   8   8   RTS
```

### 81:AB1F

Producer motion variant 3.

```asm
; Source    M   X   Instruction       Interpretation
81:AB1F   8   8   JSL $8281CF       ; Long call to the shared signed-speed update.
81:AB23   8   8   RTS
```

### 80:D556

The main owner uses a third ID space.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Under M8/X8 the doubled main ID 1 selects $80:F8F5.
```

### 80:F9CC

Main $01 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9CC   8   8   JSL $83AE81       ; The long operand selects the Hoganmer entry.
80:F9D0   8   8   RTS
```

### 83:AE81

Upper owner dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:AE81   8   8   LDX $01
83:AE83   8   8   JSR ($AE8F,X)     ; State displacement 2 selects the active handler.
83:AE86   8   8   LDA $11
83:AE88   8   8   AND #$3F
83:AE8A   8   8   ORA $33
83:AE8C   8   8   STA $11           ; Merge the upper direction bits into the owner's attributes.
83:AE8E   8   8   RTL
```

### 83:AED0

Active Hoganmer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:AED0   8   8   LDX $02
83:AED2   8   8   JSR ($AEFA,X)     ; A secondary byte selects the action.
83:AED5   8   8   LDA $7F8300
83:AED9   8   8   STA $11
83:AEDB   8   8   JSL $849B43
83:AEDF   8   8   BEQ $83:AEF1
83:AEE1   8   8   LDA #$0E
83:AEE3   8   8   TRB $11
83:AEE5   8   8   LDA $27
83:AEE7   8   8   AND #$7F          ; Only the low seven health bits count for the death transition.
83:AEE9   8   8   BNE $83:AEF1
83:AEEB   8   8   LDA #$04
83:AEED   8   8   STA $01
83:AEEF   8   8   STA $0B
83:AEF1   8   8   JSL $8280B4
83:AEF5   8   8   JSL $849B03
83:AEF9   8   8   RTS
```

### 83:B109

Request the projectile that will produce the links.

```asm
; Source    M   X   Instruction       Interpretation
83:B109   8   8   JSL $828358       ; $82:8358 returns X16, distinct from the small allocator.
```

### 83:B10D

Initialize the projectile and its upper owner pointer.

```asm
; Source    M   X   Instruction       Interpretation
83:B10D   8  16   BNE $83:B141      ; Failure skips all writes to the new record.
83:B10F   8  16   INC $0000,X
83:B112   8  16   LDA #$01
83:B114   8  16   STA $000A,X       ; Local projectile ID 1.
83:B117   8  16   LDA $18
83:B119   8  16   STA $0018,X
83:B11C   8  16   LDA $39
83:B11E   8  16   STA $0035,X       ; Copy owner +$39 to the projectile's +$35.
83:B121   8  16   STZ $0028,X
83:B124   8  16   REP #$20
83:B126  16  16   LDA #$0014
83:B129  16  16   BIT $32           ; Test owner +$33 bit 6 for +20 or -20 initial X placement.
83:B12B  16  16   BVS $83:B130
83:B12D  16  16   LDA #$FFEC
83:B130  16  16   CLC
83:B131  16  16   ADC $05
83:B133  16  16   STA $0005,X
83:B136  16  16   LDA $08
83:B138  16  16   STA $0008,X
83:B13B  16  16   TDC
83:B13C  16  16   STA $0033,X       ; Store the main owner's D in projectile +$33.
83:B13F  16  16   SEP #$22          ; Signal success with Z set. Both outcomes narrow the indices.
83:B141   8  16   SEP #$10
83:B143   8   8   RTS
```

### 82:8358

Projectile pool allocator.

```asm
; Source    M   X   Instruction       Interpretation
82:8358   8   8   REP #$30
82:835A  16  16   LDX #$1428        ; First candidate $1428.
82:835D  16  16   LDA $0000,X
82:8360  16  16   BEQ $82:833B      ; Share the small allocator's success exit.
82:8362  16  16   TXA
82:8363  16  16   CLC
82:8364  16  16   ADC #$0040
82:8367  16  16   TAX
82:8368  16  16   CPX #$1628        ; Step by $40 to just before $1628.
82:836B  16  16   BCC $82:835D
82:836D  16  16   SEP #$20
82:836F   8  16   LDA #$01
82:8371   8  16   RTL
```

### 83:AF9B

Hoganmer action 4 selects the throw substate.

```asm
; Source    M   X   Instruction       Interpretation
83:AF9B   8   8   LDX $03
83:AF9D   8   8   JMP ($AFA0,X)     ; Use +$03 directly as a byte displacement.
```

### 83:AFA8

Prepare the throw.

```asm
; Source    M   X   Instruction       Interpretation
83:AFA8   8   8   LDA #$02
83:AFAA   8   8   STA $03           ; Select substate 2.
83:AFAC   8   8   JSL $84A07C
83:AFB0   8   8   STA $39           ; Store the direction argument for the projectile.
83:AFB2   8   8   LDA #$02
83:AFB4   8   8   JSL $848F07       ; Start selector 2.
83:AFB8   8   8   RTS
```

### 83:AFB9

Request a ball at the marker.

```asm
; Source    M   X   Instruction       Interpretation
83:AFB9   8   8   LDA $0F
83:AFBB   8   8   BIT #$01
83:AFBD   8   8   BEQ $83:AFCC      ; Until flag bit 0 is set, skip allocation and continue to contact.
83:AFBF   8   8   LDA #$04
83:AFC1   8   8   STA $03
83:AFC3   8   8   STZ $36           ; Clear the completion signal.
83:AFC5   8   8   JSR $B109
83:AFC8   8   8   BEQ $83:AFCC      ; Z set indicates allocation succeeded. Otherwise signal completion immediately.
83:AFCA   8   8   INC $36
83:AFCC   8   8   REP #$10
83:AFCE   8  16   LDX #$C41F
83:AFD1   8  16   STX $20
83:AFD3   8  16   JSL $849B03       ; Temporary contact with offset $C41F.
```

### 83:AFD7

Restore contact offset and tick.

```asm
; Source    M   X   Instruction       Interpretation
83:AFD7   8   8   REP #$10
83:AFD9   8  16   LDX #$C423
83:AFDC   8  16   STX $20           ; Restore $C423.
83:AFDE   8  16   SEP #$10
83:AFE0   8   8   JSL $848EEA       ; Wait substate also reaches this script tick.
83:AFE4   8   8   RTS
```

### 83:AFE5

Wait for the producer's completion signal.

```asm
; Source    M   X   Instruction       Interpretation
83:AFE5   8   8   LDA $36
83:AFE7   8   8   BEQ $83:AFE0      ; Keep ticking while +$36 is zero.
83:AFE9   8   8   LDA #$06
83:AFEB   8   8   STA $03
83:AFED   8   8   LDA #$04
83:AFEF   8   8   JSL $848F07       ; Once signaled, enter substate 6 and start selector 4.
83:AFF3   8   8   RTS
```

## Sources

- `docs/enemies/native/x1-small-explosion-slots.md`
- `XSharp/Engine/X1SmallEffectSlots.cs`
- `docs/levels/x1-event-review.md`
- `docs/enemies/common-enemy-inventory.json`
- `XSharp/Engine/Entities/Enemies/Hoganmer/Hoganmer.cs`
- `XSharp/Engine/Entities/Enemies/Hoganmer/HoganmerSpikeBall.cs`

## Open questions

- X1 USA SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Zero type 1 $05 tuples out of 1,147. The 18 type 3 $01 placements span stages $02, $04, $05, $07, $09 and $0A. Stage $04 alone passes $80. No claim that every placement produces the chain.
- The immediate $05 writes at $81:C39E and $84:A42C follow calls to $82:8358 and $82:82B9 in different pools. Only $81:A97D among these three follows $82:82D3. A computed ID at $80:A335 yields 0 or 6. Indirect producers remain possible.
- Static tracing assumes the startup data bank $86 and normal ascending scheduler order. Dynamic occupancy, interrupted owner loss during a failed group reservation and exact in-game cadence remain unverified.
- HoganmerSpikeBall.cs defines five chain animations. That count agrees with the producer. It does not establish equivalence of small-slot pressure, retained fractional coordinates, scatter physics or timer ordering.
