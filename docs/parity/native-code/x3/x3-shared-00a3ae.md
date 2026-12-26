# X3 — Fresh inventory, eleven descending clears and the final high-byte seed

$00:A3AE (headerless file offset $0023AE). The life-cycle dispatcher reaches the initializer with D zero, DBR=$06, byte A and byte indexes. The helper itself uses only absolute indexed stores. It clears the eleven words from $1FCF down to $1FBB and returns before the caller sets $1FD0 to $40. The immediately observable final word is therefore $4000. The fresh reserve-tank clears precede the call and belong to the caller.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FB7 | 4 | Four tank bytes just below the first cleared word. Only the caller clears them. | `00:99CB`, `00:99CE` |
| Low WRAM | $1FBB | 16 | First eight resource words used by inventory checks. | `00:A3B0`, `00:A3B2`, `00:A3B7` |
| Low WRAM | $1FCB | 2 | Ninth word, the Hyper Charge resource. | `00:A3B2` |
| Low WRAM | $1FCD | 2 | Tenth word. Pause initialization separately clears its two bytes. | `00:A3B2`, `00:C5C7`, `00:C5CA` |
| Low WRAM | $1FCF | 2 | Eleventh word. The first store clears both bytes, then the caller sets only bit 14. | `00:A3B0`, `00:A3B2`, `00:99D8` |
| D zero | +$D0 | 3 | Outer selector and two nested selectors after initialization. | `00:997F`, `00:9987`, `00:99DD`, `00:99DF`, `00:99E1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9991` | `95 99` | `00` | `00:9995` | `00:9989` | First outer dispatch. |
| `00:99D4` | `AE A3` | `00` | `00:A3AE` | `00:99D3` | Clear inventory after the four tank bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A3AE

Clear complete words with a byte index.

```asm
; Source    M   X   Instruction       Interpretation
00:A3AE   8   8   REP #$20          ; Set M16 but leave X8. A and its hidden high byte are never loaded.
00:A3B0  16   8   LDX #$14          ; The immediate is a byte. Offset 20 selects the eleventh word.
00:A3B2  16   8   STZ $1FBB,X       ; Zero both bytes even if no ownership or energy bits are set.
00:A3B5  16   8   DEX
00:A3B6  16   8   DEX
00:A3B7  16   8   BPL $00:A3B2      ; Repeat at offsets 20, 18, …, 0. The last two decrements produce $FF then $FE.
00:A3B9  16   8   SEP #$20          ; Restore byte A without changing the last decrement flags.
00:A3BB   8   8   RTS               ; X=$FE, N set and Z clear. B:A, Y, D, DBR, C and V survive.
```

### 00:997F

Fresh outer dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:997F   8   8   STZ $D0           ; Start at the first outer table entry.
00:9981   8   8   STZ $D1
00:9983   8   8   STZ $D2
00:9985   8   8   STZ $D3
00:9987   8   8   LDX $D0
00:9989   8   8   JSR ($9991,X)     ; Offset zero selects $9995.
```

### 00:9995

Initializer in the original life-cycle review.

```asm
; Source    M   X   Instruction       Interpretation
00:9995   8   8   STZ $1FAE         ; Clear the stage selector first.
00:9998   8   8   STZ $1FAF
00:999B   8   8   STZ $1FB0
00:999E   8   8   STZ $1FB1
00:99A1   8   8   STZ $1FB2
00:99A4   8   8   STZ $1FB3
00:99A7   8   8   STZ $1FD6
00:99AA   8   8   STZ $1FD7
00:99AD   8   8   STZ $1FDA
00:99B0   8   8   LDA #$02
00:99B2   8   8   STA $1FB4         ; Two reserve lives.
00:99B5   8   8   LDA #$10
00:99B7   8   8   STA $1FD2         ; Initial health capacity 16.
00:99BA   8   8   STZ $1FD1
00:99BD   8   8   STZ $1FD3
00:99C0   8   8   STZ $1FB6
00:99C3   8   8   STZ $1FD4
00:99C6   8   8   STZ $1FD7
00:99C9   8   8   REP #$20
00:99CB  16   8   STZ $1FB7         ; First tank pair.
00:99CE  16   8   STZ $1FB9         ; Second tank pair ends at $1FBA, immediately before the new range.
00:99D1  16   8   SEP #$20
00:99D3   8   8   JSR $A3AE         ; Clear all eleven words.
00:99D6   8   8   LDA #$40
00:99D8   8   8   STA $1FD0         ; Replace only the final high byte. The paired low byte was just cleared.
00:99DB   8   8   LDA #$02
00:99DD   8   8   STA $D0           ; Select the active directory for the next dispatch.
00:99DF   8   8   STZ $D1
00:99E1   8   8   STZ $D2
```

### 00:C5C7

Later pause reset from the existing review.

```asm
; Source    M   X   Instruction       Interpretation
00:C5C7   8   8   STZ $1FCD         ; The tenth word at $1FCD has a separate reset. The eleventh word survives this pair.
00:C5CA   8   8   STZ $1FCE
00:C5CD   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-life-cycle.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-46.md`
- `docs/parity/native-code/x3/x3-hyper-charge.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x1/x1-shared-809f01.md`
- `docs/parity/native-code/x2/x2-stage-route.md`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/Demos/BizHawkImport.cs`
- `XSharp/Engine/PlayerWeapons.cs`

## Open questions

- Regression. Check descending word order and both neighboring bytes in isolation. Then start at $00:997F and stop at $00:99E3. Verify the final high byte was written twice, first zero then $40. Continue through the refill test to distinguish the new $4000 from the later $DC00.
- X1 clears nine words from $1F87. X2 also clears eleven, starting one byte below X3 at $1FBA. In XSharp, GameManager holds a dictionary of energy values and RestoreMovieWeapons reads only the eight boss records. An empty weapon dictionary does not encode the final $4000 seed. Establish the eleventh word’s downstream role before assigning a weapon or menu action to it.
