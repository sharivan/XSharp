# P01 · X2 heart dispatch and the end of the Neons clock

The input-only stage host first stopped on 624, when the pickup slot
held a heart instead of a life. The entry path now runs the existing
heart handler on the live item slot. The resource page and attributes
come from the object loader. The Moth palette modifier is checked
against the stage table. Other stage modifiers remain unsupported.
All four animation frames initially failed the vertical edge test.
Each now agrees with the component scan over 305 heights, including
the one-pixel offsets in the first and third frames.

The player touches the heart on 686. Its negative header keeps the
grant alive through the pause. The charge particle and palette actor
still run. The hidden tracer keeps its slot and the four triggers retain
their state. The first and second awards raise health and capacity on
770 and 774. The late player call and camera resume on 775. The item
clears the acquisition byte on 776. These are 89 paused actor passes,
all with player dispatch, distinct from the two discarded posts.

With the input stream alone, the stage task now reaches the end of
Neons at 917. All 2,181 CPU arrivals agree over 727 updates from 189
onward, including the split display boundaries at 484 and 491. The
optional memory check covers both foreground camera words, lives,
ownership, health, capacity, pickup gating and acquisition. It compares
all 48 bytes of every active item in this window. Coordinates agree
with the live player and camera on the host. The Burner clock remains
checked through 340. This measures the entry task and its timing.
Scene parity still needs the independent drawing and field checks.
