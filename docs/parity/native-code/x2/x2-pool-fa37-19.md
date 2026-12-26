# X2 — Stage $02 weather mode eight, linked movement helper and horizontal player displacement

X2 USA. The projectile directory $FA37 has no stage-event family. Its ID $19 is a helper created by the separate type 1 ID $19 weather controller at $07:F745. Stage $02 events 3 and 61 are the owner placements, both parameter zero. Each owner checks uniqueness and tries to reserve a helper once. On each eligible visit to $08:FD4C, a linked owner in mode $08 displaces a living moving player left by exactly 128 subpixels, except during a wall kick, wall slide or the two stored ground-shot actions. This changes the 24-bit X position directly without changing speed. The helper survives other owner modes and retires when the owner occupancy clears or ID changes. The high-bank $80 mirror matches the $00 pool code. DB=$06 follows the startup assignment at $00:8038..803B.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| ROM bank $06 | $C8CB | 35 | Weapon columns $08 and $11 request mode eight. Columns $07 and $10 request ten, $0C and $15 request zero, $0E and $17 request two. The other checked entries are negative. | `04:9935`, `04:9938` |
| Projectile pool helper at D | +$00 | 1 | Occupancy one on successful reservation. The restricted scan bypasses this positive slot. | `07:F74B`, `80:D162`, `80:D184`, `00:DB69` |
| Projectile pool helper at D | +$0A | 1 | Identity $19 in the projectile directory, distinct from the owner with the same byte. | `07:F750`, `80:D1BA` |
| Projectile pool helper at D | +$0E | 1 | The ordinary dispatcher clears bit seven. The helper makes no display request of its own. | `80:D1B8`, `80:D18F`, `00:DB6D` |
| Projectile pool helper at D | +$28 | 1 | Set to zero on every helper visit before owner validation. | `08:FD4C` |
| Projectile pool helper at D | +$37 | 2 | Owner direct page address within $1818..$1CF8, read with word X. | `07:F756`, `08:FD50` |
| Type 1 weather owner | +$00 | 1 | Low occupancy byte tested by the helper. The duplicate scan instead checks a full word. | `08:FD52`, `07:F6EE` |
| Type 1 weather owner | +$01 | 1 | Initialization at zero, update at two. | `07:F6C9`, `07:F716` |
| Type 1 weather owner | +$02 | 1 | Current mode, an even offset in the six-entry dispatch. Only $08 enables the player displacement. | `08:FD5E`, `08:FD61`, `07:F718`, `07:F802`, `07:F806`, `07:FC00` |
| Type 1 weather owner | +$03 | 1 | Subphase offset. Exit six can coexist with mode eight. Player state $58 selects a direct return subphase for mode eight. | `07:F71A`, `07:F766`, `07:F76D`, `07:F7C3`, `07:F7F3`, `07:FA72`, `07:FB4E`, `07:FC02` |
| Type 1 weather owner | +$0A | 1 | Local owner ID checked independently of the helper ID. | `08:FD57`, `08:FD5A`, `07:F6FC`, `07:F702` |
| Type 1 weather owner | +$0B | 1 | Saved subphase, initially the placement parameter zero. | `07:F76B`, `07:F7F5`, `07:FA8A`, `07:FB50`, `07:FC04` |
| Type 1 weather owner | +$0C | 2 | Auxiliary type 3 actor address used only when its separate reservation succeeded. | `07:FAE5`, `07:FBCD` |
| Type 1 weather owner | +$0E | 1 | Mode eight transition tick counter. One initially, then two between steps. | `07:FAB5`, `07:FB0E`, `07:FB16`, `07:FB90`, `07:FB96` |
| Type 1 weather owner | +$10 | 1 | Previously returned X register used to decide whether the selection region changed. | `07:F785`, `07:F789`, `07:F7A2` |
| Type 1 weather owner | +$1E | 1 | Auxiliary reservation flag. | `07:FACE`, `07:FB05`, `07:FBC7` |
| Type 1 weather owner | +$1F | 1 | Hold counter seeded to twenty on successful auxiliary reservation and tested before consuming a new queue entry. | `07:FACE`, `07:FAE9`, `07:FB5F`, `07:F7CD` |
| Player direct page $09D8 | +$02 | 1 | Action byte at $09DA. Exactly $10, $12, $4A and $4C exclude the shift. The owner separately tests $58. | `08:FD6C`, `08:FD6F`, `08:FD73`, `08:FD77`, `08:FD7B`, `07:F75D` |
| Player direct page $09D8 | +$04 | 3 | Horizontal fixed-point position at $09DC..$09DE. Fraction first. The owner reads its upper two bytes as integer X. | `08:FD8A`, `08:FD90`, `08:FD95`, `08:FD9A` |
| Player direct page $09D8 | +$08 | 2 | Integer Y at $09E0, compared with $0400 during candidate selection. | `07:FF05`, `07:FF08` |
| Player direct page $09D8 | +$1A | 2 | X velocity word at $09F2. Either velocity word may satisfy the test. | `08:FD81` |
| Player direct page $09D8 | +$1C | 2 | Y velocity word at $09F4. No write to velocity occurs. | `08:FD84` |
| Player direct page $09D8 | +$27 | 1 | HP at $09FF, tested after masking bit seven. | `08:FD65`, `08:FD68` |
| WRAM bank $7F | $CD90 | 16 | Weather queue with a four-bit head and tail. The current mode can lag a new candidate. | `07:F733`, `07:F7A9`, `07:F7E1`, `07:F7FE`, `07:FD39`, `07:FD8D` |
| WRAM bank $7F | $CDA0 | 1 | Head. | `07:F727`, `07:F7D1`, `07:F7E9`, `07:FD2E` |
| WRAM bank $7F | $CDA1 | 1 | Tail. | `07:F72B`, `07:F7B9`, `07:FD27`, `07:FD92` |
| WRAM bank $7F | $CDA2 | 1 | Transition gate for advancing the queue. | `07:F723`, `07:F7C7`, `07:FA8C`, `07:FB57`, `07:FB89`, `07:FC08` |
| WRAM bank $7F | $CDA3 | 1 | Mode mirrored before dispatch. The linked helper reads owner +$02 directly. | `07:F72F`, `07:F808` |
| WRAM bank $7F | $CDA4 | 12 | Twelve transition bytes. Presentation data is outside this review. | `07:FAB7`, `07:FB22`, `07:FB36`, `07:FBA2`, `07:FBAD` |
| WRAM bank $7F | $CDB0 | 2 | Selection clock. Initially one, normally reloaded to 600 on the request path. | `07:F73F`, `07:F771`, `07:F77C`, `07:F79A`, `07:FD9B` |
| Low WRAM | $0000 | 1 | Candidate or transient selector scratch. The sentinel branch leaves it unassigned. | `07:FF26`, `07:FF37`, `07:FF41`, `07:FD3E`, `07:FD8A` |
| Low WRAM | $1F26 | 1 | Projectile scan gate. | `80:CECA`, `80:D169`, `80:D197` |
| Low WRAM | $1F29 | 1 | Type 1 scan gate. | `80:CF2F` |
| Low WRAM | $1F53 | 1 | Applied weather byte. Owner mode eight writes three. | `07:F71E`, `07:FA83` |
| ROM bank $06 | $E91B | 29 | Nine threshold words each followed by a choice base byte, then one negative terminator word. | `07:FF0F`, `07:FF12`, `07:FF1C` |
| ROM bank $06 | $E938 | 28 | Candidate bytes indexed by the retained base plus a two-bit random offset. | `07:FF34` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Call the snapshot and dispatch path. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Negative occupancy enters the dispatcher after the snapshot instructions. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | Call the display-window service. |
| `80:FA69` | `15 FB` | `80` | `80:FB15` | `80:D1BE` | Projectile pool word at $FA37 + 2*$19. |
| `80:FB16` | `4C FD 08` | encoded | `08:FD4C` | `80:FB15` | Enter bank $08 with M8/X8 and the slot direct page. |
| `08:FDA3` | `67 DB 00` | encoded | `00:DB67` | `08:FDA2` | Tail-transfer to the projectile-pool clear routine and return through the bridge. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Nonzero selects restricted processing. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Scan the $1318 slots. |
| `80:CF35` | `2D D0` | `80` | `80:D02D` | `80:CF34` | Restricted processing of $1818 slots. |
| `80:CF3A` | `08 D0` | `80` | `80:D008` | `80:CF39` | A newly allocated helper cannot run in the already completed projectile pass. |
| `80:F685` | `54 F7` | `80` | `80:F754` | `80:D01C` | Type 1 $19 owner, indexed from $F653. |
| `80:F685` | `54 F7` | `80` | `80:F754` | `80:D043` | Restricted lookup of the same type 1 owner. |
| `80:F755` | `C9 F6 07` | encoded | `07:F6C9` | `80:F754` | Call the stage owner with its own direct page and M8/X8. |
| `07:F6DB` | `E2 F6` | `07` | `07:F6E2` | `07:F6DA` | Slot retirement does not directly free the linked helper. |
| `07:F6DE` | `E9 F6` | `07` | `07:F6E9` | `07:F6CB` | Phase zero checks uniqueness and tries allocation. |
| `07:F6E0` | `5D F7` | `07` | `07:F75D` | `07:F6CB` | Phase two runs the weather controller. |
| `07:F6E5` | `5C DB 00` | encoded | `00:DB5C` | `07:F6E4` | Clear the current type 1 slot via $00:DB5C. |
| `07:F746` | `1C DB 00` | encoded | `00:DB1C` | `07:F745` | Try one $1318 slot. Both exits return M8/X16. |
| `07:F783` | `03 FF` | `07` | `07:FF03` | `07:F782` | Select a candidate every ordinary visit before testing the region or clock. |
| `07:F7BE` | `27 FD 07` | encoded | `07:FD27` | `07:F7BD` | Request a new candidate. The writer always resets its clock. |
| `07:F810` | `1C F8` | `07` | `07:F81C` | `07:F80D` | Mode zero. |
| `07:F812` | `6F F8` | `07` | `07:F86F` | `07:F80D` | Mode two. |
| `07:F814` | `80 F9` | `07` | `07:F980` | `07:F80D` | Mode four, inserted before entering eight from below four. |
| `07:F816` | `F8 F9` | `07` | `07:F9F8` | `07:F80D` | Mode six, inserted on the reverse path. |
| `07:F818` | `72 FA` | `07` | `07:FA72` | `07:F80D` | Mode eight enables the displacement helper. |
| `07:F81A` | `0D FC` | `07` | `07:FC0D` | `07:F80D` | Mode ten, separate from the tested value. |
| `07:FF2A` | `42 CB 08` | encoded | `08:CB42` | `07:FF29` | One shared RNG advance even if all four choices agree. |
| `07:FA77` | `81 FA` | `07` | `07:FA81` | `07:FA74` | Enter mode eight. |
| `07:FA79` | `09 FB` | `07` | `07:FB09` | `07:FA74` | Progress the entry transition. |
| `07:FA7B` | `55 FB` | `07` | `07:FB55` | `07:FA74` | Stable mode. |
| `07:FA7D` | `87 FB` | `07` | `07:FB87` | `07:FA74` | Exit transition. |
| `07:FA7F` | `86 FB` | `07` | `07:FB86` | `07:FA74` | Return directly. |
| `07:FAB8` | `45 FF` | `07` | `07:FF45` | `07:FAB7` | Clear the twelve transition bytes. |
| `07:FAD3` | `E5 DA 00` | encoded | `00:DAE5` | `07:FAD2` | Try one separate type 3 slot via $00:DAE5. This is independent of the earlier $1318 allocation. |
| `07:FB1B` | `A2 FD` | `07` | `07:FDA2` | `07:FB1A` | Call the local transition service with byte widths. |
| `07:FB9B` | `A2 FD` | `07` | `07:FDA2` | `07:FB9A` | Run the same local transition service. |
| `80:FBCE` | `FE FC` | `80` | `80:FCFE` | `80:D225` | Type 3 ID $20, at $FB8E plus $40. |
| `80:FCFF` | `C5 98 04` | encoded | `04:98C5` | `80:FCFE` | Enter the type 3 weapon-responsive actor. |
| `04:98CD` | `0D 99` | `04` | `04:990D` | `04:98C7` | Type 3 ID $20 active phase. |
| `04:991A` | `DF 99` | `04` | `04:99DF` | `04:9919` | Run the optional setup. |
| `04:9921` | `7F CC 08` | encoded | `08:CC7F` | `04:9920` | Apply the shared contact service. |
| `04:9925` | `51 D6 08` | encoded | `08:D651` | `04:9924` | Check player interaction. |
| `04:9929` | `9A D7 08` | encoded | `08:D79A` | `04:9928` | Weapon status returns M8/X8. |
| `04:993E` | `27 FD 07` | encoded | `07:FD27` | `04:993D` | Reuse the same queue writer independently of the random draw. |
| `04:9942` | `E3 99` | `04` | `04:99E3` | `04:9941` | Additional local response follows the request. |
| `08:9644` | `8C 9A` | `08` | `08:9A8C` | `08:9631` | Excluded $10 wall kick. |
| `08:9646` | `A6 9B` | `08` | `08:9BA6` | `08:9631` | Excluded $12 wall slide. |
| `08:967E` | `BA A7` | `08` | `08:A7BA` | `08:9631` | Excluded $4A first ground shot. |
| `08:9680` | `34 A8` | `08` | `08:A834` | `08:9631` | Excluded $4C second ground shot. |
| `08:9682` | `AC AD` | `08` | `08:ADAC` | `08:9631` | Air shot $4E has no exclusion here. |
| `08:9684` | `FC AE` | `08` | `08:AEFC` | `08:9631` | Air shot $50 also has no exclusion here. |
| `08:968C` | `21 9E` | `08` | `08:9E21` | `08:9631` | State $58 changes the weather owner subphase. The horizontal displacement helper does not explicitly exclude it. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D15A

Normal $1318 pool scan through the high bank mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318        ; Eight $40-byte slots begin at $1318.
80:D15F  16   8   TCD
80:D160  16   8   SEP #$30          ; Force M8/X8 on every iteration, even if the preceding controller returned X16.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip unoccupied slots.
80:D166   8   8   JSR $D1AA         ; Call the snapshot and dispatch path.
```

### 80:D169

Advance the normal scan after the mode mismatch at $08:FD63.

```asm
; Source    M   X   Instruction       Interpretation
80:D169   8  16   LDA $1F26         ; The first read after return needs byte A only.
80:D16C   8  16   BNE $80:D197      ; A changed scan gate can switch to the alternate loop.
80:D16E   8  16   REP #$21          ; Widen A and clear carry for address arithmetic. No index operand occurs before the width reset.
80:D170  16  16   TDC
80:D171  16  16   ADC #$0040
80:D174  16  16   CMP #$1518        ; Stop at the exclusive upper bound $1518.
80:D177  16  16   BCC $80:D15F
80:D179  16  16   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted $1318 pool pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30          ; Force both widths to eight.
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip empty slots.
80:D188   8   8   BPL $80:D18F      ; Positive occupancy goes to the display gate.
80:D18A   8   8   JSR $D1B4         ; Negative occupancy enters the dispatcher after the snapshot instructions.
```

### 80:D18D

Rejoin the restricted loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D18D   8   8   BRA $80:D197      ; The following branch does not depend on the returned index width.
```

### 80:D18F

Restricted display and slot advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Skip presentation if bit 7 is clear.
80:D193   8   8   JSL $00D859       ; Call the display-window service.
80:D197   8   8   LDA $1F26         ; Read the scan gate again.
80:D19A   8   8   BEQ $80:D169      ; Zero rejoins the normal loop.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518        ; The restricted pass has the same exclusive bound.
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Common direct-page selector for projectile-pool objects.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05           ; Save integer X and Y on the ordinary entry.
80:D1AE  16   8   STA $22
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24
80:D1B4  16   8   SEP #$20          ; The alternate entry joins here. Both paths leave byte A and byte indexes for dispatch.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear the contact marker high bit.
80:D1BA   8   8   LDA $0A           ; Double the local ID. $19 gives byte offset $32.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Read a short target from program bank $80.
```

### 80:FB15

ID $19 long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB15   8   8   JSL $08FD4C       ; Enter bank $08 with M8/X8 and the slot direct page.
80:FB19   8   8   RTS               ; RTS does not use index width. One live path returns X16.
```

### 08:FD4C

Validate the owner and conditionally subtract half a pixel from player X.

```asm
; Source    M   X   Instruction       Interpretation
08:FD4C   8   8   STZ $28           ; Clear the slot response selector on every visit, even if the owner has disappeared.
08:FD4E   8   8   REP #$10          ; Leave A byte-sized and select word indexes for the backlink.
08:FD50   8  16   LDX $37           ; Read the stored direct page address of the type 1 owner.
08:FD52   8  16   LDA $0000,X
08:FD55   8  16   BEQ $08:FDA0      ; Empty owner occupancy retires this helper.
08:FD57   8  16   LDA $000A,X
08:FD5A   8  16   CMP #$19          ; Check local ID $19 on the linked slot. There is no generation check.
08:FD5C   8  16   BNE $08:FDA0
08:FD5E   8  16   LDA $0002,X       ; Read the owner mode, separate from the helper ID and from owner +$03.
08:FD61   8  16   CMP #$08
08:FD63   8  16   BNE $08:FD9F      ; A mode other than $08 jumps straight to RTL at $FD9F. The helper remains live and returns M8/X16.
08:FD65   8  16   LDA $09FF
08:FD68   8  16   AND #$7F          ; Ignore the high player HP bit.
08:FD6A   8  16   BEQ $08:FD9D      ; Zero remaining HP suppresses displacement.
08:FD6C   8  16   LDA $09DA         ; Test the full player +$02 byte, without masking.
08:FD6F   8  16   CMP #$10
08:FD71   8  16   BEQ $08:FD9D      ; State $10 is excluded.
08:FD73   8  16   CMP #$12
08:FD75   8  16   BEQ $08:FD9D      ; State $12 is excluded.
08:FD77   8  16   CMP #$4A
08:FD79   8  16   BEQ $08:FD9D      ; State $4A is excluded.
08:FD7B   8  16   CMP #$4C
08:FD7D   8  16   BEQ $08:FD9D      ; State $4C is excluded.
08:FD7F   8  16   REP #$20          ; Widen A for two complete velocity words.
08:FD81  16  16   LDA $09F2
08:FD84  16  16   ORA $09F4         ; Either nonzero component qualifies, including vertical-only motion.
08:FD87  16  16   BEQ $08:FD9D      ; With both words zero, return through the width reset.
08:FD89  16  16   SEC               ; Start a three-byte subtraction with no incoming borrow.
08:FD8A  16  16   LDA $09DC         ; Read the fraction and low integer X byte together.
08:FD8D  16  16   SBC #$0080        ; Subtract $0080 in 1/256-pixel units. Neither facing nor velocity sign changes this constant.
08:FD90  16  16   STA $09DC         ; Store the low 16 bits before narrowing A.
08:FD93  16  16   SEP #$20          ; SEP changes M without disturbing carry.
08:FD95   8  16   LDA $09DE         ; Load the integer high byte without changing the borrow.
08:FD98   8  16   SBC #$00          ; Subtract only the borrow from the low word.
08:FD9A   8  16   STA $09DE         ; Finish the 24-bit write. There is no Y, velocity, collision or camera adjustment here.
```

### 08:FD9D

Normal width reset for the active owner mode.

```asm
; Source    M   X   Instruction       Interpretation
08:FD9D   8  16   SEP #$30          ; SEP forces M8/X8. Inactive player states arrive M8/X16, both velocity words zero arrives M16/X16 and a completed adjustment arrives M8/X16.
```

### 08:FD9F

Live return.

```asm
; Source    M   X   Instruction       Interpretation
08:FD9F   8   8   RTL               ; RTL itself is width-independent. Entry from $FD63 skips SEP and retains X16. All paths retain byte A.
```

### 08:FDA0

Stale-link retirement.

```asm
; Source    M   X   Instruction       Interpretation
08:FDA0   8  16   SEP #$10          ; Both invalid-link branches arrive M8/X16. Restore byte indexes.
08:FDA2   8   8   JML $00DB67       ; Tail-transfer to the projectile-pool clear routine and return through the bridge.
```

### 00:DB67

Clear the stale helper slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear four words at +$00, +$02, +$0E and +$2C. The obsolete backlink and ID remain outside these writes.
00:DB6B  16   8   STZ $02
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C
00:DB71  16   8   SEP #$20          ; Restore byte A before RTL.
00:DB73   8   8   RTL
```

### 00:DB1C

Find a free slot for the helper.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30          ; Force both widths to sixteen.
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Test the complete leading word.
00:DB24  16  16   BEQ $00:DAFF      ; Zero branches to the shared success return with X holding the slot address.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by $40 bytes.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Exclude $1518.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return A=1 and Z clear, with X16 retained on exhaustion.
00:DB35   8  16   RTL
```

### 00:DAFF

Shared allocator success.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; SEP sets M8 and Z without narrowing the word slot index.
00:DB01   8  16   RTL
```

### 80:CECA

Choose the projectile pass before the stage owner pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; $1F26 zero selects ordinary processing.
80:CECF   8   8   JSR $D17C         ; Nonzero selects restricted processing.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Ordinary helper scheduling.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Scan the $1318 slots.
```

### 80:CF2F

Select the type 1 pass later in the same scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:CF2F   8   8   LDX $1F29
80:CF32   8   8   BEQ $80:CF39      ; Branch to normal scan for a zero gate.
80:CF34   8   8   JSR $D02D         ; Restricted processing of $1818 slots.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Ordinary type 1 scheduling.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008         ; A newly allocated helper cannot run in the already completed projectile pass.
```

### 80:D018

Type 1 selector on the normal pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D018   8   8   LDA $0A           ; M8/X8 follows $80:D00E. This ID belongs to the $1818 pool.
80:D01A   8   8   ASL A
80:D01B   8   8   TAX
80:D01C   8   8   JSR ($F653,X)     ; Double $19 and read the word at $F685.
```

### 80:D03F

Restricted type 1 selector.

```asm
; Source    M   X   Instruction       Interpretation
80:D03F   8   8   LDA $0A
80:D041   8   8   ASL A
80:D042   8   8   TAX
80:D043   8   8   JSR ($F653,X)     ; Only negative occupancy reaches this call through $80:D039.
```

### 80:F754

Stage weather owner bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F754   8   8   JSL $07F6C9       ; Call the stage owner with its own direct page and M8/X8.
80:F758   8   8   RTS
```

### 07:F6C9

Owner phase selector and post-update retirement test.

```asm
; Source    M   X   Instruction       Interpretation
07:F6C9   8   8   LDX $01
07:F6CB   8   8   JSR ($F6DE,X)     ; Use the phase byte directly as a word offset.
```

### 07:F6CE

Post-mode X boundary, shown after the word-wide mode eight common update.

```asm
; Source    M   X   Instruction       Interpretation
07:F6CE  16  16   REP #$20          ; Widen A irrespective of the selected mode return width.
07:F6D0  16  16   LDA $09DD         ; Read player integer X after the phase call.
07:F6D3  16  16   CMP #$1780
07:F6D6  16  16   SEP #$20
07:F6D8   8  16   BMI $07:F6DD      ; Return if bit 15 of X minus $1780 is set. At equality or above in the stage range, clear the owner.
07:F6DA   8  16   JSR $F6E2         ; Slot retirement does not directly free the linked helper.
07:F6DD   8  16   RTL
```

### 07:F6E2

Clear a duplicate or out-of-range owner.

```asm
; Source    M   X   Instruction       Interpretation
07:F6E2   8   8   SEP #$30          ; Force M8/X8 regardless of entry from the word-wide duplicate test or the player-X check.
07:F6E4   8   8   JSL $00DB5C       ; Clear the current type 1 slot via $00:DB5C.
07:F6E8   8   8   RTS
```

### 07:F6E9

Reject an existing weather controller before allocating the helper.

```asm
; Source    M   X   Instruction       Interpretation
07:F6E9   8   8   REP #$30
07:F6EB  16  16   LDX #$1818        ; Scan the forty type 1 slots at $1818.
07:F6EE  16  16   LDA $0000,X       ; Test the entire leading word.
07:F6F1  16  16   BEQ $07:F707
07:F6F3  16  16   TDC
07:F6F4  16  16   STA $0000
07:F6F7  16  16   CPX $0000
07:F6FA  16  16   BEQ $07:F707      ; Skip the current direct page.
07:F6FC  16  16   LDA $000A,X
07:F6FF  16  16   AND #$00FF
07:F702  16  16   CMP #$0019        ; Compare only the candidate ID byte with $19.
07:F705  16  16   BEQ $07:F6E2      ; A duplicate clears this owner before it can request a helper.
07:F707  16  16   TXA
07:F708  16  16   CLC
07:F709  16  16   ADC #$0020
07:F70C  16  16   TAX
07:F70D  16  16   CPX #$1D18        ; End the scan at $1D18.
07:F710  16  16   BCC $07:F6EE
07:F712  16  16   SEP #$30          ; Restore byte widths.
07:F714   8   8   LDA #$02
07:F716   8   8   STA $01           ; Set phase two before the single allocation attempt.
07:F718   8   8   STZ $02           ; Zero both mode and subphase.
07:F71A   8   8   STZ $03
07:F71C   8   8   LDA #$01
07:F71E   8   8   STA $1F53         ; Set $1F53 to one.
07:F721   8   8   LDA #$00
07:F723   8   8   STA $7FCDA2       ; Reset transition gate, queue head, tail, published mode and initial queue entry.
07:F727   8   8   STA $7FCDA0
07:F72B   8   8   STA $7FCDA1
07:F72F   8   8   STA $7FCDA3
07:F733   8   8   STA $7FCD90
07:F737   8   8   STZ $1F55
07:F73A   8   8   REP #$20
07:F73C  16   8   LDA #$0001
07:F73F  16   8   STA $7FCDB0       ; Seed the 16-bit selection clock with one.
07:F743  16   8   SEP #$20
07:F745   8   8   JSL $00DB1C       ; Try one $1318 slot. Both exits return M8/X16.
```

### 07:F749

Create the cross-pool link on success.

```asm
; Source    M   X   Instruction       Interpretation
07:F749   8  16   BNE $07:F75B      ; Failure goes straight to the width restore. The owner is already live and has no retry in phase two.
07:F74B   8  16   INC $0000,X       ; Activate the slot by incrementing its zero low byte.
07:F74E   8  16   LDA #$19
07:F750   8  16   STA $000A,X       ; Store ID $19, this time for the projectile directory at $FA37.
07:F753   8  16   REP #$20
07:F755  16  16   TDC
07:F756  16  16   STA $0037,X       ; Publish the owner direct page at helper +$37. This path never assigns a helper subtype.
07:F759  16  16   SEP #$20
07:F75B   8  16   SEP #$10          ; Restore byte indexes and fall into phase two.
```

### 07:F75D

Check the player state before selecting weather.

```asm
; Source    M   X   Instruction       Interpretation
07:F75D   8   8   LDA $09DA
07:F760   8   8   CMP #$58
07:F762   8   8   BNE $07:F76B      ; Usual player states continue to the queue logic.
07:F764   8   8   LDA #$08
07:F766   8   8   STA $03           ; Player state $58 writes eight to owner subphase +$03 rather than mode +$02.
07:F768   8   8   BRL $07:F806      ; Skip straight to mode publication in this case.
```

### 07:F76B

Update the weather selection clock and region.

```asm
; Source    M   X   Instruction       Interpretation
07:F76B   8   8   LDA $0B
07:F76D   8   8   STA $03           ; Reload the saved subphase from +$0B.
07:F76F   8   8   REP #$20
07:F771  16   8   LDA $7FCDB0
07:F775  16   8   BEQ $07:F780      ; Do not underflow a zero clock.
07:F777  16   8   LDA $7FCDB0
07:F77B  16   8   DEC A
07:F77C  16   8   STA $7FCDB0       ; Store the decremented word.
07:F780  16   8   SEP #$20
07:F782   8   8   JSR $FF03         ; Select a candidate every ordinary visit before testing the region or clock.
07:F785   8   8   CPX $10           ; Compare the returned region register X with +$10.
07:F787   8   8   BNE $07:F7A2
07:F789   8   8   STX $10
07:F78B   8   8   LDA $7FCDB0       ; Check the updated timer across both bytes.
07:F78F   8   8   ORA $7FCDB1
07:F793   8   8   BNE $07:F7C1      ; Unchanged region and nonzero timer skip the enqueue call.
07:F795   8   8   REP #$20
07:F797  16   8   LDA #$0258
07:F79A  16   8   STA $7FCDB0       ; Reload 600 on unchanged-region expiry.
07:F79E  16   8   SEP #$20
07:F7A0   8   8   BRA $07:F7BD      ; Join the queue writer.
```

### 07:F7A2

Trim the queue on a region change, then process active transitions.

```asm
; Source    M   X   Instruction       Interpretation
07:F7A2   8   8   STX $10           ; Store the new region.
07:F7A4   8   8   LDA $7FCDA0
07:F7A8   8   8   TAX
07:F7A9   8   8   LDA $7FCD90,X
07:F7AD   8   8   CMP #$04          ; If current entry is four or six, retain its successor as well.
07:F7AF   8   8   BEQ $07:F7B5
07:F7B1   8   8   CMP #$06
07:F7B3   8   8   BNE $07:F7B6
07:F7B5   8   8   INX
07:F7B6   8   8   TXA
07:F7B7   8   8   AND #$0F
07:F7B9   8   8   STA $7FCDA1       ; Set the tail modulo sixteen.
07:F7BD   8   8   JSL $07FD27       ; Request a new candidate. The writer always resets its clock.
07:F7C1   8   8   SEP #$20
07:F7C3   8   8   LDA $03
07:F7C5   8   8   BEQ $07:F7F9      ; Subphase zero loads the current mode directly.
07:F7C7   8   8   LDA $7FCDA2
07:F7CB   8   8   BNE $07:F806      ; An active transition gate defers changing mode.
07:F7CD   8   8   LDA $1F
07:F7CF   8   8   BNE $07:F806      ; The local hold byte also defers it.
07:F7D1   8   8   LDA $7FCDA0
07:F7D5   8   8   CMP $7FCDA1
07:F7D9   8   8   BEQ $07:F806      ; No pending successor when head equals tail.
07:F7DB   8   8   LDA $7FCDA0
07:F7DF   8   8   TAX
07:F7E0   8   8   INX
07:F7E1   8   8   LDA $7FCD90,X     ; This read uses the incremented index before its mask. On head $0F it addresses $7F:CDA0, so an unconditional wraparound interpretation would be unsafe.
07:F7E5   8   8   TAY
07:F7E6   8   8   TXA
07:F7E7   8   8   AND #$0F
07:F7E9   8   8   STA $7FCDA0       ; Publish the masked head.
07:F7ED   8   8   CPY $02
07:F7EF   8   8   BEQ $07:F806      ; Matching mode keeps the active subphase.
07:F7F1   8   8   LDA #$06
07:F7F3   8   8   STA $03           ; Otherwise begin exit subphase six without replacing +$02 yet.
07:F7F5   8   8   STA $0B
07:F7F7   8   8   BRA $07:F806      ; Publish the existing mode.
```

### 07:F7F9

Load and dispatch the current owner mode.

```asm
; Source    M   X   Instruction       Interpretation
07:F7F9   8   8   LDA $7FCDA0
07:F7FD   8   8   TAX
07:F7FE   8   8   LDA $7FCD90,X
07:F802   8   8   STA $02           ; Copy the current queue entry to +$02 only when subphase was zero.
07:F804   8   8   STZ $03
07:F806   8   8   LDA $02
07:F808   8   8   STA $7FCDA3       ; Mirror the selected mode at $7F:CDA3.
07:F80C   8   8   TAX
07:F80D   8   8   JMP ($F810,X)     ; Jump through a byte-offset word table. The projectile tests +$02 directly.
```

### 07:FF03

Select by player Y and integer X under DB=$06.

```asm
; Source    M   X   Instruction       Interpretation
07:FF03   8   8   REP #$20
07:FF05  16   8   LDA $09E0
07:FF08  16   8   CMP #$0400
07:FF0B  16   8   BPL $07:FF3D      ; At Y at least $0400 in the ordinary coordinate range, bypass selection and random advance.
07:FF0D  16   8   LDX #$00          ; Start a byte-indexed search of three-byte rows.
07:FF0F  16   8   LDY $E91D,X       ; Preserve the first choice base in byte Y.
07:FF12  16   8   LDA $E91B,X
07:FF15  16   8   BMI $07:FF3A      ; The negative threshold sentinel returns without assigning $0000.
07:FF17  16   8   CMP $09DD
07:FF1A  16   8   BPL $07:FF24      ; Equal X remains in the preceding band, using the previously retained choice base.
07:FF1C  16   8   LDY $E91D,X       ; Preserve the base for the next band.
07:FF1F  16   8   INX
07:FF20  16   8   INX
07:FF21  16   8   INX
07:FF22  16   8   BRA $07:FF12      ; Advance X by three and inspect the next threshold.
```

### 07:FF24

One draw for an admitted region.

```asm
; Source    M   X   Instruction       Interpretation
07:FF24  16   8   SEP #$20
07:FF26   8   8   STY $0000         ; Store the row choice base in absolute scratch.
07:FF29   8   8   JSL $08CB42       ; One shared RNG advance even if all four choices agree.
07:FF2D   8   8   AND #$03          ; Add the low two bits to the choice base.
07:FF2F   8   8   CLC
07:FF30   8   8   ADC $0000
07:FF33   8   8   TAY
07:FF34   8   8   LDA $E938,Y       ; Read a byte candidate under DB=$06.
07:FF37   8   8   STA $0000         ; The candidate in $0000 is distinct from the active owner mode.
07:FF3A   8   8   SEP #$20
07:FF3C   8   8   RTS
```

### 07:FF3D

Lower-area fallback.

```asm
; Source    M   X   Instruction       Interpretation
07:FF3D  16   8   SEP #$20
07:FF3F   8   8   LDA #$00
07:FF41   8   8   STA $0000         ; Store candidate zero. This branch does not assign an explicit region to X.
07:FF44   8   8   RTS
```

### 07:FD27

Weather queue insertion, including entry into mode eight.

```asm
; Source    M   X   Instruction       Interpretation
07:FD27   8   8   LDA $7FCDA1
07:FD2B   8   8   INC A
07:FD2C   8   8   AND #$0F
07:FD2E   8   8   CMP $7FCDA0
07:FD32   8   8   BEQ $07:FD96      ; Reject a full queue.
07:FD34   8   8   LDA $7FCDA1
07:FD38   8   8   TAX
07:FD39   8   8   LDA $7FCD90,X
07:FD3D   8   8   INX
07:FD3E   8   8   CMP $0000
07:FD41   8   8   BEQ $07:FD96      ; Skip a duplicate tail candidate.
07:FD43   8   8   CMP #$04
07:FD45   8   8   BPL $07:FD65      ; Handle tail entries of at least four separately in the expected range.
07:FD47   8   8   LDA $0000
07:FD4A   8   8   CMP #$08
07:FD4C   8   8   BMI $07:FD86      ; A new value below eight can be inserted directly here.
07:FD4E   8   8   TXA
07:FD4F   8   8   INC A
07:FD50   8   8   AND #$0F
07:FD52   8   8   CMP $7FCDA0
07:FD56   8   8   BEQ $07:FD96      ; Entry into eight from a lower mode needs space for an intermediate value.
07:FD58   8   8   TXA
07:FD59   8   8   AND #$0F
07:FD5B   8   8   TAX
07:FD5C   8   8   LDA #$04
07:FD5E   8   8   STA $7FCD90,X     ; Insert mode four before the requested mode.
07:FD62   8   8   INX
07:FD63   8   8   BRA $07:FD86      ; Continue to the final write.
```

### 07:FD65

Weather queue reverse transition and clock reset.

```asm
; Source    M   X   Instruction       Interpretation
07:FD65   8   8   CMP #$08
07:FD67   8   8   BMI $07:FD96      ; Existing intermediate modes four and six bypass a new request.
07:FD69   8   8   TXA
07:FD6A   8   8   INC A
07:FD6B   8   8   AND #$0F
07:FD6D   8   8   CMP $7FCDA0
07:FD71   8   8   BEQ $07:FD96      ; Check that two positions are available.
07:FD73   8   8   TXA
07:FD74   8   8   AND #$0F
07:FD76   8   8   TAX
07:FD77   8   8   LDA #$06
07:FD79   8   8   STA $7FCD90,X     ; Insert mode six before leaving a high mode.
07:FD7D   8   8   INX
07:FD7E   8   8   LDA $0000
07:FD81   8   8   CMP #$08
07:FD83   8   8   BMI $07:FD86      ; For a target below eight retain the intermediate position and advance to the final one.
07:FD85   8   8   DEX               ; A high target here backs up the index.
07:FD86   8   8   TXA
07:FD87   8   8   AND #$0F          ; Reduce the final destination to a four-bit queue position.
07:FD89   8   8   TAX
07:FD8A   8   8   LDA $0000
07:FD8D   8   8   STA $7FCD90,X     ; Store the candidate.
07:FD91   8   8   TXA
07:FD92   8   8   STA $7FCDA1       ; Update the tail.
07:FD96   8   8   REP #$20
07:FD98  16   8   LDA #$0258
07:FD9B  16   8   STA $7FCDB0       ; Reset the word at $7F:CDB0 to 600, including rejected requests.
07:FD9F  16   8   SEP #$20          ; Return with byte A and indexes.
07:FDA1   8   8   RTL
```

### 07:FA72

Owner mode eight subphase selector.

```asm
; Source    M   X   Instruction       Interpretation
07:FA72   8   8   LDX $03
07:FA74   8   8   JMP ($FA77,X)     ; Index by +$03. The linked helper observes +$02 only, so it can still act while a subphase changes.
```

### 07:FA81

Mode eight initialization and auxiliary actor attempt.

```asm
; Source    M   X   Instruction       Interpretation
07:FA81   8   8   LDA #$03
07:FA83   8   8   STA $1F53         ; Publish applied-weather value three at $1F53. This is distinct from mode eight at the owner.
07:FA86   8   8   LDA #$02
07:FA88   8   8   STA $03           ; Set current and saved subphase to two.
07:FA8A   8   8   STA $0B
07:FA8C   8   8   STA $7FCDA2       ; Hold changes in the queue during entry.
07:FA90   8   8   STZ $0F
07:FA92   8   8   LDA #$1D
07:FA94   8   8   TRB $00C1
07:FA97   8   8   TRB $00C2
07:FA9A   8   8   LDA #$19
07:FA9C   8   8   TSB $00C1
07:FA9F   8   8   LDA #$04
07:FAA1   8   8   TSB $00C2
07:FAA4   8   8   LDA #$02
07:FAA6   8   8   STA $00C9
07:FAA9   8   8   LDA #$13
07:FAAB   8   8   STA $00CA
07:FAAE   8   8   LDA #$0C
07:FAB0   8   8   STA $00CE
07:FAB3   8   8   LDA #$01
07:FAB5   8   8   STA $0E           ; Seed the local step timer with one.
07:FAB7   8   8   JSR $FF45         ; Clear the twelve transition bytes.
07:FABA   8   8   REP #$30          ; Use word A and indexes for the owner state.
07:FABC  16  16   LDA #$0100
07:FABF  16  16   STA $00BF
07:FAC2  16  16   LDA #$0100
07:FAC5  16  16   STA $1A
07:FAC7  16  16   LDA #$FF00
07:FACA  16  16   STA $1C
07:FACC  16  16   STZ $04
07:FACE  16  16   STZ $1E           ; Clear both the auxiliary flag and the hold counter.
07:FAD0  16  16   SEP #$20
07:FAD2   8  16   JSL $00DAE5       ; Try one separate type 3 slot via $00:DAE5. This is independent of the earlier $1318 allocation.
```

### 07:FAD6

Publish the auxiliary slot if available.

```asm
; Source    M   X   Instruction       Interpretation
07:FAD6   8  16   BNE $07:FB07      ; Failure bypasses all auxiliary-link and hold initialization.
07:FAD8   8  16   INC $0000,X
07:FADB   8  16   LDA #$02
07:FADD   8  16   STA $000A,X       ; Type 3 ID two.
07:FAE0   8  16   LDA #$03
07:FAE2   8  16   STA $000B,X       ; Subtype three is overwritten by the later store at $FAEF before this code yields.
07:FAE5   8  16   STX $0C           ; Hold the auxiliary slot address in owner +$0C.
07:FAE7   8  16   LDA #$14
07:FAE9   8  16   STA $1F           ; Set the hold count to twenty.
07:FAEB   8  16   LDX $0C
07:FAED   8  16   LDA #$02
07:FAEF   8  16   STA $000B,X       ; Final subtype two. Reset its three state bytes.
07:FAF2   8  16   STZ $0001,X
07:FAF5   8  16   STZ $0002,X
07:FAF8   8  16   STZ $0003,X
07:FAFB   8  16   LDX #$0100
07:FAFE   8  16   STX $1A
07:FB00   8  16   LDX #$FF00
07:FB03   8  16   STX $1C
07:FB05   8  16   INC $1E           ; Mark the link present.
07:FB07   8  16   SEP #$10          ; Return to byte indexes for the entry transition.
```

### 07:FB09

Entry transition test.

```asm
; Source    M   X   Instruction       Interpretation
07:FB09   8   8   LDA #$01
07:FB0B   8   8   STA $1F55
07:FB0E   8   8   DEC $0E           ; Decrement a one-byte timer initialized to one, then reloaded with two.
07:FB10   8   8   LDA $0E
07:FB12   8   8   BNE $07:FB61      ; Skip to the common update between transition steps.
07:FB14   8   8   LDA #$02
07:FB16   8   8   STA $0E
07:FB18   8   8   LDY #$1A
07:FB1A   8   8   JSR $FDA2         ; Call the local transition service with byte widths.
07:FB1D   8   8   LDX #$00
07:FB1F   8   8   STX $0000
07:FB22   8   8   LDA $7FCDA4,X
07:FB26   8   8   CMP $E9C9,X       ; Only a differing byte advances toward its target.
07:FB29   8   8   BEQ $07:FB3D
07:FB2B   8   8   LDA #$01
07:FB2D   8   8   STA $7FCDA2
07:FB31   8   8   LDA $7FCDA4,X
07:FB35   8   8   INC A
07:FB36   8   8   STA $7FCDA4,X
07:FB3A   8   8   INC $0000
07:FB3D   8   8   INX
07:FB3E   8   8   CPX #$0C          ; Inspect twelve entries.
07:FB40   8   8   BNE $07:FB22
07:FB42   8   8   INC $00A1
07:FB45   8   8   LDA $0000
07:FB48   8   8   BNE $07:FB61      ; While any changed, keep the entry subphase.
07:FB4A   8   8   REP #$10          ; Widen indexes only on the completion path.
07:FB4C   8  16   LDA #$04
07:FB4E   8  16   STA $03           ; Select stable subphase four and save it in +$0B.
07:FB50   8  16   STA $0B
07:FB52   8  16   STZ $1F55
```

### 07:FB55

Stable subphase four.

```asm
; Source    M   X   Instruction       Interpretation
07:FB55   8   8   LDA #$00          ; Direct subphase calls enter with X8. Entry completion falls through with X16. No index operand is used here.
07:FB57   8   8   STA $7FCDA2       ; Clear the transition gate.
07:FB5B   8   8   LDA $1F
07:FB5D   8   8   BEQ $07:FB61
07:FB5F   8   8   DEC $1F           ; Decrement the hold byte only while nonzero.
```

### 07:FB61

Common mode eight update.

```asm
; Source    M   X   Instruction       Interpretation
07:FB61   8   8   REP #$30          ; REP enforces M16/X16 on all paths through the update.
07:FB63  16  16   LDA $1C
07:FB65  16  16   CLC
07:FB66  16  16   ADC $07
07:FB68  16  16   STA $07           ; Update an owner-local word. This does not alter the player X field.
07:FB6A  16  16   LDA $08
07:FB6C  16  16   AND #$00FF
07:FB6F  16  16   STA $00BF
07:FB72  16  16   LDA $1A
07:FB74  16  16   CLC
07:FB75  16  16   ADC $04
07:FB77  16  16   STA $04           ; Update the second local word.
07:FB79  16  16   LDA $1E5D
07:FB7C  16  16   LSR A
07:FB7D  16  16   CLC
07:FB7E  16  16   ADC $05
07:FB80  16  16   AND #$00FF
07:FB83  16  16   STA $00BD
07:FB86  16  16   RTS               ; The common path returns M16/X16 to $07:F6CE. Direct subphase eight reaches this RTS in byte mode instead.
```

### 07:FB87

Exit from mode eight.

```asm
; Source    M   X   Instruction       Interpretation
07:FB87   8   8   LDA #$01
07:FB89   8   8   STA $7FCDA2       ; Block further mode changes during exit.
07:FB8D   8   8   STA $1F55
07:FB90   8   8   DEC $0E
07:FB92   8   8   BNE $07:FB61      ; Use the common update on skipped steps.
07:FB94   8   8   LDA #$02
07:FB96   8   8   STA $0E
07:FB98   8   8   LDY #$1A
07:FB9A   8   8   JSR $FDA2         ; Run the same local transition service.
07:FB9D   8   8   LDX #$00
07:FB9F   8   8   STZ $0000
07:FBA2   8   8   LDA $7FCDA4,X
07:FBA6   8   8   BEQ $07:FBB4      ; Skip zeros.
07:FBA8   8   8   LDA $7FCDA4,X
07:FBAC   8   8   DEC A
07:FBAD   8   8   STA $7FCDA4,X     ; Decrement a nonzero transition byte.
07:FBB1   8   8   INC $0000
07:FBB4   8   8   INX
07:FBB5   8   8   CPX #$0C
07:FBB7   8   8   BNE $07:FBA2
07:FBB9   8   8   INC $00A1
07:FBBC   8   8   LDA $0000
07:FBBF   8   8   BNE $07:FB61      ; Any remaining step returns to the common update.
07:FBC1   8   8   LDA #$01
07:FBC3   8   8   STA $7FCDA2
07:FBC7   8   8   LDA $1E
07:FBC9   8   8   BEQ $07:FBDD      ; Only a present auxiliary link permits clearing the other slot.
07:FBCB   8   8   REP #$30
07:FBCD  16  16   LDX $0C
07:FBCF  16  16   STZ $0000,X       ; Three word stores at offsets zero, two and three clear bytes zero through four of the linked slot.
07:FBD2  16  16   STZ $0002,X
07:FBD5  16  16   STZ $0003,X
07:FBD8  16  16   SEP #$30
07:FBDA   8   8   STZ $1F55         ; This clear of $1F55 is also conditional on the auxiliary flag.
07:FBDD   8   8   LDA #$1D
07:FBDF   8   8   TRB $00C1
07:FBE2   8   8   TRB $00C2
07:FBE5   8   8   LDA #$11
07:FBE7   8   8   TSB $00C1
07:FBEA   8   8   LDA #$00
07:FBEC   8   8   TSB $00C2
07:FBEF   8   8   LDA #$00
07:FBF1   8   8   STA $00C9
07:FBF4   8   8   LDA #$00
07:FBF6   8   8   STA $00CA
07:FBF9   8   8   LDA #$0A
07:FBFB   8   8   STA $00CE
07:FBFE   8   8   LDA #$00
07:FC00   8   8   STA $02           ; Now zero owner +$02. The helper stops shifting X on the next ordinary observation of the changed owner mode.
07:FC02   8   8   STZ $03           ; Reset both subphase bytes.
07:FC04   8   8   STZ $0B
07:FC06   8   8   LDA #$00
07:FC08   8   8   STA $7FCDA2       ; Clear the transition gate.
07:FC0C   8   8   RTS
```

### 80:D221

Separate type 3 producer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:D221   8   8   LDA $0A           ; The type 3 pass also receives M8/X8 after $80:D1C7 and $80:D21B.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Use $FB8E for type 3, distinct from both $19 entries here.
```

### 80:FCFE

Alternate weather request producer.

```asm
; Source    M   X   Instruction       Interpretation
80:FCFE   8   8   JSL $0498C5       ; Enter the type 3 weapon-responsive actor.
80:FD02   8   8   RTS
```

### 04:98C5

Lifetime selector of the alternate producer.

```asm
; Source    M   X   Instruction       Interpretation
04:98C5   8   8   LDX $01
04:98C7   8   8   JSR ($98CB,X)     ; The active phase is offset two.
04:98CA   8   8   RTL
```

### 04:990D

Local cooldown check.

```asm
; Source    M   X   Instruction       Interpretation
04:990D   8   8   LDA $33
04:990F   8   8   TSB $11
04:9911   8   8   LDA $39
04:9913   8   8   BEQ $04:9919      ; A zero timer runs the auxiliary setup.
04:9915   8   8   DEC $39           ; Otherwise decrement the local timer before interaction.
04:9917   8   8   BRA $04:991C
```

### 04:9919

Alternate queue request on a weapon response.

```asm
; Source    M   X   Instruction       Interpretation
04:9919   8   8   JSR $99DF         ; Run the optional setup.
04:991C   8   8   LDA #$80
04:991E   8   8   TSB $2C
04:9920   8   8   JSL $08CC7F       ; Apply the shared contact service.
04:9924   8   8   JSL $08D651       ; Check player interaction.
04:9928   8   8   JSL $08D79A       ; Weapon status returns M8/X8.
04:992C   8   8   BEQ $04:995F      ; Zero result bypasses the request.
04:992E   8   8   LDX $1F2F         ; Read the weapon column from $1F2F.
04:9931   8   8   CPX #$23
04:9933   8   8   BPL $04:9948      ; In the normal weapon range, indices at least $23 skip the table.
04:9935   8   8   LDA $C8CB,X       ; Read one byte from $06:C8CB plus the index.
04:9938   8   8   BMI $04:9948      ; A negative entry suppresses the request.
04:993A   8   8   STA $0000         ; Stage candidate in absolute scratch, just like the region selector.
04:993D   8   8   JSL $07FD27       ; Reuse the same queue writer independently of the random draw.
04:9941   8   8   JSR $99E3         ; Additional local response follows the request.
04:9944   8   8   LDA #$3C
04:9946   8   8   STA $39           ; Set the local count to sixty.
```

### 08:962F

Player dispatch used to identify the excluded action values.

```asm
; Source    M   X   Instruction       Interpretation
08:962F   8   8   LDX $02           ; Here D selects the player, unlike the helper that reads the same state at absolute $09DA.
08:9631   8   8   JMP ($9634,X)     ; Use +$02 as an even byte offset. These labels describe the tested player actions, not the owner mode.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-service-08cc7f.md`
- `docs/parity/native-code/x2/x2-intro-door.md`
- `docs/parity/native-code/x2/x2-wall-contact.md`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `docs/enemies/native/review/X2-Sabottein.md`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `XSharp.Gameplay.X2/Module.cs`
- `XSharp.Gameplay.X2/X2WeatherSelection.cs`
- `XSharp.Gameplay.X2/WeatherSelectionController.cs`
- `XSharp.Tests/X2WeatherSelectionTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`

## Open questions

- The stage directory word at $29:D3D5 points to $29:DACD. The two seven-byte type 1 records at $29:DAE5 and $29:DC9A agree with the placement list and 02.xlevel events/native.json at (128,944) and (2688,384). The stage package also retains four type 3 ID $20 records as original_object at indices 8,22,72,82. Their weapon-driven candidate path includes $04:993D. Type 3 ID $19 itself has another entry at $04:915E and is unrelated to this helper.
- On the reviewed scheduler path the projectile pool runs before the small owner pool. A new helper waits for the next eligible projectile pass. An existing helper samples the owner mode before that later owner update. Mode eight may therefore continue shifting during the exit subphase, even while a different candidate is pending. When the owner is removed, the next eligible helper visit checks the link. Same-ID slot reuse is not excluded.
- The width corner case is observable statically. $08:FD63 branches past $08:FD9D directly to RTL if the owner exists but is in another mode. X and Y remain word-sized. The index-free bridge return and subsequent byte-A gate tolerate this. The pool explicitly resets both widths before the next slot. The helper leaves M8/X8 for the invalid-link and active-mode exits.
- The selection clock does not gate the random draw. On the ordinary path, $07:FF03 obtains a candidate before the owner tests region change and expiry. An admitted X in the normal upper area advances the generator once. The lower area path writes candidate zero and keeps the incoming X register. A negative table terminator leaves the scratch candidate untouched. Reaching candidate eight alone is insufficient for the half-pixel effect. The active owner mode, helper allocation, movement and action tests must also pass.
- X2GameplayModule registers a stage-two controller. WeatherSelectionController runs after the camera and stores Candidate, Region and CandidateDefined for a live player. X2WeatherSelection mirrors the choice table and boundary comparisons. It returns region $FF for the lower-area case and false beyond the sentinel. X2WeatherSelectionTests checks candidate and RNG behavior. These inspected paths do not implement the native transition queue, auxiliary slot failure, mode-eight owner gate or direct X subtraction. A host candidate-only comparison cannot establish displacement parity.
- The queue transition helpers and mode-eight state changes are included to identify the displacement condition. Other weather modes and presentation internals are outside scope. The arithmetic check exercised all 65536 low-word values with representative high bytes, independently of any game execution. No live timing, collision response, controller trace or visual output was tested.
