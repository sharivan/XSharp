# X3 dry shield loses its attachment during the fall

The [dry receiver lock](p02-x3-dry-first-scan.md) leaves the late scan
independent of the next player pose. On leaving horizontal dash recovery
$04:84DA consumes bit two at +$87 and selects $3F:CF2A. The first visit
ticks that cell from four to three. A direction restores dash speed
despite the previous step clearing horizontal velocity.

After the interception scan, $01:BC2D reaches $01:8C24 with image 27.
That pose has no muzzle. The dry shield retains its old coordinates,
consumes one timer count and starts the fragments without drawing
itself. The step records the dispatch routine before the failed
attachment replaces it. This preserves the extra routine 6 work.

The isolated checks vary steering, timer, alignment and available
effect slots. At 4117 the complete visit now matches 217,408 CPU
clocks, 9,178 device clocks and 12 records. At 5385 it matches
119,306, 3,164 and 3 respectively. Both lacked estimates before.
The 4,321 earlier matches and 21 holds are unchanged. Of 5,481
ordinary visits 4,323 match and 1,158 remain open.
