# X3 — Stage 0D first trigger, scripted crossing and release of both holds

$03:B3AD (headerless file offset $01B3AD). The fixed $0CC8 record uses mode $10 after stage 0D placement #9, type 1 ID $30 parameter two. $03:C11D supplies X=1600 and $04:D24B requests player X=1664. $04:DC97 publishes the owner. At $03:B38E the owner waits for player action $66 step eight. The palette setup recorded in x3-shared-03ba9d already advanced +$02 by two before this movement setup. DBR $06, binary arithmetic, D=$0CC8, M8/X8 between dispatches.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Fixed D | +$02 | 1 | Even offset at $03:B378. Tested sequence 00,02,14,04,06,08,0A,0C,0E,10,12. | `03:B373`, `03:B3DC`, `03:B3FE`, `03:B40A`, `03:B41D`, `03:B4C2`, `03:B4F6` |
| Fixed D | +$03 | 1 | Copy of the phase that lost support. | `03:B3FA` |
| Fixed D | +$05 | 2 | Integer owner X. Initial camera left, then compared before movement. | `03:B3B2`, `03:B3D4`, `03:B3D8` |
| Fixed D | +$08 | 2 | Integer owner Y starts below camera top. | `03:B3BB` |
| Fixed D | +$0C | 2 | Integer target X. Replaced before the second run. | `03:B3D2`, `03:B436` |
| Fixed D | +$0E | 1 | Cached submission status, tested for zero. | `03:B4BB` |
| Fixed D | +$1A | 2 | Horizontal speed in subpixels, 256 per pixel. | `03:B3C0`, `03:B426`, `03:B4FD` |
| Fixed D | +$1C | 2 | Vertical speed, positive up. | `03:B3C2`, `03:B428`, `03:B4FF` |
| Fixed D | +$1E | 2 | Gravity word. | `03:B3C7`, `03:B42D` |
| Fixed D | +$2B | 1 | Support in bit 2. | `03:B3EF`, `03:B4EB` |
| Fixed D | +$43 | 1 | Selector for dialogue exit. | `03:B416` |
| Low WRAM | $1F4F | 1 | Stacked holds from the player request, fixed actor and dialogue window. | `03:B4CA`, `03:B4D0` |
| Low WRAM | $1FE0 | 1 | Bit zero routes later trigger calls to the patch before comparing player X. | `03:B4D8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:B37A` | `D0 B3` | `03` | `03:B3D0` | `03:B375` | First run. |
| `03:B37C` | `05 B4` | `03` | `03:B405` | `03:B375` | Start dialogue. |
| `03:B37E` | `D1 BA` | `03` | `03:BAD1` | `03:B375` | Wait for dialogue. |
| `03:B380` | `1D B4` | `03` | `03:B41D` | `03:B375` | Prepare second run. |
| `03:B382` | `D0 B3` | `03` | `03:B3D0` | `03:B375` | Second run. |
| `03:B38C` | `E0 B4` | `03` | `03:B4E0` | `03:B375` | Airborne. |
| `03:B3CE` | `04 BB` | `03` | `03:BB04` | `03:B3CD` | Select entering pose. |
| `03:B3E3` | `04 BB` | `03` | `03:BB04` | `03:B3E2` | Select arrival pose. |
| `03:B3E8` | `8E D7 02` | encoded | `02:D78E` | `03:B3E7` | Stored velocity. |
| `03:B3EC` | `F7 C0 04` | encoded | `04:C0F7` | `03:B3EB` | Resolve contacts. |
| `03:B3F6` | `11 BB` | `03` | `03:BB11` | `03:B3F5` | Continue grounded. |
| `03:B403` | `04 BB` | `03` | `03:BB04` | `03:B402` | Select falling pose. |
| `03:B411` | `B1 FC 02` | encoded | `02:FCB1` | `03:B410` | Request $4F. |
| `03:B41B` | `04 BB` | `03` | `03:BB04` | `03:B41A` | Dialogue pose. |
| `03:B4B8` | `F3 D7 02` | encoded | `02:D7F3` | `03:B4B7` | Horizontal travel. |
| `03:B4C0` | `11 BB` | `03` | `03:BB11` | `03:B4BF` | Continue submitting. |
| `03:B4CE` | `88 BB` | `03` | `03:BB88` | `03:B4CD` | Weapon palette. |
| `03:B4D1` | `69 D1 04` | encoded | `04:D169` | `03:B4D0` | Release the second hold. |
| `03:B4E1` | `F6 BA` | `03` | `03:BAF6` | `03:B4E0` | Limit vertical speed. |
| `03:B4E4` | `F8 D6 02` | encoded | `02:D6F8` | `03:B4E3` | Accelerated movement. |
| `03:B4E8` | `F7 C0 04` | encoded | `04:C0F7` | `03:B4E7` | Resolve contacts. |
| `03:B4F2` | `11 BB` | `03` | `03:BB11` | `03:B4F1` | Continue falling. |
| `03:B506` | `04 BB` | `03` | `03:BB04` | `03:B505` | Select landing pose. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:B373

Reuse the dispatch from x3-shared-03bb11 to verify the other table words.

```asm
; Source    M   X   Instruction       Interpretation
03:B373   8   8   LDX $02           ; Even byte offset. The two runs at offsets two and ten read the same routine.
03:B375   8   8   JMP ($B378,X)     ; Program bank $03. Offset $14 is a separate landing handler.
```

### 03:B3AD

Enter at the camera edge, 151 pixels below its top.

```asm
; Source    M   X   Instruction       Interpretation
03:B3AD   8   8   REP #$20
03:B3AF  16   8   LDA $1E5D
03:B3B2  16   8   STA $05           ; Replace integer X only, retaining the fraction at +$04.
03:B3B4  16   8   LDA $1E60
03:B3B7  16   8   CLC
03:B3B8  16   8   ADC #$0097        ; Word sum with explicit carry clear. Integer Y at +$08.
03:B3BB  16   8   STA $08
03:B3BD  16   8   LDA #$0178
03:B3C0  16   8   STA $1A           ; Set velocity +376/256 px per visit.
03:B3C2  16   8   STZ $1C           ; No initial vertical speed.
03:B3C4  16   8   LDA #$0040
03:B3C7  16   8   STA $1E           ; Gravity 64/256 px per visit squared.
03:B3C9  16   8   SEP #$20
03:B3CB   8   8   LDA #$5C
03:B3CD   8   8   JMP $BB04         ; Select $5C and submit through $BB04. The first integration is a later visit.
```

### 03:B3D0

Offsets $02 and $0A compare before moving.

```asm
; Source    M   X   Instruction       Interpretation
03:B3D0   8   8   REP #$20
03:B3D2  16   8   LDA $0C           ; First target from the marker. Second target comes from $B436.
03:B3D4  16   8   CMP $05
03:B3D6  16   8   BPL $03:B3E5      ; BPL follows bit 15 of target minus X modulo 65536. Equality still moves.
03:B3D8  16   8   STA $05           ; After passing the target, restore the integer word. The fractional byte is untouched.
03:B3DA  16   8   SEP #$20
03:B3DC   8   8   INC $02           ; Advance to $04 or $0C.
03:B3DE   8   8   INC $02
03:B3E0   8   8   LDA #$50
03:B3E2   8   8   JMP $BB04         ; Submit selector $50.
```

### 03:B3E5

Integrate then resolve the new position.

```asm
; Source    M   X   Instruction       Interpretation
03:B3E5  16   8   SEP #$20          ; Still in M16 from the comparison.
03:B3E7   8   8   JSL $02D78E       ; Integrate the stored horizontal and vertical words.
03:B3EB   8   8   JSL $04C0F7       ; Refresh stage contacts with the owner descriptor.
03:B3EF   8   8   LDA $2B
03:B3F1   8   8   BIT #$04
03:B3F3   8   8   BEQ $03:B3F8      ; Immediate BIT tests support. Clear Z continues the current script.
03:B3F5   8   8   JMP $BB11
```

### 03:B3F8

Leave the run on loss of support.

```asm
; Source    M   X   Instruction       Interpretation
03:B3F8   8   8   LDA $02
03:B3FA   8   8   STA $03           ; Record the originating step. The landing writes a constant four regardless of this copy.
03:B3FC   8   8   LDA #$14
03:B3FE   8   8   STA $02           ; Enter substep $14.
03:B400   8   8   LDA #$51
03:B402   8   8   JMP $BB04         ; Select $51.
```

### 03:B405

Offset $04 starts dialogue once.

```asm
; Source    M   X   Instruction       Interpretation
03:B405   8   8   LDA #$40
03:B407   8   8   TRB $0A41         ; Clear bit 6 of player +$69.
03:B40A   8   8   INC $02           ; Advance to $06 before attempting the request.
03:B40C   8   8   INC $02
03:B40E   8   8   LDA #$4F
03:B410   8   8   JSL $02FCB1       ; The regular dialogue factory receives $4F. No branch tests allocation success.
03:B414   8   8   LDA #$50
03:B416   8   8   STA $43           ; $BAD1 waits on $1F3F bit 7. $BAEE advances the step and uses this selector when clear.
03:B418   8   8   LDA #$87
03:B41A   8   8   JMP $BB04         ; Install $87 during the wait.
```

### 03:B41D

Offset $08 sets up the second run.

```asm
; Source    M   X   Instruction       Interpretation
03:B41D   8   8   INC $02           ; Advance to $0A, sharing $B3D0.
03:B41F   8   8   INC $02
03:B421   8   8   REP #$20
03:B423  16   8   LDA #$0178
03:B426  16   8   STA $1A           ; Restore +376 and clear vertical speed.
03:B428  16   8   STZ $1C
03:B42A  16   8   LDA #$0040
03:B42D  16   8   STA $1E
03:B42F  16   8   LDA $1E5D
03:B432  16   8   CLC               ; Carry clear. Add 200 to current camera left.
03:B433  16   8   ADC #$00C8
03:B436  16   8   STA $0C           ; Replace the old marker target. $B438 continues in M16, setting +$3C=60 and selector $5C.
```

### 03:B4B7

Offset $10 checks the previous submission after horizontal movement.

```asm
; Source    M   X   Instruction       Interpretation
03:B4B7   8   8   JSL $02D7F3       ; Velocity is +$0375 after the terminal marker at $B49C.
03:B4BB   8   8   LDA $0E           ; Low byte of the previous submission status.
03:B4BD   8   8   BEQ $03:B4C2
03:B4BF   8   8   JMP $BB11         ; Nonzero refreshes the script and visibility.
```

### 03:B4C2

No previous submission.

```asm
; Source    M   X   Instruction       Interpretation
03:B4C2   8   8   INC $02           ; Even this visit already integrated once. Advance to $12 without another submission.
03:B4C4   8   8   INC $02
03:B4C6   8   8   RTL
```

### 03:B4CA

Offset $12 completes on the pass after the visibility test.

```asm
; Source    M   X   Instruction       Interpretation
03:B4CA   8   8   DEC $1F4F         ; $B4C7 has decremented $1F45. Remove the companion hold from $1F4F.
03:B4CD   8   8   JSR $BB88         ; Refresh the selected weapon palette only when $0A0B is nonzero.
03:B4D0   8   8   JSL $04D169       ; The standard path posts $80 at player +$A3 and decrements $1F4F again. A set bit 6 at $0CD3 selects the shared alternate branch.
03:B4D4   8   8   STZ $00           ; Clear only the activity byte of the fixed record.
03:B4D6   8   8   LDA #$01
03:B4D8   8   8   TSB $1FE0         ; Set the completed bit without replacing other flags. Z reflects the old bit.
03:B4DB   8   8   REP #$20          ; Word then byte mode again, without another data access.
03:B4DD  16   8   SEP #$20
03:B4DF   8   8   RTL               ; Return before the same pass reaches the player.
```

### 03:B4E0

Offset $14 is the airborne detour.

```asm
; Source    M   X   Instruction       Interpretation
03:B4E0   8   8   JSR $BAF6         ; Apply the shared downward limit before gravity.
03:B4E3   8   8   JSL $02D6F8       ; Integrate with acceleration.
03:B4E7   8   8   JSL $04C0F7       ; Test the new floor in this visit.
03:B4EB   8   8   LDA $2B
03:B4ED   8   8   BIT #$04
03:B4EF   8   8   BNE $03:B4F4
03:B4F1   8   8   JMP $BB11         ; Without support, update and submit the current script.
```

### 03:B4F4

Land into the dialogue step.

```asm
; Source    M   X   Instruction       Interpretation
03:B4F4   8   8   LDA #$04
03:B4F6   8   8   STA $02           ; Always select four. The earlier saved +$03 is not restored here.
03:B4F8   8   8   REP #$20
03:B4FA  16   8   LDA #$0178
03:B4FD  16   8   STA $1A           ; Resume horizontal speed and clear the vertical word.
03:B4FF  16   8   STZ $1C
03:B501  16   8   SEP #$20
03:B503   8   8   LDA #$5C
03:B505   8   8   JMP $BB04         ; Display $5C before dispatching step four.
```

## Sources

- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-pool-f527-30.md`
- `docs/parity/native-code/x3/x3-shared-03bb11.md`
- `docs/parity/native-code/x3/x3-shared-03ba9d.md`
- `docs/parity/native-code/x3/x3-shared-03b23b.md`
- `docs/parity/native-code/x3/x3-shared-04dcc5.md`
- `docs/parity/native-code/x3/x3-actor-carry-arm.md`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp.Enemies.X3/Roster.cs`
- `XSharp.RomCompatibility/MMXCoreLoader.cs`
- `tools/parity/test_x3_maoh_exit.py`

## Open questions

- Regression. test_x3_bank03_successors admits #9 by column, fixes the camera at (1536,3584), supplies the player at (1600,3759) and runs the effect pass. Visit 0 is the next $00:D957 pass. The player reaches $66/$08 at X=1663 on t45. The fixed record reacts on t46, falls at t72 and reaches support at t82 at (1588,3751), short of target 1600. Dialogue starts t83. With held bit 7 in the text job only, it receives 165 grants during t175..339. The window clears t390. This measures supplied actor and scheduler visits, without hardware or a route into the room.
- Second run. The target becomes 1736 on t392. Arrival at t494 starts the 60-visit wait. A blade request follows at t561 and $02:C400 at t570. Horizontal exit starts t598. The final move at t625 reaches X=1829. At t626 $1F4F falls from two to one and then zero, the owner clears, $1FE0 bit zero sets and the player consumes its request in the same pass. Separate controls exercise full dialogue capacity, equality, wrapping subtraction and a synthetic stale $0CD3 bit 6.
- Width check. The x3-pool-f527-30 listing labels $03:C130 with X16. The path through $04:DC97 returns with M8/X8 at $03:C130 and $03:C134. The prior-completion and alternate paths arrive at $03:C134 with M8/X16 and M16/X16 respectively. Instruction boundaries at the long call and jump are unchanged. A blocked movement request at $0A7D bit 4 can still create the owner without the player request. Its recovery is unproven.
- XSharp. The reviewed 13.xlevel retains both type-one $30 records in events/native.json. Neither coordinate has an entity in entities/entities.json. The LevelEntityLoader event pass skips type one, and the ROM compatibility path has a separate X2 $3B exception. Preserve the family distinction from the type-three $30 Hell Crusher registration. This checks metadata and source, without running a managed level.
