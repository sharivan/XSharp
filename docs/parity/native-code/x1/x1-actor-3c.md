# X1 — Dialogue portrait allocation and cue-driven variants

X1 USA 1.0 (SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1) has no placed type 3 ID $3C. Five dynamic producer routines use the enemy allocator and collectively pass every variant 0 through 9. Two loops request pairs in descending Y order, first 2 then 0 or first 7 then 4. The first failed search exits even if the earlier request succeeded. There is no back-reference between the records. Actors follow global dialogue cues, hold state and task lifetime instead of a local countdown. Variant 6 tests the previous hold byte on changes. Variant 7 can stay allocated without submitting between cues 2 and 6. Variants 1 and 9 share code, as do 5 and 8, while their initialization tables retain distinct rows. The Intro study covers variants 0, 1 and 2 on USA Rev 1. All addresses below are verified on the local USA 1.0 image. The two paired producers and the coordinate and attribute lookups now have bounded CPU checks for all selectors in test_x1_road_readers. The late carrier branch starts independently of its earlier flight trial.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy D=$0E68+$40*i, 0<=i<15 | +$00 | 1 | Positive activity on allocation. The allocator requires a clear word covering activity and primary mode. | `83:D84C`, `82:8326`, `80:D508` |
| Enemy D=$0E68+$40*i, 0<=i<15 | +$01 | 1 | Primary byte offset 0, 2 or 4. Initialization sets two before falling through. | `87:ABA3`, `87:ABB0` |
| Enemy D=$0E68+$40*i, 0<=i<15 | +$02 | 1 | Local step. Variants zero and seven use even dispatch offsets. Others increment from zero on activation. | `87:AC14`, `87:AC27`, `87:AC67`, `87:AD79`, `87:ADA2` |
| Enemy D=$0E68+$40*i, 0<=i<15 | +$05 | 2 | Camera X at initialization plus the unsigned pair byte, in pixels. No later tracking write here. | `87:ABCA`, `87:ABCD` |
| Enemy D=$0E68+$40*i, 0<=i<15 | +$08 | 2 | Camera Y plus the second unsigned byte. Neither coordinate copy overwrites the preceding fraction. | `87:ABD6`, `87:ABD9` |
| Enemy D=$0E68+$40*i, 0<=i<15 | +$0A | 1 | Enemy-pool selector $3C. The same number in another directory is independent. | `80:D556`, `83:D851`, `83:EF10`, `88:97AB`, `88:A783`, `88:D846` |
| Enemy D=$0E68+$40*i, 0<=i<15 | +$0B | 1 | Raw variant 0..9 used for both the pair and behavior directories and the single-byte setup arrays. | `87:ABBC`, `87:ABE2`, `87:ABF9`, `83:D856`, `88:97B1`, `83:EF16`, `88:A788`, `88:D84C` |
| Enemy D=$0E68+$40*i, 0<=i<15 | +$10 | 1 | Byte lookup index for $7F:8300. | `87:ABE7`, `87:ABEA` |
| Enemy D=$0E68+$40*i, 0<=i<15 | +$11 | 1 | Combined attributes include the per-variant mask and $30. | `87:ABEE`, `87:ABF3` |
| Enemy D=$0E68+$40*i, 0<=i<15 | +$31 | 2 | Low-word reference initialized to $A8E8 for the shared change handler. | `87:ABDE`, `87:ADD0` |
| Enemy D=$0E68+$40*i, 0<=i<15 | +$33 | 1 | Variant six previous hold byte. Only changed values reselect, with the old byte deciding the branch. | `87:AD3E`, `87:AD57`, `87:AD5B`, `87:AD74` |
| Shared low WRAM | $0060 | 1 | Active text task handle tested after variants 1, 2 and 9 start. | `87:AC72`, `87:AC96`, `80:E83C` |
| Shared low WRAM | $1F3C | 1 | Dialogue cue counter. Several variants require exact equality, not a lower bound. | `80:E98B`, `80:E83F`, `87:AC32`, `87:AC83`, `87:AD18`, `87:ADA8` |
| Shared low WRAM | $1F3D | 1 | Hold byte. Most talking loops restart on every nonzero value. Variant six compares the full byte with saved state. | `87:AC46`, `87:AC9F`, `87:AD54`, `80:E844` |
| DBR $86 | $D176 | 20 | Ten pairs (X,Y) in unsigned pixels. X is 192 for variants 1, 2, 3 and 6, otherwise 64. Y is 88 for variant 1, otherwise 104. | `87:ABC3`, `87:ABCF` |
| DBR $86 | $D18A | 10 | One attribute mask per variant. Only indices 0 and 8 have bit $40 set. | `87:ABEE` |
| DBR $86 | $D194 | 10 | Ten single-byte runtime lookup indices, values $6F..$71. | `87:ABE4` |
| DBR $86 | $CB0E | 2 | Subtype bytes [0,2]. The Intro producer reads element one first. | `88:97AE` |
| DBR $86 | $D800 | 2 | Subtype bytes [4,7]. The paired producer reads element one first. | `83:EF13` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F96B` | `F3 FA` | `80` | `80:FAF3` | `80:D55A` | Enemy ID $3C at $F8F3+2*$3C in bank $80. |
| `80:FAF4` | `A3 AB 87` | encoded | `87:ABA3` | `80:FAF3` | Enemy directory JSL operand. |
| `87:ABA8` | `AE AB` | `87` | `87:ABAE` | `87:ABA5` | Offset 0 in the 3-word state directory. |
| `87:ABAA` | `F9 AB` | `87` | `87:ABF9` | `87:ABA5` | Offset 2 in the 3-word state directory. |
| `87:ABAC` | `CC AD` | `87` | `87:ADCC` | `87:ABA5` | Offset 4 in the 3-word state directory. |
| `87:AC00` | `14 AC` | `87` | `87:AC14` | `87:ABFD` | Variant 0 in the ten-word bank $87 directory. |
| `87:AC02` | `5D AC` | `87` | `87:AC5D` | `87:ABFD` | Variant 1 in the ten-word bank $87 directory. |
| `87:AC04` | `7F AC` | `87` | `87:AC7F` | `87:ABFD` | Variant 2 in the ten-word bank $87 directory. |
| `87:AC06` | `AB AC` | `87` | `87:ACAB` | `87:ABFD` | Variant 3 in the ten-word bank $87 directory. |
| `87:AC08` | `D5 AC` | `87` | `87:ACD5` | `87:ABFD` | Variant 4 in the ten-word bank $87 directory. |
| `87:AC0A` | `03 AD` | `87` | `87:AD03` | `87:ABFD` | Variant 5 in the ten-word bank $87 directory. |
| `87:AC0C` | `2F AD` | `87` | `87:AD2F` | `87:ABFD` | Variant 6 in the ten-word bank $87 directory. |
| `87:AC0E` | `79 AD` | `87` | `87:AD79` | `87:ABFD` | Variant 7 in the ten-word bank $87 directory. |
| `87:AC10` | `03 AD` | `87` | `87:AD03` | `87:ABFD` | Variant 8 in the ten-word bank $87 directory. |
| `87:AC12` | `5D AC` | `87` | `87:AC5D` | `87:ABFD` | Variant 9 in the ten-word bank $87 directory. |
| `87:AC19` | `1F AC` | `87` | `87:AC1F` | `87:AC16` | Offset 0 in the 3-word state directory. |
| `87:AC1B` | `32 AC` | `87` | `87:AC32` | `87:AC16` | Offset 2 in the 3-word state directory. |
| `87:AC1D` | `52 AC` | `87` | `87:AC52` | `87:AC16` | Offset 4 in the 3-word state directory. |
| `87:AD7E` | `86 AD` | `87` | `87:AD86` | `87:AD7B` | Offset 0 in the 4-word state directory. |
| `87:AD80` | `99 AD` | `87` | `87:AD99` | `87:AD7B` | Offset 2 in the 4-word state directory. |
| `87:AD82` | `A8 AD` | `87` | `87:ADA8` | `87:AD7B` | Offset 4 in the 4-word state directory. |
| `87:AD84` | `BD AD` | `87` | `87:ADBD` | `87:AD7B` | Offset 6 in the 4-word state directory. |
| `83:D4FA` | `46 D8` | `83` | `83:D846` | `83:D4F9` | Single variant 1. |
| `88:9707` | `9B 97` | `88` | `88:979B` | `88:9706` | Paired variants 2 then 0. |
| `83:E923` | `00 EF` | `83` | `83:EF00` | `83:E922` | Paired variants 7 then 4. |
| `88:A43B` | `78 A7` | `88` | `88:A778` | `88:A43A` | Single variant 3. |
| `83:D847` | `21 83 82` | encoded | `82:8321` | `83:D846` | Find a free enemy record. |
| `88:97A1` | `21 83 82` | encoded | `82:8321` | `88:97A0` | Find a free enemy record. |
| `83:EF06` | `21 83 82` | encoded | `82:8321` | `83:EF05` | Find a free enemy record. |
| `88:A779` | `21 83 82` | encoded | `82:8321` | `88:A778` | Find a free enemy record. |
| `88:D83C` | `21 83 82` | encoded | `82:8321` | `88:D83B` | Find a free enemy record. |
| `88:D2BA` | `38 D8 88` | encoded | `88:D838` | `88:D2B9` | Long producer call for variant 8. |
| `88:D4BF` | `38 D8 88` | encoded | `88:D838` | `88:D4BE` | Long producer call for variant 5. |
| `88:D751` | `38 D8 88` | encoded | `88:D838` | `88:D750` | Long producer call for variant 6. |
| `88:DB74` | `38 D8 88` | encoded | `88:D838` | `88:DB73` | Long producer call for variant 9. |
| `88:DBCB` | `38 D8 88` | encoded | `88:D838` | `88:DBCA` | Long producer call for variant 9. |
| `80:E7E2` | `8B E9` | `80` | `80:E98B` | `80:E7CB` | Text command index ten increments the cue. |
| `80:E7D2` | `3C E8` | `80` | `80:E83C` | `80:E7CB` | Text command index two clears the task and cue. |
| `87:ADD1` | `CA 8F 84` | encoded | `84:8FCA` | `87:ADD0` | Shared service after state selection or advancement. |
| `87:ADD5` | `B4 80 82` | encoded | `82:80B4` | `87:ADD4` | Tail submission after the service. |
| `87:ADCD` | `98 83 82` | encoded | `82:8398` | `87:ADCC` | Clear activity, state and display words. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:CB0E` | `034B0E` | `88:97AE` | 2 | 1 | 1 | 2 | Carrier pair. A first successful claim reads variant 2 at Y=1. The second reads 0 at Y=0. A failed search consumes no selector. |
| `86:D800` | `035800` | `83:EF13` | 2 | 1 | 1 | 2 | The other descending pair reads 7 then 4 in the same slot protocol. |
| `86:D176` | `035176` | `87:ABC3` | 10 | 2 | 2 | 20 | DBR $86 and X8=twice the selector. Only the low byte of each M16 read contributes the unsigned horizontal displacement. |
| `86:D177` | `035177` | `87:ABCF` | 10 | 2 | 2 | 20 | Overlapping word at each vertical displacement. The final high byte is $86:D18A and is masked out before addition. All 20 bytes overlap the coordinate and mask tables. |
| `86:D18A` | `03518A` | `87:ABEE` | 10 | 1 | 1 | 10 | One per-variant mask merged with a WRAM attribute using byte Y. The first was also read but discarded by the last vertical word. |
| `86:D194` | `035194` | `87:ABE4` | 10 | 1 | 1 | 10 | Selector-specific lookup into $7F:8300. The synthetic attribute five distinguishes the OR from an overwrite. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Ordinary enemy-pool scan.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; First candidate $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30          ; Install the record as D and narrow A and indexes.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; A zero activity byte skips the record.
80:D50C   8   8   JSR $D546         ; The shared wrapper saves the previous position before dispatch.
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance by $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Stop before $1228, after fifteen records.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D550

Dispatch through the actor directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D550   8   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear bit seven of the display flags before the update.
80:D556   8   8   LDA $0A           ; Read the active record ID.
80:D558   8   8   ASL A             ; ID $3C gives byte offset $78.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Use the word at $80:F96B to select a same-bank bridge.
```

### 80:FAF3

Type 3 ID $3C bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FAF3   8   8   JSL $87ABA3       ; Enter bank $87 with the record in D and M8/X8.
80:FAF7   8   8   RTS               ; Resume the pool wrapper.
```

### 82:8321

Allocate from the same fifteen-record pool.

```asm
; Source    M   X   Instruction       Interpretation
82:8321   8   8   REP #$30          ; Widen the first-word test and slot addresses.
82:8323  16  16   LDX #$0E68
82:8326  16  16   LDA $0000,X
82:8329  16  16   BEQ $82:833B      ; A zero activity and state pair qualifies. Branch with the address in X.
82:832B  16  16   TXA
82:832C  16  16   CLC
82:832D  16  16   ADC #$0040        ; Next record is $40 bytes later.
82:8330  16  16   TAX
82:8331  16  16   CPX #$1228
82:8334  16  16   BCC $82:8326      ; Continue through $11E8 inclusive.
82:8336  16  16   SEP #$20          ; Only A is narrowed on exhaustion.
82:8338   8  16   LDA #$01          ; Failure returns Z clear with X16.
82:833A   8  16   RTL
```

### 82:833B

Signal allocator success.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z and retain the nonzero 16-bit slot address in X.
82:833D   8  16   RTL
```

### 83:D4F0

Request the warning window and its portrait separately.

```asm
; Source    M   X   Instruction       Interpretation
83:D4F0   8   8   LDA #$01
83:D4F2   8   8   STA $0008         ; Window selector $01.
83:D4F5   8   8   JSL $83F74A       ; Request a window in a different pool.
83:D4F9   8   8   JMP $D846         ; Continue to the portrait allocation without checking that request.
```

### 83:D846

Request a single record.

```asm
; Source    M   X   Instruction       Interpretation
83:D846   8   8   JSL $828321       ; The enemy search returns M8/X16.
```

### 83:D84A

Initialize variant 1 on success.

```asm
; Source    M   X   Instruction       Interpretation
83:D84A   8  16   BNE $83:D859      ; Skip creation if all enemy records are occupied.
83:D84C   8  16   INC $0000,X       ; Change activity from zero to one.
83:D84F   8  16   LDA #$3C
83:D851   8  16   STA $000A,X       ; Set ID $3C.
83:D854   8  16   LDA #$01
83:D856   8  16   STA $000B,X       ; Pass variant 1 in the new slot.
83:D859   8  16   SEP #$10          ; Restore byte indexes.
83:D85B   8   8   RTS
```

### 88:96FF

Request the paired Intro dialogue actors.

```asm
; Source    M   X   Instruction       Interpretation
88:96FF   8   8   STZ $0008         ; Use window selector zero.
88:9702   8   8   JSL $83F74A       ; Allocate the window independently of the two actor requests.
88:9706   8   8   JMP $979B         ; Tail-jump to the descending variant loop.
```

### 88:979B

Try variant 2 first and variant 0 second.

```asm
; Source    M   X   Instruction       Interpretation
88:979B   8   8   REP #$10
88:979D   8  16   LDY #$0001        ; Initialize a 16-bit descending index at one.
88:97A0   8  16   JSL $828321       ; The allocator preserves Y and returns X16.
88:97A4   8  16   BNE $88:97B7      ; The first failed search ends this sequence without rolling back a prior success.
88:97A6   8  16   INC $0000,X
88:97A9   8  16   LDA #$3C
88:97AB   8  16   STA $000A,X       ; Each record uses enemy ID $3C.
88:97AE   8  16   LDA $CB0E,Y       ; At $86:CB0E the pair is [0,2]. Read element one before element zero.
88:97B1   8  16   STA $000B,X
88:97B4   8  16   DEY
88:97B5   8  16   BPL $88:97A0      ; Y underflow terminates the two attempts.
88:97B7   8  16   SEP #$10          ; Return to X8.
88:97B9   8   8   RTS
```

### 83:E914

Request a different pair for window selector $11.

```asm
; Source    M   X   Instruction       Interpretation
83:E914   8   8   LDA #$11
83:E916   8   8   STA $0008
83:E919   8   8   JSL $83F74A       ; Issue the window request first.
83:E91D   8   8   LDA #$40
83:E91F   8   8   STA $0C11
83:E922   8   8   JSR $EF00         ; Run both candidate allocations through the same-bank helper.
```

### 83:EF00

Try variant 7 first and variant 4 second.

```asm
; Source    M   X   Instruction       Interpretation
83:EF00   8   8   REP #$10
83:EF02   8  16   LDY #$0001        ; Y counts from one down to zero.
83:EF05   8  16   JSL $828321
83:EF09   8  16   BNE $83:EF1C      ; An unavailable slot exits the loop immediately.
83:EF0B   8  16   INC $0000,X
83:EF0E   8  16   LDA #$3C
83:EF10   8  16   STA $000A,X       ; Assign type $3C.
83:EF13   8  16   LDA $D800,Y       ; Read [4,7] at $86:D800 in descending order.
83:EF16   8  16   STA $000B,X
83:EF19   8  16   DEY
83:EF1A   8  16   BPL $83:EF05      ; A successful first request lets the second run.
83:EF1C   8  16   SEP #$10          ; Restore byte indexes.
83:EF1E   8   8   RTS
```

### 88:A434

A different controller enters the single-actor helper.

```asm
; Source    M   X   Instruction       Interpretation
88:A434   8   8   LDA #$02
88:A436   8   8   JSL $848F07       ; Select program two on the caller.
88:A43A   8   8   JMP $A778         ; Tail-jump to the variant 3 producer.
```

### 88:A778

Allocate the variant 3 slot.

```asm
; Source    M   X   Instruction       Interpretation
88:A778   8   8   JSL $828321       ; Use the enemy allocator, returning M8/X16.
```

### 88:A77C

Commit variant 3 only on success.

```asm
; Source    M   X   Instruction       Interpretation
88:A77C   8  16   BNE $88:A78B      ; Failure returns without a slot write.
88:A77E   8  16   INC $0000,X
88:A781   8  16   LDA #$3C
88:A783   8  16   STA $000A,X       ; Write the enemy ID.
88:A786   8  16   LDA #$03
88:A788   8  16   STA $000B,X       ; Set variant three.
88:A78B   8  16   SEP #$10          ; Restore byte indexes.
88:A78D   8   8   RTS
```

### 88:D2AE

Window $15 requests variant 8.

```asm
; Source    M   X   Instruction       Interpretation
88:D2AE   8   8   LDA #$15
88:D2B0   8   8   STA $0008
88:D2B3   8   8   JSL $83F74A       ; Allocate the text window.
88:D2B7   8   8   LDA #$08
88:D2B9   8   8   JSL $88D838       ; A=$08 goes to the long-call producer.
88:D2BD   8   8   RTS
```

### 88:D4B3

Window $14 requests variant 5.

```asm
; Source    M   X   Instruction       Interpretation
88:D4B3   8   8   LDA #$14
88:D4B5   8   8   STA $0008
88:D4B8   8   8   JSL $83F74A       ; Issue the separate window call.
88:D4BC   8   8   LDA #$05
88:D4BE   8   8   JSL $88D838       ; A=$05 requests another variant sharing the same code as 8.
```

### 88:D73D

Two window selectors share variant 6.

```asm
; Source    M   X   Instruction       Interpretation
88:D73D   8   8   LDX #$1C
88:D73F   8   8   LDA $1F99
88:D742   8   8   BIT #$02
88:D744   8   8   BNE $88:D747      ; Bit $02 selects $1C. Otherwise increment the selector to $1D.
88:D746   8   8   INX
88:D747   8   8   STX $0008         ; Save the selected window argument.
88:D74A   8   8   JSL $83F74A
88:D74E   8   8   LDA #$06
88:D750   8   8   JSL $88D838       ; Both cases pass $06 to the enemy producer.
88:D754   8   8   RTS
```

### 88:DB68

Window $1A requests variant 9.

```asm
; Source    M   X   Instruction       Interpretation
88:DB68   8   8   LDA #$1A
88:DB6A   8   8   STA $0008
88:DB6D   8   8   JSL $83F74A       ; Issue the window call.
88:DB71   8   8   LDA #$09
88:DB73   8   8   JSL $88D838       ; Pass $09 as a byte to the long producer.
88:DB77   8   8   JMP $DB7E         ; Rejoin the caller after allocation.
```

### 88:DBBF

Window $1B requests variant 9 as well.

```asm
; Source    M   X   Instruction       Interpretation
88:DBBF   8   8   LDA #$1B
88:DBC1   8   8   STA $0008
88:DBC4   8   8   JSL $83F74A       ; Use the other window argument.
88:DBC8   8   8   LDA #$09
88:DBCA   8   8   JSL $88D838       ; The requested variant is still $09.
```

### 88:D838

Preserve a variable variant before allocating.

```asm
; Source    M   X   Instruction       Interpretation
88:D838   8   8   STA $0000         ; Scratch $0000 retains the incoming byte across the slot search.
88:D83B   8   8   JSL $828321       ; Search with X16 on return.
```

### 88:D83F

Allocate the caller-specified variant.

```asm
; Source    M   X   Instruction       Interpretation
88:D83F   8  16   BNE $88:D84F      ; No retries on failure.
88:D841   8  16   INC $0000,X
88:D844   8  16   LDA #$3C
88:D846   8  16   STA $000A,X       ; Set the type byte to $3C.
88:D849   8  16   LDA $0000
88:D84C   8  16   STA $000B,X       ; Restore the saved argument into +$0B. No range check occurs here.
88:D84F   8  16   SEP #$10          ; Restore byte indexes.
88:D851   8   8   RTL
```

### 87:ABA3

Switch on the primary byte offset.

```asm
; Source    M   X   Instruction       Interpretation
87:ABA3   8   8   LDX $01           ; Load +$01 in X8.
87:ABA5   8   8   JMP ($ABA8,X)     ; The bank $87 primary directory contains three little-endian words.
```

### 87:ABAE

Build initial coordinates from unsigned camera-relative pairs.

```asm
; Source    M   X   Instruction       Interpretation
87:ABAE   8   8   LDA #$02
87:ABB0   8   8   STA $01           ; Enter active state $02.
87:ABB2   8   8   LDA #$06
87:ABB4   8   8   STA $12           ; Set order byte six.
87:ABB6   8   8   LDA #$20
87:ABB8   8   8   STA $18           ; Set +$18 to $20.
87:ABBA   8   8   REP #$20          ; Only the accumulator widens for the coordinate calculation.
87:ABBC  16   8   LDA $0B
87:ABBE  16   8   AND #$00FF        ; Ignore the adjacent byte in this word load of the variant.
87:ABC1  16   8   ASL A
87:ABC2  16   8   TAX               ; Compute byte offset 2*variant in X8.
87:ABC3  16   8   LDA $D176,X
87:ABC6  16   8   AND #$00FF        ; The low byte of the pair is an unsigned horizontal displacement.
87:ABC9  16   8   CLC
87:ABCA  16   8   ADC $1E4D
87:ABCD  16   8   STA $05           ; Add integer camera X. Leave the fraction at +$04 untouched.
87:ABCF  16   8   LDA $D177,X
87:ABD2  16   8   AND #$00FF        ; The second displacement is also unsigned.
87:ABD5  16   8   CLC
87:ABD6  16   8   ADC $1E50
87:ABD9  16   8   STA $08           ; Add camera Y and leave +$07 untouched.
87:ABDB  16   8   LDA #$A8E8
87:ABDE  16   8   STA $31           ; Store the common low-word reference $A8E8.
87:ABE0  16   8   SEP #$20
87:ABE2   8   8   LDY $0B           ; Y8 indexes parallel one-byte tables, without doubling.
87:ABE4   8   8   LDA $D194,Y
87:ABE7   8   8   STA $10           ; Save the lookup index from $86:D194+variant.
87:ABE9   8   8   TAX
87:ABEA   8   8   LDA $7F8300,X     ; Use that byte as an index into runtime WRAM.
87:ABEE   8   8   ORA $D18A,Y       ; Merge the per-variant mask from $86:D18A.
87:ABF1   8   8   ORA #$30
87:ABF3   8   8   STA $11           ; Force bits $30 in the resulting attributes.
87:ABF5   8   8   LDA #$7A
87:ABF7   8   8   STA $16           ; Set selector $7A and fall through into the active dispatch in this same visit.
```

### 87:ABF9

Dispatch all ten variants.

```asm
; Source    M   X   Instruction       Interpretation
87:ABF9   8   8   LDA $0B
87:ABFB   8   8   ASL A             ; Double the raw variant byte.
87:ABFC   8   8   TAX
87:ABFD   8   8   JMP ($AC00,X)     ; The word table covers offsets $00 through $12, including two shared entries. There is no local bounds test.
```

### 87:AC14

Variant 0 uses three local steps.

```asm
; Source    M   X   Instruction       Interpretation
87:AC14   8   8   LDX $02
87:AC16   8   8   JMP ($AC19,X)     ; Use the even step byte to select a bank $87 word at $AC19.
```

### 87:AC1F

Variant 0 waits for the first cue.

```asm
; Source    M   X   Instruction       Interpretation
87:AC1F   8   8   LDA $1F3C
87:AC22   8   8   BNE $87:AC25      ; Enter when $1F3C is nonzero.
87:AC24   8   8   RTL               ; No submission while waiting.
```

### 87:AC25

Start the first phase of variant 0.

```asm
; Source    M   X   Instruction       Interpretation
87:AC25   8   8   LDA #$02
87:AC27   8   8   STA $02           ; Select step two.
87:AC29   8   8   LDA #$01
87:AC2B   8   8   JSL $848F07       ; Select program one. A hold can jump back to $AC29 without rewriting the step.
87:AC2F   8   8   JMP $ADD0         ; Submit without advancing on selection.
```

### 87:AC32

Cue three overrides the current hold state.

```asm
; Source    M   X   Instruction       Interpretation
87:AC32   8   8   LDA $1F3C
87:AC35   8   8   CMP #$03
87:AC37   8   8   BNE $87:AC46      ; Other cue values take the conditional restart path.
87:AC39   8   8   LDA #$04
87:AC3B   8   8   STA $02           ; Use step four.
87:AC3D   8   8   LDA #$00
87:AC3F   8   8   JSL $848F07       ; Switch to program zero.
87:AC43   8   8   JMP $ADD0         ; Submit the new selection immediately.
```

### 87:AC46

Variant 0 distinguishes a held page from ordinary progression.

```asm
; Source    M   X   Instruction       Interpretation
87:AC46   8   8   LDA $1F3D
87:AC49   8   8   BNE $87:AC29      ; Any nonzero hold reselects program one.
87:AC4B   8   8   JSL $848EEA       ; A clear hold advances instead. The last step also enters here regardless of hold.
87:AC4F   8   8   JMP $ADD0         ; Submit the result.
```

### 87:AC52

Variant 0 retires on cue four.

```asm
; Source    M   X   Instruction       Interpretation
87:AC52   8   8   LDA $1F3C
87:AC55   8   8   CMP #$04
87:AC57   8   8   BNE $87:AC4B      ; Other cue values advance without testing hold.
87:AC59   8   8   JML $828398       ; Tail-clear the actor on exact equality.
```

### 87:AC5D

Variants 1 and 9 share their first step.

```asm
; Source    M   X   Instruction       Interpretation
87:AC5D   8   8   LDX $02
87:AC5F   8   8   BNE $87:AC72      ; After activation test task lifetime instead.
87:AC61   8   8   LDA $1F3C
87:AC64   8   8   BNE $87:AC67      ; Wait for any nonzero cue.
87:AC66   8   8   RTL
```

### 87:AC67

Start variants 1 and 9 once.

```asm
; Source    M   X   Instruction       Interpretation
87:AC67   8   8   INC $02           ; The initial zero becomes one.
87:AC69   8   8   LDA #$03
87:AC6B   8   8   JSL $848F07       ; Select program three.
87:AC6F   8   8   JMP $ADD0         ; Submit the initial selection.
```

### 87:AC72

Lifetime follows the task byte.

```asm
; Source    M   X   Instruction       Interpretation
87:AC72   8   8   LDA $0060
87:AC75   8   8   BNE $87:AC7B      ; While $0060 is nonzero bypass animation advancement.
87:AC77   8   8   JML $828398       ; A stopped task clears the record.
```

### 87:AC7B

Retain the selected state.

```asm
; Source    M   X   Instruction       Interpretation
87:AC7B   8   8   JML $8280B4       ; Call the common display tail directly without an advance or reselection.
```

### 87:AC7F

Variant 2 activates at cue four only.

```asm
; Source    M   X   Instruction       Interpretation
87:AC7F   8   8   LDX $02
87:AC81   8   8   BNE $87:AC96      ; Active visits use the task check.
87:AC83   8   8   LDA $1F3C
87:AC86   8   8   CMP #$04
87:AC88   8   8   BEQ $87:AC8B      ; A later cue alone cannot start this variant.
87:AC8A   8   8   RTL
```

### 87:AC8B

Start variant 2.

```asm
; Source    M   X   Instruction       Interpretation
87:AC8B   8   8   INC $02           ; Mark active.
87:AC8D   8   8   LDA #$05
87:AC8F   8   8   JSL $848F07       ; Select program five.
87:AC93   8   8   JMP $ADD0         ; Submit on the same visit.
```

### 87:AC96

Variant 2 also checks the task handle.

```asm
; Source    M   X   Instruction       Interpretation
87:AC96   8   8   LDA $0060
87:AC99   8   8   BNE $87:AC9F      ; A running task permits further updates.
87:AC9B   8   8   JML $828398       ; A zero handle clears the slot.
```

### 87:AC9F

Variant 2 follows the hold byte.

```asm
; Source    M   X   Instruction       Interpretation
87:AC9F   8   8   LDA $1F3D
87:ACA2   8   8   BNE $87:AC8D      ; A nonzero hold restarts program five on every visit.
87:ACA4   8   8   JSL $848EEA       ; Otherwise advance.
87:ACA8   8   8   JMP $ADD0         ; Submit the result.
```

### 87:ACAB

Variant 3 requires a nonzero cue.

```asm
; Source    M   X   Instruction       Interpretation
87:ACAB   8   8   LDX $02
87:ACAD   8   8   BNE $87:ACC0      ; Active records skip the entry check.
87:ACAF   8   8   LDA $1F3C
87:ACB2   8   8   BNE $87:ACB5      ; Wait if no cue has arrived.
87:ACB4   8   8   RTL
```

### 87:ACB5

Activate variant 3.

```asm
; Source    M   X   Instruction       Interpretation
87:ACB5   8   8   INC $02           ; Mark the entry step complete.
87:ACB7   8   8   LDA #$05
87:ACB9   8   8   JSL $848F07       ; Select program five.
87:ACBD   8   8   JMP $ADD0         ; Submit the selection.
```

### 87:ACC0

Variant 3 retires when the cue count clears.

```asm
; Source    M   X   Instruction       Interpretation
87:ACC0   8   8   LDA $1F3C
87:ACC3   8   8   BNE $87:ACC9      ; Any nonzero count keeps this actor running.
87:ACC5   8   8   JML $828398       ; Zero clears it regardless of the task handle.
```

### 87:ACC9

Variant 3 updates while the cue is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
87:ACC9   8   8   LDA $1F3D
87:ACCC   8   8   BNE $87:ACB7      ; Restart on every nonzero hold.
87:ACCE   8   8   JSL $848EEA       ; Advance only with a clear hold.
87:ACD2   8   8   JMP $ADD0         ; Submit this visit.
```

### 87:ACD5

Variant 4 requires exact cue three.

```asm
; Source    M   X   Instruction       Interpretation
87:ACD5   8   8   LDX $02
87:ACD7   8   8   BNE $87:ACEC      ; An active instance checks for cue five.
87:ACD9   8   8   LDA $1F3C
87:ACDC   8   8   CMP #$03
87:ACDE   8   8   BEQ $87:ACE1      ; Wait on any other cue while inactive.
87:ACE0   8   8   RTL
```

### 87:ACE1

Start variant 4.

```asm
; Source    M   X   Instruction       Interpretation
87:ACE1   8   8   INC $02           ; Set the active marker.
87:ACE3   8   8   LDA #$05
87:ACE5   8   8   JSL $848F07       ; Select program five.
87:ACE9   8   8   JMP $ADD0         ; Submit on activation.
```

### 87:ACEC

Retire variant 4 on exact cue five.

```asm
; Source    M   X   Instruction       Interpretation
87:ACEC   8   8   LDA $1F3C
87:ACEF   8   8   CMP #$05
87:ACF1   8   8   BNE $87:ACF7      ; Other counts continue to the hold test.
87:ACF3   8   8   JML $828398       ; Cue five clears the slot.
```

### 87:ACF7

Advance variant 4 or restart its active selection.

```asm
; Source    M   X   Instruction       Interpretation
87:ACF7   8   8   LDA $1F3D
87:ACFA   8   8   BNE $87:ACE3      ; Return to the program selection on nonzero hold.
87:ACFC   8   8   JSL $848EEA       ; Advance while the hold is clear.
87:AD00   8   8   JMP $ADD0         ; Submit the current state.
```

### 87:AD03

Variants 5 and 8 wait for any nonzero cue.

```asm
; Source    M   X   Instruction       Interpretation
87:AD03   8   8   LDX $02
87:AD05   8   8   BNE $87:AD18      ; Skip setup on active visits.
87:AD07   8   8   LDA $1F3C
87:AD0A   8   8   BNE $87:AD0D      ; The initial cue need only be nonzero.
87:AD0C   8   8   RTL
```

### 87:AD0D

Start variants 5 and 8.

```asm
; Source    M   X   Instruction       Interpretation
87:AD0D   8   8   INC $02           ; Mark the entry step complete.
87:AD0F   8   8   LDA #$05
87:AD11   8   8   JSL $848F07       ; Select program five.
87:AD15   8   8   JMP $ADD0         ; Submit without checking the end cue on this visit.
```

### 87:AD18

Variants 5 and 8 stop at cue two.

```asm
; Source    M   X   Instruction       Interpretation
87:AD18   8   8   LDA $1F3C
87:AD1B   8   8   CMP #$02
87:AD1D   8   8   BNE $87:AD23      ; Continue at other counts.
87:AD1F   8   8   JML $828398       ; Remove the record at exactly two.
```

### 87:AD23

Apply the shared hold rule for variants 5 and 8.

```asm
; Source    M   X   Instruction       Interpretation
87:AD23   8   8   LDA $1F3D
87:AD26   8   8   BNE $87:AD0F      ; A nonzero hold selects program five again.
87:AD28   8   8   JSL $848EEA       ; Otherwise advance.
87:AD2C   8   8   JMP $ADD0         ; Submit the result.
```

### 87:AD2F

Variant 6 waits for a nonzero cue.

```asm
; Source    M   X   Instruction       Interpretation
87:AD2F   8   8   LDX $02
87:AD31   8   8   BNE $87:AD49      ; An active record skips initialization.
87:AD33   8   8   LDA $1F3C
87:AD36   8   8   BNE $87:AD39      ; A zero count delays activation.
87:AD38   8   8   RTL
```

### 87:AD39

Save the initial hold state for variant 6.

```asm
; Source    M   X   Instruction       Interpretation
87:AD39   8   8   INC $02
87:AD3B   8   8   LDA $1F3D
87:AD3E   8   8   STA $33           ; Remember the entire hold byte, not only its low bit.
87:AD40   8   8   LDA #$07
87:AD42   8   8   JSL $848F07       ; Select program seven.
87:AD46   8   8   JMP $ADD0         ; Submit without advancing on this first entry.
```

### 87:AD49

Cue two takes precedence over hold changes.

```asm
; Source    M   X   Instruction       Interpretation
87:AD49   8   8   LDA $1F3C
87:AD4C   8   8   CMP #$02
87:AD4E   8   8   BNE $87:AD54      ; Other values continue to the change test.
87:AD50   8   8   JML $828398       ; Release on cue two.
```

### 87:AD54

The previous hold byte chooses the new program.

```asm
; Source    M   X   Instruction       Interpretation
87:AD54   8   8   LDA $1F3D
87:AD57   8   8   CMP $33
87:AD59   8   8   BEQ $87:AD6D      ; If unchanged, skip reselection but still advance.
87:AD5B   8   8   LDA $33
87:AD5D   8   8   BNE $87:AD67      ; A previous nonzero byte selects seven, even on a nonzero-to-nonzero change.
87:AD5F   8   8   LDA #$06
87:AD61   8   8   JSL $848F07       ; Select six only on a transition away from zero.
87:AD65   8   8   BRA $87:AD6D      ; Both restart paths advance on this same visit.
```

### 87:AD67

Advance and remember the latest byte.

```asm
; Source    M   X   Instruction       Interpretation
87:AD67   8   8   LDA #$07
87:AD69   8   8   JSL $848F07       ; Choose seven when the prior hold was nonzero.
87:AD6D   8   8   JSL $848EEA       ; Advance also after either reselection.
87:AD71   8   8   LDA $1F3D
87:AD74   8   8   STA $33           ; Cache the latest hold for the next update.
87:AD76   8   8   JMP $ADD0         ; Submit the result.
```

### 87:AD79

Variant 7 has a four-word step table.

```asm
; Source    M   X   Instruction       Interpretation
87:AD79   8   8   LDX $02
87:AD7B   8   8   JMP ($AD7E,X)     ; Offsets zero, two, four and six address the four stages.
```

### 87:AD86

Wait for the first nonzero cue.

```asm
; Source    M   X   Instruction       Interpretation
87:AD86   8   8   LDA $1F3C
87:AD89   8   8   BNE $87:AD8C      ; Any nonzero cue starts the first interval.
87:AD8B   8   8   RTL
```

### 87:AD8C

Activate the first interval.

```asm
; Source    M   X   Instruction       Interpretation
87:AD8C   8   8   LDA #$02
87:AD8E   8   8   STA $02           ; Set step two.
87:AD90   8   8   LDA #$02
87:AD92   8   8   JSL $848F07       ; Select program two.
87:AD96   8   8   JMP $ADD0         ; Submit the new selection.
```

### 87:AD99

Cue two schedules a gap in submissions.

```asm
; Source    M   X   Instruction       Interpretation
87:AD99   8   8   LDA $1F3C
87:AD9C   8   8   CMP #$02
87:AD9E   8   8   BNE $87:ADA4      ; While the cue differs, continue submitting the current selection.
87:ADA0   8   8   LDA #$04
87:ADA2   8   8   STA $02           ; Enter step four, but still submit once on this transition.
87:ADA4   8   8   JML $8280B4       ; No animation advance here.
```

### 87:ADA8

In the gap, wait specifically for cue six.

```asm
; Source    M   X   Instruction       Interpretation
87:ADA8   8   8   LDA $1F3C
87:ADAB   8   8   CMP #$06
87:ADAD   8   8   BNE $87:ADBC      ; Any other value returns with the slot still occupied.
87:ADAF   8   8   LDA #$06
87:ADB1   8   8   STA $02           ; Advance to the last step.
87:ADB3   8   8   LDA #$02
87:ADB5   8   8   JSL $848F07       ; Reselect program two.
87:ADB9   8   8   JMP $ADD0         ; Resume submission.
```

### 87:ADBC

Do not free the actor during the gap.

```asm
; Source    M   X   Instruction       Interpretation
87:ADBC   8   8   RTL               ; Return without requesting presentation.
```

### 87:ADBD

Cue seven ends the final interval.

```asm
; Source    M   X   Instruction       Interpretation
87:ADBD   8   8   LDA $1F3C
87:ADC0   8   8   CMP #$07
87:ADC2   8   8   BNE $87:ADC8      ; Otherwise submit without advancing.
87:ADC4   8   8   JML $828398       ; Clear the actor at cue seven.
```

### 87:ADC8

Retain the final selection.

```asm
; Source    M   X   Instruction       Interpretation
87:ADC8   8   8   JML $8280B4       ; Enter the common display tail directly.
```

### 87:ADCC

Primary mode four provides unconditional cleanup.

```asm
; Source    M   X   Instruction       Interpretation
87:ADCC   8   8   JML $828398       ; Release the current record. No ordinary variant path here sets primary mode four.
```

### 87:ADD0

Common completion after a selection or advance.

```asm
; Source    M   X   Instruction       Interpretation
87:ADD0   8   8   JSL $848FCA       ; Service the pending change before submission.
87:ADD4   8   8   JML $8280B4       ; Tail-call the visibility and display routine.
```

### 80:E7C3

The text task dispatches operations using a separate word table.

```asm
; Source    M   X   Instruction       Interpretation
80:E7C3   8   8   BIT #$40
80:E7C5   8   8   BNE $80:E7E4      ; This table applies only on the clear bit-six path.
80:E7C7   8   8   AND #$0F
80:E7C9   8   8   ASL A
80:E7CA   8   8   TAX               ; Use twice the low nibble as a byte offset.
80:E7CB   8   8   JMP ($E7CE,X)     ; The directory includes a cue increment at offset $14 and the closing path at offset four.
```

### 80:E98B

Advance a cue through the text task.

```asm
; Source    M   X   Instruction       Interpretation
80:E98B   8   8   INC $1F3C         ; Increment the shared cue byte.
80:E98E   8   8   JSR $8100         ; Yield through the scheduler.
80:E991   8   8   JMP $E6FF         ; Continue processing after the yield.
```

### 80:E83C

Closing the dialogue changes three shared bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:E83C   8   8   STZ $0060         ; Clear the active text task handle.
80:E83F   8   8   STZ $1F3C         ; Reset the cue count used by variant 3.
80:E842   8   8   LDA #$01
80:E844   8   8   STA $1F3D         ; Leave hold one on shutdown.
80:E847   8   8   JMP $80F8         ; Exit through task cleanup.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `docs/parity/x1-intro/dialogue-portraits.md`
- `XSharp.Tests/X1IntroPortraitTests.cs`
- `XSharp/Engine/Players/X1CapsuleDialogueTextControl.cs`
- `XSharp/Engine/Players/X1CapsuleDialogueWindowControl.cs`
- `tools/parity/test_x1_road_readers.py`

## Open questions

- The five producers are verified code paths. Their complete calling scenes and actual slot order under contention were not measured. The same ID literal at $82:E1BD follows $82:82D3, which uses the different $1928 pool. It is excluded from this actor's producers.
- At $88:96E3 with +$33 set to one, the carrier enters step $18 even if $83:F74A cannot reserve an effect. In the probe successful allocation of $2A at $1928 sets bit 7 of $1F2C and publishes $2A in $1F3B. Zero, one or two enemy vacancies give exactly that many portraits independently. On a later call $88:970E waits on a negative status even when inherited from a prior task. With no effect and clear status it sets outer phase four. This does not measure a complete dialogue task or cue sequence.
- No character identity is assumed for variants 3 through 9. No rendering, animation content, task pacing or runtime comparison was performed. The common data-bank assumption is $86. The main and variant jump tables instead use the program bank $87.
- The carrier pair at file $034B0E and alternate pair at $035800 are tested with zero, one and two free headers. The initialization probe injects variants 0–9 into an active $3C slot with camera (7424,256), nonzero fractions and a seeded WRAM attribute. It stops at $87:ABF5. The data union $86:D176–D19D (file $035176–3519D) spans 40 bytes including the overlap at $D18A. See test_pair_capacity_is_independent_of_effect_capacity, test_second_pair_producer_stops_after_failure and test_variant_coordinate_words_and_overlapping_mask_byte.
