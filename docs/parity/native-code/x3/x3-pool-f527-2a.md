# X3 — Dialogue window allocation, extent counters and scene locks

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The supplied stage tuples contain no family 1 ID $2A placement. The event and capsule callers instead allocate a 32-byte record through $02:FCC8. Both scanners use slot $80:F57B, but a newly incremented record has +$00 = 1 so only the ordinary scanner invokes its controller. At default dimensions, a fresh window needs 88 increments and one comparison-only opening call before the text task starts. Closing tests for exactly one changed dimension. Once 48 updates have reduced height to zero, the 49th takes width from 40 to 39 and can release the busy flag. The alternate dimensions at $00:964C expose a boundary case. Starting from full width $80 and height $25, the first possible release is the 38th closing call, at width $5A. These counts assume no continuation or queue delay.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small record at D or new record at X | +$00 | 1 | Activity byte set to one on creation. Its sign controls alternate-scan admission. | `02:FCCE`, `80:DB0F`, `80:DB34`, `02:D92A` |
| Small record at D or new record at X | +$01 | 1 | Phase byte. The allocator checks this together with activity. | `02:F9E3`, `02:FA2E`, `02:D92A` |
| Small record at D or new record at X | +$02 | 1 | Even byte offset into the phase-specific word table. | `02:F9EA`, `02:F9FC`, `02:FA14`, `02:FA30`, `02:FAE3`, `02:FB16`, `02:FB23`, `02:FB4E`, `02:D92C` |
| Small record at D or new record at X | +$04 | 1 | Center X. | `02:FCED`, `02:FC0C`, `02:FC70` |
| Small record at D or new record at X | +$05 | 1 | Center Y. | `02:FCF3`, `02:FBDF`, `02:FC1D` |
| Small record at D or new record at X | +$06 | 1 | Message selector passed to the cooperative task. | `02:FD05`, `02:FB0E` |
| Small record at D or new record at X | +$07 | 1 | Target half-width. | `02:FCF9`, `02:FAB0`, `02:FAF3` |
| Small record at D or new record at X | +$08 | 1 | Target half-height. | `02:FCFF`, `02:FAB4`, `02:FAFE` |
| Small record at D or new record at X | +$0A | 1 | Small-record handler ID doubled to form the indexed call offset. | `02:FCD3`, `80:DB17`, `80:DB3E` |
| Small record at D or new record at X | +$0E | 1 | Auxiliary request bit 7 is cleared on table dispatch. | `80:DB15`, `80:DB3C`, `80:DB47`, `02:D92E` |
| Small record at D or new record at X | +$1A | 1 | Current half-width. | `02:FAB2`, `02:FABA`, `02:FAFC`, `02:FB35`, `02:FC0F`, `02:FC73` |
| Small record at D or new record at X | +$1B | 1 | Current half-height. | `02:FAB6`, `02:FABC`, `02:FB07`, `02:FB3E`, `02:FBE2`, `02:FBFA` |
| Low WRAM | $0000 | 1 | Scratch reused for center X, number of changed extents and split-run companion. | `02:FCB6`, `02:FCEA`, `02:FAF0`, `02:FB2B`, `02:FBEA`, `02:FCA4` |
| Low WRAM | $0008 | 1 | Message input preserved by the geometry wrapper. | `02:FCB1`, `02:FD02`, `05:9E45`, `05:A92F` |
| Low WRAM | $0060 | 1 | Nonzero while the task holds the window open. | `00:E99C`, `02:FB1C` |
| Low WRAM | $00C1 | 1 | Bit 2 is suppressed during setup and restored for active use. | `02:FCD9`, `02:FCE2`, `02:FA64`, `02:FBA4`, `02:FBCA` |
| Low WRAM | $08DB | 2 | Control value calculated from $0902 and the first list length in bytes. | `02:FC42` |
| Low WRAM | $1F38 | 1 | Resource busy gate checked twice on setup and again before exit. | `02:F9F5`, `02:FA0D`, `02:FB47` |
| Low WRAM | $1F3F | 1 | Bit 7 announces the window to callers. Bit 0 selects setup policy. | `02:FCE7`, `02:FD0C`, `02:FA32`, `02:FB52`, `05:A938` |
| Low WRAM | $1F45 | 1 | Secondary count acquired on window initialization. | `02:FACA`, `02:FB95` |
| Low WRAM | $1F46 | 1 | Message selector stored by the task initializer. | `00:E981` |
| Low WRAM | $1F4F | 1 | Scene count acquired only after allocation. | `02:FCD6`, `02:FB92` |
| Low WRAM | $1F5F | 1 | Bit 2 requests retention on exit. Bit 3 starts the successor with target dimensions. | `02:FD10`, `02:FD18`, `02:FBCF`, `02:FBD6` |
| Low WRAM | $1FAE | 1 | First of two gates for setup and conditional release. | `02:FABE`, `02:FB8A` |
| Low WRAM | $1FB5 | 1 | Second gate combined by OR. | `02:FAC1`, `02:FB8D` |
| Extended WRAM | $7FCD4B | 1 | Saved copy of the pre-allocation control byte. | `02:FCDC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F57B` | `77 F6` | `80` | `80:F677` | `80:DB1B` | Family 1 ID $2A uses word $F527 + $54, shared with the call at $80:DB42. |
| `02:F9EF` | `F5 F9` | `02` | `02:F9F5` | `02:F9EC` | Setup offset zero waits before submitting a request. |
| `02:F9F1` | `0D FA` | `02` | `02:FA0D` | `02:F9EC` | Setup offset two waits before saving the working range. |
| `02:F9F3` | `2E FA` | `02` | `02:FA2E` | `02:F9EC` | Setup offset four initializes the window. |
| `02:FAE8` | `F0 FA` | `02` | `02:FAF0` | `02:FAE5` | Active offset zero increases dimensions. |
| `02:FAEA` | `1C FB` | `02` | `02:FB1C` | `02:FAE5` | Active offset two polls the task. |
| `02:FAEC` | `26 FB` | `02` | `02:FB26` | `02:FAE5` | Active offset four closes the window. |
| `02:FAEE` | `9D FB` | `02` | `02:FB9D` | `02:FAE5` | Active offset six restores or retains state. |
| `80:DB4C` | `36 D6 02` | encoded | `02:D636` | `80:DB4B` | Use the auxiliary path for flagged positive records. |
| `80:F678` | `E3 F9 02` | encoded | `02:F9E3` | `80:F677` | Enter the bank-$02 window controller. |
| `05:9E49` | `B1 FC 02` | encoded | `02:FCB1` | `05:9E48` | Pass the message in A through the default geometry wrapper. |
| `05:A933` | `B1 FC 02` | encoded | `02:FCB1` | `05:A932` | Transfer the selector and default geometry to a new slot if available. |
| `00:9664` | `C8 FC 02` | encoded | `02:FCC8` | `00:9663` | Enter the allocator directly with the alternate arguments. |
| `05:CA23` | `C8 FC 02` | encoded | `02:FCC8` | `05:CA22` | Bypass the selector and dimension wrapper. |
| `02:FCC9` | `59 D8 02` | encoded | `02:D859` | `02:FCC8` | Scan the $20-byte pool and return with a wide X. |
| `02:F9E8` | `E3 FA` | `02` | `02:FAE3` | `02:F9E7` | Any nonzero phase selects the lifetime table. |
| `02:FA01` | `2F 87 00` | encoded | `00:872F` | `02:FA00` | Submit the setup request through the shared queue wrapper. |
| `02:FA05` | `18 FD` | `02` | `02:FD18` | `02:FA04` | Test the continuation flag. |
| `02:FA3E` | `5B 80 01` | encoded | `01:805B` | `02:FA3D` | Issue the request with a word-sized Y. |
| `02:FA5F` | `86 8C 04` | encoded | `04:8C86` | `02:FA5E` | Run the setup helper before setting $C1 bit 2. |
| `02:FAA2` | `18 FD` | `02` | `02:FD18` | `02:FAA1` | Test $1F5F bit 3 again. |
| `02:FAC7` | `BF D4 04` | encoded | `04:D4BF` | `02:FAC6` | Direct JSL to $04D4BF. |
| `02:FAE0` | `DD FB` | `02` | `02:FBDD` | `02:FADF` | Generate the initial boundary lists. |
| `02:FB11` | `7B E9 00` | encoded | `00:E97B` | `02:FB10` | Start the cooperative text task with the message selector in A. |
| `02:FB19` | `DD FB` | `02` | `02:FBDD` | `02:FB18` | Rebuild boundary lists on every opening call including launch. |
| `00:E9A3` | `A3 81` | `00` | `00:81A3` | `00:E9A2` | Pass the $E624 entry to the scheduler. |
| `02:FB27` | `10 FD` | `02` | `02:FD10` | `02:FB26` | Test inverted bit 2 of $1F5F. |
| `02:FB60` | `10 FD` | `02` | `02:FD10` | `02:FB5F` | Direct JSR to $02FD10. |
| `02:FB9A` | `DD FB` | `02` | `02:FBDD` | `02:FB99` | Rebuild the lists when the number of changes was zero or two. |
| `02:FB9E` | `10 FD` | `02` | `02:FD10` | `02:FB9D` | Direct JSR to $02FD10. |
| `02:FBC0` | `D4 8C 04` | encoded | `04:8CD4` | `02:FBBF` | Invoke the counterpart to the setup helper. |
| `02:FBC4` | `10 FD` | `02` | `02:FD10` | `02:FBC3` | Resample the policy after the helper. |
| `02:FBDA` | `28 D9 02` | encoded | `02:D928` | `02:FBD9` | Transfer to the common direct release tail. |
| `02:FBEE` | `9E FC` | `02` | `02:FC9E` | `02:FBED` | Split long runs before writing the remainder. |
| `02:FC07` | `9E FC` | `02` | `02:FC9E` | `02:FC06` | Direct JSR to $02FC9E. |
| `02:FC2C` | `9E FC` | `02` | `02:FC9E` | `02:FC2B` | Direct JSR to $02FC9E. |
| `02:FC54` | `9E FC` | `02` | `02:FC9E` | `02:FC53` | The second list uses zero as the split-run companion. |
| `02:FC6B` | `9E FC` | `02` | `02:FC9E` | `02:FC6A` | Direct JSR to $02FC9E. |
| `02:FC8E` | `9E FC` | `02` | `02:FC9E` | `02:FC8D` | Direct JSR to $02FC9E. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DB07

Walk every nonempty small record

```asm
; Source    M   X   Instruction       Interpretation
80:DB07   8   8   REP #$20
80:DB09  16   8   LDA #$1818        ; The first direct page is $1818.
80:DB0C  16   8   TCD
80:DB0D  16   8   SEP #$30          ; The two table indices and each record field are bytes.
80:DB0F   8   8   LDA $00
80:DB11   8   8   BEQ $80:DB1E
80:DB13   8   8   LDA #$80
80:DB15   8   8   TRB $0E           ; Clear the previous request bit before calling the handler.
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Double ID $2A to $54 and read the bank-$80 word at $F57B.
80:DB1E   8   8   REP #$21
80:DB20  16   8   TDC
80:DB21  16   8   ADC #$0020
80:DB24  16   8   CMP #$1D18        ; Stop before $1D18 after forty records.
80:DB27  16   8   BCC $80:DB0C
80:DB29  16   8   SEP #$30
80:DB2B   8   8   RTS
```

### 80:DB2C

Alternate walk admits only negative activity bytes to the table

```asm
; Source    M   X   Instruction       Interpretation
80:DB2C   8   8   REP #$20
80:DB2E  16   8   LDA #$1818
80:DB31  16   8   TCD
80:DB32  16   8   SEP #$30
80:DB34   8   8   LDA $00
80:DB36   8   8   BEQ $80:DB4F
80:DB38   8   8   BPL $80:DB47      ; A newly allocated positive record takes the separate $DB47 branch.
80:DB3A   8   8   LDA #$80
80:DB3C   8   8   TRB $0E
80:DB3E   8   8   LDA $0A
80:DB40   8   8   ASL A
80:DB41   8   8   TAX
80:DB42   8   8   JSR ($F527,X)     ; This second dispatcher also reads $F527 plus twice the local ID.
80:DB45   8   8   BRA $80:DB4F      ; Skip the alternate handler after a table call.
```

### 80:DB47

Positive activity path

```asm
; Source    M   X   Instruction       Interpretation
80:DB47   8   8   LDA $0E
80:DB49   8   8   BPL $80:DB4F      ; Only an already set bit 7 at +$0E requests this call.
80:DB4B   8   8   JSL $02D636       ; Use the auxiliary path for flagged positive records.
```

### 80:DB4F

Advance the alternate scan

```asm
; Source    M   X   Instruction       Interpretation
80:DB4F   8   8   REP #$21
80:DB51  16   8   TDC
80:DB52  16   8   ADC #$0020        ; Add $20 to the current direct page after clearing carry.
80:DB55  16   8   CMP #$1D18
80:DB58  16   8   BCC $80:DB31      ; Continue while below $1D18.
80:DB5A  16   8   SEP #$30
80:DB5C   8   8   RTS
```

### 80:F677

Dialogue window bridge

```asm
; Source    M   X   Instruction       Interpretation
80:F677   8   8   JSL $02F9E3       ; Enter the bank-$02 window controller.
80:F67B   8   8   RTS               ; Return to the indirect caller in bank $80.
```

### 05:9E3F

Event caller consumes its delay and requests a window

```asm
; Source    M   X   Instruction       Interpretation
05:9E3F   8   8   DEC $39
05:9E41   8   8   BNE $05:9E50      ; Only a transition to zero issues the request.
05:9E43   8   8   LDA #$1F
05:9E45   8   8   STA $0008
05:9E48   8   8   JSL $02FCB1       ; Pass the message in A through the default geometry wrapper.
05:9E4C   8   8   LDA #$0A
05:9E4E   8   8   STA $3A           ; Select the next state regardless of slot availability.
05:9E50   8   8   RTL
```

### 05:A92D

Second default caller on the Doppler route

```asm
; Source    M   X   Instruction       Interpretation
05:A92D   8   8   LDA #$1B
05:A92F   8   8   STA $0008         ; The caller also places the same selector in scratch.
05:A932   8   8   JSL $02FCB1       ; Transfer the selector and default geometry to a new slot if available.
05:A936   8   8   BRA $05:A96C
```

### 05:A938

The next route state checks the shared sign bit

```asm
; Source    M   X   Instruction       Interpretation
05:A938   8   8   LDA $1F3F
05:A93B   8   8   BMI $05:A943      ; A set bit prevents the state write below.
05:A93D   8   8   LDA #$06
05:A93F   8   8   STA $3A           ; Advance the route when the shared busy bit clears.
```

### 00:964C

Alternate geometry wrapper

```asm
; Source    M   X   Instruction       Interpretation
00:964C   8   8   STA $0008         ; Preserve the supplied selector.
00:964F   8   8   LDA #$7F
00:9651   8   8   STA $0000         ; Write center ($7F,$C4) and half-extents ($80,$25).
00:9654   8   8   LDA #$C4
00:9656   8   8   STA $0002
00:9659   8   8   LDA #$80
00:965B   8   8   STA $0004
00:965E   8   8   LDA #$25
00:9660   8   8   STA $0006
00:9663   8   8   JSL $02FCC8       ; Enter the allocator directly with the alternate arguments.
00:9667   8   8   RTS
```

### 05:CA0E

Caller supplies default geometry independently

```asm
; Source    M   X   Instruction       Interpretation
05:CA0E   8   8   LDA #$80
05:CA10   8   8   STA $0000         ; The selector in $0008 is already the caller's responsibility.
05:CA13   8   8   LDA #$50
05:CA15   8   8   STA $0002
05:CA18   8   8   LDA #$58
05:CA1A   8   8   STA $0004
05:CA1D   8   8   LDA #$30
05:CA1F   8   8   STA $0006
05:CA22   8   8   JSL $02FCC8       ; Bypass the selector and dimension wrapper.
05:CA26   8   8   RTS
```

### 02:FCB1

Default message arguments

```asm
; Source    M   X   Instruction       Interpretation
02:FCB1   8   8   STA $0008         ; Save the selector before loading immediate geometry.
02:FCB4   8   8   LDA #$80
02:FCB6   8   8   STA $0000         ; Center at ($80,$50).
02:FCB9   8   8   LDA #$50
02:FCBB   8   8   STA $0002
02:FCBE   8   8   LDA #$58
02:FCC0   8   8   STA $0004         ; Set half-extents to ($58,$30).
02:FCC3   8   8   LDA #$30
02:FCC5   8   8   STA $0006
```

### 02:FCC8

Request an effect record

```asm
; Source    M   X   Instruction       Interpretation
02:FCC8   8   8   JSL $02D859       ; Scan the $20-byte pool and return with a wide X.
```

### 02:D859

Probe the first word of each candidate

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8   8   REP #$30
02:D85B  16  16   LDX #$1818
02:D85E  16  16   LDA $0000,X       ; A zero occupancy word includes both activity and phase bytes.
02:D861  16  16   BEQ $02:D8C1      ; Return the address in X and set Z on success.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; The upper bound is exclusive.
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; A byte value of one clears Z on failure.
02:D872   8  16   RTL
```

### 02:D8C1

Allocation success

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP sets M and Z together, retaining a 16-bit index.
02:D8C3   8  16   RTL
```

### 02:FCCC

Publish a record only on successful allocation

```asm
; Source    M   X   Instruction       Interpretation
02:FCCC   8  16   BNE $02:FD08      ; Exhaustion jumps to the unconditional flag cleanup.
02:FCCE   8  16   INC $0000,X       ; Increment the low byte of the free word to one.
02:FCD1   8  16   LDA #$2A
02:FCD3   8  16   STA $000A,X       ; Assign the small-pool ID $2A.
02:FCD6   8  16   INC $1F4F         ; Acquire the scene count before the first resource wait.
02:FCD9   8  16   LDA $00C1
02:FCDC   8  16   STA $7FCD4B       ; Save the old $C1 state in bank $7F.
02:FCE0   8  16   LDA #$04
02:FCE2   8  16   TRB $00C1
02:FCE5   8  16   LDA #$80
02:FCE7   8  16   TSB $1F3F         ; Set bit 7 of the message status before copying arguments.
02:FCEA   8  16   LDA $0000
02:FCED   8  16   STA $0004,X       ; Store center X and Y at adjacent offsets.
02:FCF0   8  16   LDA $0002
02:FCF3   8  16   STA $0005,X
02:FCF6   8  16   LDA $0004
02:FCF9   8  16   STA $0007,X       ; Store target width and height after the selector byte.
02:FCFC   8  16   LDA $0006
02:FCFF   8  16   STA $0008,X
02:FD02   8  16   LDA $0008
02:FD05   8  16   STA $0006,X       ; Copy the selector into +$06.
```

### 02:FD08

Shared allocation return

```asm
; Source    M   X   Instruction       Interpretation
02:FD08   8  16   SEP #$10          ; Restore 8-bit indices even on exhaustion.
02:FD0A   8   8   LDA #$01
02:FD0C   8   8   TRB $1F3F         ; Clear bit 0 on either outcome. Failure does not set bit 7.
02:FD0F   8   8   RTL
```

### 02:F9E3

Select setup or window lifetime

```asm
; Source    M   X   Instruction       Interpretation
02:F9E3   8   8   LDX $01
02:F9E5   8   8   BEQ $02:F9EA      ; A zero phase indexes the resource setup table.
02:F9E7   8   8   JMP $FAE3         ; Any nonzero phase selects the lifetime table.
```

### 02:F9EA

Setup dispatch

```asm
; Source    M   X   Instruction       Interpretation
02:F9EA   8   8   LDX $02
02:F9EC   8   8   JMP ($F9EF,X)     ; Use +$02 as an even byte offset from $F9EF.
```

### 02:F9F5

Wait for the first empty resource queue

```asm
; Source    M   X   Instruction       Interpretation
02:F9F5   8   8   LDA $1F38
02:F9F8   8   8   BNE $02:FA0C      ; Retry without advancing while the queue is busy.
02:F9FA   8   8   LDA #$02
02:F9FC   8   8   STA $02           ; Advance before issuing the transfer.
02:F9FE   8   8   LDY #$0E
02:FA00   8   8   JSL $00872F       ; Submit the setup request through the shared queue wrapper.
02:FA04   8   8   JSR $FD18         ; Test the continuation flag.
02:FA07   8   8   BNE $02:FA0C
02:FA09   8   8   STZ $00C8         ; Only the fresh path clears $00C8.
02:FA0C   8   8   RTL
```

### 02:FA0D

Wait again and save the prior working range

```asm
; Source    M   X   Instruction       Interpretation
02:FA0D   8   8   LDA $1F38
02:FA10   8   8   BNE $02:FA2D      ; The first request must drain before proceeding.
02:FA12   8   8   LDA #$04
02:FA14   8   8   STA $02           ; The next service enters setup offset four.
02:FA16   8   8   LDA #$04
02:FA18   8   8   TSB $00A3
02:FA1B   8   8   REP #$30
02:FA1D  16  16   PHB
02:FA1E  16  16   LDX #$0300
02:FA21  16  16   LDY #$BC00
02:FA24  16  16   LDA #$001F
02:FA27  16  16   MVN $00,$7F       ; Copy 32 bytes from $00:0300 to $7F:BC00. The count register is one less than the length.
02:FA2A  16  16   PLB               ; Restore the data bank and return in byte mode.
02:FA2B  16  16   SEP #$30
02:FA2D   8   8   RTL
```

### 02:FA2E

Start lifetime phase and select setup policy

```asm
; Source    M   X   Instruction       Interpretation
02:FA2E   8   8   INC $01           ; Phase becomes one and its table offset starts at zero.
02:FA30   8   8   STZ $02
02:FA32   8   8   LDA $1F3F
02:FA35   8   8   LSR A
02:FA36   8   8   BCS $02:FA45      ; Carry selects the alternate initialization when bit 0 is set.
02:FA38   8   8   REP #$10
02:FA3A   8  16   LDY #$011C
02:FA3D   8  16   JSL $01805B       ; Issue the request with a word-sized Y.
02:FA41   8  16   SEP #$10
02:FA43   8   8   BRA $02:FA59      ; Rejoin the common control writes.
```

### 02:FA45

Alternate initialization

```asm
; Source    M   X   Instruction       Interpretation
02:FA45   8   8   REP #$20
02:FA47  16   8   LDX #$06          ; Descending even indices issue four word stores.
02:FA49  16   8   LDA $0CACA0,X
02:FA4D  16   8   STA $0300,X
02:FA50  16   8   DEX
02:FA51  16   8   DEX
02:FA52  16   8   BPL $02:FA49
02:FA54  16   8   SEP #$20
02:FA56   8   8   INC $00A1         ; Signal that the working range changed.
```

### 02:FA59

Set up window control and test continuation

```asm
; Source    M   X   Instruction       Interpretation
02:FA59   8   8   LDA #$01
02:FA5B   8   8   STA $2105
02:FA5E   8   8   JSL $048C86       ; Run the setup helper before setting $C1 bit 2.
02:FA62   8   8   LDA #$04
02:FA64   8   8   TSB $00C1
02:FA67   8   8   LDA #$22
02:FA69   8   8   STA $00C5
02:FA6C   8   8   STZ $00C6
02:FA6F   8   8   LDA #$02
02:FA71   8   8   STA $00C8
02:FA74   8   8   STZ $212A         ; Clear both window logic registers and their mirrors.
02:FA77   8   8   STZ $1FAB
02:FA7A   8   8   STZ $212B
02:FA7D   8   8   STZ $1FAC
02:FA80   8   8   LDA #$13
02:FA82   8   8   STA $212E
02:FA85   8   8   STA $1FA9         ; Save a mirror of the main-screen enable value.
02:FA88   8   8   LDA #$80
02:FA8A   8   8   STA $00C9
02:FA8D   8   8   LDA #$A0
02:FA8F   8   8   STA $00CA
02:FA92   8   8   LDA #$3F
02:FA94   8   8   STA $00CB
02:FA97   8   8   LDA #$5F
02:FA99   8   8   STA $00CC
02:FA9C   8   8   LDA #$9F
02:FA9E   8   8   STA $00CD
02:FAA1   8   8   JSR $FD18         ; Test $1F5F bit 3 again.
02:FAA4   8   8   BNE $02:FAB0
02:FAA6   8   8   LDA #$FF
02:FAA8   8   8   STA $2126
02:FAAB   8   8   STZ $2127
02:FAAE   8   8   BRA $02:FABA      ; The fresh path skips copying the targets.
```

### 02:FAB0

Continue with both extents already at target

```asm
; Source    M   X   Instruction       Interpretation
02:FAB0   8   8   LDA $07
02:FAB2   8   8   STA $1A           ; Seed width from +$07.
02:FAB4   8   8   LDA $08
02:FAB6   8   8   STA $1B           ; Seed height from +$08, avoiding an opening delay.
02:FAB8   8   8   BRA $02:FABE
```

### 02:FABA

Initialize a fresh window

```asm
; Source    M   X   Instruction       Interpretation
02:FABA   8   8   STZ $1A           ; Clear both current extents.
02:FABC   8   8   STZ $1B
```

### 02:FABE

Prepare the shared control records

```asm
; Source    M   X   Instruction       Interpretation
02:FABE   8   8   LDA $1FAE
02:FAC1   8   8   ORA $1FB5
02:FAC4   8   8   BEQ $02:FACA      ; Call the auxiliary helper only when at least one gate is nonzero.
02:FAC6   8   8   JSL $04D4BF
02:FACA   8   8   INC $1F45         ; Increment a second count after setup.
02:FACD   8   8   PHB
02:FACE   8   8   REP #$30
02:FAD0  16  16   LDX #$DAD8
02:FAD3  16  16   LDY #$08D1
02:FAD6  16  16   LDA #$000D
02:FAD9  16  16   MVN $06,$00       ; Install a 14-byte control block at $00:08D1 while preserving DB.
02:FADC  16  16   SEP #$30
02:FADE   8   8   PLB
02:FADF   8   8   JSR $FBDD         ; Generate the initial boundary lists.
02:FAE2   8   8   RTL
```

### 02:FAE3

Active dispatch

```asm
; Source    M   X   Instruction       Interpretation
02:FAE3   8   8   LDX $02
02:FAE5   8   8   JMP ($FAE8,X)     ; +$02 selects one of four even offsets from $FAE8.
```

### 02:FAF0

Increase only incomplete dimensions and start the task once stable

```asm
; Source    M   X   Instruction       Interpretation
02:FAF0   8   8   STZ $0000         ; Reset the count of changes on this service.
02:FAF3   8   8   LDA $07
02:FAF5   8   8   CMP $1A
02:FAF7   8   8   BEQ $02:FAFE
02:FAF9   8   8   INC $0000
02:FAFC   8   8   INC $1A           ; Increment the width once if unequal.
02:FAFE   8   8   LDA $08
02:FB00   8   8   CMP $1B
02:FB02   8   8   BEQ $02:FB09
02:FB04   8   8   INC $0000
02:FB07   8   8   INC $1B           ; Increment the height independently.
02:FB09   8   8   LDA $0000
02:FB0C   8   8   BNE $02:FB18      ; The final increment still counts as a change. Launch is on the following call.
02:FB0E   8   8   LDA $06
02:FB10   8   8   JSL $00E97B       ; Start the cooperative text task with the message selector in A.
02:FB14   8   8   LDA #$02
02:FB16   8   8   STA $02           ; Switch to polling.
02:FB18   8   8   JSR $FBDD         ; Rebuild boundary lists on every opening call including launch.
02:FB1B   8   8   RTL
```

### 00:E97B

Initialize the message task

```asm
; Source    M   X   Instruction       Interpretation
00:E97B   8   8   PHX
00:E97C   8   8   PHY
00:E97D   8   8   PHP
00:E97E   8   8   PHD
00:E97F   8   8   SEP #$30
00:E981   8   8   STA $1F46         ; Save the selector in task state.
00:E984   8   8   STZ $1F49
00:E987   8   8   STZ $1F4B
00:E98A   8   8   LDA #$01
00:E98C   8   8   STA $1F47
00:E98F   8   8   LDA #$02
00:E991   8   8   STA $1F48
00:E994   8   8   REP #$20
00:E996  16   8   LDA #$0000
00:E999  16   8   TCD               ; Switch to page zero after preserving the caller's direct page.
00:E99A  16   8   LDX #$30
00:E99C  16   8   STX $0060         ; Set the task status to $30.
00:E99F  16   8   LDA #$E624
00:E9A2  16   8   JSR $81A3         ; Pass the $E624 entry to the scheduler.
00:E9A5  16   8   PLD
00:E9A6  16   8   PLP               ; Restore status. The remaining epilogue is outside this span.
```

### 02:FB1C

Poll the task status

```asm
; Source    M   X   Instruction       Interpretation
02:FB1C   8   8   LDA $0060
02:FB1F   8   8   BNE $02:FB25      ; Remain at offset two until the status becomes zero.
02:FB21   8   8   LDA #$04
02:FB23   8   8   STA $02           ; Select closing without decrementing either extent on this call.
02:FB25   8   8   RTL
```

### 02:FB26

Count dimensions changed during close

```asm
; Source    M   X   Instruction       Interpretation
02:FB26   8   8   JSR $FD10         ; Test inverted bit 2 of $1F5F.
02:FB29   8   8   BEQ $02:FB47      ; Original bit set bypasses the shrink loop.
02:FB2B   8   8   STZ $0000
02:FB2E   8   8   LDA $1A
02:FB30   8   8   BEQ $02:FB37
02:FB32   8   8   INC $0000
02:FB35   8   8   DEC $1A           ; Reduce a nonzero width by one and count the change.
02:FB37   8   8   LDA $1B
02:FB39   8   8   BEQ $02:FB40
02:FB3B   8   8   INC $0000
02:FB3E   8   8   DEC $1B           ; Repeat independently for height.
02:FB40   8   8   LDA $0000
02:FB43   8   8   CMP #$01          ; Exactly one changed extent selects the release gate. Zero and two rebuild the lists instead.
02:FB45   8   8   BNE $02:FB99      ; Both rejected counts reach the same helper.
```

### 02:FB47

Release the sign bit and conditionally release the counts

```asm
; Source    M   X   Instruction       Interpretation
02:FB47   8   8   LDA $1F38
02:FB4A   8   8   BNE $02:FB9C      ; Busy resources defer exit while retaining offset four.
02:FB4C   8   8   LDA #$06
02:FB4E   8   8   STA $02           ; Select offset six for cleanup on the next dispatch.
02:FB50   8   8   LDA #$80
02:FB52   8   8   TRB $1F3F         ; Clear the status sign before record release.
02:FB55   8   8   LDA #$09
02:FB57   8   8   STA $2105
02:FB5A   8   8   LDA #$04
02:FB5C   8   8   TSB $00A3
02:FB5F   8   8   JSR $FD10
02:FB62   8   8   BEQ $02:FB92      ; A continuation branches directly to both decrements.
02:FB64   8   8   STZ $2123
02:FB67   8   8   STZ $00C5
02:FB6A   8   8   STZ $00C9
02:FB6D   8   8   STZ $00CA
02:FB70   8   8   LDA #$E0
02:FB72   8   8   STA $2132
02:FB75   8   8   LDA #$20
02:FB77   8   8   STA $00CB
02:FB7A   8   8   LDA #$40
02:FB7C   8   8   STA $00CC
02:FB7F   8   8   LDA #$80
02:FB81   8   8   STA $00CD
02:FB84   8   8   STZ $08D1         ; Disable two control records on the ordinary path.
02:FB87   8   8   STZ $08D8
02:FB8A   8   8   LDA $1FAE
02:FB8D   8   8   ORA $1FB5
02:FB90   8   8   BEQ $02:FB98      ; Two zero gates skip both local decrements.
02:FB92   8   8   DEC $1F4F         ; Release the count acquired on allocation.
02:FB95   8   8   DEC $1F45         ; Release the count acquired during setup.
02:FB98   8   8   RTL
```

### 02:FB99

Refresh or simply yield

```asm
; Source    M   X   Instruction       Interpretation
02:FB99   8   8   JSR $FBDD         ; Rebuild the lists when the number of changes was zero or two.
02:FB9C   8   8   RTL               ; Queue deferral jumps directly here without rebuilding.
```

### 02:FB9D

Restore prior state unless retaining the window

```asm
; Source    M   X   Instruction       Interpretation
02:FB9D   8   8   JSR $FD10
02:FBA0   8   8   BEQ $02:FBC3      ; Bit 2 set bypasses the working-range restoration.
02:FBA2   8   8   LDA #$04
02:FBA4   8   8   TRB $00C1
02:FBA7   8   8   STZ $1F2C
02:FBAA   8   8   REP #$30
02:FBAC  16  16   PHB
02:FBAD  16  16   LDX #$BC00
02:FBB0  16  16   LDY #$0300
02:FBB3  16  16   LDA #$001F
02:FBB6  16  16   MVN $7F,$00       ; Restore the saved 32 bytes from $7F:BC00 to $00:0300.
02:FBB9  16  16   PLB
02:FBBA  16  16   SEP #$30
02:FBBC   8   8   INC $00A1
02:FBBF   8   8   JSL $048CD4       ; Invoke the counterpart to the setup helper.
02:FBC3   8   8   JSR $FD10         ; Resample the policy after the helper.
02:FBC6   8   8   BEQ $02:FBD4
02:FBC8   8   8   LDA #$04
02:FBCA   8   8   TRB $00C1
02:FBCD   8   8   LDA #$0C
02:FBCF   8   8   TRB $1F5F         ; Ordinary cleanup clears both bits 2 and 3.
02:FBD2   8   8   BRA $02:FBD9      ; Skip the continuation latch.
```

### 02:FBD4

Preserve the open shape for a successor

```asm
; Source    M   X   Instruction       Interpretation
02:FBD4   8   8   LDA #$08
02:FBD6   8   8   TSB $1F5F         ; Set bit 3, which the next setup tests.
```

### 02:FBD9

Release the current small record

```asm
; Source    M   X   Instruction       Interpretation
02:FBD9   8   8   JML $02D928       ; Transfer to the common direct release tail.
```

### 02:D928

Clear the reusable header

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20
02:D92A  16   8   STZ $00           ; Clear +$00 and +$01 together.
02:D92C  16   8   STZ $02           ; Reset the next dispatch offset and its adjacent byte.
02:D92E  16   8   STZ $0E           ; Also clear the word at +$0E, leaving old geometry untouched.
02:D930  16   8   SEP #$20
02:D932   8   8   RTL
```

### 02:FD10

Inverted continuation request

```asm
; Source    M   X   Instruction       Interpretation
02:FD10   8   8   LDA $1F5F
02:FD13   8   8   EOR #$04          ; Invert only bit 2 in A without writing back.
02:FD15   8   8   BIT #$04          ; Z is set when the original bit was one.
02:FD17   8   8   RTS
```

### 02:FD18

Retained-window test

```asm
; Source    M   X   Instruction       Interpretation
02:FD18   8   8   LDA $1F5F
02:FD1B   8   8   BIT #$08          ; Z is clear when a prior cleanup set bit 3.
02:FD1D   8   8   RTS
```

### 02:FBDD

Build the first list of run length and boundary pairs

```asm
; Source    M   X   Instruction       Interpretation
02:FBDD   8   8   LDX #$00
02:FBDF   8   8   LDA $05
02:FBE1   8   8   SEC
02:FBE2   8   8   SBC $1B           ; The top run is center Y minus the current half-height.
02:FBE4   8   8   CMP #$80
02:FBE6   8   8   BCC $02:FBF0
02:FBE8   8   8   LDY #$FF
02:FBEA   8   8   STY $0000
02:FBED   8   8   JSR $FC9E         ; Split long runs before writing the remainder.
02:FBF0   8   8   STA $0952,X
02:FBF3   8   8   LDA #$FF
02:FBF5   8   8   STA $0953,X
02:FBF8   8   8   INX
02:FBF9   8   8   INX
02:FBFA   8   8   LDA $1B
02:FBFC   8   8   ASL A             ; The middle run covers twice the half-height.
02:FBFD   8   8   CMP #$80
02:FBFF   8   8   BCC $02:FC09
02:FC01   8   8   LDY #$FF
02:FC03   8   8   STY $0000
02:FC06   8   8   JSR $FC9E
02:FC09   8   8   STA $0952,X
02:FC0C   8   8   LDA $04
02:FC0E   8   8   SEC
02:FC0F   8   8   SBC $1A           ; Compute the left coordinate from center X minus half-width.
02:FC11   8   8   BPL $02:FC15
02:FC13   8   8   LDA #$00          ; A negative byte result selects zero.
02:FC15   8   8   STA $0953,X
02:FC18   8   8   INX
02:FC19   8   8   INX
02:FC1A   8   8   LDA #$E0
02:FC1C   8   8   SEC
02:FC1D   8   8   SBC $05
02:FC1F   8   8   SEC
02:FC20   8   8   SBC $1B           ; The final run is $E0 minus center Y minus half-height.
02:FC22   8   8   CMP #$80
02:FC24   8   8   BCC $02:FC2E
02:FC26   8   8   LDY #$FF
02:FC28   8   8   STY $0000
02:FC2B   8   8   JSR $FC9E
02:FC2E   8   8   STA $0952,X
02:FC31   8   8   LDA #$FF
02:FC33   8   8   STA $0953,X
02:FC36   8   8   INX
02:FC37   8   8   INX
02:FC38   8   8   STZ $0952,X       ; Terminate the first list with a zero count.
02:FC3B   8   8   INX
02:FC3C   8   8   REP #$21
02:FC3E  16   8   TXA
02:FC3F  16   8   ADC #$0902
02:FC42  16   8   STA $08DB         ; Store $0902 plus the next byte index. The actual writes use $0952 plus X.
02:FC45  16   8   SEP #$20
```

### 02:FC47

Append the second boundary list

```asm
; Source    M   X   Instruction       Interpretation
02:FC47   8   8   LDA $05
02:FC49   8   8   SEC
02:FC4A   8   8   SBC $1B
02:FC4C   8   8   CMP #$80
02:FC4E   8   8   BCC $02:FC56
02:FC50   8   8   STZ $0000
02:FC53   8   8   JSR $FC9E         ; The second list uses zero as the split-run companion.
02:FC56   8   8   STA $0952,X
02:FC59   8   8   LDA #$00
02:FC5B   8   8   STA $0953,X
02:FC5E   8   8   INX
02:FC5F   8   8   INX
02:FC60   8   8   LDA $1B
02:FC62   8   8   ASL A             ; The middle run repeats the doubled half-height.
02:FC63   8   8   CMP #$80
02:FC65   8   8   BCC $02:FC6D
02:FC67   8   8   STZ $0000
02:FC6A   8   8   JSR $FC9E
02:FC6D   8   8   STA $0952,X
02:FC70   8   8   LDA $04
02:FC72   8   8   CLC
02:FC73   8   8   ADC $1A           ; Add the half-width to center X in byte mode.
02:FC75   8   8   BMI $02:FC79      ; Keep a negative byte sum. Otherwise substitute $FF.
02:FC77   8   8   LDA #$FF
02:FC79   8   8   STA $0953,X
02:FC7C   8   8   INX
02:FC7D   8   8   INX
02:FC7E   8   8   LDA #$E0
02:FC80   8   8   SEC
02:FC81   8   8   SBC $05
02:FC83   8   8   SEC
02:FC84   8   8   SBC $1B
02:FC86   8   8   CMP #$80
02:FC88   8   8   BCC $02:FC90
02:FC8A   8   8   STZ $0000
02:FC8D   8   8   JSR $FC9E
02:FC90   8   8   STA $0952,X
02:FC93   8   8   LDA #$00
02:FC95   8   8   STA $0953,X
02:FC98   8   8   INX
02:FC99   8   8   INX
02:FC9A   8   8   STZ $0952,X       ; End the second list with a zero byte.
02:FC9D   8   8   RTS
```

### 02:FC9E

Split a long count into a pair and a remainder

```asm
; Source    M   X   Instruction       Interpretation
02:FC9E   8   8   PHA
02:FC9F   8   8   LDA #$7F
02:FCA1   8   8   STA $0952,X       ; Emit a $7F segment followed by the supplied scratch byte.
02:FCA4   8   8   LDA $0000
02:FCA7   8   8   STA $0953,X
02:FCAA   8   8   INX               ; Advance X by two.
02:FCAB   8   8   INX
02:FCAC   8   8   PLA
02:FCAD   8   8   SEC
02:FCAE   8   8   SBC #$7F          ; Return the original count minus $7F.
02:FCB0   8   8   RTS
```

## Sources

- `docs/parity/armor-capsules.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `docs/parity/native-code/x3/x3-event-20.md`
- `docs/parity/native-code/x3/x3-doppler-route.md`

## Open questions

- The message interpreter and resource contents are outside this controller review. The byte in $0060 gates progress, so the duration of text display is not established.
- The low two extent bytes are independent counters. Equal target extents with bit 2 of $1F5F clear would move in step from two changes directly to zero and miss the exit test. A queue blocked through the last single change can also leave no changes. The reviewed callers do not establish either situation in normal play.
- A clear $1FAE | $1FB5 and clear $1F5F bit 2 bypass the local counter decrements at $02:FB90. Counter ownership after that branch and the caller of the alternate geometry at $00:964C need a wider trace.
- Only control flow, task state and transfer boundaries were checked. The visual result, frame timing and hardware scheduling were not tested.
