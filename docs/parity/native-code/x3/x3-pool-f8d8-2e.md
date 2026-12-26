# X3 — Vile Mk-II armor bombs, ram contact and pulse companions

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The $F8D8 pool has no event family. The Vile Mk-II encounter notes associate the armor with event $63 in native stream 14 decimal. Its three constructors converge at $05:B127 on hostile $2E. Bombs consume a count only after successful reservation, so a miss can retry after the next end marker. VileMkIIControl decrements before VileMkIIShot.Fire attempts admission. Ram contact in VileMkII.cs is a direct box, while the ROM requires a free hostile slot. The ROM bomb clamp uses a low-byte signed-result test and includes carry from a full queue. Its extended area checks owner distance below 40 or visibility, whereas VileMkIIShot uses a ten-update timer. Each pulse independently attempts two small $2E companions via a separate table and stores the pulse address in each.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$00 | 1 | Activity byte. Claim increments zero and pulse initialization sets bit six. Bit seven gates filtered updates. | `05:B127`, `05:B5BA`, `80:DC83`, `02:D935` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$01 | 1 | Primary even offset 0..10. Four releases on the next visit. | `05:B523`, `05:B58E`, `05:B68C`, `05:B74E`, `01:FD8B` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$02 | 1 | Bomb flight, wait and extended area at 0, 2, 4. Pulse setup and movement use 0, 2. | `05:B590`, `05:B5F1`, `05:B656`, `05:B700`, `05:B72E` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$04 | 3 | X fraction followed by integer word at +$05. | `05:B14A`, `02:D795`, `02:D7A2`, `05:B6C8`, `05:B764` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$07 | 3 | Y fraction followed by integer word at +$08. Clamp changes its low integer byte. | `05:B14F`, `02:D7AB`, `02:D7BE`, `05:B61D` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$0A | 1 | Local ID $2E in the hostile table. | `05:B12C`, `80:DCB9` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$0B | 1 | Even subtype 0 bomb, 2 ram, 4 pulse. | `05:B0F7`, `05:B10F`, `05:B122`, `05:B54D`, `05:B5DA` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$0E | 1 | In-view flag $81 with high bit cleared by dispatch. Ram clears it each return. | `80:DCB7`, `02:D65F`, `05:B6ED`, `05:B748` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$0F | 1 | Sequence marker. Negative ends bomb transition. | `04:B9A4`, `05:B647` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$11 | 1 | Flags including bit six for X direction. | `05:B143`, `05:B573`, `05:B621`, `05:B752` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$12 | 1 | Queue vector byte offset. Bomb uses four. | `05:B58A`, `02:D663` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. | `05:B55D`, `05:B55F`, `05:B580`, `02:D715` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$1C | 2 | Vertical velocity subtracted from position. | `05:B571`, `02:D707`, `02:D7A9` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$1E | 1 | Unsigned reduction in upward velocity per motion step. | `05:B586`, `02:D6FC` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$1F | 1 | Unsigned reduction in X velocity. No explicit reset in the covered constructor. | `02:D70A` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$20 | 2 | Contact record address under DBR $06. Bomb rows at F33A and F344 have half extents 6,9 and 6,40. | `05:B56C`, `05:B5A1`, `05:B5D1`, `05:B650` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$22 | 4 | Prior integer X then Y, both words on full updates. | `80:DCAD`, `80:DCB1` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$26 | 2 | Two equal byte values. Bomb 16, ram 8, pulse 10 minus twice variant. +$27 feeds contact. | `05:B563`, `05:B565`, `05:B5A7`, `05:B5A9`, `05:B5C5`, `05:B5C7` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$28 | 1 | Allocator default three becomes two in all initializers. | `02:D8FC`, `05:B594`, `05:B5AF`, `05:B5BE` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$2B | 1 | Probe result. Nonzero terminates bomb flight. | `05:B604` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$2C | 1 | Extended interaction flag set to $80. | `05:B67F`, `02:D93B` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$30 | 1 | Predecrement timer in primary six unless +$33 is negative. | `05:B538`, `05:B5AB`, `05:B5B6` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$33 | 1 | Sign bypasses timer. | `05:B534` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$37 | 1 | Launch or pulse table index. | `05:B0F2`, `05:B10C`, `05:B558`, `05:B5C0`, `05:B78C` |
| Hostile projectile D = $1318 + $40*n, n=0..7 | +$38 | 2 | Owner direct page copied at spawn. No generation guard in the distance and follow paths. | `05:B153`, `05:B668`, `05:B6C3` |
| Armor direct page | +$03 | 1 | Even offset into the current attack vector. | `05:ACE2`, `05:AD0D`, `05:AE18`, `05:AE7E` |
| Armor direct page | +$39 | 1 | Shield duration chosen jointly with pulse variant. | `05:AE40`, `05:AE54` |
| Armor direct page | +$3A | 1 | Bomb count decremented only after reservation, or unchanged pulse index. | `05:ACF5`, `05:AD1D`, `05:B10A`, `05:AE45`, `05:B0F0` |
| Small companion D = $1818 + $20*n, n=0..39 | +$02 | 1 | Bits zero and one choose oscillator step signs. | `01:FD47`, `01:FD9C`, `01:FDC7`, `01:FE02` |
| Small companion D = $1818 + $20*n, n=0..39 | +$03 | 1 | Twice the pulse variant plus the ordinal. | `05:B793`, `01:FD3F`, `01:FDD1` |
| Small companion D = $1818 + $20*n, n=0..39 | +$1E | 2 | Pulse direct page. State four triggers companion release. | `05:B7A6`, `01:FD89` |
| WRAM | $1F54 | 1 | Four cancels bombs and pulses through different exits. | `05:B5E5`, `05:B6F6` |
| WRAM | $1F55 | 1 | Only two and four retain the ram area for contact. | `05:B6D1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F934` | `1F FA` | `80` | `80:FA1F` | `80:DCBD` | Selector $2E uses the word at $F8D8 + 2 * $2E in the program bank. |
| `80:FA20` | `23 B5 05` | encoded | `05:B523` | `80:FA1F` | Long operand at the selected same-bank bridge. |
| `05:B0E8` | `DE D8 02` | encoded | `02:D8DE` | `05:B0E7` | Allocate a hostile projectile before touching its record. |
| `05:B0FF` | `DE D8 02` | encoded | `02:D8DE` | `05:B0FE` | Allocate a hostile projectile before touching its record. |
| `05:B118` | `DE D8 02` | encoded | `02:D8DE` | `05:B117` | Allocate a hostile projectile before touching its record. |
| `05:B0EE` | `27 B1` | `05` | `05:B127` | `05:B0ED` | Initialize common hostile $2E fields on success. |
| `05:B105` | `27 B1` | `05` | `05:B127` | `05:B104` | Initialize common hostile $2E fields on success. |
| `05:B11E` | `27 B1` | `05` | `05:B127` | `05:B11D` | Initialize common hostile $2E fields on success. |
| `05:AD10` | `FC B0` | `05` | `05:B0FC` | `05:AD0F` | Armor attack marker calls its constructor. |
| `05:ADA1` | `15 B1` | `05` | `05:B115` | `05:ADA0` | Armor attack marker calls its constructor. |
| `05:AE7A` | `E5 B0` | `05` | `05:B0E5` | `05:AE79` | Armor attack marker calls its constructor. |
| `05:ACE7` | `EF AC` | `05` | `05:ACEF` | `05:ACE4` | Offset 00 selects bomb setup. |
| `05:ACE9` | `05 AD` | `05` | `05:AD05` | `05:ACE4` | Offset 02 selects bomb marker. |
| `05:ACEB` | `19 AD` | `05` | `05:AD19` | `05:ACE4` | Offset 04 selects count test. |
| `05:ACED` | `34 AD` | `05` | `05:AD34` | `05:ACE4` | Offset 06 selects recovery. |
| `05:B528` | `4D B5` | `05` | `05:B54D` | `05:B525` | Offset 00 selects initialization. |
| `05:B52A` | `DA B5` | `05` | `05:B5DA` | `05:B525` | Offset 02 selects update. |
| `05:B52C` | `69 B7` | `05` | `05:B769` | `05:B525` | Offset 04 selects release. |
| `05:B52E` | `34 B5` | `05` | `05:B534` | `05:B525` | Offset 06 selects conditional timeout. |
| `05:B530` | `40 B5` | `05` | `05:B540` | `05:B525` | Offset 08 selects return to active. |
| `05:B532` | `46 B5` | `05` | `05:B546` | `05:B525` | Offset 0A selects shared response. |
| `05:B552` | `58 B5` | `05` | `05:B558` | `05:B54F` | Offset 00 selects bomb setup. |
| `05:B554` | `9C B5` | `05` | `05:B59C` | `05:B54F` | Offset 02 selects ram setup. |
| `05:B556` | `B6 B5` | `05` | `05:B5B6` | `05:B54F` | Offset 04 selects pulse setup. |
| `05:B5DF` | `E5 B5` | `05` | `05:B5E5` | `05:B5DC` | Offset 00 selects bomb update. |
| `05:B5E1` | `C1 B6` | `05` | `05:B6C1` | `05:B5DC` | Offset 02 selects ram extension. |
| `05:B5E3` | `F6 B6` | `05` | `05:B6F6` | `05:B5DC` | Offset 04 selects pulse update. |
| `05:B5F6` | `FC B5` | `05` | `05:B5FC` | `05:B5F3` | Offset 00 selects flight. |
| `05:B5F8` | `37 B6` | `05` | `05:B637` | `05:B5F3` | Offset 02 selects end flag wait. |
| `05:B5FA` | `5E B6` | `05` | `05:B65E` | `05:B5F3` | Offset 04 selects extended area. |
| `05:B728` | `2C B7` | `05` | `05:B72C` | `05:B702` | Offset 00 selects child pair setup. |
| `05:B72A` | `48 B7` | `05` | `05:B748` | `05:B702` | Offset 02 selects pulse movement. |
| `06:F348` | `2A F3` | `06` | `06:F32A` | `05:B5CE` | Pulse 0 selects a centered box with half extents 20,36 under DBR $06. |
| `06:F34A` | `2E F3` | `06` | `06:F32E` | `05:B5CE` | Pulse 1 selects a centered box with half extents 16,32 under DBR $06. |
| `06:F34C` | `32 F3` | `06` | `06:F332` | `05:B5CE` | Pulse 2 selects a centered box with half extents 16,28 under DBR $06. |
| `06:F34E` | `36 F3` | `06` | `06:F336` | `05:B5CE` | Pulse 3 selects a centered box with half extents 12,24 under DBR $06. |
| `05:B6F3` | `33 D9 02` | encoded | `02:D933` | `05:B6F2` | Release ram slot. |
| `05:B76A` | `33 D9 02` | encoded | `02:D933` | `05:B769` | Release scheduled shot. |
| `05:B73D` | `6D B7` | `05` | `05:B76D` | `05:B73C` | First pulse child. |
| `05:B745` | `6D B7` | `05` | `05:B76D` | `05:B744` | Second pulse child. |
| `05:B770` | `59 D8 02` | encoded | `02:D859` | `05:B76F` | Small record reservation. |
| `05:B5FD` | `F8 D6 02` | encoded | `02:D6F8` | `05:B5FC` | Bomb acceleration and movement. |
| `05:B609` | `36 D6 02` | encoded | `02:D636` | `05:B608` | View check and queue. |
| `05:B71A` | `8A D5 02` | encoded | `02:D58A` | `05:B719` | Extended range check. |
| `05:B68F` | `E0 D6 04` | encoded | `04:D6E0` | `05:B68E` | Center attempt. |
| `05:B6AF` | `AE D6 04` | encoded | `04:D6AE` | `05:B6AE` | First offset attempt. |
| `05:B6BD` | `AE D6 04` | encoded | `04:D6AE` | `05:B6BC` | Second offset attempt. |
| `02:D670` | `B9 D6` | `02` | `02:D6B9` | `02:D669` | Queue slot offset four routes bomb records here. |
| `05:AE1D` | `27 AE` | `05` | `05:AE27` | `05:AE1A` | Offset 00 selects duration. |
| `05:AE1F` | `51 AE` | `05` | `05:AE51` | `05:AE1A` | Offset 02 selects countdown. |
| `05:AE21` | `73 AE` | `05` | `05:AE73` | `05:AE1A` | Offset 04 selects fire marker. |
| `05:AE23` | `87 AE` | `05` | `05:AE87` | `05:AE1A` | Offset 06 selects end wait. |
| `05:AE25` | `99 AE` | `05` | `05:AE99` | `05:AE1A` | Offset 08 selects recovery. |
| `80:F583` | `8B F6` | `80` | `80:F68B` | `80:DB1B` | Small selector $2E uses $F527 plus $5C. |
| `80:F583` | `8B F6` | `80` | `80:F68B` | `80:DB42` | Small selector $2E uses $F527 plus $5C. |
| `80:F68C` | `2F FD 01` | encoded | `01:FD2F` | `80:F68B` | Small $2E pulse companions. |
| `01:FD34` | `38 FD` | `01` | `01:FD38` | `01:FD31` | Offset 00 selects setup. |
| `01:FD36` | `71 FD` | `01` | `01:FD71` | `01:FD31` | Offset 02 selects motion. |
| `01:FD3D` | `3F FD` | `01` | `01:FD3F` | `01:FD3A` | Subtype zero sets up the pair. |
| `01:FD95` | `28 D9 02` | encoded | `02:D928` | `01:FD94` | Release the companion while the pulse is marked for removal. |
| `01:FD99` | `8E D7 02` | encoded | `02:D78E` | `01:FD98` | Integrate the additional oscillation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:8038

Initial data bank used for absolute table loads.

```asm
; Source    M   X   Instruction       Interpretation
80:8038   8   8   LDA #$06          ; Load $06 for DBR.
80:803A   8   8   PHA
80:803B   8   8   PLB               ; The controller has no local bank change for $F348, $F350 or $F353.
```

### 80:DC59

Full projectile scan and common next-record test.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20          ; Start at the first of eight $40-byte slots.
80:DC5B  16   8   LDA #$1318
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68      ; An empty byte skips the actor call.
80:DC65   8   8   JSR $DCA9         ; Record the old coordinates before dispatch.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; Switch to the filtered scan if $1F26 is set.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Advance one direct page after REP has cleared carry.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E      ; Repeat while below the exclusive end $1518.
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Alternate scan gated by the sign of +$00.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30          ; Use eight-bit A and indexes at each slot.
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96
80:DC87   8   8   BPL $80:DC8E      ; Positive active slots may still be queued without a controller tick.
80:DC89   8   8   JSR $DCB3         ; A negative slot goes straight to dispatch without saving position.
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Filtered queue path and scan-mode switch.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; Only a negative +$0E enters the queue helper here.
80:DC92   8   8   JSL $02D636
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; Retest the mode through the normal continuation when clear.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80      ; Limit the filtered path to the same records.
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Snapshot positions and dispatch on the local projectile selector.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Copy integer X into +$22.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24           ; Copy integer Y into +$24.
80:DCB3  16   8   SEP #$20
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear only bit 7 of +$0E. A prior $81 leaves $01.
80:DCB9   8   8   LDA $0A           ; Read this pool ID as a byte and double it.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; ID $2E gives X=$5C, selecting the word at $80:F934.
```

### 80:FA1F

Program-bank bridge for selector $2E.

```asm
; Source    M   X   Instruction       Interpretation
80:FA1F   8   8   JSL $05B523       ; Enter the selected controller with D addressing this pool record.
80:FA23   8   8   RTS               ; Resume the pool scan via the local return.
```

### 02:D8DE

Eight-slot allocator used by all three armor attacks.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8   8   REP #$30
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X       ; Probe the full activity and state word.
02:D8E6  16  16   BEQ $02:D8F8      ; Branch on an empty pair.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040        ; Probe every $40 bytes up to $1518 exclusive.
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Fail with Z clear and 16-bit X. No slot is claimed.
02:D8F7   8  16   RTL
```

### 02:D8F8

Allocator success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Set default +$28 to three before initialization overrides it.
02:D8FF   8  16   SEP #$22          ; Force Z set and byte accumulator, keeping the selected address in X.
02:D901   8  16   RTL
```

### 02:D933

Release a projectile by clearing four words.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00           ; Empty +$00 and +$01 together.
02:D937  16   8   STZ $02           ; Reset both subordinate state bytes.
02:D939  16   8   STZ $0E           ; Clear the queue and animation flags.
02:D93B  16   8   STZ $2C           ; Clear the contact word. Other fields can survive release.
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 05:B0E5

Armor pulse constructor.

```asm
; Source    M   X   Instruction       Interpretation
05:B0E5   8   8   REP #$10
05:B0E7   8  16   JSL $02D8DE
05:B0EB   8  16   BNE $05:B112      ; Skip every store if no hostile slot is available.
05:B0ED   8  16   JSR $B127         ; Copy common owner metadata.
05:B0F0   8  16   LDA $3A
05:B0F2   8  16   STA $0037,X       ; Copy +$3A without decrementing.
05:B0F5   8  16   LDA #$04
05:B0F7   8  16   STA $000B,X       ; Use subtype offset four for a pulse.
05:B0FA   8  16   BRA $05:B112
```

### 05:B0FC

Armor bomb constructor and shared return.

```asm
; Source    M   X   Instruction       Interpretation
05:B0FC   8   8   REP #$10
05:B0FE   8  16   JSL $02D8DE
05:B102   8  16   BNE $05:B112      ; An allocation failure leaves the owner count unchanged.
05:B104   8  16   JSR $B127
05:B107   8  16   LDA $3A
05:B109   8  16   DEC A
05:B10A   8  16   STA $3A           ; Consume one count only after successful construction.
05:B10C   8  16   STA $0037,X       ; The new value indexes the signed launch table.
05:B10F   8  16   STZ $000B,X       ; Select bomb offset zero.
05:B112   8  16   SEP #$30          ; Restore byte widths on all three exits.
05:B114   8   8   RTS
```

### 05:B115

Ram extension allocation.

```asm
; Source    M   X   Instruction       Interpretation
05:B115   8   8   REP #$30
05:B117  16  16   JSL $02D8DE       ; The allocator accepts wide A but returns byte A and wide X.
```

### 05:B11B

Commit ram subtype on success.

```asm
; Source    M   X   Instruction       Interpretation
05:B11B   8  16   BNE $05:B112      ; On exhaustion return without the extra hitbox.
05:B11D   8  16   JSR $B127
05:B120   8  16   LDA #$02
05:B122   8  16   STA $000B,X       ; Set subtype two for an owner-following area.
05:B125   8  16   BRA $05:B112
```

### 05:B127

Common hostile child record with owner backpointer.

```asm
; Source    M   X   Instruction       Interpretation
05:B127   8  16   INC $0000,X       ; Claim the slot found with +$00..01 equal to zero.
05:B12A   8  16   LDA #$2E
05:B12C   8  16   STA $000A,X       ; Write the hostile selector $2E.
05:B12F   8  16   LDA $16
05:B131   8  16   INC A
05:B132   8  16   STA $0016,X       ; Copy parent +$16 plus one.
05:B135   8  16   LDA $18
05:B137   8  16   STA $0018,X       ; Inherit +$18.
05:B13A   8  16   LDA $11
05:B13C   8  16   AND #$F9
05:B13E   8  16   ORA $38
05:B140   8  16   CLC
05:B141   8  16   ADC #$04
05:B143   8  16   STA $0011,X       ; Store ((parent +$11 AND $F9) OR parent +$38) + 4.
05:B146   8  16   REP #$20
05:B148  16  16   LDA $05
05:B14A  16  16   STA $0005,X       ; Initialize X from owner.
05:B14D  16  16   LDA $08
05:B14F  16  16   STA $0008,X       ; Initialize Y from owner.
05:B152  16  16   TDC
05:B153  16  16   STA $0038,X       ; Save the owner direct page as a word at projectile +$38.
05:B156  16  16   SEP #$20
05:B158   8  16   RTS
```

### 05:ACE2

Armor bomb sequence dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:ACE2   8   8   LDX $03
05:ACE4   8   8   JMP ($ACE7,X)     ; Index by the owner substate byte as an even offset.
```

### 05:ACEF

Start a three-bomb sequence.

```asm
; Source    M   X   Instruction       Interpretation
05:ACEF   8   8   JSL $02E13F
05:ACF3   8   8   LDA #$03
05:ACF5   8   8   STA $3A           ; Set remaining count three.
05:ACF7   8   8   LDA #$02
05:ACF9   8   8   STA $03           ; Wait for a bit-six marker.
05:ACFB   8   8   LDA #$01
05:ACFD   8   8   STA $1F58
05:AD00   8   8   JSL $04B967       ; Select sequence one.
05:AD04   8   8   RTS
```

### 05:AD05

Bomb marker and attempt.

```asm
; Source    M   X   Instruction       Interpretation
05:AD05   8   8   LDA $0F
05:AD07   8   8   BIT #$40
05:AD09   8   8   BEQ $05:AD18      ; No spawn until +$0F bit six.
05:AD0B   8   8   LDA #$04
05:AD0D   8   8   STA $03           ; Move to the end-marker wait before checking capacity.
05:AD0F   8   8   JSR $B0FC         ; Try to reserve a hostile slot.
05:AD12   8   8   LDA #$58
05:AD14   8   8   JSL $018000       ; The command call executes even after a failed reservation.
05:AD18   8   8   RTS
```

### 05:AD19

Bomb animation end boundary.

```asm
; Source    M   X   Instruction       Interpretation
05:AD19   8   8   LDA $0F
05:AD1B   8   8   BPL $05:AD33      ; Wait until +$0F is negative.
05:AD1D   8   8   LDA $3A
05:AD1F   8   8   BEQ $05:AD26      ; Only exhaust the series when the successful-spawn count reaches zero.
05:AD21   8   8   LDA #$02
05:AD23   8   8   STA $03           ; If any remain, re-arm the marker check.
05:AD25   8   8   RTS
```

### 05:AD34

Return to the owner movement sequence.

```asm
; Source    M   X   Instruction       Interpretation
05:AD34   8   8   LDA $0F
05:AD36   8   8   BPL $05:AD4F      ; Wait for the next end marker.
05:AD38   8   8   LDA #$78
05:AD3A   8   8   STA $39           ; Load a $78 delay.
05:AD3C   8   8   LDA #$08
05:AD3E   8   8   STA $02           ; Restore the movement substate.
05:AD40   8   8   LDA #$01
05:AD42   8   8   STA $03
05:AD44   8   8   STA $35
05:AD46   8   8   LDA #$00
05:AD48   8   8   STA $1F58
05:AD4B   8   8   JSL $04B967
05:AD4F   8   8   RTS
```

### 05:AD92

Armor ram wind-up and extension attempt.

```asm
; Source    M   X   Instruction       Interpretation
05:AD92   8   8   JSR $B087
05:AD95   8   8   JSR $B02B
05:AD98   8   8   LDA $0F
05:AD9A   8   8   BPL $05:ADA3      ; A nonnegative marker keeps the wind-up active.
05:AD9C   8   8   LDA #$04
05:AD9E   8   8   STA $03           ; Advance the attack before allocation.
05:ADA0   8   8   JSR $B115         ; Try to create the extra contact area once.
05:ADA3   8   8   RTS
```

### 05:AE73

Pulse marker and phase advance.

```asm
; Source    M   X   Instruction       Interpretation
05:AE73   8   8   LDA $0F
05:AE75   8   8   BIT #$40
05:AE77   8   8   BEQ $05:AE86      ; Wait for bit six.
05:AE79   8   8   JSR $B0E5         ; Try the pulse reservation.
05:AE7C   8   8   LDA #$06
05:AE7E   8   8   STA $03           ; Advance to offset six even on failure.
05:AE80   8   8   LDA #$04
05:AE82   8   8   JSL $01802B
05:AE86   8   8   RTS
```

### 05:B523

Projectile entry with byte A and index registers.

```asm
; Source    M   X   Instruction       Interpretation
05:B523   8   8   LDX $01           ; Use +$01 unscaled. The dispatch scan sets SEP #$30.
05:B525   8   8   JMP ($B528,X)     ; Six word targets precede executable code at $B534.
```

### 05:B534

Primary offset six, conditional timeout.

```asm
; Source    M   X   Instruction       Interpretation
05:B534   8   8   LDA $33
05:B536   8   8   BMI $05:B53C      ; Negative +$33 exits immediately.
05:B538   8   8   DEC $30
05:B53A   8   8   BNE $05:B54A      ; A nonzero post-decrement value reaches active logic. Initial zero wraps to $FF.
05:B53C   8   8   JML $02DB3F       ; Delegate the terminal condition to a shared routine.
```

### 05:B540

Primary offset eight.

```asm
; Source    M   X   Instruction       Interpretation
05:B540   8   8   LDA #$02
05:B542   8   8   STA $01           ; Restore active offset two and run it immediately.
05:B544   8   8   BRA $05:B54A
```

### 05:B546

Primary offset ten and shared continuation.

```asm
; Source    M   X   Instruction       Interpretation
05:B546   8   8   JSL $02DDFE       ; Invoke the external response helper.
05:B54A   8   8   JMP $B5DA         ; Rejoin the subtype update.
```

### 05:B54D

Primary zero dispatches initialization.

```asm
; Source    M   X   Instruction       Interpretation
05:B54D   8   8   LDX $0B
05:B54F   8   8   JMP ($B552,X)     ; Subtract no base and do not double +$0B. Constructors store byte offsets 0, 2 and 4.
```

### 05:B558

Bomb launch.

```asm
; Source    M   X   Instruction       Interpretation
05:B558   8   8   LDX $37
05:B55A   8   8   LDA $F350,X       ; Read $06:F350 indexed by remaining count 2, 1 or 0. Signed high bytes are -5, -3 and -1 in launch order.
05:B55D   8   8   STA $1B
05:B55F   8   8   STZ $1A           ; Clear the low horizontal velocity byte.
05:B561   8   8   LDA #$10
05:B563   8   8   STA $27
05:B565   8   8   STA $26           ; Set both contact values to 16.
05:B567   8   8   REP #$20
05:B569  16   8   LDA #$F33A
05:B56C  16   8   STA $20           ; Use the narrow box at $06:F33A.
05:B56E  16   8   LDA #$0600
05:B571  16   8   STA $1C           ; Seed upward motion with $0600.
05:B573  16   8   LDA $11
05:B575  16   8   BIT #$0040
05:B578  16   8   BEQ $05:B582      ; Retain the negative X velocity unless bit six is set.
05:B57A  16   8   LDA $1A
05:B57C  16   8   EOR #$FFFF
05:B57F  16   8   INC A
05:B580  16   8   STA $1A           ; Take the two-complement horizontal velocity.
05:B582  16   8   SEP #$20
05:B584   8   8   LDA #$40
05:B586   8   8   STA $1E           ; Subtract $0040 from the vertical velocity per movement call.
05:B588   8   8   LDA #$04
05:B58A   8   8   STA $12           ; Queue offset four.
05:B58C   8   8   LDA #$02
05:B58E   8   8   STA $01
05:B590   8   8   STZ $02           ; Start flight at substate zero.
05:B592   8   8   LDA #$02
05:B594   8   8   STA $28
05:B596   8   8   LDA #$00
05:B598   8   8   JML $04B967       ; Select sequence zero and return to the bridge.
```

### 05:B59C

Front contact area setup.

```asm
; Source    M   X   Instruction       Interpretation
05:B59C   8   8   REP #$20
05:B59E  16   8   LDA #$F326
05:B5A1  16   8   STA $20           ; Box $06:F326 has signed offsets -36,+14 and half extents 16,14.
05:B5A3  16   8   SEP #$20
05:B5A5   8   8   LDA #$08
05:B5A7   8   8   STA $27
05:B5A9   8   8   STA $26           ; Set both values to eight.
05:B5AB   8   8   STZ $30           ; Reset the local timer.
05:B5AD   8   8   LDA #$02
05:B5AF   8   8   STA $28
05:B5B1   8   8   LDA #$02
05:B5B3   8   8   STA $01           ; Enable follow logic next visit.
05:B5B5   8   8   RTL
```

### 05:B5B6

Pulse initialization by variant.

```asm
; Source    M   X   Instruction       Interpretation
05:B5B6   8   8   STZ $30
05:B5B8   8   8   LDA #$40
05:B5BA   8   8   TSB $00           ; Set activity bit six.
05:B5BC   8   8   LDA #$02
05:B5BE   8   8   STA $28           ; Store category two.
05:B5C0   8   8   LDX $37
05:B5C2   8   8   LDA $F353,X       ; Read values 10, 8, 6, 4 for indexes 0 through 3.
05:B5C5   8   8   STA $27
05:B5C7   8   8   STA $26           ; Mirror the selected value into +$26.
05:B5C9   8   8   TXA
05:B5CA   8   8   ASL A
05:B5CB   8   8   TAX
05:B5CC   8   8   REP #$20
05:B5CE  16   8   LDA $F348,X       ; Read the $06:F348 word vector at twice the variant.
05:B5D1  16   8   STA $20           ; Install the selected contact box.
05:B5D3  16   8   SEP #$20
05:B5D5   8   8   LDA #$02
05:B5D7   8   8   STA $01           ; Enable update. +$02 is expected clear on entry.
05:B5D9   8   8   RTL
```

### 05:B5DA

Active update selector.

```asm
; Source    M   X   Instruction       Interpretation
05:B5DA   8   8   LDX $0B
05:B5DC   8   8   JMP ($B5DF,X)     ; Use the same subtype offsets against the second vector.
```

### 05:B5E5

Bomb cancellation.

```asm
; Source    M   X   Instruction       Interpretation
05:B5E5   8   8   LDA $1F54
05:B5E8   8   8   CMP #$04
05:B5EA   8   8   BNE $05:B5F1      ; Continue normal behavior unless $1F54 equals four.
05:B5EC   8   8   STA $01           ; Schedule release.
05:B5EE   8   8   JMP $B68E         ; Go directly to the terminal effect path.
```

### 05:B5F1

Bomb lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
05:B5F1   8   8   LDX $02
05:B5F3   8   8   JMP ($B5F6,X)     ; Select flight, transition or extended contact by +$02.
```

### 05:B5FC

Bomb movement and vertical clamp.

```asm
; Source    M   X   Instruction       Interpretation
05:B5FC   8   8   JSL $02D6F8       ; Apply acceleration and fixed point velocity.
05:B600   8   8   JSL $04C0F7       ; Call the probe before testing +$2B.
05:B604   8   8   LDA $2B
05:B606   8   8   BNE $05:B62E      ; A nonzero result emits the center effect and schedules release.
05:B608   8   8   JSL $02D636
05:B60C   8   8   LDA $0E
05:B60E   8   8   BEQ $05:B632      ; Out of view schedules release without that effect.
05:B610   8   8   JSL $04B94A       ; Tick the sequence with caller flags restored.
05:B614   8   8   LDA $1E60
05:B617   8   8   ADC #$A0          ; Add $A0 to the low camera Y byte plus incoming carry. No CLC here.
05:B619   8   8   CMP $08
05:B61B   8   8   BPL $05:B62D      ; Use N after an eight-bit comparison. Equality still returns without clamping.
05:B61D   8   8   STA $08           ; Write only the low integer Y byte.
05:B61F   8   8   LDA #$40
05:B621   8   8   TSB $11           ; Set bit six regardless of launch direction.
05:B623   8   8   LDA #$01
05:B625   8   8   JSL $04B967       ; Select sequence one.
05:B629   8   8   LDA #$02
05:B62B   8   8   STA $02           ; Begin the contact transition.
05:B62D   8   8   RTL
```

### 05:B62E

Bomb early exit.

```asm
; Source    M   X   Instruction       Interpretation
05:B62E   8   8   JSL $04D6E0       ; Only the probe path reaches this call.
05:B632   8   8   LDA #$04
05:B634   8   8   STA $01           ; Both early exits store primary offset four.
05:B636   8   8   RTL
```

### 05:B637

Bomb contact while waiting for the end flag.

```asm
; Source    M   X   Instruction       Interpretation
05:B637   8   8   JSL $02D636
05:B63B   8   8   LDA $0E
05:B63D   8   8   BEQ $05:B659      ; A missing view flag skips contact and schedules release.
05:B63F   8   8   JSL $04CB31       ; Test contact before advancing animation.
05:B643   8   8   JSL $04B94A
05:B647   8   8   LDA $0F
05:B649   8   8   BPL $05:B65D      ; Stay until the sign bit is set.
05:B64B   8   8   REP #$20
05:B64D  16   8   LDA #$F344
05:B650  16   8   STA $20           ; Swap to the tall box at $06:F344.
05:B652  16   8   SEP #$20
05:B654   8   8   LDA #$04
05:B656   8   8   STA $02           ; Proceed to offset four for the owner-distance check.
05:B658   8   8   RTL
```

### 05:B659

Transition out of view.

```asm
; Source    M   X   Instruction       Interpretation
05:B659   8   8   LDA #$04
05:B65B   8   8   STA $01           ; Use primary four, skipping immediate effect calls.
05:B65D   8   8   RTL
```

### 05:B65E

Extended bomb area and distance cutoff.

```asm
; Source    M   X   Instruction       Interpretation
05:B65E   8   8   JSL $02D636
05:B662   8   8   LDA $0E
05:B664   8   8   BEQ $05:B68A      ; A missing view flag takes the terminal path.
05:B666   8   8   REP #$30
05:B668  16  16   LDX $38           ; Read the owner pointer as a word without checking its selector.
05:B66A  16  16   LDA $0005,X
05:B66D  16  16   SEC
05:B66E  16  16   SBC $05           ; Subtract this X from the owner X.
05:B670  16  16   BPL $05:B676      ; Negate negative differences before comparing.
05:B672  16  16   EOR #$FFFF
05:B675  16  16   INC A
05:B676  16  16   CMP #$0028
05:B679  16  16   SEP #$30
05:B67B   8   8   BMI $05:B68A      ; For ordinary room coordinates a distance below 40 ends the area. Equality still interacts.
05:B67D   8   8   LDA #$80
05:B67F   8   8   STA $2C           ; Write $80 into +$2C before two shared interaction calls.
05:B681   8   8   JSL $04DD5A
05:B685   8   8   JSL $04CA30       ; No local countdown in this phase.
05:B689   8   8   RTL
```

### 05:B68A

Bomb terminal calls.

```asm
; Source    M   X   Instruction       Interpretation
05:B68A   8   8   LDA #$04
05:B68C   8   8   STA $01           ; Schedule release on the next dispatch.
05:B68E   8   8   JSL $04D6E0       ; Attempt the center effect.
05:B692   8   8   LDA $02
05:B694   8   8   CMP #$04
05:B696   8   8   BNE $05:B6C0      ; Only substate four adds two more attempts.
05:B698   8   8   REP #$20
05:B69A  16   8   LDA $05
05:B69C  16   8   STA $0000
05:B69F  16   8   LDA $08
05:B6A1  16   8   CLC
05:B6A2  16   8   ADC #$0010
05:B6A5  16   8   STA $0002         ; Set scratch Y to this Y plus 16.
05:B6A8  16   8   LDA #$0508
05:B6AB  16   8   STA $0004         ; Use parameter pair $08,$05.
05:B6AE  16   8   JSL $04D6AE       ; Try a small record with explicit coordinates.
05:B6B2  16   8   LDA $0002
05:B6B5  16   8   CLC
05:B6B6  16   8   ADC #$0010
05:B6B9  16   8   STA $0002         ; Advance scratch Y another 16.
05:B6BC  16   8   JSL $04D6AE       ; A final independent attempt precedes RTL. The early return skips REP.
05:B6C0  16   8   RTL
```

### 05:B6C1

Ram attachment and contact response.

```asm
; Source    M   X   Instruction       Interpretation
05:B6C1   8   8   REP #$30
05:B6C3  16  16   LDX $38
05:B6C5  16  16   LDA $0005,X
05:B6C8  16  16   STA $05           ; Refresh integer X from the owner.
05:B6CA  16  16   LDA $0008,X
05:B6CD  16  16   STA $08           ; Refresh integer Y before checking eligibility.
05:B6CF  16  16   SEP #$30
05:B6D1   8   8   LDA $1F55
05:B6D4   8   8   CMP #$02
05:B6D6   8   8   BEQ $05:B6DC      ; Global value two enables contact.
05:B6D8   8   8   CMP #$04
05:B6DA   8   8   BNE $05:B6F0      ; Four also enables it. Other values release the slot immediately.
05:B6DC   8   8   LDA #$81
05:B6DE   8   8   STA $0E           ; Arm +$0E with $81.
05:B6E0   8   8   LDA $0A43
05:B6E3   8   8   BNE $05:B6ED      ; If $0A43 is nonzero, clear +$0E and retain the slot.
05:B6E5   8   8   JSL $04CB31
05:B6E9   8   8   BEQ $05:B6ED      ; A zero result keeps the attachment.
05:B6EB   8   8   BPL $05:B6F0      ; After excluding zero, a positive result releases it. A negative result falls through.
05:B6ED   8   8   STZ $0E           ; Disarm for this visit.
05:B6EF   8   8   RTL
```

### 05:B6F0

Immediate ram cleanup.

```asm
; Source    M   X   Instruction       Interpretation
05:B6F0   8   8   STZ $0E
05:B6F2   8   8   JML $02D933       ; Release this slot now without waiting for primary state four.
```

### 05:B6F6

Pulse cancellation.

```asm
; Source    M   X   Instruction       Interpretation
05:B6F6   8   8   LDA $1F54
05:B6F9   8   8   CMP #$04
05:B6FB   8   8   BNE $05:B700      ; Continue normally unless $1F54 is four.
05:B6FD   8   8   STA $01           ; Schedule release without a bomb effect.
05:B6FF   8   8   RTL
```

### 05:B700

Pulse setup or movement followed by variant handling.

```asm
; Source    M   X   Instruction       Interpretation
05:B700   8   8   LDX $02
05:B702   8   8   JSR ($B728,X)     ; Call using even substate +$02 and resume here.
05:B705   8   8   LDA $37
05:B707   8   8   CMP #$02
05:B709   8   8   BPL $05:B717      ; Normal variants two and three take the wider range path.
05:B70B   8   8   JSL $04CB31       ; Variants zero and one test contact before refreshing +$0E.
05:B70F   8   8   JSL $02D636       ; Queue if in view.
05:B713   8   8   JML $04B94A       ; Advance the sequence.
```

### 05:B717

Large-index pulse range test.

```asm
; Source    M   X   Instruction       Interpretation
05:B717   8   8   STZ $0E           ; Clear the previous flag.
05:B719   8   8   JSL $02D58A
05:B71D   8   8   BCS $05:B727      ; Outside the wider bounds the flag stays clear.
05:B71F   8   8   LDA #$81
05:B721   8   8   STA $0E           ; Set $81 only in range.
05:B723   8   8   JSL $04CB31       ; Test contact without the other path queue and animation calls.
05:B727   8   8   RTL
```

### 05:B72C

First pulse update.

```asm
; Source    M   X   Instruction       Interpretation
05:B72C   8   8   LDA #$02
05:B72E   8   8   STA $02           ; Switch to motion for the next visit.
05:B730   8   8   LDA $37
05:B732   8   8   CLC
05:B733   8   8   ADC #$06
05:B735   8   8   JSL $04B967       ; Select sequence variant plus six.
05:B739   8   8   STZ $0000
05:B73C   8   8   JSR $B76D         ; Attempt child zero.
05:B73F   8   8   LDA #$01
05:B741   8   8   STA $0000
05:B744   8   8   JSR $B76D         ; Attempt child one independently, including when the first failed.
05:B747   8   8   RTS
```

### 05:B748

Pulse motion and prior visibility.

```asm
; Source    M   X   Instruction       Interpretation
05:B748   8   8   LDA $0E
05:B74A   8   8   BNE $05:B750      ; A prior nonzero flag survives the dispatcher high-bit clear if bit zero was set.
05:B74C   8   8   LDA #$04
05:B74E   8   8   STA $01           ; Schedule release but continue movement and the caller contact path.
05:B750   8   8   REP #$20
05:B752  16   8   LDA $11
05:B754  16   8   BIT #$0040
05:B757  16   8   BEQ $05:B75E      ; Choose minus four when bit six is clear.
05:B759  16   8   LDA #$0004
05:B75C  16   8   BRA $05:B761      ; Carry plus four to the common 16-bit addition.
```

### 05:B75E

Signed pulse step.

```asm
; Source    M   X   Instruction       Interpretation
05:B75E  16   8   LDA #$FFFC
05:B761  16   8   CLC
05:B762  16   8   ADC $05
05:B764  16   8   STA $05           ; Update integer X only. The other path enters at $B761 with +4.
05:B766  16   8   SEP #$20
05:B768   8   8   RTS
```

### 05:B769

Primary offset four.

```asm
; Source    M   X   Instruction       Interpretation
05:B769   8   8   JML $02D933       ; Tail call the common slot release.
```

### 05:B76D

Secondary pulse record constructor.

```asm
; Source    M   X   Instruction       Interpretation
05:B76D   8   8   REP #$10
05:B76F   8  16   JSL $02D859       ; Use the small pool, not the hostile pool.
05:B773   8  16   BNE $05:B7A9      ; Skip writes on failure.
05:B775   8  16   INC $0000,X
05:B778   8  16   LDA #$2E
05:B77A   8  16   STA $000A,X       ; The same numeric $2E has a different vector in this pool.
05:B77D   8  16   LDA $11
05:B77F   8  16   STA $0011,X       ; Copy direction and flags.
05:B782   8  16   LDA $16
05:B784   8  16   STA $0016,X
05:B787   8  16   LDA $18
05:B789   8  16   STA $0018,X
05:B78C   8  16   LDA $37
05:B78E   8  16   ASL A
05:B78F   8  16   CLC
05:B790   8  16   ADC $0000         ; Add scratch ordinal to twice the pulse variant.
05:B793   8  16   STA $0003,X       ; Store child index zero through seven.
05:B796   8  16   STZ $000B,X       ; Set subtype zero.
05:B799   8  16   REP #$20
05:B79B  16  16   LDA $05
05:B79D  16  16   STA $0005,X       ; Copy pulse X.
05:B7A0  16  16   LDA $08
05:B7A2  16  16   STA $0008,X       ; Copy pulse Y.
05:B7A5  16  16   TDC
05:B7A6  16  16   STA $001E,X       ; Store the pulse address, not the original armor, in child +$1E.
05:B7A9  16  16   SEP #$30
05:B7AB   8   8   RTS
```

### 02:D859

Small pool allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818
02:D85E  16  16   LDA $0000,X       ; Search forty records from $1818 through $1CF8.
02:D861  16  16   BEQ $02:D8C1      ; Branch on a zero word.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Use stride $20.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Return nonzero on exhaustion.
02:D872   8  16   RTL
```

### 02:D8C1

Small pool success.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Force Z set and return X wide.
02:D8C3   8  16   RTL
```

### 05:AD26

Exit bomb loop.

```asm
; Source    M   X   Instruction       Interpretation
05:AD26   8   8   LDA #$06
05:AD28   8   8   STA $03           ; Enter recovery only after count reaches zero.
05:AD2A   8   8   LDA #$02
05:AD2C   8   8   STA $1F58
05:AD2F   8   8   JSL $04B967       ; Request sequence two.
05:AD33   8   8   RTS
```

### 02:D6F8

Integrate unsigned acceleration into signed velocity.

```asm
; Source    M   X   Instruction       Interpretation
02:D6F8   8   8   PHP               ; Save status before changing widths.
02:D6F9   8   8   REP #$20
02:D6FB  16   8   SEC
02:D6FC  16   8   LDA $1E
02:D6FE  16   8   AND #$00FF
02:D701  16   8   SBC $1C
02:D703  16   8   EOR #$FFFF
02:D706  16   8   INC A
02:D707  16   8   STA $1C           ; Store old +$1C minus zero-extended +$1E modulo 65536.
02:D709  16   8   SEC
02:D70A  16   8   LDA $1F
02:D70C  16   8   AND #$00FF
02:D70F  16   8   SBC $1A
02:D711  16   8   EOR #$FFFF
02:D714  16   8   INC A
02:D715  16   8   STA $1A           ; Subtract unsigned +$1F from +$1A similarly.
02:D717  16   8   BRA $02:D78F      ; Use the shared position integration.
```

### 02:D78E

Shared signed position integration.

```asm
; Source    M   X   Instruction       Interpretation
02:D78E   8   8   PHP               ; Direct callers save their own status. The acceleration path skips this byte.
02:D78F   8   8   REP #$21
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Add velocity to fractional X and its next byte.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06
02:D7A2   8   8   STA $06           ; Propagate sign and carry into the upper X byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C
02:D7AB  16   8   STA $07           ; Subtract upward velocity from Y.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9
02:D7B6   8   8   DEC $0000
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000
02:D7BE   8   8   STA $09           ; Propagate sign and borrow into the upper Y byte.
02:D7C0   8   8   PLP
```

### 02:D7C1

Return after PLP.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; Resume with caller widths.
```

### 02:D58A

Wider pulse bounds.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040
02:D596  16   8   CMP #$0180
02:D599  16   8   BCS $02:D5A8      ; Reject unsigned (X minus view X plus 64) at least 384.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; The Y threshold is 352 with the same bias.
02:D5A8  16   8   SEP #$20
02:D5AA   8   8   RTL
```

### 02:D636

Common coordinate filter.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140
02:D645  16   8   BCS $02:D656      ; Reject unsigned X difference plus 32 at 320 or above.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120
02:D654  16   8   BCC $02:D65B      ; Accept Y difference plus 32 below 288.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Fail by clearing +$0E.
02:D65A   8   8   RTL
```

### 02:D65B

Queue routing.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B   8   8   SEP #$20
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Write $81 before checking capacity.
02:D661   8   8   SEP #$30
02:D663   8   8   LDX $12
02:D665   8   8   BPL $02:D669
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Use +$12 as a byte offset, four for bombs.
```

### 02:D6B9

Bomb queue and returned carry.

```asm
; Source    M   X   Instruction       Interpretation
02:D6B9   8   8   LDA $00EB
02:D6BC   8   8   CMP #$20
02:D6BE   8   8   BCS $02:D6CD      ; At 32 entries return with C set, leaving +$0E armed.
02:D6C0   8   8   ASL A             ; For smaller counts ASL clears carry.
02:D6C1   8   8   TAX
02:D6C2   8   8   REP #$20
02:D6C4  16   8   TDC
02:D6C5  16   8   STA $07C0,X       ; Queue the current direct page.
02:D6C8  16   8   SEP #$20
02:D6CA   8   8   INC $00EB         ; Increment without changing C.
02:D6CD   8   8   RTL
```

### 04:B94A

Sequence tick flag preservation.

```asm
; Source    M   X   Instruction       Interpretation
04:B94A   8   8   PHP               ; Preserve incoming carry in P.
04:B94B   8   8   PHB
04:B94C   8   8   SEP #$30
04:B94E   8   8   DEC $13
04:B950   8   8   BNE $04:B9AF      ; Skip the update on a nonzero post-decrement.
04:B952   8   8   LDA #$3F
04:B954   8   8   PHA
04:B955   8   8   PLB               ; Switch banks temporarily.
04:B956   8   8   REP #$21
04:B958  16   8   LDA $14
04:B95A  16   8   ADC #$0003
04:B95D  16   8   LDY $0F
04:B95F  16   8   BPL $04:B998      ; Use the ordinary advance unless the last marker was negative.
04:B961  16   8   STA $14
04:B963  16   8   ADC ($14)
04:B965  16   8   BRA $04:B998
```

### 04:B998

Sequence marker writes and status restore.

```asm
; Source    M   X   Instruction       Interpretation
04:B998  16   8   STA $14
04:B99A  16   8   SEP #$30
04:B99C   8   8   LDA ($14)
04:B99E   8   8   STA $13           ; Load the next duration.
04:B9A0   8   8   LDY #$01
04:B9A2   8   8   LDA ($14),Y
04:B9A4   8   8   STA $0F           ; Store new flags.
04:B9A6   8   8   INY
04:B9A7   8   8   LDA ($14),Y
04:B9A9   8   8   STA $17
04:B9AB   8   8   LDA #$80
04:B9AD   8   8   TSB $17
04:B9AF   8   8   PLB               ; Restore the old data bank.
04:B9B0   8   8   PLP               ; Restore P, including the carry used at $05:B617.
```

### 04:B9B1

Sequence return.

```asm
; Source    M   X   Instruction       Interpretation
04:B9B1   8   8   RTL               ; Return with caller status.
```

### 04:D6E0

Center effect request.

```asm
; Source    M   X   Instruction       Interpretation
04:D6E0   8   8   PHP
04:D6E1   8   8   LDA #$23
04:D6E3   8   8   JSL $018000       ; Issue a command before allocation.
04:D6E7   8   8   REP #$20
04:D6E9  16   8   LDA $05
04:D6EB  16   8   STA $0000         ; Set scratch X.
04:D6EE  16   8   LDA $08
04:D6F0  16   8   STA $0002         ; Set scratch Y.
04:D6F3  16   8   LDA #$0508
04:D6F6  16   8   STA $0004
04:D6F9  16   8   BRA $04:D6AF      ; Enter the common allocation after its PHP.
```

### 04:D6AE

Effect allocation using scratch words.

```asm
; Source    M   X   Instruction       Interpretation
04:D6AE  16   8   PHP
04:D6AF  16   8   REP #$10
04:D6B1  16  16   SEP #$20
04:D6B3   8  16   JSL $02D859
04:D6B7   8  16   BNE $04:D6DE      ; An exhausted small pool simply skips this effect.
04:D6B9   8  16   INC $0000,X
04:D6BC   8  16   LDA #$02
04:D6BE   8  16   STA $000A,X       ; Use selector two.
04:D6C1   8  16   LDA $0004
04:D6C4   8  16   STA $0016,X
04:D6C7   8  16   LDA $0005
04:D6CA   8  16   STA $000B,X
04:D6CD   8  16   STZ $0018,X
04:D6D0   8  16   REP #$20
04:D6D2  16  16   LDA $0000
04:D6D5  16  16   STA $0005,X       ; Copy X.
04:D6D8  16  16   LDA $0002
04:D6DB  16  16   STA $0008,X       ; Copy Y without consuming the scratch value.
04:D6DE  16  16   PLP               ; Restore the incoming status.
```

### 04:D6DF

Effect return.

```asm
; Source    M   X   Instruction       Interpretation
04:D6DF  16   8   RTL               ; Resume with caller widths.
```

### 05:AE18

Owner pulse states.

```asm
; Source    M   X   Instruction       Interpretation
05:AE18   8   8   LDX $03
05:AE1A   8   8   JMP ($AE1D,X)     ; Index the pulse sequence by +$03.
```

### 05:AE27

Coupled duration and variant.

```asm
; Source    M   X   Instruction       Interpretation
05:AE27   8   8   JSL $02E13F
05:AE2B   8   8   LDA #$02
05:AE2D   8   8   STA $03
05:AE2F   8   8   LDA #$01
05:AE31   8   8   STA $28           ; Set +$28 to one.
05:AE33   8   8   STA $1F57
05:AE36   8   8   JSL $04BE35
05:AE3A   8   8   AND #$03          ; Limit helper result to 0..3.
05:AE3C   8   8   TAX
05:AE3D   8   8   LDA $EDF6,X       ; Read 180, 140, 100 or 80 from $06:EDF6.
05:AE40   8   8   STA $39
05:AE42   8   8   LDA $EDFA,X       ; Read the corresponding 0, 1, 2 or 3 at $06:EDFA.
05:AE45   8   8   STA $3A           ; Retain this index through the marker.
05:AE47   8   8   LDA #$05
05:AE49   8   8   STA $1F58
05:AE4C   8   8   JSL $04B967
05:AE50   8   8   RTS
```

### 05:AE51

Shield countdown.

```asm
; Source    M   X   Instruction       Interpretation
05:AE51   8   8   JSR $B075
05:AE54   8   8   DEC $39
05:AE56   8   8   BNE $05:AE72      ; Only a post-decrement zero advances.
05:AE58   8   8   LDA #$04
05:AE5A   8   8   STA $03           ; Arm marker wait.
05:AE5C   8   8   LDA $11
05:AE5E   8   8   AND #$FD
05:AE60   8   8   STA $11
05:AE62   8   8   LDA #$1D
05:AE64   8   8   STA $28           ; Restore $1D to +$28.
05:AE66   8   8   STA $1F57
05:AE69   8   8   LDA #$07
05:AE6B   8   8   STA $1F58
05:AE6E   8   8   JSL $04B967
05:AE72   8   8   RTS
```

### 05:AE87

Pulse end wait.

```asm
; Source    M   X   Instruction       Interpretation
05:AE87   8   8   LDA $0F
05:AE89   8   8   BPL $05:AE86      ; Share the preceding return until end.
05:AE8B   8   8   LDA #$08
05:AE8D   8   8   STA $03           ; Advance to recovery.
05:AE8F   8   8   LDA #$06
05:AE91   8   8   STA $1F58
05:AE94   8   8   JSL $04B967
05:AE98   8   8   RTS
```

### 05:AE99

Pulse recovery.

```asm
; Source    M   X   Instruction       Interpretation
05:AE99   8   8   LDA $0F
05:AE9B   8   8   BPL $05:AEB2      ; Wait for the next end.
05:AE9D   8   8   LDA #$3C
05:AE9F   8   8   STA $39           ; Set a 60-update delay.
05:AEA1   8   8   LDA #$08
05:AEA3   8   8   STA $02
05:AEA5   8   8   LDA #$01
05:AEA7   8   8   STA $03
05:AEA9   8   8   LDA #$00
05:AEAB   8   8   STA $1F58
05:AEAE   8   8   JSL $04B967
05:AEB2   8   8   RTS
```

### 80:DB07

Small record scan.

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818
80:DB0C  16   8   TCD
80:DB0D  16   8   SEP #$30
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; The same ID $2E now uses the $F527 table.
80:DB1E   8   8   REP #$21
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020
80:DB24  16   8   CMP #$1D18
80:DB27  16   8   BCC $80:DB0C      ; Stride $20 from $1818 to below $1D18.
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

Filtered small record dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818
80:DB31  16   8   TCD
80:DB32  16   8   SEP #$30
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F
80:DB38   8   8   BPL $80:DB47      ; Only negative activity bytes take the call.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E
80:DB3E   8   8   LDA $0A
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; Use the same small table.
80:DB45   8   8   BRA $80:DB4F
```

### 80:DB47

Filtered continuation.

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; Queue only if flagged.
80:DB4B   8   8   JSL $02D636
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020
80:DB55  16   8   CMP #$1D18
80:DB58  16   8   BCC $80:DB31      ; Advance over the same forty records.
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 80:F68B

Secondary bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F68B   8   8   JSL $01FD2F       ; Enter the distinct small controller.
80:F68F   8   8   RTS               ; Return to its scan.
```

### 01:FD2F

Companion state dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:FD2F   8   8   LDX $01
01:FD31   8   8   JMP ($FD34,X)     ; Select setup or motion.
```

### 01:FD38

Companion subtype.

```asm
; Source    M   X   Instruction       Interpretation
01:FD38   8   8   LDX $0B
01:FD3A   8   8   JMP ($FD3D,X)     ; The constructor sets offset zero.
```

### 01:FD3F

Split by ordinal and variant.

```asm
; Source    M   X   Instruction       Interpretation
01:FD3F   8   8   LDA $03
01:FD41   8   8   AND #$01
01:FD43   8   8   TAX
01:FD44   8   8   LDA $DBBF,X       ; Select $00 or $21 by child parity.
01:FD47   8   8   STA $02
01:FD49   8   8   LDA $03
01:FD4B   8   8   ASL A
01:FD4C   8   8   TAX
01:FD4D   8   8   REP #$20
01:FD4F  16   8   STZ $1A
01:FD51  16   8   LDA $DBC1,X       ; Select paired vertical velocities at $06:DBC1, magnitudes 6, 5, 4 or 3 in 8.8 units.
01:FD54  16   8   STA $1C
01:FD56  16   8   BPL $01:FD5D      ; Nonnegative velocities start eight pixels left.
01:FD58  16   8   LDA #$0008
01:FD5B  16   8   BRA $01:FD60
```

### 01:FD5D

Initial offset.

```asm
; Source    M   X   Instruction       Interpretation
01:FD5D  16   8   LDA #$FFF8
01:FD60  16   8   CLC
01:FD61  16   8   ADC $05
01:FD63  16   8   STA $05           ; Write signed X displacement of eight pixels.
01:FD65  16   8   SEP #$20
01:FD67   8   8   LDA #$02
01:FD69   8   8   STA $01           ; Select motion and fall through after the call.
01:FD6B   8   8   LDA #$08
01:FD6D   8   8   JSL $04B967
```

### 01:FD71

Base horizontal translation.

```asm
; Source    M   X   Instruction       Interpretation
01:FD71   8   8   REP #$30
01:FD73  16  16   LDA $11
01:FD75  16  16   BIT #$0040
01:FD78  16  16   BEQ $01:FD7F      ; Use the same direction bit and step as the pulse.
01:FD7A  16  16   LDA #$0004
01:FD7D  16  16   BRA $01:FD82
```

### 01:FD7F

Linked release test.

```asm
; Source    M   X   Instruction       Interpretation
01:FD7F  16  16   LDA #$FFFC
01:FD82  16  16   CLC
01:FD83  16  16   ADC $05
01:FD85  16  16   STA $05           ; Shift X before reading the parent.
01:FD87  16  16   SEP #$20
01:FD89   8  16   LDX $1E           ; Resolve the pulse by small +$1E.
01:FD8B   8  16   LDA $0001,X
01:FD8E   8  16   SEP #$10
01:FD90   8   8   CMP #$04
01:FD92   8   8   BNE $01:FD98      ; Only exact parent state four retires here. No identity check.
01:FD94   8   8   JML $02D928       ; Tail call small release.
```

### 02:D928

Small record release.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear activity and primary.
02:D92C  16   8   STZ $02
02:D92E  16   8   STZ $0E           ; Clear marker word as well.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 01:FD98

Companion displacement and X steering.

```asm
; Source    M   X   Instruction       Interpretation
01:FD98   8   8   JSL $02D78E       ; Apply the current X and Y velocities after horizontal translation.
01:FD9C   8   8   LDA $02
01:FD9E   8   8   BIT #$01
01:FDA0   8   8   REP #$20
01:FDA2  16   8   BNE $01:FDB0      ; Bit zero chooses the next velocity adjustment.
01:FDA4  16   8   LDA $1A
01:FDA6  16   8   CMP #$FF00
01:FDA9  16   8   BEQ $01:FDC3      ; Reverse at exactly minus one pixel per update.
01:FDAB  16   8   LDA #$FFE0
01:FDAE  16   8   BRA $01:FDBA
```

### 01:FDB0

Positive X steering and common step.

```asm
; Source    M   X   Instruction       Interpretation
01:FDB0  16   8   LDA $1A
01:FDB2  16   8   CMP #$0100
01:FDB5  16   8   BEQ $01:FDCB      ; Reverse at exactly plus one.
01:FDB7  16   8   LDA #$0020
01:FDBA  16   8   CLC
01:FDBB  16   8   ADC $1A
01:FDBD  16   8   STA $1A           ; Store the change of plus or minus 32 subpixels.
01:FDBF  16   8   SEP #$20
01:FDC1   8   8   BRA $01:FDD1
```

### 01:FDC3

Turn toward positive X.

```asm
; Source    M   X   Instruction       Interpretation
01:FDC3  16   8   SEP #$20
01:FDC5   8   8   LDA #$01
01:FDC7   8   8   TSB $02           ; Set bit zero.
01:FDC9   8   8   BRA $01:FDD1
```

### 01:FDCB

Turn toward negative X and choose vertical limit.

```asm
; Source    M   X   Instruction       Interpretation
01:FDCB  16   8   SEP #$20
01:FDCD   8   8   LDA #$01
01:FDCF   8   8   TRB $02           ; Clear bit zero.
01:FDD1   8   8   LDA $03
01:FDD3   8   8   AND #$1E          ; Group adjacent child indexes into pairs.
01:FDD5   8   8   ASL A
01:FDD6   8   8   TAX
01:FDD7   8   8   LDA $02
01:FDD9   8   8   BIT #$02
01:FDDB   8   8   REP #$20
01:FDDD  16   8   BNE $01:FDEB
01:FDDF  16   8   LDA $1C
01:FDE1  16   8   CMP $DBC1,X
01:FDE4  16   8   BEQ $01:FDFE      ; Compare against the negative limit.
01:FDE6  16   8   LDA $DBD1,X       ; Fetch the vertical step from $06:DBD1.
01:FDE9  16   8   BRA $01:FDF5
```

### 01:FDEB

Positive limit and vertical step.

```asm
; Source    M   X   Instruction       Interpretation
01:FDEB  16   8   LDA $1C
01:FDED  16   8   CMP $DBC3,X
01:FDF0  16   8   BEQ $01:FE06      ; At the positive limit clear the direction bit.
01:FDF2  16   8   LDA $DBD3,X
01:FDF5  16   8   CLC
01:FDF6  16   8   ADC $1C
01:FDF8  16   8   STA $1C           ; Velocity step magnitude by pair is 192, 160, 128 or 96 subpixels.
01:FDFA  16   8   SEP #$20
01:FDFC   8   8   BRA $01:FE0C
```

### 01:FDFE

Turn toward positive vertical velocity.

```asm
; Source    M   X   Instruction       Interpretation
01:FDFE  16   8   SEP #$20
01:FE00   8   8   LDA #$02
01:FE02   8   8   TSB $02           ; Set bit one without a velocity change.
01:FE04   8   8   BRA $01:FE0C
```

### 01:FE06

Negative step selection and queue choice.

```asm
; Source    M   X   Instruction       Interpretation
01:FE06  16   8   SEP #$20
01:FE08   8   8   LDA #$02
01:FE0A   8   8   TRB $02           ; Clear bit one.
01:FE0C   8   8   LDA $1D
01:FE0E   8   8   BPL $01:FE14      ; Negative vertical velocity selects queue offset two.
01:FE10   8   8   LDA #$02
01:FE12   8   8   BRA $01:FE16
```

### 01:FE14

Companion view and marker calls.

```asm
; Source    M   X   Instruction       Interpretation
01:FE14   8   8   LDA #$08          ; Nonnegative velocity selects queue offset eight.
01:FE16   8   8   STA $12
01:FE18   8   8   JSL $02D636       ; Check view.
01:FE1C   8   8   JML $04B94A       ; Tail call marker update.
```

## Sources

- `docs/parity/native-dispatch/x3.md`
- `tools/parity/native_dispatch.py`
- `docs/bosses/encounters/X3-VileMkII.md`
- `XSharp.Bosses.X3/VileMkIIShot.cs`
- `XSharp.Bosses.X3/VileMkII.cs`
- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`

## Open questions

- Static comparison only. Actual pool exhaustion, dispatch order between pools, contact and cleanup timing require traces. The companion tests primary four and can miss a parent already cleared to zero.
- The external transitions into primary offsets six through ten, lifetime of inherited +$1F, and complete shared collision response are unresolved. Box labels use the existing encounter interpretation. Absolute tables assume the startup DBR $06 remains in effect.
