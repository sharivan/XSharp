# X3 stage 11 · the last open port

What remains visible when the selected attachment uses the wrong closing
list? A [CPU walk](../native-kurageil-ports/README.md) found that selector
6 does not touch the already open lower-right port. In the original
renderer, returning those 30 words to idle changes 677 pixels on 32 of the
71 images. [The controller comparison](../native-kurageil-cleanup/README.md)
documents the corresponding XSharp policy. The pixel count comes from two
paths in the original renderer.

## Controlled power-on trial

Use the X3 USA image and CX4 identified by the [paired receipt](paired.json).
Each route starts from power-on, with the first advance numbered 1. There is
no recording or imported state. Input is scripted. The route and lethal
hit are interventions, so this result establishes no complete scene.

| Advance | Input or observation |
|---:|---|
| 636, 720 | Press Start on each of these single advances. |
| 828 | At the first `$00:9ABC` supply stage 11 decimal, `$1FAF=1`, checkpoint 2 and set bit 4 of `$1FD8`. |
| 1230–2023 | Hold Right. Hold A as well on 1994–2023. |
| 1368 | First active event `$4A` in the watched body slot, at `$0D18`. |
| 1878–1944 | The fill starts with counter 2, reaches 32 HP on 1942 and changes mode from 0 to 2 on 1944. |
| 1944–1992 | The first choice timer holds at 30. X remains at action `$1E`, step 4 with `$0A7B=80` in hex. The 48 advances after 1944 do not decrement the timer. |
| 1993–2022 | The first decrement gives 29 on 1993. On selection, `$3C:B99D` sees X at (4700,687), body at (4629,536) with 32 HP. Port 5 requests selector 3 and queues 92 bytes. |
| 2023 | The copied reader performs six runs to 34 VRAM words. Exactly 30 change. |
| 2024 | Before `$3C:B949` supply one HP and an overlapping normal pellet in free slot `$10D8`. The scan enters `$04:CF5C`, then `$3C:B971` sets defeat mode. At `$3C:BEAC` the child has X register 5 and accumulator 6. |
| 2025 | All six runs from the 62-byte cleanup leave the lower-right page unchanged. The control alone now restores exactly 30 differing words in VRAM from the idle page saved at the end of 2022. |
| 2055–2056 | The defeat timer reaches zero on 2055. `$3C:BC04` enters the transition on 2056. The mask alternation continues through the sampled end on 2090. |

At `$7E:22BC` each recorded header has `VMAIN=80` in hex. The check
joins X minus 4, destination, byte count and the hash of VRAM
`$B000..B7FF` to the CPU record before each transfer. It checks the
last page at `$7E:22CA`. The reported page is 2,048 bytes. Queue
sizes include the four-byte headers. The activation wait is an
observation on this route. The current probe does not identify its cause.

## Why only alternating images change

The [NMI reader](../native-code/x3/x3-interrupts.md) takes the previous
step's main and sub mirrors at `$7E:2336` and `$7E:233B` for stores to
`$212C` and `$212D`. The [actor](../native-code/x3/x3-actor-4a.md)
later toggles bit 1 of both mirrors at `$3C:BBEC` and `$3C:BBF4`.

| Advance | Published masks | End mirrors | Result |
|---:|---|---|---|
| 2025 | `17 / 13` | `15 / 11` | The intervention follows this image. |
| 2026 | `15 / 11` | `17 / 13` | BG2 disabled, images equal. |
| 2027 | `17 / 13` | `15 / 11` | BG2 enabled, 677 pixels differ. |
| 2028 | `15 / 11` | `17 / 13` | BG2 disabled, images equal. |

Masks are hexadecimal. Every subsequent enabled image through 2089
differs at exactly 677 pixel positions within inclusive bounds x 57–112
and y 30–68 in the 256 × 224 output. The other 39 images agree.
All five domain hashes agree through 2024. Only VRAM differs from 2025
through 2090. After excluding the page hash and the single intervention
marker, all 1,228 observations match across the two routes.

## Reproduce

On Linux, use the original BizHawk 2.11 build with BSNESv115+, Mono, Xvfb,
xauth and Pillow. Run `tools/parity/linux_x3_kurageil.py` with `--observed`
and `--restored` pointing to distinct private directories outside Git.
To capture, use new directories and add `--capture --emulator PATH/EmuHawk.exe
--rom PATH --cx4 PATH`. Omit those four flags to check existing runs.
Use `--write` to regenerate the two public reports after validation.

For each route, normal playback at 100% and paused single advances agree
on every event, memory sample and PNG and RGBA buffer across 2020–2090.
The emulator runs muted, with clock throttle on and frame skip disabled.
Each log has two X11 BadMatch warnings and no Waterbox hash mismatch.
The receipt lists pairs of PNG and RGBA digests in frame order and mask
rows as advance, published main and sub, end main and sub. The template
digest excludes local paths. All images and emulator files stay private.
