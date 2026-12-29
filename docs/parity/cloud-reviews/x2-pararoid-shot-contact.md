# X2 · Pararoid S-38 scrap in flight

The S-38 chassis shoots pieces of scrap. The assembly also sheds
harmless debris with the same art. A projectile belongs to the $06
family of shots, with shield response 3. Destruction particles do not
own a receiver.

## Which image and which box

At $04:CD15 a single roll selects the projectile image and its
descriptor from $06:DE5C. The old drawing path selected parasite
cells 54, 55, 56 and 61. The original object poses 47, 48 and 49
already exist on the local debris sheet. Comparing their opaque color
indices against the original transfer gave 53, 120 and 198 matching
pixels respectively, with zero differing pixels. The middle choices
share both an image and a box.

| Choice | Pose | Local top left | Draw size | Contact size |
|---:|---:|---:|---:|---:|
| 0 | 47 | −4, −4 | 8 × 8 | 8 × 6 |
| 1 or 2 | 48 | −10, −10 | 16 × 16 | 12 × 10 |
| 3 | 49 | −7, −8 | 16 × 16 | 16 × 14 |

Each shot submits to queue 0 independently of the chassis. The
position of the image mirrors with the shot. The collision bounds
remain centered on the integer anchor. Older saves that already hold
a parasite cell retain their recorded choice of contact box.

## When X can be hurt

The projectile tests terrain, then checks X after moving, using the
prior drawing request at $04:CD95. Its first movement cannot hurt X.
From (3024,406) toward the right, the first two X coordinates are
3027.5 and 3031. In the old implementation an overlap on the first
visit had already started a rebound on the second. With X in the path
and 16 HP, the second movement now leaves 14 HP without armor and
15 HP with body armor. The next visit starts the $04:CDD5 rebound
at −1.75 px per visit. No additional contact remains, even if player
protection has been cleared. Firing left reverses the horizontal signs.

Run the tests in `X2PararoidScrapTests.cs` with both object slot modes.
The independent [CPU fixture](https://github.com/sharivan/XSharp/blob/413696dc/tools/parity/test_x2_pararoid_scraps.py)
checks projectile allocation, first damage and rebound. The test
separates an S-38 shot from the magnetic scenery and from
[Garakuta's returning parts](x2-garakuta-contact.md). It does not
establish which object was touching X in the user's still image.

## Control in the room

A separate muted BizHawk run used BSNESv115+, 100% speed, zero frame
skip and 256 × 224 output at 8:7. This controlled approach starts from
checkpoint 1. It uses a scripted route and an unarmored player. The
counts below are local to the run.

At visit 2041 the chassis fired left from (3024,406). The next
position was (3020.5,406.1875). After 34 moves the shot reached
(2905,412.375) with X at (2891,431), still at 16 HP. Move 35 reached
(2901.5,412.5625), selected the rebound and left 14 HP. On the
next visit X entered action $14. The shot moved to (2903.25,413),
then blinked during recovery. The opposite direction and body armor
are separate controls in the managed tests.

Eleven sampled requests included three skipped draws. All eight
submitted cells matched the following display's OAM and 960 winning
color samples matched the original screen. These samples confirm the
projectile reference. The rest of the room requires a full scene
comparison.
