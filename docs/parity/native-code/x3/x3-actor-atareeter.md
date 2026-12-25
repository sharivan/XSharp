# X3 — Atareeter state dispatch, linked weapon response and recovery

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Five stage 08 type-three records with ID $22 lead through $00FBB1 to $07DBEE. The 536-byte source receipt starts at initialization, 18 bytes after that entry. M8 and X8 hold on ordinary entry with DB 06, while the weapon scan widens indices. Receiver $04 column $08 dispatches response $84. This writes reciprocal weapon and actor addresses and returns zero, so the player contact service is still called on the attachment tick. Later mode $0A uses the current selector. Selector $04 can copy integer positions as full words or low bytes depending on weapon bit six. The timed drill path resumes after 16 held updates at selector $10 or 17 on the ordinary decrement branch, starting from $10. For the anchored carrier after successful helper allocation, the first phase-four update skips the timer. The 240th decrement expires it on phase update 241. The subsequent two mode-$0A passes retire the weapon. The managed carry counter instead requests removal on update 240.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Primary actor direct page, $40-byte record | +$01 | 1 | Outer byte index. Visible slots run from $00 to $0A in steps of two. No local bounds guard. | `07:DBEE`, `07:DC12`, `07:DC8F`, `04:D022`, `02:DE45` |
| Primary actor direct page, $40-byte record | +$02 | 1 | Phase index $00 through $08 in the active state. Exit selector zero requests defeat effects. Linked mode can replace it with weapon +0E. | `07:DC66`, `07:DC85`, `07:DC8B`, `02:DE7A` |
| Primary actor direct page, $40-byte record | +$05 | 2 | Integer X. Integration precedes phase dispatch. The link can copy just the low byte. | `07:DD8C`, `02:DE81` |
| Primary actor direct page, $40-byte record | +$08 | 2 | Integer Y. Map check uses Y plus eight. Linked copy width depends on weapon bit six. | `07:DD91`, `02:DE86` |
| Primary actor direct page, $40-byte record | +$0A | 1 | Primary actor ID $22, indexing the bridge and the five-byte stat record through different formulas. | `00:DD20`, `02:E160` |
| Primary actor direct page, $40-byte record | +$0E | 1 | Submission is zero on rejection and $81 on the ordinary pass. | `07:DC5E`, `02:D658`, `02:D65F` |
| Primary actor direct page, $40-byte record | +$0F | 1 | Bit seven advances phases $02 and $06. | `07:DCE0`, `07:DD4C` |
| Primary actor direct page, $40-byte record | +$11 | 1 | Facing bit $40 selects the positive speed and positive leading offsets. Low flags $0E can be reset by a surviving hit. | `07:DCE6`, `07:DD5E`, `07:DC7E` |
| Primary actor direct page, $40-byte record | +$12 | 1 | Submission selector $06 indexes the program bank 02 word table. | `07:DC06`, `02:D663` |
| Primary actor direct page, $40-byte record | +$1A | 2 | Signed horizontal speed. Values -32 and +32 represent one eighth pixel per update in the chosen direction. | `07:DCF4`, `07:DD43`, `07:DD45` |
| Primary actor direct page, $40-byte record | +$20 | 2 | DB-relative pointer to the two collision records at $06C184. | `07:DC2B` |
| Primary actor direct page, $40-byte record | +$26 | 1 | Initial contact damage eight. | `02:E182` |
| Primary actor direct page, $40-byte record | +$27 | 1 | Starts at 30. Weapon scan strips bit seven, arithmetic response sets it and mode $0A can test bit six separately. | `02:E187`, `04:CB7A`, `04:CFA1`, `02:DE12` |
| Primary actor direct page, $40-byte record | +$28 | 1 | Receiver $04 selects the row displacement from $06E4AD. The next row is $26 bytes later. No local column bound check. | `02:E18C`, `04:CEEC`, `04:CEF3` |
| Primary actor direct page, $40-byte record | +$29 | 2 | Pair of signed byte offsets for map probes. | `07:DD68`, `07:DD6C`, `07:DD7F`, `07:DD83`, `07:DE0D`, `07:DE11` |
| Primary actor direct page, $40-byte record | +$30 | 1 | Hold timer. Surviving drill initializes $10 on a free timer. Expiry depends on the live selector. | `04:CF91`, `02:DE16`, `02:DE3B` |
| Primary actor direct page, $40-byte record | +$33 | 2 | Tagged by control path. Response $84 writes a weapon base here. Column four instead supplies a single subtraction byte. | `04:D028`, `04:CF81`, `02:DE21`, `02:DE69` |
| Primary actor direct page, $40-byte record | +$35 | 1 | Terrain eating enabled until positive column $09 result. Periodic requests and edge probes remain independent. | `07:DC1E`, `07:DC7A`, `07:DD14` |
| Primary actor direct page, $40-byte record | +$36 | 1 | Initial phase count, set to $10 and decremented before the phase test. | `07:DC31`, `07:DCD1` |
| Weapon record at X, $40-byte stride | +$00 | 1 | Slot occupancy test and bit six controlling linked copy width. | `04:CB8B`, `02:DE6B`, `02:DE71` |
| Weapon record at X, $40-byte stride | +$01 | 3 | Response $84 writes mode 6, substate $FF and command offset 4, respectively. | `04:D014`, `04:D019`, `04:D01D` |
| Weapon record at X, $40-byte stride | +$0A | 1 | Attack column. Column $08 selects $84 at $06E5B1. Column $09 selects $0F at $06E5B2. | `04:CEE3`, `04:CF0E` |
| Weapon record at X, $40-byte stride | +$0E | 1 | With bit six clear, this byte becomes enemy +02. Zero exits directly. | `02:DE77`, `02:DE7A` |
| Weapon record at X, $40-byte stride | +$38 | 2 | Enemy direct-page backlink, also set by timed hold setup. | `04:D02B`, `04:CF9A` |
| Player direct page $09D8 | +$33 | 1 | Selector $0A0B read on every held update. Values $04 and $10 have distinct branches. | `02:DE07`, `02:DE0C`, `02:DE10` |
| Low WRAM mirror | $1F2F | 1 | Last selected attack column, checked for $09 on survival. | `04:CF03`, `07:DC73` |
| Long WRAM | $7FCFE0 | 1 | Shared visibility bypass. Entry from this enemy clears it. | `02:DDF8`, `02:DE8A` |
| Low WRAM mirror | $00EC | 1 | Number of entries used in the $0800 queue. The local bound is 32 words. | `02:D6CE`, `02:D6D3`, `02:D6DA`, `02:D6DF` |
| Weapon record at X, $40-byte stride | +$37 | 1 | Anchor timer in controller updates. A successful auxiliary request seeds $F0. The first active carry update does not decrement it. | `01:97C6`, `01:97DE`, `01:98C6`, `01:98D9` |
| Auxiliary record returned by $02D873 | +$0C | 2 | Weapon direct page written when the helper is allocated. This pointer leads back to the weapon and differs from weapon +38 pointing to the enemy. | `01:97E5` |
| Auxiliary pool at $0B48 | +$00 | 2 | Two-byte free test for each of twelve $20-byte records. The allocated record is activated by incrementing the low byte. | `02:D878`, `02:D883`, `01:97C8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FA73` | `B1 FB` | `00` | `00:FBB1` | `00:DD24` | ID $22 bridge in bank 00. |
| `07:DBF4` | `00 DC` | `07` | `07:DC00` | `07:DBF0` | Mode 00, initialize. |
| `07:DBF6` | `52 DC` | `07` | `07:DC52` | `07:DBF0` | Mode 02, advance. |
| `07:DBF8` | `9C DC` | `07` | `07:DC9C` | `07:DBF0` | Mode 04, exit. |
| `07:DBFA` | `3A DC` | `07` | `07:DC3A` | `07:DBF0` | Mode 06, conditional timer. |
| `07:DBFC` | `47 DC` | `07` | `07:DC47` | `07:DBF0` | Mode 08, resume. |
| `07:DBFE` | `4D DC` | `07` | `07:DC4D` | `07:DBF0` | Mode 0A, shared hold service. |
| `07:DC29` | `84 C1` | `06` | `06:C184` | `07:DC28` | Two consecutive five-byte box definitions, both signed (-1,-9) with half-extents (22,9) before facing. |
| `07:DC92` | `D1 DC` | `07` | `07:DCD1` | `07:DC68` | Active phase 00, countdown. |
| `07:DC94` | `E0 DC` | `07` | `07:DCE0` | `07:DC68` | Active phase 02, start motion. |
| `07:DC96` | `03 DD` | `07` | `07:DD03` | `07:DC68` | Active phase 04, advance and bite. |
| `07:DC98` | `4C DD` | `07` | `07:DD4C` | `07:DC68` | Active phase 06, wait for script. |
| `07:DC9A` | `5B DD` | `07` | `07:DD5B` | `07:DC68` | Active phase 08, return only. |
| `04:CFE8` | `0E D0` | `04` | `04:D00E` | `04:CF19` | Response $84 uses byte index $04. Separate indices $02 and $06 alias this same routine. |
| `00:FBB2` | `EE DB 07` | encoded | `07:DBEE` | `00:FBB1` | Call $07DBEE preserving the actor direct page. |
| `07:DC01` | `5C E1 02` | encoded | `02:E15C` | `07:DC00` | Load common stats for ID $22. |
| `07:DC09` | `3F E1 02` | encoded | `02:E13F` | `07:DC08` | Select facing relative to player. |
| `07:DC36` | `67 B9 04` | encoded | `04:B967` | `07:DC35` | Start script zero. |
| `07:DC43` | `3F DB 02` | encoded | `02:DB3F` | `07:DC42` | Negative input or exhausted count invokes $02DB3F. |
| `07:DC4E` | `F6 DD 02` | encoded | `02:DDF6` | `07:DC4D` | Both linked and timed responses can route through this long call. |
| `07:DC57` | `8E D7 02` | encoded | `02:D78E` | `07:DC56` | Integrate the prior velocity. |
| `07:DC5B` | `36 D6 02` | encoded | `02:D636` | `07:DC5A` | Refresh submission status. |
| `07:DC63` | `4A B9 04` | encoded | `04:B94A` | `07:DC62` | Advance animation before the phase callback. |
| `07:DC6C` | `74 CB 04` | encoded | `04:CB74` | `07:DC6B` | Scan weapons before player contact. |
| `07:DC81` | `31 CB 04` | encoded | `04:CB31` | `07:DC80` | Run player contact, including the zero-result linked path. |
| `07:DCAD` | `6D D9 02` | encoded | `02:D96D` | `07:DCAC` | Try selector zero. |
| `07:DCB3` | `6D D9 02` | encoded | `02:D96D` | `07:DCB2` | Try selector one. |
| `07:DCB9` | `6D D9 02` | encoded | `02:D96D` | `07:DCB8` | Try selector two. |
| `07:DCBF` | `6D D9 02` | encoded | `02:D96D` | `07:DCBE` | Try selector three. |
| `07:DCC3` | `E0 D6 04` | encoded | `04:D6E0` | `07:DCC2` | Request small explosion. |
| `07:DCC9` | `E5 D5 04` | encoded | `04:D5E5` | `07:DCC8` | Request drop row zero. |
| `07:DCCD` | `17 D9 02` | encoded | `02:D917` | `07:DCCC` | Release the actor on both paths. |
| `07:DCD8` | `67 B9 04` | encoded | `04:B967` | `07:DCD7` | Set animation one on expiry. |
| `07:DCFB` | `67 B9 04` | encoded | `04:B967` | `07:DCFA` | Request script three. |
| `07:DD0D` | `18 DE` | `07` | `07:DE18` | `07:DD0C` | Issue selector zero. |
| `07:DD12` | `18 DE` | `07` | `07:DE18` | `07:DD11` | Issue selector one before consulting +35. |
| `07:DD19` | `0D DE` | `07` | `07:DE0D` | `07:DD18` | Probe at center eight pixels below actor. |
| `07:DD24` | `8A DD` | `07` | `07:DD8A` | `07:DD23` | Test the map ID before patching. |
| `07:DD27` | `5C DD` | `07` | `07:DD5C` | `07:DD26` | Probe upper leading corner. |
| `07:DD2E` | `73 DD` | `07` | `07:DD73` | `07:DD2D` | Probe lower corner only if upper was clear. |
| `07:DD40` | `67 B9 04` | encoded | `04:B967` | `07:DD3F` | Request script four. |
| `07:DD53` | `67 B9 04` | encoded | `04:B967` | `07:DD52` | Restore script zero. |
| `07:DD6F` | `4F BE 04` | encoded | `04:BE4F` | `07:DD6E` | Read collision. |
| `07:DD86` | `4F BE 04` | encoded | `04:BE4F` | `07:DD85` | Read collision. |
| `07:DD9B` | `F3 BE 04` | encoded | `04:BEF3` | `07:DD9A` | Obtain map ID. |
| `07:DDCA` | `11 C4 02` | encoded | `02:C411` | `07:DDC9` | Request patch one. |
| `07:DDD8` | `35 BE 04` | encoded | `04:BE35` | `07:DDD7` | Advance RNG for request one. |
| `07:DDE5` | `C0 D9 02` | encoded | `02:D9C0` | `07:DDE4` | Try request one. |
| `07:DDE9` | `35 BE 04` | encoded | `04:BE35` | `07:DDE8` | Advance RNG again. |
| `07:DDF6` | `C0 D9 02` | encoded | `02:D9C0` | `07:DDF5` | Try request two. |
| `07:DDFA` | `35 BE 04` | encoded | `04:BE35` | `07:DDF9` | Advance RNG a third time. |
| `07:DE07` | `C0 D9 02` | encoded | `02:D9C0` | `07:DE06` | Try request three. |
| `07:DE14` | `4F BE 04` | encoded | `04:BE4F` | `07:DE13` | Read collision. |
| `04:CF20` | `A3 CF` | `04` | `04:CFA3` | `04:CF1F` | Bypass HP subtraction, drill setup and the +27 bit-seven write. |
| `04:CFC9` | `81 D7 04` | encoded | `04:D781` | `04:CFC8` | Run the common service after saving the results. |
| `04:CF35` | `00 80 01` | encoded | `01:8000` | `04:CF34` | Request common service $34. |
| `04:CF49` | `00 80 01` | encoded | `01:8000` | `04:CF48` | Request common service $20. |
| `02:DE05` | `A7 DE` | `02` | `02:DEA7` | `02:DE04` | Restore record flags. |
| `02:DE4A` | `74 CB 04` | encoded | `04:CB74` | `02:DE49` | Call the same weapon scan. |
| `02:DE91` | `36 D6 02` | encoded | `02:D636` | `02:DE90` | Refresh ordinary submission. |
| `02:DE95` | `8A D5 02` | encoded | `02:D58A` | `02:DE94` | Check larger retirement window. |
| `04:CBAB` | `5C CC 04` | encoded | `04:CC5C` | `04:CBAA` | Check the candidate overlap. |
| `04:CBB1` | `DC CE` | `04` | `04:CEDC` | `04:CBB0` | Carry set transfers to receiver logic. |
| `02:D672` | `CE D6` | `02` | `02:D6CE` | `02:D669` | Atareeter submission selector $06 selects this bounded pointer queue. |
| `00:F7B8` | `1C F8` | `00` | `00:F81C` | `00:DC03` | ID $08 selects the normal shot. |
| `00:F7E4` | `8A F8` | `00` | `00:F88A` | `00:DC03` | ID $1E selects the attached carrier on the next dispatch. |
| `01:96F5` | `61 97` | `01` | `01:9761` | `01:96EC` | Normal shot state $06 handles the receiver link. |
| `01:97B0` | `BC 97` | `01` | `01:97BC` | `01:97AD` | Carrier mode $00, initialize. |
| `01:97B2` | `EA 97` | `01` | `01:97EA` | `01:97AD` | Carrier mode $02, run the inner phase. |
| `01:97BA` | `FA 99` | `01` | `01:99FA` | `01:97AD` | Carrier mode $0A, release. |
| `01:97EF` | `F7 97` | `01` | `01:97F7` | `01:97EC` | Carrier wrap phase zero. |
| `01:97F3` | `C2 98` | `01` | `01:98C2` | `01:97EC` | Atareeter response $84 selects stationary phase four. |
| `04:CB38` | `BF CB` | `04` | `04:CBBF` | `04:CB37` | Zero takes the common zero return. |
| `04:CB51` | `5C CC 04` | encoded | `04:CC5C` | `04:CB50` | Test overlap. |
| `04:CB57` | `6A CD` | `04` | `04:CD6A` | `04:CB56` | Transfer to player contact response. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Test overlap. |
| `04:CB6D` | `8F CE` | `04` | `04:CE8F` | `04:CB6C` | Dispatch alternate response. |
| `00:F81D` | `EA 96 01` | encoded | `01:96EA` | `00:F81C` | Call the shot controller, including its mode six link branch. |
| `00:F88B` | `AB 97 01` | encoded | `01:97AB` | `00:F88A` | Call the carrier. The timeout path may return with X16. |
| `01:9778` | `67 B9 04` | encoded | `04:B967` | `01:9777` | Start wrap script one. |
| `01:977E` | `2B 80 01` | encoded | `01:802B` | `01:977D` | Invoke the shared service with $3B. |
| `01:97C3` | `73 D8 02` | encoded | `02:D873` | `01:97C2` | Request an auxiliary slot. |
| `01:97F8` | `4A B9 04` | encoded | `04:B94A` | `01:97F7` | Advance script. |
| `01:981C` | `67 B9 04` | encoded | `04:B967` | `01:981B` | Request script two. |
| `01:9828` | `9C 97` | `01` | `01:979C` | `01:9827` | Return via visibility. |
| `01:98D3` | `4A B9 04` | encoded | `04:B94A` | `01:98D2` | Advance animation without movement or decrement. |
| `01:98D7` | `9C 97` | `01` | `01:979C` | `01:98D6` | Go to visibility. |
| `01:98DE` | `4A B9 04` | encoded | `04:B94A` | `01:98DD` | Otherwise animate. |
| `01:98E2` | `9C 97` | `01` | `01:979C` | `01:98E1` | Go to visibility. |
| `01:98E5` | `EF 99` | `01` | `01:99EF` | `01:98E4` | Skip ordinary submission and jump to retirement setup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD20

Select primary actor by ID.

```asm
; Source    M   X   Instruction       Interpretation
00:DD20   8   8   LDA $0A           ; Read actor +0A.
00:DD22   8   8   ASL A             ; Double $22 to byte index $44.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Indirect jump through program-bank table, slot $00FA73.
```

### 00:FBB1

Atareeter long-call bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FBB1   8   8   JSL $07DBEE       ; Call $07DBEE preserving the actor direct page.
00:FBB5   8   8   RTS               ; Return to the short-call dispatcher.
```

### 07:DBEE

Six visible outer state entries precede initialization.

```asm
; Source    M   X   Instruction       Interpretation
07:DBEE   8   8   LDX $01           ; Use +01 as an even byte offset without scaling.
07:DBF0   8   8   JSR ($DBF4,X)     ; Call word selected from program bank 07.
07:DBF3   8   8   RTL               ; Return to the bank 00 bridge.
```

### 07:DC00

Initialize the enemy record and first animation.

```asm
; Source    M   X   Instruction       Interpretation
07:DC00   8   8   JSL $02E15C       ; Load common stats for ID $22.
07:DC04   8   8   LDA #$06
07:DC06   8   8   STA $12           ; Write $06 to actor +12.
07:DC08   8   8   JSL $02E13F       ; Select facing relative to player.
07:DC0C   8   8   LDA $11
07:DC0E   8   8   STA $10           ; Copy +11 to +10.
07:DC10   8   8   LDA #$02
07:DC12   8   8   STA $01           ; Select active outer mode $02.
07:DC14   8   8   STZ $02           ; Start inner mode zero.
07:DC16   8   8   STZ $03           ; Clear +03.
07:DC18   8   8   STZ $1E           ; Clear +1E.
07:DC1A   8   8   STZ $1F           ; Clear +1F.
07:DC1C   8   8   LDA #$01
07:DC1E   8   8   STA $35           ; Set terrain eating permission.
07:DC20   8   8   STZ $2F           ; Clear +2F.
07:DC22   8   8   REP #$20          ; Use 16-bit stores for both speeds and box pointer.
07:DC24  16   8   STZ $1A           ; Stop horizontal movement.
07:DC26  16   8   STZ $1C           ; Stop vertical movement.
07:DC28  16   8   LDA #$C184
07:DC2B  16   8   STA $20           ; Publish $C184 in +20, selecting the bank 06 box pair.
07:DC2D  16   8   SEP #$20          ; Restore byte accumulator.
07:DC2F   8   8   LDA #$10
07:DC31   8   8   STA $36           ; Set initial 16-update countdown.
07:DC33   8   8   LDA #$00
07:DC35   8   8   JSL $04B967       ; Start script zero.
07:DC39   8   8   RTS
```

### 07:DC3A

Mode 06 can enter the ordinary tick with a live count.

```asm
; Source    M   X   Instruction       Interpretation
07:DC3A   8   8   LDA $33           ; Test bit 7 of +33, a mode-specific byte.
07:DC3C   8   8   BMI $07:DC42      ; Negative goes straight to the shared helper.
07:DC3E   8   8   DEC $30           ; Otherwise decrement +30.
07:DC40   8   8   BNE $07:DC52      ; A nonzero result runs the active tick.
07:DC42   8   8   JSL $02DB3F       ; Negative input or exhausted count invokes $02DB3F.
07:DC46   8   8   RTS
```

### 07:DC47

Mode 08 resumes immediately.

```asm
; Source    M   X   Instruction       Interpretation
07:DC47   8   8   LDA #$02
07:DC49   8   8   STA $01           ; Restore active mode.
07:DC4B   8   8   BRA $07:DC52      ; Continue in the ordinary tick this update.
```

### 07:DC4D

Mode 0A delegates without normal advancement.

```asm
; Source    M   X   Instruction       Interpretation
07:DC4D   8   8   JSL $02DDF6       ; Both linked and timed responses can route through this long call.
07:DC51   8   8   RTS               ; Return without falling into movement.
```

### 07:DC52

Movement, visibility, phase, first weapon and player contact in order.

```asm
; Source    M   X   Instruction       Interpretation
07:DC52   8   8   LDA $10
07:DC54   8   8   TSB $11           ; OR saved +10 flags into +11.
07:DC56   8   8   JSL $02D78E       ; Integrate the prior velocity.
07:DC5A   8   8   JSL $02D636       ; Refresh submission status.
07:DC5E   8   8   LDA $0E
07:DC60   8   8   BEQ $07:DC89      ; If +0E is zero, schedule quiet exit before either contact pass.
07:DC62   8   8   JSL $04B94A       ; Advance animation before the phase callback.
07:DC66   8   8   LDX $02           ; Load even +02 phase offset.
07:DC68   8   8   JSR ($DC92,X)     ; Call bank 07 phase routine.
07:DC6B   8   8   JSL $04CB74       ; Scan weapons before player contact.
07:DC6F   8   8   BEQ $07:DC80      ; Zero status skips the survivor branch but still reaches player contact.
07:DC71   8   8   BMI $07:DC85      ; Negative status schedules defeat.
07:DC73   8   8   LDA $1F2F         ; Read the last attacking column.
07:DC76   8   8   CMP #$09
07:DC78   8   8   BNE $07:DC7C      ; Only a positive result for column $09 clears eating.
07:DC7A   8   8   STZ $35           ; Disable future bites.
07:DC7C   8   8   LDA #$0E
07:DC7E   8   8   TRB $11           ; Clear bits $0E of +11.
07:DC80   8   8   JSL $04CB31       ; Run player contact, including the zero-result linked path.
07:DC84   8   8   RTS
```

### 07:DC85

Defeat exit selector.

```asm
; Source    M   X   Instruction       Interpretation
07:DC85   8   8   STZ $02           ; Clear +02 for defeat effects.
07:DC87   8   8   BRA $07:DC8D      ; Share the outer state write.
```

### 07:DC89

Offscreen exit and common state change.

```asm
; Source    M   X   Instruction       Interpretation
07:DC89   8   8   LDA #$02
07:DC8B   8   8   STA $02           ; Set +02 to $02 for quiet exit.
07:DC8D   8   8   LDA #$04
07:DC8F   8   8   STA $01           ; Queue outer mode $04.
07:DC91   8   8   RTS
```

### 07:DC9C

Mode 04 consumes the exit selector and releases the record.

```asm
; Source    M   X   Instruction       Interpretation
07:DC9C   8   8   LDA $02
07:DC9E   8   8   BNE $07:DCCC      ; Nonzero +02 skips all defeat calls.
07:DCA0   8   8   LDA #$02
07:DCA2   8   8   STA $0000         ; Seed scratch $0000 with $02.
07:DCA5   8   8   LDA #$2B
07:DCA7   8   8   STA $0001         ; Seed scratch $0001 with $2B.
07:DCAA   8   8   LDA #$00
07:DCAC   8   8   JSL $02D96D       ; Try selector zero.
07:DCB0   8   8   LDA #$01
07:DCB2   8   8   JSL $02D96D       ; Try selector one.
07:DCB6   8   8   LDA #$02
07:DCB8   8   8   JSL $02D96D       ; Try selector two.
07:DCBC   8   8   LDA #$03
07:DCBE   8   8   JSL $02D96D       ; Try selector three.
07:DCC2   8   8   JSL $04D6E0       ; Request small explosion.
07:DCC6   8   8   LDA #$00
07:DCC8   8   8   JSL $04D5E5       ; Request drop row zero.
07:DCCC   8   8   JSL $02D917       ; Release the actor on both paths.
07:DCD0   8   8   RTS
```

### 07:DCD1

Initial phase countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:DCD1   8   8   DEC $36           ; Count down +36.
07:DCD3   8   8   BNE $07:DCDF      ; Keep phase while nonzero.
07:DCD5   8   8   LDA #$01
07:DCD7   8   8   JSL $04B967       ; Set animation one on expiry.
07:DCDB   8   8   LDA #$02
07:DCDD   8   8   STA $02           ; Install phase $02.
07:DCDF   8   8   RTS
```

### 07:DCE0

Start motion when the script signals.

```asm
; Source    M   X   Instruction       Interpretation
07:DCE0   8   8   LDA $0F
07:DCE2   8   8   BPL $07:DD02      ; Nonnegative animation flag defers movement.
07:DCE4   8   8   LDA $11
07:DCE6   8   8   BIT #$40          ; Test facing bit.
07:DCE8   8   8   REP #$20          ; Widen accumulator without changing Z.
07:DCEA  16   8   BNE $07:DCF1      ; Facing set selects positive velocity.
07:DCEC  16   8   LDA #$FFE0        ; Otherwise choose signed -32.
07:DCEF  16   8   BRA $07:DCF4      ; Join word store.
```

### 07:DCF1

Set horizontal motion for the next integration pass.

```asm
; Source    M   X   Instruction       Interpretation
07:DCF1  16   8   LDA #$0020        ; Choose positive 32 in subpixels.
07:DCF4  16   8   STA $1A           ; Save signed velocity at +1A.
07:DCF6  16   8   SEP #$20          ; Restore byte accumulator.
07:DCF8   8   8   LDA #$03
07:DCFA   8   8   JSL $04B967       ; Request script three.
07:DCFE   8   8   LDA #$04
07:DD00   8   8   STA $02           ; Enter phase four.
07:DD02   8   8   RTS
```

### 07:DD03

Phase 04 separates periodic requests, center bite and edge stops.

```asm
; Source    M   X   Instruction       Interpretation
07:DD03   8   8   LDA $09CB
07:DD06   8   8   AND #$07
07:DD08   8   8   BNE $07:DD14      ; Skip both requests unless the low three frame bits are zero.
07:DD0A   8   8   LDY #$00
07:DD0C   8   8   JSR $DE18         ; Issue selector zero.
07:DD0F   8   8   LDY #$01
07:DD11   8   8   JSR $DE18         ; Issue selector one before consulting +35.
07:DD14   8   8   LDA $35
07:DD16   8   8   BEQ $07:DD26      ; Disabled eating still permits both edge probes.
07:DD18   8   8   JSR $DE0D         ; Probe at center eight pixels below actor.
07:DD1B   8   8   AND #$7F          ; Strip high bit.
07:DD1D   8   8   BEQ $07:DD26      ; Skip empty center.
07:DD1F   8   8   CMP #$3F
07:DD21   8   8   BEQ $07:DD26      ; Skip center code $3F.
07:DD23   8   8   JSR $DD8A         ; Test the map ID before patching.
07:DD26   8   8   JSR $DD5C         ; Probe upper leading corner.
07:DD29   8   8   AND #$7F
07:DD2B   8   8   BNE $07:DD3D      ; Any nonzero low seven bits cause a stop.
07:DD2D   8   8   JSR $DD73         ; Probe lower corner only if upper was clear.
07:DD30   8   8   AND #$7F
07:DD32   8   8   BEQ $07:DD3D      ; Code zero stops.
07:DD34   8   8   CMP #$04
07:DD36   8   8   BEQ $07:DD3D      ; Code four stops.
07:DD38   8   8   CMP #$03
07:DD3A   8   8   BEQ $07:DD3D      ; Code three stops. Other nonzero values continue moving.
07:DD3C   8   8   RTS
```

### 07:DD3D

Stop and enter closing phase.

```asm
; Source    M   X   Instruction       Interpretation
07:DD3D   8   8   LDA #$04
07:DD3F   8   8   JSL $04B967       ; Request script four.
07:DD43   8   8   STZ $1A           ; Clear speed low byte.
07:DD45   8   8   STZ $1B           ; Clear speed high byte.
07:DD47   8   8   LDA #$06
07:DD49   8   8   STA $02           ; Enter phase six.
07:DD4B   8   8   RTS
```

### 07:DD4C

Finish closing.

```asm
; Source    M   X   Instruction       Interpretation
07:DD4C   8   8   LDA $0F
07:DD4E   8   8   BPL $07:DD5A      ; Wait for bit seven of +0F.
07:DD50   8   8   LDA #$00
07:DD52   8   8   JSL $04B967       ; Restore script zero.
07:DD56   8   8   LDA #$08
07:DD58   8   8   STA $02           ; Enter phase eight.
07:DD5A   8   8   RTS
```

### 07:DD5B

Phase 08 is inert within the active tick.

```asm
; Source    M   X   Instruction       Interpretation
07:DD5B   8   8   RTS               ; Return to weapon collision without another phase change.
```

### 07:DD5C

Upper probe horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
07:DD5C   8   8   LDA $11
07:DD5E   8   8   BIT #$40
07:DD60   8   8   BEQ $07:DD66      ; Facing clear selects -21.
07:DD62   8   8   LDA #$15
07:DD64   8   8   BRA $07:DD68      ; Otherwise retain +21.
```

### 07:DD66

Upper probe sample.

```asm
; Source    M   X   Instruction       Interpretation
07:DD66   8   8   LDA #$EB          ; Signed -21.
07:DD68   8   8   STA $29           ; Save horizontal offset.
07:DD6A   8   8   LDA #$FB
07:DD6C   8   8   STA $2A           ; Save signed -5.
07:DD6E   8   8   JSL $04BE4F       ; Read collision.
07:DD72   8   8   RTS
```

### 07:DD73

Lower probe horizontal offset.

```asm
; Source    M   X   Instruction       Interpretation
07:DD73   8   8   LDA $11
07:DD75   8   8   BIT #$40
07:DD77   8   8   BNE $07:DD7D      ; Facing set selects +22.
07:DD79   8   8   LDA #$EA
07:DD7B   8   8   BRA $07:DD7F      ; Otherwise retain -22.
```

### 07:DD7D

Lower probe sample.

```asm
; Source    M   X   Instruction       Interpretation
07:DD7D   8   8   LDA #$16          ; Signed +22.
07:DD7F   8   8   STA $29           ; Save horizontal offset.
07:DD81   8   8   LDA #$02
07:DD83   8   8   STA $2A           ; Save +2.
07:DD85   8   8   JSL $04BE4F       ; Read collision.
07:DD89   8   8   RTS
```

### 07:DD8A

Word map lookup with a four-value allow list.

```asm
; Source    M   X   Instruction       Interpretation
07:DD8A   8   8   REP #$21          ; Widen accumulator and clear carry.
07:DD8C  16   8   LDA $05
07:DD8E  16   8   STA $0000         ; Store integer X for map lookup.
07:DD91  16   8   LDA $08
07:DD93  16   8   CLC
07:DD94  16   8   ADC #$0008        ; Add eight to integer Y.
07:DD97  16   8   STA $0002         ; Write probe Y.
07:DD9A  16   8   JSL $04BEF3       ; Obtain map ID.
07:DD9E  16   8   CMP #$0015
07:DDA1  16   8   BEQ $07:DDB4      ; Accept $0015.
07:DDA3  16   8   CMP #$0016
07:DDA6  16   8   BEQ $07:DDB4      ; Accept $0016.
07:DDA8  16   8   CMP #$0018
07:DDAB  16   8   BEQ $07:DDB4      ; Accept $0018.
07:DDAD  16   8   CMP #$0019
07:DDB0  16   8   BEQ $07:DDB4      ; Accept $0019.
07:DDB2  16   8   BRA $07:DE0A      ; Other maps, including $0017, skip patch and debris.
```

### 07:DDB4

Apply patch one and make three separate random requests.

```asm
; Source    M   X   Instruction       Interpretation
07:DDB4  16   8   LDA $05
07:DDB6  16   8   STA $002C         ; Set patch X.
07:DDB9  16   8   LDA $08
07:DDBB  16   8   CLC
07:DDBC  16   8   ADC #$0008
07:DDBF  16   8   STA $002E         ; Set patch Y eight pixels below actor.
07:DDC2  16   8   LDA #$0000
07:DDC5  16   8   SEP #$20          ; Restore byte accumulator.
07:DDC7   8   8   LDA #$01
07:DDC9   8   8   JSL $02C411       ; Request patch one.
07:DDCD   8   8   LDA #$02
07:DDCF   8   8   STA $0000         ; Set scratch byte zero to two.
07:DDD2   8   8   LDA #$2B
07:DDD4   8   8   STA $0001         ; Set scratch byte one to $2B.
07:DDD7   8   8   JSL $04BE35       ; Advance RNG for request one.
07:DDDB   8   8   LDA $09D6
07:DDDE   8   8   AND #$03          ; Mask to four script entries.
07:DDE0   8   8   TAX
07:DDE1   8   8   LDA $C18E,X       ; Read bank 06 table $C18E with values 6,7,8,5.
07:DDE4   8   8   JSL $02D9C0       ; Try request one.
07:DDE8   8   8   JSL $04BE35       ; Advance RNG again.
07:DDEC   8   8   LDA $09D6
07:DDEF   8   8   AND #$03          ; Mask to the same four entries.
07:DDF1   8   8   TAX
07:DDF2   8   8   LDA $C18E,X       ; Read second script.
07:DDF5   8   8   JSL $02D9C0       ; Try request two.
07:DDF9   8   8   JSL $04BE35       ; Advance RNG a third time.
07:DDFD   8   8   LDA $09D6
07:DE00   8   8   AND #$03          ; Mask to four entries.
07:DE02   8   8   TAX
07:DE03   8   8   LDA $C18E,X       ; Read third script.
07:DE06   8   8   JSL $02D9C0       ; Try request three.
07:DE0A   8   8   SEP #$20          ; Return with M8 on the bypass path too.
07:DE0C   8   8   RTS
```

### 07:DE0D

Center collision sample.

```asm
; Source    M   X   Instruction       Interpretation
07:DE0D   8   8   STZ $29           ; Zero horizontal offset.
07:DE0F   8   8   LDA #$08
07:DE11   8   8   STA $2A           ; Set vertical offset +8.
07:DE13   8   8   JSL $04BE4F       ; Read collision.
07:DE17   8   8   RTS
```

### 04:CEDC

Receiver 04 indexing and special response dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:CEDC   8  16   STZ $33           ; Start with zero +33 low byte.
04:CEDE   8  16   REP #$20          ; Widen to word arithmetic.
04:CEE0  16  16   STX $1F30         ; Save weapon record address.
04:CEE3  16  16   LDA $000A,X
04:CEE6  16  16   AND #$00FF        ; Zero extend weapon +0A.
04:CEE9  16  16   STA $0000         ; Save column in scratch.
04:CEEC  16  16   LDA $28
04:CEEE  16  16   AND #$00FF        ; Mask actor +28 to a byte.
04:CEF1  16  16   ASL A             ; Multiply receiver by two.
04:CEF2  16  16   TAY
04:CEF3  16  16   LDA $E4A5,Y       ; Read $0104 at DB $06:E4AD for receiver $04.
04:CEF6  16  16   CLC
04:CEF7  16  16   ADC $0000         ; Add column without another scale factor.
04:CEFA  16  16   TAY
04:CEFB  16  16   SEP #$20          ; Return to byte data.
04:CEFD   8  16   STZ $0005         ; Clear secondary result.
04:CF00   8  16   LDA $0000
04:CF03   8  16   STA $1F2F         ; Save attack column, not its response.
04:CF06   8  16   LDA #$01
04:CF08   8  16   STA $0004         ; Default main result is one.
04:CF0B   8  16   LDA #$00
04:CF0D   8  16   XBA               ; Zero the high accumulator before converting a command to a 16-bit index.
04:CF0E   8  16   LDA $E4A5,Y       ; Read $06E5A9 plus column. At column 8 the response is $84.
04:CF11   8  16   BPL $04:CF22      ; Nonnegative responses use arithmetic damage.
04:CF13   8  16   STX $0000         ; Preserve the weapon pointer in scratch for the callback.
04:CF16   8  16   AND #$7F          ; Strip bit 7. The remaining $04 is a byte index.
04:CF18   8  16   TAX
04:CF19   8  16   JSR ($CFE4,X)     ; Read word at program bank $04:CFE8.
04:CF1C   8  16   LDX $0000         ; Restore weapon pointer.
04:CF1F   8  16   JMP $CFA3         ; Bypass HP subtraction, drill setup and the +27 bit-seven write.
```

### 04:D00E

Response $84 sets up a two-way enemy and weapon link.

```asm
; Source    M   X   Instruction       Interpretation
04:D00E   8  16   TXY               ; Copy the command index to Y.
04:D00F   8  16   LDX $0000         ; Reload weapon base X from scratch.
04:D012   8  16   LDA #$06
04:D014   8  16   STA $0001,X       ; Set weapon mode six.
04:D017   8  16   LDA #$FF
04:D019   8  16   STA $0002,X       ; Set weapon +02 to $FF.
04:D01C   8  16   TYA
04:D01D   8  16   STA $0003,X       ; Store command index $04 in weapon +03.
04:D020   8  16   LDA #$0A
04:D022   8  16   STA $01           ; Queue enemy mode $0A.
04:D024   8  16   REP #$20          ; Use word writes for record addresses.
04:D026  16  16   STA $33           ; Transient accumulator store is overwritten immediately.
04:D028  16  16   STX $33           ; Enemy +33 now holds the 16-bit weapon base.
04:D02A  16  16   TDC               ; Transfer enemy direct page to A.
04:D02B  16  16   STA $0038,X       ; Weapon +38 now holds the enemy address.
04:D02E  16  16   SEP #$20          ; Back to byte mode.
04:D030   8  16   STZ $0004         ; Return a zero main result. HP is untouched here.
04:D033   8  16   RTS
```

### 04:CFA3

Result tail chooses a side from weapon motion.

```asm
; Source    M   X   Instruction       Interpretation
04:CFA3   8  16   LDA #$00
04:CFA5   8  16   STA $1F2D         ; Default side zero.
04:CFA8   8  16   LDY $001A,X
04:CFAB   8  16   BEQ $04:CFB6      ; Zero horizontal speed selects a position test.
04:CFAD   8  16   BPL $04:CFBF      ; Positive speed keeps zero.
04:CFAF   8  16   LDA #$40
04:CFB1   8  16   STA $1F2D         ; Negative speed selects $40.
04:CFB4   8  16   BRA $04:CFBF      ; Join result assembly.
```

### 04:CFB6

Position fallback for zero horizontal speed.

```asm
; Source    M   X   Instruction       Interpretation
04:CFB6   8  16   LDY $0005,X
04:CFB9   8  16   CPY $05           ; Compare weapon and enemy X as unsigned words.
04:CFBB   8  16   BCC $04:CFBF      ; Weapon left of target keeps zero.
04:CFBD   8  16   BRA $04:CFAF      ; Equal or right selects $40.
```

### 04:CFBF

Return the saved status independently of later scratch writes.

```asm
; Source    M   X   Instruction       Interpretation
04:CFBF   8  16   LDA $0004
04:CFC2   8  16   PHA               ; Push main result.
04:CFC3   8  16   LDA $0005
04:CFC6   8  16   PHA               ; Push secondary result.
04:CFC7   8  16   PHX               ; Save weapon pointer.
04:CFC8   8  16   JSL $04D781       ; Run the common service after saving the results.
04:CFCC   8  16   PLX               ; Recover weapon base.
04:CFCD   8  16   REP #$20
04:CFCF  16  16   LDA $0000
04:CFD2  16  16   STA $0033,X       ; Copy scratch word zero into weapon +33, a different record from enemy +33.
04:CFD5  16  16   LDA $0002
04:CFD8  16  16   STA $0035,X       ; Copy scratch word two into weapon +35.
04:CFDB  16  16   SEP #$30          ; Restore byte widths.
04:CFDD   8   8   PLA
04:CFDE   8   8   BEQ $04:CFE2      ; A zero secondary result skips setting V.
04:CFE0   8   8   SEP #$40          ; Set overflow flag.
04:CFE2   8   8   PLA               ; Restore main status and its N/Z flags for $07DC6F.
04:CFE3   8   8   RTL
```

### 04:CF22

Arithmetic branch for a regular column.

```asm
; Source    M   X   Instruction       Interpretation
04:CF22   8  16   BNE $04:CF27      ; Nonzero response retains primary result one.
04:CF24   8  16   STZ $0004         ; Zero response clears it.
04:CF27   8  16   LDA $1F2F
04:CF2A   8  16   CMP #$19
04:CF2C   8  16   BEQ $04:CF32      ; Column $19 enters the extra service.
04:CF2E   8  16   CMP #$1A
04:CF30   8  16   BNE $04:CF38      ; All except $19 and $1A skip it.
04:CF32   8  16   LDA #$34
04:CF34   8  16   JSL $018000       ; Request common service $34.
04:CF38   8  16   LDA $27
04:CF3A   8  16   AND #$7F          ; Remove bit seven from HP.
04:CF3C   8  16   SEC
04:CF3D   8  16   SBC $E4A5,Y       ; Subtract the receiver byte.
04:CF40   8  16   BMI $04:CF5C      ; Negative result enters defeat.
04:CF42   8  16   BEQ $04:CF5C      ; Zero also enters defeat.
04:CF44   8  16   STA $27           ; Store surviving HP.
04:CF46   8  16   LDA #$20
04:CF48   8  16   JSL $018000       ; Request common service $20.
04:CF4C   8  16   LDA #$08
04:CF4E   8  16   STA $0001,X       ; Set weapon mode eight.
04:CF51   8  16   STZ $0002,X       ; Clear weapon +02.
04:CF54   8  16   STZ $0003,X       ; Clear weapon +03.
04:CF57   8  16   INC $0030,X       ; Increment weapon +30.
04:CF5A   8  16   BRA $04:CF6A      ; Continue to column-specific hold test.
```

### 04:CF5C

Arithmetic defeat.

```asm
; Source    M   X   Instruction       Interpretation
04:CF5C   8  16   STZ $27           ; Zero actor HP.
04:CF5E   8  16   LDA #$06
04:CF60   8  16   STA $0001,X       ; Set weapon mode six.
04:CF63   8  16   LDA #$FF
04:CF65   8  16   STA $0004         ; Set negative return status.
04:CF68   8  16   BRA $04:CF9F      ; Join the bit-seven marker write.
```

### 04:CF6A

Select a survival response by attack column.

```asm
; Source    M   X   Instruction       Interpretation
04:CF6A   8  16   LDA $000A,X
04:CF6D   8  16   CMP #$04
04:CF6F   8  16   BEQ $04:CF7B      ; Column $04 uses the next response byte.
04:CF71   8  16   CMP #$17
04:CF73   8  16   BEQ $04:CF89      ; Column $17 enters timed hold.
04:CF75   8  16   CMP #$0E
04:CF77   8  16   BNE $04:CF9F      ; Columns other than $0E here bypass mode change.
04:CF79   8  16   BRA $04:CF89      ; Column $0E also enters timed hold.
```

### 04:CF7B

Alternate surviving column $04.

```asm
; Source    M   X   Instruction       Interpretation
04:CF7B   8  16   SEP #$20
04:CF7D   8  16   INY               ; Move to the next damage table cell.
04:CF7E   8  16   LDA $E4A5,Y       ; Read $04 at $06E5AE for this receiver.
04:CF81   8  16   STA $33           ; Save byte to actor +33.
04:CF83   8  16   LDA #$44
04:CF85   8  16   STA $30           ; Write $44 to +30.
04:CF87   8  16   BRA $04:CF93      ; Join hold mode setup.
```

### 04:CF89

Timed hold setup and common arithmetic result marker.

```asm
; Source    M   X   Instruction       Interpretation
04:CF89   8  16   SEP #$20
04:CF8B   8  16   LDA $30
04:CF8D   8  16   BNE $04:CF93      ; Keep an existing nonzero timer.
04:CF8F   8  16   LDA #$10
04:CF91   8  16   STA $30           ; A free timer gets $10.
04:CF93   8  16   LDA #$0A
04:CF95   8  16   STA $01           ; Enter mode $0A.
04:CF97   8  16   REP #$20
04:CF99  16  16   TDC
04:CF9A  16  16   STA $0038,X       ; Save actor direct page to weapon +38 as a word.
04:CF9D  16  16   SEP #$20
04:CF9F   8  16   LDA #$80
04:CFA1   8  16   TSB $27           ; Set bit seven of actor +27 only on arithmetic paths.
```

### 02:DDF6

Shared entry from Atareeter mode 0A.

```asm
; Source    M   X   Instruction       Interpretation
02:DDF6   8   8   LDA #$00
02:DDF8   8   8   STA $7FCFE0       ; Clear the long work byte to enable visibility checks.
02:DDFC   8   8   BRA $02:DE04      ; Skip the alternate entry.
```

### 02:DE04

Recheck the current selector each mode 0A update.

```asm
; Source    M   X   Instruction       Interpretation
02:DE04   8   8   JSR $DEA7         ; Restore record flags.
02:DE07   8   8   LDA $0A0B         ; Read $0A0B at update time, independent of the saved hit column.
02:DE0A   8   8   CMP #$10
02:DE0C   8   8   BEQ $02:DE3B      ; Selector $10 uses zero expiry.
02:DE0E   8   8   CMP #$04
02:DE10   8   8   BEQ $02:DE63      ; Selector $04 uses linked pursuit.
02:DE12   8   8   BIT $27
02:DE14   8   8   BVS $02:DE1C      ; If +27 bit six is set, branch to an additional subtraction.
02:DE16   8   8   DEC $30           ; Otherwise decrement +30.
02:DE18   8   8   BMI $02:DE2F      ; Negative expires. Starting at $10 needs 17 decrements.
02:DE1A   8   8   BRA $02:DE88      ; Countdown includes zero before returning via visibility.
```

### 02:DE1C

Conditional extra subtraction.

```asm
; Source    M   X   Instruction       Interpretation
02:DE1C   8   8   LDA $27
02:DE1E   8   8   AND #$3F          ; Mask to low six HP bits.
02:DE20   8   8   SEC
02:DE21   8   8   SBC $33           ; Subtract actor +33 as a byte.
02:DE23   8   8   STA $27           ; Store reduced HP.
02:DE25   8   8   BEQ $02:DE59      ; Zero selects defeat.
02:DE27   8   8   BMI $02:DE59      ; Negative also selects defeat.
02:DE29   8   8   LDA #$20
02:DE2B   8   8   STA $30           ; Positive sets timer $20.
02:DE2D   8   8   BRA $02:DE53      ; Clear response flags.
```

### 02:DE2F

Return to active mode.

```asm
; Source    M   X   Instruction       Interpretation
02:DE2F   8   8   LDA #$40
02:DE31   8   8   TRB $27           ; Clear bit six of HP.
02:DE33   8   8   STZ $30           ; Clear timer.
02:DE35   8   8   LDA #$02
02:DE37   8   8   STA $01           ; Write mode two.
02:DE39   8   8   BRA $02:DE88      ; Still perform the visibility tail this update.
```

### 02:DE3B

Selector $10 counts down to zero.

```asm
; Source    M   X   Instruction       Interpretation
02:DE3B   8   8   DEC $30           ; Decrement timer.
02:DE3D   8   8   BNE $02:DE49      ; Nonzero tries the weapon service, whose timer gate can reject it.
02:DE3F   8   8   LDA $27
02:DE41   8   8   BEQ $02:DE59      ; HP byte zero selects defeat.
02:DE43   8   8   LDA #$02
02:DE45   8   8   STA $01           ; Otherwise resume mode two after 16 decrements from $10.
02:DE47   8   8   BRA $02:DE88      ; Finish with visibility checks.
```

### 02:DE49

Selector $10 response flags.

```asm
; Source    M   X   Instruction       Interpretation
02:DE49   8   8   JSL $04CB74       ; Call the same weapon scan.
02:DE4D   8   8   BEQ $02:DE61      ; Zero result keeps the hold.
02:DE4F   8   8   BVS $02:DE61      ; V also bypasses damage processing.
02:DE51   8   8   BMI $02:DE59      ; Negative result selects defeat.
02:DE53   8   8   LDA #$0E
02:DE55   8   8   TRB $11           ; Otherwise clear +11 bits $0E.
02:DE57   8   8   BRA $02:DE61      ; Finish via visibility.
```

### 02:DE59

Queue defeat through the actor-specific exit.

```asm
; Source    M   X   Instruction       Interpretation
02:DE59   8   8   STZ $27           ; Clear HP.
02:DE5B   8   8   LDA #$04
02:DE5D   8   8   STA $01           ; Set outer mode four.
02:DE5F   8   8   STZ $02           ; Select defeat effects.
02:DE61   8   8   BRA $02:DE88      ; Proceed to visibility.
```

### 02:DE63

Selector $04 follows the weapon address saved at enemy +33.

```asm
; Source    M   X   Instruction       Interpretation
02:DE63   8   8   LDA $33           ; Only the low byte is tested now. Weapon bases end in D8,18,58 or 98.
02:DE65   8   8   BEQ $02:DE2F      ; Zero skips following and restores ordinary mode.
02:DE67   8   8   REP #$30          ; Widen accumulator and indices.
02:DE69  16  16   LDX $33           ; Load full weapon base.
02:DE6B  16  16   LDA $0000,X       ; Read weapon flags.
02:DE6E  16  16   AND #$0040
02:DE71  16  16   BNE $02:DE7E      ; Bit six set takes the word-copy path with M16.
02:DE73  16  16   SEP #$20          ; Otherwise narrow accumulator, retaining X16.
02:DE75   8  16   LDA #$00
02:DE77   8  16   EOR $000E,X       ; Read weapon +0E by XOR with zero.
02:DE7A   8  16   STA $02           ; Copy that byte to enemy +02.
02:DE7C   8  16   BEQ $02:DE9C      ; Zero goes directly to mode four. Nonzero falls through with M8.
```

### 02:DE7E

Shared copy with two entry widths, followed by visibility and retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:DE7E  16  16   LDA $0005,X       ; Shown for bit-six set. The fallthrough from $02DE7C uses M8 at these same instruction boundaries.
02:DE81  16  16   STA $05           ; Copy X word for M16, only low byte for M8.
02:DE83  16  16   LDA $0008,X
02:DE86  16  16   STA $08           ; Copy Y with the same width. High bytes and fractions remain untouched on the M8 path.
02:DE88  16  16   SEP #$30          ; Converge to byte widths.
02:DE8A   8   8   LDA $7FCFE0
02:DE8E   8   8   BNE $02:DEA0      ; Nonzero latch bypasses both checks.
02:DE90   8   8   JSL $02D636       ; Refresh ordinary submission.
02:DE94   8   8   JSL $02D58A       ; Check larger retirement window.
02:DE98   8   8   BCC $02:DEA0      ; Carry clear stays inside.
02:DE9A   8   8   INC $01           ; Increment +01 immediately before replacing it.
02:DE9C   8   8   LDA #$04
02:DE9E   8   8   STA $01           ; Write mode four without explicitly resetting +02 here.
02:DEA0   8   8   SEP #$10          ; Restore byte indices for the caller.
02:DEA2   8   8   RTL
```

### 02:DEA7

Restore flags according to record address.

```asm
; Source    M   X   Instruction       Interpretation
02:DEA7   8   8   PHP               ; Preserve caller status.
02:DEA8   8   8   REP #$20
02:DEAA  16   8   TDC               ; Inspect actor direct page.
02:DEAB  16   8   CMP #$1318
02:DEAE  16   8   BCC $02:DEB8      ; Primary actor addresses fall below $1318 and branch.
02:DEB0  16   8   SEP #$20
02:DEB2   8   8   LDA $10
02:DEB4   8   8   STA $11           ; Alternate pool copies +10.
02:DEB6   8   8   BRA $02:DED3      ; Join status restoration.
```

### 02:DEB8

Primary actor flag lookup.

```asm
; Source    M   X   Instruction       Interpretation
02:DEB8  16   8   SEP #$30          ; Force byte widths for this lookup.
02:DEBA   8   8   LDA $0A
02:DEBC   8   8   DEC A
02:DEBD   8   8   STA $0000         ; Save ID minus one.
02:DEC0   8   8   ASL A
02:DEC1   8   8   ASL A
02:DEC2   8   8   CLC
02:DEC3   8   8   ADC $0000         ; Form five times that byte.
02:DEC6   8   8   TAX
02:DEC7   8   8   LDA $E28F,X       ; ID $22 selects $06E334 containing $4B.
02:DECA   8   8   TAX
02:DECB   8   8   LDA $7F8300,X     ; Read runtime flags from $7F834B.
02:DECF   8   8   AND #$0E          ; Select bits $0E.
02:DED1   8   8   TSB $11           ; Merge into +11.
02:DED3   8   8   PLP               ; Recover original processor status.
```

### 02:DED4

Short return to the hold handler.

```asm
; Source    M   X   Instruction       Interpretation
02:DED4   8   8   RTS               ; Return with M8 and X8 for this caller.
```

### 02:D58A

Retirement test for the hold path.

```asm
; Source    M   X   Instruction       Interpretation
02:D58A   8   8   REP #$20
02:D58C  16   8   SEC
02:D58D  16   8   LDA $05
02:D58F  16   8   SBC $1E5D         ; Subtract camera X.
02:D592  16   8   CLC
02:D593  16   8   ADC #$0040
02:D596  16   8   CMP #$0180        ; Unsigned test for relative X in [-64,320).
02:D599  16   8   BCS $02:D5A8      ; Outside on X keeps carry set.
02:D59B  16   8   SEC
02:D59C  16   8   LDA $08
02:D59E  16   8   SBC $1E60         ; Subtract camera Y.
02:D5A1  16   8   CLC
02:D5A2  16   8   ADC #$0040
02:D5A5  16   8   CMP #$0160        ; Test relative Y in [-64,288).
02:D5A8  16   8   SEP #$20          ; Restore byte accumulator preserving carry.
02:D5AA   8   8   RTL
```

### 04:CB74

Scan entry and timer gate.

```asm
; Source    M   X   Instruction       Interpretation
04:CB74   8   8   REP #$50          ; Clear V and use word indices.
04:CB76   8  16   LDA $27
04:CB78   8  16   AND #$7F
04:CB7A   8  16   STA $27           ; Strip HP marker.
04:CB7C   8  16   BEQ $04:CBBF      ; No HP returns zero.
04:CB7E   8  16   LDA $30
04:CB80   8  16   BNE $04:CBBF      ; Nonzero timer returns zero even when selector $10 requests a scan.
04:CB82   8  16   LDA $0E
04:CB84   8  16   BEQ $04:CBBF      ; No submission returns zero.
04:CB86   8  16   LDX #$10D8        ; First weapon record. At $04CB89 SEP forces M8 including on the M16 loop edge.
04:CB89   8  16   SEP #$20
04:CB8B   8  16   LDA $0000,X
04:CB8E   8  16   BEQ $04:CBB3      ; Skip unused record.
04:CB90   8  16   LDA $0030,X
04:CB93   8  16   BNE $04:CBB3      ; Skip weapon with nonzero +30.
04:CB95   8  16   LDA $000A,X
04:CB98   8  16   CMP #$12
04:CB9A   8  16   BNE $04:CBA2      ; Test other column exceptions.
04:CB9C   8  16   LDA $2F
04:CB9E   8  16   BNE $04:CBB3      ; Column $12 skips when enemy +2F is nonzero.
04:CBA0   8  16   BRA $04:CBAA      ; Otherwise try collision.
```

### 04:CBA2

Weapon exceptions and overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CBA2   8  16   CMP #$0C
04:CBA4   8  16   BEQ $04:CBBF      ; Column $0C terminates scan with zero.
04:CBA6   8  16   CMP #$15
04:CBA8   8  16   BEQ $04:CBBF      ; So does $15.
04:CBAA   8  16   JSL $04CC5C       ; Check the candidate overlap.
04:CBAE   8  16   BCC $04:CBB3      ; Carry clear advances.
04:CBB0   8  16   JMP $CEDC         ; Carry set transfers to receiver logic.
```

### 04:CBB3

Advance the fixed record stride.

```asm
; Source    M   X   Instruction       Interpretation
04:CBB3   8  16   REP #$21          ; Set word accumulator and clear carry.
04:CBB5  16  16   TXA
04:CBB6  16  16   ADC #$0040        ; Advance by $40.
04:CBB9  16  16   TAX
04:CBBA  16  16   CMP #$1318        ; Exclude $1318 giving nine records.
04:CBBD  16  16   BCC $04:CB89      ; Scan following record below limit.
04:CBBF  16  16   SEP #$30          ; Return with byte widths.
04:CBC1   8   8   LDA #$00          ; No-hit result is zero.
04:CBC3   8   8   RTL
```

### 02:E15C

Initialize from the five-byte actor table in the normal DB 06 window.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30          ; Switch to words.
02:E15E  16  16   STZ $30           ; Clear +30 and +31.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Keep only the ID.
02:E165  16  16   DEC A
02:E166  16  16   STA $0000         ; Save ID minus one.
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Add the original to four times the original.
02:E16F  16  16   STA $0000         ; Save byte displacement $00A5 for ID $22.
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Clear X velocity.
02:E175  16  16   STZ $1C           ; Clear Y velocity.
02:E177  16  16   STZ $1E           ; Clear +1E pair.
02:E179  16  16   SEP #$20          ; Use byte data and word indices.
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01
02:E17F   8  16   LDA $E290,X       ; Load $08 at $06E335.
02:E182   8  16   STA $26           ; Set contact value.
02:E184   8  16   LDA $E291,X       ; Read $1E.
02:E187   8  16   STA $27           ; Assign HP 30.
02:E189   8  16   LDA $E292,X       ; Read $04.
02:E18C   8  16   STA $28           ; Assign receiver.
02:E18E   8  16   LDA $E28E,X       ; Read $48 at $06E333.
02:E191   8  16   STA $16           ; Assign assembly.
02:E193   8  16   LDA $E28F,X       ; Read resource selector $4B.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X     ; Read runtime resource byte.
02:E19F   8  16   STA $18           ; Set +18.
02:E1A1   8  16   LDA $7F8300,X     ; Read companion flags.
02:E1A5   8  16   STA $11           ; Set +11.
02:E1A7   8  16   STZ $10           ; Reset saved flags.
02:E1A9   8  16   SEP #$30          ; Restore byte widths.
02:E1AB   8   8   RTL
```

### 02:D636

Ordinary submission rectangle is narrower than retirement.

```asm
; Source    M   X   Instruction       Interpretation
02:D636   8   8   REP #$20
02:D638  16   8   SEC
02:D639  16   8   LDA $05
02:D63B  16   8   SBC $1E5D         ; Subtract camera X.
02:D63E  16   8   CLC
02:D63F  16   8   ADC #$0020
02:D642  16   8   CMP #$0140        ; Test relative X in [-32,288).
02:D645  16   8   BCS $02:D656      ; Horizontal reject.
02:D647  16   8   SEC
02:D648  16   8   LDA $08
02:D64A  16   8   SBC $1E60         ; Subtract camera Y.
02:D64D  16   8   CLC
02:D64E  16   8   ADC #$0020
02:D651  16   8   CMP #$0120        ; Test relative Y in [-32,256).
02:D654  16   8   BCC $02:D65B      ; Vertical pass selects submission.
02:D656  16   8   SEP #$20
02:D658   8   8   STZ $0E           ; Clear +0E on either rejection.
02:D65A   8   8   RTL
```

### 02:D65B

Submitted record selects a service by +12.

```asm
; Source    M   X   Instruction       Interpretation
02:D65B  16   8   SEP #$20          ; Restore byte accumulator.
02:D65D   8   8   LDA #$81
02:D65F   8   8   STA $0E           ; Set submission $81.
02:D661   8   8   SEP #$30          ; Restore byte indices.
02:D663   8   8   LDX $12           ; Load +12, initialized here to $06.
02:D665   8   8   BPL $02:D669      ; Nonnegative retains selector.
02:D667   8   8   LDX #$0A
02:D669   8   8   JMP ($D66C,X)     ; Indexed jump via bank 02.
```

### 02:D6CE

Visibility sets the submission byte before queue capacity is tested.

```asm
; Source    M   X   Instruction       Interpretation
02:D6CE   8   8   LDA $00EC         ; Read queue count.
02:D6D1   8   8   CMP #$20
02:D6D3   8   8   BCS $02:D6E2      ; At $20 entries or above, return without enqueuing the actor.
02:D6D5   8   8   ASL A             ; Double to a byte offset.
02:D6D6   8   8   TAX
02:D6D7   8   8   REP #$20
02:D6D9  16   8   TDC               ; Get actor direct-page address.
02:D6DA  16   8   STA $0800,X       ; Append a 16-bit pointer to the table.
02:D6DD  16   8   SEP #$20
02:D6DF   8   8   INC $00EC         ; Advance count only after the store.
02:D6E2   8   8   RTL
```

### 04:CB31

Player contact entry after attachment.

```asm
; Source    M   X   Instruction       Interpretation
04:CB31   8   8   REP #$10          ; Widen index registers.
04:CB33   8  16   LDA $27
04:CB35   8  16   BNE $04:CB3A      ; Nonzero HP proceeds to the contact gates.
04:CB37   8  16   JMP $CBBF         ; Zero takes the common zero return.
```

### 04:CB3A

Player contact still depends on submission and overlap.

```asm
; Source    M   X   Instruction       Interpretation
04:CB3A   8  16   LDA $0E
04:CB3C   8  16   BEQ $04:CB6F      ; No submission returns zero.
04:CB3E   8  16   LDA $1F1D
04:CB41   8  16   BNE $04:CB6F      ; Nonzero $1F1D also returns zero.
04:CB43   8  16   LDA $0A62
04:CB46   8  16   BNE $04:CB59      ; Nonzero $0A62 selects the alternate record.
04:CB48   8  16   LDA $0A60
04:CB4B   8  16   BNE $04:CB59      ; Nonzero $0A60 does likewise.
04:CB4D   8  16   LDX #$09D8        ; Use the player record.
04:CB50   8  16   JSL $04CC5C       ; Test overlap.
04:CB54   8  16   BCC $04:CB6F      ; Carry clear returns zero.
04:CB56   8  16   JMP $CD6A         ; Transfer to player contact response.
```

### 04:CB59

Alternate record contact gate.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8
04:CB5C   8  16   BEQ $04:CB6F      ; Require occupied $0CC8.
04:CB5E   8  16   LDA $0CF8
04:CB61   8  16   BNE $04:CB6F      ; Reject nonzero $0CF8.
04:CB63   8  16   LDX #$0CC8        ; Select that record.
04:CB66   8  16   JSL $04CC5C       ; Test overlap.
04:CB6A   8  16   BCC $04:CB6F      ; Carry clear returns zero.
04:CB6C   8  16   JMP $CE8F         ; Dispatch alternate response.
```

### 04:CB6F

No contact return.

```asm
; Source    M   X   Instruction       Interpretation
04:CB6F   8  16   SEP #$10          ; Restore byte indices.
04:CB71   8   8   LDA #$00          ; Return zero.
04:CB73   8   8   RTL
```

### 00:DBFB

Weapon table in the ordinary byte-width dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DBFB   8   8   LDA #$80
00:DBFD   8   8   TRB $0E           ; Clear only the high submission bit.
00:DBFF   8   8   LDA $0A           ; Read the current column as a weapon ID.
00:DC01   8   8   ASL A             ; Double ID to index words.
00:DC02   8   8   TAX
00:DC03   8   8   JMP ($F7A8,X)     ; Program bank zero supplies both normal and promoted bridges.
```

### 00:F81C

Normal bomb bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:F81C   8   8   JSL $0196EA       ; Call the shot controller, including its mode six link branch.
00:F820   8   8   RTS               ; Short return on the linked path.
```

### 00:F88A

Promoted carrier bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:F88A   8   8   JSL $0197AB       ; Call the carrier. The timeout path may return with X16.
```

### 00:F88E

Short return after timeout.

```asm
; Source    M   X   Instruction       Interpretation
00:F88E   8  16   RTS               ; The RTS is width independent. Other paths can return with X8.
```

### 02:D8C1

Free auxiliary slot found.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set M8 and Z so $0197C6 falls through, preserving the word-sized index X.
02:D8C3   8  16   RTL
```

### 01:96EA

Shot controller dispatch by outer mode.

```asm
; Source    M   X   Instruction       Interpretation
01:96EA   8   8   LDX $01           ; Load weapon +01.
01:96EC   8   8   JMP ($96EF,X)     ; Select bank 01 word. Mode six set by the receiver chooses $019761.
```

### 01:9761

Promote the linked weapon and copy the captive position.

```asm
; Source    M   X   Instruction       Interpretation
01:9761   8   8   LDA $02           ; Read weapon +02.
01:9763   8   8   BEQ $01:9791      ; Zero skips attachment. Response $84 wrote $FF.
01:9765   8   8   LDA #$1E
01:9767   8   8   STA $0A           ; Change column to $1E.
01:9769   8   8   LDA #$40
01:976B   8   8   TSB $00           ; Set active flag bit six, enabling the word-copy path in enemy mode $0A.
01:976D   8   8   STZ $01           ; Select new controller initialization.
01:976F   8   8   STZ $02           ; Reset inner phase.
01:9771   8   8   LDA #$02
01:9773   8   8   STA $12           ; Write selector two.
01:9775   8   8   LDA #$01
01:9777   8   8   JSL $04B967       ; Start wrap script one.
01:977B   8   8   LDA #$3B
01:977D   8   8   JSL $01802B       ; Invoke the shared service with $3B.
01:9781   8   8   REP #$30          ; Widen all registers.
01:9783  16  16   LDX $38           ; Follow backlink +38.
01:9785  16  16   LDA $0005,X
01:9788  16  16   STA $05           ; Copy captive integer X to weapon.
01:978A  16  16   LDA $0008,X
01:978D  16  16   STA $08           ; Copy captive integer Y. No fractional bytes are copied.
01:978F  16  16   BRA $01:979C      ; Join visibility tail.
```

### 01:979C

Carrier visibility gate has multiple incoming widths.

```asm
; Source    M   X   Instruction       Interpretation
01:979C  16  16   SEP #$30          ; Force byte widths. The attachment branch arrives wide, later animation and carry paths may arrive narrow.
01:979E   8   8   LDA $0E
01:97A0   8   8   BNE $01:97A7      ; Nonzero prior submission lets the service refresh it.
01:97A2   8   8   LDA #$0A
01:97A4   8   8   STA $01           ; Otherwise select weapon mode $0A.
01:97A6   8   8   RTL
```

### 01:97A7

Carrier submission tail transfer.

```asm
; Source    M   X   Instruction       Interpretation
01:97A7   8   8   JML $02D636       ; Transfer to ordinary visibility service.
```

### 01:97AB

Promoted weapon controller.

```asm
; Source    M   X   Instruction       Interpretation
01:97AB   8   8   LDX $01           ; Index by outer mode.
01:97AD   8   8   JMP ($97B0,X)     ; Select the second bank 01 word table.
```

### 01:97BC

Carrier timer initialization is conditional on an allocation.

```asm
; Source    M   X   Instruction       Interpretation
01:97BC   8   8   INC $01           ; Increment mode.
01:97BE   8   8   INC $01           ; Advance to outer mode two before testing capacity.
01:97C0   8   8   REP #$10          ; Use word indices.
01:97C2   8  16   JSL $02D873       ; Request an auxiliary slot.
01:97C6   8  16   BNE $01:97E8      ; A failed request skips timer and backlink initialization and still reaches phase dispatch.
01:97C8   8  16   INC $0000,X       ; Activate the returned record.
01:97CB   8  16   LDA #$03
01:97CD   8  16   STA $000A,X       ; Set helper ID three.
01:97D0   8  16   LDA $03
01:97D2   8  16   STA $000B,X       ; Save command offset as helper subtype.
01:97D5   8  16   LDA $03
01:97D7   8  16   DEC A
01:97D8   8  16   DEC A
01:97D9   8  16   LSR A             ; Convert command offset $04 to row index one by subtracting two and halving.
01:97DA   8  16   TAY
01:97DB   8  16   LDA $B939,Y       ; Read $F0 from DB $06B93A. Entries for indices 0,1,2 are $00,$F0,$F0.
01:97DE   8  16   STA $37           ; Set weapon timer 240 upon successful allocation.
01:97E0   8  16   STZ $3E           ; Clear +3E.
01:97E2   8  16   REP #$20
01:97E4  16  16   TDC
01:97E5  16  16   STA $000C,X       ; Store weapon pointer in helper +0C.
01:97E8  16  16   SEP #$30          ; Restore byte widths.
01:97EA   8   8   LDX $02           ; Load phase.
01:97EC   8   8   JMP ($97EF,X)     ; Call by tail jump through program bank 01.
```

### 01:97F7

Wrap completion transfers the command byte into the carrier phase.

```asm
; Source    M   X   Instruction       Interpretation
01:97F7   8   8   JSL $04B94A       ; Advance script.
01:97FB   8   8   LDA $0F
01:97FD   8   8   BPL $01:9827      ; Wait for the high flag.
01:97FF   8   8   STZ $30           ; Clear +30.
01:9801   8   8   LDA $03
01:9803   8   8   STA $02           ; Store prior +03 into +02, therefore $04 for this receiver.
01:9805   8   8   STZ $03           ; Reset first-update marker.
01:9807   8   8   STZ $1F           ; Clear +1F.
01:9809   8   8   STZ $1E           ; Clear +1E.
01:980B   8   8   STZ $1C           ; Clear Y speed low byte.
01:980D   8   8   STZ $1D           ; Clear Y speed high byte.
01:980F   8   8   LDA $02
01:9811   8   8   CMP #$06
01:9813   8   8   BEQ $01:9819      ; Only command six retains X speed.
01:9815   8   8   STZ $1A           ; Clear X speed low byte.
01:9817   8   8   STZ $1B           ; Clear X speed high byte.
01:9819   8   8   LDA #$02
01:981B   8   8   JSL $04B967       ; Request script two.
01:981F   8   8   LDA #$2F
01:9821   8   8   STA $20           ; Set box pointer low byte.
01:9823   8   8   LDA #$B9
01:9825   8   8   STA $21           ; Set high byte to form $B92F.
01:9827   8   8   JMP $979C         ; Return via visibility.
```

### 01:98C2

First anchored update skips the countdown.

```asm
; Source    M   X   Instruction       Interpretation
01:98C2   8   8   REP #$10          ; Use word indices.
01:98C4   8  16   LDA $03
01:98C6   8  16   BNE $01:98D9      ; Nonzero marker enters countdown.
01:98C8   8  16   INC $03           ; Set marker on the first anchored phase dispatch.
01:98CA   8  16   LDA #$2F
01:98CC   8  16   STA $20           ; Set box pointer low byte.
01:98CE   8  16   LDA #$B9
01:98D0   8  16   STA $21           ; Set high byte.
01:98D2   8  16   JSL $04B94A       ; Advance animation without movement or decrement.
01:98D6   8  16   JMP $979C         ; Go to visibility.
```

### 01:98D9

Subsequent anchored updates decrement once.

```asm
; Source    M   X   Instruction       Interpretation
01:98D9   8  16   DEC $37           ; Decrement byte timer. A zero initial value wraps to $FF.
01:98DB   8  16   BEQ $01:98E4      ; Zero after decrement selects retirement.
01:98DD   8  16   JSL $04B94A       ; Otherwise animate.
01:98E1   8  16   JMP $979C         ; Go to visibility.
```

### 01:98E4

Expiration path.

```asm
; Source    M   X   Instruction       Interpretation
01:98E4   8  16   JMP $99EF         ; Skip ordinary submission and jump to retirement setup.
```

### 01:99EF

Retirement setup for the anchor path.

```asm
; Source    M   X   Instruction       Interpretation
01:99EF   8  16   SEP #$20          ; Force byte accumulator.
01:99F1   8  16   LDA #$0A
01:99F3   8  16   STA $01           ; Enter mode $0A.
01:99F5   8  16   INC $30           ; Increment +30.
01:99F7   8  16   STZ $02           ; Clear +02 before the two-stage release.
01:99F9   8  16   RTL
```

### 01:99FA

First release pass after timeout.

```asm
; Source    M   X   Instruction       Interpretation
01:99FA   8   8   LDA $02
01:99FC   8   8   BNE $01:9A01      ; Nonzero +02 proceeds to cleanup.
01:99FE   8   8   INC $02           ; Otherwise increment +02 once and leave the linked record in place.
01:9A00   8   8   RTL
```

### 01:9A01

Second release pass after timeout.

```asm
; Source    M   X   Instruction       Interpretation
01:9A01   8   8   DEC $0A0D         ; Decrement $0A0D.
01:9A04   8   8   DEC $0A61         ; Decrement $0A61.
01:9A07   8   8   JML $02D933       ; Transfer to record clear.
```

### 02:D933

End of carrier link on the ordinary timeout path.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20          ; Use word stores.
02:D935  16   8   STZ $00           ; Clear weapon +00 and +01, removing the bit-six marker.
02:D937  16   8   STZ $02           ; Clear +02 and +03.
02:D939  16   8   STZ $0E           ; Clear +0E and +0F. An unreused record now takes the enemy zero branch at $02DE7C.
02:D93B  16   8   STZ $2C           ; Clear +2C and +2D. Neither +37 nor +38 is cleared here.
02:D93D  16   8   SEP #$20          ; Restore byte data.
02:D93F   8   8   RTL
```

### 02:D873

Auxiliary capacity gate before the anchor timer.

```asm
; Source    M   X   Instruction       Interpretation
02:D873   8  16   REP #$30          ; Force word accumulator and index widths.
02:D875  16  16   LDX #$0B48        ; Begin at $0B48.
02:D878  16  16   LDA $0000,X       ; Test a word for occupancy.
02:D87B  16  16   BEQ $02:D8C1      ; Both bytes clear select the success tail.
02:D87D  16  16   TXA
02:D87E  16  16   CLC
02:D87F  16  16   ADC #$0020        ; Advance by $20.
02:D882  16  16   TAX
02:D883  16  16   CPX #$0CC8        ; Exclude $0CC8 for twelve candidates.
02:D886  16  16   BCC $02:D878      ; Continue below the limit.
02:D888  16  16   SEP #$20          ; Restore byte data.
02:D88A   8  16   LDA #$01          ; Nonzero on failure causes $0197C6 to bypass timer setup.
02:D88C   8  16   RTL
```

## Sources

- `docs/enemies/native/review/X3-Atareeter.md`
- `docs/enemies/native/direct-control-source.json`
- `XSharp.Enemies.X3/Enemies/Functional/Atareeter.cs`
- `XSharp.Enemies.X3/X3EnemyDamage.cs`
- `XSharp.Tests/X3AtareeterReviewTests.cs`
- `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`
- `XSharp/Engine/Entities/Enemies/Enemy.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/08.xlevel`
- `docs/parity/x3-parasitic-bomb/README.md`

## Open questions

- Stage 08 package indices 87, 89, 90, 91 and 95 match seven-byte records at $3CEF27, $3CEF37, $3CEF3F, $3CEF47 and $3CEF65. Each is type three, ID $22 and subtype zero. Placement leaves camera admission and full-scene parity open. The stat and flag lookups assume the normal DB established by $008038 through $00803B.
- Atareeter chooses BombReaction.Anchor. On the eligible normal shot path, Enemy.OnTakeDamage calls TryAttach before GetWeaponDamage. The managed bomb captures reciprocal references, snaps itself to the floor of the target position and leaves the host stationary in Anchor carry. A zero value from GetWeaponDamage alone does not model attachment. Compare the contact tick, bit-six flag transitions, per-axis fractions, visibility and release in a controlled replay.
- The existing drill test exercises 17 held updates. Characterize $0A0B changes mid-hold separately, including any restrictions on which selectors may be active. The timer alone cannot establish linked behavior.
- Count controller dispatches from entry into carrier phase four. X3ParasiticBombWeapon.Begin resets ticks and OnThink increments before evaluating the 240 threshold. Compare native updates 240 through 243 with managed updates around 240. The comparison assumes no earlier visibility exit or other contact. On failure to allocate one of twelve $0B48 helpers, native +37 retains its old value. Its contents and the timing of slot reuse before the captured enemy checks +0E remain unknown.
- The Parasitic Bomb parity note and managed code comment point to $02DE62. That byte is the displacement of BRA at $02DE61. The selector-$04 link test starts at $02DE63. Weapon +00 bit six selects the full word copy. Promotion sets it and ordinary release clears both it and +0E. Actual slot reuse or selector changes and their visible effects require a trace.
