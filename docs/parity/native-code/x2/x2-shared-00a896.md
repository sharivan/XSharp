# X2 — The optional weapon scene emits armor records in native bit order

Entry `$00:A896` at file offset `$002896` in the unheadered image. After resource set $0E/0, $00:A882 establishes D=$0D18 and integer position (128,128). With DBR=$06, M8/X8 and binary arithmetic the parent reads resource $A1 metadata, binds sheet $9D selector zero and visits bits 0 through 3 of $1FD0. In increasing order the bits mean helmet, arms, body and legs. Each set bit invokes $00:ABD6 (file $002BD6) and attempts type $10 with parameter $2E plus the bit index. The helper returns M8/X16. On the tested initialized screen, the draw pass at $A7CB brings the indexes back to eight bits.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7F | $83A1 | 1 | Attribute selected by resource $A1 in the temporary stage. | `00:A896`, `00:A89A` |
| Bank $7F | $82A1 | 1 | Tile page byte copied to parent and child. | `00:A89C`, `00:A8A0`, `00:ABF3`, `00:ABF5` |
| Low WRAM | $1FD0 | 1 | Helmet, arms, body and legs in bits zero through three. | `00:A8B6`, `00:A8B9` |
| Parent D | +$34 | 2 | One-hot mask and ordinal, reused for later scene counters. | `00:A8B2`, `00:A8B4`, `00:A8C0`, `00:A8C5`, `00:A8CB`, `00:ABE6` |
| Parent D | +$11 | 2 | Resource attribute and draw group six. | `00:A89A`, `00:A8A4` |
| Parent D | +$16 | 1 | Sheet $9D, selector zero. | `00:A8A8`, `00:A8AC` |
| Slot X | +$00 | 4 | Enable, initialization, dispatch and release bytes. | `00:ABDE`, `00:ABF8`, `00:ABFD`, `00:AC00` |
| Slot X | +$0A | 2 | Effect ID and armor parameter. | `00:ABE3`, `00:ABEB` |
| Slot X | +$0C | 2 | Parent pointer survives type initialization. | `00:AC05`, `00:AC06` |
| Slot X | +$05 | 2 | Parent integer X at allocation. | `00:AC09`, `00:AC0B` |
| Slot X | +$08 | 2 | Parent integer Y at allocation. | `00:AC0E`, `00:AC10` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A8AD` | `90 C6 08` | encoded | `08:C690` | `00:A8AC` | Set selector zero, first record $2F:D4EC. |
| `00:A8BE` | `D6 AB` | `00` | `00:ABD6` | `00:A8BD` | Attempt one armor effect. Returns with word indexes. |
| `00:ABDB` | `97 DA 00` | encoded | `00:DA97` | `00:ABDA` | Search for a zero header word in the effect pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A896

Use the two metadata arrays and initialize the bit loop.

```asm
; Source    M   X   Instruction       Interpretation
00:A896   8   8   LDA $7F83A1       ; Read attribute byte for resource $A1. The stage-set probe gives $29.
00:A89A   8   8   STA $11
00:A89C   8   8   LDA $7F82A1       ; Read tile page, zero for this set.
00:A8A0   8   8   STA $18
00:A8A2   8   8   LDA #$06
00:A8A4   8   8   STA $12           ; Parent draw group six.
00:A8A6   8   8   LDA #$9D
00:A8A8   8   8   STA $16           ; Sheet $9D resolves via $2F:A1D7 to $2F:D4D6.
00:A8AA   8   8   LDA #$00
00:A8AC   8   8   JSL $08C690       ; Set selector zero, first record $2F:D4EC.
00:A8B0   8   8   LDA #$01
00:A8B2   8   8   STA $34           ; Start with bit zero.
00:A8B4   8   8   STZ $35           ; Part ordinal zero means helmet.
```

### 00:A8B6

First loop iteration enters with byte indexes. Actual subsequent widths depend on calls.

```asm
; Source    M   X   Instruction       Interpretation
00:A8B6   8   8   LDA $1FD0         ; Reread the ownership byte on every iteration.
00:A8B9   8   8   BIT $34           ; Z indicates whether the current bit is absent.
00:A8BB   8   8   BEQ $00:A8C0      ; Skip allocation, still advance both counters.
00:A8BD   8   8   JSR $ABD6         ; Attempt one armor effect. Returns with word indexes.
00:A8C0   8   8   INC $35           ; Advance ordinal independent of the bit value.
00:A8C2   8   8   LDA $34
00:A8C4   8   8   ASL A             ; Shift mask left.
00:A8C5   8   8   STA $34
00:A8C7   8   8   CMP #$10
00:A8C9   8   8   BCC $00:A8B6      ; Only masks one, two, four and eight reach the top.
00:A8CB   8   8   STZ $35           ; Reuse the ordinal as the brightness counter.
```

### 00:A8CD

The existing type $42 producer defaults on the nonzero-mask path.

```asm
; Source    M   X   Instruction       Interpretation
00:A8CD   8  16   LDA #$10          ; This width variant follows at least one helper call. No immediate index operand occurs here.
00:A8CF   8  16   STA $1E
00:A8D1   8  16   STZ $1C
00:A8D3   8  16   LDA #$08
00:A8D5   8  16   STA $1D           ; Initial speed $0800.
00:A8D7   8  16   LDA #$14
00:A8D9   8  16   STA $00C1
00:A8DC   8  16   STZ $00C2
00:A8DF   8  16   STZ $3A           ; Clear conversion and child count.
00:A8E1   8  16   STZ $3B
00:A8E3   8  16   LDA #$02
00:A8E5   8  16   STA $01           ; Enter state two with M8 and the current index width.
00:A8E7   8  16   RTS
```

### 00:ABD6

Allocate and configure one parent-following record.

```asm
; Source    M   X   Instruction       Interpretation
00:ABD6   8   8   SEP #$20          ; Force byte A and word indexes.
00:ABD8   8   8   REP #$10
00:ABDA   8  16   JSL $00DA97       ; Search for a zero header word in the effect pool.
00:ABDE   8  16   INC $0000,X       ; Increment at X even on exhaustion.
00:ABE1   8  16   LDA #$10
00:ABE3   8  16   STA $000A,X       ; Effect type $10.
00:ABE6   8  16   LDA $35
00:ABE8   8  16   CLC
00:ABE9   8  16   ADC #$2E          ; Parameter $2E, $2F, $30 or $31.
00:ABEB   8  16   STA $000B,X
00:ABEE   8  16   LDA #$3B
00:ABF0   8  16   STA $0011,X       ; Attribute $3B.
00:ABF3   8  16   LDA $18
00:ABF5   8  16   STA $0018,X       ; Copy parent tile page before type initialization.
00:ABF8   8  16   STZ $0001,X       ; Clear the initialization byte.
00:ABFB   8  16   LDA #$16
00:ABFD   8  16   STA $0002,X       ; Dispatch offset $16 selects the parent-following branch.
00:AC00   8  16   STZ $0003,X       ; Clear its separate release byte.
00:AC03   8  16   REP #$20
00:AC05  16  16   TDC               ; Take the current 16-bit D as the parent address.
00:AC06  16  16   STA $000C,X
00:AC09  16  16   LDA $05
00:AC0B  16  16   STA $0005,X       ; Copy integer X.
00:AC0E  16  16   LDA $08
00:AC10  16  16   STA $0008,X       ; Copy integer Y.
00:AC13  16  16   SEP #$20          ; Narrow only A. X still holds the destination.
00:AC15   8  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-pool-f653-42.md`
- `docs/parity/native-code/x2/x2-shared-00acff.md`
- `docs/parity/native-code/x2/x2-shared-00abcc.md`
- `XSharp/Engine/BaseEngine.cs`
- `docs/parity/native-code/x2/x2-service-08b97c.md`
- `docs/parity/native-code/x2/x2-shared-00c4ec.md`
- `docs/parity/native-code/x2/x2-capsule.md`
- `docs/parity/native-code/x2/x2-actor-crash-roader.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp/Engine/PlayerArmorGraphics.cs`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `tools/parity/test_x2_bank00_award.py`

## Open questions

- test_a896_all_armor_masks_in_native_order runs all sixteen low nibbles with the upper nibble fixed at $F. No record is emitted for a high bit alone. The parent exits with +$34=$10, +$35=0 and +$01=2. With low nibble zero it still has X8. Any successful call leaves X16 through the remaining loop. The encoding of $A8B6..A8E7 is identical in both cases. The prior x2-pool-f653-42 listing gives the X8 case.
- BizHawkStart.DecodeArmor maps the raw nibble by name as 1,2,4,8 in this order. The ArmorParts enum maps the same names to 1,4,2,8. GetNativePauseView uses 8,4,2,1. Translate by part name when constructing the scene byte. The independent pause screen discrepancy is indexed in x2-shared-00c4ec. In this scene the helmet has its own spawned effect in addition to the base. RenderNativePlayerArmor uses a helmet replacement for the base in ordinary player poses. No pixel difference is inferred.
- The allocator tests a word at each of forty addresses. On exhaustion it returns A.low=1 with Z clear and X=$1D18. No branch consumes that result here. The forced full-pool regression observes writes at $1D18..1D30 including a parent pointer at $1D24. A normal reset clears the pool and the integrated 149 visits never reach this path. Reachability in unmodified play remains unproven.
