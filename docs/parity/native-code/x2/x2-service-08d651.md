# X2 — Actor overlap supplies a wall-kick side to the player

X2 USA $08:D651 at headerless file 0x045651 tests the current actor against player slot $09D8. On overlap the player byte $0A04 becomes (old & $3F) | $80, with $40 added for a nonnegative horizontal correction. On a miss it stays unchanged. The descriptor comparison at $08:D8ED..D911 produces the signed correction at absolute $0000 from the adjusted center difference and inclusive overlap depth. Within the ordinary coordinate range, an actor center left of the player gives a positive correction and sets bit 6. Equal centers follow the other branch and clear bit 6. Successive calls can overwrite the side only on a successful test. The player path at $08:98E8 checks fresh Jump and consumes these high bits before its head and side probes. The local actor byte +$2C remains a separate displacement result. The reviewed callers use byte A and indices at dispatch, as shown by adjacent byte immediates and the controller traces. REP #$10 widens the indices for the player address and correction word. The overlap service exits a completed comparison with byte A and word indices at $08:D958..D95D. PHP and PLP restore the original status including carry at the shared wrapper.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Player slot at $09D8 | +$2C | 1 | Absolute $0A04. An overlap sets bit 7 and replaces bit 6 with the nonnegative correction test while preserving bits 0 through 5. A miss preserves the byte. With player direct page this same field feeds the kick request. | `08:D65F`, `08:D664`, `08:D66E`, `03:A841`, `03:A846`, `03:A850`, `08:98EE`, `08:98F2` |
| Absolute data bank | $0000 | 2 | Signed horizontal correction in whole pixels from the completed actor versus player comparison. Only its sign is consumed by these publication paths. | `08:D667`, `03:A849` |
| Actor direct page | +$2C | 1 | Local displacement contact byte. The platform uses bit 0, the bank $03 path masks out bit 7, and the shell primes it with $80. Its physical address differs from the player slot field. | `01:8F96`, `02:DC89`, `01:CB15`, `01:CB28`, `03:A6D0`, `03:A6D9` |
| Actor direct page | +$20 | 2 | Current descriptor word interpreted under the active data bank. The bank $01 caller selects $D4F5 then $D4F1, and the bank $03 caller saves the word before temporarily substituting $D036. | `01:CB1C`, `01:CB35`, `03:A82E`, `03:A834`, `03:A854` |
| Actor direct page in bank $01 handler | +$01 | 1 | Unscaled byte offset into the bank $01 table at $CA9F. Offset $02 selects the paired overlap path. | `01:CA9A` |
| Actor direct page in bank $01 handler | +$34 | 1 | Copy of the local contact byte written only when its first pass set bit 0. | `01:CB2E` |
| Actor direct page in bank $03 handler | +$03 | 1 | Phase byte incremented after the player checks if $1F57 is nonzero. | `03:A6E8` |
| Absolute data bank | $1F57 | 1 | The bank $03 caller tests this byte after any movement transfer to decide whether to increment the actor phase. | `03:A6E3`, `03:A6E6` |
| Player direct page | +$3B | 1 | Fresh button input byte. Bit 7 gates this wall-kick attempt. | `08:98E8`, `08:98EA` |
| Player direct page | +$81 | 1 | Side probe index forced to one for a direct request from an actor publication. | `08:98F5`, `08:98F7` |
| Player direct page | +$4F | 1 | Saved direction byte computed from Y XOR $40. On the direct path Y contains only the published bit 6. | `08:98F4`, `08:BA4E`, `08:BA50` |
| Player direct page | +$8A | 1 | Nonzero enables the normal kick request even on side probe materials $3E and $3F. | `08:9915`, `08:9922` |
| Player direct page | +$3C | 1 | Nonzero sends the failed side probe path to $B9C8. | `08:9929`, `08:992B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:8F8F` | `7F CC 08` | encoded | `08:CC7F` | `01:8F8E` | Platform displacement before the second test. |
| `01:8F93` | `51 D6 08` | encoded | `08:D651` | `01:8F92` | Platform call to the shared actor contact publisher. |
| `01:8F9C` | `2E CD 08` | encoded | `08:CD2E` | `01:8F9B` | Apply movement when local bit 0 admits the transfer. |
| `02:DC90` | `51 D6 08` | encoded | `08:D651` | `02:DC8F` | Shell publication before the kick test. |
| `02:DC94` | `65 DD` | `02` | `02:DD65` | `02:DC93` | Bank $02 shell-specific cooldown and kick logic. |
| `01:CAA1` | `15 CB` | `01` | `01:CB15` | `01:CA9C` | State offset $02 in the three-word program-bank table at $CA9F. |
| `01:CB21` | `7F CC 08` | encoded | `08:CC7F` | `01:CB20` | First displacement with actor descriptor $D4F5. |
| `01:CB25` | `51 D6 08` | encoded | `08:D651` | `01:CB24` | First high-bit publication under descriptor $D4F5. |
| `01:CB3A` | `7F CC 08` | encoded | `08:CC7F` | `01:CB39` | Second displacement with actor descriptor $D4F1. |
| `01:CB3E` | `51 D6 08` | encoded | `08:D651` | `01:CB3D` | Second high-bit publication under descriptor $D4F1. |
| `03:A6D7` | `2C A8` | `03` | `03:A82C` | `03:A6D6` | Local bank $03 variant uses a temporary descriptor. |
| `03:A83A` | `65 D8 08` | encoded | `08:D865` | `03:A839` | Call the same descriptor overlap service as the shared publisher. |
| `08:D658` | `65 D8 08` | encoded | `08:D865` | `08:D657` | Long call to compare the actor and player descriptors and provide signed corrections. |
| `08:98FA` | `47 BA` | `08` | `08:BA47` | `08:98F9` | Direct contact path passes the masked side to the common kick request. |
| `08:98FD` | `B5 D5 08` | encoded | `08:D5B5` | `08:98FC` | Long call to the head probe when player bit 7 is clear. |
| `08:9903` | `73 D6 08` | encoded | `08:D673` | `08:9902` | Long call to terrain side probes when the direct contact path was unavailable. |
| `08:9913` | `47 BA` | `08` | `08:BA47` | `08:9912` | Terrain alternative passes the direction supplied by the probe. |
| `08:9927` | `8E BA` | `08` | `08:BA8E` | `08:9926` | Special $3F branch without the override. |
| `08:992E` | `C8 B9` | `08` | `08:B9C8` | `08:992D` | Secondary jump admission after failing the side probe. |
| `08:BA55` | `64 C6` | `08` | `08:C664` | `08:BA54` | Common player state setter entered with A equal to $10. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:D651

Recheck actor overlap and publish contact and side in the player slot.

```asm
; Source    M   X   Instruction       Interpretation
08:D651   8   8   PHP               ; Save caller flags. The final PLP restores the incoming carry regardless of the hit result.
08:D652   8   8   REP #$10          ; Widen X and Y for a full slot address and a signed correction word.
08:D654   8  16   LDX #$09D8        ; Target the player slot at $09D8. The direct page still belongs to the actor.
08:D657   8  16   JSL $08D865       ; Compare both active descriptors. A completed comparison returns byte A and word indices. For Slidame this follows the $01:D822 correction. The second call sees the revised integer coordinates while the field itself has yet to move.
08:D65B   8  16   BCC $08:D671      ; Carry clear skips every write to the player, preserving any earlier publication.
08:D65D   8  16   LDA #$80
08:D65F   8  16   TSB $0A04         ; Set the player contact bit without changing the lower seven bits.
08:D662   8  16   LDA #$40
08:D664   8  16   TSB $0A04         ; Provisionally set player bit 6 for the nonnegative side.
08:D667   8  16   LDY $0000         ; Read the signed horizontal correction word from absolute scratch, distinct from the actor header.
08:D66A   8  16   BPL $08:D671      ; Keep bit 6 if the correction is nonnegative.
08:D66C   8  16   LDA #$40
08:D66E   8  16   TRB $0A04         ; Clear only bit 6 for a negative correction. Bits 0 through 5 remain intact. At Y=551 the right middle field leaves $81 on an inward overlap. The left middle field leaves $C2 by skipping this clear.
08:D671   8  16   PLP               ; Restore the saved status, including the incoming index width.
```

### 08:D672

Return to the actor after status restoration.

```asm
; Source    M   X   Instruction       Interpretation
08:D672   8   8   RTL               ; The callers shown here resume with byte accumulator and indices. Read the player byte for the result.
```

### 01:8F8E

Crystal Hunter platform separates the player publication from the carry-along test.

```asm
; Source    M   X   Instruction       Interpretation
01:8F8E   8   8   JSL $08CC7F       ; Run displacement first with the platform as the current direct page.
01:8F92   8   8   JSL $08D651       ; Recheck the adjusted player using the shared contact publisher.
01:8F96   8   8   LDA $2C           ; Read the platform byte at +$2C. The high-bit publication went to the player slot.
01:8F98   8   8   LSR A
01:8F99   8   8   BCC $01:8F9F      ; The low bit shifted out of the platform byte decides whether to apply platform movement.
01:8F9B   8   8   JSL $08CD2E       ; Apply integer position deltas to the player.
01:8F9F   8   8   RTS
```

### 02:DC87

The detached Crystal Snail shell publishes before the kick test.

```asm
; Source    M   X   Instruction       Interpretation
02:DC87   8   8   LDA #$80
02:DC89   8   8   STA $2C           ; Prime the shell contact byte with $80.
02:DC8B   8   8   JSL $08CC7F       ; Run displacement against the player.
02:DC8F   8   8   JSL $08D651       ; Recheck contact before the separate shell kick routine can change the descriptor.
02:DC93   8   8   JSR $DD65         ; Enter the cooldown and lower-box test. No branch on the restored carry precedes it.
```

### 01:CA9A

Locate a caller with two consecutive descriptor tests.

```asm
; Source    M   X   Instruction       Interpretation
01:CA9A   8   8   LDX $01           ; Read an even actor state byte.
01:CA9C   8   8   JMP ($CA9F,X)     ; Index three program-bank words. Offset $02 selects the two-pass handler.
```

### 01:CB15

Publish twice with different actor descriptors, preserving the first side across a second miss.

```asm
; Source    M   X   Instruction       Interpretation
01:CB15   8   8   STZ $2C           ; Clear the actor byte once before both passes.
01:CB17   8   8   REP #$20
01:CB19  16   8   LDA #$D4F5        ; Load the first descriptor offset as a word.
01:CB1C  16   8   STA $20           ; Replace the local actor descriptor pointer.
01:CB1E  16   8   SEP #$20
01:CB20   8   8   JSL $08CC7F       ; Apply the first displacement with A restored to byte mode.
01:CB24   8   8   JSL $08D651       ; The first overlap publication uses the adjusted player position.
01:CB28   8   8   LDA $2C           ; Read the actor contact byte rather than the absolute player byte.
01:CB2A   8   8   BIT #$01
01:CB2C   8   8   BEQ $01:CB30      ; Skip the copy if actor bit 0 is clear.
01:CB2E   8   8   STA $34           ; Retain the whole actor contact byte at +$34 on this path.
01:CB30   8   8   REP #$20
01:CB32  16   8   LDA #$D4F1        ; Select a second descriptor four bytes before the first.
01:CB35  16   8   STA $20           ; Install the second word without resetting the player flags.
01:CB37  16   8   SEP #$20
01:CB39   8   8   JSL $08CC7F       ; Run the second displacement.
01:CB3D   8   8   JSL $08D651       ; A successful second overlap supplies the current side. A miss leaves the high bits untouched.
```

### 03:A6CE

An actor in bank $03 applies a local variant between displacement and platform movement.

```asm
; Source    M   X   Instruction       Interpretation
03:A6CE   8   8   LDA #$80
03:A6D0   8   8   STA $2C           ; Prime the actor contact byte with bit 7.
03:A6D2   8   8   JSL $08CC7F       ; Apply displacement with the original descriptor.
03:A6D6   8   8   JSR $A82C         ; The local subroutine temporarily replaces the descriptor for the player publication only.
03:A6D9   8   8   LDA $2C           ; Read the actor result after restoring its descriptor.
03:A6DB   8   8   AND #$7F
03:A6DD   8   8   BEQ $03:A6E3      ; Ignore the priming bit and skip movement transfer if all remaining bits are zero.
03:A6DF   8   8   JSL $08CD2E       ; Transfer actor movement to the player.
03:A6E3   8   8   LDA $1F57
03:A6E6   8   8   BEQ $03:A6EA      ; Zero at $1F57 returns without a phase increment.
03:A6E8   8   8   INC $03           ; Increment the actor phase for a nonzero gate.
03:A6EA   8   8   RTS
```

### 03:A82C

Publish the same two player bits using a temporary descriptor.

```asm
; Source    M   X   Instruction       Interpretation
03:A82C   8   8   REP #$10          ; Widen the index registers for both descriptor and slot words.
03:A82E   8  16   LDX $20           ; Load the original actor descriptor.
03:A830   8  16   PHX               ; Save it across the temporary comparison.
03:A831   8  16   LDX #$D036        ; Use the local descriptor offset $D036.
03:A834   8  16   STX $20           ; Install the temporary descriptor on the current actor.
03:A836   8  16   LDX #$09D8        ; Target the same player base as the shared publisher.
03:A839   8  16   JSL $08D865       ; A successful comparison supplies the signed horizontal correction.
03:A83D   8  16   BCC $03:A853      ; A miss restores the descriptor without touching the player flags.
03:A83F   8  16   LDA #$80
03:A841   8  16   TSB $0A04         ; Set player bit 7 on overlap.
03:A844   8  16   LDA #$40
03:A846   8  16   TSB $0A04         ; Set the provisional side bit.
03:A849   8  16   LDY $0000         ; Read the complete signed correction into Y.
03:A84C   8  16   BPL $03:A853      ; Nonnegative retains bit 6.
03:A84E   8  16   LDA #$40
03:A850   8  16   TRB $0A04         ; Negative clears only bit 6.
03:A853   8  16   PLX               ; Recover the saved descriptor on both paths.
03:A854   8  16   STX $20           ; Restore the actor pointer.
03:A856   8  16   SEP #$10          ; Return indices to byte mode.
03:A858   8   8   RTS
```

### 08:98E8

On fresh Jump, prefer the player contact byte before probing terrain.

```asm
; Source    M   X   Instruction       Interpretation
08:98E8   8   8   LDA $3B           ; Under player direct page $09D8, read the fresh input byte.
08:98EA   8   8   BIT #$80
08:98EC   8   8   BEQ $08:9938      ; Without a new Jump edge, skip both kick paths here.
08:98EE   8   8   LDA $2C           ; Read +$2C at player address $0A04. The field scan is later than the current player pass. The next visit reads this publication before the two clears at $08:9493 and $00:CEA8.
08:98F0   8   8   BPL $08:98FC      ; Bit 7 clear falls through the separate terrain checks at $98FC.
08:98F2   8   8   AND #$40          ; Retain only the published side, either zero or $40.
08:98F4   8   8   TAY               ; Pass that side in Y.
08:98F5   8   8   STZ $81           ; Clear the probe index before forcing it to one.
08:98F7   8   8   INC $81           ; Set player +$81 to one. At 17 pixels the field caused zero displacement. Bit seven still admits this route when the grid test alone would fail.
08:98F9   8   8   JMP $BA47         ; Enter the common wall-kick request without testing the head or side tiles. Clearing just the upper two bits before the next pass forces $08:98FC. Visits 181 and 213 still permit the terrain kick. Visits 196 and 232 lose it.
```

### 08:98FC

The alternate path checks headroom, side contact and special materials.

```asm
; Source    M   X   Instruction       Interpretation
08:98FC   8   8   JSL $08D5B5       ; Run the head clearance helper only after bit 7 was clear.
08:9900   8   8   BCS $08:9938      ; Carry set bypasses this kick request.
08:9902   8   8   JSL $08D673       ; Probe the two terrain sides for an alternative direction in Y.
08:9906   8   8   BCC $08:9929      ; Carry clear takes the no-side path.
08:9908   8   8   CMP #$3E
08:990A   8   8   BEQ $08:9915      ; Material $3E uses its own override gate.
08:990C   8   8   CMP #$3F
08:990E   8   8   BEQ $08:9922      ; Material $3F uses a different special handler.
08:9910   8   8   BVC $08:9912      ; The BVC target is the next instruction. Both V values reach the same jump.
08:9912   8   8   JMP $BA47         ; Request the wall kick using the direction from the probe.
```

### 08:9915

Handle the first special side result.

```asm
; Source    M   X   Instruction       Interpretation
08:9915   8   8   LDA $8A
08:9917   8   8   BNE $08:9912      ; A nonzero override accepts the probe direction.
08:9919   8   8   LDA #$02
08:991B   8   8   STA $26           ; Without the override store $02 in player +$26.
08:991D   8   8   JSL $08DBE4       ; Call the special response path and return.
08:9921   8   8   RTS
```

### 08:9922

Handle the second special side result.

```asm
; Source    M   X   Instruction       Interpretation
08:9922   8   8   LDA $8A
08:9924   8   8   BNE $08:9912      ; A nonzero override again accepts the probe direction.
08:9926   8   8   JMP $BA8E         ; Otherwise leave through the shared $3F handler.
```

### 08:9929

A failed side probe consults a separate jump gate.

```asm
; Source    M   X   Instruction       Interpretation
08:9929   8   8   LDA $3C           ; Read the byte at player +$3C.
08:992B   8   8   BEQ $08:9930      ; A zero value leads to the last fallback test.
08:992D   8   8   JMP $B9C8         ; A nonzero value transfers to the jump admission helper.
```

### 08:9930

Continue the no-side route through a secondary test.

```asm
; Source    M   X   Instruction       Interpretation
08:9930   8   8   JSR $B6C7         ; Run the secondary test before the normal continuation.
08:9933   8   8   BNE $08:9938      ; A nonzero result resumes at $9938.
08:9935   8   8   JMP $BAE0         ; A zero result transfers to $BAE0.
```

### 08:BA47

Convert the supplied side to a saved direction and request state $10.

```asm
; Source    M   X   Instruction       Interpretation
08:BA47   8   8   SEP #$30          ; Normalize both widths to bytes before reading Y.
08:BA49   8   8   STZ $55           ; Clear player +$55.
08:BA4B   8   8   STZ $6C           ; Clear player +$6C.
08:BA4D   8   8   TYA
08:BA4E   8   8   EOR #$40          ; Invert bit 6 of the supplied side.
08:BA50   8   8   STA $4F           ; Save the inverted side. A published $C0 contributes zero here and $80 contributes $40, independent of the lower six bits. The twelve-pixel and seventeen-pixel field tests save zero from the left field and $40 from the right.
08:BA52   8   8   LDA #$10
08:BA54   8   8   JMP $C664         ; Pass action $10 to the player state setter.
```

## Sources

- `docs/parity/native-code/x2/x2-crystal-hunter.md`
- `docs/parity/native-code/x2/x2-crystal-snail.md`
- `docs/parity/native-code/x2/x2-wall-contact.md`
- `docs/parity/x2-wall-kick-input-source.json`
- `docs/parity/stag-wall-kick-entry-source.json`
- `XSharp.Bosses.X2/Controllers/CrystalSnailShellControl.cs`
- `XSharp.Bosses.X2/CrystalSnailShell.cs`
- `tools/parity/test_x2_slidame_kick.py`
- `tools/parity/native_slidame_kick.py`
- `XSharp/Engine/Entities/PlayerSolidContacts.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SlidameSideDevice.cs`
- `XSharp.Enemies.X2/Enemies/Functional/SlidameFieldContact.cs`
- `docs/enemies/native/slidame-encounter-source.json`

## Open questions

- test_x2_slidame_kick.py supplies the Intro placement at (6528,688), clock 51 at admission and camera (6400,560). After the field launch, set a falling player at Y=551, once at each inward offset 12, 17 or 18 from each middle field, before visits 181, 196, 213 and 232. Each of the 24 branches uses two $00:CE73 scans, a neutral player update and then fresh Jump. A held input with no new edge never reaches this decision. At 12 the field shifts X by four pixels. At 17 it shifts by zero. Both publish the same side. At 18 it misses.
- At contact visit 196 the columns have centers 6464 and 6592. At 232 the centers are 6482 and 6574. Both visits give four field-only admissions each. Suppressing bits 6 and 7 at the following boundary makes the player stay in action eight. The two earlier-column controls at 181 and 213 preserve the jump even through the grid route. A successful request selects action $10 on the next player visit before the fields can update again.
- native_slidame_kick.py measures the same contacts with the X2 profile, active world and sprite collisions and the same solid masks on three rows across eleven columns. SlidameField.Step passes displacement and crush directions. No field contact source supplies a side to Player.RefreshSolidContacts. Managed Player.Tick misses all eight field-only admissions. The other sixteen jump decisions agree. At the 12-pixel starts near a solid column the managed player is already one pixel higher before field displacement in four controls.
- The Slidame cases use a prepared fall. A recorded player route remains open. The separate shell and platform examples still need their own scheduler traces. The controller traces support the player register convention without establishing that those actors caused a recorded wall kick.
- CrystalSnailShellControl.Displacement returns an X/Y push and CrystalSnailShell applies it to the player before returning adjusted coordinates. This local managed path has no explicit counterpart to the second overlap and high-bit publication. A separate engine collision path may supply equivalent wall behavior.
- The descriptor words $D4F5, $D4F1 and $D036 are stored without a bank byte. Bank $06 is the local data-bank convention. The note does not assign a name to the actors in banks $01 and $03 that use these three descriptors.
