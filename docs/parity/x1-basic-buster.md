# Ordinary X1 buster: motion, initialization and remaining port

`tools/parity/extract_x1_basic_buster.py` regenerates the revision-pinned
`MegaEDXCore/Research/mmx1-basic-buster.json` from USA1.0 SHA1
`449A00631208FBCC8D58209E66D0D488674B7FB1`. It retains1,325 source/data bytes
and nine animation scripts for ordinary normal00, semi01 and full03. Upgraded
wave02 remains a separate controller. Inline dispatch words are data; use
M8/X8 at the reviewed entries, track REP/SEP and callee contracts, and do not
linearly decode pointer tables as instructions.

## Normal shot integration

USA81:A25F..A293 calls the signed accelerator/mover828174 or828195 before
capping stored1A to +/-0600. Acceleration is0040. The last accelerating update
and subsequent capped updates therefore move6.25 pixels while storing speed6.
The previous generic adapter capped before physics, moving6 instead. X1 and
strictX1 profiles now expose this integration order as a computed policy;
other profiles and existing dash/reflection paths retain their prior policy.
This does not assert that native dash/reflection behavior is fully ported.

The retained Rev1 Penguin capture independently demonstrates this order for
slot1268 on335..342: X417.25,422.25,427.5,433,438.75,444.75,451,457.25 with
stored VX4.75,5,5.25,5.5,5.75,6,6,6. The hosted regression starts from that
declared mid-flight state, checks every subsequent position and velocity and
mirrors the signed code path for left-facing tests. Before correction all four
X1/profile-direction cases failed at451 versus450.75. This is a projectile clip,
not an autonomous movie initialization test.

## Native gun initialization

Applying only the integration fix exposed an existing initialization error:
the complete Penguin replay then diverged in RNG at215, violating the previous
419 guard. The guard was retained. A faster incorrect trajectory is not accepted
as a fidelity improvement.

The native normal initializer81:A22E calls81:A54C, which reads integer player
XY and the byte-pair gun attachment captured by81:9415. It initializes velocity4
and returns without advancing the projectile. Core previously added movement
on that same update and used the generic fractional gun origin.

For example, native slot1228 initializes at192,1179 with speed4 on187, from
player165.78125,1183 and pose34 (offset27,-4). The corrected adapter captures the
gun pose/direction in the firing request, initializes against completed player
motion, and skips acceleration/displacement on that initialization update.
Direct internal factory callers may still supply an explicit world origin.
Transient initialization metadata is excluded from serialization; restored
in-flight shots must not repeat initialization or the launch cue.

Two hosted birth tests first failed before this correction. The retained motion,
source and production assertions continue to protect previously reviewed state;
see the milestone validation receipt for final executed bounds and limitations.

## Ordinary full charge

The source packet also retains full03 initialization838C4E, preparation838CA1,
flight838CC0, initial gun839518, preparation gun838D82 and collision838D71.
Preparation updates integer X only; Y and coordinate fractions remain from
initialization. Flight enters at speed8 and returns before its first movement.
The collision descriptor is86:BE9C + (animation flags &15)*4. Captured flags2/3
select BEA4/BEA8: offsets4,0 and1,0 with radii18x17 and21x17, respectively.
Do not substitute a fixed8x8 collision box or the current generic24x18 box.

The X1 player path now uses X1FullCharge. It keeps the captured gun pose,
applies horizontal attachment during preparation, and selects contact bounds
before actor processing. The first shot in Penguin matches frames 327..350
including the deferred impact at 343 and retirement at 351. Preparation leaves
unused speed bytes in recycled native slots. The engine uses zero there.
Normal shots now release their weapon slot on the update after contact and
use a separate small effect. See the [gameplay audit](penguin-stage-begin/gameplay/README.md).
Semi charge, recycled slot fractions, complete presentation and lag remain open.
