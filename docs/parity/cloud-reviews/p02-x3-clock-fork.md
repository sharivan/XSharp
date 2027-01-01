# P02 · Exporting the interrupted Frost Shield task

Python 3.14 raises a TypeError when deepcopy reaches the infinite
itertools.repeat iterator installed by x3_task_work.setup. This stopped
the CPU replay at the fork just before the first interrupted task.
The ready port always returns zero. The fork now supplies its own
infinite zero stream in the copy memo and copies the registers and
memory as before. No wait schedule or playback input changes.

Run the following in tools/parity with the approved local X3 revision.

```sh
python -B -m unittest test_linux_x3_task_clock test_x3_task_resume \
  test_x3_sprite_list_work test_x3_frost_task_boundary test_x3_frost_scan
```

37 tests passed on both Python 3.12 and 3.14. The new synthetic fork
test needs no image. It checks independent RAM and independent streams.
The paired 5,516-state Frost Shield capture passed verification with
the known Waterbox hash warning and two X11 BadMatch messages.
Replaying x3_task_work.export with complete_frost=True on that capture
produced byte-identical private output before the fix on 3.12 and
after it on 3.14. The six JSONL files contain 802 continuous records,
4,679 continuation records, one terminal record, 21 handlers, 13 pause
records and 25 visits. X3StageClockEvidenceTests and
X3StageTaskAdmissionTests passed. The comparison checks the export
path and does not extend the measured CPU coverage.

A separate Release run passed all 56 selected tests for Frost Shield
receivers, recovery poses and X2 submission order. Select the methods
on LadderGapPhysicsTests by name for the X3 checks. The receiver and
recovery source files contribute to that partial test class.
