# X3 — X3 pause slot refresh and character page handoff

All four bank $00 callers reach $00CD6E with D=$1ED8 and M8 X8. Three JMPs reuse the return address from $00C5D8. The active JSR returns to $00C6D9 before mapped input processing. PHP and PHD save status and direct page. PLD and PLP restore both, including incoming carry, before RTS. A, X and Y are scratch. No caller uses a scalar result. The four complete little-endian operands resolve within the caller program bank. Bank $80 mirrors this code. No relocated copy is needed. Absolute control tables assume DBR $06 from $008036. Seven $20-byte effect records are backed up and their +$01 latches reset. The service visits at most six. For character 0 the armor mask selects up to three optional records and a mandatory base. Character 2 uses one base. Both then visit $1898 and $18B8. The common $1898 script advances once per call even during opening. The $18B8 setup has no local latch increment. XSharp deliberately disables Zero selection. X3PauseMenuController tests Start first and X3PauseMenuRaster requests the armor mask from its view. The ROM processes the page request before Start and uses $1898 base plus two for switching, then selects the base again. A simultaneous $1010 in ordinary equipment state therefore reaches the slide in this path. A direct call to X3PauseMenuController.Update with cursor zero closes from that state. This comparison excludes host interception.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect slot | +$01 | 1 | Zero requests setup. Body and shared page set this to 1. The final slot checks it without incrementing. | `00:CE08`, `00:CE33`, `00:CE54`, `00:CE61`, `00:CE9B` |
| Effect slot | +$05 | 2 | Integer X 208, 68 or 156. Separate low and high writes on the first two paths. | `00:CE37`, `00:CE3D`, `00:CE8F`, `00:CE95`, `00:CE23` |
| Effect slot | +$08 | 2 | Integer Y 49, 56 or 47. | `00:CE39`, `00:CE41`, `00:CE91`, `00:CE99`, `00:CE28` |
| Effect slot | +$0B | 1 | Body table index or character-page script base. The values belong to different slots. | `00:CD89`, `00:CD9B`, `00:CDAD`, `00:CDBB`, `00:CDC8`, `00:CDFF`, `00:CE43`, `00:CE9D`, `00:CA21`, `00:CA53` |
| Effect slot | +$11 | 1 | Flags $22 on body, $24 on page, $20 on final record. | `00:CE4C`, `00:CE87`, `00:CE0E` |
| Effect slot | +$12 | 1 | Submission queue selector zero on every initialization. | `00:CE4E`, `00:CE89`, `00:CE10` |
| Effect slot | +$16 | 1 | Script family fetched once per body or page initialization. Final record uses $11. | `00:CE48`, `00:CE6D`, `00:CE16` |
| Effect slot | +$18 | 1 | Attribute byte $B0, $80 or 0. | `00:CE52`, `00:CE8D`, `00:CE12` |
| Low RAM | $0A8E | 1 | Character selector. 0 takes the X path, 2 the Zero path. | `00:CD72`, `00:C67F`, `00:CBD3`, `00:CA07` |
| Low RAM | $1FD1 | 1 | Low nibble is the armor mask. Bits 3, 2 and 1 gate optional records. Bit 0 selects the base. Bits 0 and 2 combine for mode 2. | `00:CD82`, `00:CD94`, `00:CDA6`, `00:CDB6`, `00:CDDA` |
| Menu at $1ED8 | +$39 | 1 | Absolute $1F11 is the secondary mode 0, 2 or 4. It selects a byte family and a word parameter with different indexing. | `00:CDD1`, `00:CE65`, `00:CE71`, `00:CBE6`, `00:CBEF`, `00:CBF8`, `00:C9F6` |
| Menu at $1ED8 | +$01 | 1 | Phase 0 opens, 2 accepts input and 4 closes. This is distinct from the per-effect initialization latch. | `00:C5D6`, `00:C6B7`, `00:C70D`, `00:CA7C`, `00:CB3C` |
| Menu at $1ED8 | +$02 | 1 | Even opening or active state controlling word dispatch. | `00:C5E6`, `00:C6A3`, `00:C6C0`, `00:C6C7`, `00:C710`, `00:C744`, `00:C759`, `00:C9B5`, `00:C9DB`, `00:CA12`, `00:CA5A`, `00:CB3E` |
| Menu at $1ED8 | +$03 | 1 | Step within a state. | `00:C6B9`, `00:C73C`, `00:C746`, `00:C75B`, `00:C9B7`, `00:C9DB`, `00:CB40` |
| Menu at $1ED8 | +$05 | 2 | Saved camera X. | `00:C604`, `00:CAF7` |
| Menu at $1ED8 | +$08 | 2 | Saved camera Y. | `00:C609`, `00:CAFF` |
| Menu at $1ED8 | +$27 | 1 | Stage exit marker incremented only on allowed exit. | `00:C5FF`, `00:C6F8`, `00:CAD9`, `00:CB35` |
| Menu at $1ED8 | +$34 | 1 | Nonzero suppresses normal Start handling. | `00:C655`, `00:C6C9`, `00:C6DC`, `00:C740`, `00:C755`, `00:C9B9`, `00:C9E2` |
| Menu at $1ED8 | +$37 | 2 | Previous state and step saved for the return slide. | `00:C73A`, `00:C73E`, `00:C6CD`, `00:C9DB`, `00:C9B1`, `00:C9CC` |
| Menu at $1ED8 | +$3D | 1 | Special page countdown initialized to 60. | `00:C6D1`, `00:CA2E`, `00:CA4C`, `00:CA61` |
| Low RAM | $0A12 | 2 | Little-endian mapped button edges. $0010 opens page, $0020 returns and $1000 is Start. | `00:C731`, `00:C74E`, `00:C6E0`, `00:C9EF` |
| Low RAM | $1F5D | 1 | Bit 6 requests the special opening route. Bit 7 selects mode 4. | `00:C6BB`, `00:CBCE`, `00:CB6E` |
| Low RAM | $1818 | 224 | Seven $20-byte records saved before resetting the latch at offset 1 of each. $18D8 is outside the six-slot refresh. | `00:C670`, `00:C679`, `00:C68C`, `00:C68F`, `00:C692`, `00:C695`, `00:C698`, `00:C69B`, `00:C69E`, `00:CB4E`, `00:CB54` |
| WRAM | $7FC840 | 224 | Pause backup of $1818 through $18F7. | `00:C673`, `00:C676`, `00:C679`, `00:CB4B`, `00:CB54` |
| Low RAM | $1FAE | 1 | Stage number gates exit and indexes the inventory mapping. | `00:CEF4`, `00:CBBD` |
| Low RAM | $1FAF | 1 | Stage 5 variant 4 blocks exit. | `00:CF01` |
| Menu at $1ED8 | +$0A | 1 | Equipment selection, cleared at character switch. | `00:C651`, `00:CA6D` |
| Low RAM | $1FFF | 1 | Bit 1 toggled by the final switch countdown. Distinct from live selector $0A8E. | `00:CA65`, `00:CA6A` |
| Low RAM | $09DA | 1 | Player state gates the page and later receives $76. | `00:CBB2`, `00:CA71` |
| Low RAM | $00B5 | 2 | Signed horizontal scroll from 0 to minus 115, three pixels per update. | `00:C9A1`, `00:C9C0`, `00:C9D0`, `00:C9E9` |
| Low RAM | $1F5E | 1 | Bit 6 set for both manual and automatic transition. | `00:CA04`, `00:CA34` |
| Low RAM | $00E9 | 1 | Queue-zero count in records. At 32 no additional address is written. | `02:D68F`, `02:D6A0` |
| Low RAM | $0740 | 64 | Queue of 32 little-endian direct-page addresses indexed by twice the count. | `02:D69B` |
| Effect slot | +$0E | 1 | Zero when rejected by camera bounds. In bounds sets $81 even when queue zero is full. | `02:D658`, `02:D65F` |
| Low RAM | $1FE1 | 1 | Bit 0 rejects mode 0 after the character test. | `00:CBDA`, `00:CBDD` |
| Low RAM | $1FB2 | 1 | Bit 6 rejects mode 0 at the last test. | `00:CBE1`, `00:CBE4` |
| Low RAM | $1FBC,X | 1 | Inventory byte at index from the DBR-relative stage table $BCBA. Bit 6 authorizes stage exit. | `00:CF08`, `00:CF0C`, `00:CF0F` |
| Low RAM | $1E5D | 2 | Camera X cleared for the menu and restored on close. | `00:C601`, `00:C60B`, `00:CAF9`, `02:D63B` |
| Low RAM | $1E60 | 2 | Camera Y cleared for the menu and restored on close. | `00:C606`, `00:C60E`, `00:CB01`, `02:D64A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CD78` | `7C CD` | `00` | `00:CD7C` | `00:CD75` | Character 0. |
| `00:CD7A` | `C2 CD` | `00` | `00:CDC2` | `00:CD75` | Character 2. |
| `00:C5E0` | `E6 C5` | `00` | `00:C5E6` | `00:C5D8` | Phase 0 opening. |
| `00:C5E2` | `D6 C6` | `00` | `00:C6D6` | `00:C5D8` | Phase 2 active. |
| `00:C5E4` | `D1 CA` | `00` | `00:CAD1` | `00:C5D8` | Phase 4 closing. |
| `00:C5EB` | `EF C5` | `00` | `00:C5EF` | `00:C5E8` | Opening state 0. |
| `00:C5ED` | `A8 C6` | `00` | `00:C6A8` | `00:C5E8` | Opening state 2. |
| `00:C6A6` | `6E CD` | `00` | `00:CD6E` | `00:C6A5` | First opening tail. |
| `00:C6C3` | `6E CD` | `00` | `00:CD6E` | `00:C6C2` | Normal activation tail. |
| `00:C6D4` | `6E CD` | `00` | `00:CD6E` | `00:C6D3` | Special activation tail. |
| `00:C6D7` | `6E CD` | `00` | `00:CD6E` | `00:C6D6` | Active refresh returns to $00C6D9. |
| `00:C715` | `5E C7` | `00` | `00:C75E` | `00:C712` | State 0 equipment. |
| `00:C717` | `30 C8` | `00` | `00:C830` | `00:C712` | State 2 tank. |
| `00:C719` | `3F C9` | `00` | `00:C93F` | `00:C712` | State 4 exit. |
| `00:C71B` | `96 C9` | `00` | `00:C996` | `00:C712` | State 6 slide out. |
| `00:C71D` | `EF C9` | `00` | `00:C9EF` | `00:C712` | State 8 page input. |
| `00:C71F` | `3F CA` | `00` | `00:CA3F` | `00:C712` | State $0A wait. |
| `00:C721` | `61 CA` | `00` | `00:CA61` | `00:C712` | State $0C countdown. |
| `00:C723` | `C6 C9` | `00` | `00:C9C6` | `00:C712` | State $0E slide back. |
| `00:C725` | `2E CA` | `00` | `00:CA2E` | `00:C712` | State $10 automatic start. |
| `00:C727` | `3F CA` | `00` | `00:CA3F` | `00:C712` | State $12 shares the wait. |
| `00:C729` | `61 CA` | `00` | `00:CA61` | `00:C712` | State $14 shares the countdown. |
| `02:D66C` | `8F D6` | `02` | `02:D68F` | `02:D669` | Selector zero used by all newly initialized menu records. |
| `00:CD8C` | `33 CE` | `00` | `00:CE33` | `00:CD8B` | Initialize or submit. |
| `00:CD9E` | `33 CE` | `00` | `00:CE33` | `00:CD9D` | Initialize or submit. |
| `00:CDB0` | `33 CE` | `00` | `00:CE33` | `00:CDAF` | Initialize or submit. |
| `00:CDBE` | `33 CE` | `00` | `00:CE33` | `00:CDBD` | Initialize or submit. |
| `00:CDCB` | `33 CE` | `00` | `00:CE33` | `00:CDCA` | Initialize or submit. |
| `00:CE02` | `61 CE` | `00` | `00:CE61` | `00:CE01` | Refresh $1898. Normal in-bounds submission returns M8 X8. |
| `00:CE1B` | `67 B9 04` | encoded | `04:B967` | `00:CE1A` | Start script zero. This path never increments +$01. |
| `00:CE2D` | `36 D6 02` | encoded | `02:D636` | `00:CE2C` | Submit once. |
| `00:CE59` | `67 B9 04` | encoded | `04:B967` | `00:CE58` | Start script $50 once. |
| `00:CE5D` | `36 D6 02` | encoded | `02:D636` | `00:CE5C` | Submit without an explicit animation step. |
| `00:CE80` | `4A 80 01` | encoded | `01:804A` | `00:CE7F` | Call with M16 X16. PHP and PLP restore widths. |
| `00:CEA0` | `67 B9 04` | encoded | `04:B967` | `00:CE9F` | Start once with M8 X16. |
| `00:CEA4` | `4A B9 04` | encoded | `04:B94A` | `00:CEA3` | Advance on both paths, first entry X16 or warm X8. |
| `00:CEA8` | `36 D6 02` | encoded | `02:D636` | `00:CEA7` | The script service preserves status. First entry has X16, later visits X8. In bounds $02D661 narrows both. |
| `00:C5DE` | `59 DD` | `00` | `00:DD59` | `00:C5DD` | Continue shared work. JMP operand size is independent of restored widths. |
| `00:C634` | `92 CF` | `00` | `00:CF92` | `00:C633` | Back up menu work areas. |
| `00:C637` | `EA CF` | `00` | `00:CFEA` | `00:C636` | Save control fields. |
| `00:C64C` | `7B CB` | `00` | `00:CB7B` | `00:C64B` | Prepare menu including $1F11. |
| `00:C65C` | `1D CF` | `00` | `00:CF1D` | `00:C65B` | Prime both scratch areas. |
| `00:C65F` | `2E CF` | `00` | `00:CF2E` | `00:C65E` | Start alternating updates. |
| `00:C689` | `2F 87 00` | encoded | `00:872F` | `00:C688` | Queue setup. |
| `00:C6B2` | `25 86` | `00` | `00:8625` | `00:C6B1` | Fade using X 1 and Y 2. |
| `00:C6DA` | `2B C7` | `00` | `00:C72B` | `00:C6D9` | Page transition has first opportunity. |
| `00:C6F4` | `F4 CE` | `00` | `00:CEF4` | `00:C6F3` | Test exit. |
| `00:C6FD` | `2B 80 01` | encoded | `01:802B` | `00:C6FC` | Request confirmation cue. |
| `00:C708` | `6E 81` | `00` | `00:816E` | `00:C707` | Wait with parameter 60. |
| `00:CF17` | `2B 80 01` | encoded | `01:802B` | `00:CF16` | Request denial cue. |
| `00:CBFE` | `7A B4` | `00` | `00:B47A` | `00:CBFD` | Continue opening with the selected parameter. |
| `00:C99D` | `A9 CA` | `00` | `00:CAA9` | `00:C99C` | Prepare current selection. |
| `00:C9C4` | `2E CF` | `00` | `00:CF2E` | `00:C9C3` | Tail with word A. |
| `00:C9E0` | `81 CA` | `00` | `00:CA81` | `00:C9DF` | Apply selection. |
| `00:C9ED` | `2E CF` | `00` | `00:CF2E` | `00:C9EC` | Tail with word A. |
| `00:C9FF` | `2B 80 01` | encoded | `01:802B` | `00:C9FE` | Request confirmation cue. |
| `00:CA0F` | `7B E9 00` | encoded | `00:E97B` | `00:CA0E` | Issue character-specific request. |
| `00:CA27` | `67 B9 04` | encoded | `04:B967` | `00:CA26` | Select transition script. |
| `00:CA2C` | `2E CF` | `00` | `00:CF2E` | `00:CA2B` | Common tail. |
| `00:CA3A` | `7B E9 00` | encoded | `00:E97B` | `00:CA39` | Issue automatic request. |
| `00:CA56` | `67 B9 04` | encoded | `04:B967` | `00:CA55` | Restore base script without adding two. |
| `00:CA5F` | `2E CF` | `00` | `00:CF2E` | `00:CA5E` | Shared page tail. |
| `00:CA7F` | `2E CF` | `00` | `00:CF2E` | `00:CA7E` | Shared page tail. |
| `00:CAD6` | `6D 85 00` | encoded | `00:856D` | `00:CAD5` | Start closing work. |
| `00:CAE3` | `41 86` | `00` | `00:8641` | `00:CAE2` | Stage exit fade with direct page zero. |
| `00:CAF2` | `47 86` | `00` | `00:8647` | `00:CAF1` | Call ordinary fade. |
| `00:CB29` | `88 CC` | `00` | `00:CC88` | `00:CB28` | Restore menu context. |
| `00:CB43` | `CB CF` | `00` | `00:CFCB` | `00:CB42` | Restore saved work areas. |
| `00:CB46` | `A5 D0` | `00` | `00:D0A5` | `00:CB45` | Restore control fields. |
| `00:CB65` | `32 D6` | `00` | `00:D632` | `00:CB64` | Process return state. |
| `00:CB77` | `59 DD` | `00` | `00:DD59` | `00:CB76` | Call shared continuation with D zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CD6E

Save caller context and select character.

```asm
; Source    M   X   Instruction       Interpretation
00:CD6E   8   8   PHP               ; Preserve all status bits including carry.
00:CD6F   8   8   PHD               ; Save menu D.
00:CD70   8   8   SEP #$30          ; Force byte registers.
00:CD72   8   8   LDX $0A8E         ; Use the character byte without scaling.
00:CD75   8   8   JMP ($CD78,X)     ; Two program-bank words indexed by 0 or 2.
```

### 00:CD7C

Character 0 slot selection.

```asm
; Source    M   X   Instruction       Interpretation
00:CD7C   8   8   PEA $1818         ; Push first effect slot address.
00:CD7F   8   8   PLD               ; Make it the direct page.
00:CD80   8   8   LDX #$04
00:CD82   8   8   LDA $1FD1
00:CD85   8   8   AND #$08
00:CD87   8   8   BEQ $00:CD8E      ; Bit 3 clear skips $1818.
00:CD89   8   8   STX $0B           ; Record selector 4.
00:CD8B   8   8   JSR $CE33         ; Initialize or submit.
00:CD8E   8   8   PEA $1838         ; Second slot.
00:CD91   8   8   PLD
00:CD92   8   8   LDX #$03
00:CD94   8   8   LDA $1FD1
00:CD97   8   8   AND #$04
00:CD99   8   8   BEQ $00:CDA0      ; Bit 2 clear skips $1838.
00:CD9B   8   8   STX $0B           ; Selector 3.
00:CD9D   8   8   JSR $CE33         ; Initialize or submit.
00:CDA0   8   8   PEA $1858         ; Third slot.
00:CDA3   8   8   PLD
00:CDA4   8   8   LDX #$02
00:CDA6   8   8   LDA $1FD1
00:CDA9   8   8   AND #$02
00:CDAB   8   8   BEQ $00:CDB2      ; Bit 1 clear skips $1858.
00:CDAD   8   8   STX $0B           ; Selector 2.
00:CDAF   8   8   JSR $CE33         ; Initialize or submit.
00:CDB2   8   8   PEA $1878         ; Always visit $1878.
00:CDB5   8   8   PLD
00:CDB6   8   8   LDA $1FD1
00:CDB9   8   8   AND #$01          ; Use bit 0 as selector 0 or 1.
00:CDBB   8   8   STA $0B
00:CDBD   8   8   JSR $CE33         ; Initialize or submit.
00:CDC0   8   8   BRA $00:CDCD      ; Join shared slots.
```

### 00:CDC2

Character 2 and shared mode check.

```asm
; Source    M   X   Instruction       Interpretation
00:CDC2   8   8   PEA $1878         ; Direct page $1878.
00:CDC5   8   8   PLD
00:CDC6   8   8   LDA #$05
00:CDC8   8   8   STA $0B           ; Use selector 5.
00:CDCA   8   8   JSR $CE33         ; Initialize or submit.
00:CDCD   8   8   PEA $1898         ; Both paths set D to $1898.
00:CDD0   8   8   PLD
00:CDD1   8   8   LDA $1F11         ; Read menu +$39 by absolute address.
00:CDD4   8   8   BEQ $00:CDFB      ; Mode 0 forces base 0.
00:CDD6   8   8   CMP #$04
00:CDD8   8   8   BEQ $00:CDFB      ; Mode 4 also forces 0.
00:CDDA   8   8   LDA $1FD1
00:CDDD   8   8   AND #$05          ; Mode 2 only uses armor bits 0 and 2.
00:CDDF   8   8   CMP #$05
00:CDE1   8   8   BEQ $00:CDF7      ; Both bits select 12.
00:CDE3   8   8   CMP #$01
00:CDE5   8   8   BEQ $00:CDEF      ; Bit 0 alone selects 4.
00:CDE7   8   8   CMP #$04
00:CDE9   8   8   BEQ $00:CDF3      ; Bit 2 alone selects 8.
00:CDEB   8   8   LDA #$00
00:CDED   8   8   BRA $00:CDFF      ; Neither selects 0.
```

### 00:CDEF

Armor bit 0.

```asm
; Source    M   X   Instruction       Interpretation
00:CDEF   8   8   LDA #$04          ; Base 4.
00:CDF1   8   8   BRA $00:CDFF
```

### 00:CDF3

Armor bit 2.

```asm
; Source    M   X   Instruction       Interpretation
00:CDF3   8   8   LDA #$08          ; Base 8.
00:CDF5   8   8   BRA $00:CDFF
```

### 00:CDF7

Both armor bits.

```asm
; Source    M   X   Instruction       Interpretation
00:CDF7   8   8   LDA #$0C          ; Base 12.
00:CDF9   8   8   BRA $00:CDFF
```

### 00:CDFB

Fixed base.

```asm
; Source    M   X   Instruction       Interpretation
00:CDFB   8   8   LDA #$00          ; Zero for modes 0 and 4.
00:CDFD   8   8   BRA $00:CDFF      ; Zero-displacement branch enters the store.
```

### 00:CDFF

Shared slot.

```asm
; Source    M   X   Instruction       Interpretation
00:CDFF   8   8   STA $0B           ; Write base each visit, including warm ones.
00:CE01   8   8   JSR $CE61         ; Refresh $1898. Normal in-bounds submission returns M8 X8.
```

### 00:CE04

Final slot.

```asm
; Source    M   X   Instruction       Interpretation
00:CE04   8   8   PEA $18B8         ; Set D to $18B8.
00:CE07   8   8   PLD
00:CE08   8   8   LDA $01
00:CE0A   8   8   BNE $00:CE2C      ; Skip setup if +$01 is already nonzero.
00:CE0C   8   8   LDA #$20
00:CE0E   8   8   STA $11           ; Flags $20.
00:CE10   8   8   STZ $12           ; Queue zero.
00:CE12   8   8   STZ $18           ; Clear attribute byte.
00:CE14   8   8   LDA #$11
00:CE16   8   8   STA $16           ; Select $11.
00:CE18   8   8   LDA #$00
00:CE1A   8   8   JSL $04B967       ; Start script zero. This path never increments +$01.
00:CE1E   8   8   REP #$20
00:CE20  16   8   LDA #$009C
00:CE23  16   8   STA $05           ; Integer X 156.
00:CE25  16   8   LDA #$002F
00:CE28  16   8   STA $08           ; Integer Y 47.
00:CE2A  16   8   SEP #$20
00:CE2C   8   8   JSL $02D636       ; Submit once.
```

### 00:CE30

Restore service context.

```asm
; Source    M   X   Instruction       Interpretation
00:CE30   8   8   PLD               ; Restore D before status so PLD flags cannot escape.
00:CE31   8   8   PLP               ; Restore widths and original N, V, Z and C.
```

### 00:CE32

Return with caller widths.

```asm
; Source    M   X   Instruction       Interpretation
00:CE32   8   8   RTS               ; Active call resumes at $00C6D9. Tail callers return to $00C5DB.
```

### 00:CE33

Mandatory and optional body slots.

```asm
; Source    M   X   Instruction       Interpretation
00:CE33   8   8   LDA $01
00:CE35   8   8   BNE $00:CE5C      ; Warm slot skips setup and script selection.
00:CE37   8   8   STZ $06           ; Clear high coordinate bytes.
00:CE39   8   8   STZ $09
00:CE3B   8   8   LDA #$D0
00:CE3D   8   8   STA $05           ; Integer X 208.
00:CE3F   8   8   LDA #$31
00:CE41   8   8   STA $08           ; Integer Y 49.
00:CE43   8   8   LDX $0B           ; Selector 0 through 5.
00:CE45   8   8   LDA $9F59,X       ; One byte per selector at $06:9F59.
00:CE48   8   8   STA $16           ; Cache family.
00:CE4A   8   8   LDA #$22
00:CE4C   8   8   STA $11           ; Flags $22.
00:CE4E   8   8   STZ $12           ; Queue zero.
00:CE50   8   8   LDA #$B0
00:CE52   8   8   STA $18           ; Attribute $B0.
00:CE54   8   8   INC $01           ; Mark initialized.
00:CE56   8   8   LDA #$50
00:CE58   8   8   JSL $04B967       ; Start script $50 once.
00:CE5C   8   8   JSL $02D636       ; Submit without an explicit animation step.
00:CE60   8   8   RTS
```

### 00:CE61

Shared character-page slot setup.

```asm
; Source    M   X   Instruction       Interpretation
00:CE61   8   8   LDA $01
00:CE63   8   8   BNE $00:CEA3      ; Warm path goes straight to update with X8.
00:CE65   8   8   LDA $1F11
00:CE68   8   8   LSR A             ; Divide even mode by two.
00:CE69   8   8   TAY
00:CE6A   8   8   LDA $9F91,Y       ; Byte table $06:9F91 indexed 0, 1 or 2.
00:CE6D   8   8   STA $16           ; Cache family.
00:CE6F   8   8   REP #$30          ; Widen A and indexes.
00:CE71  16  16   LDA $1F11
00:CE74  16  16   AND #$00FF        ; Keep mode byte as raw word-table offset.
00:CE77  16  16   TAY
00:CE78  16  16   LDA $9F94,Y       ; Read matching word at $06:9F94.
00:CE7B  16  16   TAY
00:CE7C  16  16   LDX #$0020        ; Request index $20.
00:CE7F  16  16   JSL $01804A       ; Call with M16 X16. PHP and PLP restore widths.
00:CE83  16  16   SEP #$20          ; Only A narrows.
00:CE85   8  16   LDA #$24
00:CE87   8  16   STA $11           ; Flags $24.
00:CE89   8  16   STZ $12           ; Queue zero.
00:CE8B   8  16   LDA #$80
00:CE8D   8  16   STA $18           ; Attribute $80.
00:CE8F   8  16   STZ $06           ; Clear high coordinate bytes.
00:CE91   8  16   STZ $09
00:CE93   8  16   LDA #$44
00:CE95   8  16   STA $05           ; Integer X 68.
00:CE97   8  16   LDA #$38
00:CE99   8  16   STA $08           ; Integer Y 56.
00:CE9B   8  16   INC $01           ; Set initialization latch.
00:CE9D   8  16   LDA $0B           ; Use selected base.
00:CE9F   8  16   JSL $04B967       ; Start once with M8 X16.
00:CEA3   8  16   JSL $04B94A       ; Advance on both paths, first entry X16 or warm X8.
```

### 00:CEA7

Shared character-page slot submission.

```asm
; Source    M   X   Instruction       Interpretation
00:CEA7   8  16   JSL $02D636       ; The script service preserves status. First entry has X16, later visits X8. In bounds $02D661 narrows both.
```

### 00:CEAB

Shared slot return.

```asm
; Source    M   X   Instruction       Interpretation
00:CEAB   8   8   RTS               ; Return to $00CE04 after normal submission.
```

### 00:C5CE

Pause wrapper. Initial save opcodes accept either width.

```asm
; Source    M   X   Instruction       Interpretation
00:C5CE   8   8   PHP               ; Save outer status.
00:C5CF   8   8   PHD               ; Save outer D.
00:C5D0   8   8   SEP #$30          ; Establish M8 X8 regardless of incoming widths.
00:C5D2   8   8   PEA $1ED8         ; Push $1ED8.
00:C5D5   8   8   PLD               ; Select menu direct page.
00:C5D6   8   8   LDX $01           ; Read even phase.
00:C5D8   8   8   JSR ($C5E0,X)     ; Push one return address for the selected phase.
00:C5DB   8   8   PLD               ; Restore outer D.
00:C5DC   8   8   PLP               ; Restore outer status.
```

### 00:C5DD

Outer continuation.

```asm
; Source    M   X   Instruction       Interpretation
00:C5DD   8   8   JMP $DD59         ; Continue shared work. JMP operand size is independent of restored widths.
```

### 00:C5E6

Opening dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:C5E6   8   8   LDX $02           ; State offsets 0 and 2.
00:C5E8   8   8   JMP ($C5EB,X)     ; Jump without another return address.
```

### 00:C5EF

Opening setup and slot backup.

```asm
; Source    M   X   Instruction       Interpretation
00:C5EF   8   8   REP #$30          ; Word A and indexes.
00:C5F1  16  16   PHB
00:C5F2  16  16   LDX #$0300
00:C5F5  16  16   LDY #$BC00
00:C5F8  16  16   LDA #$01FF
00:C5FB  16  16   MVN $00,$7F
00:C5FE  16  16   PLB
00:C5FF  16  16   STZ $27           ; Reset the two-byte exit field.
00:C601  16  16   LDA $1E5D
00:C604  16  16   STA $05           ; Save camera X.
00:C606  16  16   LDA $1E60
00:C609  16  16   STA $08           ; Save camera Y.
00:C60B  16  16   STZ $1E5D         ; Zero both camera coordinates for menu records.
00:C60E  16  16   STZ $1E60
00:C611  16  16   LDA $00BF
00:C614  16  16   STA $30
00:C616  16  16   LDA $00BD
00:C619  16  16   STA $32
00:C61B  16  16   STZ $00B5
00:C61E  16  16   STZ $00B9
00:C621  16  16   STZ $00B7
00:C624  16  16   STZ $00BB
00:C627  16  16   SEP #$30          ; Restore byte widths.
00:C629   8   8   LDA $00C1
00:C62C   8   8   STA $3C
00:C62E   8   8   LDA $00CE
00:C631   8   8   STA $3E
00:C633   8   8   JSR $CF92         ; Back up menu work areas.
00:C636   8   8   JSR $CFEA         ; Save control fields.
00:C639   8   8   LDA $1F22
00:C63C   8   8   STA $3A
00:C63E   8   8   LDA #$04
00:C640   8   8   STA $1F22
00:C643   8   8   STA $1F23
00:C646   8   8   LDA #$06
00:C648   8   8   STA $1F21
00:C64B   8   8   JSR $CB7B         ; Prepare menu including $1F11.
00:C64E   8   8   LDA $0A0B
00:C651   8   8   STA $0A           ; Save selected weapon.
00:C653   8   8   STA $35
00:C655   8   8   STZ $34           ; Clear transition gate.
00:C657   8   8   STZ $38
00:C659   8   8   STZ $2E
00:C65B   8   8   JSR $CF1D         ; Prime both scratch areas.
00:C65E   8   8   JSR $CF2E         ; Start alternating updates.
00:C661   8   8   REP #$30          ; Widen for transfers.
00:C663  16  16   PHB
00:C664  16  16   LDX #$9F74
00:C667  16  16   LDY #$08D1
00:C66A  16  16   LDA #$0006
00:C66D  16  16   MVN $06,$00
00:C670  16  16   LDX #$1818        ; Source $00:1818.
00:C673  16  16   LDY #$C840        ; Destination $7F:C840.
00:C676  16  16   LDA #$00DF        ; Count minus one, 224 bytes.
00:C679  16  16   MVN $00,$7F       ; Preserve seven consecutive records.
00:C67C  16  16   PLB               ; Restore DBR.
```

### 00:C67D

First opening tail.

```asm
; Source    M   X   Instruction       Interpretation
00:C67D   8   8   SEP #$30          ; Restore bytes.
00:C67F   8   8   LDA $0A8E
00:C682   8   8   LSR A             ; Halve character offset for a separate byte table.
00:C683   8   8   TAY
00:C684   8   8   LDA $9F8F,Y
00:C687   8   8   TAY
00:C688   8   8   JSL $00872F       ; Queue setup.
00:C68C   8   8   STZ $1819         ; Clear +$01 at seven $20-byte intervals.
00:C68F   8   8   STZ $1839
00:C692   8   8   STZ $1859
00:C695   8   8   STZ $1879
00:C698   8   8   STZ $1899
00:C69B   8   8   STZ $18B9
00:C69E   8   8   STZ $18D9         ; Last latch is $18D9.
00:C6A1   8   8   LDA #$02
00:C6A3   8   8   STA $02           ; Advance opening state to 2.
00:C6A5   8   8   JMP $CD6E         ; Enter refresh without pushing a return address.
```

### 00:C6A8

Second opening tail, ordinary mode.

```asm
; Source    M   X   Instruction       Interpretation
00:C6A8   8   8   PHD               ; Save menu D.
00:C6A9   8   8   PEA $0000
00:C6AC   8   8   PLD               ; Switch to D zero for fade.
00:C6AD   8   8   LDX #$01
00:C6AF   8   8   LDY #$02
00:C6B1   8   8   JSR $8625         ; Fade using X 1 and Y 2.
00:C6B4   8   8   PLD               ; Return to menu D.
00:C6B5   8   8   LDA #$02
00:C6B7   8   8   STA $01           ; Enter active phase 2.
00:C6B9   8   8   STZ $03           ; Reset step.
00:C6BB   8   8   BIT $1F5D
00:C6BE   8   8   BVS $00:C6C5      ; Bit 6 set selects special entry.
00:C6C0   8   8   STZ $02           ; Ordinary state zero.
00:C6C2   8   8   JMP $CD6E         ; Refresh and return directly to the wrapper.
```

### 00:C6C5

Special opening tail.

```asm
; Source    M   X   Instruction       Interpretation
00:C6C5   8   8   LDA #$10
00:C6C7   8   8   STA $02           ; State $10.
00:C6C9   8   8   INC $34           ; Inhibit normal close.
00:C6CB   8   8   LDA #$02
00:C6CD   8   8   STA $38           ; Set saved step 2.
00:C6CF   8   8   LDA #$3C
00:C6D1   8   8   STA $3D           ; Countdown 60.
00:C6D3   8   8   JMP $CD6E         ; Refresh using the same stack as the ordinary path.
```

### 00:C6D6

Active phase.

```asm
; Source    M   X   Instruction       Interpretation
00:C6D6   8   8   JSR $CD6E         ; Refresh before reading mapped buttons.
00:C6D9   8   8   JSR $C72B         ; Page transition has first opportunity.
00:C6DC   8   8   LDA $34
00:C6DE   8   8   BNE $00:C710      ; Transition gate bypasses normal Start.
00:C6E0   8   8   LDA $0A13
00:C6E3   8   8   BIT #$10
00:C6E5   8   8   BEQ $00:C710      ; No Start dispatches current state.
00:C6E7   8   8   LDA $02
00:C6E9   8   8   CMP #$06
00:C6EB   8   8   BPL $00:C710      ; Valid states 6 and above bypass normal close.
00:C6ED   8   8   LDA $02
00:C6EF   8   8   CMP #$04
00:C6F1   8   8   BNE $00:C70B      ; Only state 4 requires exit permission.
00:C6F3   8   8   JSR $CEF4         ; Test exit.
00:C6F6   8   8   BEQ $00:C70F      ; A zero result stays open.
00:C6F8   8   8   INC $27           ; Mark exit.
00:C6FA   8   8   LDA #$1D
00:C6FC   8   8   JSL $01802B       ; Request confirmation cue.
00:C700   8   8   PHD
00:C701   8   8   PEA $0000
00:C704   8   8   PLD
00:C705   8   8   LDA #$3C
00:C707   8   8   JSR $816E         ; Wait with parameter 60.
00:C70A   8   8   PLD               ; Restore menu D.
00:C70B   8   8   LDA #$04
00:C70D   8   8   STA $01           ; Select closing phase 4.
00:C70F   8   8   RTS
```

### 00:C710

Active dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:C710   8   8   LDX $02           ; Read menu state after page handling.
00:C712   8   8   JMP ($C715,X)     ; Eleven program-bank words at two-byte intervals.
```

### 00:C72B

Begin alternate page.

```asm
; Source    M   X   Instruction       Interpretation
00:C72B   8   8   LDA $02
00:C72D   8   8   CMP #$06
00:C72F   8   8   BPL $00:C74A      ; States 6 and up test the other path.
00:C731   8   8   LDA $0A12
00:C734   8   8   BIT #$10          ; Mapped mask $0010.
00:C736   8   8   BEQ $00:C74A      ; Missing bit skips entry.
00:C738   8   8   LDA $02
00:C73A   8   8   STA $37           ; Save state.
00:C73C   8   8   LDA $03
00:C73E   8   8   STA $38           ; Save step alongside it.
00:C740   8   8   INC $34           ; Lock Start.
00:C742   8   8   LDA #$06
00:C744   8   8   STA $02           ; Set state 6.
00:C746   8   8   STZ $03           ; Reset step.
00:C748   8   8   BRA $00:C75D      ; Return.
```

### 00:C74A

Return-page check.

```asm
; Source    M   X   Instruction       Interpretation
00:C74A   8   8   CMP #$08          ; Compare current A with 8. It holds state on the branch from $C72F.
00:C74C   8   8   BNE $00:C75D      ; Other values return.
00:C74E   8   8   LDA $0A12
00:C751   8   8   BIT #$20          ; Mapped mask $0020.
00:C753   8   8   BEQ $00:C75D      ; No request returns.
00:C755   8   8   INC $34           ; Lock Start.
00:C757   8   8   LDA #$0E
00:C759   8   8   STA $02           ; Select state $0E.
00:C75B   8   8   STZ $03           ; Clear step.
00:C75D   8   8   RTS
```

### 00:CEF4

Stage exit check.

```asm
; Source    M   X   Instruction       Interpretation
00:CEF4   8   8   LDX $1FAE
00:CEF7   8   8   BEQ $00:CF14      ; Stage zero denies.
00:CEF9   8   8   CPX #$09
00:CEFB   8   8   BCS $00:CF14      ; Unsigned 9 or greater denies.
00:CEFD   8   8   CPX #$05
00:CEFF   8   8   BNE $00:CF08      ; Only stage 5 checks variant.
00:CF01   8   8   LDA $1FAF
00:CF04   8   8   CMP #$04
00:CF06   8   8   BEQ $00:CF14      ; Variant 4 denies.
00:CF08   8   8   LDA $BCBA,X       ; Map stage to inventory offset.
00:CF0B   8   8   TAX
00:CF0C   8   8   LDA $1FBC,X
00:CF0F   8   8   AND #$40          ; Keep bit 6.
00:CF11   8   8   BEQ $00:CF14      ; Clear denies.
00:CF13   8   8   RTS               ; Return A=$40 and Z clear.
```

### 00:CF14

Denied exit.

```asm
; Source    M   X   Instruction       Interpretation
00:CF14   8   8   LDA #$5A
00:CF16   8   8   JSL $01802B       ; Request denial cue.
00:CF1A   8   8   LDA #$00          ; Set A zero and Z for $00C6F6.
00:CF1C   8   8   RTS
```

### 00:CBB2

Determine menu mode during opening.

```asm
; Source    M   X   Instruction       Interpretation
00:CBB2   8   8   LDA $09DA
00:CBB5   8   8   CMP #$2C
00:CBB7   8   8   BEQ $00:CBF6      ; Player state $2C blocks.
00:CBB9   8   8   CMP #$76
00:CBBB   8   8   BEQ $00:CBF6      ; State $76 also blocks.
00:CBBD   8   8   LDA $1FAE
00:CBC0   8   8   BEQ $00:CBF6      ; Stage 0 blocks.
00:CBC2   8   8   CMP #$09
00:CBC4   8   8   BEQ $00:CBF6      ; Stage 9 blocks.
00:CBC6   8   8   CMP #$0C
00:CBC8   8   8   BEQ $00:CBF6      ; Stage 12 blocks.
00:CBCA   8   8   CMP #$0D
00:CBCC   8   8   BEQ $00:CBF6      ; Stage 13 blocks.
00:CBCE   8   8   BIT $1F5D
00:CBD1   8   8   BMI $00:CBF6      ; $1F5D bit 7 blocks.
00:CBD3   8   8   LDA $0A8E
00:CBD6   8   8   BIT #$02
00:CBD8   8   8   BNE $00:CBED      ; Character bit 1 selects mode 2 after these checks.
00:CBDA   8   8   LDA $1FE1
00:CBDD   8   8   BIT #$01
00:CBDF   8   8   BNE $00:CBF6      ; $1FE1 bit 0 blocks mode 0.
00:CBE1   8   8   BIT $1FB2
00:CBE4   8   8   BVS $00:CBF6      ; $1FB2 bit 6 blocks mode 0.
00:CBE6   8   8   STZ $1F11         ; Otherwise set mode 0.
00:CBE9   8   8   LDY #$94
00:CBEB   8   8   BRA $00:CBFD      ; Join common setup.
```

### 00:CBED

Alternate character allowed.

```asm
; Source    M   X   Instruction       Interpretation
00:CBED   8   8   LDA #$02
00:CBEF   8   8   STA $1F11         ; Set mode 2.
00:CBF2   8   8   LDY #$92
00:CBF4   8   8   BRA $00:CBFD      ; Join common setup.
```

### 00:CBF6

Restricted page.

```asm
; Source    M   X   Instruction       Interpretation
00:CBF6   8   8   LDA #$04
00:CBF8   8   8   STA $1F11         ; Mode 4 blocks character confirmation.
00:CBFB   8   8   LDY #$96
00:CBFD   8   8   JSR $B47A         ; Continue opening with the selected parameter.
```

### 00:C996

Slide to alternate page.

```asm
; Source    M   X   Instruction       Interpretation
00:C996   8   8   LDA $03
00:C998   8   8   BNE $00:C99F      ; Skip one-time setup.
00:C99A   8   8   INC $03
00:C99C   8   8   JSR $CAA9         ; Prepare current selection.
00:C99F   8   8   REP #$20
00:C9A1  16   8   LDA $00B5
00:C9A4  16   8   SEC
00:C9A5  16   8   SBC #$0003        ; Subtract three pixels.
00:C9A8  16   8   CMP #$FF8D
00:C9AB  16   8   BPL $00:C9C0      ; Continue while result is at least minus 115.
00:C9AD  16   8   SEP #$20
00:C9AF   8   8   LDA #$02
00:C9B1   8   8   STA $38           ; Set saved step 2.
00:C9B3   8   8   LDA #$08
00:C9B5   8   8   STA $02           ; At crossing select page state 8.
00:C9B7   8   8   STZ $03
00:C9B9   8   8   STZ $34           ; Unlock normal gate.
00:C9BB   8   8   REP #$20
00:C9BD  16   8   LDA #$FF8D        ; Clamp to minus 115.
00:C9C0  16   8   STA $00B5         ; Store scroll.
00:C9C3  16   8   JMP $CF2E         ; Tail with word A.
```

### 00:C9C6

Return slide.

```asm
; Source    M   X   Instruction       Interpretation
00:C9C6   8   8   LDA $03
00:C9C8   8   8   BNE $00:C9CE      ; Skip one-time setup.
00:C9CA   8   8   INC $03
00:C9CC   8   8   STZ $38           ; Reset saved step.
00:C9CE   8   8   REP #$20
00:C9D0  16   8   LDA $00B5
00:C9D3  16   8   CLC
00:C9D4  16   8   ADC #$0003        ; Add three pixels.
00:C9D7  16   8   BMI $00:C9E9      ; While negative keep sliding.
00:C9D9  16   8   LDA $37
00:C9DB  16   8   STA $02           ; Restore state and step with one word write.
00:C9DD  16   8   SEP #$20
00:C9DF   8   8   JSR $CA81         ; Apply selection.
00:C9E2   8   8   STZ $34           ; Unlock Start.
00:C9E4   8   8   REP #$20
00:C9E6  16   8   LDA #$0000
00:C9E9  16   8   STA $00B5         ; Store scroll.
00:C9EC  16   8   JMP $CF2E         ; Tail with word A.
```

### 00:C9EF

Manual character page.

```asm
; Source    M   X   Instruction       Interpretation
00:C9EF   8   8   LDA $0A13
00:C9F2   8   8   BIT #$10
00:C9F4   8   8   BEQ $00:CA2B      ; Require Start.
00:C9F6   8   8   LDA $39           ; Read $1F11 as menu +$39.
00:C9F8   8   8   CMP #$04
00:C9FA   8   8   BEQ $00:CA2B      ; Mode 4 rejects switch.
00:C9FC   8   8   LDA #$1D
00:C9FE   8   8   JSL $01802B       ; Request confirmation cue.
00:CA02   8   8   LDA #$40
00:CA04   8   8   TSB $1F5E         ; Set transition bit.
00:CA07   8   8   LDA $0A8E
00:CA0A   8   8   LSR A
00:CA0B   8   8   CLC
00:CA0C   8   8   ADC #$2D
00:CA0E   8   8   JSL $00E97B       ; Issue character-specific request.
00:CA12   8   8   INC $02           ; Increment state by two.
00:CA14   8   8   INC $02
00:CA16   8   8   STZ $0A0E         ; Clear both input bytes.
00:CA19   8   8   STZ $0A0F
00:CA1C   8   8   PHD
00:CA1D   8   8   PEA $1898         ; Select page slot directly.
00:CA20   8   8   PLD
00:CA21   8   8   LDA $0B           ; Reload base maintained by $00CDFF.
00:CA23   8   8   CLC
00:CA24   8   8   ADC #$02          ; Add two.
00:CA26   8   8   JSL $04B967       ; Select transition script.
00:CA2A   8   8   PLD               ; Restore menu D.
00:CA2B   8   8   JMP $CF2E         ; Common tail.
```

### 00:CA2E

Special automatic route.

```asm
; Source    M   X   Instruction       Interpretation
00:CA2E   8   8   DEC $3D           ; Decrement the 60-tick countdown.
00:CA30   8   8   BNE $00:CA2B      ; Until zero skip transition.
00:CA32   8   8   LDA #$40
00:CA34   8   8   TSB $1F5E         ; Set transition bit.
00:CA37   8   8   LDA #$2F
00:CA39   8   8   JSL $00E97B       ; Issue automatic request.
00:CA3D   8   8   BRA $00:CA12      ; Reuse the base plus two path.
```

### 00:CA3F

Wait for completion.

```asm
; Source    M   X   Instruction       Interpretation
00:CA3F   8   8   STZ $0A0E
00:CA42   8   8   STZ $0A0F         ; Keep input bytes clear.
00:CA45   8   8   LDA $0060
00:CA48   8   8   BNE $00:CA5E      ; Nonzero delays progress.
00:CA4A   8   8   LDA #$3C
00:CA4C   8   8   STA $3D           ; Reload 60.
00:CA4E   8   8   PHD
00:CA4F   8   8   PEA $1898         ; Set D to $1898.
00:CA52   8   8   PLD
00:CA53   8   8   LDA $0B           ; Read current base.
00:CA55   8   8   JSL $04B967       ; Restore base script without adding two.
00:CA59   8   8   PLD               ; Restore menu D.
00:CA5A   8   8   INC $02           ; Advance state by two.
00:CA5C   8   8   INC $02
00:CA5E   8   8   JMP $CF2E         ; Shared page tail.
```

### 00:CA61

Finish character switch.

```asm
; Source    M   X   Instruction       Interpretation
00:CA61   8   8   DEC $3D           ; Count down.
00:CA63   8   8   BNE $00:CA7E      ; Nonzero waits.
00:CA65   8   8   LDA $1FFF
00:CA68   8   8   EOR #$02          ; Toggle bit 1.
00:CA6A   8   8   STA $1FFF         ; Store pending choice.
00:CA6D   8   8   STZ $0A
00:CA6F   8   8   LDA #$76
00:CA71   8   8   STA $09DA         ; Set player state $76.
00:CA74   8   8   STZ $09DB         ; Reset player step.
00:CA77   8   8   STZ $0A7B
00:CA7A   8   8   LDA #$04
00:CA7C   8   8   STA $01           ; Enter closing phase.
00:CA7E   8   8   JMP $CF2E         ; Shared page tail.
```

### 00:CAD1

Closing entry.

```asm
; Source    M   X   Instruction       Interpretation
00:CAD1   8   8   LDY #$FF
00:CAD3   8   8   LDA #$FE
00:CAD5   8   8   JSL $00856D       ; Start closing work.
00:CAD9   8   8   LDA $27
00:CADB   8   8   BEQ $00:CAE8      ; Zero exit marker selects ordinary fade.
00:CADD   8   8   PHD
00:CADE   8   8   PEA $0000
00:CAE1   8   8   PLD
00:CAE2   8   8   JSR $8641         ; Stage exit fade with direct page zero.
00:CAE5   8   8   PLD
00:CAE6   8   8   BRA $00:CAF5      ; Join camera restore.
```

### 00:CAE8

Ordinary close.

```asm
; Source    M   X   Instruction       Interpretation
00:CAE8   8   8   PHD
00:CAE9   8   8   PEA $0000
00:CAEC   8   8   PLD               ; D zero.
00:CAED   8   8   LDX #$01
00:CAEF   8   8   LDY #$02
00:CAF1   8   8   JSR $8647         ; Call ordinary fade.
00:CAF4   8   8   PLD               ; Restore menu D.
```

### 00:CAF5

Restore gameplay camera and slots.

```asm
; Source    M   X   Instruction       Interpretation
00:CAF5   8   8   REP #$20
00:CAF7  16   8   LDA $05
00:CAF9  16   8   STA $1E5D         ; Restore camera X.
00:CAFC  16   8   STA $00B5
00:CAFF  16   8   LDA $08
00:CB01  16   8   STA $1E60         ; Restore camera Y.
00:CB04  16   8   STA $00B7
00:CB07  16   8   LDA $1E9D
00:CB0A  16   8   STA $00B9
00:CB0D  16   8   LDA $1EA0
00:CB10  16   8   STA $00BB
00:CB13  16   8   SEP #$20
00:CB15   8   8   LDA #$04
00:CB17   8   8   STA $1F22
00:CB1A   8   8   STA $1F23
00:CB1D   8   8   LDA $3A
00:CB1F   8   8   STA $1F22
00:CB22   8   8   STZ $1F23
00:CB25   8   8   STZ $1F21
00:CB28   8   8   JSR $CC88         ; Restore menu context.
00:CB2B   8   8   LDA $3C
00:CB2D   8   8   STA $00C1
00:CB30   8   8   LDA $3E
00:CB32   8   8   STA $00CE
00:CB35   8   8   LDA $27
00:CB37   8   8   ORA #$80
00:CB39   8   8   STA $1F37         ; Publish exit marker with high bit.
00:CB3C   8   8   STZ $01           ; Reset phase and state bytes.
00:CB3E   8   8   STZ $02
00:CB40   8   8   STZ $03
00:CB42   8   8   JSR $CFCB         ; Restore saved work areas.
00:CB45   8   8   JSR $D0A5         ; Restore control fields.
00:CB48   8   8   PHB               ; Save data bank.
00:CB49   8   8   REP #$30          ; Set M16 X16.
00:CB4B  16  16   LDX #$C840        ; Source $7F:C840.
00:CB4E  16  16   LDY #$1818        ; Destination $00:1818.
00:CB51  16  16   LDA #$00DF        ; Length minus one.
00:CB54  16  16   MVN $7F,$00       ; Restore all seven records.
00:CB57  16  16   PLB               ; Restore data bank.
00:CB58  16  16   LDA $30
00:CB5A  16  16   STA $00BF
00:CB5D  16  16   LDA $32
00:CB5F  16  16   STA $00BD
00:CB62  16  16   SEP #$30          ; Restore byte widths.
00:CB64   8   8   JSR $D632         ; Process return state.
00:CB67   8   8   LDA #$01
00:CB69   8   8   TSB $00A1
00:CB6C   8   8   LDA #$40
00:CB6E   8   8   TRB $1F5D         ; Clear special opening bit.
00:CB71   8   8   PHD
00:CB72   8   8   PEA $0000
00:CB75   8   8   PLD
00:CB76   8   8   JSR $DD59         ; Call shared continuation with D zero.
00:CB79   8   8   PLD               ; Restore menu D.
00:CB7A   8   8   RTS
```

### 02:D636

Check menu position against camera.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20          ; Widen A. First shared-page call can enter with X16.
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; If adjusted X is outside 320, reject.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Adjusted Y below 288 accepts.
02:D656  16   8   SEP #$20          ; Out-of-bounds path narrows only A.
02:D658   8   8   STZ $0E           ; Clear submission status.
02:D65A   8   8   RTL
```

### 02:D65B

Accept normal menu position.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; Entry has M16. First shared-page call may still have X16.
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Mark $81 before checking queue capacity.
02:D661   8   8   SEP #$30          ; Ensure byte X.
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669      ; Menu records select zero.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Dispatch by even queue selector.
```

### 02:D68F

Queue zero.

```asm
; Source    M   X   Instruction       Interpretation
02:D68F   8   8   LDA $00E9
02:D692   8   8   CMP #$20          ; Capacity 32.
02:D694   8   8   BCS $02:D6A3      ; Already full returns with $81 unchanged.
02:D696   8   8   ASL A             ; Double count for word slots.
02:D697   8   8   TAX
02:D698   8   8   REP #$20
02:D69A  16   8   TDC               ; Read current direct-page address.
02:D69B  16   8   STA $0740,X       ; Append address.
02:D69E  16   8   SEP #$20
02:D6A0   8   8   INC $00E9         ; Increment count.
02:D6A3   8   8   RTL
```

### 00:CB7B

Enter mode preparation.

```asm
; Source    M   X   Instruction       Interpretation
00:CB7B   8   8   PHB               ; Preserve data bank and direct page.
00:CB7C   8   8   PHD
00:CB7D   8   8   PHP               ; Save status.
00:CB7E   8   8   REP #$20
00:CB80  16   8   LDA #$0000
00:CB83  16   8   TCD               ; Use D zero while preparing menu state.
00:CB84  16   8   SEP #$20          ; Narrow A.
00:CB86   8   8   LDA #$80
00:CB88   8   8   STA $2100
```

### 00:CD6A

End mode preparation.

```asm
; Source    M   X   Instruction       Interpretation
00:CD6A   8   8   PLP               ; Restore saved status before the direct page.
```

### 00:CD6B

Restore context.

```asm
; Source    M   X   Instruction       Interpretation
00:CD6B   8   8   PLD               ; Restore D.
00:CD6C   8   8   PLB               ; Restore DBR before returning to opening code.
00:CD6D   8   8   RTS
```

## Sources

- `XSharpShared/Engine/Menus/X3PauseMenuController.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp.Tests/X3PauseMenuTests.cs`
- `docs/parity/pause-menus/source.json`
- `tools/parity/build_pause_menu_fixtures.py`

## Open questions

- Static code establishes the queue requests, direct pages and controller order. Frame timing, other writers of $18B9 and any full-queue loss in a running session are unverified. No assumption of valid dispatch for character offsets beyond 0 and 2.
- NativePauseMenu.cs builds ArmorMask with body bit 1 and arms bit 2. The slot logic establishes the numerical mask and order. Assigning individual physical pieces to those slots would require additional evidence.
