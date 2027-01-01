# P01 · X2 enemy camera tests and the captured Disk Boy

The initialization paths leave the body hidden. On later visits the
Hanged Reploid ($01:BE37), Disk Boy ($05:8C9C) and Garakuta Robot
($07:A476) reach the narrower $00:D859 test after movement and before
the camera scroll. Garakuta also observes its flicker phase. An actor
outside that window can still be alive inside the $00:D813 bounds.

The Crystal Hunter contact leaves the original pose in place for the
rest of the visit. On attachment $01:8E4C writes $0006 at +01, clearing
the action and retaining +03. The captive's $05:8E57 selects animation
4, frame 12, before $05:8E61 tests the camera. The weapon already owns
the captive's position. Updating its pose preserves that position.

The seven new engine cases failed before the change. They cover setup,
departure, reentry and the transition from contact to a crystal. The
comparison tests exposed the missing draw flags and captive animation.
The updated suite passed 768 xUnit and 392 Python cases.

The three unassisted runs exposed 319 excess requests to draw these
bodies. All 319 are gone. In Burner the crystal still occupies its slot
while the attached body is outside the narrow window on 503–505.
Active observations include the draw flag even when no image was sent.
The camera checks revealed no new ordering differences.

| Run | Excess draws before | Occupied observations matched | Fields matched | Unavailable fields | Matched transitions |
| --- | ---: | ---: | ---: | ---: | ---: |
| Neons | 138 | 7,690 | 63,356 | 653 | 917 |
| Burner | 131 | 6,380 | 50,253 | 673 | 797 |
| Slope Jumps | 50 | 5,767 | 56,941 | 199 | 568 |

No comparable field differs. Seven ordering pairs in Neons and three
in Slope Jumps are still unresolved. The table covers mapped actors
and transitions only.
