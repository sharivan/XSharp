# Crystal Snail detached shell

The X2 USA shell is a separate projectile, `$0D`. The body at
`$07:BF9D` allocates a slot through `$00:DB1C`, saves its address at
`$1F56` and copies the facing and integer position. The projectile dispatch
table at `$00:FA37` selects `$00:FAD9` and then `$02:DC2D`. The owner's
`$07:C090` tests the projectile's `+$2B` floor bit directly. A single
floor contact can therefore satisfy the position check during a rebound.

## Dispatch

Velocities below use units of 1/256 pixel per update and positive Y is up.

| Address | Action |
| --- | --- |
| `$02:DC38` | Two HP, resistance row zero, group `$2E`, selector `$14`, gravity 64. The shell starts with horizontal velocity +1024 facing left or −1024 facing right. Initialization has no movement. |
| `$02:DCAA` | Slide horizontally. A preceding wall contact requests sound `$73` and horizontal shake via `$08:DF87` for 30 updates. Set horizontal speed 256 away from the wall, upward 1024 and three floor contacts. Move only X on this dispatch. |
| `$02:DCDE` | Each floor contact requests `$73` and selector `$15`. On the third contact stop before motion. Otherwise take the negated upward speed minus 512, replacing a negative result with 256. A side contact reverses X with another `$73`. Apply gravity before movement and limit only the falling high byte to −5 afterward. |
| `$02:DCDD` | Rest. The outer dispatch still resolves player, weapons and terrain. |
| `$02:DD2C` | A new kick selects `$14`, requests `$73`, sets three floor contacts and launches with X ±512 according to the player's recorded facing and upward 1536. Gravity and motion resume on the next visit. |

The two poses are static `$2C` and `$2D` at `$2F:CB2E` and `$2F:CB33`.
Orientation stays fixed as the shell rebounds.

## Contact

The upper box from `$06:DF17` is centered at (+2,−2) facing left with
half extents (18,19). Its terrain half uses inset 5 and the actor sets
`+$2F` to 2 to suppress the four-pixel floor lookahead until
the first landing. Flat tile `$3B` dispatches to `$08:D242`, which clears
`+$2F` at `$08:D265`. The next two descents therefore sample four pixels
lower, and the floor bit remains set at rest. `$08:CC7F`
pushes the player before the kick check. `$02:DD65` temporarily substitutes
`$06:DF21`, moving the center down six pixels. For a second overlap, the
unsigned comparison of the horizontal velocity high byte plus two against
four accepts speeds below −512 or at least +512. A kick latches player
facing and arms a 30-visit cooldown. Row zero at `$06:F456` reflects shots.

`X2CrystalSnailShellTests` pins the ROM program and both descriptors,
checks the two wall directions, contact timing, three bounces, kick thresholds
and a save round trip on the first floor contact. The slot exhaustion
fallback uses a virtual motion controller so retrieval still has a target.
The original simply skips the pointer write on allocation failure. Exact
player obstruction flags, unusual corner contacts and live slot contention
need a reference trace before claiming complete encounter parity.
