# X2 — Two short-lived effects and a thirty-visit wait before the weapon demonstration

Entry `$00:AA16` at file offset `$002A16` in the unheadered image. The state-six color descent reaches $00:AA0D with a negative +$35. That call writes +$34=30 and selects state eight. On the next visit $AA16 selects state ten with substate zero. The first two substate visits create effects immediately. Only after the second effect is the counter reloaded and decremented on later visits. D=$0D18, DBR=$06, M8/X8 and binary mode. For the first effect, arms bit $02 in $1FD0 chooses parameter $33 over $32. The next effect always uses $34, followed by spatial request $1D at the same integer X. Thirty more visits select the previously reviewed player sequence at offset twelve.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Parent D | +$01 | 2 | Even phase and nested byte offset. | `00:AA13`, `00:AA18`, `00:AA1A`, `00:AA1D`, `00:AA3A`, `00:AA4E`, `00:AA57`, `00:AA59` |
| Parent D | +$34 | 1 | Thirty written twice. Only the second write precedes a local decrement. | `00:AA0F`, `00:AA4A`, `00:AA51` |
| Low WRAM | $1FD0 | 1 | Bit one chooses the first effect. | `00:AA28`, `00:AA2B` |
| Effect X | +$00 | 4 | Enable byte, initialization byte and zero selector word. | `00:AA63`, `00:AA77`, `00:AA7C` |
| Effect X | +$0A | 2 | Type $10 then parameter $32, $33 or $34. | `00:AA68`, `00:AA6C` |
| Effect X | +$11 | 1 | Attribute $3D. | `00:AA71` |
| Effect X | +$18 | 1 | Tile page cleared before initialization. | `00:AA74` |
| Effect X | +$05 | 2 | Parent integer X at spawn. | `00:AA7F`, `00:AA81` |
| Effect X | +$08 | 2 | Parent integer Y at spawn. | `00:AA84`, `00:AA86` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:AA22` | `28 AA` | `00` | `00:AA28` | `00:AA1F` | First effect. |
| `00:AA24` | `3D AA` | `00` | `00:AA3D` | `00:AA1F` | Second effect and spatial command. |
| `00:AA26` | `51 AA` | `00` | `00:AA51` | `00:AA1F` | Wait and advance. |
| `00:AA36` | `5C AA` | `00` | `00:AA5C` | `00:AA35` | Pass the selected parameter in A. |
| `00:AA40` | `5C AA` | `00` | `00:AA5C` | `00:AA3F` | Always request parameter $34. |
| `00:AA45` | `1E 85 00` | encoded | `00:851E` | `00:AA44` | Issue command $1D with the signed X displacement argument. |
| `00:AA60` | `97 DA 00` | encoded | `00:DA97` | `00:AA5F` | Search the effect pool. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:AA0D

Existing exit from the color descent.

```asm
; Source    M   X   Instruction       Interpretation
00:AA0D   8   8   LDA #$1E          ; The value 30 is written here and again at $AA4A.
00:AA0F   8   8   STA $34
00:AA11   8   8   LDA #$08
00:AA13   8   8   STA $01           ; Select offset eight.
00:AA15   8   8   RTS
```

### 00:AA16

One visit to change phases.

```asm
; Source    M   X   Instruction       Interpretation
00:AA16   8   8   LDA #$0A
00:AA18   8   8   STA $01           ; Offset ten selects the next dispatcher.
00:AA1A   8   8   STZ $02           ; Clear the substate even if its previous byte was nonzero.
00:AA1C   8   8   RTS
```

### 00:AA1D

Second-level table.

```asm
; Source    M   X   Instruction       Interpretation
00:AA1D   8   8   LDX $02           ; Use the substate directly.
00:AA1F   8   8   JMP ($AA22,X)     ; Three short handlers addressed by byte offset.
```

### 00:AA28

First effect selection.

```asm
; Source    M   X   Instruction       Interpretation
00:AA28   8   8   LDA $1FD0         ; Read the live armor byte again.
00:AA2B   8   8   BIT #$02          ; Test the arms bit.
00:AA2D   8   8   BNE $00:AA33      ; Set selects $33.
00:AA2F   8   8   LDA #$32
00:AA31   8   8   BRA $00:AA35      ; Without arms, use $32.
```

### 00:AA33

Create one effect then return.

```asm
; Source    M   X   Instruction       Interpretation
00:AA33   8   8   LDA #$33          ; Arms present.
00:AA35   8   8   JSR $AA5C         ; Pass the selected parameter in A.
00:AA38   8   8   LDA #$02
00:AA3A   8   8   STA $02           ; Do not decrement the existing count.
00:AA3C   8   8   RTS
```

### 00:AA3D

Second effect visit.

```asm
; Source    M   X   Instruction       Interpretation
00:AA3D   8   8   LDA #$34
00:AA3F   8   8   JSR $AA5C         ; Always request parameter $34.
00:AA42   8   8   LDA #$1D
00:AA44   8   8   JSL $00851E       ; Issue command $1D with the signed X displacement argument.
00:AA48   8   8   LDA #$1E
00:AA4A   8   8   STA $34           ; Restart the counter from thirty.
00:AA4C   8   8   LDA #$04
00:AA4E   8   8   STA $02           ; Select the decrement substate.
00:AA50   8   8   RTS
```

### 00:AA51

Existing handoff to the player sequence.

```asm
; Source    M   X   Instruction       Interpretation
00:AA51   8   8   DEC $34           ; Predecrement once per later visit.
00:AA53   8   8   BNE $00:AA5B      ; Retain offset ten while nonzero.
00:AA55   8   8   LDA #$0C
00:AA57   8   8   STA $01           ; Next visit selects the player sequence.
00:AA59   8   8   STZ $02           ; Start its substate at zero.
00:AA5B   8   8   RTS
```

### 00:AA5C

Store the effect even when the allocator reports failure.

```asm
; Source    M   X   Instruction       Interpretation
00:AA5C   8   8   REP #$10          ; Preserve byte A and use word indexes.
00:AA5E   8  16   PHA               ; Save parameter across allocation.
00:AA5F   8  16   JSL $00DA97       ; Search the effect pool.
00:AA63   8  16   INC $0000,X       ; No result test before incrementing the destination byte.
00:AA66   8  16   LDA #$10
00:AA68   8  16   STA $000A,X       ; Effect type $10.
00:AA6B   8  16   PLA
00:AA6C   8  16   STA $000B,X       ; Restore parameter into the effect.
00:AA6F   8  16   LDA #$3D
00:AA71   8  16   STA $0011,X       ; Fixed attribute $3D.
00:AA74   8  16   STZ $0018,X
00:AA77   8  16   STZ $0001,X       ; Clear initialization byte.
00:AA7A   8  16   REP #$20
00:AA7C  16  16   STZ $0002,X       ; Clear dispatch and substate together. The next dispatch after initialization tests the animation sign.
00:AA7F  16  16   LDA $05
00:AA81  16  16   STA $0005,X       ; Copy integer X.
00:AA84  16  16   LDA $08
00:AA86  16  16   STA $0008,X       ; Copy integer Y.
00:AA89  16  16   SEP #$30          ; This allocator wrapper restores both byte widths.
00:AA8B   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-boss-victory.md`
- `docs/parity/native-code/x2/x2-pool-f653-42.md`
- `docs/parity/native-code/x2/x2-shared-00acff.md`
- `docs/parity/native-code/x2/x2-shared-00abcc.md`
- `XSharp/Engine/BaseEngine.cs`
- `docs/parity/native-code/x2/x2-service-08b97c.md`
- `docs/parity/native-code/x2/x2-shared-00c4ec.md`
- `docs/parity/native-code/x2/x2-capsule.md`
- `docs/parity/native-code/x2/x2-actor-crash-roader.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `XSharp/Engine/PlayerArmorGraphics.cs`
- `XSharp/Engine/Demos/BizHawkStart.cs`
- `XSharp/Engine/Games/GameManager.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `tools/parity/test_x2_bank00_award.py`

## Open questions

- The isolated phase test covers masks zero, two, four and fifteen. A source X=128 and comparison X=130 produce argument $FF. The integrated path skips no phases and supplies ready status, empty device count and zero polar displacements. Visit 116 changes to offset eight, 117 to ten, 118 and 119 create the two effects and 149 selects offset twelve. At 125 there are still 22 active effect records, at 126 there are 21 and at 129 there are 20. No complete-pool failure occurs in this test.
- The forced saturated-pool test shows a distinct contract from the existing conditional type $42 producer. $AA5C writes at the exhausted X=$1D18. The stores extend through $1D30 into the next record region and leave the supplied guards intact. The release and placement of any displaced objects would need a live scene. The normal count observed here is below the forty-slot limit.
- BaseEngine.BeginBossVictory schedules a delayed player departure in its non-walk branch. That timer cannot establish the number of visits to these post-stage handlers. In particular, the first +$34=30 store is overwritten before use. The forced arm selection follows BizHawkStart.DecodeArmor. In the ArmorParts enum the arms have value four. Compare the post-stage admission, skip inputs and task interleaving separately.
