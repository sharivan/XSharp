# Disk Boy 08 native control and engine integration

The device-independent body machine at `$05:8C79..8E52`, separate shield and
projectile now run through linked engine entities. This actor has completed its
own control review and no longer uses the idle-only generic controller.

The native body has no horizontal patrol. It faces X during initialization and
chooses between waiting, throwing and a vertical hop. Choices use horizontal
distance plus two native context bytes. Outside 128 pixels, it waits without
consuming RNG. Near X, the three decision bands use different low-four-bit
thresholds. The wait initializer immediately decrements its 60-update timer to
59. Animation playback advances only in handlers that call the native animation
service; advancing it unconditionally changes the wait and attack timings.

The retained ordinary-input BizHawk capture contains 702 active body samples,
702 active shield samples and 300 active disk samples. The body fixture matches
position, velocity, state/step, animation pointer/timer/frame/flags, facing,
decision band, wait counter, shield condition/visibility and sound command.
It uses recorded player X, tick cadence, both context bytes, five native RNG
returns and a solid collision grid from imported Morph Moth stage data. The
three throw cues and two landing cues occur on their captured updates. Separate
source-derived threshold cases cover decision outcomes absent from this capture.

`$1F1E` is reset after incrementing the logic counter and receives emitted player
weapon ID plus one in the firing path. `$0A07` is also written by native player-hit
services. Both bytes remain explicit model inputs. This capture does not
establish global RNG parity or complete actor/stage equivalence.

The held shield is enemy 4A, with one HP and its own collision/return handshake.
Breaking it queues common command 3E and changes body byte 36. It must not be
replaced with a generic shield-while-idle rule. Projectile 20 initially travels
at four pixels/update, passes X, slows while rising, pauses and then aims at the
current player. It does not home to its owner. Its lifetime and cleanup own body
byte 38. The engine bridge implements these linked controls, original death
fragments and the ordinary weapon responses. Native drops remain an adapter.

The source hashes, exact capture counts and remaining boundaries are retained in
[disk-boy-source.json](disk-boy-source.json). All sixteen group 7D animation
scripts are embedded for the body, shield, projectile and native fragments.

## Linked controls validated before engine activation

The separate shield model matches all 702 opening records. A second input-only
BizHawk route charges Y while X faces the enemy and releases when the shield is
shown. It captures a normal-shot reflection (command 2A), one charged-hit shield
break (3E at native frame 17316), the complete upward/downward return, owner
acknowledgement 80 and reattachment through the body animation offsets 16/8.
The coupled body/shield test matches all 702 active records using the native
accepted-hit update and six body RNG returns. It does not overwrite model
positions or the owner handshake with per-frame reference corrections.

The disk model matches 300 active records from three distinct native allocations,
including pass, horizontal brake/rise, thirty-update pause and aimed flight. It
reuses the integer NativeAim32 helper and embedded original X2 heading/velocity
tables. The initial disc uses its own animation selectors; it is not an owner
sprite and does not return to the owner. These fixture results establish model
equivalence under supplied contexts, independently of the engine integration below.

## Engine integration

The imported Morph Moth DX9 check exercises actual player shots: normal fire
reflects from the separate shield (2A), charged fire breaks it (3E), and the
shield returns and reattaches without a generic explosion. The body remains at
16 HP during shield reception. Ordinary X2 weapon indices use body row 01 at
`06:F40A` and shield row 0C at `06:F5D1`. Custom buster profiles retain their own
configured damage. Shield geometry is mirrored once, with offset hitbox tests
for both spawn directions. Reflection of a normal native projectile follows
`01:862C..8649`: reverse horizontal speed, set upward speed 3, disable damage and
acceleration, then resume motion on the following update.

The runtime check covers its own disc frames 22/23, vertical hop and landing,
nine fragments from frames 25..29, a single native explosion, linked cleanup,
unchanged sound cache and a 180-update saved-state replay of body/shield/disc,
RNG and cues. Fragment allocation consumes nine flip draws before the later
small-object phase consumes eighteen velocity draws. Broken shield poses use
frames 16..20; frame 21 is the attached shield. Headless and DX9 checks reject
body poses or oversized art in the shield entity. The extra humanoid visible
behind X in the encounter screenshot is the independently placed Hanged Reploid,
not a second body emitted by the shield. `$12` selects native draw-list priority;
its zero value does not select a different sprite encoding.

The complete suite reports 2,497 passed, 24 skipped and the same 25 existing
failing names as the previous milestone. The suite is not green. Exact native
player firing/protection context, global scheduling/lag/collision equivalence,
special-weapon response opcodes and drop allocation remain outside the claim.
The host infers the firing pulse from newly spawned player weapons. For
`$0A07` it uses X's airborne reaction, independently of invincibility.
In the Moth neons capture, $05:8CC7..8D3F selects a hop at sample 457
with RNG $CB27 (roll 7). The erroneous throw changed later RNG calls.
$08:BA57 clears the reaction on a wall slide. $08:BA48 preserves it
through a kick. Fall entry at $08:BA25 writes 8. The flat floor path
at $08:D265 clears it immediately. Slope contact at $08:D282 can retain
it until the next grounded action, as seen at 616. A walking step off
a ledge has the converse delay at 819..820.

$05:8C79 checks the prior position before moving. $05:8CB8 requests
routine 04 at sample 606. The body and shield retire on 607. The smoke
test checks presence, position, action, timer and shield against the
capture. Other firing sources and damage states still need coverage.
