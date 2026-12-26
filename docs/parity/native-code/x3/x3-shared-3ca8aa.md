# X3 — Integer movement selects Hell Crusher tread patches in both the body and the track slot

$3C:A8AA (headerless file offset $1E28AA). D identifies the body on entry, or the tracks throughout their active routine. DBR=$06 selects the coordinate and selector tables. Both widths are eight at boundaries. Each nonzero integer X change selects exactly one new pose regardless of speed. The attached body and tracks independently issue identical four-cell edits throughout entry. The track slot also subtracts its actual integer movement from $1EA2.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body or tracks | +$05 | 2 | Current X in integer pixels. | `00:DD12`, `3C:A193`, `3C:A8AC` |
| Body or tracks | +$22 | 2 | Saved X before this visit. | `00:DD14`, `3C:A195`, `3C:A8AF` |
| Body or tracks | +$36 | 1 | Independent mutable strip index. | `3C:A1B8`, `3C:A776`, `3C:A8CD`, `3C:A8D3`, `3C:A8D9` |
| Tracks | +$03 | 1 | Even byte offset selecting one of six movement states. | `3C:A4E1`, `3C:A53D`, `3C:A55F`, `3C:A57C`, `3C:A591`, `3C:A5A8`, `3C:A5B4` |
| Tracks | +$39 | 1 | Windup then hold countdown. | `3C:A541`, `3C:A550`, `3C:A572`, `3C:A57F` |
| Low WRAM | $1EA2 | 4 | Horizontal and vertical offsets. Only the first word changes with track movement. | `3C:A1A8`, `3C:A1AE`, `3C:A877`, `3C:A87E` |
| WRAM | $7F:CD91 | 1 | Signals shared between body, drills, arm and tracks. | `3C:A533`, `3C:A54B`, `3C:A5B8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3C:A522` | `2E A5` | `3C` | `3C:A52E` | `3C:A4E3` | Attached. |
| `3C:A524` | `50 A5` | `3C` | `3C:A550` | `3C:A4E3` | Delay. |
| `3C:A526` | `62 A5` | `3C` | `3C:A562` | `3C:A4E3` | Travel left. |
| `3C:A528` | `7F A5` | `3C` | `3C:A57F` | `3C:A4E3` | Hold. |
| `3C:A52A` | `94 A5` | `3C` | `3C:A594` | `3C:A4E3` | Travel right. |
| `3C:A52C` | `AB A5` | `3C` | `3C:A5AB` | `3C:A4E3` | Align. |
| `05:E7A7` | `1C ED` | `05` | `05:ED1C` | `02:C433` | Selector 8 reads four maps from $05:ED89. |
| `05:E7A9` | `25 ED` | `05` | `05:ED25` | `02:C433` | Selector 9 reads from $05:ED91. |
| `05:E7AB` | `2E ED` | `05` | `05:ED2E` | `02:C433` | Selector 10 reads from $05:ED99. |
| `3C:A105` | `F3 D7 02` | encoded | `02:D7F3` | `3C:A104` | Move X. |
| `3C:A10D` | `AA A8` | `3C` | `3C:A8AA` | `3C:A10C` | Body tread call. |
| `3C:A110` | `E4 A6` | `3C` | `3C:A6E4` | `3C:A10F` | Entry gate. |
| `3C:A125` | `EF D1 04` | encoded | `04:D1EF` | `3C:A124` | Release input wait. |
| `3C:A4E7` | `6D A8` | `3C` | `3C:A86D` | `3C:A4E6` | Offset adjustment. |
| `3C:A51F` | `AA A8` | `3C` | `3C:A8AA` | `3C:A51E` | Track tread call. |
| `3C:A531` | `05 A8` | `3C` | `3C:A805` | `3C:A530` | Follow owner. |
| `3C:A567` | `F7 C0 04` | encoded | `04:C0F7` | `3C:A566` | Terrain probe. |
| `3C:A577` | `77 D5 04` | encoded | `04:D577` | `3C:A576` | Impact pulse. |
| `3C:A599` | `21 A7` | `3C` | `3C:A721` | `3C:A598` | Right clamp. |
| `3C:A5B0` | `0E A7` | `3C` | `3C:A70E` | `3C:A5AF` | Alignment gate. |
| `3C:A8DC` | `63 A7` | `3C` | `3C:A763` | `3C:A8DB` | Tread patch. |
| `3C:A77C` | `11 C4 02` | encoded | `02:C411` | `3C:A77B` | Stage directory. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C4CC` | `0344CC` | `3C:A778` | 3 | 1 | 1 | 3 | Only the three states produced by the helper. Adjacent byte 11 is outside this sequence. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:DD10

Before ordinary dispatch.

```asm
; Source    M   X   Instruction       Interpretation
00:DD10   8   8   REP #$20          ; Snapshot integer positions into +$22 and +$24 before invoking each enemy.
00:DD12  16   8   LDA $05
00:DD14  16   8   STA $22
00:DD16  16   8   LDA $08
00:DD18  16   8   STA $24
00:DD1A  16   8   SEP #$20
```

### 3C:A100

Body setup step six.

```asm
; Source    M   X   Instruction       Interpretation
3C:A100   8   8   JSL $02D636
3C:A104   8   8   JSL $02D7F3       ; Apply -$0240 horizontally.
3C:A108   8   8   JSL $04B94A
3C:A10C   8   8   JSR $A8AA         ; Update the body copy of the strip phase before testing entry completion.
3C:A10F   8   8   JSR $A6E4
3C:A112   8   8   BNE $3C:A128      ; A nonzero result leaves the entry mode intact.
3C:A114   8   8   LDA #$02
3C:A116   8   8   STA $01
3C:A118   8   8   STZ $02
3C:A11A   8   8   STZ $03
3C:A11C   8   8   STZ $35
3C:A11E   8   8   STZ $3C
3C:A120   8   8   LDA #$3C
3C:A122   8   8   STA $39           ; Switch to active body mode with sixty idle visits.
3C:A124   8   8   JSL $04D1EF
3C:A128   8   8   RTS
```

### 3C:A16D

Track setup from owner DP.

```asm
; Source    M   X   Instruction       Interpretation
3C:A16D   8   8   JSL $02E15C
3C:A171   8   8   LDA #$0C
3C:A173   8   8   STA $12
3C:A175   8   8   LDA #$0D
3C:A177   8   8   STA $28
3C:A179   8   8   LDA #$02
3C:A17B   8   8   STA $01
3C:A17D   8   8   LDA #$04
3C:A17F   8   8   STA $02           ; Active secondary offset four.
3C:A181   8   8   STZ $03
3C:A183   8   8   STZ $35
3C:A185   8   8   REP #$30
3C:A187  16  16   LDY #$0004        ; Offset four selects (0,+32).
3C:A18A  16  16   LDX $3E
3C:A18C  16  16   LDA $0005,X
3C:A18F  16  16   CLC
3C:A190  16  16   ADC $C4BC,Y
3C:A193  16  16   STA $05
3C:A195  16  16   STA $22           ; Initialize the previous integer X to the new value.
3C:A197  16  16   LDA $0008,X
3C:A19A  16  16   CLC
3C:A19B  16  16   ADC $C4BE,Y
3C:A19E  16  16   STA $08
3C:A1A0  16  16   STA $24
3C:A1A2  16  16   STA $1EA0         ; Keep the absolute track Y separately.
3C:A1A5  16  16   LDA #$FA00
3C:A1A8  16  16   STA $1EA2         ; Initial horizontal offset.
3C:A1AB  16  16   LDA #$FE80
3C:A1AE  16  16   STA $1EA4         ; Initial vertical offset differs by $100 from the hidden value.
3C:A1B1  16  16   SEP #$30
3C:A1B3   8   8   LDA #$13
3C:A1B5   8   8   STA $00C1
3C:A1B8   8   8   STZ $36           ; Start with strip index zero.
3C:A1BA   8   8   RTS
```

### 3C:A4E1

After the support test, before carrying the rider.

```asm
; Source    M   X   Instruction       Interpretation
3C:A4E1   8   8   LDX $03           ; Dispatch the current track mode and adjust the offset from the resulting integer displacement.
3C:A4E3   8   8   JSR ($A522,X)
3C:A4E6   8   8   JSR $A86D
```

### 3C:A51E

After contact processing.

```asm
; Source    M   X   Instruction       Interpretation
3C:A51E   8   8   JSR $A8AA         ; The track copy updates even when the body is already active.
3C:A521   8   8   RTS
```

### 3C:A52E

Attached track.

```asm
; Source    M   X   Instruction       Interpretation
3C:A52E   8   8   LDY #$04
3C:A530   8   8   JSR $A805         ; Copy owner X first.
3C:A533   8   8   LDA $7FCD91
3C:A537   8   8   CMP #$03          ; Signal 3 is posted when the owner finishes lifting.
3C:A539   8   8   BNE $3C:A545
3C:A53B   8   8   LDA #$02
3C:A53D   8   8   STA $03
3C:A53F   8   8   LDA #$60
3C:A541   8   8   STA $39           ; Start the 96-visit delay.
3C:A543   8   8   BRA $3C:A54F
```

### 3C:A545

Attached acknowledgment.

```asm
; Source    M   X   Instruction       Interpretation
3C:A545   8   8   CMP #$02          ; Signal 2 becomes 5 after the earlier body and arm have both had a chance to see it.
3C:A547   8   8   BNE $3C:A54F
3C:A549   8   8   LDA #$05
3C:A54B   8   8   STA $7FCD91
3C:A54F   8   8   RTS
```

### 3C:A550

Wait before the outward pass.

```asm
; Source    M   X   Instruction       Interpretation
3C:A550   8   8   DEC $39
3C:A552   8   8   BNE $3C:A561
3C:A554   8   8   REP #$20
3C:A556  16   8   LDA #$FD00        ; Set -3 pixels per visit only on expiration. Motion begins on the next visit.
3C:A559  16   8   STA $1A
3C:A55B  16   8   SEP #$20
3C:A55D   8   8   LDA #$04
3C:A55F   8   8   STA $03
3C:A561   8   8   RTS
```

### 3C:A562

Travel left.

```asm
; Source    M   X   Instruction       Interpretation
3C:A562   8   8   JSL $02D7F3
3C:A566   8   8   JSL $04C0F7       ; Resolve against foreground terrain.
3C:A56A   8   8   LDA $2B
3C:A56C   8   8   BIT #$02          ; Require mask 2 at the corrected position.
3C:A56E   8   8   BEQ $3C:A57E
3C:A570   8   8   LDA #$78          ; Hold 120 visits.
3C:A572   8   8   STA $39
3C:A574   8   8   LDA #$3C
3C:A576   8   8   JSL $04D577       ; Request 60 units of horizontal shake.
3C:A57A   8   8   LDA #$06
3C:A57C   8   8   STA $03
3C:A57E   8   8   RTS
```

### 3C:A57F

Wait after impact.

```asm
; Source    M   X   Instruction       Interpretation
3C:A57F   8   8   DEC $39
3C:A581   8   8   BNE $3C:A593
3C:A583   8   8   REP #$20
3C:A585  16   8   LDA $1A
3C:A587  16   8   EOR #$FFFF        ; Negate velocity to +3 pixels at expiration.
3C:A58A  16   8   INC A
3C:A58B  16   8   STA $1A
3C:A58D  16   8   SEP #$20
3C:A58F   8   8   LDA #$08
3C:A591   8   8   STA $03
3C:A593   8   8   RTS
```

### 3C:A594

Travel right.

```asm
; Source    M   X   Instruction       Interpretation
3C:A594   8   8   JSL $02D7F3
3C:A598   8   8   JSR $A721         ; Clamp integer X to $10D0.
3C:A59B   8   8   BNE $3C:A5AA
3C:A59D   8   8   REP #$20
3C:A59F  16   8   LDA #$FE80        ; Align at -1.5 pixels per visit starting next visit.
3C:A5A2  16   8   STA $1A
3C:A5A4  16   8   SEP #$20
3C:A5A6   8   8   LDA #$0A
3C:A5A8   8   8   STA $03
3C:A5AA   8   8   RTS
```

### 3C:A5AB

Align with the body.

```asm
; Source    M   X   Instruction       Interpretation
3C:A5AB   8   8   JSL $02D7F3
3C:A5AF   8   8   JSR $A70E         ; Stop when the owner is at or to the right of the moving tracks.
3C:A5B2   8   8   BNE $3C:A5BC
3C:A5B4   8   8   STZ $03
3C:A5B6   8   8   LDA #$05
3C:A5B8   8   8   STA $7FCD91       ; The attached transition posts 5 for the body on its next visit.
3C:A5BC   8   8   RTS
```

### 3C:A6E4

Entry boundary.

```asm
; Source    M   X   Instruction       Interpretation
3C:A6E4   8   8   REP #$20
3C:A6E6  16   8   LDA $05
3C:A6E8  16   8   SEC
3C:A6E9  16   8   SBC $1E5D
3C:A6EC  16   8   CMP #$0090        ; Unsigned compare of body X minus the logical left edge against 144.
3C:A6EF  16   8   SEP #$20
3C:A6F1   8   8   BCS $3C:A6F6
3C:A6F3   8   8   LDA #$00          ; A low zero sets Z and completes entry.
3C:A6F5   8   8   RTS
```

### 3C:A6F6

Entry still moving.

```asm
; Source    M   X   Instruction       Interpretation
3C:A6F6   8   8   LDA #$01          ; A low one clears Z.
3C:A6F8   8   8   RTS
```

### 3C:A70E

Alignment distance.

```asm
; Source    M   X   Instruction       Interpretation
3C:A70E   8   8   REP #$30
3C:A710  16  16   LDX $3E
3C:A712  16  16   LDA $0005,X
3C:A715  16  16   CMP $05           ; Compare owner X with track X. The subsequent BPL uses bit 15 of the difference.
3C:A717  16  16   SEP #$30
3C:A719   8   8   BPL $3C:A71E
3C:A71B   8   8   LDA #$01
3C:A71D   8   8   RTS
```

### 3C:A71E

Aligned.

```asm
; Source    M   X   Instruction       Interpretation
3C:A71E   8   8   LDA #$00          ; No integer snap here. Attached follow on the next visit copies the owner X.
3C:A720   8   8   RTS
```

### 3C:A721

Right boundary.

```asm
; Source    M   X   Instruction       Interpretation
3C:A721   8   8   REP #$20
3C:A723  16   8   LDA $05
3C:A725  16   8   CMP #$10D0        ; Absolute 4304, local 208 with left edge 4096. BPL uses the sign of the difference.
3C:A728  16   8   SEP #$20
3C:A72A   8   8   BPL $3C:A72F
3C:A72C   8   8   LDA #$01
3C:A72E   8   8   RTS
```

### 3C:A72F

Reached the bound.

```asm
; Source    M   X   Instruction       Interpretation
3C:A72F   8   8   REP #$20          ; Only the integer position is clamped. Return with Z set.
3C:A731  16   8   LDA #$10D0
3C:A734  16   8   STA $05
3C:A736  16   8   SEP #$20
3C:A738   8   8   LDA #$00
3C:A73A   8   8   RTS
```

### 3C:A763

Tread patch.

```asm
; Source    M   X   Instruction       Interpretation
3C:A763   8   8   REP #$20
3C:A765  16   8   LDA #$0B60        ; Fixed background coordinates ($0B60,$01B0).
3C:A768  16   8   STA $002C
3C:A76B  16   8   LDA #$01B0
3C:A76E  16   8   STA $002E
3C:A771  16   8   AND #$00FF        ; Clear B before loading the selector.
3C:A774  16   8   SEP #$20
3C:A776   8   8   LDY $36
3C:A778   8   8   LDA $C4CC,Y       ; Phases 0,1,2 select 8,9,10.
3C:A77B   8   8   JSL $02C411       ; The patcher preserves D, DBR and P. The work registers are scratch.
3C:A77F   8   8   RTS
```

### 3C:A86D

Track scroll adjustment.

```asm
; Source    M   X   Instruction       Interpretation
3C:A86D   8   8   REP #$20
3C:A86F  16   8   LDA $05
3C:A871  16   8   SEC
3C:A872  16   8   SBC $22
3C:A874  16   8   STA $0000         ; Save integer delta in absolute low WRAM.
3C:A877  16   8   LDA $1EA2
3C:A87A  16   8   SEC
3C:A87B  16   8   SBC $0000         ; Offset decreases by the same amount. A retains the new word and flags come from SBC.
3C:A87E  16   8   STA $1EA2
3C:A881  16   8   SEP #$20
3C:A883   8   8   RTS
```

### 3C:A8AA

No displacement or negative difference.

```asm
; Source    M   X   Instruction       Interpretation
3C:A8AA   8   8   REP #$20
3C:A8AC  16   8   LDA $05
3C:A8AE  16   8   SEC
3C:A8AF  16   8   SBC $22           ; Binary subtraction modulo 65536. BPL uses N without overflow correction.
3C:A8B1  16   8   BEQ $3C:A8DE      ; Zero skips all writes. Z and C set, N and V clear.
3C:A8B3  16   8   BPL $3C:A8C1
3C:A8B5  16   8   SEP #$20
3C:A8B7   8   8   LDA $36
3C:A8B9   8   8   BEQ $3C:A8D1      ; Left motion converts 0 to 1, 1 to 2, anything else to 0.
3C:A8BB   8   8   CMP #$01
3C:A8BD   8   8   BEQ $3C:A8D7
3C:A8BF   8   8   BRA $3C:A8CD
```

### 3C:A8C1

Positive difference.

```asm
; Source    M   X   Instruction       Interpretation
3C:A8C1   8   8   SEP #$20          ; Right motion converts 0 to 2, 1 to 0 and anything else to 1.
3C:A8C3   8   8   LDA $36
3C:A8C5   8   8   BEQ $3C:A8D7
3C:A8C7   8   8   CMP #$01
3C:A8C9   8   8   BEQ $3C:A8CD
3C:A8CB   8   8   BRA $3C:A8D1
```

### 3C:A8CD

Phase zero.

```asm
; Source    M   X   Instruction       Interpretation
3C:A8CD   8   8   STZ $36           ; Clear the actor-local index.
3C:A8CF   8   8   BRA $3C:A8DB
```

### 3C:A8D1

Phase one.

```asm
; Source    M   X   Instruction       Interpretation
3C:A8D1   8   8   LDA #$01          ; Choose the strip starting at $48.
3C:A8D3   8   8   STA $36
3C:A8D5   8   8   BRA $3C:A8DB
```

### 3C:A8D7

Phase two and patch join.

```asm
; Source    M   X   Instruction       Interpretation
3C:A8D7   8   8   LDA #$02
3C:A8D9   8   8   STA $36
3C:A8DB   8   8   JSR $A763         ; All three changed cases update the four cells.
3C:A8DE   8   8   SEP #$20          ; The stationary path reaches SEP with M16. In both cases M is eight at RTS.
3C:A8E0   8   8   RTS
```

### 02:C433

Stage 07 patch lookup.

```asm
; Source    M   X   Instruction       Interpretation
02:C433  16  16   LDA $E739,X       ; Use the same secondary directory as the six wall edits.
02:C436  16  16   STA $20
```

## Sources

- `docs/parity/native-code/x3/x3-actor-hell-crusher.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-actor-36.md`
- `docs/enemies/native/review/X3-HellCrusher.md`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusher.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherPart.cs`
- `XSharp.Enemies.X3/Enemies/Functional/HellCrusherArt.cs`

## Open questions

- Regression. test_x3_hell_crusher.py checks both directions, wrapping, stale phase $FF and no displacement. In the loaded scene 8 each of 107 entry moves writes $7E:B76C..B773 twice in the repeating order $48..4B, $4C..4F, $3C..3F. The final local X is 143.25 and $1EA2=$FAF1. The following idle visit leaves the previous strip in place.
- With the vertical attack selected at visit 1 and available effects, the track offsets 2/4/6/8/10/0 appear on visits 117/213/244/364/416/459. Terrain stops leftward movement at local X=52. The second trip reaches X=208 and aligns with the owner at X=143.
- XSharp. HellCrusher.AdvanceTracks contains matching speed and hold constants. HellCrusherArt.Pose derives TreadPose from age divided by two during selected movement phases and returns zero in idle. The CPU strip index follows integer movement and persists in idle. Compare the rendered composition separately from these WRAM transactions.
