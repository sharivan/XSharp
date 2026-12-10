# Pause settings feedback

The lateral settings menu uses the equipment menu's native cursor sound when
Up/Down actually changes the selection. Shot/Jump activation uses the same
command as X's capsule arm-raise celebration. The original audio catalog also
labels that shared cue as stage exit confirmation; it is the same sound asset.

| Menu profile | Common-bank cursor | Common-bank confirmation |
| --- | --- | --- |
| X1 | `2C` | `2D` |
| X2 | `1C` | `1D` |
| X3 | `1C` | `1D` |
| Custom | Current game's pair | Current game's pair |

The menu profile determines the native bank independently of the current level
or equipped player. Custom presentation falls back to `CurrentGame`. No unrelated
X2/X3 bank is requested by the Penguin Demo's X1 menu. Settings prepare their
common bank in `PrecachePauseSettings`; navigation/activation only requests
prepared audio. Optional missing native assets retain the existing silent,
auditable playback behavior.

Slides, idle frames and keys received while capturing a binding do not request
additional navigation/activation cues. Distinct menu presses are not deduplicated
using gameplay `FrameCounter`, because gameplay is stationary during pause.
Existing pause music attenuation, non-music cancellation and resume buffering
are unchanged.

The mappings reuse the reviewed native equipment controllers
(`X1PauseMenuController`, `X2PauseMenuController`, `X3PauseMenuController`) and the
existing celebration call sites in `X1CapsulePlayerScene`,
`X2CapsulePlayerScene` and `ArmorCapsule`. No new emulator session or inferred
replacement sound was needed.

Regression tests exercise all three profiles, the custom fallback, slide/capture
input isolation and actual complete-host requests. The native settings reset
smoke additionally checks both commands, the source bank, no looping or gameplay
frame deduplication, and an unchanged prepared-sound count during interaction.
Its channels remain muted for automated testing.
