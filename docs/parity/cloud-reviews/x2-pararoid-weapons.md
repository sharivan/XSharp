# B167 · Strike Chain and the Pararoid S-38 chassis

A charged chain can touch the same armor on multiple visits. The
protected body can also intercept the hook while all 30 armor HP remain.
In the middle charged [CPU control](https://github.com/sharivan/XSharp/blob/bde03377/docs/parity/cloud-reviews/b167-chain-assembly.md)
the upper guard reflects once, then the armor takes three hits. The body
intercepts on the next three visits. Two returning hits leave **25 HP**.
The five armor hits each take one HP. An ordinary hit takes five.

## Contact order and direction

In the aligned marker 118 setup the four receivers at $08:D79A run in
the order body ($0D18), upper guard ($0D98), armor ($0E58) and feet
($0F18). The protected body's descriptor at $06:C33E is live before
the chassis writes its new position. The guard samples the earlier
pose history. Armor and feet see the current position. The first
response changes the hook state for later receivers. Each component
participates in this pass only once. After detachment the free
parasite uses its own response.

Descriptor $06:C3C5 puts the left-facing armor one pixel left of its
origin. Reflecting that offset twice moved the receiver two pixels
right. For an origin of (4034,1966) the left edge is 4019. The ordinary
tip at (4014,1963) reaches that edge with radius 5. The adjacent tip at
4013 misses. Before the correction the first tip also missed.

## Coverage and limits

`X2PararoidChainTests` covers both facings, the neighboring integer
edges at both hook widths, the previous body position, all four
responses and the untouched armor on a deflection. Four selected
controls failed on the prior build. All 15 pass with the new receiver
order and geometry.

A separate private replay used the original player, gun poses and
component anchors from eight controlled launches. In each slot mode
the engine reproduced all 243 incoming tips, the armor HP, the energy
debits, and the routine and phase after 235 continuing steps. The
controller reached nine armor contacts and twenty reflections per mode.
The terminal deallocation step was outside the phase comparison.
These controls isolate the weapons. They do not reproduce the approach,
the recycled slots in the [second room](https://github.com/sharivan/XSharp/blob/af338172/docs/parity/cloud-reviews/b164-pararoid-return.md),
or the complete display.
