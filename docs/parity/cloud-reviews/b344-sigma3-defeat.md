# B344–345 · Launch Octopus and Flame Mammoth in Sigma III

**Explosions win an overlap with Octopus in both rooms.** The rematch
has an additional water layer. **The intact trunk and Mammoth stop
submitting together at u374.** A severed trunk can remain visible or
hidden during the hold. The last ordinary visit decides which.

These are CPU and indexed-pixel measurements for X1 USA 1.0, SHA-1
`449a00631208fbcc8d58209e66d0d488674b7fb1`. Compare the [field observations R197 and R198](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r197-launch-octopus-rematch-explosion-priority-b344).
The [earlier body survey](../../../tools/parity/test_x1_boss_victory.py)
stops at the first boss record. This check runs the regular and small
pools in order and packs both lists together in each sampled update.

## B344 · Effect order in the same update

u0 is the fatal pellet. In the controlled runs the first smoke and
burst arrive together at u64. The smoke takes `$1928` and the burst
takes `$1948`. All 78 bursts from u64 through u372 enter their
display list in the update that creates them. On u394 the final burst
submits before its slot becomes free. A scan of live records alone can
therefore miscount the final picture. The two stages give the same
overlap counts and OAM ranges. No player or unrelated enemies are drawn.

| u | Smoke OAM | Burst OAM | Body OAM | Smoke wins | Burst wins | Excluded | High BG2 overlaps in 11 |
| ---: | --- | --- | --- | ---: | ---: | ---: | ---: |
| 0 | — | — | 24–48 | 0 | 0 | 0 | 0 |
| 61 | — | — | 24–48 | 0 | 0 | 0 | 0 |
| 64 | 24 | 25–28 | 29–53 | 49 | 145 | 0 | 194 |
| 102 | 24–34 | 35–59 | 60–100 | 131 | 868 | 0 | 999 |
| 193 | 24–34 | 35–56 | 57–97 | 143 | 883 | 38 | 1026 |
| 284 | — | 24–46 | 47–87 | 0 | 1048 | 0 | 1048 |
| 373 | — | 24–45 | 46–86 | 0 | 928 | 0 | 928 |
| 374 | — | 24–48 | — | 0 | 0 | 0 | 0 |
| 394 | — | 24–25 | — | 0 | 0 | 0 | 0 |
| 395 | — | — | — | 0 | 0 | 0 | 0 |

The small slots are `$1928..$1CE8` at stride 32. Their IDs and parameters
are `$09/$80` and `$02/$05`. At `+$12`, smoke selects `$FF`, burst `$00`
and Octopus `$04`. After 24 reserved entries, the writer visits those
lists in that order. The probe runs `$80:D585`, independently
[projects the assembly](../../../tools/parity/native_obj_order.py)
and checks the packed low and high tables. It resolves four-plane
indices using the private workers for resources `$0A` and `$6A`.
Index zero is transparent. An overlap counts once for the earliest
opaque effect piece, provided a body pixel is also opaque. Lines above
32 objects or 34 eight-pixel slivers are excluded conservatively.

At u373, raw OBJ location (164,139) has burst `$1928` at OAM 25 and
body at 58. Its line contains 11 objects and 16 slivers. With the
usual unrotated start the lower index wins. Both are **OBJ2 in stage
11**. In stage 1 the effects take **OBJ3** from the player's
`$0BB9` while the body stays on OBJ2. This distinction affects the
background comparison after OBJ arbitration.

### What the water can cover

Neither arena contains a high BG1 tile in the 256×224 test region.
In a separate [checkpoint 3 control](../native-x1-flooded-pools/README.md),
move the player input position to (1664,656), then (2496,933).
Allow the background to settle at scroll (2304,768). The publisher
writes `$17/$15` to `$212C/$212D`, `$02/$7F` to `$2130/$2131` and
zero to `$420C`. These screen and color controls are retained by the
sampled defeat calls. The table's last column counts overlaps covered
by an opaque high BG2 index from the fortress map and resource `$94`.

In mode `$09`, high BG2 beats OBJ2 on the main screen. BG2 is absent
from the sub screen, where OBJ2 beats low BG1. The main BG2 color
can therefore be averaged with the **burst** underneath. The body
has already lost the OBJ contest. This prediction assumes the sampled
controls, no intervening high BG3, no other covering objects and normal
publication. The experiment does not reproduce final screen colors.

### Check in XSharp

At [`79557df3a`](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Sprite.X1ObjectOrder.cs#L77-L96)
the host assigns queues to both effects. [Octopus](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Octopus.cs#L97-L105)
updates the defeat pose without classifying the body. The
[insertion rule](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Sprite.cs#L146-L185) skips unclassified objects.
The [burst](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Effects/X1SmallExplosionEffect.cs) takes the player
layer. Stage 1 and 11 have different [player defaults](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/IO/SpriteLayers.cs#L44-L50).
The [order test](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Tests/X1ObjectOrderTests.cs#L70-L87) uses
Chill Penguin. [Octopus smoke coverage](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/tests/XSharp.LevelSmoke/OctopusSmoke.cs#L197-L203)
checks the body timeline. Add a same-layer test with Octopus at queue
`$04`, smoke, a new burst and a reused low effect slot. Compare object
ownership before applying the water blend. The missing classification
is a specific risk. A reversed rendered frame still needs capture.

## B345 · Attached and detached trunk

The body at `$0E68` creates `$0EA8` with ID `$0E` and a parent word at
`+$0C`. The attached child selects queue `$04` and the body `$06`.
Both stages give the following counts. The opaque area measures the
child alone, before the effects. An absent body at u0 is expected.

| u | Body step | Body pieces | Trunk pieces | Trunk image | Trunk opaque pixels |
| ---: | --- | ---: | ---: | ---: | ---: |
| 0 | `$00` | 0 | 7 | 48 | 239 |
| 1 | `$02` | 38 | 7 | 48 | 239 |
| 60 | `$02` | 38 | 7 | 48 | 239 |
| 61 | `$04` | 38 | 7 | 48 | 239 |
| 62 | `$04` | 38 | 7 | 48 | 239 |
| 64 | `$04` | 38 | 7 | 49 | 259 |
| 193 | `$10` | 38 | 7 | 49 | 259 |
| 373 | `$12` | 38 | 7 | 49 | 259 |
| 374 | `$14` | 0 | 0 | — | 0 |

The ordinary u1 pass advances the trunk after the boss requests the
hold. On u2–61 the restricted sweep tests the previous `+$0E` sign
without running the positive child. Even on u61 the regular walker
has already been selected before the boss clears the filter. At u62
the child runs again. At u374 it copies the new step, advances the
script and jumps through `$82:9607` without queuing. The body remains
allocated until u504. Keeping the trunk until u504 would add 130
updates without a visible parent.

Three nonlethal, separately initialized Boomerang Cutters at t300,
t360 and t420 reach `$87:936D` with column `$0D`. HP becomes 31, 30,
29 and `+$36` drops from three to zero. Each contact leaves the hit
timer at 59. On t420 the trunk enters phase `$0A`. With **one HP**
before that same third strike the lethal branch wins, strength stays
one and the child enters phase six attached.

The next controls start an overlapping column `$1B` receiver record
with descriptor `$C036` during hit immunity, as in the host's damage
control. This tests the receiver independently of acquiring that attack
in play. Changing its arrival by one visit flips the last pre-hold
draw. The cut child moves down by 272, 288, 304… subpixels, with
gravity applied before movement. Only odd `$0B9C` checks the camera.

| Fatal t | Frozen world Y | Pieces u2–61 | Last queue | Release | Release Y |
| ---: | --- | ---: | --- | --- | --- |
| 421 | 673 + 48/256 | 0 | u96 | u98 | 758 + 192/256 |
| 422 | 674 + 96/256 | 7 | u95 | u97 | 758 + 192/256 |

Both releases fall on t519 through `$82:9638`. In one-pixel controls
the integer anchor survives at relative X −32 and 287, Y −16 and 239.
The next pixel out on each side retires it on that odd update. Last
queue membership does not imply onscreen ink.

### Check in XSharp

The [combat branch](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Controllers/FlameMammothControl.cs#L420-L447)
checks lethal damage before consuming strength. The
[body](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L417-L427) checks
[submission](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Enemies/Bosses/Boss.cs#L515-L525) before incrementing
the explosion counter. On u374 it enters with 313. The [trunk gate](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/Mammoth.cs#L39-L42)
then sees 314. [MammothSmoke](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/tests/XSharp.LevelSmoke/MammothSmoke.cs#L178-L213) already
covers this attached cutoff and checks detachment. Preserve that timing.

The [detached host path](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Bosses.X1/MammothShot.cs#L219-L240) compares Y
against camera top plus 256 on each active visit and uses the engine
frame parity for visibility. The native odd-visit test rejects integer Y
from 240 and includes X. At t519 the observed relative Y is 246.75.
Check actual slot release, both freeze phases and restoration around the
odd visit. Host rendering and host parity after a pause remain unmeasured.

## Reproduction and boundaries

t1 is the first admitted regular pass. The table records the room
inputs in decimal and the bus and headerless file addresses in hex.

| Stage | Load event at bus / file | Set | Boss event at bus / file | Camera | Player OBJ |
| ---: | --- | ---: | --- | --- | ---: |
| 1 | 65 at `85:87AB` / `0287AB` | 8 | 66 at `85:87B3` / `0287B3` | 7424,512 | 3 |
| 11 | 51 at `85:A447` / `02A447` | 7 | 52 at `85:A44F` / `02A44F` | 2304,768 | 2 |
| 4 | 91 at `85:918A` / `02918A` | 4 | 94 at `85:91A0` / `0291A0` | 7680,512 | 2 |
| 11 | 81 at `85:A52D` / `02A52D` | 9 | 82 at `85:A535` / `02A535` | 3584,512 | 2 |

Use the actual terrain, stage and rightward set. Seed `$0BA6=$1234`
without a full scheduler tick. Start the target 56 pixels left of the
event. At t210 place it 32 pixels into the Mammoth room for the jump.
Run the first ordinary pellet with one boss HP on t416 for Octopus and
t300 for Mammoth. Separate cutter controls start before that pellet.
Shots are isolated by clearing their slot between contacts. Input,
player movement, unrelated pools, scrolling and interrupts do not run
between the two measured sweeps.

The live player stops at `$84:9FBF` on u61. All later visits use a
separate zero-HP control with `$0BCF=$80`. Each successful burst
allocation stops at `$84:A46D` and uses [the independent activation
suffix](../../../tools/parity/test_x1_cave_path.py) at `$84:A484`.
Reads of the omitted counter are forbidden. The blocking command
interface at `$80:87A2` is omitted. No cartridge reply or audio
playback is assumed. The scatter coordinates and u64 first birth are
specific to these clocks. These results establish CPU action order in
X1. They give no X2 or X3 coverage or complete gameplay parity.

| Bus | File | M/X bits | Instruction | Meaning |
| --- | --- | --- | --- | --- |
| `81:81D9` | `0081D9` | 8/8 | `ORA $BAC2,X` | Stage index X selects the player's OBJ bits. |
| `80:D26C` | `00526C` | 8/8 | `JSR $D51D` | Take the restricted regular sweep if $1F15 was set on entry. |
| `80:D534` | `005534` | 8/8 | `JSL $82808F` | Recheck the old child only when +$0E was negative. |
| `80:D29D` | `00529D` | 8/8 | `JSR $D35B` | Ordinary small pass after the regular sweep. |
| `81:C9C4` | `00C9C4` | 8/8 | `JSL $84A66D` | Octopus calls the shared sequencer. N means completion. |
| `81:C9F0` | `00C9F0` | 8/8 | `BCS $81:C9F6` | C set from the $14 comparison hides the body. |
| `84:A484` | `022484` | 8/16 | `INC $0000,X` | Activate the free effect at X after the omitted interface. |
| `81:EE90` | `00EE90` | 8/8 | `AND #$30` | Take only the player's priority for the new burst. |
| `81:EE96` | `00EE96` | 8/8 | `STZ $12` | Choose list $00, independently of those bits. |
| `82:80E7` | `0100E7` | 8/8 | `JMP ($80EA,X)` | Dispatch by even offset. Negative selectors use $0A. |
| `87:931C` | `03931C` | 8/8 | `BPL $87:9350` | Nonzero, N clear enters the nonlethal path. |
| `87:936D` | `03936D` | 8/8 | `DEC $36` | Remove one strength unit after the column and timer gates. |
| `87:965A` | `03965A` | 8/8 | `CMP #$14` | Compare the Mammoth body step to $14. |
| `82:95F9` | `0115F9` | 8/8 | `JSL $848EEA` | Advance the attached child before checking its copied step. |
| `82:9601` | `011601` | 8/8 | `BCS $82:9607` | Unsigned step at least $14 retires the child. |
| `82:962E` | `01162E` | 8/8 | `BCC $82:963C` | C clear after shifting $0B9C skips the detached camera test. |
| `82:80CF` | `0100CF` | 16/8 | `CMP #$0100` | Reject unsigned relative Y plus 16 at or above 256. |
| `82:9638` | `011638` | 8/8 | `JML $828398` | Detached failure releases the same slot through another exit. |

See the [Octopus exit](../native-code/x1/x1-shared-81c9c4.md),
[common sequence](../native-code/x1/x1-shared-84a76d.md),
[Mammoth](../native-code/x1/x1-flame-mammoth.md) and
[child](../native-code/x1/x1-actor-0e.md) for adjacent instructions.
With the private X1 image configured, run
`python -B tools/parity/native_x1_sigma3_defeat.py --write` to regenerate.
Omit `--write` to compare and add `--check-host` when the quoted commit
is available locally. Run `python -B tools/parity/test_x1_sigma3_defeat.py`
to exercise the controls. No images or gameplay recordings are stored.
