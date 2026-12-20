# Flame Stag linked flames and attacks

The supplied X2 USA image has SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. Each controller represents one original slot. Its update follows the owner. Coordinates, horizontal speed and upward speed use 1/256 of a pixel.

| Routine | Role | Animation and behavior |
| --- | --- | --- |
| $04:C923 | Head flame | Group $58. The low six bits of the **animation flags** index $06:D0CC. Its 38 anchors provide a selector (1, 5 or 21), offsets and flips. Mirror X by body facing, then apply both sprite flips. Recoil hides the still-animating head. Defeat removes it. |
| $07:E84B | Dash | Group $58 selector 3 during windup. The first transition to 9 still draws without a contact test. During the rush, test every update and draw only on even global frames. |
| $07:E901 | Wall rise | Group $58 selector 10, following integer body coordinates until the rise ends. Same alternating draw rule and continuous contact. |
| $07:EBD4 | Grab | Group $58 selectors 3, 9, 10 and 19 follow preparation, rush, capture and slam. The last two selector changes return before drawing. The body owns capture and slam damage. This overlay does not test contact. |
| $07:E977 | First shot | Group $59 selector 0 reaches its marker at age 21. Move 20 pixels forward and 5 down on the next update. Selector 1 starts before motion. Horizontal speed is 5 and downward acceleration is 16/256. At floor contact selector 4 slides horizontally at constant height. Wall contact removes it. |
| $07:EAA2 | Second shot | Group $59 selectors 2 and 3 have marker ages 6 and 2. The switch already advances 3 once. Move 28 pixels forward, then accelerate upward by 40/256 while moving 5 horizontally. On wall contact select 5 and climb at 5 pixels per update. The ascent calls the terrain check twice, using corrected coordinates for the second pass. |
| $04:CA0C | Trail | Group $59 selector 6. Before advancing, flags 0, 4 and 8 select heights 32, 16 and 8 with the bottom fixed at Y + 16. Marker age 54 removes the flame on the following update. |
| $01:EF9D | Trail effect | The trail separately allocates effect $26. Group $59 selector 7 returns on initialization, advances to marker age 52 and disappears on the following update. No contact. |

The shared count at $7F:CD93 includes both trail slots and both kinds of volley shot. Either an active shot or a remaining trail can delay the next volley. A failed effect allocation drops only the decoration. $7F:CD92 cancels a shot during preparation, including the update that selects flight. A projectile already moving no longer consults this flag. $00:D813 removes it outside the camera rectangle extended by 64 pixels on each side.

$08:D752 reads contact before drawing. $06:E104 and $06:E109 define the two 48 × 52 contact boxes for dash and rise. $06:E10E and $06:E118 define the 18 × 12 and 12 × 18 projectile boxes. Only the terrain callback receives an already mirrored box. The sprite adapter mirrors the left-facing combat box. Damage before armor is 3 for dash and rise, 2 for moving shots and the trail.

## Verification

The 38 controller anchors match all 152 bytes in the supplied table. Reading the five group $59 marker positions separately gives 21, 6, 2, 54 and 52. `X2FlameStagProjectileTests` exercises adjacent marker updates, facing, contact windows, recoil, terrain corrections, slot lifetime, blink timing and a serialized projectile. These controller checks use synthetic collision callbacks. Full-scene and rendering parity still require a paired capture.

| Inclusive range | SHA-256 |
| --- | --- |
| $04:C923–CAC0 | `5841DE422792397F74D452A276D3FD875798F3218EC6F5F3F0425FAEFF0F2768` |
| $07:E838–ED67 | `976FFBBEEEC0291FEFF45BD4FB4E7DCC1819B1D8FFB3CB74EA43075B46C47FD8` |
| $01:EF9D–EFEA | `7CE8462B3E8CEFBE32A264BB8489CF36F5E00073F98EC7574A2EF7250E4E036C` |
| $06:D0CC–D163 | `3F724257508BADF7A496D06C424FB6B8C4E9F52B3F15C019F1749D04E4A65A48` |
