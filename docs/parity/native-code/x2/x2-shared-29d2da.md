# X2 — Magnetic field restoration copies three neutral colors on both release paths

Entry `$29:D2DA` at file offset `$14D2DA` in the unheadered image. Both JSRs follow $29:D2F1 with D at the type 1 $1B owner, DBR $06 and byte A and indices. The first path is retirement outside the field region. The second replaces a timed phase update. Both copy three words from $05:D01A to $03BA and increment the pending transfer byte even if neither child existed. The source is separate from the two type 1 $33 program headers, but the six bytes compare equal to their shared first row at $05:E9F4 on this revision.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Field owner D | +$1A | 2 | Alternating countdown. A decrement to zero schedules the restoration even if the outgoing phase was neutral. | `29:D064`, `29:D068` |
| Low WRAM | $1F53 | 1 | Cleared explicitly on retirement, untouched by both helpers during a transition. | `29:D020`, `29:D070`, `29:D073` |
| Low WRAM | $03BA | 6 | Three consecutive words at color indices 93..95. Both companion programs target this same slice of the mirror. | `29:D2E4` |
| Low WRAM | $00A1 | 1 | Pending palette transfer byte. Zero after wrap, independent of the next byte. | `29:D2ED` |
| Bank $05 | $D01A | 6 | Fixed source whose contents match the first row at $E9F4 for this revision. | `29:D2E0`, `08:C98B` |
| Bank $05 | $80EE | 17 | Upward program. Two-byte header, four duration and pointer triples, zero and a displacement of -13 relative to its own word. | `08:C962`, `08:C983`, `08:C98B` |
| Bank $05 | $80FF | 17 | Downward program. Same timing and first source. The three following source words differ. | `08:C962`, `08:C983`, `08:C98B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:D2E1` | `1A D0 05` | encoded | `05:D01A` | `29:D2E0` | Long source base used by the restoration loop. |
| `05:8038` | `EE 80` | `05` | `05:80EE` | `08:C962` | Selector $1C header, destination offset $BA and three words. |
| `05:80F1` | `F4 E9` | `05` | `05:E9F4` | `08:C98B` | Selector $1C frame 0, duration 9. |
| `05:80F4` | `FA E9` | `05` | `05:E9FA` | `08:C98B` | Selector $1C frame 1, duration 9. |
| `05:80F7` | `00 EA` | `05` | `05:EA00` | `08:C98B` | Selector $1C frame 2, duration 9. |
| `05:80FA` | `06 EA` | `05` | `05:EA06` | `08:C98B` | Selector $1C frame 3, duration 13. |
| `05:803A` | `FF 80` | `05` | `05:80FF` | `08:C962` | Selector $1D header, destination offset $BA and three words. |
| `05:8102` | `F4 E9` | `05` | `05:E9F4` | `08:C98B` | Selector $1D frame 0, duration 9. |
| `05:8105` | `0C EA` | `05` | `05:EA0C` | `08:C98B` | Selector $1D frame 1, duration 9. |
| `05:8108` | `12 EA` | `05` | `05:EA12` | `08:C98B` | Selector $1D frame 2, duration 9. |
| `05:810B` | `18 EA` | `05` | `05:EA18` | `08:C98B` | Selector $1D frame 3, duration 13. |
| `29:D024` | `F1 D2` | `29` | `29:D2F1` | `29:D023` | Release both saved child addresses, skipping zero links. |
| `29:D027` | `DA D2` | `29` | `29:D2DA` | `29:D026` | Restore the row regardless of the result of either release. |
| `29:D02A` | `4B DB 00` | encoded | `00:DB4B` | `29:D029` | Rearm the owner placement after staging the colors. |
| `29:D071` | `F1 D2` | `29` | `29:D2F1` | `29:D070` | Release old children first. |
| `29:D074` | `DA D2` | `29` | `29:D2DA` | `29:D073` | Copy the same neutral colors even when there were no children. |
| `29:D095` | `00 D2` | `29` | `29:D200` | `29:D094` | The first allocation is type 1 ID $33, the second type 3 ID $02. |
| `01:F207` | `56 C9 08` | encoded | `08:C956` | `01:F206` | Load the program and initial colors. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:D020

Outer-region rejection from $29:D25A. The owner is being retired.

```asm
; Source    M   X   Instruction       Interpretation
29:D020   8   8   STZ $1F53         ; Clear the global selector before any release work.
29:D023   8   8   JSR $D2F1         ; Release both saved child addresses, skipping zero links.
29:D026   8   8   JSR $D2DA         ; Restore the row regardless of the result of either release.
29:D029   8   8   JML $00DB4B       ; Rearm the owner placement after staging the colors.
```

### 29:D060

Alternating phase update before the timer branch.

```asm
; Source    M   X   Instruction       Interpretation
29:D060   8   8   SEP #$10
29:D062   8   8   REP #$20
29:D064  16   8   DEC $1A           ; Decrement the full duration word.
29:D066  16   8   SEP #$20
29:D068   8   8   BEQ $29:D070      ; Zero replaces the normal selector and gravity writer with the transition path.
```

### 29:D070

The transition calls the same pair without clearing the global selector.

```asm
; Source    M   X   Instruction       Interpretation
29:D070   8   8   JSR $D2F1         ; Release old children first.
29:D073   8   8   JSR $D2DA         ; Copy the same neutral colors even when there were no children.
29:D076   8   8   SEP #$30
29:D078   8   8   LDA $03           ; Then compute the next phase from the old byte.
```

### 29:D2DA

Restoration at mirror indices $5D through $5F. There is no direct palette-port write.

```asm
; Source    M   X   Instruction       Interpretation
29:D2DA   8   8   REP #$20          ; Use word A for the copy.
29:D2DC  16   8   SEP #$10          ; Force byte indices. The callers already supply them.
29:D2DE  16   8   LDX #$04          ; Start at byte displacement four.
29:D2E0  16   8   LDA $05D01A,X     ; Read $05:D01E, $05:D01C and $05:D01A in order. The source bank is encoded.
29:D2E4  16   8   STA $03BA,X       ; Write $03BE, $03BC and $03BA under DBR $06.
29:D2E7  16   8   DEX               ; Two decrements step backward one word.
29:D2E8  16   8   DEX
29:D2E9  16   8   BPL $29:D2E0      ; Exit after X wraps from zero to $FE.
29:D2EB  16   8   SEP #$20          ; Return to byte A before incrementing.
29:D2ED   8   8   INC $00A1         ; INC affects only $A1. It replaces the final DEX result in N/Z.
29:D2F0   8   8   RTS               ; RTS leaves X=$FE, B:A equal to the first source word and Y, D, DBR, C and V unchanged.
```

### 29:D08E

New phase two chooses the upward companion.

```asm
; Source    M   X   Instruction       Interpretation
29:D08E   8   8   LDA #$1C          ; Prepare selector $1C.
29:D090   8   8   BRA $29:D094      ; Use the shared allocator.
```

### 29:D092

New phase six chooses the downward companion.

```asm
; Source    M   X   Instruction       Interpretation
29:D092   8   8   LDA #$1D          ; Prepare selector $1D.
29:D094   8   8   JSR $D200         ; The first allocation is type 1 ID $33, the second type 3 ID $02.
```

### 01:F200

First eligible palette update as described by x2-pool-f653-33. D now points to the child.

```asm
; Source    M   X   Instruction       Interpretation
01:F200   8   8   LDA #$04
01:F202   8   8   STA $01           ; Select the running state.
01:F204   8   8   LDA $0B           ; Read the full selector.
01:F206   8   8   JML $08C956       ; Load the program and initial colors.
```

### 08:C956

The separate generic loader joins these programs to the same destination.

```asm
; Source    M   X   Instruction       Interpretation
08:C956   8   8   PHP
08:C957   8   8   PEA $0605         ; The first PLB selects bank $05.
08:C95A   8   8   PLB
08:C95B   8   8   REP #$30
08:C95D  16  16   AND #$00FF
08:C960  16  16   ASL A             ; Double the selector.
08:C961  16  16   TAX
08:C962  16  16   LDA $8000,X       ; Selectors $1C and $1D read pointers at $05:8038 and $05:803A.
08:C965  16  16   STA $14           ; Install the header address in the child.
```

### 08:C983

Record fetch at header plus two on entry, then in steps of three until the relative redirect.

```asm
; Source    M   X   Instruction       Interpretation
08:C983   8   8   LDA ($14)         ; Install one duration byte.
08:C985   8   8   STA $13
08:C987   8   8   LDY #$01
08:C989   8   8   REP #$20
08:C98B  16   8   LDA ($14),Y       ; Read the source word at cursor plus one. Both first records select $05:E9F4.
08:C98D  16   8   STA $0000         ; The loop in x2-pool-f653-33 copies from this source in ascending order.
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-pool-f653-33.md`
- `docs/parity/native-code/x2/x2-actor-02.md`
- `docs/parity/native-code/x2/x2-service-07d081.md`
- `docs/levels/native-level-animation.md`
- `XSharpShared/Engine/Levels/MagneticFieldControl.cs`
- `XSharp/Engine/Entities/Logical/MagneticField.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `XSharp.Tests/MagneticFieldTests.cs`
- `tools/parity/test_x2_shared_services.py`

## Open questions

- Tests compare both frame-zero sources to the restoration range and verify the 9, 9, 9, 13 countdowns, the loop back to the first duration and the descending write order. Starting with $00A1=$FF and $00A2=$5A gives $00A1=0 and leaves $00A2=$5A. The alternate IRQ path in x2-service-07d081 checks the low byte. A wrap can leave no request visible there.
- MagneticField.ApplyPalette calls PaletteAnimation.RestoreFirstFrame for an existing palette and can return before restoration if the direction is unchanged. Its choice of frame zero agrees with both ROM programs for this revision. The ROM invokes this fixed copy without testing the prior palette handle, including on a first neutral-to-up transition or after failed allocation. Compare the shared color row while another writer is active to measure the consequence.
- The transition dispatch replaces the phase writer. On the final upward visit $1F53 and $09F6 may therefore still show 1 and $20 even though the neutral colors are already staged. MagneticFieldControl.Step instead sets Polarity to Off and the host recomputes gravity in that update. Capture actor, player and interrupt order before attributing a visible or physics difference.
