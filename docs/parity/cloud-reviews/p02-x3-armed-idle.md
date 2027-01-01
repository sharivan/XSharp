# X3 firing while stationary and starting a walk

After [charge activation](p02-x3-charge-start.md), visit 1440 was
the closest unpriced sweep to the interrupt. At $3F:CF4E image 50
loops to itself every two ticks. The first step costs 232 clocks.
The second costs 914 even when the transfer cache hits. Image 49
advances to 50 for 806 clocks. The follower sheets have separate rows
and share the three-packet transfer length with the neutral pose.

At $04:A61F a zero firing timer restores the neutral script without
a tick. The first estimate also rebound both followers, exceeding
the CPU by 344 clocks on all eight expiries. They stay initialized
through this branch. Conversely, entering the walking lead-in can
rebind the same image 49. Its first tick leaves four and the final
decrement of +$4E hands off to walking with no movement or tick.

CPU probes vary both cells, their timers, walk direction and entry.
All 24 focused visits were previously unpriced. Visit 1440 now
matches 234,896 CPU clocks, 7,961 device clocks and 16 records. At
4215 the figures are 227,474, 9,844 and 14. The 137 new estimates
agree on all three measures. All 3,440 previous estimates and 21
holds are unchanged. Of 5,481 ordinary visits, 3,577 are exact on
these measures and 1,904 are unpriced.
