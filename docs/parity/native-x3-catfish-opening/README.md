# P04 • Catfish Begin at startup

The first private Begin observation already has an active worker.
The [CPU probe](../../../tools/parity/native_x3_catfish_opening.py)
recovers its state and verifies all 8,192 low-WRAM bytes for transitions
1–37. The next 37 transitions have a separate scheduler check. A second
CPU interval starts from observation 74. The
[opening tests](../../../tools/parity/test_x3_catfish_opening.py) verify
75–78 there.

## Recovering the active worker

The saved game task has S=$0132 and four active near returns, from outer
to inner $998C, $9B3F, $A2BF and $B49E. The current task offset is $60.
Its [worker entry](../native-code/x3/x3-resource-worker.md) is $00:B730,
S=$02BF and DBR=$06. Starting that worker with the command and cursor
already in observation zero reaches $00:B779 with X=$0CC9, Y=$B4E9 and
DBR=$7F. The complete low-WRAM state still agrees at this point, including
the saved task stack. These registers and S=$02BA after vectoring also
agree with the first private interrupt entry.

The 37 interrupts include ten during worker activity, one at the
end of a blanking routine and 26 ordinary waits. The task counter
advances 36 times. The player logic counter stays at 30. For two worker
samples, memory precedes the vector by one instruction.

| Sample | Compatible memory point | Following NMI | Effect before vectoring |
| --- | --- | --- | --- |
| 1 | $00:B783 | 2 at $00:B785 | $04 changes from $02 to $08 |
| 14 | $00:B779 | 15 at $00:B77B | $FD changes from $10 to $20 |
| 27 | $00:87F2 with A low 3 | 28 at $00:8823 | Complete 13 outer iterations and restore the interrupt enable |

At sample 27 [the blanking routine](../native-code/x3/x3-shared-0087d7.md)
has disabled NMI at $04:DA79. The visible evidence includes $B4=$80 and
the last pushed loop count of 2 at $0137. Stopping before the fourth
PHA reproduces all low bytes. Continuing from that compatible point
takes 1,089 CPU instructions to $00:8823, including the enable write
at $04:DA70. The entry registers and interrupt PC are measured. The
earlier PC is a compatible point in the probe. Low WRAM cannot uniquely
locate the sample between writes.

## The held task at 38–74

The intermediate operation is opaque. The check reads scheduler markers,
P1 and occupied effect headers and compares the markers against 38
interrupt entries spanning the interval. It does not execute the operation
or inspect its payload.

| Observation | $09CB | $09CC | $09CE | Task status and delay $30/$31 |
| --- | ---: | ---: | ---: | --- |
| 37 | 189 | 30 | $00 | 2, 1 |
| 38–73 | 190 | 30 | $FF | 3, 0 |
| 74 | 190 | 30 | $00 | 2, 1 |
| 75 | 191 | 30 | $00 | 2, 1 |

Each interrupt entry from 38 to 75 carries the markers from the previous
sample. The 36 entries 39–74 have the post byte set. The measured
stack after vectoring is $0131 at 39–69 and $0137 at 70–74. The two
endpoints at 38 and 75 have S=$02FB. All 38 reach $7E:2000 on line
225 at H=26–33. The total elapsed clock count is 13,222,526. Only the
effect headers at $1818 and $1838 are occupied throughout samples 38–74.
At 75 the saved PC is $00:8106 and Y=$C9. The probe uses this Y when
resuming from observation 74.

Use `XSHARP_TEST_X3_CAPTURES` for the private
[Begin scene](../native-x3-wall-posts/README.md), `XSHARP_TEST_ROM_X3`
for X3 USA and `XSHARP_TEST_X3_BEGIN_VECTORS` for the private CSV of
$7E:2000 entries 1–75. The tests skip missing private inputs separately.

```sh
PYTHONPATH=tools/parity python3 -B -m unittest test_x3_catfish_opening
```
