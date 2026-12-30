# Wire Sponge – carrier and seed allocation (B90)

The [earlier weather controls](x2-weather-seed-source.md) cover climate selection.
Here the question is which live record receives each child. The X2 USA
carrier at $02:BD0A and capsule at $02:C0CF use the same $00:DAE5 first-free
search as the other 64-byte enemies. This matters before the lightning
controller searches for type $27.

## Independent controls

The direct routine checks supplied by the coordinator used a carrier in
$0D18 with $0D58 and $0D98 free, only $1098 free, or no vacancy. Moving the
carrier to $0D98 and freeing $0D18 and $0DD8 made $0D18 win. The carrier
at $02:BCCA rejected climate 2 before allocation. Climates 1 and 3 created
$24 with subtype 1 and 0 respectively. An available capsule record kept
both its previous integer position and its fractions during setup. The
next anchor write changed only the integer words.

On impact $02:C0F1..C102 copied the whole X and Y into the newly allocated
record, leaving the *child's* fractions. In the control with floor 432
the first setup moved Rightod from Y 422 to 419, or Sabottein to 413.
$1F5D equal to four suppressed the request. Three and five permitted the
fourth and sixth occupants respectively. A full table suppressed the child
without advancing that count. The parent record was still occupied during
the search.

## Regression boundary

The initial engine created children even with no free record and treated
a population above four like four. Fourteen of the sixteen new cases
failed. A first change reserving the correct slot still lost its position
when the spawn machinery restored the generic origin in OnPostSpawn.
Native children now start with a live record and no competing initializer.
The authored, unrestricted path keeps its existing creation policy.

The two WeatherChildren tests use a different floor, both child types,
both ends of the pool, a full table, mixed pending hatchlings and the
impact sound request on the silent fixture. They also check fractions
after the capsule anchor, hatchling floor correction and slot release.
The recovered count in these controls is represented by live and pending
occupants. A divergent standalone WRAM count, the exact dispatch visit of
a newly occupied address, the visible bolt and full-scene comparison are
separate checks.
