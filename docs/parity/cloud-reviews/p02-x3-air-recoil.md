# P02. Firing selector at airborne recoil recovery

The [arm timer](p02-x3-frost-presentation.md) and the image selected
for a fall have separate paths. The second recorded hit clears the
timer at $04:865F. The shield still executes $01:BBF1 before finding
that the muzzle is gone. This leaves one tick at +$50.

At 3591 the airborne exit at $04:86A7 requests falling. $04:86AE
selects neutral animation $55 directly. No write to +$6F occurs.
The next regular controller visit executes $04:A5E0 and reaches
zero. The underflow at 3593 finally executes $04:A5E6.

| Display | Action | Image | Image ticks | +$50 | +$6F |
| --- | --- | ---: | ---: | ---: | ---: |
| 3590 | Recoil | 51 | 4 | 1 | 0 |
| 3591 | Fall | 25 | 4 | 1 | 0 |
| 3592 | Fall | 25 | 3 | 0 | 0 |
| 3593 | Landing | 28 | 2 | 255 | 80 |

Before the change, the image matched while the independent player's
firing selector had already cleared at 3591. X3 now retains the
selector until expiry and remembers the neutral row across the first
moving update. A fresh state or firing request replaces the row.
The X2 recovery path keeps its existing behavior.

Run `test_x3_frost_player_recoil` with the US source and private
observations. The synthetic `X3SparkRecoilInAir` tests vary the late
increment. `X3StageTaskAdmissionTests` checks the complete second
hit through landing in the independent player. These checks cover
this transition only. No movie or stage is certified.
