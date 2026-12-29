# X1 fortress dialogue and portrait clocks

The original $3C variants 4 through 7 need separate cue checks. Only
variants 0 through 3 were available. The atlas contained nine records
and the fortress loader accepted just the two [earlier Zero
messages](x1-fortress-zero.md). A resource check failed on the three
missing wounded expressions before the controller work.

[Original visits](../../tools/parity/test_x1_fortress_portraits.py) to
$87:ACD5..ADCC in USA X1 1.0 and [matching controller
tests](../../XSharp.Tests/X1FortressPortraitTests.cs) track allocation,
submission, cursor, delay and pose independently. A submitted portrait
means a call to $82:80B4. Actual tile transfer and final visibility still
depend on later tasks.

| Variant | First cue | Last cue | Detail |
|---|---:|---:|---|
| 4 | 3 | 5 | The intervening values keep the first reply active. |
| 5 | Any nonzero | 2 | Like variant 4, a nonzero mouth byte restarts the speaking pose. |
| 6 | Any nonzero | 2 | A change of the full mouth byte restarts the sequence selected by the **previous** byte and consumes one visit. |
| 7 | Any nonzero | 7 | Cue 2 still submits the last face. Later visits hide it while retaining the record and cursor until cue 6. |

The wounded reply starts on pose 9 with ten visits. After a change from
zero the following pose is 10. A change from a nonzero value selects 11,
even when the new value is nonzero too. Consecutive visits with the
same byte keep counting down. Initial placement replaces only integer
coordinates. The right-side speaker has X = 2880, the others X = 2752,
all at Y = 1384.

The [local asset target](../../build/X1FortressZero.targets) reads
messages $11, $14, $17, $18, $1C and $1D from the existing X1 source.
Both extraction and registration check the program digests. The HUD
reserves these messages for stage 09. The [atlas tests](../../XSharp.Tests/X1IntroPortraitArtTests.cs)
check the 12 centered rectangles and palette choices, retaining the
earlier Intro controls. No payloads, scene captures or new emulator
measurements are included.
