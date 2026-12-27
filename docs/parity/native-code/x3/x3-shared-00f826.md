# X3 — Weapon scan bridges for Spinning Blade and charged Tornado Fang

$00:F826 (headerless file offset $007826). ID $0A jumps here and ID $17 selects $00:F867 (file $007867). The indexed jump uses PB=$00 and leaves the short return from the scanner on the stack. These two near entries each add exactly one long call to bank $01. An ordinary scan snapshots position before dispatch. A restricted scan checks activity and submission separately and reaches these same handlers only for negative status. M8/X8 at each bridge, D on a $40-byte weapon slot and DBR=$06 in the probes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Weapon D | +$0A | 1 | ID byte. Both blade subtypes select the same table word. | `00:DBFF`, `00:DC03` |
| Weapon D | +$0E | 1 | TRB masks bit 7 before a real handler call. The positive-status restricted path can instead redraw without calling the bridge. | `00:DBFD` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:F7BC` | `26 F8` | `00` | `00:F826` | `00:DC03` | Spinning Blade near address in the current program bank. |
| `00:F827` | `35 A0 01` | encoded | `01:A035` | `00:F826` | Spinning Blade state dispatcher. |
| `00:F7D6` | `67 F8` | `00` | `00:F867` | `00:DC03` | Charged Tornado Fang near address in the current program bank. |
| `00:F868` | `58 BE 01` | encoded | `01:BE58` | `00:F867` | Charged Tornado Fang state dispatcher. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DBF9

Common dispatch after $00:DBEF saves X/Y, or directly from $00:DBCF without a snapshot. M starts at 16 on the ordinary path shown. The restricted entry has M8 before this width reset.

```asm
; Source    M   X   Instruction       Interpretation
00:DBF9  16   8   SEP #$20          ; Make A a byte. The slot scan has already set byte indexes.
00:DBFB   8   8   LDA #$80
00:DBFD   8   8   TRB $0E           ; Clear only the submitted bit at +$0E.
00:DBFF   8   8   LDA $0A           ; Read the selector, independent of the adjacent subtype.
00:DC01   8   8   ASL A             ; ASL doubles the byte. The reviewed selectors fit without carry.
00:DC02   8   8   TAX
00:DC03   8   8   JMP ($F7A8,X)     ; PB-relative table of near addresses, X=$14 or $2E. JMP pushes nothing.
```

### 00:F826

Both Spinning Blade siblings use the same bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:F826   8   8   JSL $01A035       ; Push PB=$00 and the return word $F829. The bank $01 entry reads the primary state at +$01.
00:F82A   8   8   RTS               ; RTS consumes the earlier scanner return, resuming at $DBAE or $DBD2.
```

### 00:F867

Charged Tornado Fang. This is distinct from the ordinary ID $0E.

```asm
; Source    M   X   Instruction       Interpretation
00:F867   8   8   JSL $01BE58       ; Push PB and $F86A. The bank $01 handler starts in the current slot, with +$22/+$24 left intact on restricted dispatch.
00:F86B   8   8   RTS               ; The long callee returned here. Consume the short return address from the scan.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f7a8-06.md`
- `docs/parity/native-code/x3/x3-shared-01a08f.md`
- `docs/parity/native-code/x3/x3-service-018ca4.md`
- `docs/parity/native-code/x3/x3-tornado-fang.md`
- `docs/parity/native-code/x3/x3-shared-01befe.md`
- `XSharp/Engine/FrameAdmission.cs`
- `XSharp/Engine/Entities/Weapons/X3SpinningBladeWeapon.cs`
- `XSharp/Engine/Entities/Weapons/X3TornadoFangWeapon.cs`

## Open questions

- test_x3_weapon_bridges.py reuses a pair of blades from a real Shot and a charged Fang from the abbreviated stock control. At the first handler S=$01FA with long return $00:F829 or $00:F86A and underlying $DBAD or $DBD1. The full sweep restores $01FF. Holding $1F25=1 on entry to $DB9F permits the first blade to move to X=2477. Its positive-status sibling remains at 2481. A supplied status $81 instead admits both.
- The negative statuses, snapshot sentinels and timing of $1F25 are controls. The normal tests in test_x3_bank01_successors.py cover the original charge and paired motion. These probes do not claim a live freeze during either weapon.
- XSharp. FrameAdmission stores a player-weapon hold independently of the OnThink guards in X3SpinningBladeWeapon and X3TornadoFangWeapon. Neither guard alone expresses the two slot-specific entry paths or the preserved prior position. The synthetic switch between slots has no verified engine counterpart. No managed difference is claimed for this scan.
