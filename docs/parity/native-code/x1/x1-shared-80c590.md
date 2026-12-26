# X1 — Pause resource load and return, direct VRAM access and the parallel stage preload

X1 USA v1.0, $80:C590 at headerless file offset $004590. The entry at $80:C590 and the inverse at $80:C617 (file offset $004617) share the same saved map, palette shadow and staged resource. Opening saves $1000 bytes from VRAM word $5800 and starts the stage preload before building the menu. Closing restores that map, rebuilds the foreground and waits for three separate statuses in sequence. Each poll yields at least once. The final palette copy covers only the lower half of the shadow. This review follows both calls together because the request started on open is consumed on close.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F7A | 1 | Stage selects the preload and the closing palette. | `80:C5C1`, `80:C642` |
| Low WRAM | $00B3 | 1 | Brightness shadow. Direct INIDISP writes are separate. | `80:C5A0`, `80:C5AA`, `80:C62A` |
| Low WRAM | $00A2 | 1 | Merge map clear bits zero and one. | `80:C5A7` |
| Low WRAM | $0098 | 1 | Resource ID from the first stage list entry. | `80:C5D1`, `80:C5D5` |
| Low WRAM | $00F8 | 2 | Staging destination offset. | `80:C5D9` |
| Low WRAM | $00F4 | 1 | Staging worker pending flag. | `80:C5DB`, `80:C636` |
| Low WRAM | $0040 | 1 | Object group task status. | `80:C64E`, `80:C654` |
| Low WRAM | $0050 | 1 | Background group task status. | `80:C659`, `80:C65F` |
| Low WRAM | $0300 | 256 | Lower half of the palette shadow. Copied in both directions. | `80:C460`, `80:C670` |
| Low WRAM | $0BDB | 1 | Equipped byte before closing cursor commit. | `80:C49A`, `80:C5E8`, `80:C678`, `80:C575` |
| Low WRAM | $1F88 | 17 | Nine high bytes at stride two. Bit six gates the bar, icon and label. The bar uses the low five bits. | `80:CAA7`, `80:CAB1`, `80:CB8A`, `80:CB8E` |
| Low WRAM | $1F80 | 1 | Spare lives for the two digit cells. | `80:CC29` |
| WRAM | $7F:A400 | 4096 | Saved VRAM map. DMA to and from $5800 words. | `80:CDF4`, `80:CDFA`, `80:CE27`, `80:CE2D` |
| WRAM | $7F:C000 | 256 | Palette backup, distinct from the VRAM map. | `80:C460`, `80:C670` |
| Label record | +$00 | 5 | Word destination, word source address in bank $86, byte count. Last load overlaps the following byte. | `80:CBD0`, `80:CBD6`, `80:CBDC`, `80:CBDF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:C498` | `90 C5` | `80` | `80:C590` | `80:C497` | Open. |
| `80:C562` | `17 C6` | `80` | `80:C617` | `80:C561` | Close. |
| `80:C576` | `3E CE` | `80` | `80:CE3E` | `80:C575` | Commit after closing. |
| `80:C5A3` | `DB CD` | `80` | `80:CDDB` | `80:C5A2` | Read VRAM. |
| `80:C5B2` | `01 B3` | `80` | `80:B301` | `80:C5B1` | Staged list. |
| `80:C5BA` | `01 B3` | `80` | `80:B301` | `80:C5B9` | Staged list. |
| `80:C5DC` | `52 B2` | `80` | `80:B252` | `80:C5DB` | Start preload. |
| `80:C5E3` | `11 80 82` | encoded | `82:8011` | `80:C5E2` | Menu palette. |
| `80:C5F4` | `11 80 82` | encoded | `82:8011` | `80:C5F3` | Equipped palette. |
| `80:C602` | `2C CD` | `80` | `80:CD2C` | `80:C601` | Reserve prefix. |
| `80:C605` | `96 CA` | `80` | `80:CA96` | `80:C604` | Weapon bars. |
| `80:C608` | `2F CB` | `80` | `80:CB2F` | `80:C607` | Icons and labels. |
| `80:C60B` | `21 CC` | `80` | `80:CC21` | `80:C60A` | Lives. |
| `80:C611` | `56 CC` | `80` | `80:CC56` | `80:C610` | HP packet. |
| `80:C628` | `0E CE` | `80` | `80:CE0E` | `80:C627` | Restore VRAM. |
| `80:C631` | `84 B5` | `80` | `80:B584` | `80:C630` | Foreground. |
| `80:C63D` | `87 8A` | `80` | `80:8A87` | `80:C63C` | Direct descriptor. |
| `80:C64B` | `11 80 82` | encoded | `82:8011` | `80:C64A` | Stage palette. |
| `80:C64F` | `8B B0` | `80` | `80:B08B` | `80:C64E` | Object group. |
| `80:C65A` | `30 B4` | `80` | `80:B430` | `80:C659` | Background group. |
| `80:C680` | `00 80 82` | encoded | `82:8000` | `80:C67F` | Weapon palette. |
| `80:C688` | `00 80 82` | encoded | `82:8000` | `80:C687` | Additional palette. |
| `80:C68E` | `11 80 82` | encoded | `82:8011` | `80:C68D` | Final palette. |
| `86:F5B7` | `91 F6` | `86` | `86:F691` | `80:C5B1` | Staging list $48. |
| `86:F5C1` | `AF F6` | `86` | `86:F6AF` | `80:C5B9` | Staging list $52. |
| `86:F573` | `F7 F5` | `86` | `86:F5F7` | `80:C5CC` | Stage 0. First resource $1B. |
| `86:8193` | `23 84` | `86` | `86:8423` | `80:C64A` | Closing stage 0 palette. |
| `86:F575` | `FD F5` | `86` | `86:F5FD` | `80:C5CC` | Stage 1. First resource $27. |
| `86:8195` | `28 84` | `86` | `86:8428` | `80:C64A` | Closing stage 1 palette. |
| `86:F577` | `03 F6` | `86` | `86:F603` | `80:C5CC` | Stage 2. First resource $0D. |
| `86:8197` | `2D 84` | `86` | `86:842D` | `80:C64A` | Closing stage 2 palette. |
| `86:F579` | `09 F6` | `86` | `86:F609` | `80:C5CC` | Stage 3. First resource $10. |
| `86:8199` | `32 84` | `86` | `86:8432` | `80:C64A` | Closing stage 3 palette. |
| `86:F57B` | `0F F6` | `86` | `86:F60F` | `80:C5CC` | Stage 4. First resource $0E. |
| `86:819B` | `37 84` | `86` | `86:8437` | `80:C64A` | Closing stage 4 palette. |
| `86:F57D` | `15 F6` | `86` | `86:F615` | `80:C5CC` | Stage 5. First resource $44. |
| `86:819D` | `3C 84` | `86` | `86:843C` | `80:C64A` | Closing stage 5 palette. |
| `86:F57F` | `1B F6` | `86` | `86:F61B` | `80:C5CC` | Stage 6. First resource $60. |
| `86:819F` | `41 84` | `86` | `86:8441` | `80:C64A` | Closing stage 6 palette. |
| `86:F581` | `21 F6` | `86` | `86:F621` | `80:C5CC` | Stage 7. First resource $6E. |
| `86:81A1` | `46 84` | `86` | `86:8446` | `80:C64A` | Closing stage 7 palette. |
| `86:F583` | `27 F6` | `86` | `86:F627` | `80:C5CC` | Stage 8. First resource $0C. |
| `86:81A3` | `4B 84` | `86` | `86:844B` | `80:C64A` | Closing stage 8 palette. |
| `86:F585` | `2D F6` | `86` | `86:F62D` | `80:C5CC` | Stage 9. First resource $91. |
| `86:81A5` | `50 84` | `86` | `86:8450` | `80:C64A` | Closing stage 9 palette. |
| `86:F587` | `2D F6` | `86` | `86:F62D` | `80:C5CC` | Stage 10. First resource $91. |
| `86:81A7` | `55 84` | `86` | `86:8455` | `80:C64A` | Closing stage 10 palette. |
| `86:F589` | `33 F6` | `86` | `86:F633` | `80:C5CC` | Stage 11. First resource $94. |
| `86:81A9` | `5A 84` | `86` | `86:845A` | `80:C64A` | Closing stage 11 palette. |
| `86:F58B` | `39 F6` | `86` | `86:F639` | `80:C5CC` | Stage 12. First resource $95. |
| `86:81AB` | `5F 84` | `86` | `86:845F` | `80:C64A` | Closing stage 12 palette. |
| `86:98C5` | `65 99` | `86` | `86:9965` | `80:C63C` | Restore staged bytes. |
| `86:A116` | `28 A1` | `86` | `86:A128` | `80:CBCC` | Label slot 0. 16 bytes to VRAM word $50E7. |
| `86:A12A` | `55 A1` | `86` | `86:A155` | `80:CBD6` | Label slot 0 transfer source. |
| `86:A118` | `2D A1` | `86` | `86:A12D` | `80:CBCC` | Label slot 1. 14 bytes to VRAM word $5127. |
| `86:A12F` | `65 A1` | `86` | `86:A165` | `80:CBD6` | Label slot 1 transfer source. |
| `86:A11A` | `32 A1` | `86` | `86:A132` | `80:CBCC` | Label slot 2. 16 bytes to VRAM word $5167. |
| `86:A134` | `73 A1` | `86` | `86:A173` | `80:CBD6` | Label slot 2 transfer source. |
| `86:A11C` | `37 A1` | `86` | `86:A137` | `80:CBCC` | Label slot 3. 12 bytes to VRAM word $51A7. |
| `86:A139` | `83 A1` | `86` | `86:A183` | `80:CBD6` | Label slot 3 transfer source. |
| `86:A11E` | `3C A1` | `86` | `86:A13C` | `80:CBCC` | Label slot 4. 14 bytes to VRAM word $50B4. |
| `86:A13E` | `8F A1` | `86` | `86:A18F` | `80:CBD6` | Label slot 4 transfer source. |
| `86:A120` | `41 A1` | `86` | `86:A141` | `80:CBCC` | Label slot 5. 14 bytes to VRAM word $50F4. |
| `86:A143` | `9D A1` | `86` | `86:A19D` | `80:CBD6` | Label slot 5 transfer source. |
| `86:A122` | `46 A1` | `86` | `86:A146` | `80:CBCC` | Label slot 6. 16 bytes to VRAM word $5134. |
| `86:A148` | `AB A1` | `86` | `86:A1AB` | `80:CBD6` | Label slot 6 transfer source. |
| `86:A124` | `4B A1` | `86` | `86:A14B` | `80:CBCC` | Label slot 7. 10 bytes to VRAM word $5174. |
| `86:A14D` | `BB A1` | `86` | `86:A1BB` | `80:CBD6` | Label slot 7 transfer source. |
| `86:A126` | `50 A1` | `86` | `86:A150` | `80:CBCC` | Label slot 8. 16 bytes to VRAM word $51B4. |
| `86:A152` | `C5 A1` | `86` | `86:A1C5` | `80:CBD6` | Label slot 8 transfer source. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:A0F3` | `0320F3` | `80:CA9F` | 9 | 2 | 2 | 18 | Nine bar word destinations, also anchors for the icons. |
| `86:A10D` | `03210D` | `80:CBA0` | 9 | 1 | 2 | 10 | Nine icon bytes. Each masked word load additionally reads the following byte. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:C454

The existing pause handler makes the first of two independent backups. D = $1EC8 and DBR $86.

```asm
; Source    M   X   Instruction       Interpretation
80:C454   8   8   REP #$30
80:C456  16  16   PHB
80:C457  16  16   LDX #$0300        ; Source $00:0300.
80:C45A  16  16   LDY #$C000        ; Destination $7F:C000.
80:C45D  16  16   LDA #$00FF
80:C460  16  16   MVN $00,$7F       ; Copy 256 bytes before either local resource routine.
80:C463  16  16   PLB
```

### 80:C492

The opening call.

```asm
; Source    M   X   Instruction       Interpretation
80:C492   8   8   LDA #$06
80:C494   8   8   STA $1F10
80:C497   8   8   JSR $C590         ; Load the page before initializing the menu cursor.
80:C49A   8   8   LDA $0BDB
80:C49D   8   8   LSR A
80:C49E   8   8   STA $0A           ; Half the equipped byte becomes the initial cursor.
```

### 80:C558

The closing call.

```asm
; Source    M   X   Instruction       Interpretation
80:C558   8   8   STZ $1F11
80:C55B   8   8   STZ $1F12
80:C55E   8   8   STZ $1F10         ; Clear the final display selector.
80:C561   8   8   JSR $C617         ; Restore stage resources before the cursor commit.
80:C564   8   8   LDA $21
80:C566   8   8   ORA #$80
80:C568   8   8   STA $1F24
80:C56B   8   8   STZ $01
80:C56D   8   8   STZ $02
80:C56F   8   8   JSR $C99B         ; Restore HDMA records.
80:C572   8   8   JSR $CA31         ; Bring back the stage display controls.
80:C575   8   8   JSR $CE3E         ; Only here apply the final choice.
```

### 80:C590

Open. M8/X8 and DBR $86. Save DBR, D and P. Binary arithmetic and an active scheduler context are required.

```asm
; Source    M   X   Instruction       Interpretation
80:C590   8   8   PHB
80:C591   8   8   PHD
80:C592   8   8   PHP
80:C593   8   8   REP #$20
80:C595  16   8   LDA #$0000
80:C598  16   8   TCD               ; Use direct page zero for all resource calls.
80:C599  16   8   SEP #$20
80:C59B   8   8   LDA #$80
80:C59D   8   8   STA $2100         ; Force blank immediately.
80:C5A0   8   8   STA $B3           ; Also force it in the brightness shadow during the map read.
80:C5A2   8   8   JSR $CDDB         ; Save VRAM via reverse DMA.
80:C5A5   8   8   LDA #$03
80:C5A7   8   8   TSB $00A2         ; Merge both map clear requests.
80:C5AA   8   8   STZ $B3           ; Set software brightness to zero before waiting.
80:C5AC   8   8   JSR $8100
80:C5AF   8   8   LDY #$48
80:C5B1   8   8   JSR $B301         ; Staged list $48, then an explicit wait.
80:C5B4   8   8   JSR $8100
80:C5B7   8   8   LDY #$52
80:C5B9   8   8   JSR $B301         ; Staged list $52 and another explicit wait.
80:C5BC   8   8   JSR $8100
```

### 80:C5BF

Open starts a stage-specific worker without a local completion poll.

```asm
; Source    M   X   Instruction       Interpretation
80:C5BF   8   8   REP #$20
80:C5C1  16   8   LDA $1F7A
80:C5C4  16   8   AND #$00FF        ; Keep only the stage byte.
80:C5C7  16   8   ASL A
80:C5C8  16   8   ADC #$0004        ; ASL on the masked word clears carry. Use 4 + 2 times the stage.
80:C5CB  16   8   TAY               ; Only low Y is used.
80:C5CC  16   8   LDA $F56F,Y       ; Read the word from the staging directory.
80:C5CF  16   8   STA $10
80:C5D1  16   8   LDA ($10)         ; Read two bytes of that list, then keep just the first.
80:C5D3  16   8   SEP #$20
80:C5D5   8   8   STA $98           ; Resource ID.
80:C5D7   8   8   REP #$20
80:C5D9  16   8   STZ $F8           ; Begin at staging offset zero.
80:C5DB  16   8   JSR $B252         ; Schedule $80:B271. As in x1-shared-80b301 this sets $F4 pending.
80:C5DE  16   8   SEP #$30
```

### 80:C5E0

Open proceeds to menu resources.

```asm
; Source    M   X   Instruction       Interpretation
80:C5E0   8   8   LDY #$F8
80:C5E2   8   8   JSL $828011       ; Palette selector $F8.
80:C5E6   8   8   REP #$30
80:C5E8  16  16   LDA $0BDB
80:C5EB  16  16   AND #$00FF
80:C5EE  16  16   CLC
80:C5EF  16  16   ADC #$0100        ; Add the equipped even byte to $0100.
80:C5F2  16  16   TAY
80:C5F3  16  16   JSL $828011       ; Use the word selector.
80:C5F7  16  16   SEP #$30
80:C5F9   8   8   JSR $8100         ; Wait, then force hardware blank once more.
80:C5FC   8   8   LDA #$80
80:C5FE   8   8   STA $2100
80:C601   8   8   JSR $CD2C         ; Queue both halves for the contiguous reserve prefix.
80:C604   8   8   JSR $CA96         ; Direct weapon bar writes.
80:C607   8   8   JSR $CB2F         ; Base transfers, each eligible icon and label, then the fixed icon.
80:C60A   8   8   JSR $CC21         ; Direct lives digit writes.
80:C60D   8   8   JSR $8100         ; Fifth explicit opening wait outside the staged helpers.
80:C610   8   8   JSR $CC56         ; Append HP only after this yield.
80:C613   8   8   PLP               ; Restore P first.
```

### 80:C614

Open return.

```asm
; Source    M   X   Instruction       Interpretation
80:C614   8   8   PLD               ; Restore D.
80:C615   8   8   PLB               ; Restore DBR, setting N and clearing Z for $86. Other saved flags survive. A, X and Y are scratch.
80:C616   8   8   RTS
```

### 80:C617

Close. The same M8/X8, DBR $86 and caller D. Protect DBR, D and P, then set D zero.

```asm
; Source    M   X   Instruction       Interpretation
80:C617   8   8   PHB
80:C618   8   8   PHD
80:C619   8   8   PHP
80:C61A   8   8   REP #$20
80:C61C  16   8   LDA #$0000
80:C61F  16   8   TCD
80:C620  16   8   SEP #$30
80:C622   8   8   LDA #$80
80:C624   8   8   STA $2100         ; Force blank.
80:C627   8   8   JSR $CE0E         ; Write back the saved map before the first wait.
80:C62A   8   8   STZ $00B3         ; Software brightness zero.
80:C62D   8   8   JSR $8100
80:C630   8   8   JSR $B584         ; Rebuild the foreground from the already restored scroll position.
80:C633   8   8   JSR $8100         ; Wait at least once before reading $F4.
80:C636   8   8   LDA $F4
80:C638   8   8   BNE $80:C633      ; Stay while the open-time stage preload is pending.
80:C63A   8   8   LDY #$00
80:C63C   8   8   JSR $8A87         ; Direct selector zero appends $2E00 bytes from $7F:0000 to VRAM word $1100.
80:C63F   8   8   JSR $8100         ; Yield after this request.
```

### 80:C642

Close continues with stage and group programs.

```asm
; Source    M   X   Instruction       Interpretation
80:C642   8   8   LDA $1F7A
80:C645   8   8   ASL A
80:C646   8   8   CLC
80:C647   8   8   ADC #$60          ; Palette selector $60 plus twice the stage.
80:C649   8   8   TAY
80:C64A   8   8   JSL $828011
80:C64E   8   8   JSR $B08B         ; Schedule the current object group.
80:C651   8   8   JSR $8100
80:C654   8   8   LDA $0040         ; Read $40 only after the wait.
80:C657   8   8   BNE $80:C651      ; Do not schedule the background until the object status clears.
80:C659   8   8   JSR $B430         ; Schedule the background group.
80:C65C   8   8   JSR $8100
80:C65F   8   8   LDA $0050         ; Read $50 only after the wait.
80:C662   8   8   BNE $80:C65C      ; Repeat until zero.
```

### 80:C664

Restore the lower palette half. Then request the remaining palette programs.

```asm
; Source    M   X   Instruction       Interpretation
80:C664   8   8   REP #$30
80:C666  16  16   PHB
80:C667  16  16   LDX #$C000
80:C66A  16  16   LDY #$0300
80:C66D  16  16   LDA #$00FF
80:C670  16  16   MVN $7F,$00       ; Copy $7F:C000..C0FF to $00:0300..03FF. The move sets DBR to zero.
80:C673  16  16   PLB               ; Restore $86 before the loaders.
80:C674  16  16   SEP #$30
80:C676   8   8   LDX #$10
80:C678   8   8   LDA $0BDB
80:C67B   8   8   CLC
80:C67C   8   8   ADC #$40          ; Weapon offset is still the pre-commit value.
80:C67E   8   8   TAY
80:C67F   8   8   JSL $828000       ; Palette at displacement $10.
80:C683   8   8   LDX #$20
80:C685   8   8   LDY #$1C
80:C687   8   8   JSL $828000       ; Selector $1C at displacement $20.
80:C68B   8   8   LDY #$A0
80:C68D   8   8   JSL $828011       ; Finally $A0 with no added displacement.
80:C691   8   8   PLP               ; Restore the saved P.
```

### 80:C692

Close return.

```asm
; Source    M   X   Instruction       Interpretation
80:C692   8   8   PLD
80:C693   8   8   PLB               ; As on opening, N/Z describe the restored bank $86. M8/X8, D = $1EC8 and saved C/V return.
80:C694   8   8   RTS               ; The caller still has to restore the other display state.
```

### 80:CDDB

Map backup at file offset $004DDB. Channel zero reads VRAM during forced blank.

```asm
; Source    M   X   Instruction       Interpretation
80:CDDB   8   8   LDA #$80
80:CDDD   8   8   STA $2115         ; Increment after the high byte.
80:CDE0   8   8   LDA #$39
80:CDE2   8   8   STA $4301         ; VRAM read ports $2139 and $213A.
80:CDE5   8   8   LDA #$7F
80:CDE7   8   8   STA $4304
80:CDEA   8   8   LDA #$81
80:CDEC   8   8   STA $4300         ; Reverse direction, mode one.
80:CDEF   8   8   REP #$20
80:CDF1  16   8   LDA #$A400
80:CDF4  16   8   STA $4302         ; Destination $7F:A400.
80:CDF7  16   8   LDA #$1000
80:CDFA  16   8   STA $4305         ; Set 4096 bytes.
80:CDFD  16   8   LDA #$5800
80:CE00  16   8   STA $2116         ; VRAM word $5800.
80:CE03  16   8   SEP #$20
80:CE05   8   8   LDA $213A         ; Read the high port before enabling channel zero.
80:CE08   8   8   LDA #$01
80:CE0A   8   8   STA $420B         ; Issue one DMA request.
80:CE0D   8   8   RTS
```

### 80:CE0E

Inverse map transfer at file offset $004E0E.

```asm
; Source    M   X   Instruction       Interpretation
80:CE0E   8   8   LDA #$80
80:CE10   8   8   STA $2115
80:CE13   8   8   LDA #$18
80:CE15   8   8   STA $4301         ; Write ports $2118 and $2119.
80:CE18   8   8   LDA #$7F
80:CE1A   8   8   STA $4304
80:CE1D   8   8   LDA #$01
80:CE1F   8   8   STA $4300         ; Forward direction, mode one.
80:CE22   8   8   REP #$20
80:CE24  16   8   LDA #$A400
80:CE27  16   8   STA $4302         ; Same $7F:A400 buffer as the source.
80:CE2A  16   8   LDA #$1000
80:CE2D  16   8   STA $4305         ; Same byte count.
80:CE30  16   8   LDA #$5800
80:CE33  16   8   STA $2116         ; Same word address.
80:CE36  16   8   SEP #$20
80:CE38   8   8   LDA #$01
80:CE3A   8   8   STA $420B         ; Issue without a read-port access.
80:CE3D   8   8   RTS
```

### 80:CA96

Weapon bars. M8/X8, D zero. Nine even indices in descending order, including the extra slot at $1F98.

```asm
; Source    M   X   Instruction       Interpretation
80:CA96   8   8   LDX #$10          ; Start at displacement $10.
80:CA98   8   8   LDA #$80
80:CA9A   8   8   STA $2115
80:CA9D   8   8   REP #$20
80:CA9F  16   8   LDA $A0F3,X
80:CAA2  16   8   STA $2116         ; Write the address before checking availability.
80:CAA5  16   8   SEP #$20
80:CAA7   8   8   LDA $1F88,X
80:CAAA   8   8   BIT #$40          ; Require bit six.
80:CAAC   8   8   BNE $80:CAB1
80:CAAE   8   8   JMP $CB25         ; Skip the entire bar for a missing entry.
```

### 80:CAB1

Full bar cells.

```asm
; Source    M   X   Instruction       Interpretation
80:CAB1   8   8   AND #$1F          ; Keep only five bits of the packed high byte.
80:CAB3   8   8   CMP #$1D
80:CAB5   8   8   BCC $80:CAB9
80:CAB7   8   8   LDA #$1C          ; Cap values 29..31 to 28.
80:CAB9   8   8   STA $00
80:CABB   8   8   LDY #$07
80:CABD   8   8   STY $02           ; Seven cells to fill.
80:CABF   8   8   LSR A
80:CAC0   8   8   LSR A
80:CAC1   8   8   BEQ $80:CAD9      ; If no full cells, arrive at SEP already narrow.
80:CAC3   8   8   STA $04
80:CAC5   8   8   LDA $02
80:CAC7   8   8   SEC
80:CAC8   8   8   SBC $04
80:CACA   8   8   STA $02           ; Remaining main cells after the full portion.
80:CACC   8   8   LDY $04
80:CACE   8   8   REP #$20
80:CAD0  16   8   LDA #$2887
80:CAD3  16   8   STA $2118         ; Write $2887 once per full group of four.
80:CAD6  16   8   DEY
80:CAD7  16   8   BNE $80:CAD3
```

### 80:CAD9

Partial and empty cells. Entry from the full loop is M16. The zero-full branch enters M8. SEP normalizes both.

```asm
; Source    M   X   Instruction       Interpretation
80:CAD9  16   8   SEP #$20
80:CADB   8   8   LDA $00
80:CADD   8   8   AND #$03          ; Remainder modulo four.
80:CADF   8   8   BEQ $80:CAF5
80:CAE1   8   8   DEC $02           ; Charge one cell for a partial.
80:CAE3   8   8   REP #$20
80:CAE5  16   8   AND #$00FF
80:CAE8  16   8   STA $00
80:CAEA  16   8   LDA #$2883
80:CAED  16   8   CLC
80:CAEE  16   8   ADC $00
80:CAF0  16   8   STA $2118         ; Write $2883 plus the remainder.
80:CAF3  16   8   SEP #$20
80:CAF5   8   8   LDA $02
80:CAF7   8   8   BEQ $80:CB06      ; A completely full bar skips the empty loop.
80:CAF9   8   8   REP #$20
80:CAFB  16   8   LDY $02
80:CAFD  16   8   LDA #$2883
80:CB00  16   8   STA $2118         ; Pad the remaining cells with $2883.
80:CB03  16   8   DEY
80:CB04  16   8   BNE $80:CB00
```

### 80:CB06

Bar caps. REP normalizes either incoming M width.

```asm
; Source    M   X   Instruction       Interpretation
80:CB06  16   8   REP #$20
80:CB08  16   8   LDA $A0F3,X
80:CB0B  16   8   DEC A
80:CB0C  16   8   STA $2116         ; Word preceding the first main cell.
80:CB0F  16   8   LDA #$2882
80:CB12  16   8   STA $2118         ; Left cap $2882.
80:CB15  16   8   LDA $A0F3,X
80:CB18  16   8   CLC
80:CB19  16   8   ADC #$0007        ; Word following the seven cells.
80:CB1C  16   8   STA $2116
80:CB1F  16   8   LDA #$6882
80:CB22  16   8   STA $2118         ; Right cap $6882.
```

### 80:CB25

Step to the next slot. The disabled path arrives with M8 and the cap path with M16.

```asm
; Source    M   X   Instruction       Interpretation
80:CB25  16   8   SEP #$20          ; Normalize to byte A.
80:CB27   8   8   DEX
80:CB28   8   8   DEX
80:CB29   8   8   BMI $80:CB2E      ; Finish when X wraps to $FE.
80:CB2B   8   8   JMP $CA9D         ; Otherwise process the next lower offset.
```

### 80:CB2E

Bar return.

```asm
; Source    M   X   Instruction       Interpretation
80:CB2E   8   8   RTS               ; X = $FE, M8/X8.
```

### 80:CB2F

Two fixed requests precede the ownership loop.

```asm
; Source    M   X   Instruction       Interpretation
80:CB2F   8   8   LDA #$80
80:CB31   8   8   STA $2115
80:CB34   8   8   LDA #$85
80:CB36   8   8   STA $4304
80:CB39   8   8   LDA #$18
80:CB3B   8   8   STA $4301
80:CB3E   8   8   LDA #$01
80:CB40   8   8   STA $4300         ; Mode one to VRAM.
80:CB43   8   8   REP #$20
80:CB45  16   8   LDA #$8000
80:CB48  16   8   STA $4302
80:CB4B  16   8   LDA #$0010
80:CB4E  16   8   STA $4305
80:CB51  16   8   LDA #$50A7
80:CB54  16   8   STA $2116
80:CB57  16   8   SEP #$20
80:CB59   8   8   LDA #$01
80:CB5B   8   8   STA $420B         ; Request 16 bytes from $85:8000 to word $50A7.
80:CB5E   8   8   LDA #$85
80:CB60   8   8   STA $4304
80:CB63   8   8   LDA #$18
80:CB65   8   8   STA $4301
80:CB68   8   8   LDA #$01
80:CB6A   8   8   STA $4300
80:CB6D   8   8   REP #$20
80:CB6F  16   8   LDA #$8010
80:CB72  16   8   STA $4302
80:CB75  16   8   LDA #$0012
80:CB78  16   8   STA $4305
80:CB7B  16   8   LDA #$50C6
80:CB7E  16   8   STA $2116
80:CB81  16   8   SEP #$20
80:CB83   8   8   LDA #$01
80:CB85   8   8   STA $420B         ; Request 18 bytes from $85:8010 to word $50C6.
```

### 80:CB88

Icon cells, descending offsets $10..0.

```asm
; Source    M   X   Instruction       Interpretation
80:CB88   8   8   LDX #$10
80:CB8A   8   8   LDA $1F88,X
80:CB8D   8   8   ASL A
80:CB8E   8   8   ASL A             ; Second shift moves original bit six into carry.
80:CB8F   8   8   BCC $80:CBF8      ; Skip both icon and label on a clear bit.
80:CB91   8   8   TXA
80:CB92   8   8   LSR A
80:CB93   8   8   TAY               ; Y = slot number.
80:CB94   8   8   REP #$20
80:CB96  16   8   LDA $A0F3,X
80:CB99  16   8   SEC
80:CB9A  16   8   SBC #$0023        ; Top pair starts $23 words before its bar.
80:CB9D  16   8   STA $2116
80:CBA0  16   8   LDA $A10D,Y       ; Read a word, use only the low byte as the icon index.
80:CBA3  16   8   AND #$00FF
80:CBA6  16   8   ORA #$1400
80:CBA9  16   8   STA $2118
80:CBAC  16   8   INC A
80:CBAD  16   8   STA $2118         ; Second icon cell is one greater.
80:CBB0  16   8   LDA $A0F3,X
80:CBB3  16   8   DEC A
80:CBB4  16   8   DEC A
80:CBB5  16   8   DEC A
80:CBB6  16   8   STA $2116         ; Lower pair starts three words before the bar.
80:CBB9  16   8   LDA $A10D,Y
80:CBBC  16   8   AND #$00FF
80:CBBF  16   8   CLC
80:CBC0  16   8   ADC #$1410        ; Add $1410 to the icon byte.
80:CBC3  16   8   STA $2118
80:CBC6  16   8   INC A
80:CBC7  16   8   STA $2118
```

### 80:CBCA

Label record from the bank-$86 word directory. Y widens to address it.

```asm
; Source    M   X   Instruction       Interpretation
80:CBCA  16   8   REP #$10
80:CBCC  16  16   LDA $A116,X       ; X remains the even slot displacement.
80:CBCF  16  16   TAY
80:CBD0  16  16   LDA $0000,Y       ; Word destination at +0.
80:CBD3  16  16   STA $2116
80:CBD6  16  16   LDA $0002,Y       ; Source low word at +2.
80:CBD9  16  16   STA $4302
80:CBDC  16  16   LDA $0004,Y       ; Word load at +4. Keep only the byte length.
80:CBDF  16  16   AND #$00FF
80:CBE2  16  16   STA $4305
80:CBE5  16  16   SEP #$20
80:CBE7   8  16   LDA #$86
80:CBE9   8  16   STA $4304         ; Fixed bank $86.
80:CBEC   8  16   LDA #$18
80:CBEE   8  16   STA $4301
80:CBF1   8  16   LDA #$01
80:CBF3   8  16   STA $420B         ; Execute the label DMA before reducing the slot offset.
80:CBF6   8  16   SEP #$10
80:CBF8   8   8   DEX
80:CBF9   8   8   DEX
80:CBFA   8   8   BPL $80:CB8A      ; Continue down to zero.
```

### 80:CBFC

Fixed icon after the last label.

```asm
; Source    M   X   Instruction       Interpretation
80:CBFC   8   8   REP #$20
80:CBFE  16   8   LDA #$50A4
80:CC01  16   8   STA $2116         ; Top pair at word $50A4.
80:CC04  16   8   LDA #$14A0
80:CC07  16   8   STA $2118
80:CC0A  16   8   INC A
80:CC0B  16   8   STA $2118
80:CC0E  16   8   LDA #$50C4
80:CC11  16   8   STA $2116         ; Bottom pair at $50C4.
80:CC14  16   8   LDA #$14B0
80:CC17  16   8   STA $2118
80:CC1A  16   8   INC A
80:CC1B  16   8   STA $2118
80:CC1E  16   8   SEP #$20          ; Restore byte A.
80:CC20   8   8   RTS
```

### 80:CC21

Lives.

```asm
; Source    M   X   Instruction       Interpretation
80:CC21   8   8   LDA #$80
80:CC23   8   8   STA $2115
80:CC26   8   8   LDA #$E0
80:CC28   8   8   CLC
80:CC29   8   8   ADC $1F80         ; Low byte of $E0 plus spare lives.
80:CC2C   8   8   TAX
80:CC2D   8   8   REP #$20
80:CC2F  16   8   LDA #$5AD9
80:CC32  16   8   STA $2116         ; Top cell at word $5AD9.
80:CC35  16   8   TXA
80:CC36  16   8   AND #$00FF
80:CC39  16   8   ORA #$0800
80:CC3C  16   8   STA $2118         ; Attributes $0800.
80:CC3F  16   8   LDA #$5AF9
80:CC42  16   8   STA $2116         ; Second row, word $5AF9.
80:CC45  16   8   TXA
80:CC46  16   8   AND #$00FF
80:CC49  16   8   CLC
80:CC4A  16   8   ADC #$0010        ; Tile displacement $10.
80:CC4D  16   8   ORA #$0800
80:CC50  16   8   STA $2118
80:CC53  16   8   SEP #$20          ; M8/X8 for the next wait.
80:CC55   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-pause-open.md`
- `docs/parity/native-code/x1/x1-shared-808bcb.md`
- `docs/parity/native-code/x1/x1-shared-809ec3.md`
- `docs/parity/native-code/x1/x1-shared-80b301.md`
- `docs/parity/native-code/x1/x1-service-80b087.md`
- `docs/parity/native-code/x1/x1-service-80b42c.md`
- `docs/parity/native-code/x1/x1-service-80b58d.md`
- `docs/parity/native-code/x1/x1-service-828011.md`
- `docs/parity/native-code/x1/x1-sub-tanks.md`
- `docs/parity/native-code/x1/x1-shared-809f0f.md`
- `tools/parity/native_notes/x1-shared-80c9ae.json`
- `tools/parity/native_notes/x1-shared-80cc56.json`
- `tools/parity/native_notes/x1-shared-808aea.json`
- `docs/parity/native-code/x2/x2-pause-open.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/native-pause-menus.md`
- `docs/parity/pause-menus/native-resource-restore.json`
- `docs/parity/pause-menus/x1-restore-contexts.csv`
- `tools/PauseMenuExtractor/Program.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharpShared/Engine/Menus/X1PauseMenuRaster.cs`
- `XSharpShared/Engine/Menus/NativePauseMenuClock.cs`
- `tools/parity/test_x1_bank80_services.py`

## Open questions

- Regression case. Drive the three closing waits independently. Delay each status for a different number of waits and verify that no later request overtakes it. Seed the saved lower palette and a sentinel above it. Check the 256-byte copy before the later palette calls. Compare all nine bar lengths and label requests for sparse and full inventories.
- BaseEngine.EnsureNativePauseClock selects a measured workload by stage, object and background. The 140 normal X1 contexts in x1-restore-contexts.csv repeat twice, with restoration at 24..54 and fade-in one later. The poll sites explain why a constant return delay is insufficient. X2 and X3 use different timing defaults. The saved 131 X3 contexts range from 45 through 71.
- X1PauseMenuRaster and PauseMenuExtractor use the same bar, icon and label anchors. The raster always displays the extra slot with energy 28. The ROM tests even that ninth high byte and clamps its low five bits. The normal $DC00 refill agrees. A different raw value is a synthetic distinction until live reachability is established.
- The probes record CPU requests and selected status changes. The $213A read, VRAM latch, DMA completion and worker timing require device-level observation. The existing resource timings concern controlled transactions, not full-stage parity.
