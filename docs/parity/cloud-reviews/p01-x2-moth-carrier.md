# P01 · X2 first airborne Speed Burner

The input-only host stopped at the release on Burner 341. The previous
branch required an upgraded buster. The equipped Speed Burner now uses
the same first free weapon slot and the charge saved during teleport.
The carrier copies the player's integer position while retaining its
own fractions. The body and contact gate run through the weapon scan,
including the invisible exit at 366. The next scan releases the slot.

All three flame poses failed the new edge test before the change. The
timing path now agrees with the component scan at 305 heights per pose.
The third pose has one component 64 pixels above its origin. It still
posts the first pair of tile transfers. All six transfer descriptors are
checked against the private source.

A direct inventory check also found the selected energy at $DC instead
of $5C before release. The HUD had counted the redraw without clearing
bit seven. It now clears that bit in the equipped stock and retains the
other weapons until their own visits. The charge spends two units.

The task now matches 537 CPU arrivals in 179 updates through 367,
including the first activation and the following recovery. The optional
memory check covers both coordinates, group, image, flags, countdown,
tile page, draw and contact gates. The selected stock is checked from
teleport onward. The next selector visit remains outside this window.
