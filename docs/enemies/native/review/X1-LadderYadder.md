# Ladder Yadder facing on a side change

The [retained X1 code](../ladder-yadder-controller-source.json) at
`87:AA16..AA24` samples the facing bit in the persistent attributes into
the sprite attributes before dispatching the phase. The phase handlers at
`87:AA61` and `87:AAE6` select the next side, restore the horizontal anchor
and select the new animation. The contact gate at `87:AA29` already reads
the new animation flags on that update.

The adapter previously copied the updated facing immediately. It now uses
the entry facing for this update and the new facing on the following one.
The integration test drives both extension branches explicitly and checks
the last offset, anchor, facing, animation and hit response across the switch.
The ordinary climb has no verified transition into these branches. Its
activation rules are unchanged. Background priority and actual display
timing remain unverified.
