# P01 · X2 Disk Boy landing in the entrance clock

The normal entrance stopped on the first positive floor probe at
$05:8E29. The hop now obtains one terrain result per descending visit.
It uses that result for the airborne cost or snaps the integer Y,
preserving the integrated low byte. Only the snap posts command 9.
$05:8E44 advances the landing pose until its end marker, then immediately
enters the guard wait with 59 ticks remaining. The shield stops submitting
during the hop and retains the previous receiver bit. Resuming the guard
uses the snapped Y for both sprites.

The two new controls initially failed on the missing landing animation
in the entrance timing data. Each checks the floor read, landing work,
sixteen visits through the two timing cells and the first guard visit.
The existing cartridge controls also check camera and receiver variants.

In unassisted Neons the landing on 497 leaves Y at 893 plus 54/256 and
the signed upward speed at −1145. The armor, HUD and task visits arrive
at 2405922844, 2405926184 and 2405981188. The second cell starts on 501.
The first 315 admitted updates through 505 agree at all 945 CPU points
with two discarded task posts. The next crossing requests a new object
load on 506, before the shield returns. This check stops at that request.
