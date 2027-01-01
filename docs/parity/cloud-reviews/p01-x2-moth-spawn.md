# P01 · The initial X2 player dispatch

The normal-stage entrance now continues from the first `$CEA4` request to
`$CEA8`. During the transfer and READY, NMI can refresh the raw pad but X
has no update to change the prior mapped word. The gameplay module decodes
the current input with the six initial action masks at `$7E:FFC0` and the
saved `$0A0E` word. It reads the saved seed, equipment and ten inventory
flags. The entrance clock requires a verified mask block and nonzero masks
for the reviewed `$E52E` timing path.

The list at `$06:96A2` selects seven-byte DMA descriptors. The runtime
keeps source and destination addresses, byte counts and the original
list locations needed to charge indexed page crossings. It embeds no
tiles. A supplied bank still goes through the checked pointer and list
reader. Both paths use the same transfer work calculation.

## Controls

Without a bank the original selector threw for all ten nonzero weapons.
The runtime tests also stopped on the pending player request. They now
compare both switch directions from the buster to each single-weapon
inventory. All 22 selections, including the buster-only controls,
agree on the complete transfers and work with the X2 USA image.

The unassisted packaged host matches all 994 CPU observations through
the first return on each route. Neons keeps the buster and reaches
2,295,702,470 master clocks. Burner selects Item Tracer and reaches
2,295,723,112. Slope Jumps starts in gameplay. Paired playback keeps its
own clock, and cancelling a pending transfer drops the admission state.
The 63 focused tests passed. This still leaves later stage scheduling and
the two missing holds in Neons open.
