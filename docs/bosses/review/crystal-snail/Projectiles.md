# Crystal Snail projectiles and effects

Static X2 USA review. The projectile dispatchers at $00:FACF and $00:FAD4
are separate from the $00:DA97 small object pool.

## Trap ($0B)

$07:BEC7 uses one random pattern per burst and reads the first three
entries of its four-byte record at $06:C634 in reverse order. It stops
at the first allocation failure. The spawn offset is 37 pixels forward.
$02:D9AD rejects center materials at or above $33. $06:DEE8 gives the four
horizontal/upward pairs (256,1024), (512,768), (768,512) and (1280,256).
These are Q8 speeds. The horizontal sign follows the shooter. $00:D919
subtracts 16 from upward speed before moving. Flight lasts up to 240 turns.

$02:DA5D prioritizes floor over either wall on the following turn. The
floor image moves down eight pixels while wall images move away from the
wall by eight. $06:DEDE has combat radii 8,8 and terrain radii 10,10.
The terminal marker of scripts 2 and 3 arrives at age 24.

$02:DA29 tests the player only when $1F55 is clear. A hit issues $08:DBC6
and sets $1F55 to eight. With damage byte zero, contact triggers capture
instead of ordinary recoil. The adapter maps this latch to capture ownership.
$02:DB1E switches to $06:A153, copies the player's position and facing,
then selects group $30 script 1. Its terminal marker requests sound $1D.
$02:DA44 keeps running the terrain sweep during growth. For an unchanged
integer Y, $08:CD85 selects a ceiling probe for positive retained upward
speed. A rising shard can therefore initiate a bounce at the same height
where a descending shard holds immediately. The tests straddle zero speed.
Airborne crystals fall with acceleration 64 and bounce twice, each time
halving the reversed vertical speed and requesting a 30-turn shake.
$02:DBB9 checks $0A12 (new mapped button bits at $00:E55C). A nonempty
edge spends one of 50 counts and offsets the crystal one pixel to the
right for that turn. $02:DAF6 also releases on injury or loss of the player.
$02:DBD9 requests up to nine small actors $2B with selectors $B4/$B5.
$06:EC08 selects crystal scripts 4 and 5. Their $01:F068 movement is
shared with Crystal Hunter fragments.

## Distortion and smaller effects

$07:BF57 requests projectile $0C. $01:CEAE waits one dispatcher turn
before initializing the pair of 224-row foreground scroll buffers. Its
180-turn propagation uses $06:B7ED and the same expansion algorithm as
Crystal Hunter. The 600-count player slowdown has its own clock in the
boss. $07:BF68 requests small actor $10/$0F for the 90-count ejection.
$07:C021 requests $10/$10 with a velocity opposite shell rotation from
$06:F324. $06:E82B maps those roles to group $2E selectors $0A and $13.

## Coverage

`X2CrystalSnailProjectileTests` checks the dispatch spans, velocity table,
both wall sides, floor impact, grounded and bouncing captures, snapshot
round trip, release edges and interruption. Player capture presentation,
shard order under mixed pool pressure, hardware scroll output and
subpixel differences from recycled slots still require replay evidence.
