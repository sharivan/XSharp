# X3 Blizzard Buffalo, release and contact damage

Use the first active body dispatch as t0. Every pair is SNES CPU / XSharp.
A dash means the controller never entered that state in the sample. The
position, action and counter rows end at the next choice after the grab.
The comparison covers 2,516 paired visits in the reviewed USA image.

| Stage | Pulses | Visits | Grab | Escape | Slam | Recovery |
| --- | ---: | ---: | --- | --- | --- | --- |
| 02 | 0 | 630 | 450/450 | –/– | 575/575 | 579/579 |
| 0C | 0 | 630 | 450/450 | –/– | 575/575 | 579/579 |
| 02 | 3 | 630 | 450/450 | –/– | 575/575 | 579/579 |
| 02 | 4 | 626 | 450/450 | 480/480 | –/– | 575/575 |

## Nominal contact damage

The first and last differences include the values in parentheses. The
last column lists any other mismatched fields and their counts.

| Stage | Pulses | Differences | First | Last | Other fields |
| --- | ---: | ---: | --- | --- | --- |
| 02 | 0 | 50 | t579 (5/3) | t628 (5/3) | none |
| 0C | 0 | 50 | t579 (5/3) | t628 (5/3) | none |
| 02 | 3 | 50 | t579 (5/3) | t628 (5/3) | none |
| 02 | 4 | 0 | – | – | none |

- [Entry](../native-code/x3/x3-shared-03c8b8.md) runs through helper creation,
  approach, the old pose markers and HP fill. The first
  [decision](../native-code/x3/x3-shared-03caa7.md) at t246 seeds the shared
  counter with one. The left impact at t310 starts the 60-visit pause. That
  counter survives until capture. Three pulses produce four on the first
  check at t480. Four pulses produce five and allow escape.
- In the [grab controller](../native-code/x3/x3-blizzard-buffalo.md)
  the carried target follows the proposed X before the wall correction.
  On impact the owner writes 5 at `$03:CCA1`. Four visits later
  `$03:CCD6` branches to `$03:CCC5`, skipping the store of 3 at
  `$03:CCC3`. A previously escaped run reaches that store. On an
  uninterrupted slam route, recovery and the next waiting action retain
  5 until `$03:CB23` on t629. In the recorded .NET 9 source, both
  recovery paths in `BlizzardBuffaloControl` call `RecoverGrab`, which
  sets `ContactDamage` to 3. The adjacent managed unit test explicitly
  expects 3 at slam expiry.
- [Contact controls](../native-code/x3/x3-shared-03cb75.md) fork the
  stationary target independently for one visit at t575, 578, 579,
  599, 628 and 629. Removing only the ordinary contact gate at
  `$0A43` allows the CPU routine at `$04:CD6A` to take 16 HP to 11
  on the first five visits, or to 13 on the last one. All gated copies
  remain at 16. No player update or invulnerability progression follows a
  hit. The managed fixture measures the controller property only. Actual
  managed HP loss and a normal player's position after release remain open.

## Reproduce

1. Set `XSHARP_TEST_ROM_X3` to the reviewed image. The native test uses
   the unmodified static foreground and type-three event 124 in stage 02
   or 75 in stage 0C. It supplies the actor directly to `$00:DD10`.
   Grant the synchronous command and any rematch loader completion by t1.
   Keep the player stationary until the body moves it, suppress ordinary
   damage, and omit other actors and player input processing. Use RNG
   seed `$8AAC`. Count body visits independently of interrupts.
2. The managed control calls `Advance`, the engine RNG, the terrain
   resolver and the overlap predicate. Supply flat ground at Y+33,
   walls outside [left+16, left+496), a door on the left in stage 02 and
   solid walls elsewhere. Use left/top (5888,768) or (3328,1024) and
   Y=911 or 1183. The target starts at left+128 and Y. Its box spans
   offsets (−6,−15) through (6,13). Both runs clamp camera left to the
   two-scene bounds around the previous target. Struggle inputs start
   on t451 and occupy consecutive visits. The managed sample excludes
   the scene, graphics, projectile retirement and external damage.
3. Run `python -B tools/parity/native_x3_buffalo_grab.py` to replay the
   CPU sample against the checked recording. Add `--compare-managed`
   to run the .NET fixture. Also add `--write` only to replace results.
   The original measurement used a small test project referencing
   previously built research assemblies.

CSV rows have no header. Read case, t, body X/Y, target X/Y, body HP,
nominal damage, phase, action, step, timer and RNG low byte. Phase,
action and step project the managed state onto the reviewed native
dispatch tables. The last two columns are a byte each. In
`comparison.json`, differences give [t, native value, managed value].
