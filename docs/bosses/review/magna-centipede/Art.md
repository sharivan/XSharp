# Magna Centipede animation and atlas

Source is the supplied X2 USA image, SHA-1
`637079014421563283CDED6AEAA0604597B2E33C`. Addresses and group IDs are
hexadecimal. Selector and pose numbers below are decimal.

| Group | Animation table | Selectors | Assembly table | Body sequence |
| --- | --- | --- | --- | --- |
| $3F | $2F:DD30 | 0 through 50 | $0D:9641 | 0 through 98 |
| $42 | $2F:E037 | 0 and 1 | $0D:97BE | 99 and 100 |

Read each relative selector offset, then duration, flags and pose triples
up to flag $80 inclusive. The trailing signed word is relative to its own
address. All links in these two groups repeat either the entire sequence
or the final step. Flags are preserved including the low bits used by the
grab. For example, selector 20 has flags $02, $04, $46, $10 and $90 at
ages 0, 16, 24, 25 and 40. Selector 6 raises $40 only at age 46.
The corresponding tail selector 34 has a different marker track.

## Static assembly comparison

The normal art uses the $21:CA31 LZSS stream ($1B00 bytes decoded as
4bpp). Its descriptor at $06:FB69 stores the long address and decoded
length. The visible colors match $05:BBE2 through $05:BBFF. For each
24-bit assembly pointer, read the part count and traverse the four-byte
records back to front. Apply signed X and Y offsets, size bit $20, flip
bits $40/$80 and a sixteen-tile pitch. Trim transparent edges and retain
the assembly origin. The unmirrored assembly faces left.

The optional module embeds the existing `Magna Centipede.png`. Precache
removes tail pixels from combined poses on the temporary texture and
assembles the separate tail at the original offsets from eight reusable
parts. The tail shares the body origin even when its cropped hotspot lies
outside the image. Three rotating projectile frames use mirrored cuts.
The runtime needs no ROM.

The active $3F body, shot and tail cuts were checked against the static
assemblies including all visible pixels, transparent gaps and origins.
Unused selector 7 has two poses (14 and 15) missing from the sheet.
Selectors 21 and 22 reference empty tile zero. The atlas uses transparent
placeholders for those cases. The two $42 source images come from the
bottom-left of the sheet, with and without the tail. The untrimmed inputs are
40 by 56 with two empty top rows. Frames 101 through 222 follow page
$0B with a (7,35) origin and the two masks from $0D:97BE. Each destination
tile row shifts left once per accepted sample. No scaling follows the
transformation. See [B237](../../../parity/cloud-reviews/prioridades-2027-01-01.md)
for the device comparison, remaining palette and queue checks.

`X2MagnaCentipedeAtlasTests` checks 256 ages per selector in table order,
writing the mapped pose and flags as two bytes. The cut digest covers
all 101 entries in sequence order. Each stores width, height, hotspot X
and hotspot Y, then row-major RGB pixels with both sheet backgrounds
mapped to zero. Each value is a signed little-endian 32-bit integer.
