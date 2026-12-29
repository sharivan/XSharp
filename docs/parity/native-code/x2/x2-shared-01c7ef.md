# X2 — Pararoid S-38 airborne body kill and final queue lifetime

X2 USA, $01:C7EF at headerless file offset $00C7EF. After a full starting center and body, the first free flight is enough to end both fights. Ten ordinary pellets follow an opening eight-point hit. The body changes its descriptor between the grounded and airborne sequences. The death routine retains different pose and substate bytes from a lethal hit right on release.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$02 | 1 | Action. The adjacent substep survives the lethal transition. | `01:C475`, `01:C341` |
| Actor direct page | +$03 | 1 | Substep two at the lethal transition. | `01:C4EF`, `01:C521`, `01:C523` |
| Actor direct page | +$0F | 1 | Pose marker. | `01:C7E2` |
| Actor direct page | +$20 | 2 | Body geometry. | `01:C7EF` |
| Actor direct page | +$39 | 1 | Flight movement step. | `01:C7B5`, `01:C7C2`, `01:C7F5` |
| Actor direct page | +$27 | 1 | Seven-bit HP and transient hit bit. | `08:DAFD`, `08:DB09`, `08:DB28`, `08:DB36`, `01:C337` |
| Actor direct page | +$28 | 1 | Response row three on the center or two on the parasite. | `08:DAB2` |
| Weapon indexed by X | +$01 | 1 | Weapon impact phase. | `08:DB13`, `08:DB31` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:C483` | `EF C4` | `01` | `01:C4EF` | `01:C477` | Action four, free body flight. |
| `01:C4F4` | `FC C4` | `01` | `01:C4FC` | `01:C4F1` | Substep zero, trajectory. |
| `01:C4F6` | `B5 C7` | `01` | `01:C7B5` | `01:C4F1` | Substep two, motion. |
| `01:C7BA` | `C0 C7` | `01` | `01:C7C0` | `01:C7B7` | Begin flight. |
| `01:C7BC` | `E0 C7` | `01` | `01:C7E0` | `01:C7B7` | Wait for the marker. |
| `01:C7BE` | `F8 C7` | `01` | `01:C7F8` | `01:C7B7` | Integrate movement. |
| `01:C7ED` | `2A C3` | `06` | `06:C32A` | `01:C7EC` | Airborne body geometry. |
| `01:C7F9` | `8D D9 00` | encoded | `00:D98D` | `01:C7F8` | Movement service. |
| `01:C7FD` | `5E CD 08` | encoded | `08:CD5E` | `01:C7FC` | Terrain service. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:F3AA` | `0373AA` | `08:DAB9` | 1 | 2 | 2 | 2 | Operand `06:F3A4`, first byte index 6. Center row. |
| `06:F3A8` | `0373A8` | `08:DAB9` | 1 | 2 | 2 | 2 | Operand `06:F3A4`, first byte index 4. Free body row. |
| `06:F4C8` | `0374C8` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 292. Center response to a regular shot. |
| `06:F4A5` | `0374A5` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 257. Body response to ID three. |
| `06:F4A2` | `0374A2` | `08:DAD4` | 1 | 1 | 1 | 1 | Operand `06:F3A4`, first byte index 254. Body response to ID zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:C475

Body action dispatch with D=$0D18.

```asm
; Source    M   X   Instruction       Interpretation
01:C475   8   8   LDX $02
01:C477   8   8   JSR ($C47F,X)     ; After release action four enters $C4EF.
01:C47A   8   8   JSL $08C673       ; The pose service runs after the local action.
01:C47E   8   8   RTS
```

### 01:C4EF

Flight setup and movement dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:C4EF   8   8   LDX $03
01:C4F1   8   8   JMP ($C4F4,X)     ; The low-level substep advances by two.
```

### 01:C4FC

F+1. Select the leftward trajectory.

```asm
; Source    M   X   Instruction       Interpretation
01:C4FC   8   8   LDA #$01
01:C4FE   8   8   STA $2F
01:C500   8   8   LDA $11
01:C502   8   8   ASL A
01:C503   8   8   ASL A             ; Shift orientation bit six into carry.
01:C504   8   8   REP #$20
01:C506  16   8   LDA #$0140
01:C509  16   8   BCS $01:C50E      ; Carry is clear on both tests.
01:C50B  16   8   LDA #$FEC0
01:C50E  16   8   STA $1A           ; Store raw −$0140.
01:C510  16   8   LDA #$0500
01:C513  16   8   STA $1C           ; Store upward $0500.
01:C515  16   8   SEP #$20
01:C517   8   8   LDA #$0D          ; Select local pose $0D.
01:C519   8   8   JSL $08C690
01:C51D   8   8   LDA #$30
01:C51F   8   8   STA $1E           ; Set the acceleration byte to $30.
01:C521   8   8   INC $03
01:C523   8   8   INC $03           ; Movement substep two.
01:C525   8   8   RTS
```

### 01:C7B5

Flight movement dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:C7B5   8   8   LDX $39
01:C7B7   8   8   JMP ($C7BA,X)     ; Observed sequence zero, two, four.
```

### 01:C7C0

F+2. Initial branch.

```asm
; Source    M   X   Instruction       Interpretation
01:C7C0   8   8   LDA #$02
01:C7C2   8   8   STA $39           ; Advance to movement step two.
01:C7C4   8   8   LDA #$00
01:C7C6   8   8   XBA
01:C7C7   8   8   LDA #$40
01:C7C9   8   8   JSR $C944
01:C7CC   8   8   BCC $01:C7E0      ; Take the clear-carry branch on both runs.
```

### 01:C7E0

Wait for the action marker.

```asm
; Source    M   X   Instruction       Interpretation
01:C7E0   8   8   LDA #$40
01:C7E2   8   8   BIT $0F           ; Test bit six from the preceding pose update.
01:C7E4   8   8   BEQ $01:C7F7      ; Still clear until F+10.
01:C7E6   8   8   LDA $11
01:C7E8   8   8   ASL A
01:C7E9   8   8   ASL A
01:C7EA   8   8   REP #$20
01:C7EC  16   8   LDA #$C32A
01:C7EF  16   8   STA $20           ; Replace $C320 with $C32A without changing response row two.
01:C7F1  16   8   SEP #$20
01:C7F3   8   8   LDA #$04
01:C7F5   8   8   STA $39           ; The next movement step is four.
01:C7F7   8   8   RTS
```

### 01:C7F8

F+11 through the last hit. The body has left the release point.

```asm
; Source    M   X   Instruction       Interpretation
01:C7F8   8   8   JSL $00D98D       ; Advance motion before the projectile scan.
01:C7FC   8   8   JSL $08CD5E       ; Update terrain flags.
01:C800   8   8   LDA $2B
01:C802   8   8   BIT #$08
01:C804   8   8   BNE $01:C818
01:C806   8   8   AND #$03
01:C808   8   8   BNE $01:C814
01:C80A   8   8   REP #$20
01:C80C  16   8   LDA $1C
01:C80E  16   8   SEP #$20
01:C810   8   8   BMI $01:C818      ; Velocity remains nonnegative here.
01:C812   8   8   BRA $01:C822      ; Continue the current movement state.
```

### 01:C822

Return to the action caller.

```asm
; Source    M   X   Instruction       Interpretation
01:C822   8   8   RTS               ; The pose service and the damage pass follow.
```

### 08:DAB2

Response lookup with DBR=$06 and X addressing a live weapon.

```asm
; Source    M   X   Instruction       Interpretation
08:DAB2  16  16   LDA $28
08:DAB4  16  16   AND #$00FF
08:DAB7  16  16   ASL A             ; Double the receiver row number.
08:DAB8  16  16   TAY
08:DAB9  16  16   LDA $F3A4,Y       ; Read the little-endian row offset.
08:DABC  16  16   CLC
08:DABD  16  16   ADC $0000         ; Add the saved weapon column.
08:DAC0  16  16   TAY
08:DAC1  16  16   SEP #$20
08:DAC3   8  16   STZ $0005
08:DAC6   8  16   LDA $0000
08:DAC9   8  16   STA $1F2F         ; Remember this column separately.
08:DACC   8  16   LDA #$01
08:DACE   8  16   STA $0004
08:DAD1   8  16   LDA #$00
08:DAD3   8  16   XBA
08:DAD4   8  16   LDA $F3A4,Y       ; The body takes eight from ID three and three from ID zero.
08:DAD7   8  16   BPL $08:DAE7
```

### 08:DAFD

Subtract the response in byte width.

```asm
; Source    M   X   Instruction       Interpretation
08:DAFD   8  16   LDA $27
08:DAFF   8  16   AND #$7F          ; Clear the high hit flag in A.
08:DB01   8  16   SEC
08:DB02   8  16   SBC $F3A4,Y       ; The final ordinary hit has two points left to consume.
08:DB05   8  16   BMI $08:DB28      ; Negative result on the lethal body hit.
08:DB07   8  16   BEQ $08:DB28
08:DB09   8  16   STA $27
08:DB0B   8  16   LDA #$20
08:DB0D   8  16   JSL $00851E
08:DB11   8  16   LDA #$08
08:DB13   8  16   STA $0001,X       ; Nonlethal hit sends this projectile to phase eight.
08:DB16   8  16   STZ $0002,X
08:DB19   8  16   STZ $0003,X
08:DB1C   8  16   LDA $000A,X
08:DB1F   8  16   CMP #$0F
08:DB21   8  16   BEQ $08:DB34
08:DB23   8  16   INC $0030,X       ; Disable further collisions by this shot.
08:DB26   8  16   BRA $08:DB34
```

### 08:DB28

Clamp the lethal result and post the hit bit.

```asm
; Source    M   X   Instruction       Interpretation
08:DB28   8  16   STZ $27           ; Clear the receiver HP.
08:DB2A   8  16   LDA #$FF
08:DB2C   8  16   STA $0004
08:DB2F   8  16   LDA #$06
08:DB31   8  16   STA $0001,X       ; Lethal weapon phase six.
08:DB34   8  16   LDA #$80
08:DB36   8  16   TSB $27           ; Set bit seven, leaving the body at $80.
```

### 01:C333

Body-local damage return.

```asm
; Source    M   X   Instruction       Interpretation
01:C333   8   8   LDA #$0E
01:C335   8   8   TRB $11
01:C337   8   8   LDA $27
01:C339   8   8   AND #$7F          ; Inspect only the low seven bits.
01:C33B   8   8   BNE $01:C343      ; Both successful and lethal responses observed.
01:C33D   8   8   LDA #$04
01:C33F   8   8   STA $01           ; D changes the major state to four.
01:C341   8   8   STZ $02           ; Clear action only. Substep two is preserved.
01:C343   8   8   JSL $08D752
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-01c918.md`
- `docs/parity/native-code/x2/x2-shared-01c9b1.md`
- `docs/parity/native-code/x2/x2-shared-018b09.md`
- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-buster-storage.md`
- `tools/parity/test_x2_pararoid_teardown.py`
- `tools/parity/test_x2_pararoid_receivers.py`
- `tools/parity/test_x2_pararoid_tube.py`
- `tools/parity/test_x2_bank01_buster.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38FreeMotion.cs`
- `tools/parity/test_x2_pararoid_full_hp.py`

## Open questions

- Stage 01, independent marker 62 and 118 tests. Start at visit 2197 in the aligned room fixture from test_x2_pararoid_tube. Supply only pad, clock and queue reset thereafter. The scheduler, camera, floor, projectile motion, contacts, ownership and cleanup run continuously. Both deployments start the fight with X at 16, center at 30 and parasite at 36. These tests exclude other room events, the approach through the whole stage and display hardware.
- For markers 62 and 118 respectively, T is the tenth center hit on 2775 and 2541. F is the first free body visit on 3054 and 2821. D is the lethal body hit at F+19.
- Pulse fire every other visit from F+1 through F+19. Hold jump from F+9 through F+19. The five initial regular hits land at odd ages 1–9 or even ages 2–10. The remaining five land at odd ages 11–19 in both fights. Remove only jump and the body has ten HP at F+19. With the jump X still has all sixteen HP at cleanup.
- The last hit leaves pose $B1, action word $0200 and coordinates (2988,389) or (3999,1925). The action word becomes $0202 on D+1. The body remains in place and submits to group zero on even clock values through D+179. Center and lower still submit to group four through D+109, including their header-clear visit. The item word $0202 appears at the lethal coordinates on D+180.
- Eleven effects spawn at 16-visit intervals. The last effect starts at D+176 or D+169 and remains queued for 22 visits. The last observed clears are D+198 and D+191. The first room retains the reworked foreground strip and the second its original strip. Pointer submissions alone cannot establish displayed pixels.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md B94–B98. Source comparison only. PararoidS38.OnBreak hides the body on death. These queue, timer and effect lifetimes give separate checks for the aftermath. The immediate lethal control in test_x2_pararoid_teardown has a different age at death and retains pose $B2.
