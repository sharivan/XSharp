# X3 — Stage palette lists, side selection and the two-byte update request

$00:B67A (headerless file offset $00367A). Bank $39 enters with D on a type-two event and DBR=$06. The wrapper selects D zero for $00:B684 (file $003684), also called directly by the stage path. Two levels of relative words address a list of three-byte records ending in $FFFF. The CPU copies sixteen words per record into the lower part of the palette shadow for all 98 directions of the 49 recorded $17 and $1A placements. Each completed list increments a word spanning the two separate NMI request bytes. These observations describe WRAM and transfer control only.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Event at D | +$0B | 1 | Backward high nibble, forward low nibble. | `39:BFF6`, `39:C056`, `39:C058` |
| Low WRAM | $1F1A | 1 | Palette selector written by either crossing before the list lookup. | `39:C05A`, `00:B6B1` |
| Low WRAM | $1FAE | 1 | Stage selector. Fifteen stage words checked. | `00:B6BD`, `00:B6C5` |
| D zero | $00 | 2 | Doubled selector plus zero displacement. | `00:B6BB`, `00:B6C9` |
| D zero | $02 | 2 | Initially zero. Later countdown for sixteen source words. | `00:B687`, `00:B6B9`, `00:B6EF`, `00:B6FD` |
| D zero | $10 | 4 | Source address followed by $000C. The indirect operand itself uses only the first two bytes. | `00:B6D8`, `00:B6DD`, `00:B6F4` |
| Low WRAM | $0300 | 256 | The 58 distinct placed stage/selector pairs use aligned 32-byte writes in this span, covering the lower half of the 512-byte shadow across the data set. | `00:B6E5`, `00:B6F6`, `08:8085` |
| Low WRAM | $00A1 | 2 | Word incremented once, then interpreted as separate full and partial upload flags. | `00:B708`, `08:8079`, `08:8096`, `08:8098`, `08:809A`, `08:80B9` |
| ROM bank $06 | $A172 | 30 | Fifteen stage displacements. Both the secondary directory and its selected list are relative to this base. | `00:B6C5`, `00:B6CC`, `00:B6D0` |
| List selected via $06:A172 | +$00 | 2 | Source in bank $0C or a $FFFF terminator. | `00:B6D0`, `00:B6D3`, `00:B6D8` |
| List selected via $06:A172 | +$02 | 1 | Color index. Values $00 through $70 in steps of $10 in the placed cases. | `00:B6DF`, `00:B6E2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `39:C050` | `F6 BF` | `39` | `39:BFF6` | `39:C04F` | Extract the high nibble. |
| `39:C05E` | `7A B6 00` | encoded | `00:B67A` | `39:C05D` | Preserve event D. |
| `00:B680` | `84 B6` | `00` | `00:B684` | `00:B67F` | Use D zero. |
| `00:A2DF` | `62 81` | `00` | `00:8162` | `00:A2DE` | Wait. |
| `00:A2E7` | `84 B6` | `00` | `00:B684` | `00:A2E6` | Stage palette copy. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:A172` | `032172` | `00:B6C5` | 15 | 2 | 2 | 30 | Stage-relative directory words. This footprint excludes the variable lists. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 39:BFF6

Existing backward selector.

```asm
; Source    M   X   Instruction       Interpretation
39:BFF6   8   8   LDA $0B
39:BFF8   8   8   AND #$F0
39:BFFA   8   8   LSR A
39:BFFB   8   8   LSR A
39:BFFC   8   8   LSR A
39:BFFD   8   8   LSR A             ; Four shifts put the high nibble into bits zero through three.
39:BFFE   8   8   RTS
```

### 39:C04D

Backward crossing.

```asm
; Source    M   X   Instruction       Interpretation
39:C04D  16   8   SEP #$30
39:C04F   8   8   JSR $BFF6         ; Use the upper nibble and join the shared write.
39:C052   8   8   BRA $39:C05A
```

### 39:C054

Forward crossing.

```asm
; Source    M   X   Instruction       Interpretation
39:C054  16   8   SEP #$30
39:C056   8   8   LDA $0B
39:C058   8   8   AND #$0F          ; Use the lower nibble.
39:C05A   8   8   STA $1F1A         ; Store without comparing the previous selection.
39:C05D   8   8   JSL $00B67A       ; Both directions reach this long call.
39:C061   8   8   RTS
```

### 00:A2DE

Near call during stage preparation.

```asm
; Source    M   X   Instruction       Interpretation
00:A2DE   8   8   JSR $8162
00:A2E1   8   8   LDA $0050
00:A2E4   8   8   BNE $00:A2DE      ; Repeat the wait while the status byte is nonzero.
00:A2E6   8   8   JSR $B684         ; D already zero.
00:A2E9   8   8   INC $1E58
00:A2EC   8   8   INC $1E98         ; Increment both camera control bytes after the copy.
```

### 00:B67A

Long wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:B67A   8   8   PHD
00:B67B   8   8   PEA $0000
00:B67E   8   8   PLD               ; Use D zero and save the event pointer on the stack.
00:B67F   8   8   JSR $B684
00:B682   8   8   PLD               ; Restore D. PLD now sets N/Z from the original direct-page word.
00:B683   8   8   RTL               ; C, V and widths survive. X/Y are results, with only the low bytes retained for the event caller.
```

### 00:B684

Common entry.

```asm
; Source    M   X   Instruction       Interpretation
00:B684   8   8   PHP               ; Save P before widening.
00:B685   8   8   REP #$30
00:B687  16  16   STZ $02           ; No extra directory displacement.
00:B689  16  16   BRA $00:B6B1      ; Unconditional skip to $B6B1. The intervening stage tests cannot adjust either reviewed entry.
```

### 00:B68B

Skipped fragment. No caller established.

```asm
; Source    M   X   Instruction       Interpretation
00:B68B  16  16   LDA $1FAE
00:B68E  16  16   AND #$00FF
00:B691  16  16   CMP #$0004
00:B694  16  16   BEQ $00:B6A7      ; Stage four would branch to a separate BIT.
00:B696  16  16   CMP #$0006
00:B699  16  16   BNE $00:B6B1
00:B69B  16  16   BIT $1FC3         ; For stage six, bit 14 of this word would authorize a ten-byte bias.
00:B69E  16  16   BVC $00:B6B1
00:B6A0  16  16   LDA #$000A
00:B6A3  16  16   STA $02           ; Outside the observed $B684 control flow.
00:B6A5  16  16   BRA $00:B6B1
```

### 00:B6A7

Other skipped arm.

```asm
; Source    M   X   Instruction       Interpretation
00:B6A7  16  16   BIT $1FC9         ; Stage-four test of bit 14. No execution credit for either skipped fragment.
00:B6AA  16  16   BVC $00:B6B1
00:B6AC  16  16   LDA #$000A
00:B6AF  16  16   STA $02
```

### 00:B6B1

Two relative directories, one base.

```asm
; Source    M   X   Instruction       Interpretation
00:B6B1  16  16   LDA $1F1A
00:B6B4  16  16   AND #$00FF        ; The helper itself accepts an entire byte. Event callers already masked the selector.
00:B6B7  16  16   ASL A
00:B6B8  16  16   CLC
00:B6B9  16  16   ADC $02
00:B6BB  16  16   STA $00           ; Twice the selector under ordinary entry.
00:B6BD  16  16   LDA $1FAE
00:B6C0  16  16   AND #$00FF
00:B6C3  16  16   ASL A
00:B6C4  16  16   TAY
00:B6C5  16  16   LDA $A172,Y       ; Read a word displacement at $06:A172 plus twice the stage byte. Stages $0B and $0E both provide $008C.
00:B6C8  16  16   CLC
00:B6C9  16  16   ADC $00           ; Add twice the palette selector.
00:B6CB  16  16   TAY
00:B6CC  16  16   LDA $A172,Y       ; Read the list displacement from the same directory base.
00:B6CF  16  16   TAY
00:B6D0  16  16   LDA $A172,Y       ; Source word at list displacement plus three per prior record.
00:B6D3  16  16   CMP #$FFFF
00:B6D6  16  16   BEQ $00:B708      ; $FFFF ends the list before a destination byte is used.
```

### 00:B6D8

One 32-byte copy per descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:B6D8  16  16   STA $10           ; Store the source offset into the low-RAM pointer.
00:B6DA  16  16   LDA #$000C
00:B6DD  16  16   STA $12           ; Store $000C in additional scratch. The actual indirect indexed read uses the bank loaded at $B6EA.
00:B6DF  16  16   LDA $A174,Y       ; The word load overlaps the following record or terminator by one byte. Only the low byte selects a destination.
00:B6E2  16  16   AND #$00FF
00:B6E5  16  16   ASL A             ; Convert from color number to byte displacement.
00:B6E6  16  16   TAX
00:B6E7  16  16   PEA $060C         ; Push $06 then $0C.
00:B6EA  16  16   PLB               ; DBR=$0C also reaches low WRAM.
00:B6EB  16  16   PHY
00:B6EC  16  16   LDA #$0010
00:B6EF  16  16   STA $02           ; Sixteen word iterations.
00:B6F1  16  16   LDY #$0000
00:B6F4  16  16   LDA ($10),Y       ; Read the source word through D+$10.
00:B6F6  16  16   STA $0300,X       ; Write to $0300 plus the current byte offset. The store proceeds even for an unchanged palette selector.
00:B6F9  16  16   INX
00:B6FA  16  16   INX
00:B6FB  16  16   INY
00:B6FC  16  16   INY
00:B6FD  16  16   DEC $02
00:B6FF  16  16   BNE $00:B6F4
00:B701  16  16   PLY               ; Recover the list cursor, then advance by three.
00:B702  16  16   INY
00:B703  16  16   INY
00:B704  16  16   INY
00:B705  16  16   PLB               ; Restore the expected data bank $06 explicitly.
00:B706  16  16   BRA $00:B6D0
```

### 00:B708

Publish once per list.

```asm
; Source    M   X   Instruction       Interpretation
00:B708  16  16   INC $00A1         ; M is still 16. $00FF becomes $0100, changing the full and partial request bytes together.
00:B70B  16  16   PLP               ; Restore incoming flags and widths. B:A=$FFFF. For nonempty lists X ends after the last destination span, Y at the terminator displacement.
```

### 00:B70C

Near return.

```asm
; Source    M   X   Instruction       Interpretation
00:B70C   8   8   RTS               ; The stage caller receives the saved status. The far wrapper still executes PLD.
```

### 08:8079

Existing NMI consumer at $7E:2079.

Executed from `7E:2079` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8079  7E:2079   8  16   LDA $A1
08:807B  7E:207B   8  16   BEQ $08:809A      ; Read only the low byte. Zero skips the full transfer.
08:807D  7E:207D   8  16   STZ $2121
08:8080  7E:2080   8  16   LDA #$22
08:8082  7E:2082   8  16   STA $4301
08:8085  7E:2085   8  16   LDY #$0300        ; Full transfer from $0300.
08:8088  7E:2088   8  16   STY $4302
08:808B  7E:208B   8  16   LDY #$0200        ; 512 bytes.
08:808E  7E:208E   8  16   STY $4305
08:8091  7E:2091   8  16   LDA #$01
08:8093  7E:2093   8  16   STA $420B
08:8096  7E:2096   8  16   STZ $A1
08:8098  7E:2098   8  16   STZ $A2           ; A full transfer also clears the partial flag.
08:809A  7E:209A   8  16   LDA $A2
08:809C  7E:209C   8  16   BEQ $08:80BB      ; Only a nonzero high byte can reach the partial path.
08:809E  7E:209E   8  16   LDA #$90
08:80A0  7E:20A0   8  16   STA $2121
08:80A3  7E:20A3   8  16   LDA #$22
08:80A5  7E:20A5   8  16   STA $4301
08:80A8  7E:20A8   8  16   LDY #$0420        ; Partial transfer from $0420.
08:80AB  7E:20AB   8  16   STY $4302
08:80AE  7E:20AE   8  16   LDY #$0060        ; 96 bytes. This omits the entire observed destination range of the event lists.
08:80B1  7E:20B1   8  16   STY $4305
08:80B4  7E:20B4   8  16   LDA #$01
08:80B6  7E:20B6   8  16   STA $420B
08:80B9  7E:20B9   8  16   STZ $A2
```

## Sources

- `docs/parity/native-code/x3/x3-event-14.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-service-7e2043.md`
- `docs/parity/native-placements/x3.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Triggers/ChangeDynamicPropertyTrigger.cs`
- `XSharp/Engine/IO/JsonLevelLoader.cs`

## Open questions

- Regression. Decode the 49 placements and execute all 98 directions from the actual branch bodies. They select 58 distinct stage/selector pairs and cause 292 descriptor copies counting repeated requests. Check every destination and source in memory. Compare repeated selection with and without bit 14 in the skipped stage-four and stage-six tests.
- ChangeDynamicPropertyTrigger assigns Engine.Palette on either crossing. BaseEngine.SetPackageResources returns early for an unchanged state. JsonLevelLoader.SelectGraphics can choose an alternate layer set based on a weapon, while the native $B684 branch bypasses the adjacent weapon-dependent bias. Confirm the package, stage and any separate inventory-dependent writers before identifying an observable difference.
- The word increment and the distinct NMI paths are verified for synthetic incoming $0000, $00FF and $FFFF. Reaching those wrap cases during gameplay and any transfer actually seen on screen remain open. The list loop has no local range or length check.
