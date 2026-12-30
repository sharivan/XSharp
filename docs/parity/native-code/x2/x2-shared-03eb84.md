# X2 — Opening trail, linked bike effects and release to Cannon Driver

Entry $03:EB84 at file $01EB84. M8/X8, DBR=$06 and D at a 32-byte small slot. The player creates ID $10 with action $0A and parameter $06 on eligible fourth ticks. Initialization consumes the parameter without moving or submitting. Five later visits move only X and advance the script before submission. A negative control loaded by the fifth advance still reaches the queue. The following visit clears the slot. The bike creates two more ID $10 records with action $08, which instead follows an owner word, submits first and advances last.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player D=$09D8 | +$1A | 2 | Signed speed in units of 1/256 pixel. Copied with a half-pixel reduction. | `08:AA46`, `08:AA4B` |
| Small effect D | +$02 | 1 | Action eight follows the bike, action ten advances the trail. | `2A:F666`, `08:AA41`, `03:EB03` |
| Small effect D | +$04 | 3 | X fraction followed by the little-endian integer. Both constructors leave the fraction alone. | `08:AA54`, `03:EB73`, `03:EB8C` |
| Small effect D | +$07 | 3 | Y fraction and integer. The trail does not use vertical velocity. | `08:AA5D`, `03:EB78` |
| Small effect D | +$0B | 1 | One-shot parameter indexing a four-byte resource row. | `08:AA35`, `2A:F661`, `03:EAC9`, `03:EACB` |
| Small effect D | +$0C | 2 | Owner direct page, used by the linked action only. | `2A:F671`, `03:EB5A` |
| Small effect D | +$0F | 1 | Control sign before the trail update. Follower handling delegates the sign to the script reader. | `03:EB84`, `03:EB80` |
| Small effect D | +$1A | 2 | Signed horizontal displacement, $0580 at player speed six and $0480 at speed five. | `08:AA4B`, `03:EB8C` |
| Bike addressed by X | +$00 | 2 | Test both bytes. Pending removal still passes on the publication visit. | `03:EB5C`, `03:EB5F` |
| Bike addressed by X | +$0A | 1 | Compare only the ID. The high parameter byte is discarded. | `03:EB65`, `03:EB6B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:EB10` | `58 EB` | `03` | `03:EB58` | `03:EB05` | Offset eight selects the linked check. |
| `03:EB12` | `84 EB` | `03` | `03:EB84` | `03:EB05` | Offset ten selects the horizontal trail. |
| `08:AA26` | `97 DA 00` | encoded | `00:DA97` | `08:AA25` | Periodic search. |
| `2A:F650` | `97 DA 00` | encoded | `00:DA97` | `2A:F64F` | Follower search. |
| `03:EB00` | `90 C6 08` | encoded | `08:C690` | `03:EAFF` | Script initialization. |
| `03:EB62` | `5C DB 00` | encoded | `00:DB5C` | `03:EB61` | Follower reset. |
| `03:EB7D` | `59 D8 00` | encoded | `00:D859` | `03:EB7C` | Follower display request. |
| `03:EB81` | `73 C6 08` | encoded | `08:C673` | `03:EB80` | Follower clock. |
| `03:EB89` | `5C DB 00` | encoded | `00:DB5C` | `03:EB88` | Trail reset. |
| `03:EB8D` | `E3 D9 00` | encoded | `00:D9E3` | `03:EB8C` | Horizontal integration. |
| `03:EB91` | `73 C6 08` | encoded | `08:C673` | `03:EB90` | Trail clock. |
| `03:EB95` | `59 D8 00` | encoded | `00:D859` | `03:EB94` | Trail display request. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:E807` | `036807` | `03:EAD0`, `03:EAF7`, `03:EAFC`, `03:EAF2` | 3 | 4 | 1 + 1 + 1 + 1 | 12 | Operand `06:E7EF`, first byte index 24. Parameters six through eight select resource, group, selector and routing. The scheduler probe uses DBR=$06 for all three reads of this table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:AA1E

Gate the periodic request with D=$09D8.

```asm
; Source    M   X   Instruction       Interpretation
08:AA1E   8   8   LDA $09CC         ; The scheduler incremented the byte at $00:CE8C.
08:AA21   8   8   AND #$03
08:AA23   8   8   BNE $08:AA60      ; Any nonzero low pair bypasses the search.
08:AA25   8   8   JSL $00DA97       ; Search forty small slots for a zero header word. M8/X16, Z set for success.
```

### 08:AA29

Construct a horizontal effect in the selected X16 slot.

```asm
; Source    M   X   Instruction       Interpretation
08:AA29   8  16   BNE $08:AA60      ; On failure only the width reset and RTS remain.
08:AA2B   8  16   INC $0000,X
08:AA2E   8  16   LDA #$10
08:AA30   8  16   STA $000A,X       ; Write ID $10 into the small slot.
08:AA33   8  16   LDA #$06
08:AA35   8  16   STA $000B,X       ; Set parameter six for the first visit.
08:AA38   8  16   LDA $69
08:AA3A   8  16   ORA #$20
08:AA3C   8  16   STA $0011,X       ; Copy player +$69 OR $20. Setup may still replace the low nibble.
08:AA3F   8  16   LDA #$0A
08:AA41   8  16   STA $0002,X       ; Action $0A is an even byte displacement.
08:AA44   8  16   REP #$21          ; Clear carry and widen A, with X already sixteen bits.
08:AA46  16  16   LDA $1A
08:AA48  16  16   ADC #$FF80
08:AA4B  16  16   STA $001A,X       ; VX minus $0080, wrapping at sixteen bits.
08:AA4E  16  16   LDA $05
08:AA50  16  16   CLC
08:AA51  16  16   ADC #$FFE0
08:AA54  16  16   STA $0005,X       ; Replace only integer X with player X minus 32.
08:AA57  16  16   LDA $08
08:AA59  16  16   CLC
08:AA5A  16  16   ADC #$0007
08:AA5D  16  16   STA $0008,X       ; Integer Y is player Y plus seven. The old fractions and vertical speed remain.
08:AA60  16  16   SEP #$30          ; M16/X16 on success, M8/X16 on exhaustion and M8/X8 when inhibited. All return M8/X8.
08:AA62   8   8   RTS
```

### 2A:F64C

Allocate two followers at the first inclusive bike crossing.

```asm
; Source    M   X   Instruction       Interpretation
2A:F64C   8  16   LDY #$0001        ; Y descends from one. The first failure ends the pair.
2A:F64F   8  16   JSL $00DA97       ; Failure leaves Z clear and X16.
2A:F653   8  16   BNE $2A:F679      ; Proceed to action six even with no follower.
2A:F655   8  16   INC $0000,X
```

### 2A:F658

Post parameter eight before seven.

```asm
; Source    M   X   Instruction       Interpretation
2A:F658   8  16   LDA #$10
2A:F65A   8  16   STA $000A,X       ; Use the same ID as the trail.
2A:F65D   8  16   TYA
2A:F65E   8  16   CLC
2A:F65F   8  16   ADC #$07
2A:F661   8  16   STA $000B,X       ; The two values select different programs in group $22.
2A:F664   8  16   LDA #$08
2A:F666   8  16   STA $0002,X       ; Set action eight on both records.
2A:F669   8  16   LDA #$60
2A:F66B   8  16   STA $0011,X
2A:F66E   8  16   REP #$20
2A:F670  16  16   TDC
2A:F671  16  16   STA $000C,X       ; TDC supplies the owner address as a word. No coordinate write accompanies it.
2A:F674  16  16   SEP #$20
2A:F676   8  16   DEY
2A:F677   8  16   BPL $2A:F64F      ; After zero, DEY gives $FFFF and the loop ends.
```

### 03:EAC9

Resolve the initial row once.

```asm
; Source    M   X   Instruction       Interpretation
03:EAC9   8   8   LDA $0B           ; Load the parameter with D now at the child.
03:EACB   8   8   STZ $0B           ; Clear it immediately.
03:EACD   8   8   ASL A
03:EACE   8   8   ASL A
03:EACF   8   8   TAY               ; Two byte shifts select Y=$18, $1C or $20.
03:EAD0   8   8   LDA $E7EF,Y       ; Read the resource key through the ordinary DBR=$06.
03:EAD3   8   8   TAX
```

### 03:EAF2

Complete the four-byte lookup.

```asm
; Source    M   X   Instruction       Interpretation
03:EAF2   8   8   LDA $E7F2,Y       ; Routing byte zero for all three.
03:EAF5   8   8   STA $12
03:EAF7   8   8   LDA $E7F0,Y       ; Group $24 for the trail, $22 for the followers.
03:EAFA   8   8   STA $16
03:EAFC   8   8   LDA $E7F1,Y       ; Initial selector zero, three or four.
03:EAFF   8   8   JML $08C690       ; Load the first script row without moving or submitting.
```

### 03:EB03

Dispatch subsequent visits.

```asm
; Source    M   X   Instruction       Interpretation
03:EB03   8   8   LDX $02           ; The byte at +$02 is independent of the consumed parameter.
03:EB05   8   8   JMP ($EB08,X)     ; X is already a byte displacement into bank $03.
```

### 03:EB58

Test the owner header as a word.

```asm
; Source    M   X   Instruction       Interpretation
03:EB58   8   8   REP #$30          ; Widen both register groups.
03:EB5A  16  16   LDX $0C           ; Load the direct page of the referenced owner.
03:EB5C  16  16   LDA $0000,X
03:EB5F  16  16   BNE $03:EB65      ; A nonzero high byte alone also passes.
```

### 03:EB61

Clear a follower with no matching owner.

```asm
; Source    M   X   Instruction       Interpretation
03:EB61  16  16   JML $00DB5C       ; Enter with both widths sixteen. The reset returns M8/X16 until the walker narrows the indices.
```

### 03:EB65

Copy integer positions from a surviving ID $14.

```asm
; Source    M   X   Instruction       Interpretation
03:EB65  16  16   LDA $000A,X       ; The word includes the parameter. Only the low ID survives AND.
03:EB68  16  16   AND #$00FF
03:EB6B  16  16   CMP #$0014
03:EB6E  16  16   BNE $03:EB61      ; Release a replacement of a different ID. There is no generation or reciprocal link check.
03:EB70  16  16   LDA $0005,X
03:EB73  16  16   STA $05           ; Leave the child fraction untouched.
03:EB75  16  16   LDA $0008,X
03:EB78  16  16   STA $08           ; Ignore the vertical fraction too.
03:EB7A  16  16   SEP #$30
03:EB7C   8   8   JSL $00D859       ; Submit at the newly copied position with byte registers.
03:EB80   8   8   JML $08C673       ; Advance after submission. Negative control can redirect the script without releasing.
```

### 03:EB84

Test the trail control before any movement.

```asm
; Source    M   X   Instruction       Interpretation
03:EB84   8   8   LDA $0F           ; Read the previous control with byte A.
03:EB86   8   8   BPL $03:EB8C      ; N clear admits the complete update.
03:EB88   8   8   JML $00DB5C       ; N set clears header, action and display words. Return with M8/X8.
```

### 03:EB8C

A live trail moves only horizontally.

```asm
; Source    M   X   Instruction       Interpretation
03:EB8C   8   8   JSL $00D9E3       ; Add the signed speed to the three-byte X position. The helper preserves P.
03:EB90   8   8   JSL $08C673       ; Load the next three-byte row when duration reaches zero.
03:EB94   8   8   JML $00D859       ; The new sign is not checked again. Submit subject to camera and queue capacity.
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f653-0a.md`
- `docs/parity/native-code/x2/x2-pool-f653-14.md`
- `docs/parity/native-code/x2/x2-actor-cannon-driver.md`
- `docs/parity/native-code/x2/x2-shared-03ebb3.md`
- `docs/parity/native-placements/x2.md`
- `docs/enemies/native/captures/cannon-driver-intro-scene-publisher.csv`
- `docs/enemies/native/captures/cannon-driver-intro-actors.csv`
- `docs/enemies/native/captures/cannon-driver-intro-contexts.csv`
- `tools/bizhawk/MMX2_CannonDriver_IntroCapture.lua`
- `tools/parity/test_x2_intro_effects.py`
- `XSharp.Enemies.X2/X2IntroBikeSignal.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`
- `XSharp.Tests/CannonDriverBikeSignalTests.cs`

## Open questions

- Under the test's stage-zero setup, 132 periodic allocations run from visit 4 through 528. The player moves before requesting a trail in phase two and after the request in phases four and $0C. At visit 4 the integer X is 648. It reaches 675 plus 128/256 on visit 9, then clears on 10. The next request in that slot at 12 starts at 696 plus 128/256. Across all requests the starting fractional pairs (0,0), (128,0), (0,240) and (128,240) occur 49, 46, 19 and 18 times respectively. A restricted visit can hold a positive header or resubmit without advancing the clock.
- On visit 456 player X reaches $0D40. The bike immediately posts parameters eight and seven. The player remains in phase four for the next movement from equality, then switches on visit 458. At visit 528 the bike detaches at X 3748. Its 27 steps through 555 bring it to 4072. On 556 the enemy has already tested zero when the bike writes four to $1F53. The bike still adds twelve. Both linked effects see mode four as occupied and copy integer X 4084. They keep their respective fractions 128 and zero. On 557 the enemy accepts the signal, the owner clears, then both effects clear. On 558 the same three slots contain ID $2B.
- X2IntroBikeSignal.Advance and CannonDriverBikeSignalTests retain 4072 as the release origin. This agrees with the stored coordinate at publication. The native slot and its followers end that visit at 4084. The managed signal has no follower or final step. This difference in stored state does not establish a visible mismatch. The renderer, competing tasks and ordinary play without the fixture's controls remain open.
