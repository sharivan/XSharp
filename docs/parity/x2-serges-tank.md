# X2 Counter Hunter Stage II, Serges Tank

Field report B41 reproduced from the supplied level package. In stage 10,
`events/native.json` has a single type 3 marker for this family, decimal
index 69, ID $61 subtype zero at (2624,368). Before the change the X2 boss
module returned no actor type for that ID. The registry test failed there
before any change to the encounter. The marker arms the boss for the door.
It does not specify the fighting position.

Only that stage and public subtype enter the room. The $61 subtypes
2/4/6, the pilot $63 and its follower are allocated by the encounter.
The roaming Hunter $56 has a separate entry. The four moving supports use
**family zero $17**. Type 3 [$62](native-code/x2/x2-actor-62.md) remains
the existing Lift Platform from other stages.

## Order and boundaries

- The [$61 setup](native-code/x2/x2-actor-61.md) uses four 48-byte
  reservations in the $1518 pool. In an otherwise empty enemy pool the
  hull, guns, treads, pilot and cabin occupy $0D18 through $0F18, in
  64-byte increments. The pilot at $0ED8 owns the health gauge and
  victory subscription. If the optional enemy dispatcher is present,
  its two banks also serve this encounter. Tests reserve six earlier
  enemy records and seven projectile records before entry. The hull
  integrates its retained X fraction. Followers see its integer word
  and retain their own low bytes.
- $03:D231 sets the horizontal camera limits to 2560 and 2688. X can move
  after the door releases him. $03:D240 waits for equality at the right
  limit before locking input. The first half-pixel step runs on the next
  dispatch. Starting at (3040,352), the hull reaches X=2920 after 240
  steps. The pilot receives the activation signal later in the same
  pass. The first gauge point is at step 300, the 32nd at 362 and the
  input release at 364. The requesting room preserves a pending camera
  destination on withdrawal and leaves a later owner's request alone.
- The [supports](native-code/x2/x2-pool-f59a-17.md) travel left for 128
  steps before their alternating arcs. Their different accelerations
  and signed integer reversal tests preserve fractions through each
  turn. Top contact carries X. Once the approach ends, the rider pins
  both horizontal limits to 2688. A hull distance of 56 still holds.
  At 55 the support enters free fall and retires at integer Y of at
  least 438. Four digest comparisons cover 2,179 live motion updates
  including the signed speed at each step.
- The [pilot](native-code/x2/x2-actor-63.md) first tracks X vertically.
  Starting downward consumes a setup visit. Starting upward also moves.
  A completed trip selects the corresponding active gun. The next pass
  consumes the matching request even when the projectile bank is full.
  A lost gun interrupts the pilot for 60 visits, then resumes its saved
  action and progress. Each observed nonfinal loss starts a 64-step hull
  advance. A zero count takes precedence over any backlog.
- Each cannon has 32 HP. The final break delays its decrement for 30
  visits and a 72-visit sweep. Eight groups precede the five explosion
  pairs at the end. The earlier hull sees the new count on its next
  visit. Seven BG2 programs use the packaged map IDs. The scroll pivot
  is (640,1152). With the guns gone the pilot evades X, shoots splitting
  rounds, receives weapons through row 9 and uses row 5 during flashes.
  The hit interruption returns to its saved action after the animation
  marker. The lower hull strip supports X separately from its damage box.
- [$2B projectiles](native-code/x2/x2-pool-fa37-2b.md) use the $1318
  bank. The four cannon variants bounce, reverse, steer or fly straight.
  A splitter travels 16 to 47 visits, waits 20, then observes the script
  marker. It keeps the parent reservation for all four child attempts.
  Even complete exhaustion advances the next direction set.
- $02:D045 holds the first freeze through the signed 60-to-negative
  countdown, requests message $3A, then polls the shared text busy bit.
  On the first falling visit the cabin changes and emits three $B0 and
  one $B1 fragment. The falling pilot uses the real foreground. The
  flat-floor approximation landed two pixels too high. The native
  [spike path](native-code/x2/x2-shared-08d509.md) at $08:D51F rejects
  shallow samples and corrects for the two-pixel inset without discarding
  subpixels. The synthetic fall from Y=343 reaches Y=419. The earlier
  hull moves from Y=352 to 360 on the following visit. Only after the
  landing hold does the common X2 defeat run. Both with and without a
  prepared message, the test sees exactly one victory notification
  at R+582, with R the opening of the common explosion.

## Art and effects

The level already supplies the hull page. The build uses the verified
$2A:BD51 transfer for group $8C, 121 tiles, three palette rows and 46 OBJ
assemblies. The last cabin fragment revealed a missing pose at index 45
in the initial 45-pose extraction. An extended art test failed at the
end of that stream. The test now checks all pivots and composed pixels,
then exercises the in-memory sheet upload. Source assets remain untouched.
The generated resource is confined to the build output.

$2A:D034 allocates the gun, sweep and cabin fragments from the small
pool. $01:F068 draws two independent random values only for admitted
pieces. Each fragment has a distinct slot-parity flicker and uses separate
retention and draw rectangles. The shared fortress tests include the
first and last admitted pixel on each side of both rectangles.

## Reproduce and interpret

Run with `XSHARP_MUTE_AUDIO=1`. Use the .NET test filter
`FullyQualifiedName~SergesTank|FullyQualifiedName~X2FortressSlots|FullyQualifiedName~X2FortressDialogue`.
From `tools/parity`, the optional probes run with
`python3 -B -m unittest test_x2_serges_tank test_x2_boss_exceptions`
when `XSHARP_TEST_ROM_X2` points to the locally supplied USA revision.
No external movie or trace is needed. The .NET tests use the actual
stage package, device-free actors and controlled inputs. The CPU tests
execute selected callbacks with synthetic memory, including the full
support paths, three non-CX4 projectile trajectories and the defeat
prelude.

The host prepares resources ahead of the encounter, so the setup visit
does not model a variable DMA wait. Original setup assumes initial slots
are available. The engine retains a hidden prefix and retries under
pressure, a defensive choice. Ordinary explosions still use the shared
engine effect. Timing against a live camera, overlapping effects, CX4
aim, campaign handoff and the final composite need a Windows playthrough
and paired capture. These controls establish specific rules. Full parity
requires every frame, X state, camera state and entity, including hidden
records.
