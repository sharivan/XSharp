# X3 — Ride Armor fall handoff, Hawk thrust, signed cap and two touchdown paths

$03:9D79 (headerless file offset $019D79). Action $18 consumes two independent flags for preserved motion and preserved pose. Holding Jump in a Hawk can apply upward thrust for forty eligible updates before gravity. The cap compares before that gravity update. The fixed vehicle uses D=$0CC8, DBR=$06, binary M8 X8. $03:93ED copies mapped held and edge words before the active controller indexes actions. Normal returns to $03:94ED leave the accumulator, indexes and arithmetic flags as scratch. The dispatcher then runs recoil and contact work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$02 | 2 | Raw action offset and step byte. $03:A272 sets the action and clears the step. | `03:94E8`, `03:9D79` |
| Vehicle | +$0B | 1 | Mask $40 selects an occupied vehicle. Mask two inhibits local motion. | `03:9D9C`, `03:9DB5`, `03:9DCB`, `03:9DE5` |
| Vehicle | +$1A | 4 | Horizontal and vertical signed velocities, 256 units per pixel. | `03:9D8C`, `03:9D8E`, `03:9E0D`, `03:9E32`, `03:9E3B` |
| Vehicle | +$2B | 2 | Either bit two indicates support before the next terrain call. | `03:9DC3`, `03:9DC5` |
| Vehicle | +$45 | 2 | Gravity and horizontal acceleration backup on the ordinary entry. | `03:9D90`, `03:9D92` |
| Vehicle | +$4A | 1 | Held-update budget for Hawk thrust. | `03:9D98`, `03:9E20`, `03:9E2B` |
| Vehicle | +$4B | 1 | Two is Hawk. | `03:9E14` |
| Vehicle | +$4C | 1 | Bit four preserves incoming motion, bit one preserves the occupied script, bit two inhibits control, bit six gates a Shot. | `03:9D81`, `03:9DA2`, `03:9DA6`, `03:9DF1`, `03:9DF7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:952E` | `79 9D` | `03` | `03:9D79` | `03:94EA` | Fall, with or without a pilot. |
| `03:9D86` | `B2 A7` | `03` | `03:A7B2` | `03:9D85` | Sample gravity from wet bit zero. |
| `03:9DAD` | `67 A2` | `03` | `03:A267` | `03:9DAC` | Update the pilot selector unless +$3E is nonzero. |
| `03:9DB2` | `67 B9 04` | encoded | `04:B967` | `03:9DB1` | Install the selected vehicle script. |
| `03:9DBA` | `5C A2` | `03` | `03:A25C` | `03:9DB9` | Dismount predicate, Z clear on the chord. |
| `03:9DC1` | `72 A2` | `03` | `03:A272` | `03:9DC0` | Change action and clear step. |
| `03:9DD8` | `A2 D5 04` | encoded | `04:D5A2` | `03:9DD7` | Arm the stepped camera shake. |
| `03:9DDE` | `72 A2` | `03` | `03:A272` | `03:9DDD` | Change action and clear step. |
| `03:9DE3` | `72 A2` | `03` | `03:A272` | `03:9DE2` | Change action and clear step. |
| `03:9DFC` | `4B 9B` | `03` | `03:9B4B` | `03:9DFB` | Clear the interlock on a negative marker. |
| `03:9DFF` | `4A B9 04` | encoded | `04:B94A` | `03:9DFE` | Advance the current vehicle script. |
| `03:9E0B` | `B6 A2` | `03` | `03:A2B6` | `03:9E0A` | Air attack selection. |
| `03:9E12` | `5B A3` | `03` | `03:A35B` | `03:9E11` | Apply signed steering magnitude. |
| `03:9E29` | `7C A6` | `03` | `03:A67C` | `03:9E28` | Model two effect request. |
| `03:9E42` | `F8 D6 02` | encoded | `02:D6F8` | `03:9E41` | Apply acceleration and integrate both axes. |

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

### 03:9D79

First dispatch. Reset unless the preserve flag was set.

```asm
; Source    M   X   Instruction       Interpretation
03:9D79   8   8   LDX $03
03:9D7B   8   8   BNE $03:9DB5      ; Nonzero step skips all initialization.
03:9D7D   8   8   INC $03
03:9D7F   8   8   LDA #$10
03:9D81   8   8   TRB $4C           ; TRB clears mask $10. Z comes from the old value.
03:9D83   8   8   BNE $03:9D94      ; A set old bit preserves velocities and the existing acceleration and backup.
03:9D85   8   8   JSR $A7B2         ; Use current water flag, then clear the horizontal acceleration.
03:9D88   8   8   STZ $1F
03:9D8A   8   8   REP #$20
03:9D8C  16   8   STZ $1A           ; Zero both velocities before checking the ground.
03:9D8E  16   8   STZ $1C
03:9D90  16   8   LDA $1E
03:9D92  16   8   STA $45           ; Keep the two acceleration bytes together.
```

### 03:9D94

Flight budget and pose continuity.

```asm
; Source    M   X   Instruction       Interpretation
03:9D94  16   8   SEP #$20          ; Narrow A. The preserve branch arrives with M8 already.
03:9D96   8   8   LDA #$28
03:9D98   8   8   STA $4A           ; Supply 40 on every model. The later consumer requires model two.
03:9D9A   8   8   INC $2F
03:9D9C   8   8   BIT $0B
03:9D9E   8   8   BVC $03:9DAF      ; V clear means empty. Still install a vehicle script in that case.
03:9DA0   8   8   LDA #$02
03:9DA2   8   8   BIT $4C
03:9DA4   8   8   BEQ $03:9DAA      ; An occupied vehicle coming from the jump can preserve its existing script.
03:9DA6   8   8   TRB $4C           ; Consume mask two only on that path.
03:9DA8   8   8   BRA $03:9DB5
```

### 03:9DAA

Install a new pose.

```asm
; Source    M   X   Instruction       Interpretation
03:9DAA   8   8   LDA #$1A
03:9DAC   8   8   JSR $A267         ; Pilot selector $1A on the occupied path only.
03:9DAF   8   8   LDA #$1A
03:9DB1   8   8   JSL $04B967       ; Vehicle selector $1A.
```

### 03:9DB5

Occupied dismount precedes both contact and Shot.

```asm
; Source    M   X   Instruction       Interpretation
03:9DB5   8   8   BIT $0B
03:9DB7   8   8   BVC $03:9DC3      ; Empty falls skip the predicate.
03:9DB9   8   8   JSR $A25C
03:9DBC   8   8   BEQ $03:9DC3
03:9DBE   8   8   LDA #$16
03:9DC0   8   8   JMP $A272         ; Tail to action $16.
```

### 03:9DC3

Unoccupied touchdown.

```asm
; Source    M   X   Instruction       Interpretation
03:9DC3   8   8   LDA $2B
03:9DC5   8   8   ORA $2C
03:9DC7   8   8   BIT #$04
03:9DC9   8   8   BEQ $03:9DE5      ; Without support continue to the motion gates.
03:9DCB   8   8   BIT $0B
03:9DCD   8   8   BVS $03:9DE0      ; Branch around the immediate shake if piloted.
03:9DCF   8   8   STZ $2F           ; Clear +$2F for the empty path.
03:9DD1   8   8   LDX #$02
03:9DD3   8   8   LDY #$01
03:9DD5   8   8   LDA #$0A
03:9DD7   8   8   JSL $04D5A2       ; A=10, X=2, Y=1, both widths eight.
03:9DDB   8   8   LDA #$16
03:9DDD   8   8   JMP $A272         ; Queue action $16, which also handles the empty opening.
```

### 03:9DE0

Occupied touchdown.

```asm
; Source    M   X   Instruction       Interpretation
03:9DE0   8   8   LDA #$0A          ; Queue action $0A. Its first visit starts the shake and handles the next input.
03:9DE2   8   8   JMP $A272
```

### 03:9DE5

Airborne gates.

```asm
; Source    M   X   Instruction       Interpretation
03:9DE5   8   8   LDA $0B
03:9DE7   8   8   BIT #$02
03:9DE9   8   8   BNE $03:9E45      ; Bit one of +$0B skips all motion here.
03:9DEB   8   8   LDA $0B
03:9DED   8   8   BIT $0B
03:9DEF   8   8   BVC $03:9E36      ; Empty falls still apply gravity.
03:9DF1   8   8   LDA $4C
03:9DF3   8   8   BIT #$04
03:9DF5   8   8   BNE $03:9E36      ; Flood skips steering and thrust but keeps the gravity step.
03:9DF7   8   8   BIT $4C           ; Test shot interlock via V.
03:9DF9   8   8   BVC $03:9E04
03:9DFB   8   8   JSR $9B4B
03:9DFE   8   8   JSL $04B94A
03:9E02   8   8   BRA $03:9E0D      ; An interlocked shot can advance the script and still steer.
```

### 03:9E04

Free to attack.

```asm
; Source    M   X   Instruction       Interpretation
03:9E04   8   8   LDA $3B           ; A Shot edge exits to the launcher before steering or gravity.
03:9E06   8   8   BIT #$40
03:9E08   8   8   BEQ $03:9E0D
03:9E0A   8   8   JMP $A2B6
```

### 03:9E0D

Occupied, controllable motion.

```asm
; Source    M   X   Instruction       Interpretation
03:9E0D   8   8   STZ $1A           ; Clear X velocity before testing the asymmetric steering predicate.
03:9E0F   8   8   STZ $1B
03:9E11   8   8   JSR $A35B
03:9E14   8   8   LDA $4B
03:9E16   8   8   CMP #$02          ; Only the Hawk checks held Jump here.
03:9E18   8   8   BNE $03:9E36
03:9E1A   8   8   LDA $37
03:9E1C   8   8   BIT #$80
03:9E1E   8   8   BEQ $03:9E36      ; No held Jump means no fuel spent.
03:9E20   8   8   LDA $4A
03:9E22   8   8   BEQ $03:9E36
03:9E24   8   8   AND #$03          ; Use the low bits before decrement.
03:9E26   8   8   BNE $03:9E2B
03:9E28   8   8   JSR $A67C         ; Attempt the effect on counts 40, 36, down through 4.
03:9E2B   8   8   DEC $4A           ; Allocation status does not suppress consumption.
03:9E2D   8   8   REP #$20
03:9E2F  16   8   LDA #$0100
03:9E32  16   8   STA $1C           ; Replace Y velocity with +256 upward. Gravity applies immediately.
03:9E34  16   8   SEP #$20
```

### 03:9E36

Clamp before acceleration.

```asm
; Source    M   X   Instruction       Interpretation
03:9E36   8   8   REP #$20
03:9E38  16   8   LDA #$FA80        ; $FA80 is -1408 subpixels with up positive.
03:9E3B  16   8   CMP $1C
03:9E3D  16   8   BMI $03:9E41      ; BMI tests bit 15 of the wrapped subtraction. At ordinary speeds, a less negative velocity skips the store.
03:9E3F  16   8   STA $1C
03:9E41  16   8   JSL $02D6F8       ; M16 X8. A dry cap visit ends at -1472, a wet cap visit at -1440 with gravity $20.
03:9E45  16   8   SEP #$20          ; The inhibited branch can also reach this SEP with M8.
03:9E47   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-039683.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `docs/parity/native-code/x3/x3-shared-039b4b.md`
- `docs/parity/native-code/x3/x3-shared-03a7bf.md`
- `docs/parity/native-code/x3/x3-shared-02d76c.md`
- `docs/parity/native-code/x3/x3-shared-04c469.md`
- `docs/parity/native-code/x3/x3-service-04d5a2.md`
- `docs/parity/native-code/x3/x3-pool-f527-2c.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-23.md`
- `XSharp/Engine/Entities/Objects/X3RideArmorMotion.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs`
- `XSharp.Tests/X3RideArmorMotionTests.cs`

## Open questions

- Regression. test_x3_vehicle_controls.py supplies the Hawk in stage 7, executes the occupied handoff, and holds Jump from the first idle visit. Fall is selected at 32. Thrust gives +192 net upward speed on visits 33 through 72. The trace sees ten effect requests at four-visit intervals, without assuming that every allocation succeeded. Visit 72 is 21474 subpixels above the initial position. Visit 101 has support and -1472 velocity. Visit 102 selects landing at initial integer Y plus 158 fractional units.
- Boundary tests isolate the two flag consumptions, empty touchdown, Up plus Jump with Shot, and the 16-bit clamp. $7FFF is a deliberately out-of-range input and also takes the store because $FA80 minus $7FFF wraps to $7A81.
- XSharp. X3RideArmorMotion.BeginFall and FallImpulse use 40 held visits, while ChimeraRideArmor.FallStep also caps before gravity in the opposite Y convention. Their ordinary arithmetic agrees with this trace. The engine reads VehicleGravity from current submersion, whereas the ROM reads a saved acceleration byte. Check changing water status during a fall, external recoil and the unusual wrapped case separately.
