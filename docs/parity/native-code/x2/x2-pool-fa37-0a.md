# X2 — X2 $FA37 selector $0A, reversible vertical motion under stage 01 weather

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Two verified callers at $29:D0EE and $29:D193 reserve a projectile from eight $40-byte slots. Their parent is type 1 ID $1B with eight stage 01 placements. On creation the projectile either starts at rest at the bottom or already moving down from the top. The weather byte controls the sign of the target speed. The current speed changes by eight subpixels, including on equality. A strict boundary crossing retires the object before any weapon scan. Only an in-range shot with a nonzero weapon result requests a secondary effect. The downward producer stores the top into $000C,Y using the profile displacement. This leaves the slot top unwritten on that path.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Slot direct page | +$00 | 1 | Active low header in the $40-byte projectile pool. | `80:D162`, `00:DB21`, `29:D0FB`, `29:D1A0`, `00:DB5E` |
| Slot direct page | +$01 | 1 | Primary byte offset, zero on creation then two. | `29:D0FE`, `29:D1A3`, `02:D922`, `02:D982` |
| Slot direct page | +$02 | 2 | Cleared subordinate bytes, no secondary dispatch observed. | `02:D984`, `02:D986`, `00:DB60` |
| Slot direct page | +$05 | 2 | Accepted integer X around player X. This controller has no horizontal integration. | `29:D13F`, `29:D1E2`, `80:D1AC` |
| Slot direct page | +$07 | 3 | Fraction and integer Y. Producers set only the integer word. | `29:D145`, `29:D1E8`, `00:DA08`, `00:DA16`, `00:DA1E` |
| Slot direct page | +$0A | 1 | Selector $0A in the independent $FA37 pool. | `29:D0F6`, `29:D19B`, `80:D1BA` |
| Slot direct page | +$0B | 1 | Bit 7 selects bottom start at rest or top start with doubled negative speed. | `29:D10B`, `29:D1AE`, `02:D941` |
| Slot direct page | +$0C | 2 | Top for nonnegative speed. Explicitly set by the upward producer only. | `29:D14E`, `29:D1EB`, `04:D90A` |
| Slot direct page | +$0E | 1 | Previous visibility after clearing bit 7. A zero byte suppresses weapon resolution. | `80:D1B8`, `08:D7A8`, `00:D87B`, `00:D882` |
| Slot direct page | +$11 | 1 | Copied from $7F833A on admission. | `02:D95E`, `02:D962` |
| Slot direct page | +$12 | 1 | Presentation dispatch offset two. | `02:D970`, `00:D886` |
| Slot direct page | +$16 | 1 | Initialization selector $3B. | `02:D966` |
| Slot direct page | +$18 | 1 | Copied from $7F823A on admission. | `02:D958`, `02:D95C` |
| Slot direct page | +$1A | 2 | Bottom coordinate for negative velocity. Both producers set it. | `29:D148`, `29:D1F1`, `04:D914` |
| Slot direct page | +$1C | 2 | Current signed 8.8 velocity, positive upward. Step by eight before integration. | `02:D93D`, `02:D94F`, `04:D8DD`, `00:DA08`, `04:D904` |
| Slot direct page | +$1E | 2 | Target signed speed. Weather changes its sign and preserves magnitude. | `02:D93B`, `02:D94D`, `04:D8FD`, `04:D8CF` |
| Slot direct page | +$20 | 2 | Rectangle word $DED4 with data bank $06. | `02:D954`, `08:D866` |
| Slot direct page | +$22 | 4 | Integer X then Y captured by normal dispatch. Alternate dispatch starts after this snapshot. | `80:D1AE`, `80:D1B2`, `80:D18A` |
| Slot direct page | +$26 | 1 | Initialized to one. No player-contact call seen on the two entry paths. | `02:D976` |
| Slot direct page | +$27 | 1 | One initial HP, bit 7 flagged by the ordinary weapon resolver and stripped on next scan. | `02:D97A`, `08:D79E`, `08:DB28`, `08:DB36` |
| Slot direct page | +$28 | 1 | Class three for the weapon response table. | `02:D97E`, `08:DAB2`, `08:DAB9` |
| Slot direct page | +$30 | 1 | Nonzero suppresses weapon testing. | `02:D972`, `08:D7A4` |
| Absolute WRAM | $1F53 | 1 | Weather force. Zero holds the previous target, one requests upward and two requests downward. | `04:D8E4`, `29:D0AD`, `29:D154`, `29:D1F5`, `29:D020` |
| Absolute WRAM | $1F54 | 1 | Parent profile selected by the stage parameter. | `29:D003`, `29:D005` |
| Absolute WRAM | $09DD | 2 | Player X used for range tests and random placement. | `29:D26F`, `29:D12E`, `29:D1D1` |
| Absolute WRAM | $09E0 | 2 | Player Y tested against the parent profile. | `29:D283` |
| Type 1 parent $1B | +$02 | 1 | Mode byte from a nine-byte profile. | `29:D012`, `29:D02D` |
| Type 1 parent $1B | +$03 | 1 | Phase offset in the selected code table. | `29:D014`, `29:D06A`, `29:D082` |
| Type 1 parent $1B | +$0B | 1 | Stage 01 placements 12,19,43 use profile 0. Placements 74,101,113,122,135 use 2,1,3,1,2 respectively. | `29:D003`, `29:D00C`, `29:D110`, `29:D1B3` |
| Type 1 parent $1B | +$11 | 1 | Spawn delay starts at one, decremented in active phases. The effect cap check precedes reload. | `29:D001`, `29:D0B8`, `29:D0CC`, `29:D15F`, `29:D171` |
| Type 1 parent $1B | +$1A | 2 | Alternating timer starts at ten and decrements before phase work. | `29:CFF7`, `29:D064`, `29:D09E` |
| DBR $06 | $E9D9 + 9*p | 9 | Mode, then four little-endian words left, right, top and bottom. Rows are (0,928,1728,792,960), (4,3616,4128,1040,1504), (4,3424,4224,1528,1744), (4,3872,4064,1824,2016). | `29:D00F`, `29:D135`, `29:D13A`, `29:D14B`, `29:D142` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:D927` | `2B D9` | `02` | `02:D92B` | `02:D924` | Bank 02 word at byte offset 0 selects projectile admission. |
| `02:D929` | `89 D9` | `02` | `02:D989` | `02:D924` | Bank 02 word at byte offset 2 selects weather-driven vertical motion and contact. |
| `02:D952` | `D4 DE` | `06` | `06:DED4` | `02:D951` | Immediate word passed to +$20. The four descriptor bytes encode center (0,0) and half extents (8,8) under DBR $06. |
| `80:F687` | `59 F7` | `80` | `80:F759` | `80:D01C` | Type 1 ID $1A sibling bridge at $F653 + $34. |
| `80:F689` | `5E F7` | `80` | `80:F75E` | `80:D01C` | Type 1 ID $1B weather producer bridge at $F653 + $36. |
| `29:CFE2` | `E6 CF` | `29` | `29:CFE6` | `29:CFDF` | Bank 29 word at byte offset 0 selects parent initialization. |
| `29:CFE4` | `1B D0` | `29` | `29:D01B` | `29:CFDF` | Bank 29 word at byte offset 2 selects parent update. |
| `29:D032` | `38 D0` | `29` | `29:D038` | `29:D02F` | Bank 29 word at byte offset 0 selects fixed upward cycle. |
| `29:D034` | `4C D0` | `29` | `29:D04C` | `29:D02F` | Bank 29 word at byte offset 2 selects fixed downward cycle available in code. |
| `29:D036` | `60 D0` | `29` | `29:D060` | `29:D02F` | Bank 29 word at byte offset 4 selects alternating cycle. |
| `29:D03E` | `42 D0` | `29` | `29:D042` | `29:D03A` | Bank 29 word at byte offset 0 selects initial request $1C. |
| `29:D040` | `AB D0` | `29` | `29:D0AB` | `29:D03A` | Bank 29 word at byte offset 2 selects upward producer. |
| `29:D052` | `56 D0` | `29` | `29:D056` | `29:D04E` | Bank 29 word at byte offset 0 selects initial request $1D. |
| `29:D054` | `52 D1` | `29` | `29:D152` | `29:D04E` | Bank 29 word at byte offset 2 selects downward producer. |
| `29:D0A3` | `F5 D1` | `29` | `29:D1F5` | `29:D06C` | Bank 29 word at byte offset 0 selects neutral interval. |
| `29:D0A5` | `AB D0` | `29` | `29:D0AB` | `29:D06C` | Bank 29 word at byte offset 2 selects upward producer. |
| `29:D0A7` | `F5 D1` | `29` | `29:D1F5` | `29:D06C` | Bank 29 word at byte offset 4 selects neutral interval. |
| `29:D0A9` | `52 D1` | `29` | `29:D152` | `29:D06C` | Bank 29 word at byte offset 6 selects downward producer. |
| `29:D010` | `D9 E9` | `06` | `06:E9D9` | `29:D00F` | Profile mode, stride nine bytes under normal DBR $06. |
| `29:D09C` | `FD E9` | `06` | `06:E9FD` | `29:D09B` | Four word intervals indexed by phase under normal DBR $06. |
| `29:D136` | `DA E9` | `06` | `06:E9DA` | `29:D135` | Left inclusive under normal DBR $06. |
| `29:D13B` | `DC E9` | `06` | `06:E9DC` | `29:D13A` | Right exclusive under normal DBR $06. |
| `29:D143` | `E0 E9` | `06` | `06:E9E0` | `29:D142` | Bottom under normal DBR $06. |
| `29:D14C` | `DE E9` | `06` | `06:E9DE` | `29:D14B` | Top under normal DBR $06. |
| `29:D1D9` | `DA E9` | `06` | `06:E9DA` | `29:D1D8` | Left inclusive under normal DBR $06. |
| `29:D1DE` | `DC E9` | `06` | `06:E9DC` | `29:D1DD` | Right exclusive under normal DBR $06. |
| `29:D1E6` | `DE E9` | `06` | `06:E9DE` | `29:D1E5` | Top under normal DBR $06. |
| `29:D1EF` | `E0 E9` | `06` | `06:E9E0` | `29:D1EE` | Bottom under normal DBR $06. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Take the normal snapshot path. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Start at the common status and ID logic. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Refresh visibility when the prior status is negative. |
| `80:FACB` | `22 D9 02` | encoded | `02:D922` | `80:FACA` | Call bank $02 with direct page still on the projectile. |
| `02:D92C` | `42 CB 08` | encoded | `08:CB42` | `02:D92B` | Advance random state once. |
| `02:D96B` | `90 C6 08` | encoded | `08:C690` | `02:D96A` | Initialize sequence zero. |
| `02:D98A` | `E1 D8 04` | encoded | `04:D8E1` | `02:D989` | Adjust sign of target from applied weather. |
| `02:D98E` | `CA D8 04` | encoded | `04:D8CA` | `02:D98D` | Step the velocity toward or through its target. |
| `02:D992` | `02 DA 00` | encoded | `00:DA02` | `02:D991` | Integrate Y only. |
| `02:D996` | `01 D9 04` | encoded | `04:D901` | `02:D995` | Compare the new integer Y to the bound for the current direction. |
| `02:D99C` | `9A D7 08` | encoded | `08:D79A` | `02:D99B` | Scan eligible weapon slots using the existing visibility latch. |
| `02:D9A2` | `59 D8 00` | encoded | `00:D859` | `02:D9A1` | Zero result refreshes visibility and keeps the slot. |
| `02:D9A6` | `F0 E0 08` | encoded | `08:E0F0` | `02:D9A5` | Request secondary effect before release. |
| `02:D9AA` | `5C DB 00` | encoded | `00:DB5C` | `02:D9A9` | Both exits clear the header without following +$0C as a placement pointer. |
| `08:D7BC` | `65 D8 08` | encoded | `08:D865` | `08:D7BB` | Use receiver and weapon rectangle words. |
| `08:D7C2` | `9B DA` | `08` | `08:DA9B` | `08:D7C1` | Resolve the first eligible overlap. |
| `08:DB5E` | `91 E1 08` | encoded | `08:E191` | `08:DB5D` | Compute the shared contact position. |
| `08:E0F4` | `1E 85 00` | encoded | `00:851E` | `08:E0F3` | Send control request $23. |
| `08:E0C4` | `97 DA 00` | encoded | `00:DA97` | `08:E0C3` | Request a $20-byte type 1 record. |
| `80:F75F` | `DD CF 29` | encoded | `29:CFDD` | `80:F75E` | Call the stage controller in bank $29. |
| `29:CFE7` | `B4 DE 08` | encoded | `08:DEB4` | `29:CFE6` | Count other type 1 slots matching +$0A. |
| `29:CFEF` | `4B DB 00` | encoded | `00:DB4B` | `29:CFEE` | Release duplicate with the placement-aware helper. |
| `29:D01C` | `5A D2` | `29` | `29:D25A` | `29:D01B` | Check player against expanded X and exact Y ranges. |
| `29:D024` | `F1 D2` | `29` | `29:D2F1` | `29:D023` | Clean up the two parent links. |
| `29:D02A` | `4B DB 00` | encoded | `00:DB4B` | `29:D029` | Release the parent. |
| `29:D045` | `00 D2` | `29` | `29:D200` | `29:D044` | Attempt the parent side allocation. |
| `29:D059` | `00 D2` | `29` | `29:D200` | `29:D058` | Attempt the parent side allocation. |
| `29:D071` | `F1 D2` | `29` | `29:D2F1` | `29:D070` | Release tracked side allocations. |
| `29:D095` | `00 D2` | `29` | `29:D200` | `29:D094` | Request the side allocations. |
| `29:D0B6` | `98 D2` | `29` | `29:D298` | `29:D0B5` | Apply the player-range check for the secondary setting. |
| `29:D0C0` | `C9 D2` | `29` | `29:D2C9` | `29:D0BF` | Carry set at 32 or more type 1 ID $1A objects. |
| `29:D0C6` | `42 CB 08` | encoded | `08:CB42` | `29:D0C5` | Advance random state for the delay. |
| `29:D0CF` | `42 CB 08` | encoded | `08:CB42` | `29:D0CE` | New random value selects pool. |
| `29:D0E2` | `97 DA 00` | encoded | `00:DA97` | `29:D0E1` | Other values request the short sibling. |
| `29:D0EF` | `1C DB 00` | encoded | `00:DB1C` | `29:D0EE` | Request the $1318 pool. X returns at word width. |
| `29:D11D` | `42 CB 08` | encoded | `08:CB42` | `29:D11C` | Advance random state on every retry. |
| `29:D15D` | `98 D2` | `29` | `29:D298` | `29:D15C` | Apply the secondary setting. |
| `29:D165` | `C9 D2` | `29` | `29:D2C9` | `29:D164` | Same 32-object check before reloading delay. |
| `29:D16B` | `42 CB 08` | encoded | `08:CB42` | `29:D16A` | Advance random state. |
| `29:D174` | `42 CB 08` | encoded | `08:CB42` | `29:D173` | Advance again to choose pool. |
| `29:D187` | `97 DA 00` | encoded | `00:DA97` | `29:D186` | Otherwise allocate the sibling. |
| `29:D194` | `1C DB 00` | encoded | `00:DB1C` | `29:D193` | Request a projectile. X returns at word width. |
| `29:D1C0` | `42 CB 08` | encoded | `08:CB42` | `29:D1BF` | Reroll until X is in range. |
| `29:D1FE` | `98 D2` | `29` | `29:D298` | `29:D1FD` | Continue with the secondary setting. |
| `29:D2D0` | `B4 DE 08` | encoded | `08:DEB4` | `29:D2CF` | Count matching slots as a byte displacement. |
| `80:FA4B` | `CA FA` | `80` | `80:FACA` | `80:D1BE` | Selector $0A at twice its ID in the bank $80 directory based at $FA37. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8038

Startup bank selection for the absolute data accesses.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06          ; Load bank $06.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Select DBR $06.
```

### 80:D15A

Normal scan of the eight $40-byte projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; First direct page $1318.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Empty slots bypass the handler.
80:D166   8   8   JSR $D1AA         ; Take the normal snapshot path.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A nonzero global switches to the other scan tail.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040
80:D174  16   8   CMP #$1518        ; Exclusive end $1518.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Alternate pass can enter after the snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197
80:D188   8   8   BPL $80:D18F      ; Nonnegative active header bypasses dispatch on this pass.
80:D18A   8   8   JSR $D1B4         ; Start at the common status and ID logic.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Status-only refresh and alternate scan tail.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197
80:D193   8   8   JSL $00D859       ; Refresh visibility when the prior status is negative.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Check for a return to the normal scan tail.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518        ; Same range and step.
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Snapshot position and route by slot ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save the prior X word.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save the prior Y word.
80:D1B4  16   8   SEP #$20
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear only bit 7 of status.
80:D1BA   8   8   LDA $0A           ; Double this pool selector.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Tail jump through the $FA37 directory.
```

### 80:FACA

Projectile ID $0A bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FACA   8   8   JSL $02D922       ; Call bank $02 with direct page still on the projectile.
80:FACE   8   8   RTS               ; Return to whichever scan entered the dispatcher.
```

### 02:D922

Two-way motion controller.

```asm
; Source    M   X   Instruction       Interpretation
02:D922   8   8   LDX $01           ; +$01 is an unscaled even byte offset.
02:D924   8   8   JMP ($D927,X)     ; Read a bank $02 code word.
```

### 02:D92B

Initialize the velocity pair and collision receiver.

```asm
; Source    M   X   Instruction       Interpretation
02:D92B   8   8   JSL $08CB42       ; Advance random state once.
02:D92F   8   8   REP #$20
02:D931  16   8   LDA $09D6         ; Read the resulting state word.
02:D934  16   8   AND #$003F
02:D937  16   8   CLC
02:D938  16   8   ADC #$0180        ; Base magnitude is $0180 to $01BF inclusive.
02:D93B  16   8   STA $1E           ; Set target.
02:D93D  16   8   STZ $1C           ; Begin at rest if bit 7 is set.
02:D93F  16   8   LDA $0B
02:D941  16   8   BIT #$0080        ; Test the low byte only.
02:D944  16   8   BNE $02:D951      ; Set bit skips negation.
02:D946  16   8   LDA $1E
02:D948  16   8   ASL A
02:D949  16   8   EOR #$FFFF
02:D94C  16   8   INC A
02:D94D  16   8   STA $1E           ; Clear bit selects negative twice the base.
02:D94F  16   8   STA $1C           ; Start current velocity equal to that negative target.
02:D951  16   8   LDA #$DED4        ; Rectangle word $DED4 in the normal data bank.
02:D954  16   8   STA $20           ; Bind rectangle once.
02:D956  16   8   SEP #$30
02:D958   8   8   LDA $7F823A
02:D95C   8   8   STA $18           ; Copy indexed runtime value to +$18.
02:D95E   8   8   LDA $7F833A
02:D962   8   8   STA $11           ; Copy second runtime value to +$11.
02:D964   8   8   LDA #$3B
02:D966   8   8   STA $16           ; Set selector $3B.
02:D968   8   8   LDA #$00
02:D96A   8   8   JSL $08C690       ; Initialize sequence zero.
02:D96E   8   8   LDA #$02
02:D970   8   8   STA $12           ; Visibility dispatch offset two.
02:D972   8   8   STZ $30           ; Clear the weapon-scan inhibit byte.
02:D974   8   8   LDA #$01
02:D976   8   8   STA $26
02:D978   8   8   LDA #$01
02:D97A   8   8   STA $27           ; Set one unit in the low seven bits.
02:D97C   8   8   LDA #$03
02:D97E   8   8   STA $28           ; Weapon response class three.
02:D980   8   8   LDA #$02
02:D982   8   8   STA $01           ; Next primary offset is two.
02:D984   8   8   STZ $02
02:D986   8   8   STZ $03           ; Clear remaining substate and return before any movement.
02:D988   8   8   RTL
```

### 02:D989

Resolve force, motion, exit and weapon reaction in that order.

```asm
; Source    M   X   Instruction       Interpretation
02:D989   8   8   JSL $04D8E1       ; Adjust sign of target from applied weather.
02:D98D   8   8   JSL $04D8CA       ; Step the velocity toward or through its target.
02:D991   8   8   JSL $00DA02       ; Integrate Y only.
02:D995   8   8   JSL $04D901       ; Compare the new integer Y to the bound for the current direction.
02:D999   8   8   BCS $02:D9A9      ; Carry set bypasses contact and its secondary effect.
02:D99B   8   8   JSL $08D79A       ; Scan eligible weapon slots using the existing visibility latch.
02:D99F   8   8   BNE $02:D9A5      ; A nonzero result requests the effect.
02:D9A1   8   8   JML $00D859       ; Zero result refreshes visibility and keeps the slot.
```

### 02:D9A5

A weapon result and a bounds exit share retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D9A5   8   8   JSL $08E0F0       ; Request secondary effect before release.
02:D9A9   8   8   JML $00DB5C       ; Both exits clear the header without following +$0C as a placement pointer.
```

### 04:D8E1

Choose the target sign without changing its magnitude.

```asm
; Source    M   X   Instruction       Interpretation
04:D8E1   8   8   PHP
04:D8E2   8   8   SEP #$20
04:D8E4   8   8   LDA $1F53         ; Read applied weather byte.
04:D8E7   8   8   BEQ $04:D8FF      ; Zero leaves the previous target intact.
04:D8E9   8   8   CMP #$01
04:D8EB   8   8   REP #$20
04:D8ED  16   8   BNE $04:D8F5      ; Nonzero values other than one request a negative target.
04:D8EF  16   8   LDA $1E
04:D8F1  16   8   BPL $04:D8FF      ; One retains an already nonnegative target.
04:D8F3  16   8   BRA $04:D8F9      ; Otherwise negate.
```

### 04:D8F5

Conditionally negate the target word and restore flags.

```asm
; Source    M   X   Instruction       Interpretation
04:D8F5  16   8   LDA $1E
04:D8F7  16   8   BMI $04:D8FF      ; Keep a negative target in the second case.
04:D8F9  16   8   EOR #$FFFF        ; Two-complement negation.
04:D8FC  16   8   INC A
04:D8FD  16   8   STA $1E           ; Only the target changes.
04:D8FF  16   8   PLP
```

### 04:D900

Return from sign selection.

```asm
; Source    M   X   Instruction       Interpretation
04:D900   8   8   RTL               ; Caller flags restored.
```

### 04:D8CA

Compare speed and target using the N bit of their difference.

```asm
; Source    M   X   Instruction       Interpretation
04:D8CA   8   8   PHP
04:D8CB   8   8   REP #$20
04:D8CD  16   8   LDA $1C
04:D8CF  16   8   CMP $1E
04:D8D1  16   8   BMI $04:D8D9      ; Negative difference takes the addition path.
04:D8D3  16   8   SEC
04:D8D4  16   8   SBC #$0008        ; A difference of zero also subtracts eight.
04:D8D7  16   8   BRA $04:D8DD      ; Rejoin for the common store.
```

### 04:D8D9

Increment if below and store on both paths.

```asm
; Source    M   X   Instruction       Interpretation
04:D8D9  16   8   CLC
04:D8DA  16   8   ADC #$0008        ; Add eight without clamping.
04:D8DD  16   8   STA $1C           ; A fixed target therefore permits a two-value oscillation.
04:D8DF  16   8   PLP
```

### 04:D8E0

Return from the velocity step.

```asm
; Source    M   X   Instruction       Interpretation
04:D8E0   8   8   RTL               ; Return with original widths.
```

### 00:DA02

Subtract signed 8.8 vertical speed from 16.8 Y.

```asm
; Source    M   X   Instruction       Interpretation
00:DA02   8   8   PHP
00:DA03   8   8   REP #$20
00:DA05  16   8   LDA $07
00:DA07  16   8   SEC
00:DA08  16   8   SBC $1C           ; Subtract from fraction and low integer byte together.
00:DA0A  16   8   STA $07
00:DA0C  16   8   SEP #$20
00:DA0E   8   8   BIT $1D
00:DA10   8   8   BMI $00:DA1A      ; Branch on speed sign with borrow preserved.
00:DA12   8   8   LDA $09
00:DA14   8   8   SBC #$00          ; For nonnegative speed subtract the borrow from Y high.
00:DA16   8   8   STA $09
00:DA18   8   8   PLP
```

### 00:DA19

Return after nonnegative movement.

```asm
; Source    M   X   Instruction       Interpretation
00:DA19   8   8   RTL               ; Y complete.
```

### 00:DA1A

Negative speed moves downward.

```asm
; Source    M   X   Instruction       Interpretation
00:DA1A   8   8   LDA $09
00:DA1C   8   8   SBC #$FF          ; Include the negative sign extension in the final subtraction.
00:DA1E   8   8   STA $09
00:DA20   8   8   PLP
```

### 00:DA21

Return after negative movement.

```asm
; Source    M   X   Instruction       Interpretation
00:DA21   8   8   RTL               ; Y complete.
```

### 04:D901

Test the upper bound for nonnegative velocity, including zero.

```asm
; Source    M   X   Instruction       Interpretation
04:D901   8   8   PHP
04:D902   8   8   REP #$20
04:D904  16   8   LDA $1C
04:D906  16   8   BMI $04:D912      ; Negative speed selects the other bound.
04:D908  16   8   LDA $08
04:D90A  16   8   CMP $0C           ; Compare integer Y to +$0C as an unsigned word.
04:D90C  16   8   SEP #$20
04:D90E   8   8   BCC $04:D920      ; Strictly below the numeric top sets carry.
04:D910   8   8   BRA $04:D91C      ; Equality survives.
```

### 04:D912

Test the lower bound for negative velocity.

```asm
; Source    M   X   Instruction       Interpretation
04:D912  16   8   LDA $08
04:D914  16   8   CMP $1A           ; Compare integer Y to +$1A.
04:D916  16   8   SEP #$20
04:D918   8   8   BEQ $04:D91C      ; Equality survives.
04:D91A   8   8   BCS $04:D920      ; A value above the bottom coordinate sets carry.
04:D91C   8   8   PLP
```

### 04:D91D

In range.

```asm
; Source    M   X   Instruction       Interpretation
04:D91D   8   8   REP #$01          ; Return carry clear.
04:D91F   8   8   RTL
```

### 04:D920

Out of range.

```asm
; Source    M   X   Instruction       Interpretation
04:D920   8   8   PLP               ; Restore caller flags before replacing carry.
```

### 04:D921

Signal retirement.

```asm
; Source    M   X   Instruction       Interpretation
04:D921   8   8   SEP #$01          ; Return carry set.
04:D923   8   8   RTL
```

### 08:D79A

Check receiver and weapon eligibility, then enter the resolver on first overlap.

```asm
; Source    M   X   Instruction       Interpretation
08:D79A   8   8   REP #$50
08:D79C   8  16   LDA $27
08:D79E   8  16   AND #$7F          ; Remove previous hit flag.
08:D7A0   8  16   STA $27
08:D7A2   8  16   BEQ $08:D7D0      ; Zero low HP bypasses the scan.
08:D7A4   8  16   LDA $30
08:D7A6   8  16   BNE $08:D7D0      ; Nonzero inhibit bypasses it too.
08:D7A8   8  16   LDA $0E
08:D7AA   8  16   BEQ $08:D7D0      ; Zero previous visibility rejects contact.
08:D7AC   8  16   LDX #$10D8        ; Start with weapon slot $10D8.
08:D7AF   8  16   SEP #$20
08:D7B1   8  16   LDA $0000,X
08:D7B4   8  16   BEQ $08:D7C4
08:D7B6   8  16   LDA $0030,X
08:D7B9   8  16   BNE $08:D7C4      ; Skip an inhibited candidate.
08:D7BB   8  16   JSL $08D865       ; Use receiver and weapon rectangle words.
08:D7BF   8  16   BCC $08:D7C4
08:D7C1   8  16   JMP $DA9B         ; Resolve the first eligible overlap.
```

### 08:D7C4

Advance through the weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
08:D7C4   8  16   REP #$21
08:D7C6  16  16   TXA
08:D7C7  16  16   ADC #$0040        ; Next slot is $40 bytes away.
08:D7CA  16  16   TAX
08:D7CB  16  16   CMP #$1318        ; Stop before the start of the projectile pool.
08:D7CE  16  16   BCC $08:D7AF
08:D7D0  16  16   SEP #$30
08:D7D2   8   8   LDA #$00          ; Return zero on a miss.
08:D7D4   8   8   RTL
```

### 08:D865

Receiver with a null rectangle fails.

```asm
; Source    M   X   Instruction       Interpretation
08:D865   8  16   PHY
08:D866   8  16   LDY $20           ; Load this projectile rectangle from +$20.
08:D868   8  16   BNE $08:D86D
08:D86A   8  16   PLY
08:D86B   8  16   CLC
08:D86C   8  16   RTL
```

### 08:D86D

Candidate with a null rectangle fails.

```asm
; Source    M   X   Instruction       Interpretation
08:D86D   8  16   LDY $0020,X       ; Load the candidate rectangle from the slot addressed by X.
08:D870   8  16   BNE $08:D875
08:D872   8  16   PLY
08:D873   8  16   CLC
08:D874   8  16   RTL
```

### 08:DA9B

Weapon interaction selects a response row from receiver class.

```asm
; Source    M   X   Instruction       Interpretation
08:DA9B   8  16   REP #$20
08:DA9D  16  16   STX $1F30         ; Save the weapon slot.
08:DAA0  16  16   LDA $000A,X
08:DAA3  16  16   AND #$00FF        ; Use the candidate ID byte.
08:DAA6  16  16   STA $0000
08:DAA9  16  16   CMP #$0007
08:DAAC  16  16   BNE $08:DAB2
08:DAAE  16  16   TDC
08:DAAF  16  16   STA $0038,X
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF        ; Mask receiver class to a byte.
08:DAB7  16  16   ASL A
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Class three selects the displacement $0124 at $06:F3AA.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add candidate ID to that displacement.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004         ; Initialize the returned result to one.
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; Read response entry.
08:DAD7   8  16   BPL $08:DAE7
08:DAD9   8  16   STX $0000
08:DADC   8  16   AND #$7F
08:DADE   8  16   TAX
08:DADF   8  16   JSR ($DB79,X)     ; High-bit entries use special handlers.
08:DAE2   8  16   LDX $0000
08:DAE5   8  16   BRA $08:DB38
```

### 08:DAE7

Ordinary response can return zero without retiring this projectile.

```asm
; Source    M   X   Instruction       Interpretation
08:DAE7   8  16   BNE $08:DAEC
08:DAE9   8  16   STZ $0004         ; A zero response clears the result byte.
08:DAEC   8  16   LDA $1F2F
08:DAEF   8  16   CMP #$19
08:DAF1   8  16   BEQ $08:DAF7
08:DAF3   8  16   CMP #$1A
08:DAF5   8  16   BNE $08:DAFD
08:DAF7   8  16   LDA #$34
08:DAF9   8  16   JSL $00851E
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; Subtract ordinary response from the low seven bits.
08:DB05   8  16   BMI $08:DB28
08:DB07   8  16   BEQ $08:DB28      ; A depleted receiver takes the zero-HP path.
08:DB09   8  16   STA $27
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X
08:DB26   8  16   BRA $08:DB34      ; Rejoin the common hit tail.
```

### 08:DB28

Record depletion and set the hit flag.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear low HP.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004         ; Set result $FF.
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Mark receiver bit 7 before resolving the effect position.
08:DB38   8  16   LDA #$00
08:DB3A   8  16   STA $1F2D
08:DB3D   8  16   LDY $001A,X
08:DB40   8  16   BEQ $08:DB4B
08:DB42   8  16   BPL $08:DB54
```

### 08:DB54

Return the saved response byte after position processing.

```asm
; Source    M   X   Instruction       Interpretation
08:DB54   8  16   LDA $0004         ; Save the primary response first.
08:DB57   8  16   PHA
08:DB58   8  16   LDA $0005
08:DB5B   8  16   PHA
08:DB5C   8  16   PHX
08:DB5D   8  16   JSL $08E191       ; Compute the shared contact position.
08:DB61   8  16   PLX
08:DB62   8  16   REP #$20
08:DB64  16  16   LDA $0000
08:DB67  16  16   STA $0033,X
08:DB6A  16  16   LDA $0002
08:DB6D  16  16   STA $0035,X
08:DB70  16  16   SEP #$30
08:DB72   8   8   PLA
08:DB73   8   8   BEQ $08:DB77
08:DB75   8   8   SEP #$40          ; A secondary flag can set overflow.
08:DB77   8   8   PLA               ; Final PLA sets Z from the primary response tested by the projectile.
08:DB78   8   8   RTL
```

### 08:E0F0

Build the request from the current projectile coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:E0F0   8   8   PHP
08:E0F1   8   8   LDA #$23
08:E0F3   8   8   JSL $00851E       ; Send control request $23.
08:E0F7   8   8   REP #$20
08:E0F9  16   8   LDA $05
08:E0FB  16   8   STA $0000         ; Stage X.
08:E0FE  16   8   LDA $08
08:E100  16   8   STA $0002         ; Stage Y.
08:E103  16   8   LDA #$0508
08:E106  16   8   STA $0004         ; Pass low byte $08 and high byte $05 to the effect initializer.
08:E109  16   8   BRA $08:E0BF      ; Join the short-effect allocator.
```

### 08:E0BF

A full effect pool skips creation and still returns to projectile retirement.

```asm
; Source    M   X   Instruction       Interpretation
08:E0BF   8   8   REP #$10
08:E0C1   8  16   SEP #$20
08:E0C3   8  16   JSL $00DA97       ; Request a $20-byte type 1 record.
08:E0C7   8  16   BNE $08:E0EE      ; Skip all writes on failure.
08:E0C9   8  16   INC $0000,X
08:E0CC   8  16   LDA #$02
08:E0CE   8  16   STA $000A,X       ; Effect ID $02.
08:E0D1   8  16   LDA $0004
08:E0D4   8  16   STA $0016,X       ; Set effect +$16 from $08.
08:E0D7   8  16   LDA $0005
08:E0DA   8  16   STA $000B,X       ; Parameter $05.
08:E0DD   8  16   STZ $0018,X
08:E0E0   8  16   REP #$20
08:E0E2  16  16   LDA $0000
08:E0E5  16  16   STA $0005,X
08:E0E8  16  16   LDA $0002
08:E0EB  16  16   STA $0008,X       ; Copy the integer Y.
08:E0EE  16  16   PLP
```

### 08:E0EF

Finish the effect request.

```asm
; Source    M   X   Instruction       Interpretation
08:E0EF   8   8   RTL               ; Return to the projectile release instruction.
```

### 00:DB5C

Release without clearing positions or bounds.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Zero header, substate pair and status pair only.
00:DB60  16   8   STZ $02
00:DB62  16   8   STZ $0E
00:DB64  16   8   SEP #$20          ; Upper bound at +$0C can persist beyond release.
00:DB66   8   8   RTL
```

### 00:D859

Keep the active slot even when visibility changes.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140        ; Accept X relative to camera in [-32,288).
00:D868  16   8   BCS $00:D879
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100        ; Accept Y in [-16,240).
00:D877  16   8   BCC $00:D87E
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Outside clears status, leaving the header intact.
00:D87D   8   8   RTL
```

### 00:D87E

Inside the visibility window.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Inside sets $81.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Continue through the presentation directory.
```

### 00:DB1C

Projectile allocator used by both producers.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; Start at $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; Zero header word yields the current slot.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Eight slots before exclusive end $1518.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Failure returns A=1.
00:DB35   8  16   RTL
```

### 00:DAFF

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and return byte A and word X.
00:DB01   8  16   RTL
```

### 80:D018

Parent is in the independent type 1 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A           ; Load type 1 ID.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Near call indexed by twice ID.
```

### 80:F75E

Type 1 ID $1B parent bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F75E   8   8   JSL $29CFDD       ; Call the stage controller in bank $29.
80:F762   8   8   RTS
```

### 29:CFDD

Parent primary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:CFDD   8   8   LDX $01
29:CFDF   8   8   JMP ($CFE2,X)     ; Byte offset in the parent state table.
```

### 29:CFE6

Prevent another active controller of the same type.

```asm
; Source    M   X   Instruction       Interpretation
29:CFE6   8   8   JSL $08DEB4       ; Count other type 1 slots matching +$0A.
29:CFEA   8   8   CPY #$00
29:CFEC   8   8   BEQ $29:CFF2      ; Only zero permits startup.
29:CFEE   8   8   JML $00DB4B       ; Release duplicate with the placement-aware helper.
```

### 29:CFF2

Read a nine-byte weather record by placement parameter.

```asm
; Source    M   X   Instruction       Interpretation
29:CFF2   8   8   REP #$20
29:CFF4  16   8   LDA #$000A
29:CFF7  16   8   STA $1A           ; Seed the first interval with ten.
29:CFF9  16   8   STZ $1C
29:CFFB  16   8   STZ $14
29:CFFD  16   8   SEP #$20
29:CFFF   8   8   LDA #$01
29:D001   8   8   STA $11           ; Initialize spawn delay to one.
29:D003   8   8   LDA $0B
29:D005   8   8   STA $1F54         ; Store selected profile globally.
29:D008   8   8   ASL A
29:D009   8   8   ASL A
29:D00A   8   8   ASL A
29:D00B   8   8   CLC
29:D00C   8   8   ADC $0B           ; Multiply parameter by nine.
29:D00E   8   8   TAX
29:D00F   8   8   LDA $E9D9,X       ; Read mode byte from $06:E9D9 + 9*p.
29:D012   8   8   STA $02           ; Store the parent secondary offset.
29:D014   8   8   STZ $03           ; First phase is offset zero.
29:D016   8   8   LDA #$02
29:D018   8   8   STA $01
29:D01A   8   8   RTL
```

### 29:D01B

An out-of-range parent clears the force before release.

```asm
; Source    M   X   Instruction       Interpretation
29:D01B   8   8   JSR $D25A         ; Check player against expanded X and exact Y ranges.
29:D01E   8   8   BCC $29:D02D
29:D020   8   8   STZ $1F53         ; Clear global force, leaving existing projectiles with their last targets.
29:D023   8   8   JSR $D2F1         ; Clean up the two parent links.
29:D026   8   8   JSR $D2DA
29:D029   8   8   JML $00DB4B       ; Release the parent.
```

### 29:D02D

Weather pattern by profile.

```asm
; Source    M   X   Instruction       Interpretation
29:D02D   8   8   LDX $02
29:D02F   8   8   JMP ($D032,X)     ; Profile zero uses offset 0, profiles one to three use offset 4.
```

### 29:D038

Fixed upward cycle.

```asm
; Source    M   X   Instruction       Interpretation
29:D038   8   8   LDX $03
29:D03A   8   8   JSR ($D03E,X)     ; Dispatch by parent +$03.
29:D03D   8   8   RTL
```

### 29:D042

Advance to the upward producer after one linked request.

```asm
; Source    M   X   Instruction       Interpretation
29:D042   8   8   LDA #$1C
29:D044   8   8   JSR $D200         ; Attempt the parent side allocation.
29:D047   8   8   LDA #$02
29:D049   8   8   STA $03           ; Offset two on next invocation.
29:D04B   8   8   RTS
```

### 29:D04C

Fixed downward cycle.

```asm
; Source    M   X   Instruction       Interpretation
29:D04C   8   8   LDX $03
29:D04E   8   8   JSR ($D052,X)     ; This pattern exists even though no matched placement selects mode 2.
29:D051   8   8   RTL
```

### 29:D056

Advance to the downward producer.

```asm
; Source    M   X   Instruction       Interpretation
29:D056   8   8   LDA #$1D
29:D058   8   8   JSR $D200         ; Attempt the parent side allocation.
29:D05B   8   8   LDA #$02
29:D05D   8   8   STA $03           ; Offset two on next invocation.
29:D05F   8   8   RTS
```

### 29:D060

Alternating cycle decrements its word timer before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:D060   8   8   SEP #$10
29:D062   8   8   REP #$20
29:D064  16   8   DEC $1A           ; Decrement the phase timer.
29:D066  16   8   SEP #$20
29:D068   8   8   BEQ $29:D070      ; At zero change phase instead of producing this update.
29:D06A   8   8   LDX $03
29:D06C   8   8   JSR ($D0A3,X)     ; Nonzero selects the current phase.
29:D06F   8   8   RTL
```

### 29:D070

On expiry advance by two and wrap at eight.

```asm
; Source    M   X   Instruction       Interpretation
29:D070   8   8   JSR $D2F1         ; Release tracked side allocations.
29:D073   8   8   JSR $D2DA
29:D076   8   8   SEP #$30
29:D078   8   8   LDA $03
29:D07A   8   8   INC A
29:D07B   8   8   INC A
29:D07C   8   8   CMP #$08
29:D07E   8   8   BCC $29:D082
29:D080   8   8   LDA #$00
29:D082   8   8   STA $03           ; Store new phase.
29:D084   8   8   CMP #$02
29:D086   8   8   BEQ $29:D08E      ; Entering upward and downward phases takes separate request paths.
29:D088   8   8   CMP #$06
29:D08A   8   8   BEQ $29:D092
29:D08C   8   8   BRA $29:D097
```

### 29:D08E

Entering upward phase.

```asm
; Source    M   X   Instruction       Interpretation
29:D08E   8   8   LDA #$1C          ; Parameter $1C.
29:D090   8   8   BRA $29:D094
```

### 29:D092

Entering downward or completing a phase change.

```asm
; Source    M   X   Instruction       Interpretation
29:D092   8   8   LDA #$1D          ; Parameter $1D.
29:D094   8   8   JSR $D200         ; Request the side allocations.
29:D097   8   8   LDX $03
29:D099   8   8   REP #$20
29:D09B  16   8   LDA $E9FD,X       ; Timers by phase are 600,300,600,300. The next expiry consumes the last visit.
29:D09E  16   8   STA $1A           ; Store the word interval.
29:D0A0  16   8   SEP #$20
29:D0A2   8   8   RTL
```

### 29:D0AB

Set upward force before the spawn delay expires.

```asm
; Source    M   X   Instruction       Interpretation
29:D0AB   8   8   LDA #$01
29:D0AD   8   8   STA $1F53         ; Write one to $1F53.
29:D0B0   8   8   LDA #$20
29:D0B2   8   8   STA $0000
29:D0B5   8   8   JSR $D298         ; Apply the player-range check for the secondary setting.
29:D0B8   8   8   DEC $11           ; Decrement the shared byte delay.
29:D0BA   8   8   BEQ $29:D0BD
29:D0BC   8   8   RTS               ; A nonzero result ends the phase visit.
```

### 29:D0BD

Check the number of sibling effects before rerolling delay.

```asm
; Source    M   X   Instruction       Interpretation
29:D0BD   8   8   SEP #$30
29:D0BF   8   8   JSR $D2C9         ; Carry set at 32 or more type 1 ID $1A objects.
29:D0C2   8   8   BCC $29:D0C5
29:D0C4   8   8   RTS               ; Delay stays zero on rejection, so the next decrement wraps.
```

### 29:D0C5

Only low random bits 00 request the projectile.

```asm
; Source    M   X   Instruction       Interpretation
29:D0C5   8   8   JSL $08CB42       ; Advance random state for the delay.
29:D0C9   8   8   AND #$1F
29:D0CB   8   8   INC A
29:D0CC   8   8   STA $11           ; Reload 1 through 32 before allocation.
29:D0CE   8   8   JSL $08CB42       ; New random value selects pool.
29:D0D2   8   8   AND #$03
29:D0D4   8   8   BEQ $29:D0EE      ; Zero branches to ID $0A.
29:D0D6   8   8   DEC A
29:D0D7   8   8   CMP #$02
29:D0D9   8   8   BCC $29:D0DD
29:D0DB   8   8   LDA #$01
29:D0DD   8   8   STA $12
29:D0DF   8   8   REP #$10
29:D0E1   8  16   JSL $00DA97       ; Other values request the short sibling.
29:D0E5   8  16   BNE $29:D151
29:D0E7   8  16   LDA #$1A
29:D0E9   8  16   STA $000A,X       ; Type 1 selector $1A.
29:D0EC   8  16   BRA $29:D0FB      ; Both paths share placement code.
```

### 29:D0EE

Upward allocation request.

```asm
; Source    M   X   Instruction       Interpretation
29:D0EE   8   8   JSL $00DB1C       ; Request the $1318 pool. X returns at word width.
```

### 29:D0F2

Sample X inside the selected profile on success.

```asm
; Source    M   X   Instruction       Interpretation
29:D0F2   8  16   BNE $29:D151      ; No free slot, return with the new delay already loaded.
29:D0F4   8  16   LDA #$0A
29:D0F6   8  16   STA $000A,X       ; Store projectile ID $0A.
29:D0F9   8  16   STZ $12           ; Reset subtype to zero.
29:D0FB   8  16   INC $0000,X       ; Activate.
29:D0FE   8  16   STZ $0001,X
29:D101   8  16   STZ $0002,X
29:D104   8  16   STZ $0003,X       ; Clear all three state offsets.
29:D107   8  16   LDA $12
29:D109   8  16   ORA #$80
29:D10B   8  16   STA $000B,X       ; Projectile parameter is $80.
29:D10E   8  16   REP #$20
29:D110  16  16   LDA $0B
29:D112  16  16   ASL A
29:D113  16  16   ASL A
29:D114  16  16   ASL A
29:D115  16  16   CLC
29:D116  16  16   ADC $0B
29:D118  16  16   AND #$00FF
29:D11B  16  16   TAY               ; Y takes the profile offset, nine times parameter.
29:D11C  16  16   JSL $08CB42       ; Advance random state on every retry.
29:D120  16  16   LDA $09D6
29:D123  16  16   AND #$00FF
29:D126  16  16   ASL A
29:D127  16  16   SEC
29:D128  16  16   SBC #$0100        ; Even delta from -256 through 254.
29:D12B  16  16   STA $0000
29:D12E  16  16   LDA $09DD
29:D131  16  16   CLC
29:D132  16  16   ADC $0000         ; Add player X.
29:D135  16  16   CMP $E9DA,Y
29:D138  16  16   BCC $29:D11C      ; Retry below left.
29:D13A  16  16   CMP $E9DC,Y
29:D13D  16  16   BCS $29:D11C      ; Retry at or beyond right.
29:D13F  16  16   STA $0005,X       ; Accepted X.
29:D142  16  16   LDA $E9E0,Y
29:D145  16  16   STA $0008,X       ; Start at bottom.
29:D148  16  16   STA $001A,X       ; Also store bottom in +$1A.
29:D14B  16  16   LDA $E9DE,Y
29:D14E  16  16   STA $000C,X       ; Correctly index the top store by child slot X.
```

### 29:D151

Return from upward allocation.

```asm
; Source    M   X   Instruction       Interpretation
29:D151  16  16   RTS               ; Success uses word A and X. Failure reaches the same RTS with byte A.
```

### 29:D152

Set downward force before delay testing.

```asm
; Source    M   X   Instruction       Interpretation
29:D152   8   8   LDA #$02
29:D154   8   8   STA $1F53         ; Set weather to two.
29:D157   8   8   LDA #$80
29:D159   8   8   STA $0000
29:D15C   8   8   JSR $D298         ; Apply the secondary setting.
29:D15F   8   8   DEC $11           ; Same byte countdown.
29:D161   8   8   BEQ $29:D164
29:D163   8   8   RTS
```

### 29:D164

Downward sibling cap.

```asm
; Source    M   X   Instruction       Interpretation
29:D164   8   8   JSR $D2C9         ; Same 32-object check before reloading delay.
29:D167   8   8   BCC $29:D16A
29:D169   8   8   RTS               ; Rejection returns with zero delay.
```

### 29:D16A

Choose projectile or sibling after reloading delay.

```asm
; Source    M   X   Instruction       Interpretation
29:D16A   8   8   JSL $08CB42       ; Advance random state.
29:D16E   8   8   AND #$1F
29:D170   8   8   INC A
29:D171   8   8   STA $11           ; Delay 1 through 32.
29:D173   8   8   JSL $08CB42       ; Advance again to choose pool.
29:D177   8   8   AND #$03
29:D179   8   8   BEQ $29:D193      ; Low bits 00 choose the projectile.
29:D17B   8   8   DEC A
29:D17C   8   8   CMP #$02
29:D17E   8   8   BCC $29:D182
29:D180   8   8   LDA #$01
29:D182   8   8   STA $12
29:D184   8   8   REP #$10
29:D186   8  16   JSL $00DA97       ; Otherwise allocate the sibling.
29:D18A   8  16   BNE $29:D1F4
29:D18C   8  16   LDA #$1A
29:D18E   8  16   STA $000A,X       ; Type 1 selector $1A.
29:D191   8  16   BRA $29:D1A0      ; Share coordinate setup.
```

### 29:D193

Downward allocation request.

```asm
; Source    M   X   Instruction       Interpretation
29:D193   8   8   JSL $00DB1C       ; Request a projectile. X returns at word width.
```

### 29:D197

Downward projectile path uses different indexing for one bound.

```asm
; Source    M   X   Instruction       Interpretation
29:D197   8  16   BNE $29:D1F4      ; On exhaustion skip initialization.
29:D199   8  16   LDA #$0A
29:D19B   8  16   STA $000A,X       ; ID $0A.
29:D19E   8  16   STZ $12           ; Clear subtype.
29:D1A0   8  16   INC $0000,X       ; Activate slot.
29:D1A3   8  16   STZ $0001,X
29:D1A6   8  16   STZ $0002,X
29:D1A9   8  16   STZ $0003,X       ; Clear dispatch offsets.
29:D1AC   8  16   LDA $12
29:D1AE   8  16   STA $000B,X       ; Projectile parameter is zero.
29:D1B1   8  16   REP #$20
29:D1B3  16  16   LDA $0B
29:D1B5  16  16   ASL A
29:D1B6  16  16   ASL A
29:D1B7  16  16   ASL A
29:D1B8  16  16   CLC
29:D1B9  16  16   ADC $0B
29:D1BB  16  16   AND #$00FF
29:D1BE  16  16   TAY               ; Y holds 9*p while X holds the allocated slot.
29:D1BF  16  16   JSL $08CB42       ; Reroll until X is in range.
29:D1C3  16  16   LDA $09D6
29:D1C6  16  16   AND #$00FF
29:D1C9  16  16   ASL A
29:D1CA  16  16   SEC
29:D1CB  16  16   SBC #$0100        ; Even delta in [-256,254].
29:D1CE  16  16   STA $0000
29:D1D1  16  16   LDA $09DD
29:D1D4  16  16   CLC
29:D1D5  16  16   ADC $0000         ; Add player X.
29:D1D8  16  16   CMP $E9DA,Y
29:D1DB  16  16   BCC $29:D1BF
29:D1DD  16  16   CMP $E9DC,Y
29:D1E0  16  16   BCS $29:D1BF      ; Right boundary is excluded.
29:D1E2  16  16   STA $0005,X       ; Write accepted X.
29:D1E5  16  16   LDA $E9DE,Y
29:D1E8  16  16   STA $0008,X       ; Start at top.
29:D1EB  16  16   STA $000C,Y       ; Opcode $99 indexes by Y. For the alternating profiles this writes $0015, $001E or $0027, leaving child +$0C unchanged.
29:D1EE  16  16   LDA $E9E0,Y
29:D1F1  16  16   STA $001A,X       ; Bottom bound uses the child index X.
```

### 29:D1F4

Return from downward allocation.

```asm
; Source    M   X   Instruction       Interpretation
29:D1F4  16  16   RTS               ; Success uses word A and X. Failure reaches the same RTS with byte A.
```

### 29:D1F5

Neutral intervals leave existing projectiles moving.

```asm
; Source    M   X   Instruction       Interpretation
29:D1F5   8   8   STZ $1F53         ; Clear applied weather.
29:D1F8   8   8   LDA #$40
29:D1FA   8   8   STA $0000
29:D1FD   8   8   JMP $D298         ; Continue with the secondary setting.
```

### 29:D25A

Parent range check with DBR $06 profile data.

```asm
; Source    M   X   Instruction       Interpretation
29:D25A   8   8   PHP
29:D25B   8   8   SEP #$20
29:D25D   8   8   REP #$10
29:D25F   8  16   LDA #$00
29:D261   8  16   XBA
29:D262   8  16   LDA $0B
29:D264   8  16   AND #$FF
29:D266   8  16   ASL A
29:D267   8  16   ASL A
29:D268   8  16   ASL A
29:D269   8  16   CLC
29:D26A   8  16   ADC $0B
29:D26C   8  16   TAY               ; Y is nine times profile.
29:D26D   8  16   REP #$20
29:D26F  16  16   LDA $09DD
29:D272  16  16   CLC
29:D273  16  16   ADC #$00C0        ; Player X plus 192 must reach the left edge.
29:D276  16  16   CMP $E9DA,Y
29:D279  16  16   BCC $29:D295
29:D27B  16  16   SBC #$0180        ; The successful compare supplied carry, giving player X minus 192.
29:D27E  16  16   CMP $E9DC,Y
29:D281  16  16   BCS $29:D295      ; Retire at or beyond right with that adjusted value.
29:D283  16  16   LDA $09E0
29:D286  16  16   CMP $E9DE,Y       ; Top is inclusive.
29:D289  16  16   BCC $29:D295
29:D28B  16  16   CMP $E9E0,Y
29:D28E  16  16   BCS $29:D295      ; Bottom is exclusive.
29:D290  16  16   SEP #$20
29:D292   8  16   PLP
```

### 29:D293

In range return.

```asm
; Source    M   X   Instruction       Interpretation
29:D293   8   8   CLC               ; Clear carry.
29:D294   8   8   RTS
```

### 29:D295

Restore flags on failure.

```asm
; Source    M   X   Instruction       Interpretation
29:D295   8   8   PLP               ; Restore widths.
```

### 29:D296

Outside profile.

```asm
; Source    M   X   Instruction       Interpretation
29:D296   8   8   SEC               ; Set carry.
29:D297   8   8   RTS
```

### 29:D2C9

Temporarily substitute the sibling ID to count short effects.

```asm
; Source    M   X   Instruction       Interpretation
29:D2C9   8   8   SEP #$30
29:D2CB   8   8   LDA #$1A
29:D2CD   8   8   STA $0A           ; Search for type 1 ID $1A.
29:D2CF   8   8   JSL $08DEB4       ; Count matching slots as a byte displacement.
29:D2D3   8   8   LDA #$1B
29:D2D5   8   8   STA $0A           ; Restore parent ID $1B.
29:D2D7   8   8   CPY #$40          ; Y at least $40 means at least 32 siblings.
29:D2D9   8   8   RTS
```

### 08:DEB4

Count other occupied type 1 entries by ID.

```asm
; Source    M   X   Instruction       Interpretation
08:DEB4   8   8   REP #$30
08:DEB6  16  16   LDY #$0000
08:DEB9  16  16   LDX #$1818        ; Search from $1818.
08:DEBC  16  16   LDA $0000,X
08:DEBF  16  16   BEQ $08:DEDB
08:DEC1  16  16   SEP #$20
08:DEC3   8  16   LDA $000A,X
08:DEC6   8  16   CMP $0A           ; Compare with the caller ID.
08:DEC8   8  16   REP #$20
08:DECA  16  16   BNE $08:DEDB
08:DECC  16  16   TXA
08:DECD  16  16   STA $0000,Y       ; Record a matching slot in scratch.
08:DED0  16  16   TDC
08:DED1  16  16   STA $002C
08:DED4  16  16   CPX $002C
08:DED7  16  16   BEQ $08:DEDB      ; Exclude the caller itself from the count.
08:DED9  16  16   INY               ; Increment Y twice per retained slot.
08:DEDA  16  16   INY
08:DEDB  16  16   TXA
08:DEDC  16  16   CLC
08:DEDD  16  16   ADC #$0020
08:DEE0  16  16   TAX
08:DEE1  16  16   CMP #$1D18        ; Exclusive end $1D18.
08:DEE4  16  16   BCC $08:DEBC
08:DEE6  16  16   SEP #$30
08:DEE8   8   8   RTL
```

## Sources

- `docs/bosses/review/X2-OverdriveBlade.md`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/enemies/native/review/X2-Rightod.md`

## Open questions

- The WRAM alias and ROM data tables assume normal DBR $06 as seen at $00:803B. No runtime capture was made. In particular, values inherited in the fraction bytes and in downward-spawn +$0C have not been established.
- The two producers and associated placements give a concrete path to this selector. Other producers are not excluded. The phase changes in specific play sessions, and how often any shot survives a reversal to read its old upper bound, remain unmeasured.
- The weapon resolver can choose special handlers. Only the shared checks and return convention are documented here. A nonzero return is the observed condition for this selector, independent of the low HP bits.
