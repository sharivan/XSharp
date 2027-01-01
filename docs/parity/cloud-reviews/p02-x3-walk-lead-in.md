# P02. Walk lead-in

At $04:8379 X seeds one pixel of horizontal speed and binds
image 81. The ordinary entry spends its first tick immediately.
When the firing timer has just expired, $04:A619 restores the
strip and all eight ticks remain. The final decrement of $4E
selects action 4 without a movement or animation call. The
next walking visit installs the normal strip.

The isolated CPU test checks both signs. From dispatch through
return, the initial visit costs 4,394 cycles leftward and
4,410 rightward. With the second installation these become
5,534 and 5,550. The ordinary step costs 1,674 or 1,722 and
the final decrement 828 or 882. The projection accounts for
movement and tick services separately. Image 81 also contributes
the two packet lengths for the next post and nine body
components. The two armor layers contribute two and five.
The clipping test checks all 4,224 combinations of vertical
position and mirroring for these three sheets.

The [shield release build](p02-x3-ordinary-shield-release.md)
had no estimates in the leftward sequences 309–313 and
1442–1446 or the rightward sequence 2652–2656. The new
projection matches 248,786 CPU cycles at 310 and 241,402
at 1442. All 29 new visits agree on CPU, device and record
counts. The previous 738 estimates and 21 held posts remain
unchanged.

There are now 765 exact CPU totals and 767 exact device
and record totals. Two CPU deficits remain and 4,714 of
5,481 visits have no estimate.
