# X1 — Armor recoil after the action, with temporary motion and shared dust

X1 USA v1.0, $83:CBB2 at headerless file offset $01CBB2. Three actor controllers dispatch this recoil after their action. Offset two initializes a signed 8.8 impulse from the health difference without moving. Offset four applies the first deceleration before displacement, advances both coordinates and restores the action velocities. Its floor test gates only the dust request. For one point of damage, four subsequent active visits move X by 192, 128, 64 and 0 subpixels in the hit direction and Y down by 64 on each visit, before any later correction.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$04 | 6 | X and Y, each one fractional byte followed by a whole word. Integration acts on both. | `83:CC13`, `83:CC19` |
| Actor direct page | +$11 | 1 | Presentation flags. The caller preserves low six bits then ORs +$33. | `83:C6C0`, `83:C6C6`, `83:D02C`, `83:E8B6` |
| Actor direct page | +$1A | 2 | Action VX swapped for temporary recoil VX. | `83:CBED`, `83:CBF1`, `83:CC34`, `83:CC38` |
| Actor direct page | +$1C | 2 | Action VY, temporarily zero before gravity. | `83:CBF5`, `83:CBF9`, `83:CC3C` |
| Actor direct page | +$1E | 2 | Unsigned gravity and horizontal acceleration. Temporary $40,$40 then $40,$00. | `83:CBFE`, `83:CC41` |
| Actor direct page | +$27 | 1 | Current health. The impulse uses only bits 0..6. | `83:C670`, `83:CFCD`, `83:E87F`, `83:CBC3` |
| Actor direct page | +$2B | 1 | Floor contact bit 2 for the optional dust pass. | `83:CC02`, `83:CC04` |
| Actor direct page | +$31 | 1 | Budget usage shared by recoil and dash. Reset on arming. | `83:CBC1`, `83:CC08` |
| Actor direct page | +$32 | 1 | Even recoil step, independent of the main action. | `83:C6B8`, `83:D01B`, `83:E8A5`, `83:CBB2`, `83:CBBF`, `83:CC2E` |
| Actor direct page | +$33 | 1 | Mask merged into +$11. Renewed from the hit side each movement visit. | `83:C692`, `83:D000`, `83:CC0D` |
| Actor direct page | +$35 | 1 | Soldier response timer. Six enters the first recoil call as five. | `83:C6B0`, `83:CBA9` |
| Actor direct page | +$36 | 2 | Recoil between calls, temporarily the saved action VX. | `83:CBE6`, `83:CBF3`, `83:CC32`, `83:CC36` |
| Actor direct page | +$38 | 2 | Copy of the action's upward speed. The arming BIT overlaps its high byte. | `83:CBDE`, `83:CBF7`, `83:CC3A` |
| Actor direct page | +$3A | 1 | Saved hit-side flags. Bit 6 produces negative recoil and positive deceleration. | `83:C690`, `83:CFFE`, `83:E88F`, `83:CBDE`, `83:CC0F` |
| Actor direct page | +$3B | 1 | Old low-seven-bit health before possible $30 bias. The subtraction uses all eight bits. | `83:C674`, `83:CFD4`, `83:E886`, `83:CBCA` |
| Actor direct page | +$3C | 1 | Separate passenger and $67 gate. Updated before the dispatcher. | `83:D008`, `83:D021`, `83:E897`, `83:E8AB` |
| Low WRAM | $0000 | 1 | Absolute scratch for the low seven current HP bits during initialization. | `83:CBC7`, `83:CBCD` |
| Low WRAM | $1F1B | 1 | Shared hit-side flags. | `83:C68D`, `83:CFFB`, `83:E88C` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `83:C6BE` | `B2 CB` | `83` | `83:CBB2` | `83:C6BD` | One recoil visit. |
| `83:D024` | `B2 CB` | `83` | `83:CBB2` | `83:D023` | One recoil visit. |
| `83:E8AE` | `B2 CB` | `83` | `83:CBB2` | `83:E8AD` | One recoil visit. |
| `83:C677` | `43 9B 84` | encoded | `84:9B43` | `83:C676` | Weapon scan between health snapshot and response. |
| `83:CFC4` | `43 9B 84` | encoded | `84:9B43` | `83:CFC3` | Weapon scan between health snapshot and response. |
| `83:E876` | `43 9B 84` | encoded | `84:9B43` | `83:E875` | Weapon scan between health snapshot and response. |
| `83:CBB7` | `EA CB` | `83` | `83:CBEA` | `83:CBB4` | Idle. |
| `83:CBB9` | `BD CB` | `83` | `83:CBBD` | `83:CBB4` | Arm. |
| `83:CBBB` | `EB CB` | `83` | `83:CBEB` | `83:CBB4` | Move. |
| `83:C6BB` | `A5 CB` | `83` | `83:CBA5` | `83:C6BA` | Soldier response timer. |
| `83:CC09` | `B3 CD` | `83` | `83:CDB3` | `83:CC08` | Grounded dust gate. |
| `83:CC14` | `95 81 82` | encoded | `82:8195` | `83:CC13` | Add AX and subtract AY. |
| `83:CC1A` | `74 81 82` | encoded | `82:8174` | `83:CC19` | Subtract AX and AY. |
| `83:E86C` | `B4 80 82` | encoded | `82:80B4` | `83:E86B` | Presentation before the scan. |
| `83:E8A0` | `A2 88 80` | encoded | `80:88A2` | `83:E89F` | Positional command. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 83:C670

Armor Soldier after the action. M8, D on the actor. The weapon service normalizes the widths before dispatch.

```asm
; Source    M   X   Instruction       Interpretation
83:C670   8   8   LDA $27
83:C672   8   8   AND #$7F
83:C674   8   8   STA $3B           ; Remember health without its high flag.
83:C676   8   8   JSL $849B43
83:C67A   8   8   BEQ $83:C6BA      ; No hit continues to timer maintenance with the previous recoil step.
83:C67C   8   8   BPL $83:C685      ; Positive response reaches the armor test.
83:C67E   8   8   LDA #$04
83:C680   8   8   STA $01
83:C682   8   8   STZ $02
83:C684   8   8   RTL               ; Negative response goes to defeat and skips recoil.
```

### 83:C685

Hit admission on $2F.

```asm
; Source    M   X   Instruction       Interpretation
83:C685   8   8   LDA #$0E
83:C687   8   8   TRB $11
83:C689   8   8   BIT $10
83:C68B   8   8   BVC $83:C6BA      ; Unoccupied skips arming, but still reaches the dispatcher.
83:C68D   8   8   LDA $1F1B
83:C690   8   8   STA $3A           ; Store the shared hit-side byte for the impulse.
83:C692   8   8   STA $33           ; Also merge it into presentation on this visit.
```

### 83:C6AE

The hit request has completed. A separate timer expires independently of the impulse.

```asm
; Source    M   X   Instruction       Interpretation
83:C6AE   8   8   LDA #$06
83:C6B0   8   8   STA $35           ; Set six before the immediate countdown.
83:C6B2   8   8   LDA #$05
83:C6B4   8   8   STA $28           ; Temporarily use response five.
83:C6B6   8   8   LDA #$02
83:C6B8   8   8   STA $32           ; A fresh eligible hit replaces any existing impulse.
83:C6BA   8   8   JSR $CBA5         ; Maintain the response timer before recoil.
83:C6BD   8   8   JSR $CBB2         ; Run exactly one step in this call.
83:C6C0   8   8   LDA $11
83:C6C2   8   8   AND #$3F
83:C6C4   8   8   ORA $33           ; Merge the mask after recoil has had a chance to replace it.
83:C6C6   8   8   STA $11
```

### 83:CBA5

Adjacent soldier timer. Its RTS leads to $83:C6BD.

```asm
; Source    M   X   Instruction       Interpretation
83:CBA5   8   8   LDA $35
83:CBA7   8   8   BEQ $83:CBB1      ; Skip zero. A new count of six leaves five.
83:CBA9   8   8   DEC $35
83:CBAB   8   8   BNE $83:CBB1      ; Only the transition one to zero changes the response.
83:CBAD   8   8   LDA #$03
83:CBAF   8   8   STA $28           ; Reinstate three.
83:CBB1   8   8   RTS
```

### 83:CFBD

Passenger in x1-actor-scrap. Its negative result keeps the actor in the recoil path.

```asm
; Source    M   X   Instruction       Interpretation
83:CFBD   8   8   LDA $27
83:CFBF   8   8   AND #$7F
83:CFC1   8   8   STA $3B           ; Save the pre-scan low seven health bits.
83:CFC3   8   8   JSL $849B43
83:CFC7   8   8   BEQ $83:D01D      ; Zero continues without arming.
83:CFC9   8   8   BPL $83:CFD6
83:CFCB   8   8   LDA #$30
83:CFCD   8   8   STA $27           ; Negative resets health to $30.
83:CFCF   8   8   LDA $3B
83:CFD1   8   8   CLC
83:CFD2   8   8   ADC #$30
83:CFD4   8   8   STA $3B           ; Bias the saved value by the same $30. The later subtraction recovers the old health even when bit 7 is set here.
```

### 83:CFFB

Passenger response after the optional special branch.

```asm
; Source    M   X   Instruction       Interpretation
83:CFFB   8   8   LDA $1F1B
83:CFFE   8   8   STA $3A           ; Copy hit side to +$3A and +$33.
83:D000   8   8   STA $33
83:D002   8   8   LDA $3C
83:D004   8   8   BNE $83:D00F      ; A live cooldown skips the attachment request but still reaches the recoil arm.
83:D006   8   8   LDA #$05
83:D008   8   8   STA $3C
```

### 83:D019

Passenger timer and recoil.

```asm
; Source    M   X   Instruction       Interpretation
83:D019   8   8   LDA #$02
83:D01B   8   8   STA $32           ; Select offset two independently of attachment success.
83:D01D   8   8   LDA $3C
83:D01F   8   8   BEQ $83:D023
83:D021   8   8   DEC $3C           ; The flash gate decrements on the arming visit.
83:D023   8   8   JSR $CBB2         ; No-hit visits can continue an old recoil.
83:D026   8   8   LDA $11
83:D028   8   8   AND #$3F
83:D02A   8   8   ORA $33           ; Merge the current direction mask.
83:D02C   8   8   STA $11
```

### 83:E86B

Third caller, immediately after actor $67 dispatch at $83:E868 in x1-actor-64.

```asm
; Source    M   X   Instruction       Interpretation
83:E86B   8   8   JSL $8280B4
83:E86F   8   8   LDA $27
83:E871   8   8   AND #$7F
83:E873   8   8   STA $3B           ; Save the same pre-hit value.
83:E875   8   8   JSL $849B43
83:E879   8   8   BEQ $83:E8A7      ; Zero keeps the old recoil step.
83:E87B   8   8   BPL $83:E888
83:E87D   8   8   LDA #$30
83:E87F   8   8   STA $27           ; Negative again resets current health to $30.
83:E881   8   8   LDA $3B
83:E883   8   8   CLC
83:E884   8   8   ADC #$30
83:E886   8   8   STA $3B           ; Bias old health separately.
83:E888   8   8   LDA #$0E
83:E88A   8   8   TRB $11
83:E88C   8   8   LDA $1F1B
83:E88F   8   8   STA $3A           ; Unlike $83:CFFE, this path saves +$3A without also storing +$33 here.
83:E891   8   8   LDA $3C
83:E893   8   8   BNE $83:E899
83:E895   8   8   LDA #$05
83:E897   8   8   STA $3C           ; Set a five-visit gate only if it was zero.
83:E899   8   8   BIT $10
83:E89B   8   8   BVS $83:E8A3      ; Bit 6 bypasses the positional request.
83:E89D   8   8   LDA #$13
83:E89F   8   8   JSL $8088A2
83:E8A3   8   8   LDA #$02
83:E8A5   8   8   STA $32           ; Arm recoil.
83:E8A7   8   8   LDA $3C
83:E8A9   8   8   BEQ $83:E8AD
83:E8AB   8   8   DEC $3C           ; Decrement the gate if nonzero.
83:E8AD   8   8   JSR $CBB2         ; Run this actor's recoil after its action.
83:E8B0   8   8   LDA $11
83:E8B2   8   8   AND #$3F
83:E8B4   8   8   ORA $33           ; Only an active movement step writes +$33 within $CBB2.
83:E8B6   8   8   STA $11
```

### 83:CBB2

Shared M8/X8 entry, D on a $40-byte actor, DBR normally $86. Binary arithmetic. No incoming flag selects a branch.

```asm
; Source    M   X   Instruction       Interpretation
83:CBB2   8   8   LDX $32           ; Read one byte. The caller must supply an even offset 0, 2 or 4.
83:CBB4   8   8   JMP ($CBB7,X)     ; Index program bank $83 directly. No multiplication or bounds check.
```

### 83:CBBD

Offset two initializes the next impulse.

```asm
; Source    M   X   Instruction       Interpretation
83:CBBD   8   8   LDA #$04
83:CBBF   8   8   STA $32           ; Arm movement on the next call.
83:CBC1   8   8   STZ $31           ; Reset the successful dust count also used during dashes.
83:CBC3   8   8   LDA $27
83:CBC5   8   8   AND #$7F
83:CBC7   8   8   STA $0000         ; Store current low-seven-bit HP in absolute scratch.
83:CBCA   8   8   LDA $3B           ; Keep all eight bits of the saved byte.
83:CBCC   8   8   SEC
83:CBCD   8   8   SBC $0000         ; Subtract modulo 256 with fresh carry.
83:CBD0   8   8   REP #$20
83:CBD2  16   8   AND #$00FF        ; Discard the previous high accumulator byte.
83:CBD5  16   8   XBA               ; Move the byte delta into the integer part of a word velocity.
83:CBD6  16   8   CMP #$0800
83:CBD9  16   8   BCC $83:CBDE      ; Deltas 0..7 pass unchanged with C clear.
83:CBDB  16   8   LDA #$0700        ; Use seven for every delta >= 8, including byte underflow.
83:CBDE  16   8   BIT $39           ; Word BIT reads V from +$3A bit 6 and N from bit 7. Z tests the masked word.
83:CBE0  16   8   BVC $83:CBE6      ; Clear bit 6 leaves the positive impulse and BIT flags.
83:CBE2  16   8   EOR #$FFFF
83:CBE5  16   8   INC A             ; Set bit 6 negates the impulse and sets N/Z from the result.
83:CBE6  16   8   STA $36           ; Store the signed 8.8 word. No positional writes.
83:CBE8  16   8   SEP #$20          ; M8 again with the whole impulse still in B:A, X = 2, Y preserved. C still reports the clamp.
```

### 83:CBEA

Offset zero returns here directly. Offset two falls through.

```asm
; Source    M   X   Instruction       Interpretation
83:CBEA   8   8   RTS               ; Idle leaves X zero, Z set, N clear, C/V and A/Y unchanged.
```

### 83:CBEB

Offset four, prepare temporary motion and optional floor dust.

```asm
; Source    M   X   Instruction       Interpretation
83:CBEB   8   8   REP #$30
83:CBED  16  16   LDX $1A
83:CBEF  16  16   LDA $36
83:CBF1  16  16   STA $1A           ; Install recoil in the ordinary horizontal speed field.
83:CBF3  16  16   STX $36           ; Borrow +$36 to save the action's original horizontal speed.
83:CBF5  16  16   LDA $1C
83:CBF7  16  16   STA $38           ; Save the action's vertical speed.
83:CBF9  16  16   STZ $1C           ; Begin with zero upward velocity.
83:CBFB  16  16   LDA #$4040
83:CBFE  16  16   STA $1E           ; Set both acceleration bytes to $40.
83:CC00  16  16   SEP #$30
83:CC02   8   8   LDA $2B
83:CC04   8   8   BIT #$04
83:CC06   8   8   BEQ $83:CC0B      ; Missing floor bit skips only the effect call.
83:CC08   8   8   JSR $CDB3         ; The existing $CDB3 checks two material offsets, budget below four, phase ($0B9C & 3) = 0 and allocation before counting a centered $09.
83:CC0B   8   8   LDA $3A
83:CC0D   8   8   STA $33           ; Copy the whole hit-side byte to the presentation mask.
83:CC0F   8   8   BIT $3A           ; Byte BIT supplies V from direction bit 6.
83:CC11   8   8   BVC $83:CC19
83:CC13   8   8   JSL $828195       ; Set bit 6 adds $40 to negative VX. Apply -$40 to upward speed and move both axes.
83:CC17   8   8   BRA $83:CC1D      ; Both integration paths restore the incoming P.
```

### 83:CC19

Clear direction bit and shared movement exit.

```asm
; Source    M   X   Instruction       Interpretation
83:CC19   8   8   JSL $828174       ; Clear bit 6 subtracts $40 from VX, also moving Y down by $40 subpixels.
83:CC1D   8   8   REP #$20
83:CC1F  16   8   LDA $1A           ; Evaluate the new velocity after displacement.
83:CC21  16   8   BPL $83:CC27
83:CC23  16   8   EOR #$FFFF        ; Take magnitude as a word.
83:CC26  16   8   INC A
83:CC27  16   8   CMP #$0040
83:CC2A  16   8   BCS $83:CC30      ; Equality at $40 keeps step four active. Carry survives to RTS.
83:CC2C  16   8   LDX #$00
83:CC2E  16   8   STX $32           ; Only magnitudes strictly below $40 clear the byte step.
83:CC30  16   8   REP #$10
83:CC32  16  16   LDX $36           ; Restore the original horizontal speed into X.
83:CC34  16  16   LDA $1A
83:CC36  16  16   STA $36           ; Retain the updated recoil in +$36, even on termination.
83:CC38  16  16   STX $1A           ; Restore the action's VX.
83:CC3A  16  16   LDA $38
83:CC3C  16  16   STA $1C           ; Restore the action's VY.
83:CC3E  16  16   LDA #$0040
83:CC41  16  16   STA $1E           ; Write a fixed $0040 to both acceleration fields. Any previous pair is lost.
83:CC43  16  16   SEP #$30          ; M8/X8 with B:A = $0040, X low from saved VX and Y potentially clobbered by dust.
83:CC45   8   8   RTS               ; N/Z clear. C means continue and V reflects +$3A bit 6. The callers reload A.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-armor-soldier.md`
- `docs/parity/native-code/x1/x1-actor-scrap.md`
- `docs/parity/native-code/x1/x1-actor-64.md`
- `docs/parity/native-code/x1/x1-actor-08.md`
- `docs/parity/native-code/x1/x1-airborne-movement.md`
- `docs/parity/x1-intro/README.md`
- `XSharp.Enemies.X1/Enemies/Functional/ArmorSoldier.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorCombat.cs`
- `XSharp.Enemies.X1/Enemies/Functional/IntroArmorEffects.cs`
- `XSharp.Tests/IntroArmorDustTests.cs`
- `tools/parity/test_x1_shared_queue.py`

## Open questions

- Regression case. Arm for one point on either side with nonzero action speeds and nonstandard accelerations. The first visit resets the dust count without moving. Check the next four displacements, step four at magnitude 64, restoration of the two speeds and fixed final acceleration pair. A zero delta, if admitted, still enters step four and takes a signed step away from zero.
- IntroArmorCombat.Hit and ApplyRecoil implement the ordinary bounded-damage trajectory. ArmorSoldier uses a nonzero recoil guard and supplies zero vertical increment when Landed. Native floor contact still executes the downward motion before any later correction. Compare intermediate and resolved Y separately.
- The Intro movie evidence is USA Rev 1. This listing and its bounded tests use USA v1.0. Measure the full frame order, any live zero-delta arms, dust competition and actor $67's first facing update in that revision. The three callers are X1 cases.
