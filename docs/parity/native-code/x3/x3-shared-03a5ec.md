# X3 — Ride Armor camera retention before the action pass

$03:A5EC (headerless file offset $01A5EC). This active-state guard returns C clear for relative integer X in [−128,384) and Y in [−96,320), interpreting the differences modulo 65536 in the ordinary neighborhood of the camera. Carry set short-circuits the action pass and retires the fixed record. The late occupied X correction and vertical retirement at $03:A44E are independent. D=$0CC8, DBR=$06, binary M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle $0CC8 | +$01 | 1 | Primary mode two selects this guard. | `03:9403`, `03:9405` |
| Vehicle $0CC8 | +$05 | 2 | X integer independent of the fraction. | `03:A5EF`, `03:A5F1` |
| Vehicle $0CC8 | +$08 | 2 | Y integer, inspected only after successful X. | `03:A5FE`, `03:A600` |
| Low WRAM | $1E5D | 2 | Primary camera X integer. | `03:A5F1` |
| Low WRAM | $1E60 | 2 | Primary camera Y integer. | `03:A600` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9415` | `1B 94` | `03` | `03:941B` | `03:9405` | Setup. |
| `03:9417` | `6F 94` | `03` | `03:946F` | `03:9405` | Active. |
| `03:9419` | `44 A1` | `03` | `03:A144` | `03:9405` | Retirement. |
| `03:9470` | `EC A5` | `03` | `03:A5EC` | `03:946F` | Camera predicate. |
| `03:9475` | `28 D9 02` | encoded | `02:D928` | `03:9474` | Immediate retirement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:9403

Outer vehicle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:9403   8   8   LDX $01
03:9405   8   8   JSR ($9415,X)     ; Mode two checks the camera before damage and action processing.
```

### 03:946F

Reject before the remaining vehicle work.

```asm
; Source    M   X   Instruction       Interpretation
03:946F   8   8   JSR $A5EC
03:9472   8   8   BCC $03:9479      ; Clear carry continues at $9479.
03:9474   8   8   JSL $02D928       ; Set carry calls the common slot release even with a pilot or pending destruction phase.
03:9478   8   8   RTS               ; Return through the ordinary fixed-record wrapper.
```

### 03:A5EC

Two independent word comparisons.

```asm
; Source    M   X   Instruction       Interpretation
03:A5EC   8   8   REP #$20
03:A5EE  16   8   SEC
03:A5EF  16   8   LDA $05           ; Use only integer X. SEC avoids dependence on entry carry.
03:A5F1  16   8   SBC $1E5D
03:A5F4  16   8   CLC               ; Discard subtraction carry before adding 128.
03:A5F5  16   8   ADC #$0080
03:A5F8  16   8   CMP #$0200
03:A5FB  16   8   BCS $03:A60A      ; Reject if the biased word is at least 512. This path does not read Y.
03:A5FD  16   8   SEC               ; Start a fresh Y subtraction.
03:A5FE  16   8   LDA $08
03:A600  16   8   SBC $1E60
03:A603  16   8   CLC
03:A604  16   8   ADC #$0060        ; Bias by 96 vertically.
03:A607  16   8   CMP #$01A0        ; Reject if at least 416.
03:A60A  16   8   SEP #$20
03:A60C   8   8   RTS               ; Return M8/X8 with the last biased difference in B:A. N/Z/C are from the comparison, V from the preceding addition. X, Y, D and DBR unchanged.
```

## Sources

- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `tools/parity/native_notes/x3-shared-03a39e.json`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`

## Open questions

- Regression. Test all four exact limits and adjacent pixels with different fractions and both incoming carry states. Put the camera near $FFFF to verify the wrap. Force an occupied vehicle with a pending destruction update outside the horizontal limit and check that its header clears before any phase work.
- ChimeraRideArmor.OnThink compares the same rounded relative limits. The host skips this check while StationHeld or Suspended and uses an unwrapped difference. Verify how these choices map to native primary modes and offscreen transitions.
- The camera test is a retention decision. It does not imply that a retained record is submitted to the renderer.
