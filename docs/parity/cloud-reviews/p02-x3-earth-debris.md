# P02. Earth Commander debris in X3

The first unassisted run after the [shield slot changes](p02-x3-frost-slots.md)
had 2,378 same-plane order disagreements. The Earth Commander parts
accounted for 2,268 pairs. The comparison paired them with ice fragments 1,234 times,
explosions 369 times, ordinary shields 302 times, dash dust 240 times
and carried shields 123 times.

The body at $07:9B68 and rotor at $04:EBD8 both pass queue 2.
$02:D9E5 stores it at +$12 of every claimed record. These pieces
share the small-effect pool with ice fragments on queue 0. Within
their own list the lower address is submitted first. Their first
dispatch initializes the fragment without submitting it.

| Display | List with selector 2 before packing |
| --- | --- |
| 2034 | Empty |
| 2035 | $18D8, $1918 |
| 2036 | $18F8, $1938 |
| 2044 | $18F8, $1938 |
| 2045 | $18D8, $1918, $1998 |
| 2046 | $18F8, $1938, $1978 |

`test_x3_frost_submission_order` reads the live lists before packing.
`X3StageTaskAdmissionTests` checks the body and rotor allocations,
queue selection and relative insertion order. Before the change
the first piece had no queue. The selector belongs to these two
emitters. Other shatter families may select different lists.
Orbiter order and pairs lacking a retained submission remain
independent checks. No movie or stage is certified.
