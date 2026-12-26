# X2 — Overdrive Rocket white transition, masked explosions and arena transfer

Entry `$01:CC61` at file offset `$00CC61` in the unheadered image. X2 type 3 ID $3E action eight starts at $01:CC30 and subtracts eight from the background offset before every substep. After two setup visits, the white counter increases once per pair of visits for 31 levels. Every counted visit reaches $01:CCD7 and its long jump to $01:CD10. That includes visits where DEC or CMP takes the early branch. The transfer preserves screen-relative X, installs arena bounds and suppresses the shared slot publisher before the fall. D is the actor, DBR=$06, M/X enter and return at 8/8. A16 is used for coordinates and argument words.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$01 | 1 | Select mode four after the last clear step. | `01:CD01`, `01:CD0C` |
| Actor D | +$03 | 1 | Even substep byte 0, 2, 4, 6 or 8. | `01:CC33`, `01:CC44`, `01:CC5E`, `01:CC7B`, `01:CCE9` |
| Actor D | +$33 | 1 | Two-visit divider used only while increasing brightness. | `01:CC59`, `01:CC61`, `01:CC67` |
| Actor D | +$35 | 1 | Transfer bit six suppresses scene publication. | `01:CC7F` |
| Low WRAM | $0000 | 10 | Word arguments X/Y offsets, X/Y masks and cadence. | `01:CD15`, `01:CD1B`, `01:CD21`, `01:CD27`, `01:CD2D` |
| Low WRAM | $00CA | 1 | Control byte $3F during the transition, then zero. | `01:CC4B`, `01:CCFC` |
| Low WRAM | $00CB | 3 | Three level bytes. First controls transfer, last controls removal. | `01:CC69`, `01:CC6C`, `01:CC6F`, `01:CC72`, `01:CCF1`, `01:CCF4`, `01:CCF7` |
| Low WRAM | $09DD | 2 | Player integer X preserved relative to the old camera X. | `01:CC97`, `01:CC9B`, `01:CCA2` |
| Low WRAM | $09E0 | 2 | Player integer Y set to 96, later tested against 768. | `01:CCA8`, `01:CCDD`, `01:CCE0` |
| Low WRAM | $1E5D | 2 | Camera X sampled before replacing it with 5984. | `01:CC9B`, `01:CCAE` |
| Low WRAM | $1E60 | 2 | Camera integer Y cleared on transfer. | `01:CCB1` |
| Low WRAM | $1F1A | 1 | Index two passed to the second staging service. | `01:CC8E`, `01:CC91` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:CC38` | `42 CC` | `01` | `01:CC42` | `01:CC35` | Initialize color controls. |
| `01:CC3A` | `5C CC` | `01` | `01:CC5C` | `01:CC35` | Select counting. |
| `01:CC3C` | `61 CC` | `01` | `01:CC61` | `01:CC35` | Advance white level and service effects. |
| `01:CC3E` | `DB CC` | `01` | `01:CCDB` | `01:CC35` | Wait for player Y. |
| `01:CC40` | `F1 CC` | `01` | `01:CCF1` | `01:CC35` | Clear one level per visit. |
| `01:CC31` | `37 CD` | `01` | `01:CD37` | `01:CC30` | Subtract eight from $00BF, including on post-transfer visits. |
| `01:CC89` | `11 80 01` | encoded | `01:8011` | `01:CC88` | Run the scene staging list with Y=$6E. |
| `01:CC92` | `A8 B1 00` | encoded | `00:B1A8` | `01:CC91` | Run the second staging service after selecting index two at $1F1A. |
| `01:CCD8` | `10 CD 01` | encoded | `01:CD10` | `01:CCD7` | Long jump to the masked effect helper. The RTS at $01:CD36 returns to $01:CB46. |
| `01:CD0D` | `5C DB 00` | encoded | `00:DB5C` | `01:CD0C` | Tail-call the common slot clear. |
| `01:CD33` | `0B E1 08` | encoded | `08:E10B` | `01:CD32` | Submit a positional command on a low-nibble zero. Draw X then Y and attempt allocation on low-two-bit zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:CC30

Active action eight enters a five-way substep table.

```asm
; Source    M   X   Instruction       Interpretation
01:CC30   8   8   JSR $CD37         ; Subtract eight from $00BF, including on post-transfer visits.
01:CC33   8   8   LDX $03
01:CC35   8   8   JMP ($CC38,X)     ; Use +$03 as an even displacement. The indirect jump preserves the return to $01:CB46.
```

### 01:CC42

Visit one installs the control bytes.

```asm
; Source    M   X   Instruction       Interpretation
01:CC42   8   8   LDA #$02
01:CC44   8   8   STA $03           ; Spend this visit setting up substep two.
01:CC46   8   8   STZ $00C9
01:CC49   8   8   LDA #$3F
01:CC4B   8   8   STA $00CA         ; Store $3F to $00CA, with $00C9 and the three level bytes cleared.
01:CC4E   8   8   STZ $00CB
01:CC51   8   8   STZ $00CC
01:CC54   8   8   STZ $00CD
01:CC57   8   8   LDA #$02
01:CC59   8   8   STA $33           ; Seed the two-visit divider.
01:CC5B   8   8   RTS
```

### 01:CC5C

Visit two selects counting.

```asm
; Source    M   X   Instruction       Interpretation
01:CC5C   8   8   LDA #$04          ; Substep four begins on the next visit. The two setup visits skip the masked producer.
01:CC5E   8   8   STA $03
01:CC60   8   8   RTS
```

### 01:CC61

Advance all three channels and perform a single transfer at level 31.

```asm
; Source    M   X   Instruction       Interpretation
01:CC61   8   8   DEC $33
01:CC63   8   8   BNE $01:CCD7      ; Z clear jumps to the effect tail even on the first half of each divider period.
01:CC65   8   8   LDA #$02
01:CC67   8   8   STA $33           ; Reload the divider before incrementing the parallel level bytes.
01:CC69   8   8   INC $00CB
01:CC6C   8   8   INC $00CC
01:CC6F   8   8   INC $00CD
01:CC72   8   8   LDA $00CB
01:CC75   8   8   CMP #$1F          ; Test only $00CB against 31.
01:CC77   8   8   BNE $01:CCD7      ; A level below 31 also jumps to the same producer.
01:CC79   8   8   LDA #$06
01:CC7B   8   8   STA $03           ; Select the falling wait before the scene change.
01:CC7D   8   8   LDA #$40
01:CC7F   8   8   TSB $35           ; Latch bit six. The suffix at $01:CB59 skips $00:E26D on this visit.
01:CC81   8   8   LDA #$01
01:CC83   8   8   STA $1FB4         ; Raise $1FB4 before both staging calls.
01:CC86   8   8   LDY #$6E
01:CC88   8   8   JSL $018011       ; Run the scene staging list with Y=$6E.
01:CC8C   8   8   LDA #$02
01:CC8E   8   8   STA $1F1A
01:CC91   8   8   JSL $00B1A8       ; Run the second staging service after selecting index two at $1F1A.
01:CC95   8   8   REP #$20
01:CC97  16   8   LDA $09DD
01:CC9A  16   8   SEC
01:CC9B  16   8   SBC $1E5D         ; Sample player X minus the old camera X before overwriting either.
01:CC9E  16   8   CLC
01:CC9F  16   8   ADC #$1760
01:CCA2  16   8   STA $09DD         ; Write (screen X + 5984) modulo 65536.
01:CCA5  16   8   LDA #$0060
01:CCA8  16   8   STA $09E0         ; Set player Y to 96.
01:CCAB  16   8   LDA #$1760
01:CCAE  16   8   STA $1E5D         ; Set camera origin to (5984,0).
01:CCB1  16   8   STZ $1E60
01:CCB4  16   8   LDA #$17A0
01:CCB7  16   8   STA $1E6E         ; Minimum X becomes 6048. The companion word at $1E66 is cleared.
01:CCBA  16   8   STZ $1E66
01:CCBD  16   8   LDA #$1E00
01:CCC0  16   8   STA $1E70         ; Set both maximum X words to 7680.
01:CCC3  16   8   STA $1E68
01:CCC6  16   8   STZ $1E78         ; Clear both minimum Y words.
01:CCC9  16   8   STZ $1E6A
01:CCCC  16   8   LDA #$0318
01:CCCF  16   8   STA $1E7E         ; Set both maximum Y words to 792.
01:CCD2  16   8   STA $1E6C
01:CCD5  16   8   SEP #$20
```

### 01:CCD7

Serve every visit to substep four.

```asm
; Source    M   X   Instruction       Interpretation
01:CCD7   8   8   JML $01CD10       ; Long jump to the masked effect helper. The RTS at $01:CD36 returns to $01:CB46.
```

### 01:CCDB

Wait for the player to reach Y=768.

```asm
; Source    M   X   Instruction       Interpretation
01:CCDB   8   8   REP #$20
01:CCDD  16   8   LDA $09E0
01:CCE0  16   8   CMP #$0300
01:CCE3  16   8   SEP #$20
01:CCE5   8   8   BCC $01:CCF0      ; C clear keeps level 31. No masked request in this phase.
01:CCE7   8   8   LDA #$08
01:CCE9   8   8   STA $03           ; Select substep eight for the next visit.
01:CCEB   8   8   LDA #$40
01:CCED   8   8   STA $0A41         ; Write the rightward facing command.
01:CCF0   8   8   RTS
```

### 01:CCF1

Decrease all three level bytes every visit.

```asm
; Source    M   X   Instruction       Interpretation
01:CCF1   8   8   DEC $00CB
01:CCF4   8   8   DEC $00CC
01:CCF7   8   8   DEC $00CD
01:CCFA   8   8   BNE $01:CD0B      ; Z from the last decrement controls the exit.
01:CCFC   8   8   STZ $00CA         ; Clear the color control byte when the last level reaches zero.
01:CCFF   8   8   LDA #$04
01:CD01   8   8   STA $01           ; Major mode four removes the slot next visit.
01:CD03   8   8   LDA #$01
01:CD05   8   8   STA $1E98         ; Set $1E98 to one and clear $1EAA.
01:CD08   8   8   STZ $1EAA
01:CD0B   8   8   RTS
```

### 01:CD0C

Remove on the next major dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:CD0C   8   8   JML $00DB5C       ; Tail-call the common slot clear.
```

### 01:CD10

Set offsets and masks for the shared producer.

```asm
; Source    M   X   Instruction       Interpretation
01:CD10   8   8   REP #$20
01:CD12  16   8   LDA #$FFE0
01:CD15  16   8   STA $0000         ; Origin X offset −32.
01:CD18  16   8   LDA #$FFC0
01:CD1B  16   8   STA $0002         ; Origin Y offset −64.
01:CD1E  16   8   LDA #$003F
01:CD21  16   8   STA $0004         ; Low six bits of a position draw.
01:CD24  16   8   LDA #$007F
01:CD27  16   8   STA $0006         ; Low seven bits of the other position draw.
01:CD2A  16   8   LDA #$0003
01:CD2D  16   8   STA $0008         ; Effect mask three. The command test inside the shared producer uses 15.
01:CD30  16   8   SEP #$20
01:CD32   8   8   JSL $08E10B       ; Submit a positional command on a low-nibble zero. Draw X then Y and attempt allocation on low-two-bit zero.
01:CD36   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-service-08d651.md`
- `docs/parity/native-code/x2/x2-pool-f653-02.md`
- `docs/parity/native-dispatch/x2.md`
- `docs/parity/native-placements/x2.md`
- `XSharp.Bosses.X2/Controllers/OverdriveRocketControl.cs`
- `XSharp.Bosses.X2/OverdriveRocket.cs`
- `XSharp.Tests/X2OverdriveRocketControlTests.cs`
- `tools/parity/test_x2_bank01_rocket.py`

## Open questions

- The rocket_whiten_samples regression uses the measured post-braking Y=2686+208/256 and player/camera X=7822/7679. With consecutive logic ticks 1..64, $08:E10B executes 62 times. There are 16 effect allocation attempts, four command requests and 36 draws from $1234 to $C6AB. On visit 64 the destination is player (6127,96), camera (5984,0). The test also shifts the logic tick alignment through byte wrap and runs a full boarding-to-release path with native collision and movement.
- OverdriveRocketControl.Whiten returns before RequestExplosion on nonterminal updates. Its caller consumes one RNG draw per ExplosionSound and two per Explosion. The isolated .NET comparison reaches the request only on transfer. Across three 64-visit runs starting at ticks 1, 0 and 254, the native gate consumes 36, 33 and 36 draws, respectively. The measured controller outputs imply 3, 0 and 0 corresponding draws. Player and camera destinations agree in all three cases. X2OverdriveRocketControlTests.TransferSamplesCurrentScreenXOnceAndWaitsForTheFallBeforeRestoringColor uses tick one on the earlier visits, which does not exercise the missing gates. Preserve the first two setup visits, then check the mask every substep-four visit.
- The source probes include both staging routines, field writes, command IDs, RNG and slot allocation. No asset data or command playback is recorded. A full game may have other RNG consumers and occupied slots. Camera focus, rendered brightness, frame admission and cross-title behavior remain outside the isolated measurement.
