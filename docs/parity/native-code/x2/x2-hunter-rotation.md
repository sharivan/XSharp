# X2 — Stage selection, X-Hunter rotation and room admission

The map controller uses D=$1E58. It counts bit 6 in eight weapon records, waits for three indicator handshakes and normalizes the three hunter bytes. Entries rotate on the selection screen in reverse slot order. A fresh assignment at exactly two acquired weapons uses the values 8, 3, 6 as search seeds. It advances before accepting a stage. A door later searches in ascending slot order. A negative first match blocks admission even when a later match has its high bit clear.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Map controller D=$1E58 | +$01 | 1 | Even phase byte. Offset six covers the three marker requests and placement update. | `00:BC6E`, `00:BE6D` |
| Map controller D=$1E58 | +$02 | 1 | Offset zero resets. Two posts a request and four waits. | `00:BE29`, `00:BE3D`, `00:BE51` |
| Map controller D=$1E58 | +$27 | 1 | Next marker number from zero through two. Three finishes the pass. | `00:BEB9`, `00:BE34`, `00:BE49` |
| Map controller D=$1E58 | +$2C | 1 | Count of acquired weapons, zero through eight. | `2A:ABB2`, `2A:ABEE`, `2A:AC40` |
| Map controller D=$1E58 | +$2E | 1 | Nonzero only on the fresh two-weapon placement path within the reviewed code. | `00:BD41`, `2A:AC20`, `2A:AC62`, `2A:ACA5` |
| Map controller D=$1E58 | +$2F | 2 | Index scratch during tagging, later two excluded stage numbers for the last search. | `2A:ABC8`, `2A:AC85`, `2A:ACD1`, `2A:ACE2`, `2A:ACE6` |
| Map controller D=$1E58 | +$31 | 1 | Uncleared stages minus successful assignments so far. | `2A:ABF0`, `2A:AC5E`, `2A:ACA3`, `2A:ACF3` |
| WRAM | $1F54 | 3 | Marker flags, one byte per hunter. Each request waits for the corresponding byte to clear. | `00:BE38`, `00:BE42`, `00:BEBD` |
| WRAM | $1FBB | 16 | Eight two-byte weapon records. Bit six of the first byte supplies V for BIT. | `2A:ABA8`, `2A:ABD6`, `2A:AC50` |
| WRAM | $1FD6 | 3 | Stages in the low nibbles of three hunter records. Bit seven marks a recovered part. Rotation strips the stage when recovered. The door compares the nibble first. | `00:BE56`, `00:BE61`, `2A:AC13`, `2A:AC18`, `2A:AC1D`, `04:BE6B`, `04:BE76`, `04:BE81`, `01:DF89` |
| WRAM | $1FAD | 1 | Stage number compared against each slot. | `04:BE70`, `04:BE7B`, `04:BE86` |
| ROM bank $06 | $9977 | 8 | Offsets 04 0A 02 0E 0C 00 08 06 in stage order. Add them to $1FBB. Equal to the eight stage offsets starting at $06:9BA3 in the exit test. | `2A:ABD3`, `2A:AC2D`, `2A:AC4C`, `2A:AC6D`, `2A:AC8D`, `2A:ACB2`, `2A:ACD9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:BC8E` | `9C BC` | `00` | `00:BC9C` | `00:BC70` | Primary dispatch word for initialization. |
| `00:BC94` | `25 BE` | `00` | `00:BE25` | `00:BC70` | Phase six of the main selector. |
| `00:BC96` | `74 BE` | `00` | `00:BE74` | `00:BC70` | Phase eight after assignment. |
| `00:BE2E` | `B9 BE` | `00` | `00:BEB9` | `00:BE2B` | Subphase zero clears the flags. |
| `00:BE30` | `34 BE` | `00` | `00:BE34` | `00:BE2B` | Subphase two posts the next request. |
| `00:BE32` | `40 BE` | `00` | `00:BE40` | `00:BE2B` | Subphase four waits for completion. |
| `00:BD26` | `A2 AB 2A` | encoded | `2A:ABA2` | `00:BD25` | Long call to count acquired weapons. |
| `00:BD4C` | `B7 AB 2A` | encoded | `2A:ABB7` | `00:BD4B` | Long call to tag the outgoing markers. |
| `00:BE68` | `EB AB 2A` | encoded | `2A:ABEB` | `00:BE67` | Long call to rotate stage assignments. |
| `01:DF7E` | `69 BE 04` | encoded | `04:BE69` | `01:DF7D` | Long call to resolve the first matching slot. |
| `2A:ABD4` | `77 99` | `06` | `06:9977` | `2A:ABD3` | Near indexed data operand. DBR selects the eight-entry weapon offset table. |
| `2A:AC2E` | `77 99` | `06` | `06:9977` | `2A:AC2D` | Near indexed data operand. DBR selects the eight-entry weapon offset table. |
| `2A:AC4D` | `77 99` | `06` | `06:9977` | `2A:AC4C` | Near indexed data operand. DBR selects the eight-entry weapon offset table. |
| `2A:AC6E` | `77 99` | `06` | `06:9977` | `2A:AC6D` | Near indexed data operand. DBR selects the eight-entry weapon offset table. |
| `2A:AC8E` | `77 99` | `06` | `06:9977` | `2A:AC8D` | Near indexed data operand. DBR selects the eight-entry weapon offset table. |
| `2A:ACB3` | `77 99` | `06` | `06:9977` | `2A:ACB2` | Near indexed data operand. DBR selects the eight-entry weapon offset table. |
| `2A:ACDA` | `77 99` | `06` | `06:9977` | `2A:ACD9` | Near indexed data operand. DBR selects the eight-entry weapon offset table. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9977` | `031977` | `2A:AC4C` | 8 | 1 | 1 | 8 | Eight stage-to-weapon byte offsets for the forward scan. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8038

Select the data bank used by the indexed stage lookup.

```asm
; Source    M   X   Instruction       Interpretation
00:8038   8   8   LDA #$06          ; Read absolute tables in bank 06. The long call changes the program bank independently.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Load DBR from the saved byte.
```

### 00:BC69

Enter the map controller with byte-wide registers.

```asm
; Source    M   X   Instruction       Interpretation
00:BC69   8   8   PHD               ; Save the previous direct page.
00:BC6A   8   8   PEA $1E58         ; The controller record starts at $1E58.
00:BC6D   8   8   PLD
00:BC6E   8   8   LDX $01
00:BC70   8   8   JSR ($BC8E,X)     ; Index seven near words by the even phase at +01.
00:BC73   8   8   PLD               ; Restore the caller direct page.
```

### 00:BD20

Count acquired weapons while initializing the selector.

```asm
; Source    M   X   Instruction       Interpretation
00:BD20   8   8   LDA $1FD5         ; Restore the previous cursor index.
00:BD23   8   8   STA $29
00:BD25   8   8   JSL $2AABA2       ; The helper writes +2C and returns the comparison with eight.
00:BD29   8   8   BEQ $00:BD33      ; Skip the usual branch when all weapons are available.
```

### 00:BD3D

Reset assignment scratch and prepare the three outgoing markers.

```asm
; Source    M   X   Instruction       Interpretation
00:BD3D   8   8   LDA #$FF
00:BD3F   8   8   STA $2A
00:BD41   8   8   STZ $2E           ; Zero +2E. The two-weapon initialization path will replace it with six.
00:BD43   8   8   STZ $2B
00:BD45   8   8   STZ $1F57
00:BD48   8   8   STZ $1F58
00:BD4B   8   8   JSL $2AABB7       ; Normalize transition bits and tag hunters whose current stage is cleared.
00:BD4F   8   8   LDA #$80
00:BD51   8   8   JSR $BECB         ; Run the helper for values $80, $81 and $82.
00:BD54   8   8   INC A
00:BD55   8   8   CMP #$83
00:BD57   8   8   BNE $00:BD51
00:BD59   8   8   LDA #$02
00:BD5B   8   8   STA $01           ; Enter phase two.
00:BD5D   8   8   STZ $02
00:BD5F   8   8   STZ $03
00:BD61   8   8   RTS
```

### 00:BE25

Process map phase six.

```asm
; Source    M   X   Instruction       Interpretation
00:BE25   8   8   JSL $2AB275       ; Update the marker controller before selecting the next handshake.
00:BE29   8   8   LDX $02
00:BE2B   8   8   JMP ($BE2E,X)     ; Index by +02. This jump keeps the outer return address.
```

### 00:BEB9

Initialize the marker pass.

```asm
; Source    M   X   Instruction       Interpretation
00:BEB9   8   8   STZ $27           ; Begin at slot zero.
00:BEBB   8   8   LDX #$02
00:BEBD   8   8   STZ $1F54,X       ; Clear the flags at $1F54 through $1F56.
00:BEC0   8   8   DEX
00:BEC1   8   8   BPL $00:BEBD
00:BEC3   8   8   STZ $1F57
00:BEC6   8   8   LDA #$02
00:BEC8   8   8   STA $02           ; Select request mode.
00:BECA   8   8   RTS
```

### 00:BE34

Request one marker transition.

```asm
; Source    M   X   Instruction       Interpretation
00:BE34   8   8   LDX $27           ; Use the marker number at +27.
00:BE36   8   8   LDA #$01
00:BE38   8   8   STA $1F54,X       ; Write one to the per-slot handshake flag.
00:BE3B   8   8   LDA #$04
00:BE3D   8   8   STA $02           ; Wait for acknowledgement in mode four.
00:BE3F   8   8   RTS
```

### 00:BE40

Poll acknowledgement.

```asm
; Source    M   X   Instruction       Interpretation
00:BE40   8   8   LDX $27
00:BE42   8   8   LDA $1F54,X       ; A nonzero flag stalls advancement for this slot.
00:BE45   8   8   BEQ $00:BE48      ; Advance only once the flag clears.
00:BE47   8   8   RTS
```

### 00:BE48

Repeat for a total of three slots.

```asm
; Source    M   X   Instruction       Interpretation
00:BE48   8   8   INX
00:BE49   8   8   STX $27
00:BE4B   8   8   CPX #$03          ; The first out-of-range index is three.
00:BE4D   8   8   BCS $00:BE54      ; After the third acknowledgement normalize all three statuses.
00:BE4F   8   8   LDA #$02
00:BE51   8   8   STA $02
00:BE53   8   8   RTS
```

### 00:BE54

Remove temporary upper bits from unresolved hunters.

```asm
; Source    M   X   Instruction       Interpretation
00:BE54   8   8   LDX #$02
00:BE56   8   8   LDA $1FD6,X       ; Visit index two first.
00:BE59   8   8   BMI $00:BE5F      ; Bit seven denotes a recovered part.
00:BE5B   8   8   AND #$0F          ; Otherwise preserve only the four-bit stage number.
00:BE5D   8   8   BRA $00:BE61
```

### 00:BE5F

Recovered records lose the old stage before rotation.

```asm
; Source    M   X   Instruction       Interpretation
00:BE5F   8   8   LDA #$80          ; Canonical recovered value has stage zero.
00:BE61   8   8   STA $1FD6,X       ; All paths store here.
00:BE64   8   8   DEX
00:BE65   8   8   BPL $00:BE56
00:BE67   8   8   JSL $2AABEB       ; Update the three placements once per completed pass.
00:BE6B   8   8   LDA #$08
00:BE6D   8   8   STA $01           ; Phase eight starts with both subordinate states zero.
00:BE6F   8   8   STZ $02
00:BE71   8   8   STZ $03
00:BE73   8   8   RTS
```

### 2A:ABA2

Count acquired weapons, independently of ammunition.

```asm
; Source    M   X   Instruction       Interpretation
2A:ABA2   8   8   SEP #$30          ; Set M and X to eight bits.
2A:ABA4   8   8   LDA #$00
2A:ABA6   8   8   LDX #$0E          ; Eight records indexed by offsets $0E down to zero.
2A:ABA8   8   8   BIT $1FBB,X       ; BIT copies bit six of the low byte into V.
2A:ABAB   8   8   BVC $2A:ABAE      ; Without bit six, skip the increment.
2A:ABAD   8   8   INC A
2A:ABAE   8   8   DEX
2A:ABAF   8   8   DEX
2A:ABB0   8   8   BPL $2A:ABA8
2A:ABB2   8   8   STA $2C           ; Cache the count in the map record.
2A:ABB4   8   8   CMP #$08          ; Return Z set for a complete set.
2A:ABB6   8   8   RTL
```

### 2A:ABB7

Clean transient flags and tag hunters assigned to cleared stages.

```asm
; Source    M   X   Instruction       Interpretation
2A:ABB7   8   8   SEP #$30
2A:ABB9   8   8   LDX #$02
2A:ABBB   8   8   LDA $1FD6,X
2A:ABBE   8   8   AND #$CF          ; Clear bits four and five. Preserve bit six at this step.
2A:ABC0   8   8   STA $1FD6,X
2A:ABC3   8   8   DEX
2A:ABC4   8   8   BPL $2A:ABBB
2A:ABC6   8   8   LDX #$02
2A:ABC8   8   8   STX $2F           ; Save the hunter index because X will index weapon flags.
2A:ABCA   8   8   LDA $1FD6,X
2A:ABCD   8   8   BEQ $2A:ABE5      ; Zero entries have no assignment.
2A:ABCF   8   8   BMI $2A:ABE5      ; Negative values skip tagging.
2A:ABD1   8   8   DEC A             ; Subtract one from the stored byte before indexing.
2A:ABD2   8   8   TAY
2A:ABD3   8   8   LDX $9977,Y       ; Load the weapon offset from $06:9977 plus Y.
2A:ABD6   8   8   BIT $1FBB,X
2A:ABD9   8   8   BVC $2A:ABE5      ; Skip an uncleared stage.
2A:ABDB   8   8   LDX $2F
2A:ABDD   8   8   LDA $1FD6,X
2A:ABE0   8   8   ORA #$40          ; Set bit six in the previous position for the marker pass.
2A:ABE2   8   8   STA $1FD6,X
2A:ABE5   8   8   LDX $2F
2A:ABE7   8   8   DEX
2A:ABE8   8   8   BPL $2A:ABC8
2A:ABEA   8   8   RTL
```

### 2A:ABEB

Compute the remaining stage count and the admission threshold.

```asm
; Source    M   X   Instruction       Interpretation
2A:ABEB   8   8   LDA #$08          ; Subtract the acquisition count from eight.
2A:ABED   8   8   SEC
2A:ABEE   8   8   SBC $2C
2A:ABF0   8   8   STA $31           ; Scratch +31 tracks remaining slots.
2A:ABF2   8   8   LDA $2C
2A:ABF4   8   8   CMP #$03
2A:ABF6   8   8   BCS $2A:AC24      ; Three or more skips the initial assignment.
2A:ABF8   8   8   CMP #$02
2A:ABFA   8   8   BEQ $2A:AC06      ; Exactly two needs a check for pre-existing placements.
2A:ABFC   8   8   STZ $1FD8         ; Below two the routine zeros all three records.
2A:ABFF   8   8   STZ $1FD7
2A:AC02   8   8   STZ $1FD6
2A:AC05   8   8   RTL
```

### 2A:AC06

Seed the first placement only if all three records are zero.

```asm
; Source    M   X   Instruction       Interpretation
2A:AC06   8   8   LDA $1FD8
2A:AC09   8   8   ORA $1FD7
2A:AC0C   8   8   ORA $1FD6
2A:AC0F   8   8   BNE $2A:AC24      ; A previous assignment or recovered part takes the ordinary path.
2A:AC11   8   8   LDA #$08
2A:AC13   8   8   STA $1FD6         ; Index zero gets seed eight.
2A:AC16   8   8   LDA #$03
2A:AC18   8   8   STA $1FD7         ; Index one gets seed three.
2A:AC1B   8   8   LDA #$06
2A:AC1D   8   8   STA $1FD8         ; Index two gets seed six.
2A:AC20   8   8   STA $2E           ; A nonzero scratch byte bypasses the current-stage rejection for all three searches.
2A:AC22   8   8   BRA $2A:AC40      ; Jump directly to the first forward search.
```

### 2A:AC24

Test the previous assignment of index two.

```asm
; Source    M   X   Instruction       Interpretation
2A:AC24   8   8   LDA $1FD8
2A:AC27   8   8   BEQ $2A:AC60      ; Zero and recovered slots skip the search without consuming capacity.
2A:AC29   8   8   BMI $2A:AC60
2A:AC2B   8   8   DEC A
2A:AC2C   8   8   TAY
2A:AC2D   8   8   LDX $9977,Y       ; Translate one-based stage to a byte offset into the weapon pairs.
2A:AC30   8   8   BIT $1FBB,X
2A:AC33   8   8   BVS $2A:AC3B      ; Clearing the occupied stage removes this hunter.
2A:AC35   8   8   LDA $2C
2A:AC37   8   8   CMP #$08
2A:AC39   8   8   BCC $2A:AC40      ; All eight weapons also removes it.
2A:AC3B   8   8   STZ $1FD8         ; Store the inactive value.
2A:AC3E   8   8   BRA $2A:AC60
```

### 2A:AC40

Choose the next available stage for index two.

```asm
; Source    M   X   Instruction       Interpretation
2A:AC40   8   8   LDA $2C
2A:AC42   8   8   CMP #$07
2A:AC44   8   8   BEQ $2A:AC5E      ; When seven weapons have been acquired the remaining occupied stage is kept in place.
2A:AC46   8   8   LDA $1FD8
2A:AC49   8   8   AND #$07          ; Current stage modulo eight indexes the following candidate.
2A:AC4B   8   8   TAY
2A:AC4C   8   8   LDX $9977,Y       ; Y is zero-based for the lookup.
2A:AC4F   8   8   INY               ; Convert the candidate to a stage number before testing its slot.
2A:AC50   8   8   BIT $1FBB,X
2A:AC53   8   8   BVC $2A:AC5B      ; Use the first candidate whose bit six is clear.
2A:AC55   8   8   TYA
2A:AC56   8   8   AND #$07          ; Wrap after stage eight.
2A:AC58   8   8   TAY
2A:AC59   8   8   BRA $2A:AC4C
```

### 2A:AC5B

Account for index two and reject invalid assignments of index one.

```asm
; Source    M   X   Instruction       Interpretation
2A:AC5B   8   8   STY $1FD8         ; Commit the one-based candidate.
2A:AC5E   8   8   DEC $31           ; The seven-weapon shortcut also consumes one position.
2A:AC60   8   8   LDA $2E
2A:AC62   8   8   BNE $2A:AC80      ; First allocation bypasses rejection.
2A:AC64   8   8   LDA $1FD7
2A:AC67   8   8   BEQ $2A:ACA5      ; Skip inactive or recovered entries.
2A:AC69   8   8   BMI $2A:ACA5
2A:AC6B   8   8   DEC A
2A:AC6C   8   8   TAY
2A:AC6D   8   8   LDX $9977,Y
2A:AC70   8   8   BIT $1FBB,X
2A:AC73   8   8   BVS $2A:AC7B      ; Cleared stages remove the previous assignment.
2A:AC75   8   8   LDA $31
2A:AC77   8   8   BEQ $2A:AC7B      ; Require positive remaining capacity.
2A:AC79   8   8   BPL $2A:AC80
2A:AC7B   8   8   STZ $1FD7         ; Retire a rejected slot.
2A:AC7E   8   8   BRA $2A:ACA5      ; Skip both the candidate loop and its capacity decrement. Continue at $2A:ACA5 to check slot zero.
```

### 2A:AC80

Search for index one while excluding index two.

```asm
; Source    M   X   Instruction       Interpretation
2A:AC80   8   8   LDA $1FD8
2A:AC83   8   8   AND #$0F          ; Remember only the new stage nibble of index two.
2A:AC85   8   8   STA $2F
2A:AC87   8   8   LDA $1FD7
2A:AC8A   8   8   AND #$07
2A:AC8C   8   8   TAY
2A:AC8D   8   8   LDX $9977,Y       ; Translate the next candidate.
2A:AC90   8   8   INY
2A:AC91   8   8   BIT $1FBB,X
2A:AC94   8   8   BVS $2A:AC9A      ; Skip a cleared stage.
2A:AC96   8   8   CPY $2F           ; Also skip the stage already used by index two.
2A:AC98   8   8   BNE $2A:ACA0
2A:AC9A   8   8   TYA
2A:AC9B   8   8   AND #$07          ; Continue cyclically if either exclusion applies.
2A:AC9D   8   8   TAY
2A:AC9E   8   8   BRA $2A:AC8D
```

### 2A:ACA0

Consume capacity for index one and check the final hunter.

```asm
; Source    M   X   Instruction       Interpretation
2A:ACA0   8   8   STY $1FD7         ; Commit index one and decrement the remaining room count.
2A:ACA3   8   8   DEC $31
2A:ACA5   8   8   LDA $2E
2A:ACA7   8   8   BNE $2A:ACC5      ; First allocation skips the current-stage test.
2A:ACA9   8   8   LDA $1FD6
2A:ACAC   8   8   BEQ $2A:ACF5      ; Inactive and recovered slots leave immediately.
2A:ACAE   8   8   BMI $2A:ACF5
2A:ACB0   8   8   DEC A
2A:ACB1   8   8   TAY
2A:ACB2   8   8   LDX $9977,Y
2A:ACB5   8   8   BIT $1FBB,X
2A:ACB8   8   8   BVS $2A:ACC0      ; Drop a hunter whose stage has been cleared.
2A:ACBA   8   8   LDA $31
2A:ACBC   8   8   BEQ $2A:ACC0
2A:ACBE   8   8   BPL $2A:ACC5      ; Only positive capacity proceeds to search.
2A:ACC0   8   8   STZ $1FD6         ; Clear the stage on rejection.
2A:ACC3   8   8   BRA $2A:ACF5
```

### 2A:ACC5

Reserve both occupied stages while rotating index zero.

```asm
; Source    M   X   Instruction       Interpretation
2A:ACC5   8   8   LDA $1FD8         ; Save the stage of index two.
2A:ACC8   8   8   AND #$0F
2A:ACCA   8   8   STA $2F
2A:ACCC   8   8   LDA $1FD7         ; Save the stage of index one.
2A:ACCF   8   8   AND #$0F
2A:ACD1   8   8   STA $30
2A:ACD3   8   8   LDA $1FD6
2A:ACD6   8   8   AND #$07
2A:ACD8   8   8   TAY
2A:ACD9   8   8   LDX $9977,Y       ; The same byte table selects the weapon flag to test.
2A:ACDC   8   8   INY
2A:ACDD   8   8   BIT $1FBB,X
2A:ACE0   8   8   BVS $2A:ACEA      ; Reject cleared candidates.
2A:ACE2   8   8   CPY $2F           ; Reject the stage of index two.
2A:ACE4   8   8   BEQ $2A:ACEA
2A:ACE6   8   8   CPY $30           ; Reject the stage of index one.
2A:ACE8   8   8   BNE $2A:ACF0
2A:ACEA   8   8   TYA
2A:ACEB   8   8   AND #$07          ; Wrap to the next stage.
2A:ACED   8   8   TAY
2A:ACEE   8   8   BRA $2A:ACD9
```

### 2A:ACF0

Finish the phase-six helper.

```asm
; Source    M   X   Instruction       Interpretation
2A:ACF0   8   8   STY $1FD6         ; Write index zero and consume its place.
2A:ACF3   8   8   DEC $31
2A:ACF5   8   8   RTL               ; Return to $00:BE6B.
```

### 04:BE69

Resolve the first stage match for an encounter or door.

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8   8   LDY #$00          ; Start at index zero, the last record to rotate.
04:BE6B   8   8   LDA $1FD6
04:BE6E   8   8   AND #$0F          ; Compare only the low nibble with the current stage.
04:BE70   8   8   CMP $1FAD
04:BE73   8   8   BEQ $04:BE8D      ; Stop on the first match even if that record has its recovered bit set.
04:BE75   8   8   INY
04:BE76   8   8   LDA $1FD7
04:BE79   8   8   AND #$0F
04:BE7B   8   8   CMP $1FAD
04:BE7E   8   8   BEQ $04:BE8D      ; Index one precedes index two.
04:BE80   8   8   INY
04:BE81   8   8   LDA $1FD8
04:BE84   8   8   AND #$0F
04:BE86   8   8   CMP $1FAD
04:BE89   8   8   BEQ $04:BE8D
04:BE8B   8   8   LDY #$FF          ; Return a negative sentinel for no match.
04:BE8D   8   8   TYA               ; Transfer Y to A and set the sign for BPL in the caller.
04:BE8E   8   8   RTL
```

### 01:DF77

Door admission at initialization.

```asm
; Source    M   X   Instruction       Interpretation
01:DF77   8   8   LDA $0A
01:DF79   8   8   CMP #$07
01:DF7B   8   8   BEQ $01:DF88      ; ID $07 keeps X=7 after TAX, so the same load then tests a separate record at $1FDD.
01:DF7D   8   8   JSL $04BE69       ; ID $11 selects a hunter, independently of the door tile pattern.
01:DF81   8   8   BPL $01:DF88      ; A nonnegative result continues to the high-bit check.
01:DF83   8   8   LDA #$0A
01:DF85   8   8   STA $01           ; Phase $0A retires the missing or rejected door.
01:DF87   8   8   RTS
```

### 01:DF88

Accept a matching hunter only while its part is outstanding.

```asm
; Source    M   X   Instruction       Interpretation
01:DF88   8   8   TAX
01:DF89   8   8   LDA $1FD6,X       ; Read the complete record at the index selected above.
01:DF8C   8   8   BMI $01:DF83      ; Bit seven takes the same exit as a missing hunter. No second search occurs.
01:DF8E   8   8   LDA #$02
01:DF90   8   8   STA $01           ; Select the contact phase.
01:DF92   8   8   LDX #$19
01:DF94   8   8   LDY #$1B
01:DF96   8   8   LDA $0A
01:DF98   8   8   CMP #$07
01:DF9A   8   8   BEQ $01:DFA0
01:DF9C   8   8   LDX #$56          ; Index $56 and family $4C select the room panel for this path.
01:DF9E   8   8   LDY #$4C
```

## Sources

- `XSharpShared/Engine/Menus/NativeStageExitRules.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `tools/parity/native_notes/x2-stage-select.json`
- `tools/parity/native_notes/x2-fortress-boss.json`
- `docs/parity/native-code/x2/x2-pool-f653-3d.md`
- `XSharp.Tests/NativeStageExitTests.cs`
- `tools/parity/test_x2_bank2a_map.py`

## Open questions

- The listing covers allocation and the subsequent admission test. It does not time the transfer to the fight, prove every visual state of the stage-select indicators or establish which externally supplied progress combinations are reachable.
- The stage search loops rely on a consistent count and on distinct occupied stages. No bound is inferred for deliberately inconsistent records. The native code skips recovered entries only after the pre-pass normalizes them.
- The branch at $2A:AC7E, file offset $152C7E, follows a rejected middle slot. The final slot still rotates. The regression compares 8,061 distinct inputs generated by adding one previously missing stage per clear, starting with three empty records. A second case may mark the assigned Hunter recovered before that clear when the stage has a static Hunter room. Stage three has no corresponding type-three $36 event in this revision. The test covers this specified model without claiming that all its inputs are playable. Repeating a cleared stage and losing a life mid-room are separate cases.
- The CPU count, tag pass, post-marker normalization and rotation agree with the independent cyclic selection over the remaining stages. There are 1,598 executions of the rejection branch in this set. The $06:9977 stage offsets match the eight values starting at $06:9BA3 and the order represented by NativeStageExitRules. That exit table and the saved ZeroParts flags do not supply the live marker phases.
- With stages one and two cleared the model and CPU assign stages (3,4,7). Clearing four without recovery sets the old middle label to $44. In the integrated probe, visit one runs $00:BC69 and each visit makes exactly one $00:D008 pass from $00:BC87. Requests on 39, 82 and 114 are acknowledged by $01:F47F on 80, 112 and 148. The following map visit 149 assigns (5,0,8). New requests on 151, 184 and 187 acknowledge with 1, $FF and 1 on 182, 185 and 228. Visit 259 enters phase ten. Both supplied clock bytes begin at one and presentation queues are drained externally.
- With the entire small pool occupied, $00:BD3D still finishes all three allocation attempts. A later marker request with no responder remains pending in a three-poll control. In contrast $00:BE85 does not advance its substep after allocation failure and succeeds once a slot is freed. Full occupancy in ordinary play remains unverified.
