# X2 — Zero replacement, exact camera gate and 32-step boss meter

Entry `$29:BAD6` at file offset `$14BAD6` in the unheadered image. Stage $05 event 47 at $29:E704 places ID $08. The variant check at $29:8000 rewrites +$0A to $68 only when $1FAE=4. The following scan enters $29:BA44 with D on this actor, DBR=$06 and byte registers. Its argument, mode and action are initially zero. After the signed X comparison at $29:BA74 admits player X=3648 the actor places two walls. Action two requires grounded bit two and exact camera X=3584. Its local BNE testing $0A7D bit four has displacement zero. Two player callees still inspect that bit. Resource request four follows. Action four waits on $0040 then $1F38. The other zero-displacement branch at $29:BB1F permits the same fallthrough for both $1F39 values.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$02 | 1 | Action in mode zero. The drop and text chain precedes the separate HP countdown. | `29:BB03`, `29:BB14`, `29:BC7E` |
| Actor at D | +$03 | 1 | Step zero on entry to the meter loop. | `29:BC80` |
| Actor at D | +$27 | 1 | Low seven HP bits, high update marker. | `29:BCBA`, `29:BCC5` |
| Actor at D | +$33 | 1 | Meter delay, initially 60 then two. | `29:BC84`, `29:BCB2`, `29:BCB8` |
| Low WRAM | $0A03 | 1 | Floor bit required for the first resource request. | `29:BAD6` |
| Low WRAM | $0A7D | 1 | Bit four influences the callees despite the local zero displacement. | `29:BADD`, `29:BAF0`, `29:BAF4` |
| Low WRAM | $1E5D | 2 | Exact camera X origin. | `29:BAE6` |
| Low WRAM | $0040 | 1 | First busy gate. | `29:BB08` |
| Low WRAM | $1F38 | 1 | Second busy gate. | `29:BB0D` |
| Low WRAM | $1F39 | 1 | Ignored by the initialization branch but tested again before the command. | `29:BB1B`, `29:BCA2` |
| Low WRAM | $1F1F | 2 | Meter owner pointer in low WRAM. | `29:BC89` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `29:BAF1` | `DD DC 08` | encoded | `08:DCDD` | `29:BAF0` | Request player control. A living player with bit four set gains bit five. |
| `29:BAF5` | `20 DD 08` | encoded | `08:DD20` | `29:BAF4` | Without bit four, command $BA supersedes the preceding command. |
| `29:BAFE` | `18 AD 00` | encoded | `00:AD18` | `29:BAFD` | Submit the loader. |
| `29:BC97` | `00 80 01` | encoded | `01:8000` | `29:BC96` | Invoke the palette service. |
| `29:BC9F` | `9D 84 00` | encoded | `00:849D` | `29:BC9E` | Call the command interface. |
| `29:BCAB` | `57 84 00` | encoded | `00:8457` | `29:BCAA` | Call the second interface. |
| `29:BCCA` | `1E 85 00` | encoded | `00:851E` | `29:BCC9` | Queue the command. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 29:BAD6

Action two, require ground and exact camera position

```asm
; Source    M   X   Instruction       Interpretation
29:BAD6   8   8   LDA $0A03         ; Load player contact.
29:BAD9   8   8   AND #$04          ; Isolate floor support.
29:BADB   8   8   BEQ $29:BB05      ; Wait if airborne.
29:BADD   8   8   LDA $0A7D         ; Read the player control flags.
29:BAE0   8   8   BIT #$10          ; Test bit four.
29:BAE2   8   8   BNE $29:BAE4      ; The target is the next instruction either way.
29:BAE4   8   8   REP #$20          ; Use word camera coordinates.
29:BAE6  16   8   LDA $1E5D         ; Load the camera X origin.
29:BAE9  16   8   CMP #$0E00        ; Compare with 3584.
29:BAEC  16   8   BNE $29:BB05      ; Both 3583 and 3585 wait.
29:BAEE  16   8   SEP #$20          ; Return to byte A.
29:BAF0   8   8   JSL $08DCDD       ; Request player control. A living player with bit four set gains bit five.
29:BAF4   8   8   JSL $08DD20       ; Without bit four, command $BA supersedes the preceding command.
29:BAF8   8   8   LDA #$04          ; Choose resource four.
29:BAFA   8   8   STA $1F18         ; Publish its selector.
29:BAFD   8   8   JSL $00AD18       ; Submit the loader.
29:BB01   8   8   LDA #$04          ; Select the loader wait.
29:BB03   8   8   STA $02           ; Set the next action.
29:BB05   8   8   SEP #$20          ; Normalize the accumulator. The camera failure path arrives in word mode.
29:BB07   8   8   RTS               ; Return to the actor dispatcher.
```

### 29:BB08

Action four, wait for both loader and transfer cursor

```asm
; Source    M   X   Instruction       Interpretation
29:BB08   8   8   LDA $0040         ; Read the loader slot.
29:BB0B   8   8   BNE $29:BB05      ; Wait while occupied.
29:BB0D   8   8   LDA $1F38         ; Read the transfer cursor.
29:BB10   8   8   BNE $29:BB05      ; Any nonzero cursor also defers.
29:BB12   8   8   LDA #$06          ; Select initialization.
29:BB14   8   8   STA $02           ; Write action six.
29:BB16   8   8   LDA #$04          ; Load four.
29:BB18   8   8   STA $00A3         ; Set the room control.
29:BB1B   8   8   LDA $001F39       ; Fetch the global gate with long addressing.
29:BB1F   8   8   BEQ $29:BB21      ; Both outcomes enter $29:BB21 immediately.
```

### 29:BC7C

Step fourteen, start the meter and issue commands

```asm
; Source    M   X   Instruction       Interpretation
29:BC7C   8   8   LDA #$0A          ; Select action ten.
29:BC7E   8   8   STA $02           ; Publish the new action.
29:BC80   8   8   STZ $03           ; Reset the substep.
29:BC82   8   8   LDA #$3C          ; Load the initial 60 visits.
29:BC84   8   8   STA $33           ; Arm the countdown.
29:BC86   8   8   REP #$20          ; Widen A to copy D.
29:BC88  16   8   TDC               ; Take the actor address.
29:BC89  16   8   STA $1F1F         ; Publish the meter owner.
29:BC8C  16   8   SEP #$20          ; Restore byte A.
29:BC8E   8   8   REP #$10          ; Use word indices.
29:BC90   8  16   LDY #$013C        ; Source pointer-table byte offset $013C.
29:BC93   8  16   LDX #$0040        ; Destination color offset $0040.
29:BC96   8  16   JSL $018000       ; Invoke the palette service.
29:BC9A   8  16   SEP #$10          ; Restore byte indices.
29:BC9C   8   8   LDA #$63          ; Select command $63.
29:BC9E   8   8   JSL $00849D       ; Call the command interface.
29:BCA2   8   8   LDA $001F39       ; Read the gate again.
29:BCA6   8   8   BEQ $29:BCB1      ; A zero now skips the second command and clear.
29:BCA8   8   8   LDA #$21          ; Select command $21.
29:BCAA   8   8   JSL $008457       ; Call the second interface.
29:BCAE   8   8   STZ $1F4F         ; Clear the byte held at $7F during the drop.
29:BCB1   8   8   RTS               ; Return without consuming a meter visit.
```

### 29:BCB2

Action ten, increment the meter or release on the extra tick

```asm
; Source    M   X   Instruction       Interpretation
29:BCB2   8   8   DEC $33           ; Predecrement the initial or repeated timer.
29:BCB4   8   8   BNE $29:BCE1      ; Submit and return while positive.
29:BCB6   8   8   LDA #$02          ; Set the repeat delay to two.
29:BCB8   8   8   STA $33           ; Reload even on the final comparison.
29:BCBA   8   8   LDA $27           ; Load the actor meter.
29:BCBC   8   8   AND #$7F          ; Ignore the high update bit.
29:BCBE   8   8   CMP #$20          ; Compare the old value with 32.
29:BCC0   8   8   BEQ $29:BCCF      ; Equality transfers to the combat setup at $29:BCCF.
29:BCC2   8   8   INC A             ; Increment the masked value.
29:BCC3   8   8   ORA #$80          ; Mark the meter update.
29:BCC5   8   8   STA $27           ; Publish HP.
29:BCC7   8   8   LDA #$15          ; Load the update command.
29:BCC9   8   8   JSL $00851E       ; Queue the command.
29:BCCD   8   8   BRA $29:BCE1      ; Join the common submission tail.
```

## Sources

- `docs/bosses/X2.md`
- `XSharp.Bosses.X2/Module.cs`
- `docs/parity/native-code/x2/x2-shared-298083.md`
- `docs/parity/native-code/x2/x2-shared-29c7a7.md`
- `docs/parity/native-code/x2/x2-pool-f653-3f.md`
- `docs/parity/native-code/x2/x2-pool-fa37-2e.md`
- `docs/parity/native-code/x2/x2-shared-02e7b4.md`
- `tools/parity/test_x2_bank29_hologram.py`
- `tools/parity/test_x2_shared_services.py`
- `XSharp.Tests/GameManagerTests.cs`
- `tools/parity/test_x2_bank29_fortress.py`

## Open questions

- The stage 05 regression starts at the first event scan with player (3648,440), grounded, 16 HP, camera (3584,272), seed $634B and $1F39=1. Visits one through four change ID, place both $3F/$0C walls, request the loader and enter the drop sequence. The test acknowledges the loader between visits, holds player movement and camera still, intercepts two command calls, clears the transfer cursors and runs both large and small scans. No elapsed time for a real load is assumed. Both wall allocations at $29:BA8D and $29:BAAE continue writing through X when $00:DA97 fails. With one free slot $1D18 increments once and with none twice. The second record's ID, argument and coordinates reach the next region in both controls. Full occupancy in play remains unverified.
- The prior animation study used supplied floor contacts. Here the original foreground and the two wall edits yield Y=441 on visits 240, 270, 295, 317, 336, 353, 369 and 383. Visit 384 requests selector $31 before the three high inventory bits select a route at $29:BC23. With none set, a separate Start-held text worker registers on 475. Its status is replayed after each small scan. The window lock clears on 695. Step twelve starts on 696 and the delay expires on 796.
- Action ten starts on 797 with D published to $1F1F. HP increments on 857, 859 and every other visit through 919. The extra comparison on 921 installs combat mode and command $80. Only the next receiver visit on 922 clears the high bit from $A0. The stationary target selects action four on 929. GameManagerTests checks inventory persistence. Module.cs lacks the corresponding encounter in this revision. Verify the selector and both release clocks in a complete run before assigning frame parity.
