# Crystal Snail animation and pose mapping

The optional X2 module embeds the existing `Crystal Snail.png` from the XSharp
boss sheets. It prepares six additional crops on the temporary texture.
No ROM or separate sprite package is needed by the running encounter.

## Reference

Supplied X2 USA image, SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.
Addresses and group numbers use hexadecimal. Pose indices and counts are decimal.

| Group | Animation table | Selectors | Assembly table | Graphics | Atlas |
| --- | --- | ---: | --- | --- | --- |
| $2E | $2F:C978 | 25 | $0D:9002 | $1F:C1B9 | Body 0â€“47 |
| $2F | $2F:CB38 | 3 | $0D:9095 | $1F:D656 | Body 48â€“51 |
| $30 | $2F:CB5C | 6 | $0D:90A1 | $1F:DB7B | Shot 0â€“19 |

The $2E assembly table includes one additional entry (48) which none of
its selectors address. The body and loose shell use $05:B640. Crystals and
the trail in selector 19 use $05:B660. The indexed sheet combines both sets
of visible colors. Both original sheet backgrounds fall outside this palette.

Each selector starts at a relative word offset. Follow duration, flags,
pose triples until flag $80. Read the signed word immediately after the
last triple relative to that word's address. The resulting loops in this
set repeat the whole selector or hold its final pose. Selectors 22â€“24 of
$2E share tails with other selectors. For example, 22 starts six steps into
6, moving the marker from age 60 to 4. The shell selector 1 alternates
frames 50 and 51 every two updates until the terminal step at age 4.
The rotating source uses the same shell art with three different vertical
anchors. The engine rotates the centered source in radians. This omits the
Cx4's partial row transfers and precision effects.

## Assembly check

Decode each LZSS stream as 4bpp, composite the parts from back to front
with their mirror flags, trim transparent edges and preserve the logical
origin. Group $2F stores two 6Ã—6 tile images. The first matches the
centered sheet art at (8,24) after adapting the six-tile pitch to the OBJ
pitch of sixteen. The second image adds exhaust at the lower left. $07:BE6F selects
$A44B in the body paths at $07:B460, $07:B754, $07:B811 and $07:B8A9.
The neighboring $07:BE79 writes $A49C, but no direct call to it was
found in this body routine. Verify any alternating image selection in
a live capture before changing frame 51.

The authored sheet omits the spark beside pose 15, the particles of poses
29â€“31, the intermediate crouch of pose 33 and the first trail of pose 42.
The precache pass reconstructs them using the indexed colors and source
parts. For poses 18, 19, 21, 22 and 44, the assembly reads past the end of
the $1E00-byte $2E resource into the next tile row. The matching visible
parts determine the crop and origin. The sheet supplies the missing pixels.
Their exact runtime tile source remains open.

`X2CrystalSnailAtlasTests` checks each of the 34 selectors over its first
256 ages. A separate digest covers all 72 atlas poses in the order above,
writing width, height, hotspot X, hotspot Y and row-major RGB pixels as
little-endian signed 32-bit words, with zero for transparency. The digest
includes the five sheet-completed poses. Exact Cx4 rotation, palette changes
and full rendered fight parity still require separate validation.
