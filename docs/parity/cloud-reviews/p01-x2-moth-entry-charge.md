# P01 · X2 entrance charge through the first release

The charge controller continued advancing across teleport and landing while
the player's weapon and charge fields stayed empty until release. Neons first
lost phase 2 on display 190. Burner already lost the selected offset $14 on
189, before switching to $10 on 199.

The clock now copies the actual selected weapon, counter, palette blink and
stocks into the player slot. It preserves the incoming direction during
teleport and the initial shot timer until the standing action runs. Before
delegating movement it checks that the controller agrees with the player
and both projectile counts are clear. The release actions supply their own
outgoing state. No second charge step or transfer is added.

Across Neons 189–917 and Burner 189–797, the four shot and nine arm fields
added to X2RuntimeReadyTests had 2,322 mismatches before this change. All
17,394 comparisons matched afterward. The remaining direction changes during
wall actions need an independent check. This result concerns player state.
