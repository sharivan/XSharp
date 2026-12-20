# Boomer Kuwanger timing and audio

## Source timing

The US X1 v1.0 actor at $87:8A7E starts a 60-update countdown including admission. $87:8AE7 anchors the sweep at camera left plus 16. Runs of 7 down to 1, 9 down to 1 and 7 down to 1 take 28, 45 and 28 updates. This places the body at room (208,168). The end marker of selector 24 follows 48 advances. The gauge receives one unit on each odd frame until 32, then $87:8C15 switches to battle music after the 30-update hold.

At $80:D203 the projectile pass precedes the regular body pass. $83:AC55 signals return. After the action, $87:8C23 clears the latch and reselects using the low seven bits of the script marker at +$0F. It restores the previous duration counter at +$13. The scripts at $AF:D367 map the four hornless actions 25, 26, 27 and 28 to the horned idle, dash and two recoil sequences 0, 13, 15 and 19 respectively. XSharp keeps the action age across this change. The alternate short recoil uses 16-tick records instead of 32, but the action itself lasts 16 updates. Catching during either recoil now restores the horn immediately. The tests exercise both variants at age four.

The weapon pass precedes the immunity decrement. Row 05 accepts column 1B during recoil. The normal extended reaction starts at 24 updates and 59 remaining ticks of immunity after the first update. The two recoil selectors and the armed and unarmed variants belong to the same controller.

## Audio requests

| Source | Command (hex) | Action |
| --- | --- | --- |
| $87:8AAA, $87:8C15 | 2E, 1E | Introduction and battle |
| $87:8BDC | 0C | Gauge increment |
| $87:8D13 | 53 | Start dash |
| $87:8E8A, $87:8EE1 | 50 | Warp departure and arrival |
| $83:AB6A | 51 | Horn cycle |
| $87:8F7E | 52 | Grab |
| $87:8C97 | 13 | Hit |
| $87:907E, $87:908D | 1A, F5 with argument 03 | Resume fortress music after defeat |

The return fade is owned by a separate logical entity so the defeated body can retire before the gate check. The cue and music tests run muted. They establish requests, not waveform or volume parity.

## Engine observations

The following indices are relative to the start of the packaged regression, with the seeded main branch restored after the capture and warp checks. They are not original movie indices.

| Level | Admission | Full gauge | Released | Horn launch | Caught | Last check |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 07 | 328 | 601 | 631 | 705 | 788 | 1296 |
| 09 | 314 | 587 | 617 | 691 | 774 | 1362 |

Both runs reached the first sweep at admission +60, charge at +161 and full HP at +273. The final check in 09 includes waiting for the gate. The separate capture branch checks the first lift at grab +34, ceiling contact at +51 and a four-point debit at +52. The independent warp branch checks a harmless hidden travel interval and the resolved destination.
