# B52 • X3 defeat effects and the final-stage priority override

**Bit zero of $1F5D forces a new $02 burst to priority three.
The $09 smoke still follows the player.** Both select OBJ palette two.
Changing the priority can change overlap with the room. It does not
select another palette.

## From the owner to the lists

On the first call the [burst](../native-code/x3/x3-pool-f527-02.md)
at $01:F322 tests $1F5D. If bit zero is set, $01:F329 loads $34.
Otherwise $01:F32D uses ($09E9 & $30) | $04.
The [moving smoke](../native-code/x3/x3-service-04d757.md)
at $01:F4E6 always takes the latter path. It can change the horizontal
flip independently. The two-bit priority is in bits 4 and 5. The
palette index in bits 1–3 stays at two.

| Effect and parameter | Offset +$12 | List base | $06:6224 with player $20, bit clear | With player $20, bit set |
| --- | ---: | --- | --- | --- |
| Smoke $09/$80 | $FF | $0700 | $24 | $24 |
| Burst $02/$05 | $00 | $0740 | $24 | $34 |

The [list reader](../native-code/x3/x3-shared-00dd55.md) visits
$0700 before $0740. It writes the low six bits at $06:6224,Y and
the top two at $06:6226,Y. The test pins each read of the command
count at zero and checks the ordered writes, one record at a time.

The [controlled cases](../../../tools/parity/test_x3_defeat_priority.py)
allocate both records through $3F:E22A and set the inputs **after**
allocation. Stage $04 and stage $0D both follow the same rule for each
of the four player priorities with $1F5D at $28 or $29. Changing both
inputs after initialization leaves both effects at their original
priorities on the next visit. Testing with player priority three alone
would hide the override.

## Two sources of the override

* [Kaiser Sigma](../native-code/x3/x3-shared-05979c.md) sets bit zero at
  $05:9DEB on visit 2 after the lethal hit. The shared worker first runs
  on 93. It requests the palette on 153, posts on 154 and starts bursts
  on 155. After hide at 643, $05:9E16 clears the bit on 673. The control
  starting with the first form's $08 demonstrates $08 → $09 → $08.
* In the [fixed intervention](../native-code/x3/x3-shared-03b6c8.md)
  actor $64 also sets the bit at $03:B5A1. Both choices of the later
  branch run 16 fixed-priority initializations on each of visits 61
  and 62 relative to the staged countdown. These are initializations.
  A slot outside the submission bounds can be absent from the list.

## Controlled contact survey

The [CPU survey](../../../tools/parity/test_x3_defeat_priority_survey.py)
starts each body at the lethal hit with logic clock zero. It uses a fixed
camera, the existing late-fight controls, pending player actions, the normal
and gated walkers and the independently checked palette job statuses.
It supplies $20 at $09E9 before each enemy pass to distinguish the
priority branches. It checks the [common $C8 request](../native-code/x3/x3-shared-3fe2d3.md)
and its 32 CPU stores to $0440–045F. For each row the palette request
precedes the first burst by two visits. The smoke start also depends on
the low two bits of the logic clock.

| Actor | First burst | First moving smoke | Burst low six bits |
| --- | ---: | ---: | --- |
| $50 Maoh, stage zero | 64 | Suppressed | $24 |
| $53 Blast Hornet, $5A Press Disposer, $4A Volt Kurageil, $42 Hotareeca | 94 | 96 | $24 |
| $5D Godkarmachine | 95 | 96 | $24 |
| $5E Cap Sigma | 96 | 96 | $24 |
| $52 Blizzard Buffalo | 123 | 124 | $24 |
| $54 Crush Crawfish, $55 Tunnel Rhino, $56 Neon Tiger, $57 Toxic Seahorse, $58 Volt Catfish | 124 | 124 | $24 |
| $59 Gravity Beetle | 133 | 136 | $24 |
| $5F Kaiser Sigma | 155 | 156 | $34 |

For Kaiser, the survey continues through visit 673. All 43 periodic
bursts follow the forced path. All 62 moving smoke initializations take
the player path. The other cases stop after both first requests or the
first burst on stage zero. The survey checks CPU submissions only. It
does not establish a displayed color or the live player's priority during
every encounter.

## XSharp comparison

At XSharp `999a448e`, `BossDefeatExplosion.OnSpawn` and the pending
first visit in `AdvanceBurst` take the player layer unconditionally.
`RestoreMotion` derives the retained layer from bit 4 for an already
active burst. With a lower player layer and the native bit set, the
controlled CPU path therefore differs from the unconditional rule.
The fixed path belongs at burst initialization. A blanket override on
stage $0D would also affect Cap Sigma and a blanket effect override
would move the smoke. Preserve the independently selected OBJ 2 palette.
No engine change is included. The boss-specific visual survey in the
Windows renderer, other callers and comparison of live player priorities
remain open.

Set `XSHARP_TEST_ROM_X3` to the reviewed USA image and run the two
modules. The second includes the 15-body survey.

```sh
cd tools/parity
python3 -B -m unittest -v test_x3_defeat_priority test_x3_defeat_priority_survey
```
