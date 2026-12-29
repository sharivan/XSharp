# X2 — B73. Captured player records, trap growth, vertical shake and release

Entry $02:DB1E at file $015B1E, DBR $06, M8/X8 and D at the first trap. Stage-six projectile $0B sets $1F55 on contact and queues action $16 through $0A7B. The next player pass selects its own script $6D before the trap attaches. Both objects keep their display records. The capture dispatcher reads the live player action and the default mapper supplies escape edges.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Room | $1F55 | 1 | Shared capture latch. | `02:DA29`, `02:DA3A`, `02:DB0D`, `02:DBD1` |
| Room | $1F26 | 1 | Held projectile scheduler selection. | `08:A651`, `00:D197` |
| Player | +$02 | 2 | Action and substep. | `08:C664`, `08:C666`, `08:A72A`, `02:DB02` |
| Player | +$0E | 1 | Independent display gate. | `08:95B2`, `00:D49F` |
| Player | +$3A | 2 | New mapped inputs. | `00:E565`, `02:DBC0` |
| Player | +$A3 | 1 | Request consumed on the next player update. | `08:DBD0`, `08:DC5A`, `08:D971`, `08:D9F5`, `08:9611`, `08:962D` |
| Trap | +$02 | 2 | Action and capture step. | `02:DA36`, `02:DB20`, `02:DB7B`, `02:DBA1`, `02:DBCF` |
| Trap | +$08 | 2 | Whole Y copied from then back to the player. | `02:DB43`, `02:DBAB`, `02:DBAD` |
| Trap | +$11 | 1 | Independent low flags plus player facing. | `02:D9DA`, `02:DB33`, `02:DBFA` |
| Trap | +$37 | 2 | Terrain suppression, then bounce or escape count. | `02:DA45`, `02:DB61`, `02:DB75`, `02:DB9B`, `02:DBC9` |
| Camera | $1E8A | 1 | Vertical shake countdown. | `08:DFB5`, `00:E137` |
| Display | $6620 | 1 | CPU submission count. | `00:D28E`, `00:D42D`, `00:D430` |
| Display | $6220 | 16 | First record, others follow every sixteen bytes. | `00:D443`, `00:D44A`, `00:D44F`, `00:D456`, `00:D45B`, `00:D491` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:DB16` | `1E DB` | `02` | `02:DB1E` | `02:DB13` | Capture step 0. |
| `02:DB18` | `53 DB` | `02` | `02:DB53` | `02:DB13` | Capture step 2. |
| `02:DB1A` | `82 DB` | `02` | `02:DB82` | `02:DB13` | Capture step 4. |
| `02:DB1C` | `B9 DB` | `02` | `02:DBB9` | `02:DB13` | Capture step 6. |
| `02:DA59` | `F6 DA` | `02` | `02:DAF6` | `02:DA26` | Check capture interruptions. |
| `02:DA5B` | `D9 DB` | `02` | `02:DBD9` | `02:DA26` | Breakup. |
| `08:964A` | `26 A7` | `08` | `08:A726` | `08:9631` | Player action $16. |
| `08:9640` | `32 A6` | `08` | `08:A632` | `08:9631` | Player action $0C. |
| `08:A637` | `3F A6` | `08` | `08:A63F` | `08:A634` | First death step. |
| `02:DA2F` | `52 D7 08` | encoded | `08:D752` | `02:DA2E` | Player contact. |
| `02:DA42` | `C6 DB 08` | encoded | `08:DBC6` | `02:DA41` | Capture request. |
| `08:961F` | `64 C6` | `08` | `08:C664` | `08:961E` | Set player action. |
| `08:A72F` | `5A C6` | `08` | `08:C65A` | `08:A72E` | Player pose. |
| `08:A732` | `5F C6` | `08` | `08:C65F` | `08:A731` | Advance the player pose. |
| `02:DB4F` | `90 C6 08` | encoded | `08:C690` | `02:DB4E` | Crystal pose. |
| `02:DB8B` | `A9 DF 08` | encoded | `08:DFA9` | `02:DB8A` | Vertical shake. |
| `00:DDFB` | `35 E1` | `00` | `00:E135` | `00:DDFA` | Apply the shake. |
| `02:DBD5` | `55 DC 08` | encoded | `08:DC55` | `02:DBD4` | Escape request. |
| `00:D298` | `9C D4` | `00` | `00:D49C` | `00:D297` | Player submission. |
| `00:D395` | `2A D4` | `00` | `00:D42A` | `00:D394` | Trap record. |
| `00:D4A4` | `2A D4` | `00` | `00:D42A` | `00:D4A3` | Player record. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:AF7E` | `032F7E` | `08:957A` | 1 | 1 | 1 | 1 | Operand `06:AF78`, first byte index 6. Stage six player flags. |
| `0D:8000` | `068000` | `00:D46B`, `00:D471` | 1 | 4 | 2 + 2 | 4 | Sheet directory, two CPU word reads for ID 0. Last byte is prefetched. |
| `0D:808A` | `06808A` | `00:D46B`, `00:D471` | 1 | 4 | 2 + 2 | 4 | Operand `0D:8000`, first byte index 138. Sheet directory, two CPU word reads for ID 46. Last byte is prefetched. |
| `0D:8090` | `068090` | `00:D46B`, `00:D471` | 1 | 4 | 2 + 2 | 4 | Operand `0D:8000`, first byte index 144. Sheet directory, two CPU word reads for ID 48. Last byte is prefetched. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:9573

Player initialization uses the current stage index.

```asm
; Source    M   X   Instruction       Interpretation
08:9573   8   8   LDA #$02
08:9575   8   8   STA $11           ; Low flags start at two.
08:9577   8   8   LDX $1FAD
08:957A   8   8   LDA $AF78,X       ; DBR $06. Stage six adds $20 through player +$A2.
08:957D   8   8   STA $A2
```

### 08:959F

Set up the player display gate before the controlled room start.

```asm
; Source    M   X   Instruction       Interpretation
08:959F  16   8   LDA #$A153
08:95A2  16   8   STA $20           ; Standing descriptor $A153.
08:95A4  16   8   LDA #$FA80
08:95A7  16   8   STA $5F
08:95A9  16   8   STZ $A7
08:95AB  16   8   LDA #$9609
08:95AE  16   8   STA $31
08:95B0  16   8   SEP #$20
08:95B2   8   8   INC $0E           ; The initialized +$0E remains one through capture.
```

### 08:94B9

Retain the palette nibble and compose player facing.

```asm
; Source    M   X   Instruction       Interpretation
08:94B9   8   8   LDA $11
08:94BB   8   8   AND #$0F
08:94BD   8   8   ORA $A2
08:94BF   8   8   ORA $69           ; Right adds $40, left leaves the bit clear.
08:94C1   8   8   STA $11           ; $62 or $22 in the tested room.
```

### 00:E52E

Compute new presses against the previous mapped word.

```asm
; Source    M   X   Instruction       Interpretation
00:E52E   8   8   REP #$20
00:E530  16   8   LDA $0A0E
00:E533  16   8   STA $0A10         ; Preserve previous held input.
00:E536  16   8   SEP #$30
00:E538   8   8   LDA $A8
00:E53A   8   8   LSR A
00:E53B   8   8   LSR A
00:E53C   8   8   AND #$3C
00:E53E   8   8   STA $02
00:E540   8   8   LDA $A9
00:E542   8   8   AND #$C0
00:E544   8   8   TSB $02
00:E546   8   8   LDA $A9
00:E548   8   8   LSR A
00:E549   8   8   LSR A
00:E54A   8   8   LSR A
00:E54B   8   8   LSR A
00:E54C   8   8   AND #$03
00:E54E   8   8   TSB $02
00:E550   8   8   LDA $A9
00:E552   8   8   AND #$0F
00:E554   8   8   STA $0A0F         ; Directions pass separately.
00:E557   8   8   JSR $E56B         ; Merge defaults after initialization at $00:82A7.
00:E55A   8   8   REP #$20
00:E55C  16   8   LDA $0A10
00:E55F  16   8   EOR #$FFFF
00:E562  16   8   AND $0A0E
00:E565  16   8   STA $0A12         ; A complete word is written even when no button has changed.
00:E568  16   8   SEP #$20
00:E56A   8   8   RTS
```

### 02:D9CE

Read the trap key independently of player attributes.

```asm
; Source    M   X   Instruction       Interpretation
02:D9CE   8   8   LDA $7F8230       ; Room loader publishes low index $48.
02:D9D2   8   8   STA $18
02:D9D4   8   8   LDA $7F8330       ; Low flags $2A.
02:D9D8   8   8   ORA $11
02:D9DA   8   8   STA $11
02:D9DC   8   8   STZ $12           ; Selector zero submits through the $E9 lane.
```

### 02:DA24

Process the selected step, contact latch, terrain and display in order.

```asm
; Source    M   X   Instruction       Interpretation
02:DA24   8   8   LDX $02
02:DA26   8   8   JSR ($DA51,X)
02:DA29   8   8   LDA $1F55         ; Even the step that breaks the trap returns to this latch test.
02:DA2C   8   8   BNE $02:DA45      ; Other traps skip the player once the first has claimed the latch.
02:DA2E   8   8   JSL $08D752       ; Zero damage can still return contact.
02:DA32   8   8   BEQ $02:DA45
02:DA34   8   8   LDA #$08
02:DA36   8   8   STA $02           ; Select the capture dispatcher.
02:DA38   8   8   STZ $03
02:DA3A   8   8   STA $1F55         ; Store eight on visit 30.
02:DA3D   8   8   STZ $28
02:DA3F   8   8   STZ $27           ; Disable subsequent player collision from this slot.
02:DA41   8   8   JSL $08DBC6       ; Request player action $16.
02:DA45   8   8   LDA $37
02:DA47   8   8   BNE $02:DA4D      ; Hold suppresses the sweep.
02:DA49   8   8   JSL $08CD5E
02:DA4D   8   8   JML $00D859       ; This still runs after setting mode four on 92.
```

### 08:D752

The projectile and regular actor share the contact check.

```asm
; Source    M   X   Instruction       Interpretation
08:D752   8   8   REP #$10
08:D754   8  16   LDA $27
08:D756   8  16   BEQ $08:D7D0      ; The first trap has +$27 zero after capture.
08:D758   8  16   LDA $0E
08:D75A   8  16   BEQ $08:D795
08:D75C   8  16   LDA $1F1D
08:D75F   8  16   BNE $08:D795
08:D761   8  16   LDA $0A62
08:D764   8  16   BNE $08:D777
08:D766   8  16   LDA $0A60
08:D769   8  16   BNE $08:D777
08:D76B   8  16   LDX #$09D8
08:D76E   8  16   JSL $08D865       ; Player descriptor checked against the current receiver.
08:D772   8  16   BCC $08:D795
08:D774   8  16   JMP $D963         ; Branch on the actor’s damage byte next.
```

### 08:D95E

Return positive contact with no ordinary damage.

```asm
; Source    M   X   Instruction       Interpretation
08:D95E   8  16   SEP #$10
08:D960   8   8   LDA #$01          ; The trap caller interprets one as capture.
08:D962   8   8   RTL
```

### 08:D963

Separate the zero-power trap from the four-point actor.

```asm
; Source    M   X   Instruction       Interpretation
08:D963   8  16   LDA $26
08:D965   8  16   BEQ $08:D95E      ; The trap takes this return on 30.
08:D967   8  16   BMI $08:D95E
08:D969   8  16   INC $0A08
08:D96C   8  16   INC $0A62
08:D96F   8  16   LDA #$8E
08:D971   8  16   STA $0A7B         ; The actor sets $8E on a later damaging contact.
08:D974   8  16   LDA #$80
08:D976   8  16   TRB $0A7D
08:D979   8  16   LDA $26
08:D97B   8  16   STA $0000         ; Damage four in the controlled boss overlaps.
08:D97E   8  16   STZ $0001
08:D981   8  16   LDA $1FD0
08:D984   8  16   BIT #$04
08:D986   8  16   BEQ $08:D9CF
```

### 08:D9E0

Choose hurt or lethal response before marking HP.

```asm
; Source    M   X   Instruction       Interpretation
08:D9E0   8  16   LDA $09FF
08:D9E3   8  16   AND #$7F
08:D9E5   8  16   SEC
08:D9E6   8  16   SBC $0000         ; At distance 21, HP five leaves one. HP four is lethal.
08:D9E9   8  16   STA $09FF
08:D9EC   8  16   BEQ $08:D9F0
08:D9EE   8  16   BPL $08:D9FD
08:D9F0   8  16   STZ $09FF
08:D9F3   8  16   LDA #$8C
08:D9F5   8  16   STA $0A7B         ; Replace $8E with $8C on depletion.
08:D9F8   8  16   LDA #$80
08:D9FA   8  16   TRB $0A7D
08:D9FD   8  16   LDA #$80
08:D9FF   8  16   TSB $09FF         ; A zero-health player therefore has raw $80.
```

### 08:DBC6

Queue capture after the player has already run.

```asm
; Source    M   X   Instruction       Interpretation
08:DBC6   8   8   PHP
08:DBC7   8   8   SEP #$30
08:DBC9   8   8   LDA #$08
08:DBCB   8   8   STA $0A07
08:DBCE   8   8   LDA #$96
08:DBD0   8   8   STA $0A7B         ; Pending $96 at the end of 30.
08:DBD3   8   8   LDA #$80
08:DBD5   8   8   TRB $0A7D         ; Do not restore a saved substep.
08:DBD8   8   8   PLP
```

### 08:9611

Consume the pending request before player dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:9611   8   8   LDA $A3
08:9613   8   8   BPL $08:962F
08:9615   8   8   JSR $B99E
08:9618   8   8   BEQ $08:962F
08:961A   8   8   LDA $A3
08:961C   8   8   AND #$7F          ; Drop the request marker.
08:961E   8   8   JSR $C664         ; Write the new action and reset its substep.
08:9621   8   8   LDA $A5
08:9623   8   8   BPL $08:962D
```

### 08:962D

Dispatch the new player action.

```asm
; Source    M   X   Instruction       Interpretation
08:962D   8   8   STZ $A3           ; Remove the pending byte.
08:962F   8   8   LDX $02
08:9631   8   8   JMP ($9634,X)     ; Action $16 reaches $08:A726.
```

### 08:C664

Set the player action and clear its step.

```asm
; Source    M   X   Instruction       Interpretation
08:C664   8   8   STA $02
08:C666   8   8   STZ $03           ; Step zero selects the capture pose on the same visit.
08:C668   8   8   RTS
```

### 08:A726

Enter the player capture pose once.

```asm
; Source    M   X   Instruction       Interpretation
08:A726   8   8   LDX $03
08:A728   8   8   BNE $08:A731
08:A72A   8   8   INC $03           ; Move to substep one.
08:A72C   8   8   LDA #$6D          ; Player script $6D, independent of the crystal.
08:A72E   8   8   JMP $C65A
```

### 08:A731

Advance the captured player pose.

```asm
; Source    M   X   Instruction       Interpretation
08:A731   8   8   JMP $C65F         ; The low frame index changes from $33 to $34 at 39.
```

### 08:C65A

Player script setup.

```asm
; Source    M   X   Instruction       Interpretation
08:C65A   8   8   JSL $08C690       ; Player cursor $A522 at 31.
08:C65E   8   8   RTS
```

### 08:C65F

Player script advance.

```asm
; Source    M   X   Instruction       Interpretation
08:C65F   8   8   JSL $08C673       ; The pose remains eligible for independent submission.
08:C663   8   8   RTS
```

### 08:A632

Lethal player substep dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:A632   8   8   LDX $03
08:A634   8   8   JMP ($A637,X)     ; Death entry executes before projectile processing.
```

### 08:A63F

Enter death.

```asm
; Source    M   X   Instruction       Interpretation
08:A63F   8   8   LDA #$02
08:A641   8   8   STA $03           ; Set substep two.
08:A643   8   8   LDA $87
08:A645   8   8   BIT #$10
08:A647   8   8   BEQ $08:A64C
```

### 08:A64C

Hold the ordinary pools before the trap update.

```asm
; Source    M   X   Instruction       Interpretation
08:A64C   8   8   REP #$20
08:A64E  16   8   LDA #$0101
08:A651  16   8   STA $1F25         ; The high byte sets $1F26.
08:A654  16   8   STA $1F27
08:A657  16   8   STA $1F29         ; Small-object updates are also held.
```

### 00:D17C

A positive active byte takes the held branch.

```asm
; Source    M   X   Instruction       Interpretation
00:D17C   8   8   REP #$20
00:D17E  16   8   LDA #$1318
00:D181  16   8   TCD
00:D182  16   8   SEP #$30
00:D184   8   8   LDA $00
00:D186   8   8   BEQ $00:D197
00:D188   8   8   BPL $00:D18F      ; No normal action dispatch for the active trap.
```

### 00:D18F

Keep the previous display eligible.

```asm
; Source    M   X   Instruction       Interpretation
00:D18F   8   8   LDA $0E
00:D191   8   8   BPL $00:D197
00:D193   8   8   JSL $00D859       ; On the lethal branch the trap still submits through 45.
00:D197   8   8   LDA $1F26
00:D19A   8   8   BEQ $00:D169      ; Stay in the held scan while $1F26 remains set.
```

### 02:DAF6

A normal active scan can interrupt the capture.

```asm
; Source    M   X   Instruction       Interpretation
02:DAF6   8   8   LDA $1F36
02:DAF9   8   8   BNE $02:DB09      ; Nonzero global gate takes priority.
02:DAFB   8   8   LDA $09FF
02:DAFE   8   8   AND #$7F
02:DB00   8   8   BEQ $02:DB09      ; Only the isolated active scan reaches this branch with zero HP after the lethal setup.
02:DB02   8   8   LDA $09DA
02:DB05   8   8   CMP #$0E          ; Hurt action $0E entered before this scan.
02:DB07   8   8   BNE $02:DB11
02:DB09   8   8   LDA #$0A
02:DB0B   8   8   STA $02
02:DB0D   8   8   STZ $1F55         ; Clear the latch without requesting a fall.
02:DB10   8   8   RTS
```

### 02:DB11

Dispatch four capture steps.

```asm
; Source    M   X   Instruction       Interpretation
02:DB11   8   8   LDX $03
02:DB13   8   8   JMP ($DB16,X)     ; Attach, grow, bounce or hold.
```

### 02:DB1E

Attach the trap to the player on visit 31.

```asm
; Source    M   X   Instruction       Interpretation
02:DB1E   8   8   LDA #$02
02:DB20   8   8   STA $03
02:DB22   8   8   STZ $37
02:DB24   8   8   LDA $09E9
02:DB27   8   8   AND #$40          ; Sample only facing.
02:DB29   8   8   STA $0000
02:DB2C   8   8   LDA $11
02:DB2E   8   8   AND #$3F
02:DB30   8   8   ORA $0000
02:DB33   8   8   STA $11           ; Keep the trap low flags and adopt player facing.
02:DB35   8   8   LDA #$40
02:DB37   8   8   STA $1E           ; Acceleration 64 for a later airborne branch.
02:DB39   8   8   REP #$20
02:DB3B  16   8   LDA $09DD
02:DB3E  16   8   STA $05           ; Copy whole X.
02:DB40  16   8   LDA $09E0
02:DB43  16   8   STA $08           ; Copy whole Y, keeping the crystal fraction.
02:DB45  16   8   LDA #$A153
02:DB48  16   8   STA $20           ; Use standing-player terrain geometry.
02:DB4A  16   8   SEP #$20
02:DB4C   8   8   LDA #$01
02:DB4E   8   8   JSL $08C690       ; Select script one on sheet $30. Cursor $CB7F.
02:DB52   8   8   RTS
```

### 02:DB53

Read the growth marker before advancing the script.

```asm
; Source    M   X   Instruction       Interpretation
02:DB53   8   8   LDA $0F
02:DB55   8   8   BPL $02:DB7D      ; Marker first consumed on 41.
02:DB57   8   8   LDA #$1D
02:DB59   8   8   JSL $008549
02:DB5D   8   8   LDX #$06
02:DB5F   8   8   LDA #$32
02:DB61   8   8   STA $38           ; Preload 50 press edges.
02:DB63   8   8   STA $37
02:DB65   8   8   LDA $2B
02:DB67   8   8   BIT #$04
02:DB69   8   8   BNE $02:DB7B      ; Ground keeps the hold step.
02:DB6B   8   8   REP #$20
02:DB6D  16   8   STZ $1A
02:DB6F  16   8   STZ $1C
02:DB71  16   8   SEP #$20
02:DB73   8   8   LDA #$02
02:DB75   8   8   STA $38           ; Otherwise replace the edge budget by a two-contact counter.
02:DB77   8   8   STZ $37
02:DB79   8   8   LDX #$04
02:DB7B   8   8   STX $03           ; Step six or four.
02:DB7D   8   8   JSL $08C673
02:DB81   8   8   RTS
```

### 02:DB82

React to the previous floor contact, copy the old height and move.

```asm
; Source    M   X   Instruction       Interpretation
02:DB82   8   8   LDA $2B
02:DB84   8   8   BIT #$04
02:DB86   8   8   BEQ $02:DBA9
02:DB88   8   8   LDA #$1E
02:DB8A   8   8   JSL $08DFA9       ; Thirty-count vertical request at 54 and 62.
02:DB8E   8   8   REP #$20
02:DB90  16   8   LDA $1C
02:DB92  16   8   EOR #$FFFF
02:DB95  16   8   INC A
02:DB96  16   8   LSR A             ; Halve the negated incoming speed.
02:DB97  16   8   STA $1C
02:DB99  16   8   SEP #$20
02:DB9B   8   8   DEC $38           ; On the second floor contact select hold.
02:DB9D   8   8   BNE $02:DBA9
02:DB9F   8   8   LDA #$06
02:DBA1   8   8   STA $03
02:DBA3   8   8   LDA #$32
02:DBA5   8   8   STA $38           ; Reset to 50.
02:DBA7   8   8   STA $37
02:DBA9   8   8   REP #$20
02:DBAB  16   8   LDA $08
02:DBAD  16   8   STA $09E0         ; Write the previous integer to the player before advancing the crystal.
02:DBB0  16   8   SEP #$20
02:DBB2   8   8   JSL $00D919       ; At 42 the trap reaches 667 + 16/256 while the player stays at 666 + 33/256.
02:DBB6   8   8   JMP $DC24
```

### 02:DBB9

Spend a word edge and offset only the crystal.

```asm
; Source    M   X   Instruction       Interpretation
02:DBB9   8   8   REP #$20
02:DBBB  16   8   LDA $09DD
02:DBBE  16   8   STA $05           ; Restore the whole X on every hold visit.
02:DBC0  16   8   LDA $0A12         ; Either byte is sufficient.
02:DBC3  16   8   SEP #$20
02:DBC5   8   8   BEQ $02:DBD8      ; The width change preserves the word zero flag.
02:DBC7   8   8   INC $05           ; Byte increment. Only the trap shifts in the tested room.
02:DBC9   8   8   DEC $38           ; Spend one even for simultaneous buttons.
02:DBCB   8   8   BNE $02:DBD8
02:DBCD   8   8   LDA #$0A
02:DBCF   8   8   STA $02
02:DBD1   8   8   STZ $1F55         ; The last edge on 91 clears ownership.
02:DBD4   8   8   JSL $08DC55       ; Request $88 for the next player pass.
02:DBD8   8   8   RTS
```

### 08:DC55

Successful escape requests a fall.

```asm
; Source    M   X   Instruction       Interpretation
08:DC55   8   8   PHP
08:DC56   8   8   SEP #$30
08:DC58   8   8   LDA #$88
08:DC5A   8   8   STA $0A7B         ; Pending $88 without replacing the current pose this visit.
08:DC5D   8   8   LDA #$80
08:DC5F   8   8   TRB $0A7D
08:DC62   8   8   PLP
```

### 02:DBD9

Break up the crystal on the following projectile visit.

```asm
; Source    M   X   Instruction       Interpretation
02:DBD9   8   8   REP #$10
02:DBDB   8  16   LDY #$0008        ; Nine requests maximum.
02:DBDE   8  16   JSL $00DA97
02:DBE2   8  16   BNE $02:DC10      ; Stop on the first failure.
02:DBE4   8  16   INC $0000,X
02:DBE7   8  16   LDA #$2B
02:DBE9   8  16   STA $000A,X       ; Use small-object type $2B.
02:DBEC   8  16   JSL $08CB42
02:DBF0   8  16   AND #$01
02:DBF2   8  16   CLC
02:DBF3   8  16   ADC #$34
02:DBF5   8  16   ORA #$80
02:DBF7   8  16   STA $000B,X
02:DBFA   8  16   LDA $11
02:DBFC   8  16   STA $0011,X       ; Preserve flags.
02:DBFF   8  16   REP #$20
02:DC01  16  16   LDA $05
02:DC03  16  16   STA $0005,X
02:DC06  16  16   LDA $08
02:DC08  16  16   STA $0008,X
02:DC0B  16  16   SEP #$20
02:DC0D   8  16   DEY
02:DC0E   8  16   BPL $02:DBDE
02:DC10   8  16   SEP #$10
02:DC12   8   8   LDA #$04
02:DC14   8   8   STA $01           ; Retire regardless of available capacity.
02:DC16   8   8   RTS
```

### 02:DC17

Remove the projectile on its next turn.

```asm
; Source    M   X   Instruction       Interpretation
02:DC17   8   8   JML $00DB67       ; The original slot is clear on 93 in the escape trial.
```

### 08:DFA9

Select the default vertical shake arguments.

```asm
; Source    M   X   Instruction       Interpretation
08:DFA9   8   8   PHP
08:DFAA   8   8   SEP #$30
08:DFAC   8   8   LDX #$03          ; Amplitude three.
08:DFAE   8   8   LDY #$01          ; Divider one.
08:DFB0   8   8   BRA $08:DFB5
```

### 08:DFB5

Restart the vertical shake timer.

```asm
; Source    M   X   Instruction       Interpretation
08:DFB5   8   8   STA $1E8A         ; Thirty before the camera consumer.
08:DFB8   8   8   STX $1E93
08:DFBB   8   8   STY $1E8F
08:DFBE   8   8   STY $1E91
08:DFC1   8   8   STZ $1E95
08:DFC4   8   8   LDA #$02
08:DFC6   8   8   TSB $1E88         ; Set vertical axis bit one.
08:DFC9   8   8   PLP
```

### 00:DDF3

Consume that axis later on the same pass.

```asm
; Source    M   X   Instruction       Interpretation
00:DDF3  16   8   LDA $30
00:DDF5  16   8   BIT #$0002
00:DDF8  16   8   BEQ $00:DDFD
00:DDFA  16   8   JSR $E135         ; The request visit changes phase before applying any offset.
```

### 00:E135

Apply a vertical impulse on alternate updates.

```asm
; Source    M   X   Instruction       Interpretation
00:E135  16   8   SEP #$20
00:E137   8   8   DEC $32           ; First visit leaves 29.
00:E139   8   8   BEQ $00:E15F
00:E13B   8   8   DEC $39
00:E13D   8   8   BNE $00:E149
00:E13F   8   8   LDA $3D
00:E141   8   8   EOR #$80          ; Flip sign bit.
00:E143   8   8   STA $3D
00:E145   8   8   LDA $37
00:E147   8   8   STA $39
00:E149   8   8   LDA $3D
00:E14B   8   8   BMI $00:E163
00:E14D   8   8   LDA $3B
00:E14F   8   8   STA $0000
00:E152   8   8   STZ $0001
00:E155   8   8   REP #$21
00:E157  16   8   LDA $08
00:E159  16   8   ADC $0000
00:E15C  16   8   STA $08           ; The update after the first bounce adds three to Y.
00:E15E  16   8   RTS
```

### 00:D28E

Build the CPU submission stream, stopping before coprocessor work.

```asm
; Source    M   X   Instruction       Interpretation
00:D28E   8  16   STZ $6620
00:D291   8  16   JSR $D36D         ; Process the trap and boss lists.
00:D294   8  16   JSR $D3F9
00:D297   8  16   JSR $D49C         ; Then consider the player.
00:D29A   8  16   JSR $D3B3
```

### 00:D384

Visit the projectile list in order.

```asm
; Source    M   X   Instruction       Interpretation
00:D384   8  16   STZ $0E
00:D386   8  16   LDA #$00
00:D388   8  16   XBA
00:D389   8  16   LDA $0E
00:D38B   8  16   CMP $E9
00:D38D   8  16   BCS $00:D39B
00:D38F   8  16   ASL A
00:D390   8  16   TAY
00:D391   8  16   LDX $0740,Y       ; The three trap slots are $1318, $1358 and $1398.
00:D394   8  16   JSR $D42A         ; Each generates its own record.
00:D397   8  16   INC $0E
00:D399   8  16   BRA $00:D386
```

### 00:D39B

Then consume the body list.

```asm
; Source    M   X   Instruction       Interpretation
00:D39B   8  16   STZ $0E
00:D39D   8  16   LDA #$00
00:D39F   8  16   XBA
00:D3A0   8  16   LDA $0E
00:D3A2   8  16   CMP $EA
00:D3A4   8  16   BCS $00:D3B2
00:D3A6   8  16   ASL A
00:D3A7   8  16   TAY
00:D3A8   8  16   LDX $0780,Y
00:D3AB   8  16   JSR $D42A         ; The boss follows the traps in this control.
00:D3AE   8  16   INC $0E
00:D3B0   8  16   BRA $00:D39D
```

### 00:D49C

The ordinary player visibility check still runs.

```asm
; Source    M   X   Instruction       Interpretation
00:D49C   8  16   LDX #$09D8
00:D49F   8  16   LDA $0E,X
00:D4A1   8  16   BEQ $00:D4A6      ; Zero suppresses the player on a control fork.
00:D4A3   8  16   JSR $D42A         ; With +$0E one the player submits after all four earlier records.
00:D4A6   8  16   RTS
```

### 00:D42A

Pack one submission and resolve its frame pointer.

```asm
; Source    M   X   Instruction       Interpretation
00:D42A   8  16   LDA #$00
00:D42C   8  16   XBA
00:D42D   8  16   LDA $6620
00:D430   8  16   INC $6620         ; The probe mirrors the running record count for CPU reads only.
00:D433   8  16   REP #$20
00:D435  16  16   AND #$00FF
00:D438  16  16   ASL A
00:D439  16  16   ASL A
00:D43A  16  16   ASL A
00:D43B  16  16   ASL A
00:D43C  16  16   TAY               ; Record stride 16.
00:D43D  16  16   SEP #$20
00:D43F   8  16   LDA $11,X
00:D441   8  16   AND #$C0
00:D443   8  16   STA $6226,Y       ; Split off facing and vertical flip.
00:D446   8  16   LDA $11,X
00:D448   8  16   AND #$3F
00:D44A   8  16   STA $6224,Y       ; Low flags $22 for the player or $2A for the trap.
00:D44D   8  16   LDA $18,X
00:D44F   8  16   STA $6225,Y       ; Independent low indices.
00:D452   8  16   REP #$20
00:D454  16  16   LDA $05,X
00:D456  16  16   STA $6220,Y
00:D459  16  16   LDA $08,X
00:D45B  16  16   STA $6222,Y       ; Integer Y.
00:D45E  16  16   PHX
00:D45F  16  16   LDA $16,X
00:D461  16  16   AND #$00FF
00:D464  16  16   STA $14
00:D466  16  16   ASL A
00:D467  16  16   CLC
00:D468  16  16   ADC $14
00:D46A  16  16   TAX
00:D46B  16  16   LDA $0D8000,X     ; Three times sheet ID.
00:D46F  16  16   STA $1C
00:D471  16  16   LDA $0D8002,X     ; Fetch the bank and an extra byte with a word read.
00:D475  16  16   STA $1E
00:D477  16  16   PLX
00:D478  16  16   PHY
00:D479  16  16   LDA $17,X
00:D47B  16  16   AND #$007F        ; Only the low seven frame bits reach the index.
00:D47E  16  16   STA $14
00:D480  16  16   ASL A
00:D481  16  16   CLC
00:D482  16  16   ADC $14
00:D484  16  16   TAY
00:D485  16  16   LDA [$1C],Y
00:D487  16  16   STA $18
00:D489  16  16   INY
00:D48A  16  16   LDA [$1C],Y
00:D48C  16  16   STA $19
00:D48E  16  16   PLY
00:D48F  16  16   LDA $18
00:D491  16  16   STA $6227,Y       ; Compare record order and address offsets only.
00:D494  16  16   LDA $19
00:D496  16  16   STA $6228,Y
00:D499  16  16   SEP #$20
00:D49B   8  16   RTS
```

## Sources

- `docs/parity/native-snail-capture/README.md`
- `docs/parity/native-code/x2/x2-pool-fa37-0b.md`
- `docs/parity/native-code/x2/x2-shared-08a726.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-shared-08df87.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `XSharp.Bosses.X2/CrystalSnailShot.cs`
- `XSharp.Bosses.X2/Controllers/CrystalSnailProjectile.cs`
- `XSharp/Engine/Entities/Player.cs`
- `tools/parity/test_x2_snail_capture.py`

## Open questions

- The exposed stage-six boss fixture receives hurt count 24 and seed one. The raw input mapper precedes each actor pass. The room setup and first 22 visits are reused for the jump branch. The independent room loader publishes the group $30 pair checked by the base fixture.
- From (5398,687) the first trap captures on visit 30. The player request takes effect on 31. Setting player display byte zero in the age-five control removes only that slot. The regular CPU packer runs on an independent copy and mirrors only the next record count at $6620. No command is submitted to the coprocessor. Transparency, blending and final pixel priority remain open.
- Jump held on 22 through 27 leads to two bounces at 54 and 62. The crystal copies its previous integer Y to the player before moving. The player fraction remains 33. Each bounce invokes the vertical camera routine, first changing phase and then adding three to foreground Y.
- The grounded capture takes 50 fresh input words on 42 through 91. On 91 the player is still in action $16 with $88 pending. Nine breakup requests and trap retirement mode four follow on 92. On 93 the trap is cleared. A separate stage-exit control limits the fragment pool to zero, one, eight or nine.
- Moving only the boss X before 42 brackets its two damage receivers. A surviving player enters hurt on 43 before the capture dispatcher checks for interruption. With four HP the fatal contact changes the projectile scheduler first. Through 45 the held path preserves the latch. Only the diagnostic normal scan on that same state reaches the zero-HP branch.
