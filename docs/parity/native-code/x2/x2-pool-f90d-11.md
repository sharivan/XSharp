# X2 — Charged Bubble Splash emitter, child reservation and final orbit step

The X2 USA weapon pool maps ID $11 to $01:9F1D. A player request produces subtype zero. It can allocate one of seven child subtypes per admitted visit. A successful allocation precedes the $20 debit, even on borrow. All seven motion pointers share 29 two-visit rows. Predecrement shortens the first row by one integration and the terminator adds one using the last speed. Across 58 uninterrupted movement visits, the child travels -5.5 X and -31 screen Y pixels relative to the inherited parent motion. Cleanup follows on the next visit. The pool has no direct stage-placement family.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1F35 | 1 | Controls early and late calls to the pair of pools. Read again before the late pass. | `80:CEAB`, `80:CEF1` |
| WRAM | $1F25 | 1 | Restricted scan gate. The loop reads it again after each slot. | `80:CEB0`, `80:CEF6`, `80:D0AF`, `80:D0DD` |
| Weapon slot at D | +$00 | 1 | Activity byte for scheduler admission. The allocator tests a word including the state. Activation increments the low byte. | `80:D0A8`, `80:D0CA`, `00:DB07`, `01:9F87`, `00:DB69` |
| Weapon slot at D | +$0A | 1 | Local ID $11 selects the same far entry for the initial emitter and its children. | `80:D100`, `08:B923`, `01:9F8E` |
| Weapon slot at D | +$0E | 1 | Presentation status. Restricted fallback needs bit 7. Controller dispatch clears it. | `80:D0D5`, `80:D0FE`, `00:DB6D` |
| Weapon slot at D | +$22 | 2 | Previous integer X captured by full processing. The child reads its parent's copy through X16. | `80:D0F4`, `01:A076` |
| Weapon slot at D | +$24 | 2 | Previous integer Y used to inherit the emitter's vertical delta. | `80:D0F8`, `01:A082` |
| Player at $09D8 | +$33 | 1 | Even weapon selection. The charged $04 case reaches $06:AF6E. | `08:B749`, `08:B74B`, `08:B904`, `08:B906`, `08:B90C` |
| Player at $09D8 | +$35 | 1 | Occupied shot count at $0A0D. Activation increments it. The emitter's state 4 decrements it. | `08:B735`, `01:A010` |
| Player at $09D8 | +$59 | 1 | Request discriminator. Value 4 reaches the charged selector row at $08:B8FC. Cleared at player return. | `08:B73D`, `08:B797`, `08:B8FC` |
| Player at $09D8 | +$7D | 1 | Emitter gate at $0A55. Both exit paths release it. | `01:9F37`, `01:9F56`, `01:A013` |
| WRAM | $1F36 | 1 | A nonzero value removes the emitter before lift, synchronization or replenishment. | `01:9F4A`, `01:9F4D` |
| WRAM | $09FF | 1 | The emitter requires at least one set bit in the low seven player status bits. | `01:9F4F`, `01:9F52`, `01:9F54` |
| WRAM | $09CC | 1 | Only the low nibble gates the periodic request. | `01:9F5D`, `01:9F60` |
| WRAM | $09DA | 1 | State $06 permits the water lift when the material is $0D. | `01:9FFB`, `01:9FFE`, `01:A000` |
| WRAM | $09DD | 2 | Player integer X sampled on setup and every admitted refresh. | `01:9F3C`, `01:9FE6` |
| WRAM | $09E0 | 2 | Player integer Y sampled on setup and after the possible three-pixel adjustment. | `01:9F41`, `01:9FEB`, `01:A004`, `01:A00A` |
| WRAM | $1F64 | 1 | Reservation bitset shared with ordinary bubbles. Bits 1 through 7 map to child subtypes and remain held through burst. | `01:9F74`, `01:915E`, `01:9FA2`, `01:A0F7` |
| WRAM | $1FBC | 2 | Low 14 bits are energy in 1/256 point units. Every successful allocation subtracts 32, clamps on borrow and sets both high flags. | `01:9FC5`, `01:9FC8`, `01:9FCC`, `01:9FD9`, `01:9FDC` |
| Emitter | +$29 | 2 | Two signed probe offsets cleared together before material queries. | `01:9F46`, `01:9FF3` |
| Emitter | +$37 | 1 | Child count. Caps at seven locally. Cleanup accesses it through the child's parent address. | `01:9F35`, `01:9F7B`, `01:9F8A`, `01:A0F2` |
| Weapon slot at D | +$01 | 1 | Even primary state byte. Zero, two and four select emitter states. Children also support six, eight and ten. | `01:9F24`, `01:9F31`, `01:9FD4`, `01:A01A`, `01:A02D`, `01:A0A9`, `01:A0BD`, `01:A0E7` |
| Child | +$02 | 1 | Substate offset zero or two. Orbit delay and burst setup use separate tables. | `01:A08C`, `01:A09B`, `01:A0BF`, `01:A0C1`, `01:A0D4` |
| Weapon slot at D | +$0B | 1 | Zero selects the player-created emitter. Values one to seven come from the bit allocator and select distinct children. | `08:B75B`, `01:9F1D`, `01:9F95`, `01:A04E`, `01:A064`, `01:A0D6` |
| Child | +$0C | 2 | Parent direct-page base stored on spawn. Used for inherited motion and count release. | `01:9FC1`, `01:9FC2`, `01:A070`, `01:A0F0` |
| Weapon slot at D | +$05 | 2 | Integer X. A new child starts eight pixels right of the emitter. Inherited motion adjusts this word before local subpixel motion. | `01:9F3F`, `01:9FE9`, `01:9FBE`, `01:A072`, `01:A07C`, `01:A0AB` |
| Weapon slot at D | +$08 | 2 | Integer Y. A new child starts sixteen pixels below its parent. | `01:9F44`, `01:9FEE`, `01:9FB5`, `01:A07E`, `01:A088`, `01:A0AB` |
| Weapon slot at D | +$30 | 1 | Collision gate. The emitter stores two. Each child stores zero before waiting. | `01:9F33`, `01:A033` |
| Child | +$10 | 1 | Service selector initialized to $FF. | `01:A031` |
| Child | +$11 | 1 | Flag byte initialized from $09E9 masked by $70 then ORed with $06. | `01:A037`, `01:A03A`, `01:A03C`, `01:A03E` |
| Child | +$12 | 1 | Presentation queue byte. Rows start at 2, then switch on movement visits 6, 14, 26, 34, 46 and 54 between 4 and 2. | `01:A035`, `01:A108`, `01:A0B7` |
| Child | +$16 | 1 | Control family $44, used for both initial selection and burst. | `01:A062`, `01:A06A`, `01:A0DC` |
| Child | +$0F | 1 | Burst marker. Checked before the control update, so the update setting bit 7 does not itself schedule retirement. | `01:A0E1`, `01:A0E3`, `01:A0E9` |
| Child | +$18 | 1 | Twice the allocated subtype. Its downstream consumer is outside this handler. | `01:9F98`, `01:9F99` |
| Child | +$1A | 2 | Signed 8.8 horizontal speed from motion row offset two. | `01:A10D`, `01:A10F`, `01:A0AB` |
| Child | +$1C | 2 | Signed 8.8 upward speed from row offset four, subtracted from screen Y. | `01:A113`, `01:A115`, `01:A0AB` |
| Child | +$20 | 2 | Descriptor offset $B83D in data bank $06. | `01:A042`, `01:A045` |
| Child | +$31 | 2 | Service directory offset $9D7A used under the helper's temporary data bank $05. | `01:A047`, `01:A04A`, `01:A0B3` |
| Child | +$37 | 1 | Random predecrement delay 0..63. Zero produces 256 waiting visits, and one produces a single waiting visit. | `01:9FA9`, `01:9FAB`, `01:A095`, `01:A097` |
| Child | +$38 | 1 | One-bit mask retained until primary state ten, independent of the physical slot. | `01:9F9F`, `01:A0F5`, `01:A0F7` |
| Child | +$39 | 2 | Next six-byte row in DB $06. Seven pointers resolve to $B85D. After 29 rows the cursor points at the zero byte $B90B. | `01:A056`, `01:A05B`, `01:A0FE`, `01:A117`, `01:A11D` |
| Child | +$3B | 1 | Predecrement duration. All 29 nonterminal rows load 2. No countdown occurs during the initial wait. | `01:A102`, `01:A09E`, `01:A0A0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:CEB6` | `C2 D0` | `80` | `80:D0C2` | `80:CEB5` | Early restricted pass. |
| `80:CEBB` | `A0 D0` | `80` | `80:D0A0` | `80:CEBA` | Early full pass. |
| `80:CEFC` | `C2 D0` | `80` | `80:D0C2` | `80:CEFB` | Late restricted pass. |
| `80:CF01` | `A0 D0` | `80` | `80:D0A0` | `80:CF00` | Late full pass. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Save position before the shared jump. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Enter after the snapshot. |
| `80:F92F` | `AE F9` | `80` | `80:F9AE` | `80:D104` | $F90D + 2 * $11 in bank $80. This table is independent of stage type IDs. |
| `80:F9AF` | `1D 9F 01` | encoded | `01:9F1D` | `80:F9AE` | Full far operand for charged Bubble Splash. |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Shared physical slot search. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Descriptor and initial debit routine. Its charged lookup is shown separately. |
| `01:9F29` | `2F 9F` | `01` | `01:9F2F` | `01:9F26` | State zero initializes the emitter. |
| `01:9F2B` | `4A 9F` | `01` | `01:9F4A` | `01:9F26` | State two checks the admission gates. |
| `01:9F2D` | `10 A0` | `01` | `01:A010` | `01:9F26` | State four releases both player counters. |
| `01:9F22` | `1A A0` | `01` | `01:A01A` | `01:9F21` | Branch to the child state dispatcher. |
| `01:A01F` | `2B A0` | `01` | `01:A02B` | `01:A01C` | Child zero selects motion and control rows. |
| `01:A021` | `6E A0` | `01` | `01:A06E` | `01:A01C` | State two inherits movement before the delay or orbit update. |
| `01:A023` | `BB A0` | `01` | `01:A0BB` | `01:A01C` | State four resets the burst substate. |
| `01:A025` | `BB A0` | `01` | `01:A0BB` | `01:A01C` | State six shares the burst entry. |
| `01:A027` | `C1 A0` | `01` | `01:A0C1` | `01:A01C` | State eight advances the burst. |
| `01:A029` | `EE A0` | `01` | `01:A0EE` | `01:A01C` | State ten releases this child. |
| `06:B84F` | `5D B8` | `06` | `06:B85D` | `01:A053` | Subtype 1 motion word. DB $06 supplies the bank for both byte loads and indirect reads. |
| `06:B851` | `5D B8` | `06` | `06:B85D` | `01:A053` | Subtype 2 motion word. DB $06 supplies the bank for both byte loads and indirect reads. |
| `06:B853` | `5D B8` | `06` | `06:B85D` | `01:A053` | Subtype 3 motion word. DB $06 supplies the bank for both byte loads and indirect reads. |
| `06:B855` | `5D B8` | `06` | `06:B85D` | `01:A053` | Subtype 4 motion word. DB $06 supplies the bank for both byte loads and indirect reads. |
| `06:B857` | `5D B8` | `06` | `06:B85D` | `01:A053` | Subtype 5 motion word. DB $06 supplies the bank for both byte loads and indirect reads. |
| `06:B859` | `5D B8` | `06` | `06:B85D` | `01:A053` | Subtype 6 motion word. DB $06 supplies the bank for both byte loads and indirect reads. |
| `06:B85B` | `5D B8` | `06` | `06:B85D` | `01:A053` | Subtype 7 motion word. DB $06 supplies the bank for both byte loads and indirect reads. |
| `01:A091` | `95 A0` | `01` | `01:A095` | `01:A08E` | Substate zero counts down without presentation. |
| `01:A093` | `9E A0` | `01` | `01:A09E` | `01:A08E` | Substate two runs the six-byte motion sequence. |
| `01:A0CE` | `D2 A0` | `01` | `01:A0D2` | `01:A0C3` | Select a burst sequence. |
| `01:A0D0` | `E1 A0` | `01` | `01:A0E1` | `01:A0C3` | Test its previous marker before advancing. |
| `01:9F5A` | `67 DB 00` | encoded | `00:DB67` | `01:9F59` | Emitter cancellation. |
| `01:9F6B` | `F3 9F` | `01` | `01:9FF3` | `01:9F6A` | Check water lift before synchronization. |
| `01:9F6E` | `E4 9F` | `01` | `01:9FE4` | `01:9F6D` | Refresh the origin. |
| `01:9F71` | `74 9F` | `01` | `01:9F74` | `01:9F70` | Attempt one child. |
| `01:9F82` | `02 DB 00` | encoded | `00:DB02` | `01:9F81` | Search the physical pool. |
| `01:9F92` | `55 91` | `01` | `01:9155` | `01:9F91` | Allocate the first clear logical bit. |
| `01:9FA6` | `42 CB 08` | encoded | `08:CB42` | `01:9FA5` | Get the delay seed. |
| `01:9FF4` | `5C CB 08` | encoded | `08:CB5C` | `01:9FF3` | Probe the previous center. |
| `01:A017` | `67 DB 00` | encoded | `00:DB67` | `01:A016` | Retire the exhausted emitter. |
| `01:A05E` | `FE A0` | `01` | `01:A0FE` | `01:A05D` | Preload the first row. |
| `01:A06B` | `90 C6 08` | encoded | `08:C690` | `01:A06A` | Start the child control sequence. |
| `01:A0A3` | `FE A0` | `01` | `01:A0FE` | `01:A0A2` | Refresh movement or detect termination. |
| `01:A0AC` | `AF D9 00` | encoded | `00:D9AF` | `01:A0AB` | Integrate including the terminal movement. |
| `01:A0B0` | `73 C6 08` | encoded | `08:C673` | `01:A0AF` | Advance the control countdown. |
| `01:A0B4` | `B8 C9 08` | encoded | `08:C9B8` | `01:A0B3` | Process the pending control byte. |
| `01:A0B8` | `59 D8 00` | encoded | `00:D859` | `01:A0B7` | Present the moving child. |
| `01:A0C7` | `B8 C9 08` | encoded | `08:C9B8` | `01:A0C6` | Process the burst control byte. |
| `01:A0CB` | `59 D8 00` | encoded | `00:D859` | `01:A0CA` | Present the burst. |
| `01:A0DD` | `90 C6 08` | encoded | `08:C690` | `01:A0DC` | Start the burst control sequence. |
| `01:A0EA` | `73 C6 08` | encoded | `08:C673` | `01:A0E9` | Update after checking the marker. |
| `01:A0FB` | `67 DB 00` | encoded | `00:DB67` | `01:A0FA` | Retire after freeing both reservations. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:CEAB

Scheduler before the intervening actor passes.

```asm
; Source    M   X   Instruction       Interpretation
80:CEAB   8   8   LDA $1F35         ; A nonzero gate skips this early weapon scan.
80:CEAE   8   8   BNE $80:CECA
80:CEB0   8   8   LDA $1F25
80:CEB3   8   8   BEQ $80:CEBA      ; Zero selects ordinary processing.
80:CEB5   8   8   JSR $D0C2         ; Enter the restricted scan.
80:CEB8   8   8   BRA $80:CEBD      ; Skip the other call.
```

### 80:CEBA

Early ordinary call.

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0         ; Enter the full scan.
```

### 80:CEF1

Late scheduling alternative.

```asm
; Source    M   X   Instruction       Interpretation
80:CEF1   8   8   LDA $1F35
80:CEF4   8   8   BEQ $80:CF10      ; Skip the late pair if the gate is clear.
80:CEF6   8   8   LDA $1F25
80:CEF9   8   8   BEQ $80:CF00      ; Select full processing on zero.
80:CEFB   8   8   JSR $D0C2         ; Enter the restricted pass.
80:CEFE   8   8   BRA $80:CF03      ; Continue to the following pool.
```

### 80:CF00

Late ordinary call.

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0         ; Use the same full scan.
```

### 80:D0A0

Full pass over nine physical weapon records.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Start at $10D8.
80:D0A5  16   8   TCD               ; D receives the physical slot base.
80:D0A6  16   8   SEP #$30          ; Normalize both registers to bytes on every entry.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Empty slots skip dispatch.
80:D0AC   8   8   JSR $D0F0         ; Save the coordinate snapshot before dispatch.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A changed pass gate can redirect the next advance.
80:D0B4   8   8   REP #$21
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040        ; Add the $40 stride.
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; Stop at $1318 exclusive.
80:D0BF  16   8   SEP #$30          ; Normalize widths on exit.
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8        ; Same first slot.
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30          ; Force byte widths.
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD      ; Skip empty records.
80:D0CE   8   8   BPL $80:D0D5      ; Positive activity bypasses updates.
80:D0D0   8   8   JSR $D0FA         ; Negative activity dispatches without a new position snapshot.
80:D0D3   8   8   BRA $80:D0DD      ; Advance to the pass test.
```

### 80:D0D5

Restricted fallback and stride.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Skip presentation for records missing status bit 7.
80:D0D9   8   8   JSL $00D859       ; Only present the slot.
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; Rejoin ordinary progression when the gate clears.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040        ; Advance $40.
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7      ; Continue below $1318.
80:D0ED  16   8   SEP #$30          ; Restore byte registers.
80:D0EF   8   8   RTS
```

### 80:D0F0

Snapshot and dispatch through the program-bank weapon table.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Preserve integer X.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Preserve integer Y.
80:D0FA  16   8   SEP #$20          ; Shared dispatch entry. Restricted calls arrive with M8 X8.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear presentation bit 7.
80:D100   8   8   LDA $0A           ; Read the slot-local ID.
80:D102   8   8   ASL A             ; Double it for a word offset.
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; Jump through $80:F90D. The selected bridge returns to the outstanding local JSR.
```

### 80:F9AE

Weapon ID $11 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9AE   8   8   JSL $019F1D       ; Far-call the producer or child with D on the weapon record, M8 X8.
80:F9B2   8   8   RTS               ; Return to the scan. A retiring child leaves X16 until the scan resets it.
```

### 08:B711

Initial producer after player occupancy gates.

```asm
; Source    M   X   Instruction       Interpretation
08:B711   8   8   JSL $00DB02       ; A physical slot search returns A8 and X16 on either outcome.
```

### 08:B715

Player activates subtype zero after descriptor lookup.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; Pool full exits before charging.
08:B717   8  16   JSR $B837         ; Request $04 and selection $04 resolve ID $11 in the charged lookup below.
08:B71A   8  16   BEQ $08:B795      ; Abort on failure.
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E         ; Save actor plus one.
08:B720   8  16   JSR $C4E9         ; Call the player setup helper.
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731      ; Skip the conditional cue request.
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549       ; Queue the control request and preserve register widths.
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; A nonzero player gate skips activation.
08:B735   8  16   INC $35           ; Raise player occupancy.
08:B737   8  16   INC $0000,X       ; Activate the selected record.
08:B73A   8  16   STZ $0018,X
08:B73D   8  16   LDA $59
08:B73F   8  16   BEQ $08:B746      ; Skip the secondary byte copy for zero request.
08:B741   8  16   LDA $A9
08:B743   8  16   STA $0018,X
08:B746   8  16   LDY #$0000        ; Default to subtype zero.
08:B749   8  16   LDA $33
08:B74B   8  16   CMP #$0C
08:B74D   8  16   BNE $08:B75A      ; Selection $04 skips the special $0C override.
08:B74F   8  16   LDA $1F35
08:B752   8  16   BEQ $08:B75A
08:B754   8  16   STA $0030,X
08:B757   8  16   LDY #$0001
08:B75A   8  16   TYA
08:B75B   8  16   STA $000B,X       ; Store the emitter subtype.
08:B75E   8  16   LDA $1F1E
08:B761   8  16   AND #$FF
08:B763   8  16   TAY
08:B764   8  16   LDA $AFDB,Y
08:B767   8  16   BEQ $08:B795      ; The $06:AFED pose gate is zero for ID $11.
```

### 08:B795

Finish the player request.

```asm
; Source    M   X   Instruction       Interpretation
08:B795   8  16   SEP #$10          ; Restore byte indices.
08:B797   8   8   STZ $59           ; Reset request.
08:B799   8   8   RTS
```

### 08:B8FC

Charged descriptor selection inside $08:B837 after the resource checks.

```asm
; Source    M   X   Instruction       Interpretation
08:B8FC  16  16   LDA #$000B        ; Charged row bias is eleven.
08:B8FF  16  16   STA $0004
08:B902  16  16   SEP #$20          ; Keep X and Y wide.
08:B904   8  16   LDA $33
08:B906   8  16   LSR A             ; Halve the even selection $04.
08:B907   8  16   CLC
08:B908   8  16   ADC $0004         ; Add eleven to reach index $0D.
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; DB $06 selects $06:AF6E, which reads $11.
08:B90F   8  16   BMI $08:B92D      ; Negative IDs bypass the store.
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; $11 skips the special $20 case.
```

### 08:B923

Install the actor ID and recover its slot base.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Y holds the physical slot.
08:B926   8  16   STZ $0012,X       ; X still holds the lookup index on this branch. This is an absolute indexed scratch write.
08:B929   8  16   LDA $000A,Y       ; Recover ID through Y.
08:B92C   8  16   TYX               ; Restore the slot base to X.
08:B92D   8  16   SEP #$20          ; Return with byte A and wide indices.
08:B92F   8  16   RTS
```

### 00:DB02

Find a zero activity and state word.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30
00:DB04  16  16   LDX #$10D8        ; Test the same pool scanned by the scheduler.
00:DB07  16  16   LDA $0000,X
00:DB0A  16  16   BEQ $00:DAFF      ; A zero word takes the shared success exit.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Add $40.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07      ; Continue through the last base $12D8.
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Exhaustion returns A=1 with Z clear and X16.
00:DB1B   8  16   RTL
```

### 00:DAFF

Return a free slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z together. X remains the word slot address.
00:DB01   8  16   RTL
```

### 01:9F1D

Subtype gate.

```asm
; Source    M   X   Instruction       Interpretation
01:9F1D   8   8   LDX $0B           ; Read subtype as a byte.
01:9F1F   8   8   BEQ $01:9F24      ; Zero continues to the emitter.
01:9F21   8   8   JMP $A01A         ; Any nonzero value selects child logic. The local producer only issues 1 through 7.
```

### 01:9F24

Emitter dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
01:9F24   8   8   LDX $01           ; Use the state byte as an offset.
01:9F26   8   8   JMP ($9F29,X)     ; Read the emitter word in program bank $01.
```

### 01:9F2F

Initialize and immediately execute the admission check.

```asm
; Source    M   X   Instruction       Interpretation
01:9F2F   8   8   LDA #$02
01:9F31   8   8   STA $01           ; Select state two.
01:9F33   8   8   STA $30           ; Set the noncolliding emitter gate to two.
01:9F35   8   8   STZ $37           ; Start the child count at zero.
01:9F37   8   8   INC $0A55         ; Increment the player's +$7D gate.
01:9F3A   8   8   REP #$20
01:9F3C  16   8   LDA $09DD
01:9F3F  16   8   STA $05           ; Copy integer X.
01:9F41  16   8   LDA $09E0
01:9F44  16   8   STA $08           ; Copy integer Y.
01:9F46  16   8   STZ $29           ; Clear both signed material probe offsets.
01:9F48  16   8   SEP #$20          ; Restore byte A.
```

### 01:9F4A

Check cancellation and player status.

```asm
; Source    M   X   Instruction       Interpretation
01:9F4A   8   8   LDA $1F36
01:9F4D   8   8   BNE $01:9F56      ; Nonzero global gate cancels this visit.
01:9F4F   8   8   LDA $09FF
01:9F52   8   8   AND #$7F          ; Ignore the player's high bit.
01:9F54   8   8   BNE $01:9F5D      ; Any low bit admits the emitter.
01:9F56   8   8   DEC $0A55         ; Release only $0A55 on this branch.
01:9F59   8   8   JML $00DB67       ; Tail-call record cleanup.
```

### 01:9F5D

One admitted emitter visit.

```asm
; Source    M   X   Instruction       Interpretation
01:9F5D   8   8   LDA $09CC
01:9F60   8   8   AND #$0F          ; Test the global counter modulo 16.
01:9F62   8   8   BNE $01:9F6A      ; Skip the cue on the other fifteen phases.
01:9F64   8   8   LDA #$40
01:9F66   8   8   JSL $008549       ; Queue one control request.
01:9F6A   8   8   JSR $9FF3         ; Check the previous emitter center before synchronization.
01:9F6D   8   8   JSR $9FE4         ; Refresh from the possibly lifted player.
01:9F70   8   8   JSR $9F74         ; Attempt at most one replacement.
01:9F73   8   8   RTL               ; Return in byte mode.
```

### 01:9F74

Resource checks before allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:9F74   8   8   LDA $1F64
01:9F77   8   8   CMP #$FE
01:9F79   8   8   BEQ $01:9FE3      ; Exact mask $FE means all usable bits set.
01:9F7B   8   8   LDA $37
01:9F7D   8   8   CMP #$07
01:9F7F   8   8   BCS $01:9FE3      ; Seven or more local children suppress another attempt.
01:9F81   8   8   JSL $00DB02       ; Search physical records. Both returns leave A8 X16.
```

### 01:9F85

Allocate and reserve the lowest free logical slot.

```asm
; Source    M   X   Instruction       Interpretation
01:9F85   8  16   BNE $01:9FE1      ; Exhaustion bypasses activation, RNG and debit.
01:9F87   8  16   INC $0000,X       ; Activate the physical record.
01:9F8A   8  16   INC $37           ; Count the child immediately.
01:9F8C   8  16   LDA #$11
01:9F8E   8  16   STA $000A,X       ; Copy ID $11.
01:9F91   8  16   JSR $9155         ; Get Y=1..7 and its one-bit mask while retaining X.
01:9F94   8  16   TYA
01:9F95   8  16   STA $000B,X       ; Store nonzero subtype.
01:9F98   8  16   ASL A
01:9F99   8  16   STA $0018,X       ; Save twice the subtype.
01:9F9C   8  16   LDA $0000
01:9F9F   8  16   STA $0038,X       ; Preserve the reservation mask for cleanup.
01:9FA2   8  16   TSB $1F64         ; Set the shared bit.
01:9FA5   8  16   JSL $08CB42       ; One random sample with P preserved.
01:9FA9   8  16   AND #$3F          ; Keep six bits.
01:9FAB   8  16   STA $0037,X       ; Set the byte delay, including zero.
```

### 01:9FAE

Place the child, link its parent and debit only a successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:9FAE   8  16   REP #$21          ; Widen A and clear carry.
01:9FB0  16  16   LDA $08
01:9FB2  16  16   ADC #$0010
01:9FB5  16  16   STA $0008,X       ; Set integer Y to parent Y plus 16.
01:9FB8  16  16   LDA $05
01:9FBA  16  16   CLC
01:9FBB  16  16   ADC #$0008
01:9FBE  16  16   STA $0005,X       ; Set integer X to parent X plus 8.
01:9FC1  16  16   TDC
01:9FC2  16  16   STA $000C,X       ; Store the current D as the child's parent base.
01:9FC5  16  16   LDA $1FBC
01:9FC8  16  16   AND #$3FFF        ; Keep the low fourteen resource bits.
01:9FCB  16  16   SEC
01:9FCC  16  16   SBC #$0020        ; Debit $20 units.
01:9FCF  16  16   BCS $01:9FD9      ; Exact exhaustion succeeds. Only borrow takes the clamp.
01:9FD1  16  16   LDA #$0004
01:9FD4  16  16   STA $01           ; Write emitter state 4 and clear adjacent substate with a word store.
01:9FD6  16  16   LDA #$0000        ; Clamp the resource to zero after allocating the child.
01:9FD9  16  16   ORA #$C000        ; Set both high flags.
01:9FDC  16  16   STA $1FBC         ; Commit the result.
01:9FDF  16  16   SEP #$20          ; Restore byte A.
```

### 01:9FE1

Join allocation failure and successful setup.

```asm
; Source    M   X   Instruction       Interpretation
01:9FE1   8  16   SEP #$10          ; Restore byte indices. Both early capacity checks jump directly to RTS with byte indices.
01:9FE3   8   8   RTS
```

### 01:9FE4

Sample player position after the lift check.

```asm
; Source    M   X   Instruction       Interpretation
01:9FE4   8   8   REP #$20
01:9FE6  16   8   LDA $09DD
01:9FE9  16   8   STA $05           ; Replace integer X.
01:9FEB  16   8   LDA $09E0
01:9FEE  16   8   STA $08           ; Replace integer Y.
01:9FF0  16   8   SEP #$20          ; Restore byte A.
01:9FF2   8   8   RTS
```

### 01:9FF3

Apply conditional lift before refreshing the emitter.

```asm
; Source    M   X   Instruction       Interpretation
01:9FF3   8   8   JSL $08CB5C       ; Query terrain at the emitter's existing center. The service saves D, X and P.
01:9FF7   8   8   CMP #$0D
01:9FF9   8   8   BNE $01:A00F      ; Require material $0D.
01:9FFB   8   8   LDA $09DA
01:9FFE   8   8   CMP #$06
01:A000   8   8   BNE $01:A00F      ; Require player state $06.
01:A002   8   8   REP #$21          ; Clear carry and select word A.
01:A004  16   8   LDA $09E0
01:A007  16   8   ADC #$FFFD        ; Add -3 to integer screen Y.
01:A00A  16   8   STA $09E0         ; Store the adjusted player coordinate.
01:A00D  16   8   SEP #$20          ; Restore byte A.
01:A00F   8   8   RTS
```

### 01:A010

Resource exhaustion cleanup.

```asm
; Source    M   X   Instruction       Interpretation
01:A010   8   8   DEC $0A0D         ; Release one player shot.
01:A013   8   8   DEC $0A55         ; Release the extra emitter gate.
01:A016   8   8   JML $00DB67       ; Remove the emitter, without iterating its children.
```

### 01:9155

Share the bit allocator with ordinary bubbles.

```asm
; Source    M   X   Instruction       Interpretation
01:9155   8  16   PHX               ; Save the free physical address in word X.
01:9156   8  16   PHP
01:9157   8  16   SEP #$30          ; Temporarily switch to byte indices.
01:9159   8   8   LDA #$02
01:915B   8   8   STA $0000         ; Set the candidate mask to $02 in absolute scratch.
01:915E   8   8   LDA $1F64
01:9161   8   8   LSR A             ; Discard bit zero.
01:9162   8   8   LDY #$01          ; Begin with subtype one.
01:9164   8   8   LSR A
01:9165   8   8   BCC $01:916D      ; Clear carry selects the first free bit.
01:9167   8   8   ASL $0000         ; Advance the one-bit mask.
01:916A   8   8   INY               ; Increment the subtype.
01:916B   8   8   BRA $01:9164      ; Continue scanning.
```

### 01:916D

Restore the caller widths.

```asm
; Source    M   X   Instruction       Interpretation
01:916D   8   8   PLP               ; PLP restores A8 X16 while retaining the zero-extended Y subtype.
```

### 01:916E

Return the physical address.

```asm
; Source    M   X   Instruction       Interpretation
01:916E   8  16   PLX               ; Restore X as a word.
01:916F   8  16   RTS
```

### 01:A01A

Dispatch nonzero subtypes by the primary state byte.

```asm
; Source    M   X   Instruction       Interpretation
01:A01A   8   8   LDX $01           ; Use an unscaled byte offset.
01:A01C   8   8   JMP ($A01F,X)     ; Six words in program bank $01.
```

### 01:A02B

Initialize an independently collidable child.

```asm
; Source    M   X   Instruction       Interpretation
01:A02B   8   8   LDA #$02
01:A02D   8   8   STA $01           ; Start state two.
01:A02F   8   8   LDA #$FF
01:A031   8   8   STA $10           ; Store $FF at +$10.
01:A033   8   8   STZ $30           ; Clear the collision gate even during the hidden delay.
01:A035   8   8   STZ $12           ; Clear the queue selector before the first row.
01:A037   8   8   LDA $09E9
01:A03A   8   8   AND #$70
01:A03C   8   8   ORA #$06
01:A03E   8   8   STA $11           ; Retain player flag bits 4..6 and force bits 1 and 2.
01:A040   8   8   REP #$20
01:A042  16   8   LDA #$B83D
01:A045  16   8   STA $20           ; Install the $06:B83D centered descriptor with 7 by 7 half extents.
01:A047  16   8   LDA #$9D7A
01:A04A  16   8   STA $31           ; Store the separate service directory offset.
01:A04C  16   8   SEP #$20          ; Return to byte A.
```

### 01:A04E

Choose the initial row and the child-specific control selector.

```asm
; Source    M   X   Instruction       Interpretation
01:A04E   8   8   LDA $0B
01:A050   8   8   DEC A             ; Convert subtype 1..7 to a zero-based index.
01:A051   8   8   ASL A             ; Double it for the motion word table.
01:A052   8   8   TAX
01:A053   8   8   LDA $B84F,X       ; Read the low byte in DB $06.
01:A056   8   8   STA $39
01:A058   8   8   LDA $B850,X       ; Read the adjacent high byte.
01:A05B   8   8   STA $3A
01:A05D   8   8   JSR $A0FE         ; Load the first row before the delay starts.
01:A060   8   8   LDA #$44
01:A062   8   8   STA $16           ; Select family $44.
01:A064   8   8   LDX $0B
01:A066   8   8   DEX
01:A067   8   8   LDA $B841,X       ; Use subtype minus one as a byte index without doubling.
01:A06A   8   8   JML $08C690       ; Initialize control fields and return through the bridge. The service restores P and DB.
```

### 01:A06E

Follow the parent's integer movement, including during the initial delay.

```asm
; Source    M   X   Instruction       Interpretation
01:A06E   8   8   REP #$30
01:A070  16  16   LDX $0C           ; Recover the raw parent address as a word.
01:A072  16  16   LDA $0005,X
01:A075  16  16   SEC
01:A076  16  16   SBC $0022,X       ; Subtract the parent's saved X.
01:A079  16  16   CLC
01:A07A  16  16   ADC $05
01:A07C  16  16   STA $05           ; Add that difference to child integer X.
01:A07E  16  16   LDA $0008,X
01:A081  16  16   SEC
01:A082  16  16   SBC $0024,X       ; Repeat for Y.
01:A085  16  16   CLC
01:A086  16  16   ADC $08
01:A088  16  16   STA $08           ; Store integer Y without changing the fraction.
01:A08A  16  16   SEP #$30          ; Restore both byte widths.
01:A08C   8   8   LDX $02
01:A08E   8   8   JMP ($A091,X)     ; Dispatch the substate in bank $01.
```

### 01:A095

Delay measured in eligible child updates.

```asm
; Source    M   X   Instruction       Interpretation
01:A095   8   8   DEC $37           ; Predecrement one byte. Seed zero wraps and requires 256 visits.
01:A097   8   8   BNE $01:A09D      ; Keep waiting until zero.
01:A099   8   8   LDA #$02
01:A09B   8   8   STA $02           ; Switch to substate two.
01:A09D   8   8   RTL               ; Return even on the transition. The first movement follows on the next visit.
```

### 01:A09E

Update the duration before integrating signed speeds.

```asm
; Source    M   X   Instruction       Interpretation
01:A09E   8   8   DEC $3B           ; Decrement the preloaded two-visit duration.
01:A0A0   8   8   BNE $01:A0AB      ; Retain the current speeds if time remains.
01:A0A2   8   8   JSR $A0FE         ; Load another row or return Z set for the zero byte at $06:B90B.
01:A0A5   8   8   BNE $01:A0AB      ; A nonterminal row leaves its advanced cursor nonzero.
01:A0A7   8   8   LDA #$0A
01:A0A9   8   8   STA $01           ; Schedule cleanup without skipping this last integration.
01:A0AB   8   8   JSL $00D9AF       ; Add signed X and subtract signed upward speed in 16.8 position units. First row integrates once, final row three times.
01:A0AF   8   8   JSL $08C673       ; Advance the control countdown.
01:A0B3   8   8   JSL $08C9B8       ; Process pending control changes. Both helpers preserve caller widths.
01:A0B7   8   8   JML $00D859       ; Tail-call presentation with the active queue selector.
```

### 01:A0BB

Common burst path for primary states four and six.

```asm
; Source    M   X   Instruction       Interpretation
01:A0BB   8   8   LDA #$08
01:A0BD   8   8   STA $01           ; Enter state eight.
01:A0BF   8   8   STZ $02           ; Reset the substate and fall through immediately.
01:A0C1   8   8   LDX $02
01:A0C3   8   8   JSR ($A0CE,X)     ; Use the substate word to choose a local returning routine.
01:A0C6   8   8   JSL $08C9B8       ; Process any control change.
01:A0CA   8   8   JML $00D859       ; Present without an orbit integration.
```

### 01:A0D2

Burst setup.

```asm
; Source    M   X   Instruction       Interpretation
01:A0D2   8   8   LDA #$02
01:A0D4   8   8   STA $02           ; Switch the next visit to the marker check.
01:A0D6   8   8   LDX $0B
01:A0D8   8   8   DEX
01:A0D9   8   8   LDA $B848,X       ; Select the burst byte from $06:B848 using subtype minus one.
01:A0DC   8   8   JSL $08C690       ; Reset the control fields. No separate effect allocation occurs here.
01:A0E0   8   8   RTS
```

### 01:A0E1

Burst continuation.

```asm
; Source    M   X   Instruction       Interpretation
01:A0E1   8   8   LDA $0F           ; Read the existing marker.
01:A0E3   8   8   BPL $01:A0E9      ; Nonnegative values leave state eight in place.
01:A0E5   8   8   LDA #$0A
01:A0E7   8   8   STA $01           ; Negative markers schedule state ten.
01:A0E9   8   8   JSL $08C673       ; Advance even when cleanup has just been scheduled.
01:A0ED   8   8   RTS
```

### 01:A0EE

Release both reservations before clearing the slot.

```asm
; Source    M   X   Instruction       Interpretation
01:A0EE   8   8   REP #$10          ; Widen only the indices.
01:A0F0   8  16   LDX $0C           ; Recover the parent base without validating its activity or ID.
01:A0F2   8  16   DEC $0037,X       ; Decrement the original address plus $37 as a byte.
01:A0F5   8  16   LDA $38
01:A0F7   8  16   TRB $1F64         ; Reset the child's one bit.
01:A0FA   8  16   JML $00DB67       ; Tail-call cleanup with A8 X16.
```

### 00:DB67

Shared weapon record retirement.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20          ; Both caller types enter with M8. Emitter X8 and child X16 are preserved.
00:DB69  16   8   STZ $00           ; Clear activity and primary state.
00:DB6B  16   8   STZ $02           ; Clear the two substate bytes.
00:DB6D  16   8   STZ $0E           ; Clear status and marker.
00:DB6F  16   8   STZ $2C           ; Clear the word at +$2C.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL               ; Return through the bridge with byte A and the entering index width.
```

### 01:A0FE

Consume a six-byte motion row from bank $06.

```asm
; Source    M   X   Instruction       Interpretation
01:A0FE   8   8   LDA ($39)         ; Indirect byte load through the slot cursor.
01:A100   8   8   BEQ $01:A121      ; A zero duration returns immediately with Z set and the old speeds unchanged.
01:A102   8   8   STA $3B           ; Store the new duration.
01:A104   8   8   LDY #$01
01:A106   8   8   LDA ($39),Y
01:A108   8   8   STA $12           ; Copy the queue selector.
01:A10A   8   8   INY
01:A10B   8   8   REP #$20
01:A10D  16   8   LDA ($39),Y       ; Load signed X velocity at offset two.
01:A10F  16   8   STA $1A
01:A111  16   8   INY
01:A112  16   8   INY
01:A113  16   8   LDA ($39),Y       ; Load signed upward velocity at offset four.
01:A115  16   8   STA $1C
01:A117  16   8   LDA $39
01:A119  16   8   CLC
01:A11A  16   8   ADC #$0006        ; Advance the word cursor six bytes. Every live cursor here is nonzero.
01:A11D  16   8   STA $39
01:A11F  16   8   SEP #$20          ; Restore byte A without disturbing Z.
01:A121   8   8   RTS               ; Return to setup or the moving substate.
```

## Sources

- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `docs/parity/x2-bubble-splash/README.md`
- `XSharp.Tests/BubbleSplashTests.cs`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- Static ROM review only. The calculated displacement assumes uninterrupted movement, unchanged speed records, no collision transition and no outside writes. It excludes the integer parent deltas and initial offset.
- The writer selecting impact states 4 or 6 and exact scheduling against receivers are outside the reviewed handler. The references to the parent use a raw slot address with no generation check here. Reuse before child retirement needs a trace.
- The reviewed path assumes DB $06 from the engine setup. The transient graphics helper switches DB internally and restores $06. Only queue control and the reference fields are described. The lifecycle meaning of every $1F36 writer remains open.
