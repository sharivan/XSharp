# X2 — Overdrive Ostrich HP fill, both arena requests and player release

Entry `$08:E8FE` at file offset `$0468FE` in the unheadered image. X2 USA. D selects type 3 ID $35 and DBR=$06. Decimal clear. Step $0E starts with a byte countdown of two. On expiry it restores two, strips the high HP bit and compares for equality with 32. A gain sets the dirty bit before command $15. The first expiry with exactly 32 enters live mode and orders action 4 step 0. With A and indexes briefly 16-bit, the room logic writes requested camera limits and follow targets. It then orders player release, selects pose $0C and conditionally submits command $1A. The M8 X8 return at $08:E97C rejoins $08:E803. No Run instruction is dispatched from this release.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $35 at D | +$01 | 1 | Live primary mode becomes 2. | `08:E91C` |
| Type 3 ID $35 at D | +$02 | 1 | Run action 4 on the next pass. | `08:E920` |
| Type 3 ID $35 at D | +$03 | 1 | Fill displacement $0E returns to zero. | `08:E7FE`, `08:E922` |
| Type 3 ID $35 at D | +$27 | 1 | HP in bits 0..6. A gain sets bit 7 for the gauge. | `08:E906`, `08:E908`, `08:E90A`, `08:E911` |
| Type 3 ID $35 at D | +$34 | 1 | Two-visit divider, reloaded on every expiry. | `08:E8FE`, `08:E904` |
| Low WRAM | $0000 | 2 | Absolute scratch for requested camera Y. | `08:E92F`, `08:E946`, `08:E94F` |
| Low WRAM | $1FAD | 2 | Stage and variant. Only the stage selects limits. | `08:E932`, `08:E935`, `08:E938` |
| Low WRAM | $1E6E | 2 | Requested left camera limit before $00:E166. | `08:E949` |
| Low WRAM | $1E70 | 2 | Requested right camera limit before $00:E166. | `08:E94C` |
| Low WRAM | $1E78 | 2 | Requested top camera limit before $00:E166. | `08:E952` |
| Low WRAM | $1E7E | 2 | Requested bottom camera limit before $00:E166. | `08:E955` |
| Low WRAM | $1E84 | 4 | Two horizontal follow targets in screen pixels. | `08:E95B`, `08:E961` |
| Low WRAM | $0A7B | 1 | Player request consumed on the next $08:9428 visit. | `08:E966` |
| Low WRAM | $1F39 | 1 | Nonzero permits the final command only. | `08:E970`, `08:E974` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:E816` | `FE E8` | `08` | `08:E8FE` | `08:E800` | Step $0E, fill or release. |
| `08:E916` | `1E 85 00` | encoded | `00:851E` | `08:E915` | Send command $15 only on a gain. |
| `08:E967` | `02 DD 08` | encoded | `08:DD02` | `08:E966` | Write player request $80, clear bits $80 and $20 in $0A7D and zero $0A46. |
| `08:E96D` | `90 C6 08` | encoded | `08:C690` | `08:E96C` | Select pose $0C without a separate advance here. |
| `08:E979` | `57 84 00` | encoded | `00:8457` | `08:E978` | Send command $1A after the player and pose changes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:E7FE

Existing index site for the new step words

```asm
; Source    M   X   Instruction       Interpretation
08:E7FE   8   8   LDX $03           ; X is the current byte displacement, already even.
08:E800   8   8   JSR ($E808,X)     ; Call a near pointer in bank $08. The primary display check follows at $08:E803.
```

### 08:E8FE

Step $0E, one HP every second visit

```asm
; Source    M   X   Instruction       Interpretation
08:E8FE   8   8   DEC $34           ; Decrement the byte counter.
08:E900   8   8   BNE $08:E97C      ; Any nonzero result returns without inspecting HP.
08:E902   8   8   LDA #$02
08:E904   8   8   STA $34           ; Restore the divider before both exit paths.
08:E906   8   8   LDA $27           ; Read HP including possible dirty bit.
08:E908   8   8   AND #$7F          ; Keep the low seven bits.
08:E90A   8   8   CMP #$20          ; Compare exactly 32.
08:E90C   8   8   BEQ $08:E91A      ; Z selects release, independent of the dirty flag.
08:E90E   8   8   INC A             ; Increment once on a mismatch.
08:E90F   8   8   ORA #$80          ; Set the dirty flag.
08:E911   8   8   STA $27           ; Publish HP before the command.
08:E913   8   8   LDA #$15
08:E915   8   8   JSL $00851E       ; Send command $15 only on a gain.
08:E919   8   8   RTS               ; Rejoin the caller without advancing the pose.
```

### 08:E91A

Commit Run and choose arena targets

```asm
; Source    M   X   Instruction       Interpretation
08:E91A   8   8   LDA #$02          ; Arrive with the countdown already reloaded.
08:E91C   8   8   STA $01           ; Set the primary live mode.
08:E91E   8   8   LDA #$04
08:E920   8   8   STA $02           ; Request action 4, Run.
08:E922   8   8   STZ $03           ; Clear its step byte.
08:E924   8   8   REP #$30          ; Widen A, X and Y together.
08:E926  16  16   LDX #$0000        ; Default horizontal minimum zero for stage twelve.
08:E929  16  16   LDY #$0F00        ; Maximum 3840.
08:E92C  16  16   LDA #$0718        ; Stage twelve Y lock is 1816.
08:E92F  16  16   STA $0000         ; Save the requested Y in absolute scratch.
08:E932  16  16   LDA $1FAD         ; Read stage and variant together.
08:E935  16  16   AND #$00FF        ; Discard the variant byte.
08:E938  16  16   CMP #$000C        ; Compare the stage number with 12.
08:E93B  16  16   BEQ $08:E949      ; Z keeps the rematch limits.
08:E93D  16  16   LDX #$1000        ; All other stages request minimum 4096.
08:E940  16  16   LDY #$1E00        ; Maximum 7680.
08:E943  16  16   LDA #$0318        ; Stage seven locks Y to 792.
08:E946  16  16   STA $0000         ; Replace the saved Y.
```

### 08:E949

Publish the request and return to the actor caller

```asm
; Source    M   X   Instruction       Interpretation
08:E949  16  16   STX $1E6E         ; Store the left request.
08:E94C  16  16   STY $1E70         ; Store the right request.
08:E94F  16  16   LDA $0000         ; Reload Y from absolute scratch.
08:E952  16  16   STA $1E78         ; Both vertical limits get that value.
08:E955  16  16   STA $1E7E         ; Write the bottom request.
08:E958  16  16   LDA #$0040
08:E95B  16  16   STA $1E84         ; Left target 64 screen pixels.
08:E95E  16  16   LDA #$00C0
08:E961  16  16   STA $1E86         ; Right target 192 screen pixels.
08:E964  16  16   SEP #$30          ; Restore byte A and indexes before the actor helpers.
08:E966   8   8   JSL $08DD02       ; Write player request $80, clear bits $80 and $20 in $0A7D and zero $0A46.
08:E96A   8   8   LDA #$0C
08:E96C   8   8   JSL $08C690       ; Select pose $0C without a separate advance here.
08:E970   8   8   LDA $001F39       ; Read the long bank-zero enable byte.
08:E974   8   8   BEQ $08:E97C      ; Z exits immediately.
08:E976   8   8   LDA #$1A
08:E978   8   8   JSL $008457       ; Send command $1A after the player and pose changes.
08:E97C   8   8   RTS               ; Return on both the waiting and release paths.
```

## Sources

- `docs/parity/native-code/x2/x2-overdrive-ostrich.md`
- `docs/parity/native-code/x2/x2-shared-08e9e9.md`
- `docs/parity/native-code/x2/x2-actor-tiranos.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-service-00da22.md`
- `docs/bosses/review/X2-OverdriveOstrich.md`
- `XSharp.Bosses.X2/OverdriveOstrich.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveOstrichControl.cs`
- `XSharp.Tests/X2OverdriveOstrichControlTests.cs`
- `docs/parity/native-code/x2/x2-pool-f653-24.md`
- `docs/parity/native-code/x2/x2-service-00d98d.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-service-00851e.md`
- `docs/parity/native-code/x2/x2-camera-scroll.md`
- `docs/parity/native-code/x2/x2-service-00d25a.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/parity/native-code/x2/x2-pool-f653-36.md`
- `XSharp.Bosses.X2/OverdriveTerrain.cs`
- `XSharp.Bosses.X2/Controllers/OverdriveRunnerControl.cs`
- `XSharp/Engine/Entities/NativeCameraBoundsControl.cs`
- `XSharp/Engine/Entities/Enemies/Bosses/Boss.cs`
- `XSharpShared/Engine/Parity/X2SceneMemory.cs`
- `tools/parity/test_x2_crab_rematch.py`
- `tools/parity/test_x2_ostrich_rematch.py`
- `tools/parity/test_x2_bank08_ostrich_runner.py`
- `tools/parity/native_ostrich_battle.py`
- `tools/parity/test_x2_bank08_ostrich_opening.py`

## Open questions

- Stage 7 test, with the ready event 99 fixture described at $08:E887. Visits 380, 382, …, 442 add HP 1..32. At t442 +$27=$A0 before the $00:D25A HUD pass, then $20. Visit 443 only decrements. Expiry at t444 releases the player. The active player pass consumes $0A7B=$80 before the first Run action at t445. A directed fill from 31 without submitting the HUD retains $A0 and still releases after two further visits. A synthetic 33 advances to $A2 and a zero timer wraps to 255. Neither is observed on the opening. OverdriveOstrichControl uses Health < 32, so the synthetic 33 discriminates the guards.
- For the pad route use test_x2_ostrich_rematch.py and the stage-select harness in test_x2_crab_rematch.py. Supply eight $DC00 weapon words, variant 3, player capacity 16 and the completed-map selection. Use zero-based gameplay visits at $D2=4 and restart t after each transfer. At CP0 rest to 39, hold Right from 40 and add B from 45 except t mod 28 = 16. Pad 1 snaps at 344 and sends at 394. At CP1 rest to 39, hold Right from 40 and add B on 40..69, 72..98, 135..157 and 160..182 inclusive. Release all at CP8. No room selector, mask, clock, camera, boss or coordinate is injected along this path after selection. Waits, presentation queues and Cx4 outputs have explicit boundaries. The probe observes the cartridge request without persisting it.
- CP1 markers $29:FDA8 and $29:FDAF admit the high and low pads at t63. Separate runs of that visit show that $1FD9 bit $40 suppresses selector 8 and $20 suppresses 7. At t207 the occupied high pad checks $40 again. Either that mask or $0A60=1 prevents snapping. On the unmodified route the player snaps to (680,762), reaches the floor on 209, enters step 6 on 233 and writes selector 8 on 257. Scan four of nine admits ID $35 from $29:FDE5 at (1576,1932). CP8 starts with $09CC=141, player (1584,1792) and camera (1536,1792).
- Neutral CP8 reaches the room lock at t32. On t33 the primary allocates role 4 and it runs in the same pass. Role 2 enters on 122, signals on 205 and the primary reads at 206. The 32 gains are 418..480 even, release is 482. In that pass $08:9428 precedes $08:E91A, $08:DD02, $00:E166 and $00:D25A. Player mode is still $1E with $0A7B=$80. The next pass consumes it before $08:EB15. Requested (0,3840,1816,1816), effective (1534,1538,1810,1810) and camera (1536,1808) are three different quantities on 482. The camera reaches Y=1816 on 486. XSharp reads requested and effective tuples separately. Check whether OnStartBattle supplies these targets in the running scene.
- The HUD submission starts on the handoff itself at t173 in stage 7 and t206 at CP8. $00:D708 runs with empty HP and the $6626..29 header changes from (16,64,0,4) to (24,96,0,6). The final $6041/$6045/$6046 writes in stage 7 are (80,64,130) for zero HP, (80,78,128) for one and (80,64,128) at 32. OverdriveOstrich.OnThink first enables the managed gauge on Fill, t379 in its order and 378 in the slot-aligned control. In those orders the first gain, final gain and release are 381/443/445 and 380/442/444. The .NET 9 test compiles the actual controllers and the OnThink visibility branch with a boolean stand-in for HealthHUD. Check real gauge pixels and player unlock timing with a live camera before claiming visual or full scene parity.
