# B74. Detached shell, recycled coordinates and collection

**The detached shell keeps its facing through the wall reversal and all three floor responses.** Its origin can differ by one pixel during flight when it inherits a fraction from an earlier projectile. The [rotating entrance](README.md) uses a different object and angle path.

## First difference after a previous volley

The [CPU test](../../../tools/parity/test_x2_snail_detached.py) runs the stage-six weapon, projectile and regular actor scans in native order. It uses the exposed-idle control at X 5558, with hurt countdown 24, seed one and player X 5398. Inhibit player contact through the 48-visit volley. On the first following idle visit enable contact and use the admitted mine control 12 pixels left of the body. The mine hit is visit zero below. The actor clock continues from 49.

The old trap in $1318 has Y 675 + 192/256 after its wall hit. On visit 12, $00:DB67 clears its header but retains +$07. On 100, $07:BFC7 copies the boss's **integer** Y, leaving the fraction at 192. The boss fraction is 76. A control branch clears only the old slot's fraction before reservation.

| Visit | Native reused slot | Only +$07 cleared | Meaning |
|---:|---:|---:|---|
| 100–112 | 681 + 192/256 | 681 | No vertical motion through the wall response |
| 113 | 678 | 677 + 64/256 | First vertical movement, upward speed 960 |
| 145 | 686 | 686 + 64/256 | First floor correction |
| 161 | 686 | 686 + 64/256 | Second floor correction |
| 165–166 | 686 + 128/256 | 686 + 192/256 | Third correction, then rest |

The two CPU display records at visit 113 use Y 678 and 677 respectively. In either facing, the first integer change occurs at an inherited fraction of 192. The horizontal fraction can also survive. The sweep dates agree throughout this pair.

In XSharp `999a448e`, `CrystalSnailShellControl.cs` lines 26–27 mask off both fractions. A projected-controller check using `At` with body X 5558 and Y 681 + 76/256, followed by one `Advance` per visit from 101, matches the cleared column in the flat stage-six bounds. This isolates the subpixel effect from the separate angle discrepancy on entry.

## Fresh slots in both directions

Use the same regular actor control without the prior volley. Start at X 5584 facing left or X 5424 facing right and place the mine in the corresponding exposed strip. The mine's own initializer computes the contact center. The body reserves $1318 on 100, after the projectile scan. On 101 the detached shell first submits group $2E frame $2C. It remains unrotated in these controls.

| Event | Initially facing left | Initially facing right |
|---|---|---|
| First velocity | +1024 | −1024 |
| Wall result | 104 at X 5595 | 105 at X 5412 |
| Reverse, move only X | 105 to 5594 | 106 to 5413 |
| Three floor sweeps | 138, 154, 158 | 139, 155, 159 |
| First frame $2D | 139 | 140 |
| Rest begins | 159 at X 5541 | 160 at X 5466 |

The first two responses leave upward speeds 512 and 192. The third stops before motion, at Y 686 + 192/256. The first contact clears +$2F. All subsequent descents use the four-pixel lookahead. A forced combined floor and wall mask reverses X only if at least one contact remains after the decrement.

## Reattachment

The runner checks the shell's floor bit and the integer X window from −16 through +15. A near-runner control can collect on the first floor sweep while all three responses are still pending. Clearing that one bit makes the runner retry. To compare the natural run and jump routes, the tests fork after 172 and choose the low clock bit at 173.

| Route | Last shell record | Body X for initially left / right | Body facing and frame on collection |
|---|---:|---|---|
| Run | 221 | 5526 / 5481 | Turn away from the collected shell, frame $29 |
| Jump | 264 | 5549 + 48/256 / 5457 + 208/256 | Keep the approach facing and switch immediately to frame $11 |

In both routes the shell has already submitted to the $EB queue when the owner clears the four-byte header. $00:D3C0 reads the queued slot again and passes it to the CPU record packer. The last shell record follows the body, five pixels lower at integer Y 686. On the following visit only the body submits. The runner clears separation then. The jumper already cleared it on collection.

`CrystalSnailControl.cs` lines 863–885 distinguish the same two successful paths. `CrystalSnail.cs` lines 173 and 276–280 request removal on collection. Whether the last native record survives in the host renderer needs a live display comparison. The tests stop before the coprocessor command.

See the [annotated detached path](../native-code/x2/x2-shared-02dcde.md), [body and projectile dispatcher](../native-code/x2/x2-crystal-snail.md), [runner wall decision](../native-code/x2/x2-shared-07bd21.md) and [crossing-shot control](../native-snail-capture/crossings.md).
