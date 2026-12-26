# X3 — Blizzard Buffalo projectile $20, ordinary ice and beam

X3 USA B226F7EC59283B05C1E276E2F433893F45027CAC matches the reviewed ice and beam test spans, including the entire $08:9E73..A0D6 beam tail. DBR $06 follows the setup at $00:8038. Projectile table $F8D8 has no direct stage family. Its owner is family 3 ID $52, placed at stage $02 event 124 (6048,880) and stage $0C event 75 (3456,1152), both parameter 0. The body allocates ID $20 with variant 0 or 2. Only ordinary shots consume a live count and retire it on normal cleanup. Shattering is deferred by one dispatch, while owner defeat forces immediate shard removal. Beam phase changes precede the common window and player checks. A body hold timeout is independent of allocation success.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Projectile DP | +$00 | 1 | Active header. Beam sets bit 6, while selective dispatch tests bit 7. | `03:CE6F`, `80:DC83`, `08:9D59` |
| Projectile DP | +$01 | 1 | Main state 0 initializes, 2 updates, 4 disposes. Three other words alias 2. | `03:CE77`, `08:9CE6`, `08:9D42`, `08:9D71`, `08:9E3E`, `08:9F4B` |
| Projectile DP | +$02 | 1 | Shard flight 0, embedded 2, forced cleanup 1. Beam startup 0, expansion 2, hold 4, retraction 6. | `08:9D44`, `08:9D92`, `08:9D97`, `08:9E12`, `08:9E40`, `08:9E73`, `08:9EAC`, `08:9EFB`, `08:9F00`, `08:9F52` |
| Projectile DP | +$05 | 2 | Integer X. Beam tail and ordinary launch position. Adjacent +$04 fraction survives integer writes. | `03:CE29`, `03:CE50`, `08:9D10`, `08:9DE2`, `08:9F29` |
| Projectile DP | +$08 | 2 | Integer Y. Ordinary aim starts 20 above the body. Beam copies owner height. | `03:CE59`, `03:CE98`, `08:9DFD`, `08:9F6B` |
| Projectile DP | +$0A | 1 | ID $20 in the projectile pool. | `03:CE74`, `80:DCB9` |
| Projectile DP | +$0F | 1 | Sequence marker. Bit 7 gates beam extension and the second embedded sequence. | `08:9E1B`, `08:9EA6` |
| Projectile DP | +$11 | 1 | Bit 6 selects right-facing motion and beam interval orientation. Wall impacts may change it. | `03:CE8C`, `08:9DD1`, `08:9DD9`, `08:9ED5`, `08:9F93`, `08:A044` |
| Projectile DP | +$1A | 2 | Ordinary bias becomes signed 8.8 X speed. Beam stores integer leading X. | `03:CE67`, `08:9D13`, `08:9D1E`, `08:9D53`, `08:9EB2`, `08:9EE8` |
| Projectile DP | +$1C | 2 | Ordinary upward speed in 8.8 units. | `08:9D0A` |
| Projectile DP | +$1E | 2 | Ordinary acceleration bytes Y=$40 and X=0. | `08:9D24`, `08:9D26` |
| Projectile DP | +$20 | 2 | Near descriptor pair address in bank $06. Flight $EE55, floor $EE5F, side $EE69 and beam $EE73. | `08:9D05`, `08:9E02`, `08:9DE7`, `08:9D4F` |
| Projectile DP | +$22 | 4 | Prior integer X and Y recorded by normal sweep only. | `80:DCAD`, `80:DCB1` |
| Projectile DP | +$26 | 1 | Contact value 3 ordinary, 2 beam. Beam checks the player separately. | `08:9D34`, `08:9D69` |
| Projectile DP | +$27 | 1 | Ordinary HP 6. Beam starts at 9 but writes 32 before every active weapon check. | `08:9D38`, `08:9D6D`, `08:9E84` |
| Projectile DP | +$28 | 1 | Response row 2 overrides the allocator default 3. | `02:D8FC`, `08:9D2C`, `08:9D5D` |
| Projectile DP | +$2B | 1 | Bits 0 and 1 indicate sides. Floor bit 2 takes precedence. | `08:9DBF` |
| Projectile DP | +$30 | 1 | Cleared before active collision processing. | `08:9D28`, `08:9D7C` |
| Projectile DP | +$36 | 1 | Variant byte offset 0 shard, 2 beam. | `03:CE3A`, `03:CE15`, `08:9CF7`, `08:9D7E`, `08:9F4E` |
| Projectile DP | +$37 | 1 | Embedded selector transition latch. | `08:9E0E`, `08:9E17`, `08:9E1F` |
| Projectile DP | +$38 | 2 | Body direct-page address for overlap and live-count updates. | `03:CE9C`, `08:9E2A`, `08:9F60` |
| Projectile DP | +$3A | 1 | First embedded sequence, incremented once for its successor. | `08:9DED`, `08:9E08`, `08:9E21` |
| Body DP | +$39 | 1 | Beam hold timer initialized before allocation. | `03:CCFF`, `03:CD16` |
| Body DP | +$3A | 1 | Throw counter decremented after an attempt. Index the bias with the previous count minus one. | `03:CBE8`, `03:CE5C` |
| Body DP | +$3B | 1 | Count ordinary successes. Normal shatter decrements through the owner link on the next dispatch. | `03:CE3D`, `08:9F62` |
| Low WRAM | $1F54 | 1 | Body defeat value 4 forces a shard exit or cancels beam startup. | `08:9D87`, `08:9E9A` |
| Low WRAM | $1F56 | 1 | Owner command 2 sustains extension or hold. | `08:9EC3`, `08:9F03` |
| Low WRAM | $1FAE | 1 | Stage $0C switches both beam room limits. | `08:9ECC`, `08:9F0D` |
| Low WRAM | $1E89 | 1 | Nonzero shake breaks an embedded shard. | `08:9E34` |
| WRAM | $7FCD90 | 1 | Freeze latch set before requesting role 4. | `08:A034`, `08:A072`, `01:D0C0`, `01:D0DE` |
| Bank $06 | $EE81 | 8 | Word pairs for lower ($1700,$0D00) and upper ($1900,$0F00) limits. | `08:9EEA`, `08:9EEF`, `08:9F2B`, `08:9F30` |
| Effect $1C DP | +$0B | 1 | Role byte 2 for the endpoint or 4 for player freeze. | `08:A0CB`, `08:A0A0`, `01:CFB7` |
| Effect $1C DP | +$1A | 2 | Beam address supplied to both roles. The endpoint reads it, while freeze follows the player. | `08:A0A6`, `08:A0D1`, `01:D027` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F918` | `D9 F9` | `80` | `80:F9D9` | `80:DCBD` | Word for ID $20 at table offset $40. |
| `80:F9DA` | `E6 9C 08` | encoded | `08:9CE6` | `80:F9D9` | Long target for ID $20. |
| `08:9CEB` | `F7 9C` | `08` | `08:9CF7` | `08:9CE8` | Main state offset $00. |
| `08:9CED` | `7C 9D` | `08` | `08:9D7C` | `08:9CE8` | Main state offset $02. |
| `08:9CEF` | `4E 9F` | `08` | `08:9F4E` | `08:9CE8` | Main state offset $04. |
| `08:9CF1` | `7C 9D` | `08` | `08:9D7C` | `08:9CE8` | Main state offset $06. |
| `08:9CF3` | `7C 9D` | `08` | `08:9D7C` | `08:9CE8` | Main state offset $08. |
| `08:9CF5` | `7C 9D` | `08` | `08:9D7C` | `08:9CE8` | Main state offset $0A. |
| `08:9CFC` | `00 9D` | `08` | `08:9D00` | `08:9CF9` | Initialization variant offset $00. |
| `08:9CFE` | `47 9D` | `08` | `08:9D47` | `08:9CF9` | Initialization variant offset $02. |
| `08:9D83` | `87 9D` | `08` | `08:9D87` | `08:9D80` | Update variant offset $00. |
| `08:9D85` | `73 9E` | `08` | `08:9E73` | `08:9D80` | Update variant offset $02. |
| `08:9D48` | `6B 9F` | `08` | `08:9F6B` | `08:9D47` | Initialize beam window. |
| `08:9D74` | `AC A0` | `08` | `08:A0AC` | `08:9D73` | Request the initial beam effect. |
| `08:9D3D` | `67 B9 04` | encoded | `04:B967` | `08:9D3C` | Ordinary sequence setup. |
| `08:9D79` | `67 B9 04` | encoded | `04:B967` | `08:9D78` | Beam sequence setup. |
| `08:9DB3` | `B7 9D` | `08` | `08:9DB7` | `08:9D99` | Ordinary phase offset 0. |
| `08:9DB5` | `17 9E` | `08` | `08:9E17` | `08:9D99` | Ordinary phase offset 2. |
| `08:9E92` | `9A 9E` | `08` | `08:9E9A` | `08:9E75` | Beam phase offset 0. |
| `08:9E94` | `C3 9E` | `08` | `08:9EC3` | `08:9E75` | Beam phase offset 2. |
| `08:9E96` | `03 9F` | `08` | `08:9F03` | `08:9E75` | Beam phase offset 4. |
| `08:9E98` | `0B 9F` | `08` | `08:9F0B` | `08:9E75` | Beam phase offset 6. |
| `08:9D9D` | `74 CB 04` | encoded | `04:CB74` | `08:9D9C` | Weapon scan. |
| `08:9DA3` | `31 CB 04` | encoded | `04:CB31` | `08:9DA2` | Player contact. |
| `08:9DAC` | `36 D6 02` | encoded | `02:D636` | `08:9DAB` | Camera gate. |
| `08:9DB0` | `4A B9 04` | encoded | `04:B94A` | `08:9DAF` | Sequence tick. |
| `08:9DB8` | `F8 D6 02` | encoded | `02:D6F8` | `08:9DB7` | Integrate with acceleration. |
| `08:9DBC` | `F7 C0 04` | encoded | `04:C0F7` | `08:9DBB` | Resolve terrain. |
| `08:9E2D` | `5C CC 04` | encoded | `04:CC5C` | `08:9E2C` | Overlap with linked owner. |
| `08:9E4F` | `C0 D9 02` | encoded | `02:D9C0` | `08:9E4E` | First of five fragment attempts. |
| `08:9E7D` | `91 9F` | `08` | `08:9F91` | `08:9E7C` | Compute beam bounds. |
| `08:9E80` | `2F A0` | `08` | `08:A02F` | `08:9E7F` | Test player interval. |
| `08:9F57` | `E0 D6 04` | encoded | `04:D6E0` | `08:9F56` | Forced cleanup effect. |
| `08:9F68` | `33 D9 02` | encoded | `02:D933` | `08:9F67` | Release projectile slot. |
| `08:A03D` | `B8 DA 02` | encoded | `02:DAB8` | `08:A03C` | Player vertical interval. |
| `08:A077` | `7C A0` | `08` | `08:A07C` | `08:A076` | Spawn linked freeze effect. |
| `08:A07F` | `59 D8 02` | encoded | `02:D859` | `08:A07E` | Small-slot allocation for role 4. |
| `08:A0AF` | `59 D8 02` | encoded | `02:D859` | `08:A0AE` | Small-slot allocation for role 2. |
| `80:DC66` | `A9 DC` | `80` | `80:DCA9` | `80:DC65` | Ordinary dispatch with snapshot. |
| `80:DC8A` | `B3 DC` | `80` | `80:DCB3` | `80:DC89` | Selective dispatch without snapshot. |
| `03:CE0B` | `DE D8 02` | encoded | `02:D8DE` | `03:CE0A` | Beam allocation. |
| `03:CE32` | `DE D8 02` | encoded | `02:D8DE` | `03:CE31` | Shard allocation. |
| `03:CE11` | `6D CE` | `03` | `03:CE6D` | `03:CE10` | Shared beam constructor. |
| `03:CE38` | `6D CE` | `03` | `03:CE6D` | `03:CE37` | Shared shard constructor. |
| `03:CBE6` | `2F CE` | `03` | `03:CE2F` | `03:CBE5` | Attempt one shard. |
| `03:CD06` | `08 CE` | `03` | `03:CE08` | `03:CD05` | Attempt a beam. |
| `02:D9CE` | `59 D8 02` | encoded | `02:D859` | `02:D9CD` | Small-slot allocation for each fragment. |
| `80:FAD3` | `A1 FC` | `80` | `80:FCA1` | `80:DD24` | Owner word, actor ID $52. |
| `80:FCA2` | `61 C8 03` | encoded | `03:C861` | `80:FCA1` | Blizzard Buffalo body. |
| `80:F55F` | `36 F6` | `80` | `80:F636` | `80:DB1B` | Small object $1C. |
| `80:F637` | `B7 CF 01` | encoded | `01:CFB7` | `80:F636` | Effect $1C entry. |
| `80:F57D` | `7C F6` | `80` | `80:F67C` | `80:DB1B` | Small object $2B. |
| `80:F67D` | `2B FD 02` | encoded | `02:FD2B` | `80:F67C` | Effect $2B entry. |
| `01:CFBE` | `25 D0` | `01` | `01:D025` | `01:CFB9` | Role 2. |
| `01:CFC0` | `77 D0` | `01` | `01:D077` | `01:CFB9` | Role 4. |
| `01:D07C` | `82 D0` | `01` | `01:D082` | `01:D079` | Begin hold. |
| `01:D07E` | `9C D0` | `01` | `01:D09C` | `01:D079` | Wait for marker. |
| `01:D080` | `B6 D0` | `01` | `01:D0B6` | `01:D079` | Monitor hold. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:CFB7

Select the small $1C role.

```asm
; Source    M   X   Instruction       Interpretation
01:CFB7   8   8   LDX $0B
01:CFB9   8   8   JMP ($CFBC,X)     ; Parameter 2 selects the beam endpoint. Parameter 4 selects the freeze controller.
```

### 01:D025

Load the beam link.

```asm
; Source    M   X   Instruction       Interpretation
01:D025   8   8   REP #$30
01:D027  16  16   LDX $1A           ; X16 receives the projectile address from +$1A.
01:D029  16  16   LDA $0011,X
01:D02C  16  16   BIT #$0040
01:D02F  16  16   BEQ $01:D036      ; Facing right adds six pixels.
01:D031  16  16   LDA #$0006
01:D034  16  16   BRA $01:D039
```

### 01:D036

Follow the beam endpoint.

```asm
; Source    M   X   Instruction       Interpretation
01:D036  16  16   LDA #$FFFA
01:D039  16  16   CLC
01:D03A  16  16   ADC $001A,X       ; Add signed offset to the linked leading X.
01:D03D  16  16   STA $05
01:D03F  16  16   LDA $0008,X
01:D042  16  16   STA $08
01:D044  16  16   SEP #$20
01:D046   8  16   LDA $0011,X
01:D049   8  16   EOR #$40
01:D04B   8  16   STA $11
01:D04D   8  16   LDA $0002,X       ; Copy the beam phase.
01:D050   8  16   STA $02
01:D052   8  16   SEP #$10
01:D054   8   8   LDA $02
01:D056   8   8   CMP #$02
01:D058   8   8   BNE $01:D06C      ; Only phase 2 allows admission. Start the linked selector once.
01:D05A   8   8   LDA $03
01:D05C   8   8   BNE $01:D068
01:D05E   8   8   LDA #$01
01:D060   8   8   STA $03
01:D062   8   8   LDA #$0D
01:D064   8   8   JSL $04B967
01:D068   8   8   JML $02D636
```

### 01:D06C

Wait or release the endpoint.

```asm
; Source    M   X   Instruction       Interpretation
01:D06C   8   8   LDA $02
01:D06E   8   8   CMP #$04
01:D070   8   8   BPL $01:D073      ; For normal beam phases, 0 waits while 4 and 6 release.
01:D072   8   8   RTL
```

### 01:D073

Release the endpoint slot.

```asm
; Source    M   X   Instruction       Interpretation
01:D073   8   8   JML $02D928       ; Use the small-slot release tail.
```

### 01:D077

Freeze controller phases.

```asm
; Source    M   X   Instruction       Interpretation
01:D077   8   8   LDX $02
01:D079   8   8   JMP ($D07C,X)     ; This effect uses its own phase, independently of the beam.
```

### 01:D082

Begin player hold.

```asm
; Source    M   X   Instruction       Interpretation
01:D082   8   8   JSL $04D1CA       ; Invoke the shared player service.
01:D086   8   8   LDA #$00
01:D088   8   8   STA $7FCD91       ; Clear both adjacent bytes and select phase 2.
01:D08C   8   8   STA $7FCD92
01:D090   8   8   LDA #$02
01:D092   8   8   STA $02
01:D094   8   8   LDA #$04
01:D096   8   8   JSL $04B967
01:D09A   8   8   BRA $01:D0C6
```

### 01:D09C

Wait for the marker.

```asm
; Source    M   X   Instruction       Interpretation
01:D09C   8   8   LDA $0F
01:D09E   8   8   BPL $01:D0B4      ; A negative status selects phase 4 and loads 30 into $7F:CD91.
01:D0A0   8   8   LDA #$04
01:D0A2   8   8   STA $02
01:D0A4   8   8   LDA #$1E
01:D0A6   8   8   STA $7FCD91
01:D0AA   8   8   LDA #$00
01:D0AC   8   8   STA $7FCD92
01:D0B0   8   8   STZ $1C
01:D0B2   8   8   STZ $1D
01:D0B4   8   8   BRA $01:D0C6
```

### 01:D0B6

Monitor the player and follow the new position.

```asm
; Source    M   X   Instruction       Interpretation
01:D0B6   8   8   LDA $09DA
01:D0B9   8   8   CMP #$1E
01:D0BB   8   8   BNE $01:D0DC      ; Release unless player state is $1E.
01:D0BD   8   8   JSR $D114
01:D0C0   8   8   LDA $7FCD90
01:D0C4   8   8   BEQ $01:D0DC      ; The helper may have cleared the shared latch.
01:D0C6   8   8   REP #$20
01:D0C8  16   8   LDA $09DD
01:D0CB  16   8   STA $05           ; Copy current player X and Y before admission and ticking.
01:D0CD  16   8   LDA $09E0
01:D0D0  16   8   STA $08
01:D0D2  16   8   SEP #$20
01:D0D4   8   8   JSL $02D636
01:D0D8   8   8   JML $04B94A
```

### 01:D0DC

End the freeze.

```asm
; Source    M   X   Instruction       Interpretation
01:D0DC   8   8   LDA #$00
01:D0DE   8   8   STA $7FCD90       ; Clear the latch before requesting the same five fragment roles as the shard.
01:D0E2   8   8   LDA #$02
01:D0E4   8   8   STA $0000
01:D0E7   8   8   LDA #$2B
01:D0E9   8   8   STA $0001
01:D0EC   8   8   LDA #$0F
01:D0EE   8   8   JSL $02D9C0
01:D0F2   8   8   LDA #$10
01:D0F4   8   8   JSL $02D9C0
01:D0F8   8   8   LDA #$11
01:D0FA   8   8   JSL $02D9C0
01:D0FE   8   8   LDA #$12
01:D100   8   8   JSL $02D9C0
01:D104   8   8   LDA #$0E
01:D106   8   8   JSL $02D9C0
01:D10A   8   8   LDA #$2C
01:D10C   8   8   JSL $01802B
01:D110   8   8   JML $02D928       ; Release the effect slot.
```

### 02:D859

Find a small effect slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D859   8  16   REP #$30
02:D85B  16  16   LDX #$1818
02:D85E  16  16   LDA $0000,X       ; Forty word headers at $1818 through $1CF8 with $20 stride.
02:D861  16  16   BEQ $02:D8C1
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18
02:D86C  16  16   BCC $02:D85E
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; Exhausted returns A=1.
02:D872   8  16   RTL
```

### 02:D8C1

Small slot available.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; Set Z, retain the full slot address in X.
02:D8C3   8  16   RTL
```

### 02:D8DE

Find the first free projectile.

```asm
; Source    M   X   Instruction       Interpretation
02:D8DE   8  16   REP #$30
02:D8E0  16  16   LDX #$1318
02:D8E3  16  16   LDA $0000,X
02:D8E6  16  16   BEQ $02:D8F8      ; A zero header word selects the free-slot path.
02:D8E8  16  16   TXA
02:D8E9  16  16   CLC
02:D8EA  16  16   ADC #$0040
02:D8ED  16  16   TAX
02:D8EE  16  16   CPX #$1518
02:D8F1  16  16   BCC $02:D8E3
02:D8F3  16  16   SEP #$20
02:D8F5   8  16   LDA #$01          ; Exhaustion returns M8/X16 with Z clear.
02:D8F7   8  16   RTL
```

### 02:D8F8

Return a free projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8F8  16  16   SEP #$20
02:D8FA   8  16   LDA #$03
02:D8FC   8  16   STA $0028,X       ; Initialize row 3. Both variants override it with row 2.
02:D8FF   8  16   SEP #$22          ; Force Z=1 and M8. X remains the word slot address.
02:D901   8  16   RTL
```

### 02:D933

Release projectile.

```asm
; Source    M   X   Instruction       Interpretation
02:D933   8   8   REP #$20
02:D935  16   8   STZ $00
02:D937  16   8   STZ $02           ; Clears phase as well as the next byte. Other fields, including coordinate fractions, are outside the four cleared words.
02:D939  16   8   STZ $0E
02:D93B  16   8   STZ $2C
02:D93D  16   8   SEP #$20
02:D93F   8   8   RTL
```

### 02:D9C0

Request a fragment in the small pool.

```asm
; Source    M   X   Instruction       Interpretation
02:D9C0   8   8   PHP
02:D9C1   8   8   SEP #$20
02:D9C3   8   8   REP #$10
02:D9C5   8  16   STA $0002         ; Save the role byte and hard-code ID $2B.
02:D9C8   8  16   LDA #$2B
02:D9CA   8  16   STA $0003
02:D9CD   8  16   JSL $02D859
02:D9D1   8  16   BNE $02:DA18      ; Branch directly to failure on exhaustion.
02:D9D3   8  16   LDA #$01
02:D9D5   8  16   STA $0000,X
02:D9D8   8  16   LDA $16
02:D9DA   8  16   STA $0016,X
02:D9DD   8  16   LDA $18
02:D9DF   8  16   STA $0018,X
02:D9E2   8  16   LDA $0000
02:D9E5   8  16   STA $0012,X
02:D9E8   8  16   LDA $0003
02:D9EB   8  16   STA $000A,X       ; Install the ID, parameter and combined orientation.
02:D9EE   8  16   LDA $0002
02:D9F1   8  16   STA $000B,X
02:D9F4   8  16   LDA $0001
02:D9F7   8  16   AND #$C0
02:D9F9   8  16   EOR $11
02:D9FB   8  16   STA $0011,X
02:D9FE   8  16   REP #$20
02:DA00  16  16   STZ $000C
02:DA03  16  16   LDA $05
02:DA05  16  16   STA $0005,X
02:DA08  16  16   LDA $08
02:DA0A  16  16   STA $0008,X
02:DA0D  16  16   SEP #$20
02:DA0F   8  16   LDA $0002
02:DA12   8  16   STX $0002         ; Return the allocated address in scratch $0002.
02:DA15   8  16   PLP
```

### 02:DA16

Fragment success.

```asm
; Source    M   X   Instruction       Interpretation
02:DA16   8   8   CLC               ; Clear carry after restoring flags.
02:DA17   8   8   RTL
```

### 02:DA18

Fragment failure.

```asm
; Source    M   X   Instruction       Interpretation
02:DA18   8  16   PLP               ; Restore flags saved at the request.
```

### 02:DA19

Report failure.

```asm
; Source    M   X   Instruction       Interpretation
02:DA19   8   8   SEC               ; Set carry. The shard caller still attempts subsequent roles.
02:DA1A   8   8   RTL
```

### 02:DAB8

Test vertical proximity to player.

```asm
; Source    M   X   Instruction       Interpretation
02:DAB8   8   8   PHP
02:DAB9   8   8   REP #$20
02:DABB  16   8   TYA
02:DABC  16   8   AND #$00FF
02:DABF  16   8   STA $0000         ; Store Y=26 and twice that value in scratch words 0 and 2.
02:DAC2  16   8   ASL A
02:DAC3  16   8   STA $0002
02:DAC6  16   8   LDA $09E0
02:DAC9  16   8   SEC
02:DACA  16   8   SBC $08
02:DACC  16   8   CLC
02:DACD  16   8   ADC $0000
02:DAD0  16   8   CMP $0002         ; Compare unsigned player Y minus projectile Y plus 26 against 52.
02:DAD3  16   8   BCS $02:DAD8
02:DAD5  16   8   PLP
```

### 02:DAD6

Player inside vertical interval.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD6   8   8   CLC               ; Clear carry.
02:DAD7   8   8   RTL
```

### 02:DAD8

Outside vertical interval.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD8  16   8   PLP               ; Restore saved byte widths.
```

### 02:DAD9

Report vertical rejection.

```asm
; Source    M   X   Instruction       Interpretation
02:DAD9   8   8   SEC               ; Set carry.
02:DADA   8   8   RTL
```

### 03:CBDF

Body throw marker.

```asm
; Source    M   X   Instruction       Interpretation
03:CBDF   8   8   LDA $0F
03:CBE1   8   8   BIT #$40
03:CBE3   8   8   BEQ $03:CBF4      ; Only status bit 6 permits a throw attempt.
03:CBE5   8   8   JSR $CE2F
03:CBE8   8   8   DEC $3A           ; Consume the attempt and advance the body phase even on allocation failure.
03:CBEA   8   8   LDA #$04
03:CBEC   8   8   STA $03
03:CBEE   8   8   LDA #$70
03:CBF0   8   8   JSL $01802B
03:CBF4   8   8   RTS
```

### 03:CCF9

Body beam marker.

```asm
; Source    M   X   Instruction       Interpretation
03:CCF9   8   8   LDA $0F
03:CCFB   8   8   BPL $03:CD15      ; Wait for negative status.
03:CCFD   8   8   LDA #$B4
03:CCFF   8   8   STA $39           ; Start a 180-update hold before trying to allocate.
03:CD01   8   8   LDA #$02
03:CD03   8   8   STA $03
03:CD05   8   8   JSR $CE08         ; Failure still proceeds to the next body sequence.
03:CD08   8   8   LDA #$0D
03:CD0A   8   8   STA $28
03:CD0C   8   8   STA $1F57
03:CD0F   8   8   LDA #$02
03:CD11   8   8   JSL $04B967
03:CD15   8   8   RTS
```

### 03:CD16

Body hold.

```asm
; Source    M   X   Instruction       Interpretation
03:CD16   8   8   DEC $39
03:CD18   8   8   BNE $03:CD15      ; Return until the timer reaches zero, then select phase 4.
03:CD1A   8   8   LDA #$04
03:CD1C   8   8   STA $03
03:CD1E   8   8   LDA #$03
03:CD20   8   8   JSL $04B967
03:CD24   8   8   RTS
```

### 03:CE08

Try a beam projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:CE08   8   8   REP #$10
03:CE0A   8  16   JSL $02D8DE
03:CE0E   8  16   BNE $03:CE2C      ; Failure skips construction.
03:CE10   8  16   JSR $CE6D
03:CE13   8  16   LDA #$02
03:CE15   8  16   STA $0036,X       ; Set variant 2 without incrementing the live shard count.
03:CE18   8  16   LDY #$FFE6
03:CE1B   8  16   LDA $11
03:CE1D   8  16   BIT #$40
03:CE1F   8  16   BEQ $03:CE24
03:CE21   8  16   LDY #$001A
03:CE24   8  16   REP #$21
03:CE26  16  16   TYA
03:CE27  16  16   ADC $05
03:CE29  16  16   STA $0005,X       ; Offset X by -26 or +26 according to body bit 6. Keep body Y.
```

### 03:CE2C

Return from beam allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:CE2C   8  16   SEP #$30          ; Normalize the A8 failure and A16 success paths.
03:CE2E   8   8   RTS
```

### 03:CE2F

Try an ordinary projectile.

```asm
; Source    M   X   Instruction       Interpretation
03:CE2F   8   8   REP #$10
03:CE31   8  16   JSL $02D8DE
03:CE35   8  16   BNE $03:CE6A      ; Failure leaves the live count and slot untouched.
03:CE37   8  16   JSR $CE6D
03:CE3A   8  16   STZ $0036,X       ; Choose variant 0 and increment the owner count once.
03:CE3D   8  16   INC $3B
03:CE3F   8  16   LDY #$FFE0
03:CE42   8  16   LDA $11
03:CE44   8  16   BIT #$40
03:CE46   8  16   BEQ $03:CE4B
03:CE48   8  16   LDY #$0020
03:CE4B   8  16   REP #$21
03:CE4D  16  16   TYA
03:CE4E  16  16   ADC $05
03:CE50  16  16   STA $0005,X       ; Offset X by -32 or +32.
03:CE53  16  16   LDA $08
03:CE55  16  16   SEC
03:CE56  16  16   SBC #$0014
03:CE59  16  16   STA $0008,X       ; Use body Y minus 20.
03:CE5C  16  16   LDA $3A
03:CE5E  16  16   DEC A
03:CE5F  16  16   AND #$0003
03:CE62  16  16   ASL A
03:CE63  16  16   TAY
03:CE64  16  16   LDA $EA97,Y       ; Read bias word at $06:EA97 + 2*((remaining - 1) & 3). Values are +32, 0, -32, -24.
03:CE67  16  16   STA $001A,X
```

### 03:CE6A

Return from ordinary allocation.

```asm
; Source    M   X   Instruction       Interpretation
03:CE6A   8  16   SEP #$30          ; Restore both widths for either outcome.
03:CE6C   8   8   RTS
```

### 03:CE6D

Initialize a shared projectile slot.

```asm
; Source    M   X   Instruction       Interpretation
03:CE6D   8  16   REP #$10
03:CE6F   8  16   INC $0000,X
03:CE72   8  16   LDA #$20
03:CE74   8  16   STA $000A,X       ; Both attacks install the pool-local ID $20.
03:CE77   8  16   STZ $0001,X       ; Reset main state. No explicit phase clear here.
03:CE7A   8  16   LDA $18
03:CE7C   8  16   STA $0018,X
03:CE7F   8  16   LDA $16
03:CE81   8  16   INC A
03:CE82   8  16   STA $0016,X       ; Use the next group after the owner.
03:CE85   8  16   LDA $11
03:CE87   8  16   ORA $38
03:CE89   8  16   CLC
03:CE8A   8  16   ADC #$02
03:CE8C   8  16   STA $0011,X       ; Combine owner attributes and +$38 then add 2.
03:CE8F   8  16   REP #$20
03:CE91  16  16   LDA $05
03:CE93  16  16   STA $0005,X
03:CE96  16  16   LDA $08
03:CE98  16  16   STA $0008,X
03:CE9B  16  16   TDC
03:CE9C  16  16   STA $0038,X       ; Save the 16-bit body DP as owner address.
03:CE9F  16  16   SEP #$20
03:CEA1   8  16   RTS
```

### 08:9CE6

Dispatch the projectile state.

```asm
; Source    M   X   Instruction       Interpretation
08:9CE6   8   8   LDX $01
08:9CE8   8   8   JMP ($9CEB,X)     ; Even offsets 2, 6, 8 and $0A share the update target. State 4 has its own exit.
```

### 08:9CF7

Choose initialization by +$36.

```asm
; Source    M   X   Instruction       Interpretation
08:9CF7   8   8   LDX $36
08:9CF9   8   8   JMP ($9CFC,X)     ; Two word entries use byte offsets 0 and 2.
```

### 08:9D00

Initialize an ordinary shard.

```asm
; Source    M   X   Instruction       Interpretation
08:9D00   8   8   REP #$20
08:9D02  16   8   LDA #$EE55
08:9D05  16   8   STA $20           ; Select the first collision pair at $06:EE55.
08:9D07  16   8   LDA #$0600
08:9D0A  16   8   STA $1C           ; Positive $0600 moves upward at six pixels per update before gravity.
08:9D0C  16   8   LDA $09DD
08:9D0F  16   8   SEC
08:9D10  16   8   SBC $05           ; Take player integer X minus shard X.
08:9D12  16   8   CLC
08:9D13  16   8   ADC $1A           ; Add the supplied pixel bias before multiplying.
08:9D15  16   8   ASL A
08:9D16  16   8   STA $0000
08:9D19  16   8   ASL A
08:9D1A  16   8   CLC
08:9D1B  16   8   ADC $0000
08:9D1E  16   8   STA $1A           ; Store six times that delta modulo $10000 as 8.8 X velocity.
08:9D20  16   8   SEP #$20
08:9D22   8   8   LDA #$40
08:9D24   8   8   STA $1E           ; Vertical acceleration $40. Zero horizontal acceleration.
08:9D26   8   8   STZ $1F
08:9D28   8   8   STZ $30
08:9D2A   8   8   LDA #$02
08:9D2C   8   8   STA $28
08:9D2E   8   8   LDA #$04
08:9D30   8   8   STA $12
08:9D32   8   8   LDA #$03
08:9D34   8   8   STA $26
08:9D36   8   8   LDA #$06
08:9D38   8   8   STA $27           ; Six HP, contact 3, response row 2.
08:9D3A   8   8   LDA #$01
08:9D3C   8   8   JSL $04B967       ; Start sequence 1, then set state 2 and phase zero. No movement on this call.
08:9D40   8   8   LDA #$02
08:9D42   8   8   STA $01
08:9D44   8   8   STZ $02
08:9D46   8   8   RTL
```

### 08:9D47

Initialize a beam.

```asm
; Source    M   X   Instruction       Interpretation
08:9D47   8   8   JSR $9F6B         ; Reset the horizontal window before setting the beam parameters.
08:9D4A   8   8   REP #$20
08:9D4C  16   8   LDA #$EE73
08:9D4F  16   8   STA $20
08:9D51  16   8   LDA $05
08:9D53  16   8   STA $1A           ; Use +$1A as a world X endpoint, initially the anchor.
08:9D55  16   8   SEP #$20
08:9D57   8   8   LDA #$40
08:9D59   8   8   TSB $00           ; Set bit 6 of the header.
08:9D5B   8   8   LDA #$02
08:9D5D   8   8   STA $28
08:9D5F   8   8   LDA $11
08:9D61   8   8   STA $10           ; Preserve the original attribute byte.
08:9D63   8   8   LDA #$04
08:9D65   8   8   STA $12
08:9D67   8   8   LDA #$02
08:9D69   8   8   STA $26
08:9D6B   8   8   LDA #$09
08:9D6D   8   8   STA $27           ; Nine initial HP and contact 2.
08:9D6F   8   8   LDA #$02
08:9D71   8   8   STA $01
08:9D73   8   8   JSR $A0AC         ; Try the linked effect before starting sequence $0C.
08:9D76   8   8   LDA #$0C
08:9D78   8   8   JML $04B967       ; Tail to setup. The first tick comes later.
```

### 08:9D7C

Choose update by +$36.

```asm
; Source    M   X   Instruction       Interpretation
08:9D7C   8   8   STZ $30           ; Clear the collision gate before dispatch.
08:9D7E   8   8   LDX $36
08:9D80   8   8   JMP ($9D83,X)     ; The same two offsets choose a different pair of functions here.
```

### 08:9D87

Ordinary projectile defeat override.

```asm
; Source    M   X   Instruction       Interpretation
08:9D87   8   8   LDA $1F54
08:9D8A   8   8   CMP #$04
08:9D8C   8   8   BNE $08:9D97      ; Only $1F54=4 forces removal.
08:9D8E   8   8   STA $01
08:9D90   8   8   LDA #$01
08:9D92   8   8   STA $02           ; Phase 1 requests the cleanup effect and bypasses the owner decrement.
08:9D94   8   8   JMP $9F4E         ; Release on this same dispatch.
```

### 08:9D97

Shard substate table.

```asm
; Source    M   X   Instruction       Interpretation
08:9D97   8   8   LDX $02
08:9D99   8   8   JMP ($9DB3,X)     ; Choose flight or embedded behavior.
```

### 08:9D9C

Resolve weapons before player contact.

```asm
; Source    M   X   Instruction       Interpretation
08:9D9C   8   8   JSL $04CB74
08:9DA0   8   8   BMI $08:9DA8      ; Negative hit result shatters the shard. Other results still call player contact.
08:9DA2   8   8   JSL $04CB31
08:9DA6   8   8   BRA $08:9DAB
```

### 08:9DA8

Lethal weapon result.

```asm
; Source    M   X   Instruction       Interpretation
08:9DA8   8   8   JMP $9E3C         ; Converge with owner overlap or shake.
```

### 08:9DAB

End an ordinary update.

```asm
; Source    M   X   Instruction       Interpretation
08:9DAB   8   8   JSL $02D636       ; Refresh visibility only after collision.
08:9DAF   8   8   JML $04B94A       ; Tick even on entry to the break state.
```

### 08:9DB7

Integrate and choose embedding surface.

```asm
; Source    M   X   Instruction       Interpretation
08:9DB7   8   8   JSL $02D6F8       ; Subtract accelerations before integrating. First vertical displacement is -5.75 pixels.
08:9DBB   8   8   JSL $04C0F7       ; Probe terrain before reading the corrected position and contact bits.
08:9DBF   8   8   LDA $2B
08:9DC1   8   8   AND #$07
08:9DC3   8   8   BEQ $08:9E14      ; No floor or side goes directly to hit processing.
08:9DC5   8   8   BIT #$04
08:9DC7   8   8   BNE $08:9DF5      ; Floor outranks either wall.
08:9DC9   8   8   BIT #$02
08:9DCB   8   8   BNE $08:9DD5      ; Bit 1 outranks bit 0. Bit 0 alone sets direction bit 6.
08:9DCD   8   8   LDY #$00
08:9DCF   8   8   LDA #$40
08:9DD1   8   8   TSB $11
08:9DD3   8   8   BRA $08:9DDB
```

### 08:9DD5

Wall embedding.

```asm
; Source    M   X   Instruction       Interpretation
08:9DD5   8   8   LDY #$02
08:9DD7   8   8   LDA #$40
08:9DD9   8   8   TRB $11           ; Bit 1 side clears direction. The opposite side skips to $9DDB.
08:9DDB   8   8   REP #$21
08:9DDD  16   8   LDA $EE7D,Y       ; Select signed +8 or -8 by Y offset 0 or 2 at $06:EE7D.
08:9DE0  16   8   ADC $05
08:9DE2  16   8   STA $05
08:9DE4  16   8   LDA #$EE69
08:9DE7  16   8   STA $20           ; Select wall descriptor pair and sequence 7.
08:9DE9  16   8   SEP #$20
08:9DEB   8   8   LDA #$07
08:9DED   8   8   STA $3A
08:9DEF   8   8   JSL $04B967
08:9DF3   8   8   BRA $08:9E0E
```

### 08:9DF5

Floor embedding.

```asm
; Source    M   X   Instruction       Interpretation
08:9DF5   8   8   REP #$21
08:9DF7  16   8   LDA $08
08:9DF9  16   8   CLC
08:9DFA  16   8   ADC #$0008
08:9DFD  16   8   STA $08           ; Move the corrected integer Y down eight more pixels.
08:9DFF  16   8   LDA #$EE5F
08:9E02  16   8   STA $20           ; Select floor descriptor pair and sequence 5.
08:9E04  16   8   SEP #$20
08:9E06   8   8   LDA #$05
08:9E08   8   8   STA $3A
08:9E0A   8   8   JSL $04B967
```

### 08:9E0E

Finish first impact.

```asm
; Source    M   X   Instruction       Interpretation
08:9E0E   8   8   STZ $37           ; Clear the one-shot completion latch. Phase 2 begins next dispatch.
08:9E10   8   8   LDA #$02
08:9E12   8   8   STA $02
08:9E14   8   8   JMP $9D9C         ; Both newly embedded and airborne paths test hits now.
```

### 08:9E17

Embedded hazard.

```asm
; Source    M   X   Instruction       Interpretation
08:9E17   8   8   LDA $37
08:9E19   8   8   BNE $08:9E28
08:9E1B   8   8   LDA $0F
08:9E1D   8   8   BPL $08:9E28      ; When the opening sequence first ends, latch and start selector +1.
08:9E1F   8   8   INC $37
08:9E21   8   8   LDA $3A
08:9E23   8   8   INC A
08:9E24   8   8   JSL $04B967
08:9E28   8   8   REP #$10
08:9E2A   8  16   LDX $38           ; Use X16 to test overlap with the owner at +$38.
08:9E2C   8  16   JSL $04CC5C
08:9E30   8  16   SEP #$10
08:9E32   8   8   BCS $08:9E3C      ; Overlap breaks immediately. Otherwise nonzero $1E89 also breaks before the weapon scan.
08:9E34   8   8   LDA $1E89
08:9E37   8   8   BNE $08:9E3C
08:9E39   8   8   JMP $9D9C
```

### 08:9E3C

Shatter without releasing the slot yet.

```asm
; Source    M   X   Instruction       Interpretation
08:9E3C   8   8   LDA #$04
08:9E3E   8   8   STA $01           ; Schedule main 4 and clear +$02 for counted cleanup.
08:9E40   8   8   STZ $02
08:9E42   8   8   LDA #$02
08:9E44   8   8   STA $0000
08:9E47   8   8   LDA #$2B
08:9E49   8   8   STA $0001         ; Scratch $0000 supplies queue 2. The $2B at $0001 has no upper orientation bits. $02:D9C0 independently fixes child ID $2B.
08:9E4C   8   8   LDA #$0F
08:9E4E   8   8   JSL $02D9C0       ; Attempt parameters $0F,$10,$11,$12,$0E in order. No caller-side retry or branch on failure.
08:9E52   8   8   LDA #$10
08:9E54   8   8   JSL $02D9C0
08:9E58   8   8   LDA #$11
08:9E5A   8   8   JSL $02D9C0
08:9E5E   8   8   LDA #$12
08:9E60   8   8   JSL $02D9C0
08:9E64   8   8   LDA #$0E
08:9E66   8   8   JSL $02D9C0
08:9E6A   8   8   LDA #$2C
08:9E6C   8   8   JSL $01802B       ; Request one feedback event after all attempts.
08:9E70   8   8   JMP $9DAB         ; Visibility and tick still run this update.
```

### 08:9E73

Beam update shared tail.

```asm
; Source    M   X   Instruction       Interpretation
08:9E73   8   8   LDX $02
08:9E75   8   8   JSR ($9E92,X)     ; Call the phase handler, then read its updated phase.
08:9E78   8   8   LDA $02
08:9E7A   8   8   BEQ $08:9E82      ; Any nonzero phase rebuilds the window and tests player contact even if the phase handler just selected main 4.
08:9E7C   8   8   JSR $9F91
08:9E7F   8   8   JSR $A02F
08:9E82   8   8   LDA #$20
08:9E84   8   8   STA $27           ; Replace HP with $20 before weapon processing. No result branch follows this scan.
08:9E86   8   8   JSL $04CB74
08:9E8A   8   8   JSL $02D636
08:9E8E   8   8   JML $04B94A       ; Tick after visibility.
```

### 08:9E9A

Beam startup cancellation.

```asm
; Source    M   X   Instruction       Interpretation
08:9E9A   8   8   LDA $1F54
08:9E9D   8   8   CMP #$04
08:9E9F   8   8   BNE $08:9EA6      ; During startup, owner defeat writes main 4 and phase zero. The common tail still executes.
08:9EA1   8   8   STA $01
08:9EA3   8   8   STZ $02
08:9EA5   8   8   RTS
```

### 08:9EA6

Wait for the prior sequence marker.

```asm
; Source    M   X   Instruction       Interpretation
08:9EA6   8   8   LDA $0F
08:9EA8   8   8   BPL $08:9EC2      ; Only a negative marker begins extension.
08:9EAA   8   8   LDA #$02
08:9EAC   8   8   STA $02
08:9EAE   8   8   REP #$20
08:9EB0  16   8   LDA $05
08:9EB2  16   8   STA $1A           ; Reset leading X to the emitter. Extension starts moving on the following call.
08:9EB4  16   8   SEP #$20
08:9EB6   8   8   LDA #$72
08:9EB8   8   8   JSL $01802B
08:9EBC   8   8   LDA #$0D
08:9EBE   8   8   JSL $04B967       ; Start selector $0D after the feedback request.
08:9EC2   8   8   RTS
```

### 08:9EC3

Extend while owner command is 2.

```asm
; Source    M   X   Instruction       Interpretation
08:9EC3   8   8   LDA $1F56
08:9EC6   8   8   CMP #$02
08:9EC8   8   8   BNE $08:9EFE      ; Command release selects phase 6 without moving.
08:9ECA   8   8   LDX #$00
08:9ECC   8   8   LDA $1FAE
08:9ECF   8   8   CMP #$0C
08:9ED1   8   8   BNE $08:9ED5      ; Stage $0C uses the second pair of limits.
08:9ED3   8   8   LDX #$02
08:9ED5   8   8   LDA $11
08:9ED7   8   8   BIT #$40
08:9ED9   8   8   REP #$20
08:9EDB  16   8   BEQ $08:9EE2      ; Direction bit 6 set adds four. Otherwise subtract four.
08:9EDD  16   8   LDA #$0004
08:9EE0  16   8   BRA $08:9EE5
```

### 08:9EE2

Advance leading endpoint.

```asm
; Source    M   X   Instruction       Interpretation
08:9EE2  16   8   LDA #$FFFC
08:9EE5  16   8   CLC               ; Add the signed step to the stored leading X.
08:9EE6  16   8   ADC $1A
08:9EE8  16   8   STA $1A
08:9EEA  16   8   CMP $EE81,X
08:9EED  16   8   BCC $08:9EF7      ; Unsigned lower and upper comparisons test the half-open room interval. The first out-of-bounds endpoint remains stored.
08:9EEF  16   8   CMP $EE85,X
08:9EF2  16   8   BCS $08:9EF7
08:9EF4  16   8   SEP #$20
08:9EF6   8   8   RTS
```

### 08:9EF7

Hold the endpoint.

```asm
; Source    M   X   Instruction       Interpretation
08:9EF7  16   8   SEP #$20
08:9EF9   8   8   LDA #$04
08:9EFB   8   8   STA $02           ; Phase 4 freezes the lead coordinate.
08:9EFD   8   8   RTS
```

### 08:9EFE

Schedule retraction.

```asm
; Source    M   X   Instruction       Interpretation
08:9EFE   8   8   LDA #$06
08:9F00   8   8   STA $02           ; No trailing movement on this transition.
08:9F02   8   8   RTS
```

### 08:9F03

Sustain.

```asm
; Source    M   X   Instruction       Interpretation
08:9F03   8   8   LDA $1F56
08:9F06   8   8   CMP #$02
08:9F08   8   8   BNE $08:9EFE      ; Continue phase 4 until $1F56 differs from 2.
08:9F0A   8   8   RTS
```

### 08:9F0B

Retract from the emitter.

```asm
; Source    M   X   Instruction       Interpretation
08:9F0B   8   8   LDX #$00
08:9F0D   8   8   LDA $1FAE
08:9F10   8   8   CMP #$0C
08:9F12   8   8   BNE $08:9F16      ; Choose room limits again.
08:9F14   8   8   LDX #$02
08:9F16   8   8   LDA $11
08:9F18   8   8   BIT #$40
08:9F1A   8   8   REP #$20
08:9F1C  16   8   BEQ $08:9F23      ; Use the original firing direction for the trailing endpoint.
08:9F1E  16   8   LDA #$0004
08:9F21  16   8   BRA $08:9F26
```

### 08:9F23

Move trailing endpoint.

```asm
; Source    M   X   Instruction       Interpretation
08:9F23  16   8   LDA #$FFFC
08:9F26  16   8   CLC
08:9F27  16   8   ADC $05
08:9F29  16   8   STA $05           ; Update integer X by four while retaining the fraction.
08:9F2B  16   8   CMP $EE81,X
08:9F2E  16   8   BMI $08:9F38      ; Unlike extension, these limits use the subtraction sign flag.
08:9F30  16   8   CMP $EE85,X
08:9F33  16   8   BPL $08:9F38
08:9F35  16   8   SEP #$20
08:9F37   8   8   RTS
```

### 08:9F38

Reach the room boundary.

```asm
; Source    M   X   Instruction       Interpretation
08:9F38  16   8   SEP #$20
08:9F3A   8   8   LDA #$FF
08:9F3C   8   8   STA $2126         ; Write $FF and zero to the window registers.
08:9F3F   8   8   INC A
08:9F40   8   8   STZ $2127
08:9F43   8   8   STZ $08ED         ; Clear both enables locally.
08:9F46   8   8   STZ $08F4
08:9F49   8   8   LDA #$04
08:9F4B   8   8   STA $01           ; Main 4 is deferred. Phase 6 remains and the caller at $9E78 invokes the window writer again.
08:9F4D   8   8   RTS
```

### 08:9F4E

Dispatch cleanup.

```asm
; Source    M   X   Instruction       Interpretation
08:9F4E   8   8   LDA $36
08:9F50   8   8   BNE $08:9F67      ; A beam skips both ordinary exit paths.
08:9F52   8   8   LDA $02
08:9F54   8   8   BEQ $08:9F5E      ; Zero shard phase goes to counted cleanup. A forced removal requests the extra effect instead.
08:9F56   8   8   JSL $04D6E0
08:9F5A   8   8   JML $02D933
```

### 08:9F5E

Counted shard and common release.

```asm
; Source    M   X   Instruction       Interpretation
08:9F5E   8   8   REP #$10
08:9F60   8  16   LDX $38
08:9F62   8  16   DEC $003B,X       ; Decrement the owner byte once, without testing for zero.
08:9F65   8  16   SEP #$10
08:9F67   8   8   JML $02D933       ; Clear slot words at +$00,+$02,+$0E and +$2C.
```

### 08:9F6B

Initialize the beam scanline bounds.

```asm
; Source    M   X   Instruction       Interpretation
08:9F6B   8   8   LDA $08
08:9F6D   8   8   SEC
08:9F6E   8   8   SBC #$18          ; First index is low Y minus 24, modulo 256.
08:9F70   8   8   TAX
08:9F71   8   8   LDY #$30          ; 48 word writes per side with X stepping by two, unlike the later byte loop.
08:9F73   8   8   REP #$20
08:9F75  16   8   LDA #$FFFF
08:9F78  16   8   STA $7FE100,X     ; Store $FFFF on the left and zero on the right.
08:9F7C  16   8   INC A
08:9F7D  16   8   STA $7FE200,X
08:9F81  16   8   INX
08:9F82  16   8   INX
08:9F83  16   8   DEY
08:9F84  16   8   BNE $08:9F75
08:9F86  16   8   SEP #$20
08:9F88   8   8   LDA #$00
08:9F8A   8   8   STA $08ED         ; Clear both enables.
08:9F8D   8   8   STA $08F4
08:9F90   8   8   RTS
```

### 08:9F91

Facing right, compute world and clipped bounds.

```asm
; Source    M   X   Instruction       Interpretation
08:9F91   8   8   SEP #$20
08:9F93   8   8   LDA $11
08:9F95   8   8   BIT #$40
08:9F97   8   8   REP #$20
08:9F99  16   8   BEQ $08:9FDE      ; Facing left uses the opposite endpoint order.
08:9F9B  16   8   LDA $05
08:9F9D  16   8   STA $0000
08:9FA0  16   8   STA $0004         ; Preserve world tail and lead at scratch $0004 and $0006 for player testing.
08:9FA3  16   8   LDA $1A
08:9FA5  16   8   STA $0006
08:9FA8  16   8   SEC
08:9FA9  16   8   SBC $1E5D
08:9FAC  16   8   BCC $08:9FD2      ; Lead left of camera selects empty bounds.
08:9FAE  16   8   CMP #$00FF
08:9FB1  16   8   BMI $08:9FB6
08:9FB3  16   8   LDA #$00FF
08:9FB6  16   8   STA $0002         ; Clamp the right screen coordinate to 255.
08:9FB9  16   8   LDA $0000
08:9FBC  16   8   SEC
08:9FBD  16   8   SBC $1E5D
08:9FC0  16   8   BCC $08:9FCC
08:9FC2  16   8   CMP #$00FF
08:9FC5  16   8   BPL $08:9FD2      ; A left edge at screen X >= 255 disables the span.
08:9FC7  16   8   STA $0000
08:9FCA  16   8   BRA $08:9FCF
```

### 08:9FCC

Clamp left edge to screen zero.

```asm
; Source    M   X   Instruction       Interpretation
08:9FCC  16   8   STZ $0000
08:9FCF  16   8   JMP $A00A         ; Enter the byte writer with A16.
```

### 08:9FD2

Select the empty span.

```asm
; Source    M   X   Instruction       Interpretation
08:9FD2  16   8   LDA #$FFFF
08:9FD5  16   8   STA $0000         ; The writer takes the low bytes $FF and zero.
08:9FD8  16   8   STZ $0002
08:9FDB  16   8   JMP $A00A
```

### 08:9FDE

Facing left, reverse the two world endpoints.

```asm
; Source    M   X   Instruction       Interpretation
08:9FDE  16   8   LDA $05
08:9FE0  16   8   STA $0002
08:9FE3  16   8   STA $0006         ; Save the upper world bound first.
08:9FE6  16   8   SEC
08:9FE7  16   8   SBC $1E5D
08:9FEA  16   8   BCC $08:9FD2      ; If the tail is left of camera, branch before writing $0004. That scratch word can then be inherited.
08:9FEC  16   8   CMP #$00FF
08:9FEF  16   8   BMI $08:9FF4
08:9FF1  16   8   LDA #$00FF
08:9FF4  16   8   STA $0002
08:9FF7  16   8   LDA $1A
08:9FF9  16   8   STA $0004         ; Otherwise the lower bound is the leading endpoint.
08:9FFC  16   8   SEC
08:9FFD  16   8   SBC $1E5D
08:A000  16   8   BCC $08:9FCC
08:A002  16   8   CMP #$00FF
08:A005  16   8   BPL $08:9FD2      ; Use the same empty-span test as for the other direction.
08:A007  16   8   STA $0000
```

### 08:A00A

Update 48 rows.

```asm
; Source    M   X   Instruction       Interpretation
08:A00A  16   8   SEP #$30
08:A00C   8   8   LDA $08
08:A00E   8   8   SEC
08:A00F   8   8   SBC #$18          ; Start at the low byte of Y minus 24.
08:A011   8   8   TAX
08:A012   8   8   LDY #$30
08:A014   8   8   LDA $0000
08:A017   8   8   STA $7FE100,X     ; Store left then right bytes and step by one row.
08:A01B   8   8   LDA $0002
08:A01E   8   8   STA $7FE200,X
08:A022   8   8   INX
08:A023   8   8   DEY
08:A024   8   8   BNE $08:A014
08:A026   8   8   LDA #$01
08:A028   8   8   STA $08ED         ; Set both enables even for empty bounds. This also runs after $9F43 when +$02 is still 6.
08:A02B   8   8   STA $08F4
08:A02E   8   8   RTS
```

### 08:A02F

Check beam contact eligibility.

```asm
; Source    M   X   Instruction       Interpretation
08:A02F   8   8   LDA $0A43
08:A032   8   8   BNE $08:A079      ; Skip when $0A43 or the freeze latch is nonzero.
08:A034   8   8   LDA $7FCD90
08:A038   8   8   BNE $08:A079
08:A03A   8   8   LDY #$1A
08:A03C   8   8   JSL $02DAB8
08:A040   8   8   BCS $08:A079      ; Carry set rejects Y outside [beamY-26,beamY+26).
08:A042   8   8   REP #$20
08:A044  16   8   LDA $11
08:A046  16   8   BIT #$0040
08:A049  16   8   BEQ $08:A057
08:A04B  16   8   LDA $0004
08:A04E  16   8   CLC
08:A04F  16   8   ADC #$0004
08:A052  16   8   STA $0004         ; Facing right, trim four pixels from the lower world bound.
08:A055  16   8   BRA $08:A061
```

### 08:A057

Test the half-open world interval.

```asm
; Source    M   X   Instruction       Interpretation
08:A057  16   8   LDA $0006
08:A05A  16   8   SEC
08:A05B  16   8   SBC #$0004
08:A05E  16   8   STA $0006         ; Facing left, reduce the upper bound by four.
08:A061  16   8   LDA $09DD
08:A064  16   8   CMP $0004
08:A067  16   8   BMI $08:A079      ; Require player X >= the adjusted lower bound.
08:A069  16   8   CMP $0006
08:A06C  16   8   BPL $08:A079      ; Reject equality at the upper bound.
08:A06E  16   8   SEP #$20
08:A070   8   8   LDA #$01
08:A072   8   8   STA $7FCD90       ; Set the shared latch before trying the small-slot allocation.
08:A076   8   8   JSR $A07C
08:A079   8   8   SEP #$20          ; A8 and A16 rejection paths normalize at this SEP.
08:A07B   8   8   RTS
```

### 08:A07C

Try to create the freeze effect.

```asm
; Source    M   X   Instruction       Interpretation
08:A07C   8   8   REP #$10
08:A07E   8  16   JSL $02D859
08:A082   8  16   BNE $08:A0A9      ; Allocation failure leaves $7F:CD90 set in this routine.
08:A084   8  16   INC $0000,X
08:A087   8  16   LDA #$1C
08:A089   8  16   STA $000A,X       ; Small object $1C receives role 4 and the beam attributes.
08:A08C   8  16   LDA $16
08:A08E   8  16   STA $0016,X
08:A091   8  16   LDA #$02
08:A093   8  16   STA $0012,X
08:A096   8  16   LDA $11
08:A098   8  16   STA $0011,X
08:A09B   8  16   STZ $0018,X
08:A09E   8  16   LDA #$04
08:A0A0   8  16   STA $000B,X
08:A0A3   8  16   REP #$20
08:A0A5  16  16   TDC
08:A0A6  16  16   STA $001A,X       ; Pass the parent DP in the child velocity slot.
```

### 08:A0A9

Converge freeze allocation results.

```asm
; Source    M   X   Instruction       Interpretation
08:A0A9   8  16   SEP #$30          ; X16 with A8 on failure and A16 on success. Restore byte widths.
08:A0AB   8   8   RTS
```

### 08:A0AC

Try to create the initial beam effect.

```asm
; Source    M   X   Instruction       Interpretation
08:A0AC   8   8   REP #$10
08:A0AE   8  16   JSL $02D859
08:A0B2   8  16   BNE $08:A0D4      ; No retry or failure rollback in the initializer.
08:A0B4   8  16   INC $0000,X
08:A0B7   8  16   LDA #$1C
08:A0B9   8  16   STA $000A,X
08:A0BC   8  16   LDA $16
08:A0BE   8  16   STA $0016,X
08:A0C1   8  16   LDA $12
08:A0C3   8  16   STA $0012,X
08:A0C6   8  16   STZ $0018,X
08:A0C9   8  16   LDA #$02
08:A0CB   8  16   STA $000B,X       ; Select role 2 of the same small controller.
08:A0CE   8  16   REP #$20
08:A0D0  16  16   TDC
08:A0D1  16  16   STA $001A,X       ; Store the beam DP as parent.
```

### 08:A0D4

Finish the initial effect request.

```asm
; Source    M   X   Instruction       Interpretation
08:A0D4   8  16   SEP #$30          ; Both allocation paths restore M8/X8.
08:A0D6   8   8   RTS
```

### 80:DB17

Small effect sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:DB17   8   8   LDA $0A
80:DB19   8   8   ASL A
80:DB1A   8   8   TAX
80:DB1B   8   8   JSR ($F527,X)     ; Use a separate ID table for $1C and $2B.
```

### 80:DC59

Normal projectile sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:DC59   8   8   REP #$20
80:DC5B  16   8   LDA #$1318
80:DC5E  16   8   TCD
80:DC5F  16   8   SEP #$30
80:DC61   8   8   LDA $00
80:DC63   8   8   BEQ $80:DC68
80:DC65   8   8   JSR $DCA9         ; Occupied slots use the coordinate snapshot path.
80:DC68   8   8   LDA $1F26
80:DC6B   8   8   BNE $80:DC96      ; If $1F26 changed, switch to selective processing for following slots.
80:DC6D   8   8   REP #$21
80:DC6F  16   8   TDC
80:DC70  16   8   ADC #$0040        ; Eight $40-byte slots from $1318 to $1518 exclusive.
80:DC73  16   8   CMP #$1518
80:DC76  16   8   BCC $80:DC5E
80:DC78  16   8   SEP #$30
80:DC7A   8   8   RTS
```

### 80:DC7B

Selective projectile sweep.

```asm
; Source    M   X   Instruction       Interpretation
80:DC7B   8   8   REP #$20
80:DC7D  16   8   LDA #$1318
80:DC80  16   8   TCD
80:DC81  16   8   SEP #$30
80:DC83   8   8   LDA $00
80:DC85   8   8   BEQ $80:DC96
80:DC87   8   8   BPL $80:DC8E      ; Positive occupied headers skip controller execution. Negative headers bypass the snapshot.
80:DC89   8   8   JSR $DCB3
80:DC8C   8   8   BRA $80:DC96
```

### 80:DC8E

Selective admission and next slot.

```asm
; Source    M   X   Instruction       Interpretation
80:DC8E   8   8   LDA $0E
80:DC90   8   8   BPL $80:DC96      ; A skipped slot with negative status still refreshes visibility.
80:DC92   8   8   JSL $02D636
80:DC96   8   8   LDA $1F26
80:DC99   8   8   BEQ $80:DC68      ; A cleared $1F26 returns the sweep to ordinary processing.
80:DC9B   8   8   REP #$21
80:DC9D  16   8   TDC
80:DC9E  16   8   ADC #$0040
80:DCA1  16   8   CMP #$1518
80:DCA4  16   8   BCC $80:DC80
80:DCA6  16   8   SEP #$30
80:DCA8   8   8   RTS
```

### 80:DCA9

Snapshot and clear the high status bit.

```asm
; Source    M   X   Instruction       Interpretation
80:DCA9   8   8   REP #$20
80:DCAB  16   8   LDA $05
80:DCAD  16   8   STA $22           ; Keep previous integer X and Y at +$22 and +$24.
80:DCAF  16   8   LDA $08
80:DCB1  16   8   STA $24
80:DCB3  16   8   SEP #$20          ; A8 selective and A16 ordinary paths converge at SEP.
80:DCB5   8   8   LDA #$80
80:DCB7   8   8   TRB $0E           ; Clear only bit 7 of +$0E before dispatch.
```

### 80:DCB9

Dispatch from the current direct page with M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
80:DCB9   8   8   LDA $0A           ; Double the local ID in a byte and transfer to X.
80:DCBB   8   8   ASL A
80:DCBC   8   8   TAX
80:DCBD   8   8   JMP ($F8D8,X)     ; The indexed word address resolves in program bank $80.
```

### 80:DD20

Body pool dispatch.

```asm
; Source    M   X   Instruction       Interpretation
80:DD20   8   8   LDA $0A
80:DD22   8   8   ASL A
80:DD23   8   8   TAX
80:DD24   8   8   JMP ($FA2F,X)     ; Family 3 body ID $52 uses $FA2F plus $A4.
```

### 80:F636

Small effect $1C bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F636   8   8   JSL $01CFB7       ; Call the effect controller and return to the sweep.
80:F63A   8   8   RTS
```

### 80:F67C

Small effect $2B bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:F67C   8   8   JSL $02FD2B       ; Call the effect controller and return to the sweep.
80:F680   8   8   RTS
```

### 80:F9D9

Enter the selected controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F9D9   8   8   JSL $089CE6       ; JSL uses a 24-bit address. RTL returns to the bridge RTS.
80:F9DD   8   8   RTS
```

### 80:FCA1

Blizzard Buffalo body bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FCA1   8   8   JSL $03C861       ; Enter the owner controller. The two launch markers below are reached in different attacks.
80:FCA5   8   8   RTS
```

## Sources

- `XSharp.Tests/X3BlizzardIceControlTests.cs`
- `docs/bosses/review/X3-BlizzardBuffalo.md`
- `tools/parity/native_dispatch.py`
- `XSharp.Bosses.X3/Controllers/BlizzardBeamControl.cs`
- `XSharp.Bosses.X3/Controllers/BlizzardIceControl.cs`
- `XSharp.Tests/X3BlizzardBeamControlTests.cs`
- `docs/bosses/review/X3-BlizzardBuffalo-details.md`

## Open questions

- Static comparison only. BlizzardBeamControl.Advance retires on the trailing boundary. Native $08:9F38 selects main 4 but retains phase 6. The caller still writes the window enables and tests contact before cleanup next dispatch. Trace actual enable consumption and external teardown before inferring any visible difference.
- Left-facing tail underflow at $08:9FEA bypasses the low world-bound store. The later player test may read prior scratch contents. A failed freeze allocation also leaves the latch set locally. External latch writers, out-of-room player reachability and slot exhaustion were not tested.
- The listing tracks effect requests and role lifetimes. Detailed fragment motion, player hold service internals, common hit arbitration and exact dispatch timing in gameplay are outside this review.
