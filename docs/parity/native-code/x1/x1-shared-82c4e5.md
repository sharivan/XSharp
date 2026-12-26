# X1 — Terminal segment defeat, two retirement routes and six moving drop attempts

X1 USA v1.0, $82:C4E5 at headerless file offset $0144E5. The tail actor $25 of event $14 makes six row-one drop attempts before clearing its activity. Each advances integer X by two before drawing. The resulting positions are the initial X plus 2, 4, 6, 8, 10 and 12, with one RNG call even if the chosen bucket produces nothing or the item pool is full. Both retirement paths share this routine. Only the early one immediately reloads coordinates from history.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$0A | 1 | Enemy ID. $24 skips and $25 attempts drops. | `82:C48C`, `82:C4D7` |
| Actor direct page | +$02 | 1 | Defeat offset zero, two, four or six. | `82:C402`, `82:C433`, `82:C446`, `82:C4A2` |
| Actor direct page | +$36 | 1 | Delay before separation, then the subtype delay. | `82:C437`, `82:C440`, `82:C44F`, `82:C49C` |
| Actor direct page | +$37 | 1 | Periodic effect counter, separate from the six attempts. | `82:C415`, `82:C423`, `82:C43B` |
| Actor direct page | +$05 | 2 | Source integer X advanced six times. | `82:C4EA`, `82:C4EF`, `84:A370`, `84:A3E8`, `84:A407` |
| Actor direct page | +$08 | 2 | Source integer Y unchanged by the six attempts. | `84:A375`, `84:A3ED`, `84:A40C` |
| Low WRAM | $0000 | 1 | Subtype scratch for types one and two. | `84:A357`, `84:A368`, `84:A3CF`, `84:A3E0` |
| DBR $86 | $BBA7 | 6 | Weights 158, 32, 32, 16, 16 and two for the reachable buckets. The final two bytes of the row need not be read. | `84:A38A` |
| Item $1628 + $30 times slot | +$0A | 2 | ID and subtype. A failed allocation does not roll back previous items. | `84:A365`, `84:A36B`, `84:A3DD`, `84:A3E3`, `84:A402` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `82:C395` | `02 C4` | `82` | `82:C402` | `82:C38E` | Segment defeat. |
| `82:C736` | `02 C4` | `82` | `82:C402` | `82:C72F` | Tail defeat. |
| `82:C429` | `31 C4` | `82` | `82:C431` | `82:C404` | Offset $00. Initialize. |
| `82:C42B` | `40 C4` | `82` | `82:C440` | `82:C404` | Offset $02. Follow and test for early impact. |
| `82:C42D` | `9C C4` | `82` | `82:C49C` | `82:C404` | Offset $04. Delay. |
| `82:C42F` | `A7 C4` | `82` | `82:C4A7` | `82:C404` | Offset $06. Fall. |
| `84:A397` | `BF A3` | `84` | `84:A3BF` | `84:A394` | Offset $00. 0..157. No item. |
| `84:A399` | `B4 A3` | `84` | `84:A3B4` | `84:A394` | Offset $02. 158..189. ID two subtype two. |
| `84:A39B` | `B0 A3` | `84` | `84:A3B0` | `84:A394` | Offset $04. 190..221. ID two subtype zero. |
| `84:A39D` | `AB A3` | `84` | `84:A3AB` | `84:A394` | Offset $06. 222..237. ID one subtype one. |
| `84:A39F` | `A7 A3` | `84` | `84:A3A7` | `84:A394` | Offset $08. 238..253. ID one subtype zero. |
| `84:A3A1` | `B9 A3` | `84` | `84:A3B9` | `84:A394` | Offset $0A. 254..255. Life. |
| `82:C493` | `E5 C4` | `82` | `82:C4E5` | `82:C492` | Early attempts. |
| `82:C496` | `98 83 82` | encoded | `82:8398` | `82:C495` | Early clear. |
| `82:C49A` | `B9 C6` | `82` | `82:C6B9` | `82:C499` | Reload history. |
| `82:C4DE` | `E5 C4` | `82` | `82:C4E5` | `82:C4DD` | Falling attempts. |
| `82:C4E1` | `98 83 82` | encoded | `82:8398` | `82:C4E0` | Final clear. |
| `82:C4F7` | `7F A3 84` | encoded | `84:A37F` | `82:C4F6` | Row one. |
| `84:A385` | `86 90 84` | encoded | `84:9086` | `84:A384` | Random draw. |
| `84:A35B` | `B9 82 82` | encoded | `82:82B9` | `84:A35A` | Item allocation. |
| `84:A3D3` | `B9 82 82` | encoded | `82:82B9` | `84:A3D2` | Item allocation. |
| `84:A3F8` | `B9 82 82` | encoded | `82:82B9` | `84:A3F7` | Life allocation. |
| `84:A38B` | `9F BB` | `86` | `86:BB9F` | `84:A38A` | Base of the weight directory. Row one starts eight bytes later. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:BBA7` | `033BA7` | `84:A38A` | 6 | 1 | 1 | 6 | Operand `86:BB9F`, first byte index 8. Row one reachable weights. The first six values cover every byte draw. |
| `86:CCFE` | `034CFE` | `82:C44C` | 7 | 1 | 1 | 7 | Six ordinary subtype offsets and the terminal subtype $0C, each shifted right once. |
| `86:CD05` | `034D05` | `82:C420` | 4 | 1 | 1 | 4 | The separate countdown uses the low two bits of an additional draw. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:C38C

Ordinary follower dispatch. D on an actor, M8/X8, DBR $86 and binary arithmetic.

```asm
; Source    M   X   Instruction       Interpretation
82:C38C   8   8   LDX $01
82:C38E   8   8   JMP ($C391,X)     ; Offset four selects shared defeat.
```

### 82:C72D

Tail dispatch.

```asm
; Source    M   X   Instruction       Interpretation
82:C72D   8   8   LDX $01
82:C72F   8   8   JMP ($C732,X)     ; The same offset selects shared defeat.
```

### 82:C402

Outer defeat dispatcher in x1-event-14.

```asm
; Source    M   X   Instruction       Interpretation
82:C402   8   8   LDX $02
82:C404   8   8   JSR ($C429,X)     ; Substate word indexed by +$02.
82:C407   8   8   LDA $0B9C
82:C40A   8   8   LSR A
82:C40B   8   8   BCC $82:C415      ; Even global ticks continue to the independent countdown.
82:C40D   8   8   LDA $00
82:C40F   8   8   BEQ $82:C415      ; Inactive records also take the countdown path after the subroutine returns.
82:C411   8   8   JML $8280B4
```

### 82:C415

Independent periodic effect. See x1-pool-f3cf-1a.

```asm
; Source    M   X   Instruction       Interpretation
82:C415   8   8   DEC $37
82:C417   8   8   BNE $82:C428      ; Only expiry consumes this additional random draw.
82:C419   8   8   JSL $849086
82:C41D   8   8   AND #$03
82:C41F   8   8   TAX
82:C420   8   8   LDA $CD05,X
82:C423   8   8   STA $37
82:C425   8   8   JSR $C500         ; This separate attempt can follow the six rolls. It uses the coordinates remaining at return.
82:C428   8   8   RTL
```

### 82:C431

Substate zero.

```asm
; Source    M   X   Instruction       Interpretation
82:C431   8   8   LDA #$02
82:C433   8   8   STA $02           ; Next phase two.
82:C435   8   8   LDA #$3C
82:C437   8   8   STA $36           ; Seed 60.
82:C439   8   8   LDA #$08
82:C43B   8   8   STA $37           ; Periodic countdown starts at eight.
82:C43D   8   8   JMP $C6B9         ; Tail call the history reader.
```

### 82:C440

Substate two. A nonzero remaining count still follows the history.

```asm
; Source    M   X   Instruction       Interpretation
82:C440   8   8   DEC $36
82:C442   8   8   BNE $82:C46A      ; Reach the early impact path before expiry.
82:C444   8   8   LDA #$04
82:C446   8   8   STA $02
82:C448   8   8   LDA $0B
82:C44A   8   8   LSR A
82:C44B   8   8   TAX
82:C44C   8   8   LDA $CCFE,X       ; At expiry seed the subtype-specific delay.
82:C44F   8   8   STA $36
82:C451   8   8   REP #$20
82:C453  16   8   LDA #$CCC2
82:C456  16   8   STA $20           ; Use the normal segment descriptor.
82:C458  16   8   LDA $05
82:C45A  16   8   SEC
82:C45B  16   8   SBC $22
82:C45D  16   8   STA $1A           ; Horizontal displacement since last update.
82:C45F  16   8   STZ $1C
82:C461  16   8   SEP #$20
82:C463   8   8   STZ $1F
82:C465   8   8   LDA #$08
82:C467   8   8   STA $1E           ; Seed gravity eight.
82:C469   8   8   RTS
```

### 82:C46A

Early impact in phase two.

```asm
; Source    M   X   Instruction       Interpretation
82:C46A   8   8   REP #$20
82:C46C  16   8   LDA $08
82:C46E  16   8   SEC
82:C46F  16   8   SBC $24
82:C471  16   8   BNE $82:C474
82:C473  16   8   INC A             ; Substitute one for a zero vertical difference.
82:C474  16   8   STA $1C
82:C476  16   8   SEP #$20
82:C478   8   8   JSL $8491BE       ; Probe terrain.
82:C47C   8   8   LDA $2B
82:C47E   8   8   BIT #$04
82:C480   8   8   BEQ $82:C499      ; No floor skips retirement.
82:C482   8   8   JSL $84A4AB       ; Request the centered effect.
82:C486   8   8   LDA #$3C
82:C488   8   8   JSL $84A333       ; Request a 60-count secondary effect.
82:C48C   8   8   LDA $0A
82:C48E   8   8   CMP #$25
82:C490   8   8   BNE $82:C495      ; Skip all six attempts on ordinary segments.
82:C492   8   8   JSR $C4E5         ; First verified call, conditional on floor contact and ID $25.
82:C495   8   8   JSL $828398       ; Retire by clearing the leading words.
82:C499   8   8   JMP $C6B9         ; Reload a delayed sample after the clear. Integer X can change again before return.
```

### 82:C49C

Substate four.

```asm
; Source    M   X   Instruction       Interpretation
82:C49C   8   8   DEC $36
82:C49E   8   8   BNE $82:C4A4
82:C4A0   8   8   LDA #$06
82:C4A2   8   8   STA $02           ; Expiry selects falling phase six.
82:C4A4   8   8   JMP $C6B9         ; Continue following the parent until the next dispatch.
```

### 82:C4A7

Falling phase six. See x1-event-14 for the gate on the vertical coordinate.

```asm
; Source    M   X   Instruction       Interpretation
82:C4A7   8   8   JSL $828174       ; Integrate first.
82:C4AB   8   8   REP #$20
82:C4AD  16   8   LDA #$FE00
82:C4B0  16   8   CMP $1C
82:C4B2  16   8   BMI $82:C4B6
82:C4B4  16   8   STA $1C
82:C4B6  16   8   LDA $1E5C
82:C4B9  16   8   CLC
82:C4BA  16   8   ADC #$0140
82:C4BD  16   8   CMP $08           ; Compare the cutoff at $1E5C plus 320 to integer Y.
82:C4BF  16   8   SEP #$20
82:C4C1   8   8   BCC $82:C4CD      ; Strictly below the cutoff on screen bypasses the terrain probe.
82:C4C3   8   8   JSL $8491BE
82:C4C7   8   8   LDA $2B
82:C4C9   8   8   BIT #$04
82:C4CB   8   8   BEQ $82:C4E4      ; Otherwise wait for floor contact.
82:C4CD   8   8   JSL $84A4AB
82:C4D1   8   8   LDA #$3C
82:C4D3   8   8   JSL $84A333
82:C4D7   8   8   LDA $0A           ; Read the family-three ID after the common requests.
82:C4D9   8   8   CMP #$25
82:C4DB   8   8   BNE $82:C4E0
82:C4DD   8   8   JSR $C4E5         ; Second call, for $25 only.
82:C4E0   8   8   JSL $828398       ; The shared clear leaves integer X and Y intact. This route returns without a history lookup.
82:C4E4   8   8   RTS
```

### 82:C4E5

Both calls enter with byte indexes. No input register is needed.

```asm
; Source    M   X   Instruction       Interpretation
82:C4E5   8   8   PHP               ; Save the caller's status.
82:C4E6   8   8   LDX #$06          ; Exactly six attempts.
82:C4E8   8   8   REP #$21          ; Select word A and clear carry independently on each iteration.
82:C4EA  16   8   LDA $05
82:C4EC  16   8   ADC #$0002        ; Advance two integer units modulo 65536.
82:C4EF  16   8   STA $05           ; Mutation occurs before the random draw. Fraction +$04 is untouched.
82:C4F1  16   8   SEP #$20
82:C4F3   8   8   LDA #$01          ; Row one every time.
82:C4F5   8   8   PHX               ; Preserve the remaining byte count across the table dispatch.
82:C4F6   8   8   JSL $84A37F
82:C4FA   8   8   PLX               ; Recover the count regardless of selection or allocation.
82:C4FB   8   8   DEX
82:C4FC   8   8   BNE $82:C4E8      ; No early exit on a full pool.
82:C4FE   8   8   PLP               ; Restore all caller flags, including N/Z from outside this helper.
```

### 82:C4FF

Short return.

```asm
; Source    M   X   Instruction       Interpretation
82:C4FF   8   8   RTS               ; X zero, D and DBR unchanged. No stable A or Y contract.
```

### 84:A37F

Drop selection from x1-drop-motion. Only the first six buckets are reachable for this row.

```asm
; Source    M   X   Instruction       Interpretation
84:A37F   8   8   ASL A
84:A380   8   8   ASL A
84:A381   8   8   ASL A
84:A382   8   8   DEC A             ; X starts at seven after transfer.
84:A383   8   8   TAX
84:A384   8   8   JSL $849086       ; Consume one draw before considering available records.
84:A388   8   8   INX
84:A389   8   8   SEC
84:A38A   8   8   SBC $BB9F,X       ; Subtract the current byte weight with fresh carry. The first weight is 158.
84:A38D   8   8   BCS $84:A388      ; Advance until unsigned subtraction borrows. The first six weights sum to 256.
84:A38F   8   8   TXA
84:A390   8   8   AND #$07          ; Keep only the bucket number.
84:A392   8   8   ASL A
84:A393   8   8   TAX
84:A394   8   8   JMP ($A397,X)     ; Index the bridge words in program bank $84.
```

### 84:A3A7

Reachable row-one bridge.

```asm
; Source    M   X   Instruction       Interpretation
84:A3A7   8   8   LDA #$00          ; ID one, subtype zero.
84:A3A9   8   8   BRA $84:A3AD
```

### 84:A3AB

Reachable row-one bridge.

```asm
; Source    M   X   Instruction       Interpretation
84:A3AB   8   8   LDA #$01          ; ID one, subtype one. The previous branch joins at $A3AD.
84:A3AD   8   8   JMP $A355
```

### 84:A3B0

Reachable row-one bridge.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B0   8   8   LDA #$00          ; ID two, subtype zero.
84:A3B2   8   8   BRA $84:A3B6
```

### 84:A3B4

Reachable row-one bridge.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B4   8   8   LDA #$02          ; ID two, subtype two. The previous branch joins at $A3B6.
84:A3B6   8   8   JMP $A3CD
```

### 84:A3B9

Reachable row-one bridge.

```asm
; Source    M   X   Instruction       Interpretation
84:A3B9   8   8   JMP $A3F7         ; ID four, life item.
```

### 84:A3BF

Reachable row-one bridge.

```asm
; Source    M   X   Instruction       Interpretation
84:A3BF   8   8   LDA $84A475       ; No item request. No allocator call on this branch.
84:A3C3   8   8   CMP $84A3C7
84:A3C7   8   8   BEQ $84:A3CC
84:A3C9   8   8   INC $1F9D
84:A3CC   8   8   RTL
```

### 84:A355

ID one constructor.

```asm
; Source    M   X   Instruction       Interpretation
84:A355   8   8   REP #$10
84:A357   8  16   STA $0000
84:A35A   8  16   JSL $8282B9       ; First vacancy in the 16-record item pool.
```

### 84:A35E

Return with byte indexes.

```asm
; Source    M   X   Instruction       Interpretation
84:A35E   8  16   BNE $84:A37C      ; Allocation failure skips all stores.
84:A360   8  16   INC $0000,X
84:A363   8  16   LDA #$01
84:A365   8  16   STA $000A,X       ; Set type one.
84:A368   8  16   LDA $0000
84:A36B   8  16   STA $000B,X       ; Recover subtype from scratch.
84:A36E   8  16   REP #$20
84:A370  16  16   LDA $05
84:A372  16  16   STA $0005,X       ; Use current integer X, already advanced by the caller.
84:A375  16  16   LDA $08
84:A377  16  16   STA $0008,X
84:A37A  16  16   SEP #$20
84:A37C   8  16   SEP #$10
84:A37E   8   8   RTL
```

### 84:A3CD

ID two constructor.

```asm
; Source    M   X   Instruction       Interpretation
84:A3CD   8   8   REP #$10
84:A3CF   8  16   STA $0000
84:A3D2   8  16   JSL $8282B9       ; Same item allocator.
```

### 84:A3D6

ID two stores.

```asm
; Source    M   X   Instruction       Interpretation
84:A3D6   8  16   BNE $84:A3F4
84:A3D8   8  16   INC $0000,X
84:A3DB   8  16   LDA #$02
84:A3DD   8  16   STA $000A,X       ; Set type two.
84:A3E0   8  16   LDA $0000
84:A3E3   8  16   STA $000B,X       ; Store the chosen subtype.
84:A3E6   8  16   REP #$20
84:A3E8  16  16   LDA $05
84:A3EA  16  16   STA $0005,X
84:A3ED  16  16   LDA $08
84:A3EF  16  16   STA $0008,X       ; Copy Y without displacement.
84:A3F2  16  16   SEP #$20
84:A3F4   8  16   SEP #$10
84:A3F6   8   8   RTL
```

### 84:A3F7

Life path in x1-drop-motion.

```asm
; Source    M   X   Instruction       Interpretation
84:A3F7   8   8   JSL $8282B9       ; Request the same pool.
```

### 84:A3FB

Life constructor through the coordinate commit. The prefix does not write +$0B.

```asm
; Source    M   X   Instruction       Interpretation
84:A3FB   8  16   BNE $84:A420      ; Failure branches to the narrow-index return.
84:A3FD   8  16   INC $0000,X
84:A400   8  16   LDA #$04
84:A402   8  16   STA $000A,X       ; Set type four.
84:A405   8  16   REP #$20
84:A407  16  16   LDA $05
84:A409  16  16   STA $0005,X
84:A40C  16  16   LDA $08
84:A40E  16  16   STA $0008,X       ; Commit integer Y.
84:A411  16  16   SEP #$20
```

### 82:8398

Retirement used at both sites.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear the first two words and the word at +$0E. Coordinates and subtype survive.
82:839C  16   8   STZ $02
82:839E  16   8   STZ $0E
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

## Sources

- `docs/parity/native-code/x1/x1-event-14.md`
- `docs/parity/native-code/x1/x1-drop-motion.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-1a.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Bosses.X1/Module.cs`
- `XSharp.Enemies.X1/Module.cs`
- `tools/parity/test_x1_control_transfers.py`

## Open questions

- Regression case. Exercise all six reachable buckets at their edges. Check that draw 157 yields nothing, 158 chooses type two subtype two and 254 selects the life constructor. With a full item pool six successful bucket selections still advance integer X by twelve without changing the fraction.
- The X1 level export and entity-loader paths reviewed in x1-event-14 do not identify this type-two event as an explicit segment factory. The registrations for IDs $24 and $25 in XSharp.Bosses.X1.Module are highway debris effects, a different family. Any future controller needs both the pre-roll position mutation and the early history reload.
- Tests use deterministic draw hooks for bucket boundaries, stopping at $84:A413 after the life payload and before an unmapped bank read. No life-return behavior is inferred from that stop. Check live drop frequencies, failed allocations and the periodic call after retirement. No equivalent X2 or X3 event is assumed.
