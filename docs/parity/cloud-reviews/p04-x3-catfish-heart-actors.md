# X3 Catfish Heart Tank and live object lists

The Heart Tank recording had 159 occupied stage records with an
unknown selector. A unique managed item already claimed the same
slot. The native camera writes $0B at +0A on admission. The item
keeps this selector until its cleanup pass.

## Dispatch

| Display | CPU observation |
| ---: | --- |
| 45 | $00:DF5F writes $0B, $00:DF65 writes the variant |
| 46 | $01:E857 clears the queue, $01:E884 selects sheet $38 |
| 47 | $01:E8AF and $01:E8B1 clear both speed words |
| 48 | The first motion visit resumes drawing |
| 114 | $01:E94C commits collection and $01:E9AC sets the wait to 80 |
| 194 | $01:E9BF starts two awards four visits apart |
| 202 | $01:E9F6 selects release |
| 203 | $01:EA11 schedules cleanup |
| 204 | $02:D92A frees the record |

Seeding queue eight and nonzero velocity in isolated CPU visits
distinguishes allocation, list selection and speed setup. The
placed X3 tank now uses the same list-zero ordering as the
recovery items. The original-profile fixture previously returned
no queue. The custom profile still delegates to the shared path.

Each image spans eleven frames of the existing HeartTank sequence.
The fourth image wraps to the first. Contact keeps the last pose
through cleanup. A trace without a recognized sequence leaves that
measurement unavailable.

## Unassisted comparison

All 5,120 occupied records link uniquely. The 159 tank positions,
158 velocities, 158 images, 158 timers, 158 queue values, 158
collection flags and 158 draw requests agree. All 68 submitted
priorities agree. There are 91 records without a submitted priority.

The saved lists resolve 626 pairs and leave 548 unavailable.
Before packing, 481 CPU passes contain 855 entries and resolve
1,174 equal pairs without a duplicate address or an inversion.
The control recording from Neons to the Heart Tank has 1,819
entries and 3,104 equal live pairs. Its one loaded pair is counted
separately. Both comparisons validate the pinned recording and
complete trace, with no input from a captured hold schedule to
the running engine.

The comparison still finds eight facing differences, 178 armor
position differences and 860 palette clock differences outside
the tank itself. These results do not establish pixel parity.

## Controls

The 35 focused and 600 wider C# cases passed. With the X3
recordings and independent unassisted traces configured,
`test_x3_heart_actor`, `test_x3_catfish_heart_actors`,
`test_x3_upward_dash_spark`, `test_x3_horizontal_air_spark` and
`test_x3_arm_repeat_pose` passed 23/23 including both Frost Shield
controls. The private Tornado Fang check retained all 26,702
live pairs. A malformed fifth line stopped the task iterator
immediately after its third update. The 105 offline controls
passed using the current ground-arm tests.
