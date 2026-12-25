# X2 — Pararoid S-38 magnetic field, chassis jumps and scrap launch

X2 USA SHA-1 637079014421563283cded6aeaa0604597b2e33c. The two type 3 ID $12 rows are stage 1 indices 62 and 118 at $29:D7FB and $29:D998. The latter marker at (4000,1888) shares the room with type 1 ID $1B parameter 3 at $29:D972 (3896,1888). This identifies a stage-local producer for the previously unresolved $1F53 input. The alternating field writes a global mode. It separately restricts the player's acceleration to [3872,4064), while the emitter can survive for player X in [3680,4256) and Y in [1824,2016). Neither the chassis nor its shot performs that narrower test. The ordinary projectile and enemy passes precede this field writer. Use the mode present at their dispatch, including across phase changes. DBR $06 supplies the tables, D identifies a slot and the shown ordinary entries use A8/X8. Word velocities are signed 8.8 with upward-positive Y.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent ID $12 | +$0B | 1 | Low nibble zero creates subtype 0 immediately. Low nibble one delays creation of subtype 2. Bit 6 contributes facing. | `01:C36E`, `01:C426`, `01:C42C` |
| Parent ID $12 | +$3C | 2 | Direct-page base of the 64-byte chassis slot. Both allocation branches write the full address and install the reverse link. | `01:C385`, `01:C38A`, `01:C655`, `01:C65A` |
| Parent ID $12 | +$36 | 2 | Delay word. The second room increments the cleared low byte, then decrements the word on its first allocation-step dispatch. | `01:C413`, `01:C46D`, `01:C63A` |
| Chassis ID $14 | +$33 | 2 | Parent slot base. Initial integer coordinates come from this slot. Combat writes the resulting integer coordinates back after the action. | `04:836C`, `04:837A`, `04:837F`, `04:85E8`, `04:85EC`, `04:85F1` |
| Chassis ID $14 | +$01 | 3 | Three separate byte offsets for state, activity and action. Combat uses +$02 equal to 6. Actions 6 and 12 select long jump and shooting respectively. | `04:8340`, `04:84EA`, `04:85D1`, `04:85D3` |
| Chassis ID $14 | +$27 | 1 | Even step offset within an action. Long jump uses 4 for ascent, 6 for the apex and 8 for descent. Shooting uses 0, 2 and 4. | `04:869D`, `04:88D3`, `04:8917`, `04:8920` |
| Chassis ID $14 | +$18 | 1 | Wait countdown. Failed projectile allocation spends one wait update, success spends sixty. Both then advance on the next step. | `04:88E4`, `04:88EA`, `04:8911`, `04:891A` |
| Chassis ID $14 | +$1A | 2 | Signed horizontal velocity in units of 1/256 pixel per update. The long jump starts at plus or minus 272. | `04:86C4`, `04:87BE`, `00:D936`, `00:D953` |
| Chassis ID $14 | +$1C | 2 | Signed upward velocity in units of 1/256 pixel per update, initially 1940 on the long jump. Without collision, a constant selector 0, 1 or 2 makes the first negative result occur on rise update 31, 61 or 16 respectively. | `04:86C9`, `04:8762`, `04:8780`, `04:87B4` |
| Chassis ID $14 | +$1E | 1 | Vertical acceleration magnitude, refreshed per combat dispatch. Global modes 0, 1, 2 select 64, 32, 128 in 1/256 pixel per update squared. | `04:85CC`, `04:85CF`, `04:87AF`, `00:D91D`, `00:D93E` |
| Chassis ID $14 | +$1F | 1 | Horizontal acceleration magnitude. Cleared at apex entry and latched from +$1E upon leaving the long-jump pause. It remains independent of later +$1E updates. | `04:878C`, `04:87C4`, `00:D92B`, `00:D94C` |
| Chassis ID $14 | +$39 | 1 | Local action flags. Combat tests for exact value 3, then clears bit 1 after applying the state change. | `04:85D6`, `04:85DA`, `04:85E4`, `04:88D1` |
| Stage 1 field record at $06:E9D9 plus nine times subtype | +$00 | 1 | Mode offset. The eight stage placements use parameters 0 through 3. Parameter 3 is the row at $06:E9F4, which selects alternating mode 4. | `29:D00C`, `29:D00F`, `29:D012`, `29:D02F` |
| Stage 1 field record | +$01 | 8 | Four little-endian pixel words, left, right, top and bottom. The second encounter row gives 3872, 4064, 1824, 2016. The emitter lifetime test adds 192 pixels to each horizontal side only. | `29:D276`, `29:D27E`, `29:D286`, `29:D28B`, `29:D2AB`, `29:D2B0` |
| Alternating field slot | +$03 | 1 | Even phase offset. Values 0, 2, 4 and 6 choose neutral, upward, neutral and downward. A transition updates phase and duration without directly writing the new global mode. | `29:D06A`, `29:D082`, `29:D097` |
| Alternating field slot | +$1A | 2 | Countdown initialized to ten. The four duration words at $06:E9FD are 600, 300, 600 and 300. On expiration the transition path replaces the usual phase callback. | `29:CFF7`, `29:D064`, `29:D068`, `29:D09B`, `29:D09E` |
| WRAM | $1F53 | 1 | Global field selector in this stage context. It is set before the player's narrower X test and cleared on the neutral or retirement path. Other stage controllers reuse the address. | `29:D020`, `29:D0AD`, `29:D154`, `29:D1F5`, `04:85C9`, `04:CD76` |
| WRAM | $09F6 | 1 | Player acceleration byte. Outside the narrow field interval, a player still within the owner margin receives 64 even if the global selector is 1 or 2. | `29:D2BA`, `29:D2C3` |
| ROM | $06:C3CF | 3 | Chassis gravity magnitudes for the three observed selectors. The load has no guard for other indices. | `04:85C9`, `04:85CC` |
| Projectile ID $06 | +$0B | 1 | Copied facing bit 6 selects positive X when set and negative X when clear. | `04:88F8`, `04:CD2A`, `04:CD31` |
| Projectile ID $06 | +$1A | 2 | Signed horizontal velocity, initially plus or minus $0380. Rebound reverses and arithmetically halves the word once. | `04:CD31`, `04:CDE3`, `04:CDE5`, `04:CDEA` |
| Projectile ID $06 | +$1C | 2 | Initial upward velocity -48. First downward displacement in 1/256 pixel units is 48 in mode 0, 32 in mode 1 or 64 in mode 2. | `04:CD36`, `04:CD7F`, `04:CD85`, `04:CD8B`, `00:D9CA` |
| Projectile ID $06 | +$1E | 1 | Acceleration magnitude 16 in flight, applied only in the two nonzero field modes identified here. Rebound always uses 64. | `04:CD70`, `04:CDD9`, `04:CDF2` |
| Projectile ID $06 | +$20 | 2 | Collision record pointer in bank $06. The same draw supplies a pose selector after dividing the even pointer offset by two. | `04:CD58`, `04:CD5D`, `04:CD60`, `04:CD65`, `04:CD67` |
| Projectile ID $06 | +$01 | 2 | Primary state followed by rebound step. A $3B material or player response selects state 4, step 0. Velocity reversal begins on the following dispatch. | `04:CD74`, `04:CD9B`, `04:CDA1`, `04:CDB3`, `04:CDB5`, `04:CDF0` |
| Projectile ID $06 | +$27 | 1 | Four initial HP. The lethal path tests the low seven bits after a weapon response and bypasses the rebound state. | `04:CD44`, `04:CDA9`, `04:CDAD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CED5` | `5A D1` | `00` | `00:D15A` | `00:CED4` | Ordinary projectile pass. |
| `00:CEEF` | `C1 D1` | `00` | `00:D1C1` | `00:CEEE` | Ordinary enemy pass. |
| `00:CF3A` | `08 D0` | `00` | `00:D008` | `00:CF39` | Ordinary small-object pass. |
| `00:D1CE` | `11 D2` | `00` | `00:D211` | `00:D1CD` | Type 3 dispatcher. |
| `00:D167` | `AA D1` | `00` | `00:D1AA` | `00:D166` | Projectile dispatcher. |
| `00:FBB2` | `B8 FC` | `00` | `00:FCB8` | `00:D225` | Type 3 ID $12, table offset $24. |
| `00:FCB9` | `1A C3 01` | encoded | `01:C31A` | `00:FCB8` | Parent update. |
| `01:C35B` | `61 C3` | `01` | `01:C361` | `01:C320` | Opening. |
| `01:C35D` | `75 C4` | `01` | `01:C475` | `01:C320` | Active action dispatcher. |
| `01:C35F` | `81 C9` | `01` | `01:C981` | `01:C320` | Defeat entry. |
| `01:C366` | `6C C3` | `01` | `01:C36C` | `01:C363` | Opening setup. |
| `01:C368` | `95 C3` | `01` | `01:C395` | `01:C363` | Player threshold. |
| `01:C36A` | `DF C3` | `01` | `01:C3DF` | `01:C363` | Scroll equality. |
| `01:C375` | `E5 DA 00` | encoded | `00:DAE5` | `01:C374` | First room enemy allocation. |
| `01:C643` | `E5 DA 00` | encoded | `00:DAE5` | `01:C642` | Second room enemy allocation. |
| `01:C487` | `F2 C5` | `01` | `01:C5F2` | `01:C477` | Body action 8. |
| `01:C5FB` | `38 C6` | `01` | `01:C638` | `01:C5F4` | Delayed allocation step. |
| `00:FBB6` | `C2 FC` | `00` | `00:FCC2` | `00:D225` | Type 3 ID $14, table offset $28. |
| `00:FCC3` | `32 83 04` | encoded | `04:8332` | `00:FCC2` | Chassis update. |
| `04:8338` | `40 83` | `04` | `04:8340` | `04:8334` | Subtype 0. |
| `04:833A` | `40 83` | `04` | `04:8340` | `04:8334` | Subtype 2. |
| `04:8345` | `4B 83` | `04` | `04:834B` | `04:8342` | Initialize chassis. |
| `04:8347` | `EA 84` | `04` | `04:84EA` | `04:8342` | Update active chassis. |
| `04:8514` | `C9 85` | `04` | `04:85C9` | `04:84EC` | Combat activity at offset 6. |
| `04:85FD` | `9D 86` | `04` | `04:869D` | `04:85D3` | Long jump at offset 6. |
| `04:8603` | `CF 88` | `04` | `04:88CF` | `04:85D3` | Shoot at offset 12. |
| `04:86A2` | `B2 86` | `04` | `04:86B2` | `04:869F` | Prepare jump. |
| `04:86A6` | `5D 87` | `04` | `04:875D` | `04:869F` | Rise. |
| `04:86A8` | `93 87` | `04` | `04:8793` | `04:869F` | Apex wait. |
| `04:86AA` | `CB 87` | `04` | `04:87CB` | `04:869F` | Descent. |
| `04:8763` | `8D D9 00` | encoded | `00:D98D` | `04:8762` | Apply gravity before movement. |
| `04:87D9` | `19 D9 00` | encoded | `00:D919` | `04:87D8` | Left descent. |
| `04:87DF` | `3A D9 00` | encoded | `00:D93A` | `04:87DE` | Right descent. |
| `04:88D8` | `DE 88` | `04` | `04:88DE` | `04:88D5` | Fire. |
| `04:88DA` | `1A 89` | `04` | `04:891A` | `04:88D5` | Wait. |
| `04:88DC` | `48 89` | `04` | `04:8948` | `04:88D5` | Next action. |
| `04:88E7` | `1C DB 00` | encoded | `00:DB1C` | `04:88E6` | Acquire a shot slot. |
| `00:FA43` | `B6 FA` | `00` | `00:FAB6` | `00:D1BE` | Projectile ID 6. |
| `00:FAB7` | `09 CD 04` | encoded | `04:CD09` | `00:FAB6` | Projectile update. |
| `04:CD0F` | `15 CD` | `04` | `04:CD15` | `04:CD0B` | Initialization. |
| `04:CD11` | `76 CD` | `04` | `04:CD76` | `04:CD0B` | Flight. |
| `04:CD13` | `CB CD` | `04` | `04:CDCB` | `04:CD0B` | Rebound. |
| `04:CDD1` | `D5 CD` | `04` | `04:CDD5` | `04:CDCD` | Reverse and halve X. |
| `04:CDD3` | `F2 CD` | `04` | `04:CDF2` | `04:CDCD` | Fixed-gravity rebound. |
| `06:DE5C` | `64 DE` | `06` | `06:DE64` | `04:CD5D` | Collision pointer for random choice 0. |
| `06:DE5E` | `6E DE` | `06` | `06:DE6E` | `04:CD5D` | Collision pointer for random choice 1. |
| `06:DE60` | `6E DE` | `06` | `06:DE6E` | `04:CD5D` | Collision pointer for random choice 2. |
| `06:DE62` | `78 DE` | `06` | `06:DE78` | `04:CD5D` | Collision pointer for random choice 3. |
| `04:CD80` | `AF D9 00` | encoded | `00:D9AF` | `04:CD7F` | Flight without acceleration. |
| `04:CD86` | `A0 D9 00` | encoded | `00:D9A0` | `04:CD85` | Upward field. |
| `04:CD8C` | `8D D9 00` | encoded | `00:D98D` | `04:CD8B` | Downward field. |
| `04:CDF3` | `8D D9 00` | encoded | `00:D98D` | `04:CDF2` | Fixed-gravity rebound. |
| `00:F689` | `5E F7` | `00` | `00:F75E` | `00:D01C` | Small object ID $1B, table offset $36. |
| `00:F75F` | `DD CF 29` | encoded | `29:CFDD` | `00:F75E` | Magnetic field owner. |
| `29:CFE2` | `E6 CF` | `29` | `29:CFE6` | `29:CFDF` | Ownership test. |
| `29:CFE4` | `1B D0` | `29` | `29:D01B` | `29:CFDF` | Field update. |
| `29:CFE7` | `B4 DE 08` | encoded | `08:DEB4` | `29:CFE6` | Count same-ID peers. |
| `29:D01C` | `5A D2` | `29` | `29:D25A` | `29:D01B` | Outer region check. |
| `29:D036` | `60 D0` | `29` | `29:D060` | `29:D02F` | Alternating pattern. |
| `29:D0A3` | `F5 D1` | `29` | `29:D1F5` | `29:D06C` | Writer at phase offset 0. |
| `29:D0A5` | `AB D0` | `29` | `29:D0AB` | `29:D06C` | Writer at phase offset 2. |
| `29:D0A7` | `F5 D1` | `29` | `29:D1F5` | `29:D06C` | Writer at phase offset 4. |
| `29:D0A9` | `52 D1` | `29` | `29:D152` | `29:D06C` | Writer at phase offset 6. |
| `29:D0B6` | `98 D2` | `29` | `29:D298` | `29:D0B5` | Upward player gravity test. |
| `29:D15D` | `98 D2` | `29` | `29:D298` | `29:D15C` | Downward player gravity test. |
| `29:D095` | `00 D2` | `29` | `29:D200` | `29:D094` | Prepare companions on an active phase transition. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CECA

Select projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CECA   8   8   LDA $1F26
00:CECD   8   8   BEQ $00:CED4      ; Zero $1F26 selects ordinary shots.
00:CECF   8   8   JSR $D17C         ; Run restricted shots otherwise.
00:CED2   8   8   BRA $00:CED7      ; Rejoin at the next pool.
```

### 00:CED4

Run ordinary shots first.

```asm
; Source    M   X   Instruction       Interpretation
00:CED4   8   8   JSR $D15A         ; The $1318 pool runs before the chassis can allocate another shot.
```

### 00:CEE4

Choose enemy pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CEE4   8   8   LDA $1F27
00:CEE7   8   8   BEQ $00:CEEE      ; Zero $1F27 selects ordinary enemies.
00:CEE9   8   8   JSR $D1E3         ; Otherwise run restricted enemies.
00:CEEC   8   8   BRA $00:CEF1      ; Rejoin after their pass.
```

### 00:CEEE

Update the body and chassis pool.

```asm
; Source    M   X   Instruction       Interpretation
00:CEEE   8   8   JSR $D1C1         ; This pass precedes the field controller.
```

### 00:CF2F

Select the small object pass.

```asm
; Source    M   X   Instruction       Interpretation
00:CF2F   8   8   LDX $1F29
00:CF32   8   8   BEQ $00:CF39      ; Zero $1F29 allows ordinary field updates.
00:CF34   8   8   JSR $D02D         ; Run restricted objects otherwise.
00:CF37   8   8   BRA $00:CF3C      ; Skip the ordinary pass.
```

### 00:CF39

Run field owners after both consumers.

```asm
; Source    M   X   Instruction       Interpretation
00:CF39   8   8   JSR $D008         ; Type 1 ID $1B can now change $1F53.
```

### 00:D1C1

Visit fifteen 64-byte enemy slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
00:D1C1   8   8   REP #$20
00:D1C3  16   8   LDA #$0D18
00:D1C6  16   8   TCD               ; Bind D to the slot starting at $0D18.
00:D1C7  16   8   SEP #$30
00:D1C9   8   8   LDA $00
00:D1CB   8   8   BEQ $00:D1D0      ; Skip free entries.
00:D1CD   8   8   JSR $D211         ; Dispatch active enemies.
00:D1D0   8   8   LDA $1F27
00:D1D3   8   8   BNE $00:D1FE      ; Switch path if the hold became active.
00:D1D5   8   8   REP #$21
00:D1D7  16   8   TDC
00:D1D8  16   8   ADC #$0040        ; Advance 64 bytes.
00:D1DB  16   8   CMP #$10D8
00:D1DE  16   8   BCC $00:D1C6      ; Continue below $10D8.
00:D1E0  16   8   SEP #$30
00:D1E2   8   8   RTS
```

### 00:D211

Resolve body and chassis by ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D211   8   8   REP #$20
00:D213  16   8   LDA $05
00:D215  16   8   STA $22           ; Remember previous integer X.
00:D217  16   8   LDA $08
00:D219  16   8   STA $24           ; Remember previous integer Y.
00:D21B  16   8   SEP #$20
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear the prior admission bit.
00:D221   8   8   LDA $0A
00:D223   8   8   ASL A             ; Double the ID for word entries.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Index the $FB8E table in the program bank.
```

### 00:FCB8

Enter the parent.

```asm
; Source    M   X   Instruction       Interpretation
00:FCB8   8   8   JSL $01C31A       ; Type 3 ID $12.
00:FCBC   8   8   RTS
```

### 01:C31A

Run the parent state, then gate damage and display.

```asm
; Source    M   X   Instruction       Interpretation
01:C31A   8   8   LDA $35
01:C31C   8   8   TSB $11           ; Merge saved attribute bits.
01:C31E   8   8   LDX $01
01:C320   8   8   JSR ($C35B,X)     ; Use the even primary state.
01:C323   8   8   LDA $01
01:C325   8   8   CMP #$04
01:C327   8   8   BEQ $01:C347      ; State 4 bypasses ordinary combat.
01:C329   8   8   LDA $33
01:C32B   8   8   BNE $01:C347      ; Nonzero +$33 also skips the checks.
01:C32D   8   8   JSL $08D79A       ; Check weapon interaction.
01:C331   8   8   BEQ $01:C343
01:C333   8   8   LDA #$0E
01:C335   8   8   TRB $11           ; Remove attribute bits 1 to 3 on a response.
01:C337   8   8   LDA $27
01:C339   8   8   AND #$7F
01:C33B   8   8   BNE $01:C343      ; Test the low seven HP bits.
01:C33D   8   8   LDA #$04
01:C33F   8   8   STA $01           ; Enter defeat.
01:C341   8   8   STZ $02           ; Reset the secondary state.
01:C343   8   8   JSL $08D752       ; Check player contact.
01:C347   8   8   LDA $2C
01:C349   8   8   BEQ $01:C352
01:C34B   8   8   LDA $09CC
01:C34E   8   8   AND #$01
01:C350   8   8   BNE $01:C35A      ; Suppress queueing on odd flash updates.
01:C352   8   8   LDA $01
01:C354   8   8   BEQ $01:C35A      ; An unactivated parent skips queueing.
01:C356   8   8   JML $00D859       ; Tail-call the admission service.
```

### 01:C35A

Return without queueing.

```asm
; Source    M   X   Instruction       Interpretation
01:C35A   8   8   RTL               ; Return to the veneer.
```

### 01:C361

Dispatch the opening state.

```asm
; Source    M   X   Instruction       Interpretation
01:C361   8   8   LDX $02
01:C363   8   8   JMP ($C366,X)     ; Use offsets 0, 2 and 4.
```

### 01:C36C

Select the early chassis route.

```asm
; Source    M   X   Instruction       Interpretation
01:C36C   8   8   LDA $0B
01:C36E   8   8   AND #$0F          ; Test the low parameter nibble.
01:C370   8   8   BNE $01:C38F      ; A nonzero value postpones allocation.
01:C372   8   8   REP #$10          ; Widen X for a slot address.
```

### 01:C374

Create the first room chassis and exchange pointers.

```asm
; Source    M   X   Instruction       Interpretation
01:C374   8  16   JSL $00DAE5       ; Probe the enemy pool.
01:C378   8  16   BNE $01:C374      ; On failure retry at the call immediately, with no intervening return.
01:C37A   8  16   INC $0000,X       ; Claim the slot.
01:C37D   8  16   LDA #$14
01:C37F   8  16   STA $000A,X       ; Set type 3 ID $14.
01:C382   8  16   STZ $000B,X       ; Use subtype zero.
01:C385   8  16   STX $3C           ; Store child address at parent +$3C.
01:C387   8  16   REP #$20
01:C389  16  16   TDC
01:C38A  16  16   STA $0033,X       ; Store parent D at child +$33.
01:C38D  16  16   SEP #$20
01:C38F   8  16   SEP #$10          ; Both entry paths now require X8. The nonzero subtype already has it.
01:C391   8   8   LDA #$02
01:C393   8   8   STA $02           ; Select the threshold test and fall through.
```

### 01:C395

Request the room lock once the player passes the threshold.

```asm
; Source    M   X   Instruction       Interpretation
01:C395   8   8   REP #$20
01:C397  16   8   LDA $05
01:C399  16   8   SEC
01:C39A  16   8   SBC #$0080        ; Threshold is marker X minus 128.
01:C39D  16   8   CMP $09DD
01:C3A0  16   8   BPL $01:C3DC      ; Equality still waits in the normal map range.
01:C3A2  16   8   LDA $1E70
01:C3A5  16   8   STA $7FCDB1       ; Save requested maximum X and then both Y bounds.
01:C3A9  16   8   LDA $1E78
01:C3AC  16   8   STA $7FCDB3
01:C3B0  16   8   LDA $1E7E
01:C3B3  16   8   STA $7FCDB5
01:C3B7  16   8   LDA $05
01:C3B9  16   8   SEC
01:C3BA  16   8   SBC #$00A0
01:C3BD  16   8   STA $1E6E         ; Request both X limits at marker X minus 160.
01:C3C0  16   8   STA $1E70
01:C3C3  16   8   LDA $08
01:C3C5  16   8   SEC
01:C3C6  16   8   SBC #$0060
01:C3C9  16   8   STA $1E78         ; Both Y limits use marker Y minus 96.
01:C3CC  16   8   STA $1E7E
01:C3CF  16   8   SEP #$20
01:C3D1   8   8   LDA #$04
01:C3D3   8   8   STA $02           ; Wait for camera alignment on a later dispatch.
01:C3D5   8   8   JSL $08DCDD       ; Enter the player hold service.
01:C3D9   8   8   INC $0A08         ; Increment the hold byte.
01:C3DC   8   8   SEP #$20          ; Both exits narrow A.
01:C3DE   8   8   RTS
```

### 01:C3DF

Require exact scroll X before selecting an encounter.

```asm
; Source    M   X   Instruction       Interpretation
01:C3DF   8   8   REP #$20
01:C3E1  16   8   LDA $05
01:C3E3  16   8   SEC
01:C3E4  16   8   SBC #$00A0
01:C3E7  16   8   CMP $1E5D         ; Compare the requested integer X with current scroll.
01:C3EA  16   8   SEP #$20
01:C3EC   8   8   BNE $01:C3DC      ; Any inequality returns via $C3DC.
01:C3EE   8   8   JSL $00DA22       ; Apply the common enemy defaults.
01:C3F2   8   8   LDA $11
01:C3F4   8   8   CLC
01:C3F5   8   8   ADC #$02
01:C3F7   8   8   STA $11
01:C3F9   8   8   AND #$0E
01:C3FB   8   8   STA $35           ; Save the attribute subset.
01:C3FD   8   8   LDA #$24
01:C3FF   8   8   STA $27           ; Initialize HP to 36.
01:C401   8   8   LDA #$02
01:C403   8   8   STA $26           ; Store contact strength 2.
01:C405   8   8   LDA #$00
01:C407   8   8   STA $12
01:C409   8   8   LDA #$30
01:C40B   8   8   STA $1E
01:C40D   8   8   STZ $2F
01:C40F   8   8   STZ $2C
01:C411   8   8   REP #$20
01:C413  16   8   STZ $36           ; Clear both bytes of the delay.
01:C415  16   8   LDA #$C320
01:C418  16   8   STA $20           ; Bind the body collision record.
01:C41A  16   8   SEP #$20
01:C41C   8   8   LDA #$18
01:C41E   8   8   JSL $08C690       ; Initialize the selected action.
01:C422   8   8   LDA $0B
01:C424   8   8   AND #$40
01:C426   8   8   TSB $11
01:C428   8   8   LDA $0B
01:C42A   8   8   AND #$0F
01:C42C   8   8   BNE $01:C440      ; Nonzero low nibble selects the second entry.
01:C42E   8   8   LDA #$0C
01:C430   8   8   STA $02           ; Zero starts assembly state $0C.
01:C432   8   8   STZ $03
01:C434   8   8   STZ $39
01:C436   8   8   STZ $3B
01:C438   8   8   LDA #$04
01:C43A   8   8   STA $3A
01:C43C   8   8   SEP #$20
01:C43E   8   8   BRA $01:C473      ; Enter the active dispatcher.
```

### 01:C440

Offset the second parent before creating its chassis.

```asm
; Source    M   X   Instruction       Interpretation
01:C440   8   8   REP #$20
01:C442  16   8   SEP #$10
01:C444  16   8   LDA $05
01:C446  16   8   CLC
01:C447  16   8   ADC #$0020
01:C44A  16   8   STA $05           ; Add 32 to parent X.
01:C44C  16   8   LDA $08
01:C44E  16   8   CLC
01:C44F  16   8   ADC #$0090
01:C452  16   8   STA $08           ; Add 144 to Y, producing (4032,2032).
01:C454  16   8   STZ $1A           ; Clear both velocity words.
01:C456  16   8   STZ $1C
01:C458  16   8   SEP #$20
01:C45A   8   8   JSL $08DD02       ; Release player control.
01:C45E   8   8   STZ $0A08         ; Clear the hold byte.
01:C461   8   8   LDA #$08
01:C463   8   8   STA $02           ; Set state 8.
01:C465   8   8   LDA #$04
01:C467   8   8   STA $03           ; Select step 4.
01:C469   8   8   STZ $39
01:C46B   8   8   STZ $3B
01:C46D   8   8   INC $36           ; Increment the cleared delay to one.
01:C46F   8   8   LDA #$07
01:C471   8   8   STA $3A
```

### 01:C473

Dispatch the selected active action.

```asm
; Source    M   X   Instruction       Interpretation
01:C473   8   8   SEP #$30
01:C475   8   8   LDX $02
01:C477   8   8   JSR ($C47F,X)     ; State 8 enters $C5F2 on the same call.
01:C47A   8   8   JSL $08C673       ; Advance the action after its handler.
01:C47E   8   8   RTS
```

### 01:C5F2

Dispatch the second opening step.

```asm
; Source    M   X   Instruction       Interpretation
01:C5F2   8   8   LDX $03
01:C5F4   8   8   JMP ($C5F7,X)     ; Step 4 selects the allocation delay.
```

### 01:C638

Allocate the second chassis when the delay reaches zero.

```asm
; Source    M   X   Instruction       Interpretation
01:C638   8   8   REP #$20
01:C63A  16   8   DEC $36           ; Decrement a word. A delay of one expires immediately.
01:C63C  16   8   SEP #$20
01:C63E   8   8   BNE $01:C665      ; Return if still waiting.
01:C640   8   8   REP #$10
01:C642   8  16   JSL $00DAE5       ; Request a 64-byte enemy slot.
01:C646   8  16   BNE $01:C642      ; Repeat the same request on failure.
01:C648   8  16   INC $0000,X
01:C64B   8  16   LDA #$14
01:C64D   8  16   STA $000A,X       ; Set ID $14.
01:C650   8  16   LDA #$02
01:C652   8  16   STA $000B,X       ; Use subtype 2.
01:C655   8  16   STX $3C           ; Save the child address.
01:C657   8  16   REP #$20
01:C659  16  16   TDC
01:C65A  16  16   STA $0033,X       ; Write the parent address into the child.
01:C65D  16  16   SEP #$30
01:C65F   8   8   LDA #$06
01:C661   8   8   STA $03           ; Advance to the following step.
01:C663   8   8   STZ $39           ; Reset the attachment substate.
01:C665   8   8   RTS
```

### 00:FCC2

Enter the linked chassis.

```asm
; Source    M   X   Instruction       Interpretation
00:FCC2   8   8   JSL $048332       ; Type 3 ID $14.
00:FCC6   8   8   RTS
```

### 04:8332

Select a chassis subtype.

```asm
; Source    M   X   Instruction       Interpretation
04:8332   8   8   LDX $0B
04:8334   8   8   JSR ($8338,X)     ; The subtype itself is a byte offset. Values 0 and 2 share $8340.
04:8337   8   8   RTL
```

### 04:8340

Select a chassis state.

```asm
; Source    M   X   Instruction       Interpretation
04:8340   8   8   LDX $01
04:8342   8   8   JMP ($8345,X)     ; Use the chassis primary state.
```

### 04:834B

Seed the chassis from its parent.

```asm
; Source    M   X   Instruction       Interpretation
04:834B   8   8   JSL $00DA22       ; The common initializer sets state 2.
04:834F   8   8   LDA $11
04:8351   8   8   AND #$0E
04:8353   8   8   STA $0C
04:8355   8   8   STZ $2F
04:8357   8   8   STZ $02           ; Reset the secondary state and action.
04:8359   8   8   STZ $03
04:835B   8   8   STZ $39           ; Clear local flags.
04:835D   8   8   LDA #$02
04:835F   8   8   STA $37
04:8361   8   8   STA $38
04:8363   8   8   REP #$10
04:8365   8  16   LDX #$C3BB
04:8368   8  16   STX $20           ; Bind the chassis collision pointer.
04:836A   8  16   STZ $0E
04:836C   8  16   LDX $33           ; Read the parent address.
04:836E   8  16   LDA $0011,X
04:8371   8  16   AND #$40
04:8373   8  16   TSB $11           ; Copy its facing bit.
04:8375   8  16   REP #$21
04:8377  16  16   LDA $0005,X
04:837A  16  16   STA $05           ; Copy the integer X word.
04:837C  16  16   LDA $0008,X
04:837F  16  16   STA $08           ; Copy integer Y.
04:8381  16  16   LDA $0B
04:8383  16  16   AND #$00FF
04:8386  16  16   BNE $04:83A2      ; Nonzero subtype keeps these coordinates and facing.
04:8388  16  16   LDA $0005,X
04:838B  16  16   CLC
04:838C  16  16   ADC #$002E
04:838F  16  16   STA $05           ; Subtype zero adds 46 to X.
04:8391  16  16   LDA $0008,X
04:8394  16  16   CLC
04:8395  16  16   ADC #$005C
04:8398  16  16   STA $08           ; Add 92 to Y.
04:839A  16  16   SEP #$20
04:839C   8  16   LDA #$40
04:839E   8  16   TRB $11           ; Clear the facing bit.
```

### 04:84EA

Run chassis logic before storing the latest position sample.

```asm
; Source    M   X   Instruction       Interpretation
04:84EA   8   8   LDX $02
04:84EC   8   8   JSR ($850E,X)     ; Secondary state 6 runs combat.
04:84EF   8   8   LDA $7FCD90
04:84F3   8   8   CLC
04:84F4   8   8   ADC #$04
04:84F6   8   8   AND #$0F          ; Wrap the position cursor after four word pairs.
04:84F8   8   8   STA $7FCD90       ; Publish the new cursor.
04:84FC   8   8   TAX
04:84FD   8   8   REP #$20
04:84FF  16   8   LDA $05
04:8501  16   8   STA $7FCD91,X     ; Store the latest integer X.
04:8505  16   8   LDA $08
04:8507  16   8   STA $7FCD93,X     ; Store Y in the same pair.
04:850B  16   8   SEP #$20
04:850D   8   8   RTS
```

### 04:85C9

Load acceleration every combat update.

```asm
; Source    M   X   Instruction       Interpretation
04:85C9   8   8   LDX $1F53         ; Read the global mode, with no local position comparison.
04:85CC   8   8   LDA $C3CF,X       ; Use it directly as a byte index into bank $06.
04:85CF   8   8   STA $1E           ; Refresh vertical acceleration at +$1E.
04:85D1   8   8   LDX $03
04:85D3   8   8   JSR ($85F7,X)     ; Run the current action before updating the parent.
04:85D6   8   8   LDA $39
04:85D8   8   8   CMP #$03
04:85DA   8   8   BNE $04:85E2      ; Only exact flag value 3 selects the following state.
04:85DC   8   8   LDA #$04
04:85DE   8   8   STA $01           ; Select state 4.
04:85E0   8   8   STZ $02
04:85E2   8   8   LDA #$02
04:85E4   8   8   TRB $39           ; Consume bit 1 of the local flags.
04:85E6   8   8   REP #$30
04:85E8  16  16   LDX $33           ; Fetch the parent slot.
04:85EA  16  16   LDA $05
04:85EC  16  16   STA $0005,X       ; Overwrite only the integer parent X.
04:85EF  16  16   LDA $08
04:85F1  16  16   STA $0008,X       ; Copy integer Y, preserving parent fractions.
04:85F4  16  16   SEP #$30
04:85F6   8   8   RTS
```

### 00:D008

Walk the 40 small-object records.

```asm
; Source    M   X   Instruction       Interpretation
00:D008   8   8   REP #$20
00:D00A  16   8   LDA #$1818
00:D00D  16   8   TCD               ; Bind D from $1818 upward.
00:D00E  16   8   SEP #$30
00:D010   8   8   LDA $00
00:D012   8   8   BEQ $00:D01F      ; Ignore inactive slots.
00:D014   8   8   LDA #$80
00:D016   8   8   TRB $0E           ; Clear the previous admission bit.
00:D018   8   8   LDA $0A
00:D01A   8   8   ASL A             ; Double the ID.
00:D01B   8   8   TAX
00:D01C   8   8   JSR ($F653,X)     ; Select the small-object veneer.
00:D01F   8   8   REP #$21
00:D021  16   8   TDC
00:D022  16   8   ADC #$0020        ; Step by 32 bytes.
00:D025  16   8   CMP #$1D18
00:D028  16   8   BCC $00:D00D      ; Continue below $1D18.
00:D02A  16   8   SEP #$30
00:D02C   8   8   RTS
```

### 00:F75E

Reach the stage field controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F75E   8   8   JSL $29CFDD       ; Type 1 ID $1B.
00:F762   8   8   RTS
```

### 29:CFDD

Dispatch the field owner.

```asm
; Source    M   X   Instruction       Interpretation
29:CFDD   8   8   LDX $01
29:CFDF   8   8   JMP ($CFE2,X)     ; Substate zero tests ownership. Offset 2 updates an existing field.
```

### 29:CFE6

Reject a second field owner.

```asm
; Source    M   X   Instruction       Interpretation
29:CFE6   8   8   JSL $08DEB4       ; Count other active small slots with this ID.
29:CFEA   8   8   CPY #$00
29:CFEC   8   8   BEQ $29:CFF2      ; No peers allows initialization.
29:CFEE   8   8   JML $00DB4B       ; Otherwise clear the linked record.
```

### 08:DEB4

Count matching slots while excluding the caller.

```asm
; Source    M   X   Instruction       Interpretation
08:DEB4   8   8   REP #$30
08:DEB6  16  16   LDY #$0000        ; Y counts result bytes.
08:DEB9  16  16   LDX #$1818
08:DEBC  16  16   LDA $0000,X
08:DEBF  16  16   BEQ $08:DEDB      ; Skip a zero header.
08:DEC1  16  16   SEP #$20
08:DEC3   8  16   LDA $000A,X
08:DEC6   8  16   CMP $0A           ; Compare the small-object IDs.
08:DEC8   8  16   REP #$20
08:DECA  16  16   BNE $08:DEDB      ; Skip a different ID.
08:DECC  16  16   TXA
08:DECD  16  16   STA $0000,Y       ; Stage the matching address.
08:DED0  16  16   TDC
08:DED1  16  16   STA $002C
08:DED4  16  16   CPX $002C
08:DED7  16  16   BEQ $08:DEDB      ; The current D does not advance the result count.
08:DED9  16  16   INY               ; Two bytes per peer.
08:DEDA  16  16   INY
08:DEDB  16  16   TXA
08:DEDC  16  16   CLC
08:DEDD  16  16   ADC #$0020        ; Next 32-byte slot.
08:DEE0  16  16   TAX
08:DEE1  16  16   CMP #$1D18
08:DEE4  16  16   BCC $08:DEBC      ; Stop at the end of the shared pool.
08:DEE6  16  16   SEP #$30          ; Restore byte widths.
08:DEE8   8   8   RTL
```

### 29:CFF2

Prepare a field from its placement parameter.

```asm
; Source    M   X   Instruction       Interpretation
29:CFF2   8   8   REP #$20
29:CFF4  16   8   LDA #$000A
29:CFF7  16   8   STA $1A           ; Initial phase timer is ten.
29:CFF9  16   8   STZ $1C           ; Clear the two child links.
29:CFFB  16   8   STZ $14
29:CFFD  16   8   SEP #$20
29:CFFF   8   8   LDA #$01
29:D001   8   8   STA $11           ; Seed the emission clock at one.
29:D003   8   8   LDA $0B
29:D005   8   8   STA $1F54         ; Cache the parameter in $1F54.
29:D008   8   8   ASL A
29:D009   8   8   ASL A
29:D00A   8   8   ASL A
29:D00B   8   8   CLC
29:D00C   8   8   ADC $0B           ; Compute nine times the parameter.
29:D00E   8   8   TAX
29:D00F   8   8   LDA $E9D9,X       ; Read the mode at the start of the selected nine-byte row.
29:D012   8   8   STA $02           ; Use that mode as a secondary dispatch offset.
29:D014   8   8   STZ $03           ; Begin at phase zero.
29:D016   8   8   LDA #$02
29:D018   8   8   STA $01           ; Select active updates.
29:D01A   8   8   RTL
```

### 29:D01B

Release the global mode when the player leaves the outer bounds.

```asm
; Source    M   X   Instruction       Interpretation
29:D01B   8   8   JSR $D25A         ; Carry reports outside.
29:D01E   8   8   BCC $29:D02D      ; Retain an in-range owner.
29:D020   8   8   STZ $1F53         ; Clear the global selector.
29:D023   8   8   JSR $D2F1         ; Release linked actors.
29:D026   8   8   JSR $D2DA         ; Run the restoration helper.
29:D029   8   8   JML $00DB4B       ; Rearm the placement.
```

### 29:D02D

Select the field pattern.

```asm
; Source    M   X   Instruction       Interpretation
29:D02D   8   8   LDX $02
29:D02F   8   8   JMP ($D032,X)     ; Parameter 3 supplies mode 4, the alternating path.
```

### 29:D25A

Keep the field within a horizontally extended player region.

```asm
; Source    M   X   Instruction       Interpretation
29:D25A   8   8   PHP               ; Save caller status.
29:D25B   8   8   SEP #$20
29:D25D   8   8   REP #$10
29:D25F   8  16   LDA #$00
29:D261   8  16   XBA               ; Prepare a zero high byte for the index.
29:D262   8  16   LDA $0B
29:D264   8  16   AND #$FF
29:D266   8  16   ASL A
29:D267   8  16   ASL A
29:D268   8  16   ASL A
29:D269   8  16   CLC
29:D26A   8  16   ADC $0B           ; Form nine times the parameter.
29:D26C   8  16   TAY
29:D26D   8  16   REP #$20
29:D26F  16  16   LDA $09DD
29:D272  16  16   CLC
29:D273  16  16   ADC #$00C0        ; Bias player X by 192 pixels.
29:D276  16  16   CMP $E9DA,Y
29:D279  16  16   BCC $29:D295      ; Reject below the left threshold.
29:D27B  16  16   SBC #$0180        ; The accepted comparison supplies carry. Subtract 384 to test player X minus 192.
29:D27E  16  16   CMP $E9DC,Y
29:D281  16  16   BCS $29:D295      ; Reject at or beyond the right threshold.
29:D283  16  16   LDA $09E0
29:D286  16  16   CMP $E9DE,Y
29:D289  16  16   BCC $29:D295      ; Reject below the minimum Y coordinate.
29:D28B  16  16   CMP $E9E0,Y
29:D28E  16  16   BCS $29:D295      ; The upper numeric Y bound is exclusive.
29:D290  16  16   SEP #$20
29:D292   8  16   PLP               ; Restore the original widths.
```

### 29:D293

Keep the owner.

```asm
; Source    M   X   Instruction       Interpretation
29:D293   8   8   CLC               ; Clear carry for a retained field.
29:D294   8   8   RTS
```

### 29:D295

Restore status on rejection.

```asm
; Source    M   X   Instruction       Interpretation
29:D295  16  16   PLP               ; Recover the caller's byte widths.
```

### 29:D296

Reject the owner.

```asm
; Source    M   X   Instruction       Interpretation
29:D296   8   8   SEC               ; Set carry to request retirement.
29:D297   8   8   RTS
```

### 29:D060

Dispatch the active alternating phase.

```asm
; Source    M   X   Instruction       Interpretation
29:D060   8   8   SEP #$10
29:D062   8   8   REP #$20
29:D064  16   8   DEC $1A           ; Decrement the 16-bit timer.
29:D066  16   8   SEP #$20
29:D068   8   8   BEQ $29:D070      ; At zero switch phases instead of invoking their normal writer.
29:D06A   8   8   LDX $03
29:D06C   8   8   JSR ($D0A3,X)     ; Byte offsets 0, 2, 4 and 6 select neutral, up, neutral and down.
29:D06F   8   8   RTL
```

### 29:D070

Advance the phase without calling the new writer yet.

```asm
; Source    M   X   Instruction       Interpretation
29:D070   8   8   JSR $D2F1         ; Clear previous child links.
29:D073   8   8   JSR $D2DA         ; Run the restoration helper.
29:D076   8   8   SEP #$30
29:D078   8   8   LDA $03
29:D07A   8   8   INC A
29:D07B   8   8   INC A
29:D07C   8   8   CMP #$08
29:D07E   8   8   BCC $29:D082      ; Keep offsets below 8.
29:D080   8   8   LDA #$00
29:D082   8   8   STA $03           ; Store the wrapped phase.
29:D084   8   8   CMP #$02
29:D086   8   8   BEQ $29:D08E      ; Offset 2 prepares the upward change.
29:D088   8   8   CMP #$06
29:D08A   8   8   BEQ $29:D092      ; Offset 6 prepares the downward change.
29:D08C   8   8   BRA $29:D097      ; Neutral phases skip the allocation call.
```

### 29:D08E

Choose the upward companion.

```asm
; Source    M   X   Instruction       Interpretation
29:D08E   8   8   LDA #$1C
29:D090   8   8   BRA $29:D094      ; Pass the selected subtype to $D200.
```

### 29:D092

Prepare companions for a non-neutral phase.

```asm
; Source    M   X   Instruction       Interpretation
29:D092   8   8   LDA #$1D          ; Select the downward subtype.
29:D094   8   8   JSR $D200         ; Attempt the two companion allocations. Success restores X8, failure can retain X16.
```

### 29:D097

Install the next phase duration.

```asm
; Source    M   X   Instruction       Interpretation
29:D097   8   8   LDX $03           ; The normal path reads the phase byte. If allocation failed with X16, this load also reads +$04.
29:D099   8   8   REP #$20
29:D09B  16   8   LDA $E9FD,X       ; Fetch a little-endian duration from bank $06.
29:D09E  16   8   STA $1A           ; The next dispatch decrements this word.
29:D0A0  16   8   SEP #$20
29:D0A2   8   8   RTL               ; No new mode has been published in this transition path.
```

### 29:D200

Attempt a companion in the small-object pool.

```asm
; Source    M   X   Instruction       Interpretation
29:D200   8   8   SEP #$20
29:D202   8   8   REP #$10          ; Widen the slot index.
29:D204   8  16   PHA
29:D205   8  16   JSL $00DA97       ; Allocate a small object.
29:D209   8  16   BEQ $29:D20D      ; Success continues with a word index.
29:D20B   8  16   PLA
29:D20C   8  16   RTS               ; Failure returns without narrowing X.
```

### 29:D20D

Link the first companion before requesting the second.

```asm
; Source    M   X   Instruction       Interpretation
29:D20D   8  16   STX $1C           ; Retain its slot offset.
29:D20F   8  16   INC $0000,X
29:D212   8  16   LDA #$33
29:D214   8  16   STA $000A,X       ; Set ID $33.
29:D217   8  16   PLA
29:D218   8  16   STA $000B,X       ; Use the chosen parameter.
29:D21B   8  16   STZ $0001,X
29:D21E   8  16   REP #$20
29:D220  16  16   STZ $0002,X
29:D223  16  16   LDA $05
29:D225  16  16   STA $0005,X       ; Copy integer X and Y.
29:D228  16  16   LDA $08
29:D22A  16  16   STA $0008,X
29:D22D  16  16   SEP #$20
29:D22F   8  16   JSL $00DAE5       ; Request an enemy slot.
29:D233   8  16   BEQ $29:D236      ; Success continues to setup.
29:D235   8  16   RTS               ; Failure also returns with X16.
```

### 29:D236

Complete the second companion.

```asm
; Source    M   X   Instruction       Interpretation
29:D236   8  16   STX $14           ; Store the enemy slot address.
29:D238   8  16   INC $0000,X
29:D23B   8  16   LDA #$02
29:D23D   8  16   STA $000A,X       ; Set ID 2.
29:D240   8  16   LDA #$07
29:D242   8  16   STA $000B,X       ; Set parameter 7.
29:D245   8  16   STZ $0001,X
29:D248   8  16   REP #$20
29:D24A  16  16   STZ $0002,X
29:D24D  16  16   LDA $05
29:D24F  16  16   STA $0005,X       ; Copy both position words.
29:D252  16  16   LDA $08
29:D254  16  16   STA $0008,X
29:D257  16  16   SEP #$32          ; Only full success explicitly returns X8.
29:D259   8   8   RTS
```

### 29:D0AB

Publish upward field mode before emission.

```asm
; Source    M   X   Instruction       Interpretation
29:D0AB   8   8   LDA #$01
29:D0AD   8   8   STA $1F53         ; Global mode 1 applies to the chassis and shots.
29:D0B0   8   8   LDA #$20
29:D0B2   8   8   STA $0000         ; Stage player acceleration $20.
29:D0B5   8   8   JSR $D298         ; Test player X separately.
```

### 29:D152

Publish downward field mode before emission.

```asm
; Source    M   X   Instruction       Interpretation
29:D152   8   8   LDA #$02
29:D154   8   8   STA $1F53         ; Global mode 2 applies to both consumers.
29:D157   8   8   LDA #$80
29:D159   8   8   STA $0000         ; Stage player acceleration $80.
29:D15C   8   8   JSR $D298         ; Apply only inside the narrower player interval.
```

### 29:D1F5

Publish neutral mode.

```asm
; Source    M   X   Instruction       Interpretation
29:D1F5   8   8   STZ $1F53         ; Clear the global mode.
29:D1F8   8   8   LDA #$40
29:D1FA   8   8   STA $0000         ; Stage the normal $40 acceleration.
29:D1FD   8   8   JMP $D298         ; Tail-call the same player test.
```

### 29:D298

Apply the player's gravity byte within the narrow X interval.

```asm
; Source    M   X   Instruction       Interpretation
29:D298   8   8   SEP #$30          ; Narrow both widths regardless of incoming indices.
29:D29A   8   8   LDA #$00
29:D29C   8   8   XBA
29:D29D   8   8   LDA $0B
29:D29F   8   8   ASL A
29:D2A0   8   8   ASL A
29:D2A1   8   8   ASL A
29:D2A2   8   8   CLC
29:D2A3   8   8   ADC $0B           ; Index the nine-byte row again.
29:D2A5   8   8   TAY
29:D2A6   8   8   REP #$20
29:D2A8  16   8   LDA $09DD
29:D2AB  16   8   CMP $E9DA,Y
29:D2AE  16   8   BCC $29:D2BF      ; Player X below the left edge uses the default.
29:D2B0  16   8   CMP $E9DC,Y
29:D2B3  16   8   BCS $29:D2BF      ; X equal to the right edge also uses the default.
29:D2B5  16   8   SEP #$20
29:D2B7   8   8   LDA $0000
29:D2BA   8   8   STA $09F6         ; Write the requested player acceleration to $09F6.
29:D2BD   8   8   BRA $29:D2C6      ; Skip the fallback.
```

### 29:D2BF

Apply default gravity in the outer margin.

```asm
; Source    M   X   Instruction       Interpretation
29:D2BF  16   8   SEP #$20
29:D2C1   8   8   LDA #$40
29:D2C3   8   8   STA $09F6         ; Write $40 to the player while leaving $1F53 unchanged.
29:D2C6   8   8   SEP #$20
29:D2C8   8   8   RTS               ; Return to the field phase.
```

### 04:869D

Select a long jump step.

```asm
; Source    M   X   Instruction       Interpretation
04:869D   8   8   LDX $27
04:869F   8   8   JMP ($86A2,X)     ; Index by even byte offset at +$27.
```

### 04:86B2

Prepare the long jump.

```asm
; Source    M   X   Instruction       Interpretation
04:86B2   8   8   LDA #$01
04:86B4   8   8   STA $2F           ; Set the motion flag.
04:86B6   8   8   LDA $11
04:86B8   8   8   ASL A
04:86B9   8   8   ASL A             ; The second shift puts facing bit 6 in carry.
04:86BA   8   8   REP #$20
04:86BC  16   8   LDA #$0110
04:86BF  16   8   BCS $04:86C4      ; Keep positive $0110 for rightward travel.
04:86C1  16   8   LDA #$FEF0
04:86C4  16   8   STA $1A           ; Set horizontal velocity to plus or minus 272.
04:86C6  16   8   LDA #$0794
04:86C9  16   8   STA $1C           ; Start at upward velocity 1940.
04:86CB  16   8   SEP #$20
04:86CD   8   8   LDA #$10
04:86CF   8   8   STA $18           ; Use a 16-update wait.
04:86D1   8   8   INC $27
04:86D3   8   8   INC $27           ; Finish advancing to step 2.
04:86D5   8   8   RTS
```

### 04:875D

Integrate a rising step with this update's field value.

```asm
; Source    M   X   Instruction       Interpretation
04:875D   8   8   LDA #$06
04:875F   8   8   JSR $8B42         ; Change the component action.
04:8762   8   8   JSL $00D98D       ; Subtract +$1E from upward velocity before moving.
04:8766   8   8   JSL $08CD5E       ; Resolve terrain.
04:876A   8   8   LDA $2B
04:876C   8   8   AND #$08
04:876E   8   8   BNE $04:8784      ; Ceiling contact clears vertical velocity.
04:8770   8   8   LDA $2B
04:8772   8   8   AND #$03
04:8774   8   8   BEQ $04:877A      ; Skip the horizontal clear without side contact.
04:8776   8   8   STZ $1A           ; Zero both X velocity bytes.
04:8778   8   8   STZ $1B
04:877A   8   8   REP #$20
04:877C  16   8   LDA $1C
04:877E  16   8   SEP #$20
04:8780   8   8   BPL $04:8792      ; Remain in this step while upward velocity is nonnegative.
04:8782   8   8   BRA $04:8788      ; Otherwise enter the apex wait.
```

### 04:8784

Start the apex interval.

```asm
; Source    M   X   Instruction       Interpretation
04:8784   8   8   STZ $1C           ; Only the ceiling path clears both upward velocity bytes here.
04:8786   8   8   STZ $1D
04:8788   8   8   LDA #$10
04:878A   8   8   STA $18           ; Wait 16 updates.
04:878C   8   8   STZ $1F           ; Reset horizontal acceleration.
04:878E   8   8   INC $27
04:8790   8   8   INC $27           ; Advance to the next step.
04:8792   8   8   RTS
```

### 04:8793

Latch independent acceleration for long-jump descent.

```asm
; Source    M   X   Instruction       Interpretation
04:8793   8   8   LDA #$40
04:8795   8   8   TRB $11           ; Clear facing bit 6 before choosing the new direction.
04:8797   8   8   TAX
04:8798   8   8   REP #$20
04:879A  16   8   LDA $09DD
04:879D  16   8   SEC
04:879E  16   8   SBC $05
04:87A0  16   8   SEP #$20
04:87A2   8   8   BPL $04:87A6      ; Nonnegative player X minus actor X selects right.
04:87A4   8   8   LDX #$00
04:87A6   8   8   TXA
04:87A7   8   8   TSB $11           ; Apply the facing bit.
04:87A9   8   8   DEC $18
04:87AB   8   8   BNE $04:87CA      ; Wait for the timer to expire.
04:87AD   8   8   REP #$20
04:87AF  16   8   LDA $1E
04:87B1  16   8   AND #$00FF
04:87B4  16   8   STA $1C           ; Copy current acceleration into upward velocity.
04:87B6  16   8   BIT $10
04:87B8  16   8   BVS $04:87BE      ; Word BIT at +$10 tests bit 6 of +$11. Facing right keeps the positive sign.
04:87BA  16   8   EOR #$FFFF
04:87BD  16   8   INC A
04:87BE  16   8   STA $1A           ; Install the signed horizontal launch velocity.
04:87C0  16   8   SEP #$20
04:87C2   8   8   LDA $1E
04:87C4   8   8   STA $1F           ; Latch the current gravity byte as horizontal acceleration.
04:87C6   8   8   INC $27
04:87C8   8   8   INC $27           ; Advance to descent.
04:87CA   8   8   RTS
```

### 04:87CB

Start a descending step.

```asm
; Source    M   X   Instruction       Interpretation
04:87CB   8   8   LDA #$08
04:87CD   8   8   JSR $8B42         ; Update the component action.
04:87D0   8   8   LDA #$FF
04:87D2   8   8   STA $2F
04:87D4   8   8   BIT $11
04:87D6   8   8   BVS $04:87DE      ; Choose the positive horizontal helper when facing right.
04:87D8   8   8   JSL $00D919       ; Subtract latched horizontal acceleration for leftward motion.
04:87DC   8   8   BRA $04:87E2      ; Rejoin after integrating.
```

### 04:87DE

Resolve the integrated location.

```asm
; Source    M   X   Instruction       Interpretation
04:87DE   8   8   JSL $00D93A       ; Add the latched horizontal acceleration when facing right.
04:87E2   8   8   JSL $08CD5E       ; Apply terrain collision for either direction.
04:87E6   8   8   LDA $2B
04:87E8   8   8   AND #$04
04:87EA   8   8   BNE $04:87F8      ; Floor contact takes the landing route.
04:87EC   8   8   LDA $2B
04:87EE   8   8   AND #$03
04:87F0   8   8   BEQ $04:8810      ; No side collision leaves horizontal speed untouched.
04:87F2   8   8   STZ $1A           ; Clear horizontal velocity after side contact.
04:87F4   8   8   STZ $1B
04:87F6   8   8   BRA $04:8810      ; Return through the shared exit.
```

### 00:D919

Accelerate left and reduce upward velocity.

```asm
; Source    M   X   Instruction       Interpretation
00:D919   8   8   PHP
00:D91A   8   8   REP #$20
00:D91C  16   8   SEC
00:D91D  16   8   LDA $1E
00:D91F  16   8   AND #$00FF
00:D922  16   8   SBC $1C
00:D924  16   8   EOR #$FFFF
00:D927  16   8   INC A
00:D928  16   8   STA $1C           ; Store previous upward velocity minus unsigned +$1E.
00:D92A  16   8   SEC
00:D92B  16   8   LDA $1F
00:D92D  16   8   AND #$00FF        ; Use the low byte of the separately latched +$1F.
00:D930  16   8   SBC $1A
00:D932  16   8   EOR #$FFFF
00:D935  16   8   INC A
00:D936  16   8   STA $1A           ; Store previous X velocity minus that byte.
00:D938  16   8   BRA $00:D9B0      ; Integrate both updated words.
```

### 00:D93A

Accelerate right and reduce upward velocity.

```asm
; Source    M   X   Instruction       Interpretation
00:D93A   8   8   PHP
00:D93B   8   8   REP #$20
00:D93D  16   8   SEC
00:D93E  16   8   LDA $1E
00:D940  16   8   AND #$00FF
00:D943  16   8   SBC $1C
00:D945  16   8   EOR #$FFFF
00:D948  16   8   INC A
00:D949  16   8   STA $1C           ; Store upward velocity minus current +$1E.
00:D94B  16   8   CLC
00:D94C  16   8   LDA $1F
00:D94E  16   8   AND #$00FF
00:D951  16   8   ADC $1A           ; Add the independent +$1F magnitude to X velocity.
00:D953  16   8   STA $1A           ; Store the resulting word.
00:D955  16   8   BRA $00:D9B0      ; Integrate with the same shared helper.
```

### 04:88CF

Dispatch the scrap shot action.

```asm
; Source    M   X   Instruction       Interpretation
04:88CF   8   8   LDA #$02
04:88D1   8   8   TSB $39           ; Set the current action flag.
04:88D3   8   8   LDX $27
04:88D5   8   8   JMP ($88D8,X)     ; Use +$27 for launch, wait or next action.
```

### 04:88DE

Prepare a one-update fallback before requesting a shot.

```asm
; Source    M   X   Instruction       Interpretation
04:88DE   8   8   LDA #$02
04:88E0   8   8   TSB $39           ; Mark the action.
04:88E2   8   8   LDA #$01
04:88E4   8   8   STA $18           ; Set delay to one before allocation.
04:88E6   8   8   JSL $00DB1C       ; Request the first free projectile slot. Return with X16.
```

### 04:88EA

Publish the projectile parameters only on success.

```asm
; Source    M   X   Instruction       Interpretation
04:88EA   8  16   BNE $04:8913      ; Failure bypasses all child writes and preserves the one-update delay.
04:88EC   8  16   INC $0000,X       ; Claim the free slot.
04:88EF   8  16   LDA #$06
04:88F1   8  16   STA $000A,X       ; Use projectile ID 6.
04:88F4   8  16   LDA $11
04:88F6   8  16   AND #$40
04:88F8   8  16   STA $000B,X       ; Copy only facing bit 6 to the subtype.
04:88FB   8  16   REP #$20
04:88FD  16  16   LDA $05
04:88FF  16  16   STA $0005,X       ; Copy integer X without changing its fraction.
04:8902  16  16   LDA $08
04:8904  16  16   STA $0008,X       ; Copy integer Y the same way.
04:8907  16  16   SEP #$20
04:8909   8  16   LDA #$13
04:890B   8  16   JSL $00851E       ; Make the auxiliary request only on success.
04:890F   8  16   LDA #$3C
04:8911   8  16   STA $18           ; Set the successful delay to 60.
```

### 04:8913

Advance to the common waiting step.

```asm
; Source    M   X   Instruction       Interpretation
04:8913   8  16   SEP #$10          ; Normalize X after allocation.
04:8915   8   8   INC $27
04:8917   8   8   INC $27           ; Advance the step by two.
04:8919   8   8   RTS
```

### 04:891A

Spend the selected delay.

```asm
; Source    M   X   Instruction       Interpretation
04:891A   8   8   DEC $18
04:891C   8   8   BNE $04:8922      ; Continue waiting until zero.
04:891E   8   8   INC $27
04:8920   8   8   INC $27           ; Move to step 4.
04:8922   8   8   RTS
```

### 04:8948

Select the next scripted action.

```asm
; Source    M   X   Instruction       Interpretation
04:8948   8   8   INC $36           ; Advance the script position.
04:894A   8   8   LDA $36
04:894C   8   8   CLC
04:894D   8   8   ADC $35           ; Add the selected script base.
04:894F   8   8   TAX
04:8950   8   8   LDA $C3EA,X       ; Load the next action from DBR $06.
04:8953   8   8   STA $03           ; Replace the action byte.
04:8955   8   8   STZ $27           ; Reset the step.
04:8957   8   8   LDA #$02
04:8959   8   8   TSB $39
04:895B   8   8   RTS
```

### 00:DB1C

Scan eight 64-byte projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8   8   REP #$30
00:DB1E  16  16   LDX #$1318        ; First base is $1318.
00:DB21  16  16   LDA $0000,X
00:DB24  16  16   BEQ $00:DAFF      ; An empty word returns Z set via $00:DAFF.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Advance by $40.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518
00:DB2F  16  16   BCC $00:DB21      ; Continue below $1518.
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return Z clear on exhaustion.
00:DB35   8  16   RTL
```

### 00:D15A

Dispatch ordinary projectiles.

```asm
; Source    M   X   Instruction       Interpretation
00:D15A   8   8   REP #$20
00:D15C  16   8   LDA #$1318
00:D15F  16   8   TCD               ; Use each slot as D.
00:D160  16   8   SEP #$30
00:D162   8   8   LDA $00
00:D164   8   8   BEQ $00:D169      ; Skip inactive slots.
00:D166   8   8   JSR $D1AA         ; Run the projectile controller.
00:D169   8   8   LDA $1F26
00:D16C   8   8   BNE $00:D197      ; A hold can switch the remaining pass.
00:D16E   8   8   REP #$21
00:D170  16   8   TDC
00:D171  16   8   ADC #$0040        ; Advance 64 bytes.
00:D174  16   8   CMP #$1518
00:D177  16   8   BCC $00:D15F      ; Continue below $1518.
00:D179  16   8   SEP #$30
00:D17B   8   8   RTS
```

### 00:D1AA

Select the projectile by ID.

```asm
; Source    M   X   Instruction       Interpretation
00:D1AA   8   8   REP #$20
00:D1AC  16   8   LDA $05
00:D1AE  16   8   STA $22           ; Save integer X and then Y.
00:D1B0  16   8   LDA $08
00:D1B2  16   8   STA $24
00:D1B4  16   8   SEP #$20
00:D1B6   8   8   LDA #$80
00:D1B8   8   8   TRB $0E           ; Clear the old admission bit.
00:D1BA   8   8   LDA $0A
00:D1BC   8   8   ASL A             ; Double the ID.
00:D1BD   8   8   TAX
00:D1BE   8   8   JMP ($FA37,X)     ; Jump through $FA37 in bank $00.
```

### 00:FAB6

Enter scrap logic.

```asm
; Source    M   X   Instruction       Interpretation
00:FAB6   8   8   JSL $04CD09       ; Projectile ID $06.
00:FABA   8   8   RTS
```

### 04:CD09

Select setup, flight or rebound.

```asm
; Source    M   X   Instruction       Interpretation
04:CD09   8   8   LDX $01
04:CD0B   8   8   JSR ($CD0F,X)     ; Index three words by the even primary state.
04:CD0E   8   8   RTL
```

### 04:CD15

Set the initial shot velocity and one shared pose choice.

```asm
; Source    M   X   Instruction       Interpretation
04:CD15   8   8   LDA $7F8212
04:CD19   8   8   STA $18           ; Copy resource state indexed by the parent ID.
04:CD1B   8   8   LDA $7F8312
04:CD1F   8   8   STA $11
04:CD21   8   8   LDA $0B
04:CD23   8   8   TSB $11           ; Merge facing from the subtype.
04:CD25   8   8   REP #$10
04:CD27   8  16   LDX #$FC80
04:CD2A   8  16   BIT $0B
04:CD2C   8  16   BVC $04:CD31      ; Bit 6 clear selects $FC80, otherwise $0380.
04:CD2E   8  16   LDX #$0380
04:CD31   8  16   STX $1A           ; Store signed horizontal velocity.
04:CD33   8  16   LDX #$FFD0
04:CD36   8  16   STX $1C           ; Upward velocity starts at -48.
04:CD38   8  16   SEP #$10
04:CD3A   8   8   STZ $29           ; Clear both probe offsets.
04:CD3C   8   8   STZ $2A
04:CD3E   8   8   LDA #$02
04:CD40   8   8   STA $26           ; Set contact strength 2.
04:CD42   8   8   LDA #$04
04:CD44   8   8   STA $27           ; Start at four HP.
04:CD46   8   8   LDA #$03
04:CD48   8   8   STA $28           ; Use receiver row 3.
04:CD4A   8   8   STZ $30
04:CD4C   8   8   LDA #$00
04:CD4E   8   8   STA $12
04:CD50   8   8   LDA #$14
04:CD52   8   8   STA $16
04:CD54   8   8   JSL $08CB42       ; Draw once for both pose and box.
04:CD58   8   8   AND #$06          ; Select even offsets 0, 2, 4 or 6.
04:CD5A   8   8   TAX
04:CD5B   8   8   REP #$20
04:CD5D  16   8   LDA $DE5C,X       ; Load the bank-$06 box address.
04:CD60  16   8   STA $20           ; Bind the box.
04:CD62  16   8   SEP #$20
04:CD64   8   8   TXA
04:CD65   8   8   LSR A             ; Halve the offset to index the byte table.
04:CD66   8   8   TAX
04:CD67   8   8   LDA $DE58,X       ; Both middle choices select $26 and the same box.
04:CD6A   8   8   JSL $08C690       ; Initialize the chosen pose.
04:CD6E   8   8   LDA #$10
04:CD70   8   8   STA $1E           ; Use acceleration magnitude 16.
04:CD72   8   8   LDA #$02
04:CD74   8   8   STA $01           ; Fall directly into the first move.
```

### 04:CD76

Check the field every flight update.

```asm
; Source    M   X   Instruction       Interpretation
04:CD76   8   8   LDA $1F53         ; Read the global mode independently of player acceleration.
04:CD79   8   8   DEC A
04:CD7A   8   8   BEQ $04:CD85      ; Mode 1 adds 16 to upward velocity.
04:CD7C   8   8   DEC A
04:CD7D   8   8   BEQ $04:CD8B      ; Mode 2 subtracts 16.
04:CD7F   8   8   JSL $00D9AF       ; Other values use unchanged velocities.
04:CD83   8   8   BRA $04:CD91      ; Continue with contact checks.
```

### 04:CD85

Apply the upward field.

```asm
; Source    M   X   Instruction       Interpretation
04:CD85   8   8   JSL $00D9A0       ; From launch, the first Y displacement is +32 subpixels.
04:CD89   8   8   BRA $04:CD91      ; Rejoin the common flight path.
```

### 04:CD8B

Apply the downward field.

```asm
; Source    M   X   Instruction       Interpretation
04:CD8B   8   8   JSL $00D98D       ; From launch the first Y displacement is +64 subpixels.
04:CD8F   8   8   BRA $04:CD91      ; The zero relative displacement preserves the common continuation.
```

### 04:CD91

Test terrain, player and weapons in order.

```asm
; Source    M   X   Instruction       Interpretation
04:CD91   8   8   JSL $08C673       ; Advance the pose.
04:CD95   8   8   JSL $08CB5C       ; Probe the integer center.
04:CD99   8   8   CMP #$3B
04:CD9B   8   8   BEQ $04:CDB1      ; Raw material $3B requests rebound immediately.
04:CD9D   8   8   JSL $08D752       ; Otherwise test player contact.
04:CDA1   8   8   BNE $04:CDB1      ; A response bypasses the weapon check.
04:CDA3   8   8   JSL $08D79A       ; Test weapons.
04:CDA7   8   8   BEQ $04:CDB7      ; A zero response goes to culling.
04:CDA9   8   8   LDA $27
04:CDAB   8   8   AND #$7F
04:CDAD   8   8   BEQ $04:CDC2      ; Depleted low-seven-bit HP selects destruction.
04:CDAF   8   8   BRA $04:CDB7      ; A surviving shot continues.
```

### 04:CDB1

Defer rebound motion until next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:CDB1   8   8   LDA #$04
04:CDB3   8   8   STA $01           ; Select state 4.
04:CDB5   8   8   STZ $02           ; Reset the rebound step.
04:CDB7   8   8   JSL $00D813       ; Apply the distance test.
04:CDBB   8   8   BCS $04:CDC6      ; Outside goes straight to teardown.
04:CDBD   8   8   JSL $00D859       ; Queue the surviving shot.
04:CDC1   8   8   RTS
```

### 04:CDC2

Clear a destroyed or distant projectile.

```asm
; Source    M   X   Instruction       Interpretation
04:CDC2   8   8   JSL $08E0F0       ; Request the hit effect only on the lethal path.
04:CDC6   8   8   JSL $00DB67       ; Clear the projectile slot.
04:CDCA   8   8   RTS
```

### 04:CDCB

Select the rebound step.

```asm
; Source    M   X   Instruction       Interpretation
04:CDCB   8   8   LDX $02
04:CDCD   8   8   JSR ($CDD1,X)     ; Use +$02 as a byte offset.
04:CDD0   8   8   RTS
```

### 04:CDD5

Reverse and halve X velocity once.

```asm
; Source    M   X   Instruction       Interpretation
04:CDD5   8   8   STZ $1F           ; Clear horizontal acceleration.
04:CDD7   8   8   LDA #$40
04:CDD9   8   8   STA $1E           ; Use gravity 64 regardless of the field.
04:CDDB   8   8   REP #$20
04:CDDD  16   8   LDA $1A
04:CDDF  16   8   EOR #$FFFF
04:CDE2  16   8   INC A
04:CDE3  16   8   STA $1A           ; Store negated X velocity.
04:CDE5  16   8   LSR $1A           ; Shift the word right.
04:CDE7  16   8   AND #$8000
04:CDEA  16   8   TSB $1A           ; Restore the original sign of the negated word, giving an arithmetic shift.
04:CDEC  16   8   SEP #$20
04:CDEE   8   8   LDA #$02
04:CDF0   8   8   STA $02           ; Select step 2 and fall into the ordinary rebound tick.
```

### 04:CDF2

Run rebound with fixed gravity and alternate queueing.

```asm
; Source    M   X   Instruction       Interpretation
04:CDF2   8   8   JSL $00D98D       ; Subtract 64 from upward velocity before motion.
04:CDF6   8   8   JSL $08C673       ; Advance the pose.
04:CDFA   8   8   JSL $00D813       ; Test distance without checking contact or weapons.
04:CDFE   8   8   BCS $04:CE0C      ; Release outside the window.
04:CE00   8   8   LDA $09CC
04:CE03   8   8   AND #$01
04:CE05   8   8   BNE $04:CE0B      ; Skip queueing on odd logic updates.
04:CE07   8   8   JSL $00D859       ; Request display on even updates.
04:CE0B   8   8   RTS
```

### 04:CE0C

Retire a distant rebound.

```asm
; Source    M   X   Instruction       Interpretation
04:CE0C   8   8   JSL $00DB67       ; Release the projectile slot.
04:CE10   8   8   RTS
```

### 00:D98D

Reduce upward velocity before integration.

```asm
; Source    M   X   Instruction       Interpretation
00:D98D   8   8   PHP
00:D98E   8   8   REP #$20
00:D990  16   8   SEC
00:D991  16   8   LDA $1E
00:D993  16   8   AND #$00FF        ; Isolate the unsigned vertical acceleration byte.
00:D996  16   8   SBC $1C
00:D998  16   8   EOR #$FFFF
00:D99B  16   8   INC A
00:D99C  16   8   STA $1C           ; Negating acceleration minus speed yields speed minus acceleration.
00:D99E  16   8   BRA $00:D9B0      ; Use the common integrator.
```

### 00:D9A0

Increase upward velocity before integration.

```asm
; Source    M   X   Instruction       Interpretation
00:D9A0   8   8   PHP
00:D9A1   8   8   REP #$20
00:D9A3  16   8   CLC
00:D9A4  16   8   LDA $1E
00:D9A6  16   8   AND #$00FF        ; Ignore the adjacent horizontal acceleration.
00:D9A9  16   8   ADC $1C
00:D9AB  16   8   STA $1C           ; Store the sum as a word.
00:D9AD  16   8   BRA $00:D9B0      ; Join the same integrator.
```

### 00:D9AF

Enter without accelerating.

```asm
; Source    M   X   Instruction       Interpretation
00:D9AF   8   8   PHP               ; Save status, then use the previously stored velocities.
```

### 00:D9B0

Integrate signed velocities into 24-bit positions.

```asm
; Source    M   X   Instruction       Interpretation
00:D9B0  16   8   REP #$21          ; Set word A and clear carry. Direct velocity-only callers arrive with byte A.
00:D9B2  16   8   LDA $04
00:D9B4  16   8   ADC $1A
00:D9B6  16   8   STA $04           ; Update the X fraction and integer low byte.
00:D9B8  16   8   SEP #$20
00:D9BA   8   8   LDA #$00
00:D9BC   8   8   BIT $1B
00:D9BE   8   8   BPL $00:D9C1      ; Sign-extend X without losing the arithmetic carry.
00:D9C0   8   8   DEC A
00:D9C1   8   8   ADC $06
00:D9C3   8   8   STA $06           ; Finish the X integer high byte.
00:D9C5   8   8   REP #$20
00:D9C7  16   8   SEC
00:D9C8  16   8   LDA $07
00:D9CA  16   8   SBC $1C           ; Subtract upward velocity from the Y fraction and integer low byte.
00:D9CC  16   8   STA $07
00:D9CE  16   8   SEP #$20
00:D9D0   8   8   STZ $0000
00:D9D3   8   8   BIT $1D
00:D9D5   8   8   BPL $00:D9DA      ; Sign-extend Y while preserving the borrow.
00:D9D7   8   8   DEC $0000
00:D9DA   8   8   LDA $09
00:D9DC   8   8   SBC $0000
00:D9DF   8   8   STA $09           ; Store the resulting Y high byte.
00:D9E1   8   8   PLP               ; Restore the entry status.
```

### 00:D9E2

Resume the caller.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E2   8   8   RTL               ; All illustrated shot and chassis callers entered with byte widths.
```

## Sources

- `docs/enemies/native/review/X2-PararoidS38.md`
- `docs/enemies/native/pararoid-s38-source.json`
- `docs/levels/native-level-animation.md`
- `XSharp/Engine/Entities/Logical/MagneticField.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38JunkMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Scrap.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Tests/X2PararoidS38ReviewTests.cs`

## Open questions

- Static coupling and table values do not establish the exact mode history of a particular encounter. The ordinary pass order assumes no intervening writer. Other stages reuse $1F53 for different roles. This review follows one alternating field, linked chassis and shot through the relevant actions. It does not model the entire fight, fragment generation or defeat.
- MagneticField exposes polarity and separately updates player FieldGravity. PararoidS38Junk.Advance omits the optional gravity argument to PararoidS38JunkMotion.Advance, selecting 64. PararoidS38Scrap applies constant Y velocity before rebound. These defaults miss the alternate modes when active. No whole-room playback was run.
- The native long jump refreshes +$1E for vertical motion but latches +$1F for horizontal acceleration at apex exit. The managed descent uses one gravity argument for both. For rightward apex release in mode 1 followed by mode 2 on the next dispatch, native X velocity becomes 64 and upward velocity becomes -96 in subpixels per update before contact. Passing 32 then 128 to the current managed calculation would yield X velocity 160. This is a conditional test vector, not an observed replay discrepancy.
- If either field companion allocation fails, the return can leave X16 at $29:D097. The duration lookup can then include slot +$04 in the index. Its value under pool pressure was not observed. The illustrated duration sequence assumes a byte index or a zero high byte.
