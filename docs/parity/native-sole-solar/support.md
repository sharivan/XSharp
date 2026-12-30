# B92. Landing on Sole Solar and leaving the platform

**Use a phase-specific solid response for the body.** The native stage-02 body can carry X, support a wall slide and allow a wall kick. A pass directly under it gives a downward correction. None of these contacts costs HP. The [B91 stem](README.md) has its own display slot. The player can pass through its anchor.

## First comparison with XSharp

In snapshot `999a448e`, `XSharp.Enemies.X2/Enemies/Functional/SoleSolar.cs` lines 21–25 specify damage 2 and leave the profile's solid flag at its default false. `XSharp.Enemies.Common/EnemyDefinition.cs` line 29 defines that default. `ContentEnemy.cs` lines 66–78 install the profile's solidity and contact damage. Sole Solar's own spawn disables collision with the world and solid sprites. `XSharp/Engine/Entities/Enemies/Enemy.cs` lines 233–246 route an ordinary player touch to damage for an actor without its own player collision pass.

The first state difference can therefore be checked before touch. The native body starts with $FF at +$26 but its solid test never applies that value as damage. For an active comparison, start X at **(1035,835)** against event 11. Visit 18 writes floor bit 4, corrects X's Y and carries it again. The controller's rise at lines 105–112 has no corresponding player writes. Its later `Track` at lines 236–245 follows the player Y sign. With a rider above the fully raised turret the original moves **down** on visit 143. The controller instead clamps upward travel there. This comparison is from source. The native run does not establish when XSharp's touch callback would fire.

## All-in-one update

The [CPU tests](../../../tools/parity/test_x2_solar_support.py) use the actual stage foreground and camera admission at (1032,904). Count actor initialization as visit 0. The player begins with 16 HP. Controlled starting positions use ordinary run and fall limits. Scripted directions and button edges enter through player +$9C and +$9E. Light and camera bounds are held fixed within a run. Each measured step runs the complete $00:CE73 pass, including player movement, actor scan, foreground, camera and small objects. Presentation lists are drained between visits. This checks update order without relying on video timing.

For the two starts below the view is fixed at (904,790) and the player is released on visit 0. Values are integer Y plus a fractional byte out of 256.

| Visit | Body Y | X from 835 | X from 870 | Source of support |
|---:|---:|---|---|---|
| 9 | 904 | 846 + 64 | 879 + 64 | Only the second player has terrain bit 4 |
| 17 | 904 | 873 + 64 | 879 + 64 | Rise armed, no body test yet |
| 18 | 903 | 874 + 192 | 876 + 64 | Both get actor bit 4, terrain bit clears |
| 19 | 902 | 873 + 192 | 873 + 64 | First player enters landing, second already standing |
| 81 | 840 | 811 + 192 | 811 + 64 | Same relative height, different fractions |

For the airborne start on 18 the player reaches Y 877 + 192 before the body runs. $08:CD25 writes 875. After the body steps up and its linked stem follows, $08:CD46 writes 874. The subsequent terrain pass leaves that value intact. On 19 the player combines the prior terrain and actor masks into +$5E and takes $08:98E2 before clearing the actor mask. With light 2 and the 870 start the body stays dormant. The player continues on terrain Y 879 + 64. The stem still submits.

## Land after the rise

Here the actor and small-object passes alone prepare the raised body. From visit 82 the full update starts with the view fixed at (904,728) and the player at (1035,780). The actor has turned right.

* On 97 X reaches 810. On 98 X falls to 814, receives a correction to 812 and remains in the falling action. On 99 the previous actor bit 4 selects landing and a second correction reaches 811.
* X at 1048 is also accepted. X at 1049 still reaches 814 on 98 and misses the platform.
* The rider follows 42 downward steps on 143–184. On 206, X is at 853, body at 882 and stem at 914. The newly reserved beam starts at 877. Its own damage and later flight are separate.
* In a branch from 115, a jump request on 116 sets upward velocity $0553. The platform bit persists on 116 and clears on 117 after the player rises. Walking right from the same save reaches 1047 on 127 and 1049 on 128. The latter loses support. Falling begins on 129.

## Approach from the side

The standing player descriptor $06:A153 offsets the center by (0,−1) with radii (6,14). The body descriptor $06:C525 has (1,−3) and (11,13). Facing right negates its horizontal offset. The combined center is therefore at body X − 1 and body Y − 2 for an origin-to-origin test. The accepted X interval is 1014 through 1048. A vertical overlap depth below eight selects vertical separation. Otherwise the side routine uses the horizontal depth, caps it at seven and subtracts one. A boundary touch can set a side bit with no displacement.

Start at (1049,780) as above. Change only when left input begins.

| First inward input | Result |
|---:|---|
| 100 | Side correction to X 1048 and bit 2. With input held, action $12 on 101 and slide hold on 102. |
| 107 | Underside at (1047,860 + 128). Correct to 863 + 128 with bit 8. No carry. |
| 109 | Cross (1047,872) at stem Y with no actor bit. Terrain sets bit 4 on 111. |

The opposite-side control starts at X 1013, holds right from 100 and receives bit 1 at 1014. On either side a jump edge on 104, still pressing inward, takes $08:9C19 then $08:BA47. On 109 the wall kick arms upward velocity $0553. On 110 X has cleared the wall at X 1049 or 1013, Y 822 + 109.

Additional diagnostic controls separate the side test from its consumers. Suppressing the body descriptor just on 98 and 99 lets the falling player enter the deeper side band. Restoring it at 100 produces steps of six, six and one pixel to X 1048. Forcing player +$2D to $36 on 101 suppresses slide entry despite a prior side bit. Clearing only the prior actor bit on 104 leaves the terrain probe result two at +$81 instead of the actor override one. Both controls still enter kick action $10 on that visit.

Two isolated controls separate the stem from the underside. Clearing only body +$20 after visit 97 leaves the submitted stem intact. The player moves to (1035,872) on 109, three pixels from its center, without a contact bit. The terrain at 879 + 128 supplies the first floor on 111. For the underside, the regular caller always writes $80 to body +$2C. Testing the shared routine with the prior terrain floor bit forced still gives no damage. Removing that guard **and** supplying the floor bit reaches the shared crush request. This last case is diagnostic and does not occur in the observed actor path.

See the [annotated contact and player path](../native-code/x2/x2-shared-07b3ae.md), [body phases](../native-code/x2/x2-actor-sole-solar.md) and [wall handling](../native-code/x2/x2-wall-contact.md).
