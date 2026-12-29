# X3 · Catfish’s three fixed armor records

## Native order

The small records at `$0AE8`, `$0B08` and `$0B28` are attached to
the current player. Arms, body and legs have ordinals 0, 1 and 2.
The helmet changes X’s own assembly. The equipment initializer
at `$04:B5BB` grants records, including on arrival after READY.
The selector at `$04:A675` or `$04:A6BF` can rebind a sheet without
granting a part. The normal base is `$5D`. X’s alternate family
`$33` selects base `$35`. Only the body of a non-chip capsule
reward activates the corresponding component.

The pass at `$00:DA7F` runs after terrain corrections. The nested
routine at `$01:836B` can suppress submission through a negative
control byte independently of activation. The initializer at
`$01:8372` resolves the family and ordinal. Active parts inherit
integer coordinates, their parent’s draw gate, attributes, image
and `+19`, retaining their own fraction bytes. The X3 pause exit at
`$00:D0FE` restores the saved draw gates even on a held gameplay
clock. Submission alone says nothing about covered pixels.

## Coverage

The independent research on the shared branch under
`docs/parity/native-x3-catfish-followers` identified the owners.
The optional `X3ArmorFollowerTests` cases consume private low-WRAM
observations via `XSHARP_TEST_X3_CAPTURES`. They import the fixed pool
once, then compare it against every sample while supplying the player
state and logical visit gates. The separate package tests use
`XSHARP_TEST_MOVIES` for the first pause exit and READY transition.

| Recording | Observations | Occupied part records |
| --- | --- | --- |
| Begin | 1,355 | 2,230 |
| Climbing to body armor | 1,364 | 2,728 |
| Heart Tank | 482 | 964 |
| Neons to Heart Tank | 702 | 1,404 |
| Frost Shield | 5,516 | 11,032 |
| Tornado Fang | 2,036 | 4,072 |

Arms and legs account for all 22,430 occupied records. In 186 records
the active owner has a zero draw gate. The body remains vacant in
these runs. Synthetic cases cover the other masks, activation wrap,
unrelated slots, retained fractions, disabled control and snapshots.
The comparison keys each fixed record to the player generation. A
missing pose or unobserved transfer bit stays unread. This work does
not independently establish every player pose, software queue
priority, renderer order or the full scene.
