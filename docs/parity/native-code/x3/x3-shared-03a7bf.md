# X3 — Ride Armor water sample, persistent flood timer and gravity byte

$03:A7BF (headerless file offset $01A7BF). The X3 active pass samples integer Y minus 16 and mirrors the returned carry to +$4C bit zero. Only a wet sample calls $03:A7D9 (file $01A7D9). For models other than Frog the first hit sets an independent persistent bit and subtracts eight HP. Further wet visits consume a countdown even after surfacing and returning. The gravity selector at $03:A7B2 (file $01A7B2) reads only the current wet bit. D=$0CC8 and DBR=$06 throughout. The active path uses binary M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Vehicle $0CC8 | +$08 | 2 | Y in whole pixels before subtracting 16. | `03:A7C5`, `03:A7C8` |
| Vehicle $0CC8 | +$0B | 1 | Bit seven inhibits further water damage once warning begins. | `03:A7DF`, `03:A7E1`, `03:A80D` |
| Vehicle $0CC8 | +$1E | 1 | Gravity byte sampled from the current wet flag at each selector call. | `03:A7B9`, `03:A7BC` |
| Vehicle $0CC8 | +$27 | 1 | Health decremented by eight per admitted hit. | `03:A7FC`, `03:A7FF`, `03:A816` |
| Vehicle $0CC8 | +$32 | 1 | Warning countdown. | `03:A809` |
| Vehicle $0CC8 | +$47 | 1 | Warning interval. | `03:A807` |
| Vehicle $0CC8 | +$4B | 1 | Model three is exempt from the short circuit. | `03:A7D9`, `03:A7DB` |
| Vehicle $0CC8 | +$4C | 1 | Bit zero is current water status. Bit two persists across dry visits. Bit five marks a new damage response. | `03:A7C1`, `03:A7D5`, `03:A7E5`, `03:A7E9`, `03:A81A`, `03:940A` |
| Vehicle $0CC8 | +$4E | 1 | Persistent wet timer, frozen on dry visits, for model three or during overheat. | `03:A7ED`, `03:A7F1`, `03:A7F6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:94E1` | `BF A7` | `03` | `03:A7BF` | `03:94E0` | Wet test. |
| `03:94E6` | `D9 A7` | `03` | `03:A7D9` | `03:94E5` | Flood response. |
| `03:A7CC` | `16 DF 02` | encoded | `02:DF16` | `03:A7CB` | Surface test. |
| `03:A81F` | `78 A6` | `03` | `03:A678` | `03:A81E` | Linked effect. |
| `03:9D2C` | `B2 A7` | `03` | `03:A7B2` | `03:9D2B` | Gravity selector. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B547` | `033547` | `03:A7B9` | 2 | 1 | 1 | 2 | Dry and wet gravity bytes in order. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:94DC

Water work after the charge check and before the action.

```asm
; Source    M   X   Instruction       Interpretation
03:94DC   8   8   LDA $3E
03:94DE   8   8   BNE $03:9510      ; Active destruction bypasses both calls.
03:94E0   8   8   JSR $A7BF
03:94E3   8   8   BCC $03:94E8      ; No water means no timer decrement. A stored flood state does not make this branch wet.
03:94E5   8   8   JSR $A7D9         ; Even a Frog reaches this call when submerged. Its model check is internal.
03:94E8   8   8   LDX $02
```

### 03:A7BF

Compute and publish the current sample.

```asm
; Source    M   X   Instruction       Interpretation
03:A7BF   8   8   LDA #$01
03:A7C1   8   8   TRB $4C           ; Clear flag zero only, leaving the persistent bit two unchanged.
03:A7C3   8   8   REP #$20
03:A7C5  16   8   LDA $08
03:A7C7  16   8   CLC
03:A7C8  16   8   ADC #$FFF0        ; Subtract 16 modulo 65536.
03:A7CB  16   8   JSL $02DF16       ; The existing service requires $1F53 bit zero. Stage 4 uses $03C0. Stage $0B uses $0830 for camera X below $1000, otherwise $0200. The comparison branches on N, including its word wrap behavior.
03:A7CF  16   8   SEP #$20
03:A7D1   8   8   PHP               ; Save the result status after narrowing A.
03:A7D2   8   8   ROL A             ; ROL moves the returned carry into bit zero.
03:A7D3   8   8   AND #$01
03:A7D5   8   8   TSB $4C           ; Set that one bit. A low is zero or one.
03:A7D7   8   8   PLP               ; Restore carry for the caller. N/Z/V reflect the earlier word addition as the comparison helper restores its incoming status before setting carry.
```

### 03:A7D8

Sample return.

```asm
; Source    M   X   Instruction       Interpretation
03:A7D8   8   8   RTS               ; M8/X8 and original indexes survive. B is scratch.
```

### 03:A7D9

Newly flooded.

```asm
; Source    M   X   Instruction       Interpretation
03:A7D9   8   8   LDA $4B
03:A7DB   8   8   CMP #$03
03:A7DD   8   8   BEQ $03:A821      ; Model three bypasses all damage and countdown work.
03:A7DF   8   8   BIT $0B
03:A7E1   8   8   BMI $03:A821      ; Already overheating does the same.
03:A7E3   8   8   LDA #$04
03:A7E5   8   8   BIT $4C
03:A7E7   8   8   BNE $03:A7F1      ; Bit two marks an existing short circuit.
03:A7E9   8   8   TSB $4C
03:A7EB   8   8   LDA #$FF
03:A7ED   8   8   STA $4E           ; Set 255 on the first wet visit and go directly to damage.
03:A7EF   8   8   BRA $03:A7FC
```

### 03:A7F1

Resume the countdown and handle a hit.

```asm
; Source    M   X   Instruction       Interpretation
03:A7F1   8   8   LDA $4E
03:A7F3   8   8   BEQ $03:A821      ; A zero countdown remains exhausted.
03:A7F5   8   8   DEC A
03:A7F6   8   8   STA $4E           ; Only wet, eligible visits decrement.
03:A7F8   8   8   AND #$3F
03:A7FA   8   8   BNE $03:A821      ; Additional hits when the new count is 192, 128, 64 or zero.
03:A7FC   8   8   LDA $27
03:A7FE   8   8   SEC
03:A7FF   8   8   SBC #$08          ; Subtract eight in byte A. With regular 0..32 HP, zero or negative starts a warning.
03:A801   8   8   BEQ $03:A805
03:A803   8   8   BPL $03:A816
03:A805   8   8   LDA #$1E
03:A807   8   8   STA $47           ; Initialize both warning counters to 30 before the ordinary warning pass this same visit.
03:A809   8   8   STA $32
03:A80B   8   8   LDA #$80
03:A80D   8   8   TSB $0B           ; Mark overheating, suppressing future water damage.
03:A80F   8   8   LDA #$04
03:A811   8   8   TSB $1FE1         ; Set bit two of the separate global byte.
03:A814   8   8   LDA #$00
03:A816   8   8   STA $27           ; Write the remainder, saturated at zero for supported health.
03:A818   8   8   LDA #$20
03:A81A   8   8   TSB $4C           ; Set bit five. The earlier ordinary damage handler has already run.
03:A81C   8   8   STZ $3F           ; Zero the signed kick and issue the linked type $2C effect request.
03:A81E   8   8   JSR $A678
03:A821   8   8   RTS               ; Return status is path dependent and unused. D, DBR and byte widths survive.
```

### 03:9408

The fixed record wrapper consumes the response flag.

```asm
; Source    M   X   Instruction       Interpretation
03:9408   8   8   LDA #$20
03:940A   8   8   TRB $4C           ; Clear bit five on the same visit. The ordinary recoil initialization at $949A is not retriggered by this hit alone.
```

### 03:9D27

Reviewed release path.

```asm
; Source    M   X   Instruction       Interpretation
03:9D27  16   8   SEP #$20
03:9D29   8   8   STZ $1F           ; Clear horizontal acceleration separately.
03:9D2B   8   8   JSR $A7B2         ; Install the selected gravity byte.
03:9D2E   8   8   BIT $0B
```

### 03:A7B2

Gravity selection for release, recoil and other motion.

```asm
; Source    M   X   Instruction       Interpretation
03:A7B2   8   8   SEP #$30          ; Force byte widths. A recoil caller can still be in M16.
03:A7B4   8   8   LDA $4C
03:A7B6   8   8   AND #$01
03:A7B8   8   8   TAX
03:A7B9   8   8   LDA $B547,X       ; Read $40 when dry or $20 when wet, in subpixels per update squared.
03:A7BC   8   8   STA $1E
03:A7BE   8   8   RTS               ; A low holds the selected gravity, X=wet bit, N/Z clear, C/V unchanged. High index bytes are lost on narrowing.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-03a25c.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-24.md`
- `docs/parity/native-code/x3/x3-pool-f527-2c.md`
- `tools/parity/native_notes/x3-shared-03a4b7.json`
- `XSharp/Engine/X3Water.cs`
- `XSharp/Engine/Entities/Objects/X3RideArmorMotion.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp.Tests/X3RideArmorMotionTests.cs`

## Open questions

- Regression. Probe stage and camera thresholds on both sides, $1F53 disabled, and each gravity mode. Interrupt a 32-HP sequence with 120 dry calls. Zero-based wet visits 0, 63, 127 and 191 hit, leaving counter 64. Reproduce the first fatal visit through the fixed dispatcher and verify timer 29, linked effect and no recoil.
- X3RideArmorMotion.UpdateWater and its existing test model the same pulse schedule and persistence. X3Water.Surface uses the matching stage thresholds. ChimeraRideArmor.UpdateSubmersion additionally accepts dynamic water or an Underwater fallback, and passes game identity as the surface enable. Compare these conditions to the native $1F53 bit and verify gravity resampling, since VehicleGravity reads the live flag whenever used.
- The fixture isolates the documented stage service. The game-state writer enabling water and the exact correspondence to host terrain materials need a synchronized trace.
