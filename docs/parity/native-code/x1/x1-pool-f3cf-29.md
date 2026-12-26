# X1 — Storm Eagle wind puff, allocation clock and retirement

X1 USA v1.0 has no family 1 $29 or regular actor $52 placement in the thirteen stage lists. Type 2 event $20 instead appears at $85:94CC (stage 5, index 105, parameter 0, X 7040, Y 160) and $85:A21B (stage 10, index 56, parameter 0, X 4224, Y 624). Both match the packages. The room retries body $52 after a strict crossing and camera alignment. During active wind, Storm Eagle attempts one $1928-pool puff every third visit before evaluating player displacement. An uninterrupted 120, 240 or 360 visits therefore permit 40, 80 or 120 attempts regardless of capacity. A successfully initialized puff takes one shared random byte for its signed pixel offset. It moves on 23 subsequent eligible visits and retires before movement on script tick 24. With unchanged facing that gives 14720 subpixels outward and 4416 upward from the randomized start.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F17 | 1 | On the main update path zero selects the regular scan and nonzero selects the status-sensitive scan. | `80:D293`, `80:D296` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$00 | 1 | Positive activation enters the full scan. The alternate scan can resubmit a marked slot without running it. | `87:DE71`, `80:D363`, `80:D388`, `80:D38C`, `82:839A` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$01 | 1 | Phase byte tested with status during allocation. Zero initializes. Two advances the active effect. | `82:82D8`, `83:F49D`, `83:F4A8`, `82:839A` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$04 | 3 | X in 1/256 pixel units. Parent copy and initial random offset affect only integer +$05..+$06. Integration includes the retained low fraction. | `87:DE84`, `83:F4D5`, `83:F4E6`, `83:F4E8`, `82:820D`, `82:8211`, `82:821E` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$07 | 3 | Y in 1/256 pixel units. Integer part starts 26 pixels below the boss. Positive upward speed is subtracted. | `87:DE8D`, `82:8223`, `82:8227`, `82:823A` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$0A | 1 | Local ID $29. The full and restricted scans both use the program-bank $F3CF table. | `87:DE76`, `80:D36B`, `80:D392` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$0E | 1 | Submission marker. Clearing this byte on camera failure does not release the record. | `80:D369`, `80:D390`, `80:D39B`, `82:80D6`, `82:80DD` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$0F | 1 | Script marker. Bit 7 after a tick triggers release before any motion. | `84:8F44`, `83:F4FE`, `83:F500`, `83:F502` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$11 | 1 | Attribute byte. The spawner copies bit $40, the initializer adds $34 and movement selects acceleration from the current bit 6. | `87:DE7D`, `83:F4BA`, `83:F4BC`, `83:F4BF`, `83:F506`, `83:F509` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$12 | 1 | Submission table offset zero selects the queue at $0960. | `83:F4AC`, `82:80E1`, `82:8117` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$13 | 1 | Script duration decremented on a running visit. Expiry can load a new marker. | `84:8EEE`, `84:8F3E` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$14 | 2 | Current script record offset used to fetch the duration and marker. | `84:8F38`, `84:8F3C`, `84:8F42` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$16 | 1 | Script family $17, initialized before selecting entry zero. | `83:F4B0`, `83:F4B4` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$18 | 1 | Cleared in initialization. No later use in the local effect code. | `83:F4AA` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$1A | 2 | Signed horizontal speed in 1/256 pixel per visit. Starts at -1024 or +1024, then adds or subtracts 32 before motion. | `83:F4C7`, `83:F4DC`, `82:81C5`, `82:81CB`, `82:81E2`, `82:81E4`, `82:820F` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$1C | 2 | Signed upward speed initially zero. Each surviving movement visit adds 16 before integration. | `83:F4EA`, `82:81BB`, `82:81BD`, `82:81D8`, `82:81DA`, `82:8225` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$1E | 1 | Unsigned upward acceleration of 16 subpixels per squared update. | `83:F4F4`, `82:81B6`, `82:81B8`, `82:81D3`, `82:81D5` |
| Pool record at $1928 + $20*n, n from 0 through 30 | +$1F | 1 | Horizontal acceleration magnitude 32. The word load at the record boundary is masked to the low byte. | `83:F4F0`, `82:81C0`, `82:81C2`, `82:81DD`, `82:81DF` |
| Low WRAM | $0BA6 | 2 | Shared random state. The new high byte is the high byte of three times the old word modulo 65536. The new low byte adds that high value to the old low byte modulo 256. The effect consumes the new low byte. | `84:9089`, `84:908E`, `84:9094`, `84:9098`, `84:909B`, `83:F4CD`, `83:F4E2` |
| Storm Eagle in the $0E68 pool | +$01 | 1 | Phase four dispatches combat. | `87:D85C`, `87:D85E` |
| Storm Eagle in the $0E68 pool | +$02 | 1 | Combat action zero is wind. | `87:D9A5`, `87:D9A7` |
| Storm Eagle in the $0E68 pool | +$03 | 1 | Wind substep. Only active offset four consumes the puff clock. | `87:DA2A`, `87:DA39`, `87:DA66`, `87:DABA`, `87:DB24` |
| Storm Eagle in the $0E68 pool | +$05 | 2 | Boss integer X copied before applying the separate puff offset. | `87:DE82`, `87:DADC`, `87:DAF6` |
| Storm Eagle in the $0E68 pool | +$08 | 2 | Boss integer Y, also used by the independent push height gate. | `87:DE87`, `87:DACA` |
| Storm Eagle in the $0E68 pool | +$11 | 1 | Facing bit $40 is passed to each allocated puff. The push test samples the same bit through a word at +$10. | `87:DE79`, `87:DE7B`, `87:DAD3`, `87:DAD6` |
| Storm Eagle in the $0E68 pool | +$34 | 2 | Word duration for active wind. The rest uses the low byte alone. | `87:DA5C`, `87:DB10`, `87:DB18`, `87:DB2B` |
| Storm Eagle in the $0E68 pool | +$39 | 1 | Attempt timer initialized and reloaded to three. Failed allocation does not refund the countdown. | `87:DA3D`, `87:DE63`, `87:DE69` |
| Room trigger in the $1D08 pool | +$01 | 1 | Initial check, strict crossing and pending body reservation use phases zero, two and four. | `87:FD4F`, `87:FD5C`, `87:FDA5` |
| Room trigger in the $1D08 pool | +$05 | 2 | Boundary compared to the player integer X before and after arming. | `87:FD60`, `87:FD6E` |
| Low WRAM | $1F49 | 1 | Pending encounter latch held through camera mismatch and regular-pool exhaustion. | `87:FDA0`, `87:FDBF` |
| Low WRAM | $0BAC | 3 | Player fixed-point X. A qualifying wind push shifts the position by two pixels independently of the puff. | `87:DAE0`, `87:DAE7`, `87:DAF1`, `87:DAFA`, `87:DB01`, `87:DB0B` |
| Low WRAM | $0BB0 | 2 | Player integer Y must be below boss Y plus 16 numerically to allow a horizontal push. | `87:DAC6`, `87:DACA`, `87:DACE` |
| Low WRAM | $1E60 | 2 | Camera X target for the pending room. Stage 5 uses 7008 and stage 10 uses 4192. | `87:FD80`, `87:FD94`, `87:FDAC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5F0` | `96 F6` | `80` | `80:F696` | `80:D3C1` | The type 2 ID $20 bridge is distinct from the later actor and puff bridges. |
| `80:F5F0` | `96 F6` | `80` | `80:F696` | `80:D3E2` | The type 2 ID $20 bridge is distinct from the later actor and puff bridges. |
| `80:F697` | `4F FD 87` | encoded | `87:FD4F` | `80:F696` | Start the Storm Eagle room handler. |
| `87:FD54` | `5A FD` | `87` | `87:FD5A` | `87:FD51` | Take the initial sample. |
| `87:FD56` | `6C FD` | `87` | `87:FD6C` | `87:FD51` | Wait for a strict crossing. |
| `87:FD58` | `A7 FD` | `87` | `87:FDA7` | `87:FD51` | Wait for alignment and boss capacity. |
| `87:FDB2` | `21 83 82` | encoded | `82:8321` | `87:FDB1` | Request the Storm Eagle body. |
| `87:FDC3` | `98 83 82` | encoded | `82:8398` | `87:FDC2` | Release the room after admitting the body. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Run the normal regular actor scan before the small effects. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Run the restricted $1928 scan. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Run the full $1928 scan. |
| `80:F421` | `18 F5` | `80` | `80:F518` | `80:D36F` | ID $29 uses $80:F3CF + $52. This is a two-byte program-bank address. |
| `80:F421` | `18 F5` | `80` | `80:F518` | `80:D396` | ID $29 uses $80:F3CF + $52. This is a two-byte program-bank address. |
| `80:F519` | `9D F4 83` | encoded | `83:F49D` | `80:F518` | Three-byte JSL operand enters the assigned routine. |
| `80:D3A0` | `B4 80 82` | encoded | `82:80B4` | `80:D39F` | Refresh a marked positive-status slot without entering its controller. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Process an active regular actor. |
| `80:F997` | `61 FB` | `80` | `80:FB61` | `80:D55A` | Type 3 ID $52 reads the program-bank word at $80:F997. |
| `80:FB62` | `5C D8 87` | encoded | `87:D85C` | `80:FB61` | The long call selects the Storm Eagle controller. |
| `87:DE6C` | `D3 82 82` | encoded | `82:82D3` | `87:DE6B` | Search for one free small-object record. |
| `87:D865` | `A1 D9` | `87` | `87:D9A1` | `87:D85E` | Body phase $04 dispatches combat. |
| `87:DA22` | `2A DA` | `87` | `87:DA2A` | `87:D9A7` | Combat action zero is wind. |
| `87:DA2F` | `37 DA` | `87` | `87:DA37` | `87:DA2C` | Wind substep 0. Seed both clocks. |
| `87:DA31` | `98 DA` | `87` | `87:DA98` | `87:DA2C` | Wind substep 2. Wait for landing. |
| `87:DA33` | `BD DA` | `87` | `87:DABD` | `87:DA2C` | Wind substep 4. Attempt the effect and evaluate the player push. |
| `87:DA35` | `27 DB` | `87` | `87:DB27` | `87:DA2C` | Wind substep 6. Count down the rest. |
| `87:DA46` | `86 90 84` | encoded | `84:9086` | `87:DA45` | Draw for the wind duration before active emission. |
| `87:DAC2` | `63 DE` | `87` | `87:DE63` | `87:DAC1` | Run the three-visit puff clock independently of the push. |
| `87:DA8C` | `1F DE` | `87` | `87:DE1F` | `87:DA8B` | Abandon the descent when too far from the center. |
| `87:DB30` | `1F DE` | `87` | `87:DE1F` | `87:DB2F` | Choose the next attack on rest expiry. |
| `83:F4A2` | `A6 F4` | `83` | `83:F4A6` | `83:F49F` | Phase zero initializes the signed horizontal speed. |
| `83:F4A4` | `FA F4` | `83` | `83:F4FA` | `83:F49F` | Phase two advances the script before deciding whether to move. |
| `83:F4B5` | `07 8F 84` | encoded | `84:8F07` | `83:F4B4` | Install selector zero. |
| `83:F4CA` | `86 90 84` | encoded | `84:9086` | `83:F4C9` | Sample the displacement for clear bit 6. |
| `83:F4DF` | `86 90 84` | encoded | `84:9086` | `83:F4DE` | Sample the displacement for set bit 6. |
| `83:F4F7` | `B4 80 82` | encoded | `82:80B4` | `83:F4F6` | Check the initial position. |
| `83:F4FB` | `EA 8E 84` | encoded | `84:8EEA` | `83:F4FA` | Advance the script before testing its marker. |
| `83:F503` | `98 83 82` | encoded | `82:8398` | `83:F502` | Release on a negative marker. |
| `83:F50D` | `CF 81 82` | encoded | `82:81CF` | `83:F50C` | Apply clear-bit movement. |
| `83:F513` | `B2 81 82` | encoded | `82:81B2` | `83:F512` | Apply set-bit movement. |
| `83:F517` | `B4 80 82` | encoded | `82:80B4` | `83:F516` | Check the new position. |
| `82:80EA` | `0B 81` | `82` | `82:810B` | `82:80E7` | Offset zero uses the queue at $0960. |
| `AF:A045` | `30 AE AF` | encoded | `AF:AE30` | `84:8F1C` | Three-byte control-table base assembled by the word load and the separate bank read at $84:8F24. The selector offset is relative. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3B1

Resolve room event ID $20 in the type 2 scanner.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08        ; Visit sixteen $10-byte room records starting at $1D08.
80:D3B6  16   8   TCD
80:D3B7  16   8   SEP #$30
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip an inactive room record.
80:D3BD   8   8   LDA $0A           ; Read the room record ID at +$0A.
80:D3BF   8   8   ASL A
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Use $80:F5B0 + $40 for this ID.
80:D3C4   8   8   REP #$21
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6
80:D3CF  16   8   SEP #$30
80:D3D1   8   8   RTS
```

### 80:D3D2

Resolve the same event in the alternate scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD
80:D3D8  16   8   SEP #$30
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; This alternate scan updates only negative status.
80:D3DE   8   8   LDA $0A
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; The second scan uses the same program-bank room table.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F696

Call the encounter trigger.

```asm
; Source    M   X   Instruction       Interpretation
80:F696   8   8   JSL $87FD4F       ; Enter bank $87 with D still on the room record.
80:F69A   8   8   RTS
```

### 87:FD4F

Select the room phase.

```asm
; Source    M   X   Instruction       Interpretation
87:FD4F   8   8   LDX $01
87:FD51   8   8   JMP ($FD54,X)     ; Use even offsets in a three-word program-bank table.
```

### 87:FD5A

Reject an initial sample already past the boundary.

```asm
; Source    M   X   Instruction       Interpretation
87:FD5A   8   8   LDA #$02
87:FD5C   8   8   STA $01           ; Advance the room record to phase two.
87:FD5E   8   8   REP #$20
87:FD60  16   8   LDA $05
87:FD62  16   8   CMP $0BAD
87:FD65  16   8   BCC $87:FD68      ; If event X is already less than player X, retire the event. Equality keeps it armed.
87:FD67  16   8   RTL
```

### 87:FD68

Retire a late trigger.

```asm
; Source    M   X   Instruction       Interpretation
87:FD68  16   8   JML $828398       ; No actor is allocated on this path.
```

### 87:FD6C

Require a strict crossing after arming.

```asm
; Source    M   X   Instruction       Interpretation
87:FD6C   8   8   REP #$20
87:FD6E  16   8   LDA $05
87:FD70  16   8   CMP $0BAD
87:FD73  16   8   BCC $87:FD76      ; Now event X below player X starts the hold. Equality continues waiting.
87:FD75  16   8   RTL
```

### 87:FD76

Set the normal encounter bounds.

```asm
; Source    M   X   Instruction       Interpretation
87:FD76  16   8   LDX $1F7A
87:FD79  16   8   CPX #$09
87:FD7B  16   8   BCS $87:FD91      ; Stage nine and above choose the refight branch.
87:FD7D  16   8   LDA #$1B60
87:FD80  16   8   STA $1E60         ; Write $1B60 to both horizontal limits.
87:FD83  16   8   STA $1E5E
87:FD86  16   8   LDA #$002F
87:FD89  16   8   STA $1E6E         ; Fix the vertical limits at 47.
87:FD8C  16   8   STA $1E68
87:FD8F  16   8   BRA $87:FD9A
```

### 87:FD91

Join both paths to request the room hold.

```asm
; Source    M   X   Instruction       Interpretation
87:FD91  16   8   LDA #$1060
87:FD94  16   8   STA $1E60         ; Refight horizontal limits are $1060.
87:FD97  16   8   STA $1E5E
87:FD9A  16   8   SEP #$20          ; Both paths select byte A before the hold call.
87:FD9C   8   8   JSL $849FE6
87:FDA0   8   8   INC $1F49         ; Increment the pending latch once.
87:FDA3   8   8   LDA #$04
87:FDA5   8   8   STA $01           ; Phase four continues immediately into the alignment check.
```

### 87:FDA7

Request a regular boss record only after camera alignment.

```asm
; Source    M   X   Instruction       Interpretation
87:FDA7   8   8   REP #$20
87:FDA9  16   8   LDA $1E4D
87:FDAC  16   8   CMP $1E60
87:FDAF  16   8   BNE $87:FDC6      ; An unaligned camera returns with the pending latch intact.
87:FDB1  16   8   JSL $828321       ; This different allocator scans $0E68 through $1228 exclusive, stride $40. Both exits return M8 X16.
```

### 87:FDB5

Spawn regular actor $52 on success.

```asm
; Source    M   X   Instruction       Interpretation
87:FDB5   8  16   BNE $87:FDC6      ; Pool exhaustion leaves phase four pending. The next room visit retries.
87:FDB7   8  16   INC $0000,X       ; Set the activation byte on a free regular record.
87:FDBA   8  16   LDA #$52
87:FDBC   8  16   STA $000A,X       ; Store ID $52 before releasing the room record.
87:FDBF   8  16   STZ $1F49         ; Only success clears the pending latch here.
87:FDC2   8  16   JML $828398
```

### 87:FDC6

Keep the pending room record.

```asm
; Source    M   X   Instruction       Interpretation
87:FDC6  16   8   RTL               ; Camera mismatch enters in M16 X8. Slot failure enters in M8 X16. RTL has no width-dependent operand.
```

### 80:D267

Choose a regular actor pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; A zero pass selector runs the regular actor scanner.
80:D26C   8   8   JSR $D51D
80:D26F   8   8   BRA $80:D274      ; The alternate scan skips that call.
```

### 80:D271

Order actor emission before camera processing and the small pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The boss can reserve a small slot during this call.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282      ; A nonzero selector skips the player service.
80:D27E   8   8   JSL $819D5D
80:D282   8   8   STZ $1F1C
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; The same selector can bypass the camera calls before the small-object pass at $80:D293.
80:D28A   8   8   JSR $DDF1         ; On the normal path the camera update follows the actor scan.
80:D28D   8   8   JSR $D55D
80:D290   8   8   JSR $DEF1
```

### 80:D293

Choose the regular or restricted scanner in the main update.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the global pass selector.
80:D296   8   8   BEQ $80:D29D      ; Zero chooses the full pass.
80:D298   8   8   JSR $D380         ; A nonzero selector restricts updates to negative status slots.
80:D29B   8   8   BRA $80:D2A0      ; Skip the full pass after the restricted call.
```

### 80:D29D

Invoke the full pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; All nonzero activation bytes qualify.
```

### 80:D35B

Scan the $1928 pool in ascending slot order.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Start with D at $1928. Each record occupies $20 bytes.
80:D360  16   8   TCD
80:D361  16   8   SEP #$30          ; Select byte A and indexes for each slot.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip a zero status. This pass accepts either sign for every active slot.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear bit 7 of the submission marker before running the controller.
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double local ID $29 to byte offset $52.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; JSR reads a word in program bank $80. The bridge returns to the stride calculation.
80:D372   8   8   REP #$21
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020
80:D378  16   8   CMP #$1D08        ; Stop at $1D08 exclusive after 31 records.
80:D37B  16   8   BCC $80:D360
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Use the alternate scan when status bit 7 matters.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928
80:D385  16   8   TCD
80:D386  16   8   SEP #$30
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; A zero status skips all work.
80:D38C   8   8   BPL $80:D39B      ; A positive status bypasses control logic. A negative status permits the update.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear the old high marker bit only along the update path.
80:D392   8   8   LDA $0A
80:D394   8   8   ASL A
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same program-bank word as the full scan.
80:D399   8   8   BRA $80:D3A3      ; Skip the presentation-only path after the bridge returns.
```

### 80:D39B

Handle positive status without advancing controller state.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip this record unless +$0E still has bit 7 set.
80:D39F   8   8   JSL $8280B4       ; Recheck the camera window for an already marked record.
80:D3A3   8   8   REP #$21          ; Both active paths and empty records join the stride.
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Loop back to the next TCD while below the exclusive limit.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:F518

Call the controller through the selected bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F518   8   8   JSL $83F49D       ; The JSL carries all three target bytes and leaves the current slot in D.
80:F51C   8   8   RTS               ; Return from the local indexed call in either scanner.
```

### 80:D500

Visit regular actors in the separate $0E68 pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; The parent is dispatched in one of fifteen $40-byte records.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Each iteration selects byte A and indexes.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Only active slots call the dispatcher.
80:D50C   8   8   JSR $D546
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228        ; End at $1228 exclusive.
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Resolve regular actor $52.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Load the actor ID from the current regular record.
80:D558   8   8   ASL A             ; ID $52 doubles to $A4.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; The indexed jump uses $80:F8F3 + $A4. This table is distinct from the child pool.
```

### 80:FB61

Enter Storm Eagle through the regular actor bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB61   8   8   JSL $87D85C       ; Call the boss with D on a regular actor.
80:FB65   8   8   RTS               ; Return directly to the regular scanner.
```

### 87:DE63

Count eligible parent calls before reserving a small record.

```asm
; Source    M   X   Instruction       Interpretation
87:DE63   8   8   DEC $39           ; Decrement parent +$39 first.
87:DE65   8   8   BNE $87:DE92      ; A nonzero result returns immediately with byte registers.
87:DE67   8   8   LDA #$03
87:DE69   8   8   STA $39           ; Reload three before the slot search. Failure still consumes this opportunity.
87:DE6B   8   8   JSL $8282D3       ; The allocator returns X16 on both outcomes. D still identifies the boss.
```

### 87:DE6F

Seed the child from the current boss position and facing.

```asm
; Source    M   X   Instruction       Interpretation
87:DE6F   8  16   BNE $87:DE90      ; Failure reaches $87:DE90 in M8 X16 with no writes to a child.
87:DE71   8  16   INC $0000,X       ; Success raises activation to one, a positive status.
87:DE74   8  16   LDA #$29
87:DE76   8  16   STA $000A,X       ; Use ID $29 in the $1928 pool.
87:DE79   8  16   LDA $11
87:DE7B   8  16   AND #$40
87:DE7D   8  16   STA $0011,X       ; Only direction bit $40 passes from the boss to the child.
87:DE80   8  16   REP #$20
87:DE82  16  16   LDA $05
87:DE84  16  16   STA $0005,X       ; Copy the whole-pixel X word.
87:DE87  16  16   LDA $08
87:DE89  16  16   CLC
87:DE8A  16  16   ADC #$001A        ; Add 26 to the boss integer Y.
87:DE8D  16  16   STA $0008,X       ; No owner pointer, parameter or fractional position byte is written on this path.
```

### 87:DE90

Restore byte registers after the allocation attempt.

```asm
; Source    M   X   Instruction       Interpretation
87:DE90  16  16   SEP #$30          ; The shown widths follow successful fallthrough. Failed allocation enters this same SEP with M8 X16. Both exits become M8 X8.
87:DE92   8   8   RTS               ; The nonzero timer branch also arrives here in M8 X8.
```

### 87:D85C

Select the regular actor phase.

```asm
; Source    M   X   Instruction       Interpretation
87:D85C   8   8   LDX $01
87:D85E   8   8   JMP ($D861,X)     ; Even offsets select four bank-$87 words. The combat route is offset $04.
```

### 87:D9A1

Run the chosen attack before testing the body for damage.

```asm
; Source    M   X   Instruction       Interpretation
87:D9A1   8   8   LDA $33
87:D9A3   8   8   TSB $11
87:D9A5   8   8   LDX $02
87:D9A7   8   8   JSR ($DA22,X)     ; Action zero enters the wind subtable.
87:D9AA   8   8   JSR $DE3F         ; Perform the body marker check after the action.
87:D9AD   8   8   LDA #$07
87:D9AF   8   8   LDX $37
87:D9B1   8   8   BEQ $87:D9B5
87:D9B3   8   8   LDA #$05
87:D9B5   8   8   STA $28
87:D9B7   8   8   JSL $849B43       ; The later hit check cannot undo the allocation attempt already made by this action.
```

### 87:DA2A

Select the wind substep.

```asm
; Source    M   X   Instruction       Interpretation
87:DA2A   8   8   LDX $03
87:DA2C   8   8   JMP ($DA2F,X)     ; Body +$03 selects setup, descent, active wind or rest by even byte offset.
```

### 87:DA37

Seed the independent three-visit effect timer.

```asm
; Source    M   X   Instruction       Interpretation
87:DA37   8   8   LDA #$04
87:DA39   8   8   STA $03           ; Preselect active wind. An airborne start can change this step.
87:DA3B   8   8   LDA #$03
87:DA3D   8   8   STA $39           ; Initialize the effect timer to three before any active visit.
87:DA3F   8   8   JSL $84AC9B
87:DA43   8   8   REP #$20
87:DA45  16   8   JSL $849086       ; Draw once for the attack duration. Allocated puffs draw separately at initialization.
87:DA49  16   8   LSR A
87:DA4A  16   8   BCC $87:DA51      ; An even result tests the next bit. An odd result chooses 240.
87:DA4C  16   8   LDA #$00F0
87:DA4F  16   8   BRA $87:DA5C
```

### 87:DA51

Distinguish the remaining durations.

```asm
; Source    M   X   Instruction       Interpretation
87:DA51  16   8   LSR A
87:DA52  16   8   BCC $87:DA59      ; Low bits 00 choose 120. Low bits 10 choose 360.
87:DA54  16   8   LDA #$0168
87:DA57  16   8   BRA $87:DA5C
```

### 87:DA59

Choose whether to start on the ground.

```asm
; Source    M   X   Instruction       Interpretation
87:DA59  16   8   LDA #$0078
87:DA5C  16   8   STA $34           ; Store 120, 240 or 360 in the word at +$34.
87:DA5E  16   8   SEP #$20
87:DA60   8   8   LDA $2F
87:DA62   8   8   BEQ $87:DA8F      ; On the ground keep substep $04.
87:DA64   8   8   LDA #$02
87:DA66   8   8   STA $03           ; An airborne body chooses substep $02 and starts down.
87:DA68   8   8   REP #$20
87:DA6A  16   8   LDA #$FF00
87:DA6D  16   8   STA $1C
87:DA6F  16   8   LDA $1E60
87:DA72  16   8   CLC
87:DA73  16   8   ADC $1E5E
87:DA76  16   8   CLC
87:DA77  16   8   ADC #$0100
87:DA7A  16   8   LSR A
87:DA7B  16   8   SEC
87:DA7C  16   8   SBC $05
87:DA7E  16   8   BCS $87:DA84
87:DA80  16   8   EOR #$FFFF
87:DA83  16   8   INC A
87:DA84  16   8   CMP #$00F0        ; Compare distance from the computed center to 240 pixels.
87:DA87  16   8   SEP #$20
87:DA89   8   8   BCC $87:DA8E      ; Below the threshold retain descent. Otherwise tail-jump to attack selection.
87:DA8B   8   8   JMP $DE1F
```

### 87:DA8E

Retain descent.

```asm
; Source    M   X   Instruction       Interpretation
87:DA8E   8   8   RTS               ; No effect count has been consumed yet.
```

### 87:DA8F

Prepare grounded wind.

```asm
; Source    M   X   Instruction       Interpretation
87:DA8F   8   8   LDA #$01
87:DA91   8   8   STA $38
87:DA93   8   8   JSL $848F07       ; Select the active script, then wait for the next action dispatch.
87:DA97   8   8   RTS
```

### 87:DA98

Delay active emission until landing.

```asm
; Source    M   X   Instruction       Interpretation
87:DA98   8   8   JSL $848EEA
87:DA9C   8   8   JSL $82825D
87:DAA0   8   8   JSL $84AC9B
87:DAA4   8   8   JSL $8491BE
87:DAA8   8   8   LDA $2B
87:DAAA   8   8   AND #$04
87:DAAC   8   8   BEQ $87:DABC      ; No contact bit $04 leaves the body descending.
87:DAAE   8   8   LDA #$01
87:DAB0   8   8   STA $38
87:DAB2   8   8   JSL $848F07
87:DAB6   8   8   STZ $2F           ; Clear the airborne flag.
87:DAB8   8   8   LDA #$04
87:DABA   8   8   STA $03           ; Enter substep $04 without decrementing the effect timer here.
87:DABC   8   8   RTS
```

### 87:DABD

Attempt the puff before testing the player position.

```asm
; Source    M   X   Instruction       Interpretation
87:DABD   8   8   JSL $848EEA       ; Advance the body script first.
87:DAC1   8   8   JSR $DE63         ; Call the effect clock. Both allocation outcomes proceed to the push test.
87:DAC4   8   8   REP #$20
87:DAC6  16   8   LDA $0BB0
87:DAC9  16   8   SEC
87:DACA  16   8   SBC $08
87:DACC  16   8   BCC $87:DAD3      ; An unsigned borrow admits a player above the boss.
87:DACE  16   8   CMP #$0010
87:DAD1  16   8   BCS $87:DB0E      ; For a player below the boss, a separation of 16 or more skips the push.
87:DAD3  16   8   LDA $10           ; Two shifts in word mode move bit 6 of +$11 to carry.
87:DAD5  16   8   ASL A
87:DAD6  16   8   ASL A
87:DAD7  16   8   LDA $0BAD
87:DADA  16   8   BCS $87:DAF6      ; Carry set selects the rightward branch.
87:DADC  16   8   CMP $05
87:DADE  16   8   BCS $87:DB0E      ; Clear facing bit requires player X strictly less than boss X.
87:DAE0  16   8   LDA $0BAC
87:DAE3  16   8   SEC
87:DAE4  16   8   SBC #$0200        ; Subtract 512 subpixels from the player position and propagate borrow. No velocity field is changed.
87:DAE7  16   8   STA $0BAC
87:DAEA  16   8   SEP #$20
87:DAEC   8   8   LDA $0BAE
87:DAEF   8   8   SBC #$00
87:DAF1   8   8   STA $0BAE
87:DAF4   8   8   BRA $87:DB0E
```

### 87:DAF6

Test the rightward push.

```asm
; Source    M   X   Instruction       Interpretation
87:DAF6  16   8   CMP $05
87:DAF8  16   8   BCC $87:DB0E      ; A player left of the boss fails the test. Equality qualifies in this direction.
87:DAFA  16   8   LDA $0BAC
87:DAFD  16   8   CLC
87:DAFE  16   8   ADC #$0200        ; Add two pixels to player X and propagate carry.
87:DB01  16   8   STA $0BAC
87:DB04  16   8   SEP #$20
87:DB06   8   8   LDA $0BAE
87:DB09   8   8   ADC #$00
87:DB0B   8   8   STA $0BAE
```

### 87:DB0E

Decrement the independent wind duration.

```asm
; Source    M   X   Instruction       Interpretation
87:DB0E  16   8   REP #$20          ; Skipped pushes arrive with M16. Completed pushes can arrive with M8. REP normalizes both before the word decrement.
87:DB10  16   8   DEC $34           ; Only active calls consume the wind duration, including one with a failed slot request.
87:DB12  16   8   SEP #$20
87:DB14   8   8   BNE $87:DB26      ; On a nonzero duration retain active wind.
87:DB16   8   8   LDA #$28
87:DB18   8   8   STA $34           ; Seed a 40-visit rest in the low byte after the duration word reaches zero.
87:DB1A   8   8   LDA #$00
87:DB1C   8   8   STA $38
87:DB1E   8   8   JSL $848F07
87:DB22   8   8   LDA #$06
87:DB24   8   8   STA $03           ; Select substep six. No further effect requests are made in the rest step.
87:DB26   8   8   RTS
```

### 87:DB27

Use the low byte as the rest timer.

```asm
; Source    M   X   Instruction       Interpretation
87:DB27   8   8   JSL $848EEA
87:DB2B   8   8   DEC $34
87:DB2D   8   8   BNE $87:DB32      ; Keep resting until the byte reaches zero.
87:DB2F   8   8   JSR $DE1F         ; Request the next attack.
87:DB32   8   8   RTS
```

### 82:82D3

Test all 31 slots for a free first word.

```asm
; Source    M   X   Instruction       Interpretation
82:82D3   8   8   REP #$30
82:82D5  16  16   LDX #$1928        ; Start at the same $1928 base as the two scanners.
82:82D8  16  16   LDA $0000,X       ; Test +$00 and +$01 together with a word load.
82:82DB  16  16   BEQ $82:833B      ; Zero branches to success with M16 X16.
82:82DD  16  16   TXA
82:82DE  16  16   CLC
82:82DF  16  16   ADC #$0020
82:82E2  16  16   TAX
82:82E3  16  16   CPX #$1D08        ; Advance by $20 until the exclusive $1D08 bound.
82:82E6  16  16   BCC $82:82D8
82:82E8  16  16   SEP #$20
82:82EA   8  16   LDA #$01          ; On exhaustion A=1, Z clear. X is still wide.
82:82EC   8  16   RTL
```

### 82:833B

Return the free index in X.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z, keeping X sixteen bits wide.
82:833D   8  16   RTL
```

### 83:F49D

Dispatch by the small record phase.

```asm
; Source    M   X   Instruction       Interpretation
83:F49D   8   8   LDX $01           ; Load a byte offset from +$01.
83:F49F   8   8   JMP ($F4A2,X)     ; Read two-byte entries in program bank $83. The first handler begins after two words and there is no range check.
```

### 83:F4A6

Initialize the record and handle the clear direction bit.

```asm
; Source    M   X   Instruction       Interpretation
83:F4A6   8   8   LDA #$02
83:F4A8   8   8   STA $01           ; Set phase $02 for the next dispatch.
83:F4AA   8   8   STZ $18           ; Clear +$18 and choose submission table offset zero.
83:F4AC   8   8   STZ $12
83:F4AE   8   8   LDA #$17
83:F4B0   8   8   STA $16           ; Set script family $17.
83:F4B2   8   8   LDA #$00
83:F4B4   8   8   JSL $848F07       ; Install selector zero before adjusting attributes.
83:F4B8   8   8   LDA #$34
83:F4BA   8   8   ORA $11
83:F4BC   8   8   STA $11           ; OR $34 into +$11 without changing the incoming direction bit $40.
83:F4BE   8   8   ASL A
83:F4BF   8   8   ASL A             ; The second left shift moves bit 6 into carry. REP changes accumulator width without clearing carry.
83:F4C0   8   8   REP #$20
83:F4C2  16   8   BCS $83:F4D9      ; Set carry selects the positive branch with M16 X8.
83:F4C4  16   8   LDA #$FC00
83:F4C7  16   8   STA $1A           ; A clear bit seeds horizontal speed $FC00, or -1024 subpixels per update.
83:F4C9  16   8   JSL $849086
83:F4CD  16   8   AND #$00FF        ; Keep only the low eight bits of the helper result.
83:F4D0  16   8   EOR #$FFFF
83:F4D3  16   8   INC A
83:F4D4  16   8   CLC
83:F4D5  16   8   ADC $05           ; Add the negated displacement to the whole-pixel X coordinate.
83:F4D7  16   8   BRA $83:F4E8      ; Join the shared position store with M16 X8.
```

### 83:F4D9

Initialize the positive direction.

```asm
; Source    M   X   Instruction       Interpretation
83:F4D9  16   8   LDA #$0400
83:F4DC  16   8   STA $1A           ; Seed horizontal speed $0400 or +1024 subpixels per update.
83:F4DE  16   8   JSL $849086
83:F4E2  16   8   AND #$00FF        ; Use the same low-byte mask.
83:F4E5  16   8   CLC
83:F4E6  16   8   ADC $05           ; Add the unsigned displacement to whole-pixel X.
```

### 83:F4E8

Finish initialization and submit before the first motion update.

```asm
; Source    M   X   Instruction       Interpretation
83:F4E8  16   8   STA $05           ; Store only the integer X word. The fractional byte is outside this store.
83:F4EA  16   8   STZ $1C           ; Clear the vertical speed word.
83:F4EC  16   8   SEP #$20
83:F4EE   8   8   LDA #$20
83:F4F0   8   8   STA $1F           ; Write $20 to +$1F.
83:F4F2   8   8   LDA #$10
83:F4F4   8   8   STA $1E           ; Write $10 to +$1E.
83:F4F6   8   8   JML $8280B4       ; The first visit attempts submission directly, without an explicit script tick or integration.
```

### 83:F4FA

Advance the script before testing the lifetime marker.

```asm
; Source    M   X   Instruction       Interpretation
83:F4FA   8   8   JSL $848EEA       ; Decrement or refresh the script duration and marker first.
83:F4FE   8   8   LDA $0F
83:F500   8   8   BPL $83:F506      ; A clear marker bit 7 permits movement.
83:F502   8   8   JML $828398       ; A negative marker releases the slot immediately, skipping motion and submission.
```

### 83:F506

Use the clear-bit movement helper.

```asm
; Source    M   X   Instruction       Interpretation
83:F506   8   8   LDA $11           ; Reread the current attribute. The branch uses its bit 6.
83:F508   8   8   ASL A
83:F509   8   8   ASL A
83:F50A   8   8   BCS $83:F512      ; Carry set after two shifts selects the opposite helper.
83:F50C   8   8   JSL $8281CF       ; Call the clear-bit movement routine.
83:F510   8   8   BRA $83:F516      ; Both directions converge on the submission check.
```

### 83:F512

Use the set-bit movement helper.

```asm
; Source    M   X   Instruction       Interpretation
83:F512   8   8   JSL $8281B2       ; Call the routine chosen by +$11 bit 6 set.
```

### 83:F516

Check the moved position.

```asm
; Source    M   X   Instruction       Interpretation
83:F516   8   8   JML $8280B4       ; No branch here frees the record merely for leaving the camera window.
```

### 84:9086

Draw a displacement byte from the shared seed.

```asm
; Source    M   X   Instruction       Interpretation
84:9086  16   8   PHP               ; Save the caller status. Both initialization paths enter with M16 X8.
84:9087  16   8   REP #$20
84:9089  16   8   LDA $0BA6
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6         ; Form three times the old seed modulo 65536.
84:9091  16   8   XBA               ; Move the high byte of the product into low A.
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; Replace the seed high byte with that product byte.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6
84:909B   8   8   STA $0BA6         ; Replace the low seed byte with its old value plus the new high byte modulo 256. The caller masks this result to eight bits.
84:909E   8   8   PLP               ; Restore M16 X8 for this use.
```

### 84:909F

Return with the displacement in low A.

```asm
; Source    M   X   Instruction       Interpretation
84:909F  16   8   RTL               ; The caller consumes the byte as an integer pixel offset.
```

### 82:81B2

Accelerate upward and subtract horizontal speed units.

```asm
; Source    M   X   Instruction       Interpretation
82:81B2   8   8   PHP               ; Save M8 X8 for the final PLP.
82:81B3   8   8   REP #$20
82:81B5  16   8   CLC
82:81B6  16   8   LDA $1E
82:81B8  16   8   AND #$00FF
82:81BB  16   8   ADC $1C
82:81BD  16   8   STA $1C           ; Add the unsigned byte at +$1E to the signed upward speed.
82:81BF  16   8   SEC
82:81C0  16   8   LDA $1F
82:81C2  16   8   AND #$00FF        ; Read only +$1F despite the word load.
82:81C5  16   8   SBC $1A
82:81C7  16   8   EOR #$FFFF
82:81CA  16   8   INC A
82:81CB  16   8   STA $1A           ; Negate acceleration minus speed to obtain previous horizontal speed minus $20.
82:81CD  16   8   BRA $82:820B      ; Join the integrator with M16 X8.
```

### 82:81CF

Accelerate upward and add horizontal speed units.

```asm
; Source    M   X   Instruction       Interpretation
82:81CF   8   8   PHP
82:81D0   8   8   REP #$20
82:81D2  16   8   CLC
82:81D3  16   8   LDA $1E
82:81D5  16   8   AND #$00FF
82:81D8  16   8   ADC $1C
82:81DA  16   8   STA $1C           ; Add $10 to upward speed, as on the other path.
82:81DC  16   8   CLC
82:81DD  16   8   LDA $1F
82:81DF  16   8   AND #$00FF        ; Mask the word at +$1F to one byte. The next record contributes no acceleration bits.
82:81E2  16   8   ADC $1A
82:81E4  16   8   STA $1A           ; Add $20 to the initially negative horizontal speed.
82:81E6  16   8   BRA $82:820B      ; The same integrator handles both directions.
```

### 82:820B

Apply the updated speeds to the fractional and integer bytes.

```asm
; Source    M   X   Instruction       Interpretation
82:820B  16   8   REP #$21
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A
82:8211  16   8   STA $04           ; Add horizontal speed across the fractional byte and the low integer X byte.
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Carry and sign extension reach high X.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract positive upward speed from Y.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Use absolute scratch byte $0000 to extend the signed Y speed.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate sign and borrow into the high Y byte.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the saved byte register widths.
```

### 82:823D

Return from either movement path.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The child now attempts submission with byte registers.
```

### 82:80B4

Test the position against the integer camera window.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; The biased unsigned test accepts camera-relative X from -32 through 287.
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Y from -16 through 239 reaches the pass handler.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; An off-window position clears the marker. The child does not use this result as a lifetime test.
82:80D8   8   8   RTL
```

### 82:80D9

Dispatch a record that passed the integer camera window.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Mark the record $81 before the queue-specific capacity test.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12
82:80E3   8   8   BPL $82:80E7
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; The initialized offset zero selects the first word of the program-bank table.
```

### 82:810B

Append the slot only if queue capacity remains.

```asm
; Source    M   X   Instruction       Interpretation
82:810B   8   8   LDA $00E8
82:810E   8   8   CMP #$20
82:8110   8   8   BCS $82:811F      ; Return without appending when the count is already 32.
82:8112   8   8   ASL A
82:8113   8   8   TAX
82:8114   8   8   REP #$20
82:8116  16   8   TDC
82:8117  16   8   STA $0960,X       ; Write D into the queue at $0960 + 2*count.
82:811A  16   8   SEP #$20
82:811C   8   8   INC $00E8         ; Increment the count after storing.
82:811F   8   8   RTL
```

### 82:8398

Free the current slot.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Zero the entire word tested by the allocator.
82:839C  16   8   STZ $02           ; Clear both nested steps. The release does not reset fractional position.
82:839E  16   8   STZ $0E           ; Also clear the marker and script flag bytes.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 84:8EEA

Advance an existing control record.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Decrement duration on each eligible tick.
84:8EF0   8   8   BNE $84:8F4F      ; A nonzero duration skips the reload.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB
84:8EF6   8   8   REP #$21
84:8EF8  16   8   LDA $14
84:8EFA  16   8   ADC #$0003        ; Step by three bytes in the common control stream.
84:8EFD  16   8   LDY $0F
84:8EFF  16   8   BPL $84:8F38      ; A clear old marker bit 7 selects the next record directly with M16 X8. The effect retires on its first negative marker.
84:8F01  16   8   STA $14
84:8F03  16   8   ADC ($14)
84:8F05  16   8   BRA $84:8F38      ; The alternate relative jump therefore does not contribute to a surviving puff.
```

### 84:8F07

Initialize a script without consuming a duration tick.

```asm
; Source    M   X   Instruction       Interpretation
84:8F07   8   8   PHP
84:8F08   8   8   PHB
84:8F09   8   8   REP #$30
84:8F0B  16  16   STA $000E
84:8F0E  16  16   LDA $16           ; Read +$16 as an unsigned byte and multiply by three.
84:8F10  16  16   AND #$00FF
84:8F13  16  16   STA $000C
84:8F16  16  16   ASL A
84:8F17  16  16   CLC
84:8F18  16  16   ADC $000C
84:8F1B  16  16   TAX
84:8F1C  16  16   LDA $AFA000,X     ; For family $17 read the low word at $AF:A045.
84:8F20  16  16   STA $14
84:8F22  16  16   SEP #$20
84:8F24   8  16   LDA $AFA002,X     ; The third byte supplies DBR $AF.
84:8F28   8  16   PHA
84:8F29   8  16   PLB
84:8F2A   8  16   REP #$20
84:8F2C  16  16   LDA $000E
84:8F2F  16  16   AND #$00FF
84:8F32  16  16   ASL A
84:8F33  16  16   TAY
84:8F34  16  16   LDA ($14),Y       ; Selector zero reads relative offset $0010 at $AF:AE30.
84:8F36  16  16   ADC $14           ; Add the base to reach $AF:AE40.
```

### 84:8F38

Load the control timer and marker.

```asm
; Source    M   X   Instruction       Interpretation
84:8F38  16  16   STA $14           ; The shown M16 X16 entry is the selector path. Reload from a tick reaches this store in M16 X8. The next SEP establishes byte indexes for both.
84:8F3A  16  16   SEP #$30
84:8F3C   8   8   LDA ($14)
84:8F3E   8   8   STA $13           ; The first duration is six. Remaining preterminal durations are five, five, three, three and two.
84:8F40   8   8   LDY #$01
84:8F42   8   8   LDA ($14),Y
84:8F44   8   8   STA $0F           ; Bit 7 first becomes set after 24 ticks, on the seventh record.
84:8F46   8   8   INY
84:8F47   8   8   LDA ($14),Y
84:8F49   8   8   STA $17
84:8F4B   8   8   LDA #$80
84:8F4D   8   8   TSB $17
84:8F4F   8   8   PLB               ; A nonzero duration branches directly to this restore.
84:8F50   8   8   PLP               ; Restore the status saved by the corresponding entry point.
```

### 84:8F51

Return to the puff.

```asm
; Source    M   X   Instruction       Interpretation
84:8F51   8   8   RTL               ; Both local callers resume with byte registers.
```

## Sources

- `MegaEDXCore/Research/mmx1-storm-eagle.json`
- `docs/bosses/review/X1-StormEagle.md`
- `docs/bosses/encounters/X1-StormEagle.md`
- `XSharp.Bosses.X1/Controllers/StormEagleControl.cs`
- `XSharp.Bosses.X1/Eagle.cs`
- `XSharp.Bosses.X1/EagleWind.cs`
- `XSharp/Engine/Entities/Effects/X1ExpandingSmoke.cs`
- `XSharp.Tests/X1StormEagleControlTests.cs`
- `XSharp/Engine/BaseEngine.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- The matching catalog hash for StormEagle.Puff covers 124 bytes, omitting the final bank operand at $83:F519. The complete 125-byte range through that byte ends in JML $82:80B4. Its SHA-256 is CEE9C6CBD53213618E757EA1B5A56DEA020A86B998B106E0BEB10A90BBDA603D. The adjacent routine begins at $83:F51A.
- EagleWind inherits PrimeWithoutAdvancing=false. X1ExpandingSmoke starts at age zero with five remaining and reaches a negative marker on the 23rd OnThink. The ROM starts with six and first decrements after initialization. Under one OnThink per subsequent eligible visit, the host releases one visit early and misses the last 288 outward and 368 upward subpixels. Verify scheduling and slot reuse at the last two visits before asserting a runtime discrepancy.
- Of four exact LDA #$29 then STA $000A,X sites, only $87:DE74 uses the $1928 allocator. $82:CBEF and $82:CD2F use $1428 and $87:B67E uses $0E68. The temporary own-ID write at $82:9033 belongs to the $80:F793 route. The regular GunVolt mapping in BaseEngine is unrelated to this puff. Computed spawns and live shared random state remain unverified.
- The room, wind and spawning spans were checked against their catalog hashes. The body introduction, other attacks and gate into combat are outside this listing. Width joins at $87:FDC6, $87:DE90, $87:DB0E and $84:8F38 have distinct incoming status paths as annotated.
