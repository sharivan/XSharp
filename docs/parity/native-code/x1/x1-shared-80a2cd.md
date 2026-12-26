# X1 — Dedicated 31-record pass and retirement on the first negative marker

X1 USA v1.0, $80:A2CD at headerless file offset $0022CD. The third modal call scans 31 records in ascending order at $1928..$1CE8. It admits any nonzero status-plus-phase word and chooses one local handler for all admitted slots. The preceding $80:A316 producer supplies selectors zero and six. After setup each record advances its pose immediately and on every later visit. Both scripts make 24 submission attempts and release on visit 25, before the terminal image can be submitted here.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pool | $1928 + n × $20 | 32 | 31 direct pages. First and last bases $1928 and $1CE8. D steps to $1D08 without processing it. | `80:A2CF`, `80:A2E0`, `80:A2E4` |
| Each record | +$00 | 2 | Status low and phase high. Both must be zero to skip. | `80:A2D3`, `80:A2D5`, `82:839A` |
| Each record | +$01 | 1 | Initialize only on zero. | `80:A2EC`, `80:A2F0` |
| Each record | +$0A | 1 | Animation selector from the $80:A316 producer. | `80:A2FA` |
| Each record | +$0E | 1 | View byte. Empty on rejection and after release. | `80:A30C`, `82:839E` |
| Each record | +$0F | 1 | A negative marker releases the slot immediately. | `80:A308`, `80:A30A`, `82:839E` |
| Each record | +$11 | 1 | Display attributes. | `80:A2F4` |
| Each record | +$12 | 1 | Queue displacement two. Count $E9 and base $09A0. | `80:A302`, `80:A30C` |
| Each record | +$13 | 1 | Current pose duration. | `80:A304`, `84:8EEE` |
| Each record | +$16 | 1 | Pose group $AD. | `80:A2F8`, `80:A2FC` |
| Group $AD | $AF:E89E | 39 | Selector 0. Twelve unmarked rows of 2, 3 and ten more durations of 2, followed by duration one at $AF:E8C2 with marker $80. Row stride three is duration, marker, image. | `80:A2FC`, `80:A304`, `80:A308` |
| Group $AD | $AF:E90A | 39 | Selector 6. Twelve unmarked rows of 2, 3 and ten more durations of 2, followed by duration one at $AF:E92E with marker $80. Row stride three is duration, marker, image. | `80:A2FC`, `80:A304`, `80:A308` |
| Group $AD at $AF:E88C | +$0000 | 2 | Selector $00. Add the word to the group base for $AF:E89E. Initial duration 2, marker $00 and image $16. | `80:A2FC` |
| Group $AD at $AF:E88C | +$000C | 2 | Selector $06. Add the word to the group base for $AF:E90A. Initial duration 2, marker $00 and image $14. | `80:A2FC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:A055` | `CD A2` | `80` | `80:A2CD` | `80:A054` | Call the companion. |
| `80:A2DA` | `EC A2` | `80` | `80:A2EC` | `80:A2D9` | Local slot handler. |
| `80:A2FD` | `07 8F 84` | encoded | `84:8F07` | `80:A2FC` | Pose selection. |
| `80:A305` | `EA 8E 84` | encoded | `84:8EEA` | `80:A304` | Pose tick. |
| `80:A30D` | `B4 80 82` | encoded | `82:80B4` | `80:A30C` | Try submission. |
| `80:A312` | `98 83 82` | encoded | `82:8398` | `80:A311` | Release fields. |
| `AF:A207` | `8C E8 AF` | encoded | `AF:E88C` | `80:A2FC` | Group $AD. Each selector addresses a relative word from this base. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:A054

One of the five short calls in x1-shared-80891b. The outer dispatcher and its companions are in program bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:A054   8   8   JSR $A2CD         ; Scan immediately after the moving record. The next two fixed records submit later.
```

### 80:A2CD

Standard entry M8/X8, DBR $86. Force word registers before installing the first D. Binary mode.

```asm
; Source    M   X   Instruction       Interpretation
80:A2CD   8   8   REP #$30          ; Widen both registers. No incoming argument or flag selects a path.
80:A2CF  16  16   LDA #$1928
80:A2D2  16  16   TCD               ; D = $1928.
80:A2D3  16  16   LDA $00           ; Test two bytes together.
80:A2D5  16  16   BEQ $80:A2DC      ; Only a zero word is vacant. A zero status with nonzero phase is processed.
80:A2D7  16  16   SEP #$30          ; Return to bytes before local dispatch.
80:A2D9   8   8   JSR $A2EC         ; All occupied slots use this handler, independent of +$0A.
```

### 80:A2DC

The skip path arrives with both registers wide and the processed path arrives narrow. REP normalizes both.

```asm
; Source    M   X   Instruction       Interpretation
80:A2DC   8   8   REP #$30
80:A2DE  16  16   TDC               ; Take the address from D, independent of X or Y clobbered by submission.
80:A2DF  16  16   CLC
80:A2E0  16  16   ADC #$0020        ; Advance 32 bytes.
80:A2E3  16  16   TCD               ; Install D before the bound check.
80:A2E4  16  16   CMP #$1D08        ; Upper bound $1D08 excluded.
80:A2E7  16  16   BCC $80:A2D3
80:A2E9  16  16   SEP #$30          ; Return M8/X8. D and B:A = $1D08, C and Z set, N and V clear. DBR unchanged.
80:A2EB   8   8   RTS               ; The following call installs D = $0EA8. The scan never restores the old D.
```

### 80:A2EC

Local handler, file offset $0022EC. Each admitted record is its own direct page.

```asm
; Source    M   X   Instruction       Interpretation
80:A2EC   8   8   LDA $01
80:A2EE   8   8   BNE $80:A304      ; A nonzero phase suppresses setup only.
80:A2F0   8   8   INC $01           ; Latch initialized state one.
80:A2F2   8   8   LDA #$29
80:A2F4   8   8   STA $11           ; Set display attributes $29.
80:A2F6   8   8   LDA #$AD
80:A2F8   8   8   STA $16           ; Set group $AD.
80:A2FA   8   8   LDA $0A           ; Here +$0A is an animation selector, independent of the ordinary type-one object directory.
80:A2FC   8   8   JSL $848F07       ; Select pose zero or six on the observed producer path.
80:A300   8   8   LDA #$02
80:A302   8   8   STA $12           ; Choose the pointer list at $09A0.
80:A304   8   8   JSL $848EEA       ; Advance immediately, including on initialization. The first count of two is now one.
80:A308   8   8   LDA $0F
80:A30A   8   8   BMI $80:A311      ; Test the new frame marker's sign before submission.
80:A30C   8   8   JSL $8280B4       ; On a nonnegative marker, attempt standard submission. A missed view test only affects +$0E.
80:A310   8   8   RTS
```

### 80:A311

Negative marker path.

```asm
; Source    M   X   Instruction       Interpretation
80:A311   8   8   JSL $828398       ; Clear +$00..03 and +$0E..0F. No pointer submission on this visit.
80:A315   8   8   RTS               ; Positions, selector and script fields survive the partial release.
```

### 82:8398

Partial clear from x1-actor-08. The following vacancy search retests just the first word.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Release status and phase together.
82:839C  16   8   STZ $02           ; Clear two auxiliary bytes.
82:839E  16   8   STZ $0E           ; Clear view and marker, leaving the frame cursor and image intact.
82:83A0  16   8   SEP #$20
82:83A2   8   8   RTL
```

### 84:8EEA

Pose advance in x1-actor-3e.

```asm
; Source    M   X   Instruction       Interpretation
84:8EEA   8   8   PHP
84:8EEB   8   8   PHB
84:8EEC   8   8   SEP #$30
84:8EEE   8   8   DEC $13           ; Spend exactly one tick.
84:8EF0   8   8   BNE $84:8F4F      ; If time remains, retain the existing marker.
84:8EF2   8   8   LDA #$AF
84:8EF4   8   8   PHA
84:8EF5   8   8   PLB               ; Use bank $AF for subsequent rows.
```

## Sources

- `docs/parity/native-code/x1/x1-shared-80891b.md`
- `docs/parity/native-code/x1/x1-actor-08.md`
- `docs/parity/native-code/x1/x1-actor-3e.md`
- `docs/parity/native-code/x1/x1-service-8280b4.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-3d.md`
- `XSharp/Engine/X1SmallEffectSlots.cs`
- `XSharp/Engine/Entities/Effects/X1SmallExplosionEffect.cs`
- `XSharp.Tests/X1ExplosionSlotTests.cs`
- `tools/parity/test_x1_scene_services.py`

## Open questions

- Regression case. For each observed selector, submit on visits one through 24 at a visible position. On visit 25 check the terminal cursor and no new queue entry. Test a hidden record, a high-byte-only occupied slot and an occupied sentinel just outside the scan.
- X1SmallEffectSlots agrees on base, stride and capacity in native mode. X1SmallExplosionEffect.Import requires ID two, subtype five and group eight. Its visibility path can kill an offscreen explosion. The modal records use group $AD and wait for a negative marker even while hidden. Reusing the ordinary explosion lifecycle would shorten them.
- With one accepted spawn every four visits, seven slots can coexist immediately before the oldest one is released. Confirm the live occupancy, scheduler gaps and other producers before assuming that peak always occurs. No common X2 or X3 selector mapping was verified.
