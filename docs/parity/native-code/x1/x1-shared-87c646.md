# X1 — Sky Claw destruction, fragment priority and per-slot admission

X1 USA v1.0, $87:C646 at headerless file offset $03C646. This completes the fragment branch left open in x1-actor-sky-claw. The parent offers two halves and then six chips, stopping on the first occupied-pool failure. Only admitted chips consume parent draws. Each accepted part consumes two more draws in the later $2B child initializer. A full burst therefore accounts for six draws at the parent and sixteen at the children, separated by dispatch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$05 | 2 | Parent integer X. | `87:C6A1` |
| Actor direct page | +$08 | 2 | Parent integer Y. | `87:C6A6` |
| Actor direct page | +$11 | 1 | Body attribute bits. | `87:C667` |
| Actor direct page | +$37 | 2 | Anchor word with low capture bit. | `87:C5E4`, `87:C5E6` |
| Small effect X or D | +$0A | 2 | ID $2B and signed parameter. Parameter later becomes slot parity. | `87:C65B`, `87:C693`, `83:F980`, `83:F9AC` |
| Small effect X or D | +$0C | 2 | Bounce plane disabled. | `87:C6AB`, `83:F9B7` |
| Small effect X or D | +$10 | 1 | Tick parity. | `83:F97C`, `83:F9CE`, `83:F9E4` |
| Small effect X or D | +$11 | 1 | Layer and direction, then low resource bits. | `87:C669`, `87:C685`, `83:F968`, `83:F970` |
| Small effect X or D | +$1A | 4 | Signed 8.8 horizontal and upward speeds. | `83:F994`, `83:F9A1` |
| Small effect X or D | +$1E | 2 | Gravity and horizontal deceleration. | `83:F987` |
| Low WRAM | $0C26 | 1 | Capture bit. | `87:C5EB` |
| Group $80 at $AF:D945 | +$0006 | 2 | Selector $03. Add the word to the group base for $AF:D97E. Initial duration 8, marker $80 and image $0C. | `83:F9B1` |
| Group $80 at $AF:D945 | +$0008 | 2 | Selector $04. Add the word to the group base for $AF:D983. Initial duration 8, marker $80 and image $0D. | `83:F9B1` |
| Group $80 at $AF:D945 | +$000A | 2 | Selector $05. Add the word to the group base for $AF:D988. Initial duration 8, marker $80 and image $0E. | `83:F9B1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `87:C390` | `D9 C5` | `87` | `87:C5D9` | `87:C389` | Destruction phase. |
| `87:C5DE` | `AB A4 84` | encoded | `84:A4AB` | `87:C5DD` | Ordinary destruction service. |
| `87:C5E2` | `46 C6` | `87` | `87:C646` | `87:C5E1` | Run the same fragment packet on both paths. |
| `87:C5EF` | `FE C6 87` | encoded | `87:C6FE` | `87:C5EE` | Retire body. |
| `87:C64C` | `D3 82 82` | encoded | `82:82D3` | `87:C64B` | First free activity/phase word in 31 slots from $1928 through $1CE8. |
| `87:C66D` | `9F C6` | `87` | `87:C69F` | `87:C66C` | Copy positions. |
| `87:C676` | `D3 82 82` | encoded | `82:82D3` | `87:C675` | Same allocator. |
| `87:C689` | `86 90 84` | encoded | `84:9086` | `87:C688` | One draw after slot success. |
| `87:C697` | `9F C6` | `87` | `87:C69F` | `87:C696` | Copy positions. |
| `87:C703` | `98 83 82` | encoded | `82:8398` | `87:C702` | Negative skips the placement pointer. |
| `87:C707` | `87 83 82` | encoded | `82:8387` | `87:C706` | Also clear the byte at the nonzero bank $7E placement pointer. |
| `80:F523` | `45 F9 83` | encoded | `83:F945` | `80:F522` | Each admitted fragment uses this independently. |
| `83:F98A` | `86 90 84` | encoded | `84:9086` | `83:F989` | First draw. |
| `83:F997` | `86 90 84` | encoded | `84:9086` | `83:F996` | Second draw. |
| `83:F9B2` | `07 8F 84` | encoded | `84:8F07` | `83:F9B1` | Start pose and return M8/X16, before motion. |
| `83:F9D1` | `6E 80 82` | encoded | `82:806E` | `83:F9D0` | Test broad bounds before movement. |
| `83:F9D7` | `98 83 82` | encoded | `82:8398` | `83:F9D6` | Release on failure. |
| `83:F9DB` | `74 81 82` | encoded | `82:8174` | `83:F9DA` | Apply gravity before movement. |
| `83:F9DF` | `EA 8E 84` | encoded | `84:8EEA` | `83:F9DE` | Advance sequence. |
| `83:F9F0` | `B4 80 82` | encoded | `82:80B4` | `83:F9EF` | Check presentation bounds and register. |
| `AF:A180` | `45 D9 AF` | encoded | `AF:D945` | `83:F9B1` | Group $80. Each selector addresses a relative word from this base. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:E109` | `036109` | `83:F95A`, `83:F977`, `83:F9AE`, `83:F972` | 3 | 4 | 1 + 1 + 1 + 1 | 12 | Operand `86:E025`, first byte index 228. DBR $86. Only rows $39..$3B, containing resource, group, pose selector and queue offset. |
| `86:E1D5` | `0361D5` | `83:F991` | 8 | 2 | 2 | 16 | DBR $86. Eight signed horizontal words indexed by draw AND $0E. |
| `86:E1E5` | `0361E5` | `83:F99E` | 8 | 2 | 2 | 16 | DBR $86. Eight upward words indexed by the independent second draw AND $0E. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:C387

Sky Claw $49, D at main actor, M8/X8, DBR $86, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
87:C387   8   8   LDX $01
87:C389   8   8   JMP ($C38C,X)     ; Destruction offset four.
```

### 87:C5D9

From x1-actor-sky-claw and x1-shared-87c6b1.

```asm
; Source    M   X   Instruction       Interpretation
87:C5D9   8   8   LDX $02
87:C5DB   8   8   BNE $87:C5E1      ; Skip ordinary explosion on nonzero secondary state.
87:C5DD   8   8   JSL $84A4AB       ; Ordinary destruction service.
87:C5E1   8   8   JSR $C646         ; Run the same fragment packet on both paths.
87:C5E4   8   8   LDA $37
87:C5E6   8   8   LSR A             ; Use the low anchor bit independently of how many fragments fit.
87:C5E7   8   8   BCC $87:C5EE
87:C5E9   8   8   LDA #$01
87:C5EB   8   8   TRB $0C26         ; Clear capture bit on odd anchor.
87:C5EE   8   8   JML $87C6FE       ; Retire body.
```

### 87:C646

Claim both halves first.

```asm
; Source    M   X   Instruction       Interpretation
87:C646   8   8   REP #$10
87:C648   8  16   LDY #$0001        ; Descending indices one and zero.
87:C64B   8  16   JSL $8282D3       ; First free activity/phase word in 31 slots from $1928 through $1CE8.
87:C64F   8  16   BNE $87:C69C      ; Nonzero means full. Skip all remaining fragments.
87:C651   8  16   INC $0000,X
87:C654   8  16   LDA #$2B
87:C656   8  16   STA $000A,X
87:C659   8  16   LDA #$BB
87:C65B   8  16   STA $000B,X       ; Set $2B subtype $BB.
87:C65E   8  16   LDA #$30
87:C660   8  16   CPY #$0000
87:C663   8  16   BEQ $87:C667      ; Second uses $30.
87:C665   8  16   LDA #$70          ; First uses $70.
87:C667   8  16   ORA $11           ; OR with all body bits, so a set body bit six makes both equal.
87:C669   8  16   STA $0011,X
87:C66C   8  16   JSR $C69F         ; Copy positions.
87:C66F   8  16   DEY
87:C670   8  16   BPL $87:C64B      ; Repeat with Y16.
```

### 87:C672

Then up to six chips.

```asm
; Source    M   X   Instruction       Interpretation
87:C672   8  16   LDY #$0005
87:C675   8  16   JSL $8282D3       ; Same allocator.
87:C679   8  16   BNE $87:C69C
87:C67B   8  16   INC $0000,X
87:C67E   8  16   LDA #$2B
87:C680   8  16   STA $000A,X
87:C683   8  16   LDA #$30
87:C685   8  16   STA $0011,X       ; Use $30 independently of body bits.
87:C688   8  16   JSL $849086       ; One draw after slot success.
87:C68C   8  16   AND #$01
87:C68E   8  16   CLC
87:C68F   8  16   ADC #$39
87:C691   8  16   ORA #$80
87:C693   8  16   STA $000B,X       ; Even gives $B9, odd $BA.
87:C696   8  16   JSR $C69F         ; Copy positions.
87:C699   8  16   DEY
87:C69A   8  16   BPL $87:C675      ; Complete packet leaves Y = $FFFF.
87:C69C   8  16   SEP #$10          ; Truncate both indexes.
87:C69E   8   8   RTS               ; M8/X8, N set and C clear on completion. N clear and C set on failure. Z and V clear for both. A and indexes scratch, D and DBR intact.
```

### 87:C69F

Position helper shared by halves and chips.

```asm
; Source    M   X   Instruction       Interpretation
87:C69F   8  16   REP #$20
87:C6A1  16  16   LDA $05
87:C6A3  16  16   STA $0005,X       ; Integer X only.
87:C6A6  16  16   LDA $08
87:C6A8  16  16   STA $0008,X       ; Integer Y only.
87:C6AB  16  16   STZ $000C,X       ; Disable the child bounce plane.
87:C6AE  16  16   SEP #$20
87:C6B0   8  16   RTS
```

### 87:C6FE

Parameter sign test.

```asm
; Source    M   X   Instruction       Interpretation
87:C6FE   8   8   LDA $0B
87:C700   8   8   BPL $87:C706
87:C702   8   8   JML $828398       ; Negative skips the placement pointer.
```

### 87:C706

Nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
87:C706   8   8   JML $828387       ; Also clear the byte at the nonzero bank $7E placement pointer.
```

### 80:F522

Small slot D. Shared $2B relay.

```asm
; Source    M   X   Instruction       Interpretation
80:F522   8   8   JSL $83F945       ; Each admitted fragment uses this independently.
80:F526   8   8   RTS
```

### 83:F945

Child initialization from x1-shared-83baca, now with negative subtypes.

```asm
; Source    M   X   Instruction       Interpretation
83:F945   8   8   LDA $01
83:F947   8   8   BNE $83:F9B5
83:F949   8   8   INC $01
83:F94B   8   8   REP #$30
83:F94D  16  16   LDA $0B
83:F94F  16  16   AND #$007F
83:F952  16  16   ASL A
83:F953  16  16   ASL A
83:F954  16  16   TAY               ; Y = four times low seven bits, $E4, $E8 or $EC.
83:F955  16  16   SEP #$20
83:F957   8  16   LDA #$00
83:F959   8  16   XBA
83:F95A   8  16   LDA $E025,Y       ; Resource index $78.
83:F95D   8  16   TAX
83:F95E   8  16   LDA $7F8200,X
83:F962   8  16   STA $18
83:F964   8  16   LDA $11
83:F966   8  16   AND #$70          ; Keep bits four through six only.
83:F968   8  16   STA $11
83:F96A   8  16   LDA $7F8300,X
83:F96E   8  16   AND #$0F
83:F970   8  16   TSB $11           ; Merge resource low nibble.
83:F972   8  16   LDA $E028,Y       ; Queue offset zero.
83:F975   8  16   STA $12
83:F977   8  16   LDA $E026,Y
83:F97A   8  16   STA $16           ; Pose group $80.
83:F97C   8  16   STZ $10
83:F97E   8  16   REP #$20
83:F980  16  16   BIT $0A           ; Test high bit of subtype in the word at +$0A.
83:F982  16  16   BPL $83:F9A3      ; All three subtypes take the random path.
83:F984  16  16   LDA #$0030
83:F987  16  16   STA $1E           ; Gravity $30, horizontal deceleration zero.
83:F989  16  16   JSL $849086       ; First draw.
83:F98D  16  16   AND #$000E
83:F990  16  16   TAX
83:F991  16  16   LDA $E1D5,X
83:F994  16  16   STA $1A           ; Store signed horizontal speed.
83:F996  16  16   JSL $849086       ; Second draw.
83:F99A  16  16   AND #$000E
83:F99D  16  16   TAX
83:F99E  16  16   LDA $E1E5,X
83:F9A1  16  16   STA $1C           ; Store upward speed.
83:F9A3  16  16   TDC
83:F9A4  16  16   SEC
83:F9A5  16  16   SBC #$1928
83:F9A8  16  16   SEP #$20
83:F9AA   8  16   AND #$20
83:F9AC   8  16   STA $0B           ; Replace subtype with physical slot parity times 32.
83:F9AE   8  16   LDA $E027,Y       ; Selectors three, four and five.
83:F9B1   8  16   JML $848F07       ; Start pose and return M8/X16, before motion.
```

### 83:F9B5

Later child visits with M8/X8 reset by the walker.

```asm
; Source    M   X   Instruction       Interpretation
83:F9B5   8   8   REP #$20
83:F9B7  16   8   LDA $0C
83:F9B9  16   8   BEQ $83:F9CC      ; The parent cleared the bounce plane.
83:F9BB  16   8   CMP $08
83:F9BD  16   8   BCS $83:F9CC
83:F9BF  16   8   STA $08
83:F9C1  16   8   STZ $0C
83:F9C3  16   8   LDA $1C
83:F9C5  16   8   EOR #$FFFF
83:F9C8  16   8   INC A
83:F9C9  16   8   LSR A
83:F9CA  16   8   STA $1C
83:F9CC  16   8   SEP #$20
83:F9CE   8   8   INC $10           ; Increment tick even if about to leave.
83:F9D0   8   8   JSL $82806E       ; Test broad bounds before movement.
83:F9D4   8   8   BCC $83:F9DA
83:F9D6   8   8   JML $828398       ; Release on failure.
```

### 83:F9DA

In range.

```asm
; Source    M   X   Instruction       Interpretation
83:F9DA   8   8   JSL $828174       ; Apply gravity before movement.
83:F9DE   8   8   JSL $848EEA       ; Advance sequence.
83:F9E2   8   8   LDA $10
83:F9E4   8   8   LSR A             ; Tick parity in C.
83:F9E5   8   8   LDX $0B
83:F9E7   8   8   BEQ $83:F9ED
83:F9E9   8   8   BCS $83:F9F3      ; Odd slots skip odd ticks.
83:F9EB   8   8   BRA $83:F9EF      ; Present on even tick.
```

### 83:F9ED

Even slots skip even ticks.

```asm
; Source    M   X   Instruction       Interpretation
83:F9ED   8   8   BCC $83:F9F3
83:F9EF   8   8   JML $8280B4       ; Check presentation bounds and register.
```

### 83:F9F3

Alternating skip.

```asm
; Source    M   X   Instruction       Interpretation
83:F9F3   8   8   RTL               ; Return without presentation.
```

## Sources

- `docs/parity/native-code/x1/x1-actor-sky-claw.md`
- `docs/parity/native-code/x1/x1-shared-87c6b1.md`
- `docs/parity/native-code/x1/x1-shared-83baca.md`
- `XSharpShared/Engine/Enemies/X1/X1SkyClawControl.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SkyClaw.cs`
- `XSharp.Enemies.X1/Enemies/Functional/SkyClawFragment.cs`
- `XSharp.Tests/X1SkyClawControlTests.cs`
- `tools/parity/test_x1_banks07_08.py`

## Open questions

- Regression case. Exercise zero through eight vacancies. With three, expect both halves and one randomized chip, one parent draw and a failed fourth claim. With eight, initialize children separately and verify two later draws each, gravity before movement and opposite tick parity for consecutive slots. With no vacancies, an odd anchor still clears the capture bit.
- SkyClaw.OnBroke uses the same priority and delays velocity draws to X1SkyClawFragmentControl.Advance. The host rounds the origin to integer coordinates and forces opposite half directions. The ROM writes only integer fields, retaining stale fractions, and ORs body bit six into both halves. The usual managed Sync sets the body left. Establish whether a set bit six or stale fractions occur at this site before treating the synthetic differences as visible defects. Host slot count also depends on UseOriginalObjectSlots.
- The tests separate parent and child visits. Measure ordering relative to other RNG callers and the small-pool scan in gameplay. Presentation opportunity does not establish final output. This receipt covers the X1 version only.
