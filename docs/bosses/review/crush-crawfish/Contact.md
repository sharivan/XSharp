# Crush Crawfish contact

The review uses the supplied X3 image with SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. See the
[body controller](../X3-CrushCrawfish.md) and
[encounter notes](../../encounters/X3-CrushCrawfish.md).

## Body and receiver

`$03:D126` loads `$06:EC65`. Both the attack and terrain records describe
a centered box with half-extents 34 × 24. The terrain record ends in
4 for the inset probes. `$04:CC5C` uses integer coordinates and includes
touching edges. Both dashes probe after moving, before wall correction.
The forward dash checks the player's HP before starting a grab at
`$03:D31A`. The reverse dash can request a child directly on overlap.

`$04:CB74` checks visibility, HP and the hit timer. Columns `$0C` and
`$15` stop the scan. A nonzero +$2F skips column `$12`. The first eligible
overlap goes through `$04:CEDC`, which reads a relative pointer from
`$06:E4A5` and indexes the corresponding row by weapon ID.

| Receiver | Row | Response |
| --- | --- | --- |
| Body `$17` | `$06:E809` | Saber `$02/$04/$05` deals 16/8/4. Columns `$09/$0F/$1B` deal 3/3/2 and select state 10. Column `$12` deals 3 and selects state 12. |
| Recovery `$01` | `$06:E641` | Reflect `$04` and ignore the rest. |
| Claw `$0D` | `$06:E667` | Zero for `$08/$0C/$15/$1E` and reflect the rest. |

The claw sets its receiver at `$08:A871` and calls both collision passes
at `$08:A809`. The body checks the weapon result at `$03:D1F3` with BMI
then BNE. A reflection (`$80`) runs `$04:CFEC`, sets overflow and returns
zero, leaving the body eligible to check the player. A positive HP debit
or lethal hit bypasses that check. Player state and immunity gates still
apply to ordinary contact.

## Capture and release

`$08:85EF..8607` stores the previous pad at `$AA`, the current pad at
`$A8` and `(current ^ previous) & current` at `$AC`. `$03:D695` ORs the two
bytes of the pressed word. Any newly pressed button counts once per
update, including a direction. Holding or releasing buttons adds nothing.
The test for eight presses runs only at the end of each 30-update window.
The host uses the adjacent input samples `Player.Keys` and `Player.LastKeys`.

`$04:D034` queues player state `$16`. While held, `$03:D352` writes integer
positions, leaving the player's fractions intact. A nonzero remaining
timer divisible by 32 calls `$04:CD6A` with damage 1 after the escape
check. That routine handles armor, Hyper Charge energy and sound before
queuing the hurt or death state. Escape or timeout at `$03:D399` and the
weakness interruption at `$03:D29D` call `$04:D0C0`. The latter call
requires player state `$16`. Unless bit 4 of `$0A7D` is set, the release
routine clears `$0A08` and queues `$88` for the player update.
`$04:8227` masks the high bit and calls `$04:B900` to enter state
`$08` with step zero. The ordinary falling entry at `$04:84DA` loads
zero X and Y speeds and gravity `$40` through `$04:AF67` and the motion
record at `$06:B28A`. The alternate entry with +$87 bit 2 set skips this
load. The host's zero release velocity models the ordinary case.

## Regression scope

`X3CrushCrawfishContactTests` covers integer edges, the first dash,
a simultaneous wall, player admission, escape inputs, scan gates and
reflections. Set `XSHARP_TEST_ROM_X3` for direct checks of all 114 row
entries, box dimensions, input operations and capture/release call sites.
These checks do not measure the live player state machine, controller
latency, audio output or whole-scene parity.
