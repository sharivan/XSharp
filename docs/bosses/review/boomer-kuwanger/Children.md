# Boomer Kuwanger child actors

X1 USA SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`. The body controls when to issue a request. A successful request has its own slot and clock. The small effect and projectile use different passes.

## Returning horn ($1B)

- $87:8E15 calls $82:8358. The pool has eight 64-byte slots from $1428 through $1627. The request is attempted once, at the throw marker. A failed request leaves the horn attached. $87:8E24 writes the body X and body Y minus 24 to the integer words, preserving the slot fractions. The original-slot option controls capacity and reuse in XSharp.
- $83:AB58 reads owner HP first. The first projectile pass aims with $84:A07C, sets both velocities from doubled signed words at $86:EE37, sets the local box to $86:C319 (centered, half extents 5 and 5), and tests player contact for two damage without moving. Selector $16 of group $75 is initialized here. Camera culling via $82:80B4 can hide the image without retiring the projectile.
- $83:ABC5 performs 40 straight-line movements. Starting on movement 41, $83:ABDD turns by at most one heading unit per update toward the body at Y minus 16. $83:AC2B checks both absolute integer deltas after movement. Each must be strictly below 6. On success it increments the owner's +$37 and retires before contact. The owner runs its current action before $87:8C23 consumes that latch and restores the attached image. The projectile pass precedes the body, so this can happen in the same gameplay update.
- $AF:D40D has seven two-tick records and two single-tick records. The final record is flagged on advance 15. $83:AB64 tests the prior marker and requests $51 on advance 16 and every 16 advances thereafter, including a potential catch update.
- For a stationary test body at (1200,152), target (1100,128) and residual fractions (83,129), the first return movement turns from 24 to 23. A direct calculation with the original octant and velocity tables yields a catch on movement 95 at (306227,35265) in 1/256-pixel units. This fixture is independent of the moving encounter.

## Dash trail ($34)

$87:8D79 calls $82:82D3, scanning the 31 small-effect slots from $1928 with stride 32. The body sets +$36 only on success. $80:F437 dispatches via $80:F54F to $87:F3C0. One effect alternates between two distances. It copies Y and facing once, adds two to the palette attribute, and starts its counter on the allocation update. The first three updates have no image. Starting at update four, the effect copies the current body pose, with X offset 16 pixels behind on even updates and 32 behind on odd updates. $87:F41D then checks the owner latch. A dash end, successful grab or hit clears the latch ($87:8DB5, $87:9125 and $87:8C73). Even when interrupted on allocation, the effect stays invisible until its first check and then retires.

## Evidence and limits

`X1KuwangerChildrenTests` checks source digests, allocation pressure, interrupted trail birth, offsets, residual fractions, horn sound and catch timing, plus snapshot continuation. These are static and controller checks. A live comparison of slot dispatch, OAM overlap priority, retained bytes in inactive slots, sound mixing and the whole scene remains open.
