# X2 — Magna Centipede tail volley, approach coordinates and return masks

The X2 USA projectile table at $80:FA37 sends selector $16 to $04:D00B. The source is boss $34's four-role volley, not a direct event record. The two type-three boss placements are stage 5 index 118 and stage 12 index 18. The allocator tries roles three down to zero and aborts on the first failure. The normal path waits for fixed departure and arrival masks, shares an orbit delay, snapshots the player, attacks and returns to the owner's moving joints. A correction to the earlier Tail.md note is needed. CMP at $04:D121 sets carry on equality, but the two 16-bit ASL instructions at $04:D130 and $04:D131 overwrite it. For the three eligible roles, the X addition at $04:D136 has carry zero. MagnaCentipedeTailControl.Advance adds one extra pixel. For player X 660 the original approach X words are 404, 916 and 660, compared with managed 405, 917 and 661.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile $16 direct page, $40-byte slot | +$00 | 1 | Activity flag, incremented on creation. | `04:B45D`, `80:D162`, `00:DB69` |
| Projectile $16 direct page, $40-byte slot | +$01 | 1 | Lifecycle byte offsets zero initialize, two active, four release and six broken. | `04:D00B`, `04:D01A`, `04:D090`, `04:D2D9`, `04:D327` |
| Projectile $16 direct page, $40-byte slot | +$02 | 1 | Active offsets zero departure, two approach, four orbit, six rush, eight return, ten standby. Reused as the broken dispatch offset. | `04:D095`, `04:D364`, `04:D092`, `04:D2ED` |
| Projectile $16 direct page, $40-byte slot | +$03 | 1 | Inner state offset or one-time latch. Cleared by the phase change helper. | `04:D366`, `04:D0F6`, `04:D1D7`, `04:D238`, `04:D297` |
| Projectile $16 direct page, $40-byte slot | +$05 | 2 | Integer X. Approach stores player X plus the role's signed word with carry clear. | `08:E2D6`, `04:D04A`, `04:D139`, `04:D2BD` |
| Projectile $16 direct page, $40-byte slot | +$08 | 2 | Integer Y. The fractional bytes at +$04 and +$07 are outside these stores. | `08:E2DB`, `04:D052`, `04:D142`, `04:D2C6` |
| Projectile $16 direct page, $40-byte slot | +$0A | 1 | Projectile-pool ID $16. | `04:B462`, `80:D1BA` |
| Projectile $16 direct page, $40-byte slot | +$0B | 1 | Raw role three down to zero. Indexes angle and offset data and determines the role bit. | `04:B466`, `04:D054`, `04:D10A`, `04:D498` |
| Projectile $16 direct page, $40-byte slot | +$0C | 2 | Boss direct-page address. Position and health reads do not use an object-generation check. | `04:B46F`, `04:D06B`, `04:D2B4`, `04:D4C7`, `04:D54E` |
| Projectile $16 direct page, $40-byte slot | +$0E | 1 | Prior submission result used by outbound and broken states. | `80:D1B8`, `00:D882`, `04:D0C3`, `04:D321` |
| Projectile $16 direct page, $40-byte slot | +$10 | 1 | Private bit six marks a boss below sixteen HP on this part's initialization. | `04:D067`, `04:D07A`, `04:D114`, `04:D1EB` |
| Projectile $16 direct page, $40-byte slot | +$11 | 1 | Orientation bits six and seven independently negate X and Y joint offsets through a word BIT starting at +$10. | `04:B489`, `04:D037`, `04:D524`, `04:D53D` |
| Projectile $16 direct page, $40-byte slot | +$1A | 2 | Horizontal velocity in signed 8.8 units. | `04:D356`, `04:D48A`, `04:D501`, `04:D312` |
| Projectile $16 direct page, $40-byte slot | +$1C | 2 | Upward velocity, sign reversed from the Cx4 Y output. | `04:D35F`, `04:D493`, `04:D50A`, `04:D317` |
| Projectile $16 direct page, $40-byte slot | +$1E | 2 | Broken motion uses $0040, vertical acceleration one quarter pixel with zero horizontal acceleration. | `04:D31C` |
| Projectile $16 direct page, $40-byte slot | +$20 | 2 | Descriptor $06:E082, centered with horizontal and vertical extents two. | `04:D063` |
| Projectile $16 direct page, $40-byte slot | +$26 | 1 | Contact damage three. | `04:D02D` |
| Projectile $16 direct page, $40-byte slot | +$27 | 1 | Six initially, zero on departure, one upon leaving the preceding draw window. | `04:D020`, `04:D0B8`, `04:D0C7` |
| Projectile $16 direct page, $40-byte slot | +$29 | 2 | Player X captured before the thirty-visit wait. | `04:D252`, `04:D45C` |
| Projectile $16 direct page, $40-byte slot | +$2D | 2 | Player Y from the same snapshot. | `04:D257`, `04:D464` |
| Projectile $16 direct page, $40-byte slot | +$37 | 1 | Private countdown reused for orbit delay, targeting, rush and hold. | `04:D1FD`, `04:D21D`, `04:D24B`, `04:D265`, `04:D27D` |
| Projectile $16 direct page, $40-byte slot | +$38 | 2 | Angle, 512 units per turn. | `04:D05E`, `04:D0DF`, `04:D14A`, `04:D442` |
| Projectile $16 direct page, $40-byte slot | +$3A | 2 | Projected magnitude. $0400 at launch and approach, up to $0800 outbound, $2000 in orbit. | `04:D0BF`, `04:D0EF`, `04:D14F`, `04:D1B7` |
| Projectile $16 direct page, $40-byte slot | +$3C | 2 | Orbit increment, starting at eight and increasing to sixteen. | `04:D213`, `04:D43D`, `04:D44C`, `04:D455` |
| Boss direct page | +$0C | 2 | Link from the boss to the attached tail. This differs from the projectile's pointer back to the body. | `04:B42E`, `04:B441` |
| Boss direct page | +$36 | 1 | Bit six mirrors the attached-tail hide flag and changes the break response. | `04:B43C`, `04:B44F`, `04:AD2A` |
| Shared low RAM | $1F53 | 1 | Each part initializes this to zero. The full departure value is $0F. Recall writes $FF and returns clear the low bits until exactly $F0. | `04:D022`, `04:D4A2`, `04:D11E`, `04:D28C`, `04:D4B0`, `04:AF3E` |
| Shared low RAM | $1F54 | 1 | Readiness bits must equal three or seven depending on the HP sample. | `04:D025`, `04:D4BE`, `04:D1F1` |
| Shared low RAM | $1F55 | 1 | Global break byte, separate from return completion. | `04:AC21`, `04:AD2E`, `04:AFC4`, `04:D089` |
| Shared low RAM | $1F56 | 1 | First part through readiness stores a shared 60 to 123 frame delay. | `04:D028`, `04:D1FA`, `04:D20B` |
| Shared low RAM | $09CC | 1 | Low frame bits determine the initial delay, orbit acceleration cadence and odd-frame broken submission. | `04:D201`, `04:D444`, `04:D2F2` |
| Data bank $06 | $E086 | 8 | Signed joint pairs (2,-16), (7,-18), (11,-24), (13,-30) before mirroring. | `04:D516`, `04:D52F` |
| Data bank $06 | $E08E | 4 | Sequence selectors $18, $18, $18 and $19. | `04:D07E` |
| Data bank $06 | $E092 | 8 | Four angular words spaced by 128. | `04:D05B` |
| Data bank $06 | $E09A | 12 | Three four-byte approach rows (-256,0), (256,0) and (0,-256). | `04:D133`, `04:D13B` |
| Data bank $06 | $E0A6 | 6 | Three heading words 416, 160 and 96. | `04:D147` |
| Data bank $06 | $E0AC | 6 | Three signed byte pairs for target offsets (-32,0), (32,0) and (0,-32). | `04:D3B6`, `04:D3CE` |
| Data bank $06 | $E0B2 | 6 | Three orbit angles 256, zero and 384. | `04:D1AF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA63` | `06 FB` | `80` | `80:FB06` | `80:D1BE` | Projectile $16 at byte offset 2C hex, one word in the program bank. |
| `00:FBF6` | `5E FD` | `00` | `00:FD5E` | `00:D225` | Owner ID $34 at byte offset 68 hex, one word in the program bank. |
| `04:AB6E` | `76 AB` | `04` | `04:AB76` | `04:AB6B` | Body or attached tail at byte offset 00 hex, one word in the program bank. |
| `04:AB70` | `FA B1` | `04` | `04:B1FA` | `04:AB6B` | Body or attached tail at byte offset 02 hex, one word in the program bank. |
| `04:AEFF` | `09 AF` | `04` | `04:AF09` | `04:AEFC` | Boss volley at byte offset 00 hex, one word in the program bank. |
| `04:AF01` | `12 AF` | `04` | `04:AF12` | `04:AEFC` | Boss volley at byte offset 02 hex, one word in the program bank. |
| `04:AF03` | `22 AF` | `04` | `04:AF22` | `04:AEFC` | Boss volley at byte offset 04 hex, one word in the program bank. |
| `04:AF05` | `3E AF` | `04` | `04:AF3E` | `04:AEFC` | Boss volley at byte offset 06 hex, one word in the program bank. |
| `04:AF07` | `54 AF` | `04` | `04:AF54` | `04:AEFC` | Boss volley at byte offset 08 hex, one word in the program bank. |
| `04:D010` | `18 D0` | `04` | `04:D018` | `04:D00D` | Projectile lifecycle at byte offset 00 hex, one word in the program bank. |
| `04:D012` | `89 D0` | `04` | `04:D089` | `04:D00D` | Projectile lifecycle at byte offset 02 hex, one word in the program bank. |
| `04:D014` | `E9 D2` | `04` | `04:D2E9` | `04:D00D` | Projectile lifecycle at byte offset 04 hex, one word in the program bank. |
| `04:D016` | `ED D2` | `04` | `04:D2ED` | `04:D00D` | Projectile lifecycle at byte offset 06 hex, one word in the program bank. |
| `04:D0A6` | `B2 D0` | `04` | `04:D0B2` | `04:D097` | Active phase at byte offset 00 hex, one word in the program bank. |
| `04:D0A8` | `F6 D0` | `04` | `04:D0F6` | `04:D097` | Active phase at byte offset 02 hex, one word in the program bank. |
| `04:D0AA` | `D7 D1` | `04` | `04:D1D7` | `04:D097` | Active phase at byte offset 04 hex, one word in the program bank. |
| `04:D0AC` | `38 D2` | `04` | `04:D238` | `04:D097` | Active phase at byte offset 06 hex, one word in the program bank. |
| `04:D0AE` | `97 D2` | `04` | `04:D297` | `04:D097` | Active phase at byte offset 08 hex, one word in the program bank. |
| `04:D0B0` | `DC D2` | `04` | `04:D2DC` | `04:D097` | Active phase at byte offset 0A hex, one word in the program bank. |
| `04:D0FB` | `03 D1` | `04` | `04:D103` | `04:D0F8` | Re-entry at byte offset 00 hex, one word in the program bank. |
| `04:D0FD` | `1E D1` | `04` | `04:D11E` | `04:D0F8` | Re-entry at byte offset 02 hex, one word in the program bank. |
| `04:D0FF` | `57 D1` | `04` | `04:D157` | `04:D0F8` | Re-entry at byte offset 04 hex, one word in the program bank. |
| `04:D101` | `8C D1` | `04` | `04:D18C` | `04:D0F8` | Re-entry at byte offset 06 hex, one word in the program bank. |
| `04:D1DC` | `E2 D1` | `04` | `04:D1E2` | `04:D1D9` | Surround at byte offset 00 hex, one word in the program bank. |
| `04:D1DE` | `E9 D1` | `04` | `04:D1E9` | `04:D1D9` | Surround at byte offset 02 hex, one word in the program bank. |
| `04:D1E0` | `1D D2` | `04` | `04:D21D` | `04:D1D9` | Surround at byte offset 04 hex, one word in the program bank. |
| `04:D23D` | `45 D2` | `04` | `04:D245` | `04:D23A` | Attack at byte offset 00 hex, one word in the program bank. |
| `04:D23F` | `5B D2` | `04` | `04:D25B` | `04:D23A` | Attack at byte offset 02 hex, one word in the program bank. |
| `04:D241` | `6D D2` | `04` | `04:D26D` | `04:D23A` | Attack at byte offset 04 hex, one word in the program bank. |
| `04:D243` | `86 D2` | `04` | `04:D286` | `04:D23A` | Attack at byte offset 06 hex, one word in the program bank. |
| `04:D2FD` | `01 D3` | `04` | `04:D301` | `04:D2EF` | Broken part at byte offset 00 hex, one word in the program bank. |
| `04:D2FF` | `21 D3` | `04` | `04:D321` | `04:D2EF` | Broken part at byte offset 02 hex, one word in the program bank. |
| `80:D167` | `AA D1` | `80` | `80:D1AA` | `80:D166` | Normal dispatch. |
| `80:D18B` | `B4 D1` | `80` | `80:D1B4` | `80:D18A` | Alternate dispatch. |
| `80:FB07` | `0B D0 04` | encoded | `04:D00B` | `80:FB06` | Assigned projectile bridge. |
| `00:FD5F` | `67 AB 04` | encoded | `04:AB67` | `00:FD5E` | Boss-family bridge. |
| `04:AF31` | `52 B4` | `04` | `04:B452` | `04:AF30` | Allocate the volley. |
| `04:AF34` | `2C B4` | `04` | `04:B42C` | `04:AF33` | Hide the attached tail. |
| `04:AF4A` | `3F B4` | `04` | `04:B43F` | `04:AF49` | Show the attached tail. |
| `04:B458` | `1C DB 00` | encoded | `00:DB1C` | `04:B457` | Scan eight projectile slots. |
| `04:B46A` | `7E B4` | `04` | `04:B47E` | `04:B469` | Inherit orientation. |
| `04:B473` | `D4 E2 08` | encoded | `08:E2D4` | `04:B472` | Copy starting coordinates. |
| `04:D042` | `0F D5` | `04` | `04:D50F` | `04:D041` | Mirrored offsets. |
| `04:D086` | `59 D8 00` | encoded | `00:D859` | `04:D085` | Initial visibility. |
| `04:D09B` | `9A D7 08` | encoded | `08:D79A` | `04:D09A` | Incoming weapon pass. |
| `04:D09F` | `52 D7 08` | encoded | `08:D752` | `04:D09E` | Player contact. |
| `04:D0CF` | `35 D3` | `04` | `04:D335` | `04:D0CE` | Projection before departure. |
| `04:D108` | `98 D4` | `04` | `04:D498` | `04:D107` | Set outside bit. |
| `04:D154` | `35 D3` | `04` | `04:D335` | `04:D153` | First projection without movement. |
| `04:D158` | `EF D3` | `04` | `04:D3EF` | `04:D157` | Compensate for player movement. |
| `04:D15B` | `69 D3` | `04` | `04:D369` | `04:D15A` | Heading. |
| `04:D190` | `75 D3` | `04` | `04:D375` | `04:D18F` | Pre-movement surround threshold. |
| `04:D1E7` | `B4 D4` | `04` | `04:D4B4` | `04:D1E6` | Set arrival bit. |
| `04:D233` | `0C D4` | `04` | `04:D40C` | `04:D232` | Place and accelerate the orbit. |
| `04:D268` | `5A D4` | `04` | `04:D45A` | `04:D267` | Compute rush vector. |
| `04:D29C` | `C2 D4` | `04` | `04:D4C2` | `04:D29B` | Aim at the moving joint. |
| `04:D29F` | `AF D9 00` | encoded | `00:D9AF` | `04:D29E` | Integrate on return. |
| `04:D2A3` | `49 D5` | `04` | `04:D549` | `04:D2A2` | Post-movement return threshold. |
| `04:D2CB` | `A6 D4` | `04` | `04:D4A6` | `04:D2CA` | Clear the role bit. |
| `04:D2EA` | `67 DB 00` | encoded | `00:DB67` | `04:D2E9` | Release the record. |
| `04:D308` | `42 CB 08` | encoded | `08:CB42` | `04:D307` | Draw broken-part velocity. |
| `04:D32A` | `19 D9 00` | encoded | `00:D919` | `04:D329` | Gravity integration. |
| `04:D34E` | `83 26 7E` | encoded | `7E:2683` | `04:D34D` | Cx4 projection entry in WRAM. |
| `04:D371` | `83 26 7E` | encoded | `7E:2683` | `04:D370` | Cx4 heading entry in WRAM. |
| `04:D39F` | `83 26 7E` | encoded | `7E:2683` | `04:D39E` | Cx4 distance entry in WRAM. |
| `04:D482` | `83 26 7E` | encoded | `7E:2683` | `04:D481` | Cx4 vector scaling for the rush. |
| `04:D4F9` | `83 26 7E` | encoded | `7E:2683` | `04:D4F8` | Cx4 vector scaling for the return. |
| `04:D583` | `83 26 7E` | encoded | `7E:2683` | `04:D582` | Cx4 attachment-distance request. |
| `04:AFCC` | `B1 B4` | `04` | `04:B4B1` | `04:AFCB` | Separate debris allocation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8036

Establish the ordinary data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Narrow the registers.
00:8038   8   8   LDA #$06
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR $06 for absolute data accesses including the role tables.
```

### 80:D15A

Eight projectile records at $1318 up to $1518 exclusive.

```asm
; Source    M   X   Instruction       Interpretation
80:D15A   8   8   REP #$20
80:D15C  16   8   LDA #$1318
80:D15F  16   8   TCD               ; Transfer each slot address to direct page.
80:D160  16   8   SEP #$30          ; Use byte widths for the active test.
80:D162   8   8   LDA $00
80:D164   8   8   BEQ $80:D169      ; Skip empty slots.
80:D166   8   8   JSR $D1AA         ; Snapshot and dispatch.
80:D169   8   8   LDA $1F26
80:D16C   8   8   BNE $80:D197      ; A mode change diverts to the alternate tail.
80:D16E   8   8   REP #$21
80:D170  16   8   TDC
80:D171  16   8   ADC #$0040        ; Add $40 bytes.
80:D174  16   8   CMP #$1518
80:D177  16   8   BCC $80:D15F      ; Continue below the bound.
80:D179  16   8   SEP #$30
80:D17B   8   8   RTS
```

### 80:D17C

Alternate projectile pass.

```asm
; Source    M   X   Instruction       Interpretation
80:D17C   8   8   REP #$20
80:D17E  16   8   LDA #$1318
80:D181  16   8   TCD
80:D182  16   8   SEP #$30
80:D184   8   8   LDA $00
80:D186   8   8   BEQ $80:D197      ; Skip empty slots.
80:D188   8   8   BPL $80:D18F      ; Positive activity bypasses normal logic.
80:D18A   8   8   JSR $D1B4         ; Negative activity enters dispatch beyond the snapshots.
80:D18D   8   8   BRA $80:D197
```

### 80:D18F

Alternate submission and advance.

```asm
; Source    M   X   Instruction       Interpretation
80:D18F   8   8   LDA $0E
80:D191   8   8   BPL $80:D197      ; Skip when the prior marker is nonnegative.
80:D193   8   8   JSL $00D859       ; Submit without advancing phases.
80:D197   8   8   LDA $1F26
80:D19A   8   8   BEQ $80:D169      ; Rejoin the ordinary loop when the mode clears.
80:D19C   8   8   REP #$21
80:D19E  16   8   TDC
80:D19F  16   8   ADC #$0040        ; Use the same stride.
80:D1A2  16   8   CMP #$1518
80:D1A5  16   8   BCC $80:D181
80:D1A7  16   8   SEP #$30
80:D1A9   8   8   RTS
```

### 80:D1AA

Capture integer coordinates before the ID jump.

```asm
; Source    M   X   Instruction       Interpretation
80:D1AA   8   8   REP #$20
80:D1AC  16   8   LDA $05
80:D1AE  16   8   STA $22           ; Save X.
80:D1B0  16   8   LDA $08
80:D1B2  16   8   STA $24           ; Save Y.
80:D1B4  16   8   SEP #$20          ; Alternate dispatch joins here.
80:D1B6   8   8   LDA #$80
80:D1B8   8   8   TRB $0E           ; Clear bit seven of +$0E. A prior visible value of $81 remains nonzero.
80:D1BA   8   8   LDA $0A           ; Read ID $16.
80:D1BC   8   8   ASL A
80:D1BD   8   8   TAX
80:D1BE   8   8   JMP ($FA37,X)     ; Twice $16 is $2C, selecting $80:FA63.
```

### 80:FB06

Projectile $16 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB06   8   8   JSL $04D00B       ; Enter bank $04 with eight-bit A and indexes.
80:FB0A   8   8   RTS               ; Return to the walker.
```

### 00:D221

The separate type-three actor table identifies the owner.

```asm
; Source    M   X   Instruction       Interpretation
00:D221   8   8   LDA $0A           ; Body ID $34 has byte offset $68.
00:D223   8   8   ASL A
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Select the word at $00:FBF6.
```

### 00:FD5E

Body $34 bridge.

```asm
; Source    M   X   Instruction       Interpretation
00:FD5E   8   8   JSL $04AB67       ; Enter the body and linked-part dispatcher.
00:FD62   8   8   RTS
```

### 04:AB67

Owner parameter determines its role.

```asm
; Source    M   X   Instruction       Interpretation
04:AB67   8   8   LDA $0B
04:AB69   8   8   ASL A             ; The two boss placements have subtype zero. Subtype one is a different linked actor.
04:AB6A   8   8   TAX
04:AB6B   8   8   JMP ($AB6E,X)     ; Index the program-bank word table.
```

### 04:AC21

Owner initialization.

```asm
; Source    M   X   Instruction       Interpretation
04:AC21   8   8   STZ $1F55         ; Reset the global break flag.
```

### 04:AEFA

Owner attack states.

```asm
; Source    M   X   Instruction       Interpretation
04:AEFA   8   8   LDX $03
04:AEFC   8   8   JMP ($AEFF,X)     ; Five words include the launch and completion wait.
```

### 04:AF22

Begin the returnable attack when the current sequence is ready.

```asm
; Source    M   X   Instruction       Interpretation
04:AF22   8   8   LDA $0F
04:AF24   8   8   BPL $04:AF3B      ; Keep waiting on a clear terminal bit.
04:AF26   8   8   LDA #$06
04:AF28   8   8   STA $03           ; Select the completion wait before allocating.
04:AF2A   8   8   LDA #$51
04:AF2C   8   8   JSL $008549
04:AF30   8   8   JSR $B452         ; Request up to four projectile slots.
04:AF33   8   8   JSR $B42C         ; Hide the linked tail even if allocation was incomplete.
04:AF36   8   8   LDA #$0C
04:AF38   8   8   JMP $B352         ; Select sequence $0C.
```

### 04:AF3B

Sequence wait.

```asm
; Source    M   X   Instruction       Interpretation
04:AF3B   8   8   JMP $B394         ; Continue the current pose while waiting.
```

### 04:AF3E

The owner requires exact return completion.

```asm
; Source    M   X   Instruction       Interpretation
04:AF3E   8   8   LDA $1F53
04:AF41   8   8   CMP #$F0
04:AF43   8   8   BNE $04:AF51      ; Only $F0 advances.
04:AF45   8   8   LDA #$08
04:AF47   8   8   STA $03           ; Select the recovery state.
04:AF49   8   8   JSR $B43F         ; Restore the linked tail.
04:AF4C   8   8   LDA #$0D
04:AF4E   8   8   JMP $B352         ; Start sequence $0D.
```

### 04:AF51

Incomplete volley.

```asm
; Source    M   X   Instruction       Interpretation
04:AF51   8   8   JMP $B394         ; Continue updating the waiting pose.
```

### 04:B42C

Hide the attached tail.

```asm
; Source    M   X   Instruction       Interpretation
04:B42C   8   8   REP #$10
04:B42E   8  16   LDX $0C           ; Load the body's link to its separate tail record.
04:B430   8  16   LDA #$40
04:B432   8  16   ORA $002C,X
04:B435   8  16   STA $002C,X       ; Set bit six in that record's +$2C.
04:B438   8  16   SEP #$10
04:B43A   8   8   LDA #$40
04:B43C   8   8   TSB $36           ; Set the matching bit in body +$36.
04:B43E   8   8   RTS
```

### 04:B43F

Undo the hide flags after exact completion.

```asm
; Source    M   X   Instruction       Interpretation
04:B43F   8   8   REP #$10
04:B441   8  16   LDX $0C
04:B443   8  16   LDA $002C,X
04:B446   8  16   AND #$BF
04:B448   8  16   STA $002C,X       ; Clear bit six of linked +$2C.
04:B44B   8  16   SEP #$10
04:B44D   8   8   LDA #$40
04:B44F   8   8   TRB $36           ; Clear body +$36 bit six.
04:B451   8   8   RTS
```

### 04:B452

Allocate parts in descending role order.

```asm
; Source    M   X   Instruction       Interpretation
04:B452   8   8   REP #$10
04:B454   8  16   LDY #$0003        ; Start Y at three.
04:B457   8  16   JSL $00DB1C       ; First-free scan returns M8 and X16, preserving Y.
04:B45B   8  16   BNE $04:B47B      ; A failed request terminates the loop without undoing earlier successes.
04:B45D   8  16   INC $0000,X       ; Activate.
04:B460   8  16   LDA #$16
04:B462   8  16   STA $000A,X       ; Store projectile ID $16.
04:B465   8  16   TYA
04:B466   8  16   STA $000B,X       ; Store raw role three, two, one or zero.
04:B469   8  16   JSR $B47E         ; Inherit the owner's runtime key and orientation.
04:B46C   8  16   REP #$20
04:B46E  16  16   TDC               ; Capture the body's direct page.
04:B46F  16  16   STA $000C,X       ; Save the body address in the projectile, distinct from the body's link to its attached tail.
04:B472  16  16   JSL $08E2D4       ; Copy integer coordinates with wide A and X.
04:B476  16  16   SEP #$20
04:B478   8  16   DEY               ; Decrement Y as a word.
04:B479   8  16   BPL $04:B457      ; Continue through role zero.
04:B47B   8  16   SEP #$10          ; Restore byte indices on both outcomes.
04:B47D   8   8   RTS
```

### 04:B47E

Copy owner attributes at creation.

```asm
; Source    M   X   Instruction       Interpretation
04:B47E   8  16   LDA $18
04:B480   8  16   STA $0018,X       ; Copy +$18.
04:B483   8  16   LDA $11
04:B485   8  16   AND #$3F          ; Retain the low six flag bits.
04:B487   8  16   ORA $33           ; Merge the owner's mask at +$33.
04:B489   8  16   STA $0011,X       ; Store the launch orientation.
04:B48C   8  16   RTS
```

### 08:E2D4

Two word stores for the launch position.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Store integer X without overwriting the fractional byte.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Store integer Y.
08:E2DE  16  16   RTL
```

### 00:DB1C

Allocate the first empty projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB1C   8  16   REP #$30
00:DB1E  16  16   LDX #$1318
00:DB21  16  16   LDA $0000,X       ; Require a zero first word.
00:DB24  16  16   BEQ $00:DAFF      ; Success returns the record address in X.
00:DB26  16  16   TXA
00:DB27  16  16   CLC
00:DB28  16  16   ADC #$0040        ; Add the stride.
00:DB2B  16  16   TAX
00:DB2C  16  16   CPX #$1518        ; Eight slots before the exclusive upper bound.
00:DB2F  16  16   BCC $00:DB21
00:DB31  16  16   SEP #$20
00:DB33   8  16   LDA #$01          ; Return one on failure.
00:DB35   8  16   RTL
```

### 00:DAFF

Common successful allocation.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set Z and narrow A. Indexes remain wide.
00:DB01   8  16   RTL
```

### 04:D00B

Projectile lifecycle dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:D00B   8   8   LDX $01
04:D00D   8   8   JMP ($D010,X)     ; Four word offsets zero, two, four and six select setup, active, release or broken motion.
```

### 04:D018

Initialize a part and sample the owner's health.

```asm
; Source    M   X   Instruction       Interpretation
04:D018   8   8   LDA #$02
04:D01A   8   8   STA $01           ; Arm active processing.
04:D01C   8   8   LDA #$06
04:D01E   8   8   STA $12
04:D020   8   8   STA $27           ; Initial HP six.
04:D022   8   8   STZ $1F53         ; Every initializing part clears the shared departure and return byte.
04:D025   8   8   STZ $1F54         ; Reset readiness.
04:D028   8   8   STZ $1F56         ; Clear the shared delay.
04:D02B   8   8   LDA #$03
04:D02D   8   8   STA $26           ; Contact strength three.
04:D02F   8   8   STZ $28           ; Clear response selector.
04:D031   8   8   LDA #$3F
04:D033   8   8   STA $16           ; Set group $3F.
04:D035   8   8   LDA #$0E
04:D037   8   8   TRB $11           ; Replace flag bits one through three.
04:D039   8   8   LDA $7F8348
04:D03D   8   8   TSB $11
04:D03F   8   8   REP #$20
04:D041  16   8   JSR $D50F         ; Compute signed and mirrored joint offsets.
04:D044  16   8   LDA $0000
04:D047  16   8   CLC
04:D048  16   8   ADC $05
04:D04A  16   8   STA $05           ; Add the joint X adjustment to the copied X word.
04:D04C  16   8   LDA $0002
04:D04F  16   8   CLC
04:D050  16   8   ADC $08
04:D052  16   8   STA $08           ; Apply the Y adjustment.
04:D054  16   8   LDA $0B
04:D056  16   8   AND #$00FF
04:D059  16   8   ASL A
04:D05A  16   8   TAX
04:D05B  16   8   LDA $E092,X       ; Role-indexed starting angles 0, 128, 256, 384 in a 512-unit turn.
04:D05E  16   8   STA $38
04:D060  16   8   LDA #$E082
04:D063  16   8   STA $20           ; Install collision descriptor $06:E082.
04:D065  16   8   SEP #$20
04:D067   8   8   STZ $10           ; Clear the private low-health indicator.
04:D069   8   8   REP #$10
04:D06B   8  16   LDX $0C           ; Use the owner's record pointer.
04:D06D   8  16   LDA $0027,X
04:D070   8  16   AND #$7F          ; Strip the upper HP bit.
04:D072   8  16   CMP #$10
04:D074   8  16   SEP #$10
04:D076   8   8   BCS $04:D07C      ; At 16 HP or above, leave +$10 clear.
04:D078   8   8   LDA #$40
04:D07A   8   8   TSB $10           ; Set bit six below 16 HP.
04:D07C   8   8   LDX $0B
04:D07E   8   8   LDA $E08E,X       ; Roles zero through two select $18, role three selects $19.
04:D081   8   8   JSL $08C690
04:D085   8   8   JML $00D859       ; Submit once before the first movement.
```

### 04:D089

A break takes precedence over the normal phase.

```asm
; Source    M   X   Instruction       Interpretation
04:D089   8   8   LDA $1F55
04:D08C   8   8   BEQ $04:D095      ; Only a zero break flag continues normally.
04:D08E   8   8   LDA #$06
04:D090   8   8   STA $01           ; Choose broken state six.
04:D092   8   8   STZ $02           ; Reset the broken substate.
04:D094   8   8   RTL               ; The random kick starts on the next dispatch.
```

### 04:D095

Normal update order.

```asm
; Source    M   X   Instruction       Interpretation
04:D095   8   8   LDX $02
04:D097   8   8   JSR ($D0A6,X)     ; Dispatch the phase first.
04:D09A   8   8   JSL $08D79A       ; Weapon interaction before player contact.
04:D09E   8   8   JSL $08D752       ; Check player contact.
04:D0A2   8   8   JML $00D859       ; Finally compute submission for the next update.
```

### 04:D0B2

First departure visit disables hits and checks previous visibility.

```asm
; Source    M   X   Instruction       Interpretation
04:D0B2   8   8   LDX $03
04:D0B4   8   8   BNE $04:D0C3      ; Later visits preserve speed.
04:D0B6   8   8   INC $03
04:D0B8   8   8   STZ $27           ; Zero HP during outbound travel.
04:D0BA   8   8   REP #$20
04:D0BC  16   8   LDA #$0400
04:D0BF  16   8   STA $3A           ; Initial magnitude is $0400.
04:D0C1  16   8   SEP #$20
04:D0C3   8   8   LDA $0E
04:D0C5   8   8   BNE $04:D0CE      ; Continue travel while the preceding marker is nonzero.
04:D0C7   8   8   INC $27           ; Otherwise restore HP to one.
04:D0C9   8   8   LDA #$02
04:D0CB   8   8   JMP $D364         ; Enter phase two without another movement.
```

### 04:D0CE

Accelerating departure.

```asm
; Source    M   X   Instruction       Interpretation
04:D0CE   8   8   JSR $D335         ; Project the current polar velocity.
04:D0D1   8   8   JSL $00D9AF       ; Move before changing angle or speed.
04:D0D5   8   8   REP #$21
04:D0D7  16   8   LDA $38
04:D0D9  16   8   ADC #$0004        ; Add four and wrap with $01FF.
04:D0DC  16   8   AND #$01FF
04:D0DF  16   8   STA $38
04:D0E1  16   8   LDA $3A
04:D0E3  16   8   CLC
04:D0E4  16   8   ADC #$0040        ; Increase speed by $40.
04:D0E7  16   8   CMP #$0800
04:D0EA  16   8   BCC $04:D0EF
04:D0EC  16   8   LDA #$0800        ; Cap at $0800.
04:D0EF  16   8   STA $3A
04:D0F1  16   8   SEP #$20
04:D0F3   8   8   JMP $D330         ; Tail-call the common tick.
```

### 04:D0F6

Re-entry, alignment and pursuit.

```asm
; Source    M   X   Instruction       Interpretation
04:D0F6   8   8   LDX $03
04:D0F8   8   8   JMP ($D0FB,X)     ; Four substate words.
```

### 04:D103

Register every role as outside before deciding who approaches.

```asm
; Source    M   X   Instruction       Interpretation
04:D103   8   8   LDA #$02
04:D105   8   8   STA $03
04:D107   8   8   JSR $D498         ; Set the departure bit.
04:D10A   8   8   LDA $0B
04:D10C   8   8   CMP #$02
04:D10E   8   8   BCC $04:D11D      ; Roles zero and one always approach.
04:D110   8   8   CMP #$03
04:D112   8   8   BEQ $04:D118      ; Role three always parks.
04:D114   8   8   BIT $10
04:D116   8   8   BVS $04:D11D      ; Role two approaches only when the earlier HP sample set bit six.
04:D118   8   8   LDA #$0A
04:D11A   8   8   JMP $D364         ; Otherwise select phase $0A.
```

### 04:D11D

Eligible role.

```asm
; Source    M   X   Instruction       Interpretation
04:D11D   8   8   RTS               ; Wait in substate two on the next pass.
```

### 04:D11E

Set the initial approach coordinates after all four departure bits are present.

```asm
; Source    M   X   Instruction       Interpretation
04:D11E   8   8   LDA $1F53
04:D121   8   8   CMP #$0F          ; Equality sets C here but this carry does not survive to the X addition.
04:D123   8   8   BNE $04:D156      ; Require exactly $0F.
04:D125   8   8   LDA #$04
04:D127   8   8   STA $03           ; Select alignment.
04:D129   8   8   REP #$20          ; Use a 16-bit accumulator.
04:D12B  16   8   LDA $0B
04:D12D  16   8   AND #$00FF        ; The role is masked into 0 through 255.
04:D130  16   8   ASL A             ; First ASL writes zero to C because bit 15 is clear.
04:D131  16   8   ASL A             ; Second ASL also writes zero to C. For eligible roles the byte offsets are 0, 4 or 8.
04:D132  16   8   TAX               ; TAX changes N and Z only.
04:D133  16   8   LDA $E09A,X       ; Load the signed X displacement. LDA preserves the carry from the second shift.
04:D136  16   8   ADC $09DD         ; ADC adds player X without an extra pixel. This differs from the explicit plus one in MagnaCentipedeTailControl.
04:D139  16   8   STA $05           ; Store the integer X word without altering its fraction.
04:D13B  16   8   LDA $E09C,X
04:D13E  16   8   CLC               ; Clear carry separately for Y.
04:D13F  16   8   ADC $09E0
04:D142  16   8   STA $08           ; Store the corresponding player-relative Y.
04:D144  16   8   TXA
04:D145  16   8   LSR A             ; Divide the row offset by two for the angle words.
04:D146  16   8   TAX
04:D147  16   8   LDA $E0A6,X       ; Load angle 416, 160 or 96.
04:D14A  16   8   STA $38
04:D14C  16   8   LDA #$0400
04:D14F  16   8   STA $3A           ; Reset magnitude to $0400.
04:D151  16   8   SEP #$20
04:D153   8   8   JMP $D335         ; Project velocity without integrating on this visit.
```

### 04:D156

Incomplete departure mask.

```asm
; Source    M   X   Instruction       Interpretation
04:D156   8   8   RTS               ; No movement until the mask matches.
```

### 04:D157

Align by increasing the current heading.

```asm
; Source    M   X   Instruction       Interpretation
04:D157   8   8   JSR $D3EF         ; Apply the player's integer displacement first.
04:D15A   8   8   JSR $D369         ; Compute the heading to the role target.
04:D15D   8   8   REP #$20
04:D15F  16   8   LDA $7F86
04:D162  16   8   SEC
04:D163  16   8   SBC $38           ; Subtract the current angle.
04:D165  16   8   CLC
04:D166  16   8   ADC #$0005
04:D169  16   8   CMP #$000A
04:D16C  16   8   BCC $04:D185      ; The unsigned difference plus five must be below ten. This is a direct word comparison before masking, with accepted differences -5 through +4.
04:D16E  16   8   LDA $38
04:D170  16   8   CLC
04:D171  16   8   ADC #$0004        ; Otherwise turn by four.
04:D174  16   8   AND #$01FF        ; Wrap the updated angle to nine bits.
04:D177  16   8   STA $38
04:D179  16   8   SEP #$20
04:D17B   8   8   JSR $D335         ; Project.
04:D17E   8   8   JSL $00D9AF       ; Move.
04:D182   8   8   JMP $D330         ; Tick.
```

### 04:D185

Alignment accepted.

```asm
; Source    M   X   Instruction       Interpretation
04:D185  16   8   SEP #$20
04:D187   8   8   LDA #$06
04:D189   8   8   STA $03           ; Select pursuit without integrating on this visit.
04:D18B   8   8   RTS
```

### 04:D18C

Seek the moving surround position.

```asm
; Source    M   X   Instruction       Interpretation
04:D18C   8   8   JSR $D3EF         ; Compensate for player movement.
04:D18F   8   8   JSR $D375         ; Compute target distance.
04:D192   8   8   BCS $04:D1C0      ; At least twelve continues pursuit.
04:D194   8   8   JSR $D3AD         ; A smaller result recomputes signed differences.
04:D197   8   8   REP #$21
04:D199  16   8   LDA $7F80
04:D19C  16   8   ADC $05
04:D19E  16   8   STA $05           ; Snap integer X to the role target.
04:D1A0  16   8   LDA $7F83
04:D1A3  16   8   CLC
04:D1A4  16   8   ADC $08
04:D1A6  16   8   STA $08           ; Snap Y.
04:D1A8  16   8   LDA $0B
04:D1AA  16   8   AND #$00FF
04:D1AD  16   8   ASL A
04:D1AE  16   8   TAX
04:D1AF  16   8   LDA $E0B2,X       ; Select orbit angle by role.
04:D1B2  16   8   STA $38
04:D1B4  16   8   LDA #$2000
04:D1B7  16   8   STA $3A           ; Set the orbit radius operand to $2000.
04:D1B9  16   8   SEP #$20
04:D1BB   8   8   LDA #$04
04:D1BD   8   8   JMP $D364         ; Enter phase four.
```

### 04:D1C0

Pursuit continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:D1C0   8   8   JSR $D369         ; Recompute heading from signed deltas.
04:D1C3   8   8   LDA $7F86
04:D1C6   8   8   STA $38           ; Copy both result bytes to the angular field.
04:D1C8   8   8   LDA $7F87
04:D1CB   8   8   STA $39
04:D1CD   8   8   JSR $D335         ; Project the new heading.
04:D1D0   8   8   JSL $00D9AF       ; Move before ticking.
04:D1D4   8   8   JMP $D330
```

### 04:D1D7

Readiness and orbit phase.

```asm
; Source    M   X   Instruction       Interpretation
04:D1D7   8   8   LDX $03
04:D1D9   8   8   JMP ($D1DC,X)     ; Dispatch arrival, synchronization or orbit.
```

### 04:D1E2

Announce arrival once.

```asm
; Source    M   X   Instruction       Interpretation
04:D1E2   8   8   LDA #$02
04:D1E4   8   8   STA $03           ; Select synchronization.
04:D1E6   8   8   JMP $D4B4         ; Set the role bit in $1F54.
```

### 04:D1E9

Require an exact readiness mask and share the delay.

```asm
; Source    M   X   Instruction       Interpretation
04:D1E9   8   8   LDA #$03
04:D1EB   8   8   BIT $10
04:D1ED   8   8   BVC $04:D1F1      ; Default is three for roles zero and one.
04:D1EF   8   8   LDA #$07          ; Low-health parts require seven.
04:D1F1   8   8   CMP $1F54
04:D1F4   8   8   BNE $04:D217      ; Keep compensating for player movement until equality.
04:D1F6   8   8   LDA #$04
04:D1F8   8   8   STA $03
04:D1FA   8   8   LDA $1F56
04:D1FD   8   8   STA $37           ; Copy any existing delay to this part.
04:D1FF   8   8   BNE $04:D20E      ; Reuse a nonzero value without resampling.
04:D201   8   8   LDA $09CC
04:D204   8   8   AND #$3F          ; The first eligible part uses the low six frame bits.
04:D206   8   8   CLC
04:D207   8   8   ADC #$3C          ; Add sixty, giving 60 through 123.
04:D209   8   8   STA $37
04:D20B   8   8   STA $1F56         ; Publish the delay.
04:D20E   8   8   REP #$20
04:D210  16   8   LDA #$0008
04:D213  16   8   STA $3C           ; Initialize angular step eight.
04:D215  16   8   SEP #$20
04:D217   8   8   JSR $D3EF         ; Compensate for player movement even on the transition.
04:D21A   8   8   JMP $D330         ; Tick.
```

### 04:D21D

Orbit countdown.

```asm
; Source    M   X   Instruction       Interpretation
04:D21D   8   8   DEC $37           ; Decrement before deciding whether to project this visit.
04:D21F   8   8   BNE $04:D226      ; Continue while positive.
04:D221   8   8   LDA #$06
04:D223   8   8   JMP $D364         ; Zero enters phase six without another orbit step.
```

### 04:D226

Continue orbit.

```asm
; Source    M   X   Instruction       Interpretation
04:D226   8   8   LDA $37
04:D228   8   8   AND #$0F
04:D22A   8   8   BNE $04:D232      ; Issue the command on positive multiples of sixteen only.
04:D22C   8   8   LDA #$52
04:D22E   8   8   JSL $00851E
04:D232   8   8   JSR $D40C         ; Position relative to player and update angular step.
04:D235   8   8   JMP $D330         ; Tick.
```

### 04:D238

Snapshot, rush and hold.

```asm
; Source    M   X   Instruction       Interpretation
04:D238   8   8   LDX $03
04:D23A   8   8   JMP ($D23D,X)     ; Four words indexed by +$03.
```

### 04:D245

Lock the player target for a thirty-visit wait.

```asm
; Source    M   X   Instruction       Interpretation
04:D245   8   8   LDA #$02
04:D247   8   8   STA $03
04:D249   8   8   LDA #$1E
04:D24B   8   8   STA $37           ; Seed thirty.
04:D24D   8   8   REP #$20
04:D24F  16   8   LDA $09DD
04:D252  16   8   STA $29           ; Copy integer player X.
04:D254  16   8   LDA $09E0
04:D257  16   8   STA $2D           ; Copy integer Y.
04:D259  16   8   SEP #$20
04:D25B   8   8   DEC $37           ; Fall through into the first decrement in the same update.
04:D25D   8   8   BNE $04:D26A
04:D25F   8   8   LDA #$04
04:D261   8   8   STA $03           ; At zero select the rush.
04:D263   8   8   LDA #$07
04:D265   8   8   STA $37           ; Seven steps.
04:D267   8   8   JSR $D45A         ; Compute velocity toward the saved point, not the current player.
04:D26A   8   8   JMP $D330         ; Tick without advancing position.
```

### 04:D26D

Rush for seven integrations.

```asm
; Source    M   X   Instruction       Interpretation
04:D26D   8   8   DEC $37
04:D26F   8   8   BNE $04:D27F      ; Earlier steps go directly to motion.
04:D271   8   8   LDA #$06
04:D273   8   8   STA $03           ; On the seventh step select hold.
04:D275   8   8   LDA #$53
04:D277   8   8   JSL $00851E
04:D27B   8   8   LDA #$1E
04:D27D   8   8   STA $37           ; Load thirty for the next state.
04:D27F   8   8   JSL $00D9AF       ; Integrate even on the transition visit.
04:D283   8   8   JMP $D330
```

### 04:D286

Hold and recall.

```asm
; Source    M   X   Instruction       Interpretation
04:D286   8   8   DEC $37
04:D288   8   8   BNE $04:D294      ; Until zero only tick.
04:D28A   8   8   LDA #$FF
04:D28C   8   8   STA $1F53         ; Publish exactly $FF at the end of the hold.
04:D28F   8   8   LDA #$08
04:D291   8   8   JMP $D364         ; Enter phase eight.
```

### 04:D294

Hold continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:D294   8   8   JMP $D330         ; Advance the sequence.
```

### 04:D297

Return to the moving owner and test distance after movement.

```asm
; Source    M   X   Instruction       Interpretation
04:D297   8   8   LDX $03
04:D299   8   8   BNE $04:D2D0      ; An attached role skips motion.
04:D29B   8   8   JSR $D4C2         ; Compute a normalized velocity toward the current mirrored joint.
04:D29E   8   8   JSL $00D9AF       ; Integrate first.
04:D2A2   8   8   JSR $D549         ; Recompute distance after integration.
04:D2A5   8   8   BCS $04:D2CD      ; Results of at least twelve keep moving.
04:D2A7   8   8   INC $03           ; Mark attached.
04:D2A9   8   8   LDA #$53
04:D2AB   8   8   JSL $00851E
04:D2AF   8   8   REP #$30
04:D2B1  16  16   JSR $D50F         ; Recompute the joint offsets for snapping.
04:D2B4  16  16   LDX $0C           ; Read the original body pointer.
04:D2B6  16  16   LDA $0000
04:D2B9  16  16   CLC
04:D2BA  16  16   ADC $0005,X
04:D2BD  16  16   STA $05           ; Snap integer X.
04:D2BF  16  16   LDA $0002
04:D2C2  16  16   CLC
04:D2C3  16  16   ADC $0008,X
04:D2C6  16  16   STA $08           ; Snap Y.
04:D2C8  16  16   SEP #$30
04:D2CA   8   8   JMP $D4A6         ; Clear this role's bit through the shared helper.
```

### 04:D2CD

Return movement continues.

```asm
; Source    M   X   Instruction       Interpretation
04:D2CD   8   8   JMP $D330         ; Tick while outside the attachment threshold.
```

### 04:D2D0

Attached part waits for all returns.

```asm
; Source    M   X   Instruction       Interpretation
04:D2D0   8   8   LDA $1F53
04:D2D3   8   8   CMP #$F0
04:D2D5   8   8   BNE $04:D2DB      ; Require exact $F0, matching the owner check.
04:D2D7   8   8   LDA #$04
04:D2D9   8   8   STA $01           ; Queue outer state four.
04:D2DB   8   8   RTS
```

### 04:D2DC

Standby roles wait for the full recall byte.

```asm
; Source    M   X   Instruction       Interpretation
04:D2DC   8   8   LDA $1F53
04:D2DF   8   8   CMP #$FF
04:D2E1   8   8   BNE $04:D2E8      ; Native comparison requires exactly $FF. The managed Returning property accepts all values at least $F0.
04:D2E3   8   8   LDA #$08
04:D2E5   8   8   JMP $D364         ; Select the same return phase as an attacker.
```

### 04:D2E8

Remain in standby.

```asm
; Source    M   X   Instruction       Interpretation
04:D2E8   8   8   RTS               ; No position update.
```

### 04:D2E9

Retire projectile.

```asm
; Source    M   X   Instruction       Interpretation
04:D2E9   8   8   JML $00DB67       ; Tail-call slot release.
```

### 04:D2ED

Broken handling is independent of the shared return masks.

```asm
; Source    M   X   Instruction       Interpretation
04:D2ED   8   8   LDX $02
04:D2EF   8   8   JSR ($D2FD,X)     ; Two substate words select launch or fall.
04:D2F2   8   8   LDA $09CC
04:D2F5   8   8   LSR A             ; Sample the global low frame bit.
04:D2F6   8   8   BCC $04:D2FC      ; Even ticks skip submission.
04:D2F8   8   8   JML $00D859       ; Odd ticks run the camera check.
```

### 04:D2FC

Skip the broken submission.

```asm
; Source    M   X   Instruction       Interpretation
04:D2FC   8   8   RTL               ; Return directly.
```

### 04:D301

Broken launch.

```asm
; Source    M   X   Instruction       Interpretation
04:D301   8   8   LDA #$02
04:D303   8   8   STA $02           ; Select falling substate.
04:D305   8   8   REP #$20
04:D307  16   8   JSL $08CB42       ; Draw a value with the accumulator wide.
04:D30B  16   8   AND #$03FF        ; Keep the low ten bits.
04:D30E  16   8   CLC
04:D30F  16   8   ADC #$FE00        ; Add minus 512, giving -512 through 511 subpixels.
04:D312  16   8   STA $1A           ; Store horizontal kick.
04:D314  16   8   LDA #$0400
04:D317  16   8   STA $1C           ; Upward speed $0400.
04:D319  16   8   LDA #$0040
04:D31C  16   8   STA $1E           ; Gravity $40 and no horizontal acceleration.
04:D31E  16   8   SEP #$20
04:D320   8   8   RTS
```

### 04:D321

Broken continuation.

```asm
; Source    M   X   Instruction       Interpretation
04:D321   8   8   LDA $0E
04:D323   8   8   BNE $04:D329      ; A nonzero marker keeps falling.
04:D325   8   8   LDA #$04
04:D327   8   8   STA $01           ; Otherwise queue release.
04:D329   8   8   JSL $00D919       ; Integrate even on the last visit.
04:D32D   8   8   JMP $D330         ; Tick before the parity decision.
```

### 04:D330

Common sequence tick.

```asm
; Source    M   X   Instruction       Interpretation
04:D330   8   8   JSL $08C673       ; Many phase handlers tail-jump here and return to the normal interaction pair.
04:D334   8   8   RTS
```

### 04:D335

Cx4 projection interface.

```asm
; Source    M   X   Instruction       Interpretation
04:D335   8   8   REP #$20
04:D337  16   8   LDA $38
04:D339  16   8   STA $7F80         ; Pass a nine-bit angle.
04:D33C  16   8   LDA $3A
04:D33E  16   8   STA $7F83         ; Pass speed or orbit radius.
04:D341  16   8   SEP #$20
04:D343   8   8   STZ $7F82
04:D346   8   8   STZ $7F85         ; Clear both operand extension bytes.
04:D349   8   8   LDA #$02
04:D34B   8   8   LDY #$10          ; Select operation $10.
04:D34D   8   8   JSL $7E2683       ; Call the shared WRAM entry.
04:D351   8   8   REP #$20
04:D353  16   8   LDA $7F86
04:D356  16   8   STA $1A           ; Store the horizontal result.
04:D358  16   8   LDA $7F89
04:D35B  16   8   EOR #$FFFF
04:D35E  16   8   INC A
04:D35F  16   8   STA $1C           ; Negate the Y result for upward-positive velocity.
04:D361  16   8   SEP #$20          ; Restore M8.
04:D363   8   8   RTS
```

### 04:D364

Common phase change.

```asm
; Source    M   X   Instruction       Interpretation
04:D364   8   8   STA $02           ; Store the new even phase.
04:D366   8   8   STZ $03           ; Reset its local substate.
04:D368   8   8   RTS
```

### 04:D369

Heading interface.

```asm
; Source    M   X   Instruction       Interpretation
04:D369   8   8   JSR $D3AD         ; Prepare signed player-relative deltas.
04:D36C   8   8   LDA #$02
04:D36E   8   8   LDY #$1F          ; Select operation $1F.
04:D370   8   8   JSL $7E2683       ; The caller reads the heading from $7F86.
04:D374   8   8   RTS
```

### 04:D375

Distance to a surround target.

```asm
; Source    M   X   Instruction       Interpretation
04:D375   8   8   JSR $D3AD         ; Begin with signed deltas.
04:D378   8   8   REP #$20
04:D37A  16   8   LDA $7F80
04:D37D  16   8   BPL $04:D386
04:D37F  16   8   EOR #$FFFF
04:D382  16   8   INC A
04:D383  16   8   STA $7F80         ; Replace negative X with its magnitude.
04:D386  16   8   LDA $7F83
04:D389  16   8   BPL $04:D392
04:D38B  16   8   EOR #$FFFF
04:D38E  16   8   INC A
04:D38F  16   8   STA $7F83         ; Do the same for Y.
04:D392  16   8   SEP #$20
04:D394   8   8   STZ $7F82
04:D397   8   8   STZ $7F85
04:D39A   8   8   LDA #$02
04:D39C   8   8   LDY #$15          ; Select operation $15.
04:D39E   8   8   JSL $7E2683
04:D3A2   8   8   REP #$20
04:D3A4  16   8   LDA $7F80
04:D3A7  16   8   CMP #$000C        ; Compare the returned word to twelve.
04:D3AA  16   8   SEP #$20          ; Return M8 preserving carry.
04:D3AC   8   8   RTS
```

### 04:D3AD

Moving target for roles zero, one and two.

```asm
; Source    M   X   Instruction       Interpretation
04:D3AD   8   8   REP #$20
04:D3AF  16   8   LDA $0B
04:D3B1  16   8   AND #$00FF
04:D3B4  16   8   ASL A             ; Use twice the role.
04:D3B5  16   8   TAX
04:D3B6  16   8   LDA $E0AC,X       ; Read the X byte and sign-extend it.
04:D3B9  16   8   AND #$00FF
04:D3BC  16   8   BIT #$0080
04:D3BF  16   8   BEQ $04:D3C4
04:D3C1  16   8   ORA #$FF00
04:D3C4  16   8   CLC
04:D3C5  16   8   ADC $09DD         ; Add player X.
04:D3C8  16   8   SEC
04:D3C9  16   8   SBC $05
04:D3CB  16   8   STA $7F80         ; Store target minus part X.
04:D3CE  16   8   LDA $E0AD,X       ; Read and sign-extend the adjacent Y byte.
04:D3D1  16   8   AND #$00FF
04:D3D4  16   8   BIT #$0080
04:D3D7  16   8   BEQ $04:D3DC
04:D3D9  16   8   ORA #$FF00
04:D3DC  16   8   CLC
04:D3DD  16   8   ADC $09E0         ; Add player Y.
04:D3E0  16   8   SEC
04:D3E1  16   8   SBC $08
04:D3E3  16   8   STA $7F83         ; Store target minus part Y.
04:D3E6  16   8   SEP #$20
04:D3E8   8   8   STZ $7F82         ; Clear the high extension bytes passed to the shared service.
04:D3EB   8   8   STZ $7F85
04:D3EE   8   8   RTS
```

### 04:D3EF

Keep the part aligned to a moving player.

```asm
; Source    M   X   Instruction       Interpretation
04:D3EF   8   8   REP #$20
04:D3F1  16   8   LDA $09DD
04:D3F4  16   8   SEC
04:D3F5  16   8   SBC $09FA         ; Subtract previous X from current X.
04:D3F8  16   8   CLC
04:D3F9  16   8   ADC $05
04:D3FB  16   8   STA $05           ; Add that delta to integer part X.
04:D3FD  16   8   LDA $09E0
04:D400  16   8   SEC
04:D401  16   8   SBC $09FC         ; Compute the vertical player delta.
04:D404  16   8   CLC
04:D405  16   8   ADC $08
04:D407  16   8   STA $08           ; Apply it to integer Y.
04:D409  16   8   SEP #$20
04:D40B   8   8   RTS
```

### 04:D40C

Orbit placement and acceleration.

```asm
; Source    M   X   Instruction       Interpretation
04:D40C   8   8   JSR $D335         ; Project angle and radius.
04:D40F   8   8   REP #$21
04:D411  16   8   LDA $1B           ; Sign-extend the high byte of horizontal velocity.
04:D413  16   8   AND #$00FF
04:D416  16   8   BIT #$0080
04:D419  16   8   BEQ $04:D41E
04:D41B  16   8   ORA #$FF00
04:D41E  16   8   ADC $09DD
04:D421  16   8   STA $05           ; Place at player X plus this integer offset.
04:D423  16   8   LDA $1D           ; Sign-extend the high byte of vertical velocity.
04:D425  16   8   AND #$00FF
04:D428  16   8   BIT #$0080
04:D42B  16   8   BEQ $04:D430
04:D42D  16   8   ORA #$FF00
04:D430  16   8   EOR #$FFFF        ; Negate it before adding player Y.
04:D433  16   8   INC A
04:D434  16   8   CLC
04:D435  16   8   ADC $09E0
04:D438  16   8   STA $08           ; Store integer Y.
04:D43A  16   8   LDA $38
04:D43C  16   8   CLC
04:D43D  16   8   ADC $3C           ; Add the current angular step.
04:D43F  16   8   AND #$01FF        ; Wrap to 512 units.
04:D442  16   8   STA $38
04:D444  16   8   LDA $09CC
04:D447  16   8   BIT #$0003        ; Check the two lowest frame bits.
04:D44A  16   8   BNE $04:D457
04:D44C  16   8   INC $3C           ; Increase the step every fourth global tick.
04:D44E  16   8   LDA #$0010
04:D451  16   8   CMP $3C
04:D453  16   8   BCS $04:D457
04:D455  16   8   STA $3C           ; Cap at sixteen.
04:D457  16   8   SEP #$20
04:D459   8   8   RTS
```

### 04:D45A

Compute rush velocity from the fixed target.

```asm
; Source    M   X   Instruction       Interpretation
04:D45A   8   8   REP #$20
04:D45C  16   8   LDA $29
04:D45E  16   8   SEC
04:D45F  16   8   SBC $05
04:D461  16   8   STA $7F80         ; Difference to the saved X.
04:D464  16   8   LDA $2D
04:D466  16   8   SEC
04:D467  16   8   SBC $08
04:D469  16   8   STA $7F83         ; Difference to the saved Y.
04:D46C  16   8   LDA #$0400
04:D46F  16   8   STA $7F86         ; Magnitude $0400.
04:D472  16   8   SEP #$20
04:D474   8   8   STZ $7F82
04:D477   8   8   STZ $7F85
04:D47A   8   8   STZ $7F88
04:D47D   8   8   LDA #$02
04:D47F   8   8   LDY #$0D          ; Select operation $0D.
04:D481   8   8   JSL $7E2683
04:D485   8   8   REP #$20
04:D487  16   8   LDA $7F89
04:D48A  16   8   STA $1A           ; Store the horizontal output.
04:D48C  16   8   LDA $7F8C
04:D48F  16   8   EOR #$FFFF
04:D492  16   8   INC A
04:D493  16   8   STA $1C           ; Negate the vertical output.
04:D495  16   8   SEP #$20
04:D497   8   8   RTS
```

### 04:D498

Build departure mask from role.

```asm
; Source    M   X   Instruction       Interpretation
04:D498   8   8   LDX $0B
04:D49A   8   8   LDA #$01
04:D49C   8   8   DEX
04:D49D   8   8   BMI $04:D4A2      ; A role of zero uses bit zero without shifting.
04:D49F   8   8   ASL A             ; Shift once per remaining role.
04:D4A0   8   8   BRA $04:D49C      ; Repeat until negative.
```

### 04:D4A2

Record departure.

```asm
; Source    M   X   Instruction       Interpretation
04:D4A2   8   8   TSB $1F53         ; OR one role bit into $1F53.
04:D4A5   8   8   RTS
```

### 04:D4A6

Build the return mask.

```asm
; Source    M   X   Instruction       Interpretation
04:D4A6   8   8   LDX $0B
04:D4A8   8   8   LDA #$01
04:D4AA   8   8   DEX
04:D4AB   8   8   BMI $04:D4B0      ; Stop after as many shifts as the role number.
04:D4AD   8   8   ASL A             ; Shift a single bit.
04:D4AE   8   8   BRA $04:D4AA
```

### 04:D4B0

Record attachment.

```asm
; Source    M   X   Instruction       Interpretation
04:D4B0   8   8   TRB $1F53         ; Clear exactly the returned role bit. The upper nibble remains set.
04:D4B3   8   8   RTS
```

### 04:D4B4

Build the readiness mask.

```asm
; Source    M   X   Instruction       Interpretation
04:D4B4   8   8   LDX $0B
04:D4B6   8   8   LDA #$01
04:D4B8   8   8   DEX
04:D4B9   8   8   BMI $04:D4BE      ; The same shift loop selects this role.
04:D4BB   8   8   ASL A             ; Shift the bit.
04:D4BC   8   8   BRA $04:D4B8
```

### 04:D4BE

Record arrival.

```asm
; Source    M   X   Instruction       Interpretation
04:D4BE   8   8   TSB $1F54         ; OR into the separate $1F54 byte.
04:D4C1   8   8   RTS
```

### 04:D4C2

Return vector from the present owner position and mirrored offset.

```asm
; Source    M   X   Instruction       Interpretation
04:D4C2   8   8   REP #$30
04:D4C4  16  16   JSR $D50F         ; Compute the offsets with M16 and X16.
04:D4C7  16  16   LDX $0C           ; Load the parent slot, with no new ID test here.
04:D4C9  16  16   LDA $0005,X
04:D4CC  16  16   CLC
04:D4CD  16  16   ADC $0000
04:D4D0  16  16   SEC
04:D4D1  16  16   SBC $05
04:D4D3  16  16   STA $7F80         ; Horizontal difference.
04:D4D6  16  16   LDA $0008,X
04:D4D9  16  16   CLC
04:D4DA  16  16   ADC $0002
04:D4DD  16  16   SEC
04:D4DE  16  16   SBC $08
04:D4E0  16  16   STA $7F83         ; Vertical difference.
04:D4E3  16  16   LDA #$0400
04:D4E6  16  16   STA $7F86         ; Magnitude $0400.
04:D4E9  16  16   SEP #$30
04:D4EB   8   8   STZ $7F82
04:D4EE   8   8   STZ $7F85
04:D4F1   8   8   STZ $7F88
04:D4F4   8   8   LDA #$02
04:D4F6   8   8   LDY #$0D          ; Select operation $0D.
04:D4F8   8   8   JSL $7E2683
04:D4FC   8   8   REP #$20
04:D4FE  16   8   LDA $7F89
04:D501  16   8   STA $1A           ; Save horizontal speed.
04:D503  16   8   LDA $7F8C
04:D506  16   8   EOR #$FFFF
04:D509  16   8   INC A
04:D50A  16   8   STA $1C           ; Negate the vertical result.
04:D50C  16   8   SEP #$20
04:D50E   8   8   RTS
```

### 04:D50F

Signed joint offsets. Lookup also occurs with X16 on the return path. Indexing is identical for roles zero to three.

```asm
; Source    M   X   Instruction       Interpretation
04:D50F  16   8   LDA $0B
04:D511  16   8   AND #$00FF
04:D514  16   8   ASL A             ; Double the role.
04:D515  16   8   TAX
04:D516  16   8   LDA $E086,X       ; Read the first byte of the pair.
04:D519  16   8   AND #$00FF
04:D51C  16   8   BIT #$0080
04:D51F  16   8   BEQ $04:D524
04:D521  16   8   ORA #$FF00        ; Sign-extend negative values.
04:D524  16   8   BIT $10           ; The 16-bit BIT reads orientation from the high byte at +$11.
04:D526  16   8   BVC $04:D52C      ; Negate X only for bit six set.
04:D528  16   8   EOR #$FFFF
04:D52B  16   8   INC A
04:D52C  16   8   STA $0000         ; Store X in absolute scratch.
04:D52F  16   8   LDA $E087,X       ; Read the Y byte.
04:D532  16   8   AND #$00FF
04:D535  16   8   BIT #$0080
04:D538  16   8   BEQ $04:D53D
04:D53A  16   8   ORA #$FF00        ; Sign-extend it.
04:D53D  16   8   BIT $10
04:D53F  16   8   BPL $04:D545      ; Bit seven determines whether to negate Y.
04:D541  16   8   EOR #$FFFF
04:D544  16   8   INC A
04:D545  16   8   STA $0002         ; Store Y in the other scratch word.
04:D548  16   8   RTS
```

### 04:D549

Re-evaluate attachment distance after integration.

```asm
; Source    M   X   Instruction       Interpretation
04:D549   8   8   REP #$30
04:D54B  16  16   JSR $D50F         ; Recompute offsets.
04:D54E  16  16   LDX $0C           ; Use the owner pointer again.
04:D550  16  16   LDA $0005,X
04:D553  16  16   CLC
04:D554  16  16   ADC $0000
04:D557  16  16   SEC
04:D558  16  16   SBC $05
04:D55A  16  16   BPL $04:D560
04:D55C  16  16   EOR #$FFFF
04:D55F  16  16   INC A
04:D560  16  16   STA $7F80         ; Store absolute horizontal distance.
04:D563  16  16   LDA $0008,X
04:D566  16  16   CLC
04:D567  16  16   ADC $0002
04:D56A  16  16   SEC
04:D56B  16  16   SBC $08
04:D56D  16  16   BPL $04:D573
04:D56F  16  16   EOR #$FFFF
04:D572  16  16   INC A
04:D573  16  16   STA $7F83         ; Store absolute vertical distance.
04:D576  16  16   SEP #$30
04:D578   8   8   STZ $7F82
04:D57B   8   8   STZ $7F85
04:D57E   8   8   LDA #$02
04:D580   8   8   LDY #$15          ; Select operation $15.
04:D582   8   8   JSL $7E2683
04:D586   8   8   REP #$20
04:D588  16   8   LDA $7F80
04:D58B  16   8   CMP #$000C        ; Carry set means the returned distance is at least twelve.
04:D58E  16   8   SEP #$20          ; Normalize M8 without losing the comparison.
04:D590   8   8   RTS
```

### 04:AD06

An accepted tail-breaking hit can interrupt the volley.

```asm
; Source    M   X   Instruction       Interpretation
04:AD06   8   8   LDA $1F55
04:AD09   8   8   BNE $04:AD33      ; Already broken bypasses this branch.
04:AD0B   8   8   LDA $1F2F
04:AD0E   8   8   CMP #$1B
04:AD10   8   8   BEQ $04:AD16      ; IDs $1B and $20 take the special response.
04:AD12   8   8   CMP #$20
04:AD14   8   8   BNE $04:AD33
04:AD16   8   8   STZ $1FAC
04:AD19   8   8   LDA #$0E
04:AD1B   8   8   JSR $B38F
04:AD1E   8   8   LDA #$78
04:AD20   8   8   STA $35           ; Seed the longer response timer.
04:AD22   8   8   LDA $36
04:AD24   8   8   LSR A
04:AD25   8   8   BCC $04:AD2A
04:AD27   8   8   JSR $B70B
04:AD2A   8   8   BIT $36
04:AD2C   8   8   BVC $04:AD45      ; Without body bit six, skip this immediate signal.
04:AD2E   8   8   INC $1F55         ; During a volley, increment $1F55 to divert active parts.
04:AD31   8   8   BRA $04:AD45
```

### 04:AFBC

Break response outside an already hidden volley.

```asm
; Source    M   X   Instruction       Interpretation
04:AFBC   8   8   LDA $35
04:AFBE   8   8   BNE $04:AFD3      ; Wait for the timer.
04:AFC0   8   8   BIT $36
04:AFC2   8   8   BVS $04:AFCE      ; A previously set bit six skips the debris request.
04:AFC4   8   8   INC $1F55         ; Set the global break signal.
04:AFC7   8   8   LDA #$40
04:AFC9   8   8   TSB $36
04:AFCB   8   8   JSR $B4B1         ; Use the independent short-effect factory here.
04:AFCE   8   8   LDA #$04
04:AFD0   8   8   JMP $B38F
```

### 04:AFD3

Break timer wait.

```asm
; Source    M   X   Instruction       Interpretation
04:AFD3   8   8   RTS               ; Return unchanged.
```

### 04:B4B1

Distinguish independent debris from the broken-projectile branch.

```asm
; Source    M   X   Instruction       Interpretation
04:B4B1   8   8   REP #$10
04:B4B3   8  16   LDY #$0003
04:B4B6   8  16   JSL $00DA97       ; Request a short record, unlike $04:B457.
04:B4BA   8  16   BNE $04:B4D8      ; Failure ends the attempts.
04:B4BC   8  16   INC $0000,X
04:B4BF   8  16   LDA #$2B
04:B4C1   8  16   STA $000A,X       ; This ID is effect $2B, distinct from projectile $16.
04:B4C4   8  16   LDA $CED2,Y       ; Select the parameter using Y.
04:B4C7   8  16   STA $000B,X
04:B4CA   8  16   JSR $B47E
04:B4CD   8  16   REP #$20
04:B4CF  16  16   JSL $08E2D4
04:B4D3  16  16   SEP #$20
04:B4D5   8  16   DEY
04:B4D6   8  16   BPL $04:B4B6      ; Descend through four attempts.
04:B4D8   8  16   SEP #$10
04:B4DA   8   8   RTS
```

### 00:D859

Previous visibility is produced by this camera check.

```asm
; Source    M   X   Instruction       Interpretation
00:D859   8   8   REP #$20
00:D85B  16   8   SEC
00:D85C  16   8   LDA $05
00:D85E  16   8   SBC $1E5D
00:D861  16   8   CLC
00:D862  16   8   ADC #$0020
00:D865  16   8   CMP #$0140
00:D868  16   8   BCS $00:D879      ; The X interval is [-32,288) relative to camera left.
00:D86A  16   8   SEC
00:D86B  16   8   LDA $08
00:D86D  16   8   SBC $1E60
00:D870  16   8   CLC
00:D871  16   8   ADC #$0010
00:D874  16   8   CMP #$0100
00:D877  16   8   BCC $00:D87E      ; Y is in [-16,240) relative to camera top.
00:D879  16   8   SEP #$20
00:D87B   8   8   STZ $0E           ; Rejection clears +$0E.
00:D87D   8   8   RTL
```

### 00:D87E

Accepted submission marker.

```asm
; Source    M   X   Instruction       Interpretation
00:D87E  16   8   SEP #$20
00:D880   8   8   LDA #$81
00:D882   8   8   STA $0E           ; Store $81. The normal projectile walker clears only its high bit on the following pass.
```

### 00:DB67

Projectile slot release.

```asm
; Source    M   X   Instruction       Interpretation
00:DB67   8   8   REP #$20
00:DB69  16   8   STZ $00           ; Clear activity and state.
00:DB6B  16   8   STZ $02           ; Clear phase and substate.
00:DB6D  16   8   STZ $0E           ; Clear both marker and sequence status.
00:DB6F  16   8   STZ $2C           ; Clear +$2C and +$2D. This release does not reset the two position fractions.
00:DB71  16   8   SEP #$20
00:DB73   8   8   RTL
```

## Sources

- `docs/bosses/encounters/X2-MagnaCentipede.md`
- `docs/bosses/review/magna-centipede/README.md`
- `docs/bosses/review/magna-centipede/Tail.md`
- `XSharp.Bosses.X2/Controllers/MagnaCentipedeTailControl.cs`
- `XSharp.Bosses.X2/MagnaCentipedeTail.cs`
- `XSharp.Bosses.X2/MagnaCentipede.cs`
- `XSharp.Tests/X2MagnaCentipedeTailTests.cs`
- `EnemyExtractor/RomImage.cs`

## Open questions

- The one-pixel difference follows from the flags in this revision and the managed expression. A trace at $04:D139 before any projection would test it directly. No managed code or tests were changed.
- Exact Cx4 result rounding, encounter timing, pointer reuse and the reachability of slot exhaustion were not measured. The command calls and their operand and result locations are visible. The RAM service implementation is outside this listing.
- The managed volley deliberately compensates for missing roles. No such mask substitution appears in this producer or these waits. A full pool can leave stale global bytes when no child initializes, so a permanent stall on every failed allocation cannot be inferred.
