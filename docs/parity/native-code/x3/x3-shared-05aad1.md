# X3 — Vile exit passage orders three bursts and six foreground writes

$05:AAD1 (headerless file offset $02AAD1). The stage $09 pilot calls this helper before publishing completion bit $20. It issues one command, makes three independent effect requests, then installs the right column from bottom to top followed by the left column from bottom to top. Each map write occurs before its refresh attempt. Missing effects or off-camera cells do not veto progression. D is the pilot slot, DBR=$06, binary M8/X8 at entry. Both foreground helpers temporarily use D=0.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Pilot D | +$39 | 1 | Transient descending index ending at $FF. | `05:AB07`, `05:AB09`, `05:AB2B` |
| Pilot D | +$3A | 1 | Next exit offset $0C installed by the caller. | `05:AA18` |
| Low WRAM | $1FD8 | 1 | Completion bit $20. Bit $10 still distinguishes the outcomes. | `05:AA0B` |
| Page zero | $0000 | 4 | Absolute pixel pair, first effect anchors then foreground coordinates. | `05:AADC`, `05:AAE2`, `05:AAF2`, `05:AAFC`, `05:AB18`, `05:AB1E` |
| Page zero | $0004 | 2 | Burst assembly and argument packed little-endian. The later map helper can reuse these bytes. | `05:AAE8`, `05:AAEB`, `05:AB21` |
| Page zero | $0008 | 2 | Replacement map ID, refreshed for every row. | `05:AB12`, `05:AB21` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:AA07` | `D1 AA` | `05` | `05:AAD1` | `05:AA06` | Open passage. |
| `05:AA20` | `DC B1 00` | encoded | `00:B1DC` | `05:AA1F` | Scene transfer. |
| `05:AAD4` | `2B 80 01` | encoded | `01:802B` | `05:AAD3` | Command request. |
| `05:AAEC` | `AE D6 04` | encoded | `04:D6AE` | `05:AAEB` | First burst. |
| `05:AAF6` | `AE D6 04` | encoded | `04:D6AE` | `05:AAF5` | Second burst. |
| `05:AB00` | `AE D6 04` | encoded | `04:D6AE` | `05:AAFF` | Third burst. |
| `05:AB22` | `C0 BE 04` | encoded | `04:BEC0` | `05:AB21` | Foreground write. |
| `05:AB26` | `6C BB 00` | encoded | `00:BB6C` | `05:AB25` | Refresh after write. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:EDC5` | `036DC5` | `05:AB0F` | 6 | 2 | 2 | 12 | Replacement words in storage order. The last word is read first. |
| `06:EDD1` | `036DD1` | `05:AB15` | 6 | 2 | 2 | 12 | Six world X words sampled with the same byte index. |
| `06:EDDD` | `036DDD` | `05:AB1B` | 6 | 2 | 2 | 12 | Six world Y words sampled with the same byte index. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:AA06

Exit continuation common to the two fortress outcomes.

```asm
; Source    M   X   Instruction       Interpretation
05:AA06   8   8   JSR $AAD1         ; All six replacements and refresh attempts complete before the progression writes below.
05:AA09   8   8   LDA #$20
05:AA0B   8   8   TSB $1FD8         ; OR in completion without erasing the independent destruction bit.
05:AA0E   8   8   LDA #$81
05:AA10   8   8   TRB $1F5F         ; Clear exactly bits seven and zero.
05:AA13   8   8   STZ $1F2C
05:AA16   8   8   LDA #$0C
05:AA18   8   8   STA $3A           ; Advance the pilot exit state to $0C.
05:AA1A   8   8   LDA #$03
05:AA1C   8   8   STA $1F18
05:AA1F   8   8   JML $00B1DC       ; Tail transfer with $1F18=3.
```

### 05:AAD1

Passage opening.

```asm
; Source    M   X   Instruction       Interpretation
05:AAD1   8   8   LDA #$23
05:AAD3   8   8   JSL $01802B       ; Command $23 before either visual request or map mutation.
05:AAD7   8   8   REP #$20
05:AAD9  16   8   LDA #$08F8
05:AADC  16   8   STA $0000         ; Use X=$08F8 for all three absolute anchor pairs.
05:AADF  16   8   LDA #$0230
05:AAE2  16   8   STA $0002
05:AAE5  16   8   LDA #$0508
05:AAE8  16   8   STA $0004         ; Assembly eight, argument five. All three entries call the $02 effect producer with M16/X8.
05:AAEB  16   8   JSL $04D6AE       ; First Y=$0230. The producer saves status and leaves the request scratch available.
05:AAEF  16   8   LDA #$0240
05:AAF2  16   8   STA $0002
05:AAF5  16   8   JSL $04D6AE       ; Second Y=$0240, including when the previous allocation failed.
05:AAF9  16   8   LDA #$0250
05:AAFC  16   8   STA $0002
05:AAFF  16   8   JSL $04D6AE       ; Third Y=$0250. No caller check for a free slot.
05:AB03  16   8   SEP #$20
05:AB05   8   8   LDA #$05
05:AB07   8   8   STA $39           ; Begin with row index five.
05:AB09   8   8   LDA $39
05:AB0B   8   8   ASL A
05:AB0C   8   8   TAX               ; Double the byte for word-indexed reads. Only X values 10, 8, 6, 4, 2 and 0 reach the three loads.
05:AB0D   8   8   REP #$20
05:AB0F  16   8   LDA $EDC5,X
05:AB12  16   8   STA $0008         ; Replacement values $013C, $012C, $011C, zero, zero, zero in execution order.
05:AB15  16   8   LDA $EDD1,X
05:AB18  16   8   STA $0000         ; First three X=$0900, last three X=$08F0.
05:AB1B  16   8   LDA $EDDD,X
05:AB1E  16   8   STA $0002         ; Each column uses Y=$0240, $0230, $0220.
05:AB21  16   8   JSL $04BEC0       ; Resolve the scene in $7E:E800 and write the corresponding foreground word through $7E:2800.
05:AB25  16   8   JSL $00BB6C       ; Independently test the camera bounds and queue the two-row refresh. Preserve the completed foreground write on clipping.
05:AB29  16   8   SEP #$20
05:AB2B   8   8   DEC $39
05:AB2D   8   8   BPL $05:AB09      ; Decrement the original byte and loop while its sign bit is clear. Rebuild X every time because the helpers clobber both indexes.
05:AB2F   8   8   RTS               ; Exit with +$39=$FF, N set, Z clear, M8/X8 and original D and DBR. No caller dependence on carry or overflow.
```

## Sources

- `docs/parity/native-code/x3/x3-doppler-route.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-61.md`
- `docs/parity/native-code/x3/x3-pool-f527-02.md`
- `docs/parity/native-code/x3/x3-service-04be4f.md`
- `docs/parity/native-code/x3/x3-pool-f49b-06.md`
- `XSharp.Bosses.X3/VileMkII.cs`
- `XSharp/Engine/StageProgress.cs`
- `tests/XSharp.LevelSmoke/VileFortressSmoke.cs`

## Open questions

- Regression. Seed two distinct scene IDs, stale foreground words and a retained destruction flag. Admit zero, one or all three bursts. At camera X=$0800, $07F0 and $0100 with Y=$0200 the same six writes produce six, three and zero refreshes, respectively.
- VileMkII.OpenEscape writes the same final map values in ascending row order, interleaving both columns and one explosion per row, then issues command $23. The native command precedes every burst and all bursts precede the right-column writes. Compare intermediate visibility, presentation and capacity separately from final map equality.
- The tests use synthetic scene indices and observe CPU queue publication before $00:B1DC. The actual display update and managed frame boundary remain unmeasured.
