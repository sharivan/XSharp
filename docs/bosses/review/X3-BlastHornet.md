# Blast Hornet body (X3 event $53)

The supplied revision has SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. The event points to $39:9BA9. $06:E428 identifies assembly $52 and receiver $12. The controller consumes one explicit input per body update. Positions and velocities use positive Y downward. The vertical velocity stored during the entry pose and orbit is deliberately different from the displacement during those states.

## Reviewed behavior

* $39:9C74..9D2F tests the stage and player gates, waits on loading, and takes the facing from the placement before moving to the camera offset (208, -32). $39:A245 attempts effect $1D once. The body starts its delay even without a slot.
* $39:9D30..9DF5 uses a 60-update delay, 18 direct movements at six pixels down and 43 movements with upward acceleration of 64/256, then a transition without motion. The 20-count pause tests for zero before decrementing. After the two introductory markers, every second update adds one point. The interval after point 32 releases the player.
* $04:B967 and $04:B94A read assembly $52 via $3F:80F6. Selector records at $3F:B041 give the marker offsets and loop lengths. The current marker is tested before advancing the script. Selector 6 loops just its last record. The release bits on selectors 5 and 10 last three updates. State changes keep a single release from allocating repeatedly.
* $39:9E80..9FEA and $39:A160 move the body using the low bytes of the integer coordinates, preserving fractions. Orbit rolls happen only at indices 16 and 144. $04:D308/D323, $06:B42C and $06:E18E select the doubled dive vector and the normal return vector. The return target omits the orbit's eight-pixel adjustment. Each component stops independently for a target difference from -2 through +1. $39:A299 changes the follow-up below 20 HP.
* $39:9FEB..A0D6 and $39:A1A1..A298 issue projectile $21 requests. A volley makes five attempts. The tracker gets one attempt and the bee count decrements only for successful allocations. The child dispatcher at $08:A0D7 distinguishes the three requests. $08:A347, $08:A367, $08:A50E and $08:A527 explain the parent's completion inputs. A tracker termination before the first bee still allows that first bee.
* $39:9E4D and $39:A0D7..A15F separate lethal contact, velocity reset, accelerated fall, floor contact, a 30-update countdown which starts on contact, external defeat effects and a single removal.

## Caller responsibilities and limits

The input supplies the logic counter, random byte on demand, current stage and loading flags, resolved contact and corrected origin, net damage, slot availability and child notifications. Use the returned UsedRandom flag to consume a draw. The batch origin is an integer spawn position. FirstArgument identifies the first successfully allocated volley or bee when Count is positive. Tracker allocation has no argument. ReturnedBees counts retirements since the previous body update. TrackerFinished combines the two terminal tracker flags for the body decision.

This standalone controller does not register an encounter, run the child AI, resolve weapon immunities or special interruptions, or drive the room, audio, graphics or defeat effects. The host must determine the active-volley gate. Animation tracks control markers, not displayed poses. Save/load, host ordering, terrain and live parity remain unverified.

## Regression evidence

X3BlastHornetControlTests covers adjacent entry and fill states, both orbit decisions, fixed-point velocity and return bounds, the 19/20 HP split, full and partially available pools, tracker completion, and single removal. These are deterministic body tests. No runtime capture or whole-fight comparison was made.

| Start | Length in bytes | SHA-256 |
| --- | ---: | --- |
| 399BA9 | 1790 | C0A8ECF71AEFC603425EDEEAA6051D05C8777C79F31F70E025B7599747B37051 |
| 06EAE5 | 384 | 504B6F6917A699404EEC537496DCA00288B99B35C3CB8F5EE033B3F73D3135D9 |
| 3FB041 | 396 | 64FDAE61C172536485667FAB7B4E1A3F4C997414D4A9BEEFFC52083BF7AB9B12 |
| 08A0D7 | 1160 | F62D5CC5F300822D9784BAC01010B059FBA7575A89E594E30E518F8DAC0EDDFB |
