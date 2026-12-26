# X2 — Wire Sponge entry, hook acknowledgement and health release

Entry `$04:9A56` at file offset `$021A56` in the unheadered image. X2 USA with D at the type 3 ID $23 body, DBR=$06, M8, X8 and binary arithmetic on entry. This fills the loading and falling continuations between the dispatch and the existing hook and link allocation notes. The body starts the ordinary loader, polls $0040, uses camera page coordinates and falls two pixels per eligible visit. Landing selects pose 13. After its marker the body stops advancing the pose until the hook writes $80 into the body flags. The hook keeps a full twenty-count delay on that acknowledgement visit.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $23 | $01 | 1 | Introduction until the full-HP pulse. | `04:9A81`, `04:9C65` |
| Type 3 ID $23 | $02 | 1 | Introduction action offset. | `04:9A35`, `04:9A50`, `04:9A85`, `04:9C67` |
| Type 3 ID $23 | $03 | 1 | Entry step byte. | `04:9B00`, `04:9B1C`, `04:9BE7`, `04:9BFA`, `04:9C07`, `04:9C69` |
| Type 3 ID $23 | $0F | 1 | Marker bit 6, acknowledgement bit 7. | `04:9BF4`, `04:9C01`, `04:9C36` |
| Type 3 ID $23 | $20 | 2 | Bank-$06 contact shape. | `04:9AEA` |
| Type 3 ID $23 | $27 | 1 | HP with pulse bit. | `04:9A97`, `04:9C4F`, `04:9C5A` |
| Type 3 ID $23 | $33 | 1 | Landing inhibit, pause and fill interval. | `04:9AFE`, `04:9BD1`, `04:9BE9`, `04:9C14`, `04:9C27`, `04:9C47` |
| Type 3 ID $23 | $35 | 2 | Horizontal camera reference plus sixteen. | `04:9C89` |
| Type 3 ID $23 | $39 | 1 | Modulo-six link clock. | `04:9BB0`, `04:9BB8` |
| Type 3 ID $23 | $3D | 1 | Cleared twice before the first step. | `04:9A89`, `04:9A8B` |
| Main ID $10/$06 | $3A | 1 | Hold and spin timer. | `03:D9E0`, `03:DA02`, `03:DA08` |
| Low WRAM | $0040 | 1 | Loader task header. | `04:9A78` |
| Low WRAM | $1F1F | 2 | Current boss direct page. | `04:9AED` |
| Low WRAM | $1F39 | 1 | Optional command gate. | `04:9A5C`, `04:9C75` |
| WRAM | $7F:CD90 | 1 | Extension counter. | `04:9B5E`, `04:9BBA`, `04:9BBF` |
| WRAM | $7F:CD91 | 1 | Landing signal. | `04:9AB9`, `04:9BD7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:9A3A` | `40 9A` | `04` | `04:9A40` | `04:9A37` | introduction offset $00. |
| `04:9A3C` | `78 9A` | `04` | `04:9A78` | `04:9A37` | introduction offset $02. |
| `04:9A3E` | `00 9B` | `04` | `04:9B00` | `04:9A37` | introduction offset $04. |
| `04:9B0A` | `1A 9B` | `04` | `04:9B1A` | `04:9B02` | entry step offset $00. |
| `04:9B0C` | `B0 9B` | `04` | `04:9BB0` | `04:9B02` | entry step offset $02. |
| `04:9B0E` | `F4 9B` | `04` | `04:9BF4` | `04:9B02` | entry step offset $04. |
| `04:9B10` | `01 9C` | `04` | `04:9C01` | `04:9B02` | entry step offset $06. |
| `04:9B12` | `14 9C` | `04` | `04:9C14` | `04:9B02` | entry step offset $08. |
| `04:9B14` | `27 9C` | `04` | `04:9C27` | `04:9B02` | entry step offset $0A. |
| `04:9B16` | `36 9C` | `04` | `04:9C36` | `04:9B02` | entry step offset $0C. |
| `04:9B18` | `47 9C` | `04` | `04:9C47` | `04:9B02` | entry step offset $0E. |
| `04:9AE8` | `89 C9` | `06` | `06:C989` | `04:9AE7` | Bank-$06 standing collision descriptor. |
| `04:9A41` | `DF E2 08` | encoded | `08:E2DF` | `04:9A40` | Z set identifies the rematch. |
| `04:9A4C` | `35 A7` | `04` | `04:A735` | `04:9A4B` | Skip directly to the existing completion path. |
| `04:9A53` | `DD DC 08` | encoded | `08:DCDD` | `04:9A52` | Call the common player entry lock. |
| `04:9A59` | `9D 84 00` | encoded | `00:849D` | `04:9A58` | Request command $58. |
| `04:9A65` | `57 84 00` | encoded | `00:8457` | `04:9A64` | Request command $27 only when enabled. |
| `04:9A69` | `DF E2 08` | encoded | `08:E2DF` | `04:9A68` | Recheck rematch after the commands. |
| `04:9A74` | `18 AD 00` | encoded | `00:AD18` | `04:9A73` | Schedule the $00:AD38 task. |
| `04:9A7E` | `22 DA 00` | encoded | `00:DA22` | `04:9A7D` | Initialize the type-three record. |
| `04:9AF9` | `90 C6 08` | encoded | `08:C690` | `04:9AF8` | Set pose twelve. |
| `04:9B26` | `1C DB 00` | encoded | `00:DB1C` | `04:9B25` | Allocate a main projectile. |
| `04:9BC4` | `AF D9 00` | encoded | `00:D9AF` | `04:9BC3` | Integrate both speeds without applying gravity. |
| `04:9BC8` | `5E CD 08` | encoded | `08:CD5E` | `04:9BC7` | Resolve terrain on the moved actor. |
| `04:9BE2` | `90 C6 08` | encoded | `08:C690` | `04:9BE1` | Set landing pose thirteen. |
| `04:9BF0` | `73 C6 08` | encoded | `08:C673` | `04:9BEF` | Advance the active pose after either result. |
| `04:9BFD` | `73 C6 08` | encoded | `08:C673` | `04:9BFC` | Tick even on the transition visit. |
| `04:9C0C` | `90 C6 08` | encoded | `08:C690` | `04:9C0B` | Set pose zero. |
| `04:9C1F` | `90 C6 08` | encoded | `08:C690` | `04:9C1E` | Set pose five. |
| `04:9C32` | `90 C6 08` | encoded | `08:C690` | `04:9C31` | Set pose seventeen. |
| `04:9C43` | `73 C6 08` | encoded | `08:C673` | `04:9C42` | Tick the script even on the marker. |
| `04:9C5F` | `1E 85 00` | encoded | `00:851E` | `04:9C5E` | Queue command $15. |
| `04:9C6C` | `02 DD 08` | encoded | `08:DD02` | `04:9C6B` | Release the player. |
| `04:9C72` | `90 C6 08` | encoded | `08:C690` | `04:9C71` | Set pose zero. |
| `04:9C7E` | `57 84 00` | encoded | `00:8457` | `04:9C7D` | Request command $1A. |
| `03:DA11` | `90 C6 08` | encoded | `08:C690` | `03:DA10` | Install pose $23. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:9A35

Existing introduction dispatch anchoring the bank-local table.

```asm
; Source    M   X   Instruction       Interpretation
04:9A35   8   8   LDX $02           ; Read an even byte offset.
04:9A37   8   8   JMP ($9A3A,X)     ; Use the word at that displacement in the local table.
```

### 04:9A40

Existing admission gate.

```asm
; Source    M   X   Instruction       Interpretation
04:9A40   8   8   JSL $08E2DF       ; Z set identifies the rematch.
04:9A44   8   8   BEQ $04:9A4E
04:9A46   8   8   BIT $1FC5         ; Inspect cleared bit six through V only in the ordinary room.
04:9A49   8   8   BVC $04:9A4E
04:9A4B   8   8   JMP $A735         ; Skip directly to the existing completion path.
```

### 04:9A4E

Requests after the player lock.

```asm
; Source    M   X   Instruction       Interpretation
04:9A4E   8   8   LDA #$02
04:9A50   8   8   STA $02           ; Select the busy poll.
04:9A52   8   8   JSL $08DCDD       ; Call the common player entry lock.
04:9A56   8   8   LDA #$58
04:9A58   8   8   JSL $00849D       ; Request command $58.
04:9A5C   8   8   LDA $001F39       ; Long load from bank zero gates the following command.
04:9A60   8   8   BEQ $04:9A68
04:9A62   8   8   LDA #$27
04:9A64   8   8   JSL $008457       ; Request command $27 only when enabled.
04:9A68   8   8   JSL $08E2DF       ; Recheck rematch after the commands.
04:9A6C   8   8   BEQ $04:9A77      ; Rematch skips scheduling the ordinary request.
04:9A6E   8   8   LDA #$07
04:9A70   8   8   STA $1F18         ; Select load index seven.
04:9A73   8   8   JSL $00AD18       ; Schedule the $00:AD38 task.
04:9A77   8   8   RTS
```

### 04:9A78

Busy return and body defaults.

```asm
; Source    M   X   Instruction       Interpretation
04:9A78   8   8   LDA $0040         ; Wait while the task header is nonzero.
04:9A7B   8   8   BNE $04:9A77      ; Return without repeating requests.
04:9A7D   8   8   JSL $00DA22       ; Initialize the type-three record.
04:9A81   8   8   STZ $01           ; Keep the introduction major state until fill ends.
04:9A83   8   8   LDA #$04
04:9A85   8   8   STA $02           ; Select the last introduction action.
04:9A87   8   8   STZ $03
04:9A89   8   8   STZ $3D           ; Clear the previous-action field.
04:9A8B   8   8   STZ $3D           ; Clear the same byte again.
04:9A8D   8   8   LDA $11
04:9A8F   8   8   AND #$0E
04:9A91   8   8   STA $38           ; Save attribute bits one through three.
04:9A93   8   8   LDA #$05
04:9A95   8   8   STA $26           ; Set contact damage five.
04:9A97   8   8   STZ $27           ; Begin with zero visible HP.
04:9A99   8   8   LDA #$09
04:9A9B   8   8   STA $28           ; Set weapon receiver row nine.
04:9A9D   8   8   LDA #$04
04:9A9F   8   8   STA $12           ; Select submission class four.
04:9AA1   8   8   STZ $37           ; Clear flash time.
04:9AA3   8   8   LDA #$00
04:9AA5   8   8   STA $7FCD92       ; Clear six shared bytes starting at $CD92 and ending with $CD91.
04:9AA9   8   8   STA $7FCD93
04:9AAD   8   8   STA $7FCD94
04:9AB1   8   8   STA $7FCD95
04:9AB5   8   8   STA $7FCD96
04:9AB9   8   8   STA $7FCD91       ; The separate extension count at $CD90 is still intact.
```

### 04:9ABD

Existing page masks and the immediate hook initialization path.

```asm
; Source    M   X   Instruction       Interpretation
04:9ABD   8   8   REP #$21
04:9ABF  16   8   LDA #$00D0
04:9AC2  16   8   LDX $1FAD
04:9AC5  16   8   CPX #$0C          ; Stage twelve chooses the alternate offset.
04:9AC7  16   8   BNE $04:9ACC
04:9AC9  16   8   LDA #$00C0        ; Use 192 instead of 208.
04:9ACC  16   8   STA $0000
04:9ACF  16   8   LDA $1E5D
04:9AD2  16   8   AND #$1F00        ; Mask camera X down to its page in the low thirteen bits.
04:9AD5  16   8   CLC
04:9AD6  16   8   ADC $0000
04:9AD9  16   8   STA $05           ; Install body X.
04:9ADB  16   8   LDA $1E60
04:9ADE  16   8   AND #$1F00        ; Apply the same mask to camera Y.
04:9AE1  16   8   STA $08
04:9AE3  16   8   STZ $1A           ; Clear both velocity words.
04:9AE5  16   8   STZ $1C
04:9AE7  16   8   LDA #$C989
04:9AEA  16   8   STA $20           ; Store the bank-$06 contact record $C989.
04:9AEC  16   8   TDC
04:9AED  16   8   STA $1F1F         ; Publish the current direct page as boss owner.
04:9AF0  16   8   SEP #$20
04:9AF2   8   8   LDA #$40
04:9AF4   8   8   STA $1E           ; Set gravity field 64.
04:9AF6   8   8   LDA #$0C
04:9AF8   8   8   JSL $08C690       ; Set pose twelve.
04:9AFC   8   8   LDA #$14
04:9AFE   8   8   STA $33           ; Start a twenty-visit landing inhibit, then enter step zero immediately.
```

### 04:9B00

Existing entry step dispatch anchoring the bank-local table.

```asm
; Source    M   X   Instruction       Interpretation
04:9B00   8   8   LDX $03           ; Read an even byte offset.
04:9B02   8   8   JSR ($9B0A,X)     ; Use the word at that displacement in the local table.
```

### 04:9B1A

Existing hook request and the failure edge into link creation.

```asm
; Source    M   X   Instruction       Interpretation
04:9B1A   8   8   LDA #$02
04:9B1C   8   8   STA $03           ; Advance the step to two.
04:9B1E   8   8   REP #$10
04:9B20   8  16   LDX #$FE00
04:9B23   8  16   STX $1C           ; Set upward speed −512 Q8.
04:9B25   8  16   JSL $00DB1C       ; Allocate a main projectile.
04:9B29   8  16   BNE $04:9B62      ; Failure jumps over the ordinal reset to the first small allocation.
```

### 04:9B5C

Existing reset reached only after successful hook creation.

```asm
; Source    M   X   Instruction       Interpretation
04:9B5C   8  16   LDA #$00
04:9B5E   8  16   STA $7FCD90       ; Start link ordinals at zero.
```

### 04:9BB0

Descending step, landing test and saturated delay.

```asm
; Source    M   X   Instruction       Interpretation
04:9BB0   8   8   INC $39
04:9BB2   8   8   LDA $39
04:9BB4   8   8   CMP #$06          ; Every sixth movement updates the extension count.
04:9BB6   8   8   BNE $04:9BC3
04:9BB8   8   8   STZ $39
04:9BBA   8   8   LDA $7FCD90
04:9BBE   8   8   DEC A             ; Decrement modulo 256, including when already zero.
04:9BBF   8   8   STA $7FCD90
04:9BC3   8   8   JSL $00D9AF       ; Integrate both speeds without applying gravity.
04:9BC7   8   8   JSL $08CD5E       ; Resolve terrain on the moved actor.
04:9BCB   8   8   LDA $2B
04:9BCD   8   8   AND #$04
04:9BCF   8   8   BEQ $04:9BE9
04:9BD1   8   8   LDA $33           ; Test the delay before decrementing.
04:9BD3   8   8   BNE $04:9BE9
04:9BD5   8   8   LDA #$01
04:9BD7   8   8   STA $7FCD91       ; Signal landing without clearing the ordinal.
04:9BDB   8   8   STZ $1C           ; Clear upward velocity.
04:9BDD   8   8   STZ $1D
04:9BDF   8   8   LDA #$0D
04:9BE1   8   8   JSL $08C690       ; Set landing pose thirteen.
04:9BE5   8   8   LDA #$04
04:9BE7   8   8   STA $03           ; Select the marker wait.
04:9BE9   8   8   DEC $33           ; Decrement and repair a negative result in the normal 0..20 range.
04:9BEB   8   8   BPL $04:9BEF
04:9BED   8   8   INC $33
04:9BEF   8   8   JSL $08C673       ; Advance the active pose after either result.
04:9BF3   8   8   RTS
```

### 04:9BF4

Landing marker wait.

```asm
; Source    M   X   Instruction       Interpretation
04:9BF4   8   8   BIT $0F           ; Bit six reaches V.
04:9BF6   8   8   BVC $04:9BFC
04:9BF8   8   8   LDA #$06
04:9BFA   8   8   STA $03           ; Select acknowledgement wait when set.
04:9BFC   8   8   JSL $08C673       ; Tick even on the transition visit.
04:9C00   8   8   RTS
```

### 04:9C01

Only the hook can finish this controlled stall.

```asm
; Source    M   X   Instruction       Interpretation
04:9C01   8   8   BIT $0F
04:9C03   8   8   BPL $04:9C13      ; Wait while sign is clear without advancing.
04:9C05   8   8   LDA #$08
04:9C07   8   8   STA $03           ; Select pause.
04:9C09   8   8   LDA #$00
04:9C0B   8   8   JSL $08C690       ; Set pose zero.
04:9C0F   8   8   LDA #$14
04:9C11   8   8   STA $33           ; Seed twenty subsequent visits.
04:9C13   8   8   RTS
```

### 04:9C14

First pause.

```asm
; Source    M   X   Instruction       Interpretation
04:9C14   8   8   DEC $33           ; Count down before changing pose.
04:9C16   8   8   BNE $04:9C26
04:9C18   8   8   LDA #$0A
04:9C1A   8   8   STA $03
04:9C1C   8   8   LDA #$05
04:9C1E   8   8   JSL $08C690       ; Set pose five.
04:9C22   8   8   LDA #$3C
04:9C24   8   8   STA $33           ; Delay sixty.
04:9C26   8   8   RTS
```

### 04:9C27

Second pause.

```asm
; Source    M   X   Instruction       Interpretation
04:9C27   8   8   DEC $33           ; Count down before preparing the meter.
04:9C29   8   8   BNE $04:9C35
04:9C2B   8   8   LDA #$0C
04:9C2D   8   8   STA $03
04:9C2F   8   8   LDA #$11
04:9C31   8   8   JSL $08C690       ; Set pose seventeen.
04:9C35   8   8   RTS
```

### 04:9C36

Fill marker.

```asm
; Source    M   X   Instruction       Interpretation
04:9C36   8   8   BIT $0F           ; Examine bit six.
04:9C38   8   8   BVC $04:9C42
04:9C3A   8   8   LDA #$0E
04:9C3C   8   8   STA $03
04:9C3E   8   8   LDA #$02
04:9C40   8   8   STA $33           ; Start a two-visit interval.
04:9C42   8   8   JSL $08C673       ; Tick the script even on the marker.
04:9C46   8   8   RTS
```

### 04:9C47

Nonterminal fill pulse.

```asm
; Source    M   X   Instruction       Interpretation
04:9C47   8   8   DEC $33           ; Only zero requests another interval.
04:9C49   8   8   BNE $04:9C8B
04:9C4B   8   8   LDA #$02
04:9C4D   8   8   STA $33
04:9C4F   8   8   LDA $27
04:9C51   8   8   AND #$7F          ; Test the unsigned HP payload.
04:9C53   8   8   CMP #$20
04:9C55   8   8   BEQ $04:9C63      ; Release only if already full before this pulse.
04:9C57   8   8   INC A
04:9C58   8   8   ORA #$80
04:9C5A   8   8   STA $27           ; Store the increment with bit seven set.
04:9C5C   8   8   LDA #$15
04:9C5E   8   8   JSL $00851E       ; Queue command $15.
04:9C62   8   8   RTS
```

### 04:9C63

Release after the extra full-health interval.

```asm
; Source    M   X   Instruction       Interpretation
04:9C63   8   8   LDA #$02
04:9C65   8   8   STA $01           ; Enter combat and clear both offsets.
04:9C67   8   8   STZ $02
04:9C69   8   8   STZ $03
04:9C6B   8   8   JSL $08DD02       ; Release the player.
04:9C6F   8   8   LDA #$00
04:9C71   8   8   JSL $08C690       ; Set pose zero.
04:9C75   8   8   LDA $001F39       ; Check the same external command gate.
04:9C79   8   8   BEQ $04:9C81
04:9C7B   8   8   LDA #$1A
04:9C7D   8   8   JSL $008457       ; Request command $1A.
04:9C81   8   8   REP #$21
04:9C83  16   8   LDA $1E5D
04:9C86  16   8   ADC #$0010        ; Add sixteen to current camera X.
04:9C89  16   8   STA $35           ; Store the room reference.
04:9C8B  16   8   RTS               ; Return with M16 to the surrounding submission path.
```

### 03:D9DA

Existing entry hook phase transition after acknowledging the parent.

```asm
; Source    M   X   Instruction       Interpretation
03:D9DA   8   8   LDA #$06
03:D9DC   8   8   STA $01           ; Select hold state six.
03:D9DE   8   8   LDA #$14
03:D9E0   8   8   STA $3A           ; Store twenty without consuming a tick.
03:D9E2   8   8   LDA #$02
03:D9E4   8   8   STA $12
03:D9E6   8   8   BRA $03:DA01      ; Branch to the return one byte before the first decrement.
```

### 03:DA01

Hook snap exits before entering the timer routine.

```asm
; Source    M   X   Instruction       Interpretation
03:DA01   8   8   RTS               ; Return to the hook dispatcher.
```

### 03:DA02

Existing hold begins only on the subsequent hook visit.

```asm
; Source    M   X   Instruction       Interpretation
03:DA02   8   8   DEC $3A           ; Decrement on visits after correction.
03:DA04   8   8   BNE $03:DA14
03:DA06   8   8   LDA #$3C
03:DA08   8   8   STA $3A           ; Reload sixty on expiry.
03:DA0A   8   8   LDA #$08
03:DA0C   8   8   STA $01           ; Select the spinning phase.
03:DA0E   8   8   LDA #$23
03:DA10   8   8   JSL $08C690       ; Install pose $23.
03:DA14   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-wire-sponge.md`
- `docs/parity/native-code/x2/x2-pool-f653-1f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-10.md`
- `XSharp.Bosses.X2/WireSponge.cs`
- `XSharp.Bosses.X2/WireSpongeShot.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeControl.cs`
- `XSharp.Bosses.X2/Controllers/WireSpongeHook.cs`
- `XSharp.Tests/X2WireSpongeControlTests.cs`
- `XSharp.Tests/X2WireSpongeHookTests.cs`
- `tools/parity/test_x2_bank01_pickups.py`
- `docs/parity/native-code/x2/x2-event-14.md`
- `XSharp.Bosses.X2/Module.cs`
- `XSharp.Tests/X2WireSpongeTerrainTests.cs`
- `tools/parity/test_x2_bank03_wire.py`
- `tools/parity/test_x2_bank03_wire_order.py`

## Open questions

- Regular scheduler evidence in test_x2_bank03_wire_order.py runs $00:CEAB up to $00:CF3C each visit. With the gates clear, $00:CED4 scans main projectiles, $00:CEEE scans bodies and $00:CF39 scans small effects. Use stage 2 event 107 or stage 12 event 19. Admit at t0 and supply loader completion for t1. At t1 the reserved main slot has phase zero. At t2 it enters phase two and at t68 it switches to four. Landing L remains t83 or t75 with count $FE or $FF respectively. The hook snap $03:D9D5 and body pause check $04:9C01 now occur in that order on L+23. The hook timer is 20 then and 19 on L+24. At L+43 the timer is 60. The hook retires at L+103. Combat still starts at L+187, t270 or t262. The command services are intercepted. Player movement, reader delay and display drain are outside these controlled visits.
- These visit counts describe a controller comparison. The probe calls the body before the main projectile and then the small effects. In the game loop $00:CED4 precedes $00:CEEE. A newly cast hook waits for the next main projectile scan there. Do not use the hook and link frame numbers below as a game-loop timeline.
- Use event 107 of stage 2 with camera (6144,0) or event 19 of stage 12 with camera (768,1024). Count admission as zero and supply loader completion before visit one. Run $00:D1C1, $00:D15A and $00:D008 in order. At visit one the body is at (6352,0) or (960,1024), upward speed −512 Q8. The first grounded transition occurs at 83 or 75, at Y=166 or 1174. The unguarded six-visit decrement leaves $7F:CD90=$FE or $FF. The controller sets LinkCount to zero on landing. The hook already left its wait phase on visit 67.
- Relative to landing, marker occurs at +17, hook acknowledgement at +22 and body pause at +23. Pose and fill preparation start at +43 and +103. Fill starts at +121. After 32 increments spaced two visits apart, one more two-visit interval releases the player at +187, global visit 270 or 262. The fixture intercepts the external command wrappers at $00:849D and $00:8457. Only code order and numeric requests are checked. Busy duration and display timing are unmeasured.
- entry_hook_samples reproduces the controller test with floor Y=159 at drop step 67 and marker supplied next. Hook Y=118 is exactly 41 above the owner and still moves to 124. The next visit snaps to (208,159). Relative to that correction, timer values are 20 at zero, one at +19 and 60 at +20. The hook submits on +21 through +79 and retires at +80. The same initial 20 occurs on both original floors. WireSpongeHook.Entry consumes the first Hold decrement on correction, and EntryWaitsForLastLinkThenReleasesLandingOnlyBeyondFortyOnePixels asserts 19 there.
- The main hook failure edge skips the ordinal reset at $04:9B5E. With twelve free small slots and initial ordinal seven, it allocates four links numbered 7 through 10. Starting at eleven admits all twelve free slots before allocation fails. The ordinary success control resets and admits eleven. WireSpongeControl.Enter requests up to eleven independently of the previous ordinal. These saturation controls do not establish exhaustion frequency. Module.cs excludes the rematch placement pending its separate teleporter path.
