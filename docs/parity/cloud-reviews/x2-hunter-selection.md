# X-Hunter selection and restoration

A type-three event with selector $36 can give the room to any of the
three roaming Hunters. At $04:B7DD the first matching low nibble chooses
the load set. The room records the previous selector before starting the
transfer. The next lookup at $04:B7F0 waits for the pending graphics bit
to clear, then checks the assignments again. A full actor pool defers
a delegated spawn and repeats the lookup on the next visit. It does not
repeat the transfer. Agile keeps the room slot. Serges and Violen use a
child slot and the [address poll](x2-hunter-slots.md).

After Agile's ascent the reward delay is 32 visits. Once the delegated
slot becomes inactive the delay is one visit. $04:BB70 resolves the
recipient again for the part message. Waiting for the text sign to clear
and waiting for the original graphics to return are independent. Player
release and final retirement also occupy separate visits.

The campaign keeps the seen bit for a first meeting. The recovered part
uses the current stage with bit six set. The separate Zero part flag stores
the original sign bit. The room and part fields follow
the original Agile, Serges and Violen order. Rechecking them prevents
awarding the wrong part if an assignment changed during a resource wait.

`X2HunterSelectionTests.cs` exercises all three transfer choices, waits,
retries, separate award paths, control release and a missing assignment.
`test_x2_bank04_hunters.py` executes the original allocation and message
paths. The selection tests supply the callbacks for allocation, activity
and text. Combat and stage rendering need their own evidence.
