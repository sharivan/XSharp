# Hell Crusher in Tunnel Rhino

## Evidence and scope

X3 USA, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`. Static review of the room controller, children and tables, with automated simulation in the exported stage. The Studio catalog records the ranges in `mmx3-hell-crusher.json`. Complete movie and rendering parity remain open.

## Entry and terrain

- Stage 07 event 101 (type 3, ID $30, variant 0, flags 4) is centered at (4224,1408). Door 97 at (4088,1447) precedes the splitter at (4096,1440), which requests set 10 on entry and 8 on exit.
- $3C:A026 waits for $1F18 = 10, saves the scroll limits, locks control and requests set 9. $3C:A064 waits on loading. Set 9 is an indirect dependency and must be exported even though the splitter itself requests 10. The package includes 9-0-0. The room uses (4096,1280) as its reference so the initial vertical follow offset cannot move the floor or wall.
- $3C:A0B4 counts six impacts ten updates apart. Each requests a 32-update horizontal shake ($04:D577) and groups of debris ($3C:A694). $3C:A73B reads $06:C4AA backwards at room X + 248. The Y offsets are 136, 152, 120, 168, 104 and 184. Patch indices 6,6,12,6,7,6 resolve to maps $2D,$2D,$195,$2D,$196,$2D.
- $3C:A100 advances from (384,144) by -576/256 until integer X falls below 144. The integer spawn writes retain both fractional bytes. Initial X fractions $00–BF take 107 movements. Fractions $C0–FF take 108. The arm resets to 11 while the cab holds its final entry image. The initial wait lasts 60 updates. The bounds requests at $3C:A1EF and $3C:A5C0 matter throughout the encounter. A one-time clamp allowed the right-hand trigger to move the camera to X 4098 during testing.

## Body, arm and tracks

- $3C:A780 checks the player's side first. To the right, retreat at 2.5 toward local X 208 and use the vertical drill. Otherwise choose vertical outside the half-open Y range [-54,54), side drill at X displacement [-96,0], or a leftward rush at 2.5 and a return at 1.
- $39:B353 dispatches projectile $2F. The horizontal drill starts at (-17,+11), extends at 2.5 to separation 88, holds 60 and retracts at 1. The vertical drill starts at (-19,-50), travels upward at 2.5 and signals the lift at ceiling contact. The body rises by 304/256 per update to local Y 80. The detached tracks wait 96, travel at 3, hold 120 and return at 3 toward local X 208 before alignment, lowering and retraction.
- $3C:A45D reads the previous marker of arm script 6. Counting the attack choice as visit 1, the arm shows image 15 on 19, requests the drill on 20 and switches to image 16 on 21. The horizontal return at 183 selects script 8. Its poses change on 183, 188, 194 and 200. Its final negative marker gives control back to the body on 202.
- $39:B43A checks the integer distance to the body before reading the launch-relative thresholds at $06:F381. Each successful request reserves one small effect $35. Place it at launch X minus the threshold plus five. With integer launch X, the requests occur on 22, 28, 34, 40 and 47. On refusal the normal 60-visit hold starts immediately. Refusing the first request moves the signal to 85 and idle to 104.
- $39:B4D5 integrates vertical motion and tests ceiling contact before checking Y strictly below the next word at $06:F375. The six thresholds are 99, 83, 67, 51, 35 and 19 relative to room Y. A failed request at $39:B511 skips the lift without starting a shake. First-request failure gives launch 34, reversal 36, fold 39 and idle 72. During return $39:B565 releases on equality, while horizontal $39:B4A4 requires a smaller distance. Both start with the next unused index.
- In the normal vertical cycle the lift consumes the ceiling signal at 63. Tracks wind up at 117, depart at 213, stop at 244, turn at 364, align at 416 and attach at 459. Descent begins on 460 and ends on 514. The projectile observes this on its own following pass, then returns. Only its second signal on 583 starts the fold. Idle resumes at 616. The two source sweeps are recorded in research revision `147d3446`, `test_x3_hell_crusher.py`.
- Terrain probes use the four-pixel lateral inset from the collision tables around $06:C487, $06:C49B and $06:F366. With zero inset the floor at Y 1472 was mistaken for a side wall. Arm and tracks have separate lifetimes linked to the body. The missing-ceiling guard and release on exhaustion of the host entity limit are engine safeguards.

### Rejected drill allocation

The USA launchers at $3C:A2FE (body) and $3C:A465 (arm) both call
$3C:A8E1. The selector is in Y. The pool occupies eight $40-byte
records from $1318 through $14D8. The allocator at $02:D8DE checks
the full activity word and returns A=1 on failure.

```asm
3C:A8E1  REP #$10       ; use a 16-bit record pointer
3C:A8E3  JSL $02D8DE    ; search the projectile bank
3C:A8E7  BNE $A937      ; skip record and link writes on failure
3C:A8E9  INC $0000,X    ; activate the reserved projectile
; ... successful initialization ...
3C:A937  SEP #$10       ; restore 8-bit index registers
3C:A939  RTS
```

With all eight records busy, the horizontal marker at visit 20 leaves
signal $7F:CD91 at 01. The vertical marker at 34 leaves 00. The next
images are $90 and $8A respectively. Freeing $14D8 on the request admits
the drill. Freeing it one visit later has no effect through visit 640
in the controlled trace. This differs from an admitted drill that later
runs out of link effects in the $1818 bank. That path can still signal
its owner. The tests cover both timings, both axes, the held poses and
continued vulnerability of the body.

With only $1318 free the top drill launches on 34. Signal 3 at $3C:A346
starts the raised arm on 117. The branch at $3C:A428 skips the follow
calls at $3C:A42C and $3C:A431, leaving the arm at room (141,81) while
the body clamps to (143.25,80.875). The side request on 136 uses the arm
plus (-15,11) from $06:C4C4. Freeing $14D8 on that visit produces a
drill at (126,92). On refusal the arm stays at (141,81) in pose 16
from 137 through 616, even as the tracks align and the body returns to
idle. See research revision 0a765fea, test_x3_drill_capacity.py. The
CPU regression uses two solid samples and checks the body and arm
separately, including a successful return control.

- $06:E379 selects assembly $B5, graphics $A9, contact 2, HP 32 and receiver $19. All 38 damage columns from $06:E855 were checked. $02:DF64 supplies the 96-count hit response. The delayed room defeat sequence at $3F:E1C9 is shared with Hotareeca.

## Platform contact

At $3C:A4D9 the track slot writes $80 to +2C and calls $04:BFAE with the old position and $06:C496 (center 0,0, radii 20,16). This is the same crush-suppressed resolver used by Tombort. Support moves the player up by at most two pixels. A vertical overlap depth of eight or more instead selects a side push of at most six pixels. The depth includes the touching pixel.

After the track state runs, $3C:A4E9 tests bit 0 of +2C. Only a rider receives the integer position difference via $04:C07F. An attached rush at -2.5 can therefore move the rider by -3 then -2 without changing the player's fractional position. A lateral or underside contact never carries X. The damaging ends at $06:C48C and $06:C4A0 are tested at the new position. The central support does not inflict contact damage. The [X3 weapon scan](../x3-weapon-scan.md) checks player then weapons at each end in descriptor order. The two weapon passes are independent. A simultaneous player hit and reflection on opposite ends still needs a movie comparison.

## Impact wait and camera timing

- $00:D9BB calls $00:DC59 for the projectile slots starting at $1318. $00:D9C8 then calls $00:DAA0 for ordinary enemies at $1518. When the vertical drill hits the ceiling, $39:B4ED requests 60 horizontal ticks through $04:D577. The body observes the request on that same update. The order matters even with the optional slot allocator off.
- $3C:A210 calls $3C:A884 after the ordinary no-hit path. The routine reads the duration at $1E89, including phases with zero visible displacement. It checks player action $12 (wall slide), sets the latch at +3C and requests the [player wait](../../../parity/x3-player-wait.md) via $04:D1CA. This check never writes the camera bounds. The vertical channel $1E8A alone cannot start or extend the wait.
- The next player update initializes the airborne wait with no displacement. The following update advances by 64/256 pixel vertically. Reaching the floor selects idle while the latch remains active. $3C:A88D releases it via $04:D1EF when the horizontal timer reaches zero. Defeat also requests release at $3C:A5D4. GodMode and NoClip bypass restraint under XSharp's protection rules.
- The camera pass $00:DA0D calls $00:DFC6 after the enemies. $00:E317 decrements $1E89 and advances the display phase. The 60-tick pulse starts with zero offset, alternates with +3 pixels, and ends at zero on tick 60. The logical left edge remains 4096. The body detects expiry on the next update, then the player consumes one neutral release update.

## Graphics and remaining validation

The [two controller-only recordings](../../../parity/cloud-reviews/tunnel-rhino/README.md#hell-crusher-assemblies) confirm group $B5 with graphics $A9 and palette $1D8. The runtime builds the torso, arm, drill heads, links and impact debris from the ordered parts. The arm uses OBJ3 and queue 2. The cab uses OBJ2 and queue 8. Their animation scripts can differ by one visit in a rush. Backing up keeps both still. The post-attack fold selects cab image 1 without lifting the arm.

The links at $12:DF25 and $12:DF2E each repeat a tile. The level test checks both halves of each decoded texture against the source hashes for $BC and $BD. [Tread checks](../../../parity/cloud-reviews/tunnel-rhino/README.md#hell-crusher-treads) cover scroll, movement, three sets of BG2 maps and palette retention when hit. The full encounter is still outside the verified movie set.

## Regression coverage

`X3HellCrusherTests` covers entry, attack boundaries, projectile exhaustion, platform contact edges, rider movement, NoClip, damage and defeat, plus source receipts when the ROM is available. The `--hell-crusher` level smoke enters through the real door, checks the six wall changes, logical and displayed camera coordinates, both drill cycles, wall slide interruption and release across the 60-tick pulse, six consecutive updates riding the detached tracks and defeat with standard and slot scheduling. It positions the player for attack selection, uses left input to enter a wall slide with GodMode and NoClip off, and injects lethal damage at the end. This is a controlled scenario, not a verified movie.
