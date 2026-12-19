# X1 Armor Soldier boarding

Source evidence comes from the USA 1.0 event 2F span in
[the ride armor record](../../../objects/x1-ride-armor-source.json).

- At $83:C704 the alert test adds 96 to the difference between the two
  integer X coordinates and compares the unsigned word with 192. The
  resulting interval includes -96 and excludes +96. The timer starts
  once and counts down on subsequent updates even if X leaves the range.
- At $83:C746 the jump faces right on integer X equality. The entry clears
  floor contact. After launch, the call to $83:CAF8 that checks for an
  occupied vehicle is gated by landing at $83:C777. Checking it in flight
  previously interrupted the jump and left the gunner airborne.

`X1ArmorSoldierReviewTests.cs` covers both ends of the alert interval,
the 60-update delay, integer jump facing, launch motion and theft between
takeoff and landing. The separate [gunner review](X1-ArmorSoldierPilot.md)
covers the shared foot-gunner code. These tests use the engine's existing
floor and vehicle adapters. Exact collision timing in a stage remains open.
