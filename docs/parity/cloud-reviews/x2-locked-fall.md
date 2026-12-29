# X2 · Charge work during a locked fall

In the second approach to CF-0 a charge survives the lock. During
the first approach there is no charge. The same resource list and the
same object order can therefore reach the graphics task at different
times. The two paths also differ in current HP and in the player tile
already on display. These observations describe the original clock.
The resource still has to finish through its ordinary decoder.

## Starting at the request

The original $00:CE75..CF26 scan sees +$A3 request $9E while action
$18 is still current. $08:A749 switches to $1E, loads the script and
clears vertical motion. The first displacement comes on the following
visit. Each later step adds gravity to the unbounded displacement
before storing the terminal speed for the next call. The setup cost
includes 4,098 additional master clocks when the old pose must be
replaced by three player graphics descriptors, totaling 40 units.

At $08:BE18 the palette advances even when +$6E blocks charging.
The shot counter and phase stay fixed. An active charge particle
has its own slot and visits $2A:C16B independently. A latched request
without a slot must remain without a particle. The first empty slot
can still be used for a future request.

The [CPU controls](../../../tools/parity/test_x2_locked_fall.py)
cover the two sides of the speed limit, the control lock, the facing
and priority flags, the low-HP threshold and the busy and idle paths
of the loading object. $07:937B reads the task before the scheduler
resumes it. A busy task costs 354 handler clocks. Its first idle read
costs 2,036 and starts the delay at 33.

## Work before resource five resumes

The table covers 16 calls on each route, starting from the same
downward speed. The first player has 2 of 16 HP. The second has 16,
an active charge and one effect. Values are intrinsic master clocks.

| Work | First approach | Return | Difference |
| --- | ---: | ---: | ---: |
| Player call | 171,200 | 216,360 | 45,160 |
| Particle handlers | 0 | 39,948 | 39,948 |
| Extra active-slot work | 0 | 3,616 | 3,616 |
| Total of these parts | 171,200 | 259,924 | 88,724 |

The return also posts eight charge palettes. The table excludes
their physical transfers, refresh, interrupt entry, the camera and
later actor work. It cannot by itself predict a display boundary.

## Private interval checks

The muted X2 USA BSNES run covered 48 consecutive display samples on
the approach and 49 on the return, starting with the previous WRAM
state of each. Replaying $00:CE75..CF26 matched the intrinsic initial
player, intervening actors and late player work on all 97 calls. The
controls compare the resulting player motion, facing, animation and
charge state, plus live charge-effect indices and queue use. Through
the last busy read, 93 calls also matched the foreground and half-speed
background, normal small-object scan, trigger work, event scan and HUD
intervals. The camera comparison includes the directory rebuilt by
$00:DB74 and $00:DB8B, with live placement claims.

The four remaining calls are the first idle read and the next actor
dispatch on each route. The direct background routine is a separate
path. Reimporting each prior state checks local work only. It cannot
prove a continuous interrupt schedule, the elapsed transfer time or
the final composition.

The [managed controls](../../../XSharp.Tests/X2LockedFallTests.cs)
exercise initialization and a binary round trip, explicitly reject
unsupported movement and ownership, and use the real effect, terrain
and transfer queues. This is a bounded clock model. It does not certify
the whole gate, the full checkpoint display or the movie scene.
