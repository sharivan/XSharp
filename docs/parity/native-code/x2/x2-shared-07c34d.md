# X2 — Compact Giga Crush windows from live room writers and Bubble Crab shield release

Entry `$07:C34D` at file offset `$03C34D` in the unheadered image. At this Bubble Crab hit continuation, zero masked HP clears $1EAA before defeat. A surviving contact retains the value installed by the linked shield. For the giga case, read the current stage and room control separately at each of three Giga Crush gates. The compact condition is stage other than $07 and $08 and $1EAA nonzero. It changes the high nibble of both window selectors. The three short comparison excerpts link x2-pool-f9ea-00, x2-shared-089f23 and the existing NMI listing with concrete room writers. The body uses D=$0D18 in the test, the player uses $09D8. A8/X8 and DBR=$06 apply. The relocated NMI excerpt uses D=0 and A8/X16.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bubble Crab body D | +$27 | 1 | Seven HP bits and a high marker. Only zero masked health reaches the clear. | `07:C31B`, `07:C31D`, `07:C31F` |
| Bubble Crab body D | +$39 | 1 | Surviving hit delay, set to 60. | `07:C330` |
| Low WRAM | $1FAD | 1 | Stage number. Seven and eight skip all three reads of $1EAA. | `08:9E98`, `08:A014`, `08:A0BF` |
| Low WRAM | $1EAA | 1 | Live background hold or encounter control. Zero enables the high nibble outside the two stage exceptions. | `07:C34D`, `08:9EA3`, `08:A01F`, `08:A0CA` |
| Low WRAM | $00C5 | 2 | W12SEL followed by W34SEL. Compact mode keeps only the low nibbles. | `08:9EAA`, `08:9EAD`, `08:A026`, `08:A029`, `08:A0D1`, `08:A0D4`, `08:8109`, `08:810E` |
| PPU | $2123 | 3 | Two background window selectors and the separate object window selector, in CPU write order. | `08:810B`, `08:8110`, `08:8115` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:C318` | `1E 85 00` | encoded | `00:851E` | `07:C317` | Queue the same command for both accepted outcomes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:C310

Bubble Crab accepted weapon hit. The caller at $07:C30A already ran the receiver.

```asm
; Source    M   X   Instruction       Interpretation
07:C310   8   8   LDA $1F2F         ; Preserve the shared response byte in +$3E.
07:C313   8   8   STA $3E
07:C315   8   8   LDA #$21
07:C317   8   8   JSL $00851E       ; Queue the same command for both accepted outcomes.
07:C31B   8   8   LDA $27
07:C31D   8   8   AND #$7F          ; Ignore the HP update bit.
07:C31F   8   8   BEQ $07:C33F      ; Zero masked HP selects $C33F.
07:C321   8   8   LDA #$40
07:C323   8   8   TRB $11           ; Clear the facing bit twice before merging the response direction.
07:C325   8   8   LDA #$40
07:C327   8   8   TRB $11
07:C329   8   8   LDA $1F2D
07:C32C   8   8   TSB $11           ; Set bits indicated by $1F2D.
07:C32E   8   8   LDA #$3C
07:C330   8   8   STA $39           ; Arm 60 and enter action $14, substep zero. The shield control remains untouched.
07:C332   8   8   LDA #$14
07:C334   8   8   STA $02
07:C336   8   8   STZ $03
```

### 07:C33F

Fatal hit releases the room control before $C350 signals the linked water actor.

```asm
; Source    M   X   Instruction       Interpretation
07:C33F   8   8   LDA #$40
07:C341   8   8   TRB $11           ; Clear bit six of the local orientation flags.
07:C343   8   8   LDA $1F2D
07:C346   8   8   TSB $11           ; Merge the response direction.
07:C348   8   8   LDA #$01
07:C34A   8   8   STA $1F1D         ; Write one to the global action gate.
07:C34D   8   8   STZ $1EAA         ; Clear the compact-window input before the $7F:CD91 death signal.
```

### 08:9E96

Phase $1A samples stage and room anew.

```asm
; Source    M   X   Instruction       Interpretation
08:9E96   8   8   LDA #$33          ; Default to both nibbles set to the same selector, $33.
08:9E98   8   8   LDX $1FAD
08:9E9B   8   8   CPX #$07
08:9E9D   8   8   BEQ $08:9EAA      ; Stage seven skips the room read.
08:9E9F   8   8   CPX #$08
08:9EA1   8   8   BEQ $08:9EAA      ; Stage eight also keeps the full value.
08:9EA3   8   8   LDX $1EAA         ; Outside those two stages, load the live room byte into X.
08:9EA6   8   8   BEQ $08:9EAA      ; Zero retains the full setting.
08:9EA8   8   8   LDA #$03          ; Nonzero selects $03, clearing the high nibble.
08:9EAA   8   8   STA $00C5         ; First shadow write, W12SEL.
08:9EAD   8   8   STA $00C6         ; Second shadow write, W34SEL.
```

### 08:A012

Phase $08 on carry samples stage and room anew.

```asm
; Source    M   X   Instruction       Interpretation
08:A012   8   8   LDA #$BB          ; Default to both nibbles set to the same selector, $BB.
08:A014   8   8   LDX $1FAD
08:A017   8   8   CPX #$07
08:A019   8   8   BEQ $08:A026      ; Stage seven skips the room read.
08:A01B   8   8   CPX #$08
08:A01D   8   8   BEQ $08:A026      ; Stage eight also keeps the full value.
08:A01F   8   8   LDX $1EAA         ; Outside those two stages, load the live room byte into X.
08:A022   8   8   BEQ $08:A026      ; Zero retains the full setting.
08:A024   8   8   LDA #$0B          ; Nonzero selects $0B, clearing the high nibble.
08:A026   8   8   STA $00C5         ; First shadow write, W12SEL.
08:A029   8   8   STA $00C6         ; Second shadow write, W34SEL.
```

### 08:A0BD

Phase $0E samples stage and room anew.

```asm
; Source    M   X   Instruction       Interpretation
08:A0BD   8   8   LDA #$33          ; Default to both nibbles set to the same selector, $33.
08:A0BF   8   8   LDX $1FAD
08:A0C2   8   8   CPX #$07
08:A0C4   8   8   BEQ $08:A0D1      ; Stage seven skips the room read.
08:A0C6   8   8   CPX #$08
08:A0C8   8   8   BEQ $08:A0D1      ; Stage eight also keeps the full value.
08:A0CA   8   8   LDX $1EAA         ; Outside those two stages, load the live room byte into X.
08:A0CD   8   8   BEQ $08:A0D1      ; Zero retains the full setting.
08:A0CF   8   8   LDA #$03          ; Nonzero selects $03, clearing the high nibble.
08:A0D1   8   8   STA $00C5         ; First shadow write, W12SEL.
08:A0D4   8   8   STA $00C6         ; Second shadow write, W34SEL.
```

### 08:8109

NMI excerpt after the real boot copy. D=0, A8 and X16.

Executed from `7E:2109` after the boot copy. Relative targets in the listing use source addresses.

```asm
; Source   Runtime  M   X   Instruction       Interpretation
08:8109  7E:2109   8  16   LDA $C5
08:810B  7E:210B   8  16   STA $2123         ; Publish the W12SEL shadow.
08:810E  7E:210E   8  16   LDA $C6
08:8110  7E:2110   8  16   STA $2124         ; Publish W34SEL next.
08:8113  7E:2113   8  16   LDA $C8
08:8115  7E:2115   8  16   STA $2125         ; Publish the separate WOBJSEL byte.
```

## Sources

- `docs/parity/native-code/x2/x2-event-0c.md`
- `docs/parity/native-code/x2/x2-event-0d.md`
- `docs/parity/native-code/x2/x2-event-0e.md`
- `docs/parity/native-code/x2/x2-event-0f.md`
- `docs/parity/native-code/x2/x2-gator-scroll.md`
- `docs/parity/native-code/x2/x2-actor-2e.md`
- `docs/parity/native-code/x2/x2-actor-0e.md`
- `docs/parity/native-code/x2/x2-actor-59.md`
- `docs/parity/native-code/x2/x2-actor-61.md`
- `docs/parity/native-code/x2/x2-actor-63.md`
- `docs/parity/native-code/x2/x2-pool-f653-1c.md`
- `docs/parity/native-code/x2/x2-service-07cff4.md`
- `docs/parity/native-code/x2/x2-pool-f90d-0f.md`
- `docs/parity/native-code/x2/x2-pool-f9ea-00.md`
- `docs/parity/native-code/x2/x2-shared-089f23.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/native-code/x2/x2-shared-01cb41.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `docs/bosses/review/bubble-crab/Contact.md`
- `XSharp/Engine/Entities/PlayerGigaCrush.cs`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `tools/parity/test_x2_compact_windows.py`

## Open questions

- Stage $02 Wire Sponge type 2 ID $0C events 32 and 33 at $29:DBC2 and $29:DBC9 are placed at (1920,640) and (1920,896). Start with one admitted slot, camera selector two, player X in [2128,2704) and Y below 1024 on entry to the band. Calling $00:CF3C then $00:DEDC completes each page after 17 pairs. On pass 35, $04:DD3B calls $00:E009. Its $00:E011 store makes $1EAA=$0C. Returning west to X=2127 clears the byte at $04:DCD7. The same stage with X=2127 from the start uses the extended windows. The Y gate is on a band change. A static coordinate test does not model the history.
- Stage $04 Flame Stag type 3 ID $2E event 21 at $29:E32F writes $0A via $07:E0E6 with player X at least 656. At X=655 setup takes the exit. After 33 more visits, X=800 advances to the moving state. A Giga activation there gives the compact masks. X=1168 arms the end, and the following body visit clears the gate at $07:E1D5.
- Stage $03 Bubble Crab event 155 ($29:E286) and stage $0C event 7 ($29:FD64) both use type 3 ID $1E. The second body visit with loading complete allocates a subtype-two shield at $07:C183. It links back at +$33 and the body stores its address at +$31. The first shield dispatch writes $0A at $07:CB25. Enter the accepted-hit continuation at $07:C310 with HP byte $8F or $80. Only the latter clears the gate. In separate setup probes the second visit also writes $0A at $03:D138 for stage $0A Serges Tank, $15:F089 for stage $0B Agile Flyer and $07:938D for stage zero CF-0. A setup write alone does not establish player control or availability of the attack in each encounter. Serges Tank child $63 can clear and reassert the gate as detailed in x2-actor-63.
- The stage exceptions are observable with nonzero room control. In $07, type 2 IDs $0E and $0F at events 32 and 97 reach the same $0C hold. The rocket also writes $0A at $01:CAC4. In $08 the four scenery $16 rows at indices 2,55,105,137 all call $00:E009 via $03:EA65. Both stages still take the extended gates. No ordinary placement for the related type 2 ID $0D was identified.
- For the full action test, $08:B711 takes selection $12, request one, armor byte four and meter $DC00 to $C000 with a free slot. $08:C520 consumes bit five. Count from the first $08:962F dispatch at phase zero with screen-relative player position (128,112). The first differing field is $00C5, then $00C6. Both become $03 at visit 32 (phase $1A), $0B at 109 (phase $08 with carry) and $03 at 123 (phase $0E). The extended controls give $33,$BB,$33. At 137 (phase $10) both saved bytes return. The $1F2A restriction is one at the three writes and zero after restoration. The relocated test reads $2123..2125 transactions in order. The third selector remains $20,$A0,$20 in both paths before restoration.
- The reviewed PlayerGigaCrush.UpdateGigaCrush passes true to X2GigaWindowControl.Step. A room-aware caller needs the current gate at the three selection points. The tests use static player and camera positions, omit auxiliary and pose updates and intercept two external setup requests. They verify CPU selector writes without claiming scanline timing, composed pixels, a full game route, or equivalent X1/X3 effects.
