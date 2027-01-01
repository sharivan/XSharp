# P01 X2 · Speed Burner horizontal magnitude

The first motion of the X2 charged dash stores $0475 at player +$5C.
The carrier owns displacement. The player's horizontal magnitude also
feeds magnetic resistance and survives an [item hold](p01-x2-moth-carried-heart.md).

The high-level player previously installed this value on recovery.
It retained the preceding control speed during both launches.

| Begin with Burner | Prior magnitude | Correct magnitude | States corrected |
| --- | ---: | ---: | ---: |
| 342 through 365 | 885 | 1,141 | 24 |
| 608 through 715 | 376 | 1,141 | 108 |

Both first requests precede motion by one update. The first motion now
sets the magnitude while the weapon still owns displacement. The second
launch keeps it through all 89 held item updates. The test checks the
published value against the independently verified movement register.
Synthetic tests start from both ordinary and dash speeds and check
cancellation. The entire 798-position diagnostic trace remains byte
identical because it records displacement and velocity separately.
