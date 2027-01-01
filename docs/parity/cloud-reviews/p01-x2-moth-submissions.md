# P01 · X2 USA · Stored shot, death explosion and Heart Tank

## Reproduction

Follow the [independent recording and paired CPU checks](p01-x2-actor-draw-order.md#reproduction).
The two BizHawk runs per movie used the same state and inputs at normal
speed, with audio muted. Both runs passed the pinned display checks.
XSharp ran separately from the initial BK2 and its inputs. Only the
comparison reads the paired calls and WRAM.

Run [the regressions](../../../XSharp.Tests/X2MothSubmissionTests.cs) with
the three video variables set as in the preceding review.

```sh
dotnet test XSharp.Tests/XSharp.Tests.csproj -c Release -p:EnableWindowsTargeting=true \
  --filter 'FullyQualifiedName~X2MothSubmission|FullyQualifiedName~X2EffectSubmission|FullyQualifiedName~X2CameraSubmission|FullyQualifiedName~X2SlotDrawOrder'
```

Five of the seven new cases failed against the engine at `2a5315e09`.
The first stock at either level, explosion and placed heart had no
queue selector. All seven pass with the change, including 56 selected
submissions on Neons inputs 442–465 and 105 on Burner inputs 565–598.

## Dispatch order

* On Neons input 443, `$00:D42A` submitted the stored shot `$10D8`,
  shield `$0DD8`, then explosion `$1838` in list 0. XSharp had
  painted the explosion over both. The [first stock](../native-code/x2/x2-buster-storage.md)
  clears `+$12` at `$08:B073`. The [direct charged shot](../native-code/x2/x2-weapon-slots.md)
  does the same at `$08:B87E`. The early weapon pass at `$00:CEBA`
  precedes the enemy pass. The [explosion](../native-code/x2/x2-pool-f653-02.md)
  clears `+$12` at `$01:E69E` before its first submission. The small
  objects at `$00:CF39` follow the enemies in ascending slot order,
  including a new effect that reuses an earlier slot.
* On Burner input 566, smoke in `$1838` covered the Heart Tank in
  `$1518` in XSharp. The [placed heart](../native-code/x2/x2-life-cycle.md)
  clears `+$12` at `$01:E35F`. Its camera reservation identifies the
  stage pass at `$00:CEE1`, after the eight hostile shots at `$00:CED4`
  and before the lower-address enemies at `$00:CEEE`. The smoke follows
  the heart. Smoke in `$1838`, `$1898` and `$18D8` accounted for 24
  inversions each. The test checks the owner since `$18D8` also held
  another effect.

## Same-input checks

The three entries in each cell count equal, different and unavailable
same-layer pairs. The CPU supplement only subdivides the last count
of the ordinary comparison. An absent or repeated command address
cannot resolve a pair.

| Recording | States | Ordinary before and after | CPU supplement before | CPU supplement after |
| --- | ---: | ---: | ---: | ---: |
| Begin with Neons | 918 | 3,076 / 59 / 1,168 | 1,121 / 43 / 4 | 1,153 / 11 / 4 |
| Begin with Burner | 798 | 1,820 / 0 / 639 | 567 / 72 / 0 | 639 / 0 / 0 |
| Slope Jumps | 569 | 2,391 / 0 / 718 | 715 / 0 / 3 | 715 / 0 / 3 |

The Neons change resolves 18 pairs against the shot and 14 against
the shield. Across all 2,285 states, the only differences between
the two XSharp traces were drawing ranks. The first remaining Neons
order differences occur on input 490. The
[dispatch discrepancy](../x2-moth-interrupt-boundary.md#neons-sprite-order-and-the-dash-spark)
begins earlier. On input 484 the CPU constructs the command for the
preceding update without another `$CEA4` player call. Its logic counter
stays at 182 while XSharp reaches 183. On 491 there is neither a new
player call nor a new `$D36D` command. The counters are 188 and 190.
The comparisons retain both inputs and all unresolved pairs. None
of these checks certifies a whole scene.
