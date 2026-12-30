# Overdrive Ostrich approach rocket

## Identification

X2 USA, stage 07, zero-based event 122. Decoding the block stream from $29:ECD6 (pointer at $29:D3DF) yields the entry at $29:F083, type 3, ID $3E, subtype 0, at (7424, 5040). Event 123 is a separate type 2 trigger at (7424, 5048). The type 3 dispatch at $00:D221 indexes $00:FB8E with twice the ID. Entry $00:FC0A points to $00:FD90, which calls $01:CA9A. The existing X2 modules, enemy metadata and BaseEngine fallback had no registration for type 3 ID $3E at review time. XSharp.Objects.X2 registers hex $62, a different ID.

The control needs one Advance call per admitted actor update. Origin includes the motion already. Velocity reports the stored speed, including the last $0400 upward speed after motion stops. No second physics integration is needed. All counters below refer to actor updates.

## Room and player contract

* $01:CAAE checks player X >= 7424. On Activate, the rocket moves to (7808, 4992), sets the room's rightmost camera origin to 7680, sets BG mode $0A and hides BG2. It becomes visible after 33 subsequent updates. Only the next update can latch boarding. While waiting, FixCameraLeft indicates X > 7680, which sets the minimum camera X to 7680 too.
* $01:CB15 tests $06:D4F5 then $06:D4F1 via $08:CC7F / $08:D865. The launch pad is centered at (0, +91) relative to Origin with radii (32, 96), top Y 4987. The nose is centered at (0, -60) with radii (16, 48), top Y 4884. Check the player's actual collision rectangle against each. A top hit requires horizontal overlap inclusive of edges and the player's lower edge from 0 to 6 pixels into the top, inclusive. The routine tests penetration plus one < 8. Side and underside resolution belong to the host's solid handling. Only OnLaunchPad latches the countdown. Either top contact on the current update carries the rider by CarryY, the integer pixel delta from $08:CD2E. A lethal weapon result resets rocket HP to 127. It does not start the ride.
* $01:CB6C requests player action $1E via $08:DCDD on boarding. BeginCountdown indicates this request, enabling BG3 and clearing the vertical camera minimum. FaceRight at that point means X < 7808, otherwise face left. Shake lasts 120 updates with amplitude 3 and period parameter 1. The timer starts at 120. Cue $78 when the decremented timer is nonzero and divisible by 16. Cue $79 and Launch at zero. No movement on the launch update.
* $08:DD43 requests player action $40 at Launch. $08:9611 / $08:9674 route this to $08:B3B6, which requests animation $49, waits 10 then 200 updates and returns to action $1E. $08:A73E lets the player fall while input is scripted. Keep the character on the moving surface until transfer and allow vertical physics immediately afterward. ReleasePlayer is the adapter's instruction to detach on Transfer. The source does not issue an explicit return-to-normal player command at $01:CC95. The rocket must never leave a permanent input lock if removed or interrupted.
* $01:CBDA and $01:CBFF integrate Q8 motion before clamping the stored speed. Starting one update after Launch, 145 steps add $10 each and integrate through $910 before clamping to $900 at Y 4330.4375. The next 366 steps subtract $10 first and clamp to a minimum $400 afterward. Even at the cap each movement is $3F0. The first integer Y below 2688 is 2686 at Y 2686.8125, the 511th movement update.
* $01:CC30 prepares color addition, spends one extra update selecting the ramp, then raises all three 5-bit channels every two updates. WhiteLevel reaches 1 on whitening update 4 and 31 on update 64. Transfer occurs once on this last update, 575 updates after Launch. Sample PlayerX and CameraLeft together before changing rooms. PlayerDestination is (5984 + PlayerX - CameraLeft, 96), preserving screen X. Place the camera origin at (5984, 0) before applying limits (6048, 0) through (7680, 792). These are limits on the camera's top left. An immediate clamp to 6048 would shift the character 64 pixels onscreen.
* $01:CCDB keeps the white screen until player Y >= 768. That update requests facing right, with no decrement. $01:CCF1 lowers WhiteLevel by one per update for 31 updates. RestoreScreen at zero restores normal color math and enables BG service $1E98 while resetting $1EAA. $01:CD0C removes the actor one update later. Finished is idempotent. Allow the arena event (type 3 ID $35, event 99 at (6184, 908)) to take over through its normal grounded-player gate. Preserve the rocket across offscreen culling until removal.

## Presentation

* The rocket uses BG2. $00:E26D submits the actor slot via $1F42 until transfer. $00:D228 computes BG2 scroll as (1408, 496) + camera origin - integer rocket origin. $00:DEDC and $00:E078 / $00:DF2A apply the background scroll update and step limits. This aligns BG2 art at (1408, 496) with the rocket. $00:C1 bit 1 hides BG2 during preparation and bit 2 enables BG3 on boarding. $01:CD37 subtracts 8 from $00:BF, the BG3 vertical scroll, every ascent, whitening, falling and clearing update, including the last clearing update.
* $08:DFA9 renews shake for 32 updates when (LogicCounter & 31) == 0 during ascent. $01:CD10 / $08:E10B request effects during braking and on whitening updates 3 through 64. The first two setup visits return directly. Both branches at $01:CC63 and $01:CC77 reach $01:CCD7, as does the transfer after the palette and coordinate changes. The logic clock requests a command on multiples of 16 and an effect on multiples of four. Neither the falling wait nor the clearing phase requests effects. For ExplosionSound draw once to select $23 or $26 by bit zero. For Explosion draw twice more for offsets (random & 63) - 32 and (random & 127) - 64 about the integer rocket origin. The host owns those draws, in that order. Warnings and ignition use Output.Sound directly.
* At full white the source sets $1FB4 to 1. Group $6E via $01:8011 reloads the stage base palette. $00:B1A8 uses $1F1A = 2 to select the dynamic palette via $06:9DD1. Both layers in the stage 07 package have palette state 2. The host keeps object and background tiles unchanged and selects the palette during transfer when the package includes it.

## Shaft composition and landing

The stage 07 package already contains the rocket. At selectors (9,0,4)
the pivot at BG2 (1408,496) samples high tile 638, index 11.
The shaft at world (7808,4992) samples low BG1 tile 1, index 7.
The same test 68 pixels above the pivot samples high tile 617 against
the same opaque BG1 cell. Drawing both BG2 passes before BG1 covered the
whole rocket. During visible flight the scroll owner draws high BG2
after low BG1 and before actors. The regular follower regains ownership
on transfer. No graphics or package entries change.

The feet can arrive after player physics. Calling StopMoving at that
point selected the in-air pose. The pad now resolves the integer foot
sample while preserving the fraction, then calls normal landing with
the requested facing. The attached rocket supplies floor contact until
transfer or interruption. The separate action $40 and animation $49
at ignition remain outside this landing correction.

`X2OstrichRocketTests.cs` reproduces both failures. It checks the real
package pixels, phase ownership, the inclusive sides and landing depth,
an upward miss, the landing and idle poses, ascent, interruption and the
first free fall after transfer. `X2OverdriveRocketEffectsTests.cs` covers
the separate explosion clock. The device-free tests do not compare a
rendered frame, the full palette transition or the final mixed audio.

## Camera pulse and replay phase

The three calls at $01:CB86, $01:CBF8 and $01:CC26 all go to $08:DFA9.
It writes duration to $1E8A, amplitude 3 to $1E93, period and countdown 1
to $1E8F/$1E91 and clears $1E95. Bit 1 of $1E88 selects the vertical clock.
With direct page $1E58, $00:DDF3 calls $00:E135, which decrements duration
before toggling the phase and adding amplitude to Y. On boarding the first
visible pulse is on update 2, the last on 118. Update 120 is inactive.
During ascent, $09CC modulo 32 determines renewal. The adapter reads the
same layout clock as env_shake so an available imported phase is preserved.

The muted X2/07 checkpoint 2 regression failed on pulse 2 with (+3, 0).
It now checks (0, +3) on both the actor and world camera, including every
zero-offset phase, renewals, and expiry during whitening. The X2/12
rematch test keeps the rocket absent. Both routes continue through combat.

## White transition reference

The X2 USA probe `test_cc61_every_counted_white_visit_runs_the_explosion_gate`
in the native routines review (0a765feaa011, `docs/parity/native-event-gates/white.csv`)
starts with seed $1234 at (7808, 2686.8125). The 64 visits starting at logic
ticks 1, 0 and 254 respectively produce 16, 15 and 16 effect requests and
36, 33 and 36 draws, ending at $C6AB, $C4AB and $C6AB. The isolated adapter test
checks requests and coordinates before any spawned effects update. It does
not establish full-scene RNG state, slot availability or rendered color.

## Shaft contacts, handoff and retry

`test_cb15_standing_box_meets_both_walls_and_only_the_shoulders_board`
executes both corrections in actor order. With $06:A153, the two
horizontal stops are 38 and 22 pixels from the axis, respectively.
The top of the nose supports X at Y 4871 without arming the launch.
At X offset 26 the shoulder accepts Y 4974 through 4980. At 4981 it
resolves a side hit. The width difference really does leave a ledge
on each side. A passive solid with touching disabled does not enter
the ordinary sprite sweep. Publish the ordered corrections and the
wall contact through the player contact source instead.

At $01:CCAE the scroll is 5984. $01:CCB7 requests a minimum of
6048 and $01:CCBA clears the effective minimum. The current limits
are (0, 7680, 0, 792) and the requested limits are (6048, 7680, 0,
792). A pending rectangle alone cannot hand off this room. Its left
edge excludes the new viewport, leaving the old minimum of 7680 in
force and clamping the next player step to 7688. The actor now
publishes both pairs immediately, before camera follow.

`X2OstrichShaftTests` runs the packaged stage from the last door,
with the shaft graphics already loaded. It checks both walls, the
tip, both shoulders and the actual door, wall jump, ascent, release,
camera, background bands, boss admission, death and retry. After
695 updates the old screen offset carries into the fall at checkpoint
one. Arena admission selects checkpoint three. On death the new X
lands at (6120, 975), without repeating the rocket. This is a logical
stage test with muted channels and memory textures. It does not
compare GPU output or certify an uninterrupted movie.

## B248. Ascent control and weapon contact

The fire request is a player action. The rocket posts it on launch,
then the next player pass discards the selection and arm stock.
$08:B430 attempts an ordinary shot when the decremented timer is
nonzero. For a 120-update launch wait, the attempts are 132 through
330 inclusive, followed by one visit in the firing pose and a return
to standing. The standing descriptor at $06:A153 matters. The earlier
$06:E647 synthetic control with three shots in flight is retained as
a separate allocation case.

With X at either shoulder, the muzzle is 16 pixels toward the nose
and three above the previous anchor. $01:CB41 tests the second solid
before moving the rocket. Its row 3 takes three damage per ordinary
shot. Each 43rd hit restores 127 HP and leaves projectile routine 6
instead of 8. The body and the platform keep moving. The contact
resolves in integer pixels and retains the vertical fraction.

The [CPU control](../../../tools/parity/test_x2_bank01_rocket.py) and
[packaged stage](../../../XSharp.Tests/X2OstrichShaftTests.cs) check
both sides with an initially selected special weapon, without holding
fire. The stage checks the contact coordinates, pose, remaining health,
shot routine and return to control. The independent support tests cover
the end pixels and legal initial penetration.

## Evidence boundary

Static review of the supplied X2 USA source image. X2OverdriveRocketControlTests pins the revision and reviewed slices via the optional XSHARP_TEST_ROM_X2 fixture, tests boundary updates and uses BossSnapshot for positional and named serialization. See the [encounter regression](X2-OverdriveOstrich.md) for the host checks. The [BG3 review](../../parity/cloud-reviews/x2-ostrich-sky.md) describes its independent scroll and retry lifetime.
