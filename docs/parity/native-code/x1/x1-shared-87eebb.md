# X1 — Stage 05 rows 94 through 96, rearming after rejection and after a fall

X1 USA v1.0, $87:EEBB at headerless file offset $03EEBB. Every row can be claimed again on a later horizontal scan. Equality and approach from the right spend the activity word on the first visit. A rider can instead move with the support on its last active visit before the same release. The next scan replaces the integer coordinates and retains the residual fraction.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$07 | 3 | Retained fractional Y and replaced integer Y. | `82:8080` |
| Actor direct page | +$0C | 2 | Address of the placement state byte. | `82:838B` |
| Low WRAM | $0BAD | 2 | Integer player X. | `87:EEB3` |
| Low WRAM | $1E50 | 2 | Camera top. | `82:8082` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:EEBD` | `87 83 82` | encoded | `82:8387` | `87:EEBC` | Rearm after rejection. |
| `87:EE91` | `77 AB 84` | encoded | `84:AB77` | `87:EE90` | Resolve the standing rectangle. |
| `87:EE9E` | `6E 80 82` | encoded | `82:806E` | `87:EE9D` | Check the retention interval. |
| `87:EEA4` | `87 83 82` | encoded | `82:8387` | `87:EEA3` | Rearm after the fall. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD73

Select the vacant slot. These controls leave the first one free.

```asm
; Source    M   X   Instruction       Interpretation
80:DD73   8  16   LDA #$01
80:DD75   8  16   STA ($14)         ; Publish a claim at $7E:FBD8, $7E:FBDD or $7E:FBE2.
80:DD77   8  16   PLB               ; Recover source bank $85.
80:DD78   8  16   LDY #$0001
80:DD7B   8  16   LDA ($18),Y
80:DD7D   8  16   INY
80:DD7E   8  16   STA $0008,X       ; Only the integer bytes are replaced. The fractional Y at +$07 survives.
80:DD81   8  16   LDA ($18),Y
80:DD83   8  16   INY
80:DD84   8  16   STA $0009,X       ; The source heights are 288, 272 and 272.
80:DD87   8  16   LDA ($18),Y
80:DD89   8  16   INY
80:DD8A   8  16   STA $000A,X       ; Controller $10 in family zero.
80:DD8D   8  16   LDA ($18),Y
80:DD8F   8  16   INY
80:DD90   8  16   STA $000B,X       ; Parameter zero on each claim.
80:DD93   8  16   LDA ($18),Y
80:DD95   8  16   INY
80:DD96   8  16   STA $0005,X
80:DD99   8  16   LDA ($18),Y
80:DD9B   8  16   AND #$1F          ; Strip the placement flags.
80:DD9D   8  16   STA $0006,X
80:DDA0   8  16   INC $0000,X       ; The waiting phase has not run yet.
80:DDA3   8  16   REP #$20
80:DDA5  16  16   LDA $14
80:DDA7  16  16   STA $000C,X       ; This link determines which marker to restore.
```

### 87:EEB1

Initial comparison with X, using the integer player position.

```asm
; Source    M   X   Instruction       Interpretation
87:EEB1   8   8   REP #$20
87:EEB3  16   8   LDA $0BAD         ; Standing player at support X, one to the right, or one to the left.
87:EEB6  16   8   SEC
87:EEB7  16   8   SBC $05
87:EEB9  16   8   BCC $87:EEC0      ; Only the last case borrows and enters the normal setup.
87:EEBB  16   8   PLA               ; The actual word pull consumes $EE86. The probe discards the matching local call record.
87:EEBC  16   8   JML $828387       ; The long return still points to the bridge. No rider test on this branch.
```

### 87:EE90

A successful setup reaches the rider check and the outer distance check.

```asm
; Source    M   X   Instruction       Interpretation
87:EE90   8   8   JSL $84AB77       ; Corrections including the final downward carry precede the distance decision.
87:EE94   8   8   REP #$20
87:EE96  16   8   LDA #$DB4A
87:EE99  16   8   STA $20           ; Restore the second rectangle after testing the rider.
87:EE9B  16   8   SEP #$20
87:EE9D   8   8   JSL $82806E       ; The distance check sees the new integer Y.
87:EEA1   8   8   BCC $87:EEA7      ; Carry clear through the 29th gravity step.
87:EEA3   8   8   JML $828387       ; Step 30 follows the same rearm target as rejection, this time with byte A.
```

### 82:807F

After passing the horizontal test, reject Y at 288 or more relative to the camera top.

```asm
; Source    M   X   Instruction       Interpretation
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Independent test heights 115, 99 and 98.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040        ; Bias the signed difference by 64.
82:8089  16   8   CMP #$0160        ; The three terminal differences are 290, 289 and 290.
82:808C  16   8   SEP #$20          ; The caller consumes carry after the width change.
82:808E   8   8   RTL
```

### 82:8387

Restore the marker and clear the selected record.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20          ; Both entry widths select byte A here.
82:8389   8   8   REP #$10
82:838B   8  16   LDX $0C           ; Each support retains a nonzero link.
82:838D   8  16   BEQ $82:8398
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB
82:8394   8  16   STZ $0000,X       ; One byte at the placement link becomes zero.
82:8397   8  16   PLB
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear activation and phase before the following scan.
82:839C  16  16   STZ $02
82:839E  16  16   STZ $0E           ; Keep both position fractions and the placement link.
82:83A0  16  16   SEP #$20
82:83A2   8  16   RTL               ; Return with word indexes.
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f336-10.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `tools/parity/test_x1_eagle_scroll.py`
- `tools/parity/test_x1_stage_admission.py`
- `tools/parity/test_x1_airport_rearm.py`

## Open questions

- A16. Controlled stage 05 camera samples. Build the placement table and run the rightward scanner, then dispatch $1628 through $80:D344. Test each record separately. The placement state, support rectangle, actor snapshot, rider byte, position integrator and rearm stores are real. Player input, terrain, other actors and the outer scheduler are absent.
- With the three starting fractions $DC, zero and zero, step 30 leaves $1C, $40 and $40. On the repeat scan the corresponding heights are 288+$1C/256 and 272+$40/256 twice. Setup clears the old support byte before retesting the new player rectangle.
- Source comparison against XSharp 999a448e642383ac27becbd99b747a622864db12. XSharp.Objects.X1/X1FallingPlatform.cs retires equal or right-side entries and calls RetireForProximity after a distance failure. XSharp/Engine/Entities/CameraEventSpawner.cs reapplies retained slot fractions to X1 camera event actors. XSharp.Tests/X1AirportRoutesTests.cs covers rejection and later rescan. This control also covers rearming after a real fall with the same record available again.
