# X2 — B60. Beetron death, interrupted wall edits and timed effects

Entry $07:D558 at file $03D558. M8/X8, DBR=$06, D=$0D18. ID $22 can die before a wall, during the impact, or after the edit in the next enemy visit. All three fatal paths reach a 180-visit descent, with periodic effects and an independent pickup roll. Only the middle path suppresses the terminal seven fragments. The unopposed wall and a camera rejection use direct retirement. Timing here counts CPU visits and command requests.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Beetron | +$3B | 1 | Terminal burst latch on the timed path. | `07:D1FF`, `07:D207`, `07:D5CA` |
| Beetron | +$36 | 4 | Drill and jet pointers. Zero after a special wall impact. | `07:D1FA`, `07:D538`, `07:D5B1` |
| Beetron | +$33 | 1 | Charge countdown, reloaded to 180 by the fall initializer. | `07:D375`, `07:D534`, `07:D5AB` |
| Low WRAM | $09CC | 1 | Low bit for blink, three bits for effects and four bits for periodic requests. | `07:D5B6`, `08:E113`, `08:E129` |
| Small slot | +$0B | 1 | Packed parameter before launch, then slot parity. | `01:F083`, `01:F0E8`, `01:F12A` |
| Small slot | +$1A | 6 | X and Y speeds followed by gravity and horizontal acceleration. | `01:F0C3`, `01:F0D0`, `01:F0DD`, `01:F11F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:D52C` | `32 D5` | `07` | `07:D532` | `07:D529` | Start descent. |
| `07:D52E` | `58 D5` | `07` | `07:D558` | `07:D529` | Advance the timed fall. |
| `07:D530` | `D9 D5` | `07` | `07:D5D9` | `07:D529` | Direct release. |
| `07:D559` | `19 D9 00` | encoded | `00:D919` | `07:D558` | Integrate. |
| `07:D561` | `5E CD 08` | encoded | `08:CD5E` | `07:D560` | Terrain correction. |
| `07:D5A6` | `0B E1 08` | encoded | `08:E10B` | `07:D5A5` | Timed effects. |
| `07:D5C6` | `FE D6` | `07` | `07:D6FE` | `07:D5C5` | Release links. |
| `07:D5CD` | `17 D7` | `07` | `07:D717` | `07:D5CC` | Packed fragments. |
| `07:D5D2` | `F5 DF 08` | encoded | `08:DFF5` | `07:D5D1` | Row-zero pickup. |
| `07:D5D6` | `5C DB 00` | encoded | `00:DB5C` | `07:D5D5` | Unlinked exit. |
| `07:D5DD` | `4B DB 00` | encoded | `00:DB4B` | `07:D5DC` | Direct exit. |
| `08:E162` | `BE E0 08` | encoded | `08:E0BE` | `08:E161` | Periodic ID two request. |
| `01:F0D3` | `42 CB 08` | encoded | `08:CB42` | `01:F0D2` | Second launch draw. |
| `01:F10D` | `13 D8 00` | encoded | `00:D813` | `01:F10C` | Broad window. |
| `01:F135` | `59 D8 00` | encoded | `00:D859` | `01:F134` | Submission window. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C92D` | `03492D` | `08:CE06`, `08:CDFD`, `08:CE2A`, `08:CE01` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:0005`, first byte index 51496. Before descent, center (+13,0), radii 39 and 11. |
| `06:C941` | `034941` | `08:CE06`, `08:CDFD`, `08:CE2A`, `08:CE01` | 1 | 4 | 1 + 1 + 1 + 1 | 4 | Operand `06:0005`, first byte index 51516. After initialization, center (0,-2), radii 26 and 15. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:D1D7

The action ran before testing for fatal weapon contact.

```asm
; Source    M   X   Instruction       Interpretation
07:D1D7   8   8   JSR $D6B6         ; Run the priority scan. The controlled hit writes HP $80 and returns A=$FF.
07:D1DA   8   8   BEQ $07:D1E2
07:D1DC   8   8   BMI $07:D1EE      ; N set skips the ordinary player and presentation tail.
07:D1DE   8   8   LDA #$0E
07:D1E0   8   8   TRB $11
07:D1E2   8   8   JSL $08D752
07:D1E6   8   8   JSL $08C673
07:D1EA   8   8   JML $00D859
```

### 07:D1EE

Choose the last drill request and the terminal fragment latch separately.

```asm
; Source    M   X   Instruction       Interpretation
07:D1EE   8   8   LDA $02
07:D1F0   8   8   CMP #$04
07:D1F2   8   8   BNE $07:D1FF      ; Only current action four requests the drill change.
07:D1F4   8   8   REP #$10
07:D1F6   8  16   LDX $36
07:D1F8   8  16   LDA #$0B
07:D1FA   8  16   STA $000B,X       ; X=$1818 before the wall, zero after the edit. The latter writes WRAM $000B.
07:D1FD   8  16   SEP #$10
07:D1FF   8   8   STZ $3B           ; Clear the latch even if no pointer remains.
07:D201   8   8   LDA $02
07:D203   8   8   CMP #$06
07:D205   8   8   BEQ $07:D209      ; Action six is the one fatal case with no terminal burst.
07:D207   8   8   INC $3B           ; Set one for every other tested fatal action.
07:D209   8   8   STZ $02           ; Override pending edit or direct retirement.
07:D20B   8   8   BRA $07:D211      ; Share only the primary-state write with the cull path.
```

### 07:D20D

Bounds failure keeps direct action four.

```asm
; Source    M   X   Instruction       Interpretation
07:D20D   8   8   LDA #$04
07:D20F   8   8   STA $02           ; Skip timed descent on a range rejection.
07:D211   8   8   LDA #$04          ; All three fatal tests reach this instruction with +$02 already zero.
07:D213   8   8   STA $01
07:D215   8   8   RTL
```

### 07:D375

Charge expiry is an independent cause.

```asm
; Source    M   X   Instruction       Interpretation
07:D375   8   8   DEC $33
07:D377   8   8   BNE $07:D382      ; The first 119 moving visits branch. The last decrement does not move.
07:D379   8   8   LDA #$04
07:D37B   8   8   STA $01
07:D37D   8   8   STZ $02           ; Set action zero without recomputing +$3B.
07:D37F   8   8   STZ $03
07:D381   8   8   RTS
```

### 07:D527

Primary four dispatches by byte offset.

```asm
; Source    M   X   Instruction       Interpretation
07:D527   8   8   LDX $02
07:D529   8   8   JMP ($D52C,X)     ; Zero starts descent, two updates it and four releases directly.
```

### 07:D532

Initialize on a separate visit.

```asm
; Source    M   X   Instruction       Interpretation
07:D532   8   8   LDA #$B4
07:D534   8   8   STA $33           ; Timer 180. No gravity or decrement here.
07:D536   8   8   REP #$30
07:D538  16  16   LDX $38
07:D53A  16  16   BEQ $07:D546      ; Both wall-linked fatal paths arrive without a jet.
07:D53C  16  16   STZ $0000,X       ; Otherwise clear its four header bytes.
07:D53F  16  16   STZ $0002,X
07:D542  16  16   STZ $38
07:D544  16  16   STZ $39           ; The second overlapping word store clears +$39 and +$3A. It leaves +$3B intact.
07:D546  16  16   LDA #$C93C
07:D549  16  16   STA $20           ; Install the changed body. Its terrain radii differ from the contact radii.
07:D54B  16  16   SEP #$30
07:D54D   8   8   LDA #$20
07:D54F   8   8   STA $1E
07:D551   8   8   STZ $1F           ; Horizontal acceleration zero, existing horizontal speed retained.
07:D553   8   8   LDA #$02
07:D555   8   8   STA $02
07:D557   8   8   RTL
```

### 07:D558

Integrate, resolve terrain, issue the timed effect, then decrement.

```asm
; Source    M   X   Instruction       Interpretation
07:D558   8   8   JSL $00D919       ; Gravity reduces native upward speed by 32 before motion.
07:D55C   8   8   LDA #$01
07:D55E   8   8   STA $2F
07:D560   8   8   JSL $08CD5E       ; The entrance trajectories diverge depending on whether the wall is still closed.
07:D564   8   8   JSR $D5E0
07:D567   8   8   REP #$20
07:D569  16   8   LDA $1C
07:D56B  16   8   BPL $07:D577
07:D56D  16   8   CMP #$FA00
07:D570  16   8   BCS $07:D577      ; Cap only the stored falling speed after integration.
07:D572  16   8   LDA #$FA00
07:D575  16   8   STA $1C
07:D577  16   8   LDA $2B
07:D579  16   8   BIT #$0004
07:D57C  16   8   BEQ $07:D580
07:D57E  16   8   STZ $1C           ; Clear Y speed on floor contact.
07:D580  16   8   BIT #$0003
07:D583  16   8   BEQ $07:D587
07:D585  16   8   STZ $1A           ; Clear X speed on either side.
07:D587  16   8   LDA #$FFF8
07:D58A  16   8   STA $0000         ; Signed X bias -8.
07:D58D  16   8   LDA #$FFFE
07:D590  16   8   STA $0002         ; Signed Y bias -2.
07:D593  16   8   LDA #$001C
07:D596  16   8   STA $0004         ; Mask X with $1C.
07:D599  16   8   LDA #$000C
07:D59C  16   8   STA $0006         ; Mask Y with $0C.
07:D59F  16   8   LDA #$0007
07:D5A2  16   8   STA $0008         ; Mask the global clock with seven.
07:D5A5  16   8   JSL $08E10B       ; Visit the common helper on all 180 steps.
07:D5A9  16   8   SEP #$20
07:D5AB   8   8   DEC $33
07:D5AD   8   8   BEQ $07:D5C5      ; Only the final step branches.
```

### 07:D5AF

First link blink on 179 nonterminal passes.

```asm
; Source    M   X   Instruction       Interpretation
07:D5AF   8   8   REP #$10
07:D5B1   8  16   LDX $36           ; X=$1818 with the drill, zero after special wall contact.
07:D5B3   8  16   STZ $0003,X       ; Clear +3 without a null test.
07:D5B6   8  16   LDA $09CC
07:D5B9   8  16   BIT #$01
07:D5BB   8  16   BEQ $07:D5C4
07:D5BD   8  16   INC $0003,X       ; An odd clock writes one and takes the body submission route.
07:D5C0   8  16   JML $00D859
```

### 07:D5C4

Even clock exit.

```asm
; Source    M   X   Instruction       Interpretation
07:D5C4   8  16   RTL               ; The next scheduler pass resets index width.
```

### 07:D5C5

Complete the fall without changing the stage marker here.

```asm
; Source    M   X   Instruction       Interpretation
07:D5C5   8   8   JSR $D6FE         ; Release any surviving first link before the final pool searches.
07:D5C8   8   8   LDA $3B
07:D5CA   8   8   BEQ $07:D5CF      ; When zero, bypass the packed burst.
07:D5CC   8   8   JSR $D717         ; Seven attempts. With every other record busy, the former drill can accept $C4.
07:D5CF   8   8   LDA #$00
07:D5D1   8   8   JSL $08DFF5       ; Roll the independent row-zero pickup.
07:D5D5   8   8   JML $00DB5C       ; Clear through the unlinked release.
```

### 07:D5D9

The ordinary edit and camera rejection take this shortcut.

```asm
; Source    M   X   Instruction       Interpretation
07:D5D9   8   8   JSR $D6FE
07:D5DC   8   8   JML $00DB4B       ; Release with the stage-marker service.
```

### 08:CDFD

Read the terrain rectangle through Y16, with D zero.

```asm
; Source    M   X   Instruction       Interpretation
08:CDFD   8  16   LDA $0006,Y       ; Vertical offset from descriptor +6.
08:CE00   8  16   CLC
08:CE01   8  16   ADC $0008,Y       ; Add the radius from +8.
08:CE04   8  16   STA $2A,X
08:CE06   8  16   LDA $0005,Y       ; Use signed X from +5 and reflect it if required.
08:CE09   8  16   BIT $11,X
08:CE0B   8  16   BVC $08:CE10
08:CE0D   8  16   EOR #$FF
08:CE0F   8  16   INC A
08:CE10   8  16   STA $29,X
08:CE12   8  16   JSR $D14E
08:CE15   8  16   BNE $08:CE49
08:CE17   8  16   LDA $08
08:CE19   8  16   AND #$7F
08:CE1B   8  16   STA $08
08:CE1D   8  16   LDY $20,X
08:CE1F   8  16   LDA $0005,Y
08:CE22   8  16   BIT $11,X
08:CE24   8  16   BVC $08:CE29
08:CE26   8  16   EOR #$FF
08:CE28   8  16   INC A
08:CE29   8  16   SEC
08:CE2A   8  16   SBC $0007,Y       ; Subtract radius +7 for the second sample.
08:CE2D   8  16   STA $29,X
08:CE2F   8  16   JSR $D14E
08:CE32   8  16   BNE $08:CE49
08:CE34   8  16   LDY $20,X
08:CE36   8  16   LDA $0005,Y
08:CE39   8  16   BIT $11,X
08:CE3B   8  16   BVC $08:CE40
08:CE3D   8  16   EOR #$FF
08:CE3F   8  16   INC A
08:CE40   8  16   CLC
08:CE41   8  16   ADC $0007,Y       ; Add it for the third. The changed body uses radius 26 on this path.
08:CE44   8  16   STA $29,X
08:CE46   8  16   JSR $D14E
```

### 08:E10B

Separate the request clock from the allocation clock.

```asm
; Source    M   X   Instruction       Interpretation
08:E10B  16   8   PHP
08:E10C  16   8   SEP #$30
08:E10E   8   8   LDA $09CC
08:E111   8   8   BIT #$0F
08:E113   8   8   BNE $08:E123      ; Nonzero low nibble skips the command.
08:E115   8   8   JSL $08CB42       ; One draw selects a command even when no slot is free.
08:E119   8   8   AND #$01
08:E11B   8   8   TAX
08:E11C   8   8   LDA $B094,X
08:E11F   8   8   JSL $00851E       ; The observed requests are $23 and $26.
08:E123   8   8   LDA $09CC
08:E126   8   8   BIT $0008
08:E129   8   8   BNE $08:E165      ; Low three bits zero admit an effect attempt.
08:E12B   8   8   REP #$20
08:E12D  16   8   JSL $08CB42       ; Draw X first.
08:E131  16   8   AND $0004
08:E134  16   8   STA $0004
08:E137  16   8   LDA $05
08:E139  16   8   CLC
08:E13A  16   8   ADC $0000
08:E13D  16   8   CLC
08:E13E  16   8   ADC $0004
08:E141  16   8   STA $0000
08:E144  16   8   JSL $08CB42       ; Draw Y second.
08:E148  16   8   AND $0006
08:E14B  16   8   STA $0006
08:E14E  16   8   LDA $08
08:E150  16   8   CLC
08:E151  16   8   ADC $0002
08:E154  16   8   CLC
08:E155  16   8   ADC $0006
08:E158  16   8   STA $0002
08:E15B  16   8   LDA #$0508
08:E15E  16   8   STA $0004         ; Select ID two parameter five with selector eight.
08:E161  16   8   JSL $08E0BE       ; Both position draws occur before searching the pool.
08:E165  16   8   PLP
```

### 01:F068

ID $2B is dispatched in the same small-slot pass as its creation.

```asm
; Source    M   X   Instruction       Interpretation
01:F068   8   8   LDA $01
01:F06A   8   8   BEQ $01:F06F      ; First visit only initializes.
01:F06C   8   8   JMP $F0F1
```

### 01:F06F

Initialize each fragment from its parameter and two random draws.

```asm
; Source    M   X   Instruction       Interpretation
01:F06F   8   8   INC $01
01:F071   8   8   REP #$20
01:F073  16   8   LDA #$EB38        ; Bank-$06 descriptor base for ID $2B.
01:F076  16   8   LDX $0A
01:F078  16   8   CPX #$37
01:F07A  16   8   BNE $01:F07F
01:F07C  16   8   LDA #$ED34
01:F07F  16   8   STA $0E
01:F081  16   8   REP #$10
01:F083  16  16   LDA $0B
01:F085  16  16   AND #$007F        ; Mask off the launch bit. The wall set uses indexes $44 through $48, $4B, $4A and $4C.
01:F088  16  16   ASL A
01:F089  16  16   ASL A
01:F08A  16  16   TAY
01:F08B  16  16   SEP #$20
01:F08D   8  16   LDA #$00
01:F08F   8  16   XBA
01:F090   8  16   LDA ($0E),Y       ; The indirect control record has four fields. The first word of the slot scratch holds the base.
01:F092   8  16   TAX
01:F093   8  16   LDA $7F8200,X
01:F097   8  16   STA $18
01:F099   8  16   LDA $11
01:F09B   8  16   BIT #$0E
01:F09D   8  16   BNE $01:F0AB
01:F09F   8  16   AND #$70
01:F0A1   8  16   STA $11
01:F0A3   8  16   LDA $7F8300,X
01:F0A7   8  16   AND #$0F
01:F0A9   8  16   TSB $11
01:F0AB   8  16   INY
01:F0AC   8  16   INY
01:F0AD   8  16   INY
01:F0AE   8  16   LDA ($0E),Y
01:F0B0   8  16   STA $12
01:F0B2   8  16   DEY
01:F0B3   8  16   DEY
01:F0B4   8  16   LDA ($0E),Y
01:F0B6   8  16   STA $16
01:F0B8   8  16   STZ $10
01:F0BA   8  16   REP #$20
01:F0BC  16  16   BIT $0A
01:F0BE  16  16   BPL $01:F0DF      ; A negative parameter selects randomized launch.
01:F0C0  16  16   LDA #$0030
01:F0C3  16  16   STA $1E           ; Gravity 48 and horizontal acceleration zero.
01:F0C5  16  16   JSL $08CB42
01:F0C9  16  16   AND #$000E
01:F0CC  16  16   TAX
01:F0CD  16  16   LDA $EE38,X       ; Select X speed with an even byte displacement.
01:F0D0  16  16   STA $1A
01:F0D2  16  16   JSL $08CB42
01:F0D6  16  16   AND #$000E
01:F0D9  16  16   TAX
01:F0DA  16  16   LDA $EE48,X       ; Independently select Y speed.
01:F0DD  16  16   STA $1C
01:F0DF  16  16   TDC
01:F0E0  16  16   SEC
01:F0E1  16  16   SBC #$1818
01:F0E4  16  16   SEP #$20
01:F0E6   8  16   AND #$20
01:F0E8   8  16   STA $0B           ; Overwrite the parameter with alternating slot parity.
01:F0EA   8  16   INY
01:F0EB   8  16   LDA ($0E),Y
01:F0ED   8  16   JML $08C690       ; Begin the program without advancing position.
```

### 01:F0F1

Test the pre-step position against the camera.

```asm
; Source    M   X   Instruction       Interpretation
01:F0F1   8   8   REP #$20
01:F0F3  16   8   LDA $0C
01:F0F5  16   8   BEQ $01:F108      ; The 23 wall fragments use no bounce line.
01:F0F7  16   8   CMP $08
01:F0F9  16   8   BCS $01:F108
01:F0FB  16   8   STA $08
01:F0FD  16   8   STZ $0C
01:F0FF  16   8   LDA $1C
01:F101  16   8   EOR #$FFFF
01:F104  16   8   INC A
01:F105  16   8   LSR A
01:F106  16   8   STA $1C
01:F108  16   8   SEP #$20
01:F10A   8   8   INC $10           ; Increase age before the window test.
01:F10C   8   8   JSL $00D813
01:F110   8   8   BCC $01:F11F      ; Out of range skips the next integration.
01:F112   8   8   LDA $0A
01:F114   8   8   CMP #$08
01:F116   8   8   BNE $01:F11B
01:F118   8   8   DEC $0A0D
01:F11B   8   8   JML $00DB5C       ; Release without a player or actor pointer.
```

### 01:F11F

Integrate every surviving fragment.

```asm
; Source    M   X   Instruction       Interpretation
01:F11F   8   8   JSL $00D919       ; Subtract 48 per step and move in both axes.
01:F123   8   8   JSL $08C673       ; Advance even on the hidden parity.
01:F127   8   8   LDA $10
01:F129   8   8   LSR A             ; Carry holds age parity.
01:F12A   8   8   LDX $0B
01:F12C   8   8   BEQ $01:F132
01:F12E   8   8   BCS $01:F138      ; Odd slots skip the odd ages.
01:F130   8   8   BRA $01:F134
```

### 01:F132

Alternate the two sets of candidates.

```asm
; Source    M   X   Instruction       Interpretation
01:F132   8   8   BCC $01:F138      ; Even slots skip even ages.
01:F134   8   8   JML $00D859       ; Another visibility test still applies at $00:D859.
```

### 01:F138

Return without the narrower submission test.

```asm
; Source    M   X   Instruction       Interpretation
01:F138   8   8   RTL               ; Motion has already happened.
```

## Sources

- `tools/parity/native_notes/x2-shared-07d47b.json`
- `tools/parity/native_notes/x2-shared-07d6b6.json`
- `docs/parity/native-code/x2/x2-actor-beetron.md`
- `docs/parity/native-code/x2/x2-actor-51.md`
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `docs/parity/native-beetron/README.md`
- `docs/parity/native-beetron/contact.md`
- `tools/parity/test_x2_beetron_walls.py`
- `tools/parity/test_x2_beetron_contacts.py`
- `tools/parity/test_x2_beetron_defeat.py`
- `XSharp.Enemies.X2/Enemies/Functional/Beetron.cs`
- `XSharp.Enemies.Common/ContentEnemy.cs`
- `XSharp.Enemies.X2/X2ActorDispatcher.cs`

## Open questions

- Count alignment as zero. On the entrance approach, repeat a published normal-shot record over the last sixteen visits, retaining the actual 48 HP and actor dispatch. The contact schedule is controlled. At 55 the last hit precedes the wall, so the links survive until the fall begins. At 56 the special action clears both links and a fatal result overrides the pending edit, leaving all six maps closed. At 57 a fatal result follows the six stores and all 24 effect searches. The maps stay open. Fifteen shots instead of sixteen leave three HP and the normal wall retirement.
- At 56 neither link survives, but a nonterminal fall still runs the blink writes with X zero. At 57 the earlier change to direct action four also sends selector $0B through the cleared first pointer, to low WRAM. These scratch accesses do not create active slot records. Their wider consequences were not measured.
- An independent stage 04 event 45 approach at Y 1440 clears both high walls. Holding the camera 88 pixels behind pre-step X through charge produces 119 sweeps, then expiry with 48 HP at (2087 + 208/256,1440). Descent leaves both strips intact and ends at (2597,1700) in the unmodified foreground. The timer, terrain and release match under the controlled camera schedule. Free-play camera behavior remains unmeasured.
- XSharp 999a448e Beetron.cs has a timed fall for charge expiry. The damage path goes through the common hooks, and the specialized OnDeath in Beetron.ContactWait.cs releases both links. The native fatal response instead selects primary four in the enemy update and may release the first link 181 visits later. OpenWall requests a single explosion at the struck origin. Neither this source comparison nor the CPU request traces establish visible or audible output.
