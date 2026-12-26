# X3 — Ordinary Acid Burst $07 launch branches, impact and linked droplets

X3 USA, SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Player weapon pool $F7A8 has no stage family. ID $07 comes from the ordinary player selection table, then $80:F7B6 and $80:F817 route it to $01:9143. The decoded launch branches differ from the horizontal case in X3AcidBurstWeapon.Launch. Evaluating all 16 low nibbles of $0A0F against the actual branch displacements gives index $04 when bit 3 is set, $08 for bit 2 alone among those two bits, and zero otherwise. The BEQ at $01:91B5 targets $91A5, so horizontal-only values 1, 2 and 3 select magnitude 288. The managed horizontal case selects 512. The candidate LDX #$0C at $91BB has no predecessor on this path. Existing tests compare four data rows to managed choices, which does not verify reachability. This is static control-flow evidence only.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon direct page | +$00 | 1 | Active byte in a nine-record pool from $10D8 to $12D8, stride $40. Restricted scan dispatches only negative statuses. | `80:DBA7`, `80:DBC9`, `80:DBCD`, `04:A476` |
| Weapon direct page | +$01 | 1 | Main even offset. Zero initializes, two runs the action, four through eight share the contact route, $0A frees the slot. | `01:9143`, `01:9156`, `01:9270`, `01:927F`, `01:92C2`, `01:946A` |
| Weapon direct page | +$02 | 1 | Parent action offsets zero for flight, two for splash and four for submerged. Child actions use a different table. | `01:918D`, `01:91F1`, `01:9263`, `01:93F9`, `01:9442` |
| Weapon direct page | +$05 | 2 | Integer world X captured for terrain and used for unmirrored child offsets. +$04 holds the fraction. | `80:DBF1`, `01:930D`, `01:9314`, `01:938E` |
| Weapon direct page | +$08 | 2 | Integer world Y tested at the muzzle and adjusted on surface contact. +$07 holds the fraction. | `01:9181`, `01:9317`, `01:934B`, `01:9358` |
| Weapon direct page | +$0A | 1 | Table-local ID $07 for this shot, $18 for droplets. The type 3 and effect tables are independent. | `80:DBFF`, `04:A547`, `01:92F9` |
| Weapon direct page | +$0B | 1 | Player weapon request normally supplies zero. Nonzero suppresses the four-droplet release. | `04:A48F`, `01:92A4` |
| Weapon direct page | +$0E | 1 | Display status. Zero after display requests mode $0A. | `80:DBFD`, `01:9464`, `01:946A` |
| Weapon direct page | +$0F | 1 | Sequence marker. Values 1..127 can release the burst before advancement. Bit 7 after advancement participates in retirement. | `01:929E`, `01:92B6` |
| Weapon direct page | +$11 | 1 | Facing at bit 6. M16 BIT +$10 reads this as V. Walls toggle it before copying to droplets. | `01:917A`, `01:91C0`, `01:9242`, `01:9306`, `01:93CB` |
| Weapon direct page | +$13 | 1 | Sequence countdown. The final sign flag queues retirement only at one. | `01:92BA`, `01:92BC` |
| Weapon direct page | +$18 | 1 | Normally cleared because TSB on an available bit leaves Z set. A nonzero overlap selects two. | `01:915D`, `01:915F`, `01:9165`, `01:A347` |
| Weapon direct page | +$1A | 2 | Signed horizontal velocity, 1/256 pixel units. Facing controls the initial sign and droplets mirror only this word. | `01:91C8`, `01:9325`, `01:93D5` |
| Weapon direct page | +$1C | 2 | Signed velocity subtracted from Y. After displacement the clamp replaces only high byte +$1D. | `01:91CD`, `01:9202`, `01:9206`, `01:932C`, `01:9412` |
| Weapon direct page | +$1E | 2 | Acceleration bytes. Low byte $20 for ordinary and $30 for droplets is subtracted from vertical speed. High byte zero leaves X speed unchanged. | `01:91D2`, `01:91FC`, `01:93DA`, `01:9408` |
| Weapon direct page | +$20 | 2 | Terrain descriptor relative to DBR $06, $B87F for the shot or $B8A3 for a droplet. | `01:91D7`, `01:9219`, `01:93DF`, `01:942F` |
| Weapon direct page | +$22 | 4 | Regular scan copies two previous integer coordinates. The restricted entry at $80:DBF9 bypasses this copy. | `80:DBF3`, `80:DBF7`, `80:DBCF` |
| Weapon direct page | +$2B | 1 | Terrain flags. Either low bit takes the wall case, then bit 2 selects floor, then any remaining nonzero selects ceiling. | `01:921D`, `01:922C`, `01:922F`, `01:9232`, `01:9433` |
| Weapon direct page | +$30 | 1 | Contact gate. One for submerged or spent records. Child ten decrements before movement. | `01:918F`, `01:9259`, `01:92FE`, `01:9406`, `01:9448` |
| Weapon direct page | +$37 | 1 | Impact latch zero initially, one for pending, $FF for consumed. No retry of a partial fragment burst. | `01:916F`, `01:925B`, `01:9279`, `01:929A`, `01:92AD` |
| Weapon direct page | +$38 | 1 | Submerged emission counter starts at 20. Decrement first, test low bits, stop after issuing at zero. | `01:9193`, `01:935D`, `01:9362` |
| Weapon direct page | +$39 | 1 | Submerged lifetime 60 including initial dispatch. Child terrain delay ten is tested before decrement. | `01:9197`, `01:926A`, `01:9273`, `01:9301`, `01:9414`, `01:9418` |
| Weapon direct page | +$3A | 2 | Surface word zero wall, one ceiling, two floor. Multiplied by eight for four word entries, then restored. | `01:924D`, `01:924F`, `01:92DE`, `01:92E4`, `01:933C`, `01:969A` |
| Weapon direct page | +$3C | 1 | First available bit mask returned by $A331, zero when full. Retained until parent cleanup. | `01:915B`, `01:92C7`, `01:92C9` |
| Weapon direct page | +$3D | 1 | Remaining attempts. Four for droplets, three for periodic effects. Only the droplet loop aborts on failure. | `01:92DA`, `01:9335`, `01:9669`, `01:9693` |
| Weapon direct page | +$3E | 1 | One-time alternate contact initialization while +$37 stays zero. | `01:9171`, `01:9284`, `01:928A` |
| Global WRAM | $0A0F | 2 | Input sample. Only the low nibble is tested at launch. Bit 3 precedes bit 2. | `01:919D`, `01:91A0`, `01:91A9`, `01:91B2` |
| Global WRAM | $1F64 | 1 | Shared reservation byte. The parent merges and later clears its chosen bit. Droplets skip this step. | `01:A338`, `01:A347`, `01:92C9` |
| Global WRAM | $0A0D | 1 | Weapon count. Each allocated droplet increments it and each retiring record decrements it once. | `01:92EE`, `01:92CC` |
| Global WRAM | $09CC | 1 | Frame low bit controls delayed droplet terrain tests. A zero low nibble permits periodic splash effects. | `01:9428`, `01:942D`, `01:9660`, `01:9665` |
| ROM bank $06 | $B893 | 16 | Four rows of two signed words. In screen units of 1/256 pixel before mirroring they are (288,-640), (0,-1280), (0,1280), (512,-640). Row offset $0C has no demonstrated predecessor in this selector. | `01:91BD`, `01:91CA` |
| ROM bank $06 | $B8AD | 96 | Four consecutive 24-byte arrays of signed words for X offsets, Y offsets, X speeds and Y speeds. Each surface takes four entries per array. | `01:9310`, `01:931A`, `01:9321`, `01:9328` |
| ROM bank $06 | $B38C | 1 | Selection table byte $07 at $B38B + 1 supplies the ID for the weapon slot. | `04:A542`, `04:A547` |
| Global WRAM | $1F53 | 2 | Bit zero enables stage-specific water tests. | `02:DF4E`, `02:DF51`, `02:DF54` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F7B6` | `17 F8` | `80` | `80:F817` | `80:DC03` | JMP in bank $80, word at $F7A8 + $0E. Ordinary Acid Burst bridge. |
| `01:9148` | `54 91` | `01` | `01:9154` | `01:9145` | JMP in bank $01, word at $9148 + $00. Initialize and reserve a mask in the shared byte. |
| `01:914A` | `F1 91` | `01` | `01:91F1` | `01:9145` | JMP in bank $01, word at $9148 + $02. Mode $02 selects travel, splash or submerged behavior. |
| `01:914C` | `79 92` | `01` | `01:9279` | `01:9145` | JMP in bank $01, word at $9148 + $04. Modes four, six and eight share the contact override. |
| `01:914E` | `79 92` | `01` | `01:9279` | `01:9145` | JMP in bank $01, word at $9148 + $06. Modes four, six and eight share the contact override. |
| `01:9150` | `79 92` | `01` | `01:9279` | `01:9145` | JMP in bank $01, word at $9148 + $08. Modes four, six and eight share the contact override. |
| `01:9152` | `C7 92` | `01` | `01:92C7` | `01:9145` | JMP in bank $01, word at $9148 + $0A. Main weapon cleanup releases its own mask. |
| `01:91F6` | `FC 91` | `01` | `01:91FC` | `01:91F3` | JMP in bank $01, word at $91F6 + $00. Travel updates position before clamping stored vertical speed. |
| `01:91F8` | `9A 92` | `01` | `01:929A` | `01:91F3` | JMP in bank $01, word at $91F6 + $02. Splash checks the existing sequence marker before advancing. |
| `01:91FA` | `6A 92` | `01` | `01:926A` | `01:91F3` | JMP in bank $01, word at $91F6 + $04. Submerged action tests lifetime before decrement. |
| `80:F7D8` | `6C F8` | `80` | `80:F86C` | `80:DC03` | JMP in bank $80, word at $F7A8 + $30. ID $18 droplet bridge in the same pool. |
| `01:93B1` | `BD 93` | `01` | `01:93BD` | `01:93AE` | JMP in bank $01, word at $93B1 + $00. Initialize a droplet without another mask reservation. |
| `01:93B3` | `F9 93` | `01` | `01:93F9` | `01:93AE` | JMP in bank $01, word at $93B1 + $02. Droplet action dispatch. |
| `01:93B5` | `53 94` | `01` | `01:9453` | `01:93AE` | JMP in bank $01, word at $93B1 + $04. Alternate droplet contact modes. |
| `01:93B7` | `53 94` | `01` | `01:9453` | `01:93AE` | JMP in bank $01, word at $93B1 + $06. Alternate droplet contact modes. |
| `01:93B9` | `53 94` | `01` | `01:9453` | `01:93AE` | JMP in bank $01, word at $93B1 + $08. Alternate droplet contact modes. |
| `01:93BB` | `CC 92` | `01` | `01:92CC` | `01:93AE` | JMP in bank $01, word at $93B1 + $0A. Shared retirement for parent and droplet. |
| `01:93FE` | `02 94` | `01` | `01:9402` | `01:93FB` | JMP in bank $01, word at $93FE + $00. Separate arming and terrain delays. |
| `01:9400` | `5D 94` | `01` | `01:945D` | `01:93FB` | JMP in bank $01, word at $93FE + $02. Droplet end sequence. |
| `80:F818` | `43 91 01` | encoded | `01:9143` | `80:F817` | Call $01:9143 with M8/X8 and D at the weapon record. |
| `01:9159` | `31 A3` | `01` | `01:A331` | `01:9158` | Select the first clear bit of $1F64. |
| `01:917D` | `2F 8C` | `01` | `01:8C2F` | `01:917C` | Derive position from the player. The zero-index path at $8C42 leaves coordinates unchanged and returns M8/X8. |
| `01:9184` | `16 DF 02` | encoded | `02:DF16` | `01:9183` | Check stage-specific water and Y via $02:DF16. |
| `01:91E7` | `67 B9 04` | encoded | `04:B967` | `01:91E6` | Select sequence two. |
| `01:91EB` | `A2 BC 04` | encoded | `04:BCA2` | `01:91EA` | Run the shared update service. |
| `01:91EF` | `60 94` | `01` | `01:9460` | `01:91EE` | Display and test visibility without moving on this initialization path. |
| `80:DBAC` | `EF DB` | `80` | `80:DBEF` | `80:DBAB` | Snapshot position before dispatch. |
| `80:DBD0` | `F9 DB` | `80` | `80:DBF9` | `80:DBCF` | Negative status enters the dispatch directly. |
| `80:DBD9` | `36 D6 02` | encoded | `02:D636` | `80:DBD8` | Refresh display without advancing the weapon. |
| `01:91FD` | `F8 D6 02` | encoded | `02:D6F8` | `01:91FC` | Subtract acceleration then integrate fractional X and Y. |
| `01:920B` | `4F BE 04` | encoded | `04:BE4F` | `01:920A` | Read the material. |
| `01:9213` | `40 93` | `01` | `01:9340` | `01:9212` | For $0E align the lower edge to a 16-pixel boundary. Return M16. |
| `01:921A` | `F7 C0 04` | encoded | `04:C0F7` | `01:9219` | Test both axes through the descriptor. |
| `01:9222` | `4A B9 04` | encoded | `04:B94A` | `01:9221` | Advance sequence only on clear terrain here. |
| `01:9226` | `A2 BC 04` | encoded | `04:BCA2` | `01:9225` | Run the shared update service. |
| `01:922A` | `60 94` | `01` | `01:9460` | `01:9229` | Display and test visibility. |
| `01:9252` | `67 B9 04` | encoded | `04:B967` | `01:9251` | Select the impact sequence. |
| `01:9260` | `2B 80 01` | encoded | `01:802B` | `01:925F` | Request the impact command. |
| `01:9268` | `60 94` | `01` | `01:9460` | `01:9267` | Display immediately. |
| `01:9276` | `5B 93` | `01` | `01:935B` | `01:9275` | Run the emission window helper. |
| `01:9282` | `F1 91` | `01` | `01:91F1` | `01:9281` | Dispatch the current action immediately. |
| `01:9295` | `67 B9 04` | encoded | `04:B967` | `01:9294` | Select sequence six. |
| `01:92A9` | `D3 92` | `01` | `01:92D3` | `01:92A8` | Attempt up to four droplets. |
| `01:92B0` | `5B 96` | `01` | `01:965B` | `01:92AF` | Request the periodic effects. |
| `01:92B3` | `4A B9 04` | encoded | `04:B94A` | `01:92B2` | Advance before testing the end flag. |
| `01:92C5` | `60 94` | `01` | `01:9460` | `01:92C4` | Run display processing. |
| `01:92E9` | `C4 D8 02` | encoded | `02:D8C4` | `01:92E8` | Search the same nine weapon slots. |
| `01:936C` | `59 D8 02` | encoded | `02:D859` | `01:936B` | Request a $20-byte effect slot at $1818..$1CF8. |
| `01:9388` | `35 BE 04` | encoded | `04:BE35` | `01:9387` | Sample RNG only after allocation. |
| `01:9398` | `35 BE 04` | encoded | `04:BE35` | `01:9397` | Take a second sample. |
| `01:9461` | `36 D6 02` | encoded | `02:D636` | `01:9460` | Recompute display eligibility. |
| `01:92D0` | `33 D9 02` | encoded | `02:D933` | `01:92CF` | Clear record words +$00, +$02, +$0E and +$2C. |
| `04:A44B` | `C4 D8 02` | encoded | `02:D8C4` | `04:A44A` | Search nine records via $02:D8C4. Return M8/X16, Z set on success. |
| `04:A451` | `CA A4` | `04` | `04:A4CA` | `04:A450` | Choose an actor ID. On ordinary acid selection the word-sized slot index is recovered via TYX. |
| `04:A530` | `5A A5` | `04` | `04:A55A` | `04:A52F` | Apply the resource check and establish the table offset on the ordinary paid path. |
| `80:F86D` | `AC 93 01` | encoded | `01:93AC` | `80:F86C` | Enter $01:93AC for each allocated droplet. |
| `01:93EF` | `67 B9 04` | encoded | `04:B967` | `01:93EE` | Select sequence four. |
| `01:93F3` | `A2 BC 04` | encoded | `04:BCA2` | `01:93F2` | Run the update service. |
| `01:93F7` | `60 94` | `01` | `01:9460` | `01:93F6` | Use the common visibility tail. |
| `01:9409` | `F8 D6 02` | encoded | `02:D6F8` | `01:9408` | Integrate using child gravity. |
| `01:941D` | `4F BE 04` | encoded | `04:BE4F` | `01:941C` | Sample material after the delay. |
| `01:9430` | `F7 C0 04` | encoded | `04:C0F7` | `01:942F` | Refresh terrain flags on odd frames. |
| `01:9438` | `4A B9 04` | encoded | `04:B94A` | `01:9437` | Advance the sequence. |
| `01:943C` | `A2 BC 04` | encoded | `04:BCA2` | `01:943B` | Run the shared update service. |
| `01:9440` | `60 94` | `01` | `01:9460` | `01:943F` | Use the common visibility tail. |
| `01:944D` | `67 B9 04` | encoded | `04:B967` | `01:944C` | Select sequence five. |
| `01:9451` | `60 94` | `01` | `01:9460` | `01:9450` | Use the visibility tail. |
| `01:945E` | `B2 92` | `01` | `01:92B2` | `01:945D` | Join after the periodic effect pass, bypassing the parent burst test. |
| `01:968B` | `9E 96` | `01` | `01:969E` | `01:968A` | Attempt one independent effect allocation. |
| `01:96A2` | `59 D8 02` | encoded | `02:D859` | `01:96A1` | Allocate from the $1818 pool with M8/X16. |
| `01:96DB` | `35 BE 04` | encoded | `04:BE35` | `01:96DA` | Sample RNG on success. |
| `01:91D5` | `7F B8` | `06` | `06:B87F` | `01:91D4` | DBR $06 terrain descriptor literal stored at +$20. The floor alignment helper separately reads descriptor offset eight. |
| `01:93DD` | `A3 B8` | `06` | `06:B8A3` | `01:93DC` | Droplet terrain descriptor installed for the delayed collision check under DBR $06. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DBEF

Regular scan snapshots position before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DBEF   8   8   REP #$20          ; Widen A, retaining X8.
80:DBF1  16   8   LDA $05
80:DBF3  16   8   STA $22           ; Store the current whole-pixel X for the terrain test.
80:DBF5  16   8   LDA $08
80:DBF7  16   8   STA $24           ; Store whole-pixel Y.
```

### 80:DBF9

Dispatch in the player weapon pool.

```asm
; Source    M   X   Instruction       Interpretation
80:DBF9  16   8   SEP #$20          ; Normalize M16 from $DBEF and M8 from the restricted call at $DBCF. Both paths have X8.
80:DBFB   8   8   LDA #$80
80:DBFD   8   8   TRB $0E           ; Clear bit 7 of +$0E.
80:DBFF   8   8   LDA $0A           ; Read +$0A.
80:DC01   8   8   ASL A             ; Double $07 to $0E.
80:DC02   8   8   TAX
80:DC03   8   8   JMP ($F7A8,X)     ; Fetch the bank-$80 word at $F7B6.
```

### 80:F817

Ordinary Acid Burst bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F817   8   8   JSL $019143       ; Call $01:9143 with M8/X8 and D at the weapon record.
80:F81B   8   8   RTS               ; Return to the weapon scanner.
```

### 01:9143

Main mode selects a word in bank $01.

```asm
; Source    M   X   Instruction       Interpretation
01:9143   8   8   LDX $01           ; Read the even mode directly.
01:9145   8   8   JMP ($9148,X)     ; Use $9148 plus the raw offset $00..$0A.
```

### 01:9154

Initialize and reserve a mask in the shared byte.

```asm
; Source    M   X   Instruction       Interpretation
01:9154   8   8   LDA #$02
01:9156   8   8   STA $01           ; Set mode two.
01:9158   8   8   JSR $A331         ; Select the first clear bit of $1F64.
01:915B   8   8   STA $3C           ; Retain the returned mask. STA preserves Z from TSB.
01:915D   8   8   BNE $01:9163      ; BNE tests overlap before TSB, not whether A is nonzero. A freshly selected free bit normally leaves Z set.
01:915F   8   8   STZ $18           ; Clear +$18 on the normal path including exhaustion.
01:9161   8   8   BRA $01:9167      ; Skip the alternate assignment.
```

### 01:9163

Initialize flags and locate the muzzle.

```asm
; Source    M   X   Instruction       Interpretation
01:9163   8   8   LDA #$02
01:9165   8   8   STA $18           ; Set the alternate value two.
01:9167   8   8   LDA #$FF
01:9169   8   8   STA $10           ; Write $FF below the facing byte.
01:916B   8   8   STZ $30           ; Reset +$30, +$12, +$37 and +$3E.
01:916D   8   8   STZ $12
01:916F   8   8   STZ $37
01:9171   8   8   STZ $3E
01:9173   8   8   LDA $09E9
01:9176   8   8   AND #$70
01:9178   8   8   ORA #$06
01:917A   8   8   STA $11           ; Copy $09E9 bits 4..6 and set bits 1 and 2.
01:917C   8   8   JSR $8C2F         ; Derive position from the player. The zero-index path at $8C42 leaves coordinates unchanged and returns M8/X8.
```

### 01:917F

Test submerged launch before reading directions.

```asm
; Source    M   X   Instruction       Interpretation
01:917F   8   8   REP #$20          ; Widen A for integer Y.
01:9181  16   8   LDA $08
01:9183  16   8   JSL $02DF16       ; Check stage-specific water and Y via $02:DF16.
01:9187  16   8   SEP #$20          ; Narrow A without changing carry.
01:9189   8   8   BCC $01:919B      ; Carry clear selects the ordinary launch.
01:918B   8   8   LDA #$04
01:918D   8   8   STA $02           ; Carry set selects action four.
01:918F   8   8   INC $30           ; Increment the contact gate.
01:9191   8   8   LDA #$14
01:9193   8   8   STA $38           ; Set the emission countdown to 20.
01:9195   8   8   LDA #$3C
01:9197   8   8   STA $39           ; Set the lifetime countdown to 60.
01:9199   8   8   BRA $01:91F1      ; Run the water action immediately on this call.
```

### 01:919B

Neutral launch and fallback from the bit-2 test.

```asm
; Source    M   X   Instruction       Interpretation
01:919B   8   8   REP #$20          ; M16 for input but X8 for row offsets.
01:919D  16   8   LDA $0A0F         ; Read the current input word.
01:91A0  16   8   AND #$000F
01:91A3  16   8   BNE $01:91A9      ; Nonzero low nibble goes to the bit-3 test.
01:91A5  16   8   LDX #$00          ; Zero or a later failed bit-2 test selects row zero.
01:91A7  16   8   BRA $01:91BD      ; Skip all remaining selection logic.
```

### 01:91A9

Bit 3 wins, even with bit 2 set.

```asm
; Source    M   X   Instruction       Interpretation
01:91A9  16   8   BIT #$0008
01:91AC  16   8   BEQ $01:91B2      ; A clear bit 3 continues to the bit-2 test.
01:91AE  16   8   LDX #$04          ; Select byte offset four for up.
01:91B0  16   8   BRA $01:91BD      ; Use the common word loader.
```

### 01:91B2

Bit 2 decides between down and the neutral fallback.

```asm
; Source    M   X   Instruction       Interpretation
01:91B2  16   8   BIT #$0004
01:91B5  16   8   BEQ $01:91A5      ; Signed branch byte $EE sends clear bit 2 back to $91A5, including horizontal-only input.
01:91B7  16   8   LDX #$08          ; Select byte offset eight for down.
01:91B9  16   8   BRA $01:91BD      ; Jump over the following two-byte load.
```

### 01:91BD

Load signed velocities under DBR $06 with four bytes per row.

```asm
; Source    M   X   Instruction       Interpretation
01:91BD  16   8   LDA $B893,X       ; Read horizontal magnitude at $06:B893 + X.
01:91C0  16   8   BIT $10           ; M16 BIT takes V from bit 6 of +$11.
01:91C2  16   8   BVS $01:91C8      ; Keep positive magnitude if set. Otherwise negate the word.
01:91C4  16   8   EOR #$FFFF
01:91C7  16   8   INC A
01:91C8  16   8   STA $1A           ; Store signed horizontal speed.
01:91CA  16   8   LDA $B895,X       ; Read vertical speed at $06:B895 + X.
01:91CD  16   8   STA $1C           ; Store the value subtracted from screen Y.
01:91CF  16   8   LDA #$0020
01:91D2  16   8   STA $1E           ; Set vertical acceleration $20 and horizontal acceleration zero.
01:91D4  16   8   LDA #$B87F
01:91D7  16   8   STA $20           ; Install terrain descriptor $B87F.
01:91D9  16   8   LDA #$DE72
01:91DC  16   8   STA $31           ; Store the shared service parameter $DE72.
01:91DE  16   8   SEP #$20          ; Restore M8.
```

### 01:91E0

Complete the ordinary launch before movement.

```asm
; Source    M   X   Instruction       Interpretation
01:91E0   8   8   LDA #$05
01:91E2   8   8   STA $16           ; Store group five.
01:91E4   8   8   LDA #$02
01:91E6   8   8   JSL $04B967       ; Select sequence two.
01:91EA   8   8   JSL $04BCA2       ; Run the shared update service.
01:91EE   8   8   JMP $9460         ; Display and test visibility without moving on this initialization path.
```

### 01:91F1

Mode $02 selects travel, splash or submerged behavior.

```asm
; Source    M   X   Instruction       Interpretation
01:91F1   8   8   LDX $02           ; Index by even +$02.
01:91F3   8   8   JMP ($91F6,X)     ; Tail-dispatch through the three words at $91F6.
```

### 01:A331

Find an available bit in the shared mask.

```asm
; Source    M   X   Instruction       Interpretation
01:A331   8   8   LDA #$01
01:A333   8   8   STA $0000         ; Start a one-bit candidate in absolute scratch.
01:A336   8   8   LDY #$00
01:A338   8   8   LDA $1F64         ; Read $1F64 once.
01:A33B   8   8   LSR A             ; Shift the source byte toward carry.
01:A33C   8   8   BCC $01:A344      ; A clear bit ends the search.
01:A33E   8   8   ASL $0000         ; Shift the candidate left each time an occupied bit is passed.
01:A341   8   8   INY
01:A342   8   8   BRA $01:A33B      ; Eight occupied bits wrap the candidate to zero.
```

### 01:A344

Reserve and return the candidate.

```asm
; Source    M   X   Instruction       Interpretation
01:A344   8   8   LDA $0000         ; Read the candidate, zero if all eight bits are occupied.
01:A347   8   8   TSB $1F64         ; TSB sets Z for no preexisting overlap and then merges the mask. With an unchanged $1F64, Z is set even when the mask is nonzero.
01:A34A   8   8   RTS
```

### 80:DB9F

Regular scan of nine $40-byte player weapon records.

```asm
; Source    M   X   Instruction       Interpretation
80:DB9F   8   8   REP #$20
80:DBA1  16   8   LDA #$10D8
80:DBA4  16   8   TCD               ; Set D from the record base.
80:DBA5  16   8   SEP #$30          ; Force byte registers.
80:DBA7   8   8   LDA $00
80:DBA9   8   8   BEQ $80:DBAE      ; Skip empty slots.
80:DBAB   8   8   JSR $DBEF         ; Snapshot position before dispatch.
80:DBAE   8   8   LDA $1F25
80:DBB1   8   8   BNE $80:DBDC      ; A change in $1F25 redirects to the restricted loop tail.
80:DBB3   8   8   REP #$21
80:DBB5  16   8   TDC
80:DBB6  16   8   ADC #$0040        ; Step $40 bytes.
80:DBB9  16   8   CMP #$1318
80:DBBC  16   8   BCC $80:DBA4      ; Repeat up to but excluding $1318.
80:DBBE  16   8   SEP #$30
80:DBC0   8   8   RTS
```

### 80:DBC1

Restricted scan omits the position snapshot.

```asm
; Source    M   X   Instruction       Interpretation
80:DBC1   8   8   REP #$20
80:DBC3  16   8   LDA #$10D8
80:DBC6  16   8   TCD
80:DBC7  16   8   SEP #$30          ; Set M8/X8 after installing the slot D.
80:DBC9   8   8   LDA $00
80:DBCB   8   8   BEQ $80:DBDC      ; Skip zero.
80:DBCD   8   8   BPL $80:DBD4      ; Positive status allows display only.
80:DBCF   8   8   JSR $DBF9         ; Negative status enters the dispatch directly.
80:DBD2   8   8   BRA $80:DBDC      ; Continue at the restricted loop tail.
```

### 80:DBD4

Conditional display and restricted iteration.

```asm
; Source    M   X   Instruction       Interpretation
80:DBD4   8   8   LDA $0E
80:DBD6   8   8   BPL $80:DBDC      ; Positive or zero +$0E skips display.
80:DBD8   8   8   JSL $02D636       ; Refresh display without advancing the weapon.
80:DBDC   8   8   LDA $1F25
80:DBDF   8   8   BEQ $80:DBAE      ; Zero $1F25 switches to the regular tail.
80:DBE1   8   8   REP #$21
80:DBE3  16   8   TDC
80:DBE4  16   8   ADC #$0040        ; Step $40 bytes.
80:DBE7  16   8   CMP #$1318
80:DBEA  16   8   BCC $80:DBC6      ; Iterate below $1318.
80:DBEC  16   8   SEP #$30
80:DBEE   8   8   RTS
```

### 01:91FC

Travel updates position before clamping stored vertical speed.

```asm
; Source    M   X   Instruction       Interpretation
01:91FC   8   8   JSL $02D6F8       ; Subtract acceleration then integrate fractional X and Y.
01:9200   8   8   LDA #$FA
01:9202   8   8   CMP $1D
01:9204   8   8   BMI $01:9208      ; The sign of $FA minus +$1D controls the high-byte clamp.
01:9206   8   8   STA $1D           ; Replace only the high byte. The low byte and completed movement survive.
01:9208   8   8   STZ $2A           ; Clear the sample offset.
01:920A   8   8   JSL $04BE4F       ; Read the material.
01:920E   8   8   CMP #$0E
01:9210   8   8   BNE $01:9219      ; Other values go to the terrain test.
01:9212   8   8   JSR $9340         ; For $0E align the lower edge to a 16-pixel boundary. Return M16.
```

### 01:9215

Surface contact joins floor impact.

```asm
; Source    M   X   Instruction       Interpretation
01:9215  16   8   SEP #$20          ; Restore byte A after alignment.
01:9217   8   8   BRA $01:9249      ; Ignore side terrain on this path.
```

### 01:9219

Ordinary terrain check.

```asm
; Source    M   X   Instruction       Interpretation
01:9219   8   8   JSL $04C0F7       ; Test both axes through the descriptor.
01:921D   8   8   LDA $2B
01:921F   8   8   BNE $01:922C      ; Any flag enters impact selection.
01:9221   8   8   JSL $04B94A       ; Advance sequence only on clear terrain here.
01:9225   8   8   JSL $04BCA2       ; Run the shared update service.
01:9229   8   8   JMP $9460         ; Display and test visibility.
```

### 01:922C

Prioritize wall bits over floor and ceiling.

```asm
; Source    M   X   Instruction       Interpretation
01:922C   8   8   LSR A
01:922D   8   8   BCS $01:923B      ; Bit 0 selects wall.
01:922F   8   8   LSR A
01:9230   8   8   BCS $01:923B      ; Bit 1 also selects wall.
01:9232   8   8   LSR A
01:9233   8   8   BCS $01:9249      ; Bit 2 selects floor.
01:9235   8   8   LDX #$01          ; Other nonzero values use row one and sequence $0A.
01:9237   8   8   LDA #$0A
01:9239   8   8   BRA $01:924D      ; Join common impact.
```

### 01:923B

Wall impact.

```asm
; Source    M   X   Instruction       Interpretation
01:923B   8   8   LDA #$0B          ; Preserve sequence $0B in X temporarily.
01:923D   8   8   TAX
01:923E   8   8   LDA $11
01:9240   8   8   EOR #$40
01:9242   8   8   STA $11           ; Toggle facing bit 6.
01:9244   8   8   TXA
01:9245   8   8   LDX #$00          ; Select surface row zero.
01:9247   8   8   BRA $01:924D      ; Join common impact.
```

### 01:9249

Floor and common impact.

```asm
; Source    M   X   Instruction       Interpretation
01:9249   8   8   LDX #$02          ; Select row two and sequence seven.
01:924B   8   8   LDA #$07
01:924D   8   8   STX $3A           ; Store surface index as a zero-extended word.
01:924F   8   8   STZ $3B
01:9251   8   8   JSL $04B967       ; Select the impact sequence.
01:9255   8   8   SEP #$20
01:9257   8   8   LDA #$01
01:9259   8   8   STA $30           ; Disable further contact.
01:925B   8   8   STA $37           ; Set pending marker latch one.
01:925D   8   8   LDA #$42
01:925F   8   8   JSL $01802B       ; Request the impact command.
01:9263   8   8   INC $02           ; Advance action by two.
01:9265   8   8   INC $02
01:9267   8   8   JMP $9460         ; Display immediately.
```

### 01:926A

Submerged action tests lifetime before decrement.

```asm
; Source    M   X   Instruction       Interpretation
01:926A   8   8   LDA $39
01:926C   8   8   BNE $01:9273      ; Nonzero runs the timing helper.
01:926E   8   8   LDA #$0A
01:9270   8   8   STA $01           ; A call starting at zero selects cleanup.
01:9272   8   8   RTL
```

### 01:9273

Decrement lifetime including the launch call.

```asm
; Source    M   X   Instruction       Interpretation
01:9273   8   8   DEC $39           ; The initial 60 becomes 59 immediately.
01:9275   8   8   JSR $935B         ; Run the emission window helper.
01:9278   8   8   RTL
```

### 01:9279

Modes four, six and eight share the contact override.

```asm
; Source    M   X   Instruction       Interpretation
01:9279   8   8   LDA $37
01:927B   8   8   BEQ $01:9284      ; Zero +$37 selects the one-time setup.
01:927D   8   8   LDA #$02
01:927F   8   8   STA $01           ; Otherwise restore mode two.
01:9281   8   8   JMP $91F1         ; Dispatch the current action immediately.
```

### 01:9284

Single setup while +$37 is zero.

```asm
; Source    M   X   Instruction       Interpretation
01:9284   8   8   LDA $3E
01:9286   8   8   BNE $01:9298      ; Nonzero +$3E skips reinitialization.
01:9288   8   8   LDA #$01
01:928A   8   8   STA $3E           ; Mark initialized.
01:928C   8   8   LDA #$02
01:928E   8   8   STA $3A           ; Choose row two.
01:9290   8   8   STZ $3B
01:9292   8   8   LDA #$06
01:9294   8   8   JSL $04B967       ; Select sequence six.
01:9298   8   8   BRA $01:92AF      ; Skip fragment creation and join the effect pass.
```

### 01:929A

Splash checks the existing sequence marker before advancing.

```asm
; Source    M   X   Instruction       Interpretation
01:929A   8   8   LDA $37
01:929C   8   8   BMI $01:92AF      ; Negative +$37 means already consumed.
01:929E   8   8   LDA $0F
01:92A0   8   8   BEQ $01:92AF      ; A zero marker waits.
01:92A2   8   8   BMI $01:92AF      ; A negative marker also waits. The accepted range is $01..$7F.
01:92A4   8   8   LDA $0B
01:92A6   8   8   BNE $01:92AB      ; Nonzero parameter suppresses the burst but still consumes it.
01:92A8   8   8   JSR $92D3         ; Attempt up to four droplets.
01:92AB   8   8   LDA #$FF
01:92AD   8   8   STA $37           ; Write $FF even when allocation stopped early.
```

### 01:92AF

Effect pass and completion test after sequence advancement.

```asm
; Source    M   X   Instruction       Interpretation
01:92AF   8   8   JSR $965B         ; Request the periodic effects.
01:92B2   8   8   JSL $04B94A       ; Advance before testing the end flag.
01:92B6   8   8   LDA $0F
01:92B8   8   8   BPL $01:92C4      ; Bit 7 clear keeps the current mode.
01:92BA   8   8   LDA $13
01:92BC   8   8   CMP #$01
01:92BE   8   8   BNE $01:92C4      ; Only +$13 equal to one ends this sequence.
01:92C0   8   8   LDA #$0A
01:92C2   8   8   STA $01           ; Queue cleanup.
01:92C4   8   8   JMP $9460         ; Run display processing.
```

### 01:92C7

Main weapon cleanup releases its own mask.

```asm
; Source    M   X   Instruction       Interpretation
01:92C7   8   8   LDA $3C
01:92C9   8   8   TRB $1F64         ; Clear the reserved mask from $1F64.
```

### 01:92D3

Preserve the surface word and prepare four attempts.

```asm
; Source    M   X   Instruction       Interpretation
01:92D3   8   8   PHP               ; Save width flags.
01:92D4   8   8   SEP #$20
01:92D6   8   8   REP #$10
01:92D8   8  16   LDA #$04
01:92DA   8  16   STA $3D           ; Set four remaining.
01:92DC   8  16   REP #$20
01:92DE  16  16   LDA $3A
01:92E0  16  16   PHA               ; Preserve the surface index.
01:92E1  16  16   ASL A
01:92E2  16  16   ASL A
01:92E3  16  16   ASL A
01:92E4  16  16   STA $3A           ; Multiply by eight for four two-byte entries.
01:92E6  16  16   SEP #$20          ; Select M8/X16 for allocation.
```

### 01:92E8

Allocate droplets until four succeed or the first failure.

```asm
; Source    M   X   Instruction       Interpretation
01:92E8   8  16   JSL $02D8C4       ; Search the same nine weapon slots.
01:92EC   8  16   BNE $01:9339      ; Failure restores the surface and leaves previous successes active.
01:92EE   8  16   INC $0A0D         ; Count one additional live weapon per success.
01:92F1   8  16   TXY
01:92F2   8  16   LDA #$01
01:92F4   8  16   STA $0000,Y       ; Activate the child.
01:92F7   8  16   LDA #$18
01:92F9   8  16   STA $000A,Y       ; Assign ID $18.
01:92FC   8  16   LDA #$0A
01:92FE   8  16   STA $0030,Y       ; Set the contact delay to ten.
01:9301   8  16   STA $0039,Y       ; Also delay terrain checks by ten.
01:9304   8  16   LDA $11
01:9306   8  16   STA $0011,Y       ; Copy facing and attributes.
01:9309   8  16   REP #$20
01:930B  16  16   LDX $3A           ; Read the current word index.
01:930D  16  16   LDA $05
01:930F  16  16   CLC
01:9310  16  16   ADC $06B8AD,X     ; Add signed X offset without mirroring.
01:9314  16  16   STA $0005,Y
01:9317  16  16   LDA $08
01:9319  16  16   CLC
01:931A  16  16   ADC $06B8C5,X     ; Add signed Y offset.
01:931E  16  16   STA $0008,Y
01:9321  16  16   LDA $06B8DD,X     ; Load horizontal speed before child mirroring.
01:9325  16  16   STA $001A,Y
01:9328  16  16   LDA $06B8F5,X     ; Load vertical speed.
01:932C  16  16   STA $001C,Y
01:932F  16  16   INC $3A           ; Advance the byte offset by two.
01:9331  16  16   INC $3A
01:9333  16  16   SEP #$20
01:9335   8  16   DEC $3D
01:9337   8  16   BNE $01:92E8      ; Repeat while attempts remain.
01:9339   8  16   REP #$20
01:933B  16  16   PLA
01:933C  16  16   STA $3A           ; Restore the surface word.
01:933E  16  16   PLP               ; Restore P.
```

### 01:933F

Return after restoring P.

```asm
; Source    M   X   Instruction       Interpretation
01:933F   8   8   RTS               ; Ordinary splash caller resumes with M8/X8.
```

### 01:9340

Snap water contact using the descriptor offset.

```asm
; Source    M   X   Instruction       Interpretation
01:9340   8   8   REP #$20
01:9342  16   8   LDA $B887         ; Load a word at $06:B887 and mask to low byte four.
01:9345  16   8   AND #$00FF
01:9348  16   8   STA $0000
01:934B  16   8   LDA $08
01:934D  16   8   CLC
01:934E  16   8   ADC $0000
01:9351  16   8   AND #$FFF0        ; Align Y plus four downward to a multiple of 16.
01:9354  16   8   SEC
01:9355  16   8   SBC $0000
01:9358  16   8   STA $08           ; Store ((Y + 4) AND $FFF0) - 4. The fractional byte is unchanged.
01:935A  16   8   RTS               ; Return M16 to $9215.
```

### 01:935B

Submerged launch attempts three effects every fourth call.

```asm
; Source    M   X   Instruction       Interpretation
01:935B   8   8   REP #$10
01:935D   8  16   LDA $38
01:935F   8  16   BEQ $01:93A9      ; Zero window skips emission.
01:9361   8  16   DEC A
01:9362   8  16   STA $38           ; Decrement before testing the low two bits.
01:9364   8  16   AND #$03
01:9366   8  16   BNE $01:93A9      ; Emit on remaining counts 16, 12, 8, 4 and 0.
01:9368   8  16   LDY #$0003        ; Limit this burst to three.
01:936B   8  16   JSL $02D859       ; Request a $20-byte effect slot at $1818..$1CF8.
01:936F   8  16   BNE $01:93A9      ; Stop this burst on the first failure.
01:9371   8  16   INC $0000,X       ; Activate the effect.
01:9374   8  16   LDA #$0C
01:9376   8  16   STA $000A,X       ; Write ID $0C.
01:9379   8  16   LDA #$22
01:937B   8  16   STA $000B,X       ; Set parameter $22.
01:937E   8  16   LDA $11
01:9380   8  16   AND #$0E
01:9382   8  16   STA $0011,X       ; Copy bits 1..3.
01:9385   8  16   REP #$21
01:9387  16  16   JSL $04BE35       ; Sample RNG only after allocation.
01:938B  16  16   AND #$000F
01:938E  16  16   ADC $05
01:9390  16  16   SEC
01:9391  16  16   SBC #$0008
01:9394  16  16   STA $0005,X       ; Set X to parent X plus a value from -8 to 7.
01:9397  16  16   JSL $04BE35       ; Take a second sample.
01:939B  16  16   AND #$0007
01:939E  16  16   CLC
01:939F  16  16   ADC $08
01:93A1  16  16   STA $0008,X       ; Add zero to seven to parent Y.
01:93A4  16  16   SEP #$20
01:93A6   8  16   DEY
01:93A7   8  16   BNE $01:936B      ; Repeat for remaining attempts.
```

### 01:93A9

Leave the bubble helper.

```asm
; Source    M   X   Instruction       Interpretation
01:93A9   8  16   SEP #$30          ; Normalize M8/X8 on success, exhaustion and skipped calls.
01:93AB   8   8   RTS
```

### 01:9460

Visibility tail shared with droplets.

```asm
; Source    M   X   Instruction       Interpretation
01:9460   8   8   JSL $02D636       ; Recompute display eligibility.
01:9464   8   8   LDA $0E
01:9466   8   8   BNE $01:946C      ; Nonzero keeps the selected mode.
01:9468   8   8   LDA #$0A
01:946A   8   8   STA $01           ; Zero queues mode $0A instead of freeing immediately.
01:946C   8   8   RTL
```

### 01:92CC

Shared retirement for parent and droplet.

```asm
; Source    M   X   Instruction       Interpretation
01:92CC   8   8   DEC $0A0D         ; Decrement the outstanding count. Droplets enter here directly.
01:92CF   8   8   JML $02D933       ; Clear record words +$00, +$02, +$0E and +$2C.
```

### 04:A44A

Player request for a free weapon slot.

```asm
; Source    M   X   Instruction       Interpretation
04:A44A   8   8   JSL $02D8C4       ; Search nine records via $02:D8C4. Return M8/X16, Z set on success.
```

### 04:A44E

Call selection only with a free slot.

```asm
; Source    M   X   Instruction       Interpretation
04:A44E   8  16   BNE $04:A4C5      ; A full pool skips creation.
04:A450   8  16   JSR $A4CA         ; Choose an actor ID. On ordinary acid selection the word-sized slot index is recovered via TYX.
04:A453   8  16   BEQ $04:A4C5      ; A rejected request skips activation.
```

### 04:A474

Accepted player shot initializes count and parameter.

```asm
; Source    M   X   Instruction       Interpretation
04:A474   8  16   INC $35           ; Increment player +$35, absolute $0A0D for D equal to $09D8.
04:A476   8  16   INC $0000,X       ; Activate the selected slot.
04:A479   8  16   STZ $0018,X
04:A47C   8  16   LDA $59
04:A47E   8  16   BEQ $04:A485      ; Zero skips the alternate +$18 assignment.
04:A480   8  16   LDA $A9
04:A482   8  16   STA $0018,X
04:A485   8  16   LDY #$0000        ; Default Y to zero with a three-byte LDY.
04:A488   8  16   LDA $33
04:A48A   8  16   BNE $04:A48E      ; A nonzero weapon code retains parameter zero.
04:A48C   8  16   LDY $B6
04:A48E   8  16   TYA
04:A48F   8  16   STA $000B,X       ; Store the parameter read later by the splash.
```

### 04:A4C5

Common release tail including failure.

```asm
; Source    M   X   Instruction       Interpretation
04:A4C5   8  16   SEP #$10          ; Restore byte index width.
04:A4C7   8   8   STZ $59           ; Clear player +$59.
04:A4C9   8   8   RTS
```

### 04:A4CA

Ordinary selection accepts the low release states.

```asm
; Source    M   X   Instruction       Interpretation
04:A4CA   8  16   LDA $59
04:A4CC   8  16   BEQ $04:A4F7      ; Zero enters the common selector.
04:A4CE   8  16   CMP #$01
04:A4D0   8  16   BEQ $04:A4F7      ; One also enters that selector. Other states have additional checks.
```

### 04:A4F7

Use Y as the destination while X indexes the base table.

```asm
; Source    M   X   Instruction       Interpretation
04:A4F7   8  16   TXY               ; Retain the free record in Y.
04:A4F8   8  16   LDA $B6
04:A4FA   8  16   ASL A
04:A4FB   8  16   ASL A
04:A4FC   8  16   STA $0006
04:A4FF   8  16   LDA $59
04:A501   8  16   LSR A
04:A502   8  16   CLC
04:A503   8  16   ADC $0006
04:A506   8  16   TAX
04:A507   8  16   LDA $B336,X       ; Read the base ID through DBR $06.
04:A50A   8  16   STA $000A,Y       ; Seed +$0A before the weapon override.
04:A50D   8  16   BNE $04:A51C      ; Nonzero skips fallback.
04:A50F   8  16   LDA $55
04:A511   8  16   BEQ $04:A51C      ; Zero skips fallback.
04:A513   8  16   LDA $63
04:A515   8  16   BNE $04:A51C      ; A nonzero restriction also skips fallback.
04:A517   8  16   LDA #$06
04:A519   8  16   STA $000A,Y       ; Write fallback ID six.
04:A51C   8  16   LDA #$00
04:A51E   8  16   STA $0012,Y       ; Clear the display selector.
```

### 04:A521

Special-weapon override by player selector and offset.

```asm
; Source    M   X   Instruction       Interpretation
04:A521   8  16   LDA $33
04:A523   8  16   BEQ $04:A54A      ; No weapon override for zero.
04:A525   8  16   SEP #$20
04:A527   8  16   LDA $AC
04:A529   8  16   BIT #$08
04:A52B   8  16   BNE $04:A534      ; Set bit 3 skips the cost call.
04:A52D   8  16   LDA $59
04:A52F   8  16   JSR $A55A         ; Apply the resource check and establish the table offset on the ordinary paid path.
04:A532   8  16   BCS $04:A553      ; Carry set exits.
04:A534   8  16   LDA $33
04:A536   8  16   CMP #$12
04:A538   8  16   BEQ $04:A54A      ; Selector $12 skips the override.
04:A53A   8  16   LDA $33
04:A53C   8  16   LSR A             ; Halve the even weapon code.
04:A53D   8  16   CLC
04:A53E   8  16   ADC $0004         ; Add absolute scratch $0004. For code two and offset zero the result is one.
04:A541   8  16   TAX
04:A542   8  16   LDA $B38B,X       ; Read $06:B38B + X. $06:B38C contains $07.
04:A545   8  16   BMI $04:A553      ; Negative values exit before the store.
04:A547   8  16   STA $000A,Y       ; Write this pool-local ID to the free slot.
04:A54A   8  16   LDA #$00
04:A54C   8  16   STA $0012,Y       ; Clear its selector.
04:A54F   8  16   LDA $000A,Y
04:A552   8  16   TYX               ; Recover the destination in X.
04:A553   8  16   SEP #$20
04:A555   8  16   RTS
```

### 80:F86C

ID $18 droplet bridge in the same pool.

```asm
; Source    M   X   Instruction       Interpretation
80:F86C   8   8   JSL $0193AC       ; Enter $01:93AC for each allocated droplet.
80:F870   8   8   RTS               ; Return to the weapon scan.
```

### 01:93AC

Droplet main mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:93AC   8   8   LDX $01           ; Read the droplet mode.
01:93AE   8   8   JMP ($93B1,X)     ; Use $93B1 plus the even mode. Cleanup bypasses the parent mask release.
```

### 01:93BD

Initialize a droplet without another mask reservation.

```asm
; Source    M   X   Instruction       Interpretation
01:93BD   8   8   LDA #$02
01:93BF   8   8   STA $01           ; Select active mode.
01:93C1   8   8   LDA #$FF
01:93C3   8   8   STA $10           ; Write $FF below the copied facing byte.
01:93C5   8   8   STZ $18
01:93C7   8   8   STZ $12
01:93C9   8   8   REP #$20
01:93CB  16   8   BIT $10
01:93CD  16   8   BVS $01:93D7      ; M16 BIT reads bit 6 of +$11. Keep the horizontal velocity when set.
01:93CF  16   8   LDA $1A
01:93D1  16   8   EOR #$FFFF
01:93D4  16   8   INC A
01:93D5  16   8   STA $1A           ; Otherwise negate only horizontal speed.
01:93D7  16   8   LDA #$0030
01:93DA  16   8   STA $1E           ; Set gravity to $30.
01:93DC  16   8   LDA #$B8A3
01:93DF  16   8   STA $20           ; Store the child terrain pointer.
01:93E1  16   8   LDA #$DE72
01:93E4  16   8   STA $31           ; Store the shared parameter.
01:93E6  16   8   SEP #$20
01:93E8   8   8   LDA #$05
01:93EA   8   8   STA $16           ; Store group five.
01:93EC   8   8   LDA #$04
01:93EE   8   8   JSL $04B967       ; Select sequence four.
01:93F2   8   8   JSL $04BCA2       ; Run the update service.
01:93F6   8   8   JMP $9460         ; Use the common visibility tail.
```

### 01:93F9

Droplet action dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:93F9   8   8   LDX $02           ; Read the raw even action.
01:93FB   8   8   JMP ($93FE,X)     ; Two words at $93FE select movement or the termination sequence.
```

### 01:9402

Separate arming and terrain delays.

```asm
; Source    M   X   Instruction       Interpretation
01:9402   8   8   LDA $30
01:9404   8   8   BEQ $01:9408      ; A zero contact counter stays zero.
01:9406   8   8   DEC $30           ; Otherwise decrement before movement.
01:9408   8   8   JSL $02D6F8       ; Integrate using child gravity.
01:940C   8   8   LDA #$FA
01:940E   8   8   CMP $1D
01:9410   8   8   BMI $01:9414      ; Test the high byte after movement.
01:9412   8   8   STA $1D           ; Clamp only that high byte.
01:9414   8   8   LDA $39
01:9416   8   8   BEQ $01:941C      ; Only a call starting at zero tests material.
01:9418   8   8   DEC $39           ; Decrement the terrain delay.
01:941A   8   8   BRA $01:9437      ; Skip all contacts on the first ten movement calls.
```

### 01:941C

Test water first, then terrain on odd global frames.

```asm
; Source    M   X   Instruction       Interpretation
01:941C   8   8   JSL $04BE4F       ; Sample material after the delay.
01:9420   8   8   CMP #$0E
01:9422   8   8   BEQ $01:9442      ; Material $0E ends travel.
01:9424   8   8   CMP #$0D
01:9426   8   8   BEQ $01:9442      ; Material $0D also ends travel.
01:9428   8   8   LDA $09CC
01:942B   8   8   BIT #$01
01:942D   8   8   BEQ $01:9437      ; Even global frame skips the terrain helper.
01:942F   8   8   JSL $04C0F7       ; Refresh terrain flags on odd frames.
01:9433   8   8   LDA $2B
01:9435   8   8   BNE $01:9442      ; A nonzero flag selects impact.
01:9437   8   8   JSL $04B94A       ; Advance the sequence.
01:943B   8   8   JSL $04BCA2       ; Run the shared update service.
01:943F   8   8   JMP $9460         ; Use the common visibility tail.
```

### 01:9442

Droplet impact.

```asm
; Source    M   X   Instruction       Interpretation
01:9442   8   8   INC $02           ; Increment action twice to reach offset two.
01:9444   8   8   INC $02
01:9446   8   8   LDA #$01
01:9448   8   8   STA $30           ; Disable contact.
01:944A   8   8   LDA #$05
01:944C   8   8   JSL $04B967       ; Select sequence five.
01:9450   8   8   JMP $9460         ; Use the visibility tail.
```

### 01:9453

Alternate droplet contact modes.

```asm
; Source    M   X   Instruction       Interpretation
01:9453   8   8   LDA #$04
01:9455   8   8   STA $02           ; Set action four.
01:9457   8   8   LDA #$02
01:9459   8   8   STA $3A           ; Set surface word two before falling through.
01:945B   8   8   STZ $3B
```

### 01:945D

Droplet end sequence.

```asm
; Source    M   X   Instruction       Interpretation
01:945D   8   8   JMP $92B2         ; Join after the periodic effect pass, bypassing the parent burst test.
```

### 01:965B

Periodic splash attempts three effects on frames divisible by 16.

```asm
; Source    M   X   Instruction       Interpretation
01:965B   8   8   PHP
01:965C   8   8   SEP #$20
01:965E   8   8   REP #$10
01:9660   8  16   LDA $09CC
01:9663   8  16   AND #$0F
01:9665   8  16   BNE $01:969C      ; Skip when the low nibble is nonzero.
01:9667   8  16   LDA #$03
01:9669   8  16   STA $3D           ; Start three attempts.
01:966B   8  16   REP #$20
01:966D  16  16   LDA $3A
01:966F  16  16   PHA               ; Preserve the row word.
01:9670  16  16   AND #$00FF
01:9673  16  16   ASL A
01:9674  16  16   ASL A
01:9675  16  16   ASL A
01:9676  16  16   STA $3A           ; Mask to a byte and multiply by eight.
01:9678  16  16   REP #$20
01:967A  16  16   LDX $3A
01:967C  16  16   LDA $06B90D,X     ; Read the indexed X offset.
01:9680  16  16   STA $0000
01:9683  16  16   LDA $06B8C5,X     ; Read the corresponding Y offset.
01:9687  16  16   STA $0002
01:968A  16  16   JSR $969E         ; Attempt one independent effect allocation.
01:968D  16  16   INC $3A           ; Advance to the next word.
01:968F  16  16   INC $3A
01:9691  16  16   SEP #$20
01:9693   8  16   DEC $3D
01:9695   8  16   BNE $01:9678      ; Continue even if the previous request failed.
01:9697   8  16   REP #$20
01:9699  16  16   PLA
01:969A  16  16   STA $3A           ; Restore the row.
01:969C  16  16   PLP               ; Restore caller widths.
```

### 01:969D

Return to the splash sequence.

```asm
; Source    M   X   Instruction       Interpretation
01:969D   8   8   RTS               ; Resume with the saved M8/X8.
```

### 01:969E

One periodic effect attempt with a local width save.

```asm
; Source    M   X   Instruction       Interpretation
01:969E  16  16   PHP               ; Preserve M16/X16.
01:969F  16  16   SEP #$20
01:96A1   8  16   JSL $02D859       ; Allocate from the $1818 pool with M8/X16.
01:96A5   8  16   BNE $01:96E8      ; Failure skips this attempt including its RNG call.
01:96A7   8  16   INC $0000,X       ; Activate the child.
01:96AA   8  16   LDA #$10
01:96AC   8  16   STA $000A,X       ; Assign ID $10.
01:96AF   8  16   LDA #$0D
01:96B1   8  16   STA $000B,X       ; Set parameter $0D.
01:96B4   8  16   LDA #$10
01:96B6   8  16   STA $0002,X       ; Set its action to $10.
01:96B9   8  16   LDA $11
01:96BB   8  16   AND #$70
01:96BD   8  16   STA $0011,X       ; Copy attribute bits 4..6.
01:96C0   8  16   STZ $0018,X
01:96C3   8  16   REP #$20
01:96C5  16  16   LDA $0000
01:96C8  16  16   CLC
01:96C9  16  16   ADC $05
01:96CB  16  16   STA $0005,X       ; Store X with the table offset.
01:96CE  16  16   LDA $0002
01:96D1  16  16   CLC
01:96D2  16  16   ADC $08
01:96D4  16  16   STA $0008,X       ; Store Y with the table offset.
01:96D7  16  16   STZ $001A,X       ; Zero horizontal movement.
01:96DA  16  16   JSL $04BE35       ; Sample RNG on success.
01:96DE  16  16   AND #$00FF
01:96E1  16  16   CLC
01:96E2  16  16   ADC #$0100
01:96E5  16  16   STA $001C,X       ; Set vertical movement in $0100..$01FF.
01:96E8  16  16   PLP               ; Restore caller widths.
```

### 01:96E9

Return to the three-attempt loop.

```asm
; Source    M   X   Instruction       Interpretation
01:96E9  16  16   RTS               ; Resume word-sized iteration after PLP.
```

### 02:DF16

Muzzle water gate for stage four.

```asm
; Source    M   X   Instruction       Interpretation
02:DF16  16   8   PHP               ; Save status. This caller supplies M16/X8.
02:DF17  16   8   REP #$20
02:DF19  16   8   STA $0002         ; Save integer Y in absolute scratch.
02:DF1C  16   8   LDA $1FAE
02:DF1F  16   8   AND #$00FF
02:DF22  16   8   CMP #$0004
02:DF25  16   8   BNE $02:DF2F      ; Other stages go to the second test.
02:DF27  16   8   LDA #$03C0
02:DF2A  16   8   STA $0000         ; Set the threshold to $03C0.
02:DF2D  16   8   BRA $02:DF4E      ; Join the water-enable test.
```

### 02:DF2F

Stage $0B splits at camera X $1000.

```asm
; Source    M   X   Instruction       Interpretation
02:DF2F  16   8   CMP #$000B
02:DF32  16   8   BNE $02:DF4C      ; Other stages bypass immersion.
02:DF34  16   8   LDA $1E5D
02:DF37  16   8   CMP #$1000
02:DF3A  16   8   BCS $02:DF44      ; Select the later region when camera X reaches $1000.
02:DF3C  16   8   LDA #$0830
02:DF3F  16   8   STA $0000         ; Earlier threshold $0830.
02:DF42  16   8   BRA $02:DF4E      ; Join common test.
```

### 02:DF44

Later threshold for stage $0B.

```asm
; Source    M   X   Instruction       Interpretation
02:DF44  16   8   LDA #$0200
02:DF47  16   8   STA $0000         ; Use $0200.
02:DF4A  16   8   BRA $02:DF4E      ; Join the common test.
```

### 02:DF4C

All other stages.

```asm
; Source    M   X   Instruction       Interpretation
02:DF4C  16   8   BRA $02:DF61      ; Return carry clear.
```

### 02:DF4E

Require the water flag and a nonnegative Y difference.

```asm
; Source    M   X   Instruction       Interpretation
02:DF4E  16   8   LDA $1F53
02:DF51  16   8   BIT #$0001
02:DF54  16   8   BEQ $02:DF61      ; Bit zero clear bypasses immersion.
02:DF56  16   8   LDA $0002
02:DF59  16   8   CMP $0000
02:DF5C  16   8   BMI $02:DF61      ; A negative Y minus threshold takes the dry path.
02:DF5E  16   8   PLP               ; Restore input widths.
```

### 02:DF5F

Submerged return.

```asm
; Source    M   X   Instruction       Interpretation
02:DF5F  16   8   SEC               ; Carry set selects the stationary branch.
02:DF60  16   8   RTL
```

### 02:DF61

Restore the dry path status.

```asm
; Source    M   X   Instruction       Interpretation
02:DF61  16   8   PLP               ; Restore input widths.
```

### 02:DF62

Dry return.

```asm
; Source    M   X   Instruction       Interpretation
02:DF62  16   8   CLC               ; Carry clear selects the launch table.
02:DF63  16   8   RTL
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Cpu65816.cs`
- `docs/parity/x3-acid-burst/README.md`
- `XSharp/Engine/Entities/Weapons/X3AcidBurstWeapon.cs`
- `XSharp.Tests/AcidBurstTests.cs`

## Open questions

- A native input and state trace is still needed to confirm what values reach $0A0F, any alternate entry to $91BB and the initial position with a horizontal-only input. Compare +$1A before the first movement update. The table alone cannot resolve this difference.
- No direct stage placement query applies to this pool. Literal ID $07 writes in the $0B48, $1318 and $1818 pools do not select this handler. Charged releases and external receiver logic remain separate.
- No emulation, media analysis or managed regression execution. Exact scheduling of collision writes, marker values, saturation cases and external slot reuse remains to be measured.
- The managed ordinary water-surface branch aligns integer Y directly to a 16-pixel boundary. Compare it against the descriptor-adjusted formula at $01:9340 after accounting for the two coordinate origins. The managed emission test checks bit zero, while the native latch accepts any positive marker. Actual equivalence depends on the sequence flags seen at runtime.
