# X2 rocket checkpoint between the shaft and the arena

## B85 and B89

The [palette handoff](x2-ostrich-transfer.md) and the respawn selector take effect in the same high-level action. At $01:CC83 the original writes checkpoint one, before $01:CC88 starts the map palette list and $01:CC91 applies the arena selector. [The transfer routine](../native-code/x2/x2-shared-01cc61.md) leaves the later checkpoint change to the boss. Reusing the outgoing shaft checkpoint throughout the fall put a death during this interval on the wrong restart path.

A private BSNESv115+ cold-start route selected Overdrive Ostrich and its shaft checkpoint at the stage and checkpoint initialization instructions. Subsequent visits used controller input. The setup ran at normal speed with sound off. Visits in this paragraph use the route's local counter. Boarding at 2594 preceded ignition at 2714. The white interval started at 3226. The transfer at 3289 wrote checkpoint one, carried a horizontal offset of 104 into the arena and requested the two palette updates. The camera base was (5984, 0) and X arrived at (6088, 96). The boss entry still waited through 3505 before selecting checkpoint three. These observations cover the CPU path and memory writes. B84 still requires a separate check of the displayed backgrounds.

`X2OstrichRocketTests` now starts each transfer in checkpoint two. On both shaft palettes the old path kept two after the transfer. The corrected path retains two before transfer and one throughout the subsequent fall and an unrelated palette crossing. Existing boss-entry controls cover the later selection of three. This check has no death or full-scene replay. A live retry during and after the white interval and the rendered arena remain unverified.
