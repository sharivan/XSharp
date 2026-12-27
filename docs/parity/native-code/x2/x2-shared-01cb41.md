# X2 — Overdrive Rocket activation, boarding, flight and current-contact carry

Entry `$01:CB41` at file offset `$00CB41` in the unheadered image. X2 stage $07 has one type 3 ID $3E placement at $29:F083, variant zero, (7424,5040). The $00:FC0A word selects $00:FD90 and $01:CA9A. Action entry after the second contact pass is $01:CB41. The first descriptor $06:D4F5 can latch boarding in +$34. Both passes contribute to current top contact +$2C bit zero, which permits post-action rider displacement. Mode and action use raw even offsets. D selects the actor, DBR=$06. Normal entries and exits are A8/X8 with A16 for coordinates and velocity. $01:CC30, covered with the white transition, follows flight.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$01 | 1 | Major mode zero, two or four. | `01:CA9A`, `01:CB0B` |
| Actor D | +$02 | 1 | Even action displacement, with separate tables in preparation and flight. | `01:CAA5`, `01:CABD`, `01:CB0D`, `01:CB41`, `01:CB72`, `01:CBB3`, `01:CBEB`, `01:CC19` |
| Actor D | +$05 | 2 | Integer X set to 7808. Facing uses corrected player X relative to this origin. | `01:CAD2`, `01:CB91` |
| Actor D | +$08 | 2 | Integer Y set to 4992. Enter the transition below 2688. | `01:CAD7`, `01:CC0E` |
| Actor D | +$1C | 2 | Signed upward speed, with cap $0900 and floor $0400 applied after movement. | `01:CBC3`, `01:CBE3`, `01:CBE7`, `01:CC08`, `01:CC0C` |
| Actor D | +$1E | 2 | Acceleration magnitude 16 in signed 8.8 units. | `01:CBC8`, `01:CBDA`, `01:CBFF` |
| Actor D | +$27 | 1 | Health reset on a negative receiver result. | `01:CAED`, `01:CB46`, `01:CB4E` |
| Actor D | +$2C | 1 | Current top contact from either pass permits integer rider displacement. | `01:CAF1`, `01:CB50`, `01:CB55` |
| Actor D | +$33 | 1 | Countdown reused for preparation and ignition. | `01:CAF9`, `01:CB05`, `01:CB84`, `01:CBAD`, `01:CBCD` |
| Actor D | +$34 | 1 | Saved first-pass top contact for boarding. | `01:CAF3`, `01:CB6C` |
| Actor D | +$35 | 1 | Bit six suppresses the final scene publishing call. | `01:CAF5`, `01:CB59`, `01:CB5B` |
| WRAM | $00BF | 2 | Background vertical delta accumulated modulo 65536. | `01:CD39`, `01:CD3F` |
| WRAM | $09CC | 1 | Low five logic tick bits gate the shake request. | `01:CBEF`, `01:CC1D` |
| WRAM | $0A41 | 1 | Facing command zero or $40 from the corrected player coordinate. | `01:CB97` |
| WRAM | $1E6E | 2 | Left camera bound set after player X exceeds 7680. | `01:CBA7` |
| WRAM | $0A7B | 1 | Pending player action $C0, accepted as $40 on the subsequent eligible player dispatch. | `08:DD45` |
| WRAM | $0A7D | 1 | Bit seven enables saved-step restoration. Rocket launch clears it while preserving bits zero through six. | `08:DD4A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FC0A` | `90 FD` | `00` | `00:FD90` | `00:D225` | Table word for ID $3E at twice the ID from $FB8E. |
| `00:FD91` | `9A CA 01` | encoded | `01:CA9A` | `00:FD90` | Fixed long address for both the low-bank and high-bank bridge. |
| `01:CA9F` | `A5 CA` | `01` | `01:CAA5` | `01:CA9C` | Wait or prepare. |
| `01:CAA1` | `15 CB` | `01` | `01:CB15` | `01:CA9C` | Run both contacts and the active action. |
| `01:CAA3` | `0C CD` | `01` | `01:CD0C` | `01:CA9C` | Final cleanup. |
| `01:CAAA` | `AE CA` | `01` | `01:CAAE` | `01:CAA7` | Activation threshold. |
| `01:CAAC` | `01 CB` | `01` | `01:CB01` | `01:CAA7` | Preparation timer. |
| `01:CB62` | `6C CB` | `01` | `01:CB6C` | `01:CB43` | Wait for boarding. |
| `01:CB64` | `AD CB` | `01` | `01:CBAD` | `01:CB43` | Count down. |
| `01:CB66` | `DA CB` | `01` | `01:CBDA` | `01:CB43` | Accelerate. |
| `01:CB68` | `FF CB` | `01` | `01:CBFF` | `01:CB43` | Brake. |
| `01:CB6A` | `30 CC` | `01` | `01:CC30` | `01:CB43` | Whiten, transfer, wait and clear. |
| `01:CB02` | `6D E2 00` | encoded | `00:E26D` | `01:CB01` | When $1F3A is clear, mirror the scene pair and store D to $1F42. |
| `01:CB3E` | `51 D6 08` | encoded | `08:D651` | `01:CB3D` | Finish the nose-side update using $06:D4F1. Earlier calls are in the wall-contact note. |
| `01:CB47` | `9A D7 08` | encoded | `08:D79A` | `01:CB46` | Poll player weapons after motion using the current descriptor. |
| `01:CB56` | `2E CD 08` | encoded | `08:CD2E` | `01:CB55` | Add integer position deltas from +$22 and +$24 to the player. |
| `01:CB5E` | `6D E2 00` | encoded | `00:E26D` | `01:CB5D` | Tail-call the scene publisher that can store D in $1F42. |
| `01:CB7F` | `DD DC 08` | encoded | `08:DCDD` | `01:CB7E` | Request player control. The active unblocked probe stores $9E at $0A7B. |
| `01:CB87` | `A9 DF 08` | encoded | `08:DFA9` | `01:CB86` | Request 120 ticks of shake with X=3 and Y=1 in the helper. |
| `01:CBB8` | `1E 85 00` | encoded | `00:851E` | `01:CBB7` | Queue positional command $79. |
| `01:CBBC` | `43 DD 08` | encoded | `08:DD43` | `01:CBBB` | Write the $C0 player command and clear bit seven at $0A7D. |
| `01:CBD6` | `1E 85 00` | encoded | `00:851E` | `01:CBD5` | Queue positional command $78. |
| `01:CBDB` | `57 D9 00` | encoded | `00:D957` | `01:CBDA` | Add +$1E to upward velocity, then integrate both signed components. |
| `01:CBF9` | `A9 DF 08` | encoded | `08:DFA9` | `01:CBF8` | Request 32 ticks of shake. |
| `01:CBFD` | `37 CD` | `01` | `01:CD37` | `01:CBFC` | Tail-call the background scroll decrement. |
| `01:CC00` | `19 D9 00` | encoded | `00:D919` | `01:CBFF` | Subtract the acceleration word before integration. |
| `01:CC27` | `A9 DF 08` | encoded | `08:DFA9` | `01:CC26` | Request 32 ticks of shake. |
| `01:CC2B` | `37 CD` | `01` | `01:CD37` | `01:CC2A` | Subtract eight from the background offset. |
| `01:CC2E` | `10 CD` | `01` | `01:CD10` | `01:CC2D` | Tail-call the effect gate even on the visit that selects action eight. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D225

PBR-relative directory at the end of the slot pass.

```asm
; Source    M   X   Instruction       Interpretation
00:D225   8   8   JMP ($FB8E,X)     ; Use the doubled ID in byte X. Offset $7C picks the Overdrive Rocket entry through $FB8E.
```

### 00:FD90

Program-bank bridge, M8/X8, DBR=$06 and D at the dispatched slot.

```asm
; Source    M   X   Instruction       Interpretation
00:FD90   8   8   JSL $01CA9A       ; Call the bank-one Overdrive Rocket action dispatcher without changing D.
00:FD94   8   8   RTS               ; The long return has restored the original program bank. Return near to the slot walker. The two bridge instructions do not restore caller flags.
```

### 01:CA9A

Reuse the existing wall-contact mode dispatch.

```asm
; Source    M   X   Instruction       Interpretation
01:CA9A   8   8   LDX $01
01:CA9C   8   8   JMP ($CA9F,X)     ; Program bank $01 supplies three handler words indexed by +$01.
```

### 01:CAA5

Mode zero has a separate two-word action table.

```asm
; Source    M   X   Instruction       Interpretation
01:CAA5   8   8   LDX $02
01:CAA7   8   8   JMP ($CAAA,X)     ; Offset zero waits for player X. Offset two spends the preparation timer.
```

### 01:CAAE

Activate at player X 7424 or beyond.

```asm
; Source    M   X   Instruction       Interpretation
01:CAAE   8   8   REP #$20
01:CAB0  16   8   LDA $09DD
01:CAB3  16   8   CMP #$1D00        ; Unsigned word threshold $1D00.
01:CAB6  16   8   SEP #$20
01:CAB8   8   8   BCS $01:CABB      ; C set includes equality. An earlier player position leaves the slot waiting.
01:CABA   8   8   RTL
```

### 01:CABB

Move the rocket into place and seed the 33-visit preparation delay.

```asm
; Source    M   X   Instruction       Interpretation
01:CABB   8   8   LDA #$02
01:CABD   8   8   STA $02           ; Next visit uses the second preparation word.
01:CABF   8   8   LDA #$0A
01:CAC1   8   8   STA $1E99         ; Write $0A to both scene control bytes.
01:CAC4   8   8   STA $1EAA
01:CAC7   8   8   REP #$20
01:CAC9  16   8   LDA #$1E00
01:CACC  16   8   STA $1E70         ; Maximum X becomes 7680.
01:CACF  16   8   LDA #$1E80
01:CAD2  16   8   STA $05           ; Set integer origin to (7808,4992).
01:CAD4  16   8   LDA #$1380
01:CAD7  16   8   STA $08
01:CAD9  16   8   LDA #$0580
01:CADC  16   8   STA $12           ; Install two words, $0580 and $01F0.
01:CADE  16   8   LDA #$01F0
01:CAE1  16   8   STA $14
01:CAE3  16   8   SEP #$20
01:CAE5   8   8   LDA #$03
01:CAE7   8   8   STA $28           ; Set damage row three and initial contact eligibility.
01:CAE9   8   8   STA $0E
01:CAEB   8   8   LDA #$7F
01:CAED   8   8   STA $27           ; Use $7F HP. Clear immunity, current contact, latch and transfer flag.
01:CAEF   8   8   STZ $30
01:CAF1   8   8   STZ $2C
01:CAF3   8   8   STZ $34
01:CAF5   8   8   STZ $35
01:CAF7   8   8   LDA #$21
01:CAF9   8   8   STA $33           ; Prepare for 33 admitted visits.
01:CAFB   8   8   LDA #$02
01:CAFD   8   8   TRB $00C1         ; Clear scene bit one until preparation completes.
01:CB00   8   8   RTL
```

### 01:CB01

Keep publishing the slot while the timer runs.

```asm
; Source    M   X   Instruction       Interpretation
01:CB01   8   8   JSL $00E26D       ; When $1F3A is clear, mirror the scene pair and store D to $1F42.
01:CB05   8   8   DEC $33
01:CB07   8   8   BNE $01:CB14      ; A nonzero predecrement result keeps mode zero.
01:CB09   8   8   LDA #$02
01:CB0B   8   8   STA $01           ; On zero, select mode two, reset action and set scene bit one.
01:CB0D   8   8   STZ $02
01:CB0F   8   8   LDA #$02
01:CB11   8   8   TSB $00C1
01:CB14   8   8   RTL
```

### 01:CB3D

Finish the second pass and dispatch the action before weapon and carry checks.

```asm
; Source    M   X   Instruction       Interpretation
01:CB3D   8   8   JSL $08D651       ; Finish the nose-side update using $06:D4F1. Earlier calls are in the wall-contact note.
01:CB41   8   8   LDX $02
01:CB43   8   8   JSR ($CB62,X)     ; Call through the five-word action directory at $01:CB62.
01:CB46   8   8   JSL $08D79A       ; Poll player weapons after motion using the current descriptor.
01:CB4A   8   8   BPL $01:CB50      ; Branch on the returned N flag. The stored HP marker can differ.
01:CB4C   8   8   LDA #$7F
01:CB4E   8   8   STA $27           ; A negative result restores $7F.
01:CB50   8   8   LDA $2C
01:CB52   8   8   LSR A             ; Shift current contact bit zero into carry.
01:CB53   8   8   BCC $01:CB59      ; C clear suppresses rider displacement even if +$34 remains set.
01:CB55   8   8   JSL $08CD2E       ; Add integer position deltas from +$22 and +$24 to the player.
01:CB59   8   8   BIT $35           ; BIT copies +$35 bit six into V.
01:CB5B   8   8   BVS $01:CB61      ; V set skips the publication service after transfer.
```

### 01:CB5D

Publish while still attached to the launch scene.

```asm
; Source    M   X   Instruction       Interpretation
01:CB5D   8   8   JML $00E26D       ; Tail-call the scene publisher that can store D in $1F42.
```

### 01:CB61

Transferred actors return directly.

```asm
; Source    M   X   Instruction       Interpretation
01:CB61   8   8   RTL               ; Resume the long caller without another scene publication.
```

### 01:CB6C

The first top contact starts boarding.

```asm
; Source    M   X   Instruction       Interpretation
01:CB6C   8   8   LDA $34
01:CB6E   8   8   BEQ $01:CB9D      ; Zero bypasses countdown setup, but still allows the left limit update.
01:CB70   8   8   LDA #$02
01:CB72   8   8   STA $02           ; Action two counts down on the next visit.
01:CB74   8   8   LDA #$30
01:CB76   8   8   STA $0A7A         ; Post $30 to the player command parameter.
01:CB79   8   8   LDA #$04
01:CB7B   8   8   TSB $00C1         ; Raise scene bit two.
01:CB7E   8   8   JSL $08DCDD       ; Request player control. The active unblocked probe stores $9E at $0A7B.
01:CB82   8   8   LDA #$78
01:CB84   8   8   STA $33           ; Seed the 120-visit countdown.
01:CB86   8   8   JSL $08DFA9       ; Request 120 ticks of shake with X=3 and Y=1 in the helper.
01:CB8A   8   8   REP #$20
01:CB8C  16   8   LDX #$00
01:CB8E  16   8   LDA $09DD
01:CB91  16   8   CMP $05           ; Compare corrected player X to integer rocket X.
01:CB93  16   8   BCS $01:CB97      ; C set keeps zero. Only the player to the left receives $40.
01:CB95  16   8   LDX #$40
01:CB97  16   8   STX $0A41
01:CB9A  16   8   STZ $1E78         ; Open the upper Y bound.
```

### 01:CB9D

Clamp the left bound only after passing the launch threshold.

```asm
; Source    M   X   Instruction       Interpretation
01:CB9D   8   8   REP #$20          ; The no-contact branch arrives with A8. Boarding can arrive with A16. Both are normalized here.
01:CB9F  16   8   LDA #$1E00
01:CBA2  16   8   CMP $09DD         ; Compare 7680 against player X in that order.
01:CBA5  16   8   BCS $01:CBAA      ; C set includes equality and skips the write.
01:CBA7  16   8   STA $1E6E         ; Set left bound to 7680.
01:CBAA  16   8   SEP #$20
01:CBAC   8   8   RTS
```

### 01:CBAD

Countdown zero selects acceleration.

```asm
; Source    M   X   Instruction       Interpretation
01:CBAD   8   8   DEC $33
01:CBAF   8   8   BNE $01:CBCD      ; Nonzero remaining time reaches the warning check.
01:CBB1   8   8   LDA #$04
01:CBB3   8   8   STA $02           ; Select action four before issuing launch requests.
01:CBB5   8   8   LDA #$79
01:CBB7   8   8   JSL $00851E       ; Queue positional command $79.
01:CBBB   8   8   JSL $08DD43       ; Write the $C0 player command and clear bit seven at $0A7D.
01:CBBF   8   8   REP #$20
01:CBC1  16   8   STZ $1A           ; Clear both velocities.
01:CBC3  16   8   STZ $1C
01:CBC5  16   8   LDA #$0010
01:CBC8  16   8   STA $1E           ; Acceleration is 16 subpixels per visit.
01:CBCA  16   8   SEP #$20
01:CBCC   8   8   RTS
```

### 01:CBCD

Check the nonzero countdown for a warning boundary.

```asm
; Source    M   X   Instruction       Interpretation
01:CBCD   8   8   LDA $33
01:CBCF   8   8   AND #$0F
01:CBD1   8   8   BNE $01:CBD9      ; Only positive multiples of 16 reach the request.
01:CBD3   8   8   LDA #$78
01:CBD5   8   8   JSL $00851E       ; Queue positional command $78.
01:CBD9   8   8   RTS
```

### 01:CBDA

Integrate positive acceleration before capping the upward word.

```asm
; Source    M   X   Instruction       Interpretation
01:CBDA   8   8   JSL $00D957       ; Add +$1E to upward velocity, then integrate both signed components.
01:CBDE   8   8   REP #$20
01:CBE0  16   8   LDA #$0900
01:CBE3  16   8   CMP $1C           ; Compare $0900 to the new upward velocity.
01:CBE5  16   8   BCS $01:CBED      ; Equality remains in acceleration. The next visit integrates $0910 once.
01:CBE7  16   8   STA $1C           ; After overshoot, store $0900 for the next visit and select braking.
01:CBE9  16   8   LDX #$06
01:CBEB  16   8   STX $02
01:CBED  16   8   SEP #$20
01:CBEF   8   8   LDA $09CC
01:CBF2   8   8   AND #$1F
01:CBF4   8   8   BNE $01:CBFC      ; Skip shake except on ticks divisible by 32.
01:CBF6   8   8   LDA #$20
01:CBF8   8   8   JSL $08DFA9       ; Request 32 ticks of shake.
01:CBFC   8   8   JMP $CD37         ; Tail-call the background scroll decrement.
```

### 01:CBFF

Brake, test the new height, then request scroll and the masked producer.

```asm
; Source    M   X   Instruction       Interpretation
01:CBFF   8   8   JSL $00D919       ; Subtract the acceleration word before integration.
01:CC03   8   8   REP #$20
01:CC05  16   8   LDA #$0400
01:CC08  16   8   CMP $1C
01:CC0A  16   8   BCC $01:CC0E      ; C clear retains speeds greater than $0400.
01:CC0C  16   8   STA $1C           ; At and below $0400 store the floor for the next visit. A $03F0 integration can recur.
01:CC0E  16   8   LDA $08
01:CC10  16   8   CMP #$0A80
01:CC13  16   8   SEP #$20
01:CC15   8   8   BCS $01:CC1D      ; Keep braking while integer Y is at least 2688.
01:CC17   8   8   LDA #$08
01:CC19   8   8   STA $02           ; Select action eight and reset its substep.
01:CC1B   8   8   STZ $03
01:CC1D   8   8   LDA $09CC
01:CC20   8   8   AND #$1F
01:CC22   8   8   BNE $01:CC2A      ; As during acceleration, shake only every 32 logic ticks.
01:CC24   8   8   LDA #$20
01:CC26   8   8   JSL $08DFA9       ; Request 32 ticks of shake.
01:CC2A   8   8   JSR $CD37         ; Subtract eight from the background offset.
01:CC2D   8   8   JMP $CD10         ; Tail-call the effect gate even on the visit that selects action eight.
```

### 01:CD37

Scroll once per flight or transition visit.

```asm
; Source    M   X   Instruction       Interpretation
01:CD37   8   8   REP #$21          ; A16 and carry clear.
01:CD39  16   8   LDA $00BF
01:CD3C  16   8   ADC #$FFF8        ; Subtract eight modulo 65536.
01:CD3F  16   8   STA $00BF
01:CD42  16   8   SEP #$20          ; Return A8 to the selected action.
01:CD44   8   8   RTS
```

### 08:DD43

Player request at rocket launch via $01:CBBB.

```asm
; Source    M   X   Instruction       Interpretation
08:DD43   8   8   LDA #$C0          ; Byte A holds action $40 plus the pending-request bit.
08:DD45   8   8   STA $0A7B         ; Publish to player +$A3, irrespective of the current actor D.
08:DD48   8   8   LDA #$80          ; Mask only bit seven of +$A5. The immediate sets N and preserves carry and overflow.
08:DD4A   8   8   TRB $0A7D         ; Clear the saved-step restore flag. Z reflects whether that bit was already clear.
08:DD4D   8   8   RTL               ; Return with A low $80 and unchanged indexes. This helper leaves $0A08 untouched.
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
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-service-08b79a.md`
- `docs/parity/native-code/x2/x2-shared-08df21.md`
- `docs/parity/native-code/x2/x2-shared-08dd15.md`
- `tools/parity/test_x2_bank01_pickups.py`
- `tools/parity/test_x2_late_effects.py`

## Open questions

- The regression executes $00:D211 using D=$0D18. The player descriptor $06:E647 is an explicit test input with dy=−16 and half extents (8,8). At (7808,4892) the nose produces +$2C=1 but leaves +$34 clear. At (7784,4995) the pad sets both. Removing contact after the latch still launches after 120 visits, but the player stays at Y=4995 when the first ascending visit changes the rocket to 4991+240/256. With contact, the rider stays three integer pixels below the origin through 511 flight visits.
- OverdriveRocketControl.Advance matches timers, warnings at countdown visits 8,24,40,56,72,88,104 and the integration-before-clamp checkpoints in X2OverdriveRocketControlTests. The host OverdriveRocket.OnThink retains an attached flag and passes it as pad contact. Tests with supplied controller booleans do not establish loss of live attachment or dual-pass correction. In particular the synthetic X=7808 pad case moves the player to 7802 before facing is chosen. Compare after collision, including the player pose, prior position and wall flags.
- The damage control presents an ID $02 candidate using $06:B5EA at (7808,4932). One initial HP leads to a negative receiver result, restores $7F and leaves the platform active. At $7F HP the same shot leaves $F5, including its high marker bit, without the restore. These are isolated receiver inputs. Normal stage weapon availability, global frame scheduling, hardware presentation and any corresponding X1/X3 sequence remain unmeasured.
- The launch request at $08:DD43 (file $045D43) runs after $01:CBB7 but before velocity setup. At $00:CE73 the ordinary player pass precedes the enemy pass, so the player sees the request on the following visit. It replaces action $1E with $40 and starts at substep zero, independent of any stale step byte at $0A7E. See x2-player-states, x2-shared-08df21 and x2-service-08b79a for the player dispatcher, stock reset and two timers.
- rocket_player_samples admits only this actor, uses stage 7 foreground, camera limits $1E66=$1E68=7680 and $1E6C=4864, and sets the player to (7784,4995) with descriptor $E647 and 16 HP at boarding. Then 331 complete calls of $00:CE73 run with zero player input words, initially empty weapon slots and cleared display and command counts between calls. Visit 120 queues $C0. Visit 121 enters action $40 substep two with timer 10. Visit 131 installs substep four and timer 200. Visits 132 through 330 call $08:B79A without any shot edge, 199 calls. Visit 331 clears $1F45 and $1F4F and returns to action $1E.
- At $08:B7EA this controlled run admits 91 slots. The first four groups of three start at visits 132, 162, 192 and 222. From 252 to 330 the fixture admits one each visit. $00:CE8F clears $1F1E for each pass. The first shot reaches the weapon pass as ID zero and initializes at (7800,4987) on 132. Weapon retirement depends on camera and terrain, so the count is specific to this controlled setup. OverdriveRocketControl.Advance publishes Launch and the host sets static invincibility and input lock at boarding. OverdriveRocket.OnThink has no equivalent consumption of Launch for the two timers and automatic weapon requests. Confirm these in full gameplay with camera events, other actors and player controls.
- The bridge at $00:FD90 (file $007D90) and its $80 mirror both reach 01:CA9A. The two-pass test confirms the preceding slot snapshot, both return domains, unchanged D and restored stack depth. From D=$0D18, camera (7680,4864) and player (7784,4972), the first pair at +$22 and +$24 preserves the placement (7424,5040), while +$05 and +$08 become (7808,4992). Both pairs read (7808,4992) after the second visit. This checks which previous position a host collision update must compare with the current one. Neither bridge performs a collision test itself.
