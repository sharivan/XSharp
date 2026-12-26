# X3 — Ride Armor boarding sensor, handoff and delayed script completion

$03:960E (headerless file offset $01960E). The empty and boarding actions use separate scripts around a real overlap and player handoff. The second action is $03:9CD8 (file $019CD8). Neither action waits for a second overlap after the box change. The fixed vehicle uses D=$0CC8, DBR=$06, binary M8 X8. $03:93ED copies mapped held and edge words before the active controller indexes actions. Normal returns to $03:94ED leave the accumulator, indexes and arithmetic flags as scratch. The dispatcher then runs recoil and contact work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$02 | 2 | Raw action offset and step byte. $03:A272 sets the action and clears the step. | `03:94E8`, `03:960E` |
| Vehicle | +$0B | 1 | Warning bit seven and inhibition bit one block boarding. Success sets bit six. | `03:9631`, `03:A1B8` |
| Vehicle | +$20 | 2 | Descriptor in DBR $06. Empty $B50D, occupied $B503. | `03:9619`, `03:9673` |
| Vehicle | +$26 | 1 | Cooldown gate on the terminal write to +$30. | `03:9CEB` |
| Vehicle | +$30 | 1 | Cleared at the end of boarding only with +$26 zero. | `03:9CEF` |
| Vehicle | +$2B | 2 | Either byte may carry the support bit. | `03:9624`, `03:9626` |
| Vehicle | +$0F | 1 | Script flag byte. Negative ends boarding. Bit zero on a nonnegative marker calls the stub. | `03:9CE7`, `03:9CF8` |
| Player | +$20 | 2 | Replace the target pointer at $09F8 on handoff. | `03:A1B1` |
| Player | +$27 | 1 | Low seven HP bits must be nonzero. | `03:965C` |
| Player | +$A3 | 1 | Pending action $AC at $0A7B. | `03:A14B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9516` | `0E 96` | `03` | `03:960E` | `03:94EA` | Empty. |
| `03:952A` | `D8 9C` | `03` | `03:9CD8` | `03:94EA` | Boarding. |
| `03:9620` | `67 B9 04` | encoded | `04:B967` | `03:961F` | Install the selected vehicle script. |
| `03:962F` | `72 A2` | `03` | `03:A272` | `03:962E` | Change action and clear step. |
| `03:9650` | `5C CC 04` | encoded | `04:CC5C` | `03:964F` | Rectangle pair, C set on overlap. |
| `03:967D` | `67 A2` | `03` | `03:A267` | `03:967C` | Update the pilot selector unless +$3E is nonzero. |
| `03:9680` | `49 A1` | `03` | `03:A149` | `03:967F` | Pilot handoff. |
| `03:A17E` | `2B 80 01` | encoded | `01:802B` | `03:A17D` | CPU command request. |
| `03:A1A5` | `D0 B6 04` | encoded | `04:B6D0` | `03:A1A4` | Refresh the player palette with restored status. |
| `03:A1C2` | `2F 87 00` | encoded | `00:872F` | `03:A1C1` | Append transfer descriptors. |
| `03:A1C8` | `9E A3` | `03` | `03:A39E` | `03:A1C7` | Synchronize pilot position. |
| `03:9CE1` | `67 A2` | `03` | `03:A267` | `03:9CE0` | Update the pilot selector unless +$3E is nonzero. |
| `03:9CE4` | `67 B9 04` | encoded | `04:B967` | `03:9CE3` | Install the selected vehicle script. |
| `03:9CFC` | `B3 A6` | `03` | `03:A6B3` | `03:9CFB` | Empty marker hook. |
| `03:9CFF` | `4A B9 04` | encoded | `04:B94A` | `03:9CFE` | Advance the current vehicle script. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B50D` | `03350D` | `04:CCCE` | 1 | 2 | 2 | 2 | Operand `06:0000`, first byte index 46349. Empty sensor center offsets, X plus ten and Y zero. |
| `06:B50F` | `03350F` | `04:CC9C`, `04:CCA7` | 1 | 2 | 1 + 1 | 2 | Operand `06:0002`, first byte index 46349. Empty sensor radii sixteen and six. |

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

### 03:960E

First empty visit.

```asm
; Source    M   X   Instruction       Interpretation
03:960E   8   8   LDX $03
03:9610   8   8   BNE $03:9624      ; Any nonzero step skips installation.
03:9612   8   8   INC $03
03:9614   8   8   REP #$20
03:9616  16   8   LDA #$B50D
03:9619  16   8   STA $20           ; Set the empty contact descriptor. The terrain tests use their own shape.
03:961B  16   8   SEP #$20
03:961D   8   8   LDA #$09
03:961F   8   8   JSL $04B967       ; Install selector nine with no boarding attempt.
03:9623   8   8   RTS
```

### 03:9624

Support gate.

```asm
; Source    M   X   Instruction       Interpretation
03:9624   8   8   LDA $2B
03:9626   8   8   ORA $2C
03:9628   8   8   BIT #$04          ; Mask four in either contact byte is enough.
03:962A   8   8   BNE $03:9631
03:962C   8   8   LDA #$18
03:962E   8   8   JMP $A272         ; Unsupported empty armor queues fall before any overlap test.
```

### 03:9631

Admission.

```asm
; Source    M   X   Instruction       Interpretation
03:9631   8   8   LDA $0B
03:9633   8   8   BMI $03:9682      ; Negative flags or mask two exclude the actor.
03:9635   8   8   BIT #$02
03:9637   8   8   BNE $03:9682
03:9639   8   8   LDA $0A8E
03:963C   8   8   BNE $03:9682
03:963E   8   8   LDA $09DA         ; Exclude player action $76.
03:9641   8   8   CMP #$76
03:9643   8   8   BEQ $03:9682
03:9645   8   8   LDA $1F1D
03:9648   8   8   BNE $03:9682
03:964A   8   8   REP #$10          ; Keep A narrow, widen both indexes.
03:964C   8  16   LDX #$09D8
03:964F   8  16   JSL $04CC5C       ; Test rectangle at the vehicle descriptor against the $09D8 player. On return C means both axes overlap.
03:9653   8  16   SEP #$10          ; SEP does not replace carry.
03:9655   8   8   BCC $03:9682
03:9657   8   8   LDA $1F36
03:965A   8   8   BNE $03:9682      ; The $1F36 lock runs after overlap.
03:965C   8   8   LDA $09FF
03:965F   8   8   AND #$7F          ; A high HP bit alone is insufficient.
03:9661   8   8   BEQ $03:9682
03:9663   8   8   LDA $0A60
03:9666   8   8   BNE $03:9682      ; A nonzero $0A60 still vetoes an exact overlap.
03:9668   8   8   LDA #$14          ; Select boarding action $14.
```

### 03:966A

Commit to boarding.

```asm
; Source    M   X   Instruction       Interpretation
03:966A   8   8   STA $02
03:966C   8   8   STZ $03           ; Step zero, no action redispatch.
03:966E   8   8   REP #$20
03:9670  16   8   LDA #$B503
03:9673  16   8   STA $20           ; Switch to $06:B503. The new box has X center zero, Y minus one, radii 15 and 33.
03:9675  16   8   STZ $0A7F         ; The word store clears $0A80 too.
03:9678  16   8   SEP #$20
03:967A   8   8   LDA #$09
03:967C   8   8   JSR $A267         ; Request pilot selector nine.
03:967F   8   8   JSR $A149         ; Hand over control now. The boarding script itself starts on the next action dispatch.
03:9682   8   8   RTS
```

### 03:A149

Prepare the pilot and transfer request.

```asm
; Source    M   X   Instruction       Interpretation
03:A149   8   8   LDA #$AC
03:A14B   8   8   STA $0A7B         ; Write pending player action $AC.
03:A14E   8   8   LDA #$01
03:A150   8   8   TRB $0A56         ; Clear bit zero only.
03:A153   8   8   LDA #$80
03:A155   8   8   TRB $0A7D         ; Clear the high bit of $0A7D and carry A=$80 to the next three stores.
03:A158   8   8   STA $0A08
03:A15B   8   8   STA $0A3C
03:A15E   8   8   STA $0A54
03:A161   8   8   STZ $0A30         ; Reset seven separate player bytes, leaving $0A31 and $0A32 untouched by this sequence.
03:A164   8   8   STZ $0A33
03:A167   8   8   STZ $0A66
03:A16A   8   8   STZ $0A67
03:A16D   8   8   STZ $0A8F
03:A170   8   8   STZ $0A43
03:A173   8   8   STZ $0A03
03:A176   8   8   LDA #$01
03:A178   8   8   STA $09E6         ; Mark the player for submission.
03:A17B   8   8   LDA #$03
03:A17D   8   8   JSL $01802B       ; Request command three.
03:A181   8   8   LDX #$6A
03:A183   8   8   LDA $1FD1
03:A186   8   8   BIT #$01
03:A188   8   8   BEQ $03:A18B      ; The equipment low bit chooses between $6A and $6B.
03:A18A   8   8   INX
03:A18B   8   8   STX $09EE
03:A18E   8   8   LDA #$6C
03:A190   8   8   STA $0AF8         ; Set three record bytes spaced $20 apart and clear their corresponding earlier bytes.
03:A193   8   8   STA $0B18
03:A196   8   8   STA $0B38
03:A199   8   8   STZ $0AE9
03:A19C   8   8   STZ $0B09
03:A19F   8   8   STZ $0B29
03:A1A2   8   8   REP #$31          ; Widen A, X and Y with C clear.
03:A1A4  16  16   JSL $04B6D0       ; The palette wrapper restores status so both following immediate loads remain word-sized.
03:A1A8  16  16   LDA #$D568
03:A1AB  16  16   STA $0A09
03:A1AE  16  16   LDA #$B51B
03:A1B1  16  16   STA $09F8         ; Player rectangle pointer becomes $B51B.
03:A1B4  16  16   SEP #$30
03:A1B6   8   8   LDA #$40
03:A1B8   8   8   TSB $0B           ; Set occupied bit six independently of other flags.
03:A1BA   8   8   LDA #$0A
03:A1BC   8   8   STA $1F22
03:A1BF   8   8   LDY #$5E
03:A1C1   8   8   JSL $00872F       ; Request directory byte offset $5E. This writes a queue, with no proof of displayed output.
03:A1C5   8   8   SEP #$30
03:A1C7   8   8   JMP $A39E         ; Synchronize integer position and copy +$33 to $0A41 through the existing return address.
```

### 03:9CD8

Boarding action $14.

```asm
; Source    M   X   Instruction       Interpretation
03:9CD8   8   8   LDX $03
03:9CDA   8   8   BNE $03:9CE7
03:9CDC   8   8   INC $03           ; First visit alone increments the step.
03:9CDE   8   8   LDA #$09
03:9CE0   8   8   JSR $A267         ; Request selector nine again, now also for the vehicle.
03:9CE3   8   8   JSL $04B967
03:9CE7   8   8   LDA $0F
03:9CE9   8   8   BPL $03:9CF8      ; Check the sign of the existing script marker before advancing.
03:9CEB   8   8   LDA $26
03:9CED   8   8   BNE $03:9CF1
03:9CEF   8   8   STZ $30           ; At terminal, clear +$30 only with no remaining countdown.
03:9CF1   8   8   LDA #$02
03:9CF3   8   8   STA $02           ; Queue idle action two even when +$26 suppressed that clear.
03:9CF5   8   8   STZ $03
03:9CF7   8   8   RTS
```

### 03:9CF8

Nonterminal marker.

```asm
; Source    M   X   Instruction       Interpretation
03:9CF8   8   8   LSR A             ; Move old bit zero into C.
03:9CF9   8   8   BCC $03:9CFE
03:9CFB   8   8   JSR $A6B3         ; The callee is just RTS on this revision.
03:9CFE   8   8   JSL $04B94A       ; The next dispatch will see any terminal bit produced here.
03:9D02   8   8   RTS
```

### 03:A6B3

Marker stub.

```asm
; Source    M   X   Instruction       Interpretation
03:A6B3   8   8   RTS               ; No side effects beyond the near return.
```

### 04:CC9C

Rectangle radii after the common setup.

```asm
; Source    M   X   Instruction       Interpretation
04:CC9C   8  16   LDA $0002,X       ; D=0, X=$B50D and Y=$B404 for the supplied boarding pair. DBR=$06. The X sum is 22.
04:CC9F   8  16   CLC
04:CCA0   8  16   ADC $0002,Y
04:CCA3   8  16   STA $00
04:CCA5   8  16   STZ $01
04:CCA7   8  16   LDA $0003,X       ; The Y sum is 20. The two byte additions do not carry into the high scratch bytes.
04:CCAA   8  16   CLC
04:CCAB   8  16   ADC $0003,Y
04:CCAE   8  16   STA $02
04:CCB0   8  16   STZ $03
```

### 04:CCCE

Resolve the horizontal vehicle center.

```asm
; Source    M   X   Instruction       Interpretation
04:CCCE  16  16   LDA $0000,X       ; Word X load from the vehicle descriptor followed by a low-byte mask.
04:CCD1  16  16   AND #$00FF
04:CCD4  16  16   BIT #$0080
04:CCD7  16  16   BEQ $04:CCDC
04:CCD9  16  16   ORA #$FF00
04:CCDC  16  16   BIT $08           ; V is bit six of vehicle +$11.
04:CCDE  16  16   BVC $04:CCE4
04:CCE0  16  16   EOR #$FFFF        ; Mirror the +10 offset to minus 10 when V is set.
04:CCE3  16  16   INC A
04:CCE4  16  16   ADC $0C           ; Add the source integer X.
04:CCE6  16  16   SEC
04:CCE7  16  16   SBC $04
04:CCE9  16  16   SEC
04:CCEA  16  16   SBC $0A           ; Subtract the already signed target offset.
```

### 04:CD24

Resolve the vertical vehicle center.

```asm
; Source    M   X   Instruction       Interpretation
04:CD24  16  16   LDA $0001,X       ; Read byte one with a word load.
04:CD27  16  16   AND #$00FF
04:CD2A  16  16   BIT #$0080
04:CD2D  16  16   BEQ $04:CD32
04:CD2F  16  16   ORA #$FF00
04:CD32  16  16   BIT $08           ; Vertical mirroring depends on bit seven. Both orientations still give zero for the empty vehicle.
04:CD34  16  16   BPL $04:CD3A
04:CD36  16  16   EOR #$FFFF
04:CD39  16  16   INC A
04:CD3A  16  16   CLC
04:CD3B  16  16   ADC $0E
04:CD3D  16  16   SEC
04:CD3E  16  16   SBC $06
04:CD40  16  16   SEC
04:CD41  16  16   SBC $0A           ; With player +$11 zero the target center offset is minus one.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-039683.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `docs/parity/native-code/x3/x3-shared-03a39e.md`
- `docs/parity/native-code/x3/x3-shared-13c0b2.md`
- `docs/parity/native-code/x3/x3-service-04b6d0.md`
- `docs/parity/native-code/x3/x3-service-00872f.md`
- `docs/parity/native-code/x3/x3-pool-f49b-0a.md`
- `XSharp/Engine/Entities/Player.cs`

## Open questions

- Regression. test_x3_vehicle_controls.py checks the exact inclusive extremes with a supplied $06:B404 player rectangle and player +$11 zero. Player minus armor X may be -12 through 32 with source bit six clear or -32 through 12 with that bit set. Y may be -19 through 21. The eight veto probes separate pre-contact from post-contact checks. In the stage 7 Kangaroo fixture the first visit gives support at (4224,1439), visit two admits, visit three installs the boarding script, visits 20 and 21 finish with markers $01 and $80, and visit 22 queues idle. The 20 boarding dispatches include the terminal observation.
- XSharp. ChimeraRideArmor.TryBoard uses inclusive rectangle edges and Player.MountVehicle applies player-state guards. Its Boarding age >= 19 gives 20 visits if age starts at zero. Compare orientation and blocked-state mappings independently. Mapped player input and a live player rectangle are supplied. Player dispatch, execution of pending action $AC and presentation are outside this test.
