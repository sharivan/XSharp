# X3 — Ride Armor launcher interlock samples the previous script flag

$03:9B4B (headerless file offset $019B4B). With D=$0CC8, DBR=$06 and M8/X8, this helper clears +$4C bit 6 only if the current +$0F byte is negative. Four nearby callers check the flag before ticking the script. A fifth rejoins terrain checks directly. On the isolated $03:99FF path with the ordinary model 2 or 3 shot script, the sign bit appears at the end of tick 17. Tick 18 releases the interlock but still bypasses a fresh shot. Tick 19 can accept one. These are admitted script updates after the launcher call.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle $0CC8 | +$0F | 1 | Previous script flags. Bit three and the weapon-box selector bits do not release this gate. | `03:9B4B`, `03:9B4D` |
| Vehicle $0CC8 | +$4C | 1 | Bit six interlocks the launcher across visits. Bit two can bypass the entire branch. | `03:A2CA`, `03:9860`, `03:9A03`, `03:9A05`, `03:9B53` |
| Vehicle $0CC8 | +$3B | 1 | High edge byte. Bit six requests a shot. | `03:9A12`, `03:9A14` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9865` | `4B 9B` | `03` | `03:9B4B` | `03:9864` | Sample current flags. |
| `03:9868` | `4A B9 04` | encoded | `04:B94A` | `03:9867` | Advance after sampling. |
| `03:995B` | `4B 9B` | `03` | `03:9B4B` | `03:995A` | Sample current flags. |
| `03:995E` | `4A B9 04` | encoded | `04:B94A` | `03:995D` | Advance after sampling. |
| `03:9A0A` | `4B 9B` | `03` | `03:9B4B` | `03:9A09` | Sample current flags. |
| `03:9A0D` | `4A B9 04` | encoded | `04:B94A` | `03:9A0C` | Advance after sampling. |
| `03:9DFC` | `4B 9B` | `03` | `03:9B4B` | `03:9DFB` | Sample current flags. |
| `03:9DFF` | `4A B9 04` | encoded | `04:B94A` | `03:9DFE` | Advance after sampling. |
| `03:9B9E` | `4B 9B` | `03` | `03:9B4B` | `03:9B9D` | Dash check. |
| `03:9A19` | `B6 A2` | `03` | `03:A2B6` | `03:9A18` | New shot. |
| `03:A2C4` | `F7 A2` | `03` | `03:A2F7` | `03:A2C3` | Count gate. |
| `03:A2CF` | `67 A2` | `03` | `03:A267` | `03:A2CE` | Pilot selector. |
| `03:A2D2` | `67 B9 04` | encoded | `04:B967` | `03:A2D1` | Script installer. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:A2C3

Existing launcher sequence.

```asm
; Source    M   X   Instruction       Interpretation
03:A2C3   8   8   JSR $A2F7         ; Test the owner’s active shot count first.
03:A2C6   8   8   BCS $03:A2C2
03:A2C8   8   8   LDA #$40
03:A2CA   8   8   TSB $4C           ; Set the interlock before the independent weapon-record allocations.
03:A2CC   8   8   LDA #$11
03:A2CE   8   8   JSR $A267
03:A2D1   8   8   JSL $04B967       ; Install selector $11 before entering the paired launcher.
03:A2D5   8   8   BRA $03:A301
```

### 03:9B4B

Read only the sign bit for the branch.

```asm
; Source    M   X   Instruction       Interpretation
03:9B4B   8   8   LDA $0F           ; A nonnegative source returns unchanged in low A. Z reflects whether it was zero.
03:9B4D   8   8   BMI $03:9B51      ; Negative skips the branch to the common return.
03:9B4F   8   8   BRA $03:9B55
```

### 03:9B51

Release without altering the script.

```asm
; Source    M   X   Instruction       Interpretation
03:9B51   8   8   LDA #$40
03:9B53   8   8   TRB $4C           ; Clear only bit six. Z set means the bit was already clear. A=$40 on this path.
03:9B55   8   8   RTS               ; Both return with N clear. B, X, Y, C, V, D, DBR and widths survive.
```

### 03:9860

Sample, then advance.

```asm
; Source    M   X   Instruction       Interpretation
03:9860   8   8   BIT $4C           ; Memory BIT takes V from +$4C bit six.
03:9862   8   8   BVC $03:986D
03:9864   8   8   JSR $9B4B         ; The taken path is already committed to bypassing a new shot on this visit.
03:9867   8   8   JSL $04B94A       ; Advance the script even if this check just cleared the bit.
03:986B   8   8   BRA $03:987B
```

### 03:9956

Sample, then advance.

```asm
; Source    M   X   Instruction       Interpretation
03:9956   8   8   BIT $4C           ; Memory BIT takes V from +$4C bit six.
03:9958   8   8   BVC $03:9963
03:995A   8   8   JSR $9B4B         ; The taken path is already committed to bypassing a new shot on this visit.
03:995D   8   8   JSL $04B94A       ; Advance the script even if this check just cleared the bit.
03:9961   8   8   BRA $03:996C
```

### 03:9A05

Sample, then advance.

```asm
; Source    M   X   Instruction       Interpretation
03:9A05   8   8   BIT $4C           ; Memory BIT takes V from +$4C bit six.
03:9A07   8   8   BVC $03:9A12
03:9A09   8   8   JSR $9B4B         ; The taken path is already committed to bypassing a new shot on this visit.
03:9A0C   8   8   JSL $04B94A       ; Advance the script even if this check just cleared the bit.
03:9A10   8   8   BRA $03:9A1B
```

### 03:9DF7

Sample, then advance.

```asm
; Source    M   X   Instruction       Interpretation
03:9DF7   8   8   BIT $4C           ; Memory BIT takes V from +$4C bit six.
03:9DF9   8   8   BVC $03:9E04
03:9DFB   8   8   JSR $9B4B         ; The taken path is already committed to bypassing a new shot on this visit.
03:9DFE   8   8   JSL $04B94A       ; Advance the script even if this check just cleared the bit.
03:9E02   8   8   BRA $03:9E0D
```

### 03:9B99

Dash path rejoins the terrain check directly.

```asm
; Source    M   X   Instruction       Interpretation
03:9B99   8   8   BIT $4C           ; Same gate test.
03:9B9B   8   8   BVC $03:9BA2
03:9B9D   8   8   JSR $9B4B
03:9BA0   8   8   BRA $03:9BAC      ; Proceed to $9BAC without a script tick in this short sequence.
```

### 03:99FF

Earlier exclusion in the tested branch.

```asm
; Source    M   X   Instruction       Interpretation
03:99FF   8   8   LDA $4C
03:9A01   8   8   BIT #$04
03:9A03   8   8   BNE $03:9A1B      ; Bit two bypasses both the interlock and the shot test.
```

### 03:9A12

Shot edge reached only when the previous check found the gate clear.

```asm
; Source    M   X   Instruction       Interpretation
03:9A12   8   8   LDA $3B
03:9A14   8   8   BIT #$40          ; Require a fresh Shot edge.
03:9A16   8   8   BEQ $03:9A1B
03:9A18   8   8   JMP $A2B6         ; Tail-call the existing model-sensitive launcher.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-23.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-24.md`
- `docs/parity/native-code/x3/x3-service-04b497.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp.Tests/X3RideArmorShotTests.cs`

## Open questions

- Regression. Sweep all 256 source bytes with a set and a clear gate. Test both model assemblies with free or exhausted weapon records. Keep a Shot edge asserted on each call to identify the earliest reopening point. Also hold the script counter still while bit two is set.
- ChimeraRideArmor.FirePair admits pose work despite pool refusal, and BeginAirShot seeds 18. UpdateVehicle tests busy before decrement. These choices agree with the uninterrupted case. Compare the effect of a skipped script visit or a phase transition, because release requires the native script flag to be sampled.
- The repeated edge is synthetic. This establishes which visits could take a shot. It does not establish the physical input pattern or number of rendered frames.
