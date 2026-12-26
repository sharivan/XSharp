# X2 — Serges projectile $26 in the $1318 pool, shot cadence and camera retirement

Actor pool $56 and role zero reach Serges at $29:9ADB. Action $0A requests projectile $26 from a separate eight-slot pool. The first 30 calls consume the initial delay. The phase updates every third call, so the first eligible attempt is call 33 if this action persists and the parent is high enough. Successful admission copies direction and angle into a new record. Initialization asks the WRAM Cx4 bridge for components once. Each later live update moves, checks contact, advances the control timer and finally checks the camera. Rejection leaves the slot occupied until a later eligible update.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile record at D | +$04 | 3 | X with one fractional byte and a 16-bit integer, incremented by signed +$1A. | `00:D9B2`, `00:D9B6`, `00:D9C3`, `00:D85C` |
| Projectile record at D | +$07 | 3 | Y with one fractional byte and a 16-bit integer, decremented by signed +$1C. | `00:D9C8`, `00:D9CC`, `00:D9DF`, `00:D86B` |
| Projectile record at D | +$0E | 1 | Initialize to $7C. Camera acceptance writes $81, which becomes one after the next dispatcher reset. Zero means release on the next logic pass. | `00:D87B`, `00:D882`, `29:A218`, `80:D1B8`, `29:A220` |
| Projectile record at D | +$0F | 1 | Second control record byte, including sign bit for cursor continuation. | `08:C6CD` |
| Projectile record at D | +$13 | 1 | Byte control duration loaded from the current record. | `08:C6C7` |
| Projectile record at D | +$14 | 2 | Group base, then control cursor in the group bank. | `08:C6A9`, `08:C6C1` |
| Projectile record at D | +$16 | 1 | Control group, zero extended to form a three-byte directory index. | `08:C697`, `08:C69C` |
| Projectile record at D | +$17 | 1 | Third control byte with bit 7 set. | `08:C6D2`, `08:C6D6` |
| Projectile record at D | +$00 | 1 | Occupancy. Increment from zero creates a positive live slot, so a restricted pass skips its logic. | `29:A19A`, `80:D162`, `80:D188`, `00:DB69` |
| Projectile record at D | +$01 | 1 | Leading word partner. Zero enters initialization, any other value selects flight. | `00:DB21`, `29:A1BC`, `29:A1C0` |
| Projectile record at D | +$0A | 1 | Projectile ID $26. Twice its value is the byte offset $4C into both dispatch and charge tables. | `29:A19F`, `80:D1BA`, `08:D99E` |
| Projectile record at D | +$11 | 1 | Inherited control bits. The projectile masks only bits 1..3 and writes $0A there. | `08:E2CB`, `29:9EDE`, `29:9EE4` |
| Projectile record at D | +$12 | 1 | The unscaled offset six selects a $00:0800 list of slot addresses. | `29:A1C7`, `00:D886`, `00:D8FB` |
| Projectile record at D | +$18 | 1 | Inherited byte copied alongside +$11. Its later meaning is open. | `08:E2D0` |
| Projectile record at D | +$1A | 2 | Signed 8.8 horizontal velocity. First output word negated if direction bit 6 is clear. | `29:A1F7`, `29:A202`, `00:D9B4` |
| Projectile record at D | +$1C | 2 | Signed 8.8 vertical velocity. Negated second output, then subtracted from Y. | `29:A204`, `29:A20B`, `00:D9CA` |
| Projectile record at D | +$20 | 2 | Contact descriptor word $D8E9 in DB $06. | `29:A20D`, `29:A210`, `08:D76E` |
| Projectile record at D | +$22 | 4 | Previous integer X and Y copied only on the ordinary dispatch route. | `80:D1AE`, `80:D1B2` |
| Projectile record at D | +$26 | 1 | Raw contact damage of one for the player or alternate receiver. | `29:A1CD`, `08:D963`, `08:DA28`, `08:DA72` |
| Projectile record at D | +$27 | 1 | Nonzero contact gate, initialized to one. | `29:A1CF`, `08:D754` |
| Projectile record at D | +$30 | 1 | Cleared during setup. No subsequent branch on this byte in the projectile handler. | `29:A1C9` |
| Projectile record at D | +$34 | 1 | Direction taken from the parent. Word BIT at +$33 samples bit 6 of this byte via V. | `29:A1A8`, `29:A1FA`, `29:A1FC` |
| Projectile record at D | +$35 | 2 | Copied parent angle. Subtract $80 then keep bits 0..8 for the Cx4 input. | `29:A1AF`, `29:A1D3`, `29:A1D9` |
| Serges actor at D | +$0B | 1 | Body role zero is set by the roaming selector. | `04:B81F`, `29:9ADB` |
| Serges actor at D | +$01 | 1 | Body state two selects the action caller. | `29:9AE6`, `29:9AE8` |
| Serges actor at D | +$02 | 1 | Action byte. $0A enters the producer, separate from projectile ID and role. | `29:9BEB`, `29:9C75`, `29:A290` |
| Serges actor at D | +$03 | 1 | Action-entry marker set on initialization and cleared by transitions. | `29:9C77`, `29:9D25`, `29:9D29`, `29:9D6A` |
| Serges actor at D | +$33 | 1 | Wait counter 30. Decrements even when height or cadence would disallow allocation. | `29:9D40`, `29:A178`, `29:A1B9` |
| Serges actor at D | +$34 | 1 | Facing bit $40 sampled on action entry from the player and parent X comparison. | `04:BCBC`, `04:BCCE`, `29:A1A6` |
| Serges actor at D | +$3A | 1 | Cadence 0, 1, 2. Authorization occurs on the reset to zero. | `29:9D3C`, `29:A159`, `29:A161`, `29:A17C` |
| Serges actor at D | +$3B | 2 | Angle, initially zero, steps by -32 modulo 512 every third action call. | `29:9D44`, `29:A16B`, `29:A173`, `29:A1AD` |
| ROM in DB $06 | $D8E9 | 4 | Center deltas (0,0), half extents (5,5). The shared $08:D865 receiver uses inclusive comparisons. | `29:A210`, `08:D76E`, `08:D784` |
| ROM in DB $06 | $B132 | 2 | Charge increment $0080 for ID $26. Requires body bit $04 and a meter below $1C00. | `08:D984`, `08:D999`, `08:D9AC` |
| Low WRAM | $1F26 | 1 | Projectile traversal restriction flag. Rechecked during each loop. | `80:CECA`, `80:D169`, `80:D197` |
| Low WRAM | $1E60 | 2 | Camera integer Y. Used for both the parent height gate and the child admission window. | `29:A182`, `00:D86D` |
| Low WRAM | $00EC | 1 | Queue count with a maximum of 32. A saturated list leaves the camera pass marker set. | `00:D8EF`, `00:D8F4`, `00:D900` |
| Cx4 interface | $7F80 | 3 | Low nine bits of the angle with the high byte cleared. | `29:A1DC`, `29:A1E7` |
| Cx4 interface | $7F83 | 3 | Magnitude input $000600. | `29:A1E2`, `29:A1EA` |
| Cx4 interface | $7F86 | 2 | Only the low word of the first component is read. | `29:A1F7` |
| Cx4 interface | $7F89 | 2 | Only the low word of the second component is read. | `29:A204` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA83` | `56 FB` | `80` | `80:FB56` | `80:D1BE` | Projectile $26, word $FA37 + $4C in the dispatch program bank. |
| `80:FC3A` | `08 FE` | `80` | `80:FE08` | `80:D225` | Parent actor $56 in its own $FB8E table. |
| `29:9AE0` | `E6 9A` | `29` | `29:9AE6` | `29:9ADD` | Actor role zero selects the body. |
| `29:9AED` | `E5 9B` | `29` | `29:9BE5` | `29:9AE8` | Parent state 2 enters the action caller. |
| `29:9C5E` | `25 9D` | `29` | `29:9D25` | `29:9BED` | Action $0A selects the emitter. |
| `29:A20E` | `E9 D8` | `06` | `06:D8E9` | `29:A20D` | Stored descriptor pointer, selected from the preceding LDA immediate. |
| `29:9C54` | `69 9C` | `29` | `29:9C69` | `29:9BED` | Action zero can choose $0A. |
| `29:9C5A` | `EC 9C` | `29` | `29:9CEC` | `29:9BED` | Action six can also choose $0A. |
| `00:D895` | `EF D8` | `00` | `00:D8EF` | `00:D88C` | Output selector six chooses queue $0800. |
| `08:D9AD` | `E6 B0` | `06` | `06:B0E6` | `08:D9AC` | Charge word directory in DB $06, indexed by twice the projectile ID. |
| `29:9C56` | `7E 9C` | `29` | `29:9C7E` | `29:9BED` | Parent action 2. |
| `29:9C58` | `BB 9C` | `29` | `29:9CBB` | `29:9BED` | Parent action 4. |
| `29:9C5C` | `07 9D` | `29` | `29:9D07` | `29:9BED` | Parent action 8. |
| `29:9C60` | `62 9C` | `29` | `29:9C62` | `29:9BED` | Parent action $0C. |
| `29:9AE2` | `E7 9E` | `29` | `29:9EE7` | `29:9ADD` | Separate parent role 2. |
| `29:9AE4` | `81 9F` | `29` | `29:9F81` | `29:9ADD` | Separate parent role 4. |
| `29:9AEB` | `F3 9A` | `29` | `29:9AF3` | `29:9AE8` | Body state 0. |
| `29:9AEF` | `7F 9D` | `29` | `29:9D7F` | `29:9AE8` | Body state 4. |
| `29:9AF1` | `43 9E` | `29` | `29:9E43` | `29:9AE8` | Body state 6. |
| `80:CED0` | `7C D1` | `80` | `80:D17C` | `80:CECF` | Nonzero selects the restricted scan. |
| `80:CED5` | `5A D1` | `80` | `80:D15A` | `80:CED4` | Update occupied projectile slots. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Cache previous integer coordinates and dispatch. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Negative occupancy can update without position caching. |
| `80:D194` | `59 D8 00` | encoded | `00:D859` | `80:D193` | No motion or contact here. |
| `80:FB57` | `BC A1 29` | encoded | `29:A1BC` | `80:FB56` | JSL operand BC A1 29 reaches bank $29, in M8 X8. |
| `80:FE09` | `DB 9A 29` | encoded | `29:9ADB` | `80:FE08` | JSL to the Serges role selector. |
| `29:9D36` | `86 A2` | `29` | `29:A286` | `29:9D35` | Set up the parent control cursor. |
| `29:9D39` | `BA BC 04` | encoded | `04:BCBA` | `29:9D38` | Initialize and run the action that emits $26. |
| `29:9D73` | `86 A2` | `29` | `29:A286` | `29:9D72` | Initialize and run the action that emits $26. |
| `29:9D76` | `19 D9 00` | encoded | `00:D919` | `29:9D75` | Integrate the parent. |
| `29:9D7A` | `DF A0` | `29` | `29:A0DF` | `29:9D79` | Advance cadence and change the angle on wrap. |
| `29:9D7D` | `78 A1` | `29` | `29:A178` | `29:9D7C` | Tail jump to the conditional producer, which returns to the body caller. |
| `29:A156` | `9B E3 08` | encoded | `08:E39B` | `29:A155` | Shared service returns with byte widths via $08:E3B3. |
| `29:A166` | `03 E3 08` | encoded | `08:E303` | `29:A165` | Cadence tail of the helper entered at $29:A0DF. |
| `29:A18F` | `1C DB 00` | encoded | `00:DB1C` | `29:A18E` | Try the first free projectile slot. M8 X16, Z set on success. |
| `29:A197` | `1E 85 00` | encoded | `00:851E` | `29:A196` | Service call saves the word X on entry and preserves the allocated address for use on return. |
| `29:A1A3` | `C9 E2 08` | encoded | `08:E2C9` | `29:A1A2` | Copy +$11 and +$18. |
| `29:A1B3` | `D4 E2 08` | encoded | `08:E2D4` | `29:A1B2` | Copy integer coordinates using word A and word X. |
| `29:A1C3` | `DE 9E` | `29` | `29:9EDE` | `29:A1C2` | Update +$11 without changing facing. |
| `29:A1F2` | `83 26 7E` | encoded | `7E:2683` | `29:A1F1` | Long call to WRAM with A=$02 and Y=$10. The relocated bridge returns in byte mode. |
| `29:A21D` | `86 A2` | `29` | `29:A286` | `29:A21C` | Initialize sequence $0D via the local wrapper. |
| `29:A225` | `67 DB 00` | encoded | `00:DB67` | `29:A224` | Otherwise release the slot. No countdown determines expiry here. |
| `29:A229` | `AF D9 00` | encoded | `00:D9AF` | `29:A228` | Move before testing contact. |
| `29:A22D` | `52 D7 08` | encoded | `08:D752` | `29:A22C` | Run player or vehicle contact. The return value is ignored. |
| `29:A231` | `8B A2` | `29` | `29:A28B` | `29:A230` | Advance the control cursor even on a hit. |
| `29:A234` | `59 D8 00` | encoded | `00:D859` | `29:A233` | Camera check last. Rejection clears +$0E, deferring release. |
| `29:A287` | `90 C6 08` | encoded | `08:C690` | `29:A286` | The shared PHP/PLP path restores both byte widths. |
| `29:A28C` | `73 C6 08` | encoded | `08:C673` | `29:A28B` | Tick the shared duration once. |
| `29:9C6C` | `42 CB 08` | encoded | `08:CB42` | `29:9C6B` | One parent entry into action $0A. |
| `29:9CF9` | `86 A2` | `29` | `29:A286` | `29:9CF8` | Initial sequence setup. |
| `29:9D02` | `90 A2` | `29` | `29:A290` | `29:9D01` | Install $0A and clear the action step. |
| `29:9D05` | `8B A2` | `29` | `29:A28B` | `29:9D04` | Transition into the projectile action. |
| `08:D76F` | `65 D8 08` | encoded | `08:D865` | `08:D76E` | Test player at $09D8 using the slot descriptor. |
| `08:D775` | `63 D9` | `08` | `08:D963` | `08:D774` | Positive projectile damage takes the player hurt route. |
| `08:D785` | `65 D8 08` | encoded | `08:D865` | `08:D784` | Repeat descriptor overlap against $0CC8. |
| `08:D790` | `72 DA` | `08` | `08:DA72` | `08:D78F` | Nonzero takes the other damage handler. |
| `08:D793` | `28 DA` | `08` | `08:DA28` | `08:D792` | Use $08:DA28. |
| `08:D9BE` | `49 85 00` | encoded | `00:8549` | `08:D9BD` | Positive player damage and body-upgrade conversion. |
| `08:D9CD` | `15 DA` | `08` | `08:DA15` | `08:D9CC` | Armor reduction leaves damage one at one. |
| `04:B811` | `E5 DA 00` | encoded | `00:DAE5` | `04:B810` | Type 3 allocation returns M8 X16. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Invoke the parent dispatcher for occupied records. |
| `08:D9DD` | `49 85 00` | encoded | `00:8549` | `08:D9DC` | Restore the original widths on return. |
| `2F:A174` | `CD BE 2F` | encoded | `2F:BECD` | `08:C6A5` | Three-byte group pointer. $08:C6A5 reads the word, $08:C6AD reads its bank. |
| `08:C6A6` | `00 A0 2F` | encoded | `2F:A000` | `08:C6A5` | Long indexed directory operand. X is three times the group. |
| `08:C6AE` | `02 A0 2F` | encoded | `2F:A002` | `08:C6AD` | Long indexed directory operand. X is three times the group. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CECA

Projectile traversal choice.

```asm
; Source    M   X   Instruction       Interpretation
80:CECA   8   8   LDA $1F26         ; Test $1F26.
80:CECD   8   8   BEQ $80:CED4
80:CECF   8   8   JSR $D17C         ; Nonzero selects the restricted scan.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Ordinary traversal.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A         ; Update occupied projectile slots.
```

### 80:D15A

Eight projectile slots, stride $40.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318
80:D15F  16   8   TCD               ; Set D to each slot, starting at $1318.
80:D160  16   8   SEP #$30          ; Restore byte A and indices before dispatch.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip empty slots.
80:D166   8   8   JSR $D1AA         ; Cache previous integer coordinates and dispatch.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; Switch into the restricted step if the flag changed.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040
80:D174  16   8   CMP #$1518        ; $1518 is the exclusive bound.
80:D177  16   8   BCC $80:D15F
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Restricted scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30          ; SEP #$30 sets byte accumulator and indexes.
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip inactive slots.
80:D188   8   8   BPL $80:D18F      ; Positive occupancy bypasses logic.
80:D18A   8   8   JSR $D1B4         ; Negative occupancy can update without position caching.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Restricted positive slot.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Only an existing high bit of +$0E permits a camera call.
80:D193   8   8   JSL $00D859       ; No motion or contact here.
```

### 80:D197

Select next traversal mode.

```asm
; Source    M   X   Instruction       Interpretation
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Switch back to the ordinary step when the flag clears.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040
80:D1A2  16   8   CMP #$1518        ; Advance by $40 with the same bound.
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Cache coordinates and select the local projectile ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Previous integer X to +$22.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Previous integer Y to +$24.
80:D1B4  16   8   SEP #$20          ; Restricted entry. SEP #$20 preserves the byte index width set by the scan.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear only bit 7 of +$0E before logic.
80:D1BA   8   8   LDA $0A           ; ID $26 gives X=$4C.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; JMP by the word in program bank $80, retaining the original JSR return.
```

### 80:FB56

Projectile bridge, also visible at bank-$00 LoROM alias.

```asm
; Source    M   X   Instruction       Interpretation
80:FB56   8   8   JSL $29A1BC       ; JSL operand BC A1 29 reaches bank $29, in M8 X8.
80:FB5A   8   8   RTS               ; RTS to the scan after the controller's long return.
```

### 80:D211

Parent actor dispatch in the distinct $0D18 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22
80:D217  16   8   LDA $08
80:D219  16   8   STA $24
80:D21B  16   8   SEP #$20          ; Restore byte A for dispatch.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E
80:D221   8   8   LDA $0A           ; ID $56 doubles to offset $AC.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Select a word at $80:FB8E + $AC.
```

### 80:FE08

Parent actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE08   8   8   JSL $299ADB       ; JSL to the Serges role selector.
80:FE0C   8   8   RTS
```

### 29:9ADB

Actor role.

```asm
; Source    M   X   Instruction       Interpretation
29:9ADB   8   8   LDX $0B           ; Use +$0B as an unscaled word offset.
29:9ADD   8   8   JMP ($9AE0,X)     ; Role zero selects the boss body.
```

### 29:9AE6

Serges body state.

```asm
; Source    M   X   Instruction       Interpretation
29:9AE6   8   8   LDX $01
29:9AE8   8   8   JMP ($9AEB,X)     ; State two enters the action table caller.
```

### 29:9BE5

Body action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:9BE5   8   8   LDA $7F837E
29:9BE9   8   8   STA $11           ; Set +$11 from long WRAM before dispatch.
29:9BEB   8   8   LDX $02
29:9BED   8   8   JSR ($9C54,X)     ; JSR through +$02. Action $0A selects $29:9D25.
```

### 29:9D25

Initialize and run the action that emits $26.

```asm
; Source    M   X   Instruction       Interpretation
29:9D25   8   8   LDX $03
29:9D27   8   8   BNE $29:9D60      ; Nonzero +$03 skips initialization.
29:9D29   8   8   INC $03
29:9D2B   8   8   LDA #$01
29:9D2D   8   8   TSB $37
29:9D2F   8   8   LDA #$97
29:9D31   8   8   STA $16
29:9D33   8   8   LDA #$00
29:9D35   8   8   JSR $A286         ; Set up the parent control cursor.
29:9D38   8   8   JSL $04BCBA
29:9D3C   8   8   STZ $3A           ; Reset the cadence counter.
29:9D3E   8   8   LDA #$1E
29:9D40   8   8   STA $33           ; Delay 30 parent action calls.
29:9D42   8   8   REP #$20
29:9D44  16   8   STZ $3B           ; Zero the word-angle seed.
29:9D46  16   8   LDA #$0100
29:9D49  16   8   BIT $33           ; Word BIT takes V from bit 6 of +$34.
29:9D4B  16   8   BVS $29:9D50
29:9D4D  16   8   LDA #$FF00
29:9D50  16   8   STA $1A           ; Store signed horizontal velocity.
29:9D52  16   8   LDA #$0480
29:9D55  16   8   STA $1C
29:9D57  16   8   LDA #$0018
29:9D5A  16   8   STA $1E           ; Write the acceleration word.
29:9D5C  16   8   SEP #$20
29:9D5E   8   8   STZ $2B
29:9D60   8   8   STZ $30
29:9D62   8   8   LDA $2B
29:9D64   8   8   BIT #$04
29:9D66   8   8   BEQ $29:9D75      ; If bit 2 is clear, retain the current action.
29:9D68   8   8   STZ $02           ; Otherwise clear action and step. This call still reaches the emission test.
29:9D6A   8   8   STZ $03
29:9D6C   8   8   LDA #$7C
29:9D6E   8   8   STA $16
29:9D70   8   8   LDA #$02
29:9D72   8   8   JSR $A286
29:9D75   8   8   JSL $00D919       ; Integrate the parent.
29:9D79   8   8   JSR $A0DF         ; Advance cadence and change the angle on wrap.
29:9D7C   8   8   JMP $A178         ; Tail jump to the conditional producer, which returns to the body caller.
```

### 29:A150

Cadence tail of the helper entered at $29:A0DF.

```asm
; Source    M   X   Instruction       Interpretation
29:A150   8   8   LDA $3A
29:A152   8   8   CLC
29:A153   8   8   ADC #$19
29:A155   8   8   JSL $08E39B       ; Shared service returns with byte widths via $08:E3B3.
29:A159   8   8   INC $3A           ; Increment +$3A.
29:A15B   8   8   LDA $3A
29:A15D   8   8   CMP #$03
29:A15F   8   8   BNE $29:A177      ; Return early unless the new count is three.
29:A161   8   8   STZ $3A           ; Reset to zero before the emission test.
29:A163   8   8   LDX #$40
29:A165   8   8   JSL $08E303
29:A169   8   8   REP #$21
29:A16B  16   8   LDA $3B
29:A16D  16   8   ADC #$FFE0        ; Subtract $20 modulo 512.
29:A170  16   8   AND #$01FF
29:A173  16   8   STA $3B           ; Save the new word angle.
29:A175  16   8   SEP #$20
29:A177   8   8   RTS
```

### 29:A178

Delay, cadence and height gates.

```asm
; Source    M   X   Instruction       Interpretation
29:A178   8   8   LDA $33
29:A17A   8   8   BNE $29:A1B9      ; A nonzero counter takes the decrement and return path. The transition to zero cannot emit.
29:A17C   8   8   LDA $3A
29:A17E   8   8   BNE $29:A1B8      ; Only the reset phase can continue.
29:A180   8   8   REP #$21
29:A182  16   8   LDA $1E60
29:A185  16   8   ADC #$0060
29:A188  16   8   CMP $08           ; Compare cameraY + $60 with the parent's integer Y as unsigned words.
29:A18A  16   8   SEP #$20
29:A18C   8   8   BCC $29:A1B8      ; Skip if parent Y is greater. Equality passes.
29:A18E   8   8   JSL $00DB1C       ; Try the first free projectile slot. M8 X16, Z set on success.
```

### 29:A192

Emit one projectile if space exists.

```asm
; Source    M   X   Instruction       Interpretation
29:A192   8  16   BNE $29:A1B6      ; Failure skips every write. No separate queued retry.
29:A194   8  16   LDA #$76
29:A196   8  16   JSL $00851E       ; Service call saves the word X on entry and preserves the allocated address for use on return.
29:A19A   8  16   INC $0000,X       ; Increment the empty slot's live byte.
29:A19D   8  16   LDA #$26
29:A19F   8  16   STA $000A,X       ; Install local ID $26.
29:A1A2   8  16   JSL $08E2C9       ; Copy +$11 and +$18.
29:A1A6   8  16   LDA $34
29:A1A8   8  16   STA $0034,X       ; Copy +$34 to preserve the direction test.
29:A1AB   8  16   REP #$20
29:A1AD  16  16   LDA $3B
29:A1AF  16  16   STA $0035,X       ; Copy parent word +$3B into child +$35.
29:A1B2  16  16   JSL $08E2D4       ; Copy integer coordinates using word A and word X.
```

### 29:A1B6

Producer return.

```asm
; Source    M   X   Instruction       Interpretation
29:A1B6  16  16   SEP #$30          ; Restore both byte widths. Failure arrives M8 X16 and success M16 X16.
29:A1B8   8   8   RTS               ; Earlier skips arrive here in M8 X8.
```

### 29:A1B9

Delay path.

```asm
; Source    M   X   Instruction       Interpretation
29:A1B9   8   8   DEC $33           ; Subtract one and return without attempting allocation.
29:A1BB   8   8   RTS
```

### 00:DB1C

Allocate an eight-entry projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Test +$00 and +$01 as a word.
00:DB24  16  16   BEQ $00:DAFF      ; First zero word uses the shared success return.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; $1318 to $14D8 inclusive, $40 apart.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Full pool returns one with Z clear.
00:DB35   8  16   RTL
```

### 00:DAFF

Successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z, restore byte A, keep word X.
00:DB01   8  16   RTL
```

### 08:E2C9

Copy control bytes.

```asm
; Source    M   X   Instruction       Interpretation
08:E2C9   8  16   LDA $11
08:E2CB   8  16   STA $0011,X       ; Pass parent's +$11.
08:E2CE   8  16   LDA $18
08:E2D0   8  16   STA $0018,X       ; Pass +$18.
08:E2D3   8  16   RTL
```

### 08:E2D4

Copy integer origin.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Store X integer word, leaving fractional +$04 alone.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Store Y integer word, leaving fractional +$07 alone.
08:E2DE  16  16   RTL
```

### 29:A1BC

Initialize projectile on the first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
29:A1BC   8   8   LDX $01
29:A1BE   8   8   BNE $29:A220      ; Any nonzero +$01 takes the active path.
29:A1C0   8   8   INC $01           ; Set state to one.
29:A1C2   8   8   JSR $9EDE         ; Update +$11 without changing facing.
29:A1C5   8   8   LDA #$06
29:A1C7   8   8   STA $12           ; Queue selector six.
29:A1C9   8   8   STZ $30           ; Reset +$30.
29:A1CB   8   8   LDA #$01
29:A1CD   8   8   STA $26           ; Damage one.
29:A1CF   8   8   STA $27           ; Enable the contact gate with +$27 = 1.
29:A1D1   8   8   REP #$21
29:A1D3  16   8   LDA $35
29:A1D5  16   8   CLC
29:A1D6  16   8   ADC #$FF80
29:A1D9  16   8   AND #$01FF        ; Command input = (copied angle - $80) & $01FF.
29:A1DC  16   8   STA $7F80         ; Write the input word.
29:A1DF  16   8   LDA #$0600
29:A1E2  16   8   STA $7F83         ; Write magnitude $0600.
29:A1E5  16   8   SEP #$20
29:A1E7   8   8   STZ $7F82         ; Clear both third bytes.
29:A1EA   8   8   STZ $7F85
29:A1ED   8   8   LDA #$02
29:A1EF   8   8   LDY #$10
29:A1F1   8   8   JSL $7E2683       ; Long call to WRAM with A=$02 and Y=$10. The relocated bridge returns in byte mode.
```

### 29:9EDE

Attribute mask shared by parent and projectile code.

```asm
; Source    M   X   Instruction       Interpretation
29:9EDE   8   8   LDA $11
29:9EE0   8   8   AND #$F1          ; Keep bit 0 and the upper nibble.
29:9EE2   8   8   ORA #$0A
29:9EE4   8   8   STA $11           ; Replace bits 1..3 with $0A.
29:9EE6   8   8   RTS
```

### 29:A1F5

Use low result words and initialize the clock.

```asm
; Source    M   X   Instruction       Interpretation
29:A1F5   8   8   REP #$20
29:A1F7  16   8   LDA $7F86         ; Read the first result word.
29:A1FA  16   8   BIT $33           ; BIT spans +$33..34. V is bit 6 of the copied +$34.
29:A1FC  16   8   BVS $29:A202      ; Keep the first result when bit 6 is set. If clear, negate it.
29:A1FE  16   8   EOR #$FFFF
29:A201  16   8   INC A
29:A202  16   8   STA $1A           ; Install vx.
29:A204  16   8   LDA $7F89
29:A207  16   8   EOR #$FFFF
29:A20A  16   8   INC A
29:A20B  16   8   STA $1C           ; Install the negation of the second component as vy.
29:A20D  16   8   LDA #$D8E9
29:A210  16   8   STA $20           ; Set descriptor $D8E9 in the normal $06 data bank.
29:A212  16   8   SEP #$20
29:A214   8   8   LDA #$7C
29:A216   8   8   STA $16           ; Group $7C.
29:A218   8   8   STA $0E           ; Initial +$0E is $7C, allowing the first active check without a prior camera submission.
29:A21A   8   8   LDA #$0D
29:A21C   8   8   JSR $A286         ; Initialize sequence $0D via the local wrapper.
29:A21F   8   8   RTL               ; Return before movement and camera checking.
```

### 29:A220

Active lifetime check after dispatcher reset.

```asm
; Source    M   X   Instruction       Interpretation
29:A220   8   8   LDA $0E
29:A222   8   8   BNE $29:A228      ; Continue if any remaining bit of +$0E is nonzero.
29:A224   8   8   JML $00DB67       ; Otherwise release the slot. No countdown determines expiry here.
```

### 29:A228

Ordered active update.

```asm
; Source    M   X   Instruction       Interpretation
29:A228   8   8   JSL $00D9AF       ; Move before testing contact.
29:A22C   8   8   JSL $08D752       ; Run player or vehicle contact. The return value is ignored.
29:A230   8   8   JSR $A28B         ; Advance the control cursor even on a hit.
29:A233   8   8   JML $00D859       ; Camera check last. Rejection clears +$0E, deferring release.
```

### 29:A286

Local control initializer.

```asm
; Source    M   X   Instruction       Interpretation
29:A286   8   8   JSL $08C690       ; The shared PHP/PLP path restores both byte widths.
29:A28A   8   8   RTS
```

### 29:A28B

Local control advance.

```asm
; Source    M   X   Instruction       Interpretation
29:A28B   8   8   JSL $08C673       ; Tick the shared duration once.
29:A28F   8   8   RTS
```

### 00:DB67

Release a $40-byte record.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear the occupancy and state pair.
00:DB6B  16   8   STZ $02           ; Clear +$02..03 and +$0E..0F.
00:DB6D  16   8   STZ $0E
00:DB6F  16   8   STZ $2C           ; Clear +$2C..2D. The fractional bytes survive these writes.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

### 29:9C69

One parent entry into action $0A.

```asm
; Source    M   X   Instruction       Interpretation
29:9C69   8   8   LDX #$02
29:9C6B   8   8   JSL $08CB42
29:9C6F   8   8   AND #$03
29:9C71   8   8   BNE $29:9C75      ; If the low two random bits are nonzero retain action 2.
29:9C73   8   8   LDX #$0A          ; Otherwise choose $0A.
29:9C75   8   8   STX $02
29:9C77   8   8   STZ $03           ; Reset the action step, so delay and cadence will initialize.
29:9C79   8   8   LDA #$01
29:9C7B   8   8   TRB $37
29:9C7D   8   8   RTS
```

### 29:9CEC

Alternative parent action six.

```asm
; Source    M   X   Instruction       Interpretation
29:9CEC   8   8   LDX $03
29:9CEE   8   8   BNE $29:9CFB      ; Nonzero step tests the sequence marker.
29:9CF0   8   8   INC $03
29:9CF2   8   8   LDA #$01
29:9CF4   8   8   TSB $37
29:9CF6   8   8   LDA #$05
29:9CF8   8   8   JMP $A286         ; Initial sequence setup.
```

### 29:9CFB

Transition into the projectile action.

```asm
; Source    M   X   Instruction       Interpretation
29:9CFB   8   8   LDA $0F
29:9CFD   8   8   BPL $29:9D04      ; A negative +$0F marks the transition.
29:9CFF   8   8   LDA #$0A
29:9D01   8   8   JSR $A290         ; Install $0A and clear the action step.
29:9D04   8   8   JMP $A28B
```

### 29:A290

Set action and reset action step.

```asm
; Source    M   X   Instruction       Interpretation
29:A290   8   8   STA $02           ; Copy A into +$02.
29:A292   8   8   STZ $03           ; Clear +$03.
29:A294   8   8   RTS
```

### 04:BCBA

Parent samples direction at action entry.

```asm
; Source    M   X   Instruction       Interpretation
04:BCBA   8   8   LDA #$40
04:BCBC   8   8   TRB $34           ; Clear bit 6 of +$34.
04:BCBE   8   8   REP #$20
04:BCC0  16   8   LDX #$00
04:BCC2  16   8   LDA $09DD
04:BCC5  16   8   CMP $05
04:BCC7  16   8   BCC $04:BCCB      ; If player X is below parent X leave it clear.
04:BCC9  16   8   LDX #$40          ; Otherwise set the bit, including equality.
04:BCCB  16   8   SEP #$20
04:BCCD   8   8   TXA
04:BCCE   8   8   TSB $34           ; Commit the sampled value.
04:BCD0   8   8   RTL
```

### 00:CE41

Startup copy establishing the executable WRAM bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:CE41   8   8   REP #$10
00:CE43   8  16   LDX #$014E        ; Copy $014F bytes in descending index order.
00:CE46   8  16   LDA $00CCF2,X     ; Source $00:CCF2 plus X.
00:CE4A   8  16   STA $7E2680,X     ; Destination $7E:2680 plus X. Offset three is $7E:2683.
00:CE4E   8  16   DEX
00:CE4F   8  16   BPL $00:CE46
00:CE51   8  16   SEP #$10
00:CE53   8   8   RTL
```

### 00:CCF5

ROM source of the branch at WRAM $7E:2683.

Executed from `7E:2683` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CCF5  7E:2683   8   8   BRL $00:CD47      ; BRL targets copied $7E:26D5. The listing shows ROM alias $00:CD47.
```

### 00:CD47

ROM source of the relocated Cx4 command bridge.

Executed from `7E:26D5` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
00:CD47  7E:26D5   8   8   PHA               ; Called from the projectile with byte A=$02 and Y=$10.
00:CD48  7E:26D6   8   8   LDA $007F5E
00:CD4C  7E:26DA   8   8   AND #$40
00:CD4E  7E:26DC   8   8   BNE $00:CD48      ; Wait while status bit 6 is high.
00:CD50  7E:26DE   8   8   PLA
00:CD51  7E:26DF   8   8   STA $007F4D       ; Write the saved input and clear the next byte.
00:CD55  7E:26E3   8   8   LDA #$00
00:CD57  7E:26E5   8   8   STA $007F4E
00:CD5B  7E:26E9   8   8   LDA $0000C3
00:CD5F  7E:26ED   8   8   AND #$01
00:CD61  7E:26EF   8   8   STA $004200       ; Temporarily restrict $4200 to saved bit 0.
00:CD65  7E:26F3   8   8   TYA
00:CD66  7E:26F4   8   8   STA $007F4F       ; Write the command from Y.
00:CD6A  7E:26F8   8   8   LDA $007F5E
00:CD6E  7E:26FC   8   8   AND #$40
00:CD70  7E:26FE   8   8   BNE $00:CD6A      ; Wait until busy clears.
00:CD72  7E:2700   8   8   LDA $0000C3
00:CD76  7E:2704   8   8   STA $4200         ; Restore $4200 from $C3.
00:CD79  7E:2707   8   8   RTL               ; No width change in this helper.
```

### 00:D9AF

Velocity integration entry.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Save incoming M8 X8 flags.
```

### 00:D9B0

Add signed X and subtract signed Y fixed-point velocities across three-byte coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0   8   8   REP #$21
00:D9B2  16   8   LDA $04           ; Read the fractional and low integer bytes of X as one word.
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Store their sum with +$1A.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B           ; Select $00 or $FF extension while preserving carry.
00:D9BE   8   8   BPL $00:D9C1
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Update X high including the carry.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract +$1C from the low word of Y.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D           ; Select sign extension for Y without altering borrow.
00:D9D5   8   8   BPL $00:D9DA
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Finish the high byte of Y.
00:D9E1   8   8   PLP               ; Restore entry flags.
```

### 00:D9E2

Motion return.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; The callers here entered M8 X8.
```

### 08:D752

Contact eligibility and player route.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10          ; Widen X and Y, preserving byte A.
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; Skip disabled objects.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795      ; Require a nonzero admission marker.
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795      ; Global contact suppression bypasses both routes.
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777      ; Try the alternate receiver when either player gate is nonzero.
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; Test player at $09D8 using the slot descriptor.
08:D772   8  16   BCC $08:D795      ; Carry clear means no overlap.
08:D774   8  16   JMP $D963         ; Positive projectile damage takes the player hurt route.
```

### 08:D777

Alternate contact route.

```asm
; Source    M   X   Instruction       Interpretation
08:D777   8  16   LDA $0CC8
08:D77A   8  16   BEQ $08:D795      ; Require an active $0CC8 record.
08:D77C   8  16   LDA $0CF8
08:D77F   8  16   BNE $08:D795      ; Require zero cooldown at $0CF8.
08:D781   8  16   LDX #$0CC8
08:D784   8  16   JSL $08D865       ; Repeat descriptor overlap against $0CC8.
08:D788   8  16   BCC $08:D795
08:D78A   8  16   LDA $0CD2
08:D78D   8  16   BEQ $08:D792      ; Receiver type zero uses the route with directional feedback.
08:D78F   8  16   JMP $DA72         ; Nonzero takes the other damage handler.
```

### 08:D792

Alternate type zero.

```asm
; Source    M   X   Instruction       Interpretation
08:D792   8  16   JMP $DA28         ; Use $08:DA28.
```

### 08:D795

No contact.

```asm
; Source    M   X   Instruction       Interpretation
08:D795   8  16   SEP #$10          ; Restore byte indices and return zero.
08:D797   8   8   LDA #$00
08:D799   8   8   RTL
```

### 08:D7D0

Contact disabled.

```asm
; Source    M   X   Instruction       Interpretation
08:D7D0   8  16   SEP #$30          ; Restore M8 X8 and return zero.
08:D7D2   8   8   LDA #$00
08:D7D4   8   8   RTL
```

### 08:D963

Positive player damage and body-upgrade conversion.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26
08:D965   8  16   BEQ $08:D95E      ; Zero skips damage. The initialized $26 projectile passes with one.
08:D967   8  16   BMI $08:D95E
08:D969   8  16   INC $0A08
08:D96C   8  16   INC $0A62         ; Start the player contact guard.
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D
08:D979   8  16   LDA $26
08:D97B   8  16   STA $0000         ; Save the damage of one.
08:D97E   8  16   STZ $0001
08:D981   8  16   LDA $1FD0
08:D984   8  16   BIT #$04
08:D986   8  16   BEQ $08:D9CF      ; Without bit 2 bypass meter conversion and reduction.
08:D988   8  16   REP #$20
08:D98A  16  16   TDC
08:D98B  16  16   CMP #$1318
08:D98E  16  16   BCC $08:D9CA      ; Projectile D meets the lower bound.
08:D990  16  16   LDA $1FCA
08:D993  16  16   AND #$3FFF
08:D996  16  16   CMP #$1C00
08:D999  16  16   BCS $08:D9CA      ; Already full skips conversion.
08:D99B  16  16   INC $0001
08:D99E  16  16   LDA $0A
08:D9A0  16  16   AND #$00FF
08:D9A3  16  16   ASL A
08:D9A4  16  16   TAY               ; Word index $4C for ID $26.
08:D9A5  16  16   LDA $1FCA
08:D9A8  16  16   AND #$3FFF
08:D9AB  16  16   CLC
08:D9AC  16  16   ADC $B0E6,Y       ; The $06:B132 entry contributes $0080 to the masked meter.
08:D9AF  16  16   CMP #$1C00
08:D9B2  16  16   BCC $08:D9C4      ; Saturate at $1C00.
08:D9B4  16  16   DEC $0001
08:D9B7  16  16   DEC $0001
08:D9BA  16  16   LDA #$0018
08:D9BD  16  16   JSL $008549
08:D9C1  16  16   LDA #$1C00
08:D9C4  16  16   ORA #$C000
08:D9C7  16  16   STA $1FCA         ; Save with both upper bits set.
08:D9CA  16  16   SEP #$20
08:D9CC   8  16   JSR $DA15         ; Armor reduction leaves damage one at one.
```

### 08:DA15

Armor reduction.

```asm
; Source    M   X   Instruction       Interpretation
08:DA15   8  16   LDA $0000
08:DA18   8  16   DEC A
08:DA19   8  16   CMP #$01
08:DA1B   8  16   BCS $08:DA1F
08:DA1D   8  16   LDA #$01          ; Keep at least one on this positive input.
08:DA1F   8  16   CMP #$05
08:DA21   8  16   BCC $08:DA24
08:DA23   8  16   DEC A
08:DA24   8  16   STA $0000         ; Save reduced damage.
08:DA27   8  16   RTS
```

### 08:D9E0

Player HP subtraction and accepted-contact exit.

```asm
; Source    M   X   Instruction       Interpretation
08:D9E0   8  16   LDA $09FF
08:D9E3   8  16   AND #$7F
08:D9E5   8  16   SEC
08:D9E6   8  16   SBC $0000         ; Subtract damage from seven-bit health.
08:D9E9   8  16   STA $09FF
08:D9EC   8  16   BEQ $08:D9F0
08:D9EE   8  16   BPL $08:D9FD
08:D9F0   8  16   STZ $09FF         ; Clamp depletion to zero.
08:D9F3   8  16   LDA #$8C
08:D9F5   8  16   STA $0A7B
08:D9F8   8  16   LDA #$80
08:D9FA   8  16   TRB $0A7D
08:D9FD   8  16   LDA #$80
08:D9FF   8  16   TSB $09FF         ; Set the health high bit.
08:DA02   8  16   LDA #$00
08:DA04   8  16   LDY $05
08:DA06   8  16   CPY $09DD
08:DA09   8  16   BCC $08:DA0D
08:DA0B   8  16   LDA #$40
08:DA0D   8  16   STA $0A41
08:DA10   8  16   SEP #$10          ; Restore X8. A returns one.
08:DA12   8   8   LDA #$01
08:DA14   8   8   RTL
```

### 08:DA6A

Alternate type zero positive-contact exit.

```asm
; Source    M   X   Instruction       Interpretation
08:DA6A   8  16   SEP #$10          ; Return with byte indices.
08:DA6C   8   8   LDA #$01
08:DA6E   8   8   RTL
```

### 08:DA93

Alternate nonzero positive-contact exit.

```asm
; Source    M   X   Instruction       Interpretation
08:DA93   8  16   SEP #$10          ; Return with byte indices.
08:DA95   8   8   LDA #$01
08:DA97   8   8   RTL
```

### 00:D859

Check the integer origin against the camera in unsigned 16-bit arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; Reject when (X - cameraX + 32) modulo 65536 is at least 320.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Accept if (Y - cameraY + 16) modulo 65536 is below 256.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Clear +$0E on rejection.
00:D87D   8   8   RTL               ; Return in byte mode.
```

### 00:D87E

Mark accepted records and dispatch the output path.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Install $81 into +$0E.
00:D884   8   8   SEP #$30
00:D886   8   8   LDX $12           ; Use +$12 as an unscaled offset. Negative values map to $0A.
00:D888   8   8   BPL $00:D88C
00:D88A   8   8   LDX #$0A
00:D88C   8   8   JMP ($D88F,X)     ; Bank-$00 output selector.
```

### 00:D8EF

Queue offset six.

```asm
; Source    M   X   Instruction       Interpretation
00:D8EF   8   8   LDA $00EC
00:D8F2   8   8   CMP #$20
00:D8F4   8   8   BCS $00:D903      ; At 32 entries, leave +$0E set but skip the append.
00:D8F6   8   8   ASL A
00:D8F7   8   8   TAX
00:D8F8   8   8   REP #$20
00:D8FA  16   8   TDC
00:D8FB  16   8   STA $0800,X       ; Store D in the word list at $0800.
00:D8FE  16   8   SEP #$20
00:D900   8   8   INC $00EC         ; Advance count only on insertion.
00:D903   8   8   RTL
```

### 08:C673

Common control advance.

```asm
; Source    M   X   Instruction       Interpretation
08:C673   8   8   PHP
08:C674   8   8   PHB
08:C675   8   8   SEP #$30
08:C677   8   8   DEC $13           ; Decrement duration once.
08:C679   8   8   BNE $08:C6D8      ; Nonzero bypasses record loading.
08:C67B   8   8   LDA #$2F
08:C67D   8   8   PHA
08:C67E   8   8   PLB
08:C67F   8   8   REP #$21
08:C681  16   8   LDA $14
08:C683  16   8   ADC #$0003        ; Move ahead three bytes.
08:C686  16   8   LDY $0F
08:C688  16   8   BPL $08:C6C1      ; Clear sign flag selects that record.
08:C68A  16   8   STA $14
08:C68C  16   8   ADC ($14)         ; Otherwise add the displacement with carry from cursor addition.
08:C68E  16   8   BRA $08:C6C1      ; Enter the common loader.
```

### 08:C690

Initialize the shared control cursor using a byte group and sequence.

```asm
; Source    M   X   Instruction       Interpretation
08:C690   8   8   PHP
08:C691   8   8   PHB
08:C692   8   8   REP #$30
08:C694  16  16   STA $000E         ; Save the sequence, masking off the hidden accumulator byte on reload.
08:C697  16  16   LDA $16
08:C699  16  16   AND #$00FF
08:C69C  16  16   STA $000C         ; Save the zero-extended group.
08:C69F  16  16   ASL A
08:C6A0  16  16   CLC
08:C6A1  16  16   ADC $000C
08:C6A4  16  16   TAX               ; X = 3 * group.
08:C6A5  16  16   LDA $2FA000,X     ; Read the low word of a 24-bit directory entry.
08:C6A9  16  16   STA $14
08:C6AB  16  16   SEP #$20
08:C6AD   8  16   LDA $2FA002,X     ; Load the bank from the third byte.
08:C6B1   8  16   PHA
08:C6B2   8  16   PLB
08:C6B3   8  16   REP #$20
08:C6B5  16  16   LDA $000E
08:C6B8  16  16   AND #$00FF
08:C6BB  16  16   ASL A             ; Double the low sequence byte. The shift clears carry.
08:C6BC  16  16   TAY
08:C6BD  16  16   LDA ($14),Y       ; Group $7C uses $2F:BECD. Sequence $0D adds displacement $00F9 to that base.
08:C6BF  16  16   ADC $14           ; Add the group base to form the first control record address.
```

### 08:C6C1

Load the timing record and leave the caller's status intact.

```asm
; Source    M   X   Instruction       Interpretation
08:C6C1  16  16   STA $14           ; Save the selected record offset. Initialization enters with X16. Shared updates may have X8.
08:C6C3  16  16   SEP #$30
08:C6C5   8   8   LDA ($14)
08:C6C7   8   8   STA $13           ; Load the byte timer.
08:C6C9   8   8   LDY #$01
08:C6CB   8   8   LDA ($14),Y
08:C6CD   8   8   STA $0F           ; Cache flags including the sign bit for relative continuation.
08:C6CF   8   8   INY
08:C6D0   8   8   LDA ($14),Y
08:C6D2   8   8   STA $17
08:C6D4   8   8   LDA #$80
08:C6D6   8   8   TSB $17           ; Set bit 7 on the third byte.
08:C6D8   8   8   PLB               ; Restore the caller DB.
08:C6D9   8   8   PLP               ; Restore caller M/X.
```

### 08:C6DA

Shared cursor return.

```asm
; Source    M   X   Instruction       Interpretation
08:C6DA   8   8   RTL               ; Both widths byte for the documented caller.
```

### 04:B804

Roaming actor selected Serges.

```asm
; Source    M   X   Instruction       Interpretation
04:B804   8   8   LDA #$56
04:B806   8   8   STA $0000         ; Write type 3 ID $56 into the allocation scratch.
04:B809   8   8   BRA $04:B810      ; Continue with shared actor admission.
```

### 04:B810

Request the actor record.

```asm
; Source    M   X   Instruction       Interpretation
04:B810   8   8   JSL $00DAE5       ; Type 3 allocation returns M8 X16.
```

### 04:B814

Install the body using role zero.

```asm
; Source    M   X   Instruction       Interpretation
04:B814   8  16   BNE $04:B828      ; Allocation failure leaves the selector available to try again.
04:B816   8  16   INC $0000,X
04:B819   8  16   LDA $0000
04:B81C   8  16   STA $000A,X       ; Write ID $56.
04:B81F   8  16   STZ $000B,X       ; Set the role to zero.
04:B822   8  16   STX $38           ; Remember the actor slot in the selector's +$38.
04:B824   8  16   LDA #$08
04:B826   8  16   STA $01
04:B828   8  16   SEP #$10          ; Restore X8.
04:B82A   8   8   RTL
```

### 80:D1C1

Ordinary actor pool entry.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; Actor records start at $0D18.
80:D1C6  16   8   TCD
80:D1C7  16   8   SEP #$30          ; Use byte widths before dispatch.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0
80:D1CD   8   8   JSR $D211         ; Invoke the parent dispatcher for occupied records.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8        ; Advance by $40 below $10D8.
80:D1DE  16   8   BCC $80:D1C6
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 08:D9CF

Select the next control path.

```asm
; Source    M   X   Instruction       Interpretation
08:D9CF   8  16   LDA $0001
08:D9D2   8  16   BMI $08:D9E0      ; A negative conversion flag bypasses the service.
08:D9D4   8  16   BEQ $08:D9DA      ; Zero selects the alternative argument.
08:D9D6   8  16   LDA #$0E
08:D9D8   8  16   BRA $08:D9DC
```

### 08:D9DA

Common control call before HP subtraction.

```asm
; Source    M   X   Instruction       Interpretation
08:D9DA   8  16   LDA #$0D
08:D9DC   8  16   JSL $008549       ; Restore the original widths on return.
```

### 08:DA28

Alternate receiver type zero.

```asm
; Source    M   X   Instruction       Interpretation
08:DA28   8  16   LDA $26
08:DA2A   8  16   BMI $08:DA6F      ; The child's positive damage passes.
08:DA2C   8  16   INC $0CF8         ; Start receiver cooldown.
08:DA2F   8  16   LDA #$79
08:DA31   8  16   STA $0CEE
08:DA34   8  16   LDA #$00
08:DA36   8  16   LDY $05
08:DA38   8  16   CPY $0CCD         ; Compare X with the receiver for directional feedback.
08:DA3B   8  16   BCC $08:DA3F
08:DA3D   8  16   LDA #$40
08:DA3F   8  16   STA $0CFB
08:DA42   8  16   LDA $26
08:DA44   8  16   CMP #$08
08:DA46   8  16   BCC $08:DA4A
08:DA48   8  16   LDA #$07
08:DA4A   8  16   BIT $0CFB
08:DA4D   8  16   BVC $08:DA52
08:DA4F   8  16   EOR #$FF
08:DA51   8  16   INC A
08:DA52   8  16   STA $0D07         ; Store the signed feedback byte.
08:DA55   8  16   LDA $0CEF
08:DA58   8  16   AND #$7F
08:DA5A   8  16   SEC
08:DA5B   8  16   SBC $26           ; Subtract one from masked health.
08:DA5D   8  16   STA $0CEF
08:DA60   8  16   BPL $08:DA65
08:DA62   8  16   STZ $0CEF
08:DA65   8  16   LDA #$80          ; Mark health updated.
08:DA67   8  16   TSB $0CEF
```

### 08:DA72

Alternate receiver nonzero.

```asm
; Source    M   X   Instruction       Interpretation
08:DA72   8  16   LDA $26
08:DA74   8  16   BMI $08:DA98
08:DA76   8  16   INC $0CF8         ; Start receiver cooldown.
08:DA79   8  16   LDA #$79
08:DA7B   8  16   STA $0CEE
08:DA7E   8  16   LDA $0CEF
08:DA81   8  16   AND #$7F
08:DA83   8  16   SEC
08:DA84   8  16   SBC $26           ; Subtract one from masked health.
08:DA86   8  16   STA $0CEF
08:DA89   8  16   BPL $08:DA8E
08:DA8B   8  16   STZ $0CEF
08:DA8E   8  16   LDA #$80          ; Mark the health update.
08:DA90   8  16   TSB $0CEF
```

## Sources

- `docs/parity/native-code/x2/x2-fortress-boss.md`
- `docs/parity/native-code/x2/x2-service-08d865.md`
- `docs/parity/native-code/x2/x2-body-giga-crush.md`
- `docs/parity/native-code/x2/x2-actor-chop-register.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveBladeControl.cs`
- `XSharpShared/Engine/Players/X2/X2GigaCrushData.g.cs`
- `XSharp/Engine/Entities/SnesObjectPoolController.cs`

## Open questions

- The $FA37 pool has no direct placement family. No type 3 $56 row was found in the supplied streams. Seven type 3 $36 rows with parameter zero in stages 1, 2, 4, 5, 6, 7 and 8 feed the roaming selection system. Only a successful Serges selection and actor allocation can reach this producer by that route.
- The first possible attempt on continuing call 33 would sample angle $00A0 and submit $0020 after subtracting $80. Actual opportunities depend on the parent's motion, transitions, camera height and slot pressure. The isolated $29:A150 cadence tail was reviewed without interpreting the preceding output operations.
- The copied WRAM command interface and the CPU sign logic are verified. Cx4 numeric rounding and any stale position fractions on slot reuse were not measured. A hit does not trigger direct retirement in this handler. Queue saturation and camera rejection should be tested independently.
- XSharp's X2BossesModule does not register $36 or $56. No named Serges controller was located in the surveyed gameplay source. IX2ProjectileSlotSource exposes an eight-slot interface, and the managed charge entry at $26 matches $0080. OverdriveBladeControl is a different projectile and only a comparison for admission ordering. The HunterBaseStudio Mmx2Profile search exposed no matching Serges symbol.
