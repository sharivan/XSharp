# X3 — Press Disposer request arbitration, linked parts and flood completion

X3 USA B226F7EC59283B05C1E276E2F433893F45027CAC. The only source placement of type 3 ID $5A is stage $0A index 128, subtype zero, (5856,1600) in column 183 at $3C:F5B6. The preceding $45 placement at $3C:F5AE belongs to the lower room. The package matches all 129 source events. Module.cs registers $5A only for stage ten, variant zero. Upstream corridor changes govern access. This actor does not repeat the Bit and Byte outcome test in its initialization. At the expected scroll (5632,1536) the core moves to (5840,1600). Four successful actor requests create independent same-ID children with subtypes one through four. A shared request byte coordinates the nozzle, tether and press. Nozzle destruction first requests cancellation of the tether before a new warning can start. The flood completion byte is written by projectile $1B parameter four after its own marker wait. Defeat advances fortress progression only on the core exit. The slot accesses and immediate operands normally require byte A and byte indexes. REP and SEP delimit word operations. Program-bank tables use raw even byte offsets. Absolute data tables assume the established X3 data bank $06.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$01 | 1 | Routine byte. Zero initializes, two runs and four retires. Higher offsets handle reactions. | `13:C5FD`, `13:C6CA`, `13:CEB9` |
| Actor direct page | +$02 | 1 | Even phase during setup and active role after setup. Children begin at 4+2*subtype. | `13:C60F`, `13:CD45`, `13:C7C5`, `13:CEBB` |
| Actor direct page | +$03 | 1 | Local state, an even index into the active role table. | `13:CC18`, `13:CC67`, `13:CEBD`, `13:CF4D` |
| Actor direct page | +$05 | 2 | Integer X. Dispenser comparisons mask the low byte. | `13:C67C`, `13:CE62`, `13:CCB3`, `13:CE72` |
| Actor direct page | +$08 | 2 | Integer Y. Children add the delta of owner Y. | `13:C685`, `13:CE6B`, `13:CF66`, `13:D179` |
| Actor direct page | +$0A | 1 | ID copied into allocated actor slots. $5A for parts, $67 for links, $68 for pipes. | `13:CD3A`, `13:D0A1`, `13:D1A4` |
| Actor direct page | +$0B | 1 | Zero core, one nozzle, two tether, three roller, four dispenser. | `13:CD3E`, `13:CE54`, `13:CD1C` |
| Actor direct page | +$1A | 2 | Signed horizontal velocity in units of 1/256 pixel. | `13:C782`, `13:CEA1`, `13:D029`, `13:D037` |
| Actor direct page | +$1C | 2 | Signed vertical velocity, positive up. | `13:C9F2`, `13:D022`, `13:D03D` |
| Actor direct page | +$20 | 2 | Current collision descriptor in bank $06. Contact pass temporarily installs the crush record. | `13:CF98`, `13:CFA8` |
| Actor direct page | +$26 | 1 | Contact damage. Core six during ordinary contact and 32 for the crush pass. | `13:C65D`, `13:CF91`, `13:CFA1` |
| Actor direct page | +$35 | 1 | Tether capture latch, cleared when player is released. | `13:CB5C`, `13:CB85`, `13:D055` |
| Actor direct page | +$39 | 1 | Countdown reused for HP fill, warning, press intervals and part timers. | `13:C6A9`, `13:CC7A`, `13:CC84`, `13:CC8E`, `13:CCA0`, `13:CCDF` |
| Actor direct page | +$3A | 1 | Dispenser has already attempted its one request in the current shake cycle. | `13:CC86`, `13:CC92`, `13:CCA2` |
| Actor direct page | +$3B | 1 | Retirement phase. Children can jump directly to four. | `13:CCB9`, `13:CCDB`, `13:CD0A`, `13:CEC1` |
| Actor direct page | +$3E | 2 | Owner slot address. Created using TDC and read through a word index. | `13:CD4B`, `13:CC02`, `13:CC51`, `13:D167`, `13:D0C6`, `13:D1C7` |
| WRAM bank $7F | +$CD90 | 1 | Room request. Zero idle, one tether, two nozzle, three broken, four warning, five cancel nozzle, six cancel tether. | `13:C63F`, `13:CA8F`, `13:CECA`, `13:CF33`, `13:CF3C`, `13:CF44` |
| WRAM bank $7F | +$CD91 | 1 | Cargo occupancy. Bit zero is set on successful allocation and prevents new loads. | `13:CD98`, `13:CD9E`, `13:CFAD`, `13:D13B` |
| WRAM bank $7F | +$CD92 | 2 | First cargo slot address. Left-side trigger reads its integer X. | `13:CDAD`, `13:CEF6`, `13:CFBD`, `13:D14F` |
| WRAM bank $7F | +$CD96 | 1 | Broken nozzle latch. Inhibits new cargo until the flood completes. | `13:CD51`, `13:CEDE`, `13:CEE4` |
| WRAM bank $7F | +$CD97 | 1 | Flood acknowledgement. Gates roller, dispenser and future presses. | `13:CC30`, `13:CD57`, `13:CEC4`, `08:D21B` |
| WRAM bank $7F | +$CD98 | 2 | Core address consulted by projectile update. | `13:C697`, `08:D030` |
| Flood projectile direct page | +$34 | 1 | Movement timer between two marker waits. | `08:D1E2`, `08:D206` |
| Low WRAM | +$1F1F | 2 | Core address published during setup. Defeat clears both bytes. | `13:C694`, `13:CCD3`, `13:CCD6` |
| Low WRAM | +$1F36 | 1 | Incremented during core disposal. Parts bypass this write. | `13:CD25` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:CE5F` | `F3 F1` | `3C` | `3C:F1F3` | `00:DD8B` | Stage $0A stream. Final type 3 record at $3C:F5B6. |
| `80:FAE3` | `C9 FC` | `80` | `80:FCC9` | `80:DD24` | Type 3 ID $5A, word at $FA2F plus $B4. |
| `80:FCCA` | `FD C5 13` | encoded | `13:C5FD` | `80:FCC9` | Press Disposer actor controller. |
| `13:C603` | `0F C6` | `13` | `13:C60F` | `13:C5FF` | Offset $00 selects setup. |
| `13:C605` | `C5 C7` | `13` | `13:C7C5` | `13:C5FF` | Offset $02 selects active control. |
| `13:C607` | `B9 CC` | `13` | `13:CCB9` | `13:C5FF` | Offset $04 selects retirement. |
| `13:C609` | `8B C7` | `13` | `13:C78B` | `13:C5FF` | Offset $06 selects reaction. |
| `13:C60B` | `98 C7` | `13` | `13:C798` | `13:C5FF` | Offset $08 selects force action two. |
| `13:C60D` | `9E C7` | `13` | `13:C79E` | `13:C5FF` | Offset $0A selects shared recovery. |
| `13:C615` | `23 C6` | `13` | `13:C623` | `13:C611` | Offset $00 selects core setup. |
| `13:C617` | `5B C6` | `13` | `13:C65B` | `13:C611` | Offset $02 selects position. |
| `13:C619` | `AC C6` | `13` | `13:C6AC` | `13:C611` | Offset $04 selects HP fill. |
| `13:C61B` | `E6 C6` | `13` | `13:C6E6` | `13:C611` | Offset $06 selects nozzle setup. |
| `13:C61D` | `15 C7` | `13` | `13:C715` | `13:C611` | Offset $08 selects tether setup. |
| `13:C61F` | `3C C7` | `13` | `13:C73C` | `13:C611` | Offset $0A selects roller setup. |
| `13:C621` | `63 C7` | `13` | `13:C763` | `13:C611` | Offset $0C selects dispenser setup. |
| `13:C7CB` | `D5 C7` | `13` | `13:C7D5` | `13:C7C7` | Offset $00 selects core. |
| `13:C7CD` | `7B C9` | `13` | `13:C97B` | `13:C7C7` | Offset $02 selects nozzle. |
| `13:C7CF` | `BF CA` | `13` | `13:CABF` | `13:C7C7` | Offset $04 selects tether. |
| `13:C7D1` | `00 CC` | `13` | `13:CC00` | `13:C7C7` | Offset $06 selects roller. |
| `13:C7D3` | `4F CC` | `13` | `13:CC4F` | `13:C7C7` | Offset $08 selects dispenser. |
| `13:C863` | `6F C8` | `13` | `13:C86F` | `13:C7E2` | Offset $00 selects idle. |
| `13:C865` | `A7 C8` | `13` | `13:C8A7` | `13:C7E2` | Offset $02 selects warning. |
| `13:C867` | `DC C8` | `13` | `13:C8DC` | `13:C7E2` | Offset $04 selects descent. |
| `13:C869` | `2A C9` | `13` | `13:C92A` | `13:C7E2` | Offset $06 selects hold. |
| `13:C86B` | `37 C9` | `13` | `13:C937` | `13:C7E2` | Offset $08 selects retraction. |
| `13:C86D` | `67 C9` | `13` | `13:C967` | `13:C7E2` | Offset $0A selects flood wait. |
| `13:C9B9` | `C5 C9` | `13` | `13:C9C5` | `13:C996` | Offset $00 selects nozzle idle. |
| `13:C9BB` | `00 CA` | `13` | `13:CA00` | `13:C996` | Offset $02 selects outward. |
| `13:C9BD` | `25 CA` | `13` | `13:CA25` | `13:C996` | Offset $04 selects inward. |
| `13:C9BF` | `35 CA` | `13` | `13:CA35` | `13:C996` | Offset $06 selects between shots. |
| `13:C9C1` | `7C CA` | `13` | `13:CA7C` | `13:C996` | Offset $08 selects cooldown. |
| `13:C9C3` | `89 CA` | `13` | `13:CA89` | `13:C996` | Offset $0A selects destruction. |
| `13:CAEC` | `F6 CA` | `13` | `13:CAF6` | `13:CAD3` | Offset $00 selects hidden. |
| `13:CAEE` | `1F CB` | `13` | `13:CB1F` | `13:CAD3` | Offset $02 selects opening. |
| `13:CAF0` | `71 CB` | `13` | `13:CB71` | `13:CAD3` | Offset $04 selects extension. |
| `13:CAF2` | `93 CB` | `13` | `13:CB93` | `13:CAD3` | Offset $06 selects return. |
| `13:CAF4` | `B7 CB` | `13` | `13:CBB7` | `13:CAD3` | Offset $08 selects closing. |
| `13:CC22` | `28 CC` | `13` | `13:CC28` | `13:CC1A` | Offset $00 selects roller. |
| `13:CC24` | `3B CC` | `13` | `13:CC3B` | `13:CC1A` | Offset $02 selects roller transition. |
| `13:CC26` | `4E CC` | `13` | `13:CC4E` | `13:CC1A` | Offset $04 selects idle. |
| `13:CC71` | `77 CC` | `13` | `13:CC77` | `13:CC69` | Offset $00 selects travel. |
| `13:CC73` | `8E CC` | `13` | `13:CC8E` | `13:CC69` | Offset $02 selects shake. |
| `13:CC75` | `B8 CC` | `13` | `13:CCB8` | `13:CC69` | Offset $04 selects idle. |
| `13:CCBF` | `C5 CC` | `13` | `13:CCC5` | `13:CCBB` | Offset $00 selects initial retirement. |
| `13:CCC1` | `F8 CC` | `13` | `13:CCF8` | `13:CCBB` | Offset $02 selects delayed exit. |
| `13:CCC3` | `1C CD` | `13` | `13:CD1C` | `13:CCBB` | Offset $04 selects final cleanup. |
| `80:F90E` | `C0 F9` | `80` | `80:F9C0` | `80:DCBD` | Projectile ID $1B bridge. |
| `80:F9C1` | `FD CE 08` | encoded | `08:CEFD` | `80:F9C0` | Projectile family used by all three requests. |
| `08:CF03` | `0F CF` | `08` | `08:CF0F` | `08:CEFF` | Offset $00 selects projectile setup. |
| `08:CF05` | `2A D0` | `08` | `08:D02A` | `08:CEFF` | Offset $02 selects projectile update. |
| `08:CF29` | `7A CF` | `08` | `08:CF7A` | `08:CF21` | Projectile parameter four at $CF25+4 initializes flooding. |
| `08:D05C` | `C0 D1` | `08` | `08:D1C0` | `08:D04B` | Action four at $D058+4 updates flooding. |
| `08:D1CE` | `D6 D1` | `08` | `08:D1D6` | `08:D1C2` | Offset $00 selects first marker. |
| `08:D1D0` | `FD D1` | `08` | `08:D1FD` | `08:D1C2` | Offset $02 selects movement. |
| `08:D1D2` | `15 D2` | `08` | `08:D215` | `08:D1C2` | Offset $04 selects final marker. |
| `08:D1D4` | `47 D2` | `08` | `08:D247` | `08:D1C2` | Offset $06 selects inert. |
| `13:CE60` | `9D CE` | `06` | `06:CE9D` | `13:CE5F` | DB-relative camera offsets, five pairs of words. Core reference (208,64), nozzle (162,57), tether (221,43), roller (248,168), dispenser (136,8). |
| `13:CF5B` | `B1 CE` | `06` | `06:CEB1` | `13:CF5A` | DB-relative word steps, +4 descending and -1 rising. |
| `13:D1DB` | `B5 CE` | `06` | `06:CEB5` | `13:D1DA` | Three relative word pairs (14,-1), (21,-1), (28,-1). |
| `13:CD2E` | `A7 D8 02` | encoded | `02:D8A7` | `13:CD2D` | Scan 15 actor entries at $0D18 through $1098 in $40-byte strides. X holds the slot address. Z is set for success. |
| `13:CD5E` | `DE D8 02` | encoded | `02:D8DE` | `13:CD5D` | Projectile allocator returns a word index and clears Z on exhaustion. |
| `13:C62C` | `5C E1 02` | encoded | `02:E15C` | `13:C62B` | Load common defaults. The five-byte record for $5A starts at $06:E44B. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD80

Select the stage event stream.

```asm
; Source    M   X   Instruction       Interpretation
00:DD80   8   8   LDA #$3C
00:DD82   8   8   PHA
00:DD83   8   8   PLB               ; Install DB=$3C.
00:DD84   8   8   LDA $1FAE
00:DD87   8   8   ASL A             ; Double stage ten.
00:DD88   8   8   TAX
00:DD89   8   8   REP #$20
00:DD8B  16   8   LDA $CE4B,X       ; The word at $3C:CE5F selects the source stream.
```

### 80:DD20

Dispatch by type 3 event ID.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A             ; Double $5A to offset $B4.
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Program-bank word at $80:FAE3 selects the veneer.
```

### 80:FCC9

Enter the controller.

```asm
; Source    M   X   Instruction       Interpretation
80:FCC9   8   8   JSL $13C5FD       ; Call bank $13 with the actor direct page.
80:FCCD   8   8   RTS               ; Return to the near dispatcher.
```

### 13:C5FD

Select the actor lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
13:C5FD   8   8   LDX $01           ; Read an even routine byte.
13:C5FF   8   8   JSR ($C603,X)     ; Six same-bank words lead to the lifecycle routines.
13:C602   8   8   RTL
```

### 13:C60F

Choose the body or part initializer.

```asm
; Source    M   X   Instruction       Interpretation
13:C60F   8   8   LDX $02
13:C611   8   8   JSR ($C615,X)     ; The core uses offsets zero through four. The children enter at six through twelve.
13:C614   8   8   RTS
```

### 13:C623

Set up the upper-room encounter.

```asm
; Source    M   X   Instruction       Interpretation
13:C623   8   8   LDY #$01
13:C625   8   8   LDA #$F6
13:C627   8   8   JSL $00856D
13:C62B   8   8   JSL $02E15C       ; Initialize from the common five-byte event definition.
13:C62F   8   8   LDA #$02
13:C631   8   8   STA $02           ; Advance the introduction while keeping routine zero.
13:C633   8   8   STZ $01           ; Undo the common active-routine write for the core.
13:C635   8   8   STZ $03
13:C637   8   8   STZ $37
13:C639   8   8   JSL $04D1CA       ; Request player restraint.
13:C63D   8   8   LDA #$00
13:C63F   8   8   STA $7FCD90       ; Clear the request byte.
13:C643   8   8   JSR $D1ED         ; Prepare the stage effect.
13:C646   8   8   LDY #$01
13:C648   8   8   JSR $CD2D         ; Request nozzle subtype one.
13:C64B   8   8   LDY #$02
13:C64D   8   8   JSR $CD2D         ; Request tether subtype two.
13:C650   8   8   LDY #$03
13:C652   8   8   JSR $CD2D         ; Request roller subtype three.
13:C655   8   8   LDY #$04
13:C657   8   8   JSR $CD2D         ; Request dispenser subtype four.
13:C65A   8   8   RTS
```

### 13:C65B

Position the core and publish its address.

```asm
; Source    M   X   Instruction       Interpretation
13:C65B   8   8   LDA #$06
13:C65D   8   8   STA $26           ; Override contact damage to six.
13:C65F   8   8   STZ $27           ; Clear HP for the fill.
13:C661   8   8   STZ $18
13:C663   8   8   LDA #$0C
13:C665   8   8   STA $12
13:C667   8   8   STZ $2F
13:C669   8   8   LDA #$09
13:C66B   8   8   STA $11
13:C66D   8   8   STA $38
13:C66F   8   8   LDA $28
13:C671   8   8   STA $1F57         ; Publish receiver $1B.
13:C674   8   8   REP #$21          ; Widen A and clear carry.
13:C676  16   8   LDA #$00D0
13:C679  16   8   ADC $1E5D
13:C67C  16   8   STA $05           ; Use camera X plus 208, independent of placement X.
13:C67E  16   8   LDA #$0040
13:C681  16   8   CLC
13:C682  16   8   ADC $1E60
13:C685  16   8   STA $08           ; Use camera Y plus 64.
13:C687  16   8   LDA #$CE57
13:C68A  16   8   STA $20           ; Select core descriptor $CE57.
13:C68C  16   8   LDA #$FD00
13:C68F  16   8   STA $1C           ; Store signed word $FD00.
13:C691  16   8   STZ $1A
13:C693  16   8   TDC
13:C694  16   8   STA $1F1F         ; Publish D at $1F1F.
13:C697  16   8   STA $7FCD98       ; Keep a second word link for projectiles.
13:C69B  16   8   SEP #$20
13:C69D   8   8   LDA #$04
13:C69F   8   8   STA $02           ; Enter the fill phase.
13:C6A1   8   8   LDA #$01
13:C6A3   8   8   STA $7FCD91       ; Set the cargo gate during fill.
13:C6A7   8   8   LDA #$1E
13:C6A9   8   8   STA $39           ; Seed 30 updates.
13:C6AB   8   8   RTS
```

### 13:C6AC

Apply one HP increment on expiry.

```asm
; Source    M   X   Instruction       Interpretation
13:C6AC   8   8   DEC $39
13:C6AE   8   8   BNE $13:C6E5      ; Return until the timer expires.
13:C6B0   8   8   LDA #$02
13:C6B2   8   8   STA $39           ; Reload two before checking the current HP.
13:C6B4   8   8   LDA $27
13:C6B6   8   8   AND #$7F
13:C6B8   8   8   CMP #$20
13:C6BA   8   8   BEQ $13:C6C8      ; Already at 32 selects release. The final increment itself does not release.
13:C6BC   8   8   INC A
13:C6BD   8   8   ORA #$80
13:C6BF   8   8   STA $27           ; Write the incremented value with bit 7 set.
13:C6C1   8   8   LDA #$15
13:C6C3   8   8   JSL $01802B
13:C6C7   8   8   RTS
```

### 13:C6C8

Begin combat after the separate full-HP check.

```asm
; Source    M   X   Instruction       Interpretation
13:C6C8   8   8   LDA #$02
13:C6CA   8   8   STA $01           ; Set routine two and clear action and substate.
13:C6CC   8   8   STZ $02
13:C6CE   8   8   STZ $03
13:C6D0   8   8   LDY #$0C
13:C6D2   8   8   JSR $CF6B         ; Request map program twelve.
13:C6D5   8   8   JSL $04D1EF       ; Request release.
13:C6D9   8   8   LDA #$1A
13:C6DB   8   8   JSL $0084BC
13:C6DF   8   8   LDA #$00
13:C6E1   8   8   STA $7FCD91       ; Clear the cargo gate. The first idle countdown inherits two ticks.
13:C6E5   8   8   RTS
```

### 13:C6E6

Initialize the nozzle.

```asm
; Source    M   X   Instruction       Interpretation
13:C6E6   8   8   JSL $02E15C
13:C6EA   8   8   LDA #$0D
13:C6EC   8   8   JSL $04B967
13:C6F0   8   8   STZ $2F
13:C6F2   8   8   JSR $CE4E         ; Resolve the subtype position.
13:C6F5   8   8   LDA $11
13:C6F7   8   8   STA $38
13:C6F9   8   8   REP #$20
13:C6FB  16   8   LDA #$CE61
13:C6FE  16   8   STA $20           ; Set descriptor $CE61.
13:C700  16   8   SEP #$20
13:C702   8   8   LDA #$02
13:C704   8   8   STA $02           ; Select active action two.
13:C706   8   8   LDA #$08
13:C708   8   8   STA $12
13:C70A   8   8   LDA #$00
13:C70C   8   8   STA $7FCD96       ; Clear the broken latch.
13:C710   8   8   STA $7FCD97       ; Clear flood completion.
13:C714   8   8   RTS
```

### 13:C715

Initialize the tether.

```asm
; Source    M   X   Instruction       Interpretation
13:C715   8   8   JSL $02E15C
13:C719   8   8   LDA #$15
13:C71B   8   8   JSL $04B967
13:C71F   8   8   LDA #$01
13:C721   8   8   STA $30           ; Set the local protection byte.
13:C723   8   8   JSR $CE4E         ; Position using subtype two.
13:C726   8   8   LDA #$0D
13:C728   8   8   STA $28           ; Override receiver to $0D.
13:C72A   8   8   LDA #$06
13:C72C   8   8   STA $12
13:C72E   8   8   REP #$20
13:C730  16   8   LDA #$CE6B
13:C733  16   8   STA $20           ; Select $CE6B.
13:C735  16   8   SEP #$20
13:C737   8   8   LDA #$04
13:C739   8   8   STA $02           ; Use action four.
13:C73B   8   8   RTS
```

### 13:C73C

Initialize the roller.

```asm
; Source    M   X   Instruction       Interpretation
13:C73C   8   8   JSL $02E15C
13:C740   8   8   LDA #$01
13:C742   8   8   JSL $04B967
13:C746   8   8   LDA #$01
13:C748   8   8   STA $30
13:C74A   8   8   JSR $CE4E         ; Position using subtype three.
13:C74D   8   8   LDA #$20
13:C74F   8   8   STA $26           ; Set contact damage to 32.
13:C751   8   8   LDA #$06
13:C753   8   8   STA $12
13:C755   8   8   REP #$20
13:C757  16   8   LDA #$CE75
13:C75A  16   8   STA $20           ; Select $CE75.
13:C75C  16   8   SEP #$20
13:C75E   8   8   LDA #$06
13:C760   8   8   STA $02           ; Use action six.
13:C762   8   8   RTS
```

### 13:C763

Initialize the dispenser.

```asm
; Source    M   X   Instruction       Interpretation
13:C763   8   8   JSL $02E15C
13:C767   8   8   LDA #$00
13:C769   8   8   JSL $04B967
13:C76D   8   8   LDA #$01
13:C76F   8   8   STA $30
13:C771   8   8   JSR $CE4E         ; Position using subtype four.
13:C774   8   8   LDA #$02
13:C776   8   8   STA $12
13:C778   8   8   REP #$20
13:C77A  16   8   LDA #$CE7F
13:C77D  16   8   STA $20           ; Select $CE7F.
13:C77F  16   8   LDA #$0080
13:C782  16   8   STA $1A           ; Set X speed to 128 subpixels per update.
13:C784  16   8   SEP #$20
13:C786   8   8   LDA #$08
13:C788   8   8   STA $02           ; Use action eight.
13:C78A   8   8   RTS
```

### 13:C78B

Dispatch a shared reaction.

```asm
; Source    M   X   Instruction       Interpretation
13:C78B   8   8   LDA $33
13:C78D   8   8   BMI $13:C793      ; Bit 7 bypasses the countdown.
13:C78F   8   8   DEC $30
13:C791   8   8   BNE $13:C7C5      ; Nonzero after the decrement continues the action.
13:C793   8   8   JSL $02DB3F       ; Transfer the expired case to the shared response.
13:C797   8   8   RTS
```

### 13:C798

Resume action two.

```asm
; Source    M   X   Instruction       Interpretation
13:C798   8   8   LDA #$02
13:C79A   8   8   STA $02           ; Set the nozzle action before jumping to the active dispatcher.
13:C79C   8   8   BRA $13:C7C5
```

### 13:C79E

Separate core and part recovery.

```asm
; Source    M   X   Instruction       Interpretation
13:C79E   8   8   JSL $02DDFE       ; Call the shared reaction update.
13:C7A2   8   8   LDA $0B
13:C7A4   8   8   BEQ $13:C7BB      ; Zero subtype follows the core test.
13:C7A6   8   8   LDA $27
13:C7A8   8   8   BEQ $13:C7AE      ; Zero or negative HP enters the part transition.
13:C7AA   8   8   BMI $13:C7AE
13:C7AC   8   8   BRA $13:C7C5      ; Positive HP resumes the active path.
```

### 13:C7AE

Arm the part destruction phase.

```asm
; Source    M   X   Instruction       Interpretation
13:C7AE   8   8   LDA #$02
13:C7B0   8   8   STA $01           ; Restore routine two.
13:C7B2   8   8   LDA #$20
13:C7B4   8   8   STA $39           ; Seed 32 ticks.
13:C7B6   8   8   LDA #$0A
13:C7B8   8   8   STA $03           ; Select local offset ten.
13:C7BA   8   8   RTS
```

### 13:C7BB

Test core removal after the shared recovery.

```asm
; Source    M   X   Instruction       Interpretation
13:C7BB   8   8   LDA $01
13:C7BD   8   8   CMP #$04
13:C7BF   8   8   BNE $13:C7C5      ; Continue if the routine is not four.
13:C7C1   8   8   STZ $27           ; Otherwise clear HP and join core defeat.
13:C7C3   8   8   BRA $13:C81A
```

### 13:C7C5

Dispatch the active actor role.

```asm
; Source    M   X   Instruction       Interpretation
13:C7C5   8   8   LDX $02
13:C7C7   8   8   JSR ($C7CB,X)     ; Five words distinguish the core and four same-ID parts.
13:C7CA   8   8   RTS
```

### 13:C7D5

Process movement, player contact and weapon passes in order.

```asm
; Source    M   X   Instruction       Interpretation
13:C7D5   8   8   JSL $04D8D5
13:C7D9   8   8   JSL $02DF64       ; Run flash and receiver maintenance.
13:C7DD   8   8   JSR $D299         ; Update the display flag.
13:C7E0   8   8   LDX $03
13:C7E2   8   8   JSR ($C863,X)     ; Call the current press state before checking contacts.
13:C7E5   8   8   JSL $02D636
13:C7E9   8   8   JSL $04CB31       ; Check player contact first.
13:C7ED   8   8   JSL $04CB74       ; Test the primary receiver.
13:C7F1   8   8   BMI $13:C81A      ; Negative enters defeat.
13:C7F3   8   8   BNE $13:C84B      ; A nonzero surviving result takes the hit path.
13:C7F5   8   8   LDA $28
13:C7F7   8   8   PHA               ; Preserve the receiver byte on a zero result.
13:C7F8   8   8   LDA #$0D
13:C7FA   8   8   STA $28           ; Use receiver $0D for the guard.
13:C7FC   8   8   REP #$20
13:C7FE  16   8   LDA #$CE93
13:C801  16   8   STA $20           ; Switch to descriptor $CE93.
13:C803  16   8   SEP #$20
13:C805   8   8   JSL $04CB31
13:C809   8   8   JSL $04CB74       ; Check the guard after its player contact.
13:C80D   8   8   REP #$20
13:C80F  16   8   LDA #$CE57
13:C812  16   8   STA $20           ; Restore $CE57.
13:C814  16   8   SEP #$20
13:C816   8   8   PLA
13:C817   8   8   STA $28           ; Restore the saved receiver.
13:C819   8   8   RTS
```

### 13:C81A

Enter core defeat.

```asm
; Source    M   X   Instruction       Interpretation
13:C81A   8   8   LDA #$7F
13:C81C   8   8   STA $1F45
13:C81F   8   8   STA $1F4F
13:C822   8   8   LDA #$04
13:C824   8   8   STA $01           ; Select routine four.
13:C826   8   8   STZ $02
13:C828   8   8   STZ $03
13:C82A   8   8   STZ $3B           ; Reset the defeat phase.
13:C82C   8   8   STZ $34
13:C82E   8   8   LDA #$04
13:C830   8   8   TRB $1FA9         ; Clear bit 2 in both encounter flags.
13:C833   8   8   TRB $1FAA
13:C836   8   8   LDA #$04
13:C838   8   8   TRB $00C1         ; Clear the corresponding display bits.
13:C83B   8   8   TRB $00C2
13:C83E   8   8   LDY #$01
13:C840   8   8   LDA #$F6
13:C842   8   8   JSL $00856D
13:C846   8   8   JSL $04D1CA       ; Request player restraint.
13:C84A   8   8   RTS
```

### 13:C84B

Start a surviving-hit reaction.

```asm
; Source    M   X   Instruction       Interpretation
13:C84B   8   8   LDA #$21
13:C84D   8   8   JSL $018000
13:C851   8   8   LDA #$3C
13:C853   8   8   STA $37           ; Set a 60-count flash.
13:C855   8   8   LDA #$01
13:C857   8   8   STA $28           ; Set temporary receiver one.
13:C859   8   8   LDA #$02
13:C85B   8   8   TRB $00C1         ; Clear bit 1.
13:C85E   8   8   LDA #$0E
13:C860   8   8   TRB $11           ; Clear bits one through three of the actor flags.
13:C862   8   8   RTS
```

### 13:C86F

Evaluate the press trigger.

```asm
; Source    M   X   Instruction       Interpretation
13:C86F   8   8   JSR $CEC4         ; Test the shared request and positions.
13:C872   8   8   BEQ $13:C87D      ; Zero continues to idle scheduling.
13:C874   8   8   LDA #$02
13:C876   8   8   STA $03           ; Nonzero chooses warning.
13:C878   8   8   LDA #$30
13:C87A   8   8   STA $39           ; Load 48 updates.
13:C87C   8   8   RTS
```

### 13:C87D

Schedule the next independent attack.

```asm
; Source    M   X   Instruction       Interpretation
13:C87D   8   8   LDA $7FCD90
13:C881   8   8   BNE $13:C897      ; Return immediately for any outstanding request without touching the countdown.
13:C883   8   8   LDA $7FCD97
13:C887   8   8   BNE $13:C898      ; A completed flood takes the tether-only path.
13:C889   8   8   DEC $39
13:C88B   8   8   BNE $13:C897      ; Wait for a zero result after decrement.
13:C88D   8   8   LDA #$02
13:C88F   8   8   STA $7FCD90       ; Request the nozzle.
13:C893   8   8   LDA #$3C
13:C895   8   8   STA $39           ; Reload 60.
13:C897   8   8   RTS
```

### 13:C898

Schedule a tether after flooding.

```asm
; Source    M   X   Instruction       Interpretation
13:C898   8   8   DEC $39
13:C89A   8   8   BNE $13:C8A6      ; Wait until the countdown expires.
13:C89C   8   8   LDA #$01
13:C89E   8   8   STA $7FCD90       ; Request one instead of two.
13:C8A2   8   8   LDA #$3C
13:C8A4   8   8   STA $39           ; Reload 60.
13:C8A6   8   8   RTS
```

### 13:C8A7

Finish the warning.

```asm
; Source    M   X   Instruction       Interpretation
13:C8A7   8   8   DEC $39
13:C8A9   8   8   BNE $13:C8C7      ; Nonfinal updates toggle position.
13:C8AB   8   8   REP #$20
13:C8AD  16   8   LDA #$0200
13:C8B0  16   8   STA $1EA4         ; Restore the baseline parameter.
13:C8B3  16   8   LDA #$0040
13:C8B6  16   8   CLC
13:C8B7  16   8   ADC $1E60
13:C8BA  16   8   STA $08           ; Reset core Y to camera plus 64.
13:C8BC  16   8   SEP #$20
13:C8BE   8   8   LDA #$04
13:C8C0   8   8   STA $03           ; Select descent.
13:C8C2   8   8   LDA #$14
13:C8C4   8   8   STA $39           ; Set the 20-count timer.
13:C8C6   8   8   RTS
```

### 13:C8C7

Alternate a two-pixel warning displacement.

```asm
; Source    M   X   Instruction       Interpretation
13:C8C7   8   8   REP #$20
13:C8C9  16   8   LDA $1EA4
13:C8CC  16   8   EOR #$0002        ; Toggle bit one in the background parameter.
13:C8CF  16   8   STA $1EA4
13:C8D2  16   8   LDA $08
13:C8D4  16   8   EOR #$0002        ; Toggle the same bit in integer body Y.
13:C8D7  16   8   STA $08
13:C8D9  16   8   SEP #$20
13:C8DB   8   8   RTS
```

### 13:C8DC

Run crush checks before advancing the descent.

```asm
; Source    M   X   Instruction       Interpretation
13:C8DC   8   8   JSR $CF8C         ; Apply the temporary crush contact descriptor.
13:C8DF   8   8   JSR $D13B         ; Check a tracked load before moving.
13:C8E2   8   8   DEC $39
13:C8E4   8   8   BNE $13:C91E      ; Nonfinal steps use the signed movement table.
13:C8E6   8   8   LDA #$49
13:C8E8   8   8   JSL $01802B
13:C8EC   8   8   LDA #$3C
13:C8EE   8   8   JSL $04D599       ; Request 60 ticks of shake.
13:C8F2   8   8   REP #$20
13:C8F4  16   8   LDA #$01B0
13:C8F7  16   8   STA $1EA4
13:C8FA  16   8   LDA #$0040
13:C8FD  16   8   CLC
13:C8FE  16   8   ADC $1E60
13:C901  16   8   CLC
13:C902  16   8   ADC #$0050
13:C905  16   8   STA $08           ; Snap Y to camera plus 144 on the twentieth dispatch.
13:C907  16   8   SEP #$20
13:C909   8   8   LDA $7FCD97
13:C90D   8   8   BNE $13:C915      ; An already flooded room skips the flood launch.
13:C90F   8   8   LDA $7FCD96
13:C913   8   8   BNE $13:C922      ; A broken nozzle otherwise selects the flood branch.
13:C915   8   8   LDA #$06
13:C917   8   8   STA $03           ; Enter the down state.
13:C919   8   8   LDA #$78
13:C91B   8   8   STA $39           ; Hold for 120 ticks.
13:C91D   8   8   RTS
```

### 13:C91E

Move on an intermediate descent update.

```asm
; Source    M   X   Instruction       Interpretation
13:C91E   8   8   JSR $CF4D         ; Add four pixels using the indexed step table.
13:C921   8   8   RTS
```

### 13:C922

Enter the flood wait regardless of allocation result.

```asm
; Source    M   X   Instruction       Interpretation
13:C922   8   8   JSR $CE11         ; Request projectile $1B mode four.
13:C925   8   8   LDA #$0A
13:C927   8   8   STA $03           ; Write offset ten without testing a return flag.
13:C929   8   8   RTS
```

### 13:C92A

Count the down interval.

```asm
; Source    M   X   Instruction       Interpretation
13:C92A   8   8   DEC $39
13:C92C   8   8   BNE $13:C936      ; Wait for zero.
13:C92E   8   8   LDA #$50
13:C930   8   8   STA $39           ; Seed 80 rising ticks.
13:C932   8   8   LDA #$08
13:C934   8   8   STA $03           ; Select rise.
13:C936   8   8   RTS
```

### 13:C937

Finish retraction.

```asm
; Source    M   X   Instruction       Interpretation
13:C937   8   8   DEC $39
13:C939   8   8   BNE $13:C963      ; Intermediate steps use the negative table word.
13:C93B   8   8   REP #$20
13:C93D  16   8   LDA #$0200
13:C940  16   8   STA $1EA4
13:C943  16   8   LDA #$0040
13:C946  16   8   CLC
13:C947  16   8   ADC $1E60
13:C94A  16   8   STA $08           ; Restore camera Y plus 64.
13:C94C  16   8   SEP #$20
13:C94E   8   8   LDA #$3C
13:C950   8   8   STA $39           ; Reload 60.
13:C952   8   8   LDA $7FCD90
13:C956   8   8   CMP #$03
13:C958   8   8   BEQ $13:C960      ; Preserve a pending broken-nozzle request three.
13:C95A   8   8   LDA #$01
13:C95C   8   8   STA $7FCD90       ; Otherwise request tether one.
13:C960   8   8   STZ $03           ; Return to idle.
13:C962   8   8   RTS
```

### 13:C963

Move on a rising update.

```asm
; Source    M   X   Instruction       Interpretation
13:C963   8   8   JSR $CF4D         ; Use the signed minus-one step.
13:C966   8   8   RTS
```

### 13:C967

Wait for the flood actor to acknowledge completion.

```asm
; Source    M   X   Instruction       Interpretation
13:C967   8   8   LDA $7FCD97
13:C96B   8   8   BEQ $13:C97A      ; No local timeout or retry on zero.
13:C96D   8   8   LDA #$32
13:C96F   8   8   STA $39           ; Load a shorter hold of 50.
13:C971   8   8   LDY #$0D
13:C973   8   8   JSR $CF6B         ; Request restoration program thirteen.
13:C976   8   8   LDA #$06
13:C978   8   8   STA $03           ; Reuse the down timer.
13:C97A   8   8   RTS
```

### 13:C97B

Check the nozzle owner and process the independent receiver.

```asm
; Source    M   X   Instruction       Interpretation
13:C97B   8   8   LDA $38
13:C97D   8   8   TSB $11
13:C97F   8   8   JSR $D165         ; Follow the core vertical displacement.
13:C982   8   8   REP #$10
13:C984   8  16   LDX $3E           ; Read the saved owner address.
13:C986   8  16   LDA $0000,X
13:C989   8  16   BEQ $13:C9AA      ; Inactive owner retires the nozzle.
13:C98B   8  16   LDA $0001,X
13:C98E   8  16   CMP #$04
13:C990   8  16   BEQ $13:C9AA      ; So does owner routine four.
13:C992   8  16   SEP #$10
13:C994   8   8   LDX $03
13:C996   8   8   JSR ($C9B9,X)     ; Call the nozzle state.
13:C999   8   8   JSL $02D636
13:C99D   8   8   JSL $04CB74       ; Test its own receiver.
13:C9A1   8   8   BMI $13:C9B0      ; Negative starts a 32-tick destruction.
13:C9A3   8   8   BEQ $13:C9A9
13:C9A5   8   8   LDA #$0E
13:C9A7   8   8   TRB $11           ; A surviving hit clears flag bits.
13:C9A9   8   8   RTS
```

### 13:C9AA

Retire a detached nozzle.

```asm
; Source    M   X   Instruction       Interpretation
13:C9AA   8  16   SEP #$10          ; Restore byte indexes.
13:C9AC   8   8   JSR $CEB7         ; Mark the child for disposal.
13:C9AF   8   8   RTS
```

### 13:C9B0

Delay the broken-nozzle request.

```asm
; Source    M   X   Instruction       Interpretation
13:C9B0   8   8   LDA #$20
13:C9B2   8   8   STA $39           ; Store 32 ticks.
13:C9B4   8   8   LDA #$0A
13:C9B6   8   8   STA $03           ; Select the breaking handler.
13:C9B8   8   8   RTS
```

### 13:C9C5

Start a four-shot nozzle cycle.

```asm
; Source    M   X   Instruction       Interpretation
13:C9C5   8   8   LDA $7FCD90
13:C9C9   8   8   CMP #$02
13:C9CB   8   8   BNE $13:C9FF      ; Only request two enters.
13:C9CD   8   8   LDA #$02
13:C9CF   8   8   STA $3B           ; Two groups.
13:C9D1   8   8   LDA #$02
13:C9D3   8   8   STA $3A           ; Two shots per group.
13:C9D5   8   8   LDY #$00
13:C9D7   8   8   JSR $D197         ; Request attachments numbered zero, one and two.
13:C9DA   8   8   LDY #$01
13:C9DC   8   8   JSR $D197
13:C9DF   8   8   LDY #$02
13:C9E1   8   8   JSR $D197
13:C9E4   8   8   LDA #$04
13:C9E6   8   8   STA $39           ; Set four motion steps.
13:C9E8   8   8   REP #$20
13:C9EA  16   8   LDA #$0200
13:C9ED  16   8   STA $1A           ; X speed is +512 subpixels.
13:C9EF  16   8   LDA #$0200
13:C9F2  16   8   STA $1C           ; Positive-up Y speed is also +512.
13:C9F4  16   8   SEP #$20
13:C9F6   8   8   LDA #$02
13:C9F8   8   8   STA $03           ; Enter outward motion.
13:C9FA   8   8   LDY #$0E
13:C9FC   8   8   JSR $D002
13:C9FF   8   8   RTS
```

### 13:CA00

Reverse the nozzle after four moves.

```asm
; Source    M   X   Instruction       Interpretation
13:CA00   8   8   JSL $02D78E       ; Integrate before decrementing.
13:CA04   8   8   DEC $39
13:CA06   8   8   BNE $13:CA24      ; Hold direction until zero.
13:CA08   8   8   LDA #$04
13:CA0A   8   8   STA $39
13:CA0C   8   8   REP #$20
13:CA0E  16   8   LDA $1A
13:CA10  16   8   EOR #$FFFF
13:CA13  16   8   INC A
13:CA14  16   8   STA $1A           ; Complement and increment X for exact negation.
13:CA16  16   8   LDA $1C
13:CA18  16   8   EOR #$FFFF
13:CA1B  16   8   INC A
13:CA1C  16   8   STA $1C           ; Do the same for Y.
13:CA1E  16   8   SEP #$20
13:CA20   8   8   LDA #$04
13:CA22   8   8   STA $03           ; Enter inward motion.
13:CA24   8   8   RTS
```

### 13:CA25

Fire at the end of the return stroke.

```asm
; Source    M   X   Instruction       Interpretation
13:CA25   8   8   JSL $02D78E
13:CA29   8   8   DEC $39
13:CA2B   8   8   BNE $13:CA34      ; Wait for all four moves.
13:CA2D   8   8   JSR $CDD0         ; Attempt a shot.
13:CA30   8   8   LDA #$06
13:CA32   8   8   STA $03           ; Enter the between-shots state.
13:CA34   8   8   RTS
```

### 13:CA35

Decide whether to repeat the recoil.

```asm
; Source    M   X   Instruction       Interpretation
13:CA35   8   8   LDA $7FCD90
13:CA39   8   8   CMP #$05
13:CA3B   8   8   BEQ $13:CA60      ; Request five cancels between shots.
13:CA3D   8   8   DEC $3A
13:CA3F   8   8   BNE $13:CA49      ; Continue the current pair if nonzero.
13:CA41   8   8   DEC $3B
13:CA43   8   8   BEQ $13:CA6E      ; The second completed pair enters cooldown.
13:CA45   8   8   LDA #$02
13:CA47   8   8   STA $3A           ; Reset the inner count.
13:CA49   8   8   LDA #$04
13:CA4B   8   8   STA $39           ; Reload four.
13:CA4D   8   8   REP #$20
13:CA4F  16   8   LDA #$0200
13:CA52  16   8   STA $1A
13:CA54  16   8   LDA #$0200
13:CA57  16   8   STA $1C
13:CA59  16   8   SEP #$20
13:CA5B   8   8   LDA #$02
13:CA5D   8   8   STA $03           ; Resume outward motion.
13:CA5F   8   8   RTS
```

### 13:CA60

Acknowledge nozzle cancellation.

```asm
; Source    M   X   Instruction       Interpretation
13:CA60   8   8   LDY #$13
13:CA62   8   8   JSR $D002
13:CA65   8   8   LDA #$00
13:CA67   8   8   STA $7FCD90       ; Clear the shared request.
13:CA6B   8   8   STZ $03           ; Return to idle.
13:CA6D   8   8   RTS
```

### 13:CA6E

Begin nozzle cooldown.

```asm
; Source    M   X   Instruction       Interpretation
13:CA6E   8   8   LDY #$13
13:CA70   8   8   JSR $D002
13:CA73   8   8   LDA #$3C
13:CA75   8   8   STA $39           ; Wait sixty updates.
13:CA77   8   8   LDA #$08
13:CA79   8   8   STA $03           ; Select offset eight.
13:CA7B   8   8   RTS
```

### 13:CA7C

Finish nozzle cooldown.

```asm
; Source    M   X   Instruction       Interpretation
13:CA7C   8   8   DEC $39
13:CA7E   8   8   BNE $13:CA88      ; Wait for zero.
13:CA80   8   8   LDA #$01
13:CA82   8   8   STA $7FCD90       ; Request the tether.
13:CA86   8   8   STZ $03           ; Return to idle.
13:CA88   8   8   RTS
```

### 13:CA89

Complete nozzle destruction.

```asm
; Source    M   X   Instruction       Interpretation
13:CA89   8   8   DEC $39
13:CA8B   8   8   BNE $13:CA9F      ; Nonfinal ticks use the effect path.
13:CA8D   8   8   LDA #$03
13:CA8F   8   8   STA $7FCD90       ; Publish request three only on expiry.
13:CA93   8   8   LDY #$0E
13:CA95   8   8   JSR $D002
13:CA98   8   8   JSR $D17E         ; Request debris.
13:CA9B   8   8   JSR $CEB7         ; Retire this child.
13:CA9E   8   8   RTS
```

### 13:CA9F

Handle intermediate destruction ticks.

```asm
; Source    M   X   Instruction       Interpretation
13:CA9F   8   8   REP #$20
13:CAA1  16   8   LDA #$000F
13:CAA4  16   8   STA $0000         ; Set effect scratch values.
13:CAA7  16   8   STA $0002
13:CAAA  16   8   LDA #$0008
13:CAAD  16   8   STA $0004
13:CAB0  16   8   STA $0006
13:CAB3  16   8   SEP #$20
13:CAB5   8   8   LDA #$07
13:CAB7   8   8   STA $0008
13:CABA   8   8   JSL $04D6FB       ; Invoke the effect service without changing the request.
13:CABE   8   8   RTS
```

### 13:CABF

Validate the tether owner.

```asm
; Source    M   X   Instruction       Interpretation
13:CABF   8   8   REP #$10
13:CAC1   8  16   LDX $3E           ; Use the saved owner word.
13:CAC3   8  16   LDA $0000,X
13:CAC6   8  16   BEQ $13:CAE6      ; Inactive or retiring owners take the removal path.
13:CAC8   8  16   LDA $0001,X
13:CACB   8  16   CMP #$04
13:CACD   8  16   BEQ $13:CAE6
13:CACF   8  16   SEP #$10
13:CAD1   8   8   LDX $03
13:CAD3   8   8   JSR ($CAEC,X)     ; Run the tether substate.
13:CAD6   8   8   JSR $D165         ; Apply the owner Y change after the substate.
13:CAD9   8   8   JSL $04CB74
13:CADD   8   8   LDA $03
13:CADF   8   8   BEQ $13:CAE5      ; Hidden state skips submission.
13:CAE1   8   8   JSL $02D636
13:CAE5   8   8   RTS
```

### 13:CAE6

Dispose of an orphaned tether.

```asm
; Source    M   X   Instruction       Interpretation
13:CAE6   8  16   SEP #$10
13:CAE8   8   8   JSR $CEB7         ; Use shared child retirement.
13:CAEB   8   8   RTS
```

### 13:CAF6

Start tether opening.

```asm
; Source    M   X   Instruction       Interpretation
13:CAF6   8   8   LDA $7FCD90
13:CAFA   8   8   CMP #$06
13:CAFC   8   8   BEQ $13:CB18      ; Request six is acknowledged without opening.
13:CAFE   8   8   CMP #$01
13:CB00   8   8   BNE $13:CB17      ; Only one opens the tether.
13:CB02   8   8   LDY #$01
13:CB04   8   8   JSR $CFE6
13:CB07   8   8   LDA #$02
13:CB09   8   8   STA $03           ; Set offset two.
13:CB0B   8   8   STZ $30           ; Clear the local protection byte.
13:CB0D   8   8   LDA #$01
13:CB0F   8   8   STA $3B           ; Initialize the closing count to one.
13:CB11   8   8   LDA #$02
13:CB13   8   8   JSL $04B967
13:CB17   8   8   RTS
```

### 13:CB18

Acknowledge an idle cancellation.

```asm
; Source    M   X   Instruction       Interpretation
13:CB18   8   8   LDA #$00
13:CB1A   8   8   STA $7FCD90       ; Clear the request, allowing the core to resume.
13:CB1E   8   8   RTS
```

### 13:CB1F

Aim and request four links after the opening marker.

```asm
; Source    M   X   Instruction       Interpretation
13:CB1F   8   8   LDA $7FCD90
13:CB23   8   8   CMP #$06
13:CB25   8   8   BEQ $13:CB63      ; Cancel on six.
13:CB27   8   8   LDA $0F
13:CB29   8   8   BPL $13:CB5E      ; A nonnegative marker waits.
13:CB2B   8   8   LDA #$03
13:CB2D   8   8   JSL $04B967
13:CB31   8   8   JSL $04D308       ; Read the direction selector.
13:CB35   8   8   CMP #$11
13:CB37   8   8   BPL $13:CB3B
13:CB39   8   8   LDA #$11          ; Clamp a low selector to 17.
13:CB3B   8   8   JSR $D02E         ; Double the table components.
13:CB3E   8   8   LDY #$03
13:CB40   8   8   JSR $D094         ; Create the anchor first using index three.
13:CB43   8   8   LDY #$00
13:CB45   8   8   JSR $D094         ; Then request indices zero, one and two.
13:CB48   8   8   LDY #$01
13:CB4A   8   8   JSR $D094
13:CB4D   8   8   LDY #$02
13:CB4F   8   8   JSR $D094
13:CB52   8   8   LDA #$30
13:CB54   8   8   JSL $01802B
13:CB58   8   8   LDA #$04
13:CB5A   8   8   STA $03           ; Begin extension.
13:CB5C   8   8   STZ $35           ; Clear the capture latch.
13:CB5E   8   8   JSL $04B94A
13:CB62   8   8   RTS
```

### 13:CB63

Cancel while opening.

```asm
; Source    M   X   Instruction       Interpretation
13:CB63   8   8   STZ $03           ; Hide the tip.
13:CB65   8   8   LDY #$00
13:CB67   8   8   JSR $CFE6
13:CB6A   8   8   LDA #$00
13:CB6C   8   8   STA $7FCD90       ; Clear request six.
13:CB70   8   8   RTS
```

### 13:CB71

Extend the tether.

```asm
; Source    M   X   Instruction       Interpretation
13:CB71   8   8   JSL $02D78E       ; Integrate first.
13:CB75   8   8   JSL $04C0F7
13:CB79   8   8   LDA $2B
13:CB7B   8   8   BNE $13:CB8B      ; Terrain flags reverse without checking player contact.
13:CB7D   8   8   JSL $04CB31
13:CB81   8   8   BEQ $13:CB92      ; No contact continues extension.
13:CB83   8   8   LDA #$01
13:CB85   8   8   STA $35           ; Mark a capture attempt before the player service.
13:CB87   8   8   JSL $04D034
13:CB8B   8   8   JSR $D01B         ; Complement the component words.
13:CB8E   8   8   LDA #$06
13:CB90   8   8   STA $03           ; Begin retraction.
13:CB92   8   8   RTS
```

### 13:CB93

Retract and place a captured player.

```asm
; Source    M   X   Instruction       Interpretation
13:CB93   8   8   JSL $02D78E
13:CB97   8   8   LDA $35
13:CB99   8   8   BEQ $13:CBA3      ; Without the latch skip player writes.
13:CB9B   8   8   JSR $D042         ; Check the player column before copying tip coordinates.
13:CB9E   8   8   BNE $13:CBA3      ; Nonzero indicates release.
13:CBA0   8   8   JSR $D05D         ; Copy integer tip position.
13:CBA3   8   8   JSR $D06C         ; Test and clamp the return column.
13:CBA6   8   8   BNE $13:CBB6      ; Keep retracting while nonzero.
13:CBA8   8   8   LDA #$16
13:CBAA   8   8   JSL $04B967
13:CBAE   8   8   LDA #$3C
13:CBB0   8   8   STA $39           ; Set 60 for closing.
13:CBB2   8   8   LDA #$08
13:CBB4   8   8   STA $03           ; Select offset eight.
13:CBB6   8   8   RTS
```

### 13:CBB7

Close or cancel the tether.

```asm
; Source    M   X   Instruction       Interpretation
13:CBB7   8   8   LDA $7FCD90
13:CBBB   8   8   CMP #$06
13:CBBD   8   8   BEQ $13:CBF2      ; Six cancels immediately here.
13:CBBF   8   8   LDA $0F
13:CBC1   8   8   BPL $13:CBC9      ; Wait for the marker before changing selector.
13:CBC3   8   8   LDA #$15
13:CBC5   8   8   JSL $04B967
13:CBC9   8   8   DEC $39
13:CBCB   8   8   BNE $13:CBE2      ; Keep closing while the timer remains nonzero.
13:CBCD   8   8   DEC $3B
13:CBCF   8   8   BNE $13:CBE7      ; Nonzero remaining count reopens.
13:CBD1   8   8   LDA #$00
13:CBD3   8   8   STA $7FCD90       ; Otherwise clear the request.
13:CBD7   8   8   STZ $03
13:CBD9   8   8   LDA #$01
13:CBDB   8   8   STA $30           ; Restore protection.
13:CBDD   8   8   LDY #$00
13:CBDF   8   8   JSR $CFE6
13:CBE2   8   8   JSL $04B94A
13:CBE6   8   8   RTS
```

### 13:CBE7

Repeat opening when requested by the local count.

```asm
; Source    M   X   Instruction       Interpretation
13:CBE7   8   8   LDA #$02
13:CBE9   8   8   JSL $04B967
13:CBED   8   8   LDA #$02
13:CBEF   8   8   STA $03           ; Set offset two.
13:CBF1   8   8   RTS
```

### 13:CBF2

Cancel during closing.

```asm
; Source    M   X   Instruction       Interpretation
13:CBF2   8   8   STZ $03           ; Hide the tip.
13:CBF4   8   8   LDY #$00
13:CBF6   8   8   JSR $CFE6
13:CBF9   8   8   LDA #$00
13:CBFB   8   8   STA $7FCD90       ; Clear the shared request.
13:CBFF   8   8   RTS
```

### 13:CC00

Retire a roller whose owner is gone.

```asm
; Source    M   X   Instruction       Interpretation
13:CC00   8   8   REP #$10
13:CC02   8  16   LDX $3E
13:CC04   8  16   LDA $0000,X
13:CC07   8  16   BEQ $13:CC10      ; Inactive owners lead here.
13:CC09   8  16   LDA $0001,X
13:CC0C   8  16   CMP #$04
13:CC0E   8  16   BNE $13:CC16      ; Active owners outside routine four continue.
13:CC10   8  16   SEP #$10
13:CC12   8   8   JSR $CEB7
13:CC15   8   8   RTS
```

### 13:CC16

Select the roller action and submit it.

```asm
; Source    M   X   Instruction       Interpretation
13:CC16   8  16   SEP #$10
13:CC18   8   8   LDX $03
13:CC1A   8   8   JSR ($CC22,X)     ; Three local states.
13:CC1D   8   8   JSL $02D636
13:CC21   8   8   RTS
```

### 13:CC28

Run roller contact and animation.

```asm
; Source    M   X   Instruction       Interpretation
13:CC28   8   8   JSL $04CB31
13:CC2C   8   8   JSL $04B94A
13:CC30   8   8   LDA $7FCD97       ; Read the flood flag.
13:CC34   8   8   BEQ $13:CC3A
13:CC36   8   8   LDA #$04
13:CC38   8   8   STA $03           ; On completion stop both calls next update.
13:CC3A   8   8   RTS
```

### 13:CC3B

Handle a second roller transition.

```asm
; Source    M   X   Instruction       Interpretation
13:CC3B   8   8   LDA $0F
13:CC3D   8   8   BEQ $13:CC4D      ; Wait for a nonzero byte.
13:CC3F   8   8   LDA #$05
13:CC41   8   8   STA $26           ; Set damage to five.
13:CC43   8   8   LDA #$01
13:CC45   8   8   JSL $04B967
13:CC49   8   8   LDA #$04
13:CC4B   8   8   STA $03           ; Select the empty state.
13:CC4D   8   8   RTS
```

### 13:CC4E

Idle roller.

```asm
; Source    M   X   Instruction       Interpretation
13:CC4E   8   8   RTS               ; Return to the submission call.
```

### 13:CC4F

Retire a dispenser whose owner is gone.

```asm
; Source    M   X   Instruction       Interpretation
13:CC4F   8   8   REP #$10
13:CC51   8  16   LDX $3E
13:CC53   8  16   LDA $0000,X
13:CC56   8  16   BEQ $13:CC5F      ; Inactive owner.
13:CC58   8  16   LDA $0001,X
13:CC5B   8  16   CMP #$04
13:CC5D   8  16   BNE $13:CC65      ; Defeated owners fall through.
13:CC5F   8  16   SEP #$10
13:CC61   8   8   JSR $CEB7
13:CC64   8   8   RTS
```

### 13:CC65

Choose the dispenser action.

```asm
; Source    M   X   Instruction       Interpretation
13:CC65   8  16   SEP #$10
13:CC67   8   8   LDX $03
13:CC69   8   8   JSR ($CC71,X)     ; Three local states.
13:CC6C   8   8   JSL $02D636
13:CC70   8   8   RTS
```

### 13:CC77

Advance the dispenser timer even after a boundary reversal.

```asm
; Source    M   X   Instruction       Interpretation
13:CC77   8   8   JSR $CE70         ; Check for reversal and possible shake.
13:CC7A   8   8   DEC $39           ; Decrement even on the newly armed 30 count.
13:CC7C   8   8   BNE $13:CC89
13:CC7E   8   8   LDA #$02
13:CC80   8   8   STA $03
13:CC82   8   8   LDA #$1E
13:CC84   8   8   STA $39           ; Reload 30 at expiry.
13:CC86   8   8   STZ $3A
13:CC88   8   8   RTS
```

### 13:CC89

Continue motion on a nonzero count.

```asm
; Source    M   X   Instruction       Interpretation
13:CC89   8   8   JSL $02D78E       ; Applies even after a boundary started shaking.
13:CC8D   8   8   RTS
```

### 13:CC8E

Check the load spacing on the first shake expiry.

```asm
; Source    M   X   Instruction       Interpretation
13:CC8E   8   8   DEC $39
13:CC90   8   8   BNE $13:CCAC
13:CC92   8   8   LDA $3A
13:CC94   8   8   BNE $13:CCA5      ; A second expiry goes straight to travel.
13:CC96   8   8   JSR $CFAD         ; Check for a nearby or pending load.
13:CC99   8   8   BNE $13:CCA5
13:CC9B   8   8   JSR $CD51         ; Attempt to dispense.
13:CC9E   8   8   LDA #$1E
13:CCA0   8   8   STA $39
13:CCA2   8   8   INC $3A           ; Count the attempt even if allocation fails.
13:CCA4   8   8   RTS
```

### 13:CCA5

Reset travel.

```asm
; Source    M   X   Instruction       Interpretation
13:CCA5   8   8   LDA #$78
13:CCA7   8   8   STA $39           ; Reload 120.
13:CCA9   8   8   STZ $03
13:CCAB   8   8   RTS
```

### 13:CCAC

Toggle the low bit of dispenser X.

```asm
; Source    M   X   Instruction       Interpretation
13:CCAC   8   8   REP #$20
13:CCAE  16   8   LDA $05
13:CCB0  16   8   EOR #$0001
13:CCB3  16   8   STA $05           ; Alternate one pixel while shaking.
13:CCB5  16   8   SEP #$20
13:CCB7   8   8   RTS
```

### 13:CCB8

Idle dispenser.

```asm
; Source    M   X   Instruction       Interpretation
13:CCB8   8   8   RTS               ; Skip motion and shake.
```

### 13:CCB9

Choose a retirement phase.

```asm
; Source    M   X   Instruction       Interpretation
13:CCB9   8   8   LDX $3B
13:CCBB   8   8   JSR ($CCBF,X)     ; Offset four also serves detached parts.
13:CCBE   8   8   RTS
```

### 13:CCC5

Release encounter links.

```asm
; Source    M   X   Instruction       Interpretation
13:CCC5   8   8   LDY #$0D
13:CCC7   8   8   JSR $CF6B         ; Request program thirteen.
13:CCCA   8   8   STZ $00CB
13:CCCD   8   8   STZ $00CC
13:CCD0   8   8   STZ $00CD
13:CCD3   8   8   STZ $1F1F         ; Clear the shared actor pointer.
13:CCD6   8   8   STZ $1F20
13:CCD9   8   8   LDA #$02
13:CCDB   8   8   STA $3B           ; Advance phase.
13:CCDD   8   8   LDA #$1E
13:CCDF   8   8   STA $39           ; Seed 30 ticks.
13:CCE1   8   8   STZ $0B
13:CCE3   8   8   LDA $00C1
13:CCE6   8   8   EOR #$02          ; Toggle BG2 in the main-screen mirror $C1. The copied $7E:2334 path publishes it at $212C.
13:CCE8   8   8   STA $00C1
13:CCEB   8   8   LDA $00C2
13:CCEE   8   8   EOR #$02          ; Toggle BG2 in the sub-screen mirror $C2, published at $212D.
13:CCF0   8   8   STA $00C2
13:CCF3   8   8   JSL $02D636
13:CCF7   8   8   RTS
```

### 13:CCF8

Delay the exit sequence.

```asm
; Source    M   X   Instruction       Interpretation
13:CCF8   8   8   LDA $39
13:CCFA   8   8   BEQ $13:CD00      ; Only an already zero timer reaches the exit service.
13:CCFC   8   8   DEC $39
13:CCFE   8   8   BRA $13:CCE3
```

### 13:CD00

Advance shared defeat processing.

```asm
; Source    M   X   Instruction       Interpretation
13:CD00   8   8   JSL $3FE1C9
13:CD04   8   8   LDA $34
13:CD06   8   8   BPL $13:CD0D      ; Negative status arms the last phase.
13:CD08   8   8   LDA #$04
13:CD0A   8   8   STA $3B           ; Write offset four.
13:CD0C   8   8   RTS
```

### 13:CD0D

Handle intermediate defeat status.

```asm
; Source    M   X   Instruction       Interpretation
13:CD0D   8   8   LDA $34
13:CD0F   8   8   CMP #$01
13:CD11   8   8   BNE $13:CCE3      ; Only status one stops toggling.
13:CD13   8   8   LDA #$02
13:CD15   8   8   TRB $00C1         ; Clear BG2 on both screens. test_x3_background_defeat verifies the mirrored and published values.
13:CD18   8   8   TRB $00C2
13:CD1B   8   8   RTS
```

### 13:CD1C

Separate core progression from child disposal.

```asm
; Source    M   X   Instruction       Interpretation
13:CD1C   8   8   LDA $0B
13:CD1E   8   8   BNE $13:CD28      ; Nonzero subtype skips both writes.
13:CD20   8   8   LDA #$01
13:CD22   8   8   STA $1FAF         ; Set the stage latch.
13:CD25   8   8   INC $1F36         ; Advance fortress progress.
13:CD28   8   8   JSL $02D928       ; Dispose.
13:CD2C   8   8   RTS
```

### 13:CD2D

Request an actor slot.

```asm
; Source    M   X   Instruction       Interpretation
13:CD2D   8   8   JSL $02D8A7       ; Returns Z on a free entry with a word index.
```

### 13:CD31

Fill the linked actor record.

```asm
; Source    M   X   Instruction       Interpretation
13:CD31   8  16   BNE $13:CD50      ; Exhaustion skips the restore at CD4E.
13:CD33   8  16   REP #$10
13:CD35   8  16   INC $0000,X
13:CD38   8  16   LDA #$5A
13:CD3A   8  16   STA $000A,X       ; Reuse ID $5A.
13:CD3D   8  16   TYA
13:CD3E   8  16   STA $000B,X       ; Store Y as subtype.
13:CD41   8  16   CLC
13:CD42   8  16   ADC #$02
13:CD44   8  16   ASL A
13:CD45   8  16   STA $0002,X       ; Write twice subtype plus four.
13:CD48   8  16   REP #$20
13:CD4A  16  16   TDC
13:CD4B  16  16   STA $003E,X       ; Write the caller direct page as owner.
13:CD4E  16  16   SEP #$30
13:CD50   8   8   RTS
```

### 13:CD51

Gate a cargo request.

```asm
; Source    M   X   Instruction       Interpretation
13:CD51   8   8   LDA $7FCD96
13:CD55   8   8   BEQ $13:CD5D      ; Intact nozzle allows a request.
13:CD57   8   8   LDA $7FCD97
13:CD5B   8   8   BEQ $13:CDCF      ; Broken nozzle blocks dispensing until flood completion.
13:CD5D   8   8   JSL $02D8DE       ; Ask for one of eight projectile entries.
```

### 13:CD61

Publish the cargo.

```asm
; Source    M   X   Instruction       Interpretation
13:CD61   8  16   BNE $13:CDCF      ; Failure returns before changing the occupancy byte.
13:CD63   8  16   REP #$10
13:CD65   8  16   INC $0000,X
13:CD68   8  16   LDA #$1B
13:CD6A   8  16   STA $000A,X       ; ID $1B.
13:CD6D   8  16   LDA $18
13:CD6F   8  16   STA $0018,X
13:CD72   8  16   LDA $16
13:CD74   8  16   STA $0016,X
13:CD77   8  16   LDA $11
13:CD79   8  16   ORA $38
13:CD7B   8  16   AND #$EF
13:CD7D   8  16   STA $0011,X
13:CD80   8  16   LDA #$02
13:CD82   8  16   STA $000B,X       ; Parameter two.
13:CD85   8  16   REP #$20
13:CD87  16  16   LDA $05
13:CD89  16  16   STA $0005,X
13:CD8C  16  16   LDA $08
13:CD8E  16  16   STA $0008,X
13:CD91  16  16   TDC
13:CD92  16  16   STA $003E,X       ; Link dispenser as owner.
13:CD95  16  16   PHX
13:CD96  16  16   SEP #$30
13:CD98   8   8   LDA $7FCD91
13:CD9C   8   8   ORA #$01
13:CD9E   8   8   STA $7FCD91       ; Set bit zero.
13:CDA2   8   8   REP #$10
13:CDA4   8  16   PLX
13:CDA5   8  16   LDA #$01
13:CDA7   8  16   STA $0035,X
13:CDAA   8  16   REP #$20
13:CDAC  16  16   TXA
13:CDAD  16  16   STA $7FCD92       ; Publish the word slot address.
13:CDB1  16  16   SEP #$30
13:CDB3   8   8   RTS
```

### 13:CDCF

Return without a load.

```asm
; Source    M   X   Instruction       Interpretation
13:CDCF   8   8   RTS               ; Used for broken nozzle and pool exhaustion.
```

### 13:CDD0

Request a nozzle shot.

```asm
; Source    M   X   Instruction       Interpretation
13:CDD0   8   8   JSL $02D8DE       ; Request a free projectile slot.
```

### 13:CDD4

Populate a nozzle shot.

```asm
; Source    M   X   Instruction       Interpretation
13:CDD4   8  16   BNE $13:CE10      ; Full pool skips the writes.
13:CDD6   8  16   REP #$10
13:CDD8   8  16   INC $0000,X
13:CDDB   8  16   LDA #$1B
13:CDDD   8  16   STA $000A,X       ; ID $1B.
13:CDE0   8  16   LDA $18
13:CDE2   8  16   STA $0018,X
13:CDE5   8  16   LDA $16
13:CDE7   8  16   STA $0016,X
13:CDEA   8  16   LDA $38
13:CDEC   8  16   INC A
13:CDED   8  16   INC A
13:CDEE   8  16   STA $0011,X
13:CDF1   8  16   STZ $000B,X       ; Parameter zero.
13:CDF4   8  16   REP #$20
13:CDF6  16  16   LDA $05
13:CDF8  16  16   SEC
13:CDF9  16  16   SBC #$0008        ; Bias nozzle X by minus eight.
13:CDFC  16  16   STA $0005,X
13:CDFF  16  16   LDA $08
13:CE01  16  16   STA $0008,X
13:CE04  16  16   TDC
13:CE05  16  16   STA $003E,X       ; Link the nozzle.
13:CE08  16  16   SEP #$30
13:CE0A   8   8   LDA #$42
13:CE0C   8   8   JSL $01802B
13:CE10   8   8   RTS
```

### 13:CE11

Request a flood actor.

```asm
; Source    M   X   Instruction       Interpretation
13:CE11   8   8   JSL $02D8DE       ; Request a free projectile slot.
```

### 13:CE15

Populate the flood actor.

```asm
; Source    M   X   Instruction       Interpretation
13:CE15   8  16   BNE $13:CE4D      ; Exhaustion skips creation.
13:CE17   8  16   REP #$10
13:CE19   8  16   INC $0000,X
13:CE1C   8  16   LDA #$1B
13:CE1E   8  16   STA $000A,X       ; ID $1B.
13:CE21   8  16   LDA $18
13:CE23   8  16   STA $0018,X
13:CE26   8  16   LDA $16
13:CE28   8  16   STA $0016,X
13:CE2B   8  16   LDA $38
13:CE2D   8  16   INC A
13:CE2E   8  16   INC A
13:CE2F   8  16   ORA #$30
13:CE31   8  16   STA $0011,X
13:CE34   8  16   LDA #$04
13:CE36   8  16   STA $000B,X       ; Parameter four.
13:CE39   8  16   REP #$20
13:CE3B  16  16   LDA #$16B5
13:CE3E  16  16   STA $0005,X       ; Fixed X 5813.
13:CE41  16  16   LDA #$0694
13:CE44  16  16   STA $0008,X       ; Fixed Y 1684.
13:CE47  16  16   TDC
13:CE48  16  16   STA $003E,X       ; Link the core.
13:CE4B  16  16   SEP #$30
13:CE4D   8   8   RTS
```

### 13:CE4E

Position a part by subtype.

```asm
; Source    M   X   Instruction       Interpretation
13:CE4E   8   8   LDA #$39
13:CE50   8   8   STA $11
13:CE52   8   8   STA $38
13:CE54   8   8   LDA $0B
13:CE56   8   8   ASL A             ; Four bytes per record.
13:CE57   8   8   ASL A
13:CE58   8   8   TAY
13:CE59   8   8   REP #$20
13:CE5B  16   8   LDA $1E5D
13:CE5E  16   8   CLC
13:CE5F  16   8   ADC $CE9D,Y       ; Relative X comes from the first word.
13:CE62  16   8   STA $05
13:CE64  16   8   LDA $1E60
13:CE67  16   8   CLC
13:CE68  16   8   ADC $CE9F,Y       ; Relative Y comes from the second.
13:CE6B  16   8   STA $08
13:CE6D  16   8   SEP #$20
13:CE6F   8   8   RTS
```

### 13:CE70

Test the dispenser column.

```asm
; Source    M   X   Instruction       Interpretation
13:CE70   8   8   REP #$20
13:CE72  16   8   LDA $05
13:CE74  16   8   AND #$00FF
13:CE77  16   8   CMP #$0028        ; Lower threshold 40.
13:CE7A  16   8   BMI $13:CE83
13:CE7C  16   8   CMP #$0080        ; Upper threshold 128.
13:CE7F  16   8   BPL $13:CE90
13:CE81  16   8   BRA $13:CEB4
```

### 13:CE83

Clamp the left edge.

```asm
; Source    M   X   Instruction       Interpretation
13:CE83  16   8   LDA $05
13:CE85  16   8   AND #$FF00
13:CE88  16   8   CLC
13:CE89  16   8   ADC #$0028
13:CE8C  16   8   STA $05           ; Keep the screen page.
13:CE8E  16   8   BRA $13:CE9B
```

### 13:CE90

Reverse the dispenser.

```asm
; Source    M   X   Instruction       Interpretation
13:CE90  16   8   LDA $05
13:CE92  16   8   AND #$FF00
13:CE95  16   8   CLC
13:CE96  16   8   ADC #$0080
13:CE99  16   8   STA $05           ; Clamp the upper edge.
13:CE9B  16   8   LDA $1A
13:CE9D  16   8   EOR #$FFFF
13:CEA0  16   8   INC A
13:CEA1  16   8   STA $1A           ; Negate velocity at both ends.
13:CEA3  16   8   SEP #$20
13:CEA5   8   8   JSR $CFAD         ; Test spacing.
13:CEA8   8   8   BNE $13:CEB4
13:CEAA   8   8   LDA #$02
13:CEAC   8   8   STA $03
13:CEAE   8   8   LDA #$1E
13:CEB0   8   8   STA $39           ; Arm 30 if clear.
13:CEB2   8   8   STZ $3A
13:CEB4   8   8   SEP #$20
13:CEB6   8   8   RTS
```

### 13:CEB7

Mark a detached child for final disposal.

```asm
; Source    M   X   Instruction       Interpretation
13:CEB7   8   8   LDA #$04
13:CEB9   8   8   STA $01
13:CEBB   8   8   STZ $02
13:CEBD   8   8   STZ $03
13:CEBF   8   8   LDA #$04
13:CEC1   8   8   STA $3B           ; Skip the core delay and stage cleanup.
13:CEC3   8   8   RTS
```

### 13:CEC4

Arbitrate a press request before position checks.

```asm
; Source    M   X   Instruction       Interpretation
13:CEC4   8   8   LDA $7FCD97
13:CEC8   8   8   BNE $13:CF48      ; A completed flood inhibits a new press.
13:CECA   8   8   LDA $7FCD90
13:CECE   8   8   BEQ $13:CEE4
13:CED0   8   8   CMP #$05
13:CED2   8   8   BEQ $13:CF48      ; Five and six already await cancellation.
13:CED4   8   8   CMP #$06
13:CED6   8   8   BEQ $13:CF48
13:CED8   8   8   CMP #$03
13:CEDA   8   8   BNE $13:CEE4      ; Three denotes nozzle destruction.
13:CEDC   8   8   LDA #$01
13:CEDE   8   8   STA $7FCD96       ; Set the broken latch and ask for tether cancellation.
13:CEE2   8   8   BRA $13:CF3A
```

### 13:CEE4

Check the left side of the trigger.

```asm
; Source    M   X   Instruction       Interpretation
13:CEE4   8   8   LDA $7FCD96
13:CEE8   8   8   BNE $13:CF31      ; Broken latch takes priority.
13:CEEA   8   8   REP #$20
13:CEEC  16   8   LDA $09DD
13:CEEF  16   8   CMP #$16D0        ; Branch at player X 5840.
13:CEF2  16   8   BPL $13:CF07
13:CEF4  16   8   REP #$10
13:CEF6  16  16   LDA $7FCD92       ; Below 5840 fetch the tracked slot without checking the occupancy byte.
13:CEFA  16  16   TAX
13:CEFB  16  16   LDA $0005,X
13:CEFE  16  16   SEP #$10
13:CF00  16   8   CMP #$16C0        ; Compare its X with 5824.
13:CF03  16   8   BPL $13:CF11
13:CF05  16   8   BRA $13:CF48
```

### 13:CF07

Check the right side of the trigger.

```asm
; Source    M   X   Instruction       Interpretation
13:CF07  16   8   LDA $09E0
13:CF0A  16   8   CMP #$0680        ; At or right of 5840 only player Y at least 1664 qualifies.
13:CF0D  16   8   BPL $13:CF11
13:CF0F  16   8   BRA $13:CF48
```

### 13:CF11

Resolve an eligible position.

```asm
; Source    M   X   Instruction       Interpretation
13:CF11  16   8   SEP #$20
13:CF13   8   8   LDA $7FCD90
13:CF17   8   8   CMP #$01
13:CF19   8   8   BEQ $13:CF3A      ; Tether request one becomes six.
13:CF1B   8   8   CMP #$06
13:CF1D   8   8   BEQ $13:CF48
13:CF1F   8   8   LDA $7FCD97
13:CF23   8   8   BNE $13:CF31
13:CF25   8   8   LDA $7FCD90
13:CF29   8   8   CMP #$02
13:CF2B   8   8   BEQ $13:CF42      ; Nozzle request two becomes five.
13:CF2D   8   8   CMP #$05
13:CF2F   8   8   BEQ $13:CF48
13:CF31   8   8   LDA #$04
13:CF33   8   8   STA $7FCD90       ; Otherwise commit request four.
13:CF37   8   8   LDA #$01          ; Return one to enter warning.
13:CF39   8   8   RTS
```

### 13:CF3A

Request tether cancellation.

```asm
; Source    M   X   Instruction       Interpretation
13:CF3A   8   8   LDA #$06
13:CF3C   8   8   STA $7FCD90       ; Publish request six.
13:CF40   8   8   BRA $13:CF48
```

### 13:CF42

Request nozzle cancellation or decline a press.

```asm
; Source    M   X   Instruction       Interpretation
13:CF42   8   8   LDA #$05
13:CF44   8   8   STA $7FCD90       ; Store five.
13:CF48   8   8   SEP #$20
13:CF4A   8   8   LDA #$00          ; Return zero on all declined paths.
13:CF4C   8   8   RTS
```

### 13:CF4D

Move press and background oppositely.

```asm
; Source    M   X   Instruction       Interpretation
13:CF4D   8   8   LDA $03
13:CF4F   8   8   LSR A
13:CF50   8   8   LSR A
13:CF51   8   8   AND #$02          ; Map descent and rise to offsets zero and two.
13:CF53   8   8   TAY
13:CF54   8   8   REP #$20
13:CF56  16   8   LDA $1EA4
13:CF59  16   8   SEC
13:CF5A  16   8   SBC $CEB1,Y       ; Subtract the step from the background.
13:CF5D  16   8   STA $1EA4
13:CF60  16   8   LDA $08
13:CF62  16   8   CLC
13:CF63  16   8   ADC $CEB1,Y       ; Add it to body Y.
13:CF66  16   8   STA $08
13:CF68  16   8   SEP #$20
13:CF6A   8   8   RTS
```

### 13:CF6B

Set the effect interval.

```asm
; Source    M   X   Instruction       Interpretation
13:CF6B   8   8   REP #$21
13:CF6D  16   8   LDA $1E5D
13:CF70  16   8   CLC
13:CF71  16   8   ADC #$0018
13:CF74  16   8   STA $002C         ; Camera plus 24.
13:CF77  16   8   LDA $1E60
13:CF7A  16   8   CLC
13:CF7B  16   8   ADC #$00C8
13:CF7E  16   8   STA $002E         ; Camera plus 200.
13:CF81  16   8   AND #$00FF
13:CF84  16   8   SEP #$20
13:CF86   8   8   TYA
13:CF87   8   8   JSL $02C411       ; Pass the program from Y.
13:CF8B   8   8   RTS
```

### 13:CF8C

Use the crush receiver temporarily.

```asm
; Source    M   X   Instruction       Interpretation
13:CF8C   8   8   LDA $26
13:CF8E   8   8   PHA
13:CF8F   8   8   LDA #$20
13:CF91   8   8   STA $26           ; Damage becomes 32.
13:CF93   8   8   REP #$20
13:CF95  16   8   LDA #$CE89
13:CF98  16   8   STA $20           ; Use $CE89.
13:CF9A  16   8   SEP #$20
13:CF9C   8   8   JSL $04CB31       ; Test contact.
13:CFA0   8   8   PLA
13:CFA1   8   8   STA $26           ; Restore damage.
13:CFA3   8   8   REP #$20
13:CFA5  16   8   LDA #$CE57
13:CFA8  16   8   STA $20           ; Restore $CE57.
13:CFAA  16   8   SEP #$20
13:CFAC   8   8   RTS
```

### 13:CFAD

Test spacing between dispenser and cargo.

```asm
; Source    M   X   Instruction       Interpretation
13:CFAD   8   8   LDA $7FCD91
13:CFB1   8   8   BEQ $13:CFDC      ; No occupancy allows dispensing.
13:CFB3   8   8   BIT #$01
13:CFB5   8   8   BNE $13:CFE1      ; Bit zero forbids it.
13:CFB7   8   8   BIT #$01          ; Repeating the same bit test leaves the alternate pointer branch untaken after REP.
13:CFB9   8   8   REP #$30
13:CFBB  16  16   BNE $13:CFC4
13:CFBD  16  16   LDA $7FCD92       ; Use the first cargo slot.
13:CFC1  16  16   TAX
13:CFC2  16  16   BRA $13:CFC9
```

### 13:CFC4

Compare absolute separation.

```asm
; Source    M   X   Instruction       Interpretation
13:CFC4  16  16   LDA $7FCD94       ; Alternate pointer operand exists. Its use is unconfirmed.
13:CFC8  16  16   TAX
13:CFC9  16  16   LDA $0005,X
13:CFCC  16  16   SEP #$10
13:CFCE  16   8   SEC
13:CFCF  16   8   SBC $05
13:CFD1  16   8   BPL $13:CFD7
13:CFD3  16   8   EOR #$FFFF
13:CFD6  16   8   INC A
13:CFD7  16   8   CMP #$0024        ; Distances under 36 inhibit the request.
13:CFDA  16   8   BMI $13:CFE1
13:CFDC  16   8   SEP #$20
13:CFDE   8   8   LDA #$00          ; Return zero.
13:CFE0   8   8   RTS
```

### 13:CFE1

Reject the request.

```asm
; Source    M   X   Instruction       Interpretation
13:CFE1  16   8   SEP #$20
13:CFE3   8   8   LDA #$01          ; Return one for occupied or too close.
13:CFE5   8   8   RTS
```

### 13:D01B

Reverse the tether.

```asm
; Source    M   X   Instruction       Interpretation
13:D01B   8   8   REP #$20
13:D01D  16   8   LDA $1C
13:D01F  16   8   EOR #$FFFF        ; Complement Y.
13:D022  16   8   STA $1C
13:D024  16   8   LDA $1A
13:D026  16   8   EOR #$FFFF        ; Complement X without adding one.
13:D029  16   8   STA $1A
13:D02B  16   8   SEP #$20
13:D02D   8   8   RTS
```

### 13:D02E

Expand a direction vector.

```asm
; Source    M   X   Instruction       Interpretation
13:D02E   8   8   ASL A
13:D02F   8   8   ASL A
13:D030   8   8   TAX
13:D031   8   8   REP #$20
13:D033  16   8   LDA $E18E,X       ; Read the first component.
13:D036  16   8   ASL A             ; Double it.
13:D037  16   8   STA $1A
13:D039  16   8   LDA $E190,X       ; Read the other component.
13:D03C  16   8   ASL A
13:D03D  16   8   STA $1C
13:D03F  16   8   SEP #$20
13:D041   8   8   RTS
```

### 13:D042

Release a carried player.

```asm
; Source    M   X   Instruction       Interpretation
13:D042   8   8   REP #$20
13:D044  16   8   LDA $09DD
13:D047  16   8   AND #$00FF
13:D04A  16   8   CMP #$00C8        ; Check player low X against 200.
13:D04D  16   8   SEP #$20
13:D04F   8   8   BMI $13:D05A
13:D051   8   8   JSL $04D0C0       ; Request release.
13:D055   8   8   STZ $35           ; Clear capture.
13:D057   8   8   LDA #$01
13:D059   8   8   RTS
```

### 13:D05A

Continue carrying.

```asm
; Source    M   X   Instruction       Interpretation
13:D05A   8   8   LDA #$00          ; Return zero to enable a coordinate copy.
13:D05C   8   8   RTS
```

### 13:D05D

Copy tip position to the player.

```asm
; Source    M   X   Instruction       Interpretation
13:D05D   8   8   REP #$20
13:D05F  16   8   LDA $05
13:D061  16   8   STA $09DD         ; Integer X.
13:D064  16   8   LDA $08
13:D066  16   8   STA $09E0         ; Integer Y.
13:D069  16   8   SEP #$20
13:D06B   8   8   RTS
```

### 13:D06C

Finish return at local column 216.

```asm
; Source    M   X   Instruction       Interpretation
13:D06C   8   8   REP #$20
13:D06E  16   8   LDA $05
13:D070  16   8   AND #$00FF
13:D073  16   8   CMP #$00D8        ; Compare the low byte of X.
13:D076  16   8   BMI $13:D08F
13:D078  16   8   LDA $1E5D
13:D07B  16   8   CLC
13:D07C  16   8   ADC #$00D8
13:D07F  16   8   STA $05           ; Snap to camera X plus 216.
13:D081  16   8   LDA $1E60
13:D084  16   8   CLC
13:D085  16   8   ADC #$002B
13:D088  16   8   STA $08           ; Snap to camera Y plus 43.
13:D08A  16   8   SEP #$20
13:D08C   8   8   LDA #$00
13:D08E   8   8   RTS
```

### 13:D08F

Continue retraction.

```asm
; Source    M   X   Instruction       Interpretation
13:D08F  16   8   SEP #$20
13:D091   8   8   LDA #$01          ; Return one to keep retracting.
13:D093   8   8   RTS
```

### 13:D094

Request a tether link.

```asm
; Source    M   X   Instruction       Interpretation
13:D094   8   8   REP #$10
13:D096   8  16   JSL $02D8A7
13:D09A   8  16   BNE $13:D0CB      ; Failure skips the link.
13:D09C   8  16   INC $0000,X
13:D09F   8  16   LDA #$67
13:D0A1   8  16   STA $000A,X       ; ID $67.
13:D0A4   8  16   LDA $18
13:D0A6   8  16   STA $0018,X
13:D0A9   8  16   LDA $16
13:D0AB   8  16   STA $0016,X
13:D0AE   8  16   LDA $11
13:D0B0   8  16   STA $0011,X
13:D0B3   8  16   STZ $0002,X
13:D0B6   8  16   JSR $D0CE         ; Compute speed by link number.
13:D0B9   8  16   REP #$20
13:D0BB  16  16   LDA $05
13:D0BD  16  16   STA $0005,X
13:D0C0  16  16   LDA $08
13:D0C2  16  16   STA $0008,X
13:D0C5  16  16   TDC
13:D0C6  16  16   STA $003E,X       ; Store the tip address.
13:D0C9  16  16   SEP #$20
13:D0CB   8  16   SEP #$10
13:D0CD   8   8   RTS
```

### 13:D0CE

Determine link speed.

```asm
; Source    M   X   Instruction       Interpretation
13:D0CE   8  16   REP #$30
13:D0D0  16  16   TYA
13:D0D1  16  16   AND #$00FF
13:D0D4  16  16   BEQ $13:D0E9      ; Zero selects quarter speed.
13:D0D6  16  16   CMP #$0001
13:D0D9  16  16   BEQ $13:D103      ; One selects half.
13:D0DB  16  16   CMP #$0002
13:D0DE  16  16   BEQ $13:D116      ; Two selects the sum.
13:D0E0  16  16   STZ $001A,X       ; Index three is stationary.
13:D0E3  16  16   STZ $001C,X
13:D0E6  16  16   SEP #$20
13:D0E8   8  16   RTS
```

### 13:D0E9

Set quarter speed using directed shifts.

```asm
; Source    M   X   Instruction       Interpretation
13:D0E9  16  16   LDA $1A
13:D0EB  16  16   SEC
13:D0EC  16  16   ROR A
13:D0ED  16  16   SEC
13:D0EE  16  16   ROR A
13:D0EF  16  16   STA $001A,X       ; Write the quarter-speed X component.
13:D0F2  16  16   LDA $1C
13:D0F4  16  16   CLC
13:D0F5  16  16   BPL $13:D0F8
13:D0F7  16  16   SEC
13:D0F8  16  16   ROR A
13:D0F9  16  16   CLC
13:D0FA  16  16   BPL $13:D0FD
13:D0FC  16  16   SEC
13:D0FD  16  16   ROR A
13:D0FE  16  16   STA $001C,X
13:D101  16  16   BRA $13:D138
```

### 13:D103

Set half speed using directed shifts.

```asm
; Source    M   X   Instruction       Interpretation
13:D103  16  16   LDA $1A
13:D105  16  16   SEC
13:D106  16  16   ROR A
13:D107  16  16   STA $001A,X       ; Write the half-speed X component.
13:D10A  16  16   LDA $1C
13:D10C  16  16   CLC
13:D10D  16  16   BPL $13:D110
13:D10F  16  16   SEC
13:D110  16  16   ROR A
13:D111  16  16   STA $001C,X
13:D114  16  16   BRA $13:D138
```

### 13:D116

Combine the separately shifted components.

```asm
; Source    M   X   Instruction       Interpretation
13:D116  16  16   LDA $1A
13:D118  16  16   SEC
13:D119  16  16   ROR A
13:D11A  16  16   STA $34
13:D11C  16  16   SEC
13:D11D  16  16   ROR A
13:D11E  16  16   CLC
13:D11F  16  16   ADC $34
13:D121  16  16   STA $001A,X       ; Write X.
13:D124  16  16   LDA $1C
13:D126  16  16   CLC
13:D127  16  16   BPL $13:D12A
13:D129  16  16   SEC
13:D12A  16  16   ROR A
13:D12B  16  16   STA $34
13:D12D  16  16   CLC
13:D12E  16  16   BPL $13:D131
13:D130  16  16   SEC
13:D131  16  16   ROR A
13:D132  16  16   CLC
13:D133  16  16   ADC $34
13:D135  16  16   STA $001C,X       ; Write Y.
13:D138  16  16   SEP #$20
13:D13A   8  16   RTS
```

### 13:D13B

Mark cargo during descent.

```asm
; Source    M   X   Instruction       Interpretation
13:D13B   8   8   LDA $7FCD91
13:D13F   8   8   BEQ $13:D162
13:D141   8   8   REP #$20
13:D143  16   8   LDA $08
13:D145  16   8   AND #$00FF
13:D148  16   8   CMP #$0070        ; Require local press Y at least 112.
13:D14B  16   8   BMI $13:D162
13:D14D  16   8   REP #$30
13:D14F  16  16   LDA $7FCD92       ; Follow the first tracked slot.
13:D153  16  16   TAX
13:D154  16  16   LDA $0005,X
13:D157  16  16   AND #$00FF
13:D15A  16  16   CMP #$00C8        ; Require cargo low X at least 200.
13:D15D  16  16   BMI $13:D162
13:D15F  16  16   INC $0037,X       ; Increment the linked word.
13:D162  16  16   SEP #$30
13:D164   8   8   RTS
```

### 13:D165

Apply core displacement to a child.

```asm
; Source    M   X   Instruction       Interpretation
13:D165   8   8   REP #$30
13:D167  16  16   LDX $3E           ; Load owner.
13:D169  16  16   LDA $0008,X
13:D16C  16  16   SEC
13:D16D  16  16   SBC $0024,X       ; Subtract the reference word.
13:D170  16  16   STA $0000
13:D173  16  16   LDA $08
13:D175  16  16   CLC
13:D176  16  16   ADC $0000
13:D179  16  16   STA $08           ; Update child Y.
13:D17B  16  16   SEP #$30
13:D17D   8   8   RTS
```

### 13:D197

Request a nozzle attachment.

```asm
; Source    M   X   Instruction       Interpretation
13:D197   8   8   JSL $02D8A7       ; Ask for an actor slot, with Z set for success.
```

### 13:D19B

Create a pipe section.

```asm
; Source    M   X   Instruction       Interpretation
13:D19B   8  16   BNE $13:D1CC
13:D19D   8  16   REP #$10
13:D19F   8  16   INC $0000,X
13:D1A2   8  16   LDA #$68
13:D1A4   8  16   STA $000A,X       ; ID $68.
13:D1A7   8  16   LDA $18
13:D1A9   8  16   STA $0018,X
13:D1AC   8  16   LDA $16
13:D1AE   8  16   STA $0016,X
13:D1B1   8  16   LDA $11
13:D1B3   8  16   STA $0011,X
13:D1B6   8  16   LDA #$04
13:D1B8   8  16   STA $0002,X       ; Start in action four.
13:D1BB   8  16   TYA
13:D1BC   8  16   STA $000B,X       ; Store section index.
13:D1BF   8  16   PHX
13:D1C0   8  16   JSR $D1CD         ; Compute position.
13:D1C3   8  16   PLX
13:D1C4   8  16   REP #$20
13:D1C6  16  16   TDC
13:D1C7  16  16   STA $003E,X       ; Store the nozzle address.
13:D1CA  16  16   SEP #$30
13:D1CC   8   8   RTS
```

### 13:D1CD

Place a section relative to the nozzle.

```asm
; Source    M   X   Instruction       Interpretation
13:D1CD   8  16   PHP
13:D1CE   8  16   REP #$30
13:D1D0  16  16   TYA
13:D1D1  16  16   AND #$00FF
13:D1D4  16  16   ASL A
13:D1D5  16  16   ASL A
13:D1D6  16  16   TAY
13:D1D7  16  16   LDA $05
13:D1D9  16  16   CLC
13:D1DA  16  16   ADC $CEB5,Y       ; Add the X offset.
13:D1DD  16  16   STA $0005,X
13:D1E0  16  16   LDA $08
13:D1E2  16  16   CLC
13:D1E3  16  16   ADC $CEB7,Y       ; Add the Y offset.
13:D1E6  16  16   STA $0008,X
13:D1E9  16  16   SEP #$20
13:D1EB   8  16   PLP
```

### 13:D1EC

Return to attachment setup.

```asm
; Source    M   X   Instruction       Interpretation
13:D1EC   8  16   RTS               ; Resume with the caller index width restored.
```

### 80:DCB9

Dispatch projectile $1B.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; Select offset $36.
```

### 80:F9C0

Enter the projectile controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F9C0   8   8   JSL $08CEFD       ; Long call to bank eight.
80:F9C4   8   8   RTS
```

### 08:CEFD

Choose the projectile lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
08:CEFD   8   8   LDX $01
08:CEFF   8   8   JSR ($CF03,X)     ; Dispatch by even routine offset.
08:CF02   8   8   RTL
```

### 08:CF0F

Initialize by parameter.

```asm
; Source    M   X   Instruction       Interpretation
08:CF0F   8   8   LDA #$02
08:CF11   8   8   STA $01           ; Set routine two.
08:CF13   8   8   STZ $03
08:CF15   8   8   LDA #$06
08:CF17   8   8   STA $12
08:CF19   8   8   LDA $11
08:CF1B   8   8   STA $10
08:CF1D   8   8   STZ $3B
08:CF1F   8   8   LDX $0B
08:CF21   8   8   JSR ($CF25,X)     ; Parameter four selects the flood initializer.
08:CF24   8   8   RTS
```

### 08:CF7A

Start the flood.

```asm
; Source    M   X   Instruction       Interpretation
08:CF7A   8   8   LDA #$03
08:CF7C   8   8   STA $26
08:CF7E   8   8   STA $27
08:CF80   8   8   LDA #$04
08:CF82   8   8   STA $12
08:CF84   8   8   LDA #$40
08:CF86   8   8   TSB $00
08:CF88   8   8   LDA #$01
08:CF8A   8   8   STA $28
08:CF8C   8   8   LDA #$17
08:CF8E   8   8   STA $00C1
08:CF91   8   8   LDA #$13
08:CF93   8   8   STA $00C2
08:CF96   8   8   REP #$20
08:CF98  16   8   LDA #$0138
08:CF9B  16   8   STA $7FCD9A       ; Store initial word $0138.
08:CF9F  16   8   STA $00BF
08:CFA2  16   8   LDA #$D47D
08:CFA5  16   8   STA $20
08:CFA7  16   8   SEP #$20
08:CFA9   8   8   LDA #$0F
08:CFAB   8   8   JSL $04B967
08:CFAF   8   8   JSR $D467
08:CFB2   8   8   LDA #$04
08:CFB4   8   8   STA $02           ; Select active offset four.
08:CFB6   8   8   RTS
```

### 08:D02A

Verify the linked core.

```asm
; Source    M   X   Instruction       Interpretation
08:D02A   8   8   LDA $10
08:D02C   8   8   TSB $11
08:D02E   8   8   REP #$30
08:D030  16  16   LDA $7FCD98       ; Read the room owner pointer.
08:D034  16  16   TAX
08:D035  16  16   SEP #$20
08:D037   8  16   LDA $0000,X
08:D03A   8  16   BEQ $08:D04F
08:D03C   8  16   LDA $0001,X
08:D03F   8  16   CMP #$04
08:D041   8  16   BEQ $08:D04F
08:D043   8  16   SEP #$10
08:D045   8   8   JSL $02D636
08:D049   8   8   LDX $02
08:D04B   8   8   JSR ($D058,X)     ; Select by action.
08:D04E   8   8   RTS
```

### 08:D04F

Begin projectile retirement.

```asm
; Source    M   X   Instruction       Interpretation
08:D04F   8  16   SEP #$10
08:D051   8   8   LDA #$04
08:D053   8   8   STA $01           ; Select routine four.
08:D055   8   8   STZ $02
08:D057   8   8   RTS
```

### 08:D1C0

Dispatch the flood sequence.

```asm
; Source    M   X   Instruction       Interpretation
08:D1C0   8   8   LDX $03
08:D1C2   8   8   JSR ($D1CE,X)     ; Select one of four local phases.
08:D1C5   8   8   JSL $04CB31
08:D1C9   8   8   JSL $04B94A
08:D1CD   8   8   RTS
```

### 08:D1D6

Wait for the initial animation marker.

```asm
; Source    M   X   Instruction       Interpretation
08:D1D6   8   8   LDA $0F
08:D1D8   8   8   BPL $08:D1FC      ; Nonnegative waits.
08:D1DA   8   8   LDA #$10
08:D1DC   8   8   JSL $04B967
08:D1E0   8   8   LDA #$60
08:D1E2   8   8   STA $34           ; Seed 96.
08:D1E4   8   8   LDA #$01
08:D1E6   8   8   STA $08ED
08:D1E9   8   8   STA $08F4
08:D1EC   8   8   LDA #$02
08:D1EE   8   8   STA $03           ; Advance to timed movement.
08:D1F0   8   8   REP #$10
08:D1F2   8  16   LDY #$0001
08:D1F5   8  16   SEP #$10
08:D1F7   8   8   LDY #$01
08:D1F9   8   8   JSR $D2F7
08:D1FC   8   8   RTS
```

### 08:D1FD

Run timed movement.

```asm
; Source    M   X   Instruction       Interpretation
08:D1FD   8   8   JSR $D42C         ; Apply movement.
08:D200   8   8   LDA #$42
08:D202   8   8   JSL $01802B
08:D206   8   8   DEC $34           ; Count down.
08:D208   8   8   BNE $08:D214
08:D20A   8   8   LDA #$11
08:D20C   8   8   JSL $04B967
08:D210   8   8   LDA #$04
08:D212   8   8   STA $03           ; Advance to the final marker wait.
08:D214   8   8   RTS
```

### 08:D215

Complete flooding.

```asm
; Source    M   X   Instruction       Interpretation
08:D215   8   8   LDA $0F
08:D217   8   8   BPL $08:D246      ; Wait for a negative marker.
08:D219   8   8   LDA #$01
08:D21B   8   8   STA $7FCD97       ; Acknowledge the core.
08:D21F   8   8   LDA #$0C
08:D221   8   8   STA $12
08:D223   8   8   REP #$20
08:D225  16   8   LDA $1E5D
08:D228  16   8   CLC
08:D229  16   8   ADC #$0080
08:D22C  16   8   STA $05           ; Move to camera plus 128.
08:D22E  16   8   LDA $1E60
08:D231  16   8   CLC
08:D232  16   8   ADC #$00B8
08:D235  16   8   STA $08           ; Set Y to camera plus 184.
08:D237  16   8   LDA #$D49B
08:D23A  16   8   STA $20
08:D23C  16   8   SEP #$20
08:D23E   8   8   LDA #$02
08:D240   8   8   STA $3B
08:D242   8   8   LDA #$06
08:D244   8   8   STA $03           ; Enter the inert local state.
08:D246   8   8   RTS
```

### 08:D247

Remain in the last state.

```asm
; Source    M   X   Instruction       Interpretation
08:D247   8   8   RTS               ; No further marker changes here.
```

## Sources

- `docs/bosses/encounters/X3-PressDisposer.md`
- `docs/levels/native-stage-variants.md`
- `docs/parity/native-code/x3/x3-proximity.md`
- `XSharp.Bosses.X3/Module.cs`
- `XSharp.Bosses.X3/PressDisposer.cs`
- `XSharp.Bosses.X3/PressDisposerPart.cs`
- `XSharp.Bosses.X3/PressDisposerShot.cs`
- `XSharp.Bosses.X3/Controllers/PressDisposerControl.cs`
- `XSharp.Tests/PressDisposerTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/10.xlevel`

## Open questions

- PressDisposerControl.Advance allows cargo to satisfy its OR condition even when player X is at least 208 and player Y is below 128. The native code only reads the cargo pointer on the X-below-208 branch. At local (208,127) and cargo X=192 with no pending action, the C# expression starts warning and the native position test fails. This is a branch comparison, not evidence that this tuple occurs in a live encounter.
- The native idle timer stops whenever the request byte is nonzero. The C# Waiting branch decrements its timer while still waiting. A native request of three writes the broken latch and requests six first. The C# switch can move directly from three to warning. Actual relative child scheduling has not been measured.
- Native tether reversal complements each signed velocity word without adding one. For example -512 becomes +511 subpixels per update. The C# control negates the vector exactly. Native link slots receive their own rounded velocities while PressDisposerPart interpolates the current displacement.
- PressDisposer.OnThink calls FinishFlood when no flood shot can be created. The native caller enters its completion wait without testing the allocation result. No substitute completion store was found on that failure path. Whether the pool can be full at that moment is unresolved.
- Successful body and attachment allocations restore byte indexes. The allocator returns word X on exhaustion and some failure exits bypass the local SEP. Immediate-width decoding at subsequent calls follows the successful path. Failure scheduling, actual player input, camera admission and full encounter parity are untested. Static source and ROM review only.
