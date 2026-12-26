# X3 — Ride Armor centering walks or leaps toward a whole-pixel goal

$03:9F6E (headerless file offset $019F6E). The mounted command $26 has ten step handlers. Three models walk toward the supplied X after any required landing. Frog waits for a jump pose, then integrates at least one step even if already centered. The station has a separate counter keyed to the pilot, support and shake. It can start opening before the vehicle selects the holding pose. The fixed vehicle uses D=$0CC8, DBR=$06, binary M8 X8. $03:93ED copies mapped held and edge words before the active controller indexes actions. Normal returns to $03:94ED leave the accumulator, indexes and arithmetic flags as scratch. The dispatcher then runs recoil and contact work.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle | +$02 | 2 | Raw action offset and step byte. $03:A272 sets the action and clears the step. | `03:94E8`, `03:9F6E` |
| Vehicle | +$05 | 2 | Integer X, distinct from the fraction at +$04. | `03:9F8B`, `03:9FF5`, `03:A082`, `03:A110`, `03:A123` |
| Vehicle | +$0F | 1 | The existing marker sign controls changes of pose. | `03:A064`, `03:A0AD`, `03:A0C6`, `03:A0F5` |
| Vehicle | +$1A | 6 | Horizontal and upward-positive vertical velocity words, gravity and X acceleration bytes. | `03:9FE2`, `03:9FE4`, `03:A00A`, `03:A024`, `03:A0DA`, `03:A0DF`, `03:A0E4` |
| Vehicle | +$2B | 2 | Terrain and external contacts. Their union drives vehicle decisions. | `03:9FA3`, `03:9FA5`, `03:9FBE`, `03:9FC0`, `03:A00E`, `03:A010`, `03:A062` |
| Vehicle | +$33 | 1 | Bit six is right-facing. It also supplies V on word BIT from +$32. | `03:9F93`, `03:9F99`, `03:A0D2`, `03:A118`, `03:A11E` |
| Vehicle | +$3C | 2 | Commanded integer X at $0D04. | `04:D297`, `04:D29D`, `03:9F89`, `03:9FF8`, `03:A085`, `03:A10E`, `03:A126` |
| Vehicle | +$40 | 1 | Recoil substep cleared once at command entry. | `03:9F9B` |
| Vehicle | +$4B | 2 | Model number and flags. Three selects Frog. The adjacent wet bit gates landing effects. | `03:9F9D`, `03:A048` |
| Station | +$05 | 2 | Deck center from the station table. This can differ from the event X. | `03:D79B`, `03:D7D0` |
| Station | +$35 | 1 | Centering countdown separate from vehicle +$03. | `03:D7FC`, `03:D800` |
| Player | $09DD | 2 | Integer player X compared to the old value in $09FA. | `03:D7D3`, `03:D7E1`, `03:D7E4` |
| WRAM | $1E88 | 1 | Shake mask before the camera pass. | `03:D804` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:953C` | `6E 9F` | `03` | `03:9F6E` | `03:94EA` | Approach the target X. |
| `03:953E` | `34 A1` | `03` | `03:A134` | `03:94EA` | Hold pose after centering. |
| `03:9F73` | `87 9F` | `03` | `03:9F87` | `03:9F70` | Orient and choose by model and support. |
| `03:9F75` | `0E A0` | `03` | `03:A00E` | `03:9F70` | Ordinary airborne wait. |
| `03:9F77` | `38 A0` | `03` | `03:A038` | `03:9F70` | Ordinary landing. |
| `03:9F79` | `64 A0` | `03` | `03:A064` | `03:9F70` | Wait before walking. |
| `03:9F7B` | `80 A0` | `03` | `03:A080` | `03:9F70` | Walk or hold. |
| `03:9F7D` | `F3 9F` | `03` | `03:9FF3` | `03:9F70` | Frog airborne approach. |
| `03:9F7F` | `2D A0` | `03` | `03:A02D` | `03:9F70` | Choose landing continuation. |
| `03:9F81` | `AD A0` | `03` | `03:A0AD` | `03:9F70` | Prepare another hop. |
| `03:9F83` | `C6 A0` | `03` | `03:A0C6` | `03:9F70` | Wait for the launch pose. |
| `03:9F85` | `F5 A0` | `03` | `03:A0F5` | `03:9F70` | Wait before holding. |
| `03:D79E` | `4B D2 04` | encoded | `04:D24B` | `03:D79D` | Send integer goal to player or vehicle. |
| `03:9FB7` | `67 A2` | `03` | `03:A267` | `03:9FB6` | Update the pilot selector unless +$3E is nonzero. |
| `03:9FBA` | `67 B9 04` | encoded | `04:B967` | `03:9FB9` | Install the selected vehicle script. |
| `03:9FCD` | `67 A2` | `03` | `03:A267` | `03:9FCC` | Update the pilot selector unless +$3E is nonzero. |
| `03:9FD0` | `67 B9 04` | encoded | `04:B967` | `03:9FCF` | Install the selected vehicle script. |
| `03:9FD4` | `38 A3` | `03` | `03:A338` | `03:9FD3` | Write model-specific walking speed. |
| `03:9FDC` | `B2 A7` | `03` | `03:A7B2` | `03:9FDB` | Sample gravity from wet bit zero. |
| `03:9FED` | `67 A2` | `03` | `03:A267` | `03:9FEC` | Update the pilot selector unless +$3E is nonzero. |
| `03:9FF0` | `67 B9 04` | encoded | `04:B967` | `03:9FEF` | Install the selected vehicle script. |
| `03:A006` | `21 A1` | `03` | `03:A121` | `03:A005` | Repeat the distance test. |
| `03:A027` | `F8 D6 02` | encoded | `02:D6F8` | `03:A026` | Apply acceleration and integrate both axes. |
| `03:A02E` | `21 A1` | `03` | `03:A121` | `03:A02D` | Carry determines whether to repeat the hop. |
| `03:A045` | `A2 D5 04` | encoded | `04:D5A2` | `03:A044` | Arm the stepped camera shake. |
| `03:A04F` | `D9 A6` | `03` | `03:A6D9` | `03:A04E` | Dry landing effects. |
| `03:A054` | `2B 80 01` | encoded | `01:802B` | `03:A053` | CPU command request. |
| `03:A05A` | `67 A2` | `03` | `03:A267` | `03:A059` | Update the pilot selector unless +$3E is nonzero. |
| `03:A05D` | `67 B9 04` | encoded | `04:B967` | `03:A05C` | Install the selected vehicle script. |
| `03:A06D` | `0C A1` | `03` | `03:A10C` | `03:A06C` | Reorient before walking. |
| `03:A072` | `67 A2` | `03` | `03:A267` | `03:A071` | Update the pilot selector unless +$3E is nonzero. |
| `03:A075` | `67 B9 04` | encoded | `04:B967` | `03:A074` | Install the selected vehicle script. |
| `03:A079` | `38 A3` | `03` | `03:A338` | `03:A078` | Write model-specific walking speed. |
| `03:A07C` | `4A B9 04` | encoded | `04:B94A` | `03:A07B` | Advance the current vehicle script. |
| `03:A097` | `67 A2` | `03` | `03:A267` | `03:A096` | Update the pilot selector unless +$3E is nonzero. |
| `03:A09A` | `67 B9 04` | encoded | `04:B967` | `03:A099` | Install the selected vehicle script. |
| `03:A0A0` | `72 A2 03` | encoded | `03:A272` | `03:A09F` | Change action and clear step. |
| `03:A0A4` | `38 A3` | `03` | `03:A338` | `03:A0A3` | Write model-specific walking speed. |
| `03:A0A7` | `F3 D7 02` | encoded | `02:D7F3` | `03:A0A6` | Horizontal integration only. |
| `03:A0AB` | `55 97` | `03` | `03:9755` | `03:A0AA` | Walk marker handling. |
| `03:A0B6` | `0C A1` | `03` | `03:A10C` | `03:A0B5` | Orient at preparation. |
| `03:A0BB` | `67 A2` | `03` | `03:A267` | `03:A0BA` | Update the pilot selector unless +$3E is nonzero. |
| `03:A0BE` | `67 B9 04` | encoded | `04:B967` | `03:A0BD` | Install the selected vehicle script. |
| `03:A0C2` | `4A B9 04` | encoded | `04:B94A` | `03:A0C1` | Advance the current vehicle script. |
| `03:A0CB` | `0C A1` | `03` | `03:A10C` | `03:A0CA` | Orient at launch. |
| `03:A0ED` | `F8 D6 02` | encoded | `02:D6F8` | `03:A0EC` | Apply acceleration and integrate both axes. |
| `03:A0F1` | `4A B9 04` | encoded | `04:B94A` | `03:A0F0` | Advance the current vehicle script. |
| `03:A0FC` | `67 A2` | `03` | `03:A267` | `03:A0FB` | Update the pilot selector unless +$3E is nonzero. |
| `03:A0FF` | `67 B9 04` | encoded | `04:B967` | `03:A0FE` | Install the selected vehicle script. |
| `03:A105` | `72 A2` | `03` | `03:A272` | `03:A104` | Change action and clear step. |
| `03:A108` | `4A B9 04` | encoded | `04:B94A` | `03:A107` | Advance the current vehicle script. |
| `03:D81F` | `A4 DA` | `03` | `03:DAA4` | `03:D81E` | Station return. |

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

### 03:D799

Station request.

```asm
; Source    M   X   Instruction       Interpretation
03:D799   8   8   REP #$20          ; D addresses the station here. Pass its center as a full word.
03:D79B  16   8   LDA $05
03:D79D  16   8   JSL $04D24B       ; The caller has already advanced the station state to two.
```

### 04:D24B

Shared goal router.

```asm
; Source    M   X   Instruction       Interpretation
04:D24B  16   8   PHP               ; Save P and copy the full goal word to low WRAM.
04:D24C  16   8   REP #$20
04:D24E  16   8   STA $0000
04:D251  16   8   SEP #$30
04:D253   8   8   LDA $0A7D
04:D256   8   8   BIT #$10
04:D258   8   8   BNE $04:D287      ; Player mask $10 restores P without a request.
04:D25A   8   8   BIT $0CD3
04:D25D   8   8   BVS $04:D289      ; Memory BIT copies the mounted bit into V.
```

### 04:D25F

On-foot route.

```asm
; Source    M   X   Instruction       Interpretation
04:D25F   8   8   LDA #$E6
04:D261   8   8   STA $0A7B         ; Queue the player action, bypassing the vehicle.
04:D264   8   8   LDA #$80
04:D266   8   8   TRB $0A7D
04:D269   8   8   STA $0A46
04:D26C   8   8   STZ $0A60
04:D26F   8   8   INC $1F1D
04:D272   8   8   STZ $0A08
04:D275   8   8   STZ $0A62
04:D278   8   8   LDA $0000
04:D27B   8   8   STA $0A88         ; Store the same goal in player memory.
04:D27E   8   8   LDA $0001
04:D281   8   8   STA $0A89
04:D284   8   8   INC $1F4F         ; Account for the accepted request.
04:D287   8   8   PLP
```

### 04:D288

Ordinary return.

```asm
; Source    M   X   Instruction       Interpretation
04:D288  16   8   RTL               ; PLP has restored the M16 caller.
```

### 04:D289

Mounted route.

```asm
; Source    M   X   Instruction       Interpretation
04:D289   8   8   INC $0CF8         ; Increment vehicle +$30 modulo 256.
04:D28C   8   8   LDA #$26
04:D28E   8   8   STA $0CCA         ; Replace the current action even when boarding began earlier on this same sweep.
04:D291   8   8   STZ $0CCB         ; Enter at step zero.
04:D294   8   8   LDA $0000
04:D297   8   8   STA $0D04         ; Copy the target to vehicle +$3C.
04:D29A   8   8   LDA $0001
04:D29D   8   8   STA $0D05
04:D2A0   8   8   INC $1F4F         ; Count the accepted command.
04:D2A3   8   8   PLP
```

### 04:D2A4

Mounted return.

```asm
; Source    M   X   Instruction       Interpretation
04:D2A4  16   8   RTL               ; The saved P restores the widths and flags.
```

### 03:9F6E

Substep dispatch.

```asm
; Source    M   X   Instruction       Interpretation
03:9F6E   8   8   LDX $03           ; The even offset selects a program-bank word. D now addresses the vehicle.
03:9F70   8   8   JMP ($9F73,X)
```

### 03:9F87

Initial facing.

```asm
; Source    M   X   Instruction       Interpretation
03:9F87   8   8   REP #$20
03:9F89  16   8   LDA $3C
03:9F8B  16   8   CMP $05           ; N from target minus integer X selects left on a negative result. No overflow correction.
03:9F8D  16   8   SEP #$20
03:9F8F   8   8   BPL $03:9F97
03:9F91   8   8   LDA #$40
03:9F93   8   8   TRB $33           ; Clear the facing bit.
03:9F95   8   8   BRA $03:9F9B
```

### 03:9F97

Model and support.

```asm
; Source    M   X   Instruction       Interpretation
03:9F97   8   8   LDA #$40
03:9F99   8   8   TSB $33           ; Equality also faces right.
03:9F9B   8   8   STZ $40           ; Both facing paths clear the recoil substep.
03:9F9D   8   8   LDA $4B
03:9F9F   8   8   CMP #$03
03:9FA1   8   8   BNE $03:9FBE      ; Models zero through two branch to their own support test.
03:9FA3   8   8   LDA $2B
03:9FA5   8   8   ORA $2C
03:9FA7   8   8   BIT #$04
03:9FA9   8   8   BNE $03:9FB0      ; Either contact byte can supply bit two.
03:9FAB   8   8   LDA #$0A
03:9FAD   8   8   STA $03           ; Airborne Frog selects step $0A without arming a fresh impulse.
03:9FAF   8   8   RTS
```

### 03:9FB0

Supported Frog.

```asm
; Source    M   X   Instruction       Interpretation
03:9FB0   8   8   LDA #$10
03:9FB2   8   8   STA $03           ; Step $10 even if already within the target band.
03:9FB4   8   8   LDA #$03
03:9FB6   8   8   JSR $A267
03:9FB9   8   8   JSL $04B967       ; Install selector three, no immediate script tick.
03:9FBD   8   8   RTS
```

### 03:9FBE

Other supported models.

```asm
; Source    M   X   Instruction       Interpretation
03:9FBE   8   8   LDA $2B
03:9FC0   8   8   ORA $2C
03:9FC2   8   8   BIT #$04
03:9FC4   8   8   BEQ $03:9FD7      ; If unsupported, prepare to drop first.
03:9FC6   8   8   LDA #$08
03:9FC8   8   8   STA $03           ; Step eight will check proximity before each walk movement.
03:9FCA   8   8   LDA #$01
03:9FCC   8   8   JSR $A267
03:9FCF   8   8   JSL $04B967
03:9FD3   8   8   JSR $A338         ; Write signed 304 subpixels, with no movement on this setup.
03:9FD6   8   8   RTS
```

### 03:9FD7

Drop setup falls through.

```asm
; Source    M   X   Instruction       Interpretation
03:9FD7   8   8   INC $03           ; Steps zero to two.
03:9FD9   8   8   INC $03
03:9FDB   8   8   JSR $A7B2         ; Sample gravity. Clear horizontal acceleration and both velocities.
03:9FDE   8   8   STZ $1F
03:9FE0   8   8   REP #$20
03:9FE2  16   8   STZ $1A
03:9FE4  16   8   STZ $1C
03:9FE6  16   8   SEP #$20
03:9FE8   8   8   INC $2F           ; Set motion by increment.
03:9FEA   8   8   LDA #$1A
03:9FEC   8   8   JSR $A267
03:9FEF   8   8   JSL $04B967       ; Selector $1A, followed by an airborne update immediately.
```

### 03:9FF3

Airborne checks, file $019FF3.

```asm
; Source    M   X   Instruction       Interpretation
03:9FF3   8   8   REP #$20          ; Recurring Frog step $0A enters here. Ordinary setup also falls through here.
03:9FF5  16   8   LDA $05
03:9FF7  16   8   SEC
03:9FF8  16   8   SBC $3C
03:9FFA  16   8   BPL $03:A000
03:9FFC  16   8   EOR #$FFFF
03:9FFF  16   8   INC A
03:A000  16   8   CMP #$0002        ; Compare absolute integer separation with two.
03:A003  16   8   SEP #$20
03:A005   8   8   JSR $A121         ; Compute the comparison a second time. The carry consumed next belongs to this helper.
03:A008   8   8   BCS $03:A00E
03:A00A   8   8   STZ $1A           ; Clear horizontal speed if already within one pixel.
03:A00C   8   8   STZ $1B
03:A00E   8   8   LDA $2B           ; Recurring ordinary step two enters here directly.
03:A010   8   8   ORA $2C
03:A012   8   8   BIT #$04
03:A014   8   8   BEQ $03:A01B
03:A016   8   8   INC $03           ; On support select step four or $0C, without moving.
03:A018   8   8   INC $03
03:A01A   8   8   RTS
```

### 03:A01B

Airborne movement.

```asm
; Source    M   X   Instruction       Interpretation
03:A01B   8   8   REP #$20
03:A01D  16   8   LDA #$FA80
03:A020  16   8   CMP $1C           ; Test the sign of -1408 minus the Y speed.
03:A022  16   8   BMI $03:A026
03:A024  16   8   STA $1C           ; Limit normal downward speeds before applying gravity.
03:A026  16   8   JSL $02D6F8       ; Both axes integrate. The call enters with M16.
03:A02A  16   8   SEP #$20
03:A02C   8   8   RTS
```

### 03:A02D

Frog landing choice.

```asm
; Source    M   X   Instruction       Interpretation
03:A02D   8   8   JSR $A121
03:A030   8   8   BCS $03:A038      ; A separation of two or more chooses the common increment path.
03:A032   8   8   LDA #$12
03:A034   8   8   STA $03           ; A closer Frog sets step $12 before landing.
03:A036   8   8   BRA $03:A03C
```

### 03:A038

Landing and first pose advance.

```asm
; Source    M   X   Instruction       Interpretation
03:A038   8   8   INC $03           ; Step four becomes six, or $0C becomes $0E.
03:A03A   8   8   INC $03
03:A03C   8   8   STZ $2F           ; Step $12 joins here without another increment.
03:A03E   8   8   LDX #$02
03:A040   8   8   LDY #$01
03:A042   8   8   LDA #$0A
03:A044   8   8   JSL $04D5A2       ; Vertical shake A=10, X=2, Y=1.
03:A048   8   8   LDA $4C
03:A04A   8   8   BIT #$01
03:A04C   8   8   BNE $03:A051      ; Skip the landing burst when wet.
03:A04E   8   8   JSR $A6D9
03:A051   8   8   LDA #$32
03:A053   8   8   JSL $01802B       ; Command $32.
03:A057   8   8   LDA #$04
03:A059   8   8   JSR $A267
03:A05C   8   8   JSL $04B967       ; Install landing selector four.
03:A060   8   8   LDA #$04
03:A062   8   8   TSB $2B           ; Set terrain support.
03:A064   8   8   LDA $0F           ; Ordinary step six enters here.
03:A066   8   8   BPL $03:A07B
03:A068   8   8   INC $03
03:A06A   8   8   INC $03
03:A06C   8   8   JSR $A10C         ; A negative marker advances to walk and recomputes facing.
03:A06F   8   8   LDA #$01
03:A071   8   8   JSR $A267
03:A074   8   8   JSL $04B967
03:A078   8   8   JSR $A338
03:A07B   8   8   JSL $04B94A       ; The setup pass also advances the landing pose.
03:A07F   8   8   RTS
```

### 03:A080

Walk completion.

```asm
; Source    M   X   Instruction       Interpretation
03:A080   8   8   REP #$20
03:A082  16   8   LDA $05
03:A084  16   8   SEC
03:A085  16   8   SBC $3C           ; Subtract target from integer X.
03:A087  16   8   BPL $03:A08D
03:A089  16   8   EOR #$FFFF
03:A08C  16   8   INC A
03:A08D  16   8   CMP #$0002
03:A090  16   8   SEP #$20
03:A092   8   8   BCS $03:A0A3      ; Take the movement route at absolute separation two or more.
03:A094   8   8   LDA #$00
03:A096   8   8   JSR $A267
03:A099   8   8   JSL $04B967       ; Already close, install selector zero without snapping X or its fraction.
03:A09D   8   8   LDA #$28
03:A09F   8   8   JML $03A272       ; Change to action $28 step zero. The long jump preserves the existing return address.
```

### 03:A0A3

Walk movement.

```asm
; Source    M   X   Instruction       Interpretation
03:A0A3   8   8   JSR $A338         ; Reapply the sign from the facing bit.
03:A0A6   8   8   JSL $02D7F3       ; Integrate 304 subpixels horizontally.
03:A0AA   8   8   JMP $9755         ; Use the ordinary walking script and marker commands.
```

### 03:A0AD

Interrupted approach needs another hop.

```asm
; Source    M   X   Instruction       Interpretation
03:A0AD   8   8   LDA $0F
03:A0AF   8   8   BPL $03:A0C1      ; Keep advancing the landing script until its existing marker is negative.
03:A0B1   8   8   INC $03
03:A0B3   8   8   INC $03
03:A0B5   8   8   JSR $A10C         ; Face the goal again.
03:A0B8   8   8   LDA #$03
03:A0BA   8   8   JSR $A267
03:A0BD   8   8   JSL $04B967       ; Install the jump selector for step $10.
03:A0C1   8   8   JSL $04B94A       ; Advance it on this same visit, explaining the shorter second windup.
03:A0C5   8   8   RTS
```

### 03:A0C6

Launch after a negative marker.

```asm
; Source    M   X   Instruction       Interpretation
03:A0C6   8   8   LDA $0F
03:A0C8   8   8   BPL $03:A0F0      ; A nonnegative marker only advances the script.
03:A0CA   8   8   JSR $A10C         ; Sample the target direction again at the instant of launch.
03:A0CD   8   8   REP #$20
03:A0CF  16   8   LDA #$0130
03:A0D2  16   8   BIT $32           ; Memory BIT in M16 reads V from bit six of +$33.
03:A0D4  16   8   BVS $03:A0DA
03:A0D6  16   8   EOR #$FFFF
03:A0D9  16   8   INC A
03:A0DA  16   8   STA $1A           ; Signed 304 even when integer X already matches.
03:A0DC  16   8   LDA #$0340
03:A0DF  16   8   STA $1C           ; Store 832 upward.
03:A0E1  16   8   LDA #$0040
03:A0E4  16   8   STA $1E           ; Fixed gravity 64 and no horizontal acceleration, regardless of wet status.
03:A0E6  16   8   SEP #$20
03:A0E8   8   8   LDA #$0A
03:A0EA   8   8   STA $03
03:A0EC   8   8   JSL $02D6F8       ; The first integration precedes the first proximity test. Movement starts with 768 upward.
03:A0F0   8   8   JSL $04B94A       ; Advance the launch script once.
03:A0F4   8   8   RTS
```

### 03:A0F5

Final Frog landing.

```asm
; Source    M   X   Instruction       Interpretation
03:A0F5   8   8   LDA $0F
03:A0F7   8   8   BPL $03:A107      ; Only the existing sign ends the pose.
03:A0F9   8   8   LDA #$00
03:A0FB   8   8   JSR $A267
03:A0FE   8   8   JSL $04B967
03:A102   8   8   LDA #$28
03:A104   8   8   JMP $A272         ; Set action $28 and reset its step.
```

### 03:A107

Final pose wait.

```asm
; Source    M   X   Instruction       Interpretation
03:A107   8   8   JSL $04B94A       ; Advance until the sign changes.
03:A10B   8   8   RTS
```

### 03:A10C

Reorient.

```asm
; Source    M   X   Instruction       Interpretation
03:A10C   8   8   REP #$20
03:A10E  16   8   LDA $3C
03:A110  16   8   CMP $05           ; The sign of target minus integer X survives SEP.
03:A112  16   8   SEP #$20
03:A114   8   8   BPL $03:A11C
03:A116   8   8   LDA #$40
03:A118   8   8   TRB $33           ; Face left.
03:A11A   8   8   BRA $03:A120
```

### 03:A11C

Nonnegative target distance.

```asm
; Source    M   X   Instruction       Interpretation
03:A11C   8   8   LDA #$40          ; Face right including equality.
03:A11E   8   8   TSB $33
03:A120   8   8   RTS
```

### 03:A121

Integer target distance.

```asm
; Source    M   X   Instruction       Interpretation
03:A121   8   8   REP #$20
03:A123  16   8   LDA $05
03:A125  16   8   SEC
03:A126  16   8   SBC $3C           ; Ignore both fraction bytes.
03:A128  16   8   BPL $03:A12E
03:A12A  16   8   EOR #$FFFF        ; Take the two’s complement for a negative result.
03:A12D  16   8   INC A
03:A12E  16   8   CMP #$0002        ; Carry clear means a difference of zero or one. The absolute distance remains in B:A.
03:A131  16   8   SEP #$20          ; Restore M8 without disturbing C.
03:A133   8   8   RTS
```

### 03:D7CE

Independent station countdown.

```asm
; Source    M   X   Instruction       Interpretation
03:D7CE   8   8   REP #$20
03:D7D0  16   8   LDA $05
03:D7D2  16   8   SEC
03:D7D3  16   8   SBC $09DD         ; D is the station again. Use current integer pilot X.
03:D7D6  16   8   BPL $03:D7DC
03:D7D8  16   8   EOR #$FFFF
03:D7DB  16   8   INC A
03:D7DC  16   8   CMP #$0002
03:D7DF  16   8   BPL $03:D81C      ; At local distances, skip unless zero or one pixel from the station.
03:D7E1  16   8   LDA $09DD
03:D7E4  16   8   CMP $09FA         ; Also require the same integer as before this sweep.
03:D7E7  16   8   SEP #$20
03:D7E9   8   8   BNE $03:D81C
03:D7EB   8   8   LDA $0CC8
03:D7EE   8   8   BEQ $03:D809
03:D7F0   8   8   BIT $0CD3
03:D7F3   8   8   BVC $03:D809      ; The mounted route tests deck contact.
03:D7F5   8   8   LDA $0CF4         ; Only the external contact byte counts here.
03:D7F8   8   8   BIT #$04
03:D7FA   8   8   BEQ $03:D81C
03:D7FC   8   8   LDA $35
03:D7FE   8   8   BEQ $03:D804
03:D800   8   8   DEC $35           ; Spending the last count does not start opening.
03:D802   8   8   BRA $03:D81C
```

### 03:D804

Station can proceed without vehicle action $28.

```asm
; Source    M   X   Instruction       Interpretation
03:D804   8   8   LDA $1E88         ; Check the current shake mask before the later camera pass decrements it.
03:D807   8   8   BNE $03:D81C
03:D809   8   8   REP #$20
03:D80B  16   8   LDA $1E78
03:D80E  16   8   STA $3D
03:D810  16   8   LDA $1E60
03:D813  16   8   STA $1E78
03:D816  16   8   SEP #$20
03:D818   8   8   INC $02           ; Select station state four. Setup runs on the next dispatch.
03:D81A   8   8   INC $02
03:D81C   8   8   SEP #$20
03:D81E   8   8   JMP $DAA4
```

## Sources

- `docs/parity/native-code/x3/x3-shared-039683.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/parity/native-code/x3/x3-actor-carry-arm.md`
- `docs/parity/native-code/x3/x3-shared-039a5e.md`
- `docs/parity/native-code/x3/x3-shared-03a7bf.md`
- `docs/parity/native-code/x3/x3-service-04d5a2.md`
- `docs/parity/native-code/x3/x3-event-dispatch.md`
- `docs/parity/native-code/x3/x3-shared-03a39e.md`
- `docs/parity/native-code/x3/x3-shared-02d76c.md`
- `XSharp/Engine/Entities/Objects/RideArmorStation.cs`
- `XSharp.Tests/RideArmorStationTests.cs`

## Open questions

- Regression. test_x3_vehicle_station.py station_approach uses the stage 4 foreground and event 62 at $3C:DE5B. The $00:DE3A camera crossing from X=2623 to 2624 at Y=512 creates ID $2F at (2896,624). Recenter directly to (2864,464). The station selects (2992,624) independently. Supply all four ownership bits, a right-facing empty vehicle, a player descriptor and overlapping pilot. Run $00:D957 with the player pass suppressed until boarding, then allow that pass with phase two. Input is supplied as mapped words. Clear $09D3 and $E8 through $ED before each visit. Hardware, unrelated stage content and the camera trip between the two test positions are omitted.
- Lower floor. Start at (2912,607) after 22 boarding visits. Pulse Jump once, then hold Right from visit two on Chimera only. The station sends the mounted command on 35 for Frog and 36 for Chimera. Relabel that visit zero. Both vehicles end admission at (2942.875,584.28515625). The pilot still has Y=585 because the station resolves contact after the pilot copy. Chimera moves by 304 per visit from two through 42, holds on 43 and selects opening on 63. Frog arms its first hop on one. An existing $81 marker with image 18 on nine launches on ten. Contact returns on 34, step $0C begins on 35 and landing begins on 36. The next impulse is on 58. Horizontal motion ends after 41 movements in total, at X=2991.5625 for both models. The final Frog contact on 82 starts the countdown. Action $28 begins on 98 and the station selects opening on 102.
- Controlled deck starts. Supply an overlap directly above the station, admitting on the same pass as pilot handoff. With initial X offsets -32, 0 and +32 from center, Chimera selects station state four on visits 49, 21 and 48. Frog selects it on 102, 46 and 102. A centered Frog advances 304 right on its launch, then has horizontal speed cleared. The remaining station count stays 11 from nine through 33, reaches zero on 44, and waits for the shake to end. The station reads a set mask on 45 before the camera clears it at $00:E374. It proceeds on 46, still in vehicle action $26 step $12. Window setup belongs to the next visit.
- Scope. A separate isolated airborne command supplies support on the third visit and checks the ordinary drop and landing in models zero through two. An isolated wet flag and changed target during Frog windup establish the fixed 64 gravity and resampled facing. Those controls neither reproduce a live underwater station nor establish ordinary airborne admission through the station support gate.
- XSharp. RideArmorStation.Centering calls ChimeraRideArmor.WalkToStation until the integer tolerance is met. The reviewed method uses horizontal WalkSpeed of 304 for Chimera or 64 for Frog after its setup visit. It selects a jump pose for Frog without integrating a vertical arc. Compare the motion from admission onward, including Frog launches at ten and 58 and the centered launch at ten. The native station also pauses its countdown while airborne and checks shake independently of the hold pose. A replay in the engine should compare the admission boundary separately from the centering trajectory.
