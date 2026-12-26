# X2 — Defeat setup, actor scheduling and player requests

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Five verified JSL sites enter $2A:C082 with M8 X8 and D pointing to the actor. Its negative status lets that actor keep running while later positive slots pause immediately. Gates change even for zero masked player HP. Carry survives and Z reports masked zero HP, but the callers do not branch on that result. The paired $2A:C0AE writes positive status and clears seven scheduler bytes, leaving $1F2C and $1F45 intact. For a living player, the final request is normally $9E because a second writer immediately replaces the saved request. Bit 4 of $0A7D preserves the saved request instead. The next player pass can still reject a request. Counting later handler visits after setup, release takes 30 for Agile Flyer, 60 for the shared opening, Serges Tank and actor $68, and 120 for Sigma Virus.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Current type 3 actor at D | +$00 | 1 | Status is replaced with $80 before the HP test. Its sign keeps the caller eligible for restricted dispatch. Release writes 1. | `2A:C0A1`, `2A:C0C5` |
| WRAM $1F00 | +$25 | 7 | Seven byte gates $1F25..$1F2B. Written to $7F together and cleared together. Individual scheduler tests are nonzero tests. | `2A:C084`, `2A:C087`, `2A:C08A`, `2A:C08D`, `2A:C090`, `2A:C093`, `2A:C096`, `2A:C0AE`, `2A:C0C0` |
| WRAM $1F00 | +$2C | 1 | Additional gate inhibits the countdown at $08:C933. The paired release leaves it alone. | `2A:C099`, `08:C92E` |
| WRAM $1F00 | +$45 | 1 | Nonzero skips player selection work at $08:BEE5. The paired release leaves it alone. | `2A:C09C`, `08:BEE5` |
| Player at $09D8 | +$02 | 1 | Current action $09DA, compared with $18 and saved when there is no pending request. | `08:DC67`, `08:DC6A`, `08:DC7B` |
| Player at $09D8 | +$03 | 1 | Live phase $09DB sampled only on the nonpending path. | `08:DC7E` |
| Player at $09D8 | +$27 | 1 | HP at $09FF. Raw zero and $80 both bypass the player helpers after the scheduler stores. | `2A:C0A3`, `2A:C0CD`, `08:DCDD` |
| Player at $09D8 | +$30 | 1 | Byte $0A08 cleared when the final request becomes $9E. | `08:DCF8` |
| Player at $09D8 | +$6A | 1 | Saved action at $0A42. Can hold a complete pending byte or the current action. | `08:DC76`, `08:DC7B`, `08:DC9F` |
| Player at $09D8 | +$6E | 1 | Marker $0A46 receives 1 during normal setup and 0 during restore. The $9E path replaces it with $80. | `08:DC86`, `08:DCAC`, `08:DCF5` |
| Player at $09D8 | +$A3 | 1 | Pending player request $0A7B. Bit 7 indicates a pending change, low bits choose the action. | `08:DC6E`, `08:DC8B`, `08:DC97`, `08:DCA4`, `08:DCED`, `08:9611`, `08:962D` |
| Player at $09D8 | +$A5 | 1 | Flags $0A7D. Bit 7 enables saved phase. Bit 4 controls the final writer and bit 5 is added on its alternate route. | `08:DC90`, `08:DCA9`, `08:DCE4`, `08:DCF2`, `08:DCFE`, `08:9621`, `08:9627` |
| Player at $09D8 | +$A6 | 1 | Saved phase at $0A7E, cleared for an existing pending request or copied from the live phase. | `08:DC73`, `08:DC81`, `08:9629` |
| Current type 3 actor at D | +$02 | 1 | Primary action. Shared opening uses 0, task phase 2, final countdown 4. Other callers own their tables. | `2A:BFD0`, `2A:C006`, `2A:C060`, `15:F4AF`, `29:C3EC`, `2A:D679` |
| Current type 3 actor at D | +$03 | 1 | Nested action byte in the shared opening and external task. | `2A:BFDB`, `2A:BFF9`, `2A:C008`, `2A:C00B`, `2A:C043` |
| Current type 3 actor at D | +$33 | 1 | Temporary private timer in three preliminary paths. Shared defeat later publishes markers 1 and $FF. | `15:F4C6`, `02:D06C`, `29:C429`, `2A:C03F`, `2A:C07F` |
| Current type 3 actor at D | +$34 | 1 | Separate opening and final 60-call countdowns in the shared sequence. | `2A:BFF5`, `2A:BFFC`, `2A:C05C`, `2A:C065` |
| Current type 3 actor at D | +$39 | 1 | Controller $63 uses this for its private substep, while $5E uses it as the 120-call countdown. | `02:D045`, `02:D061`, `2A:D6ED`, `2A:D6F4` |
| WRAM $1F00 | +$4F | 1 | Separate $7F marker written by outer dispatchers. Neither C082 nor C0AE directly writes it. | `2A:BFCD`, `29:C3E9`, `2A:D676` |
| WRAM $1F00 | +$24 | 1 | The player update has a separate scheduler gate. C082 starts writing one byte above this. | `80:CE9F`, `80:CEA2`, `80:CEA4` |
| WRAM $1F00 | +$27 | 1 | Nonzero selects restricted actor processing. Both loops poll the gate again after dispatch. | `2A:C08A`, `2A:C0B4`, `80:CEE4`, `80:D1D0`, `80:D1FE` |
| Current type 3 actor at D | +$0A | 1 | Type 3 identity selected from the $FB8E table in the program bank. Independent of defeat selectors. | `80:D221`, `80:D225` |
| Current type 3 actor at D | +$3E | 1 | Adult Morph Moth defeat selector, distinct from the shared action and task selectors. | `29:8CC0`, `29:8D4A`, `29:8D5E` |
| WRAM $1F00 | +$2B | 1 | Controls previous-coordinate recording and two later groups of work. | `80:CE79`, `80:CF15`, `80:CF21`, `2A:C096`, `2A:C0C0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:C0AB` | `64 DC 08` | encoded | `08:DC64` | `2A:C0AA` | Player action save, a long tail after the HP test. |
| `2A:C0CA` | `11 80 01` | encoded | `01:8011` | `2A:C0C9` | Unconditional release service at Y=$C8. |
| `2A:C0D5` | `9C DC 08` | encoded | `08:DC9C` | `2A:C0D4` | First pending action writer. |
| `2A:C0D9` | `DD DC 08` | encoded | `08:DCDD` | `2A:C0D8` | Second pending action writer. |
| `2A:BFE8` | `82 C0 2A` | encoded | `2A:C082` | `2A:BFE7` | Apply the scheduler gates and current actor status. |
| `15:F4C1` | `82 C0 2A` | encoded | `2A:C082` | `15:F4C0` | Apply the scheduler gates and current actor status. |
| `02:D064` | `82 C0 2A` | encoded | `2A:C082` | `02:D063` | Apply the scheduler gates and current actor status. |
| `29:C424` | `82 C0 2A` | encoded | `2A:C082` | `29:C423` | Apply the scheduler gates and current actor status. |
| `2A:D6CF` | `82 C0 2A` | encoded | `2A:C082` | `2A:D6CE` | Apply the scheduler gates and current actor status. |
| `2A:C001` | `AE C0 2A` | encoded | `2A:C0AE` | `2A:C000` | Clear seven gates and update the player request. |
| `15:F4D2` | `AE C0 2A` | encoded | `2A:C0AE` | `15:F4D1` | Clear seven gates and update the player request. |
| `02:D073` | `AE C0 2A` | encoded | `2A:C0AE` | `02:D072` | Clear seven gates and update the player request. |
| `29:C430` | `AE C0 2A` | encoded | `2A:C0AE` | `29:C42F` | Clear seven gates and update the player request. |
| `2A:D6FC` | `AE C0 2A` | encoded | `2A:C0AE` | `2A:D6FB` | Clear seven gates and update the player request. |
| `2A:BFD5` | `DB BF` | `2A` | `2A:BFDB` | `2A:BFD2` | Shared outer offset $00. |
| `2A:BFD7` | `0B C0` | `2A` | `2A:C00B` | `2A:BFD2` | Shared outer offset $02. |
| `2A:BFD9` | `65 C0` | `2A` | `2A:C065` | `2A:BFD2` | Shared outer offset $04. |
| `2A:BFE3` | `E7 BF` | `2A` | `2A:BFE7` | `2A:BFDD` | Shared opening offset $00. |
| `2A:BFE5` | `FC BF` | `2A` | `2A:BFFC` | `2A:BFDD` | Shared opening offset $02. |
| `2A:C010` | `16 C0` | `2A` | `2A:C016` | `2A:C00D` | External task offset $00. |
| `2A:C012` | `2C C0` | `2A` | `2A:C02C` | `2A:C00D` | External task offset $02. |
| `2A:C014` | `55 C0` | `2A` | `2A:C055` | `2A:C00D` | External task offset $04. |
| `15:F005` | `0B F0` | `15` | `15:F00B` | `15:F002` | Agile Flyer body. |
| `15:F014` | `AF F4` | `15` | `15:F4AF` | `15:F00D` | Agile Flyer phase 4. |
| `15:F016` | `FF F4` | `15` | `15:F4FF` | `15:F00D` | Agile Flyer phase 6. |
| `15:F4B8` | `C0 F4` | `15` | `15:F4C0` | `15:F4B1` | Agile preliminary offset $00. |
| `15:F4BA` | `CD F4` | `15` | `15:F4CD` | `15:F4B1` | Agile preliminary offset $02. |
| `15:F4BC` | `E0 F4` | `15` | `15:F4E0` | `15:F4B1` | Agile preliminary offset $04. |
| `15:F4BE` | `EF F4` | `15` | `15:F4EF` | `15:F4B1` | Agile preliminary offset $06. |
| `15:F504` | `CB BF 2A` | encoded | `2A:BFCB` | `15:F503` | Shared opening after private delays. |
| `02:CC8A` | `8E CC` | `02` | `02:CC8E` | `02:CC86` | Controller role zero. |
| `02:CCA4` | `45 D0` | `02` | `02:D045` | `02:CC9B` | Controller phase 6. |
| `02:CCA6` | `0E D1` | `02` | `02:D10E` | `02:CC9B` | Controller phase 8. |
| `02:D04F` | `5B D0` | `02` | `02:D05B` | `02:D047` | Controller preliminary offset $00. |
| `02:D051` | `6E D0` | `02` | `02:D06E` | `02:D047` | Controller preliminary offset $02. |
| `02:D053` | `86 D0` | `02` | `02:D086` | `02:D047` | Controller preliminary offset $04. |
| `02:D055` | `90 D0` | `02` | `02:D090` | `02:D047` | Controller preliminary offset $06. |
| `02:D057` | `D1 D0` | `02` | `02:D0D1` | `02:D047` | Controller preliminary offset $08. |
| `02:D059` | `F0 D0` | `02` | `02:D0F0` | `02:D047` | Controller preliminary offset $0A. |
| `02:D113` | `17 D1` | `02` | `02:D117` | `02:D110` | Controller poll offset $00. |
| `02:D115` | `1E D1` | `02` | `02:D11E` | `02:D110` | Controller poll offset $02. |
| `02:D127` | `CB BF 2A` | encoded | `2A:BFCB` | `02:D126` | Controller shared opening after private delays. |
| `29:BA4D` | `4F BA` | `29` | `29:BA4F` | `29:BA49` | Actor $68 role zero. |
| `29:BA5C` | `E7 C3` | `29` | `29:C3E7` | `29:BA51` | Actor $68 phase 8. |
| `29:C3FF` | `1F C4` | `29` | `29:C41F` | `29:C3EE` | Scene offset $00. |
| `29:C401` | `2B C4` | `29` | `29:C42B` | `29:C3EE` | Scene offset $02. |
| `2A:D0E1` | `74 D6` | `2A` | `2A:D674` | `2A:D0D6` | Actor $5E phase 4. |
| `2A:D6A8` | `CE D6` | `2A` | `2A:D6CE` | `2A:D67B` | Sigma Virus offset $00. |
| `2A:D6AA` | `F4 D6` | `2A` | `2A:D6F4` | `2A:D67B` | Sigma Virus offset $02. |
| `2A:D6AC` | `04 D7` | `2A` | `2A:D704` | `2A:D67B` | Sigma Virus offset $04. |
| `80:FC24` | `D1 FD` | `80` | `80:FDD1` | `80:D225` | Type 3 ID $4B. |
| `80:FDD2` | `20 88 29` | encoded | `29:8820` | `80:FDD1` | Body call for $4B. |
| `80:FC40` | `17 FE` | `80` | `80:FE17` | `80:D225` | Type 3 ID $59. |
| `80:FE18` | `00 F0 15` | encoded | `15:F000` | `80:FE17` | Body call for $59. |
| `80:FC54` | `40 FE` | `80` | `80:FE40` | `80:D225` | Type 3 ID $63. |
| `80:FE41` | `84 CC 02` | encoded | `02:CC84` | `80:FE40` | Body call for $63. |
| `80:FC5E` | `59 FE` | `80` | `80:FE59` | `80:D225` | Type 3 ID $68. |
| `80:FE5A` | `44 BA 29` | encoded | `29:BA44` | `80:FE59` | Body call for $68. |
| `80:FC4A` | `30 FE` | `80` | `80:FE30` | `80:D225` | Type 3 ID $5E. |
| `80:FE31` | `D4 D0 2A` | encoded | `2A:D0D4` | `80:FE30` | Body call for $5E. |
| `80:CEA5` | `28 94 08` | encoded | `08:9428` | `80:CEA4` | Scheduled player update. |
| `80:D1F2` | `1B D2` | `80` | `80:D21B` | `80:D1F1` | Restricted dispatcher entry. |
| `80:D1CE` | `11 D2` | `80` | `80:D211` | `80:D1CD` | Ordinary dispatcher entry. |
| `08:946E` | `CC BE` | `08` | `08:BECC` | `08:946D` | Player selection check. |
| `08:9616` | `9E B9` | `08` | `08:B99E` | `08:9615` | Filter the pending request. |
| `08:961F` | `64 C6` | `08` | `08:C664` | `08:961E` | Set the action after acceptance. |
| `08:964C` | `34 A7` | `08` | `08:A734` | `08:9631` | Action $18 returns immediately. |
| `08:9652` | `3E A7` | `08` | `08:A73E` | `08:9631` | Action $1E has a separate phase table. |
| `08:A743` | `49 A7` | `08` | `08:A749` | `08:A740` | Action $1E phase $00. |
| `08:A745` | `6E A7` | `08` | `08:A76E` | `08:A740` | Action $1E phase $02. |
| `08:A747` | `8F A7` | `08` | `08:A78F` | `08:A740` | Action $1E phase $04. |
| `29:8829` | `C0 8C` | `29` | `29:8CC0` | `29:8822` | Adult defeat at offset 4. |
| `29:8CD0` | `D8 8C` | `29` | `29:8CD8` | `29:8CC2` | Moth private offset $00. |
| `29:8CD2` | `1A 8D` | `29` | `29:8D1A` | `29:8CC2` | Moth private offset $02. |
| `29:8CD4` | `4F 8D` | `29` | `29:8D4F` | `29:8CC2` | Moth private offset $04. |
| `29:8CD6` | `61 8D` | `29` | `29:8D61` | `29:8CC2` | Moth private offset $06. |
| `29:8D1B` | `CB BF 2A` | encoded | `2A:BFCB` | `29:8D1A` | Movement gate. |
| `29:8D50` | `CB BF 2A` | encoded | `2A:BFCB` | `29:8D4F` | Burst gate. |
| `29:8D62` | `CB BF 2A` | encoded | `2A:BFCB` | `29:8D61` | Completion gate. |
| `29:8CDE` | `DD DC 08` | encoded | `08:DCDD` | `29:8CDD` | Direct player response before the shared opening. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:C082

Enter the restricted interval. All five verified callers use byte A and indexes.

```asm
; Source    M   X   Instruction       Interpretation
2A:C082   8   8   LDA #$7F          ; The incoming A is discarded. M8 is required by the immediate load.
2A:C084   8   8   STA $1F25         ; Set the seven scheduler gates $1F25..$1F2B to $7F.
2A:C087   8   8   STA $1F26
2A:C08A   8   8   STA $1F27
2A:C08D   8   8   STA $1F28
2A:C090   8   8   STA $1F29
2A:C093   8   8   STA $1F2A
2A:C096   8   8   STA $1F2B
2A:C099   8   8   STA $1F2C         ; Set the separate countdown gate sampled at $08:C92E.
2A:C09C   8   8   STA $1F45         ; Set the $08:BEE5 player selection gate.
2A:C09F   8   8   LDA #$80
2A:C0A1   8   8   STA $00           ; Write $80 to the current actor at D, making the status negative.
2A:C0A3   8   8   LDA $09FF         ; Test player HP after changing every gate.
2A:C0A6   8   8   AND #$7F
2A:C0A8   8   8   BEQ $2A:C081      ; Masked zero returns through the preceding RTL. A=$00 and Z is set.
2A:C0AA   8   8   JML $08DC64       ; Otherwise tail-call the player helper. PLP restores the mask flags, including Z clear. A returns $80, Y is untouched and incoming carry survives both paths.
```

### 2A:C081

Shared short exit.

```asm
; Source    M   X   Instruction       Interpretation
2A:C081   8   8   RTL               ; RTL consumes the original JSL return. Also used by release on masked zero HP.
```

### 08:DC64

Save a player action and request $18.

```asm
; Source    M   X   Instruction       Interpretation
08:DC64   8   8   PHP               ; Save P as left by AND #$7F in the caller.
08:DC65   8   8   SEP #$30
08:DC67   8   8   LDA $09DA
08:DC6A   8   8   CMP #$18
08:DC6C   8   8   BEQ $08:DC95      ; Already in action $18 clears the pending high bit only.
08:DC6E   8   8   LDX $0A7B         ; X receives the pending action byte. The helper does not preserve X on this path.
08:DC71   8   8   BPL $08:DC7B      ; Nonnegative takes the current action and phase.
08:DC73   8   8   STZ $0A7E         ; A pending action with bit 7 set is saved with phase zero.
08:DC76   8   8   STX $0A42         ; Keep the complete pending byte, including bit 7.
08:DC79   8   8   BRA $08:DC84      ; Both ordinary save paths request the same action.
```

### 08:DC7B

Save the live action when no high-bit request is waiting.

```asm
; Source    M   X   Instruction       Interpretation
08:DC7B   8   8   STA $0A42         ; A still contains $09DA.
08:DC7E   8   8   LDA $09DB
08:DC81   8   8   STA $0A7E         ; Remember the current phase.
08:DC84   8   8   LDA #$01
08:DC86   8   8   STA $0A46         ; Set the player marker to 1.
08:DC89   8   8   LDA #$98
08:DC8B   8   8   STA $0A7B         ; Queue $98. The active action at $09DA is not written here.
08:DC8E   8   8   LDA #$80
08:DC90   8   8   TRB $0A7D         ; Clear saved-phase bit 7.
08:DC93   8   8   PLP               ; Restore the caller flags. A remains $80.
```

### 08:DC94

Return after queuing.

```asm
; Source    M   X   Instruction       Interpretation
08:DC94   8   8   RTL               ; Return directly to the original caller with byte widths.
```

### 08:DC95

Player already in action $18.

```asm
; Source    M   X   Instruction       Interpretation
08:DC95   8   8   LDA #$80
08:DC97   8   8   TRB $0A7B         ; Clear only bit 7 of $0A7B. Neither saved byte is refreshed.
08:DC9A   8   8   PLP               ; Restore the original P.
```

### 08:DC9B

Return from the action $18 shortcut.

```asm
; Source    M   X   Instruction       Interpretation
08:DC9B   8   8   RTL               ; A remains $80. The caller sees Z clear from its HP test.
```

### 2A:C0AE

Leave the restricted interval with an independent HP test.

```asm
; Source    M   X   Instruction       Interpretation
2A:C0AE   8   8   STZ $1F25         ; Zero $1F25 through $1F2B without restoring their former values.
2A:C0B1   8   8   STZ $1F26
2A:C0B4   8   8   STZ $1F27
2A:C0B7   8   8   STZ $1F28
2A:C0BA   8   8   STZ $1F29
2A:C0BD   8   8   STZ $1F2A
2A:C0C0   8   8   STZ $1F2B         ; Stop at $1F2B. Neither $1F2C nor $1F45 is cleared here.
2A:C0C3   8   8   LDA #$01
2A:C0C5   8   8   STA $00           ; Set the current actor status to positive 1.
2A:C0C7   8   8   LDY #$C8          ; LDY uses byte indexes. The request offset is $C8.
2A:C0C9   8   8   JSL $018011       ; This service saves and restores P and D, and runs even for zero HP.
2A:C0CD   8   8   LDA $09FF
2A:C0D0   8   8   AND #$7F
2A:C0D2   8   8   BEQ $2A:C081      ; If HP is zero now, skip both player helpers.
2A:C0D4   8   8   JSL $08DC9C       ; First queue the saved action and enable the saved phase.
2A:C0D8   8   8   JML $08DCDD       ; Tail-call the second writer. PHP/PLP in the earlier services and no carry-changing instructions here preserve caller carry.
```

### 08:DC9C

Prepare a saved-action request.

```asm
; Source    M   X   Instruction       Interpretation
08:DC9C   8   8   PHP
08:DC9D   8   8   SEP #$30
08:DC9F   8   8   LDA $0A42         ; Read the previously saved byte.
08:DCA2   8   8   ORA #$80
08:DCA4   8   8   STA $0A7B         ; Write it back to the pending slot with bit 7 forced.
08:DCA7   8   8   LDA #$80
08:DCA9   8   8   TSB $0A7D         ; Set the saved-phase flag.
08:DCAC   8   8   STZ $0A46         ; Clear the marker.
08:DCAF   8   8   PLP               ; Restore P.
```

### 08:DCB0

Return to $2A:C0D8.

```asm
; Source    M   X   Instruction       Interpretation
08:DCB0   8   8   RTL               ; The saved request is still pending when the next helper is entered.
```

### 08:DCDD

Resolve the final player request.

```asm
; Source    M   X   Instruction       Interpretation
08:DCDD   8   8   LDA $09FF
08:DCE0   8   8   AND #$7F
08:DCE2   8   8   BEQ $08:DD01      ; Recheck masked HP and return unchanged on zero.
08:DCE4   8   8   LDA $0A7D
08:DCE7   8   8   BIT #$10
08:DCE9   8   8   BNE $08:DCFC      ; Bit 4 set retains the saved request.
08:DCEB   8   8   LDA #$9E
08:DCED   8   8   STA $0A7B         ; Otherwise overwrite the pending request with $9E, selecting action $1E.
08:DCF0   8   8   LDA #$80
08:DCF2   8   8   TRB $0A7D         ; Discard the saved-phase flag again.
08:DCF5   8   8   STA $0A46         ; Set the marker to $80.
08:DCF8   8   8   STZ $0A08         ; Clear the player byte at +$30.
08:DCFB   8   8   RTL               ; The two consecutive writers do not imply two player dispatches.
```

### 08:DCFC

Alternate release with bit 4 set.

```asm
; Source    M   X   Instruction       Interpretation
08:DCFC   8   8   LDA #$20
08:DCFE   8   8   TSB $0A7D         ; Add bit 5 to $0A7D. The restore request and bit 7 survive.
08:DD01   8   8   RTL               ; Return to the caller of the release helper.
```

### 2A:BFCB

Shared boss defeat dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
2A:BFCB   8   8   LDA #$7F
2A:BFCD   8   8   STA $1F4F         ; The $1F4F write belongs to this outer machine and recurs every invocation.
2A:BFD0   8   8   LDX $02
2A:BFD2   8   8   JMP ($BFD5,X)     ; Use +$02 as a bank $2A byte offset.
```

### 2A:BFDB

Opening substeps.

```asm
; Source    M   X   Instruction       Interpretation
2A:BFDB   8   8   LDX $03
2A:BFDD   8   8   JSR ($BFE3,X)     ; Select the setup or countdown with +$03.
2A:BFE0   8   8   JMP $C158         ; Both return to the same tail.
```

### 2A:BFE7

Shared setup caller.

```asm
; Source    M   X   Instruction       Interpretation
2A:BFE7   8   8   JSL $2AC082       ; Exact JSL operand $2A:BFE8. The following load replaces A before any branch.
2A:BFEB   8   8   LDA #$F6
2A:BFED   8   8   LDY #$03
2A:BFEF   8   8   JSL $0084FB       ; Issue a separate control request.
2A:BFF3   8   8   LDA #$3C
2A:BFF5   8   8   STA $34           ; Store 60 with no same-call decrement.
2A:BFF7   8   8   LDA #$02
2A:BFF9   8   8   STA $03           ; Select countdown substep.
2A:BFFB   8   8   RTS
```

### 2A:BFFC

Count down on later calls.

```asm
; Source    M   X   Instruction       Interpretation
2A:BFFC   8   8   DEC $34
2A:BFFE   8   8   BNE $2A:C00A      ; Release only when DEC produces zero.
2A:C000   8   8   JSL $2AC0AE       ; Run the paired service on later call 60.
2A:C004   8   8   LDA #$02
2A:C006   8   8   STA $02           ; Enter external task handling.
2A:C008   8   8   STZ $03           ; Reset the nested selector.
2A:C00A   8   8   RTS
```

### 2A:C158

Shared opening tail.

```asm
; Source    M   X   Instruction       Interpretation
2A:C158   8   8   LDA $1F72
2A:C15B   8   8   BNE $2A:C16A      ; Nonzero $1F72 skips both helpers.
2A:C15D   8   8   LDA $1EAA
2A:C160   8   8   BEQ $2A:C166      ; Zero $1EAA selects visibility.
2A:C162   8   8   JML $00E26D       ; Otherwise publish through $00:E26D.
```

### 2A:C166

Visibility branch.

```asm
; Source    M   X   Instruction       Interpretation
2A:C166   8   8   JML $00D859       ; Use the current actor direct page.
```

### 2A:C16A

No publication.

```asm
; Source    M   X   Instruction       Interpretation
2A:C16A   8   8   RTL               ; Return to the boss.
```

### 2A:C00B

Task phase after the release.

```asm
; Source    M   X   Instruction       Interpretation
2A:C00B   8   8   LDX $03
2A:C00D   8   8   JMP ($C010,X)     ; Three substeps indexed directly by +$03.
```

### 2A:C016

Start the external task.

```asm
; Source    M   X   Instruction       Interpretation
2A:C016   8   8   LDA #$93
2A:C018   8   8   XBA
2A:C019   8   8   LDA #$A8
2A:C01B   8   8   LDX #$20
2A:C01D   8   8   JSL $0081AC       ; Issue the request after the release, on the next call.
2A:C021   8   8   LDA #$02
2A:C023   8   8   STA $03           ; Move to the first poll.
2A:C025   8   8   LDA #$01
2A:C027   8   8   STA $35           ; Set the actor task flag.
2A:C029   8   8   JMP $C158
```

### 2A:C02C

Poll the external task.

```asm
; Source    M   X   Instruction       Interpretation
2A:C02C   8   8   LDA $0058
2A:C02F   8   8   CMP #$05
2A:C031   8   8   BNE $2A:C04B      ; Only status 5 writes the first marker.
2A:C033   8   8   LDA $1EAA
2A:C036   8   8   BEQ $2A:C03D      ; Optional bit clear depends on $1EAA.
2A:C038   8   8   LDA #$02
2A:C03A   8   8   TRB $00C1
2A:C03D   8   8   LDA #$01
2A:C03F   8   8   STA $33           ; Publish +$33 = 1.
2A:C041   8   8   LDA #$04
2A:C043   8   8   STA $03           ; Select completion polling.
2A:C045   8   8   LDA #$29
2A:C047   8   8   JML $00851E
```

### 2A:C04B

Other task statuses.

```asm
; Source    M   X   Instruction       Interpretation
2A:C04B   8   8   CMP #$03
2A:C04D   8   8   BCS $2A:C052      ; Only statuses below 3 call $C0DC.
2A:C04F   8   8   JSR $C0DC
2A:C052   8   8   JMP $C12A         ; Continue through the task tail.
```

### 2A:C055

Arm the final countdown.

```asm
; Source    M   X   Instruction       Interpretation
2A:C055   8   8   LDA $0058
2A:C058   8   8   BPL $2A:C064      ; Wait for the status high bit.
2A:C05A   8   8   LDA #$3C
2A:C05C   8   8   STA $34           ; Load a new 60. The earlier 60-call interval already ended.
2A:C05E   8   8   LDA #$04
2A:C060   8   8   STA $02           ; Select final phase.
2A:C062   8   8   STZ $03
2A:C064   8   8   RTL
```

### 2A:C065

Final countdown before the shared RTL.

```asm
; Source    M   X   Instruction       Interpretation
2A:C065   8   8   DEC $34
2A:C067   8   8   BNE $2A:C081      ; Nonzero exits at $C081.
2A:C069   8   8   LDA $09FF
2A:C06C   8   8   AND #$7F
2A:C06E   8   8   BEQ $2A:C07D      ; Masked zero HP skips the camera copies.
2A:C070   8   8   REP #$20
2A:C072  16   8   LDA $1E5D
2A:C075  16   8   STA $1E70         ; Copy camera X into both limits.
2A:C078  16   8   STA $1E6E
2A:C07B  16   8   SEP #$20
2A:C07D   8   8   LDA #$FF
2A:C07F   8   8   STA $33           ; Publish $FF even on zero HP. The caller can observe this after returning.
```

### 15:F000

Agile Flyer ID $59 role dispatch.

```asm
; Source    M   X   Instruction       Interpretation
15:F000   8   8   LDX $0B
15:F002   8   8   JMP ($F005,X)     ; Role zero is the body. The two other entries share a side actor.
```

### 15:F00B

Agile Flyer body.

```asm
; Source    M   X   Instruction       Interpretation
15:F00B   8   8   LDX $01
15:F00D   8   8   JMP ($F010,X)     ; Phase 4 selects the preliminary delay. Phase 6 later calls the shared defeat machine.
```

### 15:F4AF

Agile Flyer preliminary sequence.

```asm
; Source    M   X   Instruction       Interpretation
15:F4AF   8   8   LDX $02
15:F4B1   8   8   JSR ($F4B8,X)     ; Dispatch +$02 even offsets.
15:F4B4   8   8   JML $00E26D       ; Publish the actor through the shared room helper.
```

### 15:F4C0

Agile Flyer setup caller.

```asm
; Source    M   X   Instruction       Interpretation
15:F4C0   8   8   JSL $2AC082       ; Long call in bank $15. The caller immediately replaces A.
15:F4C4   8   8   LDA #$1E
15:F4C6   8   8   STA $33           ; Use +$33 for 30, without a first decrement.
15:F4C8   8   8   LDA #$02
15:F4CA   8   8   STA $02           ; Select action 2.
15:F4CC   8   8   RTS
```

### 15:F4CD

Agile Flyer countdown.

```asm
; Source    M   X   Instruction       Interpretation
15:F4CD   8   8   DEC $33
15:F4CF   8   8   BNE $15:F4DF      ; Nonzero waits.
15:F4D1   8   8   JSL $2AC0AE       ; Release on the thirtieth subsequent visit.
15:F4D5   8   8   LDA #$38
15:F4D7   8   8   JSL $02E7B4       ; Submit the next request.
15:F4DB   8   8   LDA #$04
15:F4DD   8   8   STA $02           ; Select action 4.
15:F4DF   8   8   RTS
```

### 15:F4E0

First external wait.

```asm
; Source    M   X   Instruction       Interpretation
15:F4E0   8   8   LDA $1F3F
15:F4E3   8   8   BMI $15:F4EE      ; Hold while $1F3F is negative.
15:F4E5   8   8   LDA #$01
15:F4E7   8   8   STA $1F5E         ; Write 1 to $1F5E.
15:F4EA   8   8   LDA #$06
15:F4EC   8   8   STA $02           ; Select action 6.
15:F4EE   8   8   RTS
```

### 15:F4EF

Second external wait.

```asm
; Source    M   X   Instruction       Interpretation
15:F4EF   8   8   LDA $1F5E
15:F4F2   8   8   BPL $15:F4FE      ; Require negative $1F5E.
15:F4F4   8   8   STZ $33           ; Reset +$33 for reuse.
15:F4F6   8   8   LDA #$06
15:F4F8   8   8   STA $01           ; Phase 6 with actions zero will enter the shared opening.
15:F4FA   8   8   STZ $02
15:F4FC   8   8   STZ $03
15:F4FE   8   8   RTS
```

### 15:F4FF

Agile Flyer shared opening.

```asm
; Source    M   X   Instruction       Interpretation
15:F4FF   8   8   LDA $33
15:F501   8   8   BMI $15:F507      ; Negative +$33 signals completion.
15:F503   8   8   JML $2ABFCB       ; This reaches a fresh $C082 call through $BFE7 when both selectors are zero.
```

### 15:F507

Agile Flyer completion.

```asm
; Source    M   X   Instruction       Interpretation
15:F507   8   8   INC $1F36         ; Signal victory.
15:F50A   8   8   LDA #$03
15:F50C   8   8   STA $1FAE         ; Store route value 3.
15:F50F   8   8   JML $00DB5C       ; Release the owner.
```

### 02:CC84

Serges Tank ID $63 role dispatch.

```asm
; Source    M   X   Instruction       Interpretation
02:CC84   8   8   LDX $0B
02:CC86   8   8   JSR ($CC8A,X)     ; Parameter zero selects the controller. The follower has its own path.
02:CC89   8   8   RTL
```

### 02:CC8E

Controller state selector.

```asm
; Source    M   X   Instruction       Interpretation
02:CC8E   8   8   LDA #$10
02:CC90   8   8   TSB $09E9
02:CC93   8   8   LDA $27
02:CC95   8   8   STA $7FCD9E
02:CC99   8   8   LDX $01
02:CC9B   8   8   JMP ($CC9E,X)     ; Phase 6 calls the preliminary sequence. Phase 8 dispatches its later shared opening.
```

### 02:D045

Serges Tank preliminary sequence.

```asm
; Source    M   X   Instruction       Interpretation
02:D045   8   8   LDX $39
02:D047   8   8   JSR ($D04F,X)     ; The nested selector here is +$39.
02:D04A   8   8   JSL $00D859       ; Return through a visibility call.
02:D04E   8   8   RTS
```

### 02:D05B

Serges Tank setup caller.

```asm
; Source    M   X   Instruction       Interpretation
02:D05B   8   8   STZ $02           ; Clear both common action selectors.
02:D05D   8   8   STZ $03
02:D05F   8   8   LDA #$02
02:D061   8   8   STA $39           ; Set the private selector to 2.
02:D063   8   8   JSL $2AC082       ; JSL operand starts at $02:D064. STZ $1EAA follows.
02:D067   8   8   STZ $1EAA
02:D06A   8   8   LDA #$3C
02:D06C   8   8   STA $33           ; Store 60 then fall directly into the first decrement.
```

### 02:D06E

Signed countdown including the setup visit.

```asm
; Source    M   X   Instruction       Interpretation
02:D06E   8   8   DEC $33
02:D070   8   8   BPL $02:D085      ; Zero still waits. Entry already decremented 60 to 59.
02:D072   8   8   JSL $2AC0AE       ; The transition from zero to $FF releases on visit 61 including setup.
02:D076   8   8   LDA #$04
02:D078   8   8   STA $39           ; Advance the private selector.
02:D07A   8   8   LDA #$0A
02:D07C   8   8   STA $1EAA         ; Set $1EAA to 10.
02:D07F   8   8   LDA #$3A
02:D081   8   8   JSL $02E7B4       ; Submit the next request.
02:D085   8   8   RTS
```

### 02:D086

Post-release wait.

```asm
; Source    M   X   Instruction       Interpretation
02:D086   8   8   LDA $1F3F
02:D089   8   8   BMI $02:D08F      ; Negative $1F3F keeps waiting.
02:D08B   8   8   LDA #$06
02:D08D   8   8   STA $39           ; Select the next step once nonnegative.
02:D08F   8   8   RTS
```

### 02:D0F0

Finish the private sequence.

```asm
; Source    M   X   Instruction       Interpretation
02:D0F0   8   8   DEC $33
02:D0F2   8   8   BNE $02:D109      ; After the intervening steps wait for zero.
02:D0F4   8   8   LDA #$60
02:D0F6   8   8   LDX #$03
02:D0F8   8   8   LDY #$01
02:D0FA   8   8   JSL $08DFB2
02:D0FE   8   8   STZ $1EAA
02:D101   8   8   STZ $33           ; Clear +$33 before the shared path.
02:D103   8   8   LDA #$08
02:D105   8   8   STA $01           ; Select phase 8.
02:D107   8   8   STZ $39           ; Reset +$39.
02:D109   8   8   JSL $08C673
02:D10D   8   8   RTS
```

### 02:D10E

Controller phase 8.

```asm
; Source    M   X   Instruction       Interpretation
02:D10E   8   8   LDX $39
02:D110   8   8   JMP ($D113,X)     ; Select the initialization or the defeat poll.
```

### 02:D117

Enter the poll.

```asm
; Source    M   X   Instruction       Interpretation
02:D117   8   8   LDA #$02
02:D119   8   8   STA $39           ; Select offset 2.
02:D11B   8   8   STZ $33           ; Reset the common result.
02:D11D   8   8   RTS
```

### 02:D11E

Poll shared defeat.

```asm
; Source    M   X   Instruction       Interpretation
02:D11E   8   8   LDA $33
02:D120   8   8   BMI $02:D12B      ; Negative result selects completion.
02:D122   8   8   JSL $08C673
02:D126   8   8   JSL $2ABFCB       ; The common opening can apply the restriction a second time.
02:D12A   8   8   RTS
```

### 02:D12B

Controller completion.

```asm
; Source    M   X   Instruction       Interpretation
02:D12B   8   8   INC $1F36         ; Signal victory.
02:D12E   8   8   LDA #$02
02:D130   8   8   STA $1FAE         ; Store route value 2.
02:D133   8   8   JSL $00DB5C       ; Release the actor.
02:D137   8   8   RTS
```

### 29:BA44

ID $68 alternate scene actor.

```asm
; Source    M   X   Instruction       Interpretation
29:BA44   8   8   LDA $0B
29:BA46   8   8   AND #$7F          ; Mask the high role bit.
29:BA48   8   8   TAX
29:BA49   8   8   JSR ($BA4D,X)     ; Role zero leads to the phase table.
29:BA4C   8   8   RTL
```

### 29:BA4F

Phase selector for $68.

```asm
; Source    M   X   Instruction       Interpretation
29:BA4F   8   8   LDX $01
29:BA51   8   8   JMP ($BA54,X)     ; Phase 8 reaches an additional verified setup call.
```

### 29:C3E7

Alternate scene phase 8.

```asm
; Source    M   X   Instruction       Interpretation
29:C3E7   8   8   LDA #$7F
29:C3E9   8   8   STA $1F4F         ; Write $1F4F separately.
29:C3EC   8   8   LDX $02
29:C3EE   8   8   JSR ($C3FF,X)     ; The first two words select setup and countdown.
29:C3F1   8   8   LDA $02
29:C3F3   8   8   CMP #$12
29:C3F5   8   8   BMI $29:C3FA      ; Small action values bypass the additional routine.
29:C3F7   8   8   JSR $C740
29:C3FA   8   8   JSL $00D859
29:C3FE   8   8   RTS
```

### 29:C41F

Additional setup and release for $68.

```asm
; Source    M   X   Instruction       Interpretation
29:C41F   8   8   LDA #$02
29:C421   8   8   STA $02           ; Action 2 will resume directly at $C42B.
29:C423   8   8   JSL $2AC082       ; Same long call as the supplied sites.
29:C427   8   8   LDA #$3C
29:C429   8   8   STA $33           ; Store 60 and fall through.
29:C42B   8   8   DEC $33
29:C42D   8   8   BPL $29:C43F      ; Wait through zero, including the first decrement on setup.
29:C42F   8   8   JSL $2AC0AE       ; Release on the sixtieth later visit.
29:C433   8   8   LDX #$20
29:C435   8   8   LDY #$1C
29:C437   8   8   JSL $018000       ; Issue another request with X=$20 and Y=$1C.
29:C43B   8   8   LDA #$04
29:C43D   8   8   STA $02           ; Select action 4.
29:C43F   8   8   RTS
```

### 2A:D0D4

Sigma Virus ID $5E.

```asm
; Source    M   X   Instruction       Interpretation
2A:D0D4   8   8   LDX $01
2A:D0D6   8   8   JSR ($D0DD,X)     ; Phase 4 selects the long delay.
2A:D0D9   8   8   JSR $DCC7
2A:D0DC   8   8   RTL
```

### 2A:D674

Sigma Virus phase 4.

```asm
; Source    M   X   Instruction       Interpretation
2A:D674   8   8   LDA #$7F
2A:D676   8   8   STA $1F4F         ; Set the separate $1F4F byte.
2A:D679   8   8   LDX $02
2A:D67B   8   8   JSR ($D6A8,X)     ; Use +$02 as a byte offset.
2A:D67E   8   8   LDA $08A4
2A:D681   8   8   BNE $2A:D68F      ; Conditional work after the selected action.
2A:D683   8   8   JSR $DA18
2A:D686   8   8   JSR $DB72
2A:D689   8   8   JSR $D939
2A:D68C   8   8   JSR $DD04
2A:D68F   8   8   JSR $D8EB
2A:D692   8   8   LDA $08A8
2A:D695   8   8   BEQ $2A:D6A7      ; Skip the final countdown when disabled.
2A:D697   8   8   DEC $08A9
2A:D69A   8   8   BNE $2A:D6A7
2A:D69C   8   8   LDA #$BD
2A:D69E   8   8   STA $08A9
2A:D6A1   8   8   LDA #$7B
2A:D6A3   8   8   JSL $00851E
2A:D6A7   8   8   RTS
```

### 2A:D6CE

Additional setup for $5E.

```asm
; Source    M   X   Instruction       Interpretation
2A:D6CE   8   8   JSL $2AC082       ; A second bank $2A site invokes the exact helper.
2A:D6D2   8   8   LDA #$F6
2A:D6D4   8   8   LDY #$03
2A:D6D6   8   8   JSL $0084FB       ; Issue a control request.
2A:D6DA   8   8   LDA #$01
2A:D6DC   8   8   STA $09E6
2A:D6DF   8   8   STZ $089E
2A:D6E2   8   8   STZ $0888
2A:D6E5   8   8   STZ $0889
2A:D6E8   8   8   STZ $088A
2A:D6EB   8   8   LDA #$78
2A:D6ED   8   8   STA $39           ; Store 120 in +$39 without decrementing.
2A:D6EF   8   8   INC $02
2A:D6F1   8   8   INC $02           ; Advance the selector by two.
2A:D6F3   8   8   RTS
```

### 2A:D6F4

Sigma Virus countdown.

```asm
; Source    M   X   Instruction       Interpretation
2A:D6F4   8   8   DEC $39
2A:D6F6   8   8   BNE $2A:D703      ; Nonzero waits.
2A:D6F8   8   8   INC $089E
2A:D6FB   8   8   JSL $2AC0AE       ; Release after 120 subsequent visits.
2A:D6FF   8   8   INC $02
2A:D701   8   8   INC $02           ; Continue at offset 4.
2A:D703   8   8   RTS
```

### 80:CE8A

Begin the scheduling checks.

```asm
; Source    M   X   Instruction       Interpretation
80:CE8A  16   8   SEP #$20          ; Narrow A after either prologue path.
80:CE8C   8   8   INC $09CC
80:CE8F   8   8   STZ $1F1E
80:CE92   8   8   LDX $1F27         ; The type 3 gate also controls an earlier pass.
80:CE95   8   8   BEQ $80:CE9C      ; Zero takes its ordinary branch.
80:CE97   8   8   JSR $CF60
80:CE9A   8   8   BRA $80:CE9F
```

### 80:CE9C

Check the player before the bosses.

```asm
; Source    M   X   Instruction       Interpretation
80:CE9C   8   8   JSR $CF4F
80:CE9F   8   8   LDX $1F24         ; The player uses $1F24, outside the setup writes.
80:CEA2   8   8   BNE $80:CEA8      ; Only nonzero $1F24 skips the call here.
80:CEA4   8   8   JSL $089428       ; The player pass sets its own D at $09D8.
80:CEA8   8   8   STZ $0A04
80:CEAB   8   8   LDA $1F35
80:CEAE   8   8   BNE $80:CECA      ; $1F35 can move the weapon passes after the enemy pass.
80:CEB0   8   8   LDA $1F25
80:CEB3   8   8   BEQ $80:CEBA      ; Zero uses ordinary weapon processing.
80:CEB5   8   8   JSR $D0C2
80:CEB8   8   8   BRA $80:CEBD
```

### 80:CEBA

Second check of $1F25.

```asm
; Source    M   X   Instruction       Interpretation
80:CEBA   8   8   JSR $D0A0
80:CEBD   8   8   LDA $1F25         ; Both early passes sample the same gate.
80:CEC0   8   8   BEQ $80:CEC7      ; Use the ordinary second pass on zero.
80:CEC2   8   8   JSR $D124
80:CEC5   8   8   BRA $80:CECA
```

### 80:CEC7

Projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEC7   8   8   JSR $D107
80:CECA   8   8   LDA $1F26
80:CECD   8   8   BEQ $80:CED4      ; Zero $1F26 selects the ordinary pass.
80:CECF   8   8   JSR $D17C         ; Nonzero selects the restricted projectile pass.
80:CED2   8   8   BRA $80:CED7
```

### 80:CED4

Item pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CED4   8   8   JSR $D15A
80:CED7   8   8   LDX $1F28
80:CEDA   8   8   BEQ $80:CEE1      ; Zero $1F28 selects the ordinary pass.
80:CEDC   8   8   JSR $CFC3         ; Nonzero selects the restricted pass.
80:CEDF   8   8   BRA $80:CEE4
```

### 80:CEE1

Choose the type 3 body pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CEE1   8   8   JSR $CFA1
80:CEE4   8   8   LDA $1F27
80:CEE7   8   8   BEQ $80:CEEE      ; Zero $1F27 selects the ordinary walker.
80:CEE9   8   8   JSR $D1E3         ; Use the restricted walker otherwise.
80:CEEC   8   8   BRA $80:CEF1
```

### 80:CEEE

Check whether weapon passes were deferred.

```asm
; Source    M   X   Instruction       Interpretation
80:CEEE   8   8   JSR $D1C1         ; Run ordinary actors.
80:CEF1   8   8   LDA $1F35
80:CEF4   8   8   BEQ $80:CF10      ; Zero skips the late passes.
80:CEF6   8   8   LDA $1F25         ; Read the current $1F25 after the actor call. The boss can change it mid-pass.
80:CEF9   8   8   BEQ $80:CF00
80:CEFB   8   8   JSR $D0C2
80:CEFE   8   8   BRA $80:CF03
```

### 80:CF00

Deferred weapon checks.

```asm
; Source    M   X   Instruction       Interpretation
80:CF00   8   8   JSR $D0A0
80:CF03   8   8   LDA $1F25         ; Read $1F25 again for the second pass.
80:CF06   8   8   BEQ $80:CF0D
80:CF08   8   8   JSR $D124
80:CF0B   8   8   BRA $80:CF10
```

### 80:CF0D

Later work observes the changed gates immediately.

```asm
; Source    M   X   Instruction       Interpretation
80:CF0D   8   8   JSR $D107
80:CF10   8   8   LDA #$80
80:CF12   8   8   STA $1F2E
80:CF15   8   8   LDX $1F2B
80:CF18   8   8   BNE $80:CF1E      ; Nonzero $1F2B skips $08:C314.
80:CF1A   8   8   JSL $08C314
80:CF1E   8   8   STZ $1F2E
80:CF21   8   8   LDX $1F2B
80:CF24   8   8   BNE $80:CF2F      ; The same gate can skip all three following routines.
80:CF26   8   8   JSR $DDDC
80:CF29   8   8   JSR $D228
80:CF2C   8   8   JSR $DEDC
80:CF2F   8   8   LDX $1F29
80:CF32   8   8   BEQ $80:CF39      ; Zero $1F29 selects the ordinary type 1 pass.
80:CF34   8   8   JSR $D02D         ; Enter its restricted pass otherwise.
80:CF37   8   8   BRA $80:CF3C
```

### 80:CF39

Last paired pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CF39   8   8   JSR $D008
80:CF3C   8   8   LDX $1F2A
80:CF3F   8   8   BEQ $80:CF46      ; Zero $1F2A selects the ordinary pass.
80:CF41   8   8   JSR $D07F         ; Use its restricted pass otherwise.
80:CF44   8   8   BRA $80:CF49
```

### 80:D1C1

Ordinary actor pass can switch modes mid-loop.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18
80:D1C6  16   8   TCD               ; D starts at $0D18.
80:D1C7  16   8   SEP #$30          ; Set byte A and indexes before dispatch.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Ignore inactive slots.
80:D1CD   8   8   JSR $D211         ; Save position and use the type 3 table.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE      ; If setup changed $1F27, the next slot uses restricted rules.
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Scan 15 records of $40 bytes below $10D8.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D1E3

Restricted actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D1E3   8   8   REP #$20
80:D1E5  16   8   LDA #$0D18
80:D1E8  16   8   TCD
80:D1E9  16   8   SEP #$30          ; Reestablish M8 X8.
80:D1EB   8   8   LDA $00
80:D1ED   8   8   BEQ $80:D1FE      ; Ignore zero status.
80:D1EF   8   8   BPL $80:D1F6      ; Positive actors skip state updates.
80:D1F1   8   8   JSR $D21B         ; Negative status, including the $80 written by setup, skips position saving and executes the handler.
80:D1F4   8   8   BRA $80:D1FE
```

### 80:D1F6

Restricted positive actor and loop tail.

```asm
; Source    M   X   Instruction       Interpretation
80:D1F6   8   8   LDA $0E
80:D1F8   8   8   BPL $80:D1FE      ; Only the visibility high bit admits the alternate service for a positive slot.
80:D1FA   8   8   JSL $00D834
80:D1FE   8   8   LDA $1F27
80:D201   8   8   BEQ $80:D1D0      ; After release clears $1F27 the following slot resumes ordinary rules.
80:D203   8   8   REP #$21
80:D205  16   8   TDC
80:D206  16   8   ADC #$0040
80:D209  16   8   CMP #$10D8
80:D20C  16   8   BCC $80:D1E8      ; Step through the same records.
80:D20E  16   8   SEP #$30
80:D210   8   8   RTS
```

### 80:D211

Actor dispatch used by every reviewed owner.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Save X on the ordinary path.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Save Y on the ordinary path.
80:D21B  16   8   SEP #$20          ; The negative restricted path joins here.
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Clear the visibility high bit.
80:D221   8   8   LDA $0A           ; Double the local actor ID.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Little-endian table words use the program bank. $80 mirrors $00 here.
```

### 80:FDD1

Adult Morph Moth bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FDD1   8   8   JSL $298820       ; Type 3 ID $4B.
80:FDD5   8   8   RTS
```

### 80:FE17

Agile Flyer bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE17   8   8   JSL $15F000       ; Type 3 ID $59.
80:FE1B   8   8   RTS
```

### 80:FE40

Serges Tank controller bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE40   8   8   JSL $02CC84       ; Type 3 ID $63.
80:FE44   8   8   RTS
```

### 80:FE59

Alternate scene bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE59   8   8   JSL $29BA44       ; Type 3 ID $68.
80:FE5D   8   8   RTS
```

### 80:FE30

Sigma Virus bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FE30   8   8   JSL $2AD0D4       ; Type 3 ID $5E.
80:FE34   8   8   RTS
```

### 80:CE73

Scheduler prologue.

```asm
; Source    M   X   Instruction       Interpretation
80:CE73   8   8   PHP
80:CE74   8   8   PHD
80:CE75   8   8   REP #$20          ; Use word A for the coordinate copies.
80:CE77  16   8   SEP #$10          ; Set byte indexes independent of caller widths.
80:CE79  16   8   LDX $1F2B
80:CE7C  16   8   BNE $80:CE8A      ; Nonzero $1F2B skips saving the player coordinates before dispatch.
80:CE7E  16   8   LDA $09DD
80:CE81  16   8   STA $09FA         ; Save player X.
80:CE84  16   8   LDA $09E0
80:CE87  16   8   STA $09FC         ; Save player Y.
```

### 08:9428

Set player D.

```asm
; Source    M   X   Instruction       Interpretation
08:9428   8   8   PHP
08:9429   8   8   PHD
08:942A   8   8   SEP #$30          ; Select byte A and indexes.
08:942C   8   8   PEA $09D8
08:942F   8   8   PLD               ; Set D to $09D8 for the player update.
```

### 08:946B

Player selection before the state table.

```asm
; Source    M   X   Instruction       Interpretation
08:946B  16   8   SEP #$20
08:946D   8   8   JSR $BECC         ; The selector can be blocked even though the player pass is active.
08:9470   8   8   JSR $C43E
08:9473   8   8   JSR $C452
08:9476   8   8   JSR $C475
08:9479   8   8   LDX $01
08:947B   8   8   JSR ($94C6,X)     ; Select the outer player phase.
```

### 08:BECB

Selection suppressed.

```asm
; Source    M   X   Instruction       Interpretation
08:BECB   8   8   RTS               ; Return without changing the selection.
```

### 08:BECC

Selection throttle.

```asm
; Source    M   X   Instruction       Interpretation
08:BECC   8   8   LDA $AB
08:BECE   8   8   BEQ $08:BED3      ; A zero timer admits the remaining gates.
08:BED0   8   8   DEC $AB
08:BED2   8   8   RTS
```

### 08:BED3

One consumer of the persistent $1F45 byte.

```asm
; Source    M   X   Instruction       Interpretation
08:BED3   8   8   LDA $1F36
08:BED6   8   8   BNE $08:BECB      ; A victory signal also suppresses this path.
08:BED8   8   8   LDA $6E
08:BEDA   8   8   BNE $08:BECB      ; The marker at player +$6E can stop it earlier.
08:BEDC   8   8   LDA $35
08:BEDE   8   8   BNE $08:BECB
08:BEE0   8   8   LDA $7E
08:BEE2   8   8   LSR A
08:BEE3   8   8   BCS $08:BECB
08:BEE5   8   8   LDA $1F45
08:BEE8   8   8   BNE $08:BECB      ; Any nonzero $1F45 returns immediately.
08:BEEA   8   8   LDA $02
08:BEEC   8   8   CMP #$18
08:BEEE   8   8   BEQ $08:BECB      ; Action $18 also exits.
08:BEF0   8   8   CMP #$42
08:BEF2   8   8   BEQ $08:BECB      ; Action $42 also exits.
08:BEF4   8   8   LDA $3B
08:BEF6   8   8   AND #$0C
08:BEF8   8   8   CMP #$0C
08:BEFA   8   8   BNE $08:BF09
08:BEFC   8   8   LDA $1FD0
08:BEFF   8   8   BIT #$04
08:BF01   8   8   BEQ $08:BF09
08:BF03   8   8   LDA #$12
08:BF05   8   8   STA $33           ; One later branch writes player selection $12.
08:BF07   8   8   BRA $08:BF56
```

### 08:C92B

Independent countdown gate.

```asm
; Source    M   X   Instruction       Interpretation
08:C92B   8   8   PHP
08:C92C   8   8   SEP #$30          ; Force byte widths after saving P.
08:C92E   8   8   LDA $1F2C
08:C931   8   8   BNE $08:C929      ; Nonzero $1F2C exits before decrementing +$13.
08:C933   8   8   DEC $13
08:C935   8   8   BNE $08:C929      ; A nonexpired counter uses the same exit.
```

### 08:C929

Counter exit.

```asm
; Source    M   X   Instruction       Interpretation
08:C929   8   8   PLP               ; Restore saved P.
```

### 08:C92A

Long return.

```asm
; Source    M   X   Instruction       Interpretation
08:C92A   8   8   RTL               ; Exit without changing the countdown on the blocked path.
```

### 08:9611

Admit pending player requests.

```asm
; Source    M   X   Instruction       Interpretation
08:9611   8   8   LDA $A3
08:9613   8   8   BPL $08:962F      ; A clear request bit keeps the current action.
08:9615   8   8   JSR $B99E         ; Filter pending requests against the current action.
08:9618   8   8   BEQ $08:962F      ; Rejection skips the clear. The byte can remain pending.
08:961A   8   8   LDA $A3
08:961C   8   8   AND #$7F          ; Extract the even action offset.
08:961E   8   8   JSR $C664         ; Commit the action and reset phase.
08:9621   8   8   LDA $A5
08:9623   8   8   BPL $08:962D      ; Skip the override when saved-phase bit 7 is clear.
08:9625   8   8   LDA #$80
08:9627   8   8   TRB $A5           ; Consume the saved-phase flag.
08:9629   8   8   LDA $A6
08:962B   8   8   STA $03           ; Install +$A6 as the phase.
08:962D   8   8   STZ $A3           ; Only an admitted request is cleared here.
08:962F   8   8   LDX $02
08:9631   8   8   JMP ($9634,X)     ; Use program bank $08 and the action byte directly.
```

### 08:B99E

Player request admission predicate.

```asm
; Source    M   X   Instruction       Interpretation
08:B99E   8   8   LDA $02
08:B9A0   8   8   CMP #$0C
08:B9A2   8   8   BEQ $08:B9B0      ; Current action $0C rejects every request.
08:B9A4   8   8   CMP #$58
08:B9A6   8   8   BNE $08:B9B0      ; Actions other than $0C or $58 allow it.
08:B9A8   8   8   LDA $A3
08:B9AA   8   8   CMP #$8C
08:B9AC   8   8   BEQ $08:B9B1      ; Action $58 admits only $8C, so $98 and $9E remain pending.
08:B9AE   8   8   LDA #$00          ; Return Z set for rejection.
08:B9B0   8   8   RTS
```

### 08:B9B1

Exception for $8C.

```asm
; Source    M   X   Instruction       Interpretation
08:B9B1   8   8   LDA #$01          ; Z clear signals acceptance.
08:B9B3   8   8   RTS
```

### 08:C664

Commit action.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02           ; Replace the current action byte.
08:C666   8   8   STZ $03           ; Start with phase zero.
08:C668   8   8   RTS
```

### 08:A734

Action $18 after admission of $98.

```asm
; Source    M   X   Instruction       Interpretation
08:A734   8   8   RTS               ; This action returns immediately. The scheduler can still update other player logic.
```

### 08:A73E

Action $1E after admission of $9E.

```asm
; Source    M   X   Instruction       Interpretation
08:A73E   8   8   LDX $03
08:A740   8   8   JMP ($A743,X)     ; Dispatch by +$03. A normal $9E starts at offset zero.
```

### 29:8820

Morph Moth adult.

```asm
; Source    M   X   Instruction       Interpretation
29:8820   8   8   LDX $01
29:8822   8   8   JMP ($8825,X)     ; Phase 4 uses a private selector while lending +$02 and +$03 to the common task.
```

### 29:8CC0

Morph Moth defeat milestones.

```asm
; Source    M   X   Instruction       Interpretation
29:8CC0   8   8   LDX $3E
29:8CC2   8   8   JSR ($8CD0,X)     ; Select among four substeps using +$3E.
29:8CC5   8   8   LDA $3E
29:8CC7   8   8   CMP #$06
29:8CC9   8   8   BCS $29:8CCF      ; Skip ordinary visibility at offset 6 or higher.
29:8CCB   8   8   JML $00D859
```

### 29:8CCF

Final phase return.

```asm
; Source    M   X   Instruction       Interpretation
29:8CCF   8   8   RTL               ; Return to the type 3 bridge.
```

### 29:8D1A

First shared gate for Morph Moth.

```asm
; Source    M   X   Instruction       Interpretation
29:8D1A   8   8   JSL $2ABFCB       ; Start or continue the common opening.
29:8D1E   8   8   LDA $02
29:8D20   8   8   BEQ $29:8D4E      ; Movement waits while +$02 is zero. Release changes it to 2 before this test.
29:8D22   8   8   JSL $00D919       ; Begin motion on the release visit itself.
29:8D26   8   8   REP #$20
29:8D28  16   8   LDA #$FC00
29:8D2B  16   8   CMP $1C
29:8D2D  16   8   BCC $29:8D31
29:8D2F  16   8   STA $1C
29:8D31  16   8   SEP #$20
29:8D33   8   8   JSR $8DB9
29:8D36   8   8   JSL $08CD5E
29:8D3A   8   8   LDA $2B
29:8D3C   8   8   BIT #$03
29:8D3E   8   8   BEQ $29:8D44
29:8D40   8   8   STZ $1A
29:8D42   8   8   STZ $1B
29:8D44   8   8   BIT #$04
29:8D46   8   8   BEQ $29:8D4E      ; Wait for the ground bit.
29:8D48   8   8   LDA #$04
29:8D4A   8   8   STA $3E           ; Advance the private selector.
29:8D4C   8   8   STZ $33           ; Clear the shared result.
29:8D4E   8   8   RTS
```

### 29:8D4F

Second shared gate for Morph Moth.

```asm
; Source    M   X   Instruction       Interpretation
29:8D4F   8   8   JSL $2ABFCB
29:8D53   8   8   LDA $33
29:8D55   8   8   BEQ $29:8D60      ; Require a nonzero result from +$33.
29:8D57   8   8   STZ $3A
29:8D59   8   8   JSR $8DB9
29:8D5C   8   8   LDA #$06
29:8D5E   8   8   STA $3E           ; Select the final poll.
29:8D60   8   8   RTS
```

### 29:8D61

Third shared gate for Morph Moth.

```asm
; Source    M   X   Instruction       Interpretation
29:8D61   8   8   JSL $2ABFCB
29:8D65   8   8   LDA $33
29:8D67   8   8   BMI $29:8D6A      ; Only negative +$33 advances to linked cleanup.
29:8D69   8   8   RTS
```

### 29:8D6A

Morph Moth final cleanup.

```asm
; Source    M   X   Instruction       Interpretation
29:8D6A   8   8   REP #$30
29:8D6C  16  16   LDX $38
29:8D6E  16  16   STZ $0000,X       ; Clear the linked record using word X.
29:8D71  16  16   STZ $0002,X
29:8D74  16  16   SEP #$30
29:8D76   8   8   JSL $08E2DF
29:8D7A   8   8   BEQ $29:8D8B      ; Select the alternate completion branch when appropriate.
29:8D7C   8   8   LDA #$FF
29:8D7E   8   8   STA $1FBF
29:8D81   8   8   LDA #$01
29:8D83   8   8   STA $1F36         ; Signal ordinary victory.
29:8D86   8   8   JSL $00DB5C       ; Release the actor.
29:8D8A   8   8   RTS
```

### 29:8CD8

Adult entry before polling.

```asm
; Source    M   X   Instruction       Interpretation
29:8CD8   8   8   LDA #$01
29:8CDA   8   8   STA $1F1D
29:8CDD   8   8   JSL $08DCDD       ; Request the player response separately.
29:8CE1   8   8   JSR $8EF6
29:8CE4   8   8   LDA $11
29:8CE6   8   8   AND #$BF
29:8CE8   8   8   ORA $1F2D
29:8CEB   8   8   STA $11
29:8CED   8   8   LDA #$86
29:8CEF   8   8   STA $3B
29:8CF1   8   8   LDA #$01
29:8CF3   8   8   STA $3A
29:8CF5   8   8   JSR $8DB9
29:8CF8   8   8   LDA #$09
29:8CFA   8   8   JSL $08C690
29:8CFE   8   8   LDA $36
29:8D00   8   8   TSB $11
29:8D02   8   8   LDA #$40
29:8D04   8   8   STA $1E
29:8D06   8   8   STZ $1F
29:8D08   8   8   REP #$20
29:8D0A  16   8   STZ $1A
29:8D0C  16   8   STZ $1C
29:8D0E  16   8   LDA #$D61B
29:8D11  16   8   STA $20
29:8D13  16   8   SEP #$20
29:8D15   8   8   LDA #$02
29:8D17   8   8   STA $3E           ; Set the private selector to 2. The first opening call occurs on the next visit.
29:8D19   8   8   RTS
```

## Sources

- `docs/bosses/X2.md`
- `docs/parity/native-code/x2/x2-boss-damage.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/parity/native-code/x2/x2-service-018011.md`
- `XSharp.Bosses.X2/Controllers/MorphMothControl.cs`
- `XSharp.Bosses.X2/MorphMoth.cs`
- `XSharp.Tests/X2MorphMothControlTests.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeControl.cs`
- `XSharp.Bosses.X2/WireSponge.cs`
- `XSharp.Tests/X2WireSpongeControlTests.cs`

## Open questions

- Static comparison suggests a one-visit difference. Starting at the first $29:8D1A poll, native movement starts on poll 61. MorphMoth.cs starts defeatDelay at zero and enables movement on the 60th eligible DeathFall poll. The controller test supplies the three gates directly. WireSponge.cs uses a local delay and explosion completion. No live timing or scheduler equivalence was tested.
- External writers can alter requests or clear residual gates. This review does not establish their total lifetime, overlapping defeat behavior or the duration of the external task.
