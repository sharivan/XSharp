# X2 Flame Stag artwork

The X2 boss package links the existing project sheet
`XSharp/Assets/Sprites/Enemies/Bosses/X2/Flame Stag.png` as
`XSharp.Bosses.X2.Assets.FlameStag.png`. The PNG remains unchanged. Only
the temporary source texture receives extra cuts during precache. There
is no ROM, file or texture access in the animation clock.

## Encounter poses

The comparison used X2 USA SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. Values prefixed with $ are
hexadecimal. Pose indices below are decimal.

| Sequence | Scripts | Assembly | Included poses |
| --- | --- | --- | --- |
| Body | $2F:C17D, group $58 | $0D:9C98 | 0–57 |
| Effect | $2F:C33C, group $59 | $0D:9D76 | 0–42 |

The body and the attached flames share group $58. Selectors 1, 5 and
21 use their own head offsets. Selectors 3, 9, 10 and 19 show body fire.
The stage encounter uses selectors through 22. The remaining selectors
23–26 reference composite preview poses beyond this atlas. The volley,
ground trail and particles use group $59. A cut's hotspot is the actor
origin relative to its trimmed image. It can lie outside the frame.
For example, poses 3 and 4 of the first shot use identical pixels with
different anchors. The default direction is left.

* $2A:B869 and $2A:B86F bind graphics $5E and $5D to the same palette
  set $FA. Its descriptor at $06:858E selects $05:BF00 (body),
  $05:BF20 (orange fire) and $05:BF40 (powered fire). The engine maps
  the background key `5C8BB1` to transparent. The two fire palettes share
  the same five indices. Only the child actors switch to blue, preserving
  the body’s yellow even though it shares RGB `F8D000` with normal fire.
* Decode $5D at $23:9471 and $5E at $23:AE4E using the X2 graphics
  decoder. Use $5D directly for group $58. For group $59, $08:C9B8
  reads $05:A5CB, loading tile index $48 onward from decompressed
  offsets $04A0 for poses 0–18, $0A20 for 19–26 and $0000 for 27–42.
  Empty upload records preserve the current page.
* Compose each frame in reverse OAM order with horizontal and vertical
  tile flags. Trim transparent rows and columns and subtract those margins
  from the origin. Compare opaque colors and transparent holes together.

## Sheet corrections

91 of the 101 cuts matched the sheet directly. Body 47–50 and 54–57
use a half turn. The boot in pose 49 and fist in 50 use different
placement from their upright counterparts. Poses 55–56 shift the lower
sparks. Effect 6 has one piece a pixel below its later position. Effect
27 includes the detached sparks above the base flame. The loader copies
these pieces from the supplied sheet into unused space, then applies the
half turn where required. Entity-level direction and inversion remain
independent of each pose.

`X2FlameStagAtlasTests.EmbeddedCropsAndPivotsMatchAllEncounterAssemblies`
decodes the embedded PNG and runs the actual crop preparation. The
reference is SHA-256
`A8FB2D2DA699BC6F69D991E02570E826000675C3DD14C95D9890577673C556E7`.
In sequence order, append each trimmed width, height, signed hotspot X
and signed hotspot Y, followed by all row-major pixels. Each value is a
little-endian 32-bit integer. Pixels use $00RRGGBB or zero for transparent.
This fingerprint covers native pose geometry and the normal colors. It
does not verify the timing of palette switches, sprite priority or screen
position in a live encounter.
