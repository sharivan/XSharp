# X1 — Axe Max entry and first pile across all three Chameleon columns

X1 USA v1.0, $81:D09F at headerless file offset $00D09F. The first placement reaches the ordinary constructor one visit after column admission. It takes three consecutive projectile slots from an empty pool. The transformed body and the original pile anchor remain distinct. The later two placements reach the same constructor and acquire the same three slots.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$33 | 2 | Unchanged pile X. | `81:D08D` |
| Actor direct page | +$35 | 2 | Unchanged pile Y. | `81:D094`, `81:D213` |
| Actor direct page | +$37 | 2 | Lower link. | `81:D0C3` |
| Actor direct page | +$39 | 2 | Upper link. | `81:D0D9` |
| Actor direct page | +$3B | 1 | Wait timer. | `81:D0FD` |
| Projectile | +$0C | 2 | Kind and starting phase. | `81:D210`, `81:B1E1`, `81:B1EB` |
| Projectile | +$37 | 2 | Body link. | `81:D21D` |
| Projectile | +$3A | 2 | Landing Y. | `81:D219` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D258` | `A3 D4` | `80` | `80:D4A3` | `80:D257` | Projectile pass. |
| `80:D272` | `00 D5` | `80` | `80:D500` | `80:D271` | Enemy pass. |
| `80:D28B` | `F1 DD` | `80` | `80:DDF1` | `80:D28A` | Camera follow. |
| `81:D068` | `70 D0` | `81` | `81:D070` | `81:D029` | Primary state zero. |
| `81:D087` | `2F C8` | `86` | `86:C82F` | `81:D086` | Body descriptor. |
| `81:D0A0` | `F0 D1` | `81` | `81:D1F0` | `81:D09F` | Base. |
| `81:D0C1` | `F0 D1` | `81` | `81:D1F0` | `81:D0C0` | Lower. |
| `81:D0D7` | `F0 D1` | `81` | `81:D1F0` | `81:D0D6` | Upper. |
| `81:D1F2` | `58 83 82` | encoded | `82:8358` | `81:D1F1` | Pool search. |
| `81:B1D6` | `7D 82 82` | encoded | `82:827D` | `81:B1D5` | Common child setup. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D24D

Projectile pass selection in the ordinary stage scheduler.

```asm
; Source    M   X   Instruction       Interpretation
80:D24D   8   8   LDX $1F14
80:D250   8   8   BEQ $80:D257      ; The unrestricted path runs before the enemy dispatch.
```

### 80:D257

Visit active projectile slots.

```asm
; Source    M   X   Instruction       Interpretation
80:D257   8   8   JSR $D4A3         ; The pile does not yet exist on the age-one projectile scan.
80:D25A   8   8   LDX $1F16
80:D25D   8   8   BEQ $80:D264
```

### 80:D264

Item and enemy scans.

```asm
; Source    M   X   Instruction       Interpretation
80:D264   8   8   JSR $D2F4
80:D267   8   8   LDX $1F15
80:D26A   8   8   BEQ $80:D271      ; No enemy restriction in these approaches.
```

### 80:D271

Actor, terrain and follow order.

```asm
; Source    M   X   Instruction       Interpretation
80:D271   8   8   JSR $D500         ; The enemy constructor runs after the current projectile pass.
80:D274   8   8   LDA #$80
80:D276   8   8   STA $1F1C
80:D279   8   8   LDX $1F19
80:D27C   8   8   BNE $80:D282
80:D27E   8   8   JSL $819D5D       ; The player receives final terrain resolution.
80:D282   8   8   STZ $1F1C
80:D285   8   8   LDX $1F19
80:D288   8   8   BNE $80:D293
80:D28A   8   8   JSR $DDF1         ; Follow the resulting position after actor processing.
80:D28D   8   8   JSR $D55D
80:D290   8   8   JSR $DEF1
80:D293   8   8   LDX $1F17
```

### 81:D023

Enemy dispatch. D=$0EE8 initially or $0E68 in the later approaches. DBR=$86.

```asm
; Source    M   X   Instruction       Interpretation
81:D023   8   8   LDA $3C
81:D025   8   8   TSB $11
81:D027   8   8   LDX $01           ; The first active scan reads phase zero.
81:D029   8   8   JSR ($D068,X)     ; Select $D070.
```

### 81:D070

Initialize the enemy and request the base.

```asm
; Source    M   X   Instruction       Interpretation
81:D070   8   8   JSL $82827D
81:D074   8   8   LDA $11
81:D076   8   8   AND #$0E
81:D078   8   8   STA $3C
81:D07A   8   8   LDA #$03
81:D07C   8   8   STA $26           ; Contact amount three.
81:D07E   8   8   LDA #$08
81:D080   8   8   STA $27           ; Eight body HP.
81:D082   8   8   STZ $3D
81:D084   8   8   REP #$20
81:D086  16   8   LDA #$C82F
81:D089  16   8   STA $20           ; Install $C82F on the body.
81:D08B  16   8   LDA $05
81:D08D  16   8   STA $33           ; Anchor X is 440, 696 or 944.
81:D08F  16   8   STA $0000
81:D092  16   8   LDA $08
81:D094  16   8   STA $35           ; Anchor Y is 666, 585 or 663.
81:D096  16   8   STA $0002
81:D099  16   8   LDA #$0402
81:D09C  16   8   STA $0004         ; Kind two with initial phase four.
81:D09F  16   8   JSR $D1F0         ; Reserve $1428.
81:D0A2  16   8   CMP #$0000
81:D0A5  16   8   BNE $81:D0AC      ; All three runs have a base.
```

### 81:D0AC

Place the two logs, then reposition the body.

```asm
; Source    M   X   Instruction       Interpretation
81:D0AC  16   8   LDA $05
81:D0AE  16   8   STA $0000
81:D0B1  16   8   LDA $08
81:D0B3  16   8   SEC
81:D0B4  16   8   SBC #$0010
81:D0B7  16   8   STA $0002         ; Set the lower Y to the anchor minus sixteen.
81:D0BA  16   8   LDA #$0403
81:D0BD  16   8   STA $0004         ; Kind three with initial phase four.
81:D0C0  16   8   JSR $D1F0
81:D0C3  16   8   STA $37           ; Lower link $1468.
81:D0C5  16   8   LDA $05
81:D0C7  16   8   STA $0000
81:D0CA  16   8   LDA $08
81:D0CC  16   8   SEC
81:D0CD  16   8   SBC #$0020
81:D0D0  16   8   STA $0002         ; The upper Y is 32 pixels above the base.
81:D0D3  16   8   LDA #$0403
81:D0D6  16   8   JSR $D1F0         ; The same construction word remains in scratch.
81:D0D9  16   8   STA $39           ; Upper link $14A8.
81:D0DB  16   8   SEP #$20
81:D0DD   8   8   LDA #$04
81:D0DF   8   8   STA $12
81:D0E1   8   8   REP #$20
81:D0E3  16   8   LDA #$0020
81:D0E6  16   8   CLC
81:D0E7  16   8   ADC $05
81:D0E9  16   8   STA $05           ; Shift only the body 32 pixels right.
81:D0EB  16   8   LDA $08
81:D0ED  16   8   SEC
81:D0EE  16   8   SBC #$000E
81:D0F1  16   8   STA $08           ; And 14 pixels up.
81:D0F3  16   8   SEP #$20
81:D0F5   8   8   STZ $0B
81:D0F7   8   8   LDA #$40
81:D0F9   8   8   STA $1E
81:D0FB   8   8   LDA #$1E
81:D0FD   8   8   STA $3B           ; Start the thirty-visit wait.
81:D0FF   8   8   LDA #$05
81:D101   8   8   JSL $848F07
81:D105   8   8   RTS
```

### 81:D1F0

Shared request enters with word A.

```asm
; Source    M   X   Instruction       Interpretation
81:D1F0  16   8   PHP               ; Preserve caller status.
81:D1F1  16   8   JSL $828358       ; Return with byte A and word X.
```

### 81:D1F5

Successful reservation and child links.

```asm
; Source    M   X   Instruction       Interpretation
81:D1F5   8  16   BNE $81:D223
81:D1F7   8  16   INC $0000,X       ; The low header becomes one.
81:D1FA   8  16   LDA #$08
81:D1FC   8  16   STA $000A,X       ; Set ID eight.
81:D1FF   8  16   REP #$20
81:D201  16  16   LDA $0000
81:D204  16  16   STA $0005,X
81:D207  16  16   LDA $0002
81:D20A  16  16   STA $0008,X
81:D20D  16  16   LDA $0004
81:D210  16  16   STA $000C,X       ; Keep the kind and requested phase at offsets twelve and thirteen.
81:D213  16  16   LDA $35
81:D215  16  16   SEC
81:D216  16  16   SBC #$0010
81:D219  16  16   STA $003A,X       ; Store a common eventual landing Y of anchor minus sixteen.
81:D21C  16  16   TDC
81:D21D  16  16   STA $0037,X       ; All three links back to this body use its direct-page address.
81:D220  16  16   TXA
81:D221  16  16   PLP               ; Restore word A and byte X.
```

### 81:D222

Return from this construction path.

```asm
; Source    M   X   Instruction       Interpretation
81:D222  16   8   RTS               ; The caller receives the slot in A.
```

### 81:B1D1

Age two. The three new projectile records initialize before the next enemy wait.

```asm
; Source    M   X   Instruction       Interpretation
81:B1D1   8   8   LDA #$0B
81:B1D3   8   8   STA $0A
81:B1D5   8   8   JSL $82827D       ; Temporarily use selector eleven for initialization.
81:B1D9   8   8   LDA #$01
81:B1DB   8   8   STA $3D
81:B1DD   8   8   LDA #$08
81:B1DF   8   8   STA $0A           ; Restore projectile ID eight.
81:B1E1   8   8   LDA $0D
81:B1E3   8   8   STA $01           ; Consume phase four.
81:B1E5   8   8   LDA $11
81:B1E7   8   8   AND #$0E
81:B1E9   8   8   STA $3C
81:B1EB   8   8   LDA $0C
81:B1ED   8   8   CMP #$02
81:B1EF   8   8   BNE $81:B1F3
81:B1F1   8   8   INC $30           ; Only the base increments the scan gate.
81:B1F3   8   8   JSL $848F07       ; Kind two selects pose $8B. Both kind-three logs select $8C.
81:B1F7   8   8   LDA #$03
81:B1F9   8   8   STA $27
81:B1FB   8   8   LDA #$02
81:B1FD   8   8   STA $26
81:B1FF   8   8   LDA #$7D
81:B201   8   8   JSL $8088A2
81:B205   8   8   REP #$20
81:B207  16   8   LDA #$C0D6
81:B20A  16   8   STA $20           ; Start with $C0D6.
81:B20C  16   8   SEP #$20
81:B20E   8   8   LDA #$04
81:B210   8   8   STA $12
81:B212   8   8   JMP $B2B6         ; The same visit checks solid contact.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-0b.md`
- `docs/parity/native-code/x1/x1-pool-f793-08.md`
- `docs/parity/native-code/x1/x1-event-dispatch.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `docs/parity/native-code/x1/x1-shared-818167.md`
- `docs/parity/native-code/x1/x1-shared-8189f0.md`
- `tools/parity/test_x1_stage_admission.py`
- `tools/parity/test_x1_spawn_delay.py`
- `XSharpShared/Engine/Enemies/X1/X1AxeMaxCycle.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMax.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxLumberjack.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxTrunkBase.cs`
- `XSharp/Engine/Entities/Enemies/AxeMax/AxeMaxTrunk.cs`
- `tools/parity/test_x1_chameleon_axemax.py`

## Open questions

- Stage 02. Preload checkpoint zero and use the READY sequence. The phase-zero player call ends before $81:8246. Start the ordinary phase-two scheduler tests at visit 175. Supply the held controller and consume the previous queues each visit. The $81:8136 and $81:817F windows share WRAM, leaving the cartridge interval untested. No external feedback, asynchronous asset jobs, interrupts or presentation are modeled.
- Age zero is the camera claim. Marker 5 starts at the checkpoint and holds right through visit 317. Markers 6 and 9 have independent alignments (524,655) and (795,607) after the initial descent. Use 16 or 6 right inputs. They omit the intervening terrain and other actor history. The earlier-release control for each approach stops one input before the claim and leaves the marker absent.
- The first two enemies $06 and $20 hold $0E68 and $0EA8 when marker 5 claims $0EE8. The other tests start with the enemy pool clear. Marker 6 shares a column with marker 7 and their claims are $0E68 then $0EA8. The three body coordinates after construction are (472,652), (728,571) and (976,649).
- Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 for docs/parity/cloud-reviews/field-reports-2026-12-27.md A06. AxeMax.DeferPile and AxeMaxTrunkBase.PreparePile separate the camera claim, first allocation and following projectile scan. The traces give the slot and position expectations for this setup. Exhaustion of the mandatory or optional slots was not exercised.
