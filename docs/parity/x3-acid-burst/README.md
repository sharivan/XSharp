# Acid Burst in X3

The Sandbox accepts `XSHARP_WEAPONS=acid_burst` or the X3 set. Equip the X3
arms for the charged pair. The controller requires the optional X3 package.
A standalone X1 host skips both the controller and its effect dependencies.

## Source and implementation

These addresses refer to the local US X3 image with SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. The build reads group 5
from the supplied image, including the assembly table at $0D:8411, transfers
at $05:DE72, palette $42 at $0C:AFA0 and animation at $3F:836B. The four
resident transfers selected by $06:97E9 at $06:998D supply tiles for poses
20–56. Their per-pose transfer lists are empty in the source. The package
contains 57 poses and the 238-byte program. Gameplay reads the package.

| Native routine or data | Behavior |
| --- | --- |
| $04:A412, $04:A4CA, $06:B381 | Limit ordinary records to two. A charged release requires a free weapon field. |
| $04:A55A, $06:B354, $06:B36A | Debit 256 for normal fire, another 256 for charged fire before armor discounts. |
| $00:F817, $00:F844, $00:F86C | Damage columns 7, 16 and 24 for ordinary, charged and fragment records. |
| $01:9143, $06:B893 | Neutral, up, down and horizontal launches use (288,−640), (0,−1280), (0,1280) and (512,−640) in screen subpixels. |
| $02:D6F8, $01:9200, $01:956F | Apply gravity before displacement. Cap the stored vertical speed by changing only the signed high byte. |
| $01:91FC, $04:C0F7, $01:924C | Test the surface and both axes, prefer the wall on simultaneous contact, switch the normal ball to a harmless splash. |
| $01:929A, $01:92D3 | Read the marker before animation advances. Four droplets appear on wall update 7, ceiling update 8 or floor update 21. |
| $06:B8AD, $06:B8C5, $06:B8DD, $06:B8F5 | Three sets of four offsets and speeds. Mirror horizontal speed only. |
| $01:93AC, $01:9402 | Delay droplet contact for ten updates. Alternate terrain checks by global frame parity. |
| $01:946D, $01:962B | Launch the high arc (192,−1280) and low arc (512,−768). Release costs once. |
| $01:9555, $01:95A0 | Reverse horizontal speed on walls or reset the vertical arc on floor and ceiling. Retire at contact five. Each bounce creates its own damaging splash without fragments. |
| $02:DF16, $01:918B, $01:94CD, $01:935B | A submerged muzzle bypasses the second launch. The stationary record lasts 60 updates and requests three bubbles every fourth update through update 20. |
| $01:965B, $02:F35B, $01:F63B | Reuse the 10/0D vapor and the vertical 0C/22 bubble. |

## Verification boundary

`AcidBurstTests` checks the original tables, palette and animation data,
launch directions, arc integration and impact timing. The muted LevelSmoke
scenario `--acid-burst` uses X3/01 and X3/04 with and without the original
object limits. It exercises actual input, ammunition, the two trajectories,
fragment arming and the underwater branch. These checks do not establish
whole-movie parity. Remaining comparisons include simultaneous target and
terrain contacts, effect allocation under saturation, randomized vapor
placement and each enemy's native receiver response.
