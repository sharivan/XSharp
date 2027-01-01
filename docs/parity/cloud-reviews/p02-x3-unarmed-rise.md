# X3 neutral arm while rising

Following the [recoil and shield rows](p02-x3-recoil-shield-rows.md),
the jump guard excluded the neutral strip without a carried weapon.
The first rise still calls $04:AFA6 twice and installs the strip
between calls. With the +$50 timer inactive, the body takes 60 fewer
clocks. Losing horizontal input clears speed on the next call to
$AFA6. Zero speed alone does not mean the strip needs installation.

The last cell reloads image 25 and timer four through $04:B95F.
This jump, the armed jump and both falling strips now share the
same timer check. The Catfish entry can use the ordinary tick.
For both incoming directions the isolated release costs 3,068 CPU
clocks on a continuing cell and 3,750 on this loop.

The eleven additional anchors lacked projections. At 860 the new
result is 198,922 CPU clocks, 7,600 device clocks and 13 records.
At 5198 the repeating cell gives 105,648, 4,285 and four.
The 98 new visits match all three measures. The 4,402 previous
matches and 21 holds are unchanged. Of 5,481 ordinary visits,
4,500 match and 981 remain open.
