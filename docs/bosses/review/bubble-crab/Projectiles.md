# Bubble Crab shots and summons

The supplied X2 USA program dispatches three projectile roles through object $09 and one enemy through $25. All four use animation group $33. The adapter schedules summoned crabs before the shield pass and treats positions as Q8.

| Entry | Behavior |
| --- | --- |
| $07:E5F0, $09/00 | Select $18 at the owner's integer position plus 14 pixels forward. On the terminal marker move another 14 pixels forward and six up, acknowledge detachment, select $19. Motion begins on the following visit with horizontal speed ±768 and upward speed −256, increasing by 16 before movement. Successful player contact queues the stationary $17 burst. This role skips the weapon scan. |
| $07:E6CE, $09/04 | Move with the supplied spread vector. Resolve the $06:DEC0 terrain probe, reversing each blocked velocity component independently. A positive summon-clear request leaves this role active. It takes three HP and uses $13. |
| $07:C923, $04:A9DA, $25 | Reserve an enemy slot, then require a second slot for its shield. Rise at 384 subpixels per tick. On reaching the water, derive a horizontal speed from one of four camera-relative destination rows at $06:C9FA. Travel for 64 ticks while tracking water height, preserving the fractional Y byte. Then hold position until released. |
| $07:E792, $09/06 | Follow the crab's integer position, using $14 and three HP. Clearing or breaking the shield releases the crab. The active-summon counter at $7F:CD90 tracks shields, so diving crabs no longer count. |

$04:AA61 checks the protection latch after the current movement. A released crab runs that movement once more, then $04:AB14 takes a single aim at the player using Cx4 command $0D with length $0400. A zero result falls back to straight down. The current implementation uses a normalized vector for nonzero targets. Exact Cx4 rounding and slot competition with unrelated stage enemies still need a runtime comparison. On defeat $07:C352 writes $FF to $7F:CD91. Unlike $01 during normal summon clearing, this retires spread actors after a final movement, skipping contact and queuing an explosion on the following visit.

`X2BubbleCrabProjectileTests` covers detachment, burst duration, independent ricochets, delayed explosion, shield release and one-time aiming. Setting `XSHARP_TEST_ROM_X2` additionally checks both code ranges and all 12 selected destinations against the reviewed source. This is controller and source coverage. It does not establish frame parity for a complete encounter.
