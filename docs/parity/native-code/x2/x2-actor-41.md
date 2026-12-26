# X2 — Stage $05 falling map blocks, type 3 ID $41 and type 0 owner $15

X2 USA has no direct type 3 ID $41 in the 13 event streams. Stage $05 native index 59 at $29:E75D places type 0 ID $15 with parameter zero at (3960,400), confirmed in events/native.json. It creates $41 children through $03:EA34 while player X is in [$1018,$14D8). It draws six distinct camera-relative columns before checking the outstanding count, even when all six are full. An allocation or bounds failure consumes a retry without changing the candidate. A locked or full column terminates the batch. Alarm changes increase the speed of future children. The falling body either explodes on contact or lands, increments a column counter and copies live map words from 512 pixels below. The first update can integrate twice. The controller uses M8/X8 for normal dispatch, data bank $06 for tables, program bank $03 for local words, and long accesses to the shared counters and map.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $41, D=$0D18+$40*slot | +$00 | 1 | Activation byte incremented only after successful admission. The allocator tests a whole word. | `03:EA2F`, `80:D1C9`, `00:DAEA`, `03:CF63` |
| Type 3 ID $41, D=$0D18+$40*slot | +$01 | 1 | Lifecycle offset zero on creation, two after generic initialization. | `03:CD6F`, `03:CD79` |
| Type 3 ID $41, D=$0D18+$40*slot | +$02 | 1 | Even offset into falling, landing, destruction or final handling. | `03:CDA7`, `03:CDCE`, `03:CE0E`, `03:CE2E`, `03:CE4C`, `03:CEC6` |
| Type 3 ID $41, D=$0D18+$40*slot | +$04 | 3 | X fraction followed by integer word. Spawn writes only the integer. Column calculation reads the integer. | `03:E9F9`, `80:D213`, `03:CE62`, `03:CF4F` |
| Type 3 ID $41, D=$0D18+$40*slot | +$07 | 3 | Y fraction and integer word. Spawn aligns the integer to a 32-pixel row and leaves the fraction in place. | `03:EA06`, `80:D217`, `03:CDAF`, `03:CDF9`, `03:CEDE` |
| Type 3 ID $41, D=$0D18+$40*slot | +$0A | 1 | Local ID $41 supplied by the owner. | `03:EA32`, `03:EA34`, `80:D221` |
| Type 3 ID $41, D=$0D18+$40*slot | +$0E | 1 | Visibility. The dispatcher clears bit seven. $00:D859 can set $81 on the in-window branch after a substate clears the slot. | `80:D21F`, `03:CDD3` |
| Type 3 ID $41, D=$0D18+$40*slot | +$0F | 1 | Bit seven gates landing and finalization. $00:DB5C clears this byte with +$0E. | `03:CE53`, `03:CED5`, `03:CED8`, `03:CF63` |
| Type 3 ID $41, D=$0D18+$40*slot | +$12 | 1 | Draw selector six. The in-window path uses the bank $00 word at $D895 and queues a record address when the $0800 list count is below 32. | `03:CD83`, `03:CDD3` |
| Type 3 ID $41, D=$0D18+$40*slot | +$13 | 1 | Animation countdown. Landing selects duration one and advances once that update. | `03:CE12`, `03:CE4E` |
| Type 3 ID $41, D=$0D18+$40*slot | +$1A | 2 | Horizontal velocity zero. | `03:CD8F`, `03:CDA9` |
| Type 3 ID $41, D=$0D18+$40*slot | +$1C | 2 | Signed 8.8 velocity subtracted from Y. Five words at $06:D53B provide downward steps of 2 through 6 pixels for speed tiers zero through four. | `03:CD95`, `03:CD98`, `03:CDA9`, `03:CDF3` |
| Type 3 ID $41, D=$0D18+$40*slot | +$20 | 2 | Collision descriptor at $06:D531, centered with half-extents of 16. | `03:CD9D`, `03:CE37` |
| Type 3 ID $41, D=$0D18+$40*slot | +$22 | 4 | Previous integer X and Y. | `80:D215`, `80:D219` |
| Type 3 ID $41, D=$0D18+$40*slot | +$26 | 1 | Contact damage one. | `03:CD87`, `03:CE22` |
| Type 3 ID $41, D=$0D18+$40*slot | +$27 | 1 | HP two. Weapon survival tests low seven bits. | `03:CD8B`, `03:CE1C`, `03:CE1E` |
| Type 3 ID $41, D=$0D18+$40*slot | +$28 | 1 | Damage response selector $0E. | `03:CD7F`, `03:CE16` |
| Type 3 ID $41, D=$0D18+$40*slot | +$2B | 1 | Floor flag in bit two. | `03:CDBC`, `03:CDBE`, `03:CE06`, `03:CE08` |
| Type 3 ID $41, D=$0D18+$40*slot | +$33 | 2 | 16-bit owner slot address from D. The child uses this directly as a low WRAM base without checking owner identity. | `03:E9C7`, `03:CDC4`, `03:CDC6`, `03:CE59`, `03:CE5B`, `03:CECE`, `03:CED0` |
| Type 3 ID $41, D=$0D18+$40*slot | +$36 | 1 | Speed tier inherited at creation. Already falling children do not resample the alarm. | `03:EA39`, `03:CD91`, `03:CD94` |
| Type 0 ID $15, D=$1518+$30*slot | +$01 | 1 | Offset zero resets both arrays and two processes the signal. | `03:E938`, `03:E944` |
| Type 0 ID $15, D=$1518+$30*slot | +$1F | 1 | Previous alarm sample. | `03:E94A`, `03:E95E`, `03:E9B0` |
| Type 0 ID $15, D=$1518+$30*slot | +$26 | 1 | Outstanding count and next candidate index. A landing decrements this before releasing the column. | `03:E946`, `03:E9B6`, `03:E9CD`, `03:EA3C`, `03:CDC6`, `03:CE5B`, `03:CED0` |
| Type 0 ID $15, D=$1518+$30*slot | +$27 | 6 | Six distinct low nibbles from random draws. Units are 32-pixel columns. | `03:E995`, `03:E99C`, `03:E9D3` |
| Type 0 ID $15, D=$1518+$30*slot | +$2F | 1 | Speed tier increments when the alarm changes to a nonzero value. Saturates at four. | `03:E948`, `03:E962`, `03:E96A`, `03:EA37` |
| Low WRAM mirror | +$1F57 | 1 | Alarm byte incremented by the stage spotlight at $29:99FF, cleared on recovery at $29:9A9B. | `03:E959`, `03:E9AD` |
| WRAM bank $7F | +$CD90 | 38 | Column counts. Capacities are bytes starting at $06:E6EE. The center limits use columns 1..37. Columns 29 and 34 have zero capacity, so either candidate terminates the batch even with no prior landings. | `03:E950`, `03:EA1F`, `03:EA23`, `03:CE70`, `03:CE74`, `03:CE7A` |
| WRAM bank $7F | +$CDB6 | 38 | One lock byte per column. Set before activation, cleared during release. | `03:E950`, `03:EA19`, `03:EA2A`, `03:CF5F` |
| Absolute scratch | +$0000 | 4 | Map request X and Y words. The source lookup adds 512 pixels to Y. | `03:CE86`, `03:CE8F`, `03:CF14`, `03:CF1B`, `03:CF36` |
| WRAM bank $7E, indexed map | +$2800 | 2 | Word indexed by X. $08:CC3C computes scene ID times 512 plus twice the within-scene cell from $7E:E800 and the 16-pixel coordinates. | `03:CF26`, `03:CF40` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FC10` | `9F FD` | `80` | `80:FD9F` | `80:D225` | Unique word for this veneer among the 128 possible doubled byte offsets. |
| `80:FDA0` | `6F CD 03` | encoded | `03:CD6F` | `80:FD9F` | Long call from the ID $41 bridge. |
| `03:CD75` | `79 CD` | `03` | `03:CD79` | `03:CD71` | Initialize. |
| `03:CD77` | `CE CD` | `03` | `03:CDCE` | `03:CD71` | Active processing. |
| `03:CDD8` | `E0 CD` | `03` | `03:CDE0` | `03:CDD0` | Falling. |
| `03:CDDA` | `53 CE` | `03` | `03:CE53` | `03:CDD0` | Landing. |
| `03:CDDC` | `CC CE` | `03` | `03:CECC` | `03:CDD0` | Deferred destruction. |
| `03:CDDE` | `D8 CE` | `03` | `03:CED8` | `03:CDD0` | Final map handling. |
| `80:F5C4` | `35 F6` | `80` | `80:F635` | `80:D005` | Bank $80 word for type 0 ID $15. |
| `80:F636` | `38 E9 03` | encoded | `03:E938` | `80:F635` | Long call to the spawning controller. |
| `03:E93E` | `42 E9` | `03` | `03:E942` | `03:E93A` | Prepare both arrays. |
| `03:E940` | `59 E9` | `03` | `03:E959` | `03:E93A` | Process the alarm and region gates. |
| `03:E9A9` | `B3 E9` | `03` | `03:E9B3` | `03:E9A8` | Replenish after candidate selection. |
| `03:E9BF` | `E5 DA 00` | encoded | `00:DAE5` | `03:E9BE` | Find free type 3 record. |
| `03:CDD4` | `59 D8 00` | encoded | `00:D859` | `03:CDD3` | Visibility pass after the active substate. |
| `03:CDAA` | `AF D9 00` | encoded | `00:D9AF` | `03:CDA9` | Apply velocity and preserve status. |
| `03:CE13` | `90 C6 08` | encoded | `08:C690` | `03:CE12` | Select landing script one. |
| `03:CE4F` | `73 C6 08` | encoded | `08:C673` | `03:CE4E` | Advance after contact decisions. |
| `03:CE93` | `10 CF` | `03` | `03:CF10` | `03:CE92` | First of four map requests. |
| `03:CED6` | `4D CF` | `03` | `03:CF4D` | `03:CED5` | Local release returns into the final phase. |
| `03:CF23` | `28 CC 08` | encoded | `08:CC28` | `03:CF22` | Resolve a scene and map offset. |
| `03:CF45` | `9A B6 00` | encoded | `00:B69A` | `03:CF44` | Queue an update at a visible map position. |
| `03:CF64` | `5C DB 00` | encoded | `00:DB5C` | `03:CF63` | Clear three words directly. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D1C1

Ordinary type 3 pass in the bank $80 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:D1C1   8   8   REP #$20
80:D1C3  16   8   LDA #$0D18        ; First of fifteen $40-byte records.
80:D1C6  16   8   TCD               ; D becomes the actor base.
80:D1C7  16   8   SEP #$30          ; Reset to M8/X8.
80:D1C9   8   8   LDA $00
80:D1CB   8   8   BEQ $80:D1D0      ; Skip an inactive body.
80:D1CD   8   8   JSR $D211         ; Call position snapshot and dispatch.
80:D1D0   8   8   LDA $1F27
80:D1D3   8   8   BNE $80:D1FE
80:D1D5   8   8   REP #$21
80:D1D7  16   8   TDC
80:D1D8  16   8   ADC #$0040        ; Step $40 bytes.
80:D1DB  16   8   CMP #$10D8
80:D1DE  16   8   BCC $80:D1C6      ; Stop before $10D8.
80:D1E0  16   8   SEP #$30
80:D1E2   8   8   RTS
```

### 80:D211

Save previous coordinates and dispatch by doubled ID.

```asm
; Source    M   X   Instruction       Interpretation
80:D211   8   8   REP #$20
80:D213  16   8   LDA $05
80:D215  16   8   STA $22           ; Previous integer X.
80:D217  16   8   LDA $08
80:D219  16   8   STA $24           ; Previous integer Y.
80:D21B  16   8   SEP #$20
80:D21D   8   8   LDA #$80
80:D21F   8   8   TRB $0E           ; Reset visibility bit seven.
80:D221   8   8   LDA $0A           ; Read +$0A.
80:D223   8   8   ASL A
80:D224   8   8   TAX
80:D225   8   8   JMP ($FB8E,X)     ; Offset $82 selects $80:FC10 for ID $41.
```

### 80:FD9F

Type 3 ID $41 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FD9F   8   8   JSL $03CD6F       ; Enter bank $03 in M8/X8.
80:FDA3   8   8   RTS               ; Return to the type 3 pass.
```

### 03:CD6F

Child lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
03:CD6F   8   8   LDX $01           ; Use +$01 as an even byte offset.
03:CD71   8   8   JSR ($CD75,X)     ; Select the bank $03 word.
03:CD74   8   8   RTL               ; Return to the bridge.
```

### 03:CD79

Initialize, integrate once and test for early release.

```asm
; Source    M   X   Instruction       Interpretation
03:CD79   8   8   JSL $00DA22       ; $00:DA22 writes phase two and clears motion defaults. Returns M8/X8.
03:CD7D   8   8   LDA #$0E
03:CD7F   8   8   STA $28           ; Damage response index $0E.
03:CD81   8   8   LDA #$06
03:CD83   8   8   STA $12           ; Draw selector six.
03:CD85   8   8   LDA #$01
03:CD87   8   8   STA $26           ; Contact damage one.
03:CD89   8   8   LDA #$02
03:CD8B   8   8   STA $27           ; Initial health two.
03:CD8D   8   8   REP #$20
03:CD8F  16   8   STZ $1A           ; Clear X velocity.
03:CD91  16   8   LDA $36
03:CD93  16   8   ASL A
03:CD94  16   8   TAX               ; X8 takes only the low byte of the doubled speed selector.
03:CD95  16   8   LDA $D53B,X
03:CD98  16   8   STA $1C           ; Signed velocity word from $06:D53B.
03:CD9A  16   8   LDA #$D531
03:CD9D  16   8   STA $20           ; Collision descriptor at $06:D531.
03:CD9F  16   8   SEP #$20
03:CDA1   8   8   LDA #$00
03:CDA3   8   8   JSL $08C690       ; Select animation zero.
03:CDA7   8   8   STZ $02           ; Enter falling phase.
03:CDA9   8   8   JSL $00D9AF       ; First velocity step is part of initialization.
03:CDAD   8   8   REP #$20
03:CDAF  16   8   LDA $08
03:CDB1  16   8   CMP #$0380
03:CDB4  16   8   SEP #$20
03:CDB6   8   8   BMI $03:CDCE      ; Skip the initial terrain probe below Y $0380.
03:CDB8   8   8   JSL $08CD5E       ; Refresh terrain contacts.
03:CDBC   8   8   LDA $2B
03:CDBE   8   8   AND #$04
03:CDC0   8   8   BEQ $03:CDCE      ; With no floor hit, execute active processing immediately.
03:CDC2   8   8   REP #$10
03:CDC4   8  16   LDX $33           ; Read full owner pointer.
03:CDC6   8  16   DEC $0026,X       ; Subtract one from the owner count.
03:CDC9   8  16   SEP #$10
03:CDCB   8   8   JMP $CF4D         ; Release without entering the normal visibility path.
```

### 03:CDCE

Active phase.

```asm
; Source    M   X   Instruction       Interpretation
03:CDCE   8   8   LDX $02           ; Read substate.
03:CDD0   8   8   JSR ($CDD8,X)     ; Use the byte offset directly.
03:CDD3   8   8   JSL $00D859       ; Even a substate that clears the slot returns here for the visibility check.
03:CDD7   8   8   RTS
```

### 03:CDE0

Falling phase tests the end of the region.

```asm
; Source    M   X   Instruction       Interpretation
03:CDE0   8   8   REP #$20
03:CDE2  16   8   LDA $09DD
03:CDE5  16   8   CMP #$14D8        ; Same X threshold as the owner.
03:CDE8  16   8   SEP #$20
03:CDEA   8   8   BMI $03:CDF3      ; Below $14D8 process motion.
03:CDEC   8   8   JSL $08E0F0       ; Request a body explosion.
03:CDF0   8   8   JMP $CF4D         ; Release without decrementing the owner count.
```

### 03:CDF3

Falling, landing and damage tests.

```asm
; Source    M   X   Instruction       Interpretation
03:CDF3   8   8   JSL $00D9AF       ; Fixed velocity, no acceleration. On initialization this can be a second step.
03:CDF7   8   8   REP #$20
03:CDF9  16   8   LDA $08
03:CDFB  16   8   CMP #$0560
03:CDFE  16   8   SEP #$20
03:CE00   8   8   BMI $03:CE16      ; Ordinary floor probe starts at Y $0560.
03:CE02   8   8   JSL $08CD5E       ; Refresh contacts with status restored on return.
03:CE06   8   8   LDA $2B
03:CE08   8   8   AND #$04
03:CE0A   8   8   BEQ $03:CE16      ; Bit two indicates floor.
03:CE0C   8   8   LDA #$02
03:CE0E   8   8   STA $02           ; Arm the landing phase.
03:CE10   8   8   LDA #$01
03:CE12   8   8   JSL $08C690       ; Choose animation one. Contact tests still run this tick.
03:CE16   8   8   JSL $08D79A       ; Check weapons. Ordinary paths return M8/X8.
03:CE1A   8   8   BEQ $03:CE22
03:CE1C   8   8   LDA $27
03:CE1E   8   8   AND #$7F
03:CE20   8   8   BEQ $03:CE28      ; A hit and zero remaining HP requests destruction.
03:CE22   8   8   JSL $08D752       ; Otherwise check body contact.
03:CE26   8   8   BEQ $03:CE32      ; A zero return proceeds to the explicit player test.
03:CE28   8   8   JSL $08E0F0       ; Request an explosion.
03:CE2C   8   8   LDA #$04
03:CE2E   8   8   STA $02           ; Phase four supersedes a same-tick landing decision.
03:CE30   8   8   BRA $03:CE4E
```

### 03:CE32

Explicit overlap and cursor advance.

```asm
; Source    M   X   Instruction       Interpretation
03:CE32   8   8   REP #$10
03:CE34   8  16   LDX #$09D8        ; Pass the player record in X16.
03:CE37   8  16   JSL $08D865       ; Carry reports overlap.
03:CE3B   8  16   SEP #$10
03:CE3D   8   8   BCC $03:CE4E      ; No overlap only advances the cursor.
03:CE3F   8   8   LDA $09FF
03:CE42   8   8   AND #$7F
03:CE44   8   8   BEQ $03:CE4E      ; Ignore zero player health.
03:CE46   8   8   JSL $08E0F0       ; Explosion on overlap with a living player.
03:CE4A   8   8   LDA #$04
03:CE4C   8   8   STA $02           ; Defer release.
03:CE4E   8   8   JSL $08C673       ; Advance the cursor even after a landing or destruction decision.
03:CE52   8   8   RTS
```

### 03:CE53

Landing updates the column and requests a four-word map transfer.

```asm
; Source    M   X   Instruction       Interpretation
03:CE53   8   8   BIT $0F
03:CE55   8   8   BPL $03:CEC8      ; With bit seven clear this returns without ticking the cursor.
03:CE57   8   8   REP #$10
03:CE59   8  16   LDX $33           ; Use the saved owner address.
03:CE5B   8  16   DEC $0026,X       ; Release one count before the column capacity check.
03:CE5E   8  16   SEP #$10
03:CE60   8   8   REP #$20
03:CE62  16   8   LDA $05
03:CE64  16   8   SEC
03:CE65  16   8   SBC #$1030        ; Recompute the column as (X-$1030) shifted right five.
03:CE68  16   8   LSR A
03:CE69  16   8   LSR A
03:CE6A  16   8   LSR A
03:CE6B  16   8   LSR A
03:CE6C  16   8   LSR A
03:CE6D  16   8   SEP #$20
03:CE6F   8   8   TAX
03:CE70   8   8   LDA $7FCD90,X     ; Current column count.
03:CE74   8   8   CMP $E6EE,X       ; Compare with the byte limit in bank $06.
03:CE77   8   8   BPL $03:CEC9      ; Nonnegative difference redirects to cleanup.
03:CE79   8   8   INC A
03:CE7A   8   8   STA $7FCD90,X     ; Increment once per successful landing.
03:CE7E   8   8   REP #$20
03:CE80  16   8   LDA $05
03:CE82  16   8   SEC
03:CE83  16   8   SBC #$0008
03:CE86  16   8   STA $0000
03:CE89  16   8   LDA $08
03:CE8B  16   8   SEC
03:CE8C  16   8   SBC #$0008
03:CE8F  16   8   STA $0002
03:CE92  16   8   JSR $CF10         ; Upper left point at X-8,Y-8.
03:CE95  16   8   LDA $05
03:CE97  16   8   CLC
03:CE98  16   8   ADC #$0008
03:CE9B  16   8   STA $0000
03:CE9E  16   8   JSR $CF10         ; X+8 reuses the current Y scratch.
03:CEA1  16   8   LDA $05
03:CEA3  16   8   SEC
03:CEA4  16   8   SBC #$0008
03:CEA7  16   8   STA $0000
03:CEAA  16   8   LDA $08
03:CEAC  16   8   CLC
03:CEAD  16   8   ADC #$0008
03:CEB0  16   8   STA $0002
03:CEB3  16   8   JSR $CF10         ; Lower left at X-8,Y+8.
03:CEB6  16   8   LDA $05
03:CEB8  16   8   CLC
03:CEB9  16   8   ADC #$0008
03:CEBC  16   8   STA $0000
03:CEBF  16   8   JSR $CF10         ; Lower right reuses Y scratch.
03:CEC2  16   8   SEP #$20
03:CEC4   8   8   LDA #$06
03:CEC6   8   8   STA $02           ; Wait in phase six with the column still locked.
03:CEC8   8   8   RTS
```

### 03:CEC9

Full column exit.

```asm
; Source    M   X   Instruction       Interpretation
03:CEC9   8   8   JMP $CF4D         ; Release after owner accounting.
```

### 03:CECC

Deferred destruction at offset four.

```asm
; Source    M   X   Instruction       Interpretation
03:CECC   8   8   REP #$10
03:CECE   8  16   LDX $33           ; Load the owner.
03:CED0   8  16   DEC $0026,X       ; Decrement the owner's child count.
03:CED3   8  16   SEP #$10
03:CED5   8   8   JSR $CF4D         ; JSR returns into $CED8 after clearing +$0E and +$0F.
```

### 03:CED8

Final phase or continuation after destruction.

```asm
; Source    M   X   Instruction       Interpretation
03:CED8   8   8   BIT $0F
03:CEDA   8   8   BPL $03:CF0B      ; No end marker branches to a cursor tick. Includes the fallthrough from destruction.
03:CEDC   8   8   REP #$20
03:CEDE  16   8   LDA $08
03:CEE0  16   8   CMP #$06B0
03:CEE3  16   8   BMI $03:CF06      ; Below Y $06B0 skip the two final points.
03:CEE5  16   8   LDA $05
03:CEE7  16   8   SEC
03:CEE8  16   8   SBC #$0008
03:CEEB  16   8   STA $0000
03:CEEE  16   8   LDA $08
03:CEF0  16   8   CLC
03:CEF1  16   8   ADC #$0018        ; Extra row at Y+24.
03:CEF4  16   8   STA $0002
03:CEF7  16   8   JSR $CF10         ; Left point.
03:CEFA  16   8   LDA $05
03:CEFC  16   8   CLC
03:CEFD  16   8   ADC #$0008
03:CF00  16   8   STA $0000
03:CF03  16   8   JSR $CF10         ; Right point reuses Y scratch.
03:CF06  16   8   SEP #$20
03:CF08   8   8   JMP $CF4D         ; Release the column and body.
```

### 03:CF0B

Final cursor tick.

```asm
; Source    M   X   Instruction       Interpretation
03:CF0B   8   8   JSL $08C673       ; Advance, then return to the outer visibility call.
03:CF0F   8   8   RTS
```

### 03:CF10

Read a parallel map row and conditionally copy its word.

```asm
; Source    M   X   Instruction       Interpretation
03:CF10  16   8   PHP               ; Save the M16/X8 entry status.
03:CF11  16   8   PHD
03:CF12  16   8   REP #$30
03:CF14  16  16   LDA $0002
03:CF17  16  16   CLC
03:CF18  16  16   ADC #$0200        ; Offset scratch Y by 512 pixels.
03:CF1B  16  16   STA $0002
03:CF1E  16  16   LDA #$0000
03:CF21  16  16   TCD               ; Switch D to zero for map helpers.
03:CF22  16  16   JSL $08CC28       ; Convert coordinates to a map-word offset in X16.
03:CF26  16  16   LDA $7E2800,X     ; Read a source word.
03:CF2A  16  16   STA $0008
03:CF2D  16  16   BEQ $03:CF48      ; Zero skips the copy and Y restoration. A right-hand call can inherit the extra 512 pixels.
03:CF2F  16  16   LDA $0002
03:CF32  16  16   SEC
03:CF33  16  16   SBC #$0200
03:CF36  16  16   STA $0002         ; Restore Y for nonzero data.
03:CF39  16  16   JSL $08CC28       ; Compute destination.
03:CF3D  16  16   LDA $0008
03:CF40  16  16   STA $7E2800,X     ; Replace the live map word.
03:CF44  16  16   JSL $00B69A       ; Notify the update helper.
03:CF48  16  16   SEP #$30
03:CF4A   8   8   PLD
03:CF4B   8   8   PLP               ; Restore the caller status after D.
```

### 03:CF4C

Return from a map request.

```asm
; Source    M   X   Instruction       Interpretation
03:CF4C  16   8   RTS               ; Continue with M16/X8.
```

### 03:CF4D

Release column and clear body.

```asm
; Source    M   X   Instruction       Interpretation
03:CF4D   8   8   REP #$20
03:CF4F  16   8   LDA $05
03:CF51  16   8   SEC
03:CF52  16   8   SBC #$1030        ; Subtract $1030 from integer X.
03:CF55  16   8   LSR A             ; Five shifts divide by 32.
03:CF56  16   8   LSR A
03:CF57  16   8   LSR A
03:CF58  16   8   LSR A
03:CF59  16   8   LSR A
03:CF5A  16   8   TAX               ; Use the low byte as X.
03:CF5B  16   8   SEP #$20
03:CF5D   8   8   LDA #$00
03:CF5F   8   8   STA $7FCDB6,X     ; Unlock the column.
03:CF63   8   8   JSL $00DB5C       ; Clear +$00, +$02 and +$0E as words via $00:DB5C, bypassing event-link reset.
03:CF67   8   8   RTS
```

### 80:CFA1

Type 0 owner pass.

```asm
; Source    M   X   Instruction       Interpretation
80:CFA1   8   8   REP #$20
80:CFA3  16   8   LDA #$1518        ; Start at $1518.
80:CFA6  16   8   TCD               ; D points to the current controller.
80:CFA7  16   8   SEP #$30          ; M8/X8 before dispatch.
80:CFA9   8   8   LDA $00
80:CFAB   8   8   BEQ $80:CFB0      ; Skip inactive slots.
80:CFAD   8   8   JSR $CFF1         ; Call the dispatcher.
80:CFB0   8   8   LDA $1F28
80:CFB3   8   8   BNE $80:CFDE
80:CFB5   8   8   REP #$21
80:CFB7  16   8   TDC
80:CFB8  16   8   ADC #$0030        ; Step $30 bytes.
80:CFBB  16   8   CMP #$1818
80:CFBE  16   8   BCC $80:CFA6      ; Stop before $1818.
80:CFC0  16   8   SEP #$30
80:CFC2   8   8   RTS
```

### 80:CFF1

Type 0 dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:CFF1   8   8   REP #$20
80:CFF3  16   8   LDA $05
80:CFF5  16   8   STA $22           ; Snapshot coordinates.
80:CFF7  16   8   LDA $08
80:CFF9  16   8   STA $24
80:CFFB  16   8   SEP #$20
80:CFFD   8   8   LDA #$80
80:CFFF   8   8   TRB $0E           ; Clear visibility bit seven.
80:D001   8   8   LDA $0A           ; Owner ID $15.
80:D003   8   8   ASL A
80:D004   8   8   TAX
80:D005   8   8   JMP ($F59A,X)     ; Use doubled ID as an offset in $80:F59A.
```

### 80:F635

Owner bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F635   8   8   JSL $03E938       ; Call the type 0 owner.
80:F639   8   8   RTS               ; Return to the pass.
```

### 03:E938

Type 0 ID $15 owner.

```asm
; Source    M   X   Instruction       Interpretation
03:E938   8   8   LDX $01           ; Lifecycle offset.
03:E93A   8   8   JSR ($E93E,X)     ; Select initializer or normal processing.
03:E93D   8   8   RTL
```

### 03:E942

Reset column arrays and owner state.

```asm
; Source    M   X   Instruction       Interpretation
03:E942   8   8   LDA #$02
03:E944   8   8   STA $01           ; Phase two for future calls.
03:E946   8   8   STZ $26           ; Clear child count.
03:E948   8   8   STZ $2F           ; Start in tier zero.
03:E94A   8   8   STZ $1F           ; Clear previous sample.
03:E94C   8   8   LDX #$00
03:E94E   8   8   LDA #$00
03:E950   8   8   STA $7FCD90,X     ; Clear height and lock arrays.
03:E954   8   8   INX
03:E955   8   8   CPX #$4C          ; $4C bytes at $7F:CD90..CDDB.
03:E957   8   8   BNE $03:E950      ; Fall through on the first update.
```

### 03:E959

Signal changes and player X gates.

```asm
; Source    M   X   Instruction       Interpretation
03:E959   8   8   LDA $1F57
03:E95C   8   8   BEQ $03:E96C      ; Ignore zero alarm samples.
03:E95E   8   8   CMP $1F
03:E960   8   8   BEQ $03:E96C      ; Also ignore an unchanged sample.
03:E962   8   8   INC $2F           ; Count changes to a nonzero value.
03:E964   8   8   LDA $2F
03:E966   8   8   CMP #$05
03:E968   8   8   BNE $03:E96C
03:E96A   8   8   DEC $2F           ; Saturate tier at four.
03:E96C   8   8   REP #$20
03:E96E  16   8   LDA $09DD
03:E971  16   8   CMP #$1018
03:E974  16   8   BMI $03:E9AB      ; Below X $1018 store the sample without drawing candidates.
03:E976  16   8   LDA $09DD
03:E979  16   8   CMP #$14D8
03:E97C  16   8   SEP #$20
03:E97E   8   8   BMI $03:E985      ; Spawn range ends before X $14D8.
03:E980   8   8   JSL $00DB5C       ; Clear owner via $00:DB5C without resetting the event link.
03:E984   8   8   RTS
```

### 03:E985

Draw distinct candidate columns.

```asm
; Source    M   X   Instruction       Interpretation
03:E985   8   8   STZ $0000         ; Zero accepted count in scratch.
03:E988   8   8   JSL $08CB42       ; Draw a byte, preserving caller widths.
03:E98C   8   8   AND #$0F          ; Mask to 0..15.
03:E98E   8   8   LDX #$00
03:E990   8   8   CPX $0000
03:E993   8   8   BPL $03:E99C      ; Accept after checking all earlier entries.
03:E995   8   8   CMP $27,X
03:E997   8   8   BEQ $03:E988      ; Duplicate means another draw.
03:E999   8   8   INX
03:E99A   8   8   BRA $03:E990      ; Compare the next earlier choice.
```

### 03:E99C

Fill six candidates and remember the alarm sample.

```asm
; Source    M   X   Instruction       Interpretation
03:E99C   8   8   STA $27,X         ; Store the distinct choice.
03:E99E   8   8   INC $0000
03:E9A1   8   8   LDA $0000
03:E9A4   8   8   CMP #$06
03:E9A6   8   8   BNE $03:E988      ; Always prepare six before checking how many slots are needed.
03:E9A8   8   8   JSR $E9B3         ; Try to replenish.
03:E9AB   8   8   SEP #$20          ; Below-range branch arrives M16, spawn path M8. Normalize to M8.
03:E9AD   8   8   LDA $1F57
03:E9B0   8   8   STA $1F           ; Record this sample.
03:E9B2   8   8   RTS
```

### 03:E9B3

Attempt budget.

```asm
; Source    M   X   Instruction       Interpretation
03:E9B3   8   8   LDA #$06
03:E9B5   8   8   SEC
03:E9B6   8   8   SBC $26           ; Six minus the current child count, in eight bits.
03:E9B8   8   8   STA $0000
03:E9BB   8   8   BNE $03:E9BE      ; No allocation when all six are accounted for.
03:E9BD   8   8   RTS
```

### 03:E9BE

Find a free type 3 slot.

```asm
; Source    M   X   Instruction       Interpretation
03:E9BE   8   8   JSL $00DAE5       ; First entry M8/X8, retries M8/X16. The callee starts with REP #$30 and returns M8/X16 either way.
```

### 03:E9C2

Admit a candidate and create ID $41.

```asm
; Source    M   X   Instruction       Interpretation
03:E9C2   8  16   BNE $03:EA3E      ; No free slot consumes an attempt.
03:E9C4   8  16   REP #$20
03:E9C6  16  16   TDC
03:E9C7  16  16   STA $0033,X       ; Store the owner's D before position checks.
03:E9CA  16  16   STX $0002         ; Save child address in scratch.
03:E9CD  16  16   LDA $26
03:E9CF  16  16   AND #$00FF
03:E9D2  16  16   TAX
03:E9D3  16  16   LDA $27,X         ; Index the candidate array by the current child count. A failed attempt reuses that index.
03:E9D5  16  16   AND #$00FF
03:E9D8  16  16   ASL A
03:E9D9  16  16   ASL A
03:E9DA  16  16   ASL A
03:E9DB  16  16   ASL A
03:E9DC  16  16   ASL A             ; Multiply by 32.
03:E9DD  16  16   LDX $0002
03:E9E0  16  16   CLC
03:E9E1  16  16   ADC $1E5D         ; Add camera X, align down to 32 and subtract 128.
03:E9E4  16  16   AND #$FFE0
03:E9E7  16  16   SEC
03:E9E8  16  16   SBC #$0080
03:E9EB  16  16   CMP #$1040
03:E9EE  16  16   BMI $03:EA3E      ; Reject below $1040.
03:E9F0  16  16   CMP #$14C1
03:E9F3  16  16   BPL $03:EA3E      ; Reject at or above $14C1.
03:E9F5  16  16   CLC
03:E9F6  16  16   ADC #$0010
03:E9F9  16  16   STA $0005,X       ; Center X on a column from $1050 through $14D0.
03:E9FC  16  16   LDA $1E60
03:E9FF  16  16   SEC
03:EA00  16  16   SBC #$0040
03:EA03  16  16   AND #$FFE0
03:EA06  16  16   STA $0008,X       ; Y is camera Y minus 64, aligned down to 32.
03:EA09  16  16   LDA $0005,X
03:EA0C  16  16   SEC
03:EA0D  16  16   SBC #$1030
03:EA10  16  16   LSR A
03:EA11  16  16   LSR A
03:EA12  16  16   LSR A
03:EA13  16  16   LSR A
03:EA14  16  16   LSR A
03:EA15  16  16   TXY               ; Keep the slot in Y.
03:EA16  16  16   TAX               ; Column index (integer X-$1030)>>5 lies in 1..37.
03:EA17  16  16   SEP #$20
03:EA19   8  16   LDA $7FCDB6,X
03:EA1D   8  16   BNE $03:EA48      ; An occupied column ends the whole attempt loop.
03:EA1F   8  16   LDA $7FCD90,X
03:EA23   8  16   CMP $E6EE,X
03:EA26   8  16   BPL $03:EA48      ; A full column also ends it.
03:EA28   8  16   LDA #$01
03:EA2A   8  16   STA $7FCDB6,X     ; Lock the column.
03:EA2E   8  16   TYX
03:EA2F   8  16   INC $0000,X       ; Activate the free record.
03:EA32   8  16   LDA #$41
03:EA34   8  16   STA $000A,X       ; Write type 3 ID $41.
03:EA37   8  16   LDA $2F
03:EA39   8  16   STA $0036,X       ; Inherit the current speed tier.
03:EA3C   8  16   INC $26           ; Only successful admission raises the count.
03:EA3E   8  16   SEP #$20          ; Normalize A8 after allocation failure, rejection or success.
03:EA40   8  16   DEC $0000
03:EA43   8  16   BEQ $03:EA48
03:EA45   8  16   JMP $E9BE         ; Retry while the original budget remains.
```

### 03:EA48

Finish the attempt loop.

```asm
; Source    M   X   Instruction       Interpretation
03:EA48   8  16   SEP #$10          ; Reset X8 on return.
03:EA4A   8   8   RTS
```

### 00:DAE5

Type 3 allocator.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8   8   REP #$30          ; Normalize M16/X16 on first and later calls.
00:DAE7  16  16   LDX #$0D18
00:DAEA  16  16   LDA $0000,X       ; Check occupancy and phase together.
00:DAED  16  16   BEQ $00:DAFF      ; Zero first word selects this slot.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Step $40 bytes.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8
00:DAF8  16  16   BCC $00:DAEA      ; Stop before $10D8.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Failure returns A=1 with X16.
00:DAFE   8  16   RTL
```

### 00:DAFF

Free slot exit.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M8 and Z, preserving X16.
00:DB01   8  16   RTL
```

## Sources

- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `docs/enemies/native/review/X2-BleckerSpotlight.md`
- `XSharp.Enemies.X2/Enemies/Functional/BleckerSpotlight.cs`
- `XSharp.Enemies.X2/Enemies/Functional/Blecker.cs`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp.Enemies.X2/Roster.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp/Engine/BaseEngine.cs`

## Open questions

- The falling-block description follows motion and map writes. This investigation established one static spawning route and did not test in-game activation, collision outcomes, draw order or stage completion.
- The hosted BleckerSpotlight.AlarmRaised returns a Boolean used by Blecker. The owner at $03:E959 compares successive alarm bytes and can distinguish one from two. A Boolean alone loses that transition. I found no matching owner and map-copy controller in the reviewed X2 module, roster or dispatcher. The native event tuple establishes placement only. HunterBaseStudio's docs/XSHARP_LEVEL_ASSETS.md distinguishes imported native events from runtime actors. Preserve the type 0 marker and model its type 3 children as runtime allocations.
- Control timing uses family $77 from $06:A3CD. The pointer at $2F:A165 resolves to $2F:DD16. Landing script one begins with duration one and flag zero at $2F:DD28. The same-tick advance loads duration 16 and bit seven at $2F:DD2B. Thus $CE53 can process the landing next call and $CED8 can retire it on the following call. No assumption of a 16-update wait is required.
- The region exit at $03:CDF0 does not decrement owner +$26. Other exits can touch an unchecked owner address, and deferred destruction returns into a cursor update after release. Verify slot reuse and actual execution order before attributing a visible effect. Zero source words leave scratch Y offset for the next paired lookup. Which stage cells exercise this path remains unverified.
