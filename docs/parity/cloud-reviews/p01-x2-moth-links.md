# P01 · The late Strike Chain scan and placed lives

## Submission order

Both Strike Chain launch paths use the link initializer at `$01:849D`.
It writes list four at `$01:84A9` and submits through `$00:D859`.
When the hook holds the weapon pass late, `$00:CF00` scans the links in
ascending `$0B48` slot order after the nine weapons and before the small
objects. The order applies to the allocated slot even when a lower slot
is reused. A free link has no selector.

The extra life setup at `$01:D921` clears `+$12`. Placed lives share the
`$00:CEE1` scan with the other stage objects. A dynamic drop has no
placement and keeps its own behavior.

## Private checks

The placement and link tests first returned null for lists zero and four.
The Slope Jumps check visits all 568 inputs. On all 53 updates with live
links it compares the ordered `$00:D42A` calls for X, all links, the hook,
enemy submissions and smoke. This covers 690 submissions, including 477 links.
X's fixed armor records have no separate high-level actor. Twenty visible
enemy bodies without the native `+$0E.7` request remain outside this order
check. Visibility itself is unresolved.

For unique commands on the same plane, 3,546 of 3,825 pairs involving a link
were inverted before the change. All 3,825 agree afterwards, including 1,908
link pairs, 477 against X and 477 against the hook. All three duplicate hook
launches outside the link visits still have ambiguous order.

| Unassisted playback | Equal selectors | Different | Unavailable |
| --- | ---: | ---: | ---: |
| Begin with Neons | 2,198 | 75 | 160 |
| Burner | 1,395 | 0 | 95 |
| Slope Jumps | 1,911 | 0 | 50 |

The placed life accounts for 128 new agreements in Neons and 73 in Burner.
Across all 2,285 states only the selector and draw order changed. Existing
actor comparisons outside `objQueue` and supplemental command totals stayed
identical. Neons still has both extra player dispatches, so its arm lists
and later order differences remain open. No whole-scene result is claimed.
