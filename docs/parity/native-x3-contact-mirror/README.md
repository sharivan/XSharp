# X3 contact offsets and Earth Commander arcs

[Movie controls](movie.md) · [Per-field differences](comparison.json) · [CPU tests](../../../tools/parity/test_x3_mirror_contacts.py) · [Managed fixture](../../../tools/parity/native_x3_contact_mirror.py)

The rotating pair disagrees on **24 of 42 player contact attempts**
after submission. The direction flags and the vertical centers agree.
The first horizontal center is already on opposite sides at initialization.
That persists after the orientation changes on the first active visit.

## Reproduce the side change

Break the rotor with the player 40 pixels to the left of the owner.
Follow the second arc (`$81`). After one active visit, bit 6 is clear,
both sides put the center 12 pixels above the origin and both use
half-extents (12,12). The cartridge places the horizontal center at
+12 and the managed box at −12. At t3 a player center 30 pixels to the
left touches only the managed rectangle. At t7 the opposite edge, 30
pixels to the right, touches only the native rectangle. Both request
three at the shared center and neither requests damage one pixel past
the outer edges.

The X offsets below are relative to the projected child origin.
The first column is the player's side before rotor loss. The two bits
are the body and child horizontal attributes after the first active
visit. Contact columns list the tested offsets that request damage.

| Player | Variant | Body | Child | Native / managed center X | Native contacts | Managed contacts | Changed |
| --- | --- | ---: | ---: | --- | --- | --- | ---: |
| left | 80 | 1 | 1 | -16 / 16 | -38, -16, 0 | 0, 16, 38 | 4 |
| left | 81 | 1 | 0 | 12 / -12 | 0, 12, 30 | -30, -12, 0 | 4 |
| same | 80 | 0 | 0 | 16 / -16 | 0, 16, 38 | -38, -16, 0 | 4 |
| same | 81 | 0 | 1 | -12 / 12 | -30, -12, 0 | 0, 12, 30 | 4 |
| right | 80 | 0 | 0 | 16 / -16 | 0, 16, 38 | -38, -16, 0 | 4 |
| right | 81 | 0 | 1 | -12 / 12 | -30, -12, 0 | 0, 12, 30 | 4 |

## Native path and scope

- [Rotor loss and allocation](../native-code/x3/x3-actor-earth-commander.md) enter at `$07:9C54`
  (file `$039C54`) with A8, X16, DBR `$06` and D `$0D18`. The fixture
  supplies the loss decision. `$02:E13F` sets bit 6 for a nonnegative
  wrapped player X difference. `$07:9C5C` reverses it. The real allocator
  receives two requests in order, even if the first fails. A single free
  slot gets `$80`. Each child saves D at +`$3E`. The even child reverses
  horizontal facing immediately. The odd child copies it.
- [Child initialization](../native-code/x3/x3-pool-f8d8-04.md)
  enters `$04:EC1E` (file `$026C1E`) with byte widths. t0 initializes the
  pose index at two and the countdown at five. `$04:ECDA` flips bit 7
  only for `$81`. `$04:ED33` doubles +`$0B` in A16, then truncates in X8.
  The words at `$06:D157` and `$06:D159` select `$06:D15F` and `$06:D173`.
  Their first bytes are positive 16 and 12, respectively. The first
  active dispatch enters `$04:EC79` and reverses bit 6 because +`$38`
  holds the owner's attributes with that bit inverted. The next visits
  keep a fixed owner. A countdown of zero advances the pose and reloads
  six, preserving the descriptor selected by the variant.
- [Player gate](../native-code/x3/x3-actor-crablaster.md)
  `$04:CB31` requires the previous submission and checks vehicle and
  inhibition bytes. The test holds those gates open from t2. It uses
  the native projection through `$04:ED4F` with a stationary parent record
  and +1 upward speed, then supplies the display flag. The only pose hook
  is `$04:B967`. Camera, animation advance and OAM are outside the test.
- [Rectangle comparison](../native-code/x3/x3-buster-hit.md)
  `$04:CC5C` (file `$024C5C`) negates a signed X offset for bit 6 and
  a signed Y offset for bit 7. The point controls supply a zero-sized
  peer. The player controls instead use `$06:B404` (file `$033404`),
  center (0,−1) and half-extents (6,14). A set carry at `$04:CB54`
  reaches the player branch `$04:CB56`. We record the nominal +`$26`
  amount before the damage service. The managed target logs the same
  kind of attempt and declines the damage. Neither column measures HP.

## Managed path

The fixture calls the existing X3 enemy integration setup, enables original
projectile slots, breaks the rotor and steps each spawned arc with the owner
held fixed. [EarthCommanderArc](../../../XSharp.Enemies.X3/Enemies/Functional/EarthCommanderParts.cs)
selects a negative local X center. A left-facing sprite retains that sign.
[The existing arc test](../../../XSharp.Tests/X3EarthCommanderReviewTests.cs)
explicitly checks the right edge at the origin for that direction.
Compare the local box with the positive cartridge displacement before
changing the facing logic. Keep the odd child's vertical inversion and
the shared inclusive overlap test. This comparison covers the rotating
pair. It leaves the regular volley and a whole-stage damage outcome open.

## Independent edge controls

For Crablaster (`$06:BDC3`), Meta Capsule (`$06:C079`) and its shot
(`$06:D211`), **12 of 12** manually oriented box rows agree.
Each row checks center, two half-extents, four inclusive edges and the
neighbor one pixel outside each edge. Side bits 0 and 1 select right
and upside down. The second column records the managed default facing
against a supplied left-facing baseline. These controls bypass spawning.

## Regeneration

Run from the XSharp root with the pinned headerless X3 image selected
by `XSHARP_TEST_ROM_X3`. Use the .NET 9 SDK for a fresh engine comparison.
The last command updates the measurements and the source fingerprints.

```sh
python -B tools/parity/native_x3_contact_mirror.py
python -B tools/parity/native_x3_contact_mirror.py --compare-managed
python -B tools/parity/native_x3_contact_mirror.py --compare-managed --write
```

[Native rows](native.csv) and [managed rows](managed.csv) have no header.
Read each line as case name followed by the columns below. Arc request
values are zero or three. For the point checks, one means inclusive overlap.

- Mirror rows use `side, defaultLeft, cx, cy, rx, ry, left, outsideLeft, right, outsideRight, upper, outsideUpper, lower, outsideLower`.
- Arc rows use `visit, bodyRight, childRight, inverted, variant, cx, cy, rx, ry, pointLeft, minusOne, center, plusOne, pointRight, outsideLeft, outsideRight, playerCX, playerCY, playerRX, playerRY, playerDX, playerDY, request`.
