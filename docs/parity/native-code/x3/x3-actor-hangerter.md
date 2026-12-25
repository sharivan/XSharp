# X3 — Hangerter, the Intro scene owner and the suspended Chimera

Static US X3 SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. Stage 01 has one ordinary type 3 ID $4C, index 61 at (3744,1876), source $3C:D32C. Its fixed vehicle starts at (3744,1908). The linked hanger is created by Intro type 0 ID $16, index 77 at (6128,679), source $3C:D0AF. The item instead uses a fixed (6272,560) anchor. After the scene gates and a 60-dispatch countdown it allocates actor $62 then $4C, both subtype 1, in separate $40-byte enemy slots. The owner polls the hanger's active byte, then advances fixed-slot action $0CCA by two. The hangers share a death write to $0CCB, but only vehicle type zero follows the Chimera unlock table. Type one has its own state-4 dispatcher using $0CCA. Bank $06 is assumed for the common actor table and hitboxes, consistent with the supplied X3 review. The dispatch words below use the local program bank.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Hangerter enemy slot, $0D18 + $40 * i, i = 0..14 | +$01 | 1 | Even mode displacement. Active 2 becomes pending destruction 4. | `05:C5CB`, `05:C633`, `05:C697` |
| Hangerter enemy slot, $0D18 + $40 * i, i = 0..14 | +$0A | 1 | Enemy ID $4C. Doubled for dispatch and indexed as (ID - 1) * 5 for stats. | `00:DD20`, `03:BD5E`, `02:E160` |
| Hangerter enemy slot, $0D18 + $40 * i, i = 0..14 | +$0B | 1 | Zero for the placed form. Nonzero selects the linked branch. | `05:C5DC`, `05:C5F3`, `05:C649`, `05:C671`, `03:BD63` |
| Hangerter enemy slot, $0D18 + $40 * i, i = 0..14 | +$0C | 2 | Ordinary event backlink or linked partner WRAM address. The lethal test reads only the partner's low header byte. | `03:BD74`, `05:C677`, `05:C67B` |
| Hangerter enemy slot, $0D18 + $40 * i, i = 0..14 | +$0E | 1 | Prior submission byte. Dispatch clears bit 7 before weapon processing. | `00:DD1E` |
| Hangerter enemy slot, $0D18 + $40 * i, i = 0..14 | +$10 | 1 | Flags cached from +$11 at entry and merged on active updates. | `05:C5F1`, `05:C659` |
| Hangerter enemy slot, $0D18 + $40 * i, i = 0..14 | +$12 | 1 | Layer 4 for ordinary or 0 for linked. | `05:C5F9`, `05:C622` |
| Hangerter enemy slot, $0D18 + $40 * i, i = 0..14 | +$20 | 2 | Near shape address $CC8C, interpreted in data bank $06. | `05:C62D` |
| Hangerter enemy slot, $0D18 + $40 * i, i = 0..14 | +$27 | 1 | Current HP, initialized to 5 and restored from the cache on a protected lethal hit. | `02:E187`, `05:C624`, `05:C682` |
| Hangerter enemy slot, $0D18 + $40 * i, i = 0..14 | +$36 | 1 | Linked spawn health cache, independent of nonlethal damage. | `05:C626`, `05:C680` |
| Intro item slot, $1518 + $30 * i, i = 0..15 | +$00 | 1 | Bit 7 allows this owner through the restricted item pass. | `03:BBA5`, `00:DACA` |
| Intro item slot, $1518 + $30 * i, i = 0..15 | +$02 | 1 | Even step offset in a nine-word table. | `03:BBC5`, `03:BCC0`, `03:BCD4` |
| Intro item slot, $1518 + $30 * i, i = 0..15 | +$26 | 1 | Backup of the scene byte $1F18. | `03:BC8A`, `03:BCEE` |
| Intro item slot, $1518 + $30 * i, i = 0..15 | +$27 | 2 | Address returned by the partner allocation, copied into the hanger link. | `03:BD4C`, `03:BD72` |
| Intro item slot, $1518 + $30 * i, i = 0..15 | +$29 | 2 | Address returned by the hanger allocation, polled by the owner. | `03:BD77`, `03:BCCB` |
| Intro item slot, $1518 + $30 * i, i = 0..15 | +$2B | 1 | Countdown in owner updates, initialized to 60. | `03:BCA8`, `03:BCB2` |
| Fixed WRAM slot $0CC8 | +$00 | 1 | Fixed slot activity. The two initialization paths modify it differently. | `05:C5FB`, `03:BC12`, `03:BCE3` |
| Fixed WRAM slot $0CC8 | +$01 | 1 | Outer mode. Type one uses mode 4 in the Intro owner sequence. | `05:C604`, `03:BC17`, `03:A822` |
| Fixed WRAM slot $0CC8 | +$02 | 1 | Action byte selected independently of +3. The scene owner increments it twice when the hanger slot is inactive. | `05:C609`, `03:BC1A`, `03:BCD6`, `03:BCD9`, `03:AD0F` |
| Fixed WRAM slot $0CC8 | +$03 | 1 | Step set to 4 by either dying hanger. Ordinary action $2C uses it directly. | `05:C60C`, `05:C69C`, `03:95DA` |
| Fixed WRAM slot $0CC8 | +$0A | 1 | Fixed type. Zero selects Ride Armor and one selects the scene controller. | `05:C5FE`, `08:B8DC`, `00:DA44` |
| Low WRAM | +$1FD7 | 1 | Model ownership bit 0. Checked at hanger initialization, committed on vehicle release. | `05:C5E0`, `03:9606` |
| Bank $06 | +$E405 | 5 | Actor row at $E28E + 5 * $4B. Group $46, lookup $49, contact 1, HP 5, receiver 2. | `02:E17F`, `02:E184`, `02:E189`, `02:E18E`, `02:E193` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FAC7` | `83 FC` | `00` | `00:FC83` | `00:DD24` | Byte offset $98 in the program-bank word table at $FA2F. Hangerter. |
| `00:FAF3` | `F1 FC` | `00` | `00:FCF1` | `00:DD24` | Byte offset $C4 in the program-bank word table at $FA2F. Actor $62. |
| `00:F4C1` | `18 F5` | `00` | `00:F518` | `00:DB04` | Byte offset $26 in the program-bank word table at $F49B. Item $13. |
| `00:F4C3` | `18 F5` | `00` | `00:F518` | `00:DB04` | Byte offset $28 in the program-bank word table at $F49B. Item $14. |
| `00:F4C5` | `18 F5` | `00` | `00:F518` | `00:DB04` | Byte offset $2A in the program-bank word table at $F49B. Item $15. |
| `00:F4C7` | `18 F5` | `00` | `00:F518` | `00:DB04` | Byte offset $2C in the program-bank word table at $F49B. Item $16. |
| `05:C5D0` | `DC C5` | `05` | `05:C5DC` | `05:C5CD` | Byte offset $00 in the program-bank word table at $C5D0. Setup. |
| `05:C5D2` | `49 C6` | `05` | `05:C649` | `05:C5CD` | Byte offset $02 in the program-bank word table at $C5D0. Active. |
| `05:C5D4` | `9A C6` | `05` | `05:C69A` | `05:C5CD` | Byte offset $04 in the program-bank word table at $C5D0. Destruction. |
| `05:C5D6` | `3D C6` | `05` | `05:C63D` | `05:C5CD` | Byte offset $06 in the program-bank word table at $C5D0. Return. |
| `05:C5D8` | `3E C6` | `05` | `05:C63E` | `05:C5CD` | Byte offset $08 in the program-bank word table at $C5D0. Alternate active entry. |
| `05:C5DA` | `44 C6` | `05` | `05:C644` | `05:C5CD` | Byte offset $0A in the program-bank word table at $C5D0. Shared reaction. |
| `03:BB9D` | `A3 BB` | `03` | `03:BBA3` | `03:BB9A` | Byte offset $00 in the program-bank word table at $BB9D. Proxy setup. |
| `03:BB9F` | `C5 BB` | `03` | `03:BBC5` | `03:BB9A` | Byte offset $02 in the program-bank word table at $BB9D. Scene steps. |
| `03:BBA1` | `7C BD` | `03` | `03:BD7C` | `03:BB9A` | Byte offset $04 in the program-bank word table at $BB9D. Retire. |
| `03:BBCA` | `DC BB` | `03` | `03:BBDC` | `03:BBC7` | Byte offset $00 in the program-bank word table at $BBCA. Admission. |
| `03:BBCC` | `06 BC` | `03` | `03:BC06` | `03:BBC7` | Byte offset $02 in the program-bank word table at $BBCA. Prepare slot. |
| `03:BBCE` | `53 BC` | `03` | `03:BC53` | `03:BBC7` | Byte offset $04 in the program-bank word table at $BBCA. Wait for pass. |
| `03:BBD0` | `6D BC` | `03` | `03:BC6D` | `03:BBC7` | Byte offset $06 in the program-bank word table at $BBCA. Wait for status. |
| `03:BBD2` | `7E BC` | `03` | `03:BC7E` | `03:BBC7` | Byte offset $08 in the program-bank word table at $BBCA. Save scene byte. |
| `03:BBD4` | `9D BC` | `03` | `03:BC9D` | `03:BBC7` | Byte offset $0A in the program-bank word table at $BBCA. Arm countdown. |
| `03:BBD6` | `B2 BC` | `03` | `03:BCB2` | `03:BBC7` | Byte offset $0C in the program-bank word table at $BBCA. Claim both children. |
| `03:BBD8` | `C9 BC` | `03` | `03:BCC9` | `03:BBC7` | Byte offset $0E in the program-bank word table at $BBCA. Poll hanger. |
| `03:BBDA` | `E3 BC` | `03` | `03:BCE3` | `03:BBC7` | Byte offset $10 in the program-bank word table at $BBCA. Restore scene. |
| `00:DA71` | `75 DA` | `00` | `00:DA75` | `00:DA48` | Byte offset $00 in the program-bank word table at $DA71. Ride Armor. |
| `00:DA73` | `7A DA` | `00` | `00:DA7A` | `00:DA48` | Byte offset $02 in the program-bank word table at $DA71. Alternate controller. |
| `03:9417` | `6F 94` | `03` | `03:946F` | `03:9405` | Byte offset $02 in the program-bank word table at $9415. Active armor. |
| `03:9542` | `DA 95` | `03` | `03:95DA` | `03:94EA` | Byte offset $2C in the program-bank word table at $9516. Suspension. |
| `03:95DF` | `E5 95` | `03` | `03:95E5` | `03:95DC` | Byte offset $00 in the program-bank word table at $95DF. Hold setup. |
| `03:95E1` | `FA 95` | `03` | `03:95FA` | `03:95DC` | Byte offset $02 in the program-bank word table at $95DF. Hold. |
| `03:95E3` | `FB 95` | `03` | `03:95FB` | `03:95DC` | Byte offset $04 in the program-bank word table at $95DF. Release. |
| `03:A82B` | `0F AD` | `03` | `03:AD0F` | `03:A824` | Byte offset $04 in the program-bank word table at $A827. Scene mode. |
| `03:AD14` | `26 AD` | `03` | `03:AD26` | `03:AD11` | Byte offset $00 in the program-bank word table at $AD14. Setup. |
| `03:AD16` | `60 AD` | `03` | `03:AD60` | `03:AD11` | Byte offset $02 in the program-bank word table at $AD14. Wait. |
| `03:AD18` | `70 AD` | `03` | `03:AD70` | `03:AD11` | Byte offset $04 in the program-bank word table at $AD14. Resume. |
| `08:B7B8` | `FF B7` | `08` | `08:B7FF` | `08:B7B3` | Byte offset $02 in the program-bank word table at $B7B6. Select partner subtype. |
| `08:B823` | `AD B8` | `08` | `08:B8AD` | `08:B805` | Byte offset $0A in the program-bank word table at $B819. Placed partner setup branch. |
| `00:FC84` | `C9 C5 05` | encoded | `05:C5C9` | `00:FC83` | Enemy body. |
| `00:F519` | `98 BB 03` | encoded | `03:BB98` | `00:F518` | Intro owner. |
| `00:FCF2` | `B1 B7 08` | encoded | `08:B7B1` | `00:FCF1` | Actor $62. |
| `05:C5EC` | `5C E1 02` | encoded | `02:E15C` | `05:C5EB` | Actor profile. |
| `05:C65E` | `74 CB 04` | encoded | `04:CB74` | `05:C65D` | Weapon scan. |
| `05:C654` | `17 D9 02` | encoded | `02:D917` | `05:C653` | Rearm. |
| `05:C6C0` | `E0 D6 04` | encoded | `04:D6E0` | `05:C6BF` | Explosion. |
| `03:BD24` | `A7 D8 02` | encoded | `02:D8A7` | `03:BD23` | First enemy claim. |
| `03:BD54` | `A7 D8 02` | encoded | `02:D8A7` | `03:BD53` | Second enemy claim. |
| `00:DA76` | `ED 93 03` | encoded | `03:93ED` | `00:DA75` | Ride Armor. |
| `00:DA7B` | `22 A8 03` | encoded | `03:A822` | `00:DA7A` | Alternate controller. |
| `03:BCC3` | `21 BD` | `03` | `03:BD21` | `03:BCC2` | Create the linked partner. |
| `03:BCC6` | `51 BD` | `03` | `03:BD51` | `03:BCC5` | Create the hanger. |
| `05:C6AA` | `C0 D9 02` | encoded | `02:D9C0` | `05:C6A9` | Fragment attempt 1. |
| `05:C6B0` | `C0 D9 02` | encoded | `02:D9C0` | `05:C6AF` | Fragment attempt 2. |
| `05:C6B6` | `C0 D9 02` | encoded | `02:D9C0` | `05:C6B5` | Fragment attempt 3. |
| `05:C6BC` | `C0 D9 02` | encoded | `02:D9C0` | `05:C6BB` | Fragment attempt 4. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D9BE

Choose the item pass before scanning enemies.

```asm
; Source    M   X   Instruction       Interpretation
00:D9BE   8   8   LDX $1F28         ; This byte also gates the Intro owner's first substate.
00:D9C1   8   8   BEQ $00:D9C8      ; Zero selects the regular item loop.
00:D9C3   8   8   JSR $DAC2         ; Nonzero selects the restricted item loop.
00:D9C6   8   8   BRA $00:D9CB      ; Both branches rejoin at the enemy-pass selector.
```

### 00:D9C8

Distinguish the later enemy gate from the item gate.

```asm
; Source    M   X   Instruction       Interpretation
00:D9C8   8   8   JSR $DAA0         ; Regular item scan.
00:D9CB   8   8   LDA $1F27         ; $1F27 selects the separate enemy pass.
00:D9CE   8   8   BEQ $00:D9D5      ; Zero branches to the regular enemy scan at $00:D9D5.
00:D9D0   8   8   JSR $DCE2         ; The alternate enemy pass can skip controllers with a clear active high bit.
00:D9D3   8   8   BRA $00:D9D8      ; Continue after the enemy pass.
```

### 00:DAC2

Keep the marked scene item active during restricted dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DAC2   8   8   REP #$20
00:DAC4  16   8   LDA #$1518        ; The item pool begins at $1518 and advances by $30 to the exclusive bound $1818.
00:DAC7  16   8   TCD
00:DAC8  16   8   SEP #$30          ; Force byte A and indexes per item.
00:DACA   8   8   LDA $00
00:DACC   8   8   BEQ $00:DADD      ; Skip an empty item.
00:DACE   8   8   BPL $00:DAD5      ; A clear high bit skips the item controller in this pass.
00:DAD0   8   8   JSR $DAFA         ; The owner sets bit 7 at $03:BBA5. Its callback enters after the position copies.
00:DAD3   8   8   BRA $00:DADD      ; Advance the item loop.
```

### 00:DAF0

Index the item table with twice the item ID.

```asm
; Source    M   X   Instruction       Interpretation
00:DAF0   8   8   REP #$20
00:DAF2  16   8   LDA $05
00:DAF4  16   8   STA $22           ; Save the prior integer X on a regular pass.
00:DAF6  16   8   LDA $08
00:DAF8  16   8   STA $24           ; Save the prior integer Y.
00:DAFA  16   8   SEP #$20          ; Normalize A to 8. Restricted dispatch can enter with M8 here.
00:DAFC   8   8   LDA #$80
00:DAFE   8   8   TRB $0E           ; Clear submission bit 7 before calling the item.
00:DB00   8   8   LDA $0A
00:DB02   8   8   ASL A             ; The stage 00 item ID $16 becomes offset $2C.
00:DB03   8   8   TAX
00:DB04   8   8   JMP ($F49B,X)     ; Four adjacent words point to the same scene owner.
```

### 00:F518

Enter the Intro scene owner.

```asm
; Source    M   X   Instruction       Interpretation
00:F518   8   8   JSL $03BB98       ; Item IDs $13 through $16 share this wrapper. The stage 00 stream uses $16.
00:F51C   8   8   RTS
```

### 00:DD10

Select the enemy controller by byte ID.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22           ; Keep the prior integer X.
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24           ; Keep the prior integer Y.
00:DD1A  16   8   SEP #$20          ; Regular entry restores byte A. The restricted path enters here with byte A.
00:DD1C   8   8   LDA #$80
00:DD1E   8   8   TRB $0E           ; Clear only bit 7, leaving the low submission bit available to the weapon scan.
00:DD20   8   8   LDA $0A
00:DD22   8   8   ASL A             ; ID $4C becomes $98 and $62 becomes $C4.
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Select a bank-zero word using a byte index.
```

### 00:FC83

Enter the Hangerter body.

```asm
; Source    M   X   Instruction       Interpretation
00:FC83   8   8   JSL $05C5C9       ; Both ordinary and scene-created variants enter this long call.
00:FC87   8   8   RTS
```

### 00:FCF1

Enter the partner's controller.

```asm
; Source    M   X   Instruction       Interpretation
00:FCF1   8   8   JSL $08B7B1       ; Placed and scene-created $62 actors share this entry, then branch on subtype.
00:FCF5   8   8   RTS
```

### 05:C5C9

Select one of six hanger mode words.

```asm
; Source    M   X   Instruction       Interpretation
05:C5C9   8   8   SEP #$30          ; Establish byte widths independently of the caller.
05:C5CB   8   8   LDX $01           ; Read the raw mode displacement.
05:C5CD   8   8   JMP ($C5D0,X)     ; Even values $00..$0A address six local words. The controller supplies no range guard.
```

### 05:C5DC

Suppress the ordinary placement when Chimera is already acquired.

```asm
; Source    M   X   Instruction       Interpretation
05:C5DC   8   8   LDA $0B
05:C5DE   8   8   BNE $05:C5EB      ; Every nonzero subtype skips the ownership test.
05:C5E0   8   8   LDA $1FD7
05:C5E3   8   8   BIT #$01          ; Test only bit 0. Other owned models do not suppress this hanger.
05:C5E5   8   8   BEQ $05:C5EB      ; Clear ownership proceeds to initialization.
05:C5E7   8   8   JML $02D928       ; Plain retirement bypasses event rearming and all vehicle writes.
```

### 05:C5EB

Initialize the body and prepare the fixed vehicle for subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
05:C5EB   8   8   JSL $02E15C       ; Load the five-byte stats record through the common initializer, returning M8/X8.
05:C5EF   8   8   LDA $11
05:C5F1   8   8   STA $10           ; Keep the loaded display flags for future restoration.
05:C5F3   8   8   LDA $0B
05:C5F5   8   8   BNE $05:C620      ; A linked hanger branches around the entire fixed-slot initialization.
05:C5F7   8   8   LDA #$04
05:C5F9   8   8   STA $12           ; Ordinary layer field is 4.
05:C5FB   8   8   INC $0CC8         ; Increment the fixed active byte directly. There is no allocator call or occupancy branch here.
05:C5FE   8   8   STZ $0CD2         ; Type zero selects the Ride Armor controller.
05:C601   8   8   STZ $0CFC         ; Clear fixed slot +$34.
05:C604   8   8   STZ $0CC9         ; Request initial mode zero.
05:C607   8   8   LDA #$2C
05:C609   8   8   STA $0CCA         ; Install action $2C, the suspended path.
05:C60C   8   8   STZ $0CCB         ; Clear the vehicle action step.
05:C60F   8   8   REP #$21          ; Clear carry and widen A to compute integer coordinates.
05:C611  16   8   LDA $08
05:C613  16   8   ADC #$0020
05:C616  16   8   STA $0CD0         ; Place vehicle Y 32 pixels below the body.
05:C619  16   8   LDA $05
05:C61B  16   8   STA $0CCD         ; Copy the hanger's integer X.
05:C61E  16   8   BRA $05:C628      ; Join shape setup with A still wide.
```

### 05:C620

Preserve the linked variant's original health.

```asm
; Source    M   X   Instruction       Interpretation
05:C620   8   8   LDA #$00
05:C622   8   8   STA $12           ; Set the linked layer field to zero.
05:C624   8   8   LDA $27
05:C626   8   8   STA $36           ; Save spawn HP from +$27 for a later lethal hit.
```

### 05:C628

Install the native shape and enter the stationary state.

```asm
; Source    M   X   Instruction       Interpretation
05:C628   8   8   REP #$20          ; Normalize A to 16 bits. Ordinary entry is already wide and linked entry is byte-sized.
05:C62A  16   8   LDA #$CC8C
05:C62D  16   8   STA $20           ; Word $CC8C points to the shape in bank $06. Center (0,3) with radii (24,9).
05:C62F  16   8   SEP #$20
05:C631   8   8   LDA #$02
05:C633   8   8   STA $01           ; Mode $02 selects the active body.
05:C635   8   8   STZ $02           ; Clear the secondary byte.
05:C637   8   8   LDA #$00
05:C639   8   8   JML $04B967       ; Tail-call selector zero with byte registers.
```

### 05:C63D

Return unchanged in mode $06.

```asm
; Source    M   X   Instruction       Interpretation
05:C63D   8   8   RTL               ; This mode has no local side effects.
```

### 05:C63E

Enter the normal body path from mode $08.

```asm
; Source    M   X   Instruction       Interpretation
05:C63E   8   8   LDA #$02
05:C640   8   8   STA $02           ; Set +$02 to 2. This does not replace the +$01 mode.
05:C642   8   8   BRA $05:C649      ; Resume the same checks as mode $02.
```

### 05:C644

Delegate mode $0A to the shared reaction service.

```asm
; Source    M   X   Instruction       Interpretation
05:C644   8   8   JSL $02DDF6       ; The special mode calls the common service and returns. Its external writer was not identified.
05:C648   8   8   RTL
```

### 05:C649

Rearm only the ordinary placement on leaving the larger window.

```asm
; Source    M   X   Instruction       Interpretation
05:C649   8   8   LDA $0B
05:C64B   8   8   BNE $05:C657      ; Linked +$0C holds another enemy address. Bypass the ordinary row operation.
05:C64D   8   8   JSL $02D58A       ; Compare integer positions relative to the camera with a 64-pixel margin.
05:C651   8   8   BCC $05:C657      ; Carry clear retains X in [-64,320) and Y in [-64,288).
05:C653   8   8   JML $02D917       ; Out of range clears a linked event marker through $02:D917 before freeing the body.
```

### 05:C657

Resolve weapons using the previous submission before updating the display.

```asm
; Source    M   X   Instruction       Interpretation
05:C657   8   8   SEP #$10          ; Ensure byte indexes.
05:C659   8   8   LDA $10
05:C65B   8   8   TSB $11           ; OR saved flags into +$11 without discarding other bits.
05:C65D   8   8   JSL $04CB74       ; The weapon service reads +$0E before this dispatch submits. No ordinary player-damage call appears here.
05:C661   8   8   BEQ $05:C669      ; A zero result proceeds directly to submission.
05:C663   8   8   BMI $05:C671      ; Negative enters the lethal test.
05:C665   8   8   LDA #$0E
05:C667   8   8   TRB $11           ; A surviving hit clears mask $0E. A restored linked hit rejoins at $05:C665 with X16. These operations use no index.
05:C669   8   8   JSL $02D636       ; Submit in the smaller 32-pixel window.
05:C66D   8   8   JML $04B94A       ; Advance selector timing even when hidden. A restored linked hit can retain X16 on the hidden return.
```

### 05:C671

Restore health only when a lethal hit finds an active linked slot.

```asm
; Source    M   X   Instruction       Interpretation
05:C671   8   8   LDA $0B
05:C673   8   8   BEQ $05:C695      ; Ordinary placement takes the pending-death branch directly.
05:C675   8   8   REP #$10          ; Widen X for the complete WRAM address.
05:C677   8  16   LDX $0C
05:C679   8  16   BEQ $05:C686      ; A null link takes the missing-partner path.
05:C67B   8  16   LDA $0000,X       ; Read just the active byte. There is no type, generation or health comparison.
05:C67E   8  16   BEQ $05:C686      ; A zero byte behaves like a null link.
05:C680   8  16   LDA $36
05:C682   8  16   STA $27           ; Replace HP with the full saved byte, not the value immediately before this hit.
05:C684   8  16   BRA $05:C665      ; Continue into surviving-hit handling, including normal submission and clock advancement.
```

### 05:C686

Post two scene requests only after losing the linked partner.

```asm
; Source    M   X   Instruction       Interpretation
05:C686   8  16   LDY #$0001        ; Use word index Y = 1 as the shared argument.
05:C689   8  16   LDA #$F6
05:C68B   8  16   JSL $00856D       ; First request. The wrapper preserves indexes and status.
05:C68F   8  16   LDA #$F1
05:C691   8  16   JSL $00856D       ; Second request with the same argument. No playback semantics are inferred.
```

### 05:C695

Defer destruction to the next dispatch.

```asm
; Source    M   X   Instruction       Interpretation
05:C695   8   8   LDA #$04
05:C697   8   8   STA $01           ; Mode $04 bypasses submission and animation now. The linked path enters X16 and ordinary entry uses X8.
05:C699   8   8   RTL               ; Return without releasing in this update.
```

### 05:C69A

Signal the fixed slot before four debris attempts and the explosion.

```asm
; Source    M   X   Instruction       Interpretation
05:C69A   8   8   LDA #$04
05:C69C   8   8   STA $0CCB         ; Both variants write 4 to fixed slot +3. This is unconditional even if the body never created a Chimera.
05:C69F   8   8   LDA #$02
05:C6A1   8   8   STA $0000         ; Supply layer value 2 for each fragment.
05:C6A4   8   8   STZ $0001         ; Clear the orientation XOR byte.
05:C6A7   8   8   LDA #$01
05:C6A9   8   8   JSL $02D9C0       ; Request selector 1. No carry check follows.
05:C6AD   8   8   LDA #$02
05:C6AF   8   8   JSL $02D9C0       ; Request selector 2 regardless of the previous allocation.
05:C6B3   8   8   LDA #$03
05:C6B5   8   8   JSL $02D9C0       ; Request selector 3.
05:C6B9   8   8   LDA #$04
05:C6BB   8   8   JSL $02D9C0       ; Request selector 4. The common helper restores caller widths.
05:C6BF   8   8   JSL $04D6E0       ; Request an explosion from the remaining small slots.
05:C6C3   8   8   JML $02D928       ; Plain cleanup. This path does not perform a drop roll.
```

### 02:E158

Allow an item to request enemy stats without changing its ID.

```asm
; Source    M   X   Instruction       Interpretation
02:E158   8   8   REP #$30          ; Widen both registers while preserving the low byte supplied by the scene owner.
02:E15A  16  16   BRA $02:E162      ; Skip the enemy ID load and join at the common mask.
```

### 02:E15C

Load the five-byte Hangerter profile.

```asm
; Source    M   X   Instruction       Interpretation
02:E15C   8   8   REP #$30          ; Widen registers on the normal enemy entry.
02:E15E  16  16   STZ $30           ; Clear the reaction word on this entry.
02:E160  16  16   LDA $0A
02:E162  16  16   AND #$00FF        ; Mask the subtype out of the enemy ID word. The alternate entry uses the low input byte.
02:E165  16  16   DEC A             ; Subtract one from $4C.
02:E166  16  16   STA $0000
02:E169  16  16   ASL A
02:E16A  16  16   ASL A
02:E16B  16  16   CLC
02:E16C  16  16   ADC $0000         ; Two shifts plus the original index give 5 * 75 = $0177.
02:E16F  16  16   STA $0000
02:E172  16  16   TAX
02:E173  16  16   STZ $1A           ; Zero both speed words and the following acceleration word.
02:E175  16  16   STZ $1C
02:E177  16  16   STZ $1E
02:E179  16  16   SEP #$20
02:E17B   8  16   LDA #$02
02:E17D   8  16   STA $01           ; Set mode 2.
02:E17F   8  16   LDA $E290,X       ; With DBR $06 the contact byte comes from $06:E407.
02:E182   8  16   STA $26
02:E184   8  16   LDA $E291,X
02:E187   8  16   STA $27           ; Initialize HP to 5.
02:E189   8  16   LDA $E292,X
02:E18C   8  16   STA $28           ; Install receiver 2.
02:E18E   8  16   LDA $E28E,X
02:E191   8  16   STA $16           ; Install group $46.
02:E193   8  16   LDA $E28F,X       ; Use row +1 as the mapping index $49.
02:E196   8  16   XBA
02:E197   8  16   LDA #$00
02:E199   8  16   XBA
02:E19A   8  16   TAX
02:E19B   8  16   LDA $7F8200,X
02:E19F   8  16   STA $18           ; Copy the indexed mapping byte.
02:E1A1   8  16   LDA $7F8300,X
02:E1A5   8  16   STA $11           ; Install the indexed flags later saved by the hanger.
02:E1A7   8  16   STZ $10           ; Clear the flags cache until the actor fills it.
02:E1A9   8  16   SEP #$30          ; Return in M8/X8.
02:E1AB   8   8   RTL
```

### 03:BB98

Select the scene owner's outer mode.

```asm
; Source    M   X   Instruction       Interpretation
03:BB98   8   8   LDX $01
03:BB9A   8   8   JMP ($BB9D,X)     ; Use the item's +1 byte to index three local words.
```

### 03:BBA3

Make the Intro item a proxy at a fixed position.

```asm
; Source    M   X   Instruction       Interpretation
03:BBA3   8   8   LDA #$80
03:BBA5   8   8   TSB $00           ; Set bit 7 to remain eligible during restricted item dispatch.
03:BBA7   8   8   LDA #$4C
03:BBA9   8   8   JSL $02E158       ; Load profile $4C through the alternate initializer. The item retains ID $16 at +$0A.
03:BBAD   8   8   REP #$20
03:BBAF  16   8   LDA #$1880
03:BBB2  16   8   STA $05           ; Replace the placement's X with $1880, or 6272.
03:BBB4  16   8   LDA #$0230
03:BBB7  16   8   STA $08           ; Replace Y with $0230, or 560.
03:BBB9  16   8   SEP #$20
03:BBBB   8   8   LDA #$00
03:BBBD   8   8   JSL $04B967       ; Start selector zero.
03:BBC1   8   8   JML $02D636       ; Submit the proxy before the two enemies exist.
```

### 03:BBC5

Dispatch the nine scene steps.

```asm
; Source    M   X   Instruction       Interpretation
03:BBC5   8   8   LDX $02
03:BBC7   8   8   JMP ($BBCA,X)     ; Use +2 directly as an even byte offset from $00 to $10.
```

### 03:BBDC

Gate the scene on the player and the item pass.

```asm
; Source    M   X   Instruction       Interpretation
03:BBDC   8   8   REP #$20
03:BBDE  16   8   LDA $09DD
03:BBE1  16   8   CMP #$17DE
03:BBE4  16   8   BMI $03:BBF9      ; For local stage coordinates the sign of player X minus $17DE blocks smaller X.
03:BBE6  16   8   LDA $09E0
03:BBE9  16   8   CMP #$02C0
03:BBEC  16   8   BPL $03:BBF9      ; Require player Y below $02C0 numerically.
03:BBEE  16   8   SEP #$20
03:BBF0   8   8   LDA $1F28
03:BBF3   8   8   BEQ $03:BBF9      ; The item must also observe $1F28 nonzero.
03:BBF5   8   8   INC $02
03:BBF7   8   8   INC $02           ; Advance +2 by two on success.
03:BBF9   8   8   SEP #$20          ; Normalize A after both word-comparison exits.
03:BBFB   8   8   JSR $BD07         ; Reload the profile fields through $03:BD07.
03:BBFE   8   8   JSL $04B94A       ; Advance the proxy clock.
03:BC02   8   8   JML $02D636       ; Submit on both waiting and transition updates.
```

### 03:BD07

Refresh the proxy profile by its fixed record offset.

```asm
; Source    M   X   Instruction       Interpretation
03:BD07   8   8   REP #$30
03:BD09  16  16   LDA #$004C
03:BD0C  16  16   DEC A
03:BD0D  16  16   STA $0000
03:BD10  16  16   ASL A
03:BD11  16  16   ASL A
03:BD12  16  16   CLC
03:BD13  16  16   ADC $0000         ; Compute 5 * ($4C - 1) independently of the item's actual ID.
03:BD16  16  16   STA $0000
03:BD19  16  16   TAX
03:BD1A  16  16   SEP #$20
03:BD1C   8  16   JSL $02E17F       ; Join the common field loads with A8 and X16, bypassing the velocity and mode setup.
03:BD20   8  16   RTS
```

### 03:BC06

Prepare the separate fixed-slot scene before either enemy allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:BC06   8   8   INC $02
03:BC08   8   8   INC $02           ; Advance to the wait for $1F28 to clear.
03:BC0A   8   8   LDA $09E9
03:BC0D   8   8   AND #$31
03:BC0F   8   8   STA $0CD9         ; Seed fixed-slot flags from player bits $31.
03:BC12   8   8   DEC $0CC8         ; Decrement $0CC8. A zero byte becomes $FF, but the prior value is not checked here.
03:BC15   8   8   LDA #$04
03:BC17   8   8   STA $0CC9         ; Select fixed-slot mode 4. This routine does not write the type at $0CD2.
03:BC1A   8   8   STZ $0CCA         ; Clear the fixed-slot action.
03:BC1D   8   8   STZ $0CCB         ; Clear its step.
03:BC20   8   8   REP #$30
03:BC22  16  16   LDA $05
03:BC24  16  16   STA $0CCD         ; Copy the proxy X.
03:BC27  16  16   LDA $08
03:BC29  16  16   CLC
03:BC2A  16  16   ADC #$0020
03:BC2D  16  16   STA $0CD0         ; Copy the proxy Y plus 32, giving 592.
03:BC30  16  16   LDA $11
03:BC32  16  16   AND #$000E
03:BC35  16  16   CLC
03:BC36  16  16   ADC #$0002
03:BC39  16  16   TSB $0CD9         ; Merge flags with a word TSB.
03:BC3C  16  16   SEC
03:BC3D  16  16   SBC #$0002
03:BC40  16  16   ASL A
03:BC41  16  16   ASL A
03:BC42  16  16   ASL A
03:BC43  16  16   TAX
03:BC44  16  16   LDY #$0100
03:BC47  16  16   JSL $01804A       ; Invoke the setup service with word registers. Its saved status is restored on return.
03:BC4B  16  16   JSL $04B94A       ; Advance the proxy clock.
03:BC4F  16  16   JML $02D636       ; Tail-call submission.
```

### 03:BC53

Wait for the item-pass flag to clear.

```asm
; Source    M   X   Instruction       Interpretation
03:BC53   8   8   LDA $1F28
03:BC56   8   8   BNE $03:BC65      ; While nonzero, repeat the normal clock and submission tail.
03:BC58   8   8   INC $02
03:BC5A   8   8   INC $02           ; Advance to step 6.
03:BC5C   8   8   LDA #$01
03:BC5E   8   8   TSB $1F5F         ; Set global bit 0.
03:BC61   8   8   JSL $04D0E8       ; Request the shared player transition.
03:BC65   8   8   JSL $04B94A
03:BC69   8   8   JML $02D636       ; Submit the owner.
```

### 03:BC6D

Wait for a nonzero scene status.

```asm
; Source    M   X   Instruction       Interpretation
03:BC6D   8   8   LDA $0040
03:BC70   8   8   BEQ $03:BC76      ; Zero repeats the step.
03:BC72   8   8   INC $02
03:BC74   8   8   INC $02           ; Advance to 8 when $0040 is nonzero.
03:BC76   8   8   JSL $04B94A
03:BC7A   8   8   JML $02D636       ; Continue proxy submission.
```

### 03:BC7E

Save and replace the scene byte after status clears.

```asm
; Source    M   X   Instruction       Interpretation
03:BC7E   8   8   LDA $0040
03:BC81   8   8   BNE $03:BC95      ; Nonzero continues waiting.
03:BC83   8   8   INC $02
03:BC85   8   8   INC $02           ; Advance to step $0A.
03:BC87   8   8   LDA $1F18
03:BC8A   8   8   STA $26           ; Cache the previous $1F18 byte at owner +$26.
03:BC8C   8   8   LDA #$0D
03:BC8E   8   8   STA $1F18         ; Install value $0D.
03:BC91   8   8   JSL $00B1DC       ; Call the shared scene service.
03:BC95   8   8   JSL $04B94A
03:BC99   8   8   JML $02D636       ; Submit the owner.
```

### 03:BC9D

Start the countdown only once the scene status is clear.

```asm
; Source    M   X   Instruction       Interpretation
03:BC9D   8   8   LDA $0040
03:BCA0   8   8   BNE $03:BCAA      ; Wait if $0040 is nonzero.
03:BCA2   8   8   INC $02
03:BCA4   8   8   INC $02           ; Enter step $0C.
03:BCA6   8   8   LDA #$3C
03:BCA8   8   8   STA $2B           ; Set +$2B to 60. The decrement begins on the next owner update.
03:BCAA   8   8   JSL $04B94A
03:BCAE   8   8   JML $02D636       ; Keep submitting the proxy.
```

### 03:BCB2

Count down proxy updates.

```asm
; Source    M   X   Instruction       Interpretation
03:BCB2   8   8   DEC $2B
03:BCB4   8   8   BEQ $03:BCBE      ; Zero switches to the two allocations without another proxy submission.
03:BCB6   8   8   JSL $04B94A       ; Advance while waiting.
03:BCBA   8   8   JML $02D636       ; Submit only on nonzero countdown.
```

### 03:BCBE

Attempt both enemy claims in the same owner update.

```asm
; Source    M   X   Instruction       Interpretation
03:BCBE   8   8   INC $02
03:BCC0   8   8   INC $02           ; Advance to the hanger poll before either call.
03:BCC2   8   8   JSR $BD21         ; Try subtype-one actor $62 first.
03:BCC5   8   8   JSR $BD51         ; Try subtype-one hanger $4C without testing the first call's result.
03:BCC8   8   8   RTL               ; No retry transition appears here.
```

### 03:BD21

Find an enemy slot for the partner.

```asm
; Source    M   X   Instruction       Interpretation
03:BD21   8   8   SEP #$30
03:BD23   8   8   JSL $02D8A7       ; The allocator changes X from byte to word and returns success in Z.
```

### 03:BD27

Stage a partner at a camera-relative position.

```asm
; Source    M   X   Instruction       Interpretation
03:BD27   8  16   BNE $03:BD4E      ; Failure leaves the owner's +$27 unchanged.
03:BD29   8  16   INC $0000,X       ; Increment the slot's active byte.
03:BD2C   8  16   LDA #$62
03:BD2E   8  16   STA $000A,X       ; Write ID $62.
03:BD31   8  16   LDA #$01
03:BD33   8  16   STA $000B,X       ; Install subtype 1, distinct from the placed subtype-zero actor.
03:BD36   8  16   REP #$20
03:BD38  16  16   LDA $1E5D
03:BD3B  16  16   CLC
03:BD3C  16  16   ADC #$00B0
03:BD3F  16  16   STA $0005,X       ; Store camera X plus 176.
03:BD42  16  16   LDA $1E60
03:BD45  16  16   CLC
03:BD46  16  16   ADC #$0050
03:BD49  16  16   STA $0008,X       ; Store camera Y plus 80.
03:BD4C  16  16   STX $27           ; Save the 16-bit partner address at owner +$27.
```

### 03:BD4E

Return from the first allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:BD4E  16  16   SEP #$30          ; Success enters M16 and failure M8. Normalize both to M8/X8.
03:BD50   8   8   RTS
```

### 03:BD51

Search the same pool for the hanger.

```asm
; Source    M   X   Instruction       Interpretation
03:BD51   8   8   SEP #$30
03:BD53   8   8   JSL $02D8A7       ; A successful first call has already claimed its slot.
```

### 03:BD57

Link the second child to the first.

```asm
; Source    M   X   Instruction       Interpretation
03:BD57   8  16   BNE $03:BD79      ; Failure does not initialize owner +$29.
03:BD59   8  16   INC $0000,X       ; Activate the second slot.
03:BD5C   8  16   LDA #$4C
03:BD5E   8  16   STA $000A,X       ; Install ID $4C.
03:BD61   8  16   LDA #$01
03:BD63   8  16   STA $000B,X       ; Nonzero subtype bypasses ordinary vehicle setup and offscreen rearming.
03:BD66   8  16   REP #$20
03:BD68  16  16   LDA $05
03:BD6A  16  16   STA $0005,X       ; Copy the proxy's integer X.
03:BD6D  16  16   LDA $08
03:BD6F  16  16   STA $0008,X       ; Copy its integer Y.
03:BD72  16  16   LDA $27
03:BD74  16  16   STA $000C,X       ; Copy owner +$27 to hanger +$0C. The source is a WRAM address, not the partner's HP.
03:BD77  16  16   STX $29           ; Save the hanger address separately at owner +$29.
```

### 03:BD79

Restore the item caller's widths.

```asm
; Source    M   X   Instruction       Interpretation
03:BD79  16  16   SEP #$30          ; Normalize success M16/X16 and failure M8/X16.
03:BD7B   8   8   RTS
```

### 02:D8A7

Allocate from the fifteen enemy slots.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7   8   8   REP #$30          ; Force word A and indexes.
02:D8A9  16  16   LDX #$0D18        ; Begin at $0D18.
02:D8AC  16  16   LDA $0000,X
02:D8AF  16  16   BEQ $02:D8C1      ; A zero word, covering both active and mode, signals a free slot.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance $40 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8
02:D8BA  16  16   BCC $02:D8AC      ; Stop at exclusive $10D8. The last base is $1098.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; Failure returns A = 1, Z clear, X16.
02:D8C0   8  16   RTL
```

### 02:D8C1

Expose a free address without claiming it.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z and M8, retaining the 16-bit X address.
02:D8C3   8  16   RTL
```

### 03:BCC9

Wait for the actual hanger slot to become inactive.

```asm
; Source    M   X   Instruction       Interpretation
03:BCC9   8   8   REP #$10
03:BCCB   8  16   LDX $29           ; Load the word at owner +$29. This poll has no separate null guard.
03:BCCD   8  16   LDA $0000,X
03:BCD0   8  16   BNE $03:BCE2      ; A nonzero active byte keeps the owner waiting. Pending death alone does not advance the scene.
03:BCD2   8  16   INC $02
03:BCD4   8  16   INC $02           ; Move to step $10 after observing inactivity.
03:BCD6   8  16   INC $0CCA
03:BCD9   8  16   INC $0CCA         ; Two byte increments advance the fixed slot's action at $0CCA, independently of the hanger's store at $0CCB.
03:BCDC   8  16   INC $1F45         ; Increment the first shared counter.
03:BCDF   8  16   INC $1F4F         ; Increment the second shared counter.
03:BCE2   8  16   RTL
```

### 03:BCE3

Wait for the fixed slot to finish before restoring the scene.

```asm
; Source    M   X   Instruction       Interpretation
03:BCE3   8   8   LDA $0CC8
03:BCE6   8   8   BNE $03:BD06      ; Any nonzero $0CC8 delays restoration.
03:BCE8   8   8   LDA #$04
03:BCEA   8   8   STA $01           ; Schedule outer mode 4.
03:BCEC   8   8   STZ $02           ; Clear the inner step.
03:BCEE   8   8   LDA $26
03:BCF0   8   8   STA $1F18         ; Restore the cached scene byte.
03:BCF3   8   8   JSL $00B1DC       ; Reapply the shared service.
03:BCF7   8   8   DEC $1F45         ; Balance the first increment.
03:BCFA   8   8   DEC $1F4F         ; Balance the second increment.
03:BCFD   8   8   JSL $04D169       ; Issue the shared player-side request.
03:BD01   8   8   LDA #$01
03:BD03   8   8   TRB $1F5F         ; Clear global bit 0 set on entry.
03:BD06   8   8   RTL
```

### 03:BD7C

Retire the owner.

```asm
; Source    M   X   Instruction       Interpretation
03:BD7C   8   8   JML $02D928       ; Outer mode 4 uses plain cleanup.
```

### 08:B7B1

Select the partner's mode.

```asm
; Source    M   X   Instruction       Interpretation
08:B7B1   8   8   LDX $01
08:B7B3   8   8   JMP ($B7B6,X)     ; The active mode uses offset 2.
```

### 08:B7FF

Separate the placed actor from its subtype-one counterpart.

```asm
; Source    M   X   Instruction       Interpretation
08:B7FF   8   8   LDA $0B
08:B801   8   8   BNE $08:B808      ; The new subtype-one partner skips this table for $08:B808.
08:B803   8   8   LDX $02
08:B805   8   8   JMP ($B819,X)     ; Only subtype zero selects the branch at $08:B8AD through this table.
```

### 08:B808

Use a second table for the linked partner.

```asm
; Source    M   X   Instruction       Interpretation
08:B808   8   8   JSL $02DF64       ; Advance the shared flash timer.
08:B80C   8   8   LDA $37
08:B80E   8   8   BNE $08:B814      ; Retain the current receiver during the active countdown.
08:B810   8   8   LDA $39
08:B812   8   8   STA $28           ; Otherwise restore the cached receiver.
08:B814   8   8   LDX $02
08:B816   8   8   JMP ($B977,X)     ; Select a separate bank-eight substate table.
```

### 08:B8AD

Identify an earlier conditional source of fixed-slot type one.

```asm
; Source    M   X   Instruction       Interpretation
08:B8AD   8   8   JSL $04B94A       ; Advance the placed partner's script.
08:B8B1   8   8   BIT $0F
08:B8B3   8   8   BVC $08:B905      ; Skip setup without marker bit 6.
08:B8B5   8   8   JSL $02D8DE       ; Request a separate slot through $02:D8DE, returning M8/X16.
```

### 08:B8B9

Install the alternate fixed-slot type on successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
08:B8B9   8  16   BNE $08:B905      ; Failure bypasses all fixed-slot changes.
08:B8BB   8  16   INC $0000,X       ; Activate the separate object.
08:B8BE   8  16   LDA #$80
08:B8C0   8  16   STA $000B,X
08:B8C3   8  16   LDA #$1C
08:B8C5   8  16   STA $000A,X       ; Set ID $1C with parameter $80.
08:B8C8   8  16   LDA $11
08:B8CA   8  16   STA $0011,X
08:B8CD   8  16   LDA $16
08:B8CF   8  16   STA $0016,X
08:B8D2   8  16   LDA $18
08:B8D4   8  16   STA $0018,X
08:B8D7   8  16   INC $0CC8         ; Increment fixed-slot activity.
08:B8DA   8  16   LDA #$01
08:B8DC   8  16   STA $0CD2         ; Install type 1 at $0CD2. The later item initialization leaves this byte untouched.
08:B8DF   8  16   LDA #$02
08:B8E1   8  16   STA $0CC9         ; Select fixed-slot mode 2 here.
08:B8E4   8  16   STZ $0CCA         ; Clear action.
08:B8E7   8  16   STZ $0CCB         ; Clear step.
08:B8EA   8  16   STX $0CD4         ; Retain the allocated address.
08:B8ED   8  16   REP #$20
08:B8EF  16  16   TDC
08:B8F0  16  16   STA $0CE6         ; Retain the current direct page in the fixed record.
08:B8F3  16  16   LDA $05
08:B8F5  16  16   CLC
08:B8F6  16  16   ADC #$FFE8
08:B8F9  16  16   STA $0005,X       ; Place the allocated object 24 pixels to the left.
08:B8FC  16  16   LDA $08
08:B8FE  16  16   CLC
08:B8FF  16  16   ADC #$0004
08:B902  16  16   STA $0008,X       ; Place it four pixels down.
```

### 08:B905

Normalize partner callbacks after the allocation branch.

```asm
; Source    M   X   Instruction       Interpretation
08:B905  16  16   SEP #$30          ; Success arrives M16/X16. Failure and absent marker reach this instruction with byte A.
08:B907   8   8   BIT $0F
08:B909   8   8   BPL $08:B915      ; No end marker means submit without a substate change.
08:B90B   8   8   INC $02
08:B90D   8   8   INC $02           ; Advance two byte positions.
08:B90F   8   8   LDA #$01
08:B911   8   8   JSL $04B967       ; Install the next selector.
08:B915   8   8   JML $02D636       ; Submit the partner.
```

### 00:DA3B

Dispatch the fixed slot by type.

```asm
; Source    M   X   Instruction       Interpretation
00:DA3B   8   8   LDA $0CC8
00:DA3E   8   8   BEQ $00:DA4D      ; Zero activity skips both types.
00:DA40   8   8   PEA $0CC8
00:DA43   8   8   PLD               ; Install direct page $0CC8.
00:DA44   8   8   LDA $0A
00:DA46   8   8   ASL A             ; Double +$0A to select one of two bank-zero words.
00:DA47   8   8   TAX
00:DA48   8   8   JSR ($DA71,X)     ; Type 0 goes to Ride Armor. Type 1 goes to a different controller.
00:DA4B   8   8   SEP #$30          ; Restore byte widths after dispatch.
00:DA4D   8   8   RTS
```

### 00:DA75

Enter fixed type zero.

```asm
; Source    M   X   Instruction       Interpretation
00:DA75   8   8   JSL $0393ED       ; Ride Armor long call.
00:DA79   8   8   RTS
```

### 00:DA7A

Enter fixed type one.

```asm
; Source    M   X   Instruction       Interpretation
00:DA7A   8   8   JSL $03A822       ; Separate scene controller long call.
00:DA7E   8   8   RTS
```

### 03:9403

Select the Ride Armor mode.

```asm
; Source    M   X   Instruction       Interpretation
03:9403   8   8   LDX $01
03:9405   8   8   JSR ($9415,X)     ; Mode 2 selects the active controller at $03:946F.
```

### 03:94E8

Dispatch active vehicle actions.

```asm
; Source    M   X   Instruction       Interpretation
03:94E8   8   8   LDX $02
03:94EA   8   8   JSR ($9516,X)     ; Action $2C selects the three-step suspension.
```

### 03:95DA

Dispatch the suspension step.

```asm
; Source    M   X   Instruction       Interpretation
03:95DA   8   8   LDX $03
03:95DC   8   8   JMP ($95DF,X)     ; Fixed +3 supplies offsets 0, 2 or 4.
```

### 03:95E5

Hold the unclaimed vehicle.

```asm
; Source    M   X   Instruction       Interpretation
03:95E5   8   8   STZ $4B           ; Clear model selector.
03:95E7   8   8   INC $03
03:95E9   8   8   INC $03           ; Advance to step 2, whose entry is the RTS at $03:95FA.
03:95EB   8   8   LDA #$06
03:95ED   8   8   STA $12           ; Set layer field 6.
03:95EF   8   8   LDA $B517
03:95F2   8   8   STA $16           ; Install the model group.
03:95F4   8   8   LDA #$1A
03:95F6   8   8   JSL $04B967       ; Set the suspended pose.
03:95FA   8   8   RTS
```

### 03:95FB

Commit Chimera on its own vehicle update.

```asm
; Source    M   X   Instruction       Interpretation
03:95FB   8   8   REP #$20
03:95FD  16   8   LDA #$B503
03:9600  16   8   STA $20           ; Install the full body shape.
03:9602  16   8   SEP #$20
03:9604   8   8   LDA #$01
03:9606   8   8   TSB $1FD7         ; Set bit 0 without clearing any other ownership bits.
03:9609   8   8   LDA #$18
03:960B   8   8   JMP $A272         ; Select action $18 and reset +3 through the shared helper.
```

### 03:A272

Replace the ordinary vehicle action.

```asm
; Source    M   X   Instruction       Interpretation
03:A272   8   8   STA $02           ; Store the new action.
03:A274   8   8   STZ $03           ; Clear the action step.
03:A276   8   8   RTS
```

### 03:A822

Select a different mode table for fixed type one.

```asm
; Source    M   X   Instruction       Interpretation
03:A822   8   8   LDX $01
03:A824   8   8   JMP ($A827,X)     ; Mode 4 reaches the separate dispatcher at $03:AD0F.
```

### 03:AD0F

Read action +2 in type-one mode 4.

```asm
; Source    M   X   Instruction       Interpretation
03:AD0F   8   8   LDX $02
03:AD11   8   8   JMP ($AD14,X)     ; The dispatch key is $0CCA. The unconditional $0CCB write cannot select this action by itself.
```

### 03:AD26

Prepare the scene slot and advance to action 2.

```asm
; Source    M   X   Instruction       Interpretation
03:AD26   8   8   INC $02
03:AD28   8   8   INC $02           ; Increment the action twice.
03:AD2A   8   8   LDA #$20
03:AD2C   8   8   STA $18
03:AD2E   8   8   LDA $09E9
03:AD31   8   8   AND #$30
03:AD33   8   8   ORA #$01
03:AD35   8   8   ORA $11
03:AD37   8   8   STA $11           ; Merge player flags.
03:AD39   8   8   JSR $BB66         ; Initialize the scene record.
03:AD3C   8   8   STZ $1A           ; Clear both velocity words.
03:AD3E   8   8   STZ $1B
03:AD40   8   8   STZ $1C
03:AD42   8   8   STZ $1D
03:AD44   8   8   LDA #$40
03:AD46   8   8   STA $1E           ; Set the low acceleration byte to $40.
03:AD48   8   8   STZ $1F
03:AD4A   8   8   LDA #$04
03:AD4C   8   8   STA $20
03:AD4E   8   8   LDA #$B4
03:AD50   8   8   STA $21           ; Complete the shape pointer $B404.
03:AD52   8   8   LDA #$7B
03:AD54   8   8   JSL $04B967       ; Install the waiting selector.
03:AD58   8   8   JSL $04BC95
03:AD5C   8   8   JML $02D636       ; Submit.
```

### 03:AD60

Hold action 2 until an external change.

```asm
; Source    M   X   Instruction       Interpretation
03:AD60   8   8   LDA $0F
03:AD62   8   8   BMI $03:AD6C      ; On an end marker bypass advancement. Neither branch updates +2.
03:AD64   8   8   JSL $04B94A
03:AD68   8   8   JSL $04BC95
03:AD6C   8   8   JML $02D636       ; If the owner increments this action twice it becomes 4.
```

### 03:AD70

Begin action 4 on the type-one path.

```asm
; Source    M   X   Instruction       Interpretation
03:AD70   8   8   REP #$20
03:AD72  16   8   LDA $1E5D
03:AD75  16   8   CLC
03:AD76  16   8   ADC #$0050
03:AD79  16   8   JSL $04D24B       ; Request player positioning using camera X plus 80.
03:AD7D  16   8   SEP #$20
03:AD7F   8   8   JSL $048E81
03:AD83   8   8   JSL $04B6D0
03:AD87   8   8   INC $0A54         ; Increment $0A54.
03:AD8A   8   8   INC $02
03:AD8C   8   8   INC $02           ; Advance to action 6.
03:AD8E   8   8   LDA #$57
03:AD90   8   8   JSL $04B967       ; Switch the selector.
03:AD94   8   8   JSL $04BC95
03:AD98   8   8   JML $02D636       ; Submit without executing the Chimera ownership write.
```

## Sources

- `docs/enemies/native/review/X3-Hangerter.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x3/x3-capsule.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `EnemyExtractor/Data/catalog.json`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.Enemies.X3/Enemies/Functional/Hangerter.cs`
- `XSharp/Engine/Entities/Objects/ChimeraRideArmor.cs`
- `XSharp.Tests/X3HangerterReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/01.xlevel`

## Open questions

- The stage 00 package retains the native item but has no entity at (6128,679) or (6272,560) and no original_object ID $4C. Its original_object ID $62 at (4400,1696) is the separate subtype-zero event. The nearby intro pulse at (6272,640) has another origin. The linked test supplies another Hangerter as its link. That test does not exercise the Intro owner or its paired allocations.
- Hangerter.OnSpawn rejects an existing live or queued Chimera. The ordinary ROM handler increments the fixed active byte directly after the ownership check. No occupied-slot check appears there. Whether that state occurs at the actual placement is unknown. XSharp kills its owned cargo on premature removal. The native retirement helper only rearms the row and clears the hanger. Other vehicle cleanup is outside that path.
- A live link means a nonzero pointer and nonzero first byte. Unlike the managed EntityReference test, the ROM does not check identity or a pending-removal property. Reuse could affect both the lethal test and the owner's poll. The normal allocation sequence requires two free enemy slots, and the caller advances even on failure. No failure or reuse was observed live.
- The linked owner sets fixed-slot state 4 without writing its type. An earlier subtype-zero $62 path can install type 1. The type-one continuation is conditional on that byte surviving until dispatch. The complete prior scene, external gates, intervening slot reuse, later scene restoration and actual per-frame ordering remain unverified. No emulator, rendering, command playback or managed tests ran.
