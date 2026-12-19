# X2 Sabottein

Reviewed object $28, packet `x2/28-object-28`, SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`.

- $02:C665–C865 dispatches planting, weather changes, body collision and retirement. $02:C67C assigns 21 HP, contact damage 2 and weapon row 2. $08:DAFD and $08:D963 consume these combat fields. Row 2, entry 7 at $06:F3A4 + $FE + 7 reflects Crystal Hunter.
- The body uses $06:CB18 or $06:CB22, or clears the pointer. A plant emerging from dormancy has no collision until its first growth marker. An immediately active spawn already has the short box.
- $06:A39B selects family $2D. $08:C690/$08:C673 read the $2F:B78D table. The first markers of selectors $0E, $0F, $10, $11, $17 and $18 occur after 44, 14, 18, 24, 73 and 44 advances. Tall idle loops to entry 3. The controller checks the marker on every update it remains set. An interrupted extension follows $02:C7D6, while retraction from full height follows $02:C81E.
- $08:CD5E and $08:D14E probe the floor during initialization. The adapter covers ordinary flat ground and initial rejection, including $08:E0F0 explosion without the normal drop path. The body has no projectile dispatch.

`Sabottein.Weather` is an applied-weather input corresponding to $1F53. Full growth is the default. Stage weather selection currently provides a candidate only. Connecting applied weather, uncommon terrain responses, precise culling, weapon damage, drops and the shared $1F5D population counter remain outside this actor. No live frame comparison was performed.

The `X2SabotteinReview` integration cases cover marker boundaries, both retraction paths, dormant hit rejection, the stationary root, the tall loop and rejected spawns against existing engine resources.
