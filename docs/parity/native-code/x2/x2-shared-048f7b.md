# X2 — Pararoid S-38 falling pieces and the last center submissions

X2 USA, $04:8F7B at headerless file offset $020F7B. Five falling children alternate eligibility while the center and lower part continue to use the moving chassis. The queue receives both of those parts even as their headers are cleared, 128 updates after the body is free. Reading +$0E alone would overcount later submissions.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$37 | 1 | Per-part flag enabling the alternate-visit display check. | `04:8F7B`, `04:914E` |
| Actor direct page | +$1C | 2 | Falling part velocity, initially zero. | `04:8F81` |
| Actor direct page | +$1E | 1 | Low acceleration byte. | `04:8F87` |
| Actor direct page | +$01 | 2 | Lower lifecycle and local action. | `04:8FA0`, `04:8FE2`, `04:9082` |
| Actor direct page | +$33 | 2 | Chassis link from center or lower component. | `04:8A39`, `04:8FD5`, `04:9074` |
| Low WRAM | $09CC | 1 | Clock parity tested separately for display and effects. | `04:9152`, `04:9086` |
| Low WRAM | $00EB | 1 | Group-four queue count. | `00:D8DA`, `00:D8EB` |
| Low WRAM | $07C0 | 64 | Up to 32 slot addresses. The tests read the written words after each pass. | `00:D8E6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:8B6D` | `72 8F` | `04` | `04:8F72` | `04:8B61` | Release this part. |
| `04:8CD6` | `72 8F` | `04` | `04:8F72` | `04:8CCA` | Release this part. |
| `04:8D6B` | `72 8F` | `04` | `04:8F72` | `04:8D5F` | Release this part. |
| `04:8E0F` | `72 8F` | `04` | `04:8F72` | `04:8DF4` | Release this part. |
| `04:8ECF` | `72 8F` | `04` | `04:8F72` | `04:8EB4` | Release this part. |
| `04:8F8E` | `8D D9 00` | encoded | `00:D98D` | `04:8F8D` | Advance. |
| `04:8F96` | `13 D8 00` | encoded | `00:D813` | `04:8F95` | Retirement test. |
| `04:8F9C` | `5C DB 00` | encoded | `00:DB5C` | `04:8F9B` | Clear. |
| `04:915A` | `59 D8 00` | encoded | `00:D859` | `04:9159` | Display range test. |
| `04:89DD` | `5C DB 00` | encoded | `00:DB5C` | `04:89DC` | Clear chassis. |
| `04:89E1` | `AF D9 00` | encoded | `00:D9AF` | `04:89E0` | Final movement. |
| `04:89F3` | `59 D8 00` | encoded | `00:D859` | `04:89F2` | Center submission. |
| `04:8AD3` | `5C DB 00` | encoded | `00:DB5C` | `04:8AD2` | Clear center. |
| `04:8FA6` | `4E 91 04` | encoded | `04:914E` | `04:8FA5` | Lower display gate. |
| `04:908E` | `96 90` | `04` | `04:9096` | `04:908D` | Effect request. |
| `04:9092` | `5C DB 00` | encoded | `00:DB5C` | `04:9091` | Clear lower. |
| `04:8F77` | `7B 8F` | `04` | `04:8F7B` | `04:8F74` | Start falling. |
| `04:8F79` | `8D 8F` | `04` | `04:8F8D` | `04:8F74` | Continue falling. |
| `04:89FB` | `D2 8A` | `04` | `04:8AD2` | `04:89EB` | Clear center. |
| `04:8FAC` | `D3 8F` | `04` | `04:8FD3` | `04:8FA2` | Lower active. |
| `04:8FAE` | `91 90` | `04` | `04:9091` | `04:8FA2` | Lower clear. |
| `04:901C` | `72 90` | `04` | `04:9072` | `04:9008` | Follow the sink. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:8B5F

ID $15 subtype $00.

```asm
; Source    M   X   Instruction       Interpretation
04:8B5F   8   8   LDX $01
04:8B61   8   8   JSR ($8B69,X)     ; Lifecycle four selects the falling handler.
04:8B64   8   8   JSL $04914E
04:8B68   8   8   RTS
```

### 04:8CC8

ID $15 subtype $02.

```asm
; Source    M   X   Instruction       Interpretation
04:8CC8   8   8   LDX $01
04:8CCA   8   8   JSR ($8CD2,X)     ; Lifecycle four selects the falling handler.
04:8CCD   8   8   JSL $04914E
04:8CD1   8   8   RTS
```

### 04:8D5D

ID $15 subtype $04.

```asm
; Source    M   X   Instruction       Interpretation
04:8D5D   8   8   LDX $01
04:8D5F   8   8   JSR ($8D67,X)     ; Lifecycle four selects the falling handler.
04:8D62   8   8   JSL $04914E
04:8D66   8   8   RTS
```

### 04:8DF2

ID $15 subtype $06.

```asm
; Source    M   X   Instruction       Interpretation
04:8DF2   8   8   LDX $01
04:8DF4   8   8   JSR ($8E0B,X)     ; Lifecycle four selects the falling handler.
```

### 04:8EB2

ID $15 subtype $08.

```asm
; Source    M   X   Instruction       Interpretation
04:8EB2   8   8   LDX $01
04:8EB4   8   8   JSR ($8ECB,X)     ; Lifecycle four selects the falling handler.
```

### 04:8F72

Common fall dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:8F72   8   8   LDX $02
04:8F74   8   8   JMP ($8F77,X)     ; Start at zero on the release visit.
```

### 04:8F7B

Initialize velocity once. Fall before testing the large retirement rectangle.

```asm
; Source    M   X   Instruction       Interpretation
04:8F7B   8   8   INC $37           ; Set the local display parity gate.
04:8F7D   8   8   REP #$20
04:8F7F  16   8   STZ $1A           ; Clear horizontal velocity.
04:8F81  16   8   STZ $1C           ; Clear vertical velocity.
04:8F83  16   8   SEP #$20
04:8F85   8   8   LDA #$40
04:8F87   8   8   STA $1E           ; Low acceleration byte $40. In these runs vertical displacement grows by 64/256 each step.
04:8F89   8   8   LDA #$02
04:8F8B   8   8   STA $02
04:8F8D   8   8   JSL $00D98D       ; Integrate on the request visit.
04:8F91   8   8   JSL $08C673
04:8F95   8   8   JSL $00D813       ; Use the wider test after movement.
04:8F99   8   8   BCC $04:8F9F      ; Keep the header while carry is clear.
04:8F9B   8   8   JSL $00DB5C       ; Clear on the 37th update counting the release itself.
04:8F9F   8   8   RTS
```

### 00:D813

Retirement test. Carry survives the width restore.

```asm
; Source    M   X   Instruction       Interpretation
00:D813   8   8   REP #$20
00:D815  16   8   SEC
00:D816  16   8   LDA $05
00:D818  16   8   SBC $1E5D
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040
00:D81F  16   8   CMP #$0180        ; Relative X lies in -64 through +319 in both runs.
00:D822  16   8   BCS $00:D831
00:D824  16   8   SEC
00:D825  16   8   LDA $08
00:D827  16   8   SBC $1E60
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040
00:D82E  16   8   CMP #$0160        ; Carry set at relative Y +288 or more. The measured path crosses from +286 to +295.
00:D831  16   8   SEP #$20
00:D833   8   8   RTL
```

### 04:914E

The separate display gate for ID $15.

```asm
; Source    M   X   Instruction       Interpretation
04:914E   8   8   LDA $37
04:9150   8   8   BEQ $04:9159      ; Zero bypasses the parity test.
04:9152   8   8   LDA $09CC
04:9155   8   8   AND #$01
04:9157   8   8   BNE $04:915D      ; Released pieces skip odd clock values.
04:9159   8   8   JSL $00D859       ; The smaller display window rejects relative Y +240 and above.
04:915D   8   8   RTL
```

### 04:89D8

Final chassis update at G+258.

```asm
; Source    M   X   Instruction       Interpretation
04:89D8   8   8   DEC $18
04:89DA   8   8   BNE $04:89E0
04:89DC   8   8   JSL $00DB5C       ; Clear the chassis header.
04:89E0   8   8   JSL $00D9AF       ; The last half-pixel movement still runs.
04:89E4   8   8   JSL $08C673
04:89E8   8   8   RTS
```

### 04:89E9

Center wrapper runs the range service after lifecycle logic.

```asm
; Source    M   X   Instruction       Interpretation
04:89E9   8   8   LDX $01
04:89EB   8   8   JSR ($89F7,X)     ; The clear action returns here.
04:89EE   8   8   JSL $08C9B8
04:89F2   8   8   JSL $00D859       ; Still request the center after clearing its header.
04:89F6   8   8   RTS
```

### 04:8A37

Center tests the full owner word.

```asm
; Source    M   X   Instruction       Interpretation
04:8A37   8   8   REP #$30
04:8A39  16  16   LDX $33
04:8A3B  16  16   LDA $0000,X
04:8A3E  16  16   BNE $04:8A45      ; The zero word appears on G+258.
04:8A40  16  16   LDA #$0004
04:8A43  16  16   STA $01           ; Select lifecycle four and clear local action.
04:8A45  16  16   LDA $0005,X
04:8A48  16  16   STA $05
04:8A4A  16  16   LDA $0008,X
04:8A4D  16  16   STA $08           ; Copy the final integer Y.
```

### 04:8AD2

Retire the center.

```asm
; Source    M   X   Instruction       Interpretation
04:8AD2   8   8   JSL $00DB5C       ; At G+259, before the wrapper runs its display service.
04:8AD6   8   8   RTS
```

### 04:8FA0

Lower component wrapper.

```asm
; Source    M   X   Instruction       Interpretation
04:8FA0   8   8   LDX $01
04:8FA2   8   8   JSR ($8FAA,X)     ; Select lifecycle two or four.
04:8FA5   8   8   JSL $04914E       ; Apply the range check even after lifecycle four.
04:8FA9   8   8   RTS
```

### 04:8FD3

Lower component switches action at G+90.

```asm
; Source    M   X   Instruction       Interpretation
04:8FD3   8   8   REP #$30
04:8FD5  16  16   LDX $33
04:8FD7  16  16   LDA $0001,X
04:8FDA  16  16   CMP #$0604        ; Look for owner lifecycle four, action six.
04:8FDD  16  16   BNE $04:8FE4
04:8FDF  16  16   LDA #$0C02
04:8FE2  16  16   STA $01           ; Word $0C02 requests local action twelve while keeping lifecycle two.
04:8FE4  16  16   LDA $0005,X
04:8FE7  16  16   STA $05
04:8FE9  16  16   LDA $0008,X
04:8FEC  16  16   STA $08           ; Use current owner Y during the sink.
04:8FEE  16  16   SEP #$20
04:8FF0   8  16   LDA $0011,X
04:8FF3   8  16   ORA #$01
04:8FF5   8  16   STA $11
04:8FF7   8  16   LDA $0039,X
04:8FFA   8  16   SEP #$10
04:8FFC   8   8   BNE $04:9006      ; Owner signal suppresses contact and weapon calls.
```

### 04:9006

Action table in the lower part.

```asm
; Source    M   X   Instruction       Interpretation
04:9006   8   8   LDX $02
04:9008   8   8   JSR ($9010,X)     ; Action twelve takes the debris path.
04:900B   8   8   JSL $08C673
04:900F   8   8   RTS
```

### 04:9072

Lower part follows the sinking chassis.

```asm
; Source    M   X   Instruction       Interpretation
04:9072   8   8   REP #$30
04:9074  16  16   LDX $33
04:9076  16  16   LDA $0001,X
04:9079  16  16   CMP #$0604
04:907C  16  16   SEP #$20
04:907E   8  16   BEQ $04:9084      ; While the word matches, stay active.
04:9080   8  16   LDA #$04
04:9082   8  16   STA $01           ; At G+258 the owner is cleared. Select lifecycle four.
04:9084   8  16   SEP #$10
04:9086   8   8   LDA $09CC
04:9089   8   8   AND #$01
04:908B   8   8   BNE $04:9090      ; Even clock values can still request a separate effect.
04:908D   8   8   JSR $9096
04:9090   8   8   RTS
```

### 04:9091

Retire the lower part.

```asm
; Source    M   X   Instruction       Interpretation
04:9091   8   8   JSL $00DB5C       ; At G+259, before the wrapper returns to the display gate.
04:9095   8   8   RTS
```

### 00:D8DA

Actual group-four submissions. D is the selected child.

```asm
; Source    M   X   Instruction       Interpretation
00:D8DA   8   8   LDA $00EB
00:D8DD   8   8   CMP #$20
00:D8DF   8   8   BCS $00:D8EE      ; Room remains in these runs.
00:D8E1   8   8   ASL A
00:D8E2   8   8   TAX
00:D8E3   8   8   REP #$20
00:D8E5  16   8   TDC               ; Move D into A16.
00:D8E6  16   8   STA $07C0,X       ; DBR=$06. Store the slot address at $07C0 plus twice the count.
00:D8E9  16   8   SEP #$20
00:D8EB   8   8   INC $00EB         ; The new count includes this word.
00:D8EE   8   8   RTL
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-actor-15.md`
- `docs/parity/native-code/x2/x2-shared-0489e9.md`
- `docs/parity/native-code/x2/x2-shared-048994.md`
- `docs/parity/native-code/x2/x2-shared-01c666.md`
- `docs/parity/native-code/x2/x2-shared-01c918.md`
- `docs/parity/native-code/x2/x2-shared-01c9b1.md`
- `docs/parity/native-code/x2/x2-service-00d834.md`
- `tools/parity/test_x2_pararoid_tube.py`
- `tools/parity/test_x2_pararoid_receivers.py`
- `tools/parity/test_x2_pararoid_release.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Components.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38CenterVisual.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Armor.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Junk.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Arena.cs`
- `tools/parity/test_x2_pararoid_teardown.py`

## Open questions

- Stage 01 markers 62 and 118 independently, using the aligned single-encounter test_x2_pararoid_tube fixture. Start at visit 2197. Use the test_x2_pararoid_receivers approaches. Keep the pad mapper, $00:CE73 scheduler and camera motion through cleanup. The main runs change only center HP 30 to 3 before launching on 2726 or 2492 and saved body HP 36 to 1 before launching on 3037 or 2806. Both attacks are one-visit held $4000 inputs. Clock and queue setup are supplied every visit. These controls isolate the last hit of each phase. They omit the preceding damage history, other room actors and display hardware.
- T is the center hit on 2743 or 2507. The chassis still has to signal acceptance at G, observed on 2923 or 2690. Body action $0E is requested at G+130. The first free body visit F is G+131, on 3054 or 2821. The second shot is timed to hit on F.
- B96. At G+1 both delayed limbs enter the fall, at G+60 both intermediate parts, at G+90 the upper. Count k=1 on each request. Relative Y equals 120 + floor(k(k+1)/8) through k=37. The display rectangle admits k=1 through 30. Exactly 15 of those visits write the part to $07C0,X. At #62 the three sets of accepted steps relative to G are 2..30, 60..88 and 90..118 by twos. At #118 they are 1..29, 61..89 and 91..119 by twos. The headers clear at G+37, G+96 and G+126. This is the measured fall with vertical camera origins 286 or 1822.
- In both rooms the zero-HP center and subtype $0A stay together. Both continue to be submitted on every visit through G+259. At F their pose indices are $00 and $8F. The chassis clears at G+258. The two child headers become zero one visit later at (2999,490) or (4011,2026), relative Y +204. That clear visit still stores both queue words. From G+260 the stale $81 values persist without either new submission. Queue acceptance is distinct from final pixel visibility.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md. Source comparison only. PararoidS38Components.Advance bases active on armor health when a receiver exists. PararoidS38CenterVisual.Advance assigns Visible from active. PararoidS38.DetachArmor retires the assembly on the body transition. The native center remains in the queue through 128 subsequent updates in this setup. Check the separate lower part as well as the center. This timing cannot identify the torso pixels by itself.
