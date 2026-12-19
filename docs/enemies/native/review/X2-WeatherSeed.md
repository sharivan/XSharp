# X2 WeatherSeed

Reviewed object 24 against the supplied X2 USA revision `637079014421563283CDED6AEAA0604597B2E33C` (packet `x2/24-object-24`).

* Sky Farmer selects the seed at $02:BD0F..BD22. Applied weather 3 selects Rightod and the other admitted branch selects Sabottein. The carrier owns the position until $02:BFAB releases the seed.
* $02:C024..C092 initializes 3 HP, 1 contact damage and a fixed pose. The carrier's table at $2F:B78D selects assembly 20 for rain and 21 otherwise. The attached handler returns without movement.
* $02:C093..C0B5 reloads vertical speed on every released update because the release step stays zero. $00:D98D converts the initial four pixels down plus a quarter pixel of gravity into a repeated 4.25-pixel step. $06:C9E6 supplies a seven-pixel damage radius and a separate floor probe at Y + 9, X and X ± 1. $08:CDE4 and $08:D14E allow slopes only at the center. A nonzero floor flag suppresses the usual lookahead.
* $02:C0B6..C116 queues sound 2C before the allocation checks. The child inherits integer coordinates and shares a four-creature limit across both types. The capsule retires even when allocation fails. Breaking it before impact does not hatch a creature.

`X2WeatherSeedReviewTests.cs` covers carry and release, both poses, repeated speed, impact timing, cue order, integer inheritance, terrain edges, the fifth impact with pending spawns, and destruction before release.

The host supplies the sampled weather. Counting living and pending hatchlings approximates $1F5D. Native debris, failure explosions, slot recycling, special tile effects, weapon reactions and exact scheduler timing remain unverified. No whole-scene parity claim.
