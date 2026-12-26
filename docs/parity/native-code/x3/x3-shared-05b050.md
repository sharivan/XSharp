# X3 — Vile Mk-II wreck bursts, palette-dependent exit and shield clock

$05:B050 (headerless file offset $02B050). The stage $0E armor runs $05:B050 before every wreck wait or completion test. Clock $09CC gates effects every eight ticks and an additional command draw every sixteen. A separate clock $09CB governs the two color channels once the initial 60-visit countdown has elapsed. During the shield wait $05:B075 (file $02B075) instead replaces one display flag from $09CC before the shield timer update. D is the $63 slot, DBR=$06 and both callers enter with M8/X8.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Armor D | +$11 | 1 | Replace bit one on each shield visit, force clear on the final one. | `05:B07D`, `05:B084`, `05:AE60` |
| Armor D | +$39 | 1 | Shield duration or initial wreck delay. Reused across phases. | `05:AE40`, `05:AE54`, `05:AF21`, `05:AF5D` |
| Armor D | +$3B | 1 | Wreck phase two advances to four after both channels complete. | `05:AF2E`, `05:AF6C` |
| Low WRAM | $09CC | 1 | Shared shield bit, effect interval and command interval. | `05:B050`, `05:B075`, `04:D6FE` |
| Low WRAM | $1F57 | 1 | Saved shield receiver. Later repurposed for the two wreck completion bits. | `05:AE66`, `05:AF61`, `05:AF64` |
| Page zero | $0000 | 4 | Two signed biases on the wreck path. The shield helper writes only the low byte. | `05:B05C`, `05:B05F`, `05:B07A` |
| Page zero | $0004 | 4 | Two word masks for random placement. | `05:B065`, `05:B068` |
| Page zero | $0008 | 1 | Zero disables the secondary rejection test. | `05:B06D`, `04:D716` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:AF31` | `F7 DF 02` | encoded | `02:DFF7` | `05:AF30` | Back up the colors. |
| `05:AF57` | `50 B0` | `05` | `05:B050` | `05:AF56` | Wreck request. |
| `05:AF74` | `DC B1 00` | encoded | `00:B1DC` | `05:AF73` | Next transfer. |
| `05:AF78` | `FD E1 02` | encoded | `02:E1FD` | `05:AF77` | Palette channels. |
| `05:B071` | `FB D6 04` | encoded | `04:D6FB` | `05:B070` | Masked random burst. |
| `04:D706` | `35 BE 04` | encoded | `04:BE35` | `04:D705` | Command draw. |
| `04:D710` | `00 80 01` | encoded | `01:8000` | `04:D70F` | CPU command. |
| `04:D71E` | `35 BE 04` | encoded | `04:BE35` | `04:D71D` | X draw. |
| `05:AE37` | `35 BE 04` | encoded | `04:BE35` | `05:AE36` | Duration draw. |
| `05:AE52` | `75 B0` | `05` | `05:B075` | `05:AE51` | Replace shield flag. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B471` | `033471` | `04:D70C` | 2 | 1 | 1 | 2 | Command selection by one random bit. |
| `06:EDF6` | `036DF6` | `05:AE3D` | 4 | 1 | 1 | 4 | Shield durations indexed by the low two bits. |
| `06:EDFA` | `036DFA` | `05:AE42` | 4 | 1 | 1 | 4 | Corresponding pulse indices zero through three. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:AF16

Wreck entry after any floor wait.

```asm
; Source    M   X   Instruction       Interpretation
05:AF16   8   8   LDA #$00
05:AF18   8   8   STA $1F58
05:AF1B   8   8   JSL $04B967
05:AF1F   8   8   LDA #$3C
05:AF21   8   8   STA $39           ; Initialize 60. The following palette preparations run on this entry, outside the timed visits.
05:AF23   8   8   LDA #$80
05:AF25   8   8   TSB $1F5F
05:AF28   8   8   LDA $38
05:AF2A   8   8   TSB $11
05:AF2C   8   8   LDA #$02
05:AF2E   8   8   STA $3B           ; Phase two is the wreck wait.
05:AF30   8   8   JSL $02DFF7       ; Save the current colors. The following two loops replace the targets with $7FFF, as listed in x3-actor-63.
05:AF34   8   8   REP #$30
```

### 05:AF56

Wreck wait.

```asm
; Source    M   X   Instruction       Interpretation
05:AF56   8   8   JSR $B050         ; Run the periodic request even on the final transfer visit.
05:AF59   8   8   LDA $39
05:AF5B   8   8   BEQ $05:AF61
05:AF5D   8   8   DEC $39           ; One to zero still takes the update tail. The next visit first checks completion.
05:AF5F   8   8   BRA $05:AF7B
```

### 05:AF61

Sample completion before allowing another color update.

```asm
; Source    M   X   Instruction       Interpretation
05:AF61   8   8   LDA $1F57
05:AF64   8   8   AND #$03
05:AF66   8   8   CMP #$03          ; Require both low bits. The channel helper can complete them only after this test.
05:AF68   8   8   BNE $05:AF77
05:AF6A   8   8   LDA #$04
05:AF6C   8   8   STA $3B           ; Publish phase four before the transfer.
05:AF6E   8   8   LDA #$08
05:AF70   8   8   STA $1F18
05:AF73   8   8   JML $00B1DC       ; The transfer starts one visit after the final matching color check.
```

### 05:AF77

Incomplete or ordinary tail.

```asm
; Source    M   X   Instruction       Interpretation
05:AF77   8   8   JSL $02E1FD       ; Advance unfinished ranges only when $09CB modulo eight is zero.
05:AF7B   8   8   JSL $02D636       ; The isolated timing probe stops before this visibility update.
```

### 05:B050

Wreck burst.

```asm
; Source    M   X   Instruction       Interpretation
05:B050   8   8   LDA $09CC
05:B053   8   8   AND #$07          ; Reject any of seven residues. On that path A low is the nonzero residue, N/Z clear, C/V preserved.
05:B055   8   8   BNE $05:B074
05:B057   8   8   REP #$20
05:B059  16   8   LDA #$FFF0
05:B05C  16   8   STA $0000
05:B05F  16   8   STA $0002         ; Both signed coordinate biases are minus sixteen.
05:B062  16   8   LDA #$0024
05:B065  16   8   STA $0004
05:B068  16   8   STA $0006         ; Both random displacement masks are $0024. The possible signed offsets on each axis are −16, −12, 16 and 20.
05:B06B  16   8   SEP #$20
05:B06D   8   8   STZ $0008         ; Clear the secondary mask byte. Every admitted call reaches the two coordinate draws.
05:B070   8   8   JSL $04D6FB       ; The existing $04:D6FB review uses a different secondary mask. This caller enters in M8/X8 and always attempts the effect.
05:B074   8   8   RTS               ; Return with M8/X8. The command and effect helpers may change A, X and Y. On admission PHP/PLP in $D6FB preserves the caller flags from loading $0024.
```

### 04:D6FB

Narrow-entry command gate and first displacement draw.

```asm
; Source    M   X   Instruction       Interpretation
04:D6FB   8   8   PHP
04:D6FC   8   8   SEP #$30
04:D6FE   8   8   LDA $09CC
04:D701   8   8   BIT #$0F          ; Clock multiples of sixteen take one extra random draw before positioning.
04:D703   8   8   BNE $04:D713
04:D705   8   8   JSL $04BE35
04:D709   8   8   AND #$01
04:D70B   8   8   TAX
04:D70C   8   8   LDA $B471,X       ; Index zero selects command $23. Index one selects $26.
04:D70F   8   8   JSL $018000
04:D713   8   8   LDA $09CC
04:D716   8   8   BIT $0008         ; The zero value from $B06D guarantees Z set when tested against the clock.
04:D719   8   8   BNE $04:D755
04:D71B   8   8   REP #$20
04:D71D  16   8   JSL $04BE35       ; The X and Y draws precede the $04:D6AE allocation even if all forty slots are occupied.
```

### 05:AE36

Shield duration and pulse index.

```asm
; Source    M   X   Instruction       Interpretation
05:AE36   8   8   JSL $04BE35
05:AE3A   8   8   AND #$03
05:AE3C   8   8   TAX
05:AE3D   8   8   LDA $EDF6,X       ; Use a two-bit random index. Durations in storage order are 180, 140, 100, 80.
05:AE40   8   8   STA $39
05:AE42   8   8   LDA $EDFA,X       ; The same index supplies the later child selector.
05:AE45   8   8   STA $3A
05:AE47   8   8   LDA #$05
05:AE49   8   8   STA $1F58
05:AE4C   8   8   JSL $04B967
05:AE50   8   8   RTS
```

### 05:AE51

Shield wait and expiry override.

```asm
; Source    M   X   Instruction       Interpretation
05:AE51   8   8   JSR $B075         ; Write bit one before decrementing.
05:AE54   8   8   DEC $39           ; A zero starting count wraps to $FF. One goes to the pulse wait on this visit.
05:AE56   8   8   BNE $05:AE72
05:AE58   8   8   LDA #$04
05:AE5A   8   8   STA $03
05:AE5C   8   8   LDA $11
05:AE5E   8   8   AND #$FD
05:AE60   8   8   STA $11           ; The final tick forces bit one clear even if set by the helper just called.
05:AE62   8   8   LDA #$1D
05:AE64   8   8   STA $28
05:AE66   8   8   STA $1F57         ; Set both live and saved receiver to $1D.
05:AE69   8   8   LDA #$07
05:AE6B   8   8   STA $1F58
05:AE6E   8   8   JSL $04B967
05:AE72   8   8   RTS
```

### 05:B075

Shield attribute replacement.

```asm
; Source    M   X   Instruction       Interpretation
05:B075   8   8   LDA $09CC
05:B078   8   8   AND #$02          ; Extract exactly bit one. Two clear clocks alternate with two set clocks.
05:B07A   8   8   STA $0000
05:B07D   8   8   LDA $11
05:B07F   8   8   AND #$FD
05:B081   8   8   ORA $0000         ; Replace only that bit, preserving direction and other attributes.
05:B084   8   8   STA $11
05:B086   8   8   RTS               ; Low A and N/Z reflect the merged byte. B, C, V, X, Y, widths, D and DBR preserved.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-63.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-14.md`
- `docs/parity/native-code/x3/x3-actor-45.md`
- `docs/parity/native-code/x3/x3-service-02e016.md`
- `docs/parity/native-code/x3/x3-pool-f527-02.md`
- `XSharp.Bosses.X3/Controllers/VileMkIIControl.cs`
- `XSharp.Bosses.X3/VileMkII.cs`

## Open questions

- Regression. Compare shield counts zero, one and two over two clock periods. Force both capacities and both command choices. Initialize the real wreck entry, then advance both synthetic clocks together from visit one. With both ranges uniformly $7FFF, $4210 or zero, the transfer branch is reached on wait visit 65, 185 or 313 respectively.
- The first eligible comparison in that harness is visit 64. The color routine counts equality before stepping each component, requiring an extra eligible comparison after the final changes. The caller sees completion on the following visit. The tests stop before the visibility tail and transfer, leaving other actors and normal clock phasing unmeasured.
- VileArmorPart uses FrameCounter bit one for shield brightening. VileMkIIControl.BreakArmor starts a fixed 256-visit Wreck outside the fortress. Compare the original incoming colors, both clock phases, extra random draws and the subsequent transfer before deriving any encounter-wide timing difference.
