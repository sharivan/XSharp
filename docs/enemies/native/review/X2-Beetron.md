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

## Stage 04 drill and jets

The two type 1 slots were updating the waiting clocks without submitting
any sprites. Both now use the existing group $32 assemblies, palette and
pivots. The drill uses poses 12 through 19. The jet uses poses 20 through
29. Both inherit horizontal mirroring from the right-facing placement.
No second collision response or new actor slot accompanies either effect.

* $07:D17F..D1AC releases both draw gates. $07:D5E0 copies only the
  integer coordinates, preserving each small slot's fractions.
* $03:EB98..EBAF consumes a pending selector instead of advancing it on
  that visit. Hidden clocks keep advancing. $00:D859 culls only the draw.
  The [animation graph](../../../parity/native-animation-graph/x2.json)
  records $2F:E762, including the nonzero loops in $09, $0B, $0F and $10.
* $07:D25F and $07:D2A3 switch the vertical jet only on a direction
  change. $07:D32F starts the drill and rotates the exhaust. $07:D359
  selects horizontal thrust and $07:D440 requests recovery.
* $07:D532 releases the jet. Once gravity starts, $07:D5B3 shows the
  drill on odd logic counter values until the remaining link retires.

`X2BeetronThrusterTests` covers imported clocks, the hidden entry,
vertical requests, rotating and horizontal exhaust, drill spin-up,
independent fractions, removal and the falling blink. The body still
uses the existing flight phases. Comparing its windup, recoil and the
rendered overlap of all three assemblies with the same Windows run
remains open.

The actor trace now retains `cell` and `remaining` during tracking.
`test_movie_scene_beetron_x2.py` checks active clocks, poses and draw
requests independently and keeps the historical logical-only records
at their previous partial coverage.
