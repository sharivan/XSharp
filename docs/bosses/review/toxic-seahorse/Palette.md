## X3 Toxic Seahorse palette

The supplied X3 USA image has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
Stage 04 load 0B at `$08:8BA9` and stage 0C load 07 at `$08:905A` each
bind graphics 99 and palette resource 0182, with destination offset 40.
Descriptor `$06:86F6` loads 32 BGR555 words in one write. The first
16 at `$0C:EF08` feed CGRAM C0 (OBJ slot 4), the second 16 at
`$0C:EF28` feed D0 (slot 5). Palette index zero remains transparent.

`$13:E57B` saves the body row at `$7F:CDC0`. On the liquid move
`$13:E7A2` copies the fixed row to `$7F:CAC0`. On return
`$13:E857` copies the saved row to that target. Both polls call
`$02:E016` every fourth update with X = 0180 and count 16. Each component
moves by one toward its own target. Carry clears on the first poll that
starts with all colors equal. The maximum component distance is 28
(green at indices 4 and 11, blue at index 10). Thus colors reach their
targets after 112 updates and the state changes on update 116 in both
directions. `$13:E99E` immediately restores the saved row on defeat.

`$13:E7F9` adds two to OBJ attributes and `$13:E841` subtracts two
on return. Both rows coincide throughout the intervening animation.
Projectile setup at `$13:EA2B` selects slot 5 independently. The
projectiles therefore retain their fixed colors as the body transitions.
Preserve indexed textures when registering the second palette.
