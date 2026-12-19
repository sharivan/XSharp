# X2 Hanged Reploid headless body cleanup

The supplied X2 USA ROM matches the SHA-1 in [the source record](../hanged-reploid-source.json).
At $01:C0C8 an accepted torso hit skips motion. Otherwise the body moves before
testing the floor. Both paths reach $01:C0DD, which requests one explosion,
sets the fragment counter to six and selects death state 2, retaining step 2.
The active animation still advances at $01:BE2D. On the following update the
death dispatcher at $01:C270 selects $01:C291. Its predecrement loop at
$01:C2BD attempts five fragments (98 through 94), then removes the actor.

The former controller issued the explosion, fragments and destruction together.
The revised controller uses the retained state/step pair to distinguish cleanup
from the hanging actor (state 2, step 0). The cleanup update skips movement,
weapon checks and animation advancement. X2HangedReploidReviewTests covers a
weapon hit on the would-be landing update and the corresponding unopposed
flat-floor landing. It checks the event sequence, position, velocity, disabled
receiver and animation cursor. Terrain and accepted hits are supplied inputs.

The intact actor uses a different death entry at $01:C27B and a counter of
seven. Its extra subtype 99 ($06:EB9C, selector 06) needs shared dispatcher
and debris support. This change leaves that path, native slot allocation and
drop behavior unverified. No full-stage capture is claimed.
