# Meta Capsule (X3 event $16)

Static review of the supplied USA image, SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`, identified by `x3/16-meta-capsule`. The previous generic controller held idle and could never reach the firing state.

* $07:C064..C12A and $06:E2F7 initialize the stationary body with 5 HP and 2 contact damage. The placement bits select ceiling mounting and automatic single use. $07:C1A0 compares the absolute integer X distance strictly below 112 for the reusable mount. There is no second range test for later shots.
* $07:C1C0..C24D reads the end marker before the animation update. The two-tick script steps in $3F:9650 reach the last opening, extension, firing and retraction frames after 20, 14, 4 and 14 updates respectively. Selector 4 decrements the 48-count hold on entry. $07:C2E8 draws the generator at opening completion and after retraction. The second draw selects 176 updates for odd results or 240 for even results. Single-use mounts transition to selector 13 and retire.
* $07:C24E..C2A6 allocates projectile $0A at the signed Y offsets in $06:C087 and sends cue $2F on success. $04:F242..F62A and $04:D308 hold it for 30 updates, select a direction once, then spend the first of 120 travel ticks before movement. The first impact creates an opposite-moving copy. The copies follow the terrain and slow down during the final 48 ticks. The angular lookup and speed components use $06:B42C and $06:E18E.
* `X3MetaCapsuleReviewTests.cs` covers both trigger edges, mounting direction, shield transitions, shot cue and time, rearming, automatic withdrawal, suspended-owner loss, initial split and free-flight expiry.

## Spark allocation and dispatch

With original object slots, both the mount at `$07:C24E` and the first
terrain impact at `$04:F44E` call `$02:D8DE`. Failure consumes the attempt.
A missed launch also skips the cue. The surviving spark follows its surface
without another split attempt if there was no free slot. Allocation copies
the integer position and keeps each record's own coordinate fractions.

The initial `$04:F254` dispatch returns before moving, displaying or
decrementing the timer. Selector 7 at `$3F:96DD` holds poses 20, 21, 20
and 22 for two ticks each. The first submission already accounts for
one script advance. The following 30 dispatches hold and aim the
spark. The reflected copy inherits the surface, opposite tangent speed
and pre-decrement lifetime. `$04:F4B3` submits it immediately. The ascending
scan at `$00:DC59` initializes a later record in the same update. A lower
record must still spend its next dispatch initializing. Neither advances
the animation during initialization.

`$04:F5AE` tests the remaining time after the decrement, including a final
submission at zero. `$04:F2D3` selects mode 4 and `$04:F2E2` returns the
record on the next dispatch. The [Carry Arm gate](X3-CarryArm.md#shared-projectile-slots)
sees that last occupied record. Tests cover exhausted pools, both split
orders, first motion and pose, expiry, fractional reuse and the arena gate.

## Limits

This is a functional port. XSharp sweeps and contact flags approximate the native probes and corner corrections. The suspended-shot validity check uses a managed owner reference. The zero word written to $3E at the launch site and its relation to the later guard need runtime verification. Closed and open weapon handling uses the engine reflection and damage paths. Receiver-specific exceptions, the mount effect at $07:C2A7, event-flag clearing, debris and drops are outside this change. No original capture or complete runtime parity is claimed.
