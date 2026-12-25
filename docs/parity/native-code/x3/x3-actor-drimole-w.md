# X3 — Drimole-W patrol, independent lob effect and projectile retirement

X3 USA LoROM B226F7EC59283B05C1E276E2F433893F45027CAC. Body ID $0C dispatches through $00:FA47 and projectile $07 through $00:F8E6. X3/07 has five packaged type-3 ID $0C records, including index 61 at (2928,1712). The lob attempts a separate small effect $10 before allocating the actual projectile. That effect starts in phase one with a local marker-driven release and survives a failed projectile request. Both use the same signed muzzle offsets and retain their own slot fractions. The two allocations cannot substitute for each other. DrimoleW.Launch only asks X3ProjectileSlots for the lob. The reviewed DrimoleWDrillingEffect handles impact and chip events, leaving the independent effect request unrepresented on this path. The existing projectile-source receipt ends its launch range immediately before $07:A8AE. Its older unported-lob wording no longer describes the current DrimoleWShot.Lobbed branch.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body | +$01 | 1 | Even phase offset. Two is active, four retires on the next pass. | `07:A5B5`, `07:A5DF`, `07:A642`, `07:A649` |
| Body | +$02 | 1 | Patrol zero, lob two or drills four. Reused on retirement to distinguish death from culling. | `07:A626`, `07:A644`, `07:A64B`, `07:A738`, `07:A7A1`, `07:A7A7` |
| Body | +$10 | 2 | Cached flags and live flags, one byte apiece. Bit 6 of the second byte selects facing and muzzle bank within each offset array. | `07:A5EF`, `07:A685`, `07:A687`, `07:A7B9`, `07:A806`, `07:A812` |
| Body | +$1A | 2 | Signed 8.8 patrol velocity. Both obstruction and a facing change negate it. | `07:A5FF`, `07:A67D`, `07:A7CB` |
| Body | +$29 | 2 | Signed X and Y material offsets in whole pixels. | `07:A7D7`, `07:A7DB`, `07:A7E5` |
| Body | +$35 | 1 | Byte patrol remainder. Reflection subtracts it from 40 modulo 256. | `07:A5D3`, `07:A671`, `07:A68E`, `07:A7D4` |
| Body | +$36 | 1 | Marker-dependent reload countdown. Initial value one, subsequent values 48 or 32. | `07:A7AB`, `07:A69B`, `07:A6AB`, `07:A6F2`, `07:A712` |
| Body | +$37 | 1 | Attack stage. Drill muzzle selection doubles stage zero or two to obtain offset zero or four. | `07:A6C7`, `07:A733`, `07:A748`, `07:A74F`, `07:A80E` |
| Body | +$0F | 1 | Bit 7 admits a timer or stage action. | `07:A691`, `07:A6C3` |
| Small effect | +$01 | 1 | The pre-lob effect starts at one to bypass standard descriptor setup. | `07:A8C1`, `02:F263` |
| Small effect | +$02 | 1 | For effect $10 the body explicitly sets state zero to select marker-based retirement. | `07:A8C4`, `02:F2A7` |
| Small effect | +$0A | 1 | Type $10 for the lob's separate effect or $16 for the wall impact. | `07:A8BC`, `08:C033`, `00:DB17` |
| Small effect | +$1E | 2 | For $16 only, low WRAM pointer to its parent drill. The $10 path does not need a projectile link. | `08:C068`, `02:F71F` |
| Projectile | +$01 | 1 | Mode zero initializes, two updates, four retires. | `08:BE75`, `08:BE8D`, `08:BFA0`, `08:BFCD` |
| Projectile | +$02 | 1 | Active action zero, two or four for slow, fast and drilling. Six for a lob. At cleanup only zero requests an explosion. | `08:BF23`, `08:BEE3`, `08:BF50`, `08:BF93`, `08:BFD2` |
| Projectile | +$0B | 1 | Byte offset into the initialization table, zero for drill and two for lob. | `07:A80B`, `07:A861`, `08:BE91` |
| Projectile | +$1A | 2 | Signed 8.8 horizontal speed. The body computes the lob's whole word before its first update. | `07:A899`, `08:BEB9`, `08:BF62`, `08:BF8D` |
| Projectile | +$1C | 2 | Signed upward 8.8 speed. The lob starts at +1280 subpixels. | `08:BEBB`, `08:BEEA` |
| Projectile | +$1E | 2 | Vertical then horizontal acceleration bytes. The lob clears horizontal acceleration explicitly. | `08:BEC4`, `08:BEF5`, `08:BEF7` |
| Projectile | +$30 | 1 | Incoming weapon gate. Clear for a drill and nonzero for a lob. | `08:BEA3`, `08:BEDB`, `08:BF28` |
| Projectile | +$35 | 1 | Counts 16 slow movements, then 48 boring passes after a wall hit. | `08:BEC8`, `08:BF44`, `08:BF7B`, `08:BF9A` |
| Projectile | +$3B | 1 | Cleared at projectile initialization. Set to two on the terminal drilling pass, releasing the wall impact. | `08:BE8F`, `08:BFA6`, `02:F721` |
| Data bank $06 | $BD2F | 16 | Four signed X,Y word pairs in order left upper, left lower, right upper and right lower. | `07:A826`, `07:A82F` |
| Data bank $06 | $BD3F | 8 | Two signed X,Y word pairs used by the lob and its prelaunch effect. | `07:A875`, `07:A89F`, `07:A8ED`, `07:A8F6` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FB44` | `B3 A5 07` | encoded | `07:A5B3` | `00:FB43` | Preserve D across the direct long call. |
| `00:F95D` | `75 BE 08` | encoded | `08:BE75` | `00:F95C` | Use the shot slot as D. |
| `00:F600` | `63 F2 02` | encoded | `02:F263` | `00:F5FF` | Enter the shared phase dispatcher. |
| `07:A5CA` | `5C E1 02` | encoded | `02:E15C` | `07:A5C9` | $02:E15C uses five bytes per ID starting at $06:E28E + 5*(ID-1). ID $0C has contact 4, HP 18 and receiver 2. |
| `07:A5E6` | `67 B9 04` | encoded | `04:B967` | `07:A5E5` | Initialize selector zero. |
| `07:A5EA` | `3F E1 02` | encoded | `02:E13F` | `07:A5E9` | Face the player, setting bit 6 on equal integer X. |
| `07:A616` | `F6 DD 02` | encoded | `02:DDF6` | `07:A615` | The state source is outside this review. |
| `07:A61F` | `36 D6 02` | encoded | `02:D636` | `07:A61E` | Submit or reject the current position. |
| `07:A62C` | `74 CB 04` | encoded | `04:CB74` | `07:A62B` | Scan incoming weapons. |
| `07:A638` | `31 CB 04` | encoded | `04:CB31` | `07:A637` | Check the player. |
| `07:A63C` | `4A B9 04` | encoded | `04:B94A` | `07:A63B` | Advance the selected animation on this pass. |
| `07:A655` | `8E A7` | `07` | `07:A78E` | `07:A654` | Test height and select an attack if aligned. |
| `07:A65E` | `D7 A7` | `07` | `07:A7D7` | `07:A65D` | Sample four pixels below the origin. |
| `07:A667` | `D7 A7` | `07` | `07:A7D7` | `07:A666` | Probe support at Y+18. |
| `07:A66E` | `F3 D7 02` | encoded | `02:D7F3` | `07:A66D` | Integrate horizontal position once. |
| `07:A698` | `67 B9 04` | encoded | `04:B967` | `07:A697` | Reset selector $0C before decrementing the timer. |
| `07:A6A4` | `AE A8` | `07` | `07:A8AE` | `07:A6A3` | Attempt effect $10 first. This call restores the original status even on failure. |
| `07:A6A7` | `40 A8` | `07` | `07:A840` | `07:A6A6` | Always attempt projectile $07 subtype two. The first allocation does not gate this call. |
| `07:A6B0` | `67 B9 04` | encoded | `04:B967` | `07:A6AF` | Install selector $0B. |
| `07:A6BD` | `67 B9 04` | encoded | `04:B967` | `07:A6BC` | Select its initial pose. |
| `07:A6DA` | `67 B9 04` | encoded | `04:B967` | `07:A6D9` | Later stages select $0C before decrementing. |
| `07:A6E8` | `67 B9 04` | encoded | `04:B967` | `07:A6E7` | Restart the patrol selector. |
| `07:A6EE` | `EC A7` | `07` | `07:A7EC` | `07:A6ED` | Request the first drill. |
| `07:A6F7` | `67 B9 04` | encoded | `04:B967` | `07:A6F6` | Select $0D then advance the stage. |
| `07:A707` | `67 B9 04` | encoded | `04:B967` | `07:A706` | Select $09. |
| `07:A70F` | `67 B9 04` | encoded | `04:B967` | `07:A70E` | Select $0C before counting down. |
| `07:A717` | `EC A7` | `07` | `07:A7EC` | `07:A716` | A fresh allocation is attempted even if the first failed. |
| `07:A720` | `67 B9 04` | encoded | `04:B967` | `07:A71F` | Select $0E. |
| `07:A730` | `67 B9 04` | encoded | `04:B967` | `07:A72F` | Install $0A. |
| `07:A74B` | `EC A7` | `07` | `07:A7EC` | `07:A74A` | First independent allocation. |
| `07:A752` | `EC A7` | `07` | `07:A7EC` | `07:A751` | Attempt the lower muzzle regardless of the previous result. |
| `07:A757` | `6D D9 02` | encoded | `02:D96D` | `07:A756` | Request fragment index zero. |
| `07:A75D` | `6D D9 02` | encoded | `02:D96D` | `07:A75C` | Request index one. |
| `07:A763` | `6D D9 02` | encoded | `02:D96D` | `07:A762` | Request index two. |
| `07:A769` | `6D D9 02` | encoded | `02:D96D` | `07:A768` | Request index three. |
| `07:A76D` | `E0 D6 04` | encoded | `04:D6E0` | `07:A76C` | Invoke the common destruction service. |
| `07:A786` | `E5 D5 04` | encoded | `04:D5E5` | `07:A785` | Resolve the drop. |
| `07:A78A` | `17 D9 02` | encoded | `02:D917` | `07:A789` | $02:D917 rearms the optional placement and clears the slot header, leaving wide indexes. |
| `07:A791` | `B8 DA 02` | encoded | `02:DAB8` | `07:A790` | The unsigned 16-bit test is (player Y - actor Y + 16) below 32. |
| `07:A798` | `35 BE 04` | encoded | `04:BE35` | `07:A797` | Request one value. |
| `07:A7B0` | `67 B9 04` | encoded | `04:B967` | `07:A7AF` | Select $0C. |
| `07:A7B4` | `3F E1 02` | encoded | `02:E13F` | `07:A7B3` | Face the current player. |
| `07:A7E8` | `4F BE 04` | encoded | `04:BE4F` | `07:A7E7` | Return the material byte through the map sampler. |
| `07:A7EF` | `DE D8 02` | encoded | `02:D8DE` | `07:A7EE` | Search the eight projectile slots $1318 through $14D8 at stride $40. |
| `07:A83A` | `2B 80 01` | encoded | `01:802B` | `07:A839` | Call the shared command service only on success. |
| `07:A843` | `DE D8 02` | encoded | `02:D8DE` | `07:A842` | Search the projectile pool again. |
| `07:A8AA` | `2B 80 01` | encoded | `01:802B` | `07:A8A9` | Only successful allocation reaches this notification. |
| `07:A8B2` | `59 D8 02` | encoded | `02:D859` | `07:A8B1` | Search 40 small slots beginning at $1818, stride $20 and exclusive bound $1D18. |
| `07:A904` | `67 B9 04` | encoded | `04:B967` | `07:A903` | Initialize selector zero on the effect record. |
| `02:F2D3` | `28 D9 02` | encoded | `02:D928` | `02:F2D2` | Jump to $02:D928 to clear local words +$00, +$02 and +$0E. There is no projectile validity test here. |
| `02:F2D7` | `4A B9 04` | encoded | `04:B94A` | `02:F2D6` | Advance its animation state. |
| `02:F2DB` | `36 D6 02` | encoded | `02:D636` | `02:F2DA` | Submit through the bounds helper and return directly to the wrapper. |
| `08:BECF` | `67 B9 04` | encoded | `04:B967` | `08:BECE` | Initialize selector one. |
| `08:BF00` | `67 B9 04` | encoded | `04:B967` | `08:BEFF` | Initialize selector three. |
| `08:BF18` | `C2 D7 02` | encoded | `02:D7C2` | `08:BF17` | Apply acceleration before position updates. |
| `08:BF1C` | `36 D6 02` | encoded | `02:D636` | `08:BF1B` | Test the new position. |
| `08:BF29` | `74 CB 04` | encoded | `04:CB74` | `08:BF28` | The weapon scan is still called after a returning action requests removal. Its own gates include HP, +$30 and +$0E. |
| `08:BF2D` | `4A B9 04` | encoded | `04:B94A` | `08:BF2C` | The common animation advance also runs before returning. |
| `08:BF41` | `31 CB 04` | encoded | `04:CB31` | `08:BF40` | Test the player after the just-completed slow movement. |
| `08:BF4B` | `67 B9 04` | encoded | `04:B967` | `08:BF4A` | Select the second pose sequence. |
| `08:BF68` | `31 CB 04` | encoded | `04:CB31` | `08:BF67` | Use the taller player-contact record. |
| `08:BF6C` | `F7 C0 04` | encoded | `04:C0F7` | `08:BF6B` | Resolve terrain on both axes. |
| `08:BF77` | `26 C0` | `08` | `08:C026` | `08:BF76` | Request the attached impact effect. |
| `08:BF97` | `31 CB 04` | encoded | `04:CB31` | `08:BF96` | Check the player before decrementing. |
| `08:BFAC` | `2B 80 01` | encoded | `01:802B` | `08:BFAB` | Invoke the command service. |
| `08:BFB6` | `DF BF` | `08` | `08:BFDF` | `08:BFB5` | Request a chip at 40, 32, 24, 16 and 8. |
| `08:BFBC` | `F7 C0 04` | encoded | `04:C0F7` | `08:BFBB` | Correct on both axes first. |
| `08:BFC6` | `31 CB 04` | encoded | `04:CB31` | `08:BFC5` | Otherwise invoke the player check. |
| `08:BFD7` | `E0 D6 04` | encoded | `04:D6E0` | `08:BFD6` | Request a common destruction effect for a lob impact. |
| `08:BFDB` | `33 D9 02` | encoded | `02:D933` | `08:BFDA` | Release the record via $02:D933, which preserves coordinate fractions. |
| `08:C029` | `59 D8 02` | encoded | `02:D859` | `08:C028` | Search the same small pool as the lob effect. |
| `02:F71A` | `36 D6 02` | encoded | `02:D636` | `02:F719` | Submit at the fixed position. |
| `02:F72C` | `28 D9 02` | encoded | `02:D928` | `02:F72B` | Clear the small record through the common release entry. |
| `00:FA47` | `43 FB` | `00` | `00:FB43` | `00:DD24` | Body ID $0C. |
| `00:F8E6` | `5C F9` | `00` | `00:F95C` | `00:DCBD` | Projectile ID $07. |
| `00:F547` | `FF F5` | `00` | `00:F5FF` | `00:DB1B` | Small effect ID $10. |
| `02:F2AC` | `CE F2` | `02` | `02:F2CE` | `02:F2A9` | Effect $10 state zero. |
| `07:A5BB` | `C7 A5` | `07` | `07:A5C7` | `07:A5B7` | Body phase $00, Initialize the patrol and choose a signed horizontal velocity. |
| `07:A5BD` | `1A A6` | `07` | `07:A61A` | `07:A5B7` | Body phase $02, Check the draw window before the active action. Evaluate weapons after that action. |
| `07:A5BF` | `36 A7` | `07` | `07:A736` | `07:A5B7` | Body phase $04, Destruction requests two drills before fragments, the common destruction call and the eventual drop. |
| `07:A5C1` | `09 A6` | `07` | `07:A609` | `07:A5B7` | Body phase $06, Resume from phase six. |
| `07:A5C3` | `0F A6` | `07` | `07:A60F` | `07:A5B7` | Body phase $08, Resume from phase eight. |
| `07:A5C5` | `15 A6` | `07` | `07:A615` | `07:A5B7` | Body phase $0A, Phase ten delegates to the shared actor service. |
| `07:A64E` | `54 A6` | `07` | `07:A654` | `07:A628` | Body action $00, Patrol only while the attack check fails and the two forward samples permit movement. |
| `07:A650` | `91 A6` | `07` | `07:A691` | `07:A628` | Body action $02, Lob stage zero requests two records in separate pools. |
| `07:A652` | `C3 A6` | `07` | `07:A6C3` | `07:A628` | Body action $04, Dispatch paired-drill stages only at a terminal pose. |
| `08:BE7B` | `87 BE` | `08` | `08:BE87` | `08:BE77` | Shot phase $00, Initialize a projectile on a separate pass from motion. |
| `08:BE7D` | `17 BF` | `08` | `08:BF17` | `08:BE77` | Shot phase $02, Active projectile pass applies movement, checks bounds, then dispatches a subtype-specific action. |
| `08:BE7F` | `D2 BF` | `08` | `08:BFD2` | `08:BE77` | Shot phase $04, Final projectile dispatch. |
| `08:BE81` | `04 BF` | `08` | `08:BF04` | `08:BE77` | Shot phase $06, Resume mode six. |
| `08:BE83` | `0A BF` | `08` | `08:BF0A` | `08:BE77` | Shot phase $08, Resume mode eight. |
| `08:BE85` | `10 BF` | `08` | `08:BF10` | `08:BE77` | Shot phase $0A, Resume mode ten. |
| `08:BE97` | `9B BE` | `08` | `08:BE9B` | `08:BE93` | Shot subtype $00, Initialize the drill receiver and select launch speed. |
| `08:BE99` | `D3 BE` | `08` | `08:BED3` | `08:BE93` | Shot subtype $02, Initialize the lob while preserving its computed horizontal launch speed. |
| `08:BF38` | `40 BF` | `08` | `08:BF40` | `08:BF25` | Active shot action $00, Perform the drill's first 16 movements without a terrain test. |
| `08:BF3A` | `67 BF` | `08` | `08:BF67` | `08:BF25` | Active shot action $02, Fast flight checks the player before correcting terrain. |
| `08:BF3C` | `96 BF` | `08` | `08:BF96` | `08:BF25` | Active shot action $04, On the last drilling update, signal the impact and return to the outer weapon scan. |
| `08:BF3E` | `BB BF` | `08` | `08:BFBB` | `08:BF25` | Active shot action $06, A lob prioritizes any terrain side over player contact. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD20

Select a body routine from the occupied enemy slot, with byte registers before the table jump.

```asm
; Source    M   X   Instruction       Interpretation
00:DD20   8   8   LDA $0A           ; Read ID $0C.
00:DD22   8   8   ASL A
00:DD23   8   8   TAX
00:DD24   8   8   JMP ($FA2F,X)     ; Index $00:FA2F by twice the ID.
```

### 00:FB43

Forward the body update.

```asm
; Source    M   X   Instruction       Interpretation
00:FB43   8   8   JSL $07A5B3       ; Preserve D across the direct long call.
00:FB47   8   8   RTS
```

### 00:DCB9

Select a projectile routine from the projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DCB9   8   8   LDA $0A           ; Read projectile ID $07.
00:DCBB   8   8   ASL A
00:DCBC   8   8   TAX
00:DCBD   8   8   JMP ($F8D8,X)     ; The doubled ID indexes words in $00:F8D8.
```

### 00:F95C

Enter the independent projectile controller.

```asm
; Source    M   X   Instruction       Interpretation
00:F95C   8   8   JSL $08BE75       ; Use the shot slot as D.
00:F960   8   8   RTS
```

### 00:DB17

Dispatch an occupied small effect after clearing its submission flag.

```asm
; Source    M   X   Instruction       Interpretation
00:DB17   8   8   LDA $0A           ; Read the effect ID.
00:DB19   8   8   ASL A
00:DB1A   8   8   TAX
00:DB1B   8   8   JSR ($F527,X)     ; The doubled byte indexes $00:F527.
```

### 00:F5FF

Effect $10 wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:F5FF   8   8   JSL $02F263       ; Enter the shared phase dispatcher.
00:F603   8   8   RTS
```

### 07:A5B3

Body root. Both registers are byte-sized after SEP.

```asm
; Source    M   X   Instruction       Interpretation
07:A5B3   8   8   SEP #$30
07:A5B5   8   8   LDX $01           ; Phase is already a byte offset.
07:A5B7   8   8   JSR ($A5BB,X)     ; Six words start at $07:A5BB.
07:A5BA   8   8   RTL
```

### 07:A5C7

Initialize the patrol and choose a signed horizontal velocity.

```asm
; Source    M   X   Instruction       Interpretation
07:A5C7   8   8   SEP #$30
07:A5C9   8   8   JSL $02E15C       ; $02:E15C uses five bytes per ID starting at $06:E28E + 5*(ID-1). ID $0C has contact 4, HP 18 and receiver 2.
07:A5CD   8   8   LDA #$06
07:A5CF   8   8   STA $12           ; Store local class 6.
07:A5D1   8   8   LDA #$28
07:A5D3   8   8   STA $35           ; Seed 40 remaining steps.
07:A5D5   8   8   STZ $37           ; Clear attack stage.
07:A5D7   8   8   STZ $2F           ; Clear +$2F and vertical acceleration.
07:A5D9   8   8   STZ $1E
07:A5DB   8   8   LDA $08
07:A5DD   8   8   LDA #$02
07:A5DF   8   8   STA $01           ; Enter active phase two.
07:A5E1   8   8   STZ $02           ; Set patrol action zero.
07:A5E3   8   8   LDA #$00
07:A5E5   8   8   JSL $04B967       ; Initialize selector zero.
07:A5E9   8   8   JSL $02E13F       ; Face the player, setting bit 6 on equal integer X.
07:A5ED   8   8   LDA $11
07:A5EF   8   8   STA $10           ; Cache flags.
07:A5F1   8   8   BIT #$40
07:A5F3   8   8   REP #$20
07:A5F5  16   8   BNE $07:A5FC      ; Branch using the byte BIT result before widening A.
07:A5F7  16   8   LDA #$FEE0
07:A5FA  16   8   BRA $07:A5FF      ; Keep -288 subpixels for left.
```

### 07:A5FC

Store the initial motion and collision descriptor.

```asm
; Source    M   X   Instruction       Interpretation
07:A5FC  16   8   LDA #$0120        ; Right-facing speed is +288 subpixels per update.
07:A5FF  16   8   STA $1A           ; Store signed 8.8 velocity.
07:A601  16   8   LDA #$BD25
07:A604  16   8   STA $20           ; The body record at $06:BD25 is centered with 16-pixel half extents.
07:A606  16   8   SEP #$20
07:A608   8   8   RTS
```

### 07:A609

Resume from phase six.

```asm
; Source    M   X   Instruction       Interpretation
07:A609   8   8   LDA #$02
07:A60B   8   8   STA $01           ; Restore phase two and run it immediately.
07:A60D   8   8   BRA $07:A61A
```

### 07:A60F

Resume from phase eight.

```asm
; Source    M   X   Instruction       Interpretation
07:A60F   8   8   LDA #$02
07:A611   8   8   STA $01           ; Restore phase two and run it immediately.
07:A613   8   8   BRA $07:A61A
```

### 07:A615

Phase ten delegates to the shared actor service.

```asm
; Source    M   X   Instruction       Interpretation
07:A615   8   8   JSL $02DDF6       ; The state source is outside this review.
07:A619   8   8   RTS
```

### 07:A61A

Check the draw window before the active action. Evaluate weapons after that action.

```asm
; Source    M   X   Instruction       Interpretation
07:A61A   8   8   LDA $10
07:A61C   8   8   TSB $11           ; Restore cached flag bits.
07:A61E   8   8   JSL $02D636       ; Submit or reject the current position.
07:A622   8   8   LDA $0E
07:A624   8   8   BEQ $07:A647      ; Invisible actors take the silent exit before moving.
07:A626   8   8   LDX $02
07:A628   8   8   JSR ($A64E,X)     ; Dispatch the current action via $07:A64E.
07:A62B   8   8   JSL $04CB74       ; Scan incoming weapons.
07:A62F   8   8   BEQ $07:A637      ; No reported hit continues to player contact.
07:A631   8   8   BMI $07:A640      ; A negative result selects destruction and skips player contact.
07:A633   8   8   LDA #$0E
07:A635   8   8   TRB $11           ; Clear the selected low flag bits after a surviving hit.
07:A637   8   8   JSL $04CB31       ; Check the player.
07:A63B   8   8   JSL $04B94A       ; Advance the selected animation on this pass.
07:A63F   8   8   RTS
```

### 07:A640

Schedule destruction.

```asm
; Source    M   X   Instruction       Interpretation
07:A640   8   8   LDA #$04
07:A642   8   8   STA $01           ; Enter phase four.
07:A644   8   8   STZ $02           ; Zero selects the launch and drop path.
07:A646   8   8   RTS
```

### 07:A647

Schedule silent removal.

```asm
; Source    M   X   Instruction       Interpretation
07:A647   8   8   LDA #$04
07:A649   8   8   STA $01           ; Enter the same phase four.
07:A64B   8   8   STA $02           ; Nonzero action skips the destruction sequence.
07:A64D   8   8   RTS
```

### 07:A654

Patrol only while the attack check fails and the two forward samples permit movement.

```asm
; Source    M   X   Instruction       Interpretation
07:A654   8   8   JSR $A78E         ; Test height and select an attack if aligned.
07:A657   8   8   LDA $02
07:A659   8   8   BNE $07:A690      ; A newly chosen attack consumes the action pass without movement.
07:A65B   8   8   LDA #$04
07:A65D   8   8   JSR $A7D7         ; Sample four pixels below the origin.
07:A660   8   8   BIT #$03
07:A662   8   8   BNE $07:A675      ; Reverse on either low material bit.
07:A664   8   8   LDA #$12
07:A666   8   8   JSR $A7D7         ; Probe support at Y+18.
07:A669   8   8   BIT #$03
07:A66B   8   8   BEQ $07:A675      ; Missing support also reverses.
07:A66D   8   8   JSL $02D7F3       ; Integrate horizontal position once.
07:A671   8   8   DEC $35           ; Count only completed moves.
07:A673   8   8   BNE $07:A690      ; A nonzero remainder continues patrol.
07:A675   8   8   REP #$20
07:A677  16   8   LDA $1A
07:A679  16   8   EOR #$FFFF
07:A67C  16   8   INC A
07:A67D  16   8   STA $1A           ; Negate the signed word.
07:A67F  16   8   SEP #$20
07:A681   8   8   LDA $11
07:A683   8   8   EOR #$40
07:A685   8   8   STA $11           ; Flip facing and synchronize the cache at +$10.
07:A687   8   8   STA $10
07:A689   8   8   LDA #$28
07:A68B   8   8   SEC
07:A68C   8   8   SBC $35
07:A68E   8   8   STA $35           ; Store (40 - previous remainder) modulo 256. An immediate obstruction at 40 yields zero.
07:A690   8   8   RTS
```

### 07:A691

Lob stage zero requests two records in separate pools.

```asm
; Source    M   X   Instruction       Interpretation
07:A691   8   8   LDA $0F
07:A693   8   8   BPL $07:A6C2      ; Wait for bit 7 of the pose flags.
07:A695   8   8   LDA #$0C
07:A697   8   8   JSL $04B967       ; Reset selector $0C before decrementing the timer.
07:A69B   8   8   DEC $36
07:A69D   8   8   BNE $07:A6C2      ; Continue waiting unless the byte reaches zero.
07:A69F   8   8   LDA $37
07:A6A1   8   8   BNE $07:A6B8      ; A later stage returns to patrol.
07:A6A3   8   8   JSR $A8AE         ; Attempt effect $10 first. This call restores the original status even on failure.
07:A6A6   8   8   JSR $A840         ; Always attempt projectile $07 subtype two. The first allocation does not gate this call.
07:A6A9   8   8   LDA #$30
07:A6AB   8   8   STA $36           ; Set the 48-count reload even if neither slot was obtained.
07:A6AD   8   8   LDA #$0B
07:A6AF   8   8   JSL $04B967       ; Install selector $0B.
07:A6B3   8   8   LDA #$01
07:A6B5   8   8   STA $37           ; Mark the launch stage consumed.
07:A6B7   8   8   RTS
```

### 07:A6B8

Finish a lob or return from a deferred countdown.

```asm
; Source    M   X   Instruction       Interpretation
07:A6B8   8   8   STZ $02           ; Restore patrol.
07:A6BA   8   8   LDA #$00
07:A6BC   8   8   JSL $04B967       ; Select its initial pose.
07:A6C0   8   8   STZ $37           ; Clear the stage.
07:A6C2   8   8   RTS
```

### 07:A6C3

Dispatch paired-drill stages only at a terminal pose.

```asm
; Source    M   X   Instruction       Interpretation
07:A6C3   8   8   LDA $0F
07:A6C5   8   8   BPL $07:A735      ; Skip the entire stage machine while bit 7 is clear.
07:A6C7   8   8   LDA $37
07:A6C9   8   8   BEQ $07:A6ED      ; Stage zero launches the upper drill without decrementing +$36.
07:A6CB   8   8   CMP #$01
07:A6CD   8   8   BEQ $07:A6FC      ; Stage one waits on its timer.
07:A6CF   8   8   CMP #$02
07:A6D1   8   8   BEQ $07:A70C      ; Stage two counts down to the lower drill.
07:A6D3   8   8   CMP #$03
07:A6D5   8   8   BEQ $07:A725      ; Stage three prepares the final reload.
07:A6D7   8   8   LDA #$0C
07:A6D9   8   8   JSL $04B967       ; Later stages select $0C before decrementing.
07:A6DD   8   8   DEC $36
07:A6DF   8   8   BNE $07:A735      ; Keep waiting until expiration.
07:A6E1   8   8   STZ $02           ; Return to patrol and clear the stage.
07:A6E3   8   8   STZ $37
07:A6E5   8   8   LDA #$00
07:A6E7   8   8   JSL $04B967       ; Restart the patrol selector.
07:A6EB   8   8   BRA $07:A735
```

### 07:A6ED

Upper launch.

```asm
; Source    M   X   Instruction       Interpretation
07:A6ED   8   8   JSR $A7EC         ; Request the first drill.
07:A6F0   8   8   LDA #$20
07:A6F2   8   8   STA $36           ; Load 32 regardless of allocation.
07:A6F4   8   8   LDA #$0D
07:A6F6   8   8   JSL $04B967       ; Select $0D then advance the stage.
07:A6FA   8   8   BRA $07:A733
```

### 07:A6FC

First reload.

```asm
; Source    M   X   Instruction       Interpretation
07:A6FC   8   8   DEC $36
07:A6FE   8   8   BNE $07:A735      ; Retain the stage until the timer expires.
07:A700   8   8   LDA #$20
07:A702   8   8   STA $36           ; Restore 32.
07:A704   8   8   LDA #$09
07:A706   8   8   JSL $04B967       ; Select $09.
07:A70A   8   8   BRA $07:A733
```

### 07:A70C

Lower launch.

```asm
; Source    M   X   Instruction       Interpretation
07:A70C   8   8   LDA #$0C
07:A70E   8   8   JSL $04B967       ; Select $0C before counting down.
07:A712   8   8   DEC $36
07:A714   8   8   BNE $07:A735      ; Wait for expiration.
07:A716   8   8   JSR $A7EC         ; A fresh allocation is attempted even if the first failed.
07:A719   8   8   LDA #$20
07:A71B   8   8   STA $36           ; Reset the timer to 32.
07:A71D   8   8   LDA #$0E
07:A71F   8   8   JSL $04B967       ; Select $0E.
07:A723   8   8   BRA $07:A733
```

### 07:A725

Final reload and shared stage increment.

```asm
; Source    M   X   Instruction       Interpretation
07:A725   8   8   DEC $36
07:A727   8   8   BNE $07:A735      ; Keep the stage while time remains.
07:A729   8   8   LDA #$20
07:A72B   8   8   STA $36           ; Reset 32.
07:A72D   8   8   LDA #$0A
07:A72F   8   8   JSL $04B967       ; Install $0A.
07:A733   8   8   INC $37           ; All four successful stage transitions increment the stage byte.
07:A735   8   8   RTS
```

### 07:A736

Destruction requests two drills before fragments, the common destruction call and the eventual drop.

```asm
; Source    M   X   Instruction       Interpretation
07:A736   8   8   LDA $02
07:A738   8   8   BNE $07:A789      ; A nonzero action skips directly to release.
07:A73A   8   8   LDA $10
07:A73C   8   8   TSB $11           ; Restore cached flags.
07:A73E   8   8   LDA #$02
07:A740   8   8   STA $0000         ; Set scratch bytes $00 and $01 before the requests.
07:A743   8   8   LDA #$2B
07:A745   8   8   STA $0001
07:A748   8   8   STZ $37           ; Use the upper muzzle.
07:A74A   8   8   JSR $A7EC         ; First independent allocation.
07:A74D   8   8   LDA #$02
07:A74F   8   8   STA $37           ; Switch the stage to two.
07:A751   8   8   JSR $A7EC         ; Attempt the lower muzzle regardless of the previous result.
07:A754   8   8   LDA #$00
07:A756   8   8   JSL $02D96D       ; Request fragment index zero.
07:A75A   8   8   LDA #$01
07:A75C   8   8   JSL $02D96D       ; Request index one.
07:A760   8   8   LDA #$02
07:A762   8   8   JSL $02D96D       ; Request index two.
07:A766   8   8   LDA #$03
07:A768   8   8   JSL $02D96D       ; Request index three.
07:A76C   8   8   JSL $04D6E0       ; Invoke the common destruction service.
07:A770   8   8   LDX $1F2F         ; Read the current global weapon ID at drop time.
07:A773   8   8   LDA $BC26,X       ; Use its byte at $06:BC26 + X.
07:A776   8   8   BEQ $07:A783      ; Zero selects default row four.
07:A778   8   8   DEC A
07:A779   8   8   BEQ $07:A77F      ; One selects row seven.
07:A77B   8   8   LDA #$08          ; Other nonzero entries choose row eight.
07:A77D   8   8   BRA $07:A785
```

### 07:A77F

First drop override.

```asm
; Source    M   X   Instruction       Interpretation
07:A77F   8   8   LDA #$07          ; Select row seven.
07:A781   8   8   BRA $07:A785
```

### 07:A783

Roll the chosen drop and release the body. Silent retirement enters at $A789.

```asm
; Source    M   X   Instruction       Interpretation
07:A783   8   8   LDA #$04          ; Default to row four.
07:A785   8   8   JSL $04D5E5       ; Resolve the drop.
07:A789   8   8   JSL $02D917       ; $02:D917 rearms the optional placement and clears the slot header, leaving wide indexes.
```

### 07:A78D

Return after body cleanup.

```asm
; Source    M   X   Instruction       Interpretation
07:A78D   8  16   RTS               ; RTS is independent of register width.
```

### 07:A78E

Admit attacks by integer height.

```asm
; Source    M   X   Instruction       Interpretation
07:A78E   8   8   LDY #$10
07:A790   8   8   JSL $02DAB8       ; The unsigned 16-bit test is (player Y - actor Y + 16) below 32.
07:A794   8   8   BCC $07:A797      ; Carry clear admits -16 through +15. Otherwise return before drawing a random value.
07:A796   8   8   RTS
```

### 07:A797

Select attack by one random bit.

```asm
; Source    M   X   Instruction       Interpretation
07:A797   8   8   JSL $04BE35       ; Request one value.
07:A79B   8   8   AND #$01
07:A79D   8   8   BEQ $07:A7A5      ; Even selects paired drills.
07:A79F   8   8   LDA #$02
07:A7A1   8   8   STA $02           ; Odd selects action two, the lob.
07:A7A3   8   8   BRA $07:A7A9
```

### 07:A7A5

Initialize the attack and reorient patrol velocity only if facing changed.

```asm
; Source    M   X   Instruction       Interpretation
07:A7A5   8   8   LDA #$04
07:A7A7   8   8   STA $02           ; Set action four for the paired drills.
07:A7A9   8   8   LDA #$01
07:A7AB   8   8   STA $36           ; Seed timer one.
07:A7AD   8   8   LDA #$0C
07:A7AF   8   8   JSL $04B967       ; Select $0C.
07:A7B3   8   8   JSL $02E13F       ; Face the current player.
07:A7B7   8   8   LDA $11
07:A7B9   8   8   EOR $10
07:A7BB   8   8   AND #$40
07:A7BD   8   8   BEQ $07:A7D6      ; Unchanged bit 6 leaves velocity and remainder intact.
07:A7BF   8   8   LDA $11
07:A7C1   8   8   STA $10           ; Cache the new flags.
07:A7C3   8   8   REP #$20
07:A7C5  16   8   LDA $1A
07:A7C7  16   8   EOR #$FFFF
07:A7CA  16   8   INC A
07:A7CB  16   8   STA $1A           ; Store negated horizontal speed.
07:A7CD  16   8   SEP #$20
07:A7CF   8   8   LDA #$28
07:A7D1   8   8   SEC
07:A7D2   8   8   SBC $35
07:A7D4   8   8   STA $35           ; Reflect the byte remainder around 40.
07:A7D6   8   8   RTS
```

### 07:A7D7

Construct signed leading-edge offsets.

```asm
; Source    M   X   Instruction       Interpretation
07:A7D7   8   8   STA $2A           ; Store caller-supplied Y displacement.
07:A7D9   8   8   LDA #$E8
07:A7DB   8   8   STA $29           ; Default to -24 pixels horizontally.
07:A7DD   8   8   LDA $11
07:A7DF   8   8   BIT #$40
07:A7E1   8   8   BEQ $07:A7E7      ; Keep it for left-facing patrol.
07:A7E3   8   8   LDA #$18
07:A7E5   8   8   STA $29           ; Otherwise use +24.
07:A7E7   8   8   JSL $04BE4F       ; Return the material byte through the map sampler.
07:A7EB   8   8   RTS
```

### 07:A7EC

Allocate a 64-byte drill record and place it using stage and facing.

```asm
; Source    M   X   Instruction       Interpretation
07:A7EC   8   8   REP #$10
07:A7EE   8  16   JSL $02D8DE       ; Search the eight projectile slots $1318 through $14D8 at stride $40.
07:A7F2   8  16   BNE $07:A83D      ; Failure skips all writes and the success notification.
07:A7F4   8  16   INC $0000,X       ; Claim the returned record.
07:A7F7   8  16   LDA #$07
07:A7F9   8  16   STA $000A,X       ; Use projectile ID seven.
07:A7FC   8  16   LDA $18
07:A7FE   8  16   STA $0018,X       ; Copy parent +$18.
07:A801   8  16   LDA $16
07:A803   8  16   STA $0016,X       ; Copy +$16.
07:A806   8  16   LDA $10
07:A808   8  16   STA $0011,X       ; Copy cached flags to projectile +$11.
07:A80B   8  16   STZ $000B,X       ; Subtype zero denotes a drill.
07:A80E   8  16   LDA $37
07:A810   8  16   ASL A             ; Double stage zero or two to select byte offset zero or four.
07:A811   8  16   TAY               ; Y is wide. The successful allocator loaded a zero header word before replacing only A's low byte, leaving the hidden accumulator byte zero.
07:A812   8  16   LDA $11
07:A814   8  16   BIT #$40
07:A816   8  16   REP #$20
07:A818  16  16   BEQ $07:A823      ; Left uses the first two signed pairs.
07:A81A  16  16   TYA
07:A81B  16  16   CLC
07:A81C  16  16   ADC #$0008        ; Right adds eight bytes to the muzzle index.
07:A81F  16  16   AND #$00FF
07:A822  16  16   TAY
07:A823  16  16   LDA $05
07:A825  16  16   CLC
07:A826  16  16   ADC $BD2F,Y       ; Add signed X from $06:BD2F + Y, giving -11, -13, +11 or +13.
07:A829  16  16   STA $0005,X       ; Store only integer X.
07:A82C  16  16   LDA $08
07:A82E  16  16   CLC
07:A82F  16  16   ADC $BD31,Y       ; Add Y offset -11 for upper or -2 for lower.
07:A832  16  16   STA $0008,X       ; Retain the record's Y fraction as well.
07:A835  16  16   SEP #$30
07:A837   8   8   LDA #$13
07:A839   8   8   JSL $01802B       ; Call the shared command service only on success.
07:A83D   8   8   SEP #$10          ; Both allocation routines converge here on failure and restore byte indexes.
```

### 07:A83F

Finish the shared return.

```asm
; Source    M   X   Instruction       Interpretation
07:A83F   8   8   RTS               ; Both failure paths leave the stage progression to the caller.
```

### 07:A840

Allocate the lob independently from the prior small effect.

```asm
; Source    M   X   Instruction       Interpretation
07:A840   8   8   REP #$10
07:A842   8  16   JSL $02D8DE       ; Search the projectile pool again.
07:A846   8  16   BNE $07:A83D      ; Failure leaves any previously allocated effect intact.
07:A848   8  16   INC $0000,X       ; Claim a fresh slot.
07:A84B   8  16   LDA #$07
07:A84D   8  16   STA $000A,X       ; ID seven shares the drill dispatcher.
07:A850   8  16   LDA $18
07:A852   8  16   STA $0018,X       ; Copy parent +$18.
07:A855   8  16   LDA $16
07:A857   8  16   STA $0016,X       ; Copy parent +$16.
07:A85A   8  16   LDA $10
07:A85C   8  16   STA $0011,X       ; Transfer the cached flags.
07:A85F   8  16   LDA #$02
07:A861   8  16   STA $000B,X       ; Set subtype two.
07:A864   8  16   LDY #$0000        ; Use the first four-byte displacement pair by default.
07:A867   8  16   LDA $11
07:A869   8  16   BIT #$40
07:A86B   8  16   REP #$20
07:A86D  16  16   BEQ $07:A872      ; The bit test precedes REP. Left keeps index zero.
07:A86F  16  16   LDY #$0004        ; Right uses byte index four.
07:A872  16  16   LDA $05
07:A874  16  16   CLC
07:A875  16  16   ADC $BD3F,Y       ; Signed X at $06:BD3F is +6 for left or -6 for right.
07:A878  16  16   STA $0005,X       ; Keep the original fractional byte.
07:A87B  16  16   SEC
07:A87C  16  16   SBC $09DD         ; Subtract player X from muzzle X.
07:A87F  16  16   BMI $07:A88B      ; Negative differences use the lower bound.
07:A881  16  16   CMP #$0040
07:A884  16  16   BCC $07:A893      ; Keep differences below +64.
07:A886  16  16   LDA #$0040        ; Otherwise clamp to +64.
07:A889  16  16   BRA $07:A893
```

### 07:A88B

Complete the asymmetric clamp and build the signed horizontal launch speed.

```asm
; Source    M   X   Instruction       Interpretation
07:A88B  16  16   CMP #$FFB0
07:A88E  16  16   BCS $07:A893      ; Negative differences at least -80 remain unchanged.
07:A890  16  16   LDA #$FFB0        ; Clamp more negative values to -80.
07:A893  16  16   EOR #$FFFF        ; Complement the clamped word without adding one.
07:A896  16  16   ASL A             ; Three shifts multiply by eight.
07:A897  16  16   ASL A
07:A898  16  16   ASL A
07:A899  16  16   STA $001A,X       ; The resulting 8.8 speed ranges from -520 to +632 subpixels. Delta zero gives -8.
07:A89C  16  16   LDA $08
07:A89E  16  16   CLC
07:A89F  16  16   ADC $BD41,Y       ; Both lob pairs have Y displacement -11.
07:A8A2  16  16   STA $0008,X       ; Write integer Y alone.
07:A8A5  16  16   SEP #$30
07:A8A7   8   8   LDA #$42
07:A8A9   8   8   JSL $01802B       ; Only successful allocation reaches this notification.
07:A8AD   8   8   RTS
```

### 07:A8AE

Allocate a separate ID $10 small effect before the lob. This lies just beyond the projectile-source launch span.

```asm
; Source    M   X   Instruction       Interpretation
07:A8AE   8   8   PHP               ; Save the caller's status.
07:A8AF   8   8   REP #$10
07:A8B1   8  16   JSL $02D859       ; Search 40 small slots beginning at $1818, stride $20 and exclusive bound $1D18.
07:A8B5   8  16   BNE $07:A908      ; On exhaustion skip all effect initialization and return normally.
07:A8B7   8  16   INC $0000,X       ; Mark the effect occupied.
07:A8BA   8  16   LDA #$10
07:A8BC   8  16   STA $000A,X       ; Set effect ID $10.
07:A8BF   8  16   LDA #$01
07:A8C1   8  16   STA $0001,X       ; Write phase one to bypass the generic phase-zero descriptor setup.
07:A8C4   8  16   STZ $0002,X       ; Clear the substate and adjacent byte.
07:A8C7   8  16   STZ $0003,X
07:A8CA   8  16   STZ $0018,X       ; Clear effect +$18.
07:A8CD   8  16   LDA #$34
07:A8CF   8  16   STA $0011,X       ; Write flags $34.
07:A8D2   8  16   LDA #$17
07:A8D4   8  16   STA $0016,X       ; Set local selector family $17.
07:A8D7   8  16   LDA #$02
07:A8D9   8  16   STA $0012,X       ; Store class two.
07:A8DC   8  16   LDY #$0000
07:A8DF   8  16   LDA $11
07:A8E1   8  16   BIT #$40
07:A8E3   8  16   BEQ $07:A8E8      ; Left keeps the first source pair.
07:A8E5   8  16   LDY #$0004        ; Right advances four bytes.
07:A8E8   8  16   REP #$20
07:A8EA  16  16   LDA $05
07:A8EC  16  16   CLC
07:A8ED  16  16   ADC $BD3F,Y       ; Read the same signed X displacement as the lob.
07:A8F0  16  16   STA $0005,X       ; Preserve this effect's independent fraction.
07:A8F3  16  16   LDA $08
07:A8F5  16  16   CLC
07:A8F6  16  16   ADC $BD41,Y       ; Use the same -11 Y displacement.
07:A8F9  16  16   STA $0008,X       ; Store only the integer Y word.
07:A8FC  16  16   PHD               ; Save the actor direct page.
07:A8FD  16  16   TXA
07:A8FE  16  16   TCD               ; Move the allocated effect address into D.
07:A8FF  16  16   SEP #$30
07:A901   8   8   LDA #$00
07:A903   8   8   JSL $04B967       ; Initialize selector zero on the effect record.
07:A907   8   8   PLD               ; Restore the body direct page.
```

### 07:A908

Restore status on either allocation outcome.

```asm
; Source    M   X   Instruction       Interpretation
07:A908   8   8   PLP               ; Failure arrives with wide indexes, success with byte indexes. PLP restores the byte-mode caller in both cases.
```

### 07:A909

Return to the independent projectile request.

```asm
; Source    M   X   Instruction       Interpretation
07:A909   8   8   RTS               ; The caller has no success test between these two calls.
```

### 02:F263

Shared effect root reached through $00:F5FF.

```asm
; Source    M   X   Instruction       Interpretation
02:F263   8   8   LDA $01
02:F265   8   8   BNE $02:F2A7      ; The lob effect arrives with +$01 equal to one, bypassing the generic descriptor path.
```

### 02:F2A7

Dispatch the already initialized effect.

```asm
; Source    M   X   Instruction       Interpretation
02:F2A7   8   8   LDX $02           ; Its +$02 byte is zero.
02:F2A9   8   8   JMP ($F2AC,X)     ; Offset zero selects the first word at $02:F2AC.
```

### 02:F2CE

Retire this effect on its own terminal marker.

```asm
; Source    M   X   Instruction       Interpretation
02:F2CE   8   8   LDA $0F
02:F2D0   8   8   BPL $02:F2D6      ; With bit 7 clear continue to the update.
02:F2D2   8   8   JML $02D928       ; Jump to $02:D928 to clear local words +$00, +$02 and +$0E. There is no projectile validity test here.
```

### 02:F2D6

Continue a live effect.

```asm
; Source    M   X   Instruction       Interpretation
02:F2D6   8   8   JSL $04B94A       ; Advance its animation state.
02:F2DA   8   8   JML $02D636       ; Submit through the bounds helper and return directly to the wrapper.
```

### 08:BE75

Projectile ID seven, dispatched through the direct-page mode.

```asm
; Source    M   X   Instruction       Interpretation
08:BE75   8   8   LDX $01
08:BE77   8   8   JSR ($BE7B,X)     ; Six words include initialization, motion, cleanup and three return-to-motion paths.
08:BE7A   8   8   RTL
```

### 08:BE87

Initialize a projectile on a separate pass from motion.

```asm
; Source    M   X   Instruction       Interpretation
08:BE87   8   8   LDA #$06
08:BE89   8   8   STA $12           ; Set local class six.
08:BE8B   8   8   LDA #$02
08:BE8D   8   8   STA $01           ; Select active mode two.
08:BE8F   8   8   STZ $3B           ; Clear the drill completion marker.
08:BE91   8   8   LDX $0B           ; Read subtype as an unscaled byte offset.
08:BE93   8   8   JSR ($BE97,X)     ; Zero selects the drill. Two selects the lob.
08:BE96   8   8   RTS
```

### 08:BE9B

Initialize the drill receiver and select launch speed.

```asm
; Source    M   X   Instruction       Interpretation
08:BE9B   8   8   LDA #$02
08:BE9D   8   8   STA $26           ; Contact damage two.
08:BE9F   8   8   LDA #$08
08:BEA1   8   8   STA $27           ; Health eight.
08:BEA3   8   8   STZ $30           ; Enable incoming weapon checks.
08:BEA5   8   8   LDA #$0D
08:BEA7   8   8   STA $28           ; Receiver row $0D.
08:BEA9   8   8   LDA $11
08:BEAB   8   8   BIT #$40
08:BEAD   8   8   REP #$20
08:BEAF  16   8   BNE $08:BEB6      ; Test facing from the preceding byte BIT.
08:BEB1  16   8   LDA #$FFB0        ; Left uses -80 subpixels.
08:BEB4  16   8   BRA $08:BEB9
```

### 08:BEB6

Finish drill initialization.

```asm
; Source    M   X   Instruction       Interpretation
08:BEB6  16   8   LDA #$0050        ; Right uses +80 subpixels.
08:BEB9  16   8   STA $1A           ; Store launch speed.
08:BEBB  16   8   STZ $1C           ; Clear vertical velocity.
08:BEBD  16   8   LDA #$D1CB
08:BEC0  16   8   STA $20           ; Select the paired records at $06:D1CB, half sizes 9 by 7 and 9 by 2.
08:BEC2  16   8   SEP #$20
08:BEC4   8   8   STZ $1E           ; Clear vertical acceleration.
08:BEC6   8   8   LDA #$10
08:BEC8   8   8   STA $35           ; Count 16 slow movements.
08:BECA   8   8   STZ $2F           ; Clear +$2F.
08:BECC   8   8   LDA #$01
08:BECE   8   8   JSL $04B967       ; Initialize selector one.
08:BED2   8   8   RTS
```

### 08:BED3

Initialize the lob while preserving its computed horizontal launch speed.

```asm
; Source    M   X   Instruction       Interpretation
08:BED3   8   8   LDA #$01
08:BED5   8   8   STA $26           ; Contact damage and HP are both one.
08:BED7   8   8   STA $27
08:BED9   8   8   LDA #$01
08:BEDB   8   8   STA $30           ; Inhibit incoming weapons via +$30.
08:BEDD   8   8   LDA #$0D
08:BEDF   8   8   STA $28           ; Store receiver $0D anyway.
08:BEE1   8   8   LDA #$06
08:BEE3   8   8   STA $02           ; Select active substate six.
08:BEE5   8   8   REP #$20
08:BEE7  16   8   LDA #$0500
08:BEEA  16   8   STA $1C           ; Start with +1280 subpixels upward.
08:BEEC  16   8   LDA #$D1D5
08:BEEF  16   8   STA $20           ; Use the two 4 by 4 half-extent records at $06:D1D5.
08:BEF1  16   8   SEP #$20
08:BEF3   8   8   LDA #$40
08:BEF5   8   8   STA $1E           ; Set downward acceleration magnitude 64.
08:BEF7   8   8   STZ $1F           ; Clear horizontal acceleration.
08:BEF9   8   8   LDA #$01
08:BEFB   8   8   STA $2F           ; Set +$2F to one.
08:BEFD   8   8   LDA #$03
08:BEFF   8   8   JSL $04B967       ; Initialize selector three.
08:BF03   8   8   RTS
```

### 08:BF04

Resume mode six.

```asm
; Source    M   X   Instruction       Interpretation
08:BF04   8   8   LDA #$02
08:BF06   8   8   STA $01           ; Return to mode two and process movement.
08:BF08   8   8   BRA $08:BF17
```

### 08:BF0A

Resume mode eight.

```asm
; Source    M   X   Instruction       Interpretation
08:BF0A   8   8   LDA #$02
08:BF0C   8   8   STA $01           ; Return to mode two and process movement.
08:BF0E   8   8   BRA $08:BF17
```

### 08:BF10

Resume mode ten.

```asm
; Source    M   X   Instruction       Interpretation
08:BF10   8   8   LDA #$02
08:BF12   8   8   STA $01           ; Return to mode two and process movement.
08:BF14   8   8   BRA $08:BF17
```

### 08:BF17

Active projectile pass applies movement, checks bounds, then dispatches a subtype-specific action.

```asm
; Source    M   X   Instruction       Interpretation
08:BF17   8   8   JSL $02D7C2       ; Apply acceleration before position updates.
08:BF1B   8   8   JSL $02D636       ; Test the new position.
08:BF1F   8   8   LDA $0E
08:BF21   8   8   BEQ $08:BF31      ; Outside the window skips the action and both post-action calls.
08:BF23   8   8   LDX $02
08:BF25   8   8   JSR ($BF38,X)     ; Use +$02 as a byte offset into four words.
08:BF28   8   8   JSL $04CB74       ; The weapon scan is still called after a returning action requests removal. Its own gates include HP, +$30 and +$0E.
08:BF2C   8   8   JSL $04B94A       ; The common animation advance also runs before returning.
08:BF30   8   8   RTS
```

### 08:BF31

Schedule silent offscreen removal.

```asm
; Source    M   X   Instruction       Interpretation
08:BF31   8   8   LDA #$04
08:BF33   8   8   STA $01           ; Set mode four.
08:BF35   8   8   STA $02           ; Nonzero action suppresses the cleanup explosion.
08:BF37   8   8   RTS
```

### 08:BF40

Perform the drill's first 16 movements without a terrain test.

```asm
; Source    M   X   Instruction       Interpretation
08:BF40   8   8   JSL $04CB31       ; Test the player after the just-completed slow movement.
08:BF44   8   8   DEC $35
08:BF46   8   8   BNE $08:BF66      ; Stay slow until the timer reaches zero.
08:BF48   8   8   LDA #$02
08:BF4A   8   8   JSL $04B967       ; Select the second pose sequence.
08:BF4E   8   8   LDA #$02
08:BF50   8   8   STA $02           ; Enter accelerated flight for the next action.
08:BF52   8   8   LDA $11
08:BF54   8   8   BIT #$40
08:BF56   8   8   REP #$20
08:BF58  16   8   BNE $08:BF5F      ; Right selects positive speed.
08:BF5A  16   8   LDA #$FE00        ; Left sets -512 subpixels.
08:BF5D  16   8   BRA $08:BF62
```

### 08:BF5F

Complete the speed switch.

```asm
; Source    M   X   Instruction       Interpretation
08:BF5F  16   8   LDA #$0200        ; Right sets +512 subpixels.
08:BF62  16   8   STA $1A           ; Replace stored speed only after the sixteenth move.
08:BF64  16   8   SEP #$20
08:BF66   8   8   RTS
```

### 08:BF67

Fast flight checks the player before correcting terrain.

```asm
; Source    M   X   Instruction       Interpretation
08:BF67   8   8   JSL $04CB31       ; Use the taller player-contact record.
08:BF6B   8   8   JSL $04C0F7       ; Resolve terrain on both axes.
08:BF6F   8   8   LDA $2B
08:BF71   8   8   BIT #$03
08:BF73   8   8   BNE $08:BF76      ; Only low bits 0 and 1 begin drilling.
08:BF75   8   8   RTS
```

### 08:BF76

Begin drilling after correction.

```asm
; Source    M   X   Instruction       Interpretation
08:BF76   8   8   JSR $C026         ; Request the attached impact effect.
08:BF79   8   8   LDA #$30
08:BF7B   8   8   STA $35           ; Initialize 48 drilling updates.
08:BF7D   8   8   LDA $11
08:BF7F   8   8   BIT #$40
08:BF81   8   8   REP #$20
08:BF83  16   8   BNE $08:BF8A      ; Choose the facing-specific slow speed.
08:BF85  16   8   LDA #$FFB0        ; Use -80 for left.
08:BF88  16   8   BRA $08:BF8D
```

### 08:BF8A

Commit the drilling phase.

```asm
; Source    M   X   Instruction       Interpretation
08:BF8A  16   8   LDA #$0050        ; Use +80 for right.
08:BF8D  16   8   STA $1A           ; Restore slow movement.
08:BF8F  16   8   SEP #$20
08:BF91   8   8   LDA #$04
08:BF93   8   8   STA $02           ; Change the action to four.
08:BF95   8   8   RTS
```

### 08:BF96

On the last drilling update, signal the impact and return to the outer weapon scan.

```asm
; Source    M   X   Instruction       Interpretation
08:BF96   8   8   JSL $04CB31       ; Check the player before decrementing.
08:BF9A   8   8   DEC $35
08:BF9C   8   8   BNE $08:BFA9      ; A surviving count continues the periodic requests.
08:BF9E   8   8   LDA #$04
08:BFA0   8   8   STA $01           ; Set mode four for the next dispatch.
08:BFA2   8   8   STA $02           ; Also set +$02 to four to suppress explosion.
08:BFA4   8   8   LDA #$02
08:BFA6   8   8   STA $3B           ; Signal completion to effect $16 through +$3B.
08:BFA8   8   8   RTS               ; RTS returns to $08:BF28 even on expiration.
```

### 08:BFA9

Nonterminal drilling updates.

```asm
; Source    M   X   Instruction       Interpretation
08:BFA9   8   8   LDA #$45
08:BFAB   8   8   JSL $01802B       ; Invoke the command service.
08:BFAF   8   8   LDA $35
08:BFB1   8   8   AND #$07
08:BFB3   8   8   BNE $08:BFBA      ; Skip the chip request unless the remaining count is divisible by eight.
08:BFB5   8   8   JSR $BFDF         ; Request a chip at 40, 32, 24, 16 and 8.
08:BFB8   8   8   BRA $08:BFBA      ; Rejoin the common return.
```

### 08:BFBA

Return after drilling.

```asm
; Source    M   X   Instruction       Interpretation
08:BFBA   8   8   RTS               ; The outer update resumes at $08:BF28.
```

### 08:BFBB

A lob prioritizes any terrain side over player contact.

```asm
; Source    M   X   Instruction       Interpretation
08:BFBB   8   8   JSL $04C0F7       ; Correct on both axes first.
08:BFBF   8   8   LDA $2B
08:BFC1   8   8   AND #$0F
08:BFC3   8   8   BNE $08:BFCB      ; Any low-nibble flag skips player contact.
08:BFC5   8   8   JSL $04CB31       ; Otherwise invoke the player check.
08:BFC9   8   8   BEQ $08:BFD1      ; A zero result keeps the lob alive.
08:BFCB   8   8   LDA #$04
08:BFCD   8   8   STA $01           ; Request removal.
08:BFCF   8   8   STZ $02           ; Zero action selects the explosion path.
08:BFD1   8   8   RTS
```

### 08:BFD2

Final projectile dispatch.

```asm
; Source    M   X   Instruction       Interpretation
08:BFD2   8   8   LDA $02
08:BFD4   8   8   BNE $08:BFDA      ; A nonzero action bypasses the explosion.
08:BFD6   8   8   JSL $04D6E0       ; Request a common destruction effect for a lob impact.
08:BFDA   8   8   JSL $02D933       ; Release the record via $02:D933, which preserves coordinate fractions.
08:BFDE   8   8   RTS
```

### 08:C026

Link the wall impact to the drilling projectile by its direct-page address.

```asm
; Source    M   X   Instruction       Interpretation
08:C026   8   8   REP #$10
08:C028   8  16   JSL $02D859       ; Search the same small pool as the lob effect.
08:C02C   8  16   BNE $08:C06D      ; Failure leaves the drilling countdown independent of the effect.
08:C02E   8  16   INC $0000,X       ; Mark the allocated effect active.
08:C031   8  16   LDA #$16
08:C033   8  16   STA $000A,X       ; Select effect $16.
08:C036   8  16   LDA $18
08:C038   8  16   STA $0018,X
08:C03B   8  16   LDA $16
08:C03D   8  16   STA $0016,X
08:C040   8  16   LDA #$04
08:C042   8  16   STA $0012,X
08:C045   8  16   LDA #$0F
08:C047   8  16   STA $000B,X       ; Write subtype $0F.
08:C04A   8  16   LDY #$0016        ; The default X adjustment is +22 pixels.
08:C04D   8  16   LDA $11
08:C04F   8  16   STA $0011,X
08:C052   8  16   BIT #$40
08:C054   8  16   REP #$20
08:C056  16  16   BNE $08:C05B      ; Keep the positive offset for right.
08:C058  16  16   LDY #$FFEA        ; Use -22 for left.
08:C05B  16  16   TYA
08:C05C  16  16   CLC
08:C05D  16  16   ADC $05
08:C05F  16  16   STA $0005,X       ; Store adjusted integer X.
08:C062  16  16   LDA $08
08:C064  16  16   STA $0008,X       ; Copy integer Y.
08:C067  16  16   TDC               ; Get the owner's D while A is wide.
08:C068  16  16   STA $001E,X       ; Save the owner's address in effect +$1E.
08:C06B  16  16   SEP #$20
08:C06D   8  16   SEP #$10          ; Restore byte indexes even if allocation failed.
08:C06F   8   8   RTS
```

### 02:F717

The impact update reads the drill marker after the bounds call.

```asm
; Source    M   X   Instruction       Interpretation
02:F717   8   8   SEP #$20
02:F719   8   8   JSL $02D636       ; Submit at the fixed position.
02:F71D   8   8   REP #$10
02:F71F   8  16   LDX $1E           ; Use the stored owner address as a 16-bit index.
02:F721   8  16   LDA $003B,X       ; Read owner +$3B without separately checking whether that slot is occupied.
02:F724   8  16   SEP #$10
02:F726   8   8   CMP #$02
02:F728   8   8   BEQ $02:F72B      ; Release only on equality with two.
02:F72A   8   8   RTS
```

### 02:F72B

Finish a signaled impact.

```asm
; Source    M   X   Instruction       Interpretation
02:F72B   8   8   JSL $02D928       ; Clear the small record through the common release entry.
02:F72F   8   8   RTS
```

## Sources

- `docs/enemies/native/review/X3-DrimoleW.md`
- `docs/enemies/native/projectile-source.json`
- `XSharp.Enemies.X3/Enemies/Functional/DrimoleW.cs`
- `XSharp.Enemies.X3/Enemies/Functional/DrimoleWDrillingEffect.cs`
- `XSharp.Enemies.X3/Enemies/Functional/X3ProjectileSlots.cs`
- `XSharp.Tests/X3DrimoleWReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/07.xlevel`

## Open questions

- Static review only. Five source placements do not prove spawn order or full-scene parity. Absolute table reads assume the usual X3 data bank $06. Actor records use 64 bytes and small effects use 32. Neither the lifetime in frames of effect $10 nor contention with other actors was measured.
- On the drill's terminal countdown pass the native subroutine returns to $08:BF28, where the outer handler still calls the weapon scan and animation service before next-pass cleanup. DrimoleWShot.UpdateController returns at retirement before its local CheckFirstX3Weapon and ShowPose calls. Other engine passes and eligibility conditions may alter the result. Actual last-tick contacts remain untested.
- The body reads the global weapon ID at $07:A770 on the destruction pass. The managed controller selects its drop row from the attacker in OnTakeDamagePost. Whether another hit can change the global ID between those operations remains open. The allocation effects on tracking, hit responses and subsequent event ordering require a trace.
