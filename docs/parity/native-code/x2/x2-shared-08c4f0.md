# X2 — Buster request overrides before shot activation

Entry `$08:C4F0` at file offset `$0444F0` in the unheadered image. X2 USA. Both $08:B720 and $08:B7D3 enter $08:C4E9 with D=$09D8, DBR=$06, M8/X16 and X at a candidate weapon slot. The existing prologue saves word X, selects byte indexes and tests +$33. For the base selection only, request 2 submits command 4 and requests 6 or 8 submit 5. All other values use the same table path as nonzero selections. Control returns through $08:C51C with X restored. The command takes place after publishing actor plus one in $1F1E and before the activation veto at +$3D.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player at D | +$59 | 1 | Queued shot code, independent of the selected slot. | `08:C4F0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:C514` | `C4 AF` | `06` | `06:AFC4` | `08:C513` | DBR supplies bank $06 for the command table. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:AFC4` | `032FC4` | `08:C513` | 22 | 1 | 1 | 22 | Two command IDs per even selection, ordinary and request 4. A negative byte suppresses dispatch through this path. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:C4F0

Selection zero and byte indexes after the saved slot. The shared table branch starts at $08:C506.

```asm
; Source    M   X   Instruction       Interpretation
08:C4F0   8   8   LDA $59           ; Fetch the queued shot request.
08:C4F2   8   8   CMP #$02
08:C4F4   8   8   BEQ $08:C502      ; Request 2 has a dedicated command.
08:C4F6   8   8   CMP #$06
08:C4F8   8   8   BEQ $08:C4FE      ; Request 6 joins request 8.
08:C4FA   8   8   CMP #$08
08:C4FC   8   8   BNE $08:C506      ; Every other value, including 4, uses the indexed table.
08:C4FE   8   8   LDA #$05          ; Override the command byte for the two cases.
08:C500   8   8   BRA $08:C518      ; Submit through $08:C518 while the original word X remains stacked.
```

### 08:C502

Request 2 takes this shorter override.

```asm
; Source    M   X   Instruction       Interpretation
08:C502   8   8   LDA #$04          ; Supply command 4.
08:C504   8   8   BRA $08:C518      ; Branch past the table and BMI test.
```

### 08:C513

Reuse one load from x2-pool-f90d-12 to bind the two-byte rows.

```asm
; Source    M   X   Instruction       Interpretation
08:C513   8   8   LDA $AFC4,X       ; Selection is even. The preceding request test adds 1 exactly for code 4.
```

## Sources

- `docs/parity/native-code/x2/x2-weapon-slots.md`
- `docs/parity/native-code/x2/x2-pool-f90d-12.md`
- `docs/parity/native-code/x2/x2-pool-f90d-06.md`
- `XSharp/Engine/Entities/PlayerBusterCharge.cs`
- `XSharp/Engine/Entities/PlayerSpecialWeaponCharge.cs`
- `XSharp.Tests/PlayerBusterChargeTests.cs`
- `tools/parity/test_x2_bank08_charge_switch.py`

## Open questions

- Direct helper controls enter with X=$125A and cover all eleven even selections with requests 0, 2, 4, 6, 8 and synthetic 10. The common table adds one only for request 4. The BMI at $08:C516 skips negative values. The test observes the $00:8549 argument without following device behavior.
- Both admission sites produce actor IDs [0,1,3,29,3] and command IDs [1,4,5,5,5] for base requests [0,2,4,6,8]. With +$3D=1 the command and $1F1E are still present but neither +$35 nor the slot activity byte increments. With +$3D=0 both increment after the command.
- The managed weapon-input routines account for the shot kind and whether it can fire. The native ordering demonstrates why an emitted actor alone cannot validate command timing. The comparison tracks the request and actor separately. No device output, timing on other titles or player reachability of the injected veto is established.
