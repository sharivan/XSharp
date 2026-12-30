# X2 Maverick defeat

This review covers the eight X2 Mavericks in the host, including rematches.
The reference is the USA image with SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. All addresses below are CPU
addresses. Counts are decimal body updates unless marked with `$`. A stopped
or skipped actor can take longer in displayed frames.

## From the last hit to the first burst

The weapon pass at `$08:DB39..DB46` records the direction in `$1F2D`.
Negative horizontal shot speed faces the boss right. Positive speed faces
it left. With zero speed the comparison is shot X >= body X, using integer
positions. The body selects its own defeat script and ceases taking damage.
A partially elapsed nonlethal damage flash must end here.

Call the lethal contact update **L**. For a body that enters `$2A:BFCB`
directly on its next update, the opening is as follows.

| Update | Original path | Observable result |
| --- | --- | --- |
| L + 1 | `$2A:BFE7`, `$2A:C082` | Restrict the other actors, request the music fade `F6/03` and write 60 to `+$34`. |
| L + 2 through L + 61 | `$2A:BFFC`, `$2A:C0AE` | Decrement the hold. The last decrement releases motion. |
| L + 62 | `$2A:C016` | Request the palette task at `$00:93A8`, set `+$35` to 1. |
| L + 63 | `$2A:C02C` | First effect poll, called **count 0** below. The first burst is due. |

The opening and the palette task have distinct clocks. A body continues
to run its dispatcher while other sprites are held. Scheduling a separate
60-frame callback for the explosion can skip a pose, the landing check or
the entire split route.

| Body | Entry and calls to `$2A:BFCB` | Local behavior |
| --- | --- | --- |
| Bubble Crab | `$07:C33F`, `$07:CA4D` | Select script `$11` on the ground or `$1A` in the air. Continue advancing the script. |
| Crystal Snail | `$07:B638`, `$07:BD4E` | Select `$18` with the shell or `$17` without it. A lethal two-point wall impact at `$07:C007` reuses the last weapon direction. |
| Flame Stag | `$04:C250`, `$04:C294`, `$04:C2D3` | Face X, select `$14` and start the hold. After release, both actors must be grounded before the shared dispatch. |
| Magna Centipede | `$04:ACC0`, `$04:B1D6` | Clear inversion, face the shot and select `$12`. |
| Morph Moth | `$29:8CD8`, `$29:8D1A`, `$29:8D4F`, `$29:8D61` | L + 1 selects body `$09` and wings `$86`. The first shared call is L + 2. The task starts at L + 63 even during the fall. Landing changes the handler that polls `+$33`. |
| Overdrive Ostrich | `$08:EA29`, `$08:F090` | Advance `$15` before dispatch. The pose switches from image 49 to 50 after five ticks. |
| Wheel Gator | `$03:B840`, `$03:BFBE` | Advance `$0A` before dispatch. Images 33, 34 and 33 begin at ages 0, 2 and 4. |
| Wire Sponge | `$04:A6F3`, `$04:A726`, `$04:A79C`, `$04:A8DA` | L + 1 chooses the route. Normal `$12` starts the hold at L + 2 and the task at L + 63. Weapon column `$0B` takes the hold, fall, 30-update landing pause, cut and 60-update drift before task handoff. |

### First body submission

The X2 USA [receiver and queue tests](https://github.com/sharivan/XSharp/blob/0a765fea/tools/parity/test_x2_boss_victory.py)
start with one HP, an aligned buster, positive player health and a vulnerable
body in slot zero. L is the weapon pass, before any later body dispatch.
These runs bypass earlier AI. The adult replaces the cocoon at event 158.
Flame Stag starts at Y 560. Keep admitting the body with X on the ground.
R is the task request. The first burst follows at R + 1.

| Body | Selector | Image | First submission after L | Address in the packet | R | First burst |
| --- | ---: | ---: | ---: | --- | ---: | ---: |
| Morph Moth | $09 | 13 | 1 | $0F:FB33 | 63 | 64 |
| Wire Sponge | $12 | 40 | 2 | $0F:AE3C | 63 | 64 |
| Bubble Crab | $11 | 25 | 0 | $0E:ECD7 | 62 | 63 |
| Flame Stag | $14 | 51 | 1 | $10:9A2C | 89 | 90 |
| Magna Centipede | $12 | 35 | 1 | $0F:C84D | 62 | 63 |
| Crystal Snail | $18 | 10 | 0 | $0E:CB8A | 62 | 63 |
| Overdrive Ostrich | $15 | 49 | 0 | $0F:F0FB | 62 | 63 |
| Wheel Gator | $0A | 33 | 0 | $10:D067 | 62 | 63 |

Morph Moth returns without submitting the body on L. Its wings have a
separate actor. At L + 2 both $2A:C166 and $29:8CCB submit the same body.
XSharp keeps a single body layer. Magna Centipede installs its selector on
L and first submits it on the next visit. Wire Sponge and Flame Stag can
submit the previous pose on L. Both Wire routes skip submission on L + 1.
Only the ordinary route has installed $12 by then.

For Wire Sponge at (6272,135), column $14 keeps R at 63. With $0B and
available slots, the first fall step is L + 63. The body lands at 78,
cuts at 108, releases the fragment at 114 and finishes drifting at 174.
R moves to 175. Flame Stag first touches the floor at 89. Keeping X off
the floor until 101 moves R to 101.

The [source test](../../../XSharp.Tests/X2BossOpeningTests.cs) checks
script and assembly addresses against the supplied image. The terrain
tests cover these two landing cases. The level checks inspect host body
layers and burst requests. The original CPU observations end at the
queue and device command with reads held at zero. They do not establish
Cx4 output, OAM contents or visible pixels.

## Effect polls and completion

`$2A:C02C` samples `$0058`. The existing [palette task](../../../XSharp/Engine/Graphics/X2DefeatPalette.cs)
supplies these boundaries. Its count is `ExplodingFrameCounter - 1` after
the boss update. The burst timer at `+$35` is decremented on each active
poll. On expiry, `$2A:C12A` reloads it from `$06:B581` using the current
status. A status change by itself has no effect on the remaining interval.

| Count | Status | Smoke eligible | Burst reload | X and Y offsets from `$06:B56D` |
| --- | --- | --- | --- | --- |
| 0–61 | 0 | yes | 10 | `-7 + (r & 15)` |
| 62–153 | 1 | yes | 9 | `-15 + (r & 31)` |
| 154–245 | 2 | yes | 8 | `-23 + (r & 47)` |
| 246–367 | 3 | no | 7 | `-31 + (r & 63)` |
| 368–487 | 4 | no | 7 | `-31 + (r & 63)` |
| 488–519 | 5 | no | stopped | Hide the body, signal `+$33 = 1` and request `$29` once on entry. |
| 520 | `$FF` | no | stopped | `$2A:C055` starts a second 60-update hold. |
| 521–580 | `$FF` | no | stopped | `$2A:C065` decrements. `$2A:C07F` writes `+$33 = $FF` on the final visit. |

Morph Moth checks the terminal byte after its shared call at `$29:8D65`
and can complete at count 580. The other seven bodies check before the
call and see completion at 581. The actor chooses the usual stage or
rematch continuation.

1. Smoke gets the first chance at a small-effect slot. `$2A:C0DC` requires
   status below 3 and the low two bits of global `$09CC` clear. XSharp
   uses the layout's restored logic phase when available and falls back
   to its simulation clock. `$00:DA97` allocates
   before either random draw. X and Y mask separate draws by 31 and 15,
   halve the magnitudes and use the discarded low bit for the sign.
2. Burst selection at `$15:F9D3` uses an odd draw for cue `$23` and an
   even draw for `$26`. `$15:F9E3` draws X and Y independently, including
   the non-contiguous mask 47. Only then does `$08:E0BE` attempt allocation.
   A full pool suppresses the visual but still spends those three draws.
3. With original slots enabled, both effects use the 40 entries of 32 bytes
   starting at `$1818` and preserve the slot's fractional position.
   Smoke `$09/$80` at `$01:EA2F` rises two pixels on each visit, starting
   on creation. Its horizontal speed starts at ±192/256 and approaches
   zero by 6/256 per visit. Left drift expires on visit 32, right drift
   on visit 33. Effect `$02/$05` uses selector `$08` and the 22 updates
   from `$01:E68F` and `$2F:A982`. Both reuse the existing effect sheets.

An uninterrupted task attempts 63 bursts, from count 0 to count 486.
Depending on the low two bits of the global counter at count 0, it
attempts 62, 61, 61 or 62 puffs. The two producers together use 311 or
313 random draws when all allocations succeed.

## From task registration to player admission

The X2 USA `test_x2_boss_victory.defeat_samples` fixtures in research
revision `0a765fea` count the vulnerable receiver's lethal contact as
zero. **R** is the request at `$2A:C016`. **V** is the ordinary positive
room signal at `$1F36`. These visits assume continuous dispatch, adult
Morph Moth, Flame Stag starting at Y 560 and a grounded player.

| Body | R | Final buffer write | V | Player request | First player handler |
| --- | ---: | ---: | ---: | ---: | ---: |
| Morph Moth | 63 | 583 | 644 | 645 | 646 |
| Wire Sponge, ordinary | 63 | 583 | 645 | 646 | 647 |
| Wire Sponge, weapon `$0B` | 175 | 695 | 757 | 758 | 759 |
| Bubble Crab, Magna Centipede, Crystal Snail, Overdrive Ostrich and Wheel Gator | 62 | 582 | 644 | 645 | 646 |
| Flame Stag | 89 | 609 | 671 | 672 | 673 |

After the body update, `ExplodingFrameCounter` is the task age since R.
The body has sampled the preceding publication. At R+519 both affected
color ranges still add one to each channel. The task restores their
saved words and publishes `$FF` at R+520. The body reads it at R+521.
The last decrement at R+581 marks completion. Moth tests on that same
visit and the others test on the next one. Stag requires both floor
flags before polling. The buffer write and transfer request leave the
actual scanout time open. The existing presentation samples stay separate.

On V, `$00:9938` admits the room with 480 remaining. On V+1 the player
requests `$1A/$00` and returns. On V+2 `$08:B0C2` selects `$04` if
supported and sets horizontal speed to +376 subpixels left of the
integer screen midpoint, or -376 at and to its right. This register
write does not move X. Without support, `$02` waits for contact before
requesting setup again. Rematches use the separate room callback.

The managed tests isolate the virtual completion polls, the Stag
controller and the room-to-player handoff. The counter comparison covers
continuous admission. The existing host jingle, later pose, delayed
departure, timeout handling and rematch traversal remain outside this
comparison. There is no assertion of complete playback or display parity.

## Comparison and checks

The X1 sequence in [Boss.cs](../../../XSharp/Engine/Entities/Enemies/Bosses/Boss.cs)
retains its four-tick gate, mixed explosion loop and completion at count
443. The former generic path used fixed offsets every five updates and a
completion threshold of 542. X2 has separate effect clocks, native
per-burst commands and the terminal hold above.

In X1, the [$84:A66D reference](https://github.com/sharivan/XSharp/tree/1b09fbe29785b494112dc4b83d02310cee98ec97/docs/parity/native-boss-scatter)
numbers the first effect visit zero, after the initial hold. The wait
branch at `$84:A836` can still request smoke on odd counts 133 to 191,
after the ordinary requests through 131.
`$84:A95A` still requests scatter at 313. Both consult the low two bits
of the global clock. Smoke takes a slot before drawing its two offsets.
Scatter consumes three draws even if no slot remains.

[X1BossDefeatTests](../../../XSharp.Tests/X1BossDefeatTests.cs) covers
counts 131 through 314 at four clock alignments with zero, one or two
free slots. The 2,208 independent decisions use a fresh seed of `$1234`
each time. A successful smoke at (155, 64) can take the only slot and
leave the generator at `$39EC` after scatter. A full pool leaves it at
`$E9F6`. This matrix checks the two producers before the effects run.

[X2BossDefeatTests](../../../XSharp.Tests/X2BossDefeatTests.cs) exercises
the opening, all four smoke phases, RNG consumption, slot exhaustion,
visibility, motion and terminal polling. Set `XSHARP_TEST_ROM_X2` to the
reviewed image to check dispatch operands and effect tables. The body
controller tests cover local script and direction choices. The
[Wire Sponge](wire-sponge/README.md) and [Flame Stag](../encounters/X2-FlameStag.md)
level checks exercise distinct handoffs.

The muted [Overdrive Ostrich smoke test](../../../tests/XSharp.LevelSmoke/OverdriveRocketSmoke.cs)
runs in stage 07 and the stage 12 rematch. It checks the lethal contact,
the transition from image 49 to 50, the first burst, all 63 requests,
the hide command and the return of the tile palettes. It reads the DX9
sprite and stage targets to check for a visible explosion and both
extremes of the palette cycle. Source clocks count updates. Pixel checks
on this host do not establish complete playback parity on a console.

### Last draw before removal

The last body sample belongs to count 487. Count 488 stops body
submissions even though the burst controller is still running. On the
victory update the game clears the actor slot. In XSharp a queued removal
can leave the actor alive until the next update. Dropping the explosion
flag used to expose the pose for one draw in between. The shared finish
now preserves the hidden body before notifying the room. Agile Flyer also
uses the visibility cutoff on its background plane.

`test_x2_boss_victory.py` checks the empty device list at victory for
all eight stages, both Sponge routes and the separate rematch returns.
`X2BossDefeatTests` checks visibility inside the callback for eleven
shared X2 callers. `X2WireSpongeDefeatTests` takes a lethal buster hit
in the packaged room, checks the last visible draw and all suppressed
draws through retirement. It uses the ordinary route. X1 stops submitting
during the countdown (`X1PenguinDefeatTests`). X3 already clears
visibility before its terminal poll (`X3BossDefeatTests`). The CF-0
background controller and hunters that leave the room under their own
control have separate departure paths.

## Resuming a defeat

The pending hit is saved before its controller consumes it, including the
weapon column that selects the Wire Sponge split. The tests save during
this interval and inspect the fields after loading. Old named saves can
lack the opening counter on Wire Sponge and Morph Moth. Recovery uses the
elapsed local wait and preserves an intervening fall. It leaves a current
opening or an already active explosion alone.

`DefeatBurstClock` restores the missing scheduler position without
reissuing effects, advancing the random stream or playing previous cues.
The old looping explosion is filtered before sound channel restoration
only on the matching legacy boss channel, with the same asset, cue name
and PCM boundaries for 0.323 and 5.651 seconds. A one-shot cue or a
different loop on the channel survives. A custom use matching every
one of those fields is indistinguishable in that format.

## Alternate palette exit and the missing final encounter

The final form requests the same task at `$2A:D8B2` after message `$36`
closes. Its lethal path at `$2A:DCB4` leaves `$1F72 = $FF`. With a stable
nonzero byte, `$00:93E4` and `$00:9442` skip the actor ramps. Both palette
ranges still flash for two counts starting at 70, 80, 90, 162, 172 and 182.
At wait count 246, `$00:945D` writes status 3 and `$00:948C` writes 4 in
the same dispatch. The task retires at `$00:9494`. The tiles stay white
and the actor range retains its original values.

[X2DefeatPaletteTests](../../../XSharp.Tests/X2DefeatPaletteTests.cs)
checks the observable status and both ranges. The optional `stableControl`
argument models a fixed `$1F72` throughout the task. The eight Mavericks
use zero. Changing the byte during a wait would require retaining prior
ramp operations and is outside this calculation.

The [controlled CPU test](https://github.com/sharivan/XSharp/blob/0a765feaa011032142526dee3451b7541b53c01c/tools/parity/test_x2_room_effects.py)
observes `$2A:D8C9` accept exactly 4 on the next body visit, set `+$39`
to 63 and enter phase `$22`. On the 63rd subsequent visit, `$2A:D8DD`
increments `$1F36`, `$2A:D8E2` writes 5 to `$1FAE` and the body enters
phase `$24`. That test supplies the Cx4 displacement and dialogue close.
The X2 module has no controller for `$67` or its replacement `$5E`.
No managed encounter consumes this short exit or publishes that victory.
