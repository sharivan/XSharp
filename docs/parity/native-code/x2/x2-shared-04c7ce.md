# X2 — Flame Stag in checkpoint five, the two captures and the rebound

Entry `$04:C7CE` at file offset `$0247CE` in the unheadered image. X2 USA, DBR=$06, binary arithmetic and M8/X8 at dispatch. D selects the type 3 ID $38 body or its indicated companion. Follow action $0C through substeps $08..14 using the dispatch words bound in x2-shared-04c722. Substeps $06 and $0E and the shared lift, attachment and damage writers are in x2-service-08dc3c. A normal player update before the boss changes which contacts occur. The first capture ends while the boss is above the player. Falling into its path sets up a separate attachment, then a qualifying floor sample releases the player before the body lands.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 3 ID $38 role 0 | +$02 | 1 | Combat action. $0C is the grab sequence and zero requests a new decision. | `04:C91A` |
| Type 3 ID $38 role 0 | +$03 | 1 | Even offsets $08..14 cover hold, rise, apex, slam, landing, rebound and fall. | `04:C7D4`, `04:C826`, `04:C83E`, `04:C8DC`, `04:C905`, `04:C91C` |
| Type 3 ID $38 role 0 | +$08 | 2 | Integer Y after terrain resolution. | `04:C80E` |
| Type 3 ID $38 role 0 | +$0F | 1 | Script markers. A negative byte releases both pose waits. | `04:C838`, `04:C8B7` |
| Type 3 ID $38 role 0 | +$10 | 2 | Word BIT uses bit 14, the facing flag in +$11. | `04:C7E6`, `04:C8C9` |
| Type 3 ID $38 role 0 | +$1A | 2 | Signed horizontal velocity in 1/256 pixel units. Carry and rebound have opposite signs. | `04:C7ED`, `04:C8D0` |
| Type 3 ID $38 role 0 | +$1C | 2 | Signed upward velocity. Subtract it from the fixed-point vertical coordinate. | `04:C7E1`, `04:C81C`, `04:C8C4`, `04:C8F3`, `04:C8F9`, `04:C8FB` |
| Type 3 ID $38 role 0 | +$1E | 1 | Unsigned downward acceleration for the next gravity step. | `04:C822`, `04:C8BD` |
| Type 3 ID $38 role 0 | +$20 | 2 | Contact and terrain descriptor base under DBR=$06. | `04:C7F2` |
| Type 3 ID $38 role 0 | +$2B | 1 | Side bits zero and one. Floor is bit two. | `04:C8EB`, `04:C914` |
| Type 3 ID $38 role 0 | +$34 | 1 | Hold counter starts at 15. A normal launch leaves $FF. | `04:C7CE` |
| Low WRAM | $1E78 | 2 | Upper room limit. Test the word sign of body Y minus 24 minus this value. | `04:C814` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:C7F0` | `62 D0` | `06` | `06:D062` | `04:C7EF` | Immediate descriptor pointer. The terrain descriptor follows at +5. |
| `04:C7D9` | `90 C6 08` | encoded | `08:C690` | `04:C7D8` | Select the rise script. |
| `04:C7F9` | `1E 85 00` | encoded | `00:851E` | `04:C7F8` | Request command $75. |
| `04:C7FD` | `39 CB` | `04` | `04:CB39` | `04:C7FC` | Run the seven-pixel player lift even on the launch visit. |
| `04:C800` | `73 C6 08` | encoded | `08:C673` | `04:C7FF` | Advance the active script. |
| `04:C805` | `AF D9 00` | encoded | `00:D9AF` | `04:C804` | Apply both signed fixed-point velocities. |
| `04:C809` | `5E CD 08` | encoded | `08:CD5E` | `04:C808` | Correct position with the terrain descriptor first. |
| `04:C82B` | `90 C6 08` | encoded | `08:C690` | `04:C82A` | Select the apex script. |
| `04:C831` | `39 CB` | `04` | `04:CB39` | `04:C830` | Run the player lift after the body change. |
| `04:C834` | `73 C6 08` | encoded | `08:C673` | `04:C833` | Advance once. |
| `04:C841` | `39 CB` | `04` | `04:CB39` | `04:C840` | Lift or release the player before advancing. |
| `04:C844` | `73 C6 08` | encoded | `08:C673` | `04:C843` | Process the current script. |
| `04:C8D7` | `90 C6 08` | encoded | `08:C690` | `04:C8D6` | Select the rebound pose. |
| `04:C8DF` | `73 C6 08` | encoded | `08:C673` | `04:C8DE` | Advance in either case. |
| `04:C8E4` | `8D D9 00` | encoded | `00:D98D` | `04:C8E3` | Apply gravity and motion. |
| `04:C8E8` | `5E CD 08` | encoded | `08:CD5E` | `04:C8E7` | Correct position and update flags. |
| `04:C900` | `90 C6 08` | encoded | `08:C690` | `04:C8FF` | Select the falling script. |
| `04:C908` | `73 C6 08` | encoded | `08:C673` | `04:C907` | Advance after the decision. |
| `04:C90D` | `8D D9 00` | encoded | `00:D98D` | `04:C90C` | Integrate with acceleration 64/256. |
| `04:C911` | `5E CD 08` | encoded | `08:CD5E` | `04:C910` | Recompute the terrain flags. |
| `04:C91F` | `73 C6 08` | encoded | `08:C673` | `04:C91E` | Advance on the floor visit too. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:C7CE

Spend the signed hold, then choose the carry direction.

```asm
; Source    M   X   Instruction       Interpretation
04:C7CE   8   8   DEC $34           ; Test the decremented byte, including its sign.
04:C7D0   8   8   BPL $04:C7FC      ; A nonnegative result still runs the lift helper.
04:C7D2   8   8   LDA #$0A
04:C7D4   8   8   STA $03           ; Select the upward carry for the next visit.
04:C7D6   8   8   LDA #$0F
04:C7D8   8   8   JSL $08C690       ; Select the rise script.
04:C7DC   8   8   REP #$20          ; Widen A for speed and descriptor writes.
04:C7DE  16   8   LDA #$0C80
04:C7E1  16   8   STA $1C           ; Upward 12.5 pixels per visit.
04:C7E3  16   8   LDA #$FF70        ; Bias left by 144/256.
04:C7E6  16   8   BIT $10           ; BIT word maps bit six of +$11 to V.
04:C7E8  16   8   BVC $04:C7ED      ; V clear retains the left bias.
04:C7EA  16   8   LDA #$0090        ; Rightward bias with the same magnitude.
04:C7ED  16   8   STA $1A           ; Set horizontal speed.
04:C7EF  16   8   LDA #$D062
04:C7F2  16   8   STA $20           ; Select the wide carry contact descriptor at DBR:$D062.
04:C7F4  16   8   SEP #$20
04:C7F6   8   8   LDA #$75
04:C7F8   8   8   JSL $00851E       ; Request command $75.
04:C7FC   8   8   JSR $CB39         ; Run the seven-pixel player lift even on the launch visit.
04:C7FF   8   8   JSL $08C673       ; Advance the active script.
04:C803   8   8   RTS
```

### 04:C804

Integrate without acceleration and compare the corrected body to the room limit.

```asm
; Source    M   X   Instruction       Interpretation
04:C804   8   8   JSL $00D9AF       ; Apply both signed fixed-point velocities.
04:C808   8   8   JSL $08CD5E       ; Correct position with the terrain descriptor first.
04:C80C   8   8   REP #$20
04:C80E  16   8   LDA $08           ; Read corrected integer body Y.
04:C810  16   8   SEC
04:C811  16   8   SBC #$0018        ; Test 24 pixels above the center.
04:C814  16   8   CMP $1E78         ; Compare against camera top limit.
04:C817  16   8   BPL $04:C82E      ; A clear N, including equality, keeps the rise.
04:C819  16   8   LDA #$FC00
04:C81C  16   8   STA $1C           ; Reverse to four pixels per visit downward.
04:C81E  16   8   SEP #$20
04:C820   8   8   LDA #$68
04:C822   8   8   STA $1E           ; Install downward acceleration 104/256.
04:C824   8   8   LDA #$0C
04:C826   8   8   STA $03           ; The next visit holds the apex.
04:C828   8   8   LDA #$11
04:C82A   8   8   JSL $08C690       ; Select the apex script.
04:C82E   8   8   SEP #$20          ; Both paths restore M8.
04:C830   8   8   JSR $CB39         ; Run the player lift after the body change.
04:C833   8   8   JSL $08C673       ; Advance once.
04:C837   8   8   RTS
```

### 04:C838

Hold the body until the apex animation ends.

```asm
; Source    M   X   Instruction       Interpretation
04:C838   8   8   BIT $0F           ; Import the marker through N.
04:C83A   8   8   BPL $04:C840      ; A nonnegative marker leaves the substate unchanged.
04:C83C   8   8   LDA #$0E
04:C83E   8   8   STA $03           ; Activate the previously reviewed slam next visit.
04:C840   8   8   JSR $CB39         ; Lift or release the player before advancing.
04:C843   8   8   JSL $08C673       ; Process the current script.
04:C847   8   8   RTS
```

### 04:C8B7

At the end of the floor pose start the reverse bounce.

```asm
; Source    M   X   Instruction       Interpretation
04:C8B7   8   8   BIT $0F
04:C8B9   8   8   BPL $04:C8DE      ; Negative bit seven is required to leave this pose.
04:C8BB   8   8   LDA #$40
04:C8BD   8   8   STA $1E           ; Acceleration becomes 64/256.
04:C8BF   8   8   REP #$20
04:C8C1  16   8   LDA #$0300
04:C8C4  16   8   STA $1C           ; Launch upward at three pixels per visit.
04:C8C6  16   8   LDA #$0200        ; Positive horizontal speed when facing left.
04:C8C9  16   8   BIT $10           ; Word BIT imports the right-facing flag into V.
04:C8CB  16   8   BVC $04:C8D0
04:C8CD  16   8   LDA #$FE00        ; Reverse to minus two pixels per visit when facing right.
04:C8D0  16   8   STA $1A           ; Commit horizontal speed.
04:C8D2  16   8   SEP #$20
04:C8D4   8   8   LDA #$16
04:C8D6   8   8   JSL $08C690       ; Select the rebound pose.
04:C8DA   8   8   LDA #$12
04:C8DC   8   8   STA $03           ; The next step handles movement.
04:C8DE   8   8   JSL $08C673       ; Advance in either case.
04:C8E2   8   8   RTS
```

### 04:C8E3

Stop ascending on either side contact or the first negative upward speed.

```asm
; Source    M   X   Instruction       Interpretation
04:C8E3   8   8   JSL $00D98D       ; Apply gravity and motion.
04:C8E7   8   8   JSL $08CD5E       ; Correct position and update flags.
04:C8EB   8   8   LDA $2B
04:C8ED   8   8   AND #$03          ; Retain only the two side bits.
04:C8EF   8   8   BNE $04:C8F9      ; A wall has priority over the velocity check.
04:C8F1   8   8   REP #$20
04:C8F3  16   8   LDA $1C           ; Test the signed upward word.
04:C8F5  16   8   SEP #$20          ; Restore M8 without altering N.
04:C8F7   8   8   BPL $04:C907      ; Zero still stays in the rebound.
04:C8F9   8   8   STZ $1C           ; Clear both velocity bytes.
04:C8FB   8   8   STZ $1D
04:C8FD   8   8   LDA #$10
04:C8FF   8   8   JSL $08C690       ; Select the falling script.
04:C903   8   8   LDA #$14
04:C905   8   8   STA $03           ; Set offset $14.
04:C907   8   8   JSL $08C673       ; Advance after the decision.
04:C90B   8   8   RTS
```

### 04:C90C

Drop until the floor makes a fresh action possible.

```asm
; Source    M   X   Instruction       Interpretation
04:C90C   8   8   JSL $00D98D       ; Integrate with acceleration 64/256.
04:C910   8   8   JSL $08CD5E       ; Recompute the terrain flags.
04:C914   8   8   LDA $2B
04:C916   8   8   AND #$04
04:C918   8   8   BEQ $04:C91E      ; Retain this offset while floor bit two is absent.
04:C91A   8   8   STZ $02           ; Set the decision action.
04:C91C   8   8   STZ $03           ; Reset its substate without clearing the speed here.
04:C91E   8   8   JSL $08C673       ; Advance on the floor visit too.
04:C922   8   8   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-service-08dc3c.md`
- `docs/parity/native-code/x2/x2-player-states.md`
- `docs/parity/native-code/x2/x2-service-08c690.md`
- `docs/parity/native-code/x2/x2-life-cycle.md`
- `docs/parity/native-code/x2/x2-pool-f653-0e.md`
- `docs/parity/native-code/x2/x2-flame-stag.md`
- `docs/parity/native-code/x2/x2-shared-04c722.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-12.md`
- `docs/bosses/review/flame-stag/Contact.md`
- `docs/bosses/review/flame-stag/Terrain.md`
- `XSharp.Bosses.X2/Controllers/FlameStagControl.cs`
- `XSharp.Bosses.X2/FlameStag.cs`
- `XSharp.Tests/X2FlameStagTerrainTests.cs`
- `XSharp.Tests/X2FlameStagControlTests.cs`
- `XSharp/Engine/Entities/Player.cs`
- `XSharp/Engine/Entities/PlayerCaptureDamage.cs`
- `XSharp.Tests/CapturedPlayerDamageTests.cs`
- `tools/parity/test_x2_bank04_stag_carry.py`

## Open questions

- Use carry_samples(image). Start at the stage 12 hub with full HP, eight weapon words $DC00, variant three, default controls and CP1. The foreground, masks, queues, presentation hooks and camera task slices follow test_x2_crab_rematch.py. The fixture uses an explicit hub start. Keep neutral on hub visits 0..39, Left with B on 40..69, Left alone on 70..148. Type 0 $1548 captures (440,922) on t98 and sends selector five on t148. Leave controls neutral through the encounter. The pad, destination and gameplay use the ROM paths. The camera record at $06:AC63 supplies (1280,1024) and a player at (1328,1024). The type 3 marker #23 is at (1408,1176).
- The first decision follows the forced wall jump. From the first $D2=4 pass in the new room count t0..538 inclusive. The body ends at (1392,1447), the player at (1318,1455), HP14. Set $09D6=8 just before the next decision to exercise the powered grab. This is the sole post-hub input other than buttons on the baseline. The test executes the RNG, wall checks, collision, requests and movement. A movie reaching the same draw and geometry remains unverified.
- Reset the local visit index to n=-1 on that decision. Offset two starts at n0. The rush begins n39. Accepted contact on n52 costs two HP and is consumed on n53. The intermediate swing marker requests capture on n60. The hold lasts through n75 with zero at the end. n76 launches. The signed countdown check follows DEC so zero has to wrap. The player moves up seven pixels on n61..109, from 1448 to 1105, for exactly 49 stores. The common helper consumes its zero by requesting release on n110. n111 accepts fall. The capture and release visit numbers refer to writes and final states separately.
- The comparison uses $1E78, which is 1024 on this checkpoint path. The body reaches Y=1047 at n108, below the numerical threshold 1048. A controlled Y=top+24 stays on the rise. RematchSlamReleasesThePlayerBeforeTheBodyLands uses 1264 as a supplied top and forces accepted contact during Apex. On the pad path Slam begins n119 with no attached player. The n130 overlap while falling enables attachment on n131. $08:DBAC requests capture again. The first lower probe is n132. The release and first shake occur n157 at (1322,1435). The body lands and requests the second shake n158 at Y=1447.
- At n157 $0A7B receives $88 followed by $8E. The player still has action $16 and phase 1, HP7. The next player scan enters $0E, phase two, and initializes horizontal $FF76 and upward $0200. Armor mask four changes HP12 to eight and upward to $0100. The controls vary HP and armor only after n156. A lethal HP5 without armor or HP4 with it causes a third write $8C. The next stage pass uses state six and enters player action $0C. See x2-shared-08a726 for request acceptance and the per-visit player measurements.
- The rebound starts n170. Zero upward speed on n182 still keeps the bounce. The negative result on n183 clears the speed and enters drop. The floor on n193 schedules the next decision without clearing the final speed. FlameStagControl uses matching hold, rise and reversal tests for ordinary velocities. FlameStag.ApplyCapture calls DamageCaptured followed by ReleaseCaptureIntoFall on the slam. That API selects a stationary fall for a living player. Compare the next hurt dispatch and the two velocity words before claiming player parity.
