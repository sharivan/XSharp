# X2 Beetron ($22) flight review

Verified the four ranges in [the terrain receipt](../beetron-terrain-impact-source.json) and followed the related paths in the same supplied X2 revision (SHA-1 637079014421563283CDED6AEAA0604597B2E33C).

* $07:D190 sets vertical acceleration to 8/256. $07:D239 compares whole-pixel coordinates. A target to the left or at least eight rows away keeps vertical tracking active. $07:D62B applies acceleration, moves, limits the stored speed to three pixels and clears it on vertical contact. The engine uses positive Y downward.
* $07:D375 decrements the timer before motion. $00:D974 adds $18/256 and integrates position before the sweep at $07:D38A. Only the clear path limits stored speed to $400/256. The first over-limit step is $408/256 and subsequent clear steps are $418/256.
* On ordinary right-wall contact $07:D3BA reverses the incoming speed. $07:D426 checks for a negative speed before each $00:D93A update. This gives the rebound its duration, including a possible final positive fraction.

The previous adapter tracked at constant speed, clamped before moving, and rebounded at a fixed two pixels. X2BeetronReviewTests.cs covers tracking in both directions, vertical speed and contact, integer gate boundaries, the 119 moving charge updates, expiry and ordinary impacts before and after saturation.

## Stage 04 integration

The camera event requests both linked partners, one slot per dispatch. A
failed second allocation retains the first. $07:D170 waits for contact with
material $33. The X2 collision path preserves that byte for the controller
while treating it as solid. All twelve placed instances in the supplied X2
levels are wall cells in Stage 04, distributed over three columns. The
surrounding lava and spike cells retain their own damage rules.

$07:D5FA temporarily uses the platform descriptor at $06:C932, centered 20
pixels right and 11 above the body with radii 15 and 7. $08:CC7F corrects
contact before movement and $08:CD2E transports a rider by the integer
displacement after the sweep. The deck protects riders from body contact.

$07:D3B8..D425 separates a special wall from ordinary rebound. On the next
visit $07:D47B calls $2A:A800 to replace six maps in the struck column.
The upper and lower caps stay solid. The four intervening cells open.
The timeout route releases the second link, retains horizontal speed,
applies gravity after movement and terminates on the 180th falling visit.

`X2BeetronStageTests` exercises the actual Stage 04 trigger, the six local
map changes, partner pressure, platform edges and displacement, and the
missed-charge route. The existing review and import tests remain active.
The complete visual sequence, fragments and rendered frame timing still
need a Windows comparison.
