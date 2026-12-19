# X1 Flamer attack distance

The X1 image matches the SHA-1 in `../flamer-source.json`. In the retained
$83:DF7F span, $83:E025..E047 uses the borrow from 16-bit subtraction to
select the magnitude on each axis. The strict limits remain 96 and 32.
Facing at $84:AC9B already compares unsigned words.

The previous distance helper chose the sign using host integers. At
coordinates -1 and 0 it computed a distance of 1, allowing a shot across
the word boundary. Converting both operands first gives 65535.

`X1FlamerReviewTests` covers both operand orders on X and Y, then checks the
next eligible update for the first link, facing, timer and firing script.
This is a controller boundary check. Stage reachability, slot scheduling and
full replay parity remain unverified.
