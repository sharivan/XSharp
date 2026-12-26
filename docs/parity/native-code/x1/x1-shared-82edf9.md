# X1 — Stage portraits, equipment display and the sign that freezes a sequence

X1 USA v1.0, $82:EDF9 at headerless file offset $016DF9. Small ID $10 shares an initializer and four different continuation modes. Mode zero can retire a child. Mode two holds the first negative sequence marker but continues visibility tests. Mode four advances despite that marker. Mode six holds like mode two with wider camera bounds. The initial stage-seven portrait changes mode two animation updates before it could reach its marker.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Small slot | +$01 | 1 | Primary initialization flag. | `82:ED9E`, `82:EDA2` |
| Small slot | +$02 | 1 | Continuation mode selected by the producer. | `82:EDD2` |
| Small slot | +$0A | 1 | Small-table ID $10. | `80:D36B` |
| Small slot | +$0B | 1 | Descriptor subtype. | `82:EDA4` |
| Small slot | +$0F | 1 | Signed marker retained during the held pose. | `82:EDF9`, `82:EE0D` |
| Small slot | +$11 | 1 | Prior high flags and lookup nibble. | `82:EDB3`, `82:EDB7`, `82:EDBF` |
| Small slot | +$12 | 1 | Submission queue offset. | `82:EDC4` |
| Small slot | +$16 | 1 | Assembly group. | `82:EDC9` |
| Small slot | +$18 | 1 | Lookup result for descriptor byte zero. | `82:EDB1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F3EF` | `A7 F4` | `80` | `80:F4A7` | `80:D36F` | Small slot ID $10. |
| `80:F4A8` | `9E ED 82` | encoded | `82:ED9E` | `80:F4A7` | Long handler. |
| `82:EDCF` | `07 8F 84` | encoded | `84:8F07` | `82:EDCE` | Initialize sequence. |
| `82:EDFE` | `EA 8E 84` | encoded | `84:8EEA` | `82:EDFD` | Conditional tick. |
| `82:EE02` | `B4 80 82` | encoded | `82:80B4` | `82:EE01` | Narrow visibility. |
| `82:EE06` | `EA 8E 84` | encoded | `84:8EEA` | `82:EE05` | Unconditional tick. |
| `82:EE0A` | `B4 80 82` | encoded | `82:80B4` | `82:EE09` | Narrow visibility. |
| `82:EE12` | `EA 8E 84` | encoded | `84:8EEA` | `82:EE11` | Conditional tick. |
| `82:EE16` | `8F 80 82` | encoded | `82:808F` | `82:EE15` | Wide visibility. |
| `82:EDD7` | `DF ED` | `82` | `82:EDDF` | `82:EDD4` | Mode 0. Retire on sign, documented in x1-shared-87cf38. |
| `82:EDD9` | `F9 ED` | `82` | `82:EDF9` | `82:EDD4` | Mode 2. Hold and submit. |
| `82:EDDB` | `05 EE` | `82` | `82:EE05` | `82:EDD4` | Mode 4. Advance and submit. |
| `82:EDDD` | `0D EE` | `82` | `82:EE0D` | `82:EDD4` | Mode 6. Hold and submit with wider bounds. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:DD31` | `035D31` | `82:EDA9`, `82:EDC6`, `82:EDCB`, `82:EDC1` | 4 | 4 | 1 + 1 + 1 + 1 | 16 | Operand `86:DD21`, first byte index 16. Subtypes $04 through $07. Four fields are read at initialization. |
| `86:DD71` | `035D71` | `82:EDA9`, `82:EDC6`, `82:EDCB`, `82:EDC1` | 6 | 4 | 1 + 1 + 1 + 1 | 24 | Operand `86:DD21`, first byte index 80. Subtypes $14 through $19. Four fields are read at initialization. |
| `86:DD99` | `035D99` | `82:EDA9`, `82:EDC6`, `82:EDCB`, `82:EDC1` | 2 | 4 | 1 + 1 + 1 + 1 | 8 | Operand `86:DD21`, first byte index 120. Subtypes $1E through $1F. Four fields are read at initialization. |
| `86:DDA5` | `035DA5` | `82:EDA9`, `82:EDC6`, `82:EDCB`, `82:EDC1` | 6 | 4 | 1 + 1 + 1 + 1 | 24 | Operand `86:DD21`, first byte index 132. Subtypes $21 through $26. Four fields are read at initialization. |
| `86:DDC5` | `035DC5` | `82:EDA9`, `82:EDC6`, `82:EDCB`, `82:EDC1` | 4 | 4 | 1 + 1 + 1 + 1 | 16 | Operand `86:DD21`, first byte index 164. Subtypes $29 through $2C. Four fields are read at initialization. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D36B

Small slot at D in $1928..1CE8, stride $20. M8/X8, DBR $86, binary mode. Only the selector part of the scan in x1-actor-64 is repeated.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A             ; Double the local ID. The caller has cleared +$0E bit seven.
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Near call through a bank-$80 word.
```

### 80:F4A7

Shared bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F4A7   8   8   JSL $82ED9E       ; Cross into bank $82. The tail calls return here with RTL.
80:F4AB   8   8   RTS
```

### 82:ED9E

Common initialization in x1-shared-87cf38. Review the table fields for all eight first-visit stage introductions and the equipment display.

```asm
; Source    M   X   Instruction       Interpretation
82:ED9E   8   8   LDA $01
82:EDA0   8   8   BNE $82:EDD2      ; Any nonzero primary byte enters the mode dispatcher.
82:EDA2   8   8   INC $01           ; Primary becomes one.
82:EDA4   8   8   LDA $0B
82:EDA6   8   8   ASL A
82:EDA7   8   8   ASL A
82:EDA8   8   8   TAY               ; Y = four times the subtype modulo 256. The reviewed indices fit.
82:EDA9   8   8   LDA $DD21,Y       ; Byte zero is the lookup index for the two runtime arrays.
82:EDAC   8   8   TAX
82:EDAD   8   8   LDA $7F8200,X
82:EDB1   8   8   STA $18           ; Tile-base field.
82:EDB3   8   8   LDA $11
82:EDB5   8   8   AND #$70
82:EDB7   8   8   STA $11
82:EDB9   8   8   LDA $7F8300,X
82:EDBD   8   8   AND #$0F
82:EDBF   8   8   TSB $11           ; Keep prior bits 4..6 and merge only the low nibble of the lookup result.
82:EDC1   8   8   LDA $DD24,Y       ; Byte three selects the submission queue.
82:EDC4   8   8   STA $12
82:EDC6   8   8   LDA $DD22,Y       ; Byte one is the assembly group.
82:EDC9   8   8   STA $16
82:EDCB   8   8   LDA $DD23,Y       ; Byte two selects the animation.
82:EDCE   8   8   JML $848F07       ; Load its first entry. No visibility test on this initialization path.
```

### 82:EDD2

Later visits. Read an even byte offset, independent of subtype.

```asm
; Source    M   X   Instruction       Interpretation
82:EDD2   8   8   LDX $02
82:EDD4   8   8   JMP ($EDD7,X)     ; Each of four near words leads to a long tail transfer.
```

### 82:EDF9

Mode two for the opening portrait at $1988, then the second pose at $1928.

```asm
; Source    M   X   Instruction       Interpretation
82:EDF9   8   8   LDA $0F           ; Load the marker from the preceding sequence update.
82:EDFB   8   8   BMI $82:EE01      ; N set skips the tick. The slot and timer remain intact.
82:EDFD   8   8   JSL $848EEA       ; One sequence tick when the sign is clear.
82:EE01   8   8   JML $8280B4       ; Always test relative X in [−32,288) and Y in [−16,240). A rejected position clears visibility only.
```

### 82:EE05

Mode four in x1-actor-64 is also selected by $80:978D when the first stage portrait is reinitialized.

```asm
; Source    M   X   Instruction       Interpretation
82:EE05   8   8   JSL $848EEA       ; Unconditional tick. The two consecutive updates at $80:979D and $80:97A0 initialize and tick within one scene visit.
82:EE09   8   8   JML $8280B4       ; Use the same narrow bounds.
```

### 82:EE0D

Mode six selected by $80:AF9F in the equipment display.

```asm
; Source    M   X   Instruction       Interpretation
82:EE0D   8   8   LDA $0F
82:EE0F   8   8   BMI $82:EE15      ; Freeze on a negative marker. The four observed equipment entries begin in this state.
82:EE11   8   8   JSL $848EEA       ; The synthetic $7F control still decrements the timer.
82:EE15   8   8   JML $82808F       ; Relative X in [−96,352) and Y in [−80,304). The continuation uses the common queue.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-809604.md`
- `docs/parity/native-code/x1/x1-shared-80abb0.md`
- `docs/parity/native-code/x1/x1-actor-64.md`
- `docs/parity/native-code/x1/x1-shared-87cf38.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `tools/parity/test_x1_bank80_scenes.py`
- `tools/parity/test_x1_scene_services.py`
- `XSharp/Engine/Demos/X1StageOpening.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `tools/parity/test_x1_scene_bridges.py`

## Open questions

- test_stage_card_first_negative_marker_and_held_duration counts initialization as zero. In stage order 1..8 the two mode-two markers are (40,54), (30,188), (0,60), (0,37), (0,47), (16,38), (121,48), (109,27). Each second pose reaches its marker before the corresponding phase-$10 delay in x1-shared-809604. These are isolated slot updates with drained queues.
- test_stage_seven_replacement_precedes_the_isolated_marker distinguishes sequence length from scene lifetime. There are 88 updates in phase two and 31 in phase four. During phase six the first 15 visits omit the update. The sixteenth changes the fourth slot before any more ticks. The marker measured at 121 belongs only to an isolated extension. A negative marker freezes mode two on the next visit, while the new mode four always calls $84:8EEA.
- test_demo_equipment_holds_the_same_marker_with_wider_bounds starts all four equipment slots through $80:AF80, then varies the camera bounds and marker. test_initial_small_scan_releases_only_mode_zero_on_the_sign uses the complete small scan to distinguish release from a frozen pose. These tests establish visibility gates, without determining rendered pixels.
- X1StageOpening.LoadingIntro tracks the startup sequence. GameManager completion policy does not provide a per-slot model of the stage portraits. Keep these timings separate from in-level boss introduction timers. Counterparts for these particular X1 scenes in X2 or X3 have not been demonstrated.
