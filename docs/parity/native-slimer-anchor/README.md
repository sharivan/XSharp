# X1 Thunder Slimer and the held background

In Spark Mandrill’s stage, event 40 leaves BG2 at (256, 1024). Actor 41 starts closing the corridor. Visit 1 is the first actor call after admission. Each cell gives the number of differing visits out of 300 and, where applicable, the first and last mismatch.

| Managed scenario | Body | BG2 coordinates | Contact value enabled | Any field |
| --- | ---: | ---: | ---: | ---: |
| Controller callbacks | 1 (25) | 275 (26–300) | 138 (26–163) | 276 (25–300) |
| External anchor control | 1 (25) | 0 | 138 (26–163) | 139 (25–163) |

## Call order

Native map requests 4, 5 and 6 run on visits 1, 9 and 17. Visit 25 changes the substate. On 26 the body moves to (3200, 832), sets its pivot to (72, 1112) and stores the contact descriptor at $84:AEF3. The held background accepts the actor only if $1F27 is zero and $1E89 equals 12. After the action, $84:B40E publishes the current slot in $1F2E. After the camera moves, $80:D55D consumes that word and clears it. The resulting scroll is the new camera top left plus the pivot minus the actor’s new integer center.

| Visit | Player X | Camera before → after | Body ROM / XSharp | BG2 ROM / XSharp / control |
| ---: | ---: | --- | --- | --- |
| 1 | 2976 | (2848, 768) → (2848, 768) | (3126, 929) / (3126, 929) | (256, 1024) / (256, 1024) / (256, 1024) |
| 25 | 3007 | (2878, 768) → (2879, 768) | (3126, 929) / (3200, 832) | (256, 1024) / (256, 1024) / (256, 1024) |
| 26 | 3009 | (2879, 768) → (2881, 768) | (3200, 832) / (3200, 832) | (-247, 1048) / (256, 1024) / (-247, 1048) |
| 91 | 3104 | (2975, 768) → (2976, 768) | (3200, 832) / (3200, 832) | (-152, 1048) / (256, 1024) / (-152, 1048) |
| 139 | 3104 | (3070, 768) → (3072, 768) | (3200, 832) / (3200, 832) | (-56, 1048) / (256, 1024) / (-56, 1048) |
| 140 | 3104 | (3072, 768) → (3072, 768) | (3200, 832) / (3200, 832) | (-56, 1048) / (256, 1024) / (-56, 1048) |
| 164 | 3104 | (3072, 768) → (3072, 768) | (3200, 832) / (3200, 832) | (-56, 1048) / (256, 1024) / (-56, 1048) |
| 197 | 3148 | (3072, 768) → (3072, 769) | (3200, 832) / (3200, 832) | (-56, 1049) / (256, 1024) / (-56, 1049) |
| 200 | 3152 | (3072, 769) → (3072, 768) | (3200, 832) / (3200, 832) | (-56, 1048) / (256, 1024) / (-56, 1048) |
| 287 | 3280 | (3072, 768) → (3072, 768) | (3200, 832) / (3200, 832) | (-56, 1048) / (256, 1024) / (-56, 1048) |
| 288 | 3282 | (3072, 768) → (3072, 768) | (3201, 832) / (3201, 832) | (-57, 1048) / (256, 1024) / (-57, 1048) |
| 300 | 3299 | (3072, 768) → (3072, 768) | (3213, 832) / (3213, 832) | (-69, 1048) / (256, 1024) / (-69, 1048) |

The left edge moves 2879 → 2881 on visit 26. Reading it early would give −249 instead of −247. On visit 91 the transition retires at player X 3104. The camera reaches X 3072 after the actor on 139. The controller observes it on 140, requests maps 0, 1 and 2 on 140, 148 and 156 and releases the hold on 164. Camera top rises numerically by one on visits 197–199 and 204–207. On 288 the first pursuit step moves the body from X 3200 to 3201 before the slot is read. BG2 moves from −56 to −57 on that visit.

The external control calls BackgroundFollow.ApplyCameraAnchor after the actor and camera from visit 26 onward. It uses the managed actor’s center and the same pivot. The regular path calls only the existing actor, transition and follow callbacks. Their difference isolates the scroll update in that path. This comparison stops at the controller coordinates. Separate line effects, graphics transfers and display output need independent measurements.

The contact flag records nonzero native +$26 or managed ContactDamage. The ROM examines the second axis on visits 209–255 and misses the player vertically. A separate control places the target at the actor center just before visit 26. The original descriptor store then reaches the damage entry, where execution stops. Early damage during ordinary play remains unproven.

## Inputs and limits

Both sides advance the preceding background event to hold. On the ROM side a controlled camera jump admits marker 41. Corridor limits come from stage 06 CP1. The test starts a supported player at (2976, 945), requests Right every visit, runs the original action on stage collision data and omits the independent post-action device path and secondary contact source. The camera, actor and event sweeps run in their scheduler order. The step between the two markers, initial outage bit and player state are supplied, without playing through the shaft.

The .NET 9 fixture supplies the recorded integer target X with Y 943, the camera coordinates on each side of the actor pass, and the outage flag. Both paths start with seed $1234 and use the low byte of the visit as the logic clock. The fixture creates ThunderSlimer at (3126, 929) and calls PreThink, DoFrame and PostThink, then steps BackgroundTransition and BackgroundFollow until marker retirement and only BackgroundFollow afterward. Blank map cells and an inert in-memory pose support these calls. Global frame scheduling, map rendering, random draw parity and projectile interactions remain outside the comparison.

The native CSV carries the header shared with the managed CSV. Coordinates are integer pixels. Signed scroll values preserve the unwrapped offsets. The same native run supplies both scenarios. The comparison JSON records the input hashes. Set XSHARP_TEST_ROM_X1 to the approved image to replay the native side.

~~~sh
python -B tools/parity/native_slimer_anchor.py
python -B tools/parity/native_slimer_anchor.py --compare-managed
python -B -m unittest discover -s tools/parity -p 'test*slimer_anchor.py'
~~~
