# X1 Iworm

The USA image matches the SHA-1 in Iworm.animations.json. The child uses
enemy-projectile 05 at $81:ABFC. Common actor 06 is the parent Planty.

Initialization selects $86:C0B2 for the combat shape. The overlap helper
at $84:9C0E uses signed center offsets and adds the two half extents per
axis. Iworm has center (-2, -1) and radii (7, 7). Entity.Hitbox mirrors
the local box for a right-facing worm. The previous art rectangle was
20 by 4 and had no facing-dependent offset. Terrain probes remain separate.

The entries at $81:ACB3, $81:AD1A and $81:AD7B store emergence, launch
and fall speeds before returning. Previously only the private speed fields
changed on those updates. The engine velocity stayed at the last integrated
speed. Publish those writes without performing a sweep. Crawl at $81:ADB1
sets horizontal speed to half a pixel and the host uses zero vertical motion
for the horizontal-only update at $81:AE10.

The X1IwormReview cases exercise both facing offsets and the left/equal-X
launch boundary, emergence immunity, normal airborne script, gravity and
the one-update fall reset. Terrain, crawl contacts, rare drops, weapon
interaction order and original runtime replay remain unverified.
