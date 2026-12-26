# X1 — Reset nine inventory words before enabling pause row nine

X1 USA v1.0, $80:9F01 at headerless file offset $001F01. New-session setup clears eighteen bytes, from $1F87 through $1F98 inclusive. The caller then writes $40 only to the final high byte. The immediate post-setup value of the last word is therefore $4000. The first eight high bytes supply the stage-completion mask. The extra high byte admits pause cursor row nine, whose Escape action still checks a separate stage-specific flag.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F83 | 4 | Four reserve bytes. Cleared separately by the session caller. | `80:9511`, `80:9514` |
| Low WRAM | $1F87 | 16 | Eight little-endian energy and ownership records, stride two. High byte bit 6 contributes to progress. | `80:9F05`, `80:C140`, `80:C143`, `80:C95D` |
| Low WRAM | $1F97 | 2 | Additional word. First word cleared in the loop. The caller initializes the high availability bit at $1F98. | `80:9F03`, `80:9F05`, `80:951E`, `80:C7AD`, `80:C7B1` |
| Low WRAM | $1F99 | 1 | Equipment byte immediately above the range. The helper itself preserves it. | `80:9503` |
| Low WRAM | $00D1 | 1 | Outer mode. The caller switches from zero to two. | `80:94D9`, `80:9523` |
| Stage Select D = $1E48 | +$0D | 1 | Progress mask assembled from the first eight high bytes. | `80:C13C`, `80:C14D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:94E3` | `E7 94` | `80` | `80:94E7` | `80:94DB` | New session handler. |
| `80:951A` | `01 9F` | `80` | `80:9F01` | `80:9519` | Clear all nine inventory words. |
| `80:C14B` | `8B 9B` | `86` | `86:9B8B` | `80:C14A` | Stage mask permutation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:94D9

Main task, D zero and M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:94D9   8   8   LDX $D1           ; Read the even route selector. The caller initializes it to zero.
80:94DB   8   8   JSR ($94E3,X)     ; Offset zero selects the initialization handler.
```

### 80:94E7

New session. Absolute low WRAM is visible in the ordinary DBR $86 mirror.

```asm
; Source    M   X   Instruction       Interpretation
80:94E7   8   8   STZ $1F7A         ; Clear stage and route state.
80:94EA   8   8   STZ $1F7B
80:94ED   8   8   STZ $1F7C
80:94F0   8   8   STZ $1F7D
80:94F3   8   8   STZ $1F7E
80:94F6   8   8   STZ $1F7F
80:94F9   8   8   LDA #$02
80:94FB   8   8   STA $1F80         ; Two spare lives.
80:94FE   8   8   LDA #$10
80:9500   8   8   STA $1F9A         ; Set maximum HP to 16.
80:9503   8   8   STZ $1F99         ; Clear the byte immediately after the inventory array separately.
80:9506   8   8   STZ $1F9B
80:9509   8   8   STZ $1F82
80:950C   8   8   STZ $1F9C
80:950F   8   8   REP #$20
80:9511  16   8   STZ $1F83         ; The two word clears below cover reserve bytes $1F83..$1F86.
80:9514  16   8   STZ $1F85
80:9517  16   8   SEP #$20          ; Resume byte A before calling the inventory helper.
80:9519   8   8   JSR $9F01         ; The direct result still has all nine words equal to zero.
80:951C   8   8   LDA #$40
80:951E   8   8   STA $1F98         ; Write only the high byte of the ninth word. Its low byte remains zero.
80:9521   8   8   LDA #$02
80:9523   8   8   STA $D1           ; Select outer mode two for subsequent visits.
80:9525   8   8   STZ $D2
80:9527   8   8   STZ $D3           ; Reset phase $D3.
```

### 80:9F01

Standalone call, independent of D, A, X values and all incoming arithmetic flags. The immediate LDX requires byte index width.

```asm
; Source    M   X   Instruction       Interpretation
80:9F01   8   8   REP #$20          ; Use word stores without changing the index width.
80:9F03  16   8   LDX #$10          ; Start at displacement 16, selecting $1F97..$1F98.
80:9F05  16   8   STZ $1F87,X       ; Clear the low and high bytes of one record. STZ does not change Z.
80:9F08  16   8   DEX
80:9F09  16   8   DEX               ; Second byte decrement determines loop continuation.
80:9F0A  16   8   BPL $80:9F05      ; Offsets 16,14,...,0 are all processed. The final X wraps to $FE.
80:9F0C  16   8   SEP #$20          ; Always return to M8. B:A, Y, D and DBR survive.
80:9F0E   8   8   RTS               ; X = $FE, N set and Z clear from DEX. C/V preserved.
```

### 80:C13C

Later Stage Select with D = $1E48. Only the eight ordinary entries contribute to the progress mask.

```asm
; Source    M   X   Instruction       Interpretation
80:C13C   8   8   STZ $0D
80:C13E   8   8   LDX #$0E          ; The first high byte examined is $1F96.
80:C140   8   8   LDA $1F88,X
80:C143   8   8   AND #$40          ; Require high byte bit 6.
80:C145   8   8   BEQ $80:C14F
80:C147   8   8   TXA
80:C148   8   8   LSR A
80:C149   8   8   TAY
80:C14A   8   8   LDA $9B8B,Y       ; Permute the contribution by weapon index.
80:C14D   8   8   TSB $0D           ; Merge it into the selector's mask.
80:C14F   8   8   DEX
80:C150   8   8   DEX
80:C151   8   8   BPL $80:C140      ; End after reading $1F88. The $1F98 bit is never included.
```

### 80:C7A6

Later pause navigation with D = $1EC8. In this path A is a candidate from five through nine.

```asm
; Source    M   X   Instruction       Interpretation
80:C7A6   8   8   STA $0E
80:C7A8   8   8   STA $0F
80:C7AA   8   8   DEC A
80:C7AB   8   8   ASL A             ; Index by twice candidate minus two.
80:C7AC   8   8   TAX
80:C7AD   8   8   LDA $1F88,X       ; Candidate nine therefore uses $1F98.
80:C7B0   8   8   ASL A
80:C7B1   8   8   ASL A             ; The second shift moves bit 6 into carry. High byte $40 suffices.
80:C7B2   8   8   BCS $80:C807      ; Select the candidate before evaluating any Escape action.
```

### 80:C952

The independent Escape check in x1-pause-open.

```asm
; Source    M   X   Instruction       Interpretation
80:C952   8   8   LDA $1F7A
80:C955   8   8   BEQ $80:C965      ; Reject stage zero.
80:C957   8   8   CMP #$09
80:C959   8   8   BCS $80:C965      ; Reject stages nine and above.
80:C95B   8   8   ASL A
80:C95C   8   8   TAX
80:C95D   8   8   LDA $1F86,X       ; Use the stage-indexed high byte $1F88..$1F96.
80:C960   8   8   AND #$40
80:C962   8   8   BEQ $80:C965      ; The cursor may reach row nine even when this bit is absent.
80:C964   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-life-cycle.md`
- `docs/parity/native-code/x1/x1-pause-open.md`
- `docs/parity/native-code/x1/x1-boss-victory.md`
- `docs/parity/native-code/x1/x1-shared-80c18d.md`
- `docs/parity/native-code/x1/x1-pool-f336-01.md`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/PlayerWeaponOptions.cs`
- `XSharpShared/Engine/Menus/X1PauseMenuController.cs`
- `XSharp.Tests/X1PauseMenuTests.cs`
- `tools/parity/test_x1_shared_services.py`

## Open questions

- Regression case. Surround the 18 bytes with nonzero guards and verify descending two-byte clears with both guards intact. Then execute the caller through $80:9527. Only $1F98 should be nonzero inside the range. Test row nine admission separately from the stage-clear requirement.
- X1PauseMenuController.Update treats cursor rows zero and nine as available independently of its eight WeaponEnergy values. That agrees with normal row-nine admission after setup. GameManager stores a dictionary and PlayerWeaponOptions may grant host-configured inventory once. Compare a clean session with startup grants disabled.
- X2's existing x2-stage-route shows eleven cleared words from $1FBA. The X3 reset at $00:A3AE clears eleven from $1FBB. The role of the extra X1 word outside the observed setup, refill and pause reads needs separate evidence.
