# Hamma Hamma, X3 event 2D

The review used the supplied X3 USA image with SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC and the existing x3/2d-hamma-hamma frame sheet. No new art is required.

- $07:F1AD..F206 initializes the ordinary guard. $02:E13F chooses the initial facing once. $07:F335..F39F tests integer horizontal distance strictly below 112 for wake and 176 for attack. The 48-update initial wait retries at one update when out of attack range.
- $06:E36A selects assembly 66. Body selectors 0..10 and 19 at $3F:9EF0 supply the displayed poses and durations. The dispatch tests the current end flag before $04:B94A advances the script. The first two wake sequences therefore reach their final poses after 20 and 32 advances. The windup reaches its final pose after seven.
- $07:F3A0..F433 and $07:F595..F5F0 gate the two throws and their ordered recalls on pose ends, 48-update timers and projectile states. Recovery returns to a 112-update wait. $07:F4F2..F552 uses the facing-dependent offsets at $06:C3CD. The launch and wake sound commands are 30 and 31 in hexadecimal.
- Hostile projectile 15 dispatches via $80:F902 and $80:F9A2 to $08:C761. Selectors 11 and 12 use existing frames 22 and 23. $04:D308, $06:B42C and $06:E18E provide the angle and fixed-point component calculation. $08:C824..C8FC selects 24 steps or 14 horizontal steps for the opposite half. Hold retains velocity without integrating. Recall reverses and halves the vector, then retires after both integer distances are below three.

## Scripted entrance

The supplied stage 6 package (XSharp.LevelSandbox/Assets/Levels/X3/06.xlevel, native event 28) places the entrance at (1440, 928). Its source hash matches the reviewed X3 image. This is the only odd placement of event 2D in the supplied 15 X3 stages.

- $07:F207..F22A sets the no-draw priority, weapon guard and a 144-update counter. $07:F434..F47A decrements only when the integer player X is at least 1311. The expiry update selects pose zero, moves the integer coordinates to (1440, 800) and sets 5.5 pixels of downward speed without a movement tick. $07:F581..F594 retires the placement when the camera top reaches its Y.
- $07:F47B..F4B5 integrates the descent. $06:C3B9, $04:C17B, $04:C4F7 and $04:C5EB probe the flat floor at Y+20, center before the two 17-pixel offsets. Contact sets integer Y to the tile top minus 17 and preserves the fraction. The body checks the center again at Y+26 for collision 3C. On a normal floor it returns to the guard with no further integration of the stored speed.
- $07:F4B6..F4C3 defers the break to the next update. $07:F5F1 supplies (X-120, Y+24) to $02:C411. The stage 6 patch at $05:EB90 places two rows of 11 cells. The edges use B5/B6 and C5/C6, with nine empty cells inside. The implementation resolves the prepared atlas and edits local placements. Outside the prepared stage, the fallback tries to break only the struck cell.
- The supplied stage contains breakable rows at 944, 1200 and 1424, with solid ground at 1712. The new in-memory regression recreates those contact rows, checks the delayed map edits and an untouched placement, and follows the guard through its first attack. Separate regressions exercise the paused timer, release boundary and camera-top retirement.

X3HammaHammaReviewTests.cs also covers both facings, strict range boundaries, pose edges, delayed extension, launch origins, stored velocities, diagonal aim, short reach, ordered recall and owner removal. The existing reflected Fire test covers generic shot art. The new tests drive the controller and separate mace entities.

## Projectile and effect records

$07:F4F2 takes a single projectile record at each arm launch. The first
rejection lets the one-tick final pose loop back through the windup.
$07:F595 retries a refused second launch after one count. Successful
launches alone request sound 30. At $07:F5CF, a delayed second extension
instead leaves the expired counter at zero. The next decrement wraps
to FF. $07:F3EE and $07:F415 recognize mode 4 before the projectile
record has been released.

With original slots enabled, the guard checks both integer player
distances against 256 at $07:F553 before attempting an attack. The
scripted entrance instead uses foreground top at $07:F581. Each mace
retains its own fractions, initializes before aiming, and releases its
slot on the dispatch after retirement. $08:C7CF distinguishes despawn
from lethal owner loss. A detached mace falls with acceleration 64/256
until the 32-pixel submission test fails. Receiver 0D reflects eligible
native weapons and ignores the remaining columns.

$08:C824 calls $08:C8FD for links 2, 1, 0, 3 in that order. Each needs
a separate small effect record from $02:D859. A failed request ends the
throw in hold. Already requested links see this state at $01:F9E7 and
release immediately. $08:C94D computes three quarters as the sum of two
signed shifts, followed by half, quarter and zero. Speeds are expressed
in native 8.8 coordinates with positive Y upward. The link stores its
own fractions. Reversal at $01:FA6E negates before the arithmetic shift.

The effect 24 entry at $00:F56F points to the $00:F65E trampoline for
$01:F9DB. Assembly 66 selectors 13 and 14 use existing frames 24 and 25
respectively. No new art was added. Tests cover fragmented allocations,
zero through four available effect records, both diagonal directions,
contact and visibility, recall order, owner cleanup and both timer paths.

## Limits

The controller reads the camera without writing stage camera locks or forcing player movement. It suppresses combat through the entrance using engine invincibility and touch flags. Exact weapon response during the fall, camera shake, debris, the alternate defeat sequence at $07:F4C4 and secondary damage regions remain outstanding. The original reuses the link owner pointer for gravity on detachment. The managed effect uses a separate falling state. Its trajectory after detachment and the final displayed pixels need live verification. The flat-floor adapter covers the supplied entrance geometry. The mace uses an invincible contact body, with a falling release on observed owner defeat and cleanup on despawn. This is a static translation with focused test cases, without a replay or whole-scene parity claim.
