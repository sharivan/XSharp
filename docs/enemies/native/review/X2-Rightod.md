# X2 Rightod

Event $27, packet `x2/27-object-27`, local X2 revision SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.

## Reviewed rules

- $02:C0F1 copies integer impact coordinates from the capsule. $02:C161 initializes one HP, zero contact damage, resistance row 2 and the closed box at $06:CA2E. The Crystal Hunter entry at $06:F4A9 reflects. The active boxes at $06:CA1A and CA24 share a terrain box.
- $02:C203 waits while weather $1F53 equals 2. The opening marker occurs after 55 animation advances. Weather 3 charges the flying body. The other active settings discharge it. A dormant weather change returns the uncharged body to the ground. The host supplies the applied weather, defaulting to rain as selected by Sky Farmer at $02:BD18.
- $02:C24A tests X against [$0B88,$12F0) between transformations. It checks for player overlap before moving and aims immediately, then every fifteen updates. $08:DD6A selects one of 32 sectors. $02:C59A subtracts the arithmetic quarter of each signed component. Leaving the corridor starts upward escape.
- $02:C386 attaches to the player. $02:C5B9 counts twenty direction changes per 128-update window, skipping the expiry update. $02:C47B throws the body opposite the player's facing, then adds gravity after sixteen movements. The grounded recovery includes a sixty-update delay. No beam or generic input lock is issued by these routines.
- $06:A399 selects family $2D. All twelve script addresses, durations, markers, frame indices and loop destinations were checked against $2F:B78D. The folded velocity table was checked against all 32 entries at $06:F324.

## Coverage and limits

`X2RightodReview` covers opening, the corridor boundaries, direction rounding, reaiming through a form change, attachment, escape input, throw, recovery, flat ground and the harmless one-HP spawn. The tests require no live ROM.

The adapter uses engine overlap and directional edges. It uses the first player-pose offset from $06:CA38 until an original X2 player assembly index is available. It does not emulate the scene's global movement restriction, lightning receiver, population byte, special terrain on reentry, native destruction effects or full combat tables. The host owns weather changes. This is a static review with no scene or frame parity claim.
