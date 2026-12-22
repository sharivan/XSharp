# Carry Arm (X3 event 0F)

The supplied X3 revision `B226F7EC59283B05C1E276E2F433893F45027CAC` and the existing `x3/0f-carry-arm` packet identify a stage encounter. The level event stream at `$3C:CE4B` contains one event of this type. Stage 01 block $9C places it at ($1390,$0580). That placement binds automatically when native controllers are enabled. Other placements need an explicit encounter or stay idle.

- `$07:B030..B126` rejects the disabled stage flag and waits for camera X at $1380 and $1400. The arena sets a viewport-sized constraint at ($1400,$0500). A temporary input overlay walks the player toward $1430 and suppresses actions until deployment. The fight releases input. The exit repeats the command. It does not change the player’s own input lock.
- `$07:B127..B17C` tests the low byte of a 16-bit screen coordinate after decrement. At the boundary the body starts at ($14C0,$0548). Its companion begins at Y $0560. `$02:D812` subtracts the signed vertical speeds, respectively -$80 and -$50 subpixels. The $058E check precedes movement.
- `$07:B17D..B1D0` and `$07:B399..B43F` count down $960 active updates, starting the allocation counter at $78. With both payloads active, the request at counter zero is a ceiling-mounted single-use Meta Capsule at ($1484,$0562). An active capsule shortens the retry to 60 updates. Otherwise a missing payload requests enemy $0A. Failed allocations leave the occupancy flags unchanged. The exit also checks for projectile $0A in the projectile pool.
- `$07:B1D1..B2ED` waits for player or ride readiness, reverses both stored speeds, and moves while integer Y is at least $0530. A second transition, a 60-count wait and a 120-count restoration precede removal.

## Support actors

- Enemy $0A at `$07:9EB6` is the transport. `$07:9FA4..9FFA` selects the next free bay ($14B0 or $14E8), an RNG-derived starting X and the approach vector. The X3 octants at `$06:B42C` match the engine’s existing selector. Speed components come from `$06:E18E`.
- `$07:A03F..A0C3` approaches Y $0510, aligns horizontally, lowers to $0546 and holds for 60 updates. The attachment at `$07:A113` and payload positioning at `$07:A20C` add 24 and 42 pixels respectively.
- `$04:F7DB..F8DA` selects assembly $2C for the payload, independently of the transport’s assembly $14. The existing CarryArm sheet contains the 48-by-48 frame addressed by selector 2 at `$3F:9727`. Static inspection counted 2,072 nontransparent pixels in that supplied frame. The projectile uses receiver 02 and 18 HP copied at `$07:9F28`. Its hitbox comes from `$06:D253`. It becomes vulnerable on release.
- The two live payload references supply the occupancy bits. The third slot uses MetaCapsule with both CeilingMounted and SingleUse. The exit waits for live or pending X3 projectile $0A, distinguished from the transport by the projectile interface.

## Shared projectile slots

With original slots enabled, the payload and the [Meta Capsule spark](X3-MetaCapsule.md)
compete for the same eight records. The transport consumes its entry roll at
`$07:9FC4` before requesting projectile $0C at `$07:9F28`. A full pool
suppresses the payload without marking a bay occupied. The next ordinary
request comes 256 updates later. The transport and payload have independent
fractions. The attachment at `$07:A21C` writes just the integer position
and adds 42 to Y. The release of the payload returns its fractions to the pool.

The exit gate at `$07:B417` checks active records of projectile type $0A.
Mode 4 still counts until the spark releases its record. The arena regression
checks both native and ordinary allocation, including the last spark after
the two payloads and the single-use mount have gone.

## Integration and limits

The stage binding and encounter use separate serialized placement keys. A manually supplied `CarryArmEncounter` retains the external request interface from the original candidate. Set `Disabled` before spawn, supply transition and child state before each update and consume `Request` afterwards. Reacquire the binding from the restored body after loading.

The native screen transfer lists at `$00:B4FF` use dedicated video resources. The engine binding observes an existing global fade without starting an assumed transition or replacing somebody else’s fade. The simulated screen and link coordinates remain available. The video transfer, palette priority, companion rendering and transport artwork are pending. The model combines transport and attachment movement in the visible payload, omitting independent collision on the transport and its return after release. The standalone stage flag at $1FC6 bit 6 has no verified campaign mapping. Completion suppresses replay on this placement only. Player movement uses the engine’s normal input and terrain handling. Exact ride timing, independent native slot order, effects and runtime parity remain unverified.

`X3CarryArmReviewTests.cs` retains idle, manual binding, snapshot and phase regressions. Additional tests cover placement selection, camera thresholds, script interruption, fade observation, both payloads, capsule creation, the final projectile gate and release of camera and input. The full sequence test advances the individual actors explicitly. It does not prove a played-through stage.
