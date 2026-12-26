# X3 — Ride Armor double tap, Dash button and drill arbitration

$03:A3B2 (headerless file offset $01A3B2). The edge helpers run in order at D=$0CC8 with DBR=$06 and M8/X8. The second starts at $03:A419 (file $01A419). A normal matching tap immediately changes the action and blocks a simultaneous Dash edge. In drill action $1A step two it sets a request while leaving the action unchanged, so the second helper can override the mode. The continuation predicate at $03:A60D (file $01A60D) then tests different held controls. This distinction changes the next step after releasing Dash while still holding the movement direction.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle $0CC8 | +$02 | 2 | Action and step. Drill accepts only action $1A step two. | `03:A401`, `03:A3EC`, `03:A43F`, `03:9EAA`, `03:9F45` |
| Vehicle $0CC8 | +$0B | 1 | Bit one inhibits both helpers, bit three selects button continuation, bit four requests a drill dash. | `03:A3BF`, `03:A3E5`, `03:A3F8`, `03:A438`, `03:A447`, `03:A44B`, `03:9EB3`, `03:A60F` |
| Vehicle $0CC8 | +$0C | 2 | Tap counter then remembered directional mask. | `03:A3CD`, `03:A3D3`, `03:A3D6`, `03:A3FA` |
| Vehicle $0CC8 | +$10 | 1 | Armed byte. A successful ordinary double tap bypasses the timeout. | `03:A3C3`, `03:A3CF`, `03:A3FE` |
| Vehicle $0CC8 | +$33 | 1 | Facing bit six. | `03:A391`, `03:A39B`, `03:A615`, `03:A620` |
| Vehicle $0CC8 | +$36 | 2 | Held low byte contains Dash. High byte contains horizontal directions. | `03:A389`, `03:A61B`, `03:A626`, `03:A62A` |
| Vehicle $0CC8 | +$3A | 2 | Edge low byte contains Dash. High byte arms and matches a directional tap. | `03:A3C7`, `03:A3D8`, `03:A429` |
| Vehicle $0CC8 | +$3E | 1 | Nonzero destruction phase inhibits both helpers. | `03:A3B9`, `03:A419` |
| Vehicle $0CC8 | +$4C | 1 | Bit two inhibits both helpers, including the timeout. | `03:A3B2`, `03:A423` |
| Vehicle $0CC8 | +$4F | 1 | Dash duration consumed only after a successful held check in the drill path. | `03:9EAE`, `03:9F3F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9524` | `56 9B` | `03` | `03:9B56` | `03:94EA` | Action $0E, ordinary dash handler. |
| `03:9530` | `48 9E` | `03` | `03:9E48` | `03:94EA` | Action $1A, drill step dispatcher. |
| `03:9E4F` | `6F 9E` | `03` | `03:9E6F` | `03:9E4A` | Step two can consume the request. |
| `03:9E55` | `10 9F` | `03` | `03:9F10` | `03:9E4A` | Step eight tests continued input after integration. |
| `03:94D4` | `B2 A3` | `03` | `03:A3B2` | `03:94D3` | Direction edges. |
| `03:94D7` | `19 A4` | `03` | `03:A419` | `03:94D6` | Dash edge. |
| `03:94DA` | `4D A7` | `03` | `03:A74D` | `03:94D9` | Charge controller. |
| `03:94E1` | `BF A7` | `03` | `03:A7BF` | `03:94E0` | Water sample. |
| `03:94E6` | `D9 A7` | `03` | `03:A7D9` | `03:94E5` | Flood update. |
| `03:A3DD` | `01 A4` | `03` | `03:A401` | `03:A3DC` | Tap classification. |
| `03:A3EA` | `72 A2` | `03` | `03:A272` | `03:A3E9` | Action setter. |
| `03:A430` | `01 A4` | `03` | `03:A401` | `03:A42F` | Button classification. |
| `03:A43D` | `72 A2` | `03` | `03:A272` | `03:A43C` | Action setter. |
| `03:9E93` | `89 A3` | `03` | `03:A389` | `03:9E92` | Steer. |
| `03:9EA0` | `72 A2` | `03` | `03:A272` | `03:9E9F` | Lost ground. |
| `03:9EAF` | `8E A7` | `03` | `03:A78E` | `03:9EAE` | Signed velocity and duration. |
| `03:9EB8` | `67 A2` | `03` | `03:A267` | `03:9EB7` | Pilot selector. |
| `03:9EBB` | `67 B9 04` | encoded | `04:B967` | `03:9EBA` | Install script. |
| `03:9F37` | `F3 D7 02` | encoded | `02:D7F3` | `03:9F36` | Integrate. |
| `03:9F3B` | `0D A6` | `03` | `03:A60D` | `03:9F3A` | Continue drill dash. |
| `03:9BBE` | `0D A6` | `03` | `03:A60D` | `03:9BBD` | Continue ordinary dash. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:94D3

Both edge handlers precede the current action table lookup.

```asm
; Source    M   X   Instruction       Interpretation
03:94D3   8   8   JSR $A3B2         ; Read directional edges first.
03:94D6   8   8   JSR $A419         ; The button sees any changes made by the preceding call.
03:94D9   8   8   JSR $A74D         ; Check the charge state next.
03:94DC   8   8   LDA $3E
03:94DE   8   8   BNE $03:9510      ; A nonzero destruction phase skips the main action.
03:94E0   8   8   JSR $A7BF
03:94E3   8   8   BCC $03:94E8
03:94E5   8   8   JSR $A7D9
03:94E8   8   8   LDX $02
03:94EA   8   8   JSR ($9516,X)     ; Only the resulting action selects the routine.
```

### 03:A3B1

Shared early return.

```asm
; Source    M   X   Instruction       Interpretation
03:A3B1   8   8   RTS               ; Branches from both helpers reuse the RTS at the end of the pilot-copy routine.
```

### 03:A3B2

Tap helper first gate.

```asm
; Source    M   X   Instruction       Interpretation
03:A3B2   8   8   LDA $4C
03:A3B4   8   8   BIT #$04
03:A3B6   8   8   BEQ $03:A3B9      ; Bit two of +$4C freezes even the tap countdown.
03:A3B8   8   8   RTS
```

### 03:A3B9

Arm a new directional window.

```asm
; Source    M   X   Instruction       Interpretation
03:A3B9   8   8   LDA $3E
03:A3BB   8   8   BNE $03:A3B1      ; Reject a nonzero destruction phase.
03:A3BD   8   8   LDA $0B
03:A3BF   8   8   BIT #$02
03:A3C1   8   8   BNE $03:A3B1      ; Reject +$0B bit one.
03:A3C3   8   8   LDX $10
03:A3C5   8   8   BNE $03:A3D6      ; An armed window keeps its original direction mask.
03:A3C7   8   8   LDA $3B
03:A3C9   8   8   AND #$03          ; Keep only Left and Right edges. Both bits are permitted.
03:A3CB   8   8   BEQ $03:A3D5
03:A3CD   8   8   STA $0D
03:A3CF   8   8   INC $10           ; Arm without spending a tick here.
03:A3D1   8   8   LDA #$0C
03:A3D3   8   8   STA $0C           ; Twelve subsequent admitted visits, including the visit that starts with one remaining.
03:A3D5   8   8   RTS
```

### 03:A3D6

Test overlap with the saved direction.

```asm
; Source    M   X   Instruction       Interpretation
03:A3D6   8   8   LDA $0D
03:A3D8   8   8   BIT $3B
03:A3DA   8   8   BEQ $03:A3FA      ; An unrelated edge consumes one tick without replacing the remembered direction.
03:A3DC   8   8   JSR $A401
03:A3DF   8   8   BNE $03:A3FA      ; Z clear from the action classifier rejects this request.
03:A3E1   8   8   BVS $03:A3EC      ; V set distinguishes drill action $1A.
03:A3E3   8   8   LDA #$08
03:A3E5   8   8   TRB $0B           ; Ordinary double tap clears button mode.
03:A3E7   8   8   LDA #$0E
03:A3E9   8   8   JMP $A272         ; Jump to the setter. The successful ordinary path skips DEC, leaving the window armed.
```

### 03:A3EC

Drill tap and normal timeout.

```asm
; Source    M   X   Instruction       Interpretation
03:A3EC   8   8   LDA $03
03:A3EE   8   8   CMP #$02
03:A3F0   8   8   BNE $03:A3FA      ; Only step two accepts the pending drill dash.
03:A3F2   8   8   LDA #$08
03:A3F4   8   8   TRB $0B
03:A3F6   8   8   LDA #$10
03:A3F8   8   8   TSB $0B           ; Set the request after clearing button mode. Action and step survive this helper.
03:A3FA   8   8   DEC $0C           ; The drill path does consume a tick, including a successful request.
03:A3FC   8   8   BNE $03:A400
03:A3FE   8   8   STZ $10           ; Clear the armed flag at zero. The remembered direction itself is left intact.
03:A400   8   8   RTS
```

### 03:A401

Action classification at $03:A401, file $01A401.

```asm
; Source    M   X   Instruction       Interpretation
03:A401   8   8   LDA $02
03:A403   8   8   CMP #$02
03:A405   8   8   BEQ $03:A413      ; Action $02, $04 or $0A exits with Z set and V clear.
03:A407   8   8   CMP #$04
03:A409   8   8   BEQ $03:A413
03:A40B   8   8   CMP #$0A
03:A40D   8   8   BEQ $03:A413
03:A40F   8   8   CMP #$1A
03:A411   8   8   BEQ $03:A416      ; Only $1A goes to the special return. Any unmatched action leaves Z clear.
03:A413   8   8   REP #$40          ; Clear V without changing Z. A is the action. N/C are from the final CMP.
03:A415   8   8   RTS
```

### 03:A416

Drill return.

```asm
; Source    M   X   Instruction       Interpretation
03:A416   8   8   SEP #$40          ; Set V without changing the successful equality result.
03:A418   8   8   RTS
```

### 03:A419

Independent Dash button edge.

```asm
; Source    M   X   Instruction       Interpretation
03:A419   8   8   LDA $3E
03:A41B   8   8   BNE $03:A3B1      ; Same three gates in a different order.
03:A41D   8   8   LDA $0B
03:A41F   8   8   BIT #$02
03:A421   8   8   BNE $03:A3B1
03:A423   8   8   LDA $4C
03:A425   8   8   BIT #$04
03:A427   8   8   BNE $03:A3B1
03:A429   8   8   LDA $3A
03:A42B   8   8   BIT #$80          ; Use bit seven of the low edge byte.
03:A42D   8   8   BEQ $03:A44D
03:A42F   8   8   JSR $A401         ; Reclassify the live action. An ordinary tap has already changed it to $0E.
03:A432   8   8   BNE $03:A44D
03:A434   8   8   BVS $03:A43F
03:A436   8   8   LDA #$08
03:A438   8   8   TSB $0B           ; Ordinary button dash sets bit three.
03:A43A   8   8   LDA #$0E
03:A43C   8   8   JMP $A272         ; Write action $0E and step zero.
```

### 03:A43F

Button override for drill.

```asm
; Source    M   X   Instruction       Interpretation
03:A43F   8   8   LDA $03
03:A441   8   8   CMP #$02
03:A443   8   8   BNE $03:A44D      ; Again require step two.
03:A445   8   8   LDA #$08
03:A447   8   8   TSB $0B           ; Set button mode even if the tap helper just cleared it.
03:A449   8   8   LDA #$10
03:A44B   8   8   TSB $0B           ; Set request bit four. Z reflects its previous state. Both edge handlers preserve B, Y, widths, D and DBR. A, X and arithmetic flags depend on the path.
03:A44D   8   8   RTS
```

### 03:9E48

Drill step dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
03:9E48   8   8   LDX $03
03:9E4A   8   8   JMP ($9E4D,X)     ; Byte offsets into six bank-local words.
```

### 03:9E86

Step two steering and ground gate after the existing release test.

```asm
; Source    M   X   Instruction       Interpretation
03:9E86   8   8   LDA $0B
03:9E88   8   8   BIT #$02          ; Skip movement while inhibited.
03:9E8A   8   8   BNE $03:9ED8
03:9E8C   8   8   LDA $4C
03:9E8E   8   8   BIT #$04          ; The flooded path also bypasses activation.
03:9E90   8   8   BNE $03:9EDC
03:9E92   8   8   JSR $A389         ; Update facing from the held direction.
03:9E95   8   8   LDA $2B
03:9E97   8   8   ORA $2C
03:9E99   8   8   BIT #$04
03:9E9B   8   8   BNE $03:9EA2      ; Require bit two of the combined terrain flags. Without it action $18 takes precedence.
03:9E9D   8   8   LDA #$18
03:9E9F   8   8   JMP $A272
```

### 03:A389

Directional facing at $03:A389, file $01A389.

```asm
; Source    M   X   Instruction       Interpretation
03:A389   8   8   LDA $37
03:A38B   8   8   BIT #$02          ; Test Left first, including when both directions are held.
03:A38D   8   8   BEQ $03:A395
03:A38F   8   8   LDA #$40
03:A391   8   8   TRB $33           ; Clear orientation bit six. INC also guarantees a nonzero result.
03:A393   8   8   INC A
03:A394   8   8   RTS
```

### 03:A395

Right or no direction.

```asm
; Source    M   X   Instruction       Interpretation
03:A395   8   8   BIT #$01
03:A397   8   8   BEQ $03:A39D      ; With neither direction, leave the prior orientation alone.
03:A399   8   8   LDA #$40
03:A39B   8   8   TSB $33           ; Right sets bit six.
03:A39D   8   8   RTS
```

### 03:9EA2

Consume the drill request.

```asm
; Source    M   X   Instruction       Interpretation
03:9EA2   8   8   LDA $0B
03:9EA4   8   8   BIT #$10
03:9EA6   8   8   BEQ $03:9EBF
03:9EA8   8   8   LDA #$08
03:9EAA   8   8   STA $03           ; Switch to step eight.
03:9EAC   8   8   LDY #$00
03:9EAE   8   8   JSR $A78E         ; Y=0 selects magnitude $0400 and count 64 in $A78E.
03:9EB1   8   8   LDA #$10
03:9EB3   8   8   TRB $0B           ; Clear only the request. The chosen continuation mode survives.
03:9EB5   8   8   LDA #$0C
03:9EB7   8   8   JSR $A267
03:9EBA   8   8   JSL $04B967       ; Install the dash script.
03:9EBE   8   8   RTS
```

### 03:9F36

Next eligible drill dash update.

```asm
; Source    M   X   Instruction       Interpretation
03:9F36   8   8   JSL $02D7F3       ; Apply horizontal speed before sampling continued input.
03:9F3A   8   8   JSR $A60D
03:9F3D   8   8   BEQ $03:9F43      ; Z set returns to step two without decrementing the duration.
03:9F3F   8   8   DEC $4F
03:9F41   8   8   BNE $03:9F50      ; Otherwise remain in the dash until expiry.
03:9F43   8   8   LDA #$02
03:9F45   8   8   STA $03
```

### 03:A60D

Directional continuation.

```asm
; Source    M   X   Instruction       Interpretation
03:A60D   8   8   LDA $0B
03:A60F   8   8   BIT #$08
03:A611   8   8   BNE $03:A61E      ; Set bit three chooses the separate button path.
03:A613   8   8   LDA #$01
03:A615   8   8   BIT $33
03:A617   8   8   BVS $03:A61B      ; Facing right requires held mask one. Left requires two.
03:A619   8   8   LDA #$02
03:A61B   8   8   BIT $37           ; Z clear continues. BIT also takes N/V from +$37. The opposite direction alone cannot continue.
03:A61D   8   8   RTS
```

### 03:A61E

Button continuation.

```asm
; Source    M   X   Instruction       Interpretation
03:A61E   8   8   LDA #$02
03:A620   8   8   BIT $33
03:A622   8   8   BVS $03:A626      ; Choose the opposite direction mask.
03:A624   8   8   LDA #$01
03:A626   8   8   BIT $37
03:A628   8   8   BNE $03:A62F      ; An opposing direction blocks continuation even if Dash is still held.
03:A62A   8   8   LDA $36
03:A62C   8   8   BIT #$80          ; Otherwise require bit seven of the low held byte. Immediate BIT changes Z only.
03:A62E   8   8   RTS
```

### 03:A62F

Opposition.

```asm
; Source    M   X   Instruction       Interpretation
03:A62F   8   8   LDA #$00          ; Force Z set. Both continuation modes preserve C, B, X, Y, D, DBR and widths.
03:A631   8   8   RTS
```

### 03:9BB9

Ordinary dash also consumes this Z result.

```asm
; Source    M   X   Instruction       Interpretation
03:9BB9   8   8   BIT #$03
03:9BBB   8   8   BNE $03:9BC2      ; Side contacts bypass the held-input test.
03:9BBD   8   8   JSR $A60D
03:9BC0   8   8   BNE $03:9BC7      ; Z clear continues into movement.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-22.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Kangaroo.cs`

## Open questions

- Regression. Match the original edge on the twelfth eligible call despite an intervening direction. Run both helpers with simultaneous inputs in ordinary and drill actions. Hold Right and Shot, then release Dash on the first drill movement. Both cases advance by four pixels, but the combined case exits to step two while tap alone stays in step eight.
- ChimeraRideArmor.CheckDashCommand decrements tapTimer before testing the action. It sets buttonDash = !doubleTap in the drilling branch, so a simultaneous trigger takes directional continuation in XSharp. Native drill processing lets the second helper set button mode. Compare the next movement and script when Dash is released immediately. Also check an ordinary successful tap at timer one, since the CPU leaves that window armed.
- Tests supply independently controlled held and edge words. Confirm the simultaneous edge with a mapped-input recording, including the order of terrain, recoil and charge state updates.
