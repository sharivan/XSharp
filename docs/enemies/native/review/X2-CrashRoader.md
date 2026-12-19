# X2 Crash Roader review

Event $65, packet `x2/65-roader`, USA SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. Reviewed statically against the supplied image and the existing nine-frame sheet.

- $2A:DD32–DDBF sets four HP, contact damage two and response row one. It retains the initial graphics direction, ignores placement variants and never aims at X. $00:D813 culls without breaking. The unmasked center collision code at or above $33 instead enters destruction.
- $2A:DDC0–DE79 and $00:D919/D93A/D98D integrate gravity of 64 subpixels per update. The drive adds 16 horizontal subpixels **before** movement and clamps stored magnitude to 640 **after** movement. A wall takes priority over floor contact and starts a vertical kick at 1024. Reversal occurs when upward speed becomes negative. A ceiling clears ascent. Only a floor starts the two recovery animations.
- $06:DC13 and $08:CD5E supply separate damage and terrain boxes. Group $9B at $2F:BC1B uses selectors 1–4 for the body. State changes read the end flag before advancing the new cursor on the same update. Neither the $10/$2B dust request nor the four death parts are damaging shots.
- $2A:DE7A–DEDC, $01:F068 and $06:EDD4 select four fragments in descending order. Each has its own pair of velocity draws, slot parity and single-frame loop. Allocation failure ends the burst.

`X2CrashRoaderReviewTests` covers both drive directions through speed saturation, wall and floor priority, the jump arc, apex, ceiling, landing markers, slope sampling, center destruction and fragment requests. These are source-based regressions, with no captured gameplay comparison.

The initial direction uses the engine's default left-facing placement. Stage graphics flags, special terrain and moving platforms remain unverified. Wheel dust is omitted. The existing engine handles weapons, explosion and drops, with Crystal Hunter enabled for row one. The burst is requested at break time rather than on a later native death dispatch. Original death scheduling, slot contention, visuals and whole-scene parity remain open.
