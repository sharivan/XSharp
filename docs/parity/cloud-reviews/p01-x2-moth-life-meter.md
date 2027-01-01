# X2 imported life meter before the player task

The first visible difference in Begin with Neons was display 25 at
(11, 24). The reference was black and the engine displayed RGB 080808.
The 268 changed pixels lay within x 9–22, y 24–46. Although the imported
capacity and player health were both 26, the live meter still reported
16 of 16 at (9, 44). Its next player update moved it to (9, 24). This
affected all 166 displays from 25 through 190.

Refresh the active X2 life meter from the loaded inventory when restoring
HUD origins, using the same method that handles a health update. This
updates the value, capacity and origin without advancing a controller,
animation or player task. The other HUDs keep their origin refresh.

The packaged replay checks both Moth entrances at displays 1–189. It
validates the complete native RGB24 index before comparing each 256 × 224
image at the same display number, counting 378 outputs and 21,676,032
pixels. The local raster executes the engine's indexed draws, SNES passes
and brightness in software. It does not run the Windows D3D9 driver.

After this change Neons matched through 192. At 193 a beam appeared early
and 56 pixels differed. Burner matched through 189. At 190 the special
weapon meter was absent and 1,052 pixels differed. Both cases still need
work beyond the common prefix. No full movie is certified here.
