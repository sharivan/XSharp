# B450. Zero in X3 Intro with a foreign weapon inventory

## Cartridge controls

`test_x3_zero_equipment.py` combines the stage 00 transfer in
`test_x3_intro_identity`, the prepared page in `test_x3_character_swap`
and the actor entry in `test_x3_player_actions`. These are separate X3
USA CPU passes. The menu and shoulder tests supply their mapped inputs.

* After the transfer, both $0A8E and $1FFF bit 1 select Zero. The
  health byte is 28. $1F4F and $0A56 are both clear. Start enters
  $00:A370 through $00:A2FA. Stage 00 still selects $1F11=4
  (no partner page) at $00:CBB2. The normal Intro carries no weapons.
* With all armor bits set, $00:CD72 selects $00:CDC2 for Zero.
  The only active body is $1878 with part 5, group $4A, image 0,
  attribute $22 at (208, 49). The X branch uses all four armor
  slots. A reserve under the cursor reaches $00:C8A3, which blocks
  its use only for Zero.
* Injecting the eight ownership bits into a prepared menu is a
  separate control. Down can move to offset 2 on either pilot.
  $04:B6E5 preserves Zero's $0C:B580 palette. On return to play
  $00:D632 forces the weapon offset back to zero. The sandbox hides
  X's weapons entirely for the guest pilot as requested in B450.
* During gameplay, $04:AFC6 bypasses both shoulder searches for Zero.
  Give the normal weapon its three slots, then press Shoot with
  each shoulder combination. The first projectile at $10D8 has
  the following ID and subtype.

| Buttons with Shoot | X | Zero |
| --- | --- | --- |
| Neither | 0, 0 | 0, 2 |
| R | 7, 0 | 0, 2 |
| L | 14, 0 | 0, 2 |
| Both | 0, 0 | 0, 2 |

Only the two special shots consume energy. The direct weapon selector
already rejected non-null IDs for Zero in the engine. The shared menu
and the lookup used for dispatch still exposed the underlying inventory.

## Packaged Intro

The baseline reproduced seven visible special rows on the X2 profile
in both slot modes with Crystal Hunter, Bubble Splash, Spin Wheel,
Strike Chain, Speed Burner and both armor abilities. The X1 and X3
controls each exposed their single unlocked row. All four accepted
Start while Zero had the controller.

The active view and selected-weapon lookup now read only the pilot's
weapons. X retains his selection, armor and energy in the existing
session and handoff record. A stale selected ID in a loaded host is
also tested against ordinary and charged dispatch. Shoulder input
during play leaves the buster selected. The Intro itself remains
pausable. In the optional settings page R still initiates the slide
and L returns to equipment after that transition.

The pose is read from the user's mounted or embedded Zero body bank
before any gameplay facing normalization. The X3 native partner
indicator remains visible. The X2 and X1 menus use the corresponding
avatar anchors (208, 33) and (128, 160) from their respective OAM
projections. These two mixed-profile positions are host adaptations.
The tests assemble the seven source pieces independently using the
SNES OBJ renderer and compare the entire composed 256×224 menu.
No device screenshot or private graphics are stored here.

Run `python -B -m unittest test_x3_zero_equipment` from `tools/parity`
and the Release filter `FullyQualifiedName~X3ZeroInventoryTests`
with the private resources mounted.
