# X1 — Stage $01 four-column contact and timed child requests

X1 type 1 ID $16 has one matching stage tuple, stage $01 event 35 (zero-based), parameter $00 at (4544,656). After one initialization, player position and HP gate an admitted-call cycle of 240, 60 and 255 visits. The last phase scans up to four displaced contact regions on 254 visits. It makes bounded type 1 ID $1B requests before each contact test. The first overlap alters player motion and ends the scan. This controller remains resident across cycles. The controller is at $81:F483 (file $00F483). In the fixed-camera replay, relative request $0B first writes $7E:6D28, $7E:6914, $7E:6758 and $7E:637C. Using center Y plus half-height alone would place each write $40 bytes too far into the map.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Controller direct page | +$01 | 1 | One-time initialization marker. | `81:F483`, `81:F487` |
| Controller direct page | +$02 | 1 | Even phase displacement 0, 2 or 4. | `81:F4D0`, `81:F4EB`, `81:F537`, `81:F564` |
| Controller direct page | +$03 | 1 | Eligible-column countdown, initially 1, subsequently 15. | `81:F51B`, `81:F63A`, `81:F640` |
| Controller direct page | +$05 | 2 | Current column integer X, left at the last test. | `81:F58C`, `81:F663` |
| Controller direct page | +$08 | 2 | Vertical displacement reused as the absolute center while testing. | `81:F528`, `81:F571`, `81:F594`, `81:F5E4`, `81:F67A` |
| Controller direct page | +$0B | 1 | Phase countdown, loaded with 240, 60 or 255. | `81:F48B`, `81:F4DB`, `81:F4E7`, `81:F52B`, `81:F53B`, `81:F554`, `81:F55A` |
| Controller direct page | +$0C | 1 | Remaining successful requests for this active phase. | `81:F51F`, `81:F630`, `81:F648` |
| Controller direct page | +$16 | 1 | Motion countdown seeded to 37 and later 33. | `81:F515`, `81:F602`, `81:F608`, `81:F619`, `81:F61F` |
| Controller direct page | +$17 | 1 | Alternates the two rate update services. | `81:F517`, `81:F5FE`, `81:F60A`, `81:F621` |
| Controller direct page | +$18 | 2 | Saved displacement across the four tests. | `81:F573`, `81:F57D`, `81:F5E2` |
| Controller direct page | +$1A | 2 | Horizontal rate initially zero. | `81:F493`, `81:F495` |
| Controller direct page | +$1C | 2 | Signed vertical rate in units of 1/256 pixel per integration. | `81:F526`, `81:F60E`, `81:F612`, `81:F627`, `81:F629` |
| Controller direct page | +$1E | 2 | Initialized to word $0002 with two byte stores. Later use unresolved. | `81:F48D`, `81:F491` |
| Controller direct page | +$20 | 2 | Borrowed word past the nominal slot for the current contact row pointer. | `81:F569`, `81:F56F`, `81:F587`, `81:F5E0` |
| Player $0BA8 | +$05 | 2 | Integer X, gated then adjusted on contact. | `81:F4A0`, `81:F5C0`, `81:F5C8` |
| Player $0BA8 | +$08 | 2 | Integer Y, gated then optionally reduced by one. | `81:F4AD`, `81:F5B6`, `81:F5BD` |
| Player $0BA8 | +$1C | 2 | Signed vertical rate, low byte alone cleared at phase expiry. | `81:F561`, `81:F5A6`, `81:F5AB` |
| Player $0BA8 | +$22 | 2 | Second X operand used on contact. | `81:F5C4` |
| Player $0BA8 | +$27 | 1 | HP/status byte. Exact $80 selects a separate path. | `81:F4B7` |
| Player $0BA8 | +$2F | 1 | Set to eight when overlap is accepted. | `81:F5D4` |
| Player $0BA8 | +$3C | 1 | Contact marker, cleared on each admitted call and set on the first overlap. | `81:F4C6`, `81:F5CF` |
| Child slot in X | +$0A | 1 | Local selector $1B. | `81:F64F` |
| Child slot in X | +$0B | 1 | Parameter $80, tested in child startup. | `81:F654`, `82:F1A6` |
| Child slot in X | +$0C | 2 | Address of the requesting slot. | `81:F685` |
| Contact rows $86DE03 | +$02 | 1 | Half-width $10 for all four zero-offset rows, stride four. | `81:F581`, `81:F587`, `81:F59E` |
| Contact rows $86DE03 | +$03 | 1 | Half-heights $88, $80, $70 and $78. Centers in row order are ($11F0,$0248), ($13D0,$0240), ($14B0,$0230), ($1650,$0238). | `81:F581`, `81:F58E`, `81:F59E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3FB` | `BD F4` | `80` | `80:F4BD` | `80:D36F` | Word table $F3CF plus twice local ID $16. |
| `80:F3FB` | `BD F4` | `80` | `80:F4BD` | `80:D396` | Word table $F3CF plus twice local ID $16. |
| `80:F4BE` | `83 F4 81` | encoded | `81:F483` | `80:F4BD` | Three-byte little-endian controller address. |
| `81:F4D5` | `DB F4` | `81` | `81:F4DB` | `81:F4D2` | Even offset $00. Initial delay and four setup calls. |
| `81:F4D7` | `2B F5` | `81` | `81:F52B` | `81:F4D2` | Even offset $02. Secondary delay and activation. |
| `81:F4D9` | `43 F5` | `81` | `81:F543` | `81:F4D2` | Even offset $04. Active scan and reset. |
| `81:F49A` | `7D 8F 84` | encoded | `84:8F7D` | `81:F499` | Select the initial program. |
| `81:F4BF` | `E9 F5` | `81` | `81:F5E9` | `81:F4BE` | Handle special player status. |
| `81:F4CA` | `FE F5` | `81` | `81:F5FE` | `81:F4C9` | Update the displacement. |
| `81:F4CD` | `52 8F 84` | encoded | `84:8F52` | `81:F4CC` | Common program tick. |
| `81:F4E2` | `7D 8F 84` | encoded | `84:8F7D` | `81:F4E1` | Select program 0 during setup. |
| `81:F506` | `11 80 84` | encoded | `84:8011` | `81:F505` | Submit one column request. |
| `81:F532` | `7D 8F 84` | encoded | `84:8F7D` | `81:F531` | Rearm program 1. |
| `81:F540` | `8B F6` | `81` | `81:F68B` | `81:F53F` | Issue the activation requests. |
| `81:F54D` | `CD 88 80` | encoded | `80:88CD` | `81:F54C` | Control request gated by the global counter. |
| `81:F551` | `52 8F 84` | encoded | `84:8F52` | `81:F550` | Second tick during the active phase. |
| `81:F55F` | `8B F6` | `81` | `81:F68B` | `81:F55E` | Issue the closing requests. |
| `81:F599` | `30 F6` | `81` | `81:F630` | `81:F598` | Offer this column a child request. |
| `81:F59F` | `0E 9C 84` | encoded | `84:9C0E` | `81:F59E` | Test the local contact record against X=$0BA8. |
| `81:F615` | `74 81 82` | encoded | `82:8174` | `81:F614` | Decrease vertical rate and integrate. |
| `81:F62C` | `B2 81 82` | encoded | `82:81B2` | `81:F62B` | Increase vertical rate and integrate. |
| `81:F635` | `6E 80 82` | encoded | `82:806E` | `81:F634` | Camera margin test. |
| `81:F643` | `D3 82 82` | encoded | `82:82D3` | `81:F642` | Find a small slot, Z set on success. |
| `81:F65A` | `86 90 84` | encoded | `84:9086` | `81:F659` | First position sample. |
| `81:F671` | `86 90 84` | encoded | `84:9086` | `81:F670` | Second position sample. |
| `81:F691` | `00 80 84` | encoded | `84:8000` | `81:F690` | Submit the current sequential request. |
| `81:F4F4` | `13 DE` | `86` | `86:DE13` | `81:F4F3` | Four-byte center rows, X component. |
| `81:F4FA` | `23 DE` | `86` | `86:DE23` | `81:F4F9` | Map Y origins for relative program $0B, 32 pixels above the nominal lower contact edges. |
| `81:F56D` | `03 DE` | `86` | `86:DE03` | `81:F56C` | First contact row address. |
| `81:F582` | `03 DE` | `86` | `86:DE03` | `81:F581` | Four contact rows selected in descending order. |
| `81:F58A` | `13 DE` | `86` | `86:DE13` | `81:F589` | Center X. |
| `81:F58F` | `15 DE` | `86` | `86:DE15` | `81:F58E` | Center Y. |
| `80:F405` | `D6 F4` | `80` | `80:F4D6` | `80:D36F` | Child selector $1B in the same $F3CF pool. |
| `80:F4D7` | `8B F1 82` | encoded | `82:F18B` | `80:F4D6` | Child long entry. |
| `82:F190` | `96 F1` | `82` | `82:F196` | `82:F18D` | Even offset $00. Initialize. |
| `82:F192` | `D0 F1` | `82` | `82:F1D0` | `82:F18D` | Even offset $02. Update. |
| `82:F194` | `D8 F2` | `82` | `82:F2D8` | `82:F18D` | Even offset $04. Alternate state. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DE13` | `035E13` | `81:F589`, `81:F58E` | 4 | 4 | 2 + 2 | 16 | Four absolute center X and Y pairs. Only contact and child Y add the current displacement. |
| `86:DE23` | `035E23` | `81:F4F9` | 4 | 2 | 2 | 8 | Four Y origins for map program $0B, read last to first. |
| `85:D8E0` | `02D8E0` | `81:F5ED` | 16 | 2 | 2 | 32 | Exact HP $80 copies sixteen words in descending address order to $03A0 before incrementing $A1. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D35B

Ordinary $20-byte record scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start at $1928 and step until $1D08, exclusive.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of the local flag before entry.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Twice the byte at D+$0A selects a word in program bank $80.
80:D372   8   8   REP #$21          ; Reestablish a 16-bit accumulator and clear carry even if the local controller returned wide.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Restricted update pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Skip empty slots.
80:D38C   8   8   BPL $80:D39B      ; A nonnegative header bypasses the controller here.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Negative headers still use the same local selector table.
80:D399   8   8   BRA $80:D3A3
```

### 80:D39B

Restricted fallback and next record.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Only a flagged skipped slot calls the alternate service.
80:D39F   8   8   JSL $8280B4
80:D3A3   8   8   REP #$21          ; Advance with a 16-bit accumulator.
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F4BD

Long-call bridge for local ID $16.

```asm
; Source    M   X   Instruction       Interpretation
80:F4BD   8   8   JSL $81F483       ; Call the controller with D at the current slot. The following RTS returns through the pool dispatch.
80:F4C1   8   8   RTS
```

### 81:F483

Initialize once and return.

```asm
; Source    M   X   Instruction       Interpretation
81:F483   8   8   LDX $01           ; Nonzero +$01 enters the positional gate.
81:F485   8   8   BNE $81:F49E
81:F487   8   8   INC $01
81:F489   8   8   LDA #$F0          ; Load a 240-visit delay and initialize local bookkeeping.
81:F48B   8   8   STA $0B
81:F48D   8   8   STZ $1F
81:F48F   8   8   LDA #$02
81:F491   8   8   STA $1E
81:F493   8   8   STZ $1A
81:F495   8   8   STZ $1B
81:F497   8   8   LDA #$01
81:F499   8   8   JSL $848F7D       ; Select program 1.
81:F49D   8   8   RTL               ; The gate also returns here with M16 and X8. RTL has no immediate operand.
```

### 81:F49E

Admit calls inside the player window and handle the special status.

```asm
; Source    M   X   Instruction       Interpretation
81:F49E   8   8   REP #$20
81:F4A0  16   8   LDA $0BAD
81:F4A3  16   8   CMP #$115C        ; Require unsigned $115C <= player X < $1800.
81:F4A6  16   8   BCC $81:F49D
81:F4A8  16   8   CMP #$1800
81:F4AB  16   8   BCS $81:F49D
81:F4AD  16   8   LDA $0BB0
81:F4B0  16   8   CMP #$0350        ; Player Y must be below $0350 as an unsigned coordinate.
81:F4B3  16   8   BCS $81:F49D
81:F4B5  16   8   SEP #$20
81:F4B7   8   8   LDA $0BCF
81:F4BA   8   8   CMP #$80          ; Exactly $80 requests the transfer path and returns without counting down.
81:F4BC   8   8   BNE $81:F4C2
81:F4BE   8   8   JSR $F5E9
81:F4C1   8   8   RTL
```

### 81:F4C2

Gate the common work and dispatch by an even phase.

```asm
; Source    M   X   Instruction       Interpretation
81:F4C2   8   8   AND #$7F
81:F4C4   8   8   BEQ $81:F4C1      ; Zero low seven HP bits freeze the cycle.
81:F4C6   8   8   STZ $0BE4         ; Clear the player contact byte before integration.
81:F4C9   8   8   JSR $F5FE         ; Integrate the local displacement on every admitted visit, even in the delay states.
81:F4CC   8   8   JSL $848F52
81:F4D0   8   8   LDX $02
81:F4D2   8   8   JMP ($F4D5,X)     ; Index the program-bank words directly by +$02.
```

### 81:F4DB

On delay expiry, prepare four requests in descending index order.

```asm
; Source    M   X   Instruction       Interpretation
81:F4DB   8   8   DEC $0B
81:F4DD   8   8   BNE $81:F52A      ; Earlier visits reach RTL with M8. Expiry reaches it with M16.
81:F4DF   8   8   LDA #$00
81:F4E1   8   8   JSL $848F7D
81:F4E5   8   8   LDA #$3C          ; Reload 60 and enter phase 2.
81:F4E7   8   8   STA $0B
81:F4E9   8   8   LDA #$02
81:F4EB   8   8   STA $02
81:F4ED   8   8   LDX #$06
81:F4EF   8   8   LDY #$0C
81:F4F1   8   8   REP #$20
81:F4F3  16   8   LDA $DE13,Y       ; Y selects X from the four-byte center rows at $86DE13.
81:F4F6  16   8   STA $002C
81:F4F9  16   8   LDA $DE23,X       ; X reads the four map Y origins at $86:DE23. In row order 688, 672, 640 and 656 equal center Y plus half-height minus 32. The active displacement is absent here.
81:F4FC  16   8   STA $002E
81:F4FF  16   8   SEP #$20
81:F501   8   8   LDA #$0B
81:F503   8   8   PHX
81:F504   8   8   PHY
81:F505   8   8   JSL $848011       ; Issue A=$0B with coordinates in $002C and $002E. Both indices survive the call on the stack.
81:F509   8   8   PLY
81:F50A   8   8   PLX
81:F50B   8   8   DEY
81:F50C   8   8   DEY
81:F50D   8   8   DEY
81:F50E   8   8   DEY
81:F50F   8   8   DEX
81:F510   8   8   DEX
81:F511   8   8   BPL $81:F4F1      ; Step by four bytes in the center rows and two in the map Y rows.
81:F513   8   8   LDA #$25          ; Seed the longer first motion interval, eligible-column delay and quota.
81:F515   8   8   STA $16
81:F517   8   8   STZ $17
81:F519   8   8   LDA #$01
81:F51B   8   8   STA $03
81:F51D   8   8   LDA #$08
81:F51F   8   8   STA $0C
81:F521   8   8   REP #$20
81:F523  16   8   LDA #$0049        ; Seed vertical rate $0049 and clear the integer displacement.
81:F526  16   8   STA $1C
81:F528  16   8   STZ $08
81:F52A  16   8   RTL
```

### 81:F52B

End phase 2 and arm the active counter.

```asm
; Source    M   X   Instruction       Interpretation
81:F52B   8   8   DEC $0B
81:F52D   8   8   BNE $81:F542      ; Return early until the sixtieth admitted visit.
81:F52F   8   8   LDA #$01
81:F531   8   8   JSL $848F7D       ; Select program 1.
81:F535   8   8   LDA #$04
81:F537   8   8   STA $02
81:F539   8   8   LDA #$FF
81:F53B   8   8   STA $0B           ; Load 255. The first scan occurs on the next admitted visit.
81:F53D   8   8   LDX #$10
81:F53F   8   8   JSR $F68B         ; Send four consecutive requests beginning at $10.
81:F542   8   8   RTL
```

### 81:F543

Active entry and expiry path.

```asm
; Source    M   X   Instruction       Interpretation
81:F543   8   8   LDA $0B9C
81:F546   8   8   AND #$0F          ; The low nibble of the global counter gates one control request.
81:F548   8   8   BNE $81:F550
81:F54A   8   8   LDA #$75
81:F54C   8   8   JSL $8088CD
81:F550   8   8   JSL $848F52       ; Tick the palette program a second time in phase 4, including the expiry call.
81:F554   8   8   DEC $0B
81:F556   8   8   BNE $81:F567      ; Nonzero after decrement gives 254 scan opportunities. The zero visit resets without another scan.
81:F558   8   8   LDA #$F0
81:F55A   8   8   STA $0B
81:F55C   8   8   LDX #$0C
81:F55E   8   8   JSR $F68B         ; Request $0C through $0F.
81:F561   8   8   STZ $0BC4         ; M8 clears only the low player vertical-rate byte.
81:F564   8   8   STZ $02           ; Return to phase zero with the reloaded 240 count.
81:F566   8   8   RTL
```

### 81:F567

Test successive columns and respond to the first overlap.

```asm
; Source    M   X   Instruction       Interpretation
81:F567   8   8   REP #$10
81:F569   8  16   LDX $20
81:F56B   8  16   PHX               ; Preserve D+$20. Its temporary nonzero descriptor makes a vacant next slot unavailable to the child allocator until restoration at $81:F5E0.
81:F56C   8  16   LDX #$DE03
81:F56F   8  16   STX $20
81:F571   8  16   LDX $08
81:F573   8  16   STX $18           ; Save integer displacement separately.
81:F575   8  16   LDY #$000C
81:F578   8  16   REP #$21          ; REP also clears carry for address formation.
81:F57A  16  16   STY $0000
81:F57D  16  16   LDA $18
81:F57F  16  16   STA $08
81:F581  16  16   LDA #$DE03
81:F584  16  16   ADC $0000         ; Build a contact-record offset at $DE03 plus 12, 8, 4 or 0 in the normal data bank.
81:F587  16  16   STA $20
81:F589  16  16   LDA $DE13,Y       ; Load X from $86DE13+Y.
81:F58C  16  16   STA $05
81:F58E  16  16   LDA $DE15,Y
81:F591  16  16   CLC
81:F592  16  16   ADC $08           ; Add the saved displacement to the corresponding center Y.
81:F594  16  16   STA $08
81:F596  16  16   SEP #$20
81:F598   8  16   JSR $F630         ; Try the child request before checking player overlap.
81:F59B   8  16   LDX #$0BA8
81:F59E   8  16   JSL $849C0E       ; X points to the player. Carry set accepts this column.
81:F5A2   8  16   BCC $81:F5D9
81:F5A4   8  16   REP #$21
81:F5A6  16  16   LDA $0BC4
81:F5A9  16  16   BPL $81:F5AE
81:F5AB  16  16   STZ $0BC4         ; Clear the entire stored rate only when negative.
81:F5AE  16  16   LDA $0006
81:F5B1  16  16   CMP #$0005        ; Compare the vertical overlap result against five.
81:F5B4  16  16   BCC $81:F5C0
81:F5B6  16  16   LDA $0BB0
81:F5B9  16  16   CLC
81:F5BA  16  16   ADC #$FFFF
81:F5BD  16  16   STA $0BB0         ; If at least five, subtract one from player integer Y.
81:F5C0  16  16   LDA $0BAD
81:F5C3  16  16   CLC
81:F5C4  16  16   ADC $0BCA
81:F5C7  16  16   LSR A             ; Take the logical half of the wrapped 16-bit sum of player X and $0BCA.
81:F5C8  16  16   STA $0BAD
81:F5CB  16  16   SEP #$20
81:F5CD   8  16   LDA #$01
81:F5CF   8  16   STA $0BE4         ; Mark contact and set the second player byte to eight.
81:F5D2   8  16   LDA #$08
81:F5D4   8  16   STA $0BD7
81:F5D7   8  16   BRA $81:F5DF      ; Stop testing after this hit.
```

### 81:F5D9

Next lower index or common restoration.

```asm
; Source    M   X   Instruction       Interpretation
81:F5D9   8  16   DEY
81:F5DA   8  16   DEY
81:F5DB   8  16   DEY
81:F5DC   8  16   DEY
81:F5DD   8  16   BPL $81:F578      ; Continue on Y = 8, 4 or 0.
81:F5DF   8  16   PLX
81:F5E0   8  16   STX $20           ; Restore the borrowed word and the saved Y displacement. The X coordinate remains that of the last tested column.
81:F5E2   8  16   LDX $18
81:F5E4   8  16   STX $08
81:F5E6   8  16   SEP #$10          ; Restore byte indices.
81:F5E8   8   8   RTL
```

### 81:F5E9

Special status transfer control.

```asm
; Source    M   X   Instruction       Interpretation
81:F5E9   8   8   REP #$20
81:F5EB  16   8   LDX #$1E          ; Iterate over sixteen words in descending order.
81:F5ED  16   8   LDA $85D8E0,X
81:F5F1  16   8   STA $03A0,X
81:F5F4  16   8   DEX
81:F5F5  16   8   DEX
81:F5F6  16   8   BPL $81:F5ED
81:F5F8  16   8   SEP #$20
81:F5FA   8   8   INC $00A1         ; Signal completion and return without touching the phase counter.
81:F5FD   8   8   RTS
```

### 81:F5FE

First motion direction.

```asm
; Source    M   X   Instruction       Interpretation
81:F5FE   8   8   LDX $17
81:F600   8   8   BNE $81:F619
81:F602   8   8   DEC $16           ; Decrement the local interval before integrating.
81:F604   8   8   BNE $81:F614
81:F606   8   8   LDA #$21          ; On expiry set 33, change direction for the next call and seed $FF7D.
81:F608   8   8   STA $16
81:F60A   8   8   INC $17
81:F60C   8   8   LDA #$7D
81:F60E   8   8   STA $1C
81:F610   8   8   LDA #$FF
81:F612   8   8   STA $1D
81:F614   8   8   JSL $828174       ; Subtract two from the signed rate and integrate even on the transition call.
81:F618   8   8   RTS
```

### 81:F619

Opposite motion direction.

```asm
; Source    M   X   Instruction       Interpretation
81:F619   8   8   DEC $16           ; Same decrement-first timing.
81:F61B   8   8   BNE $81:F62B
81:F61D   8   8   LDA #$21
81:F61F   8   8   STA $16
81:F621   8   8   STZ $17
81:F623   8   8   LDA #$83          ; On expiry seed $0083 and switch the next call back.
81:F625   8   8   STA $1C
81:F627   8   8   LDA #$00
81:F629   8   8   STA $1D
81:F62B   8   8   JSL $8281B2       ; Add two to the rate and integrate. Stored positive Y rate moves toward smaller coordinates.
81:F62F   8   8   RTS
```

### 81:F630

Throttle successful child requests by eligible columns.

```asm
; Source    M   X   Instruction       Interpretation
81:F630   8  16   LDA $0C
81:F632   8  16   BEQ $81:F68A      ; No request after eight successes in this activation.
81:F634   8  16   JSL $82806E
81:F638   8  16   BCS $81:F68A      ; Carry set means the column is outside the camera margin. Skip it without consuming the interval.
81:F63A   8  16   DEC $03           ; First admitted column expires the initial count of one.
81:F63C   8  16   BNE $81:F68A
81:F63E   8  16   LDA #$0F
81:F640   8  16   STA $03           ; Reload 15 before trying allocation. A failed allocation consumes this interval.
81:F642   8  16   JSL $8282D3
81:F646   8  16   BNE $81:F68A      ; Failure skips setup, preserving quota and RNG even if only the borrowed next header was free.
81:F648   8  16   DEC $0C
81:F64A   8  16   INC $0000,X       ; Activate the new small slot.
81:F64D   8  16   LDA #$1B
81:F64F   8  16   STA $000A,X       ; Assign ID $1B and parameter $80.
81:F652   8  16   LDA #$80
81:F654   8  16   STA $000B,X
81:F657   8  16   REP #$21
81:F659  16  16   JSL $849086
81:F65D  16  16   AND #$0007
81:F660  16  16   STA $0000
81:F663  16  16   LDA $05
81:F665  16  16   CLC
81:F666  16  16   ADC #$FFF0
81:F669  16  16   CLC
81:F66A  16  16   ADC $0000
81:F66D  16  16   STA $0005,X       ; X = column X minus 16 plus the low three bits of the first sample.
81:F670  16  16   JSL $849086
81:F674  16  16   AND #$003F
81:F677  16  16   STA $0000
81:F67A  16  16   LDA $08
81:F67C  16  16   CLC
81:F67D  16  16   ADC $0000
81:F680  16  16   CLC
81:F681  16  16   STA $0008,X       ; Y = displaced center Y plus the low six bits of the next sample.
81:F684  16  16   TDC
81:F685  16  16   STA $000C,X       ; Store the caller direct-page address as a child backlink.
81:F688  16  16   SEP #$20
81:F68A   8  16   RTS
```

### 81:F68B

Four sequential control requests.

```asm
; Source    M   X   Instruction       Interpretation
81:F68B   8   8   LDY #$03
81:F68D   8   8   TXA               ; Use X as the request number and preserve both loop registers.
81:F68E   8   8   PHX
81:F68F   8   8   PHY
81:F690   8   8   JSL $848000
81:F694   8   8   PLY
81:F695   8   8   PLX
81:F696   8   8   INX
81:F697   8   8   DEY
81:F698   8   8   BPL $81:F68D      ; Four calls including the initial index.
81:F69A   8   8   RTS
```

### 80:F4D6

Child dispatch bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4D6   8   8   JSL $82F18B       ; This is the independent table entry for local selector $1B.
80:F4DA   8   8   RTS
```

### 82:F18B

Child major state.

```asm
; Source    M   X   Instruction       Interpretation
82:F18B   8   8   LDX $01
82:F18D   8   8   JMP ($F190,X)     ; An initially clear state selects the parameter check below.
```

### 82:F196

Child startup for parameter $80.

```asm
; Source    M   X   Instruction       Interpretation
82:F196   8   8   LDA #$02
82:F198   8   8   STA $01           ; Advance to even state 2.
82:F19A   8   8   STZ $12
82:F19C   8   8   LDA #$25
82:F19E   8   8   STA $11
82:F1A0   8   8   LDA $7F8218
82:F1A4   8   8   STA $18
82:F1A6   8   8   LDA $0B
82:F1A8   8   8   CMP #$80          ; Only parameter $80 takes the additional initialization path.
82:F1AA   8   8   BNE $82:F1C6
82:F1AC   8   8   LDA #$0F
82:F1AE   8   8   STA $10
82:F1B0   8   8   STZ $03
82:F1B2   8   8   LDA #$50
82:F1B4   8   8   STA $1F           ; Set +$1F to $50 and clear +$1E.
82:F1B6   8   8   STZ $1E
82:F1B8   8   8   REP #$20
82:F1BA  16   8   LDA #$047D
82:F1BD  16   8   STA $1A           ; Seed the two rate words to $047D and $0100.
82:F1BF  16   8   LDA #$0100
82:F1C2  16   8   STA $1C
82:F1C4  16   8   SEP #$20
82:F1C6   8   8   LDA #$1A          ; Both paths rejoin here.
82:F1C8   8   8   STA $16
82:F1CA   8   8   LDA #$03
82:F1CC   8   8   JSL $848F07
```

## Sources

- `docs/parity/native-code/x1/x1-actor-amenhopper.md`
- `docs/parity/native-code/x1/x1-actor-gulpfer.md`
- `docs/parity/native-code/x1/x1-service-849b03.md`
- `docs/parity/native-code/x1/x1-boot-scheduler.md`
- `docs/parity/native-code/x1/x1-map-animation.md`
- `docs/parity/native-code/x1/x1-service-848000.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-1b.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `ROMExporter/LevelWriter.Animations.cs`
- `XSharp/Engine/X1SmallEffectSlots.cs`

## Open questions

- No canonical object name or gameplay timing is inferred from the stage tuple. Counts refer to admitted calls, excluding scheduler skips and gating exits.
- The replay at DBR $86 covers placement copy, the ordinary scan, palette publication, terrain and clipped DMA queue construction, child allocation and later visits. Its camera and player are fixed. Actual input timing, competing objects, NMI and final pixels remain open.
- XSharp retains stage $01 event 35 in the native manifest. The reviewed export branches and package show no matching type 1 controller at (4544,656). A managed use of the incorrect map origin formula has not been identified.
- The special HP path and contact boundaries use isolated active-state fixtures. The child backlink and later phases have a separate listing in x1-pool-f3cf-1b.
