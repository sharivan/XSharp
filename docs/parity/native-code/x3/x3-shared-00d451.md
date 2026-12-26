# X3 — Pause life digit and the inherited carry from equipment icons

$00:D451 (headerless file offset $005451). The direct life counter enters from $00:CC61 at M8/X8 with D zero, DBR=$06 and decimal mode clear. The first byte addition consumes incoming carry. The only verified caller has already drawn the base weapon and every owned special icon. Their final lower-row additions clear carry for this revision, so the usual low-byte indices equal $56 and $66 plus the displayed lives. Blank-screen port writes precede the exit display.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FB4 | 1 | Displayed count. A noncanonical value wraps without changing this byte. | `00:D460`, `00:D463` |
| I/O mirror | $2115 | 1 | Increment on high byte. | `00:D453` |
| I/O mirror | $2116 | 2 | Explicit top and bottom addresses. | `00:D45B`, `00:D473` |
| I/O mirror | $2118 | 2 | Low index then fixed high attribute, twice. | `00:D465`, `00:D46B`, `00:D47C`, `00:D481` |
| Task stack | S+1 | 1 | Upper result held across a word-width destination write. | `00:D468`, `00:D478` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CC5F` | `EB D1` | `00` | `00:D1EB` | `00:CC5E` | Last icon addition sets the normal carry. |
| `00:CC62` | `51 D4` | `00` | `00:D451` | `00:CC61` | Life pair. |
| `00:CC65` | `3C D2` | `00` | `00:D23C` | `00:CC64` | Exit follows. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CC5E

Call order after the direct bars.

```asm
; Source    M   X   Instruction       Interpretation
00:CC5E   8   8   JSR $D1EB         ; Always draws at least the base icon.
00:CC61   8   8   JSR $D451         ; The JSR does not alter carry.
00:CC64   8   8   JSR $D23C         ; The fixed exit refresh ignores returned A.
```

### 00:D29D

Existing last arithmetic of the icon writer.

```asm
; Source    M   X   Instruction       Interpretation
00:D29D  16   8   LDA $00
00:D29F  16   8   CLC
00:D2A0  16   8   ADC #$000F        ; The saved second word plus fifteen gives a lower-left word with C clear for every reviewed entry.
00:D2A3  16   8   STA $2118
00:D2A6  16   8   INC A             ; INC A affects N/Z only.
00:D2A7  16   8   STA $2118
00:D2AA  16   8   SEP #$20
00:D2AC   8   8   RTS
```

### 00:D237

Existing equipment loop termination.

```asm
; Source    M   X   Instruction       Interpretation
00:D237   8   8   DEX
00:D238   8   8   DEX
00:D239   8   8   BPL $00:D217      ; DEX and BPL retain carry. A final unowned slot only tested BIT and branched, also preserving C.
00:D23B   8   8   RTS
```

### 00:D451

Top and bottom halves of a single digit.

```asm
; Source    M   X   Instruction       Interpretation
00:D451   8   8   LDA #$80
00:D453   8   8   STA $2115         ; VMAIN increments after each high byte.
00:D456   8   8   REP #$20
00:D458  16   8   LDA #$58B5
00:D45B  16   8   STA $2116         ; Set destination word $58B5 in one word store.
00:D45E  16   8   SEP #$20
00:D460   8   8   LDA $1FB4         ; Raw lives byte. No range check or decrement.
00:D463   8   8   ADC #$56          ; No preceding CLC in this routine. Upper index = lives + $56 + incoming carry, modulo 256.
00:D465   8   8   STA $2118
00:D468   8   8   PHA               ; Keep this result as a single stack byte.
00:D469   8   8   LDA #$30
00:D46B   8   8   STA $2119         ; Upper attribute $30.
00:D46E   8   8   REP #$20
00:D470  16   8   LDA #$58D5
00:D473  16   8   STA $2116         ; Lower destination is 32 words later.
00:D476  16   8   SEP #$20
00:D478   8   8   PLA               ; Pull the wrapped upper index.
00:D479   8   8   CLC               ; This time clear carry before adding.
00:D47A   8   8   ADC #$10
00:D47C   8   8   STA $2118         ; Lower index = upper plus sixteen, modulo 256.
00:D47F   8   8   LDA #$30
00:D481   8   8   STA $2119         ; Second attribute is also $30.
00:D484   8   8   RTS               ; B:A=$5830. N/Z clear. C and V describe the lower addition. D, DBR, X, Y and widths unchanged.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00d1eb.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00d415.md`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`

## Open questions

- Regression. Run $CC5E with carry initially set and only the base or one of the ten candidate weapons. All eleven endings supply zero carry to the first life addition. Direct-entry tests use both carries, lives 0..9 and synthetic overflow values.
- NativePauseMenu.GetNativePauseView clamps Player.Lives to 0..9 and X3PauseMenuRaster.Draw writes the same destinations and normal indices. The standalone carry dependency and out-of-range inputs do not establish a visible difference on the ordinary menu route. PPU completion remains untested.
