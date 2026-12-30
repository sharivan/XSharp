# P02 • Frost Shield HP items and the player hold

The five [published transactions](../x23-movies/health-recovery.csv) explain
**all 37 player action $18 samples** in this X3 run. These are active task
visits. Item, controller and blink updates still run. The separate
[task return at 734](../native-x3-frost-post/README.md) repeats weapon
state for a different reason.

At **765**, the first reported HP mismatch, the original has 21 of 22 HP,
a countdown of two and a budget of eight. The first award is due on 767.
Although the item has seven points left, the cap selects release. The
player handles $18 once more at 768 before the item reopens the gates.
At 769 the restored player can advance.

| Contact | HP | Player visits in $18 | Awards | Release request | First free visit | Weapon pass |
| ---: | --- | --- | --- | --- | ---: | --- |
| 349 | 19 → 21 | 350–358 | 353, 357 | $94 with saved phase 1 | 359 | Early |
| 763 | 21 → 22 | 764–768 | 767 | $94 with saved phase 1 | 769 | Early |
| 3962 | 17 → 19 | 3963–3971 | 3966, 3970 | $94 with saved phase 1 | 3972 | Late |
| 4035 | 19 → 21 | 4036–4044 | 4039, 4043 | $86 with phase reset | 4045 | Late |
| 4363 | 21 → 22 | 4364–4368 | 4367 | $84 with phase reset | 4369 | Early |

## Which visit owns the request

[HP admission](../native-code/x3/x3-sub-tanks.md) runs after player
dispatch. It sets the seven gates at $1F25–1F2B, writes $7F to $1F4F,
sets bit 7 of item $1518 and calls [$04:D0E8](../native-code/x3/x3-boss-door.md).
The player action stays in place on contact. The next
[request consumer](../native-code/x3/x3-player-states.md) at $04:8213
takes $98, yielding action $18 phase zero. The handler $04:9364 returns
immediately. The later item pass decrements +$26. Every fourth such
visit awards one HP and resets the countdown. Exhausting the budget
or reaching capacity selects substate four for the next item pass.

Release through $01:D8FC and $04:D130 follows the **last** $18 dispatch.
The status goes from $81 to one, primary mode becomes four and the
pending player request receives the saved action with bit 7 set.
The $0A7D override restores the prior phase for $14. It stays clear
for $06 and $04 here. A restored action can change during dispatch.
At 359 the request consumer restores $14 phase one before the final
action becomes $20. At 4045 the corresponding transition is from
$06 phase zero to $08 phase two.

With early weapon order, $00:D9A1 runs on contact and $00:D99C on
release. With [late order](../native-code/x3/x3-armor-shield.md),
$00:D9E2 runs on contact and $00:D9E7 on release. While the player
holds, the charge counter and phase at $0A2F–30 remain unchanged.
The [blink service](../native-code/x3/x3-service-04b6d6.md) still runs
before $04:8213. At 764–768 the nonzero level gives countdown values
2, 1, 2, 1, 2. Advancing the charge counter or stopping both timers
would each lose information.

## Checks and limits

The [image-only control](../../../tools/parity/test_x3_frost_item_requests.py)
starts after player contact, runs item admission and alternates the
request consumer with the item transaction. It checks all 47 published
HP, capacity, budget and gate rows. It stops before the restored player's
next action. The [consecutive probe](../../../tools/parity/test_x3_frost_item_posts.py)
starts each span **before** contact and executes each complete task,
including the first free player visit. Stage 05 object task five provides
the metadata for key $05 read by $02:E19B and $02:E1A1 at 3972.
The probe checks every byte of low WRAM at 47 observations, the order
of the two weapon paths, all eight awards and every $18 dispatch. It
uses the same scheduler assumptions as the [post probe](../native-x3-frost-post/README.md).

Set `XSHARP_TEST_ROM_X3` to the reviewed image. Set
`XSHARP_TEST_X3_CAPTURES` to the private capture parent to enable the
second test. No capture is needed for the first.

```sh
cd tools/parity
python3 -B -m unittest -v test_x3_frost_item_requests test_x3_frost_item_posts
```

These results establish native ownership for this scene. The earlier
53 unavailable controller observations are an aggregate across the
comparison. A managed trace with a distinct HP hold signal is still
needed to measure the overlap and to recheck the HP difference at 765.
