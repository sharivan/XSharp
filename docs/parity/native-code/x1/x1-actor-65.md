# X1 — Sigma encounter and handoffs in stage $0C

X1 USA 1.0 has one type 3 $65 record in stage $0C, at $85:A576 in block $04 of the stream $85:A56D (pointer $85:82DA). It is index 1 in the stage type 3 list, parameter zero, upper X flags zero, (128,176). The catalog and BaseEngine map it to Sigma. The same direct page orchestrates a paired introduction with $26, two combat phases separated by three $43 effect handshakes and two $6B actors, then sets fortress progress to four. The two health fills both reach 32. JediSigma.cs has a deterministic opening approach but a fixed trigger delay, simpler attack selection and empty firing and wall handlers. Reproducing timing requires the external handshakes. The $88:CA36 call at file $044A36 starts conversion on the same visit that the shared defeat step advances to $14. The second form can still take damage while waiting for a missing hand. A separate scan of the final fall needs the entrance map changes to reproduce the two landings.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$00 | 1 | Nonzero means occupied. Negative permits reduced dispatch. | `80:D508`, `80:D529`, `88:CD4D` |
| Actor direct page | +$01 | 1 | Even lifecycle offset zero to $12. Combat uses $0A and $10. | `88:C3B2`, `88:C6A0`, `88:C6F5`, `88:CB8E`, `88:CBEE` |
| Actor direct page | +$02 | 1 | Even phase-local action. Eight first and four second combat choices. | `88:C3F7`, `88:C48B`, `88:C58C`, `88:C6C6`, `88:CAD1`, `88:CBCC`, `88:CD30` |
| Actor direct page | +$03 | 1 | Nested movement offset, one-time latch in attacks, or shared defeat state. | `88:C74D`, `88:C853`, `88:C91F`, `88:CA48` |
| Actor direct page | +$05 | 2 | Integer pixel X above fractional byte +$04. | `80:D548`, `88:C469`, `88:C77B`, `88:CA7D` |
| Actor direct page | +$08 | 2 | Integer pixel Y above fractional +$07, can be negative. | `80:D54C`, `88:C464`, `88:C4EC`, `88:C532`, `88:CA82` |
| Actor direct page | +$0A | 1 | Type 3 local selector $65. | `80:D556` |
| Actor direct page | +$0C | 2 | Pointer to $3E effect. Child +$0C receives D in return. | `88:C459`, `88:C45E`, `88:C643` |
| Actor direct page | +$0E | 1 | Activity. Bit 7 cleared on entry. $8280B4 writes zero or $81 from camera bounds. | `80:D554`, `88:C6BC` |
| Actor direct page | +$0F | 1 | Animation marker. Zero often holds, positive can fire and negative ends sequence. | `88:C651`, `88:C79A`, `88:C865`, `88:C87C` |
| Actor direct page | +$11 | 1 | Facing bit 6. Restore bits 1 through 3 on combat entry and remove periodically during hit interval. | `88:C6AE`, `88:C6C2`, `88:C72F`, `88:C75C`, `88:C96D` |
| Actor direct page | +$12 | 1 | Finish selector changes from four to six to eight. | `88:C473`, `88:CA76`, `88:CAEF` |
| Actor direct page | +$1A | 2 | Signed horizontal 8.8 velocity, pixels per movement call. | `88:C76A`, `88:C771`, `88:C809`, `88:C965`, `88:C9DC` |
| Actor direct page | +$1C | 2 | Signed 8.8 vertical velocity subtracted from Y. | `88:C4C0`, `88:C549`, `88:C84A`, `88:C9A3`, `88:CDF1` |
| Actor direct page | +$1E | 1 | Unsigned gravity in 1/256 pixel per visit squared. | `88:CDC6`, `88:CDDA` |
| Actor direct page | +$20 | 2 | Initially $26 slot pointer. Later a data-bank-relative collision box pointer. | `88:C4B4`, `88:C52A`, `88:C6E0`, `88:C7B4`, `88:C7CA`, `88:CBD6`, `88:CC2D` |
| Actor direct page | +$22 | 4 | Previous integer X and Y words. | `80:D54A`, `80:D54E` |
| Actor direct page | +$26 | 1 | Set to ten before each fight. Exact downstream interpretation remains open. | `88:C6B6`, `88:CBB9` |
| Actor direct page | +$27 | 1 | Health low seven bits. Each refill sets bit 7, cleared in $849B43. | `88:C3F4`, `88:C678`, `88:C688`, `88:CB29`, `88:CB75`, `88:CB85` |
| Actor direct page | +$28 | 1 | Primary receiver index, also zero for guard probe. | `88:C6D3`, `88:C910`, `88:CBE2` |
| Actor direct page | +$2B | 1 | Terrain result, mask three for sides and bit two for floor. | `88:C7BC`, `88:C839`, `88:CA04`, `88:CDE2` |
| Actor direct page | +$2F | 1 | Airborne latch $FF until landing. | `88:C821`, `88:CA08`, `88:CDCA` |
| Actor direct page | +$30 | 1 | Collision gate cleared before action, raised after first combat contact. | `88:C6C4`, `88:C737`, `88:CBCA` |
| Actor direct page | +$33 | 1 | Unsigned countdown, usually decremented before zero check. Volley reload precedes spawn. | `88:C40F`, `88:C447`, `88:C488`, `88:C787`, `88:C7AB`, `88:CCA9`, `88:CCEF` |
| Actor direct page | +$34 | 1 | Saved +$11 mask $0E. | `88:C6B2`, `88:C6C0`, `88:CBB5` |
| Actor direct page | +$35 | 2 | Y copy on entrance. Low byte later holds 60-count hit timer. | `88:C4BB`, `88:C5C8`, `88:C71A`, `88:C6D7` |
| Actor direct page | +$36 | 1 | First combat box displacement zero, four or eight from $D787. | `88:C6D7`, `88:C78F`, `88:C7A4`, `88:C8AD` |
| Actor direct page | +$37 | 1 | Descent length twelve through one. | `88:C4C6`, `88:C4D3`, `88:C4DA`, `88:C5D3` |
| Actor direct page | +$38 | 1 | Remaining steps, then shot index consumed on success until signed underflow. | `88:C4C8`, `88:C522`, `88:CC72`, `88:CC82`, `88:CCD5`, `88:CD1C` |
| Actor direct page | +$39 | 1 | Periodic 240-count timer. | `88:CDA9`, `88:CEB4`, `88:CEBA` |
| Actor direct page | +$3D | 1 | Position bucket, then conversion latch, then volley facing bit. | `88:CF1A`, `88:CF26`, `88:C712`, `88:CA52`, `88:CA97`, `88:CC63` |
| Low WRAM | $0B9C | 1 | Clock bit zero gates fills and terminal ramp. | `88:C667`, `88:CB64`, `88:CE8B` |
| Low WRAM | $0BAD | 2 | Player integer X. | `88:C777`, `88:CEF8`, `88:CF09` |
| Low WRAM | $0BB0 | 2 | Player integer Y. | `88:C3CD`, `88:C994`, `88:CF21` |
| Low WRAM | $0BCF | 1 | Player health gate in first fight. | `88:C6E4` |
| Low WRAM | $1E50 | 2 | Camera Y must reach zero. | `88:C406` |
| Low WRAM | $1F0E | 2 | Published encounter direct page for both fills. | `88:C63A`, `88:CB1B` |
| Low WRAM | $1F2C | 1 | Negative blocks progress following requests $12, $13 and $1E. | `88:C53B`, `88:C62C`, `88:CE62` |
| Low WRAM | $1F3F | 1 | One requests progress from linked actors or effects. Zero releases waits. Negative ends pair. | `88:C565`, `88:C570`, `82:D0DF`, `88:CAF9`, `88:D004`, `88:D048`, `88:D017`, `88:CBF6`, `88:E822` |
| Low WRAM | $1F40 | 2 | Independent request bytes for $6B subtypes zero and $80. Wait reads both. | `88:CC55`, `88:CC8E`, `88:E5C2`, `88:E5D0`, `88:E70A`, `88:E710` |
| Low WRAM | $1F42 | 1 | First volley delay mirrored as 30 or 60. | `88:CC78`, `88:CC88`, `88:CBFF` |
| Low WRAM | $1F43 | 1 | Raised when second fight starts and cleared at defeat. | `88:CBAE`, `88:CC02` |
| Low WRAM | $1F49 | 1 | Initial trigger latch released by camera condition. | `88:C3F1`, `88:C415` |
| Low WRAM | $1F7B | 1 | Fortress progression set to four after closing request. | `88:CE6D` |
| Data bank $86 | $D7A9 | 12 | Four rows of three one-byte weights, each totaling sixteen. Loop subtracts last two in reverse order. | `88:CF30`, `88:CF3A` |
| Stage $0C foreground | $7E:21AC | 8 | Four map words at X=96 through 159, Y=208 through 223. Selectors zero and one update the outer pair and inner pair respectively. | `88:C41F`, `88:C432` |
| Shared task list | $0040 | 4 | Status word and local target. The conversion tests only the first status byte. | `88:CA5D`, `88:CA61` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F9BD` | `C0 FB` | `80` | `80:FBC0` | `80:D55A` | Twice ID $65 indexes this local word. |
| `80:FBC1` | `B2 C3 88` | encoded | `88:C3B2` | `80:FBC0` | Long operand of the $65 bridge. |
| `80:F93F` | `85 FA` | `80` | `80:FA85` | `80:D55A` | Twice ID $26 indexes this local word. |
| `80:FA86` | `33 C8 82` | encoded | `82:C833` | `80:FA85` | Long operand of the $26 bridge. |
| `80:F9C9` | `DE FB` | `80` | `80:FBDE` | `80:D55A` | Twice ID $6B indexes this local word. |
| `80:FBDF` | `3F E5 88` | encoded | `88:E53F` | `80:FBDE` | Long operand of the $6B bridge. |
| `80:F455` | `9A F5` | `80` | `80:F59A` | `80:D36F` | Twice ID $43 indexes this local word. |
| `80:F59B` | `4A CF 88` | encoded | `88:CF4A` | `80:F59A` | Long operand of the $43 bridge. |
| `82:C83A` | `8B C8` | `82` | `82:C88B` | `82:C835` | Bank-relative word for $26 entrance. |
| `82:C894` | `9A C8` | `82` | `82:C89A` | `82:C88D` | Bank-relative word for $26 signal wait. |
| `82:C83E` | `36 D0` | `82` | `82:D036` | `82:C835` | Bank-relative word for $26 closing phase. |
| `82:D045` | `6D D0` | `82` | `82:D06D` | `82:D038` | Bank-relative word for $26 release. |
| `88:C3B7` | `CB C3` | `88` | `88:C3CB` | `88:C3B4` | Offset $00 selects height gate. |
| `88:C3B9` | `F7 C3` | `88` | `88:C3F7` | `88:C3B4` | Offset $02 selects camera and effect setup. |
| `88:C3BB` | `8B C4` | `88` | `88:C48B` | `88:C3B4` | Offset $04 selects paired entrance. |
| `88:C3BD` | `70 C5` | `88` | `88:C570` | `88:C3B4` | Offset $06 selects $26 completion wait. |
| `88:C3BF` | `8C C5` | `88` | `88:C58C` | `88:C3B4` | Offset $08 selects solo entrance and refill. |
| `88:C3C1` | `C0 C6` | `88` | `88:C6C0` | `88:C3B4` | Offset $0A selects first combat. |
| `88:C3C3` | `36 CA` | `88` | `88:CA36` | `88:C3B4` | Offset $0C selects conversion. |
| `88:C3C5` | `D1 CA` | `88` | `88:CAD1` | `88:C3B4` | Offset $0E selects second formation. |
| `88:C3C7` | `C6 CB` | `88` | `88:CBC6` | `88:C3B4` | Offset $10 selects second combat. |
| `88:C3C9` | `30 CD` | `88` | `88:CD30` | `88:C3B4` | Offset $12 selects final sequence. |
| `88:C3FC` | `04 C4` | `88` | `88:C404` | `88:C3F9` | Offset $00 selects camera check. |
| `88:C3FE` | `19 C4` | `88` | `88:C419` | `88:C3F9` | Offset $02 selects first delay. |
| `88:C400` | `2C C4` | `88` | `88:C42C` | `88:C3F9` | Offset $04 selects second delay. |
| `88:C402` | `47 C4` | `88` | `88:C447` | `88:C3F9` | Offset $06 selects effect allocation. |
| `88:C490` | `98 C4` | `88` | `88:C498` | `88:C48D` | Offset $00 selects $26 creation. |
| `88:C492` | `CF C4` | `88` | `88:C4CF` | `88:C48D` | Offset $02 selects paired descent. |
| `88:C494` | `3B C5` | `88` | `88:C53B` | `88:C48D` | Offset $04 selects request wait. |
| `88:C496` | `55 C5` | `88` | `88:C555` | `88:C48D` | Offset $06 selects root departure. |
| `88:C591` | `9F C5` | `88` | `88:C59F` | `88:C58E` | Offset $00 selects 120-count delay. |
| `88:C593` | `B9 C5` | `88` | `88:C5B9` | `88:C58E` | Offset $02 selects 20-count delay. |
| `88:C595` | `D8 C5` | `88` | `88:C5D8` | `88:C58E` | Offset $04 selects solo descent. |
| `88:C597` | `2C C6` | `88` | `88:C62C` | `88:C58E` | Offset $06 selects owner publication. |
| `88:C599` | `4D C6` | `88` | `88:C64D` | `88:C58E` | Offset $08 selects marker wait. |
| `88:C59B` | `67 C6` | `88` | `88:C667` | `88:C58E` | Offset $0A selects first refill. |
| `88:C59D` | `8E C6` | `88` | `88:C68E` | `88:C58E` | Offset $0C selects combat delay. |
| `88:C73D` | `4D C7` | `88` | `88:C74D` | `88:C6C8` | Offset $00 selects horizontal approach. |
| `88:C73F` | `E0 C7` | `88` | `88:C7E0` | `88:C6C8` | Offset $02 selects diagonal launch. |
| `88:C741` | `4F C8` | `88` | `88:C84F` | `88:C6C8` | Offset $04 selects $2D attack. |
| `88:C743` | `9F C8` | `88` | `88:C89F` | `88:C6C8` | Offset $06 selects $2C attack. |
| `88:C745` | `EA C8` | `88` | `88:C8EA` | `88:C6C8` | Offset $08 selects guard. |
| `88:C747` | `1F C9` | `88` | `88:C91F` | `88:C6C8` | Offset $0A selects rising passes. |
| `88:C749` | `AE C9` | `88` | `88:C9AE` | `88:C6C8` | Offset $0C selects descending passes. |
| `88:C74B` | `14 CA` | `88` | `88:CA14` | `88:C6C8` | Offset $0E selects short wait. |
| `88:C752` | `58 C7` | `88` | `88:C758` | `88:C74F` | Offset $00 selects speed setup. |
| `88:C754` | `96 C7` | `88` | `88:C796` | `88:C74F` | Offset $02 selects marker wait. |
| `88:C756` | `A7 C7` | `88` | `88:C7A7` | `88:C74F` | Offset $04 selects horizontal approach. |
| `88:C7E5` | `EB C7` | `88` | `88:C7EB` | `88:C7E2` | Offset $00 selects diagonal launch. |
| `88:C7E7` | `13 C8` | `88` | `88:C813` | `88:C7E2` | Offset $02 selects launch marker. |
| `88:C7E9` | `28 C8` | `88` | `88:C828` | `88:C7E2` | Offset $04 selects side check. |
| `88:C924` | `2A C9` | `88` | `88:C92A` | `88:C921` | Offset $00 selects initial pose. |
| `88:C926` | `39 C9` | `88` | `88:C939` | `88:C921` | Offset $02 selects acceleration. |
| `88:C928` | `70 C9` | `88` | `88:C970` | `88:C921` | Offset $04 selects rising pass. |
| `88:C9B3` | `B9 C9` | `88` | `88:C9B9` | `88:C9B0` | Offset $00 selects descending pose. |
| `88:C9B5` | `C8 C9` | `88` | `88:C9C8` | `88:C9B0` | Offset $02 selects reversal. |
| `88:C9B7` | `F1 C9` | `88` | `88:C9F1` | `88:C9B0` | Offset $04 selects landing check. |
| `88:CADA` | `E6 CA` | `88` | `88:CAE6` | `88:CAD3` | Offset $00 selects setup latch. |
| `88:CADC` | `FD CA` | `88` | `88:CAFD` | `88:CAD3` | Offset $02 selects $43 negative subtype. |
| `88:CADE` | `2E CB` | `88` | `88:CB2E` | `88:CAD3` | Offset $04 selects $43 positive subtype. |
| `88:CAE0` | `5A CB` | `88` | `88:CB5A` | `88:CAD3` | Offset $06 selects last acknowledgment. |
| `88:CAE2` | `64 CB` | `88` | `88:CB64` | `88:CAD3` | Offset $08 selects second refill. |
| `88:CAE4` | `88 CB` | `88` | `88:CB88` | `88:CAD3` | Offset $0A selects second combat delay. |
| `88:CC39` | `41 CC` | `88` | `88:CC41` | `88:CBCE` | Offset $00 selects next attack. |
| `88:CC3B` | `8C CC` | `88` | `88:CC8C` | `88:CBCE` | Offset $02 selects paired wait. |
| `88:CC3D` | `A3 CC` | `88` | `88:CCA3` | `88:CBCE` | Offset $04 selects $31 volley. |
| `88:CC3F` | `E9 CC` | `88` | `88:CCE9` | `88:CBCE` | Offset $06 selects $32 volley. |
| `88:CD35` | `47 CD` | `88` | `88:CD47` | `88:CD32` | Offset $00 selects lock. |
| `88:CD37` | `7E CD` | `88` | `88:CD7E` | `88:CD32` | Offset $02 selects first delay. |
| `88:CD39` | `B3 CD` | `88` | `88:CDB3` | `88:CD32` | Offset $04 selects second delay. |
| `88:CD3B` | `DA CD` | `88` | `88:CDDA` | `88:CD32` | Offset $06 selects first landing. |
| `88:CD3D` | `FF CD` | `88` | `88:CDFF` | `88:CD32` | Offset $08 selects second landing. |
| `88:CD3F` | `1F CE` | `88` | `88:CE1F` | `88:CD32` | Offset $0A selects pause. |
| `88:CD41` | `37 CE` | `88` | `88:CE37` | `88:CD32` | Offset $0C selects final request. |
| `88:CD43` | `62 CE` | `88` | `88:CE62` | `88:CD32` | Offset $0E selects progress write. |
| `88:CD45` | `8B CE` | `88` | `88:CE8B` | `88:CD32` | Offset $10 selects terminal ramp. |
| `88:CF4F` | `5F CF` | `88` | `88:CF5F` | `88:CF4C` | Offset $00 selects effect subtype setup. |
| `88:CF51` | `E7 CF` | `88` | `88:CFE7` | `88:CF4C` | Offset $02 selects initial wait. |
| `88:CF53` | `F8 CF` | `88` | `88:CFF8` | `88:CF4C` | Offset $04 selects first acknowledgment. |
| `88:CF55` | `0B D0` | `88` | `88:D00B` | `88:CF4C` | Offset $06 selects third acknowledgment. |
| `88:CF57` | `1E D0` | `88` | `88:D01E` | `88:CF4C` | Offset $08 selects second acknowledgment. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Establish the regular actor context.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Use D for the current slot and enter M8 X8.
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F
80:D50C   8   8   JSR $D546
80:D50F   8   8   REP #$21
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance $40 until $1228 exclusive.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D51D

The reduced actor pass selected at $80:D267 when $1F15 is nonzero.

```asm
; Source    M   X   Instruction       Interpretation
80:D51D   8   8   REP #$20
80:D51F  16   8   LDA #$0E68
80:D522  16   8   TCD
80:D523  16   8   SEP #$30
80:D525   8   8   LDA $00
80:D527   8   8   BEQ $80:D538
80:D529   8   8   BPL $80:D530      ; Only negative slots dispatch here.
80:D52B   8   8   JSR $D550         ; Skip the coordinate save.
80:D52E   8   8   BRA $80:D538
```

### 80:D546

Prepare the regular actor and index the type 3 word table.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save integer X and then Y.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear activity bit 7.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the ID byte to $CA.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)
```

### 80:FBC0

Call the stage $0C encounter.

```asm
; Source    M   X   Instruction       Interpretation
80:FBC0   8   8   JSL $88C3B2       ; The actor direct page survives the long call.
80:FBC4   8   8   RTS               ; Return to the actor loop.
```

### 88:C3B2

Dispatch the encounter lifecycle.

```asm
; Source    M   X   Instruction       Interpretation
88:C3B2   8   8   LDX $01
88:C3B4   8   8   JMP ($C3B7,X)     ; Ten local word targets use the even +$01 offset directly.
```

### 88:C3CB

Wait for player Y below 192.

```asm
; Source    M   X   Instruction       Interpretation
88:C3CB   8   8   REP #$20
88:C3CD  16   8   LDA $0BB0
88:C3D0  16   8   CMP #$00C0
88:C3D3  16   8   SEP #$20
88:C3D5   8   8   BCS $88:C3F4      ; Unsigned Y of at least 192 skips the trigger.
88:C3D7   8   8   LDA #$02
88:C3D9   8   8   STA $01
88:C3DB   8   8   JSL $849F85       ; Save player state and enter $18 unless already locked.
88:C3DF   8   8   REP #$20
88:C3E1  16   8   STZ $1E6E         ; Clear words at $1E6E and $1E68.
88:C3E4  16   8   STZ $1E68
88:C3E7  16   8   SEP #$20
88:C3E9   8   8   LDA #$F6
88:C3EB   8   8   LDY #$03
88:C3ED   8   8   JSL $80887F
88:C3F1   8   8   INC $1F49         ; Raise $1F49.
88:C3F4   8   8   STZ $27           ; Clear health on both paths.
88:C3F6   8   8   RTL
```

### 88:C3F7

Select preparation step.

```asm
; Source    M   X   Instruction       Interpretation
88:C3F7   8   8   LDX $02
88:C3F9   8   8   JMP ($C3FC,X)     ; Four local words follow.
```

### 88:C404

Wait for camera Y zero.

```asm
; Source    M   X   Instruction       Interpretation
88:C404   8   8   REP #$20
88:C406  16   8   LDA $1E50
88:C409  16   8   SEP #$20
88:C40B   8   8   BNE $88:C418      ; Test the full word.
88:C40D   8   8   LDA #$1E
88:C40F   8   8   STA $33           ; Arm 30 visits.
88:C411   8   8   LDA #$02
88:C413   8   8   STA $02
88:C415   8   8   STZ $1F49         ; Release the trigger latch.
88:C418   8   8   RTL
```

### 88:C419

Issue the first request after 30 decrements.

```asm
; Source    M   X   Instruction       Interpretation
88:C419   8   8   DEC $33
88:C41B   8   8   BNE $88:C42B
88:C41D   8   8   LDA #$00
88:C41F   8   8   JSL $848000       ; Pass zero to $848000. Thirty visits after the camera gate, the center floor row at $7E:21AC becomes $22,0,0,$25.
88:C423   8   8   LDA #$10
88:C425   8   8   STA $33           ; Arm sixteen.
88:C427   8   8   LDA #$04
88:C429   8   8   STA $02
88:C42B   8   8   RTL
```

### 88:C42C

Issue the second request.

```asm
; Source    M   X   Instruction       Interpretation
88:C42C   8   8   DEC $33
88:C42E   8   8   BNE $88:C446
88:C430   8   8   LDA #$01
88:C432   8   8   JSL $848000       ; Pass one. Sixteen visits later install $23 and $24 in the intervening cells. This closes the shaft at Y=208.
88:C436   8   8   LDA #$3C
88:C438   8   8   STA $33           ; Arm sixty.
88:C43A   8   8   LDA #$06
88:C43C   8   8   STA $02
88:C43E   8   8   JSL $849FAD
88:C442   8   8   JSL $84A041       ; After restoring saved state force player state $3A.
88:C446   8   8   RTL
```

### 88:C447

Count down and request an effect.

```asm
; Source    M   X   Instruction       Interpretation
88:C447   8   8   DEC $33
88:C449   8   8   BNE $88:C487
88:C44B   8   8   JSL $8282D3       ; $8282D3 scans $20-byte slots in [$1928,$1D08), returning X16 with Z set on success.
```

### 88:C44F

Create effect $3E and establish reciprocal links.

```asm
; Source    M   X   Instruction       Interpretation
88:C44F   8  16   BNE $88:C488      ; A full pool takes the retry path.
88:C451   8  16   INC $0000,X
88:C454   8  16   LDA #$3E
88:C456   8  16   STA $000A,X
88:C459   8  16   STX $0C           ; Save the child slot.
88:C45B   8  16   REP #$20
88:C45D  16  16   TDC
88:C45E  16  16   STA $000C,X       ; Give the child the root D.
88:C461  16  16   LDA #$FFE0
88:C464  16  16   STA $08
88:C466  16  16   LDA #$00D0
88:C469  16  16   STA $05           ; Root position is (208,-32).
88:C46B  16  16   SEP #$30
88:C46D   8   8   JSL $82827D       ; $82827D initializes flags and clears motion.
88:C471   8   8   LDA #$04
88:C473   8   8   STA $12
88:C475   8   8   LDA #$00
88:C477   8   8   JSL $848F07
88:C47B   8   8   LDA #$04
88:C47D   8   8   STA $01           ; Enter phase four.
88:C47F   8   8   STZ $02
88:C481   8   8   LDA #$2E
88:C483   8   8   JSL $8087A2
88:C487   8   8   RTL
```

### 88:C488

Retry next visit.

```asm
; Source    M   X   Instruction       Interpretation
88:C488   8  16   INC $33           ; A failed attempt restores the expired timer to one.
88:C48A   8  16   RTL
```

### 88:C48B

Dispatch linked entrance.

```asm
; Source    M   X   Instruction       Interpretation
88:C48B   8   8   LDX $02
88:C48D   8   8   JMP ($C490,X)     ; The table uses +$02.
```

### 88:C498

Request an actor slot.

```asm
; Source    M   X   Instruction       Interpretation
88:C498   8   8   JSL $828321       ; $828321 scans $40-byte slots from $0E68 to $1228 exclusive and returns X16.
```

### 88:C49C

Place the linked actor.

```asm
; Source    M   X   Instruction       Interpretation
88:C49C   8  16   BNE $88:C4CE      ; Failure leaves the state ready to retry.
88:C49E   8  16   INC $0000,X
88:C4A1   8  16   LDA #$26
88:C4A3   8  16   STA $000A,X       ; Select ID $26.
88:C4A6   8  16   REP #$20
88:C4A8  16  16   LDA #$00C0
88:C4AB  16  16   STA $0005,X
88:C4AE  16  16   LDA #$FFFF
88:C4B1  16  16   STA $0008,X
88:C4B4  16  16   STX $20           ; Save its slot after placing it at (192,-1).
88:C4B6  16  16   LDA #$FFEE
88:C4B9  16  16   STA $08
88:C4BB  16  16   STA $35           ; Copy root Y=-18 into +$35.
88:C4BD  16  16   LDA #$F000
88:C4C0  16  16   STA $1C           ; $F000 means down 16 pixels.
88:C4C2  16  16   SEP #$20
88:C4C4   8  16   LDA #$0C
88:C4C6   8  16   STA $37
88:C4C8   8  16   STA $38           ; Start both counters at twelve.
88:C4CA   8  16   LDA #$02
88:C4CC   8  16   STA $02
88:C4CE   8  16   RTL
```

### 88:C4CF

Rewind before each shorter descent.

```asm
; Source    M   X   Instruction       Interpretation
88:C4CF   8   8   LDA $38
88:C4D1   8   8   BNE $88:C522      ; Use motion path while steps remain.
88:C4D3   8   8   LDA $37
88:C4D5   8   8   DEC A
88:C4D6   8   8   BEQ $88:C4FD      ; Finish after the run of one.
88:C4D8   8   8   STA $38
88:C4DA   8   8   STA $37
88:C4DC   8   8   REP #$30
88:C4DE  16  16   AND #$00FF
88:C4E1  16  16   ASL A
88:C4E2  16  16   ASL A
88:C4E3  16  16   ASL A
88:C4E4  16  16   ASL A
88:C4E5  16  16   EOR #$FFFF
88:C4E8  16  16   INC A
88:C4E9  16  16   CLC
88:C4EA  16  16   ADC $08
88:C4EC  16  16   STA $08           ; Subtract sixteen times the new run length from Y.
88:C4EE  16  16   LDX $20
88:C4F0  16  16   CLC
88:C4F1  16  16   ADC #$0011
88:C4F4  16  16   STA $0008,X       ; Write child Y seventeen lower.
88:C4F7  16  16   SEP #$30
88:C4F9   8   8   JML $8280B4
```

### 88:C4FD

Post the first request.

```asm
; Source    M   X   Instruction       Interpretation
88:C4FD   8   8   LDA #$04
88:C4FF   8   8   STA $02
88:C501   8   8   LDA #$80
88:C503   8   8   STA $0000
88:C506   8   8   LDA #$50
88:C508   8   8   STA $0002
88:C50B   8   8   LDA #$58
88:C50D   8   8   STA $0004
88:C510   8   8   LDA #$30
88:C512   8   8   STA $0006
88:C515   8   8   LDA #$12
88:C517   8   8   STA $0008         ; Five scratch bytes at $0000,$0002,$0004,$0006,$0008 hold $80,$50,$58,$30,$12.
88:C51A   8   8   JSL $83F74A       ; Dispatch via $83F74A.
88:C51E   8   8   JML $8280B4
```

### 88:C522

Move the pair down.

```asm
; Source    M   X   Instruction       Interpretation
88:C522   8   8   DEC $38
88:C524   8   8   JSL $82825D       ; Subtract signed velocity from Y.
88:C528   8   8   REP #$30
88:C52A  16  16   LDX $20
88:C52C  16  16   LDA $08
88:C52E  16  16   CLC
88:C52F  16  16   ADC #$0011
88:C532  16  16   STA $0008,X       ; Update child integer Y. Over 78 movement calls and twelve end checks the pair finishes at Y=174 and 191.
88:C535  16  16   SEP #$30
88:C537   8   8   JML $8280B4
```

### 88:C53B

Wait for bit 7 to clear.

```asm
; Source    M   X   Instruction       Interpretation
88:C53B   8   8   LDA $1F2C
88:C53E   8   8   BMI $88:C551      ; Negative $1F2C holds.
88:C540   8   8   LDA #$0E
88:C542   8   8   STA $33           ; Prepare fourteen moves.
88:C544   8   8   REP #$20
88:C546  16   8   LDA #$1000
88:C549  16   8   STA $1C           ; New velocity is up sixteen.
88:C54B  16   8   SEP #$20
88:C54D   8   8   LDA #$06
88:C54F   8   8   STA $02
88:C551   8   8   JML $8280B4
```

### 88:C555

Withdraw the root alone.

```asm
; Source    M   X   Instruction       Interpretation
88:C555   8   8   JSL $82825D       ; Integrate before decrementing.
88:C559   8   8   DEC $33
88:C55B   8   8   BNE $88:C56C
88:C55D   8   8   LDA #$06
88:C55F   8   8   STA $01
88:C561   8   8   STZ $02
88:C563   8   8   LDA #$01
88:C565   8   8   STA $1F3F         ; Signal $26 by writing one.
88:C568   8   8   JSL $849FFE       ; Clear player state through $849FFE.
88:C56C   8   8   JML $8280B4
```

### 88:C570

Wait for $26 completion.

```asm
; Source    M   X   Instruction       Interpretation
88:C570   8   8   LDA $1F3F
88:C573   8   8   BNE $88:C58B      ; $82:D0DF clears the shared latch before freeing the child.
88:C575   8   8   LDA #$F6
88:C577   8   8   LDY #$03
88:C579   8   8   JSL $80887F
88:C57D   8   8   JSL $84A041       ; Force player state $3A.
88:C581   8   8   LDA #$78
88:C583   8   8   STA $33           ; Wait 120 visits.
88:C585   8   8   LDA #$08
88:C587   8   8   STA $01
88:C589   8   8   STZ $02
88:C58B   8   8   RTL
```

### 88:C58C

Select solo entrance step.

```asm
; Source    M   X   Instruction       Interpretation
88:C58C   8   8   LDX $02
88:C58E   8   8   JMP ($C591,X)     ; Seven local words follow.
```

### 88:C59F

Count 120 visits.

```asm
; Source    M   X   Instruction       Interpretation
88:C59F   8   8   DEC $33
88:C5A1   8   8   BNE $88:C5B8
88:C5A3   8   8   LDA #$02
88:C5A5   8   8   STA $02
88:C5A7   8   8   INC $1F08         ; Increment $1F08 before $80B087.
88:C5AA   8   8   JSL $80B087
88:C5AE   8   8   LDA #$14
88:C5B0   8   8   STA $33           ; Arm another twenty.
88:C5B2   8   8   LDA #$23
88:C5B4   8   8   JSL $8087A2
88:C5B8   8   8   RTL
```

### 88:C5B9

Prepare solo descent.

```asm
; Source    M   X   Instruction       Interpretation
88:C5B9   8   8   DEC $33
88:C5BB   8   8   BNE $88:C5D7
88:C5BD   8   8   LDA #$04
88:C5BF   8   8   STA $02
88:C5C1   8   8   REP #$20
88:C5C3  16   8   LDA #$FFEE
88:C5C6  16   8   STA $08           ; Reset Y=-18.
88:C5C8  16   8   STA $35
88:C5CA  16   8   LDA #$F000
88:C5CD  16   8   STA $1C           ; Set velocity -16.
88:C5CF  16   8   SEP #$20
88:C5D1   8   8   LDA #$0C
88:C5D3   8   8   STA $37
88:C5D5   8   8   STA $38           ; Reset both counters to twelve.
88:C5D7   8   8   RTL
```

### 88:C5D8

Repeat the shrinking runs.

```asm
; Source    M   X   Instruction       Interpretation
88:C5D8   8   8   LDA $38
88:C5DA   8   8   BNE $88:C622      ; Follow motion path if active.
88:C5DC   8   8   LDA $37
88:C5DE   8   8   DEC A
88:C5DF   8   8   BEQ $88:C5FD
88:C5E1   8   8   STA $37
88:C5E3   8   8   STA $38
88:C5E5   8   8   REP #$20
88:C5E7  16   8   AND #$00FF
88:C5EA  16   8   ASL A
88:C5EB  16   8   ASL A
88:C5EC  16   8   ASL A
88:C5ED  16   8   ASL A
88:C5EE  16   8   EOR #$FFFF
88:C5F1  16   8   INC A
88:C5F2  16   8   CLC
88:C5F3  16   8   ADC $08
88:C5F5  16   8   STA $08           ; Subtract sixteen times the next length, now without the paired Y write.
88:C5F7  16   8   SEP #$20
88:C5F9   8   8   JML $8280B4
```

### 88:C5FD

Send the second request.

```asm
; Source    M   X   Instruction       Interpretation
88:C5FD   8   8   LDA #$80
88:C5FF   8   8   STA $0000
88:C602   8   8   LDA #$50
88:C604   8   8   STA $0002
88:C607   8   8   LDA #$58
88:C609   8   8   STA $0004
88:C60C   8   8   LDA #$30
88:C60E   8   8   STA $0006
88:C611   8   8   LDA #$13
88:C613   8   8   STA $0008         ; Final argument changes to $13.
88:C616   8   8   JSL $83F74A
88:C61A   8   8   LDA #$06
88:C61C   8   8   STA $02
88:C61E   8   8   JML $8280B4
```

### 88:C622

Take one solo step.

```asm
; Source    M   X   Instruction       Interpretation
88:C622   8   8   DEC $38
88:C624   8   8   JSL $82825D       ; Use the shared vertical integrator.
88:C628   8   8   JML $8280B4
```

### 88:C62C

Publish the health owner.

```asm
; Source    M   X   Instruction       Interpretation
88:C62C   8   8   LDA $1F2C
88:C62F   8   8   BMI $88:C649      ; Wait while $1F2C is negative.
88:C631   8   8   LDA #$02
88:C633   8   8   JSL $848F07
88:C637   8   8   REP #$20
88:C639  16   8   TDC
88:C63A  16   8   STA $1F0E         ; Publish D.
88:C63D  16   8   SEP #$20
88:C63F   8   8   LDY #$01
88:C641   8   8   LDA #$04
88:C643   8   8   STA ($0C),Y       ; Write four to linked $3E offset one.
88:C645   8   8   LDA #$08
88:C647   8   8   STA $02
88:C649   8   8   JML $8280B4
```

### 88:C64D

Update sequence and check marker.

```asm
; Source    M   X   Instruction       Interpretation
88:C64D   8   8   JSL $848EEA
88:C651   8   8   LDA $0F
88:C653   8   8   BEQ $88:C663      ; Zero holds.
88:C655   8   8   BMI $88:C65F      ; Negative starts refill. Other markers issue the intervening request.
88:C657   8   8   LDA #$A2
88:C659   8   8   JSL $8088CD
88:C65D   8   8   BRA $88:C663
```

### 88:C65F

Enable first refill.

```asm
; Source    M   X   Instruction       Interpretation
88:C65F   8   8   LDA #$0A
88:C661   8   8   STA $02           ; Set substate $0A.
88:C663   8   8   JML $8280B4
```

### 88:C667

Fill on alternate clock ticks.

```asm
; Source    M   X   Instruction       Interpretation
88:C667   8   8   LDA $0B9C
88:C66A   8   8   LSR A
88:C66B   8   8   BCC $88:C686      ; Only odd ticks add one.
88:C66D   8   8   LDA #$0C
88:C66F   8   8   JSL $8088CD
88:C673   8   8   LDA $27
88:C675   8   8   AND #$7F
88:C677   8   8   INC A
88:C678   8   8   STA $27           ; Mask off the sign before incrementing.
88:C67A   8   8   CMP #$20
88:C67C   8   8   BCC $88:C686      ; At 32 arm thirty.
88:C67E   8   8   LDA #$0C
88:C680   8   8   STA $02
88:C682   8   8   LDA #$1E
88:C684   8   8   STA $33
88:C686   8   8   LDA #$80
88:C688   8   8   TSB $27           ; Set health bit 7 on every visit.
88:C68A   8   8   JML $8280B4
```

### 88:C68E

Enter first combat.

```asm
; Source    M   X   Instruction       Interpretation
88:C68E   8   8   DEC $33
88:C690   8   8   BNE $88:C6BC
88:C692   8   8   LDA #$2A
88:C694   8   8   JSL $8087A2
88:C698   8   8   LDA #$03
88:C69A   8   8   JSL $848F07
88:C69E   8   8   LDA #$0A
88:C6A0   8   8   STA $01           ; Phase $0A starts with action zero.
88:C6A2   8   8   STZ $02
88:C6A4   8   8   STZ $03
88:C6A6   8   8   STZ $2F
88:C6A8   8   8   STZ $35           ; Reset hit interval, box displacement and collision gate.
88:C6AA   8   8   STZ $36
88:C6AC   8   8   STZ $30
88:C6AE   8   8   LDA $11
88:C6B0   8   8   AND #$0E
88:C6B2   8   8   STA $34           ; Save flag mask $0E.
88:C6B4   8   8   LDA #$0A
88:C6B6   8   8   STA $26           ; Set +$26 to ten.
88:C6B8   8   8   JSL $849FFE
88:C6BC   8   8   JML $8280B4
```

### 88:C6C0

Prepare the first combat update.

```asm
; Source    M   X   Instruction       Interpretation
88:C6C0   8   8   LDA $34
88:C6C2   8   8   TSB $11           ; Restore saved bits.
88:C6C4   8   8   STZ $30
88:C6C6   8   8   LDX $02
88:C6C8   8   8   JSR ($C73D,X)     ; Return from one of eight actions for collision processing.
```

### 88:C6CB

Handle first combat collision.

```asm
; Source    M   X   Instruction       Interpretation
88:C6CB   8   8   LDA #$12
88:C6CD   8   8   LDX $35
88:C6CF   8   8   BEQ $88:C6D3
88:C6D1   8   8   LDA #$05
88:C6D3   8   8   STA $28           ; Index $12 normally or $05 during hit timer.
88:C6D5   8   8   REP #$20
88:C6D7  16   8   LDA $36
88:C6D9  16   8   AND #$00FF
88:C6DC  16   8   CLC
88:C6DD  16   8   ADC #$D787
88:C6E0  16   8   STA $20           ; Box pointer $D787 plus unsigned displacement.
88:C6E2  16   8   SEP #$20
88:C6E4   8   8   LDA $0BCF
88:C6E7   8   8   AND #$7F
88:C6E9   8   8   BEQ $88:C722      ; Skip if player health low seven bits are zero.
88:C6EB   8   8   JSL $849B43       ; $849B43 clears health bit 7 and scans eligible player shots.
88:C6EF   8   8   BEQ $88:C722
88:C6F1   8   8   BPL $88:C718      ; Positive means timed hit, negative enters phase $0C, zero skips response.
88:C6F3   8   8   LDA #$0C
88:C6F5   8   8   STA $01
88:C6F7   8   8   STZ $02
88:C6F9   8   8   STZ $03
88:C6FB   8   8   INC $0BD8
88:C6FE   8   8   INC $1F0C         ; Increment $0BD8 and $1F0C.
88:C701   8   8   LDA #$0A
88:C703   8   8   JSL $848F07
88:C707   8   8   REP #$10
88:C709   8  16   LDY #$01E8
88:C70C   8  16   JSL $828011
88:C710   8  16   SEP #$10
88:C712   8   8   STZ $3D           ; Clear conversion latch.
88:C714   8   8   JML $8280B4
```

### 88:C718

Handle hit and contact.

```asm
; Source    M   X   Instruction       Interpretation
88:C718   8   8   LDA #$3C
88:C71A   8   8   STA $35           ; Seed sixty and immediately count down to 59.
88:C71C   8   8   LDA #$13
88:C71E   8   8   JSL $8088A2
88:C722   8   8   LDA $35
88:C724   8   8   BEQ $88:C731
88:C726   8   8   DEC A
88:C727   8   8   STA $35
88:C729   8   8   AND #$03
88:C72B   8   8   BNE $88:C731
88:C72D   8   8   LDA #$0E
88:C72F   8   8   TRB $11           ; Clear flag mask whenever remaining count is divisible by four.
88:C731   8   8   JSL $849B03       ; Perform secondary contact.
88:C735   8   8   LDA #$01
88:C737   8   8   STA $30           ; Block further primary checks until next dispatch.
88:C739   8   8   JML $8280B4
```

### 88:C74D

Select opening approach step.

```asm
; Source    M   X   Instruction       Interpretation
88:C74D   8   8   LDX $03
88:C74F   8   8   JMP ($C752,X)     ; Three even offsets.
```

### 88:C758

Face player and select speed.

```asm
; Source    M   X   Instruction       Interpretation
88:C758   8   8   JSL $84AC9B
88:C75C   8   8   LDA $11
88:C75E   8   8   ASL A
88:C75F   8   8   ASL A             ; $84AC9B sets bit 6 if player X is at least root X. Shift to carry.
88:C760   8   8   REP #$20
88:C762  16   8   LDA #$0400
88:C765  16   8   BCS $88:C771
88:C767  16   8   LDA #$FC00
88:C76A  16   8   STA $1A           ; Leftward velocity -4 and target bias -48.
88:C76C  16   8   LDA #$FFD0
88:C76F  16   8   BRA $88:C776
```

### 88:C771

Compute approach duration.

```asm
; Source    M   X   Instruction       Interpretation
88:C771  16   8   STA $1A           ; Rightward velocity +4 and bias +48.
88:C773  16   8   LDA #$0030
88:C776  16   8   CLC
88:C777  16   8   ADC $0BAD
88:C77A  16   8   SEC
88:C77B  16   8   SBC $05
88:C77D  16   8   BCS $88:C783
88:C77F  16   8   EOR #$FFFF
88:C782  16   8   INC A
88:C783  16   8   LSR A
88:C784  16   8   LSR A
88:C785  16   8   SEP #$20
88:C787   8   8   STA $33           ; Low byte of floor(abs(playerX+bias-rootX)/4). Zero wraps on decrement.
88:C789   8   8   LDA #$04
88:C78B   8   8   JSL $848F07
88:C78F   8   8   STZ $36
88:C791   8   8   LDA #$02
88:C793   8   8   STA $03
88:C795   8   8   RTS
```

### 88:C796

Hold until negative marker.

```asm
; Source    M   X   Instruction       Interpretation
88:C796   8   8   JSL $848EEA
88:C79A   8   8   LDA $0F
88:C79C   8   8   BPL $88:C7A6
88:C79E   8   8   LDA #$04
88:C7A0   8   8   STA $03
88:C7A2   8   8   LDA #$04
88:C7A4   8   8   STA $36           ; Use displacement four in motion.
88:C7A6   8   8   RTS
```

### 88:C7A7

Run until timeout or side contact.

```asm
; Source    M   X   Instruction       Interpretation
88:C7A7   8   8   JSL $82823E
88:C7AB   8   8   DEC $33
88:C7AD   8   8   BEQ $88:C7C2      ; Last move bypasses terrain.
88:C7AF   8   8   REP #$20
88:C7B1  16   8   LDA #$D77D
88:C7B4  16   8   STA $20           ; Probe with $D77D.
88:C7B6  16   8   SEP #$20
88:C7B8   8   8   JSL $8491BE
88:C7BC   8   8   LDA $2B
88:C7BE   8   8   AND #$03
88:C7C0   8   8   BEQ $88:C7C5      ; Otherwise test overlap.
88:C7C2   8   8   JMP $CEE1
```

### 88:C7C5

Detect close contact.

```asm
; Source    M   X   Instruction       Interpretation
88:C7C5   8   8   REP #$30
88:C7C7  16  16   LDA #$D7A1
88:C7CA  16  16   STA $20           ; Use $D7A1.
88:C7CC  16  16   SEP #$20
88:C7CE   8  16   LDX #$0BA8
88:C7D1   8  16   JSL $849C0E       ; X16 points to player $0BA8.
88:C7D5   8  16   SEP #$10
88:C7D7   8   8   BCC $88:C7DF
88:C7D9   8   8   LDA #$06
88:C7DB   8   8   STA $02           ; Carry set selects action six.
88:C7DD   8   8   STZ $03
88:C7DF   8   8   RTS
```

### 88:C7E0

Dispatch diagonal approach.

```asm
; Source    M   X   Instruction       Interpretation
88:C7E0   8   8   LDX $03
88:C7E2   8   8   JMP ($C7E5,X)     ; Use nested offset.
```

### 88:C7EB

Prepare diagonal pass.

```asm
; Source    M   X   Instruction       Interpretation
88:C7EB   8   8   LDA #$02
88:C7ED   8   8   STA $03
88:C7EF   8   8   LDA #$04
88:C7F1   8   8   JSL $848F07
88:C7F5   8   8   STZ $36
88:C7F7   8   8   JSL $84AC9B
88:C7FB   8   8   LDA $11
88:C7FD   8   8   ASL A
88:C7FE   8   8   ASL A
88:C7FF   8   8   REP #$20
88:C801  16   8   LDA #$0600
88:C804  16   8   BCS $88:C809
88:C806  16   8   LDA #$FA00
88:C809  16   8   STA $1A           ; Speed +/-6 from bit 6.
88:C80B  16   8   LDA #$0100
88:C80E  16   8   STA $1C           ; Rise one per update.
88:C810  16   8   SEP #$20
88:C812   8   8   RTS
```

### 88:C813

Wait for launch marker.

```asm
; Source    M   X   Instruction       Interpretation
88:C813   8   8   JSL $848EEA
88:C817   8   8   LDA $0F
88:C819   8   8   BPL $88:C827
88:C81B   8   8   LDA #$04
88:C81D   8   8   STA $03
88:C81F   8   8   LDA #$FF
88:C821   8   8   STA $2F           ; Set airborne latch and box displacement four.
88:C823   8   8   LDA #$04
88:C825   8   8   STA $36
88:C827   8   8   RTS
```

### 88:C828

Reach first wall.

```asm
; Source    M   X   Instruction       Interpretation
88:C828   8   8   JSL $82820A       ; Integrate both axes without gravity.
88:C82C   8   8   REP #$20
88:C82E  16   8   LDA #$D77D
88:C831  16   8   STA $20
88:C833  16   8   SEP #$20
88:C835   8   8   JSL $8491BE
88:C839   8   8   LDA $2B
88:C83B   8   8   AND #$03
88:C83D   8   8   BEQ $88:C84E      ; Continue until side contact.
88:C83F   8   8   LDA #$0A
88:C841   8   8   STA $02           ; Choose action $0A.
88:C843   8   8   STZ $03
88:C845   8   8   REP #$20
88:C847  16   8   LDA #$00C0
88:C84A  16   8   STA $1C           ; Set rise to 0.75.
88:C84C  16   8   SEP #$20
88:C84E   8   8   RTS
```

### 88:C84F

Sequence nine attack.

```asm
; Source    M   X   Instruction       Interpretation
88:C84F   8   8   LDA $03
88:C851   8   8   BNE $88:C861
88:C853   8   8   INC $03           ; Increment initialization latch once.
88:C855   8   8   JSL $84AC9B
88:C859   8   8   LDA #$09
88:C85B   8   8   JSL $848F07
88:C85F   8   8   STZ $36
88:C861   8   8   JSL $848EEA
88:C865   8   8   LDA $0F
88:C867   8   8   BEQ $88:C89E      ; Zero holds, positive requests a projectile, negative selects recovery.
88:C869   8   8   BPL $88:C86E
88:C86B   8   8   JMP $CEE1
```

### 88:C86E

Reserve projectile.

```asm
; Source    M   X   Instruction       Interpretation
88:C86E   8   8   JSL $828358       ; $828358 scans eight $40 slots in [$1428,$1628), returns X16.
```

### 88:C872

Emit $2D at root X and Y minus twenty.

```asm
; Source    M   X   Instruction       Interpretation
88:C872   8  16   BNE $88:C89C      ; Failure skips this marker.
88:C874   8  16   INC $0000,X
88:C877   8  16   LDA #$2D
88:C879   8  16   STA $000A,X
88:C87C   8  16   LDA $0F
88:C87E   8  16   STA $000B,X       ; Use marker as subtype.
88:C881   8  16   LDA $11
88:C883   8  16   AND #$40
88:C885   8  16   STA $0011,X       ; Copy bit 6.
88:C888   8  16   REP #$20
88:C88A  16  16   LDA $05
88:C88C  16  16   STA $0005,X
88:C88F  16  16   LDA $08
88:C891  16  16   SEC
88:C892  16  16   SBC #$0014
88:C895  16  16   STA $0008,X
88:C898  16  16   TDC
88:C899  16  16   STA $000C,X       ; Pass owner D.
88:C89C  16  16   SEP #$30
88:C89E   8   8   RTS
```

### 88:C89F

Sequence five attack.

```asm
; Source    M   X   Instruction       Interpretation
88:C89F   8   8   LDA $03
88:C8A1   8   8   BNE $88:C8AF
88:C8A3   8   8   INC $03
88:C8A5   8   8   LDA #$05
88:C8A7   8   8   JSL $848F07
88:C8AB   8   8   LDA #$08
88:C8AD   8   8   STA $36           ; Box displacement eight.
88:C8AF   8   8   JSL $848EEA
88:C8B3   8   8   LDA $0F
88:C8B5   8   8   BEQ $88:C8E9
88:C8B7   8   8   BPL $88:C8BC      ; Positive requests spawn. Negative chooses recovery.
88:C8B9   8   8   JMP $CEE1
```

### 88:C8BC

Request projectile.

```asm
; Source    M   X   Instruction       Interpretation
88:C8BC   8   8   JSL $828358       ; Allocator returns X16.
```

### 88:C8C0

Emit $2C at root position.

```asm
; Source    M   X   Instruction       Interpretation
88:C8C0   8  16   BNE $88:C8E1
88:C8C2   8  16   INC $0000,X
88:C8C5   8  16   LDA #$2C
88:C8C7   8  16   STA $000A,X
88:C8CA   8  16   LDA $11
88:C8CC   8  16   AND #$40
88:C8CE   8  16   STA $0011,X       ; Copy bit 6.
88:C8D1   8  16   REP #$20
88:C8D3  16  16   LDA $05
88:C8D5  16  16   STA $0005,X
88:C8D8  16  16   LDA $08
88:C8DA  16  16   STA $0008,X
88:C8DD  16  16   TDC
88:C8DE  16  16   STA $000C,X       ; Pass owner D.
88:C8E1  16  16   SEP #$30
88:C8E3   8   8   LDA #$50
88:C8E5   8   8   JSL $8088A2       ; This call occurs even on allocation failure.
88:C8E9   8   8   RTS
```

### 88:C8EA

Timed guard.

```asm
; Source    M   X   Instruction       Interpretation
88:C8EA   8   8   LDA $03
88:C8EC   8   8   BNE $88:C8FC
88:C8EE   8   8   INC $03
88:C8F0   8   8   LDA #$08
88:C8F2   8   8   JSL $848F07
88:C8F6   8   8   STZ $36
88:C8F8   8   8   LDA #$3C
88:C8FA   8   8   STA $33           ; Seed sixty once.
88:C8FC   8   8   JSL $84AC9B
88:C900   8   8   DEC $33           ; Count entry, choose next attack on expiry.
88:C902   8   8   BNE $88:C907
88:C904   8   8   JMP $CEF4
```

### 88:C907

Guard collision.

```asm
; Source    M   X   Instruction       Interpretation
88:C907   8   8   REP #$20
88:C909  16   8   LDA #$D7A5
88:C90C  16   8   STA $20           ; Use $D7A5 and index zero.
88:C90E  16   8   SEP #$20
88:C910   8   8   STZ $28
88:C912   8   8   JSL $849B43
88:C916   8   8   BVC $88:C91E      ; Additional request requires overflow after primary probe.
88:C918   8   8   LDA #$47
88:C91A   8   8   JSL $8088A2
88:C91E   8   8   RTS
```

### 88:C91F

Dispatch rising passes.

```asm
; Source    M   X   Instruction       Interpretation
88:C91F   8   8   LDX $03
88:C921   8   8   JMP ($C924,X)     ; Index by +$03.
```

### 88:C92A

Begin pose.

```asm
; Source    M   X   Instruction       Interpretation
88:C92A   8   8   LDA #$02
88:C92C   8   8   STA $03
88:C92E   8   8   LDA #$06
88:C930   8   8   JSL $848F07
88:C934   8   8   LDA #$08
88:C936   8   8   STA $36           ; Select displacement eight.
88:C938   8   8   RTS
```

### 88:C939

Reverse and accelerate.

```asm
; Source    M   X   Instruction       Interpretation
88:C939   8   8   JSL $848EEA
88:C93D   8   8   LDA $0F
88:C93F   8   8   BPL $88:C96F      ; Wait for negative marker.
88:C941   8   8   LDA #$04
88:C943   8   8   STA $03
88:C945   8   8   LDA #$07
88:C947   8   8   JSL $848F07
88:C94B   8   8   LDA #$04
88:C94D   8   8   STA $36
88:C94F   8   8   REP #$20
88:C951  16   8   LDA $1A
88:C953  16   8   BPL $88:C959
88:C955  16   8   EOR #$FFFF
88:C958  16   8   INC A
88:C959  16   8   CLC
88:C95A  16   8   ADC #$0080        ; Increase magnitude by 0.5.
88:C95D  16   8   LDX $1B
88:C95F  16   8   BMI $88:C965
88:C961  16   8   EOR #$FFFF
88:C964  16   8   INC A
88:C965  16   8   STA $1A           ; Apply opposite sign.
88:C967  16   8   SEP #$20
88:C969   8   8   LDA $11
88:C96B   8   8   EOR #$40
88:C96D   8   8   STA $11           ; Toggle bit 6.
88:C96F   8   8   RTS
```

### 88:C970

Continue upward until a side hit.

```asm
; Source    M   X   Instruction       Interpretation
88:C970   8   8   JSL $82820A
88:C974   8   8   REP #$20
88:C976  16   8   LDA #$D77D
88:C979  16   8   STA $20
88:C97B  16   8   SEP #$20
88:C97D   8   8   JSL $8491BE
88:C981   8   8   LDA $2B
88:C983   8   8   AND #$03
88:C985   8   8   BEQ $88:C9AD      ; No side means no new decision.
88:C987   8   8   REP #$20
88:C989  16   8   LDA $08
88:C98B  16   8   CMP #$0040
88:C98E  16   8   BCC $88:C99E      ; Descend at Y below 64, branch in M16.
88:C990  16   8   SEC
88:C991  16   8   SBC #$0018
88:C994  16   8   CMP $0BB0
88:C997  16   8   SEP #$20
88:C999   8   8   BCC $88:C99E      ; Also descend if Y minus 24 below player Y, branch in M8.
88:C99B   8   8   STZ $03           ; Otherwise repeat accelerating pose.
88:C99D   8   8   RTS
```

### 88:C99E

Begin descent.

```asm
; Source    M   X   Instruction       Interpretation
88:C99E   8   8   REP #$20          ; Normalize both incoming widths.
88:C9A0  16   8   LDA #$FE80
88:C9A3  16   8   STA $1C           ; Velocity -1.5 moves downward.
88:C9A5  16   8   SEP #$20
88:C9A7   8   8   LDA #$0C
88:C9A9   8   8   STA $02           ; Select action $0C.
88:C9AB   8   8   STZ $03
88:C9AD   8   8   RTS
```

### 88:C9AE

Dispatch descending passes.

```asm
; Source    M   X   Instruction       Interpretation
88:C9AE   8   8   LDX $03
88:C9B0   8   8   JMP ($C9B3,X)     ; Three local words.
```

### 88:C9B9

Begin descending turn.

```asm
; Source    M   X   Instruction       Interpretation
88:C9B9   8   8   LDA #$02
88:C9BB   8   8   STA $03
88:C9BD   8   8   LDA #$06
88:C9BF   8   8   JSL $848F07
88:C9C3   8   8   LDA #$08
88:C9C5   8   8   STA $36           ; Set displacement eight.
88:C9C7   8   8   RTS
```

### 88:C9C8

Reverse at negative marker.

```asm
; Source    M   X   Instruction       Interpretation
88:C9C8   8   8   JSL $848EEA
88:C9CC   8   8   LDA $0F
88:C9CE   8   8   BPL $88:C9F0
88:C9D0   8   8   LDA #$04
88:C9D2   8   8   STA $03
88:C9D4   8   8   REP #$20
88:C9D6  16   8   LDA $1A
88:C9D8  16   8   EOR #$FFFF
88:C9DB  16   8   INC A
88:C9DC  16   8   STA $1A           ; Negate speed without increasing magnitude.
88:C9DE  16   8   SEP #$20
88:C9E0   8   8   LDA $11
88:C9E2   8   8   EOR #$40
88:C9E4   8   8   STA $11           ; Toggle bit 6.
88:C9E6   8   8   LDA #$07
88:C9E8   8   8   JSL $848F07
88:C9EC   8   8   LDA #$04
88:C9EE   8   8   STA $36
88:C9F0   8   8   RTS
```

### 88:C9F1

Test floor first.

```asm
; Source    M   X   Instruction       Interpretation
88:C9F1   8   8   JSL $82820A
88:C9F5   8   8   REP #$20
88:C9F7  16   8   LDA #$D77D
88:C9FA  16   8   STA $20
88:C9FC  16   8   SEP #$20
88:C9FE   8   8   JSL $8491BE
88:CA02   8   8   LDA $2B
88:CA04   8   8   BIT #$04
88:CA06   8   8   BEQ $88:CA0D      ; No floor goes to side test.
88:CA08   8   8   STZ $2F           ; Clear airborne latch and choose recovery.
88:CA0A   8   8   JMP $CEE1
```

### 88:CA0D

Check wall.

```asm
; Source    M   X   Instruction       Interpretation
88:CA0D   8   8   AND #$03
88:CA0F   8   8   BEQ $88:CA13
88:CA11   8   8   STZ $03           ; Restart pose on a side hit.
88:CA13   8   8   RTS
```

### 88:CA14

Short wait.

```asm
; Source    M   X   Instruction       Interpretation
88:CA14   8   8   LDA $03
88:CA16   8   8   BNE $88:CA26
88:CA18   8   8   INC $03
88:CA1A   8   8   LDA #$03
88:CA1C   8   8   JSL $848F07
88:CA20   8   8   STZ $36
88:CA22   8   8   LDA #$28
88:CA24   8   8   STA $33           ; Forty visits including entry.
88:CA26   8   8   JSL $84AC9B
88:CA2A   8   8   JSL $848EEA
88:CA2E   8   8   DEC $33
88:CA30   8   8   BNE $88:CA35
88:CA32   8   8   JMP $CEF4         ; Choose using player position.
```

### 88:CA35

Return from wait.

```asm
; Source    M   X   Instruction       Interpretation
88:CA35   8   8   RTS               ; The timer is still active.
```

### 88:CA36

Run common defeat controller.

```asm
; Source    M   X   Instruction       Interpretation
88:CA36   8   8   JSL $84A66D       ; $84A66D dispatches by +$03. The controlled conversion starts at t0 with +$03=$12, $7FE000=0 and $7FE001=1. The return already qualifies for $CA52.
88:CA3A   8   8   BPL $88:CA48      ; Nonnegative permits intermediate setup.
88:CA3C   8   8   LDA #$0E          ; The last eligible conversion attempt is t129. t130 takes this branch even if a slot or worker first becomes available now.
88:CA3E   8   8   STA $01           ; Stage $0C skips player reset at $84AA43 and returns $80 via $84AA60. Advance to phase $0E.
88:CA40   8   8   STZ $02
88:CA42   8   8   STZ $03
88:CA44   8   8   JML $8280B4
```

### 88:CA48

Check conversion gate.

```asm
; Source    M   X   Instruction       Interpretation
88:CA48   8   8   LDA $03
88:CA4A   8   8   CMP #$14
88:CA4C   8   8   BCS $88:CA52      ; Require common defeat step at least $14.
88:CA4E   8   8   JML $8280B4
```

### 88:CA52

Check conversion latch.

```asm
; Source    M   X   Instruction       Interpretation
88:CA52   8   8   LDA $3D
88:CA54   8   8   BMI $88:CACD      ; Negative blocks further allocations.
88:CA56   8   8   BNE $88:CA61      ; Positive skips the initial request.
88:CA58   8   8   INC $3D           ; Increment latch and $1F08 before calling $80B087.
88:CA5A   8   8   INC $1F08
88:CA5D   8   8   JML $80B087       ; The fixture observes worker $B0A7 and status $0101 at $0040. It supplies completion before t3.
```

### 88:CA61

Position second encounter.

```asm
; Source    M   X   Instruction       Interpretation
88:CA61   8   8   LDA $0040
88:CA64   8   8   BNE $88:CACC      ; Wait for $0040 zero.
88:CA66   8   8   LDA #$3E
88:CA68   8   8   STA $16
88:CA6A   8   8   LDA #$02
88:CA6C   8   8   JSL $848F07
88:CA70   8   8   LDA #$2D
88:CA72   8   8   STA $11
88:CA74   8   8   LDA #$06
88:CA76   8   8   STA $12
88:CA78   8   8   REP #$20
88:CA7A  16   8   LDA #$0080
88:CA7D  16   8   STA $05
88:CA7F  16   8   LDA #$003E
88:CA82  16   8   STA $08           ; Set integer position (128,62).
88:CA84  16   8   JSL $8282D3       ; Request effect with X16 result.
```

### 88:CA88

Create $43 subtype zero.

```asm
; Source    M   X   Instruction       Interpretation
88:CA88   8  16   BNE $88:CACC      ; Failure leaves latch positive for retry.
88:CA8A   8  16   INC $0000,X
88:CA8D   8  16   LDA #$43
88:CA8F   8  16   STA $000A,X
88:CA92   8  16   STZ $000B,X
88:CA95   8  16   LDA #$80
88:CA97   8  16   STA $3D           ; Set $80 before either $6B request. Opening either missing regular slot afterwards cannot restart this path.
88:CA99   8  16   REP #$20
88:CA9B  16  16   TDC
88:CA9C  16  16   STA $000C,X       ; Store D at child +$0C.
88:CA9F  16  16   STZ $1F3F         ; Clear $1F3F through $1F44 as three words.
88:CAA2  16  16   STZ $1F41
88:CAA5  16  16   STZ $1F43
88:CAA8  16  16   JSL $828321       ; Return M8 X16.
```

### 88:CAAC

Spawn first paired actor.

```asm
; Source    M   X   Instruction       Interpretation
88:CAAC   8  16   BNE $88:CACC      ; Failure skips both creations.
88:CAAE   8  16   INC $0000,X
88:CAB1   8  16   LDA #$6B
88:CAB3   8  16   STA $000A,X
88:CAB6   8  16   STZ $000B,X       ; Set $6B subtype zero.
88:CAB9   8  16   JSL $828321
```

### 88:CABD

Spawn second paired actor.

```asm
; Source    M   X   Instruction       Interpretation
88:CABD   8  16   BNE $88:CACC      ; Failure leaves first active.
88:CABF   8  16   INC $0000,X
88:CAC2   8  16   LDA #$6B
88:CAC4   8  16   STA $000A,X
88:CAC7   8  16   LDA #$80
88:CAC9   8  16   STA $000B,X       ; Set subtype $80. Latch remains negative on either failure.
88:CACC   8  16   RTL
```

### 88:CACD

Finish after latch commits.

```asm
; Source    M   X   Instruction       Interpretation
88:CACD   8   8   JML $8280B4       ; Use camera-relative finish.
```

### 88:CAD1

Select formation step.

```asm
; Source    M   X   Instruction       Interpretation
88:CAD1   8   8   LDX $02
88:CAD3   8   8   JSR ($CADA,X)     ; Six local targets return here.
88:CAD6   8   8   JML $8280B4
```

### 88:CAE6

Start second formation.

```asm
; Source    M   X   Instruction       Interpretation
88:CAE6   8   8   INC $1F3B         ; Raise $1F3B.
88:CAE9   8   8   LDA #$02
88:CAEB   8   8   STA $02
88:CAED   8   8   LDA #$08
88:CAEF   8   8   STA $12
88:CAF1   8   8   LDA #$2F
88:CAF3   8   8   JSL $8087A2
88:CAF7   8   8   LDA #$01
88:CAF9   8   8   STA $1F3F         ; Request progress through $1F3F.
88:CAFC   8   8   RTS
```

### 88:CAFD

Wait on zero subtype.

```asm
; Source    M   X   Instruction       Interpretation
88:CAFD   8   8   LDA $1F3F
88:CB00   8   8   BNE $88:CB2D      ; $88:D004 clears after 156 vertical updates.
88:CB02   8   8   JSL $8282D3       ; Allocate with X16 result.
```

### 88:CB06

Create $43 subtype $80.

```asm
; Source    M   X   Instruction       Interpretation
88:CB06   8  16   BNE $88:CB2B      ; On failure keep same step.
88:CB08   8  16   INC $0000,X
88:CB0B   8  16   LDA #$43
88:CB0D   8  16   STA $000A,X
88:CB10   8  16   LDA #$80
88:CB12   8  16   STA $000B,X
88:CB15   8  16   REP #$20
88:CB17  16  16   TDC
88:CB18  16  16   STA $000C,X
88:CB1B  16  16   STA $1F0E         ; Store D in child and global target.
88:CB1E  16  16   SEP #$20
88:CB20   8  16   LDA #$04
88:CB22   8  16   STA $02
88:CB24   8  16   LDA #$01
88:CB26   8  16   STA $1F3F
88:CB29   8  16   STZ $27           ; Raise handshake and clear root health.
88:CB2B   8  16   SEP #$10
88:CB2D   8   8   RTS
```

### 88:CB2E

Wait on negative subtype.

```asm
; Source    M   X   Instruction       Interpretation
88:CB2E   8   8   LDA $1F3F
88:CB31   8   8   BNE $88:CB59      ; $88:D048 clears after four intervals.
88:CB33   8   8   JSL $8282D3       ; Allocator returns X16.
```

### 88:CB37

Create $43 subtype one.

```asm
; Source    M   X   Instruction       Interpretation
88:CB37   8  16   BNE $88:CB57      ; Failure permits retry.
88:CB39   8  16   INC $0000,X
88:CB3C   8  16   LDA #$43
88:CB3E   8  16   STA $000A,X
88:CB41   8  16   LDA #$01
88:CB43   8  16   STA $000B,X
88:CB46   8  16   REP #$20
88:CB48  16  16   TDC
88:CB49  16  16   STA $000C,X       ; Store owner D.
88:CB4C  16  16   SEP #$20
88:CB4E   8  16   LDA #$01
88:CB50   8  16   STA $1F3F         ; Raise handshake again.
88:CB53   8  16   LDA #$06
88:CB55   8  16   STA $02
88:CB57   8  16   SEP #$10
88:CB59   8   8   RTS
```

### 88:CB5A

Wait for last acknowledgment.

```asm
; Source    M   X   Instruction       Interpretation
88:CB5A   8   8   LDA $1F3F
88:CB5D   8   8   BNE $88:CB63
88:CB5F   8   8   LDA #$08
88:CB61   8   8   STA $02           ; $88:D017 clears at negative marker.
88:CB63   8   8   RTS
```

### 88:CB64

Refill the same slot.

```asm
; Source    M   X   Instruction       Interpretation
88:CB64   8   8   LDA $0B9C
88:CB67   8   8   LSR A
88:CB68   8   8   BCC $88:CB83      ; Odd tick adds one.
88:CB6A   8   8   LDA #$0C
88:CB6C   8   8   JSL $8088CD
88:CB70   8   8   LDA $27
88:CB72   8   8   AND #$7F
88:CB74   8   8   INC A
88:CB75   8   8   STA $27           ; The 32 increments run on t583,585,...,645 when $0B9C is the visit low byte.
88:CB77   8   8   CMP #$20
88:CB79   8   8   BCC $88:CB83      ; At 32 start thirty-count delay.
88:CB7B   8   8   LDA #$0A
88:CB7D   8   8   STA $02
88:CB7F   8   8   LDA #$1E
88:CB81   8   8   STA $33
88:CB83   8   8   LDA #$80
88:CB85   8   8   TSB $27           ; Set bit 7 on every visit.
88:CB87   8   8   RTS
```

### 88:CB88

Open second combat.

```asm
; Source    M   X   Instruction       Interpretation
88:CB88   8   8   DEC $33
88:CB8A   8   8   BNE $88:CBC5
88:CB8C   8   8   LDA #$10
88:CB8E   8   8   STA $01           ; Phase $10 with action zero.
88:CB90   8   8   STZ $02
88:CB92   8   8   STZ $03
88:CB94   8   8   LDA #$2B
88:CB96   8   8   JSL $8087A2
88:CB9A   8   8   REP #$20
88:CB9C  16   8   LDA #$0040
88:CB9F  16   8   STA $1A           ; Seed +$1A with $0040.
88:CBA1  16   8   SEP #$20
88:CBA3   8   8   LDA #$10
88:CBA5   8   8   STA $33           ; First wait sixteen.
88:CBA7   8   8   STZ $1F3F
88:CBAA   8   8   STZ $35
88:CBAC   8   8   STZ $30
88:CBAE   8   8   INC $1F43         ; Raise paired enable.
88:CBB1   8   8   LDA $11
88:CBB3   8   8   AND #$0E
88:CBB5   8   8   STA $34
88:CBB7   8   8   LDA #$0A
88:CBB9   8   8   STA $26
88:CBBB   8   8   JSL $849FFE       ; Release the player at t675 in this fixture, 30 visits after the last increment.
88:CBBF   8   8   DEC $1F3B         ; Balance the $1F3B increment.
88:CBC2   8   8   INC $1F08
88:CBC5   8   8   RTS
```

### 88:CBC6

Run second action.

```asm
; Source    M   X   Instruction       Interpretation
88:CBC6   8   8   LDA $34
88:CBC8   8   8   TSB $11
88:CBCA   8   8   STZ $30           ; Clear collision gate.
88:CBCC   8   8   LDX $02
88:CBCE   8   8   JSR ($CC39,X)     ; Four local calls.
```

### 88:CBD1

Handle second combat hits.

```asm
; Source    M   X   Instruction       Interpretation
88:CBD1   8   8   REP #$20
88:CBD3  16   8   LDA #$D79D
88:CBD6  16   8   STA $20           ; Primary box $D79D.
88:CBD8  16   8   SEP #$20
88:CBDA   8   8   LDA #$13
88:CBDC   8   8   LDX $35
88:CBDE   8   8   BEQ $88:CBE2
88:CBE0   8   8   LDA #$00
88:CBE2   8   8   STA $28           ; Index $13 normally or zero under timer.
88:CBE4   8   8   JSL $849B43       ; No prior player health check here. At (128,39) the weapon pass and receiver confirm $86:F199 row values for IDs $00, $02, $09 and $12. Results are reflection, one, two and two damage.
88:CBE8   8   8   BEQ $88:CC19
88:CBEA   8   8   BPL $88:CC0F
88:CBEC   8   8   LDA #$12          ; The lethal branch still runs during the $CC8C channel wait. Both later $6B records enter $0A on this scan.
88:CBEE   8   8   STA $01           ; Negative result advances to phase $12.
88:CBF0   8   8   STZ $02
88:CBF2   8   8   STZ $03
88:CBF4   8   8   LDA #$80
88:CBF6   8   8   STA $1F3F         ; Set $1F3F negative and clear $1F40 through $1F43.
88:CBF9   8   8   STZ $1F40
88:CBFC   8   8   STZ $1F41
88:CBFF   8   8   STZ $1F42
88:CC02   8   8   STZ $1F43
88:CC05   8   8   INC $0BD8
88:CC08   8   8   INC $1F0C
88:CC0B   8   8   JML $8280B4
```

### 88:CC0F

Handle second hit timer.

```asm
; Source    M   X   Instruction       Interpretation
88:CC0F   8   8   LDA #$3C
88:CC11   8   8   STA $35           ; Seed sixty and count the hit update.
88:CC13   8   8   LDA #$13
88:CC15   8   8   JSL $8088A2
88:CC19   8   8   LDA $35
88:CC1B   8   8   BEQ $88:CC28
88:CC1D   8   8   DEC A
88:CC1E   8   8   STA $35
88:CC20   8   8   AND #$03
88:CC22   8   8   BNE $88:CC28
88:CC24   8   8   LDA #$0E
88:CC26   8   8   TRB $11           ; Clear mask every fourth remaining count.
88:CC28   8   8   REP #$20
88:CC2A  16   8   LDA #$D793
88:CC2D  16   8   STA $20           ; Use $D793 for secondary contact.
88:CC2F  16   8   SEP #$20
88:CC31   8   8   JSL $849B03
88:CC35   8   8   JML $8280B4
```

### 88:CC41

Select request or volley.

```asm
; Source    M   X   Instruction       Interpretation
88:CC41   8   8   DEC $33
88:CC43   8   8   BNE $88:CC8B
88:CC45   8   8   JSL $849086
88:CC49   8   8   LSR A
88:CC4A   8   8   BCC $88:CC5D      ; Random low bit clear selects projectiles.
88:CC4C   8   8   JSL $849086
88:CC50   8   8   AND #$01
88:CC52   8   8   TAX
88:CC53   8   8   LDA #$01
88:CC55   8   8   STA $1F40,X       ; A fresh bit chooses $1F40 or $1F41. Set that byte and enter action two.
88:CC58   8   8   LDA #$02
88:CC5A   8   8   STA $02
88:CC5C   8   8   RTS
```

### 88:CC5D

Select volley direction and length.

```asm
; Source    M   X   Instruction       Interpretation
88:CC5D   8   8   JSL $849086
88:CC61   8   8   AND #$40
88:CC63   8   8   STA $3D           ; Retain random bit 6.
88:CC65   8   8   JSL $849086
88:CC69   8   8   ASL A
88:CC6A   8   8   BCC $88:CC7C      ; New draw bit 7 clear chooses short volley.
88:CC6C   8   8   LDA #$06
88:CC6E   8   8   STA $02
88:CC70   8   8   LDA #$3F
88:CC72   8   8   STA $38           ; Begin long volley at index 63.
88:CC74   8   8   LDA #$3C
88:CC76   8   8   STA $33
88:CC78   8   8   STA $1F42         ; Mirror delay sixty.
88:CC7B   8   8   RTS
```

### 88:CC7C

Arm short volley.

```asm
; Source    M   X   Instruction       Interpretation
88:CC7C   8   8   LDA #$04
88:CC7E   8   8   STA $02
88:CC80   8   8   LDA #$08
88:CC82   8   8   STA $38           ; Begin index eight.
88:CC84   8   8   LDA #$1E
88:CC86   8   8   STA $33
88:CC88   8   8   STA $1F42         ; Mirror delay thirty.
88:CC8B   8   8   RTS
```

### 88:CC8C

Wait on linked requests.

```asm
; Source    M   X   Instruction       Interpretation
88:CC8C   8   8   REP #$20
88:CC8E  16   8   LDA $1F40         ; Word read covers both channels. After a hand clears its channel, the same scan can release a higher-address owner. An earlier owner waits until its next update.
88:CC91  16   8   SEP #$20
88:CC93   8   8   BNE $88:CCA2      ; $6B acknowledges at $88:E70A or $88:E710.
88:CC95   8   8   JSL $849086
88:CC99   8   8   AND #$3F
88:CC9B   8   8   CLC
88:CC9C   8   8   ADC #$10
88:CC9E   8   8   STA $33           ; New delay sixteen to 79.
88:CCA0   8   8   STZ $02
88:CCA2   8   8   RTS
```

### 88:CCA3

Time short volley.

```asm
; Source    M   X   Instruction       Interpretation
88:CCA3   8   8   DEC $33
88:CCA5   8   8   BNE $88:CCE6
88:CCA7   8   8   LDA #$10
88:CCA9   8   8   STA $33           ; Reload sixteen before attempting allocation.
88:CCAB   8   8   JSL $828358       ; Return X16.
```

### 88:CCAF

Emit $31.

```asm
; Source    M   X   Instruction       Interpretation
88:CCAF   8  16   BNE $88:CCE6      ; Failure preserves index and delay.
88:CCB1   8  16   INC $0000,X
88:CCB4   8  16   LDA #$31
88:CCB6   8  16   STA $000A,X
88:CCB9   8  16   LDA $3D
88:CCBB   8  16   STA $0011,X
88:CCBE   8  16   LDA $38
88:CCC0   8  16   STA $000B,X       ; Subtype eight down to zero.
88:CCC3   8  16   REP #$20
88:CCC5  16  16   LDA $05
88:CCC7  16  16   STA $0005,X
88:CCCA  16  16   LDA $08
88:CCCC  16  16   CLC
88:CCCD  16  16   ADC #$0010
88:CCD0  16  16   STA $0008,X       ; Position at root Y plus sixteen.
88:CCD3  16  16   SEP #$30
88:CCD5   8   8   DEC $38           ; Only successful shots count. Nine cause underflow and a fresh delay.
88:CCD7   8   8   BPL $88:CCE6
88:CCD9   8   8   JSL $849086
88:CCDD   8   8   AND #$3F
88:CCDF   8   8   CLC
88:CCE0   8   8   ADC #$10
88:CCE2   8   8   STA $33
88:CCE4   8   8   STZ $02
88:CCE6   8   8   SEP #$30
88:CCE8   8   8   RTS
```

### 88:CCE9

Time long volley.

```asm
; Source    M   X   Instruction       Interpretation
88:CCE9   8   8   DEC $33
88:CCEB   8   8   BNE $88:CD2F
88:CCED   8   8   LDA #$03
88:CCEF   8   8   STA $33           ; Reload three before allocation.
88:CCF1   8   8   JSL $828358       ; Return X16.
```

### 88:CCF5

Emit $32.

```asm
; Source    M   X   Instruction       Interpretation
88:CCF5   8  16   BNE $88:CD2D      ; Failure preserves index.
88:CCF7   8  16   INC $0000,X
88:CCFA   8  16   LDA #$32
88:CCFC   8  16   STA $000A,X
88:CCFF   8  16   LDA $38
88:CD01   8  16   LSR A
88:CD02   8  16   STA $000B,X       ; Halve index, yielding subtypes 31 through zero twice each.
88:CD05   8  16   LDA $3D
88:CD07   8  16   STA $0011,X
88:CD0A   8  16   REP #$20
88:CD0C  16  16   LDA $05
88:CD0E  16  16   STA $0005,X
88:CD11  16  16   LDA $08
88:CD13  16  16   CLC
88:CD14  16  16   ADC #$0018
88:CD17  16  16   STA $0008,X       ; Use root Y plus 24.
88:CD1A  16  16   SEP #$20
88:CD1C   8  16   DEC $38           ; 64 successes cause underflow.
88:CD1E   8  16   BPL $88:CD2D
88:CD20   8  16   JSL $849086
88:CD24   8  16   AND #$3F
88:CD26   8  16   CLC
88:CD27   8  16   ADC #$10
88:CD29   8  16   STA $33           ; Delay sixteen to 79.
88:CD2B   8  16   STZ $02
88:CD2D   8  16   SEP #$10
88:CD2F   8   8   RTS
```

### 88:CD30

Dispatch final transition.

```asm
; Source    M   X   Instruction       Interpretation
88:CD30   8   8   LDX $02
88:CD32   8   8   JMP ($CD35,X)     ; Nine local targets.
```

### 88:CD47

Lock for the end sequence.

```asm
; Source    M   X   Instruction       Interpretation
88:CD47   8   8   LDA #$02
88:CD49   8   8   STA $02
88:CD4B   8   8   LDA #$FF
88:CD4D   8   8   STA $00           ; $FF survives reduced actor dispatch.
88:CD4F   8   8   JSL $849F85
88:CD53   8   8   INC $1F13         ; Raise $1F13 through $1F18, $1F1A, $1F3B and $1F31.
88:CD56   8   8   INC $1F14
88:CD59   8   8   INC $1F15
88:CD5C   8   8   INC $1F16
88:CD5F   8   8   INC $1F17
88:CD62   8   8   INC $1F18
88:CD65   8   8   INC $1F1A
88:CD68   8   8   INC $1F3B
88:CD6B   8   8   INC $1F31
88:CD6E   8   8   LDA #$3C
88:CD70   8   8   STA $33           ; Arm sixty.
88:CD72   8   8   LDA #$F6
88:CD74   8   8   LDY #$03
88:CD76   8   8   JSL $80887F
88:CD7A   8   8   JML $8280B4
```

### 88:CD7E

Begin second delay.

```asm
; Source    M   X   Instruction       Interpretation
88:CD7E   8   8   DEC $33
88:CD80   8   8   BNE $88:CDAF
88:CD82   8   8   JSL $849FAD       ; Restore and enter player state $1E. Reached 61 scans after a two-HP hit with weapon $09. The probe ends at the first external read in the callee.
88:CD86   8   8   JSL $849FE6
88:CD8A   8   8   DEC $1F13         ; Lower $1F13 through $1F18 and $1F1A.
88:CD8D   8   8   DEC $1F14
88:CD90   8   8   DEC $1F15
88:CD93   8   8   DEC $1F16
88:CD96   8   8   DEC $1F17
88:CD99   8   8   DEC $1F18
88:CD9C   8   8   DEC $1F1A
88:CD9F   8   8   LDA #$78
88:CDA1   8   8   STA $33           ; Arm 120.
88:CDA3   8   8   LDA #$04
88:CDA5   8   8   STA $02
88:CDA7   8   8   LDA #$F0
88:CDA9   8   8   STA $39           ; Start a periodic 240 timer.
88:CDAB   8   8   JSL $84A311
88:CDAF   8   8   JML $8280B4
```

### 88:CDB3

Prepare final fall.

```asm
; Source    M   X   Instruction       Interpretation
88:CDB3   8   8   DEC $33
88:CDB5   8   8   BNE $88:CDD0
88:CDB7   8   8   REP #$20
88:CDB9  16   8   STZ $1A           ; Clear velocities and install $D793.
88:CDBB  16   8   STZ $1C
88:CDBD  16   8   LDA #$D793
88:CDC0  16   8   STA $20
88:CDC2  16   8   SEP #$20
88:CDC4   8   8   LDA #$40
88:CDC6   8   8   STA $1E           ; Gravity $40 is 0.25 pixel per visit squared.
88:CDC8   8   8   LDA #$FF
88:CDCA   8   8   STA $2F
88:CDCC   8   8   LDA #$06
88:CDCE   8   8   STA $02
88:CDD0   8   8   JSR $CEB4         ; Run both local services. Independent fall t0 starts at (128,62), +$33=1. The two entrance programs supply the floor.
88:CDD3   8   8   JSR $CEC1
88:CDD6   8   8   JML $8280B4
```

### 88:CDDA

First floor test.

```asm
; Source    M   X   Instruction       Interpretation
88:CDDA   8   8   JSL $8281E8       ; $8281E8 subtracts gravity from vertical velocity before moving.
88:CDDE   8   8   JSL $8491BE
88:CDE2   8   8   LDA $2B
88:CDE4   8   8   AND #$04
88:CDE6   8   8   BEQ $88:CDF5      ; Require bit 2.
88:CDE8   8   8   LDA #$08
88:CDEA   8   8   STA $02
88:CDEC   8   8   REP #$20
88:CDEE  16   8   LDA #$0200
88:CDF1  16   8   STA $1C           ; Rebound at +2. At t31 Y is 181. The apex is 174 at t39. With neither map update Y reaches 257 at t39.
88:CDF3  16   8   SEP #$20
88:CDF5   8   8   JSR $CEB4
88:CDF8   8   8   JSR $CEC1
88:CDFB   8   8   JML $8280B4
```

### 88:CDFF

Second floor test.

```asm
; Source    M   X   Instruction       Interpretation
88:CDFF   8   8   JSL $8281E8
88:CE03   8   8   JSL $8491BE
88:CE07   8   8   LDA $2B
88:CE09   8   8   AND #$04
88:CE0B   8   8   BEQ $88:CE15      ; Wait for floor bit.
88:CE0D   8   8   LDA #$0A
88:CE0F   8   8   STA $02
88:CE11   8   8   LDA #$3C
88:CE13   8   8   STA $33           ; Arm sixty. At t45 Y is 181 plus 64 subpixels. The $D793 box is wide enough for either entrance program on its own.
88:CE15   8   8   JSR $CEB4
88:CE18   8   8   JSR $CEC1
88:CE1B   8   8   JML $8280B4
```

### 88:CE1F

Wait before closing request.

```asm
; Source    M   X   Instruction       Interpretation
88:CE1F   8   8   DEC $33
88:CE21   8   8   BNE $88:CE2D
88:CE23   8   8   LDA #$0C
88:CE25   8   8   STA $02           ; Advance on expiry.
88:CE27   8   8   LDA #$21
88:CE29   8   8   JSL $8088CD
88:CE2D   8   8   JSR $CEB4
88:CE30   8   8   JSR $CEC1
88:CE33   8   8   JML $8280B4
```

### 88:CE37

Submit closing request.

```asm
; Source    M   X   Instruction       Interpretation
88:CE37   8   8   LDA #$0E
88:CE39   8   8   STA $02
88:CE3B   8   8   LDA #$80
88:CE3D   8   8   STA $0000
88:CE40   8   8   LDA #$50
88:CE42   8   8   STA $0002
88:CE45   8   8   LDA #$58
88:CE47   8   8   STA $0004
88:CE4A   8   8   LDA #$30
88:CE4C   8   8   STA $0006
88:CE4F   8   8   LDA #$1E
88:CE51   8   8   STA $0008         ; Same scratch layout, final byte $1E.
88:CE54   8   8   JSL $83F74A       ; At t106 try $2A once. On success its argument is $1E and $1F2C now has bit seven set.
88:CE58   8   8   JSR $CEC1
88:CE5B   8   8   JSR $CEB4
88:CE5E   8   8   JML $8280B4
```

### 88:CE62

Advance fortress progression.

```asm
; Source    M   X   Instruction       Interpretation
88:CE62   8   8   LDA $1F2C
88:CE65   8   8   BMI $88:CE81      ; Wait for sign clear. With a full pool and an initially clear sign, progress becomes four on t107. A previously set sign still holds after failure.
88:CE67   8   8   LDA #$10
88:CE69   8   8   STA $02
88:CE6B   8   8   LDA #$04
88:CE6D   8   8   STA $1F7B         ; Write four to $1F7B.
88:CE70   8   8   STZ $00CB         ; Clear $CB through $CD, set $CA=$3F and clear $C9.
88:CE73   8   8   STZ $00CC
88:CE76   8   8   STZ $00CD
88:CE79   8   8   LDA #$3F
88:CE7B   8   8   STA $00CA
88:CE7E   8   8   STZ $00C9
88:CE81   8   8   JSR $CEB4
88:CE84   8   8   JSR $CEC1
88:CE87   8   8   JML $8280B4
```

### 88:CE8B

Ramp three global bytes.

```asm
; Source    M   X   Instruction       Interpretation
88:CE8B   8   8   LDA $0B9C
88:CE8E   8   8   LSR A
88:CE8F   8   8   BCC $88:CEAA      ; Advance on odd ticks.
88:CE91   8   8   LDA $00CB
88:CE94   8   8   CMP #$1F
88:CE96   8   8   BEQ $88:CEAA      ; Hold at 31.
88:CE98   8   8   INC A
88:CE99   8   8   STA $00CB
88:CE9C   8   8   STA $00CC
88:CE9F   8   8   STA $00CD         ; Mirror increment to $CB,$CC,$CD.
88:CEA2   8   8   CMP #$18
88:CEA4   8   8   BNE $88:CEAA
88:CEA6   8   8   JSL $84A014       ; At 24 install player state $34. The no-window path reaches this call on t155 with clock parity aligned to the fall visit.
88:CEAA   8   8   JSR $CEC1
88:CEAD   8   8   JSR $CEB4
88:CEB0   8   8   JML $8280B4
```

### 88:CEB4

Periodic request.

```asm
; Source    M   X   Instruction       Interpretation
88:CEB4   8   8   DEC $39
88:CEB6   8   8   BNE $88:CEC0
88:CEB8   8   8   LDA #$F0
88:CEBA   8   8   STA $39           ; Reload 240 at zero.
88:CEBC   8   8   JSL $84A311
88:CEC0   8   8   RTS
```

### 88:CEC1

Prepare repeated service.

```asm
; Source    M   X   Instruction       Interpretation
88:CEC1   8   8   REP #$20
88:CEC3  16   8   LDA #$FFE0
88:CEC6  16   8   STA $0000         ; Two words -32.
88:CEC9  16   8   STA $0002
88:CECC  16   8   LDA #$003F
88:CECF  16   8   STA $0004         ; Two words 63.
88:CED2  16   8   STA $0006
88:CED5  16   8   SEP #$20
88:CED7   8   8   LDA #$07
88:CED9   8   8   STA $0008         ; Final byte seven.
88:CEDC   8   8   JSL $84A4C6
88:CEE0   8   8   RTS
```

### 88:CEE1

Choose guard or short wait.

```asm
; Source    M   X   Instruction       Interpretation
88:CEE1   8   8   JSL $849086
88:CEE5   8   8   AND #$0F
88:CEE7   8   8   CMP #$06
88:CEE9   8   8   LDA #$0E
88:CEEB   8   8   BCC $88:CEEF      ; Random nibble zero through five chooses wait, rest choose guard.
88:CEED   8   8   LDA #$08
88:CEEF   8   8   STA $02
88:CEF1   8   8   STZ $03           ; Clear nested state.
88:CEF3   8   8   RTS
```

### 88:CEF4

Forced approach test.

```asm
; Source    M   X   Instruction       Interpretation
88:CEF4   8   8   STZ $3D
88:CEF6   8   8   REP #$20
88:CEF8  16   8   LDA $0BAD
88:CEFB  16   8   CMP #$0040
88:CEFE  16   8   BCS $88:CF09      ; Only player X at least 64 uses weighted choice.
88:CF00  16   8   SEP #$20
88:CF02   8   8   LDA #$02
88:CF04   8   8   STA $02           ; Otherwise force action two.
88:CF06   8   8   STZ $03
88:CF08   8   8   RTS
```

### 88:CF09

Weighted attack selector.

```asm
; Source    M   X   Instruction       Interpretation
88:CF09  16   8   LDA $0BAD
88:CF0C  16   8   SEC
88:CF0D  16   8   SBC $05
88:CF0F  16   8   BCS $88:CF15
88:CF11  16   8   EOR #$FFFF
88:CF14  16   8   INC A
88:CF15  16   8   CMP #$0050
88:CF18  16   8   SEP #$20
88:CF1A   8   8   ROL $3D           ; Rotate in absolute horizontal separation at least 80.
88:CF1C   8   8   REP #$20
88:CF1E  16   8   LDA #$00A8
88:CF21  16   8   CMP $0BB0
88:CF24  16   8   SEP #$20
88:CF26   8   8   ROL $3D           ; Rotate in player Y at most 168. First flag weighs two.
88:CF28   8   8   LDA $3D
88:CF2A   8   8   ASL A
88:CF2B   8   8   ADC $3D
88:CF2D   8   8   CLC
88:CF2E   8   8   ADC #$02
88:CF30   8   8   TAX               ; X equals three times bucket plus two.
88:CF31   8   8   LDY #$02
88:CF33   8   8   JSL $849086
88:CF37   8   8   AND #$0F
88:CF39   8   8   SEC
88:CF3A   8   8   SBC $D7A9,X       ; Assuming DBR $86 from $80801B, subtract weights in reverse until borrow or Y zero.
88:CF3D   8   8   BCC $88:CF43
88:CF3F   8   8   DEX
88:CF40   8   8   DEY
88:CF41   8   8   BNE $88:CF39
88:CF43   8   8   TYA
88:CF44   8   8   ASL A
88:CF45   8   8   STA $02           ; For actions 0,2,4 the nibble counts by row are (2,6,8), (7,9,0), (6,1,9), (5,9,2).
88:CF47   8   8   STZ $03
88:CF49   8   8   RTS
```

### 80:D36B

Identify parallel effect pool.

```asm
; Source    M   X   Instruction       Interpretation
80:D36B   8   8   LDA $0A
80:D36D   8   8   ASL A
80:D36E   8   8   TAX
80:D36F   8   8   JSR ($F3CF,X)     ; Twice $43 indexes $F455.
```

### 80:F59A

Effect bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F59A   8   8   JSL $88CF4A       ; Call $43 controller.
80:F59E   8   8   RTS
```

### 80:FA85

First linked actor.

```asm
; Source    M   X   Instruction       Interpretation
80:FA85   8   8   JSL $82C833       ; Call $26.
80:FA89   8   8   RTS
```

### 80:FBDE

Linked pair.

```asm
; Source    M   X   Instruction       Interpretation
80:FBDE   8   8   JSL $88E53F       ; Both subtype values enter here.
80:FBE2   8   8   RTS
```

### 82:C833

Identify $26 signals.

```asm
; Source    M   X   Instruction       Interpretation
82:C833   8   8   LDX $01
82:C835   8   8   JMP ($C838,X)     ; Use own +$01.
```

### 82:C88B

Entrance dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
82:C88B   8   8   LDX $02
82:C88D   8   8   JSR ($C894,X)     ; First word chooses the reader.
82:C890   8   8   JMP $80B4
```

### 82:C89A

Receive signal from $65.

```asm
; Source    M   X   Instruction       Interpretation
82:C89A   8   8   LDA $1F3F
82:C89D   8   8   BEQ $82:C8B3      ; Nonzero $1F3F advances introduction.
82:C89F   8   8   JSL $849FE6
82:C8A3   8   8   LDA #$02
82:C8A5   8   8   STA $02
82:C8A7   8   8   LDA #$05
82:C8A9   8   8   JSL $848F07
82:C8AD   8   8   LDA #$7E
82:C8AF   8   8   JSL $8088A2
82:C8B3   8   8   RTS
```

### 82:D036

Closing dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
82:D036   8   8   LDX $02
82:D038   8   8   JSR ($D043,X)     ; State two contains countdown.
82:D03B   8   8   LDA $3B
82:D03D   8   8   BNE $82:D042
82:D03F   8   8   JMP $80B4
```

### 82:D06D

Check closing timer.

```asm
; Source    M   X   Instruction       Interpretation
82:D06D   8   8   JSL $848EEA
82:D071   8   8   LDA $35
82:D073   8   8   BNE $82:D0AF      ; A pending count bypasses motion.
```

### 82:D0CF

Release original controller.

```asm
; Source    M   X   Instruction       Interpretation
82:D0CF   8   8   DEC $35
82:D0D1   8   8   BNE $82:D0E6      ; Require timer zero.
82:D0D3   8   8   STZ $0BD8
82:D0D6   8   8   STZ $1F0C
82:D0D9   8   8   JSL $849FFE
82:D0DD   8   8   LDA #$00
82:D0DF   8   8   STA $1F3F         ; Clear shared latch.
82:D0E2   8   8   JSL $828398       ; Clear actor header.
82:D0E6   8   8   RTS
```

### 88:E53F

Locate paired actor dispatcher.

```asm
; Source    M   X   Instruction       Interpretation
88:E53F   8   8   LDX $01
88:E541   8   8   JMP ($E544,X)     ; Both $6B subtypes use this table.
```

### 88:E5BE

Negative subtype channel.

```asm
; Source    M   X   Instruction       Interpretation
88:E5BE   8   8   LDA $0B
88:E5C0   8   8   BPL $88:E5D0
88:E5C2   8   8   LDA $1F41         ; Nonzero $1F41 requests action six.
88:E5C5   8   8   BEQ $88:E5DE
88:E5C7   8   8   LDA #$06
88:E5C9   8   8   STA $01
88:E5CB   8   8   STZ $02
88:E5CD   8   8   JMP $E807
```

### 88:E5D0

Other channel.

```asm
; Source    M   X   Instruction       Interpretation
88:E5D0   8   8   LDA $1F40         ; Nonzero $1F40 requests same action.
88:E5D3   8   8   BEQ $88:E5DE
88:E5D5   8   8   LDA #$06
88:E5D7   8   8   STA $01
88:E5D9   8   8   STZ $02
88:E5DB   8   8   JMP $E807
```

### 88:E706

Acknowledge negative subtype.

```asm
; Source    M   X   Instruction       Interpretation
88:E706   8   8   LDA $0B
88:E708   8   8   BPL $88:E710
88:E70A   8   8   STZ $1F41         ; Clear $1F41.
88:E70D   8   8   JMP $E807
```

### 88:E710

Acknowledge other subtype.

```asm
; Source    M   X   Instruction       Interpretation
88:E710   8   8   STZ $1F40         ; Clear $1F40.
88:E713   8   8   JMP $E807
```

### 88:E822

Observe terminal signal.

```asm
; Source    M   X   Instruction       Interpretation
88:E822   8   8   LDA $1F3F
88:E825   8   8   BMI $88:E82F      ; Negative $1F3F diverts to final sequence.
88:E827   8   8   JSL $849B03
88:E82B   8   8   JML $8280B4
```

### 88:CF4A

Follow $43 states that release the three waits.

```asm
; Source    M   X   Instruction       Interpretation
88:CF4A   8   8   LDX $01
88:CF4C   8   8   JMP ($CF4F,X)     ; Effect +$01 indexes word table.
```

### 88:CF5F

Initialize zero subtype.

```asm
; Source    M   X   Instruction       Interpretation
88:CF5F   8   8   STZ $18
88:CF61   8   8   LDA #$3E
88:CF63   8   8   STA $16
88:CF65   8   8   LDA $0B
88:CF67   8   8   BNE $88:CF92      ; Nonzero takes sign test.
88:CF69   8   8   LDA #$2B
88:CF6B   8   8   STA $11
88:CF6D   8   8   LDA #$00
88:CF6F   8   8   JSL $848F07
88:CF73   8   8   REP #$20
88:CF75  16   8   LDA #$0080
88:CF78  16   8   STA $05
88:CF7A  16   8   LDA #$00C4
88:CF7D  16   8   STA $08           ; Start at Y=196 with upward velocity one.
88:CF7F  16   8   LDA #$0100
88:CF82  16   8   STA $1C
88:CF84  16   8   SEP #$20
88:CF86   8   8   LDA #$02
88:CF88   8   8   STA $01           ; Enter wait.
88:CF8A   8   8   LDA #$06
88:CF8C   8   8   STA $12
88:CF8E   8   8   JML $8280B4
```

### 88:CF92

Select positive subtype.

```asm
; Source    M   X   Instruction       Interpretation
88:CF92   8   8   BMI $88:CFB8      ; Negative branches to other sequence.
88:CF94   8   8   LDA #$2D
88:CF96   8   8   STA $11
88:CF98   8   8   LDA #$03
88:CF9A   8   8   JSL $848F07
88:CF9E   8   8   REP #$20
88:CFA0  16   8   LDA #$003E
88:CFA3  16   8   STA $08
88:CFA5  16   8   LDA #$0080
88:CFA8  16   8   STA $05
88:CFAA  16   8   SEP #$20
88:CFAC   8   8   LDA #$06
88:CFAE   8   8   STA $01           ; Subtype one selects six.
88:CFB0   8   8   LDA #$04
88:CFB2   8   8   STA $12
88:CFB4   8   8   JML $8280B4
```

### 88:CFB8

Prepare negative subtype.

```asm
; Source    M   X   Instruction       Interpretation
88:CFB8   8   8   LDA #$29
88:CFBA   8   8   STA $11
88:CFBC   8   8   LDA #$01
88:CFBE   8   8   JSL $848F07
88:CFC2   8   8   REP #$10
88:CFC4   8  16   LDY #$0080
88:CFC7   8  16   STY $05
88:CFC9   8  16   LDY #$003E
88:CFCC   8  16   STY $08
88:CFCE   8  16   LDY #$01EA
88:CFD1   8  16   JSL $828011       ; Pass Y=$01EA in X16.
88:CFD5   8  16   LDA #$08
88:CFD7   8  16   STA $01           ; Select state eight.
88:CFD9   8  16   LDA #$04
88:CFDB   8  16   STA $12
88:CFDD   8  16   LDA #$46
88:CFDF   8  16   JSL $8088CD
88:CFE3   8  16   JML $8280B4
```

### 88:CFE7

Wait for phase $0E signal.

```asm
; Source    M   X   Instruction       Interpretation
88:CFE7   8   8   LDA $1F3F
88:CFEA   8   8   BEQ $88:CFF4
88:CFEC   8   8   LDA #$04
88:CFEE   8   8   STA $01
88:CFF0   8   8   LDA #$9C
88:CFF2   8   8   STA $1A           ; Set 156.
88:CFF4   8   8   JML $8280B4
```

### 88:CFF8

Release first wait.

```asm
; Source    M   X   Instruction       Interpretation
88:CFF8   8   8   JSL $82825D       ; Rise one per visit.
88:CFFC   8   8   DEC $1A
88:CFFE   8   8   BNE $88:D007
88:D000   8   8   LDA #$0A
88:D002   8   8   STA $01
88:D004   8   8   STZ $1F3F         ; Clear handshake after countdown.
88:D007   8   8   JML $8280B4
```

### 88:D00B

Release third wait.

```asm
; Source    M   X   Instruction       Interpretation
88:D00B   8   8   JSL $848EEA
88:D00F   8   8   LDA $0F
88:D011   8   8   BPL $88:D01A      ; Hold for negative marker.
88:D013   8   8   LDA #$0C
88:D015   8   8   STA $01
88:D017   8   8   STZ $1F3F         ; Clear handshake.
88:D01A   8   8   JML $8280B4
```

### 88:D01E

Count four 32-visit intervals.

```asm
; Source    M   X   Instruction       Interpretation
88:D01E   8   8   LDA $0F
88:D020   8   8   BPL $88:D056      ; Wait for marker first.
88:D022   8   8   DEC $1A
88:D024   8   8   BNE $88:D052
88:D026   8   8   LDA #$20
88:D028   8   8   STA $1A
88:D02A   8   8   LDA #$F0
88:D02C   8   8   CLC
88:D02D   8   8   ADC $1B
88:D02F   8   8   REP #$30
88:D031  16  16   AND #$00FF
88:D034  16  16   ASL A
88:D035  16  16   TAY
88:D036  16  16   JSL $828011
88:D03A  16  16   SEP #$30
88:D03C   8   8   INC $1B           ; Count interval.
88:D03E   8   8   LDA $1B
88:D040   8   8   CMP #$04
88:D042   8   8   BCC $88:D052
88:D044   8   8   LDA #$0E
88:D046   8   8   STA $01
88:D048   8   8   STZ $1F3F         ; Clear handshake on fourth.
88:D04B   8   8   LDA #$0D
88:D04D   8   8   JSL $848F07
88:D051   8   8   RTL
```

### 88:D052

Intermediate return.

```asm
; Source    M   X   Instruction       Interpretation
88:D052   8   8   JML $8280B4       ; Camera-relative finish.
```

### 88:D056

Start intervals.

```asm
; Source    M   X   Instruction       Interpretation
88:D056   8   8   JSL $848EEA
88:D05A   8   8   LDA $0F
88:D05C   8   8   BPL $88:D064
88:D05E   8   8   LDA #$20
88:D060   8   8   STA $1A           ; Set 32 and clear completed count.
88:D062   8   8   STZ $1B
88:D064   8   8   JML $8280B4
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/bosses/X1.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/JediSigma.cs`
- `docs/parity/native-code/x1/x1-stage-route.md`
- `XSharp/Engine/Entities/Enemies/Bosses/Sigma/WolfSigma.cs`
- `docs/parity/native-code/x1/x1-actor-6b.md`
- `docs/parity/native-code/x1/x1-pool-f3cf-43.md`
- `docs/parity/native-code/x1/x1-shared-84a014.md`
- `docs/parity/native-code/x1/x1-capsule.md`
- `docs/parity/native-code/x2/x2-shared-2ad674.md`
- `docs/parity/native-code/x3/x3-event-20.md`
- `tools/parity/native_map_programs.py`
- `tools/parity/test_x1_sigma_handoff.py`

## Open questions

- The tests drive $80:D267 through the two actor scans, DBR $86, M8/X8, D=0 before the walkers, and hold $1F19 nonzero. Each visit starts with empty presentation counts and clear player contact. Combat time, live resource pressure, text and worker completion still require a movie. A command hook at $80:87A2 records only the CPU selector.
- Capacity controls use occupied words with zero low bytes so unrelated slots have no update code. Live-header controls stop before the other regular slots. A failed $6B allocation holds the corresponding attack request in this cohort. A lethal weapon still exits that wait. Whether a real encounter can produce the same shortage remains open.
- JediSigma.OnDying selects DYING. WolfSigma has no local controller. Check the shared $65 slot, the first worker deadline, the hand order and the $2A allocation branch when implementing the handoff in XSharp. The last live defeat probe stops at $84:9FBF. Falling and the ramp use an independent late state with no cartridge response assumed.
- X2 x2-shared-2ad674 documents a replacement $5E, palette status four and variant five. X3 x3-event-20 traces a conditional $5E to $5F to $60 chain and dynamic event $20. Their final timing needs separate comparisons. The X1 form change here preserves D and ID $65.
