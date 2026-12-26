# X1 — Boomer Kuwanger dash effect $34, owner linkage and alternating offsets

Effect $34 has no direct type 1 placements. Its producer is Boomer Kuwanger, type 3 $05. Two package and ROM parent records have parameter zero and flags four. Stage $07 index 81 at $859A0E has (1920,40). Stage $09 index 93 at $859FAC has (4224,296). The dash attempts one small slot on the wind-up end marker, advancing to travel even on failure. A successful request supplies the boss pointer. One trail slot alternates between two distances. The first three callbacks skip the lifetime check. From count four the effect samples current X, applies 16 pixels behind the original facing on even counts or 32 on odd counts and copies the current owner +$17. Only then does it test the owner gate. Y and the sign are sampled at initialization. A grab, an accepted hit or travel termination can clear the gate, including a grab or hit in the allocation update. Ordinary scheduler order permits the first effect callback after the boss on that same update.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Effect slot at $1928 plus $20 times index | +$00 | 1 | Active when nonzero for the first scan. The alternate scan dispatches only negative activity bytes. | `80:D363`, `80:D365`, `80:D388`, `80:D38A`, `80:D38C` |
| Effect slot at $1928 plus $20 times index | +$0A | 1 | Local selector doubled for both $80F3CF dispatch sites. | `80:D36B`, `80:D36D`, `80:D392`, `80:D394` |
| Effect $34 slot at $1928 plus $20 times index | +$01 | 1 | Initialization latch. A zero byte reaches the setup that increments it to one. | `87:F3C4`, `87:F3C6`, `87:F3C8` |
| Effect $34 slot at $1928 plus $20 times index | +$05 | 2 | Integer X from the current owner plus a parity-dependent displacement. No X assignment in the first three updates. | `87:F411`, `87:F414` |
| Effect $34 slot at $1928 plus $20 times index | +$08 | 2 | Integer Y copied from owner +$08 on initialization only. | `87:F3F8`, `87:F3FB` |
| Effect $34 slot at $1928 plus $20 times index | +$0B | 1 | Modulo-256 update counter. Values below four skip both the coordinate update and the owner lifetime test. | `87:F3DD`, `87:F3FF`, `87:F401`, `87:F403`, `87:F405`, `87:F408` |
| Effect $34 slot at $1928 plus $20 times index | +$0C | 2 | Pointer to the owner direct page, loaded before each latch test. | `87:8D8C`, `87:F3C2`, `87:F3E3`, `87:F3F8`, `87:F411`, `87:F418`, `87:F41D` |
| Effect $34 slot at $1928 plus $20 times index | +$11 | 1 | Attribute byte initialized with $7F8369 plus two OR owner bit $40. | `87:F3D0`, `87:F3D7`, `87:F3E8` |
| Effect $34 slot at $1928 plus $20 times index | +$12 | 1 | Value two used by the in-range visibility dispatch. | `87:F3DB`, `87:F422` |
| Effect $34 slot at $1928 plus $20 times index | +$16 | 1 | Group selector $75. | `87:F3E1` |
| Effect $34 slot at $1928 plus $20 times index | +$17 | 1 | Current owner attribute sampled on each eligible update. | `87:F418`, `87:F41B` |
| Effect $34 slot at $1928 plus $20 times index | +$18 | 1 | Initial shared attribute from $7F8269. | `87:F3CA`, `87:F3CE` |
| Effect $34 slot at $1928 plus $20 times index | +$1A | 2 | Signed offset in integer pixels. Clear owner bit six yields +16, set yields -16. Odd counts double the offset for that update only. | `87:F3E6`, `87:F3F1`, `87:F3F6`, `87:F40B`, `87:F40F` |
| Boomer Kuwanger type 3 $05 slot | +$03 | 1 | Even dash substate. Four is selected before allocation and six when movement ends. | `87:8CFC`, `87:8D77`, `87:8DAA`, `87:9124` |
| Boomer Kuwanger type 3 $05 slot | +$05 | 2 | Current integer X added afresh each eligible effect update. | `87:8D96`, `87:F411` |
| Boomer Kuwanger type 3 $05 slot | +$08 | 2 | Owner Y sampled at initial effect dispatch only. | `87:F3F8`, `87:F3FB` |
| Boomer Kuwanger type 3 $05 slot | +$11 | 1 | Facing bit six used for the sign of the stored offset at initialization. | `87:F3E3`, `87:F3E6`, `87:F3E8`, `87:F3F1` |
| Boomer Kuwanger type 3 $05 slot | +$17 | 1 | Owner byte copied after each eligible X write. | `87:F418`, `87:F41B` |
| Boomer Kuwanger type 3 $05 slot | +$2B | 1 | Mask three ends travel on horizontal contact before the distance-derived counter can decrement. | `87:8D9A`, `87:8D9E`, `87:8DA0`, `87:8DA2` |
| Boomer Kuwanger type 3 $05 slot | +$31 | 1 | Movement count incremented once per travel update. | `87:8D94`, `87:8D17`, `87:8DD1` |
| Boomer Kuwanger type 3 $05 slot | +$34 | 1 | Remaining dash travel, reused for recovery countdown 20. | `87:8DA4`, `87:8DAE`, `87:8D3E`, `87:8D5F`, `87:8DC2` |
| Boomer Kuwanger type 3 $05 slot | +$36 | 1 | Nonzero gate for the linked effect. Success increments it. Travel termination and the grab override clear it. | `87:8D87`, `87:8DB5`, `87:9126`, `87:F41D`, `87:F420`, `87:8C73`, `87:8C0C` |
| Boomer Kuwanger type 3 $05 slot | +$02 | 1 | Action offset. Zero selects dash, six grab and eight recoil. A grab or recoil can cancel the active trail. | `87:8C1E`, `87:8C20`, `87:8C62`, `87:9122` |
| Boomer Kuwanger type 3 $05 slot | +$1A | 2 | Signed 8.8 dash speed, +$0400 right or -$0400 left. Unlike this owner field the effect +$1A is a signed integer displacement. | `87:8D27`, `87:8D2C`, `87:8D96` |
| Boomer Kuwanger type 3 $05 slot | +$35 | 1 | Horn-away state changes sequence selection and blocks the grab override. | `87:8C29`, `87:8DC8`, `87:90B1`, `87:9131` |
| Boomer Kuwanger type 3 $05 slot | +$3D | 1 | Hit immunity checked after the current action. A new reaction clears the trail gate before decrementing immunity. | `87:8C3B`, `87:8C54`, `87:8C5A`, `87:8C73`, `87:8CA0` |
| Data bank $86 | $C5A3 | 16 | Action offsets for fewer than nine actual movement updates. The first eight entries select throw, next six warp and last two dash. | `87:8DCE`, `87:8DD1`, `87:8DD5`, `87:8DD7` |
| Data bank $86 | $C5B3 | 16 | Longer travel uses four throw entries, six warp and six dash. | `87:8DCE`, `87:8DD1`, `87:8DD5`, `87:8DDC` |
| Low WRAM | $1F17 | 1 | Effect pass selector. A nonzero value bypasses positive activity one, so counting is by child dispatches rather than elapsed display frames. | `80:D293`, `80:D296`, `80:D298`, `80:D29D`, `80:D38C` |
| Data bank $86 | $C597 | 12 | Selector table used by the sequence helper. Starting dash selector one reads $0D in the normal group. Recovery selector zero reads zero. A nonzero +$35 adds seven before lookup. | `87:8D1B`, `87:8DB2`, `87:90B1`, `87:90B6`, `87:90B9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F550` | `C0 F3 87` | encoded | `87:F3C0` | `80:F54F` | Long address for effect $34. |
| `80:F437` | `4F F5` | `80` | `80:F54F` | `80:D36F` | The first effect scan doubles ID $34 to reach this $80F3CF word. |
| `80:D299` | `80 D3` | `80` | `80:D380` | `80:D298` | Alternate pass. |
| `80:D29E` | `5B D3` | `80` | `80:D35B` | `80:D29D` | Normal pass. |
| `87:F423` | `B4 80 82` | encoded | `82:80B4` | `87:F422` | Visibility handoff for an enabled child. |
| `87:F427` | `98 83 82` | encoded | `82:8398` | `87:F426` | Slot release when the owner clears +$36. |
| `80:F8FD` | `E0 F9` | `80` | `80:F9E0` | `80:D55A` | Type 3 $05 selects the Boomer Kuwanger veneer. |
| `80:F9E1` | `7E 8A 87` | encoded | `87:8A7E` | `80:F9E0` | Boss controller. |
| `87:8A83` | `8B 8A` | `87` | `87:8A8B` | `87:8A80` | Offset 0 selects initial admission. |
| `87:8A85` | `D2 8A` | `87` | `87:8AD2` | `87:8A80` | Offset 2 selects introduction. |
| `87:8A87` | `1A 8C` | `87` | `87:8C1A` | `87:8A80` | Offset 4 selects combat. |
| `87:8A89` | `7E 90` | `87` | `87:907E` | `87:8A80` | Offset 6 selects terminal handling. |
| `87:8D01` | `09 8D` | `87` | `87:8D09` | `87:8CFE` | Offset 0 selects dash setup. |
| `87:8D03` | `6D 8D` | `87` | `87:8D6D` | `87:8CFE` | Offset 2 selects sequence wait and effect allocation. |
| `87:8D05` | `94 8D` | `87` | `87:8D94` | `87:8CFE` | Offset 4 selects horizontal travel. |
| `87:8D07` | `BA 8D` | `87` | `87:8DBA` | `87:8CFE` | Offset 6 selects recovery. |
| `87:8D6E` | `EA 8E 84` | encoded | `84:8EEA` | `87:8D6D` | Parent sequence advance. |
| `87:8D7A` | `D3 82 82` | encoded | `82:82D3` | `87:8D79` | Small effect allocator. |
| `87:8D92` | `13 91` | `87` | `87:9113` | `87:8D91` | Check for grab after the marker decision. |
| `87:8D97` | `3E 82 82` | encoded | `82:823E` | `87:8D96` | Owner X-only integration. |
| `87:8D9B` | `BE 91 84` | encoded | `84:91BE` | `87:8D9A` | Terrain contact resolution. |
| `87:8DB3` | `B1 90` | `87` | `87:90B1` | `87:8DB2` | Select recovery sequence. |
| `87:8DB8` | `13 91` | `87` | `87:9113` | `87:8DB7` | Check for grab after movement. |
| `87:911C` | `31 91` | `87` | `87:9131` | `87:911B` | Shared eligibility test. |
| `87:8CF2` | `FC 8C` | `87` | `87:8CFC` | `87:8C20` | Offset 0 selects dash. |
| `87:8CF4` | `E6 8D` | `87` | `87:8DE6` | `87:8C20` | Offset 2 selects throw. |
| `87:8CF6` | `5A 8E` | `87` | `87:8E5A` | `87:8C20` | Offset 4 selects warp. |
| `87:8CF8` | `46 8F` | `87` | `87:8F46` | `87:8C20` | Offset 6 selects grab. |
| `87:8CFA` | `F4 8F` | `87` | `87:8FF4` | `87:8C20` | Offset 8 selects recoil. |
| `87:8D0A` | `9B AC 84` | encoded | `84:AC9B` | `87:8D09` | Resolve facing from the player X comparison. |
| `87:8D1C` | `B1 90` | `87` | `87:90B1` | `87:8D1B` | Select the starting sequence. |
| `87:8DE4` | `13 91` | `87` | `87:9113` | `87:8DE3` | Grab test during recovery. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Ordinary type 3 pass precedes the effect pass. |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Type 3 record wrapper. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F54F

Cross the bank boundary using the full three-byte address.

```asm
; Source    M   X   Instruction       Interpretation
80:F54F   8   8   JSL $87F3C0       ; Enter $87F3C0 with D on the effect record and short A and indexes.
80:F553   8   8   RTS
```

### 80:D35B

Scan 31 effect slots in ascending address order.

```asm
; Source    M   X   Instruction       Interpretation
80:D35B   8   8   REP #$20
80:D35D  16   8   LDA #$1928        ; Begin at $1928.
80:D360  16   8   TCD               ; Make this direct page the active record.
80:D361  16   8   SEP #$30          ; Normalize the callback to M8 X8.
80:D363   8   8   LDA $00
80:D365   8   8   BEQ $80:D372      ; Skip activity zero.
80:D367   8   8   LDA #$80
80:D369   8   8   TRB $0E           ; Clear the high bit of +$0E.
80:D36B   8   8   LDA $0A           ; Read the local selector.
80:D36D   8   8   ASL A             ; Double it for the word table.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Read the callback in program bank $80.
80:D372   8   8   REP #$21          ; The first three callbacks return with X16. This stride code reads no index and the next iteration forces M8 X8.
80:D374  16   8   TDC
80:D375  16   8   ADC #$0020        ; Step by $20 bytes.
80:D378  16   8   CMP #$1D08
80:D37B  16   8   BCC $80:D360      ; Stop at $1D08 exclusive.
80:D37D  16   8   SEP #$30
80:D37F   8   8   RTS
```

### 80:D380

Apply the alternate activity filter to the same slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D380   8   8   REP #$20
80:D382  16   8   LDA #$1928        ; Begin at $1928.
80:D385  16   8   TCD               ; Set D.
80:D386  16   8   SEP #$30          ; Use short registers.
80:D388   8   8   LDA $00
80:D38A   8   8   BEQ $80:D3A3      ; Zero skips this record.
80:D38C   8   8   BPL $80:D39B      ; Positive activity bypasses the callback.
80:D38E   8   8   LDA #$80
80:D390   8   8   TRB $0E           ; Clear the high visibility bit for negative activity.
80:D392   8   8   LDA $0A           ; Read the local selector.
80:D394   8   8   ASL A             ; Double the ID.
80:D395   8   8   TAX
80:D396   8   8   JSR ($F3CF,X)     ; Use the same $80F3CF table.
80:D399   8   8   BRA $80:D3A3      ; Jump to the stride calculation.
```

### 80:D39B

Only refresh eligible positive slots in this alternate pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D39B   8   8   LDA $0E
80:D39D   8   8   BPL $80:D3A3      ; Skip a clear high bit at +$0E.
80:D39F   8   8   JSL $8280B4       ; Refresh visibility without calling the effect controller.
80:D3A3   8   8   REP #$21
80:D3A5  16   8   TDC
80:D3A6  16   8   ADC #$0020        ; Add $20 to the current base.
80:D3A9  16   8   CMP #$1D08
80:D3AC  16   8   BCC $80:D385      ; Loop while still below $1D08.
80:D3AE  16   8   SEP #$30
80:D3B0   8   8   RTS
```

### 80:D293

Select which scan runs in this scheduler path.

```asm
; Source    M   X   Instruction       Interpretation
80:D293   8   8   LDX $1F17         ; Read the alternate-pass flag.
80:D296   8   8   BEQ $80:D29D      ; Zero uses the ordinary scan.
80:D298   8   8   JSR $D380         ; The alternate pass runs only negative slots.
80:D29B   8   8   BRA $80:D2A0      ; Join after the scan.
```

### 80:D29D

Scan all active effects.

```asm
; Source    M   X   Instruction       Interpretation
80:D29D   8   8   JSR $D35B         ; The observed allocation publishes positive activity one.
```

### 80:D2A0

Continue the scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D2A0   8   8   LDX $1F18         ; The following family has its own pass selector.
```

### 87:F3C0

Initialize an effect relative to an owner slot.

```asm
; Source    M   X   Instruction       Interpretation
87:F3C0   8   8   REP #$10          ; Set long indexes for the owner address while retaining byte A.
87:F3C2   8  16   LDX $0C           ; Read the owner through +$0C before testing the latch.
87:F3C4   8  16   LDA $01
87:F3C6   8  16   BNE $87:F3FF      ; An initialized effect jumps straight to the counter.
87:F3C8   8  16   INC $01           ; Mark initialization complete.
87:F3CA   8  16   LDA $7F8269
87:F3CE   8  16   STA $18           ; Copy the attribute at $7F8269.
87:F3D0   8  16   LDA $7F8369
87:F3D4   8  16   CLC
87:F3D5   8  16   ADC #$02
87:F3D7   8  16   STA $11           ; Store the low byte of $7F8369 plus two.
87:F3D9   8  16   LDA #$02
87:F3DB   8  16   STA $12           ; Set +$12 to two.
87:F3DD   8  16   STZ $0B           ; Clear the counter before its first increment.
87:F3DF   8  16   LDA #$75
87:F3E1   8  16   STA $16           ; Set group $75.
87:F3E3   8  16   LDA $0011,X       ; Read owner flags once.
87:F3E6   8  16   AND #$40
87:F3E8   8  16   TSB $11           ; OR the masked facing bit into the initial flags.
87:F3EA   8  16   ASL A             ; Two byte shifts place owner bit six into carry. REP #$20 preserves carry.
87:F3EB   8  16   ASL A
87:F3EC   8  16   REP #$20
87:F3EE  16  16   LDA #$0010
87:F3F1  16  16   BCC $87:F3F6      ; Clear carry keeps positive sixteen. Set carry selects negative sixteen.
87:F3F3  16  16   LDA #$FFF0
87:F3F6  16  16   STA $1A           ; Store a signed displacement measured in integer pixels. The update adds it directly to the current owner X.
87:F3F8  16  16   LDA $0008,X
87:F3FB  16  16   STA $08           ; Copy integer owner Y once. A later update does not refresh Y.
87:F3FD  16  16   SEP #$20
```

### 87:F3FF

Increment the counter even on the first dispatch.

```asm
; Source    M   X   Instruction       Interpretation
87:F3FF   8  16   INC $0B           ; Increment the byte modulo 256.
87:F401   8  16   LDA $0B
87:F403   8  16   CMP #$04
87:F405   8  16   BCS $87:F408      ; Unsigned values at least four reach the linked update.
87:F407   8  16   RTL               ; Counts one, two and three after initialization return M8 X16 without checking the owner flag. A wrap to zero also takes this exit.
```

### 87:F408

Refresh the horizontal offset and owner byte before the lifetime test.

```asm
; Source    M   X   Instruction       Interpretation
87:F408   8  16   LSR A             ; Shift count parity into carry. The following width change preserves it.
87:F409   8  16   REP #$20
87:F40B  16  16   LDA $1A
87:F40D  16  16   BCC $87:F410      ; An even count uses the stored displacement once.
87:F40F  16  16   ASL A             ; An odd count doubles the signed offset.
87:F410  16  16   CLC
87:F411  16  16   ADC $0005,X       ; Add the current owner X word through the pointer in X.
87:F414  16  16   STA $05           ; Store the absolute result. The first two eligible calls use offsets of magnitude 16 and 32.
87:F416  16  16   SEP #$20
87:F418   8  16   LDA $0017,X
87:F41B   8  16   STA $17           ; Copy owner +$17.
87:F41D   8  16   LDA $0036,X
87:F420   8  16   BEQ $87:F426      ; Zero owner +$36 selects release after the coordinate and attribute writes.
87:F422   8  16   JML $8280B4       ; Tail-call visibility with M8 X16. The in-range path sets short indexes. Out of range retains X16.
```

### 87:F426

Release after the owner flag clears.

```asm
; Source    M   X   Instruction       Interpretation
87:F426   8  16   JML $828398       ; Tail-call the common release routine. It clears the words at +$00, +$02 and +$0E. X16 is preserved.
```

### 80:D556

Resolve the owner in the separate type 3 directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Load the local boss ID.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Twice $05 indexes word $80F8FD in program bank $80.
```

### 80:F9E0

Bridge the producer to bank $87.

```asm
; Source    M   X   Instruction       Interpretation
80:F9E0   8   8   JSL $878A7E       ; Enter with D on the boss record, M8 X8.
80:F9E4   8   8   RTS
```

### 87:8A7E

Locate the boss combat phase.

```asm
; Source    M   X   Instruction       Interpretation
87:8A7E   8   8   LDX $01
87:8A80   8   8   JMP ($8A83,X)     ; The third program-bank word at offset four selects combat.
```

### 87:8CFC

Dispatch the dash substate.

```asm
; Source    M   X   Instruction       Interpretation
87:8CFC   8   8   LDX $03
87:8CFE   8   8   JMP ($8D01,X)     ; Index the dash table by the even substate at +$03.
```

### 87:8D6D

Advance the parent sequence before the one-shot effect request.

```asm
; Source    M   X   Instruction       Interpretation
87:8D6D   8   8   JSL $848EEA       ; Advance the current sequence.
87:8D71   8   8   LDA $0F
87:8D73   8   8   BPL $87:8D91      ; With bit seven of +$0F clear, skip allocation and still reach the shared check.
87:8D75   8   8   LDA #$04
87:8D77   8   8   STA $03           ; Select travel before checking for a free slot.
87:8D79   8   8   JSL $8282D3       ; Search the $1928 pool for a zero leading word. Both exits return M8 X16.
```

### 87:8D7D

Publish a small effect on success.

```asm
; Source    M   X   Instruction       Interpretation
87:8D7D   8  16   BNE $87:8D8F      ; Failure skips all effect and link writes. The parent remains scheduled to move.
87:8D7F   8  16   INC $0000,X       ; Increment the free activity byte to one for the regular scan.
87:8D82   8  16   LDA #$34
87:8D84   8  16   STA $000A,X       ; Set local effect selector $34.
87:8D87   8  16   INC $36           ; Increment parent +$36 only after finding a free slot.
87:8D89   8  16   REP #$20
87:8D8B  16  16   TDC
87:8D8C  16  16   STA $000C,X       ; Store TDC as a 16-bit pointer at effect +$0C. No coordinates are written here.
87:8D8F  16  16   SEP #$30          ; Restore short registers. A successful request arrives with M16 X16, failure with M8 X16.
```

### 87:8D91

Test the shared parent transition even after a failed request.

```asm
; Source    M   X   Instruction       Interpretation
87:8D91   8   8   JMP $9113         ; Tail-call the same check used during movement and recovery.
```

### 87:8D94

Advance the moving owner and clear the gate at the end of travel.

```asm
; Source    M   X   Instruction       Interpretation
87:8D94   8   8   INC $31           ; Count each movement update.
87:8D96   8   8   JSL $82823E       ; Add VX to the parent horizontal position before contact resolution.
87:8D9A   8   8   JSL $8491BE       ; Resolve terrain.
87:8D9E   8   8   LDA $2B
87:8DA0   8   8   AND #$03
87:8DA2   8   8   BNE $87:8DA8      ; Either low horizontal contact bit ends movement before decrement.
87:8DA4   8   8   DEC $34           ; Otherwise decrement remaining travel.
87:8DA6   8   8   BNE $87:8DB7      ; Nonzero keeps moving unless the shared check interrupts.
87:8DA8   8   8   LDA #$06
87:8DAA   8   8   STA $03           ; Select recovery substate six.
87:8DAC   8   8   LDA #$14
87:8DAE   8   8   STA $34           ; Set recovery to 20.
87:8DB0   8   8   LDA #$00
87:8DB2   8   8   JSR $90B1         ; Request base selector zero through the parent selector helper.
87:8DB5   8   8   STZ $36           ; Clear owner +$36 without directly touching the effect slot.
87:8DB7   8   8   JMP $9113         ; Check for the alternate action on either path.
```

### 87:90B1

Select the parent sequence with the horn state.

```asm
; Source    M   X   Instruction       Interpretation
87:90B1   8   8   LDX $35
87:90B3   8   8   BEQ $87:90B8      ; A zero +$35 keeps the base selector.
87:90B5   8   8   CLC
87:90B6   8   8   ADC #$07          ; Add seven for the alternate group.
87:90B8   8   8   TAX
87:90B9   8   8   LDA $C597,X       ; Read the selected byte via DBR $86.
87:90BC   8   8   JSL $848F07       ; Start the sequence.
87:90C0   8   8   RTS
```

### 87:9113

Allow the shared grab check to interrupt the dash.

```asm
; Source    M   X   Instruction       Interpretation
87:9113   8   8   LDA #$20
87:9115   8   8   STA $0000         ; Set low threshold byte $20 in absolute scratch.
87:9118   8   8   STZ $0001         ; Clear the high byte.
87:911B   8   8   JSR $9131         ; Test whether the parent can switch to the grab action.
87:911E   8   8   BEQ $87:9128      ; A zero result keeps current action and linked effect gate.
87:9120   8   8   LDA #$06
87:9122   8   8   STA $02           ; Select action six.
87:9124   8   8   STZ $03           ; Reset the action substate.
87:9126   8   8   STZ $36           ; Disable the linked effect even on the allocation update.
87:9128   8   8   RTS
```

### 87:8C1A

Route combat action zero into the dash controller.

```asm
; Source    M   X   Instruction       Interpretation
87:8C1A   8   8   LDA $33
87:8C1C   8   8   TSB $11           ; Merge saved flags into the boss attribute before dispatch.
87:8C1E   8   8   LDX $02           ; Read the current combat action.
87:8C20   8   8   JSR ($8CF2,X)     ; Use an even byte offset into the bank $87 action table.
```

### 87:8C23

Process a pending return and then test a hit after the dash callback.

```asm
; Source    M   X   Instruction       Interpretation
87:8C23   8   8   LDA $37
87:8C25   8   8   BEQ $87:8C39      ; No pending return skips the sequence restart.
87:8C27   8   8   STZ $37           ; Consume the return signal.
87:8C29   8   8   STZ $35           ; Clear horn-away state.
87:8C2B   8   8   LDA $13
87:8C2D   8   8   PHA
87:8C2E   8   8   LDA $0F
87:8C30   8   8   AND #$7F
87:8C32   8   8   JSL $848F07       ; Restart with the lower seven flag bits.
87:8C36   8   8   PLA
87:8C37   8   8   STA $13           ; Restore the previous duration byte.
87:8C39   8   8   LDA #$0D
87:8C3B   8   8   LDX $3D
87:8C3D   8   8   BEQ $87:8C41      ; Keep row $0D without immunity. Otherwise choose $05.
87:8C3F   8   8   LDA #$05
87:8C41   8   8   STA $28           ; Set the response row.
87:8C43   8   8   LDA $0BDB
87:8C46   8   8   CMP #$02
87:8C48   8   8   BEQ $87:8C4E      ; Equipped weapon two bypasses the visibility gate.
87:8C4A   8   8   LDA $38
87:8C4C   8   8   BNE $87:8C9B      ; Hidden blocks the ordinary check.
87:8C4E   8   8   JSL $849B43       ; Run the shared hit test.
87:8C52   8   8   BEQ $87:8C9B      ; No hit skips the recoil path.
87:8C54   8   8   LDA $3D
87:8C56   8   8   BNE $87:8C9B      ; Nonzero immunity also bypasses recoil.
```

### 87:8C58

An accepted hit can cancel the effect in the same actor update.

```asm
; Source    M   X   Instruction       Interpretation
87:8C58   8   8   LDA #$3C
87:8C5A   8   8   STA $3D           ; Load 60 for immunity.
87:8C5C   8   8   LDA $02
87:8C5E   8   8   STA $3E           ; Save the interrupted action.
87:8C60   8   8   LDA #$08
87:8C62   8   8   STA $02           ; Enter recoil.
87:8C64   8   8   LDA #$40
87:8C66   8   8   TRB $11           ; Clear the previous facing bit.
87:8C68   8   8   LDA $1F1B
87:8C6B   8   8   TSB $11           ; Merge the incoming direction.
87:8C6D   8   8   LDA #$10
87:8C6F   8   8   STA $34           ; Start with 16 reaction updates.
87:8C71   8   8   STZ $38           ; Clear the hidden byte.
87:8C73   8   8   STZ $36           ; Clear the trail gate after the dash action has returned. A just-published slot still exists.
87:8C75   8   8   LDA $3C
87:8C77   8   8   BEQ $87:8C7F      ; A zero lift flag skips the release helper.
87:8C79   8   8   BMI $87:8C7F      ; A negative value skips it too.
87:8C7B   8   8   JSL $849F79       ; Release a held player when applicable.
87:8C7F   8   8   LDA #$03
87:8C81   8   8   LDX $1F1D
87:8C84   8   8   CPX #$07
87:8C86   8   8   BEQ $87:8C8C      ; Attack ID seven selects the extended reaction.
87:8C88   8   8   CPX #$10
87:8C8A   8   8   BNE $87:8C92      ; ID $10 follows the same path. Other IDs keep 16.
87:8C8C   8   8   LDA #$18
87:8C8E   8   8   STA $34           ; Set 24 for the extended reaction.
87:8C90   8   8   LDA #$04
87:8C92   8   8   JSR $90B1         ; Select reaction three or four.
87:8C95   8   8   LDA #$13
87:8C97   8   8   JSL $8088A2       ; Send control $13 to the sound driver.
```

### 87:8C9B

Consume immunity and branch on remaining health.

```asm
; Source    M   X   Instruction       Interpretation
87:8C9B   8   8   LDA $3D
87:8C9D   8   8   BEQ $87:8CAA      ; Zero skips the timer update.
87:8C9F   8   8   DEC A
87:8CA0   8   8   STA $3D           ; Store the decremented immunity count even on the hit update.
87:8CA2   8   8   AND #$03
87:8CA4   8   8   BNE $87:8CAA      ; Only multiples of four clear the attribute mask.
87:8CA6   8   8   LDA #$0E
87:8CA8   8   8   TRB $11           ; Clear mask $0E.
87:8CAA   8   8   LDA $27
87:8CAC   8   8   AND #$7F
87:8CAE   8   8   BNE $87:8CC9      ; Nonzero masked health continues to ordinary contact handling.
87:8CB0   8   8   LDA #$06
87:8CB2   8   8   STA $01           ; Select terminal phase six.
87:8CB4   8   8   STZ $02           ; Clear action.
87:8CB6   8   8   STZ $03           ; Clear substate.
87:8CB8   8   8   LDA #$01
87:8CBA   8   8   STA $1F0C         ; Raise the shared lock flag.
87:8CBD   8   8   STA $0BD8         ; Set the player flag.
87:8CC0   8   8   LDA #$04
87:8CC2   8   8   JSR $90B1         ; Select terminal sequence.
87:8CC5   8   8   JML $8280B4       ; Tail-call the visibility service.
```

### 87:8D09

Choose the direction and requested travel count before the dash.

```asm
; Source    M   X   Instruction       Interpretation
87:8D09   8   8   JSL $84AC9B       ; Face the player. Equality selects the rightward bit.
87:8D0D   8   8   LDA #$02
87:8D0F   8   8   STA $03           ; Select the sequence wait.
87:8D11   8   8   LDA #$53
87:8D13   8   8   JSL $8088A2       ; Send control $53 to the sound driver.
87:8D17   8   8   STZ $31           ; Reset the actual movement count.
87:8D19   8   8   LDA #$01
87:8D1B   8   8   JSR $90B1         ; Use base sequence one.
87:8D1E   8   8   LDA $11
87:8D20   8   8   ASL A
87:8D21   8   8   ASL A
87:8D22   8   8   REP #$20
87:8D24  16   8   LDA #$0400
87:8D27  16   8   BCS $87:8D2C      ; Facing bit six set keeps positive VX.
87:8D29  16   8   LDA #$FC00
87:8D2C  16   8   STA $1A           ; Use plus or minus $0400 in 8.8 units. The trailing effect chooses the opposite sign.
87:8D2E  16   8   LDA $0BAD
87:8D31  16   8   SEC
87:8D32  16   8   SBC $05
87:8D34  16   8   BCS $87:8D3A      ; Nonnegative player X minus body X already gives the distance.
87:8D36  16   8   EOR #$FFFF
87:8D39  16   8   INC A
87:8D3A  16   8   LSR A
87:8D3B  16   8   LSR A
87:8D3C  16   8   TAX
87:8D3D  16   8   INX
87:8D3E  16   8   STX $34           ; Save the low byte of floor(distance / 4) plus one with X8.
87:8D40  16   8   LDA $0BAD
87:8D43  16   8   SEC
87:8D44  16   8   SBC $05
87:8D46  16   8   BCS $87:8D4C      ; Otherwise negate the second distance calculation.
87:8D48  16   8   EOR #$FFFF
87:8D4B  16   8   INC A
87:8D4C  16   8   CMP #$0080
87:8D4F  16   8   SEP #$20
87:8D51   8   8   BCS $87:8D62      ; A distance at least 128 takes the far branch.
87:8D53   8   8   JSL $849086       ; Use a variable low nibble.
87:8D57   8   8   AND #$0F
87:8D59   8   8   CMP #$06
87:8D5B   8   8   BCC $87:8D6C      ; For a near target, values below six preserve the computed count.
87:8D5D   8   8   LDA #$08
87:8D5F   8   8   STA $34           ; Otherwise set eight.
87:8D61   8   8   RTS
```

### 87:8D62

Invert the override condition for a distant target.

```asm
; Source    M   X   Instruction       Interpretation
87:8D62   8   8   JSL $849086       ; Get the low nibble again on this branch.
87:8D66   8   8   AND #$0F
87:8D68   8   8   CMP #$06
87:8D6A   8   8   BCC $87:8D5D      ; Below six selects eight. The other values retain the computed count.
87:8D6C   8   8   RTS
```

### 87:8DBA

Age recovery before selecting a new combat action.

```asm
; Source    M   X   Instruction       Interpretation
87:8DBA   8   8   JSL $84AC9B       ; Face the player.
87:8DBE   8   8   JSL $848EEA       ; Advance the current sequence.
87:8DC2   8   8   DEC $34           ; Decrement the recovery counter.
87:8DC4   8   8   BNE $87:8DE3      ; Nonzero remaining time skips the action choice.
87:8DC6   8   8   LDA $35
87:8DC8   8   8   BNE $87:8DE1      ; A horn still away skips the new action write.
87:8DCA   8   8   JSL $849086       ; Use the low four random bits as a table index.
87:8DCE   8   8   AND #$0F
87:8DD0   8   8   TAX
87:8DD1   8   8   LDA $31
87:8DD3   8   8   CMP #$09
87:8DD5   8   8   BCS $87:8DDC      ; Nine or more completed movement updates use the second row.
87:8DD7   8   8   LDA $C5A3,X       ; Shorter travel uses $86C5A3.
87:8DDA   8   8   BRA $87:8DDF      ; Join the action write.
```

### 87:8DDC

End recovery and keep the grab override available.

```asm
; Source    M   X   Instruction       Interpretation
87:8DDC   8   8   LDA $C5B3,X       ; Longer travel uses $86C5B3.
87:8DDF   8   8   STA $02           ; Store the selected action.
87:8DE1   8   8   STZ $03           ; Reset the substate. With the horn away this restarts the current action.
87:8DE3   8   8   JMP $9113         ; Tail-call the same grab check.
```

### 87:9131

Block a grab when state or the left-side geometry disallows it.

```asm
; Source    M   X   Instruction       Interpretation
87:9131   8   8   LDA $35
87:9133   8   8   ORA $3C
87:9135   8   8   ORA $0C32
87:9138   8   8   ORA $1F0C
87:913B   8   8   BNE $87:916D      ; Any nonzero bit from +$35, +$3C, $0C32 or $1F0C rejects.
87:913D   8   8   REP #$20
87:913F  16   8   LDA $0BAD
87:9142  16   8   SEC
87:9143  16   8   SBC $05
87:9145  16   8   BCS $87:915A      ; Nonnegative player X minus boss X takes the right-side branch with word A.
87:9147  16   8   EOR #$FFFF
87:914A  16   8   INC A
87:914B  16   8   CMP $0000
87:914E  16   8   SEP #$20
87:9150   8   8   BCS $87:916D      ; Reject distance at or above the supplied threshold.
87:9152   8   8   LDA $11
87:9154   8   8   ASL A
87:9155   8   8   ASL A
87:9156   8   8   BCS $87:916D      ; A right-facing boss cannot grab to the left.
87:9158   8   8   BRA $87:9167      ; Continue to the floor condition.
```

### 87:915A

Apply the complementary right-side test.

```asm
; Source    M   X   Instruction       Interpretation
87:915A  16   8   CMP $0000         ; Compare distance against the 16-bit threshold.
87:915D  16   8   SEP #$20
87:915F   8   8   BCS $87:916D      ; Reject equality or a larger value.
87:9161   8   8   LDA $11
87:9163   8   8   ASL A
87:9164   8   8   ASL A
87:9165   8   8   BCC $87:916D      ; A left-facing boss cannot grab to the right.
```

### 87:9167

Require a grounded player.

```asm
; Source    M   X   Instruction       Interpretation
87:9167   8   8   LDA $0BD3         ; Read player contact flags.
87:916A   8   8   AND #$04          ; Return mask $04 as the result.
87:916C   8   8   RTS
```

### 87:916D

Reject the override.

```asm
; Source    M   X   Instruction       Interpretation
87:916D   8   8   LDA #$00          ; Return zero with byte registers.
87:916F   8   8   RTS
```

### 80:D267

Choose the earlier type 3 scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D267   8   8   LDX $1F15         ; Read the actor-pass selector.
80:D26A   8   8   BEQ $80:D271      ; Zero uses the ordinary type 3 scan.
80:D26C   8   8   JSR $D51D         ; Run the alternate actor scan.
80:D26F   8   8   BRA $80:D274      ; Skip the ordinary call.
```

### 80:D271

Complete the ordinary type 3 scan before choosing the effect pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; Process type 3 records, including the boss, before the later $1F17 check.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C         ; Set the intervening pass marker.
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282      ; Skip the first service when $1F19 is nonzero.
80:D27E   8   8   JSL $819D5D       ; Run the conditional service.
80:D282   8   8   STZ $1F1C         ; Clear the pass marker.
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293      ; Skip the grouped calls when disabled.
80:D28A   8   8   JSR $DDF1         ; Begin the intervening group.
80:D28D   8   8   JSR $D55D         ; Continue the group.
80:D290   8   8   JSR $DEF1         ; Finish before selecting the small-effect scan.
```

### 80:D500

Scan active $40-byte type 3 records.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start at $0E68.
80:D505  16   8   TCD               ; Set direct page.
80:D506  16   8   SEP #$30          ; Normalize to M8 X8.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip inactive slots.
80:D50C   8   8   JSR $D546         ; Call the type 3 wrapper.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Save owner coordinates and prepare the ID lookup.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save integer Y.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit seven of the visibility byte.
```

### 87:8C00

Clear the child gate on entry into combat.

```asm
; Source    M   X   Instruction       Interpretation
87:8C00   8   8   LDA #$04
87:8C02   8   8   STA $01           ; Enter combat phase four.
87:8C04   8   8   STZ $02           ; Select dash action zero.
87:8C06   8   8   STZ $03           ; Select its first substate.
87:8C08   8   8   STZ $35           ; Clear horn-away state.
87:8C0A   8   8   STZ $37           ; Clear return marker.
87:8C0C   8   8   STZ $36           ; Reset +$36 before any dash request.
87:8C0E   8   8   LDA $1F26
87:8C11   8   8   BEQ $87:8C19      ; Zero skips the optional control call.
87:8C13   8   8   LDA #$1E
87:8C15   8   8   JSL $8087A2       ; Send control $1E.
87:8C19   8   8   RTS
```

### 87:8CC9

Continue the boss update after the gate and health decisions.

```asm
; Source    M   X   Instruction       Interpretation
87:8CC9   8   8   LDA $38
87:8CCB   8   8   BNE $87:8CE0      ; Hidden suppresses ordinary contact.
87:8CCD   8   8   LDA $39
87:8CCF   8   8   BNE $87:8CE0      ; So does a nonzero flicker count.
87:8CD1   8   8   JSL $849B03       ; Run body contact.
87:8CD5   8   8   LDA $0BCF
87:8CD8   8   8   AND #$7F
87:8CDA   8   8   BNE $87:8CE0      ; Nonzero player health bypasses the flag write.
87:8CDC   8   8   LDA #$01
87:8CDE   8   8   STA $30           ; Set +$30 on zero masked player health.
87:8CE0   8   8   JSR $9170         ; Run the separate lift check.
87:8CE3   8   8   LDA $39
87:8CE5   8   8   BEQ $87:8CEE      ; No flicker count takes the visibility path.
87:8CE7   8   8   DEC A
87:8CE8   8   8   STA $39           ; Store the decremented count.
87:8CEA   8   8   LSR A
87:8CEB   8   8   BCC $87:8CEE      ; Even counts take the visibility path.
87:8CED   8   8   RTL
```

### 87:8CEE

Finish the boss visibility path.

```asm
; Source    M   X   Instruction       Interpretation
87:8CEE   8   8   JML $8280B4       ; Return through the common visibility service.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/levels/x1-event-review.md`
- `EnemyExtractor/Data/catalog.json`
- `docs/parity/native-code/x1/x1-boomer-kuwanger.md`
- `docs/bosses/review/X1-BoomerKuwanger.md`
- `docs/bosses/encounters/X1-BoomerKuwanger.md`
- `XSharp.LevelSandbox/Assets/Levels/X1/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X1/09.xlevel`
- `XSharp.Bosses.X1/KuwangerShot.cs`
- `XSharp.Bosses.X1/Controllers/BoomerKuwangerControl.cs`
- `XSharp.Bosses.X1/Controllers/KuwangerChildren.cs`
- `XSharp.Tests/X1KuwangerChildrenTests.cs`
- `XSharp.Tests/X1BoomerKuwangerControlTests.cs`

## Open questions

- Static review of X1 USA 1.0, header $00, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. No emulator or timing trace. Reset $80801B through $80801E selects DBR $86, mirrored at $06 for ROM data. The indexed jump words use the program bank independently.
- KuwangerShot uses the $1928 pool with 31 slots and a separate entity-capacity check. It initializes the trail in the current update and uses a stored direction, initial Y and live X. KuwangerChildren uses the dash phase as its active input and a host integer age. The native gate is a byte and the age wraps at 256. No observed encounter established whether wrap can occur. The host can kill a child independently if its owner or the player is absent. The native callback tests the owner gate only after its initial delay.
- The two XSharp tests are source references only. No runtime test established visibility, pool pressure, surviving stale links or full replay parity. The separate direct-page assignment of $34 at $83BF21 temporarily changes a type 3 selector for a count query at $84A1D0, then restores $18. The immediate-store scan found no second confirmed producer of this effect. Computed selectors remain possible.
