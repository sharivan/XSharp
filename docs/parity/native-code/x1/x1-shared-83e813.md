# X1 — Stage 09 Vile armor, camera equality and independent window reservations

X1 USA v1.0, $83:E813 at headerless file offset $01E813. The $67/00 event at $85:9E5B starts an encounter at (2864,1422). Normal entry locks player action and writes requested bounds 2688. The active wait compares current camera X to the effective left bound, then attempts a window and two portraits. The sign of the window flag controls release. This links the missing setup, response tail $83:E8B8, pose restart $83:E925 and control release $83:E939 in one dispatch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Group $52 at $AF:C600 | +$0004 | 2 | Selector $02. Add the word to the group base for $AF:C632. Initial duration 8, marker $80 and image $00. | `83:E85A`, `83:E927` |
| D = regular actor, $0E68 in the probe | +$01 | 1 | Primary phase. | `83:E7E1` |
| D = regular actor, $0E68 in the probe | +$02 | 1 | Action. | `83:E850`, `83:E866` |
| D = regular actor, $0E68 in the probe | +$03 | 1 | Wait substate. | `83:E8E2`, `83:E8F4` |
| D = regular actor, $0E68 in the probe | +$11 | 1 | Presentation flags. | `83:E8B0`, `83:E8B6` |
| D = regular actor, $0E68 in the probe | +$1E | 2 | Vertical and horizontal accelerations. | `83:E83D` |
| D = regular actor, $0E68 in the probe | +$20 | 2 | Descriptor. | `83:E834` |
| D = regular actor, $0E68 in the probe | +$26 | 1 | Body damage. | `83:E81F` |
| D = regular actor, $0E68 in the probe | +$27 | 1 | HP. | `83:E823` |
| D = regular actor, $0E68 in the probe | +$28 | 1 | Response row. | `83:E829` |
| D = regular actor, $0E68 in the probe | +$30 | 1 | Encounter hold flag. | `83:E817`, `83:E939` |
| D = regular actor, $0E68 in the probe | +$32 | 1 | Recoil state. | `83:E82D` |
| D = regular actor, $0E68 in the probe | +$33 | 1 | Facing override. | `83:E819`, `83:E8B4` |
| D = regular actor, $0E68 in the probe | +$36 | 2 | Recoil speed. | `83:E836` |
| D = regular actor, $0E68 in the probe | +$38 | 2 | Saved motion. | `83:E838` |
| D = regular actor, $0E68 in the probe | +$3B | 1 | HP baseline. | `83:E825` |
| Low WRAM | $1E4D | 2 | Camera X. | `83:E8E8` |
| Low WRAM | $1E56 | 2 | Effective left limit. | `83:E8EB` |
| Low WRAM | $1E5E | 2 | Requested left. | `83:E7FC`, `83:E842` |
| Low WRAM | $1E60 | 2 | Requested right. | `83:E7FF`, `83:E845` |
| Low WRAM | $1F49 | 1 | Encounter latch. | `83:E852`, `83:E8F6` |
| Low WRAM | $1F2C | 1 | Bit seven of the panel flag. | `83:E92C` |
| Low WRAM | $1F7D | 1 | Encounter state. | `83:E7EC`, `83:E8F9`, `83:E933` |
| Low WRAM | $1F81 | 1 | State mirror. | `83:E936` |
| Low WRAM | $0C11 | 1 | Player facing. | `83:E91F` |
| Low WRAM | $0C2F | 1 | Player body suppression. | `83:E8B8` |
| Low WRAM | $0000 | 1 | Window parameter copied to +$04. | `83:E902` |
| Low WRAM | $0002 | 1 | Window parameter copied to +$05. | `83:E907` |
| Low WRAM | $0004 | 1 | Window parameter copied to +$07. | `83:E90C` |
| Low WRAM | $0006 | 1 | Window parameter copied to +$08. | `83:E911` |
| Low WRAM | $0008 | 1 | Window parameter copied to +$06. | `83:E916` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9C1` | `CA FB` | `80` | `80:FBCA` | `80:D55A` | Actor $67. |
| `83:E7E6` | `EC E7` | `83` | `83:E7EC` | `83:E7E3` | Offset $00. Setup. |
| `83:E7E8` | `5E E8` | `83` | `83:E85E` | `83:E7E3` | Offset $02. Active. |
| `83:E7EA` | `51 EE` | `83` | `83:EE51` | `83:E7E3` | Offset $04. Later phase outside this probe. |
| `83:E832` | `3B CF` | `86` | `86:CF3B` | `83:E831` | Body and terrain descriptor in DBR $86. |
| `83:E8E0` | `E2 E8` | `83` | `83:E8E2` | `83:E868` | Action $1A. Wait for the camera and the window. |
| `80:FBCB` | `E1 E7 83` | encoded | `83:E7E1` | `80:FBCA` | Call actor $67 with the same D. |
| `83:E805` | `1F EF` | `83` | `83:EF1F` | `83:E804` | Try $66/08. |
| `83:E808` | `08 D8 88` | encoded | `88:D808` | `83:E807` | Request $69 through its separate helper. |
| `83:E80C` | `98 83 82` | encoded | `82:8398` | `83:E80B` | Release this slot. |
| `83:E810` | `7D 82 82` | encoded | `82:827D` | `83:E80F` | Initialize the common actor fields. |
| `83:E84B` | `E6 9F 84` | encoded | `84:9FE6` | `83:E84A` | Player action $1E, step zero, mirror to $0C16. |
| `83:E856` | `1F EF` | `83` | `83:EF1F` | `83:E855` | Try one actor $66 with parameter eight in the regular pool. |
| `83:E85B` | `07 8F 84` | encoded | `84:8F07` | `83:E85A` | Tail-call group $52 selector two. |
| `83:E91A` | `4A F7 83` | encoded | `83:F74A` | `83:E919` | Try effect $2A. Only success sets $1F2C bit seven. |
| `83:E923` | `00 EF` | `83` | `83:EF00` | `83:E922` | Ask for portraits in the regular actor pool. |
| `83:E928` | `07 8F 84` | encoded | `84:8F07` | `83:E927` | Restart group $52 selector two even after exhausted pools. |
| `83:EF06` | `21 83 82` | encoded | `82:8321` | `83:EF05` | Scan the regular actor pool. |
| `83:E93C` | `FE 9F 84` | encoded | `84:9FFE` | `83:E93B` | Release the player before the call. |
| `83:E942` | `A2 87 80` | encoded | `80:87A2` | `83:E941` | Observe CPU request $1E at the call boundary. |
| `83:E948` | `F1 86` | `83` | `83:86F1` | `83:E947` | Commit action zero with reset substate. |
| `83:E8BF` | `03 9B 84` | encoded | `84:9B03` | `83:E8BE` | Check contact with the player. |
| `83:E8C3` | `BE 91 84` | encoded | `84:91BE` | `83:E8C2` | Run terrain even while the panel is active. |
| `AF:A0F6` | `00 C6 AF` | encoded | `AF:C600` | `83:E85A` | Group $52. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:D800` | `035800` | `83:EF13` | 2 | 1 | 1 | 2 | Portrait variants $04 and $07. The higher address is consumed first. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

$80:D546 saves the current integer position before this regular-actor lookup. D selects one of fifteen records. M8/X8 and DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Read actor ID.
80:D558   8   8   ASL A             ; ASL selects a 16-bit table entry.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read from program bank $80.
```

### 80:FBCA

Selected bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FBCA   8   8   JSL $83E7E1       ; Call actor $67 with the same D.
80:FBCE   8   8   RTS               ; Return to the regular actor sweep.
```

### 83:E7E1

Actor $67 at D = $0E68, binary mode, DBR $86. Separate the regular-actor phase from the even action.

```asm
; Source    M   X   Instruction       Interpretation
83:E7E1   8   8   LDX $01           ; Load primary phase.
83:E7E3   8   8   JMP ($E7E6,X)     ; Jump within program bank $83.
```

### 83:E7EC

Re-entry tests from x1-actor-66.

```asm
; Source    M   X   Instruction       Interpretation
83:E7EC   8   8   LDA $1F7D
83:E7EF   8   8   CMP #$03          ; Already three skips every allocation.
83:E7F1   8   8   BEQ $83:E80B
83:E7F3   8   8   CMP #$02
83:E7F5   8   8   BNE $83:E80F      ; Only two takes the extra spawn path.
83:E7F7   8   8   REP #$20
83:E7F9  16   8   LDA #$0A80
83:E7FC  16   8   STA $1E5E         ; Request the left bound.
83:E7FF  16   8   STA $1E60         ; Same right bound.
83:E802  16   8   SEP #$20
83:E804   8   8   JSR $EF1F         ; Try $66/08.
83:E807   8   8   JSL $88D808       ; Request $69 through its separate helper.
83:E80B   8   8   JML $828398       ; Release this slot.
```

### 83:E80F

Ordinary first visit, also taken for encounter state one.

```asm
; Source    M   X   Instruction       Interpretation
83:E80F   8   8   JSL $82827D       ; Initialize the common actor fields.
83:E813   8   8   LDA #$04
83:E815   8   8   STA $12           ; Set priority value four.
83:E817   8   8   STA $30           ; Hold flag four.
83:E819   8   8   STZ $33           ; Clear facing override.
83:E81B   8   8   STZ $2F
83:E81D   8   8   LDA #$06
83:E81F   8   8   STA $26           ; Body damage six.
83:E821   8   8   LDA #$7F
83:E823   8   8   STA $27           ; 127 HP.
83:E825   8   8   STA $3B           ; Save recoil baseline.
83:E827   8   8   LDA #$03
83:E829   8   8   STA $28           ; Receiver row three.
83:E82B   8   8   STZ $10
83:E82D   8   8   STZ $32           ; No recoil.
83:E82F   8   8   REP #$20
83:E831  16   8   LDA #$CF3B
83:E834  16   8   STA $20           ; Use the $86:CF3B descriptor shared by the Intro actor.
83:E836  16   8   STZ $36           ; Clear recoil speed.
83:E838  16   8   STZ $38           ; Clear saved motion word.
83:E83A  16   8   LDA #$0040
83:E83D  16   8   STA $1E           ; Gravity 64, horizontal decrement zero.
83:E83F  16   8   LDA #$0A80
83:E842  16   8   STA $1E5E         ; Request left 2688.
83:E845  16   8   STA $1E60         ; Request right 2688.
83:E848  16   8   SEP #$20
83:E84A   8   8   JSL $849FE6       ; Player action $1E, step zero, mirror to $0C16.
83:E84E   8   8   LDA #$1A
83:E850   8   8   STA $02           ; Camera wait.
83:E852   8   8   STA $1F49         ; Copy $1A to the encounter latch.
83:E855   8   8   JSR $EF1F         ; Try one actor $66 with parameter eight in the regular pool.
83:E858   8   8   LDA #$02
83:E85A   8   8   JML $848F07       ; Tail-call group $52 selector two.
```

### 83:E866

Stage 09 actor $67. M8/X8, DBR $86, binary mode and D at the actor. Return to the response pass in x1-shared-83cbb2.

```asm
; Source    M   X   Instruction       Interpretation
83:E866   8   8   LDX $02           ; Even action byte. X is a byte offset.
83:E868   8   8   JSR ($E8C6,X)     ; Short call within this program bank.
```

### 83:E8E2

Initial wait. A match advances the substate before any allocation. A failed attempt is not retried.

```asm
; Source    M   X   Instruction       Interpretation
83:E8E2   8   8   LDX $03
83:E8E4   8   8   BNE $83:E92C      ; Nonzero goes straight to the sign check.
83:E8E6   8   8   REP #$20
83:E8E8  16   8   LDA $1E4D         ; Actual horizontal scroll.
83:E8EB  16   8   CMP $1E56         ; Compare the effective bound, even if the requested value differs.
83:E8EE  16   8   SEP #$20          ; Narrow A without disturbing Z.
83:E8F0   8   8   BNE $83:E92B      ; Mismatch waits.
83:E8F2   8   8   LDA #$02
83:E8F4   8   8   STA $03           ; Commit substate two.
83:E8F6   8   8   STZ $1F49         ; Unlock the encounter latch.
83:E8F9   8   8   LDA $1F7D
83:E8FC   8   8   CMP #$01
83:E8FE   8   8   BEQ $83:E92B      ; Encounter state one skips window, portraits, facing and pose refresh.
83:E900   8   8   LDA #$80
83:E902   8   8   STA $0000         ; First byte argument.
83:E905   8   8   LDA #$50
83:E907   8   8   STA $0002         ; Second argument.
83:E90A   8   8   LDA #$58
83:E90C   8   8   STA $0004         ; Third argument.
83:E90F   8   8   LDA #$30
83:E911   8   8   STA $0006         ; Fourth argument.
83:E914   8   8   LDA #$11
83:E916   8   8   STA $0008         ; Window selector $11.
83:E919   8   8   JSL $83F74A       ; Try effect $2A. Only success sets $1F2C bit seven.
83:E91D   8   8   LDA #$40
83:E91F   8   8   STA $0C11         ; Face the player right regardless of window success.
83:E922   8   8   JSR $EF00         ; Ask for portraits in the regular actor pool.
83:E925   8   8   LDA #$02
83:E927   8   8   JSL $848F07       ; Restart group $52 selector two even after exhausted pools.
83:E92B   8   8   RTS               ; Defer the sign test to the next visit.
```

### 83:EF00

Two portrait requests in x1-actor-3c. X16 holds a slot address on success. Y16 walks the parameters backward.

```asm
; Source    M   X   Instruction       Interpretation
83:EF00   8   8   REP #$10
83:EF02   8  16   LDY #$0001        ; Start at offset one.
83:EF05   8  16   JSL $828321       ; Scan the regular actor pool.
83:EF09   8  16   BNE $83:EF1C      ; Stop after the first failure.
83:EF0B   8  16   INC $0000,X
83:EF0E   8  16   LDA #$3C
83:EF10   8  16   STA $000A,X       ; ID $3C.
83:EF13   8  16   LDA $D800,Y       ; Read seven then four from DBR $86.
83:EF16   8  16   STA $000B,X       ; Write the variant.
83:EF19   8  16   DEY
83:EF1A   8  16   BPL $83:EF05      ; Repeat once.
83:EF1C   8  16   SEP #$10          ; Narrow indexes.
83:EF1E   8   8   RTS
```

### 83:E92C

Closing the window or a skipped allocation.

```asm
; Source    M   X   Instruction       Interpretation
83:E92C   8   8   LDA $1F2C
83:E92F   8   8   BMI $83:E94A      ; Only the sign bit keeps waiting.
83:E931   8   8   LDA #$01
83:E933   8   8   STA $1F7D         ; Publish encounter state one.
83:E936   8   8   STA $1F81         ; Mirror it.
83:E939   8   8   STZ $30           ; Clear hold flag.
83:E93B   8   8   JSL $849FFE       ; Release the player before the call.
83:E93F   8   8   LDA #$1E
83:E941   8   8   JSL $8087A2       ; Observe CPU request $1E at the call boundary.
83:E945   8   8   LDA #$00
83:E947   8   8   JMP $86F1         ; Commit action zero with reset substate.
```

### 83:E94A

Window remains busy.

```asm
; Source    M   X   Instruction       Interpretation
83:E94A   8   8   RTS               ; No state change.
```

### 83:E8B0

Every active action rejoins this suffix after recoil in x1-shared-83cbb2.

```asm
; Source    M   X   Instruction       Interpretation
83:E8B0   8   8   LDA $11
83:E8B2   8   8   AND #$3F          ; Strip the direction bits.
83:E8B4   8   8   ORA $33           ; Apply current override.
83:E8B6   8   8   STA $11
83:E8B8   8   8   LDA $0C2F
83:E8BB   8   8   LSR A             ; Copy player +$87 bit zero into C.
83:E8BC   8   8   BCS $83:E8C2      ; Skip body checks on one.
83:E8BE   8   8   JSL $849B03       ; Check contact with the player.
83:E8C2   8   8   JML $8491BE       ; Run terrain even while the panel is active.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-64.md`
- `docs/parity/native-code/x1/x1-actor-66.md`
- `docs/parity/native-code/x1/x1-actor-3c.md`
- `docs/parity/native-code/x1/x1-shared-83cbb2.md`
- `docs/parity/native-code/x1/x1-shared-84a026.md`
- `docs/parity/native-code/x1/x1-shared-88db7e.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Vile/RideArmorVile.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `tools/parity/native_placements.py`
- `tools/parity/native_layouts.py`
- `tools/parity/test_x1_bank83_riders.py`

## Open questions

- Regression case. Event index 48 of stage 09. Camera X 2736 versus effective left 2735 holds. Changing only the latter to 2736 proceeds despite requested 2688. $1F2C changes from five to $85 on successful window creation. Restoring five is sufficient to release the player on the next visit. Bit zero in $0C2F suppresses $84:9B03 but preserves the $84:91BE terrain call.
- The first regular slot goes to $66/08. One more gives only portrait $3C/07 and two more include $3C/04. Exhausting the effect pool still allows both portraits. Exhausting the regular pool still allows a window. State one skips new UI work. State two requests $66/08 and calls $88:D808, while state three releases without either call.
- BaseEngine.AddRideArmorVile instantiates RideArmorVile. Its class has an empty constructor and no state machine. FortressBoss supplies common encounter resources. The checked classes do not expose this per-event camera equality or partial reservation protocol. Compare the stage scheduler before assigning host behavior. The probe supplies camera state and clears the window sign externally, leaving window lifetime, other actor updates and device timing open.
