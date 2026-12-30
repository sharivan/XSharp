# X1 — Ship-launched Sky Claw, six rising steps or all 32

X1 USA v1.0, $87:C5B0 at headerless file offset $03C5B0. The hull creates $49 with negative parameter $81 at (5492,384) on 1677. The live camera permits only six rising updates. An independent slot control keeps the actor within range for all 32. On the last update the actor selects patrol before moving upward once more.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hull $0E68 | +$34 | 1 | Child timer, distinct from the hull motion timer. | `82:D97A`, `82:D980` |
| Actor direct page | +$02 | 1 | Action. | `87:C3C2`, `87:C3D5`, `87:C5CC` |
| Actor direct page | +$03 | 1 | Action step. | `87:C5B0`, `87:C5B4`, `87:C5CE` |
| Actor direct page | +$1C | 2 | Signed upward velocity. | `87:C5B8`, `87:C5BC` |
| Actor direct page | +$33 | 1 | Remaining rise steps. | `87:C5C0`, `87:C5C8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C40A` | `B0 C5` | `87` | `87:C5B0` | `87:C3D7` | Ship launch. |
| `82:D983` | `21 83 82` | encoded | `82:8321` | `82:D982` | Regular slot search. |
| `87:C3C6` | `6E 80 82` | encoded | `82:806E` | `87:C3C5` | Margin test. |
| `87:C3CC` | `FE C6 87` | encoded | `87:C6FE` | `87:C3CB` | Early release. |
| `87:C5C5` | `07 8F 84` | encoded | `84:8F07` | `87:C5C4` | Initialize sequence. |
| `87:C5D1` | `5D 82 82` | encoded | `82:825D` | `87:C5D0` | Vertical movement. |
| `87:C5D5` | `EA 8E 84` | encoded | `84:8EEA` | `87:C5D4` | Sequence update. |
| `87:C703` | `98 83 82` | encoded | `82:8398` | `87:C702` | Clear slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 82:D97A

Spend the hull's timer before the bomb roster.

```asm
; Source    M   X   Instruction       Interpretation
82:D97A   8   8   DEC $34
82:D97C   8   8   BNE $82:D9AA      ; Return until zero.
82:D97E   8   8   LDA #$78
82:D980   8   8   STA $34           ; Reload 120 before the allocation.
82:D982   8   8   JSL $828321       ; Try a regular actor slot.
```

### 82:D986

Store ID, parameter and two integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:D986   8  16   BNE $82:D9A8
82:D988   8  16   INC $0000,X       ; Activate $1068 on 1677.
82:D98B   8  16   LDA #$49
82:D98D   8  16   STA $000A,X       ; ID $49.
82:D990   8  16   LDA #$81
82:D992   8  16   STA $000B,X       ; Parameter $81.
82:D995   8  16   REP #$21
82:D997  16  16   LDA $05
82:D999  16  16   ADC #$0014        ; Add twenty to 5472.
82:D99C  16  16   STA $0005,X
82:D99F  16  16   LDA $08
82:D9A1  16  16   CLC
82:D9A2  16  16   ADC #$0000
82:D9A5  16  16   STA $0008,X       ; Copy integer Y 384.
82:D9A8  16  16   SEP #$30
82:D9AA   8   8   RTS
```

### 87:C3BC

Constructor selects the high-bit variant.

```asm
; Source    M   X   Instruction       Interpretation
87:C3BC   8   8   LDA $0B
87:C3BE   8   8   BPL $87:C3C4      ; The negative parameter takes the fallthrough.
87:C3C0   8   8   LDA #$06
87:C3C2   8   8   STA $02           ; Set action six before returning from the first visit.
87:C3C4   8   8   RTL
```

### 87:C3C5

Test the camera margin before taking any step.

```asm
; Source    M   X   Instruction       Interpretation
87:C3C5   8   8   JSL $82806E       ; Old Y 376 and top 440 pass. The same Y with top 441 fails.
87:C3C9   8   8   BCC $87:C3CF
87:C3CB   8   8   JML $87C6FE       ; Leave without spending another timer tick.
```

### 87:C3CF

Dispatch through the fourth word.

```asm
; Source    M   X   Instruction       Interpretation
87:C3CF   8   8   LDA $7F8378
87:C3D3   8   8   STA $11
87:C3D5   8   8   LDX $02
87:C3D7   8   8   JSR ($C404,X)     ; Even offset six reaches the rising action.
```

### 87:C5B0

Initialize and decrement on the same visit.

```asm
; Source    M   X   Instruction       Interpretation
87:C5B0   8   8   LDX $03
87:C5B2   8   8   BNE $87:C5C8      ; On re-entry go directly to the timer.
87:C5B4   8   8   INC $03           ; Step one.
87:C5B6   8   8   LDA #$80
87:C5B8   8   8   STA $1C           ; Low speed byte $80.
87:C5BA   8   8   LDA #$01
87:C5BC   8   8   STA $1D           ; High byte one. Upward velocity 384 subpixels.
87:C5BE   8   8   LDA #$20
87:C5C0   8   8   STA $33           ; Load 32.
87:C5C2   8   8   LDA #$00
87:C5C4   8   8   JSL $848F07       ; Request selector zero once.
87:C5C8   8   8   DEC $33           ; First update leaves 31.
87:C5CA   8   8   BNE $87:C5D0      ; Counts 31 through one bypass the reset.
87:C5CC   8   8   STZ $02           ; At zero switch to the patrol action.
87:C5CE   8   8   STZ $03           ; Reset the substep before the last rise.
87:C5D0   8   8   JSL $82825D       ; Integrate all 32 displacements when in range.
87:C5D4   8   8   JSL $848EEA       ; Advance the sequence before returning.
87:C5D8   8   8   RTS
```

### 87:C6FE

The linked high-bit variant clears its physical record.

```asm
; Source    M   X   Instruction       Interpretation
87:C6FE   8   8   LDA $0B
87:C700   8   8   BPL $87:C706      ; Skip the other retirement path.
87:C702   8   8   JML $828398       ; Y 375, remaining count 26 on the observed early release.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-21.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-16.md`
- `docs/parity/native-code/x1/x1-pool-f336-0c.md`
- `docs/parity/native-code/x1/x1-actor-28.md`
- `docs/parity/native-code/x1/x1-actor-4b.md`
- `docs/parity/native-code/x1/x1-shared-82e3ff.md`
- `docs/parity/native-code/x1/x1-service-84a4ab.md`
- `docs/parity/native-code/x1/x1-shared-87c44a.md`
- `tools/parity/test_x1_chameleon_axemax.py`
- `tools/parity/test_x1_sky_claw_capture.py`
- `tools/parity/test_x1_cave_path.py`
- `tools/parity/test_x1_anglerge.py`
- `tools/parity/test_x1_anglerge_window.py`
- `tools/parity/native_x1_stage01_columns.py`
- `tools/parity/test_x1_ship_launch.py`
- `tools/parity/test_x1_bank83_riders.py`
- `tools/parity/test_x1_launch_course.py`

## Open questions

- Stage 01 checkpoint one. Use the foreground, player and READY setup of test_x1_chameleon_axemax. Execute the reset seed store. Starting on visit 175, supply controller words and consume the queues. Retain the camera, terrain, scan cursor, HP, inventory, actors and draws through visit 2419. There is no real-time interrupt, device feedback, concurrent transfer, scanline or display model.
- Continue right with the jump intervals in JUMPS. Release all buttons from 1826 through 1853. Tap left on 2308, walk right twice, then idle. A second path omits the 1355 through 1403 jump on a copy after visit 1354 and stops at $80:9AD6 on 1568.
- Use the action and facing windows from the Sky Claw test and the fall suffix at $81:8542 on the listed falls. Retain the stack and WRAM over independent contact and effect suffixes at $84:9D23 and $84:A484. Omit the external reads and local counter updates. Four contacts and sixteen effects cannot set the sign bit from zero. Only $80:9A75 and $82:E416 may consult the respective counters.
- On 1678 through 1683 the child rises from Y 384 to 375. The camera top after 1683 is 441 and the next actor pass releases it. The separate slot test holds player (5333,554) and camera left 5205. Camera top 384 allows Y 336 after step 32. Visit 33 initializes patrol and 34 moves left 384 subpixels.
- A11 and A12 in docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison to XSharp master 999a448e642383ac27becbd99b747a622864db12 under XSharp.Objects.X1. X1SinkingShip.cs Replenish and XSharpShared/Engine/Enemies/X1/X1SkyClawControl.cs Advance use the same subtype, speed, timer and final motion. The full 32-step control uses a fixed camera. The earlier release occurs in the checkpoint route.
