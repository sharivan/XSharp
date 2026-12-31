# P02 · X3 pause records and pickup dispatch

The unassisted Frost Shield replay at `7d5f9aab9` lost the saved
program clocks on sample 3 and the first dust fractions on 115.
The separate [fragment control](p02-x3-frost-effect-owners.md) supplies
earlier owners, so its 5,503 matching observations could not detect
this import error.

## US recording and CPU checks

The [menu copy](../native-code/x3/x3-pause-open.md) backs up seven
32-byte effects at $7F:C840. The private BizHawk 2.11 initial WRAM
and the [task replay](../native-x3-frost-schedule/README.md) confirm
that $00:CB54 restores all 224 bytes on the third visit. The other
33 records stay intact. Before the copy the headers at $1858, $1878
and $1898 are $0100. Afterward they are zero and retain the X/Y
fractions $80/$58, $88/$80 and $70/$30 respectively.

The pickup at 349 moves X from pixel 1939 to 1942. Both active
armor records follow on that visit. During 349–357 the restricted
small-effect pass visits the two active $33 programs. Changing only
the header at $1838 from $81 to $01 prevents its decrement on 350.
The ordinary loop returns on 358. These controls are in
`tools/parity/test_x3_frost_pause_effects.py`.

## Packaged Release replay

The optional backup is read from the verified CX4 dirty-page layout
and applied at the live return from the blank menu interval. A missing
page leaves the existing low-WRAM path intact. A save already in the
fade cannot run the copy again. The entity pool still checks the
entire activity word. Its new bounded overload only seeds vacant
records in the requested prefix.

| Differences on independent playback | Before | Backup only | Backup and pickup |
|---|---:|---:|---:|
| Seven small slots, resident positions on 13–733 | 935 | 0 | 0 |
| Two palette programs, instruction and remaining time on 3–733 | 1,462 | 384 | 0 |
| Two armor records, position on 349–357 | 18 | 18 | 0 |

For the middle run the first palette error is the missed count
from 2 to 1 on 350. The contact update already advanced the normal
logical pass. Subsequent held visits now allow initialized $33
controllers, and the fixed armor pass accepts the contact position.

`X3PauseEffectImportTests` runs the same private BK2 from its own
start without a paired clock. Observations come from the independent
`scene-memory.bin` and never drive gameplay. The native-slot control
checks all 5,047 slot occupancies across the 721 gameplay samples and
both coordinates of every resident. The unrestricted control checks
the two restored palette programs. Synthetic cases cover absent and
truncated pages, all three low-WRAM-only starts, occupied slots,
zero and full prefix lengths, and preservation of every outside record.

The full recording still diverges in X, camera and RNG on 734.
The engine advances X by 376/256 pixel while the native task retains
its prior position. Separate actor checks still see late camera marker
release on 103, 264 and 712, and an Earth Commander arc discrepancy
on 397. The 5,541-record clock check still uses measured inputs.
No complete scene or audiovisual parity is claimed.
