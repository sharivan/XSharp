# X3 — Occupied Ride Armor landing accepts attacks and steering while ignoring an isolated Jump

$03:9A5E (headerless file offset $019A5E). Action $0A tests the dismount chord and then the current pose sign before considering a Shot or direction. No branch starts a normal jump here. The earlier Dash check is separate from this action. The fixed vehicle uses D=$0CC8, DBR=$06, binary M8 X8. $03:93ED copies mapped held and edge words before the active controller indexes actions. Normal returns to $03:94ED leave the accumulator, indexes and arithmetic flags as scratch. The dispatcher then runs recoil and contact work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$02 | 2 | Raw action offset and step byte. $03:A272 sets the action and clears the step. | `03:94E8`, `03:9A5E` |
| Vehicle | +$0B | 1 | Mask two suppresses attack and movement after the terminal test. | `03:9AA7` |
| Vehicle | +$0F | 1 | Pose marker, negative on completion. | `03:9A9E` |
| Vehicle | +$2B | 2 | A support bit is forced in the first byte on entry and later tested in the union. | `03:9A92`, `03:9AB3`, `03:9AB5` |
| Vehicle | +$34 | 2 | Saved magnitude reset to $0130 on entry. | `03:9A68`, `03:9A6C` |
| Vehicle | +$3B | 1 | Mapped edge high byte, Shot mask $40. | `03:9AC0` |
| Vehicle | +$4C | 1 | Current water status mask one controls effects. Persistent mask four controls motion. | `03:9A78`, `03:9AAD` |
| Effect | +$05 | 2 | X plus or minus a small random offset. | `03:A70E`, `03:A710` |
| Effect | +$08 | 2 | Y plus 28 in whole pixels. | `03:A6F1`, `03:A6F6` |
| Effect | +$0A | 2 | ID nine, subtype zero. | `03:A6E9`, `03:A6EC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9520` | `5E 9A` | `03` | `03:9A5E` | `03:94EA` | Occupied landing. |
| `03:9A75` | `A2 D5 04` | encoded | `04:D5A2` | `03:9A74` | Arm the stepped camera shake. |
| `03:9A7F` | `D9 A6` | `03` | `03:A6D9` | `03:9A7E` | Dry landing effect burst. |
| `03:9A84` | `2B 80 01` | encoded | `01:802B` | `03:9A83` | CPU command request. |
| `03:9A8A` | `67 A2` | `03` | `03:A267` | `03:9A89` | Update the pilot selector unless +$3E is nonzero. |
| `03:9A8D` | `67 B9 04` | encoded | `04:B967` | `03:9A8C` | Install the selected vehicle script. |
| `03:9A95` | `5C A2` | `03` | `03:A25C` | `03:9A94` | Dismount predicate, Z clear on the chord. |
| `03:9A9C` | `72 A2` | `03` | `03:A272` | `03:9A9B` | Change action and clear step. |
| `03:9AA5` | `72 A2` | `03` | `03:A272` | `03:9AA4` | Change action and clear step. |
| `03:9ABE` | `72 A2` | `03` | `03:A272` | `03:9ABD` | Change action and clear step. |
| `03:9AC7` | `9B A2` | `03` | `03:A29B` | `03:9AC6` | Ground attack selection. |
| `03:9ACA` | `89 A3` | `03` | `03:A389` | `03:9AC9` | Return Z from the asymmetric facing update. |
| `03:9ACF` | `38 A3` | `03` | `03:A338` | `03:9ACE` | Write model-specific walking speed. |
| `03:9AD2` | `F3 D7 02` | encoded | `02:D7F3` | `03:9AD1` | Horizontal integration only. |
| `03:9AD6` | `4A B9 04` | encoded | `04:B94A` | `03:9AD5` | Advance the current vehicle script. |
| `03:A6DF` | `59 D8 02` | encoded | `02:D859` | `03:A6DE` | Find an empty 32-byte effect record. |
| `03:A6FA` | `35 BE 04` | encoded | `04:BE35` | `03:A6F9` | Advance the random state. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:94E8

Active mode in the fixed slot.

```asm
; Source    M   X   Instruction       Interpretation
03:94E8   8   8   LDX $02           ; The action byte is already a byte offset.
03:94EA   8   8   JSR ($9516,X)     ; Read the word from program bank $03. A tail transfer inside the selected action can use this same return address.
03:94ED   8   8   JSR $A554         ; Resume without rereading the action.
```

### 03:9A5E

Entry and dismount priority.

```asm
; Source    M   X   Instruction       Interpretation
03:9A5E   8   8   LDX $03
03:9A60   8   8   BNE $03:9A94      ; Step nonzero skips the initial setup.
03:9A62   8   8   INC $03
03:9A64   8   8   STZ $2F           ; Clear the motion flag and reset the unsigned horizontal magnitude to 304.
03:9A66   8   8   LDA #$30
03:9A68   8   8   STA $34
03:9A6A   8   8   LDA #$01
03:9A6C   8   8   STA $35
03:9A6E   8   8   LDX #$02
03:9A70   8   8   LDY #$01
03:9A72   8   8   LDA #$0A
03:9A74   8   8   JSL $04D5A2       ; Arm shake with A=10, X=2, Y=1.
03:9A78   8   8   LDA $4C
03:9A7A   8   8   BIT #$01          ; Test water bit zero independently of the persistent flood bit.
03:9A7C   8   8   BNE $03:9A81
03:9A7E   8   8   JSR $A6D9         ; Dry only. Attempt up to four effects.
03:9A81   8   8   LDA #$32
03:9A83   8   8   JSL $01802B       ; Request command $32 even when wet.
03:9A87   8   8   LDA #$04
03:9A89   8   8   JSR $A267         ; Select pilot and vehicle pose four.
03:9A8C   8   8   JSL $04B967
03:9A90   8   8   LDA #$04
03:9A92   8   8   TSB $2B           ; Force support for this first visit only.
03:9A94   8   8   JSR $A25C         ; A nonzero step enters here. Held Up with a new Jump overrides even a terminal marker.
03:9A97   8   8   BEQ $03:9A9E
03:9A99   8   8   LDA #$16
03:9A9B   8   8   JMP $A272         ; Queue $16.
```

### 03:9A9E

Terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
03:9A9E   8   8   LDA $0F
03:9AA0   8   8   BPL $03:9AA7      ; The sign is sampled before the script advances.
03:9AA2   8   8   LDA #$02
03:9AA4   8   8   JMP $A272         ; Queue idle. No further button test on this visit.
```

### 03:9AA7

Inhibition, flood and lost support.

```asm
; Source    M   X   Instruction       Interpretation
03:9AA7   8   8   LDA $0B
03:9AA9   8   8   BIT #$02
03:9AAB   8   8   BNE $03:9AD5      ; Inhibition advances the script in place.
03:9AAD   8   8   LDA $4C
03:9AAF   8   8   BIT #$04
03:9AB1   8   8   BNE $03:9AD5      ; Persistent flood does the same.
03:9AB3   8   8   LDA $2B
03:9AB5   8   8   ORA $2C
03:9AB7   8   8   BIT #$04
03:9AB9   8   8   BNE $03:9AC0      ; Proceed on support in either contact byte.
03:9ABB   8   8   LDA #$18
03:9ABD   8   8   JMP $A272         ; Otherwise queue falling.
```

### 03:9AC0

Only a Shot edge at this priority.

```asm
; Source    M   X   Instruction       Interpretation
03:9AC0   8   8   LDA $3B
03:9AC2   8   8   BIT #$40          ; Jump mask $80 alone has no effect here.
03:9AC4   8   8   BEQ $03:9AC9
03:9AC6   8   8   JMP $A29B         ; Models zero and one queue melee. Ranged models use the shared count gate.
```

### 03:9AC9

Steer without leaving landing.

```asm
; Source    M   X   Instruction       Interpretation
03:9AC9   8   8   JSR $A389
03:9ACC   8   8   BEQ $03:9AD5      ; Z set, including a new Right turn, skips motion.
03:9ACE   8   8   JSR $A338         ; Accepted facing sets signed 304 for models zero to two or 64 for Frog.
03:9AD1   8   8   JSL $02D7F3       ; Apply X only. The action remains $0A.
03:9AD5   8   8   JSL $04B94A       ; Advance once, including on visits with no accepted input.
03:9AD9   8   8   RTS
```

### 03:A6D9

Landing effect producer at $03:A6D9 (file $01A6D9).

```asm
; Source    M   X   Instruction       Interpretation
03:A6D9   8   8   REP #$10
03:A6DB   8  16   LDY #$0003        ; Count down in word Y through 3, 2, 1, 0.
03:A6DE   8  16   JSL $02D859       ; Scan forty entries from $1818, stride 32. Return with byte A and word indexes.
03:A6E2   8  16   BNE $03:A718      ; Z clear stops the loop on the first miss. No random value consumed for that miss.
03:A6E4   8  16   INC $0000,X
03:A6E7   8  16   LDA #$09
03:A6E9   8  16   STA $000A,X       ; ID nine and subtype zero. No fraction reset.
03:A6EC   8  16   STZ $000B,X
03:A6EF   8  16   REP #$21
03:A6F1  16  16   LDA $08
03:A6F3  16  16   ADC #$001C        ; Integer Y plus 28.
03:A6F6  16  16   STA $0008,X
03:A6F9  16  16   JSL $04BE35       ; Advance $09D6 once per admitted record.
03:A6FD  16  16   AND #$0007
03:A700  16  16   CLC
03:A701  16  16   ADC #$0008        ; Magnitude eight to fifteen inclusive.
03:A704  16  16   CPY #$0001
03:A707  16  16   BEQ $03:A70D      ; Only Y=1 keeps a positive X offset, giving the third allocation on the right.
03:A709  16  16   EOR #$FFFF
03:A70C  16  16   INC A
03:A70D  16  16   CLC
03:A70E  16  16   ADC $05           ; Add the signed offset to integer X, regardless of facing.
03:A710  16  16   STA $0005,X
03:A713  16  16   SEP #$20
03:A715   8  16   DEY
03:A716   8  16   BPL $03:A6DE
03:A718   8  16   SEP #$10          ; Normalize indexes even on an early miss.
03:A71A   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-039683.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `docs/parity/native-code/x3/x3-shared-03a3b2.md`
- `docs/parity/native-code/x3/x3-shared-03a7bf.md`
- `docs/parity/native-code/x3/x3-shared-03a554.md`
- `docs/parity/native-code/x3/x3-shared-02d76c.md`
- `docs/parity/native-code/x3/x3-service-04d5a2.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-23.md`

## Open questions

- Regression. test_x3_vehicle_controls.py isolates effects with a supplied dry position (144,128) and random seed $8A95. The empty pool admits four ID nine records at X 132,135,152,130 and Y 156. Two free slots stop at the third search. A full pool never advances the seed. Wet skips all four searches. Each case still arms the same shake and accepts a simultaneous Shot and Jump as melee.
- Input sequence. kangaroo_landing_inputs runs the stage 7 layout, the 22 entrance dispatches and one Jump pulse at the first idle visit. Visit 53 finds support, 54 selects landing, 55 to 68 execute the script, 69 sees its terminal marker and queues idle. Independent second Jump pulses at 54 through 69 have no immediate effect on action or step. A pulse at 70 queues Jump. At 55, Up plus Jump queues dismount, Shot with or without Jump queues melee, Left or Right moves by 304 subpixels in that direction and keeps landing. A Dash edge enters the dash routine before $03:9A5E can run and moves 1024 subpixels.
- XSharp. ChimeraRideArmor.UpdateVehicle tests Jump before Shot while grounded. Its in-place landing movement branch is limited to Frog. The OnThink and DoPhysics comparison in docs/parity/native-kangaroo-inputs/README.md observes Jump on visits 55 through 69 and Walking for either direction on 55. Keep these separate from the artificial isolated effect cases, which supply support and engine-external flags.
