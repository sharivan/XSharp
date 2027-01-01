# P01 · X2 equipment during player dispatch

The first player dispatch after READY restored the helmet flag alone.
Later teleport poses also selected the air dash. Each new pose lost
the paired arm and boot upgrade used by the ladder handler at
$08:B32E..B35E. That path doubles climbing speed only with both
bits of $0A set at $1FD0.

The active player import and both teleport paths now apply the same
equipment mask. Changing those flags preserves the horizontal ladder
offset and the terrain skip countdown. The helmet, boots and arm
upgrade are independent of the three follower task headers.

| Entry | Active displays | Earlier air dash errors | Earlier fast climb errors | Exact values after change |
| --- | ---: | ---: | ---: | ---: |
| Neons | 729 | 1 | 729 | 2,187 |
| Burner | 609 | 1 | 609 | 1,827 |

X2RuntimeReadyTests compares all three flags to the corresponding
work RAM on every active display. X2LadderDispatchWorkTests exercises
seven masks on import, including each upgrade separately, the paired
upgrade and unrelated bits. Neither entry uses a ladder. This corrects
the equipment state without extending the timing claim to a new action.
