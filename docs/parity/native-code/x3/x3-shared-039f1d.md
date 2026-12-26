# X3 — Kangaroo can lose the drill request while the release animation advances through recoil

$03:9F1D (headerless file offset $019F1D). This extends the action $1A drill dash gate with the actual charge, release and weapon sweeps. D=$0CC8 and DBR=$06 at the action, byte A and indices, binary arithmetic. The charge and animation countdowns are separate. Contact late in one visit can suppress an allocation on the next while the script consumes its only launch marker. The test reaches this through the real damage path without assigning a recoil value directly.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$03 | 1 | Secondary phase of action $1A. | `03:9E48`, `03:9EAA`, `03:9F45`, `03:9F56` |
| Vehicle | +$0B | 1 | Mask 2 inhibits release and mask $10 initiates dash. | `03:94A5`, `03:9EA2`, `03:9EB3`, `03:9EDD`, `03:9F1D` |
| Vehicle | +$0F | 1 | Script marker. Bit 6 suppresses launch, bit 7 ends recovery. | `03:9EE3`, `03:9F02` |
| Vehicle | +$49 | 1 | Charge phase. Zero admits the release. | `03:9F50` |
| Vehicle | +$4F | 1 | Dash countdown or release duration, separate from script delay. | `03:9EEC`, `03:9F3F`, `03:A7A9` |
| Low WRAM | $0D14 | 1 | Vehicle +$4C includes the pending-hit bit written by the enemy path and the flood bit. | `04:CED1`, `03:947F`, `03:9F23` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:9530` | `48 9E` | `03` | `03:9E48` | `03:94EA` | Action $1A. |
| `03:9E4D` | `59 9E` | `03` | `03:9E59` | `03:9E4A` | Attach fist. |
| `03:9E4F` | `6F 9E` | `03` | `03:9E6F` | `03:9E4A` | Stationary drill. |
| `03:9E51` | `DD 9E` | `03` | `03:9EDD` | `03:9E4A` | Release. |
| `03:9E53` | `02 9F` | `03` | `03:9F02` | `03:9E4A` | Recover. |
| `03:9E55` | `10 9F` | `03` | `03:9F10` | `03:9E4A` | Dash. |
| `03:9E57` | `DD 9E` | `03` | `03:9EDD` | `03:9E4A` | Dash release. |
| `00:D981` | `3B DA` | `00` | `00:DA3B` | `00:D980` | Fixed slot. |
| `00:D9A2` | `9F DB` | `00` | `00:DB9F` | `00:D9A1` | Weapon sweep. |
| `04:CB67` | `5C CC 04` | encoded | `04:CC5C` | `04:CB66` | Box intersection. |
| `04:CB6D` | `8F CE` | `04` | `04:CE8F` | `04:CB6C` | Vehicle damage. |
| `03:94EE` | `54 A5` | `03` | `03:A554` | `03:94ED` | Recoil after action. |
| `03:9EAF` | `8E A7` | `03` | `03:A78E` | `03:9EAE` | Dash setup. |
| `03:9EEA` | `D4 A5` | `03` | `03:A5D4` | `03:9EE9` | ID $22 request. |
| `03:9EFE` | `4A B9 04` | encoded | `04:B94A` | `03:9EFD` | Advance script. |
| `03:9F34` | `72 A2` | `03` | `03:A272` | `03:9F33` | Loss of support. |
| `03:9F37` | `F3 D7 02` | encoded | `02:D7F3` | `03:9F36` | Integrate motion. |
| `03:9F3B` | `0D A6` | `03` | `03:A60D` | `03:9F3A` | Held control. |
| `03:9F4A` | `67 A2` | `03` | `03:A267` | `03:9F49` | Pilot script. |
| `03:9F5E` | `8E A7` | `03` | `03:A78E` | `03:9F5D` | Release duration. |
| `03:9F66` | `67 B9 04` | encoded | `04:B967` | `03:9F65` | Vehicle script. |
| `03:A7AE` | `2B 80 01` | encoded | `01:802B` | `03:A7AD` | CPU command. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B53F` | `03353F` | `03:A790` | 2 | 2 | 2 | 4 | Unsigned speeds in 256ths of a pixel. |
| `06:B543` | `033543` | `03:A7A6` | 2 | 1 | 1 | 2 | Dash and release counts. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D96E

Visit boundary.

```asm
; Source    M   X   Instruction       Interpretation
00:D96E   8   8   SEP #$20
00:D970   8   8   INC $09CC         ; Advance the gameplay counter before the fixed slot.
00:D973   8   8   STZ $1F1E
00:D976   8   8   LDX $1F27
00:D979   8   8   BEQ $00:D980      ; The unrestricted branch is used by the controlled encounter.
00:D97B   8   8   JSR $DA4E
00:D97E   8   8   BRA $00:D983
```

### 00:D980

After selecting the unrestricted vehicle.

```asm
; Source    M   X   Instruction       Interpretation
00:D980   8   8   JSR $DA3B         ; The model can allocate weapons before their sweep.
00:D983   8   8   STZ $0CF4
00:D986   8   8   LDX $1F24
00:D989   8   8   BNE $00:D98F      ; The test supplies $1F24=1 and holds the input word directly.
00:D98B   8   8   JSL $048000
00:D98F   8   8   STZ $0A04
00:D992   8   8   LDA $1F35
00:D995   8   8   BNE $00:D9B1      ; $1F35=0 selects early weapons.
00:D997   8   8   LDA $1F25
00:D99A   8   8   BEQ $00:D9A1      ; No weapon restriction in this case.
00:D99C   8   8   JSR $DBC1
00:D99F   8   8   BRA $00:D9A4
```

### 00:D9A1

Ordinary weapon pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D9A1   8   8   JSR $DB9F         ; The newly selected ID can run on the same visit.
```

### 00:D9CB

Enemy selection.

```asm
; Source    M   X   Instruction       Interpretation
00:D9CB   8   8   LDA $1F27         ; The controlled sequence stops immediately before $D9D5 to substitute one isolated contact source.
00:D9CE   8   8   BEQ $00:D9D5
00:D9D0   8   8   JSR $DCE2
00:D9D3   8   8   BRA $00:D9D8
```

### 04:CB59

Mounted contact route.

```asm
; Source    M   X   Instruction       Interpretation
04:CB59   8  16   LDA $0CC8         ; Require an active vehicle.
04:CB5C   8  16   BEQ $04:CB6F
04:CB5E   8  16   LDA $0CF8         ; Nonzero $0CF8 rejects a second contact.
04:CB61   8  16   BNE $04:CB6F
04:CB63   8  16   LDX #$0CC8
04:CB66   8  16   JSL $04CC5C       ; Use X=$0CC8 and the source D to check the two descriptors.
04:CB6A   8  16   BCC $04:CB6F
04:CB6C   8  16   JMP $CE8F         ; Carry set admits the original damage routine.
```

### 04:CEBC

Accepted damage.

```asm
; Source    M   X   Instruction       Interpretation
04:CEBC   8  16   STA $0D07         ; Store the signed one-pixel kick in this test.
04:CEBF   8  16   LDA $0CEF
04:CEC2   8  16   AND #$7F
04:CEC4   8  16   SEC               ; Subtract source damage from the masked health.
04:CEC5   8  16   SBC $26
04:CEC7   8  16   STA $0CEF
04:CECA   8  16   BPL $04:CECF
04:CECC   8  16   STZ $0CEF
04:CECF   8  16   LDA #$20
04:CED1   8  16   TSB $0D14         ; Set mask $20 for the next vehicle pass before returning with byte indices.
04:CED4   8  16   SEP #$10
04:CED6   8   8   LDA #$01
04:CED8   8   8   RTL
```

### 03:9479

Vehicle sees pending damage.

```asm
; Source    M   X   Instruction       Interpretation
03:9479   8   8   LDA #$29
03:947B   8   8   ORA $33           ; Combine base $29 and facing.
03:947D   8   8   STA $11
03:947F   8   8   LDA $4C
03:9481   8   8   BIT #$20          ; The pending hit takes priority over input. Nonzero HP skips the fatal warning setup.
03:9483   8   8   BEQ $03:94AF
03:9485   8   8   LDA $27
03:9487   8   8   BNE $03:949A
```

### 03:94A3

Before the command checks.

```asm
; Source    M   X   Instruction       Interpretation
03:94A3   8   8   LDA #$02
03:94A5   8   8   TSB $0B           ; The temporary inhibition bit is already set when action $1A runs.
03:94A7   8   8   LDA #$02
03:94A9   8   8   STA $40           ; Initialize recoil only after action dispatch at $94ED.
03:94AB   8   8   LDA #$0E
03:94AD   8   8   TRB $11
```

### 03:94E8

Action before recoil.

```asm
; Source    M   X   Instruction       Interpretation
03:94E8   8   8   LDX $02
03:94EA   8   8   JSR ($9516,X)     ; Action $1A chooses $9E48.
03:94ED   8   8   JSR $A554         ; The existing recoil review covers these integrations. A final recoil visit still inhibited its earlier weapon check.
```

### 03:9E48

Secondary selector.

```asm
; Source    M   X   Instruction       Interpretation
03:9E48   8   8   LDX $03           ; Six byte displacements. Offsets 4 and 10 both reach $9EDD.
03:9E4A   8   8   JMP ($9E4D,X)
```

### 03:9E86

Stationary drill.

```asm
; Source    M   X   Instruction       Interpretation
03:9E86   8   8   LDA $0B
03:9E88   8   8   BIT #$02
03:9E8A   8   8   BNE $03:9ED8      ; Recoil leaves the script running.
03:9E8C   8   8   LDA $4C
03:9E8E   8   8   BIT #$04
03:9E90   8   8   BNE $03:9EDC      ; Flooded skips the script here.
03:9E92   8   8   JSR $A389         ; Adjust facing before checking support.
03:9E95   8   8   LDA $2B
03:9E97   8   8   ORA $2C
03:9E99   8   8   BIT #$04
03:9E9B   8   8   BNE $03:9EA2
03:9E9D   8   8   LDA #$18
03:9E9F   8   8   JMP $A272         ; Lost support chooses action $18.
```

### 03:9EA2

Request enters dash before charge release.

```asm
; Source    M   X   Instruction       Interpretation
03:9EA2   8   8   LDA $0B
03:9EA4   8   8   BIT #$10
03:9EA6   8   8   BEQ $03:9EBF
03:9EA8   8   8   LDA #$08
03:9EAA   8   8   STA $03           ; Select step eight.
03:9EAC   8   8   LDY #$00
03:9EAE   8   8   JSR $A78E         ; Y zero requests speed 4 and duration 64.
03:9EB1   8   8   LDA #$10
03:9EB3   8   8   TRB $0B           ; Consume the request before selecting script 12.
03:9EB5   8   8   LDA #$0C
03:9EB7   8   8   JSR $A267
03:9EBA   8   8   JSL $04B967
03:9EBE   8   8   RTS
```

### 03:9EDD

Release allocation gate.

```asm
; Source    M   X   Instruction       Interpretation
03:9EDD   8   8   LDA $0B
03:9EDF   8   8   BIT #$02
03:9EE1   8   8   BNE $03:9EFD      ; Inhibition jumps over the marker test and DEC but still reaches the script step.
03:9EE3   8   8   BIT $0F           ; BIT reads V from bit 6 of the current marker.
03:9EE5   8   8   BVS $03:9EEC
03:9EE7   8   8   LDA #$22
03:9EE9   8   8   JSR $A5D4         ; Only marker $20 in the tested release window reaches the producer.
03:9EEC   8   8   DEC $4F           ; The countdown advances even on failed allocation.
```

### 03:9EFD

Common release continuation.

```asm
; Source    M   X   Instruction       Interpretation
03:9EFD   8   8   JSL $04B94A       ; The animation advances even when the preceding allocation gate was inhibited.
03:9F01   8   8   RTS
```

### 03:9F02

Recovery.

```asm
; Source    M   X   Instruction       Interpretation
03:9F02   8   8   LDA $0F
03:9F04   8   8   BPL $03:9F0B      ; Wait until the script produces a negative byte.
03:9F06   8   8   LDA #$02
03:9F08   8   8   JMP $A272         ; Set action 2 and clear the step.
```

### 03:9F0B

Recovery continues.

```asm
; Source    M   X   Instruction       Interpretation
03:9F0B   8   8   JSL $04B94A       ; Advance without moving the vehicle.
03:9F0F   8   8   RTS
```

### 03:9F10

Drill dash preconditions.

```asm
; Source    M   X   Instruction       Interpretation
03:9F10   8   8   JSR $A71B
03:9F13   8   8   JSR $A25C
03:9F16   8   8   BEQ $03:9F1D      ; No dismount enters the indexed gap at $9F1D.
03:9F18   8   8   LDA #$16
03:9F1A   8   8   JMP $A272
```

### 03:9F1D

Contact and support gates.

```asm
; Source    M   X   Instruction       Interpretation
03:9F1D   8   8   LDA $0B
03:9F1F   8   8   BIT #$02
03:9F21   8   8   BNE $03:9F50      ; Unlike stationary drill, recoil skips directly to the charge test.
03:9F23   8   8   LDA $4C
03:9F25   8   8   BIT #$04
03:9F27   8   8   BNE $03:9F50      ; Flooded also skips movement and still tests charge.
03:9F29   8   8   LDA $2B
03:9F2B   8   8   ORA $2C
03:9F2D   8   8   BIT #$04          ; Require support mask 4 from either byte.
03:9F2F   8   8   BNE $03:9F36
03:9F31   8   8   LDA #$18
03:9F33   8   8   JMP $A272         ; No support selects action $18 immediately.
```

### 03:9F36

Grounded dash.

```asm
; Source    M   X   Instruction       Interpretation
03:9F36   8   8   JSL $02D7F3       ; Advance by the old horizontal speed before reading the continuation input.
03:9F3A   8   8   JSR $A60D
03:9F3D   8   8   BEQ $03:9F43      ; An input release leaves the countdown unchanged.
03:9F3F   8   8   DEC $4F
03:9F41   8   8   BNE $03:9F50
03:9F43   8   8   LDA #$02
03:9F45   8   8   STA $03
03:9F47   8   8   LDA #$0B          ; Select script $0B. A simultaneous charge release may replace it immediately.
03:9F49   8   8   JSR $A267
03:9F4C   8   8   JSL $04B967
```

### 03:9F50

Common charge test.

```asm
; Source    M   X   Instruction       Interpretation
03:9F50   8   8   LDA $49
03:9F52   8   8   BNE $03:9F69      ; Nonzero keeps the current action.
03:9F54   8   8   LDA #$0A
03:9F56   8   8   STA $03           ; Select the second release route even if step two was just stored.
03:9F58   8   8   JSR $A67C
03:9F5B   8   8   LDY #$02
03:9F5D   8   8   JSR $A78E         ; Speed six and timer 48. Release does not integrate that speed.
03:9F60   8   8   LDA #$0D
03:9F62   8   8   JSR $A267
03:9F65   8   8   JSL $04B967       ; Install script $0D and advance once on entry.
03:9F69   8   8   JSL $04B94A
03:9F6D   8   8   RTS
```

### 03:A78E

Signed speed and duration pair.

```asm
; Source    M   X   Instruction       Interpretation
03:A78E   8   8   REP #$20
03:A790  16   8   LDA $B53F,Y       ; Y 0 or 2 indexes $0400 or $0600.
03:A793  16   8   STA $34
03:A795  16   8   BIT $32           ; V comes from facing bit 6 at +$33, the high byte of this word.
03:A797  16   8   BVS $03:A79D
03:A799  16   8   EOR #$FFFF
03:A79C  16   8   INC A
03:A79D  16   8   STA $1A           ; Store signed speed while preserving the magnitude at +$34.
03:A79F  16   8   SEP #$20
03:A7A1   8   8   STZ $31
03:A7A3   8   8   TYA
03:A7A4   8   8   LSR A             ; Convert a word offset to a byte index.
03:A7A5   8   8   TAY
03:A7A6   8   8   LDA $B543,Y
03:A7A9   8   8   STA $4F           ; Dash 64, release 48.
03:A7AB   8   8   LDA #$30
03:A7AD   8   8   JSL $01802B       ; CPU command $30. Its returned flags are not used here.
03:A7B1   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a3b2.md`
- `docs/parity/native-code/x3/x3-shared-03a74d.md`
- `docs/parity/native-code/x3/x3-shared-03a554.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-19.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-22.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Combat.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.Kangaroo.cs`
- `XSharp/Engine/Entities/Weapons/X3KangarooDrill.cs`
- `XSharp.Tests/ChimeraCombatTests.cs`
- `XSharp.Tests/X3RideArmorSlotTests.cs`

## Open questions

- Regression. test_x3_bank01_03_hud.py runs kangaroo_schedule on the actual stage 7 foreground. The mounted state, camera bounds and held Shot on visits 1 through 66 are supplied. $00:D96E runs to the pre-enemy boundary. At 61 the action becomes $1A, at 62 the fist takes a slot, at 67 the release starts and at 74 the fist frees its slot. The normal drill pair starts at 75. Recovery begins at 115, the shaft retires at 117, the head at 118, and idle begins at 132.
- An isolated source at (4219,1440) overlaps the mounted vehicle at (4224,1439) through $04:CB31 and $04:CC5C. Its one damage leaves 31 HP and inhibits the next five release checks. Contact after any visit 70 through 74 loses the shot. Contact after 69 or 75 still allows the shot at 75. With contact after 74 the timer stays at 41 through 79, yet the marker advances from $20 to $E0 on 75. All seven hit cases enter recovery at 120 and idle at 137.
- XSharp. ChimeraRideArmor.OnThink runs UpdateRecoil instead of UpdateVehicle during the kick. UpdateRecoil advances ordinary punches but omits DrillRelease. The launch check at ticks == 8 in UpdateDrill can therefore be delayed past a window the CPU consumes. Compare with the same action age and contact order. The fixture omits player movement and supplies a contact source. It establishes a reachable controller path, not a naturally recorded encounter.
