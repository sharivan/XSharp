# X3 — Rolling rock motion, carrier links and delayed cleanup

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. A scan of the 15 event streams rooted at $3C:CE4B found four type 3 ID $33 records, all in stage 7. Parameters 1, 2, 2 and 0 occur at $3C:EAC4, $3C:EACB, $3C:EB16 and $3C:EB43. The $82 form is created separately by the carrier. Rolling checks walls before the floor, ledge fall reverses that priority, and initial drop checks only the floor. The grounded clamp clears drag at +640 but not at exactly -640. Blink expiry writes mode and substate 4, then still reaches the common post-state checks. Ordinary cleanup follows on the next dispatch if mode 4 survives. Its local clear does not rearm the placement marker.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Rock slot | +$00 | 1 | Activity byte within a 64-byte enemy slot. | `00:DCC8`, `3C:AF23`, `02:D92A` |
| Rock slot | +$01 | 1 | Even outer mode. Values 0, 2 and 4 initialize, update and retire. | `02:E28B`, `02:E2AF`, `02:E34A`, `02:E544` |
| Rock slot | +$02 | 1 | Even motion offset in mode 2. In mode 4 only zero requests debris. | `02:E320`, `02:E325`, `02:E35D`, `02:E340`, `02:E346` |
| Rock slot | +$04 | 3 | Horizontal position. Fraction in 1 over 256 pixels followed by signed integer X. | `02:D795`, `02:D7A2`, `02:E2D5`, `3C:AF34` |
| Rock slot | +$07 | 3 | Vertical position. Same layout as X, with downward-positive integer Y. | `02:D7AB`, `02:D7BE`, `02:E2D1`, `3C:AF3D` |
| Rock slot | +$0A | 1 | ID $33 indexes the actor vector by twice the ID and metadata by five times ID minus five. | `00:DD20`, `02:E160`, `02:E16C`, `3C:AF28` |
| Rock slot | +$0B | 1 | Bit 7 selects the held path. Low seven bits determine release motion. | `02:E2B7`, `02:E660`, `02:E496`, `3C:AF2D` |
| Rock slot | +$0E | 1 | Draw status participates in weapon eligibility. The common pass clears only bit 7. | `00:DD1E`, `04:CB82` |
| Rock slot | +$12 | 1 | Priority changes from 12 to 6 on release. Held children start at 6. | `02:E2A3`, `02:E2BD`, `02:E65B` |
| Rock slot | +$1A | 2 | Signed 8.8 X velocity. Wall reflection maps v to minus v minus one. | `02:D7EF`, `02:E3F4`, `02:E454`, `02:E465` |
| Rock slot | +$1C | 2 | Signed upward 8.8 speed subtracted from screen Y. | `02:D7D9`, `02:D7A9`, `02:E479` |
| Rock slot | +$1E | 1 | Signed decrement of upward speed in subpixels per update squared. | `02:D7C6`, `02:E668`, `02:E470`, `02:E4C7` |
| Rock slot | +$1F | 1 | Signed decrement of X speed. Under ordinary rolling, +5 accelerates left and -5 accelerates right. | `02:D7DC`, `02:E66E`, `02:E684`, `02:E3E9` |
| Rock slot | +$20 | 2 | Near collision descriptor $06:C540. Two five-byte groups have zero offsets and half extents of 23. | `02:E2D9`, `02:E2DC` |
| Rock slot | +$26 | 1 | Contact damage from the third metadata byte. | `02:E17F`, `02:E182` |
| Rock slot | +$27 | 1 | HP starts at 32, low seven bits used by the weapon pass. | `02:E184`, `02:E187`, `04:CB7A` |
| Rock slot | +$28 | 1 | Receiver 2 from metadata changes to $0D while embedded. | `02:E189`, `02:E18C`, `02:E2A7`, `02:E2C1`, `02:E50B` |
| Rock slot | +$29 | 2 | Signed horizontal and vertical material probe offsets in pixels. | `02:E422`, `02:E424`, `02:E5D8`, `02:E5F2` |
| Rock slot | +$2B | 1 | Side bits 0 and 1, floor bit 2. Branch order differs by motion. | `02:E371`, `02:E375`, `02:E412`, `02:E416`, `02:E48C` |
| Rock slot | +$30 | 1 | Nonzero suppresses the weapon pass. Also used by mode 6. | `02:E15E`, `02:E2EB`, `02:E3BC`, `02:E43E`, `04:CB7E` |
| Rock slot | +$35 | 1 | Spin selector latch. Landing writes 0 or 1, bounce toggles bit 0, script selection tests the entire byte. | `02:E402`, `02:E612`, `02:E61A`, `02:E6B9` |
| Rock slot | +$36 | 1 | Unsigned update count shared between warning and blinking. | `02:E4DB`, `02:E502`, `02:E4B4`, `02:E514`, `02:E53F` |
| Rock slot | +$37 | 2 | Initial integer Y, compared before motion. | `02:E2D3`, `02:E6DD` |
| Rock slot | +$39 | 2 | Initial integer X in rock slots only. | `02:E2D7`, `02:E6CD` |
| Rock slot | +$3B | 1 | Held-rock release command from its owner. | `02:E2B5`, `3C:AD49`, `02:E55B` |
| Rock slot | +$3E | 2 | Owner slot address in low RAM. Held state reads its mode and substate. | `3C:AF41`, `02:E54B`, `02:E54D`, `02:E554` |
| Carrier slot | +$39 | 2 | Child rock address used to signal release. | `3C:AF44`, `3C:AD45`, `3C:AD49` |
| Carrier slot | +$3C | 2 | Separate attachment address. Its flag is distinct from the rock release command. | `3C:AD4E`, `3C:AD52` |
| $06:E28E + 5 * (ID - 1) | +$00 | 5 | ID $33 metadata at $06:E388. Two lookup keys then contact damage, HP and receiver index. | `02:E18E`, `02:E193`, `02:E17F`, `02:E184`, `02:E189` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA95` | `06 FC` | `00` | `00:FC06` | `00:DD24` | ID $33. Long-call the rock and return to the scan. |
| `02:E291` | `9D E2` | `02` | `02:E29D` | `02:E28D` | Offset $00. Initialize the actor, choose the initial substate and save distance anchors. |
| `02:E293` | `0D E3` | `02` | `02:E30D` | `02:E28D` | Offset $02. Check distance before motion and re-read the substate after its update. |
| `02:E295` | `5B E3` | `02` | `02:E35B` | `02:E28D` | Offset $04. Distinguish defeat from quiet cleanup. |
| `02:E297` | `E7 E2` | `02` | `02:E2E7` | `02:E28D` | Offset $06. Mode 6 can rejoin active processing before timer expiry. |
| `02:E299` | `FE E2` | `02` | `02:E2FE` | `02:E28D` | Offset $08. Mode 8 resumes immediately. |
| `02:E29B` | `04 E3` | `02` | `02:E304` | `02:E28D` | Offset $0A. Mode $0A is distinct from blinking substate $0A. |
| `02:E34D` | `67 E3` | `02` | `02:E367` | `02:E322` | Offset $00. Ledge fall tests floor before walls and applies asymmetric air caps. |
| `02:E34F` | `08 E4` | `02` | `02:E408` | `02:E322` | Offset $02. Rolling tests a wall before the floor, including at a corner. |
| `02:E351` | `82 E4` | `02` | `02:E482` | `02:E322` | Offset $04. Initial drop skips the ledge-fall cap and tests only floor bit 2. |
| `02:E353` | `D4 E4` | `02` | `02:E4D4` | `02:E322` | Offset $06. Waiting substate 6 starts a latched countdown. |
| `02:E355` | `E2 E4` | `02` | `02:E4E2` | `02:E322` | Offset $08. Warn before decrementing and release on the final decrement. |
| `02:E357` | `14 E5` | `02` | `02:E514` | `02:E322` | Offset $0A. Test remaining count before decrement. Burst and display are independent. |
| `02:E359` | `49 E5` | `02` | `02:E549` | `02:E322` | Offset $0C. Held child gives mode 4 of its owner priority over the local release flag. |
| `00:DCCD` | `10 DD` | `00` | `00:DD10` | `00:DCCC` | Enter with M=X=8. |
| `00:FC07` | `8B E2 02` | encoded | `02:E28B` | `00:FC06` | ID $33 enters the same controller for placed and carried variants. |
| `02:E29E` | `5C E1 02` | encoded | `02:E15C` | `02:E29D` | Read common metadata and reset motion. |
| `02:E31C` | `C8 E6` | `02` | `02:E6C8` | `02:E31B` | Compare with the saved placement. |
| `02:E32C` | `74 CB 04` | encoded | `04:CB74` | `02:E32B` | Run the weapon pass. |
| `02:E360` | `F4 E6` | `02` | `02:E6F4` | `02:E35F` | Issue eight requests once for the zero case. |
| `02:E363` | `28 D9 02` | encoded | `02:D928` | `02:E362` | Clear only local slot words. |
| `02:E368` | `C2 D7 02` | encoded | `02:D7C2` | `02:E367` | Apply the next acceleration and move. |
| `02:E3D0` | `F4 E6` | `02` | `02:E6F4` | `02:E3CF` | Submit a burst without choosing another slope direction. |
| `02:E405` | `B9 E6` | `02` | `02:E6B9` | `02:E404` | Choose the script by the resulting byte, independently of the speed sign. |
| `02:E409` | `C2 D7 02` | encoded | `02:D7C2` | `02:E408` | Integrate signed acceleration before collision. |
| `02:E483` | `C2 D7 02` | encoded | `02:D7C2` | `02:E482` | Move with accumulated gravity. |
| `02:E4CA` | `D2 E5` | `02` | `02:E5D2` | `02:E4C9` | Select direction and drag. |
| `02:E4CD` | `F4 E6` | `02` | `02:E6F4` | `02:E4CC` | Issue one burst. |
| `02:E4D5` | `24 E6` | `02` | `02:E624` | `02:E4D4` | Test proximity on either axis. |
| `02:E507` | `3A E6` | `02` | `02:E63A` | `02:E506` | Patch the foreground first. |
| `02:E50E` | `5E E6` | `02` | `02:E65E` | `02:E50D` | Set velocity or gravity. |
| `02:E511` | `93 E6` | `02` | `02:E693` | `02:E510` | Select motion for a later dispatch. |
| `02:E51D` | `F4 E6` | `02` | `02:E6F4` | `02:E51C` | Issue the eight requests. |
| `02:E560` | `5E E6` | `02` | `02:E65E` | `02:E55F` | The $82 path sets gravity with X still 16-bit. |
| `02:E621` | `B9 E6` | `02` | `02:E6B9` | `02:E620` | Start the script from the spin byte. |
| `3C:ABBA` | `1B AF` | `3C` | `3C:AF1B` | `3C:ABB9` | Request the child in the enemy pool. |
| `3C:AD35` | `DB B0` | `3C` | `3C:B0DB` | `3C:AD34` | Compare horizontal distance with 72 pixels. |
| `3C:AF1E` | `A7 D8 02` | encoded | `02:D8A7` | `3C:AF1D` | Search the enemy pool using word indexes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DCC0

Scan ordinary enemy slots in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
00:DCC0   8   8   REP #$20
00:DCC2  16   8   LDA #$0D18        ; Begin with $0D18.
00:DCC5  16   8   TCD               ; Set D to the current enemy.
00:DCC6  16   8   SEP #$30          ; Force byte widths before dispatch.
00:DCC8   8   8   LDA $00
00:DCCA   8   8   BEQ $00:DCCF      ; Skip empty slots.
00:DCCC   8   8   JSR $DD10         ; Enter with M=X=8.
00:DCCF   8   8   LDA $1F27
00:DCD2   8   8   BNE $00:DCFD      ; A nonzero update mask changes the scan path.
00:DCD4   8   8   REP #$21
00:DCD6  16   8   TDC
00:DCD7  16   8   ADC #$0040        ; Add 64 bytes.
00:DCDA  16   8   CMP #$10D8
00:DCDD  16   8   BCC $00:DCC5      ; The exclusive limit $10D8 gives 15 slots.
00:DCDF  16   8   SEP #$30
00:DCE1   8   8   RTS
```

### 00:DD10

Save pre-movement integer coordinates and dispatch by ID.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Save integer X to +$22.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Save integer Y to +$24.
00:DD1A  16   8   SEP #$20
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear only bit 7 of +$0E.
00:DD20   8   8   LDA $0A           ; Double ID $33 for byte offset $66.
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Fetch a near pointer in the program bank.
```

### 00:FC06

Long-call the rock and return to the scan.

```asm
; Source    M   X   Instruction       Interpretation
00:FC06   8   8   JSL $02E28B       ; ID $33 enters the same controller for placed and carried variants.
00:FC0A   8   8   RTS
```

### 02:E28B

Dispatch by the mode byte.

```asm
; Source    M   X   Instruction       Interpretation
02:E28B   8   8   LDX $01           ; The mode is already a word-table byte offset.
02:E28D   8   8   JSR ($E291,X)     ; Call the chosen handler in bank $02.
02:E290   8   8   RTL
```

### 02:E29D

Initialize the actor, choose the initial substate and save distance anchors.

```asm
; Source    M   X   Instruction       Interpretation
02:E29D   8   8   JSL $02E15C       ; Read common metadata and reset motion.
02:E2A1   8   8   LDA #$0C
02:E2A3   8   8   STA $12           ; Set embedded priority $0C.
02:E2A5   8   8   LDA #$0D
02:E2A7   8   8   STA $28           ; Override the default receiver with $0D.
02:E2A9   8   8   LDA $11
02:E2AB   8   8   STA $10           ; Preserve attribute bits.
02:E2AD   8   8   LDA #$02
02:E2AF   8   8   STA $01           ; Use active mode 2.
02:E2B1   8   8   LDA #$06
02:E2B3   8   8   STA $02           ; Start in substate 6 for placed rocks.
02:E2B5   8   8   STZ $3B           ; Clear the child release flag.
02:E2B7   8   8   LDA $0B
02:E2B9   8   8   BPL $02:E2C7      ; Bit 7 clear skips the carried overrides.
02:E2BB   8   8   LDA #$06
02:E2BD   8   8   STA $12           ; Use priority 6 when carried.
02:E2BF   8   8   LDA #$02
02:E2C1   8   8   STA $28           ; Restore receiver 2.
02:E2C3   8   8   LDA #$0C
02:E2C5   8   8   STA $02           ; Enter held substate $0C.
02:E2C7   8   8   STZ $1E           ; Clear vertical acceleration.
02:E2C9   8   8   STZ $1F           ; Clear horizontal drag.
02:E2CB   8   8   REP #$20
02:E2CD  16   8   STZ $1C           ; Clear upward speed.
02:E2CF  16   8   STZ $1A           ; Clear horizontal speed.
02:E2D1  16   8   LDA $08
02:E2D3  16   8   STA $37           ; Cache integer Y.
02:E2D5  16   8   LDA $05
02:E2D7  16   8   STA $39           ; Cache integer X.
02:E2D9  16   8   LDA #$C540
02:E2DC  16   8   STA $20           ; Install near body pointer $C540.
02:E2DE  16   8   SEP #$20
02:E2E0   8   8   LDA #$01
02:E2E2   8   8   JSL $04B967       ; Start selector 1 without advancing motion.
02:E2E6   8   8   RTS
```

### 02:E15C

Resolve the five-byte actor record with DB assumed to be $06.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30
02:E15E  16  16   STZ $30           ; Clear +$30 and +$31 together.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Retain the ID byte.
02:E165  16  16   DEC A             ; Convert from one-based IDs.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add the original index to four times that index.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX               ; ID $33 produces displacement $00FA.
02:E173  16  16   STZ $1A           ; Clear horizontal speed.
02:E175  16  16   STZ $1C           ; Clear vertical speed.
02:E177  16  16   STZ $1E           ; Clear both acceleration bytes.
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Set mode 2.
02:E17F   8  16   LDA $E290,X       ; Read damage 4 at $06:E38A.
02:E182   8  16   STA $26
02:E184   8  16   LDA $E291,X       ; Read HP 32 at $06:E38B.
02:E187   8  16   STA $27
02:E189   8  16   LDA $E292,X       ; Read receiver 2 at $06:E38C.
02:E18C   8  16   STA $28
02:E18E   8  16   LDA $E28E,X       ; Read the first record byte at $06:E388.
02:E191   8  16   STA $16
02:E193   8  16   LDA $E28F,X       ; Use the second byte as an unsigned lookup index.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X     ; Read the first runtime mapping.
02:E19F   8  16   STA $18
02:E1A1   8  16   LDA $7F8300,X     ; Read the attribute mapping.
02:E1A5   8  16   STA $11
02:E1A7   8  16   STZ $10
02:E1A9   8  16   SEP #$30          ; Restore byte widths.
02:E1AB   8   8   RTL
```

### 02:E2E7

Mode 6 can rejoin active processing before timer expiry.

```asm
; Source    M   X   Instruction       Interpretation
02:E2E7   8   8   LDA $33
02:E2E9   8   8   BMI $02:E2EF      ; A negative +$33 skips the countdown.
02:E2EB   8   8   DEC $30
02:E2ED   8   8   BNE $02:E30D      ; A nonzero remaining count jumps directly into active logic.
02:E2EF   8   8   JSL $02D58A       ; Check the camera range.
02:E2F3   8   8   BCS $02:E2F9      ; Skip the flag write outside the range.
02:E2F5   8   8   LDA #$01
02:E2F7   8   8   STA $0E           ; Store 1 at +$0E.
02:E2F9   8   8   JSL $02DB3F       ; Delegate the remaining mode handling.
02:E2FD   8   8   RTS
```

### 02:E2FE

Mode 8 resumes immediately.

```asm
; Source    M   X   Instruction       Interpretation
02:E2FE   8   8   LDA #$02
02:E300   8   8   STA $01           ; Set active mode 2.
02:E302   8   8   BRA $02:E30D      ; Run that mode on this same dispatch.
```

### 02:E304

Mode $0A is distinct from blinking substate $0A.

```asm
; Source    M   X   Instruction       Interpretation
02:E304   8   8   JSL $02DDF6       ; Run the mode helper first.
02:E308   8   8   LDA $0E
02:E30A   8   8   BEQ $02:E344      ; A zero +$0E schedules quiet retirement.
02:E30C   8   8   RTS
```

### 02:E30D

Check distance before motion and re-read the substate after its update.

```asm
; Source    M   X   Instruction       Interpretation
02:E30D   8   8   LDA $10
02:E30F   8   8   TSB $11           ; OR the saved attributes into +$11.
02:E311   8   8   LDA $02
02:E313   8   8   CMP #$0A
02:E315   8   8   BEQ $02:E320      ; Blinking bypasses ordinary submission and the distance test.
02:E317   8   8   JSL $02D636       ; Submit before changing position.
02:E31B   8   8   JSR $E6C8         ; Compare with the saved placement.
02:E31E   8   8   BNE $02:E344      ; Excess displacement schedules mode 4 with substate 2.
02:E320   8   8   LDX $02
02:E322   8   8   JSR ($E34D,X)     ; Call one of the seven indexed handlers.
02:E325   8   8   LDA $02           ; Read the resulting substate even if the mode changed.
02:E327   8   8   CMP #$0A
02:E329   8   8   BEQ $02:E33F      ; Only substate $0A skips the following checks.
02:E32B   8   8   JSL $04CB74       ; Run the weapon pass.
02:E32F   8   8   BEQ $02:E337      ; A zero result goes to animation.
02:E331   8   8   BMI $02:E340      ; A negative result schedules a burst.
02:E333   8   8   LDA #$0E
02:E335   8   8   TRB $11           ; Clear attribute bits 1 through 3.
02:E337   8   8   JSL $04B94A       ; Advance the current script.
02:E33B   8   8   JSL $04CB31       ; Run the contact helper.
02:E33F   8   8   RTS
```

### 02:E340

Mark burst-producing removal.

```asm
; Source    M   X   Instruction       Interpretation
02:E340   8   8   STZ $02           ; Substate zero requests one burst at cleanup.
02:E342   8   8   BRA $02:E348      ; Share the mode write.
```

### 02:E344

Schedule retirement without immediate slot clearing.

```asm
; Source    M   X   Instruction       Interpretation
02:E344   8   8   LDA #$02
02:E346   8   8   STA $02           ; Distance and mode-$0A exits set substate 2.
02:E348   8   8   LDA #$04
02:E34A   8   8   STA $01           ; Mode 4 runs on the next enemy dispatch.
02:E34C   8   8   RTS
```

### 02:E35B

Distinguish defeat from quiet cleanup.

```asm
; Source    M   X   Instruction       Interpretation
02:E35B   8   8   LDA $02
02:E35D   8   8   BNE $02:E362      ; Skip debris for any nonzero substate.
02:E35F   8   8   JSR $E6F4         ; Issue eight requests once for the zero case.
02:E362   8   8   JSL $02D928       ; Clear only local slot words.
02:E366   8   8   RTS
```

### 02:D928

Release the slot without writing the event marker.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear activity and mode.
02:D92C  16   8   STZ $02           ; Clear substate and its neighbor.
02:D92E  16   8   STZ $0E           ; Clear +$0E and +$0F. The +$35 direction byte survives here.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 04:CB74

Identify conditions suppressing the weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Widen indexes while keeping A at eight bits.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Store the low seven bits of HP.
04:CB7C   8  16   BEQ $04:CBBF      ; Zero HP skips the scan.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; Nonzero +$30 also bypasses it.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; A zero +$0E bypasses it as well.
```

### 02:E4D4

Waiting substate 6 starts a latched countdown.

```asm
; Source    M   X   Instruction       Interpretation
02:E4D4   8   8   JSR $E624         ; Test proximity on either axis.
02:E4D7   8   8   BEQ $02:E4E1      ; Keep waiting if neither test succeeds.
02:E4D9   8   8   LDA #$18
02:E4DB   8   8   STA $36           ; Load 24 updates.
02:E4DD   8   8   LDA #$08
02:E4DF   8   8   STA $02           ; Switch to warning substate 8.
02:E4E1   8   8   RTS
```

### 02:E624

Use a 112-pixel radius on each axis independently.

```asm
; Source    M   X   Instruction       Interpretation
02:E624   8   8   LDY #$70
02:E626   8   8   JSL $02DA99       ; Check player X minus rock X.
02:E62A   8   8   BCC $02:E637      ; Return success on a horizontal hit.
02:E62C   8   8   LDY #$70
02:E62E   8   8   JSL $02DAB8       ; Otherwise test player Y minus rock Y.
02:E632   8   8   BCC $02:E637      ; Either hit suffices.
02:E634   8   8   LDA #$00          ; Return zero for two misses.
02:E636   8   8   RTS
```

### 02:E637

Report proximity.

```asm
; Source    M   X   Instruction       Interpretation
02:E637   8   8   LDA #$01          ; Return one with Z clear.
02:E639   8   8   RTS
```

### 02:E4E2

Warn before decrementing and release on the final decrement.

```asm
; Source    M   X   Instruction       Interpretation
02:E4E2   8   8   LDA $36
02:E4E4   8   8   AND #$03
02:E4E6   8   8   BNE $02:E502      ; Counts not divisible by four skip both draws.
02:E4E8   8   8   JSL $04BE35       ; Advance RNG for smoke.
02:E4EC   8   8   LDA $09D7
02:E4EF   8   8   AND #$0F          ; Select one of 16 offsets.
02:E4F1   8   8   TAY
02:E4F2   8   8   JSR $E572         ; Attempt smoke allocation.
02:E4F5   8   8   JSL $04BE35       ; Draw independently for the chip.
02:E4F9   8   8   LDA $09D7
02:E4FC   8   8   AND #$0F
02:E4FE   8   8   TAY
02:E4FF   8   8   JSR $E72F         ; Attempt chip allocation.
02:E502   8   8   DEC $36           ; Decrement even when allocation failed.
02:E504   8   8   BNE $02:E513      ; A nonzero count delays release.
02:E506   8   8   JSR $E63A         ; Patch the foreground first.
02:E509   8   8   LDA #$02
02:E50B   8   8   STA $28           ; Switch to receiver 2.
02:E50D   8   8   JSR $E65E         ; Set velocity or gravity.
02:E510   8   8   JSR $E693         ; Select motion for a later dispatch.
02:E513   8   8   RTS
```

### 02:E63A

Request patch zero at the upper-left map center.

```asm
; Source    M   X   Instruction       Interpretation
02:E63A   8   8   REP #$21
02:E63C  16   8   LDA $05
02:E63E  16   8   SEC
02:E63F  16   8   SBC #$0010
02:E642  16   8   STA $002C         ; Pass X minus 16 pixels.
02:E645  16   8   LDA $08
02:E647  16   8   SEC
02:E648  16   8   SBC #$0010
02:E64B  16   8   STA $002E         ; Pass Y minus 16 pixels.
02:E64E  16   8   AND #$00FF
02:E651  16   8   SEP #$20
02:E653   8   8   LDA #$00
02:E655   8   8   JSL $02C411       ; Request the patch with A=0.
02:E659   8   8   LDA #$06
02:E65B   8   8   STA $12           ; Change priority to 6.
02:E65D   8   8   RTS
```

### 02:E65E

Decode the low seven bits. The held caller has X=16 but these operations do not read an index.

```asm
; Source    M   X   Instruction       Interpretation
02:E65E   8   8   LDA $0B
02:E660   8   8   AND #$7F          ; Ignore the carried flag.
02:E662   8   8   CMP #$02
02:E664   8   8   BNE $02:E66C      ; Values other than 2 enter the roll initializer.
02:E666   8   8   LDA #$20
02:E668   8   8   STA $1E           ; Set gravity to 32 subpixels per update squared.
02:E66A   8   8   BRA $02:E692      ; Return without changing horizontal velocity.
```

### 02:E66C

Seed a left roll, then arithmetically negate both quantities for a nonzero selector.

```asm
; Source    M   X   Instruction       Interpretation
02:E66C   8   8   LDA #$05
02:E66E   8   8   STA $1F           ; Store drag +5.
02:E670   8   8   REP #$20
02:E672  16   8   LDA #$FFF0
02:E675  16   8   STA $1A           ; Store signed speed -16.
02:E677  16   8   SEP #$20
02:E679   8   8   LDA $0B
02:E67B   8   8   AND #$7F
02:E67D   8   8   BEQ $02:E692      ; Selector zero leaves both signs intact.
02:E67F   8   8   LDA $1F
02:E681   8   8   EOR #$FF
02:E683   8   8   INC A             ; Increment after complementing to obtain -5.
02:E684   8   8   STA $1F           ; Store the rightward drag.
02:E686   8   8   REP #$20
02:E688  16   8   LDA $1A
02:E68A  16   8   EOR #$FFFF
02:E68D  16   8   INC A             ; Complete two's-complement negation.
02:E68E  16   8   STA $1A           ; Store speed +16.
02:E690  16   8   SEP #$20
02:E692   8   8   RTS
```

### 02:E693

Select the initial motion script directly from the parameter.

```asm
; Source    M   X   Instruction       Interpretation
02:E693   8   8   LDA $0B
02:E695   8   8   AND #$7F
02:E697   8   8   CMP #$02
02:E699   8   8   BEQ $02:E6AE      ; Selector 2 takes the drop path.
02:E69B   8   8   CMP #$01
02:E69D   8   8   BEQ $02:E6A3      ; Only selector 1 explicitly chooses script 2.
02:E69F   8   8   LDA #$05
02:E6A1   8   8   BRA $02:E6A5      ; All other roll values use script 5.
```

### 02:E6A3

Start the requested roll without seeding +$35 in this routine.

```asm
; Source    M   X   Instruction       Interpretation
02:E6A3   8   8   LDA #$02          ; Use selector 2 for the right roll.
02:E6A5   8   8   JSL $04B967       ; Both rolling cases join this script call.
02:E6A9   8   8   LDA #$02
02:E6AB   8   8   STA $02           ; Set rolling substate 2.
02:E6AD   8   8   RTS
```

### 02:E6AE

Select the initial vertical drop.

```asm
; Source    M   X   Instruction       Interpretation
02:E6AE   8   8   LDA #$04
02:E6B0   8   8   STA $02           ; Set substate 4.
02:E6B2   8   8   LDA #$01
02:E6B4   8   8   JSL $04B967       ; Start selector 1.
02:E6B8   8   8   RTS
```

### 02:D7C2

Subtract signed acceleration bytes from signed 8.8 velocity words.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C2   8   8   PHP               ; Preserve incoming flags for the shared integration exit.
02:D7C3   8   8   REP #$20
02:D7C5  16   8   SEC
02:D7C6  16   8   LDA $1E
02:D7C8  16   8   AND #$00FF        ; Select the low byte of the gravity and drag pair.
02:D7CB  16   8   BIT #$0080
02:D7CE  16   8   BEQ $02:D7D3      ; Skip sign extension below $80.
02:D7D0  16   8   ORA #$FF00
02:D7D3  16   8   SBC $1C           ; Form gravity minus old vertical speed.
02:D7D5  16   8   EOR #$FFFF
02:D7D8  16   8   INC A
02:D7D9  16   8   STA $1C           ; After complement and increment, store old speed minus gravity.
02:D7DB  16   8   SEC
02:D7DC  16   8   LDA $1F
02:D7DE  16   8   AND #$00FF
02:D7E1  16   8   BIT #$0080
02:D7E4  16   8   BEQ $02:D7E9      ; Sign-extend drag when bit 7 is set.
02:D7E6  16   8   ORA #$FF00
02:D7E9  16   8   SBC $1A           ; Form drag minus old X speed.
02:D7EB  16   8   EOR #$FFFF
02:D7EE  16   8   INC A
02:D7EF  16   8   STA $1A           ; Store old speed minus drag modulo $10000.
02:D7F1  16   8   BRA $02:D78F      ; Join the integrator after its separate PHP entry.
```

### 02:D78F

Integrate 24-bit positions. Screen Y increases downward.

```asm
; Source    M   X   Instruction       Interpretation
02:D78F  16   8   REP #$21          ; Clear carry and keep 16-bit A.
02:D791  16   8   LDA $04
02:D793  16   8   ADC $1A
02:D795  16   8   STA $04           ; Store fractional X and the low integer byte.
02:D797  16   8   SEP #$20
02:D799   8   8   LDA #$00
02:D79B   8   8   BIT $1B
02:D79D   8   8   BPL $02:D7A0      ; Negative horizontal velocity uses $FF for the sign byte.
02:D79F   8   8   DEC A
02:D7A0   8   8   ADC $06           ; Add the sign extension and the low-word carry.
02:D7A2   8   8   STA $06           ; Store the high X byte.
02:D7A4   8   8   REP #$20
02:D7A6  16   8   SEC
02:D7A7  16   8   LDA $07
02:D7A9  16   8   SBC $1C           ; Subtract positive-up speed from screen Y.
02:D7AB  16   8   STA $07           ; Store fractional Y and the low integer byte.
02:D7AD  16   8   SEP #$20
02:D7AF   8   8   STZ $0000
02:D7B2   8   8   BIT $1D
02:D7B4   8   8   BPL $02:D7B9      ; Keep sign extension zero for nonnegative speed.
02:D7B6   8   8   DEC $0000         ; Use $FF for a negative vertical speed.
02:D7B9   8   8   LDA $09
02:D7BB   8   8   SBC $0000         ; Subtract the sign byte with the preceding borrow.
02:D7BE   8   8   STA $09           ; Store the high Y byte.
02:D7C0   8   8   PLP               ; Restore the original caller widths.
```

### 02:D7C1

Return to this actor's terrain probe.

```asm
; Source    M   X   Instruction       Interpretation
02:D7C1   8   8   RTL               ; All three motion paths enter the movement routine with byte widths.
```

### 02:E408

Rolling tests a wall before the floor, including at a corner.

```asm
; Source    M   X   Instruction       Interpretation
02:E408   8   8   JSL $02D7C2       ; Integrate signed acceleration before collision.
02:E40C   8   8   JSL $04C0F7       ; Resolve terrain and populate +$2B.
02:E410   8   8   LDA $2B
02:E412   8   8   BIT #$03
02:E414   8   8   BNE $02:E3D7      ; Either wall bit takes priority.
02:E416   8   8   BIT #$04
02:E418   8   8   BEQ $02:E46E      ; With no support begin a ledge fall.
02:E41A   8   8   LDA #$49
02:E41C   8   8   JSL $01802B       ; Issue the contact command.
02:E420   8   8   LDA #$1A
02:E422   8   8   STA $2A           ; Set vertical probe displacement to 26 pixels.
02:E424   8   8   STZ $29           ; Probe at horizontal offset zero.
02:E426   8   8   JSL $04BE4F       ; Read material at that offset.
02:E42A   8   8   AND #$7F
02:E42C   8   8   CMP #$3F
02:E42E   8   8   BNE $02:E445      ; Any low-seven-bit value other than $3F enters the speed check.
02:E430   8   8   REP #$20
02:E432  16   8   STZ $1C           ; Stop vertical motion.
02:E434  16   8   SEP #$20
02:E436   8   8   STZ $1E           ; Stop gravity.
02:E438   8   8   LDA #$40
02:E43A   8   8   STA $36           ; Set a 64-count expiration.
02:E43C   8   8   LDA #$01
02:E43E   8   8   STA $30           ; Write the weapon guard at +$30.
02:E440   8   8   LDA #$0A
02:E442   8   8   STA $02           ; Enter blinking.
02:E444   8   8   RTS
```

### 02:E445

Cap nonnegative grounded speed after the displacement has already been applied.

```asm
; Source    M   X   Instruction       Interpretation
02:E445   8   8   REP #$20
02:E447  16   8   LDA $1A
02:E449  16   8   BMI $02:E45C      ; Negative speeds use a separate test with 16-bit A.
02:E44B  16   8   SEC
02:E44C  16   8   SBC #$0280
02:E44F  16   8   BMI $02:E46B      ; Below +640 leave velocity and drag unchanged.
02:E451  16   8   LDA #$0280
02:E454  16   8   STA $1A           ; Clamp the speed to +640, including equality.
02:E456  16   8   SEP #$20
02:E458   8   8   STZ $1F           ; Zero horizontal drag at that threshold.
02:E45A   8   8   BRA $02:E46B      ; Join the common byte-width exit.
```

### 02:E45C

The negative grounded threshold is strict.

```asm
; Source    M   X   Instruction       Interpretation
02:E45C  16   8   CLC
02:E45D  16   8   ADC #$0280        ; Add 640 to the negative speed for comparison only.
02:E460  16   8   BPL $02:E46B      ; At exactly -640 the result is zero and drag survives.
02:E462  16   8   LDA #$FD80
02:E465  16   8   STA $1A           ; Store -640 only for a speed below -640.
02:E467  16   8   SEP #$20
02:E469   8   8   STZ $1F           ; Clear drag only on this clamp path.
02:E46B   8   8   SEP #$20          ; Normalize A to eight bits for all returns.
02:E46D   8   8   RTS
```

### 02:E46E

Leave a ledge without integrating a second time.

```asm
; Source    M   X   Instruction       Interpretation
02:E46E   8   8   LDA #$20
02:E470   8   8   STA $1E           ; Enable gravity 32.
02:E472   8   8   STZ $1F           ; Clear drag.
02:E474   8   8   REP #$20
02:E476  16   8   LDA #$FF80
02:E479  16   8   STA $1C           ; Set upward speed to -128, meaning downward motion.
02:E47B  16   8   STZ $1A           ; Clear horizontal velocity.
02:E47D  16   8   SEP #$20
02:E47F   8   8   STZ $02           ; Select substate zero for the next update.
02:E481   8   8   RTS
```

### 02:E367

Ledge fall tests floor before walls and applies asymmetric air caps.

```asm
; Source    M   X   Instruction       Interpretation
02:E367   8   8   JSL $02D7C2       ; Apply the next acceleration and move.
02:E36B   8   8   JSL $04C0F7       ; Resolve terrain.
02:E36F   8   8   LDA $2B
02:E371   8   8   BIT #$04
02:E373   8   8   BNE $02:E398      ; Floor wins over simultaneous side flags.
02:E375   8   8   BIT #$03
02:E377   8   8   BNE $02:E3D7      ; A wall alone goes to the shared bounce.
02:E379   8   8   REP #$20
02:E37B  16   8   LDA $1C
02:E37D  16   8   SEC
02:E37E  16   8   SBC #$FC00
02:E381  16   8   BPL $02:E388      ; In the normal speed range skip the downward clamp when speed is at least -1024.
02:E383  16   8   LDA #$FC00
02:E386  16   8   STA $1C           ; Limit subsequent downward speed to four pixels per update.
02:E388  16   8   LDA $1A
02:E38A  16   8   SEC
02:E38B  16   8   SBC #$0280
02:E38E  16   8   BMI $02:E395      ; A result below +640 skips the X clamp. No negative X clamp appears here.
02:E390  16   8   LDA #$0280
02:E393  16   8   STA $1A           ; Cap positive X speed.
02:E395  16   8   SEP #$20
02:E397   8   8   RTS
```

### 02:E398

Handle a ledge-fall floor contact.

```asm
; Source    M   X   Instruction       Interpretation
02:E398   8   8   LDA #$49
02:E39A   8   8   JSL $01802B       ; Issue the contact command.
02:E39E   8   8   LDA #$1A
02:E3A0   8   8   STA $2A           ; Set Y offset 26.
02:E3A2   8   8   STZ $29           ; Clear the X offset.
02:E3A4   8   8   JSL $04BE4F       ; Probe below the center.
02:E3A8   8   8   AND #$7F
02:E3AA   8   8   CMP #$3F
02:E3AC   8   8   BNE $02:E3C3      ; Ordinary material continues to rolling.
02:E3AE   8   8   REP #$20
02:E3B0  16   8   STZ $1C           ; Stop vertical speed on material $3F.
02:E3B2  16   8   SEP #$20
02:E3B4   8   8   STZ $1E           ; Clear gravity.
02:E3B6   8   8   LDA #$40
02:E3B8   8   8   STA $36           ; Set count 64.
02:E3BA   8   8   LDA #$01
02:E3BC   8   8   STA $30           ; Set the weapon guard.
02:E3BE   8   8   LDA #$0A
02:E3C0   8   8   STA $02           ; Enter blinking.
02:E3C2   8   8   RTS
```

### 02:E3C3

Ordinary ledge landing differs from an initial drop landing.

```asm
; Source    M   X   Instruction       Interpretation
02:E3C3   8   8   LDA #$20
02:E3C5   8   8   JSL $04D599       ; Request vertical shake.
02:E3C9   8   8   REP #$20
02:E3CB  16   8   STZ $1C           ; Zero upward speed, leaving the gravity byte intact.
02:E3CD  16   8   SEP #$20
02:E3CF   8   8   JSR $E6F4         ; Submit a burst without choosing another slope direction.
02:E3D2   8   8   LDA #$02
02:E3D4   8   8   STA $02           ; Return to rolling.
02:E3D6   8   8   RTS
```

### 02:E3D7

Reflect through bitwise complement and choose a new spin from stored state.

```asm
; Source    M   X   Instruction       Interpretation
02:E3D7   8   8   LDA #$49
02:E3D9   8   8   JSL $01802B       ; Issue the wall command.
02:E3DD   8   8   LDA #$20
02:E3DF   8   8   JSL $04D577       ; Request horizontal shake.
02:E3E3   8   8   LDA $1F
02:E3E5   8   8   BEQ $02:E3EB      ; Zero drag stays zero.
02:E3E7   8   8   EOR #$FF
02:E3E9   8   8   STA $1F           ; Complement nonzero drag. For example -5 becomes +4.
02:E3EB   8   8   LDY #$00
02:E3ED   8   8   REP #$20
02:E3EF  16   8   LDA $1A
02:E3F1  16   8   EOR #$FFFF
02:E3F4  16   8   STA $1A           ; Store the complemented speed, equal to minus the old value minus one.
02:E3F6  16   8   SEP #$20
02:E3F8   8   8   BMI $02:E3FB      ; The 16-bit complement set N. SEP changed width without changing that sign flag.
02:E3FA   8   8   INY               ; Use index 1 for a nonnegative result and 0 for a negative result.
02:E3FB   8   8   JSR $E572         ; Attempt stationary smoke.
02:E3FE   8   8   LDA $35
02:E400   8   8   EOR #$01
02:E402   8   8   STA $35           ; Toggle only bit 0 of +$35.
02:E404   8   8   JSR $E6B9         ; Choose the script by the resulting byte, independently of the speed sign.
02:E407   8   8   RTS
```

### 02:E6B9

Choose the bounce or landing script by the entire spin byte.

```asm
; Source    M   X   Instruction       Interpretation
02:E6B9   8   8   LDA $35
02:E6BB   8   8   BEQ $02:E6C1      ; Zero chooses script 5.
02:E6BD   8   8   LDA #$02
02:E6BF   8   8   BRA $02:E6C3      ; Every nonzero value uses script 2.
```

### 02:E6C1

Apply the spin script.

```asm
; Source    M   X   Instruction       Interpretation
02:E6C1   8   8   LDA #$05          ; Load script 5 on the zero path.
02:E6C3   8   8   JSL $04B967       ; Both paths run the selector helper.
02:E6C7   8   8   RTS
```

### 02:E482

Initial drop skips the ledge-fall cap and tests only floor bit 2.

```asm
; Source    M   X   Instruction       Interpretation
02:E482   8   8   JSL $02D7C2       ; Move with accumulated gravity.
02:E486   8   8   JSL $04C0F7       ; Resolve terrain.
02:E48A   8   8   LDA $2B
02:E48C   8   8   BIT #$04
02:E48E   8   8   BEQ $02:E4BA      ; Without floor contact simply return.
02:E490   8   8   LDA #$49
02:E492   8   8   JSL $01802B       ; Issue the landing command.
02:E496   8   8   LDA $0B
02:E498   8   8   BMI $02:E4AA      ; Negative parameter bypasses the material test on carried rocks.
02:E49A   8   8   LDA #$1A
02:E49C   8   8   STA $2A           ; Set the 26-pixel probe depth.
02:E49E   8   8   STZ $29           ; Center it horizontally.
02:E4A0   8   8   JSL $04BE4F       ; Read the material.
02:E4A4   8   8   AND #$7F
02:E4A6   8   8   CMP #$3F
02:E4A8   8   8   BNE $02:E4BB      ; A placed rock on ordinary terrain advances to slope selection.
02:E4AA   8   8   REP #$20
02:E4AC  16   8   STZ $1C           ; Stop vertical speed.
02:E4AE  16   8   SEP #$20
02:E4B0   8   8   STZ $1E           ; Clear gravity.
02:E4B2   8   8   LDA #$40
02:E4B4   8   8   STA $36           ; Set 64 updates without the +$30 write used in the other two expiration paths.
02:E4B6   8   8   LDA #$0A
02:E4B8   8   8   STA $02           ; Enter blinking.
02:E4BA   8   8   RTS
```

### 02:E4BB

Convert an ordinary first landing into a roll.

```asm
; Source    M   X   Instruction       Interpretation
02:E4BB   8   8   LDA #$20
02:E4BD   8   8   JSL $04D599       ; Request vertical shake.
02:E4C1   8   8   REP #$20
02:E4C3  16   8   STZ $1C           ; Clear upward velocity.
02:E4C5  16   8   SEP #$20
02:E4C7   8   8   STZ $1E           ; Clear gravity.
02:E4C9   8   8   JSR $E5D2         ; Select direction and drag.
02:E4CC   8   8   JSR $E6F4         ; Issue one burst.
02:E4CF   8   8   LDA #$02
02:E4D1   8   8   STA $02           ; Enter rolling without assigning the placed-roll starting speed.
02:E4D3   8   8   RTS
```

### 02:E5D2

Resolve slope or aim in a fixed order.

```asm
; Source    M   X   Instruction       Interpretation
02:E5D2   8   8   LDA #$1A
02:E5D4   8   8   STA $2A           ; Probe 26 pixels below the center.
02:E5D6   8   8   LDA #$F5
02:E5D8   8   8   STA $29           ; First X offset is -11.
02:E5DA   8   8   JSL $04BE4F       ; Read material and mask bit 7.
02:E5DE   8   8   AND #$7F
02:E5E0   8   8   CMP #$05
02:E5E2   8   8   BEQ $02:E612      ; Material 5 selects left.
02:E5E4   8   8   CMP #$06
02:E5E6   8   8   BEQ $02:E612      ; Material 6 selects left.
02:E5E8   8   8   CMP #$07
02:E5EA   8   8   BEQ $02:E612      ; Material 7 selects left.
02:E5EC   8   8   CMP #$08
02:E5EE   8   8   BEQ $02:E612      ; Material 8 selects left.
02:E5F0   8   8   LDA #$11
02:E5F2   8   8   STA $29           ; Retry at X plus 17.
02:E5F4   8   8   JSL $04BE4F       ; Read the second material.
02:E5F8   8   8   AND #$7F
02:E5FA   8   8   CMP #$09
02:E5FC   8   8   BEQ $02:E618      ; Material 9 selects right.
02:E5FE   8   8   CMP #$0A
02:E600   8   8   BEQ $02:E618      ; Material 10 selects right.
02:E602   8   8   CMP #$0B
02:E604   8   8   BEQ $02:E618      ; Material 11 selects right.
02:E606   8   8   CMP #$0C
02:E608   8   8   BEQ $02:E618      ; Material 12 selects right.
02:E60A   8   8   JSL $04D308       ; Fall back to the player-direction helper.
02:E60E   8   8   CMP #$10
02:E610   8   8   BCC $02:E618      ; Unsigned sectors below 16 select right.
02:E612   8   8   STZ $35           ; Clear spin state for left.
02:E614   8   8   LDA #$05
02:E616   8   8   BRA $02:E61E      ; Use drag +5.
```

### 02:E618

Set rightward spin or join the common drag store.

```asm
; Source    M   X   Instruction       Interpretation
02:E618   8   8   LDA #$01
02:E61A   8   8   STA $35           ; Write spin state 1 for right.
02:E61C   8   8   LDA #$FB
02:E61E   8   8   STA $1F           ; Store -5 on the right or +5 on the left.
02:E620   8   8   JSR $E6B9         ; Start the script from the spin byte.
02:E623   8   8   RTS
```

### 02:E514

Test remaining count before decrement. Burst and display are independent.

```asm
; Source    M   X   Instruction       Interpretation
02:E514   8   8   LDA $36
02:E516   8   8   BEQ $02:E542      ; A zero count schedules cleanup before either operation.
02:E518   8   8   AND #$1F
02:E51A   8   8   BNE $02:E51F      ; Skip the burst except at counts 64 and 32.
02:E51C   8   8   JSR $E6F4         ; Issue the eight requests.
02:E51F   8   8   LDA $36
02:E521   8   8   CMP #$20
02:E523   8   8   BPL $02:E531      ; Counts from 32 through 64 test the low bit.
02:E525   8   8   CMP #$10
02:E527   8   8   BPL $02:E537      ; Counts from 16 through 31 test the low two bits.
02:E529   8   8   CMP #$02          ; The comparison flags are superseded by AND for the next branch.
02:E52B   8   8   AND #$07
02:E52D   8   8   BNE $02:E53F      ; Below 16 only count 8 submits.
02:E52F   8   8   BRA $02:E53B      ; Join submission.
```

### 02:E531

Use even counts for the first interval.

```asm
; Source    M   X   Instruction       Interpretation
02:E531   8   8   AND #$01
02:E533   8   8   BNE $02:E53F      ; Odd counts skip submission.
02:E535   8   8   BRA $02:E53B      ; Even counts submit.
```

### 02:E537

Submit on multiples of four in the middle interval.

```asm
; Source    M   X   Instruction       Interpretation
02:E537   8   8   AND #$03
02:E539   8   8   BNE $02:E53F      ; Skip the draw unless both low bits are zero.
02:E53B   8   8   JSL $02D636       ; Attempt submission on 22 of the 64 positive counts.
02:E53F   8   8   DEC $36           ; Decrement only after testing this count.
02:E541   8   8   RTS
```

### 02:E542

Schedule a subsequent quiet cleanup on the zero-count update.

```asm
; Source    M   X   Instruction       Interpretation
02:E542   8   8   LDA #$04
02:E544   8   8   STA $01           ; Write mode 4.
02:E546   8   8   STA $02           ; Write substate 4 as well. The active wrapper now sees a non-blinking substate.
02:E548   8   8   RTS
```

### 02:E6C8

Measure displacement from the saved integer placement, independent of the camera.

```asm
; Source    M   X   Instruction       Interpretation
02:E6C8   8   8   REP #$20
02:E6CA  16   8   LDA $05
02:E6CC  16   8   SEC
02:E6CD  16   8   SBC $39           ; Subtract the saved X.
02:E6CF  16   8   BPL $02:E6D5      ; Skip negation if the wrapped difference is nonnegative.
02:E6D1  16   8   EOR #$FFFF
02:E6D4  16   8   INC A
02:E6D5  16   8   CMP #$0250
02:E6D8  16   8   BPL $02:E6EF      ; A nonnegative compare result after subtracting 592 takes the distance exit.
02:E6DA  16   8   LDA $08
02:E6DC  16   8   SEC
02:E6DD  16   8   SBC $37           ; Subtract the saved Y.
02:E6DF  16   8   BPL $02:E6E5      ; Negate only a negative difference.
02:E6E1  16   8   EOR #$FFFF
02:E6E4  16   8   INC A
02:E6E5  16   8   CMP #$0250
02:E6E8  16   8   BPL $02:E6EF      ; Apply the same limit to Y.
02:E6EA  16   8   SEP #$20
02:E6EC   8   8   LDA #$00          ; Return zero within both limits.
02:E6EE   8   8   RTS
```

### 02:E6EF

Return a positive distance result.

```asm
; Source    M   X   Instruction       Interpretation
02:E6EF  16   8   SEP #$20
02:E6F1   8   8   LDA #$01          ; Return 1 to schedule quiet removal.
02:E6F3   8   8   RTS
```

### 02:E6F4

Submit two consecutive sets of four fragment requests.

```asm
; Source    M   X   Instruction       Interpretation
02:E6F4   8   8   LDA #$02
02:E6F6   8   8   STA $0000         ; Set scratch context byte 0 to 2.
02:E6F9   8   8   LDA #$2B
02:E6FB   8   8   STA $0001         ; Set scratch byte 1 to $2B.
02:E6FE   8   8   LDA #$00
02:E700   8   8   JSL $02D96D       ; First request with selector 0.
02:E704   8   8   LDA #$01
02:E706   8   8   JSL $02D96D       ; Request selector 1.
02:E70A   8   8   LDA #$02
02:E70C   8   8   JSL $02D96D       ; Request selector 2.
02:E710   8   8   LDA #$03
02:E712   8   8   JSL $02D96D       ; Request selector 3.
02:E716   8   8   LDA #$00
02:E718   8   8   JSL $02D96D       ; Restart at 0.
02:E71C   8   8   LDA #$01
02:E71E   8   8   JSL $02D96D       ; Repeat 1.
02:E722   8   8   LDA #$02
02:E724   8   8   JSL $02D96D       ; Repeat 2.
02:E728   8   8   LDA #$03
02:E72A   8   8   JSL $02D96D       ; Repeat 3. These are requests, not guaranteed allocations.
02:E72E   8   8   RTS
```

### 3C:ABB9

Enter the carried-rock allocation path.

```asm
; Source    M   X   Instruction       Interpretation
3C:ABB9   8   8   JSR $AF1B         ; Request the child in the enemy pool.
3C:ABBC   8   8   BNE $3C:ABE8      ; Nonzero goes to the empty-carrier path.
```

### 3C:AF1B

Allocate ID $33 with parameter $82 and reciprocal 16-bit owner links.

```asm
; Source    M   X   Instruction       Interpretation
3C:AF1B   8   8   REP #$10
3C:AF1D   8  16   JSL $02D8A7       ; Search the enemy pool using word indexes.
3C:AF21   8  16   BNE $3C:AF4A      ; On exhaustion do not install links.
3C:AF23   8  16   INC $0000,X       ; Increment the free slot activity byte.
3C:AF26   8  16   LDA #$33
3C:AF28   8  16   STA $000A,X       ; Write ID $33.
3C:AF2B   8  16   LDA #$82
3C:AF2D   8  16   STA $000B,X       ; Set bit 7 and low selector 2.
3C:AF30   8  16   REP #$20
3C:AF32  16  16   LDA $05
3C:AF34  16  16   STA $0005,X       ; Copy integer X only.
3C:AF37  16  16   LDA $08
3C:AF39  16  16   CLC
3C:AF3A  16  16   ADC #$0010
3C:AF3D  16  16   STA $0008,X       ; Store integer Y plus 16, preserving child fractions.
3C:AF40  16  16   TDC
3C:AF41  16  16   STA $003E,X       ; Store the owner D at child +$3E.
3C:AF44  16  16   STX $39           ; Store the child slot address at owner +$39.
3C:AF46  16  16   SEP #$30
3C:AF48   8   8   LDA #$00          ; Return zero on success.
3C:AF4A   8   8   SEP #$10
3C:AF4C   8   8   RTS
```

### 02:D8A7

Scan enemy slots for a free activity and mode word.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8  16   REP #$30
02:D8A9  16  16   LDX #$0D18        ; Begin at $0D18.
02:D8AC  16  16   LDA $0000,X
02:D8AF  16  16   BEQ $02:D8C1      ; A zero word leaves X at the free slot.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Step 64 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Search below $10D8.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Return one after exhaustion.
02:D8C0   8  16   RTL
```

### 02:D8C1

Report successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and narrow A, retaining the 16-bit X address.
02:D8C3   8  16   RTL
```

### 3C:AD30

Test release before the shooting check on the loaded patrol path.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD30   8   8   LDA $0B
3C:AD32   8   8   BEQ $3C:AD39      ; A zero carrier parameter bypasses the range test.
3C:AD34   8   8   JSR $B0DB         ; Compare horizontal distance with 72 pixels.
3C:AD37   8   8   BNE $3C:AD43      ; A nonzero result triggers release.
```

### 3C:B0DB

Use the carrier's integer X, not the child's fractional position.

```asm
; Source    M   X   Instruction       Interpretation
3C:B0DB   8   8   REP #$20
3C:B0DD  16   8   LDA $05
3C:B0DF  16   8   SEC
3C:B0E0  16   8   SBC $09DD         ; Subtract player X.
3C:B0E3  16   8   BPL $3C:B0E9      ; Negate the difference only if negative.
3C:B0E5  16   8   EOR #$FFFF
3C:B0E8  16   8   INC A
3C:B0E9  16   8   CMP #$0048
3C:B0EC  16   8   SEP #$20
3C:B0EE   8   8   BPL $3C:B0F3      ; At 72 pixels or farther return zero in the normal coordinate range.
3C:B0F0   8   8   LDA #$01          ; Return 1 below 72.
3C:B0F2   8   8   RTS
```

### 3C:B0F3

Signal an out-of-range player.

```asm
; Source    M   X   Instruction       Interpretation
3C:B0F3   8   8   LDA #$00          ; Return zero.
3C:B0F5   8   8   RTS
```

### 3C:AD43

Write to two distinct linked slots.

```asm
; Source    M   X   Instruction       Interpretation
3C:AD43   8   8   REP #$10
3C:AD45   8  16   LDX $39           ; Load the rock address.
3C:AD47   8  16   LDA #$01
3C:AD49   8  16   STA $003B,X       ; Signal release at rock +$3B.
3C:AD4C   8  16   REP #$10
3C:AD4E   8  16   LDX $3C           ; Load the separate attachment address.
3C:AD50   8  16   LDA #$01
3C:AD52   8  16   STA $0035,X       ; Set attachment +$35. This is not the rock's spin byte.
3C:AD55   8  16   SEP #$10
3C:AD57   8   8   JSR $B136         ; Start the carrier transition.
3C:AD5A   8   8   LDA #$06
3C:AD5C   8   8   STA $02           ; Set the carrier substate to 6.
3C:AD5E   8   8   RTS
```

### 02:E549

Held child gives mode 4 of its owner priority over the local release flag.

```asm
; Source    M   X   Instruction       Interpretation
02:E549   8   8   REP #$10
02:E54B   8  16   LDX $3E           ; Load the owner pointer from +$3E.
02:E54D   8  16   LDA $0001,X
02:E550   8  16   CMP #$04
02:E552   8  16   BNE $02:E55B      ; Other owner modes consult +$3B.
02:E554   8  16   LDA $0002,X
02:E557   8  16   BNE $02:E569      ; Owner substate nonzero cancels the child instead of dropping it.
02:E559   8  16   BRA $02:E55F      ; Owner mode 4 with substate zero releases regardless of +$3B.
```

### 02:E55B

Begin falling only when signaled or on the owner-defeat path.

```asm
; Source    M   X   Instruction       Interpretation
02:E55B   8  16   LDA $3B
02:E55D   8  16   BEQ $02:E566      ; Without the flag remain held.
02:E55F   8  16   JSR $E65E         ; The $82 path sets gravity with X still 16-bit.
02:E562   8  16   LDA #$04
02:E564   8  16   STA $02           ; Select drop substate 4. Motion starts on a later dispatch.
02:E566   8  16   SEP #$10          ; Restore byte indexes.
02:E568   8   8   RTS
```

### 02:E569

Cancel without scheduling a burst.

```asm
; Source    M   X   Instruction       Interpretation
02:E569   8  16   SEP #$10          ; Narrow indexes.
02:E56B   8   8   LDA #$04
02:E56D   8   8   STA $01           ; Set outer mode 4.
02:E56F   8   8   STA $02           ; Set substate 4 for quiet cleanup.
02:E571   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X3-RollingRock.md`
- `docs/enemies/native/review/X3-GansekiCarrier.md`
- `XSharp.Enemies.X3/Enemies/Functional/RollingRock.cs`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiCarrierRock.cs`
- `XSharp.Enemies.X3/Enemies/Functional/GansekiCarrier.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HangingRock.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Tests/X3RollingRockTests.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`

## Open questions

- Static controller and placement review only. No gameplay, admission order, actor reuse, animation, collision outcome, queue timing or rendering was tested. The metadata and near data reads assume ordinary DB=$06.
- The native initial rolls choose a script directly without initializing +$35 in the local release path. A wall toggles that byte and selects by zero versus nonzero. Drop landings explicitly set the byte. RollingRock.StartRolling seeds right from direction and toggles that Boolean on impact. The incoming native byte and effects of other helpers need a capture before asserting a first-bounce difference.
- On zero remaining, RollingRock.Blink calls Kill and returns. The native zero path schedules cleanup and the common pass can still call the weapon and contact helpers. A nonzero +$30 suppresses the weapon test. The two ordinary material-$3F paths write 1 there, while the initial-drop expiration branch does not. No actual extra contact or damage is claimed.
- Distance retirement calls RetireForProximity in RollingRock. It sets KilledOnOffscreen and calls Kill. Native mode 4 clears slot words without touching +$0C's marker. Re-entry and other external marker owners were not tested.
- Only selectors 0 through 2 were found in the placed records. The roster keeps others inactive. Other nonnegative low-seven-bit values would select rightward velocity with script 5 in this native release path. No placed case was observed.
