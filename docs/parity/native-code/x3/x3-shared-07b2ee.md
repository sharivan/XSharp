# X3 — Carry Arm dual HDMA setup, two vertical references and a moving window

$07:B2EE (headerless file offset $03B2EE). Several later phases refresh $07:B325 (file $03B325). Only the scroll transition installs these three seven-byte records first. Channel seven feeds the WH0 and WH1 pair at $2126. Channel six writes twice to BG1VOFS at $210E. The first 104-line run uses the local screen Y, then a one-line run writes camera top. The run data is staged until the interrupt copy. Actor $0F in enemy D, DBR=$06, M8/X8, binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy D | +$02 | 1 | Transition from $02 to $04, later $08 to $0A. | `07:B0D8`, `07:B0DA`, `07:B131`, `07:B133` |
| Enemy D | +$34 | 2 | Current scroll word. Its low byte also controls the exposed region. | `07:B060`, `07:B129`, `07:B327`, `07:B33B`, `07:B33D` |
| Enemy D | +$36 | 1 | Initial counter on reaching the threshold. | `07:B0E1` |
| Low WRAM | $00C5 | 1 | Window selection shadow written to $2123 by $7E:210B. | `07:B2F8` |
| Low WRAM | $08D1 | 14 | Consecutive channel records. The boot-loaded channel pass at $7E:2156 maps them to seven and six. | `07:B301`, `07:B307`, `07:B30D`, `07:B313` |
| Low WRAM | $0972 | 7 | Vertical runs copied to $0922 when HDMA is enabled. | `07:B319`, `07:B31F`, `07:B329`, `07:B32F` |
| Low WRAM | $0002 | 8 | Four mutable window bounds forwarded with temporary D. | `07:B332`, `07:B338`, `07:B34A`, `07:B350`, `07:B354` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:B0DD` | `EE B2` | `07` | `07:B2EE` | `07:B0DC` | Install and refresh. |
| `07:B151` | `25 B3` | `07` | `07:B325` | `07:B150` | Refresh only. |
| `07:B154` | `36 D6 02` | encoded | `02:D636` | `07:B153` | Check bounds. |
| `07:B359` | `7C B9 03` | encoded | `03:B97C` | `07:B358` | Stage the new window. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B557` | `033557` | `07:B307` | 7 | 1 | 1 | 7 | Descriptor for the WH0/WH1 channel. |
| `07:B360` | `03B360` | `07:B313` | 7 | 1 | 1 | 7 | Descriptor for BG1VOFS. |
| `07:B367` | `03B367` | `07:B31F` | 7 | 1 | 1 | 7 | Initial scroll runs with terminator. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:B057

Initial coordinate.

```asm
; Source    M   X   Instruction       Interpretation
07:B057   8   8   REP #$20
07:B059  16   8   LDA $1E60
07:B05C  16   8   CLC
07:B05D  16   8   ADC #$0060        ; Camera top plus 96 gives $0560 at the normal $0500 top. The descending word is distinct from the live camera.
07:B060  16   8   STA $34
```

### 07:B0CC

Scroll threshold.

```asm
; Source    M   X   Instruction       Interpretation
07:B0CC   8   8   REP #$20
07:B0CE  16   8   LDA $1E5D
07:B0D1  16   8   CMP #$1400
07:B0D4  16   8   BCC $07:B14E      ; Unsigned comparison. Below $1400 still recompute both vertical values and the window, without installing any channels.
07:B0D6  16   8   SEP #$20
07:B0D8   8   8   INC $02
07:B0DA   8   8   INC $02
07:B0DC   8   8   JSR $B2EE         ; Substate two advances to four before the long-lived descriptors are written.
07:B0DF   8   8   LDA #$78          ; A low=$78 and N/Z clear. C and V still describe the earlier edge subtraction.
07:B0E1   8   8   STA $36           ; Set the byte counter to 120.
07:B0E3   8   8   RTL
```

### 07:B2EE

Configure main-screen window masking and stage the paired descriptors.

```asm
; Source    M   X   Instruction       Interpretation
07:B2EE   8   8   LDA #$01
07:B2F0   8   8   STA $212E         ; Direct TMW write for BG1 followed by its shadow.
07:B2F3   8   8   STA $1FA9
07:B2F6   8   8   LDA #$02
07:B2F8   8   8   STA $00C5         ; W12SEL shadow. Enable window one for BG1.
07:B2FB   8   8   REP #$30
07:B2FD  16  16   PHB
07:B2FE  16  16   LDX #$B557
07:B301  16  16   LDY #$08D1
07:B304  16  16   LDA #$0006
07:B307  16  16   MVN $06,$00       ; Channel seven uses direct mode one and reads the active table at $00:0902.
07:B30A  16  16   LDX #$B360
07:B30D  16  16   LDY #$08D8
07:B310  16  16   LDA #$0006
07:B313  16  16   MVN $07,$00       ; Channel six uses direct mode two and reads $00:0922.
07:B316  16  16   LDX #$B367
07:B319  16  16   LDY #$0972
07:B31C  16  16   LDA #$0006
07:B31F  16  16   MVN $07,$00       ; Initial counts and values are 104 with $0560 and one with $0500, followed by the zero terminator.
07:B322  16  16   PLB               ; MVN changed DBR to zero. Restore the incoming bank before the coordinate stores.
07:B323  16  16   SEP #$10          ; Narrow indexes only. Fall through with wide A. Other callers enter at $B325 with byte A.
```

### 07:B325

First refresh via fall-through.

```asm
; Source    M   X   Instruction       Interpretation
07:B325  16   8   REP #$20
07:B327  16   8   LDA $34
07:B329  16   8   STA $0973         ; Overwrite the template coordinate immediately.
07:B32C  16   8   LDA $1E60
07:B32F  16   8   STA $0976         ; The second word is live camera top. Its count and terminator remain untouched.
07:B332  16   8   STZ $0002
07:B335  16   8   LDA #$00FF
07:B338  16   8   STA $0004
07:B33B  16   8   LDA $34
07:B33D  16   8   AND #$00FF
07:B340  16   8   STA $0006
07:B343  16   8   LDA #$0060
07:B346  16   8   SEC
07:B347  16   8   SBC $0006         ; Raw top is 96 minus the low byte of the first word. Its carry survives the wrapper. A low byte above 96 gives borrow and a negative top clamped to zero.
07:B34A  16   8   STA $0006
07:B34D  16   8   LDA #$006E
07:B350  16   8   STA $0008         ; Bottom is 110. Horizontal endpoints are 0 and 255.
07:B353  16   8   PHD
07:B354  16   8   PEA $0002
07:B357  16   8   PLD
07:B358  16   8   JSL $03B97C       ; D=$0002 for this call. Its other staged record begins at $0952.
07:B35C  16   8   PLD               ; Restore actor D. The restored D supplies N/Z.
07:B35D  16   8   SEP #$20
07:B35F   8   8   RTS               ; M8/X8, DBR and D unchanged. A and X give the edge count, Y the run cursor.
```

### 07:B127

Lowering screen.

```asm
; Source    M   X   Instruction       Interpretation
07:B127   8   8   REP #$20
07:B129  16   8   DEC $34           ; Decrement the full word once per active visit.
07:B12B  16   8   SEP #$20
07:B12D   8   8   LDA $34
07:B12F   8   8   BNE $07:B14E      ; Only low-byte zero completes this phase. The normal 96th visit advances to $0A before refreshing the window.
07:B131   8   8   INC $02
07:B133   8   8   INC $02
```

### 07:B14E

Shared refresh from the threshold miss.

```asm
; Source    M   X   Instruction       Interpretation
07:B14E  16   8   SEP #$30          ; A word on the miss path. Other movement paths can arrive with different widths.
07:B150   8   8   JSR $B325         ; Short call directly into the refresh with byte A and byte indexes.
07:B153   8   8   JML $02D636       ; Tail to the common bounds check. No $78 reload here.
```

## Sources

- `docs/parity/native-code/x3/x3-actor-carry-arm.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-0095dc.md`
- `docs/parity/native-code/x3/x3-shared-009571.md`
- `docs/parity/native-code/x3/x3-event-01.md`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArm.cs`
- `XSharp.Enemies.X3/Enemies/Functional/CarryArmArena.cs`
- `XSharp.Tests/X3CarryArmReviewTests.cs`

## Open questions

- Regression. Compare $13FF, $1400 and $FFFF. Run the relocated channel pass and the 80-byte interrupt publication. Check both active addresses, mask $C0 with other descriptors disabled, and all 96 lowering visits. Inject $0561 to distinguish the raw borrow from the clamped coordinate.
- CarryArmEncounter.Advance has the same threshold, countdown seed and low-byte completion. It emits PrepareScreen. CarryArmArena.DispatchArena handles the lock, carrier and player requests but has no corresponding case to supply the split scroll or the window.
- Compare rendered layers and the first frame using the staged records separately. The CPU writes do not prove scanline visibility, BG1VOFS latch state or DMA timing.
