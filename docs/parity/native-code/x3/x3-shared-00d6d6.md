# X3 — Pause weapon changes release linked targets before pool cleanup

$00:D6D6 (headerless file offset $0056D6). After committing a new weapon at $00:D65D, the caller still has the opening offset at D+$35. For old offset four, $D6D6 scans the nine weapon slots for ID $1E, moving each linked target to primary X plus $0180. Its companion at $00:D712 (file $005712) handles old offsets zero and $12, releasing targets of weapon ID five. A key difference is the activity test. The first loop reads a word, the second reads one byte. D=$1ED8, DBR=$06, M8/X8 and binary arithmetic. Both scans precede the common pool reset.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Menu D=$1ED8 | +$0A | 1 | Current even cursor, committed before the selective scans. | `00:C651`, `00:D65B`, `00:D694` |
| Menu D=$1ED8 | +$35 | 1 | Opening offset. Zero for base, four for Parasitic Bomb, $12 for Hyper Charge in the standard X3 mapping. | `00:C653`, `00:D6D6`, `00:D712` |
| Menu D=$1ED8 | +$0E | 1 | Cleared once for each matching carrier. | `00:D700` |
| Weapon $10D8 + $40*i | +$00 | 2 | Active and phase. Tested together for a carrier and separately by low byte for a Saber link. | `00:D6E1`, `00:D721`, `04:D4D1` |
| Weapon $10D8 + $40*i | +$0A | 1 | Raw ID $1E or five before the general reset. | `00:D6E6`, `00:D6EC`, `00:D726`, `00:D729` |
| Weapon $10D8 + $40*i | +$38 | 2 | Near pointer to the retained target. | `00:D6F1`, `00:D732` |
| Linked target | +$05 | 2 | Carrier branch writes camera X plus 384. | `00:D6F4`, `00:D6F8`, `00:D6FB` |
| Linked target | +$01 | 1 | Saber branch sets state two before the display flag helper. | `00:D73C`, `00:D745` |
| Linked target | +$30 | 1 | Saber branch clears this latch. | `00:D737` |
| Low WRAM | $09DA | 2 | Selected states $6E/$70/$72 become zero or eight, followed by a zero byte. | `00:D6A4`, `00:D6BA`, `00:D6C1`, `00:D6C4` |
| Low WRAM | $0A36 | 1 | Bit two selects zero instead of eight. | `00:D6B3`, `00:D6B6` |
| Low WRAM | $0A3F | 1 | Weapon limit byte reloaded from the table after cleanup. | `00:D698`, `00:D69B` |
| Low WRAM | $1F37 | 1 | Changed-weapon marker ORed into the close result. | `00:D6C9` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CB65` | `32 D6` | `00` | `00:D632` | `00:CB64` | Equipment commit. |
| `00:D678` | `4A 80 01` | encoded | `01:804A` | `00:D677` | Palette patch. |
| `00:D67C` | `D6 D6` | `00` | `00:D6D6` | `00:D67B` | Carrier scan. |
| `00:D67F` | `12 D7` | `00` | `00:D712` | `00:D67E` | Saber scan. |
| `00:D682` | `C9 D4 04` | encoded | `04:D4C9` | `00:D681` | General reset. |
| `00:D6CF` | `D0 B6 04` | encoded | `04:B6D0` | `00:D6CE` | Common refresh. |
| `00:D746` | `A3 DE 02` | encoded | `02:DEA3` | `00:D745` | Linked actor flags. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B380` | `033380` | `00:D698` | 11 | 1 | 1 | 11 | Even weapon offsets zero through $14 map to eleven byte entries. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C64E

Existing opening snapshot.

```asm
; Source    M   X   Instruction       Interpretation
00:C64E   8   8   LDA $0A0B
00:C651   8   8   STA $0A
00:C653   8   8   STA $35           ; Set the remembered offset independently of the mutable cursor.
```

### 00:CB64

Existing closing call.

```asm
; Source    M   X   Instruction       Interpretation
00:CB64   8   8   JSR $D632         ; The unchanged, reserve and exit branches skip the changed-weapon scans.
```

### 00:D65B

Existing selection commit.

```asm
; Source    M   X   Instruction       Interpretation
00:D65B   8   8   LDA $0A
00:D65D   8   8   STA $0A0B         ; The new weapon is live before the cleanup helpers examine the old one.
00:D660   8   8   CMP #$00
00:D662   8   8   BNE $00:D66A
```

### 00:D66E

Common changed-weapon setup.

```asm
; Source    M   X   Instruction       Interpretation
00:D66E   8   8   LDX #$30
00:D670   8   8   LDA $0A0B
00:D673   8   8   CLC
00:D674   8   8   ADC #$40
00:D676   8   8   TAY
00:D677   8   8   JSL $01804A       ; Apply the palette for the newly committed offset.
00:D67B   8   8   JSR $D6D6         ; Handle a linked carrier.
00:D67E   8   8   JSR $D712         ; Handle a linked Saber wave.
00:D681   8   8   JSL $04D4C9       ; Only now clear all nine weapon headers through the existing reset helper.
00:D685   8   8   STZ $0A2F         ; Clear the additional player bytes $0A2F/$0A30 and $0A66/$0A67/$0A8F.
00:D688   8   8   STZ $0A30
00:D68B   8   8   STZ $0A66
00:D68E   8   8   STZ $0A67
00:D691   8   8   STZ $0A8F
00:D694   8   8   LDA $0A
00:D696   8   8   LSR A             ; Halve the new even cursor.
00:D697   8   8   TAX
00:D698   8   8   LDA $B380,X
00:D69B   8   8   STA $0A3F         ; Reload the indexed weapon limit, also written by the common reset.
00:D69E   8   8   STZ $0A0D
00:D6A1   8   8   STZ $0A3B
00:D6A4   8   8   LDA $09DA
00:D6A7   8   8   CMP #$6E          ; The special reset applies only to $6E, $70 and $72.
00:D6A9   8   8   BEQ $00:D6B3
00:D6AB   8   8   CMP #$70
00:D6AD   8   8   BEQ $00:D6B3
00:D6AF   8   8   CMP #$72
00:D6B1   8   8   BNE $00:D6C7
00:D6B3   8   8   LDA $0A36
00:D6B6   8   8   BIT #$04          ; Test bit two of $0A36.
00:D6B8   8   8   BEQ $00:D6BF
00:D6BA   8   8   STZ $09DA         ; Set the primary player state to zero when that bit is set.
00:D6BD   8   8   BRA $00:D6C4
```

### 00:D6BF

Finish state reset and converge with the unchanged path.

```asm
; Source    M   X   Instruction       Interpretation
00:D6BF   8   8   LDA #$08
00:D6C1   8   8   STA $09DA         ; Otherwise install state eight on these three states.
00:D6C4   8   8   STZ $09DB         ; Both arms reset the next byte.
00:D6C7   8   8   LDA #$40
00:D6C9   8   8   TSB $1F37         ; Set bit six of the result while keeping bit seven and the stage-exit request.
00:D6CC   8   8   REP #$30
00:D6CE  16  16   JSL $04B6D0       ; Common refresh reached even from an unchanged selection, with wide registers.
00:D6D2  16  16   SEP #$30
00:D6D4   8   8   RTS               ; Both widths are byte on return.
```

### 00:D6D6

Old offset $04, linked carrier scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D6D6   8   8   LDA $35
00:D6D8   8   8   CMP #$04          ; Compare the opening weapon, independently of the live selected offset.
00:D6DA   8   8   BNE $00:D711      ; Other values leave after CMP. C, N and Z are the comparison result. V is unchanged.
00:D6DC   8   8   REP #$30
00:D6DE  16  16   LDX #$10D8
00:D6E1  16  16   LDA $0000,X       ; Activity WORD including the adjacent phase. An inactive byte with nonzero phase passes.
00:D6E4  16  16   BEQ $00:D704
00:D6E6  16  16   LDA $000A,X
00:D6E9  16  16   AND #$00FF        ; Only the low ID byte matters.
00:D6EC  16  16   CMP #$001E
00:D6EF  16  16   BNE $00:D704
00:D6F1  16  16   LDY $0038,X       ; Near linked actor pointer from weapon +$38.
00:D6F4  16  16   LDA $1E5D
00:D6F7  16  16   CLC
00:D6F8  16  16   ADC #$0180        ; Add 384 to the integer camera X modulo 65536.
00:D6FB  16  16   STA $0005,Y       ; Write linked +$05 via Y. The link is dereferenced without another local test.
00:D6FE  16  16   SEP #$20
00:D700   8  16   STZ $0E           ; Clear menu +$0E at $1EE6. D has not switched to either the weapon or the linked actor.
00:D702   8  16   REP #$20
00:D704  16  16   TXA
00:D705  16  16   CLC
00:D706  16  16   ADC #$0040
00:D709  16  16   TAX
00:D70A  16  16   CMP #$1318        ; Advance by $40 bytes through slot $12D8 inclusive.
00:D70D  16  16   BCC $00:D6E1
00:D70F  16  16   SEP #$30          ; Narrow X and Y. A=$1318, X=$18, C and Z set, N and V clear.
00:D711   8   8   RTS
```

### 00:D712

Old offset zero or $12, linked Saber wave scan.

```asm
; Source    M   X   Instruction       Interpretation
00:D712   8   8   LDA $35
00:D714   8   8   BEQ $00:D71A      ; Zero bypasses the CMP and enters the scan directly.
00:D716   8   8   CMP #$12
00:D718   8   8   BNE $00:D75C      ; Other nonzero values except $12 exit after the comparison.
00:D71A   8   8   REP #$10
00:D71C   8  16   LDX #$10D8
00:D71F   8  16   SEP #$20          ; Use byte activity even after the word step on later iterations.
00:D721   8  16   LDA $0000,X
00:D724   8  16   BEQ $00:D74D      ; Inactive byte always skips this slot.
00:D726   8  16   LDA $000A,X
00:D729   8  16   CMP #$05
00:D72B   8  16   BEQ $00:D732      ; Only weapon ID five runs the linked-target path.
00:D72D   8  16   BRA $00:D74D      ; Both branches bypass the adjacent STZ.
```

### 00:D72F

Intervening instruction, no caller established.

```asm
; Source    M   X   Instruction       Interpretation
00:D72F   8  16   STZ $0A9C         ; The scans do not clear $0A9C through this site.
```

### 00:D732

Release a linked actor.

```asm
; Source    M   X   Instruction       Interpretation
00:D732   8  16   LDY $0038,X       ; Read a word pointer with Y16.
00:D735   8  16   LDA #$00
00:D737   8  16   STA $0030,Y       ; Zero target +$30.
00:D73A   8  16   LDA #$02
00:D73C   8  16   STA $0001,Y       ; Set target +$01 to two.
00:D73F   8  16   PHX               ; Save slot, target, status and menu D.
00:D740   8  16   PHY
00:D741   8  16   PHP
00:D742   8  16   PHD
00:D743   8  16   PHY
00:D744   8  16   PLD               ; Use the target record as D for $02:DEA3.
00:D745   8  16   JSL $02DEA3       ; The existing flag service uses the indexed resource cache for D below $1318. Otherwise it copies target +$10 to +$11.
00:D749   8  16   PLD               ; Restore the menu direct page before status and indexes.
00:D74A   8  16   PLP
```

### 00:D74B

Next Saber slot.

```asm
; Source    M   X   Instruction       Interpretation
00:D74B   8  16   PLY               ; Recover the full linked pointer and slot.
00:D74C   8  16   PLX
00:D74D   8  16   REP #$20
00:D74F  16  16   TXA
00:D750  16  16   CLC
00:D751  16  16   ADC #$0040
00:D754  16  16   TAX
00:D755  16  16   CMP #$1318        ; Stop before $1318.
00:D758  16  16   BCC $00:D71F
00:D75A  16  16   SEP #$30          ; Same normal scan result as $D6D6. Y retains only the low byte of its last target if there was one.
00:D75C   8   8   RTS
```

### 04:D4C9

Existing cleanup after both selective scans.

```asm
; Source    M   X   Instruction       Interpretation
04:D4C9   8   8   REP #$30
04:D4CB  16  16   STZ $0000
04:D4CE  16  16   LDX #$10D8
04:D4D1  16  16   STZ $0000,X       ; Clear weapon +$00..03 regardless of old ownership.
04:D4D4  16  16   STZ $0002,X
04:D4D7  16  16   STZ $000E,X       ; Clear +$0E and +$0F in each weapon, separately from the menu-byte clear at $D700.
04:D4DA  16  16   TXA
04:D4DB  16  16   CLC
04:D4DC  16  16   ADC #$0040
04:D4DF  16  16   TAX
04:D4E0  16  16   CMP #$1318
04:D4E3  16  16   BCC $04:D4D1
```

## Sources

- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-02ddfe.md`
- `docs/parity/native-code/x3/x3-service-04d4c9.md`
- `docs/parity/native-code/x3/x3-service-04b6d0.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-04.md`
- `docs/parity/native-code/x3/x3-actor-head-gunner.md`
- `docs/parity/native-dispatch/x3.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp/Engine/PlayerWeapons.cs`
- `XSharp/Engine/PlayerWeaponPolicy.cs`
- `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`
- `XSharp/Engine/Entities/Weapons/X3SaberWeapon.cs`

## Open questions

- Regression. Seed all nine slots and the excluded boundary with mixed phases and IDs. Check that $0100 passes the carrier scan and fails the Saber scan, and that the linked X wraps from $FF00 to $0080. Run $D632 through the actual reset for changed, unchanged and reserve cursors. Check both arms of the three-state player reset.
- NativePauseMenu routes an accepted close through TrySelectWeapon. PlayerWeapons cancels the Saber action and may call RemovePreviousPlayerShots depending on the simultaneous-family policy. X3ParasiticBombWeapon.OnDeath detaches and breaks its captive. The native scan moves the linked target before clearing the weapon header. Measure subsequent target retirement, damage and drops before treating these paths as equivalent.
- The tests deliberately include stale phases and inactive bytes. Reachability of such combinations and pointer validity outside normal allocation remain open. The isolated $D72F instruction receives no dynamic credit.
