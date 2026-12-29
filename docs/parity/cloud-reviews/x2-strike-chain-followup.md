# X2 · Two swimming targets in one Strike Chain pass

B167 extends the [single Jelly Seeker control](x2-jelly-chain.md).
The [original two-body histories](https://github.com/sharivan/XSharp/blob/58341cca/docs/parity/cloud-reviews/b167-strike-chain.md)
move markers 62 and 65 from Bubble Crab's stage into the same attack
window. The managed test uses the two existing placements and advances
both swimmers before the attack. It repeats the pass in both entry
orders, in both directions and with the two slot modes.

On an ordinary attack the old hook stopped after killing one swimmer,
leaving the other at 4 HP. On a charged attack the first swimmer died
on visit 3 and the second remained at 4 HP on that visit. The original
second swimmer has already fallen to 3 HP at that point.

At $08:DB28..DB34 a lethal result selects routine 6 and leaves the
weapon inhibit byte clear. A later receiver on this pass can replace
it with routine 8 or 4, closing the attack window for the remainder of
the scan. A removed target cannot consume the tip again. Restore the
attack only through the original hook dispatch. The response at that
time controls the debit and any item request.

| Contact result | Ordinary tip | Charged tip |
| --- | --- | --- |
| Both swimmers start with 4 HP | Both die in one visit | First dies on visit 3, second on visit 6 |
| Contact debits after the launch | One of 128 | Seven of 16 |
| Hook item requests | 0 | 1 |

The charged pass that kills the first and hits the second costs 16.
It ends with a surviving response, so that visit creates no hook item.
[The regression](../../../XSharp.Tests/X2StrikeChainPairTests.cs)
checks each HP and cost through visit 9. Separate controls keep the
invincible, reflected, ignored and single-target paths distinct. The
probe does not establish complete stage or movie parity.
