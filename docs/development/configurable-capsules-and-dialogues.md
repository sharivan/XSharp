# Configurable capsules and dialogue entities

`func_capsule` is one `ArmorCapsule` entity. `Game` selects the native behavior
family; `Part`, `Enhanced` and `HyperChip` select its ordinary part, pink-chip or
gold-chip program. Game-specific source controllers remain independent of
rendering/audio. They are implementation data, not additional capsule classes.
The X1 implementation lives in a partial file of that same entity.

The X1 and X3 implementations are connected. X2's prepared player art and
inventory policies do not constitute a working capsule scene; its complete
scene adapter remains pending and its maps are not mapped to X1/X3 logic.
The X2 device-free body/acquisition backend and body/Light art are now ported;
its complete presentation adapter remains pending. See
[the X2 source and component validation](../parity/x2-capsule-world.md).

## Capsule configuration and outputs

- `Game`: `X1` or `X3` for the currently implemented native behaviors.
- `Part`: `Helmet`, `Arms`, `Body` or `Legs`.
- `Enhanced`: the X3 pink-chip variant. `HyperChip` selects its hidden gold program.
- `CameraTarget`: optional authored camera top-left; null retains stage bounds.
- `CheckOwnership`: apply the original inventory admission.
- `RequireStrictX1Dash`: when enabled, require the strict X1 player profile with
  dash unavailable. Native Penguin exports enable this for its boots capsule;
  the default is disabled for authored/custom capsules.
- `GrantUpgrade`: grant the configured upgrade at the native overlay marker.
- `DialogueEntity`: an optional `hud_dialogue` entity reference. Null uses the
  native extracted window/text presentation. `DialogueMessage` remains an
  optional native-program override.
- `OnActivated`, `OnDialogueFinished`, `OnReward`, `OnUpgradeGranted` and
  `OnAcquisitionFinished` are ordinary Source-style outputs. Wire them to a
  `logic_script` input for additional scripted actions. `OnReward` occurs once
  at the reward marker even when a custom script handles the reward;
  `OnUpgradeGranted` requires a successful inventory grant.

The old C# X3 sequence enum remains a compatibility preset. New map exports use
the common classname and semantic properties. The loader also translates
existing `func_capsule_x1` / `func_capsule_x3` map records to this one entity.
This map-record compatibility does not certify old binary save/demo layouts.

Native resource packages remain optional. The capsule's explicit precache
prepares every mounted supported profile, without scanning inactive profiles
and accidentally requiring unmounted content. The Demo mounts X1 assets;
the LevelSandbox mounts the three packages it ships, while custom hosts choose
their own packages.

## Dialogue source and localization

`hud_dialogue` is a reusable HUD entity with `Show`, `Next` and `Close` inputs,
and `OnOpened`, `OnPageChanged` and `OnClosed` outputs. Specify exactly one of:

- `Text`: inline plain text or the Markdown subset below.
- `File`: a relative asset path, for example `Assets/Dialogs/Capsule.md` or
  its package-relative equivalent `Dialogs/Capsule.md`.

Files can be embedded in resource-only assemblies or in the `.xlevel` itself.
Level packages retain `Dialogs/*.md`, `Dialogs/*.txt` and PNGs under that
directory. Referenced images may also come from mounted asset packages.
All translations, image textures and font glyphs are prepared during loading;
opening a dialogue and changing its selected language perform no file reads.
C# hosts creating dialogue entities dynamically declare their sources with
`engine.PrecacheDialogue(text: source)` or `engine.PrecacheDialogue(file: path)`
in the level's precache/OnLoaded callback.

`cl_language` is an archived string convar; its default is `en-US`. C# can set
`engine.Language`. Lookup uses an exact language tag, successive culture parents,
then `en-US`. Explicitly localized sources must provide an `en-US` fallback;
missing fallback sections are rejected during loading. An open dialogue retains
its chosen text/language until reopened,
including across a binary state restoration. The same language selection works
for inline and file sources.

One file can hold all translations of one dialogue:

```markdown
:::language en-US
# Dr. Light

Enter this capsule, X.
![Dr. Light](Dialogs/Images/light.png)
---
Use your new ability wisely.
:::language pt-BR
# Dr. Light

Entre nesta cápsula, X.
![Dr. Light](Dialogs/Images/light.png)
---
Use sua nova habilidade com sabedoria.
```

The supported Markdown subset is paragraphs, `#` headings, full-line
`![caption](asset)` images and `---` page separators. It does not execute HTML,
remote requests or inline scripts. A source without language sections is
`en-US`. A runnable text-only example ships as
`XSharp.Assets.Common/Dialogs/CapsuleExample.md`.

`FramesPerCharacter` controls Unicode grapheme reveal; zero shows the page
immediately. `Next` first reveals remaining text, then changes page or closes
the final page. Physical Start/Jump/Shot edges use that same input. `PanelBounds`
optionally overrides the responsive screen-space panel. Custom Markdown dialogue
uses the general Unicode renderer; it is not a claim of original PPU/font parity.
The default native capsule windows keep their reviewed source presentation.

## Dialogue input and output ownership

In gameplay, physical Start/Jump/Shot edges advance the dialogue with the player
as activator and the dialogue as caller. Explicit `Show`, `Next` and `Close`
inputs keep the activator supplied by their I/O sender. A physical input callback
in an interface layout starts a new activation chain with its receiving entity
as self, caller and activator. Consequently, a menu button which opens a dialogue
remains the activator of `OnOpened` and its initial `OnPageChanged` output.

A dialogue in an interface layout consumes that layout's input edges and clock;
it does not poll the gameplay player. Its physical page/close actions use the
dialogue as caller and activator. This works with no gameplay player and while
gameplay is paused. `ReceivesInput=false` stops physical advancement while text
reveal continues; the layout's `UpdatesEnabled` controls updates as usual.
Gameplay-owned dialogues retain the gameplay pause gate.
Pausing also freezes the gameplay counter and RNG when no pause-menu profile
or gameplay player exists; active interface layouts still advance. With a
player and no profile, a fresh Start edge retains the default unpause behavior.

The opening key does not also skip the first page, and holding a key does not
advance repeatedly. Input is processed after the reveal update, so the same
`Next` semantics apply to direct calls and physical input. Deferred layout input
is discarded when changing clock domains. Input-edge/page state and delayed I/O
survive current-build saves and demos. This is the general Markdown dialogue
contract, not a port of the SNES message-window controller. The native capsule
windows remain separate presentations. See `../dialogue-input-validation.json`
for focused coverage and the muted host's continuation checks.

## Map integration and remaining native work

The regeneration pipeline writes the common entity for X1 Body/Arms/Helmet/Legs
and all ordinary/pink/gold X3 capsule placements, along with editable projects.
X1 Body is a special case: the original RT-55J room creates it instead of
listing actor4D in the event stream. `hooks/chameleon.py` currently makes its
reviewed body available at the source position while that miniboss-room
controller is pending. It is intentionally not proof of the native defeat gate.
Rising Body/Helmet movement uses the actual material probe at body Y+44 and
source two-pixel movement. Their emergence/debris/spark presentation is pending;
unrelated effects are not substituted. Hadouken's distinct acquisition program
and X2's placed scene remain pending.

```powershell
python tools/levels/regenerate_levels.py --game X1 --stage 2 --stage 4 --stage 5 --stage 8
python tools/levels/regenerate_levels.py --game X3 --stage 1 --stage 2 --stage 3 --stage 4 --stage 5 --stage 6 --stage 7 --stage 8 --stage 10
```

The X1 collision receipt additionally retains82:D7D0,84:9C0E and84:9A02. The
test interpreter executes those bytes and the body dispatch at87:CB20: upper
and lower pushes each precede their expanded side test. X1 never takes X3's
action1E upper-pass shortcut, and both source bodies suppress crushing. This
source comparison is distinct from a full original-game room/movie comparison.

## Validation scope

The engine suite passes 5,889 tests with 34 existing skips and no failures;
editable-project tests pass 35, and the regeneration pipeline passes 20. Demo,
LevelSandbox and the hosted test executable build without warnings/errors.
See [the bounded validation record](../parity/configurable-capsules-dialogues-validation.json).

The engine reader validates all 13 regenerated native packages across 583 graphics
states without a ROM or graphics/audio device. Production DX9 startup/approach
checks cover all four ordinary X1 placements, the X3 Legs Chip and hidden Hyper
Chip inventory gate. The complete X1 Arms/Legs fixture also runs with the
Portuguese `hud_dialogue` reference through dialogue, acquisition, celebration,
reward and camera restoration, including four binary-state continuations.

The separate X3 Legs Chip fixture completes native dialogue/wait/acquisition,
prepared palette changes, celebration, looping theme and binary/RNG continuation
with X1 and X3 packages mounted together. Both shared player-pose precache and
first-frame empty Unicode text rendering are covered by these runtime routes.
All hosted checks run muted; they establish execution/state assertions, not
audible comparison or full original-game PPU/frame parity.

The generic dialogue smoke checks file and inline sources, a prepared PNG,
`cl_language pt-BR`, `en-US` fallback, selected-page restoration and continuation,
and unchanged resource counts during display. Its Portuguese screenshot was
inspected for legible text and a screen-space panel inside the viewport.
Editor tests retain dialogue sources and PNG bytes through editable import and
recompilation. Portable parser tests include Unicode, locale-parent fallback and
duplicate/missing fallback rejection. Native English windows remain the
default presentation; authors select the general dialogue entity to provide
their own translated text/images.
