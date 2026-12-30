# B51 · Strike Chain against a swimming Jelly Seeker

**The ordinary chain removes 5 HP on the first accepted overlap.
The charged chain removes 1 HP on each accepted overlap.** A fresh
Jelly Seeker has 4 HP. In these controls one outgoing charged hook
kills it on four successive visits. A returning charged hook overlaps
for just one visit and leaves 3 HP.

This is the stage 03 target in ENG-20261229-06. The [wall laser
test](b51-strike-laser.md) concerns an earlier report. The [USA CPU
probe](../../../tools/parity/native_x2_jelly_chain.py) uses controlled
player positions and launches. No input number or charge was supplied
for the new report. These results do not identify the reported movie
visit or test the managed receiver.

## First contact

The [Jelly Seeker](../native-code/x2/x2-actor-jelly-seeker.md) runs
`$2A:C69B` to integrate motion, checks player contact at `$2A:C584`
and calls `$08:D79A` at `$2A:C588` with D=`$0D18` and byte widths.
The test uses **the new body position and the incoming tip**. The
weapon will move later in this visit. Using its final position at
the collision check changes which visit qualifies.

The body selects row 3 at `$2A:C52B`. At `$08:DAD4`, DB=`$06`,
X=`$10D8`, M8/X16. The displacement at `$06:F3AA` is `$0124`,
so the scan reads `$06:F4C8` plus the weapon ID. The receiver needs
the entry for this specific hook. Applying 2 and 4 as ordinary and
charged damage would leave 2 and 0 HP after the first hit. The
observed amounts leave **0 and 3 HP**.

| Form | ID | Read | Damage | Energy debit per hit |
| --- | ---: | ---: | ---: | ---: |
| Ordinary | `$0C` | `$06:F4D4` | 5 | 128 |
| Charged | `$15` | `$06:F4DD` | 1 | 16 |

Energy counts raw units at `$1FC4` after the separate 128-unit launch
debit. Ordinary and charged contact both reach `$08:DB02`. Exact
depletion and underflow both take `$08:DB28`.

The headerless offsets for `$2A:C588`, `$08:D79A`, `$08:DAD4` and
`$08:DB02` are `$154588`, `$04579A`, `$045AD4` and `$045B02`.
Read the two amounts at `$0374D4` and `$0374DD`. Event markers
49 and 87 start at `$14DF71` and `$14E08D`.

## Four consecutive visits

Type 3, ID `$32`, parameter zero occurs ten times. Marker 49 at
`$29:DF71` enters through `$00:DC50` at (1006,1594) and links body
`$0D18` to `$7E:FAF7`. The actor allocates its own companion at
`$1818`. Start `$09D6` at 1, hold the player at (1070,1600) and run
four ordinary visits. Submit a left-facing falling request at
`$08:98CD`. Age zero includes the first weapon pass. Jelly swims
one pixel to the right per integration. The tip stays at Y=1592.
The body remains at Y=1594.

| Form | Age | Jelly X after swim | Incoming tip X | HP before → after | Tip X after late pass |
| --- | ---: | ---: | ---: | ---: | ---: |
| Ordinary | 7 | 1016 | 1029 | 4 → 0 | 1029 |
| Charged | 13 | 1022 | 1039 | 4 → 3 | 1033 |
| Charged | 14 | 1023 | 1033 | 3 → 2 | 1027 |
| Charged | 15 | 1024 | 1027 | 2 → 1 | 1021 |
| Charged | 16 | 1025 | 1021 | 1 → 0 | 1015 |

At player X=942 with a right-facing request the same ages and amounts
hold. The ordinary contact has body X=996 and tip X=983. Charged
contacts have body X=990, 989, 988 and 987, tip X=973, 979, 985 and
991. The final tip has crossed the body center on both paths. The
direction byte `$1F2D` still follows **velocity**. Negative VX gives
`$40` and positive VX gives zero. It does not flip when the centers
pass each other.

## Gates and the next visit

A surviving contact returns A=`$01` with N and Z clear at `$2A:C58C`.
The three marked HP bytes are `$83`, `$82` and `$81`. The following
`$08:D7A0` clears bit 7 before the HP test. Body `+$30` stays zero.
The ordinary body and companion can alternate presentation without
disabling this scan. There is no intervening receiver immunity on
these visits.

The [charged hook](../native-code/x2/x2-strike-chain.md) temporarily
has routine 8, phase 0 and gate `+$30` equal to 1. In the same visit
the late pass restores routine 2, recovers phase 2 from `+$3F`, clears
the gate and advances by six pixels. Phase 4 is restored in the same
way on return. A control sets only body `+$30` to 1 at the start of
ordinary age 7 or charged ages 13 and 14. A second control changes
only hook `+$30` to 1. Both retain the same swim. The first rejects
at `$08:D7A6` and the second at `$08:D7B9`. No response byte is read,
A returns zero, HP remains 4, 4 and 3 respectively and no energy is
debited.

On a lethal contact A=`$FF`, N set and Z clear. The receiver holds
`$80`. The tip gets routine 6 with its phase intact. Ordinary recovery
spends this visit at the incoming X. Charged recovery advances
immediately. The body skips companion synchronization, attempts eight
short-slot allocations, requests drop row 2 and selects routine 4
for both itself and the companion. Only a charged lethal hit also
requests row 7 with D=`$10D8`. The short-slot pass clears the companion
on the lethal visit itself.

The **first post-lethal visit** runs `$2A:C703` and `$00:DB4B`. The
marker and body header become zero. The old `$80` in HP no longer
belongs to a live actor. There is no movement, new weapon scan, drop
or debit from that body. At age 8 the ordinary left-facing tip is at
X=1025. At age 17 the charged tip is at X=1009.

## First overlap during return

At the switch from phase 2 to phase 4, velocity reverses without
advancing X. On the next visit the moving target closes the last
pixel. The `$06:CDF6` body has horizontal radius 9. The ordinary and
charged tips add 5 and 8 respectively. Equality is accepted.

| Marker | Player X | Form | Hit age | Body X | Tip X | VX in pixels | `$1F2D` | Late tip X |
| --- | ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 49 | 1126 | Ordinary | 19 | 1027 | 1041 | +4 | `$00` | 1041 |
| 49 | 886 | Ordinary | 19 | 985 | 971 | −4 | `$40` | 971 |
| 49 | 1182 | Charged | 30 | 1038 | 1055 | +6 | `$00` | 1061 |
| 87 | 1804 | Charged | 30 | 1948 | 1931 | −6 | `$40` | 1925 |

The ordinary separations go from 15 to 14 on ages 18 and 19.
The charged separations go from 18 to 17 on ages 29 and 30.
On age 31 the distance is already 22 on both charged paths. The
same receiver is eligible with HP 3, Z returns set, the hook
stays in phase 4 and no further energy is spent on that pass.

At marker 49 the mirrored long launch from X=830 is blocked at
the initial terrain probe, `$01:A769`. It selects routine 10 at
age 11 and retires on 12. To test a leftward return, use marker 87
at `$29:E08D`, (1980,1625) and the same 176-pixel separation. That
marker links to `$7E:FBB5`. The player remains six pixels below the
integer body home, the tip two pixels above it. Each long-launch
camera is centered horizontally between the two starting positions.

## Reproduce

Set `XSHARP_TEST_ROM_X2` to the local authorized USA image and run
`python tools/parity/test_x2_jelly_chain.py`. The [tests](../../../tools/parity/test_x2_jelly_chain.py)
exercise eight paths through hook retirement, fourteen accepted hits,
six synthetic gate changes and one blocked launch. After camera
admission the probe executes `$00:CEAB` up to `$00:CF10` and then
`$00:D008`. It keeps the actor, hook, child and resource transitions
between visits. The player and camera stay fixed. The controls do
not cover full stage play, rendering or the complete engine loop.
