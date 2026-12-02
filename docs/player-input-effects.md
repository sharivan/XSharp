# Entity-owned player input effects

`IPlayerInputEffect` is an optional engine contract for effects such as the X2
Pararoid R-5. Content can supply held buttons and fresh presses independently;
it does not need to acquire the player's global `InputLocked` flag.

On each `Player.PushKeys`, the engine reports the original physical input to
live providers, then ORs their ordinary held overlays into the input consumed by
the player. `PlayerInputOverlay.ReplaceInput` allows a scripted scene to replace
both held commands and forced presses. The last live replacement provider in
entity update order wins; additive providers cannot leak commands into that
scene, even when registered later. An empty replacement intentionally holds no
buttons. Removing the owner immediately restores the remaining input providers.
Every provider still receives the original input through `ReadPhysicalInput`.

`Player.PhysicalKeys` preserves the physical/demo commands before these effects.
The native X3 dialogue HUD uses this value, so dialogue can be advanced while the
scene replaces movement commands. `Keys` remains the resulting gameplay input.
The demo input is resolved and recorded earlier in `BaseEngine.OnFrame`,
so enemy-generated input does not replace the user's recorded input. Providers
can use their own serialized physical-input history to distinguish action edges
from held buttons. Dead and removed providers contribute no overlay.

The player combines provider press flags with physical edges for shot, jump and
dash. A forced shot press can fire without a held shot button; it does not start
charging merely because the effect keeps requesting a fresh press. Dash still
requires the selected armor/profile's capability. Providers must update their
press flags once per simulation update and clean up their own state. The R-5
stores its state in a linked controller entity, so its pulse clock and escape
progress survive a save state without adding fields to the older player/body
serialization layouts.

`IOriginalPlayerPoseSource` is a separate optional contract. A game module can
return a revision-specific pose ID for an original game. The X2 player animation
module implements it; the X2 enemy assembly has no reference to that module.
The R-5 uses the original pose offset table when a provider exists. With the
custom player and no provider, its stand-pose attachment anchor remains a visual
adapter and is not presented as exact pose composition.

The general engine combines independent overlays. The original game instead
lets parasites mutate shared forced-input masks in enemy-slot order. Complete
multi-parasite mask interaction is still pending for optional native-fidelity
mode. Physical input, input lock ownership and deterministic save-state replay
are validated independently of that remaining parity work.

Validation: `PlayerInputEffectTests`, `PararoidR5MotionTests`, linked-controller
owner removal checks, and the DX9 `--pararoid-r5` level smoke. The smoke accepts
`--native-player-animation` to exercise the optional pose provider as well.
