# X1 Batton Bone weapon contact

The supplied X1 controller dispatches the current state at `$87:A081`, checks
the health byte and calls `$84:9B43` at `$87:A088`. The live-area check at
`$87:A0FA` follows that contact pass. A lethal hit follows a separate path
that selects drop row 1 for Bone at `$87:A09E..A0AC`.

The old Bone override ran after the base controller had marked an out-of-area
camera slot for removal. It skipped the last overlapping shot. The shared
Batton controller now runs the owned weapon pass between movement and
retirement. Removing the Bone override also prevents a second check inside
the live area.

`BattonBoneChecksWeaponContactOnceBeforeCameraRetirement` exercises the
closed Bone hitbox (`$86:CF0F`) with a one-damage probe, both in range and
on the retirement update, plus a miss. The fixture supplies the slot and
shot position directly. It does not validate projectile lifetime, a lethal
drop, camera streaming or whole-scene timing.
