# P01 · X2 Heart Tank slot retention

The placed heart keeps its submitted image on contact at $01:E450.
The first suspended visit hides the image while leaving the slot in use.
Restoration at $01:E502 selects retirement. The next item visit releases
the slot. A full-capacity contact takes $01:E483 and selects retirement
immediately. See the [X2 life-cycle review](../native-code/x2/x2-life-cycle.md).

Before the change, all three slot tests found the item marked for
removal on contact. With initial capacities 20, 31 and 32, restoration
takes 89, 85 and zero updates. The tests check visibility, health
capacity, suspension, removal and pool availability after each visit.
The focused run with neighboring recovery and contact cases passed
119 tests.

The complete unassisted recordings retain the heart for 90 more
observations each. Neons holds it from 686 through 775 and frees it
at 776. Burner holds it from 610 through 699 and frees it at 700.
The stage pool now links all 285 occupied observations in Neons and
all 235 in Burner. All 917 and 797 gameplay transitions still agree.
Missing effect links and incomplete actor fields preclude certification.
