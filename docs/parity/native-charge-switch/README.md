# X2 held charge through weapon selection

[Selection](../native-code/x2/x2-shared-08bf56.md) ·
[Shot admission](../native-code/x2/x2-shared-08c4f0.md) ·
[CPU fixture](../../../tools/parity/test_x2_bank08_charge_switch.py) ·
[.NET fixture](../../../tools/parity/native_charge_switch.py) ·
[Input hashes and differences](comparison.json)

With X2 arms equipped, start with Shot held and change to the first
special. Source 0 presses R from the buster. Source 4 presses L from
the second special. Source 2 stays on the first special with no shoulder
input. Visit 0 records the initial state after arming and the indicated
number of charge increments. The shoulder edge is on visit 1. Continue
holding Shot through visit 6 and release on 7.

Paired columns show X2 USA / historical C#. Blink lists interval,
countdown and next selector in decimal. Stock lists the two marker
bytes. The first difference includes visit 0 when the held special
already differs before the edge.

| Source | Start counter | Blink at 1 | Stock at 1 | Release | First difference |
| ---: | ---: | --- | --- | --- | --- |
| 0 | 19 | 4,4,0 / 4,4,0 | 0,0 / 0,0 | regular / regular | — |
| 0 | 20 | 0,0,0 / 4,3,0 | 0,0 / 0,0 | regular / regular | level at 1 |
| 0 | 49 | 0,0,2 / 4,2,0 | 0,0 / 0,0 | regular / regular | level at 1 |
| 0 | 79 | 2,2,0 / 2,2,2 | 0,0 / 0,0 | regular / regular | index at 1 |
| 0 | 80 | 0,0,2 / 2,1,2 | 0,0 / 0,0 | regular / regular | level at 1 |
| 0 | 99 | 0,0,0 / 2,2,2 | 0,0 / 0,0 | regular / regular | level at 1 |
| 0 | 139 | 1,1,4 / 1,1,4 | 1,1 / 0,0 | charged / charged | first at 1 |
| 0 | 140 | 1,2,6 / 1,2,6 | 1,1 / 0,0 | charged / charged | first at 1 |
| 0 | 199 | 1,1,4 / 1,1,4 | 2,2 / 0,0 | charged / charged | first at 1 |
| 0 | 200 | 1,2,6 / 1,2,6 | 2,2 / 0,0 | charged / charged | first at 1 |
| 2 | 49 | 4,2,0 / 4,2,0 | 0,0 / 0,0 | regular / regular | — |
| 2 | 99 | 2,2,2 / 2,2,2 | 0,0 / 0,0 | regular / regular | — |
| 2 | 140 | 1,2,6 / 1,2,6 | 1,1 / 0,0 | charged / charged | first at 0 |
| 2 | 200 | 1,2,6 / 1,2,6 | 2,2 / 0,0 | charged / charged | first at 0 |
| 4 | 49 | 0,0,2 / 4,2,0 | 0,0 / 0,0 | regular / regular | level at 1 |
| 4 | 99 | 0,0,0 / 2,2,2 | 0,0 / 0,0 | regular / regular | level at 1 |
| 4 | 140 | 1,2,6 / 1,2,6 | 1,1 / 0,0 | charged / charged | first at 0 |
| 4 | 200 | 1,2,6 / 1,2,6 | 2,2 / 0,0 | charged / charged | first at 0 |

## Timing of the change

- With source 0 and counter 49, the initial interval, countdown and next
  selector are 4,1,2. $08:946D handles the switch before $08:BBD1.
  The first stock byte is zero. $08:BF5E calls $08:BD44 and the next
  three stores clear the interval, countdown and second marker. The
  palette timer at $08:BE18 now has no work. The held count still
  advances to 50. In the historical managed run, ChangeWeaponSelection
  retains the timer. It expires in that same update and toggles the
  next selector. The same difference occurs from source 4. Source 2
  at 49 and 99 agrees throughout.
- At counter 79 the switch still clears both fields. The subsequent
  increment to 80 writes 2,2 in the same visit. Comparing only those
  bytes misses the difference in the next selector. At counter 140,
  +$8E is already nonzero. The ROM skips the restore and clear, then
  processes the normal timer. The historical special controller
  clears the stock markers. The selection and release checks below
  separate this internal difference from the delivered shot.
- The selected slot, counter, phase and release class agree in all
  18 cases. With the first special selected, requests 2 and 8 both
  allocate weapon 7 and debit one unit. Request 4 allocates weapon
  16 and debits two. The registered C# callbacks distinguish ordinary
  and charged releases only. They do not validate actor type or cost.

## Reproduction and limits

[CPU visits](native.csv) start the common clock at $08:BBD1 with
held Shot, no fresh shot edge and two owned specials. This isolates
the buildup from weapon-specific repeat behavior. The following
visits enter $08:9428, including selection, charge and admission.
Each visit starts with drained presentation queues. The columns
restore, bind and toggle count calls to $08:BD44, calls to $01:8011
and writes at $08:BE56. Energy is the raw word at $1FBA.

[Managed visits](managed.csv) use the existing ChargeSwitchPlayer
setup with preservation enabled and the two test registrations.
TickOnlyWeaponInput pushes the same button pattern and runs the
production weapon-input handler. Columns are
`t selection counter phase level timer index first second released`. In both logs released is 0 for no shot, 1
for regular and 2 for charged. The clock and next selector describe
internal state. This test does not compare rendered colors, audio
output, active projectile switching or a complete stage route.

Run `python -B tools/parity/native_charge_switch.py` with
`XSHARP_TEST_ROM_X2` configured. Add `--compare-managed` for a new
.NET 9 run and `--write` to update the recording.
