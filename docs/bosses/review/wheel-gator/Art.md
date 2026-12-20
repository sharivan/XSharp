# Wheel Gator animation and sprite sources

The static reference is the supplied X2 USA image, SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. Runtime uses the existing Wheel Gator sheet in the optional X2 boss assembly. No ROM is required by the tests.

| Group | Scripts | Assemblies | Atlas poses |
| --- | --- | --- | --- |
| $61 | $2F:BFD8, selectors $00–$12 | $0D:A24D | 0–40, including small shots and debris |
| $62 | $2F:C14A, selectors $00–$02 | $0D:A2C8 | 41–44 drill, 45–47 wheel, 48–53 splash |

The script table contains relative word offsets. Each entry gives duration, flags and local pose. The final entry has bit $80 set and is followed by a signed displacement relative to the displacement word. Durations are accumulated as exclusive ends, treating byte zero as 256 ticks. Body selector $00 has $40 markers at ages 126 and 170, then returns to age 85 at age 209. Selector $05 loops every 42 ticks. The three $62 scripts repeat after 4, 3 and 23 ticks respectively. The controller determines when to retire an effect.

For the static comparison, follow the assembly pointers at $0D:8123. The records give flags, signed X/Y and tile number. Draw parts back to front, accounting for 8 or 16 pixel size, reflection and transparent index zero. Graphics descriptors $06:FBEB and $06:FBF0 point to compressed streams $23:C4AD and $23:DE27, decoding to $1EA0 and $1040 bytes of 4bpp data. For group $62, apply the scatter lists at $05:A664 used by $08:C9B8. Each entry gives a length in 16-byte units, a 24-bit source and a VRAM word destination whose high bit marks the last entry. Drill poses use lists 0–3 and the wheel and splash share list 4. The nontransparent palettes start at $05:BFE2 for the body and drill, $05:C002 for the wheel and $05:C022 for the small shots, debris and splash.

All 54 tight rectangles match the composed RGB pixels and signed origins. The final three splash poses reuse one crop with different Y anchors. The atlas test hashes width, height, hotspot X and Y, then row-major RGB with transparent pixels set to zero, each as a little-endian 32-bit integer. The script test hashes flattened pose and flags as byte pairs over the first 512 ages per selector, in table order. These are static comparisons. They do not establish live state transitions, palette changes, draw priority or encounter parity.
