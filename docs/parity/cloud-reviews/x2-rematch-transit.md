# X2 fortress transporters

## Entrance and room selectors

The [stage 12 return rooms](x2-rematch-rooms.md) supply the ten checkpoint records. Type 1 ID $40 admits one marker per selected camera column. $2A:F185 tests the completion mask before calling $00:DA7D. An available type 0 slot receives ID $0D, the selector and the two integer coordinates. The fractional bytes belong to the recycled slot. The marker retires after a single attempt, even when the stage pool is full. If the bit was set, $2A:A811 requests three columns of six maps directly at that panel. XSharp recognizes the intact panel before writing any cell and preserves unrelated or edited terrain.

The selector indexes $06:E698. Selector 1 opens the hub and tests the combined mask $14. Selectors 2 through 9 correspond to successive bits $01 through $80. The active slot initializes on its first visit. A separate contact test also checks the mask and the player lock. The left and right inclusive contacts are ten pixels from the pad for the sampled standing body. The original rejects eleven pixels. Contact copies the integer coordinates of the pad without resetting the player's fractions. The grounded visit later locks the camera horizontally. Neither visit advances the shaking timer.

The subsequent 24 visits include 23 widening offsets, positive on even logic ticks and negative on odd ticks. The hiding visit preserves the 23rd position. A further 23 visits use a constant displacement of 24. The following visit requests the selected checkpoint. Saturating the small-effect pool suppresses the auxiliary request without delaying that transfer. The [two-pad live route](linux-x2-rematch.md) shows the two independent floor waits, the hiding steps and both requests in BSNES. The [source review](../native-code/x2/x2-additional-checkpoints-12.md) identifies the three distinct event families.

## Coverage

`test_x2_rematch_pad.py` checks the original marker, pad, screen edit and the two slot pools. `X2RematchPadTests` compares live and disabled registration on both sides of the stage boundary. `X2RematchTransitTests` exercises the two actor types, edited panels, an untouched neighbor, both sides of the completion mask, held input, player and slot fractions, camera constraints, clock wrap and release after an unsuccessful reload.

These tests isolate the checkpoint request. The dialogue after the eighth victory is an independent event. The short-slot effect at $2A:F0E4, the position of each slot within the live camera and effect passes and the rendered transition still require a continuous comparison.
