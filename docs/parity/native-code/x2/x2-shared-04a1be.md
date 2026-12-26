# X2 — Wire Sponge spin gate, facing and guard counter

Entry `$04:A1BE` at file offset `$0221BE` in the unheadered image. X2 USA with D at the type 3 ID $23 body, DBR=$06, M8, X8 and binary arithmetic on entry. The combat action $06 dispatches four even offsets. The setup phase selects facing, requests one subtype $02 hook and falls through to the guard poll on success. Release signal $FF takes priority over a player crossing behind the boss. Only the continuing case increments the 16-bit timer and tests the sign of the difference from 120. The hook response determines when the body can return to Choose.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $23 | $02 | 1 | Action cleared for Choose or changed to Jump on guard failure. | `04:A177`, `04:A1B9`, `04:A1D3`, `04:A258` |
| Type 3 ID $23 | $03 | 1 | Phase byte indexing the four words. | `04:A13F`, `04:A14E`, `04:A179`, `04:A1BB`, `04:A1D5`, `04:A1E5`, `04:A25A` |
| Type 3 ID $23 | $05 | 2 | Integer world X. | `04:A15F`, `04:A1C0` |
| Type 3 ID $23 | $11 | 1 | Facing bit six, masked as a word at setup and tested through the adjacent byte. | `04:A15D`, `04:A169`, `04:A1C6` |
| Type 3 ID $23 | $33 | 2 | Guard clock, initialized at the existing successful allocation tail. | `04:A1D8`, `04:A1DA`, `04:A1DC` |
| Low WRAM | $09DD | 2 | Integer player X. | `04:A161`, `04:A1C3` |
| WRAM | $7F:CD91 | 1 | Guard failure $FF, reversal one and return acknowledgement two. | `04:A154`, `04:A1AF`, `04:A250` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:A144` | `4C A1` | `04` | `04:A14C` | `04:A141` | guard phase offset $00. |
| `04:A146` | `AF A1` | `04` | `04:A1AF` | `04:A141` | guard phase offset $02. |
| `04:A148` | `F2 A1` | `04` | `04:A1F2` | `04:A141` | guard phase offset $04. |
| `04:A14A` | `50 A2` | `04` | `04:A250` | `04:A141` | guard phase offset $06. |
| `04:A170` | `1C DB 00` | encoded | `00:DB1C` | `04:A16F` | Request a main record. Both returns have M8 and X16. |
| `04:A1AC` | `90 C6 08` | encoded | `08:C690` | `04:A1AB` | Install pose five. |
| `04:A1EA` | `90 C6 08` | encoded | `08:C690` | `04:A1E9` | Set pose six. |
| `04:A1EE` | `73 C6 08` | encoded | `08:C673` | `04:A1ED` | Tick the pose on the transition and on every continuing guard. |
| `04:A25D` | `73 C6 08` | encoded | `08:C673` | `04:A25C` | Advance the script even on return acknowledgement. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:A13F

Existing guard phase dispatch anchoring the bank-local table.

```asm
; Source    M   X   Instruction       Interpretation
04:A13F   8   8   LDX $03           ; Read an even byte offset.
04:A141   8   8   JMP ($A144,X)     ; Use the word at that displacement in the local table.
```

### 04:A14C

Setup, signal reset and horizontal orientation.

```asm
; Source    M   X   Instruction       Interpretation
04:A14C   8   8   LDA #$02
04:A14E   8   8   STA $03           ; Continue in phase two.
04:A150   8   8   STZ $2F           ; Clear flight.
04:A152   8   8   LDA #$00
04:A154   8   8   STA $7FCD91       ; Remove the previous hook signal.
04:A158   8   8   REP #$20
04:A15A  16   8   LDA #$0040
04:A15D  16   8   TRB $11           ; Clear facing bit six using a word mask.
04:A15F  16   8   LDA $05
04:A161  16   8   CMP $09DD         ; Compare owner X to player X.
04:A164  16   8   BPL $04:A16D      ; A nonnegative difference jumps directly with M16.
04:A166  16   8   LDA #$0040
04:A169  16   8   TSB $11           ; Set bit six when player X is ahead to the right.
04:A16B  16   8   SEP #$20          ; This path narrows A before allocation.
```

### 04:A16D

Existing allocation. The other entry has M8 through the call and returns with the same widths.

```asm
; Source    M   X   Instruction       Interpretation
04:A16D  16   8   REP #$10          ; Select word indices while preserving M.
04:A16F  16  16   JSL $00DB1C       ; Request a main record. Both returns have M8 and X16.
```

### 04:A173

Failure path after the width change.

```asm
; Source    M   X   Instruction       Interpretation
04:A173   8  16   BEQ $04:A17C      ; Z set permits installation of the linked hook.
04:A175   8  16   SEP #$10          ; Restore byte indices on failure.
04:A177   8   8   STZ $02           ; Clear both selectors on failure.
04:A179   8   8   STZ $03
04:A17B   8   8   RTS
```

### 04:A1A7

Existing pose selection falls into the guard signal gate.

```asm
; Source    M   X   Instruction       Interpretation
04:A1A7   8  16   SEP #$30          ; Normalize both widths after setup.
04:A1A9   8   8   LDA #$05
04:A1AB   8   8   JSL $08C690       ; Install pose five.
```

### 04:A1AF

Active failure return.

```asm
; Source    M   X   Instruction       Interpretation
04:A1AF   8   8   LDA $7FCD91       ; Check the active guard signal on every visit.
04:A1B3   8   8   CMP #$FF
04:A1B5   8   8   BNE $04:A1BE      ; All values except $FF proceed to the facing test.
04:A1B7   8   8   LDA #$02
04:A1B9   8   8   STA $02           ; Failure signal jumps directly to action two.
04:A1BB   8   8   STZ $03
04:A1BD   8   8   RTS               ; No pose tick and no counter increment on this return.
```

### 04:A1BE

Project player distance onto the retained direction.

```asm
; Source    M   X   Instruction       Interpretation
04:A1BE   8   8   REP #$20
04:A1C0  16   8   LDA $05
04:A1C2  16   8   SEC
04:A1C3  16   8   SBC $09DD         ; Subtract integer player X modulo 65536.
04:A1C6  16   8   BIT $10           ; Word BIT copies bit six of +$11 into V.
04:A1C8  16   8   BVC $04:A1CE
04:A1CA  16   8   EOR #$FFFF        ; Negate the difference when facing right.
04:A1CD  16   8   INC A
04:A1CE  16   8   ASL A             ; ASL transfers the projected sign into carry.
04:A1CF  16   8   BCC $04:A1D8      ; Nonnegative including zero proceeds to the word timer.
04:A1D1  16   8   SEP #$20
04:A1D3   8   8   STZ $02           ; A player behind the facing cancels to Choose.
04:A1D5   8   8   STZ $03
04:A1D7   8   8   RTS
```

### 04:A1D8

The guard clock is a word, including on the first visit.

```asm
; Source    M   X   Instruction       Interpretation
04:A1D8  16   8   INC $33           ; Increment both bytes of +$33.
04:A1DA  16   8   LDA $33
04:A1DC  16   8   CMP #$0078        ; Compare with 120.
04:A1DF  16   8   SEP #$20          ; Preserve the N result while returning to A8.
04:A1E1   8   8   BMI $04:A1ED      ; A negative difference keeps pose five.
04:A1E3   8   8   LDA #$04
04:A1E5   8   8   STA $03           ; Select cast phase four.
04:A1E7   8   8   LDA #$06
04:A1E9   8   8   JSL $08C690       ; Set pose six.
04:A1ED   8   8   JSL $08C673       ; Tick the pose on the transition and on every continuing guard.
04:A1F1   8   8   RTS
```

### 04:A250

Wait for the hook return after the existing cast producer.

```asm
; Source    M   X   Instruction       Interpretation
04:A250   8   8   LDA $7FCD91       ; Read the same signal after casting.
04:A254   8   8   CMP #$02          ; Value two acknowledges the return.
04:A256   8   8   BNE $04:A25C
04:A258   8   8   STZ $02           ; Reset both selectors to Choose.
04:A25A   8   8   STZ $03
04:A25C   8   8   JSL $08C673       ; Advance the script even on return acknowledgement.
04:A260   8   8   RTS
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
- `tools/parity/test_x2_bank03_wire.py`
- `tools/parity/test_x2_bank03_wire_order.py`

## Open questions

- Regular scheduler evidence in test_x2_bank03_wire_order.py runs $00:CEAB up to $00:CF3C each visit. With the gates clear, $00:CED4 scans main projectiles, $00:CEEE scans bodies and $00:CF39 scans small effects. Start combat on visit one with seed 11 and target X 58 pixels left of the body. Guard allocates its hook on visit two. The hook enters phase two on visit three. The owner selects GuardCast at 121 and the hook sees that substep at 122. The cast marker at 144 admits ten small links while the hook still has owner X. The hook moves to X minus 34 on 145. The signal from $03:D85A reaches $04:A258 in the same visit. Choose is selected at 185 on the stage 2 foreground or 179 on stage 12. The last link retires in that small-effect scan. The main hook retires one visit later. The stage 12 case supplies the initial placement and loader state independently of teleporter logic.
- These visit counts describe a controller comparison. The probe calls the body before the main projectile and then the small effects. In the game loop $00:CED4 precedes $00:CEEE. A newly cast hook waits for the next main projectile scan there. Do not use the hook and link frame numbers below as a game-loop timeline.
- With the same integral body and target as WireSpongeHookTests, (208,160) and X=150, seed 11 selects Spin on combat visit one. Visit two installs the hook and spends the first guard count. Visit 121 selects GuardCast. The native marker arrives on 144 and requests all ten links if slots permit. Cast tests vary free capacity from zero to eleven and confirm a ten-record limit, first free search and ordinal order in either direction. No marker is injected into the combat run.
- At guard count 119 a player behind the retained facing cancels to Choose, except when $7F:CD91=$FF jumps to action two first. Both exits skip the script tick. Exact X equality stays in front from both directions. The counter test compares a word with $0078 and branches on N. Direct controls use $8076 and $8077 before increment to distinguish this from unsigned comparison or equality alone. Such values are outside the observed ordinary run.
- WireSpongeControl.Guard uses a byte and equality at 120. Its successful setup also spends count one. The continuous counter agrees in the tested domain. Verify links independently of the body timer. WireSpongeHook.GuardLink waits for an ordinal match after reversal, while the native state six immediately runs its return-distance test. The adjacent isolated code at $03:EE3D does not occur on either room trace.
