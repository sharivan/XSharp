# Weapon gameplay regression checks

## Airborne attachment

The shared player atlas previously used a single collision-box-relative offset
for jump, rise and fall. With the ordinary hitbox this produced `(26,-2)` from
the player's origin, independent of the displayed firing pose. The shared atlas
uses X2 gun poses: jump frames use `(25,-6)` / `(25,-8)`, rise `(25,-8)` and
fall `(25,-8)` / `(25,-6)`. Wall-jump firing uses `(19,-2)` / `(15,-5)`.
Left-facing X mirrors the horizontal offset. Source pairs are retained in
`X2/BusterAnimationData.cs` from the reviewed gun-placement routine01892B.

`Player.FiringGunOrigin` supplies ordinary buster and special weapons through
one attachment path. The native X3 adapter uses the same shared-atlas attachment
at creation and during an anchored semi/full charge, while its device-free
controller retains native placement when no host override is supplied.
Custom player sprite sheets retain their existing attachment behavior. Native
arm-action controllers and the optional original X2 buster retain their reviewed
placement rather than receiving a second offset.

## Charged Speed Burner exit

X2 `08:AD8F` sets the horizontal control magnitude5C to0475. Ground support loss
returns throughBA25; airborne recovery throughBA79. Neither transition resets5C.
The native56 recovery at08:9DD2 has a separate eight-update stop before returning
to fall control. This adapter correction retains the burning magnitude for air
control and its outgoing horizontal velocity; exact56 recovery timing remains
separate fidelity work. Ground recovery and interruptions still restore ordinary
movement; landing remains responsible for resetting air control.

## Strike Chain firing pose

X2 `08:C43E..C451` checks selected weapon0C, a live player shot count35 and
ownership flag1F35, then synthesizes Shot in3B. Ordinary019855 and charged01A6DB
set1F35; cleanup019A38 /01A8A5 clears it. This retains the firing pose for the
attached action, including the charged chain's longer extension/return.

`IPlayerFiringPoseSource` expresses this lifetime without forcing another shot
or tying every projectile's lifetime to the player's animation. Strike Chain
implements it in both modes; independent Spin Wheel, ordinary Speed Burner and
ordinary Crystal Hunter projectiles do not. Charged Speed Burner already owns
its dash pose. The existing arm-buster actions retain their separate pose clocks.
Future attached/continuous weapons should declare the same ownership contract
when their own source review calls for it.

## Selection, palette and weapon HUD

L+R selects the buster when the buttons are pressed together or the second is
pressed while the first is held. Holding both does not repeatedly cycle inventory.
Switching weapons immediately publishes its prepared player palette, including
while gameplay is frozen. Previously cancellation restored the old palette
before the selected weapon ID changed. The regular charge/highlight policy and
active action palette effects continue to operate after selection.

`WeaponEnergyHUD` is a gameplay HUD entity paired with the health HUD. It displays
the selected usable weapon in28 segments, including a completely empty meter at
zero energy, and hides for buster. Fractional native resources use their displayed
whole-point amount; arbitrary custom capacities are scaled safely. No new required
BaseEngine snapshot field is added. Its resource dependency is precached before
gameplay, and the existing entity serializer preserves it.

## Pause/Break

The desktop host translates WM_KEYDOWN for Pause and Ctrl+Break into one console
binding pulse. It does not depend on receiving WM_KEYUP or DirectInput clearing
Pause, and suppresses repeated key-down messages. DirectInput polling does not
deliver the same desktop Pause a second time. Rebinding/unbinding `pause` still
works; this remains independent of the gameplay Start pause menu.

## Validation

The engine suite passed6672 tests with34 existing skips. New cases cover the
air attachment poses in both directions, Speed Burner retention over subsequent
physics updates, shoulder chords, fractional HUD values, immediate palette
selection, attached-action pose lifetime and Pause presses without releases.

Muted hidden Direct3D9 host runs of Speed Burner and Strike Chain passed ordinary
and charged firing, contacts and existing full-state/BK2 continuation checks with
unchanged asset caches. All four available native special-weapon player palettes
were bound and their rendered captures inspected. The weapon meter displayed
half energy and disappeared on buster. The charged chain retained `Shooting`
through its action. A private-desktop WinForms test passed36 message/binding checks,
including six consecutive Pause presses and suppression of their repeats.

These are engine regression and rendering checks; they are not a claim of full
frame-by-frame equivalence with a BizHawk movie or a physical keyboard test.
