# X3 — Ride Armor jump can integrate horizontal motion twice at takeoff

$03:99B0 (headerless file offset $0199B0). Action $08 selects three substeps by byte offset. The step-two marker can enter step four without returning. A dash launch therefore retains one horizontal update from its old motion and may add a second, independently steered update on the same dispatch. The fixed vehicle uses D=$0CC8, DBR=$06, binary M8 X8. $03:93ED copies mapped held and edge words before the active controller indexes actions. Normal returns to $03:94ED leave the accumulator, indexes and arithmetic flags as scratch. The dispatcher then runs recoil and contact work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$02 | 2 | Raw action offset and step byte. $03:A272 sets the action and clears the step. | `03:94E8`, `03:99B0` |
| Vehicle | +$0F | 1 | Marker. $81 opens the gate, $80 alone does not. | `03:99F4` |
| Vehicle | +$1A | 2 | Horizontal velocity in subpixels, retained at setup only for the dash launch. | `03:99CA`, `03:9A31`, `03:9A33`, `03:A36C` |
| Vehicle | +$1C | 2 | Positive up, negative down. The sign is tested on the high byte. | `03:99CF`, `03:9A40` |
| Vehicle | +$2B | 2 | The union of contacts supplies ceiling bit three. | `03:9A38`, `03:9A3A` |
| Vehicle | +$34 | 2 | Unsigned steering magnitude. Normal $0130, from a dash $0400. | `03:A362` |
| Vehicle | +$37 | 1 | Held Jump mask $80 controls the Hawk ascent. | `03:9A4A` |
| Vehicle | +$3B | 1 | Rising Shot mask $40. | `03:9A12` |
| Vehicle | +$4C | 1 | Dash launch bit seven, attack bit six, flood bit two and fall handoff bit one. | `03:99C6`, `03:99D5`, `03:99FF`, `03:9A05`, `03:9A2B`, `03:9A52` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:951E` | `B0 99` | `03` | `03:99B0` | `03:94EA` | Jump for models zero through two. |
| `03:99B5` | `BB 99` | `03` | `03:99BB` | `03:99B2` | Arm the impulse. |
| `03:99B7` | `EC 99` | `03` | `03:99EC` | `03:99B2` | Advance horizontally before the marker test. |
| `03:99B9` | `FF 99` | `03` | `03:99FF` | `03:99B2` | Air controls. |
| `03:99C2` | `B2 A7` | `03` | `03:A7B2` | `03:99C1` | Sample gravity from wet bit zero. |
| `03:99D8` | `7C A6` | `03` | `03:A67C` | `03:99D7` | Model two effect request. |
| `03:99DF` | `2B 80 01` | encoded | `01:802B` | `03:99DE` | CPU command request. |
| `03:99E5` | `67 A2` | `03` | `03:A267` | `03:99E4` | Update the pilot selector unless +$3E is nonzero. |
| `03:99E8` | `67 B9 04` | encoded | `04:B967` | `03:99E7` | Install the selected vehicle script. |
| `03:99ED` | `4A B9 04` | encoded | `04:B94A` | `03:99EC` | Advance the current vehicle script. |
| `03:99F1` | `F3 D7 02` | encoded | `02:D7F3` | `03:99F0` | Horizontal integration only. |
| `03:9A0A` | `4B 9B` | `03` | `03:9B4B` | `03:9A09` | Clear the interlock on a negative marker. |
| `03:9A0D` | `4A B9 04` | encoded | `04:B94A` | `03:9A0C` | Advance the current vehicle script. |
| `03:9A19` | `B6 A2` | `03` | `03:A2B6` | `03:9A18` | Air attack selection. |
| `03:9A1C` | `5C A2` | `03` | `03:A25C` | `03:9A1B` | Dismount predicate, Z clear on the chord. |
| `03:9A23` | `72 A2` | `03` | `03:A272` | `03:9A22` | Change action and clear step. |
| `03:9A36` | `5B A3` | `03` | `03:A35B` | `03:9A35` | Apply signed steering magnitude. |
| `03:9A57` | `72 A2` | `03` | `03:A272` | `03:9A56` | Change action and clear step. |
| `03:9A5A` | `F8 D6 02` | encoded | `02:D6F8` | `03:9A59` | Apply acceleration and integrate both axes. |
| `03:A35C` | `89 A3` | `03` | `03:A389` | `03:A35B` | Return Z from the asymmetric facing update. |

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

### 03:99B0

Second dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:99B0   8   8   LDX $03           ; Use raw step $00, $02 or $04 as a byte offset in program bank $03.
03:99B2   8   8   JMP ($99B5,X)
```

### 03:99BB

Arm but do not integrate.

```asm
; Source    M   X   Instruction       Interpretation
03:99BB   8   8   INC $03           ; Step zero to two.
03:99BD   8   8   INC $03
03:99BF   8   8   STZ $1F           ; Zero horizontal acceleration.
03:99C1   8   8   JSR $A7B2         ; Sample +$4C bit zero into gravity through $06:B547.
03:99C4   8   8   REP #$20
03:99C6  16   8   BIT $4B           ; Word BIT at +$4B reads N from the sign bit of +$4C.
03:99C8  16   8   BMI $03:99CC
03:99CA  16   8   STZ $1A           ; Unless the dash jump flag was set, force zero horizontal velocity.
03:99CC  16   8   LDA #$0553
03:99CF  16   8   STA $1C           ; Store +1363 subpixels upward. Screen Y decreases for this sign.
03:99D1  16   8   SEP #$20
03:99D3   8   8   LDA #$80
03:99D5   8   8   TRB $4C           ; Consume only the high bit of the flags.
03:99D7   8   8   JSR $A67C         ; The Hawk effect allocation may fail without cancelling the jump.
03:99DA   8   8   INC $2F           ; Increment the motion flag rather than assigning one.
03:99DC   8   8   LDA #$31
03:99DE   8   8   JSL $01802B       ; Command $31.
03:99E2   8   8   LDA #$03
03:99E4   8   8   JSR $A267         ; Select pilot and vehicle script three.
03:99E7   8   8   JSL $04B967
03:99EB   8   8   RTS
```

### 03:99EC

Step two always attempts X integration.

```asm
; Source    M   X   Instruction       Interpretation
03:99EC   8   8   JSL $04B94A       ; Advance the script before reading the marker.
03:99F0   8   8   JSL $02D7F3       ; Use the saved velocity from the last dispatch.
03:99F4   8   8   LDA $0F
03:99F6   8   8   AND #$7F          ; A sign bit alone cannot open this gate.
03:99F8   8   8   BNE $03:99FB
03:99FA   8   8   RTS               ; No control test or gravity until the low seven bits are nonzero.
```

### 03:99FB

Fall through into step four.

```asm
; Source    M   X   Instruction       Interpretation
03:99FB   8   8   INC $03           ; Two increments select +$03=$04.
03:99FD   8   8   INC $03
03:99FF   8   8   LDA $4C           ; Normal step-four entry starts here on later visits.
03:9A01   8   8   BIT #$04
03:9A03   8   8   BNE $03:9A1B      ; Flood bypasses the attack test.
03:9A05   8   8   BIT $4C           ; Memory BIT gives the shot interlock in V.
03:9A07   8   8   BVC $03:9A12
03:9A09   8   8   JSR $9B4B
03:9A0C   8   8   JSL $04B94A       ; Even when the interlock clears, advance and skip the edge test.
03:9A10   8   8   BRA $03:9A1B
```

### 03:9A12

Air Shot has priority over the chord.

```asm
; Source    M   X   Instruction       Interpretation
03:9A12   8   8   LDA $3B
03:9A14   8   8   BIT #$40          ; Test $40 before the dismount predicate and before the +$0B inhibition check.
03:9A16   8   8   BEQ $03:9A1B
03:9A18   8   8   JMP $A2B6         ; Neither this tail nor the returning launcher performs the second motion update here.
```

### 03:9A1B

Secondary input.

```asm
; Source    M   X   Instruction       Interpretation
03:9A1B   8   8   JSR $A25C         ; Up held and Jump rising can dismount when the previous branch did not take the Shot exit.
03:9A1E   8   8   BEQ $03:9A25
03:9A20   8   8   LDA #$16
03:9A22   8   8   JMP $A272
```

### 03:9A25

Steering and end of ascent.

```asm
; Source    M   X   Instruction       Interpretation
03:9A25   8   8   LDA $0B
03:9A27   8   8   BIT #$02
03:9A29   8   8   BNE $03:9A5D      ; Inhibition returns early.
03:9A2B   8   8   LDA $4C
03:9A2D   8   8   BIT #$04
03:9A2F   8   8   BNE $03:9A5D      ; Flood similarly skips steering and motion.
03:9A31   8   8   STZ $1A           ; Discard existing X velocity only now. On the transition visit it has already moved the actor.
03:9A33   8   8   STZ $1B
03:9A35   8   8   JSR $A35B         ; Set signed +$34 speed on an accepted direction.
03:9A38   8   8   LDA $2B
03:9A3A   8   8   ORA $2C
03:9A3C   8   8   BIT #$08          ; Either ceiling mask forces fall.
03:9A3E   8   8   BNE $03:9A50
03:9A40   8   8   LDA $1D
03:9A42   8   8   BMI $03:9A50      ; The old velocity must already have its sign set. Zero still receives gravity.
03:9A44   8   8   LDA $4B
03:9A46   8   8   CMP #$02          ; Model two also checks held Jump.
03:9A48   8   8   BNE $03:9A59
03:9A4A   8   8   LDA $37
03:9A4C   8   8   BIT #$80
03:9A4E   8   8   BNE $03:9A59
03:9A50   8   8   LDA #$02
03:9A52   8   8   TSB $4C           ; Request script continuity for the occupied fall.
03:9A54   8   8   LDA #$18
03:9A56   8   8   JMP $A272         ; Queue $18 without running this dispatch’s second integrator.
```

### 03:9A59

Both-axis update.

```asm
; Source    M   X   Instruction       Interpretation
03:9A59   8   8   JSL $02D6F8       ; Subtract gravity before applying velocities. The first such visit after the marker may move X a second time.
03:9A5D   8   8   RTS               ; Return to the fixed-slot update.
```

### 03:A35B

Air steering.

```asm
; Source    M   X   Instruction       Interpretation
03:A35B   8   8   JSR $A389         ; A newly set Right-facing bit can leave Z set. Left forces Z clear.
03:A35E   8   8   BEQ $03:A370      ; No accepted direction leaves the caller’s zero intact.
03:A360   8   8   REP #$20
03:A362  16   8   LDA $34
03:A364  16   8   BIT $32           ; Word BIT reads V from bit six of +$33.
03:A366  16   8   BVS $03:A36C
03:A368  16   8   EOR #$FFFF        ; When facing left negate the magnitude.
03:A36B  16   8   INC A
```

### 03:A36C

Save or preserve.

```asm
; Source    M   X   Instruction       Interpretation
03:A36C  16   8   STA $1A           ; Store signed 16-bit horizontal velocity.
03:A36E  16   8   SEP #$20
03:A370   8   8   RTS               ; The early BEQ reaches the same RTS from M8.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-039683.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `docs/parity/native-code/x3/x3-shared-039b4b.md`
- `docs/parity/native-code/x3/x3-shared-03a7bf.md`
- `docs/parity/native-code/x3/x3-shared-02d76c.md`
- `docs/parity/native-code/x3/x3-pool-f527-2c.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-23.md`
- `XSharp/Engine/Entities/Objects/X3RideArmorMotion.cs`

## Open questions

- Regression. test_x3_vehicle_controls.py runs the stage 7 foreground, boarding and the ordinary dispatch through the boundary before enemy updates. With the first idle visit numbered one and a single Jump pulse there, visits two through nine retain +1363 and no Y displacement. Visit ten moves up 1299 and shows marker $81. At visits 30 and 31 the velocities are +19 then -45. Visit 32 selects falling without another integration.
- Dash control. kangaroo_dash_jump holds Dash on visits one to three. On four it releases Dash and pulses Jump while choosing neutral, Right or Left through visit 14. X moves +1024 each on visits one to three, zero on four and five, then +1024 on six through twelve. On 13 the observed X deltas are +1024, +2048 and zero respectively. On 14 they are zero, +1024 and -1024. Y deltas are -1299 and -1235 on those last two visits. The trace orders $03:99F0 before $03:9A59 on 13.
- XSharp. ChimeraRideArmor.UpdateVehicle uses a horizontal-only path before age eight and its ordinary Jumping branch then requests the steered velocity. The OnThink and DoPhysics comparison in docs/parity/native-kangaroo-inputs/README.md finds X displacement 1024 subpixels below the ROM at visit 13 for all three directions. Other X deltas and all Y deltas match in this fourteen-visit sequence. The airborne Shot chord test also selects melee before dismount on the ROM jump path. The engine checks dismount first after the windup. These probes supply mapped input directly and do not run player logic.
