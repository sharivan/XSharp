# X2 Crash Roader review

Event $65, packet `x2/65-roader`, USA SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. Reviewed statically against the supplied image and the existing nine-frame sheet.

- $2A:DD32–DDBF sets four HP, contact damage two and response row one. It retains the initial graphics direction, ignores placement variants and never aims at X. $00:D813 culls without breaking. The unmasked center collision code at or above $33 instead enters destruction.
- $2A:DDC0–DE79 and $00:D919/D93A/D98D integrate gravity of 64 subpixels per update. The drive adds 16 horizontal subpixels **before** movement and clamps stored magnitude to 640 **after** movement. A wall takes priority over floor contact and starts a vertical kick at 1024. Reversal occurs when upward speed becomes negative. A ceiling clears ascent. Only a floor starts the two recovery animations.
- $06:DC13 and $08:CD5E supply separate damage and terrain boxes. Group $9B at $2F:BC1B uses selectors 1–4 for the body. State changes read the end flag before advancing the new cursor on the same update. Neither the $10/$2B dust request nor the four death parts are damaging shots.
- $2A:DE7A–DEDC, $01:F068 and $06:EDD4 select four fragments in descending order. Each has its own pair of velocity draws, slot parity and single-frame loop. Allocation failure ends the burst.

`X2CrashRoaderReviewTests` covers both drive directions through speed saturation, wall and floor priority, the jump arc, apex, ceiling, landing markers, slope sampling, center destruction and fragment requests. These are source-based regressions, with no captured gameplay comparison.

## Stage palette

The [actor header](../../../parity/native-actor-headers/x2.json) selects group
$9B and resource $9F. The existing indexed image matches the 15 opaque colors
of program $013C at $05:C360. The stage also loads the same object with
[program $016E](../../../parity/native-object-programs/x2.json), whose first
opaque color at $05:F4C2 is RGB (232, 72, 24) instead of (24, 32, 24).
Keep the source palette while indexing the sheet. Select the resident row
for the body and the four fragments when they spawn.

| Stage | Object sets | OBJ bank | Program |
| --- | --- | --- | --- |
| 07 | 01, 02, 03, 04, 09 | 5 | $016E |
| 07 | 08 | 7 | $013C |
| 09 | 03, 04 | 4 | $016E |
| 09 | 05, 06, 07 | 5 | $016E |

`X2CrashRoaderPaletteTests` checks all eleven bindings, two unbound
controls, the separate 32-byte row, a damage flash and the return to
the selected colors. The build derives the row under the intermediate
output folder. The source sheet and its metadata remain unchanged.

The initial direction uses the engine's default left-facing placement.
Special terrain, moving platforms, wheel dust, the exact death tick and
slot contention remain open. The engine handles weapons, explosions and
drops with Crystal Hunter enabled for row one. The burst occurs at break
time. Final CGRAM composition and whole-scene parity need live comparison.
