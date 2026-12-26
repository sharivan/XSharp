# X3 — Vile pilot bullet companion and pre-movement rush trail

$05:AA37 (headerless file offset $02AA37). At the firing marker of the $61 pilot, a projectile attempt and an independent stationary effect precede command $70. During pursuit $05:AA52 (file $02AA52) instead requests a rising effect on each fourth global clock value, using the position before X integration. Both enter the shared factory from the Blizzard Buffalo review with byte widths. D is the pilot slot in $0D18..$1098 at stride $40, DBR=$06 and arithmetic is binary.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pilot D | +$3B | 1 | One-shot latch independent of shot or effect availability. | `05:A6A7`, `05:A6B1`, `05:A6C9` |
| Pilot D | +$0F | 1 | Bit six admits fire and bit seven allows a restart. | `05:A6AB`, `05:A6AD`, `05:A6BF` |
| Low WRAM | $09CC | 1 | Global clock. The rush test masks two low bits. | `05:AA52`, `05:AA55` |
| Scratch | $0000 | 4 | Two signed pixel offsets for the stationary and rising paths. | `05:AA3C`, `05:AA42`, `05:AA5E`, `05:AA64` |
| Scratch | $0004 | 4 | Two signed speed words. Only the second trail word is nonzero. | `05:AA45`, `05:AA48`, `05:AA67`, `05:AA6D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:A6B4` | `89 AA` | `05` | `05:AA89` | `05:A6B3` | Projectile attempt. |
| `05:A6B7` | `37 AA` | `05` | `05:AA37` | `05:A6B6` | Stationary companion. |
| `05:A6BC` | `2B 80 01` | encoded | `01:802B` | `05:A6BB` | Command after requests. |
| `05:A7DC` | `52 AA` | `05` | `05:AA52` | `05:A7DB` | Rush trail. |
| `05:A7DF` | `F3 D7 02` | encoded | `02:D7F3` | `05:A7DE` | X step. |
| `05:A7E3` | `F7 C0 04` | encoded | `04:C0F7` | `05:A7E2` | Wall check. |
| `05:AA4E` | `8A DF 02` | encoded | `02:DF8A` | `05:AA4D` | Stationary effect factory. |
| `05:AA73` | `8A DF 02` | encoded | `02:DF8A` | `05:AA72` | Rising effect factory. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:A6A7

Firing-marker order.

```asm
; Source    M   X   Instruction       Interpretation
05:A6A7   8   8   LDA $3B
05:A6A9   8   8   BNE $05:A6BF      ; Only the first marker admission with this latch clear attempts the pair.
05:A6AB   8   8   LDA $0F
05:A6AD   8   8   BIT #$40
05:A6AF   8   8   BEQ $05:A6BF
05:A6B1   8   8   INC $3B           ; Consume before trying either pool.
05:A6B3   8   8   JSR $AA89         ; First request, $2B argument four from the $1318 pool. The existing actor review covers this producer.
05:A6B6   8   8   JSR $AA37         ; Second request, independent of shot success.
05:A6B9   8   8   LDA #$70
05:A6BB   8   8   JSL $01802B       ; Command $70 also runs if both pools are full.
05:A6BF   8   8   LDA $0F           ; Test the end marker even if the firing marker was admitted on this pass.
05:A6C1   8   8   BPL $05:A6E1
05:A6C3   8   8   LDA #$07
05:A6C5   8   8   JSL $04B967
05:A6C9   8   8   STZ $3B           ; The new selector and latch reset precede the burst countdown.
05:A6CB   8   8   DEC $3A
```

### 05:A7DB

Rush order.

```asm
; Source    M   X   Instruction       Interpretation
05:A7DB   8   8   JSR $AA52         ; Use the leading coordinates before movement.
05:A7DE   8   8   JSL $02D7F3       ; The four-pixel owner step follows the request.
05:A7E2   8   8   JSL $04C0F7
05:A7E6   8   8   LDA $2B
05:A7E8   8   8   BIT #$03
05:A7EA   8   8   BNE $05:A80C      ; The later wall branch can leave pursuit on the same visit.
```

### 05:AA37

Stationary effect.

```asm
; Source    M   X   Instruction       Interpretation
05:AA37   8   8   REP #$20
05:AA39  16   8   LDA #$0008        ; The factory negates the eight-pixel X displacement when owner bit six is set.
05:AA3C  16   8   STA $0000
05:AA3F  16   8   LDA #$FFF0        ; World Y minus sixteen in either orientation.
05:AA42  16   8   STA $0002
05:AA45  16   8   STZ $0004         ; Zero both speed words.
05:AA48  16   8   STZ $0006
05:AA4B  16   8   SEP #$20
05:AA4D   8   8   JSL $02DF8A       ; Allocate after publishing scratch. On success, install actor $10, phase one, substate $10, assembly $17, selector zero.
05:AA51   8   8   RTS               ; Caller ignores arithmetic flags. The common factory returns M8/X8 and restores owner D.
```

### 05:AA52

Rising effect.

```asm
; Source    M   X   Instruction       Interpretation
05:AA52   8   8   LDA $09CC
05:AA55   8   8   AND #$03
05:AA57   8   8   BNE $05:AA76      ; Return directly on residues one through three, with low A equal to that residue, Z/N clear and C/V unchanged.
05:AA59   8   8   REP #$20
05:AA5B  16   8   LDA #$0018        ; Use X plus 24 when moving left and X minus 24 when moving right.
05:AA5E  16   8   STA $0000
05:AA61  16   8   LDA #$0018        ; Start at Y plus 24.
05:AA64  16   8   STA $0002
05:AA67  16   8   STZ $0004
05:AA6A  16   8   LDA #$00C0        ; The positive vertical speed subtracts 192 subpixels per admitted update.
05:AA6D  16   8   STA $0006
05:AA70  16   8   SEP #$20
05:AA72   8   8   JSL $02DF8A       ; Allocation requires the full two-byte slot header to be zero. Both position fractions survive reuse.
05:AA76   8   8   RTS               ; On refusal A low=1 and X=$18 after truncating $1D18. On success PLD restores D and sets N/Z from the owner address. No register result is consumed.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-61.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-03cde0.md`
- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`
- `XSharp.Bosses.X3/VileMkII.cs`
- `XSharp.Bosses.X3/VileMkIIShot.cs`

## Open questions

- Regression. Cross both pool capacity failures with both facing signs and a repeated firing marker. Check wrapped anchors, retained fractions, clock residues and pre-move sampling. On clean slots both effects integrate for 24 ordinary $00:DB07 passes, then release on pass 25.
- VileMkIIControl.Advance reports the bullet and command and advances Pursue by its velocity. VileMkII forwards the attack to VileMkIIShot.Fire. That path does not expose these additional small-slot requests. VileFlameTrail belongs to the fireball path, so track its capacity separately.
- The 24-pass observation uses visible records with zero initial fractions. The shared factory review covers restricted admission. A pilot encounter recording still needs to establish simultaneous small-pool occupancy.
