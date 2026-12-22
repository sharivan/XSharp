# X3 Snow Rider pilot

The existing X3 USA packet `x3/23-snow-slider` identifies event 23, assembly 21. Static review used the matching local revision listed in `SnowRiderPilot.json`.

- `$07:DE93..DF24` calls the same initialization and `$06:E338` record for both forms (9 HP, 3 contact). The pilot uses the two boxes at `$06:C1AA`. A direct foot placement starts on the standing pose. After a vehicle break, `$07:DFC4` re-enters the pilot initializer with the launch flag. XSharp passes this through `Ejected` on a separate survivor.
- `$07:E043..E0B5` accelerates before motion, enters descent on the first negative native vertical speed, then checks terrain. `$02:D7C2` gives the signed integration order. The controller holds horizontal position and waits for the landing end flag before tracking. `$02:E13F` faces right on an integer X tie. A countdown starting at 60 changes state on decrement below zero.
- `$07:DF54..DF73` advances animation **after** the state handler. The translated timing of scripts 08 through 0B at `$3F:91D5..9203` preserves the one-tick firing flag on the first of the two consecutive pose-13 entries. The 40th tick of the shooting script presents pose 10 with the end flag. The next update returns to tracking.
- `$07:E123..E167`, `$08:BC7C..BCE6`, `$08:BE13..BE46` and the directional records at `$06:D11B..D12E` select the pilot bullet, 22 pixels to the facing side and 4 above, travelling horizontally at 3 pixels per update. The existing shot sequence uses frame 14. $08:BCC9 sets +20 to $06:D109, giving a centered 12 by 8 contact box independent of the 8 by 8 drawing. `$08:BDDF` decrements the lifetime before moving, so the bullet has 65 movement updates.

## Bullet flight

$08:BDDF decrements +39 from $42. The first 65 updates call $02:D7F3
for horizontal motion, $04:CB31 for contact and $04:B94A for animation,
in that order. $02:D636 samples the pre-move camera range for +0E.
Out-of-range bullets keep moving without attempting player damage.
$04:CD6A handles accepted contact. The caller continues to animation
regardless of the return value. This allows a bullet to pass through
the player, including during damage immunity.

On update 66 the controller selects +01 = 04 without moving. The next
dispatch [releases the slot](X3-SnowRider.md#projectile-retirement).
The XSharp bullet keeps the existing shot graphics and damage box.
Older saves can still bind the lifetime callback on a generic shot.

The packaged Buffalo checkpoint check injects the pilot and waits for
its own shot. It checks 2 HP of damage to unarmored X and continued flight
on the following update. The original-slot run also checks the last
movement, hidden terminal update and release after the pilot is gone.

`X3SnowRiderPilotReviewTests.cs` covers direct and ejected starts, the apex, landing poses, facing and aim lock, adjacent updates around both shots, the projectile launch and lifetime. The tests use XSharp terrain and projectile services. The [vehicle review](X3-SnowRider.md#capture-ownership-and-shattering) covers the four pilot fragments. Both forms use [weapon receiver 02](X3-SnowRider.md#weapon-damage). The [slot tests](X3-SnowRider.md#slot-ownership) cover transfer from the mounted actor and missed shots under projectile pressure. Native terrain edge cases, secondary weapon effects and live scene timing remain unverified. Registration of alternate stage placements belongs to the X3 roster.
