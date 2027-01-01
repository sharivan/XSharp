# X3 · Save the propeller transfer queue

Saving a loaded stage 4 during a capsule dialogue failed before
serializing the scene. An active $02 transfer owner carries an
`X3PropellerClock` by value. The serializer rejected this type in
both the positional and named formats. The clock contains the script
cursor and one optional page awaiting display.

Declare the existing value type serializable. No fields or gameplay
steps change. The [snapshot test](../../../XSharp.Tests/X3PropellerSnapshotTests.cs)
saves immediately after a four-tick boundary and verifies both
readers consume precisely the clock. A busy visit publishes the
queued page once and holds the cursor. Four further free visits
schedule the following page.
