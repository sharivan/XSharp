# X3 — Charged Frost Shield in water, rise, surface timer and inhibited weapon scan

$01:BBB5 (headerless file offset $00BBB5). X3 $01:BB99 takes carry after the arm attachment and selector $0A marker. D points at the weapon slot ($10D8 in the tests), DBR $06 selects descriptors and the bob table. M/X 8/8 at the wet entry. Use x3-shared-01bad9 for the ordinary $16 dispatcher, phase $06 marker wait, common submit, reaction and removal. This note follows phases $08 and $0A. The water response does not pass through the dry scan or its clear of +$30.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon at D | +$02 | 1 | Secondary phase. $06 waits, $08 rises, $0A floats. | `01:BBC7`, `01:BC3A`, `01:BC3C`, `01:BC6A` |
| Weapon at D | +$01 | 1 | Primary mode. Write $0A to start removal after the break. | `01:BC68` |
| Weapon at D | +$08 | 2 | Integer Y. The paired fractional byte remains at +$07. | `01:BE37`, `01:BE43` |
| Weapon at D | +$1A | 2 | Horizontal velocity cleared on installation. | `01:BBB5`, `01:BBB7` |
| Weapon at D | +$1C | 2 | Signed upward velocity in 1/256 pixel units. | `01:BBB9`, `01:BBBB`, `01:BC4A`, `01:BC4E`, `01:BC83`, `01:BC89` |
| Weapon at D | +$1E | 2 | Two signed acceleration bytes for $02:D7C2. Vertical then horizontal. | `01:BBBF`, `01:BBC1` |
| Weapon at D | +$20 | 2 | DBR-relative weapon descriptor. Low then high byte. | `01:BBCB`, `01:BBCF` |
| Weapon at D | +$2C | 1 | Write $80 on every rise test and live float update. | `01:BC31`, `01:BC6F` |
| Weapon at D | +$39 | 1 | Wet form index. Used again by the reaction and debris handlers. | `01:BBC3` |
| Weapon at D | +$3A | 1 | Low byte of the initial word countdown. Only the byte changes on float transition and expiry. | `01:BC40`, `01:BC5F` |
| Low WRAM | $09CC | 2 | Global clock read. The masked result depends on the low byte only. | `01:BC73` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:BBD4` | `67 B9 04` | encoded | `04:B967` | `01:BBD3` | Set the wet pose. |
| `01:BBD8` | `A2 BC 04` | encoded | `04:BCA2` | `01:BBD7` | Advance the pose. |
| `01:BC34` | `34 BE` | `01` | `01:BE34` | `01:BC33` | Check center and upper point. |
| `01:BC43` | `E9 BC` | `01` | `01:BCE9` | `01:BC42` | Submit without surface motion. |
| `01:BC51` | `C2 D7 02` | encoded | `02:D7C2` | `01:BC50` | Signed acceleration and displacement. |
| `01:BC55` | `AE BF 04` | encoded | `04:BFAE` | `01:BC54` | Rise contact with player. |
| `01:BC59` | `30 CA 04` | encoded | `04:CA30` | `01:BC58` | Player status check. |
| `01:BC5D` | `E9 BC` | `01` | `01:BCE9` | `01:BC5C` | Submit after the ascent. |
| `01:BC64` | `9E BD` | `01` | `01:BD9E` | `01:BC63` | Debris requests for either break cause. |
| `01:BC86` | `12 D8 02` | encoded | `02:D812` | `01:BC85` | Integrate vertical motion. |
| `01:BC8E` | `7F C0 04` | encoded | `04:C07F` | `01:BC8D` | Additional check for downward motion. |
| `01:BC92` | `AE BF 04` | encoded | `04:BFAE` | `01:BC91` | Float contact with player. |
| `01:BC96` | `30 CA 04` | encoded | `04:CA30` | `01:BC95` | Player status check. |
| `01:BE3A` | `16 DF 02` | encoded | `02:DF16` | `01:BE39` | Classify center. |
| `01:BE46` | `16 DF 02` | encoded | `02:DF16` | `01:BE45` | Classify center minus 16. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:BAE6` | `033AE6` | `01:BC80` | 4 | 2 | 2 | 8 | Four little-endian bob speeds, indexed by two global clock bits. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:BBB5

Install the wet form on the selector visit. Fall through into $01:BBDB.

```asm
; Source    M   X   Instruction       Interpretation
01:BBB5   8   8   STZ $1A           ; Clear the two 16-bit velocities byte by byte.
01:BBB7   8   8   STZ $1B
01:BBB9   8   8   STZ $1C
01:BBBB   8   8   STZ $1D
01:BBBD   8   8   LDA #$F0          ; The byte $F0 means signed -16 at +$1E. The partner byte at +$1F is zero.
01:BBBF   8   8   STA $1E
01:BBC1   8   8   STZ $1F
01:BBC3   8   8   INC $39           ; Increment the variant byte. The observed allocation starts at zero.
01:BBC5   8   8   LDA #$06          ; State $06 shares $01:BBDF with dry $02. Both advance by two when the previous marker was negative.
01:BBC7   8   8   STA $02
01:BBC9   8   8   LDA #$CE          ; Install $06:BACE with centered half sizes 16 by 24.
01:BBCB   8   8   STA $20
01:BBCD   8   8   LDA #$BA
01:BBCF   8   8   STA $21
01:BBD1   8   8   LDA #$0D          ; Pose $0D. Advance once immediately, then submit through $02:D636.
01:BBD3   8   8   JSL $04B967
01:BBD7   8   8   JSL $04BCA2
```

### 01:BC2F

Phase $08. Distinguish a failed center from the upper sample crossing the surface.

```asm
; Source    M   X   Instruction       Interpretation
01:BC2F   8   8   LDA #$80          ; Set bit 7 by replacement in +$2C, a different byte from the +$30 scan inhibitor.
01:BC31   8   8   STA $2C
01:BC33   8   8   JSR $BE34         ; Two samples at most. Read Z before interpreting C.
01:BC36   8   8   BNE $01:BC63      ; Center dry, water disabled or stage unsupported. Break up before velocity integration.
01:BC38   8   8   BCS $01:BC45      ; Center and upper sample both wet. Rise.
01:BC3A   8   8   INC $02           ; Only the center is wet. Increment twice to $0A.
01:BC3C   8   8   INC $02
01:BC3E   8   8   LDA #$F0
01:BC40   8   8   STA $3A           ; Replace just the low byte. $0168 becomes $01F0. This visit skips bob motion and timer decrement.
01:BC42   8   8   JMP $BCE9         ; Common submit and previous-status test. The Y fraction survives the phase change.
```

### 01:BC45

Rise before the surface transition. A widens while the index registers stay narrow.

```asm
; Source    M   X   Instruction       Interpretation
01:BC45   8   8   REP #$20
01:BC47  16   8   LDA #$0100        ; N from $0100 minus the current vertical word selects the cap. The test includes the wrap at $8000.
01:BC4A  16   8   CMP $1C
01:BC4C  16   8   BPL $01:BC50
01:BC4E  16   8   STA $1C           ; Clamp before the signed acceleration update. $02:D7C2 subtracts $FFF0, so the upward speed can reach $0110.
01:BC50  16   8   JSL $02D7C2       ; Integrate into the fixed-point position. Positive vertical speed decreases Y.
01:BC54  16   8   JSL $04BFAE       ; Resolve contact against X. This is separate from an enemy scanning the weapon list.
01:BC58  16   8   JSL $04CA30       ; Second player check may update $0A04 via the comparator at $04:CC5C.
01:BC5C  16   8   JMP $BCE9         ; $01:BCE9 narrows both widths before submission.
```

### 01:BC5F

Phase $0A. Count down one byte, without checking whether water is still enabled.

```asm
; Source    M   X   Instruction       Interpretation
01:BC5F   8   8   DEC $3A           ; Low byte $01 reaches zero on visit 240. The old high byte is not a second countdown.
01:BC61   8   8   BNE $01:BC6D      ; Ordinary bob visits branch past the common break.
```

### 01:BC63

Shared break on a dry center or a timed-out float.

```asm
; Source    M   X   Instruction       Interpretation
01:BC63   8   8   JSR $BD9E         ; Request the wet variant of the four debris effects at $01:BD9E. No child $21 here.
01:BC66   8   8   LDA #$0A          ; Switch primary mode to $0A. The next visit checks the outstanding count at $0A82.
01:BC68   8   8   STA $01
01:BC6A   8   8   STZ $02           ; Clear the secondary phase. This does not by itself release the weapon slot.
01:BC6C   8   8   RTL
```

### 01:BC6D

Nonzero float timer. Widen both registers for the global bob table.

```asm
; Source    M   X   Instruction       Interpretation
01:BC6D   8   8   LDA #$80          ; Reapply $80 to +$2C for the moving surface form.
01:BC6F   8   8   STA $2C
01:BC71   8   8   REP #$30
01:BC73  16  16   LDA $09CC         ; Read a word but keep only bits 5 and 6 of the low byte.
01:BC76  16  16   LSR A
01:BC77  16  16   LSR A
01:BC78  16  16   LSR A
01:BC79  16  16   LSR A
01:BC7A  16  16   LSR A
01:BC7B  16  16   AND #$0003
01:BC7E  16  16   ASL A             ; Word stride. Byte indices 0, 2, 4 and 6 select 0, -32, 0 and +32 subpixels.
01:BC7F  16  16   TAX
01:BC80  16  16   LDA $BAE6,X
01:BC83  16  16   STA $1C           ; Replace velocity every float visit. No rise acceleration in this branch.
01:BC85  16  16   JSL $02D812       ; Vertical integration only.
01:BC89  16  16   LDA $1C
01:BC8B  16  16   BPL $01:BC91      ; Skip the extra contact call unless the velocity is negative.
01:BC8D  16  16   JSL $04C07F
01:BC91  16  16   JSL $04BFAE       ; Repeat the two player checks used during ascent.
01:BC95  16  16   JSL $04CA30
01:BC99  16  16   BRA $01:BCE9      ; Return to the common submit. No reload of the arm socket.
```

### 01:BE34

Classify a center Y against the same reference as the selector. The top sample uses a 16-pixel offset.

```asm
; Source    M   X   Instruction       Interpretation
01:BE34   8   8   PHP               ; Retain N/V and the original widths on all three exits. C remains caller-dependent when the center fails.
01:BE35   8   8   REP #$20
01:BE37  16   8   LDA $08
01:BE39  16   8   JSL $02DF16       ; $02:DF16 tests $1F53 bit 0. Stage $04 uses 960, $0B uses 2096 below camera X $1000 or 512 otherwise.
01:BE3D  16   8   BCC $01:BE54      ; A failed center leads to Z clear. $02:DF5C checks N from the wrapped 16-bit difference.
01:BE3F  16   8   LDA #$FFF0
01:BE42  16   8   CLC               ; Form (Y - 16) modulo 65536 with carry cleared.
01:BE43  16   8   ADC $08
01:BE45  16   8   JSL $02DF16       ; Classify again. Equality still counts as wet.
01:BE49  16   8   BCS $01:BE50
01:BE4B  16   8   PLP               ; Restore P before setting the surface result.
```

### 01:BE4C

Surface result. Return Z set and C clear.

```asm
; Source    M   X   Instruction       Interpretation
01:BE4C   8   8   SEP #$02          ; A 960..975 center selects this exit in stage $04 with water enabled.
01:BE4E   8   8   CLC
01:BE4F   8   8   RTS
```

### 01:BE50

Both samples are wet. Restore status.

```asm
; Source    M   X   Instruction       Interpretation
01:BE50   8   8   PLP               ; Undo the REP and comparison flags.
```

### 01:BE51

Return Z and C set.

```asm
; Source    M   X   Instruction       Interpretation
01:BE51   8   8   SEP #$03          ; The ascent branch uses this carry.
01:BE53   8   8   RTS
```

### 01:BE54

First sample failed. Restore status.

```asm
; Source    M   X   Instruction       Interpretation
01:BE54   8   8   PLP               ; The upper sample did not run.
```

### 01:BE55

Return Z clear.

```asm
; Source    M   X   Instruction       Interpretation
01:BE55   8   8   REP #$02          ; Deliberately leave incoming C intact. $01:BC36 consumes Z first.
01:BE57   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-01bad9.md`
- `docs/parity/native-code/x3/x3-shared-39b89f.md`
- `docs/parity/native-code/x3/x3-actor-earth-commander.md`
- `docs/parity/native-code/x3/x3-buster-hit.md`
- `docs/parity/x3-frost-shield/README.md`
- `XSharp/Engine/Entities/Weapons/X3FrostShieldWeapon.cs`
- `XSharp/Engine/Players/X3ChargedFrostShieldControl.cs`
- `XSharp.Tests/X3ChargedFrostShieldTests.cs`

## Open questions

- Regression. test_x3_frost_water starts a supplied stage $04 release in the shaft at (2681,966) with a fixed camera (2560,896). t0 is the charge visit. X falls while the arm stays attached. The wet pose starts at t10, phase $08 at t43, and separate ascent at t44. The surface transition at t123 retains Y 975+144/256. The timer expires at t363. Four debris retire in pairs or singly at t433,441,444 before the parent slot clears at t446. This is a controlled CPU schedule without room or camera updates.
- The arm sample decides the form. Starting at Y 960 or 961 gives a t10 center of 959 or 960. The first shield stays dry despite later submersion. Clearing water enable before t123 forces a break. Clearing it after t123 does not interrupt the existing float in the measured interval.
- Enemy contact. $04:CB90 reads +$30 of the candidate weapon. The wet parent retains 1 and $04:CB93 skips it before checking geometry. Body #06 inserted after t44 or t123 retains 5 HP at t47 or t126. Clearing only the weapon inhibitor after the first body pass admits a hit at center separations 10 and 32 but misses at 33. The artificial hit leaves primary 6 and repeatedly reloads the surface timer in the tested near-surface case. No ordinary wet path to that hit is established.
- XSharp X3ChargedFrostShieldControl.CanDamage permits phases 8 and 10. X3FrostShieldWeapon.Sync uses it when assigning damage. Compare those two wet phases separately from the dry projectile interception and the artificial post-hit re-entry. Independent event admission and rendered damage remain unverified.
