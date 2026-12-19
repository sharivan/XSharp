# X2 Road Rider

Event 47 in `x2/47-object-47` was checked against the supplied X2 USA source (SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`). Stage 07 has three standard placements and one rear entry at (4463, 4950). The import boundary maps bit 7 to `EnterFromBehind`.

- $02:A873–A916 rejects another active rider, sets 8 HP, contact damage 2 and resistance row 2 ($06:F4A2). The rear entry moves 256 pixels to the player's side and starts at three pixels per update. Equality selects the right-side entry.
- $02:A917–AA72 and $02:A381–A3C9 dispatch ground drive, ascent and fall using prior contact flags. Flat drive and falling integrate before clamping speed. $02:A4CA–A5E2 reads the slope-dependent limits at $06:B2FC. $06:B2EE separates the damage and movement boxes. $2F:B46F and $2F:B474 loop assembly frames 0 and 2.
- $02:A954 consumes the previous lateral flags and takes the same break path as a lethal hit. The auxiliary spawns at $02:AA2B and $02:A82B use the effects pool. No hostile horizontal projectile was found in this controller.

`X2RoadRider` tests cover import, duplicate rejection, side selection, signed speed boundaries, pose changes at a crest, air movement, deferred landing and wall contact, and resistance columns. These are source-derived cases. No live trace was used.

The implementation covers the unmounted speed column. Ride Chaser mode and boost inputs, effect pool exhaustion, exhaust, dust, the debris sequence and the native drop row remain open. Break uses the engine explosion and drop path. Slope transitions, CX4 launch rounding, special surfaces, slot ordering and whole-scene timing still need capture comparison.
