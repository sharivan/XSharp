# B406 · Campaign exit after eight rematches

The [CPU study](b406-rematch-continuation.md) takes the last boss through
the hub, a password display and a second selector visit. The Release
regression exercises the host separately. Before this change the
post-fade manager had already constructed another player while the
original was waiting for a button on the password screen.

## Reproduction

Run the following after restoring the solution.

```sh
dotnet test XSharp.Tests -c Release --filter 'FullyQualifiedName~X2RematchHubTests|FullyQualifiedName~X2RematchReturnTests'
```

The hub test uses the packaged stage, installs the prior mask BF and
enters room 8. It explicitly delivers the final defeat notification and
supplies the independently measured hub phase and seed. This isolates
the handoff from damage and firing decisions. It checks both a normal
campaign and the initial map selection with eight acquired weapons.
A third run configures an authored map and renders the display using the
memory target before allowing the authored destination to take priority.

The display uses the current buttons, takes one random draw and yields
to the existing X2 selector. Its five snapshot checks cover both menus
and the departure. All six digit grids come from CPU examples with
different tank flags, parts and random draws. Holding Start throughout
the transition does not select the next stage. The first available
confirmation accepts the lower-center destination. During map travel a
press stops the scroll and the next press confirms it.

The native destination is the numbered or titled sibling for stage 5
with variant 4 and checkpoint zero. The mask stays FF. The same session
retains its lives (including zero), Zero parts and completion history.
The eight acquired weapons refill. The original selection stays intact.
The packaged test checks the two stationary beam visits, descent at
eight pixels per visit, standing at (128, 415), the first two Right
inputs and camera (1, 280). The final-stage command is 2B.

## Collecting tanks between selection and return

Before the correction, collecting any of the eight packaged hearts
left the return display unchanged. The selected-inventory control also
kept its first grid after adding two reserves and a heart. A separate
restore across two selections exposed stale reserve bits from the old
handoff.

The campaign now stores the two [live placement masks](b406-rematch-continuation.md#live-tank-collection-before-the-return).
It maps unique native X2 events by level, kind and original spawn
position. Meter energy and order remain independent of those flags.
Restoring a saved inventory takes precedence over the original selection.
On old saves, loading a known placement can recover its bit. The
original handoff supplies missing selected reserve flags only if it is
available and the save contains the corresponding initial meters.
Without those sources, order alone cannot reconstruct a placement.

`X2RematchTankTests` uses all eight packaged levels and checks the four
grids in the live CPU control, duplicate keys, aliases after a map
change, retained energy, ambiguous events and invalid masks. In both
slot modes `X2SubTankClaimsThePlacementOnlyWhenTheNextVisitGrantsAMeter`
checks the contact and following update with zero, three and four
previously acquired reserves. A full inventory leaves the bit clear.

## Limits

The text and geometry are an engine presentation. The measurements
cover the display data, controller, cue requests and handoff. They do
not certify artwork, PPU composition, audio samples or host display
duration. Presentation service acknowledgements are synchronous. The
snapshot controls serialize the controller, independently of a complete
host save. The two optional selector capture tests require their own
external reference. The archived host study still describes its older
build and should remain a record of the original failure.
