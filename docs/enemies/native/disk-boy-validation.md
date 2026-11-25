# Disk Boy 08 native body translation

The current milestone implements the device-independent body machine at
`$05:8C79..8E52`. The engine actor intentionally remains idle until its separate
shield and projectile controls are integrated and validated.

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
services; it must not be guessed to mean charge level. Both bytes remain explicit
model inputs until their engine adapters are verified. This capture does not
establish global RNG parity or complete actor/stage equivalence.

The held shield is enemy 4A, with one HP and its own collision/return handshake.
Breaking it queues common command 3E and changes body byte 36. It must not be
replaced with a generic shield-while-idle rule. Projectile 20 initially travels
at four pixels/update, passes X, slows while rising, pauses and then aims at the
current player. It does not home to its owner. Its lifetime and cleanup own body
byte 38. These linked controls, original death fragments and weapon/drop tables
are the next integration work.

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
sprite and does not return to the owner. Entity-pool allocation, damage handling,
cleanup, engine draw timing and a complete runtime encounter still require
integration. DiskBoy08 therefore remains idle in the game at this milestone.
