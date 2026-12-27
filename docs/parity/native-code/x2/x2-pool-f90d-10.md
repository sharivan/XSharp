# X2 — Charged Crystal Hunter, weapon $10, admission gates and scanline counter boundaries

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. This weapon pool has no direct placement family. With DBR $06, player selection $02 and request $04 choose byte $10 at $06:AF6D, unlike ordinary byte $07 at $06:AF62. A fresh weapon passes 00 -> 06 -> 02 -> 04 -> 0C. The 06 visit already builds the first of 180 updates. On build 180 the controller disables its transfer, releases seven scheduling bytes and arms an alternating global admission gate. Another 240 admitted $04 visits consume the slow timer. $0C then needs a separate admitted visit for normal release. The two lower backward moves preserve the high byte of the last row from the old buffer, a boundary difference from the host word copy.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player direct page | +$33 | 2 | Even selection code. The actor lookup halves the low byte but the base resource lookup reads a word. Selection $0002 is Crystal Hunter. | `08:B856`, `08:B881`, `08:B88A`, `08:B904` |
| Player direct page | +$59 | 1 | Queued request. Its low byte must equal four to select the charged row and debit the surcharge. | `08:B837`, `08:B863`, `08:B8CC`, `08:B8D1` |
| Player direct page | +$35 | 1 | Nonzero blocks the charged selection $02 path. The ordinary activation increments this count after the separate +$3D check. | `08:B84B`, `08:B735` |
| Player direct page | +$AA | 1 | Selection $02 rejects an unsigned value of three or greater before writing the provisional actor. | `08:B85C`, `08:B85E`, `08:B860` |
| ROM bank $06 | $AF61 | 22 | Two rows of eleven actor bytes. The second row starts at $AF6C. Its ordinal one is $10. Row zero ordinal one is $07. The local index is unchecked. | `08:B8FC`, `08:B8FF`, `08:B908`, `08:B90C` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$00 | 1 | Status. The allocator requires a zero word including the next state byte. Normal activation increments the low byte. Bit 7 permits full updates in the restricted loop. | `00:DB07`, `08:B737`, `80:D0A8`, `80:D0CA`, `80:D0CE`, `01:9CF0`, `00:DB69` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$01 | 1 | Even byte offset into seven program-bank words. Setup changes 00 to 06. The first build schedules 02, timeout schedules 04, then 0C precedes release. | `01:9CDB`, `01:9CDD`, `01:9CF8`, `01:9CFF`, `01:9EA1`, `01:9EE8`, `00:DB69` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$0A | 1 | Pool-local actor ID. The player writes a provisional byte and replaces it with the selected actor before activation. The dispatcher doubles it and the local guard compares it directly with $10. | `08:B86A`, `08:B923`, `80:D100`, `80:D102`, `01:9F18`, `01:9F1A` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$0E | 1 | Presentation flag. Restricted records without status bit 7 use its sign for the helper call. Full updates clear its sign first. | `80:D0D5`, `80:D0D7`, `80:D0FE`, `01:9CF4`, `00:DB6D` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$11 | 2 | Temporary 16-bit indirect address $C640 or $C840. DBR $7F selects the bank for ($11),Y. High byte overlaps the earlier candidate clear at +$12. | `08:B87E`, `01:9D9E`, `01:9DEA`, `01:9DFD`, `01:9E01`, `01:9E1F`, `01:9E33`, `01:9E52` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$14 | 2 | Camera Y snapshot used as the center for the entire spread operation. | `01:9DF8`, `01:9E04`, `01:9E1D`, `01:9E30`, `01:9E50` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$22 | 4 | Regular pass saves the two words from +$05 and +$08 in order. Restricted dispatch bypasses this snapshot. | `80:D0F2`, `80:D0F4`, `80:D0F6`, `80:D0F8`, `80:D0D0` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$30 | 1 | Set to six alongside the initial state change. No further reads in this controller. | `01:9CFA` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$37 | 2 | Countdown from sixteen, decremented after expansion. Every sixteenth build injects a pair of center offsets. | `01:9D42`, `01:9E67`, `01:9E69`, `01:9E6E` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$39 | 1 | Bit zero picks the next target. A wide read overlaps +$3A but LSR transfers only bit zero to carry. Eight-bit EOR toggles that bit after each build. | `01:9D51`, `01:9D53`, `01:9E70`, `01:9E72`, `01:9E95`, `01:9E97`, `01:9E99` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$3A | 2 | Expansion countdown. Start at 32, then reload 16 each time. On shared expiries expansion runs before pulse insertion. | `01:9D47`, `01:9DEC`, `01:9DEE`, `01:9DF3` |
| Weapon record at D = $10D8 + $40*i, i=0..8 | +$3C | 1 | Reused timer. It starts at $B4 and already decrements on the state 06 visit. The final build reloads $F0 for state 04. The decrement to zero selects a later cleanup visit. | `01:9D4D`, `01:9E9B`, `01:9EB0`, `01:9ED6`, `01:9EE2`, `01:9EE8` |
| Low WRAM | $1F25 | 7 | Overlapping word stores set or clear all seven bytes including $1F2B. The first byte switches the weapon pool walker after each record. | `01:9D20`, `01:9D23`, `01:9D26`, `01:9D29`, `80:D0AF`, `80:D0DD`, `01:9EC2`, `01:9EC5`, `01:9EC8`, `01:9ECB` |
| Low WRAM | $1F32 | 1 | Disabled if the sign is clear. Starting from $80, each check increments and forces bit 7 high. With mask one and uninterrupted per-visit scheduling, 480 checks admit 240 updates, then another skip and admission precede release. | `01:9EB4`, `00:8F7F`, `00:8F84`, `00:98DB`, `00:98E0`, `01:9EF0`, `01:9CD4` |
| Low WRAM | $1F33 | 1 | Mask initialized to one. Both admission sites test it after updating $1F32. Clearing only the latter disables the mechanism. | `01:9EB9`, `00:8F8A`, `00:98E6` |
| Low WRAM | $1F36 | 1 | Nonzero bypasses the dispatch and clears $1F32 before direct release. No matching normal bookkeeping appears on that path. | `01:9CCF`, `01:9CD2`, `01:9CD4`, `01:9CD7` |
| Low WRAM | $1F4F | 1 | Transition flag. Set to two with the new routine and cleared when the descriptor is disabled. | `01:9D01`, `01:9EA6` |
| Low WRAM | $1F45 | 1 | ID $10 setup increments this byte once. The standard terminal routine decrements it. | `01:9D09`, `01:9EF3` |
| Low WRAM | $0A55 | 1 | Paired increment and decrement on the same ID-specific paths. | `01:9D0C`, `01:9EFB` |
| Low WRAM | $0A7D | 1 | Weapon setup asserts bit 6 through the slow interval. The transition helpers manipulate bit 7 separately. | `01:9D14`, `08:DC90`, `08:DCA9`, `01:9EF8` |
| Low WRAM | $1E60 | 2 | Camera Y. Initialization fills both buffers. Each build refreshes the four central rows and any additional spread and pulse centers from this address. | `01:9F02`, `01:9D88`, `01:9DD4`, `01:9DF5`, `01:9E75`, `01:9E85` |
| Low WRAM | $08D1 | 7 | Descriptor from $06:B7D2. Enable byte followed by mode $42, register $0E, table $00:0902 and indirect bank $7F. The last build clears the enable byte. | `01:9D2F`, `01:9D32`, `01:9D38`, `01:9EA3` |
| Low WRAM | $0952 | 10 | Beginning of a larger staging area. The two commands start at $06:B7D9 and $06:B7E3. When the channel mask is nonzero, the interrupt copies all 80 bytes to $0902. | `01:9D57`, `01:9D60`, `01:9DA3`, `01:9DAC`, `08:831D`, `08:8320`, `08:8326` |
| WRAM bank $7F | $C640 | 448 | First 224-word buffer. Even parity builds this target from the second buffer. The backward shift ends at byte $C7FE, leaving $C7FF from the original copy. | `01:9F0C`, `01:9D6C`, `01:9D78`, `01:9D84`, `01:9D8B`, `01:9D9E` |
| WRAM bank $7F | $C840 | 448 | Second 224-word buffer. Odd parity builds it from the first buffer. The equivalent last high byte is $C9FF. | `01:9F0F`, `01:9DB8`, `01:9DC4`, `01:9DD0`, `01:9DD7`, `01:9DEA` |
| ROM bank $06 | $B7ED | 10 | Five relative word offsets 10, 10, 18, 32, 54 in decimal, measured in bytes from this base. They lead to zero-terminated word runs of lengths 3, 3, 6, 10 and 12 excluding terminators. Nonzero differences one through four select indexes 2, 3, 4, 4. No saturation for larger values. | `01:9E11`, `01:9E16`, `01:9E40`, `01:9E45` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:B712` | `02 DB 00` | encoded | `00:DB02` | `08:B711` | Find a physical weapon slot. |
| `08:B718` | `37 B8` | `08` | `08:B837` | `08:B717` | Resolve the player request and select an actor. |
| `80:D0AD` | `F0 D0` | `80` | `80:D0F0` | `80:D0AC` | Normal entry with the position snapshot. |
| `80:D0D1` | `FA D0` | `80` | `80:D0FA` | `80:D0D0` | Restricted entry with no snapshot. |
| `80:F92D` | `A9 F9` | `80` | `80:F9A9` | `80:D104` | Program-bank entry for doubled ID $10. Bank $80 is the assigned LoROM mirror of $00 here. |
| `80:F9AA` | `CF 9C 01` | encoded | `01:9CCF` | `80:F9A9` | Charged weapon $10 long-call operand. |
| `01:9CE0` | `EE 9C` | `01` | `01:9CEE` | `01:9CDD` | Program-bank routine 00 marks the record and arms 06. |
| `01:9CE2` | `4F 9D` | `01` | `01:9D4F` | `01:9CDD` | Program-bank routine 02 builds a scanline update. |
| `01:9CE4` | `D1 9E` | `01` | `01:9ED1` | `01:9CDD` | Program-bank routine 04 counts admitted visits. |
| `01:9CE6` | `FD 9C` | `01` | `01:9CFD` | `01:9CDD` | Program-bank routine 06 initializes and falls through to the first update. |
| `01:9CE8` | `EB 9E` | `01` | `01:9EEB` | `01:9CDD` | Program-bank routine 08 aliases teardown. |
| `01:9CEA` | `EB 9E` | `01` | `01:9EEB` | `01:9CDD` | Program-bank routine 0A aliases teardown. |
| `01:9CEC` | `EB 9E` | `01` | `01:9EEB` | `01:9CDD` | Program-bank routine 0C is selected on timeout. |
| `01:9CD8` | `67 DB 00` | encoded | `00:DB67` | `01:9CD7` | Immediate interruption release. |
| `01:9D05` | `18 9F` | `01` | `01:9F18` | `01:9D04` | Setup ID comparison. |
| `01:9D1A` | `64 DC 08` | encoded | `08:DC64` | `01:9D19` | Enter the restricted phase. |
| `01:9D3D` | `02 9F` | `01` | `01:9F02` | `01:9D3C` | Initialize both buffers. |
| `01:9EAA` | `18 9F` | `01` | `01:9F18` | `01:9EA9` | End-of-transition ID comparison. |
| `01:9EBF` | `9C DC 08` | encoded | `08:DC9C` | `01:9EBE` | Leave the restricted phase. |
| `01:9ED2` | `18 9F` | `01` | `01:9F18` | `01:9ED1` | Timer ID comparison. |
| `01:9EDF` | `49 85 00` | encoded | `00:8549` | `01:9EDE` | Common request queue entry. |
| `01:9EEC` | `18 9F` | `01` | `01:9F18` | `01:9EEB` | Release ID comparison. |
| `01:9EFF` | `67 DB 00` | encoded | `00:DB67` | `01:9EFE` | Terminal tail release. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8F7A

Main admission check.

```asm
; Source    M   X   Instruction       Interpretation
00:8F7A   8   8   LDA $1F32
00:8F7D   8   8   BPL $00:8F92      ; Gate disabled when bit 7 is clear.
00:8F7F   8   8   INC $1F32         ; Otherwise advance the byte before testing.
00:8F82   8   8   LDA #$80
00:8F84   8   8   TSB $1F32         ; Reassert bit 7 even on wraparound.
00:8F87   8   8   LDA $1F32
00:8F8A   8   8   AND $1F33         ; Mask one tests the low bit.
00:8F8D   8   8   BEQ $00:8F92      ; Even values proceed. Gate $80 therefore skips the first opportunity.
00:8F8F   8   8   JMP $8FDB         ; Odd values jump over the normal path.
```

### 00:98D6

Alternate admission check.

```asm
; Source    M   X   Instruction       Interpretation
00:98D6   8   8   LDA $1F32
00:98D9   8   8   BPL $00:98EE      ; Proceed immediately if disabled.
00:98DB   8   8   INC $1F32         ; Increment the same byte.
00:98DE   8   8   LDA #$80
00:98E0   8   8   TSB $1F32         ; Keep bit 7 asserted.
00:98E3   8   8   LDA $1F32
00:98E6   8   8   AND $1F33
00:98E9   8   8   BEQ $00:98EE      ; A clear masked result continues normally.
00:98EB   8   8   JMP $9947         ; Otherwise take this path-specific skip.
```

### 00:DAFF

Return a free slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and M, leaving X16 and the candidate pointer intact.
00:DB01   8  16   RTL
```

### 00:DB02

Search nine 64-byte records.

```asm
; Source    M   X   Instruction       Interpretation
00:DB02   8   8   REP #$30          ; Force both widths to sixteen.
00:DB04  16  16   LDX #$10D8
00:DB07  16  16   LDA $0000,X       ; Check status and routine together as a word.
00:DB0A  16  16   BEQ $00:DAFF      ; Both bytes zero select this record.
00:DB0C  16  16   TXA
00:DB0D  16  16   CLC
00:DB0E  16  16   ADC #$0040        ; Step to the next base.
00:DB11  16  16   TAX
00:DB12  16  16   CPX #$1318
00:DB15  16  16   BCC $00:DB07      ; Search through $12D8 inclusive.
00:DB17  16  16   SEP #$20
00:DB19   8  16   LDA #$01          ; Failure returns A=1 and Z clear at M8/X16.
00:DB1B   8  16   RTL
```

### 00:DB67

Common partial weapon release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear status and routine together after REP #$20.
00:DB6B  16   8   STZ $02           ; Clear +$02 and +$03.
00:DB6D  16   8   STZ $0E           ; Clear the presentation word.
00:DB6F  16   8   STZ $2C           ; Clear +$2C and +$2D. The parity and timer bytes are outside these stores.
00:DB71  16   8   SEP #$20          ; Restore M8 with X still eight before RTL.
00:DB73   8   8   RTL
```

### 01:9CCF

Interrupt test before the state lookup.

```asm
; Source    M   X   Instruction       Interpretation
01:9CCF   8   8   LDA $1F36         ; The bridge delivers M8/X8. Read the global interruption byte.
01:9CD2   8   8   BEQ $01:9CDB      ; Zero permits state processing.
01:9CD4   8   8   STZ $1F32         ; Otherwise clear the admission gate, bypassing the usual state-specific teardown.
01:9CD7   8   8   JML $00DB67       ; Tail jump to the common release. Its RTL returns directly to the bridge.
```

### 01:9CDB

Select an even routine byte.

```asm
; Source    M   X   Instruction       Interpretation
01:9CDB   8   8   LDX $01           ; Load the byte offset without doubling it.
01:9CDD   8   8   JMP ($9CE0,X)     ; Read a bank $01 word. Seven slots precede the first handler and there is no local bounds test.
```

### 01:9CEE

State 00, arm the restricted-pass flag.

```asm
; Source    M   X   Instruction       Interpretation
01:9CEE   8   8   LDA #$80
01:9CF0   8   8   TSB $00           ; Set status bit 7 without replacing the occupancy bits.
01:9CF2   8   8   STZ $28           ; Clear this local byte. Its subsequent use lies outside the handler.
01:9CF4   8   8   STZ $0E           ; Clear the presentation byte.
01:9CF6   8   8   LDA #$06
01:9CF8   8   8   STA $01           ; Schedule state 06 on the next visit.
01:9CFA   8   8   STA $30           ; Also store six in +$30. The clocks are still untouched.
01:9CFC   8   8   RTL
```

### 01:9CFD

State 06, assert global restrictions for ID $10.

```asm
; Source    M   X   Instruction       Interpretation
01:9CFD   8   8   LDA #$02
01:9CFF   8   8   STA $01           ; Schedule state 02 before the first build.
01:9D01   8   8   STA $1F4F         ; Publish byte two to the global transition flag.
01:9D04   8   8   JSR $9F18         ; Return the comparison flags at M8/X8.
01:9D07   8   8   BNE $01:9D2C      ; Other IDs skip the restricted-phase side effects.
01:9D09   8   8   INC $1F45         ; Increment $1F45 and the separate $0A55 byte.
01:9D0C   8   8   INC $0A55
01:9D0F   8   8   DEC $0A0D         ; Decrement $0A0D. This entry does not reverse that write.
01:9D12   8   8   LDA #$40
01:9D14   8   8   TSB $0A7D         ; Set bit 6. Normal teardown clears it.
01:9D17   8   8   REP #$30
01:9D19  16  16   JSL $08DC64       ; Call at M16/X16. Both exits of $08:DC64 restore P.
01:9D1D  16  16   LDA #$0101
01:9D20  16  16   STA $1F25         ; Write $0101 at $1F25, $1F27, $1F29 and $1F2A.
01:9D23  16  16   STA $1F27
01:9D26  16  16   STA $1F29
01:9D29  16  16   STA $1F2A         ; The last two words overlap. The result is seven consecutive $01 bytes.
```

### 01:9D2C

Both paths initialize the transfer and three clocks.

```asm
; Source    M   X   Instruction       Interpretation
01:9D2C  16  16   REP #$30          ; The ID $10 fallthrough is wide. This REP also normalizes the narrow branch from $9D07.
01:9D2E  16  16   PHB
01:9D2F  16  16   LDX #$B7D2
01:9D32  16  16   LDY #$08D1
01:9D35  16  16   LDA #$0006
01:9D38  16  16   MVN $06,$00       ; Move seven bytes $06:B7D2 -> $00:08D1. Descriptor enables mode $42 to B-bus $0E with table $00:0902 and indirect bank $7F.
01:9D3B  16  16   PLB               ; Restore DBR after the block move.
01:9D3C  16  16   JSR $9F02         ; Fill both buffers. The helper returns wide with DBR $06.
01:9D3F  16  16   LDA #$0010
01:9D42  16  16   STA $37           ; Pulse every 16 builds.
01:9D44  16  16   LDA #$0020
01:9D47  16  16   STA $3A           ; First expansion on build 32.
01:9D49  16  16   SEP #$30          ; Return to byte widths.
01:9D4B   8   8   LDA #$B4
01:9D4D   8   8   STA $3C           ; Seed 180 and immediately fall through to build one.
```

### 01:9D4F

State 02, low parity selects $7F:C640.

```asm
; Source    M   X   Instruction       Interpretation
01:9D4F   8   8   REP #$30
01:9D51  16  16   LDA $39           ; Read a word crossing into +$3A. Only bit zero reaches carry.
01:9D53  16  16   LSR A
01:9D54  16  16   BCS $01:9DA2      ; Set carry selects the other target.
01:9D56  16  16   PHB
01:9D57  16  16   LDX #$B7D9
01:9D5A  16  16   LDY #$0952
01:9D5D  16  16   LDA #$0009
01:9D60  16  16   MVN $06,$00       ; Move ten control bytes from $06:B7D9 to $00:0952. The descriptor references $0902, a separate table.
01:9D63  16  16   LDX #$C840
01:9D66  16  16   LDY #$C640
01:9D69  16  16   LDA #$01BF
01:9D6C  16  16   MVN $7F,$7F       ; Seed all 448 bytes from the alternate buffer at $7F:C840.
01:9D6F  16  16   LDX #$C644
01:9D72  16  16   LDY #$C640
01:9D75  16  16   LDA #$00DB
01:9D78  16  16   MVN $7F,$7F       ; Move 220 bytes forward, offset $004..$0DF to $000..$0DB.
01:9D7B  16  16   LDX #$C7FA
01:9D7E  16  16   LDY #$C7FE
01:9D81  16  16   LDA #$00DB
01:9D84  16  16   MVP $7F,$7F       ; Move 220 bytes backward, offset $1BA..$0DF to $1BE..$0E3. Offset $1BF retains the old high byte.
01:9D87  16  16   PLB               ; Recover DBR after the two destination banks.
01:9D88  16  16   LDA $1E60
01:9D8B  16  16   STA $7FC71C       ; Write camera Y to four center words, rows 110 through 113. This also replaces byte $0E3.
01:9D8F  16  16   STA $7FC71E
01:9D93  16  16   STA $7FC720
01:9D97  16  16   STA $7FC722
01:9D9B  16  16   LDA #$C640
01:9D9E  16  16   STA $11           ; Set the local indirect address to $C640.
01:9DA0  16  16   BRA $01:9DEC      ; Join the spread clock.
```

### 01:9DA2

High parity selects $7F:C840.

```asm
; Source    M   X   Instruction       Interpretation
01:9DA2  16  16   PHB
01:9DA3  16  16   LDX #$B7E3
01:9DA6  16  16   LDY #$0952
01:9DA9  16  16   LDA #$0009
01:9DAC  16  16   MVN $06,$00       ; Copy the other ten-byte command from $06:B7E3 to $00:0952.
01:9DAF  16  16   LDX #$C640
01:9DB2  16  16   LDY #$C840
01:9DB5  16  16   LDA #$01BF
01:9DB8  16  16   MVN $7F,$7F       ; Copy 224 words from $7F:C640 to $7F:C840.
01:9DBB  16  16   LDX #$C844
01:9DBE  16  16   LDY #$C840
01:9DC1  16  16   LDA #$00DB
01:9DC4  16  16   MVN $7F,$7F       ; Shift the upper side by four bytes.
01:9DC7  16  16   LDX #$C9FA
01:9DCA  16  16   LDY #$C9FE
01:9DCD  16  16   LDA #$00DB
01:9DD0  16  16   MVP $7F,$7F       ; The same backward byte endpoints now leave $7F:C9FF unchanged after the seed.
01:9DD3  16  16   PLB               ; Restore DBR.
01:9DD4  16  16   LDA $1E60
01:9DD7  16  16   STA $7FC91C       ; Refresh the same four center words at $7F:C91C..C923.
01:9DDB  16  16   STA $7FC91E
01:9DDF  16  16   STA $7FC920
01:9DE3  16  16   STA $7FC922
01:9DE7  16  16   LDA #$C840
01:9DEA  16  16   STA $11           ; Set +$11 to $C840 before the common clocks.
```

### 01:9DEC

Expand above center when the word clock expires.

```asm
; Source    M   X   Instruction       Interpretation
01:9DEC  16  16   DEC $3A
01:9DEE  16  16   BNE $01:9E67      ; If the clock remains nonzero, skip straight to pulse processing.
01:9DF0  16  16   LDA #$0010
01:9DF3  16  16   STA $3A           ; Reload 16 on expiry, so expansion starts one pulse period later than injection.
01:9DF5  16  16   LDA $1E60
01:9DF8  16  16   STA $14           ; Cache camera Y for both directions.
01:9DFA  16  16   PEA $067F
01:9DFD  16  16   PLB               ; PEA $067F supplies DBR $7F now and $06 for the later PLB.
01:9DFE  16  16   LDY #$00DE
01:9E01  16  16   LDA ($11),Y       ; Begin at row 111 and read a word in the selected buffer.
01:9E03  16  16   SEC
01:9E04  16  16   SBC $14
01:9E06  16  16   BEQ $01:9E29      ; Skip an unchanged row.
01:9E08  16  16   CMP #$0004
01:9E0B  16  16   BCC $01:9E0E      ; For unsigned row minus camera below four, increment before doubling. Higher differences pass through DEC and INC unchanged.
01:9E0D  16  16   DEC A
01:9E0E  16  16   INC A
01:9E0F  16  16   ASL A
01:9E10  16  16   TAX
01:9E11  16  16   LDA $06B7ED,X     ; Use twice the selector as an index into word offsets relative to $06:B7ED.
01:9E15  16  16   TAX
01:9E16  16  16   LDA $06B7ED,X     ; Use that byte displacement from the same base to read a run.
01:9E1A  16  16   BEQ $01:9E29      ; A zero terminator advances another row.
01:9E1C  16  16   CLC
01:9E1D  16  16   ADC $14
01:9E1F  16  16   STA ($11),Y       ; Store camera plus the current run word.
01:9E21  16  16   DEY
01:9E22  16  16   DEY
01:9E23  16  16   BMI $01:9E2D      ; Crossing the top edge enters the lower pass immediately.
01:9E25  16  16   INX
01:9E26  16  16   INX
01:9E27  16  16   BRA $01:9E16      ; Continue the run in two-byte steps.
```

### 01:9E29

Skip an upper row or expand below center.

```asm
; Source    M   X   Instruction       Interpretation
01:9E29  16  16   DEY
01:9E2A  16  16   DEY
01:9E2B  16  16   BPL $01:9E01      ; Continue upward while Y is nonnegative.
01:9E2D  16  16   LDY #$00E0        ; Start the lower pass at byte offset 224, row 112.
01:9E30  16  16   LDA $14
01:9E32  16  16   SEC
01:9E33  16  16   SBC ($11),Y       ; Compute camera minus row, reversing the upper subtraction.
01:9E35  16  16   BEQ $01:9E5F      ; Zero difference skips a word.
01:9E37  16  16   CMP #$0004
01:9E3A  16  16   BCC $01:9E3D      ; Use the same unsigned selector transformation.
01:9E3C  16  16   DEC A
01:9E3D  16  16   INC A
01:9E3E  16  16   ASL A
01:9E3F  16  16   TAX
01:9E40  16  16   LDA $06B7ED,X     ; Fetch a byte offset from the common bank $06 table.
01:9E44  16  16   TAX
01:9E45  16  16   LDA $06B7ED,X
01:9E49  16  16   BEQ $01:9E5F      ; A zero ends the run.
01:9E4B  16  16   EOR #$FFFF        ; Negate the run word in sixteen bits.
01:9E4E  16  16   INC A
01:9E4F  16  16   CLC
01:9E50  16  16   ADC $14
01:9E52  16  16   STA ($11),Y       ; Write camera minus run word through DBR $7F.
01:9E54  16  16   INY
01:9E55  16  16   INY
01:9E56  16  16   CPY #$01C0
01:9E59  16  16   BPL $01:9E66      ; Stop before offset $01C0.
01:9E5B  16  16   INX
01:9E5C  16  16   INX
01:9E5D  16  16   BRA $01:9E45      ; Read the next word in the same run.
```

### 01:9E5F

Advance a lower row, then test pulse timing.

```asm
; Source    M   X   Instruction       Interpretation
01:9E5F  16  16   INY
01:9E60  16  16   INY
01:9E61  16  16   CPY #$01C0
01:9E64  16  16   BMI $01:9E30      ; Continue while Y remains below 448.
01:9E66  16  16   PLB               ; Only the expansion path pops $06 into DBR.
01:9E67  16  16   DEC $37
01:9E69  16  16   BNE $01:9E93      ; A nonzero pulse clock skips center injection.
01:9E6B  16  16   LDA #$0010
01:9E6E  16  16   STA $37           ; Reload 16 after each injection.
01:9E70  16  16   LDA $39
01:9E72  16  16   LSR A
01:9E73  16  16   BCS $01:9E85      ; Use the same parity bit as the copy.
01:9E75  16  16   LDA $1E60
01:9E78  16  16   INC A
01:9E79  16  16   STA $7FC71E       ; Inject camera plus one into row 111.
01:9E7D  16  16   DEC A
01:9E7E  16  16   DEC A
01:9E7F  16  16   STA $7FC720       ; Inject camera minus one into row 112.
01:9E83  16  16   BRA $01:9E93      ; Join the byte timer logic.
```

### 01:9E85

Inject the opposite buffer.

```asm
; Source    M   X   Instruction       Interpretation
01:9E85  16  16   LDA $1E60
01:9E88  16  16   INC A
01:9E89  16  16   STA $7FC91E       ; Set $7F:C91E to camera plus one.
01:9E8D  16  16   DEC A
01:9E8E  16  16   DEC A
01:9E8F  16  16   STA $7FC920       ; Set $7F:C920 to camera minus one.
```

### 01:9E93

Finish each build, then switch the last one to slow admission.

```asm
; Source    M   X   Instruction       Interpretation
01:9E93  16  16   SEP #$30          ; Force M8/X8 before the parity write.
01:9E95   8   8   LDA $39
01:9E97   8   8   EOR #$01
01:9E99   8   8   STA $39           ; Toggle only bit 0 of this byte. The adjacent clock remains intact.
01:9E9B   8   8   DEC $3C
01:9E9D   8   8   BNE $01:9ED0      ; Return unless this was build 180.
01:9E9F   8   8   LDA #$04
01:9EA1   8   8   STA $01           ; Install state 04.
01:9EA3   8   8   STZ $08D1         ; Disable the descriptor even though the final build already ran.
01:9EA6   8   8   STZ $1F4F         ; Clear the transition flag.
01:9EA9   8   8   JSR $9F18         ; Retest the actor byte.
01:9EAC   8   8   BNE $01:9ED0      ; Other IDs bypass the new timer and scheduling setup.
01:9EAE   8   8   LDA #$F0
01:9EB0   8   8   STA $3C           ; Reuse +$3C for 240 admitted visits.
01:9EB2   8   8   LDA #$80
01:9EB4   8   8   STA $1F32         ; Set the sign gate.
01:9EB7   8   8   LDA #$01
01:9EB9   8   8   STA $1F33         ; Use a parity mask of one.
01:9EBC   8   8   REP #$20
01:9EBE  16   8   JSL $08DC9C       ; Call at M16/X8. PHP and PLP preserve that combination.
01:9EC2  16   8   STZ $1F25         ; Clear the same four overlapping words written during setup.
01:9EC5  16   8   STZ $1F27
01:9EC8  16   8   STZ $1F29
01:9ECB  16   8   STZ $1F2A
01:9ECE  16   8   SEP #$20          ; Restore M8. Every branch to RTL has X8 as well.
01:9ED0   8   8   RTL
```

### 01:9ED1

State 04, count admitted visits.

```asm
; Source    M   X   Instruction       Interpretation
01:9ED1   8   8   JSR $9F18         ; Only ID $10 owns this timer.
01:9ED4   8   8   BNE $01:9EE6      ; Other IDs go directly to the terminal state selection.
01:9ED6   8   8   LDA $3C
01:9ED8   8   8   AND #$3F
01:9EDA   8   8   BNE $01:9EE2      ; Test before decrement. Skip the request for a nonzero remainder modulo 64.
01:9EDC   8   8   LDA #$45
01:9EDE   8   8   JSL $008549       ; Queue control request $45 at old counts $C0, $80 and $40. The callee saves status and both indexes.
01:9EE2   8   8   DEC $3C           ; Decrement once per admitted visit, including request visits.
01:9EE4   8   8   BNE $01:9EEA      ; Nonzero keeps state 04.
01:9EE6   8   8   LDA #$0C
01:9EE8   8   8   STA $01           ; Select $0C on zero. The release is deferred.
01:9EEA   8   8   RTL
```

### 01:9EEB

Terminal offsets 08, 0A and 0C.

```asm
; Source    M   X   Instruction       Interpretation
01:9EEB   8   8   JSR $9F18
01:9EEE   8   8   BNE $01:9EFE      ; Skip the global bookkeeping for other actors.
01:9EF0   8   8   STZ $1F32         ; Clear the admission gate. The mask byte is left alone.
01:9EF3   8   8   DEC $1F45         ; Undo the increment at $9D09.
01:9EF6   8   8   LDA #$40
01:9EF8   8   8   TRB $0A7D         ; Remove only bit 6.
01:9EFB   8   8   DEC $0A55         ; Balance the increment at $9D0C.
01:9EFE   8   8   JML $00DB67       ; Tail jump through the common release to the original long return.
```

### 01:9F02

Fill both 224-word buffers from the same camera word.

```asm
; Source    M   X   Instruction       Interpretation
01:9F02  16  16   LDA $1E60         ; Take one camera sample at M16/X16.
01:9F05  16  16   PEA $067F
01:9F08  16  16   PLB               ; Select DBR $7F using the low byte of the pushed constant.
01:9F09  16  16   LDX #$01BE
01:9F0C  16  16   STA $C640,X       ; Write the first buffer at even offsets from $1BE down through zero.
01:9F0F  16  16   STA $C840,X       ; Do the same for the other buffer.
01:9F12  16  16   DEX
01:9F13  16  16   DEX
01:9F14  16  16   BPL $01:9F0C      ; Continue while X is nonnegative.
01:9F16  16  16   PLB               ; The remaining pushed byte sets DBR to $06. RTS leaves both widths wide.
01:9F17  16  16   RTS
```

### 01:9F18

Local ID guard.

```asm
; Source    M   X   Instruction       Interpretation
01:9F18   8   8   LDA $0A           ; Read the current weapon byte.
01:9F1A   8   8   CMP #$10          ; Return Z set for $10 without changing either width.
01:9F1C   8   8   RTS
```

### 08:8314

Interrupt-side table publication, runtime $7E:2314.

Executed from `7E:2314` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8314  7E:2314   8   8   LDA $C4           ; Use the channel mask, distinct from the single descriptor enable at $08D1.
08:8316  7E:2316   8   8   STA $420C         ; Publish to $420C.
08:8319  7E:2319   8   8   BEQ $08:832B      ; Without an enabled channel, skip the copy.
08:831B  7E:231B   8   8   REP #$30
08:831D  7E:231D  16  16   LDX #$0952
08:8320  7E:2320  16  16   LDY #$0902
08:8323  7E:2323  16  16   LDA #$004F
08:8326  7E:2326  16  16   MVN $00,$00       ; Copy 80 bytes from $00:0952 to $00:0902, including the ten-byte command staged by this weapon.
08:8329  7E:2329  16  16   SEP #$30          ; Restore both byte widths.
```

### 08:B711

Player allocation request.

```asm
; Source    M   X   Instruction       Interpretation
08:B711   8   8   JSL $00DB02       ; The physical search returns M8/X16 from both exits. The player caller enters at M8/X8.
```

### 08:B715

Check physical slot and selector results before activation.

```asm
; Source    M   X   Instruction       Interpretation
08:B715   8  16   BNE $08:B795      ; A full pool sets Z clear and bypasses the selector.
08:B717   8  16   JSR $B837         ; The selector keeps a 16-bit candidate address. Its accepted ordinary actor path ends with TYX and SEP #$20.
08:B71A   8  16   BEQ $08:B795      ; Reject a zero result before ordinary activation.
08:B71C   8  16   INC A
08:B71D   8  16   STA $1F1E         ; Publish the incremented byte.
08:B720   8  16   JSR $C4E9         ; Call the player helper before testing +$87.
08:B723   8  16   BIT $87
08:B725   8  16   BVC $08:B731      ; Bit 6 clear skips the request.
08:B727   8  16   LDA #$40
08:B729   8  16   TRB $87
08:B72B   8  16   LDA #$03
08:B72D   8  16   JSL $008549       ; Submit request byte $03. The common queue routine saves P, X and Y.
08:B731   8  16   LDA $3D
08:B733   8  16   BNE $08:B795      ; A separate nonzero player +$3D gate can bypass both increments.
08:B735   8  16   INC $35           ; Count one active player action.
08:B737   8  16   INC $0000,X       ; Activate the candidate record through wide X.
```

### 08:B837

Reject busy charged requests.

```asm
; Source    M   X   Instruction       Interpretation
08:B837   8  16   LDA $59
08:B839   8  16   BEQ $08:B856      ; Requests zero and one skip the second occupancy check.
08:B83B   8  16   CMP #$01
08:B83D   8  16   BEQ $08:B856
08:B83F   8  16   LDA $33
08:B841   8  16   BEQ $08:B856      ; Selection zero also bypasses it.
08:B843   8  16   CMP #$04
08:B845   8  16   BEQ $08:B856
08:B847   8  16   CMP #$0E
08:B849   8  16   BEQ $08:B856      ; Selections $04 and $0E are exempt. Charged $02 must pass both tests.
08:B84B   8  16   LDA $35
08:B84D   8  16   BNE $08:B853      ; A nonzero active count rejects.
08:B84F   8  16   LDA $7D
08:B851   8  16   BEQ $08:B856      ; Only a clear +$7D advances on this path.
08:B853   8  16   LDA #$00          ; Return Z set with M8/X16.
08:B855   8  16   RTS
```

### 08:B856

Selection $02 adds a count test before writing the provisional actor.

```asm
; Source    M   X   Instruction       Interpretation
08:B856   8  16   LDA $33
08:B858   8  16   CMP #$02
08:B85A   8  16   BNE $08:B862      ; Other selections bypass this extra gate.
08:B85C   8  16   LDA $AA
08:B85E   8  16   CMP #$03
08:B860   8  16   BCS $08:B853      ; Reject unsigned +$AA of three or more.
08:B862   8  16   TXY               ; Retain the record in Y before reusing X.
08:B863   8  16   LDA $59
08:B865   8  16   LSR A
08:B866   8  16   TAX
08:B867   8  16   LDA $AF22,X       ; Read the request-indexed provisional byte. The allocator left the hidden high accumulator byte clear.
08:B86A   8  16   STA $000A,Y       ; Publish provisionally even though the energy check may still fail.
08:B86D   8  16   BNE $08:B87C      ; Only a zero value can be replaced by six.
08:B86F   8  16   LDA $55
08:B871   8  16   BEQ $08:B87C
08:B873   8  16   LDA $63
08:B875   8  16   BNE $08:B87C
08:B877   8  16   LDA #$06
08:B879   8  16   STA $000A,Y       ; Replace it for nonzero +$55 and zero +$63.
08:B87C   8  16   LDA #$00
08:B87E   8  16   STA $0012,Y       ; Clear the candidate byte through Y.
08:B881   8  16   LDA $33
08:B883   8  16   BNE $08:B888      ; Selection $02 goes through resource debit.
08:B885   8  16   JMP $B926         ; Selection zero skips it and joins the tail after the ordinary actor write.
```

### 08:B888

Check the selected resource word.

```asm
; Source    M   X   Instruction       Interpretation
08:B888   8  16   REP #$20
08:B88A  16  16   LDX $33           ; Selection must have a zero high byte for this word index.
08:B88C  16  16   LDA $AF28,X       ; Read the base cost from the DBR $06 word table.
08:B88F  16  16   STA $0002
08:B892  16  16   LDA $1FD0
08:B895  16  16   AND #$0005
08:B898  16  16   CMP #$0005
08:B89B  16  16   BNE $08:B8A0      ; Only both mask bits halve the debit.
08:B89D  16  16   LSR $0002
08:B8A0  16  16   LDA $1FB8,X
08:B8A3  16  16   BIT #$3F00
08:B8A6  16  16   BEQ $08:B8B8      ; Reject zero whole units with Z set.
08:B8A8  16  16   AND #$3FFF
08:B8AB  16  16   CPX #$0012
08:B8AE  16  16   BNE $08:B8BA      ; Selection $02 bypasses the $12-only threshold.
08:B8B0  16  16   CMP #$1C00
08:B8B3  16  16   BCS $08:B8BA
08:B8B5  16  16   LDA #$0000
08:B8B8  16  16   BRA $08:B92D      ; Return through SEP #$20, preserving the failed test.
```

### 08:B8BA

Commit the base cost.

```asm
; Source    M   X   Instruction       Interpretation
08:B8BA  16  16   SEC
08:B8BB  16  16   SBC $0002
08:B8BE  16  16   BPL $08:B8C3      ; Clamp a negative result to zero.
08:B8C0  16  16   LDA #$0000
08:B8C3  16  16   ORA #$C000
08:B8C6  16  16   STA $1FB8,X       ; Write the debited value with both high bits set.
```

### 08:B8C9

Select the actor row after the base debit.

```asm
; Source    M   X   Instruction       Interpretation
08:B8C9  16  16   STZ $0004         ; Default to the uncharged row. The preceding selector has wide X and Y.
08:B8CC  16  16   LDA $59
08:B8CE  16  16   AND #$00FF
08:B8D1  16  16   CMP #$0004
08:B8D4  16  16   BNE $08:B902      ; Only the masked request $04 enters the extra debit path.
08:B8D6  16  16   LDA $AF3E,X       ; Read the surcharge word with selection offset X in DBR $06.
08:B8D9  16  16   STA $0002
08:B8DC  16  16   LDA $1FD0
08:B8DF  16  16   BIT #$0001
08:B8E2  16  16   BEQ $08:B8E7      ; Bit zero clear keeps full cost.
08:B8E4  16  16   LSR $0002
08:B8E7  16  16   LDA $1FB8,X
08:B8EA  16  16   AND #$3FFF
08:B8ED  16  16   SEC
08:B8EE  16  16   SBC $0002
08:B8F1  16  16   BPL $08:B8F6      ; Keep the difference if nonnegative, otherwise clamp it to zero.
08:B8F3  16  16   LDA #$0000
08:B8F6  16  16   ORA #$C000
08:B8F9  16  16   STA $1FB8,X       ; Write the remaining amount with both high bits set.
08:B8FC  16  16   LDA #$000B
08:B8FF  16  16   STA $0004         ; Advance the byte table by eleven entries.
08:B902  16  16   SEP #$20          ; M8/X16. The mask or $000B constant leaves the hidden high accumulator byte zero.
08:B904   8  16   LDA $33
08:B906   8  16   LSR A
08:B907   8  16   CLC
08:B908   8  16   ADC $0004         ; Add the row displacement to selection divided by two.
08:B90B   8  16   TAX
08:B90C   8  16   LDA $AF61,X       ; For selection $02, X=$000C reads $10 from $06:AF6D on this row.
08:B90F   8  16   BMI $08:B92D      ; Negative result exits without restoring X from Y.
08:B911   8  16   CMP #$20
08:B913   8  16   BNE $08:B923      ; Actor $10 takes the ordinary publication path.
08:B915   8  16   TSB $87           ; Special byte $20 instead marks the player.
08:B917   8  16   INC $1F1D
08:B91A   8  16   INC $1F1D
08:B91D   8  16   INC $35
08:B91F   8  16   LDA #$00          ; Return Z set after counting that separate action.
08:B921   8  16   BRA $08:B92D
```

### 08:B923

Publish the local weapon ID.

```asm
; Source    M   X   Instruction       Interpretation
08:B923   8  16   STA $000A,Y       ; Y is the candidate pointer. Write +$0A before restoring X.
08:B926   8  16   STZ $0012,X       ; X is still the table index, so this write is outside the candidate.
08:B929   8  16   LDA $000A,Y
08:B92C   8  16   TYX               ; Copy Y into X. Its nonzero address leaves Z clear.
08:B92D   8  16   SEP #$20          ; All selector exits restore M8 and keep X16.
08:B92F   8  16   RTS
```

### 08:DC64

Save status and select the transition bookkeeping path.

```asm
; Source    M   X   Instruction       Interpretation
08:DC64  16  16   PHP               ; Called with M16/X16. Save that status before switching to byte accesses.
08:DC65  16  16   SEP #$30
08:DC67   8   8   LDA $09DA
08:DC6A   8   8   CMP #$18
08:DC6C   8   8   BEQ $08:DC95      ; Value $18 takes a shorter exit.
08:DC6E   8   8   LDX $0A7B
08:DC71   8   8   BPL $08:DC7B      ; A nonnegative $0A7B selects the $09DA and $09DB source.
08:DC73   8   8   STZ $0A7E
08:DC76   8   8   STX $0A42         ; Otherwise remember the old $0A7B after clearing $0A7E.
08:DC79   8   8   BRA $08:DC84      ; Join the shared flag writes.
```

### 08:DC7B

Transition flag writes.

```asm
; Source    M   X   Instruction       Interpretation
08:DC7B   8   8   STA $0A42         ; Remember $09DA here.
08:DC7E   8   8   LDA $09DB
08:DC81   8   8   STA $0A7E         ; Also retain the companion $09DB byte.
08:DC84   8   8   LDA #$01
08:DC86   8   8   STA $0A46         ; Set the active marker to one.
08:DC89   8   8   LDA #$98
08:DC8B   8   8   STA $0A7B         ; Set $0A7B to $98.
08:DC8E   8   8   LDA #$80
08:DC90   8   8   TRB $0A7D         ; Clear bit 7 without disturbing the bit 6 set by this weapon.
08:DC93   8   8   PLP               ; Restore the saved M16/X16 status.
```

### 08:DC94

Ordinary exit after PLP.

```asm
; Source    M   X   Instruction       Interpretation
08:DC94  16  16   RTL               ; Long return to the overlapping word stores.
```

### 08:DC95

Short transition path.

```asm
; Source    M   X   Instruction       Interpretation
08:DC95   8   8   LDA #$80
08:DC97   8   8   TRB $0A7B         ; Clear bit 7 of $0A7B only.
08:DC9A   8   8   PLP               ; Restore the saved M16/X16 status.
```

### 08:DC9B

Short exit after PLP.

```asm
; Source    M   X   Instruction       Interpretation
08:DC9B  16  16   RTL               ; Return with both widths restored.
```

### 08:DC9C

Release the transition bookkeeping.

```asm
; Source    M   X   Instruction       Interpretation
08:DC9C  16   8   PHP               ; The timer hook enters at M16/X8. Save P before byte access.
08:DC9D  16   8   SEP #$30
08:DC9F   8   8   LDA $0A42
08:DCA2   8   8   ORA #$80
08:DCA4   8   8   STA $0A7B         ; Write the saved byte with bit 7 set.
08:DCA7   8   8   LDA #$80
08:DCA9   8   8   TSB $0A7D         ; Set bit 7 of $0A7D.
08:DCAC   8   8   STZ $0A46         ; Clear $0A46.
08:DCAF   8   8   PLP               ; Restore the mixed incoming widths.
```

### 08:DCB0

Return to the word clears.

```asm
; Source    M   X   Instruction       Interpretation
08:DCB0  16   8   RTL               ; Long return at M16/X8.
```

### 80:D0A0

Regular weapon pass in the assigned bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D0A0   8   8   REP #$20
80:D0A2  16   8   LDA #$10D8        ; Start at D=$10D8.
80:D0A5  16   8   TCD
80:D0A6  16   8   SEP #$30          ; Force both widths to eight for each record.
80:D0A8   8   8   LDA $00
80:D0AA   8   8   BEQ $80:D0AF      ; Skip inactive records.
80:D0AC   8   8   JSR $D0F0         ; Push the short return address before entering the snapshot and dispatch.
80:D0AF   8   8   LDA $1F25
80:D0B2   8   8   BNE $80:D0DD      ; A newly asserted scheduling byte transfers the remaining walk to the restricted loop.
80:D0B4   8   8   REP #$21          ; Set M16 and clear carry for the stride.
80:D0B6  16   8   TDC
80:D0B7  16   8   ADC #$0040
80:D0BA  16   8   CMP #$1318
80:D0BD  16   8   BCC $80:D0A5      ; Continue in steps of $40 below $1318.
80:D0BF  16   8   SEP #$30
80:D0C1   8   8   RTS
```

### 80:D0C2

Restricted weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D0C2   8   8   REP #$20
80:D0C4  16   8   LDA #$10D8
80:D0C7  16   8   TCD
80:D0C8  16   8   SEP #$30          ; Set M8/X8 before reading the status.
80:D0CA   8   8   LDA $00
80:D0CC   8   8   BEQ $80:D0DD      ; Skip an empty record.
80:D0CE   8   8   BPL $80:D0D5      ; Positive statuses take only the conditional presentation path.
80:D0D0   8   8   JSR $D0FA         ; Bit 7 permits full dispatch without the position snapshot.
80:D0D3   8   8   BRA $80:D0DD      ; Recheck the scheduling byte.
```

### 80:D0D5

Conditional presentation and return to normal scheduling.

```asm
; Source    M   X   Instruction       Interpretation
80:D0D5   8   8   LDA $0E
80:D0D7   8   8   BPL $80:D0DD      ; Skip the helper unless +$0E is negative.
80:D0D9   8   8   JSL $00D859       ; Call the shared presentation helper for this restricted record.
80:D0DD   8   8   LDA $1F25
80:D0E0   8   8   BEQ $80:D0AF      ; Once the controller clears $1F25, use the regular stride.
80:D0E2   8   8   REP #$21
80:D0E4  16   8   TDC
80:D0E5  16   8   ADC #$0040
80:D0E8  16   8   CMP #$1318
80:D0EB  16   8   BCC $80:D0C7      ; Otherwise install the next restricted record below $1318.
80:D0ED  16   8   SEP #$30
80:D0EF   8   8   RTS
```

### 80:D0F0

Snapshot and dispatch by doubled actor ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D0F0   8   8   REP #$20
80:D0F2  16   8   LDA $05
80:D0F4  16   8   STA $22           ; Copy the +$05 word to +$22.
80:D0F6  16   8   LDA $08
80:D0F8  16   8   STA $24           ; Copy the +$08 word to +$24.
80:D0FA  16   8   SEP #$20          ; Both paths now run at M8/X8.
80:D0FC   8   8   LDA #$80
80:D0FE   8   8   TRB $0E           ; Clear the high bit at +$0E.
80:D100   8   8   LDA $0A           ; Index from this record, independent of player selection or stage IDs.
80:D102   8   8   ASL A
80:D103   8   8   TAX
80:D104   8   8   JMP ($F90D,X)     ; With ID $10, jump through the program-bank word at $F90D+$20. The original short JSR still supplies the return address.
```

### 80:F9A9

Bank-switching bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F9A9   8   8   JSL $019CCF       ; Long call enters the weapon handler at M8/X8 with D at its slot.
80:F9AD   8   8   RTS               ; The handler or release helper returns via RTL. RTS then resumes the weapon loop.
```

## Sources

- `docs/parity/x2-crystal-hunter/README.md`
- `docs/parity/x2-crystal-hunter/native-warp.json`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-interrupts.md`
- `XSharpShared/Engine/Players/X2/X2CrystalHunterTimeControl.cs`
- `XSharpShared/Engine/Players/X2/X2CrystalHunterWarpControl.cs`
- `XSharp/Engine/Entities/Effects/X2CrystalHunterTimeEffect.cs`
- `XSharp.Tests/X2CrystalHunterWarpTests.cs`
- `XSharp.Tests/X2CrystalHunterTests.cs`
- `tools/parity/test_x2_crystal_clock.py`
- `tools/parity/native_crystal_clock.py`
- `tools/parity/capture_crystal_hunter_warp.py`
- `XSharp/Engine/NativeCrystalHunter.cs`
- `XSharp/Engine/X1TransferTiming.cs`
- `XSharp/Engine/BaseEngine.cs`

## Open questions

- The lower Array.Copy in X2CrystalHunterWarpControl.Step starts a byte later at each end than MVP. At fixed camera Y=784 the CPU matches all 180 saved BSNESv115+ builds in native-warp.json, including the hashes of both complete 224-word buffers. The stationary stage 12 checkpoint 0 route in test_x2_crystal_clock.py instead holds Y=768. Build 65 ends the first buffer with $02F7 $0300 $0300. Build 66 copies all 448 bytes to the second. Then $01:9DD0 starts its 220-byte backward move at $7F:C9FA to $7F:C9FE, replacing the last low byte with $F7 and leaving the high byte $03. The new last word is $03F7 on the CPU and $02F7 in the managed controller. In native_crystal_clock.py the first 223 words of each buffer match throughout. Row 223 differs in 45 newly built buffers, including the disabled build 180, and in at least one of the two buffers on 52 builds. The first buffer uses the same move at $01:9D84. Actual HDMA consumption and any visible effect remain unverified.
- The pad route agrees with Begin parity zero even after the ordinary weapon has used this slot. This entry and the common release do not clear +$39. Other slot histories and interrupted transfers still require a caller audit. The expansion lookup lacks the host exception for indexes above four. Fixed cameras do not establish behavior at changing anchors.
- Count release as t0. Using the stage 12 selector and queue boundaries of test_x2_crab_rematch, set the arms bit at $1FD0 before CP0, then feed $0010 on pass 40, $4000 on 50..190 and zero otherwise, starting at the first $D2=4 pass zero. The charge particle appears on 70 and the ordinary shot has cleared by 96. Release on 191 at (128,943) with counter 140 and phase 8 admits $10 in $10D8. $01:9CEE arms phase 6 without building. At t1 $01:9D20 changes all seven flags before $00:CEBD samples $1F25 again, so ordinary primary $D0A0 pairs with restricted secondary $D124. At t180 $01:9EC2 clears them, pairing restricted primary $D0C2 with ordinary secondary $D107. $1F2B controls both the earlier previous-position snapshot and the later camera check, so the two checks also straddle each change. The movement hold at $0A46 clears then. The capture's playerLock is $0A55 and persists until retirement.
- The actor selector assumes DBR $06 and a zero high byte for the selection word. The scanline initializer actively sets DBR $06 on return. The selector does not establish that bank locally.
- At t181 $00:98D6 first skips RNG and the gameplay clock. Odd opportunities through 661 skip. The admitted t660 selects $0C and t662 removes the actor. The X2 managed departure fixture with SHOT already held runs DispatchRemainingActors on release. Its late-spawn path calls X2CrystalHunterTimeEffect.OnSpawn and Step immediately. First skip is t180, cleanup pending t659 and removal t661. Delaying just the fixture's late-spawn pass until t1 reproduces the ten sampled fields on all 664 opportunities. This control compares gating after accepted charge and excludes weapon cost, accompanying actors, other pauses and physical video timing.
- The early and late pool orders both reread $1F25. A prepared ID 1 in the first and last of the twelve secondary slots with status $FF and zero player HP dispatches to $2A:C193 under restriction. A positive sibling with +$0E negative only republishes through $00:D859. A hidden positive sibling stays untouched. On the last prepared build both positive siblings get ordinary teardown. The sentinel at $0CC8 is excluded. These are synthetic occupancy tests of the shared scan, separate from the charge particle which retires on the unrestricted release pass.
