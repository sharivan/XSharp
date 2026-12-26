# Bubble Crab controller review

The source is the supplied X2 USA image with SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
The body and barrier use the two branches of event `1E` at `07:C09D`. The controller
has no dependency on a renderer, ROM loader or active engine. The [stage 03 host](bubble-crab/README.md)
now connects this controller to the second door. Stage 12 admission is pending.

## Dispatch and evidence

- `07:C0BF..C29E` and `08:E2DF` distinguish stage 12 from the ordinary room.
  Pass the ordinary clear bit from `1FBD` as `cleared`. The rematch bypasses
  that check. Entry waits for the host, uses the masked camera page and adds
  64 pixels to rematch Y. It assigns the linked barrier before the first drop.
  Floor admission checks the timer before decrementing. After the two pose
  markers, 80 delay ticks and 32 health increments, the next two-tick check
  releases the player. The arena anchor uses the current camera X plus 16.
- Program descriptors follow assembly 33 through `2F:A099` to `2F:E045`.
  `08:C690/C673` expose a marker as soon as its pose starts. The active body
  branches read it before advancing. Program 14 uses the earlier bit-6 marker
  to raise the barrier. Durations and local pose numbers are retained only for
  used programs.
- `07:C29F..C38C` updates the body, then samples water, checks proximity,
  offers contact, and evaluates an eligible weapon hit. The submerged gravity
  of 48 first applies to the following update. The other rate is 96.
  `00:D98D/D9AF` apply gravity before integrating signed 8.8 velocities.
  The host supplies terrain results at the point of `08:CD5E`.
- `07:C38D..C769` covers the movement draw, walking, jumping, guard and hurt.
  The random routine `08:CB42` preserves the carry of the region comparison.
  The right edge increments the lookup index, so index 16 is reachable from
  both the outer and inner regions of `06:C658`.
- `07:C76A..CA3C` uses a second draw and `06:C678` even when the barrier
  must first be raised. The linked shot waits for its owner signal if allocated.
  At most two active summons admit the summon branch. Below 8 HP it attempts
  the first five vector pairs at `06:C688`. Otherwise three attempts use the
  16-tick global phase after earlier summons clear. Both post-volley branches
  reset the action on the next dispatch despite the stored 60-tick timer.
- `07:CAC9` and `07:CAF8..CD44` control the separately dispatched barrier.
  Its forming state starts at 35 HP. A break or guard orders a burst, with
  protection released on the twelfth burst update. `07:CA3D..CA6F` leaves
  the shared defeat sequence to the host and selects the appropriate exit.

## Contact and water publication

At `$07:C2F9–C300`, a contact latches the result from `$08:D752`.
Both receivers request positive damage. A rejected hit on an invulnerable
player or mount leaves the latch clear. The independent distance test can
still start a guard at 21 pixels. The expiry case at 24 pixels checks that
an earlier overlap alone cannot keep the guard running indefinitely.

The slot's private Y is initialized below the room. Its first comparison
at `$04:D9E6` uses the shared word at `$1F40`, which may still contain
the approach drain's value. A direct checkpoint start has zero. The
first actual movement publishes at `$04:DA2D`. `X2CrabWaterlineTests`
and the map smoke check those boundaries. The fortress case starts with
a controlled transfer into the room and leaves the incoming route from
the hub outside the proof.

## Host contract and limits

Call `Advance` once per body turn. Call `AdvanceBarrier` on the linked slot's
own turn. The host controls ordering. Terrain positions and returned corrections
are unsigned 16.8. Contact masks are side 1/2, floor 4, ceiling 8. Receiver
coordinates use those same units. The host returns accepted hits with remaining
HP, post-hit facing and weapon ID. Input supplies the live player, waterline,
global tick, linked shot status, summon count and shared defeat completion.
The host owns the random stream, collision geometry, hit tables, effects,
music, scene locks, allocation, spawned actor behavior and completion flags.
The linked shot is projectile 09, the spread requests its alternate program,
and summons request actor 25. The host can inspect the owner at request time.

The controller models barrier health, protection and body commands. The barrier's
shape interpolation, visual effects, flashing and exact host slot scheduling are
outside this review. No child motion, live map collision, rendered sequence,
save compatibility with earlier game versions or complete encounter parity is
established. `X2BubbleCrabControlTests` uses injected terrain, hit and allocation
results, including a binary round trip during ascent.
